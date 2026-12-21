#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Chantier 3 : la valeur du jeu du porteur (R140 à R148). Calcul des notes du porteur dans les situations S88 à S94 de
specs/moteur-de-match/06-chantier-3-valeur-du-jeu.md, avec leurs variantes, et le coût en appels à ChanceDuTir.

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/valeur_du_jeu.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise, dans ce dossier :
- tir_et_gardien.py : ChanceDuTir (R133, grille 14 × 14, poids entiers), R131, R132, R135, la cible du gardien (R136, R137) ;
- passeur_ligne.py : la trajectoire prévue d'une passe au sol, la rencontre W (R104), les points lus de 2.2f, pr_X (point 98).

ÉTAT : écrit le 2026-12-21 par design-technique, qui n'a aucun outil pour lancer un programme. JAMAIS LANCÉ. Le premier
lancement par le CEO est le vrai contrôle. Ce qu'on doit voir à la fin : « RÉSULTAT : aucun écart ». Les lignes
« À REPORTER » ne sont pas contrôlées : ce sont les nombres à recopier dans la spécification. S'il affiche des écarts,
le programme fait foi, sauf erreur de programme : c'est la ligne de la spécification (ou la scène) qui est à corriger.

LECTURES RETENUES (relecture technique en tête de la spécification, points P1 à P9) :
- temps d'accès « de 2.2f » : réaction puis course R7 départ arrêté, sur la distance MOINS controle.rayon (1 m), pour le
  choix du presseur d'une passe et pour la course libre ; le presseur rejoint K_P lui-même (sans le 1 m) ;
- course libre (R142) : le presseur part de sa position de la photo, avec sa réaction et sa vitesse projetée sur la
  direction de X_k ; les autres avec leur réaction de R57 (texte). La variante « réaction nulle quand le porteur garde le
  ballon » (P3) est calculée à part, en fin de programme, sans contrôle ;
- Π : le gardien va vers sa cible « tenir » (R136, R137) seulement (P5) ;
- R144 : sur Φ, la pression du porteur, les fermetures, la réception et Π sont lus sur Φ (P8) ;
- R146, 2 : un seul bornage, bornerP(brut de R43 − passe.perte_pression × pression) (P6) ;
- chantier 2 allumé en entier (R131 à R139), gardiens de taille 180 et réflexes 50, pied droit, pied_faible 50.

Repère : (u ; v) de l'équipe A, qui attaque vers u = 105 ; centre du but adverse G = (105 ; 0).
"""

import copy
import math
import os
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
if ICI not in sys.path:
    sys.path.insert(0, ICI)

import tir_et_gardien as tg  # noqa: E402
import passeur_ligne as pl  # noqa: E402

INF = float("inf")
L, LARGEUR = 105.0, 68.0
G = (L, 0.0)
DT = 0.1
DELTA = 5 * DT                       # decision.periode × 0,1 s
CONTROLE_DELAI = 2                   # pas
RAYON_CONTROLE = 1.0                 # controle.rayon

# --- valeurs de réglage (01-etapes-1-2.md, tableau ; 06-chantier-3, section 3)
VALEUR_MAX, VALEUR_PORTEE, VALEUR_PLANCHER = 0.3, 100.0, 0.005
MENACE_MAX = 0.0625                  # menace.max
POINTS_DE_TIR = 3                    # menace.points_de_tir
DISTANCE_ARRET = 11.0                # course.distance_arret
ECHELLE = MENACE_MAX / VALEUR_MAX    # e (calculée)
P_MIN, P_MAX = 0.05, 0.95
PRESSION_RAYON = 4.0
DIST_CADRAGE = 2.0                   # defense.distance_cadrage
POIDS_RISQUE = 1.0
BRUIT, BRUIT_PRESSION = 0.01, 0.02
VISION_PLANCHER, VISION_ETENDUE, OPTIONS_PLANCHER, OPTIONS_ETENDUE = 15.0, 50.0, 2, 8
PASSE_BASE, PERTE_METRE, PERTE_LIGNE, PERTE_PRESSION, VITESSE_ESTIMEE = 0.95, 0.006, 0.5, 0.2, 13.0
LOBEE_MIN, LOBEE_BASE, LOBEE_METRE, LOBEE_RECEPTION, RAYON_RECEPTION, LOBEE_VITESSE = 20.0, 0.80, 0.005, 0.4, 5.0, 15.0
TIR_DISTANCE_MAX, TIR_VALEUR, TIR_COUT_ECHEC = 35.0, 1.0, 0.05
CENTRE_LARGEUR, CENTRE_HAUTEUR, CENTRE_DISTANCE_BUT = 20.0, 80.0, 9.0
CENTRE_BASE, CENTRE_PARTENAIRE, CENTRE_ADVERSAIRE, CENTRE_RAYON = 0.30, 0.15, 0.05, 8.0
CONDUITE_DISTANCE, CONDUITE_ANGLE, CONDUITE_FERMETURE, CONDUITE_PRESSION, ESPACE_LIBRE = 5.0, 45.0, 0.6, 0.3, 4.0
PART_VITESSE_CONDUITE = 0.8
TEMPO_PERTE = 1.0
DRIBBLE_DISTANCE, DRIBBLE_ANGLE, DRIBBLE_GAGNEE, DRIBBLE_BASE, DRIBBLE_POIDS = 2.0, 90.0, 4.0, 0.45, 0.6
DUEL_BASE, DUEL_ATTRIBUTS, DUEL_ANGLE, ANGLE_FACE, ANGLE_DOS = 0.5, 0.6, 0.15, 60.0, 120.0
DUEL_VITESSE, ECART_VITESSE, VITESSE_DIRECTION = 0.10, 4.0, 0.5
LECTURE_ECART_EVIDENT, LECTURE_BRUIT = 0.02, 0.02

TOUT = frozenset(range(140, 149))
UNITE_SEULE = frozenset([140])
AUCUNE = frozenset()

# Variante de lecture P3 (fin du programme seulement) : réaction nulle des « autres » quand le porteur garde le ballon.
REACTION_GARDE_NULLE = [False]
# w d'une passe (R36) : decision.poids_risque × (1 − s(risque_passe) × decision.part_risque) ; cran 3 : 1 ; cran 5 : 0,5.
W_PASSE = [POIDS_RISQUE]

ECARTS = 0
COMPTE = {"qtir": 0, "tir81": 0, "qtir_adv": 0}


# ---------------------------------------------------------------------------------------- outils

def fr(x, d=4):
    if x is None:
        return "rien"
    if x == INF:
        return "+inf"
    if x == -INF:
        return "-inf"
    return ("%.*f" % (d, x)).replace(".", ",")


def controle(nom, calcule, ecrit, marge, d=4):
    global ECARTS
    bon = calcule is not None and abs(calcule - ecrit) <= marge
    if not bon:
        ECARTS += 1
    print("  %s  %s : calculé %s, écrit %s (à %s près)" % ("CONFORME" if bon else "ÉCART   ", nom, fr(calcule, d), fr(ecrit, d), fr(marge, d)))


def controle_vrai(nom, condition):
    global ECARTS
    if not condition:
        ECARTS += 1
    print("  %s  %s" % ("CONFORME" if condition else "ÉCART   ", nom))


def a_reporter(nom, texte):
    print("  À REPORTER  %s : %s" % (nom, texte))


def dist(a, b):
    return math.hypot(a[0] - b[0], a[1] - b[1])


def dseg(p, a, b):
    return pl.dseg(p, a, b)


def borner(x, a, b):
    return a if x < a else (b if x > b else x)


def borner01(x):
    return borner(x, 0.0, 1.0)


def borner_p(x):
    return borner(x, P_MIN, P_MAX)


# ---------------------------------------------------------------------------------------- les joueurs, la scène

class J:
    """Un joueur, repère de l'équipe A. Nom « A6 », « B1 »… : équipe et numéro."""

    def __init__(self, nom, u, v, vu=0.0, vv=0.0, gardien=False, designe=False, **attributs):
        self.nom, self.equipe, self.numero = nom, nom[0], int(nom[1:])
        self.u, self.v, self.vu, self.vv = float(u), float(v), float(vu), float(vv)
        self.gardien, self.designe = gardien, designe
        self.a = dict(vitesse=50, acceleration=50, anticipation=50, tacle=50, dribble=50, vision=50, tir=50,
                      passe=50, qualite_decision=50, sang_froid=50)
        self.a.update(attributs)

    @property
    def pos(self):
        return (self.u, self.v)

    @property
    def vmax(self):                       # R7 (R139 : le gardien aussi)
        return 5.0 + 4.0 * self.a["vitesse"] / 100.0

    @property
    def acc(self):
        return 2.0 + 4.0 * self.a["acceleration"] / 100.0

    @property
    def reaction(self):                   # R57, tâche 2.2e
        return 0.7 + 0.1 * (1.0 - 2.0 * self.a["anticipation"] / 100.0)

    def n(self, attribut):
        return self.a[attribut] / 100.0


