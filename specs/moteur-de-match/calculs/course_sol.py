#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Variante 2.1e de R57 : la course vers un ballon au sol en mouvement (tâche 2.1e, étape 1, 2026-12-12).
Règle écrite sous R57 dans specs/moteur-de-match/01-etapes-1-2.md (« Variante 2.1e »).

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/course_sol.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise la course pas par pas de course.py (R8, R9)
et le ballon qui roule de ballon.py (R12, R52).

Ce que fait ce programme, pour chaque cas (B11 au pas 124 et A9 au pas 1474 du match 42, reconstruits ;
S22 ; S23 ; exemple 3) :
1. le temps de départ arrêté (la formule de R57, celle d'aujourd'hui) ;
2. le temps « lancé » : on rejoue R8 pas par pas, sur une copie du joueur, avec sa vitesse du moment,
   jusqu'à ce qu'il soit à controle.rayon du point ; en attaque (sans freinage) et en attente (avec freinage) ;
3. le point d'accès avec l'ancienne règle et avec la variante, le choix (attendre ou attaquer) ;
4. la course jouée pas par pas : le pas du contact, la distance au point quand le ballon y passe ;
5. le choix pour quatre valeurs de chasse.marge_attente, et la valeur proposée.

Ce qu'on doit voir à la fin : « RÉSULTAT : aucun écart », puis le bloc « VALEURS À REPORTER ».

ÉTAT AU 2026-12-12, À LIRE : écrit par design-technique, qui n'a aucun outil pour exécuter un programme.
IL N'A JAMAIS ÉTÉ LANCÉ. Les valeurs « écrites » des contrôles ont été calculées à la main, pas par pas.
Les plus fragiles : les courses en deux dimensions de B11 (vers le pas 11) et de A9 (vers le pas 15).
En cas de désaccord, le programme fait foi : renvoyer la sortie à design-technique, qui corrige la spécification.

