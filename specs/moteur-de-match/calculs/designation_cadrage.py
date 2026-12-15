#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Désigner le défenseur au ballon par l'accès au point de cadrage (R115, 2026-12-15, design-tactique) : calcul pas par
pas (0,1 s) des valeurs attendues de specs/moteur-de-match/01-etapes-1-2.md pour S63 (et ses variantes), et relecture
de S57 et S62 avec la règle. Tour 2 du 15 : la retouche du va-et-vient (temps d'accès lancé, rang du désigné lu sur sa
cible, garde de la sortie, rang 2 au plus proche du porteur), S64 et les photos des tests 25 à 28.

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/designation_cadrage.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise compensation_tete_tir.py (la règle d'avant R115, R75
et R106 lecture B, pour comparer), defense.py (R75, R76, R79) et course.py (R7, R8).

ÉTAT :
- parties 1 à 3 (R115 telle que codée le 15, « règle du 15 ») : lancées par la Qualité le 2026-12-15, « aucun écart »,
  sortie identique à designation_cadrage-sortie.txt. Tour 2 : les deux « + 1e-9 » de la règle du 15 sont retirés
  (le moteur compare sans tolérance, relecture du CTO, point 5) ; aucun nombre de ces parties ne doit changer ;
- parties 4 et 5 (retouche du tour 2) : écrites par design-tactique le 2026-12-15, qui n'a aucun outil pour exécuter
  un programme. JAMAIS LANCÉES : à lancer par le CEO. Si le programme s'arrête sur une erreur Python, rendre le message
  à design-tactique. En cas d'ÉCART, le programme fait foi, sauf erreur de programme.
- parties 4 et 5 lancées par le CEO le 2026-12-15 : 1 ÉCART, S64 (0 mise en place sur 30 avec un aller-retour, règle
  du 15). Tour 3 (design-tactique, JAMAIS LANCÉ) : diagnostic, A3 se replie dans S64 (poste visé (38 ; 2)), grille de 42,
  témoin du tour 2 rejoué, trace pas par pas, et test de sens 31 (le défaut 1 en deux photos, sans scène). Le relevé
  ajouté à jouer_r115 (« suite », « rangs ») ne change aucune scène ; aucun nombre des parties 1 à 4 ne doit changer.
- durée : la partie 5 joue le test 31 (135 positions) et deux grilles de 42 mises en place ; compter deux à quatre minutes.

Ce qu'on doit voir : en dernière ligne « RÉSULTAT : aucun écart », ou le nombre de lignes ÉCART, à rendre à
design-tactique. Trois sortes de lignes :
- CONFORME / ÉCART : un nombre ou un constat écrit dans la spécification, comparé à ce que le programme calcule ;
- À REPORTER : ce que personne ne pouvait calculer à la main (pas de pose, k lancés, mise en place de S64) ;
- À LIRE : une lecture de la règle que le programme a dû choisir.

La règle du 15 (R115 telle qu'écrite et codée le 15) :
- K(t) est le point de cadrage de R76 calculé sur le porteur prolongé P(t) = P + V × t, chaque coordonnée de P(t)
  arrêtée à sa ligne (le porteur prolongé glisse le long de la ligne : cas limite 3) ;
- t_J est le plus petit t = k × 0,1 s tel que la durée de course départ arrêté jusqu'à K(t) soit ≤ t (durée de R75 et
  R7, sans réaction, sans retirer controle.rayon) ; rang 1 : course ≤ rayon ; rang 2 : porteur dans le rayon ;
- choix dans le rang 1, sinon le rang 2 : plus petit k, puis le désigné en place, puis la course, puis le numéro ;
- quand : premier pas ; cas (e) relu (le désigné n'est pas de rang 1 et un autre l'est) ; période.
La retouche du tour 2 (spécification, « Retouche du tour 2 ») :
- (1) t_J et la course se lisent sur une copie du joueur, prise avec sa position ET sa vitesse, qui court vers le
  point fixe M_k = K(k × 0,1) selon R8 (allure 1, avec freinage) : k est le premier pas où la copie y est posée au pas
  k au plus tard ; la course d_J est la longueur du trajet de la copie ; rang 1 : d_J ≤ rayon × (1 + 10⁻⁹), la
  constante de calcul de R8 (d_J est une somme) ;
- (2) le désigné en place est mesuré sur la cible de son option, calculée sur P(t) (cadrage : K ; coupe : le point de
  la ligne [P(t), X] le plus proche de lui ; pressing : P(t)) ; le programme ne joue ni R98 ni R102 (scènes hors zone
  de danger ; un pressing est supposé couvert) ;
- (3) à une désignation de période, le désigné en place reste s'il est de rang 1, ou s'il est de rang 2 et que
  personne n'est de rang 1 ;
- (4) au rang 2, le plus petit temps d'accès au porteur de R75 (R57, réaction comprise), puis le désigné en place,
  puis le numéro.
Communs : vitesse d'un joueur déplacé par la situation = son déplacement du pas d'avant divisé par 0,1 s (0 au pas 1) ;
R79 : le couvreur est le plus proche du poste du désigné, il fait la moitié du chemin ; allure de R28 ; le désigné court
(allure 1) vers la cible de son option (R76) ; aucun tacle n'est rejoué (scènes « sans tacle possible »). Attributs à
50 et curseurs au cran 3. Repère du journal pour les calculs ; positions affichées dans le repère de A.
"""

import math
import os
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, ICI)
import course  # noqa: E402
import defense as D  # noqa: E402
import compensation_tete_tir as C  # noqa: E402  (la règle d'avant R115 : R75 et R106, lecture B ; son main() n'est pas lancé)

R = D.R
DT = course.DT
fr = course.fr
controle = course.controle
controle_vrai = course.controle_vrai
noter = D.noter
TOLERANCE = 0.006
MARGE = C.MARGE_DEPASSE
MARGE_DE_CALCUL = course.MARGE_DE_CALCUL     # constante de calcul de R8, pas un réglage


# ---------------------------------------------------------------------------------------- R115 : la mesure

def borner_terrain(p):
    """Cas limite 3 : chaque coordonnée s'arrête à sa ligne (le porteur prolongé glisse le long de la ligne)."""
    return (course.borner(p[0], -52.5, 52.5), course.borner(p[1], -34.0, 34.0))


def point_de_cadrage(p_por):
    """R76 : à defense.distance_cadrage du porteur, vers le centre du but de A (ce centre si le porteur en est plus près)."""
    return D.vers(p_por, D.BUT["A"], R["defense.distance_cadrage"])


def prolonge(p_por, v_por, t):
    return borner_terrain((p_por[0] + v_por[0] * t, p_por[1] + v_por[1] * t))


def mesure(position, p_por, v_por, pas_max=6000):
    """Règle du 15. Rend (k, M, d) : le premier pas k où le joueur, départ arrêté, peut être en K(k × 0,1), ce point M,
    et la course d jusqu'à M (ligne droite). Comparaison sans tolérance, comme le moteur (tour 2 : « + 1e-9 » retiré)."""
    for k in range(0, pas_max + 1):
        t = k * DT
        point = point_de_cadrage(prolonge(p_por, v_por, t))
        if C.duree(D.dist(position, point)) <= t:
            return k, point, D.dist(position, point)
    return None, None, None


