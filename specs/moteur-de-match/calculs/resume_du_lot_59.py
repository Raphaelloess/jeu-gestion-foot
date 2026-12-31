#!/usr/bin/env python3
"""Lot 59 : résume le plan « lot-59 » (« ./simu balayage --plan lot-59 ») : G (F + R276 + R277 + R282 + R283 ; F est la configuration d'ensemble n°2, 46 lots), G + R288, G + R289, G + R288 + R289 (le lot 59) ;
et mesure les journaux de ces configurations (le porteur : course_du_porteur_lot_54.py ; la pression : pression_sur_le_porteur_lot_57.py ; les passes perdues et les déclenchements des règles : ici).

Même méthode que les lots 52 à 58 (resume_du_lot_52.py, dont ce programme reprend les fonctions) ; seuls les noms des règles et la référence (G, pas F) changent.

  1. les comptes du balayage :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_59.py csv qualite/balayage/2026-12-23/lot-59.csv
     Comptes par équipe et par match ; écart avec G, même graine, intervalle à 95 % = 1,96 écart-type / racine du nombre de graines ; * = l'intervalle ne contient pas zéro. Rien n'est jugé, aucun chiffre n'est visé.

  2. les mesures de journaux (ce que le CSV ne compte pas) :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_59.py journaux NOM=j1.jsonl,j2.jsonl,... [NOM2=...]
     Par match : tout ce que mesure resume_du_lot_52.py (passes, interceptées, visites dans la zone, dribbles, possession), les passes perdues (toute issue autre que « recue », intervalle de Wilson à 95 %),
     la vitesse du porteur de champ (part des pas à moins de 1 et 3 m/s), la distance parcourue par équipe (km), puis la pression sur le porteur.

  3. les déclenchements des règles (journaux de décisions de « ./simu match --notes-du-porteur ») :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_59.py regles NOM=d1.jsonl,d2.jsonl,...
     Compte les décisions où « regle_lot59 » est écrit (r288, r289, r288+r289), le choix avant et après n'étant pas dans le fichier : voir la scène de test.
"""
import importlib.util
import io
import json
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
    for k, court in (("r288-le-bonus-ne-fait-pas-gagner-le-pari", "R288"), ("r289-la-contre-attaque-se-conduit", "R289")):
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


def passes_perdues(nom, chemins):
    em = 2.0 * len(chemins)
    passes = perdues = 0
    for chemin in chemins:
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if not ligne.startswith('{"type":"evenement"'):
                    continue
                e = json.loads(ligne)
                if e["genre"] == "passe" and e.get("remise") == "non":
                    passes += 1
                    perdues += 1 if e.get("issue") != "recue" else 0
    lo, hi = base.pm.wilson(perdues, passes)
    print(f"{nom} ({len(chemins)} matchs), les passes : {passes / em:.2f} par équipe et par match ; perdues {perdues / em:.2f} ({100 * perdues / passes:.1f} % [{lo:.1f} ; {hi:.1f}])")


def regles(nom, chemins):
    compte = {}
    decisions = 0
    for chemin in chemins:
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if not ligne.strip():
                    continue
                d = json.loads(ligne)
                decisions += 1
                r = d.get("regle_lot59")
                if r:
                    compte[r] = compte.get(r, 0) + 1
    detail = " ; ".join(f"{k} {v} ({v / (2.0 * len(chemins)):.1f} par équipe et par match)" for k, v in sorted(compte.items())) or "aucune"
    print(f"{nom} ({len(chemins)} matchs, {decisions} décisions) : {detail}")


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
            passes_perdues(nom, chemins)
            print(f"{nom} : la pression sur le porteur")
            M.mesure(chemins)
            M.duels(chemins)
        sys.exit(0)
    if len(sys.argv) >= 3 and sys.argv[1] == "regles":
        for arg in sys.argv[2:]:
            nom, liste = arg.split("=", 1)
            regles(nom, liste.split(","))
        sys.exit(0)
    sys.exit(__doc__)
