#!/usr/bin/env python3
"""Lot 46 : ce que le réel dit de l'exécution d'une passe : précision par distance et par direction, part des passes ratées dont le
ballon sort, part des passes ratées reprises par l'adversaire, passes courtes dans la surface (Wyscout ouvert 2017-18, cinq championnats).

Usage (données en lecture seule, lancer hors du dossier des données) :
    python3 -I specs/moteur-de-match/calculs/reel_wyscout_lot_46.py /tmp/wyscout

Définitions (les mêmes que precision_des_passes_wyscout.py, fiche recherche/statistiques/10) :
- Passe : eventName « Pass », hors sous-type « Cross » (centre) et « Hand pass ». Précise : tag 1801 ; imprécise : tag 1802.
- Trajectoire : « haute » pour « High pass », « Launch » et « Head pass » ; « sol » pour « Simple pass » et « Smart pass ».
- Positions : 0 à 100 ; mètres : x * 1,05, y * 0,68. Direction : gain en x vers le but attaqué, > 10 m avant, < -10 m arrière.
- Surface adverse : x d'arrivée au-delà de 100 - 16,5 / 1,05 et y entre 50 - 20,16 / 0,68 et 50 + 20,16 / 0,68.
- Ce qui suit une passe imprécise : l'événement suivant de la même période, dans l'ordre (eventSec, id), s'il a lieu à 6 s ou moins :
  « sortie » si c'est une « Interruption » (ballon sorti, sifflet) ; « hors-jeu » si c'est un « Offside » ; « interception » si c'est un
  événement de l'autre équipe qui porte le tag 1401 (interception) ; « adversaire » pour tout autre événement de l'autre équipe ;
  « même équipe » pour un événement de l'équipe du passeur ; « rien à 6 s » sinon. L'ordre des événements de Wyscout est une lecture,
  pas une mesure de qui touche le ballon : ordre de grandeur, jamais une cible. Le tag 1401 de l'adversaire est la définition de
  l'interception du réel dans ce dépôt (fiche 10 des interceptions).
"""
import json
import math
import sys
from collections import defaultdict

PAYS = ["England", "France", "Germany", "Italy", "Spain"]
BANDES = [(0, 5), (5, 10), (10, 15), (15, 20), (20, 25), (25, 30), (30, 40), (40, 200)]
FENETRE = 6.0


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return (100 * (c - r) / d, 100 * (c + r) / d)


def bande(d):
    for lo, hi in BANDES:
        if lo <= d < hi:
            return f"{lo} à {hi} m" if hi < 200 else f"{lo} m et plus"
    return "?"


def bande_moteur(d):
    """Les bandes de longueur de mesure_lot_46.py (le moteur), pour comparer zone par zone."""
    for lo, hi in ((0, 10), (10, 15), (15, 20), (20, 30), (30, 40), (40, 999)):
        if lo <= d < hi:
            return f"{lo:02d} à {hi} m" if hi < 999 else f"{lo} m et plus"


def direction(gain):
    return "avant" if gain > 10 else ("arrière" if gain < -10 else "latérale")


def case(k, n):
    if n == 0:
        return "-"
    lo, hi = wilson(k, n)
    return f"{100 * k / n:.1f} % ({k}/{n}) [{lo:.1f} ; {hi:.1f}]"


