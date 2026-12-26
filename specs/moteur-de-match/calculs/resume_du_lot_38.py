#!/usr/bin/env python3
"""Lot 38 : résume les fichiers de balayage du plan « lot-38 » (« ./simu balayage --plan lot-38 »), une ligne par configuration.

Pour la référence plus17 (plus16 + R247, lot 37), ajouter à la liste les fichiers lot-37*.csv et lot-38-plus17-r248.csv : « plus16 + r247 » contre « plus16 + r247 + r248 ».
Emploi, depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/resume_du_lot_38.py qualite/balayage/2026-12-23/lot-38.csv qualite/balayage/2026-12-23/lot-38-graines-9-16.csv
Chaque fichier est résumé seul (huit graines), puis tous ensemble (seize graines). Les deux configurations sont reconnues par les clés de leur nom :
« plus16 » (la référence, qualite/balayage/2026-12-23/candidate-plus16-r246.txt) et « plus16 + r248 » (le tireur a un geste : le ballon part
« tir.geste » pas après la décision). Colonnes : les comptes du CSV divisés par deux (deux équipes), la moyenne des graines et, entre crochets, l'intervalle à 95 % de
cette moyenne (1,96 écart-type / racine du nombre de graines). Puis, par bande de distance (« tirs_d1 » à « tirs_d4 » : moins de 11 m, 11 à 18 m,
18 à 25 m, 25 m et plus), les tirs par équipe et par match et la part de buts par tir (Wilson 95 %). Rien n'est jugé.
"""
import csv
import math
import sys
from collections import OrderedDict

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402

COLONNES = ["tirs", "tirs_cadres", "tirs_contres", "buts", "penaltys", "centres", "corners", "fautes", "tacles", "passes", "touches", "hors_jeu", "sorties_de_but", "arrets", "dribbles", "tacles_gagnes", "receptions", "receptions_sous_pression", "passes_entrant_surface", "passes_entrant_surface_recues"]
BANDES = ["moins de 11 m", "11 à 18 m", "18 à 25 m", "25 m et plus"]


def nom_court(config):
    cles = config.split("+")
    nom = "plus16"
    if "r247-tir-de-loin-surface-encombree" in cles:
        nom += " + r247"
    if "r248-geste-de-frappe" in cles:
        nom += " + r248"
    return nom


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
        print("  " + " ; ".join(morceaux))
        tirs = sum(float(l["tirs"]) for l in lignes)
        contres = sum(float(l["tirs_contres"]) for l in lignes)
        lo, hi = pm.wilson(int(contres), int(tirs))
        bandes = []
        for i, nom in enumerate(BANDES, 1):
            t = sum(float(l[f"tirs_d{i}"]) for l in lignes)
            b = sum(float(l[f"buts_d{i}"]) for l in lignes)
            lo2, hi2 = pm.wilson(int(b), int(t)) if t else (0.0, 0.0)
            bandes.append(f"{nom} : {t / (2 * n):.2f} tirs, buts par tir {100 * b / t if t else 0:.1f} % [{lo2:.1f} ; {hi2:.1f}]")
        print(f"     contrés : {100 * contres / tirs:.1f} % des tirs [{lo:.1f} ; {hi:.1f}] ; par bande de distance : " + " ; ".join(bandes))
        surf = sum(float(l["tirs_surface"]) for l in lignes)
        print(f"     tirs pris dans la surface : {surf / (2 * n):.2f} par équipe et par match ; dehors : {(tirs - surf) / (2 * n):.2f}")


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