def copie_vers(position, vitesse, cible, k_max, limite=6000):
    """
    Retouche du tour 2, (1). Le temps lancé avec freinage (R57, variante 2.1e, n_attente) à rayon nul : une copie du
    joueur, prise dans l'état du pas (position et vitesse), court vers le point fixe « cible » (R8 puis R9, allure 1,
    freinage de R8 ; aucune autre règle). Rend (n, longueur) : le pas où R8 la pose sur la cible (0 si elle y est déjà,
    à l'arrêt) et la longueur de son trajet jusque-là ; (None, None) si elle n'y est pas posée au pas k_max.
    k_max None : sans limite (vers un point fixe, R8 pose toujours la copie ; « limite » n'est qu'un garde-fou).
    """
    if position[0] == cible[0] and position[1] == cible[1] and vitesse[0] == 0.0 and vitesse[1] == 0.0:
        return 0, 0.0
    j = course.Joueur(position[0], position[1], vx=vitesse[0], vy=vitesse[1])
    longueur = 0.0
    n = 0
    while (k_max is None or n < k_max) and n < limite:
        n += 1
        x, y = j.x, j.y
        course.pas_nouveau(j, cible, 1.0, 105.0, 68.0)
        longueur += math.hypot(j.x - x, j.y - y)
        if j.x == cible[0] and j.y == cible[1]:          # R8 pose la copie exactement sur sa cible
            return n, longueur
    return None, None


def mesure_lancee(position, vitesse, p_por, v_por, cible_de=None, pas_max=6000):
    """
    Retouche du tour 2, (1) et (2). Rend (k, M, d) : le premier k tel que la copie vers M_k = cible_de(P(k × 0,1)) y
    est posée au pas k au plus tard ; M = M_k ; d = longueur du trajet de la copie. cible_de : K de R76 par défaut ;
    pour le désigné en place, la cible de son option. Deux raccourcis exacts, qui ne changent aucun résultat :
    - un k est sauté si M_k est plus loin que k × 0,1 × max(vitesse maximale, vitesse actuelle) : la copie ne va
      jamais plus vite (R8 rapproche sa vitesse de la vitesse voulue, plafonnée) ;
    - dès que P(t) ne bouge plus (porteur arrêté, ou ses deux coordonnées arrêtées à leur ligne), M est fixe : une
      seule copie, et k = max(ce k, le pas de pose).
    Les scènes de ce programme n'ont pas de partenaire X qui bouge : M ne dépend que de P(t).
    """
    cible_de = cible_de or point_de_cadrage
    borne = max(course.vitesse_maximale(course.Joueur(0.0, 0.0)), math.hypot(vitesse[0], vitesse[1]))
    for k in range(0, pas_max + 1):
        t = k * DT
        p = prolonge(p_por, v_por, t)
        point = cible_de(p)
        if prolonge(p_por, v_por, t + DT) == p:
            n, longueur = copie_vers(position, vitesse, point, None)
            if n is None:
                return None, None, None
            return max(k, n), point, longueur
        if D.dist(position, point) > k * DT * borne:
            continue
        n, longueur = copie_vers(position, vitesse, point, k)
        if n is not None:
            return k, point, longueur
    return None, None, None


def cible_prolongee(j, option, x):
    """Retouche du tour 2, (2) : la cible de l'option du désigné, calculée sur P(t) (R76 ; ni R98 ni R102 ici)."""
    if option == "coupe_ligne" and x is not None:
        position = D.ou(j)
        return lambda p: D.proche_sur_segment(position, p, x, R["defense.distance_cadrage"])[0]
    if option == "pressing":
        return lambda p: p
    return point_de_cadrage


def de_rang_1(m, rayon, regle):
    if m[0] is None:
        return False
    return m[2] <= rayon if regle == "du 15" else m[2] <= rayon * (1.0 + MARGE_DE_CALCUL)


def acces_r75(position, p_por):
    """R75 (mesure d'avant R115) : temps d'accès de R57 au porteur, réaction comprise (anticipation 50 : 0,7 s)."""
    return C.acces(position, p_por, D.reaction_en_secondes(50))


def compter_allers_retours(designations):
    """A → B → A : une désignation qui rend la place au joueur qui l'avait juste avant le désigné précédent (même
    porteur ; « personne » ne compte pas). Rend le nombre et le nombre de changements de désigné."""
    suite = [n for _k, n, _o, _c, _g in designations if n is not None]
    changements = sum(1 for i in range(1, len(suite)) if suite[i] != suite[i - 1])
    retours = sum(1 for i in range(2, len(suite)) if suite[i] == suite[i - 2] and suite[i] != suite[i - 1])
    return retours, changements


# ---------------------------------------------------------------------------------------- jouer une scène

