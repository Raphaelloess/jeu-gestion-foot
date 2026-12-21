#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Chantier 2 : le tir et le gardien (R131 à R139). Calcul des valeurs attendues de
specs/moteur-de-match/05-chantier-2-tir-et-gardien.md : poids de la grille de R133, valeurs de la section 3,
scènes S81 à S87, exemples chiffrés 1 à 3 de la section 7, test de sens 3, et le coût de la grille.

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/tir_et_gardien.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise, dans ce dossier, course.py (R8 : la course du
gardien et de l'attaquant, S84 à S86) et, pour S86 seulement, ballon.py, course_sol.py et defense.py (R12, R52,
R57 : la passe au sol et les points d'accès).

ÉTAT : écrit le 2026-12-20 par design-technique, qui n'a aucun outil pour lancer un programme. JAMAIS LANCÉ.
Les valeurs « écrites » qu'il contrôle ont été calculées à la main (séries de Taylor, au dix-millième) en suivant
ses lignes. Son premier lancement par le CEO est le vrai contrôle : tant qu'il n'a pas affiché « aucun écart »,
les nombres de la spécification sont provisoires.

Ce qu'on doit voir à la fin : « RÉSULTAT : aucun écart ». Les lignes « À REPORTER » ne sont pas contrôlées : ce
sont des nombres que la spécification n'écrit pas encore (S86, positions calées par le programme), à recopier.
S'il affiche des écarts, le programme fait foi : c'est la ligne de la spécification qui est à corriger.

Ce que fait ce programme :
- le tir (R54 tel qu'il est codé dans TirEtGardien.cs : rotation de la direction au sol, élévation tournée par
  son cosinus et son sinus), avec la dispersion de R131 et R132, l'arrêt de R135 (ou R69, éteinte) ;
- la chance d'un tir de R133 sur la grille de 14 × 14 nœuds, avec des POIDS ENTIERS (en cent-millièmes : leur
  somme fait exactement 100 000 par axe), ce qui rend les égalités de R134 exactes ;
- le choix de la visée de R134 parmi 9 × 3 × 3 candidats ;
- pour le test exact de S83, une « Physique pas à pas » : le ballon avance par segments de 0,1 s, le contre est
  cherché segment par segment comme dans JouerLeTir (entrée dans le cercle, hauteur à l'entrée), puis la ligne
  de but : on vérifie que les 196 nœuds donnent la même issue que la somme ;
- le placement du gardien (R136, R137), sa fermeture (R138, 1) pas par pas avec la course de R8 (course.py),
  et sa sortie sur une passe en profondeur (R138, 2), positions calées par le programme.

Repère : (u ; v) de l'équipe A, comme les situations (u vers le but adverse, but en u = 105 ; v vers la DROITE du
tireur). Au journal : x = u − 52,5 et y = −v ; « vise_but » et « franchit » s'écrivent [y ; h] = [−v ; h].
Un z1 positif tourne le tir vers la GAUCHE du tireur (R54, Notations), donc vers les v décroissants.
"""

import math
import os
import sys
from statistics import NormalDist

ICI = os.path.dirname(os.path.abspath(__file__))
if ICI not in sys.path:
    sys.path.insert(0, ICI)

import course  # noqa: E402  (R8 : course.pas_nouveau, course.Joueur)

DT = 0.1                      # durée d'un pas (constante du moteur)
L = 105.0                     # ligne de but adverse, en u
DEMI_BUT, BARRE = 3.66, 2.44  # dimensions du but (données du terrain)
PROFONDEUR_SURFACE, DEMI_LARGEUR_SURFACE = 16.5, 20.16
GRAND = 1.0e6                 # terrain sans bord pour course.py (R9 ne joue pas ici)

# --- Valeurs de réglage existantes (01-etapes-1-2.md, tableau des valeurs).
VITESSE_PLANCHER, VITESSE_ETENDUE = 18.0, 10.0      # tir.vitesse_plancher, tir.vitesse_etendue
ERREUR_ANGLE, ERREUR_HAUTEUR = 4.0, 3.0             # tir.erreur_angle, tir.erreur_hauteur (R131 éteinte)
RAYON_CONTRE, HAUTEUR_TETE = 0.5, 2.6               # tir.rayon_contre, ballon.hauteur_tete
PRESSION_RAYON = 4.0                                # pression.rayon
PART_PRESSION, PART_COURSE, BASE_TECHNIQUE = 1.0, 0.5, 1.5   # execution.*
P_MIN, P_MAX = 0.05, 0.95                           # bornes.probabilite_min, bornes.probabilite_max
DISTANCE_MAX = 35.0                                 # tir.distance_max
PORTEE, PLONGEON, REACTION = 1.2, 4.0, 0.35         # gardien_provisoire.portee, .vitesse_plongeon, .reaction (R69)
ALLURE_GARDIEN = 1.0                                # gardien_provisoire.allure

# --- Valeurs nouvelles du chantier 2 (section 3 de la spécification).
VITESSE_REF, SIGMA_H_REF, SIGMA_V_REF = 18.0, 2.0, 0.7
EXPOSANT_H, EXPOSANT_V = 0.505, 2.06
FACTEUR_COU_DE_PIED, PART_VITESSE_INTERIEUR = 1.225, 0.91
PIED_FAIBLE_H, PIED_FAIBLE_V = 1.37, 1.21
MARGE_MIN, NOMBRE_DE_POINTS, PARTS_DE_VITESSE = 0.5, 9, (0.6, 0.8, 1.0)
REACTION_LENTE, REACTION_VIVE = 0.144, 0.055
PLONGEON_LENT, PLONGEON_VIF = 3.0, 4.0
PART_ENVERGURE, DEPLACEMENT_PLONGEON, PART_EXTENSION = 0.5, 0.65, 0.7
HAUTEUR_CENTRE, HAUTEUR_CENTRE_BASSE = 1.0, 0.5
VITESSE_LATERALE = 3.0
AVANCEE_TIR, AVANCEE_LOIN, DISTANCE_LOIN = 2.0, 13.1, 52.5
DISTANCE_FERMETURE = 3.0

# --- La grille de R133 : 14 valeurs par axe, poids ENTIERS en cent-millièmes (somme : 100 000 par axe).
Z = (-3.0, -2.75, -2.25, -1.75, -1.25, -0.75, -0.25, 0.25, 0.75, 1.25, 1.75, 2.25, 2.75, 3.0)
W = (135, 486, 1654, 4406, 9185, 14988, 19146, 19146, 14988, 9185, 4406, 1654, 486, 135)
UNITE = 100000 * 100000

ECARTS = 0


# ---------------------------------------------------------------------------------------- outils

def fr(x, d=3):
    return ("%.*f" % (d, x)).replace(".", ",")


def borner(x, mini, maxi):
    return mini if x < mini else (maxi if x > maxi else x)


def controle(nom, calcule, ecrit, marge, d=3):
    global ECARTS
    bon = calcule is not None and abs(calcule - ecrit) <= marge
    if not bon:
        ECARTS += 1
    print("  %s  %s : calculé %s, écrit %s (à %s près)" % (
        "CONFORME" if bon else "ÉCART   ", nom, "rien" if calcule is None else fr(calcule, d), fr(ecrit, d), fr(marge, d)))


def controle_vrai(nom, condition):
    global ECARTS
    if not condition:
        ECARTS += 1
    print("  %s  %s" % ("CONFORME" if condition else "ÉCART   ", nom))


def a_reporter(nom, texte):
    print("  À REPORTER  %s : %s" % (nom, texte))


def journal(v, h):
    """[y ; h] du journal pour un point du but (v ; h) du repère d'équipe."""
    return "[%s ; %s]" % (fr(-v, 2), fr(h, 2))


