#!/usr/bin/env python3
"""Lot 64 : dans le réel (Wyscout ouvert 2017-18, cinq championnats, licence CC BY 4.0), le temps entre la faute (eventId 2) et le coup franc qui la suit (eventId 3 du même match, même période, l'équipe adverse du fautif),
selon la distance du coup franc au but (centre du but, x de 0 à 100 = 105 m, y de 0 à 100 = 68 m). Le délai sert à dire combien de temps la défense a pour se placer (mur, marqueurs) avant la frappe.
Ce que les données NE disent PAS : qui était où pendant ce temps.

Usage : python3 -I specs/moteur-de-match/calculs/delai_du_coup_franc_wyscout_lot_64.py /tmp/wyscout > qualite/balayage/2026-12-23/lot-64-delai-du-coup-franc-wyscout.txt

Définitions : la faute est l'événement eventId 2 ; le coup franc est le premier événement eventId 3 (sous-événements 31, 32, 33 seulement : ni corner, ni penalty, ni touche) du même match et de la même période, d'une équipe autre que
celle de la faute, qui la suit dans le fichier dans les 120 s ; délai = eventSec du coup franc moins eventSec de la faute (le « hors-jeu », qui n'est pas une faute, n'est pas pris).
"""
import json
import math
import sys
from collections import defaultdict

DOSSIER = sys.argv[1] if len(sys.argv) > 1 else "/tmp/wyscout"
FICHIERS = ["England", "France", "Germany", "Italy", "Spain"]
BANDES = [("moins de 25 m", 0, 25), ("25 a 35 m", 25, 35), ("35 a 45 m", 35, 45), ("45 m et plus", 45, 999)]


def mediane(l):
    l = sorted(l)
    n = len(l)
    return l[n // 2] if n % 2 else (l[n // 2 - 1] + l[n // 2]) / 2.0


def quantile(l, q):
    l = sorted(l)
    return l[min(len(l) - 1, int(q * len(l)))]


def main():
    delais = defaultdict(list)
    for nom in FICHIERS:
        par_match = defaultdict(list)
        for e in json.load(open(f"{DOSSIER}/events_{nom}.json")):
            if e["eventId"] in (2, 3):
                par_match[(e["matchId"], e["matchPeriod"])].append(e)
        for evts in par_match.values():
            evts.sort(key=lambda e: e["eventSec"])
            for i, e in enumerate(evts):
                if e["eventId"] != 2:
                    continue
                for f in evts[i + 1:]:
                    if f["eventSec"] - e["eventSec"] > 120:
                        break
                    if f["eventId"] == 3 and f["subEventId"] in (31, 32, 33) and f["teamId"] != e["teamId"]:
                        x, y = f["positions"][0]["x"], f["positions"][0]["y"]
                        d = math.hypot((100 - x) * 1.05, (50 - y) * 0.68)
                        delais[next(n for n, lo, hi in BANDES if lo <= d < hi)].append(f["eventSec"] - e["eventSec"])
                        break
    print("Délai entre la faute et le coup franc qui la suit (secondes), par distance du coup franc au but :")
    for nom, lo, hi in BANDES:
        l = delais[nom]
        if l:
            print("  %-14s %5d coups francs : médiane %.1f s, quartiles %.1f à %.1f s, 10 %% sous %.1f s, 90 %% sous %.1f s" % (nom, len(l), mediane(l), quantile(l, 0.25), quantile(l, 0.75), quantile(l, 0.10), quantile(l, 0.90)))


if __name__ == "__main__":
    main()
