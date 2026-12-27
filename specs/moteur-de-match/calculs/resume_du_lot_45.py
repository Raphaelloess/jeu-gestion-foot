#!/usr/bin/env python3
"""Lot 45 : résume le plan « lot-45 » (« ./simu balayage --plan lot-45 ») et mesure les journaux rejoués (graines 1 à 4) des mêmes configurations.

Deux emplois, depuis la racine du dépôt :

  1. les comptes du balayage (graines 1 à 8, puis 9 à 16) :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_45.py csv qualite/balayage/2026-12-23/ens-b-r247-r248.csv qualite/balayage/2026-12-23/lot-41.csv \\
           qualite/balayage/2026-12-23/lot-41-graines-9-16.csv qualite/balayage/2026-12-23/lot-45.csv qualite/balayage/2026-12-23/lot-45-graines-9-16.csv
     Les configurations sont reconnues par les clés de leur nom : « ensemble » (qualite/balayage/2026-12-23/candidate-ensemble.txt), « r246 » et « r252 » (le défenseur qui peut
     intercepter et le marqueur du receveur qui ne coupe pas la ligne : lignes « ensemble + r246 + r252 » de lot-41.csv), « r258 » et « r260 » (lot 44 : le contre-pressing et le porteur libre),
     « r261 », « r262 », « r263 » (lot 45). Chaque configuration se compare, graine par graine, à une ou deux références (l'intervalle à 95 % de l'écart est 1,96 écart-type / racine du nombre de
     graines ; un intervalle qui contient zéro n'est pas distinguable du hasard des graines). Colonnes : les comptes du CSV divisés par deux (par équipe et par match). La précision des passes est
     « passes_recues / passes » (Wilson 95 %). Rien n'est jugé, aucun chiffre n'est visé.

  2. les mesures de journaux (ce que le CSV ne compte pas : passes interceptées, ballons repris dans les 6 s, dégagements par issue, tirs pris juste après une passe) :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_45.py journaux NOM=j1.jsonl,j2.jsonl,... [NOM2=...]
     Le premier NOM est la référence ; chaque autre configuration se compare à la référence graine par graine (l'ordre des journaux est celui des graines). Les définitions sont celles de
     diagnostic_lot_44.py (pertes, reprises) et de diagnostic_lot_45.py (dégagements d'un joueur de champ, tir juste après une passe).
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
            "passes_entrant_surface", "centres_recus"]
CLES = ("r246-interceptions-manquees", "r252-marqueur-du-receveur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours",
        "r262-degagement-vers-la-touche", "r263-deuxieme-defenseur-tacle")
ECARTEES = ("r253", "r254", "r255", "r256", "r257", "r259")


def nom_court(config):
    cles = config.split("+")
    nom = "ensemble"
    for c in CLES:
        if c in cles:
            nom += " + " + c.split("-")[0]
    if "r259-ferme-la-course" in cles or any(k in cles for k in ("r253-centre-estime-comme-un-centre", "r254-relance-du-defenseur", "r255-appels-anticipes", "r256-repli-de-la-ligne", "r257-les-milieux-suivent")):
        nom += " + ecartee"
    return nom


def references_de(nom):
    """Les références d'une configuration : celle d'avant le lot 45 (même socle sans R261 à R263) et, pour la dernière, celle d'avant R246 et R252."""
    refs = []
    sans = " + ".join(p for p in nom.split(" + ") if p not in ("r261", "r262", "r263"))
    if sans != nom:
        refs.append(sans)
    if "r246" in nom and "r252" in nom:
        refs.append(" + ".join(p for p in nom.split(" + ") if p not in ("r246", "r252")))
    if nom == "ensemble + r246 + r252" or nom == "ensemble + r258 + r260":
        refs.append("ensemble")
    return list(OrderedDict.fromkeys(refs))


def lire(chemins):
    par_config = OrderedDict()
    for chemin in chemins:
        with open(chemin, encoding="utf-8", newline="") as f:
            for ligne in csv.DictReader(f, delimiter=";"):
                nom = nom_court(ligne["configuration"])
                if "ecartee" in nom:
                    continue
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


# ------------------------------------------------------------------ les journaux

def mesures(chemin):
    import resume_du_lot_44 as r44
    from trames_lot_44 import charger
    res = r44.mesures(chemin)
    m = charger(chemin)
    evs = sorted(m.ev, key=lambda e: e["pas"])
    deg = [e for e in evs if e["genre"] == "degagement" and e["joueur"] != 1]
    res["dégagements d'un joueur de champ (par équipe)"] = len(deg) / 2
    for issue in ("recue", "contree", "interceptee", "sortie"):
        res["dégagements : part " + issue + " (%)"] = 100 * sum(1 for e in deg if e["issue"] == issue) / max(1, len(deg))
    res["touches (ballon mort, par équipe)"] = sum(1 for e in evs if e["genre"] == "ballon_mort" and e["issue"] == "touche") / 2
    res["tacles du journal (par équipe)"] = sum(1 for e in evs if e["genre"] == "duel" and e.get("declencheur") == "tacle") / 2
    res["fautes (par équipe)"] = sum(1 for e in evs if e["genre"] == "faute") / 2
    apres = {"apres_passe_aerienne": 0, "apres_passe_au_sol": 0, "autre": 0}
    apres_pied = {"apres_passe_aerienne": 0, "apres_passe_au_sol": 0, "autre": 0}
    cadres_aerienne = 0
    for i, e in enumerate(evs):
        if e["genre"] != "tir":
            continue
        prev = None
        for j in range(i - 1, -1, -1):
            if evs[j]["genre"] in ("phase", "anticipation", "controle", "possession", "conduite"):
                continue
            prev = evs[j]
            break
        classe = "autre"
        if (prev and prev["genre"] in ("passe", "centre", "degagement", "tete") and prev["equipe"] == e["equipe"] and prev.get("touche_par")
                and prev["touche_par"]["numero"] == e["joueur"] and e["pas"] - prev["pas"] <= 40 and prev["joueur"] != e["joueur"]):
            classe = "apres_passe_aerienne" if (prev.get("trajectoire") == "lobee" or prev["genre"] in ("centre", "tete")) else "apres_passe_au_sol"
        apres[classe] += 1
        if e.get("partie") != "tete":
            apres_pied[classe] += 1
        if classe == "apres_passe_aerienne" and e["issue"] in ("cadre", "arrete", "but"):
            cadres_aerienne += 1
    tirs = max(1, sum(apres.values()))
    res["tirs juste après une passe aérienne (par équipe)"] = apres["apres_passe_aerienne"] / 2
    res["tirs juste après une passe au sol (par équipe)"] = apres["apres_passe_au_sol"] / 2
    res["tirs juste après une passe (% des tirs)"] = 100 * (apres["apres_passe_aerienne"] + apres["apres_passe_au_sol"]) / tirs
    res["tirs du pied juste après une passe aérienne (par équipe)"] = apres_pied["apres_passe_aerienne"] / 2
    res["tirs cadrés juste après une passe aérienne (par équipe)"] = cadres_aerienne / 2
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