def copier(j, **changes):
    c = copy.copy(j)
    for k, val in changes.items():
        setattr(c, k, val)
    return c


class Scene:
    def __init__(self, porteur, joueurs):
        self.porteur, self.joueurs, self.equipe = porteur, joueurs, porteur.equipe

    def adversaires(self, champ=True):
        return [j for j in self.joueurs if j.equipe != self.equipe and (not champ or not j.gardien)]

    def partenaires(self):
        return [j for j in self.joueurs if j.equipe == self.equipe and j is not self.porteur]

    def chercher(self, nom):
        for j in self.joueurs:
            if j.nom == nom:
                return j
        return None


def avancer_photo(sc, duree=DELTA):
    """R144, 1 : Φ, chaque joueur sauf le porteur déplacé de sa vitesse × Δ (gardien compris)."""
    joueurs = []
    for j in sc.joueurs:
        joueurs.append(j if j is sc.porteur else copier(j, u=j.u + j.vu * duree, v=j.v + j.vv * duree))
    return Scene(sc.porteur, joueurs)


# ---------------------------------------------------------------------------------------- B, pression, course

def carte(d):
    return VALEUR_PLANCHER + (MENACE_MAX - VALEUR_PLANCHER) * borner01(1.0 - d / VALEUR_PORTEE) ** 2


def B(p):
    return carte(dist(p, G))


def Badv(p):
    return carte(dist(p, (0.0, 0.0)))


def V34(p):                               # R34 (règles éteintes)
    part = borner01(1.0 - dist(p, G) / VALEUR_PORTEE)
    return max(VALEUR_PLANCHER, VALEUR_MAX * part * part)


def V34adv(p):
    part = borner01(1.0 - dist(p, (0.0, 0.0)) / VALEUR_PORTEE)
    return max(VALEUR_PLANCHER, VALEUR_MAX * part * part)


def pression(point, adversaires_de_champ):
    s = 0.0
    for a in adversaires_de_champ:
        part = 1.0 - dist(a.pos, point) / PRESSION_RAYON
        if part > 0.0:
            s += part
    return min(1.0, s)


def course(r, v0, a, vmax, t):
    """Π, 5 : distance parcourue au temps t."""
    tau = max(0.0, t - r)
    tau1 = max(0.0, (vmax - v0) / a)
    if tau <= tau1:
        return v0 * tau + a * tau * tau / 2.0
    return v0 * tau1 + a * tau1 * tau1 / 2.0 + vmax * (tau - tau1)


def temps_course(x, r, v0, a, vmax):
    """L'inverse de course() : le temps pour parcourir x mètres."""
    if x <= 0.0:
        return r
    tau1 = max(0.0, (vmax - v0) / a)
    x1 = v0 * tau1 + a * tau1 * tau1 / 2.0
    if x <= x1:
        return r + (-v0 + math.sqrt(v0 * v0 + 2.0 * a * x)) / a
    return r + tau1 + (x - x1) / vmax


def acces(j, point, reaction=None):
    """Temps d'accès de 2.2f : réaction, puis course R7 départ arrêté sur la distance moins controle.rayon (P1)."""
    r = j.reaction if reaction is None else reaction
    return temps_course(max(0.0, dist(j.pos, point) - RAYON_CONTROLE), r, 0.0, j.acc, j.vmax)


def v0_vers(j, cible):
    dx, dy = cible[0] - j.u, cible[1] - j.v
    n = math.hypot(dx, dy)
    if n == 0.0:
        return 0.0
    return max(0.0, (j.vu * dx + j.vv * dy) / n)


def avancer(j, cible, r, v0, t):
    d = dist(j.pos, cible)
    if d == 0.0:
        return copier(j)
    x = min(course(r, v0, j.acc, j.vmax, t), d)
    return copier(j, u=j.u + x * (cible[0] - j.u) / d, v=j.v + x * (cible[1] - j.v) / d)


def cadrage(p):
    d = dist(p, G)
    if d == 0.0:
        return p
    return (p[0] + DIST_CADRAGE * (G[0] - p[0]) / d, p[1] + DIST_CADRAGE * (G[1] - p[1]) / d)


# ---------------------------------------------------------------------------------------- Π, Qtir, Qcourse, Q, Qadv

def presseur_de(sc, p, garde, exclu=None):
    """Π, 2 : (presseur, réaction, sa vitesse de départ compte-t-elle)."""
    adv = [a for a in sc.adversaires() if a is not exclu]
    if garde:
        for a in adv:
            if a.designe:
                return a, 0.0, True
        return None, 0.0, True
    if not adv:
        return None, 0.0, False
    k = cadrage(p)
    meilleur = min(adv, key=lambda a: (acces(a, k), a.numero))
    return meilleur, meilleur.reaction, False


def projeter(sc, p, t, jb, garde, exclu=None):
    """Π(P, t) : rend (joueurs projetés, presseur)."""
    pres, r, avec_v0 = presseur_de(sc, p, garde, exclu)
    k = cadrage(p)
    sortie = []
    for j in sc.joueurs:
        if j is exclu:
            continue
        if j is jb:
            sortie.append(copier(j, u=p[0], v=p[1], vu=0.0, vv=0.0))
        elif j is pres:
            sortie.append(avancer(j, k, r, v0_vers(j, k) if avec_v0 else 0.0, t))
        elif j.gardien and j.equipe != sc.equipe:
            c = tg.cible_r136(p[0], p[1])
            sortie.append(avancer(j, c, 0.0, v0_vers(j, c), t))
        else:
            sortie.append(j)
    return sortie, pres