def jouer_r115(postes, porteur, duree_en_pas, cran_effort=3, regle="du 15", partenaires=(), imposes=None, vises=None):
    """
    Les défenseurs de A (postes {numéro: (u, v)}), un porteur B donné par une fonction (sa position dans l'état du pas k).
    À chaque pas : désignation selon R115 (« du 15 » ou « tour 2 ») ; option de R76 à chaque désignation ; couverture
    (R79) ; course (R8).
    - partenaires : positions figées des partenaires du porteur (pour la coupe de R76) ;
    - imposes {numéro: (g, pas_libre)} : g(k) rend (u, v), la position imposée dans l'état du pas k ; jusqu'au pas
      pas_libre − 1 le joueur est « déplacé par la situation » (pas candidat, pas de course) ; au pas pas_libre il est
      posé en g(pas_libre) avec la vitesse (g(k) − g(k − 1)) / 0,1, puis il décide et court ;
    - vises {numéro: (u, v)} : son poste visé (placement), s'il diffère de sa position de départ.
    """
    imposes = imposes or {}
    vises = vises or {}
    joueurs = {numero: D.joueur("A", numero, uv[0], uv[1], effort_pressing=cran_effort, tacle=0) for numero, uv in postes.items()}
    for numero, uv in vises.items():
        joueurs[numero].poste = D.jr(*uv)
    rayon = D.rayon_de_sortie(cran_effort)
    periode = int(R["defense.periode"])
    part = R["defense.part_couverture"]
    designe, derniere, option, x_coupe = None, None, None, None
    r = {"designations": [], "toutes": [], "trames": [], "poses": {}, "cibles": {}, "mesures": {}, "illogiques": 0,
         "depasses_en_cadrage": 0, "pas_en_cadrage": 0}
    for k in range(1, duree_en_pas + 1):
        p_por = porteur(k)
        avant = porteur(k - 1) if k > 1 else p_por
        v_por = ((p_por[0] - avant[0]) / DT, (p_por[1] - avant[1]) / DT)
        r["porteur"] = p_por
        bloques = set()
        for numero, (g, libre) in imposes.items():
            if k <= libre:
                j = joueurs[numero]
                ici = D.jr(*g(k))
                la = D.jr(*g(k - 1)) if k > 1 else ici
                j.x, j.y = ici
                j.vx, j.vy = (ici[0] - la[0]) / DT, (ici[1] - la[1]) / DT
                if k < libre:
                    bloques.add(numero)
        libres = [n for n in sorted(joueurs) if n not in bloques]
        reel = {numero: D.ou(j) for numero, j in joueurs.items()}
        vit = {numero: (j.vx, j.vy) for numero, j in joueurs.items()}
        if regle == "du 15":
            m = {n: mesure(reel[n], p_por, v_por) for n in libres}
        else:
            m = {n: mesure_lancee(reel[n], vit[n], p_por, v_por) for n in libres}
        r["mesures"][k] = m
        rang1 = [n for n in libres if de_rang_1(m[n], rayon, regle)]
        rang2 = [n for n in libres if D.dist(reel[n], p_por) <= rayon]

        def rang_du_designe():
            if designe is None or designe not in m:
                return False
            if regle == "du 15" or option == "cadrage":
                return designe in rang1
            propre = mesure_lancee(reel[designe], vit[designe], p_por, v_por, cible_prolongee(joueurs[designe], option, x_coupe))
            return de_rang_1(propre, rayon, regle)

        d_r1 = rang_du_designe()
        autres_r1 = [n for n in rang1 if n != designe]
        cause = None
        if derniere is None:
            cause = "premier pas"
        elif designe is not None and not d_r1 and autres_r1:
            cause = "cas (e)"
        elif k - derniere >= periode:
            cause = "période"
        if cause is not None:
            derniere = k
            if regle == "du 15":
                reserve = rang1 if rang1 else rang2
                rang = 1 if rang1 else 2
                nouveau = min(reserve, key=lambda n: (m[n][0], 0 if n == designe else 1, m[n][2], n)) if reserve else None
            elif cause == "cas (e)":
                nouveau, rang = min(autres_r1, key=lambda n: (m[n][0], m[n][2], n)), 1
            elif cause == "période" and designe is not None and (d_r1 or (not autres_r1 and designe in rang2)):
                nouveau, rang = designe, (1 if d_r1 else 2)                    # (3) la garde de la sortie
            elif rang1:
                nouveau, rang = min(rang1, key=lambda n: (m[n][0], 0 if n == designe else 1, m[n][2], n)), 1
            elif rang2:
                nouveau, rang = min(rang2, key=lambda n: (acces_r75(reel[n], p_por), 0 if n == designe else 1, n)), 2
            else:
                nouveau, rang = None, None
            if nouveau is not None:
                option, _notes, x_coupe = D.notes_du_defenseur(joueurs[nouveau], p_por, "B", tuple(partenaires))
            else:
                option, x_coupe = None, None
            if nouveau != designe or not r["designations"]:
                r["designations"].append((k, nouveau, option, cause, rang))
            r["toutes"].append((k, nouveau, cause, rang))
            designe = nouveau
        # Test de logique (test de sens 23) : après la désignation du pas, le désigné n'est jamais hors du rang 1 (lu
        # sur sa cible au tour 2) quand un autre y est.
        if designe is not None and not rang_du_designe() and any(n != designe for n in rang1):
            r["illogiques"] += 1
        # Relevé (tour 3) : sans effet sur la scène, pour la trace pas par pas de S64.
        r.setdefault("suite", {})[k] = designe
        r.setdefault("rangs", {})[k] = (list(rang1), list(rang2), {n: D.dist(reel[n], p_por) for n in libres})
        if designe is not None and option == "cadrage":
            r["pas_en_cadrage"] += 1
            if C.depasse("A", reel[designe], p_por):
                r["depasses_en_cadrage"] += 1
        cibles = {numero: (j.poste, "placement") for numero, j in joueurs.items()}
        if designe is not None:
            cibles[designe] = (D.cible_du_defenseur(joueurs[designe], option, p_por, x_coupe), option)
            autres = [n for n in sorted(joueurs) if n != designe and n not in bloques]
            if autres:
                t0 = joueurs[designe].poste
                partenaire = min(autres, key=lambda n: (D.dist(joueurs[n].poste, t0), n))
                t = joueurs[partenaire].poste
                cibles[partenaire] = ((t[0] + part * (t0[0] - t[0]), t[1] + part * (t0[1] - t[1])), "couverture")
        trame = {}
        for numero, j in joueurs.items():
            cible, motif = cibles[numero]
            if numero in bloques:
                trame[numero] = (D.ou(j), "deplace")
                continue
            allure = 1.0 if numero == designe else C.allure_r28(D.dist(reel[numero], cible))
            course.pas_nouveau(j, cible, allure, 105.0, 68.0)
            trame[numero] = (D.ou(j), motif)
            if D.meme_point(D.ou(j), cible):
                r["poses"].setdefault(numero, k)
            else:
                r["poses"].pop(numero, None)
        r["trames"].append(trame)
        r["cibles"] = cibles
    r["allers_retours"], r["changements"] = compter_allers_retours(r["designations"])
    return r


def dire(r):
    return " ; ".join("pas %d : %s (%s%s)" % (k, "personne" if n is None else "A%d, %s" % (n, option), cause,
                                              "" if n is None else ", rang %d" % rang)
                      for k, n, option, cause, rang in r["designations"])


def premier_pas_de(res, numero):
    return next((e[0] for e in res["toutes"] if e[1] == numero), None)


def fin_posee(r, numero, uv, motif):
    fin = r["trames"][-1]
    return numero in r["poses"] and D.dist(fin[numero][0], D.jr(*uv)) <= TOLERANCE and fin[numero][1] == motif


def memes_designations(a, b):
    return [(k, n) for k, n, _c, _g in a["toutes"]] == [(k, n) for k, n, _c, _g in b["toutes"]]


# ---------------------------------------------------------------------------------------- S63

def porteur_s63(k):
    """B9 déplacé par la situation : de (50 ; 0) vers le but de A, 0,5 m par pas pendant les pas 1 à 20, puis immobile en
    (40 ; 0). Position dans l'état du pas k (la fin du pas k − 1)."""
    return D.jr(50.0 - 0.5 * min(max(k - 1, 0), 20), 0.0)


def porteur_s63_arret(_k):
    return D.jr(50.0, 0.0)


POSTES_S63 = {3: (37.0, 3.0), 7: (56.5, 0.0)}


