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

RETOUCHE DU 2026-12-12 (après l'étape 2 de 2.1e et la relecture du CTO). Le temps lancé ne s'arrête plus à la
première entrée de la copie dans le rayon : on regarde où est la copie AU PAS où le ballon arrive.
- « là en attaque » : la copie sans freinage a, au pas k, le contact de R58 (sa position de fin de pas k est à
  controle.rayon ou moins du segment parcouru par le ballon pendant le pas k) ;
- n_attente : la copie avec freinage est à controle.rayon de Q à CHAQUE pas de n à k ; « jamais » si elle n'y est
  pas au pas k ;
- un point est un point d'accès si l'une des deux copies y est au pas k ;
- le choix : attend si n_attente × 0,1 + marge ≤ k × 0,1 ; sinon attaque si « là en attaque » ; sinon attend ;
- le filet « en retard » rejoue la course CHOISIE (attente ou attaque) sur les r pas qui restent.
Deux cas nouveaux : 6 (n = 0 avec élan, défaut 1) et 7 (copie qui tourne à 1,01 m, défaut 2). Les fonctions de la
première version (pas_lance, point_lance, choisir, jouer) restent, pour montrer les deux défauts.
Les valeurs écrites des cas 1 à 4 sont celles de la première version : la retouche ne doit pas les changer.
La plus fragile : le point d'A9 (pas 15). Si le programme trouve un autre pas, renvoyer la sortie à design-technique.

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
import defense

# Tâche 2.2e (R57, « Le temps de réaction ») : la réaction lue dans jeu/donnees/reglages/agents.json, à anticipation 50.
# Les sections S23 et exemple 3 gardent leurs contrôles à la réaction d'avant (0,3 s, 3 pas), qui éprouvent la course ;
# elles ajoutent ce que donne la réaction du fichier (0,7 s, 7 pas).
REACTION_AVANT = 0.3
REACTION_50 = defense.reaction_en_secondes(50)
REACTION_50_PAS = defense.reaction_en_pas(50)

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


# ---------------------------------------------------------------------------------------- la retouche du 2026-12-12

def positions_de_la_copie(j, q, freinage, k):
    """Positions de fin de pas de la copie (indice 0 : l'état du pas), sur k pas, cible q fixe, allure 1."""
    c = copie(j)
    pos = [(c.x, c.y)]
    for _n in range(k):
        course.pas_nouveau(c, q, 1.0, GRAND, GRAND, sans_freinage=not freinage)
        pos.append((c.x, c.y))
    return pos


def la_en_attaque(j, q, debut, k):
    """
    Retouche : la copie sans freinage vers q a-t-elle, au pas k, le contact de R58 ? Sa position de fin de pas k
    doit être à controle.rayon ou moins du segment parcouru par le ballon pendant le pas k (de « debut » à q).
    """
    if k < 1:
        return False
    pos = positions_de_la_copie(j, q, False, k)
    return distance_au_segment(pos[k], debut, q) <= RAYON


def n_attente(j, q, k):
    """
    Retouche : le plus petit n (0 à k) tel que la copie avec freinage est à controle.rayon ou moins de q à chaque
    pas de n à k. None (« jamais ») si elle n'y est pas au pas k. Le pas 0 est l'état du pas.
    """
    pos = positions_de_la_copie(j, q, True, k)
    if distance(pos[k], q) > RAYON:
        return None
    n = k
    while n > 0 and distance(pos[n - 1], q) <= RAYON:
        n -= 1
    return n


def point_retouche(j, traj):
    """Retouche : premier point Q_k (k ≥ 1) où l'une des deux copies est là au pas k. Rend (k, là_en_attaque, n_attente)."""
    for k in range(1, len(traj)):
        att = la_en_attaque(j, traj[k], traj[k - 1], k)
        nw = n_attente(j, traj[k], k)
        if att or nw is not None:
            return k, att, nw
    return None, None, None


def choisir_retouche(att, nw, k, marge):
    """Attend si n_attente × 0,1 + marge ≤ k × 0,1 (à 10⁻⁹ près) ; sinon attaque s'il est là en attaque ; sinon attend."""
    if nw is not None and nw * DT + marge <= k * DT + EPS:
        return "attend"
    if att:
        return "attaque"
    return "attend"


def jouer_retouche(j0, traj, k_q, choix, duree):
    """
    Course choisie vers Q = traj[k_q] pendant « duree » pas. Le filet « en retard » de la retouche : avant chaque pas,
    tant qu'il reste r ≥ 1 pas au ballon, la copie de SA course (attente ou attaque) doit être là au pas r.
    """
    q, debut = traj[k_q], traj[k_q - 1]
    attente = (choix == "attend")
    j = copie(j0)
    r = {"contact": None, "distance_au_passage": None, "vitesse_au_passage": None, "retards": 0, "position_au_passage": None}
    for t in range(1, duree + 1):
        reste = k_q - (t - 1)
        if reste >= 1:
            ok = (n_attente(j, q, reste) is not None) if attente else la_en_attaque(j, q, debut, reste)
            if not ok:
                r["retards"] += 1
        course.pas_nouveau(j, q, 1.0, GRAND, GRAND, sans_freinage=not attente)
        if r["contact"] is None and distance_au_segment((j.x, j.y), traj[t - 1], traj[t]) <= RAYON:
            r["contact"] = t
        if t == k_q:
            r["distance_au_passage"] = distance((j.x, j.y), q)
            r["vitesse_au_passage"] = math.hypot(j.vx, j.vy)
            r["position_au_passage"] = (j.x, j.y)
    return r


# ---------------------------------------------------------------------------------------- les cas

def cas_elan():
    """
    Défaut 1 (73 cas du filet) : un joueur déjà à 0,77 m du point (distance médiane des presseurs au diagnostic),
    lancé à 5 m/s à l'opposé. Ballon au sol lancé à 8 m/s le long de l'axe x, au point (0 ; 0) au pas 6.
    """
    positions, _v = trajectoire((0.0, 0.0), (1.0, 0.0), 8.0, 40)
    traj = caler(positions, 6, (0.0, 0.0))
    return course.Joueur(0.0, 0.77, 0.0, 5.0), traj


def cas_rotation(k=25):
    """
    Défaut 2 (22 cas du filet) : on CHERCHE une copie en attaque vers Q = (0 ; 0) qui passe à moins de 1,05 m de Q
    (fins de pas) sans jamais y être à 1 m pendant k pas. Joueur en (−s ; −h), lancé à v m/s.
    Rend (joueur, plus petite distance) ou (None, None).
    """
    q = (0.0, 0.0)
    for v in (7.0, 6.0, 5.0, 4.0, 3.0, 2.0):
        for vy10 in (0, 5, -5, 10, -10, 20, -20):
            for i in range(0, 121):
                h = 0.80 + 0.01 * i
                for s10 in range(15, 81):
                    j = course.Joueur(-s10 / 10.0, -h, v, vy10 / 10.0)
                    c = copie(j)
                    plus_pres = float("inf")
                    entre = False
                    for _n in range(k):
                        course.pas_nouveau(c, q, 1.0, GRAND, GRAND, sans_freinage=True)
                        d = distance((c.x, c.y), q)
                        if d <= RAYON:
                            entre = True
                            break
                        plus_pres = min(plus_pres, d)
                    if not entre and plus_pres <= 1.05:
                        return j, plus_pres
    return None, None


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
    """S23 : passe à 25 m/s de (50 ; 0) vers A10 (60 ; 0), à l'arrêt. A10 prend son point au pas 3 (réaction d'avant la tâche 2.2e, 0,3 s)."""
    traj, vitesses = trajectoire((50.0, 0.0), (1.0, 0.0), 25.0, 40)
    return course.Joueur(60.0, 0.0), traj[3:], vitesses[3:]


# ---------------------------------------------------------------------------------------- le programme

def main():
    a_reporter = []
    choix_par_marge = {}            # nom -> {marge: (choix, contact)}

    def noter(texte):
        a_reporter.append(texte)

    def balayer(nom, j, traj, r):
        """Le choix de la retouche pour chaque marge essayée. r : ce que rend « retouche »."""
        choix_par_marge[nom] = {}
        if r is None:
            return
        k, att, nw = r[0], r[1], r[2]
        for m in MARGES_ESSAYEES:
            choix = choisir_retouche(att, nw, k, m)
            jeu = jouer_retouche(j, traj, k, choix, k + 6)
            choix_par_marge[nom][m] = (choix, jeu["contact"])

    def retouche(nom, j, traj, ecrit, decalage=0):
        """
        La règle retouchée sur un cas déjà confirmé : elle ne doit rien changer. « ecrit » : les valeurs de la
        première version. « decalage » : pas du match = indice de la trajectoire + decalage (S22 : 1).
        """
        k, att, nw = point_retouche(j, traj)
        if k is None:
            course.controle_vrai("%s, retouche : un point d'accès existe" % nom, False)
            return None
        choix = choisir_retouche(att, nw, k, MARGE_PROPOSEE)
        jeu = jouer_retouche(j, traj, k, choix, k + 6)
        course.controle("%s, retouche : pas du point d'accès" % nom, k + decalage, ecrit["k"])
        if "att" in ecrit:
            course.controle_vrai("%s, retouche : là en attaque au pas du point (calculé : %s)" % (nom, att), att == ecrit["att"])
        course.controle("%s, retouche : n_attente (pas)" % nom, nw, ecrit["nw"])
        course.controle_vrai("%s, retouche : il %s (calculé : %s)" % (nom, ecrit["choix"], choix), choix == ecrit["choix"])
        course.controle("%s, retouche : pas du contact" % nom, None if jeu["contact"] is None else jeu["contact"] + decalage, ecrit["contact"])
        if "distance" in ecrit:
            course.controle("%s, retouche : distance au point quand le ballon y passe (m)" % nom, jeu["distance_au_passage"], ecrit["distance"], 0.005)
        if "u" in ecrit:
            course.controle("%s, retouche : u du joueur au contact" % nom, jeu["position_au_passage"][0], ecrit["u"], 0.0005, 3)
        course.controle("%s, retouche : filet « en retard » (nombre de pas)" % nom, jeu["retards"], 0)
        return k, att, nw, choix, jeu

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
    balayer("B11", j, traj, retouche("B11", j, traj, {"k": 11, "att": True, "nw": 11, "choix": "attaque", "contact": 11, "distance": 0.626}))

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
    # Le plus fragile : la copie avec freinage pourrait être là au pas 14 vers le point du pas 14 (course en virage).
    balayer("A9", j, traj, retouche("A9", j, traj, {"k": 15, "nw": 13, "choix": "attend", "contact": 15, "distance": 0.380}))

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
    balayer("S22", j, t1, retouche("S22", j, t1, {"k": 9, "att": True, "nw": 6, "choix": "attend", "contact": 9, "distance": 0.419}, decalage=1))

    # ------------------------------------------------------------------ S23
    print()
    print("4. S23 : A10 reçoit une passe à 25 m/s (état du pas 3, sa réaction d'avant, 0,3 s, écoulée)")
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
    balayer("S23", j, traj, retouche("S23", j, traj, {"k": 1, "att": True, "nw": 0, "choix": "attend", "contact": 1, "u": 59.95}))
    # Tâche 2.2e : le ballon arrive à 1 m de A10 au pas 4 ; avec la réaction du fichier, A10 ne peut chercher un point
    # qu'au pas REACTION_50_PAS. S'il est après 4, A10 n'a pas bougé au contact : il est à sa place, u = 60.
    if REACTION_50_PAS > 4:
        noter("S23, réaction de %s s (%d pas) : A10 ne peut pas partir avant le contact du pas 4 ; il touche le ballon à sa place, u = %s"
              % (fr(REACTION_50, 2), REACTION_50_PAS, fr(j.x, 2)))
    else:
        noter("S23, réaction de %s s (%d pas) : A10 peut partir avant le contact du pas 4 (à recalculer)" % (fr(REACTION_50, 2), REACTION_50_PAS))

    # ------------------------------------------------------------------ exemple 3
    print()
    print("5. EXEMPLE 3 : le défenseur le plus proche, à l'arrêt, réaction d'avant (0,3 s), puis celle du fichier (%s s)" % fr(REACTION_50, 2))
    _v, t_ballon = ballon.a_la_distance(15.0, ballon.vitesse_de_frappe(15.0, "nouveau", 9.0), "nouveau")
    course.controle("passe de 15 m, ballon naturel : durée (s)", t_ballon, 1.35, 0.005, 2)
    for cran, d, arr_ecrit, lance_ecrit in ((1, 7.80, 2.15, 18), (5, 4.20, 1.56, 12)):
        j = course.Joueur(0.0, 0.0)
        t_arr = temps_arrete(j, (d, 0.0), REACTION_AVANT)
        n = pas_lance(j, (d, 0.0), False, 100)
        course.controle("cran %d : temps de départ arrêté (s)" % cran, t_arr, arr_ecrit, 0.005, 2)
        course.controle("cran %d : temps lancé, course seule (pas)" % cran, n, lance_ecrit)
        noter("Exemple 3, cran %d : temps d'accès %s s (départ arrêté) et %s s (lancé) ; liberté du receveur avec le ballon naturel (%s s) : %s s et %s s"
              % (cran, fr(t_arr, 2), fr(REACTION_AVANT + n * DT, 2), fr(t_ballon, 2), fr(t_arr - t_ballon, 2), fr(REACTION_AVANT + n * DT - t_ballon, 2)))
        t_arr_7 = temps_arrete(j, (d, 0.0), REACTION_50)
        noter("Exemple 3, cran %d, réaction de %s s (tâche 2.2e) : temps d'accès %s s (départ arrêté) et %s s (lancé) ; liberté du receveur (%s s) : %s s et %s s"
              % (cran, fr(REACTION_50, 2), fr(t_arr_7, 2), fr(REACTION_50 + n * DT, 2), fr(t_ballon, 2), fr(t_arr_7 - t_ballon, 2), fr(REACTION_50 + n * DT - t_ballon, 2)))

    # ------------------------------------------------------------------ défaut 1 : n = 0 avec élan
    print()
    print("6. DÉFAUT 1 : déjà à 0,77 m du point, lancé à 5 m/s à l'opposé (ballon à 8 m/s, au point au pas 6)")
    j, traj = cas_elan()
    k_v1, n_v1 = point_lance(j, traj)
    if k_v1 is None:
        course.controle_vrai("première version : un point d'accès existe", False)
    else:
        q_v1 = traj[k_v1]
        choix_v1, _nw = choisir(j, q_v1, k_v1, MARGE_PROPOSEE)
        v1 = jouer(j, q_v1, choix_v1 == "attaque", traj, k_v1, k_v1 + 6, surveiller=True)
        course.controle("première version : temps lancé au point (pas ; n = 0, l'élan est ignoré)", n_v1, 0)
        course.controle_vrai("première version : il attend (calculé : %s)" % choix_v1, choix_v1 == "attend")
        course.controle_vrai("première version : quand le ballon passe au point, il est hors du rayon (calculé %s m)"
                             % fr(v1["distance_au_passage"], 2), v1["distance_au_passage"] > RAYON)
        course.controle_vrai("première version : le filet se déclenche (calculé %d fois)" % v1["retards"], v1["retards"] >= 1)
        k_r, att_r, nw_r = point_retouche(j, traj)
        course.controle_vrai("retouche : le point de la première version n'est plus un point d'accès (nouveau : pas %s)" % k_r,
                             k_r is not None and k_r > k_v1)
        if k_r is not None:
            choix_r = choisir_retouche(att_r, nw_r, k_r, MARGE_PROPOSEE)
            jeu_r = jouer_retouche(j, traj, k_r, choix_r, k_r + 6)
            course.controle_vrai("retouche : contact au plus tard au pas du point (calculé : %s)" % jeu_r["contact"],
                                 jeu_r["contact"] is not None and jeu_r["contact"] <= k_r)
            course.controle("retouche : filet « en retard » (nombre de pas)", jeu_r["retards"], 0)
            noter("Défaut 1 (n = 0 avec élan ; joueur en (0 ; 0,77) lancé à 5 m/s à l'opposé, ballon à 8 m/s au point au pas 6) : "
                  "première version, point au pas %d, n = 0, « %s », à %s m du point quand le ballon y passe, filet %d fois. "
                  "Retouche : point au pas %d (là en attaque : %s ; n_attente : %s), choix « %s », contact au pas %s, filet %d fois"
                  % (k_v1, choix_v1, fr(v1["distance_au_passage"], 2), v1["retards"], k_r, "oui" if att_r else "non",
                     "jamais" if nw_r is None else nw_r, choix_r, jeu_r["contact"], jeu_r["retards"]))

    # ------------------------------------------------------------------ défaut 2 : la copie qui tourne à 1,01 m
    print()
    print("7. DÉFAUT 2 : une copie en attaque qui passe à 1,01 m du point sans y entrer (cas cherché par le programme)")
    K_ROT = 25
    j, plus_pres = cas_rotation(K_ROT)
    course.controle_vrai("un tel cas existe (sinon, renvoyer la sortie à design-technique)", j is not None)
    if j is not None:
        q = (0.0, 0.0)
        # Ballon fictif, au sol, qui arrive en Q au pas 25 en roulant le long de l'axe y à 10 m/s (seul compte son dernier segment).
        traj = [(0.0, (k - K_ROT) * 1.0) for k in range(K_ROT + 7)]
        course.controle_vrai("première version : Q rejeté (« jamais » en %d pas ; plus près %s m)" % (K_ROT, fr(plus_pres, 3)),
                             pas_lance(j, q, False, K_ROT) is None)
        att = la_en_attaque(j, q, traj[K_ROT - 1], K_ROT)
        nw = n_attente(j, q, K_ROT)
        course.controle_vrai("retouche : la copie avec freinage est à Q au pas %d (n_attente %s) : Q n'est plus rejeté" % (K_ROT, nw),
                             nw is not None)
        choix = choisir_retouche(att, nw, K_ROT, MARGE_PROPOSEE)
        jeu = jouer_retouche(j, traj, K_ROT, choix, K_ROT + 3)
        course.controle_vrai("retouche : contact au plus tard au pas %d (calculé : %s)" % (K_ROT, jeu["contact"]),
                             jeu["contact"] is not None and jeu["contact"] <= K_ROT)
        course.controle("retouche : filet « en retard » (nombre de pas)", jeu["retards"], 0)
        noter("Défaut 2 (cas trouvé : joueur en (%s ; %s) lancé à (%s ; %s) m/s, Q en (0 ; 0), ballon au pas %d) : première version, "
              "copie en attaque au plus près à %s m, Q rejeté. Retouche : là en attaque %s, n_attente %s, choix « %s », contact au pas %s, filet %d fois"
              % (fr(j.x, 2), fr(j.y, 2), fr(j.vx, 1), fr(j.vy, 1), K_ROT, fr(plus_pres, 3), "oui" if att else "non",
                 "jamais" if nw is None else nw, choix, jeu["contact"], jeu["retards"]))

    # ------------------------------------------------------------------ la marge
    print()
    print("8. LE CHOIX SELON chasse.marge_attente, RÈGLE RETOUCHÉE (choix, puis pas du contact)")
    print("   cas  | " + " | ".join("marge %s s" % fr(m, 1) for m in MARGES_ESSAYEES))
    # Écrit dans la spécification (ligne « Marge », corrigée le 2026-12-12 : S22 attend jusqu'à 0,2 s, comme la sortie du 2026-12-12).
    ecrit = {"B11": "attend/attaque/attaque/attaque", "A9": "attend/attend/attend/attaque",
             "S22": "attend/attend/attend/attaque", "S23": "attend/attend/attaque/attaque"}
    for nom in ("B11", "A9", "S22", "S23"):
        if len(choix_par_marge.get(nom, {})) != len(MARGES_ESSAYEES):
            course.controle_vrai("%s : choix calculé pour chaque marge" % nom, False)
            continue
        print("   %-4s | %s" % (nom, " | ".join("%-7s %-4s" % (c, "—" if t is None else str(t)) for (c, t) in
                                             (choix_par_marge[nom][m] for m in MARGES_ESSAYEES))))
        calcule = "/".join(choix_par_marge[nom][m][0] for m in MARGES_ESSAYEES)
        course.controle_vrai("%s : %s (écrit %s)" % (nom, calcule, ecrit[nom]), calcule == ecrit[nom])
    complets = [nom for nom in ("B11", "A9", "S22", "S23") if len(choix_par_marge.get(nom, {})) == len(MARGES_ESSAYEES)]
    if len(complets) == 4:
        tous = [choix_par_marge[nom][MARGE_PROPOSEE] for nom in complets]
        course.controle_vrai("marge proposée %s s : chaque cas touche le ballon" % fr(MARGE_PROPOSEE, 1), all(t is not None for (_c, t) in tous))
        course.controle_vrai("marge proposée : B11 (arrivée au même pas que le ballon) attaque", choix_par_marge["B11"][MARGE_PROPOSEE][0] == "attaque")
        course.controle_vrai("marge proposée : A9 (un pas d'avance au moins) attend", choix_par_marge["A9"][MARGE_PROPOSEE][0] == "attend")
        course.controle_vrai("marge 0 : B11 attendrait alors qu'il arrive au même pas que le ballon (contraire au choix de Raphaël)",
                             choix_par_marge["B11"][0.0][0] == "attend")
        noter("chasse.marge_attente proposée : %s s (un pas). À 0, un joueur qui arrive au même pas que le ballon attend (B11) ; "
              "à 0,3 s, A9 n'attend plus. Choix par marge 0 / 0,1 / 0,2 / 0,3 (règle retouchée) : %s"
              % (fr(MARGE_PROPOSEE, 1), " ; ".join("%s %s" % (nom, "/".join(choix_par_marge[nom][m][0] for m in MARGES_ESSAYEES))
                                                    for nom in complets)))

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
