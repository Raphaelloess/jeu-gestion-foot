#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Course vers le point de chute d'un ballon en l'air (R57, précision du 2026-12-11 ; tâche 2.1c) : calcul pas par
pas (0,1 s) de ce que change la règle corrigée, pour specs/moteur-de-match/01-etapes-1-2.md.

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/chute_lobee.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise course.py (R8) et defense.py (R85, le vol d'une
passe lobée), qui lit les valeurs de réglage dans jeu/donnees/reglages/agents.json.

Les deux règles comparées :
- ANCIENNE : un joueur qui court au point de chute d'un ballon lobé court « sans freinage » (R57 d'origine).
  Le point de chute ne bouge pas : le joueur arrive lancé, le dépasse, fait demi-tour, et recommence.
- CORRIGÉE : tant que le ballon est en l'air, cette course se fait avec le freinage de R8. Le joueur se pose sur
  le point de chute et y attend le ballon. Rien d'autre ne change dans R57.

Ce qu'on doit voir : deux tableaux (la distance du joueur au point de chute, pas par pas, avec chaque règle), le bloc
« VALEURS À REPORTER », puis, en dernière ligne, « RÉSULTAT : aucun écart ».
Deux sortes de lignes, comme dans defense.py :
- CONFORME / ÉCART : une valeur écrite dans la spécification, comparée à ce que le programme calcule ;
- À REPORTER : une valeur que personne ne pouvait calculer à la main ; elle n'est comparée à rien.

ÉTAT AU 2026-12-11, À LIRE : écrit par design-technique, qui n'a aucun outil pour exécuter un programme.
IL N'A JAMAIS ÉTÉ LANCÉ. En cas d'ÉCART, le programme fait foi, sauf erreur de programme : rendre la ligne ÉCART
à design-technique.

