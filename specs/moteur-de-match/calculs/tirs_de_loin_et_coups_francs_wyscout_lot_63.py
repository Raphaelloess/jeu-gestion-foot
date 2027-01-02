#!/usr/bin/env python3
"""Lot 63 : dans le réel (Wyscout ouvert 2017-18, cinq championnats, licence CC BY 4.0, fiche recherche/statistiques/09), les tirs par distance et par angle d'ouverture, les buts qu'ils donnent,
et les coups francs (distance, tir direct, centre, passe). Ce que les données NE disent PAS : le poste du tireur (le fichier des joueurs n'est pas dans /tmp/wyscout : aucun tir « de latéral » ne peut être compté),
le mur et les marqueurs (aucune position de joueur autre que le tireur), les buts marqués directement par un centre (un tel ballon est, dans Wyscout, un événement « Pass » sans tag de but : il n'y en a aucun, ce qui ne
prouve pas que le réel n'en ait jamais, seulement que les données ne les comptent pas).

Usage : python3 -I specs/moteur-de-match/calculs/tirs_de_loin_et_coups_francs_wyscout_lot_63.py /tmp/wyscout > qualite/balayage/2026-12-23/lot-63-reel-wyscout.txt

Définitions (écrites avant les chiffres) : tir = événement « Shot » (eventId 10, jeu ouvert ; coups francs et penaltys sont l'eventId 3) ; but = tag 101 ; cadré = tag 1801 ; contré = tag 2101 ; tête ou corps = tag 403 ;
position de départ : x de 0 à 100 vers le but adverse (105 m), y de 0 à 100 (68 m) ; distance = au centre du but ; ouverture = l'angle sous lequel les deux poteaux (7,32 m) se voient du point de départ, en degrés ;
coup franc = eventId 3 : sous-événement 31 « Free Kick » (passe), 32 « Free kick cross » (centre), 33 « Free kick shot » (tir direct) ; « à 35 m ou moins » : distance du point de départ au centre du but.
"""
import json
import math
import sys
from collections import defaultdict

DOSSIER = sys.argv[1] if len(sys.argv) > 1 else "/tmp/wyscout"
FICHIERS = ["England", "France", "Germany", "Italy", "Spain"]
BANDES_D = [("moins de 11 m", 0, 11), ("11 a 18 m", 11, 18), ("18 a 25 m", 18, 25), ("25 a 30 m", 25, 30), ("30 m et plus", 30, 999)]
BANDES_O = [("ouverture moins de 10 deg", 0, 10), ("10 a 15 deg", 10, 15), ("15 a 25 deg", 15, 25), ("25 deg et plus", 25, 999)]


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * (p * (1 - p) / n + z * z / (4 * n * n)) ** 0.5
    return (100 * (c - r) / d, 100 * (c + r) / d)


def txt(k, n):
    lo, hi = wilson(k, n)
    return "%.1f %% [%.1f ; %.1f] (%d sur %d)" % (100.0 * k / n if n else 0.0, lo, hi, k, n)


def main():
    matchs = set()
    tirs = defaultdict(int)
    buts = defaultdict(int)
    cadres = defaultdict(int)
    croises = defaultdict(int)       # (bande distance, bande ouverture)
    croises_b = defaultdict(int)
    cf = defaultdict(int)            # (bande de distance, sous-événement)
    for nom in FICHIERS:
        events = json.load(open(f"{DOSSIER}/events_{nom}.json"))
        for e in events:
            matchs.add(e["matchId"])
            x, y = e["positions"][0]["x"], e["positions"][0]["y"]
            dx, dy = (100 - x) * 1.05, (50 - y) * 0.68
            d = math.hypot(dx, dy)
            if e["eventId"] == 10:
                t = {g["id"] for g in e["tags"]}
                yy = (y - 50) * 0.68
                ouv = math.degrees(abs(math.atan2(3.66 - yy, dx) - math.atan2(-3.66 - yy, dx))) if dx > 0 else 180.0
                bd = next(n for n, lo, hi in BANDES_D if lo <= d < hi)
                bo = next(n for n, lo, hi in BANDES_O if lo <= ouv < hi)
                tirs[bd] += 1
                tirs[bo] += 1
                croises[(bd, bo)] += 1
                if 101 in t:
                    buts[bd] += 1
                    buts[bo] += 1
                    croises_b[(bd, bo)] += 1
                if 1801 in t:
                    cadres[bd] += 1
                    cadres[bo] += 1
            elif e["eventId"] == 3 and e["subEventId"] in (31, 32, 33):
                bd = "a 35 m ou moins" if d <= 35.0 else ("35 a 45 m" if d <= 45.0 else "plus de 45 m")
                cf[(bd, e["subEventId"])] += 1
    m = len(matchs)
    total = sum(tirs[n] for n, _, _ in BANDES_D)
    print(f"{m} matchs, {total} tirs de jeu ouvert, {total / m / 2:.2f} par equipe et par match, {sum(buts[n] for n, _, _ in BANDES_D)} buts")
    print("\nPar distance : tirs par equipe et par match ; part des tirs ; buts par tir [Wilson 95 %] ; cadres par tir")
    for n, _, _ in BANDES_D:
        print(f"  {n:15s} {tirs[n] / m / 2:6.2f} ; {100 * tirs[n] / total:5.1f} % ; buts {txt(buts[n], tirs[n])} ; cadres {txt(cadres[n], tirs[n])}")
    print("\nPar ouverture de l'angle sous lequel on voit le but (tout petit angle = tir tres decale) : meme lecture")
    for n, _, _ in BANDES_O:
        print(f"  {n:26s} {tirs[n] / m / 2:6.2f} ; {100 * tirs[n] / total:5.1f} % ; buts {txt(buts[n], tirs[n])} ; cadres {txt(cadres[n], tirs[n])}")
    print("\nDistance et ouverture croisees : tirs par equipe et par match ; buts par tir")
    for n, _, _ in BANDES_D:
        for o, _, _ in BANDES_O:
            k = croises[(n, o)]
            if k:
                print(f"  {n:15s} {o:26s} {k / m / 2:6.3f} ; buts {txt(croises_b[(n, o)], k)}")
    loin_ou_ferme = sum(croises[(n, o)] for n, _, _ in BANDES_D for o, lo, hi in BANDES_O if n in ("25 a 30 m", "30 m et plus") or hi <= 15)
    buts_lf = sum(croises_b[(n, o)] for n, _, _ in BANDES_D for o, lo, hi in BANDES_O if n in ("25 a 30 m", "30 m et plus") or hi <= 15)
    print(f"\nTirs a 25 m ou plus, ou d'ouverture sous 15 degres : {loin_ou_ferme / m / 2:.2f} par equipe et par match ({100 * loin_ou_ferme / total:.1f} % des tirs), buts {txt(buts_lf, loin_ou_ferme)}")
    print("\nCoups francs (eventId 3) par lieu de depart : par equipe et par match ; part de passes, de centres, de tirs directs")
    for bd in ("a 35 m ou moins", "35 a 45 m", "plus de 45 m"):
        p, c, t = cf[(bd, 31)], cf[(bd, 32)], cf[(bd, 33)]
        s = p + c + t
        print(f"  {bd:16s} {s / m / 2:6.2f} ; passes {txt(p, s)} ; centres {txt(c, s)} ; tirs directs {txt(t, s)}")
    print("\nButs marques directement par un centre ou une passe, sans tir : non observables (aucun tag de but hors tirs, penaltys et coups francs directs) ; voir l'en-tete.")


main()
