#!/usr/bin/env python3
"""Lot 64 : dans le réel (Wyscout ouvert 2017-18, cinq championnats, licence CC BY 4.0, fiche recherche/statistiques/09), le coup franc proche par tranche de distance fine : part de tirs directs, de centres et de passes,
tirs directs par équipe et par match, et ce qu'ils donnent (cadrés, buts). Complète le lot 63 (qui donnait « 35 m ou moins » d'un bloc : 35,5 % de tirs directs).
Ce que les données NE disent PAS : le mur (aucune position d'autre joueur que le tireur), le marquage, l'emplacement des attaquants.

Usage : python3 -I specs/moteur-de-match/calculs/coups_francs_wyscout_lot_64.py /tmp/wyscout > qualite/balayage/2026-12-23/lot-64-reel-wyscout.txt

Définitions (celles du lot 63) : coup franc = eventId 3 : sous-événement 31 « Free Kick » (passe), 32 « Free kick cross » (centre), 33 « Free kick shot » (tir direct) ; distance du point de départ au centre du but
(x de 0 à 100 vers le but adverse = 105 m, y de 0 à 100 = 68 m) ; but = tag 101 ; cadré = tag 1801 ; un tir direct de coup franc est « cadré » s'il porte le tag 1801 ou 101.
"""
import json
import math
import sys
from collections import defaultdict

DOSSIER = sys.argv[1] if len(sys.argv) > 1 else "/tmp/wyscout"
FICHIERS = ["England", "France", "Germany", "Italy", "Spain"]
BANDES = [("moins de 20 m", 0, 20), ("20 a 25 m", 20, 25), ("25 a 30 m", 25, 30), ("30 a 35 m", 30, 35), ("35 a 45 m", 35, 45)]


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
    cf = defaultdict(int)
    buts = defaultdict(int)
    cadres = defaultdict(int)
    for nom in FICHIERS:
        for e in json.load(open(f"{DOSSIER}/events_{nom}.json")):
            matchs.add(e["matchId"])
            if e["eventId"] != 3:
                continue
            x, y = e["positions"][0]["x"], e["positions"][0]["y"]
            d = math.hypot((100 - x) * 1.05, (50 - y) * 0.68)
            bande = next((n for n, lo, hi in BANDES if lo <= d < hi), None)
            if bande is None:
                continue
            sub = e["subEventId"]
            cf[(bande, sub)] += 1
            if sub == 33:
                t = {g["id"] for g in e["tags"]}
                if 101 in t:
                    buts[bande] += 1
                if 1801 in t or 101 in t:
                    cadres[bande] += 1
    n = len(matchs)
    print("%d matchs, coups francs par tranche de distance (par équipe et par match ; part de passes, de centres, de tirs directs ; tirs directs cadrés et buts)" % n)
    for nom, lo, hi in BANDES:
        p, c, t = cf[(nom, 31)], cf[(nom, 32)], cf[(nom, 33)]
        tot = p + c + t
        print("  %-14s %.2f coups francs ; passes %s ; centres %s ; tirs directs %s ; %.2f tirs directs par équipe et par match" % (nom, tot / n / 2, txt(p, tot), txt(c, tot), txt(t, tot), t / n / 2))
        if t:
            print("  %-14s   tirs directs : cadrés %s, buts %s" % ("", txt(cadres[nom], t), txt(buts[nom], t)))
    tout = sum(cf[(nom, 33)] for nom, lo, hi in BANDES[:4])
    print("À 35 m ou moins : %d tirs directs, %.2f par équipe et par match, %d buts (%s)" % (tout, tout / n / 2, sum(buts[nom] for nom, lo, hi in BANDES[:4]), txt(sum(buts[nom] for nom, lo, hi in BANDES[:4]), tout)))


if __name__ == "__main__":
    main()
