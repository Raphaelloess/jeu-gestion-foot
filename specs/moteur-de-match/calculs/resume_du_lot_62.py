"""Lot 62 : résume le plan « lot-62 » (« ./simu balayage --plan lot-62 ») : K15 (K14 + R290 + R291, 55 lots), K15 + R294, K15 + R295, K15 + R294 + R295 (le lot 62), K15 + R292 + R293 (le lot 61) et K15 + lot 61 + lot 62 ;
et mesure les journaux de ces configurations (le porteur : course_du_porteur_lot_54.py ; la pression : pression_sur_le_porteur_lot_57.py ; les passes perdues : ici ; la vitesse par tranche de temps : conduite_avec_ballon_lot_60.py).

Même méthode que les lots 52 à 60 (resume_du_lot_52.py, dont ce programme reprend les fonctions) ; seuls les noms des règles et la référence (K15, pas K14) changent.

  1. les comptes du balayage :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_62.py csv qualite/balayage/2026-12-23/lot-62.csv
     Comptes par équipe et par match ; écart avec K15, même graine, intervalle à 95 % = 1,96 écart-type / racine du nombre de graines ; * = l'intervalle ne contient pas zéro. Rien n'est jugé, aucun chiffre n'est visé.

  2. les mesures de journaux (ce que le CSV ne compte pas) :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_62.py journaux NOM=j1.jsonl,j2.jsonl,... [NOM2=...]
     Par match : tout ce que mesure resume_du_lot_52.py (passes, interceptées, visites dans la zone, dribbles, possession), les passes perdues (toute issue autre que « recue », intervalle de Wilson à 95 %),
     la vitesse du porteur de champ (part des pas à moins de 1 et 3 m/s), la distance parcourue par équipe (km), puis la pression sur le porteur.
     La vitesse par tranche de temps depuis l'obtention : conduite_avec_ballon_lot_60.py bilan NOM=journal:decisions,... (il lit aussi les décisions de « ./simu match --notes-du-porteur »).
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

REFERENCE = "K15"
# La deuxième référence : K15 + le lot 61 (R292 + R293) ; le lot 62 posé dessus se compare à elle.
REFERENCE_LOT_61 = "K15 + R292 + R293"


def nom_court(config):
    cles = config.split("+")
    nom = REFERENCE
    for k, court in (("r292-le-porteur-que-rien-ne-presse-avance", "R292"), ("r293-l-attente-sert-a-proteger", "R293"),
                     ("r294-le-duel-prevu-ne-juge-que-l-engagement", "R294"), ("r295-le-duel-prevu-juge-la-duree-jusqu-a-d", "R295")):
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
            print(f"     écart avec K15, même graine ({len(communes)} graines ; * = l'intervalle ne contient pas zéro) : " + " ; ".join(ecarts))
            memes = sum(1 for g in communes if par_graine[g]["empreinte"] == reference[g]["empreinte"])
            print(f"     matchs à empreinte identique à K15 : {memes} sur {len(communes)}")
        if config.startswith(REFERENCE_LOT_61 + " + ") and par_config.get(REFERENCE_LOT_61):
            ref61 = par_config[REFERENCE_LOT_61]
            communes = [g for g in par_graine if g in ref61]
            ecarts = []
            for c in base.COLONNES:
                d = [(float(par_graine[g][c] or 0) - float(ref61[g][c] or 0)) / 2 for g in communes]
                m, h = base.moyenne_et_demi_intervalle(d)
                signe = "" if m - h <= 0 <= m + h else " *"
                ecarts.append(f"{c} {m:+.2f} [{m - h:+.2f} ; {m + h:+.2f}]{signe}")
            print(f"     écart avec {REFERENCE_LOT_61}, même graine ({len(communes)} graines) : " + " ; ".join(ecarts))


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
    sys.exit(__doc__)
