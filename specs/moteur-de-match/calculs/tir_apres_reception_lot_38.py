#!/usr/bin/env python3
"""Lot 38 : sur 100 passes réussies qui arrivent à une distance donnée du but, combien sont suivies d'un tir du receveur ? (réel et moteur,
même définition, aucune cible)

Usage :
  python3 -I specs/moteur-de-match/calculs/tir_apres_reception_lot_38.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/tir_apres_reception_lot_38.py moteur journal1.jsonl [journal2.jsonl ...]

Définition commune. Passe réussie : passe du jeu (pas de remise en jeu) reçue par un coéquipier (réel : tag 1801 « accurate » ; moteur :
issue « recue », genre « passe » ou « centre »). Point d'arrivée : réel, deuxième position de l'événement ; moteur, point vu au moment de la
réception (« point_vise »). Bande : distance du point d'arrivée au centre du but (moins de 11, 11 à 18, 18 à 25, 25 m et plus).
Suivie d'un tir : l'équipe tire (autre joueur que le passeur) au plus 4 s après le début de la passe, sans avoir joué une autre passe entre
les deux. Réel : l'heure d'un événement est celle de son début. Les événements de l'adversaire entre les deux sont ignorés.
Réel : events_*.json de Wyscout (cinq championnats, 2017-18, licence CC BY 4.0, fiche 09). Moteur : journaux `./simu match`.
"""
import json
import math
import os
import sys
from collections import defaultdict

BANDES = [("moins de 11 m", 0, 11), ("11 a 18 m", 11, 18), ("18 a 25 m", 18, 25), ("25 m et plus", 25, 999)]
FICHIERS = ["England", "France", "Germany", "Italy", "Spain"]


def bande(d):
    return next(n for n, lo, hi in BANDES if lo <= d < hi)


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * (p * (1 - p) / n + z * z / (4 * n * n)) ** 0.5
    return (100 * (c - r) / d, 100 * (c + r) / d)


def afficher(titre, recues, suivies, equipes_matchs):
    print(titre)
    print("bande ; passes reussies arrivant dans la bande par equipe et par match ; suivies d'un tir (part [Wilson 95 %]) ; tirs ainsi par equipe et par match")
    for nom, lo, hi in BANDES:
        n, k = recues[nom], suivies[nom]
        a, b = wilson(k, n)
        print(f"{nom} ; {n / equipes_matchs:.2f} ; {k} sur {n} = {100 * k / n:.1f} % [{a:.1f} ; {b:.1f}] ; {k / equipes_matchs:.2f}")


def reel(dossier):
    recues, suivies = defaultdict(int), defaultdict(int)
    matchs = 0
    for nom in FICHIERS:
        evs_all = json.load(open(f"{dossier}/events_{nom}.json"))
        par_match = defaultdict(list)
        for e in evs_all:
            par_match[e["matchId"]].append(e)
        for mid, evs in par_match.items():
            matchs += 1
            evs.sort(key=lambda e: ({"1H": 0, "2H": 1, "E1": 2, "E2": 3, "P": 4}.get(e["matchPeriod"], 5), e["eventSec"]))
            for i, e in enumerate(evs):
                if e["eventId"] != 8 or e["subEventName"] in ("Corner", "Throw in", "Goal kick", "Free Kick", "Free kick", "Goalkeeper leaving line", "Hand pass"):
                    continue
                t = {x["id"] for x in e["tags"]}
                if 1801 not in t or len(e["positions"]) < 2:
                    continue
                x, y = e["positions"][1]["x"], e["positions"][1]["y"]
                b = bande(math.hypot((100 - x) * 1.05, (50 - y) * 0.68))
                recues[b] += 1
                for j in range(i + 1, min(i + 12, len(evs))):
                    f = evs[j]
                    if f["matchPeriod"] != e["matchPeriod"] or f["eventSec"] - e["eventSec"] > 4.0:
                        break
                    if f["teamId"] != e["teamId"]:
                        continue
                    if f["eventId"] == 10 and f["playerId"] != e["playerId"]:
                        suivies[b] += 1
                    if f["eventId"] in (8, 10, 3, 2, 1):
                        break
    afficher(f"REEL : {matchs} matchs Wyscout", recues, suivies, 2 * matchs)


def moteur(chemins):
    recues, suivies = defaultdict(int), defaultdict(int)
    for chemin in chemins:
        evs = []
        sens = []
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if ligne.startswith('{"type":"evenement"'):
                    e = json.loads(ligne)
                    evs.append(e)
                    if e["genre"] == "debut_de_periode":
                        sens.append((e["pas"], e["sens"]))
        for i, e in enumerate(evs):
            if e["genre"] not in ("passe", "centre") or e.get("remise") != "non" or e["issue"] != "recue":
                continue
            s = sens[0][1][e["equipe"]]
            for p, d in sens:
                if p <= e["pas"]:
                    s = d[e["equipe"]]
            x1, y1 = e["point_vise"]
            b = bande(math.hypot(x1 - s * 52.5, y1))
            recues[b] += 1
            for f in evs[i + 1:]:
                if f["pas"] - e["pas"] > 40:
                    break
                if f.get("equipe") != e["equipe"]:
                    continue
                if f["genre"] == "tir" and f["joueur"] != e["joueur"]:
                    suivies[b] += 1
                    break
                if f["genre"] in ("passe", "centre", "tir"):
                    break
    afficher(f"MOTEUR : {len(chemins)} matchs", recues, suivies, 2 * len(chemins))


if __name__ == "__main__":
    if len(sys.argv) == 3 and sys.argv[1] == "reel":
        reel(sys.argv[2])
    elif len(sys.argv) >= 3 and sys.argv[1] == "moteur":
        moteur(sys.argv[2:])
    else:
        print(__doc__)