class Joueur:
    def __init__(self, nom, equipe, u, v, gardien=False, taille=180.0, reflexes=50.0, tir=50.0,
                 pied="droit", pied_faible=50.0, motif=None, vu=0.0, vv=0.0, vitesse=50.0):
        self.nom, self.equipe, self.u, self.v = nom, equipe, u, v
        self.gardien, self.taille, self.reflexes, self.tir = gardien, taille, reflexes, tir
        self.pied, self.pied_faible, self.motif = pied, pied_faible, motif
        self.vu, self.vv, self.vitesse = vu, vv, vitesse


class Scene:
    def __init__(self, tireur, autres):
        self.tireur = tireur
        self.joueurs = [tireur] + list(autres)
        self.gardien = None
        for j in autres:
            if j.gardien and j.equipe != tireur.equipe:
                self.gardien = j


class Tir:
    def __init__(self, vu, vv, vz, franchit, duree):
        self.vu, self.vv, self.vz, self.franchit, self.duree = vu, vv, vz, franchit, duree


# ---------------------------------------------------------------------------------------- R35, R51, R131, R132

def pression(t, joueurs):
    """R35 : adversaires de champ seulement, plafonnée à 1."""
    s = 0.0
    for j in joueurs:
        if j.equipe == t.equipe or j.gardien:
            continue
        part = 1.0 - math.hypot(j.u - t.u, j.v - t.v) / PRESSION_RAYON
        if part > 0.0:
            s += part
    return min(1.0, s)


def facteur_e(t, joueurs, sans_pression=False):
    """R51 : (1 + part_pression × pression) × (1 + part_course × course) × (base_technique − n(tir))."""
    p = 0.0 if sans_pression else pression(t, joueurs)
    vitesse_max = 5.0 + 4.0 * t.vitesse / 100.0                       # R7 (deplacement.*)
    allure = math.hypot(t.vu, t.vv) / vitesse_max
    return (1.0 + PART_PRESSION * p) * (1.0 + PART_COURSE * allure) * (BASE_TECHNIQUE - t.tir / 100.0)


def v_max_tir(t):
    return VITESSE_PLANCHER + t.tir / 100.0 * VITESSE_ETENDUE


def cote(t, v_a, j):
    """Produit vectoriel (tireur → point visé) × (tireur → joueur) : > 0 à DROITE de la droite, < 0 à gauche."""
    du, dv = L - t.u, v_a - t.v
    ru, rv = j.u - t.u, j.v - t.v
    return du * rv - dv * ru


def pied_du_tir(t, v_a, joueurs):
    """R132, 2 : pied faible si l'adversaire de champ le plus proche est à pression.rayon ou moins ET du côté fort.
    Plusieurs à la même distance : pied faible seulement s'ils sont tous strictement du côté fort."""
    adverses = [j for j in joueurs if j.equipe != t.equipe and not j.gardien]
    if not adverses:
        return "fort"
    d_min = min(math.hypot(j.u - t.u, j.v - t.v) for j in adverses)
    if d_min > PRESSION_RAYON:
        return "fort"
    for j in adverses:
        if math.hypot(j.u - t.u, j.v - t.v) != d_min:
            continue
        c = cote(t, v_a, j)
        if not (c > 0.0 if t.pied == "droit" else c < 0.0):
            return "fort"
    return "faible"


def dispersion(t, vitesse, pied, e, r131=True, r132=True):
    """R131 (et R132) : rend (σ_h, σ_v, surface). Éteinte : 4° × E et 3° × E (R54)."""
    if not r131:
        return ERREUR_ANGLE * e, ERREUR_HAUTEUR * e, None
    surface = "interieur" if vitesse <= PART_VITESSE_INTERIEUR * v_max_tir(t) else "cou_de_pied"
    t_surface = 1.0 if surface == "interieur" else FACTEUR_COU_DE_PIED
    f_h = f_v = 1.0
    if r132 and pied == "faible":
        q = 2.0 * (1.0 - t.pied_faible / 100.0)
        f_h = 1.0 + (PIED_FAIBLE_H - 1.0) * q
        f_v = 1.0 + (PIED_FAIBLE_V - 1.0) * q
    sigma_h = SIGMA_H_REF * (vitesse / VITESSE_REF) ** EXPOSANT_H * t_surface * f_h * e
    sigma_v = SIGMA_V_REF * (vitesse / VITESSE_REF) ** EXPOSANT_V * t_surface * f_v * e
    return sigma_h, sigma_v, surface


# ---------------------------------------------------------------------------------------- R54 : la trajectoire

def trajectoire(t, v_a, h_a, vitesse, sigma_h, sigma_v, z1, z2):
    """R54 comme dans TirEtGardien.Tirer : direction au sol tournée de z1 × σ_h (positif : vers la gauche du
    tireur), élévation du point visé tournée de z2 × σ_v. Rend un Tir ; « franchit » vaut None si la
    trajectoire ne coupe jamais le plan de la ligne de but."""
    du, dv = L - t.u, v_a - t.v
    au_sol = math.hypot(du, dv)
    a = math.radians(z1 * sigma_h)
    ca, sa = math.cos(a), math.sin(a)
    dir_u = (du * ca + dv * sa) / au_sol
    dir_v = (-du * sa + dv * ca) / au_sol
    en_ligne = math.hypot(au_sol, h_a)
    e = math.radians(z2 * sigma_v)
    ce, se = math.cos(e), math.sin(e)
    cos_el = (au_sol * ce - h_a * se) / en_ligne
    sin_el = (h_a * ce + au_sol * se) / en_ligne
    vu, vv, vz = vitesse * cos_el * dir_u, vitesse * cos_el * dir_v, vitesse * sin_el
    if vu > 0.0:
        duree = du / vu
        return Tir(vu, vv, vz, (t.v + vv * duree, max(0.0, vz * duree)), duree)
    return Tir(vu, vv, vz, None, math.inf)


def cadre(tr):
    """R56 : |y| < 3,66 et h < 2,44, au plan de la ligne de but."""
    return tr.franchit is not None and abs(tr.franchit[0]) < DEMI_BUT and tr.franchit[1] < BARRE


# ---------------------------------------------------------------------------------------- R55 : le contre

def entree_rayon(t, tr, j):
    """Instant (s) où le ballon, au sol, entre à tir.rayon_contre de j sur toute la trajectoire ; 0 s'il y est déjà."""
    fu, fv = t.u - j.u, t.v - j.v
    a = tr.vu * tr.vu + tr.vv * tr.vv
    c = fu * fu + fv * fv - RAYON_CONTRE * RAYON_CONTRE
    if c <= 0.0:
        return 0.0
    if a == 0.0:
        return None
    demi_b = fu * tr.vu + fv * tr.vv
    disc = demi_b * demi_b - a * c
    if disc < 0.0:
        return None
    s = (-demi_b - math.sqrt(disc)) / a
    return s if s >= 0.0 else None


