#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Chantier 4 : la défense collective (R149 à R157, 2026-12-21). Recalcul des scènes S95 à S102 de
specs/moteur-de-match/07-chantier-4-defense-collective.md, pas par pas (0,1 s), et des tests de sens 3 à 8 sur leurs
scènes.

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/defense_collective.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise, dans ce dossier : course.py (R7, R8), proteger_axe.py
(R97 à R101, retouche du 14 : zone, resserrement, uL, cadrage intérieur, K, fermeurs), et, pour S100 seulement,
valeur_du_jeu.py (Π du chantier 3, ChanceDuTir). Si valeur_du_jeu.py ne se charge pas, S100 est contrôlée sur sa
géométrie seule et le programme le dit.

ÉTAT : écrit le 2026-12-21 par design-technique, qui n'a aucun outil pour lancer un programme. JAMAIS LANCÉ. À lancer
par le CEO ; en cas d'ÉCART ou d'erreur Python, rendre la sortie à design-technique. Le programme fait foi sur les
nombres de la spécification, sauf erreur de programme. Si une scène ne montre pas son constat, on change la scène.

Ce qu'on doit voir :
- des lignes CONFORME / ÉCART : (a) les nombres de la section 6 tels que corrigés par la relecture ; (b) les constats ;
  (c) les affirmations de la relecture (« relecture : ... ») ;