def partie_s63():
    print()
    print("1. S63 « milieu-depasse » (règle du 15) : B9 déplacé de (50 ; 0) vers le but à 5 m/s pendant 20 pas, puis immobile en")
    print("   (40 ; 0) ; A7, milieu, posté en (56,5 ; 0) : 6,5 m derrière le ballon (dépassé) ; A3, central, posté en (37 ; 3) :")
    print("   13,34 m devant, côté but. Ni l'un ni l'autre n'est membre de la ligne. Durée 40.")
    rayon = D.rayon_de_sortie(3)
    p1 = porteur_s63(1)
    a3, a7 = D.jr(37.0, 3.0), D.jr(56.5, 0.0)
    controle("S63 : distance de A3 au porteur au pas 1 (m)", D.dist(a3, p1), 13.34, 0.005, 2)
    controle("S63 : distance de A7 au porteur au pas 1 (m)", D.dist(a7, p1), 6.5, 0.005, 2)
    controle_vrai("S63 : A7 est dépassé (u 56,5 > 50 + marge), A3 ne l'est pas",
                  C.depasse("A", a7, p1) and not C.depasse("A", a3, p1))
    k7, _m7, d7 = mesure(a7, p1, (0.0, 0.0))
    k3, _m3, d3 = mesure(a3, p1, (0.0, 0.0))
    controle("S63, pas 1 (porteur à l'arrêt dans l'état du pas 1) : course de A7 jusqu'à K (m)", d7, 8.5, 0.005, 2)
    controle("S63, pas 1 : course de A3 jusqu'à K (m)", d3, 11.40, 0.005, 2)
    controle("S63, pas 1 : t de A7 (pas ; 2,089 s)", k7, 21, 0)
    controle_vrai("S63, pas 1 : personne n'est de rang 1 (8,5 et 11,40 m > %s m) ; A7 seul de rang 2" % fr(rayon, 1),
                  d7 > rayon and d3 > rayon and D.dist(a7, p1) <= rayon and D.dist(a3, p1) > rayon)
    print("   Mesures à la main du pas 2 (porteur en (49,5 ; 0), vitesse 5 m/s vers le but ; joueurs à leur poste, à quelques")
    print("   centimètres près) :")
    p2 = porteur_s63(2)
    v2 = (-5.0, 0.0)
    k3, m3, d3 = mesure(a3, p2, v2)
    k7, m7, d7 = mesure(a7, p2, v2)
    controle("S63, pas 2 : t de A3 (pas)", k3, 15, 0)
    C.controle_point("S63, pas 2 : point de rencontre de A3", m3, (40.0, 0.0))
    controle("S63, pas 2 : course de A3 jusqu'à ce point (m)", d3, 4.24, 0.005, 2)
    controle("S63, pas 2 : t de A7 (pas ; il ne rattrape le point qu'à 7,6 s, le porteur étant prolongé)", k7, 76, 0)
    controle("S63, pas 2 : course de A7 (m)", d7, 47.0, 0.005, 2)

    r = jouer_r115(POSTES_S63, porteur_s63, 40)
    noter("S63 (R115) : %s" % dire(r))
    if 2 in r["mesures"]:
        m = r["mesures"][2]
        noter("S63 (R115), pas 2, positions du moteur : A3 t = %s pas, course %s m ; A7 t = %s pas, course %s m"
              % (m[3][0], fr(m[3][2], 2), m[7][0], fr(m[7][2], 2)))
    controle_vrai("S63, test de sens 16 : A7 désigné au pas 1 (rang 2, faute de mieux), A3 au pas 2 (cas (e)), et A3 à "
                  "chaque désignation jusqu'au pas 40",
                  [(k, n, c, g) for k, n, _o, c, g in r["designations"]] == [(1, 7, "premier pas", 2), (2, 3, "cas (e)", 1)]
                  and all(e[1] == 3 for e in r["toutes"] if e[0] >= 2))
    controle_vrai("S63 : A3 cadre au pas 2", len(r["designations"]) > 1 and r["designations"][1][2] == "cadrage")
    fin63 = r["trames"][-1]
    controle_vrai("S63 : au pas 40, A3 est en (37,88 ; 0,16), motif « cadrage », pas encore posé sur sa cible (38 ; 0)",
                  3 not in r["poses"] and fin63[3][1] == "cadrage" and D.dist(fin63[3][0], D.jr(37.88, 0.16)) <= 0.01)
    controle_vrai("S63 : au pas 40, A7 est posé en (46,75 ; 1,5), motif « couverture »", fin_posee(r, 7, (46.75, 1.5), "couverture"))
    controle("S63, test de sens 23 : pas où le désigné n'est pas de rang 1 alors qu'un autre l'est", r["illogiques"], 0, 0)
    noter("S63 (R115) : au pas 40 : %s" % C.dire_la_fin(r, r["porteur"]))
    noter("S63 (R115) : pas avec un désigné en cadrage : %d, dont cadreur dépassé : %d"
          % (r["pas_en_cadrage"], r["depasses_en_cadrage"]))

    print("   Règle d'avant R115 (R115 éteinte : R75 et R106, lecture B) :")
    auj = C.jouer_compensation(POSTES_S63, porteur_s63, 40)
    relais = premier_pas_de(auj, 3)
    noter("S63, R115 éteinte : %s" % C.dire_les_designations(auj))
    controle_vrai("S63, R115 éteinte (s63-sans-regle) : A7 désigné au pas 1, A3 au pas 11 (calculé : pas %s)" % relais,
                  auj["designations"][0][1] == 7 and relais == 11)
    noter("S63, R115 éteinte : au pas 40 : %s" % C.dire_la_fin(auj, auj["porteur"]))

    print("   Variante « arret » (B9 figé en (50 ; 0)) :")
    ar = jouer_r115(POSTES_S63, porteur_s63_arret, 40)
    noter("S63 arret (R115) : %s" % dire(ar))
    controle_vrai("S63 arret, test de sens 17 : A7 est désigné à chaque désignation, jamais A3",
                  all(e[1] == 7 for e in ar["toutes"]))
    noter("S63 arret (R115) : au pas 40 : %s" % C.dire_la_fin(ar, ar["porteur"]))
    auj_ar = C.jouer_compensation(POSTES_S63, porteur_s63_arret, 40)
    noter("S63 arret, R115 éteinte : %s" % C.dire_les_designations(auj_ar))
    controle_vrai("S63 arret-sans-regle, test de sens 17 (corrigé au tour 2) : A7 à chaque désignation, jamais A3, "
                  "comme avec R115", all(n == 7 for _k, n, *_reste in auj_ar["designations"] if n is not None)
                  and all(n is not None for _k, n, *_reste in auj_ar["designations"][:1]))
    a_lire("S63 arret : avec ou sans R115, le milieu derrière le porteur revient cadrer (en passant au travers du porteur : "
           "le moteur n'a pas de collision) ; sans R115, A3 n'a le porteur dans son rayon qu'une fois A7 revenu côté but, "
           "et A3, couvreur, est écarté du choix de période (R106, tour 5) : la scène ne montre donc aucun écart entre "
           "les deux règles. Point 106.")


# ---------------------------------------------------------------------------------------- S57, S62 relues

