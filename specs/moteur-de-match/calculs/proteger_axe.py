#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Protéger l'axe et le but (R97 à R101, 2026-12-13) : recalcul des positions attendues des situations S49, S50 et S51
de specs/moteur-de-match/01-etapes-1-2.md, à partir des règles écrites, puis pas par pas (0,1 s).

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/proteger_axe.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise course.py (R8, la course du joueur).

ÉTAT AU 2026-12-13, À LIRE : écrit par design-technique, qui n'a aucun outil pour exécuter un programme.
La version du premier tour a été lancée par le CEO (proteger_axe-sortie.txt : « RÉSULTAT : aucun écart »).
CETTE VERSION (tour 2 : entrée progressive h, deux fermeurs sur deux moitiés du but, variante « cran-3 » de S50 ;
tour 3 : F sans limite, part q permise par le recul, cible T + h × q × (F − T)) N'A JAMAIS ÉTÉ LANCÉE. À lancer par
le CEO ; en cas d'ÉCART ou d'erreur, rendre la sortie à design-technique. Les lignes CONFORME de S49 à S51 ne
doivent pas avoir bougé par rapport à la première sortie. Les nombres du « ballon excentré » (décision du tour 3,
design-tactique) et des « deux fermeurs du même côté » (design-technique) sont faits à la main : la sortie les
contrôle (CONFORME / ÉCART).

Ce qu'on doit voir :
- pour chaque situation, la position attendue de chaque défenseur, son motif, et « dans le triangle : oui / non » ;
- des lignes CONFORME / ÉCART : une valeur écrite dans la spécification (ou, pour « deux fermeurs du même côté »,
  dans le rapport de design-technique, tour 3), comparée à ce que le programme calcule ;
- des lignes À REPORTER : des valeurs que personne n'a calculées à la main (elles ne sont comparées à rien) ;
- en dernière ligne, « RÉSULTAT : aucun écart » ou « RÉSULTAT : N écart(s) ».

D'où viennent les valeurs : jeu/donnees/reglages/agents.json. Les neuf valeurs axe.* n'y sont pas encore (elles y
entreront avec le code) : le programme prend celles du fichier si elles y sont, sinon les valeurs de départ du
tableau des valeurs de la spécification, recopiées plus bas.

Deux parties par situation :
1. LA CIBLE : la position visée, calculée une fois sur l'état de départ (géométrie pure) ;
2. PAS PAR PAS : les joueurs courent (R8, course.py), la désignation est refaite tous les defense.periode pas sur
   les positions RÉELLES (R75), les cibles sont recalculées à chaque pas. C'est cette partie qui dit où sont les
   joueurs à la fin de la durée de la situation, et si un joueur change de rôle en route.

Les lectures que ce programme suppose (à corriger ici si la spécification les tranche autrement) :
- repère de l'équipe A, qui défend le but en u = 0 ; centre du but (0 ; 0), poteaux en v = −3,66 et +3,66 ;
- le porteur B9 est figé, le ballon est tenu, et le ballon est à la position du porteur (B = porteur) ;
- A4 et A5 : attributs à 50, tous les curseurs et consignes au cran 3 sauf écart écrit ; R23 et R24 ne changent
  donc rien (s = 0). R77 (alignement) ne change aucune des valeurs contrôlées : dans S50 les deux joueurs ont le même
  u ; dans S49 et S51 la cible finale est posée « en entier » par R98 et R101. R78 (marquage) ne joue pas : le seul
  adversaire est le porteur, que R78 exclut ;
- désignation (R75) au pas 1, puis tous les defense.periode pas ; candidats : ceux qui ont le porteur dans leur
  rayon de sortie, position réelle, borne comprise ; à attributs égaux le plus petit temps d'accès est la plus
  petite distance ; à égalité, le plus petit numéro ;
- en zone de danger, le défenseur désigné vise la cible de R98 à chaque pas (précision du 2026-12-13 sous R98) ;
- allure : 1 pour le défenseur désigné (R76) ; R28 pour le couvreur et les fermeurs (précision du 2026-12-13
  sous R101 : la spécification ne donnait pas leur allure) ;