def vers_tg(j, miroir=False):
    u, v = (L - j.u, -j.v) if miroir else (j.u, j.v)
    vu, vv = (-j.vu, -j.vv) if miroir else (j.vu, j.vv)
    return tg.Joueur(j.nom, j.equipe, u, v, gardien=j.gardien, tir=j.a["tir"], motif="gardien" if j.gardien else None,
                     vu=vu, vv=vv, vitesse=j.a["vitesse"])


def meilleure_somme(scene_tg, tireur_tg):
    """R141, 1 : la plus grande somme brute sur menace.points_de_tir points, à ras de terre, à v_max."""
    m = tg.DEMI_BUT - tg.MARGE_MIN
    vit = tg.v_max_tir(tireur_tg)
    meilleure = 0
    for k in range(POINTS_DE_TIR):
        va = m * (2.0 * k / (POINTS_DE_TIR - 1) - 1.0) if POINTS_DE_TIR > 1 else 0.0
        meilleure = max(meilleure, tg.chance(scene_tg, va, 0.0, vit))
    return meilleure


def qtir(p, jb, joueurs):
    if dist(p, G) > TIR_DISTANCE_MAX:
        return 0.0
    COMPTE["qtir"] += 1
    tireur, autres = None, []
    for j in joueurs:
        if j.nom == jb.nom:
            tireur = vers_tg(j)
        else:
            autres.append(vers_tg(j))
    return meilleure_somme(tg.Scene(tireur, autres), tireur) / float(tg.UNITE)


def qcourse(sc, p, t, jb, garde, exclu=None):
    """R142 : (Qcourse, s)."""
    d = dist(p, G)
    if d - 1.0 < DISTANCE_ARRET:
        return 0.0, 0
    eu, ev = (G[0] - p[0]) / d, (G[1] - p[1]) / d
    pres, r, avec_v0 = presseur_de(sc, p, garde, exclu)
    vc = PART_VITESSE_CONDUITE * jb.vmax
    s, k = 0, 1
    while d - k >= DISTANCE_ARRET:
        x = (p[0] + k * eu, p[1] + k * ev)
        tj = t + k / vc
        libre = True
        for a in sc.adversaires():
            if a is exclu:
                continue
            ecart = max(0.0, dist(a.pos, x) - RAYON_CONTROLE)
            if a is pres:
                ta = temps_course(ecart, r, v0_vers(a, x) if avec_v0 else 0.0, a.acc, a.vmax)
            else:
                ra = 0.0 if (garde and REACTION_GARDE_NULLE[0]) else a.reaction
                ta = temps_course(ecart, ra, 0.0, a.acc, a.vmax)
            if not ta > tj:
                libre = False
                break
        if not libre:
            break
        s, k = k, k + 1
    if s == 0:
        return 0.0, 0
    xs = (p[0] + s * eu, p[1] + s * ev)
    joueurs, _pres = projeter(sc, xs, t + s / vc, jb, garde, exclu)
    return qtir(xs, jb, joueurs), s


def valeur(sc, p, t, jb, garde, regles, exclu=None):
    """R141 : Q(P, t) et son détail."""
    b = B(p)
    if 141 not in regles:
        return {"Q": b, "comp": "fond", "s": 0, "presseur": None, "qtir": 0.0, "qcourse": 0.0}
    joueurs, pres = projeter(sc, p, t, jb, garde, exclu)
    qc, s = qcourse(sc, p, t, jb, garde, exclu) if 142 in regles else (0.0, 0)
    qt = qtir(p, jb, joueurs)
    q = max(qt, qc, b)
    comp = "tir" if (qt > b and qt >= qc) else ("course" if qc > b else "fond")
    return {"Q": q, "comp": comp, "s": s, "presseur": pres.nom if pres else None, "qtir": qt, "qcourse": qc}


def qadv(sc, e, regles):
    """R143 : Qadv(E)."""
    b = Badv(e)
    if 141 not in regles or 143 not in regles or dist(e, (0.0, 0.0)) > TIR_DISTANCE_MAX:
        return b
    adv = sc.adversaires()
    if not adv:
        return b
    COMPTE["qtir_adv"] += 1
    tireur = min(adv, key=lambda a: (dist(a.pos, e), a.numero))
    t = vers_tg(copier(tireur, u=e[0], v=e[1], vu=0.0, vv=0.0), miroir=True)
    autres = [vers_tg(j, miroir=True) for j in sc.joueurs if j is not tireur]
    print("  (note) QtirAdv calculé en (%s ; %s) : notre gardien est-il dans la scène ?" % (fr(e[0], 2), fr(e[1], 2)))
    return max(b, meilleure_somme(tg.Scene(t, autres), t) / float(tg.UNITE))


# ---------------------------------------------------------------------------------------- les options (R32 à R47, R140 à R147)

def point_de_passe(p0, j):
    duree = dist(p0, j.pos) / VITESSE_ESTIMEE
    return (j.u + j.vu * duree, j.v + j.vv * duree)


def partenaires_vus(sc):
    p = sc.porteur
    n = p.n("vision")
    portee = VISION_PLANCHER + n * VISION_ETENDUE
    nombre = OPTIONS_PLANCHER + int(n * OPTIONS_ETENDUE)
    vus = [j for j in sc.partenaires() if dist(j.pos, p.pos) < portee]
    vus = sorted(vus, key=lambda j: (dist(j.pos, p.pos), j.numero))[:nombre]
    return sorted(vus, key=lambda j: j.numero)


def limite_hors_jeu(sc):
    us = sorted([a.u for a in sc.joueurs if a.equipe != sc.equipe], reverse=True)
    if len(us) < 2:
        return INF
    return max(L / 2.0, sc.porteur.u, us[1])


def fermeture(p0, d_point, recv, a):
    """f de R37 pour un adversaire (2.2f corrigée : jusqu'à W, points lus au centième), avec ses attributs."""
    _k, _t, w, s_w = pl.rencontre(p0, d_point, recv)
    if dseg(a.pos, p0, w) <= pl.RAYON_SURPRIS:
        return 1.0
    e = INF
    for t, q, _k2, _tau, _est in pl.points_lus(p0, d_point):
        if not dist(p0, q) < s_w:
            break
        r = acces(a, q) - t
        if r < e:
            e = r
    if e == INF:
        return 0.0
    return borner01(1.0 - e / pl.MARGE)


def option(nom, cible, p, note, v=None, qa=None, t=None, **plus):
    o = {"option": nom, "cible": cible, "p": p, "note": note, "t": t, "qadv": qa,
         "Q": v["Q"] if v else None, "comp": v["comp"] if v else None, "s": v["s"] if v else None,
         "presseur": v["presseur"] if v else None}
    o.update(plus)
    return o


