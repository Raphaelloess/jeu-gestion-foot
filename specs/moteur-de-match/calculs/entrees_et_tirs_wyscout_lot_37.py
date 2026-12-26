#!/usr/bin/env python3
"""Lot 37 : combien de tirs par passe qui arrive dans le dernier tiers, dans la surface ? (réel : Wyscout ouvert 2017-18, cinq championnats)

Usage : python3 -I specs/moteur-de-match/calculs/entrees_et_tirs_wyscout_lot_37.py /tmp/wyscout
Par équipe et par match : passes (eventId 8, tous sous-types sauf touches, corners, coups francs, dégagements, centres) ; leur arrivée
(positions[1]) dans le dernier tiers (x >= 66,7 sur 100), dans la surface (x >= 84,3, y de 20,4 à 79,6) ; la réussite (tag 1801 = précise) ;
les tirs (eventId 10). Les centres (« Cross », sous-événement 80) sont comptés à part. Le rapport tirs / passes précises arrivant
dans la surface est le « rendement de la surface ».
Positions de 0 à 100 ; x vers le but attaqué. Surface : 16,5 m sur 105 = 15,7 ; 20,16 m sur 68 = 29,6 % de la largeur.
"""
import json
import sys
from collections import Counter

DOSSIER = sys.argv[1] if len(sys.argv) > 1 else "/tmp/wyscout"
n = Counter()
matchs = set()
for nom in ("England", "France", "Germany", "Italy", "Spain"):
    for e in json.load(open(f"{DOSSIER}/events_{nom}.json")):
        matchs.add(e["matchId"])
        if e["eventId"] == 10:
            n["tirs"] += 1
            continue
        if e["eventId"] != 8 or e["subEventId"] in (80,) or len(e["positions"]) < 2:
            if e["eventId"] == 8 and e["subEventId"] == 80:
                n["centres"] += 1
            continue
        if e["subEventId"] not in (83, 84, 85, 86, 82):   # Simple pass, High pass, Launch, Smart pass, Head pass ; 81 = Hand pass exclu
            continue
        precise = any(t["id"] == 1801 for t in e["tags"])
        x0, y0 = e["positions"][0]["x"], e["positions"][0]["y"]
        x1, y1 = e["positions"][1]["x"], e["positions"][1]["y"]
        n["passes"] += 1
        n["precises"] += int(precise)
        if x1 >= 66.7:
            n["arrive_tiers"] += 1
            n["arrive_tiers_ok"] += int(precise)
        if x1 >= 84.3 and 20.4 <= y1 <= 79.6:
            n["arrive_surface"] += 1
            n["arrive_surface_ok"] += int(precise)
            if not (x0 >= 84.3 and 20.4 <= y0 <= 79.6):
                n["entre_surface"] += 1
                n["entre_surface_ok"] += int(precise)
m = len(matchs) * 2
print(f"{len(matchs)} matchs")
for k in ("passes", "precises", "arrive_tiers", "arrive_tiers_ok", "arrive_surface", "arrive_surface_ok", "entre_surface", "entre_surface_ok", "centres", "tirs"):
    print(f"{k} : {n[k] / m:.2f} par équipe et par match")
print(f"tirs par passe précise arrivant dans le dernier tiers : {n['tirs'] / n['arrive_tiers_ok']:.3f}")
print(f"tirs par passe précise arrivant dans la surface : {n['tirs'] / n['arrive_surface_ok']:.3f}")
print(f"tirs par passe précise entrant dans la surface : {n['tirs'] / n['entre_surface_ok']:.3f}")
