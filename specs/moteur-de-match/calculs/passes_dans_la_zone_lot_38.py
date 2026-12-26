#!/usr/bin/env python3
"""Lot 38 : les passes qui partent ou arrivent à moins de 25 m du but, réel et moteur (par équipe et par match, aucune cible).

Usage :
  python3 -I specs/moteur-de-match/calculs/passes_dans_la_zone_lot_38.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/passes_dans_la_zone_lot_38.py moteur journal1.jsonl [journal2.jsonl ...]

Passe = passe ou centre du jeu (pas de remise en jeu : réel, on retire corner, touche, coup de pied de but, coup franc ; moteur, « remise » non).
Bandes de distance au centre du but (105 x 68 m) du point de départ et du point d'arrivée (réel : positions[0] et [1] ; moteur : « position » et
« point_vise ») : Z = moins de 25 m, F = 25 m et plus. Lignes : ZZ (de la zone à la zone), FZ (entrée dans la zone), ZF (sortie de la zone).
Réussie : réel tag 1801 ; moteur issue « recue ».
"""
import json
import math
import sys
from collections import defaultdict

FICHIERS = ["England", "France", "Germany", "Italy", "Spain"]
SOUS_REMISES = ("Corner", "Throw in", "Goal kick", "Free Kick", "Free kick", "Goalkeeper leaving line", "Hand pass")


def z(d):
    return "Z" if d < 25.0 else "F"


def afficher(titre, comptes, equipes_matchs):
    print(titre)
    print("trajet ; passes tentees par equipe et par match ; reussies ; part reussie")
    for cle in ("ZZ", "FZ", "ZF"):
        t, r = comptes[cle + "_t"], comptes[cle + "_r"]
        print(f"{cle} ; {t / equipes_matchs:.2f} ; {r / equipes_matchs:.2f} ; {100 * r / t:.1f} %")


def reel(dossier):
    c = defaultdict(int)
    matchs = 0
    for nom in FICHIERS:
        par_match = defaultdict(list)
        for e in json.load(open(f"{dossier}/events_{nom}.json")):
            if e["eventId"] == 8 and e["subEventName"] not in SOUS_REMISES and len(e["positions"]) >= 2:
                par_match[e["matchId"]].append(e)
        matchs += len(par_match)
        for evs in par_match.values():
            for e in evs:
                (x0, y0), (x1, y1) = [(p["x"], p["y"]) for p in e["positions"][:2]]
                a = z(math.hypot((100 - x0) * 1.05, (50 - y0) * 0.68))
                b = z(math.hypot((100 - x1) * 1.05, (50 - y1) * 0.68))
                cle = a + b
                if cle == "FF":
                    continue
                c[cle + "_t"] += 1
                if 1801 in {t["id"] for t in e["tags"]}:
                    c[cle + "_r"] += 1
    afficher(f"REEL : {matchs} matchs Wyscout", c, 2 * matchs)


def moteur(chemins):
    c = defaultdict(int)
    for chemin in chemins:
        sens = []
        evs = []
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if ligne.startswith('{"type":"evenement"'):
                    e = json.loads(ligne)
                    if e["genre"] == "debut_de_periode":
                        sens.append((e["pas"], e["sens"]))
                    elif e["genre"] in ("passe", "centre") and e.get("remise") == "non" and e.get("point_vise"):
                        evs.append(e)
        for e in evs:
            s = sens[0][1][e["equipe"]]
            for p, d in sens:
                if p <= e["pas"]:
                    s = d[e["equipe"]]
            (x0, y0), (x1, y1) = e["position"], e["point_vise"]
            cle = z(math.hypot(x0 - s * 52.5, y0)) + z(math.hypot(x1 - s * 52.5, y1))
            if cle == "FF":
                continue
            c[cle + "_t"] += 1
            if e["issue"] == "recue":
                c[cle + "_r"] += 1
    afficher(f"MOTEUR : {len(chemins)} matchs", c, 2 * len(chemins))


if __name__ == "__main__":
    if len(sys.argv) == 3 and sys.argv[1] == "reel":
        reel(sys.argv[2])
    elif len(sys.argv) >= 3 and sys.argv[1] == "moteur":
        moteur(sys.argv[2:])
    else:
        print(__doc__)
