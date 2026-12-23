#!/usr/bin/env python3
"""Lot 14b « étalonnage de la précision » : le tableau d'après l'étalonnage, refait à partir des rapports bruts.

Ce que ça fait : lit les rapports du programme mesure_valeur_de_la_possession gardés dans mesures_lot_14/ (lot 14, avant :
L14-base.txt, L14-diff.txt) et dans mesures_lot_14b/ (lot 14 plus l'étalonnage, coefficient du fichier de réglages :
L14b-base.txt, L14b-diff.txt), et écrit pour chaque scénario deux tableaux en Markdown :
1. les mesures du tir contre la table 05 (recherche/statistiques/05-table-de-reference-du-moteur.md) : tirs, tirs cadrés,
   buts, contrés, lieu des tirs, buts par tir dans la surface et hors de la surface, arrêts du gardien ;
2. par bande de distance au but : tirs, tirs cadrés (ceux que le gardien juge : ni contrés ni déviés avant lui), buts
   par tir, arrêts sur ces tirs cadrés.
Moyennes par équipe et par match (± la demi-largeur de l'intervalle à 95 % de la moyenne) ; parts avec leur intervalle
à 95 % de Wilson.

L'étalonnage n'a lu QUE la part cadrée du scénario « base » (graines 3 à 12). Tout le reste de ces tableaux est un
constat d'après coup : des signaux, jamais des cibles. Rien d'autre n'a été réglé.

Commande à copier, depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/tableau_lot_14b.py
Ce qu'on doit voir : « ### base » puis deux tableaux, « ### differencie » puis deux tableaux, « ### base, graines 13 à 22
(contrôle …) » puis un tableau (mesures_lot_14b/L14b-base-graines-13-a-22.txt : dix graines que la recherche n'a pas
vues) ; une étape pas encore mesurée est dite « pas mesurée ».
"""
import math
import os
import re

ICI = os.path.dirname(os.path.abspath(__file__))

ETAPES = [
    ("mesures_lot_14", "L14", "Lot 14 (étalonnage éteint)"),
    ("mesures_lot_14b", "L14b", "Lot 14 + étalonnage (lot 14b)"),
]

ENTETE_1 = ("Étape", "Matchs", "Tirs par équipe", "Cadrés par équipe", "Part cadrée", "Buts par équipe", "Contrés", "Hors surface",
            "Distance des tirs", "Buts par tir, dans la surface", "Buts par tir, hors surface", "Arrêts par équipe",
            "Part des cadrés jugés qui sont arrêtés")
TABLE_05 = ("**Table 05 (réel)**", "—", "11,5 à 14 (L1)", "4,0 à 5,5 (L2)", "35 à 41 % (L2)", "1,2 à 1,5 (L3)", "sans source (L32)",
            "31,7 à 38 % (L4, L5)", "13,6 à 16,1 m (L28)", "14,7 % (L4)", "4,2 % (L4)",
            "2,5 à 4,3 (calcul : cadrés − buts)", "62 à 78 % (calcul : 1 − buts ÷ cadrés)")

ENTETE_2 = ("Bande de distance au but", "Étape", "Tirs", "Part des tirs", "Cadrés (ceux que le gardien juge)", "Buts par tir", "Arrêtés, sur les cadrés")
BANDES = ("moins de 6 m", "6 à 12 m", "12 à 18 m", "18 à 25 m", "25 m et plus")


def fr(texte):
    return texte.replace(".", ",")


def wilson(k, n):
    """L'intervalle à 95 % de Wilson d'une part k sur n, écrit « p % [bas ; haut] (k sur n) »."""
    if n == 0:
        return "sans objet (0 cas)"
    z = 1.96
    p = k / n
    centre = (p + z * z / (2 * n)) / (1 + z * z / n)
    demi = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / (1 + z * z / n)
    return fr("%.1f %% [%.1f ; %.1f] (%d sur %d)" % (100 * p, 100 * max(0.0, centre - demi), 100 * min(1.0, centre + demi), k, n))


