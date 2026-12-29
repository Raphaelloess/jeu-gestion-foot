#!/usr/bin/env python3
"""Lot 56 : résume le plan « lot-56 » (« ./simu balayage --plan lot-56 ») : F (configuration d'ensemble n°2, 46 lots), F + R282, F + R283, F + R282 + R283 (le lot 56), F + R276 + R277 (le lot 53), F + les lots 53 et 56 ;
et mesure les journaux de ces configurations (le porteur : course_du_porteur_lot_54.py ; sa conduite et la pression qu'il subit : conduite_du_porteur_lot_55.py).

Même méthode que les lots 52 à 55 (resume_du_lot_52.py, dont ce programme reprend les fonctions) ; seuls les noms des règles changent.

  1. les comptes du balayage :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_56.py csv qualite/balayage/2026-12-23/lot-56.csv
     Comptes par équipe et par match ; écart avec F, même graine, intervalle à 95 % = 1,96 écart-type / racine du nombre de graines ; * = l'intervalle ne contient pas zéro. Puis l'écart de « F + les lots 53 et 56 »
     avec « F + R276 + R277 » (ce que le lot 56 ajoute au lot 53). Rien n'est jugé, aucun chiffre n'est visé.

  2. les mesures de journaux (ce que le CSV ne compte pas) :
       python3 -I specs/moteur-de-match/calculs/resume_du_lot_56.py journaux NOM=j1.jsonl,j2.jsonl,... [NOM2=...]
     Par match : tout ce que mesure resume_du_lot_52.py, puis, pour le porteur de champ : vitesse moyenne, part des pas à moins de 1 m/s et à moins de 3 m/s, part de temporisation, vitesse en conduite ; et la distance
     parcourue par équipe (km, joueurs de champ ; réel 108 à 115 km par équipe : recherche/statistiques/05-table-de-reference-du-moteur.md).
"""
import importlib.util
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import resume_du_lot_52 as base  # noqa: E402

_spec55 = importlib.util.spec_from_file_location("q55", os.path.join(os.path.dirname(os.path.abspath(__file__)), "conduite_du_porteur_lot_55.py"))
Q = importlib.util.module_from_spec(_spec55)
_spec55.loader.exec_module(Q)
_spec56 = importlib.util.spec_from_file_location("r56", os.path.join(os.path.dirname(os.path.abspath(__file__)), "reception_du_receveur_lot_56.py"))
R = importlib.util.module_from_spec(_spec56)
_spec56.loader.exec_module(R)
_spec = importlib.util.spec_from_file_location("p54", os.path.join(os.path.dirname(os.path.abspath(__file__)), "course_du_porteur_lot_54.py"))
P = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(P)


def nom_court(config):
    cles = config.split("+")
    nom = "F"
    for k, court in (("r276-l-attente-ne-dure-pas", "R276"), ("r277-le-porteur-lance-garde-son-cap", "R277"), ("r282-le-receveur-lance-garde-sa-vitesse", "R282"), ("r283-la-reprise-part-deja-vers-l-avant", "R283")):
        if k in cles:
            nom += " + " + court
    return nom


base.nom_court = nom_court


def comparer(par_config, nom, reference, graines):
    """L'écart de « nom » avec « reference », même graine."""
    a, r = par_config.get(nom, {}), par_config.get(reference, {})
    communes = [g for g in a if g in r and int(g) in graines]
    if not communes:
        return
    ecarts = []
    for c in base.COLONNES:
        d = [(float(a[g][c] or 0) - float(r[g][c] or 0)) / 2 for g in communes]
        m, h = base.moyenne_et_demi_intervalle(d)
        signe = "" if m - h <= 0 <= m + h else " *"
        ecarts.append(f"{c} {m:+.2f} [{m - h:+.2f} ; {m + h:+.2f}]{signe}")
    print(f"  {nom} contre {reference}, même graine ({len(communes)} graines) : " + " ; ".join(ecarts))


def mesurer_le_porteur(nom, chemins):
    vitesses, moins1, moins3, tempo, conduite = [], [], [], [], []
    km = []
    for c in chemins:
        pos = P.possessions(P.charger(c))
        pas = [v for _, p in pos for v in P.vitesses(p)]
        vitesses.append(sum(pas) / len(pas))
        moins1.append(sum(1 for v in pas if v < 1) / len(pas))
        moins3.append(sum(1 for v in pas if v < 3) / len(pas))
        motifs = [(v, p[2]) for _, ps in pos for v, p in zip(P.vitesses(ps), ps[1:])]
        tempo.append(sum(1 for _, m in motifs if m == "temporisation") / len(motifs))
        cond = [v for v, m in motifs if m == "conduite"]
        conduite.append(sum(cond) / len(cond))
        d = P.distance_par_equipe(c)
        km.extend([d["A"], d["B"]])
    n = len(chemins)
    print(f"{nom} ({n} matchs), le porteur de champ : vitesse moyenne {sum(vitesses) / n:.2f} m/s ; pas à moins de 1 m/s {100 * sum(moins1) / n:.1f} % ; à moins de 3 m/s {100 * sum(moins3) / n:.1f} % ; "
          f"pas de temporisation {100 * sum(tempo) / n:.1f} % ; vitesse moyenne en conduite {sum(conduite) / n:.2f} m/s ; distance parcourue {sum(km) / len(km):.1f} km par équipe et par match")


def main(chemins):
    par_config = base.lire(chemins)
    base.resume("graines 1 à 8", par_config, set(range(1, 9)))
    base.resume("graines 9 à 16", par_config, set(range(9, 17)))
    base.resume("graines 1 à 16", par_config, set(range(1, 17)))
    print("CE QUE LE LOT 56 AJOUTE AU LOT 53 (graines 1 à 16)")
    comparer(par_config, "F + R276 + R277 + R282 + R283", "F + R276 + R277", set(range(1, 17)))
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
            Q.le_porteur(nom, [(c, c.replace(".journal.jsonl", ".decisions.jsonl")) for c in chemins])
            print(f"{nom} : le porteur selon le temps depuis l'obtention, puis les réceptions")
            R.mode_porteur([c + ":" + c.replace(".journal.jsonl", ".decisions.jsonl") for c in chemins])
            R.mode_receptions([c + ":" + c.replace(".journal.jsonl", ".decisions.jsonl") for c in chemins])
        sys.exit(0)
    sys.exit(__doc__)
