#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Compenser un partenaire dépassé, jeu de tête, tir de loin (R106 à R113) : calcul pas par pas (0,1 s) des valeurs
attendues de specs/moteur-de-match/01-etapes-1-2.md pour les situations S57, S58, S35 relue et S59.

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/compensation_tete_tir.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise defense.py (R75, R76, R83, R85, R32 à R47), course.py
(R8), passeur_ligne.py (durée de course, ligne lue au temps), ballon.py (fourchettes) et proteger_axe.py (R97, R101).

D'où viennent les valeurs : jeu/donnees/reglages/agents.json. Les deux valeurs nouvelles (compensation.marge,
duel_aerien.distance_degagement) et les valeurs axe.* n'y sont pas encore : le programme prend celles du fichier si
elles y sont, sinon les valeurs de départ du tableau des valeurs (1 m ; 15 m ; axe.* : celles de proteger_axe.py).

ÉTAT AU 2026-12-13, À LIRE : écrit par design-technique, qui n'a aucun outil pour exécuter un programme.
La première version a été lancée par le CEO (compensation_tete_tir-sortie.txt, 6 écarts, rendus à design-tactique).
CETTE VERSION, MISE À JOUR APRÈS LE TOUR 5 DE design-tactique, N'A JAMAIS ÉTÉ LANCÉE. Une erreur de programme est
possible : si le programme s'arrête sur une erreur Python, rendre le message à design-technique. En cas d'ÉCART, le
programme fait foi, sauf erreur de programme.

Ce qu'on doit voir : en dernière ligne « RÉSULTAT : aucun écart », ou le nombre de lignes ÉCART, à rendre à
design-tactique. Trois sortes de lignes :
- CONFORME / ÉCART : un nombre ou un constat écrit dans la spécification (lignes S35, S57, S58, S59 du tableau des
  situations ; textes de R106 à R113), comparé à ce que le programme calcule ;
- À REPORTER : ce que personne ne pouvait calculer à la main (courses, pas de pose, suite des désignations) ;
- À LIRE : une lecture de la règle que le programme a dû choisir, ou un écart attendu, expliqué.

CE QUI A CHANGÉ APRÈS LE TOUR 5 (les six écarts de la première sortie sont tranchés dans la spécification) :
1. S58 : plus de branche « lecture stricte ». Le joueur envoyé est choisi par R108 récrite : celui qui a le premier
   point de tête (A4), à défaut celui de R57 (point de chute). La variante « sans-regle » envoie A5 (R57 seule).
2. S57 : à une désignation de période, le couvreur du défenseur désigné en place est écarté du choix (R106, tour 5) :
   attendu A4 aux pas 1, 11, 21 et 31, jamais A6. Les pas de pose sont redonnés (lignes À REPORTER).
3. S57, variante « ligne » : A4 part de (42 ; 5) ; on compare le pas où il repasse à hauteur du ballon (u ≤ 30),
   avec et sans R107, et non plus le pas où il se pose.
4. S35 : attendus récrits (B4 vainqueur dégage vers (71,57 ; −10,61) ; 30 m : tête sans duel de A10 au pas 17 en
   (65,28 ; 0) ; gardien : duel en (99,67 ; 0)). Les temps d'accès de B4 affichés à 30 m étaient pris APRÈS le vol,
   quand B4 avait rejoint le point de chute (70 ; 0) : erreur d'affichage seule, le calcul du point de tête partait
   bien de (70,5 ; 0). Ils sont maintenant pris avant le vol, et le départ de B4 est affiché.
5. R111 : le dégagement part de la hauteur du contact ; sommet attendu 5,71 m dans S58.
6. R112 : la couverture ne commence qu'au pas 2 du vol (la Décision lit l'état un pas plus tard). La place de A5 à la
   tête, écrite (6,00 ; 2,95) d'après la première sortie (couverture dès le pas 1), peut donc bouger de quelques
   centimètres : c'est le seul ÉCART que j'attends, et il ne serait pas un défaut de la règle.

AJOUT DU 2026-12-15 (design-tactique, R106 et R107 récrites avant le code ; JAMAIS LANCÉ, à lancer par le CEO) :
- cas (e) de R106 selon la lecture B (relais dès qu'un joueur non dépassé a le porteur à portée, sans mémoire) ;
  les lectures A (texte du 13) et C (période seule) restent jouables pour comparaison (paramètre « lecture ») ;
- S62 « compensation-en-course » (partie 1 bis) : porteur déplacé par la situation, trois lectures comparées ;
- S57, variante « ligne » : A4 posté en (41 ; 5) au lieu de (42 ; 5) (course de 14 m, loin de la borne des 15 m).
  Écarts attendus à la première sortie : aucun sur S57 ; les pas de la variante « ligne » sont à reporter.

Les lectures que ce programme suppose (écrites dans la spécification le 2026-12-13, précisions de design-technique) :
- R106 : « dépassé » se lit sur les positions réelles, borne exclue (u = uP + marge : pas dépassé) ; la désignation
  se fait au pas 1, puis tous les defense.periode pas, et au cas (e) (lecture B depuis le 2026-12-15) ; le temps
  d'accès est celui de R57 ;
- R106, tour 5 : « son couvreur » est le joueur qui portait le motif « couverture » au pas d'avant ; le désigné en
  place « peut encore l'être » s'il n'est pas dépassé et a le porteur dans son rayon de sortie (ici personne n'est
  éliminé ni envoyé au ballon) ; le couvreur n'est écarté qu'à une désignation de période, pas au cas (e) ;
- R108, tour 5 : le choix du joueur envoyé se fait une fois, au pas où le ballon devient disputé (ici le pas de la
  frappe), parmi les joueurs de champ de l'équipe : le point de tête le plus tôt, puis le plus petit temps d'accès à
  ce point, puis le plus petit numéro ; le ballon reste « disputé » jusqu'au premier contact, sans que le test soit
  refait à chaque pas (LECTURE À CONFIRMER par design-tactique : voir le rapport du tour 3 de design-technique) ;
- R79 dans S57 : la position visée de chacun est son poste ; le couvreur fait la part defense.part_couverture du
  chemin vers le poste du défenseur désigné ; son allure est celle de R28 ;
- R108 : le ballon est « disputé » dès que R57 a choisi un joueur de chaque équipe, que leur réaction soit écoulée
  ou non ; chacun prend son point de tête une fois, au pas de la frappe, depuis sa position de ce pas, avec la
  réaction qui lui reste (0 pour le partenaire visé, tâche 2.2h) ;
- le ballon frappé au pas 1 est au point Q_k à la fin du pas k (comme vol_lobe dans defense.py) ; un joueur dont la
  réaction compte N pas court à partir du pas N + 1 ; le partenaire visé, à partir du pas 2 ;
- la course vers le point de tête se fait avec le freinage de R8 (« attendre ») : le choix « attendre ou attaquer »
  de la variante 2.1d n'est pas rejoué ;
- R109 : à chaque point de la descente à hauteur de tête, d'abord R85 (un joueur de champ de chaque équipe dans le
  rayon : duel), sinon la tête sans duel si un joueur envoyé est dans le rayon ;
- R111 : le dégagement est calculé sans erreur (z = 0). Il part de la hauteur du contact (texte récrit au tour 5) ;
  le départ au sol de l'ancien texte est encore affiché, pour mémoire, sans contrôle ;
- R112 : la couverture est jouée à partir du pas 2 du vol (la Décision lit dans l'état, un pas plus tard, les
  joueurs que la Physique y a écrits au pas où le ballon est devenu disputé) ;
- R113 : notes sans bruit ; pas de filtre du nombre d'options vues (un seul partenaire dans S59).

Limites, dites telles quelles : porteurs figés dans S57 ; R80 (tacle) n'est pas rejouée, le programme dit seulement
à quels pas le défenseur désigné est à portée ; aucun tirage n'est fait ; après une tête, la suite n'est pas rejouée.
Attributs à 50 et curseurs au cran 3, sauf écart écrit. Repère du journal pour les calculs (x = u − 52,5 ; y = −v) ;
les positions sont affichées dans le repère de A.
"""

import math
import os
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, ICI)
import course  # noqa: E402
import ballon  # noqa: E402
import passeur_ligne  # noqa: E402
import defense as D  # noqa: E402  (lit agents.json à l'import ; son main() n'est pas lancé)
import proteger_axe as AXE  # noqa: E402  (R97, R101 ; porte les valeurs de départ axe.* ; son main() n'est pas lancé)

R = D.R
DT = course.DT
fr = course.fr
borner = course.borner
controle = course.controle
controle_vrai = course.controle_vrai
noter = D.noter

MARGE_DEPASSE = R.get("compensation.marge", 1.0)
DISTANCE_DEGAGEMENT = R.get("duel_aerien.distance_degagement", 15.0)
G = R["ballon.gravite"]
PIED, TETE = R["ballon.hauteur_pied"], R["ballon.hauteur_tete"]
RAYON = R["controle.rayon"]
DEMI_BUT = 3.66
ACCELERATION_50 = R["deplacement.acceleration_plancher"] + 0.5 * R["deplacement.acceleration_etendue"]
VITESSE_50 = R["deplacement.vitesse_plancher"] + 0.5 * R["deplacement.vitesse_etendue"]
TOLERANCE = 0.006        # les positions de la spécification sont écrites au centimètre


# ---------------------------------------------------------------------------------------- outils

def u_de(equipe, p):
    """Le u d'un point dans le repère de l'équipe « equipe » (son propre but en u = 0). A a le sens +1."""
    return p[0] + 52.5 if equipe == "A" else 52.5 - p[0]


def duree(metres):
    return passeur_ligne.duree_de_course(metres, ACCELERATION_50, VITESSE_50)


def acces(position, point, reaction):
    """Temps d'accès de R57 : réaction, puis course sur la distance moins controle.rayon."""
    return reaction + duree(max(0.0, D.dist(position, point) - RAYON))


def allure_r28(distance):
    """R28, équipe sans ballon, rigueur_replacement au cran 3."""
    if distance > R["placement.distance_sprint"]:
        return 1.0
    return borner(R["placement.allure_base"] + D.s(3) * R["placement.part_replacement"], R["placement.allure_min"], 1.0)


def a_lire(texte):
    print("   À LIRE : " + texte)


def controle_point(nom, obtenu, attendu_uv, tolerance=TOLERANCE):
    """« obtenu » : un point du repère du journal ; « attendu_uv » : (u ; v) écrit dans la spécification."""
    u, v = D.uv(obtenu)
    controle(nom + ", u", u, attendu_uv[0], tolerance, 2)
    controle(nom + ", v", v, attendu_uv[1], tolerance, 2)


def dans_le_terrain(p):
    return abs(p[0]) <= 52.5 and abs(p[1]) <= 34.0


# ---------------------------------------------------------------------------------------- R106, R107 : S57

def depasse(equipe, position, p_por):
    """R106 : u réel au-dessus de uP + compensation.marge, borne exclue."""
    return u_de(equipe, position) > u_de(equipe, p_por) + MARGE_DEPASSE