def contre(t, tr, joueurs):
    """R55 sur la photo : le premier joueur de champ, autre que le tireur, dans lequel le ballon entre avant la
    ligne de but, ballon à hauteur de tête ou moins à l'entrée. Rend le joueur ou None."""
    premier, s_min = None, math.inf
    for j in joueurs:
        if j.gardien or j is t:
            continue
        s = entree_rayon(t, tr, j)
        if s is None or s > tr.duree:
            continue
        if max(0.0, tr.vz * s) > HAUTEUR_TETE:
            continue
        if s < s_min:
            premier, s_min = j, s
    return premier


# ---------------------------------------------------------------------------------------- R135, R69 : l'arrêt

def valeurs_gardien(g):
    n = g.reflexes / 100.0
    t_r = REACTION_LENTE - n * (REACTION_LENTE - REACTION_VIVE)
    v_p = PLONGEON_LENT + n * (PLONGEON_VIF - PLONGEON_LENT)
    taille = g.taille / 100.0
    r0 = PART_ENVERGURE * taille
    r_p = DEPLACEMENT_PLONGEON + PART_EXTENSION * taille
    return t_r, v_p, r0, r_p, (r_p - r0) / v_p


def couverture(g, t_g):
    t_r, v_p, r0, r_p, tau_p = valeurs_gardien(g)
    tau = t_g - t_r
    if tau <= 0.0:
        return r0
    if tau <= tau_p:
        return r0 + v_p * tau
    return r_p + VITESSE_LATERALE * (tau - tau_p)


def plan_du_gardien(t, tr, g):
    """R135, 1 et 2 : (t_g, v_b, h_b) au plan du gardien ; None s'il n'y a pas d'arrêt possible."""
    if g is None:
        return None
    a_g = L - g.u
    if L - t.u <= a_g or tr.vu <= 0.0:
        return None
    t_g = (g.u - t.u) / tr.vu            # = longueur parcourue / vitesse (vitesse constante)
    return t_g, t.v + tr.vv * t_g, max(0.0, tr.vz * t_g)


def arrete_r135(t, tr, g):
    plan = plan_du_gardien(t, tr, g)
    if plan is None:
        return False
    t_g, v_b, h_b = plan
    h_c = HAUTEUR_CENTRE_BASSE if g.motif == "fermeture_gardien" else HAUTEUR_CENTRE
    return math.hypot(v_b - g.v, h_b - h_c) <= couverture(g, t_g)


def arrete_r69(t, tr, g):
    if g is None or tr.franchit is None:
        return False
    return abs(tr.franchit[0] - g.v) <= PORTEE + PLONGEON * max(0.0, tr.duree - REACTION)


def issue(t, tr, joueurs, g, r135=True):
    if contre(t, tr, joueurs) is not None:
        return "contre"
    if not cadre(tr):
        return "non_cadre"
    return "arret" if (arrete_r135 if r135 else arrete_r69)(t, tr, g) else "but"


# ---------------------------------------------------------------------------------------- R133, R134

def sigmas(sc, v_a, vitesse, r131=True, r132=True, sans_pression=False):
    t = sc.tireur
    e = facteur_e(t, sc.joueurs, sans_pression)
    pied = pied_du_tir(t, v_a, sc.joueurs) if r132 else "fort"
    sh, sv, surface = dispersion(t, vitesse, pied, e, r131, r132)
    return sh, sv, surface, pied, e


def chance(sc, v_a, h_a, vitesse, r131=True, r132=True, r135=True, sans_contre=False, sans_pression=False, stats=None):
    """R133 : somme ENTIÈRE des poids des nœuds où B = 1 (cadré, pas arrêté, pas contré), dans cet ordre :
    les deux tests sans boucle d'abord, le contre (boucle sur les joueurs) ensuite. B est un « et » : l'ordre ne
    change pas la somme. p = bornerP(S / 10¹⁰)."""
    t = sc.tireur
    sh, sv, _surface, _pied, _e = sigmas(sc, v_a, vitesse, r131, r132, sans_pression)
    arrete = arrete_r135 if r135 else arrete_r69
    s = 0
    for i, z1 in enumerate(Z):
        for k, z2 in enumerate(Z):
            tr = trajectoire(t, v_a, h_a, vitesse, sh, sv, z1, z2)
            if not cadre(tr) or arrete(t, tr, sc.gardien):
                continue
            if not sans_contre:
                if stats is not None:
                    stats["contre"] += 1
                if contre(t, tr, sc.joueurs) is not None:
                    continue
            s += W[i] * W[k]
    return s


def p_de(s):
    return borner(s / float(UNITE), P_MIN, P_MAX)


def candidats(t):
    """R134 : v_A = m × (2k / (N − 1) − 1), écrit ainsi pour que les candidats soient exactement symétriques."""
    m = DEMI_BUT - MARGE_MIN
    vs = [m * (2.0 * k / (NOMBRE_DE_POINTS - 1) - 1.0) for k in range(NOMBRE_DE_POINTS)]
    hs = [0.0, 1.22, BARRE - MARGE_MIN]
    return [(v_a, h_a, part * v_max_tir(t)) for part in PARTS_DE_VITESSE for h_a in hs for v_a in vs]


def choisir(sc, **regles):
    """R134 : le plus grand p ; à égalité, la vitesse la plus forte, la hauteur la plus basse, le v_A le plus grand."""
    lignes = [(chance(sc, v_a, h_a, vit, **regles), v_a, h_a, vit) for (v_a, h_a, vit) in candidats(sc.tireur)]
    meilleur = max(lignes, key=lambda l: (p_de(l[0]), l[3], -l[2], l[1]))
    return meilleur, lignes


def ligne_de(lignes, v_a, h_a, vit):
    for l in lignes:
        if abs(l[1] - v_a) < 1e-9 and abs(l[2] - h_a) < 1e-9 and abs(l[3] - vit) < 1e-9:
            return l
    return None


def proba_fine(sc, v_a, h_a, vitesse, n=300, r135=True):
    """Probabilités « vraies » (sans grille) : z1, z2 au milieu de n tranches de même chance, plafonnés à ±3."""
    loi = NormalDist()
    zs = [max(-3.0, min(3.0, loi.inv_cdf((i + 0.5) / n))) for i in range(n)]
    t = sc.tireur
    sh, sv, _s, _p, _e = sigmas(sc, v_a, vitesse)
    compte = {"but": 0, "arret": 0, "non_cadre": 0, "contre": 0}
    for z1 in zs:
        for z2 in zs:
            compte[issue(t, trajectoire(t, v_a, h_a, vitesse, sh, sv, z1, z2), sc.joueurs, sc.gardien, r135)] += 1
    return {k: c / float(n * n) for k, c in compte.items()}


# ---------------------------------------------------------------------------------------- la Physique pas à pas

