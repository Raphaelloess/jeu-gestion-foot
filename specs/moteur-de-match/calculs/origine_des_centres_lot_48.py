#!/usr/bin/env python3
"""Lot 48 : d'où part un centre ? Distance du départ à la ligne de but adverse (52,5 - x, repère où l'équipe attaque vers x croissant) des centres de jeu ouvert, réel et moteur, même définition.

Usage :
  python3 -I specs/moteur-de-match/calculs/origine_des_centres_lot_48.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/origine_des_centres_lot_48.py moteur journal1.jsonl [journal2.jsonl ...]

Un centre : le réel, une passe « Cross » (hors remise : les corners et coups francs sont exclus) ; le moteur, un événement « centre » sans remise. On compte aussi, pour le moteur et le réel, les
passes lobées qui partent de |y| >= 20 m (la zone large, 13,85 m de la touche : recherche/tactique/14-decision-de-centrer.md, fait 1) et arrivent à moins de 25 m du but sans être comptées centre.
Sorties : par équipe et par match, et centiles de la distance à la ligne de but (m).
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


def q(l, p):
    return l[min(len(l) - 1, int(p * len(l)))] if l else float("nan")


def traiter(periodes, pm, titre):
    centres, lobees = [], []
    for norm in periodes:
        for e in norm:
            if e["genre"] != "passe" or e["x1"] is None:
                continue
            ligne = 52.5 - e["x0"]
            if e["centre"]:
                centres.append((ligne, abs(e["y0"])))
            elif e["traj"] == "lobee" and abs(e["y0"]) >= 20.0 and L47.dist_but(e["x1"], e["y1"]) < 25.0:
                lobees.append((ligne, abs(e["y0"])))
    print(titre)
    for nom, l in (("centres (hors remise)", centres), ("passes lobees de la zone large vers la zone, non comptees centre", lobees)):
        d = sorted(x[0] for x in l)
        print(f"  {nom} : {len(l) / pm:.2f} par equipe et par match ; distance a la ligne de but : p10 {q(d, .1):.1f} ; p25 {q(d, .25):.1f} ; mediane {q(d, .5):.1f} ; p75 {q(d, .75):.1f} ; p90 {q(d, .9):.1f} ; p95 {q(d, .95):.1f} m ; "
              f"plus de 25 m de la ligne : {sum(1 for x in d if x > 25) / pm:.2f} par equipe et par match ({100 * sum(1 for x in d if x > 25) / max(len(d), 1):.1f} %)")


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
