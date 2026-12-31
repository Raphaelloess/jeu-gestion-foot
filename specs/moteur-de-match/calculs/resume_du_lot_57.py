#!/usr/bin/env python3
"""Lot 57 : résume le plan « lot-57 » (« ./simu balayage --plan lot-57 ») : G (F + R276 + R277 + R282 + R283 ; F est la configuration d'ensemble n°2, 46 lots), G + R284, G + R285, G + R284 + R285 (le lot 57) ;
et mesure les journaux de ces configurations (le porteur : course_du_porteur_lot_54.py ; la pression : pression_sur_le_porteur_lot_57.py).

Même méthode que les lots 52 à 56 (resume_du_lot_52.py, dont ce programme reprend les fonctions) ; seuls les noms des règles et la référence (G, pas F) changent.

  1. les comptes du balayage :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_57.py csv qualite/balayage/2026-12-23/lot-57.csv
     Comptes par équipe et par match ; écart avec G, même graine, intervalle à 95 % = 1,96 écart-type / racine du nombre de graines ; * = l'intervalle ne contient pas zéro. Rien n'est jugé, aucun chiffre n'est visé.

  2. les mesures de journaux (ce que le CSV ne compte pas) :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_57.py journaux NOM=j1.jsonl,j2.jsonl,... [NOM2=...]
     Par match : tout ce que mesure resume_du_lot_52.py (passes, interceptées, visites dans la zone, dribbles), la vitesse du porteur de champ (part des pas à moins de 1 et 3 m/s), la distance parcourue par équipe (km ;
     réel 108 à 115 km par équipe : recherche/statistiques/05-table-de-reference-du-moteur.md), puis la pression sur le porteur (pression_sur_le_porteur_lot_57.py, mode « mesure »).
"""
import importlib.util
import io
import os
import sys
from contextlib import redirect_stdout

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import resume_du_lot_52 as base  # noqa: E402

_ici = os.path.dirname(os.path.abspath(__file__))
_spec = importlib.util.spec_from_file_location("p54", os.path.join(_ici, "course_du_porteur_lot_54.py"))
P = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(P)
_spec57 = importlib.util.spec_from_file_location("p57", os.path.join(_ici, "pression_sur_le_porteur_lot_57.py"))
M = importlib.util.module_from_spec(_spec57)
_spec57.loader.exec_module(M)

REFERENCE = "G"


def nom_court(config):
    cles = config.split("+")
    nom = REFERENCE
    for k, court in (("r284-le-defenseur-de-devant-engage", "R284"), ("r285-le-defenseur-cadre-sur-la-trajectoire", "R285")):
        if k in cles:
            nom += " + " + court
    return nom


base.nom_court = nom_court


def resume(titre, par_config, graines):
    print(titre)
    reference = par_config.get(REFERENCE, {})
    for config, par_graine in par_config.items():
        par_graine = {g: l for g, l in par_graine.items() if int(g) in graines}
        if not par_graine:
            continue
        lignes = list(par_graine.values())
        print(f"  {config} ({len(lignes)} graines)")
        morceaux = []
        for c in base.COLONNES:
            m, h = base.moyenne_et_demi_intervalle([float(l[c] or 0) / 2 for l in lignes])
            morceaux.append(f"{c} {m:.2f} [{m - h:.2f} ; {m + h:.2f}]")
        print("     " + " ; ".join(morceaux))
        if config != REFERENCE and reference:
            communes = [g for g in par_graine if g in reference]
            ecarts = []
            for c in base.COLONNES:
                d = [(float(par_graine[g][c] or 0) - float(reference[g][c] or 0)) / 2 for g in communes]
                m, h = base.moyenne_et_demi_intervalle(d)
                signe = "" if m - h <= 0 <= m + h else " *"
                ecarts.append(f"{c} {m:+.2f} [{m - h:+.2f} ; {m + h:+.2f}]{signe}")
            print(f"     écart avec G, même graine ({len(communes)} graines ; * = l'intervalle ne contient pas zéro) : " + " ; ".join(ecarts))
            memes = sum(1 for g in communes if par_graine[g]["empreinte"] == reference[g]["empreinte"])
            print(f"     matchs à empreinte identique à G : {memes} sur {len(communes)}")


def mesurer_le_porteur(nom, chemins):
    vitesses, moins1, moins3, km = [], [], [], []
    for c in chemins:
        pos = P.possessions(P.charger(c))
        pas = [v for _, p in pos for v in P.vitesses(p)]
        vitesses.append(sum(pas) / len(pas))
        moins1.append(sum(1 for v in pas if v < 1) / len(pas))
        moins3.append(sum(1 for v in pas if v < 3) / len(pas))
        d = P.distance_par_equipe(c)
        km.extend([d["A"], d["B"]])
    n = len(chemins)
    print(f"{nom} ({n} matchs), le porteur de champ : vitesse moyenne {sum(vitesses) / n:.2f} m/s ; pas à moins de 1 m/s {100 * sum(moins1) / n:.1f} % ; à moins de 3 m/s {100 * sum(moins3) / n:.1f} % ; "
          f"distance parcourue {sum(km) / len(km):.1f} km par équipe et par match")


def main(chemins):
    par_config = base.lire(chemins)
    resume("graines 1 à 8", par_config, set(range(1, 9)))
    resume("graines 9 à 16", par_config, set(range(9, 17)))
    resume("graines 1 à 16", par_config, set(range(1, 17)))
    return 0


if __name__ == "__main__":
    if len(sys.argv) >= 3 and sys.argv[1] == "csv":
        sys.exit(main(sys.argv[2:]))
    if len(sys.argv) >= 3 and sys.argv[1] == "journaux":
        for arg in sys.argv[2:]:
            nom, liste = arg.split("=", 1)
            chemins = liste.split(",")
            base.mesurer_journaux(nom, chemins)
            mesurer_le_porteur(nom, chemins)
            print(f"{nom} : la pression sur le porteur")
            M.mesure(chemins)
            M.duels(chemins)
        sys.exit(0)
    sys.exit(__doc__)