def jouer_compensation(postes, p_por, duree_en_pas, avec_r106=True, cran_effort=3, lecture="B"):
    """
    Deux défenseurs de A ou plus, un porteur B figé (p_por : un point) ou déplacé par la situation (p_por : une fonction
    qui rend sa position dans l'état du pas k). À chaque pas : désignation (R75, avec le rang et le cas (e) de R106 si
    « avec_r106 ») ; option du défenseur désigné (R76) à chaque désignation ; couverture (R79) ; course (R8).
    « lecture » (2026-12-15, design-tactique) : le cas (e) de R106 selon l'une des trois lectures comparées dans S62 :
    - « B » (la règle depuis le 2026-12-15) : à tout pas où le désigné est dépassé et où un autre joueur, non dépassé,
      a le porteur dans son rayon de sortie ; aucune mémoire ;
    - « A » (texte du 2026-12-13) : au premier pas où le désigné est dépassé, s'il ne l'était pas à sa désignation ;
    - « C » : jamais ; le rang de R106 ne joue qu'aux désignations ordinaires.
    « postes » : {numéro: (u, v)}. Rend un dictionnaire : designations [(pas, numéro ou None, option, cause, dépassé)],
    trames, poses {numéro: pas}, cibles, portee [(pas, numéro, distance, chance estimée, a)], porteur (position finale).
    """
    position_du_porteur = p_por if callable(p_por) else (lambda _k: p_por)
    joueurs = {numero: D.joueur("A", numero, uv[0], uv[1], effort_pressing=cran_effort) for numero, uv in postes.items()}
    rayon = D.rayon_de_sortie(cran_effort)
    periode = int(R["defense.periode"])
    reaction = D.reaction_en_secondes(50)
    part = R["defense.part_couverture"]
    designe, derniere, option, depasse_a_la_designation = None, None, None, False
    couvreur = None          # le joueur qui portait le motif « couverture » au pas d'avant (R106, tour 5)
    r = {"designations": [], "toutes": [], "ecartes": [], "trames": [], "poses": {}, "cibles": {}, "portee": [], "notes": {}}
    for k in range(1, duree_en_pas + 1):
        p_por = position_du_porteur(k)
        r["porteur"] = p_por
        reel = {numero: D.ou(j) for numero, j in joueurs.items()}
        refaire, cause = derniere is None or k - derniere >= periode, "période"
        if derniere is None:
            cause = "premier pas"
        if not refaire and avec_r106 and designe is not None and depasse("A", reel[designe], p_por):
            if lecture == "B":
                relais = [numero for numero in reel if numero != designe and D.dist(reel[numero], p_por) <= rayon
                          and not depasse("A", reel[numero], p_por)]
                if relais:
                    refaire, cause = True, "cas (e)"
            elif lecture == "A" and not depasse_a_la_designation:
                refaire, cause = True, "cas (e)"
        if refaire:
            derniere = k
            candidats = [numero for numero in sorted(reel) if D.dist(reel[numero], p_por) <= rayon]
            # R106, tour 5 : à une désignation de période, si le désigné en place peut encore l'être (à portée, pas
            # dépassé), son couvreur est écarté du choix. Pas au premier pas ni au cas (e) : le choix y reste entier.
            if (avec_r106 and cause == "période" and designe is not None and couvreur is not None
                    and designe in candidats and not depasse("A", reel[designe], p_por) and couvreur in candidats):
                candidats = [numero for numero in candidats if numero != couvreur]
                r["ecartes"].append((k, couvreur))
            if avec_r106:
                cote_but = [numero for numero in candidats if not depasse("A", reel[numero], p_por)]
                if cote_but:
                    candidats = cote_but
            nouveau = min(candidats, key=lambda numero: (acces(reel[numero], p_por, reaction), numero)) if candidats else None
            if nouveau is not None:
                option, notes, _x = D.notes_du_defenseur(joueurs[nouveau], p_por, "B", ())
                depasse_a_la_designation = depasse("A", reel[nouveau], p_por)
                r["notes"][k] = (nouveau, notes)
            else:
                option, depasse_a_la_designation = None, False
            if nouveau != designe or not r["designations"]:
                r["designations"].append((k, nouveau, option, cause, depasse_a_la_designation))
            r["toutes"].append((k, nouveau, cause))
            designe = nouveau
        cibles = {numero: (j.poste, "placement") for numero, j in joueurs.items()}
        couvreur = None
        if designe is not None:
            cibles[designe] = (D.cible_du_defenseur(joueurs[designe], option, p_por, None), option)
            autres = [numero for numero in sorted(joueurs) if numero != designe]
            if autres:
                t0 = joueurs[designe].poste
                partenaire = min(autres, key=lambda numero: (D.dist(joueurs[numero].poste, t0), numero))
                t = joueurs[partenaire].poste
                cibles[partenaire] = ((t[0] + part * (t0[0] - t[0]), t[1] + part * (t0[1] - t[1])), "couverture")
                couvreur = partenaire
            ecart = D.dist(reel[designe], p_por)
            if ecart <= R["tacle.distance"]:
                j = joueurs[designe]
                pdef, a, _e = D.chance_du_defenseur(reel[designe], (j.vx, j.vy), j.tacle, p_por, (0.0, 0.0), 50, "B")
                r["portee"].append((k, designe, ecart, pdef, a))
        trame = {}
        for numero, j in joueurs.items():
            cible, motif = cibles[numero]
            allure = 1.0 if numero == designe else allure_r28(D.dist(reel[numero], cible))
            course.pas_nouveau(j, cible, allure, 105.0, 68.0)
            trame[numero] = (D.ou(j), motif)
            if D.meme_point(D.ou(j), cible):
                r["poses"].setdefault(numero, k)
            else:
                r["poses"].pop(numero, None)
        r["trames"].append(trame)
        r["cibles"] = cibles
    return r


def dire_les_designations(r):
    return " ; ".join("pas %d : %s%s (%s)" % (k, "personne" if numero is None else "A%d, %s" % (numero, option),
                                               ", dépassé" if dep else "", cause)
                      for k, numero, option, cause, dep in r["designations"])


def dire_la_fin(r, p_por):
    fin = r["trames"][-1]
    morceaux = []
    for numero in sorted(fin):
        position, motif = fin[numero]
        pose = r["poses"].get(numero)
        morceaux.append("A%d en %s, motif %s, %s, à %s m du porteur"
                        % (numero, D.ecrire(position), motif,
                           "posé depuis le pas %d" % pose if pose is not None else "pas posé sur sa cible %s" % D.ecrire(r["cibles"][numero][0]),
                           fr(D.dist(position, p_por), 2)))
    return " ; ".join(morceaux)


