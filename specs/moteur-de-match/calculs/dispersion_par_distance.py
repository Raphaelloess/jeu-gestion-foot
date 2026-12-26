#!/usr/bin/env python3
"""Lot 27, R232 : la part de tirs cadrés par bande de distance que donne la dispersion du moteur, pour des tirs lus dans des journaux.

Pour chaque tir du jeu (ni tête, ni penalty, ni coup franc) des journaux donnés : sa distance au centre du but, sa vitesse,
sa surface (intérieur ou cou-de-pied) et le point visé. On rejoue le modèle de dispersion du moteur (R131 : écart-type en
degrés = sigma_ref × (v / 18)^exposant × T × coefficient × E × facteur de distance ; R159 : la montée), sur la même grille de
14 × 14 nœuds que R133 (poids entiers de ModeleDuTir.Poids), et on compte la masse des nœuds dont le ballon franchit la
ligne entre les poteaux et sous la barre. Le résultat est la part de cadrés d'un tir NON CONTRÉ de cette bande, à comparer à
la part réelle de recherche/statistiques/09c-wyscout-tirs-par-distance.md (49, 39, 30, 25 %, contrés compris dans les non
cadrés) : cela donne le facteur de distance qui rapproche la dispersion du réel, sans rejouer de match.
Aucun tir n'est modifié : c'est un calcul sur ce que le moteur a joué. Le pied faible, la pression (E) et les tirs contrés
ne sont pas rejoués : E est un paramètre (--e).

Usage, depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/dispersion_par_distance.py --e 1.2 --proche 11 --lointaine 30 --facteur 0.45 jeu/sorties/matchs/match-3.journal.jsonl ...
"""
import argparse
import json
import math

Z = [-3.0, -2.75, -2.25, -1.75, -1.25, -0.75, -0.25, 0.25, 0.75, 1.25, 1.75, 2.25, 2.75, 3.0]
W = [135, 486, 1654, 4406, 9185, 14988, 19146, 19146, 14988, 9185, 4406, 1654, 486, 135]
TOTAL = 100000 * 100000
VREF, SIGMA_H, SIGMA_V, EXP_H, EXP_V, COU_DE_PIED, MONTEE = 18.0, 2.0, 0.7, 0.505, 2.06, 1.225, 0.91
BANDES = [(0, 11), (11, 18), (18, 25), (25, 99)]
REEL = [49, 39, 30, 25]


def facteur_de_distance(d, proche, lointaine, facteur):
    if d <= proche:
        return 1.0
    if d >= lointaine:
        return facteur
    return 1.0 + (facteur - 1.0) * (d - proche) / (lointaine - proche)


def part_cadree(x, y, v, surface, vise_y, vise_h, coefficient, e, f):
    d_x = 52.5 - abs(x)
    d_sol = math.hypot(d_x, vise_y - y)
    sh = SIGMA_H * (v / VREF) ** EXP_H * (COU_DE_PIED if surface == "cou_de_pied" else 1.0) * coefficient * f * e
    sv = SIGMA_V * (v / VREF) ** EXP_V * (COU_DE_PIED if surface == "cou_de_pied" else 1.0) * coefficient * f * e
    montee = MONTEE * (v / VREF) ** EXP_V
    cap = math.atan2(vise_y - y, d_x)
    elev = math.atan2(vise_h, d_sol)
    masse = 0
    for i, zi in enumerate(Z):
        ang = cap + math.radians(zi * sh)
        if math.cos(ang) <= 0:
            continue
        y_f = y + d_x * math.tan(ang)
        if abs(y_f) >= 3.66:
            continue
        for k, zk in enumerate(Z):
            el = elev + math.radians(zk * sv + montee)
            h = max(0.0, math.hypot(d_x, y_f - y) * math.tan(el))
            if h < 2.44:
                masse += W[i] * W[k]
    return masse / TOTAL


def lire(chemins):
    tirs = []
    for ch in chemins:
        with open(ch, encoding="utf-8") as fichier:
            for ligne in fichier:
                if not ligne.startswith('{"type":"evenement"') or '"genre":"tir"' not in ligne:
                    continue
                e = json.loads(ligne)
                if e["genre"] != "tir" or e.get("partie") == "tete" or e.get("remise") or "vitesse" not in e:
                    continue
                x, y = e["position"]
                tirs.append((x, y, e["vitesse"], e.get("surface", "interieur"), e["vise_but"][0], e["vise_but"][1], e["issue"]))
    return tirs


def main():
    p = argparse.ArgumentParser()
    p.add_argument("journaux", nargs="+")
    p.add_argument("--e", type=float, default=1.2)
    p.add_argument("--coefficient", type=float, default=8.0)
    p.add_argument("--proche", type=float, default=11.0)
    p.add_argument("--lointaine", type=float, default=30.0)
    p.add_argument("--facteur", type=float, nargs="+", default=[1.0])
    a = p.parse_args()
    tirs = lire(a.journaux)
    print(f"{len(tirs)} tirs du jeu lus ; E = {a.e} ; coefficient {a.coefficient}")
    for facteur in a.facteur:
        ligne = f"facteur lointain {facteur:4.2f} :"
        for (lo, hi), reel in zip(BANDES, REEL):
            sel = [t for t in tirs if lo <= math.hypot(52.5 - abs(t[0]), t[1]) < hi]
            if not sel:
                continue
            moyenne = sum(part_cadree(t[0], t[1], t[2], t[3], t[4], t[5], a.coefficient, a.e,
                                      facteur_de_distance(math.hypot(52.5 - abs(t[0]), t[1]), a.proche, a.lointaine, facteur)) for t in sel) / len(sel)
            observe = sum(t[6] == "cadre" for t in sel) / len(sel)
            ligne += f"  {lo}-{hi} m : modèle {100 * moyenne:4.1f} % (joué {100 * observe:4.1f} %, réel {reel} %, n={len(sel)})"
        print(ligne)


if __name__ == "__main__":
    main()
