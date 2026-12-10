#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Tir et gardien provisoire : calcul des valeurs attendues de la spécification
specs/moteur-de-match/01-etapes-1-2.md (R51, R54 à R56, R69 ; exemple 2 ; S16, S17, S25, S27, S42).

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/tir.py

Python 3, sans bibliothèque à installer. Écrit à la tâche 1.4b (2026-12-10) et lancé ce jour-là.

Ce que fait ce programme :
- il refait le calcul d'un tir avec les formules de la spécification (angles en degrés, arc tangente et
  tangente), par un autre chemin que le moteur, qui tourne des directions sans arc tangente ;
- il compare chaque valeur écrite dans la spécification à ce qu'il calcule : CONFORME ou ÉCART ;
- pour S16, où l'erreur du tir est tirée au sort, il calcule la part attendue de chaque issue (arrêt, but,
  tir non cadré) en parcourant tous les couples de tirages (z1 ; z2) d'une grille fine, et il la compare au
  compte mesuré sur les graines 1 à 200 (écrit plus bas, relevé le 2026-12-10 avec
  « ./simu situation s16 --graine N »).

Ce qu'on doit voir à la fin : « RÉSULTAT : aucun écart ». Juste au-dessus, le programme compte à part les
valeurs intermédiaires du texte de la spécification (portée, hauteur au millimètre) que le calcul à la main
a arrondies autrement : à la tâche 1.4b, deux, d'un demi-millimètre à un millimètre, sans effet sur une issue.
Reprise avant 1.4c (2026-12-10) : la spécification écrit maintenant 2,6245 (portée) et 2,4484 (hauteur), et
les deux lignes de contrôle attendent ces valeurs ; on doit donc lire « 0 valeur arrondie autrement ». Ces
deux lignes ont été retouchées sans que le programme soit relancé : à relancer une fois.