def entree_segment(x0, y0, x1, y1, px, py, rayon):
    """Copie de EntreeDansLeCercle (TirEtGardien.cs) : part du segment (0 à 1) où il entre dans le cercle."""
    dx, dy = x1 - x0, y1 - y0
    fx, fy = x0 - px, y0 - py
    a = dx * dx + dy * dy
    c = fx * fx + fy * fy - rayon * rayon
    if a == 0.0:
        return None if c > 0.0 else 0.0
    demi_b = fx * dx + fy * dy
    disc = demi_b * demi_b - a * c
    if disc < 0.0:
        return None
    r = math.sqrt(disc)
    entree, sortie = (-demi_b - r) / a, (-demi_b + r) / a
    if sortie < 0.0 or entree > 1.0:
        return None
    return 0.0 if entree < 0.0 else entree


def physique_pas_a_pas(t, tr, joueurs, g, r135=True):
    """Le vol pas par pas (JouerLeTir) : contre cherché segment par segment avec la hauteur à l'entrée, sortie
    par la ligne de but (ou ailleurs), puis R56 et l'arrêt. Joueurs figés. Rend l'issue."""
    for k in range(1, 400):
        s0, s1 = (k - 1) * DT, k * DT
        u0, v0 = t.u + tr.vu * s0, t.v + tr.vv * s0
        u1, v1 = t.u + tr.vu * s1, t.v + tr.vv * s1
        part_but, part_ailleurs = math.inf, math.inf
        if u1 >= L > u0:
            part_but = (L - u0) / (u1 - u0)
        if abs(v1) >= 34.0 > abs(v0):
            part_ailleurs = (34.0 - abs(v0)) / (abs(v1) - abs(v0))
        if u1 <= 0.0 < u0:
            part_ailleurs = min(part_ailleurs, u0 / (u0 - u1))
        part_sortie = min(part_but, part_ailleurs)
        p_min = math.inf
        for j in joueurs:
            if j.gardien or j is t:
                continue
            part = entree_segment(u0, v0, u1, v1, j.u, j.v, RAYON_CONTRE)
            if part is None or max(0.0, tr.vz * (s0 + part * DT)) > HAUTEUR_TETE:
                continue
            p_min = min(p_min, part)
        if p_min < math.inf and p_min <= part_sortie:
            return "contre"
        if part_sortie < math.inf:
            if part_but <= part_ailleurs and cadre(tr):
                return "arret" if (arrete_r135 if r135 else arrete_r69)(t, tr, g) else "but"
            return "non_cadre"
    return "sans_suite"


def test_exact(sc, v_a, h_a, vitesse):
    """Test de sens 8 : chacun des 196 nœuds, joué par la Physique pas à pas, donne l'issue B que la somme a comptée."""
    t = sc.tireur
    sh, sv, _s, _p, _e = sigmas(sc, v_a, vitesse)
    differents, s_physique = 0, 0
    for i, z1 in enumerate(Z):
        for k, z2 in enumerate(Z):
            tr = trajectoire(t, v_a, h_a, vitesse, sh, sv, z1, z2)
            b_somme = cadre(tr) and not arrete_r135(t, tr, sc.gardien) and contre(t, tr, sc.joueurs) is None
            b_physique = physique_pas_a_pas(t, tr, sc.joueurs, sc.gardien) == "but"
            if b_somme != b_physique:
                differents += 1
            if b_physique:
                s_physique += W[i] * W[k]
    return differents, s_physique


# ---------------------------------------------------------------------------------------- R136, R137, R68

def avancee(d, r137=True):
    if not r137:
        return AVANCEE_TIR
    return AVANCEE_TIR + (AVANCEE_LOIN - AVANCEE_TIR) * borner((d - DISTANCE_MAX) / (DISTANCE_LOIN - DISTANCE_MAX), 0.0, 1.0)


def borner_surface(u, v):
    return max(u, L - PROFONDEUR_SURFACE), borner(v, -DEMI_LARGEUR_SURFACE, DEMI_LARGEUR_SURFACE)


def cible_r136(bu, bv, r137=True):
    """R136 (et R137) : point de la bissectrice de l'angle poteau – ballon – poteau, à a de la ligne de but."""
    d = math.hypot(L - bu, bv)
    a = avancee(d, r137)
    if L - bu <= a:
        return borner_surface(L + a * (bu - L) / d, a * bv / d)
    gu, gv = L - bu, -DEMI_BUT - bv
    du_, dv_ = L - bu, DEMI_BUT - bv
    ng, nd = math.hypot(gu, gv), math.hypot(du_, dv_)
    bis_u, bis_v = gu / ng + du_ / nd, gv / ng + dv_ / nd
    s = (L - a - bu) / bis_u
    return borner_surface(bu + s * bis_u, bv + s * bis_v)


def cible_r68(bu, bv):
    d = math.hypot(L - bu, bv)
    return L + 2.0 * (bu - L) / d, 2.0 * bv / d


def dist(a, b):
    return math.hypot(a[0] - b[0], a[1] - b[1])


# ======================================================================================== les sections

def section_grille():
    print("R133 : LES POIDS DE LA GRILLE (cent-millièmes entiers) contre la loi normale coupée à ±3")
    loi = NormalDist()
    bornes = [(0.0, 0.5), (0.5, 1.0), (1.0, 1.5), (1.5, 2.0), (2.0, 2.5), (2.5, 3.0)]
    ecrits = (19146, 14988, 9185, 4406, 1654, 486)
    for (a, b), w in zip(bornes, ecrits):
        controle("masse de [%s ; %s]" % (fr(a, 1), fr(b, 1)), loi.cdf(b) - loi.cdf(a), w / 100000.0, 0.000005, 5)
    controle("masse au-delà de 3 (posée en ±3)", 1.0 - loi.cdf(3.0), 135 / 100000.0, 0.000005, 5)
    controle_vrai("somme des 14 poids entiers = 100 000 exactement (%d)" % sum(W), sum(W) == 100000)
    controle_vrai("poids symétriques (W[k] = W[13 − k]) et z symétriques", all(W[k] == W[13 - k] and Z[k] == -Z[13 - k] for k in range(14)))


def section_valeurs():
    print()
    print("SECTION 3 : gardien de taille 180, réflexes 50 ; tireur à 50, sans pression, à l'arrêt")
    g = Joueur("B1", "B", 103.0, 0.0, gardien=True)
    t_r, v_p, r0, r_p, tau_p = valeurs_gardien(g)
    controle("t_r (s)", t_r, 0.0995, 0.00005, 4)
    controle("v_p (m/s)", v_p, 3.5, 0.0005)
    controle("r0 (m)", r0, 0.90, 0.005, 2)
    controle("r_p (m)", r_p, 1.91, 0.005, 2)
    controle("τ_p (s)", tau_p, 0.289, 0.0005)
    t = Joueur("A10", "A", 89.0, 0.0)
    e = facteur_e(t, [t])
    controle("E", e, 1.0, 1e-12)
    sh, sv, s = dispersion(t, 18.0, "fort", e)
    controle("σ_h à 18 m/s (°)", sh, 2.0, 1e-9)
    controle("σ_v à 18 m/s (°)", sv, 0.7, 1e-9)
    controle_vrai("surface à 18 m/s : intérieur (%s)" % s, s == "interieur")
    sh, sv, s = dispersion(t, 23.0, "fort", e)
    controle("σ_h à 23 m/s (°)", sh, 2.77, 0.005, 2)
    controle("σ_v à 23 m/s (°)", sv, 1.42, 0.005, 2)
    controle_vrai("surface à 23 m/s : cou-de-pied (%s)" % s, s == "cou_de_pied")
    controle("v_max du tireur à 50 (m/s)", v_max_tir(t), 23.0, 1e-9)
    controle("seuil intérieur / cou-de-pied (m/s)", PART_VITESSE_INTERIEUR * v_max_tir(t), 20.93, 0.005, 2)
    t0 = Joueur("A", "A", 89.0, 0.0, pied_faible=0.0)
    controle("pied_faible 0 : F_h", dispersion(t0, 18.0, "faible", 1.0)[0] / 2.0, 1.74, 0.0005, 2)
    controle("pied_faible 0 : F_v", dispersion(t0, 18.0, "faible", 1.0)[1] / 0.7, 1.42, 0.0005, 2)


