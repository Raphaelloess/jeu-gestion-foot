#!/usr/bin/env python3
"""Lot 36 : résume les fichiers de balayage du plan « lot-36 » (« ./simu balayage --plan lot-36 »), une ligne par configuration.

Emploi, depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/resume_du_lot_36.py qualite/balayage/2026-12-23/lot-36.csv qualite/balayage/2026-12-23/lot-36-graines-9-16.csv
Chaque fichier est résumé seul (huit graines), puis tous ensemble (seize graines). Les deux configurations sont reconnues par les clés de leur nom : « plus15 » (la référence, qualite/balayage/2026-12-23/candidate-plus15.txt) et « plus15 + r246 » (le défenseur ne touche pas à coup sûr la passe au sol qui file). Colonnes : les comptes du CSV divisés par deux (deux équipes), la moyenne des graines et,
entre crochets, l'intervalle à 95 % de cette moyenne (1,96 écart-type / racine du nombre de graines) ; « centres reçus (part) » est la somme des
centres reçus sur la somme des centres. Rien n'est jugé.
"""
import csv
import math
import sys
from collections import OrderedDict

COLONNES = ["corners", "tirs", "buts", "penaltys", "fautes", "passes", "centres", "centres_recus", "touches", "sorties_de_but", "degagements", "tetes", "arrets_captes", "arrets_repousses"]


def nom_court(config):
    cles = config.split("+")
    return "plus15 + r246" if "r246-interceptions-manquees" in cles else "plus15"


def lire(chemins):
    par_config = OrderedDict()
    for chemin in chemins:
        with open(chemin, encoding="utf-8", newline="") as f:
            for ligne in csv.DictReader(f, delimiter=";"):
                par_config.setdefault(nom_court(ligne["configuration"]), []).append(ligne)
    return par_config


def resume(titre, par_config):
    print(titre)
    for config, lignes in par_config.items():
        n = len(lignes)
        morceaux = [f"{config} ({n} graines)"]
        for c in COLONNES:
            v = [float(l[c] or 0) / 2 for l in lignes]
            m = sum(v) / n
            et = math.sqrt(sum((x - m) ** 2 for x in v) / (n - 1)) if n > 1 else 0.0
            morceaux.append(f"{c} {m:.2f} [{m - 1.96 * et / math.sqrt(n):.2f} ; {m + 1.96 * et / math.sqrt(n):.2f}]")
        centres = sum(float(l["centres"] or 0) for l in lignes)
        recus = sum(float(l["centres_recus"] or 0) for l in lignes)
        morceaux.append(f"centres reçus (part) {100.0 * recus / centres:.1f} % ({int(recus)}/{int(centres)})" if centres else "centres reçus (part) -")
        print("  " + " ; ".join(morceaux))


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 1
    for chemin in sys.argv[1:]:
        resume(chemin.rsplit("/", 1)[-1], lire([chemin]))
    if len(sys.argv) > 2:
        resume("tous les fichiers", lire(sys.argv[1:]))
    return 0


if __name__ == "__main__":
    sys.exit(main())