def passes(sc, regles):
    p0 = sc.porteur.pos
    adv_champ = sc.adversaires()
    adv_tous = sc.adversaires(champ=False)
    pi0 = pression(p0, adv_champ)
    lim = limite_hors_jeu(sc)
    cibles, sortie, hors_jeu = [], [], []
    for j in partenaires_vus(sc):
        if j.u > lim:
            hors_jeu.append(j.nom)
            continue
        d_point = point_de_passe(p0, j)
        d = dist(p0, d_point)
        if d > 0.0:
            cibles.append((j, d_point, d))
    for j, d_point, d in cibles:
        f = max([fermeture(p0, d_point, j.pos, a) for a in adv_tous] + [0.0])
        pr = pl.pression_reception(p0, d_point, j.pos, [a.pos for a in adv_champ], terme=True)
        p = borner_p(PASSE_BASE - PERTE_METRE * d - PERTE_LIGNE * f - PERTE_PRESSION * (pi0 + pr))
        _k, t_w, w_point, _s = pl.rencontre(p0, d_point, j.pos)
        if 140 not in regles:
            sortie.append(option("passe_sol", j.numero, p, V34(d_point) * p - W_PASSE[0] * (1 - p) * V34adv(d_point), f=f, pr=pr))
            continue
        lieu, t = (w_point, t_w + CONTROLE_DELAI * DT) if 141 in regles else (d_point, None)
        v = valeur(sc, lieu, t, j, False, regles)
        qa = qadv(sc, lieu, regles)
        sortie.append(option("passe_sol", j.numero, p, p * v["Q"] - W_PASSE[0] * (1 - p) * qa, v, qa, t, f=f, pr=pr, W=w_point))
    for j, d_point, d in cibles:
        if d < LOBEE_MIN:
            continue
        proche = min([dist(a.pos, d_point) for a in adv_tous] + [INF])
        frr = 0.0 if proche == INF else borner01(1.0 - proche / RAYON_RECEPTION)
        p = borner_p(LOBEE_BASE - LOBEE_METRE * d - LOBEE_RECEPTION * frr - PERTE_PRESSION * pi0)
        if 140 not in regles:
            sortie.append(option("passe_lobee", j.numero, p, V34(d_point) * p - W_PASSE[0] * (1 - p) * V34adv(d_point), fr=frr))
            continue
        t = d / LOBEE_VITESSE + CONTROLE_DELAI * DT
        v = valeur(sc, d_point, t, j, False, regles)
        qa = qadv(sc, d_point, regles)
        sortie.append(option("passe_lobee", j.numero, p, p * v["Q"] - W_PASSE[0] * (1 - p) * qa, v, qa, t, fr=frr))
    return sortie, hors_jeu


def vers_le_but(p):
    du, dv = G[0] - p[0], G[1] - p[1]
    d = math.hypot(du, dv)
    return (du / d, dv / d) if d > 0.0 else (1.0, 0.0)


def tourner(du, dv, a):
    c, s = math.cos(a), math.sin(a)
    return (du * c + dv * s, -du * s + dv * c)


def adversaire_a_dribbler(sc):
    p = sc.porteur
    bu, bv = vers_le_but(p.pos)
    seuil = math.cos(math.radians(DRIBBLE_ANGLE)) - 1e-9
    cands = []
    for a in sc.adversaires():
        d = dist(a.pos, p.pos)
        if not d < DRIBBLE_DISTANCE:
            continue
        cosinus = 1.0 if d == 0.0 else (bu * (a.u - p.u) + bv * (a.v - p.v)) / d
        if cosinus >= seuil:
            cands.append(a)
    return min(cands, key=lambda a: (dist(a.pos, p.pos), a.numero)) if cands else None


def chance_du_defenseur(porteur, x):
    """R83 (avec les précisions du 2026-12-11)."""
    vp = math.hypot(porteur.vu, porteur.vv)
    du, dv = (porteur.vu, porteur.vv) if vp > VITESSE_DIRECTION else (G[0] - porteur.u, G[1] - porteur.v)
    xu, xv = x.u - porteur.u, x.v - porteur.v
    if xu == 0.0 and xv == 0.0:
        a = 0
    else:
        c = borner((du * xu + dv * xv) / (math.hypot(du, dv) * math.hypot(xu, xv)), -1.0, 1.0)
        phi = math.degrees(math.acos(c))
        a = 1 if phi <= ANGLE_FACE else (0 if phi <= ANGLE_DOS else -1)
    e = borner((math.hypot(x.vu, x.vv) - vp) / ECART_VITESSE, -1.0, 1.0)
    return borner_p(DUEL_BASE + DUEL_ATTRIBUTS * (x.n("tacle") - porteur.n("dribble")) + DUEL_ANGLE * a + DUEL_VITESSE * e)


def chance_du_tir(sc):
    """R140, 1 : c, la plus grande somme brute des 81 candidats de R134, sur la photo du pas."""
    COMPTE["tir81"] += 1
    tireur = vers_tg(sc.porteur)
    scene_tg = tg.Scene(tireur, [vers_tg(j) for j in sc.joueurs if j is not sc.porteur])
    return max(tg.chance(scene_tg, va, ha, vit) for (va, ha, vit) in tg.candidats(tireur)) / float(tg.UNITE)


