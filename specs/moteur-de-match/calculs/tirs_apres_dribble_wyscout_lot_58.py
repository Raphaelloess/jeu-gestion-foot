#!/usr/bin/env python3
"""Lot 58 : dans le réel (Wyscout ouvert 2017-18, cinq championnats, 1 826 matchs), quelle part des tirs et des buts est précédée, par le même joueur, d'un duel d'attaque gagné au sol
(« Ground attacking duel », tag 703 « gagné ») dans les 4 s qui précèdent le tir ? Définitions écrites avant les chiffres :
 - un tir : événement « Shot » (hors penalty : sous-événement « Penalty » ; hors coup franc direct : « Free Kick Shot ») ;
 - un but : tag 101 sur le tir ; « précédé d'un dribble » : un événement « Duel » / « Ground attacking duel » du même joueur, tag 703, dont l'heure est de 0 à 4 s avant le tir (même période) ;
   « précédé d'une passe d'un partenaire dans les 8 s » : un événement « Pass » de la même équipe, d'un autre joueur, dans les 8 s avant le tir (la réception d'un ballon n'est pas écrite dans Wyscout : c'est le plus près possible de « il vient de recevoir ») ;
 - « enchaînement » : tir précédé d'un dribble gagné lui-même précédé (0 à 4 s avant le dribble) d'une passe d'un partenaire : le « contrôle, dribble, tir » du moteur, lu à l'extérieur.
Usage : python3 -I tirs_apres_dribble_wyscout_lot_58.py DOSSIER
"""
import json
import math
import os
import sys

CHAMPIONNATS = ["England", "France", "Germany", "Italy", "Spain"]


def wilson(k, n):
    if n == 0:
        return (float("nan"), float("nan"))
    z = 1.96
    p = k / n
    d = 1 + z * z / n
    c = (p + z * z / (2 * n)) / d
    h = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / d
    return (c - h, c + h)


def pc(k, n):
    lo, hi = wilson(k, n)
    return f"{100.0 * k / n:.2f} % [{100 * lo:.2f} ; {100 * hi:.2f}] ({k} sur {n})"


def tags(e):
    return {t["id"] for t in e["tags"]}


def main(dossier):
    tirs = buts = tirs_dribble = buts_dribble = tirs_enchaines = buts_enchaines = 0
    matchs = 0
    for champ in CHAMPIONNATS:
        events = json.load(open(os.path.join(dossier, f"events_{champ}.json"), encoding="utf-8"))
        par_match = {}
        for e in events:
            par_match.setdefault(e["matchId"], []).append(e)
        for ev in par_match.values():
            matchs += 1
            for i, e in enumerate(ev):
                if e["eventName"] != "Shot":
                    continue
                avant = [f for f in ev[max(0, i - 40):i] if f["matchPeriod"] == e["matchPeriod"]]
                but = 101 in tags(e)
                tirs += 1
                buts += 1 if but else 0
                dribbles = [f for f in avant if f["playerId"] == e["playerId"] and f["eventName"] == "Duel" and f["subEventName"] == "Ground attacking duel" and 703 in tags(f)
                            and 0.0 <= e["eventSec"] - f["eventSec"] <= 4.0]
                if not dribbles:
                    continue
                tirs_dribble += 1
                buts_dribble += 1 if but else 0
                d = dribbles[-1]
                passes = [f for f in avant if f["eventName"] == "Pass" and f["teamId"] == e["teamId"] and f["playerId"] != e["playerId"] and 0.0 <= d["eventSec"] - f["eventSec"] <= 4.0]
                if passes:
                    tirs_enchaines += 1
                    buts_enchaines += 1 if but else 0
    print(f"Matchs {matchs} ; tirs {tirs} ({tirs / (2.0 * matchs):.2f} par équipe et par match) ; buts {buts} ({buts / (2.0 * matchs):.2f})")
    print(f"Tirs précédés d'un duel d'attaque gagné du même joueur (4 s) : {pc(tirs_dribble, tirs)} ; buts : {pc(buts_dribble, buts)}")
    print(f"Tirs précédés d'une passe d'un partenaire puis d'un duel gagné puis du tir : {pc(tirs_enchaines, tirs)} ; buts : {pc(buts_enchaines, buts)}")
    print(f"Par équipe et par match : tirs avec dribble {tirs_dribble / (2.0 * matchs):.3f} ; tirs enchaînés {tirs_enchaines / (2.0 * matchs):.3f} ; buts enchaînés {buts_enchaines / (2.0 * matchs):.4f}")


if __name__ == "__main__":
    if len(sys.argv) != 2:
        print(__doc__)
        sys.exit(1)
    main(sys.argv[1])