- « dans le triangle » : comme LePorteurDecide.cs (DansLeTriangle), bords compris ;
- tour 2, entrée progressive (R97) : h = borner01((axe.distance_danger − dB) / axe.marge_entree), 1 dans la zone
  si la marge vaut 0 ; cible = C0 + h × (C1 − C0). Quand h vaut 1, le programme prend C1 tel quel (aucun arrondi
  nouveau : les nombres de S49 à S51, où h = 1, sont calculés exactement comme au premier tour) ;
- tour 3, recul limité (R100 ; remplace la lecture du tour 2, qui déplaçait F le long de la ligne de tir) : F est
  le point du segment [B, G*] le plus proche de T, sans limite ; l'écart, comparé à axe.rayon_fermeture, est la
  distance de T à ce point. q = 1 si uT − uF ≤ axe.recul_max (borne comprise ; F plus haut que T compris), sinon
  q = axe.recul_max / (uT − uF). La cible du fermeur est T + h × q × (F − T). Quand h = 1 et q = 1, le programme
  prend F tel quel (aucun arrondi nouveau : S49 à S51 sont calculés exactement comme avant) ;
- tour 2, deux moitiés du but (R100) : F1 = le fermeur de plus petit écart, F2 le suivant ; si leurs G* sont dans
  la même moitié, F2 reçoit la borne de l'autre moitié, son F et son q sont recalculés, son écart n'est pas retesté ;
- tour 2, couvreur dans la bande d'entrée (R101) : C0 = la cible de R79 appliquée à lui (la part
  defense.part_couverture du chemin vers la position visée du désigné), C1 = K. Le programme n'a pas de ligne
  défensive : « ligne défensive comprise » n'est pas rejoué.

Limites, dites telles quelles : un porteur figé seulement ; pas de duel, pas de tacle (R80 n'est pas rejouée) ;
hors de la zone de danger ET dans la bande d'entrée (h < 1), un défenseur désigné est supposé « cadrer » (les
trois notes de R76 ne sont pas calculées : le programme l'écrit s'il passe par là). Le ballon mort (point 57)
n'est pas rejoué.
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
LONGUEUR, LARGEUR = 105.0, 68.0
TOLERANCE = 0.006        # les positions de la spécification sont écrites au centimètre

# Valeurs de départ des neuf réglages axe.* (tableau des valeurs de la spécification, 2026-12-13, tour 2 compris).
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


def proche_sur_segment(p, a, b):
    """Le point du segment [a, b] le plus proche de p. Rend (point, distance de p à ce point)."""
    du, dv = b[0] - a[0], b[1] - a[1]
    carre = du * du + dv * dv
    t = borner(((p[0] - a[0]) * du + (p[1] - a[1]) * dv) / carre, 0.0, 1.0) if carre > 0.0 else 0.0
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


def point_interieur(porteur, r):
    """R98 : Gi, le point de la ligne de but vers lequel le défenseur désigné cadre."""
    return (0.0, 0.0 - borner(porteur[1], -DEMI_BUT, DEMI_BUT) * r["axe.part_interieur"])


def cadrage_interieur(porteur, r):
    """R98 : la cible du défenseur désigné en zone de danger."""
    return vers(porteur, point_interieur(porteur, r), r["defense.distance_cadrage"])


def point_de_couverture(ballon, r):
    """R101 : K. « vers » rend le centre du but si dK dépasse dB (précision du 2026-12-13)."""
    db = dist(ballon, (0.0, 0.0))
    dk = min(r["defense.distance_cadrage"] + r["axe.distance_couverture"], (r["defense.distance_cadrage"] + db) / 2.0)
    return vers(ballon, (0.0, 0.0), dk)


def v_vise_par(t, ballon):
    """R100 : l'endroit de la ligne de but que le ballon viserait en passant par T (uT < uB)."""
    return ballon[1] + (t[1] - ballon[1]) * ballon[0] / (ballon[0] - t[0])


def fermeture(t, ballon, r, g_impose=None):
    """
    R100 pour un candidat (uT < uB) : rend (F, écart, G*, q). Tour 3 : F est le point du segment [B, G*] le plus
    proche de T, sans limite ; q est la part du trajet T → F permise par axe.recul_max (1 si le recul demandé,
    uT − uF, est au plus axe.recul_max). « g_impose » : le G* donné au second fermeur (l'autre moitié du but).
    """
    if g_impose is None:
        limite = DEMI_BUT * r["axe.part_cone"]
        g_etoile = (0.0, borner(v_vise_par(t, ballon), -limite, limite))
    else:
        g_etoile = g_impose
    f, ecart = proche_sur_segment(t, ballon, g_etoile)
    recul = t[0] - f[0]
    # recul > axe.recul_max ≥ 0 dans la seconde branche : jamais de division par zéro.
    q = 1.0 if recul <= r["axe.recul_max"] else r["axe.recul_max"] / recul
    return f, ecart, g_etoile, q