def evaluer(sc, regles):
    """Les options du porteur dans l'ordre de R32 (sans bruit, crans 3 : aucune préférence)."""
    por = sc.porteur
    p0 = por.pos
    adv_champ = sc.adversaires()
    pi0 = pression(p0, adv_champ)
    vc = PART_VITESSE_CONDUITE * por.vmax
    neuf = 140 in regles
    opts, hors_jeu = passes(sc, regles)

    # --- tir (R140, 1 ; éteinte : R133 allumée, note de R41 sur bornerP(c))
    if dist(p0, G) <= TIR_DISTANCE_MAX:
        c = chance_du_tir(sc)
        if neuf:
            opts.append(option("tir", None, c, c - (1.0 - c) * VALEUR_PLANCHER, c=c))
        else:
            pp = borner_p(c)
            opts.append(option("tir", None, pp, TIR_VALEUR * pp - TIR_COUT_ECHEC * (1.0 - pp), c=c))

    # --- centre (R146 ; éteinte : R43)
    z = (L - CENTRE_DISTANCE_BUT, 0.0)
    r146 = neuf and 146 in regles
    cond = abs(por.v) >= CENTRE_LARGEUR and (L - por.u <= L / 3.0 if r146 else por.u >= CENTRE_HAUTEUR)
    if cond:
        np_ = sum(1 for j in sc.partenaires() if dist(j.pos, z) < CENTRE_RAYON)
        na = sum(1 for a in adv_champ if dist(a.pos, z) < CENTRE_RAYON)
        brut = CENTRE_BASE + CENTRE_PARTENAIRE * np_ - CENTRE_ADVERSAIRE * na
        if r146:
            p = borner_p(brut - PERTE_PRESSION * pi0)
            champ = [j for j in sc.partenaires() if not j.gardien]
            j1s = [j for j in champ if dist(j.pos, z) < CENTRE_RAYON]
            j1 = min(j1s, key=lambda j: (dist(j.pos, z), j.numero)) if j1s else None
            j2s = [j for j in champ if j is not j1] if j1 else []
            j2 = min(j2s, key=lambda j: (dist(j.pos, j1.pos), j.numero)) if j2s else None
            if j1 and j2:
                t = dist(z, p0) / LOBEE_VITESSE + dist(j2.pos, j1.pos) / VITESSE_ESTIMEE + CONTROLE_DELAI * DT
                v = valeur(sc, j2.pos, t, j2, False, regles)
            else:
                t, v = None, {"Q": B(z), "comp": "fond", "s": 0, "presseur": None}
            qa = qadv(sc, z, regles)
            opts.append(option("centre", None, p, p * v["Q"] - POIDS_RISQUE * (1 - p) * qa, v, qa, t,
                               J1=j1.nom if j1 else None, J2=j2.nom if j2 else None))
        else:
            p = borner_p(brut)
            if neuf:
                opts.append(option("centre", None, p, p * B(z) - POIDS_RISQUE * (1 - p) * Badv(z)))
            else:
                opts.append(option("centre", None, p, p * V34(z) - POIDS_RISQUE * (1 - p) * V34adv(z)))

    # --- conduites (R44 ; R147)
    bu, bv = vers_le_but(p0)
    directions = [(nom, tourner(bu, bv, math.radians(a))) for nom, a in
                  (("conduite_but", 0.0), ("conduite_droite", -CONDUITE_ANGLE), ("conduite_gauche", CONDUITE_ANGLE))]
    if 147 in regles and abs(por.v) >= CENTRE_LARGEUR:
        directions.append(("conduite_aile", (1.0, 0.0)))
    for nom, (cu, cv) in directions:
        d_point = (p0[0] + CONDUITE_DISTANCE * cu, p0[1] + CONDUITE_DISTANCE * cv)
        if d_point[0] < 0.0 or d_point[0] > L or abs(d_point[1]) > LARGEUR / 2.0:
            continue
        proche = min([dseg(a.pos, p0, d_point) for a in adv_champ] + [INF])
        fd = 0.0 if proche == INF else borner01(1.0 - proche / ESPACE_LIBRE)
        p = borner_p(1.0 - CONDUITE_FERMETURE * fd - CONDUITE_PRESSION * pi0)
        if not neuf:
            opts.append(option(nom, None, p, V34(d_point) * p - POIDS_RISQUE * (1 - p) * V34adv(p0), fd=fd))
            continue
        t = CONDUITE_DISTANCE / vc
        v = valeur(sc, d_point, t, por, True, regles)
        qa = qadv(sc, p0, regles)
        opts.append(option(nom, None, p, p * v["Q"] - POIDS_RISQUE * (1 - p) * qa, v, qa, t, fd=fd))

    # --- dribble (R145 ; éteinte : R47)
    x = adversaire_a_dribbler(sc)
    if x is not None:
        l = dist(p0, x.pos)
        d_point = (x.u + DRIBBLE_GAGNEE * (x.u - p0[0]) / l, x.v + DRIBBLE_GAGNEE * (x.v - p0[1]) / l)
        r145 = neuf and 145 in regles
        p = 1.0 - chance_du_defenseur(por, x) if r145 else borner_p(DRIBBLE_BASE + DRIBBLE_POIDS * (por.n("dribble") - x.n("tacle")))
        if not neuf:
            opts.append(option("dribble", x.numero, p, V34(d_point) * p - POIDS_RISQUE * (1 - p) * V34adv(p0)))
        else:
            t = (l + DRIBBLE_GAGNEE) / vc
            v = valeur(sc, d_point, t, por, True, regles, exclu=x if r145 else None)
            qa = qadv(sc, p0, regles)
            opts.append(option("dribble", x.numero, p, p * v["Q"] - POIDS_RISQUE * (1 - p) * qa, v, qa, t, D=d_point))

    # --- temporisation (R45 ; R141, 3 ; R144)
    if neuf and 141 in regles:
        joueurs, _pres = projeter(sc, p0, DELTA, por, True)
        pit = pression(p0, [j for j in joueurs if j.equipe != sc.equipe and not j.gardien])
        pt = borner_p(1.0 - TEMPO_PERTE * pit)
        v = valeur(sc, p0, DELTA, por, True, regles)
        nstar, qui = -INF, None
        if 144 in regles:
            phi_opts, _hj = passes(avancer_photo(sc), regles)
            for o in phi_opts:
                if o["note"] > nstar:
                    nstar, qui = o["note"], "%s vers %d" % (o["option"], o["cible"])
        qa = qadv(sc, p0, regles)
        note = pt * max(v["Q"], nstar) - POIDS_RISQUE * (1 - pt) * qa
        opts.append(option("temporisation", None, pt, note, v, qa, DELTA, pi_t=pit, nstar=nstar, qui=qui,
                           attente=nstar > v["Q"]))
    else:
        pt = borner_p(1.0 - TEMPO_PERTE * pi0)
        if neuf:
            opts.append(option("temporisation", None, pt, pt * B(p0) - POIDS_RISQUE * (1 - pt) * Badv(p0)))
        else:
            opts.append(option("temporisation", None, pt, pt * V34(p0) - POIDS_RISQUE * (1 - pt) * V34adv(p0)))
    return opts, hors_jeu


def decider(sc, regles, titre=None, montrer=True):
    avant = dict(COMPTE)
    opts, hors_jeu = evaluer(sc, regles)
    choix = None
    for o in opts:
        if choix is None or o["note"] > choix["note"]:
            choix = o
    autres = [o["note"] for o in opts if o is not choix]
    second = max(autres) if autres else -INF
    pi0 = pression(sc.porteur.pos, sc.adversaires())
    por = sc.porteur
    echelle = ECHELLE if 140 in regles else 1.0
    bruit = echelle * (BRUIT * (1 - por.n("qualite_decision")) + BRUIT_PRESSION * pi0 * (1 - por.n("sang_froid")))
    cout = {k: COMPTE[k] - avant[k] for k in COMPTE}
    if montrer:
        print(" %s" % (titre or ""))
        print("   pression du porteur %s ; bruit maximal par option ± %s ; hors-jeu : %s" % (fr(pi0, 3), fr(bruit, 5), ", ".join(hors_jeu) or "aucun"))
        for o in opts:
            detail = ""
            if o.get("Q") is not None:
                detail = " Q %s (%s, s = %s m, presseur %s) ; t %s ; Qadv %s" % (
                    fr(o["Q"], 5), o["comp"], o["s"], o["presseur"], fr(o["t"], 3) if o["t"] is not None else "—", fr(o["qadv"], 5))
            if o["option"] == "temporisation" and o.get("nstar") is not None:
                detail += " ; π(Δ) %s ; N* %s (%s)" % (fr(o["pi_t"], 3), fr(o["nstar"], 5), o["qui"])
            if o["option"] == "centre" and o.get("J1") is not None:
                detail += " ; J1 %s, J2 %s" % (o["J1"], o["J2"])
            if o["option"] == "tir":
                detail += " ; c (brute) %s" % fr(o["c"], 5)
            print("   %-15s %-4s p %s  note %s%s" % (o["option"], "" if o["cible"] is None else o["cible"], fr(o["p"], 4), fr(o["note"], 5), detail))
        print("   CHOIX : %s %s ; écart au second %s ; deux bruits maximaux %s ; appels : Qtir %d, tir à 81 candidats %d, QtirAdv %d" % (
            choix["option"], "" if choix["cible"] is None else choix["cible"], fr(choix["note"] - second, 5), fr(2 * bruit, 5),
            cout["qtir"], cout["tir81"], cout["qtir_adv"]))
    return opts, choix, cout


def trouver(opts, nom, cible=None):
    for o in opts:
        if o["option"] == nom and (cible is None or o["cible"] == cible):
            return o
    return None


def est(choix, nom, cible=None):
    return choix is not None and choix["option"] == nom and (cible is None or choix["cible"] == cible)


# ---------------------------------------------------------------------------------------- les scènes

def gardien_b(u=103.0, v=0.0):
    return J("B1", u, v, gardien=True)


