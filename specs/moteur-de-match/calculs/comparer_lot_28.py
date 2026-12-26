#!/usr/bin/env python3
"""Lot 28 (R233 la pression de construction, R234 l'ailier jusqu'à la ligne) : compare les configurations d'un balayage.

Lit le fichier d'un balayage (« ./simu balayage --plan lot-28 --graines 1-8 --nom lot-28 », colonnes « receptions » et
« receptions_sous_pression » comprises) et affiche, pour chaque configuration, par équipe et par match (un match a deux équipes) :
les corners, les centres du jeu et leur part reçue, les réceptions sous pression (part, intervalle de Wilson à 95 %), les passes
et leur part reçue, les tirs, les buts, les penaltys. Les repères réels sont ceux du LISEZMOI (Wyscout, fiche 09 : 16 centres
dont 24 à 29 % reçus ; 5 corners ; 429 passes à 83 % ; 11,5 à 14 tirs ; 1,3 but ; 0,15 penalty) : des signaux, jamais des cibles.

Lancer, depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/comparer_lot_28.py jeu/sorties/balayage/lot-28.csv
"""
import csv
import math
import sys


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return (100 * (c - r) / d, 100 * (c + r) / d)


def main():
    chemin = sys.argv[1]
    lignes = list(csv.DictReader(open(chemin, encoding="utf-8"), delimiter=";"))
    configs = []
    for l in lignes:
        if l["configuration"] not in configs:
            configs.append(l["configuration"])
    for c in configs:
        ls = [l for l in lignes if l["configuration"] == c]
        n = len(ls)

        def somme(cle):
            return sum(float(l[cle]) for l in ls)

        eq = 2.0 * n
        cr, cj = somme("centres_du_jeu_recus"), somme("centres_du_jeu")
        rs, rc = somme("receptions_sous_pression"), somme("receptions")
        pr, pa = somme("passes_recues"), somme("passes")
        lo, hi = wilson(cr, cj)
        lo2, hi2 = wilson(rs, rc)
        lo3, hi3 = wilson(pr, pa)
        apres = c.split("r232-dispersion-par-distance")[-1].strip("+") if "r232-dispersion-par-distance" in c else c
        court = "référence (candidate-plus8)" if not apres else "référence + " + apres.replace("+", " + ")
        print("%s  (%d matchs, graines %s)" % (court, n, ",".join(sorted({l["graine"] for l in ls}, key=int))))
        print("   corners %.2f ; centres du jeu %.1f, reçus %.0f %% [%.0f ; %.0f] (%d sur %d) ; réceptions sous pression %.1f %% [%.1f ; %.1f] (%d sur %d)"
              % (somme("corners") / eq, cj / eq, 100 * cr / cj if cj else 0, lo, hi, cr, cj, 100 * rs / rc if rc else 0, lo2, hi2, rs, rc))
        print("   passes %.0f, reçues %.1f %% [%.1f ; %.1f] ; tirs %.1f (cadrés %.2f) ; buts %.2f ; penaltys %.2f ; fautes %.1f"
              % (pa / eq, 100 * pr / pa if pa else 0, lo3, hi3, somme("tirs") / eq, somme("tirs_cadres") / eq, somme("buts") / eq, somme("penaltys") / eq, somme("fautes") / eq))


main()