Limites, dites telles quelles :
- B11 et A9 sont des RECONSTRUCTIONS : le journal du match 42 n'est plus là (./simu nettoyer). On garde ce que
  le diagnostic chiffre (temps estimé, temps du ballon, vitesse et sens de la course, temps réel) ; la géométrie
  (ballon qui roule le long d'une droite, attributs à 50) est un choix de ce programme. B11 : estimé 1,40 s
  pour un ballon à 1,40 s, lancé à 3,5 m/s vers le point. A9 : estimé 0,92 s pour un ballon à 1,20 s, lancé
  à 4,0 m/s à l'opposé du point, arrivée réelle 1,80 s. Les deux sont retrouvés.
- Le contact se teste comme dans le moteur (R58) : segment parcouru par le ballon pendant le pas, position du
  joueur en fin de pas. La cause C (traversée entre deux pas) n'est pas traitée ici.
- Personne d'autre ne court : un adversaire qui couperait avant n'est pas joué.
"""

import math
import sys

import ballon
import course

DT = 0.1
RAYON = 1.0                      # controle.rayon
MARGE_PROPOSEE = 0.1             # chasse.marge_attente, valeur proposée (s)
MARGES_ESSAYEES = (0.0, 0.1, 0.2, 0.3)
GRAND = 1.0e6                    # terrain sans bord : R9 ne joue pas dans ces cas
EPS = 1e-9                       # marge de calcul de R8, pas un réglage

fr = course.fr


# ---------------------------------------------------------------------------------------- outils

def distance(a, b):
    return math.hypot(a[0] - b[0], a[1] - b[1])


def distance_au_segment(p, a, b):
    ax, ay = b[0] - a[0], b[1] - a[1]
    l2 = ax * ax + ay * ay
    if l2 == 0.0:
        return distance(p, a)
    t = course.borner(((p[0] - a[0]) * ax + (p[1] - a[1]) * ay) / l2, 0.0, 1.0)
    return distance(p, (a[0] + t * ax, a[1] + t * ay))


def copie(j):
    return course.Joueur(j.x, j.y, j.vx, j.vy, j.vitesse, j.acceleration)


def trajectoire(depart, direction, v0, pas):
    """Ballon au sol lancé à v0 (R12). Rend (positions, vitesses) ; l'indice est le pas depuis l'état de départ."""
    positions, vitesses = [depart], [v0]
    s, w = 0.0, v0
    for _k in range(pas):
        if w > 0.0:
            d, w, _a = ballon.pas_de_roulement(w, "nouveau")
            s += d
        positions.append((depart[0] + direction[0] * s, depart[1] + direction[1] * s))
        vitesses.append(w)
    return positions, vitesses


def caler(positions, k, point):
    """Décale la trajectoire pour que le ballon soit exactement sur « point » au pas k."""
    dx, dy = point[0] - positions[k][0], point[1] - positions[k][1]
    return [(x + dx, y + dy) for (x, y) in positions]


# ---------------------------------------------------------------------------------------- les deux estimations

def temps_arrete(j, q, reaction=0.0):
    """R57 d'aujourd'hui : départ arrêté, accélération constante."""
    a, m = course.acceleration_maximale(j), course.vitesse_maximale(j)
    x = max(0.0, distance((j.x, j.y), q) - RAYON)
    if x <= m * m / (2.0 * a):
        return reaction + math.sqrt(2.0 * x / a)
    return reaction + m / a + (x - m * m / (2.0 * a)) / m


def pas_lance(j, q, freinage, limite):
    """
    Variante 2.1e : nombre de pas pour être à controle.rayon ou moins de q, en rejouant R8 et R9 sur une copie
    du joueur (sa vitesse du moment comprise), cible q fixe, allure 1. 0 s'il y est déjà ; None s'il n'y est
    pas après « limite » pas. freinage=False : attaque (sans freinage) ; True : attente (freinage de R8).
    """
    c = copie(j)
    if distance((c.x, c.y), q) <= RAYON:
        return 0
    for n in range(1, limite + 1):
        course.pas_nouveau(c, q, 1.0, GRAND, GRAND, sans_freinage=not freinage)
        if distance((c.x, c.y), q) <= RAYON:
            return n
    return None


# ---------------------------------------------------------------------------------------- R57 : le point, le choix

def point_arrete(j, traj, reaction=0.0):
    """Ancienne règle : premier point où la formule dit « à temps »."""
    for k in range(1, len(traj)):
        if temps_arrete(j, traj[k], reaction) <= k * DT + EPS:
            return k
    return None


def point_lance(j, traj):
    """Variante 2.1e : premier point où le temps lancé en attaque est au plus celui du ballon (en pas)."""
    for k in range(1, len(traj)):
        n = pas_lance(j, traj[k], False, k)
        if n is not None:
            return k, n
    return None, None


def choisir(j, q, k, marge):
    """Attend si n_attente × 0,1 + marge ≤ k × 0,1 (à 10⁻⁹ près). Rend (choix, n_attente sans limite utile)."""
    n_attente = pas_lance(j, q, True, k + 40)
    attend = n_attente is not None and n_attente * DT + marge <= k * DT + EPS
    return ("attend" if attend else "attaque"), n_attente


def jouer(j0, q, sans_freinage, traj, k_q, duree, surveiller=False):
    """
    Course vers q pendant « duree » pas. Rend : pas du premier contact (R58 : segment du ballon pendant le pas,
    position du joueur en fin de pas), distance à q et vitesse quand le ballon passe à q (pas k_q), et le nombre
    de pas où le déclencheur « en retard » se serait déclenché (si surveiller).
    """
    j = copie(j0)
    r = {"contact": None, "distance_au_passage": None, "vitesse_au_passage": None, "retards": 0}
    for t in range(1, duree + 1):
        if surveiller and t - 1 < k_q:
            if pas_lance(j, q, False, k_q - (t - 1)) is None:
                r["retards"] += 1
        course.pas_nouveau(j, q, 1.0, GRAND, GRAND, sans_freinage=sans_freinage)
        if r["contact"] is None and distance_au_segment((j.x, j.y), traj[t - 1], traj[t]) <= RAYON:
            r["contact"] = t
        if t == k_q:
            r["distance_au_passage"] = distance((j.x, j.y), q)
            r["vitesse_au_passage"] = math.hypot(j.vx, j.vy)
            r["position_au_passage"] = (j.x, j.y)
    return r


# ---------------------------------------------------------------------------------------- les cas

def cas_b11():
    """Pas 124 : B11, visé, déjà lancé à 3,5 m/s vers son point ; ballon au point à 1,40 s (pas 14)."""
    positions, vitesses = trajectoire((0.0, 0.0), (1.0, 0.0), 14.0, 40)
    traj = caler(positions, 14, (0.0, 0.0))
    return course.Joueur(0.0, -4.9, 0.0, 3.5), traj, vitesses


def cas_a9():
    """Pas 1474 : A9, visé, lancé à 4,0 m/s à l'opposé de son point, à 2,6928 m ; ballon au point à 1,20 s (pas 12)."""
    positions, vitesses = trajectoire((0.0, 0.0), (1.0, 0.0), 14.0, 40)
    traj = caler(positions, 12, (0.0, 0.0))
    y = -math.sqrt(2.6928 ** 2 - 2.2 ** 2)
    ux, uy = 2.2 / 2.6928, y / 2.6928
    return course.Joueur(2.2, y, 4.0 * ux, 4.0 * uy), traj, vitesses


def cas_s22():
    """S22 : passe au sol sans erreur de A7 (50 ; 0) vers A10 (70 ; 0) ; B6 en (62 ; 2), à l'arrêt."""
    v0 = ballon.vitesse_de_frappe(20.0, "nouveau", 9.0)
    traj, vitesses = trajectoire((50.0, 0.0), (1.0, 0.0), v0, 40)
    return course.Joueur(62.0, 2.0), traj, vitesses, v0


def cas_s23():
    """S23 : passe à 25 m/s de (50 ; 0) vers A10 (60 ; 0), à l'arrêt. A10 prend son point au pas 3 (réaction 0,3 s)."""
    traj, vitesses = trajectoire((50.0, 0.0), (1.0, 0.0), 25.0, 40)
    return course.Joueur(60.0, 0.0), traj[3:], vitesses[3:]


# ---------------------------------------------------------------------------------------- le programme

def main():
    a_reporter = []
    choix_par_marge = {}            # nom -> {marge: (choix, contact)}

    def noter(texte):
        a_reporter.append(texte)

    def balayer(nom, j, q, k, traj):
        choix_par_marge[nom] = {}
        for m in MARGES_ESSAYEES:
            choix, _n = choisir(j, q, k, m)
            jeu = jouer(j, q, choix == "attaque", traj, k, k + 6)
            choix_par_marge[nom][m] = (choix, jeu["contact"])

    print("VARIANTE 2.1e DE R57 : course vers un ballon au sol en mouvement, pas par pas de 0,1 s.")
    print("Attributs à 50 : vitesse maximale 7 m/s, accélération 4 m/s², freinage 6 m/s². controle.rayon = 1 m.")

    # ------------------------------------------------------------------ B11
    print()
    print("1. B11, PAS 124 DU MATCH 42 (reconstruit) : il dépassait son point (cause A)")
    j, traj, vit = cas_b11()
    p = traj[14]
    k_ancien = point_arrete(j, traj)
    t_arr = temps_arrete(j, p)
    n_att_p = pas_lance(j, p, False, 40)
    ancien = jouer(j, p, True, traj, 14, 20)
    course.controle("ancienne règle : pas du point d'accès (ballon au point)", k_ancien, 14)
    course.controle("temps de départ arrêté vers ce point (s)", t_arr, 1.396, 0.001)
    course.controle("temps lancé, en attaque, vers ce point (pas)", n_att_p, 8)
    course.controle("ancienne règle : distance au point quand le ballon y passe (m)", ancien["distance_au_passage"], 2.378, 0.005)
    course.controle_vrai("ancienne règle : aucun contact jusqu'au pas 20 (il manque le ballon)", ancien["contact"] is None)
    k_neuf, n_a = point_lance(j, traj)
    q = traj[k_neuf]
    choix, n_w = choisir(j, q, k_neuf, MARGE_PROPOSEE)
    neuf = jouer(j, q, choix == "attaque", traj, k_neuf, k_neuf + 6, surveiller=True)
    course.controle("variante : pas du point d'accès lancé", k_neuf, 11)
    course.controle("variante : temps lancé en attaque vers ce point (pas)", n_a, 11)
    course.controle_vrai("variante : temps lancé en attente au moins 11 pas (calculé %s)" % n_w, n_w is not None and n_w >= 11)
    course.controle_vrai("variante, marge %s s : il attaque (calculé : %s)" % (fr(MARGE_PROPOSEE, 1), choix), choix == "attaque")
    course.controle("variante : pas du contact", neuf["contact"], 11)
    course.controle("variante : distance au point quand le ballon y passe (m)", neuf["distance_au_passage"], 0.626, 0.005)
    course.controle("variante : déclencheur « en retard » (nombre de pas)", neuf["retards"], 0)
    print("   ancien point x = %s ; temps arrêté %s s ; lancé %s s ; ballon %s s. Nouveau point x = %s ; arrêté %s s ; lancé attaque %s s, attente %s s ; ballon %s s"
          % (fr(p[0], 2), fr(t_arr, 3), fr(n_att_p * DT, 1), fr(1.4, 1), fr(q[0], 3), fr(temps_arrete(j, q), 3),
             fr(n_a * DT, 1), fr(n_w * DT, 1) if n_w is not None else "jamais", fr(k_neuf * DT, 1)))
    noter("B11 (pas 124, reconstruit) : ancien point au pas 14, temps arrêté %s s, lancé %s s ; il passe à %s m du point, sans contact. "
          "Variante : point au pas %d (%s m plus tôt sur la trajectoire), lancé %s s en attaque, %s en attente, choix « %s », contact au pas %s à %s m du point, %s m/s"
          % (fr(t_arr, 2), fr(n_att_p * DT, 1), fr(ancien["distance_au_passage"], 2), k_neuf, fr(p[0] - q[0], 2), fr(n_a * DT, 1),
             (fr(n_w * DT, 1) + " s") if n_w is not None else "jamais", choix, neuf["contact"],
             fr(neuf["distance_au_passage"], 2), fr(neuf["vitesse_au_passage"], 2)))
    balayer("B11", j, q, k_neuf, traj)

    # ------------------------------------------------------------------ A9
    print()
    print("2. A9, PAS 1474 DU MATCH 42 (reconstruit) : lancé à contresens, il arrivait en retard (cause B)")
    j, traj, vit = cas_a9()
    p = traj[12]
    k_ancien = point_arrete(j, traj)
    t_arr = temps_arrete(j, p)
    n_att_p = pas_lance(j, p, False, 40)
    ancien = jouer(j, p, True, traj, 12, 20)
    course.controle("ancienne règle : pas du point d'accès", k_ancien, 12)
    course.controle("temps de départ arrêté vers ce point (s)", t_arr, 0.920, 0.001)
    course.controle("temps lancé, en attaque, vers ce point (pas ; le diagnostic dit 1,80 s)", n_att_p, 18)
    course.controle("ancienne règle : distance au point quand le ballon y passe (m)", ancien["distance_au_passage"], 2.999, 0.005)
    course.controle_vrai("ancienne règle : aucun contact jusqu'au pas 20 (il arrive en retard)", ancien["contact"] is None)
    k_neuf, n_a = point_lance(j, traj)
    q = traj[k_neuf]
    choix, n_w = choisir(j, q, k_neuf, MARGE_PROPOSEE)
    neuf = jouer(j, q, choix == "attaque", traj, k_neuf, k_neuf + 6, surveiller=True)
    course.controle("variante : pas du point d'accès lancé", k_neuf, 15)
    course.controle("variante : temps lancé en attaque vers ce point (pas)", n_a, 14)
    course.controle("variante : temps lancé en attente vers ce point (pas)", n_w, 13)
    course.controle_vrai("variante, marge %s s : il attend (calculé : %s)" % (fr(MARGE_PROPOSEE, 1), choix), choix == "attend")
    course.controle("variante : pas du contact", neuf["contact"], 15)
    course.controle("variante : distance au point quand le ballon y passe (m)", neuf["distance_au_passage"], 0.380, 0.005)
    course.controle("variante : déclencheur « en retard » (nombre de pas)", neuf["retards"], 0)
    noter("A9 (pas 1474, reconstruit) : ancien point au pas 12, temps arrêté %s s, lancé %s s ; il est à %s m du point quand le ballon y passe, sans contact. "
          "Variante : le point du pas 12 n'est plus un point d'accès ; point au pas %d (%s m plus loin), lancé %s s en attaque, %s s en attente, choix « %s », "
          "contact au pas %s à %s m du point, %s m/s"
          % (fr(t_arr, 2), fr(n_att_p * DT, 1), fr(ancien["distance_au_passage"], 2), k_neuf, fr(q[0] - p[0], 2), fr(n_a * DT, 1),
             fr(n_w * DT, 1) if n_w is not None else "jamais", choix, neuf["contact"], fr(neuf["distance_au_passage"], 2),
             fr(neuf["vitesse_au_passage"], 2)))
    balayer("A9", j, q, k_neuf, traj)

    # ------------------------------------------------------------------ S22
    print()
    print("3. S22 : B6 coupe la passe")
    j, traj, vit, v0 = cas_s22()
    acces = ballon.point_d_acces(50.0, v0, (62.0, 2.0), 0.06, "nouveau", 19.0)
    course.controle("ancienne règle (ballon.py, déjà confirmé) : pas du point", acces[0], 9)
    course.controle("ancienne règle (ballon.py, déjà confirmé) : u du point", acces[1], 61.97, 0.005, 2)
    k_ancien = point_arrete(j, traj)
    p = traj[k_ancien]
    ancien = jouer(j, p, True, traj, k_ancien, 15)
    course.controle("ancienne règle, réaction déjà écoulée : même point", k_ancien, 9)
    course.controle("ancienne règle : pas du contact", ancien["contact"], 9)
    course.controle("temps lancé, en attaque, vers l'ancien point (pas)", pas_lance(j, p, False, 40), 6)
    # Variante : la passe part à l'opération 3 du pas 1 ; la photo du pas 1 montre encore le ballon tenu,
    # donc R57 ne fait courir B6 qu'à partir du pas 2. Trajectoire vue par B6 : traj[1:], pas affiché = indice + 1.
    # (Écart relevé par tech-moteur-physique le 2026-12-12 en codant 2.1e ; corrigé par le CEO.)
    t1, v1 = traj[1:], vit[1:]
    k_neuf, n_a = point_lance(j, t1)
    q = t1[k_neuf]
    choix, n_w = choisir(j, q, k_neuf, MARGE_PROPOSEE)
    neuf = jouer(j, q, choix == "attaque", t1, k_neuf, k_neuf + 6, surveiller=True)
    chance = ballon.reussite_controle(v1[k_neuf], 0.0, True)
    course.controle("variante (photo du pas 1) : pas du point d'accès lancé", k_neuf + 1, 9)
    course.controle("variante : u du point", q[0], 61.97, 0.005, 2)
    course.controle("variante : temps lancé en attaque (pas)", n_a, 6)
    course.controle("variante : temps lancé en attente (pas)", n_w, 6)
    course.controle_vrai("variante, marge %s s : il attend, deux pas d'avance (calculé : %s)" % (fr(MARGE_PROPOSEE, 1), choix), choix == "attend")
    course.controle("variante : pas du contact", neuf["contact"] + 1, 9)
    course.controle("variante : distance au point au contact (m)", neuf["distance_au_passage"], 0.419, 0.005)
    course.controle("variante : vitesse du ballon au point (m/s)", v1[k_neuf], 11.46, 0.005, 2)
    course.controle("variante : chance du contrôle", chance, 0.70, 0.0005, 2)
    course.controle("variante : déclencheur « en retard » (nombre de pas)", neuf["retards"], 0)
    noter("S22 : ancien point u = %s au pas %d (sans freinage, contact au pas 9). Variante, en comptant que B6 ne court qu'à partir du pas 2 "
          "(photo du pas 1 : ballon encore tenu) : même point u = %s au pas %d, lancé %s s en attaque et en attente pour %s s de ballon, "
          "choix « %s » (avec freinage), contact au pas %s à %s m du point, ballon à %s m/s, chance du contrôle %s"
          % (fr(p[0], 2), k_ancien, fr(q[0], 2), k_neuf + 1, fr(n_a * DT, 1), fr((k_neuf + 1 - 1) * DT, 1), choix,
             neuf["contact"] + 1, fr(neuf["distance_au_passage"], 2), fr(v1[k_neuf], 2), fr(chance, 2)))
    balayer("S22", j, q, k_neuf, t1)

    # ------------------------------------------------------------------ S23
    print()
    print("4. S23 : A10 reçoit une passe à 25 m/s (état du pas 3, sa réaction écoulée)")
    j, traj, vit = cas_s23()
    k_ancien = point_arrete(j, traj)
    k_neuf, n_a = point_lance(j, traj)
    q = traj[k_neuf]
    choix, n_w = choisir(j, q, k_neuf, MARGE_PROPOSEE)
    ancien = jouer(j, traj[k_ancien], True, traj, k_ancien, 4)
    neuf = jouer(j, q, choix == "attaque", traj, k_neuf, 4, surveiller=True)
    course.controle("ancienne règle : point au pas suivant (pas 4 du match)", k_ancien, 1)
    course.controle("variante : même point", k_neuf, 1)
    course.controle("variante : temps lancé en attaque (pas)", n_a, 0)
    course.controle("variante : temps lancé en attente (pas)", n_w, 0)
    course.controle_vrai("variante, marge %s s : il attend (calculé : %s)" % (fr(MARGE_PROPOSEE, 1), choix), choix == "attend")
    course.controle("ancienne règle : contact au pas 4 du match", ancien["contact"], 1)
    course.controle("variante : contact au pas 4 du match", neuf["contact"], 1)
    course.controle("ancienne règle : u de A10 au contact", ancien["position_au_passage"][0], 59.95, 0.0005, 3)
    course.controle("variante : u de A10 au contact", neuf["position_au_passage"][0], 59.95, 0.0005, 3)
    noter("S23 : même point, même course (A10 fait 5 cm vers le ballon), contact au pas 4, choix « %s » ; la fourchette des ratés ne change pas" % choix)
    balayer("S23", j, q, k_neuf, traj)

    # ------------------------------------------------------------------ exemple 3
    print()
    print("5. EXEMPLE 3 : le défenseur le plus proche, à l'arrêt, réaction 0,3 s")
    _v, t_ballon = ballon.a_la_distance(15.0, ballon.vitesse_de_frappe(15.0, "nouveau", 9.0), "nouveau")
    course.controle("passe de 15 m, ballon naturel : durée (s)", t_ballon, 1.35, 0.005, 2)
    for cran, d, arr_ecrit, lance_ecrit in ((1, 7.80, 2.15, 18), (5, 4.20, 1.56, 12)):
        j = course.Joueur(0.0, 0.0)
        t_arr = temps_arrete(j, (d, 0.0), 0.3)
        n = pas_lance(j, (d, 0.0), False, 100)
        course.controle("cran %d : temps de départ arrêté (s)" % cran, t_arr, arr_ecrit, 0.005, 2)
        course.controle("cran %d : temps lancé, course seule (pas)" % cran, n, lance_ecrit)
        noter("Exemple 3, cran %d : temps d'accès %s s (départ arrêté) et %s s (lancé) ; liberté du receveur avec le ballon naturel (%s s) : %s s et %s s"
              % (cran, fr(t_arr, 2), fr(0.3 + n * DT, 2), fr(t_ballon, 2), fr(t_arr - t_ballon, 2), fr(0.3 + n * DT - t_ballon, 2)))

    # ------------------------------------------------------------------ la marge
    print()
    print("6. LE CHOIX SELON chasse.marge_attente (choix, puis pas du contact)")
    print("   cas  | " + " | ".join("marge %s s" % fr(m, 1) for m in MARGES_ESSAYEES))
    for nom in ("B11", "A9", "S22", "S23"):
        print("   %-4s | %s" % (nom, " | ".join("%-7s %-4s" % (c, "—" if t is None else str(t)) for (c, t) in
                                             (choix_par_marge[nom][m] for m in MARGES_ESSAYEES))))
    tous = [choix_par_marge[nom][MARGE_PROPOSEE] for nom in choix_par_marge]
    course.controle_vrai("marge proposée %s s : chaque cas touche le ballon" % fr(MARGE_PROPOSEE, 1), all(t is not None for (_c, t) in tous))
    course.controle_vrai("marge proposée : B11 (arrivée au même pas que le ballon) attaque", choix_par_marge["B11"][MARGE_PROPOSEE][0] == "attaque")
    course.controle_vrai("marge proposée : A9 (un pas d'avance au moins) attend", choix_par_marge["A9"][MARGE_PROPOSEE][0] == "attend")
    course.controle_vrai("marge 0 : B11 attendrait alors qu'il arrive au même pas que le ballon (contraire au choix de Raphaël)",
                         choix_par_marge["B11"][0.0][0] == "attend")
    noter("chasse.marge_attente proposée : %s s (un pas). À 0, un joueur qui arrive au même pas que le ballon attend (B11) ; "
          "à 0,3 s, A9 n'attend plus. Choix par marge 0 / 0,1 / 0,2 / 0,3 : %s"
          % (fr(MARGE_PROPOSEE, 1), " ; ".join("%s %s" % (nom, "/".join(choix_par_marge[nom][m][0] for m in MARGES_ESSAYEES))
                                                for nom in ("B11", "A9", "S22", "S23"))))

    # ------------------------------------------------------------------ fin
    print()
    if course.ECARTS == 0:
        print("RÉSULTAT : aucun écart.")
    else:
        print("RÉSULTAT : %d ÉCART(S). Ne rien reporter : renvoyer cette sortie à design-technique." % course.ECARTS)
    print()
    print("VALEURS À REPORTER dans specs/moteur-de-match/01-etapes-1-2.md (sous R57, « Variante 2.1e », bloc « Valeurs calculées par le programme ») :")
    for ligne in a_reporter:
        print("  - " + ligne)
    return 0 if course.ECARTS == 0 else 1


if __name__ == "__main__":
    sys.exit(main())
