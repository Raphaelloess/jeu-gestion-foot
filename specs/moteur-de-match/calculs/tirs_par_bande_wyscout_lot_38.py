#!/usr/bin/env python3
"""Lot 38 : les tirs réels par bande de distance, la part contrée par bande et le délai passe-tir par bande (Wyscout ouvert 2017-18,
cinq championnats ; licence CC BY 4.0, fiche recherche/statistiques/09).

Usage : python3 -I specs/moteur-de-match/calculs/tirs_par_bande_wyscout_lot_38.py /tmp/wyscout > sortie.txt

Définitions : tir = événement Wyscout « Shot » (eventId 10 : jeu ouvert ; les coups francs et penaltys sont d'autres événements) ; distance =
distance du point de départ au centre du but (105 x 68 m, positions de 0 à 100) ; contré = tag 2101 ; tête ou corps = tag 403 ; délai passe-tir =
écart des heures de début entre la passe du partenaire qui précède (même équipe, même période, parmi les 7 événements précédents) et le tir
(l'heure d'un événement Wyscout est celle de son début : le vol de la passe est dedans). Bandes : < 11, 11 à 18, 18 à 25, >= 25 m.
"""
import json
import math
import sys
from collections import defaultdict

DOSSIER = sys.argv[1] if len(sys.argv) > 1 else "/tmp/wyscout"
FICHIERS = ["England", "France", "Germany", "Italy", "Spain"]
BANDES = [("moins de 11 m", 0, 11), ("11 a 18 m", 11, 18), ("18 a 25 m", 18, 25), ("25 m et plus", 25, 999)]


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * (p * (1 - p) / n + z * z / (4 * n * n)) ** 0.5
    return (100 * (c - r) / d, 100 * (c + r) / d)


def main():
    matchs = set()
    tirs = defaultdict(int)
    contres = defaultdict(int)
    tetes = defaultdict(int)
    delais = defaultdict(list)
    for nom in FICHIERS:
        events = json.load(open(f"{DOSSIER}/events_{nom}.json"))
        par_match = defaultdict(list)
        for e in events:
            par_match[e["matchId"]].append(e)
        for mid, evs in par_match.items():
            matchs.add(mid)
            evs.sort(key=lambda e: ({"1H": 0, "2H": 1, "E1": 2, "E2": 3, "P": 4}.get(e["matchPeriod"], 5), e["eventSec"]))
            for i, e in enumerate(evs):
                if e["eventId"] != 10:
                    continue
                t = {x["id"] for x in e["tags"]}
                x, y = e["positions"][0]["x"], e["positions"][0]["y"]
                d = math.hypot((100 - x) * 1.05, (50 - y) * 0.68)
                b = next(n for n, lo, hi in BANDES if lo <= d < hi)
                tirs[b] += 1
                if 2101 in t:
                    contres[b] += 1
                if 403 in t:
                    tetes[b] += 1
                for j in range(i - 1, max(i - 8, -1), -1):
                    p = evs[j]
                    if p["matchPeriod"] != e["matchPeriod"]:
                        break
                    if p["teamId"] == e["teamId"]:
                        if p["eventId"] == 8 and p["playerId"] != e["playerId"]:
                            delais[b].append(e["eventSec"] - p["eventSec"])
                        break
    m = len(matchs)
    total = sum(tirs.values())
    print(f"{m} matchs, {total} tirs de jeu ouvert, {total / m / 2:.2f} par equipe et par match")
    print("bande ; tirs par equipe et par match ; part des tirs ; contres (part [Wilson 95 %]) ; contres par equipe et par match ; tetes ; apres une passe : delai median, part <= 1 s, part <= 1,5 s")
    for nom, lo, hi in BANDES:
        k = contres[nom]
        n = tirs[nom]
        l, h = wilson(k, n)
        d = sorted(delais[nom])
        med = d[len(d) // 2]
        print(f"{nom} ; {n / m / 2:.2f} ; {100 * n / total:.1f} % ; {100 * k / n:.1f} % [{l:.1f} ; {h:.1f}] ; {k / m / 2:.2f} ; {100 * tetes[nom] / n:.1f} % ; "
              f"{len(d)} passes, mediane {med:.2f} s, <= 1 s {100 * sum(1 for v in d if v <= 1.0) / len(d):.1f} %, <= 1,5 s {100 * sum(1 for v in d if v <= 1.5) / len(d):.1f} %")


main()