def choisir_les_fermeurs(t, ballon, exclus, r):
    """
    R100 : rend la liste [(numéro, F, écart, G*, q)] des fermeurs, dans l'ordre F1, F2, ... Si F1 et F2 ont leur
    G* dans la même moitié du but, F2 reçoit la borne de l'autre moitié, son F et son q sont recalculés (son écart
    rendu est le nouveau, pour information ; il n'est pas retesté).
    """
    candidats = []
    for numero in sorted(t):
        if numero in exclus or not t[numero][0] < ballon[0]:
            continue
        f, ecart, g_etoile, q = fermeture(t[numero], ballon, r)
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
            f, ecart, g_etoile, q = fermeture(t[second], ballon, r, (0.0, autre))
            retenus[1] = (second, f, ecart, g_etoile, q)
    return retenus


def cibles(postes, ballon, porteur, designe, r, journal=None):
    """
    Les cibles de l'équipe sans ballon à un pas, dans l'ordre écrit sous R101 : R21 (ici : le poste), R23, R24
    (neutres), R99, R77 (neutre ici), R78 (ne joue pas), R101 (ou R79 hors zone), R100, puis R75 avec R98.
    « postes » : {numéro: (u ; v)}. Rend {numéro: (cible, motif)}.
    """
    en_zone, g, _db = zone_de_danger(ballon, r)
    h = part_entree(ballon, r) if en_zone else 0.0
    t = dict(postes)
    motif = {numero: "placement" for numero in postes}
    if en_zone:
        for numero in t:
            t[numero] = resserrer(t[numero], ballon, g, r)

    couvreur = None
    if designe is not None:
        autres = sorted(numero for numero in t if numero != designe)
        if en_zone:
            k = point_de_couverture(ballon, r)
            if autres:
                couvreur = min(autres, key=lambda numero: (dist(t[numero], k), numero))
                # Tour 2 : C0 = R79 appliquée au couvreur, C1 = K.
                t0, part = t[designe], r["defense.part_couverture"]
                c0 = (t[couvreur][0] + part * (t0[0] - t[couvreur][0]), t[couvreur][1] + part * (t0[1] - t[couvreur][1]))
                nouveau = melange(c0, k, h)
                if nouveau != t[couvreur]:
                    t[couvreur], motif[couvreur] = nouveau, "couverture"
        elif autres:
            # R79 : le partenaire le plus proche de T0 fait la part defense.part_couverture du chemin.
            t0 = t[designe]
            partenaire = min(autres, key=lambda numero: (dist(t[numero], t0), numero))
            part = r["defense.part_couverture"]
            nouveau = (t[partenaire][0] + part * (t0[0] - t[partenaire][0]), t[partenaire][1] + part * (t0[1] - t[partenaire][1]))
            if nouveau != t[partenaire]:
                t[partenaire], motif[partenaire] = nouveau, "couverture"

    if en_zone:
        # Les F sont tous calculés sur les positions visées d'avant R100, puis posés.
        # Tour 3 : cible = T + h × q × (F − T) ; F tel quel quand h = 1 et q = 1 (h et q sont au plus 1).
        for numero, f, _ecart, _g, q in choisir_les_fermeurs(t, ballon, (designe, couvreur), r):
            nouveau = melange(t[numero], f, h * q)
            if nouveau != t[numero]:
                t[numero], motif[numero] = nouveau, "fermeture_axe"

    if designe is not None:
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
    return {numero: (t[numero], motif[numero]) for numero in t}


# ---------------------------------------------------------------------------------------- pas par pas

def rayon_de_sortie(cran, r):
    return r["defense.rayon_sortie"] * (1.0 + s(cran) * r["defense.part_sortie"])


