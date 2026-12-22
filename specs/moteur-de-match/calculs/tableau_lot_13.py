#!/usr/bin/env python3
"""Lot 13 (R193 à R197) : le tableau d'ablation, refait à partir des rapports bruts gardés dans mesures_lot_13/.

Ce que ça fait : lit chaque rapport du programme mesure_valeur_de_la_possession (un fichier par étape et par scénario :
M0-base.txt, M1-base.txt, M2-base.txt, M0-plus-196-base.txt, M2-sans-193-base.txt, ..., M0-diff.txt, ...) et écrit, pour
chaque scénario, deux tableaux en Markdown : les mesures de la table 05
(recherche/statistiques/05-table-de-reference-du-moteur.md), puis le gardien au pas de la frappe (bloc « Lot 13 »).
Les chiffres sont recopiés des rapports, jamais recalculés : moyennes par équipe et par match (± la demi-largeur de
l'intervalle à 95 % de la moyenne), parts avec leur intervalle à 95 % de Wilson.

Des signaux, jamais des cibles : ce tableau sert à nommer une cause pour chaque écart, pas à régler une valeur.

Commande à copier, depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/tableau_lot_13.py
Ce qu'on doit voir : « ### base » puis deux tableaux, « ### differencie » puis deux tableaux ; une étape pas encore
mesurée est dite « pas mesurée ».
"""
import os
import re

ICI = os.path.dirname(os.path.abspath(__file__))
DOSSIER = os.path.join(ICI, "mesures_lot_13")

ETAPES = [
    ("M0", "M0 : le lot 12 seul (tout ce qui précède le lot 13)"),
    ("M1", "M1 : M0 + R197 seule"),
    ("M0-plus-196", "M0 + R196 seule"),
    ("M2", "M2 : M0 + R193 à R197 (le lot entier)"),
    ("M2-sans-193", "M2 sans R193"),
    ("M2-sans-194", "M2 sans R194"),
    ("M2-sans-195", "M2 sans R195"),
    ("M2-sans-196", "M2 sans R196"),
    ("M2-sans-197", "M2 sans R197"),
]

ENTETE_1 = ("Étape", "Matchs", "Tirs par équipe", "Buts par équipe", "Cadrés", "Hors surface", "Distance des tirs",
            "Buts par tir, dans la surface", "Buts par tir, hors surface", "Buts par tir cadré, 12 à 18 m",
            "Buts par tir cadré, 18 à 25 m", "Durée")
TABLE_05 = ("**Table 05 (réel)**", "—", "11,5 à 14", "1,2 à 1,5", "35 à 41 %", "31,7 à 38 %", "13,6 à 16,1 m",
            "14,7 %", "4,2 %", "—", "—", "—")

ENTETE_2 = ("Étape", "Avancée du gardien à la frappe", "Écart à la ligne tireur–centre du but", "Écart à sa place",
            "Vitesse à la frappe", "À la vitesse d'arrêt net ou moins", "Buts encaissés gardien sur la ligne (0,5 m ou moins)",
            "Tirs cadrés, gardien prêt et sur la ligne : buts", "Arrivées d'une passe : gardien à l'arrêt",
            "Tirs à contre-pied (buts)")

PART = r"([\d,]+ % \[[^\]]*\] \(\d+ sur \d+\))"


def fr(texte):
    return texte.replace(".", ",")


def lire(chemin):
    texte = open(chemin, encoding="utf-8").read()
    deux = re.search(r"Les deux équipes : tirs ([\d.]+ ± [\d.]+) ; buts ([\d.]+ ± [\d.]+) ; cadrés ([\d.]+ % \[[^\]]*\]) ; "
                     r"contrés [\d.]+ % \[[^\]]*\] ; hors surface ([\d.]+ % \[[^\]]*\]) ; distance moyenne des tirs ([\d.]+) m ; "
                     r"buts par tir dans la surface ([\d.]+ % \[[^\]]*\]) ; hors surface ([\d.]+ % \[[^\]]*\])", texte)
    lot = texte.find("\nLot 13 (R193")
    if deux is None or lot < 0:
        return None
    bloc = texte[lot:]
    matchs = re.search(r"^ABLATION12;[a-z]+;[^;]*;(\d+);", texte, re.M)
    duree = re.search(r"Durée de ce lot : (\d+) s", texte)
    de_12 = re.search(r"12 à 18 m : [\d,]+ cadrés par match, buts : " + PART, bloc)
    de_18 = re.search(r"18 à 25 m : [\d,]+ cadrés par match, buts : " + PART, bloc)
    tout = re.search(r"toutes distances : [\d,]+ frappes par match ; avancée devant sa ligne : ([\d,]+ m) ; écart à la ligne : "
                     r"([\d,]+ m) ; écart à sa place : ([\d,]+ m) ; vitesse : ([\d,]+ m/s) ; à la vitesse d'arrêt net ou moins : "
                     + PART, bloc)
    sur_la_ligne = re.search(r"Part des buts encaissés avec le gardien sur la ligne \(0,5 m ou moins\) : " + PART, bloc)
    pret = re.search(r"prêt, sur la ligne : [\d,]+ par match ; buts : " + PART, bloc)
    arrivees = re.search(r"gardien à l'arrêt quand le ballon arrive : " + PART, bloc)
    contre_pied = re.search(r"pris à contre-pied \([^)]*\) : ([\d,]+ par match) ; buts : (" + PART[1:-1] + r"|sans objet[^.]*)", bloc)
    def g(m, n=1):
        return m.group(n) if m else "—"
    un = (g(matchs), fr(deux.group(1)), fr(deux.group(2)), fr(deux.group(3)), fr(deux.group(4)), fr(deux.group(5)) + " m",
          fr(deux.group(6)), fr(deux.group(7)), g(de_12), g(de_18), (duree.group(1) + " s") if duree else "—")
    deux_ = (g(tout, 1), g(tout, 2), g(tout, 3), g(tout, 4), g(tout, 5), g(sur_la_ligne), g(pret), g(arrivees),
             (g(contre_pied, 1) + " ; " + g(contre_pied, 2)) if contre_pied else "—")
    return un, deux_


def tableau(scenario, suffixe):
    print("### %s" % scenario)
    print()
    lus = []
    for nom, titre in ETAPES:
        chemin = os.path.join(DOSSIER, "%s-%s.txt" % (nom, suffixe))
        lus.append((titre, lire(chemin) if os.path.exists(chemin) else None))
    for rang, entete in ((0, ENTETE_1), (1, ENTETE_2)):
        print("| " + " | ".join(entete) + " |")
        print("|" + "---|" * len(entete))
        if rang == 0:
            print("| " + " | ".join(TABLE_05) + " |")
        for titre, valeurs in lus:
            if valeurs is None:
                print("| %s | pas mesurée |%s" % (titre, " |" * (len(entete) - 2)))
            else:
                print("| " + " | ".join((titre,) + valeurs[rang]) + " |")
        print()


if __name__ == "__main__":
    tableau("base", "base")
    tableau("differencie", "diff")