def tir_force(t, autres, v_a, h_a, vitesse, z1, z2, r131=True, r132=True):
    sc = Scene(t, autres)
    sh, sv, surface, pied, e = sigmas(sc, v_a, vitesse, r131, r132)
    tr = trajectoire(t, v_a, h_a, vitesse, sh, sv, z1, z2)
    return sc, tr, sh, sv, surface, pied, e


def section_s81_s82():
    print()
    print("S81 « la force disperse » : A10 en (94 ; 0), vise (v = +3,16 ; h = 1,0), tirages (−1 ; +1), gardien hors du but")
    gardien_hors = Joueur("B1", "B", 50.0, 30.0, gardien=True)
    cas = [
        ("vitesse 18", 18.0, [], True, 2.000, 0.700, 3.580, 1.153, "interieur", "but"),
        ("vitesse 23", 23.0, [], True, 2.773, 1.421, 3.745, 1.306, "cou_de_pied", "non_cadre"),
        ("sans-regle, 18", 18.0, [], False, 4.000, 3.000, 4.010, 1.644, None, "non_cadre"),
        ("sans-regle, 23", 23.0, [], False, 4.000, 3.000, 4.010, 1.644, None, "non_cadre"),
        ("pression (B4 figé en (93 ; 0)), 18", 18.0, [Joueur("B4", "B", 93.0, 0.0)], True, 3.500, 1.225, 3.901, 1.272, "interieur", "non_cadre"),
    ]
    for nom, vit, autres, r131, sh_e, sv_e, v_e, h_e, surf_e, issue_e in cas:
        t = Joueur("A10", "A", 94.0, 0.0)
        sc, tr, sh, sv, surface, pied, e = tir_force(t, autres + [gardien_hors], 3.16, 1.0, vit, -1.0, 1.0, r131=r131, r132=False)
        print(" %s : E = %s, σ = (%s ; %s), franchit %s au journal" % (nom, fr(e, 3), fr(sh, 3), fr(sv, 3), journal(*tr.franchit)))
        controle(nom + " : σ_h", sh, sh_e, 0.0006)
        controle(nom + " : σ_v", sv, sv_e, 0.0006)
        controle(nom + " : franchit v (m)", tr.franchit[0], v_e, 0.0015)
        controle(nom + " : franchit h (m)", tr.franchit[1], h_e, 0.0015)
        controle_vrai(nom + " : surface %s (écrit %s)" % (surface, surf_e), surface == surf_e)
        i = issue(t, tr, sc.joueurs, sc.gardien)
        controle_vrai(nom + " : issue %s (écrit %s)" % (i, issue_e), i == issue_e)
    t = Joueur("A10", "A", 94.0, 0.0)
    controle("S81 : parcours au sol jusqu'à la ligne (m)", math.hypot(11.0, 3.16), 11.44, 0.005, 2)
    controle("S81 pression : pression de B4 à 1 m", pression(t, [Joueur("B4", "B", 93.0, 0.0)]), 0.75, 1e-9, 2)

    print()
    print("S82 « le mauvais pied » : S81 à 18 m/s, B4 figé à 2 m (R131 et R132 allumées)")
    cas = [
        ("B4 à droite (94 ; +2), pied_faible 50", 2.0, 50.0, "faible", 4.110, 1.2705, 4.034, 1.286),
        ("variante gauche, B4 en (94 ; −2)", -2.0, 50.0, "fort", 3.000, 1.050, 3.794, 1.232),
        ("variante ambidextre, B4 à droite, pied_faible 100", 2.0, 100.0, "faible", 3.000, 1.050, 3.794, 1.232),
    ]
    for nom, vb4, pf, pied_e, sh_e, sv_e, v_e, h_e in cas:
        t = Joueur("A10", "A", 94.0, 0.0, pied_faible=pf)
        sc, tr, sh, sv, surface, pied, e = tir_force(t, [Joueur("B4", "B", 94.0, vb4), gardien_hors], 3.16, 1.0, 18.0, -1.0, 1.0)
        print(" %s : pied %s, E = %s, σ = (%s ; %s), franchit %s au journal" % (nom, pied, fr(e, 3), fr(sh, 3), fr(sv, 4), journal(*tr.franchit)))
        controle_vrai(nom + " : pied %s (écrit %s)" % (pied, pied_e), pied == pied_e)
        controle(nom + " : E", e, 1.5, 1e-9)
        controle(nom + " : σ_h", sh, sh_e, 0.0006)
        controle(nom + " : σ_v", sv, sv_e, 0.0006, 4)
        controle(nom + " : franchit v (m)", tr.franchit[0], v_e, 0.0015)
        controle(nom + " : franchit h (m)", tr.franchit[1], h_e, 0.0015)
        controle_vrai(nom + " : pas de contre par B4", contre(t, tr, sc.joueurs) is None)


def scene_s83(gardien_v=0.0, reflexes=50.0, defenseur=False):
    t = Joueur("A10", "A", 89.0, 0.0)
    autres = [Joueur("B1", "B", 103.0, gardien_v, gardien=True, reflexes=reflexes, motif="gardien")]
    if defenseur:
        autres.append(Joueur("B4", "B", 93.0, 0.79))
    return Scene(t, autres)


def decrire(meilleur):
    s, v_a, h_a, vit = meilleur
    return "v_A = %s, h_A = %s, vitesse = %s m/s, p = %s (somme %d), vise_but au journal %s" % (
        fr(v_a, 2), fr(h_a, 2), fr(vit, 1), fr(p_de(s), 4), s, journal(v_a, h_a))


