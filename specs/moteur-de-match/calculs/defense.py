#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Défense et duels (étape 2, tâche 2.0a) : calcul pas par pas (0,1 s) des valeurs attendues de
specs/moteur-de-match/01-etapes-1-2.md pour les situations S29 à S38, pour les quatre situations à geste forcé
(s31-force, s33-force, s34-force, s34-force-surface), et pour S25 et S27 une fois que le gardien provisoire lit
gardien_provisoire.vitesse et gardien_provisoire.acceleration (R68).

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/defense.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise course.py (R8) et ballon.py (R12, R52, R91 à R94).

D'où viennent les valeurs : toutes les valeurs de réglage sont lues dans jeu/donnees/reglages/agents.json. Les
photos viennent de jeu/donnees/tactiques/base-442-pressing-1.json, les joueurs de jeu/donnees/equipes/equipe-a.json.
Le programme contrôle d'abord que course.py et ballon.py, qui portent leurs valeurs en dur, ont bien celles du fichier.

Ce qu'on doit voir : le bloc « VALEURS À REPORTER », puis, en dernière ligne, « RÉSULTAT : aucun écart ».
Deux sortes de lignes :
- CONFORME / ÉCART : une valeur écrite dans la spécification, comparée à ce que le programme calcule ;
- VALEURS À REPORTER : les valeurs que personne ne pouvait calculer à la main (courses de plusieurs dizaines de pas).
  Elles ne sont comparées à rien : ce sont elles qu'il faut reporter dans la spécification.

ÉTAT AU 2026-12-11, À LIRE : écrit par design-technique, qui n'a aucun outil pour exécuter un programme.
Première version lancée par le CEO le 2026-12-11 : « RÉSULTAT : aucun écart » (sortie dans defense-sortie.txt).
RETOUCHÉ ENSUITE, LE MÊME JOUR, ET PAS RELANCÉ DEPUIS (retouches demandées par le CTO après sa relecture) :
- S29 : B4 a « tacle » 40 (décision du CTO) ; l'ancienne mise en place (« tacle » 50) n'est plus jouée que pour mémoire ;
- R21 : 13,125, 26,25, 27,2 et 13,6 sont écrits comme des fractions du terrain (105/8, 105/4, 68 × 0,4, 68/5) ;
- S35 : la course vers le point de chute d'un ballon en l'air se fait AVEC freinage (R57, précision du 2026-12-11,
  tâche 2.1c). L'ancienne règle (sans freinage) est rejouée, pour comparaison, par chute_lobee.py.
AJOUT DU 2026-12-11, APRÈS LA TÂCHE 2.2a2, PAS LANCÉ (à lancer par le CEO) : deux contrôles de la plus grande note
« presser » sur les désignations, S29 (0,291 au pas 16, mesuré par le code) et S31 (0,224 au pas 11, déduit à la main
de la sortie : porteur vu à 4,278 − 0,5 = 3,778 m).
AJOUT DU 2026-12-12, PAS LANCÉ (blocage de la graine 18, consigne du CTO) : partie 9, S43 « blocage » et l'usure de la
temporisation proposée sous R45 ; S40 recalculée avec l'usure (elle ne doit pas changer). Valeurs écrites à la main.
Partie 9 lancée par le CEO le 2026-12-12 : aucun écart.
AJOUT DU 2026-12-12, PAS LANCÉ (consigne du CTO, étape 1) : partie 10, la graine 18 sur les positions réelles du pas 6 780
(memoire/seances/2026-12-12-blocage-et-joueurs-au-ballon/positions-graine-18-pas-6780.txt) : B10, l'écart e de A4 et
le pas de sortie avec l'usure. Valeurs écrites à la main par design-technique.
RETOUCHE DU 2026-12-13 (tâche 2.2f, tech-moteur-ia), LANCÉE : dans options_du_porteur, la fermeture f d'une passe au sol
(R37) se lit au temps, avec fermeture_nouvelle de passeur_ligne.py (sous R38, « La ligne lue au temps »), au lieu de la
distance au segment divisée par passe.couloir_ouvert ; un contrôle vérifie que les valeurs de départ écrites dans
passeur_ligne.py sont celles du fichier de réglage. Résultat : « aucun écart » ; seules changent, dans la partie 10, les
notes des passes de A4 vers A7 (−0,0756 → −0,0933) et A8 (−0,0790 → −0,0966), que B10 ferme davantage ; aucune valeur
contrôlée ne bouge (dans S43, B10 est sur la ligne vers A9 : « dans ses jambes », f = 1 avant comme après).
Les valeurs « écrites » de ces trois retouches sont déduites à la main de la première sortie. En cas d'ÉCART, le
programme fait foi, sauf erreur de programme : rendre la ligne ÉCART à design-technique.

Les lectures que ce programme suppose (elles sont écrites sous R75, R76, R80, R83, R84 et R85, tâche 2.0a) :
- un joueur « déplacé par la situation » est déplacé au début du pas, avant la décision (plan technique) : le
  défenseur lit donc sa position du pas même (« retard 0 »). Le calcul de S32 fait le 2026-12-10 dans course.py
  supposait un pas de retard (« retard 1 ») : il est rejoué ici pour contrôle, puis remplacé ;
- la vitesse d'un joueur déplacé par la situation est celle de son déplacement ;
- désignation au premier pas où il y a un porteur, puis tous les defense.periode pas ; entre deux désignations le
  défenseur garde son option et sa cible suit le porteur à chaque pas ;
- le tacle est essayé à chaque pas où le défenseur désigné voit le porteur à tacle.distance ou moins.