def partie_s57():
    print()
    print("1. S57 « compensation-depasse » (R106) : B9 figé en (40 ; 0) ; A6 posté en (43 ; 1) ; A4 posté en (34 ; 2). Durée 40.")
    print("   Valeur nouvelle : compensation.marge %s m%s"
          % (fr(MARGE_DEPASSE, 1), "" if "compensation.marge" in R else " (valeur de départ : pas encore dans agents.json)"))
    p_por = D.jr(40.0, 0.0)
    postes = {4: (34.0, 2.0), 6: (43.0, 1.0)}
    a4, a6 = D.jr(34.0, 2.0), D.jr(43.0, 1.0)
    reaction = D.reaction_en_secondes(50)
    controle("S57 : distance de A6 au porteur (m)", D.dist(a6, p_por), 3.16, 0.005, 2)
    controle("S57 : distance de A4 au porteur (m)", D.dist(a4, p_por), 6.32, 0.005, 2)
    controle_vrai("S57 : A6 est dépassé (u 43 > 40 + marge), A4 ne l'est pas", depasse("A", a6, p_por) and not depasse("A", a4, p_por))
    controle_vrai("S57 : les deux ont le porteur dans leur rayon de sortie (%s m)" % fr(D.rayon_de_sortie(3), 1),
                  D.dist(a6, p_por) <= D.rayon_de_sortie(3) and D.dist(a4, p_por) <= D.rayon_de_sortie(3))
    controle_vrai("S57 : sans R106, A6 aurait le plus petit temps d'accès (%s s contre %s s)"
                  % (fr(acces(a6, p_por, reaction)), fr(acces(a4, p_por, reaction))),
                  acces(a6, p_por, reaction) < acces(a4, p_por, reaction))
    print("   Bornes de R106 (lecture du texte) :")
    controle_vrai("un joueur en (41 ; 3), à uP + marge juste : pas dépassé (borne exclue)", not depasse("A", D.jr(41.0, 3.0), p_por))
    controle_vrai("un joueur en (41,01 ; 3) : dépassé", depasse("A", D.jr(41.01, 3.0), p_por))

    r = jouer_compensation(postes, p_por, 40)
    premiere = r["designations"][0]
    controle_vrai("S57 : A4 est désigné au pas 1", premiere[0] == 1 and premiere[1] == 4)
    if 1 in r["notes"]:
        notes = r["notes"][1][1]
        print("   notes du désigné au pas 1 : cadrer %s, presser %s" % (fr(notes.get("cadrage", 0.0), 4), fr(notes.get("pressing", 0.0), 4)))
        controle_vrai("S57 : il cadre", premiere[2] == "cadrage")
        controle("S57 : note « presser » de A4 (0,30 − 0,02 × 6,32)", notes.get("pressing"), 0.174, 0.0006)
    premieres_cibles = {4: D.cible_du_defenseur(D.joueur("A", 4, 34.0, 2.0), "cadrage", p_por, None)}
    controle_point("S57 : point de cadrage de A4", premieres_cibles[4], (38.0, 0.0))
    controle("S57 : longueur de la course de A4 vers ce point (m)", D.dist(a4, premieres_cibles[4]), 4.47, 0.005, 2)
    part = R["defense.part_couverture"]
    couverture = (a6[0] + part * (a4[0] - a6[0]), a6[1] + part * (a4[1] - a6[1]))
    controle_point("S57 : cible de couverture de A6 (R79)", couverture, (38.5, 1.5))
    controle_vrai("S57 : au pas 1, A6 porte le motif « couverture »", r["trames"][0][6][1] == "couverture")
    controle("S57 : allure de A6 vers sa couverture (R28 : il n'est pas membre de la ligne)",
             allure_r28(D.dist(a6, couverture)), 0.7, 1e-9, 1)
    # Le plus près que la droite poste de A6 → couverture passe du porteur.
    _q, au_plus_pres = D.proche_sur_segment(p_por, a6, couverture)
    controle("S57 : en allant de (43 ; 1) à (38,5 ; 1,5), A6 passe au plus près du porteur à (m)", au_plus_pres, 1.33, 0.005, 2)
    etat_11 = r["trames"][9][6][0]                                    # l'état du pas 11 : les positions à la fin du pas 10
    controle_vrai("S57 : dans l'état du pas 11, A6 n'est plus dépassé (u %s) et il est plus près du porteur que A4 (%s m contre %s m)"
                  % (fr(u_de("A", etat_11), 2), fr(D.dist(etat_11, p_por), 2), fr(D.dist(r["trames"][9][4][0], p_por), 2)),
                  not depasse("A", etat_11, p_por) and D.dist(etat_11, p_por) < D.dist(r["trames"][9][4][0], p_por))
    controle_vrai("S57, R106 tour 5 : désignations aux pas 1, 6, 11, … 36, une tous les 5 pas (calculé : %s)"
                  % ", ".join(str(k) for k, _n, _c in r["toutes"]), [k for k, _n, _c in r["toutes"]] == [1, 6, 11, 16, 21, 26, 31, 36])
    controle_vrai("S57, test de sens 7 : A4 est désigné à chacune, jamais A6 (suite : %s)" % dire_les_designations(r),
                  len(r["designations"]) == 1 and premiere[1] == 4 and all(numero == 4 for _k, numero, _c in r["toutes"]))
    controle_vrai("S57 : le couvreur A6 est écarté du choix aux désignations de période (calculé : %s)"
                  % (", ".join("pas %d : A%d" % (k, numero) for k, numero in r["ecartes"]) or "jamais"),
                  r["ecartes"] == [(k, 6) for k in (6, 11, 16, 21, 26, 31, 36)])
    if len(r["designations"]) > 1:
        a_lire("malgré le couvreur écarté, la désignation change de joueur : à rendre à design-tactique, avec la suite ci-dessus.")
    fin = r["trames"][-1]
    controle_vrai("S57 : au pas 40, A4 est posé en (38 ; 0), motif « cadrage »",
                  4 in r["poses"] and D.dist(fin[4][0], D.jr(38.0, 0.0)) <= TOLERANCE and fin[4][1] == "cadrage")
    controle_vrai("S57 : au pas 40, A6 est posé en (38,5 ; 1,5), motif « couverture »",
                  6 in r["poses"] and D.dist(fin[6][0], D.jr(38.5, 1.5)) <= TOLERANCE and fin[6][1] == "couverture")
    noter("S57 : suite des désignations : %s" % dire_les_designations(r))
    noter("S57 : au pas 40 : %s" % dire_la_fin(r, p_por))
    if r["portee"]:
        k, numero, ecart, pdef, a = r["portee"][0]
        noter("S57 : le défenseur désigné est à portée de tacle à %d pas ; le premier : pas %d, A%d à %s m, %s, chance estimée %s "
              "(seuil %s ; R80 et R102 non rejouées)"
              % (len(r["portee"]), k, numero, fr(ecart), {1: "de face", 0: "de côté", -1: "de dos"}[a], fr(pdef),
                 fr(D.seuil_de_tacle(D.agressivite(3, 3)), 2)))
    else:
        noter("S57 : le défenseur désigné n'est jamais à portée de tacle (%s m) pendant les 40 pas" % fr(R["tacle.distance"], 1))

    print("   Variante « sans-compensation » (R106 éteinte) :")
    sans = jouer_compensation(postes, p_por, 40, avec_r106=False)
    controle_vrai("variante sans-compensation : A6, le plus proche, est désigné au pas 1",
                  sans["designations"][0][0] == 1 and sans["designations"][0][1] == 6)
    couverture_a4 = (a4[0] + part * (a6[0] - a4[0]), a4[1] + part * (a6[1] - a4[1]))
    controle_point("variante sans-compensation : cible de couverture de A4 (R79)", couverture_a4, (38.5, 1.5))
    _q, a_travers = D.proche_sur_segment(p_por, a6, D.jr(38.0, 0.0))
    noter("S57, variante sans-compensation : la droite de A6 vers son point de cadrage (38 ; 0) passe à %s m du porteur "
          "(« il doit contourner » : le moteur n'a pas de collision, il passe au travers)" % fr(a_travers, 2))
    noter("S57, variante sans-compensation : suite des désignations : %s" % dire_les_designations(sans))
    noter("S57, variante sans-compensation : au pas 40 : %s" % dire_la_fin(sans, p_por))

    print("   Faute de mieux : A6 seul (pas de A4) :")
    seul = jouer_compensation({6: (43.0, 1.0)}, p_por, 40)
    controle_vrai("A6 seul, dépassé : il est désigné quand même au pas 1 (%s)" % dire_les_designations(seul),
                  seul["designations"][0][1] == 6 and seul["designations"][0][4])

    # ------------------------------------------------------------------ variante « ligne » (R107)
    print("   Variante « ligne » (R107, mise en place du 2026-12-15) : B9 figé en (30 ; 0) ; A3, meneur, posté en (27 ; −10) ;")
    print("   A4, membre de la ligne, posté en (41 ; 5), 11 m plus haut que le ballon (il était en (42 ; 5), course pile sur la")
    print("   borne des 15 m de placement.distance_sprint : point (b) du tour 3 de design-technique, tranché)")
    p_por = D.jr(30.0, 0.0)
    depart, cible = D.jr(41.0, 5.0), D.jr(27.0, 5.0)
    controle("variante ligne : rayon de sortie au cran 1 (m)", D.rayon_de_sortie(1), 4.0, 1e-9, 1)
    controle_vrai("variante ligne : personne n'a le porteur dans son rayon (A4 à %s m, A3 à %s m)"
                  % (fr(D.dist(depart, p_por), 2), fr(D.dist(D.jr(27.0, -10.0), p_por), 2)),
                  D.dist(depart, p_por) > D.rayon_de_sortie(1) and D.dist(D.jr(27.0, -10.0), p_por) > D.rayon_de_sortie(1))
    controle("variante ligne : longueur de la course de A4 vers (27 ; 5) (R77 : le u du meneur) (m)", D.dist(depart, cible), 14.0, 1e-9, 1)
    controle_vrai("variante ligne : la course est franchement sous placement.distance_sprint (%s m), loin de la borne"
                  % fr(R["placement.distance_sprint"], 0), D.dist(depart, cible) <= R["placement.distance_sprint"] - 0.5)
    controle("variante ligne : allure de R28 sur cette course (écrit : « sans R107 il trottine tout du long »)",
             allure_r28(D.dist(depart, cible)), 0.7, 1e-9, 1)
    u_ballon = u_de("A", p_por)

    def retour_de_la_ligne(avec_r107):
        """
        Rend (motifs, premier pas dont l'état a A4 à hauteur du ballon, sa vitesse à ce pas, premier pas à la FIN
        duquel il est à hauteur du ballon, pas de pose). L'allure de R28 est relue à chaque pas sur la distance restante.
        """
        a4 = D.joueur("A", 4, 41.0, 5.0)
        motifs, courses, pose, etat_a_hauteur, vitesse, fin_a_hauteur = [], [], None, None, None, None
        for k in range(1, 121):
            plus_haut = u_de("A", D.ou(a4)) > u_ballon                                  # sur l'état du pas
            court = avec_r107 and plus_haut and u_de("A", cible) <= u_ballon            # R107
            motifs.append("alignement")   # R107 ne change que l'allure : le motif reste celui de la cible
            courses.append(court)
            if not plus_haut and etat_a_hauteur is None:
                etat_a_hauteur, vitesse = k, D.rapidite(a4)
            course.pas_nouveau(a4, cible, 1.0 if court else allure_r28(D.dist(D.ou(a4), cible)), 105.0, 68.0)
            if fin_a_hauteur is None and u_de("A", D.ou(a4)) <= u_ballon:
                fin_a_hauteur = k
            if pose is None and D.meme_point(D.ou(a4), cible):
                pose = k
        return courses, etat_a_hauteur, vitesse, fin_a_hauteur, pose

    motifs, etat_avec, vitesse_avec, fin_avec, pose_avec = retour_de_la_ligne(True)
    motifs_sans, etat_sans, vitesse_sans, fin_sans, pose_sans = retour_de_la_ligne(False)
    controle_vrai("variante ligne : R107 joue (allure 1) au pas 1, puis plus (le motif reste « alignement » tout du long)",
                  motifs[0] is True and etat_avec is not None and not any(motifs[etat_avec - 1:])
                  and all(m is True for m in motifs[:etat_avec - 1]))
    controle_vrai("variante ligne, sans R107 : l'allure 1 de R107 n'est jamais utilisée", not any(motifs_sans))
    controle_vrai("variante ligne, test de sens 9 : A4 repasse à hauteur du ballon (u ≤ 30) plus tôt avec R107 que sans "
                  "(à la fin du pas %s contre %s)" % (fin_avec, fin_sans),
                  fin_avec is not None and fin_sans is not None and fin_avec < fin_sans)
    if fin_avec is not None and fin_sans is not None:
        controle("variante ligne : nombre de pas gagnés (écrit : « environ 5 pas plus tôt », à la main ; tolérance 2)",
                 fin_sans - fin_avec, 5, 2)
    noter("S57, variante ligne, avec R107 : A4 court à l'allure 1 (R107 ; motif « alignement » tout du long) des pas 1 à %s ; il est à hauteur du ballon à la fin du pas %s "
          "(écrit à la main : vers le pas 24), lancé à %s m/s, puis finit à l'allure 0,7 (motif « alignement ») ; posé en (27 ; 5) au pas %s"
          % ("?" if etat_avec is None else etat_avec - 1, fin_avec, "?" if vitesse_avec is None else fr(vitesse_avec, 2), pose_avec))
    noter("S57, variante ligne, sans R107 : A4 est à hauteur du ballon à la fin du pas %s (écrit à la main : vers le pas 28), "
          "lancé à %s m/s ; posé en (27 ; 5) au pas %s"
          % (fin_sans, "?" if vitesse_sans is None else fr(vitesse_sans, 2), pose_sans))


# ---------------------------------------------------------------------------------------- R106 : S62 (2026-12-15)

def porteur_de_s62(k):
    """B9 déplacé par la situation : de (50 ; 0) vers le but de A, 0,7 m par pas pendant les pas 1 à 5, puis immobile en
    (46,5 ; 0). Rend sa position dans l'état du pas k (la fin du pas k − 1)."""
    return D.jr(50.0 - 0.7 * min(k - 1, 5), 0.0)


def partie_s62():
    print()
    print("1 bis. S62 « compensation-en-course » (R106, cas (e), 2026-12-15) : B9 déplacé de (50 ; 0) vers le but, 0,7 m par pas")
    print("   pendant 5 pas, puis immobile en (46,5 ; 0) ; A6 posté en (50,5 ; 3) ; A4 posté en (40 ; 0). Durée 40.")
    print("   Programme écrit par design-tactique le 2026-12-15, JAMAIS LANCÉ : à lancer par le CEO.")
    postes = {4: (40.0, 0.0), 6: (50.5, 3.0)}
    depart = porteur_de_s62(1)
    a4, a6 = D.jr(40.0, 0.0), D.jr(50.5, 3.0)
    rayon = D.rayon_de_sortie(3)
    controle("S62 : distance de A6 au porteur au pas 1 (m)", D.dist(a6, depart), 3.04, 0.005, 2)
    controle("S62 : distance de A4 au porteur au pas 1 (m)", D.dist(a4, depart), 10.0, 0.005, 2)
    controle_vrai("S62 : au pas 1, A6 n'est pas dépassé (u 50,5 ≤ 50 + marge) et seul A6 a le porteur dans son rayon (%s m)" % fr(rayon, 1),
                  not depasse("A", a6, depart) and D.dist(a6, depart) <= rayon and D.dist(a4, depart) > rayon)

    r = jouer_compensation(postes, porteur_de_s62, 40, lecture="B")
    suite = [(k, numero) for k, numero, _c in r["toutes"]]
    noter("S62 (lecture B) : toutes les désignations : %s" % ", ".join("pas %d : A%s" % (k, n) for k, n in suite))
    controle_vrai("S62 : A6 est désigné au pas 1 et cadre", r["designations"][0][:3] == (1, 6, "cadrage"))
    etats = r["trames"]
    # etats[i] : positions à la fin du pas i + 1, donc l'état du pas i + 2 (l'état du pas 1 est la mise en place).
    premier_depasse = next((i + 2 for i in range(len(etats)) if depasse("A", etats[i][6][0], porteur_de_s62(i + 2))), None)
    controle_vrai("S62 : A6 est dépassé dans l'état du pas 2 (calculé : premier pas où il l'est : %s)" % premier_depasse,
                  premier_depasse == 2)
    entree = next((i + 2 for i in range(len(etats)) if D.dist(etats[i][4][0], porteur_de_s62(i + 2)) <= rayon), None)
    controle_vrai("S62 : A4 entre dans le rayon de sortie dans l'état du pas 4 (à la main ; calculé : pas %s)" % entree, entree == 4)
    controle_vrai("S62, lecture B (la règle) : A4 est désigné au pas 4, cas (e), et le reste jusqu'au pas 40 (suite : %s)"
                  % dire_les_designations(r),
                  [(k, n, c) for k, n, _o, c, _d in r["designations"]] == [(1, 6, "premier pas"), (4, 4, "cas (e)")]
                  and all(n == 4 for k, n in suite if k >= 4))
    controle_vrai("S62 : aux pas 2 et 3, aucune désignation n'est refaite (A6 dépassé, personne d'autre à portée)",
                  not any(k in (2, 3) for k, _n in suite))
    fin = r["trames"][-1]
    controle_vrai("S62 : au pas 40, A4 est posé en (44,5 ; 0), motif « cadrage »",
                  4 in r["poses"] and D.dist(fin[4][0], D.jr(44.5, 0.0)) <= TOLERANCE and fin[4][1] == "cadrage")
    controle_vrai("S62 : au pas 40, A6 est posé en (45,25 ; 1,5), motif « couverture »",
                  6 in r["poses"] and D.dist(fin[6][0], D.jr(45.25, 1.5)) <= TOLERANCE and fin[6][1] == "couverture")
    noter("S62 (lecture B) : au pas 40 : %s" % dire_la_fin(r, r["porteur"]))
    if r["portee"]:
        noter("S62 : le défenseur désigné est à portée de tacle à %d pas (premier : pas %d, A%d) ; R80 et R102 non rejouées"
              % (len(r["portee"]), r["portee"][0][0], r["portee"][0][1]))
    else:
        noter("S62 : le défenseur désigné n'est jamais à portée de tacle pendant les 40 pas")

    print("   Les deux autres lectures du cas (e), pour comparaison (aucune n'est la règle) :")
    a = jouer_compensation(postes, porteur_de_s62, 40, lecture="A")
    c = jouer_compensation(postes, porteur_de_s62, 40, lecture="C")
    premier_a4 = lambda res: next((k for k, n, _c in res["toutes"] if n == 4), None)
    controle_vrai("lecture A (texte du 13 : relais au seul pas du dépassement) : A6 repris au pas 2, A4 désigné au pas 7 (calculé : %s)"
                  % premier_a4(a), premier_a4(a) == 7)
    controle_vrai("lecture C (relais à la période seulement) : A4 désigné au pas 6 (calculé : %s)" % premier_a4(c), premier_a4(c) == 6)
    noter("S62, lecture A : %s" % dire_les_designations(a))
    noter("S62, lecture C : %s" % dire_les_designations(c))

    print("   Variante « sans-compensation » (R106 éteinte) :")
    sans = jouer_compensation(postes, porteur_de_s62, 40, avec_r106=False)
    noter("S62, variante sans-compensation : %s ; au pas 40 : %s" % (dire_les_designations(sans), dire_la_fin(sans, sans["porteur"])))
    print("   Variante « seul » (sans A4) :")
    seul = jouer_compensation({6: (50.5, 3.0)}, porteur_de_s62, 40)
    controle_vrai("variante seul : A6, dépassé dès le pas 2, reste le seul désigné (aucune désignation hors des pas 1, 6, 11, … 36 : %s)"
                  % ", ".join(str(k) for k, _n, _c in seul["toutes"]),
                  all(n == 6 for _k, n, _c in seul["toutes"]) and [k for k, _n, _c in seul["toutes"]] == list(range(1, 41, 5)))


