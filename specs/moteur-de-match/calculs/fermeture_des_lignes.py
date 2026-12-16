#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Fermeture des lignes de passe (cycle 2.6, lot 1 : R116 à R118, 2026-12-16) : recalcul des scènes S65 à S70 de
specs/moteur-de-match/02-cycle-2-6-lot-1-fermeture-des-lignes.md, à partir des règles écrites, pas par pas (0,1 s).

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/fermeture_des_lignes.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise course.py (R8, la course) et passeur_ligne.py
(R37 lue au temps, tâche 2.2f corrigée le 15 : c'est la lecture codée aujourd'hui ; durée de course de R75 et R115).

ÉTAT AU 2026-12-16, À LIRE : écrit par design-technique, qui n'a aucun outil pour exécuter un programme. CE PROGRAMME
N'A JAMAIS ÉTÉ LANCÉ. À lancer par le CEO ; en cas d'ÉCART ou d'erreur, rendre la sortie à design-technique.

Ce qu'on doit voir :
- pour chaque scène, les cibles du premier pas, qui ferme quelle ligne, les positions à la fin, et pour S68 et S70 les
  notes du porteur à sa décision ;
- des lignes CONFORME / ÉCART. Trois sortes de contrôles :
  (a) les nombres écrits dans la spécification (section 6 et section 9), tels quels ou corrigés par la relecture ;
  (b) les constats de la section 6 (« ce qu'on voit »), contrôlés avec la lecture de R118 RETENUE PAR LA RELECTURE
      (« passeur », voir plus bas) ;
  (c) les affirmations de la relecture (« relecture : ... »), par exemple que la règle écrite ne montre pas S67 ;
- des lignes À REPORTER (valeurs que personne n'a calculées à la main, à recopier dans la spécification) ;
- en dernière ligne, « RÉSULTAT : aucun écart » ou « RÉSULTAT : N écart(s) ».

Deux lectures de R118 (« ligne déjà fermée ») sont calculées :
- « largeur » : la règle ÉCRITE le 16 : un corps à passe.couloir_ouvert (3 m) ou moins du segment [B, D_X], projeté en
  0 < t ≤ L − ombre.distance_receveur ;
- « passeur » : la PROPOSITION de la relecture : la ligne est déjà fermée si la fermeture que lirait le passeur (R37,
  2.2f corrigée le 15, la même fonction partagée), avec ce corps à sa cible du pas, vaut 1.

Les lectures que ce programme suppose (à corriger ici si la spécification les tranche autrement) :
- repère de l'équipe A, qui défend le but en u = 0 ; B attaque ce but. V est la carte R34 de B (distance à (0 ; 0)) ;
- un joueur « déplacé » par la situation l'est au début du pas, avant les décisions ; au pas du_pas il est au départ, à
  l'arrêt (sa vitesse est son déplacement du pas d'avant : voir s63.json) ;
- A1 (gardien) et, sauf dans S68, A4 sont figés : ils ne décident rien, ne sont ni couvreurs, ni « corps déjà placés »
  de R118, ni joueurs du lot ; ils comptent pour le hors-jeu et comme adversaires du porteur ;
- la place visée T d'un joueur est son poste (la situation remplace R21 ; R23, R24 neutres aux crans 3) ;
- désignation : R115 telle que codée le 15 (retouche du va-et-vient éteinte par défaut), porteur immobile : rang 1 si la
  distance au point de cadrage K est au plus le rayon de sortie (8 m au cran 3), rang 2 si le porteur est dans ce rayon ;
  plus petit k, puis le désigné en place, puis la course la plus courte, puis le plus petit numéro ; au pas 1, puis tous
  les defense.periode pas, et au cas (e) relu ;
- R76 : notes au pas de la désignation, sur les positions réelles ; R102, R103 et les duels ne sont pas rejoués (tacle 0) ;
- R117 « premier arrivé » : DureeDeCourse (passeur_ligne.duree_de_course, R7 à 50 : 7 m/s, 4 m/s²) de la position
  réelle au point d'ombre S, sans réaction, comparée telle quelle (pas arrondie au pas) ; à égalité, le plus petit numéro ;
- hors-jeu d'une menace (R62 vu par A) : u < min(u du ballon, u de l'avant-dernier joueur de A, 52,5), strictement ;
- porteur (R31 à R49) : dans le repère de B, comme defense.py (options_du_porteur), lecture de la ligne de 2.2f corrigée le
  15 (jusqu'à W, points lus au centième, terme de réception) ; risque_passe et longueur_passe au cran 3 ; tir, centre et
  dribble seulement signalés s'ils sont évalués (aucun ne l'est dans ces scènes, sauf dribble si un défenseur est à
  moins de 2 m) ; le bruit de R48 n'est pas tiré : le programme dit si l'écart entre les deux meilleures notes dépasse
  deux fois le bruit maximal (choix sûr sur toute graine) ;
- passe lobée, gêne fr : deux lectures de R38. « code » (LePorteurDecide.cs : tous les adversaires de champ comptent) et
  « texte » (les adversaires projetés entre le porteur et D ne comptent pas, comme defense.py). Le choix est fait avec
  la lecture « code ».