def section_s83(stats_cout):
    print()
    print("S83 « il choisit son coin » : A10 en (89 ; 0), B1 en (103 ; 0), réflexes 50, taille 180")
    sc = scene_s83()
    t, g = sc.tireur, sc.gardien
    # Les nombres à la main du coin bas droit, tir exact.
    for vit, tg_e, c_e, issue_e in ((13.8, 1.03, 3.85, "arret"), (18.4, 0.78, 3.07, "arret"), (23.0, 0.62, 2.61, "but")):
        sh, sv, surface, _p, _e = sigmas(sc, 3.16, vit)
        tr = trajectoire(t, 3.16, 0.0, vit, sh, sv, 0.0, 0.0)
        t_g, v_b, h_b = plan_du_gardien(t, tr, g)
        if vit == 23.0:
            controle("v_b au plan du gardien (m)", v_b, 2.765, 0.0005)
            controle("Δ (m)", math.hypot(v_b, h_b - HAUTEUR_CENTRE), 2.94, 0.005, 2)
            controle("parcours jusqu'au plan (m)", t_g * vit, 14.27, 0.005, 2)
        controle("%s m/s : t_g (s)" % fr(vit, 1), t_g, tg_e, 0.005, 2)
        controle("%s m/s : C (m)" % fr(vit, 1), couverture(g, t_g), c_e, 0.005, 2)
        i = issue(t, tr, sc.joueurs, g)
        controle_vrai("%s m/s, tir exact : %s (écrit %s), surface %s" % (fr(vit, 1), i, issue_e, surface), i == issue_e)

    meilleur, lignes = choisir(sc, stats=stats_cout)
    print(" meilleur candidat : " + decrire(meilleur))
    controle_vrai("A10 frappe à 23 m/s, à ras de terre, coin droit (v_A = +3,16)",
                  abs(meilleur[1] - 3.16) < 1e-9 and meilleur[2] == 0.0 and abs(meilleur[3] - 23.0) < 1e-9)
    droite, gauche = ligne_de(lignes, 3.16, 0.0, 23.0), ligne_de(lignes, -3.16, 0.0, 23.0)
    controle_vrai("les deux coins bas sont à égalité exacte (sommes entières %d et %d)" % (droite[0], gauche[0]), droite[0] == gauche[0])
    controle("p du coin bas, 23 m/s (grille)", p_de(droite[0]), 0.3786, 0.0005, 4)
    bas18 = ligne_de(lignes, 3.16, 0.0, 18.4)
    controle("p du coin bas, 18,4 m/s (grille)", p_de(bas18[0]), 0.1499, 0.0005, 4)
    haut = max(l[0] for l in lignes if l[2] == BARRE - MARGE_MIN)
    mi = max(l[0] for l in lignes if l[2] == 1.22)
    print(" meilleur p en haut : %s ; à mi-hauteur : %s (deux nœuds sont à moins d'un millimètre de la limite C)" % (fr(p_de(haut), 4), fr(p_de(mi), 4)))
    controle("meilleur p en haut (grille, à la main)", p_de(haut), 0.292, 0.01)
    controle("meilleur p à mi-hauteur (grille, à la main)", p_de(mi), 0.252, 0.03)
    controle_vrai("ordre : bas > haut > mi-hauteur", droite[0] > haut > mi)
    fine23 = proba_fine(sc, 3.16, 0.0, 23.0)
    fine18 = proba_fine(sc, 3.16, 0.0, 18.4)
    print(" sans grille (300 × 300) : 23 m/s but %s, à côté %s ; 18,4 m/s but %s" % (
        fr(fine23["but"], 3), fr(fine23["non_cadre"], 3), fr(fine18["but"], 3)))
    controle("23 m/s : part de tirs à côté (sans grille)", fine23["non_cadre"], 0.27, 0.01, 2)
    controle("23 m/s : chance « vraie » de but (sans grille, à la main)", fine23["but"], 0.40, 0.02, 2)
    controle("18,4 m/s : chance « vraie » de but (sans grille, à la main)", fine18["but"], 0.18, 0.02, 2)

    print(" Test exact (196 nœuds, joueurs de champ figés, gardien qui décide) :")
    differents, s_phys = test_exact(sc, 3.16, 0.0, 23.0)
    controle_vrai("coin bas droit, 23 m/s : %d nœud(s) différent(s), somme Physique %d = somme %d" % (differents, s_phys, droite[0]),
                  differents == 0 and s_phys == droite[0])

    print()
    print(" Variante « defenseur » : B4 figé en (93 ; +0,79), sur la ligne du coin droit (y = −0,79 au journal)")
    sd = scene_s83(defenseur=True)
    controle("distance A10–B4 (m), au-delà de pression.rayon : ni pression ni pied faible", math.hypot(4.0, 0.79), 4.077, 0.0005)
    md, ld = choisir(sd)
    print(" meilleur candidat : " + decrire(md))
    controle_vrai("A10 choisit l'autre coin, à ras de terre, 23 m/s (v_A = −3,16, vise_but [3,16 ; 0])",
                  abs(md[1] + 3.16) < 1e-9 and md[2] == 0.0 and abs(md[3] - 23.0) < 1e-9)
    coin = ligne_de(ld, 3.16, 0.0, 23.0)
    sh, sv, _s, _p, _e = sigmas(sd, 3.16, 23.0)
    contres = sum(1 for z1 in Z for z2 in Z if contre(sd.tireur, trajectoire(sd.tireur, 3.16, 0.0, 23.0, sh, sv, z1, z2), sd.joueurs) is not None)
    print(" coin droit : p = %s ; %d nœuds sur 196 contrés" % (fr(p_de(coin[0]), 4), contres))
    controle_vrai("le coin droit est contré pour la plupart des nœuds (plus de 98)", contres > 98)
    controle_vrai("test de sens 6 : le défenseur ne fait pas monter le meilleur p", md[0] <= meilleur[0])
    differents, s_phys = test_exact(sd, 3.16, 0.0, 23.0)
    controle_vrai("test exact avec contre (coin droit) : %d nœud(s) différent(s), somme Physique %d = somme %d" % (differents, s_phys, coin[0]),
                  differents == 0 and s_phys == coin[0])

    print()
    print(" Variante « gardien-decale » : B1 en (103 ; +1,5) (y = −1,5 au journal)")
    mg, _l = choisir(scene_s83(gardien_v=1.5))
    print(" meilleur candidat : " + decrire(mg))
    controle_vrai("A10 choisit le côté ouvert : v_A < 0, vise_but en y > 0", mg[1] < 0.0)

    print()
    m80, _l = choisir(scene_s83(reflexes=80.0))
    m20, _l = choisir(scene_s83(reflexes=20.0))
    print(" Variantes « reflexes-80 » / « reflexes-20 » : meilleur p %s / %s" % (fr(p_de(m80[0]), 4), fr(p_de(m20[0]), 4)))
    controle_vrai("p du meilleur candidat strictement plus petit à 80 qu'à 20", m80[0] < m20[0])


