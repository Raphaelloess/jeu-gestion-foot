#!/usr/bin/env python3
"""Lot 52 : résume le plan « lot-52 » (« ./simu balayage --plan lot-52 ») : F (configuration d'ensemble n°2, 46 lots), F + R274, F + R275, F + les deux ; et mesure les journaux de ces configurations.

Deux emplois, depuis la racine du dépôt :

  1. les comptes du balayage (un ou plusieurs CSV : graines 1 à 8, 9 à 16) :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_52.py csv qualite/balayage/2026-12-23/lot-52.csv qualite/balayage/2026-12-23/lot-52-graines-9-16.csv
     Les configurations sont reconnues par les clés de leurs lots : « F » (ni r274 ni r275), « F + R274 », « F + R275 », « F + R274 + R275 ». Les comptes du CSV sont divisés par deux (par équipe et par match).
     Chaque configuration avec une règle se compare à F, graine par graine : l'écart est la moyenne des écarts, son intervalle à 95 % est 1,96 écart-type / racine du nombre de graines ; * = l'intervalle ne contient
     pas zéro. Trois séries : graines 1 à 8, 9 à 16, 1 à 16. Rien n'est jugé, aucun chiffre n'est visé.

  2. les mesures de journaux (ce que le CSV ne compte pas) :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_52.py journaux NOM=j1.jsonl,j2.jsonl,... [NOM2=...]
     Par équipe et par match : passes (hors centres, hors remises), passes interceptées (part des passes, Wilson 95 %), part des passes qui partent du tiers défensif, visites dans la zone de moins de 25 m
     (définition du lot 47), part de possession (temps entre deux événements « possession », en pas, par équipe), passes par minute de possession (repère voisin, autre fournisseur et autre définition : InStat, 35 championnats, au plus 18,2 en Bundesliga, recherche/statistiques/01, R26), intervalle médian entre deux passes d'une même séquence, dribbles tentés.
"""
import csv
import importlib.util
import json
import os
import sys
from collections import OrderedDict, defaultdict

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import precision_des_passes_moteur as pm  # noqa: E402
from resume_du_lot_43 import moyenne_et_demi_intervalle  # noqa: E402

COLONNES = ["tirs", "tirs_cadres", "buts", "tirs_d1", "tirs_d2", "tirs_d3", "tirs_d4", "centres", "corners", "fautes", "penaltys", "passes", "passes_recues", "degagements", "duels_sol", "tacles", "dribbles", "conduites"]


def nom_court(config):
    cles = config.split("+")
    nom = "F"
    for k, court in (("r274-le-porteur-libre-regarde", "R274"), ("r275-la-passe-qui-ne-rapporte-rien", "R275")):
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
        part = 100 * sum(float(l["passes_recues"]) for l in lignes) / sum(float(l["passes"]) for l in lignes)
        print(f"     passes reçues / passes : {part:.1f} %")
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



# ----------------------------------------------------------------------------- les journaux
_spec = importlib.util.spec_from_file_location("l48", os.path.join(os.path.dirname(os.path.abspath(__file__)), "entrees_dans_la_zone_lot_48.py"))
L = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(L)
L47 = L.L47


def mesurer_journaux(nom, chemins):
    em = 2.0 * len(chemins)
    passes = interceptees = dribbles = 0
    tiers_def = tot_hors_centres = 0
    visites = 0
    intervalles = []
    pas_possession = {"A": 0, "B": 0}
    for chemin in chemins:
        courant, depuis, dernier = None, 0, 0
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if not ligne.startswith('{"type":"evenement"'):
                    continue
                e = json.loads(ligne)
                g = e["genre"]
                dernier = e["pas"]
                if g == "passe" and e.get("remise") == "non":
                    passes += 1
                    interceptees += 1 if e.get("issue") == "interceptee" else 0
                elif g == "duel" and e.get("declencheur") == "dribble":
                    dribbles += 1
                if g == "possession" and e.get("equipe") in ("A", "B"):
                    if courant is not None:
                        pas_possession[courant] += e["pas"] - depuis
                    courant, depuis = e["equipe"], e["pas"]
        if courant is not None:
            pas_possession[courant] += dernier - depuis
        periodes, prises = L.lire_moteur(chemin)
        for norm in periodes:
            for e in norm:
                if e["genre"] == "passe" and not e["centre"] and e["x1"] is not None:
                    tot_hors_centres += 1
                    tiers_def += 1 if e["x0"] < -17.5 else 0
            seqs = L47.sequences(norm)
            visites += len(L.visites(seqs))
            for equipe, evs, raison, fin in seqs:
                ps = [e for e in evs if e["genre"] == "passe" and not e["centre"] and e["x1"] is not None]
                intervalles += [b["t"] - a["t"] for a, b in zip(ps, ps[1:])]
    lo, hi = pm.wilson(interceptees, passes)
    intervalles.sort()
    mediane = intervalles[len(intervalles) // 2]
    total_pas = pas_possession["A"] + pas_possession["B"]
    print(f"{nom} ({len(chemins)} matchs) : passes {passes / em:.2f} ; interceptées {interceptees / em:.2f} ({100 * interceptees / passes:.1f} % des passes [{lo:.1f} ; {hi:.1f}]) ; "
          f"passes du tiers défensif (centres exclus) {100 * tiers_def / tot_hors_centres:.1f} % ; visites dans la zone {visites / em:.2f} ; "
          f"possession de A {100 * pas_possession['A'] / total_pas:.1f} % ; passes par minute de possession (par équipe, hors centres) {tot_hors_centres / (total_pas * 0.1 / 60.0):.2f} ; intervalle médian entre deux passes {mediane:.2f} s ; dribbles tentés {dribbles / em:.2f}")


def main(chemins):
    par_config = lire(chemins)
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
            mesurer_journaux(nom, liste.split(","))
        sys.exit(0)
    sys.exit(__doc__)
