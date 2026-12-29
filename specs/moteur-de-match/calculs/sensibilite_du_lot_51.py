#!/usr/bin/env python3
"""Lot 51 : sensibilité de R272 au réglage « arret.angle_main_max » (information seule : la valeur par défaut, 60, est une hypothèse posée avant la mesure, pas réglée sur un chiffre).

Usage, depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/sensibilite_du_lot_51.py qualite/balayage/2026-12-23/lot-51-sensibilite.csv

Le CSV vient de « ./simu balayage --plan calibrage --lots <F + r272-arret-devie-par-la-main> --valeurs "arret.angle_main_max=30;arret.angle_main_max=45;arret.angle_main_max=90" --graines 1-8 ».
La première configuration est F + R272 avec la valeur par défaut (60). Les comptes du CSV sont divisés par deux (par équipe et par match). L'écart avec la première configuration se fait graine par graine ;
son intervalle à 95 % est 1,96 écart-type / racine du nombre de graines ; * = l'intervalle ne contient pas zéro. Rien n'est jugé.
"""
import csv
import math
import sys
from collections import OrderedDict

COLONNES = ["tirs", "buts", "arrets", "arrets_captes", "arrets_repousses", "corners", "tirs_contres", "centres", "touches", "six_metres"]


def moyenne_et_demi(valeurs):
    n = len(valeurs)
    m = sum(valeurs) / n
    if n < 2:
        return m, 0.0
    ecart = math.sqrt(sum((v - m) ** 2 for v in valeurs) / (n - 1))
    return m, 1.96 * ecart / math.sqrt(n)


def main(chemin):
    par_config = OrderedDict()
    with open(chemin, encoding="utf-8", newline="") as f:
        for ligne in csv.DictReader(f, delimiter=";"):
            angle = 60.0 if not ligne["configuration"].startswith("reglages:") else float(ligne["configuration"].split("=")[1])
            par_config.setdefault(angle, {})[ligne["graine"]] = ligne
    premiere = par_config[60.0]
    for angle in sorted(par_config):
        lignes = par_config[angle]
        nom = "arret.angle_main_max = %g degrés%s" % (angle, " (valeur par défaut, référence des écarts)" if angle == 60.0 else "")
        print(nom + " (%d graines)" % len(lignes))
        for c in COLONNES:
            v = [int(l[c]) / 2.0 for l in lignes.values()]
            m, h = moyenne_et_demi(v)
            texte = "     %-17s %.3f [%.3f ; %.3f]" % (c, m, m - h, m + h)
            if lignes is not premiere:
                ecarts = [int(lignes[g][c]) / 2.0 - int(premiere[g][c]) / 2.0 for g in lignes if g in premiere]
                me, he = moyenne_et_demi(ecarts)
                texte += "   écart avec 60 : %+.3f [%+.3f ; %+.3f]%s" % (me, me - he, me + he, " *" if (me - he > 0 or me + he < 0) else "")
            print(texte)
        total_arrets = sum(int(l["arrets"]) for l in lignes.values())
        rep = sum(int(l["arrets_repousses"]) for l in lignes.values())
        print("     arrêts repoussés / arrêts : %d sur %d ; corners : %d" % (rep, total_arrets, sum(int(l["corners"]) for l in lignes.values())))


if __name__ == "__main__":
    main(sys.argv[1])