def section_s84():
    print()
    print("S84 « le gardien suit la bissectrice » : ballon conduit de (90 ; −15) à (90 ; +15) à 5 m/s (0,5 m par pas)")
    c = cible_r136(90.0, 0.0)
    controle("cible, ballon en (90 ; 0) : u", c[0], 103.0, 1e-9)
    controle("cible, ballon en (90 ; 0) : v", c[1], 0.0, 1e-9)
    glisse = cible_r136(90.0, 0.5)[1] - cible_r136(90.0, -0.5)[1]
    controle("glissement de la cible par mètre de ballon, au centre", glisse, 0.182, 0.002)
    controle("vitesse de la cible au centre (m/s)", glisse * 5.0, 0.91, 0.01, 2)
    entre = True
    for k in range(0, 61):
        bv = -15.0 + 0.5 * k
        cu, cv = cible_r136(90.0, bv)
        centre = bv * (L - cu) / (L - 90.0)
        if bv > 0.0 and not (centre - 1e-9 <= cv <= DEMI_BUT):
            entre = False
        if bv < 0.0 and not (-DEMI_BUT <= cv <= centre + 1e-9):
            entre = False
    controle_vrai("la cible est toujours entre la droite centre–ballon et le poteau le plus proche du ballon", entre)
    for libelle, attribut_vitesse in (("gardien provisoire, 5 m/s (R139 éteinte)", 0.0), ("R139 allumée, vitesse 50 : 7 m/s", 50.0)):
        depart = cible_r136(90.0, -15.0)
        g = course.Joueur(depart[0], depart[1], 0.0, 0.0, attribut_vitesse, 50.0)
        pire = 0.0
        for k in range(1, 61):
            cible = cible_r136(90.0, -15.0 + 0.5 * (k - 1))            # la photo du pas k : l'état du pas k − 1
            course.pas_nouveau(g, cible, ALLURE_GARDIEN, GRAND, GRAND)
            if k >= 10:
                suivante = cible_r136(90.0, -15.0 + 0.5 * k)
                pire = max(pire, dist((g.x, g.y), cible), dist((g.x, g.y), suivante))
        print(" %s : écart le plus grand à sa cible, à partir du pas 10 : %s m" % (libelle, fr(pire, 3)))
        controle_vrai(libelle + " : après la première seconde, à 0,2 m ou moins de sa cible", pire <= 0.2)
    r68 = cible_r68(90.0, 15.0)
    print(" sans-regle (R68), ballon en (90 ; +15) : cible (%s ; %s), sur la droite centre–ballon" % (fr(r68[0], 2), fr(r68[1], 2)))


def section_s85():
    print()
    print("S85 « l'attaquant seul » : A9 déplacé par la situation de (93 ; 0) vers le but, 0,56 m par pas ; B1 tient en (103 ; 0)")
    for nom, r138, pas_seul in (("R138 allumée", True, False), ("variante pas-seul (B4 à 1 m derrière A9)", True, True), ("sans-regle", False, False)):
        g = course.Joueur(103.0, 0.0, 0.0, 0.0, 0.0, 50.0)
        motifs = []
        for k in range(1, 18):
            a9 = (93.0 + 0.56 * (k - 1), 0.0)                             # photo du pas k
            b4 = (a9[0] - 1.0, 0.0) if pas_seul else None
            d = dist((g.x, g.y), a9)
            seul = b4 is None or dist(b4, a9) > dist((g.x, g.y), a9)
            if r138 and d <= DISTANCE_FERMETURE and seul:
                motifs.append((k, "fermeture_gardien", d))
                cible = borner_surface(a9[0], a9[1])
            else:
                motifs.append((k, "gardien", d))
                cible = cible_r136(a9[0], a9[1]) if r138 else cible_r68(a9[0], a9[1])
            course.pas_nouveau(g, cible, 1.0 if motifs[-1][1] == "fermeture_gardien" else ALLURE_GARDIEN, GRAND, GRAND)
        fermetures = [k for k, m, _d in motifs if m == "fermeture_gardien"]
        premier = fermetures[0] if fermetures else None
        print(" %s : premier pas en fermeture_gardien : %s ; distance lue à ce pas : %s m" % (
            nom, premier, fr(motifs[premier - 1][2], 2) if premier else "—"))
        if nom == "R138 allumée":
            controle("premier pas en fermeture_gardien", premier, 14, 0, 0)
            controle("distance lue sur la photo de ce pas (m)", motifs[premier - 1][2] if premier else None, 2.72, 0.005, 2)
            controle("distance lue sur la photo du pas d'avant (m)", motifs[premier - 2][2] if premier else None, 3.28, 0.005, 2)
            controle_vrai("aucun pas entre les deux : fermeture à chaque pas ensuite", premier is not None and fermetures == list(range(premier, 18)))
        else:
            controle_vrai(nom + " : jamais en fermeture", premier is None)


def section_s86():
    print()
    print("S86 « la passe en profondeur » : positions calées par le programme")
    global ECARTS
    try:
        import ballon
        import course_sol as cs
        import defense
    except Exception as erreur:      # noqa: BLE001
        ECARTS += 1
        print("  ÉCART     modules ballon / course_sol / defense introuvables : %s" % erreur)
        return
    r_att = defense.reaction_en_pas(50)

    def acces(pos, vit, acc, reaction, traj):
        j = course.Joueur(pos[0], pos[1], 0.0, 0.0, vit, acc)
        k, _att, _nw = cs.point_retouche(j, traj[reaction:])
        if k is None:
            return None, None
        return reaction + k, traj[reaction + k]

    a6, b1 = (72.0, -18.0), (103.0, 0.0)
    trouve = None
    for pu in (92.0, 94.0, 96.0, 98.0):
        for pv in (-6.0, -2.0, 2.0, 6.0, 10.0):
            d = dist(a6, (pu, pv))
            direction = ((pu - a6[0]) / d, (pv - a6[1]) / d)
            v0 = ballon.vitesse_de_frappe(d, "nouveau", 9.0)
            traj, _vit = cs.trajectoire(a6, direction, v0, 80)
            k_b, q_b = acces(b1, 0.0, 50.0, r_att, traj)
            if k_b is None or not (L - PROFONDEUR_SURFACE <= q_b[0] < L and abs(q_b[1]) <= DEMI_LARGEUR_SURFACE):
                continue
            if any(p[0] >= L for p in traj[:k_b + 1]):
                continue
            d_b = dist(b1, q_b)
            if d_b < 6.0:
                continue
            n = (-direction[1], direction[0])
            if n[0] * (b1[0] - q_b[0]) + n[1] * (b1[1] - q_b[1]) > 0.0:
                n = (-n[0], -n[1])
            loin = (q_b[0] + n[0] * (d_b + 4.0), q_b[1] + n[1] * (d_b + 4.0))
            pres = (q_b[0] + n[0] * (d_b - 4.0), q_b[1] + n[1] * (d_b - 4.0))
            if not (loin[0] <= 103.0 and pres[0] <= 103.0 and abs(loin[1]) < 34.0 and abs(pres[1]) < 34.0):
                continue
            k_loin, _q = acces(loin, 50.0, 50.0, r_att, traj)
            k_pres, _q = acces(pres, 50.0, 50.0, r_att, traj)
            if (k_loin is None or k_loin - k_b >= 3) and k_pres is not None and k_b - k_pres >= 3:
                trouve = (pu, pv, d, v0, traj, k_b, q_b, d_b, loin, pres, k_loin, k_pres)
                break
        if trouve:
            break
    controle_vrai("une mise en place est trouvée (écart d'au moins 3 pas dans les deux variantes)", trouve is not None)
    if not trouve:
        return
    pu, pv, d, v0, traj, k_b, q_b, d_b, loin, pres, k_loin, k_pres = trouve
    a_reporter("A6, passeur", "(%s ; %s), passe au sol vers le point (%s ; %s), %s m, frappée à %s m/s (R52, arrivée 9 m/s)" % (
        fr(a6[0], 2), fr(a6[1], 2), fr(pu, 1), fr(pv, 1), fr(d, 2), fr(v0, 2)))
    a_reporter("B1", "(103 ; 0), gardien provisoire (5 m/s ; 4 m/s²), réaction %d pas comme A9 (simplification)" % r_att)
    a_reporter("point d'accès de B1", "(%s ; %s), ballon au pas %d, à %s m de B1, dans sa surface" % (fr(q_b[0], 2), fr(q_b[1], 2), k_b, fr(d_b, 2)))
    a_reporter("A9 (4 m plus loin)", "(%s ; %s) : point d'accès au pas %s" % (fr(loin[0], 2), fr(loin[1], 2), k_loin))
    a_reporter("A9, variante attaquant-devant (4 m plus près)", "(%s ; %s) : point d'accès au pas %s" % (fr(pres[0], 2), fr(pres[1], 2), k_pres))
    a_reporter("hors-jeu", "ajouter B5 figé en (104 ; −30) : B1 (u = 103) est l'avant-dernier défenseur, A9 est en deçà")
    # Ce que changent les deux points à préciser (réaction du gardien, R139) : affiché, non contrôlé.
    for libelle, vit, reaction in (("R139 allumée (7 m/s)", 50.0, r_att), ("réaction du gardien 3 pas (gardien_provisoire.niveau)", 0.0, 3)):
        kb2, _q = acces(b1, vit, 50.0, reaction, traj)
        print("  pour mémoire, %s : accès de B1 au pas %s (A9 loin : %s ; A9 près : %s)" % (libelle, kb2, k_loin, k_pres))


