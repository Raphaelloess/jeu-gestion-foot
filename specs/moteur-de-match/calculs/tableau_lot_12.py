#!/usr/bin/env python3
"""Lot 12 (R186 à R192) : le tableau d'ablation, refait à partir des rapports bruts gardés dans mesures_lot_12/.

Ce que ça fait : lit chaque rapport du programme mesure_valeur_de_la_possession (un fichier par étape et par scénario :
L0-base.txt, L1-base.txt, ..., L3-sans-186-base.txt, L0-diff.txt, ...) et écrit, pour chaque scénario, un tableau en
Markdown : une ligne par étape, à côté des repères de la table 05 (recherche/statistiques/05-table-de-reference-du-moteur.md).
Les chiffres sont recopiés des rapports, jamais recalculés : moyennes par équipe et par match (± la demi-largeur de
l'intervalle à 95 % de la moyenne), parts avec leur intervalle à 95 % de Wilson.

Des signaux, jamais des cibles : ce tableau sert à nommer une cause pour chaque écart, pas à régler une valeur.

Commande à copier, depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/tableau_lot_12.py
Ce qu'on doit voir : « ### base » puis un tableau, « ### differencie » puis un tableau ; une étape pas encore mesurée
est dite « pas mesurée ».
"""
import os
import re

ICI = os.path.dirname(os.path.abspath(__file__))
DOSSIER = os.path.join(ICI, "mesures_lot_12")

ETAPES = [
    ("L0", "L0 : tout ce qui précède le lot"),
    ("L1", "L1 : L0 + R186"),
    ("L2", "L2 : L1 + R187"),
    ("L3", "L3 : L2 + R188 à R190"),
    ("L3-sans-186", "L3 sans R186"),
    ("L3-sans-187", "L3 sans R187"),
    ("L3-sans-188", "L3 sans R188"),
    ("L3-sans-189", "L3 sans R189"),
    ("L3-sans-190", "L3 sans R190"),
]

TABLE_05 = ("**Table 05 (réel)**", "—", "11,5 à 14", "1,2 à 1,5", "35 à 41 %", "31,7 à 38 %", "13,6 à 16,1 m",
            "14,7 %", "4,2 %", "sans source", "sans source", "—", "—", "—")

ENTETE = ("Étape", "Matchs", "Tirs par équipe", "Buts par équipe", "Cadrés", "Hors surface", "Distance des tirs",
          "Buts par tir, dans la surface", "Buts par tir, hors surface", "Tirs des milieux (6 à 9)",
          "Réceptions des milieux à moins de 25 m", "Coéquipiers dans la surface au tir", "Arrêts de 18 à 25 m", "Durée")


def fr(texte):
    return texte.replace(".", ",")


def lire(chemin):
    texte = open(chemin, encoding="utf-8").read()
    deux = re.search(r"Les deux équipes : tirs ([\d.]+ ± [\d.]+) ; buts ([\d.]+ ± [\d.]+) ; cadrés ([\d.]+ % \[[^\]]*\]) ; "
                     r"contrés [\d.]+ % \[[^\]]*\] ; hors surface ([\d.]+ % \[[^\]]*\]) ; distance moyenne des tirs ([\d.]+) m ; "
                     r"buts par tir dans la surface ([\d.]+ % \[[^\]]*\]) ; hors surface ([\d.]+ % \[[^\]]*\])", texte)
    if deux is None:
        return None
    suite = texte[deux.end():]
    milieux = re.search(r"milieux \(6 à 9\) (-?[\d.]+ % \[[^\]]*\])", suite)
    receptions = re.search(r"par équipe et par match : milieux \(6 à 9\) ([\d.]+ ± [\d.]+)", suite)
    matchs = re.search(r"^ABLATION12;[a-z]+;[^;]*;(\d+);", texte, re.M)
    surface = re.search(r"dans la surface au moment du tir : ([\d,]+) en moyenne", texte)
    arrets = re.search(r"18 à 25 m : [^;]* ; arrêtés : ([\d,]+ % \[[^\]]*\] \(\d+ sur \d+\))", texte)
    duree = re.search(r"Durée de ce lot : (\d+) s", texte)
    return (matchs.group(1), fr(deux.group(1)), fr(deux.group(2)), fr(deux.group(3)), fr(deux.group(4)), fr(deux.group(5)) + " m",
            fr(deux.group(6)), fr(deux.group(7)), fr(milieux.group(1)).replace("-0,0", "0,0"), fr(receptions.group(1)),
            surface.group(1) if surface else "—", arrets.group(1) if arrets else "—", (duree.group(1) + " s") if duree else "—")


def tableau(scenario, suffixe):
    print("### %s" % scenario)
    print()
    print("| " + " | ".join(ENTETE) + " |")
    print("|" + "---|" * len(ENTETE))
    print("| " + " | ".join(TABLE_05) + " |")
    for nom, titre in ETAPES:
        chemin = os.path.join(DOSSIER, "%s-%s.txt" % (nom, suffixe))
        valeurs = lire(chemin) if os.path.exists(chemin) else None
        if valeurs is None:
            print("| %s | pas mesurée |%s" % (titre, " |" * (len(ENTETE) - 2)))
        else:
            print("| " + " | ".join((titre,) + valeurs) + " |")
    print()


if __name__ == "__main__":
    tableau("base", "base")
    tableau("differencie", "diff")