def partie_s57_s62():
    print()
    print("2. S57 et S62 relues avec R115 (règle du 15)")
    p57 = D.jr(40.0, 0.0)
    k4, _m, d4 = mesure(D.jr(34.0, 2.0), p57, (0.0, 0.0))
    k6, _m, d6 = mesure(D.jr(43.0, 1.0), p57, (0.0, 0.0))
    controle("S57, pas 1 : t de A4 (pas ; 1,495 s)", k4, 15, 0)
    controle("S57, pas 1 : t de A6 (pas ; 1,597 s)", k6, 16, 0)
    r57 = jouer_r115({4: (34.0, 2.0), 6: (43.0, 1.0)}, lambda _k: p57, 40)
    noter("S57 (R115) : %s" % dire(r57))
    controle_vrai("S57, test de sens 22 : A4 à chaque désignation, jamais A6, sans écarter le couvreur",
                  all(e[1] == 4 for e in r57["toutes"]))
    controle_vrai("S57 : au pas 40, A4 posé en (38 ; 0) « cadrage », A6 posé en (38,5 ; 1,5) « couverture »",
                  fin_posee(r57, 4, (38.0, 0.0), "cadrage") and fin_posee(r57, 6, (38.5, 1.5), "couverture"))

    p1 = C.porteur_de_s62(1)
    k6, _m, _d = mesure(D.jr(50.5, 3.0), p1, (0.0, 0.0))
    k4, _m, d4 = mesure(D.jr(40.0, 0.0), p1, (0.0, 0.0))
    controle("S62, pas 1 : t de A6 (pas ; 1,397 s)", k6, 14, 0)
    controle("S62, pas 1 : t de A4 (pas ; 2,018 s)", k4, 21, 0)
    controle("S62, pas 1 : course de A4 (m ; borne du rayon, comprise)", d4, 8.0, 0.005, 2)
    p2 = C.porteur_de_s62(2)
    k4, m4, d4 = mesure(D.jr(40.0, 0.0), p2, (-7.0, 0.0))
    k6, _m, d6 = mesure(D.jr(50.5, 3.0), p2, (-7.0, 0.0))
    controle("S62, pas 2 (porteur en (49,3 ; 0) à 7 m/s, joueurs à leur poste) : t de A4 (pas)", k4, 9, 0)
    C.controle_point("S62, pas 2 : point de rencontre de A4", m4, (41.0, 0.0))
    controle("S62, pas 2 : t de A6 (pas ; il ne rattrape le point qu'au but)", k6, 82, 0)
    controle("S62, pas 2 : course de A6 (m)", d6, 50.59, 0.005, 2)
    r62 = jouer_r115({4: (40.0, 0.0), 6: (50.5, 3.0)}, C.porteur_de_s62, 40)
    noter("S62 (R115) : %s" % dire(r62))
    controle_vrai("S62, test de sens 22 : A6 au pas 1, A4 au pas 2 (cas (e) relu), puis A4 jusqu'au pas 40",
                  [(k, n) for k, n, _o, _c, _g in r62["designations"]] == [(1, 6), (2, 4)]
                  and all(e[1] == 4 for e in r62["toutes"] if e[0] >= 2))
    controle_vrai("S62 : au pas 40, A4 posé en (44,5 ; 0), A6 posé en (45,25 ; 1,5)",
                  fin_posee(r62, 4, (44.5, 0.0), "cadrage") and fin_posee(r62, 6, (45.25, 1.5), "couverture"))
    seul = jouer_r115({6: (50.5, 3.0)}, C.porteur_de_s62, 40)
    controle_vrai("S62 seul : A6 désigné aux pas 1, 6, … 36 et à aucun autre (calculé : %s)"
                  % ", ".join(str(e[0]) for e in seul["toutes"]),
                  [e[0] for e in seul["toutes"]] == list(range(1, 41, 5)) and all(e[1] == 6 for e in seul["toutes"]))


# ---------------------------------------------------------------------------------------- photos (tests unitaires)

def partie_photos():
    print()
    print("3. Photos seules (tests de sens 18 à 21, règle du 15)")
    rayon = D.rayon_de_sortie(3)
    p = D.jr(50.0, 0.0)
    # 20 : borne du rayon. Joueur côté but, sur l'axe : la course jusqu'à K vaut u_K − u_J.
    _k, _m, d = mesure(D.jr(40.0, 0.0), p, (0.0, 0.0))
    controle_vrai("test 20 : course de 8,00 m (joueur en (40 ; 0)) : rang 1, borne comprise", d <= rayon)
    _k, _m, d = mesure(D.jr(39.99, 0.0), p, (0.0, 0.0))
    controle_vrai("test 20 : course de 8,01 m (joueur en (39,99 ; 0)) : pas de rang 1", d > rayon)
    # 21 : vitesse du porteur lue.
    k_arret, _m, d_arret = mesure(D.jr(37.0, 3.0), D.jr(49.5, 0.0), (0.0, 0.0))
    k_court, _m, d_court = mesure(D.jr(37.0, 3.0), D.jr(49.5, 0.0), (-5.0, 0.0))
    controle("test 21 : porteur arrêté, course (m)", d_arret, 10.92, 0.005, 2)
    controle("test 21 : porteur à 5 m/s, t (pas)", k_court, 15, 0)
    controle_vrai("test 21 : A3 en (37 ; 3), porteur en (49,5 ; 0) arrêté : pas de rang 1 (course %s m)" % fr(d_arret, 2),
                  d_arret > rayon)
    controle_vrai("test 21 : même photo, porteur à 5 m/s vers le but : rang 1 (course %s m, %s pas)" % (fr(d_court, 2), k_court),
                  d_court <= rayon)
    # 18 : égalité au pas près. Deux joueurs symétriques par rapport à l'axe : même k, même course.
    ka, _m, da = mesure(D.jr(44.0, 3.0), p, (0.0, 0.0))
    kb, _m, db = mesure(D.jr(44.0, -3.0), p, (0.0, 0.0))
    controle_vrai("test 18 : A5 en (44 ; 3) et A2 en (44 ; −3) : même t (%s pas) et même course" % ka, ka == kb and da == db)
    controle("test 18 : t (pas ; 1,581 s pour 5 m)", ka, 16, 0)
    controle("test 18 : course (m)", da, 5.0, 0.005, 2)
    a_lire("test 18 : sans désigné en place, A2 (plus petit numéro) ; avec A5 désigné en place, A5 garde.")


# ---------------------------------------------------------------------------------------- tour 2 : scènes relues

def partie_retouche_scenes():
    print()
    print("4. Retouche du tour 2 : les scènes de R115 rejouées (temps lancé, rang du désigné sur sa cible, garde, rang 2 au")
    print("   plus proche). Attendu : mêmes désignations aux mêmes pas, mêmes poses au pas 40 ; seuls les k changent.")
    cas = [
        ("S63", POSTES_S63, porteur_s63),
        ("S63 arret", POSTES_S63, porteur_s63_arret),
        ("S57", {4: (34.0, 2.0), 6: (43.0, 1.0)}, lambda _k: D.jr(40.0, 0.0)),
        ("S62", {4: (40.0, 0.0), 6: (50.5, 3.0)}, C.porteur_de_s62),
        ("S62 seul", {6: (50.5, 3.0)}, C.porteur_de_s62),
    ]
    for nom, postes, porteur in cas:
        ancien = jouer_r115(postes, porteur, 40, regle="du 15")
        nouveau = jouer_r115(postes, porteur, 40, regle="tour 2")
        noter("%s (tour 2) : %s" % (nom, dire(nouveau)))
        controle_vrai("%s (tour 2) : mêmes désignations, aux mêmes pas, que la règle du 15" % nom, memes_designations(ancien, nouveau))
        fin_a, fin_n = ancien["trames"][-1], nouveau["trames"][-1]
        controle_vrai("%s (tour 2) : mêmes positions et motifs au pas 40" % nom,
                      all(D.dist(fin_a[n][0], fin_n[n][0]) <= 1e-6 and fin_a[n][1] == fin_n[n][1] for n in fin_a))
        controle("%s (tour 2) : test de sens 23, pas illogiques" % nom, nouveau["illogiques"], 0, 0)
        controle("%s (tour 2) : allers-retours" % nom, nouveau["allers_retours"], 0, 0)
        if nom in ("S63", "S62"):
            m = nouveau["mesures"][2]
            noter("%s (tour 2), pas 2, k lancés : %s" % (nom, " ; ".join(
                "A%d t = %s pas, course %s m" % (n, m[n][0], "—" if m[n][2] is None else fr(m[n][2], 2)) for n in sorted(m))))
        if nom == "S57":
            m = nouveau["mesures"][1]
            noter("S57 (tour 2), pas 1, k lancés (avec freinage) : A4 %s pas, A6 %s pas (règle du 15 : 15 et 16)"
                  % (m[4][0], m[6][0]))
            controle_vrai("S57 (tour 2), pas 1 : A4 arrive encore avant A6", m[4][0] < m[6][0])


