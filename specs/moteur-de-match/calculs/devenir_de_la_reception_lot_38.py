#!/usr/bin/env python3
"""Lot 38 : que devient une passe réussie qui arrive à moins de 25 m du but ? (réel et moteur, même définition, aucune cible)

Usage :
  python3 -I specs/moteur-de-match/calculs/devenir_de_la_reception_lot_38.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/devenir_de_la_reception_lot_38.py moteur journal1.jsonl [journal2.jsonl ...]

Après l'arrivée (réussie, à moins de 25 m du centre du but de 105 x 68 m) on cherche le PREMIER événement suivant parmi : passe, centre, tir,
dégagement, faute, hors-jeu, interruption (ballon sorti). Même équipe : passe ou centre = « elle continue », tir = « elle tire » ; équipe adverse :
passe, centre, dégagement ou tir = « elle perd le ballon » ; faute, hors-jeu, interruption = « arrêt du jeu ». Au plus 6 s ; sinon « rien dans les 6 s ».
Réel : eventId 8 (passe), 10 (tir), 7 avec sous-événement « Clearance », 2 (faute), 6 (hors-jeu), 5 (interruption) ; l'heure d'un événement est celle de son début.
Moteur : genres passe, centre, tir, degagement, faute, hors_jeu ; « ballon_mort » compte comme interruption.
"""
import json
import math
import sys
from collections import Counter, defaultdict

FICHIERS = ["England", "France", "Germany", "Italy", "Spain"]
SOUS_REMISES = ("Corner", "Throw in", "Goal kick", "Free Kick", "Free kick", "Goalkeeper leaving line", "Hand pass")
NOMS = ["elle continue (passe)", "elle tire", "elle perd le ballon", "arret du jeu", "rien dans les 6 s"]


def afficher(titre, c, equipes_matchs):
    n = sum(c.values())
    print(titre)
    print(f"passes reussies arrivant a moins de 25 m : {n / equipes_matchs:.2f} par equipe et par match")
    for k in NOMS:
        print(f"  {k} : {c[k]} ({100 * c[k] / n:.1f} %)")


def reel(dossier):
    c = Counter()
    matchs = 0
    for nom in FICHIERS:
        par_match = defaultdict(list)
        for e in json.load(open(f"{dossier}/events_{nom}.json")):
            par_match[e["matchId"]].append(e)
        matchs += len(par_match)
        for evs in par_match.values():
            evs.sort(key=lambda e: ({"1H": 0, "2H": 1, "E1": 2, "E2": 3, "P": 4}.get(e["matchPeriod"], 5), e["eventSec"]))
            for i, e in enumerate(evs):
                if e["eventId"] != 8 or e["subEventName"] in SOUS_REMISES or len(e["positions"]) < 2:
                    continue
                if 1801 not in {t["id"] for t in e["tags"]}:
                    continue
                x, y = e["positions"][1]["x"], e["positions"][1]["y"]
                if math.hypot((100 - x) * 1.05, (50 - y) * 0.68) >= 25.0:
                    continue
                res = NOMS[4]
                for f in evs[i + 1:i + 15]:
                    if f["matchPeriod"] != e["matchPeriod"] or f["eventSec"] - e["eventSec"] > 6.0:
                        break
                    meme = f["teamId"] == e["teamId"]
                    cl = f["eventId"] == 7 and f["subEventName"] == "Clearance"
                    if f["eventId"] in (8, 10) or cl:
                        res = (NOMS[1] if f["eventId"] == 10 else NOMS[0]) if meme else NOMS[2]
                        if cl and meme:
                            res = NOMS[3]
                        break
                    if f["eventId"] in (2, 5, 6):
                        res = NOMS[3]
                        break
                c[res] += 1
    afficher(f"REEL : {matchs} matchs Wyscout", c, 2 * matchs)


def moteur(chemins):
    c = Counter()
    for chemin in chemins:
        evs, sens = [], []
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if ligne.startswith('{"type":"evenement"'):
                    e = json.loads(ligne)
                    if e["genre"] == "debut_de_periode":
                        sens.append((e["pas"], e["sens"]))
                    elif e["genre"] in ("passe", "centre", "tir", "degagement", "faute", "hors_jeu", "ballon_mort"):
                        evs.append(e)
        for i, e in enumerate(evs):
            if e["genre"] not in ("passe", "centre") or e.get("remise") != "non" or e["issue"] != "recue" or not e.get("point_vise"):
                continue
            s = sens[0][1][e["equipe"]]
            for p, d in sens:
                if p <= e["pas"]:
                    s = d[e["equipe"]]
            if math.hypot(e["point_vise"][0] - s * 52.5, e["point_vise"][1]) >= 25.0:
                continue
            res = NOMS[4]
            for f in evs[i + 1:i + 15]:
                if f["pas"] - e["pas_fin"] > 60:
                    break
                if f["pas"] < e["pas_fin"]:
                    continue
                meme = f.get("equipe") == e["equipe"]
                if f["genre"] in ("passe", "centre", "tir", "degagement"):
                    if f["genre"] in ("passe", "centre") and f.get("remise", "non") != "non":
                        continue
                    res = (NOMS[1] if f["genre"] == "tir" else NOMS[0]) if meme else NOMS[2]
                    if f["genre"] == "degagement" and meme:
                        res = NOMS[3]
                    break
                res = NOMS[3]
                break
            c[res] += 1
    afficher(f"MOTEUR : {len(chemins)} matchs", c, 2 * len(chemins))


if __name__ == "__main__":
    if len(sys.argv) == 3 and sys.argv[1] == "reel":
        reel(sys.argv[2])
    elif len(sys.argv) >= 3 and sys.argv[1] == "moteur":
        moteur(sys.argv[2:])
    else:
        print(__doc__)