def main(dossier):
    prec = defaultdict(lambda: [0, 0])      # clé -> [précises, total]
    suite = defaultdict(lambda: defaultdict(int))   # clé -> {sortie, adversaire, même équipe, rien} pour les imprécises
    matchs = set()
    for pays in PAYS:
        with open(f"{dossier}/events_{pays}.json", encoding="utf-8") as f:
            evenements = json.load(f)
        par_periode = defaultdict(list)
        for e in evenements:
            matchs.add(e["matchId"])
            par_periode[(e["matchId"], e["matchPeriod"])].append(e)
        for liste in par_periode.values():
            liste.sort(key=lambda e: (e["eventSec"], e["id"]))
            for i, e in enumerate(liste):
                if e["eventName"] != "Pass" or e["subEventName"] in ("Cross", "Hand pass"):
                    continue
                tags = {t["id"] for t in e["tags"]}
                if 1801 in tags:
                    ok = True
                elif 1802 in tags:
                    ok = False
                else:
                    continue
                if len(e["positions"]) < 2:
                    continue
                p0, p1 = e["positions"][0], e["positions"][1]
                dx, dy = (p1["x"] - p0["x"]) * 1.05, (p1["y"] - p0["y"]) * 0.68
                d = math.hypot(dx, dy)
                traj = "haute" if e["subEventName"] in ("High pass", "Launch", "Head pass") else "sol"
                dr = direction(dx)
                dans_surface = p1["x"] > 100 - 16.5 / 1.05 and abs(p1["y"] - 50) < 20.16 / 0.68
                cles = [("tout",), ("distance", bande(d)), ("trajectoire", traj), ("distance x trajectoire", bande(d), traj),
                        ("direction", dr), ("distance x direction", bande(d), dr), ("direction x trajectoire", dr, traj),
                        ("bandes du moteur x trajectoire", bande_moteur(d), traj)]
                # arrivée à moins de 25 m du centre du but attaqué (le but est en (100 ; 50) dans les coordonnées de Wyscout)
                if math.hypot((100 - p1["x"]) * 1.05, (50 - p1["y"]) * 0.68) < 25.0:
                    cles.append(("arrivée à moins de 25 m du but", traj))
                    cles.append(("arrivée à moins de 25 m du but", f"{bande(d)} / {traj}"))
                    cles.append(("bandes du moteur, arrivée à moins de 25 m du but", f"{bande_moteur(d)} / {traj}"))
                if dans_surface:
                    cles.append(("dans la surface adverse", bande(d)))
                    cles.append(("dans la surface adverse", "toutes"))
                for c in cles:
                    prec[c][1] += 1
                    if ok:
                        prec[c][0] += 1
                if not ok:
                    nature = "rien à 6 s"
                    if i + 1 < len(liste):
                        s = liste[i + 1]
                        if s["eventSec"] - e["eventSec"] <= FENETRE:
                            if s["eventName"] == "Interruption":
                                nature = "sortie"
                            elif s["eventName"] == "Offside":
                                nature = "hors-jeu"
                            elif s["teamId"] != e["teamId"]:
                                nature = "interception" if any(t["id"] == 1401 for t in s["tags"]) else "adversaire"
                            else:
                                nature = "même équipe"
                    for c in cles:
                        suite[c][nature] += 1
    print(f"Matchs : {len(matchs)} ; passes lues (hors centres et passes de la main) : {prec[('tout',)][1]}")
    print("\n### Précision par distance, trajectoire, direction (Wilson 95 %)\n")
    for titre in ("tout", "trajectoire", "distance", "direction", "distance x trajectoire", "distance x direction", "direction x trajectoire", "dans la surface adverse", "arrivée à moins de 25 m du but", "bandes du moteur x trajectoire", "bandes du moteur, arrivée à moins de 25 m du but"):
        print(f"\n{titre} :")
        for c in sorted(k for k in prec if k[0] == titre):
            k, n = prec[c]
            print(f"  {' / '.join(c[1:]) or 'toutes'} : {case(k, n)}")
    print("\n### Ce qui suit une passe imprécise (part des imprécises ; part de toutes les passes)\n")
    for titre in ("tout", "trajectoire", "distance", "distance x trajectoire", "direction", "dans la surface adverse", "arrivée à moins de 25 m du but"):
        print(f"\n{titre} :")
        for c in sorted(k for k in suite if k[0] == titre):
            k, n = prec[c]
            rates = n - k
            s = suite[c]
            morceaux = ", ".join(f"{nom} {100 * s[nom] / rates:.1f} % ({100 * s[nom] / n:.2f} % des passes)" for nom in ("sortie", "hors-jeu", "interception", "adversaire", "même équipe", "rien à 6 s"))
            print(f"  {' / '.join(c[1:]) or 'toutes'} : {rates} imprécises sur {n} : {morceaux}")


if __name__ == "__main__":
    if len(sys.argv) != 2:
        print(__doc__)
        sys.exit(1)
    main(sys.argv[1])
