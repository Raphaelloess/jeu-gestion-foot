#!/usr/bin/env python3
"""Lot 53 : résume le plan « lot-53 » (« ./simu balayage --plan lot-53 ») : F (configuration d'ensemble n°2, 46 lots), F + R276, F + R277, F + les deux ; et mesure les journaux de ces configurations.

Même méthode que le lot 52 (resume_du_lot_52.py, dont ce programme reprend les fonctions) ; seuls les noms des règles changent, et les mesures du porteur (arrets_du_porteur_lot_53.py) s'ajoutent.

  1. les comptes du balayage (un ou plusieurs CSV : graines 1 à 8, 9 à 16) :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_53.py csv qualite/balayage/2026-12-23/lot-53.csv
     Configurations reconnues : « F », « F + R276 », « F + R277 », « F + R276 + R277 » (un réglage de plus, « reglages:attente.duree_max=0.5 », garde son nom). Comptes par équipe et par match ; écart avec F, même graine,
     intervalle à 95 % = 1,96 écart-type / racine du nombre de graines ; * = l'intervalle ne contient pas zéro. Rien n'est jugé, aucun chiffre n'est visé.

  2. les mesures de journaux (ce que le CSV ne compte pas) :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_53.py journaux NOM=j1.jsonl,j2.jsonl,... [NOM2=...]
     Par match : tout ce que mesure resume_du_lot_52.py (passes, interceptées, tiers défensif, visites dans la zone, possession, intervalle entre passes, dribbles), puis, pour le porteur de champ : vitesse moyenne,
     part des pas de conduite à moins de 1 m/s, arrêts du porteur d'au moins 1 s et de 1,5 s (définitions de arrets_du_porteur_lot_53.py), moyenne par match.
"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import resume_du_lot_52 as base  # noqa: E402
import arrets_du_porteur_lot_53 as porteur  # noqa: E402


def nom_court(config):
    cles = config.split("+")
    nom = "F"
    for k, court in (("r276-l-attente-ne-dure-pas", "R276"), ("r277-le-porteur-lance-garde-son-cap", "R277")):
        if k in cles:
            nom += " + " + court
    if config.startswith("reglages:") or ("reglage" in config and "=" in config):
        nom += " [" + config.split("|")[0][:60] + "]"
    return nom


base.nom_court = nom_court


def mesurer_le_porteur(nom, chemins):
    mesures = [porteur.mesure(*porteur.charger(c)) for c in chemins]
    n = len(mesures)

    def moy(cle):
        return sum(m[cle] for m in mesures) / n

    print(f"{nom} ({n} matchs), le porteur de champ : vitesse moyenne {moy('vitesse_moyenne'):.2f} m/s ; pas à moins de 1 m/s {100 * moy('part_pas_a_moins_de_1ms'):.1f} % ; "
          f"pas de conduite à moins de 1 m/s {100 * moy('part_conduite_a_moins_de_1ms'):.1f} % ; vitesse moyenne en conduite {moy('vitesse_moyenne_en_conduite'):.2f} m/s ; "
          f"pas de temporisation {100 * moy('part_temporisation'):.1f} % ; arrêts d'au moins 1 s {moy('arrets_1s'):.1f} par match ; d'au moins 1,5 s {moy('arrets_1_5s'):.1f} par match")


if __name__ == "__main__":
    if len(sys.argv) >= 3 and sys.argv[1] == "csv":
        sys.exit(base.main(sys.argv[2:]))
    if len(sys.argv) >= 3 and sys.argv[1] == "journaux":
        for arg in sys.argv[2:]:
            nom, liste = arg.split("=", 1)
            chemins = liste.split(",")
            base.mesurer_journaux(nom, chemins)
            mesurer_le_porteur(nom, chemins)
        sys.exit(0)
    sys.exit(__doc__)
