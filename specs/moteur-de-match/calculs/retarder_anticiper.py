#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Retarder avant de tacler, revenir côté but, anticiper une passe (R102 à R105) : calcul pas par pas (0,1 s) des
valeurs attendues de specs/moteur-de-match/01-etapes-1-2.md pour les situations S53, S54, S55 et S56.

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/retarder_anticiper.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise defense.py (R75, R76, R80 à R83, R32 à R47),
course.py (R8), ballon.py (fourchettes) et passeur_ligne.py (trajectoire prévue et durée de course de la tâche 2.2f).

D'où viennent les valeurs : jeu/donnees/reglages/agents.json. Les cinq valeurs nouvelles (retard.distance_couverture,
retour.marge, lecture.ecart_evident, lecture.bruit, lecture.chance_intuition) n'y sont pas encore : le programme prend
celles du fichier si elles y sont, sinon les valeurs de départ du tableau des valeurs (8 m ; 2 m ; 0,02 ; 0,02 ; 0,05).

Ce qu'on doit voir : en dernière ligne « RÉSULTAT : aucun écart », ou la liste des lignes ÉCART à rendre à
design-tactique. Deux sortes de lignes :
- CONFORME / ÉCART : un nombre écrit dans la spécification (lignes S53 à S56 du tableau des situations, tests de sens
  sous R105), comparé à ce que le programme calcule ;
- À REPORTER : ce que personne ne pouvait calculer à la main (courses, point de coupe, comptes de graines).

ÉTAT AU 2026-12-13, À LIRE : écrit par design-technique, qui n'a aucun outil pour exécuter un programme.
La première version a été lancée par le CEO (retarder_anticiper-sortie.txt : « 6 ÉCART(S) », tous des nombres faits à
la main ; design-tactique les a remplacés par ceux du programme au tour 4).
CETTE VERSION (tour 4, même jour) N'A JAMAIS ÉTÉ LANCÉE. Ce qui a changé :
- S53 : le défenseur désigné qui n'est ni couvert ni dernier vise le point de cadrage, même si son option est
  « presser » (R102 corrigée, point de fond (c)) : A4 reste en (48 ; 0), à 2 m du porteur ;
- S54, S55, S56 : les nombres « écrits » sont ceux de la première sortie, reportés dans la spécification au tour 4 :
  aucune ligne ÉCART n'est donc attendue ; une ligne ÉCART voudrait dire que cette retouche a cassé quelque chose ;
- test de sens 4 : joué à retard égal (point de fond (d)) ; le programme cherche la place de B5 à 50 d'anticipation.
Si le programme s'arrête sur une erreur Python, rendre le message à design-technique. En cas d'ÉCART, le programme
fait foi, sauf erreur de programme.

Les comptes de graines, dits tels quels. Le programme ne rejoue PAS le hasard du moteur (flux « decision » de
Hasard.cs) : il calcule la CHANCE exacte que B5 parte à un pas de lecture (intégrale sur le bruit de lecture de R104,
toutes les options du porteur comptées, pas seulement deux), la contrôle par 200 000 tirages du hasard de Python (graine
fixe : même sortie à chaque lancement), puis donne le nombre attendu sur 20 ou 100 graines et la fourchette où l'on
tombe 96 fois sur 100. Les graines réelles du moteur donneront un nombre dans cette fourchette, pas ce nombre exact.

Les lectures que ce programme suppose (écrites dans la spécification le 2026-12-13, précisions de design-technique) :
- R102 : (a) et (b) se lisent sur le u de l'équipe qui défend ; un partenaire au même u que le porteur n'est pas
  « côté but » : il ne couvre pas et n'empêche pas d'être « dernier » ;