# ---------------------------------------------------------------------------------------- tour 2 : photos 25 à 28

def partie_retouche_photos():
    print()
    print("5. Retouche du tour 2 : photos (tests de sens 25 à 28) et S64")
    rayon = D.rayon_de_sortie(3)
    p = D.jr(50.0, 0.0)
    arret = (0.0, 0.0)

    # 20 et 18 relus avec la mesure lancée (joueurs à l'arrêt : la course est la ligne droite).
    _k, _m, d = mesure_lancee(D.jr(40.0, 0.0), arret, p, arret)
    controle_vrai("test 20 relu (tour 2) : trajet de la copie à l'arrêt, 8,00 m (calculé %s) : rang 1" % fr(d, 9),
                  de_rang_1((0, None, d), rayon, "tour 2"))
    _k, _m, d = mesure_lancee(D.jr(39.99, 0.0), arret, p, arret)
    controle_vrai("test 20 relu (tour 2) : 8,01 m : pas de rang 1", not de_rang_1((0, None, d), rayon, "tour 2"))
    ka, _m, da = mesure_lancee(D.jr(44.0, 3.0), arret, p, arret)
    kb, _m, db = mesure_lancee(D.jr(44.0, -3.0), arret, p, arret)
    controle_vrai("test 18 relu (tour 2) : A5 et A2 symétriques : même k (%s pas) et même course (%s m)" % (ka, texte(da)),
                  ka == kb and da == db)
    k_court, m_court, d_court = mesure_lancee(D.jr(37.0, 3.0), arret, D.jr(49.5, 0.0), (-5.0, 0.0))
    noter("test 21 relu (tour 2) : porteur à 5 m/s, A3 à l'arrêt : k = %s pas, rencontre %s, course %s m"
          % (k_court, D.ecrire(m_court), texte(d_court)))
    controle_vrai("test 21 relu (tour 2) : rang 1", de_rang_1((k_court, m_court, d_court), rayon, "tour 2"))

    # 25 : l'élan. Porteur arrêté en (50 ; 0), K = (48 ; 0). J en (41 ; 0), à 7 m de K.
    k0, _m, d0 = mesure_lancee(D.jr(41.0, 0.0), arret, p, arret)
    kf, _m, df = mesure_lancee(D.jr(41.0, 0.0), (-5.0, 0.0), p, arret)     # 5 m/s vers son but : à l'opposé de K
    kv, _m, dv = mesure_lancee(D.jr(41.0, 0.0), (5.0, 0.0), p, arret)      # 5 m/s vers K
    noter("test 25 (élan) : J en (41 ; 0) à l'arrêt : %s pas, %s m ; lancé à 5 m/s à l'opposé de K : %s pas, %s m ; "
          "lancé à 5 m/s vers K : %s pas, %s m" % (k0, texte(d0), kf, texte(df), kv, texte(dv)))
    controle("test 25 : à l'arrêt, course (m)", d0, 7.0, 0.005, 2)
    controle_vrai("test 25 : à l'arrêt, rang 1 (règle du 15 aussi : 7,00 m)", de_rang_1((k0, None, d0), rayon, "tour 2"))
    controle_vrai("test 25 : lancé à l'opposé, il doit freiner et revenir : course > 8 m, pas de rang 1 (à la main : "
                  "environ 11,2 m, 7 + 2 × 2,1)", not de_rang_1((kf, None, df), rayon, "tour 2"))
    controle_vrai("test 25 : lancé vers K : rang 1, plus tôt qu'à l'arrêt", de_rang_1((kv, None, dv), rayon, "tour 2") and kv < k0)

    # 26 : désigné en pressing, mesuré sur sa cible. Porteur arrêté en (50 ; 0).
    a5, a3 = D.jr(57.5, 0.0), D.jr(40.0, 0.0)
    _k, _m, d_propre = mesure_lancee(a5, arret, p, arret, cible_de=lambda q: q)
    _k, _m, d_k = mesure_lancee(a5, arret, p, arret)
    _k, _m, d_a3 = mesure_lancee(a3, arret, p, arret)
    controle("test 26 : A5 (pressing) jusqu'au porteur (m)", d_propre, 7.5, 0.005, 2)
    controle("test 26 : A5 jusqu'à K (m)", d_k, 9.5, 0.005, 2)
    controle_vrai("test 26 : A5 de rang 1 sur sa cible, pas sur K ; A3 de rang 1 sur K (8,00 m) : la règle du 15 ferait "
                  "un cas (e) vers A3, la retouche non",
                  de_rang_1((0, None, d_propre), rayon, "tour 2") and not de_rang_1((0, None, d_k), rayon, "tour 2")
                  and de_rang_1((0, None, d_a3), rayon, "tour 2"))

    # 27 : désigné en coupe_ligne, mesuré sur sa cible. Porteur arrêté en (50 ; 0), X = B10 figé en (20 ; 10).
    a6, b10 = D.jr(40.0, 6.0), D.jr(20.0, 10.0)
    option, notes, x = D.notes_du_defenseur(D.joueur("A", 6, 40.0, 6.0), p, "B", (b10,))
    noter("test 27 : notes de A6 : %s" % ", ".join("%s %s" % (o, fr(v, 4)) for o, v in notes.items()))
    controle_vrai("test 27 : R76 donne `coupe_ligne` à A6 (X = B10)", option == "coupe_ligne" and x == b10)
    cible = D.proche_sur_segment(a6, p, b10, R["defense.distance_cadrage"])[0]
    C.controle_point("test 27 : cible de coupe de A6", cible, (39.2, 3.6))
    _k, _m, d_propre = mesure_lancee(a6, arret, p, arret, cible_de=cible_prolongee(D.joueur("A", 6, 40.0, 6.0), "coupe_ligne", b10))
    _k, _m, d_k = mesure_lancee(a6, arret, p, arret)
    controle("test 27 : A6 jusqu'à sa cible de coupe (m)", d_propre, 2.53, 0.005, 2)
    controle("test 27 : A6 jusqu'à K (m)", d_k, 10.0, 0.005, 2)
    controle_vrai("test 27 : A6 de rang 1 sur sa cible, pas sur K", de_rang_1((0, None, d_propre), rayon, "tour 2")
                  and not de_rang_1((0, None, d_k), rayon, "tour 2"))

    # 28 : porteur en diagonale vers la touche (cas limite 3). B9 en (40 ; 28), vitesse (−4 ; +4) m/s dans le repère
    # de A, soit (−4 ; −4) dans le repère du journal. J à l'arrêt en (26 ; 30).
    p28, v28, j28 = D.jr(40.0, 28.0), (-4.0, -4.0), D.jr(26.0, 30.0)
    k, m, d = mesure_lancee(j28, arret, p28, v28)
    u, v = D.uv(m)
    noter("test 28 (diagonale) : k = %s pas, rencontre (%s ; %s), course %s m" % (k, fr(u, 2), fr(v, 2), texte(d)))
    arrete = point_de_cadrage(D.jr(34.0, 34.0))
    controle_vrai("test 28 : le porteur prolongé glisse le long de la touche : rencontre en deçà de u = %s (là où un arrêt "
                  "complet à la ligne la mettrait)" % fr(D.uv(arrete)[0], 2), u < D.uv(arrete)[0] - 0.01)
    k_15, m_15, d_15 = mesure(j28, p28, v28)
    noter("test 28, règle du 15 (départ arrêté) : k = %s pas, rencontre %s, course %s m (à la main : 18 pas, 5,99 m)"
          % (k_15, D.ecrire(m_15), texte(d_15)))

    partie_test31()
    partie_s64()