# ---------------------------------------------------------------------------------------- R13 : un ballon lobé

class Vol:
    """
    Ballon lobé (R13) frappé au pas 1, sans erreur : vitesse horizontale constante, chute au point donné.
    « h0 » : hauteur de départ. Vitesse verticale de départ : g × T / 2 − h0 / T (g × T / 2 quand h0 = 0, R13).
    """

    def __init__(self, depart, chute, vitesse, h0=0.0):
        self.depart, self.chute, self.vitesse, self.h0 = depart, chute, vitesse, h0
        self.longueur = D.dist(depart, chute)
        self.duree = self.longueur / vitesse
        self.vz = G * self.duree / 2.0 - h0 / self.duree

    def sol(self, t):
        f = borner(t / self.duree, 0.0, 1.0)
        return (self.depart[0] + (self.chute[0] - self.depart[0]) * f, self.depart[1] + (self.chute[1] - self.depart[1]) * f)

    def h(self, t):
        return self.h0 + self.vz * t - G * t * t / 2.0

    def descend(self, t):
        return self.vz - G * t < 0.0

    def sommet(self):
        return self.h0 + (self.vz * self.vz / (2.0 * G) if self.vz > 0.0 else 0.0)

    def temps_a(self, hauteur, en_descente=True):
        """Le temps où le ballon est à cette hauteur, à la descente (ou à la montée). None s'il n'y passe pas."""
        sous = self.vz * self.vz + 2.0 * G * (self.h0 - hauteur)
        if sous < 0.0:
            return None
        t = (self.vz + math.sqrt(sous)) / G if en_descente else (self.vz - math.sqrt(sous)) / G
        return t if 0.0 <= t <= self.duree else None

    def vitesse_au_sol(self):
        return ((self.chute[0] - self.depart[0]) / self.duree, (self.chute[1] - self.depart[1]) / self.duree)


def point_de_tete(vol, position, reaction):
    """
    R108 : sur la trajectoire découpée pas par pas, dans la descente, le premier point du terrain où le ballon est à
    hauteur de tête et où le temps d'accès du joueur (R57, réaction comprise) est au plus le temps du ballon.
    Rend (k, point, hauteur) ou None.
    """
    k = 0
    while True:
        k += 1
        t = k * DT
        if t >= vol.duree - 1e-12:
            return None
        if not vol.descend(t):
            continue
        h = vol.h(t)
        if not PIED < h <= TETE:
            continue
        q = vol.sol(t)
        if not dans_le_terrain(q):
            continue
        if acces(position, q, reaction) <= t + 1e-12:
            return k, q, h


def points_a_hauteur_de_tete(vol):
    """Tous les points de la découpe, dans la descente, où le ballon est à hauteur de tête : [(k, point, hauteur)]."""
    points, k = [], 0
    while (k + 1) * DT < vol.duree - 1e-12:
        k += 1
        t = k * DT
        if vol.descend(t) and PIED < vol.h(t) <= TETE:
            points.append((k, vol.sol(t), vol.h(t)))
    return points


def choix_de_r57(vol, champ, equipe_du_frappeur, vise=None):
    """
    R57, ballon lobé : le partenaire visé (à défaut le partenaire au plus petit temps d'accès au point de chute) et
    l'adversaire de champ au plus petit temps d'accès, si ce temps est au plus la durée du vol + chasse.marge_lobee.
    Rend (partenaire ou None, adversaire ou None, {(équipe, numéro): temps d'accès au point de chute}).
    """
    temps = {}
    for j in champ:
        reaction = 0.0 if j is vise else D.reaction_en_secondes(j.anticipation)
        temps[(j.equipe, j.numero)] = acces(D.ou(j), vol.chute, reaction)

    def meilleur(equipe):
        candidats = [j for j in champ if j.equipe == equipe]
        return min(candidats, key=lambda j: (temps[(j.equipe, j.numero)], j.numero)) if candidats else None

    partenaire = vise if vise is not None else meilleur(equipe_du_frappeur)
    adversaire = meilleur(D.autre(equipe_du_frappeur))
    if adversaire is not None and temps[(adversaire.equipe, adversaire.numero)] > vol.duree + R["chasse.marge_lobee"]:
        adversaire = None
    return partenaire, adversaire, temps


def choix_de_r108(vol, champ, equipe_du_frappeur, vise=None):
    """
    R108 récrite au tour 5. Le test « disputé » est celui de R57 telle qu'elle est écrite (point de chute). Si le
    ballon est disputé : le partenaire visé reste envoyé ; pour tout autre joueur à choisir, est envoyé le joueur de
    champ de son équipe qui a un point de tête, le plus tôt sur la trajectoire ; à égalité, le plus petit temps d'accès
    à ce point ; puis le plus petit numéro ; si personne n'a de point de tête, le joueur de R57.
    Rend un dictionnaire : dispute ; r57 (partenaire, adversaire de R57) ; partenaire, adversaire (envoyés) ;
    temps (vers le point de chute) ; points {(équipe, numéro): point de tête ou None}.
    """
    partenaire_r57, adversaire_r57, temps = choix_de_r57(vol, champ, equipe_du_frappeur, vise)
    points = {}
    for j in champ:
        reaction = 0.0 if j is vise else D.reaction_en_secondes(j.anticipation)
        points[(j.equipe, j.numero)] = point_de_tete(vol, D.ou(j), reaction)
    dispute = partenaire_r57 is not None and adversaire_r57 is not None

    def premier(equipe, a_defaut):
        avec = []
        for j in champ:
            tete = points[(j.equipe, j.numero)]
            if j.equipe == equipe and tete is not None:
                reaction = 0.0 if j is vise else D.reaction_en_secondes(j.anticipation)
                avec.append((tete[0], acces(D.ou(j), tete[1], reaction), j.numero, j))
        if not avec:
            return a_defaut
        return min(avec, key=lambda c: (c[0], c[1], c[2]))[3]

    partenaire, adversaire = partenaire_r57, adversaire_r57
    if dispute:
        if vise is None:
            partenaire = premier(equipe_du_frappeur, partenaire_r57)
        adversaire = premier(D.autre(equipe_du_frappeur), adversaire_r57)
    return {"dispute": dispute, "r57": (partenaire_r57, adversaire_r57), "partenaire": partenaire, "adversaire": adversaire,
            "temps": temps, "points": points}


def dire_un_point_de_tete(tete):
    return "aucun" if tete is None else "pas %d, %s, ballon à %s m" % (tete[0], D.ecrire(tete[1]), fr(tete[2], 2))


def jouer_le_vol(vol, envoyes, champ, suiveurs=(), gardien=None, regles=True, pas_max=400):
    """
    Le vol jusqu'à son premier contact (R1, opération 6), par millièmes de pas, comme vol_lobe de defense.py.
    « envoyes » : [(joueur, pas de réaction, point visé)] : les joueurs que R57 envoie ; chacun court vers son point
    (allure 1, freinage de R8) à partir du pas « réaction + 1 ». « champ » : tous les joueurs de champ qui décident.
    « suiveurs » : [(joueur, fonction(ballon au sol dans l'état du pas, joueur) -> (cible, allure))] ; ils ne bougent
    qu'à partir du pas 2 (R112, tour 5 : la Décision lit dans l'état, un pas plus tard, qui va au ballon).
    « regles » : R109 jouée (tête sans duel d'un joueur envoyé) ; faux : R85 seule, comme aujourd'hui.
    Rend {quoi : duel, tete, controle, gardien, sol, rien ; pas ; point ; h ; t ; joueurs ; ecart}.
    """
    marge = 1e-9
    cles = set((j.equipe, j.numero) for j, _n, _p in envoyes)
    for k in range(1, pas_max + 1):
        etat = vol.sol((k - 1) * DT)
        for j, cible_de in suiveurs:
            if k < 2:
                continue
            cible, allure = cible_de(etat, j)
            course.pas_nouveau(j, cible, allure, 105.0, 68.0)
        for j, n_reaction, point in envoyes:
            if k > n_reaction:
                course.pas_nouveau(j, point, 1.0, 105.0, 68.0)
        for i in range(0, 1001):
            t = (k - 1) * DT + i * DT / 1000.0
            if t <= 0.0:
                continue
            h, b = vol.h(t), vol.sol(t)
            if h <= 0.0 or t >= vol.duree:
                return {"quoi": "sol", "pas": k, "point": b, "h": 0.0, "t": t, "joueurs": [], "ecart": None}
            if gardien is not None and h <= D.HAUTEUR_DU_BUT and D.dist(gardien, b) <= R["gardien_provisoire.portee"] + marge:
                return {"quoi": "gardien", "pas": k, "point": b, "h": h, "t": t, "joueurs": [], "ecart": None}
            if vol.descend(t) and PIED < h <= TETE:
                proches, proches_envoyes = {}, {}
                for j in champ:
                    ecart = D.dist(D.ou(j), b)
                    if ecart > R["duel_aerien.rayon"] + marge:
                        continue
                    if j.equipe not in proches or ecart < proches[j.equipe][0]:
                        proches[j.equipe] = (ecart, j)
                    if (j.equipe, j.numero) in cles and (j.equipe not in proches_envoyes or ecart < proches_envoyes[j.equipe][0]):
                        proches_envoyes[j.equipe] = (ecart, j)
                if "A" in proches and "B" in proches:
                    return {"quoi": "duel", "pas": k, "point": b, "h": h, "t": t, "joueurs": [proches["A"][1], proches["B"][1]],
                            "ecart": max(proches["A"][0], proches["B"][0])}
                if regles and proches_envoyes:
                    ecart, j = min(proches_envoyes.values(), key=lambda c: c[0])
                    return {"quoi": "tete", "pas": k, "point": b, "h": h, "t": t, "joueurs": [j], "ecart": ecart}
            if h <= PIED:
                au_pied = [j for j in champ if D.dist(D.ou(j), b) <= RAYON + marge]
                if au_pied:
                    return {"quoi": "controle", "pas": k, "point": b, "h": h, "t": t, "joueurs": au_pied, "ecart": None}
    return {"quoi": "rien", "pas": None, "point": None, "h": None, "t": None, "joueurs": [], "ecart": None}


def dire_le_contact(c):
    noms = ", ".join("%s%d" % (j.equipe, j.numero) for j in c["joueurs"])
    if c["quoi"] == "duel":
        return "duel aérien pendant le pas %d, ballon en %s à %s m de haut, entre %s" % (c["pas"], D.ecrire(c["point"]), fr(c["h"], 2), noms)
    if c["quoi"] == "tete":
        return ("tête sans duel de %s pendant le pas %d, ballon en %s à %s m de haut, à %s m de lui"
                % (noms, c["pas"], D.ecrire(c["point"]), fr(c["h"], 2), fr(c["ecart"], 2)))
    if c["quoi"] == "controle":
        return "contrôle du pied pendant le pas %d, ballon en %s à %s m de haut, par %s" % (c["pas"], D.ecrire(c["point"]), fr(c["h"], 2), noms)
    if c["quoi"] == "gardien":
        return "prise du gardien provisoire pendant le pas %d, ballon en %s à %s m de haut" % (c["pas"], D.ecrire(c["point"]), fr(c["h"], 2))
    if c["quoi"] == "sol":
        return "aucun contact : le ballon touche le sol pendant le pas %d en %s" % (c["pas"], D.ecrire(c["point"]))
    return "aucun contact"


