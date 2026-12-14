#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Protéger l'axe et le but (R97 à R101, 2026-12-13, retouche du 2026-12-14) : recalcul des positions attendues des
situations S49, S50, S51 et S60 de specs/moteur-de-match/01-etapes-1-2.md, à partir des règles écrites, puis pas par
pas (0,1 s).

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/proteger_axe.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise course.py (R8, la course du joueur).

ÉTAT AU 2026-12-14, À LIRE : écrit par design-technique, qui n'a aucun outil pour exécuter un programme.
La version du tour 1 de la retouche (preneurs, kz, ligne qui descend uL, condition « uT < uB » retirée, F à dK au
moins du ballon, recul mesuré depuis la ligne, allure de R97 ; S60 ; variante « ballon-bas » de S50) a été lancée
par le CEO : « aucun écart » (proteger_axe-sortie.txt).
CETTE VERSION (tour 2 de la retouche : dans R100, F n'est plus pris à dK au moins du ballon mais à
defense.distance_cadrage, 2 m, au moins ; nombres de « ballon-bas », de « même côté » et de « ligne proche du
ballon » passés de À REPORTER à CONFORME / ÉCART) N'A JAMAIS ÉTÉ LANCÉE. À lancer par le CEO ; en cas d'ÉCART ou
d'erreur, rendre la sortie à design-technique.

Le programme sait jouer les deux moteurs : « retouche=False » est le moteur du 13 (celui de la version précédente
du programme, sans rien de la retouche), « retouche=True » celui du 14. C'est aussi la lecture retenue pour
l'interrupteur de test « sans la retouche du 14 » : tout ce qui est daté du 14 est éteint.

Ce qu'on doit voir :
- pour chaque situation, la position attendue de chaque défenseur, son motif, et « dans le triangle : oui / non » ;
- des lignes CONFORME / ÉCART : une valeur écrite dans la spécification, comparée à ce que le programme calcule.
  Les positions de S49 à S51 sont contrôlées AVEC la retouche : elles ne doivent pas avoir bougé ;
- des lignes À REPORTER : des valeurs que personne n'a calculées par programme (les pas de pose avec l'allure 1,
  les cas que la retouche change). Elles ne sont comparées à rien ; quand un nombre fait à la main existe, la
  ligne le rappelle (« attendu à la main ») ;
- en dernière ligne, « RÉSULTAT : aucun écart » ou « RÉSULTAT : N écart(s) ».

D'où viennent les valeurs : jeu/donnees/reglages/agents.json. La valeur axe.part_prise n'y est pas encore (elle y
entrera avec le code) : le programme prend celles du fichier si elles y sont, sinon les valeurs de départ du
tableau des valeurs de la spécification, recopiées plus bas.

Deux parties par situation :
1. LA CIBLE : la position visée, calculée une fois sur l'état de départ (géométrie pure) ;
2. PAS PAR PAS : les joueurs courent (R8, course.py), la désignation est refaite tous les defense.periode pas sur
   les positions RÉELLES (R75), les cibles sont recalculées à chaque pas. C'est cette partie qui dit où sont les
   joueurs à la fin de la durée de la situation, et si un joueur change de rôle en route.

Les lectures que ce programme suppose (à corriger ici si la spécification les tranche autrement) :
- repère de l'équipe A, qui défend le but en u = 0 ; centre du but (0 ; 0), poteaux en v = −3,66 et +3,66 ;
- le porteur B9 est figé, le ballon est tenu, et le ballon est à la position du porteur (B = porteur) ; les autres
  adversaires (B10 dans S60) sont figés ;
- défenseurs : attributs à 50, tous les curseurs et consignes au cran 3 sauf écart écrit ; R23 et R24 ne changent
  donc rien (s = 0) ;
- la ligne défensive (R77) n'existe que si la situation la donne (« ligne », « meneur ») : seule la variante
  « ballon-bas » de S50 en a une. Sans ligne, R77 ne fait rien et le recul d'un fermeur se mesure depuis son
  propre u visé (formule du tour 3) ;
- R78 (marquage) est joué quand la situation a un adversaire autre que le porteur (S60) ; ailleurs il ne joue pas ;
- désignation (R75) au pas 1, puis tous les defense.periode pas ; candidats : ceux qui ont le porteur dans leur
  rayon de sortie, position réelle, borne comprise ; à attributs égaux le plus petit temps d'accès est la plus
  petite distance ; à égalité, le plus petit numéro. R106 (joueur dépassé) n'est pas rejouée ;
- en zone de danger, le défenseur désigné vise la cible de R98 à chaque pas ;
- « dans le triangle » : comme LePorteurDecide.cs (DansLeTriangle), bords compris ;
- entrée progressive (R97) : h = borner01((axe.distance_danger − dB) / axe.marge_entree) ; cible = C0 + h × (C1 − C0) ;
- deux moitiés du but (R100) : si F1 et F2 ont leur G* dans la même moitié, F2 reçoit la borne de l'autre moitié,
  son F et son q sont recalculés, son écart n'est pas retesté.

Lectures de la retouche du 14 (reprises dans la note de relecture du 2026-12-14, dans la spécification) :
- ordre des rôles : désigné, preneurs, couvreur, fermeurs ; un joueur a au plus un rôle ;
- preneur : choisi sur sa position visée après R99 et R77, AVANT R78 ; sa cible part de cette même position :
  T + kz × (M − T), kz = k + g × axe.part_prise × (1 − k) ; pour un membre de la ligne, seule v change ;
- couvreur : choisi parmi les joueurs qui ne sont ni désigné ni preneur, sur leur position visée après R78 ;
- fermeur : la condition « uT < uB » est retirée ; un joueur visé à hauteur du ballon ou plus haut vise ±3,66
  (ou 0) avant bornage ; F est pris sur le segment [B, G*] à defense.distance_cadrage (2 m) ou plus de B (G* si
  le segment est plus court) : décision du tour 2 de la retouche, qui remplace « à dK ou plus de B » ; l'écart
  se mesure à ce F ; le plancher vaut pour F seulement (la cible, retenue par q ou h, peut être plus près) ;
- recul : uMin = min(uT ; uL) − axe.recul_max ; q = 1 si uF ≥ uMin, sinon (uT − uMin) / (uT − uF) ;
- la ligne : uL = uM − h × (uM − min(uM ; max(uB ; 5,5))) ;
- allure de R97 : a = aR28 + h × (1 − aR28) pour le preneur, le couvreur, le fermeur (le rôle compte, pas le
  motif), et pour le membre de la ligne quand uL < uM et que sa position réelle est plus haute que uL.

Limites, dites telles quelles : un porteur figé seulement ; pas de duel, pas de tacle (R80 et R102 ne sont pas
rejouées) ; AUCUNE PASSE n'est rejouée : la variante « passe » de S60 n'est chiffrée que par sa géométrie à la
réception (joueurs supposés posés), les pas sont à lire dans le jeu une fois codé. Hors de la zone de danger ET
dans la bande d'entrée (h < 1), un défenseur désigné est supposé « cadrer » (les trois notes de R76 ne sont pas
calculées : le programme l'écrit s'il passe par là). Le ballon mort (point 57) n'est pas rejoué.
"""

import json
import math
import os
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, ICI)
import course  # noqa: E402

RACINE = os.path.normpath(os.path.join(ICI, "..", "..", ".."))
fr = course.fr
borner = course.borner
controle = course.controle
controle_vrai = course.controle_vrai

DEMI_BUT = 3.66          # demi-largeur du but : constante du terrain
SURFACE = 16.5           # profondeur de la surface : constante du terrain (R97)
SURFACE_DE_BUT = 5.5     # profondeur de la surface de but : constante du terrain (R99, retouche du 14)
LONGUEUR, LARGEUR = 105.0, 68.0
TOLERANCE = 0.006        # les positions de la spécification sont écrites au centimètre

# Valeurs de départ des réglages axe.* (tableau des valeurs de la spécification ; axe.part_prise : retouche du 14).
DEPART_AXE = {
    "axe.marge_entree": 3.0,
    "axe.recul_max": 1.0,
    "axe.distance_danger": 25.0,
    "axe.part_interieur": 0.5,
    "axe.part_resserrement": 0.3,
    "axe.rayon_fermeture": 8.0,
    "axe.nombre_fermeurs": 2,
    "axe.part_cone": 0.5,
    "axe.distance_couverture": 4.0,
    "axe.part_prise": 0.5,
}


def lire_reglages():
    chemin = os.path.join(RACINE, "jeu", "donnees", "reglages", "agents.json")
    with open(chemin, encoding="utf-8") as fichier:
        lus = {nom: fiche["valeur"] for nom, fiche in json.load(fichier)["valeurs"].items()}
    reglages = dict(DEPART_AXE)
    reglages.update(lus)
    absents = [nom for nom in DEPART_AXE if nom not in lus]
    return reglages, absents


R, ABSENTS = lire_reglages()


# ---------------------------------------------------------------------------------------- outils

def dist(a, b):
    return math.hypot(a[0] - b[0], a[1] - b[1])


def ecrire(p, decimales=2):
    return "(%s ; %s)" % (fr(p[0], decimales), fr(p[1], decimales))


def jr(p):
    """Du repère de l'équipe A (u ; v) au repère du journal (x ; y), celui de course.py."""
    return (p[0] - LONGUEUR / 2.0, 0.0 - p[1])


def uv(x, y):
    return (x + LONGUEUR / 2.0, 0.0 - y)


def s(cran):
    return (cran - 3) / 2.0


