"""Lot 64 : résume le plan « lot-64 » (« ./simu balayage --plan lot-64 ») : L63 (K15 + R296 + R297, 57 lots), L63 + R298, L63 + R299, L63 + R298 + R299 (le lot 64).
Même méthode que les lots 52 à 63 (resume_du_lot_52.py, dont ce programme reprend la lecture et l'intervalle) ; la référence est L63.

  python3 -I specs/moteur-de-match/calculs/resume_du_lot_64.py csv qualite/balayage/2026-12-23/lot-64.csv

Comptes par équipe et par match (le CSV a les deux équipes : on divise par deux) ; écart avec L63, même graine, intervalle à 95 % = 1,96 écart-type / racine du nombre de graines ; * = l'intervalle ne contient pas zéro.
Tranches de distance du CSV : d1 < 11 m, d2 11 à 18, d3 18 à 25, d4 25 et plus. ATTENTION : le balayage attribue un but à la tranche du DERNIER tir cadré de l'équipe, même si le but n'a pas de tir
(voir resume_du_lot_63.py) : les buts de plus de 18 m se comptent dans les journaux (coups_francs_dispo_lot_64.py), pas ici.
Rien n'est jugé, aucun chiffre n'est visé.
"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import resume_du_lot_52 as base  # noqa: E402

REFERENCE = "L63"
COLONNES = ["tirs", "tirs_cadres", "buts", "buts_d3", "buts_d4", "tirs_d3", "tirs_d4", "arrets_captes", "arrets_repousses",
            "centres", "corners", "coups_francs", "fautes", "penaltys", "passes", "conduites"]
COURTS = (("r298-les-attaquants-du-coup-franc-derriere-le-cercle-du-mur", "R298"), ("r299-le-coup-franc-proche-attend-ses-marqueurs", "R299"))


def nom_court(config):
    cles = config.split("+")
    nom = REFERENCE
    for k, court in COURTS:
        if k in cles:
            nom += " + " + court
    return nom


base.nom_court = nom_court


def valeur(ligne, colonne):
    return float(ligne[colonne] or 0)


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
        for c in COLONNES:
            m, h = base.moyenne_et_demi_intervalle([valeur(l, c) / 2 for l in lignes])
            morceaux.append(f"{c} {m:.2f} [{m - h:.2f} ; {m + h:.2f}]")
        print("     " + " ; ".join(morceaux))
        if config != REFERENCE and reference:
            communes = [g for g in par_graine if g in reference]
            ecarts = []
            for c in COLONNES:
                d = [(valeur(par_graine[g], c) - valeur(reference[g], c)) / 2 for g in communes]
                m, h = base.moyenne_et_demi_intervalle(d)
                signe = "" if m - h <= 0 <= m + h else " *"
                ecarts.append(f"{c} {m:+.2f} [{m - h:+.2f} ; {m + h:+.2f}]{signe}")
            print(f"     écart avec L63, même graine ({len(communes)} graines ; * = l'intervalle ne contient pas zéro) : " + " ; ".join(ecarts))
            memes = sum(1 for g in communes if par_graine[g]["empreinte"] == reference[g]["empreinte"])
            print(f"     matchs à empreinte identique à L63 : {memes} sur {len(communes)}")


def main(chemins):
    par_config = base.lire(chemins)
    resume("graines 1 à 8", par_config, set(range(1, 9)))
    resume("graines 9 à 16", par_config, set(range(9, 17)))
    resume("graines 1 à 16", par_config, set(range(1, 17)))
    return 0


if __name__ == "__main__":
    if len(sys.argv) >= 3 and sys.argv[1] == "csv":
        sys.exit(main(sys.argv[2:]))
    sys.exit(__doc__)
