#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Tâche 2.2f : le passeur lit la ligne au temps (specs/moteur-de-match/01-etapes-1-2.md, sous R38, « La ligne lue au temps »),
avec sa CORRECTION DU 2026-12-15 (bloc « Correction du 2026-12-15 : le passeur lit la ligne jusqu'à la rencontre du
receveur », points 98 et 99). Calcul pas par pas (0,1 s).

Trois lectures de la fermeture f d'une passe au sol, toutes calculables ici :
- l'ancienne règle (avant 2.2f) : distance au segment, « passe.couloir_ouvert » ;
- 2.2f du 2026-12-13 (« jusqu'à D ») : points Q_k jusqu'à D, puis l'arrivée avec la clause « à l'arrivée, le receveur »,
  « dans ses jambes » sur [ballon, D]. C'est la règle CODÉE aujourd'hui ;
- 2.2f corrigée le 2026-12-15 (« jusqu'à W ») : seuls les points Q_k d'abscisse strictement inférieure à celle de la
  rencontre W du receveur (celle de R104), ni arrivée ni clause ; « dans ses jambes » sur [ballon, W] ; et le TERME DE
  RÉCEPTION du point 98 : p perd en plus passe.perte_pression × pr_X, pr_X étant la pression de R35 au receveur,
  chaque adversaire de champ mesuré par min(distance à W, distance au receveur).

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/passeur_ligne.py

Python 3.8 ou plus, sans bibliothèque à installer, sans autre fichier.

Ce qu'on doit voir à la fin : « RÉSULTAT : aucun écart », puis le bloc « VALEURS À REPORTER ».
Les contrôles CONFORME / ÉCART portent sur : (1) les nombres déjà écrits (ancienne règle, 2.2f du 13, lancée sans écart
le 2026-12-13) ; (2) les nombres écrits À LA MAIN par design-tactique le 2026-12-15 (bloc « Correction du 2026-12-15 »,
ligne S56) ; (3) le sens des tests de 2.2f, reposés. Les valeurs nouvelles sans nombre écrit sont « À REPORTER ».

ÉTAT AU 2026-12-15, TOUR 2, À LIRE : la « Correction du tour 2 » (sous R38) est ajoutée par design-technique, qui n'a
aucun outil pour exécuter un programme. CETTE VERSION N'A JAMAIS ÉTÉ LANCÉE. Ce qui change :
- la lecture « W » lit le retard aux POINTS LUS (fonction points_lus) : tous les centièmes de seconde, par le
  mouvement de R12 dans le pas, et non plus aux seules fins de pas Q_k ; réglage du module LECTURE = 0,01 s (un pas de
  calcul, pas un réglage du jeu). W reste un point Q_k. La lecture du tour 1 (« W » aux seuls Q_k) reste calculable
  (règle « Wq », lecture = DT) pour comparaison, et la règle codée (« D ») ne change pas ;
- S12 est recalée pour la lecture au centième (le retard de B4 tombe de 0,287 à 0,258 s environ, à la main) ;
- tests de sens (e) et (g) ajoutés (partie 8) ; test (b) : la place (57,61 ; 0) ne le montre plus (partie 4 i).
Les nombres « écrits » nouveaux de ce tour sont faits À LA MAIN par design-technique (pas de 0,01 s) : un ÉCART de
quelques millièmes est possible ; le programme fait foi, sauf erreur de programme.
Texte du tour 1 :
CETTE VERSION N'A JAMAIS ÉTÉ LANCÉE. En cas de désaccord avec la spécification, le programme fait foi, sauf erreur de
programme. defense.py et retarder_anticiper.py importent ce fichier : la lecture « jusqu'à W » et le terme de
réception y sont pris PAR DÉFAUT (JUSQU_A_D = False, TERME_DE_RECEPTION = True) ; ils basculent ces deux réglages pour
retrouver la règle codée.

Repère : celui de l'équipe du passeur (u ; v), comme dans la spécification (Notations).
"""

import math
import sys

DT = 0.1

# ---------------------------------------------------------------------------------------- réglages (valeurs de départ)

BASE, PAR_VITESSE, AIR = 0.4, 0.17, 0.009        # ballon.roulement_base, ballon.roulement_par_vitesse, ballon.air
VITESSE_MAX_PASSE = 25.0                         # passe.vitesse_max
ARRIVEE = 9.0                                    # passe.vitesse_arrivee
RAYON = 1.0                                      # controle.rayon
RAYON_SURPRIS = 0.4                              # controle.rayon_surpris
REACTION = 0.7                                   # R57, tâche 2.2e, anticipation 50
ACCELERATION, VITESSE = 4.0, 7.0                 # R7, attributs à 50
MARGE = 0.3                                      # passe.marge_ligne (sans source, point 45)
COULOIR = 3.0                                    # passe.couloir_ouvert (ancienne règle)
REUSSITE_BASE, PERTE_METRE, PERTE_LIGNE, PERTE_PRESSION = 0.95, 0.006, 0.5, 0.2
P_MIN, P_MAX = 0.05, 0.95
VALEUR_MAX, VALEUR_PORTEE, VALEUR_PLANCHER = 0.3, 100.0, 0.005
LONGUEUR = 105.0
PRESSION_RAYON = 4.0                             # pression.rayon (R35)

# La règle lue par défaut (et par defense.py, retarder_anticiper.py) : celle du 2026-12-15.
JUSQU_A_D = False             # True : 2.2f du 2026-12-13, telle qu'elle est codée (points jusqu'à D, arrivée, clause)
TERME_DE_RECEPTION = True     # False : pas de terme de réception (point 98 non retenu, ou règle codée)
LECTURE = 0.01                # Correction du tour 2 : pas des points lus (s). DT : les seuls Q_k (lecture du tour 1)

ECARTS = 0
INF = float("inf")


def controle(nom, ok, detail=""):
    global ECARTS
    if not ok:
        ECARTS += 1
    print("  %-9s %s %s" % ("CONFORME" if ok else "ÉCART", nom, detail))


def proche(nom, calcule, ecrit, tolerance, decimales=4):
    controle(nom, calcule is not None and abs(calcule - ecrit) <= tolerance,
             ": calculé %s, écrit %s" % ("rien" if calcule is None else ("%%.%df" % decimales) % calcule, ("%%.%df" % decimales) % ecrit))


# ---------------------------------------------------------------------------------------- géométrie

def dist(a, b):
    return math.hypot(a[0] - b[0], a[1] - b[1])


def dseg(p, a, b):
    ax, ay = b[0] - a[0], b[1] - a[1]
    l2 = ax * ax + ay * ay
    if l2 == 0.0:
        return dist(p, a)
    s = max(0.0, min(1.0, ((p[0] - a[0]) * ax + (p[1] - a[1]) * ay) / l2))
    return dist(p, (a[0] + s * ax, a[1] + s * ay))


def borner01(x):
    return max(0.0, min(1.0, x))


# ---------------------------------------------------------------------------------------- R12, R52 : le ballon

def ralentissement(w):
    return BASE + PAR_VITESSE * w + AIR * w * w


def pas_de_roulement(w, duree=DT):
    a = ralentissement(w)
    baisse = a * duree
    if baisse >= w * (1.0 - 1e-9):
        return w * w / (2.0 * a), 0.0, a
    apres = w - baisse
    return duree * (w + apres) / 2.0, apres, a


def a_la_distance(d, w0):
    cumul, w = 0.0, w0
    for _ in range(5000):
        if w <= 0.0:
            return 0.0
        dd, apres, a = pas_de_roulement(w)
        if cumul + dd >= d:
            return math.sqrt(max(0.0, w * w - 2.0 * a * (d - cumul)))
        cumul, w = cumul + dd, apres
    return 0.0


def vitesse_de_frappe(d, arrivee=ARRIVEE):
    if arrivee >= VITESSE_MAX_PASSE or a_la_distance(d, VITESSE_MAX_PASSE) <= arrivee:
        return VITESSE_MAX_PASSE
    bas, haut = arrivee, VITESSE_MAX_PASSE
    for _ in range(30):
        milieu = (bas + haut) / 2.0
        if a_la_distance(d, milieu) < arrivee:
            bas = milieu
        else:
            haut = milieu
    return haut


def trajectoire(depart, vers, arrivee=ARRIVEE):
    """
    La trajectoire prévue par le passeur, sans erreur (R52, R12) : les points Q_k à la fin de chaque pas
    k = 1, 2, … tant que le ballon n'a pas atteint D, puis l'arrivée (t_D, D). Si le ballon s'arrête avant D,
    l'arrivée est le point d'arrêt, au pas de l'arrêt.
    """
    d = dist(depart, vers)
    ux, uy = (vers[0] - depart[0]) / d, (vers[1] - depart[1]) / d
    w0 = vitesse_de_frappe(d, arrivee)
    points, cumul, w, t = [], 0.0, w0, 0.0
    for _ in range(5000):
        dd, apres, a = pas_de_roulement(w)
        if cumul + dd >= d:
            v = math.sqrt(max(0.0, w * w - 2.0 * a * (d - cumul)))
            return points, (t + (w - v) / a, vers), w0
        cumul, w, t = cumul + dd, apres, t + DT
        q = (depart[0] + cumul * ux, depart[1] + cumul * uy)
        if w <= 0.0:
            return points, (t, q), w0
        points.append((t, q))
    raise RuntimeError("trajectoire sans fin")


def points_lus(depart, vers, arrivee=ARRIVEE, lecture=None):
    """
    Correction du tour 2 (2026-12-15, sous R38) : les POINTS LUS de la trajectoire prévue. Dans le pas k, aux temps
    t_(k−1) + τ, τ = j × lecture (j = 1 à n, n = DT / lecture), à la distance w × τ − a × τ² / 2 de Q_(k−1) (Q_0 : le
    ballon à la frappe ; w : vitesse au début du pas ; a : son ralentissement de R12, le même que pour t_D) ; le n-ième
    point est Q_k (pris tel que trajectoire() le calcule). Si le ballon s'arrête dans le pas, les points s'arrêtent au
    point d'arrêt. Seuls les points d'abscisse strictement inférieure à celle de D sont rendus (la lecture s'arrête de
    toute façon avant W). lecture = DT : les seuls Q_k, la lecture du tour 1.
    Rend la liste (t, point, k, τ, est_un_Q_k), dans l'ordre de la trajectoire.
    """
    lecture = LECTURE if lecture is None else lecture
    n = max(1, int(round(DT / lecture)))
    d = dist(depart, vers)
    ux, uy = (vers[0] - depart[0]) / d, (vers[1] - depart[1]) / d
    w = vitesse_de_frappe(d, arrivee)
    points, cumul, t0 = [], 0.0, 0.0
    for k in range(1, 5001):
        a = ralentissement(w)
        dd, apres, _a = pas_de_roulement(w)
        arret = w / a if a * DT >= w * (1.0 - 1e-9) else None
        for j in range(1, n + 1):
            tau = j * DT / n
            fin = False
            if arret is not None and tau >= arret:
                tau, s, fin = arret, cumul + dd, True
            elif j == n:
                s = cumul + dd
            else:
                s = cumul + w * tau - a * tau * tau / 2.0
            if s >= d:
                return points
            points.append((t0 + tau, (depart[0] + s * ux, depart[1] + s * uy), k, tau, j == n and not fin))
            if fin:
                return points
        cumul, w, t0 = cumul + dd, apres, t0 + DT
        if w <= 0.0:
            return points
    raise RuntimeError("trajectoire sans fin")


# ---------------------------------------------------------------------------------------- R57 : temps d'accès

def duree_de_course(x, a=ACCELERATION, m=VITESSE):
    if x <= 0.0:
        return 0.0
    lancement = m * m / (2.0 * a)
    return math.sqrt(2.0 * x / a) if x <= lancement else m / a + (x - lancement) / m


def acces(joueur, point, reaction=REACTION):
    return reaction + duree_de_course(max(0.0, dist(joueur, point) - RAYON))


# ---------------------------------------------------------------------------------------- R104 : la rencontre W

def rencontre(porteur, d_point, receveur, arrivee=ARRIVEE):
    """
    R104, « La rencontre » (2026-12-14), reprise par 2.2f le 2026-12-15 : sur la trajectoire prévue, le premier point Q_k
    où la durée de course du receveur, départ arrêté, sans réaction, sur la distance moins controle.rayon, est au plus
    le temps du ballon ; à défaut l'arrivée. Attributs à 50. Rend (k ou None si c'est l'arrivée, temps, point, abscisse).
    """
    points, (t_d, arr), _w0 = trajectoire(porteur, d_point, arrivee)
    for k, (t, q) in enumerate(points, start=1):
        if duree_de_course(max(0.0, dist(receveur, q) - RAYON)) <= t:
            return k, t, q, dist(porteur, q)
    return None, t_d, arr, dist(porteur, arr)


# ---------------------------------------------------------------------------------------- les fermetures

def fermeture_ancienne(porteur, d_point, adversaire):
    return borner01(1.0 - dseg(adversaire, porteur, d_point) / COULOIR)


def fermeture_jusqu_a_d(porteur, d_point, receveur, adversaire, arrivee=ARRIVEE, marge=MARGE, avec_receveur=True,
                        reaction=REACTION):
    """2.2f du 2026-12-13 (codée) : rend (f, retard e en secondes ou None si « dans ses jambes », où e est atteint)."""
    if dseg(adversaire, porteur, d_point) <= RAYON_SURPRIS:
        return 1.0, None, "dans ses jambes"
    points, (t_d, arrivee_pt), _w0 = trajectoire(porteur, d_point, arrivee)
    e, ou = INF, None
    for k, (t, q) in enumerate(points, start=1):
        r = acces(adversaire, q, reaction) - t
        if r < e:
            e, ou = r, "pas %d" % k
    da = dist(adversaire, arrivee_pt)
    if avec_receveur:
        da = min(da, dist(adversaire, receveur))
    r = reaction + duree_de_course(max(0.0, da - RAYON)) - t_d
    if r < e:
        e, ou = r, "arrivée (%.3f s)" % t_d
    return borner01(1.0 - e / marge), e, ou


def fermeture_jusqu_a_w(porteur, d_point, receveur, adversaire, arrivee=ARRIVEE, marge=MARGE, reaction=REACTION,
                        lecture=None):
    """
    2.2f corrigée le 2026-12-15 (tour 1 : borne W ; tour 2 : points lus au centième) : rend (f, retard e en secondes, où
    e est atteint). e vaut None si « dans ses jambes » (sur [ballon, W]) et +∞ s'il n'y a aucun point lu avant la
    rencontre (f = 0). « lecture » : pas des points lus (None : LECTURE du module ; DT : les seuls Q_k, tour 1).
    Le même calcul sert au retard à la coupe de R104 (retarder_anticiper.py) : un seul exemplaire.
    """
    _k, _t, w, s_w = rencontre(porteur, d_point, receveur, arrivee)
    if dseg(adversaire, porteur, w) <= RAYON_SURPRIS:
        return 1.0, None, "dans ses jambes"
    e, ou = INF, "aucun point avant la rencontre"
    for t, q, k, tau, est_q in points_lus(porteur, d_point, arrivee, lecture):
        if not dist(porteur, q) < s_w:
            break                                                   # les points lus vont dans le sens de la passe
        r = acces(adversaire, q, reaction) - t
        if r < e:
            e, ou = r, ("pas %d" % k if est_q else "pas %d, %.3f s après Q_%d" % (k, tau, k - 1))
    if e == INF:
        return 0.0, INF, ou
    return borner01(1.0 - e / marge), e, ou


def fermeture_nouvelle(porteur, d_point, receveur, adversaire, arrivee=ARRIVEE, marge=MARGE, avec_receveur=True,
                       reaction=REACTION, jusqu_a_d=None, lecture=None):
    """
    La fermeture « au temps » (2.2f). Lecture choisie par « jusqu_a_d », sinon par le réglage du module JUSQU_A_D ;
    pas des points lus par « lecture », sinon LECTURE (sans effet sur la règle codée, qui lit les Q_k).
    """
    if (JUSQU_A_D if jusqu_a_d is None else jusqu_a_d):
        return fermeture_jusqu_a_d(porteur, d_point, receveur, adversaire, arrivee, marge, avec_receveur, reaction)
    return fermeture_jusqu_a_w(porteur, d_point, receveur, adversaire, arrivee, marge, reaction, lecture)


def pression_reception(porteur, d_point, receveur, adversaires_de_champ, arrivee=ARRIVEE, terme=None):
    """
    Point 98 (proposition, 2026-12-15) : pr_X, la pression de R35 lue au receveur. Somme, sur les adversaires de champ,
    de (1 − δ_J / pression.rayon) quand c'est positif, plafonnée à 1, δ_J = min(distance à W, distance au receveur).
    Vaut 0 si le terme n'est pas retenu (« terme » faux, ou réglage du module TERME_DE_RECEPTION faux).
    """
    if not (TERME_DE_RECEPTION if terme is None else terme):
        return 0.0
    _k, _t, w, _s = rencontre(porteur, d_point, receveur, arrivee)
    somme = 0.0
    for a in adversaires_de_champ:
        part = 1.0 - min(dist(a, w), dist(a, receveur)) / PRESSION_RAYON
        if part > 0.0:
            somme += part
    return min(1.0, somme)


# ---------------------------------------------------------------------------------------- R34 à R37 : note

def valeur_a(d):
    part = 0.0 if d > VALEUR_PORTEE else 1.0 - d / VALEUR_PORTEE
    return max(VALEUR_PLANCHER, VALEUR_MAX * part * part)


def note_passe(porteur, d_point, f, pression=0.0, w=1.0, pr=0.0):
    """R37 (corrigée le 15 : « − passe.perte_pression × (pression du porteur + pr_X) ») puis R36."""
    d = dist(porteur, d_point)
    p = max(P_MIN, min(P_MAX, REUSSITE_BASE - PERTE_METRE * d - PERTE_LIGNE * f - PERTE_PRESSION * (pression + pr)))
    v = valeur_a(dist(d_point, (LONGUEUR, 0.0)))
    vadv = valeur_a(dist(d_point, (0.0, 0.0)))
    return p, v * p - w * (1.0 - p) * vadv


def lire_passe(porteur, receveur, adversaires, reactions, regle, pression=0.0, w=1.0):
    """
    Une passe au sol vers un receveur immobile (D = sa position), lue selon « regle » : « D » (codée), « Wq » (15,
    tour 1 : jusqu'à W, seuls Q_k) ou « W » (15, tour 2 : jusqu'à W, points lus au centième).
    Rend un dictionnaire : f, retard du plus fermant, pr, p, note.
    """
    jusqu_a_d = regle == "D"
    lecture = DT if regle == "Wq" else None
    f, e_min = 0.0, INF
    for a, r in zip(adversaires, reactions):
        fj, ej, _ou = fermeture_nouvelle(porteur, receveur, receveur, a, reaction=r, jusqu_a_d=jusqu_a_d, lecture=lecture)
        f = max(f, fj)
        if ej is not None and ej < e_min:
            e_min = ej
    pr = pression_reception(porteur, receveur, receveur, adversaires, terme=not jusqu_a_d)
    p, n = note_passe(porteur, receveur, f, pression, w, pr)
    return {"f": f, "e": e_min, "pr": pr, "p": p, "note": n}


def recaler(porteur, d_point, receveur, pied, normale, cible, regle="D"):
    """
    Dichotomie sur h (distance à la ligne, depuis le point « pied ») pour que la f de la règle « regle » (« D » : celle
    du 13 ; « W » : corrigée, points lus au centième) vaille « cible ».
    """
    def f_de(h):
        b = (pied[0] + h * normale[0], pied[1] + h * normale[1])
        return fermeture_nouvelle(porteur, d_point, receveur, b, jusqu_a_d=(regle == "D"))[0]
    bas, haut = RAYON_SURPRIS + 1e-6, 4.0
    for _ in range(60):
        milieu = (bas + haut) / 2.0
        if f_de(milieu) > cible:
            bas = milieu
        else:
            haut = milieu
    return haut


def texte_e(e):
    if e is None:
        return "dans ses jambes"
    if e == INF:
        return "aucun point avant la rencontre"
    return "%.3f s" % e


# ---------------------------------------------------------------------------------------- le programme

def main():
    a_reporter = []
    print("Tâche 2.2f et sa correction du 2026-12-15 (marge %.2f s, réaction %.1f s, arrivée %.0f m/s)" % (MARGE, REACTION, ARRIVEE))
    print("« D » : 2.2f du 13, codée. « W » : 2.2f corrigée le 15, avec le terme de réception du point 98.")
    print()

    # ---------------------------------------------------------------- 0. ballon et rencontre
    print("0. Vitesse de frappe (doit retrouver les tests de R52 du moteur), temps du ballon, rencontre W")
    for d, attendu in ((10.0, 12.0847), (15.0, 13.7028), (20.0, 15.3819)):
        v = vitesse_de_frappe(d)
        controle("frappe %.0f m" % d, abs(v - attendu) < 5e-4, "%.4f (moteur %.4f)" % (v, attendu))
    for d, t_ecrit in ((10.0, 0.957), (15.0, 1.345), (17.0, 1.488), (19.21, 1.638), (20.0, 1.689)):
        _p, (t_d, _a), w0 = trajectoire((0.0, 0.0), (d, 0.0))
        k, t_w, w, s_w = rencontre((0.0, 0.0), (d, 0.0), (d, 0.0))
        proche("passe de %.2f m : temps du ballon jusqu'à D (s)" % d, t_d, t_ecrit, 0.0006, 3)
        print("    passe de %5.2f m : départ %.3f m/s ; rencontre W au point Q_%s, à %.2f m du passeur, %.2f m devant le receveur, ballon à %.1f s"
              % (d, w0, "?" if k is None else k, s_w, d - s_w, t_w))
        a_reporter.append("passe de %.2f m, receveur immobile au point visé : W à %.2f m devant lui (Q_%s, %.1f s)" % (d, d - s_w, k, t_w))
    k, t_w, w, s_w = rencontre((0.0, 0.0), (19.21, 0.0), (19.21, 0.0))
    proche("passe de 19,21 m (S55) : W devant le receveur (m)", 19.21 - s_w, 3.20, 0.006, 2)
    controle("passe de 19,21 m (S55) : W est le point Q_13, ballon à 1,3 s", k == 13 and abs(t_w - 1.3) < 1e-9)
    # Correction du tour 2 : les points lus contiennent les Q_k (le dixième point de chaque pas).
    for d in (10.0, 19.21, 20.0):
        pts, _a, _w0 = trajectoire((0.0, 0.0), (d, 0.0))
        lus = points_lus((0.0, 0.0), (d, 0.0))
        qs = [p for p in lus if p[4]]
        controle("passe de %.2f m : le dernier point lu de chaque pas est Q_k (%d points lus, %d Q_k)" % (d, len(lus), len(pts)),
                 len(qs) == len(pts) and all(dist(a[1], b[1]) < 1e-9 and abs(a[0] - b[0]) < 1e-9 for a, b in zip(qs, pts)))
    print()

    # ---------------------------------------------------------------- 1. exemple 1, S41
    print("1. Exemple 1 et S41 (A7 (50 ; 0) vers A10 (65 ; 8) et A6 (55 ; 18), B6 en (52,4 ; −1,8), pression 0,25)")
    a7, a10, a6, b6 = (50.0, 0.0), (65.0, 8.0), (55.0, 18.0), (52.4, -1.8)
    f_old = fermeture_ancienne(a7, a10, b6)
    _p, n_old = note_passe(a7, a10, f_old, pression=0.25)
    proche("ancienne règle : f vers A10", f_old, 0.094, 0.001, 3)
    proche("ancienne règle : note vers A10", n_old, 0.0701, 0.0003)
    d13 = lire_passe(a7, a10, [b6], [REACTION], "D", pression=0.25)
    proche("2.2f du 13 : retard de B6 (s)", d13["e"], 1.527, 0.0006, 3)
    proche("2.2f du 13 : note vers A10", d13["note"], 0.0767, 0.0001)
    w15 = lire_passe(a7, a10, [b6], [REACTION], "W", pression=0.25)
    w6 = lire_passe(a7, a6, [b6], [REACTION], "W", pression=0.25)
    print("    correction du 15 : vers A10 retard %s, f = %.4f, pr = %.4f, note %.4f ; vers A6 f = %.4f, pr = %.4f, note %.4f"
          % (texte_e(w15["e"]), w15["f"], w15["pr"], w15["note"], w6["f"], w6["pr"], w6["note"]))
    controle("correction du 15 : f et pr nuls vers A10 et A6 (B6 derrière le passeur, à 15 m et plus des receveurs)",
             w15["f"] == 0.0 and w15["pr"] == 0.0 and w6["f"] == 0.0 and w6["pr"] == 0.0)
    proche("correction du 15 : note vers A10 inchangée", w15["note"], 0.0767, 0.0001)
    proche("correction du 15 : note vers A6 inchangée (exemple 1 : 0,0406)", w6["note"], 0.0406, 0.0002)
    controle("S41 : A10 reste le meilleur choix (A6 0,0406, conduite 0,0370, temporisation 0,0268)", w15["note"] - max(w6["note"], 0.0370, 0.0268) > 0.015)
    print()

    # ---------------------------------------------------------------- 2. S12
    print("2. S12 (A7 (60 ; 0) ; A10 (75 ; 12) ; A11 (75 ; −12) ; B4 recalé le 13 en (66,78 ; −6,90))")
    a7, a10, a11, b4 = (60.0, 0.0), (75.0, 12.0), (75.0, -12.0), (65.72, -8.23)
    f_old = fermeture_ancienne(a7, a11, b4)
    controle("ancienne règle, B4 d'origine : f vers A11 = 0,05", abs(f_old - 0.05) < 0.002)
    lx, ly = a11[0] - a7[0], a11[1] - a7[1]
    l = math.hypot(lx, ly)
    ux, uy = lx / l, ly / l
    s0 = (b4[0] - a7[0]) * ux + (b4[1] - a7[1]) * uy
    pied = (a7[0] + s0 * ux, a7[1] + s0 * uy)
    nx, ny = (b4[0] - pied[0]), (b4[1] - pied[1])
    nl = math.hypot(nx, ny)
    h = recaler(a7, a11, a11, pied, (nx / nl, ny / nl), f_old)
    b4n = (round(pied[0] + h * nx / nl, 2), round(pied[1] + h * ny / nl, 2))
    controle("recalage du 13 retrouvé : B4 en (66,78 ; −6,90)", abs(b4n[0] - 66.78) < 1e-9 and abs(b4n[1] + 6.90) < 1e-9,
             "(calculé (%.2f ; %.2f))" % b4n)
    b4n = (66.78, -6.90)
    for regle in ("D", "Wq"):
        v11 = lire_passe(a7, a11, [b4n], [REACTION], regle)
        v10 = lire_passe(a7, a10, [b4n], [REACTION], regle)
        k, _t, w, _s = rencontre(a7, a11, a11)
        print("    %s : vers A11 f = %.4f (retard %s), pr = %.4f, note %.4f ; vers A10 f = %.4f, pr = %.4f, note %.4f ; W de A11 (%.2f ; %.2f), B4 à %.2f m"
              % (regle, v11["f"], texte_e(v11["e"]), v11["pr"], v11["note"], v10["f"], v10["pr"], v10["note"], w[0], w[1], dist(b4n, w)))
        proche("S12 (%s) : f vers A11" % regle, v11["f"], 0.0448, 0.0005)
        proche("S12 (%s) : note A10" % regle, v10["note"], 0.1119, 0.0001)
        proche("S12 (%s) : note A11" % regle, v11["note"], 0.1084, 0.0001)
        controle("S12 (%s) : f vers A10 nulle, aucun terme de réception" % regle, v10["f"] == 0.0 and v10["pr"] == 0.0 and v11["pr"] == 0.0)
        controle("S12 (%s) : écart A10 − A11 entre 0,002 et 0,018" % regle, 0.002 < v10["note"] - v11["note"] < 0.018,
                 "%.4f" % (v10["note"] - v11["note"]))
    # Correction du tour 2 (points lus au centième) : le retard de B4 baisse (adversaire à 1,15 m de la ligne).
    def chance_a_10(ecart):
        return max(0.0, 0.018 - ecart) ** 2 / (2.0 * 0.018 ** 2)        # formule de la ligne S12 (« à 10 »)
    v11 = lire_passe(a7, a11, [b4n], [REACTION], "W")
    v10 = lire_passe(a7, a10, [b4n], [REACTION], "W")
    ecart13 = v10["note"] - v11["note"]
    print("    W, tour 2, B4 du 13 : vers A11 f = %.4f (retard %s), note %.4f ; vers A10 note %.4f ; écart %.4f ; chance de A11 à 10 : %.3f"
          % (v11["f"], texte_e(v11["e"]), v11["note"], v10["note"], ecart13, chance_a_10(ecart13)))
    proche("S12 (W, tour 2), B4 du 13 : retard de B4 (à la main : 0,258) (s)", v11["e"], 0.258, 0.002, 3)
    proche("S12 (W, tour 2), B4 du 13 : f vers A11 (à la main : 0,139)", v11["f"], 0.139, 0.007, 3)
    controle("S12 (W, tour 2), B4 du 13 : l'attendu « A11 environ 6 graines sur 20 à 10 » tombe (chance sous 0,2)",
             chance_a_10(ecart13) < 0.2, "%.3f" % chance_a_10(ecart13))
    # Recalage, comme le 13 : B4 éloigné de la ligne, au même endroit le long d'elle, jusqu'à retrouver f = 0,05.
    h = recaler(a7, a11, a11, pied, (nx / nl, ny / nl), f_old, regle="W")
    b4w = (round(pied[0] + h * nx / nl, 2), round(pied[1] + h * ny / nl, 2))
    v11 = lire_passe(a7, a11, [b4w], [REACTION], "W")
    v10 = lire_passe(a7, a10, [b4w], [REACTION], "W")
    ecart15 = v10["note"] - v11["note"]
    print("    W, tour 2, B4 recalé en (%.2f ; %.2f), à %.2f m de la ligne : vers A11 f = %.4f (retard %s), pr = %.4f, note %.4f ; "
          "vers A10 f = %.4f, note %.4f ; écart %.4f ; chance de A11 à 10 : %.3f"
          % (b4w[0], b4w[1], dseg(b4w, a7, a11), v11["f"], texte_e(v11["e"]), v11["pr"], v11["note"], v10["f"], v10["note"],
             ecart15, chance_a_10(ecart15)))
    controle("S12 (W, tour 2) : B4 recalé vers (66,76 ; −6,92) (à la main, à 0,02 près)",
             abs(b4w[0] - 66.76) <= 0.02 and abs(b4w[1] + 6.92) <= 0.02, "(calculé (%.2f ; %.2f))" % b4w)
    proche("S12 (W, tour 2), B4 recalé : f vers A11 (0,05 au centimètre près)", v11["f"], 0.05, 0.015, 4)
    controle("S12 (W, tour 2), B4 recalé : f vers A10 nulle, aucun terme de réception",
             v10["f"] == 0.0 and v10["pr"] == 0.0 and v11["pr"] == 0.0)
    controle("S12 (W, tour 2), B4 recalé : écart A10 − A11 entre 0,002 et 0,018", 0.002 < ecart15 < 0.018, "%.4f" % ecart15)
    a_reporter.append("S12 (tour 2) : avec B4 du 13, f vers A11 %.4f, écart %.4f, chance de A11 à 10 : %.3f ; B4 recalé en (%.2f ; %.2f) : "
                      "retard %s, f %.4f, notes A10 %.4f, A11 %.4f, écart %.4f, chance de A11 à 10 : %.3f"
                      % (lire_passe(a7, a11, [b4n], [REACTION], "W")["f"], ecart13, chance_a_10(ecart13), b4w[0], b4w[1],
                         texte_e(v11["e"]), v11["f"], v10["note"], v11["note"], ecart15, chance_a_10(ecart15)))
    print()

    # ---------------------------------------------------------------- 3. S13
    print("3. S13 (A7 (38 ; 0) ; A10 (53 ; 0) ; B4 recalé le 13 en (45,5 ; 1,01))")
    a7, a10, b4 = (38.0, 0.0), (53.0, 0.0), (45.5, 1.01)
    k, _t, w, _s = rencontre(a7, a10, a10)
    print("    rencontre de A10 : (%.2f ; %.2f), point Q_%s ; B4 à %.2f m de W (point 98 : pr nul au-delà de 4 m)" % (w[0], w[1], k, dist(b4, w)))
    a_reporter.append("S13 : W de A10 en (%.2f ; %.2f) ; B4 à %.2f m de W" % (w[0], w[1], dist(b4, w)))
    for regle in ("D", "W"):
        v = lire_passe(a7, a10, [b4], [REACTION], regle)
        _p1, n1 = note_passe(a7, a10, v["f"], w=1.5, pr=v["pr"])
        _p5, n5 = note_passe(a7, a10, v["f"], w=0.5, pr=v["pr"])
        print("    %s : retard %s, f = %.4f, pr = %.4f, p = %.4f ; note cran 1 %.4f, cran 5 %.4f ; temporisation 0,0253"
              % (regle, texte_e(v["e"]), v["f"], v["pr"], v["p"], n1, n5))
        proche("S13 (%s) : f" % regle, v["f"], 0.4270, 0.0005)
        proche("S13 (%s) : p" % regle, v["p"], 0.6465, 0.0003)
        controle("S13 (%s) : pr = 0 (« à confirmer par le programme »)" % regle, v["pr"] == 0.0)
        controle("S13 (%s) : cran 1 sous la temporisation, cran 5 au-dessus" % regle, n1 < 0.0253 < n5)
    print()

    # ---------------------------------------------------------------- 4. tests de 2.2f et ordres de grandeur
    print("4. Tests de 2.2f reposés et ordres de grandeur (repère du passeur en (0 ; 0))")
    porteur = (0.0, 0.0)

    print("  a. Marqueur derrière le receveur d'une passe de 19,21 m vers (15 ; −12), dans le prolongement")
    rec = (15.0, -12.0)
    u = (15.0 / math.hypot(15.0, 12.0), -12.0 / math.hypot(15.0, 12.0))
    prec = None
    for m, pr_ecrit, f13_ecrit in ((1.5, 0.625, 1.0), (2.0, 0.5, 1.0), (3.0, 0.25, 0.7918), (4.0, 0.0, 0.0426), (5.0, 0.0, 0.0), (6.0, 0.0, 0.0)):
        adv = (rec[0] + m * u[0], rec[1] + m * u[1])
        f13 = fermeture_nouvelle(porteur, rec, rec, adv, jusqu_a_d=True)[0]
        f15, e15, ou15 = fermeture_nouvelle(porteur, rec, rec, adv, jusqu_a_d=False)
        pr = pression_reception(porteur, rec, rec, [adv], terme=True)
        print("     marqueur à %.1f m : D : f = %.4f ; W : f = %.4f (retard %s, %s), pr = %.4f, baisse de p par pr %.3f"
              % (m, f13, f15, texte_e(e15), ou15, pr, PERTE_PRESSION * pr))
        proche("marqueur à %.1f m : f du 13 (déjà écrite)" % m, f13, f13_ecrit, 0.0001)
        controle("marqueur à %.1f m : f corrigée = 0" % m, f15 == 0.0)
        proche("marqueur à %.1f m : pr" % m, pr, pr_ecrit, 1e-9, 3)
        if prec is not None:
            controle("test (c) : pr ne monte pas quand le marqueur s'éloigne (%.1f m)" % m, pr <= prec + 1e-12)
        prec = pr

    print("  Test 1 reposé (« receveur marqué ») : porteur (60 ; 0), partenaires (75 ; 12) et (75 ; −12), adversaire 1,5 m derrière (75 ; −12)")
    p0, r1, r2 = (60.0, 0.0), (75.0, 12.0), (75.0, -12.0)
    l2 = math.hypot(15.0, 12.0)
    adv = (r2[0] + 1.5 * 15.0 / l2, r2[1] - 1.5 * 12.0 / l2)
    v1, v2 = lire_passe(p0, r1, [adv], [REACTION], "W"), lire_passe(p0, r2, [adv], [REACTION], "W")
    print("     vers (75 ; 12) : note %.4f ; vers (75 ; −12) : f = %.4f, pr = %.4f, note %.4f" % (v1["note"], v2["f"], v2["pr"], v2["note"]))
    controle("test 1 : f vers le receveur marqué = 0 (et non plus 1)", v2["f"] == 0.0)
    proche("test 1 : baisse de p par le terme de réception", v1["p"] - v2["p"], 0.125, 1e-9, 3)
    controle("test 1 : la passe vers le receveur marqué reste sous l'autre (même choix)", v2["note"] < v1["note"])

    print("  b. Défenseur loin de la ligne : passe de 20 m vers (20 ; 0), adversaire en (10 ; 6)")
    v = lire_passe(porteur, (20.0, 0.0), [(10.0, 6.0)], [REACTION], "W")
    sans = lire_passe(porteur, (20.0, 0.0), [], [], "W")
    controle("test 2 : f = 0, pr = 0, note celle de la scène sans lui", v["f"] == 0.0 and v["pr"] == 0.0 and v["note"] == sans["note"])

    print("  c. Test 3 reposé (« plus courte ») : adversaire au milieu de la ligne, à 1 m d'elle, en amont de W")
    f10, e10, _o = fermeture_nouvelle(porteur, (10.0, 0.0), (10.0, 0.0), (5.0, 1.0), jusqu_a_d=False)
    f20, e20, _o = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (10.0, 1.0), jusqu_a_d=False)
    s10, s20 = rencontre(porteur, (10.0, 0.0), (10.0, 0.0))[3], rencontre(porteur, (20.0, 0.0), (20.0, 0.0))[3]
    print("     10 m, adversaire (5 ; 1) : retard %s, f = %.4f (W à %.2f m) ; 20 m, adversaire (10 ; 1) : retard %s, f = %.4f (W à %.2f m)"
          % (texte_e(e10), f10, s10, texte_e(e20), f20, s20))
    controle("test 3 : l'adversaire est en amont de W dans les deux passes", 5.0 < s10 and 10.0 < s20)
    controle("test 3 : la passe de 10 m est jugée plus sûre", f10 < f20)
    q10 = fermeture_nouvelle(porteur, (10.0, 0.0), (10.0, 0.0), (5.0, 1.0), jusqu_a_d=False, lecture=DT)
    q20 = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (10.0, 1.0), jusqu_a_d=False, lecture=DT)
    print("     (tour 1, seuls Q_k : 10 m retard %s, f = %.4f ; 20 m retard %s, f = %.4f)" % (texte_e(q10[1]), q10[0], texte_e(q20[1]), q20[0]))
    proche("test 3, tour 2 : retard à 10 m (à la main, centième : 0,277 ; au plus juste 0,257) (s)", e10, 0.277, 0.003, 3)
    proche("test 3, tour 2 : f à 10 m (à la main : 0,077)", f10, 0.077, 0.01, 3)
    proche("test 3, tour 2 : f à 20 m (à la main : 1)", f20, 1.0, 1e-9, 3)
    a_reporter.append("test 3 reposé (tour 2, centième) : adversaire au milieu, à 1 m de la ligne : f = %.4f pour 10 m (5 ; 1), retard %s ; "
                      "%.4f pour 20 m (10 ; 1), retard %s" % (f10, texte_e(e10), f20, texte_e(e20)))

    print("  d. Test 4 reposé (« plus rapide ») : 20 m, adversaire (10 ; 1), passe.vitesse_arrivee 9 puis 12")
    f9 = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (10.0, 1.0), arrivee=9.0, jusqu_a_d=False)
    f12 = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (10.0, 1.0), arrivee=12.0, jusqu_a_d=False)
    q12 = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (10.0, 1.0), arrivee=12.0, jusqu_a_d=False, lecture=DT)
    print("     9 m/s : f = %.4f (retard %s, %s) ; 12 m/s : f = %.4f (retard %s, %s) ; départ à 12 m/s : %.3f m/s"
          % (f9[0], texte_e(f9[1]), f9[2], f12[0], texte_e(f12[1]), f12[2], vitesse_de_frappe(20.0, 12.0)))
    print("     (tour 1, seuls Q_k : 9 m/s f = %.4f ; 12 m/s f = %.4f, retard %s)" % (q20[0], q12[0], texte_e(q12[1])))
    controle("test 4 : la passe plus rapide est jugée plus sûre (test de sens (f))", f12[0] < f9[0])
    proche("test 4, tour 2 : f à 9 m/s (bloc du tour 2 : 1)", f9[0], 1.0, 1e-9, 3)
    proche("test 4, tour 2 : retard à 9 m/s (à la main, centième : −0,014) (s)", f9[1], -0.014, 0.003, 3)
    proche("test 4, tour 2 : f à 12 m/s (bloc du tour 2 : ≈ 0,63 ; à la main, centième : ≈ 0,60)", f12[0], 0.60, 0.06, 3)
    a_reporter.append("test 4 reposé (tour 2, centième) : 20 m, adversaire (10 ; 1) : f = %.4f à 9 m/s d'arrivée (retard %s), "
                      "%.4f à 12 m/s (retard %s)" % (f9[0], texte_e(f9[1]), f12[0], texte_e(f12[1])))

    print("  Ordre de grandeur : marqueur à 3 m sur le côté du receveur (passes de 10 et 20 m), à recalculer d'après le bloc du 15")
    for d in (10.0, 20.0):
        fd = fermeture_nouvelle(porteur, (d, 0.0), (d, 0.0), (d, 3.0), jusqu_a_d=True)[0]
        fw, ew, _o = fermeture_nouvelle(porteur, (d, 0.0), (d, 0.0), (d, 3.0), jusqu_a_d=False)
        pr = pression_reception(porteur, (d, 0.0), (d, 0.0), [(d, 3.0)], terme=True)
        print("     %2.0f m : D : f = %.4f ; W : f = %.4f (retard %s), pr = %.4f" % (d, fd, fw, texte_e(ew), pr))
        controle("côté %.0f m : f ne monte pas avec la correction (sens attendu)" % d, fw <= fd + 1e-12)
        controle("côté %.0f m : pr au plus 0,25" % d, pr <= 0.25 + 1e-12)
        a_reporter.append("marqueur à 3 m sur le côté du receveur, passe de %.0f m : f = %.4f (au lieu de %.4f), pr = %.4f" % (d, fw, fd, pr))

    print("  e. Test 5 (« dans ses jambes ») et ordre de grandeur : adversaire à 3 m devant le passeur (passe de 20 m)")
    for h, f_ecrit in ((0.3, 1.0), (0.5, 0.0), (1.0, 0.0), (1.5, 0.0)):
        f = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (3.0, h), jusqu_a_d=False)[0]
        proche("à 3 m devant, %.1f m de la ligne : f inchangée" % h, f, f_ecrit, 1e-9)

    print("  f. Test 6 (« sens ») : adversaire au milieu d'une passe de 20 m, de 0,5 à 6 m de la ligne")
    prec, monte = None, []
    for i in range(0, 23):
        h = 0.5 + 0.25 * i
        f = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (10.0, h), jusqu_a_d=False)[0]
        if prec is not None and f > prec + 1e-12:
            monte.append("%.2f m" % h)
        prec = f
    controle("test 6 : f jamais en hausse en s'éloignant de la ligne", not monte, ", ".join(monte))
    f6 = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (10.0, 6.0), jusqu_a_d=False)[0]
    f2 = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (10.0, 2.0), jusqu_a_d=False)[0]
    controle("ordres de grandeur : à 6 m et à 2 m du milieu d'une passe de 20 m, f = 0 (inchangés)", f6 == 0.0 and f2 == 0.0)

    print("  g. Test 7 remplacé (« marqueur qui suit ») : receveur (20 ; 0), D (22 ; 0), adversaire (20 ; 1,5)")
    fg, eg, oug = fermeture_nouvelle(porteur, (22.0, 0.0), (20.0, 0.0), (20.0, 1.5), jusqu_a_d=False)
    prg = pression_reception(porteur, (22.0, 0.0), (20.0, 0.0), [(20.0, 1.5)], terme=True)
    print("     f = %.4f (retard %s, %s), pr = %.4f" % (fg, texte_e(eg), oug, prg))
    controle("test 7 : f = 0", fg == 0.0)
    proche("test 7 : pr", prg, 0.625, 1e-9, 3)

    print("  h. Test nouveau (« derrière le receveur ») : receveur (20 ; 0) = D, adversaire sur la ligne 1 m derrière, (21 ; 0)")
    f13, e13, ou13 = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (21.0, 0.0), jusqu_a_d=True)
    fh, eh, ouh = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (21.0, 0.0), jusqu_a_d=False)
    print("     D : f = %.4f (%s, %s) ; W : f = %.4f (%s, %s)" % (f13, texte_e(e13), ou13, fh, texte_e(eh), ouh))
    controle("test nouveau : f = 0 depuis le 15", fh == 0.0)
    controle("lecture du texte : avant le 15 il fermait la ligne par la clause « à l'arrivée », PAS par « dans ses jambes » "
             "(il est à 1 m du segment [ballon, D])", f13 == 1.0 and e13 is not None)

    print("  i. Test de sens (b) et vrai changement de « dans ses jambes » : adversaire sur la ligne ENTRE W et D")
    a7, a10 = (40.0, 0.0), (59.21, 0.0)
    k, t_w, w, s_w = rencontre(a7, a10, a10)
    entre = (round((w[0] + a10[0]) / 2.0, 2), 0.0)
    fd, ed, oud = fermeture_nouvelle(a7, a10, a10, entre, jusqu_a_d=True)
    fw, ew, ouw = fermeture_nouvelle(a7, a10, a10, entre, jusqu_a_d=False)
    prw = pression_reception(a7, a10, a10, [entre], terme=True)
    print("     scène de S55, adversaire en (%.2f ; 0) entre W (%.2f ; 0) et A10 : D : f = %.4f (%s) ; W : f = %.4f (retard %s, %s), pr = %.4f"
          % (entre[0], w[0], fd, texte_e(ed), fw, texte_e(ew), ouw, prw))
    controle("avant le 15 : « dans ses jambes » (f = 1)", fd == 1.0 and ed is None)
    fq, eq, _ouq = fermeture_nouvelle(a7, a10, a10, entre, jusqu_a_d=False, lecture=DT)
    controle("tour 1 (seuls Q_k) : il n'est plus « dans ses jambes » ; f = 0 (retard %s)" % texte_e(eq), eq is not None and fq == 0.0)
    # Tour 2 : le point lu juste avant W ((55,91 ; 0), ballon à 1,29 s) est à 1,70 m de lui : il y arrive à temps.
    controle("tour 2 (centième) : il n'est pas « dans ses jambes »", ew is not None)
    proche("tour 2 (centième) : retard au point lu juste avant W (à la main : 0,0007 s) (s)", ew, 0.0007, 0.002, 4)
    proche("tour 2 (centième) : il referme la ligne par ce point (à la main : f 0,998)", fw, 0.998, 0.01, 3)
    print("     test (b), autres places entre W et A10 (tour 2) :")
    for u in (58.0, 58.5, 59.0):
        fu, eu, ouu = fermeture_nouvelle(a7, a10, a10, (u, 0.0), jusqu_a_d=False)
        print("       (%.2f ; 0) : f = %.4f (retard %s, %s)" % (u, fu, texte_e(eu), ouu))
        a_reporter.append("test (b), tour 2 : adversaire sur la ligne en (%.2f ; 0), entre W et A10 : f = %.4f (retard %s)" % (u, fu, texte_e(eu)))
    f59, e59, _o = fermeture_nouvelle(a7, a10, a10, (59.0, 0.0), jusqu_a_d=False)
    controle("test (b), place proposée (59 ; 0), 0,21 m devant A10 : f = 0 (à la main : retard 0,432 s)", f59 == 0.0 and e59 is not None)
    proche("test (b), (59 ; 0) : retard (s)", e59, 0.432, 0.003, 3)
    a_reporter.append("adversaire sur la ligne entre W et le receveur (S55, en (%.2f ; 0)) : f = 1 (13) → %.4f (tour 1) → %.4f (tour 2, retard %s) ; pr = %.4f"
                      % (entre[0], fq, fw, texte_e(ew), prw))
    print()

    # ---------------------------------------------------------------- 5. S55 et S56 : la note de la passe vers A10
    print("5. S55 et S56 : la passe au sol de A7 (40 ; 0) vers A10 (59,21 ; 0) ; seul B5 sur le terrain")
    cas = (("S55, B5 (54 ; 3), anticipation 50", (54.0, 3.0), 0.7, 0.0653, 0.0627),
           ("S55 derriere, B5 (59,21 ; 5), anticipation 50", (59.21, 5.0), 0.7, 0.0653, 0.0653),
           ("S56, B5 (54 ; 1,46), anticipation 0", (54.0, 1.46), 0.8, 0.0377, None),
           ("S56 fort, B5 (54 ; 1,99), anticipation 100", (54.0, 1.99), 0.6, 0.0384, None),
           ("test 4, B5 (54 ; 1,68), anticipation 50", (54.0, 1.68), 0.7, None, None))
    lus = {}
    for nom, b5, reaction, n_d, n_w in cas:
        vd = lire_passe(a7, a10, [b5], [reaction], "D")
        vw = lire_passe(a7, a10, [b5], [reaction], "W")
        lus[nom] = (vd, vw)
        print("    %s : D : retard %s, f = %.4f, note %.4f ; W : retard %s, f = %.4f, pr = %.4f (B5 à %.2f m de W), note %.4f"
              % (nom, texte_e(vd["e"]), vd["f"], vd["note"], texte_e(vw["e"]), vw["f"], vw["pr"], min(dist(b5, w), dist(b5, a10)), vw["note"]))
        if n_d is not None:
            proche("%s : note, règle codée" % nom, vd["note"], n_d, 0.00015)
        if n_w is not None:
            proche("%s : note, correction du 15" % nom, vw["note"], n_w, 0.00015)
        a_reporter.append("%s : D : retard %s, note %.4f ; W : retard %s, pr %.4f, note %.4f" % (nom, texte_e(vd["e"]), vd["note"], texte_e(vw["e"]), vw["pr"], vw["note"]))
    vd, vw = lus["S55, B5 (54 ; 3), anticipation 50"]
    wq = lire_passe(a7, a10, [(54.0, 3.0)], [0.7], "Wq")
    proche("S55 : retard de B5, règle codée et tour 1 (s)", wq["e"], 0.540, 0.001, 3)
    controle("S55 : tour 1, le meilleur point de B5 est en amont de W (même retard que la règle codée)", abs(wq["e"] - vd["e"]) < 1e-9)
    proche("S55 : retard de B5, tour 2 (à la main : 0,536, entre Q_12 et Q_13, vers (55,41 ; 0)) (s)", vw["e"], 0.536, 0.0015, 3)
    controle("S55 : tour 2, f = 0 (retard au-dessus de la marge)", vw["f"] == 0.0)
    proche("S55 : pr (B5 à 3,61 m de W)", vw["pr"], 0.097, 0.003, 3)
    proche("S55 : avance de la passe sur la conduite dans l'axe (0,0402)", vw["note"] - 0.0402, 0.0225, 0.00015)
    vd, vw = lus["S55 derriere, B5 (59,21 ; 5), anticipation 50"]
    proche("S55 derriere : retard du 13 (s)", vd["e"], 0.477, 0.001, 3)
    wq = lire_passe(a7, a10, [(59.21, 5.0)], [0.7], "Wq")
    proche("S55 derriere : tour 1, retard = retard à la coupe du 14 (s)", wq["e"], 1.163, 0.0015, 3)
    proche("S55 derriere : tour 2, retard au point lu juste avant W (à la main : 0,990, point (55,91 ; 0), ballon à 1,29 s) (s)", vw["e"], 0.990, 0.005, 3)
    controle("S55 derriere : f = 0 et pr = 0 (B5 à 5 m de A10)", vw["f"] == 0.0 and vw["pr"] == 0.0)
    vd, vw = lus["S56, B5 (54 ; 1,46), anticipation 0"]
    proche("S56 : retard de B5 au centimètre, règle codée (moteur du 14 : 0,180) (s)", vd["e"], 0.180, 0.0015, 3)
    proche("S56 : f, règle codée", vd["f"], 0.40, 0.005, 3)
    proche("S56 : retard de B5, tour 2 (à la main : 0,1625, point lu (54,27 ; 0), ballon à 1,13 s) (s)", vw["e"], 0.1625, 0.0015, 4)
    proche("S56 : f, tour 2 (à la main : 0,458)", vw["f"], 0.458, 0.005, 3)
    proche("S56 : pr (B5 à 2,49 m de W)", vw["pr"], 0.3786, 0.0005, 4)
    proche("S56 : note de la passe, tour 2 (à la main : 0,0233 ; tour 1 : 0,0273)", vw["note"], 0.0233, 0.0003, 4)
    controle("S56, corrigée : passe sous la temporisation (0,0295) et la conduite dans l'axe (0,0402)", vw["note"] < 0.0295 < 0.0402)
    vd, vw = lus["S56 fort, B5 (54 ; 1,99), anticipation 100"]
    proche("S56 fort : retard de B5, tour 2 (à la main : 0,173) (s)", vw["e"], 0.173, 0.0015, 3)
    proche("S56 fort : note de la passe, tour 2 (à la main : 0,0280 ; tour 1 : 0,0304)", vw["note"], 0.0280, 0.0004, 4)
    print()

    # ---------------------------------------------------------------- 6. variante de S20
    print("6. Variante de S20 (A7 (55 ; 0), pression 0,75 ; A4 (43 ; 0) ; B4 figé en (56 ; 0)) : passe en retrait vers A4")
    for regle in ("D", "W"):
        v = lire_passe((55.0, 0.0), (43.0, 0.0), [(56.0, 0.0)], [REACTION], regle, pression=0.75)
        print("    %s : f = %.4f, pr = %.4f, p = %.4f, note %.4f" % (regle, v["f"], v["pr"], v["p"], v["note"]))
        proche("variante S20 (%s) : p" % regle, v["p"], 0.728, 1e-9, 3)
        proche("variante S20 (%s) : note (au-dessus des conduites de côté, −0,0196)" % regle, v["note"], 0.0050, 0.0001)
    print()

    print("7. Hors de ce programme : S43 (lancer defense.py, qui lit ce fichier), S55 et S56 jouées (retarder_anticiper.py), "
          "S23, S14, S28 (scènes du moteur : tâche de code)")
    print()

    # ---------------------------------------------------------------- 8. tests de sens (e) et (g) du tour 2
    print("8. Correction du tour 2 : tests de sens (e) (le retard lu au centième n'est jamais plus grand qu'aux seuls Q_k) et (g)")
    print("   (au millième au lieu du centième, le retard bouge de moins de 0,005 s). Retards lus jusqu'à W, en secondes.")
    print("   %-44s | %8s | %8s | %8s | %8s | %s" % ("cas", "Q_k", "0,01 s", "0,001 s", "0,0001 s", "f au centième / au millième"))
    cas_g = (("S55, B5 (54 ; 3), réaction 0,7", (40.0, 0.0), (59.21, 0.0), (54.0, 3.0), 0.7, 9.0, True),
             ("S56, B5 (54 ; 1,46), réaction 0,8", (40.0, 0.0), (59.21, 0.0), (54.0, 1.46), 0.8, 9.0, True),
             ("test 3, 10 m, adversaire (5 ; 1)", (0.0, 0.0), (10.0, 0.0), (5.0, 1.0), 0.7, 9.0, True),
             ("tests 3 et 4, 20 m, (10 ; 1), 9 m/s", (0.0, 0.0), (20.0, 0.0), (10.0, 1.0), 0.7, 9.0, True),
             ("test 4, 20 m, (10 ; 1), 12 m/s", (0.0, 0.0), (20.0, 0.0), (10.0, 1.0), 0.7, 12.0, True),
             ("S12, B4 du 13 (66,78 ; −6,90)", (60.0, 0.0), (75.0, -12.0), (66.78, -6.90), 0.7, 9.0, False),
             ("S13, B4 (45,5 ; 1,01)", (38.0, 0.0), (53.0, 0.0), (45.5, 1.01), 0.7, 9.0, False),
             ("S56 fort, B5 (54 ; 1,99), réaction 0,6", (40.0, 0.0), (59.21, 0.0), (54.0, 1.99), 0.6, 9.0, False))
    for nom, por, rec, adv, reac, arr, du_test in cas_g:
        lus = {}
        for pas in (DT, 0.01, 0.001, 0.0001):
            lus[pas] = fermeture_nouvelle(por, rec, rec, adv, arrivee=arr, reaction=reac, jusqu_a_d=False, lecture=pas)
        print("   %-44s | %8.4f | %8.4f | %8.4f | %8.4f | %.4f / %.4f"
              % (nom, lus[DT][1], lus[0.01][1], lus[0.001][1], lus[0.0001][1], lus[0.01][0], lus[0.001][0]))
        controle("test (e), %s : retard au centième ≤ retard aux Q_k" % nom, lus[0.01][1] <= lus[DT][1] + 1e-12)
        ecart_g = abs(lus[0.01][1] - lus[0.001][1])
        if du_test:
            tol = 0.02 if nom.startswith("test") else 0.005  # adversaire exactement à controle.rayon : pointe, tolérance 0,02 s (CEO, 2026-12-15)
            controle("test (g), %s : centième et millième à moins de %s s" % (nom, ("%.3f" % tol).replace(".", ",")), ecart_g < tol, "(écart %.4f s)" % ecart_g)
        a_reporter.append("tour 2, %s : retard aux Q_k %.4f s, au centième %.4f s, au millième %.4f s, au dix-millième %.4f s ; f au centième %.4f"
                          % (nom, lus[DT][1], lus[0.01][1], lus[0.001][1], lus[0.0001][1], lus[0.01][0]))
    print("   À LIRE : à la main, (g) tombe pour les tests 3 et 4 : l'adversaire y est à controle.rayon (1 m) de la ligne ; sa course")
    print("   croît alors comme |écart| / 2, en pointe, et le meilleur point lu peut manquer la pointe de 0,005 s de ballon, soit")
    print("   jusqu'à 0,03 s de retard. S55 et S56 (adversaire plus loin, minimum arrondi) tiennent. Rendre à design-tactique.")
    print()

    if ECARTS == 0:
        print("RÉSULTAT : aucun écart.")
    else:
        print("RÉSULTAT : %d ÉCART(S). Ne rien reporter avant d'avoir compris les lignes ÉCART ci-dessus." % ECARTS)
    print()
    print("VALEURS À REPORTER dans specs/moteur-de-match/01-etapes-1-2.md (sous R38, « Correction du 2026-12-15 ») :")
    for ligne in a_reporter:
        print("  - " + ligne)
    return 0 if ECARTS == 0 else 1


if __name__ == "__main__":
    sys.exit(main())
