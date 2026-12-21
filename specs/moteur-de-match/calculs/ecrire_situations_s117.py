#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Écrit la situation S117 et ses variantes (reprise du 2026-12-21 du lot « valeur de la possession » : le duel prévu
« comme le moteur », DP1 à DP5) dans jeu/donnees/situations/.

La scène est le cas chiffré de la section « Reprise du 21/12 », R.1, de
specs/moteur-de-match/09-lot-valeur-de-la-possession.md : A7, porteur, en (75 ; 0), à l'arrêt ; B6, désigné, en (76,4 ; 0),
qui court vers lui à 3 m/s ; B4 en (80 ; 3), figé, qui le couvre. Repère : A attaque vers u = 105, positions en (u ; v) de
A ; dans le journal, x = u − 52,5 et y = −v.

POURQUOI B6 PART DE (76,7 ; 0) À 3,6 m/s : dans le moteur, le porteur décide au pas 2 sur la photo du pas 1, et un
défenseur ne peut être « désigné » que s'il décide lui-même (statut « libre ») : il a déjà joué un pas quand A7 décide.
À ce pas, B6 cadre A7 de tout près : R8 le fait freiner de 0,6 m/s (accélération 4 m/s² × « deplacement.part_freinage »
1,5 × 0,1 s) et avancer de 0,3 m. Sur la photo du pas 1 il est donc en (76,4 ; 0) à 3 m/s, comme la spécification l'écrit.

Ce que ce programme NE FAIT PAS : il ne calcule aucun nombre. Ceux des descriptions sont ceux de la spécification (faits à
la main, R.1) et ceux que le MOTEUR RÉEL donne (2026-12-21, tech-moteur-ia), relevés par
« ./simu situation NOM --graine 1 --notes-du-porteur --sans-ouvrir ».

À lancer depuis n'importe où :  python3 specs/moteur-de-match/calculs/ecrire_situations_s117.py
Ce qu'on doit voir : une ligne par fichier écrit, puis « 3 situations écrites ».
"""
import ecrire_situations_s110_s116 as lot

DP = "duel_prevu_comme_le_moteur"
REPRISE = " (specs/moteur-de-match/09-lot-valeur-de-la-possession.md, section « Reprise du 21/12 », R.1 et R.5)."

COMMUN = ("S117 « le défenseur arrive lancé sur un porteur arrêté » (reprise du 2026-12-21 du lot « valeur de la possession » : "
          "le duel prévu fait les mêmes pas que le moteur, DP1 à DP5 ; l'autre bouge). A7, porteur, en (75 ; 0), à l'arrêt, "
          "décide au pas 2. B6, désigné, part de (76,7 ; 0) à 3,6 m/s : quand A7 décide, il est en (76,4 ; 0), à 1,4 m, et "
          "court vers lui à 3 m/s. Gardien B figé en (103 ; 0). Attributs 50, consignes au cran 3. ")

CONSTATS = {
    "s117": ("B4, figé en (80 ; 3), couvre B6. Ce qu'on lit dans les notes du porteur, pour les trois conduites et pour la "
             "temporisation : duel prévu, presseur 6, tacle au pas 1, chance du défenseur 0,7250 (de face, porteur arrêté, "
             "défenseur lancé), perte 0,6525 ; p = 0,3475. Dans le journal : B6 tacle au pas 2 (le premier pas joué après la "
             "décision), quelle que soit l'option, comme prévu."),
    "s117-seul": ("B4 retiré, B3 posé en (95 ; 15), loin : B6 n'est ni couvert ni dernier, il retarde. Ce qu'on lit : aucun "
                  "tacle prévu, ni pour la temporisation ni pour les conduites, p = 1 ; la conduite vers le but est prévue arrêtée "
                  "par le corps de B6 (R155) au pas 4. Dans le journal : A7 choisit de dribbler B6 et perd le ballon dans ce "
                  "dribble (un duel né du dribble, pas d'un tacle)."),
    "s117-ancien-duel": ("Interrupteur « duel_prevu_comme_le_moteur » ÉTEINT (le duel prévu d'avant la reprise), B4 couvre "
                         "B6. Ce qu'on lit : conduites de côté, contact au pas 1 mais chance du défenseur 0,40, sous le seuil "
                         "(le porteur se croit lancé à pleine vitesse) : aucune perte prévue, p = 1 ; conduite vers le but, "
                         "chance 0,55, perte 0,495 ; temporisation, chance 0,65, perte 0,585. Dans le journal, B6 tacle pourtant "
                         "au pas 2, quelle que soit l'option : c'est l'erreur que la reprise corrige."),
}


def scene(nom, allumees, couvreur=("B4", 80, 3)):
    j = [lot.libre("A7", 75, 0), lot.libre("B6", 76.7, 0, (-3.6, 0)), lot.fige(*couvreur), lot.GARDIEN]
    return lot.situation(nom, COMMUN + CONSTATS[nom], 30, 7, j, allumees)


if __name__ == "__main__":
    lot.SPEC = REPRISE
    regles = lot.AVANT + [lot.R166, lot.R167]
    total = scene("s117", regles + [DP]) + scene("s117-seul", regles + [DP], couvreur=("B3", 95, 15)) + scene("s117-ancien-duel", regles)
    print("%d situations écrites" % total)
