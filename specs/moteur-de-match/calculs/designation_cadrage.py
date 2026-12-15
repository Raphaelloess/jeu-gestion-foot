#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Désigner le défenseur au ballon par l'accès au point de cadrage (R115, 2026-12-15, design-tactique) : calcul pas par
pas (0,1 s) des valeurs attendues de specs/moteur-de-match/01-etapes-1-2.md pour S63 (et ses variantes), et relecture
de S57 et S62 avec la règle.

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/designation_cadrage.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise compensation_tete_tir.py (la règle d'aujourd'hui, R75
et R106 lecture B, pour comparer), defense.py (R75, R76, R79) et course.py (R8).

ÉTAT : écrit par design-tactique le 2026-12-15, qui n'a aucun outil pour exécuter un programme. JAMAIS LANCÉ : à lancer
par le CEO. Si le programme s'arrête sur une erreur Python, rendre le message à design-tactique. En cas d'ÉCART, le
programme fait foi, sauf erreur de programme.

Ce qu'on doit voir : en dernière ligne « RÉSULTAT : aucun écart », ou le nombre de lignes ÉCART, à rendre à
design-tactique. Trois sortes de lignes :
- CONFORME / ÉCART : un nombre ou un constat écrit dans la spécification (R115, ligne S63, tests de sens 16 à 24),
  comparé à ce que le programme calcule ;
- À REPORTER : ce que personne ne pouvait calculer à la main (pas de pose, suite des désignations de la règle
  d'aujourd'hui) ;
- À LIRE : une lecture de la règle que le programme a dû choisir.

