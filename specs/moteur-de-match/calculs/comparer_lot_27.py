#!/usr/bin/env python3
"""Lot 27 : la référence (candidate-plus7) contre la référence avec R231 et R232, sur les fichiers de balayage du lot.

Réunit les graines 1 à 8 (qualite/balayage/2026-12-23/lot-27.csv, qui joue cinq configurations) et 9 à 16 (les deux fichiers
« reference » et « nouvelle »), et donne, par bande de distance, la part des tirs, les cadrés par tir, les buts par tir et
les arrêts sur cadrés, avec l'intervalle de Wilson à 95 %, puis les tirs, cadrés, contrés, buts, penaltys, passes et corners
par équipe et par match.

Usage, depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/comparer_lot_27.py
"""
import csv
import math

D = "qualite/balayage/2026-12-23/"
NOMS = ["moins de 11 m", "11 à 18 m", "18 à 25 m", "25 m et plus"]
REEL = [(19, 49, 26.8, 46), (35, 39, 11.3, 71), (22, 30, 4.7, 84), (25, 25, 2.1, 92)]


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return (100 * (c - r) / d, 100 * (c + r) / d)


def lire(chemin):
    with open(D + chemin, encoding="utf-8") as f:
        return list(csv.DictReader(f, delimiter=";"))


def moi(l, avec):
    return all((c in l["configuration"]) == (c in avec) for c in ("r217", "r231", "r232"))


def afficher(titre, lignes):
    n = len(lignes)

    def s(c):
        return sum(int(l[c]) for l in lignes)

    total = sum(s(f"tirs_d{i}") for i in range(1, 5))
    print(f"== {titre} ({n} matchs)")
    for i in range(1, 5):
        t, c, b, a = s(f"tirs_d{i}"), s(f"cadres_d{i}"), s(f"buts_d{i}"), s(f"arrets_d{i}")
        wc, wa = wilson(c, t), wilson(a, c)
        r = REEL[i - 1]
        print(f"  {NOMS[i - 1]:14} part {100 * t / total:4.1f} % (réel {r[0]})  cadrés/tir {100 * c / t:4.1f} % [{wc[0]:.0f} ; {wc[1]:.0f}] ({c}/{t}) (réel {r[1]})  "
              f"buts/tir {100 * b / t:4.1f} % ({b}/{t}) (réel {r[2]})  arrêts/cadrés {100 * a / c if c else 0:4.1f} % [{wa[0]:.0f} ; {wa[1]:.0f}] ({a}/{c}) (réel {r[3]})")
    print(f"  par équipe et par match : tirs {s('tirs') / 2 / n:.2f}, cadrés {s('tirs_cadres') / 2 / n:.2f}, contrés {s('tirs_contres') / 2 / n:.2f}, buts {s('buts') / 2 / n:.2f}, "
          f"penaltys {s('penaltys') / 2 / n:.2f}, passes {s('passes') / 2 / n:.0f}, corners {s('corners') / 2 / n:.2f}")


def main():
    g18 = lire("lot-27.csv")
    ref = [l for l in g18 if moi(l, ())] + lire("lot-27-reference-graines-9-16.csv")
    nouvelle = [l for l in g18 if moi(l, ("r231", "r232"))] + lire("lot-27-nouvelle-graines-9-16.csv")
    afficher("RÉFÉRENCE candidate-plus7, graines 1 à 16", ref)
    afficher("RÉFÉRENCE + R231 + R232, graines 1 à 16", nouvelle)


if __name__ == "__main__":
    main()
