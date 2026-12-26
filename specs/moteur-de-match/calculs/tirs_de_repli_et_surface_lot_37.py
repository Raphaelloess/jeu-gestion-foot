#!/usr/bin/env python3
"""Lot 37 : pour chaque tir « de repli » de R230 (champ « repli » = « oui » du journal), le nombre de défenseurs de champ dans la surface de réparation.

Usage : python3 -I specs/moteur-de-match/calculs/tirs_de_repli_et_surface_lot_37.py journal1.jsonl [journal2.jsonl ...]
Les journaux doivent contenir les trames (sans « --sans-positions »). Le nombre est lu sur la trame du pas d'avant le tir (l'événement est écrit
à sa fin) ; la surface est celle du but visé : à moins de 16,5 m de la ligne de but, à moins de 20,16 m de l'axe ; le gardien (numéro 1) ne compte pas.
Le sens d'attaque est lu dans « debut_de_periode ». Sortie : une ligne par tir, puis le résumé (tirs de repli, dont surface vide / 1 à 2 / 3 ou plus).
"""
import json
import sys


def tirs_de_repli(chemin):
    trames, evenements, sens = {}, [], {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            e = json.loads(ligne)
            t = e.get("type")
            if t == "trame":
                trames[e["pas"]] = e
            elif t == "evenement":
                evenements.append(e)
                if e["genre"] == "debut_de_periode":
                    sens[e["issue"]] = (e["pas"], e["sens"])
    debut2 = sens["periode_2"][0]
    sortie = []
    for e in evenements:
        if e["genre"] != "tir" or e.get("repli") != "oui":
            continue
        p = e["pas"]
        t = trames.get(p - 1) or trames.get(p)
        periode = "periode_1" if p < debut2 else "periode_2"
        s = sens[periode][1][e["equipe"]]
        adv = "B" if e["equipe"] == "A" else "A"
        n = 0
        for j in t["joueurs"][adv]:
            if j["numero"] == 1:
                continue
            x, y = j["position"]
            if s * x >= 52.5 - 16.5 and abs(y) <= 20.16:
                n += 1
        sortie.append((p, e["equipe"], e["joueur"], e["position"], n, e["issue"]))
    return sortie


def main(chemins):
    tous = []
    for c in chemins:
        for p, eq, j, pos, n, issue in tirs_de_repli(c):
            print(f"{c.rsplit('/', 1)[-1]} pas {p} (minute {p / 600:.2f}) {eq}{j} en {pos} : {n} défenseur(s) dans la surface, {issue}")
            tous.append(n)
    if tous:
        print(f"\n{len(tous)} tirs de repli ; surface vide : {sum(1 for n in tous if n == 0)} ; 1 ou 2 défenseurs : {sum(1 for n in tous if 1 <= n <= 2)} ; 3 ou plus : {sum(1 for n in tous if n >= 3)}")


if len(sys.argv) > 1:
    main(sys.argv[1:])
else:
    print(__doc__)