Les lectures que ce programme suppose (R115 telle qu'écrite) :
- le point de cadrage K(t) est celui de R76 (à defense.distance_cadrage du porteur, vers le centre du but de A ; le
  centre lui-même si le porteur en est plus près), calculé sur le porteur prolongé P(t) = P + V × t, V étant sa vitesse
  dans l'état du pas, P(t) arrêté aux limites du terrain ;
- t_J est le plus petit t = k × 0,1 s (k entier, 0 compris) tel que la durée de course départ arrêté jusqu'à K(t)
  soit ≤ t (durée de R75 et R7, SANS la réaction de R57 : le porteur est sous les yeux de tous, rien ne surprend ; pas
  de controle.rayon retiré : on occupe un point) ;
- rang 1 : la course jusqu'au point de rencontre M = K(t_J) est au plus le rayon de sortie (borne comprise) ; rang 2 :
  le porteur est dans le rayon de sortie (le test de R75 d'aujourd'hui) ; le choix se fait dans le rang 1 s'il n'est
  pas vide, sinon dans le rang 2 ; plus petit k, puis le désigné en place, puis la plus courte course, puis le plus
  petit numéro ;
- quand désigner : premier pas ; cas (e) relu : le désigné en place n'est pas de rang 1 et un autre l'est ; période ;
- vitesse d'un porteur déplacé par la situation : son déplacement du pas d'avant divisé par 0,1 s (0 au pas 1) ;
- R79 : le couvreur est le plus proche du poste du désigné, il fait la moitié du chemin (defense.part_couverture) ;
  allure de R28 ; le désigné court (allure 1) vers la cible de son option (R76) ;
- aucun tacle n'est rejoué (les scènes sont « sans tacle possible »).
Attributs à 50 et curseurs au cran 3. Repère du journal pour les calculs ; positions affichées dans le repère de A.
"""

import math
import os
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, ICI)
import course  # noqa: E402
import defense as D  # noqa: E402
import compensation_tete_tir as C  # noqa: E402  (la règle d'aujourd'hui : R75 et R106, lecture B ; son main() n'est pas lancé)

R = D.R
DT = course.DT
fr = course.fr
controle = course.controle
controle_vrai = course.controle_vrai
noter = D.noter
TOLERANCE = 0.006
MARGE = C.MARGE_DEPASSE


# ---------------------------------------------------------------------------------------- R115 : la mesure

def borner_terrain(p):
    return (course.borner(p[0], -52.5, 52.5), course.borner(p[1], -34.0, 34.0))


def point_de_cadrage(p_por):
    """R76 : à defense.distance_cadrage du porteur, vers le centre du but de A (ce centre si le porteur en est plus près)."""
    return D.vers(p_por, D.BUT["A"], R["defense.distance_cadrage"])


def mesure(position, p_por, v_por, pas_max=6000):
    """Rend (k, M, d) : le premier pas k où le joueur peut être en K(k × 0,1), ce point M, et la course d jusqu'à M."""
    for k in range(0, pas_max + 1):
        t = k * DT
        p = borner_terrain((p_por[0] + v_por[0] * t, p_por[1] + v_por[1] * t))
        point = point_de_cadrage(p)
        if C.duree(D.dist(position, point)) <= t + 1e-9:
            return k, point, D.dist(position, point)
    return None, None, None


def jouer_r115(postes, porteur, duree_en_pas, cran_effort=3):
    """
    Les défenseurs de A (postes {numéro: (u, v)}), un porteur B donné par une fonction (sa position dans l'état du pas k).
    À chaque pas : désignation selon R115 ; option de R76 à chaque désignation ; couverture (R79) ; course (R8).
    """
    joueurs = {numero: D.joueur("A", numero, uv[0], uv[1], effort_pressing=cran_effort, tacle=0) for numero, uv in postes.items()}
    rayon = D.rayon_de_sortie(cran_effort)
    periode = int(R["defense.periode"])
    part = R["defense.part_couverture"]
    designe, derniere, option = None, None, None
    r = {"designations": [], "toutes": [], "trames": [], "poses": {}, "cibles": {}, "mesures": {}, "illogiques": 0,
         "depasses_en_cadrage": 0, "pas_en_cadrage": 0}
    for k in range(1, duree_en_pas + 1):
        p_por = porteur(k)
        avant = porteur(k - 1) if k > 1 else p_por
        v_por = ((p_por[0] - avant[0]) / DT, (p_por[1] - avant[1]) / DT)
        r["porteur"] = p_por
        reel = {numero: D.ou(j) for numero, j in joueurs.items()}
        m = {numero: mesure(reel[numero], p_por, v_por) for numero in reel}
        r["mesures"][k] = m
        rang1 = [n for n in sorted(reel) if m[n][0] is not None and m[n][2] <= rayon + 1e-9]
        rang2 = [n for n in sorted(reel) if D.dist(reel[n], p_por) <= rayon + 1e-9]
        cause = None
        if derniere is None:
            cause = "premier pas"
        elif designe is not None and designe not in rang1 and any(n != designe for n in rang1):
            cause = "cas (e)"
        elif k - derniere >= periode:
            cause = "période"
        if cause is not None:
            derniere = k
            reserve = rang1 if rang1 else rang2
            rang = 1 if rang1 else 2
            nouveau = min(reserve, key=lambda n: (m[n][0], 0 if n == designe else 1, m[n][2], n)) if reserve else None
            option = D.notes_du_defenseur(joueurs[nouveau], p_por, "B", ())[0] if nouveau is not None else None
            if nouveau != designe or not r["designations"]:
                r["designations"].append((k, nouveau, option, cause, rang))
            r["toutes"].append((k, nouveau, cause, rang))
            designe = nouveau
        # Test de logique (test de sens 23) : après la désignation du pas, le désigné n'est jamais hors du rang 1 quand
        # un autre y est.
        if designe is not None and designe not in rang1 and any(n != designe for n in rang1):
            r["illogiques"] += 1
        if designe is not None and option == "cadrage":
            r["pas_en_cadrage"] += 1
            if C.depasse("A", reel[designe], p_por):
                r["depasses_en_cadrage"] += 1
        cibles = {numero: (j.poste, "placement") for numero, j in joueurs.items()}
        if designe is not None:
            cibles[designe] = (D.cible_du_defenseur(joueurs[designe], option, p_por, None), option)
            autres = [n for n in sorted(joueurs) if n != designe]
            if autres:
                t0 = joueurs[designe].poste
                partenaire = min(autres, key=lambda n: (D.dist(joueurs[n].poste, t0), n))
                t = joueurs[partenaire].poste
                cibles[partenaire] = ((t[0] + part * (t0[0] - t[0]), t[1] + part * (t0[1] - t[1])), "couverture")
        trame = {}
        for numero, j in joueurs.items():
            cible, motif = cibles[numero]
            allure = 1.0 if numero == designe else C.allure_r28(D.dist(reel[numero], cible))
            course.pas_nouveau(j, cible, allure, 105.0, 68.0)
            trame[numero] = (D.ou(j), motif)
            if D.meme_point(D.ou(j), cible):
                r["poses"].setdefault(numero, k)
            else:
                r["poses"].pop(numero, None)
        r["trames"].append(trame)
        r["cibles"] = cibles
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
    print("1. S63 « milieu-depasse » (R115) : B9 déplacé de (50 ; 0) vers le but à 5 m/s pendant 20 pas, puis immobile en")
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

    print("   Règle d'aujourd'hui (R115 éteinte : R75 et R106, lecture B) :")
    auj = C.jouer_compensation(POSTES_S63, porteur_s63, 40)
    relais = premier_pas_de(auj, 3)
    noter("S63, R115 éteinte : %s" % C.dire_les_designations(auj))
    controle_vrai("S63, R115 éteinte : A7 désigné au pas 1, A3 plus tard qu'avec R115 (calculé : pas %s ; à la main : vers le pas 10)"
                  % relais, auj["designations"][0][1] == 7 and relais is not None and relais > 2)
    noter("S63, R115 éteinte : au pas 40 : %s" % C.dire_la_fin(auj, auj["porteur"]))

    print("   Variante « arret » (B9 figé en (50 ; 0)) :")
    ar = jouer_r115(POSTES_S63, porteur_s63_arret, 40)
    noter("S63 arret (R115) : %s" % dire(ar))
    controle_vrai("S63 arret, test de sens 17 : A7 est désigné à chaque désignation, jamais A3",
                  all(e[1] == 7 for e in ar["toutes"]))
    noter("S63 arret (R115) : au pas 40 : %s" % C.dire_la_fin(ar, ar["porteur"]))
    auj_ar = C.jouer_compensation(POSTES_S63, porteur_s63_arret, 40)
    noter("S63 arret, R115 éteinte : %s (à la main : A3 vers le pas 18, par le cas (e) de R106)" % C.dire_les_designations(auj_ar))
    a_lire("S63 arret : avec R115, le milieu derrière le porteur reste désigné parce qu'il arrive le premier au point côté "
           "but (en passant au travers du porteur : le moteur n'a pas de collision) ; c'est le point 106 à valider.")


# ---------------------------------------------------------------------------------------- S57, S62 relues

def partie_s57_s62():
    print()
    print("2. S57 et S62 relues avec R115")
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
    print("3. Photos seules (tests de sens 18 à 21)")
    rayon = D.rayon_de_sortie(3)
    p = D.jr(50.0, 0.0)
    # 20 : borne du rayon. Joueur côté but, sur l'axe : la course jusqu'à K vaut u_K − u_J.
    _k, _m, d = mesure(D.jr(40.0, 0.0), p, (0.0, 0.0))
    controle_vrai("test 20 : course de 8,00 m (joueur en (40 ; 0)) : rang 1, borne comprise", d <= rayon + 1e-9)
    _k, _m, d = mesure(D.jr(39.99, 0.0), p, (0.0, 0.0))
    controle_vrai("test 20 : course de 8,01 m (joueur en (39,99 ; 0)) : pas de rang 1", d > rayon + 1e-9)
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
    controle_vrai("test 18 : A5 en (44 ; 3) et A2 en (44 ; −3) : même t (%s pas) et même course" % ka, ka == kb and abs(da - db) < 1e-9)
    controle("test 18 : t (pas ; 1,581 s pour 5 m)", ka, 16, 0)
    controle("test 18 : course (m)", da, 5.0, 0.005, 2)
    a_lire("test 18 : sans désigné en place, A2 (plus petit numéro) ; avec A5 désigné en place, A5 garde.")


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
    print()
    print("VALEURS À REPORTER dans specs/moteur-de-match/01-etapes-1-2.md (ligne S63, R115) :" if course.ECARTS == 0 else
          "VALEURS CALCULÉES (ne rien reporter avant d'avoir rendu les lignes ÉCART à design-tactique) :")
    for ligne in D.A_REPORTER:
        print("  - " + ligne)
    print()
    print("RÉSULTAT : aucun écart." if course.ECARTS == 0 else
          "RÉSULTAT : %d ÉCART(S). Le programme fait foi, sauf erreur de programme : rendre les lignes ÉCART." % course.ECARTS)
    return 0 if course.ECARTS == 0 else 1


def a_lire(texte):
    print("   À LIRE : " + texte)


if __name__ == "__main__":
    sys.exit(main())