Limites, dites telles quelles : aucune passe n'est jouée ; on s'arrête à la décision du porteur ; la zone de danger n'est
pas rejouée (toutes les scènes sont à plus de 25 m du but, c'est contrôlé) ; le gardien A1 ne bouge pas.
"""

import json
import math
import os
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, ICI)
import course  # noqa: E402
import passeur_ligne as pl  # noqa: E402

RACINE = os.path.normpath(os.path.join(ICI, "..", "..", ".."))
DT = course.DT
fr = course.fr
borner = course.borner
controle = course.controle
controle_vrai = course.controle_vrai

LONGUEUR, LARGEUR = 105.0, 68.0
TOL = 0.006              # les positions de la spécification sont écrites au centimètre
CENTRE_A = (0.0, 0.0)    # centre du but que A défend (repère de A)

# Valeurs de départ du tableau de la section 4 (elles entreront dans agents.json avec le code).
DEPART = {"ombre.rayon": 8.0, "ombre.distance_receveur": 2.0}


def lire_reglages():
    with open(os.path.join(RACINE, "jeu", "donnees", "reglages", "agents.json"), encoding="utf-8") as fichier:
        lus = {nom: fiche["valeur"] for nom, fiche in json.load(fichier)["valeurs"].items()}
    r = dict(DEPART)
    r.update(lus)
    return r, [nom for nom in DEPART if nom not in lus]


R, ABSENTS = lire_reglages()
A_REPORTER = []

TOUT = {"r116": True, "r117": True, "r118": True}
ETEINT = {"r116": False, "r117": False, "r118": False}
SANS_117 = {"r116": True, "r117": False, "r118": True}
SANS_118 = {"r116": True, "r117": True, "r118": False}


def reporter(texte):
    A_REPORTER.append(texte)
    print("  À REPORTER  " + texte)


def titre(texte):
    print()
    print(texte)


# ---------------------------------------------------------------------------------------- outils

def dist(a, b):
    return math.hypot(a[0] - b[0], a[1] - b[1])


def dseg(p, a, b):
    return pl.dseg(p, a, b)


def ecrire(p, decimales=2):
    return "(%s ; %s)" % (fr(p[0], decimales), fr(p[1], decimales))


def jr(p):
    """Repère de A (u ; v) vers le repère de course.py (x ; y)."""
    return (p[0] - LONGUEUR / 2.0, 0.0 - p[1])


def uv(x, y):
    return (x + LONGUEUR / 2.0, 0.0 - y)


def s(cran):
    return (cran - 3) / 2.0


def vers(a, b, longueur):
    d = dist(a, b)
    if d <= longueur:
        return b
    return (a[0] + (b[0] - a[0]) * longueur / d, a[1] + (b[1] - a[1]) * longueur / d)


def proche_sur_segment(p, a, b, mini=0.0):
    longueur = dist(a, b)
    if longueur == 0.0:
        return a
    t = ((p[0] - a[0]) * (b[0] - a[0]) + (p[1] - a[1]) * (b[1] - a[1])) / longueur
    t = borner(t, min(mini, longueur), longueur)
    return (a[0] + (b[0] - a[0]) * t / longueur, a[1] + (b[1] - a[1]) * t / longueur)


def meme(a, b, tolerance=TOL):
    return abs(a[0] - b[0]) <= tolerance and abs(a[1] - b[1]) <= tolerance


def controle_point(nom, obtenu, attendu, tolerance=TOL):
    controle(nom + ", u", obtenu[0], attendu[0], tolerance, 2)
    controle(nom + ", v", obtenu[1], attendu[1], tolerance, 2)


def valeur(d):
    """R34 : valeur.max × (1 − d / valeur.portee)², plancher valeur.plancher."""
    part = max(0.0, 1.0 - d / R["valeur.portee"])
    return max(R["valeur.plancher"], R["valeur.max"] * part * part)


def v_b(p):
    """V de l'équipe B (en possession), repère de A : B attaque le but en (0 ; 0)."""
    return valeur(dist(p, CENTRE_A))


def borner_p(p):
    return borner(p, R["bornes.probabilite_min"], R["bornes.probabilite_max"])


def rayon_de_sortie(cran=3):
    return R["defense.rayon_sortie"] * (1.0 + s(cran) * R["defense.part_sortie"])


def allure_r28(cran_rigueur=3):
    return borner(R["placement.allure_base"] + s(cran_rigueur) * R["placement.part_replacement"], R["placement.allure_min"], 1.0)


# ---------------------------------------------------------------------------------------- R116 à R118

def les_menaces(ballon, porteur, bpos, bvit, gardiens_b, u_avant_dernier):
    """Les menaces (section 3) : rend la liste rangée par g décroissant, puis numéro (R117, point 1)."""
    v_ballon = v_b(ballon)
    menaces = []
    for n in sorted(bpos):
        if n == porteur or n in gardiens_b:
            continue
        x = bpos[n]
        if x[0] < min(ballon[0], u_avant_dernier, LONGUEUR / 2.0):
            continue                                   # hors-jeu (R62) : jamais une menace
        d = dist(x, ballon)
        vx, vy = bvit[n]
        dx = (x[0] + vx * d / R["passe.vitesse_estimee"], x[1] + vy * d / R["passe.vitesse_estimee"])
        g = v_b(dx) - v_ballon
        if g > 0.0:
            menaces.append({"num": n, "X": x, "D": dx, "g": g})
    menaces.sort(key=lambda m: (-m["g"], m["num"]))
    return menaces


def ombre(t_place, ballon, d_point, cran=3):
    """R116 : rend None (ligne trop courte ou hors de la zone) ou {S0, S1, S, ecart, L}."""
    dc, dr = R["defense.distance_cadrage"], R["ombre.distance_receveur"]
    longueur = dist(ballon, d_point)
    if longueur < dc + dr:
        return None
    e = ((d_point[0] - ballon[0]) / longueur, (d_point[1] - ballon[1]) / longueur)
    t = (t_place[0] - ballon[0]) * e[0] + (t_place[1] - ballon[1]) * e[1]
    t0 = borner(t, dc, longueur - dr)
    s0 = (ballon[0] + e[0] * t0, ballon[1] + e[1] * t0)
    if dist(t_place, s0) > R["ombre.rayon"]:
        return None
    s1 = (ballon[0] + e[0] * (longueur - dr), ballon[1] + e[1] * (longueur - dr))
    sigma = (1.0 + s(cran)) / 2.0
    point = (s0[0] + sigma * (s1[0] - s0[0]), s0[1] + sigma * (s1[1] - s0[1]))
    return {"S0": s0, "S1": s1, "S": point, "ecart": dist(t_place, s0), "L": longueur}


def fermeture_passeur(ballon, menace, corps):
    """La fermeture f que lirait le passeur (R37, 2.2f corrigée le 15) avec un adversaire immobile en « corps »."""
    if dist(ballon, menace["D"]) <= 0.0:
        return 0.0
    return pl.fermeture_nouvelle(ballon, menace["D"], menace["X"], corps)[0]


def ferme_par(corps, ballon, menace, lecture):
    """R118 : le corps ferme-t-il déjà la ligne vers la menace ? « largeur » : règle écrite ; « passeur » : proposition."""
    d_point = menace["D"]
    longueur = dist(ballon, d_point)
    if longueur <= 0.0:
        return False
    if lecture == "largeur":
        e = ((d_point[0] - ballon[0]) / longueur, (d_point[1] - ballon[1]) / longueur)
        t = (corps[0] - ballon[0]) * e[0] + (corps[1] - ballon[1]) * e[1]
        if not (0.0 < t <= longueur - R["ombre.distance_receveur"]):
            return False
        return abs((corps[0] - ballon[0]) * e[1] - (corps[1] - ballon[1]) * e[0]) <= R["passe.couloir_ouvert"]
    return fermeture_passeur(ballon, menace, corps) >= 1.0


# ---------------------------------------------------------------------------------------- R75, R76, R115 (tour 1)

def mesurer(reel, porteur_pos, decideurs):
    point_k = vers(porteur_pos, CENTRE_A, R["defense.distance_cadrage"])
    rayon = rayon_de_sortie()
    mesures = {}
    for n in decideurs:
        d_j = dist(reel[n], point_k)
        duree = pl.duree_de_course(d_j)
        k = 0
        while duree > k * DT:
            k += 1
        rang = 1 if d_j <= rayon else (2 if dist(reel[n], porteur_pos) <= rayon else None)
        mesures[n] = (rang, k, d_j)
    return mesures


def choisir(mesures, en_place):
    for rang in (1, 2):
        candidats = [n for n in mesures if mesures[n][0] == rang]
        if candidats:
            return min(candidats, key=lambda n: (mesures[n][1], 0 if n == en_place else 1, mesures[n][2], n))
    return None


def option_r76(d_pos, porteur_pos, partenaires):
    notes = {"cadrage": R["defense.cadrer_base"] + R["defense.cadrer_danger"] * v_b(porteur_pos)}
    x_retenu = None
    for n in sorted(partenaires):
        if dseg(d_pos, porteur_pos, partenaires[n]) <= R["defense.portee_coupe"]:
            if x_retenu is None or v_b(partenaires[n]) > v_b(partenaires[x_retenu]):
                x_retenu = n
    if x_retenu is not None:
        notes["coupe_ligne"] = R["defense.couper_base"] + R["defense.couper_valeur"] * max(0.0, v_b(partenaires[x_retenu]) - v_b(porteur_pos))
    notes["pressing"] = (R["defense.presser_base"] + R["defense.presser_curseur"] * s(3)
                         - R["defense.presser_par_metre"] * dist(d_pos, porteur_pos))
    option = None
    for nom in ("cadrage", "coupe_ligne", "pressing"):
        if nom in notes and (option is None or notes[nom] > notes[option]):
            option = nom
    return option, notes, x_retenu


# ---------------------------------------------------------------------------------------- les cibles d'un pas

def cibles_du_pas(sc, reel, bpos, bvit, designe, option, x_coupe, regles, lecture, cran):
    """
    Ordre de la section 2 : R77, R78 pour tous, R79, cible du désigné (R76), puis R116 à R118 pour les joueurs du lot.
    Rend {cibles, motifs, T, info}.
    """
    porteur_pos = bpos[sc["porteur"]]
    decideurs = sorted(sc["A"])
    ligne, meneur = set(sc["ligne"]), sc["meneur"]
    t = {n: sc["A"][n] for n in decideurs}
    motif = {n: "placement" for n in decideurs}
    if meneur is not None:
        u_m = t[meneur][0]
        for n in ligne:
            if t[n][0] != u_m:
                t[n], motif[n] = (u_m, t[n][1]), "alignement"
    t0 = dict(t)
    motif_t = dict(motif)
    c = dict(t)
    adversaires = {n: bpos[n] for n in bpos if n != sc["porteur"] and n not in sc["gardiens_B"]}
    k78 = R["marquage.part_base"] * (1.0 + s(cran))
    for n in decideurs:                                              # R78, pour tous (comme aujourd'hui)
        if n == designe or not adversaires:
            continue
        ici = t[n]
        x = adversaires[min(sorted(adversaires), key=lambda a: dist(ici, adversaires[a]))]
        if dist(ici, x) > R["marquage.rayon"]:
            continue
        m = vers(x, CENTRE_A, R["marquage.distance"])
        nouveau = (ici[0] if n in ligne else ici[0] + k78 * (m[0] - ici[0]), ici[1] + k78 * (m[1] - ici[1]))
        if nouveau != ici:
            c[n], motif[n] = nouveau, "marquage"
    couvreur = None
    if designe is not None:
        autres = [n for n in decideurs if n != designe]
        if autres:                                                   # R79, inchangée
            t_d = t0[designe]
            couvreur = min(autres, key=lambda n: (dist(c[n], t_d), n))
            ici, part = c[couvreur], R["defense.part_couverture"]
            nouveau = (ici[0] if couvreur in ligne else ici[0] + part * (t_d[0] - ici[0]), ici[1] + part * (t_d[1] - ici[1]))
            if nouveau != ici:
                c[couvreur], motif[couvreur] = nouveau, "couverture"
        if option == "cadrage":
            c[designe] = vers(porteur_pos, CENTRE_A, R["defense.distance_cadrage"])
        elif option == "coupe_ligne":
            c[designe] = proche_sur_segment(reel[designe], porteur_pos, bpos[x_coupe], R["defense.distance_cadrage"])
        else:
            c[designe] = porteur_pos
        motif[designe] = option

    lot = [n for n in decideurs if n not in ligne and n != designe and n != couvreur]
    info = {"lot": lot, "couvreur": couvreur, "designe": designe, "menaces": [], "prises": {}, "ombres": {},
            "fermees_118": [], "ouvertes": []}
    if regles["r116"]:
        tous_a = dict(reel)
        tous_a.update(sc["figes"])
        us = sorted(p[0] for p in tous_a.values())
        u_avant_dernier = us[1] if len(us) >= 2 else 0.0
        menaces = les_menaces(porteur_pos, sc["porteur"], bpos, bvit, sc["gardiens_B"], u_avant_dernier)
        info["menaces"] = menaces
        prises = {}
        if regles["r117"]:
            corps = []
            if designe is not None:
                corps.append(c[designe])
            if couvreur is not None:
                corps.append(c[couvreur])
            for n in sorted(ligne):
                corps.append(c[n])
            libres = list(lot)
            for m in menaces:
                if regles["r118"] and any(ferme_par(p, porteur_pos, m, lecture) for p in corps):
                    info["fermees_118"].append(m["num"])
                    continue
                candidats = []
                for n in libres:
                    o = ombre(t[n], porteur_pos, m["D"], cran)
                    if o is not None:
                        candidats.append((pl.duree_de_course(dist(reel[n], o["S"])), n, o))
                if not candidats:
                    info["ouvertes"].append(m["num"])
                    continue
                candidats.sort(key=lambda q: (q[0], q[1]))
                _duree, n, o = candidats[0]
                prises[n] = (m["num"], o)
                libres.remove(n)
                corps.append(o["S"])
        else:                                                        # chacun pour soi (R117 éteinte)
            for n in lot:
                for m in menaces:
                    o = ombre(t[n], porteur_pos, m["D"], cran)
                    if o is not None:
                        prises[n] = (m["num"], o)
                        break
        for n in lot:
            if n in prises:
                c[n], motif[n] = prises[n][1]["S"], "ombre"
            else:
                c[n], motif[n] = t[n], motif_t[n]
        info["prises"] = {n: prises[n][0] for n in prises}
        info["ombres"] = {n: prises[n][1] for n in prises}
    return {"cibles": c, "motifs": motif, "T": t, "info": info}


# ---------------------------------------------------------------------------------------- la scène, pas par pas

def b_au_pas(sc, k):
    pos, vit = {}, {}
    for n, d in sc["B"].items():
        if "fixe" in d:
            pos[n], vit[n] = d["fixe"], (0.0, 0.0)
            continue

        def ou(pas):
            if pas <= d["du"]:
                return d["depart"]
            if pas >= d["au"]:
                return d["arrivee"]
            f = (pas - d["du"]) / float(d["au"] - d["du"])
            return (d["depart"][0] + f * (d["arrivee"][0] - d["depart"][0]), d["depart"][1] + f * (d["arrivee"][1] - d["depart"][1]))
        pos[n] = ou(k)
        if d["du"] < k <= d["au"]:
            avant = ou(k - 1)
            vit[n] = ((pos[n][0] - avant[0]) / DT, (pos[n][1] - avant[1]) / DT)
        else:
            vit[n] = (0.0, 0.0)
    return pos, vit


def jouer(sc, regles, lecture="passeur", cran=3, duree=None):
    """
    Rend {etats: {k: (A réel au début du pas k, B, vitesses de B)}, pas: [cibles_du_pas du pas 1, 2, ...],
    trames: [A après le pas 1, 2, ...], designations, options}.
    """
    duree = duree or sc["duree"]
    joueurs = {n: course.Joueur(*jr(p)) for n, p in sc["A"].items()}
    decideurs = sorted(sc["A"])
    periode = int(R["defense.periode"])
    designe = option = x_coupe = derniere = None
    res = {"etats": {}, "pas": [], "trames": [], "designations": [], "options": []}
    for k in range(1, duree + 1):
        bpos, bvit = b_au_pas(sc, k)
        reel = {n: uv(j.x, j.y) for n, j in joueurs.items()}
        res["etats"][k] = (reel, bpos, bvit)
        porteur_pos = bpos[sc["porteur"]]
        mesures = mesurer(reel, porteur_pos, decideurs)
        refaite = False
        if derniere is None or k - derniere >= periode:
            refaite = True
        elif designe is not None and mesures[designe][0] != 1 and any(m[0] == 1 for n, m in mesures.items() if n != designe):
            refaite = True
        if refaite:
            derniere = k
            nouveau = choisir(mesures, designe)
            if nouveau != designe or not res["designations"]:
                res["designations"].append((k, nouveau))
            designe = nouveau
            if designe is not None:
                partenaires = {n: bpos[n] for n in bpos if n != sc["porteur"] and n not in sc["gardiens_B"]}
                option, notes, x_coupe = option_r76(reel[designe], porteur_pos, partenaires)
                res["options"].append((k, designe, option, notes))
            else:
                option = x_coupe = None
        pas = cibles_du_pas(sc, reel, bpos, bvit, designe, option, x_coupe, regles, lecture, cran)
        for n, j in joueurs.items():
            cible = pas["cibles"][n]
            allure = 1.0 if (n == designe or dist(reel[n], cible) > R["placement.distance_sprint"]) else allure_r28()
            course.pas_nouveau(j, jr(cible), allure, LONGUEUR, LARGEUR)
        res["pas"].append(pas)
        res["trames"].append({n: uv(j.x, j.y) for n, j in joueurs.items()})
    bpos, bvit = b_au_pas(sc, duree + 1)
    res["etats"][duree + 1] = ({n: uv(j.x, j.y) for n, j in joueurs.items()}, bpos, bvit)
    return res


def pose_depuis(res, n):
    """Premier pas depuis lequel le joueur est sur sa cible (au millimètre) jusqu'à la fin, ou None."""
    pose = None
    for k, (trame, pas) in enumerate(zip(res["trames"], res["pas"]), start=1):
        if dist(trame[n], pas["cibles"][n]) <= 1e-3:
            if pose is None:
                pose = k
        else:
            pose = None
    return pose


def dire_le_pas(res, k, sc):
    pas = res["pas"][k - 1]
    info = pas["info"]
    print("    pas %d : désigné %s, couvreur %s, lot %s" % (
        k, "personne" if info["designe"] is None else "A%d" % info["designe"],
        "personne" if info["couvreur"] is None else "A%d" % info["couvreur"],
        ", ".join("A%d" % n for n in info["lot"]) or "vide"))
    if info["menaces"]:
        print("      menaces (g décroissant) : " + " ; ".join("B%d g = %s, D = %s" % (m["num"], fr(m["g"], 4), ecrire(m["D"])) for m in info["menaces"]))
        print("      déjà fermées (R118) : %s ; restées ouvertes : %s ; prises : %s" % (
            ", ".join("B%d" % n for n in info["fermees_118"]) or "aucune",
            ", ".join("B%d" % n for n in info["ouvertes"]) or "aucune",
            ", ".join("A%d → B%d" % (n, info["prises"][n]) for n in sorted(info["prises"])) or "aucune"))
    for n in sorted(pas["cibles"]):
        print("      A%d vise %s, motif %s" % (n, ecrire(pas["cibles"][n]), pas["motifs"][n]))


def dire_la_fin(res, sc):
    duree = len(res["trames"])
    fin, dernier = res["trames"][-1], res["pas"][-1]
    for n in sorted(fin):
        pose = pose_depuis(res, n)
        print("    A%d au pas %d : %s, motif %s, %s" % (
            n, duree, ecrire(fin[n]), dernier["motifs"][n],
            "posé sur sa cible depuis le pas %d" % pose if pose else "PAS POSÉ sur sa cible %s" % ecrire(dernier["cibles"][n])))


# ---------------------------------------------------------------------------------------- le porteur (R31 à R49)

def p_b(p):
    """Repère de A vers le repère de B (B attaque le but en (105 ; 0))."""
    return (LONGUEUR - p[0], 0.0 - p[1])


def options_du_porteur(sc, etat, lobe="code"):
    """Les options du porteur de B et leurs notes sans bruit, comme defense.py (options_du_porteur), repère de B."""
    reel, bpos, bvit = etat
    tous_a = dict(reel)
    tous_a.update(sc["figes"])
    por = p_b(bpos[sc["porteur"]])
    adv_tous = [p_b(tous_a[n]) for n in sorted(tous_a)]
    adv_champ = [p_b(tous_a[n]) for n in sorted(tous_a) if n not in sc["gardiens_A"]]
    but, notre_but = (LONGUEUR, 0.0), (0.0, 0.0)

    def vb(p):
        return valeur(dist(p, but))

    def vadv(p):
        return valeur(dist(p, notre_but))

    pi = min(1.0, sum(max(0.0, 1.0 - dist(por, a) / R["pression.rayon"]) for a in adv_champ))
    portee = R["vision.portee_plancher"] + 0.5 * R["vision.portee_etendue"]
    nombre = int(R["vision.options_plancher"] + int(0.5 * R["vision.options_etendue"]))
    partenaires = [(n, p_b(bpos[n]), (0.0 - bvit[n][0], 0.0 - bvit[n][1])) for n in sorted(bpos) if n != sc["porteur"]]
    proches = sorted([q for q in partenaires if dist(por, q[1]) < portee], key=lambda q: (dist(por, q[1]), q[0]))[:nombre]
    vus = sorted(proches, key=lambda q: q[0])
    us = sorted((a[0] for a in adv_tous), reverse=True)
    limite = max(por[0], us[1] if len(us) >= 2 else 0.0, LONGUEUR / 2.0)
    options, non_calculees, lues = [], [], {}
    cibles = []
    for n, x, v in vus:
        if x[0] > limite:
            continue
        d = dist(por, x)
        d_point = (x[0] + v[0] * d / R["passe.vitesse_estimee"], x[1] + v[1] * d / R["passe.vitesse_estimee"])
        if dist(por, d_point) > 0.0:
            cibles.append((n, x, d_point))
    for n, x, d_point in cibles:                                        # R37
        dd = dist(por, d_point)
        f = max([pl.fermeture_nouvelle(por, d_point, x, a)[0] for a in adv_tous] + [0.0])
        pr = pl.pression_reception(por, d_point, x, adv_champ)
        p = borner_p(R["passe.reussite_base"] - R["passe.perte_par_metre"] * dd - R["passe.perte_ligne"] * f
                     - R["passe.perte_pression"] * (pi + pr))
        lues[n] = (f, pr)
        options.append(("passe au sol vers B%d" % n, vb(d_point) * p - (1.0 - p) * vadv(d_point)))
    for n, x, d_point in cibles:                                        # R38
        dd = dist(por, d_point)
        if dd < R["passe.lobee_distance_min"]:
            continue
        restants = adv_champ
        if lobe == "texte":
            restants = [a for a in adv_champ
                        if not 0.0 <= ((a[0] - por[0]) * (d_point[0] - por[0]) + (a[1] - por[1]) * (d_point[1] - por[1])) / dd <= dd]
        gene = borner(1.0 - min(dist(d_point, a) for a in restants) / R["passe.rayon_reception"], 0.0, 1.0) if restants else 0.0
        p = borner_p(R["passe.lobee_reussite_base"] - R["passe.lobee_perte_par_metre"] * dd
                     - R["passe.lobee_perte_reception"] * gene - R["passe.perte_pression"] * pi)
        options.append(("passe lobée vers B%d" % n, vb(d_point) * p - (1.0 - p) * vadv(d_point)))
    if dist(por, but) <= R["tir.distance_max"]:
        non_calculees.append("tir")
    if abs(por[1]) >= R.get("centre.largeur_min", 1e9) and por[0] >= R.get("centre.hauteur_min", 1e9):
        non_calculees.append("centre")
    axe = math.atan2(but[1] - por[1], but[0] - por[0])
    ecart = math.radians(R["conduite.angle_lateral"])
    for nom, angle in (("conduite vers le but", axe), ("conduite de côté (1)", axe - ecart), ("conduite de côté (2)", axe + ecart)):
        d_point = (por[0] + R["conduite.distance"] * math.cos(angle), por[1] + R["conduite.distance"] * math.sin(angle))
        if not (0.0 <= d_point[0] <= LONGUEUR and abs(d_point[1]) <= LARGEUR / 2.0):
            continue
        plus_proche = min(dseg(a, por, d_point) for a in adv_champ)
        f_d = borner(1.0 - plus_proche / R["conduite.espace_libre"], 0.0, 1.0)
        p = borner_p(1.0 - R["conduite.perte_fermeture"] * f_d - R["conduite.perte_pression"] * pi)
        options.append((nom, vb(d_point) * p - (1.0 - p) * vadv(por) + s(3) * R["conduite.bonus_role"]))
    if any(dist(por, a) < R["dribble.distance"] + 1e-6 for a in adv_champ):
        non_calculees.append("dribble (un défenseur à 2 m ou moins : à lire dans le jeu)")
    p = borner_p(1.0 - R["temporisation.perte_pression"] * pi)
    options.append(("temporisation", vb(por) * p - (1.0 - p) * vadv(por)))
    return options, non_calculees, pi, lues


def decider(titre_decision, sc, etat, lobe="code"):
    options, non_calculees, pi, lues = options_du_porteur(sc, etat, lobe)
    retenue = options[0]
    for o in options[1:]:
        if o[1] > retenue[1]:
            retenue = o
    seconde = max((o for o in options if o is not retenue), key=lambda o: o[1])
    bruit = R["decision.bruit"] * 0.5 + R["decision.bruit_pression"] * pi * 0.5
    sur = retenue[1] - seconde[1] > 2.0 * bruit
    print("  %s (pression du porteur %s) :" % (titre_decision, fr(pi, 3)))
    for nom, note in options:
        print("      %-28s note %s" % (nom, fr(note, 4)))
    for n in sorted(lues):
        print("      ligne vers B%d : f = %s, pr = %s" % (n, fr(lues[n][0], 3), fr(lues[n][1], 3)))
    if non_calculees:
        print("      non calculées : " + ", ".join(non_calculees))
    print("      RETENUE : %s ; écart avec la seconde (%s) : %s ; bruit maximal %s : choix %s"
          % (retenue[0], seconde[0], fr(retenue[1] - seconde[1], 4), fr(bruit, 4),
             "SÛR sur toute graine" if sur else "qui DÉPEND DE LA GRAINE"))
    return retenue[0], sur, lues


def passe_vers(choix, numeros):
    return any(choix.startswith("passe") and choix.endswith("B%d" % n) for n in numeros)


# ---------------------------------------------------------------------------------------- les scènes

FIGES = {1: (1.0, 0.0), 4: (30.0, 0.0)}


def fixe(p):
    return {"fixe": p}


def deplace(a, b, du, au):
    return {"depart": a, "arrivee": b, "du": du, "au": au}


def scene(porteur, b, a, duree, figes=None, ligne=(), meneur=None, gardiens_b=()):
    return {"porteur": porteur, "B": b, "A": a, "duree": duree, "figes": dict(FIGES if figes is None else figes),
            "gardiens_A": {1}, "gardiens_B": set(gardiens_b), "ligne": tuple(ligne), "meneur": meneur}


def hors_zone(sc):
    controle_vrai("ballon à plus de axe.distance_danger du but : hors zone de danger (R97 ne joue pas)",
                  dist(b_au_pas(sc, 1)[0][sc["porteur"]], CENTRE_A) > R.get("axe.distance_danger", 25.0))


def s65():
    titre("S65 « ombre » (R116) : B6 figé en (55 ; 0), B10 figé en (38 ; 8), A8 posté en (44 ; 0). Durée 30.")
    sc = scene(6, {6: fixe((55.0, 0.0)), 10: fixe((38.0, 8.0))}, {8: (44.0, 0.0)}, 30)
    hors_zone(sc)
    ballon, x, t = (55.0, 0.0), (38.0, 8.0), (44.0, 0.0)
    controle("longueur du segment ballon – B10", dist(ballon, x), 18.79, TOL, 2)
    o = ombre(t, ballon, x, 3)
    controle_point("S0", o["S0"], (45.99, 4.24))
    controle("distance de T à S0 (≤ ombre.rayon : la ligne passe dans la zone de A8)", o["ecart"], 4.68, TOL, 2)
    controle_point("point d'ombre S au cran 3", o["S"], (42.90, 5.69))
    m = les_menaces(ballon, 6, {6: ballon, 10: x}, {6: (0.0, 0.0), 10: (0.0, 0.0)}, set(), 30.0)
    reporter("S65 : g de B10 = %s" % fr(m[0]["g"], 4))
    res = jouer(sc, TOUT)
    dire_le_pas(res, 1, sc)
    controle_point("pas 1 : cible de A8", res["pas"][0]["cibles"][8], (42.90, 5.69))
    controle_vrai("pas 1 : motif « ombre », personne n'est désigné", res["pas"][0]["motifs"][8] == "ombre" and res["designations"] == [(1, None)])
    dire_la_fin(res, sc)
    fin = res["trames"][-1][8]
    controle_vrai("au pas 30, A8 est sur le trait ballon – B10 (à moins de 1 cm)", dseg(fin, ballon, x) <= 0.01)
    reporter("S65 : A8 posé sur (42,90 ; 5,69) depuis le pas %s" % pose_depuis(res, 8))

    print("  Ce que lit le passeur (2.2f corrigée le 15) avec A8 posé sur son point d'ombre, aux crans 1, 3 et 5 :")
    for cran in (1, 3, 5):
        o = ombre(t, ballon, x, cran)
        f = fermeture_passeur(ballon, m[0], o["S"])
        print("    cran %d : S = %s, à %s m de B10 : f = %s" % (cran, ecrire(o["S"]), fr(dist(o["S"], x), 2), fr(f, 3)))
        controle_vrai("cran %d : « la passe au sol est fermée » (f = 1 pour le passeur)" % cran, f >= 1.0)

    sans = jouer(sc, ETEINT)
    controle_vrai("variante « sans-regle » : A8 reste en (44 ; 0), motif « placement »",
                  meme(sans["trames"][-1][8], t, 1e-9) and sans["pas"][-1]["motifs"][8] == "placement")
    controle("variante « sans-regle » : B10 est à 10 m de A8 (hors de marquage.rayon)", dist(t, x), 10.0, 1e-9, 2)
    for cran, attendu in ((1, (45.99, 4.24)), (5, (39.81, 7.15))):
        var = jouer(sc, TOUT, cran=cran)
        controle_point("variante « serrage-%d » : cible de A8" % cran, var["pas"][0]["cibles"][8], attendu)
        controle_vrai("variante « serrage-%d » : au pas 30, A8 sur le trait" % cran, dseg(var["trames"][-1][8], ballon, x) <= 0.01)
    controle("variante « serrage-5 » : A8 à 2 m de B10", dist(ombre(t, ballon, x, 5)["S"], x), 2.0, 1e-9, 2)

    print("  Variante « appel » : B10 déplacé de (38 ; 8) au pas 1 à (28 ; 8) au pas 21 (0,5 m par pas, 5 m/s).")
    sc_a = scene(6, {6: fixe((55.0, 0.0)), 10: deplace((38.0, 8.0), (28.0, 8.0), 1, 21)}, {8: (44.0, 0.0)}, 30)
    app = jouer(sc_a, TOUT)
    dire_le_pas(app, 1, sc_a)
    dire_le_pas(app, 2, sc_a)
    controle_point("appel, pas 1 (B10 à l'arrêt, vitesse du pas d'avant nulle) : cible de A8 = celle de S65", app["pas"][0]["cibles"][8], (42.90, 5.69))
    m2 = app["pas"][1]["info"]["menaces"][0]
    controle_point("appel, pas 2 (B10 en (37,5 ; 8) à 5 m/s) : point visé D (relecture)", m2["D"], (30.10, 8.0))
    controle_point("appel, pas 2 : cible de A8 (relecture)", app["pas"][1]["cibles"][8], (38.52, 5.30))
    # Le calcul de la rédaction, B10 supposé en (38 ; 8) déjà lancé à 5 m/s : il n'arrive à aucun pas de la scène.
    hyp = les_menaces(ballon, 6, {6: ballon, 10: x}, {6: (0.0, 0.0), 10: (-5.0, 0.0)}, set(), 30.0)[0]
    controle_point("lecture de la rédaction (B10 en (38 ; 8) lancé à 5 m/s) : D", hyp["D"], (30.77, 8.0))
    controle_point("lecture de la rédaction : cible de A8", ombre(t, ballon, hyp["D"], 3)["S"], (38.88, 5.32))
    dire_la_fin(app, sc_a)


def s66():
    titre("S66 « deux milieux, deux menaces » (R117) : B6 (55 ; 0), B10 (36 ; 4), B11 (40 ; −10) figés ; A8 (44 ; 3), A7 (44 ; −3).")
    sc = scene(6, {6: fixe((55.0, 0.0)), 10: fixe((36.0, 4.0)), 11: fixe((40.0, -10.0))}, {7: (44.0, -3.0), 8: (44.0, 3.0)}, 30)
    hors_zone(sc)
    res = jouer(sc, TOUT)
    dire_le_pas(res, 1, sc)
    pas1 = res["pas"][0]
    g = {m["num"]: m["g"] for m in pas1["info"]["menaces"]}
    controle("g de B10", g[10], 0.061, 0.0005, 3)
    controle("g de B11", g[11], 0.043, 0.0005, 3)
    controle_vrai("A8 prend B10, A7 prend B11", pas1["info"]["prises"] == {8: 10, 7: 11})
    controle_point("A8 ferme la ligne vers B10 en", pas1["cibles"][8], (40.91, 2.97))
    s_a7_b10 = ombre((44.0, -3.0), (55.0, 0.0), (36.0, 4.0))["S"]
    controle("course de A8 jusqu'à son point d'ombre sur B10", dist((44.0, 3.0), pas1["cibles"][8]), 3.09, TOL, 2)
    controle("course de A7 jusqu'à son point d'ombre sur B10 (6,4 écrit : arrondi faux, 6,35)", dist((44.0, -3.0), s_a7_b10), 6.35, TOL, 2)
    controle_point("A7 ferme la ligne vers B11 en (v : −7,44 écrit, −7,45 au centimètre)", pas1["cibles"][7], (43.83, -7.45))
    dire_la_fin(res, sc)
    chacun = jouer(sc, SANS_117)
    c1 = chacun["pas"][0]["cibles"]
    controle_point("variante « chacun-pour-soi » : A7", c1[7], (41.51, 2.84))
    controle_point("variante « chacun-pour-soi » : A8", c1[8], (40.91, 2.97))
    controle("variante « chacun-pour-soi » : écart entre A7 et A8", dist(c1[7], c1[8]), 0.62, TOL, 2)
    controle_vrai("variante « chacun-pour-soi » : personne sur B11", 11 not in chacun["pas"][0]["info"]["prises"].values())
    sans = jouer(sc, ETEINT)
    controle("variante « sans-regle » : A8 – B10", dist((44.0, 3.0), (36.0, 4.0)), 8.06, TOL, 2)
    controle("variante « sans-regle » : A7 – B11", dist((44.0, -3.0), (40.0, -10.0)), 8.06, TOL, 2)
    controle_vrai("variante « sans-regle » : A7 et A8 ne bougent pas", all(meme(sans["trames"][-1][n], sc["A"][n], 1e-9) for n in (7, 8)))
    print("  Relecture : ce que lit le passeur, lot éteint, A8 à sa place (44 ; 3), à %s m de la ligne vers B10 :"
          % fr(dseg((44.0, 3.0), (55.0, 0.0), (36.0, 4.0)), 2))
    f = fermeture_passeur((55.0, 0.0), {"X": (36.0, 4.0), "D": (36.0, 4.0)}, (44.0, 3.0))
    reporter("S66 et S70, lot éteint : f de la ligne vers B10 avec A8 à sa place = %s" % fr(f, 3))


def s67(lecture_retenue="passeur"):
    titre("S67 « le sortant ferme déjà » (R118) : B6 (55 ; 0), B10 (40 ; 0,5), B11 (40 ; −12) figés ; A6 (52 ; 0), A7 (50 ; 5), A8 (44 ; −2).")
    sc = scene(6, {6: fixe((55.0, 0.0)), 10: fixe((40.0, 0.5)), 11: fixe((40.0, -12.0))},
               {6: (52.0, 0.0), 7: (50.0, 5.0), 8: (44.0, -2.0)}, 30)
    hors_zone(sc)
    ballon = (55.0, 0.0)
    ecrite = jouer(sc, TOUT, "largeur")
    retenue = jouer(sc, TOUT, lecture_retenue)
    controle_vrai("A6 désigné au pas 1", retenue["designations"][0] == (1, 6))
    _k, _d, option, notes = retenue["options"][0]
    controle("note « cadrer » de A6", notes["cadrage"], 0.311, 0.0005, 3)
    controle("note « couper » de A6 (0,295 écrit : 0,2945 s'arrondit à 0,294)", notes.get("coupe_ligne", -1.0), 0.294, 0.0005, 3)
    controle("note « presser » de A6", notes["pressing"], 0.24, 0.0005, 3)
    controle_vrai("option de A6 : cadrer", option == "cadrage")
    pas1 = retenue["pas"][0]
    controle_point("cible de A6", pas1["cibles"][6], (53.0, 0.0))
    controle_vrai("A7 couvreur (R79)", pas1["info"]["couvreur"] == 7)
    controle_point("cible de A7 (couverture)", pas1["cibles"][7], (51.0, 2.5))
    controle("la ligne vers B10 passe à ... de la cible de A6", dseg((53.0, 0.0), ballon, (40.0, 0.5)), 0.07, TOL, 2)
    print("  Règle ÉCRITE (largeur 3 m) :")
    dire_le_pas(ecrite, 1, sc)
    controle("relecture : la ligne vers B11 passe à ... de la cible de A6", dseg((53.0, 0.0), ballon, (40.0, -12.0)), 1.25, TOL, 2)
    controle_vrai("relecture : règle écrite, B10 ET B11 sont « déjà fermées » par A6 ; A8 n'a rien et vise sa place (44 ; −2)",
                  sorted(ecrite["pas"][0]["info"]["fermees_118"]) == [10, 11] and meme(ecrite["pas"][0]["cibles"][8], (44.0, -2.0), 1e-9))
    print("  Lecture RETENUE par la relecture (« %s ») :" % lecture_retenue)
    dire_le_pas(retenue, 1, sc)
    controle_vrai("B10 déjà fermée par A6, B11 prise par A8", pas1["info"]["fermees_118"] == [10] and pas1["info"]["prises"] == {8: 11})
    controle_point("A8 ferme la ligne vers B11 en", pas1["cibles"][8], (44.44, -8.45))
    controle_vrai("motif « ombre »", pas1["motifs"][8] == "ombre")
    dire_la_fin(retenue, sc)
    doublon = jouer(sc, SANS_118)
    controle_point("variante « doublon » : A8 derrière A6, sur la ligne vers B10", doublon["pas"][0]["cibles"][8], (43.04, 0.40))
    sans = jouer(sc, ETEINT)
    controle_point("variante « sans-regle » : A8 marque B10", sans["pas"][0]["cibles"][8], (42.20, -1.26))
    controle_vrai("variante « sans-regle » : motif « marquage »", sans["pas"][0]["motifs"][8] == "marquage")


def s68_scene():
    """
    Scène reprise par design-technique le 2026-12-16, après le code (2 ÉCART sur la version du matin, B9 (31 ; −6),
    A7 (43 ; −5), A9 (44 ; −17), A11 (56 ; −8)). Ce qui a changé et pourquoi :
    - B9 (33 ; −20) au lieu de (31 ; −6). En (31 ; −6), V(B9) = 0,140 : la note « couper » du sortant vers B9 vaut
      0,350 > « cadrer » 0,315 dès qu'il est à 5 m de la ligne, et il change d'option à la redésignation du pas 16.
      R76 : couper > cadrer exactement quand V(X) > 0,025 + 1,5 × V(B8) = 0,1229, soit X à moins de 36,0 m du but.
      En (33 ; −20), V(B9) = 0,1131 (couper 0,296) ; B10 donne 0,300 : le sortant cadre à toute redésignation,
      où qu'il soit. B9 reste en pointe, côté gauche, marqué par A5 (et non plus A4) ; il est le 7e partenaire le plus
      proche de B8, hors des 6 options du porteur ;
    - A7 (42 ; −8) : il gagne la ligne vers B9 (course 6,65 m) devant A11 (15,15 m) ;
    - A9 (46 ; −20) : aucune ligne dans sa zone ; sinon il prenait B11 en S1, à 2 m de B11 et APRÈS la rencontre W
      (la passe au sol n'était pas fermée) ;
    - A11 (54 ; 0) : il prend B11 en (44,25 ; −3,51), au milieu de la ligne, avant W : la passe au sol est fermée.
    """
    b = {8: fixe((52.0, 12.0)), 10: fixe((38.0, 2.0)), 11: fixe((40.0, -12.0)), 9: fixe((33.0, -20.0)),
         7: fixe((45.0, 28.0)), 6: fixe((64.0, 0.0)), 2: fixe((85.0, 20.0)), 3: fixe((85.0, 7.0)),
         4: fixe((85.0, -7.0)), 5: fixe((85.0, -20.0)), 1: fixe((102.0, 0.0))}
    a = {2: (30.0, 20.0), 3: (30.0, 7.0), 4: (30.0, -7.0), 5: (30.0, -20.0),
         6: (43.0, 5.0), 7: (42.0, -8.0), 8: (45.0, 17.0), 9: (46.0, -20.0), 10: (56.0, 6.0), 11: (54.0, 0.0)}
    return scene(8, b, a, 20, figes={1: (1.0, 0.0)}, ligne=(2, 3, 4, 5), meneur=3, gardiens_b=(1,))


def s68():
    titre("S68 « les dix autour de l'intervention » : positions REPRISES le 16 après le code (voir s68_scene) ; B8 figé 20 pas (écrit) puis 40 pas (proposé), puis libre.")
    print("  B9 n'est pas en (31 ; −3) : (31 ; −3), (38 ; 2) et le ballon (52 ; 12) sont alignés (B10 cache B9).")
    controle_vrai("relecture : B8 (52 ; 12), B10 (38 ; 2) et B9 (31 ; −3) de la rédaction sont alignés",
                  abs((52.0 - 38.0) * (12.0 + 3.0) - (12.0 - 2.0) * (52.0 - 31.0)) < 1e-9)
    sc = s68_scene()
    hors_zone(sc)
    # Reprise du 16 : le sortant doit cadrer à toute redésignation (la version du matin passait à « couper » au pas 16).
    seuil = 0.025 + 1.5 * v_b((52.0, 12.0))
    reporter("S68 : « couper » bat « cadrer » quand V(X) > %s, X à moins de %s m du but" % (
        fr(seuil, 4), fr(R["valeur.portee"] * (1.0 - math.sqrt(seuil / R["valeur.max"])), 2)))
    controle("S68 : note « cadrer » du sortant (V(B8) = 0,0652)", R["defense.cadrer_base"] + R["defense.cadrer_danger"] * v_b((52.0, 12.0)), 0.315, 0.0005, 3)
    for n, attendu in ((9, 0.296), (10, 0.300), (11, 0.273)):
        note = R["defense.couper_base"] + R["defense.couper_valeur"] * (v_b(sc["B"][n]["fixe"]) - v_b((52.0, 12.0)))
        controle("S68 : note « couper » vers B%d (si le sortant est à 5 m de la ligne)" % n, note, attendu, 0.0005, 3)
    vision = sorted((dist((52.0, 12.0), d["fixe"]), n) for n, d in sc["B"].items() if n != 8)
    controle_vrai("S68 : B9 n'est pas parmi les 6 partenaires les plus proches de B8 (options du porteur)",
                  9 not in [n for _d, n in vision[:6]])
    ecrite = jouer(sc, TOUT, "largeur")
    print("  Règle ÉCRITE (largeur 3 m), pas 1 :")
    dire_le_pas(ecrite, 1, sc)
    menaces1 = sorted(m["num"] for m in ecrite["pas"][0]["info"]["menaces"])
    controle_vrai("relecture : règle écrite, toutes les menaces sont « déjà fermées » par le défenseur qui cadre ; le lot ne ferme rien",
                  sorted(ecrite["pas"][0]["info"]["fermees_118"]) == menaces1 and not ecrite["pas"][0]["info"]["prises"])
    for duree in (20, 40):
        retenue = jouer(sc, TOUT, "passeur", duree=duree)
        sans = jouer(sc, ETEINT, duree=duree)
        print("  Lecture retenue (« passeur »), B8 figé %d pas :" % duree)
        dire_le_pas(retenue, 1, sc)
        dire_le_pas(retenue, duree, sc)
        dire_la_fin(retenue, sc)
        info = retenue["pas"][-1]["info"]
        controle_vrai("figé %d : A8 désigné à toutes les redésignations, et son option est « cadrer » à chacune" % duree,
                      all(d == 8 for _k, d in retenue["designations"])
                      and all(o[1] == 8 and o[2] == "cadrage" for o in retenue["options"]))
        if duree == 40:
            pas1 = retenue["pas"][0]
            controle_vrai("pas 1 : A7 ferme B9, A10 B10, A11 B11 ; A9 sans ligne (motif « placement »)",
                          pas1["info"]["prises"] == {7: 9, 10: 10, 11: 11} and pas1["motifs"][9] == "placement")
            controle_point("pas 1 : point d'ombre de A10 (milieu du trait ballon – B10)", pas1["cibles"][10], (45.0, 7.0))
            controle_point("pas 1 : point d'ombre de A11 (ligne vers B11)", pas1["cibles"][11], (44.25, -3.51))
            controle_point("pas 1 : point d'ombre de A7 (ligne vers B9)", pas1["cibles"][7], (37.32, -12.73))
        preneurs = {}
        for n, menace in info["prises"].items():
            preneurs.setdefault(menace, []).append(n)
        controle_vrai("figé %d : jamais deux joueurs du lot sur la même ligne (tous les pas)" % duree,
                      all(len(set(p["info"]["prises"].values())) == len(p["info"]["prises"]) for p in retenue["pas"]))
        choix, sur, _l = decider("figé %d, lot allumé : décision de B8 au pas %d" % (duree, duree + 1), sc, retenue["etats"][duree + 1])
        choix0, sur0, _l = decider("figé %d, lot éteint : décision de B8 au pas %d" % (duree, duree + 1), sc, sans["etats"][duree + 1])
        reporter("S68, figé %d : lot allumé, B8 choisit « %s » (%s) ; lot éteint, « %s » (%s) ; preneurs : %s"
                 % (duree, choix, "sûr" if sur else "selon la graine", choix0, "sûr" if sur0 else "selon la graine",
                    ", ".join("B%d ← A%d" % (m, preneurs[m][0]) for m in sorted(preneurs)) or "aucun"))
        if duree == 20:
            # Le plus long trajet d'un preneur (A10, environ 11 m) demande plus de 2 s même à l'allure 1 : à 20 pas, au
            # moins un preneur n'est pas posé. Les constats de la spécification sont donc contrôlés à 40 pas.
            controle_vrai("relecture : à 20 pas, au moins un joueur en motif « ombre » n'est pas encore posé",
                          any(pose_depuis(retenue, n) is None for n in info["prises"]))
            continue
        controle_vrai("figé %d : les joueurs en motif « ombre » sont posés" % duree, all(pose_depuis(retenue, n) is not None for n in info["prises"]))
        controle_vrai("figé %d, pas %d : B10 et B11 prises par deux joueurs du lot différents, motif « ombre »" % (duree, duree),
                      10 in preneurs and 11 in preneurs and preneurs[10] != preneurs[11])
        controle_vrai("figé %d, pas %d : B9 marqué côté but par la ligne (A5, motif « marquage »)" % (duree, duree),
                      retenue["pas"][-1]["motifs"][5] == "marquage")
        controle_vrai("B6 (en retrait) n'est pas une menace", all(m["num"] != 6 for m in info["menaces"]))
        controle_vrai("figé %d, lot allumé : B8 ne joue ni vers B10 ni vers B11" % duree, not passe_vers(choix, (10, 11)))
        controle_vrai("figé %d, lot éteint : B8 joue vers B10 ou B11" % duree, passe_vers(choix0, (10, 11)))


def compter(res, menace):
    suite = []
    for pas in res["pas"]:
        qui = [n for n, m in pas["info"]["prises"].items() if m == menace]
        suite.append(qui[0] if qui else None)
    relais = [(k + 1, suite[k - 1], suite[k]) for k in range(1, len(suite))
              if suite[k - 1] is not None and suite[k] is not None and suite[k] != suite[k - 1]]
    changements = sum(1 for pas_a, pas_b in zip(res["pas"], res["pas"][1:]) for n in pas_a["info"]["lot"]
                      if pas_a["info"]["prises"].get(n) != pas_b["info"]["prises"].get(n))
    return suite, relais, changements


def s69():
    titre("S69 « l'attaquant bouge, la défense suit » : B6 figé (55 ; 0) ; B10 déplacé de (38 ; 4) au pas 1 à (38 ; 20) au pas 41 (4 m/s) ; A8 (44 ; 0), A7 (44 ; 14). Durée 60.")
    b = {6: fixe((55.0, 0.0)), 10: deplace((38.0, 4.0), (38.0, 20.0), 1, 41)}
    sc = scene(6, b, {7: (44.0, 14.0), 8: (44.0, 0.0)}, 60)
    hors_zone(sc)
    res = jouer(sc, TOUT)
    suite, relais, changements = compter(res, 10)
    print("    qui ferme la ligne vers B10, pas 1 à 60 : " + " ".join("-" if q is None else str(q) for q in suite))
    for k in (1, 2, 3):
        dire_le_pas(res, k, sc)
    controle_vrai("A8 ferme la ligne vers B10 au pas 1", suite[0] == 8)
    controle_vrai("jamais deux joueurs sur la ligne", all(len(p["info"]["prises"]) == len(set(p["info"]["prises"].values())) for p in res["pas"]))
    controle_vrai("un seul relais A8 → A7 (compteur (d) lu « par menace »)", len(relais) == 1 and relais[0][1:] == (8, 7))
    reporter("S69 : relais au pas %s ; B10 alors en %s ; changements de menace comptés « par joueur » : %d"
             % (relais[0][0] if relais else "aucun", ecrire(res["etats"][relais[0][0]][1][10]) if relais else "—", changements))
    trous = [k for k, q in enumerate(suite, start=1) if q is None]
    reporter("S69 : pas où personne ne ferme la ligne vers B10 : %s" % (", ".join(str(k) for k in trous) or "aucun"))
    dire_la_fin(res, sc)
    seul = scene(6, b, {8: (44.0, 0.0)}, 60)
    res_s = jouer(seul, TOUT)
    suite_s, _r, _c = compter(res_s, 10)
    print("    variante « seul » : " + " ".join("-" if q is None else str(q) for q in suite_s))
    lache = next((k for k in range(2, len(suite_s) + 1) if suite_s[k - 2] == 8 and suite_s[k - 1] is None), None)
    controle_vrai("variante « seul » : A8 lâche la ligne à un pas de la scène", lache is not None)
    if lache is not None:
        _reel, bpos, _bv = res_s["etats"][lache]
        d_pt = res_s["pas"][lache - 2]["info"]["menaces"][0]["D"]
        reporter("variante « seul » : A8 lâche la ligne au pas %d, B10 en %s (point visé D au pas d'avant %s)"
                 % (lache, ecrire(bpos[10]), ecrire(d_pt)))
    dire_la_fin(res_s, seul)


def s70():
    titre("S70 « on pousse le jeu en retrait » : B6 porteur libre (55 ; 0) ; B10 (36 ; 4), B11 (40 ; −10), B4 (68 ; 2) ; A7 (44 ; −3), A8 (44 ; 3).")
    b = {6: fixe((55.0, 0.0)), 10: fixe((36.0, 4.0)), 11: fixe((40.0, -10.0)), 4: fixe((68.0, 2.0))}
    sc = scene(6, b, {7: (44.0, -3.0), 8: (44.0, 3.0)}, 30)
    hors_zone(sc)
    avec = jouer(sc, TOUT)
    sans = jouer(sc, ETEINT)
    reel2 = avec["etats"][2][0]
    print("  Écrit : « à sa première décision » : R31, ballon tenu au pas 0, décision au pas controle.delai = %d." % int(R["controle.delai"]))
    controle_vrai("relecture : au pas 2, A7 et A8 sont encore à moins de 0,2 m de leur poste (le lot n'a pas eu le temps d'agir)",
                  all(dist(reel2[n], sc["A"][n]) < 0.2 for n in (7, 8)))
    c_on, _s, _l = decider("pas 2, lot allumé", sc, avec["etats"][2])
    c_off, _s, _l = decider("pas 2, lot éteint", sc, sans["etats"][2])
    controle_vrai("relecture : au pas 2, le lot ne change pas le choix de B6", c_on == c_off)
    print("  Proposition de la relecture : B6 figé 30 pas puis libre (comme S68) ; décision lue sur l'état du pas 31.")
    for n in (7, 8):
        print("    A%d au pas 31 : %s, cible %s, posé depuis le pas %s" % (n, ecrire(avec["etats"][31][0][n]), ecrire(avec["pas"][-1]["cibles"][n]), pose_depuis(avec, n)))
    controle_vrai("au pas 31, A7 et A8 sont posés sur leur point d'ombre", all(pose_depuis(avec, n) is not None for n in (7, 8)))
    c_on, sur_on, l_on = decider("figé 30 pas, lot allumé : décision au pas 31", sc, avec["etats"][31])
    c_off, sur_off, l_off = decider("figé 30 pas, lot éteint : décision au pas 31", sc, sans["etats"][31])
    controle_vrai("figé 30 : lot allumé, B6 ne passe ni à B10 ni à B11", not passe_vers(c_on, (10, 11)))
    controle_vrai("figé 30 : lot éteint, B6 joue une passe vers l'avant (B10 ou B11)", passe_vers(c_off, (10, 11)))
    reporter("S70 figé 30 : lot allumé « %s » (%s) ; lot éteint « %s » (%s) ; lot éteint, f vers B10 = %s, vers B11 = %s"
             % (c_on, "sûr" if sur_on else "selon la graine", c_off, "sûr" if sur_off else "selon la graine",
                fr(l_off[10][0], 3), fr(l_off[11][0], 3)))


def exemple_3():
    titre("Section 9, exemple 3 (serrage au cran 1 et au cran 5) : B6 (55 ; 0), B10 (33 ; 8), A8 posté en (44 ; 0).")
    ballon, x, t = (55.0, 0.0), (33.0, 8.0), (44.0, 0.0)
    controle("distance porteur – B10", dist(ballon, x), 23.4, 0.05, 1)
    o1, o5 = ombre(t, ballon, x, 1), ombre(t, ballon, x, 5)
    controle_point("cran 1 : A8 se pose en", o1["S"], (45.28, 3.53))
    controle("cran 1 : distance à B10", dist(o1["S"], x), 13.1, 0.05, 1)
    controle_vrai("cran 1 : personne à moins de 5 m du point de chute (A4 figé à %s m)" % fr(dist((30.0, 0.0), x), 2),
                  dist((30.0, 0.0), x) > R["passe.rayon_reception"] and dist(o1["S"], x) > R["passe.rayon_reception"])
    gene_code = borner(1.0 - dist(o5["S"], x) / R["passe.rayon_reception"], 0.0, 1.0)
    controle("cran 5, lecture du code (LePorteurDecide.cs) : fr", gene_code, 0.6, 1e-9, 2)
    controle("cran 5, lecture du code : baisse de la réussite estimée du lob", R["passe.lobee_perte_reception"] * gene_code, 0.24, 1e-9, 2)
    entre = 0.0 <= ((o5["S"][0] - ballon[0]) * (x[0] - ballon[0]) + (o5["S"][1] - ballon[1]) * (x[1] - ballon[1])) / dist(ballon, x) <= dist(ballon, x)
    controle_vrai("relecture : au cran 5, l'ombre est ENTRE le porteur et D : par le texte de R38 elle ne compte pas (fr = 0)", entre)


def cadrage_ferme_tout():
    titre("Relecture : avec la règle écrite, le défenseur qui cadre à 2 m « ferme » toute ligne à moins de 90° de l'axe du but.")
    ballon, k = (55.0, 0.0), vers((55.0, 0.0), CENTRE_A, 2.0)
    tout, passeur = True, []
    for degres in range(0, 90, 10):
        a = math.radians(degres)
        x = (ballon[0] - 20.0 * math.cos(a), ballon[1] + 20.0 * math.sin(a))
        m = {"X": x, "D": x}
        ecrite = ferme_par(k, ballon, m, "largeur")
        lue = fermeture_passeur(ballon, m, k)
        tout = tout and ecrite
        passeur.append("%d° : %s" % (degres, fr(lue, 2)))
    controle_vrai("règle écrite : les lignes de 20 m à 0°, 10°, ... 80° sont toutes « déjà fermées » par le défenseur qui cadre", tout)
    reporter("f lue par le passeur avec le seul défenseur qui cadre, mêmes lignes : " + " ; ".join(passeur))


def main():
    print("FERMETURE DES LIGNES (R116 à R118, 2026-12-16), pas de 0,1 s. Repère de l'équipe A, qui défend le but en u = 0.")
    if ABSENTS:
        print("Valeurs absentes de agents.json, prises au tableau de la section 4 : " + ", ".join(sorted(ABSENTS)))
    for nom in sorted(course.REGLAGES):
        controle("course.py et le fichier de réglage : %s" % nom, course.REGLAGES[nom], R[nom], 1e-9)
    for nom, ici in (("passe.marge_ligne", pl.MARGE), ("passe.vitesse_arrivee", pl.ARRIVEE), ("controle.rayon", pl.RAYON),
                     ("controle.rayon_surpris", pl.RAYON_SURPRIS), ("anticipation.reaction_moyenne", pl.REACTION),
                     ("passe.vitesse_max", pl.VITESSE_MAX_PASSE), ("pression.rayon", pl.PRESSION_RAYON)):
        controle("passeur_ligne.py et le fichier de réglage : %s" % nom, ici, R[nom], 1e-9)
    controle_vrai("passeur_ligne.py lit la règle codée (jusqu'à W, terme de réception)", not pl.JUSQU_A_D and pl.TERME_DE_RECEPTION)
    s65()
    s66()
    s67()
    s68()
    s69()
    s70()
    exemple_3()
    cadrage_ferme_tout()
    print()
    print("VALEURS À REPORTER dans la spécification (section 6 et relecture) :")
    for ligne in A_REPORTER:
        print("  - " + ligne)
    print()
    print("RÉSULTAT : aucun écart" if course.ECARTS == 0 else "RÉSULTAT : %d écart(s)" % course.ECARTS)


if __name__ == "__main__":
    main()