def vers(a, b, longueur):
    """Le point à « longueur » de a, sur le segment [a, b] (b lui-même si le segment est plus court)."""
    d = dist(a, b)
    if d <= longueur:
        return b
    return (a[0] + (b[0] - a[0]) * longueur / d, a[1] + (b[1] - a[1]) * longueur / d)


def proche_sur_segment(p, a, b, d_min=0.0):
    """
    Le point du segment [a, b] le plus proche de p. Rend (point, distance de p à ce point).
    Retouche du 14 (R100 ; d_min = defense.distance_cadrage depuis le tour 2) : avec « d_min » > 0, le point est
    pris parmi ceux qui sont à d_min ou plus de a ;
    si le segment est plus court que d_min (ou de cette longueur), c'est b. Avec d_min = 0, le calcul est
    exactement celui d'avant.
    """
    du, dv = b[0] - a[0], b[1] - a[1]
    carre = du * du + dv * dv
    bas = 0.0
    if d_min > 0.0:
        longueur = math.sqrt(carre)
        if longueur <= d_min:
            return b, dist(p, b)
        bas = d_min / longueur
    t = borner(((p[0] - a[0]) * du + (p[1] - a[1]) * dv) / carre, bas, 1.0) if carre > 0.0 else 0.0
    q = (a[0] + t * du, a[1] + t * dv)
    return q, dist(p, q)


