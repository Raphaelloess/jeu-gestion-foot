#!/usr/bin/env python3
"""Lot 49 : la direction des passes (avant, latérale, arrière) par tiers de départ et par bande de distance au but adverse, réel et moteur, même définition, aucune cible.

Usage (lancer hors du dossier des données, données en lecture seule) :
  python3 -I specs/moteur-de-match/calculs/direction_des_passes_lot_49.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/direction_des_passes_lot_49.py moteur journal1.jsonl [journal2.jsonl ...]

DÉFINITION (celle du lot 48, `passes_de_la_ceinture_lot_48.py`) : une passe (centres exclus, remises en jeu exclues) va « vers l'avant » quand son arrivée est à plus de 5 m plus loin en x que son départ,
« vers l'arrière » à plus de 5 m moins loin, « latérale » sinon (repère où l'équipe attaque vers x croissant, 105 x 68 m). Arrivée : positions[1] du réel (Wyscout ouvert 2017-18, cinq championnats,
1 826 matchs), point visé du moteur. Précise : tag 1801 du réel, issue « recue » du moteur. Les tiers sont ceux du lot 48 (x < -17,5 : défensif ; x < 17,5 : milieu ; sinon offensif) ; les bandes de distance
sont celles de la distance du départ au centre du but adverse (0-25, 25-35, 35-45, 45-60, 60-80, 80 m et plus).
Sorties : par équipe et par match (nombre de passes), part de chaque direction avec son intervalle à 95 % (Wilson, sur le nombre total de passes des journaux lus ; les passes d'un même match ne sont pas
indépendantes : l'intervalle est un minimum), et part précise. Les mêmes sorties : tiers puis bandes. En dernier : la part des passes qui partent de 60 m ou plus du but.
"""
import importlib.util
import json
import os
import sys
from collections import defaultdict

ICI = os.path.dirname(os.path.abspath(__file__))
_spec = importlib.util.spec_from_file_location("l48", os.path.join(ICI, "entrees_dans_la_zone_lot_48.py"))
L = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(L)
L47 = L.L47

TIERS = (("defensif", -1e9, -17.5), ("milieu", -17.5, 17.5), ("offensif", 17.5, 1e9))
BANDES = ((0, 25), (25, 35), (35, 45), (45, 60), (60, 80), (80, 200))
DIRECTIONS = ("avant", "lat", "arriere")


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = (p + z * z / (2 * n)) / d
    h = z * ((p * (1 - p) / n + z * z / (4 * n * n)) ** 0.5) / d
    return (max(0.0, c - h), min(1.0, c + h))


def direction(e):
    dx = e["x1"] - e["x0"]
    return "avant" if dx > 5 else ("arriere" if dx < -5 else "lat")


def lire(mode, args):
    """(liste de périodes d'événements normalisés, nombre de matchs)."""
    per, n = [], 0
    if mode == "moteur":
        for ch in args:
            ps, _ = L.lire_moteur(ch)
            per += ps
            n += 1
    else:
        for nom in L47.FICHIERS:
            pm = defaultdict(list)
            for e in json.load(open(f"{args[0]}/events_{nom}.json")):
                pm[(e["matchId"], e["matchPeriod"])].append(e)
            n += len({m for m, _ in pm})
            for (m, p), evs in pm.items():
                if p not in ("1H", "2H"):
                    continue
                evs.sort(key=lambda e: (e["eventSec"], e["id"]))
                per.append(L.evenements_reel(evs))
    return per, n


def tableau(per, n):
    par_tiers = defaultdict(lambda: [0, 0])
    par_bande = defaultdict(lambda: [0, 0])
    for norm in per:
        for e in norm:
            if e["genre"] != "passe" or e["x1"] is None or e["centre"]:
                continue
            dirn = direction(e)
            for nom, a, b in TIERS:
                if a <= e["x0"] < b:
                    for k in ((nom, dirn), (nom, "tout")):
                        par_tiers[k][0] += 1
                        par_tiers[k][1] += e["ok"]
            d0 = L47.dist_but(e["x0"], e["y0"])
            for b in BANDES:
                if b[0] <= d0 < b[1]:
                    for k in ((b, dirn), (b, "tout")):
                        par_bande[k][0] += 1
                        par_bande[k][1] += e["ok"]
    return par_tiers, par_bande


def afficher(titre, cles, t, equipes_matchs):
    print(titre)
    for c in cles:
        total = t[(c, "tout")][0]
        print(f"  {c} : {total / equipes_matchs:.2f} passes par equipe et par match")
        for d in DIRECTIONS:
            a, o = t[(c, d)]
            lo, hi = wilson(a, total)
            print(f"      {d:8s}: {a / equipes_matchs:7.2f} par equipe et par match, part {100 * a / max(total, 1):5.1f} % [{100 * lo:5.1f} ; {100 * hi:5.1f}], precises {100 * o / max(a, 1):5.1f} %")


def main():
    mode = sys.argv[1]
    per, n = lire(mode, sys.argv[2:])
    t_tiers, t_bandes = tableau(per, n)
    em = 2 * n
    print(f"{mode} : {n} matchs")
    afficher("PAR TIERS DE DEPART", [x[0] for x in TIERS], t_tiers, em)
    afficher("PAR BANDE DE DISTANCE DU DEPART AU BUT ADVERSE", list(BANDES), t_bandes, em)
    tot = sum(t_bandes[(b, "tout")][0] for b in BANDES)
    loin = sum(t_bandes[(b, "tout")][0] for b in BANDES if b[0] >= 60)
    print(f"Passes qui partent de 60 m ou plus du but : {loin / em:.2f} sur {tot / em:.2f} par equipe et par match ({100 * loin / max(tot, 1):.1f} %)")


if __name__ == "__main__":
    main()
