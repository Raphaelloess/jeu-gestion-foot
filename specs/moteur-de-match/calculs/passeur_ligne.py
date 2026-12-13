#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Tâche 2.2f : le passeur lit la ligne au temps (specs/moteur-de-match/01-etapes-1-2.md, sous R38,
« La ligne lue au temps »). Calcul pas par pas (0,1 s) de la fermeture f d'une ligne de passe au sol :
ancienne règle (distance au segment, « passe.couloir_ouvert ») et nouvelle règle (temps d'accès de chaque
adversaire, R57, comparé au temps du ballon, R12 et R52, avec « passe.marge_ligne »).

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/passeur_ligne.py

Python 3.8 ou plus, sans bibliothèque à installer, sans autre fichier.

Ce qu'on doit voir à la fin : « RÉSULTAT : aucun écart », puis le bloc « VALEURS À REPORTER ».
Les contrôles CONFORME / ÉCART portent sur trois choses : (1) l'ancienne règle retrouve les nombres déjà
écrits dans la spécification (exemple 1, S12, S13) ; (2) la vitesse de frappe retrouve celle du moteur
(tests de R52) ; (3) la nouvelle règle a le sens voulu (tests de sens). Les valeurs nouvelles ne sont
comparées à rien : ce sont elles qu'il faut reporter.

ÉTAT AU 2026-12-13, À LIRE : écrit par design-technique, qui n'a aucun outil pour exécuter un programme.
IL N'A JAMAIS ÉTÉ LANCÉ. En cas de désaccord avec la spécification, le programme fait foi.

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
MARGE = 0.3                                      # passe.marge_ligne (NOUVELLE, sans source, point 45)
COULOIR = 3.0                                    # passe.couloir_ouvert (ancienne règle)
REUSSITE_BASE, PERTE_METRE, PERTE_LIGNE, PERTE_PRESSION = 0.95, 0.006, 0.5, 0.2
P_MIN, P_MAX = 0.05, 0.95
VALEUR_MAX, VALEUR_PORTEE, VALEUR_PLANCHER = 0.3, 100.0, 0.005
LONGUEUR = 105.0
PRESSION_RAYON = 4.0

ECARTS = 0


def controle(nom, ok, detail=""):
    global ECARTS
    if not ok:
        ECARTS += 1
    print("  %-9s %s %s" % ("CONFORME" if ok else "ÉCART", nom, detail))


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


# ---------------------------------------------------------------------------------------- R57 : temps d'accès

def duree_de_course(x, a=ACCELERATION, m=VITESSE):
    if x <= 0.0:
        return 0.0
    lancement = m * m / (2.0 * a)
    return math.sqrt(2.0 * x / a) if x <= lancement else m / a + (x - lancement) / m


def acces(joueur, point, reaction=REACTION):
    return reaction + duree_de_course(max(0.0, dist(joueur, point) - RAYON))


# ---------------------------------------------------------------------------------------- les deux fermetures

def fermeture_ancienne(porteur, d_point, adversaire):
    return borner01(1.0 - dseg(adversaire, porteur, d_point) / COULOIR)


def fermeture_nouvelle(porteur, d_point, receveur, adversaire, arrivee=ARRIVEE, marge=MARGE, avec_receveur=True):
    """Rend (f, retard e en secondes ou None si « dans ses jambes », point où e est atteint)."""
    if dseg(adversaire, porteur, d_point) <= RAYON_SURPRIS:
        return 1.0, None, "dans ses jambes"
    points, (t_d, arrivee_pt), _w0 = trajectoire(porteur, d_point, arrivee)
    e, ou = float("inf"), None
    for k, (t, q) in enumerate(points, start=1):
        r = acces(adversaire, q) - t
        if r < e:
            e, ou = r, "pas %d" % k
    da = dist(adversaire, arrivee_pt)
    if avec_receveur:
        da = min(da, dist(adversaire, receveur))
    r = REACTION + duree_de_course(max(0.0, da - RAYON)) - t_d
    if r < e:
        e, ou = r, "arrivée (%.3f s)" % t_d
    return borner01(1.0 - e / marge), e, ou


# ---------------------------------------------------------------------------------------- R34 à R37 : note

def valeur_a(d):
    part = 0.0 if d > VALEUR_PORTEE else 1.0 - d / VALEUR_PORTEE
    return max(VALEUR_PLANCHER, VALEUR_MAX * part * part)


