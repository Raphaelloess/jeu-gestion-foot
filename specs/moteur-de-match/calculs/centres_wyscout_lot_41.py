#!/usr/bin/env python3
"""Lot 41 : la réussite d'un centre réel selon sa hauteur et sa longueur (Wyscout ouvert 2017-18, cinq championnats, 1 826 matchs).

Usage (données en lecture seule, lancer hors du dossier des données) :
    python3 -I specs/moteur-de-match/calculs/centres_wyscout_lot_41.py /tmp/wyscout

Définitions (celles de precision_des_passes_wyscout.py) : centre = événement « Pass » de sous-événement « Cross » (le jeu ouvert : les corners et coups francs
sont d'autres événements) ; précis = tag 1801 ; « haut » = tag 801 (les autres : à ras de terre ou sans indication) ; longueur = distance du point de départ au point
d'arrivée, en mètres (x × 1,05 ; y × 0,68) ; « dans la surface » = arrivée à x >= 100 − 16,5/1,05 et |y − 50| <= 20,16/0,68. Par équipe et par match : centres
comptés sur les équipes-matchs vus. Intervalles de Wilson à 95 %. Rien n'est jugé.
"""
import json
import math
import sys
from collections import defaultdict

PAYS = ["England", "France", "Germany", "Italy", "Spain"]


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return (100 * (c - r) / d, 100 * (c + r) / d)


def main(dossier):
    n_eq = 0
    total = [0, 0]
    haut = defaultdict(lambda: [0, 0])
    classe = defaultdict(lambda: [0, 0])
    hc = defaultdict(lambda: [0, 0])
    surface = defaultdict(lambda: [0, 0])
    hs = defaultdict(lambda: [0, 0])
    depart = defaultdict(lambda: [0, 0])
    for pays in PAYS:
        with open(f"{dossier}/events_{pays}.json", encoding="utf-8") as f:
            evenements = json.load(f)
        vus = set()
        for e in evenements:
            vus.add((e["matchId"], e["teamId"]))
            if e["eventName"] != "Pass" or e["subEventName"] != "Cross" or len(e["positions"]) < 2:
                continue
            tags = {t["id"] for t in e["tags"]}
            ok = 1801 in tags
            x0, y0, x1, y1 = e["positions"][0]["x"], e["positions"][0]["y"], e["positions"][1]["x"], e["positions"][1]["y"]
            longueur = math.hypot((x1 - x0) * 1.05, (y1 - y0) * 0.68)
            k = 0 if longueur < 15 else (1 if longueur < 25 else (2 if longueur < 35 else 3))
            h = 801 in tags
            dans = x1 >= 100 - 16.5 / 1.05 and abs(y1 - 50) <= 20.16 / 0.68
            dl = (100 - x0) * 1.05
            kd = 0 if dl < 8 else (1 if dl < 16 else (2 if dl < 24 else 3))
            for tab, cle in ((haut, h), (classe, k), (hc, (h, k)), (surface, dans), (hs, (h, dans)), (depart, kd)):
                tab[cle][0] += 1
                tab[cle][1] += ok
            total[0] += 1
            total[1] += ok
        n_eq += len(vus)
    print(f"Équipes-matchs : {n_eq} ; centres de jeu ouvert : {total[0]} ({total[0] / n_eq:.2f} par équipe et par match), précis {100 * total[1] / total[0]:.1f} % "
          f"[{wilson(total[1], total[0])[0]:.1f} ; {wilson(total[1], total[0])[1]:.1f}]\n")
    nom_classe = ["moins de 15 m", "15 à 25 m", "25 à 35 m", "plus de 35 m"]
    print("| Hauteur | centres | part | précis [Wilson 95 %] |\n|---|---|---|---|")
    for h in (True, False):
        n, k = haut[h]
        print(f"| {'haut (tag 801)' if h else 'sans le tag 801'} | {n} | {100 * n / total[0]:.1f} % | {100 * k / n:.1f} % [{wilson(k, n)[0]:.1f} ; {wilson(k, n)[1]:.1f}] |")
    print("\n| Longueur | centres | part | précis |\n|---|---|---|---|")
    for k in range(4):
        n, o = classe[k]
        print(f"| {nom_classe[k]} | {n} | {100 * n / total[0]:.1f} % | {100 * o / n:.1f} % [{wilson(o, n)[0]:.1f} ; {wilson(o, n)[1]:.1f}] |")
    print("\n| Hauteur et longueur | centres | précis |\n|---|---|---|")
    for h in (True, False):
        for k in range(4):
            n, o = hc[(h, k)]
            print(f"| {'haut' if h else 'sans tag 801'}, {nom_classe[k]} | {n} | {100 * o / n:.1f} % [{wilson(o, n)[0]:.1f} ; {wilson(o, n)[1]:.1f}] |")
    print("\n| Arrivée | centres | part | précis |\n|---|---|---|---|")
    for d in (True, False):
        n, o = surface[d]
        print(f"| {'dans la surface' if d else 'hors de la surface'} | {n} | {100 * n / total[0]:.1f} % | {100 * o / n:.1f} % [{wilson(o, n)[0]:.1f} ; {wilson(o, n)[1]:.1f}] |")
    print("\n| Hauteur, arrivée dans la surface | centres | part | précis |\n|---|---|---|---|")
    for h in (True, False):
        n, o = hs[(h, True)]
        print(f"| {'haut' if h else 'sans tag 801'}, dans la surface | {n} | {100 * n / total[0]:.1f} % | {100 * o / n:.1f} % [{wilson(o, n)[0]:.1f} ; {wilson(o, n)[1]:.1f}] |")
    print("\n| Départ, distance à la ligne de but | centres | part | précis |\n|---|---|---|---|")
    for k, nom in enumerate(["moins de 8 m", "8 à 16 m", "16 à 24 m", "plus de 24 m"]):
        n, o = depart[k]
        print(f"| {nom} | {n} | {100 * n / total[0]:.1f} % | {100 * o / n:.1f} % [{wilson(o, n)[0]:.1f} ; {wilson(o, n)[1]:.1f}] |")


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    main(sys.argv[1])