def section_s87():
    print()
    print("S87 « ballon loin » (R137)")
    a = avancee(45.0)
    controle("ballon en (60 ; 0), 45 m : avancée a (m)", a, 8.34, 0.005, 2)
    controle("cible de B1 : u", cible_r136(60.0, 0.0)[0], 96.66, 0.005, 2)
    controle("ballon en (40 ; 0), 65 m : avancée a (m)", avancee(65.0), 13.1, 1e-9, 2)
    controle("cible de B1 : u", cible_r136(40.0, 0.0)[0], 91.9, 1e-9, 2)
    controle("ballon en (90 ; 0), 15 m : avancée a (m), R137 sans effet sous 35 m", avancee(15.0), 2.0, 1e-9, 2)


def section_exemples():
    print()
    print("EXEMPLE 2 (section 7, la scène de S85) : A9 en (95 ; 0), B1 en fermeture en (96 ; 0), tir exact au coin bas droit, 23 m/s")
    t = Joueur("A9", "A", 95.0, 0.0)
    for motif, delta_e, issue_e in (("fermeture_gardien", 0.59, "arret"), ("gardien", 1.05, "but")):
        g = Joueur("B1", "B", 96.0, 0.0, gardien=True, motif=motif)
        tr = trajectoire(t, 3.16, 0.0, 23.0, 2.77, 1.42, 0.0, 0.0)
        t_g, v_b, h_b = plan_du_gardien(t, tr, g)
        h_c = HAUTEUR_CENTRE_BASSE if motif == "fermeture_gardien" else HAUTEUR_CENTRE
        if motif == "gardien":
            controle("t_g (s)", t_g, 0.05, 0.005, 2)
            controle("C = r0 (m)", couverture(g, t_g), 0.90, 0.005, 2)
            controle("v_b (m)", v_b, 0.32, 0.005, 2)
        controle("motif %s : Δ (m)" % motif, math.hypot(v_b - g.v, h_b - h_c), delta_e, 0.005, 2)
        i = issue(t, tr, [t, g], g)
        controle_vrai("motif %s : %s (écrit %s)" % (motif, i, issue_e), i == issue_e)

    print()
    print("EXEMPLE 3 : A10 à 28 m dans l'axe, (77 ; 0), B1 en (103 ; 0), 23 m/s")
    t = Joueur("A10", "A", 77.0, 0.0)
    g = Joueur("B1", "B", 103.0, 0.0, gardien=True, motif="gardien")
    coin = trajectoire(t, DEMI_BUT, BARRE, 23.0, 0.0, 0.0, 0.0, 0.0)
    t_g, v_b, h_b = plan_du_gardien(t, coin, g)
    controle("tir vers le coin haut : t_g (s)", t_g, 1.14, 0.005, 2)
    controle("tir vers le coin haut : C (m)", couverture(g, t_g), 4.18, 0.005, 2)
    controle("Δ le plus grand du cadre (m)", math.hypot(v_b, h_b - HAUTEUR_CENTRE), 3.63, 0.005, 2)
    axe = trajectoire(t, 0.0, 0.0, 23.0, 0.0, 0.0, 0.0, 0.0)
    c_min = couverture(g, plan_du_gardien(t, axe, g)[0])
    controle("C le plus petit (tir à ras de terre dans l'axe) (m)", c_min, 4.14, 0.005, 2)
    controle_vrai("C le plus petit > Δ le plus grand : tout tir cadré est arrêté", c_min > math.hypot(v_b, h_b - HAUTEUR_CENTRE))
    sc = Scene(t, [g])
    m, lignes = choisir(sc)
    controle_vrai("sur la grille, les 81 candidats ont une somme nulle (p = 0,05 partout)", all(l[0] == 0 for l in lignes))
    print(" le choix se fait alors par l'ordre fixe seul : " + decrire(m))

    print()
    print("TEST DE SENS 3 : tir central à 11 m contre tir à 25 m excentré de 15 m (gardien sur la bissectrice)")
    t11 = Joueur("A10", "A", 94.0, 0.0)
    m11, _l = choisir(Scene(t11, [Joueur("B1", "B", 103.0, 0.0, gardien=True, motif="gardien")]))
    c25 = cible_r136(85.0, 15.0)
    t25 = Joueur("A10", "A", 85.0, 15.0)
    m25, _l = choisir(Scene(t25, [Joueur("B1", "B", c25[0], c25[1], gardien=True, motif="gardien")]))
    print(" p à 11 m : %s ; p à 25 m : %s" % (fr(p_de(m11[0]), 4), fr(p_de(m25[0]), 4)))
    controle_vrai("p à 11 m dans l'axe > p à 25 m excentré", p_de(m11[0]) > p_de(m25[0]))


def section_cout(stats):
    print()
    print("COÛT DE LA GRILLE (pour tech-moteur-physique)")
    nb = len(candidats(Joueur("A", "A", 89.0, 0.0)))
    print("  %d candidats × 196 nœuds = %d trajectoires par évaluation de l'option tir" % (nb, nb * 196))
    print("  S83 : tests de contre faits après les deux tests sans boucle (cadré, arrêt) : %d sur %d (%s %%)" % (
        stats["contre"], nb * 196, fr(100.0 * stats["contre"] / (nb * 196), 1)))


def main():
    print("CHANTIER 2, LE TIR ET LE GARDIEN (R131 à R139). Repère (u ; v) de l'équipe A ; journal : y = −v.")
    section_grille()
    section_valeurs()
    section_s81_s82()
    stats = {"contre": 0}
    section_s83(stats)
    section_s84()
    section_s85()
    section_s86()
    section_s87()
    section_exemples()
    section_cout(stats)
    print()
    if ECARTS == 0:
        print("RÉSULTAT : aucun écart. Les valeurs écrites dans la spécification sont celles du calcul.")
        return 0
    print("RÉSULTAT : %d ÉCART(S). Le programme fait foi : corriger les lignes de la spécification signalées ci-dessus." % ECARTS)
    return 1


if __name__ == "__main__":
    sys.exit(main())
