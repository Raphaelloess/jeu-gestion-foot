#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Le contrôle raté devient un geste (tâche 2.2g, 2026-12-13) : calcul de ce que dit, dans
specs/moteur-de-match/01-etapes-1-2.md, la section « Le contrôle raté devient un geste » écrite sous R59.

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/controle_rate.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise ballon.py (R12, le ballon qui roule, pas par pas)
et course.py (outils d'affichage et de contrôle).

Ce que fait ce programme :
1. il recalcule la chance de rater un contrôle (q) dans les cas écrits dans la spécification, et les compare
   aux valeurs écrites à la main (CONFORME / ÉCART) ;
2. il vérifie le SENS de chaque cause sur une grille : plus rapide, plus haut, plus pressé, moins préparé,
   moins bon au contrôle, jamais moins de ratés ;
3. il fait rouler, pas par pas (0,1 s, R12), le ballon d'un contrôle raté, pour trois parts de vitesse gardée
   (0,2 ; 0,3 ; 0,5) : c'est le tableau que Raphaël lit pour répondre au point 46 (a) ;
4. il donne la vitesse du ballon au contact dans les situations du banc d'essai ;
5. il donne, pour le banc d'essai (la même passe jouée 1 000 fois), le nombre de ratés auquel s'attendre.
   Ce sont des repères de lecture, PAS des cibles : aucun test ne porte sur un total ;
6. il vérifie qu'un ballon raté ne repart jamais en arrière (déviation de 90 degrés au plus).

Ce qu'on doit voir à la fin : « RÉSULTAT : aucun écart », puis le bloc « VALEURS À REPORTER ».

ÉTAT AU 2026-12-13, À LIRE : écrit par design-technique, qui n'a aucun outil pour exécuter un programme.
IL N'A JAMAIS ÉTÉ LANCÉ. Les valeurs des parties 3, 4 et 5 ne sont écrites nulle part dans la spécification
tant qu'il n'a pas tourné. En cas de désaccord avec les valeurs à la main de la partie 1, comprendre avant de reporter.

Limite, dite telle quelle : la vitesse au contact (partie 4) est prise au point de la trajectoire situé à
« controle.rayon » du receveur posté sur la ligne ; le moteur, lui, cherche le contact sur le segment du pas
(R58). Le journal du moteur, une fois le code écrit, fait foi.
"""

import math
import sys

import ballon
import course

fr = course.fr

# ---------------------------------------------------------------------------------------- réglages (tâche 2.2g)

RATE_BASE = 0.005          # controle.rate_base        (Wyscout, passe simple : 0,27 à 0,83 %)
FACTEUR_AERIEN = 5.0       # controle.facteur_aerien   (Wyscout, passe haute contre passe simple : 5,3 à 7,7 fois)
HAUSSE_VITESSE = 0.25      # controle.hausse_vitesse   (SANS SOURCE)
HAUSSE_PRESSION = 2.0      # controle.hausse_pression  (SANS SOURCE)
RATE_SURPRIS = 0.5         # controle.rate_surpris     (SANS SOURCE)
PART_TECHNIQUE = 0.5       # controle.part_technique   (SANS SOURCE)
VITESSE_GARDEE = 0.3       # controle.vitesse_gardee   (SANS SOURCE)
DEVIATION = 30.0           # controle.deviation, degrés (SANS SOURCE)
VITESSE_FACILE = 14.0      # controle.vitesse_facile   (inchangée)
HAUTEUR_REBOND = 0.2       # controle.hauteur_rebond   (inchangée)
PROBABILITE_MIN = 0.05     # bornes.probabilite_min
PRESSION_RAYON = 4.0       # pression.rayon
DELAI_APRES_ECHEC = 5      # controle.delai_apres_echec
COUPURE_Z = 3.0            # coupure des tirages z (Notations)


# ---------------------------------------------------------------------------------------- la règle

def pas_de_reaction(anticipation):
    """R57, tâche 2.2e : N = plafond(R / 0,1 − 1e-9)."""
    return int(math.ceil(ballon.reaction(anticipation) / 0.1 - 1e-9))


def manque(pas_ecoules, anticipation, vise=False):
    """Part de la réaction qui n'est pas encore écoulée : 1 au pas P0, 0 à partir de P0 + N. 0 pour le visé."""
    if vise:
        return 0.0
    n = pas_de_reaction(anticipation)
    return max(0, n - pas_ecoules) / float(n)


def chance_de_rater(vitesse, hauteur=0.0, pression=0.0, m=0.0, controle=50):
    """R59 récrite. Rend (q, q du geste, surprise S)."""
    h = FACTEUR_AERIEN if hauteur > HAUTEUR_REBOND else 1.0
    v = 1.0 + HAUSSE_VITESSE * max(0.0, vitesse - VITESSE_FACILE)
    p = 1.0 + HAUSSE_PRESSION * pression
    t = 1.0 + PART_TECHNIQUE * (1.0 - 2.0 * controle / 100.0)
    plafond = 1.0 - PROBABILITE_MIN
    geste = min(plafond, RATE_BASE * h * v * p * t)
    surprise = RATE_SURPRIS * m * min(1.0, vitesse / VITESSE_FACILE)
    q = min(plafond, 1.0 - (1.0 - geste) * (1.0 - surprise))
    return q, geste, surprise


def ancienne_chance_de_rater(vitesse, hauteur=0.0, pression=0.0, adverse=False, controle=50):
    """R59 d'avant la tâche, pour comparer."""
    p = (0.95 - 0.02 * max(0.0, vitesse - 14.0) - 0.15 * pression - (0.25 if adverse else 0.0)
         - (0.10 if hauteur > 0.2 else 0.0) + 0.2 * (controle / 100.0 - 0.5))
    return 1.0 - course.borner(p, 0.05, 0.95)


def apres_le_rate(vx, vy, z, part=VITESSE_GARDEE):
    """Vitesse du ballon après un contrôle raté : part de la vitesse, direction tournée de z × déviation degrés."""
    z = course.borner(z, -COUPURE_Z, COUPURE_Z)
    angle = math.radians(z * DEVIATION)
    c, s = math.cos(angle), math.sin(angle)
    return part * (vx * c - vy * s), part * (vx * s + vy * c)


# ---------------------------------------------------------------------------------------- les parties

def partie_1():
    print("1. LA CHANCE DE RATER, CAS ÉCRITS DANS LA SPÉCIFICATION (arithmétique)")
    print()
    cas = [
        ("passe au sol à 9 m/s, receveur visé, libre", dict(vitesse=9.0), 0.005),
        ("la même, pression 0,75 (un adversaire à 1 m)", dict(vitesse=9.0, pression=0.75), 0.0125),
        ("la même, pression 1", dict(vitesse=9.0, pression=1.0), 0.015),
        ("ballon lobé à 15 m/s, pris à 0,63 m du sol, libre (S03 b)", dict(vitesse=15.0, hauteur=0.63), 0.03125),
        ("le même, pression 0,5", dict(vitesse=15.0, hauteur=0.63, pression=0.5), 0.0625),
        ("ballon au sol à 24,45 m/s, pression 0,75, visé", dict(vitesse=24.45, pression=0.75), 0.04516),
        ("coupe préparée (réaction écoulée) à 14,87 m/s, libre", dict(vitesse=14.87), 0.00609),
        ("presseur de face à 0,77 m, touché au pas de la frappe", dict(vitesse=14.87, pression=0.8075, m=1.0), 0.50796),
        ("passe au sol à 9 m/s, attribut controle 0", dict(vitesse=9.0, controle=0), 0.0075),
        ("passe au sol à 9 m/s, attribut controle 100", dict(vitesse=9.0, controle=100), 0.0025),
    ]
    for nom, arguments, attendu in cas:
        q, _g, _s = chance_de_rater(**arguments)
        course.controle(nom, q, attendu, tolerance=0.00002, decimales=5)
    print()
    print("  Pour mémoire, la règle d'avant, mêmes cas :")
    print("    passe au sol libre : %s ; lobé libre : %s ; S23 : %s ; coupe à 14,87 m/s : %s ; presseur de face : %s"
          % (fr(ancienne_chance_de_rater(9.0)), fr(ancienne_chance_de_rater(15.0, 0.63)),
             fr(ancienne_chance_de_rater(24.45, 0.0, 0.75)), fr(ancienne_chance_de_rater(14.87, 0.0, 0.0, True)),
             fr(ancienne_chance_de_rater(14.87, 0.0, 0.8075, True))))
    print()
    print("  Le manque de préparation, pas par pas (anticipation 50, 7 pas de réaction) :")
    course.controle("nombre de pas de réaction à 50", pas_de_reaction(50), 7)
    course.controle("nombre de pas de réaction à 0", pas_de_reaction(0), 8)
    course.controle("nombre de pas de réaction à 100", pas_de_reaction(100), 6)
    for e in range(0, 9):
        q, _g, s = chance_de_rater(14.87, m=manque(e, 50))
        print("    pas P0 + %d : manque %s, surprise %s, chance de rater %s" % (e, fr(manque(e, 50)), fr(s), fr(q, 4)))
    course.controle("manque au pas P0", manque(0, 50), 1.0)
    course.controle("manque au pas P0 + 6", manque(6, 50), 1.0 / 7.0, tolerance=1e-12)
    course.controle("manque au pas P0 + 7", manque(7, 50), 0.0)
    course.controle("manque du receveur visé au pas P0", manque(0, 50, vise=True), 0.0)
    print()


def partie_2():
    print("2. LE SENS DE CHAQUE CAUSE (grille : jamais moins de ratés quand la cause grandit)")
    print()
    vitesses = [0.5 * k for k in range(1, 61)]             # 0,5 à 30 m/s
    pressions = [0.05 * k for k in range(0, 21)]
    manques = [k / 8.0 for k in range(0, 9)]
    attributs = list(range(0, 101, 5))
    hauteurs = [0.0, 0.2, 0.21, 0.63, 1.0]

    def monte(valeurs):
        return all(b >= a - 1e-15 for a, b in zip(valeurs, valeurs[1:]))

    def monte_vraiment(valeurs):
        return valeurs[-1] > valeurs[0]

    bon_v = bon_p = bon_m = bon_t = bon_h = True
    for h in hauteurs:
        for p in pressions:
            for m in manques:
                serie = [chance_de_rater(v, h, p, m)[0] for v in vitesses]
                bon_v = bon_v and monte(serie)
    for h in hauteurs:
        for v in vitesses:
            for m in manques:
                serie = [chance_de_rater(v, h, p, m)[0] for p in pressions]
                bon_p = bon_p and monte(serie)
            for p in pressions:
                serie = [chance_de_rater(v, h, p, m)[0] for m in manques]
                bon_m = bon_m and monte(serie)
                serie = [chance_de_rater(v, h, p, 0.0, a)[0] for a in attributs]
                bon_t = bon_t and monte(list(reversed(serie)))
    for v in vitesses:
        for p in pressions:
            serie = [chance_de_rater(v, h, p)[0] for h in hauteurs]
            bon_h = bon_h and monte(serie)
    course.controle_vrai("plus rapide : jamais moins de ratés", bon_v)
    course.controle_vrai("plus haut : jamais moins de ratés", bon_h)
    course.controle_vrai("plus pressé : jamais moins de ratés", bon_p)
    course.controle_vrai("moins préparé : jamais moins de ratés", bon_m)
    course.controle_vrai("moins bon au contrôle : jamais moins de ratés", bon_t)
    course.controle_vrai("de 14 à 25 m/s, strictement plus de ratés",
                         monte_vraiment([chance_de_rater(v)[0] for v in (14.0, 25.0)]))
    course.controle_vrai("du sol (0,2 m) à 0,63 m, strictement plus de ratés",
                         chance_de_rater(9.0, 0.63)[0] > chance_de_rater(9.0, 0.2)[0])
    course.controle_vrai("de la pression 0 à 1, strictement plus de ratés",
                         chance_de_rater(9.0, 0.0, 1.0)[0] > chance_de_rater(9.0)[0])
    course.controle_vrai("la chance de rater reste entre 0 et 0,95 sur toute la grille",
                         all(0.0 <= chance_de_rater(v, h, p, m, a)[0] <= 0.95 + 1e-12
                             for v in vitesses for h in (0.0, 0.63) for p in (0.0, 1.0)
                             for m in (0.0, 1.0) for a in (0, 50, 100)))
    print()


def partie_3():
    print("3. OÙ VA LE BALLON RATÉ (R12, pas par pas ; lecture pour le point 46 a)")
    print()
    print("  vitesse au contact | part gardée | départ | à 6 pas (le fautif peut retenter) | arrêt après | en")
    for contact in (9.0, 15.0, 24.45):
        for part in (0.2, 0.3, 0.5):
            lignes = ballon.roulement(part * contact, "nouveau")
            au_pas_6 = lignes[min(DELAI_APRES_ECHEC + 1, len(lignes) - 1)]
            fin = lignes[-1]
            print("  %14s m/s | %11s | %s m/s | %s m, encore %s m/s | %s m | %s s"
                  % (fr(contact, 2), fr(part, 1), fr(part * contact, 2), fr(au_pas_6[1], 2), fr(au_pas_6[2], 2),
                     fr(fin[1], 2), fr(fin[0] * 0.1, 1)))
    print()
    print("  Règle d'avant : ballon posé à 2,00 m, à l'arrêt, dans une direction au hasard.")
    print()


def partie_4():
    print("4. VITESSE DU BALLON AU CONTACT, SITUATIONS DU BANC (information, voir la limite en tête)")
    print()
    v0 = ballon.vitesse_de_frappe(20.0, "nouveau", ballon.ARRIVEE)
    v19, t19 = ballon.a_la_distance(19.0, v0, "nouveau")
    print("  banc A, passe au sol de 20 m : départ %s m/s ; à 19 m (1 m du receveur) %s m/s, après %s s"
          % (fr(v0, 2), fr(v19, 2), fr(t19, 2)))
    v9, t9 = ballon.a_la_distance(9.0, 25.0, "nouveau")
    print("  banc B et S23, départ imposé 25 m/s sur 10 m : à 9 m %s m/s, après %s s" % (fr(v9, 2), fr(t9, 2)))
    v037, _t = ballon.a_la_distance(0.37, v0, "nouveau")
    print("  banc E, presseur de face à 0,77 m : ballon à %s m/s à 0,37 m du passeur (R58 écrivait 14,87)" % fr(v037, 2))
    print("  pression du passeur sur ce presseur : 1 − 0,77 / 4 = %s" % fr(1.0 - 0.77 / PRESSION_RAYON, 4))
    print()
    return v0, v19, v9, v037


def partie_5(v19, v9, v037):
    print("5. LE BANC D'ESSAI : LA MÊME PASSE JOUÉE 1 000 FOIS (repères de lecture, PAS des cibles)")
    print()
    banc = [
        ("A. référence : au sol, 20 m, libre", chance_de_rater(v19)[0]),
        ("B. plus rapide : départ 25 m/s sur 10 m", chance_de_rater(v9)[0]),
        ("C. plus haut : lobée de 30 m, prise à 0,63 m", chance_de_rater(15.0, 0.63)[0]),
        ("D. plus pressé : A, un adversaire à 1 m derrière", chance_de_rater(v19, 0.0, 0.75)[0]),
        ("E. imprévu : presseur de face à 0,77 m", chance_de_rater(v037, 0.0, 1.0 - 0.77 / PRESSION_RAYON, 1.0)[0]),
    ]
    for nom, q in banc:
        bas, haut = ballon.fourchette(1000, q)
        print("  %-52s chance %s ; sur 1 000 : %s attendus, entre %d et %d" % (nom, fr(q, 4), fr(1000 * q, 1), bas, haut))
    print()
    q23 = chance_de_rater(v9, 0.0, 0.75)[0]
    bas20, haut20 = ballon.fourchette(20, q23)
    bas200, haut200 = ballon.fourchette(200, q23)
    print("  S23 (départ 25 m/s, pression 0,75) : chance %s ; sur 20 graines entre %d et %d ; sur 200 entre %d et %d."
          % (fr(q23, 4), bas20, haut20, bas200, haut200))
    print("  S23 ne montre donc plus un raté à coup sûr : elle doit l'imposer (spécification, « Situations »).")
    print()
    seuil = 0.99
    print("  Tirage imposé U = 0,99 (réussi si U < 1 − chance de rater) :")
    attendus = [True, False, False, False, False]
    for (nom, q), attendu in zip(banc, attendus):
        reussi = seuil < 1.0 - q
        print("    %-52s %s" % (nom, "réussi" if reussi else "raté"))
        course.controle_vrai("U = 0,99, %s : %s" % (nom[:2], "réussi" if attendu else "raté"), reussi == attendu)
    print()


def partie_6():
    print("6. LE BALLON RATÉ GARDE SA DIRECTION")
    print()
    pire = min(math.cos(math.radians(course.borner(z / 10.0, -COUPURE_Z, COUPURE_Z) * DEVIATION)) for z in range(-60, 61))
    course.controle_vrai("pour tout z de −6 à +6 (coupé à ±3), le ballon ne repart jamais en arrière (cosinus ≥ 0)",
                         pire >= -1e-12)
    vx, vy = apres_le_rate(9.0, 0.0, 0.0)
    course.controle("z = 0, ballon à 9 m/s vers +x : vitesse x après", vx, 2.7, tolerance=1e-9)
    course.controle("z = 0 : vitesse y après", vy, 0.0, tolerance=1e-9)
    vx, vy = apres_le_rate(9.0, 0.0, 1.0)
    course.controle("z = +1 : vitesse x après (2,7 × cos 30°)", vx, 2.338, tolerance=0.0005)
    course.controle("z = +1 : vitesse y après (2,7 × sin 30°, vers la gauche du ballon)", vy, 1.35, tolerance=1e-9)
    print()


def main():
    print("LE CONTRÔLE RATÉ DEVIENT UN GESTE (tâche 2.2g)")
    print()
    partie_1()
    partie_2()
    partie_3()
    _v0, v19, v9, v037 = partie_4()
    partie_5(v19, v9, v037)
    partie_6()
    if course.ECARTS == 0:
        print("RÉSULTAT : aucun écart.")
    else:
        print("RÉSULTAT : %d ÉCART(S). Ne rien reporter avant d'avoir compris les lignes ÉCART ci-dessus." % course.ECARTS)
    print()
    print("VALEURS À REPORTER dans la spécification, sous R59, « Le contrôle raté devient un geste » :")
    print("  - le tableau de la partie 3 (où va le ballon raté), pour le point 46 (a) ;")
    print("  - les vitesses au contact de la partie 4 ;")
    print("  - les chances et les fourchettes de la partie 5 (repères de lecture du banc, pas des cibles).")
    return 0 if course.ECARTS == 0 else 1


if __name__ == "__main__":
    sys.exit(main())