def scene_s88():
    js = [J("A6", 60, 0), J("B8", 62.8, 0, vu=-3.0, designe=True), J("B7", 64, 5), J("B9", 64, -5), J("A9", 72, 0),
          J("B5", 71, 0), J("A10", 70, 10), J("B6", 68.5, 9), J("A4", 52, -4), gardien_b(*tg.cible_r136(60.0, 0.0))]
    return Scene(js[0], js)


def scene_s89(cote_ouvert=False):
    js = [J("A7", 80, -22, vision=70)]
    if not cote_ouvert:
        js.append(J("B2", 82.5, -22, vu=-2.0, designe=True))
    js += [J("B3", 84, -16), J("B6", 78, -17), J("A8", 84, -12), J("B4", 85, -11), J("A11", 80, 24), J("B5", 92, 12), gardien_b()]
    return Scene(js[0], js)


def scene_s90(b5, immobile=False):
    js = [J("A10", 75, 5), J("A9", 83, -2, vv=0.0 if immobile else -6.0), J("B5", b5[0], b5[1]), J("B3", 90, -8), J("B4", 90, 4), gardien_b()]
    return Scene(js[0], js)


def scene_s91(rapide=False):
    d = math.hypot(25.0, -1.0)
    js = [J("A8", 65, 0), J("B4", 80.5, -4, vu=2.0)]
    js.append(J("B5", 79, 1, vu=2.0, vitesse=100) if rapide else J("B5", 80.5, 6, vu=2.0))
    js += [J("A9", 80, 1, vu=7.0 * 25.0 / d, vv=-7.0 / d), J("A6", 62, -8), gardien_b()]
    return Scene(js[0], js)


def scene_s92(couvert=False):
    js = [J("A7", 78, 24, vu=5.0, dribble=70), J("B2", 79.8, 24, designe=True)]
    if couvert:
        js.append(J("B3", 83, 22))
    js.append(gardien_b())
    return Scene(js[0], js)


def scene_s93(seul=False, presse=False):
    js = [J("A7", 88, 28), J("B2", 88, 26.5, designe=True) if presse else J("B2", 80, 24), J("A9", 97, 2)]
    if not seul:
        js.append(J("A10", 96, -3))
    js += [J("B4", 98, 0), J("B5", 97, -5), gardien_b()]
    return Scene(js[0], js)


def scene_s94(arrive):
    b6 = J("B6", 91, 0, vu=-4.0, designe=True) if arrive else J("B6", 91, 0)
    js = [J("A8", 85, 0, qualite_decision=100), J("A6", 80, 12), b6, J("B4", 97.53, -0.85), J("B5", 97.53, 0.85), gardien_b()]
    return Scene(js[0], js)


def caler_s90():
    """S90 : B5 posé SUR la ligne de la passe d'aujourd'hui (A10 → D, D devant la course de A9, R37), à une part fr de
    sa longueur : ligne fermée aujourd'hui (« dans ses jambes »), ouverte dans Φ (A9 3 m plus loin). Première part qui
    convient, de 0,50 à 0,95."""
    a10, a9 = J("A10", 75, 5), J("A9", 83, -2, vv=-6.0)
    d_auj = point_de_passe(a10.pos, a9)
    a9_phi = copier(a9, v=a9.v + a9.vv * DELTA)
    d_phi = point_de_passe(a10.pos, a9_phi)
    for i in range(10, 20):
        part = i * 0.05
        pos = (round(a10.u + part * (d_auj[0] - a10.u), 2), round(a10.v + part * (d_auj[1] - a10.v), 2))
        b5 = J("B5", pos[0], pos[1])
        f_auj = fermeture(a10.pos, d_auj, a9.pos, b5)
        f_phi = fermeture(a10.pos, d_phi, a9_phi.pos, b5)
        if f_auj == 1.0 and f_phi == 0.0:
            return pos, part, d_auj, d_phi
    return None, None, d_auj, d_phi


# ---------------------------------------------------------------------------------------- les sections

def section_valeurs():
    print("VALEURS DE LA SECTION 3 ET DE L'ÉCHELLE")
    controle("e = menace.max / valeur.max", ECHELLE, 0.2083, 0.00005)
    for d, ecrit in ((11, 0.0505), (22, 0.0400), (45, 0.0224), (60, 0.0142), (100, 0.005)):
        controle("B à %d m" % d, carte(d), ecrit, 0.00005)
    controle("bruit maximal, qualité et sang-froid 50, pression 0 (± e × 0,005)", ECHELLE * BRUIT * 0.5, 0.00104, 0.000005, 5)
    controle("bruit de pression, par 0,25 de pression", ECHELLE * BRUIT_PRESSION * 0.25 * 0.5, 0.00052, 0.000005, 5)
    controle("R104 : lecture.ecart_evident × e", LECTURE_ECART_EVIDENT * ECHELLE, 0.00417, 0.000005, 5)
    controle("R104 : lecture.bruit × e", LECTURE_BRUIT * ECHELLE, 0.00417, 0.000005, 5)
    controle("v_c d'un joueur à 50 (m/s)", PART_VITESSE_CONDUITE * 7.0, 5.6, 1e-9, 2)


def section_s88():
    print()
    print("S88 « ressortir par l'arrière » (gardien B posé sur sa cible R137 pour le ballon en (60 ; 0) : (96,66 ; 0))")
    sc = scene_s88()
    a6 = sc.porteur
    controle("pression de A6", pression(a6.pos, sc.adversaires()), 0.3, 1e-9, 3)
    joueurs, pres = projeter(sc, a6.pos, DELTA, a6, True)
    controle("π(A6, 0,5 s)", pression(a6.pos, [j for j in joueurs if j.equipe == "B" and not j.gardien]), 0.5, 1e-6, 3)
    controle_vrai("le presseur de Π est B8 (%s)" % (pres.nom if pres else None), pres is not None and pres.nom == "B8")
    opts, choix, _c = decider(sc, TOUT, "R140 à R148 allumées")
    controle_vrai("A9 (72 ; 0) est hors-jeu (B5 en 71 est l'avant-dernier) : pas d'option vers A9", trouver(opts, "passe_sol", 9) is None)
    for nom, cible, p_ecrit in (("passe_sol", 4, 0.8363), ("conduite_droite", None, 0.5404), ("conduite_gauche", None, 0.5404),
                                 ("conduite_but", None, 0.31), ("temporisation", None, 0.5)):
        o = trouver(opts, nom, cible)
        controle("p de %s %s" % (nom, cible or ""), o["p"] if o else None, p_ecrit, 0.0005)
    for nom, ecrit in (("conduite_droite", 0.00677), ("conduite_gauche", 0.00677), ("temporisation", 0.00410), ("conduite_but", -0.00183)):
        o = trouver(opts, nom)
        controle("note de %s" % nom, o["note"] if o else None, ecrit, 0.00002, 5)
    for cible in (4, 10):
        o = trouver(opts, "passe_sol", cible)
        if o:
            a_reporter("S88, passe vers A%d" % cible, "W (%s ; %s), f %s, pr_X %s, p %s, Q %s, Qadv %s, note %s" % (
                fr(o["W"][0], 2), fr(o["W"][1], 2), fr(o["f"], 3), fr(o["pr"], 3), fr(o["p"]), fr(o["Q"], 5), fr(o["qadv"], 5), fr(o["note"], 5)))
    controle_vrai("CE QU'ON VOIT : A6 passe vers A4", est(choix, "passe_sol", 4))
    W_PASSE[0] = POIDS_RISQUE * (1.0 - 1.0 * 0.5)
    _o, ch5, _c = decider(sc, TOUT, "exemple 3 : risque_passe au cran 5 (w = 0,5 pour les passes)")
    W_PASSE[0] = POIDS_RISQUE
    for cible in (4, 10):
        o5, o3 = trouver(_o, "passe_sol", cible), trouver(opts, "passe_sol", cible)
        if o5 and o3:
            a_reporter("exemple 3, passe vers A%d" % cible, "cran 3 : %s ; cran 5 : %s" % (fr(o3["note"], 5), fr(o5["note"], 5)))
    controle_vrai("exemple 3 : au cran 5, A6 ressort toujours vers A4", est(ch5, "passe_sol", 4))
    _o, ch, _c = decider(sc, UNITE_SEULE, "unite-seule (R140 sans R141)")
    o = trouver(_o, "temporisation")
    controle("unite-seule : temporisation", o["note"], 0.01142, 0.00002, 5)
    o = trouver(_o, "passe_sol", 4)
    controle("unite-seule : passe vers A4 (D = A4)", o["note"], 0.01176, 0.00002, 5)
    _o, ch, _c = decider(sc, AUCUNE, "sans-regle (tout éteint)")
    for nom, cible, ecrit in (("temporisation", None, 0.0491), ("passe_sol", 4, 0.0438), ("conduite_droite", None, 0.0332)):
        o = trouver(_o, nom, cible)
        controle("sans-regle : %s" % nom, o["note"] if o else None, ecrit, 0.0001)
    controle_vrai("sans-regle, sans bruit : il temporise", est(ch, "temporisation"))