def vitesse_uv(u, v, du, dv):
    """Vitesse dans le repère du journal d'un joueur en (u ; v) qui se déplace de (du ; dv) par pas (repère de A)."""
    a, b = D.jr(u, v), D.jr(u + du, v + dv)
    return ((b[0] - a[0]) / DT, (b[1] - a[1]) / DT)


def partie_test31():
    """
    Test de sens 31 (tour 3) : le défaut 1 en deux photos, sans scène. Porteur constant : B9 en (50 ; 0), 5,5 m/s vers le
    but. J remonte à 4,4 m/s (+u). Photo 2 : un pas plus tard, le porteur a avancé de 0,55 m et J a
    fait exactement le premier pas de sa copie lancée (il court au mieux vers son point de rencontre, en freinant).
    Rien n'a changé dans la situation : un rang 1 qui disparaît entre les deux photos est un défaut de la mesure.
    - règle du 15 (départ arrêté) : au moins une position où J est de rang 1 à la photo 1 et ne l'est plus à la photo 2 ;
    - retouche (1) : aucune (en suivant sa copie, le trajet restant ne fait que baisser).
    Grille : u de 36 à 50, v de 1 à 9 (pas de 1 m).
    """
    print()
    print("   Test de sens 31 (photo, défaut 1) : porteur constant (50 ; 0) à 5,5 m/s ; J remonte à 4,4 m/s ; photo 2 un pas plus")
    print("   tard, J ayant fait le premier pas de sa copie lancée. Grille u 36 à 50, v 1 à 9.")
    rayon = D.rayon_de_sortie(3)
    p1 = D.jr(50.0, 0.0)
    v_por = vitesse_uv(50.0, 0.0, -0.55, 0.0)
    p2 = (p1[0] + v_por[0] * DT, p1[1] + v_por[1] * DT)
    bascules_15, bascules_l, faux_rang_1, exemple = 0, 0, 0, None
    for u in range(36, 51):
        for v in range(1, 10):
            j1, vit1 = D.jr(float(u), float(v)), vitesse_uv(float(u), float(v), 0.44, 0.0)
            a15 = mesure(j1, p1, v_por)
            l1 = mesure_lancee(j1, vit1, p1, v_por)
            if l1[0] is None:
                continue
            copie = course.Joueur(j1[0], j1[1], vx=vit1[0], vy=vit1[1])
            course.pas_nouveau(copie, l1[1], 1.0, 105.0, 68.0)
            j2, vit2 = (copie.x, copie.y), (copie.vx, copie.vy)
            b15 = mesure(j2, p2, v_por)
            l2 = mesure_lancee(j2, vit2, p2, v_por)
            r15_1, r15_2 = de_rang_1(a15, rayon, "du 15"), de_rang_1(b15, rayon, "du 15")
            rl_1, rl_2 = de_rang_1(l1, rayon, "tour 2"), de_rang_1(l2, rayon, "tour 2")
            if r15_1 and not rl_1:
                faux_rang_1 += 1
            if r15_1 and not r15_2:
                bascules_15 += 1
                if exemple is None:
                    exemple = (u, v, a15[2], b15[2], l1[2], l2[2])
            if rl_1 and not rl_2:
                bascules_l += 1
    noter("test 31 : positions où la règle du 15 donne le rang 1 à un joueur que la copie lancée n'y met pas : %d" % faux_rang_1)
    if exemple is not None:
        u, v, d1, d2, l1d, l2d = exemple
        noter("test 31, premier exemple : J en (%d ; %d) : départ arrêté %s m puis %s m ; trajet lancé %s m puis %s m"
              % (u, v, texte(d1), texte(d2), texte(l1d), texte(l2d)))
    controle_vrai("test 31 : règle du 15, au moins une position perd le rang 1 en un pas, porteur constant et J au mieux "
                  "(calculé : %d)" % bascules_15, bascules_15 > 0)
    controle("test 31 : retouche (1), positions qui perdent le rang 1 en un pas", bascules_l, 0, 0)


# ---------------------------------------------------------------------------------------- tour 2 : S64

def porteur_s64(k):
    """B9 déplacé par la situation : de (50 ; 0) vers le but de A à 5,5 m/s (0,55 m par pas), sans arrêt ni virage."""
    return D.jr(50.0 - 0.55 * max(k - 1, 0), 0.0)


REPLI_S64 = (38.0, 2.0)     # tour 3 : la place de A3 dans le bloc, côté but, une fois le ballon passé (il se replie)


def mise_en_place_s64(u0, v0, repli=True):
    """A3, milieu dépassé, posté en (55 ; 2). A4, central, déplacé par la situation de (u0 ; v0) vers l'avant (+u) à
    4,4 m/s pendant les pas 1 à 5 (il remonte avec sa ligne), libre au pas 6 avec cette vitesse ; son poste visé est
    12 m plus haut (u0 + 12 ; v0).
    Tour 3 : repli=True, le poste visé de A3 est REPLI_S64 : le milieu dépassé se replie entre le ballon et son but,
    au lieu de remonter vers (55 ; 2) dès qu'il n'est plus désigné. C'est ce que montre le cas de la Qualité : au pas
    14348, B3 avait encore le porteur dans son rayon (rang 2, course 18,9 m). repli=False : S64 du tour 2 (témoin)."""
    def g(k):
        return (u0 + 0.44 * (min(max(k, 1), 6) - 1), v0)
    vises = {4: (u0 + 12.0, v0)}
    if repli:
        vises[3] = REPLI_S64
    return {3: (55.0, 2.0), 4: (u0, v0)}, {4: (g, 6)}, vises


