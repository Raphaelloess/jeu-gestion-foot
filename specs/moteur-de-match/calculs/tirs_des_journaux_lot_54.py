#!/usr/bin/env python3
"""Lot 54 : tirs et buts comptés dans des journaux (pour une configuration qui n'est pas dans le CSV du balayage).

  python3 -I specs/moteur-de-match/calculs/tirs_des_journaux_lot_54.py NOM=j1.jsonl,j2.jsonl,... [NOM2=...]

Par équipe et par match : tirs (lignes « tir »), buts (lignes « but »), tirs de 11 à 18 m du but adverse (distance du point de tir au centre du but,
le but de l'équipe A étant à x = +52,5 et celui de B à x = -52,5). Moyenne et intervalle à 95 % (1,96 écart-type / racine du nombre de matchs).
Contrôle : pour F, graines 1 à 8, les tirs (14,75) et les buts (1,81) sont ceux de « lot-54-resume.txt » (même matchs). La colonne « 11 à 18 m » est la mesure de CE programme (distance au centre du but) : elle n'est PAS la colonne « tirs_d2 » du balayage (3,38 contre 6,19 pour F, graines 1 à 8) ; ne pas les comparer.
"""
import json
import math
import sys


def compter(chemin):
    t = {"A": 0, "B": 0}
    b = {"A": 0, "B": 0}
    d = {"A": 0, "B": 0}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if '"genre"' not in ligne:
                continue
            o = json.loads(ligne)
            if o.get("type") != "evenement":
                continue
            if o["genre"] == "tir":
                t[o["equipe"]] += 1
                x, y = o["position"]
                bx = 52.5 if o["equipe"] == "A" else -52.5
                if 11.0 <= math.hypot(bx - x, y) <= 18.0:
                    d[o["equipe"]] += 1
            elif o["genre"] == "but":
                b[o["pour"]] += 1
    return t, b, d


def moyenne(vals):
    n = len(vals)
    m = sum(vals) / n
    sd = math.sqrt(sum((v - m) ** 2 for v in vals) / (n - 1)) if n > 1 else 0.0
    return m, 1.96 * sd / math.sqrt(n)


def main(args):
    for arg in args:
        nom, liste = arg.split("=", 1)
        chemins = liste.split(",")
        tirs, buts, loin = [], [], []
        for c in chemins:
            t, b, d = compter(c)
            tirs.append((t["A"] + t["B"]) / 2)
            buts.append((b["A"] + b["B"]) / 2)
            loin.append((d["A"] + d["B"]) / 2)
        mt, it = moyenne(tirs)
        mb, ib = moyenne(buts)
        md, idd = moyenne(loin)
        print(f"{nom} ({len(chemins)} matchs), par équipe et par match : tirs {mt:.2f} ± {it:.2f} ; buts {mb:.2f} ± {ib:.2f} ; tirs de 11 à 18 m {md:.2f} ± {idd:.2f}")


if __name__ == "__main__":
    if len(sys.argv) < 2:
        print(__doc__)
        sys.exit(1)
    main(sys.argv[1:])