def en_zone_de_danger(equipe, point):
    """R110 : le point est-il à axe.distance_danger ou moins du centre du but de cette équipe (borne comprise) ?"""
    return D.dist(point, D.BUT[equipe]) <= AXE.R["axe.distance_danger"]


def degagement(equipe, contact, vitesse_du_ballon):
    """
    R111, sans erreur : rend (direction d dans le repère de l'équipe, point de chute D dans le repère du journal).
    d0 : du centre de son but vers C ; w : vers la touche la plus proche ; d : vecteur unité de d0 + w.
    """
    sens = 1.0 if equipe == "A" else -1.0
    u, v = u_de(equipe, contact), 0.0 - sens * contact[1]
    longueur = math.hypot(u, v)
    d0 = (1.0, 0.0) if longueur == 0.0 else (u / longueur, v / longueur)
    if v > 0.0:
        w = 1.0
    elif v < 0.0:
        w = -1.0
    else:
        v_ballon = 0.0 - sens * vitesse_du_ballon[1]                 # composante v de la vitesse du ballon, repère de l'équipe
        w = -1.0 if v_ballon > 0.0 else 1.0                          # du côté d'où il vient ; nul : +1
    somme = (d0[0], d0[1] + w)
    norme = math.hypot(somme[0], somme[1])
    d = (somme[0] / norme, somme[1] / norme) if norme > 0.0 else (1.0, 0.0)
    chute_u, chute_v = u + DISTANCE_DEGAGEMENT * d[0], v + DISTANCE_DEGAGEMENT * d[1]
    return d, (sens * (chute_u - 52.5), 0.0 - sens * chute_v)


def dire_le_degagement(nom, equipe, contact, hauteur_du_contact, vitesse_du_ballon):
    """Affiche le dégagement de la tête (R111) et rend (d, point de chute)."""
    d, chute = degagement(equipe, contact, vitesse_du_ballon)
    au_sol = Vol(contact, chute, R["duel_aerien.vitesse_tete"])
    de_la_tete = Vol(contact, chute, R["duel_aerien.vitesse_tete"], h0=hauteur_du_contact)
    print("   %s : direction d = (%s ; %s) dans le repère de %s ; point de chute %s%s ; vol de %s s"
          % (nom, fr(d[0], 3), fr(d[1], 3), equipe, D.ecrire(chute), "" if dans_le_terrain(chute) else " (HORS DU TERRAIN : sortie, R63)",
             fr(au_sol.duree, 3)))
    for titre, vol in (("départ à la hauteur du contact, %s m (R111, texte du tour 5)" % fr(hauteur_du_contact, 2), de_la_tete),
                       ("pour mémoire, départ au sol (ancien texte de R111, abandonné)", au_sol)):
        monte, redescend = vol.temps_a(TETE, en_descente=False), vol.temps_a(TETE)
        if vol.h0 >= TETE:
            monte = 0.0
        print("     %s : sommet %s m ; au-dessus de %s m de haut du mètre %s au mètre %s de son trajet"
              % (titre, fr(vol.sommet(), 2), fr(TETE, 1),
                 "?" if monte is None else fr(max(0.0, monte) * vol.vitesse, 1),
                 "?" if redescend is None else fr(redescend * vol.vitesse, 1)))
    return d, chute, au_sol, de_la_tete


# ---------------------------------------------------------------------------------------- S58

def partie_s58():
    print()
    print("2. S58 « tete-centre » (R108 à R112) : B7 en (12 ; 27) centre sans erreur vers Z = (9 ; 0) ; A4 posté en (9,39 ; 3,48) ;")
    print("   A5 posté en (6 ; 0) ; B9 posté en (9 ; −6). Pas de gardien. Durée 60.")
    print("   Valeur nouvelle : duel_aerien.distance_degagement %s m%s"
          % (fr(DISTANCE_DEGAGEMENT, 1), "" if "duel_aerien.distance_degagement" in R else " (valeur de départ : pas encore dans agents.json)"))
    b7, z = D.jr(12.0, 27.0), D.jr(9.0, 0.0)
    but_a = D.BUT["A"]

    def mise_en_place(b9_uv=(9.0, -6.0)):
        return (D.joueur("A", 4, 9.39, 3.48), D.joueur("A", 5, 6.0, 0.0), D.joueur("B", 9, b9_uv[0], b9_uv[1]))

    vol = Vol(b7, z, R["passe.lobee_vitesse"])
    controle("S58 : longueur du centre (m)", vol.longueur, 27.17, 0.005, 2)
    controle("S58 : durée du vol (s)", vol.duree, 1.81, 0.005, 2)
    controle("S58 : sommet du centre (m)", vol.sommet(), 4.02, 0.005, 2)
    controle("S58 : hauteur du ballon à 1,5 m de Z (m)", vol.h(vol.duree - R["duel_aerien.rayon"] / vol.vitesse), 0.84, 0.01, 2)
    controle("S58 : hauteur du ballon à la fin du pas 14 (m)", vol.h(1.4), 2.82, 0.01, 2)
    controle("S58 : hauteur du ballon à la fin du pas 15 (m)", vol.h(1.5), 2.29, 0.01, 2)
    print("   Points de la découpe à hauteur de tête, dans la descente : "
          + " ; ".join("pas %d %s à %s m" % (k, D.ecrire(q), fr(h, 2)) for k, q, h in points_a_hauteur_de_tete(vol)))

    # ---- Qui R57 envoie-t-elle ?
    a4, a5, b9 = mise_en_place()
    partenaire, adversaire, temps = choix_de_r57(vol, [a4, a5, b9], "B")
    print("   Temps d'accès au point de chute Z (R57) : A4 %s s ; A5 %s s ; B9 %s s ; vol %s s, marge %s s"
          % (fr(temps[("A", 4)]), fr(temps[("A", 5)]), fr(temps[("B", 9)]), fr(vol.duree), fr(R["chasse.marge_lobee"], 1)))
    controle("S58 : temps d'accès de A4 à Z (s)", temps[("A", 4)], 1.82, 0.005, 2)
    controle("S58 : temps d'accès de A5 à Z (s)", temps[("A", 5)], 1.70, 0.005, 2)
    controle_vrai("S58 : R57 (point de chute) choisit B9 pour l'équipe du centreur", partenaire is b9)
    controle_vrai("S58 : R57 (point de chute) choisit A5 pour l'équipe sans ballon, le plus près de Z : calculé %s"
                  % ("personne" if adversaire is None else "A%d" % adversaire.numero), adversaire is a5)

    # ---- Aujourd'hui (variante « sans-regle ») : R57 seule, A5 et B9 courent vers Z.
    a4, a5, b9 = mise_en_place()
    champ = [a4, a5, b9]
    n50 = D.reaction_en_pas(50)
    reaction_50 = D.reaction_en_secondes(50)
    c = jouer_le_vol(vol, [(a5, n50, z), (b9, n50, z)], champ, regles=False)
    print("   Variante « sans-regle » (A5 et B9 courent vers Z, R85 seule) : %s" % dire_le_contact(c))
    controle_vrai("variante sans-regle : aucune tête, aucun duel", c["quoi"] not in ("duel", "tete"))
    controle_vrai("variante sans-regle : contrôle du pied de A5", c["quoi"] == "controle" and a5 in c["joueurs"])
    if c["quoi"] == "controle":
        controle("variante sans-regle : pas du contrôle", c["pas"], 18)
        controle("variante sans-regle : hauteur du ballon au contrôle (m)", c["h"], 0.50, 0.01, 2)

    # ---- Avec les règles : R108 récrite au tour 5 choisit le joueur envoyé par le premier point de tête.
    print("   Avec les règles (R108 du tour 5 : est envoyé le joueur qui a le premier point de tête) :")
    a4, a5, b9 = mise_en_place()
    champ = [a4, a5, b9]
    choix = choix_de_r108(vol, champ, "B")
    tete_a, tete_a5, tete_b = choix["points"][("A", 4)], choix["points"][("A", 5)], choix["points"][("B", 9)]
    print("   points de tête : A4 : %s ; A5 : %s ; B9 : %s"
          % (dire_un_point_de_tete(tete_a), dire_un_point_de_tete(tete_a5), dire_un_point_de_tete(tete_b)))
    controle_vrai("S58 : le ballon est disputé (R57 enverrait A5 et B9 ; A5 serait en Z en %s s, vol + marge = %s s)"
                  % (fr(temps[("A", 5)], 2), fr(vol.duree + R["chasse.marge_lobee"], 2)), choix["dispute"])
    controle_vrai("S58 : A4 a un point de tête", tete_a is not None)
    controle_vrai("S58 : A5 n'a aucun point de tête", tete_a5 is None)
    controle_vrai("S58 : B9 n'a aucun point de tête (il court vers Z)", tete_b is None)
    controle_vrai("S58, R108 tour 5 : A4 est envoyé pour l'équipe sans ballon : calculé %s"
                  % ("personne" if choix["adversaire"] is None else "A%d" % choix["adversaire"].numero), choix["adversaire"] is a4)
    controle_vrai("S58, test de sens 8 : A5 n'est pas envoyé au ballon (il reste à sa Décision : il couvre)", choix["adversaire"] is not a5)
    controle_vrai("S58 : B9 reste envoyé pour l'équipe du centreur (aucun point de tête : choix de R57)", choix["partenaire"] is b9)
    if tete_a is None or choix["adversaire"] is not a4:
        a_lire("A4 n'est pas envoyé vers un point de tête : la suite de S58 n'est pas calculable. À rendre à design-tactique.")
        return
    k_tete, q_tete, h_tete = tete_a
    controle("S58 : pas du point de tête de A4", k_tete, 15)
    controle_point("S58 : point de tête de A4", q_tete, (9.52, 4.64))
    controle("S58 : hauteur du ballon au point de tête (m)", h_tete, 2.29, 0.01, 2)
    controle("S58 : distance de A4 à son point de tête (m)", D.dist(D.ou(a4), q_tete), 1.16, 0.005, 2)

    # La couverture de A5 (R112) : R79 hors zone, puis K en zone, avec l'entrée progressive h.
    t0 = a4.poste
    part = R["defense.part_couverture"]
    c0 = (a5.poste[0] + part * (t0[0] - a5.poste[0]), a5.poste[1] + part * (t0[1] - a5.poste[1]))
    controle_point("S58 : cible de A5 hors zone (R79 : mi-chemin vers la place de A4)", c0, (7.70, 1.74))
    tete_uv = D.uv(q_tete)
    d_tete = math.hypot(tete_uv[0], tete_uv[1])
    k_uv = AXE.vers(tete_uv, (0.0, 0.0), min(AXE.R["axe.distance_couverture"], d_tete / 2.0))
    k_point = D.jr(k_uv[0], k_uv[1])
    controle_point("S58 : point de couverture K (R112 : 4 m derrière le point de tête, vers le but)", k_point, (5.92, 2.89))
    entree, pleine = None, None
    for i in range(0, int(vol.duree * 1000.0) + 1):
        t = i / 1000.0
        db = D.dist(vol.sol(t), but_a)
        if entree is None and db <= AXE.R["axe.distance_danger"]:
            entree = t
        if pleine is None and db <= AXE.R["axe.distance_danger"] - AXE.R["axe.marge_entree"]:
            pleine = t
    print("   Le ballon part à %s m du but de A ; il entre en zone de danger après %s s et y est pleinement (h = 1) après %s s"
          % (fr(D.dist(b7, but_a), 2), "?" if entree is None else fr(entree, 2), "?" if pleine is None else fr(pleine, 2)))
    controle("S58 : le ballon est pleinement entré dans la zone après (s)", pleine, 0.54, 0.01, 2)

    def cible_de_a5(ballon_au_sol, j):
        h = AXE.part_entree(D.uv(ballon_au_sol), AXE.R)
        cible = (c0[0] + h * (k_point[0] - c0[0]), c0[1] + h * (k_point[1] - c0[1]))
        return cible, allure_r28(D.dist(D.ou(j), cible))

    c = jouer_le_vol(vol, [(a4, n50, q_tete), (b9, n50, z)], champ, suiveurs=[(a5, cible_de_a5)])
    print("   " + dire_le_contact(c))
    controle_vrai("S58 : tête de A4 sans duel (aucune ligne duel)", c["quoi"] == "tete" and c["joueurs"][0] is a4)
    if c["quoi"] != "tete":
        a_lire("pas de tête sans duel : la suite (dégagement) n'est pas calculée. À rendre à design-tactique.")
        return
    contact = c["point"]
    controle("S58 : pas de la tête", c["pas"], 15)
    controle("S58 : hauteur du ballon à la tête (m)", c["h"], 2.6, 0.01, 2)
    controle_point("S58 : point du contact C", contact, (9.61, 5.47))
    controle("S58 : distance de A4 au ballon à la tête (m)", c["ecart"], 0.84, 0.005, 2)
    noter("S58 : à la tête, A4 est en %s, à %s m du ballon, vitesse %s m/s ; posé sur son point de tête : %s"
          % (D.ecrire(D.ou(a4)), fr(c["ecart"], 2), fr(D.rapidite(a4), 2), "oui" if D.meme_point(D.ou(a4), q_tete) else "non"))
    print("   Les deux lignes suivantes comparent la place de A5 à celle de la première sortie, où il couvrait dès le pas 1 ;")
    print("   il ne couvre plus qu'à partir du pas 2 (R112, tour 5) : un ÉCART de quelques centimètres ici n'est pas un défaut,")
    print("   c'est le nombre de la ligne S58 du tableau qui est à remplacer par celui de la ligne À REPORTER.")
    controle_point("S58 : place de A5 (couverture) à la tête", D.ou(a5), (5.96, 2.84))
    controle("S58 : distance de A5 à K à la tête (m)", D.dist(D.ou(a5), k_point), 0.06, 0.005, 2)
    noter("S58 : à la tête, A5 (couverture depuis le pas 2) est en %s, à %s m de K, à %s m du but ; B9 est en %s"
          % (D.ecrire(D.ou(a5)), fr(D.dist(D.ou(a5), k_point), 2), fr(D.dist(D.ou(a5), but_a), 2), D.ecrire(D.ou(b9))))
    controle_vrai("S58, test de sens 6 : à la tête, A5 est plus près du but de A que le point de tête",
                  D.dist(D.ou(a5), but_a) < D.dist(q_tete, but_a))
    controle("S58 : distance de C au centre du but de A (m)", D.dist(contact, but_a), 11.06, 0.01, 2)
    controle_vrai("S58 : C est en zone de danger de A (25 m ou moins) : A4 dégage", en_zone_de_danger("A", contact))
    d, chute, _au_sol, de_la_tete = dire_le_degagement("S58, dégagement de A4", "A", contact, c["h"], vol.vitesse_au_sol())
    controle("S58 : direction d, composante u", d[0], 0.503, 0.001)
    controle("S58 : direction d, composante v", d[1], 0.865, 0.001)
    controle_point("S58 : point de chute D du dégagement", chute, (17.15, 18.44))
    controle("S58 : distance de D au centre du but de A (m)", D.dist(chute, but_a), 25.2, 0.05, 1)
    controle("S58 : durée du vol du dégagement (s)", de_la_tete.duree, 1.875, 0.0005)
    controle("S58, R111 tour 5 : sommet du dégagement, parti de la hauteur du contact (m)", de_la_tete.sommet(), 5.71, 0.005, 2)
    redescend = de_la_tete.temps_a(TETE)
    controle("S58 : mètre de son trajet où le dégagement redescend à hauteur de tête",
             None if redescend is None else redescend * de_la_tete.vitesse, 12.7, 0.05, 1)
    controle_vrai("S58 : parti de %s m, le dégagement monte d'abord et n'est jamais sous ballon.hauteur_pied (%s m) avant sa descente"
                  % (fr(c["h"], 2), fr(PIED, 1)), de_la_tete.vz > 0.0 and c["h"] > PIED)
    bas = Vol(contact, chute, R["duel_aerien.vitesse_tete"], h0=1.0)
    controle("R111 : sommet d'un dégagement parti d'un contact à 1,0 m (écrit à la main : 4,8 m) (m)", bas.sommet(), 4.8, 0.05, 1)
    controle_vrai("S58, test de sens 4 : D est plus loin du but de A et plus loin de l'axe que C",
                  D.dist(chute, but_a) > D.dist(contact, but_a) and abs(chute[1]) > abs(contact[1]))
    controle("S58 : D est plus loin de l'axe que C de (m)", abs(chute[1]) - abs(contact[1]), 13.0, 0.05, 1)

    # ---- Variante « duel ».
    print("   Variante « duel » : B9 posté en (10,2 ; 4,6) :")
    a4, a5, b9 = mise_en_place((10.2, 4.6))
    champ = [a4, a5, b9]
    controle("variante duel : distance de B9 à A4 (m)", D.dist(D.ou(a4), D.ou(b9)), 1.38, 0.005, 2)
    choix = choix_de_r108(vol, champ, "B")
    tete_b = choix["points"][("B", 9)]
    controle_vrai("variante duel : R108 envoie A4 et B9", choix["dispute"] and choix["adversaire"] is a4 and choix["partenaire"] is b9)
    controle_vrai("variante duel : B9 a le même point de tête que A4",
                  tete_b is not None and tete_b[0] == k_tete)
    c = jouer_le_vol(vol, [(a4, n50, q_tete), (b9, n50, q_tete if tete_b is None else tete_b[1])], champ, suiveurs=[(a5, cible_de_a5)])
    print("   " + dire_le_contact(c))
    controle_vrai("variante duel : ligne duel, sorte aerien, entre A4 et B9",
                  c["quoi"] == "duel" and c["joueurs"][0] is a4 and c["joueurs"][1] is b9)
    chance = D.borner_p(R["duel_aerien.base"] + R["duel_aerien.pente"] * (D.portee_de_tete(a4) - D.portee_de_tete(b9)))
    controle("variante duel : chance du joueur de l'équipe A (tailles égales)", chance, 0.5, 1e-9, 2)
    controle_vrai("variante duel : B9 vainqueur n'a aucun partenaire à moins de %s m (B7 à %s m) : R86 envoie le ballon au sol vers le but"
                  % (fr(R["duel_aerien.portee_tete"], 0), fr(D.dist(D.ou(b9), b7), 2)),
                  D.dist(D.ou(b9), b7) >= R["duel_aerien.portee_tete"])