Limites, dites telles quelles : un seul défenseur est rejoué à la fois ; après un duel, la suite n'est pas rejouée
(sauf l'élimination de s31-force et la remise des situations de faute) ; aucun tirage n'est fait : le programme
donne des chances, et des fourchettes sur vingt graines.

Repère : celui du journal (origine au centre, x = u − 52,5 ; y = −v pour l'équipe A, de sens +1).
"""

import json
import math
import os
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, ICI)
import course  # noqa: E402
import ballon  # noqa: E402
import passeur_ligne  # noqa: E402  (tâche 2.2f : la fermeture d'une ligne de passe lue au temps)

RACINE = os.path.normpath(os.path.join(ICI, "..", "..", ".."))
DT = course.DT
fr = course.fr
borner = course.borner
controle = course.controle
controle_vrai = course.controle_vrai

A_REPORTER = []


def noter(texte):
    A_REPORTER.append(texte)
    print("  À REPORTER  " + texte)


def lire_json(*chemin):
    with open(os.path.join(RACINE, *chemin), encoding="utf-8") as fichier:
        return json.load(fichier)


R = {nom: fiche["valeur"] for nom, fiche in lire_json("jeu", "donnees", "reglages", "agents.json")["valeurs"].items()}

# Dimensions fixes du terrain et du but : ce ne sont pas des réglages.
BUT = {"A": (-52.5, 0.0), "B": (52.5, 0.0)}      # le but que chaque équipe défend (A a le sens +1)
SURFACE_U, SURFACE_V = 88.5, 20.16               # surface de B, dans le repère de A : u de 88,5 à 105, |v| ≤ 20,16
HAUTEUR_DU_BUT = 2.44
LONGUEUR_DU_TERRAIN, LARGEUR_DU_TERRAIN = 105.0, 68.0

# Le découpage des photos (R21) : des fractions du terrain, pas des réglages (relecture du CTO, 2026-12-11).
PHOTO_PREMIERE_HAUTEUR = LONGUEUR_DU_TERRAIN / 8.0       # 13,125 m : u de la première rangée de photos
PHOTO_PAS_EN_HAUTEUR = LONGUEUR_DU_TERRAIN / 4.0         # 26,25 m entre deux rangées
PHOTO_PREMIER_COULOIR = LARGEUR_DU_TERRAIN * 4.0 / 10.0  # 27,2 m, soit 68 × 0,4 (écrit × 4 / 10 pour tomber juste sur 27,2)
PHOTO_PAS_EN_LARGEUR = LARGEUR_DU_TERRAIN / 5.0          # 13,6 m entre deux couloirs


# ---------------------------------------------------------------------------------------- outils

def texte(x, decimales=3):
    return "—" if x is None else fr(x, decimales)


def autre(equipe):
    return "B" if equipe == "A" else "A"


def jr(u, v):
    """Du repère de l'équipe A (u ; v) au repère du journal (x ; y)."""
    return (u - 52.5, 0.0 - v)


def uv(p):
    return (p[0] + 52.5, 0.0 - p[1])


def ecrire(p, decimales=2):
    u, v = uv(p)
    return "(%s ; %s)" % (fr(u, decimales), fr(v, decimales))


def dist(a, b):
    return math.hypot(a[0] - b[0], a[1] - b[1])


def meme_point(a, b):
    return dist(a, b) <= 1e-9


def s(cran):
    """Notations : cran d'un curseur ou d'une consigne, de −1 à +1."""
    return (cran - 3) / 2.0


def n(attribut):
    return attribut / 100.0


def reaction_en_secondes(anticipation):
    """R57, tâche 2.2e : R = reaction_moyenne + reaction_ecart × (1 − 2 n(anticipation)) (0,8 / 0,7 / 0,6 s à 0 / 50 / 100)."""
    return R["anticipation.reaction_moyenne"] + R["anticipation.reaction_ecart"] * (1.0 - 2.0 * n(anticipation))


def reaction_en_pas(anticipation):
    """N = plafond(R / 0,1 − 10⁻⁹) : 8 / 7 / 6 pas à 0 / 50 / 100 (avant la tâche 2.2e : 6 / 3 / 0)."""
    return int(math.ceil(reaction_en_secondes(anticipation) / 0.1 - 1e-9))


def borner_p(x):
    return borner(x, R["bornes.probabilite_min"], R["bornes.probabilite_max"])


def valeur(p, equipe):
    """R34 : V(P) pour l'équipe « equipe », qui attaque le but de l'autre."""
    part = max(0.0, 1.0 - dist(p, BUT[autre(equipe)]) / R["valeur.portee"])
    return max(R["valeur.plancher"], R["valeur.max"] * part * part)


def vers(a, b, longueur):
    """Le point à « longueur » de a, sur le segment qui va de a à b (b lui-même si le segment est plus court)."""
    d = dist(a, b)
    if d <= longueur:
        return b
    return (a[0] + (b[0] - a[0]) * longueur / d, a[1] + (b[1] - a[1]) * longueur / d)


def proche_sur_segment(p, a, b, mini=0.0):
    """Le point du segment [a, b] le plus proche de p, à « mini » au moins de a. Rend (point, distance de p à ce point)."""
    longueur = dist(a, b)
    if longueur == 0.0:
        return a, dist(p, a)
    t = ((p[0] - a[0]) * (b[0] - a[0]) + (p[1] - a[1]) * (b[1] - a[1])) / longueur
    t = borner(t, min(mini, longueur), longueur)
    q = (a[0] + (b[0] - a[0]) * t / longueur, a[1] + (b[1] - a[1]) * t / longueur)
    return q, dist(p, q)


def joueur(equipe, numero, u, v, **plus):
    """Un joueur de champ : attributs à 50, curseurs au cran 3, sauf écart écrit."""
    x, y = jr(u, v)
    j = course.Joueur(x, y, vitesse=plus.get("vitesse", 50), acceleration=plus.get("acceleration", 50))
    j.equipe, j.numero = equipe, numero
    j.tacle = plus.get("tacle", 50)
    j.dribble = plus.get("dribble", 50)
    j.anticipation = plus.get("anticipation", 50)
    j.taille = plus.get("taille", 180)
    j.detente = plus.get("detente", 50)
    j.timing = plus.get("timing", 50)
    j.effort_pressing = plus.get("effort_pressing", 3)
    j.agressivite_duel = plus.get("agressivite_duel", 3)
    j.court = plus.get("court", True)
    j.poste = (x, y)
    return j


def ou(j):
    return (j.x, j.y)


def rapidite(j):
    return math.hypot(j.vx, j.vy)


def attribut_pour(vitesse_max):
    """L'attribut « vitesse » qui donne cette vitesse maximale par R7 (sert au gardien provisoire et à la conduite)."""
    return (vitesse_max - R["deplacement.vitesse_plancher"]) / R["deplacement.vitesse_etendue"] * 100.0


def pas_de_pose(j, cible, allure, duree=400):
    """Nombre de pas pour que le joueur soit posé sur sa cible (R8). 0 s'il y est déjà, à l'arrêt."""
    if meme_point(ou(j), cible) and rapidite(j) == 0.0:
        return 0
    for k in range(1, duree + 1):
        course.pas_nouveau(j, cible, allure, 105.0, 68.0)
        if j.x == cible[0] and j.y == cible[1]:          # R8 pose le joueur exactement sur sa cible
            return k
    return None


class Porteur:
    """Un porteur figé (vitesse nulle) ou déplacé par la situation le long de l'axe, à vitesse constante."""

    def __init__(self, equipe, u, v, vitesse_u=0.0, dribble=50):
        self.equipe, self.depart, self.vx, self.dribble = equipe, jr(u, v), vitesse_u, dribble

    def a(self, k):
        """Position et vitesse au pas k."""
        return (self.depart[0] + self.vx * DT * k, self.depart[1]), (self.vx, 0.0)


# ---------------------------------------------------------------------------------------- R80, R82, R83

def agressivite(cran_duel, cran_bloc):
    """R80 : A, de −1 à +1."""
    return borner(s(cran_duel) + s(cran_bloc), -1.0, 1.0)


def seuil_de_tacle(a_majuscule):
    return R["tacle.seuil"] - a_majuscule * R["tacle.part_agressivite"]


def chance_du_defenseur(p_def, v_def, tacle, p_por, v_por, dribble, equipe_du_porteur):
    """R83 : rend (Pdef, a, e). a : +1 de face, 0 de côté, −1 de dos."""
    w_por = math.hypot(v_por[0], v_por[1])
    if w_por > R["duel_sol.vitesse_direction"]:
        jeu = v_por
    else:
        but = BUT[autre(equipe_du_porteur)]
        jeu = (but[0] - p_por[0], but[1] - p_por[1])
    vu = (p_def[0] - p_por[0], p_def[1] - p_por[1])
    n1, n2 = math.hypot(jeu[0], jeu[1]), math.hypot(vu[0], vu[1])
    if n1 == 0.0 or n2 == 0.0:
        a = 0                                        # positions confondues : compté « de côté » (précision sous R83)
    else:
        phi = math.degrees(math.acos(borner((jeu[0] * vu[0] + jeu[1] * vu[1]) / (n1 * n2), -1.0, 1.0)))
        a = 1 if phi <= R["duel_sol.angle_face"] else (0 if phi <= R["duel_sol.angle_dos"] else -1)
    e = borner((math.hypot(v_def[0], v_def[1]) - w_por) / R["duel_sol.ecart_vitesse"], -1.0, 1.0)
    p = borner_p(R["duel_sol.base"] + R["duel_sol.poids_attributs"] * (n(tacle) - n(dribble))
                 + R["duel_sol.poids_angle"] * a + R["duel_sol.poids_vitesse"] * e)
    return p, a, e


def chance_de_faute(a, a_majuscule):
    """R82."""
    return borner(R["faute.base"] + (R["faute.part_dos"] if a == -1 else 0.0) + R["faute.part_agressivite"] * a_majuscule,
                  R["faute.min"], R["faute.max"])


# ---------------------------------------------------------------------------------------- R75, R76

def rayon_de_sortie(cran_effort):
    return R["defense.rayon_sortie"] * (1.0 + s(cran_effort) * R["defense.part_sortie"])


def notes_du_defenseur(d, p_por, equipe_du_porteur, partenaires, tenu=True):
    """R76 : rend (option retenue, les notes, le partenaire X de la coupe). « partenaires » : positions, numéros croissants."""
    notes = {"cadrage": R["defense.cadrer_base"] + R["defense.cadrer_danger"] * valeur(p_por, equipe_du_porteur)}
    x_retenu = None
    for x in partenaires:
        _q, ecart = proche_sur_segment(ou(d), p_por, x)
        if ecart <= R["defense.portee_coupe"]:
            if x_retenu is None or valeur(x, equipe_du_porteur) > valeur(x_retenu, equipe_du_porteur):
                x_retenu = x
    if x_retenu is not None:
        gain = max(0.0, valeur(x_retenu, equipe_du_porteur) - valeur(p_por, equipe_du_porteur))
        notes["coupe_ligne"] = R["defense.couper_base"] + R["defense.couper_valeur"] * gain
    notes["pressing"] = (R["defense.presser_base"] + R["defense.presser_curseur"] * s(d.effort_pressing)
                         - R["defense.presser_par_metre"] * dist(ou(d), p_por)
                         + (0.0 if tenu else R["defense.presser_ballon_libre"]))
    option = None
    for nom in ("cadrage", "coupe_ligne", "pressing"):           # à égalité, dans cet ordre
        if nom in notes and (option is None or notes[nom] > notes[option]):
            option = nom
    return option, notes, x_retenu


def cible_du_defenseur(d, option, p_por, x):
    if option == "cadrage":
        return vers(p_por, BUT[d.equipe], R["defense.distance_cadrage"])
    if option == "coupe_ligne":
        return proche_sur_segment(ou(d), p_por, x, R["defense.distance_cadrage"])[0]
    return p_por


def poursuite(d, porteur, duree, partenaires=(), cran_bloc=3, retard=0, tacle=True, premier_pas=1):
    """
    Un défenseur, un porteur, pas par pas. À chaque pas, dans l'ordre de R1 : la situation déplace le porteur ;
    le défenseur décide sur ce qu'il voit (le porteur du pas même si retard = 0, du pas précédent si retard = 1) ;
    désignation (R75) et option (R76) tous les defense.periode pas ; tacle (R80) ; déplacement (R8).
    Rend un dictionnaire : lignes (une par pas joué), options (une par désignation), tacle (ou None), pdef_max.
    """
    a_majuscule = agressivite(d.agressivite_duel, cran_bloc)
    seuil = seuil_de_tacle(a_majuscule)
    rayon = rayon_de_sortie(d.effort_pressing)
    periode = int(R["defense.periode"])
    option, x, derniere = None, None, None
    r = {"lignes": [], "options": [], "tacle": None, "pdef_max": None, "seuil": seuil, "A": a_majuscule, "rayon": rayon}
    for k in range(premier_pas, duree + 1):
        p_vu, v_vu = porteur.a(k - retard)
        if derniere is None or k - derniere >= periode:
            derniere = k
            if dist(ou(d), p_vu) <= rayon:
                option, notes, x = notes_du_defenseur(d, p_vu, porteur.equipe, partenaires)
            else:
                option, notes, x = None, {}, None
            r["options"].append((k, option, notes))
        if option is not None:
            ecart_vu = dist(ou(d), p_vu)
            if ecart_vu <= R["tacle.distance"]:
                pdef, a, e = chance_du_defenseur(ou(d), (d.vx, d.vy), d.tacle, p_vu, v_vu, porteur.dribble, porteur.equipe)
                if r["pdef_max"] is None or pdef > r["pdef_max"]:
                    r["pdef_max"] = pdef
                if tacle and pdef >= seuil:
                    r["tacle"] = {"pas": k, "ecart": ecart_vu, "vitesse": rapidite(d), "pdef": pdef, "a": a, "e": e,
                                  "faute": chance_de_faute(a, a_majuscule), "lieu": p_vu}
                    return r
            course.pas_nouveau(d, cible_du_defenseur(d, option, p_vu, x), 1.0, 105.0, 68.0)
        else:
            course.pas_nouveau(d, d.poste, R["placement.allure_base"], 105.0, 68.0)
        p_apres, _v = porteur.a(k)
        # (pas, écart signé le long de l'axe : porteur − défenseur, distance, vitesse du défenseur, option, x, y)
        r["lignes"].append((k, p_apres[0] - d.x, dist(ou(d), p_apres), rapidite(d), option, d.x, d.y))
    return r


def ligne_du_pas(r, pas):
    for ligne in r["lignes"]:
        if ligne[0] == pas:
            return ligne
    return None


def tableau(titre, r, pas_a_montrer):
    print()
    print(titre)
    print("   pas | porteur − défenseur le long de l'axe (m) | distance (m) | vitesse du défenseur (m/s) | option")
    for ligne in r["lignes"]:
        if ligne[0] in pas_a_montrer:
            print("  %4d | %40s | %12s | %26s | %s" % (ligne[0], fr(ligne[1]), fr(ligne[2]), fr(ligne[3]), ligne[4] or "aucune"))


def dire_le_tacle(r):
    t = r["tacle"]
    if t is None:
        return "aucun tacle (plus grande chance estimée à portée : %s ; seuil : %s)" % (texte(r["pdef_max"]), fr(r["seuil"], 2))
    return ("TACLER au pas %d, vu à %s m, défenseur à %s m/s, %s, chance estimée %s (seuil %s), chance de faute %s"
            % (t["pas"], fr(t["ecart"]), fr(t["vitesse"]), {1: "de face", 0: "de côté", -1: "de dos"}[t["a"]],
               fr(t["pdef"]), fr(r["seuil"], 2), fr(t["faute"], 2)))


def trois_issues(t):
    """Chances de faute, de ballon gagné, de défenseur éliminé pour un tacle (R82 puis R83)."""
    faute = t["faute"]
    return faute, (1.0 - faute) * t["pdef"], (1.0 - faute) * (1.0 - t["pdef"])


def dire_les_issues(t):
    faute, gagne, elimine = trois_issues(t)
    f, g, e = ballon.fourchette(20, faute), ballon.fourchette(20, gagne), ballon.fourchette(20, elimine)
    return ("premier duel : faute %s, ballon_gagne %s, defenseur_elimine %s ; sur vingt graines : faute %d à %d fois, "
            "ballon_gagne %d à %d, defenseur_elimine %d à %d ; aucune faute sur les vingt : %s"
            % (fr(faute, 2), fr(gagne, 2), fr(elimine, 2), f[0], f[1], g[0], g[1], e[0], e[1], fr((1.0 - faute) ** 20, 2)))


# ---------------------------------------------------------------------------------------- R47

def note_du_dribble(p_por, p_x, dribble, tacle_de_x, cran, equipe):
    """R47 et R36, sans bruit : rend (note, D, p)."""
    d = dist(p_por, p_x)
    au_dela = R["dribble.distance_gagnee"]
    point = (p_x[0] + (p_x[0] - p_por[0]) * au_dela / d, p_x[1] + (p_x[1] - p_por[1]) * au_dela / d)
    p = borner_p(R["dribble.reussite_base"] + R["dribble.poids_attributs"] * (n(dribble) - n(tacle_de_x)))
    note = (valeur(point, equipe) * p - R["decision.poids_risque"] * (1.0 - p) * valeur(p_por, autre(equipe))
            + s(cran) * R["dribble.bonus_role"])
    return note, point, p


# ---------------------------------------------------------------------------------------- R85, R86

def portee_de_tete(j):
    return j.taille / 100.0 + R["duel_aerien.detente"] * n(j.detente) + R["duel_aerien.timing"] * (n(j.timing) - 0.5)


def vol_lobe(u_depart, u_chute, champ, gardien=None, sans_freinage=False):
    """
    Une passe lobée sans erreur le long de l'axe (R13), frappée au pas 1, jusqu'à son premier contact (R1, opération 6).
    « champ » : les joueurs de champ qui décident (le passeur n'y est pas). Ceux dont « court » est vrai courent au
    point de chute une fois leur réaction écoulée (R57). Depuis la précision du 2026-12-11 sous R57, cette course se
    fait AVEC le freinage de R8 (sans_freinage = False) ; « sans_freinage = True » rejoue l'ancienne règle, pour
    comparaison (chute_lobee.py). « gardien » : position du gardien provisoire.
    Le segment de chaque pas est parcouru par millièmes de pas. Une distance égale au rayon compte « à portée ».
    Rend un dictionnaire : quoi (duel, controle, gardien, sol), pas, u, h, joueurs.
    """
    vs, g = R["passe.lobee_vitesse"], R["ballon.gravite"]
    vz = g * ((u_chute - u_depart) / vs) / 2.0
    x0 = u_depart - 52.5
    chute = (u_chute - 52.5, 0.0)
    marge = 1e-9
    reaction = {}
    for j in champ:
        reaction[j.numero, j.equipe] = reaction_en_pas(j.anticipation)
    for k in range(1, 600):
        for j in champ:
            if j.court and k > reaction[j.numero, j.equipe]:
                course.pas_nouveau(j, chute, 1.0, 105.0, 68.0, sans_freinage=sans_freinage)
        for i in range(0, 1001):
            t = (k - 1) * DT + i * DT / 1000.0
            if t <= 0.0:
                continue
            h = vz * t - g * t * t / 2.0
            b = (x0 + vs * t, 0.0)
            if h <= 0.0:
                return {"quoi": "sol", "pas": k, "u": b[0] + 52.5, "h": 0.0, "joueurs": []}
            if gardien is not None and h <= HAUTEUR_DU_BUT and dist(gardien, b) <= R["gardien_provisoire.portee"] + marge:
                return {"quoi": "gardien", "pas": k, "u": b[0] + 52.5, "h": h, "joueurs": []}
            descend = vz - g * t < 0.0
            if descend and R["ballon.hauteur_pied"] < h <= R["ballon.hauteur_tete"]:
                proches = {}
                for j in champ:
                    ecart = dist(ou(j), b)
                    if ecart <= R["duel_aerien.rayon"] + marge and (j.equipe not in proches or ecart < proches[j.equipe][0]):
                        proches[j.equipe] = (ecart, j)
                if "A" in proches and "B" in proches:
                    return {"quoi": "duel", "pas": k, "u": b[0] + 52.5, "h": h, "joueurs": [proches["A"][1], proches["B"][1]],
                            "gardien_a": None if gardien is None else dist(gardien, b)}
            if h <= R["ballon.hauteur_pied"]:
                au_pied = [j for j in champ if dist(ou(j), b) <= R["controle.rayon"] + marge]
                if au_pied:
                    return {"quoi": "controle", "pas": k, "u": b[0] + 52.5, "h": h, "joueurs": au_pied}
    return {"quoi": "rien", "pas": None, "u": None, "h": None, "joueurs": []}


def dire_le_contact(c):
    noms = ", ".join("%s%d" % (j.equipe, j.numero) for j in c["joueurs"])
    if c["quoi"] == "duel":
        return "duel aérien au pas %d, ballon en (%s ; 0) à %s m de haut, entre %s" % (c["pas"], fr(c["u"], 2), fr(c["h"], 2), noms)
    if c["quoi"] == "controle":
        return "contrôle du pied au pas %d, ballon en (%s ; 0) à %s m de haut, par %s" % (c["pas"], fr(c["u"], 2), fr(c["h"], 2), noms)
    if c["quoi"] == "gardien":
        return "prise du gardien provisoire au pas %d, ballon en (%s ; 0) à %s m de haut" % (c["pas"], fr(c["u"], 2), fr(c["h"], 2))
    if c["quoi"] == "sol":
        return "aucun contact : le ballon touche le sol au pas %d en (%s ; 0)" % (c["pas"], fr(c["u"], 2))
    return "aucun contact"


# ---------------------------------------------------------------------------------------- R21, R22, R24, R77, R78

def photos(nom_de_tactique):
    liste = lire_json("jeu", "donnees", "tactiques", nom_de_tactique + ".json")["reglages"]["photos"]
    return {(p["etat"], p["hauteur"], p["couloir"]): p["positions"] for p in liste}


def position_de_photo(table, etat, numero, ub, vb):
    """R21."""
    h0 = int(borner(math.floor((ub - PHOTO_PREMIERE_HAUTEUR) / PHOTO_PAS_EN_HAUTEUR) + 1, 1, 3))
    tu = borner((ub - (PHOTO_PREMIERE_HAUTEUR + PHOTO_PAS_EN_HAUTEUR * (h0 - 1))) / PHOTO_PAS_EN_HAUTEUR, 0.0, 1.0)
    c0 = int(borner(math.floor((vb + PHOTO_PREMIER_COULOIR) / PHOTO_PAS_EN_LARGEUR) + 1, 1, 4))
    tv = borner((vb - (PHOTO_PAS_EN_LARGEUR * (c0 - 1) - PHOTO_PREMIER_COULOIR)) / PHOTO_PAS_EN_LARGEUR, 0.0, 1.0)

    def photo(h, c):
        return table[(etat, h, c)][str(numero)]

    return tuple((1 - tu) * (1 - tv) * photo(h0, c0)[i] + tu * (1 - tv) * photo(h0 + 1, c0)[i]
                 + (1 - tu) * tv * photo(h0, c0 + 1)[i] + tu * tv * photo(h0 + 1, c0 + 1)[i] for i in (0, 1))


def bloc_sans_ballon(table, equipe, cran_compacite):
    """R21, R24, R22, R77 pour l'équipe A sans ballon, ballon au centre. Rend (positions visées par numéro, ligne, meneur)."""
    champ = [j["numero"] for j in equipe if not j["gardien"]]
    vise = {numero: list(position_de_photo(table, "sans_ballon", numero, 52.5, 0.0)) for numero in champ}
    moyenne = sum(vise[numero][0] for numero in champ) / len(champ)
    facteur = 1.0 - s(cran_compacite) * R["bloc.part_compacite"]
    for numero in champ:
        vise[numero][0] = moyenne + (vise[numero][0] - moyenne) * facteur
    reference = table[("sans_ballon", 2, 3)]
    plus_bas = min(reference[str(numero)][0] for numero in champ)
    ligne = [numero for numero in champ if reference[str(numero)][0] <= plus_bas + R["ligne.tolerance"]]
    placement = {j["numero"]: j["placement_defensif"] for j in equipe}
    meneur = sorted(ligne, key=lambda numero: (-placement[numero], numero))[0]
    for numero in ligne:
        vise[numero][0] = vise[meneur][0]
    return vise, ligne, meneur


def marquage(cible, adversaire, equipe, cran):
    """R78 : rend (nouvelle cible, M)."""
    m = vers(adversaire, BUT[equipe], R["marquage.distance"])
    k = R["marquage.part_base"] * (1.0 + s(cran))
    return (cible[0] + k * (m[0] - cible[0]), cible[1] + k * (m[1] - cible[1])), m


# ---------------------------------------------------------------------------------------- R68 : S25, S27

def gardien_provisoire(vitesse_max):
    """Le gardien provisoire de B, à sa place devant son but (R68), à l'arrêt."""
    acceleration = ((R["gardien_provisoire.acceleration"] - R["deplacement.acceleration_plancher"])
                    / R["deplacement.acceleration_etendue"] * 100.0)
    return course.Joueur(BUT["B"][0] - R["gardien_provisoire.avancee"], 0.0,
                         vitesse=attribut_pour(vitesse_max), acceleration=acceleration)


def suivre_le_ballon(g, positions, jusqu_au_pas):
    """R68 pendant le vol : à chaque pas, la cible est à gardien_provisoire.avancee du centre du but, vers le ballon du pas précédent."""
    for k in range(1, jusqu_au_pas + 1):
        b = positions[min(k - 1, len(positions) - 1)]
        course.pas_nouveau(g, vers(BUT["B"], (b[0], b[1]), R["gardien_provisoire.avancee"]),
                           R["gardien_provisoire.allure"], 105.0, 68.0)


def vitesse_du_tir():
    return R["tir.vitesse_plancher"] + 0.5 * R["tir.vitesse_etendue"]


def s25(vitesse_max, suivre):
    positions, franchit = ballon.tir(jr(89.0, 0.0), jr(105.0, 6.0), R["tir.hauteur_visee"], vitesse_du_tir(), ballon.BARRIERE)
    g = gardien_provisoire(vitesse_max)
    if suivre:
        suivre_le_ballon(g, positions, franchit)
    ramassage, pose = ballon.rapporter(g, ballon.suite(positions, franchit), jr(99.5, 0.0))
    return franchit, ramassage, pose


def s27(vitesse_max, suivre):
    """Comme ballon.s27, avec un gardien dont la vitesse maximale est donnée, et qui peut suivre le tir pendant le vol."""
    filet = (-1e9, ballon.LONGUEUR / 2 + ballon.PROFONDEUR, -3.66, 3.66)
    positions, franchit = ballon.tir(jr(97.0, 0.0), jr(105.0, 2.66), R["tir.hauteur_visee"], vitesse_du_tir(), filet,
                                     h_max=HAUTEUR_DU_BUT)
    g = gardien_provisoire(vitesse_max)
    if suivre:
        suivre_le_ballon(g, positions, franchit)
    tireur = course.Joueur(17.5, -5.0)                                   # B10, en (70 ; 5)
    lieu = (0.0, 0.0)
    b = positions[franchit]
    etat, roule, r = "filet", None, {"franchit": franchit}
    for k in range(1, 3000):
        avant = (b[0], b[1])
        if etat == "filet":
            course.pas_nouveau(g, avant, ballon.ALLURE, ballon.GRAND_L, ballon.GRAND_l)
        cible = lieu
        if etat == "renvoi" and roule["w"] == 0.0:
            cible = avant
        course.pas_nouveau(tireur, cible, ballon.ALLURE, ballon.GRAND_L, ballon.GRAND_l)
        if etat == "gardien":                                            # le renvoi part au pas qui suit le ramassage
            d = dist(avant, lieu)
            v0 = ballon.vitesse_de_frappe(d, "nouveau", ballon.ARRIVEE)
            roule = {"x0": avant[0], "y0": avant[1], "ux": (lieu[0] - avant[0]) / d, "uy": (lieu[1] - avant[1]) / d,
                     "s": 0.0, "w": v0}
            r["renvoi"] = k
            etat = "renvoi"
        if etat == "filet":
            b = positions[min(franchit + k, len(positions) - 1)]
        elif etat == "renvoi":
            parcouru, apres, _a = ballon.pas_de_roulement(roule["w"], "nouveau")
            roule["s"] += parcouru
            roule["w"] = apres
            b = (roule["x0"] + roule["ux"] * roule["s"], roule["y0"] + roule["uy"] * roule["s"], 0.0)
        elif etat == "porte":
            b = (tireur.x, tireur.y, 0.0)
        if etat == "filet" and dist((g.x, g.y), b) <= ballon.RAYON and b[2] <= ballon.HAUTEUR_PIED:
            etat, b = "gardien", (g.x, g.y, 0.0)
            r["gardien"] = k
        elif etat == "renvoi" and dist((tireur.x, tireur.y), b) <= ballon.RAYON:
            r["tireur"] = k
            etat, b = "porte", (tireur.x, tireur.y, 0.0)
        if etat == "porte" and tireur.x == lieu[0] and tireur.y == lieu[1]:
            r["pose"] = k
            break
    return r


# ---------------------------------------------------------------------------------------- R37 lue au temps (tâche 2.2f)
# passeur_ligne.py écrit ses valeurs de départ dans son texte : on vérifie qu'elles sont celles du fichier de réglage
# (attributs à 50), sans quoi la fermeture calculée ici ne serait pas celle du moteur.

def controler_passeur_ligne():
    reaction_50 = R["anticipation.reaction_moyenne"]  # + écart × (1 − 2 × 50 / 100) = la moyenne
    for nom, ici, la in (("ballon.roulement_base", R["ballon.roulement_base"], passeur_ligne.BASE),
                         ("ballon.roulement_par_vitesse", R["ballon.roulement_par_vitesse"], passeur_ligne.PAR_VITESSE),
                         ("ballon.air", R["ballon.air"], passeur_ligne.AIR),
                         ("passe.vitesse_max", R["passe.vitesse_max"], passeur_ligne.VITESSE_MAX_PASSE),
                         ("controle.rayon", R["controle.rayon"], passeur_ligne.RAYON),
                         ("controle.rayon_surpris", R["controle.rayon_surpris"], passeur_ligne.RAYON_SURPRIS),
                         ("pression.rayon (terme de réception, 2026-12-15)", R["pression.rayon"], passeur_ligne.PRESSION_RAYON),
                         ("passe.vitesse_arrivee", R["passe.vitesse_arrivee"], passeur_ligne.ARRIVEE),
                         ("réaction à anticipation 50", reaction_50, passeur_ligne.REACTION),
                         ("accélération à 50", R["deplacement.acceleration_plancher"] + n(50) * R["deplacement.acceleration_etendue"], passeur_ligne.ACCELERATION),
                         ("vitesse à 50", R["deplacement.vitesse_plancher"] + n(50) * R["deplacement.vitesse_etendue"], passeur_ligne.VITESSE)):
        controle("passeur_ligne.py et le fichier de réglage : %s" % nom, la, ici, 1e-9)


# ---------------------------------------------------------------------------------------- R45 et son usure (S43)
# Ajout du 2026-12-12 (blocage de la graine 18, consigne du CTO), PAS LANCÉ : à lancer par le CEO.
# L'usure de la temporisation est une PROPOSITION (point 41 de « À VALIDER PAR RAPHAËL ») : ses deux valeurs ne sont
# pas encore dans agents.json. Le programme prend celles du fichier si elles y sont, sinon les valeurs de départ.

USURE = R.get("temporisation.usure", 0.01)                   # note par seconde
DELAI_USURE = R.get("temporisation.delai_usure", 30)         # pas


def valeur_adverse(p, equipe):
    """R34 : Vadv(P) pour l'équipe « equipe » : la même formule, avec la distance au centre de son propre but."""
    part = max(0.0, 1.0 - dist(p, BUT[equipe]) / R["valeur.portee"])
    return max(R["valeur.plancher"], R["valeur.max"] * part * part)


def pression(p, adversaires):
    """R35 : adversaires de champ."""
    return min(1.0, sum(max(0.0, 1.0 - dist(p, a) / R["pression.rayon"]) for a in adversaires))


def note_r36(d_point, e_point, p, equipe):
    """R36 sans bruit ni bonus, curseur risque_passe au cran 3 : V(D) × p − w × (1 − p) × Vadv(E)."""
    return valeur(d_point, equipe) * p - R["decision.poids_risque"] * (1.0 - p) * valeur_adverse(e_point, equipe)


def usure(t, active=True):
    """Usure de la temporisation (sous R45) : t = pas écoulés depuis le pas où le porteur a obtenu le ballon."""
    return USURE * max(0.0, t - DELAI_USURE) * DT if active else 0.0


def options_du_porteur(p_por, partenaires, adversaires, t=0, active=True):
    """
    R32 à R47 pour un porteur de l'équipe A, sans bruit : attributs à 50, curseurs au cran 3, relance.type « mixte »
    (donc Lg = 0 dans R39, aucun bonus de longueur). « partenaires » : liste de (numéro, position) ; « adversaires » :
    positions des adversaires de champ. Rend (options dans l'ordre de R32 : (nom, note, D), options non calculées, pression).
    """
    pi = pression(p_por, adversaires)
    options, non_calculees = [], []
    portee = R["vision.portee_plancher"] + n(50) * R["vision.portee_etendue"]
    nombre = int(R["vision.options_plancher"] + int(n(50) * R["vision.options_etendue"]))
    vus = sorted(sorted((c for c in partenaires if dist(p_por, c[1]) < portee), key=lambda c: (dist(p_por, c[1]), c[0]))[:nombre])
    for numero, d_point in vus:                                                       # R37
        d = dist(p_por, d_point)
        # Tâche 2.2f (sous R38, « La ligne lue au temps ») : f se lit au temps, avec le calcul de passeur_ligne.py
        # (partenaire immobile : D est sa position, et le receveur y est). Avant : distance au segment / passe.couloir_ouvert.
        # Correction du 2026-12-15 (sous R38) : f lue jusqu'à la rencontre W du receveur (passeur_ligne.py, réglage
        # JUSQU_A_D) et terme de réception du point 98 (pression de R35 au receveur, réglage TERME_DE_RECEPTION).
        f = max([passeur_ligne.fermeture_nouvelle(p_por, d_point, d_point, a, arrivee=R["passe.vitesse_arrivee"],
                                                  marge=R["passe.marge_ligne"])[0] for a in adversaires] + [0.0])
        pr = passeur_ligne.pression_reception(p_por, d_point, d_point, adversaires, arrivee=R["passe.vitesse_arrivee"])
        p = borner_p(R["passe.reussite_base"] - R["passe.perte_par_metre"] * d - R["passe.perte_ligne"] * f
                     - R["passe.perte_pression"] * (pi + pr) + R["passe.gain_technique"] * (n(50) - 0.5))
        options.append(("passe au sol vers A%d" % numero, note_r36(d_point, d_point, p, "A"), d_point))
    for numero, d_point in vus:                                                       # R38
        d = dist(p_por, d_point)
        if d < R["passe.lobee_distance_min"]:
            continue
        # « Les adversaires placés entre le porteur et D ne comptent pas » : lu ici comme « projeté sur le segment
        # [porteur, D] ». Dans S43, B10 est sur le segment et B5 au-delà de D : la lecture ne change rien.
        restants = [a for a in adversaires
                    if not 0.0 <= ((a[0] - p_por[0]) * (d_point[0] - p_por[0]) + (a[1] - p_por[1]) * (d_point[1] - p_por[1])) / d <= d]
        fermeture = borner(1.0 - min(dist(d_point, a) for a in restants) / R["passe.rayon_reception"], 0.0, 1.0) if restants else 0.0
        p = borner_p(R["passe.lobee_reussite_base"] - R["passe.lobee_perte_par_metre"] * d
                     - R["passe.lobee_perte_reception"] * fermeture - R["passe.perte_pression"] * pi
                     + R["passe.gain_technique"] * (n(50) - 0.5))
        options.append(("passe lobée vers A%d" % numero, note_r36(d_point, d_point, p, "A"), d_point))
    but = BUT["B"]
    u, v = uv(p_por)
    if dist(p_por, but) <= R["tir.distance_max"]:
        non_calculees.append("tir")
    if abs(v) >= R["centre.largeur_min"] and u >= R["centre.hauteur_min"]:
        non_calculees.append("centre")
    axe = math.atan2(but[1] - p_por[1], but[0] - p_por[0])
    ecart = math.radians(R["conduite.angle_lateral"])
    # Repère du journal : y = −v. « À droite, vers les v positifs » = vers les y négatifs = angle axe − écart.
    for nom, angle in (("conduite vers le but", axe), ("conduite vers les v positifs", axe - ecart),
                       ("conduite vers les v négatifs", axe + ecart)):
        d_point = (p_por[0] + R["conduite.distance"] * math.cos(angle), p_por[1] + R["conduite.distance"] * math.sin(angle))
        du, dv = uv(d_point)
        if not (0.0 <= du <= LONGUEUR_DU_TERRAIN and abs(dv) <= LARGEUR_DU_TERRAIN / 2.0):
            continue
        plus_proche = min(proche_sur_segment(a, p_por, d_point)[1] for a in adversaires)
        f_d = borner(1.0 - plus_proche / R["conduite.espace_libre"], 0.0, 1.0)
        p = borner_p(1.0 - R["conduite.perte_fermeture"] * f_d - R["conduite.perte_pression"] * pi)
        options.append((nom, note_r36(d_point, p_por, p, "A") + s(3) * R["conduite.bonus_role"], d_point))
    if any(dist(p_por, a) < R["dribble.distance"] for a in adversaires):
        non_calculees.append("dribble")
    if pi >= R["degagement.pression_min"]:
        non_calculees.append("dégagement (en phase relance)")
    p = borner_p(1.0 - R["temporisation.perte_pression"] * pi)                         # R45 et son usure
    options.append(("temporisation", note_r36(p_por, p_por, p, "A") - usure(t, active), p_por))
    return options, non_calculees, pi


def meilleure(options):
    """R49 : la plus haute note ; à égalité, la première dans l'ordre de R32."""
    retenue = options[0]
    for option in options[1:]:
        if option[1] > retenue[1]:
            retenue = option
    return retenue


def bruit_maximal(pi):
    """R48, attributs qualite_decision et sang_froid à 50 : le plus grand écart que le bruit ajoute à une note."""
    return R["decision.bruit"] * (1.0 - n(50)) + R["decision.bruit_pression"] * pi * (1.0 - n(50))


def premiere_sortie(p_por, partenaires, adversaires, marge, active=True, jusqu_au_pas=27000):
    """
    Premier pas de décision (controle.delai, puis tous les decision.periode pas ; ballon obtenu au pas 0) où la
    temporisation ne l'emporte plus, rien ne bougeant. La temporisation, dernière dans l'ordre de R32, ne gagne que
    si elle dépasse strictement la meilleure autre note. « marge » : 0 sans bruit ; + 2 × bruit pour la première
    graine possible ; − 2 × bruit pour la sortie sûre sur toute graine. Rend (pas, option retenue) ou (None, None).
    """
    k = int(R["controle.delai"])
    while k <= jusqu_au_pas:
        options, _non, _pi = options_du_porteur(p_por, partenaires, adversaires, t=k, active=active)
        autre = meilleure(options[:-1])
        if options[-1][1] - autre[1] <= marge:
            return k, autre
        k += int(R["decision.periode"])
    return None, None


# ---------------------------------------------------------------------------------------- partie 10 : graine 18, pas 6 780
# Ajout du 2026-12-12 (consigne du CTO, étape 1), PAS LANCÉ : à lancer par le CEO. S43 n'est pas recalée : elle reste
# un test de mécanisme. Cette partie rejoue les mêmes calculs (R75, R76, R32 à R49, usure sous R45) sur les positions
# réelles extraites par le CEO, pour donner le pas attendu à la graine 18 rejouée avec l'usure.
# Lectures, dites telles quelles :
# - repère du journal ; A défend le but de gauche (son gardien est en x = −51) : sens +1, comme dans tout ce programme ;
# - tous les joueurs des deux équipes ont leurs attributs à 50 (equipe-a.json, equipe-b.json) ; tactique base-442 :
#   curseurs au cran 3, relance.type « mixte » (Lg = 0 dans R39) ;
# - partenaires de A4 : les dix autres joueurs de A, gardien compris (R33 : « gardien compris » ; R76 : « partenaire ») ;
#   adversaires : les dix joueurs de champ de B (R35, R44, R47) ; le gardien de B, à plus de 90 m, ne compte dans aucune
#   fermeture ;
# - tous immobiles (vitesse nulle dans R37) : le fichier ne donne pas les vitesses ; c'est le point fixe constaté ;
# - le ballon est obtenu au pas 0 de la possession (t = 0) ; les décisions tombent aux pas controle.delai + 5 n.

POSITIONS_GRAINE_18 = os.path.join(RACINE, "memoire", "seances", "2026-12-12-blocage-et-joueurs-au-ballon",
                                   "positions-graine-18-pas-6780.txt")


def lire_positions(chemin):
    """Rend {("A", 4): ((x, y), "motif"), ...} depuis le fichier extrait par le CEO."""
    joueurs = {}
    with open(chemin, encoding="utf-8") as fichier:
        for ligne in fichier:
            morceaux = ligne.replace("[", " ").replace("]", " ").replace(",", " ").split()
            if len(morceaux) >= 4 and morceaux[0] in ("A", "B") and morceaux[1].isdigit():
                joueurs[(morceaux[0], int(morceaux[1]))] = ((float(morceaux[2]), float(morceaux[3])),
                                                            morceaux[4] if len(morceaux) > 4 else "")
    return joueurs


def partie_10():
    print()
    print("10. Graine 18, pas 6 780 : positions réelles (fichier extrait par le CEO), mêmes calculs que la partie 9")
    pos = lire_positions(POSITIONS_GRAINE_18)
    controle("fichier des positions : nombre de joueurs lus", len(pos), 22)
    p_a4 = pos[("A", 4)][0]
    controle_vrai("A4 est en temporisation dans le fichier", pos[("A", 4)][1] == "temporisation")
    partenaires = [(numero, pos[("A", numero)][0]) for numero in range(1, 12) if numero != 4]
    adversaires = [pos[("B", numero)][0] for numero in range(2, 12)]
    print("   A4 en %s du journal, soit %s dans le repère de A" % ("(%s ; %s)" % (fr(p_a4[0], 2), fr(p_a4[1], 2)), ecrire(p_a4)))

    # R75 : qui est désigné ?
    rayon = rayon_de_sortie(3)
    dans_le_rayon = sorted((dist(pos[("B", numero)][0], p_a4), numero) for numero in range(2, 12)
                           if dist(pos[("B", numero)][0], p_a4) <= rayon)
    print("   R75 : joueurs de B qui ont A4 dans leur rayon de sortie (%s m) : %s"
          % (fr(rayon, 1), ", ".join("B%d à %s m" % (numero, fr(d, 2)) for d, numero in dans_le_rayon) or "aucun"))
    controle_vrai("R75 : seul B10 a A4 dans son rayon de sortie (il est donc désigné)",
                  [numero for _d, numero in dans_le_rayon] == [10])

    # R76 : les notes de B10 et sa cible.
    b10 = joueur("B", 10, *uv(pos[("B", 10)][0]))
    option, notes, x_retenu = notes_du_defenseur(b10, p_a4, "A", [p for _n, p in partenaires])
    x_numero = None if x_retenu is None else [numero for numero, p in partenaires if p == x_retenu][0]
    print("   B10 : à %s m de A4 ; notes : cadrer %s, couper %s (X = %s), presser %s ; il retient « %s »"
          % (fr(dist(ou(b10), p_a4), 2), texte(notes.get("cadrage"), 4), texte(notes.get("coupe_ligne"), 4),
             "aucun" if x_numero is None else "A%d" % x_numero, texte(notes.get("pressing"), 4), option))
    for numero, p in partenaires:
        _q, ecart = proche_sur_segment(ou(b10), p_a4, p)
        if ecart <= R["defense.portee_coupe"]:
            print("     ligne [A4, A%d] à %s m de B10 ; valeur de A%d : %s" % (numero, fr(ecart, 2), numero, fr(valeur(p, "A"), 4)))
    cible = cible_du_defenseur(b10, option, p_a4, x_retenu)
    ecart_cible = dist(ou(b10), cible)
    _q, ecart_a11 = proche_sur_segment(ou(b10), p_a4, pos[("A", 11)][0])
    print("   Cible de B10 selon R76 : %s, à %s m de sa position du pas 6 780. Distance de B10 à la ligne [A4, A11] : %s m."
          % (ecrire(cible), fr(ecart_cible, 2), fr(ecart_a11, 2)))
    if ecart_cible > 0.05:
        print("   ATTENTION : selon R76, B10 ne serait pas à sa cible. Lire dans la trame du pas 6 780 le partenaire X de sa coupe :"
              " si le moteur dit A11, le code et la spécification divergent ; rendre les deux à design-technique.")
    noter("Graine 18, pas 6 780 : B10 à %s m de A4 ; cadrer %s, couper %s (X = %s), presser %s ; retient « %s » ; "
          "sa cible selon R76 est à %s m de lui (à la ligne [A4, A11] : %s m)"
          % (fr(dist(ou(b10), p_a4), 2), texte(notes.get("cadrage"), 4), texte(notes.get("coupe_ligne"), 4),
             "aucun" if x_numero is None else "A%d" % x_numero, texte(notes.get("pressing"), 4), option,
             fr(ecart_cible, 2), fr(ecart_a11, 2)))

    # R32 à R49 : les notes de A4, sans bruit ni usure, et l'écart e.
    options, non_calculees, pi = options_du_porteur(p_a4, partenaires, adversaires, t=int(R["controle.delai"]))
    print("   A4 : pression %s ; options non calculées : %s" % (fr(pi, 3), ", ".join(non_calculees) or "aucune"))
    for nom, note, _d in options:
        print("     %-34s %s" % (nom, fr(note, 4)))
    autres = sorted(options[:-1], key=lambda o: o[1], reverse=True)
    temporisation = options[-1][1]
    e = temporisation - autres[0][1]
    bruit = bruit_maximal(pi)
    print("   Écart e = temporisation − meilleure autre (%s) = %s ; bruit maximal %s (2 × bruit = %s)"
          % (autres[0][0], fr(e, 4), fr(bruit, 5), fr(2.0 * bruit, 4)))
    # Valeurs écrites à la main par design-technique (géométrie et réglages du fichier), à confirmer par le programme.
    controle("graine 18 : pression sur A4 (B10 à 4,33 m, pression.rayon 4 m)", pi, 0.0, 1e-9)
    controle("graine 18 : note de la temporisation, sans usure (p plafonné à 0,95)", temporisation, -0.0072, 0.0001, 4)
    controle_vrai("graine 18 : la meilleure autre option est la passe au sol vers A5 (%s)" % autres[0][0],
                  autres[0][0] == "passe au sol vers A5")
    controle("graine 18 : note de la passe au sol vers A5", autres[0][1], -0.0199, 0.0001, 4)
    controle("graine 18 : écart e", e, 0.0127, 0.0002, 4)
    controle_vrai("graine 18, règle d'aujourd'hui : e dépasse deux fois le bruit maximal : A4 temporise à chaque décision "
                  "sur toute graine (c'est le constat du CEO ; sinon ces positions n'expliquent pas le blocage)", e > 2.0 * bruit)
    k_sans, _o = premiere_sortie(p_a4, partenaires, adversaires, 0.0, active=False)
    controle_vrai("graine 18, règle d'aujourd'hui : A4 temporise jusqu'à la fin de la période", k_sans is None)

    # L'usure : premier pas de décision où A4 ne temporise plus.
    k0, retenue = premiere_sortie(p_a4, partenaires, adversaires, 0.0)
    k_tot, _o = premiere_sortie(p_a4, partenaires, adversaires, 2.0 * bruit)
    k_sur, _o = premiere_sortie(p_a4, partenaires, adversaires, -2.0 * bruit)
    print("   Avec l'usure : A4 cesse de temporiser à la décision du pas %s de sa possession (sans bruit), en « %s » ; "
          "selon la graine, entre les pas %s et %s." % (k0, retenue[0] if retenue else "—", k_tot, k_sur))
    print("   Formule de contrôle : sortie au premier pas de décision t tel que %s × (t − %s) × 0,1 ≥ e ; e = %s donne t ≥ %s."
          % (fr(USURE, 3), fr(DELAI_USURE, 0), fr(e, 4), fr(DELAI_USURE + e / (USURE * DT), 1)))
    controle("graine 18, avec l'usure, sans bruit : décision du pas", k0, 47)
    controle("graine 18, avec bruit : au plus tôt, décision du pas", k_tot, 37)
    controle("graine 18, avec bruit : au plus tard, sur toute graine, décision du pas", k_sur, 57)
    deuxieme = autres[1]
    print("   Les quatre meilleures autres options : %s. L'écart entre les deux premières (%s) est sous 2 × bruit : "
          "l'option jouée à la sortie dépend de la graine." % (", ".join("%s %s" % (nom, fr(note, 4)) for nom, note, _d in autres[:4]),
                                                               fr(autres[0][1] - deuxieme[1], 4)))
    noter("Graine 18, pas 6 780 : A4 sous pression %s ; temporisation %s ; meilleure autre « %s » %s ; e = %s ; bruit maximal %s ; "
          "avec l'usure, A4 cesse de temporiser %s pas après avoir obtenu le ballon sans bruit (« %s »), entre %s et %s selon la graine ; "
          "sans l'usure, jamais"
          % (fr(pi, 3), fr(temporisation, 4), autres[0][0], fr(autres[0][1], 4), fr(e, 4), fr(bruit, 5), k0,
             retenue[0] if retenue else "—", k_tot, k_sur))


# ---------------------------------------------------------------------------------------- le programme

def main():
    print("DÉFENSE ET DUELS (étape 2), pas par pas de 0,1 s. Le pas 0 est l'état de départ ; le premier pas joué est le pas 1.")
    print("Réglages lus dans jeu/donnees/reglages/agents.json (%d valeurs)." % len(R))

    # ------------------------------------------------------------------ 0. les mêmes valeurs partout
    print()
    print("0. course.py et ballon.py ont-ils les valeurs du fichier de réglages ?")
    differents = [nom for nom in course.REGLAGES if course.REGLAGES[nom] != R[nom]]
    controle_vrai("course.py : mêmes valeurs que agents.json%s" % ("" if not differents else " (différentes : %s)" % ", ".join(differents)),
                  not differents)
    for nom in course.REGLAGES:
        course.REGLAGES[nom] = R[nom]
    paires = (("BASE", "ballon.roulement_base"), ("PAR_VITESSE", "ballon.roulement_par_vitesse"), ("AIR", "ballon.air"),
              ("GRAVITE", "ballon.gravite"), ("REBOND", "ballon.rebond"), ("CONSERVATION", "ballon.conservation_rebond"),
              ("REBONDS_MAX", "ballon.rebonds_max"), ("VITESSE_MAX_PASSE", "passe.vitesse_max"),
              ("ARRIVEE", "passe.vitesse_arrivee"), ("RAYON", "controle.rayon"), ("HAUTEUR_PIED", "ballon.hauteur_pied"),
              ("MARGE", "hors_terrain.marge"), ("PROFONDEUR", "hors_terrain.profondeur_filet"), ("ALLURE", "remise.allure"),
              ("DELAI", "remise.delai"), ("REACTION_MOYENNE", "anticipation.reaction_moyenne"),
              ("REACTION_ECART", "anticipation.reaction_ecart"))
    differents = [nom for attribut, nom in paires if getattr(ballon, attribut) != R[nom]]
    controle_vrai("ballon.py : mêmes valeurs que agents.json%s" % ("" if not differents else " (différentes : %s)" % ", ".join(differents)),
                  not differents)

    # ------------------------------------------------------------------ 1. S29
    print()
    print("1. S29 « cadrage » : A7 déplacé de (60 ; 0) vers le but à 2 m/s ; B4 posté en (66 ; 0), « tacle » 40, "
          "agressivité au cran 1 (seuil 0,70)")
    # Mise en place depuis le 2026-12-11 (décision du CTO) : B4 a « tacle » 40. Avec 50, la marge sous le seuil
    # n'était que de 0,007 : elle aurait sauté au premier réglage de l'Équilibreur.
    b4 = joueur("B", 4, 66.0, 0.0, agressivite_duel=1, tacle=40)
    sur = poursuite(b4, Porteur("A", 60.0, 0.0, 2.0), 60, cran_bloc=1)
    tableau("   S29 (B4, « tacle » 40)", sur, list(range(1, 31)) + [40, 50, 60])
    print("   Désignations : " + ", ".join("pas %d %s" % (k, o or "aucune") for k, o, _n in sur["options"]))
    controle("seuil de tacle, agressivité au cran 1 des deux réglages", sur["seuil"], 0.70, 1e-9, 2)
    controle_vrai("S29 (B4 « tacle » 40) : %s" % dire_le_tacle(sur), sur["tacle"] is None)
    controle("plus grande chance estimée à portée (0,693 avec « tacle » 50, moins 0,6 × 0,10)", sur["pdef_max"], 0.633, 0.001)
    controle_vrai("la marge sous le seuil est d'au moins 0,05",
                  sur["pdef_max"] is not None and sur["seuil"] - sur["pdef_max"] >= 0.05)
    controle_vrai("B4 choisit « cadrage » à chaque désignation", all(o == "cadrage" for _k, o, _n in sur["options"]))
    controle("note « cadrer » à la première désignation (0,25 + V du porteur)", sur["options"][0][2].get("cadrage"), 0.34, 0.01, 2)
    # Retouche du 2026-12-11 (après 2.2a2) : « presser 0,27 au plus » était faux ; le code mesure 0,291 au pas 16.
    k_max, presser_max = max(((k, nt["pressing"]) for k, _o, nt in sur["options"] if "pressing" in nt), key=lambda c: c[1])
    controle("S29 : plus grande note « presser » sur les désignations", presser_max, 0.291, 0.0005)
    controle("S29 : au pas", k_max, 16)
    noter("S29 : plus grande note « presser » sur les désignations : %s (pas %d), sous « cadrer »" % (texte(presser_max), k_max))
    noter("S29 (B4 « tacle » 40) : %s" % dire_le_tacle(sur))
    if sur["tacle"] is None:
        controle_vrai("B4 reste devant le porteur (entre lui et son but) du pas 1 au pas 60", all(ligne[1] < 0.0 for ligne in sur["lignes"]))
        proche = min(sur["lignes"], key=lambda ligne: ligne[2])
        controle("B4 s'approche du porteur jusqu'à (m)", proche[2], 0.55, 0.006, 2)
        controle("au pas", proche[0], 17)
        controle("distance entre B4 et le porteur dans la trame du pas 60 (m)", sur["lignes"][-1][2], 1.78, 0.02, 2)
        noter("S29 : B4 s'approche jusqu'à %s m du porteur (pas %d), puis se tient à %s m de lui dans les trames (pas 60) ; "
              "sa cible est à 2 m, il la suit avec un retard (R8, cible qui bouge)" % (fr(proche[2], 2), proche[0], fr(sur["lignes"][-1][2], 2)))
    b4 = joueur("B", 4, 66.0, 0.0, agressivite_duel=1)
    ancien = poursuite(b4, Porteur("A", 60.0, 0.0, 2.0), 60, cran_bloc=1)
    noter("S29, pour mémoire, l'ancienne mise en place (B4 « tacle » 50) : %s" % dire_le_tacle(ancien))
    b4 = joueur("B", 4, 75.0, 0.0, agressivite_duel=1)
    loin = poursuite(b4, Porteur("A", 60.0, 0.0, 2.0), 30, cran_bloc=1)
    controle_vrai("variante, B4 en (75 ; 0), 30 pas : jamais désigné, il ne bouge pas",
                  all(o is None for _k, o, _n in loin["options"]) and meme_point(ou(b4), jr(75.0, 0.0)))
    noter("S29, variante : dans la trame du pas 30, le porteur est encore à %s m de B4 (rayon de sortie : %s m)"
          % (fr(loin["lignes"][-1][2], 2), fr(loin["rayon"], 1)))

    # ------------------------------------------------------------------ 2. S30
    print()
    print("2. S30 « presser-couper »")
    b4 = joueur("B", 4, 57.0, 0.0, effort_pressing=1)
    cran1 = poursuite(b4, Porteur("A", 55.0, 0.0), 40)
    notes = cran1["options"][0][2]
    controle("(a) cran 1 : rayon de sortie (m)", cran1["rayon"], 4.0, 1e-9, 1)
    controle("(a) cran 1 : note « cadrer »", notes.get("cadrage"), 0.325, 0.0005)
    controle("(a) cran 1 : note « presser »", notes.get("pressing"), 0.11, 0.0005)
    controle_vrai("(a) cran 1 : B4 cadre, reste en (57 ; 0) et ne tacle pas",
                  all(o == "cadrage" for _k, o, _n in cran1["options"]) and cran1["tacle"] is None and meme_point(ou(b4), jr(57.0, 0.0)))
    b4 = joueur("B", 4, 57.0, 0.0, effort_pressing=5)
    cran5 = poursuite(b4, Porteur("A", 55.0, 0.0), 40)
    notes = cran5["options"][0][2]
    controle("(a) cran 5 : note « presser »", notes.get("pressing"), 0.41, 0.0005)
    controle_vrai("(a) cran 5 : B4 presse", cran5["options"][0][1] == "pressing")
    t = cran5["tacle"]
    controle("(a) cran 5 : pas du geste TACLER", None if t is None else t["pas"], 6)
    if t is not None:
        controle("(a) cran 5 : distance au porteur vue à ce pas (m)", t["ecart"], 1.278, 0.001)
        controle("(a) cran 5 : vitesse de B4 (m/s)", t["vitesse"], 2.361, 0.001)
        controle("(a) cran 5 : chance estimée", t["pdef"], 0.709, 0.001)
        controle("(a) cran 5 : chance de faute", t["faute"], 0.10, 1e-9, 2)
        noter("S30 (a), cran 5 : %s ; %s" % (dire_le_tacle(cran5), dire_les_issues(t)))
    b4 = joueur("B", 4, 62.0, 3.0)
    coupe = poursuite(b4, Porteur("A", 55.0, 0.0), 40, partenaires=[jr(80.0, 0.0)])
    notes = coupe["options"][0][2]
    controle("(b) note « couper »", notes.get("coupe_ligne"), 0.3875, 0.0005, 4)
    controle("(b) note « cadrer »", notes.get("cadrage"), 0.325, 0.0005)
    controle("(b) note « presser »", notes.get("pressing"), 0.148, 0.001)
    controle_vrai("(b) B4 coupe à chaque désignation, finit en (62 ; 0), sans tacler",
                  all(o == "coupe_ligne" for _k, o, _n in coupe["options"]) and coupe["tacle"] is None and meme_point(ou(b4), jr(62.0, 0.0)))
    arrive = [ligne[0] for ligne in coupe["lignes"] if meme_point((ligne[5], ligne[6]), jr(62.0, 0.0))]
    noter("S30 (b) : B4 est posé en (62 ; 0) au pas %s" % (arrive[0] if arrive else "jamais"))

    # ------------------------------------------------------------------ 3. S31, s31-force
    print()
    print("3. S31 « tacle » : A7 déplacé de (55 ; 0) vers le but à 5 m/s ; B4 posté en (65 ; 0)")
    b4 = joueur("B", 4, 65.0, 0.0)
    r31 = poursuite(b4, Porteur("A", 55.0, 0.0, 5.0), 40)
    tableau("   S31", r31, range(1, 41))
    print("   Désignations : " + ", ".join("pas %d %s" % (k, o or "aucune") for k, o, _n in r31["options"]))
    controle_vrai("pas 1 : personne n'est désigné (porteur à 9,5 m, rayon 8 m) ; pas 6 : B4 est désigné et cadre",
                  len(r31["options"]) >= 2 and r31["options"][0][1] is None and r31["options"][1][:2] == (6, "cadrage"))
    # Retouche du 2026-12-11 (après 2.2a2) : la borne « 0,27 au plus » est remplacée par la valeur calculée.
    k_max, presser_max = max(((k, nt["pressing"]) for k, _o, nt in r31["options"] if "pressing" in nt), key=lambda c: c[1])
    controle("S31 : plus grande note « presser » sur les désignations (porteur vu à 3,778 m)", presser_max, 0.224, 0.0005)
    controle("S31 : au pas", k_max, 11)
    noter("S31 : plus grande note « presser » sur les désignations : %s (pas %d), sous « cadrer »" % (texte(presser_max), k_max))
    t = r31["tacle"]
    controle("pas du geste TACLER", None if t is None else t["pas"], 14)
    if t is not None:
        controle("distance au porteur vue à ce pas (m)", t["ecart"], 1.419, 0.01)
        controle("vitesse de B4 (m/s)", t["vitesse"], 2.597, 0.01)
        controle("chance estimée (de face, B4 moins rapide que le porteur)", t["pdef"], 0.590, 0.005)
        controle("chance de faute", t["faute"], 0.10, 1e-9, 2)
        noter("S31 : %s" % dire_le_tacle(r31))
        noter("S31, %s" % dire_les_issues(t))

    print()
    print("   s31-force : A7 porteur figé en (55 ; 0) ; B4 en (56 ; 0), « tacle » 30, agressivité au cran 1 ; TACLER forcé au pas 1")
    pdef, a, _e = chance_du_defenseur(jr(56.0, 0.0), (0.0, 0.0), 30, jr(55.0, 0.0), (0.0, 0.0), 50, "A")
    controle("chance du défenseur (R83)", pdef, 0.53, 1e-9, 2)
    controle_vrai("le tacle est « de face »", a == 1)
    controle("chance de faute, agressivité du geste au cran 3 (R82)", chance_de_faute(a, 0.0), 0.10, 1e-9, 2)
    controle_vrai("tirages imposés (0,99 ; 0,20) : pas de faute, ballon_gagne", 0.99 >= chance_de_faute(a, 0.0) and 0.20 < pdef)
    controle_vrai("tirages imposés (0,99 ; 0,80) : pas de faute, defenseur_elimine", 0.80 >= pdef)
    libre = 1 + int(R["duel_sol.duree_elimination"])
    controle("B4 éliminé des pas 1 à 10 : il redécide au pas", libre, 11)
    b4 = joueur("B", 4, 56.0, 0.0, tacle=30, agressivite_duel=1)
    apres = poursuite(b4, Porteur("A", 55.0, 0.0), 30, cran_bloc=1, premier_pas=libre)
    arrive = [ligne[0] for ligne in apres["lignes"] if meme_point((ligne[5], ligne[6]), jr(57.0, 0.0))]
    controle_vrai("après l'élimination, B4 cadre et ne tacle plus : %s" % dire_le_tacle(apres),
                  apres["tacle"] is None and apres["options"][0][1] == "cadrage")
    controle("B4 est posé en (57 ; 0) au pas", arrive[0] if arrive else None, 17)

    # ------------------------------------------------------------------ 4. S32, S34, s34-force
    print()
    print("4. S32 « agressivite » : A7 déplacé de (55 ; 0) vers le but à 4 m/s ; B6 (« vitesse » 90) part de (50 ; 0)")

    def s32(cran_bloc, retard, tacle=True, depart=55.0):
        b6 = joueur("B", 6, depart - 5.0, 0.0, vitesse=90)
        return poursuite(b6, Porteur("A", depart, 0.0, 4.0), 60, cran_bloc=cran_bloc, retard=retard, tacle=tacle)

    print("   D'abord l'ancien calcul (course.py, 2026-12-10 : B6 lit le porteur avec un pas de retard, sans tacle) : le retrouve-t-on ?")
    ancien = s32(3, 1, tacle=False)
    a_portee = [ligne[0] for ligne in ancien["lignes"] if ligne[1] <= 1.5]
    devant = [ligne[0] for ligne in ancien["lignes"] if ligne[1] < 0.0]
    controle("retard 1 : premier état où B6 est à 1,5 m ou moins : pas", a_portee[0] if a_portee else None, 28)
    controle("retard 1 : écart à ce pas (m)", ligne_du_pas(ancien, 28)[1], 1.361, 0.001)
    controle("retard 1 : vitesse de B6 à ce pas (m/s)", ligne_du_pas(ancien, 28)[3], 6.290, 0.001)
    controle("retard 1 : B6 passe devant le porteur au pas", devant[0] if devant else None, 39)
    controle("retard 1 : vitesse de B6 à ce pas (m/s)", ligne_du_pas(ancien, 39)[3], 4.682, 0.001)

    print("   Puis le calcul qui fait foi : le porteur est déplacé avant la décision (retard 0), règles de l'étape 2 jouées.")
    sans_tacle = s32(3, 0, tacle=False)
    tableau("   S32, la poursuite sans tacle (ce que fait B6 au cran 1)", sans_tacle, range(18, 61))
    cran5 = s32(5, 0)
    t5 = cran5["tacle"]
    controle_vrai("cran 5 : B6 tacle", t5 is not None)
    if t5 is not None:
        controle("cran 5 : seuil de tacle", cran5["seuil"], 0.30, 1e-9, 2)
        controle_vrai("cran 5 : le tacle vient de dos", t5["a"] == -1)
        controle("cran 5 : chance de faute", t5["faute"], 0.33, 1e-9, 2)
        controle_vrai("cran 5 : chance estimée entre 0,35 et 0,45", 0.35 <= t5["pdef"] <= 0.45)
        noter("S32, cran 5 : %s" % dire_le_tacle(cran5))
        noter("S32, cran 5, %s" % dire_les_issues(t5))
    cran1 = s32(1, 0)
    controle("cran 1 : seuil de tacle", cran1["seuil"], 0.70, 1e-9, 2)
    controle_vrai("cran 1 : %s" % dire_le_tacle(cran1), cran1["tacle"] is None)
    devant = [ligne for ligne in cran1["lignes"] if ligne[1] < 0.0]
    if devant:
        noter("S32, cran 1 : B6 passe devant le porteur au pas %d, à %s m/s ; une fois devant, sa plus grande vitesse est %s m/s "
              "(il lui faudrait 6 m/s pour atteindre le seuil) ; plus grande chance estimée à portée : %s"
              % (devant[0][0], fr(devant[0][3]), fr(max(ligne[3] for ligne in devant)), texte(cran1["pdef_max"])))
    cran3 = s32(3, 0)
    noter("S32, pour mémoire, cran 3 : %s" % dire_le_tacle(cran3))

    print()
    print("   S34 « faute » : S32 au cran 5, quand le tirage donne une faute. La victime A7 cesse d'être déplacée et tire le coup franc.")
    if t5 is not None:
        lieu = t5["lieu"]
        a7 = course.Joueur(lieu[0], lieu[1], vx=4.0)
        pose = pas_de_pose(a7, lieu, R["remise.allure"])
        if pose is None:
            controle_vrai("S34 : A7 revient se poser sur le lieu de la faute", False)
        else:
            noter("S34 : faute au pas %d en %s ; A7, lancé à 4 m/s, freine, revient et est posé sur le lieu %d pas plus tard ; "
                  "remise_en_jeu (coup_franc) au pas %d" % (t5["pas"], ecrire(lieu, 1), pose, t5["pas"] + max(pose, int(R["remise.delai"]))))
        surface = s32(5, 0, depart=85.0)["tacle"]
        controle_vrai("variante : même pas de tacle que S32", surface is not None and surface["pas"] == t5["pas"])
        if surface is not None:
            u, v = uv(surface["lieu"])
            controle_vrai("variante : la faute est dans la surface de B (u = %s)" % fr(u, 1), u >= SURFACE_U and abs(v) <= SURFACE_V)
            if u - SURFACE_U <= SURFACE_V - abs(v):
                franc = jr(SURFACE_U, v)
            else:
                franc = jr(u, SURFACE_V if v > 0.0 else -SURFACE_V)
            controle_vrai("variante : le coup franc est ramené en (88,5 ; 0)", meme_point(franc, jr(88.5, 0.0)))
            a7 = course.Joueur(surface["lieu"][0], surface["lieu"][1], vx=4.0)
            pose = pas_de_pose(a7, franc, R["remise.allure"])
            if pose is None:
                controle_vrai("S34, variante : A7 se pose sur le lieu du coup franc", False)
            else:
                noter("S34, variante : faute au pas %d en %s ; A7 porte le ballon en (88,5 ; 0), posé %d pas plus tard ; "
                      "remise_en_jeu au pas %d" % (surface["pas"], ecrire(surface["lieu"], 1), pose,
                                                  surface["pas"] + max(pose, int(R["remise.delai"]))))

    print()
    print("   s34-force : A7 porteur en (55 ; 0) ; B6 en (54 ; 0) ; TACLER forcé au pas 1, agressivité du geste au cran 5")
    _pdef, a, _e = chance_du_defenseur(jr(54.0, 0.0), (0.0, 0.0), 50, jr(55.0, 0.0), (0.0, 0.0), 50, "A")
    controle_vrai("le tacle est « de dos »", a == -1)
    faute = chance_de_faute(a, 1.0)
    controle("chance de faute (0,10 + 0,15 + 0,08)", faute, 0.33, 1e-9, 2)
    controle_vrai("tirage imposé 0,20 : faute", 0.20 < faute)
    controle("remise_en_jeu (coup_franc) en (55 ; 0), où A7 se trouve déjà : au pas", 1 + int(R["remise.delai"]), 51)
    a7 = course.Joueur(*jr(96.0, 0.0))
    pose = pas_de_pose(a7, jr(88.5, 0.0), R["remise.allure"])
    controle_vrai("s34-force-surface : A7 porte le ballon de (96 ; 0) à (88,5 ; 0) en moins de remise.delai pas",
                  pose is not None and pose <= int(R["remise.delai"]))
    if pose is not None:
        controle("s34-force-surface : remise_en_jeu en (88,5 ; 0) au pas", 1 + max(pose, int(R["remise.delai"])), 51)
        noter("s34-force-surface : A7 est posé en (88,5 ; 0), ballon au pied, au pas %d ; il attend la remise du pas 51" % (1 + pose))

    # ------------------------------------------------------------------ 5. S33, s33-force, S20
    print()
    print("5. S33 « dribble » : A7 (« dribble » 80, curseur au cran 5) en (55 ; 0) ; B4 figé (« tacle » 30) en (56,5 ; 0)")
    note, point, p = note_du_dribble(jr(55.0, 0.0), jr(56.5, 0.0), 80, 30, 5, "A")
    controle("réussite estimée du dribble (R47)", p, 0.75, 1e-9, 2)
    controle_vrai("D = (60,5 ; 0)", meme_point(point, jr(60.5, 0.0)))
    controle("note du dribble", note, 0.0641, 0.0002, 4)
    pression = min(1.0, max(0.0, 1.0 - 1.5 / R["pression.rayon"]))
    bruit = R["decision.bruit"] * 0.5 + R["decision.bruit_pression"] * pression * 0.5
    controle_vrai("l'écart avec la meilleure autre option (−0,0064) dépasse deux fois le bruit maximal (%s) : il dribble sur toute graine"
                  % fr(bruit, 4), note + 0.0064 > 2.0 * bruit)
    pdef, a, _e = chance_du_defenseur(jr(56.5, 0.0), (0.0, 0.0), 30, jr(55.0, 0.0), (0.0, 0.0), 80, "A")
    controle("chance du défenseur (R83), sans tirage de faute", pdef, 0.35, 1e-9, 2)
    bas, haut = ballon.fourchette(20, 1.0 - pdef)
    noter("S33 et s33-force : chance du défenseur %s ; defenseur_elimine %s ; sur vingt graines : entre %d et %d fois (13 en moyenne)"
          % (fr(pdef, 2), fr(1.0 - pdef, 2), bas, haut))
    controle_vrai("s33-force, tirage imposé 0,50 : defenseur_elimine ; tirage imposé 0,20 : ballon_gagne", 0.50 >= pdef > 0.20)
    vitesse_a_50 = R["deplacement.vitesse_plancher"] + 0.5 * R["deplacement.vitesse_etendue"]
    a7 = course.Joueur(*jr(55.0, 0.0), vitesse=attribut_pour(R["conduite.part_vitesse"] * vitesse_a_50))
    for _k in range(5):
        course.pas_nouveau(a7, jr(60.5, 0.0), 1.0, 105.0, 68.0)
    noter("s33-force, defenseur_elimine : A7 conduit vers (60,5 ; 0) ; dans la trame du pas 5 il est en (%s ; 0), à %s m/s"
          % (fr(a7.x + 52.5, 2), fr(rapidite(a7), 2)))
    note, _point, _p = note_du_dribble(jr(55.0, 0.0), jr(56.0, 0.0), 50, 50, 3, "A")
    controle("S20, variante (B4 figé à 1 m) : note du dribble, qui bat la conduite de côté (−0,0196)", note, 0.0074, 0.0002, 4)
    note, _point, _p = note_du_dribble(jr(20.0, 0.0), jr(21.5, 0.0), 50, 50, 3, "A")
    controle_vrai("S21 : le dribble (note %s) ne bat pas le dégagement (%s) : le constat ne change pas"
                  % (fr(note, 4), fr(R["degagement.note"], 2)), note < R["degagement.note"])

    # ------------------------------------------------------------------ 6. S35
    print()
    print("6. S35 « duel-aerien » : passe lobée sans erreur, 15 m/s à l'horizontale")

    def s35(u_depart, u_chute, avec_b=True, ecart=0.0, gardien=None):
        champ = [joueur("A", 10, u_chute if ecart == 0.0 else 100.0, ecart, taille=190)]
        if avec_b:
            champ.append(joueur("B", 4, u_chute + 0.5 if ecart == 0.0 else 100.0, -ecart, taille=170))
        return vol_lobe(u_depart, u_chute, champ, gardien), champ

    c, champ = s35(40.0, 85.0)
    print("   45 m, A10 en (85 ; 0), B4 en (85,5 ; 0) : " + dire_le_contact(c))
    controle_vrai("45 m : il y a duel aérien", c["quoi"] == "duel")
    controle("45 m : hauteur du ballon au duel (m)", c["h"], 1.42, 0.01, 2)
    r_a, r_b = portee_de_tete(champ[0]), portee_de_tete(champ[1])
    controle("portée de A10 (m)", r_a, 2.20, 1e-9, 2)
    controle("portée de B4 (m)", r_b, 2.00, 1e-9, 2)
    chance = borner_p(R["duel_aerien.base"] + R["duel_aerien.pente"] * (r_a - r_b))
    controle("chance du joueur de l'équipe A", chance, 0.80, 1e-9, 2)
    bas, haut = ballon.fourchette(20, chance)
    arret = ballon.roulement(R["duel_aerien.vitesse_tete"], "nouveau")[-1]
    if c["quoi"] == "duel":
        point = jr(c["u"], 0.0)
        noter("S35 : %s ; A10 gagne %s fois sur 1, soit entre %d et %d fois sur vingt graines" % (dire_le_contact(c), fr(chance, 2), bas, haut))
        noter("S35, tête de A10 : vers A11 (à %s m de A10, %s m du ballon) ; tête de B4 : vers B5 (à %s m de B4) ; le ballon part à %s m/s "
              "et, si personne ne le prend, s'arrête après %s m, %d pas plus tard"
              % (fr(dist(ou(champ[0]), jr(90.0, 8.0)), 2), fr(dist(point, jr(90.0, 8.0)), 2), fr(dist(ou(champ[1]), jr(80.0, -8.0)), 2),
                 fr(R["duel_aerien.vitesse_tete"], 0), fr(arret[1], 1), arret[0]))
    c, _champ = s35(40.0, 85.0, avec_b=False)
    print("   45 m, sans B4 ni B5 : " + dire_le_contact(c))
    controle_vrai("sans B : pas de duel, contrôle du pied par A10", c["quoi"] == "controle")
    controle("sans B : hauteur du ballon au contrôle (m)", c["h"], 0.96, 0.01, 2)
    # Tâche 2.2g (2026-12-13, sous R59) : l'ancienne formule (0,95 − 0,02 × 1 − 0,10 = 0,83) est retirée avec ses
    # réglages. Chance de rater d'un joueur libre, prêt, « controle » 50 : base × facteur aérien × hausse de vitesse.
    rate = (R["controle.rate_base"] * R["controle.facteur_aerien"]
            * (1.0 + R["controle.hausse_vitesse"] * max(0.0, R["passe.lobee_vitesse"] - R["controle.vitesse_facile"])))
    controle("sans B : chance de rater le contrôle (R59, tâche 2.2g ; avant : 0,17)", rate, 0.03125, 1e-9, 5)
    place_du_gardien = jr(103.0, 0.0)
    c, _champ = vol_lobe(57.5, 102.5, [], place_du_gardien), None
    print("   gardien seul, chute en (102,5 ; 0) : " + dire_le_contact(c))
    controle_vrai("gardien seul : il prend le ballon (R70)", c["quoi"] == "gardien")
    controle("gardien seul : hauteur du ballon à la prise (m)", c["h"], 0.68, 0.01, 2)
    c, _champ = s35(57.5, 102.5, ecart=1.0, gardien=place_du_gardien)
    print("   gardien, A10 en (100 ; 1), B4 en (100 ; −1) : " + dire_le_contact(c))
    controle_vrai("gardien, A10 et B4 : le duel a lieu avant la prise du gardien", c["quoi"] == "duel")
    if c["quoi"] == "duel":
        # R57, précision du 2026-12-11 : A10 et B4 freinent, se posent sur le point de chute et y attendent le ballon.
        controle_vrai("gardien, A10 et B4 : A10 et B4 sont posés sur le point de chute (102,5 ; 0) au moment du duel",
                      all(meme_point(ou(j), jr(102.5, 0.0)) for j in _champ))
        controle_vrai("gardien, A10 et B4 : duel au pas 29 (ou 30 selon l'arrondi : égalité exacte, comme le duel de 45 m) : pas %d"
                      % c["pas"], c["pas"] in (29, 30))
        controle("gardien, A10 et B4 : u du ballon au duel (m)", c["u"], 101.0, 0.01, 2)
        controle("gardien, A10 et B4 : hauteur du ballon au duel (m)", c["h"], 1.42, 0.01, 2)
        controle("gardien, A10 et B4 : distance du gardien au ballon (m)", c["gardien_a"], 2.0, 0.01, 2)
        noter("S35, gardien, A10 et B4 (course avec freinage, R57 précisée le 2026-12-11) : %s ; le gardien est alors à %s m du ballon"
              % (dire_le_contact(c), fr(c["gardien_a"], 2)))
    c, _champ = s35(40.0, 70.0)
    print("   30 m : " + dire_le_contact(c))
    controle_vrai("30 m : pas de duel aérien", c["quoi"] != "duel")
    c44, _champ = s35(40.0, 84.0)
    noter("S35, pour mémoire : le duel de 45 m a lieu quand le ballon est exactement à 1,5 m des joueurs (égalité) ; avec une passe "
          "de 44 m (A10 en (84 ; 0), B4 en (84,5 ; 0)) : %s" % dire_le_contact(c44))

    # ------------------------------------------------------------------ 7. S36, S06, S37, S38
    print()
    print("7. S36 « ligne-alignee », S06 à l'étape 2, S37 « marquage », S38 « couverture »")
    table = photos("base-442-pressing-1")
    equipe = lire_json("jeu", "donnees", "equipes", "equipe-a.json")["joueurs"]
    vise, ligne, meneur = bloc_sans_ballon(table, equipe, 3)
    controle_vrai("S36 : la ligne défensive est faite des numéros 2, 3, 4, 5 (calculé : %s)" % ligne, sorted(ligne) == [2, 3, 4, 5])
    controle("S36 : le meneur est le numéro", meneur, 2)
    controle("S36 : u visé du meneur", vise[meneur][0], 32.875, 1e-6)
    controle_vrai("S36 : les quatre défenseurs visent le même u (R77)", all(vise[numero][0] == vise[meneur][0] for numero in ligne))
    proche = min(dist(jr(p[0], p[1]), jr(52.5, 0.0)) for p in vise.values())
    controle_vrai("S36 : aucun joueur de A n'a le porteur dans son rayon de sortie du cran 1 (le plus proche vise un point à %s m ; rayon %s m)"
                  % (fr(proche, 2), fr(rayon_de_sortie(1), 1)), proche > rayon_de_sortie(1))
    for cran, attendu in ((1, 32.5), (5, 17.5)):
        vise, _ligne, _meneur = bloc_sans_ballon(table, equipe, cran)
        us = [p[0] for p in vise.values()]
        controle("S06 à l'étape 2, compacité au cran %d : distance entre le plus haut et le plus bas (m)" % cran, max(us) - min(us), attendu, 1e-6, 2)

    a7_vise, b10 = jr(40.0, 0.0), jr(37.0, 4.0)
    controle_vrai("S37 : B10 est à marquage.rayon ou moins de la position visée de A7 (%s m)" % fr(dist(a7_vise, b10), 2),
                  dist(a7_vise, b10) <= R["marquage.rayon"])
    cible, m = marquage(a7_vise, b10, "A", 5)
    controle("S37 : M, u", uv(m)[0], 35.01, 0.006, 2)
    controle("S37 : M, v", uv(m)[1], 3.79, 0.006, 2)
    controle("S37, cran 5 : cible de A7, u", uv(cible)[0], 37.01, 0.005, 2)
    controle("S37, cran 5 : cible de A7, v", uv(cible)[1], 2.27, 0.005, 2)
    controle_vrai("S37, cran 1 : la cible ne bouge pas", meme_point(marquage(a7_vise, b10, "A", 1)[0], a7_vise))
    a7 = joueur("A", 7, 40.0, 0.0)
    noter("S37, cran 5 : A7 est posé en %s au pas %s (allure de placement %s)"
          % (ecrire(cible), pas_de_pose(a7, cible, R["placement.allure_base"]), fr(R["placement.allure_base"], 1)))

    a7 = joueur("A", 7, 40.0, 0.0)
    a8 = joueur("A", 8, 40.0, -10.0)
    b9 = Porteur("B", 45.0, 0.0)
    controle_vrai("S38 : seul A7 a le porteur dans son rayon de sortie",
                  dist(ou(a7), b9.a(0)[0]) <= rayon_de_sortie(3) < dist(ou(a8), b9.a(0)[0]))
    r38 = poursuite(a7, b9, 40)
    notes = r38["options"][0][2]
    controle("S38 : note « cadrer » de A7", notes.get("cadrage"), 0.34, 0.005, 2)
    controle("S38 : note « presser » de A7", notes.get("pressing"), 0.20, 1e-9, 2)
    controle_vrai("S38 : A7 cadre, finit en (43 ; 0), sans tacler",
                  all(o == "cadrage" for _k, o, _n in r38["options"]) and r38["tacle"] is None and meme_point(ou(a7), jr(43.0, 0.0)))
    arrive = [ligne[0] for ligne in r38["lignes"] if meme_point((ligne[5], ligne[6]), jr(43.0, 0.0))]
    quitte = a7.poste
    couvre = (a8.x + R["defense.part_couverture"] * (quitte[0] - a8.x), a8.y + R["defense.part_couverture"] * (quitte[1] - a8.y))
    controle_vrai("S38 : A8 couvre en (40 ; −5)", meme_point(couvre, jr(40.0, -5.0)))
    noter("S38 : A7 est posé en (43 ; 0) au pas %s ; A8 est posé en (40 ; −5) au pas %s (allure de placement %s)"
          % (arrive[0] if arrive else "jamais", pas_de_pose(a8, couvre, R["placement.allure_base"]), fr(R["placement.allure_base"], 1)))

    # ------------------------------------------------------------------ 8. R68 : S25 et S27
    print()
    print("8. R68 : le gardien provisoire lit gardien_provisoire.vitesse (%s m/s) et .acceleration (%s m/s²)"
          % (fr(R["gardien_provisoire.vitesse"], 1), fr(R["gardien_provisoire.acceleration"], 1)))
    print("   Aujourd'hui le code lui donne la vitesse d'un joueur à 50 (7 m/s). Allure pour aller chercher le ballon : %s." % fr(R["remise.allure"], 1))
    franchit, ramassage, pose = s25(R["gardien_provisoire.vitesse"], False)
    controle("S25, gardien à l'arrêt à sa place (calcul de ballon.py) : ramassé, en pas après la sortie", ramassage, 38)
    controle("S25, gardien à l'arrêt à sa place (calcul de ballon.py) : posé au six mètres, en pas après la sortie", pose, 93)
    for nom, vitesse_max in (("R68 appliquée (%s m/s)" % fr(R["gardien_provisoire.vitesse"], 0), R["gardien_provisoire.vitesse"]),
                             ("code d'aujourd'hui, supposé (7 m/s)", 7.0)):
        franchit, ramassage, pose = s25(vitesse_max, True)
        noter("S25, %s, le gardien suit le tir pendant le vol : sortie au pas %d ; ballon ramassé %s s après ; posé au six mètres %s s après ; "
              "remise jouée vers le pas %d" % (nom, franchit, fr(ramassage / 10.0, 1), fr(pose / 10.0, 1),
                                               franchit + max(pose, int(R["remise.delai"]))))
    reference, _positions = ballon.s27()
    mien = s27(R["gardien_provisoire.vitesse"], False)
    controle_vrai("S27, gardien à l'arrêt à sa place : ce programme retrouve ballon.py (ramassé %s, pris par B10 %s, posé %s)"
                  % (mien.get("gardien"), mien.get("tireur"), mien.get("pose")),
                  all(mien.get(cle) == reference.get(cle) for cle in ("franchit", "gardien", "tireur", "pose")))
    controle("S27, gardien à l'arrêt à sa place : ramassé dans le filet, en pas après le but", mien.get("gardien"), 17)
    retour = ballon.retour_dans_son_camp(97.0)
    for nom, vitesse_max in (("R68 appliquée (%s m/s)" % fr(R["gardien_provisoire.vitesse"], 0), R["gardien_provisoire.vitesse"]),
                             ("code d'aujourd'hui, supposé (7 m/s)", 7.0)):
        r = s27(vitesse_max, True)
        if "pose" in r:
            noter("S27, %s, le gardien suit le tir pendant le vol : but au pas %d ; ballon ramassé %s s après ; pris par B10 %s s après ; "
                  "posé au centre %s s après ; A10 repasse la médiane %s s après ; coup d'envoi %s s après le but (calcul ; le moteur a mesuré 11,5)"
                  % (nom, r["franchit"], fr(r["gardien"] / 10.0, 1), fr(r["tireur"] / 10.0, 1), fr(r["pose"] / 10.0, 1),
                     fr(retour / 10.0, 1), fr(max(r["pose"], int(R["remise.delai"]), retour) / 10.0, 1)))
        else:
            controle_vrai("S27, %s : le ballon arrive au centre (étapes atteintes : %s)" % (nom, sorted(r.keys())), False)

    # s27-engagement : pourquoi le moteur joue le coup d'envoi 11,5 s après le but, et non 11,0 s (ajout du 2026-12-11,
    # reprise après la tâche 2.1b ; jamais lancé à l'écriture). Le calcul ci-dessus (ballon.retour_dans_son_camp) fait
    # courir A10 tout droit vers (40 ; 0) et compte le pas où il FRANCHIT la médiane, lancé. Dans le moteur, sa cible
    # est ramenée sur la médiane (R95, point 1) puis repoussée hors du rond central : (52,5 ; 9,15), où il s'ARRÊTE
    # (R8, freinage). Le chemin est plus long de 0,93 m, et il freine avant d'y être : il n'est « dans son camp »
    # qu'au pas où il se pose.
    print()
    print("   s27-engagement : A10 part de (97 ; 0), à l'arrêt, au pas qui suit le but, à l'allure %s." % fr(R["remise.allure"], 1))
    a10 = course.Joueur(97.0 - 52.5, 0.0)
    sur_la_mediane = (0.0, 0.0 - R["engagement.rayon_rond"])
    controle("s27-engagement : distance de A10 à sa vraie cible, sur la médiane, hors du rond (m)",
             dist((a10.x, a10.y), sur_la_mediane), 45.43, 0.005, 2)
    pose_a10 = pas_de_pose(a10, sur_la_mediane, R["remise.allure"])
    controle("s27-engagement : A10 posé sur la médiane, en pas après le but (mesuré sur le moteur : 115, coup d'envoi au pas 119)",
             pose_a10, 115, 1)
    noter("s27-engagement : A10 franchirait la médiane %s s après le but s'il courait tout droit vers (40 ; 0) (ancien calcul) ; "
          "sa vraie cible est (52,5 ; 9,15), à %s m : il s'y pose %s s après le but ; coup d'envoi %s s après le but (moteur : 11,5)"
          % (fr(retour / 10.0, 1), fr(dist((97.0 - 52.5, 0.0), sur_la_mediane), 2),
             texte(None if pose_a10 is None else pose_a10 / 10.0, 1),
             texte(None if pose_a10 is None else max(pose_a10, int(R["remise.delai"])) / 10.0, 1)))

    # ------------------------------------------------------------------ 9. S43 : le blocage de la graine 18
    # Ajout du 2026-12-12, pas lancé. Mise en place SUPPOSÉE : seuls A4 (−45,1 ; 7,25 dans le journal) et la distance
    # de B10 (3,7 m) viennent du constat du CEO ; A9 et B5 sont posés pour que la passe et la passe lobée soient fermées.
    print()
    print("   Tâche 2.2f : f de R37 se lit au temps (passeur_ligne.py) ; ses valeurs de départ sont-elles celles du fichier ?")
    controler_passeur_ligne()
    print()
    print("9. S43 « blocage » : A4 porteur en (7,4 ; −7,25) ; B10 libre en (11,1 ; −7,25), sur la ligne vers A9 ; "
          "A9 figé en (42,4 ; −7,25) ; B5 figé en (43,4 ; −7,25)")
    print("   Usure de la temporisation (proposition) : %s note par seconde au-delà de %s pas de possession"
          % (fr(USURE, 3), fr(DELAI_USURE, 0)))
    p_a4, p_a9, p_b5 = jr(7.4, -7.25), jr(42.4, -7.25), jr(43.4, -7.25)
    b10 = joueur("B", 10, 11.1, -7.25)
    r43 = poursuite(b10, Porteur("A", 7.4, -7.25), 100, partenaires=[p_a9])
    notes = r43["options"][0][2]
    controle("S43 : B10, note « cadrer » (0,25 + V du porteur, au plancher 0,005)", notes.get("cadrage"), 0.255, 0.0005)
    controle("S43 : B10, note « couper » (0,20 + 2 × (0,04103 − 0,005))", notes.get("coupe_ligne"), 0.2721, 0.0005, 4)
    controle("S43 : B10, note « presser » (0,30 − 0,02 × 3,7)", notes.get("pressing"), 0.226, 0.0005)
    controle_vrai("S43 : B10 coupe à chaque désignation, ne bouge pas de (11,1 ; −7,25) et ne tacle pas (règle d'aujourd'hui)",
                  all(o == "coupe_ligne" for _k, o, _n in r43["options"]) and r43["tacle"] is None
                  and meme_point(ou(b10), jr(11.1, -7.25)))
    adversaires, partenaires = [jr(11.1, -7.25), p_b5], [(9, p_a9)]
    options, non_calculees, pi = options_du_porteur(p_a4, partenaires, adversaires, t=int(R["controle.delai"]))
    controle_vrai("S43 : ni tir, ni centre, ni dribble, ni dégagement ne sont évalués (%s)" % (", ".join(non_calculees) or "aucun"),
                  not non_calculees)
    controle("S43 : pression sur A4 (B10 à 3,7 m)", pi, 0.075, 1e-9)
    print("   Notes de A4 à sa première décision (pas %d), sans bruit :" % int(R["controle.delai"]))
    for nom, note, _d in options:
        print("     %-34s %s" % (nom, fr(note, 4)))
    par_nom = {nom: note for nom, note, _d in options}
    # 2026-12-15 (correction de 2.2f, point 98) : B10 reste « dans ses jambes » (f = 1) ; B5, 1 m derrière A9, donne
    # pr = 0,75 : p = 0,95 − 0,21 − 0,5 − 0,2 × (0,075 + 0,75) = 0,075 (0,225 avant), note −0,0871 (−0,0663 avant).
    controle("S43 : passe au sol vers A9 (p = 0,075 depuis le 15 ; 0,225 avant)", par_nom.get("passe au sol vers A9"), -0.0871, 0.0001, 4)
    controle("S43 : passe lobée vers A9 (p = 0,29)", par_nom.get("passe lobée vers A9"), -0.0573, 0.0001, 4)
    controle("S43 : conduite vers le but (p = 0,419)", par_nom.get("conduite vers le but"), -0.1381, 0.0001, 4)
    controle("S43 : conduite vers les v positifs (p = 0,798)", par_nom.get("conduite vers les v positifs"), -0.0447, 0.0001, 4)
    controle("S43 : conduite vers les v négatifs (p = 0,740)", par_nom.get("conduite vers les v négatifs"), -0.0590, 0.0001, 4)
    controle("S43 : temporisation, sans usure (p = 0,925)", par_nom.get("temporisation"), -0.0135, 0.0001, 4)
    bruit = bruit_maximal(pi)
    controle("S43 : bruit maximal d'une note (R48, attributs à 50)", bruit, 0.00575, 1e-9, 5)
    autres = sorted((note for nom, note, _d in options[:-1]), reverse=True)
    ecart = par_nom["temporisation"] - autres[0]
    controle("S43 : écart entre la temporisation et la meilleure autre option", ecart, 0.0313, 0.0001, 4)
    controle_vrai("S43, règle d'aujourd'hui : cet écart dépasse deux fois le bruit maximal (%s) : A4 temporise à chaque "
                  "décision, sur toute graine (point fixe)" % fr(2.0 * bruit, 4), ecart > 2.0 * bruit)
    controle_vrai("S43 : la conduite vers les v positifs devance la deuxième autre option de plus de deux fois le bruit "
                  "(c'est elle qui sort A4, sur toute graine)", autres[0] - autres[1] > 2.0 * bruit)
    k_sans, _o = premiere_sortie(p_a4, partenaires, adversaires, 0.0, active=False)
    controle_vrai("S43, règle d'aujourd'hui : A4 temporise jusqu'à la fin d'une période de 45 minutes (27 000 pas)", k_sans is None)
    k0, retenue = premiere_sortie(p_a4, partenaires, adversaires, 0.0)
    k_tot, _o = premiere_sortie(p_a4, partenaires, adversaires, 2.0 * bruit)
    k_sur, _o = premiere_sortie(p_a4, partenaires, adversaires, -2.0 * bruit)
    controle("S43, avec l'usure, sans bruit : A4 cesse de temporiser à la décision du pas", k0, 62)
    controle_vrai("S43 : il choisit alors « conduite vers les v positifs » (%s)" % (retenue[0] if retenue else "rien"),
                  retenue is not None and retenue[0] == "conduite vers les v positifs")
    controle("S43, avec bruit : au plus tôt, décision du pas", k_tot, 52)
    controle("S43, avec bruit : au plus tard, sur toute graine, décision du pas", k_sur, 77)
    if retenue is not None:
        noter("S43 : sans usure, A4 temporise à chaque décision (écart %s, bruit maximal %s) ; avec l'usure (%s par seconde "
              "au-delà de %s pas), il part au pas %d sans bruit, entre les pas %s et %s selon la graine, en conduite vers %s"
              % (fr(ecart, 4), fr(bruit, 5), fr(USURE, 3), fr(DELAI_USURE, 0), k0, k_tot, k_sur, ecrire(retenue[2])))

    print()
    print("   S40 avec l'usure : A7 en (55 ; 0), B3, B4, B5 figés à 5 m ; durée 30 pas")
    s40_adv = [jr(60.0, 0.0), jr(58.54, 3.54), jr(58.54, -3.54)]
    options, _non, pi = options_du_porteur(jr(55.0, 0.0), [], s40_adv, t=27)
    par_nom = {nom: note for nom, note, _d in options}
    controle("S40 : temporisation à la dernière décision (pas 27), usure comprise (inchangée)", par_nom["temporisation"], 0.0682, 0.0001, 4)
    controle("S40 : conduite vers le but (fiche s40.json : −0,0002)", par_nom["conduite vers le but"], -0.00015, 0.00002, 5)
    controle("S40 : conduite de côté (fiche s40.json : −0,0022)", par_nom["conduite vers les v positifs"], -0.0021, 0.0002, 4)
    controle_vrai("S40 : le délai d'usure (%s pas) dépasse la dernière décision (pas 27) : S40 ne change pas" % fr(DELAI_USURE, 0),
                  DELAI_USURE > 27)
    k_40, _o = premiere_sortie(jr(55.0, 0.0), [], s40_adv, 0.0)
    noter("S40, pour mémoire, si elle durait plus longtemps : A7 cesserait de temporiser au pas %s (sans bruit)" % k_40)

    # ------------------------------------------------------------------ 10. La graine 18, positions réelles du pas 6 780
    partie_10()

    # ------------------------------------------------------------------ fin
    print()
    print("VALEURS À REPORTER dans specs/moteur-de-match/01-etapes-1-2.md (section « Étape 2 : situations forcées et situations revues ») :")
    for ligne in A_REPORTER:
        print("  - " + ligne)
    print()
    if course.ECARTS == 0:
        print("RÉSULTAT : aucun écart")
        return 0
    print("RÉSULTAT : %d ÉCART(S). Rendre les lignes ÉCART ci-dessus à design-technique avant de reporter quoi que ce soit." % course.ECARTS)
    return 1


if __name__ == "__main__":
    sys.exit(main())
