#!/usr/bin/env python3
"""Lot 43 : résume les fichiers de balayage du plan « lot-43 » (« ./simu balayage --plan lot-43 ») et celui de la configuration d'ensemble, une ligne par configuration.

Emploi, depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/resume_du_lot_43.py qualite/balayage/2026-12-23/ens-b-r247-r248.csv qualite/balayage/2026-12-23/lot-41.csv qualite/balayage/2026-12-23/lot-41-graines-9-16.csv qualite/balayage/2026-12-23/lot-43.csv qualite/balayage/2026-12-23/lot-43-graines-9-16.csv
Chaque fichier est résumé seul, puis tous ensemble (seize graines). Les configurations sont reconnues par les clés de leur nom : « ensemble » (qualite/balayage/2026-12-23/candidate-ensemble.txt),
« r246 » et « r252 » (le défenseur qui peut intercepter et le marqueur du receveur qui ne coupe pas la ligne), puis « r256 » (la ligne se replie dans la surface) et « r257 » (les milieux suivent).
Les lignes « ensemble » et « ensemble + r246 + r252 » viennent de ens-b-r247-r248.csv et de lot-41.csv (graines 1 à 8) / lot-41-graines-9-16.csv (graines 9 à 16) : une ligne de lot-41 avec R253 ou R254 est ignorée.
Les lignes avec R254 ou R255 sont ignorées (R253 est lue : « ensemble + r253 » est la référence de « ensemble + r253 + r256 + r257 »). Colonnes : les comptes du CSV divisés par deux (deux équipes), la moyenne des graines et, entre crochets, l'intervalle à 95 % de cette moyenne
(1,96 écart-type / racine du nombre de graines). Puis, pour chaque configuration autre que la référence, l'écart moyen avec la référence calculé graine
par graine (les mêmes graines des deux côtés) avec son intervalle à 95 % ; un écart dont l'intervalle contient zéro n'est pas distinguable du hasard
des graines. La précision des passes est « passes_recues / passes » (Wilson 95 %). Rien n'est jugé, aucun chiffre n'est visé.
Ce programme ne lit que le CSV du balayage ; les interceptions, les passes à moins de 25 m et les séries de trois passes se lisent dans les journaux
(passes_par_tiers_lot_40.py, passes_dans_la_zone_lot_38.py, series_dans_la_zone_lot_38.py).
"""
import csv
import math
import sys
from collections import OrderedDict

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402

COLONNES = ["tirs", "tirs_cadres", "tirs_contres", "buts", "penaltys", "centres", "corners", "fautes", "tacles", "passes", "passes_recues", "hors_jeu", "touches", "dribbles", "receptions", "receptions_sous_pression", "passes_entrant_surface", "passes_entrant_surface_recues", "centres_recus"]
BANDES = ["moins de 11 m", "11 à 18 m", "18 à 25 m", "25 m et plus"]


def nom_court(config):
    cles = config.split("+")
    nom = "ensemble"
    if "r246-interceptions-manquees" in cles:
        nom += " + r246"
    if "r252-marqueur-du-receveur" in cles:
        nom += " + r252"
    if "r253-centre-estime-comme-un-centre" in cles:
        nom += " + r253"
    if "r254-relance-du-defenseur" in cles:
        nom += " + r254"
    if "r255-appels-anticipes" in cles:
        nom += " + r255"
    if "r256-repli-de-la-ligne" in cles:
        nom += " + r256"
    if "r257-les-milieux-suivent" in cles:
        nom += " + r257"
    return nom


def reference_de(nom):
    # Chaque configuration se compare à sa référence : « ensemble » pour celles qui n'ont pas R246 ni R252, « ensemble + r246 + r252 » pour celles qui y ajoutent R253 ou R254 ;
    # « ensemble + r246 + r252 » seule se compare à « ensemble ». R254 et R255 (lots 41 et 42) ne sont pas lues ici.
    if nom.startswith("ensemble + r246 + r252 + r256"):
        return "ensemble + r246 + r252"
    if nom.startswith("ensemble + r253 + r256"):
        return "ensemble + r253"
    return "ensemble"


def lire(chemins):
    par_config = OrderedDict()
    for chemin in chemins:
        with open(chemin, encoding="utf-8", newline="") as f:
            for ligne in csv.DictReader(f, delimiter=";"):
                nom = nom_court(ligne["configuration"])
                if "r254" in nom or "r255" in nom:
                    continue
                par_config.setdefault(nom, {})[ligne["graine"]] = ligne
    return par_config


def moyenne_et_demi_intervalle(v):
    n = len(v)
    m = sum(v) / n
    et = math.sqrt(sum((x - m) ** 2 for x in v) / (n - 1)) if n > 1 else 0.0
    return m, 1.96 * et / math.sqrt(n)


def resume(titre, par_config):
    print(titre)
    for config, par_graine in par_config.items():
        reference = par_config.get(reference_de(config))
        lignes = list(par_graine.values())
        n = len(lignes)
        morceaux = [f"{config} ({n} graines)"]
        for c in COLONNES:
            m, h = moyenne_et_demi_intervalle([float(l[c] or 0) / 2 for l in lignes])
            morceaux.append(f"{c} {m:.2f} [{m - h:.2f} ; {m + h:.2f}]")
        print("  " + " ; ".join(morceaux))
        tirs = sum(float(l["tirs"]) for l in lignes)
        contres = sum(float(l["tirs_contres"]) for l in lignes)
        passes = sum(float(l["passes"]) for l in lignes)
        recues = sum(float(l["passes_recues"]) for l in lignes)
        lo, hi = pm.wilson(int(contres), int(tirs))
        lo2, hi2 = pm.wilson(int(recues), int(passes))
        print(f"     contrés : {100 * contres / tirs:.1f} % des tirs [{lo:.1f} ; {hi:.1f}] ; passes reçues / passes : {100 * recues / passes:.1f} % [{lo2:.1f} ; {hi2:.1f}]")
        bandes = []
        for i, nom in enumerate(BANDES, 1):
            t = sum(float(l[f"tirs_d{i}"]) for l in lignes)
            b = sum(float(l[f"buts_d{i}"]) for l in lignes)
            lo3, hi3 = pm.wilson(int(b), int(t)) if t else (0.0, 0.0)
            bandes.append(f"{nom} : {t / (2 * n):.2f} tirs, buts par tir {100 * b / t if t else 0:.1f} % [{lo3:.1f} ; {hi3:.1f}]")
        print("     par bande de distance : " + " ; ".join(bandes))
        if reference is not None and config != reference_de(config):
            communes = [g for g in par_graine if g in reference]
            ecarts = []
            for c in COLONNES + ["tirs_d1", "tirs_d2", "tirs_d3", "tirs_d4"]:
                d = [(float(par_graine[g][c] or 0) - float(reference[g][c] or 0)) / 2 for g in communes]
                m, h = moyenne_et_demi_intervalle(d)
                signe = "" if m - h <= 0 <= m + h else " *"
                ecarts.append(f"{c} {m:+.2f} [{m - h:+.2f} ; {m + h:+.2f}]{signe}")
            print(f"     écart avec {reference_de(config)}, même graine ({len(communes)} graines ; * = l'intervalle ne contient pas zéro) : " + " ; ".join(ecarts))
            memes = sum(1 for g in communes if par_graine[g]["empreinte"] == reference[g]["empreinte"])
            print(f"     matchs à empreinte identique à {reference_de(config)} : {memes} sur {len(communes)}")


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