def note_passe(porteur, d_point, f, pression=0.0, w=1.0):
    d = dist(porteur, d_point)
    p = max(P_MIN, min(P_MAX, REUSSITE_BASE - PERTE_METRE * d - PERTE_LIGNE * f - PERTE_PRESSION * pression))
    v = valeur_a(dist(d_point, (LONGUEUR, 0.0)))
    vadv = valeur_a(dist(d_point, (0.0, 0.0)))
    return p, v * p - w * (1.0 - p) * vadv


def recaler(porteur, d_point, receveur, pied, normale, cible):
    """Dichotomie sur h (distance à la ligne, depuis le point « pied ») pour que la nouvelle f vaille « cible »."""
    def f_de(h):
        b = (pied[0] + h * normale[0], pied[1] + h * normale[1])
        return fermeture_nouvelle(porteur, d_point, receveur, b)[0]
    bas, haut = RAYON_SURPRIS + 1e-6, 4.0
    for _ in range(60):
        milieu = (bas + haut) / 2.0
        if f_de(milieu) > cible:
            bas = milieu
        else:
            haut = milieu
    return haut


def main():
    a_reporter = []
    print("Tâche 2.2f : le passeur lit la ligne au temps (marge %.2f s, réaction %.1f s, arrivée %.0f m/s)" % (MARGE, REACTION, ARRIVEE))
    print()

    print("0. Vitesse de frappe (doit retrouver les tests de R52 du moteur)")
    for d, attendu in ((10.0, 12.0847), (15.0, 13.7028), (20.0, 15.3819)):
        v = vitesse_de_frappe(d)
        controle("frappe %.0f m" % d, abs(v - attendu) < 5e-4, "%.4f (moteur %.4f)" % (v, attendu))
    for d in (10.0, 15.0, 17.0, 19.21, 20.0):
        _p, (t_d, _a), w0 = trajectoire((0.0, 0.0), (d, 0.0))
        print("    passe de %5.2f m : départ %.3f m/s, arrivée à D après %.3f s" % (d, w0, t_d))
        a_reporter.append("temps du ballon jusqu'à D, passe de %.2f m : %.3f s" % (d, t_d))
    print()

    # ---------------------------------------------------------------- exemple 1
    print("1. Exemple 1 (A7 (50 ; 0) vers A10 (65 ; 8), B6 en (52,4 ; −1,8), pression 0,25)")
    a7, a10, b6 = (50.0, 0.0), (65.0, 8.0), (52.4, -1.8)
    f_old = fermeture_ancienne(a7, a10, b6)
    p_old, n_old = note_passe(a7, a10, f_old, pression=0.25)
    controle("f ancienne", abs(f_old - 0.094) < 0.001, "%.4f (spec 0,094)" % f_old)
    controle("note ancienne", abs(n_old - 0.0701) < 0.0003, "%.4f (spec 0,0701)" % n_old)
    f_new, e, ou = fermeture_nouvelle(a7, a10, a10, b6)
    p_new, n_new = note_passe(a7, a10, f_new, pression=0.25)
    print("    nouvelle : retard %.3f s (%s), f = %.4f, p = %.4f, note = %.4f" % (e, ou, f_new, p_new, n_new))
    controle("A10 reste le meilleur choix (A6 0,0406, conduite 0,0370, temporisation 0,0268)", n_new - 0.0406 > 0.015)
    a_reporter.append("exemple 1 : retard de B6 %.3f s, f = %.4f, p = %.4f, note de la passe vers A10 = %.4f" % (e, f_new, p_new, n_new))
    print()

    # ---------------------------------------------------------------- S12
    print("2. S12 (A7 (60 ; 0) ; A10 (75 ; 12) ; A11 (75 ; −12) ; B4 (65,72 ; −8,23))")
    a7, a10, a11, b4 = (60.0, 0.0), (75.0, 12.0), (75.0, -12.0), (65.72, -8.23)
    f_old = fermeture_ancienne(a7, a11, b4)
    controle("f ancienne vers A11", abs(f_old - 0.05) < 0.002, "%.4f (spec 0,05)" % f_old)
    f_new, e, ou = fermeture_nouvelle(a7, a11, a11, b4)
    print("    B4 d'origine, nouvelle règle : retard %.3f s (%s), f = %.4f : la ligne est %s" % (e, ou, f_new, "ouverte" if f_new == 0 else "en partie fermée"))
    lx, ly = a11[0] - a7[0], a11[1] - a7[1]
    l = math.hypot(lx, ly)
    ux, uy = lx / l, ly / l
    s0 = (b4[0] - a7[0]) * ux + (b4[1] - a7[1]) * uy
    pied = (a7[0] + s0 * ux, a7[1] + s0 * uy)
    nx, ny = (b4[0] - pied[0]), (b4[1] - pied[1])
    nl = math.hypot(nx, ny)
    h = recaler(a7, a11, a11, pied, (nx / nl, ny / nl), f_old)
    b4n = (round(pied[0] + h * nx / nl, 2), round(pied[1] + h * ny / nl, 2))
    f_r, e_r, ou_r = fermeture_nouvelle(a7, a11, a11, b4n)
    f_a10, _e, _o = fermeture_nouvelle(a7, a10, a10, b4n)
    _p10, n10 = note_passe(a7, a10, f_a10)
    _p11, n11 = note_passe(a7, a11, f_r)
    pression = max(0.0, 1.0 - dist(b4n, a7) / PRESSION_RAYON)
    print("    B4 recalé en (%.2f ; %.2f), à %.2f m de la ligne : f vers A11 = %.4f (retard %.3f s, %s), f vers A10 = %.4f" % (b4n[0], b4n[1], h, f_r, e_r, ou_r, f_a10))
    print("    notes : A10 %.4f, A11 %.4f, écart %.4f ; pression de B4 sur A7 %.3f" % (n10, n11, n10 - n11, pression))
    controle("S12 recalé : f vers A10 nulle", f_a10 == 0.0)
    controle("S12 recalé : aucune pression sur A7", pression == 0.0)
    controle("S12 recalé : écart au-dessus de 0,002 (bruit à 90) et sous 0,018 (bruit à 10)", 0.002 < n10 - n11 < 0.018, "%.4f" % (n10 - n11))
    a_reporter.append("S12 : B4 recalé en (%.2f ; %.2f) ; f vers A11 = %.4f ; notes A10 %.4f, A11 %.4f" % (b4n[0], b4n[1], f_r, n10, n11))
    print()

    # ---------------------------------------------------------------- S13
    print("3. S13 (A7 (38 ; 0) ; A10 (53 ; 0) ; B4 (45,5 ; 1,8))")
    a7, a10, b4 = (38.0, 0.0), (53.0, 0.0), (45.5, 1.8)
    f_old = fermeture_ancienne(a7, a10, b4)
    controle("f ancienne", abs(f_old - 0.4) < 0.001, "%.4f (spec 0,4)" % f_old)
    f_new, e, ou = fermeture_nouvelle(a7, a10, a10, b4)
    print("    B4 d'origine, nouvelle règle : retard %.3f s (%s), f = %.4f" % (e, ou, f_new))
    h = recaler(a7, a10, a10, (45.5, 0.0), (0.0, 1.0), f_old)
    b4n = (45.5, round(h, 2))
    f_r, e_r, ou_r = fermeture_nouvelle(a7, a10, a10, b4n)
    p, n1 = note_passe(a7, a10, f_r, w=1.5)
    _p, n5 = note_passe(a7, a10, f_r, w=0.5)
    print("    B4 recalé en (45,5 ; %.2f) : f = %.4f (retard %.3f s, %s), p = %.4f ; note cran 1 %.4f, cran 5 %.4f ; temporisation 0,0253" % (b4n[1], f_r, e_r, ou_r, p, n1, n5))
    controle("S13 recalé : cran 1 sous la temporisation, cran 5 au-dessus", n1 < 0.0253 < n5)
    a_reporter.append("S13 : B4 recalé en (45,5 ; %.2f) ; f = %.4f ; p = %.4f ; notes cran 1 %.4f, cran 5 %.4f" % (b4n[1], f_r, p, n1, n5))
    print()

    # ---------------------------------------------------------------- tests de sens
    print("4. Tests de sens (repère du passeur en (0 ; 0))")
    porteur = (0.0, 0.0)

    print("  a. Receveur marqué : passe de 19,21 m vers (15 ; −12), marqueur derrière le receveur, dans le prolongement")
    rec = (15.0, -12.0)
    u = (15.0 / 19.209, -12.0 / 19.209)
    prec = None
    for m in (1.5, 2.0, 3.0, 4.0, 5.0, 6.0):
        adv = (rec[0] + m * u[0], rec[1] + m * u[1])
        f, e, ou = fermeture_nouvelle(porteur, rec, rec, adv)
        print("     marqueur à %.1f m : retard %.3f s (%s), f = %.4f ; ancienne f = %.4f" % (m, e, ou, f, fermeture_ancienne(porteur, rec, adv)))
        if prec is not None:
            controle("f ne monte pas quand le marqueur s'éloigne (%.1f m)" % m, f <= prec + 1e-12)
        prec = f
        a_reporter.append("marqueur à %.1f m derrière le receveur (19,21 m) : f = %.4f" % (m, f))
    f15 = fermeture_nouvelle(porteur, rec, rec, (rec[0] + 1.5 * u[0], rec[1] + 1.5 * u[1]))[0]
    controle("marqueur à 1,5 m : ligne fermée (f = 1)", f15 == 1.0)

    print("  b. Défenseur loin de la ligne : passe de 20 m vers (20 ; 0), adversaire en (10 ; 6)")
    f, e, ou = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (10.0, 6.0))
    print("     retard %.3f s (%s), f = %.4f" % (e, ou, f))
    controle("défenseur à 6 m de la ligne : f = 0", f == 0.0)

    print("  c. Passe plus courte : marqueur à 3 m sur le côté du receveur")
    f10 = fermeture_nouvelle(porteur, (10.0, 0.0), (10.0, 0.0), (10.0, 3.0))
    f20 = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (20.0, 3.0))
    print("     10 m : retard %.3f s, f = %.4f ; 20 m : retard %.3f s, f = %.4f" % (f10[1], f10[0], f20[1], f20[0]))
    controle("la passe de 10 m est jugée plus sûre", f10[0] < f20[0])
    a_reporter.append("marqueur à 3 m sur le côté : f = %.4f pour 10 m, %.4f pour 20 m" % (f10[0], f20[0]))

    print("  d. Passe plus rapide : 20 m, marqueur en (20 ; 3), passe.vitesse_arrivee 9 puis 12")
    f9 = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (20.0, 3.0), arrivee=9.0)
    f12 = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (20.0, 3.0), arrivee=12.0)
    print("     9 m/s : f = %.4f (retard %.3f s) ; 12 m/s : f = %.4f (retard %.3f s)" % (f9[0], f9[1], f12[0], f12[1]))
    controle("la passe plus rapide est jugée plus sûre", f12[0] < f9[0])
    a_reporter.append("20 m, marqueur à 3 m : f = %.4f à 9 m/s d'arrivée, %.4f à 12 m/s" % (f9[0], f12[0]))

    print("  e. Adversaire tout près du passeur, à 3 m devant, à côté de la ligne (passe de 20 m)")
    for h in (0.3, 0.5, 1.0, 1.5):
        f, e, ou = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (3.0, h))
        print("     à %.1f m de la ligne : f = %.4f (%s) ; ancienne f = %.4f" % (h, f, ou if e is None else "retard %.3f s, %s" % (e, ou), fermeture_ancienne(porteur, (20.0, 0.0), (3.0, h))))
        a_reporter.append("adversaire à 3 m devant, %.1f m de la ligne : f = %.4f" % (h, f))
    controle("à 0,3 m de la ligne : f = 1 (dans ses jambes)", fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (3.0, 0.3))[0] == 1.0)

    print("  f. Adversaire au milieu d'une passe de 20 m, de plus en plus loin de la ligne")
    prec, monte = None, []
    for i in range(0, 23):
        h = 0.5 + 0.25 * i
        f, e, ou = fermeture_nouvelle(porteur, (20.0, 0.0), (20.0, 0.0), (10.0, h))
        print("     %.2f m : f = %.4f (retard %.3f s, %s) ; ancienne %.4f" % (h, f, e, ou, fermeture_ancienne(porteur, (20.0, 0.0), (10.0, h))))
        if prec is not None and f > prec + 1e-12:
            monte.append("%.2f m" % h)
        prec = f
    controle("table f : jamais en hausse en s'éloignant de la ligne", not monte, ", ".join(monte))

    print("  g. Marqueur qui suit un receveur en mouvement : receveur en (20 ; 0), D en (22 ; 0), marqueur en (20 ; 1,5)")
    avec = fermeture_nouvelle(porteur, (22.0, 0.0), (20.0, 0.0), (20.0, 1.5))
    sans = fermeture_nouvelle(porteur, (22.0, 0.0), (20.0, 0.0), (20.0, 1.5), avec_receveur=False)
    print("     distance au receveur comptée : f = %.4f ; distance à D seule : f = %.4f" % (avec[0], sans[0]))
    controle("le marqueur proche du receveur ferme au moins autant", avec[0] >= sans[0])
    print()

    if ECARTS == 0:
        print("RÉSULTAT : aucun écart.")
    else:
        print("RÉSULTAT : %d ÉCART(S). Ne rien reporter avant d'avoir compris les lignes ÉCART ci-dessus." % ECARTS)
    print()
    print("VALEURS À REPORTER dans specs/moteur-de-match/01-etapes-1-2.md (sous R38, « La ligne lue au temps ») :")
    for ligne in a_reporter:
        print("  - " + ligne)
    return 0 if ECARTS == 0 else 1


if __name__ == "__main__":
    sys.exit(main())
