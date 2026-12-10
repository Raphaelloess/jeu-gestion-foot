#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Marge de la limite de hors-jeu (R26, R62) : de combien un attaquant dépasse-t-il une ligne adverse qui monte ?
Spécification : specs/moteur-de-match/01-etapes-1-2.md, R26, R62, point 25 de « À VALIDER PAR RAPHAËL ».

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/hors_jeu.py

Python 3, sans bibliothèque à installer. Il se sert de la course du joueur de « course.py » (même dossier),
qui suit R8 ligne à ligne.

ÉTAT AU 2026-12-10 : ÉCRIT, PAS LANCÉ. Le concepteur technique n'avait aucun outil pour exécuter un
programme. Les nombres cités au point 25 de la spécification sont des calculs à la main : c'est ce
programme qui fait foi une fois lancé.

Ce qu'il fait. Il rejoue S08 pour un seul attaquant : la ligne adverse part de u = 80 et monte vers
u = 60 ; l'attaquant, à l'arrêt sur sa position de photo (u = 74,1875), recule avec elle (R26), à l'allure
de placement 0,7 (R28, rigueur au cran 3), attributs à 50. À chaque pas il compare le u de l'attaquant au u
de la ligne dans la même trame : « dépasse » veut dire « serait signalé hors-jeu si une passe partait à ce
pas » (R62 : comparaison stricte).

Deux écritures de R26 :
- « actuelle » : la cible ne recule que si la position visée dépasse L ; elle devient alors L − marge ;
- « proposée » : la cible est le plus petit de la position visée et de L − marge (l'attaquant commence à
  reculer avant que la ligne ne l'atteigne).

Deux lectures de la ligne :
- retard 0 : l'attaquant lit la ligne du pas même (S08 : la situation déplace la ligne avant la décision) ;
- retard 1 : il lit l'état du pas précédent (un match : R1, la décision se fait sur l'état du pas).

Ce qu'on doit voir : d'abord le contrôle « S08, écriture actuelle, marge 0,5, ligne à 2 m/s : 0,30 m,
sept pas » (mesure du moteur, tâche 1.3), puis un tableau, puis « RÉSULTAT : aucun écart ». Si le contrôle
est en ÉCART, ce programme ne reproduit pas le moteur : le tableau ne vaut rien, et il faut le dire au
concepteur technique.
"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import course  # noqa: E402

PHOTO = 74.1875          # u visé par A10 et A11 dans S08 : 65 + 0,7 × 13,125
MEDIANE = 52.5
ALLURE = 0.7             # placement.allure_base, rigueur au cran 3 (R28)
DEPART, ARRIVEE = 80.0, 60.0
DUREE = 150


def suivre(vitesse_de_la_ligne, marge, ecriture, retard):
    """Rend (plus grand dépassement en mètres, nombre de pas où l'attaquant dépasse la ligne)."""
    ligne = [max(ARRIVEE, DEPART - vitesse_de_la_ligne * course.DT * k) for k in range(DUREE + 1)]
    j = course.Joueur(PHOTO - MEDIANE, 0.0)
    pire, pas_depasses = 0.0, 0
    for pas in range(1, DUREE + 1):
        limite = max(MEDIANE, ligne[pas - retard])      # R26 : le ballon est à u = 52,5 dans S08
        if ecriture == "actuelle":
            cible = PHOTO if PHOTO <= limite else limite - marge
        else:
            cible = min(PHOTO, limite - marge)
        course.pas_nouveau(j, (cible - MEDIANE, 0.0), ALLURE, 105.0, 68.0)
        depassement = (j.x + MEDIANE) - ligne[pas]
        if depassement > 1e-9:
            pas_depasses += 1
            if depassement > pire:
                pire = depassement
    return pire, pas_depasses


def main():
    print("Contrôle : S08 telle que le moteur l'a jouée (tâche 1.3)")
    pire, pas_depasses = suivre(2.0, 0.5, "actuelle", 0)
    course.controle("écriture actuelle, marge 0,5, ligne à 2 m/s : plus grand dépassement (m)", pire, 0.30, 0.01, 2)
    course.controle("écriture actuelle, marge 0,5, ligne à 2 m/s : pas où l'attaquant dépasse", pas_depasses, 7)

    print()
    print("Plus grand dépassement de la ligne (m) et nombre de pas ; « 0,00 / 0 » : jamais hors-jeu")
    print("  ligne (m/s) | marge (m) | actuelle, retard 0 | actuelle, retard 1 | proposée, retard 0 | proposée, retard 1")
    for vitesse in (2.0, 3.0, 4.0):
        for marge in (0.5, 1.0, 1.5, 2.0):
            cases = []
            for ecriture in ("actuelle", "proposée"):
                for retard in (0, 1):
                    pire, pas_depasses = suivre(vitesse, marge, ecriture, retard)
                    cases.append("%s / %d" % (course.fr(pire, 2), pas_depasses))
            print("  %11s | %9s | %18s | %18s | %18s | %18s" % (
                course.fr(vitesse, 1), course.fr(marge, 1), cases[0], cases[1], cases[2], cases[3]))

    print()
    if course.ECARTS == 0:
        print("RÉSULTAT : aucun écart")
        return 0
    print("RÉSULTAT : %d écart(s) : ce programme ne reproduit pas la mesure du moteur" % course.ECARTS)
    return 1


if __name__ == "__main__":
    sys.exit(main())