def tracer(nom, r):
    """Trace pas par pas (tour 3) : désigné après la désignation du pas ; pour chaque candidat : k, course, rang,
    distance au porteur."""
    for k in sorted(r["mesures"]):
        m = r["mesures"][k]
        rang1, rang2, dist = r["rangs"][k]
        morceaux = []
        for n in sorted(m):
            kk, _p, d = m[n]
            rang = "r1" if n in rang1 else ("r2" if n in rang2 else "-")
            morceaux.append("A%d k %s, course %s, %s, porteur à %s" % (n, "—" if kk is None else kk, texte(d), rang, fr(dist[n], 2)))
        suite = r["suite"][k]
        print("   TRACE %s pas %d : désigné %s ; %s" % (nom, k, "personne" if suite is None else "A%d" % suite, " ; ".join(morceaux)))


GRILLE_S64 = [(u0, v0) for u0 in (29.0, 31.0, 33.0, 35.0, 37.0, 39.0, 41.0) for v0 in (3.0, 4.0, 5.0, 6.0, 7.0, 8.0)]


def partie_s64():
    print()
    print("   S64 « va-et-vient » : porteur à vitesse constante (5,5 m/s vers le but, 40 pas) ; A3 milieu dépassé ; A4 central")
    print("   qui remonte à 4,4 m/s, libre au pas 6. Grille de 42 mises en place de A4 (u0 de 29 à 41, v0 de 3 à 8).")
    print("   Tour 3 : A3 se replie vers (38 ; 2) (S64 du tour 2 : il remontait vers (55 ; 2), rejouée en témoin).")
    temoin = 0
    for u0, v0 in GRILLE_S64:
        postes, imposes, vises = mise_en_place_s64(u0, v0, repli=False)
        if jouer_r115(postes, porteur_s64, 40, regle="du 15", imposes=imposes, vises=vises)["allers_retours"] > 0:
            temoin += 1
    noter("S64 du tour 2 (A3 sans repli), règle du 15 : %d mises en place sur %d donnent un aller-retour (sortie du tour 2 : 0 "
          "sur 30 ; A3, une fois couvreur, remonte et sort du rayon du porteur : personne ne peut reprendre la sortie)"
          % (temoin, len(GRILLE_S64)))
    avec_va_et_vient = []
    for u0, v0 in GRILLE_S64:
        postes, imposes, vises = mise_en_place_s64(u0, v0)
        ancien = jouer_r115(postes, porteur_s64, 40, regle="du 15", imposes=imposes, vises=vises)
        if ancien["allers_retours"] > 0:
            avec_va_et_vient.append((u0, v0, ancien))
    noter("S64, règle du 15 : %d mises en place sur %d donnent au moins un aller-retour" % (len(avec_va_et_vient), len(GRILLE_S64)))
    controle_vrai("S64 : la règle du 15 reproduit le va-et-vient B4/B3 de la Qualité dans au moins une mise en place",
                  bool(avec_va_et_vient))
    if not avec_va_et_vient:
        postes, imposes, vises = mise_en_place_s64(33.0, 6.0)
        tracer("S64 (33 ; 6) règle du 15", jouer_r115(postes, porteur_s64, 40, regle="du 15", imposes=imposes, vises=vises))
        a_lire("S64 : aucune mise en place de la grille ne reproduit le va-et-vient ; rendre cette sortie (avec la TRACE) à "
               "design-tactique. Le test 31 (photo) reste la preuve du défaut 1.")
        return
    restants = 0
    for u0, v0, ancien in avec_va_et_vient:
        postes, imposes, vises = mise_en_place_s64(u0, v0)
        nouveau = jouer_r115(postes, porteur_s64, 40, regle="tour 2", imposes=imposes, vises=vises)
        if nouveau["allers_retours"] > 0:
            restants += 1
            noter("S64 (%s ; %s), tour 2 : aller-retour restant : %s" % (fr(u0, 0), fr(v0, 0), dire(nouveau)))
    noter("S64, retouche du tour 2 : %d de ces %d mises en place gardent un aller-retour" % (restants, len(avec_va_et_vient)))
    u0, v0, ancien = avec_va_et_vient[0]
    postes, imposes, vises = mise_en_place_s64(u0, v0)
    nouveau = jouer_r115(postes, porteur_s64, 40, regle="tour 2", imposes=imposes, vises=vises)
    tracer("S64 retenue, règle du 15", ancien)
    if nouveau["allers_retours"] > 0:
        tracer("S64 retenue, tour 2", nouveau)
    noter("S64, mise en place retenue (la première de la grille) : A4 déplacé de (%s ; %s) à (%s ; %s) pendant les pas 1 à 5, "
          "libre au pas 6, poste visé (%s ; %s) ; A3 posté en (55 ; 2), poste visé (38 ; 2)"
          % (fr(u0, 0), fr(v0, 0), fr(u0 + 2.2, 1), fr(v0, 0), fr(u0 + 12.0, 0), fr(v0, 0)))
    noter("S64 variante regle-du-15 : %s ; allers-retours %d pour %d changements"
          % (dire(ancien), ancien["allers_retours"], ancien["changements"]))
    noter("S64 (tour 2) : %s ; allers-retours %d pour %d changements"
          % (dire(nouveau), nouveau["allers_retours"], nouveau["changements"]))
    controle("S64, test de sens 29 : allers-retours avec la retouche (mise en place retenue)", nouveau["allers_retours"], 0, 0)
    controle("S64 (tour 2) : test de sens 23, pas illogiques", nouveau["illogiques"], 0, 0)


def texte(x):
    return "—" if x is None else fr(x, 2)


def main():
    print("DÉSIGNER LE DÉFENSEUR AU BALLON PAR L'ACCÈS AU POINT DE CADRAGE (R115), pas par pas de 0,1 s.")
    print("Valeurs lues : defense.rayon_sortie %s m, defense.distance_cadrage %s m, defense.periode %s pas, "
          "compensation.marge %s m (mesure seulement ; R115 ne la lit pas)"
          % (fr(R["defense.rayon_sortie"], 1), fr(R["defense.distance_cadrage"], 1), R["defense.periode"], fr(MARGE, 1)))
    for nom in course.REGLAGES:
        course.REGLAGES[nom] = R[nom]
    partie_s63()
    partie_s57_s62()
    partie_photos()
    partie_retouche_scenes()
    partie_retouche_photos()
    print()
    print("VALEURS À REPORTER dans specs/moteur-de-match/01-etapes-1-2.md (R115, S63, S64, tests 16 à 29) :" if course.ECARTS == 0 else
          "VALEURS CALCULÉES (ne rien reporter avant d'avoir rendu les lignes ÉCART à design-tactique) :")
    for ligne in D.A_REPORTER:
        print("  - " + ligne)
    print()
    print("RÉSULTAT : aucun écart." if course.ECARTS == 0 else
          "RÉSULTAT : %d ÉCART(S). Le programme fait foi, sauf erreur de programme : rendre les lignes ÉCART." % course.ECARTS)
    return 0 if course.ECARTS == 0 else 1


def a_lire(texte_a_lire):
    print("   À LIRE : " + texte_a_lire)


if __name__ == "__main__":
    sys.exit(main())