def allure_de_placement(distance, r, cran_rigueur=3):
    """R28, équipe sans ballon."""
    if distance > r["placement.distance_sprint"]:
        return 1.0
    return borner(r["placement.allure_base"] + s(cran_rigueur) * r["placement.part_replacement"], r["placement.allure_min"], 1.0)


def jouer(postes, porteur, duree, r, cran_effort=3):
    """
    Rend un dictionnaire : « trames » (une par pas : {numéro: (position, motif)}), « designations » (pas, numéro ou
    None, à chaque changement), « poses » ({numéro: premier pas où le joueur est sur sa cible finale}), « notes ».
    """
    joueurs = {}
    for numero, poste in postes.items():
        x, y = jr(poste)
        joueurs[numero] = course.Joueur(x, y)
    rayon = rayon_de_sortie(cran_effort, r)
    periode = int(r["defense.periode"])
    designe, derniere = None, None
    resultat = {"trames": [], "designations": [], "poses": {}, "notes": [], "cibles": {}}
    for k in range(1, duree + 1):
        reel = {numero: uv(j.x, j.y) for numero, j in joueurs.items()}
        if derniere is None or k - derniere >= periode:
            derniere = k
            dans_le_rayon = [numero for numero in sorted(reel) if dist(reel[numero], porteur) <= rayon]
            nouveau = min(dans_le_rayon, key=lambda numero: (dist(reel[numero], porteur), numero)) if dans_le_rayon else None
            if nouveau != designe or not resultat["designations"]:
                resultat["designations"].append((k, nouveau))
            designe = nouveau
        visees = cibles(postes, porteur, porteur, designe, r, resultat["notes"])
        trame = {}
        for numero, j in joueurs.items():
            cible, motif = visees[numero]
            allure = 1.0 if numero == designe else allure_de_placement(dist(reel[numero], cible), r)
            course.pas_nouveau(j, jr(cible), allure, LONGUEUR, LARGEUR)
            position = uv(j.x, j.y)
            trame[numero] = (position, motif)
            if dist(position, cible) <= 1e-9:
                resultat["poses"].setdefault(numero, k)
            else:
                resultat["poses"].pop(numero, None)
        resultat["trames"].append(trame)
        resultat["cibles"] = visees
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


# ---------------------------------------------------------------------------------------- les situations

def s49():
    print()
    print("S49 « axe-cote-but » (R98) : B9 figé en (18 ; 10), A4 posté en (16 ; 16). Durée 40.")
    porteur, postes = (18.0, 10.0), {4: (16.0, 16.0)}
    en_zone, g, db = zone_de_danger(porteur, R)
    print("  Zone de danger : %s (dB = %s m, g = %s, h = %s)" % (oui_non(en_zone), fr(db, 2), fr(g, 3), fr(part_entree(porteur, R), 3)))
    controle_vrai("le ballon est en zone de danger", en_zone)
    controle_vrai("le ballon est entré de toute la marge (h = 1) : le tour 2 ne change rien ici", part_entree(porteur, R) == 1.0)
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


