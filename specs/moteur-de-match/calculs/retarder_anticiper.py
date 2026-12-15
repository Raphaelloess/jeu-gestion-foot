#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Retarder avant de tacler, revenir côté but, anticiper une passe (R102 à R105) : calcul pas par pas (0,1 s) des
valeurs attendues de specs/moteur-de-match/01-etapes-1-2.md pour les situations S53, S54, S55 et S56.

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/retarder_anticiper.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise defense.py (R75, R76, R80 à R83, R32 à R47),
course.py (R8), ballon.py (fourchettes), passeur_ligne.py (trajectoire prévue et durée de course de la tâche 2.2f)
et course_sol.py (variante 2.1e de R57 : « là en attaque », n_attente, attendre ou attaquer).

D'où viennent les valeurs : jeu/donnees/reglages/agents.json. Les valeurs retard.distance_couverture, retour.marge,
lecture.ecart_evident, lecture.bruit, lecture.chance_intuition : celles du fichier si elles y sont, sinon les valeurs
de départ du tableau des valeurs (8 m ; 2 m ; 0,02 ; 0,02 ; 0,05).

Ce qu'on doit voir : en dernière ligne « RÉSULTAT : aucun écart », ou la liste des lignes ÉCART à rendre à
design-tactique. Trois sortes de lignes :
- CONFORME / ÉCART : un nombre écrit dans la spécification (lignes S53 à S56 du tableau des situations, bloc
  « Correction du 2026-12-14 », tests de sens sous R105), comparé à ce que le programme calcule ;
- À REPORTER : ce que personne ne pouvait calculer à la main (courses, contacts, relectures) ;
- les tableaux « pas | B5 | A10 | A7 | ballon » de chaque scène jouée.

ÉTAT AU 2026-12-15, TOUR 2, À LIRE : retouché par design-technique (aucun outil pour exécuter un programme) après la
« Correction du tour 2 » (sous R38). CETTE VERSION N'A JAMAIS ÉTÉ LANCÉE. Ce qui change :
- « correction du 15 » : le retard de 2.2f et le retard à la coupe se lisent aux POINTS LUS au centième
  (passeur_ligne.points_lus, un seul calcul ; fonction points_du_retard ici) ; W et C restent sur les Q_k ;
- B5 n'est candidat que si son point de coupe C existe (correction seulement ; la règle codée n'a pas cette condition) ;
- attendus de la correction refaits À LA MAIN (pas de 0,01 s) : S55 0,536 s, `derriere` 0,990 s, S56 0,1625 s,
  f 0,458, passe 0,0233, `fort` 0,0280, chance 0,0015, `s56-part` lue 0,0433. La « règle codée » ne change pas.
Texte du tour 1 :
ÉTAT AU 2026-12-15, À LIRE : retouché par design-technique (aucun outil pour exécuter un programme) après la
« Correction du 2026-12-15 » de 2.2f (sous R38) et S56 reposée (points 98 et 99). CETTE VERSION N'A JAMAIS ÉTÉ LANCÉE.
Ce qui change le 15 :
- le retard de 2.2f (notes de A7) se lit jusqu'à la rencontre W, « dans ses jambes » sur [ballon, W], et la note de la
  passe porte le terme de réception (passeur_ligne.py, réglages JUSQU_A_D et TERME_DE_RECEPTION ; defense.py) ; le
  retard de 2.2f et le retard à la coupe deviennent le même nombre, contrôlé ;
