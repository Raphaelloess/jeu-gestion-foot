#!/usr/bin/env python3
"""Lot 48 : d'où partent les passes qui visent la zone de moins de 25 m du but ? Passes tentées (hors remise), par bande de distance au but du départ, vers la zone ou non (réel et moteur, même définition).

Usage :
  python3 -I specs/moteur-de-match/calculs/passes_vers_la_zone_lot_48.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/passes_vers_la_zone_lot_48.py moteur journal1.jsonl [journal2.jsonl ...]

Pour chaque bande de départ (distance au centre du but attaqué) : passes tentées par équipe et par match, part de celles dont la destination (arrivée du réel, point visé du moteur) est à moins de 25 m
(« vers la zone »), part précise de celles-là ; et, pour les passes qui partent de la zone, la même chose. Passes centres comprises, remises exclues (lot 47).
"""
import importlib.util
import json
import os
import sys
from collections import defaultdict

ICI = os.path.dirname(os.path.abspath(__file__))
_spec = importlib.util.spec_from_file_location("lot48", os.path.join(ICI, "entrees_dans_la_zone_lot_48.py"))
L48 = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(L48)
L47 = L48.L47
DEPARTS = ((0, 25), (25, 30), (30, 35), (35, 45), (45, 60), (60, 200))


def traiter(periodes, pm, titre):
    t = {b: [0, 0, 0] for b in DEPARTS}  # tentées, vers la zone, précises vers la zone
    for norm in periodes:
        for e in norm:
            if e["genre"] != "passe" or e["x1"] is None:
                continue
            d0 = L47.dist_but(e["x0"], e["y0"])
            d1 = L47.dist_but(e["x1"], e["y1"])
            for b in DEPARTS:
                if b[0] <= d0 < b[1]:
                    t[b][0] += 1
                    if d1 < 25:
                        t[b][1] += 1
                        t[b][2] += 1 if e["ok"] else 0
    print(titre)
    # La direction des passes tentées, par bande de départ : avant (arrivée à plus de 5 m plus près de la ligne de but adverse que le départ, mesure en x), arrière (plus de 5 m plus loin), latérale ; gain moyen en x.
    dirs = {b: [0, 0, 0, 0, 0.0, 0.0] for b in DEPARTS}  # avant, latérale, arrière, total, somme du gain en x, somme de la longueur
    for norm in periodes:
        for e in norm:
            if e["genre"] != "passe" or e["x1"] is None:
                continue
            d0 = L47.dist_but(e["x0"], e["y0"])
            gain = e["x1"] - e["x0"]
            longueur = ((e["x1"] - e["x0"]) ** 2 + (e["y1"] - e["y0"]) ** 2) ** 0.5
            for b in DEPARTS:
                if b[0] <= d0 < b[1]:
                    k = dirs[b]
                    k[0 if gain > 5 else (2 if gain < -5 else 1)] += 1
                    k[3] += 1
                    k[4] += gain
                    k[5] += longueur
    for b in DEPARTS:
        k = dirs[b]
        print(f"  direction, depart a {b[0]}-{b[1]} m : {k[3] / pm:.2f} passes ; avant {100 * k[0] / max(k[3], 1):.1f} % ; laterale {100 * k[1] / max(k[3], 1):.1f} % ; arriere {100 * k[2] / max(k[3], 1):.1f} % ; gain moyen en x {k[4] / max(k[3], 1):.2f} m ; longueur moyenne {k[5] / max(k[3], 1):.1f} m")
    for b in DEPARTS:
        a, v, o = t[b]
        print(f"  depart a {b[0]}-{b[1]} m : {a / pm:.2f} passes tentees ; vers la zone {v / pm:.2f} ({100 * v / max(a, 1):.1f} %) ; precises {100 * o / max(v, 1):.1f} %")


def reel(dossier):
    periodes, matchs = [], 0
    for nom in L47.FICHIERS:
        par_match = defaultdict(list)
        for e in json.load(open(f"{dossier}/events_{nom}.json")):
            par_match[(e["matchId"], e["matchPeriod"])].append(e)
        matchs += len({m for m, _ in par_match})
        for (m, p), evs in par_match.items():
            if p not in ("1H", "2H"):
                continue
            evs.sort(key=lambda e: (e["eventSec"], e["id"]))
            periodes.append(L48.evenements_reel(evs))
    traiter(periodes, 2 * matchs, f"REEL : {matchs} matchs Wyscout")


def moteur(chemins):
    periodes = []
    for c in chemins:
        ps, _ = L48.lire_moteur(c)
        periodes += ps
    traiter(periodes, 2 * len(chemins), f"MOTEUR : {len(chemins)} matchs")


if __name__ == "__main__":
    if len(sys.argv) == 3 and sys.argv[1] == "reel":
        reel(sys.argv[2])
    elif len(sys.argv) >= 3 and sys.argv[1] == "moteur":
        moteur(sys.argv[2:])
    else:
        print(__doc__)