def section_s89():
    print()
    print("S89 « renverser vers l'aile libre » (A7 vision 70 : portée 50 m ; à 50, A11 à 46 m n'est pas vu)")
    sc = scene_s89()
    controle("distance A7 – A11 (m)", dist(sc.porteur.pos, sc.chercher("A11").pos), 46.0, 1e-9, 2)
    controle("B5 – A11 (m)", dist(sc.chercher("B5").pos, sc.chercher("A11").pos), 16.97, 0.005, 2)
    opts, choix, _c = decider(sc, TOUT, "R140 à R148 allumées")
    o = trouver(opts, "passe_lobee", 11)
    if o:
        a_reporter("S89, lobée vers A11", "p %s, Q %s (%s, s = %s m), note %s" % (fr(o["p"]), fr(o["Q"], 5), o["comp"], o["s"], fr(o["note"], 5)))
        controle_vrai("Q de A11 au moins B(34,66 m) = 0,0295 (%s)" % fr(o["Q"], 5), o["Q"] >= 0.0295)
    controle_vrai("CE QU'ON VOIT : A7 joue la passe lobée vers A11", est(choix, "passe_lobee", 11))
    _o, ch, _c = decider(scene_s89(cote_ouvert=True), TOUT, "cote-ouvert (B2 retiré)")
    controle_vrai("cote-ouvert : A7 conduit vers le but", est(ch, "conduite_but"))
    _o, ch, _c = decider(sc, TOUT - {142}, "sans-course (R142 éteinte)")
    controle_vrai("sans-course : le renversement n'est plus choisi", not est(ch, "passe_lobee", 11))


def section_s90():
    print()
    print("S90 « attendre le démarquage » : B5 posé par le programme sur la ligne A10 → D (D de R37, devant la course)")
    b5, part, d_auj, d_phi = caler_s90()
    print("   D aujourd'hui (%s ; %s) ; D dans Φ (%s ; %s)" % (fr(d_auj[0], 2), fr(d_auj[1], 2), fr(d_phi[0], 2), fr(d_phi[1], 2)))
    controle_vrai("une place de B5 est trouvée (ligne fermée aujourd'hui, ouverte dans Φ)", b5 is not None)
    if b5 is None:
        return
    a_reporter("S90, B5 figé", "(%s ; %s), à %s de la longueur A10 → D" % (fr(b5[0], 2), fr(b5[1], 2), fr(part, 2)))
    a10 = J("A10", 75, 5)
    print("   B5 : à %s m de la ligne A10 → A9 (la ligne que la spécification mesurait), à %s m de A10 → D" % (
        fr(dseg(b5, a10.pos, (83.0, -2.0)), 2), fr(dseg(b5, a10.pos, d_auj), 2)))
    sc = scene_s90(b5)
    opts, choix, _c = decider(sc, TOUT, "décision 1 (pas 2), R140 à R148 allumées")
    t = trouver(opts, "temporisation")
    controle_vrai("CE QU'ON VOIT : décision 1 : A10 temporise par attente, N* donné par A9 (%s)" % t["qui"],
                  est(choix, "temporisation") and t["attente"] and t["qui"] is not None and t["qui"].endswith(" 9"))
    phi = avancer_photo(sc)
    _o, ch, _c = decider(phi, TOUT, "décision 2 (pas 7) : la photo avancée de 0,5 s (A9 en (83 ; −5))")
    controle_vrai("CE QU'ON VOIT : décision 2 : PASSER vers A9 (au sol)", est(ch, "passe_sol", 9))
    _o, ch, _c = decider(sc, TOUT - {144}, "sans-attente (R144 éteinte)")
    controle_vrai("sans-attente : A10 ne temporise pas", not est(ch, "temporisation"))
    _o, ch, _c = decider(scene_s90(b5, immobile=True), TOUT, "immobile (A9 ne court pas)")
    t = trouver(_o, "temporisation")
    controle_vrai("immobile : pas de temporisation « par attente »", not (est(ch, "temporisation") and t["attente"]))


def section_s91():
    print()
    print("S91 « dans le dos de la ligne »")
    sc = scene_s91()
    opts, choix, _c = decider(sc, TOUT, "R140 à R148 allumées")
    o = trouver(opts, "passe_sol", 9)
    if o:
        a_reporter("S91, passe vers A9", "W (%s ; %s), t %s s, s = %s m, Q %s (%s), note %s" % (
            fr(o["W"][0], 2), fr(o["W"][1], 2), fr(o["t"], 3), o["s"], fr(o["Q"], 5), o["comp"], fr(o["note"], 5)))
    controle_vrai("CE QU'ON VOIT : A8 passe au sol vers A9, composante « course »", est(choix, "passe_sol", 9) and choix["comp"] == "course")
    _o, ch, _c = decider(scene_s91(rapide=True), TOUT, "rapide (B5 en (79 ; 1), vitesse 100)")
    o = trouver(_o, "passe_sol", 9)
    controle_vrai("rapide : la passe vers A9 perd la composante « course » (%s)" % (o["comp"] if o else None), o is None or o["comp"] != "course")
    controle_vrai("rapide : A8 joue autre chose", not est(ch, "passe_sol", 9))
    _o, ch, _c = decider(sc, TOUT - {142}, "sans-course (R142 éteinte)")
    controle_vrai("sans-course : la passe dans le dos n'est plus choisie", not est(ch, "passe_sol", 9))


