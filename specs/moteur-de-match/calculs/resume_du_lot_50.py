#!/usr/bin/env python3
"""Lot 50 : résume le plan « lot-50 » (« ./simu balayage --plan lot-50 ») et mesure les journaux des mêmes configurations.

Deux emplois, depuis la racine du dépôt :

  1. les comptes du balayage (graines 1 à 8, 9 à 16, puis 1 à 16) :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_50.py csv qualite/balayage/2026-12-23/lot-50.csv qualite/balayage/2026-12-23/lot-50-graines-9-16.csv
     Les configurations sont reconnues par les clés de leur nom : « ensemble », puis « r246 », « r252 », « r258 », « r260 », « r261 » (la base) et « r271 » (lot 50). La configuration avec R271 se compare, graine par
     graine, à la même sans elle (l'intervalle à 95 % de l'écart est 1,96 écart-type / racine du nombre de graines ; un intervalle qui contient zéro n'est pas distinguable du hasard des graines). Colonnes : les comptes du CSV
     divisés par deux (par équipe et par match). La précision des passes est « passes_recues / passes » (centres compris ; Wilson 95 %). Rien n'est jugé, aucun chiffre n'est visé.

  2. les mesures de journaux (ce que le CSV ne compte pas : duels, dribbles, dépossessions, contact, possessions longues entourées, distance) :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_50.py journaux NOM=j1.jsonl,j2.jsonl,... [NOM2=...]
     Le premier NOM est la référence ; chaque autre se compare à la référence graine par graine (l'ordre des journaux est celui des graines). Définitions : celles de contacts_lot_50.py (contact = adversaire de champ
     à moins de 2 m du porteur ; dribble = événement « duel » déclenché par un dribble ; issue « defenseur_elimine » = le dribbleur passe, « ballon_gagne » = le défenseur prend le ballon) et de diagnostic_lot_44.py
     (possession de 5 s ou plus avec un adversaire à 3 m ou moins 70 % du temps ou plus ; distance par équipe, gardien compris).
"""
import csv
import os
import sys
from collections import OrderedDict, Counter

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import precision_des_passes_moteur as pm  # noqa: E402
from resume_du_lot_43 import BANDES, moyenne_et_demi_intervalle  # noqa: E402

COLONNES = ["tirs", "tirs_cadres", "tirs_contres", "buts", "centres", "corners", "fautes", "tacles", "tacles_gagnes", "dribbles", "dribbles_faute", "duels_sol", "passes", "passes_recues",
            "degagements", "touches", "hors_jeu", "passes_entrant_surface", "centres_recus", "penaltys"]
CLES = ("r246-interceptions-manquees", "r252-marqueur-du-receveur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours", "r271-le-dribble-s-engage")


def nom_court(config):
    cles = config.split("+")
    nom = "ensemble"
    for c in CLES:
        if c in cles:
            nom += " + " + c.split("-")[0]
    return nom


def references_de(nom):
    refs = []
    sans = " + ".join(p for p in nom.split(" + ") if p != "r271")
    if sans != nom:
        refs.append(sans)
    return refs