Repère : (u ; v) de l'équipe A, comme les situations ; « franchit » est écrit [y ; h] avec y = −v.
Valeurs de réglage : celles de la spécification au 2026-12-10 (jeu/donnees/reglages/agents.json).
"""
import math
import sys
from statistics import NormalDist

# --- Valeurs de réglage lues par ces règles.
VITESSE_PLANCHER, VITESSE_ETENDUE = 18.0, 10.0      # tir.vitesse_plancher, tir.vitesse_etendue
ERREUR_ANGLE, ERREUR_HAUTEUR = 4.0, 3.0             # tir.erreur_angle, tir.erreur_hauteur (degrés)
RAYON_CONTRE, HAUTEUR_TETE = 0.5, 2.6               # tir.rayon_contre, ballon.hauteur_tete
PORTEE, PLONGEON, REACTION = 1.2, 4.0, 0.35         # gardien_provisoire.portee, .vitesse_plongeon, .reaction
PART_PRESSION, BASE_TECHNIQUE, RAYON_PRESSION = 1.0, 1.5, 4.0
DEMI_BUT, BARRE = 3.66, 2.44

ECARTS = 0
ARRONDIS = 0


def controle(nom, calcule, ecrit, marge, decimales=2, intermediaire=False):
    """« intermediaire » : une valeur du texte de la spécification qui n'est écrite dans aucun journal
    (une portée, une hauteur au millimètre). Si elle diffère, c'est un arrondi du calcul à la main : il est
    compté à part, et l'issue du tir, contrôlée à la ligne suivante, dit s'il change quelque chose."""
    global ECARTS, ARRONDIS
    conforme = abs(calcule - ecrit) <= marge
    verdict = "CONFORME"
    if not conforme and intermediaire:
        ARRONDIS += 1
        verdict = "ARRONDI DE LA SPÉCIFICATION (%+.4f)" % (calcule - ecrit)
    elif not conforme:
        ECARTS += 1
        verdict = "ÉCART"
    print("  %-62s calculé %*.*f   écrit %*.*f   %s" % (
        nom, 9, decimales + 2, calcule, 7, decimales, ecrit, verdict))


def controle_issue(calculee, ecrite):
    global ECARTS
    if calculee != ecrite:
        ECARTS += 1
    print("  issue : %s (écrit : %s)   %s" % (calculee, ecrite, "CONFORME" if calculee == ecrite else "ÉCART"))


def tir(u, v, vise_v, vise_h, z1, z2, e=1.0, attribut=50.0):
    """R54. Rend (v au plan du but, h, durée du vol) ; None si la trajectoire ne coupe pas le plan."""
    vitesse = VITESSE_PLANCHER + attribut / 100.0 * VITESSE_ETENDUE
    du, dv = 105.0 - u, vise_v - v
    # Angle de la direction voulue, compté vers les v croissants (la droite du tireur) ; un z1 positif
    # tourne vers sa gauche (Notations), donc le retire.
    angle = math.degrees(math.atan2(dv, du)) - z1 * ERREUR_ANGLE * e
    if abs(angle) >= 90.0:
        return None
    au_sol_vise = math.hypot(du, dv)
    elevation = math.degrees(math.atan2(vise_h, au_sol_vise)) + z2 * ERREUR_HAUTEUR * e
    v_but = v + du * math.tan(math.radians(angle))
    au_sol = du / math.cos(math.radians(angle))
    h = max(0.0, au_sol * math.tan(math.radians(elevation)))
    # Durée : longueur de la trajectoire jusqu'à la ligne, divisée par la vitesse (R69).
    duree = (au_sol / math.cos(math.radians(elevation))) / vitesse
    return v_but, h, duree


def issue(v_but, h, duree, gardien_v):
    """R56 puis R69 : « non_cadre », « arret » ou « but »."""
    if not (abs(v_but) < DEMI_BUT and h < BARRE):
        return "non_cadre"
    portee = PORTEE + PLONGEON * max(0.0, duree - REACTION)
    return "arret" if abs(v_but - gardien_v) <= portee else "but"


def main():
    print("Exemple 2 et S42 : A10 en (89 ; 0), gardien en (103 ; 0), point visé v = +2,66, h = 1,00")
    v, h, d = tir(89, 0, 2.66, 1.0, 0.0, 0.0)
    controle("sans erreur : franchit y", -v, -2.66, 0.005)
    controle("sans erreur : franchit h", h, 1.00, 0.005)
    controle("sans erreur : durée du vol (s)", d, 0.707, 0.0005, 3)
    controle("sans erreur : portée du gardien (m)", PORTEE + PLONGEON * (d - REACTION), 2.626, 0.0005, 3, True)
    controle_issue(issue(v, h, d, 0.0), "but")
    v, h, d = tir(89, 0, 2.66, 1.0, 0.5, 1.0)
    controle("tirages (+0,5 ; +1,0) : franchit y", -v, -2.09, 0.005)
    controle("tirages (+0,5 ; +1,0) : franchit h", h, 1.85, 0.005)
    controle("tirages (+0,5 ; +1,0) : durée du vol (s)", d, 0.706, 0.0005, 3)
    controle("tirages (+0,5 ; +1,0) : portée du gardien (m)", PORTEE + PLONGEON * (d - REACTION), 2.6245, 0.00005, 4, True)
    controle_issue(issue(v, h, d, 0.0), "arret")
    v, h, d = tir(89, 0, 2.66, 1.0, 0.5, 1.7)
    controle("tirages (+0,5 ; +1,7) : franchit y", -v, -2.09, 0.005)
    controle("tirages (+0,5 ; +1,7) : franchit h (au centimètre, journal)", h, 2.45, 0.005)
    controle("tirages (+0,5 ; +1,7) : franchit h (au dixième de millimètre, texte)", h, 2.4484, 0.00005, 4, True)
    controle_issue(issue(v, h, d, 0.0), "non_cadre")
    # Variante sous pression : B4 à 2 m, pression = 1 − 2 / 4 = 0,5 ; E = (1 + 1,0 × 0,5) × 1 × (1,5 − 0,5).
    e = (1.0 + PART_PRESSION * (1.0 - 2.0 / RAYON_PRESSION)) * (BASE_TECHNIQUE - 0.5)
    controle("sous pression : facteur d'erreur E", e, 1.5, 0.0005, 3)
    v, h, d = tir(89, 0, 2.66, 1.0, 0.5, 1.0, e)
    controle("sous pression, tirages (+0,5 ; +1,0) : franchit y", -v, -1.81, 0.005)
    controle("sous pression, tirages (+0,5 ; +1,0) : franchit h", h, 2.27, 0.005)

    print()
    print("S17 : A10 en (89 ; −6), B4 figé en (91,64 ; −4,57), tir sans erreur vers v = +2,66")
    du, dv = 105.0 - 89.0, 2.66 + 6.0
    au_sol = math.hypot(du, dv)
    # Distance de B4 à la droite du tir, et hauteur du ballon quand il entre à 0,5 m de B4.
    bu, bv = 91.64 - 89.0, -4.57 + 6.0
    le_long = (bu * du + bv * dv) / au_sol
    a_cote = abs(bu * dv - bv * du) / au_sol
    controle("distance du tireur à B4 le long du tir (m)", le_long, 3.00, 0.005)
    controle("écart de B4 à la trajectoire (m)", a_cote, 0.00, 0.005)
    controle("hauteur du ballon à 3 m (m)", le_long * 1.0 / au_sol, 0.17, 0.005)
    entree = le_long - math.sqrt(RAYON_CONTRE ** 2 - a_cote ** 2)
    print("  le ballon entre à 0,5 m de B4 après %.2f m, à %.2f m du sol (au plus %.1f) : contre" % (entree, entree / au_sol, HAUTEUR_TETE))

    print()
    print("S27 : A10 en (97 ; 0), tir sans erreur vers v = +2,66, gardien en (103 ; 0)")
    v, h, d = tir(97, 0, 2.66, 1.0, 0.0, 0.0)
    controle("longueur du vol (m)", d * 23.0, 8.49, 0.005)
    controle("durée du vol (s)", d, 0.37, 0.005)
    controle("portée du gardien (m)", PORTEE + PLONGEON * max(0.0, d - REACTION), 1.28, 0.005)
    controle_issue(issue(v, h, d, 0.0), "but")

    print()
    print("S25 : A10 en (89 ; 0), tir sans erreur vers v = +6, h = 1")
    v, h, d = tir(89, 0, 6.0, 1.0, 0.0, 0.0)
    controle("franchit y", -v, -6.00, 0.005)
    controle_issue(issue(v, h, d, 0.0), "non_cadre")

    print()
    print("S16 : A10 en (89 ; −6), gardien en (103,13 ; −0,70), point visé v = +2,66, h = 1,00, erreur tirée")
    # Place du gardien (R68) : à 2 m du centre du but, vers le ballon.
    vers = math.hypot(105.0 - 89.0, 6.0)
    controle("gardien : u", 105.0 - 2.0 * 16.0 / vers, 103.13, 0.005)
    controle("gardien : v", -2.0 * 6.0 / vers, -0.70, 0.005)
    # Part attendue de chaque issue : grille de 1 500 × 1 500 couples (z1 ; z2), chacun au milieu d'une
    # tranche de même chance de la loi normale, plafonné à −3 et +3 comme dans le Noyau.
    n = 1500
    loi = NormalDist()
    z = [max(-3.0, min(3.0, loi.inv_cdf((i + 0.5) / n))) for i in range(n)]
    compte = {"arret": 0, "but": 0, "non_cadre": 0}
    for z1 in z:
        for z2 in z:
            r = tir(89, -6, 2.66, 1.0, z1, z2)
            compte["non_cadre" if r is None else issue(r[0], r[1], r[2], -0.70)] += 1
    mesure = {"arret": 77, "but": 54, "non_cadre": 69}   # graines 1 à 200, relevé le 2026-12-10
    global ECARTS
    for nom in ("arret", "but", "non_cadre"):
        p = compte[nom] / float(n * n)
        ecart_type = math.sqrt(200.0 * p * (1.0 - p))
        bas, haut = 200.0 * p - 3.0 * ecart_type, 200.0 * p + 3.0 * ecart_type
        dedans = bas <= mesure[nom] <= haut
        if not dedans:
            ECARTS += 1
        print("  %-10s part attendue %.3f ; sur 200 graines : attendu %5.1f (de %5.1f à %5.1f, trois écarts types) ; mesuré %3d   %s" % (
            nom, p, 200.0 * p, bas, haut, mesure[nom], "CONFORME" if dedans else "ÉCART"))

    print()
    if ARRONDIS > 0:
        print("Arrondis du calcul à la main dans le texte de la spécification : %d (au millimètre ; aucune issue ne change)." % ARRONDIS)
    if ECARTS == 0:
        print("RÉSULTAT : aucun écart. Les valeurs du journal et les issues annoncées par la spécification sont celles du calcul.")
        return 0
    print("RÉSULTAT : %d ÉCART(S). Voir les lignes signalées ci-dessus." % ECARTS)
    return 1


if __name__ == "__main__":
    sys.exit(main())