# ---------------------------------------------------------------------------------------- S35 relue

def partie_s35():
    print()
    print("3. S35 « duel-aerien » relue avec R108 à R110 : passe lobée sans erreur, A10 (190 cm) visé, B4 (170 cm) à côté")
    n50 = D.reaction_en_pas(50)
    reaction_50 = D.reaction_en_secondes(50)

    def jouer(u_depart, u_chute, a10_uv, b4_uv, gardien=None):
        vol = Vol(D.jr(u_depart, 0.0), D.jr(u_chute, 0.0), R["passe.lobee_vitesse"])
        a10 = D.joueur("A", 10, a10_uv[0], a10_uv[1], taille=190)
        b4 = D.joueur("B", 4, b4_uv[0], b4_uv[1], taille=170)
        choix = choix_de_r108(vol, [a10, b4], "A", vise=a10)         # partenaire visé : pas de réaction (tâche 2.2h)
        adversaire, temps = choix["adversaire"], choix["temps"]
        tete_a = choix["points"][("A", 10)]
        tete_b = choix["points"][("B", 4)] if adversaire is b4 else None
        # Les temps d'accès de B4 aux points à hauteur de tête, pris ICI, avant le vol, depuis sa place de départ
        # (la première version les affichait après le vol, quand B4 avait rejoint le point de chute).
        temps_b4 = [(k, acces(D.ou(b4), q, reaction_50)) for k, q, _h in points_a_hauteur_de_tete(vol)]
        depart_b4 = D.ou(b4)
        envoyes = [(a10, 1, vol.chute if tete_a is None or adversaire is None else tete_a[1])]
        if adversaire is b4:
            envoyes.append((b4, n50, vol.chute if tete_b is None else tete_b[1]))
        c = jouer_le_vol(vol, envoyes, [a10, b4], gardien=gardien)
        return vol, a10, b4, adversaire, tete_a, tete_b, temps, c, temps_b4, depart_b4

    def dire_un_point(tete):
        return "aucun (point de chute)" if tete is None else "pas %d, %s, ballon à %s m" % (tete[0], D.ecrire(tete[1]), fr(tete[2], 2))

    # ---- 45 m.
    vol, a10, b4, adversaire, tete_a, tete_b, temps, c, _temps_b4, _depart_b4 = jouer(40.0, 85.0, (85.0, 0.0), (85.5, 0.0))
    print("   45 m, A10 en (85 ; 0), B4 en (85,5 ; 0). Points à hauteur de tête : "
          + " ; ".join("pas %d %s à %s m" % (k, D.ecrire(q), fr(h, 2)) for k, q, h in points_a_hauteur_de_tete(vol)))
    print("     point de tête de A10 : %s ; de B4 : %s" % (dire_un_point(tete_a), dire_un_point(tete_b)))
    controle_vrai("45 m : le ballon est disputé (B4 est envoyé : %s s pour un vol de %s s)" % (fr(temps[("B", 4)], 2), fr(vol.duree, 2)),
                  adversaire is b4)
    controle_vrai("45 m : un seul point de la découpe est à hauteur de tête, celui du pas 29",
                  [k for k, _q, _h in points_a_hauteur_de_tete(vol)] == [29])
    controle("45 m : hauteur du ballon à la fin du pas 28 (m)", vol.h(2.8), 2.75, 0.01, 2)
    if tete_a is not None and tete_b is not None:
        controle_point("45 m : point de tête de A10", tete_a[1], (83.5, 0.0))
        controle_point("45 m : point de tête de B4", tete_b[1], (83.5, 0.0))
        controle("45 m : hauteur du ballon à ce point (m)", tete_a[2], 1.42, 0.01, 2)
    else:
        controle_vrai("45 m : A10 et B4 ont tous deux un point de tête", False)
    print("     " + dire_le_contact(c))
    controle_vrai("45 m : le duel a toujours lieu", c["quoi"] == "duel")
    if c["quoi"] == "duel":
        controle_point("45 m : point du duel (avant R108 : (83,5 ; 0))", c["point"], (82.17, 0.0))
        controle("45 m : hauteur du ballon au duel (avant R108 : 1,42) (m)", c["h"], 2.6, 0.01, 2)
        controle("45 m : pas du duel", c["pas"], 29)
        controle("45 m : distance du ballon aux joueurs au duel (m)", c["ecart"], 1.33, 0.01, 2)
        controle_vrai("45 m : A10 et B4 sont posés sur leur point de tête au duel",
                      tete_a is not None and D.meme_point(D.ou(a10), tete_a[1]) and D.meme_point(D.ou(b4), tete_a[1]))
        chance = D.borner_p(R["duel_aerien.base"] + R["duel_aerien.pente"] * (D.portee_de_tete(a10) - D.portee_de_tete(b4)))
        controle("45 m : chance du joueur de l'équipe A (inchangée)", chance, 0.80, 1e-9, 2)
        print("     distance du point du duel au but de A : %s m ; au but de B : %s m (zone de danger : %s m ou moins)"
              % (fr(D.dist(c["point"], D.BUT["A"]), 2), fr(D.dist(c["point"], D.BUT["B"]), 2), fr(AXE.R["axe.distance_danger"], 0)))
        controle_vrai("45 m : A10 vainqueur remet (R86) : hors de sa zone de danger", not en_zone_de_danger("A", c["point"]))
        controle("45 m : distance du point du duel au but de B (m)", D.dist(c["point"], D.BUT["B"]), 22.8, 0.05, 1)
        controle_vrai("45 m, tour 5 : B4 vainqueur est dans sa zone de danger : il DÉGAGE (R110, R111), il ne remet pas",
                      en_zone_de_danger("B", c["point"]))
        if en_zone_de_danger("B", c["point"]):
            _d, chute, _s, de_la_tete = dire_le_degagement("S35, dégagement de B4", "B", c["point"], c["h"], vol.vitesse_au_sol())
            controle_point("45 m : point de chute du dégagement de B4 (repère de A)", chute, (71.57, -10.61))
            controle("45 m : distance de ce point au but de B (m)", D.dist(chute, D.BUT["B"]), 35.1, 0.05, 1)
            controle_vrai("45 m, test de sens 5 : si B4 gagne, le ballon repart en l'air et retombe plus loin du but de B (%s m contre %s m)"
                          % (fr(D.dist(chute, D.BUT["B"]), 1), fr(D.dist(c["point"], D.BUT["B"]), 1)),
                          de_la_tete.sommet() > TETE and D.dist(chute, D.BUT["B"]) > D.dist(c["point"], D.BUT["B"]))
        noter("S35, 45 m, avec R108 : %s ; chance de A10 %s" % (dire_le_contact(c), fr(chance, 2)))

    # ---- 30 m.
    vol, a10, b4, adversaire, tete_a, tete_b, temps, c, temps_b4, depart_b4 = jouer(40.0, 70.0, (70.0, 0.0), (70.5, 0.0))
    print("   30 m, A10 en (70 ; 0), B4 en (70,5 ; 0). Points à hauteur de tête : "
          + " ; ".join("pas %d %s à %s m" % (k, D.ecrire(q), fr(h, 2)) for k, q, h in points_a_hauteur_de_tete(vol)))
    print("     point de tête de A10 : %s ; de B4 : %s" % (dire_un_point(tete_a), dire_un_point(tete_b)))
    controle_point("30 m : place de départ de B4, d'où ses temps d'accès sont calculés", depart_b4, (70.5, 0.0), 1e-9)
    for k, t_acces in temps_b4:
        print("     pas %d : temps d'accès de B4, depuis %s, %s s pour un ballon à %s s"
              % (k, D.ecrire(depart_b4), fr(t_acces), fr(k * DT, 1)))
    par_pas = dict(temps_b4)
    controle("30 m : temps d'accès de B4 au point du pas 17 (à la main : 2,114 s ; la première sortie affichait 2,023, depuis (70 ; 0))",
             par_pas.get(17), 2.114, 0.0015)
    controle("30 m : temps d'accès de B4 au point du pas 18 (à la main : 1,818 s ; la première sortie affichait 1,700, depuis (70 ; 0))",
             par_pas.get(18), 1.818, 0.0015)
    controle("30 m : ce qu'il manque à B4 pour avoir le point du pas 18 (s)",
             None if par_pas.get(18) is None else par_pas[18] - 18 * DT, 0.02, 0.005, 2)
    controle_vrai("30 m : le ballon est disputé et B4 est envoyé (%s s au point de chute)" % fr(temps[("B", 4)], 2), adversaire is b4)
    controle_vrai("30 m : B4 n'a aucun point de tête : il reste au point de chute", tete_b is None)
    temoin = point_de_tete(vol, D.jr(70.0, 0.0), reaction_50)
    print("     pour mémoire : parti de (70 ; 0), la place de A10, B4 aurait un point de tête : %s" % dire_un_point(temoin))
    if tete_a is not None:
        controle("30 m : pas du point de tête de A10", tete_a[0], 17)
        controle_point("30 m : point de tête de A10", tete_a[1], (65.5, 0.0))
    else:
        controle_vrai("30 m : A10 a un point de tête", False)
    print("     " + dire_le_contact(c))
    controle_vrai("30 m : pas de duel aérien", c["quoi"] != "duel")
    controle_vrai("30 m, tour 5 : tête sans duel de A10 (et non plus contrôle du pied)", c["quoi"] == "tete" and c["joueurs"][0] is a10)
    if c["quoi"] == "tete":
        controle("30 m : pas de la tête de A10", c["pas"], 17)
        controle_point("30 m : ballon à la tête de A10", c["point"], (65.28, 0.0))
        controle("30 m : hauteur du ballon à la tête (m)", c["h"], 2.6, 0.01, 2)
        controle_vrai("30 m : à 65,28 m du but de A, A10 est hors de sa zone de danger : il remet (R86)", not en_zone_de_danger("A", c["point"]))
        noter("S35, 30 m : à la tête, A10 est en %s (il a avancé de %s m), à %s m du ballon ; B4 est en %s"
              % (D.ecrire(D.ou(a10)), fr(D.dist(D.ou(a10), D.jr(70.0, 0.0)), 2), fr(c["ecart"], 2), D.ecrire(D.ou(b4))))
    noter("S35, 30 m, avec R108 et R109 : %s (point de tête de A10 : %s ; de B4 : %s)"
          % (dire_le_contact(c), dire_un_point(tete_a), dire_un_point(tete_b)))

    # ---- Gardien, A10 et B4.
    gardien = D.jr(103.0, 0.0)
    vol, a10, b4, adversaire, tete_a, tete_b, temps, c, _temps_b4, _depart_b4 = jouer(57.5, 102.5, (100.0, 1.0), (100.0, -1.0), gardien=gardien)
    print("   Gardien en (103 ; 0), chute en (102,5 ; 0), A10 en (100 ; 1), B4 en (100 ; −1) :")
    print("     point de tête de A10 : %s ; de B4 : %s" % (dire_un_point(tete_a), dire_un_point(tete_b)))
    print("     " + dire_le_contact(c))
    controle_vrai("gardien, A10 et B4 : le duel a lieu avant la prise du gardien", c["quoi"] == "duel")
    if c["quoi"] == "duel":
        controle_point("gardien, A10 et B4 : point du duel", c["point"], (99.67, 0.0))
        controle("gardien, A10 et B4 : hauteur du ballon au duel (m)", c["h"], 2.6, 0.01, 2)
        controle("gardien, A10 et B4 : distance du gardien au ballon au duel (m)", D.dist(gardien, c["point"]), 3.33, 0.005, 2)
        controle_vrai("gardien, A10 et B4 : B4 vainqueur dégage (zone de danger de B)", en_zone_de_danger("B", c["point"]))
        noter("S35, gardien, A10 et B4, avec R108 : %s ; le gardien est alors à %s m du ballon (avant R108 : duel en (101 ; 0) à 1,42 m, "
              "gardien à 2,00 m) ; B4 vainqueur %s"
              % (dire_le_contact(c), fr(D.dist(gardien, c["point"]), 2),
                 "dégage (zone de danger de B)" if en_zone_de_danger("B", c["point"]) else "remet"))


