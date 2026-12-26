#!/usr/bin/env python3
"""Lots 26 et 27 : les tirs par distance au but, d'après un fichier de balayage (jeu/sorties/balayage/*.csv).

Pour chaque configuration du fichier : la part des tirs, les cadrés, les buts par tir et les arrêts sur cadrés dans les
quatre bandes de distance (moins de 11 m, 11 à 18 m, 18 à 25 m, 25 m et plus), avec l'intervalle de Wilson à 95 %, à côté
des valeurs réelles de recherche/statistiques/09c-wyscout-tirs-par-distance.md ; puis les tirs, cadrés, buts, penaltys et
passes par équipe et par match. Rien n'est jugé : les écarts sont des signaux, pas des cibles.

Usage, depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/tirs_par_distance.py jeu/sorties/balayage/lot-26.csv   (ou lot-27.csv)
"""
import csv
import math
import sys
from collections import OrderedDict

# Réel (Wyscout ouvert, 41 880 tirs, 2017-18) : part des tirs, buts par tir, arrêtés parmi les cadrés.
REEL = {
    1: (19.0, 26.8, 46.0), 2: (35.0, 11.3, 71.0), 3: (22.0, 4.7, 84.0), 4: (25.0, 2.1, 92.0),
}
# Part de tirs cadrés réelle (la même fiche 09c, colonne « Cadrés » ; les tirs contrés comptent parmi les non cadrés).
CADRES = {1: 49, 2: 39, 3: 30, 4: 25}
NOMS = {1: "moins de 11 m", 2: "11 à 18 m", 3: "18 à 25 m", 4: "25 m et plus"}


def wilson(k, n, z=1.96):
    """Intervalle de Wilson à 95 % d'une fréquence k sur n, en pourcentage."""
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return (100 * (c - r) / d, 100 * (c + r) / d)


def fmt(k, n):
    if n == 0:
        return "-"
    lo, hi = wilson(k, n)
    return f"{100 * k / n:4.1f} % [{lo:4.1f} ; {hi:4.1f}] ({k}/{n})"


def main(chemin):
    lignes = list(csv.DictReader(open(chemin, encoding="utf-8"), delimiter=";"))
    par = OrderedDict()
    for l in lignes:
        par.setdefault(l["configuration"], []).append(l)
    for i, (nom, ls) in enumerate(par.items()):
        # Le nom complet est long : on dit seulement ce qui s'ajoute à la configuration de référence (plus6 : jusqu'à r228 ; plus7 : jusqu'à r230).
        plus7 = "r230" in nom
        extras = [c for c in nom.split("+") if c.startswith(("r217", "r231", "r232", "r233") if plus7 else ("r229", "r230"))]
        court = ("référence (candidate-plus7)" if plus7 else "référence (candidate-plus6)") + ("".join(" + " + c for c in extras) if extras else "")
        graines = sorted(int(l["graine"]) for l in ls)
        print(f"\n=== Configuration {i + 1} : {court}  ({len(ls)} matchs, graines {graines[0]} à {graines[-1]})")
        som = lambda c: sum(int(l[c]) for l in ls)
        tirs = [som(f"tirs_d{d}") for d in range(1, 5)]
        cad = [som(f"cadres_d{d}") for d in range(1, 5)]
        buts = [som(f"buts_d{d}") for d in range(1, 5)]
        arr = [som(f"arrets_d{d}") for d in range(1, 5)]
        total = sum(tirs)
        print(f"{'bande':14} {'part des tirs (réel)':34} {'cadrés par tir (réel)':36} {'buts par tir (réel)':36} {'arrêts sur cadrés (réel)':36}")
        for d in range(1, 5):
            r = REEL[d]
            print(f"{NOMS[d]:14} {fmt(tirs[d-1], total)} ({r[0]:.0f} %)  {fmt(cad[d-1], tirs[d-1])} ({CADRES[d]} %)  {fmt(buts[d-1], tirs[d-1])} ({r[1]} %)  {fmt(arr[d-1], cad[d-1])} ({r[2]:.0f} %)")
        n = len(ls)
        print(f"par équipe et par match : tirs {som('tirs')/2/n:.2f}, cadrés {som('tirs_cadres')/2/n:.2f}, buts {som('buts')/2/n:.2f}, "
              f"penaltys {som('penaltys')/2/n:.2f}, passes {som('passes')/2/n:.0f}, corners {som('corners')/2/n:.2f}, contrés {som('tirs_contres')/2/n:.2f}  (par match : tirs {som('tirs')/n:.1f}, buts {som('buts')/n:.2f})")


if __name__ == "__main__":
    main(sys.argv[1])