- des lignes À REPORTER (nombres que personne n'a faits à la main) et À LIRE (lecture retenue, limite) ;
- en dernière ligne, « RÉSULTAT : aucun écart » ou « RÉSULTAT : N écart(s) ».

LECTURES RETENUES (relecture technique du 2026-12-21, en tête de la spécification ; à corriger ici si design-tactique
tranche autrement) :
- repère de l'équipe A, qui défend le but en u = 0 (G = (0 ; 0)) ; B attaque ce but (S100 : repère du chantier 3) ;
- un joueur de B « déplacé » l'est au début du pas : au pas du_pas il est au départ, vitesse nulle ; ensuite sa vitesse
  est son déplacement du pas d'avant (convention de fermeture_des_lignes.py) ; la Décision lit la photo de ce pas ;
- ordre dans la Décision, celui du code (DecisionDesJoueurs.Cibles) : R21 (postes), R99 (resserrement, vL lu sur B*
  si R150), u_M, R151 (u_M'), uL de R99 calculé sur u_M', R77, R78, preneurs (R149 ou retouche du 14), couvreur (R153
  ou R101), fermeurs (R100), R154, puis le désigné (R98 avec R152) ;
- R149 : la durée de course d'un MEMBRE DE LA LIGNE se mesure jusqu'à (u de sa place T ; v de M_X), comme R122
  (point P5 de la relecture) ; les autres jusqu'à M_X ;
- R151 : « libre » = aucun joueur de champ de A (décideurs, figés, déplacés, éliminés) à pression.rayon ou moins du
  porteur ; allure 1 pour un membre de la ligne quand u_M' < u_M et que sa position réelle est plus haute que u_M' ;
- R152 : CouvertOuDernier = R102 (positions réelles ; partenaire de champ non éliminé, u plus petit que le porteur, à
  retard.distance_couverture ou moins DU PORTEUR ; ou personne plus bas) ;
- R155 : vitesse du porteur arrêté mise à 0 (point P9 de la relecture) ; « devant » : angle ≤ dribble.angle_devant ;
  taille du corps « corps.rayon » si le fichier l'a, sinon tir.rayon_contre (0,5 m) ;
- désignation : au pas 1 puis tous les defense.periode pas ; rang 1 si la distance au point de cadrage (R98 en zone)
  est au plus le rayon de sortie, rang 2 si le porteur est dans le rayon ; dans un rang, la plus petite durée de course
  jusqu'au point de cadrage, puis le numéro (R115 SANS le porteur prolongé : approximation, voir les limites) ;
- tacle (R80 avec R102) : testé au début de chaque pas sur la photo, seuil tacle.seuil (crans 3 : A = 0), chance de
  R83 attributs à 50 ; un tacle arrête la scène (l'issue n'est pas tirée).

LIMITES, dites telles quelles : R115 ne prolonge pas le porteur (S97 « il-repart », S96 « il-conduit » : le désigné est
le même à chaque désignation, le programme le contrôle) ; R103, R104, R107 et le lot 2 ne sont pas rejoués ; dans S95,
seuls les pas hors zone sont rejoués (pas 1 à 30) ; le test de symétrie de S100 (R126) n'est pas rejoué : test unitaire
du code seulement ; S102 lit la table de base-442.json.
"""

import json
import math
import os
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
if ICI not in sys.path:
    sys.path.insert(0, ICI)

import course  # noqa: E402
import proteger_axe as PA  # noqa: E402

R = PA.R
RACINE = PA.RACINE
DT = course.DT
fr = course.fr
borner = course.borner
controle = course.controle
controle_vrai = course.controle_vrai
dist = PA.dist
vers = PA.vers

G = (0.0, 0.0)
SURFACE = 16.5
DEMI_BUT = 3.66
DEMI_LARGEUR_SURFACE = 20.16
LONGUEUR, LARGEUR = 105.0, 68.0
TOL = 0.006

# Valeur nouvelle du chantier 4 (section 4 de la spécification) : prise au fichier si elle y est.
DEPART = {"ligne.ecart_recul": 8.0}
ABSENTS = [nom for nom in DEPART if nom not in R]
for _nom in ABSENTS:
    R[_nom] = DEPART[_nom]
RAYON_CORPS = R.get("corps.rayon", R["tir.rayon_contre"])
PART_VITESSE_CONDUITE = 0.8   # conduite.part_vitesse si le fichier l'a (5,6 m/s à 50)
if "conduite.part_vitesse" in R:
    PART_VITESSE_CONDUITE = R["conduite.part_vitesse"]

A_REPORTER = []


# ---------------------------------------------------------------------------------------- outils

def reporter(texte):
    A_REPORTER.append(texte)
    print("  À REPORTER  " + texte)


def a_lire(texte):
    print("  À LIRE      " + texte)


def titre(texte):
    print()
    print(texte)


def ecrire(p, d=2):
    return "(%s ; %s)" % (fr(p[0], d), fr(p[1], d))


def s(cran):
    return (cran - 3) / 2.0


def controle_point(nom, obtenu, attendu, tol=TOL):
    controle(nom + ", u", obtenu[0], attendu[0], tol, 2)
    controle(nom + ", v", obtenu[1], attendu[1], tol, 2)


def nouveau_joueur(pos, vit=(0.0, 0.0)):
    x, y = PA.jr(pos)
    return course.Joueur(x, y, vit[0], -vit[1])


def ou(j):
    return PA.uv(j.x, j.y)


def vitesse_uv(j):
    return (j.vx, -j.vy)


def vmax50():
    return course.vitesse_maximale(course.Joueur(0.0, 0.0))


def acc50():
    return course.acceleration_maximale(course.Joueur(0.0, 0.0))


def duree_course(d):
    """R115 : durée de course départ arrêté, sans réaction, R7 à 50 (7 m/s, 4 m/s²)."""
    vm, a = vmax50(), acc50()
    seuil = vm * vm / (2.0 * a)
    if d <= seuil:
        return math.sqrt(2.0 * d / a)
    return vm / a + (d - seuil) / vm


def fixe(p):
    return {"fixe": p}


def deplace(a, b, du, au):
    return {"depart": a, "arrivee": b, "du": du, "au": au}


def au_pas(scene_b, k):
    """Positions et vitesses (u ; v) des joueurs déplacés ou figés par la scène, au pas k."""
    pos, vit = {}, {}
    for n, d in scene_b.items():
        if "fixe" in d:
            pos[n], vit[n] = d["fixe"], (0.0, 0.0)
            continue

        def lieu(pas, d=d):
            if pas <= d["du"]:
                return d["depart"]
            if pas >= d["au"]:
                return d["arrivee"]
            f = (pas - d["du"]) / float(d["au"] - d["du"])
            return (d["depart"][0] + f * (d["arrivee"][0] - d["depart"][0]), d["depart"][1] + f * (d["arrivee"][1] - d["depart"][1]))
        pos[n] = lieu(k)
        if d["du"] < k <= d["au"]:
            avant = lieu(k - 1)
            vit[n] = ((pos[n][0] - avant[0]) / DT, (pos[n][1] - avant[1]) / DT)
        else:
            vit[n] = (0.0, 0.0)
    return pos, vit


def point_vise(x, vx, b):
    """D_X = X + v_X × |X − B| / passe.vitesse_estimee, borné au terrain (R149, formule du lot 1)."""
    l = dist(x, b) / R["passe.vitesse_estimee"]
    return (borner(x[0] + vx[0] * l, 0.0, LONGUEUR), borner(x[1] + vx[1] * l, -LARGEUR / 2.0, LARGEUR / 2.0))


def chance_du_defenseur(p_def, v_def, p_por, v_por):
    """R83 (attributs 50) : rend (Pdef, a, e). Le porteur de B attaque le but de A, en G."""
    w = math.hypot(v_por[0], v_por[1])
    jeu = v_por if w > R["duel_sol.vitesse_direction"] else (G[0] - p_por[0], G[1] - p_por[1])
    vu_ = (p_def[0] - p_por[0], p_def[1] - p_por[1])
    n1, n2 = math.hypot(jeu[0], jeu[1]), math.hypot(vu_[0], vu_[1])
    if n1 == 0.0 or n2 == 0.0:
        a = 0
    else:
        phi = math.degrees(math.acos(borner((jeu[0] * vu_[0] + jeu[1] * vu_[1]) / (n1 * n2), -1.0, 1.0)))
        a = 1 if phi <= R["duel_sol.angle_face"] else (0 if phi <= R["duel_sol.angle_dos"] else -1)
    e = borner((math.hypot(v_def[0], v_def[1]) - w) / R["duel_sol.ecart_vitesse"], -1.0, 1.0)
    p = borner(R["duel_sol.base"] + R["duel_sol.poids_angle"] * a + R["duel_sol.poids_vitesse"] * e,
               R["bornes.probabilite_min"], R["bornes.probabilite_max"])
    return p, a, e


# ---------------------------------------------------------------------------------------- la scène

def scene(porteur, b, a, duree, ligne=(), meneur=None, figes=None, depart=None, vitesses=None, elimines=None,
          deplaces_a=None, effort=3):
    return {"porteur": porteur, "B": dict(b), "A": dict(a), "duree": duree, "ligne": tuple(ligne), "meneur": meneur,
            "figes": dict({1: (1.0, 0.0)} if figes is None else figes), "gardiens_A": {1},
            "depart": dict(depart or {}), "vitesses": dict(vitesses or {}), "elimines": dict(elimines or {}),
            "deplaces_a": dict(deplaces_a or {}), "effort": effort}


def tous_les_a(sc, reel, k):
    """Tous les joueurs de champ de A au pas k : décideurs, figés (gardien exclu), déplacés, éliminés."""
    pos = dict(reel)
    for n, q in sc["figes"].items():
        if n not in sc["gardiens_A"]:
            pos[n] = q
    pos.update(au_pas(sc["deplaces_a"], k)[0])
    pos.update(sc["elimines"])
    return pos


def libre(sc, reel, k, p):
    """R151 : aucun joueur de champ de A à pression.rayon ou moins du porteur (pression de R35 nulle)."""
    return all(dist(q, p) > R["pression.rayon"] for q in tous_les_a(sc, reel, k).values())


def couvert_ou_dernier(sc, reel, k, d, p):
    """R102 sur les positions réelles : partenaire non éliminé plus bas que le porteur à 8 m ou moins de lui, ou personne plus bas."""
    autres = [q for n, q in tous_les_a(sc, reel, k).items() if n != d and n not in sc["elimines"]]
    devant = [q for q in autres if q[0] < p[0]]
    if not devant:
        return True
    return any(dist(q, p) <= R["retard.distance_couverture"] for q in devant)


def rayon_de_sortie(sc):
    return R["defense.rayon_sortie"] * (1.0 + s(sc["effort"]) * R["defense.part_sortie"])


def point_de_cadrage(p):
    if PA.zone_de_danger(p, R)[0]:
        return PA.cadrage_interieur(p, R)
    return vers(p, G, R["defense.distance_cadrage"])


def designer(sc, reel, p):
    rayon = rayon_de_sortie(sc)
    kpt = point_de_cadrage(p)
    for rang in (1, 2):
        if rang == 1:
            cands = [n for n in sorted(reel) if dist(reel[n], kpt) <= rayon]
        else:
            cands = [n for n in sorted(reel) if dist(reel[n], p) <= rayon]
        if cands:
            return min(cands, key=lambda n: (duree_course(dist(reel[n], kpt)), n))
    return None


def cibles_du_pas(sc, reel, bpos, bvit, designe, regles, k):
    p = bpos[sc["porteur"]]
    vp = bvit[sc["porteur"]]
    dec = sorted(reel)
    ligne = [n for n in sc["ligne"] if n in reel]
    en_zone, g, _db = PA.zone_de_danger(p, R)
    h = PA.part_entree(p, R) if en_zone else 0.0
    b_etoile = p
    if "r150" in regles:
        tau = R["decision.periode"] * DT
        b_etoile = (borner(p[0] + vp[0] * tau, 0.0, LONGUEUR), borner(p[1] + vp[1] * tau, -LARGEUR / 2.0, LARGEUR / 2.0))
    t = {n: tuple(sc["A"][n]) for n in dec}
    motif = {n: "placement" for n in dec}
    roles = {n: None for n in dec}
    # R99 : resserrement (g lu sur B ; vL lu sur B* si R150).
    if en_zone:
        for n in dec:
            t[n] = PA.resserrer(t[n], b_etoile, g, R)
    # u_M, R151, uL (R99, retouche du 14), R77.
    est_libre = libre(sc, reel, k, p)
    u_m = u_m2 = u_l = None
    if sc["meneur"] in t:
        u_m = t[sc["meneur"]][0]
        u_m2 = u_m
        if "r151" in regles and est_libre:
            u_m2 = min(u_m, max(p[0] - R["ligne.ecart_recul"], SURFACE))
        u_l = PA.u_de_la_ligne(u_m2, p, h) if en_zone else u_m2
        for n in ligne:
            if t[n][0] != u_l:
                t[n], motif[n] = (u_l, t[n][1]), "alignement"
    t0, motif0 = dict(t), dict(motif)
    # R78 (pas pour le désigné).
    adversaires = {n: q for n, q in bpos.items() if n != sc["porteur"]}
    k78 = R["marquage.part_base"]
    if adversaires and k78 != 0.0:
        for n in dec:
            if n == designe:
                continue
            ici = t[n]
            x = min(sorted(adversaires), key=lambda a, ici=ici: dist(ici, adversaires[a]))
            if dist(ici, adversaires[x]) > R["marquage.rayon"]:
                continue
            m = PA.point_de_marquage(adversaires[x], R)
            nouveau = (ici[0] if n in ligne else ici[0] + k78 * (m[0] - ici[0]), ici[1] + k78 * (m[1] - ici[1]))
            if nouveau != ici:
                t[n], motif[n] = nouveau, "marquage"
    # Les preneurs : R149, ou la retouche du 14 (position réelle, place la plus proche).
    preneurs, sans_preneur, menaces = {}, [], []
    if en_zone:
        kz = k78 + g * R["axe.part_prise"] * (1.0 - k78)
        if "r149" in regles:
            for a in sorted(adversaires):
                d_x = point_vise(adversaires[a], bvit[a], p)
                if dist(d_x, G) <= R["axe.distance_danger"]:
                    menaces.append((dist(d_x, G), a, d_x))
            menaces.sort()
            liste = [(a, d_x, PA.point_de_marquage(d_x, R)) for _d, a, d_x in menaces]
        else:
            garder = sorted((a for a in adversaires if dist(adversaires[a], G) <= R["axe.distance_danger"]),
                            key=lambda a: (dist(adversaires[a], G), a))
            liste = [(a, adversaires[a], PA.point_de_marquage(adversaires[a], R)) for a in garder]
        for a, lieu, m in liste:
            cands = [n for n in dec if n != designe and roles[n] is None and dist(t0[n], lieu) <= R["marquage.rayon"]]
            if not cands:
                sans_preneur.append(a)
                continue
            if "r149" in regles:
                def but_de(c, m=m):
                    return (t0[c][0], m[1]) if c in ligne else m
                n = min(cands, key=lambda c: (duree_course(dist(reel[c], but_de(c))), c))
            else:
                n = min(cands, key=lambda c, lieu=lieu: (dist(t0[c], lieu), c))
            depart = t0[n]
            nouveau = (depart[0] if n in ligne else depart[0] + kz * (m[0] - depart[0]), depart[1] + kz * (m[1] - depart[1]))
            preneurs[n], roles[n], t[n] = a, "preneur", nouveau
            motif[n] = "marquage" if nouveau != depart else motif0[n]
    # Le couvreur : R153 ou R101 (en zone) ; R79 hors zone.
    couvreur, k_pt = None, None
    if en_zone:
        k_pt = PA.point_de_couverture(p, R)
    part = R["defense.part_couverture"]
    if designe is not None:
        autres = [n for n in dec if n != designe and roles[n] is None]
        if en_zone and autres:
            if "r153" in regles:
                couvreur = min(autres, key=lambda n: (duree_course(dist(reel[n], k_pt)), n))
            else:
                couvreur = min(autres, key=lambda n: (dist(t[n], k_pt), n))
            roles[couvreur] = "couvreur"
            ici, td = t[couvreur], t0[designe]
            c0 = (ici[0] if couvreur in ligne else ici[0] + part * (td[0] - ici[0]), ici[1] + part * (td[1] - ici[1]))
            nouveau = PA.melange(c0, k_pt, h)
            if nouveau != ici:
                t[couvreur], motif[couvreur] = nouveau, "couverture"
        elif not en_zone and autres:
            couvreur = min(autres, key=lambda n: (dist(t[n], t0[designe]), n))
            ici, td = t[couvreur], t0[designe]
            nouveau = (ici[0] if couvreur in ligne else ici[0] + part * (td[0] - ici[0]), ici[1] + part * (td[1] - ici[1]))
            if nouveau != ici:
                t[couvreur], motif[couvreur] = nouveau, "couverture"
    # R100 : les fermeurs.
    fermeurs = []
    if en_zone and h > 0.0:
        exclus = set(preneurs) | {designe, couvreur}
        for n, f, _e, _g, q in PA.choisir_les_fermeurs({n: t[n] for n in dec}, p, exclus, R, True, u_l):
            roles[n] = "fermeur"
            fermeurs.append(n)
            nouveau = PA.melange(t[n], f, h * q)
            if nouveau != t[n]:
                t[n], motif[n] = nouveau, "fermeture_axe"
    # R154 : la ligne se resserre derrière celui qui sort ou couvre.
    if en_zone and "r154" in regles and designe is not None and (designe in ligne or couvreur in ligne):
        v_k = k_pt[1]
        imax = R["ligne.intervalle_max"]
        membres = [n for n in ligne if roles[n] is None and n != designe]
        haut = [n for n in membres if t[n][1] > v_k or (t[n][1] == v_k and p[1] >= v_k)]
        bas = [n for n in membres if n not in haut]
        for groupe, sgn in ((haut, 1.0), (bas, -1.0)):
            precedent = v_k
            for n in sorted(groupe, key=lambda n: (abs(t[n][1] - v_k), n)):
                v0 = t[n][1]
                if abs(v0 - precedent) > imax:
                    v1 = precedent + sgn * imax
                    t[n] = (t[n][0], v1 if h >= 1.0 else v0 + h * (v1 - v0))
                    motif[n] = "resserrement"
                    precedent = v1
                else:
                    precedent = v0
    # Le désigné : R98, avec R152.
    engage = False
    if designe is not None:
        roles[designe] = "designe"
        dc = R["defense.distance_cadrage"]
        if en_zone:
            c1 = PA.cadrage_interieur(p, R)
            if "r152" in regles and couvert_ou_dernier(sc, reel, k, designe, p):
                c1 = vers(p, PA.point_interieur(p, R), R["tacle.distance"])
                engage = True
            t[designe] = PA.melange(vers(p, G, dc), c1, h) if h < 1.0 else c1
        else:
            t[designe] = vers(p, G, dc)
        motif[designe] = "engagement" if engage else "cadrage"
    # Les allures.
    allures = {}
    for n in dec:
        if n == designe:
            a = 1.0
        else:
            a = PA.allure_de_placement(dist(reel[n], t[n]), R)
            if en_zone:
                descend = n in ligne and u_l is not None and u_l < u_m2 and reel[n][0] > u_l
                if roles[n] in ("preneur", "couvreur", "fermeur") or descend:
                    a = a + h * (1.0 - a)
            if "r151" in regles and n in ligne and u_m2 is not None and u_m2 < u_m and reel[n][0] > u_m2:
                a = 1.0
        allures[n] = a
    cibles = {n: (borner(t[n][0], 0.0, LONGUEUR), borner(t[n][1], -LARGEUR / 2.0, LARGEUR / 2.0)) for n in dec}
    return {"cibles": cibles, "motifs": motif, "roles": roles, "allures": allures, "couvreur": couvreur,
            "preneurs": preneurs, "sans_preneur": sans_preneur, "menaces": menaces, "fermeurs": fermeurs, "K": k_pt,
            "T0": t0, "u_m": u_m, "u_m2": u_m2, "u_l": u_l, "libre": est_libre, "en_zone": en_zone, "g": g, "h": h,
            "engage": engage, "B*": b_etoile}


def jouer(sc, regles, duree=None, tacle=True):
    duree = duree or sc["duree"]
    joueurs = {n: nouveau_joueur(sc["depart"].get(n, sc["A"][n]), sc["vitesses"].get(n, (0.0, 0.0))) for n in sc["A"]}
    periode = int(R["defense.periode"])
    designe, derniere = None, None
    res = {"pas": [], "tacle": None, "designations": [], "regles": frozenset(regles)}
    for k in range(1, duree + 1):
        bpos, bvit = au_pas(sc["B"], k)
        reel = {n: ou(j) for n, j in joueurs.items()}
        p = bpos[sc["porteur"]]
        if derniere is None or k - derniere >= periode:
            derniere = k
            nouveau = designer(sc, reel, p)
            if nouveau != designe or not res["designations"]:
                res["designations"].append((k, nouveau))
            designe = nouveau
        if tacle and designe is not None and dist(reel[designe], p) <= R["tacle.distance"]:
            pdef, a, e = chance_du_defenseur(reel[designe], vitesse_uv(joueurs[designe]), p, bvit[sc["porteur"]])
            if couvert_ou_dernier(sc, reel, k, designe, p) and pdef >= R["tacle.seuil"]:
                res["tacle"] = {"pas": k, "ecart": dist(reel[designe], p), "pdef": pdef, "a": a, "e": e,
                                "vitesse": math.hypot(*vitesse_uv(joueurs[designe]))}
                res["pas"].append({"k": k, "reel": reel, "p": p, "designe": designe, "bpos": bpos, "bvit": bvit})
                return res
        etat = cibles_du_pas(sc, reel, bpos, bvit, designe, regles, k)
        etat.update(k=k, reel=reel, p=p, designe=designe, bpos=bpos, bvit=bvit)
        for n, j in joueurs.items():
            course.pas_nouveau(j, PA.jr(etat["cibles"][n]), etat["allures"][n], LONGUEUR, LARGEUR)
        res["pas"].append(etat)
    return res


def dire_le_tacle(nom, res):
    t = res["tacle"]
    if t is None:
        print("  %s : aucun tacle en %d pas" % (nom, len(res["pas"])))
    else:
        print("  %s : tacle au pas %d, écart %s m, Pdef %s (a = %d, e = %s), vitesse du défenseur %s m/s"
              % (nom, t["pas"], fr(t["ecart"]), fr(t["pdef"]), t["a"], fr(t["e"]), fr(t["vitesse"])))


# ---------------------------------------------------------------------------------------- S95 (R151)

def s95_scene(presse=False):
    figes = {1: (1.0, 0.0), 6: (60.0, 20.0), 7: (60.0, 7.0), 8: (60.0, -7.0), 9: (60.0, -20.0)}
    deplaces = {}
    if presse:
        del figes[7]
        deplaces = {7: deplace((42.0, 1.0), (16.0, 1.0), 1, 53)}
    return scene(9, {9: deplace((40.0, 0.0), (14.0, 0.0), 1, 53)},
                 {2: (30.0, 20.0), 3: (30.0, 7.0), 4: (30.0, -7.0), 5: (30.0, -20.0)}, 30,
                 ligne=(2, 3, 4, 5), meneur=3, figes=figes, deplaces_a=deplaces, effort=1)


def premier_pas_traverse(res, ligne):
    """Premier pas où le porteur est plus bas (u plus petit) que tous les membres de la ligne : il l'a passée."""
    for e in res["pas"]:
        if all(e["p"][0] < e["reel"][n][0] - 1e-9 for n in ligne):
            return e["k"]
    return None


def s95():
    titre("S95 « la ligne recule devant le porteur libre » (R151 ; l'autre bouge), pas 1 à 30 (hors zone)")
    ligne = (2, 3, 4, 5)
    # La formule seule.
    for up, attendu in ((38.0, 30.0), (36.0, 28.0), (32.0, 24.0), (28.0, 20.0), (25.0, 17.0), (24.5, 16.5), (20.0, 16.5)):
        controle("formule de R151 : u_M' pour u_P = %s" % fr(up, 1), min(30.0, max(up - R["ligne.ecart_recul"], SURFACE)), attendu, 1e-9, 2)
    res = jouer(s95_scene(), {"r151"}, tacle=False)
    controle_vrai("hors zone à chaque pas (pas 1 à 30)", all(not e["en_zone"] for e in res["pas"]))
    controle_vrai("personne n'est désigné (rayon de sortie 4 m au cran 1)", all(d is None for _k, d in res["designations"]))
    controle_vrai("B9 reste libre à chaque pas", all(e["libre"] for e in res["pas"]))
    for k, attendu in ((5, 30.0), (9, 28.0), (17, 24.0), (25, 20.0)):
        e = res["pas"][k - 1]
        controle("u visé de la ligne au pas %d (u_P = %s)" % (k, fr(e["p"][0], 1)), e["u_m2"], attendu, 1e-9, 2)
    controle_vrai("test 3 : R151 ne fait jamais monter la ligne", all(e["u_m2"] <= e["u_m"] for e in res["pas"]))
    ecarts = [(e["p"][0] - e["reel"][n][0], e["k"], n) for e in res["pas"] for n in ligne]
    plus_petit = min(ecarts)
    controle_vrai("constat : la ligne est devant B9 (u < u_P) à chaque pas jusqu'à l'entrée de la zone", plus_petit[0] > 0.0)
    reporter("S95 : écart u_P − u le plus petit = %s m (pas %d, A%d)" % (fr(plus_petit[0], 2), plus_petit[1], plus_petit[2]))
    fin = res["pas"][-1]
    reporter("S95 : au pas 30 (u_P = %s), ligne visée %s, positions u : %s ; écart u_P − u de A3 : %s m"
             % (fr(fin["p"][0], 2), fr(fin["u_m2"], 2), ", ".join("A%d %s" % (n, fr(fin["reel"][n][0], 2)) for n in ligne),
                fr(fin["p"][0] - fin["reel"][3][0], 2)))
    for k in (1, 6, 10, 15, 20, 25, 30):
        e = res["pas"][k - 1]
        print("    pas %2d : u_P %s, ligne visée %s, A3 en %s, allure %s" % (k, fr(e["p"][0], 2), fr(e["u_m2"], 2), ecrire(e["reel"][3]), fr(e["allures"][3], 2)))
    sans = jouer(s95_scene(), set(), tacle=False)
    controle_vrai("sans-regle : la ligne reste en u = 30", all(abs(e["reel"][n][0] - 30.0) <= 1e-9 for e in sans["pas"] for n in ligne))
    controle("sans-regle : premier pas où B9 est passé sous la ligne", premier_pas_traverse(sans, ligne), 22, 0)
    presse = jouer(s95_scene(presse=True), {"r151"}, tacle=False)
    controle_vrai("presse : B9 n'est jamais libre", all(not e["libre"] for e in presse["pas"]))
    controle_vrai("presse : la ligne tient en u = 30 (u_M' = u_M)", all(e["u_m2"] == e["u_m"] for e in presse["pas"]))
    controle("relecture : presse, B9 passe la ligne au pas", premier_pas_traverse(presse, ligne), 22, 0)
    a_lire("presse : la ligne tient à 30 pendant que B9, pressé DE DOS par A7, la traverse : point P4 de la relecture")


# ---------------------------------------------------------------------------------------- S96 (R152)

def s96_scene(variante="base"):
    b = {9: fixe((20.0, 0.0))}
    a = {4: (17.0, 0.0), 3: (14.0, 0.0)}
    figes = {1: (1.0, 0.0)}
    vitesses, duree = {}, 30
    if variante == "seul":
        a = {4: (17.0, 0.0)}
        figes[2] = (10.0, -25.0)
    elif variante == "dernier":
        a = {4: (17.0, 0.0)}
    elif variante == "il-conduit":
        b = {9: deplace((22.0, 0.0), (10.0, 0.0), 1, 121)}
        a = {4: (20.0, 0.0), 3: (16.0, 0.0)}
        vitesses, duree = {4: (-1.0, 0.0), 3: (-1.0, 0.0)}, 60
    elif variante == "il-conduit-vite":
        b = {9: deplace((22.0, 0.0), (10.0, 0.0), 1, 41)}
        a = {4: (20.0, 0.0), 3: (16.0, 0.0)}
        vitesses, duree = {4: (-3.0, 0.0), 3: (-3.0, 0.0)}, 40
    return scene(9, b, a, duree, figes=figes, vitesses=vitesses)


def ecarts_du_designe(res):
    return [(e["k"], dist(e["reel"][e["designe"]], e["p"])) for e in res["pas"] if e.get("designe") is not None]


def test_6(res, nom):
    bon = all((not e.get("engage")) or (e["en_zone"] and couvert_ou_dernier(SCENES[nom], e["reel"], e["k"], e["designe"], e["p"]))
              for e in res["pas"] if "cibles" in e)
    controle_vrai("test 6 (%s) : « engagement » seulement en zone et couvert ou dernier" % nom, bon)


SCENES = {}


def s96():
    titre("S96 « couvert, il engage » (R152)")
    for nom in ("base", "seul", "dernier", "il-conduit", "il-conduit-vite"):
        SCENES[nom] = s96_scene(nom)
    avec = jouer(SCENES["base"], {"r152"})
    e1 = avec["pas"][0]
    controle("désigné au pas 1", e1["designe"], 4, 0)
    controle("couvreur au pas 1", e1["couvreur"], 3, 0)
    controle_point("K de R101", e1["K"], (14.0, 0.0))
    controle_point("cible de A4 avec R152", e1["cibles"][4], (18.5, 0.0))
    controle_vrai("motif de A4 : engagement", e1["motifs"][4] == "engagement")
    dire_le_tacle("avec R152", avec)
    controle_vrai("constat : avec R152, A4 tacle", avec["tacle"] is not None)
    if avec["tacle"]:
        controle_vrai("constat : Pdef ≥ 0,65 (de face, e ≥ 0)", avec["tacle"]["pdef"] >= 0.65 - 1e-9)
        reporter("S96 : avec R152, tacle au pas %d" % avec["tacle"]["pas"])
    test_6(avec, "base")
    sans = jouer(SCENES["base"], set())
    controle_point("sans-regle : cible de A4", sans["pas"][0]["cibles"][4], (18.0, 0.0))
    dire_le_tacle("sans-regle", sans)
    controle_vrai("sans-regle : aucun tacle en 30 pas", sans["tacle"] is None)
    seul = jouer(SCENES["seul"], {"r152"})
    controle_vrai("seul : ni couvert ni dernier, motif cadrage", all(e["motifs"][4] == "cadrage" for e in seul["pas"]))
    controle_point("seul : cible de A4", seul["pas"][0]["cibles"][4], (18.0, 0.0))
    controle_vrai("seul : aucun tacle", seul["tacle"] is None)
    dernier = jouer(SCENES["dernier"], {"r152"})
    dire_le_tacle("dernier", dernier)
    controle_vrai("dernier : A4 engage et tacle", dernier["tacle"] is not None and dernier["pas"][0]["motifs"][4] == "engagement")
    test_6(dernier, "dernier")
    # L'autre bouge.
    for nom in ("il-conduit", "il-conduit-vite"):
        titre("S96 « %s » : B9 conduit droit sur A4 (%s m/s)" % (nom, "1" if nom == "il-conduit" else "3"))
        r_sans = jouer(SCENES[nom], set())
        r_avec = jouer(SCENES[nom], {"r152"})
        for etiquette, r in (("sans R152", r_sans), ("avec R152", r_avec)):
            dire_le_tacle(etiquette, r)
            controle_vrai("%s, %s : A4 désigné à chaque désignation" % (nom, etiquette), all(d == 4 for _k, d in r["designations"]))
            ec = ecarts_du_designe(r)
            print("    %s, écart A4 – B9 vu au début des pas 1 à 12 : %s" % (etiquette, " ; ".join("%d : %s" % (k, fr(x, 2)) for k, x in ec[:12])))
            if len(ec) > 12:
                reporter("S96 %s, %s : écart au début du dernier pas joué (%d) = %s m, le plus petit = %s m"
                         % (nom, etiquette, ec[-1][0], fr(ec[-1][1], 2), fr(min(x for _k, x in ec), 2)))
        test_6(r_avec, nom)
        if nom == "il-conduit":
            controle_vrai("constat : sans R152, A4 escorte sans tacler (60 pas)", r_sans["tacle"] is None)
            controle_vrai("constat : sans R152, l'écart reste au-dessus de 1,5 m", min(x for _k, x in ecarts_du_designe(r_sans)) > R["tacle.distance"])
            controle_vrai("constat : avec R152, A4 tacle", r_avec["tacle"] is not None)
        else:
            controle_vrai("relecture : à 3 m/s, sans R152, A4 tacle quand même (le freinage de R8 le laisse venir à moins de 1,5 m)", r_sans["tacle"] is not None)
            controle_vrai("relecture : à 3 m/s, avec R152, A4 tacle", r_avec["tacle"] is not None)


# ---------------------------------------------------------------------------------------- S97 (R153, R154)

def s97_scene(repart=False):
    b = {9: deplace((22.0, 0.0), (13.0, 0.0), 1, 31)} if repart else {9: fixe((22.0, 0.0))}
    return scene(9, b, {3: (16.0, 2.0), 2: (14.0, -6.0), 6: (14.0, -20.0), 5: (15.0, 3.0)}, 30,
                 ligne=(3, 2, 6), meneur=2, depart={5: (26.0, 3.0)}, elimines={4: (20.5, 0.5)})


def s97():
    titre("S97 « le battu, le relais, la ligne s'adapte » (R153, R154)")
    sc = s97_scene()
    sans = jouer(sc, set(), duree=1)["pas"][0]
    avec = jouer(sc, {"r153", "r154"}, duree=1)["pas"][0]
    controle("désigné", avec["designe"], 3, 0)
    controle("g (R97)", avec["g"], 3.0 / 8.5, 1e-9)
    controle_point("K", avec["K"], (16.0, 0.0))
    place5 = PA.resserrer((15.0, 3.0), (22.0, 0.0), avec["g"], R)
    place2 = (14.0, PA.resserrer((14.0, -6.0), (22.0, 0.0), avec["g"], R)[1])
    controle_point("place visée de A5 (après R99)", place5, (15.0, 2.68))
    controle_point("place visée de A2 (après R99, R77)", place2, (14.0, -5.36))
    controle("place de A5 à K", dist(place5, avec["K"]), 2.86, TOL, 2)
    controle("place de A2 à K", dist(place2, avec["K"]), 5.72, TOL, 2)
    controle("sans R153 : couvreur", sans["couvreur"], 5, 0)
    controle("A5 réel à K", dist((26.0, 3.0), avec["K"]), 10.44, TOL, 2)
    controle("A2 réel à K", dist((14.0, -6.0), avec["K"]), 6.32, TOL, 2)
    controle("avec R153 : couvreur", avec["couvreur"], 2, 0)
    controle_point("avec R153 : cible de A2", avec["cibles"][2], (16.0, 0.0))
    controle("avec R154 : v de la cible de A6", avec["cibles"][6][1], -10.0, 1e-9, 2)
    controle_vrai("avec R154 : motif de A6 « resserrement »", avec["motifs"][6] == "resserrement")
    controle("sans : v de la cible de A6", sans["cibles"][6][1], -17.88, TOL, 2)
    reporter("S97 avec R153 : rôle de A5 = %s, cible %s ; sans R153 : rôle de A2 = %s" % (avec["roles"][5], ecrire(avec["cibles"][5]), sans["roles"][2]))
    # Test 7.
    cands = [n for n in avec["reel"] if n != avec["designe"] and avec["roles"][n] != "preneur"]
    controle_vrai("test 7 : le couvreur a la plus petite durée de course jusqu'à K",
                  min(cands, key=lambda n: (duree_course(dist(avec["reel"][n], avec["K"])), n)) == avec["couvreur"])
    titre("S97 « il-repart » : B9 conduit de (22 ; 0) à (13 ; 0) à 3 m/s")
    for etiquette, regles in (("sans", set()), ("avec R153 et R154", {"r153", "r154"})):
        r = jouer(s97_scene(True), regles, tacle=False)
        suite = [(e["k"], e["couvreur"]) for e in r["pas"]]
        changements = sum(1 for (_a, c1), (_b, c2) in zip(suite, suite[1:]) if c1 != c2)
        print("    %s : désignations %s" % (etiquette, r["designations"]))
        print("    %s : couvreur par pas : %s" % (etiquette, " ".join("%d:%s" % (k, "-" if c is None else "A%d" % c) for k, c in suite)))
        reporter("S97 il-repart, %s : %d changement(s) de couvreur en 30 pas" % (etiquette, changements))


# ---------------------------------------------------------------------------------------- S98 (R149)

def s98_scene():
    return scene(8, {8: fixe((18.0, 12.0)), 10: deplace((27.0, -2.0), (8.0, -4.0), 1, 33), 11: fixe((12.0, -14.0))},
                 {3: (12.0, 6.0), 4: (12.0, -3.0), 5: (12.0, -12.0)}, 40, ligne=(3, 4, 5), meneur=4)


def s98():
    titre("S98 « le coureur qui entre dans la surface » (R149 ; l'autre bouge)")
    avec = jouer(s98_scene(), {"r149"}, tacle=False)
    e = avec["pas"][1]
    controle("pas 2 : désigné", e["designe"], 3, 0)
    controle("g", e["g"], 0.396, 0.001, 3)
    controle_point("B10 au pas 2", e["bpos"][10], (26.41, -2.06))
    d10 = [d for _d, a, d in e["menaces"] if a == 10]
    controle_vrai("pas 2 : B10 est une menace", bool(d10))
    if d10:
        controle_point("D de B10 au pas 2", d10[0], (18.92, -2.85))
        controle("|D| de B10", dist(d10[0], G), 19.14, TOL, 2)
        controle_point("M de B10", PA.point_de_marquage(d10[0], R), (16.95, -2.55))
        controle("place de A4 à D(B10)", dist(e["T0"][4], d10[0]), 7.02, TOL, 2)
    controle_vrai("ordre : B11 avant B10", [a for _d, a, _p in e["menaces"]][:2] == [11, 10])
    controle_point("place visée de A3", e["T0"][3], (12.0, 6.24))
    controle_point("place visée de A4", e["T0"][4], (12.0, -1.69))
    controle_point("place visée de A5", e["T0"][5], (12.0, -9.62))
    controle("preneur de B11 au pas 2", next((n for n, a in e["preneurs"].items() if a == 11), None), 5, 0)
    controle("preneur de B10 au pas 2", next((n for n, a in e["preneurs"].items() if a == 10), None), 4, 0)
    controle_point("cible de A4 au pas 2", e["cibles"][4], (12.0, -2.07))
    controle_vrai("constat : A3 n'a pas de couvreur au pas 2", e["couvreur"] is None)
    controle_vrai("pas 1 : B10 n'est pas encore une menace (vitesse nulle, |D| = 27,07)", all(a != 10 for _d, a, _p in avec["pas"][0]["menaces"]))
    # Test 5 et le va-et-vient (compteur (c)).
    bon5, changements, avant = True, 0, None
    for x in avec["pas"]:
        pris = list(x["preneurs"].values())
        if len(pris) != len(set(pris)):
            bon5 = False
        if avant is not None:
            for a in set(avant.values()) | set(pris):
                n1 = next((n for n, q in avant.items() if q == a), None)
                n2 = next((n for n, q in x["preneurs"].items() if q == a), None)
                if n1 is not None and n2 is not None and n1 != n2:
                    changements += 1
        avant = x["preneurs"]
    controle_vrai("test 5 : une menace a au plus un preneur, un défenseur au plus une menace", bon5)
    print("    preneurs par pas (avec R149) : " + " ".join("%d:%s" % (x["k"], ",".join("A%d>B%d" % (n, a) for n, a in sorted(x["preneurs"].items())) or "-") for x in avec["pas"]))
    reporter("S98 avec R149 : %d changement(s) de preneur d'une même menace d'un pas au suivant ; menaces sans preneur : %s"
             % (changements, sorted({(x["k"], a) for x in avec["pas"] for a in x["sans_preneur"]})[:12]))
    sans = jouer(s98_scene(), set(), tacle=False)
    entree = next((x["k"] for x in sans["pas"] if dist(x["bpos"][10], G) <= R["axe.distance_danger"]), None)
    prise = next((x["k"] for x in sans["pas"] if 10 in x["preneurs"].values()), None)
    controle("sans-regle : premier pas où B10 est à garder (25 m)", entree, 5, 0)
    controle("sans-regle : premier pas où B10 a un preneur", prise, 13, 0)
    if prise is not None:
        controle("sans-regle : son preneur", next(n for n, a in sans["pas"][prise - 1]["preneurs"].items() if a == 10), 4, 0)
    controle("sans-regle : couvreur de A3 au pas 2", sans["pas"][1]["couvreur"], 4, 0)
    controle_point("K de B8", sans["pas"][1]["K"], (13.01, 8.67))


# ---------------------------------------------------------------------------------------- S99 (R155)

def r155(s_, f, adversaires):
    """Le premier point de [S, F] à corps.rayon d'un adversaire devant, ou None. Un adversaire déjà au contact : déplacement annulé s'il rapproche."""
    dx, dy = f[0] - s_[0], f[1] - s_[1]
    longueur = math.hypot(dx, dy)
    if longueur == 0.0:
        return None
    premier = None
    for a in adversaires:
        ax, ay = a[0] - s_[0], a[1] - s_[1]
        na = math.hypot(ax, ay)
        if na > 0.0:
            angle = math.degrees(math.acos(borner((ax * dx + ay * dy) / (na * longueur), -1.0, 1.0)))
            if angle > R["dribble.angle_devant"]:
                continue
        if na <= RAYON_CORPS:
            if dist(f, a) < na:
                t = 0.0
            else:
                continue
        else:
            qa = longueur * longueur
            qb = -2.0 * (ax * dx + ay * dy)
            qc = na * na - RAYON_CORPS * RAYON_CORPS
            disc = qb * qb - 4.0 * qa * qc
            if disc < 0.0:
                continue
            t = (-qb - math.sqrt(disc)) / (2.0 * qa)
            if t < 0.0 or t > 1.0:
                continue
        if premier is None or t < premier:
            premier = t
    if premier is None:
        return None
    return (s_[0] + premier * dx, s_[1] + premier * dy)


def s99_jouer(variante, avec=True, duree=40):
    a6 = (27.0, 1.5) if variante == "de-cote" else (27.0, 0.3)
    bloque = avec and variante != "elimine"
    j = nouveau_joueur((30.0, 0.0))
    cible = (25.0, 0.0)
    plus_pres, arret, bon4 = float("inf"), None, True
    for k in range(1, duree + 1):
        s_ = ou(j)
        course.pas_nouveau(j, PA.jr(cible), PART_VITESSE_CONDUITE, LONGUEUR, LARGEUR)
        f = ou(j)
        if bloque and arret is None:
            stop = r155(s_, f, [a6])
            if stop is not None:
                j.x, j.y = PA.jr(stop)
                j.vx = j.vy = 0.0
                f = stop
                arret = k
        # Le segment du pas : la plus petite distance au centre de A6.
        dx, dy = f[0] - s_[0], f[1] - s_[1]
        l2 = dx * dx + dy * dy
        tt = borner(((a6[0] - s_[0]) * dx + (a6[1] - s_[1]) * dy) / l2, 0.0, 1.0) if l2 > 0.0 else 0.0
        plus_pres = min(plus_pres, dist((s_[0] + tt * dx, s_[1] + tt * dy), a6))
        if bloque and dist(f, a6) < RAYON_CORPS - 1e-9:
            bon4 = False
        if arret is not None:
            break
    return {"fin": ou(j), "arret": arret, "plus_pres": plus_pres, "test4": bon4}


def s99():
    titre("S99 « on ne traverse pas un adversaire » (R155 ; l'autre bouge), corps de %s m" % fr(RAYON_CORPS, 2))
    r = s99_jouer("base")
    controle_vrai("B9 est arrêté", r["arret"] is not None)
    controle_point("point d'arrêt", r["fin"], (27.40, 0.0))
    controle("distance à A6 à l'arrêt", dist(r["fin"], (27.0, 0.3)), RAYON_CORPS, 1e-6, 3)
    controle_vrai("test 4 : jamais à moins du corps d'un adversaire devant", r["test4"])
    if r["arret"] is not None:
        reporter("S99 : B9 est arrêté au pas %d en %s ; il décide au pas %d" % (r["arret"], ecrire(r["fin"]), r["arret"] + 1))
    sans = s99_jouer("base", avec=False)
    controle_point("sans-regle : fin", sans["fin"], (25.0, 0.0))
    controle("sans-regle : passe à", sans["plus_pres"], 0.30, TOL, 2)
    cote = s99_jouer("de-cote")
    controle_vrai("de-cote : pas arrêté", cote["arret"] is None)
    controle_point("de-cote : fin", cote["fin"], (25.0, 0.0))
    elim = s99_jouer("elimine")
    controle_vrai("elimine : pas arrêté", elim["arret"] is None)
    # Un adversaire derrière n'arrête pas (test 4, seconde moitié).
    controle_vrai("test 4 : un adversaire derrière n'arrête pas", r155((30.0, 0.0), (29.4, 0.0), [(30.3, 0.0)]) is None)
    controle_vrai("test 4 : au contact, s'écarter reste permis", r155((27.4, 0.0), (27.6, 0.0), [(27.0, 0.3)]) is None)


# ---------------------------------------------------------------------------------------- S100 (R156)

def s100():
    titre("S100 « le porteur prévoit le couvreur » (R156), repère du chantier 3 (A attaque vers u = 105)")
    gb = (105.0, 0.0)
    d = (87.0, 0.0)
    t = R["conduite.distance"] / (PART_VITESSE_CONDUITE * vmax50()) if "conduite.distance" in R else 5.0 / (PART_VITESSE_CONDUITE * vmax50())
    controle("t de la conduite", t, 0.893, 0.001, 3)
    db = dist(d, gb)
    dk = min(R["defense.distance_cadrage"] + R["axe.distance_couverture"], (R["defense.distance_cadrage"] + db) / 2.0)
    kpt = vers(d, gb, dk)
    controle_vrai("D est dans la zone de danger de B (18 m)", db <= R["axe.distance_danger"])
    controle_point("point de couverture (K de R101)", kpt, (93.0, 0.0))
    b = {3: (90.0, 6.0), 5: (90.0, -6.0), 6: (84.0, -10.0)}
    couvreur = min(sorted(b), key=lambda n: (duree_course(dist(b[n], kpt)), n))
    controle("couvreur de Π", couvreur, 3, 0)
    avance = 0.5 * acc50() * t * t
    controle("avance du couvreur", avance, 1.59, TOL, 2)
    pos3 = vers(b[3], kpt, avance)
    controle_point("B3 projeté", pos3, (90.71, 4.57))
    k_d = vers(d, gb, R["defense.distance_cadrage"])
    pos4 = vers((85.0, 0.0), k_d, avance)
    controle("B4 projeté à D", dist(pos4, d), 0.41, TOL, 2)
    controle_vrai("D n'est pas libre (pas de recul de ligne)", dist(pos4, d) <= R["pression.rayon"])
    try:
        import valeur_du_jeu as vdj
    except Exception as erreur:  # noqa: BLE001
        a_lire("S100 : valeur_du_jeu.py ne se charge pas (%s) : Q non calculée" % erreur)
        return
    a10 = vdj.J("A10", 82.0, 0.0)
    gc = vdj.tg.cible_r136(82.0, 0.0)
    joueurs = [a10, vdj.J("B1", gc[0], gc[1], gardien=True), vdj.J("B3", 90.0, 6.0), vdj.J("B4", 85.0, 0.0, vu=-2.0, designe=True),
               vdj.J("B5", 90.0, -6.0), vdj.J("B6", 84.0, -10.0)]
    sc = vdj.Scene(a10, joueurs)
    tv = 5.0 / (vdj.PART_VITESSE_CONDUITE * a10.vmax)
    origine = vdj.projeter

    def projeter_156(sc_, p, t_, jb, garde, exclu=None):
        projetes, pres = origine(sc_, p, t_, jb, garde, exclu)
        if pres is None:
            return projetes, pres
        dp = dist(p, gb)
        if dp <= R["axe.distance_danger"]:
            dk_ = min(R["defense.distance_cadrage"] + R["axe.distance_couverture"], (R["defense.distance_cadrage"] + dp) / 2.0)
            point = vers(p, gb, dk_)
        else:
            point = vers(vdj.cadrage(p), gb, R["axe.distance_couverture"])
        cands = [a for a in sc_.adversaires() if a is not pres and a is not exclu]
        if not cands:
            return projetes, pres
        c = min(cands, key=lambda a: (vdj.temps_course(dist(a.pos, point), 0.0, 0.0, a.acc, a.vmax), a.numero))
        r = 0.0 if garde else c.reaction
        nouveau = vdj.avancer(c, point, r, vdj.v0_vers(c, point), t_)
        projetes = [nouveau if q.nom == c.nom else q for q in projetes]
        PROJECTION["couvreur"] = c.nom
        return projetes, pres

    PROJECTION = {}
    sans = vdj.valeur(sc, d, tv, a10, True, vdj.TOUT)
    vdj.projeter = projeter_156
    try:
        avec = vdj.valeur(sc, d, tv, a10, True, vdj.TOUT)
    finally:
        vdj.projeter = origine
    controle_vrai("couvreur de Π dans valeur_du_jeu (avec R156) : B3", PROJECTION.get("couvreur") == "B3")
    reporter("S100 : Q de la conduite vers le but sans R156 = %s (tir %s, course %s) ; avec R156 = %s (tir %s, course %s)"
             % (vdj.fr(sans["Q"]), vdj.fr(sans["qtir"]), vdj.fr(sans["qcourse"]), vdj.fr(avec["Q"]), vdj.fr(avec["qtir"]), vdj.fr(avec["qcourse"])))
    a_lire("S100 : la ligne qui recule de Π (R156, 3) n'est pas rejouée (D n'est pas libre) ; la symétrie avec R126 : test unitaire du code")


# ---------------------------------------------------------------------------------------- S101 (R157)

def avancee(d):
    """R137 : a = avancee_tir + (avancee_loin − avancee_tir) × borner((d − tir.distance_max) / (distance_loin − tir.distance_max))."""
    return R["gardien.avancee_tir"] + (R["gardien.avancee_loin"] - R["gardien.avancee_tir"]) * borner(
        (d - R["tir.distance_max"]) / (R["gardien.distance_loin"] - R["tir.distance_max"]), 0.0, 1.0)


def borner_surface(p):
    return (borner(p[0], 0.0, SURFACE), borner(p[1], -DEMI_LARGEUR_SURFACE, DEMI_LARGEUR_SURFACE))


def r136(b, a):
    """CibleSurLaBissectrice (LeGardienSePlace.cs), repère (profondeur ; v)."""
    pr, y = b
    d = math.hypot(pr, y)
    if pr <= a:
        return borner_surface((a * pr / d, a * y / d) if d > 0.0 else (a, 0.0))
    gy, dy = -DEMI_BUT - y, DEMI_BUT - y
    ng, nd = math.hypot(pr, gy), math.hypot(pr, dy)
    bis_p, bis_y = -pr / ng - pr / nd, gy / ng + dy / nd
    k = (a - pr) / bis_p
    return borner_surface((a, y + k * bis_y))


def r157(b, a, sans_borne=False):
    """R157 : I, pied de la bissectrice ; la cible à min(a ; |B − I|) de I vers B ; v borné aux poteaux ; surface."""
    ng = math.hypot(b[0], b[1] + DEMI_BUT)
    nd = math.hypot(b[0], b[1] - DEMI_BUT)
    vi = -DEMI_BUT + 2.0 * DEMI_BUT * ng / (ng + nd)
    i = (0.0, vi)
    l = dist(b, i)
    c = i if l == 0.0 else (i[0] + min(a, l) * (b[0] - i[0]) / l, i[1] + min(a, l) * (b[1] - i[1]) / l)
    if sans_borne:
        return c, i
    return borner_surface((c[0], borner(c[1], -DEMI_BUT, DEMI_BUT))), i


def s101():
    titre("S101 « le gardien entre ses poteaux » (R157)")
    cas = (((16.0, 0.0), None, (2.0, 0.0), (2.0, 0.0)),
           ((15.0, 15.0), None, (2.0, 2.38), (1.44, 1.83)),
           ((5.0, 20.0), None, (2.0, 8.38), (0.50, 2.57)),
           ((30.0, 30.0), "r137", (6.71, 6.88), (4.76, 3.66)))
    for b, mode, aujourd, attendu in cas:
        a = avancee(math.hypot(*b)) if mode == "r137" else R["gardien.avancee_tir"]
        if mode == "r137":
            controle("a de R137 pour (30 ; 30)", a, 6.71, TOL, 2)
        controle_point("R136 aujourd'hui, ballon %s" % ecrire(b, 0), r136(b, a), aujourd)
        controle_point("R157, ballon %s" % ecrire(b, 0), r157(b, a)[0], attendu)
    brut, i = r157((30.0, 30.0), avancee(math.hypot(30.0, 30.0)), sans_borne=True)
    controle("(30 ; 30) : v non borné", brut[1], 4.95, TOL, 2)
    _c, i5 = r157((5.0, 20.0), 2.0)
    controle("(5 ; 20) : v_I", i5[1], 0.629, 0.001, 3)
    # Test 8 et S84 « entre-poteaux » : balayage.
    bon, sur_arc = True, True
    for u in (3.0, 5.0, 8.0, 11.0, 16.0, 20.0, 25.0, 30.0, 40.0, 50.0):
        for kv in range(-60, 61):
            b = (u, kv * 0.5)
            for a in (R["gardien.avancee_tir"], avancee(math.hypot(*b))):
                c, i = r157(b, a)
                if abs(c[1]) > DEMI_BUT + 1e-12:
                    bon = False
                brut, _i = r157(b, a, sans_borne=True)
                if abs(brut[1]) <= DEMI_BUT and abs(dist(brut, i) - min(a, dist(b, i))) > 1e-9:
                    sur_arc = False
    controle_vrai("test 8 : |v| de la cible ≤ 3,66 sur tout le balayage (u de 3 à 50, v de −30 à 30)", bon)
    controle_vrai("la cible non bornée est à min(a ; |B − I|) de I", sur_arc)


# ---------------------------------------------------------------------------------------- S102 (R150)

PHOTO_PREMIERE_HAUTEUR = LONGUEUR / 8.0
PHOTO_PAS_EN_HAUTEUR = LONGUEUR / 4.0
PHOTO_PREMIER_COULOIR = LARGEUR * 4.0 / 10.0
PHOTO_PAS_EN_LARGEUR = LARGEUR / 5.0


def lire_photos(nom):
    with open(os.path.join(RACINE, "jeu", "donnees", "tactiques", nom + ".json"), encoding="utf-8") as f:
        liste = json.load(f)["reglages"]["photos"]
    return {(p["etat"], p["hauteur"], p["couloir"]): p["positions"] for p in liste}


def position_de_photo(table, etat, numero, ub, vb):
    """R21 (comme defense.py)."""
    h0 = int(borner(math.floor((ub - PHOTO_PREMIERE_HAUTEUR) / PHOTO_PAS_EN_HAUTEUR) + 1, 1, 3))
    tu = borner((ub - (PHOTO_PREMIERE_HAUTEUR + PHOTO_PAS_EN_HAUTEUR * (h0 - 1))) / PHOTO_PAS_EN_HAUTEUR, 0.0, 1.0)
    c0 = int(borner(math.floor((vb + PHOTO_PREMIER_COULOIR) / PHOTO_PAS_EN_LARGEUR) + 1, 1, 4))
    tv = borner((vb - (PHOTO_PAS_EN_LARGEUR * (c0 - 1) - PHOTO_PREMIER_COULOIR)) / PHOTO_PAS_EN_LARGEUR, 0.0, 1.0)

    def ph(h, c):
        return table[(etat, h, c)][str(numero)]
    return tuple((1 - tu) * (1 - tv) * ph(h0, c0)[i] + tu * (1 - tv) * ph(h0 + 1, c0)[i]
                 + (1 - tu) * tv * ph(h0, c0 + 1)[i] + tu * tv * ph(h0 + 1, c0 + 1)[i] for i in (0, 1))


def s102():
    titre("S102 « le bloc glisse vers où va le ballon » (R150), table base-442.json, ballon tenu par B8")
    try:
        table = lire_photos("base-442")
    except (OSError, KeyError, ValueError) as erreur:
        a_lire("S102 : table illisible (%s)" % erreur)
        return
    champ = list(range(2, 12))
    pos, vit = au_pas({8: deplace((50.0, -15.0), (50.0, 15.0), 1, 61)}, 31)
    controle_point("B8 au pas 31", pos[8], (50.0, 0.0))
    controle("vitesse de B8 en v au pas 31", vit[8][1], 5.0, 1e-9, 2)
    tau = R["decision.periode"] * DT
    b_etoile = (pos[8][0] + vit[8][0] * tau, pos[8][1] + vit[8][1] * tau)
    controle_point("B*", b_etoile, (50.0, 2.5))
    # La table est-elle symétrique ? Pour chaque (hauteur, couloir), l'ensemble des places de champ, v changé de signe,
    # est celui du couloir miroir (6 − couloir).
    symetrique = True
    for (etat, h, c), places in table.items():
        if etat != "sans_ballon" or (etat, h, 6 - c) not in table:
            continue
        a = sorted((round(places[str(n)][0], 9), round(places[str(n)][1], 9)) for n in champ)
        b = sorted((round(table[(etat, h, 6 - c)][str(n)][0], 9), round(-table[(etat, h, 6 - c)][str(n)][1], 9)) for n in champ)
        if a != b:
            symetrique = False
    a_lire("S102 : table « sans_ballon » symétrique : %s" % ("oui" if symetrique else "NON"))

    def v_moyen(vb):
        vs = [position_de_photo(table, "sans_ballon", n, 50.0, vb)[1] for n in champ]
        return sum(vs) / len(vs), vs
    m0, _v0 = v_moyen(0.0)
    m1, v1 = v_moyen(b_etoile[1])
    m2, _v2 = v_moyen(-b_etoile[1])
    if symetrique:
        controle("sans R150 : v moyen des places de photo (R21)", m0, 0.0, 1e-9, 4)
    else:
        reporter("S102 : sans R150, v moyen = %s (table non symétrique)" % fr(m0, 4))
    controle_vrai("constat : avec R150, le v moyen est positif", m1 > 0.0)
    controle_vrai("retour : le v moyen est opposé (à 10⁻⁹ près)", abs(m1 + m2) <= 1e-9)
    reporter("S102 : avec R150, v moyen = %s m ; par joueur : %s" % (fr(m1, 3), ", ".join("A%d %s" % (n, fr(v, 2)) for n, v in zip(champ, v1))))


# ---------------------------------------------------------------------------------------- main

def main():
    print("DÉFENSE COLLECTIVE (chantier 4, R149 à R157), pas de 0,1 s. Repère de l'équipe A, qui défend le but en u = 0.")
    if ABSENTS:
        print("Absentes de agents.json, prises à la section 4 de la spécification : " + ", ".join(ABSENTS))
    print("ligne.ecart_recul = %s m ; corps = %s m ; conduite à %s × v_max" % (fr(R["ligne.ecart_recul"], 1), fr(RAYON_CORPS, 2), fr(PART_VITESSE_CONDUITE, 2)))
    for nom in sorted(course.REGLAGES):
        controle("course.py et le fichier de réglage : %s" % nom, course.REGLAGES[nom], R[nom], 1e-9)
    s95()
    s96()
    s97()
    s98()
    s99()
    s100()
    s101()
    s102()
    print()
    print("À REPORTER (%d lignes) :" % len(A_REPORTER))
    for ligne in A_REPORTER:
        print("  " + ligne)
    print()
    print("RÉSULTAT : aucun écart" if course.ECARTS == 0 else "RÉSULTAT : %d écart(s)" % course.ECARTS)


if __name__ == "__main__":
    main()