- R103 : la marge se retire du u du ballon dans le repère de l'équipe qui défend ;
- R104, retard e_J : celui de passeur_ligne.py, avec la réaction propre de J (0,8 / 0,7 / 0,6 s à 0 / 50 / 100) ;
- R104, point de coupe C : « durée de course » = le temps d'accès de 2.2f sans réaction, donc sur la distance moins
  controle.rayon (lecture A). La lecture B (course jusqu'au point même) est affichée à côté, pour comparaison ;
- R104 : tout se lit sur l'état du pas L (usure de la temporisation comprise : nulle ici, possession de 1 pas) ;
- le ballon frappé au pas F est au point Q_k à la fin du pas F + k − 1 (il roule dès le pas de la frappe, comme dans
  defense.py pour la passe lobée).

Limites, dites telles quelles : dans S55, la suite de la passe n'est pas rejouée avec R57 (point d'accès lancé,
attendre ou attaquer, erreur de frappe) : B5 court vers C avec le freinage de R8 du pas 1 jusqu'au contact, le ballon
suit la trajectoire sans erreur. Le pas et le lieu du contact sont donc un ordre de grandeur, pas une valeur de test.
Dans S53 et S54 le porteur est figé : rien n'est tiré. Attributs à 50 et curseurs au cran 3, sauf écart écrit.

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
ACCELERATION_50 = R["deplacement.acceleration_plancher"] + 0.5 * R["deplacement.acceleration_etendue"]
VITESSE_50 = R["deplacement.vitesse_plancher"] + 0.5 * R["deplacement.vitesse_etendue"]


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

def retard(porteur, d_point, receveur, adversaire, reaction):
    """
    Le retard e de la tâche 2.2f (« La ligne lue au temps »), avec la réaction donnée. None si l'adversaire est
    « dans ses jambes ». Même calcul que passeur_ligne.fermeture_nouvelle, qui porte la réaction 0,7 s en dur.
    """
    if passeur_ligne.dseg(adversaire, porteur, d_point) <= R["controle.rayon_surpris"]:
        return None
    points, (t_d, arrivee), _w0 = passeur_ligne.trajectoire(porteur, d_point, R["passe.vitesse_arrivee"])
    e = float("inf")
    for t, q in points:
        e = min(e, acces(adversaire, q, reaction) - t)
    da = min(D.dist(adversaire, arrivee), D.dist(adversaire, receveur))
    return min(e, reaction + duree(max(0.0, da - RAYON)) - t_d)


def notes_sans_bruit(p_por, partenaires, adversaires, reactions):
    """
    Les notes sans bruit du porteur (R32 à R47), par defense.options_du_porteur, où la fermeture d'une passe au sol
    se lit avec la réaction propre de chaque adversaire. « reactions » : une réaction par adversaire, même ordre.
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
        options, _non, _pi = D.options_du_porteur(p_por, partenaires, adversaires, t=1)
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


def bruit_de_lecture(anticipation):
    return BRUIT_LECTURE * (1.0 - D.n(anticipation))


def place_a_retard(porteur, receveur, u, reaction, retard_voulu, v_bas=1.0, v_haut=7.0):
    """
    Test de sens 4 (tour 4) : le v où un défenseur placé en (u ; v), de réaction donnée, a le retard voulu sur la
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


def point_de_coupe(porteur, d_point, position, avec_rayon=True):
    """
    R104, « le départ » : le premier point Q_k de la trajectoire prévue où la durée de course de J, départ arrêté,
    sans réaction, est au plus le temps du ballon ; à défaut l'arrivée. Rend (k ou None, temps du ballon, point, course).
    """
    points, (t_d, arrivee), _w0 = passeur_ligne.trajectoire(porteur, d_point, R["passe.vitesse_arrivee"])
    for k, (t, q) in enumerate(points, start=1):
        c = duree(max(0.0, D.dist(position, q) - (RAYON if avec_rayon else 0.0)))
        if c <= t:
            return k, t, q, c
    return None, t_d, arrivee, duree(max(0.0, D.dist(position, arrivee) - (RAYON if avec_rayon else 0.0)))