def dans_le_triangle(p, tireur):
    """Comme DansLeTriangle de LePorteurDecide.cs : triangle tireur – deux poteaux, bords compris."""
    a, b, c = tireur, (0.0, -DEMI_BUT), (0.0, DEMI_BUT)
    d1 = (p[0] - b[0]) * (a[1] - b[1]) - (a[0] - b[0]) * (p[1] - b[1])
    d2 = (p[0] - c[0]) * (b[1] - c[1]) - (b[0] - c[0]) * (p[1] - c[1])
    d3 = (p[0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (p[1] - a[1])
    negatif = d1 < 0.0 or d2 < 0.0 or d3 < 0.0
    positif = d1 > 0.0 or d2 > 0.0 or d3 > 0.0
    return not (negatif and positif)


def oui_non(vrai):
    return "oui" if vrai else "NON"


def meme(a, b, tolerance=TOLERANCE):
    return abs(a[0] - b[0]) <= tolerance and abs(a[1] - b[1]) <= tolerance


def controle_point(nom, obtenu, attendu):
    controle(nom + ", u", obtenu[0], attendu[0], TOLERANCE, 2)
    controle(nom + ", v", obtenu[1], attendu[1], TOLERANCE, 2)


# ---------------------------------------------------------------------------------------- R97 à R101

def zone_de_danger(ballon, r):
    """R97 : rend (en zone, intensité g, dB)."""
    db = dist(ballon, (0.0, 0.0))
    danger = r["axe.distance_danger"]
    if db > danger:
        return False, 0.0, db
    if danger <= SURFACE:
        return True, 1.0, db
    return True, borner((danger - db) / (danger - SURFACE), 0.0, 1.0), db


def part_entree(ballon, r):
    """R97, tour 2 : h, la part d'entrée (0 à l'entrée de la zone, 1 une fois entré de axe.marge_entree)."""
    db = dist(ballon, (0.0, 0.0))
    danger, marge = r["axe.distance_danger"], r["axe.marge_entree"]
    if db > danger:
        return 0.0
    if marge <= 0.0:
        return 1.0
    return borner((danger - db) / marge, 0.0, 1.0)


def melange(c0, c1, h):
    """R97, tour 2 : C0 + h × (C1 − C0). À h = 1, C1 tel quel ; à h = 0, C0 tel quel."""
    if h >= 1.0:
        return c1
    if h <= 0.0:
        return c0
    return (c0[0] + h * (c1[0] - c0[0]), c0[1] + h * (c1[1] - c0[1]))


def resserrer(t, ballon, g, r):
    """R99 : le v se rapproche de la droite ballon – centre du but ; le u ne change pas."""
    u, v = t
    v_ligne = ballon[1] if ballon[0] == 0.0 else ballon[1] * borner(u / ballon[0], 0.0, 1.0)
    return (u, v_ligne + (v - v_ligne) * (1.0 - r["axe.part_resserrement"] * g))


def u_de_la_ligne(u_meneur, ballon, h):
    """R99, retouche du 14 : uL = uM − h × (uM − min(uM ; max(uB ; 5,5)))."""
    return u_meneur - h * (u_meneur - min(u_meneur, max(ballon[0], SURFACE_DE_BUT)))


def point_interieur(porteur, r):
    """R98 : Gi, le point de la ligne de but vers lequel le défenseur désigné cadre."""
    return (0.0, 0.0 - borner(porteur[1], -DEMI_BUT, DEMI_BUT) * r["axe.part_interieur"])


def cadrage_interieur(porteur, r):
    """R98 : la cible du défenseur désigné en zone de danger."""
    return vers(porteur, point_interieur(porteur, r), r["defense.distance_cadrage"])


def distance_du_couvreur(ballon, r):
    """R101 : dK. Calculée sur le ballon seul. (Depuis le tour 2 de la retouche, R100 ne la lit plus.)"""
    db = dist(ballon, (0.0, 0.0))
    return min(r["defense.distance_cadrage"] + r["axe.distance_couverture"], (r["defense.distance_cadrage"] + db) / 2.0)


def point_de_couverture(ballon, r):
    """R101 : K. « vers » rend le centre du but si dK dépasse dB (précision du 2026-12-13)."""
    return vers(ballon, (0.0, 0.0), distance_du_couvreur(ballon, r))


def part_de_marquage(r, cran=3):
    """R78 : k = marquage.part_base × (1 + s(serrage_marquage))."""
    return r["marquage.part_base"] * (1.0 + s(cran))


def point_de_marquage(x, r):
    """R78 : M, à marquage.distance de X sur le segment X – centre du but (le centre si X en est plus près)."""
    return vers(x, (0.0, 0.0), r["marquage.distance"])


def v_vise_par(t, ballon):
    """
    R100 : l'endroit de la ligne de but que le ballon viserait en passant par T (uT < uB). Retouche du 14 : pour un
    joueur visé à hauteur du ballon ou plus haut, +3,66 s'il est du côté des v plus grands que le ballon, −3,66 de
    l'autre, 0 à v égal. (Le moteur du 13 n'appelle jamais cette fonction avec uT ≥ uB.)
    """
    if t[0] < ballon[0]:
        return ballon[1] + (t[1] - ballon[1]) * ballon[0] / (ballon[0] - t[0])
    if t[1] > ballon[1]:
        return DEMI_BUT
    if t[1] < ballon[1]:
        return -DEMI_BUT
    return 0.0


def fermeture(t, ballon, r, g_impose=None, retouche=True, u_ligne=None):
    """
    R100 pour un candidat : rend (F, écart, G*, q).
    Moteur du 13 (tour 3) : F est le point du segment [B, G*] le plus proche de T ; q = 1 si uT − uF ≤
    axe.recul_max, sinon axe.recul_max / (uT − uF).
    Retouche du 14 : F est pris à defense.distance_cadrage ou plus de B (tour 2 ; au tour 1 c'était dK) ; le
    recul se mesure depuis la ligne : uMin = min(uT ; uL) −
    axe.recul_max, q = 1 si uF ≥ uMin, sinon (uT − uMin) / (uT − uF). Sans ligne, ou pour un joueur visé à la
    hauteur de la ligne ou plus bas, c'est la formule du tour 3, gardée telle quelle (aucun arrondi nouveau).
    « g_impose » : le G* donné au second fermeur (l'autre moitié du but).
    """
    if g_impose is None:
        limite = DEMI_BUT * r["axe.part_cone"]
        g_etoile = (0.0, borner(v_vise_par(t, ballon), -limite, limite))
    else:
        g_etoile = g_impose
    d_min = r["defense.distance_cadrage"] if retouche else 0.0
    f, ecart = proche_sur_segment(t, ballon, g_etoile, d_min)
    if retouche and u_ligne is not None and t[0] > u_ligne:
        u_min = u_ligne - r["axe.recul_max"]
        # uF < uMin ≤ uL < uT dans la seconde branche : jamais de division par zéro.
        q = 1.0 if f[0] >= u_min else (t[0] - u_min) / (t[0] - f[0])
    else:
        recul = t[0] - f[0]
        # recul > axe.recul_max ≥ 0 dans la seconde branche : jamais de division par zéro.
        q = 1.0 if recul <= r["axe.recul_max"] else r["axe.recul_max"] / recul
    return f, ecart, g_etoile, q


def choisir_les_fermeurs(t, ballon, exclus, r, retouche=True, u_ligne=None):
    """
    R100 : rend la liste [(numéro, F, écart, G*, q)] des fermeurs, dans l'ordre F1, F2, ... Si F1 et F2 ont leur
    G* dans la même moitié du but, F2 reçoit la borne de l'autre moitié, son F et son q sont recalculés (son écart
    rendu est le nouveau, pour information ; il n'est pas retesté). Moteur du 13 : seuls les joueurs visés plus
    bas que le ballon sont candidats ; retouche du 14 : tous.
    """
    candidats = []
    for numero in sorted(t):
        if numero in exclus:
            continue
        if not retouche and not t[numero][0] < ballon[0]:
            continue
        f, ecart, g_etoile, q = fermeture(t[numero], ballon, r, None, retouche, u_ligne)
        if ecart <= r["axe.rayon_fermeture"]:
            candidats.append((ecart, numero, f, g_etoile, q))
    candidats.sort(key=lambda c: (c[0], c[1]))
    retenus = [(numero, f, ecart, g_etoile, q) for ecart, numero, f, g_etoile, q in candidats[:int(r["axe.nombre_fermeurs"])]]
    if len(retenus) >= 2:
        v1, v2 = retenus[0][3][1], retenus[1][3][1]
        if v1 * v2 > 0.0 or (v1 == 0.0 and v2 == 0.0):
            limite = DEMI_BUT * r["axe.part_cone"]
            second = retenus[1][0]
            if v1 > 0.0:
                autre = -limite
            elif v1 < 0.0:
                autre = limite
            else:
                autre = limite if v_vise_par(t[second], ballon) > 0.0 else -limite
            f, ecart, g_etoile, q = fermeture(t[second], ballon, r, (0.0, autre), retouche, u_ligne)
            retenus[1] = (second, f, ecart, g_etoile, q)
    return retenus


def cibles_et_roles(postes, ballon, porteur, designe, r, journal=None, retouche=True, adversaires=None, ligne=(), meneur=None):
    """
    Les cibles de l'équipe sans ballon à un pas, dans l'ordre écrit sous R101 (retouche du 14) : R21 (ici : le
    poste), R23, R24 (neutres), R99, R77 (avec uL), R78, les preneurs, le couvreur (ou R79 hors zone), R100, puis
    R75 avec R98.
    « postes » : {numéro: (u ; v)}. « adversaires » : {numéro: (u ; v)}, les adversaires de champ AUTRES que le
    porteur, position réelle. « ligne » : les numéros des membres de la ligne défensive ; « meneur » : son meneur.
    Rend ({numéro: (cible, motif)}, {numéro: rôle ou None}, informations du pas).
    Rôles : « designe », « preneur », « couvreur », « fermeur ».
    """
    adversaires = adversaires or {}
    centre = (0.0, 0.0)
    en_zone, g, _db = zone_de_danger(ballon, r)
    h = part_entree(ballon, r) if en_zone else 0.0
    t = dict(postes)
    motif = {numero: "placement" for numero in postes}
    roles = {numero: None for numero in postes}
    if en_zone:
        for numero in t:
            t[numero] = resserrer(t[numero], ballon, g, r)

    # R77 : la ligne vise le u du meneur ; retouche du 14 (R99) : pas plus haut que le ballon, plancher 5,5 m.
    u_meneur = u_ligne = None
    if meneur is not None:
        u_meneur = t[meneur][0]
        u_ligne = u_meneur
        if en_zone and retouche:
            u_ligne = u_de_la_ligne(u_meneur, ballon, h)
        for numero in ligne:
            if t[numero][0] != u_ligne:
                t[numero], motif[numero] = (u_ligne, t[numero][1]), "alignement"

    # La position visée après R99 et R77, avant R78 : celle sur laquelle les preneurs sont choisis.
    t0, motif0 = dict(t), dict(motif)

    # R78 : pas pour le défenseur désigné. Pour un membre de la ligne, seule v change.
    k = part_de_marquage(r)
    if adversaires and k != 0.0:
        for numero in sorted(t):
            if numero == designe:
                continue
            ici = t[numero]
            nom = min(sorted(adversaires), key=lambda a: dist(ici, adversaires[a]))
            x = adversaires[nom]
            if dist(ici, x) > r["marquage.rayon"]:
                continue
            m = point_de_marquage(x, r)
            nouveau = (ici[0] if numero in ligne else ici[0] + k * (m[0] - ici[0]), ici[1] + k * (m[1] - ici[1]))
            if nouveau != ici:
                t[numero], motif[numero] = nouveau, "marquage"

    # Les preneurs (R101, retouche du 14) : marquer avant de couvrir.
    preneurs = {}
    sans_preneur = []
    if en_zone and retouche:
        a_garder = sorted((a for a in adversaires if dist(adversaires[a], centre) <= r["axe.distance_danger"]),
                          key=lambda a: (dist(adversaires[a], centre), a))
        kz = k + g * r["axe.part_prise"] * (1.0 - k)
        for a in a_garder:
            x = adversaires[a]
            libres = [numero for numero in sorted(t0)
                      if numero != designe and numero not in preneurs and dist(t0[numero], x) <= r["marquage.rayon"]]
            if not libres:
                sans_preneur.append(a)
                continue
            numero = min(libres, key=lambda c: (dist(t0[c], x), c))
            m = point_de_marquage(x, r)
            depart = t0[numero]
            nouveau = (depart[0] if numero in ligne else depart[0] + kz * (m[0] - depart[0]), depart[1] + kz * (m[1] - depart[1]))
            preneurs[numero] = a
            roles[numero] = "preneur"
            t[numero] = nouveau
            motif[numero] = "marquage" if nouveau != depart else motif0[numero]

    couvreur = None
    if designe is not None:
        autres = sorted(numero for numero in t if numero != designe and numero not in preneurs)
        part = r["defense.part_couverture"]
        t_designe = t0[designe]
        if en_zone:
            point_k = point_de_couverture(ballon, r)
            if autres:
                couvreur = min(autres, key=lambda numero: (dist(t[numero], point_k), numero))
                roles[couvreur] = "couvreur"
                # Tour 2 : C0 = R79 appliquée au couvreur (ligne défensive comprise : seule v change), C1 = K.
                ici = t[couvreur]
                c0 = (ici[0] if couvreur in ligne else ici[0] + part * (t_designe[0] - ici[0]), ici[1] + part * (t_designe[1] - ici[1]))
                nouveau = melange(c0, point_k, h)
                if nouveau != ici:
                    t[couvreur], motif[couvreur] = nouveau, "couverture"
        elif autres:
            # R79 : le partenaire le plus proche de T0 fait la part defense.part_couverture du chemin.
            partenaire = min(autres, key=lambda numero: (dist(t[numero], t_designe), numero))
            ici = t[partenaire]
            nouveau = (ici[0] if partenaire in ligne else ici[0] + part * (t_designe[0] - ici[0]), ici[1] + part * (t_designe[1] - ici[1]))
            if nouveau != ici:
                t[partenaire], motif[partenaire] = nouveau, "couverture"

    if en_zone:
        # Les F sont tous calculés sur les positions visées d'avant R100, puis posés.
        # Cible = T + h × q × (F − T) ; F tel quel quand h = 1 et q = 1 (h et q sont au plus 1).
        exclus = set(preneurs)
        exclus.add(designe)
        exclus.add(couvreur)
        for numero, f, _ecart, _g, q in choisir_les_fermeurs(t, ballon, exclus, r, retouche, u_ligne):
            roles[numero] = "fermeur"
            nouveau = melange(t[numero], f, h * q)
            if nouveau != t[numero]:
                t[numero], motif[numero] = nouveau, "fermeture_axe"

    if designe is not None:
        roles[designe] = "designe"
        if en_zone:
            c1 = cadrage_interieur(porteur, r)
            if h < 1.0:
                c0 = vers(porteur, (0.0, 0.0), r["defense.distance_cadrage"])
                t[designe] = melange(c0, c1, h)
                if journal is not None:
                    journal.append("bande d'entrée (h < 1) : A%d supposé « cadrer » pour C0 (notes de R76 non calculées)" % designe)
            else:
                t[designe] = c1
        else:
            t[designe] = vers(porteur, (0.0, 0.0), r["defense.distance_cadrage"])
            if journal is not None:
                journal.append("hors zone de danger : A%d supposé « cadrer » (notes de R76 non calculées)" % designe)
        motif[designe] = "cadrage"

    infos = {"en_zone": en_zone, "g": g, "h": h, "u_ligne": u_ligne, "u_meneur": u_meneur,
             "preneurs": preneurs, "sans_preneur": sans_preneur, "couvreur": couvreur}
    return {numero: (t[numero], motif[numero]) for numero in t}, roles, infos


def cibles(postes, ballon, porteur, designe, r, journal=None, retouche=True, adversaires=None, ligne=(), meneur=None):
    """Comme cibles_et_roles, mais ne rend que {numéro: (cible, motif)}."""
    return cibles_et_roles(postes, ballon, porteur, designe, r, journal, retouche, adversaires, ligne, meneur)[0]


# ---------------------------------------------------------------------------------------- pas par pas

def rayon_de_sortie(cran, r):
    return r["defense.rayon_sortie"] * (1.0 + s(cran) * r["defense.part_sortie"])


def allure_de_placement(distance, r, cran_rigueur=3):
    """R28, équipe sans ballon."""
    if distance > r["placement.distance_sprint"]:
        return 1.0
    return borner(r["placement.allure_base"] + s(cran_rigueur) * r["placement.part_replacement"], r["placement.allure_min"], 1.0)


def jouer(postes, porteur, duree, r, cran_effort=3, retouche=True, adversaires=None, ligne=(), meneur=None, courir=None):
    """
    Rend un dictionnaire : « trames » (une par pas : {numéro: (position, motif)}), « designations » (pas, numéro ou
    None, à chaque changement), « poses » ({numéro: premier pas où le joueur est sur sa cible finale}), « notes »,
    « cibles » et « roles » du dernier pas.
    « retouche » : faux, le moteur du 13. « courir » : l'allure de R97 (retouche du 14) ; par défaut, comme
    « retouche ». « courir=False » avec « retouche=True » : la retouche, mais à l'allure de R28 (pour dire ce que
    l'allure change à elle seule).
    """
    if courir is None:
        courir = retouche
    joueurs = {}
    for numero, poste in postes.items():
        x, y = jr(poste)
        joueurs[numero] = course.Joueur(x, y)
    rayon = rayon_de_sortie(cran_effort, r)
    periode = int(r["defense.periode"])
    designe, derniere = None, None
    resultat = {"trames": [], "designations": [], "poses": {}, "notes": [], "cibles": {}, "roles": {}}
    for k in range(1, duree + 1):
        reel = {numero: uv(j.x, j.y) for numero, j in joueurs.items()}
        if derniere is None or k - derniere >= periode:
            derniere = k
            dans_le_rayon = [numero for numero in sorted(reel) if dist(reel[numero], porteur) <= rayon]
            nouveau = min(dans_le_rayon, key=lambda numero: (dist(reel[numero], porteur), numero)) if dans_le_rayon else None
            if nouveau != designe or not resultat["designations"]:
                resultat["designations"].append((k, nouveau))
            designe = nouveau
        visees, roles, infos = cibles_et_roles(postes, porteur, porteur, designe, r, resultat["notes"], retouche, adversaires, ligne, meneur)
        trame = {}
        for numero, j in joueurs.items():
            cible, motif = visees[numero]
            if numero == designe:
                allure = 1.0
            else:
                allure = allure_de_placement(dist(reel[numero], cible), r)
                if courir and infos["en_zone"]:
                    a_un_role = roles[numero] in ("preneur", "couvreur", "fermeur")
                    descend = (numero in ligne and infos["u_ligne"] is not None and infos["u_ligne"] < infos["u_meneur"]
                               and reel[numero][0] > infos["u_ligne"])
                    if a_un_role or descend:
                        # R97, retouche du 14 : a = aR28 + h × (1 − aR28).
                        allure = allure + infos["h"] * (1.0 - allure)
            course.pas_nouveau(j, jr(cible), allure, LONGUEUR, LARGEUR)
            position = uv(j.x, j.y)
            trame[numero] = (position, motif)
            if dist(position, cible) <= 1e-9:
                resultat["poses"].setdefault(numero, k)
            else:
                resultat["poses"].pop(numero, None)
        resultat["trames"].append(trame)
        resultat["cibles"] = visees
        resultat["roles"] = roles
    return resultat


def dire_la_course(nom, resultat, porteur):
    """Écrit ce qu'on voit à la fin de la durée, et rend la dernière trame."""
    duree = len(resultat["trames"])
    fin = resultat["trames"][-1]
    print("  Pas par pas, %s, %d pas :" % (nom, duree))
    for pas, numero in resultat["designations"]:
        print("    désignation au pas %d : %s" % (pas, "personne" if numero is None else "A%d" % numero))
    for numero in sorted(fin):
        position, motif = fin[numero]
        pose = resultat["poses"].get(numero)
        print("    A%d au pas %d : %s, motif %s, %s ; à %s m du porteur ; dans le triangle : %s"
              % (numero, duree, ecrire(position), motif,
                 "posé sur sa cible depuis le pas %d" % pose if pose is not None else "PAS ENCORE POSÉ sur sa cible %s" % ecrire(resultat["cibles"][numero][0]),
                 fr(dist(position, porteur), 2), oui_non(dans_le_triangle(position, porteur))))
    for note in sorted(set(resultat["notes"])):
        print("    NOTE : " + note)
    return fin


def dire_les_cibles(visees, porteur):
    for numero in sorted(visees):
        cible, motif = visees[numero]
        print("    A%d vise %s, motif %s ; dans le triangle tireur-poteaux : %s"
              % (numero, ecrire(cible, 3), motif, oui_non(dans_le_triangle(cible, porteur))))


def reporter(texte):
    print("  À REPORTER  " + texte)


def dire_les_poses(resultat):
    """« A4 au pas 21, A5 au pas 21 », ou « pas posé » pour qui ne l'est pas à la fin."""
    fin = resultat["trames"][-1]
    return ", ".join("A%d %s" % (numero, "au pas %d" % resultat["poses"][numero] if numero in resultat["poses"] else "pas posé")
                     for numero in sorted(fin))


def comparer_les_poses(nom, du_13, du_14):
    """Les pas de pose : moteur du 13 (allure de R28) et retouche du 14 (allure de R97). Rien n'est contrôlé."""
    reporter("%s, pas de pose : moteur du 13 (R28) : %s ; retouche du 14 (allure de R97) : %s"
             % (nom, dire_les_poses(du_13), dire_les_poses(du_14)))


def memes_positions(a, b):
    """Vrai si les deux courses finissent aux mêmes positions (au centimètre)."""
    fin_a, fin_b = a["trames"][-1], b["trames"][-1]
    return all(meme(fin_a[numero][0], fin_b[numero][0]) for numero in fin_a)


# ---------------------------------------------------------------------------------------- les situations

def s49():
    print()
    print("S49 « axe-cote-but » (R98) : B9 figé en (18 ; 10), A4 posté en (16 ; 16). Durée 40. Avec la retouche du 14.")
    porteur, postes = (18.0, 10.0), {4: (16.0, 16.0)}
    en_zone, g, db = zone_de_danger(porteur, R)
    print("  Zone de danger : %s (dB = %s m, g = %s, h = %s)" % (oui_non(en_zone), fr(db, 2), fr(g, 3), fr(part_entree(porteur, R), 3)))
    controle_vrai("le ballon est en zone de danger", en_zone)
    controle_vrai("le ballon est entré de toute la marge (h = 1)", part_entree(porteur, R) == 1.0)
    controle("distance de A4 au porteur", dist(postes[4], porteur), 6.32, TOLERANCE, 2)
    controle_vrai("A4 a le porteur dans son rayon de sortie (%s m au cran 3)" % fr(rayon_de_sortie(3, R), 2),
                  dist(postes[4], porteur) <= rayon_de_sortie(3, R))
    print("  La cible (Gi = %s) :" % ecrire(point_interieur(porteur, R)))
    visees = cibles(postes, porteur, porteur, 4, R)
    dire_les_cibles(visees, porteur)
    controle_point("cible de A4 (R98)", visees[4][0], (16.33, 8.90))
    controle_point("point de la ligne porteur – centre du but (R76, pour comparaison)",
                   vers(porteur, (0.0, 0.0), R["defense.distance_cadrage"]), (16.25, 9.03))
    controle_vrai("la cible de A4 est dans le triangle B9-poteaux", dans_le_triangle(visees[4][0], porteur))
    controle_vrai("motif « cadrage »", visees[4][1] == "cadrage")
    resultat = jouer(postes, porteur, 40, R)
    fin = dire_la_course("valeurs de départ", resultat, porteur)
    controle_vrai("au pas 40, A4 est posé en (16,33 ; 8,90)", 4 in resultat["poses"] and meme(fin[4][0], (16.33, 8.90)))
    controle_vrai("A4 est désigné dès le pas 1 et le reste", resultat["designations"] == [(1, 4)])
    avant = jouer(postes, porteur, 40, R, retouche=False)
    controle_vrai("retouche du 14 : rien ne change (même position, même pas de pose qu'avec le moteur du 13)",
                  memes_positions(avant, resultat) and avant["poses"].get(4) == resultat["poses"].get(4))
    comparer_les_poses("S49", avant, resultat)


def s50():
    print()
    print("S50 « axe-fermeture » (R97, R99, R100) : B9 figé en (14 ; 0), A4 posté en (8 ; −7), A5 posté en (8 ; 7). Durée 40. Avec la retouche du 14.")
    porteur, postes = (14.0, 0.0), {4: (8.0, -7.0), 5: (8.0, 7.0)}
    en_zone, g, db = zone_de_danger(porteur, R)
    print("  Zone de danger : %s (dB = %s m, g = %s, h = %s)" % (oui_non(en_zone), fr(db, 2), fr(g, 3), fr(part_entree(porteur, R), 3)))
    controle_vrai("le ballon est entré de toute la marge (h = 1)", part_entree(porteur, R) == 1.0)
    controle("distance de A4 au porteur au départ", dist(postes[4], porteur), 9.22, TOLERANCE, 2)
    resserre = resserrer(postes[4], porteur, g, R)
    controle("v de A4 après le resserrement (R99)", resserre[1], -4.9, TOLERANCE, 2)
    f, ecart, g_etoile, q = fermeture(resserre, porteur, R)
    print("  A4 : G* = %s, F = %s, recul demandé %s m, q = %s" % (ecrire(g_etoile), ecrire(f, 3), fr(resserre[0] - f[0], 2), fr(q, 3)))
    controle("écart de A4 à la ligne de tir (R100)", ecart, 4.08, TOLERANCE, 2)
    controle_vrai("le recul demandé à A4 est sous axe.recul_max (q = 1)", q == 1.0)
    controle("retouche du 14 : F est à 6,58 m du ballon, au-delà du plancher de 2 m (rien n'y change)", dist(f, porteur), 6.58, TOLERANCE, 2)
    controle("retouche du 14, tour 2 : le plancher de F est defense.distance_cadrage", R["defense.distance_cadrage"], 2.0, 1e-9, 2)
    print("  La cible, sans défenseur désigné :")
    visees = cibles(postes, porteur, porteur, None, R)
    dire_les_cibles(visees, porteur)
    controle_point("cible de A4 (R100)", visees[4][0], (7.47, -0.85))
    controle_point("cible de A5 (R100)", visees[5][0], (7.47, 0.85))
    controle_vrai("les deux cibles sont dans le triangle", all(dans_le_triangle(visees[n][0], porteur) for n in (4, 5)))
    controle_vrai("motif « fermeture_axe » pour les deux", all(visees[n][1] == "fermeture_axe" for n in (4, 5)))
    avant = cibles(postes, porteur, porteur, None, R, retouche=False)
    controle_vrai("retouche du 14 : les deux cibles sont exactement celles du moteur du 13",
                  all(visees[n][0] == avant[n][0] for n in (4, 5)))
    a_l_arrivee = dist(visees[4][0], porteur)
    reporter("S50 : posés sur leur cible, A4 et A5 sont à %s m du porteur ; rayon de sortie : %s m au cran 3, %s m au cran 1"
             % (fr(a_l_arrivee, 2), fr(rayon_de_sortie(3, R), 2), fr(rayon_de_sortie(1, R), 2)))

    # (a) Variante « cran-3 » (tour 2, comportement voulu, G3) : effort_pressing au cran 3. En rentrant, les
    # centraux entrent dans leur rayon de sortie : à la désignation suivante, l'un sort et cadre, l'autre couvre.
    resultat = jouer(postes, porteur, 40, R, cran_effort=3)
    fin = dire_la_course("(a) variante « cran-3 » : effort_pressing au cran 3 (rayon de sortie 8 m)", resultat, porteur)
    controle_vrai("(a) cran-3 : personne au pas 1, puis A4 désigné au pas 11, et il le reste",
                  resultat["designations"] == [(1, None), (11, 4)])
    controle_vrai("(a) cran-3 : au pas 40, A4 est posé en (12 ; 0), motif « cadrage »",
                  4 in resultat["poses"] and meme(fin[4][0], (12.0, 0.0)) and fin[4][1] == "cadrage")
    controle_vrai("(a) cran-3 : au pas 40, A5 est posé en (8 ; 0), motif « couverture »",
                  5 in resultat["poses"] and meme(fin[5][0], (8.0, 0.0)) and fin[5][1] == "couverture")
    controle_vrai("(a) cran-3 : au pas 40, les deux sont dans le triangle", all(dans_le_triangle(fin[n][0], porteur) for n in (4, 5)))
    comparer_les_poses("S50 (a), cran-3", jouer(postes, porteur, 40, R, cran_effort=3, retouche=False), resultat)

    # (b) La situation de base : effort_pressing au cran 1 pour A4 et A5 (rayon 4 m), comme S30 (a).
    resultat = jouer(postes, porteur, 40, R, cran_effort=1)
    fin = dire_la_course("(b) effort_pressing au cran 1 (rayon de sortie 4 m) : la situation de base", resultat, porteur)
    controle_vrai("(b) personne n'est jamais désigné", resultat["designations"] == [(1, None)])
    controle_vrai("(b) au pas 40, A4 est posé en (7,47 ; −0,85)", 4 in resultat["poses"] and meme(fin[4][0], (7.47, -0.85)))
    controle_vrai("(b) au pas 40, A5 est posé en (7,47 ; 0,85)", 5 in resultat["poses"] and meme(fin[5][0], (7.47, 0.85)))
    controle_vrai("(b) au pas 40, les deux sont dans le triangle", all(dans_le_triangle(fin[n][0], porteur) for n in (4, 5)))
    du_13 = jouer(postes, porteur, 40, R, cran_effort=1, retouche=False)
    comparer_les_poses("S50 (b) (attendu à la main : 20 ou 21 au lieu de 21, moins d'un pas de gagné)", du_13, resultat)

    # Variante « sans-axe » : axe.distance_danger à 0.
    sans = dict(R)
    sans["axe.distance_danger"] = 0.0
    resultat = jouer(postes, porteur, 40, sans, cran_effort=1)
    fin = dire_la_course("variante « sans-axe » (axe.distance_danger à 0)", resultat, porteur)
    controle_vrai("variante : A4 reste en (8 ; −7) et A5 en (8 ; 7)", meme(fin[4][0], (8.0, -7.0)) and meme(fin[5][0], (8.0, 7.0)))
    controle_vrai("variante : le triangle est vide", not any(dans_le_triangle(fin[n][0], porteur) for n in (4, 5)))


def s50_ballon_bas():
    print()
    print("S50, variante « ballon-bas » (retouche du 14 : R99, la ligne pas plus haut que le ballon ; R100 sans « uT < uB ») :")
    print("  B9 figé en (6 ; 10) ; A4, meneur de la ligne, posté en (8 ; −3) ; A5, membre de la ligne, posté en (8 ; 3) ; cran 1. Durée 40.")
    porteur, postes = (6.0, 10.0), {4: (8.0, -3.0), 5: (8.0, 3.0)}
    ligne, meneur = (4, 5), 4
    en_zone, g, db = zone_de_danger(porteur, R)
    h = part_entree(porteur, R)
    print("  Zone de danger : %s (dB = %s m, g = %s, h = %s)" % (oui_non(en_zone), fr(db, 2), fr(g, 3), fr(h, 3)))
    controle("dB", db, 11.66, TOLERANCE, 2)
    controle_vrai("g = 1 et h = 1", g == 1.0 and h == 1.0)
    vises = {numero: resserrer(poste, porteur, g, R) for numero, poste in postes.items()}
    controle("v de A4 après le resserrement (R99)", vises[4][1], 0.90, TOLERANCE, 2)
    controle("v de A5 après le resserrement (R99)", vises[5][1], 5.10, TOLERANCE, 2)
    u_ligne = u_de_la_ligne(vises[meneur][0], porteur, h)
    controle("uL : la ligne descend de u = 8 à la hauteur du ballon", u_ligne, 6.0, 1e-9, 2)
    alignes = {numero: (u_ligne, vises[numero][1]) for numero in vises}
    retenus = choisir_les_fermeurs(alignes, porteur, (), R, True, u_ligne)
    for rang, (numero, f, ecart, g_etoile, q) in enumerate(retenus, 1):
        print("    F%d = A%d, G* = %s, F = %s (à %s m du ballon), écart %s m%s, q = %s"
              % (rang, numero, ecrire(g_etoile), ecrire(f), fr(dist(f, porteur), 2), fr(ecart, 2),
                 " (écart au nouveau segment, non retesté)" if rang == 2 else "", fr(q, 3)))
    controle_vrai("fermeurs : A5 d'abord, A4 ensuite", [fiche[0] for fiche in retenus] == [5, 4])
    if len(retenus) == 2:
        controle("tour 2 : écart de A5 à sa ligne de tir (2,75 au tour 1)", retenus[0][2], 2.22, TOLERANCE, 2)
        controle_point("tour 2 : F de A5, le point le plus proche ((3,29 ; 4,65) au tour 1)", retenus[0][1], (4.02, 6.10))
        controle("tour 2 : F de A5 est à 4,37 m du ballon (plus de 2 m : le plancher ne joue pas)", dist(retenus[0][1], porteur), 4.37, TOLERANCE, 2)
        controle_point("F de A4 (l'autre moitié du but), inchangé", retenus[1][1], (1.66, 4.09))
        controle("tour 2 : q de A5 (recul de 1 m sous la ligne ; 0,37 au tour 1)", retenus[0][4], 0.51, TOLERANCE, 2)
        controle("q de A4 (recul de 1 m sous la ligne), inchangé", retenus[1][4], 0.23, TOLERANCE, 2)
    print("  La cible, sans défenseur désigné :")
    visees = cibles(postes, porteur, porteur, None, R, ligne=ligne, meneur=meneur)
    dire_les_cibles(visees, porteur)
    controle_point("tour 2 : cible de A5 ((5,00 ; 4,93) au tour 1)", visees[5][0], (5.00, 5.61))
    controle_vrai("tour 2 : A5 va vers le ballon (son v monte au-dessus de 5,10 ; le tour 1 le faisait descendre)",
                  visees[5][0][1] > vises[5][1])
    controle_point("cible de A4, inchangée", visees[4][0], (5.00, 1.63))
    controle_vrai("motif « fermeture_axe » pour les deux", all(visees[n][1] == "fermeture_axe" for n in (4, 5)))
    controle_vrai("aucun des deux n'est visé plus haut que le ballon", all(visees[n][0][0] <= porteur[0] for n in (4, 5)))
    controle_vrai("ils ne sont pas dans le triangle (ballon excentré, q < 1 : voulu depuis le tour 3)",
                  not any(dans_le_triangle(visees[n][0], porteur) for n in (4, 5)))
    for numero in (4, 5):
        reporter("ballon-bas : la cible de A%d est à %s m du ballon (attendu à la main pour A5 : 4,51 m ; le plancher "
                 "de %s m vaut pour F seulement, pas pour la cible)"
                 % (numero, fr(dist(visees[numero][0], porteur), 2), fr(R["defense.distance_cadrage"], 2)))
    avant = cibles(postes, porteur, porteur, None, R, retouche=False, ligne=ligne, meneur=meneur)
    print("  Avant la retouche (moteur du 13) :")
    dire_les_cibles(avant, porteur)
    controle_point("avant la retouche : A4 reste visé en", avant[4][0], (8.0, 0.90))
    controle_point("avant la retouche : A5 reste visé en", avant[5][0], (8.0, 5.10))
    controle_vrai("avant la retouche : aucun fermeur", not any(avant[n][1] == "fermeture_axe" for n in (4, 5)))

    resultat = jouer(postes, porteur, 40, R, cran_effort=1, ligne=ligne, meneur=meneur)
    fin = dire_la_course("retouche du 14, effort_pressing au cran 1", resultat, porteur)
    controle_vrai("personne n'est jamais désigné", resultat["designations"] == [(1, None)])
    controle_vrai("tour 2 : au pas 40, A5 est posé en (5,00 ; 5,61)", 5 in resultat["poses"] and meme(fin[5][0], (5.00, 5.61)))
    controle_vrai("au pas 40, A4 est posé en (5,00 ; 1,63)", 4 in resultat["poses"] and meme(fin[4][0], (5.00, 1.63)))
    au_trot = jouer(postes, porteur, 40, R, cran_effort=1, ligne=ligne, meneur=meneur, courir=False)
    reporter("ballon-bas, pas de pose : en courant (allure de R97) : %s ; à l'allure de R28 : %s"
             % (dire_les_poses(resultat), dire_les_poses(au_trot)))


def s51():
    print()
    print("S51 « axe-couverture » (R98, R101) : B9 figé en (20 ; 6), A4 posté en (16 ; 9), A5 posté en (10 ; −4). Durée 50. Avec la retouche du 14.")
    porteur, postes = (20.0, 6.0), {4: (16.0, 9.0), 5: (10.0, -4.0)}
    en_zone, g, db = zone_de_danger(porteur, R)
    print("  Zone de danger : %s (dB = %s m, g = %s, h = %s)" % (oui_non(en_zone), fr(db, 2), fr(g, 3), fr(part_entree(porteur, R), 3)))
    controle_vrai("le ballon est entré de toute la marge (h = 1)", part_entree(porteur, R) == 1.0)
    controle_vrai("A4 a le porteur dans son rayon de sortie, A5 non",
                  dist(postes[4], porteur) <= rayon_de_sortie(3, R) < dist(postes[5], porteur))
    print("  La cible, A4 désigné (Gi = %s, K = %s) :" % (ecrire(point_interieur(porteur, R)), ecrire(point_de_couverture(porteur, R), 3)))
    visees = cibles(postes, porteur, porteur, 4, R)
    dire_les_cibles(visees, porteur)
    controle_point("cible de A4 (R98)", visees[4][0], (18.14, 5.27))
    controle_point("cible de A5 (R101)", visees[5][0], (14.25, 4.28))
    controle("distance du couvreur au porteur", dist(visees[5][0], porteur), 6.0, TOLERANCE, 2)
    controle_vrai("motifs « cadrage » et « couverture »", visees[4][1] == "cadrage" and visees[5][1] == "couverture")
    controle_vrai("les deux cibles sont dans le triangle", all(dans_le_triangle(visees[n][0], porteur) for n in (4, 5)))
    _q, ecart = proche_sur_segment(visees[4][0], porteur, (0.0, 0.0))
    reporter("S51 : A4 se tient à %s m de la droite ballon – centre du but, sur laquelle est A5 (« presque alignés »)" % fr(ecart, 2))

    sans = dict(R)
    sans["axe.distance_danger"] = 0.0
    anciennes = cibles(postes, porteur, porteur, 4, sans)
    controle_point("sans la règle (R79), cible de A5 s'il n'est pas membre de la ligne", anciennes[5][0], (13.0, 2.5))

    resultat = jouer(postes, porteur, 50, R)
    fin = dire_la_course("valeurs de départ", resultat, porteur)
    controle_vrai("A4 est désigné dès le pas 1 et le reste", resultat["designations"] == [(1, 4)])
    controle_vrai("au pas 50, A4 est posé en (18,14 ; 5,27)", 4 in resultat["poses"] and meme(fin[4][0], (18.14, 5.27)))
    controle_vrai("au pas 50, A5 est posé en (14,25 ; 4,28)", 5 in resultat["poses"] and meme(fin[5][0], (14.25, 4.28)))
    du_13 = jouer(postes, porteur, 50, R, retouche=False)
    comparer_les_poses("S51 (attendu à la main pour A5 : un pas de gagné, 9,31 m en 2,8 s environ au lieu de 2,9 s)", du_13, resultat)


def plus_proche_defenseur(trame, x):
    """Dans une trame {numéro: (position, motif)} : (distance, numéro) du défenseur le plus proche de x."""
    return min((dist(position, x), numero) for numero, (position, _motif) in trame.items())


def s60():
    print()
    print("S60 « axe-second-attaquant » (retouche du 14 : R101, les preneurs ; R97, l'allure) : le schéma vu par Raphaël.")
    print("  B9, porteur figé, en (16 ; −3) ; B10 figé en (12 ; 6) ; A4 posté en (11 ; −4), A5 en (10 ; 5), A6 (milieu) en (20 ; 2).")
    print("  Aucun n'est membre de la ligne. Crans 3, attributs 50. Durée 50.")
    porteur, b10 = (16.0, -3.0), (12.0, 6.0)
    postes = {4: (11.0, -4.0), 5: (10.0, 5.0), 6: (20.0, 2.0)}
    adversaires = {10: b10}
    en_zone, g, db = zone_de_danger(porteur, R)
    h = part_entree(porteur, R)
    print("  Zone de danger : %s (dB = %s m, g = %s, h = %s)" % (oui_non(en_zone), fr(db, 2), fr(g, 3), fr(h, 3)))
    controle("dB", db, 16.28, TOLERANCE, 2)
    controle_vrai("g = 1 et h = 1", g == 1.0 and h == 1.0)
    controle("distance de A4 au porteur", dist(postes[4], porteur), 5.10, TOLERANCE, 2)
    controle("distance de A6 au porteur", dist(postes[6], porteur), 6.40, TOLERANCE, 2)
    controle("distance de A5 au porteur (hors du rayon de sortie de 8 m)", dist(postes[5], porteur), 10.0, TOLERANCE, 2)
    vises = {numero: resserrer(poste, porteur, g, R) for numero, poste in postes.items()}
    controle_point("A5 après le resserrement (R99)", vises[5], (10.0, 2.94))
    controle_point("A6 après le resserrement (R99)", vises[6], (20.0, 0.5))
    controle("B10 est à garder : distance au centre du but", dist(b10, (0.0, 0.0)), 13.42, TOLERANCE, 2)
    controle("distance de la position visée de A5 à B10 (preneur : 8 m au plus)", dist(vises[5], b10), 3.66, TOLERANCE, 2)
    controle("distance de la position visée de A6 à B10 (hors des 8 m)", dist(vises[6], b10), 9.71, TOLERANCE, 2)
    controle_point("point de marquage M de B10", point_de_marquage(b10, R), (10.21, 5.11))
    k = part_de_marquage(R)
    controle("kz au cran 3, ballon dans la surface", k + g * R["axe.part_prise"] * (1.0 - k), 0.65, 1e-9, 2)
    point_k = point_de_couverture(porteur, R)
    controle_point("point de couverture K (6 m derrière le ballon)", point_k, (10.10, -1.89))

    print("  La cible, A4 désigné, retouche du 14 :")
    visees, roles, infos = cibles_et_roles(postes, porteur, porteur, 4, R, adversaires=adversaires)
    dire_les_cibles(visees, porteur)
    print("    rôles : " + ", ".join("A%d %s" % (numero, roles[numero] or "sans rôle") for numero in sorted(roles)))
    controle_point("cible de A4 (R98)", visees[4][0], (14.07, -2.46))
    controle_vrai("A4 : motif « cadrage »", visees[4][1] == "cadrage")
    controle_vrai("le preneur de B10 est A5", infos["preneurs"] == {5: 10})
    controle_point("cible de A5 (preneur)", visees[5][0], (10.14, 4.35))
    controle_vrai("A5 : motif « marquage »", visees[5][1] == "marquage")
    controle("A5 se tient à 2,49 m de B10", dist(visees[5][0], b10), 2.49, TOLERANCE, 2)
    controle_vrai("A5 est plus près de son but que B10 (côté but)", dist(visees[5][0], (0.0, 0.0)) < dist(b10, (0.0, 0.0)))
    reporter("S60 : A5, posé, est-il dans le triangle B10-poteaux ? %s (attendu à la main : non, à 0,15 m du bord)"
             % oui_non(dans_le_triangle(visees[5][0], b10)))
    controle_vrai("le couvreur est A6, le milieu", infos["couvreur"] == 6)
    controle_point("cible de A6 (R101) : K", visees[6][0], point_k)
    controle_vrai("A6 : motif « couverture »", visees[6][1] == "couverture")
    controle("distance que A6 doit faire jusqu'à K", dist(postes[6], point_k), 10.64, TOLERANCE, 2)
    controle_vrai("aucun fermeur (plus personne de libre)", "fermeur" not in roles.values())
    controle_vrai("aucun attaquant à garder sans preneur", infos["sans_preneur"] == [])

    resultat = jouer(postes, porteur, 50, R, adversaires=adversaires)
    fin = dire_la_course("retouche du 14", resultat, porteur)
    controle_vrai("A4 est désigné dès le pas 1 et le reste (A6 passe près du porteur sans lui prendre le rôle)",
                  resultat["designations"] == [(1, 4)])
    controle_vrai("au pas 50, A4 est posé en (14,07 ; −2,46), motif « cadrage »",
                  4 in resultat["poses"] and meme(fin[4][0], (14.07, -2.46)) and fin[4][1] == "cadrage")
    controle_vrai("au pas 50, A5 est posé en (10,14 ; 4,35), motif « marquage »",
                  5 in resultat["poses"] and meme(fin[5][0], (10.14, 4.35)) and fin[5][1] == "marquage")
    controle_vrai("au pas 50, A6 est posé en K (10,10 ; −1,89), motif « couverture »",
                  6 in resultat["poses"] and meme(fin[6][0], (10.10, -1.89)) and fin[6][1] == "couverture")
    au_trot = jouer(postes, porteur, 50, R, adversaires=adversaires, courir=False)
    reporter("S60, pas de pose : en courant (allure de R97) : %s ; la même retouche à l'allure de R28 : %s "
             "(attendu à la main pour A6 : vers le pas 30 en courant, vers le pas 32 en trottinant)"
             % (dire_les_poses(resultat), dire_les_poses(au_trot)))
    au_plus_pres = min((dist(trame[6][0], porteur), pas) for pas, trame in enumerate(resultat["trames"], 1))
    reporter("S60 : A6 passe au plus près du porteur à %s m, au pas %d (attendu à la main : 2,5 m)"
             % (fr(au_plus_pres[0], 2), au_plus_pres[1]))
    pire = max((plus_proche_defenseur(trame, b10)[0], pas) for pas, trame in enumerate(resultat["trames"], 1))
    reporter("S60 : « B10 n'est jamais seul » : son défenseur le plus proche est au plus loin à %s m (pas %d) ; au pas 50, à %s m (A%d)"
             % (fr(pire[0], 2), pire[1], fr(plus_proche_defenseur(fin, b10)[0], 2), plus_proche_defenseur(fin, b10)[1]))
    controle("au pas 50, B10 a un défenseur à 2,49 m", plus_proche_defenseur(fin, b10)[0], 2.49, TOLERANCE, 2)

    # Variante « sans-prise » : le moteur du 13 (toute la retouche du 14 éteinte).
    print("  Variante « sans-prise » (le moteur du 13), la cible, A4 désigné :")
    anciennes, anciens_roles, _infos = cibles_et_roles(postes, porteur, porteur, 4, R, retouche=False, adversaires=adversaires)
    dire_les_cibles(anciennes, porteur)
    marque = dict(vises)
    m = point_de_marquage(b10, R)
    marque[5] = (vises[5][0] + k * (m[0] - vises[5][0]), vises[5][1] + k * (m[1] - vises[5][1]))
    controle("sans-prise : A5 (après R78) est à 5,48 m de K, le plus proche", dist(marque[5], point_k), 5.48, TOLERANCE, 2)
    controle_vrai("sans-prise : le couvreur est A5, qui lâche B10", anciens_roles[5] == "couvreur")
    controle_point("sans-prise : cible de A5 : K, en entier", anciennes[5][0], point_k)
    controle_vrai("sans-prise : A5, motif « couverture »", anciennes[5][1] == "couverture")
    controle_point("sans-prise : A6 ne bouge que par le resserrement", anciennes[6][0], (20.0, 0.5))
    seul = min(dist(anciennes[numero][0], b10) for numero in anciennes)
    controle("sans-prise : B10 reste seul, à 8,12 m du défenseur le plus proche", seul, 8.12, TOLERANCE, 2)
    ancien = jouer(postes, porteur, 50, R, retouche=False, adversaires=adversaires)
    fin_ancienne = dire_la_course("variante « sans-prise » (moteur du 13)", ancien, porteur)
    controle_vrai("sans-prise : A4 est désigné dès le pas 1 et le reste", ancien["designations"] == [(1, 4)])
    controle_vrai("sans-prise : au pas 50, A5 est posé en K, motif « couverture »",
                  5 in ancien["poses"] and meme(fin_ancienne[5][0], (10.10, -1.89)) and fin_ancienne[5][1] == "couverture")
    controle("sans-prise : au pas 50, le défenseur le plus proche de B10 est à 8,12 m", plus_proche_defenseur(fin_ancienne, b10)[0], 8.12, TOLERANCE, 2)
    reporter("S60 sans-prise, pas de pose : " + dire_les_poses(ancien))

    # Variantes « passe » et « passe-sans-prise » : la géométrie à la réception seulement (aucune passe n'est rejouée).
    print("  Variantes « passe » : géométrie à la réception, joueurs supposés posés (le vol de la passe n'est PAS rejoué ;")
    print("    pendant ce vol il n'y a ni porteur ni désigné ni couvreur : les pas et la suite sont à lire dans le jeu).")
    cadrage = cadrage_interieur(b10, R)
    controle_point("passe : point de cadrage sur B10 devenu porteur", cadrage, (10.33, 4.91))
    controle("passe : chemin de A5 (preneur) jusqu'à ce point", dist(visees[5][0], cadrage), 0.59, TOLERANCE, 2)
    controle("passe-sans-prise : chemin de A5 (parti de K) jusqu'à ce point", dist(point_k, cadrage), 6.80, TOLERANCE, 2)
    controle_vrai("passe : A5 a B10 dans son rayon de sortie (il peut être désigné)", dist(visees[5][0], b10) <= rayon_de_sortie(3, R))


def cas_a_chiffrer():
    """Les cas hors situations des notes de relecture, rechiffrés avec la retouche du 14."""
    print()
    print("CAS À CHIFFRER (frontière et K : lignes À REPORTER ; ballon excentré, deux fermeurs du même côté, ligne proche "
          "du ballon : contrôles, la retouche du 14 n'y change rien depuis son tour 2, sauf ligne à 1 m du ballon)")

    # 1. La frontière de la zone : avec axe.marge_entree, la cible glisse au lieu de sauter.
    postes = {4: (8.0, -7.0), 5: (8.0, 7.0)}
    brusque = dict(R)
    brusque["axe.marge_entree"] = 0.0
    dehors = cibles(postes, (25.1, 0.0), (25.1, 0.0), None, brusque)[4][0]
    dedans = cibles(postes, (25.0, 0.0), (25.0, 0.0), None, brusque)[4][0]
    reporter("frontière, rappel du premier tour (axe.marge_entree à 0) : de 25,1 à 25,0 m, la cible de A4 saute de %s m"
             % fr(dist(dehors, dedans), 2))
    for ballon in ((25.1, 0.0), (25.0, 0.0), (24.9, 0.0), (23.5, 0.0), (22.0, 0.0), (21.9, 0.0)):
        visees = cibles(postes, ballon, ballon, None, R)
        reporter("frontière : ballon en %s (h = %s), A4 vise %s (%s)"
                 % (ecrire(ballon, 1), fr(part_entree(ballon, R), 3), ecrire(visees[4][0]), visees[4][1]))
    # Le ballon avance de 25,1 m à 21,9 m par pas de 10 cm : le plus grand déplacement de la cible entre deux positions.
    pire, ou, precedente = 0.0, None, None
    change = False
    for dixiemes in range(251, 218, -1):
        ballon = (dixiemes / 10.0, 0.0)
        cible = cibles(postes, ballon, ballon, None, R)[4][0]
        if cible != cibles(postes, ballon, ballon, None, R, retouche=False)[4][0]:
            change = True
        if precedente is not None and dist(cible, precedente) > pire:
            pire, ou = dist(cible, precedente), ballon[0]
        precedente = cible
    reporter("frontière : ballon de 25,1 m à 21,9 m par pas de 10 cm, la cible de A4 bouge au plus de %s m d'une position "
             "à la suivante (en arrivant à %s m) ; attendu à la main : environ 0,2 m, sans saut"
             % (fr(pire, 2), fr(ou, 1) if ou is not None else "?"))
    controle_vrai("frontière : la retouche du 14 n'y change aucune cible", not change)

    # 2. Ballon sur le côté (décision du tour 3) : F est le point le plus proche, la limite de recul réduit le trajet.
    print("  Ballon excentré (tour 3) : ballon en (10 ; 20), un central posté en (8 ; 5), aucun défenseur désigné.")
    ballon, postes = (10.0, 20.0), {4: (8.0, 5.0)}
    en_zone, g, db = zone_de_danger(ballon, R)
    h = part_entree(ballon, R)
    vise = resserrer(postes[4], ballon, g, R)
    f, ecart, g_etoile, q = fermeture(vise, ballon, R)
    cible, motif = cibles(postes, ballon, ballon, None, R)[4]
    print("    dB = %s m, g = %s, h = %s ; G* = %s ; rayon de fermeture %s m ; limite de recul %s m ; F à %s m du ballon (dK = %s m)"
          % (fr(db, 2), fr(g, 3), fr(h, 3), ecrire(g_etoile), fr(R["axe.rayon_fermeture"], 2), fr(R["axe.recul_max"], 2),
             fr(dist(f, ballon), 2), fr(distance_du_couvreur(ballon, R), 2)))
    controle("ballon excentré : part d'entrée h", h, 0.88, TOLERANCE, 3)
    controle_point("ballon excentré : position visée du central après R99", vise, (8.0, 6.02))
    controle_point("ballon excentré : F, le point de la ligne de tir le plus proche", f, (4.36, 7.69))
    controle("ballon excentré : écart du central à la ligne de tir", ecart, 4.0, TOLERANCE, 2)
    controle_vrai("ballon excentré : le central est fermeur (écart au plus axe.rayon_fermeture)", ecart <= R["axe.rayon_fermeture"])
    controle("ballon excentré : recul demandé pour aller en F (uT − uF)", vise[0] - f[0], 3.64, TOLERANCE, 2)
    controle("ballon excentré : part q permise par le recul", q, 0.275, 0.0006, 3)
    controle_point("ballon excentré : cible du central, T + h × q × (F − T)", cible, (7.12, 6.43))
    controle("ballon excentré : déplacement depuis sa position visée", dist(vise, cible), 0.97, TOLERANCE, 2)
    controle("ballon excentré : recul en u", vise[0] - cible[0], 0.88, TOLERANCE, 2)
    controle_vrai("ballon excentré : le recul ne dépasse pas axe.recul_max", vise[0] - cible[0] <= R["axe.recul_max"] + 1e-9)
    controle_vrai("ballon excentré : motif « fermeture_axe »", motif == "fermeture_axe")
    controle_vrai("ballon excentré : le central n'est PAS dans le triangle (voulu, décision du tour 3)",
                  not dans_le_triangle(cible, ballon))
    controle_vrai("ballon excentré : la retouche du 14 n'y change rien",
                  cible == cibles(postes, ballon, ballon, None, R, retouche=False)[4][0])
    entier = dict(R)
    entier["axe.marge_entree"] = 0.0
    plein = cibles(postes, ballon, ballon, None, entier)[4][0]
    reporter("ballon excentré, pour information : avec h = 1 (axe.marge_entree à 0), la cible serait %s, recul %s m "
             "(attendu : 1,00 m, la limite exacte)" % (ecrire(plein), fr(vise[0] - plein[0], 2)))

    # 3. Deux fermeurs du même côté. D'abord le moteur du 13 (nombres du tour 3 : non-régression du programme),
    #    puis la retouche du 14 : depuis son tour 2 (plancher de 2 m, plus dK), elle n'y change plus rien.
    print("  Deux fermeurs du même côté : ballon en (14 ; 0), A4 posté en (8 ; −7), A5 posté en (10 ; −6), aucun désigné.")
    ballon, postes = (14.0, 0.0), {4: (8.0, -7.0), 5: (10.0, -6.0)}
    _en_zone, g, _db = zone_de_danger(ballon, R)
    vises = {numero: resserrer(poste, ballon, g, R) for numero, poste in postes.items()}
    print("   Moteur du 13 :")
    retenus = choisir_les_fermeurs(vises, ballon, (), R, False)
    for rang, (numero, f, ecart, g_etoile, q) in enumerate(retenus, 1):
        print("    F%d = A%d, G* = %s, F = %s, écart %s m%s, recul demandé %s m, q = %s"
              % (rang, numero, ecrire(g_etoile), ecrire(f), fr(ecart, 2),
                 " (écart au nouveau segment, non retesté)" if rang == 2 else "",
                 fr(vises[numero][0] - f[0], 2), fr(q, 3)))
    controle_vrai("même côté, moteur du 13 : F1 = A5, F2 = A4", [fiche[0] for fiche in retenus] == [5, 4])
    if len(retenus) == 2:
        controle("même côté, moteur du 13 : écart de A5 (F1) à sa ligne de tir", retenus[0][2], 3.65, TOLERANCE, 2)
        controle_vrai("même côté, moteur du 13 : G* de A5 = (0 ; −1,83), G* de A4 = (0 ; +1,83), l'autre moitié du but",
                      meme(retenus[0][3], (0.0, -1.83)) and meme(retenus[1][3], (0.0, 1.83)))
        controle_vrai("même côté, moteur du 13 : q = 1 pour les deux", retenus[0][4] == 1.0 and retenus[1][4] == 1.0)
    avant = cibles(postes, ballon, ballon, None, R, retouche=False)
    _proche, ecart = proche_sur_segment(avant[5][0], ballon, avant[4][0])
    controle_point("même côté, moteur du 13 : cible de A5", avant[5][0], (9.53, -0.58))
    controle_point("même côté, moteur du 13 : cible de A4", avant[4][0], (8.73, 0.69))
    controle("même côté, moteur du 13 : distance entre A4 et A5", dist(avant[4][0], avant[5][0]), 1.5, TOLERANCE, 2)
    controle("même côté, moteur du 13 : distance de A5 à la ligne ballon – A4", ecart, 1.16, TOLERANCE, 2)
    controle_vrai("même côté, moteur du 13 : les deux cibles sont dans le triangle", all(dans_le_triangle(avant[n][0], ballon) for n in (4, 5)))
    print("   Retouche du 14, tour 2 (F à %s m au moins du ballon) :" % fr(R["defense.distance_cadrage"], 2))
    retenus = choisir_les_fermeurs(vises, ballon, (), R, True)
    for rang, (numero, f, ecart, g_etoile, q) in enumerate(retenus, 1):
        print("    F%d = A%d, G* = %s, F = %s (à %s m du ballon), écart %s m, recul demandé %s m, q = %s"
              % (rang, numero, ecrire(g_etoile), ecrire(f), fr(dist(f, ballon), 2), fr(ecart, 2),
                 fr(vises[numero][0] - f[0], 2), fr(q, 3)))
    apres = cibles(postes, ballon, ballon, None, R)
    dire_les_cibles(apres, ballon)
    controle_point("même côté, retouche du 14 : cible de A5", apres[5][0], (9.53, -0.58))
    controle_point("même côté, retouche du 14 : cible de A4", apres[4][0], (8.73, 0.69))
    controle_vrai("même côté, retouche du 14 : les deux cibles sont exactement celles du moteur du 13",
                  all(apres[n][0] == avant[n][0] for n in (4, 5)))
    controle_vrai("même côté, retouche du 14 : les deux cibles sont dans le triangle",
                  all(dans_le_triangle(apres[n][0], ballon) for n in (4, 5)))
    controle_vrai("même côté, retouche du 14 : motif « fermeture_axe » pour les deux",
                  all(apres[n][1] == "fermeture_axe" for n in (4, 5)))

    # 4. Ballon à moins de 2 m du centre du but : K ne sort pas du segment.
    ballon = (1.0, 0.0)
    reporter("ballon en (1 ; 0) : le point de couverture K est %s (le centre du but, précision sous R101)" % ecrire(point_de_couverture(ballon, R)))

    # 5. Problème de fond 1 de la relecture du 14, corrigé au tour 2 de la retouche : la ligne à moins de 5 m
    #    derrière le ballon. Au tour 1, F devait être à dK (6 m) au moins du ballon et le fermeur, borné par
    #    axe.recul_max (1 m), s'arrêtait hors du triangle. Au tour 2, F est le point le plus proche, à 2 m au moins
    #    du ballon : de 6 à 2 m, les cibles sont celles du moteur du 13 ; à 1 m, le plancher joue.
    print("  Ligne proche du ballon (décision du tour 2 de la retouche) : ballon en (14 ; 0), aucun désigné,")
    print("    deux centraux postés en (u ; −7) et (u ; 7), pour u de 8 à 13 (6 à 1 m derrière le ballon).")
    ballon = (14.0, 0.0)
    attendues = {8.0: (7.47, -0.85), 9.0: (8.45, -0.72), 10.0: (9.44, -0.60), 11.0: (10.42, -0.47),
                 12.0: (11.40, -0.34), 13.0: (12.02, -0.26)}
    for u in (8.0, 9.0, 10.0, 11.0, 12.0, 13.0):
        postes = {4: (u, -7.0), 5: (u, 7.0)}
        nom = "ligne à %s m derrière le ballon" % fr(ballon[0] - u, 0)
        toutes_avant = cibles(postes, ballon, ballon, None, R, retouche=False)
        toutes_apres = cibles(postes, ballon, ballon, None, R)
        avant, apres = toutes_avant[4], toutes_apres[4]
        vise = resserrer(postes[4], ballon, zone_de_danger(ballon, R)[1], R)
        f, _ecart, _g, q = fermeture(vise, ballon, R)
        print("    %s : A4 vise %s (%s) ; F à %s m du ballon, recul %s m, q = %s ; moteur du 13 : %s"
              % (nom, ecrire(apres[0]), apres[1], fr(dist(f, ballon), 2), fr(vise[0] - apres[0][0], 2), fr(q, 3), ecrire(avant[0])))
        controle_point(nom + " : cible de A4", apres[0], attendues[u])
        controle_vrai(nom + " : A4 et A5 sont dans le triangle",
                      all(dans_le_triangle(toutes_apres[n][0], ballon) for n in (4, 5)))
        controle_vrai(nom + " : motif « fermeture_axe », q = 1", apres[1] == "fermeture_axe" and q == 1.0)
        controle_vrai(nom + " : A5 est le symétrique de A4",
                      meme(toutes_apres[5][0], (apres[0][0], 0.0 - apres[0][1]), 1e-9))
        if u < 13.0:
            controle_vrai(nom + " : exactement les cibles du moteur du 13",
                          all(toutes_apres[n][0] == toutes_avant[n][0] for n in (4, 5)))
        else:
            controle_point(nom + " : le moteur du 13 visait", avant[0], (12.39, -0.21))
            controle(nom + " : le plancher joue, F est à 2 m du ballon", dist(f, ballon), 2.0, 1e-9, 2)
            controle(nom + " : recul de A4", vise[0] - apres[0][0], 0.98, TOLERANCE, 2)


def main():
    print("PROTÉGER L'AXE ET LE BUT (R97 à R101, retouche du 2026-12-14), pas de 0,1 s. Repère de l'équipe A, qui défend le but en u = 0.")
    if ABSENTS:
        print("Valeurs axe.* absentes de agents.json, prises au tableau de la spécification : " + ", ".join(sorted(ABSENTS)))
    print("Valeurs : " + ", ".join("%s = %s" % (nom, fr(R[nom], 2)) for nom in sorted(DEPART_AXE)))
    for nom in sorted(course.REGLAGES):
        controle("course.py et le fichier de réglage : %s" % nom, course.REGLAGES[nom], R[nom], 1e-9)
    s49()
    s50()
    s50_ballon_bas()
    s51()
    s60()
    cas_a_chiffrer()
    print()
    print("RÉSULTAT : aucun écart" if course.ECARTS == 0 else "RÉSULTAT : %d écart(s)" % course.ECARTS)


if __name__ == "__main__":
    main()
