#!/usr/bin/env python3
"""Lot 44 : résume le plan « lot-44 » (« ./simu balayage --plan lot-44 ») et mesure les journaux rejoués (graines 1 à 4) des mêmes configurations.

Deux emplois, depuis la racine du dépôt :

  1. les comptes du balayage (graines 1 à 8, puis 9 à 16) :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_44.py csv qualite/balayage/2026-12-23/ens-b-r247-r248.csv qualite/balayage/2026-12-23/lot-41.csv \\
           qualite/balayage/2026-12-23/lot-41-graines-9-16.csv qualite/balayage/2026-12-23/lot-44.csv qualite/balayage/2026-12-23/lot-44-graines-9-16.csv
     Les configurations sont reconnues par les clés de leur nom : « ensemble » (qualite/balayage/2026-12-23/candidate-ensemble.txt), « r246 » et « r252 » (le défenseur qui peut
     intercepter et le marqueur du receveur qui ne coupe pas la ligne : lignes « ensemble + r246 + r252 » de lot-41.csv), « r258 », « r259 », « r260 » (lot 44). Chaque configuration
     du lot 44 se compare, graine par graine, à « ensemble » (celles qui n'ont pas R246 ni R252) ou à « ensemble + r246 + r252 » (celles qui les ont), avec l'intervalle à 95 %
     (1,96 écart-type / racine du nombre de graines) de l'écart ; un intervalle qui contient zéro n'est pas distinguable du hasard des graines. Colonnes : les comptes du CSV divisés par
     deux (par équipe et par match). La précision des passes est « passes_recues / passes » (Wilson 95 %). Rien n'est jugé, aucun chiffre n'est visé.

  2. les mesures de journaux (ce que le CSV ne compte pas : interceptions de passes, pertes et reprises dans le tiers offensif, temps de possession, vitesse du joueur, arrêts du porteur) :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_44.py journaux NOM=j1.jsonl,j2.jsonl,... [NOM2=...] 
     Le premier NOM est la référence ; chaque autre configuration se compare à la référence graine par graine (l'ordre des journaux est celui des graines). Les définitions sont celles de
     diagnostic_lot_44.py (tiers offensif u >= 17,5 m ; immobile < 0,5 m/s ; attente d'une remise écartée).
"""
import csv
import math
import os
import sys
from collections import OrderedDict

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import precision_des_passes_moteur as pm  # noqa: E402
from resume_du_lot_43 import COLONNES, BANDES, moyenne_et_demi_intervalle  # noqa: E402

CLES = ("r246-interceptions-manquees", "r252-marqueur-du-receveur", "r253-centre-estime-comme-un-centre", "r254-relance-du-defenseur", "r258-contre-pressing", "r259-ferme-la-course", "r260-porteur-libre-avance")


def nom_court(config):
    cles = config.split("+")
    nom = "ensemble"
    for c in CLES:
        if c in cles:
            nom += " + " + c.split("-")[0]
    return nom


def reference_de(nom):
    return "ensemble + r246 + r252" if nom.startswith("ensemble + r246 + r252 +") else "ensemble"


def lire(chemins):
    par_config = OrderedDict()
    for chemin in chemins:
        with open(chemin, encoding="utf-8", newline="") as f:
            for ligne in csv.DictReader(f, delimiter=";"):
                nom = nom_court(ligne["configuration"])
                if "r253" in nom or "r254" in nom:
                    continue
                par_config.setdefault(nom, {})[ligne["graine"]] = ligne
    return par_config


def resume(titre, par_config, graines=None):
    print(titre)
    for config, par_graine in par_config.items():
        if graines is not None:
            par_graine = {g: l for g, l in par_graine.items() if int(g) in graines}
        if not par_graine:
            continue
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


def mode_csv(chemins):
    par_config = lire(chemins)
    resume("graines 1 à 8", par_config, set(range(1, 9)))
    resume("graines 9 à 16", par_config, set(range(9, 17)))
    resume("graines 1 à 16", par_config, set(range(1, 17)))
    return 0


# ------------------------------------------------------------------ les journaux