def lire(nom, p_por, a10, b5, anticipation, graines, qualite_du_porteur=50):
    """Toute la lecture de R104 pour un défenseur B5 et un receveur A10. Affiche, et rend un dictionnaire."""
    reaction = D.reaction_en_secondes(anticipation)
    options = notes_sans_bruit(p_por, [(10, a10)], [b5], [reaction])
    noms = [o[0] for o in options]
    notes = [o[1] for o in options]
    i_passe = noms.index("passe au sol vers A10")
    e = retard(p_por, a10, a10, b5, reaction)
    candidat = e is not None and 0.0 < e <= reaction
    bruit = bruit_de_lecture(anticipation)
    print("   %s : B5 en %s, « anticipation » %d (réaction %s s, bruit de lecture ± %s par note)"
          % (nom, D.ecrire(b5), anticipation, fr(reaction, 1), fr(bruit, 4)))
    for o in options:
        print("     %-32s %s" % (o[0], fr(o[1], 4)))
    print("     retard de B5 : %s ; candidat : %s" % ("dans ses jambes" if e is None else fr(e, 3) + " s", "oui" if candidat else "non"))
    r = {"options": options, "noms": noms, "notes": notes, "i_passe": i_passe, "retard": e, "candidat": candidat,
         "reaction": reaction, "bruit": bruit, "choix": D.meilleure(options)[0],
         "avance": notes[i_passe] - max(nt for i, nt in enumerate(notes) if i != i_passe)}
    if candidat:
        p_evidente, p_tete, p_part = chance_de_partir(notes, i_passe, bruit)
        tiree = part_tiree(notes, i_passe, bruit)
    else:
        p_evidente = p_tete = p_part = tiree = 0.0                              # pas candidat : aucune lecture, aucun tirage
    bas, haut = D.ballon.fourchette(graines, borner(p_part, 0.0, 1.0))
    r.update({"p_evidente": p_evidente, "p_tete": p_tete, "p_part": p_part, "tiree": tiree, "bas": bas, "haut": haut,
              "attendu": graines * p_part})
    print("     chance que B5 parte à la lecture du pas 1 : %s (évidente %s ; lue en tête %s ; par 200 000 tirages : %s)"
          % (fr(p_part, 4), fr(p_evidente, 4), fr(p_tete, 4), fr(tiree, 4)))
    print("     sur %d graines : %s départs attendus, fourchette %d à %d" % (graines, fr(r["attendu"], 1), bas, haut))
    # Bruit propre du porteur (R48, sans pression) : ± decision.bruit × (1 − n(qualite_decision)).
    r["bruit_du_porteur"] = R["decision.bruit"] * (1.0 - D.n(qualite_du_porteur))
    return r