- chaque calcul de S55 et S56 est fait deux fois : « règle codée » (2.2f du 13, sans terme : premier commit, S56
  d'abord) et « correction du 15 » (second commit) ;
- S56 aux places du centimètre (54 ; 1,46), `fort` (54 ; 1,99), test 4 (54 ; 1,68), et la variante `s56-part`
  (tirages de lecture imposés : U de la passe 0,999, autres U_o 0, U_i 0,999).
Ce qui suit, jusqu'à « Les comptes de graines », est le texte du 2026-12-14.
ÉTAT AU 2026-12-14 : CETTE VERSION-LÀ N'AVAIT JAMAIS ÉTÉ LANCÉE. Les parties 0, 1 (S53) et 2 (S54) sont celles du 2026-12-13, lancées par le CEO
sans écart (retarder_anticiper-sortie.txt) et recopiées sans retouche. Les parties 3 (S55) et 4 (S56) sont REFAITES
après la correction de R104 du 2026-12-14 (« on coupe devant le receveur, avant sa rencontre avec le ballon ») :
- la rencontre W du receveur, le retard à la coupe, le point de coupe C (toujours en amont de W) ;
- les places à retard égal du test de sens 4 ;
- les scènes jouées pas par pas APRÈS le départ, avec R57 (variante 2.1e : point d'accès lancé, attendre ou
  attaquer, point gardé), la tâche 2.2h (le receveur visé part au pas qui suit la frappe), le filtre « avant le
  receveur », R58 (contact sur le segment du ballon), R78 (marquage) et une relecture avant chaque décision de A7.
Les nombres « écrits » de S55 et S56 sont ceux que design-tactique a faits À LA MAIN le 14 : des lignes ÉCART au
centimètre ou au pas près sont probables (voir le rapport de design-technique du 14, ligne « ÉCARTS ATTENDUS »).
Si le programme s'arrête sur une erreur Python, rendre le message à design-technique. En cas d'ÉCART, le programme
fait foi, sauf erreur de programme.

Les comptes de graines, dits tels quels. Le programme ne rejoue PAS le hasard du moteur (flux « decision » de
Hasard.cs) : il calcule la CHANCE exacte que B5 parte à un pas de lecture (intégrale sur le bruit de lecture de R104,
toutes les options du porteur comptées), la contrôle par 200 000 tirages du hasard de Python (graine fixe : même
sortie à chaque lancement), puis donne le nombre attendu sur 20 ou 100 graines et la fourchette où l'on tombe 96 fois
sur 100. Les graines réelles du moteur donneront un nombre dans cette fourchette, pas ce nombre exact.

Les lectures que ce programme suppose :
- R102 : (a) et (b) se lisent sur le u de l'équipe qui défend ; un partenaire au même u que le porteur n'est pas
  « côté but » ;
- R103 : la marge se retire du u du ballon dans le repère de l'équipe qui défend ;
- R104, rencontre W (2026-12-14) : la FORMULE de R57 (départ arrêté, sans réaction, distance moins controle.rayon),
  premier point Q_k où le receveur est à temps, à défaut l'arrivée ; ce n'est pas la recherche « lancée » de la
  variante 2.1e, que la Physique fait après la frappe (les deux sont affichées côte à côte) ;
- R104, retard à la coupe : le plus petit, sur les seuls points Q_k d'abscisse strictement inférieure à celle de W,
  de (réaction + course) − temps du ballon ; ni l'arrivée, ni la clause « à l'arrivée, le receveur » ;
- R104, retard de 2.2f : il sert aux NOTES du porteur ; jusqu'à D dans la règle codée, jusqu'à W depuis le 15 ;
- R104, point de coupe C : premier point en amont de W où la course de J, départ arrêté, sans réaction, sur la
  distance moins controle.rayon, est au plus le temps du ballon ;
- le ballon frappé au pas F est au point Q_k à la fin du pas F + k − 1 (il roule dès le pas de la frappe) ; R57
  lit l'état du pas : le receveur visé et le défenseur qui a anticipé juste courent à partir du pas F + 1, un
  autre adversaire à partir du pas F + N (N : ses pas de réaction) ;
- R58 : contact si la position de fin de pas du joueur est à controle.rayon ou moins du segment parcouru par le
  ballon pendant le pas (controle.rayon_surpris tant que sa réaction n'est pas écoulée) ; si deux joueurs le peuvent,
  celui que le ballon rencontre en premier ;
- R78 : la position visée de B5 est sa place de départ ; il marque l'adversaire de champ, autre que le porteur, le
  plus proche de cette place s'il est à marquage.rayon ou moins ; allure de R28 (0,7 au cran 3).

Limites, dites telles quelles :
- aucune erreur de frappe (passe.erreur_angle, passe.erreur_vitesse) : le ballon suit la trajectoire prévue. Le moteur, lui, tire une erreur : le pas du
  contact peut différer d'un pas (le programme rejoue la scène avec un ballon un peu plus lent ou plus rapide pour
  le montrer) ;
- aucun bruit sur le choix de A7 : il prend sa meilleure note (vrai dans S56, où A7 a 100 de qualite_decision ; dans
  S55 son bruit ne renverse pas l'avance de la passe au pas 2) ;
- la conduite de A7 : course vers le point D de sa conduite, allure 1, vitesse maximale × conduite.part_vitesse,
  même accélération ; le ballon reste à ses pieds ;
- A10 reste à sa place tant que R57 ne l'envoie pas ; personne d'autre sur le terrain ;
- la scène s'arrête au premier contact (le contrôle, R59, n'est pas tiré), ou dès que A7, balle au pied, entre dans
  le rayon de sortie de B5 (R75 le désignerait : non joué ici) ;
- le filet « en retard » de la variante 2.1e n'est pas rejoué ;
- dans S53 et S54 le porteur est figé : rien n'est tiré. Attributs à 50 et curseurs au cran 3, sauf écart écrit.

Repère : celui du journal pour les calculs (x = u − 52,5 ; y = −v) ; les positions sont affichées dans le repère de A.
"""

import math
import os
import random
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, ICI)
import course  # noqa: E402
import passeur_ligne  # noqa: E402
import defense as D  # noqa: E402  (lit agents.json à l'import ; son main() n'est pas lancé)
import course_sol  # noqa: E402  (variante 2.1e ; son main() n'est pas lancé)

R = D.R
DT = course.DT
fr = course.fr
borner = course.borner
controle = course.controle
controle_vrai = course.controle_vrai
noter = D.noter

# Les cinq valeurs nouvelles : celles du fichier si elles y sont, sinon les valeurs de départ de la spécification.
COUVERTURE = R.get("retard.distance_couverture", 8.0)
MARGE_RETOUR = R.get("retour.marge", 2.0)
ECART_EVIDENT = R.get("lecture.ecart_evident", 0.02)
BRUIT_LECTURE = R.get("lecture.bruit", 0.02)
CHANCE_INTUITION = R.get("lecture.chance_intuition", 0.05)

RAYON = R["controle.rayon"]
ARRIVEE = R["passe.vitesse_arrivee"]
ACCELERATION_50 = R["deplacement.acceleration_plancher"] + 0.5 * R["deplacement.acceleration_etendue"]
VITESSE_50 = R["deplacement.vitesse_plancher"] + 0.5 * R["deplacement.vitesse_etendue"]
PASSE = "passe au sol vers A10"


# ---------------------------------------------------------------------------------------- outils

def u_de(equipe, p):
    """Le u d'un point dans le repère de l'équipe « equipe » (son propre but en u = 0). A a le sens +1."""
    return p[0] + 52.5 if equipe == "A" else 52.5 - p[0]


def duree(metres):
    """Durée de course départ arrêté, attributs à 50 (R57, la même que DureeDeCourse dans le moteur)."""
    return passeur_ligne.duree_de_course(metres, ACCELERATION_50, VITESSE_50)


def acces(position, point, reaction):
    """Temps d'accès de R57 : réaction, puis course sur la distance moins controle.rayon."""
    return reaction + duree(max(0.0, D.dist(position, point) - RAYON))


# ---------------------------------------------------------------------------------------- R102

def r102(equipe, p_por, partenaires):
    """
    R102. « partenaires » : positions réelles des joueurs de champ de l'équipe, autres que le défenseur désigné,
    non éliminés. Rend (le tacle est permis, pourquoi).
    """
    cote_but = [x for x in partenaires if u_de(equipe, x) < u_de(equipe, p_por)]
    if not cote_but:
        return True, "dernier"
    if any(D.dist(x, p_por) <= COUVERTURE for x in cote_but):
        return True, "couvert"
    return False, "retarde"


def poursuite_r102(d, porteur, duree_en_pas, partenaires, cran_bloc=3):
    """
    La même boucle que defense.poursuite (R75, R76, R80, R8 ; le défenseur lit le porteur du pas même), avec la
    condition de R102 ajoutée au test de R80. Rend : options (une par désignation), r80_seule (le premier pas où R80
    seule ferait tacler), tacle (le geste réellement tenté, ou None), retards (nombre de pas où R80 dit oui et R102
    dit non), lignes (pas, distance au porteur, vitesse du défenseur, motif).
    Tour 4 (point de fond (c)) : à tout pas où le défenseur désigné n'est ni couvert ni dernier, à toute distance,
    sa cible est le point de cadrage et son motif « cadrage », quelle que soit son option ; sinon, la cible de son option.
    """
    a_majuscule = D.agressivite(d.agressivite_duel, cran_bloc)
    seuil = D.seuil_de_tacle(a_majuscule)
    rayon = D.rayon_de_sortie(d.effort_pressing)
    periode = int(R["defense.periode"])
    option, x, derniere = None, None, None
    r = {"options": [], "r80_seule": None, "tacle": None, "retards": 0, "lignes": [], "seuil": seuil}
    for k in range(1, duree_en_pas + 1):
        p_vu, v_vu = porteur.a(k)
        if derniere is None or k - derniere >= periode:
            derniere = k
            if D.dist(D.ou(d), p_vu) <= rayon:
                option, notes, x = D.notes_du_defenseur(d, p_vu, porteur.equipe, ())
            else:
                option, notes, x = None, {}, None
            r["options"].append((k, option, notes))
        if option is not None:
            permis, pourquoi = r102(d.equipe, p_vu, partenaires)
            ecart_vu = D.dist(D.ou(d), p_vu)
            if ecart_vu <= R["tacle.distance"]:
                pdef, a, e = D.chance_du_defenseur(D.ou(d), (d.vx, d.vy), d.tacle, p_vu, v_vu, porteur.dribble, porteur.equipe)
                if pdef >= seuil:
                    t = {"pas": k, "ecart": ecart_vu, "vitesse": D.rapidite(d), "pdef": pdef, "a": a, "e": e,
                         "faute": D.chance_de_faute(a, a_majuscule), "lieu": p_vu}
                    if r["r80_seule"] is None:
                        r["r80_seule"] = t
                    if permis:
                        t["pourquoi"] = pourquoi
                        r["tacle"] = t
                        return r
                    r["retards"] += 1
            motif = option if permis else "cadrage"                             # tour 4 : il retarde au point de cadrage
            course.pas_nouveau(d, D.cible_du_defenseur(d, motif, p_vu, x), 1.0, 105.0, 68.0)
        else:
            motif = "placement"
            course.pas_nouveau(d, d.poste, R["placement.allure_base"], 105.0, 68.0)
        r["lignes"].append((k, D.dist(D.ou(d), porteur.a(k)[0]), D.rapidite(d), motif))
    return r


# ---------------------------------------------------------------------------------------- R104 : retard, notes, lecture

_FERMETURE = passeur_ligne.fermeture_nouvelle        # l'original, gardé : notes_sans_bruit le remplace un moment
INF = float("inf")


def regle(codee):
    """
    Choisit la lecture du passeur pour tout ce qui suit : « codee » vrai : 2.2f du 13, telle qu'elle est codée (points
    jusqu'à D, arrivée et clause, « dans ses jambes » sur [ballon, D], pas de terme de réception) ; faux : la correction
    du 2026-12-15 (jusqu'à W, terme de réception du point 98). Rend un texte pour les titres.
    """
    passeur_ligne.JUSQU_A_D = bool(codee)
    passeur_ligne.TERME_DE_RECEPTION = not codee
    return "règle codée" if codee else "correction du 15"


def retard(porteur, d_point, receveur, adversaire, reaction):
    """
    Le retard e de 2.2f, avec la réaction donnée, selon la lecture choisie par regle(). None si l'adversaire est « dans
    ses jambes » ; +∞ s'il n'y a aucun point avant la rencontre (correction du 15). Le calcul est celui de
    passeur_ligne.py (un seul exemplaire, comme dans le moteur).
    """
    _f, e, _ou = _FERMETURE(porteur, d_point, receveur, adversaire, arrivee=ARRIVEE, marge=R["passe.marge_ligne"],
                            reaction=reaction)
    return e


def ecrire_retard(e):
    if e is None:
        return "dans ses jambes"
    if e == INF:
        return "aucun point avant la rencontre"
    return fr(e, 3) + " s"


def meilleur_point(porteur, d_point, adversaire, reaction):
    """Le point Q_k où le retard de 2.2f est le plus petit (hors arrivée). Rend (retard, k, temps du ballon, point)."""
    points, _arrivee, _w0 = passeur_ligne.trajectoire(porteur, d_point, ARRIVEE)
    return min(((acces(adversaire, q, reaction) - t, k, t, q) for k, (t, q) in enumerate(points, start=1)),
               key=lambda x: x[0])


def rencontre(porteur, d_point, receveur):
    """
    R104, « La rencontre » (2026-12-14) : sur la trajectoire prévue de 2.2f, le premier point Q_k où la durée de
    course du receveur, départ arrêté, sans réaction, sur la distance moins controle.rayon, est au plus le temps du
    ballon ; à défaut l'arrivée. Rend (k ou None si c'est l'arrivée, temps du ballon, point, abscisse sur la
    trajectoire, course du receveur).
    """
    points, (t_d, arrivee), _w0 = passeur_ligne.trajectoire(porteur, d_point, ARRIVEE)
    for k, (t, q) in enumerate(points, start=1):
        c = duree(max(0.0, D.dist(receveur, q) - RAYON))
        if c <= t:
            return k, t, q, D.dist(porteur, q), c
    return None, t_d, arrivee, D.dist(porteur, arrivee), duree(max(0.0, D.dist(receveur, arrivee) - RAYON))


def points_de_coupe(porteur, d_point, receveur):
    """Les points de coupe possibles : les Q_k d'abscisse strictement inférieure à celle de la rencontre. Liste de (k, t, q)."""
    points, _arrivee, _w0 = passeur_ligne.trajectoire(porteur, d_point, ARRIVEE)
    abscisse_w = rencontre(porteur, d_point, receveur)[3]
    return [(k, t, q) for k, (t, q) in enumerate(points, start=1) if D.dist(porteur, q) < abscisse_w]


def points_du_retard(porteur, d_point, receveur):
    """
    Les points où se lit le retard à la coupe : règle codée, les Q_k d'abscisse strictement inférieure à celle de la
    rencontre ; correction du 15, tour 2 (sous R38, « Correction du tour 2 ») : les POINTS LUS au centième de
    passeur_ligne.points_lus, même borne (un seul calcul avec le retard de 2.2f). Liste de (k, t, q).
    """
    if passeur_ligne.JUSQU_A_D:
        return points_de_coupe(porteur, d_point, receveur)
    abscisse_w = rencontre(porteur, d_point, receveur)[3]
    return [(k, t, q) for t, q, k, _tau, _est_q in passeur_ligne.points_lus(porteur, d_point, ARRIVEE)
            if D.dist(porteur, q) < abscisse_w]


def retard_a_la_coupe(porteur, d_point, receveur, adversaire, reaction):
    """
    R104, « Pour quel receveur J est candidat » (2026-12-14) : le plus petit, sur les seuls points de coupe possibles,
    de (réaction + course) − temps du ballon. Rend (retard, k du pas où il est atteint), ou (None, la raison) :
    « dans ses jambes », ou aucun point avant la rencontre. Depuis le tour 2 du 15 (correction), lu aux points lus.
    """
    # « Dans ses jambes » : sur [ballon, D] dans la règle codée, sur [ballon, W] depuis le 15 (un seul calcul avec 2.2f).
    fin = d_point if passeur_ligne.JUSQU_A_D else rencontre(porteur, d_point, receveur)[2]
    if passeur_ligne.dseg(adversaire, porteur, fin) <= R["controle.rayon_surpris"]:
        return None, "dans ses jambes"
    possibles = points_du_retard(porteur, d_point, receveur)
    if not possibles:
        return None, "aucun point avant la rencontre"
    e, ou = float("inf"), None
    for k, t, q in possibles:
        x = acces(adversaire, q, reaction) - t
        if x < e:
            e, ou = x, k
    return e, ou


def point_de_coupe_devant(porteur, d_point, receveur, position, avec_rayon=True):
    """
    R104, « Le départ » (2026-12-14) : le premier des points de coupe possibles où la durée de course de J, départ
    arrêté, sans réaction, est au plus le temps du ballon. Rend (k, temps du ballon, point, course), ou None.
    « avec_rayon » faux : l'autre lecture (course jusqu'au point même), affichée pour comparaison.
    """
    for k, t, q in points_de_coupe(porteur, d_point, receveur):
        c = duree(max(0.0, D.dist(position, q) - (RAYON if avec_rayon else 0.0)))
        if c <= t:
            return k, t, q, c
    return None


def notes_sans_bruit(p_por, partenaires, adversaires, reactions, t=1):
    """
    Les notes sans bruit du porteur (R32 à R47), par defense.options_du_porteur, où la fermeture d'une passe au sol
    se lit avec la réaction propre de chaque adversaire. « reactions » : une réaction par adversaire, même ordre.
    « t » : pas écoulés depuis que le porteur a le ballon (usure de la temporisation).
    Rend la liste (nom, note, D) dans l'ordre de R32.
    """
    table = {a: reactions[i] for i, a in enumerate(adversaires)}
    origine = passeur_ligne.fermeture_nouvelle

    def lue(porteur, d_point, receveur, adversaire, arrivee=None, marge=None, avec_receveur=True):
        e = retard(porteur, d_point, receveur, adversaire, table[adversaire])
        if e is None:
            return 1.0, None, "dans ses jambes"
        return borner(1.0 - e / marge, 0.0, 1.0), e, ""

    passeur_ligne.fermeture_nouvelle = lue
    try:
        options, _non, _pi = D.options_du_porteur(p_por, partenaires, adversaires, t=t)
    finally:
        passeur_ligne.fermeture_nouvelle = origine
    return options


def chance_de_partir(notes, i_passe, bruit):
    """
    R104, la lecture : chaque note est lue à ± « bruit » près (loi uniforme). Rend (chance « évidente », chance que
    la passe soit lue en tête, chance de partir = évidente + intuition × (en tête − évidente)).
    Intégrale sur le tirage de la passe ; pour chaque autre option, la chance qu'elle soit lue sous une valeur y est
    borner((y − note + bruit) / (2 × bruit), 0, 1).
    """
    autres = [nt for i, nt in enumerate(notes) if i != i_passe]
    if bruit <= 0.0:
        en_tete = all(notes[i_passe] > nt for i, nt in enumerate(notes) if i < i_passe) and \
            all(notes[i_passe] >= nt for i, nt in enumerate(notes) if i > i_passe)
        evidente = en_tete and notes[i_passe] - max(autres) >= ECART_EVIDENT
        p_tete, p_evidente = (1.0 if en_tete else 0.0), (1.0 if evidente else 0.0)
    else:
        tranches = 20000
        p_tete = p_evidente = 0.0
        for i in range(tranches):
            lue = notes[i_passe] + bruit * (2.0 * (i + 0.5) / tranches - 1.0)
            tete = evidente = 1.0
            for nt in autres:
                tete *= borner((lue - nt + bruit) / (2.0 * bruit), 0.0, 1.0)
                evidente *= borner((lue - ECART_EVIDENT - nt + bruit) / (2.0 * bruit), 0.0, 1.0)
            p_tete += tete
            p_evidente += evidente
        p_tete, p_evidente = p_tete / tranches, p_evidente / tranches
    return p_evidente, p_tete, p_evidente + CHANCE_INTUITION * (p_tete - p_evidente)


def part_tiree(notes, i_passe, bruit, tirages=200000, graine=20261213):
    """La même chance, par tirages (hasard de Python, graine fixe) : la règle de R104 jouée mot pour mot."""
    alea = random.Random(graine)
    departs = 0
    for _ in range(tirages):
        lues = [nt + (2.0 * alea.random() - 1.0) * bruit for nt in notes]        # un U_o par option, ordre de R32
        tete = 0
        for i in range(1, len(lues)):
            if lues[i] > lues[tete]:                                           # à égalité, la première de R32
                tete = i
        if tete != i_passe:
            continue
        avance = lues[i_passe] - max(l for i, l in enumerate(lues) if i != i_passe)
        if avance >= ECART_EVIDENT:
            departs += 1
        elif alea.random() < CHANCE_INTUITION:                                 # U_i, après les U_o
            departs += 1
    return departs / float(tirages)


def lecture_imposee(notes, i_passe, bruit, u_passe, u_autres, u_i):
    """
    Variante `s56-part` (point 99) : la lecture de R104 jouée avec des tirages imposés (U de la passe vers X, le même U
    pour toutes les autres options, U_i). Rend (cause « evidente », « intuition » ou « aucune », note lue de la passe,
    plus haute des autres notes lues, avance lue).
    """
    lues = [nt + (2.0 * (u_passe if i == i_passe else u_autres) - 1.0) * bruit for i, nt in enumerate(notes)]
    tete = 0
    for i in range(1, len(lues)):
        if lues[i] > lues[tete]:
            tete = i
    autres = max(l for i, l in enumerate(lues) if i != i_passe)
    avance = lues[i_passe] - autres
    if tete != i_passe:
        return "aucune", lues[i_passe], autres, avance
    if avance >= ECART_EVIDENT:
        return "evidente", lues[i_passe], autres, avance
    return ("intuition" if u_i < CHANCE_INTUITION else "aucune"), lues[i_passe], autres, avance


def bruit_de_lecture(anticipation):
    return BRUIT_LECTURE * (1.0 - D.n(anticipation))


def place_a_retard(porteur, receveur, u, reaction, retard_voulu, v_bas=0.45, v_haut=7.0):
    """
    Test de sens 4 : le v où un défenseur placé en (u ; v), de réaction donnée, a le retard de 2.2f voulu sur la
    passe porteur → receveur. Le retard grandit avec v (plus loin de la ligne, plus en retard) : recherche par moitiés.
    Rend v, ou None si le retard voulu n'est pas entre ceux des deux bornes.
    """
    def ecart(v):
        e = retard(porteur, receveur, receveur, D.jr(u, v), reaction)
        return None if e is None else e - retard_voulu

    bas, haut = ecart(v_bas), ecart(v_haut)
    if bas is None or haut is None or bas > 0.0 or haut < 0.0:
        return None
    for _ in range(60):
        milieu = (v_bas + v_haut) / 2.0
        e = ecart(milieu)
        if e is None:
            return None
        if e < 0.0:
            v_bas = milieu
        else:
            v_haut = milieu
    return (v_bas + v_haut) / 2.0


def lire(nom, p_por, a10, b5, anticipation, graines, qualite_du_porteur=50, t=1, tirages=True, afficher=True):
    """
    Toute la lecture de R104 (corrigée le 2026-12-14) pour un défenseur B5 et un receveur A10 : les notes de A7 (avec
    le retard de 2.2f), la rencontre de A10, le retard à la coupe de B5, s'il est candidat, son point de coupe et sa
    chance de partir. Affiche (si demandé), et rend un dictionnaire.
    """
    reaction = D.reaction_en_secondes(anticipation)
    options = notes_sans_bruit(p_por, [(10, a10)], [b5], [reaction], t)
    noms = [o[0] for o in options]
    notes = [o[1] for o in options]
    i_passe = noms.index(PASSE) if PASSE in noms else None
    e = retard(p_por, a10, a10, b5, reaction)
    e_c, ou_c = retard_a_la_coupe(p_por, a10, a10, b5, reaction)
    candidat = i_passe is not None and e_c is not None and 0.0 < e_c <= reaction
    # Correction du tour 2 : e ≤ R ne garantit plus que C existe (C reste cherché sur les Q_k) : J n'est candidat que si
    # C existe. La règle codée n'a pas cette condition.
    sans_c = False
    if candidat and not passeur_ligne.JUSQU_A_D and point_de_coupe_devant(p_por, a10, a10, b5) is None:
        candidat, sans_c = False, True
    bruit = bruit_de_lecture(anticipation)
    r = {"options": options, "noms": noms, "notes": notes, "i_passe": i_passe, "retard": e, "retard_coupe": e_c,
         "ou_coupe": ou_c, "candidat": candidat, "sans_c": sans_c, "reaction": reaction, "bruit": bruit, "choix": D.meilleure(options)[0],
         "rencontre": rencontre(p_por, a10, a10), "coupe": None, "avance": None}
    if i_passe is not None:
        r["avance"] = notes[i_passe] - max(nt for i, nt in enumerate(notes) if i != i_passe)
    if candidat:
        p_evidente, p_tete, p_part = chance_de_partir(notes, i_passe, bruit)
        tiree = part_tiree(notes, i_passe, bruit) if tirages else None
        r["coupe"] = point_de_coupe_devant(p_por, a10, a10, b5)
    else:
        p_evidente = p_tete = p_part = 0.0                                      # pas candidat : aucune lecture, aucun tirage
        tiree = 0.0 if tirages else None
    bas, haut = D.ballon.fourchette(graines, borner(p_part, 0.0, 1.0))
    r.update({"p_evidente": p_evidente, "p_tete": p_tete, "p_part": p_part, "tiree": tiree, "bas": bas, "haut": haut,
              "attendu": graines * p_part})
    # Bruit propre du porteur (R48, sans pression) : ± decision.bruit × (1 − n(qualite_decision)).
    r["bruit_du_porteur"] = R["decision.bruit"] * (1.0 - D.n(qualite_du_porteur))
    if afficher:
        print("   %s : B5 en %s, « anticipation » %d (réaction %s s, bruit de lecture ± %s par note)"
              % (nom, D.ecrire(b5), anticipation, fr(reaction, 2), fr(bruit, 4)))
        for o in options:
            print("     %-32s %s" % (o[0], fr(o[1], 4)))
        print("     retard de 2.2f (notes de A7) : %s ; retard à la coupe : %s ; candidat : %s"
              % (ecrire_retard(e),
                 ou_c if e_c is None else "%s s (pas %d)" % (fr(e_c, 3), ou_c),
                 "oui" if candidat else ("non, aucun point de coupe C (tour 2)" if sans_c else "non")))
        print("     chance que B5 parte à cette lecture : %s (évidente %s ; lue en tête %s%s)"
              % (fr(p_part, 4), fr(p_evidente, 4), fr(p_tete, 4),
                 "" if tiree is None else " ; par 200 000 tirages : %s" % fr(tiree, 4)))
        print("     sur %d graines : %s départs attendus, fourchette %d à %d" % (graines, fr(r["attendu"], 1), bas, haut))
    return r


# ---------------------------------------------------------------------------------------- la scène jouée pas par pas

def roulement(depart, vers, facteur=1.0, nombre=80):
    """
    Le ballon réellement joué, sans erreur d'angle : positions[k] à la fin du k-ième pas depuis la frappe (k = 0 : le
    départ), et son abscisse sur la trajectoire. « facteur » multiplie la vitesse de frappe (1 : la trajectoire
    prévue). Le ballon ne s'arrête pas au point visé : il roule jusqu'à l'arrêt.
    """
    d = D.dist(depart, vers)
    ux, uy = (vers[0] - depart[0]) / d, (vers[1] - depart[1]) / d
    w = passeur_ligne.vitesse_de_frappe(d, ARRIVEE) * facteur
    positions, abscisses, cumul = [depart], [0.0], 0.0
    for _ in range(nombre):
        if w > 0.0:
            dd, w, _a = passeur_ligne.pas_de_roulement(w)
            cumul += dd
        positions.append((depart[0] + cumul * ux, depart[1] + cumul * uy))
        abscisses.append(cumul)
    return positions, abscisses


def entree(p, a, b, rayon):
    """R58 : la part (0 à 1) du segment [a, b] où le ballon arrive à « rayon » ou moins de p ; None s'il n'y arrive pas."""
    if D.dist(p, a) <= rayon:
        return 0.0
    dx, dy = b[0] - a[0], b[1] - a[1]
    l2 = dx * dx + dy * dy
    if l2 == 0.0:
        return None
    fx, fy = a[0] - p[0], a[1] - p[1]
    bb = 2.0 * (fx * dx + fy * dy)
    cc = fx * fx + fy * fy - rayon * rayon
    delta = bb * bb - 4.0 * l2 * cc
    if delta < 0.0:
        return None
    s = (-bb - math.sqrt(delta)) / (2.0 * l2)
    return s if 0.0 <= s <= 1.0 else None


def point_r57(j, garde, balle, i0):
    """
    R57, variante 2.1e retouchée : le point d'accès d'un joueur dans l'état du pas (ballon en balle[i0]). Un point
    gardé le reste tant que le ballon ne l'a pas atteint. Sinon : le premier point où l'une des deux copies (attaque,
    attente) est là quand le ballon y arrive, et le choix « attend » ou « attaque ».
    Rend (indice du point dans « balle », choix) ou None.
    """
    if garde is not None and garde[0] > i0:
        return garde
    vue = balle[i0:i0 + 41]
    k, att, nw = course_sol.point_retouche(j, vue)
    if k is None:
        return None
    return i0 + k, course_sol.choisir_retouche(att, nw, k, R["chasse.marge_attente"])


def jouer(u_b5, v_b5, anticipation, depart_impose, duree_en_pas=40, facteur=1.0):
    """
    La scène de S55 et S56, pas par pas : A7 en (40 ; 0), ballon aux pieds au pas 0 ; A10 en (59,21 ; 0) ; B5 en
    (u_b5 ; v_b5). « depart_impose » : à la lecture du pas 1, B5 part s'il est candidat (tirages imposés) ; aux
    lectures suivantes il ne part jamais (on suit la branche « il ne part pas », et on affiche sa chance).
    Ordre d'un pas, comme le moteur : la marque qui tombe (R105) ; la lecture (R104) ; la décision de A7 (R31) ;
    les cibles (R57 sur l'état du pas, sinon la marque, sinon R78) ; les courses (R8) ; le ballon ; le contact (R58).
    """
    reaction = D.reaction_en_secondes(anticipation)
    n_reaction = D.reaction_en_pas(anticipation)
    a7 = D.joueur("A", 7, 40.0, 0.0, vitesse=D.attribut_pour(R["conduite.part_vitesse"] * VITESSE_50))
    a10 = D.joueur("A", 10, 59.21, 0.0)
    b5 = D.joueur("B", 5, u_b5, v_b5, anticipation=anticipation)
    place = D.ou(b5)
    delai, periode = int(R["controle.delai"]), int(R["decision.periode"])
    trot = borner(R["placement.allure_base"] + D.s(3) * R["placement.part_replacement"], R["placement.allure_min"], 1.0)
    r = {"lectures": [], "decisions": [], "trames": [], "marque": None, "tombee": None, "frappe": None, "contact": None,
         "acces_a10": None, "acces_b5": None, "sortie": None, "place": place, "balle": None, "abscisses": None,
         "n_reaction": n_reaction}
    marque, cible_a7, frappe, balle, abscisses = None, None, None, None, None
    point_a10, point_b5 = None, None
    for pas in range(1, duree_en_pas + 1):
        p7, p10, p5 = D.ou(a7), D.ou(a10), D.ou(b5)
        # R75 : A7, balle au pied, entre dans le rayon de sortie de B5 : la suite n'est pas jouée ici.
        if frappe is None and D.dist(p5, p7) <= D.rayon_de_sortie(3):
            r["sortie"] = pas
            break
        # R105 : la marque non jugée tombe, « fausse », au premier pas après L + N.
        if marque is not None and not marque["juste"] and pas > marque["dernier"]:
            r["tombee"] = {"pas_fin": pas, "issue": "fausse"}
            marque = None
        # R104 : une lecture au pas L si le pas L + 1 est un pas de décision de A7.
        if frappe is None and marque is None and pas + 1 >= delai and (pas + 1 - delai) % periode == 0:
            lu = lire("", p7, p10, p5, anticipation, 100, t=pas, tirages=False, afficher=False)
            lu["pas"] = pas
            r["lectures"].append(lu)
            if pas == 1 and depart_impose and lu["candidat"]:
                marque = {"c": lu["coupe"][2], "pas": pas, "dernier": pas + n_reaction, "juste": False}
                r["marque"] = {"c": marque["c"], "pas": pas, "dernier": marque["dernier"], "k": lu["coupe"][0]}
        # R31 : A7 décide (sans bruit : sa meilleure note).
        if frappe is None and pas >= delai and (pas - delai) % periode == 0:
            options = notes_sans_bruit(p7, [(10, p10)], [p5], [reaction], pas)
            choix = D.meilleure(options)
            r["decisions"].append({"pas": pas, "choix": choix[0], "notes": dict((o[0], o[1]) for o in options)})
            if choix[0] == PASSE:
                frappe = pas
                balle, abscisses = roulement(p7, p10, facteur)
                r["frappe"], r["balle"], r["abscisses"] = pas, balle, abscisses
                cible_a7 = None
                if marque is not None:
                    marque["juste"] = True                                      # R105 : la passe attendue part
            elif choix[0].startswith("conduite"):
                cible_a7 = choix[2]
            else:
                cible_a7 = None
        libre = frappe is not None and pas > frappe                             # R57 lit l'état du pas
        juste = marque is not None and marque["juste"]
        i0 = pas - frappe if libre else None
        # A7.
        course.pas_nouveau(a7, cible_a7 if frappe is None else None, 1.0, 105.0, 68.0)
        # A10 : visé, sans réaction (2.2h).
        motif10 = "à sa place"
        if libre:
            point_a10 = point_r57(a10, point_a10, balle, i0)
            motif10 = "reception"
            if point_a10 is not None:
                if r["acces_a10"] is None:
                    r["acces_a10"] = {"pas": pas, "indice": point_a10[0], "choix": point_a10[1]}
                course.pas_nouveau(a10, balle[point_a10[0]], 1.0, 105.0, 68.0, sans_freinage=(point_a10[1] == "attaque"))
            else:
                course.pas_nouveau(a10, balle[-1], 1.0, 105.0, 68.0)             # sans point d'accès : le point d'arrêt
        # B5 : R57 s'il a anticipé juste (dès le pas F + 1) ou si sa réaction est écoulée, et si son point est avant celui de A10.
        envoye = False
        if libre and (juste or pas >= frappe + n_reaction):
            trouve = point_r57(b5, point_b5, balle, i0)
            if trouve is not None and (point_a10 is None or abscisses[trouve[0]] < abscisses[point_a10[0]]):
                point_b5, envoye = trouve, True
            else:
                point_b5 = None
        else:
            point_b5 = None
        if envoye:
            cible5, motif5 = balle[point_b5[0]], "interception"
            if r["acces_b5"] is None:
                r["acces_b5"] = {"pas": pas, "indice": point_b5[0], "choix": point_b5[1]}
            course.pas_nouveau(b5, cible5, 1.0, 105.0, 68.0, sans_freinage=(point_b5[1] == "attaque"))
        elif marque is not None:
            cible5, motif5 = marque["c"], "anticipation"
            course.pas_nouveau(b5, cible5, 1.0, 105.0, 68.0)
        else:
            adversaires = [p10] + ([p7] if frappe is not None else [])           # R78 : autre que le porteur
            x = min(adversaires, key=lambda a: D.dist(place, a))
            if D.dist(place, x) <= R["marquage.rayon"]:
                cible5, motif5 = D.marquage(place, x, "B", 3)[0], "marquage"
            else:
                cible5, motif5 = place, "placement"
            allure = 1.0 if D.dist(p5, cible5) > R["placement.distance_sprint"] else trot
            course.pas_nouveau(b5, cible5, allure, 105.0, 68.0)
        # Le ballon, puis le contact de R58.
        ballon_ici = None
        touche = None
        if frappe is not None:
            a, b = balle[pas - frappe], balle[pas - frappe + 1]
            ballon_ici = b
            s10 = entree(D.ou(a10), a, b, RAYON)
            rayon5 = RAYON if (juste or pas >= frappe + n_reaction) else R["controle.rayon_surpris"]
            s5 = entree(D.ou(b5), a, b, rayon5)
            if s5 is not None and (s10 is None or s5 <= s10):
                touche = "B5"
            elif s10 is not None:
                touche = "A10"
        r["trames"].append({"pas": pas, "b5": D.ou(b5), "v5": D.rapidite(b5), "motif5": motif5, "cible5": cible5,
                            "a10": D.ou(a10), "motif10": motif10, "a7": D.ou(a7), "ballon": ballon_ici})
        if touche is not None:
            r["contact"] = {"pas": pas, "qui": touche, "ballon": ballon_ici, "b5": D.ou(b5), "a10": D.ou(a10),
                            "v5": D.rapidite(b5)}
            break
    return r


def trame(r, pas):
    for t in r["trames"]:
        if t["pas"] == pas:
            return t
    return None


def montrer(titre, r):
    """Le tableau d'une scène : une ligne par pas joué."""
    print("   %s" % titre)
    print("      pas | B5 (u ; v)        vitesse  motif         | A10 u    motif       | A7 u    | ballon u")
    for t in r["trames"]:
        print("     %4d | %-17s %5s    %-13s | %7s  %-11s | %7s | %s"
              % (t["pas"], D.ecrire(t["b5"]), fr(t["v5"], 2), t["motif5"], fr(D.uv(t["a10"])[0], 2), t["motif10"],
                 fr(D.uv(t["a7"])[0], 2), "aux pieds de A7" if t["ballon"] is None else fr(D.uv(t["ballon"])[0], 2)))
    if r["sortie"] is not None:
        print("      arrêt avant le pas %d : A7 entre dans le rayon de sortie de B5 (R75), suite non jouée" % r["sortie"])


def dire_les_lectures(r):
    for lu in r["lectures"]:
        e, e_c = lu["retard"], lu["retard_coupe"]
        k_w, _t_w, w, _s_w, _c_w = lu["rencontre"]
        print("      lecture du pas %2d : passe %s, meilleure autre note %s ; retard de 2.2f %s ; rencontre de A10 %s ; "
              "retard à la coupe %s ; candidat : %s ; chance de partir %s"
              % (lu["pas"],
                 "non évaluée" if lu["i_passe"] is None else fr(lu["notes"][lu["i_passe"]], 4),
                 fr(max(nt for i, nt in enumerate(lu["notes"]) if i != lu["i_passe"]), 4),
                 ecrire_retard(e),
                 D.ecrire(w) + (" (arrivée)" if k_w is None else ""),
                 lu["ou_coupe"] if e_c is None else fr(e_c, 3) + " s",
                 "oui" if lu["candidat"] else "non", fr(lu["p_part"], 5)))
    for d in r["decisions"]:
        print("      décision de A7 au pas %2d : %s" % (d["pas"], d["choix"]))


# ---------------------------------------------------------------------------------------- le programme

def main():
    print("RETARDER, REVENIR CÔTÉ BUT, ANTICIPER (R102 à R105), pas par pas de 0,1 s. Premier pas joué : le pas 1.")
    print("Valeurs nouvelles : retard.distance_couverture %s m ; retour.marge %s m ; lecture.ecart_evident %s ; "
          "lecture.bruit %s ; lecture.chance_intuition %s%s"
          % (fr(COUVERTURE, 1), fr(MARGE_RETOUR, 1), fr(ECART_EVIDENT, 3), fr(BRUIT_LECTURE, 3), fr(CHANCE_INTUITION, 2),
             "" if "lecture.bruit" in R else " (valeurs de départ de la spécification : pas encore dans agents.json)"))

    # ------------------------------------------------------------------ 0. les mêmes valeurs partout
    print()
    print("0. course.py et passeur_ligne.py ont-ils les valeurs du fichier de réglages ?")
    differents = [nom for nom in course.REGLAGES if course.REGLAGES[nom] != R[nom]]
    controle_vrai("course.py : mêmes valeurs que agents.json%s" % ("" if not differents else " (différentes : %s)" % ", ".join(differents)),
                  not differents)
    for nom in course.REGLAGES:
        course.REGLAGES[nom] = R[nom]
    D.controler_passeur_ligne()
    controle("pas de réaction à 0 d'anticipation", D.reaction_en_pas(0), 8)
    controle("pas de réaction à 50", D.reaction_en_pas(50), 7)
    controle("pas de réaction à 100", D.reaction_en_pas(100), 6)
    controle("course_sol.py : controle.rayon", course_sol.RAYON, RAYON, 1e-9)

    # ------------------------------------------------------------------ 1. S53
    print()
    print("1. S53 « retarder » (R102) : B9, porteur figé, en (50 ; 0) ; A4 posté en (48 ; 0), effort_pressing au cran 5")
    porteur = D.Porteur("B", 50.0, 0.0)
    p_por = porteur.a(1)[0]

    # Le même calcul que S30 (a), cran 5, par defense.poursuite (sans R102), vu de l'équipe A.
    temoin = D.poursuite(D.joueur("A", 4, 48.0, 0.0, effort_pressing=5), porteur, 40)
    t = temoin["tacle"]
    controle("sans R102 (defense.poursuite) : pas du geste TACLER", None if t is None else t["pas"], 6)
    if t is not None:
        controle("sans R102 : distance au porteur vue à ce pas (m)", t["ecart"], 1.278, 0.001)
        controle("sans R102 : chance estimée à ce pas", t["pdef"], 0.709, 0.001)

    # Tour 4, point de fond (c) : ni couvert ni dernier, A4 vise le point de cadrage, où il est déjà.
    a5 = D.jr(40.0, 6.0)
    controle("S53 : distance de A5 (40 ; 6) au porteur (m)", D.dist(a5, p_por), 11.66, 0.005, 2)
    controle_vrai("S53 : A5 est côté but (u 40 < 50)", u_de("A", a5) < u_de("A", p_por))
    a4 = D.joueur("A", 4, 48.0, 0.0, effort_pressing=5)
    cadrage = D.cible_du_defenseur(a4, "cadrage", p_por, None)
    controle_vrai("S53 : le point de cadrage est (48 ; 0), où A4 est posté : calculé %s" % D.ecrire(cadrage),
                  D.dist(cadrage, D.jr(48.0, 0.0)) <= 1e-9)
    s53 = poursuite_r102(a4, porteur, 40, [a5])
    notes = s53["options"][0][2]
    controle_vrai("S53 : A4 est désigné au pas 1 et sa note la plus haute est « presser »",
                  s53["options"][0][0] == 1 and s53["options"][0][1] == "pressing")
    controle("S53 : note « presser »", notes.get("pressing"), 0.41, 0.0005)
    controle("S53 : note « cadrer »", notes.get("cadrage"), 0.325, 0.0005)
    controle("S53 : seuil de tacle", s53["seuil"], 0.50, 1e-9, 2)
    controle_vrai("S53 : aucun geste TACLER pendant les 40 pas (ni couvert, ni dernier)", s53["tacle"] is None)
    controle_vrai("S53 : les 40 pas sont joués, motif « cadrage » à chacun",
                  len(s53["lignes"]) == 40 and all(ligne[3] == "cadrage" for ligne in s53["lignes"]))
    controle_vrai("S53 : A4 reste à 2 m du porteur, immobile, pendant les 40 pas (les pastilles ne se confondent jamais)",
                  bool(s53["lignes"]) and all(abs(ligne[1] - R["defense.distance_cadrage"]) <= 1e-9 and ligne[2] <= 1e-9
                                              for ligne in s53["lignes"]))
    controle_vrai("S53 : A4 n'est jamais à portée de tacle : R80 n'a rien à dire, R102 rien à retenir",
                  s53["r80_seule"] is None and s53["retards"] == 0)

    # « À toute distance » : le même A4 parti de plus loin vient se poser au point de cadrage, et pas sur le porteur.
    loin = poursuite_r102(D.joueur("A", 4, 44.0, 0.0, effort_pressing=5), porteur, 40, [a5])
    if loin["lignes"]:
        proche = min(loin["lignes"], key=lambda ligne: ligne[1])
        poses = [ligne[0] for ligne in loin["lignes"] if abs(ligne[1] - R["defense.distance_cadrage"]) <= 1e-9 and ligne[2] <= 1e-9]
        controle_vrai("A4 parti de (44 ; 0), 4 m plus bas : option « %s », aucun tacle, jamais à moins de 2 m du porteur"
                      % loin["options"][0][1], loin["tacle"] is None and proche[1] >= R["defense.distance_cadrage"] - 1e-9)
        noter("S53, hors situation : A4 parti de (44 ; 0), ni couvert ni dernier, est à l'arrêt au point de cadrage (48 ; 0) "
              "à partir du pas %s" % (poses[0] if poses else "jamais (en 40 pas)"))

    a5c = D.jr(45.0, 3.0)
    controle("variante couvert : distance de A5 (45 ; 3) au porteur (m)", D.dist(a5c, p_por), 5.83, 0.005, 2)
    couvert = poursuite_r102(D.joueur("A", 4, 48.0, 0.0, effort_pressing=5), porteur, 40, [a5c])
    t = couvert["tacle"]
    controle("variante couvert : pas du geste TACLER", None if t is None else t["pas"], 6)
    if t is not None:
        controle_vrai("variante couvert : permis parce qu'il est couvert", t["pourquoi"] == "couvert")
        faute, gagne, elimine = D.trois_issues(t)
        controle("variante couvert : chance de faute", faute, 0.10, 0.005, 2)
        controle("variante couvert : chance de ballon_gagne", gagne, 0.64, 0.005, 2)
        controle("variante couvert : chance de defenseur_elimine", elimine, 0.26, 0.005, 2)
    dernier = poursuite_r102(D.joueur("A", 4, 48.0, 0.0, effort_pressing=5), porteur, 40, [])
    t = dernier["tacle"]
    controle("variante dernier : pas du geste TACLER", None if t is None else t["pas"], 6)
    if t is not None:
        controle_vrai("variante dernier : permis parce qu'il est le dernier défenseur", t["pourquoi"] == "dernier")
        controle("variante dernier : chance estimée", t["pdef"], 0.709, 0.001)

    print("   Bornes de R102 (lecture du texte) :")
    controle_vrai("partenaire côté but à 8 m juste du porteur, en (42 ; 0) : il couvre (borne comprise)",
                  r102("A", p_por, [D.jr(42.0, 0.0)]) == (True, "couvert"))
    controle_vrai("partenaire côté but à 8,01 m, en (41,99 ; 0) : il ne couvre pas, et A4 n'est pas dernier",
                  r102("A", p_por, [D.jr(41.99, 0.0)]) == (False, "retarde"))
    controle_vrai("partenaire au même u que le porteur, en (50 ; 6) : pas côté but, A4 est dernier",
                  r102("A", p_por, [D.jr(50.0, 6.0)]) == (True, "dernier"))
    controle_vrai("partenaire plus haut que le porteur, en (55 ; 1) : A4 est dernier",
                  r102("A", p_por, [D.jr(55.0, 1.0)]) == (True, "dernier"))

    # ------------------------------------------------------------------ 2. S54
    print()
    print("2. S54 « retour-cote-but » (R103) : B9 figé en (50 ; 0) ; A5 posté en (48 ; 0) ; A4 en (54 ; 10), éliminé des pas 1 à 10")
    a5 = D.joueur("A", 5, 48.0, 0.0)
    option, notes, _x = D.notes_du_defenseur(a5, p_por, "B", ())
    controle_vrai("S54 : A5 cadre", option == "cadrage")
    controle("S54 : note « cadrer » de A5", notes.get("cadrage"), 0.325, 0.0005)
    controle("S54 : note « presser » de A5", notes.get("pressing"), 0.26, 0.0005, 2)
    controle_vrai("S54 : le point de cadrage de A5 est (48 ; 0), où il est déjà",
                  D.dist(D.cible_du_defenseur(a5, option, p_por, None), D.jr(48.0, 0.0)) <= 1e-9)
    controle_vrai("S54 : A5, à 2 m, est hors de portée de tacle", D.dist(D.ou(a5), p_por) > R["tacle.distance"])

    place = D.jr(54.0, 10.0)
    t0 = D.jr(48.0, 0.0)
    part = R["defense.part_couverture"]
    c79 = (place[0] + part * (t0[0] - place[0]), place[1] + part * (t0[1] - place[1]))
    controle_vrai("S54 : cible de A4 par R79 au pas 11 : (51 ; 5), calculé %s" % D.ecrire(c79), D.dist(c79, D.jr(51.0, 5.0)) <= 1e-9)
    u_ballon = u_de("A", p_por)
    u_cible = u_de("A", c79)
    if u_cible > u_ballon - MARGE_RETOUR:
        u_cible = max(0.0, u_ballon - MARGE_RETOUR)
    c103 = (u_cible - 52.5, c79[1])
    controle_vrai("S54 : R103 ramène la cible en (48 ; 5), calculé %s" % D.ecrire(c103), D.dist(c103, D.jr(48.0, 5.0)) <= 1e-9)
    controle("S54 : longueur de la course de A4 (m)", D.dist(place, c103), 7.81, 0.005, 2)
    controle("S54 : distance de (48 ; 5) au porteur (m)", D.dist(c103, p_por), 5.39, 0.005, 2)
    controle("S54 : distance de A4 au porteur au pas 11 (m)", D.dist(place, p_por), 10.77, 0.005, 2)
    controle_vrai("S54 : au pas 11, le porteur est hors du rayon de sortie de A4 (%s m)" % fr(D.rayon_de_sortie(3), 1),
                  D.dist(place, p_por) > D.rayon_de_sortie(3))
    reaction_50 = D.reaction_en_secondes(50)
    controle_vrai("S54 : une fois A4 en (48 ; 5), dans son rayon, A5 garde le plus petit temps d'accès (%s s contre %s s)"
                  % (fr(acces(D.ou(a5), p_por, reaction_50)), fr(acces(c103, p_por, reaction_50))),
                  acces(D.ou(a5), p_por, reaction_50) < acces(c103, p_por, reaction_50))
    a4 = D.joueur("A", 4, 54.0, 10.0)
    pose = D.pas_de_pose(a4, c103, 1.0)
    controle("S54 : pas où A4 se pose en (48 ; 5) (première sortie : 33)", None if pose is None else 10 + pose, 33)

    allure = borner(R["placement.allure_base"] + D.s(3) * R["placement.part_replacement"], R["placement.allure_min"], 1.0)
    if D.dist(place, c79) > R["placement.distance_sprint"]:
        allure = 1.0
    controle("variante sans-retour : allure de A4 (R28)", allure, 0.7, 1e-9, 1)
    controle("variante sans-retour : longueur de la course vers (51 ; 5) (m)", D.dist(place, c79), 5.83, 0.005, 2)
    controle_vrai("variante sans-retour : (51 ; 5) est plus haut que le ballon (u 51 > 50)", u_de("A", c79) > u_ballon)
    a4 = D.joueur("A", 4, 54.0, 10.0)
    pose = D.pas_de_pose(a4, c79, allure)
    controle("variante sans-retour : pas où A4 se pose en (51 ; 5) (première sortie : 30)", None if pose is None else 10 + pose, 30)

    # ------------------------------------------------------------------ 3. S55 (refaite le 2026-12-14)
    print()
    print("3. S55 « anticipation-passe » (R104 corrigée le 2026-12-14, R105) : A7 en (40 ; 0), ballon aux pieds au pas 0 ; "
          "A10 en (59,21 ; 0) ; B5 en (54 ; 3). Lecture au pas 1, décision de A7 au pas 2.")
    a7, a10, b5 = D.jr(40.0, 0.0), D.jr(59.21, 0.0), D.jr(54.0, 3.0)
    controle("S55 : premier pas de décision de A7 (controle.delai)", int(R["controle.delai"]), 2)
    points, (t_d, _arrivee), _w0 = passeur_ligne.trajectoire(a7, a10, ARRIVEE)
    controle("S55 : temps du ballon jusqu'à A10 (s)", t_d, 1.638, 0.001)
    balle, abscisses = roulement(a7, a10)
    controle_vrai("le ballon joué par ce programme passe par les points Q_k de passeur_ligne.py",
                  all(D.dist(balle[k], points[k - 1][1]) <= 1e-9 for k in range(1, len(points) + 1)))
    print("   Trajectoire prévue (u des points Q_k, k = 8 à %d) : %s"
          % (len(points), " ; ".join("Q_%d %s" % (k, fr(D.uv(points[k - 1][1])[0], 2)) for k in range(8, len(points) + 1))))

    print("   La rencontre de A10 (formule de R57, départ arrêté, sans réaction) :")
    k_w, t_w, w, s_w, c_w = rencontre(a7, a10, a10)
    controle_vrai("S55 : la rencontre est un point Q_k, pas l'arrivée (calculé : %s en %s)"
                  % ("arrivée" if k_w is None else "Q_%d" % k_w, D.ecrire(w)), k_w is not None)
    controle("S55 : u de la rencontre W", D.uv(w)[0], 56.01, 0.006, 2)
    controle("S55 : temps du ballon à la rencontre (s)", t_w, 1.3, 1e-6, 1)
    controle("S55 : course de A10 jusqu'à portée de W (s)", c_w, 1.048, 0.002)
    controle("S55 : distance de W à la place de A10 (m)", D.dist(w, a10), 3.20, 0.006, 2)
    if k_w is not None:
        controle("S55 : pas du contact prévu de A10, à la main (frappe au pas 2 : pas 1 + k)", 1 + k_w, 14)

    k_p, t_p, w_p, s_p = passeur_ligne.rencontre(a7, a10, a10, ARRIVEE)
    controle_vrai("S55 : passeur_ligne.py (2.2f corrigée) et ce programme (R104) trouvent la même rencontre (un seul calcul)",
                  k_p == k_w and abs(s_p - s_w) <= 1e-9)

    _e_m, k_m, t_m, q_m = meilleur_point(a7, a10, b5, D.reaction_en_secondes(50))
    controle("S55 : u du meilleur point de B5 (Q_%d), en amont de W" % k_m, D.uv(q_m)[0], 55.00, 0.006, 2)
    controle("S55 : temps du ballon à ce point (s)", t_m, 1.2, 1e-6, 1)

    # Règle codée (2.2f du 13, sans terme de réception) : elle doit redonner les nombres du 14 (lancés sans écart).
    print("   %s : les nombres du 14 doivent revenir" % regle(True))
    s55_codee = lire("S55, règle codée", a7, a10, b5, 50, 20, tirages=False)
    controle("S55, règle codée : retard de 2.2f (s)", s55_codee["retard"], 0.540, 0.001)
    controle("S55, règle codée : note de la passe", s55_codee["notes"][s55_codee["i_passe"]], 0.0653, 0.00006, 4)
    controle("S55, règle codée : chance que B5 parte", s55_codee["p_part"], 0.623, 0.001)
    fort_codee = lire("S55, variante fort, règle codée", a7, a10, b5, 90, 20, tirages=False, afficher=False)
    controle_vrai("S55, règle codée, variante fort : part sur toute graine", fort_codee["p_part"] >= 1.0 - 1e-9)

    # Correction du 15 (point 98 compris) : la suite de la partie 3.
    print("   %s (jusqu'à W, terme de réception) : tout ce qui suit" % regle(False))
    f_temoin, e_temoin, _ou = passeur_ligne.fermeture_nouvelle(a7, a10, a10, b5, arrivee=ARRIVEE, marge=R["passe.marge_ligne"])
    # Tour 2 : lu au centième, le meilleur point de B5 est entre Q_12 et Q_13, vers (55,41 ; 0) : 0,540 → 0,536 (à la main).
    controle("S55 : retard de B5 selon passeur_ligne.py (2.2f corrigée, tour 2) (s)", e_temoin, 0.536, 0.0015)
    s55 = lire("S55", a7, a10, b5, 50, 20)
    controle("S55 : retard de 2.2f, calcul de ce programme (s)", s55["retard"], 0.536, 0.0015)
    controle_vrai("S55 : les deux calculs du retard de 2.2f donnent le même nombre", abs(s55["retard"] - e_temoin) <= 1e-9)
    controle_vrai("S55 : le retard de 2.2f et le retard à la coupe sont le même nombre (« deux retards » n'a plus lieu)",
                  s55["retard_coupe"] is not None and abs(s55["retard"] - s55["retard_coupe"]) <= 1e-9)
    controle_vrai("S55 : la ligne est ouverte pour A7 (retard au-dessus de passe.marge_ligne)", f_temoin == 0.0)
    controle_vrai("S55 : cinq options, sans passe lobée : %s" % ", ".join(s55["noms"]),
                  s55["noms"] == [PASSE, "conduite vers le but", "conduite vers les v positifs",
                                  "conduite vers les v négatifs", "temporisation"])
    pr55 = passeur_ligne.pression_reception(a7, a10, a10, [b5], ARRIVEE)
    controle("S55 : terme de réception pr (B5 à %s m de W)" % fr(D.dist(b5, w), 2), pr55, 0.097, 0.003, 3)
    controle("S55 : note de la passe au sol vers A10 (bloc du 15 : ≈ 0,0627)", s55["notes"][s55["i_passe"]], 0.0627, 0.0001, 4)
    if len(s55["notes"]) == 5:
        controle("S55 : note de la conduite dans l'axe", s55["notes"][1], 0.0402, 0.00006, 4)
        controle("S55 : note de la conduite vers les v positifs", s55["notes"][2], 0.0367, 0.00006, 4)
        controle("S55 : note de la conduite vers les v négatifs", s55["notes"][3], 0.0367, 0.00006, 4)
        controle("S55 : note de la temporisation", s55["notes"][4], 0.0295, 0.00006, 4)
    controle("S55 : avance réelle de la passe (bloc du 15 : ≈ 0,0225)", s55["avance"], 0.0225, 0.0001, 4)
    controle_vrai("S55 : l'avance est au moins lecture.ecart_evident (la passe reste « évidente »)", s55["avance"] >= ECART_EVIDENT)
    controle("S55 : retard à la coupe de B5 (tour 2) (s)", s55["retard_coupe"], 0.536, 0.0015)
    controle_vrai("S55 : B5 est candidat (0 < retard à la coupe ≤ réaction)", s55["candidat"])
    controle("S55 : bruit de A7 par note", s55["bruit_du_porteur"], 0.005, 1e-9)
    controle_vrai("S55 : A7 passe à A10 sur toute graine (deux fois son bruit sous l'avance)",
                  s55["choix"] == PASSE and 2.0 * s55["bruit_du_porteur"] < s55["avance"])
    controle_vrai("S55 : l'intégrale et les 200 000 tirages donnent la même chance, à 0,005 près",
                  abs(s55["p_part"] - s55["tiree"]) <= 0.005)
    controle_vrai("S55 : la chance de partir baisse un peu (bloc du 15) : %s contre 0,623" % fr(s55["p_part"], 3),
                  s55["p_part"] < s55_codee["p_part"])
    noter("S55, correction du 15 : chance que B5 parte %s ; %s départs attendus sur 20 graines, fourchette %d à %d "
          "(règle codée : 0,623 ; 12,5 ; 8 à 17)" % (fr(s55["p_part"], 3), fr(s55["attendu"], 1), s55["bas"], s55["haut"]))

    fort = lire("S55, variante fort", a7, a10, b5, 90, 20)
    controle("variante fort : bruit de lecture par note", fort["bruit"], 0.002, 1e-9)
    controle_vrai("variante fort : B5 est candidat", fort["candidat"])
    # À la main (design-technique, 15) : avance réelle ≈ 0,0225 ; avec ± 0,002 sur la passe et la conduite, l'avance lue
    # passe sous 0,02 une fois sur 13 environ ((2 − 1,225)² / 8 = 0,075) : chance ≈ 1 − 0,075 × 0,95 = 0,93, et non 1.
    controle("variante fort : chance de partir (à la main : 0,93, plus « 20 sur 20 »)", fort["p_part"], 0.93, 0.02, 2)
    noter("S55, variante fort, correction du 15 : chance %s ; %s départs attendus sur 20 graines, fourchette %d à %d"
          % (fr(fort["p_part"], 3), fr(fort["attendu"], 1), fort["bas"], fort["haut"]))

    coupe = s55["coupe"]
    controle_vrai("S55 : un point de coupe existe en amont de la rencontre", coupe is not None)
    if coupe is not None:
        k_c, t_c, c, c_course = coupe
        print("   S55 : point de coupe C de B5 : %s, point Q_%d ; ballon %s s, course %s s" % (D.ecrire(c), k_c, fr(t_c), fr(c_course)))
        controle("S55 : u du point de coupe C", D.uv(c)[0], 53.96, 0.006, 2)
        controle("S55 : distance de C à B5 (m)", D.dist(c, b5), 3.00, 0.006, 2)
        controle("S55 : distance de C à la rencontre, en amont (m)", s_w - D.dist(a7, c), 2.05, 0.006, 2)
        controle("S55 : course de B5 jusqu'à portée de C, départ arrêté (s)", c_course, 1.000, 0.002)
        controle("S55 : temps du ballon à C (s)", t_c, 1.1, 1e-6, 1)
        controle_vrai("S55 : l'abscisse de C est strictement inférieure à celle de la rencontre (test de sens 10)",
                      D.dist(a7, c) < s_w)
        autre = point_de_coupe_devant(a7, a10, a10, b5, avec_rayon=False)
        noter("S55 : pour comparaison, l'autre lecture (course jusqu'au point même) : %s"
              % ("aucun point de coupe avant la rencontre" if autre is None
                 else "%s, point Q_%d ; ballon %s s, course %s s" % (D.ecrire(autre[2]), autre[0], fr(autre[1]), fr(autre[3]))))

    # La scène jouée : B5 part.
    print("   Scène jouée, B5 part au pas 1 (tirages imposés) :")
    part_ = jouer(54.0, 3.0, 50, True)
    montrer("S55, B5 part", part_)
    controle_vrai("S55 : B5 reçoit la marque au pas 1, vers C", part_["marque"] is not None and coupe is not None
                  and D.dist(part_["marque"]["c"], coupe[2]) <= 1e-9)
    t1 = trame(part_, 1)
    controle("S55 : déplacement de B5 au pas 1, avant la décision de A7 (m)", D.dist(t1["b5"], b5), 0.05, 0.005)
    controle_vrai("S55 : motif « anticipation » au pas 1", t1["motif5"] == "anticipation")
    controle("S55 : pas de la passe de A7", part_["frappe"], 2)
    t3 = trame(part_, 3)
    controle_vrai("S55 : motif « interception » dès le pas 3 (test de sens 5) : calculé « %s »" % (t3["motif5"] if t3 else "pas 3 non joué"),
                  t3 is not None and t3["motif5"] == "interception")
    contact = part_["contact"]
    controle_vrai("S55 : le premier contact est celui de B5 (calculé : %s)" % (contact["qui"] if contact else "aucun contact"),
                  contact is not None and contact["qui"] == "B5")
    if contact is not None and contact["qui"] == "B5":
        controle("S55 : pas où B5 est à portée du ballon", contact["pas"], 11)
        if k_w is not None:
            controle_vrai("S55 : c'est avant le contact prévu de A10 (pas %d) : il passe devant le receveur" % (1 + k_w),
                          contact["pas"] < 1 + k_w)
        acces_b5, acces_a10 = part_["acces_b5"], part_["acces_a10"]
        if acces_b5 is not None and acces_a10 is not None:
            controle_vrai("S55 : le point d'accès de B5 selon R57 est avant celui de A10 (filtre « avant le receveur »)",
                          part_["abscisses"][acces_b5["indice"]] < part_["abscisses"][acces_a10["indice"]])
            noter("S55, B5 part : au pas 3, R57 (variante 2.1e, B5 lancé depuis le pas 1) lui donne le point Q_%d %s, choix « %s » "
                  "(son point de coupe C était Q_%s) ; A10 a le point Q_%d %s, choix « %s » ; B5 est à portée du ballon au pas %d, "
                  "ballon en %s, B5 en %s à %s m/s ; A10 est alors en %s, à %s m de B5"
                  % (acces_b5["indice"], D.ecrire(part_["balle"][acces_b5["indice"]]), acces_b5["choix"],
                     "?" if coupe is None else coupe[0],
                     acces_a10["indice"], D.ecrire(part_["balle"][acces_a10["indice"]]), acces_a10["choix"],
                     contact["pas"], D.ecrire(contact["ballon"]), D.ecrire(contact["b5"]), fr(contact["v5"], 2),
                     D.ecrire(contact["a10"]), fr(D.dist(contact["a10"], contact["b5"]), 2)))

    # La scène jouée : B5 ne part pas (et variante sans-anticipation).
    print("   Scène jouée, B5 ne part pas (et variante « sans-anticipation ») :")
    sans = jouer(54.0, 3.0, 50, False)
    montrer("S55, B5 ne part pas", sans)
    t1 = trame(sans, 1)
    controle("S55, sans départ : u de la cible de marquage de B5 au pas 1 (R78)", D.uv(t1["cible5"])[0], 56.16, 0.006, 2)
    controle("S55, sans départ : v de cette cible", D.uv(t1["cible5"])[1], 2.10, 0.006, 2)
    controle("S55, sans départ : premier pas où R57 peut envoyer B5 (frappe + pas de réaction)", sans["frappe"] + sans["n_reaction"]
             if sans["frappe"] is not None else None, 9)
    controle_vrai("S55, sans départ : B5 n'a jamais le motif « interception » (aucun point avant le receveur)",
                  all(t["motif5"] != "interception" for t in sans["trames"]))
    contact_sans = sans["contact"]
    controle_vrai("S55, sans départ : A10 contrôle (premier contact : %s)" % (contact_sans["qui"] if contact_sans else "aucun"),
                  contact_sans is not None and contact_sans["qui"] == "A10")
    if contact_sans is not None and contact_sans["qui"] == "A10":
        controle("S55, sans départ : pas du contact de A10 (à la main : 14 ; moteur du 14, avec erreur de frappe : 13)",
                 contact_sans["pas"], 14)
        controle("S55, sans départ : distance de B5 à A10 au contact (écrit : 2 m environ) (m)",
                 D.dist(contact_sans["b5"], contact_sans["a10"]), 2.0, 0.75, 2)
        if contact is not None and contact["qui"] == "B5":
            controle_vrai("S55 : le contact de B5 (pas %d) est antérieur au contrôle de A10 sans anticipation (pas %d) (test de sens 10)"
                          % (contact["pas"], contact_sans["pas"]), contact["pas"] < contact_sans["pas"])
        noter("S55, B5 ne part pas : A10 a le point Q_%s, choix « %s » ; contact de A10 au pas %d, A10 en %s, ballon en %s, "
              "B5 en %s (motif « %s »)"
              % ("?" if sans["acces_a10"] is None else sans["acces_a10"]["indice"],
                 "?" if sans["acces_a10"] is None else sans["acces_a10"]["choix"],
                 contact_sans["pas"], D.ecrire(contact_sans["a10"]), D.ecrire(contact_sans["ballon"]),
                 D.ecrire(contact_sans["b5"]), sans["trames"][-1]["motif5"]))

    # L'écart connu (contact de A10 au pas 14 à la main, au pas 13 dans le moteur) : l'erreur de frappe ?
    print("   Le pas du contact de A10 selon la vitesse du ballon (le moteur tire une erreur de frappe, pas ce programme) :")
    morceaux = []
    for facteur in (0.97, 0.98, 0.99, 1.0, 1.01, 1.02, 1.03, 1.05):
        essai = jouer(54.0, 3.0, 50, False, facteur=facteur)
        c_e = essai["contact"]
        morceaux.append("× %s : %s" % (fr(facteur, 2), "aucun contact" if c_e is None
                                        else "%s au pas %d, A10 en u %s (%s)"
                                        % (c_e["qui"], c_e["pas"], fr(D.uv(c_e["a10"])[0], 2),
                                           "?" if essai["acces_a10"] is None else essai["acces_a10"]["choix"])))
    for m in morceaux:
        print("      vitesse de frappe %s" % m)
    noter("S55, pas du contact de A10 selon la vitesse de frappe (passe.erreur_vitesse du fichier : %s) : %s"
          % (R.get("passe.erreur_vitesse", "absente"), " | ".join(morceaux)))

    # Variante « derriere » : la place du 13.
    print("   Variante « derriere » : B5 en (59,21 ; 5), la place du 13")
    b5_d = D.jr(59.21, 5.0)
    der = lire("S55, variante derriere", a7, a10, b5_d, 50, 20)
    # Tour 2 : lu au centième, son meilleur point est le dernier point lu avant W, (55,91 ; 0) : 1,163 → 0,990 (à la main).
    controle("variante derriere : retard de 2.2f corrigée = retard à la coupe (0,477 dans la règle codée ; tour 1 : 1,163) (s)",
             der["retard"], 0.990, 0.005)
    controle("variante derriere : note de la passe (la même : f = 0 et pr = 0, B5 à 5 m de A10)", der["notes"][der["i_passe"]], 0.0653, 0.00006, 4)
    controle("variante derriere : retard à la coupe (s)", der["retard_coupe"], 0.990, 0.005)
    controle_vrai("variante derriere : pas candidat, aucun tirage, aucun départ", not der["candidat"] and der["p_part"] == 0.0)
    scene_d = jouer(59.21, 5.0, 50, True)
    montrer("S55, variante derriere (départ demandé, refusé : pas candidat)", scene_d)
    controle_vrai("variante derriere : aucune marque, jamais le motif « anticipation »",
                  scene_d["marque"] is None and all(t["motif5"] != "anticipation" for t in scene_d["trames"]))
    t1 = trame(scene_d, 1)
    controle("variante derriere : u de la cible de marquage au pas 1", D.uv(t1["cible5"])[0], 59.81, 0.006, 2)
    controle("variante derriere : v de cette cible", D.uv(t1["cible5"])[1], 3.5, 0.006, 2)
    controle_vrai("variante derriere : A10 contrôle (premier contact : %s)"
                  % (scene_d["contact"]["qui"] if scene_d["contact"] else "aucun"),
                  scene_d["contact"] is not None and scene_d["contact"]["qui"] == "A10")

    print("   Test de sens 7 (« déjà à l'heure, trop loin »), places du 2026-12-14 :")
    e1, _ou = retard_a_la_coupe(a7, a10, a10, D.jr(54.0, 1.0), reaction_50)
    e8, _ou = retard_a_la_coupe(a7, a10, a10, D.jr(54.0, 8.0), reaction_50)
    controle_vrai("B5 en (54 ; 1) : retard à la coupe %s, nul ou négatif, aucune lecture" % ("—" if e1 is None else fr(e1) + " s"),
                  e1 is not None and e1 <= 0.0)
    controle_vrai("B5 en (54 ; 8) : retard à la coupe %s, au-dessus de sa réaction, aucune lecture" % ("—" if e8 is None else fr(e8) + " s"),
                  e8 is not None and e8 > reaction_50)

    # ------------------------------------------------------------------ 4. S56 (refaite le 2026-12-14)
    print()
    print("4. S56 « anticipation-ratee » : comme S55, A7 à 100 de qualite_decision, B5 à 0 d'anticipation, placé à u = 54 là où "
          "son retard de 2.2f est celui du 13")
    print("   PARTIE GARDÉE POUR MÉMOIRE (places du 14 au millimètre, %s) : elle doit redonner la sortie du 14. "
          "S56 reposée le 15 : partie 5." % regle(True))
    r0, r50, r100 = D.reaction_en_secondes(0), D.reaction_en_secondes(50), D.reaction_en_secondes(100)
    retard_13 = retard(a7, a10, a10, D.jr(59.21, 3.08), r0)
    controle("place du 13, (59,21 ; 3,08) à 0 d'anticipation : retard de 2.2f (s)", retard_13, 0.182, 0.001)
    e13, _ou = retard_a_la_coupe(a7, a10, a10, D.jr(59.21, 3.08), r0)
    e13f, _ou = retard_a_la_coupe(a7, a10, a10, D.jr(59.21, 3.98), r100)
    controle_vrai("place du 13, (59,21 ; 3,08) : plus candidate (retard à la coupe %s)" % ("—" if e13 is None else fr(e13) + " s"),
                  e13 is None or not (0.0 < e13 <= r0))
    controle_vrai("place du 13, variante fort (59,21 ; 3,98) : plus candidate (retard à la coupe %s)" % ("—" if e13f is None else fr(e13f) + " s"),
                  e13f is None or not (0.0 < e13f <= r100))

    print("   Places à retard égal (%s s), à u = 54 :" % fr(retard_13, 4))
    places = {}
    for anticipation, v_ecrit in ((0, 1.47), (50, 1.68), (100, 1.98)):
        v = place_a_retard(a7, a10, 54.0, D.reaction_en_secondes(anticipation), retard_13)
        places[anticipation] = v
        controle("place à %d d'anticipation : v (m)" % anticipation, v, v_ecrit, 0.011, 3)
    if None in places.values():
        print("   Une place à retard égal manque : la partie 4 s'arrête ici. Rendre cette sortie à design-technique.")
    else:
        v0, v50, v100 = places[0], places[50], places[100]
        b5 = D.jr(54.0, v0)
        s56 = lire("S56", a7, a10, b5, 0, 100, qualite_du_porteur=100)
        controle("S56 : retard de 2.2f de B5 (s)", s56["retard"], 0.182, 0.001)
        controle("S56 : fermeture f de la ligne vue par A7", borner(1.0 - s56["retard"] / R["passe.marge_ligne"], 0.0, 1.0), 0.393, 0.001)
        controle("S56 : note de la passe au sol vers A10", s56["notes"][s56["i_passe"]], 0.0382, 0.00006, 4)
        controle("S56 : note de la conduite dans l'axe", s56["notes"][s56["noms"].index("conduite vers le but")], 0.0402, 0.00006, 4)
        controle("S56 : bruit de A7 (qualite_decision 100)", s56["bruit_du_porteur"], 0.0, 1e-12)
        controle_vrai("S56 : A7 conduit vers le but sur toute graine (retenu : %s)" % s56["choix"], s56["choix"] == "conduite vers le but")
        k_w6, _t, w6, _s, _c = s56["rencontre"]
        controle_vrai("S56 : la rencontre de A10 est celle de S55 (%s)" % D.ecrire(w6), D.dist(w6, w) <= 1e-9)
        controle("S56 : retard à la coupe de B5 (le même) (s)", s56["retard_coupe"], 0.182, 0.001)
        controle_vrai("S56 : B5 est candidat (0 < retard à la coupe ≤ 0,8 s)", s56["candidat"])
        controle("S56 : bruit de lecture de B5 par note", s56["bruit"], 0.02, 1e-9, 2)
        controle_vrai("S56 : l'intégrale et les 200 000 tirages donnent la même chance, à 0,005 près",
                      abs(s56["p_part"] - s56["tiree"]) <= 0.005)
        controle("S56 : chance que B5 parte à tort", s56["p_part"], 0.0217, 0.00006, 4)
        controle("S56 : dont « évidente »", s56["p_evidente"], 0.0102, 0.00006, 4)
        controle("S56 : dont « intuition »", s56["p_part"] - s56["p_evidente"], 0.0116, 0.00011, 4)
        controle("S56 : départs attendus sur cent graines", s56["attendu"], 2.2, 0.05, 1)
        controle_vrai("S56 : fourchette sur cent graines : 0 à 6 (calculé %d à %d)" % (s56["bas"], s56["haut"]),
                      (s56["bas"], s56["haut"]) == (0, 6))
        controle("S56 : chance qu'une série de cent graines ne montre aucun départ (« une sur neuf »)",
                 (1.0 - s56["p_part"]) ** 100, 0.11, 0.005, 2)
        coupe6 = s56["coupe"]
        controle_vrai("S56 : un point de coupe existe en amont de la rencontre", coupe6 is not None)
        if coupe6 is not None:
            k_c6, t_c6, c6, course6 = coupe6
            print("   S56 : point de coupe C de B5 : %s, point Q_%d ; ballon %s s, course %s s" % (D.ecrire(c6), k_c6, fr(t_c6), fr(course6)))
            controle("S56 : u du point de coupe C", D.uv(c6)[0], 52.88, 0.006, 2)
            controle("S56 : distance de C à la place de B5 (m)", D.dist(c6, b5), 1.84, 0.006, 2)
            if k_c6 >= 2:
                t_avant, q_avant = points[k_c6 - 2]
                noter("S56 : le point d'avant C, Q_%d %s : course de B5 %s s pour un ballon à %s s (il lui manque %s s)"
                      % (k_c6 - 1, D.ecrire(q_avant), fr(duree(max(0.0, D.dist(b5, q_avant) - RAYON))), fr(t_avant, 1),
                         fr(duree(max(0.0, D.dist(b5, q_avant) - RAYON)) - t_avant)))

        b5_fort = D.jr(54.0, v100)
        fort = lire("S56, variante fort", a7, a10, b5_fort, 100, 100, qualite_du_porteur=100)
        controle_vrai("variante fort : A7 conduit vers le but", fort["choix"] == "conduite vers le but")
        controle_vrai("variante fort : B5 est candidat, et ne part sur aucune graine", fort["candidat"] and fort["p_part"] == 0.0 and fort["tiree"] == 0.0)

        # Test de sens 4 : à retard égal, donc mêmes notes de A7 ; seul le bruit de lecture change.
        print("   Test de sens 4 (« sens de l'attribut »), à retard égal : la chance se compare ; aucun compte de graines.")
        moyen = lire("test 4, anticipation 50", a7, a10, D.jr(54.0, v50), 50, 100, qualite_du_porteur=100)
        trois = [s56, moyen, fort]
        for anticipation, lu in ((50, moyen), (100, fort)):
            controle("test 4, anticipation %d : retard de 2.2f (s)" % anticipation, lu["retard"], s56["retard"], 1e-6, 4)
            controle("test 4, anticipation %d : note de la passe (la même qu'à 0)" % anticipation,
                     lu["notes"][lu["i_passe"]], s56["notes"][s56["i_passe"]], 1e-6, 4)
        controle_vrai("test 4 : B5 est candidat à la coupe aux trois places", all(lu["candidat"] for lu in trois))
        controle_vrai("test 4 : la chance de partir ne monte jamais quand l'anticipation monte (%s)"
                      % " ; ".join(fr(lu["p_part"], 4) for lu in trois),
                      trois[0]["p_part"] >= trois[1]["p_part"] >= trois[2]["p_part"])
        controle("test 4 : chance à 100 d'anticipation", trois[2]["p_part"], 0.0, 1e-12, 4)
        noter("Test 4 et S56, places à retard égal (%s s), à écrire avec trois décimales dans les fichiers de situation : "
              "B5 en (54 ; %s) à 0, (54 ; %s) à 50, (54 ; %s) à 100 ; chance de partir : %s"
              % (fr(retard_13, 4), fr(v0, 3), fr(v50, 3), fr(v100, 3), " ; ".join(fr(lu["p_part"], 4) for lu in trois)))

        # La scène jouée : B5 ne part pas au pas 1 ; les relectures avant chaque décision de A7.
        print("   Scène jouée, B5 ne part pas au pas 1 : les relectures des pas 6, 11, 16 et les décisions de A7")
        calme = jouer(54.0, v0, 0, False)
        montrer("S56, B5 ne part pas", calme)
        dire_les_lectures(calme)
        t1 = trame(calme, 1)
        controle("S56, sans départ : u de la cible de marquage de B5 (R78)", D.uv(t1["cible5"])[0], 56.16, 0.011, 2)
        controle("S56, sans départ : v de cette cible", D.uv(t1["cible5"])[1], 1.03, 0.011, 2)
        for pas in (2, 7, 12, 17):
            d = [x for x in calme["decisions"] if x["pas"] == pas]
            controle_vrai("S56, sans départ : A7 conduit au pas %d (calculé : %s)" % (pas, d[0]["choix"] if d else "pas non joué"),
                          bool(d) and d[0]["choix"].startswith("conduite"))
        controle_vrai("S56, sans départ : aucune passe de A7 jusqu'au pas 17 (calculé : %s)"
                      % ("aucune" if calme["frappe"] is None else "passe au pas %d" % calme["frappe"]),
                      calme["frappe"] is None or calme["frappe"] > 17)
        for pas in (6, 11, 16):
            lu = [x for x in calme["lectures"] if x["pas"] == pas]
            if not lu:
                controle_vrai("S56, sans départ : une lecture a lieu au pas %d" % pas, False)
                continue
            lu = lu[0]
            controle_vrai("S56, sans départ, lecture du pas %d : B5 ne part pas, retard presque nul (retard à la coupe %s ; "
                          "chance de partir %s)" % (pas, lu["ou_coupe"] if lu["retard_coupe"] is None else fr(lu["retard_coupe"]) + " s",
                                                    fr(lu["p_part"], 5)),
                          lu["p_part"] < 0.001)
        reste = 1.0
        for lu in calme["lectures"]:
            if lu["pas"] > 1:
                reste *= 1.0 - lu["p_part"]
        noter("S56, B5 ne part pas au pas 1 : lectures jouées aux pas %s ; chance qu'il parte à l'une des relectures : %s ; "
              "décisions de A7 : %s ; %s"
              % (", ".join(str(lu["pas"]) for lu in calme["lectures"]), fr(1.0 - reste, 5),
                 " ; ".join("pas %d %s" % (d["pas"], d["choix"]) for d in calme["decisions"]),
                 "scène jouée jusqu'au pas %d" % calme["trames"][-1]["pas"] if calme["sortie"] is None
                 else "A7 entre dans le rayon de sortie de B5 au pas %d (R75 : suite non jouée)" % calme["sortie"]))

        fort_calme = jouer(54.0, v100, 100, False)
        dire_les_lectures(fort_calme)
        controle_vrai("variante fort, sans départ : chance de partir nulle à chaque lecture (%s)"
                      % " ; ".join("pas %d : %s" % (lu["pas"], fr(lu["p_part"], 5)) for lu in fort_calme["lectures"]),
                      all(lu["p_part"] == 0.0 for lu in fort_calme["lectures"]))

        # La scène jouée : B5 part à tort (tirages imposés).
        print("   Scène jouée, B5 part à tort au pas 1 (tirages imposés) :")
        fausse = jouer(54.0, v0, 0, True)
        montrer("S56, B5 part à tort", fausse)
        dire_les_lectures(fausse)
        controle_vrai("S56 : B5 reçoit la marque au pas 1, vers C", fausse["marque"] is not None and coupe6 is not None
                      and D.dist(fausse["marque"]["c"], coupe6[2]) <= 1e-9)
        if fausse["marque"] is not None:
            controle("S56 : dernier pas avec le motif « anticipation » (1 + pas de réaction)", fausse["marque"]["dernier"], 9)
            controle_vrai("S56 : motif « anticipation » à chaque pas de 1 à 9",
                          all(trame(fausse, pas) is not None and trame(fausse, pas)["motif5"] == "anticipation" for pas in range(1, 10)))
            controle_vrai("S56 : aucune passe de A7 pendant la marque (calculé : %s)"
                          % ("aucune" if fausse["frappe"] is None else "passe au pas %d" % fausse["frappe"]),
                          fausse["frappe"] is None or fausse["frappe"] > 9)
            tombee = fausse["tombee"]
            controle_vrai("S56 : la marque tombe, issue « fausse »", tombee is not None and tombee["issue"] == "fausse")
            if tombee is not None:
                controle("S56 : « pas_fin » de l'événement anticipation (L + N + 1)", tombee["pas_fin"], 10)
            t9, t10 = trame(fausse, 9), trame(fausse, 10)
            if t9 is not None:
                controle("S56 : éloignement de B5 de sa place à la fin du pas 9 (écrit : 1,72 m) (m)",
                         D.dist(t9["b5"], b5), 1.72, 0.05, 2)
                noter("S56, B5 part à tort : à la fin du pas 9 il est en %s, à %s m de sa place, à %s m de C, à %s m/s"
                      % (D.ecrire(t9["b5"]), fr(D.dist(t9["b5"], b5), 2), fr(D.dist(t9["b5"], fausse["marque"]["c"]), 2), fr(t9["v5"], 2)))
            if t10 is not None:
                controle_vrai("S56 : au pas 10 il redevient un joueur ordinaire (motif « %s »)" % t10["motif5"], t10["motif5"] == "marquage")
                controle("S56 : u de sa place de marquage au pas 10", D.uv(t10["cible5"])[0], 56.16, 0.011, 2)
                controle("S56 : v de sa place de marquage au pas 10", D.uv(t10["cible5"])[1], 1.03, 0.011, 2)
            poses = [t["pas"] for t in fausse["trames"] if t["pas"] >= 10 and t["motif5"] == "marquage" and D.dist(t["b5"], t["cible5"]) <= 1e-9]
            noter("S56, B5 part à tort : décisions de A7 : %s ; B5 est posé à sa place de marquage %s ; %s"
                  % (" ; ".join("pas %d %s" % (d["pas"], d["choix"]) for d in fausse["decisions"]),
                     "au pas %d" % poses[0] if poses else "jamais avant la fin de la scène",
                     "scène jouée jusqu'au pas %d" % fausse["trames"][-1]["pas"] if fausse["sortie"] is None
                     else "A7 entre dans le rayon de sortie de B5 au pas %d (R75 : suite non jouée)" % fausse["sortie"]))

    # ------------------------------------------------------------------ 5. S56 reposée le 2026-12-15 (point 99)
    print()
    print("5. S56 reposée le 2026-12-15 (point 99) : places au centimètre, B5 en (54 ; 1,46) à 0 d'anticipation ; `fort` "
          "(54 ; 1,99) à 100 ; test 4 (54 ; 1,68) à 50 ; variante `s56-part` (tirages de lecture imposés). A10 au cran 1 de "
          "rayon_liberte : il ne se démarque pas (ce programme le garde à sa place jusqu'à la frappe).")
    rmax = R["placement.rayon_liberte_max"]
    controle("R27 : rayon de liberté au cran 1 (m) : A10 garde sa place", rmax * (1 - 1) / 4.0, 0.0, 1e-12)
    noter("R27 : au cran 3 (S56 du 14), le rayon de liberté vaut %s m : c'est par lui que A10 se démarquait" % fr(rmax * 2 / 4.0, 1))
    places = {0: 1.46, 50: 1.68, 100: 1.99}
    u_passe, u_autres, u_i = 0.999, 0.0, 0.999
    gardes = {}
    for codee in (True, False):
        nom_r = regle(codee)
        print("   ---- %s ----" % nom_r)
        b5 = D.jr(54.0, places[0])
        s = lire("S56 (%s)" % nom_r, a7, a10, b5, 0, 100, qualite_du_porteur=100)
        moyen = lire("test 4 à 50 (%s)" % nom_r, a7, a10, D.jr(54.0, places[50]), 50, 100, qualite_du_porteur=100)
        fort = lire("S56 fort (%s)" % nom_r, a7, a10, D.jr(54.0, places[100]), 100, 100, qualite_du_porteur=100)
        gardes[codee] = (s, moyen, fort)
        i = s["i_passe"]
        n_passe = s["notes"][i]
        n_conduite = s["notes"][s["noms"].index("conduite vers le but")]
        n_tempo = s["notes"][s["noms"].index("temporisation")]
        # Tour 2 (correction) : lu au centième, meilleur point (54,27 ; 0), ballon à 1,13 s : 0,180 → 0,1625 (à la main).
        controle("S56 (%s) : retard de B5 au centimètre (règle codée, moteur du 14 : 0,180 ; tour 2 : 0,1625) (s)" % nom_r,
                 s["retard"], 0.180 if codee else 0.1625, 0.0015, 4)
        controle_vrai("S56 (%s) : retard de 2.2f et retard à la coupe : le même nombre ici (meilleur point en amont de W)" % nom_r,
                      s["retard_coupe"] is not None and abs(s["retard"] - s["retard_coupe"]) <= 1e-9)
        controle("S56 (%s) : fermeture f (règle codée 0,40 ; tour 2 0,458)" % nom_r,
                 borner(1.0 - s["retard"] / R["passe.marge_ligne"], 0.0, 1.0), 0.40 if codee else 0.458, 0.005, 3)
        controle("S56 (%s) : note de la conduite dans l'axe" % nom_r, n_conduite, 0.0402, 0.00006, 4)
        controle_vrai("S56 (%s) : A7 conduit vers le but au pas 2 sur toute graine (retenu : %s)" % (nom_r, s["choix"]),
                      s["choix"] == "conduite vers le but" and s["bruit_du_porteur"] == 0.0)
        controle_vrai("S56 (%s) : B5 est candidat (0 < retard à la coupe ≤ 0,8 s)" % nom_r, s["candidat"])
        controle_vrai("S56 (%s) : l'intégrale et les 200 000 tirages donnent la même chance, à 0,005 près" % nom_r,
                      abs(s["p_part"] - s["tiree"]) <= 0.005)
        coupe6 = s["coupe"]
        controle_vrai("S56 (%s) : point de coupe C en (52,88 ; 0), point Q_10 (calculé : %s)"
                      % (nom_r, "aucun" if coupe6 is None else "%s, Q_%d" % (D.ecrire(coupe6[2]), coupe6[0])),
                      coupe6 is not None and coupe6[0] == 10 and abs(D.uv(coupe6[2])[0] - 52.88) <= 0.006)
        if codee:
            controle("S56 (règle codée) : note de la passe au sol vers A10", n_passe, 0.0377, 0.0001, 4)
            controle("S56 (règle codée) : chance d'un départ à tort", s["p_part"], 0.0198, 0.0003, 4)
            controle("S56 (règle codée) : départs attendus sur trois cents graines (« 6 »)", 300.0 * s["p_part"], 5.94, 0.15, 2)
            controle("S56 (règle codée) : chance qu'une série de cent graines n'en montre aucun (« une sur sept »)",
                     (1.0 - s["p_part"]) ** 100, 1.0 / 7.0, 0.012, 3)
            controle("S56 (règle codée) : chance que trois cents graines n'en montrent aucun (« une sur quatre cents »)",
                     (1.0 - s["p_part"]) ** 300, 1.0 / 400.0, 0.0006, 4)
            controle("S56 fort (règle codée) : note de la passe (écrit ≈ 0,0384)", fort["notes"][fort["i_passe"]], 0.0384, 0.00015, 4)
        else:
            pr56 = passeur_ligne.pression_reception(a7, a10, a10, [b5], ARRIVEE)
            controle("S56 (correction du 15) : terme de réception pr (B5 à %s m de W)" % fr(D.dist(b5, w), 2), pr56, 0.38, 0.003, 3)
            controle("S56 (correction du 15) : note de la passe (tour 1 : 0,0273 ; tour 2, à la main : 0,0233)", n_passe, 0.0233, 0.0003, 4)
            controle_vrai("S56 (correction du 15) : passe sous la temporisation et la conduite (%s < %s < %s)"
                          % (fr(n_passe, 4), fr(n_tempo, 4), fr(n_conduite, 4)), n_passe < n_tempo < n_conduite)
            controle_vrai("S56 (correction du 15) : la chance d'un départ à tort baisse (%s contre %s)"
                          % (fr(s["p_part"], 4), fr(gardes[True][0]["p_part"], 4)), s["p_part"] < gardes[True][0]["p_part"])
            controle("S56 fort (correction du 15) : note de la passe (tour 1 : 0,0304 ; tour 2, à la main : 0,0280)",
                     fort["notes"][fort["i_passe"]], 0.0280, 0.0004, 4)
            controle("S56 (correction du 15, tour 2) : chance d'un départ à tort (à la main : 0,0015 ; lue en tête 0,029)",
                     s["p_part"], 0.0015, 0.0005, 4)
        noter("S56 (%s) : passe %s, conduite %s, temporisation %s ; chance d'un départ à tort %s (%s sur cent graines, "
              "fourchette %d à %d ; aucune une série de cent sur %s)"
              % (nom_r, fr(n_passe, 4), fr(n_conduite, 4), fr(n_tempo, 4), fr(s["p_part"], 4), fr(s["attendu"], 1), s["bas"],
                 s["haut"], "∞" if s["p_part"] <= 0.0 else fr(1.0 / max(1e-12, (1.0 - s["p_part"]) ** 100), 1)))
        controle_vrai("S56 fort (%s) : A7 conduit, B5 candidat, aucun départ" % nom_r,
                      fort["choix"] == "conduite vers le but" and fort["candidat"] and fort["p_part"] == 0.0 and fort["tiree"] == 0.0)

        # Test de sens 4 aux places du centimètre.
        trois = [s, moyen, fort]
        noter("Test 4 (%s), places (54 ; 1,46 / 1,68 / 1,99) : retards %s ; notes de la passe %s ; chances %s"
              % (nom_r, " ; ".join(ecrire_retard(lu["retard"]) for lu in trois),
                 " ; ".join(fr(lu["notes"][lu["i_passe"]], 4) for lu in trois), " ; ".join(fr(lu["p_part"], 4) for lu in trois)))
        controle_vrai("test 4 (%s) : B5 candidat aux trois places" % nom_r, all(lu["candidat"] for lu in trois))
        controle_vrai("test 4 (%s) : la chance de partir ne monte jamais quand l'anticipation monte" % nom_r,
                      trois[0]["p_part"] >= trois[1]["p_part"] >= trois[2]["p_part"])
        if codee:
            # « À retard égal » au centimètre : les places de même retard que (54 ; 1,46), arrondies au centimètre.
            v50 = place_a_retard(a7, a10, 54.0, D.reaction_en_secondes(50), s["retard"])
            v100 = place_a_retard(a7, a10, 54.0, D.reaction_en_secondes(100), s["retard"])
            controle_vrai("test 4 : place de même retard que (54 ; 1,46) à 50, au centimètre : (54 ; 1,67) à la main, pas 1,68 "
                          "(calculé %s)" % ("—" if v50 is None else fr(v50, 3)), v50 is not None and round(v50, 2) == 1.67)
            controle_vrai("test 4 et `fort` : place de même retard à 100, au centimètre : (54 ; 1,98) à la main, pas 1,99 "
                          "(calculé %s)" % ("—" if v100 is None else fr(v100, 3)), v100 is not None and round(v100, 2) == 1.98)
            ecart_retards = max(lu["retard"] for lu in trois) - min(lu["retard"] for lu in trois)
            noter("Test 4 (règle codée) : aux places 1,46 / 1,68 / 1,99 les retards s'écartent de %s s (à la main : 0,0034)"
                  % fr(ecart_retards, 4))
        else:
            # Avec le terme de réception, les trois places n'ont plus les mêmes notes (pr dépend de la place) : le test 4
            # se rejoue sur les MÊMES notes (celles de S56), seul le bruit de lecture changeant (proposition, à valider).
            memes = [chance_de_partir(s["notes"], i, bruit_de_lecture(a))[2] for a in (0, 50, 100)]
            noter("Test 4 sur les notes de S56 (correction du 15), anticipation 0 / 50 / 100 : chances %s"
                  % " ; ".join(fr(c, 4) for c in memes))
            controle_vrai("test 4 sur les mêmes notes : la chance ne monte jamais, et vaut 0 à 100",
                          memes[0] >= memes[1] >= memes[2] and memes[2] == 0.0)

        # Variante s56-part : tirages imposés.
        cause, lue_passe, lue_autres, avance = lecture_imposee(s["notes"], i, s["bruit"], u_passe, u_autres, u_i)
        print("   s56-part (%s) : passe lue %s, plus haute des autres %s, avance lue %s : cause « %s »"
              % (nom_r, fr(lue_passe, 4), fr(lue_autres, 4), fr(avance, 4), cause))
        controle_vrai("s56-part (%s) : B5 part, cause « evidente »" % nom_r, cause == "evidente" and s["candidat"])
        controle("s56-part (%s) : plus haute des autres notes lues" % nom_r, lue_autres, 0.0202, 0.0001, 4)
        controle("s56-part (%s) : note lue de la passe (tour 1 : 0,0472 ; tour 2, à la main : 0,0433)" % nom_r, lue_passe,
                 0.0577 if codee else 0.0433, 0.0003, 4)
        controle_vrai("s56-part (%s) : avance lue au moins lecture.ecart_evident (calculé %s)" % (nom_r, fr(avance, 4)),
                      avance >= ECART_EVIDENT)

        # Les scènes jouées.
        calme = jouer(54.0, places[0], 0, False)
        montrer("S56 (%s), B5 ne part pas" % nom_r, calme)
        dire_les_lectures(calme)
        t1 = trame(calme, 1)
        controle("S56 (%s), sans départ : u de la cible de marquage (R78)" % nom_r, D.uv(t1["cible5"])[0], 56.16, 0.011, 2)
        controle("S56 (%s), sans départ : v de cette cible (0,7 × 1,46)" % nom_r, D.uv(t1["cible5"])[1], 1.02, 0.011, 2)
        for pas in (2, 7, 12, 17):
            d = [x for x in calme["decisions"] if x["pas"] == pas]
            controle_vrai("S56 (%s), sans départ : A7 conduit au pas %d (calculé : %s)" % (nom_r, pas, d[0]["choix"] if d else "pas non joué"),
                          bool(d) and d[0]["choix"].startswith("conduite"))
        for pas in (6, 11, 16):
            lu = [x for x in calme["lectures"] if x["pas"] == pas]
            controle_vrai("S56 (%s), sans départ : à la relecture du pas %d, chance de partir sous 0,001 (%s)"
                          % (nom_r, pas, fr(lu[0]["p_part"], 5) if lu else "pas de lecture"), bool(lu) and lu[0]["p_part"] < 0.001)
        noter("S56 (%s), B5 ne part pas : décisions de A7 : %s ; %s"
              % (nom_r, " ; ".join("pas %d %s" % (d["pas"], d["choix"]) for d in calme["decisions"]),
                 "scène jouée jusqu'au pas %d" % calme["trames"][-1]["pas"] if calme["sortie"] is None
                 else "A7 entre dans le rayon de sortie de B5 au pas %d" % calme["sortie"]))

        fausse = jouer(54.0, places[0], 0, True)
        montrer("s56-part (%s), B5 part à tort" % nom_r, fausse)
        dire_les_lectures(fausse)
        controle_vrai("s56-part (%s) : marque au pas 1 vers C (52,88 ; 0)" % nom_r,
                      fausse["marque"] is not None and coupe6 is not None and D.dist(fausse["marque"]["c"], coupe6[2]) <= 1e-9)
        if fausse["marque"] is not None:
            controle("s56-part (%s) : dernier pas avec le motif « anticipation »" % nom_r, fausse["marque"]["dernier"], 9)
            controle_vrai("s56-part (%s) : motif « anticipation » à chaque pas de 1 à 9, aucune passe de A7" % nom_r,
                          all(trame(fausse, p) is not None and trame(fausse, p)["motif5"] == "anticipation" for p in range(1, 10))
                          and (fausse["frappe"] is None or fausse["frappe"] > 9))
            tombee = fausse["tombee"]
            controle_vrai("s56-part (%s) : issue « fausse », pas_fin 10" % nom_r,
                          tombee is not None and tombee["issue"] == "fausse" and tombee["pas_fin"] == 10)
            t9 = trame(fausse, 9)
            if t9 is not None:
                controle("s56-part (%s) : u de B5 à la fin du pas 9 (écrit : 52,95)" % nom_r, D.uv(t9["b5"])[0], 52.95, 0.03, 2)
                controle("s56-part (%s) : v de B5 à la fin du pas 9 (écrit : 0,10)" % nom_r, D.uv(t9["b5"])[1], 0.10, 0.03, 2)
                controle("s56-part (%s) : éloignement de sa place (écrit : 1,72 m)" % nom_r, D.dist(t9["b5"], b5), 1.72, 0.05, 2)
            t10 = trame(fausse, 10)
            controle_vrai("s56-part (%s) : au pas 10 il redevient un joueur ordinaire (motif « %s »)"
                          % (nom_r, t10["motif5"] if t10 else "pas non joué"), t10 is not None and t10["motif5"] == "marquage")
        noter("s56-part (%s) : décisions de A7 : %s ; %s"
              % (nom_r, " ; ".join("pas %d %s" % (d["pas"], d["choix"]) for d in fausse["decisions"]),
                 "scène jouée jusqu'au pas %d" % fausse["trames"][-1]["pas"] if fausse["sortie"] is None
                 else "A7 entre dans le rayon de sortie de B5 au pas %d (R75 : suite non jouée)" % fausse["sortie"]))
    regle(False)

    # ------------------------------------------------------------------ fin
    print()
    if course.ECARTS == 0:
        print("VALEURS À REPORTER dans specs/moteur-de-match/01-etapes-1-2.md (lignes S53 à S56 du tableau des situations) :")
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
