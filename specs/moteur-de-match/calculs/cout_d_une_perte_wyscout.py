#!/usr/bin/env python3
"""Ce que coûte une passe perdue, selon la zone, dans le vrai football (Wyscout ouvert 2017-18, lot 30, R238).

Usage (données en lecture seule, lancer hors du dossier des données) :
    python3 -I specs/moteur-de-match/calculs/cout_d_une_perte_wyscout.py /tmp/wyscout

Question : le moteur note une passe  p × Q(D) − w × (1 − p) × Qadv(E)  (Q et Qadv en probabilité de but). Dans le réel, que valent
Q et Qadv à la même échelle ? Mesure, sur les cinq championnats (l'Euro 2016 et la Coupe du monde 2018 sont exclus, comme pour
les fiches 09c et 10) :
- une PASSE PERDUE (tag 1802, hors centres et passes de la main) en (x ; y) d'arrivée : sa « perte » est la part des cas où
  l'ADVERSAIRE tire dans les H secondes qui suivent (H = 10 et 15), et celle où il marque ;
- une PASSE RÉUSSIE (tag 1801) arrivant en (x ; y) : la part des cas où l'ÉQUIPE DU PASSEUR tire dans les H secondes, et marque ;
- la fenêtre s'arrête à la première interruption, faute ou hors-jeu, ou au changement de période ;
- zone : le x d'arrivée vu de l'équipe qui passe (0 = son but, 100 = le but adverse), par bandes de 20.
Les buts comptent le tag 101 d'un tir. Les intervalles sont ceux de Wilson à 95 %.
"""
import json
import math
import sys
from collections import defaultdict

PAYS = ["England", "France", "Germany", "Italy", "Spain"]
FENETRES = (10.0, 15.0)
BANDES = [(0, 20), (20, 40), (40, 60), (60, 80), (80, 100.01)]


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return (100 * (c - r) / d, 100 * (c + r) / d)


def bande(x):
    for i, (a, b) in enumerate(BANDES):
        if a <= x < b:
            return i
    return len(BANDES) - 1


def main(dossier):
    # stats[(sorte, fenetre)][bande] = [tirs, buts, total]
    stats = {(s, h): [[0, 0, 0] for _ in BANDES] for s in ("perdue", "reussie") for h in FENETRES}
    for pays in PAYS:
        with open(f"{dossier}/events_{pays}.json", encoding="utf-8") as f:
            evenements = json.load(f)
        par_periode = defaultdict(list)
        for e in evenements:
            par_periode[(e["matchId"], e["matchPeriod"])].append(e)
        for liste in par_periode.values():
            liste.sort(key=lambda e: (e["eventSec"], e["id"]))
            n = len(liste)
            for i, e in enumerate(liste):
                if e["eventName"] != "Pass" or e["subEventName"] in ("Cross", "Hand pass"):
                    continue
                tags = {t["id"] for t in e.get("tags", [])}
                if 1801 in tags:
                    sorte = "reussie"
                elif 1802 in tags:
                    sorte = "perdue"
                else:
                    continue
                pos = e.get("positions", [])
                if len(pos) < 2:
                    continue
                b = bande(pos[1]["x"])
                equipe = e["teamId"]
                t0 = e["eventSec"]
                tir, but = {h: False for h in FENETRES}, {h: False for h in FENETRES}
                for j in range(i + 1, n):
                    s = liste[j]
                    dt = s["eventSec"] - t0
                    if dt > FENETRES[-1]:
                        break
                    if s["eventName"] in ("Interruption", "Foul", "Offside"):
                        break
                    if s["eventName"] == "Shot":
                        bonne = (s["teamId"] == equipe) if sorte == "reussie" else (s["teamId"] != equipe)
                        if bonne:
                            marque = any(t["id"] == 101 for t in s.get("tags", []))
                            for h in FENETRES:
                                if dt <= h:
                                    tir[h] = True
                                    but[h] = but[h] or marque
                            break
                for h in FENETRES:
                    c = stats[(sorte, h)][b]
                    c[0] += 1 if tir[h] else 0
                    c[1] += 1 if but[h] else 0
                    c[2] += 1
    for h in FENETRES:
        print(f"\n### Fenêtre de {h:.0f} s après la passe\n")
        print("| Arrivée (x vu du passeur) | Passes réussies | tir de l'équipe | but de l'équipe | Passes perdues | tir de l'adversaire | but de l'adversaire |")
        print("|---|---|---|---|---|---|---|")
        for i, (a, bb) in enumerate(BANDES):
            r, p = stats[("reussie", h)][i], stats[("perdue", h)][i]
            def f(k, nn):
                lo, hi = wilson(k, nn)
                return f"{100 * k / nn:.2f} % [{lo:.2f} ; {hi:.2f}]" if nn else "-"
            print(f"| {a} à {min(int(bb), 100)} | {r[2]} | {f(r[0], r[2])} | {f(r[1], r[2])} | {p[2]} | {f(p[0], p[2])} | {f(p[1], p[2])} |")


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    main(sys.argv[1])