def courir(j, cible, nombre_de_pas):
    """Fait courir j vers « cible » (allure 1, freinage de R8) pendant « nombre_de_pas » pas. Rend ses positions."""
    positions = []
    for _ in range(nombre_de_pas):
        course.pas_nouveau(j, cible, 1.0, 105.0, 68.0)
        positions.append(D.ou(j))
    return positions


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

    # ------------------------------------------------------------------ 3. S55
    print()
    print("3. S55 « anticipation-passe » (R104, R105) : A7 en (40 ; 0), ballon aux pieds au pas 0 ; A10 en (59,21 ; 0) ; "
          "B5 en (59,21 ; 5). Lecture au pas 1, décision de A7 au pas 2.")
    a7, a10, b5 = D.jr(40.0, 0.0), D.jr(59.21, 0.0), D.jr(59.21, 5.0)
    controle("S55 : premier pas de décision de A7 (controle.delai)", int(R["controle.delai"]), 2)
    points, (t_d, _arrivee), w0 = passeur_ligne.trajectoire(a7, a10, R["passe.vitesse_arrivee"])
    controle("S55 : temps du ballon jusqu'à A10 (s)", t_d, 1.638, 0.001)
    # Mon calcul du retard et celui de passeur_ligne.py doivent être les mêmes à 50 d'anticipation.
    f_temoin, e_temoin, _ou = passeur_ligne.fermeture_nouvelle(a7, a10, a10, b5, arrivee=R["passe.vitesse_arrivee"],
                                                               marge=R["passe.marge_ligne"])
    controle("S55 : retard de B5 selon passeur_ligne.py (s)", e_temoin, 0.476, 0.001)
    s55 = lire("S55", a7, a10, b5, 50, 20)
    controle("S55 : retard de B5, calcul de ce programme (s)", s55["retard"], 0.476, 0.001)
    controle_vrai("S55 : les deux calculs du retard donnent le même nombre", abs(s55["retard"] - e_temoin) <= 1e-9)
    controle_vrai("S55 : la ligne est ouverte pour A7 (retard au-dessus de passe.marge_ligne)", f_temoin == 0.0)
    controle_vrai("S55 : cinq options, sans passe lobée (19,21 m, sous passe.lobee_distance_min) : %s" % ", ".join(s55["noms"]),
                  s55["noms"] == ["passe au sol vers A10", "conduite vers le but", "conduite vers les v positifs",
                                  "conduite vers les v négatifs", "temporisation"])
    controle("S55 : note de la passe au sol vers A10", s55["notes"][s55["i_passe"]], 0.0653, 0.00006, 4)
    if len(s55["notes"]) == 5:
        controle("S55 : note de la conduite dans l'axe", s55["notes"][1], 0.0402, 0.00006, 4)
        controle("S55 : note de la conduite vers les v positifs", s55["notes"][2], 0.0367, 0.00006, 4)
        controle("S55 : note de la conduite vers les v négatifs", s55["notes"][3], 0.0367, 0.00006, 4)
        controle("S55 : note de la temporisation", s55["notes"][4], 0.0295, 0.00006, 4)
    controle("S55 : avance réelle de la passe", s55["avance"], 0.0251, 0.0001, 4)
    controle_vrai("S55 : l'avance est au moins lecture.ecart_evident", s55["avance"] >= ECART_EVIDENT)
    controle_vrai("S55 : B5 est candidat (0 < retard ≤ réaction)", s55["candidat"])
    controle("S55 : course de B5 jusqu'à portée de l'arrivée, départ arrêté (s)", duree(D.dist(b5, a10) - RAYON), 1.414, 0.001)
    controle("S55 : avance de B5 sur le ballon s'il part sans attendre (s)", t_d - duree(D.dist(b5, a10) - RAYON), 0.224, 0.001)
    controle("S55 : bruit de A7 par note", s55["bruit_du_porteur"], 0.005, 1e-9)
    controle_vrai("S55 : A7 passe à A10 sur toute graine (deux fois son bruit sous l'avance)",
                  s55["choix"] == "passe au sol vers A10" and 2.0 * s55["bruit_du_porteur"] < s55["avance"])
    controle_vrai("S55 : l'intégrale et les 200 000 tirages donnent la même chance, à 0,005 près",
                  abs(s55["p_part"] - s55["tiree"]) <= 0.005)
    controle("S55 : chance que B5 parte", s55["p_part"], 0.623, 0.001)
    controle("S55 : départs attendus de B5 sur 20 graines", s55["attendu"], 12.5, 0.05, 1)
    controle_vrai("S55 : fourchette sur 20 graines : 8 à 17 (calculé %d à %d)" % (s55["bas"], s55["haut"]),
                  (s55["bas"], s55["haut"]) == (8, 17))

    fort = lire("S55, variante fort", a7, a10, b5, 90, 20)
    controle("variante fort : bruit de lecture par note", fort["bruit"], 0.002, 1e-9)
    controle_vrai("variante fort : B5 part sur toute graine (20 sur 20)", fort["p_part"] >= 1.0 - 1e-9)

    k, t_c, c, c_course = point_de_coupe(a7, a10, b5)
    kb, t_cb, cb, cb_course = point_de_coupe(a7, a10, b5, avec_rayon=False)
    print("   S55 : point de coupe C de B5 (lecture A, à controle.rayon près) : %s, %s ; ballon %s s, course %s s"
          % (D.ecrire(c), "arrivée D" if k is None else "point Q_%d" % k, fr(t_c), fr(c_course)))
    controle_vrai("S55 : le point de coupe est (57,95 ; 0), point Q_15", k == 15 and D.dist(c, D.jr(57.95, 0.0)) <= 0.006)
    noter("S55 : pour comparaison, lecture B (course jusqu'au point même) : %s, %s ; ballon %s s, course %s s"
          % (D.ecrire(cb), "arrivée D" if kb is None else "point Q_%d" % kb, fr(t_cb), fr(cb_course)))
    coureur = D.joueur("B", 5, 59.21, 5.0)
    positions = courir(coureur, c, 1)
    controle("S55 : déplacement de B5 au pas 1, avant la décision de A7 (m)", D.dist(positions[0], b5), 0.05, 0.005)
    # Suite, ordre de grandeur : frappe au pas 2, ballon en Q_k à la fin du pas 1 + k ; B5 court vers C depuis le pas 1.
    contact = None
    for pas in range(2, 2 + len(points) + 1):
        positions += courir(coureur, c, 1)
        rang = pas - 1                                                         # Q_rang à la fin de ce pas
        ballon_ici = points[rang - 1][1] if rang <= len(points) else a10
        if D.dist(D.ou(coureur), ballon_ici) <= RAYON + 1e-9:
            contact = (pas, ballon_ici)
            break
    if contact is None:
        noter("S55 : ordre de grandeur de la coupe : B5, courant vers C, n'est jamais à portée du ballon avant A10 "
              "(A10 l'a au pas %d). À RENDRE à design-tactique : la scène ne montrerait pas d'interception." % (2 + len(points)))
    else:
        noter("S55 : ordre de grandeur de la coupe (sans R57 ni erreur de frappe) : B5 est à portée du ballon au pas %d, "
              "ballon en %s, à %s m devant A10 ; sans lui, A10 aurait le ballon au pas %d"
              % (contact[0], D.ecrire(contact[1]), fr(D.dist(contact[1], a10), 2), 2 + len(points)))
    controle("S55 : pas où B5 est à portée du ballon (ordre de grandeur)", None if contact is None else contact[0], 16)
    if contact is not None:
        controle("S55 : distance de ce point à A10 (m)", D.dist(contact[1], a10), 1.26, 0.005, 2)
    controle("S55 : pas où A10 aurait eu le ballon sans B5", 2 + len(points), 18)

    print("   Test de sens 7 (« déjà à l'heure, trop loin ») :")
    e2 = retard(a7, a10, a10, D.jr(59.21, 2.0), reaction_50)
    e8 = retard(a7, a10, a10, D.jr(59.21, 8.0), reaction_50)
    controle_vrai("B5 à 2 m du receveur : retard %s s, nul ou négatif, aucune lecture" % fr(e2), e2 <= 0.0)
    controle_vrai("B5 à 8 m du receveur : retard %s s, au-dessus de sa réaction, aucune lecture" % fr(e8), e8 > reaction_50)

    # ------------------------------------------------------------------ 4. S56
    print()
    print("4. S56 « anticipation-ratee » : comme S55, A7 à 100 de qualite_decision, B5 à 0 d'anticipation en (59,21 ; 3,08)")
    b5 = D.jr(59.21, 3.08)
    s56 = lire("S56", a7, a10, b5, 0, 100, qualite_du_porteur=100)
    controle("S56 : retard de B5 (s)", s56["retard"], 0.182, 0.001)
    controle("S56 : fermeture f de la ligne vue par A7", borner(1.0 - s56["retard"] / R["passe.marge_ligne"], 0.0, 1.0), 0.393, 0.001)
    controle("S56 : note de la passe au sol vers A10", s56["notes"][s56["i_passe"]], 0.0382, 0.00006, 4)
    controle("S56 : note de la conduite dans l'axe", s56["notes"][s56["noms"].index("conduite vers le but")], 0.0402, 0.00006, 4)
    controle("S56 : bruit de A7 (qualite_decision 100)", s56["bruit_du_porteur"], 0.0, 1e-12)
    controle_vrai("S56 : A7 conduit vers le but sur toute graine (retenu : %s)" % s56["choix"], s56["choix"] == "conduite vers le but")
    controle_vrai("S56 : B5 est candidat (0 < retard ≤ 0,8 s)", s56["candidat"])
    controle("S56 : bruit de lecture de B5 par note", s56["bruit"], 0.02, 1e-9, 2)
    controle_vrai("S56 : l'intégrale et les 200 000 tirages donnent la même chance, à 0,005 près",
                  abs(s56["p_part"] - s56["tiree"]) <= 0.005)
    controle("S56 : chance que B5 parte à tort", s56["p_part"], 0.0217, 0.00006, 4)
    controle("S56 : dont « évidente »", s56["p_evidente"], 0.0102, 0.00006, 4)
    controle("S56 : dont « intuition »", s56["p_part"] - s56["p_evidente"], 0.0116, 0.00011, 4)
    controle("S56 : départs attendus sur cent graines", s56["attendu"], 2.2, 0.05, 1)
    controle_vrai("S56 : fourchette sur cent graines : 0 à 6 (calculé %d à %d)" % (s56["bas"], s56["haut"]),
                  (s56["bas"], s56["haut"]) == (0, 6))
    aucun_100 = (1.0 - s56["p_part"]) ** 100
    aucun_300 = (1.0 - s56["p_part"]) ** 300
    controle("S56 : chance qu'une série de cent graines ne montre aucun départ (« une sur neuf »)", aucun_100, 0.11, 0.005, 2)
    controle("S56 : départs attendus sur trois cents graines", 300.0 * s56["p_part"], 6.5, 0.05, 1)
    controle_vrai("S56 : trois cents graines sans aucun départ : une fois sur %d (écrit : une fois sur sept cents)"
                  % int(round(1.0 / aucun_300)), 600.0 <= 1.0 / aucun_300 <= 800.0)

    k, t_c, c, c_course = point_de_coupe(a7, a10, b5)
    print("   S56 : point de coupe C de B5 (lecture A) : %s, %s, à %s m de sa place"
          % (D.ecrire(c), "arrivée D" if k is None else "point Q_%d" % k, fr(D.dist(b5, c), 2)))
    controle_vrai("S56 : le point de coupe est (56,99 ; 0)", D.dist(c, D.jr(56.99, 0.0)) <= 0.006)
    controle("S56 : distance du point de coupe à la place de B5 (m)", D.dist(b5, c), 3.79, 0.005, 2)
    n_j = D.reaction_en_pas(0)
    controle("S56 : dernier pas avec le motif anticipation (1 + pas de réaction)", 1 + n_j, 9)
    coureur = D.joueur("B", 5, 59.21, 3.08)
    positions = courir(coureur, c, 1 + n_j)                                    # pas 1 à 9 compris
    eloigne = D.dist(positions[-1], b5)
    controle("S56 : éloignement de B5 de sa place à la fin du pas 9 (m)", eloigne, 2.09, 0.005, 2)
    controle("S56 : vitesse de B5 à la fin du pas 9 (m/s)",
             math.hypot(positions[-1][0] - positions[-2][0], positions[-1][1] - positions[-2][1]) / DT, 4.02, 0.005, 2)
    allure = borner(R["placement.allure_base"] + D.s(3) * R["placement.part_replacement"], R["placement.allure_min"], 1.0)
    retour = D.pas_de_pose(coureur, b5, allure)
    controle("S56 : pas où B5 est de nouveau posé à sa place (place quittée 3,0 s)", None if retour is None else 1 + n_j + retour, 30)

    b5_fort = D.jr(59.21, 3.98)
    fort = lire("S56, variante fort", a7, a10, b5_fort, 100, 100, qualite_du_porteur=100)
    controle("variante fort : retard de B5 (s)", fort["retard"], 0.183, 0.001)
    controle("variante fort : note de la passe au sol vers A10", fort["notes"][fort["i_passe"]], 0.0384, 0.00006, 4)
    controle_vrai("variante fort : A7 conduit vers le but", fort["choix"] == "conduite vers le but")
    controle_vrai("variante fort : B5 ne part sur aucune graine", fort["p_part"] == 0.0 and fort["tiree"] == 0.0)

    # Test de sens 4, tour 4 (point de fond (d)) : à retard égal, donc mêmes notes de A7 ; seul le bruit de lecture change.
    print("   Test de sens 4 (« sens de l'attribut »), à retard égal : B5 placé, pour chaque niveau, là où son retard est")
    print("   celui de S56 (%s s). La chance se compare ; aucun compte de graines." % fr(s56["retard"], 3))
    chances, places = [s56["p_part"]], [3.08]
    for anticipation in (50, 100):
        v = place_a_retard(a7, a10, 59.21, D.reaction_en_secondes(anticipation), s56["retard"])
        places.append(v)
        if v is None:
            chances.append(None)
            continue
        lu = lire("test 4, retard égal", a7, a10, D.jr(59.21, v), anticipation, 100, qualite_du_porteur=100)
        controle("test 4, anticipation %d : retard de B5 en (59,21 ; %s) (s)" % (anticipation, fr(v, 2)), lu["retard"], s56["retard"], 1e-6, 4)
        controle("test 4, anticipation %d : note de la passe (la même qu'à 0)" % anticipation,
                 lu["notes"][lu["i_passe"]], s56["notes"][s56["i_passe"]], 1e-6, 4)
        chances.append(lu["p_part"])
    controle_vrai("test 4 : une place à retard égal existe pour 50 et pour 100", None not in places)
    if None not in places:
        controle("test 4 : place à 100 d'anticipation, v (écrit : 3,98, retard 0,183 s) (m)", places[2], 3.98, 0.02, 2)
        controle_vrai("test 4 : la chance de partir ne monte jamais quand l'anticipation monte (%s)"
                      % " ; ".join(fr(c_, 4) for c_ in chances), chances[0] >= chances[1] >= chances[2])
        controle("test 4 : chance à 100 d'anticipation", chances[2], 0.0, 1e-12, 4)
        noter("Test 4 à retard égal (%s s) : B5 en (59,21 ; 3,08) à 0, (59,21 ; %s) à 50, (59,21 ; %s) à 100 ; chance de partir : %s"
              % (fr(s56["retard"], 3), fr(places[1], 2), fr(places[2], 2), " ; ".join(fr(c_, 4) for c_ in chances)))

    print("   Ancien test 4 (même place pour les trois niveaux) : il reste vrai, mais mesure aussi la réaction.")
    anciennes = [s56["p_part"]]
    for anticipation in (50, 100):
        anciennes.append(lire("ancien test 4", a7, a10, b5, anticipation, 100, qualite_du_porteur=100)["p_part"])
    controle_vrai("ancien test 4 : 0,0217 ; 0 ; 0 (calculé %s)" % " ; ".join(fr(c_, 4) for c_ in anciennes),
                  abs(anciennes[0] - 0.0217) <= 0.00006 and anciennes[1] == 0.0 and anciennes[2] == 0.0)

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