def s50():
    print()
    print("S50 « axe-fermeture » (R97, R99, R100) : B9 figé en (14 ; 0), A4 posté en (8 ; −7), A5 posté en (8 ; 7). Durée 40.")
    porteur, postes = (14.0, 0.0), {4: (8.0, -7.0), 5: (8.0, 7.0)}
    en_zone, g, db = zone_de_danger(porteur, R)
    print("  Zone de danger : %s (dB = %s m, g = %s, h = %s)" % (oui_non(en_zone), fr(db, 2), fr(g, 3), fr(part_entree(porteur, R), 3)))
    controle_vrai("le ballon est entré de toute la marge (h = 1) : le tour 2 ne change rien ici", part_entree(porteur, R) == 1.0)
    controle("distance de A4 au porteur au départ", dist(postes[4], porteur), 9.22, TOLERANCE, 2)
    resserre = resserrer(postes[4], porteur, g, R)
    controle("v de A4 après le resserrement (R99)", resserre[1], -4.9, TOLERANCE, 2)
    f, ecart, g_etoile, q = fermeture(resserre, porteur, R)
    print("  A4 : G* = %s, F = %s, recul demandé %s m, q = %s" % (ecrire(g_etoile), ecrire(f, 3), fr(resserre[0] - f[0], 2), fr(q, 3)))
    controle("écart de A4 à la ligne de tir (R100)", ecart, 4.08, TOLERANCE, 2)
    controle_vrai("le recul demandé à A4 est sous axe.recul_max (q = 1) : le tour 3 ne change rien ici", q == 1.0)
    print("  La cible, sans défenseur désigné :")
    visees = cibles(postes, porteur, porteur, None, R)
    dire_les_cibles(visees, porteur)
    controle_point("cible de A4 (R100)", visees[4][0], (7.47, -0.85))
    controle_point("cible de A5 (R100)", visees[5][0], (7.47, 0.85))
    controle_vrai("les deux cibles sont dans le triangle", all(dans_le_triangle(visees[n][0], porteur) for n in (4, 5)))
    controle_vrai("motif « fermeture_axe » pour les deux", all(visees[n][1] == "fermeture_axe" for n in (4, 5)))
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
    reporter("S50 (a), cran-3 : A4 posé au pas %s, A5 au pas %s (durée 40 : dire si A4 n'est posé que dans les derniers pas)"
             % (resultat["poses"].get(4), resultat["poses"].get(5)))

    # (b) La situation de base : effort_pressing au cran 1 pour A4 et A5 (rayon 4 m), comme S30 (a).
    resultat = jouer(postes, porteur, 40, R, cran_effort=1)
    fin = dire_la_course("(b) effort_pressing au cran 1 (rayon de sortie 4 m) : la situation de base", resultat, porteur)
    controle_vrai("(b) personne n'est jamais désigné", resultat["designations"] == [(1, None)])
    controle_vrai("(b) au pas 40, A4 est posé en (7,47 ; −0,85)", 4 in resultat["poses"] and meme(fin[4][0], (7.47, -0.85)))
    controle_vrai("(b) au pas 40, A5 est posé en (7,47 ; 0,85)", 5 in resultat["poses"] and meme(fin[5][0], (7.47, 0.85)))
    controle_vrai("(b) au pas 40, les deux sont dans le triangle", all(dans_le_triangle(fin[n][0], porteur) for n in (4, 5)))
    if 4 in resultat["poses"]:
        reporter("S50 (b) : A4 posé au pas %d, A5 au pas %s" % (resultat["poses"][4], resultat["poses"].get(5)))

    # Variante « sans-axe » : axe.distance_danger à 0.
    sans = dict(R)
    sans["axe.distance_danger"] = 0.0
    resultat = jouer(postes, porteur, 40, sans, cran_effort=1)
    fin = dire_la_course("variante « sans-axe » (axe.distance_danger à 0)", resultat, porteur)
    controle_vrai("variante : A4 reste en (8 ; −7) et A5 en (8 ; 7)", meme(fin[4][0], (8.0, -7.0)) and meme(fin[5][0], (8.0, 7.0)))
    controle_vrai("variante : le triangle est vide", not any(dans_le_triangle(fin[n][0], porteur) for n in (4, 5)))


def s51():
    print()
    print("S51 « axe-couverture » (R98, R101) : B9 figé en (20 ; 6), A4 posté en (16 ; 9), A5 posté en (10 ; −4). Durée 50.")
    porteur, postes = (20.0, 6.0), {4: (16.0, 9.0), 5: (10.0, -4.0)}
    en_zone, g, db = zone_de_danger(porteur, R)
    print("  Zone de danger : %s (dB = %s m, g = %s, h = %s)" % (oui_non(en_zone), fr(db, 2), fr(g, 3), fr(part_entree(porteur, R), 3)))
    controle_vrai("le ballon est entré de toute la marge (h = 1) : le tour 2 ne change rien ici", part_entree(porteur, R) == 1.0)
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
    print("    (si A5 est membre de la ligne défensive, R79 ne change que son v : (10 ; 2,5), ou le u du meneur ; à dire dans le fichier de la situation)")

    resultat = jouer(postes, porteur, 50, R)
    fin = dire_la_course("valeurs de départ", resultat, porteur)
    controle_vrai("A4 est désigné dès le pas 1 et le reste", resultat["designations"] == [(1, 4)])
    controle_vrai("au pas 50, A4 est posé en (18,14 ; 5,27)", 4 in resultat["poses"] and meme(fin[4][0], (18.14, 5.27)))
    controle_vrai("au pas 50, A5 est posé en (14,25 ; 4,28)", 5 in resultat["poses"] and meme(fin[5][0], (14.25, 4.28)))
    if 5 in resultat["poses"]:
        reporter("S51 : A4 posé au pas %s, A5 au pas %d" % (resultat["poses"].get(4), resultat["poses"][5]))


