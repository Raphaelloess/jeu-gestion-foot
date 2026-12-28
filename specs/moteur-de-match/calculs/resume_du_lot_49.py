#!/usr/bin/env python3
"""Lot 49 : résume le plan « lot-49 » (« ./simu balayage --plan lot-49 ») : les comptes du balayage par configuration, par équipe et par match ; et, des journaux de match, les passes interceptées.

Usage, depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/resume_du_lot_49.py csv qualite/balayage/2026-12-23/lot-49.csv qualite/balayage/2026-12-23/lot-49-graines-9-16.csv
    python3 -I specs/moteur-de-match/calculs/resume_du_lot_49.py journaux base journal1.jsonl [journal2.jsonl ...]   (passes interceptées par équipe et par match)

Les configurations sont reconnues par les clés de leur nom : « ensemble » (qualite/balayage/2026-12-23/candidate-ensemble.txt), puis « r246 » et « r252 » (le défenseur qui
peut intercepter et le marqueur du receveur qui ne coupe pas la ligne), « r258 », « r260 » et « r261 » (lots 44 et 45), « r270 » (lot 49). Chaque configuration avec la
règle du lot 49 se compare, graine par graine, à la même configuration sans elle (l'intervalle à 95 % de l'écart est 1,96 écart-type / racine du nombre de graines ; un intervalle
qui contient zéro n'est pas distinguable du hasard des graines) ; chaque configuration se compare aussi à « ensemble ». Colonnes : les comptes du CSV divisés par deux
(par équipe et par match). La précision des passes est « passes_recues / passes » (centres compris ; Wilson 95 %). Rien n'est jugé, aucun chiffre n'est visé.
"""
import csv
import math
import os
import sys
from collections import OrderedDict

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import precision_des_passes_moteur as pm  # noqa: E402
from resume_du_lot_43 import BANDES, moyenne_et_demi_intervalle  # noqa: E402

COLONNES = ["tirs", "tirs_cadres", "tirs_contres", "buts", "centres", "corners", "fautes", "tacles", "tacles_gagnes", "passes", "passes_recues", "degagements", "touches", "hors_jeu",
            "passes_entrant_surface", "centres_recus", "penaltys"]
CLES = ("r246-interceptions-manquees", "r252-marqueur-du-receveur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours",
        "r268-le-centre-part-de-pres", "r269-pas-d-entree-sur-un-receveur-marque", "r270-la-relance-ne-s-eternise-pas")


def nom_court(config):
    cles = config.split("+")
    nom = "ensemble"
    for c in CLES:
        if c in cles:
            nom += " + " + c.split("-")[0]
    return nom


def references_de(nom):
    """Les références d'une configuration : la même sans la règle du lot 49, et « ensemble »."""
    refs = []
    sans = " + ".join(p for p in nom.split(" + ") if p not in ("r270",))
    if sans != nom:
        refs.append(sans)
    if nom != "ensemble":
        refs.append("ensemble")
    return list(OrderedDict.fromkeys(refs))


def lire(chemins):
    par_config = OrderedDict()
    for chemin in chemins:
        with open(chemin, encoding="utf-8", newline="") as f:
            for ligne in csv.DictReader(f, delimiter=";"):
                nom = nom_court(ligne["configuration"])
                par_config.setdefault(nom, {})[ligne["graine"]] = ligne
    return par_config


def resume(titre, par_config, graines):
    print(titre)
    for config, par_graine in par_config.items():
        par_graine = {g: l for g, l in par_graine.items() if int(g) in graines}
        if not par_graine:
            continue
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
        for ref in references_de(config):
            reference = par_config.get(ref)
            if reference is None:
                continue
            communes = [g for g in par_graine if g in reference]
            if not communes:
                continue
            ecarts = []
            for c in COLONNES + ["tirs_d1", "tirs_d2", "tirs_d3", "tirs_d4"]:
                d = [(float(par_graine[g][c] or 0) - float(reference[g][c] or 0)) / 2 for g in communes]
                m, h = moyenne_et_demi_intervalle(d)
                signe = "" if m - h <= 0 <= m + h else " *"
                ecarts.append(f"{c} {m:+.2f} [{m - h:+.2f} ; {m + h:+.2f}]{signe}")
            print(f"     écart avec {ref}, même graine ({len(communes)} graines ; * = l'intervalle ne contient pas zéro) : " + " ; ".join(ecarts))
            memes = sum(1 for g in communes if par_graine[g]["empreinte"] == reference[g]["empreinte"])
            print(f"     matchs à empreinte identique à {ref} : {memes} sur {len(communes)}")


def mode_csv(chemins):
    par_config = lire(chemins)
    resume("graines 1 à 8", par_config, set(range(1, 9)))
    resume("graines 9 à 16", par_config, set(range(9, 17)))
    resume("graines 1 à 16", par_config, set(range(1, 17)))
    return 0


def mode_journaux(nom, chemins):
    """Les passes (hors remise en jeu) et celles qui sont interceptées, par équipe et par match, lues dans les journaux : événement « passe », remise « non », issue « interceptee »."""
    import json
    passes = interceptees = 0
    for chemin in chemins:
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                e = json.loads(ligne)
                if e.get("type") == "evenement" and e.get("genre") == "passe" and e.get("remise") == "non":
                    passes += 1
                    interceptees += 1 if e.get("issue") == "interceptee" else 0
    lo, hi = pm.wilson(interceptees, passes)
    em = 2 * len(chemins)
    print(f"{nom} ({len(chemins)} matchs) : passes {passes / em:.2f} ; interceptées {interceptees / em:.2f} ({100 * interceptees / passes:.1f} % des passes [{lo:.1f} ; {hi:.1f}])")
    return 0


def main():
    if len(sys.argv) >= 3 and sys.argv[1] == "csv":
        return mode_csv(sys.argv[2:])
    if len(sys.argv) >= 4 and sys.argv[1] == "journaux":
        return mode_journaux(sys.argv[2], sys.argv[3:])
    print(__doc__)
    return 1


if __name__ == "__main__":
    sys.exit(main())
