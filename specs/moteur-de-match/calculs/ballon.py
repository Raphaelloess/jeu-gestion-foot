#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Le ballon naturel (mission du 2026-12-11) : calcul pas par pas (0,1 s) de ce que changent, dans
specs/moteur-de-match/01-etapes-1-2.md, les règles R12 (ralentissement du ballon qui roule), R52 (vitesse de
frappe d'une passe au sol), R91 (ballon mort qui continue sa course), R92 (filet), R93 (ballon rapporté par le
tireur), R94 (renvoi du gardien après un but) et R95 (engagement).

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/ballon.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise la course pas par pas de course.py (R8).

Ce que fait ce programme :
1. il compare l'ancien ralentissement (1,5 m/s² constant) et le nouveau (base + part × vitesse + air × vitesse²)
   et contrôle le nouveau contre les repères de recherche/statistiques/02-physique-du-ballon.md ;
2. il calcule la vitesse de frappe d'une passe au sol (R52, par dichotomie) pour deux vitesses d'arrivée, 12 et 9 m/s ;
3. il recalcule les situations touchées : S02, S03, S11, exemple 1, S22, S23, S24, S25, S27 ;
4. il chiffre la durée d'une remise en jeu (ballon rapporté) et celle d'un engagement après un but.

Ce qu'on doit voir à la fin : « RÉSULTAT : aucun écart », puis le bloc « VALEURS À REPORTER ». Les contrôles
CONFORME / ÉCART portent sur deux choses seulement : le programme retrouve les valeurs de l'ancienne règle déjà
mesurées sur le moteur (preuve qu'il calcule comme lui), et la nouvelle règle tombe dans les repères réels.
Les valeurs nouvelles ne sont comparées à rien : ce sont elles qu'il faut reporter dans la spécification.

ÉTAT AU 2026-12-11, À LIRE : écrit par design-technique, qui n'a aucun outil pour exécuter un programme.
IL N'A JAMAIS ÉTÉ LANCÉ. Les nombres de la spécification marqués « estimation à la main » sont provisoires
tant que ce programme n'a pas tourné. En cas de désaccord, le programme fait foi.

Limites de ce calcul, dites telles quelles :
- S24 : la position de B6 au pas du ballon mort est celle du journal de l'ancienne règle (pas 7) ; avec la
  nouvelle règle le ballon sort un pas plus tard. Les pas de remise affichés sont donc justes à deux pas près.
- S22 : seul le premier point d'accès de R57 est cherché ; la course de B6 n'est pas rejouée.
- S25, S27 : le gardien provisoire est pris à l'arrêt à sa place au pas du ballon mort.
Le journal du moteur, une fois le code écrit, fait foi sur ces trois points.

Repère : celui du journal (origine au centre, x = u − 52,5 ; y = −v pour l'équipe A, de sens +1).
"""

import math
import sys

import course

DT = 0.1

# ---------------------------------------------------------------------------------------- réglages

ANCIEN_FROTTEMENT = 1.5            # ballon.frottement, retiré
BASE = 0.4                         # ballon.roulement_base, m/s²            (nouveau)
PAR_VITESSE = 0.17                 # ballon.roulement_par_vitesse, 1/s      (nouveau)
AIR = 0.009                        # ballon.air, 1/m                        (nouveau)
GRAVITE, REBOND, CONSERVATION, REBONDS_MAX = 9.81, 0.5, 0.6, 2
VITESSE_MAX_PASSE = 25.0           # passe.vitesse_max
ARRIVEE_AVANT = 12.0               # passe.vitesse_arrivee, valeur d'avant
ARRIVEE = 9.0                      # passe.vitesse_arrivee, valeur proposée
RAYON = 1.0                        # controle.rayon
HAUTEUR_PIED = 1.0                 # ballon.hauteur_pied
MARGE = 6.0                        # hors_terrain.marge                     (nouveau)
PROFONDEUR = 2.0                   # hors_terrain.profondeur_filet          (nouveau)
ALLURE = 0.6                       # remise.allure
DELAI = 50                         # remise.delai
REACTION_MOYENNE = 0.7             # anticipation.reaction_moyenne (tâche 2.2e ; remplace anticipation.reaction_max = 0,6)
REACTION_ECART = 0.1               # anticipation.reaction_ecart   (tâche 2.2e)


def reaction(anticipation):
    """R57, tâche 2.2e : reaction_moyenne + reaction_ecart × (1 − 2 × anticipation / 100)."""
    return REACTION_MOYENNE + REACTION_ECART * (1.0 - 2.0 * anticipation / 100.0)
LONGUEUR, LARGEUR = 105.0, 68.0
GRAND_L, GRAND_l = LONGUEUR + 2 * MARGE, LARGEUR + 2 * MARGE   # ce que le tireur d'une remise peut parcourir (R9)

fr = course.fr


def jr(u, v):
    """Du repère de l'équipe A (u ; v) au repère du journal (x ; y)."""
    return (u - 52.5, -v)


def distance(a, b):
    return math.hypot(a[0] - b[0], a[1] - b[1])


# ---------------------------------------------------------------------------------------- R12 : le ballon qui roule

def ralentissement(w, modele):
    if modele == "ancien":
        return ANCIEN_FROTTEMENT
    return BASE + PAR_VITESSE * w + AIR * w * w


def pas_de_roulement(w, modele, duree=DT):
    """R12, un pas (ou un reste de pas). Rend (distance parcourue, vitesse après, ralentissement du pas)."""
    a = ralentissement(w, modele)
    baisse = a * duree
    if baisse >= w * (1.0 - 1e-9):       # marge de calcul, comme dans R8 : une égalité ne dépend pas du dernier chiffre
        return w * w / (2.0 * a), 0.0, a
    apres = w - baisse
    return duree * (w + apres) / 2.0, apres, a


def roulement(w0, modele):
    """Rend les lignes (pas, distance depuis le départ, vitesse), jusqu'à l'arrêt."""
    lignes = [(0, 0.0, w0)]
    d, w, k = 0.0, w0, 0
    while w > 0.0 and k < 5000:
        k += 1
        dist, w, _a = pas_de_roulement(w, modele)
        d += dist
        lignes.append((k, d, w))
    return lignes


def a_la_distance(d, w0, modele):
    """Vitesse du ballon quand il a parcouru d, et temps mis. (0, None) s'il s'arrête avant."""
    cumul, w, t = 0.0, w0, 0.0
    for _ in range(5000):
        if w <= 0.0:
            return 0.0, None
        dist, apres, a = pas_de_roulement(w, modele)
        if cumul + dist >= d:
            v = math.sqrt(max(0.0, w * w - 2.0 * a * (d - cumul)))
            return v, t + (w - v) / a
        cumul, w, t = cumul + dist, apres, t + DT
    return 0.0, None


# ---------------------------------------------------------------------------------------- R52 : la vitesse de frappe

def vitesse_de_frappe(d, modele, arrivee):
    """R52, sans l'erreur de force."""
    if modele == "ancien":
        return min(VITESSE_MAX_PASSE, math.sqrt(arrivee * arrivee + 2.0 * ANCIEN_FROTTEMENT * d))
    if arrivee >= VITESSE_MAX_PASSE:
        return VITESSE_MAX_PASSE
    v, _t = a_la_distance(d, VITESSE_MAX_PASSE, modele)
    if v <= arrivee:
        return VITESSE_MAX_PASSE
    bas, haut = arrivee, VITESSE_MAX_PASSE
    for _ in range(30):
        milieu = (bas + haut) / 2.0
        v, _t = a_la_distance(d, milieu, modele)
        if v < arrivee:
            bas = milieu
        else:
            haut = milieu
    return haut


# ---------------------------------------------------------------------------------------- ballon en l'air, obstacle

def avancer_ballon(e, modele):
    """
    Un pas d'un ballon le long d'une droite (R13, R14, R12), avec un obstacle à la distance e["s_max"] (R91, R92).
    e : s (distance le long de la droite), vs (vitesse horizontale), h, vz, retombees, bute, s_max, h_max.
    """
    reste, tour = DT, 0
    while tour <= REBONDS_MAX + 2 and reste > 0.0:
        tour += 1
        if e["h"] > 0.0 or e["vz"] != 0.0:
            a_la_fin = e["h"] + e["vz"] * reste - GRAVITE * reste * reste / 2.0
            if a_la_fin > 0.0:
                e["s"] += e["vs"] * reste
                e["h"] = a_la_fin
                e["vz"] -= GRAVITE * reste
                break
            duree = course.borner((e["vz"] + math.sqrt(e["vz"] * e["vz"] + 2.0 * GRAVITE * max(e["h"], 0.0))) / GRAVITE, 0.0, reste)
            arrivee = e["vz"] - GRAVITE * duree
            e["s"] += e["vs"] * duree
            e["h"] = 0.0
            e["retombees"] += 1
            e["vs"] *= CONSERVATION
            e["vz"] = max(0.0, -REBOND * arrivee) if (e["retombees"] <= REBONDS_MAX and not e["bute"]) else 0.0
            reste -= duree
        else:
            if e["vs"] <= 0.0:
                break
            dist, apres, _a = pas_de_roulement(e["vs"], modele, reste)
            e["s"] += dist
            e["vs"] = apres
            break
    if e["h_max"] is not None and e["h"] > e["h_max"]:
        e["h"], e["vz"] = e["h_max"], 0.0
    if e["s"] >= e["s_max"]:
        e["s"], e["vs"], e["bute"] = e["s_max"], 0.0, True
        if e["h"] <= 0.0:
            e["vz"] = 0.0


def distance_a_la_limite(depart, ux, uy, limite):
    """Distance, le long de la droite, du départ au bord du rectangle limite = (xmin, xmax, ymin, ymax)."""
    xmin, xmax, ymin, ymax = limite
    meilleur = float("inf")
    if ux > 0.0:
        meilleur = min(meilleur, (xmax - depart[0]) / ux)
    if ux < 0.0:
        meilleur = min(meilleur, (xmin - depart[0]) / ux)
    if uy > 0.0:
        meilleur = min(meilleur, (ymax - depart[1]) / uy)
    if uy < 0.0:
        meilleur = min(meilleur, (ymin - depart[1]) / uy)
    return meilleur


BARRIERE = (-LONGUEUR / 2 - MARGE, LONGUEUR / 2 + MARGE, -LARGEUR / 2 - MARGE, LARGEUR / 2 + MARGE)


def dans_le_terrain(p):
    return abs(p[0]) <= LONGUEUR / 2 and abs(p[1]) <= LARGEUR / 2


def passe_au_sol(depart, vers, v0, limite, modele="nouveau", pas=600):
    """Ballon lancé au sol. Rend (positions (x, y, h) par pas, vitesses par pas, pas de la sortie du terrain ou None)."""
    sol = distance(depart, vers)
    ux, uy = (vers[0] - depart[0]) / sol, (vers[1] - depart[1]) / sol
    e = {"s": 0.0, "vs": v0, "h": 0.0, "vz": 0.0, "retombees": REBONDS_MAX + 1, "bute": False,
         "s_max": distance_a_la_limite(depart, ux, uy, limite), "h_max": None}
    positions, vitesses, sortie = [(depart[0], depart[1], 0.0)], [v0], None
    for k in range(1, pas + 1):
        avancer_ballon(e, modele)
        p = (depart[0] + ux * e["s"], depart[1] + uy * e["s"], e["h"])
        positions.append(p)
        vitesses.append(e["vs"])
        if sortie is None and not dans_le_terrain(p):
            sortie = k
    return positions, vitesses, sortie


def tir(depart, vise, h_vise, vitesse, limite, h_max=None, modele="nouveau", pas=400):
    """
    R54 jusqu'à la ligne de but (droite, vitesse constante), puis R91 ou R92 : au pas qui suit le franchissement,
    le ballon est un ballon en l'air ordinaire. Rend (positions (x, y, h) par pas, pas du franchissement).
    """
    sol = distance(depart, vise)
    ux, uy = (vise[0] - depart[0]) / sol, (vise[1] - depart[1]) / sol
    elevation = math.atan2(h_vise, sol)
    vs, vz = vitesse * math.cos(elevation), vitesse * math.sin(elevation)
    positions = [(depart[0], depart[1], 0.0)]
    k = 0
    while True:
        k += 1
        s = vs * DT * k
        if s >= sol:
            break
        positions.append((depart[0] + ux * s, depart[1] + uy * s, s * math.tan(elevation)))
    franchit = k
    e = {"s": s, "vs": vs, "h": s * math.tan(elevation), "vz": vz, "retombees": 0, "bute": False,
         "s_max": distance_a_la_limite(depart, ux, uy, limite), "h_max": h_max}
    if e["s"] >= e["s_max"]:
        e["s"], e["vs"], e["bute"] = e["s_max"], 0.0, True
    positions.append((depart[0] + ux * e["s"], depart[1] + uy * e["s"], e["h"]))
    for _ in range(pas):
        avancer_ballon(e, modele)
        positions.append((depart[0] + ux * e["s"], depart[1] + uy * e["s"], e["h"]))
    return positions, franchit


def pas_d_immobilite(positions):
    """Premier pas à partir duquel le ballon ne bouge plus."""
    dernier = positions[-1]
    k = len(positions) - 1
    while k > 0 and positions[k - 1] == dernier:
        k -= 1
    return k


# ---------------------------------------------------------------------------------------- R93 : le ballon rapporté

def rapporter(j, ballon_apres, lieu, allure=ALLURE, pas_max=3000):
    """
    Le tireur va au ballon, le ramasse à RAYON ou moins, le porte au lieu de la remise et s'y pose.
    ballon_apres(k) : position (x, y, h) du ballon k pas après le ballon mort.
    Rend (pas du ramassage, pas de la pose), comptés depuis le ballon mort.
    """
    porte, ramassage = False, None
    for k in range(1, pas_max + 1):
        if porte:
            cible = lieu
        else:
            b = ballon_apres(k - 1)
            cible = (b[0], b[1])
        course.pas_nouveau(j, cible, allure, GRAND_L, GRAND_l)
        if not porte:
            b = ballon_apres(k)
            if distance((j.x, j.y), b) <= RAYON and b[2] <= HAUTEUR_PIED:
                porte, ramassage = True, k
        if porte and j.x == lieu[0] and j.y == lieu[1]:
            return ramassage, k
    raise RuntimeError("Le tireur n'a jamais été posé sur le lieu de la remise %s (ramassage au pas %s) : le calcul est à relire." % (lieu, ramassage))


def suite(positions, pas_du_ballon_mort):
    return lambda k: positions[min(pas_du_ballon_mort + k, len(positions) - 1)]


def retour_dans_son_camp(u_depart, vitesse=50, allure=ALLURE, u_cible=40.0):
    """Nombre de pas pour qu'un joueur à l'arrêt en u_depart (son repère) repasse la ligne médiane (u ≤ 52,5)."""
    j = course.Joueur(u_depart - 52.5, 0.0, vitesse=vitesse)
    for k in range(1, 3000):
        course.pas_nouveau(j, (u_cible - 52.5, 0.0), allure, LONGUEUR, LARGEUR)
        if j.x <= 0.0:
            return k
    return None


# ---------------------------------------------------------------------------------------- R57 : premier point d'accès

def temps_d_acces(joueur, point, reaction, a=4.0, m=7.0):
    x = max(0.0, distance(joueur, point) - RAYON)
    if x <= m * m / (2.0 * a):
        return reaction + math.sqrt(2.0 * x / a)
    return reaction + m / a + (x - m * m / (2.0 * a)) / m


def point_d_acces(u_depart, v0, joueur, reaction, modele, d_max):
    """Premier point de la trajectoire (un par pas) où le joueur arrive avant le ballon. Rend (pas, u, vitesse) ou None."""
    for k, d, w in roulement(v0, modele)[1:]:
        if d > d_max:
            return None
        if temps_d_acces(joueur, (u_depart + d, 0.0), reaction) <= k * DT + 1e-12:
            return k, u_depart + d, w
    return None


def fourchette(n, p, seuil=0.02):
    """Les nombres de ratés sur n graines qu'on attend, en écartant de chaque côté ce qui arrive moins de 2 fois sur 100."""
    loi = [math.comb(n, k) * p ** k * (1.0 - p) ** (n - k) for k in range(n + 1)]
    bas, cumul = 0, 0.0
    for k in range(n + 1):
        cumul += loi[k]
        if cumul > seuil:
            bas = k
            break
    haut, cumul = n, 0.0
    for k in range(n, -1, -1):
        cumul += loi[k]
        if cumul > seuil:
            haut = k
            break
    return bas, haut


def reussite_controle_d_avant(vitesse_ballon, pression, interception):
    """R59 d'avant la tâche 2.2g (retirée le 2026-12-13) : gardée pour les contrôles « ancienne règle »."""
    p = 0.95 - 0.02 * max(0.0, vitesse_ballon - 14.0) - 0.15 * pression - (0.25 if interception else 0.0)
    return course.borner(p, 0.05, 0.95)


def reussite_controle(vitesse_ballon, pression, interception):
    """
    R59, tâche 2.2g (sous R59, « Le contrôle raté devient un geste ») : ballon au sol, joueur prêt (posé après sa
    réaction : surprise 0, que le ballon vienne d'un adversaire ou non), « controle » 50. Mêmes valeurs que
    controle_rate.py : base 0,005 ; hausse de vitesse 0,25 par m/s au-dessus de 14 ; hausse de pression 2.
    Le paramètre « interception » ne pèse plus : le malus de 0,25 est retiré.
    """
    rate = 0.005 * (1.0 + 0.25 * max(0.0, vitesse_ballon - 14.0)) * (1.0 + 2.0 * pression)
    return 1.0 - min(0.95, rate)


# ---------------------------------------------------------------------------------------- S03

def s03(modele):
    e = {"s": 0.0, "vs": 15.0, "h": 0.0, "vz": 9.81, "retombees": 0, "bute": False, "s_max": float("inf"), "h_max": None}
    arret = None
    for k in range(1, 301):
        avancer_ballon(e, modele)
        if arret is None and e["vs"] == 0.0 and e["h"] == 0.0:
            arret = k
    return e["s"], arret


# ---------------------------------------------------------------------------------------- S27

def s27():
    """But, filet, gardien, renvoi vers le centre, tireur, pose. Rend un dictionnaire de pas comptés depuis le but."""
    filet = (-1e9, LONGUEUR / 2 + PROFONDEUR, -3.66, 3.66)
    positions, franchit = tir(jr(97.0, 0.0), jr(105.0, 2.66), 1.0, 23.0, filet, h_max=2.44)
    gardien = course.Joueur(50.5, 0.0, vitesse=0, acceleration=50)       # 5 m/s, 4 m/s² (R68)
    tireur = course.Joueur(17.5, -5.0)                                   # B10, en (70 ; 5)
    lieu = (0.0, 0.0)
    ballon = positions[franchit]
    etat, roule, r = "filet", None, {"franchit": franchit, "repos_filet": pas_d_immobilite(positions) - franchit,
                                     "au_filet": positions[-1]}
    for k in range(1, 3000):
        avant = (ballon[0], ballon[1])
        if etat == "filet":
            course.pas_nouveau(gardien, avant, ALLURE, GRAND_L, GRAND_l)
        cible = lieu
        if etat == "renvoi" and roule["w"] == 0.0:
            cible = avant
        course.pas_nouveau(tireur, cible, ALLURE, GRAND_L, GRAND_l)
        if etat == "gardien":                                            # le renvoi part au pas qui suit le ramassage
            d = distance(avant, lieu)
            v0 = vitesse_de_frappe(d, "nouveau", ARRIVEE)
            roule = {"x0": avant[0], "y0": avant[1], "ux": (lieu[0] - avant[0]) / d, "uy": (lieu[1] - avant[1]) / d,
                     "s": 0.0, "w": v0}
            r["renvoi"], r["renvoi_vitesse"], r["renvoi_distance"] = k, v0, d
            etat = "renvoi"
        if etat == "filet":
            ballon = positions[min(franchit + k, len(positions) - 1)]
        elif etat == "renvoi":
            dist, apres, _a = pas_de_roulement(roule["w"], "nouveau")
            roule["s"] += dist
            roule["w"] = apres
            ballon = (roule["x0"] + roule["ux"] * roule["s"], roule["y0"] + roule["uy"] * roule["s"], 0.0)
        elif etat == "porte":
            ballon = (tireur.x, tireur.y, 0.0)
        if etat == "filet" and distance((gardien.x, gardien.y), ballon) <= RAYON and ballon[2] <= HAUTEUR_PIED:
            etat, ballon = "gardien", (gardien.x, gardien.y, 0.0)
            r["gardien"] = k
        elif etat == "renvoi" and distance((tireur.x, tireur.y), ballon) <= RAYON:
            r["tireur"], r["vitesse_au_tireur"] = k, roule["w"]
            etat, ballon = "porte", (tireur.x, tireur.y, 0.0)
        if etat == "porte" and tireur.x == lieu[0] and tireur.y == lieu[1]:
            r["pose"] = k
            break
    return r, positions


# ---------------------------------------------------------------------------------------- le programme

def main():
    a_reporter = []

    def noter(texte):
        a_reporter.append(texte)

    print("LE BALLON NATUREL, pas par pas de 0,1 s.")
    print("Ralentissement au sol : %s + %s × vitesse + %s × vitesse² (m/s²) ; avant : %s m/s² constant."
          % (fr(BASE, 2), fr(PAR_VITESSE, 2), fr(AIR, 3), fr(ANCIEN_FROTTEMENT, 1)))

    # ------------------------------------------------------------------ 1. distance d'arrêt
    print()
    print("1. BALLON LANCÉ AU SOL : distance et durée jusqu'à l'arrêt")
    print("   départ (m/s) | AVANT distance (m) | AVANT durée (s) | APRÈS distance (m) | APRÈS durée (s) | ralentissement au départ (m/s²)")
    arrets = {}
    for w0 in (3.0, 5.0, 8.0, 10.0, 12.0, 15.0, 17.0, 20.0, 25.0):
        avant, apres = roulement(w0, "ancien"), roulement(w0, "nouveau")
        arrets[w0] = (apres[-1][1], apres[-1][0])
        print("   %12s | %18s | %15s | %18s | %15s | %s" % (
            fr(w0, 0), fr(avant[-1][1], 1), fr(avant[-1][0] / 10.0, 1), fr(apres[-1][1], 1), fr(apres[-1][0] / 10.0, 1),
            fr(ralentissement(w0, "nouveau"), 2)))
    print()
    print("   Le programme calcule-t-il comme le moteur (ancienne règle), et la nouvelle règle tient-elle les repères réels ?")
    s02_avant = roulement(12.0, "ancien")
    course.controle("ancienne règle, S02 : arrêt à (m)", s02_avant[-1][1], 48.0, 0.001, 2)
    course.controle("ancienne règle, S02 : arrêt au pas", s02_avant[-1][0], 80)
    course.controle("nouvelle règle, 10 m/s : repère réel 29 m (à 2 m près)", arrets[10.0][0], 29.0, 2.0, 1)
    course.controle("nouvelle règle, 15 m/s : repère réel 45 m (à 2 m près)", arrets[15.0][0], 45.0, 2.0, 1)
    course.controle("nouvelle règle, 20 m/s : repère réel 59 m (à 2 m près)", arrets[20.0][0], 59.0, 2.0, 1)
    noter("S02 : lancé à 12 m/s, le ballon s'arrête à %s m de son départ, en (%s ; 0), au pas %d (avant : 48 m, pas 80)"
          % (fr(arrets[12.0][0], 2), fr(5.0 + arrets[12.0][0], 2), arrets[12.0][1]))
    noter("Passe ratée lancée à 15 m/s (mesure du CEO) : %s m de roulement au lieu de 75" % fr(arrets[15.0][0], 1))

    print()
    print("   S02, APRÈS : pas | vitesse (m/s) | distance (m)")
    s02 = roulement(12.0, "nouveau")
    for k, d, w in s02:
        if k % 10 == 0 or k == s02[-1][0]:
            print("   %14d | %13s | %12s" % (k, fr(w), fr(d)))

    # ------------------------------------------------------------------ 2. vitesse de frappe
    print()
    print("2. PASSE AU SOL SANS ERREUR (R52) : vitesse de départ, durée, vitesse à l'arrivée")
    print("   longueur | AVANT départ | AVANT durée | APRÈS arrivée 12 : départ, durée, arrivée | APRÈS arrivée 9 : départ, durée, arrivée, moyenne")
    for d in (5.0, 10.0, 15.0, 17.0, 20.0, 25.0, 30.0, 35.0, 40.0, 50.0, 60.0):
        v_avant = vitesse_de_frappe(d, "ancien", ARRIVEE_AVANT)
        _w, t_avant = a_la_distance(d, v_avant, "ancien")
        v12 = vitesse_de_frappe(d, "nouveau", ARRIVEE_AVANT)
        w12, t12 = a_la_distance(d, v12, "nouveau")
        v9 = vitesse_de_frappe(d, "nouveau", ARRIVEE)
        w9, t9 = a_la_distance(d, v9, "nouveau")
        print("   %6s m | %12s | %11s | %14s, %5s, %7s | %14s, %5s, %7s, %7s" % (
            fr(d, 0), fr(v_avant, 2), fr(t_avant, 2) if t_avant else "—",
            fr(v12, 2), fr(t12, 2) if t12 else "—", fr(w12, 2),
            fr(v9, 2), fr(t9, 2) if t9 else "—", fr(w9, 2), fr(d / t9, 1) if t9 else "—"))
    course.controle("ancienne règle, S11 : départ d'une passe de 15 m (m/s)", vitesse_de_frappe(15.0, "ancien", 12.0), 13.75, 0.005, 2)
    course.controle("ancienne règle, exemple 1 : départ d'une passe de 17 m (m/s)", vitesse_de_frappe(17.0, "ancien", 12.0), 13.96, 0.005, 2)
    for nom, d in (("S11 (15 m)", 15.0), ("Exemple 1 (17 m)", 17.0), ("S22 (20 m)", 20.0), ("S26 (25 m)", 25.0)):
        v9 = vitesse_de_frappe(d, "nouveau", ARRIVEE)
        w9, t9 = a_la_distance(d, v9, "nouveau")
        noter("%s : départ à %s m/s, arrivée à %s m/s après %s s (pas %d)" % (nom, fr(v9, 2), fr(w9, 2), fr(t9, 2), math.ceil(t9 / DT - 1e-9)))
    longue = [d for d in range(5, 80) if vitesse_de_frappe(float(d), "nouveau", ARRIVEE) >= VITESSE_MAX_PASSE - 1e-6]
    if longue:
        noter("Passe au sol : la vitesse maximale de 25 m/s est atteinte à partir de %d m ; au-delà le ballon arrive à moins de 9 m/s" % longue[0])
    noter("Passe au sol la plus longue possible : %s m (arrêt d'un ballon lancé à 25 m/s)" % fr(arrets[25.0][0], 1))

    # ------------------------------------------------------------------ 3. situations
    print()
    print("3. SITUATIONS")

    # S03
    avant_s03, _k = s03("ancien")
    apres_s03, pas_s03 = s03("nouveau")
    course.controle("ancienne règle, S03 (a) : arrêt du ballon lobé (m)", avant_s03, 45.20, 0.005, 2)
    noter("S03 (a) : le ballon lobé s'arrête à %s m du départ, au pas %s (avant : 45,20 m) ; les hauteurs ne changent pas"
          % (fr(apres_s03, 2), pas_s03))

    # S22
    print()
    # Tâche 2.2e : B6 (anticipation 90) réagit en 0,62 s, plus en 0,06 s.
    reaction_b6 = reaction(90)
    print("   S22 : premier point d'accès de B6 (réaction %s s), passe de 20 m partie de u = 50" % fr(reaction_b6, 2))
    for nom, modele, arrivee in (("AVANT", "ancien", 12.0), ("APRÈS, arrivée 12", "nouveau", 12.0), ("APRÈS, arrivée 9", "nouveau", 9.0)):
        v0 = vitesse_de_frappe(20.0, modele, arrivee)
        for b6 in ((62.0, 2.0), (64.0, 2.0), (66.0, 2.0)):
            acces = point_d_acces(50.0, v0, b6, reaction_b6, modele, 19.0)
            if acces:
                p = reussite_controle(acces[2], 0.0, True)
                print("   %-18s B6 en (%s ; %s) : départ %s m/s ; point d'accès au pas %d, u = %s, ballon à %s m/s, chance du contrôle %s"
                      % (nom, fr(b6[0], 0), fr(b6[1], 0), fr(v0, 2), acces[0], fr(acces[1], 2), fr(acces[2], 2), fr(p, 4)))
                if modele == "nouveau" and arrivee == ARRIVEE:
                    noter("S22, B6 en (%s ; %s) : point d'accès u = %s au pas %d, ballon à %s m/s, chance du contrôle %s"
                          % (fr(b6[0], 0), fr(b6[1], 0), fr(acces[1], 2), acces[0], fr(acces[2], 2), fr(p, 4)))
            else:
                print("   %-18s B6 en (%s ; %s) : départ %s m/s ; AUCUN point d'accès : pas d'interception" % (nom, fr(b6[0], 0), fr(b6[1], 0), fr(v0, 2)))
                if modele == "nouveau" and arrivee == ARRIVEE:
                    noter("S22, B6 en (%s ; %s) : AUCUN point d'accès, la situation ne montre plus d'interception" % (fr(b6[0], 0), fr(b6[1], 0)))

    # S23
    print()
    v_avant, _t = a_la_distance(9.0, 25.0, "ancien")
    v_apres, _t = a_la_distance(9.0, 25.0, "nouveau")
    course.controle("ancienne règle, S23 : vitesse du ballon à 1 m du receveur (m/s)", v_avant, 24.45, 0.005, 2)
    course.controle("ancienne règle, S23 : fourchette basse des ratés sur 20", fourchette(20, 1.0 - reussite_controle_d_avant(v_avant, 0.75, False))[0], 3)
    course.controle("ancienne règle, S23 : fourchette haute des ratés sur 20", fourchette(20, 1.0 - reussite_controle_d_avant(v_avant, 0.75, False))[1], 12)
    p23 = reussite_controle(v_apres, 0.75, False)
    f20, f200 = fourchette(20, 1.0 - p23), fourchette(200, 1.0 - p23)
    noter("S23 : ballon à %s m/s à 1 m du receveur ; chance du contrôle %s (tâche 2.2g) ; ratés : entre %d et %d sur 20, entre %d et %d sur 200 : la situation impose son raté (avant 2.2g : 0,691 ; 2 à 11, 49 à 75)"
          % (fr(v_apres, 2), fr(p23, 4), f20[0], f20[1], f200[0], f200[1]))

    # S24
    print()
    print("   S24 : passe à 15 m/s vers la touche, puis le ballon mort continue et B6 le rapporte")
    _pos, _vit, sortie_avant = passe_au_sol(jr(50.0, 24.0), jr(50.0, 40.0), 15.0, (-1e9, 1e9, -1e9, 1e9), "ancien", 40)
    course.controle("ancienne règle, S24 : pas de la sortie", sortie_avant, 7)
    pos24, vit24, sortie24 = passe_au_sol(jr(50.0, 24.0), jr(50.0, 40.0), 15.0, BARRIERE)
    repos24 = pas_d_immobilite(pos24)
    v_ligne, _t = a_la_distance(10.0, 15.0, "nouveau")
    b6 = course.Joueur(2.34, -20.46, -0.6, -1.8)
    ramassage, pose = rapporter(b6, suite(pos24, sortie24), jr(50.0, 34.0))
    jouee = max(pose, DELAI)
    noter("S24 : le ballon sort au pas %d à %s m/s (avant : pas 7), s'arrête au pas %d en (%s ; %s), contre la limite ; "
          "B6 le ramasse %s s après la sortie, est posé sur la ligne %s s après ; remise jouée vers le pas %d (avant : pas 57), à deux pas près"
          % (sortie24, fr(v_ligne, 1), repos24, fr(pos24[-1][0] + 52.5, 1), fr(-pos24[-1][1], 1),
             fr(ramassage / 10.0, 1), fr(pose / 10.0, 1), sortie24 + jouee))

    # S25
    print()
    print("   S25 : tir à côté, le ballon continue derrière la ligne de but, le gardien le rapporte au six mètres")
    pos25, franchit25 = tir(jr(89.0, 0.0), jr(105.0, 6.0), 1.0, 23.0, BARRIERE)
    repos25 = pas_d_immobilite(pos25)
    gardien = course.Joueur(50.5, 0.0, vitesse=0, acceleration=50)
    ramassage, pose = rapporter(gardien, suite(pos25, franchit25), jr(99.5, 0.0))
    noter("S25 : le tir franchit la ligne au pas %d ; le ballon s'immobilise au pas %d en (%s ; %s) ; le gardien le ramasse %s s après la sortie "
          "et le pose au six mètres %s s après ; remise jouée vers le pas %d"
          % (franchit25, repos25, fr(pos25[-1][0] + 52.5, 1), fr(-pos25[-1][1], 1), fr(ramassage / 10.0, 1), fr(pose / 10.0, 1),
             franchit25 + max(pose, DELAI)))
    d = distance(jr(100.0, 10.0), jr(110.0, 12.0))
    v0 = vitesse_de_frappe(d, "nouveau", ARRIVEE)
    posv, _vitv, sortiev = passe_au_sol(jr(100.0, 10.0), jr(110.0, 12.0), v0, BARRIERE)
    gardien = course.Joueur(51.6, -1.8, vitesse=0, acceleration=50)
    ramassage, pose = rapporter(gardien, suite(posv, sortiev), jr(99.5, 0.0))
    noter("S25, variante : passe partie à %s m/s, sortie au pas %d, ballon immobile au pas %d en (%s ; %s) ; six mètres posé %s s après la sortie"
          % (fr(v0, 2), sortiev, pas_d_immobilite(posv), fr(posv[-1][0] + 52.5, 1), fr(-posv[-1][1], 1), fr(pose / 10.0, 1)))

    # S27
    print()
    print("   S27 : but, filet, renvoi du gardien vers le centre, engagement")
    r, pos27 = s27()
    retour_a10 = retour_dans_son_camp(97.0)
    if "pose" in r:
        engagement = max(r["pose"], DELAI, retour_a10)
        noter("S27 : but au pas %d ; le ballon s'immobilise dans le filet %d pas plus tard, en (%s ; %s) ; le gardien le ramasse %s s après le but ; "
              "renvoi de %s m parti à %s m/s ; B10 le prend %s s après le but (ballon à %s m/s) et il est posé au centre %s s après le but"
              % (r["franchit"], r["repos_filet"], fr(r["au_filet"][0] + 52.5, 2), fr(-r["au_filet"][1], 2), fr(r["gardien"] / 10.0, 1),
                 fr(r["renvoi_distance"], 1), fr(r["renvoi_vitesse"], 1), fr(r["tireur"] / 10.0, 1), fr(r["vitesse_au_tireur"], 1), fr(r["pose"] / 10.0, 1)))
        noter("S27 : A10, parti de (97 ; 0) à l'allure 0,6, repasse la ligne médiane %s s après le but ; coup d'envoi joué %s s après le but, au pas %d (avant : pas 54)"
              % (fr(retour_a10 / 10.0, 1), fr(engagement / 10.0, 1), r["franchit"] + engagement))
    else:
        course.controle_vrai("S27 : le ballon arrive au centre (étapes atteintes : %s)" % sorted(r.keys()), False)
    b10 = course.Joueur(17.5, -5.0)
    ramassage, pose = rapporter(b10, suite(pos27, r["franchit"]), (0.0, 0.0))
    noter("S27, l'autre option (pas de renvoi : B10 va chercher le ballon dans le filet et le porte au centre) : ramassé %s s après le but, posé au centre %s s après"
          % (fr(ramassage / 10.0, 1), fr(pose / 10.0, 1)))

    # ------------------------------------------------------------------ 4. durées
    print()
    print("4. TOUCHE : ballon arrêté contre la limite, 6 m derrière la ligne. Tireur à l'arrêt, 5 m à l'intérieur du terrain.")
    print("   distance du tireur le long de la ligne | ramassé après (s) | posé sur la ligne après (s) | remise jouée après (s)")
    for ecart in (0.0, 10.0, 20.0, 30.0):
        j = course.Joueur(ecart, -29.0)
        ramassage, pose = rapporter(j, lambda k: (0.0, -40.0, 0.0), (0.0, -34.0))
        print("   %38s | %17s | %27s | %s" % (fr(ecart, 0) + " m", fr(ramassage / 10.0, 1), fr(pose / 10.0, 1), fr(max(pose, DELAI) / 10.0, 1)))

    print()
    print("5. ENGAGEMENT : temps mis par un joueur à l'arrêt pour repasser la ligne médiane (secondes)")
    print("   départ, distance à sa propre ligne de but | vitesse 20, allure 0,6 | vitesse 50, allure 0,6 | vitesse 80, allure 0,6 | vitesse 50, allure 0,7 | vitesse 50, allure 1")
    for u in (60.0, 70.0, 80.0, 90.0, 100.0, 105.0):
        t = [retour_dans_son_camp(u, 20), retour_dans_son_camp(u, 50), retour_dans_son_camp(u, 80),
             retour_dans_son_camp(u, 50, 0.7), retour_dans_son_camp(u, 50, 1.0)]
        print("   %41s | %s" % (fr(u, 0) + " m", " | ".join("%22s" % fr(x / 10.0, 1) for x in t)))
    noter("Engagement : un joueur moyen (vitesse 50) qui part de la surface adverse (100 m de sa ligne) repasse la médiane en %s s à l'allure 0,6 ; "
          "le plus lent (vitesse 20), parti de la ligne de but adverse, en %s s"
          % (fr(retour_dans_son_camp(100.0, 50) / 10.0, 1), fr(retour_dans_son_camp(105.0, 20) / 10.0, 1)))

    # ------------------------------------------------------------------ fin
    print()
    if course.ECARTS == 0:
        print("RÉSULTAT : aucun écart. Le programme retrouve l'ancienne règle mesurée sur le moteur, et la nouvelle tient les repères réels.")
    else:
        print("RÉSULTAT : %d ÉCART(S). Ne rien reporter avant d'avoir compris les lignes ÉCART ci-dessus." % course.ECARTS)
    print()
    print("VALEURS À REPORTER dans specs/moteur-de-match/01-etapes-1-2.md (section « Ballon naturel : situations revues ») :")
    for ligne in a_reporter:
        print("  - " + ligne)
    return 0 if course.ECARTS == 0 else 1


if __name__ == "__main__":
    sys.exit(main())