def mesures(chemin):
    import numpy as np
    from trames_lot_44 import charger
    import diagnostic_lot_44 as d
    m = charger(chemin)
    v = d.vitesses(m)
    att = d.pas_d_attente(m)
    r = d.immobilite(m, v, att)
    pertes = d.perdes(m, v)
    evs = m.ev
    jeu = int((~att).sum())
    en_possession = int(sum(1 for p in range(m.n) if m.porteur[p][0] >= 0 and not att[p]))
    durees = d.possessions(m, att)
    km, vm = d.distance_parcourue(m)
    res = {}
    res["passes"] = sum(1 for e in evs if e["genre"] == "passe" and e["issue"] in ("recue", "interceptee", "contree", "sortie")) / 2
    res["passes interceptées"] = sum(1 for e in evs if e["genre"] == "passe" and e["issue"] == "interceptee") / 2
    res["part de passes interceptées (%)"] = 100 * 2 * res["passes interceptées"] / max(1, 2 * res["passes"])
    res["tirs"] = sum(1 for e in evs if e["genre"] == "tir") / 2
    res["buts"] = sum(1 for e in evs if e["genre"] == "but") / 2
    res["tacles (possession par tacle)"] = sum(1 for e in evs if e["genre"] == "possession" and e["issue"] == "tacle") / 2
    pt, rt = 0, 0
    for e in evs:
        if e["genre"] != "possession" or e.get("perdue_par") is None or e["issue"] == "remise":
            continue
        p = e["pas"]
        gagne = 0 if e["equipe"] == "A" else 1
        x = e["position"][0]
        if x * m.sens[p, gagne] >= 17.5:
            rt += 1
        if x * m.sens[p, 1 - gagne] >= 17.5:
            pt += 1
    res["pertes dans le tiers offensif de celui qui perd"] = pt / 2
    res["reprises dans le tiers offensif de celui qui reprend"] = rt / 2
    res["pertes en jeu (par équipe)"] = len(pertes) / 2
    res["ballon repris dans les 6 s (%)"] = 100 * sum(1 for x in pertes if x["recupere_6s"]) / max(1, len(pertes))
    res["presseurs parmi les 4 plus proches à la perte (3 s)"] = sum(x["presseurs_0_3s"] for x in pertes) / max(1, len(pertes))
    res["temps de possession d'un porteur (% du jeu)"] = 100 * en_possession / max(1, jeu)
    res["durée moyenne d'une possession individuelle (s)"] = sum(durees) / max(1, len(durees))
    res["possessions de plus de 5 s (par match)"] = sum(1 for x in durees if x > 5)
    res["vitesse moyenne d'un joueur de champ (m/s)"] = float(vm)
    res["distance par équipe (km)"] = float(km.mean())
    res["porteur immobile (% des pas de possession)"] = 100 * r["tout porteur immobile"] / max(1, r["tout pas"])
    res["arrêts du porteur d'au moins 1 s (par match)"] = r["arrets >= 1 s"]
    return res


def mode_journaux(args):
    groupes = OrderedDict()
    for a in args:
        nom, _, liste = a.partition("=")
        groupes[nom] = [mesures(c) for c in liste.split(",")]
        print(f"{nom} : {len(groupes[nom])} journaux lus", file=sys.stderr)
    noms = list(groupes)
    ref = groupes[noms[0]]
    cles = list(ref[0])
    print(f"mesures des journaux ({len(ref)} graines ; moyenne [1,96 écart-type / racine du nombre de graines] ; écart avec « {noms[0]} », même graine, * = l'intervalle ne contient pas zéro)")
    for nom in noms:
        print(f"\n== {nom}")
        for k in cles:
            x = [g[k] for g in groupes[nom]]
            mo, h = moyenne_et_demi_intervalle(x)
            ligne = f"   {k} : {mo:.2f} [{mo - h:.2f} ; {mo + h:.2f}]"
            if nom != noms[0]:
                dd = [a[k] - b[k] for a, b in zip(groupes[nom], ref)]
                me, he = moyenne_et_demi_intervalle(dd)
                ligne += f" ; écart {me:+.2f} [{me - he:+.2f} ; {me + he:+.2f}]" + ("" if me - he <= 0 <= me + he else " *")
            print(ligne)
    return 0


def main():
    if len(sys.argv) < 3 or sys.argv[1] not in ("csv", "journaux"):
        print(__doc__)
        return 1
    return mode_csv(sys.argv[2:]) if sys.argv[1] == "csv" else mode_journaux(sys.argv[2:])


if __name__ == "__main__":
    sys.exit(main())
