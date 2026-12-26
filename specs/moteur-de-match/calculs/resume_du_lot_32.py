#!/usr/bin/env python3
"""Lot 32 : résume un ou plusieurs fichiers de balayage (« ./simu balayage »), une ligne par configuration, par équipe et par match.

Emploi, depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/resume_du_lot_32.py qualite/balayage/2026-12-23/lot-32-retard.csv qualite/balayage/2026-12-23/lot-32.csv
Une configuration est reconnue par la fin de son nom (la liste des lots, ou « reglages:… » pour un réglage changé). Colonnes : les comptes du
CSV divisés par deux (deux équipes), la moyenne des graines, et entre crochets l'intervalle à 95 % de cette moyenne (1,96 écart-type / racine
du nombre de graines ; huit graines ne suffisent pas à départager deux valeurs proches : à relire avec les 16 graines du fichier de confirmation).
Rien n'est jugé.
"""
import csv
import math
import sys
from collections import OrderedDict

COLONNES = ["fautes", "fautes_surface", "jaunes", "rouges", "penaltys", "tirs", "buts", "passes", "corners"]


def nom_court(config):
    morceaux = config.split("+")
    if config.startswith("reglages:"):
        return config
    return "plus11 + " + "+".join(m for m in morceaux if m == "r241-retenue") if "r241-retenue" in morceaux else "plus11"


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 1
    for chemin in sys.argv[1:]:
        par_config = OrderedDict()
        with open(chemin, encoding="utf-8", newline="") as f:
            for ligne in csv.DictReader(f, delimiter=";"):
                par_config.setdefault(ligne["configuration"], []).append(ligne)
        print(chemin.rsplit("/", 1)[-1])
        for config, lignes in par_config.items():
            n = len(lignes)
            morceaux = [f"{nom_court(config)} ({n} graines)"]
            for c in COLONNES:
                v = [float(l[c] or 0) / 2 for l in lignes]
                m = sum(v) / n
                et = math.sqrt(sum((x - m) ** 2 for x in v) / (n - 1)) if n > 1 else 0.0
                morceaux.append(f"{c} {m:.2f} [{m - 1.96 * et / math.sqrt(n):.2f} ; {m + 1.96 * et / math.sqrt(n):.2f}]")
            print("  " + " ; ".join(morceaux))
    return 0


if __name__ == "__main__":
    sys.exit(main())