def lire(chemins):
    par_config = OrderedDict()
    for chemin in chemins:
        with open(chemin, encoding="utf-8", newline="") as f:
            for ligne in csv.DictReader(f, delimiter=";"):
                par_config.setdefault(nom_court(ligne["configuration"]), {})[ligne["graine"]] = ligne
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
    import numpy as np
    from trames_lot_44 import charger
    import diagnostic_lot_44 as d
    from contacts_lot_50 import pertes_du_porteur
    m = charger(chemin)
    v = d.vitesses(m)
    att = d.pas_d_attente(m)
    evs = m.ev
    res = OrderedDict()
    duels = Counter()
    for e in evs:
        if e["genre"] == "duel" and e.get("sorte") == "sol":
            duels[(e["declencheur"], e["issue"])] += 1
    sol = sum(duels.values())
    dr = {k: duels[("dribble", k)] for k in ("defenseur_elimine", "ballon_gagne", "faute")}
    ta = {k: duels[("tacle", k)] for k in ("ballon_gagne", "defenseur_elimine", "faute")}
    res["duels au sol engagés (journal)"] = sol / 2
    res["dribbles tentés"] = sum(dr.values()) / 2
    res["dribbles réussis (le dribbleur passe)"] = dr["defenseur_elimine"] / 2
    res["dribbles perdus (le défenseur prend le ballon)"] = dr["ballon_gagne"] / 2
    res["dribbles qui finissent en faute"] = dr["faute"] / 2
    res["tacles tentés"] = sum(ta.values()) / 2
    res["tacles : ballon gagné"] = ta["ballon_gagne"] / 2
    res["tacles : fautes"] = ta["faute"] / 2
    pertes = pertes_du_porteur(m)
    au_contact = sum(c for (iss, cont), c in pertes.items() if cont == "au contact")
    res["dépossessions au contact (tacle ou ballon lâché)"] = au_contact / 2
    res["dont tacle gagné par le défenseur"] = sum(c for (iss, cont), c in pertes.items() if cont == "au contact" and iss == "tacle") / 2
    # contact : pas de possession d'un joueur de champ avec un adversaire de champ à moins de 2 m
    pas_pos, pas_contact = 0, 0
    for p in range(1, m.n):
        if m.etat[p] != "tenu":
            continue
        eq, num = int(m.porteur[p, 0]), int(m.porteur[p, 1])
        if num < 1 or m.motif[p, eq, num - 1] == "gardien":
            continue
        pas_pos += 1
        pp = m.pos[p, eq, num - 1]
        if min(float(np.hypot(*(m.pos[p, 1 - eq, k] - pp))) for k in range(1, 11)) < 2.0:
            pas_contact += 1
    res["secondes de contact (adversaire à moins de 2 m), par équipe"] = pas_contact / 10.0 / 2
    res["part des pas de possession au contact (%)"] = 100.0 * pas_contact / max(1, pas_pos)
    res["dépossessions au contact par seconde de contact"] = au_contact / max(1.0, pas_contact / 10.0)
    cas = d.porteur_escorte(m, v, att)
    res["possessions de 5 s ou plus avec un adversaire à 3 m ou moins 70 % du temps (par match)"] = sum(1 for c in cas if c["duree_s"] >= 5 and c["part_avec_adv_3m"] >= 0.7)
    res["possessions d'un joueur de plus de 5 s (par match)"] = sum(1 for x in d.possessions(m, att) if x > 5)
    res["pas de pressing ou d'engagement d'un adversaire sur ces possessions (%)"] = 100.0 * (
        sum(c["pas_avec_pressing"] * c["duree_s"] for c in cas if c["duree_s"] >= 5 and c["part_avec_adv_3m"] >= 0.7)
        / max(1e-9, sum(c["duree_s"] for c in cas if c["duree_s"] >= 5 and c["part_avec_adv_3m"] >= 0.7)))
    km, vm = d.distance_parcourue(m)
    res["distance par équipe (km)"] = float(km.mean())
    res["passes"] = sum(1 for e in evs if e["genre"] == "passe" and e["issue"] in ("recue", "interceptee", "contree", "sortie")) / 2
    res["passes interceptées"] = sum(1 for e in evs if e["genre"] == "passe" and e["issue"] == "interceptee") / 2
    res["tirs"] = sum(1 for e in evs if e["genre"] == "tir") / 2
    res["buts"] = sum(1 for e in evs if e["genre"] == "but") / 2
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
    print(f"mesures des journaux ({len(ref)} graines ; par équipe et par match sauf mention ; moyenne [1,96 écart-type / racine du nombre de graines] ; écart avec « {noms[0]} », même graine, * = l'intervalle ne contient pas zéro)")
    for nom in noms:
        print(f"\n== {nom}")
        for k in cles:
            x = [g[k] for g in groupes[nom]]
            mo, h = moyenne_et_demi_intervalle(x)
            ligne = f"   {k} : {mo:.3f} [{mo - h:.3f} ; {mo + h:.3f}]"
            if nom != noms[0]:
                dd = [a[k] - b[k] for a, b in zip(groupes[nom], ref)]
                me, he = moyenne_et_demi_intervalle(dd)
                ligne += f" ; écart {me:+.3f} [{me - he:+.3f} ; {me + he:+.3f}]" + ("" if me - he <= 0 <= me + he else " *")
            print(ligne)
    return 0


def main():
    if len(sys.argv) >= 3 and sys.argv[1] == "csv":
        return mode_csv(sys.argv[2:])
    if len(sys.argv) >= 3 and sys.argv[1] == "journaux":
        return mode_journaux(sys.argv[2:])
    print(__doc__)
    return 1


if __name__ == "__main__":
    sys.exit(main())
