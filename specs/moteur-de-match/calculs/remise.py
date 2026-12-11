#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
L'allure du joueur qui va remettre le ballon en jeu (R66, « remise.allure ») : à quel pas la remise est
jouée, avec l'allure d'avant (0,3) et l'allure validée par Raphaël le 2026-12-10 (0,6). Point 26 de
« À VALIDER PAR RAPHAËL » de specs/moteur-de-match/01-etapes-1-2.md. Écrit à la tâche 1.4c1.

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/remise.py

Python 3, sans bibliothèque à installer. Il réutilise la course pas par pas de course.py (R8).

Ce que fait ce programme :
- il rejoue la marche du tireur de S24 (B6, parti au pas 7 du point où le journal le montre, vers le lieu de
  la touche) et celle du tireur de S27 (B10, vers le centre), pas par pas ;
- la remise est jouée au premier pas où le tireur est à « controle.rayon » (1 m) ou moins du ballon, et jamais
  avant « remise.delai » (50 pas) après le ballon mort (R67) ;
- il compare aux pas lus dans les journaux du moteur : S24, pas 71 puis 57 ; S27, pas 88 puis 54 ;
- il affiche le temps mis pour 15 m et 30 m, que la spécification estimait à la main.

Ce qu'on doit voir à la fin : « RÉSULTAT : aucun écart ».
"""

import math
import sys

import course

DELAI = 50          # remise.delai, en pas
RAYON = 1.0         # controle.rayon, en mètres
ECARTS = 0


def pas_d_arrivee(depart, vitesse, cible, allure):
    """Le nombre de pas pour arriver à RAYON ou moins de la cible, parti de « depart » avec la vitesse donnée."""
    j = course.Joueur(depart[0], depart[1], vitesse[0], vitesse[1])
    for pas in range(1, 2000):
        course.pas_nouveau(j, cible, allure, 105.0, 68.0)
        if math.hypot(cible[0] - j.x, cible[1] - j.y) <= RAYON:
            return pas
    return None


def remise(nom, pas_du_ballon_mort, depart, vitesse, cible, allure, lu):
    global ECARTS
    arrivee = pas_du_ballon_mort + pas_d_arrivee(depart, vitesse, cible, allure)
    jouee = max(arrivee, pas_du_ballon_mort + DELAI)
    verdict = "CONFORME" if jouee == lu else "ÉCART   "
    if jouee != lu:
        ECARTS += 1
    print("  %s  %s, allure %s : le tireur arrive au pas %d ; remise jouée au pas %d (%s s après le ballon mort) ; journal du moteur : pas %d"
          % (verdict, nom, course.fr(allure, 1), arrivee, jouee, course.fr((jouee - pas_du_ballon_mort) / 10.0, 1), lu))


def main():
    print("La remise en jeu : pas où elle est jouée, selon l'allure du tireur (attributs à 50 : 7 m/s au plus)")
    # S24 : ballon mort au pas 7 en (50 ; 34), soit (−2,5 ; −34) dans le journal. B6 est alors en (2,34 ; −20,46)
    # et court vers le ballon libre : sa vitesse est lue entre les trames 6 et 7 du journal.
    for allure, lu in ((0.3, 71), (0.6, 57)):
        remise("S24, touche, B6 à 14,4 m", 7, (2.34, -20.46), (-0.6, -1.8), (-2.5, -34.0), allure, lu)
    # S27 : but au pas 4 ; B10, en (70 ; 5), soit (17,5 ; −5) dans le journal, à l'arrêt, va au centre.
    for allure, lu in ((0.3, 88), (0.6, 54)):
        remise("S27, coup d'envoi, B10 à 18,2 m", 4, (17.5, -5.0), (0.0, 0.0), (0.0, 0.0), allure, lu)
    print()
    print("Temps mis par un tireur à l'arrêt pour arriver à 1 m du ballon (secondes)")
    print("  distance (m) | allure 0,3 | allure 0,6 | allure 0,7")
    for distance in (15.0, 30.0, 45.0):
        temps = [pas_d_arrivee((distance, 0.0), (0.0, 0.0), (0.0, 0.0), a) / 10.0 for a in (0.3, 0.6, 0.7)]
        print("  %12s | %10s | %10s | %10s" % (course.fr(distance, 0), course.fr(temps[0], 1), course.fr(temps[1], 1), course.fr(temps[2], 1)))
    print()
    if ECARTS:
        print("RÉSULTAT : %d écart(s). Le journal du moteur fait foi : c'est ce programme, ou la règle, qui est à relire." % ECARTS)
        sys.exit(1)
    print("RÉSULTAT : aucun écart")


if __name__ == "__main__":
    main()
