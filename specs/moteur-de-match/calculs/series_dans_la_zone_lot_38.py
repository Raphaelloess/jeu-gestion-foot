#!/usr/bin/env python3
"""Lot 38 : combien de passes de suite une équipe joue-t-elle à moins de 25 m du but ? (réel et moteur, aucune cible)

Usage :
  python3 -I specs/moteur-de-match/calculs/series_dans_la_zone_lot_38.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/series_dans_la_zone_lot_38.py moteur journal1.jsonl [journal2.jsonl ...]

Une série = passes (et centres) du jeu consécutives d'une même équipe, chacune réussie, dont le départ ET l'arrivée sont à moins de 25 m du
centre du but (105 x 68 m) ; une passe d'une autre sorte, un événement de l'autre équipe qui est une passe, un tir, ou une passe ratée
l'arrête. On donne, par équipe et par match, le nombre de séries d'au moins 1, 2, 3 et 4 passes, et la part des passes de la zone qui sont dans une
série d'au moins 2. Réel : Wyscout (cinq championnats 2017-18, CC BY 4.0), ordre des événements du fichier trié par heure.
"""
import json
import math
import sys
from collections import defaultdict

FICHIERS = ["England", "France", "Germany", "Italy", "Spain"]
SOUS_REMISES = ("Corner", "Throw in", "Goal kick", "Free Kick", "Free kick", "Goalkeeper leaving line", "Hand pass")


def dans(d):
    return d < 25.0


def resume(titre, longueurs, equipes_matchs, passes_zone):
    print(titre)
    print("par equipe et par match : series d'au moins 1 / 2 / 3 / 4 passes reussies a moins de 25 m ; part des passes de la zone dans une serie d'au moins 2")
    s = [sum(1 for v in longueurs if v >= k) / equipes_matchs for k in (1, 2, 3, 4)]
    dans2 = sum(v for v in longueurs if v >= 2)
    print(f"{s[0]:.2f} / {s[1]:.2f} / {s[2]:.2f} / {s[3]:.2f} ; {100 * dans2 / max(1, sum(longueurs)):.1f} % ; {sum(longueurs) / equipes_matchs:.2f} passes reussies de la zone par equipe et par match")


def reel(dossier):
    longueurs, matchs = [], 0
    for nom in FICHIERS:
        par_match = defaultdict(list)
        for e in json.load(open(f"{dossier}/events_{nom}.json")):
            if e["eventId"] in (8, 10) and e["subEventName"] not in SOUS_REMISES:
                par_match[e["matchId"]].append(e)
        matchs += len(par_match)
        for evs in par_match.values():
            evs.sort(key=lambda e: ({"1H": 0, "2H": 1, "E1": 2, "E2": 3, "P": 4}.get(e["matchPeriod"], 5), e["eventSec"]))
            courant, equipe = 0, None
            for e in evs:
                zone = False
                if e["eventId"] == 8 and len(e["positions"]) >= 2 and 1801 in {t["id"] for t in e["tags"]}:
                    (x0, y0), (x1, y1) = [(p["x"], p["y"]) for p in e["positions"][:2]]
                    zone = dans(math.hypot((100 - x0) * 1.05, (50 - y0) * 0.68)) and dans(math.hypot((100 - x1) * 1.05, (50 - y1) * 0.68))
                if zone and (equipe is None or equipe == e["teamId"]):
                    courant += 1
                    equipe = e["teamId"]
                else:
                    if courant:
                        longueurs.append(courant)
                    courant, equipe = (1, e["teamId"]) if zone else (0, None)
            if courant:
                longueurs.append(courant)
    resume(f"REEL : {matchs} matchs Wyscout", longueurs, 2 * matchs, None)


def moteur(chemins):
    longueurs = []
    for chemin in chemins:
        sens, evs = [], []
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if ligne.startswith('{"type":"evenement"'):
                    e = json.loads(ligne)
                    if e["genre"] == "debut_de_periode":
                        sens.append((e["pas"], e["sens"]))
                    elif e["genre"] in ("passe", "centre", "tir") and e.get("remise", "non") == "non":
                        evs.append(e)
        courant, equipe = 0, None
        for e in evs:
            zone = False
            if e["genre"] != "tir" and e["issue"] == "recue" and e.get("point_vise"):
                s = sens[0][1][e["equipe"]]
                for p, d in sens:
                    if p <= e["pas"]:
                        s = d[e["equipe"]]
                zone = dans(math.hypot(e["position"][0] - s * 52.5, e["position"][1])) and dans(math.hypot(e["point_vise"][0] - s * 52.5, e["point_vise"][1]))
            if zone and (equipe is None or equipe == e["equipe"]):
                courant += 1
                equipe = e["equipe"]
            else:
                if courant:
                    longueurs.append(courant)
                courant, equipe = (1, e["equipe"]) if zone else (0, None)
        if courant:
            longueurs.append(courant)
    resume(f"MOTEUR : {len(chemins)} matchs", longueurs, 2 * len(chemins), None)


if __name__ == "__main__":
    if len(sys.argv) == 3 and sys.argv[1] == "reel":
        reel(sys.argv[2])
    elif len(sys.argv) >= 3 and sys.argv[1] == "moteur":
        moteur(sys.argv[2:])
    else:
        print(__doc__)