def lire(chemin):
    if not os.path.exists(chemin):
        return None
    texte = open(chemin, encoding="utf-8").read()
    deux = re.search(r"Les deux équipes : tirs ([\d.]+) ± ([\d.]+) ; buts ([\d.]+ ± [\d.]+) ; cadrés ([\d.]+) % \[[^\]]*\] ; "
                     r"contrés ([\d.]+ % \[[^\]]*\]) ; hors surface ([\d.]+ % \[[^\]]*\]) ; distance moyenne des tirs ([\d.]+) m ; "
                     r"buts par tir dans la surface ([\d.]+ % \[[^\]]*\]) ; hors surface ([\d.]+ % \[[^\]]*\])", texte)
    matchs = re.search(r"^ABLATION12;[a-z]+;[^;]*;(\d+);", texte, re.M)
    total = re.search(r"^  Tirs : (\d+) dont", texte, re.M)
    if deux is None or matchs is None or total is None:
        return None
    n = int(matchs.group(1))
    tirs = int(total.group(1))
    # Les tirs cadrés : le compte exact de la ligne « ETALONNAGE; » quand elle existe (lot 14b), sinon la part du rapport × les tirs.
    exact = re.search(r"^ETALONNAGE;[a-z]+;[^;]*;[\d.]+;\d+;(\d+);(\d+);", texte, re.M)
    cadres = int(exact.group(2)) if exact else round(tirs * float(deux.group(4)) / 100.0)
    bandes = {}
    for bande in BANDES:
        ligne = re.search(r"^    %s\s*\|\s*(\d+) \| [\d,]+ %% \[[^\]]*\] \((\d+) sur \d+\)" % re.escape(bande), texte, re.M)
        # Bloc « Lot 12 », (a) : les tirs cadrés que le gardien juge (ni contrés ni déviés avant lui) et ceux qu'il arrête.
        juges = re.search(r"^      %s : [\d,]+ par match ; arrêtés : [\d,]+ %% \[[^\]]*\] \((\d+) sur (\d+)\)" % re.escape(bande), texte, re.M)
        if ligne is None or juges is None:
            return None
        bandes[bande] = (int(ligne.group(1)), int(juges.group(2)), int(ligne.group(2)), int(juges.group(2)), int(juges.group(1)))
    # La ligne « sans le temps de réagir » du même bloc est un sous-ensemble de ces tirs : elle ne s'ajoute pas.
    arretes = sum(b[4] for b in bandes.values())
    juges = sum(b[3] for b in bandes.values())
    coefficient = re.search(r"tir\.coefficient_dispersion_match = ([\d.]+) \(([^)]*)\)", texte)
    return {
        "n": n, "tirs": tirs, "cadres": cadres, "tirs_m": "%s ± %s" % (deux.group(1), deux.group(2)), "buts_m": deux.group(3),
        "part_cadree": float(deux.group(4)), "contres": deux.group(5), "hors": deux.group(6), "distance": deux.group(7),
        "dans": deux.group(8), "dehors": deux.group(9), "bandes": bandes, "arretes": arretes, "juges": juges,
        "coefficient": coefficient.group(1) + " (" + coefficient.group(2) + ")" if coefficient else None,
    }


def ligne_1(nom, m):
    if m is None:
        return (nom,) + ("pas mesurée",) * (len(ENTETE_1) - 1)
    par_equipe = 2.0 * m["n"]
    return (nom, str(m["n"]), fr(m["tirs_m"]), fr("%.2f" % (m["cadres"] / par_equipe)), wilson(m["cadres"], m["tirs"]), fr(m["buts_m"]),
            fr(m["contres"]), fr(m["hors"]), fr(m["distance"]) + " m", fr(m["dans"]), fr(m["dehors"]),
            fr("%.2f" % (m["arretes"] / par_equipe)), wilson(m["arretes"], m["juges"]))


def tableau(entete, lignes):
    print("| " + " | ".join(entete) + " |")
    print("|" + "---|" * len(entete))
    for ligne in lignes:
        print("| " + " | ".join(ligne) + " |")
    print()


def main():
    for scenario, suffixe in (("base", "base"), ("differencie", "diff")):
        mesures = [(nom, lire(os.path.join(ICI, dossier, "%s-%s.txt" % (prefixe, suffixe)))) for dossier, prefixe, nom in ETAPES]
        print("### %s" % scenario)
        print()
        for nom, m in mesures:
            if m is not None and m["coefficient"]:
                print("%s : tir.coefficient_dispersion_match = %s." % (nom, fr(m["coefficient"])))
                print()
        tableau(ENTETE_1, [TABLE_05] + [ligne_1(nom, m) for nom, m in mesures])
        lignes = []
        for bande in BANDES:
            for nom, m in mesures:
                if m is None:
                    lignes.append((bande, nom) + ("pas mesurée",) * (len(ENTETE_2) - 2))
                    continue
                t, c, buts, juges, arretes = m["bandes"][bande]
                lignes.append((bande, nom, str(t), fr("%.1f %%" % (100.0 * t / m["tirs"])), wilson(c, t), wilson(buts, t), wilson(arretes, juges)))
        tableau(ENTETE_2, lignes)
    # Le contrôle : les mêmes mesures sur dix graines que la recherche n'a jamais vues (13 à 22).
    controle = lire(os.path.join(ICI, "mesures_lot_14b", "L14b-base-graines-13-a-22.txt"))
    print("### base, graines 13 à 22 (contrôle : des graines que la recherche de l'étalonnage n'a pas vues)")
    print()
    tableau(ENTETE_1, [TABLE_05, ligne_1("Lot 14 + étalonnage (lot 14b), graines 13 à 22", controle)])


if __name__ == "__main__":
    main()
