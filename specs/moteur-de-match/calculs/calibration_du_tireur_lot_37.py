#!/usr/bin/env python3
"""Lot 37 : la chance de but que le tireur estime (« p_estime » du journal) contre ce qui arrive (mesure sur journaux, aucune cible).

Usage : python3 -I specs/moteur-de-match/calculs/calibration_du_tireur_lot_37.py journal1.jsonl [journal2.jsonl ...]

Un tir est « but » si un événement « but » de la même équipe porte le « pas_fin » du tir (le journal écrit le but au pas où le ballon
franchit la ligne). Penaltys et coups francs directs sont exclus (le tir d'un coup de pied arrêté a son propre « p_estime »). Les bandes de
distance sont celles de la fiche recherche/statistiques/09c (distance au centre du but). Pour chaque bande : le nombre de tirs, la
moyenne des chances estimées, les buts, et l'intervalle de Wilson à 95 % de la part de buts ; puis, par tranche de chance estimée, la
part de buts. Le réel de chaque bande vient de la fiche 09c : buts par tir 26,8 %, 11,3 %, 4,7 %, 2,1 %.
"""
import json
import math
import sys
from collections import defaultdict

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402

BANDES = [(11.0, "moins de 11 m"), (18.0, "11 à 18 m"), (25.0, "18 à 25 m"), (1e9, "25 m et plus")]
REEL = {"moins de 11 m": 26.8, "11 à 18 m": 11.3, "18 à 25 m": 4.7, "25 m et plus": 2.1}
TRANCHES = [(0.02, "p < 0,02"), (0.05, "0,02 à 0,05"), (0.10, "0,05 à 0,10"), (0.20, "0,10 à 0,20"), (1.01, "0,20 et plus")]


def bande(d):
    for borne, nom in BANDES:
        if d < borne:
            return nom
    return BANDES[-1][1]


def tranche(p):
    for borne, nom in TRANCHES:
        if p < borne:
            return nom
    return TRANCHES[-1][1]


def main(chemins):
    tirs = []
    for chemin in chemins:
        sens = {"A": 1.0, "B": -1.0}
        buts = set()
        evs = []
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if not ligne.startswith('{"type":"evenement"'):
                    continue
                if '"genre":"debut_de_periode"' in ligne:
                    e = json.loads(ligne)
                    evs.append(e)
                elif '"genre":"tir"' in ligne or '"genre":"but"' in ligne:
                    evs.append(json.loads(ligne))
        sens_courant = {"A": 1.0, "B": -1.0}
        buts = {(e["pour"], e["pas"]) for e in evs if e["genre"] == "but"}
        periodes = [(e["pas"], {k: float(v) for k, v in e["sens"].items()}) for e in evs if e["genre"] == "debut_de_periode"]
        for e in evs:
            if e["genre"] != "tir" or "p_estime" not in e:
                continue
            s = periodes[0][1][e["equipe"]]
            for p, d in periodes:
                if p <= e["pas"]:
                    s = d[e["equipe"]]
            x, y = e["position"]
            dist = math.hypot(x - s * 52.5, y)
            tirs.append((bande(dist), float(e["p_estime"]), (e["equipe"], e.get("pas_fin", -1)) in buts, e["issue"] == "cadre", e.get("repli", ""), dist))
    print(f"{len(chemins)} journaux, {len(tirs)} tirs\n\n| Bande | Tirs | Chance estimée (moyenne) | Cadrés | Buts | Part de buts [Wilson 95 %] | Réel (fiche 09c) |\n|---|---|---|---|---|---|---|")
    for _, nom in BANDES:
        lot = [t for t in tirs if t[0] == nom]
        if not lot:
            continue
        k = sum(1 for t in lot if t[2])
        lo, hi = pm.wilson(k, len(lot))
        print(f"| {nom} | {len(lot)} | {100 * sum(t[1] for t in lot) / len(lot):.1f} % | {sum(1 for t in lot if t[3])} | {k} | {100 * k / len(lot):.1f} % [{lo:.1f} ; {hi:.1f}] | {REEL[nom]} % |")
    print("\n| Chance estimée | Tirs | Chance moyenne | Buts | Part de buts [Wilson 95 %] |\n|---|---|---|---|---|")
    for _, nom in TRANCHES:
        lot = [t for t in tirs if tranche(t[1]) == nom]
        if not lot:
            continue
        k = sum(1 for t in lot if t[2])
        lo, hi = pm.wilson(k, len(lot))
        print(f"| {nom} | {len(lot)} | {100 * sum(t[1] for t in lot) / len(lot):.1f} % | {k} | {100 * k / len(lot):.1f} % [{lo:.1f} ; {hi:.1f}] |")
    print("\nPar bande, tirs de 25 m et plus : choisis par R230 (repli = oui) ou par la note (repli = non)")
    for r in ("oui", "non"):
        lot = [t for t in tirs if t[0] == "25 m et plus" and t[4] == r]
        if lot:
            k = sum(1 for t in lot if t[2])
            print(f"  repli = {r} : {len(lot)} tirs, chance estimée moyenne {100 * sum(t[1] for t in lot) / len(lot):.1f} %, buts {k}")


if len(sys.argv) >= 2:
    main(sys.argv[1:])
else:
    print(__doc__)
