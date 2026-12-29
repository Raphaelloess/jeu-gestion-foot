#!/usr/bin/env python3
"""Lot 51 : résume le plan « lot-51 » (« ./simu balayage --plan lot-51 ») : F (configuration d'ensemble n°2, 46 lots), F + R272, F + R273, F + les deux.

Usage, depuis la racine du dépôt (un ou plusieurs CSV : graines 1 à 8, 9 à 16) :
    python3 -I specs/moteur-de-match/calculs/resume_du_lot_51.py qualite/balayage/2026-12-23/lot-51.csv qualite/balayage/2026-12-23/lot-51-graines-9-16.csv

Les configurations sont reconnues par les clés de leurs lots : « F » (ni r272 ni r273), « F + R272 », « F + R273 », « F + R272 + R273 ». Les comptes du CSV sont divisés par deux (par équipe et par match). Chaque
configuration avec une règle se compare à F, graine par graine : l'écart est la moyenne des écarts, son intervalle à 95 % est 1,96 écart-type / racine du nombre de graines ; * = l'intervalle ne contient pas zéro.
Trois séries : graines 1 à 8, 9 à 16, 1 à 16. Rien n'est jugé, aucun chiffre n'est visé. Réel (par équipe et par match) : voir jeu/LISEZMOI.md, « Le lot 51 », et les fichiers gardés qu'il cite.
"""
import csv
import os
import sys
from collections import OrderedDict

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import precision_des_passes_moteur as pm  # noqa: E402
from resume_du_lot_43 import moyenne_et_demi_intervalle  # noqa: E402

COLONNES = ["tirs", "tirs_cadres", "tirs_contres", "buts", "arrets", "arrets_captes", "arrets_repousses", "corners", "sorties_de_but", "six_metres", "touches", "centres", "centres_recus",
            "fautes", "penaltys", "passes", "passes_recues", "degagements", "tetes", "duels_sol", "tacles", "dribbles"]


def nom_court(config):
    cles = config.split("+")
    nom = "F"
    for k, court in (("r272-arret-devie-par-la-main", "R272"), ("r273-corps-en-mouvement", "R273")):
        if k in cles:
            nom += " + " + court
    return nom


def lire(chemins):
    par_config = OrderedDict()
    for chemin in chemins:
        with open(chemin, encoding="utf-8", newline="") as f:
            for ligne in csv.DictReader(f, delimiter=";"):
                par_config.setdefault(nom_court(ligne["configuration"]), {})[ligne["graine"]] = ligne
    return par_config


def resume(titre, par_config, graines):
    print(titre)
    reference = par_config.get("F", {})
    for config, par_graine in par_config.items():
        par_graine = {g: l for g, l in par_graine.items() if int(g) in graines}
        if not par_graine:
            continue
        lignes = list(par_graine.values())
        n = len(lignes)
        print(f"  {config} ({n} graines)")
        morceaux = []
        for c in COLONNES:
            m, h = moyenne_et_demi_intervalle([float(l[c] or 0) / 2 for l in lignes])
            morceaux.append(f"{c} {m:.2f} [{m - h:.2f} ; {m + h:.2f}]")
        print("     " + " ; ".join(morceaux))
        arrets = sum(float(l["arrets"]) for l in lignes)
        repousses = sum(float(l["arrets_repousses"]) for l in lignes)
        corners = sum(float(l["corners"]) for l in lignes)
        print(f"     arrêts repoussés / arrêts : {100 * repousses / arrets:.1f} % ({int(repousses)} sur {int(arrets)}) ; corners : {int(corners)} sur {2 * n} équipes-matchs, soit {corners / (2 * n):.3f} par équipe et par match")
        bandes = [f"tirs_d{i} {sum(float(l[f'tirs_d{i}']) for l in lignes) / (2 * n):.2f}" for i in range(1, 5)]
        print("     tirs par bande (moins de 11 m, 11 à 18, 18 à 25, 25 et plus) : " + " ; ".join(bandes))
        if config != "F" and reference:
            communes = [g for g in par_graine if g in reference]
            ecarts = []
            for c in COLONNES:
                d = [(float(par_graine[g][c] or 0) - float(reference[g][c] or 0)) / 2 for g in communes]
                m, h = moyenne_et_demi_intervalle(d)
                signe = "" if m - h <= 0 <= m + h else " *"
                ecarts.append(f"{c} {m:+.2f} [{m - h:+.2f} ; {m + h:+.2f}]{signe}")
            print(f"     écart avec F, même graine ({len(communes)} graines ; * = l'intervalle ne contient pas zéro) : " + " ; ".join(ecarts))
            memes = sum(1 for g in communes if par_graine[g]["empreinte"] == reference[g]["empreinte"])
            print(f"     matchs à empreinte identique à F : {memes} sur {len(communes)}")


def main(chemins):
    par_config = lire(chemins)
    resume("graines 1 à 8", par_config, set(range(1, 9)))
    resume("graines 9 à 16", par_config, set(range(9, 17)))
    resume("graines 1 à 16", par_config, set(range(1, 17)))
    return 0


if __name__ == "__main__":
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    sys.exit(main(sys.argv[1:]))