def cas_a_chiffrer():
    """Les cas hors situations de la note de relecture, rechiffrés avec les décisions des tours 2 et 3."""
    print()
    print("CAS À CHIFFRER, TOURS 2 ET 3 (frontière et K : lignes À REPORTER ; ballon excentré et deux fermeurs du "
          "même côté : contrôles sur les nombres faits à la main)")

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
    for dixiemes in range(251, 218, -1):
        ballon = (dixiemes / 10.0, 0.0)
        cible = cibles(postes, ballon, ballon, None, R)[4][0]
        if precedente is not None and dist(cible, precedente) > pire:
            pire, ou = dist(cible, precedente), ballon[0]
        precedente = cible
    reporter("frontière : ballon de 25,1 m à 21,9 m par pas de 10 cm, la cible de A4 bouge au plus de %s m d'une position "
             "à la suivante (en arrivant à %s m) ; attendu à la main : environ 0,2 m, sans saut"
             % (fr(pire, 2), fr(ou, 1) if ou is not None else "?"))

    # 2. Ballon sur le côté (décision du tour 3) : F est le point le plus proche, la limite de recul réduit le trajet.
    #    Nombres écrits dans la spécification (« Décision du tour 3 », calculés à la main par design-tactique).
    print("  Ballon excentré (tour 3) : ballon en (10 ; 20), un central posté en (8 ; 5), aucun défenseur désigné.")
    ballon, postes = (10.0, 20.0), {4: (8.0, 5.0)}
    en_zone, g, db = zone_de_danger(ballon, R)
    h = part_entree(ballon, R)
    vise = resserrer(postes[4], ballon, g, R)
    f, ecart, g_etoile, q = fermeture(vise, ballon, R)
    cible, motif = cibles(postes, ballon, ballon, None, R)[4]
    print("    dB = %s m, g = %s, h = %s ; G* = %s ; rayon de fermeture %s m ; limite de recul %s m"
          % (fr(db, 2), fr(g, 3), fr(h, 3), ecrire(g_etoile), fr(R["axe.rayon_fermeture"], 2), fr(R["axe.recul_max"], 2)))
    controle("ballon excentré : part d'entrée h", h, 0.88, TOLERANCE, 3)
    controle_point("ballon excentré : position visée du central après R99", vise, (8.0, 6.02))
    controle_point("ballon excentré : F, le point de la ligne de tir le plus proche", f, (4.36, 7.69))
    controle("ballon excentré : écart du central à la ligne de tir (tour 2 : 7,49)", ecart, 4.0, TOLERANCE, 2)
    controle_vrai("ballon excentré : le central est fermeur (écart au plus axe.rayon_fermeture)", ecart <= R["axe.rayon_fermeture"])
    controle("ballon excentré : recul demandé pour aller en F (uT − uF)", vise[0] - f[0], 3.64, TOLERANCE, 2)
    controle("ballon excentré : part q permise par le recul", q, 0.275, 0.0006, 3)
    controle_point("ballon excentré : cible du central, T + h × q × (F − T) (tour 2 : (7,12 ; 12,56))", cible, (7.12, 6.43))
    controle("ballon excentré : déplacement depuis sa position visée (tour 2 : 6,59)", dist(vise, cible), 0.97, TOLERANCE, 2)
    controle("ballon excentré : recul en u", vise[0] - cible[0], 0.88, TOLERANCE, 2)
    controle_vrai("ballon excentré : le recul ne dépasse pas axe.recul_max", vise[0] - cible[0] <= R["axe.recul_max"] + 1e-9)
    controle_vrai("ballon excentré : motif « fermeture_axe »", motif == "fermeture_axe")
    controle_vrai("ballon excentré : le central n'est PAS dans le triangle (voulu, décision du tour 3)",
                  not dans_le_triangle(cible, ballon))
    entier = dict(R)
    entier["axe.marge_entree"] = 0.0
    plein = cibles(postes, ballon, ballon, None, entier)[4][0]
    reporter("ballon excentré, pour information : avec h = 1 (axe.marge_entree à 0), la cible serait %s, recul %s m "
             "(attendu : 1,00 m, la limite exacte)" % (ecrire(plein), fr(vise[0] - plein[0], 2)))

    # 3. Deux fermeurs du même côté : le second prend la borne de l'autre moitié du but. Nombres faits à la main par
    #    design-technique (tour 3 ; aucun recul n'y dépasse axe.recul_max, donc q = 1 et rien ne change du tour 2).
    print("  Deux fermeurs du même côté : ballon en (14 ; 0), A4 posté en (8 ; −7), A5 posté en (10 ; −6), aucun désigné.")
    ballon, postes = (14.0, 0.0), {4: (8.0, -7.0), 5: (10.0, -6.0)}
    _en_zone, g, _db = zone_de_danger(ballon, R)
    vises = {numero: resserrer(poste, ballon, g, R) for numero, poste in postes.items()}
    retenus = choisir_les_fermeurs(vises, ballon, (), R)
    for rang, (numero, f, ecart, g_etoile, q) in enumerate(retenus, 1):
        print("    F%d = A%d, G* = %s, F = %s, écart %s m%s, recul demandé %s m, q = %s"
              % (rang, numero, ecrire(g_etoile), ecrire(f), fr(ecart, 2),
                 " (écart au nouveau segment, non retesté)" if rang == 2 else "",
                 fr(vises[numero][0] - f[0], 2), fr(q, 3)))
    controle_vrai("même côté : F1 = A5, F2 = A4", [fiche[0] for fiche in retenus] == [5, 4])
    if len(retenus) == 2:
        controle("même côté : écart de A5 (F1) à sa ligne de tir", retenus[0][2], 3.65, TOLERANCE, 2)
        controle_vrai("même côté : G* de A5 = (0 ; −1,83), G* de A4 = (0 ; +1,83), l'autre moitié du but",
                      meme(retenus[0][3], (0.0, -1.83)) and meme(retenus[1][3], (0.0, 1.83)))
        controle_vrai("même côté : q = 1 pour les deux (aucun recul au-delà de axe.recul_max)",
                      retenus[0][4] == 1.0 and retenus[1][4] == 1.0)
    visees = cibles(postes, ballon, ballon, None, R)
    _proche, ecart = proche_sur_segment(visees[5][0], ballon, visees[4][0])
    controle_point("même côté : cible de A5", visees[5][0], (9.53, -0.58))
    controle_point("même côté : cible de A4", visees[4][0], (8.73, 0.69))
    controle_vrai("même côté : motif « fermeture_axe » pour les deux", all(visees[n][1] == "fermeture_axe" for n in (4, 5)))
    controle("même côté : distance entre A4 et A5", dist(visees[4][0], visees[5][0]), 1.5, TOLERANCE, 2)
    controle("même côté : distance de A5 à la ligne ballon – A4 (premier tour : 0,00, l'un derrière l'autre)", ecart, 1.16, TOLERANCE, 2)
    controle_vrai("même côté : les deux cibles sont dans le triangle", all(dans_le_triangle(visees[n][0], ballon) for n in (4, 5)))

    # 4. Ballon à moins de 2 m du centre du but : K ne sort pas du segment.
    ballon = (1.0, 0.0)
    reporter("ballon en (1 ; 0) : le point de couverture K est %s (le centre du but, précision sous R101)" % ecrire(point_de_couverture(ballon, R)))


def main():
    print("PROTÉGER L'AXE ET LE BUT (R97 à R101), pas de 0,1 s. Repère de l'équipe A, qui défend le but en u = 0.")
    if ABSENTS:
        print("Valeurs axe.* absentes de agents.json, prises au tableau de la spécification : " + ", ".join(sorted(ABSENTS)))
    print("Valeurs : " + ", ".join("%s = %s" % (nom, fr(R[nom], 2)) for nom in sorted(DEPART_AXE)))
    for nom in sorted(course.REGLAGES):
        controle("course.py et le fichier de réglage : %s" % nom, course.REGLAGES[nom], R[nom], 1e-9)
    s49()
    s50()
    s51()
    cas_a_chiffrer()
    print()
    print("RÉSULTAT : aucun écart" if course.ECARTS == 0 else "RÉSULTAT : %d écart(s)" % course.ECARTS)


if __name__ == "__main__":
    main()
