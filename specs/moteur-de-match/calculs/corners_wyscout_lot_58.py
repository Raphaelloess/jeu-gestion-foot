#!/usr/bin/env python3
"""Lot 58 : ce qui suit un corner centré dans le réel (Wyscout ouvert 2017-18, 1 826 matchs, cinq championnats). Rien ici ne touche au moteur.

Définitions (écrites avant les chiffres) :
 - un corner : événement « Free Kick » de sous-événement « Corner » ; l'équipe qui le tire est « l'attaque » ;
 - « centré » : le ballon est envoyé dans la surface (arrivée à x >= 83 et 21 <= y <= 79 en pour-cent du terrain, sens de l'attaque) ; sinon « joué à deux ou hors surface » ;
 - « le premier événement » : celui qui suit le corner dans le fichier du match (même période), à l'exclusion des « Interruption » : ce qu'on lit en premier du jeu qui suit ;
   « la première touche de l'attaque » : le premier événement de l'attaque après le corner (au plus 8 s), à l'exclusion des duels aériens : tir (de la tête ou du pied : tag 403 « tête ou corps » ; 401 et 402 pied), passe (de la tête ou autre), touche, autre ;
   « la première touche de la défense » : de même ; un dégagement est un événement « Clearance » (« Others on the ball ») ;
 - « tir direct » : le premier événement de l'attaque est un tir ; « but du corner » : un but de l'attaque dans les 10 s après le corner (tag 101, hors but contre son camp 102).
Lancer : python3 -I corners_wyscout_lot_58.py DOSSIER  (DOSSIER contient events_*.json ; les fichiers de championnats seulement, pas Euro ni Coupe du monde).
"""
import json
import os
import sys
import math
from collections import Counter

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
    if n == 0:
        return "sans objet (0 cas)"
    lo, hi = wilson(k, n)
    return f"{100.0 * k / n:.1f} % [{100 * lo:.1f} ; {100 * hi:.1f}] ({k} sur {n})"


def tags(e):
    return {t["id"] for t in e["tags"]}


def categorie(e):
    n, s, t = e["eventName"], e["subEventName"], tags(e)
    if n == "Shot":
        return "tir de la tête" if 403 in t else "tir du pied"
    if n == "Pass":
        return "passe de la tête" if s == "Head pass" or 403 in t else "passe"
    if n == "Duel":
        return "duel aérien" if s == "Air duel" else "duel au sol"
    if n == "Save attempt" or n == "Goalkeeper leaving line":
        return "gardien"
    if n == "Others on the ball":
        return "dégagement" if s == "Clearance" else ("touche" if s == "Touch" else "autre geste")
    if n == "Foul":
        return "faute"
    if n == "Offside":
        return "hors-jeu"
    return n


def main(dossier):
    corners = []
    for champ in CHAMPIONNATS:
        chemin = os.path.join(dossier, f"events_{champ}.json")
        events = json.load(open(chemin, encoding="utf-8"))
        # par match, dans l'ordre du fichier
        par_match = {}
        for e in events:
            par_match.setdefault(e["matchId"], []).append(e)
        for mid, ev in par_match.items():
            for i, e in enumerate(ev):
                if e["eventName"] == "Free Kick" and e["subEventName"] == "Corner":
                    fin = e["positions"][1] if len(e["positions"]) > 1 else None
                    centre = fin is not None and fin["x"] >= 83 and 21 <= fin["y"] <= 79
                    suite = []
                    for f in ev[i + 1:i + 40]:
                        if f["matchPeriod"] != e["matchPeriod"] or f["eventSec"] - e["eventSec"] > 10.0:
                            break
                        suite.append(f)
                    corners.append((e, centre, suite))
    print(f"Corners : {len(corners)} ; centrés dans la surface : {pc(sum(1 for c in corners if c[1]), len(corners))}")
    for nom, sel in (("centrés", [c for c in corners if c[1]]), ("joués à deux ou hors surface", [c for c in corners if not c[1]])):
        print(f"\n== Corners {nom} ({len(sel)})")
        premier = Counter()
        att = Counter()
        dfn = Counter()
        directs = 0
        buts = 0
        tirs = 0
        for e, _, suite in sel:
            hors = [f for f in suite if f["eventName"] != "Interruption"]
            if hors:
                f = hors[0]
                premier[("attaque" if f["teamId"] == e["teamId"] else "défense") + " : " + categorie(f)] += 1
            a = [f for f in hors if f["teamId"] == e["teamId"] and categorie(f) not in ("duel aérien",)]
            d = [f for f in hors if f["teamId"] != e["teamId"] and categorie(f) not in ("duel aérien",) and f["eventName"] != "Save attempt"]
            if a:
                att[categorie(a[0])] += 1
                if a[0]["eventName"] == "Shot":
                    directs += 1
            if d:
                dfn[categorie(d[0])] += 1
            if any(f["eventName"] == "Shot" and f["teamId"] == e["teamId"] for f in suite):
                tirs += 1
            if any(f["eventName"] == "Shot" and f["teamId"] == e["teamId"] and 101 in tags(f) for f in suite):
                buts += 1
        n = len(sel)
        print("  premier événement (hors interruption) : " + " ; ".join(f"{k} {pc(v, n)}" for k, v in premier.most_common()))
        na = sum(att.values())
        print(f"  première touche de l'attaque ({na}, duels aériens exclus) : " + " ; ".join(f"{k} {pc(v, na)}" for k, v in att.most_common()))
        nd = sum(dfn.values())
        print(f"  première touche de la défense ({nd}, duels aériens et arrêts exclus) : " + " ; ".join(f"{k} {pc(v, nd)}" for k, v in dfn.most_common()))
        print(f"  premier événement de l'attaque = un tir (tir direct) : {pc(directs, n)} ; un tir de l'attaque dans les 10 s : {pc(tirs, n)} ; un but dans les 10 s : {pc(buts, n)}")
        # tirs de première selon la partie du corps, parmi les tirs directs
        parties = Counter()
        for e, _, suite in sel:
            hors = [f for f in suite if f["eventName"] != "Interruption" and f["teamId"] == e["teamId"] and categorie(f) != "duel aérien"]
            if hors and hors[0]["eventName"] == "Shot":
                parties[categorie(hors[0])] += 1
        nt = sum(parties.values())
        if nt:
            print(f"  tirs directs ({nt}) : " + " ; ".join(f"{k} {pc(v, nt)}" for k, v in parties.most_common()))


if __name__ == "__main__":
    if len(sys.argv) != 2:
        print(__doc__)
        sys.exit(1)
    main(sys.argv[1])
