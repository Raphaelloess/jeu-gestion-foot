#!/usr/bin/env python3
"""Lot 48 : où le moteur s'écarte-t-il du réel avant la zone de moins de 25 m ? L'entonnoir des séquences (même définition de séquence que le lot 47).

Usage :
  python3 -I specs/moteur-de-match/calculs/entonnoir_lot_48.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/entonnoir_lot_48.py moteur journal1.jsonl [journal2.jsonl ...]

Pour chaque rayon D (distance au centre du but attaqué) : « séquences qui atteignent D » = séquences (lot 47) dont un événement hors remise est une passe précise qui arrive à moins de D
ou commence à moins de D ; « passes précises qui arrivent à moins de D depuis D ou plus » (franchissements par passe) ; et « passes précises qui arrivent dans une bande ».
Toutes les sorties sont par équipe et par match. Aucune cible : ce programme sert à voir à quelle distance du but l'écart de nombre commence.
"""
import importlib.util
import json
import math
import os
import sys
from collections import defaultdict

ICI = os.path.dirname(os.path.abspath(__file__))
_spec = importlib.util.spec_from_file_location("lot48", os.path.join(ICI, "entrees_dans_la_zone_lot_48.py"))
L48 = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(L48)
L47 = L48.L47
RAYONS = (70, 60, 50, 40, 35, 30, 25, 20, 15, 10)
BANDES = ((0, 15), (15, 25), (25, 35), (35, 50), (50, 70), (70, 200))


def atteint(seqs, d):
    n = 0
    for _, evs, _, _ in seqs:
        for e in evs:
            if e["genre"] == "remise" or e["x0"] is None:
                continue
            if (e["genre"] == "passe" and e["ok"] and L47.dist_but(e["x1"], e["y1"]) < d) or L47.dist_but(e["x0"], e["y0"]) < d:
                n += 1
                break
    return n


def traiter(listes_de_periodes, equipes_matchs, titre):
    rayons = {d: 0 for d in RAYONS}
    franch = {d: 0 for d in RAYONS}
    bandes = {b: 0 for b in BANDES}
    tentees = {b: [0, 0] for b in BANDES}  # destination visée : [tentées, précises]
    sequences = 0
    passes = 0
    for norm in listes_de_periodes:
        seqs = L47.sequences(norm)
        sequences += len(seqs)
        for d in RAYONS:
            rayons[d] += atteint(seqs, d)
        for e in norm:
            if e["genre"] != "passe":
                continue
            passes += 1
            if e["x1"] is not None:
                dv = L47.dist_but(e["x1"], e["y1"])
                for b in BANDES:
                    if b[0] <= dv < b[1]:
                        tentees[b][0] += 1
                        tentees[b][1] += 1 if e["ok"] else 0
            if e["ok"] and e["x1"] is not None:
                d1 = L47.dist_but(e["x1"], e["y1"])
                d0 = L47.dist_but(e["x0"], e["y0"])
                for b in BANDES:
                    if b[0] <= d1 < b[1]:
                        bandes[b] += 1
                for d in RAYONS:
                    if d1 < d <= d0:
                        franch[d] += 1
    pm = equipes_matchs
    print(titre)
    print(f"  sequences : {sequences / pm:.2f} ; passes tentees hors remise : {passes / pm:.1f} par equipe et par match")
    print("  rayon D (m) : sequences qui atteignent D ; passes precises qui franchissent D (depart a D ou plus, arrivee a moins de D)")
    for d in RAYONS:
        print(f"    D = {d} : {rayons[d] / pm:.2f} ; {franch[d] / pm:.2f}")
    print("  passes precises qui arrivent dans la bande de distance au but (par equipe et par match) :")
    for b in BANDES:
        print(f"    de {b[0]} a {b[1]} m : {bandes[b] / pm:.2f}")
    print("  passes tentees dont la destination (arrivee ou point vise) est dans la bande : par equipe et par match ; part precise :")
    for b in BANDES:
        t, o = tentees[b]
        print(f"    de {b[0]} a {b[1]} m : {t / pm:.2f} ; {100 * o / max(t, 1):.1f} %")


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