# ---------------------------------------------------------------------------------------- R113 : S59

def angle_du_but(p):
    """R40 : l'angle, en degrés, sous lequel on voit le but de B entre ses deux poteaux."""
    but = D.BUT["B"]
    a = (but[0] - p[0], -DEMI_BUT - p[1])
    b = (but[0] - p[0], DEMI_BUT - p[1])
    na, nb = math.hypot(a[0], a[1]), math.hypot(b[0], b[1])
    if na == 0.0 or nb == 0.0:
        return 180.0
    return math.degrees(math.acos(borner((a[0] * b[0] + a[1] * b[1]) / (na * nb), -1.0, 1.0)))


def dans_le_triangle(p, a, b, c):
    """Bords compris, comme DansLeTriangle de LePorteurDecide.cs."""
    d1 = (p[0] - b[0]) * (a[1] - b[1]) - (a[0] - b[0]) * (p[1] - b[1])
    d2 = (p[0] - c[0]) * (b[1] - c[1]) - (b[0] - c[0]) * (p[1] - c[1])
    d3 = (p[0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (p[1] - a[1])
    negatif = d1 < 0.0 or d2 < 0.0 or d3 < 0.0
    positif = d1 > 0.0 or d2 > 0.0 or d3 > 0.0
    return not (negatif and positif)


def tir_estime(p_por, adversaires, cran_loin=3, attribut=50, cran_role=3):
    """R40, R41 et le p0 de R113 (d). Rend un dictionnaire : dbut, theta, pression, fc, p0, p, note."""
    but = D.BUT["B"]
    dbut = D.dist(p_por, but)
    k = R["tir.perte_par_metre"] * (1.0 - D.s(cran_loin) * R["tir.part_tirs_de_loin"])
    theta = min(angle_du_but(p_por), R["tir.angle_plein"])
    pi = D.pression(p_por, adversaires)
    poteaux = ((but[0], -DEMI_BUT), (but[0], DEMI_BUT))
    dedans = sum(1 for a in adversaires if dans_le_triangle(a, p_por, poteaux[0], poteaux[1]))
    fc = min(1.0, dedans / float(R["tir.cone_plein"]))
    p0 = (R["tir.reussite_base"] - k * dbut - R["tir.perte_angle"] * (1.0 - theta / R["tir.angle_plein"])
          + R["tir.gain_technique"] * (D.n(attribut) - 0.5))
    p = D.borner_p(p0 - R["tir.perte_pression"] * pi - R["tir.perte_cone"] * fc)
    note = R["tir.valeur"] * p - R["tir.cout_echec"] * (1.0 - p) + D.s(cran_role) * R["tir.bonus_role"]
    return {"dbut": dbut, "theta": theta, "pression": pi, "dedans": dedans, "fc": fc, "p0": p0, "p": p, "note": note}


def conditions_r113(p_por, partenaires, adversaires, cran_loin=3, attribut=50):
    """R113 : les quatre conditions, sur l'état du pas. « partenaires » : [(numéro, position)]. Rend un dictionnaire."""
    but = D.BUT["B"]
    t = tir_estime(p_por, adversaires, cran_loin, attribut)
    evalue = t["dbut"] <= R["tir.distance_max"]
    a = t["pression"] == 0.0
    vers_le_but = D.vers(p_por, but, R["conduite.distance"])
    f_d = 0.0
    if adversaires:
        plus_proche = min(D.proche_sur_segment(x, p_por, vers_le_but)[1] for x in adversaires)
        f_d = borner(1.0 - plus_proche / R["conduite.espace_libre"], 0.0, 1.0)
    b = f_d > 0.0
    portee = R["vision.portee_plancher"] + D.n(50) * R["vision.portee_etendue"]
    ouvertes = []
    for numero, d_point in partenaires:
        if not D.dist(p_por, d_point) < portee or not D.dist(d_point, but) < t["dbut"]:
            continue
        f = max([passeur_ligne.fermeture_nouvelle(p_por, d_point, d_point, x, arrivee=R["passe.vitesse_arrivee"],
                                                  marge=R["passe.marge_ligne"])[0] for x in adversaires] + [0.0])
        if f == 0.0:
            ouvertes.append(numero)
    c = not ouvertes
    d = t["p0"] > R["bornes.probabilite_min"]
    return {"evalue": evalue, "a": a, "b": b, "c": c, "d": d, "tire": evalue and a and b and c and d,
            "pression": t["pression"], "f_d": f_d, "ouvertes": ouvertes, "p0": t["p0"], "tir": t}


def dire_les_conditions(c):
    return ("(a) pression %s : %s ; (b) fD %s : %s ; (c) passes ouvertes vers l'avant %s : %s ; (d) p0 %s : %s ; tir de repli : %s"
            % (fr(c["pression"], 2), "vraie" if c["a"] else "FAUSSE", fr(c["f_d"], 2), "vraie" if c["b"] else "FAUSSE",
               ", ".join("A%d" % n for n in c["ouvertes"]) or "aucune", "vraie" if c["c"] else "FAUSSE",
               fr(c["p0"], 3), "vraie" if c["d"] else "FAUSSE", "OUI" if c["tire"] else "non"))


def toutes_les_options(p_por, partenaires, adversaires, cran_loin=3):
    """Les options sans bruit dans l'ordre de R32, tir compris (placé après les passes). Rend (liste, fiche du tir)."""
    options, _non, _pi = D.options_du_porteur(p_por, partenaires, adversaires, t=int(R["controle.delai"]))
    t = tir_estime(p_por, adversaires, cran_loin)
    rang = len(options)
    for i, o in enumerate(options):
        if not o[0].startswith("passe"):
            rang = i
            break
    if t["dbut"] <= R["tir.distance_max"]:
        options = options[:rang] + [("tir", t["note"], D.BUT["B"])] + options[rang:]
    return options, t


def note_de(options, nom):
    for o in options:
        if o[0] == nom:
            return o[1]
    return None


def plus_grande_distance(cran_loin, attribut):
    """La plus grande distance au but, dans l'axe, d'où p0 dépasse bornes.probabilite_min (au centimètre)."""
    for centimetres in range(int(R["tir.distance_max"] * 100), 0, -1):
        d = centimetres / 100.0
        if tir_estime((D.BUT["B"][0] - d, 0.0), [], cran_loin, attribut)["p0"] > R["bornes.probabilite_min"]:
            return d
    return 0.0


def partie_s59():
    print()
    print("4. S59 « tir-de-repli » (R113) : A8 en (85 ; 0), ballon aux pieds au pas 0 ; A6 posté en (80 ; 12) ; B6 figé en (92 ; 0) ;")
    print("   B4 et B5 figés en (97,53 ; −0,85) et (97,53 ; 0,85) ; gardien provisoire de B. Décision de A8 au pas %d."
          % int(R["controle.delai"]))
    a8 = D.jr(85.0, 0.0)
    a6 = [(6, D.jr(80.0, 12.0))]
    b6, b4, b5 = D.jr(92.0, 0.0), D.jr(97.53, -0.85), D.jr(97.53, 0.85)
    adversaires = [b6, b4, b5]
    but = D.BUT["B"]

    print("   Pourquoi le moteur ne tire pas de loin : porteur à 20 m, dans l'axe, libre, personne devant lui")
    libre = tir_estime(a8, [])
    controle("20 m, libre : réussite estimée du tir", libre["p"], 0.107, 0.001)
    controle("20 m, libre : note du tir", libre["note"], 0.063, 0.001)

    options, t = toutes_les_options(a8, a6, adversaires)
    for nom, note, _d in options:
        print("     %-32s %s" % (nom, fr(note, 4)))
    controle("S59 : premier pas de décision de A8", int(R["controle.delai"]), 2)
    controle("S59 : distance au but (m)", t["dbut"], 20.0, 1e-9, 1)
    controle("S59 : défenseurs dans le triangle ballon-poteaux", t["dedans"], 3)
    controle("S59 : réussite estimée du tir (plancher)", t["p"], 0.05, 1e-9, 2)
    controle("S59 : note du tir", note_de(options, "tir"), 0.0025, 0.00006, 4)
    controle("S59 : note de la conduite vers le but", note_de(options, "conduite vers le but"), 0.1497, 0.00006, 4)
    controle("S59 : note de la conduite vers les v positifs", note_de(options, "conduite vers les v positifs"), 0.1968, 0.00006, 4)
    controle("S59 : note de la conduite vers les v négatifs", note_de(options, "conduite vers les v négatifs"), 0.1968, 0.00006, 4)
    controle("S59 : note de la temporisation", note_de(options, "temporisation"), 0.1821, 0.00006, 4)
    controle("S59 : note de la passe en retrait vers A6", note_de(options, "passe au sol vers A6"), 0.1352, 0.00006, 4)
    controle("S59 : distance de A6 au but (m)", D.dist(a6[0][1], but), 27.7, 0.05, 1)

    c = conditions_r113(a8, a6, adversaires)
    print("   " + dire_les_conditions(c))
    controle("S59 : (a) pression sur A8 (B6 à 7 m)", c["pression"], 0.0, 1e-12, 2)
    controle("S59 : (b) fermeture fD de la conduite vers le but", c["f_d"], 0.5, 1e-9, 2)
    controle_vrai("S59 : (c) aucune passe ouverte vers un partenaire plus près du but", c["c"])
    controle("S59 : (d) p0", c["p0"], 0.107, 0.001)
    controle_vrai("S59 : les quatre conditions sont vraies : tir de repli au pas 2 (repli : oui)", c["tire"])
    sans_regle = D.meilleure(options)
    controle_vrai("variante sans-regle : A8 conduit sur le côté (retenu : %s)" % sans_regle[0], sans_regle[0].startswith("conduite vers les v"))
    positifs, negatifs = note_de(options, "conduite vers les v positifs"), note_de(options, "conduite vers les v négatifs")
    if positifs is not None and negatifs is not None:
        print("     les deux conduites de côté : écart de note %.2e (à égalité, R49 retient la première : vers les v positifs ;"
              " un écart d'arrondi peut retenir l'autre : à fixer par un test du code, pas par ce programme)" % (positifs - negatifs))

    # ---- Le tir (R42, R54 à R56, R69), sans erreur de frappe.
    gardien = D.vers(but, a8, R["gardien_provisoire.avancee"])
    droite, gauche = (but[0], 0.0 - DEMI_BUT), (but[0], DEMI_BUT)            # poteau de droite : v = +3,66, donc y = −3,66
    controle_vrai("S59 : le gardien, en %s, est à égale distance des deux poteaux : poteau de droite (R42)" % D.ecrire(gardien),
                  abs(D.dist(gardien, droite) - D.dist(gardien, gauche)) <= 1e-9)
    vise = (but[0], 0.0 - (DEMI_BUT - R["tir.marge_poteau"]))
    print("     vise_but : [%s ; %s]" % (fr(vise[1], 2), fr(R["tir.hauteur_visee"], 2)))
    controle("S59 : vise_but, y", vise[1], -2.66, 1e-9, 2)
    au_sol = D.dist(a8, vise)
    ecarts = [passeur_ligne.dseg(x, a8, vise) for x in adversaires]
    controle("S59 : distance du tir à B6 (m)", ecarts[0], 0.92, 0.005, 2)
    controle("S59 : distance du tir à B5 (m)", ecarts[2], 0.81, 0.005, 2)
    print("     distance du tir à B4 : %s m" % fr(ecarts[1], 2))
    controle_vrai("S59 : aucun contre (tous à plus de tir.rayon_contre, %s m)" % fr(R["tir.rayon_contre"], 1),
                  min(ecarts) > R["tir.rayon_contre"])
    vol = math.hypot(au_sol, R["tir.hauteur_visee"]) / D.vitesse_du_tir()
    controle("S59 : durée du vol du tir (s)", vol, 0.88, 0.005, 2)
    portee = R["gardien_provisoire.portee"] + R["gardien_provisoire.vitesse_plongeon"] * max(0.0, vol - R["gardien_provisoire.reaction"])
    controle("S59 : portée du gardien (m)", portee, 3.3, 0.05, 1)
    cadre = abs(vise[1]) < DEMI_BUT and R["tir.hauteur_visee"] < D.HAUTEUR_DU_BUT
    controle_vrai("S59 : tir cadré, et l'écart de %s m au gardien est dans sa portée : arrêt" % fr(abs(vise[1] - gardien[1]), 2),
                  cadre and abs(vise[1] - gardien[1]) <= portee)

    # ---- Variantes et tests de sens.
    print("   Variante « axe-ouvert » (sans B6) :")
    ouvert = [b4, b5]
    options_o, _t = toutes_les_options(a8, a6, ouvert)
    c_o = conditions_r113(a8, a6, ouvert)
    print("   " + dire_les_conditions(c_o))
    controle("variante axe-ouvert : note de la conduite vers le but", note_de(options_o, "conduite vers le but"), 0.2056, 0.00006, 4)
    controle_vrai("variante axe-ouvert : (b) est fausse, aucun tir de repli", not c_o["b"] and not c_o["tire"])
    controle_vrai("variante axe-ouvert : A8 avance (retenu : %s)" % D.meilleure(options_o)[0], D.meilleure(options_o)[0] == "conduite vers le but")

    print("   Variante « cran-1 » (dernier_tiers.tirs_de_loin au cran 1) :")
    c_1 = conditions_r113(a8, a6, adversaires, cran_loin=1)
    print("   " + dire_les_conditions(c_1))
    controle("variante cran-1 : p0", c_1["p0"], -0.053, 0.001)
    controle_vrai("variante cran-1 : (d) est fausse, aucun tir", not c_1["d"] and not c_1["tire"])

    print("   Test de sens 3, chaque condition seule :")
    presse = conditions_r113(a8, a6, [D.jr(88.0, 0.0), b4, b5])
    controle_vrai("B6 rapproché à 3 m, en (88 ; 0) : pression %s, (a) fausse, aucun tir" % fr(presse["pression"], 2),
                  not presse["a"] and not presse["tire"])
    devant = conditions_r113(a8, a6 + [(9, D.jr(95.0, 10.0))], adversaires)
    print("   un partenaire A9 devant, en (95 ; 10) : " + dire_les_conditions(devant))
    controle_vrai("un partenaire devant, à ligne ouverte : (c) fausse, aucun tir", not devant["c"] and not devant["tire"])
    s18 = conditions_r113(a8, [], [])
    controle_vrai("S18 (aucun adversaire de champ) : (b) fausse, aucun tir de repli : S18 ne change pas", not s18["b"] and not s18["tire"])

    print("   Jusqu'où (dans l'axe, p0 au-dessus de %s) :" % fr(R["bornes.probabilite_min"], 2))
    limites = {}
    for nom, cran, attribut, ecrit in (("cran 3, tir 50", 3, 50, 22.0), ("cran 5, tir 50", 5, 50, 31.0),
                                        ("cran 1, tir 50", 1, 50, 17.0), ("cran 3, tir 100", 3, 100, 25.0)):
        limites[nom] = plus_grande_distance(cran, attribut)
        controle("%s : plus grande distance du tir de repli (écrit : « environ %s m ») (m)" % (nom, fr(ecrit, 0)), limites[nom], ecrit, 1.0, 2)
    controle_vrai("test de sens 4 : cette distance ne baisse jamais quand le cran de tirs_de_loin monte (1, 3, 5)",
                  limites["cran 1, tir 50"] <= limites["cran 3, tir 50"] <= limites["cran 5, tir 50"])
    controle("p0 à 21,9 m, cran 3", tir_estime((but[0] - 21.9, 0.0), [])["p0"], 0.052, 0.001)
    controle("p0 à 22 m, cran 3", tir_estime((but[0] - 22.0, 0.0), [])["p0"], 0.049, 0.001)
    noter("R113, distances limites dans l'axe : %s" % " ; ".join("%s : %s m" % (nom, fr(d, 2)) for nom, d in limites.items()))
    surface = 16.5
    noter("R113 : au cran 1 la limite (%s m) est %s la surface (16,5 m)"
          % (fr(limites["cran 1, tir 50"], 2), "hors de" if limites["cran 1, tir 50"] > surface else "dans"))


# ---------------------------------------------------------------------------------------- le programme

def main():
    print("COMPENSER, JEU DE TÊTE, TIR DE LOIN (R106 à R113), pas par pas de 0,1 s. Premier pas joué : le pas 1.")
    print()
    print("0. course.py et passeur_ligne.py ont-ils les valeurs du fichier de réglages ?")
    differents = [nom for nom in course.REGLAGES if course.REGLAGES[nom] != R[nom]]
    controle_vrai("course.py : mêmes valeurs que agents.json%s" % ("" if not differents else " (différentes : %s)" % ", ".join(differents)),
                  not differents)
    for nom in course.REGLAGES:
        course.REGLAGES[nom] = R[nom]
    D.controler_passeur_ligne()
    if AXE.ABSENTS:
        print("   Valeurs axe.* absentes de agents.json, prises au tableau de la spécification : " + ", ".join(sorted(AXE.ABSENTS)))
    print("   axe.distance_danger %s m ; axe.marge_entree %s m ; axe.distance_couverture %s m"
          % (fr(AXE.R["axe.distance_danger"], 1), fr(AXE.R["axe.marge_entree"], 1), fr(AXE.R["axe.distance_couverture"], 1)))

    partie_s57()
    partie_s62()
    partie_s58()
    partie_s35()
    partie_s59()

    print()
    if course.ECARTS == 0:
        print("VALEURS À REPORTER dans specs/moteur-de-match/01-etapes-1-2.md (lignes S35, S57, S58, S59 du tableau des situations) :")
    else:
        print("VALEURS CALCULÉES (ne rien reporter avant d'avoir rendu les lignes ÉCART à design-tactique) :")
    for ligne in D.A_REPORTER:
        print("  - " + ligne)
    print()
    if course.ECARTS == 0:
        print("RÉSULTAT : aucun écart.")
    else:
        print("RÉSULTAT : %d ÉCART(S). Le programme fait foi, sauf erreur de programme : rendre les lignes ÉCART." % course.ECARTS)
    return 0 if course.ECARTS == 0 else 1


if __name__ == "__main__":
    sys.exit(main())