def section_s92():
    print()
    print("S92 « un contre un sans couverture »")
    sc = scene_s92()
    a7, b2 = sc.porteur, sc.chercher("B2")
    controle("Pdef de R83 (B2 de face, à l'arrêt ; A7 à 5 m/s, dribble 70)", chance_du_defenseur(a7, b2), 0.43, 1e-9)
    opts, choix, _c = decider(sc, TOUT, "R140 à R148 allumées")
    o = trouver(opts, "dribble", 2)
    controle("p du dribble (1 − Pdef)", o["p"] if o else None, 0.57, 1e-9)
    controle_vrai("CE QU'ON VOIT : A7 dribble B2, Q(D) composante « course » (%s)" % (o["comp"] if o else None),
                  est(choix, "dribble", 2) and o["comp"] == "course")
    _o, ch, _c = decider(scene_s92(couvert=True), TOUT, "couvert (B3 en (83 ; 22))")
    o = trouver(_o, "dribble", 2)
    controle("couvert : Q(D) = B(32 m)", o["Q"] if o else None, 0.0316, 0.00005, 5)
    controle_vrai("couvert : s = 0 (%s)" % (o["s"] if o else None), o is not None and o["s"] == 0)
    controle_vrai("couvert : A7 ne dribble pas", not est(ch, "dribble"))
    _o, ch, _c = decider(sc, AUCUNE, "sans-regle")
    o = trouver(_o, "dribble", 2)
    controle("sans-regle : p de R47", o["p"] if o else None, 0.57, 1e-9)
    controle_vrai("sans-regle : il dribble", est(ch, "dribble", 2))


def section_s93():
    print()
    print("S93 « aile libre, surface occupée » (adversaire le plus proche : B2 posé en (80 ; 24), à 8,94 m)")
    sc = scene_s93()
    z = (96.0, 0.0)
    controle("J1 = A9 : distance à Z (m)", dist(sc.chercher("A9").pos, z), 2.24, 0.005, 2)
    controle("J2 = A10 : distance à A9 (m)", dist(sc.chercher("A10").pos, sc.chercher("A9").pos), 5.10, 0.005, 2)
    opts, choix, _c = decider(sc, TOUT, "R140 à R148 allumées")
    o = trouver(opts, "centre")
    if o:
        a_reporter("S93, centre", "p %s, Q(A10) %s (%s), t %s s, note %s" % (fr(o["p"]), fr(o["Q"], 5), o["comp"], fr(o["t"], 3), fr(o["note"], 5)))
    oa = trouver(opts, "conduite_aile")
    if oa:
        a_reporter("S93, conduite_aile", "p %s, Q %s (%s), note %s" % (fr(oa["p"]), fr(oa["Q"], 5), oa["comp"], fr(oa["note"], 5)))
    controle_vrai("CE QU'ON VOIT : A7 centre ou conduit le long de l'aile", est(choix, "centre") or est(choix, "conduite_aile"))
    _o, ch, _c = decider(scene_s93(seul=True), TOUT, "seul (A10 retiré)")
    o = trouver(_o, "centre")
    controle("seul : Q_centre = B(Z)", o["Q"] if o else None, 0.0526, 0.00005, 5)
    controle_vrai("seul : pas de centre", not est(ch, "centre"))
    _o, ch, _c = decider(scene_s93(presse=True), TOUT, "presse (B2 désigné en (88 ; 26,5), à 1,5 m)")
    o, o0 = trouver(_o, "centre"), trouver(opts, "centre")
    controle("presse : baisse de p du centre", (o0["p"] - o["p"]) if (o and o0) else None, 0.125, 1e-9, 3)
    controle_vrai("presse : pas de centre", not est(ch, "centre"))
    _o, ch, _c = decider(sc, AUCUNE, "sans-regle (u = 88 ≥ 80 : centre évalué)")
    controle_vrai("sans-regle : centre évalué, pas choisi", trouver(_o, "centre") is not None and not est(ch, "centre"))


def section_s94():
    print()
    print("S94 « la fenêtre de tir » (scène s59 ; le défenseur des variantes : B6 en (91 ; 0), à 6 m)")
    for arrive, nom in ((True, "il-arrive (B6 désigné, 4 m/s vers A8)"), (False, "il-reste (B6 non désigné, immobile)")):
        sc = scene_s94(arrive)
        opts, choix, _c = decider(sc, TOUT, nom)
        o, t = trouver(opts, "tir"), trouver(opts, "temporisation")
        a_reporter("S94 %s" % nom.split(" ")[0], "c %s, note du tir %s ; p_t %s, Q(A8, 0,5 s) %s (%s) ; choix %s" % (
            fr(o["c"], 5), fr(o["note"], 5), fr(t["p"], 3), fr(t["Q"], 5), t["comp"], choix["option"]))
        if not arrive:
            controle("il-reste : B(20 m)", carte(20.0), 0.0418, 0.00005)
            controle_vrai("il-reste : A8 garde ou passe (pas de tir)", not est(choix, "tir"))


def section_variante_p3():
    print()
    print("VARIANTE P3, SANS CONTRÔLE : réaction nulle des défenseurs quand le porteur garde le ballon (course libre)")
    REACTION_GARDE_NULLE[0] = True
    b5, _p, _a, _b = caler_s90()
    cas = [("S88", scene_s88()), ("S89", scene_s89()), ("S91", scene_s91()), ("S92", scene_s92()),
           ("S92 couvert", scene_s92(couvert=True)), ("S93", scene_s93())]
    if b5:
        cas.insert(2, ("S90", scene_s90(b5)))
    for nom, sc in cas:
        _o, ch, _c = decider(sc, TOUT, montrer=False)
        print("   %s : choix %s %s (note %s)" % (nom, ch["option"], "" if ch["cible"] is None else ch["cible"], fr(ch["note"], 5)))
    REACTION_GARDE_NULLE[0] = False


def section_cout(couts):
    print()
    print("COÛT (pour tech-moteur-ia) : appels par décision, R140 à R148 allumées")
    for nom, c in couts:
        traj = 196 * (POINTS_DE_TIR * (c["qtir"] + c["qtir_adv"]) + 81 * c["tir81"])
        print("   %s : Qtir %d, QtirAdv %d, tir à 81 candidats %d : %d trajectoires" % (nom, c["qtir"], c["qtir_adv"], c["tir81"], traj))


def main():
    print("CHANTIER 3, LA VALEUR DU JEU (R140 à R148). Repère (u ; v) de l'équipe A. Notes sans bruit.")
    section_valeurs()
    section_s88()
    section_s89()
    section_s90()
    section_s91()
    section_s92()
    section_s93()
    section_s94()
    couts = []
    b5, _p, _a, _b = caler_s90()
    for nom, sc in (("S88", scene_s88()), ("S89", scene_s89()), ("S90", scene_s90(b5) if b5 else None), ("S91", scene_s91()),
                    ("S92", scene_s92()), ("S93", scene_s93()), ("S94 il-arrive", scene_s94(True))):
        if sc is not None:
            couts.append((nom, decider(sc, TOUT, montrer=False)[2]))
    section_cout(couts)
    section_variante_p3()
    print()
    if ECARTS == 0:
        print("RÉSULTAT : aucun écart. Les valeurs écrites dans la spécification sont celles du calcul.")
        return 0
    print("RÉSULTAT : %d ÉCART(S). Le programme fait foi : corriger les lignes (ou les scènes) signalées ci-dessus." % ECARTS)
    return 1


if __name__ == "__main__":
    sys.exit(main())