Limites, dites telles quelles : le gardien provisoire ne bouge pas (le ballon reste dans l'axe, R68 ne le déplace
pas) ; aucun tirage n'est fait ; la passe est sans erreur ; le vol est celui de defense.py (R13).
"""

import math
import os
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, ICI)
import course  # noqa: E402
import defense  # noqa: E402

R = defense.R
DT = course.DT
fr = course.fr
controle = course.controle
controle_vrai = course.controle_vrai
jr = defense.jr
dist = defense.dist
ou = defense.ou
joueur = defense.joueur

A_REPORTER = []


def noter(texte):
    A_REPORTER.append(texte)
    print("  À REPORTER  " + texte)


def reaction_en_pas(j):
    """R57 : nombre de pas pendant lesquels le joueur garde la cible de sa Décision (comme dans defense.vol_lobe)."""
    return int(math.ceil(R["anticipation.reaction_max"] * (1.0 - defense.n(j.anticipation)) / DT - 1e-9))


def course_au_point(u, v, chute, sans_freinage, duree):
    """
    Un joueur (attributs à 50) part de (u ; v), à l'arrêt, vers le point de chute, sa réaction écoulée.
    Rend (trames, réaction). Une trame : (pas, distance au point de chute, vitesse, de quel côté du point : avant
    ou après, le long de la droite départ-chute).
    """
    j = joueur("A", 10, u, v)
    depart = ou(j)
    longueur = dist(depart, chute)
    ax, ay = (chute[0] - depart[0]) / longueur, (chute[1] - depart[1]) / longueur
    reaction = reaction_en_pas(j)
    trames = [(0, longueur, 0.0, -longueur)]
    for k in range(1, duree + 1):
        if k > reaction:
            course.pas_nouveau(j, chute, 1.0, 105.0, 68.0, sans_freinage=sans_freinage)
        avance = (j.x - depart[0]) * ax + (j.y - depart[1]) * ay
        trames.append((k, dist(ou(j), chute), defense.rapidite(j), avance - longueur))
    return trames, reaction


def lire(trames):
    """
    Ce qu'on lit d'une course : dépassement le plus grand ; pas de pose (le premier pas à partir duquel le joueur est
    sur le point dans toutes les trames, ou None : avec l'ancienne règle il peut passer exactement sur le point, lancé,
    et en repartir) ; s'il reste posé ; nombre de traversées du point.
    """
    depassement = max(0.0, max(t[3] for t in trames))
    pose = None
    for t in reversed(trames):
        if t[1] != 0.0:
            break
        pose = t[0]
    reste = pose is not None
    passages = 0
    for avant, apres in zip(trames, trames[1:]):
        # À un milliardième de mètre près, le joueur est « sur » le point : ce n'est pas une traversée.
        if (avant[3] < -1e-9 and apres[3] > 1e-9) or (avant[3] > 1e-9 and apres[3] < -1e-9):
            passages += 1
    return depassement, pose, reste, passages


def tableau(titre, trames, pas_a_montrer):
    print()
    print(titre)
    print("   pas | distance au point de chute (m) | vitesse (m/s) | où il est")
    for t in trames:
        if t[0] in pas_a_montrer:
            cote = "posé dessus" if t[1] == 0.0 else ("avant le point" if t[3] < 0.0 else "après le point (il l'a dépassé)")
            print("  %4d | %30s | %13s | %s" % (t[0], fr(t[1]), fr(t[2]), cote))


def main():
    print("COURSE AU POINT DE CHUTE D'UN BALLON EN L'AIR (R57), pas par pas de 0,1 s.")
    print("Réglages lus dans jeu/donnees/reglages/agents.json (%d valeurs)." % len(R))
    for nom in course.REGLAGES:
        course.REGLAGES[nom] = R[nom]

    chute = jr(102.5, 0.0)
    vol = int(round((102.5 - 57.5) / R["passe.lobee_vitesse"] / DT))

    # ------------------------------------------------------------------ 1. un joueur seul
    print()
    print("1. Un joueur seul : A10 (attributs à 50) part de (100 ; 1), à l'arrêt, vers le point de chute (102,5 ; 0).")
    print("   Le ballon, frappé au pas 1 depuis (57,5 ; 0), touche le sol au pas %d." % vol)
    ancien, reaction = course_au_point(100.0, 1.0, chute, True, 60)
    nouveau, _reaction = course_au_point(100.0, 1.0, chute, False, 60)
    controle("distance à parcourir (m) : racine(2,5² + 1²)", ancien[0][1], 2.693, 0.001)
    tableau("   ANCIENNE règle (sans freinage)", ancien, range(0, 41))
    tableau("   Règle CORRIGÉE (freinage de R8)", nouveau, range(0, 41))
    print()

    dep_a, pose_a, reste_a, passages_a = lire(ancien)
    dep_n, pose_n, reste_n, passages_n = lire(nouveau)

    controle_vrai("ancienne règle : le joueur dépasse le point de chute (dépassement calculé : %s m)" % fr(dep_a, 2), dep_a > 0.0)
    noter("ancienne règle (sans freinage), A10 seul, 2,69 m à faire : part au pas %d ; dépasse le point de chute de %s m au plus ; "
          "le traverse %d fois en 60 pas ; %s ; dans la trame du pas 28 (un pas avant le duel de S35), il est à %s m du point, à %s m/s"
          % (reaction + 1, fr(dep_a, 2), passages_a,
             "n'y est pas posé pour de bon en 60 pas" if not reste_a else "n'y est posé pour de bon qu'au pas %d" % pose_a,
             fr(ancien[28][1], 2), fr(ancien[28][2], 2)))

    controle_vrai("règle corrigée : le joueur ne dépasse jamais le point de chute (dépassement calculé : %s m)" % fr(dep_n, 6),
                  dep_n <= 1e-9)
    controle_vrai("règle corrigée : il ne traverse jamais le point", passages_n == 0)
    controle_vrai("règle corrigée : il se pose exactement sur le point de chute", pose_n is not None)
    controle_vrai("règle corrigée : il n'en repart pas (toutes les trames suivantes sont sur le point, à l'arrêt)", reste_n)
    controle_vrai("règle corrigée : il est posé avant que le ballon n'arrive (pas %s, le duel est au pas 29)" % pose_n,
                  pose_n is not None and pose_n < 29)
    if pose_n is not None:
        x = max(0.0, ancien[0][1] - R["controle.rayon"])
        a = R["deplacement.acceleration_plancher"] + 0.5 * R["deplacement.acceleration_etendue"]
        m = R["deplacement.vitesse_plancher"] + 0.5 * R["deplacement.vitesse_etendue"]
        estime = math.sqrt(2.0 * x / a) if x <= m * m / (2.0 * a) else m / a + (x - m * m / (2.0 * a)) / m
        noter("règle corrigée, A10 seul : part au pas %d, posé sur le point de chute au pas %d, soit %s s de course "
              "(la formule de R57, qui reste l'estimation du joueur, donne %s s pour arriver à controle.rayon du point)"
              % (reaction + 1, pose_n, fr((pose_n - reaction) * DT, 1), fr(estime, 2)))

    # ------------------------------------------------------------------ 2. S35, variante « gardien, A10 et B4 »
    print()
    print("2. S35, variante « gardien, A10 et B4 » : passe lobée de (57,5 ; 0) vers (102,5 ; 0) ; A10 en (100 ; 1), "
          "B4 en (100 ; −1) ; gardien provisoire en (103 ; 0)")

    def variante(sans_freinage):
        champ = [joueur("A", 10, 100.0, 1.0, taille=190), joueur("B", 4, 100.0, -1.0, taille=170)]
        return defense.vol_lobe(57.5, 102.5, champ, jr(103.0, 0.0), sans_freinage=sans_freinage), champ

    c, champ = variante(True)
    print("   ANCIENNE règle : " + defense.dire_le_contact(c))
    controle_vrai("ancienne règle : il y a duel", c["quoi"] == "duel")
    if c["quoi"] == "duel":
        # Ces trois nombres sont ceux que defense.py a affichés le 2026-12-11 (defense-sortie.txt) : les retrouver
        # prouve que ce programme calcule comme lui.
        controle("ancienne règle : pas du duel", c["pas"], 29)
        controle("ancienne règle : u du ballon au duel (m)", c["u"], 100.63, 0.006, 2)
        controle("ancienne règle : hauteur du ballon au duel (m)", c["h"], 1.76, 0.006, 2)
        controle("ancienne règle : distance du gardien au ballon (m)", c["gardien_a"], 2.37, 0.006, 2)
        noter("S35, gardien, A10 et B4, ancienne règle : au duel, A10 est à %s m du point de chute et B4 à %s m (ils ne l'attendent pas : ils oscillent)"
              % (fr(dist(ou(champ[0]), chute), 2), fr(dist(ou(champ[1]), chute), 2)))

    c, champ = variante(False)
    print("   Règle CORRIGÉE : " + defense.dire_le_contact(c))
    controle_vrai("règle corrigée : il y a duel, avant la prise du gardien", c["quoi"] == "duel")
    if c["quoi"] == "duel":
        controle_vrai("règle corrigée : A10 et B4 sont posés sur le point de chute au moment du duel",
                      all(defense.meme_point(ou(j), chute) and defense.rapidite(j) == 0.0 for j in champ))
        controle_vrai("règle corrigée : duel au pas 29 (ou 30 selon l'arrondi : égalité exacte, précision sous R85) : pas %d" % c["pas"],
                      c["pas"] in (29, 30))
        controle("règle corrigée : u du ballon au duel (m) : 102,5 − 1,5", c["u"], 101.0, 0.01, 2)
        controle("règle corrigée : hauteur du ballon au duel (m)", c["h"], 1.42, 0.01, 2)
        controle("règle corrigée : distance du gardien au ballon (m)", c["gardien_a"], 2.0, 0.01, 2)
        controle_vrai("règle corrigée : le gardien n'est pas à portée (portée %s m)" % fr(R["gardien_provisoire.portee"], 2),
                      c["gardien_a"] > R["gardien_provisoire.portee"])
        noter("S35, gardien, A10 et B4, règle corrigée : %s ; le gardien est alors à %s m du ballon"
              % (defense.dire_le_contact(c), fr(c["gardien_a"], 2)))

    # ------------------------------------------------------------------ 3. le reste de S35 ne change pas
    print()
    print("3. Le reste de S35 avec la règle corrigée (rien ne doit changer : A10 attend déjà au point de chute, B4 n'a que 0,5 m à faire)")

    def principale(u_depart, u_chute, avec_b=True):
        champ = [joueur("A", 10, u_chute, 0.0, taille=190)]
        if avec_b:
            champ.append(joueur("B", 4, u_chute + 0.5, 0.0, taille=170))
        return defense.vol_lobe(u_depart, u_chute, champ, None, sans_freinage=False)

    c = principale(40.0, 85.0)
    print("   45 m : " + defense.dire_le_contact(c))
    controle_vrai("45 m : duel aérien", c["quoi"] == "duel")
    if c["quoi"] == "duel":
        controle("45 m : u du ballon au duel (m)", c["u"], 83.5, 0.01, 2)
        controle("45 m : hauteur du ballon au duel (m)", c["h"], 1.42, 0.01, 2)
    c = principale(40.0, 84.0)
    print("   44 m : " + defense.dire_le_contact(c))
    controle_vrai("44 m : duel aérien", c["quoi"] == "duel")
    if c["quoi"] == "duel":
        controle("44 m : u du ballon au duel (m)", c["u"], 82.5, 0.01, 2)
        controle("44 m : hauteur du ballon au duel (m)", c["h"], 1.39, 0.01, 2)
    c = principale(40.0, 85.0, avec_b=False)
    print("   45 m, sans B4 : " + defense.dire_le_contact(c))
    controle_vrai("sans B4 : contrôle du pied par A10", c["quoi"] == "controle")
    if c["quoi"] == "controle":
        controle("sans B4 : hauteur du ballon au contrôle (m)", c["h"], 0.96, 0.01, 2)
    c = principale(40.0, 70.0)
    print("   30 m : " + defense.dire_le_contact(c))
    controle_vrai("30 m : pas de duel aérien", c["quoi"] != "duel")

    # ------------------------------------------------------------------ fin
    print()
    print("VALEURS À REPORTER dans specs/moteur-de-match/01-etapes-1-2.md (sous R57, précision du 2026-12-11, et S35) :")
    for ligne in A_REPORTER:
        print("  - " + ligne)
    print()
    if course.ECARTS == 0:
        print("RÉSULTAT : aucun écart")
        return 0
    print("RÉSULTAT : %d ÉCART(S). Rendre les lignes ÉCART ci-dessus à design-technique avant de reporter quoi que ce soit." % course.ECARTS)
    return 1


if __name__ == "__main__":
    sys.exit(main())
