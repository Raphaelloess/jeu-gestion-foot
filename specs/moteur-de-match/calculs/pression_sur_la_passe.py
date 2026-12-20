#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Pressing sur la passe (chantier 1, R126 à R130, 2026-12-20) : recalcul pas par pas (0,1 s) des scènes S79 (et variantes),
S80 et `s77-il-fuit` avec R130, de specs/moteur-de-match/04-chantier-1-pressing-sur-la-passe.md.

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/pression_sur_la_passe.py

Python 3.8 ou plus, sans bibliothèque à installer. Il importe course.py (R7, R8), passeur_ligne.py (R12, R52, R57),
fermeture_des_lignes.py (réglages lus dans jeu/donnees/reglages/agents.json) et declenchement_pression.py (lot 2 :
R115 telle que codée, R124, scène S71 ; son main n'est pas lancé). Compter moins d'une minute (recherche du calage
de `laterale` : quelques centaines de petites scènes).

ÉTAT AU 2026-12-20, À LIRE : écrit par design-technique, qui n'a aucun outil pour exécuter un programme. CE PROGRAMME
N'A JAMAIS ÉTÉ LANCÉ. À lancer par le CEO ; en cas d'ÉCART ou d'erreur Python, rendre la sortie à design-technique.
Le programme fait foi sur les nombres de la spécification, sauf erreur de programme. Les nombres « écrits » qu'il
contrôle sont ceux de la spécification APRÈS la relecture du 2026-12-20 (refaits à la main par design-technique) ;
les lignes « relecture : … » montrent un défaut d'une scène telle qu'elle était écrite.

Ce qu'on doit voir :
- pour chaque scène, un tableau par pas : ballon, receveur B9, W, k_W, K*, mesure (k ; course) de chaque défenseur,
  désigné, drapeau de R127, signaux ;
- des lignes CONFORME / ÉCART, À REPORTER (valeurs que personne n'a calculées à la main) et À LIRE (lecture choisie) ;
- en dernière ligne, « RÉSULTAT : aucun écart » ou « RÉSULTAT : N écart(s) ».

Les lectures que ce programme suppose (à corriger ici si design-tactique ou le code tranchent autrement) :
- repère de l'équipe A, qui défend le but en u = 0 (G = (0 ; 0)) ; B attaque ce but ;
- la frappe est jouée au pas 1 et le ballon roule pendant ce pas : la photo du pas 2 le montre en Q_1, à la vitesse
  w_1 (R12) ; la passe attendue se lit donc dès le pas 2 ;
- le receveur B9 « libre » part au pas 2 (réaction nulle, 2.2h) vers son point d'accès de R57, variante 2.1e
  approchée : le premier point Q_k de la trajectoire que sa copie (R8, sans freinage) atteint à controle.rayon en au
  plus k pas ; il attend (freinage) si sa copie avec freinage y est avec au moins chasse.marge_attente d'avance, sinon
  il attaque. Ce point est gardé. Le contact (R58) : à la fin d'un pas, B9 à controle.rayon ou moins du segment parcouru
  par le ballon pendant ce pas ; le contrôle réussit (erreur nulle, tirage ignoré). Après le contact, B9 freine et
  s'arrête ; il est « porteur » sur la photo du pas suivant ; sa première décision est au pas du contact +
  controle.delai, et on lit les positions sur la photo de ce pas ;
- les défenseurs non désignés ne bougent pas (placement sur leur poste ; le glissement de R78 d'un membre de la ligne,
  moins de 0,2 m ici, est ignoré) ; le gardien A1 (1 ; 0) figé ne compte que pour R102 (exclu, comme dans le code) ;
- au pas 1, B6 est porteur : R115 (départ arrêté, porteur arrêté) peut désigner un défenseur sur lui ; s'il y en a un,
  il fait un pas vers K(B6) à l'allure 1 ;
- R126 : mesure de R115 sur R* (vitesse nulle), donc k_J = le premier entier k tel que la course départ arrêté jusqu'à
  K* tienne en k × 0,1 s ; (iii) n'est pas jouée (R119 et R123 éteintes dans S79) ;
- R127 : Σ4 compte TOUT partenaire de champ de R, passeur compris ; les angles sont comparés borne comprise ;
- en vol, cible du désigné K* ; allure 1 s'il presse ; s'il cadre, R124 (w_P = 0, R* est à l'arrêt) si elle est
  allumée, sinon 1. Après la réception : « presser » vise le porteur s'il est couvert ou dernier (R102), sinon K ;
  « cadrer » vise K ; R124 joue sur les deux si elle est allumée (comme le code) ; aucune désignation de période n'est
  rejouée (le désigné de rang 1 la garde) ;
- R57 « chasseur » : contrôlé seulement par l'estimation départ arrêté (réaction 0,7 s, filtre « avant le receveur ») ;
  R104 et R105 (anticipation) ne sont pas rejouées : à lire sur le moteur (aucun motif `anticipation` au pas 1).

Tranché d'après le moteur réel (tech-moteur-ia, 2026-12-20, au moment du code ; les scènes de jeu/donnees/situations/
suivent ces calages) :
- S79 : A7 est posté en (40,5 ; 1) et non en (42 ; 1,5). Avec (42 ; 1,5), le programme et le moteur disent la même chose :
  A7 perd la sortie au profit de A4 en cours de vol, parce que le test « à temps » le mesure départ arrêté alors qu'il
  court. Ce calage est gardé sous le nom « en-retard » : c'est un défaut connu de R126, signalé à design-tactique ;
- `retrait` : la passe est en diagonale, de (42 ; −9) vers (52 ; 0), A7 en (47,5 ; 0,5), A4 en (44 ; −1). Avec la passe
  dans l'axe, K* est sur le trajet du ballon : sur le moteur, A7 coupe la passe (R57) au lieu de presser le receveur ;
- `laterale` : « au point de cadrage » se lit à 0,5 m près à la première décision (le moteur : 0,42 m sans R124,
  0,27 m avec), et non « posé » : aucun calage de la grille ne pose A7 dans la fenêtre de deux pas ;
- S80 : A3 est désigné au pas 6 (à la première période, quand le porteur entre dans son rayon de sortie), pas au pas 1 ;
  le plafond de R124 se lit au premier pas à 2 m ou moins de la cible APRÈS la désignation.

Limites, dites telles quelles : les variantes `-engage` (R128) ne sont pas rejouées (la retouche (3) de R115 n'est pas
dans declenchement_pression.py ; le constat « toutes les 5 pas » est une mesure du moteur) ; le test (9) de R129 est un
test du code, pas une scène.
"""

import math
import os
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, ICI)
import course  # noqa: E402
import passeur_ligne as pl  # noqa: E402
import fermeture_des_lignes as L1  # noqa: E402
import declenchement_pression as DP  # noqa: E402  (main non lancé ; remplit les sept valeurs du lot 2 si absentes)

R = L1.R
DT = course.DT
fr = course.fr
borner = course.borner
controle = course.controle
controle_vrai = course.controle_vrai
dist = L1.dist
vers = L1.vers
ecrire = L1.ecrire
G = (0.0, 0.0)
LONGUEUR, LARGEUR = 105.0, 68.0

# Valeurs de départ de la section 3 du chantier 1 (elles entreront dans agents.json avec le code).
DEPART = {"declenchement.demi_angle": 45.0, "declenchement.rayon_soutien": 10.0, "designation.marge_maintien": 1.0}
ABSENTS = [nom for nom in DEPART if nom not in R]
for _nom in ABSENTS:
    R[_nom] = DEPART[_nom]
A_REPORTER = []


def reporter(texte):
    A_REPORTER.append(texte)
    print("  À REPORTER  " + texte)


def a_lire(texte):
    print("  À LIRE      " + texte)


def titre(texte):
    print()
    print(texte)


def s(cran):
    return (cran - 3) / 2.0


def rayon_de_sortie(cran):
    return R["defense.rayon_sortie"] * (1.0 + s(cran) * R["defense.part_sortie"])


def duree(x):
    return pl.duree_de_course(x)


def unitaire(a, b):
    d = dist(a, b)
    return ((b[0] - a[0]) / d, (b[1] - a[1]) / d)


def scal(a, b):
    return a[0] * b[0] + a[1] * b[1]


def plafond_pas(t):
    return int(math.ceil(t / DT - 1e-9))


def k_de(pos, point):
    """R115 sur un point fixe (R* à vitesse nulle) : (k, course)."""
    k, _m, d = DP.mesure(pos, point, (0.0, 0.0), lambda pt: pt)
    return k, d


def point_de_cadrage(p):
    """K (R120 éteinte) : à defense.distance_cadrage de p vers G, ou G."""
    return vers(p, G, R["defense.distance_cadrage"])


# ---------------------------------------------------------------------------------------- le ballon et W

def trajectoire_depuis(d, w0):
    """TrajectoirePrevue avec w0 donné (« TrajectoireDepuis(d, w0) ») : (points (t, s) de fin de pas, t d'arrivée, s d'arrivée)."""
    points, cumul, w, t = [], 0.0, w0, 0.0
    for _ in range(10000):
        dd, apres, a = pl.pas_de_roulement(w)
        if cumul + dd >= d:
            v = math.sqrt(max(0.0, w * w - 2.0 * a * (d - cumul)))
            return points, t + (w - v) / a, d
        cumul, w, t = cumul + dd, apres, t + DT
        if w <= 0.0:
            return points, t, cumul
        points.append((t, cumul))
    raise RuntimeError("trajectoire sans fin")


def passe_attendue(ballon, w, e, d_point, receveur):
    """La passe attendue lue sur la photo : W, k_W (pas depuis la photo), l'abscisse de W ; R départ arrêté, sans réaction."""
    if not w > 0.0:
        return None
    d = scal((d_point[0] - ballon[0], d_point[1] - ballon[1]), e)
    if d <= 0.0:
        d = float("inf")
    points, t_arr, s_arr = trajectoire_depuis(d, w)
    for t, sq in points:
        q = (ballon[0] + sq * e[0], ballon[1] + sq * e[1])
        if duree(max(0.0, dist(receveur, q) - R["controle.rayon"])) <= t:
            return {"W": q, "kW": int(round(t / DT)), "sW": sq, "e": e, "arrivee": False}
    q = (ballon[0] + s_arr * e[0], ballon[1] + s_arr * e[1])
    return {"W": q, "kW": plafond_pas(t_arr), "sW": s_arr, "e": e, "arrivee": True}


# ---------------------------------------------------------------------------------------- R57 du receveur (approchée)

def n_course(pos, vit, q, freinage, nmax):
    """Nombre de pas d'une copie (R8) pour être à controle.rayon de q, ou None au-delà de nmax."""
    j = course.Joueur(*L1.jr(pos))
    j.vx, j.vy = vit[0], -vit[1]
    cible = L1.jr(q)
    for n in range(0, nmax + 1):
        if math.hypot(j.x - cible[0], j.y - cible[1]) <= R["controle.rayon"] + 1e-9:
            return n
        course.pas_nouveau(j, cible, 1.0, LONGUEUR, LARGEUR, sans_freinage=not freinage)
    return None


def point_d_acces(pos, vit, ballon, w, e, d_point):
    d = scal((d_point[0] - ballon[0], d_point[1] - ballon[1]), e)
    if d <= 0.0:
        d = float("inf")
    points, t_arr, s_arr = trajectoire_depuis(d, w)
    marge = R.get("chasse.marge_attente", 0.1)
    for t, sq in points:
        k = int(round(t / DT))
        q = (ballon[0] + sq * e[0], ballon[1] + sq * e[1])
        n_att = n_course(pos, vit, q, False, k)
        if n_att is not None and n_att <= k:
            n_w = n_course(pos, vit, q, True, 300)
            attend = n_w is not None and (k - n_w) * DT >= marge - 1e-9
            return q, k, attend
    q = (ballon[0] + s_arr * e[0], ballon[1] + s_arr * e[1])
    return q, plafond_pas(t_arr), True


def chasseurs_r57(passeur, d_point, receveur, defenseurs):
    """Estimation départ arrêté : les défenseurs qui auraient un point d'accès avant celui du receveur (filtre de R57)."""
    points, _arr, _w0 = pl.trajectoire(passeur, d_point)
    s_r = None
    for t, q in points:
        if duree(max(0.0, dist(receveur, q) - R["controle.rayon"])) <= t:
            s_r = dist(passeur, q)
            break
    trouves = []
    for n, a in sorted(defenseurs.items()):
        for t, q in points:
            if s_r is not None and not dist(passeur, q) < s_r:
                break
            if R["anticipation.reaction_moyenne"] + duree(max(0.0, dist(a, q) - R["controle.rayon"])) <= t:
                trouves.append((n, t, q))
                break
    return trouves


# ---------------------------------------------------------------------------------------- R130

def w_fuite(j, p, vp):
    d = dist(p, j)
    if d == 0.0:
        return 0.0
    return max(0.0, (vp[0] * (p[0] - j[0]) + vp[1] * (p[1] - j[1])) / d)


def allure_approche(d, w_p, m):
    ad = R["approche.distance"]
    if not ad > 0.0:
        return 1.0
    return borner(d / ad + w_p / m, R["approche.allure_min"], 1.0)


# ---------------------------------------------------------------------------------------- S79 : la scène, pas par pas

def scene79(**changements):
    sc = {"nom": "S79", "passeur": (55.0, 0.0), "D": (40.0, 0.0), "B9": (40.0, 0.0), "soutiens": {10: (45.0, -8.0)},
          "A": {4: (39.5, 0.5), 7: (40.5, 1.0)}, "effort": 3, "regles": frozenset(["r126", "r127"]), "duree": 40,
          "depart_b9": 2}
    for cle, valeur in changements.items():
        sc[cle] = frozenset(valeur) if cle == "regles" else valeur
    return sc


def couvert_ou_dernier(pos_a, d, p):
    """R102 (a) ou (b) : un partenaire de champ côté but à retard.distance_couverture ou moins du porteur, ou aucun devant."""
    devant = [q for n, q in pos_a.items() if n != d and q[0] < p[0]]
    if not devant:
        return True
    return any(dist(q, p) <= R["retard.distance_couverture"] for q in devant)


def jouer79(sc, bavard=False):
    regles = sc["regles"]
    r126, r127 = "r126" in regles, "r127" in regles
    dc, delai = R["defense.distance_cadrage"], int(R["controle.delai"])
    rayon = rayon_de_sortie(sc["effort"])
    da, rs = R["declenchement.demi_angle"], R["declenchement.rayon_soutien"]
    marge_maintien = R["designation.marge_maintien"] if "r129" in regles else 0.0
    vmax = course.vitesse_maximale(course.Joueur(0.0, 0.0))
    A = {n: course.Joueur(*L1.jr(q)) for n, q in sc["A"].items()}
    b9 = course.Joueur(*L1.jr(sc["B9"]))
    e0 = unitaire(sc["passeur"], sc["D"])
    w = pl.vitesse_de_frappe(dist(sc["passeur"], sc["D"]))
    res = {"w0": w, "lignes": [], "designes": [], "changements": 0, "passages": [], "recu": None, "pas1": None,
           "premiere": None, "flags": [], "option_finale": None}
    ballon = sc["passeur"]

    def pos_a():
        return {n: L1.uv(j.x, j.y) for n, j in A.items()}

    # Pas 1 : B6 porteur, frappe ; R115 sur B6 (porteur arrêté) ; le ballon roule un pas.
    pa1 = pos_a()
    choix = []
    for n, q in sorted(pa1.items()):
        k, dd = k_de(q, point_de_cadrage(sc["passeur"]))
        rang = 1 if (k is not None and dd <= rayon) else (2 if dist(q, sc["passeur"]) <= rayon else 0)
        if rang:
            choix.append((rang, k if rang == 1 else 0, dd if rang == 1 else dist(q, sc["passeur"]), n))
    if choix:
        n1 = min(choix)[3]
        res["pas1"] = n1
        course.pas_nouveau(A[n1], L1.jr(point_de_cadrage(sc["passeur"])), 1.0, LONGUEUR, LARGEUR)
    dd, apres, _a = pl.pas_de_roulement(w)
    ballon, w = (ballon[0] + dd * e0[0], ballon[1] + dd * e0[1]), apres

    designe = drapeau = None
    acces = None
    recu = None
    for k in range(2, sc["duree"] + 1):
        pa = pos_a()
        p9 = L1.uv(b9.x, b9.y)
        v9 = (b9.vx, -b9.vy)
        if recu is not None and k == recu + delai:
            proche = min(dist(q, p9) for q in pa.values())
            res["premiere"] = {"pas": k, "positions": pa, "B9": p9, "proche": proche, "designe": designe,
                               "couvert": designe is not None and couvert_ou_dernier(pa, designe, p9),
                               "cible": res["lignes"][-1]["cible"] if res["lignes"] else None}
            break
        cibles = {n: (q, 0.7) for n, q in pa.items()}
        ligne = {"k": k, "ballon": ballon, "B9": p9, "W": None, "kW": None, "K": None, "mes": {}, "designe": None,
                 "drapeau": None, "sig": None, "cible": None}
        partenaires = [sc["passeur"]] + list(sc["soutiens"].values())
        if recu is None:
            pe = passe_attendue(ballon, w, e0, sc["D"], p9)
            if pe is None:
                break
            if acces is None and k >= sc["depart_b9"]:
                acces = point_d_acces(p9, v9, ballon, w, e0, sc["D"])
                res["acces"] = acces
            W, kW = pe["W"], pe["kW"]
            K = point_de_cadrage(W)
            ligne.update({"W": W, "kW": kW, "K": K})
            mes = {}
            for n, q in sorted(pa.items()):
                kj, dj = k_de(q, K)
                lim = rayon + (marge_maintien if n == designe else 0.0)
                mes[n] = {"k": kj, "d": dj, "pos": q, "temps": kj is not None and kj <= kW + delai,
                          "portee": dj is not None and dj <= lim}
                mes[n]["retenu"] = mes[n]["temps"] and mes[n]["portee"]
            ligne["mes"] = mes

            def sig_de(n):
                s1 = mes[n]["k"] is not None and mes[n]["k"] <= kW
                s2 = DP.angle_entre(e0, (G[0] - W[0], G[1] - W[1])) <= da and scal(v9, e0) <= 0.0
                s3 = DP.angle_entre(e0, (W[0] - G[0], W[1] - G[1])) <= da
                s4 = all(dist(q, W) > rs for q in partenaires)
                return {"Σ1": s1, "Σ2": s2, "Σ3": s3, "Σ4": s4}

            if r126:
                garder = designe is not None and (mes[designe]["retenu"] or not any(
                    mes[n]["retenu"] for n in mes if n != designe))
                if not garder:
                    exclu = designe
                    ret = [n for n in mes if mes[n]["retenu"] and n != exclu]
                    nouveau = None
                    if ret:
                        g1 = [n for n in ret if mes[n]["pos"][0] <= W[0] + R["compensation.marge"]]
                        if g1:
                            nouveau = min(g1, key=lambda n: (-mes[n]["pos"][0], mes[n]["k"], n))
                        else:
                            nouveau = min(ret, key=lambda n: (mes[n]["k"], mes[n]["d"], n))
                    if nouveau is not None:
                        if designe is not None and nouveau != designe:
                            res["changements"] += 1
                        designe = nouveau
                        sg = sig_de(designe)
                        drapeau = ("presse" if any(sg.values()) else "ferme") if r127 else "ferme"
                        res["designes"].append((k, designe, drapeau, dict(sg)))
                if designe is not None:
                    sg = sig_de(designe)
                    ligne["sig"] = sg
                    if r127 and drapeau == "ferme" and any(sg.values()):
                        drapeau = "presse"
                        res["passages"].append((k, [x for x in sg if sg[x]]))
                    dpos = pa[designe]
                    allure = 1.0
                    if drapeau == "ferme" and "r124" in regles:
                        allure = allure_approche(dist(dpos, K), 0.0, vmax)
                    cibles[designe] = (K, allure)
                    ligne["cible"] = K
        else:
            # Après la réception : B9 porteur, même désigné, même drapeau ; Σ4 sur P.
            if designe is not None:
                if r127 and drapeau == "ferme" and all(dist(q, p9) > rs for q in partenaires):
                    drapeau = "presse"
                    res["passages"].append((k, ["Σ4 (sur P)"]))
                dpos = pa[designe]
                if drapeau == "presse" and couvert_ou_dernier(pa, designe, p9):
                    cible, motif = p9, "pressing"
                else:
                    cible, motif = point_de_cadrage(p9), "cadrage"
                allure = 1.0
                if "r124" in regles:
                    wp = w_fuite(dpos, p9, v9) if "r130" in regles else math.hypot(v9[0], v9[1])
                    allure = allure_approche(dist(dpos, cible), wp, vmax)
                cibles[designe] = (cible, allure)
                ligne["cible"] = cible
        ligne["designe"], ligne["drapeau"] = designe, drapeau
        res["lignes"].append(ligne)
        res["flags"].append((k, designe, drapeau))
        # Les déplacements du pas.
        for n, j in A.items():
            c, allure = cibles[n]
            course.pas_nouveau(j, L1.jr(c), allure, LONGUEUR, LARGEUR)
        if recu is None and acces is not None:
            course.pas_nouveau(b9, L1.jr(acces[0]), 1.0, LONGUEUR, LARGEUR, sans_freinage=not acces[2])
        elif recu is not None:
            course.pas_nouveau(b9, L1.jr(res["arret_b9"]), 1.0, LONGUEUR, LARGEUR)
        if recu is None:
            dd, apres, _a = pl.pas_de_roulement(w)
            nouveau = (ballon[0] + dd * e0[0], ballon[1] + dd * e0[1])
            p9n = L1.uv(b9.x, b9.y)
            if pl.dseg(p9n, ballon, nouveau) <= R["controle.rayon"]:
                recu = k
                res["recu"] = k
                res["arret_b9"] = p9n
                res["W_contact"] = ballon
            ballon, w = nouveau, apres
    res["drapeau_final"] = drapeau
    res["designe_final"] = designe
    if bavard:
        dire79(res)
    return res


def dire79(res):
    print("    vitesse de frappe %s m/s ; B9 : point d'accès %s au pas %s depuis la photo du pas 2, il %s"
          % (fr(res["w0"], 3), ecrire(res["acces"][0]) if res.get("acces") else "—",
             res["acces"][1] if res.get("acces") else "—",
             ("attend" if res["acces"][2] else "attaque") if res.get("acces") else "—"))
    if res["pas1"] is not None:
        print("    pas 1 : A%d sort sur B6 (R115)" % res["pas1"])
    print("     pas | ballon          | B9              | W               | k_W | K*              | mesures (k ; course) "
          "| désigné, drapeau, signaux")
    for li in res["lignes"]:
        mes = " ".join("A%d %s;%s%s" % (n, m["k"], fr(m["d"], 2), "*" if m["retenu"] else "")
                       for n, m in sorted(li["mes"].items())) or "(reçu)"
        sig = "" if not li["sig"] else " ".join(x for x in li["sig"] if li["sig"][x])
        print("    %4d | %15s | %15s | %15s | %3s | %15s | %s | %s %s %s" % (
            li["k"], ecrire(li["ballon"]), ecrire(li["B9"]), ecrire(li["W"]) if li["W"] else "—",
            li["kW"] if li["kW"] is not None else "—", ecrire(li["K"]) if li["K"] else "—", mes,
            "A%d" % li["designe"] if li["designe"] else "personne", li["drapeau"] or "", sig))
    print("    contact au pas %s ; changements de désigné en vol : %d ; passages « ferme » → « presse » : %s"
          % (res["recu"], res["changements"], res["passages"] or "aucun"))
    if res["premiere"]:
        pr = res["premiere"]
        print("    première décision de B9 (photo du pas %d) : B9 %s ; %s ; adversaire le plus proche à %s m"
              % (pr["pas"], ecrire(pr["B9"]), " ; ".join("A%d %s" % (n, ecrire(q)) for n, q in sorted(pr["positions"].items())),
                 fr(pr["proche"], 2)))


def designe_au_pas(res, k):
    for kk, d, _f in res["flags"]:
        if kk == k:
            return d
    return None


def vol(res):
    return [li for li in res["lignes"] if li["W"] is not None]


# ---------------------------------------------------------------------------------------- S79 et variantes

def s79():
    titre("S79 « passe de 15 m dans l'axe » (R126, R127) : B6 (55 ; 0) passe vers (40 ; 0), B9 libre en (40 ; 0), B10 figé "
          "(45 ; −8) ; A4 (39,5 ; 0,5), A7 (40,5 ; 1) (calage tranché d'après le moteur ; (42 ; 1,5) : voir « en-retard »).")
    sc = scene79()
    res = jouer79(sc, bavard=True)
    controle("vitesse de frappe (« environ 13,7 » écrit)", res["w0"], 13.68, 0.05, 2)
    chas = chasseurs_r57(sc["passeur"], sc["D"], sc["B9"], sc["A"])
    controle_vrai("relecture : aucun défenseur n'a de point d'accès de R57 avant B9 (estimation départ arrêté)%s"
                  % ("" if not chas else " ; trouvés : " + ", ".join("A%d à %s s" % (n, fr(t, 1)) for n, t, _q in chas)),
                  not chas)
    controle_vrai("pas 1 : personne ne sort sur B6", res["pas1"] is None)
    l2 = res["lignes"][0]
    controle("W au pas 2, u", l2["W"][0], 42.3, 0.15, 2)
    controle("W au pas 2, v", l2["W"][1], 0.0, 1e-9, 2)
    controle("k_W au pas 2", l2["kW"], 10)
    controle("K* au pas 2, u", l2["K"][0], 40.3, 0.15, 2)
    controle("A4 : course jusqu'à K*", l2["mes"][4]["d"], 0.95, 0.1, 2)
    controle("A4 : k", l2["mes"][4]["k"], 7)
    controle("A7 : course jusqu'à K*", l2["mes"][7]["d"], 1.02, 0.1, 2)
    controle("A7 : k", l2["mes"][7]["k"], 8)
    controle("B10 à W au pas 2 (« 8,4 » écrit)", dist((45.0, -8.0), l2["W"]), 8.44, 0.1, 2)
    controle_vrai("A4 et A7 à temps (k ≤ k_W + 2) et à portée au pas 2", l2["mes"][4]["retenu"] and l2["mes"][7]["retenu"])
    controle_vrai("dès le pas 2, A7 est désigné (le plus haut), alors que A4 arrive le premier",
                  designe_au_pas(res, 2) == 7 and l2["mes"][4]["k"] < l2["mes"][7]["k"])
    controle_vrai("Σ2 vrai au pas 2 (et Σ1 : A7 arrive avant le ballon), drapeau « presse »",
                  l2["sig"] is not None and l2["sig"]["Σ2"] and l2["sig"]["Σ1"] and l2["drapeau"] == "presse")
    controle_vrai("A7 reste désigné pendant tout le vol (compteur (d) = 0)", res["changements"] == 0
                  and all(li["designe"] == 7 for li in vol(res)))
    ws = [li["W"][0] for li in vol(res)]
    controle_vrai("W bouge pendant le vol (de u = %s à u = %s)" % (fr(ws[0], 2), fr(ws[-1], 2)), max(ws) - min(ws) > 0.05)
    controle_vrai("le ballon est reçu par B9 pendant la scène", res["recu"] is not None)
    pr = res["premiere"]
    if pr:
        controle_vrai("à la première décision de B9, A7 est couvert (A4 côté but à 8 m ou moins) : R80 peut jouer", pr["couvert"])
        reporter("S79 : contact au pas %s ; première décision au pas %d ; A7 à %s m de B9, adversaire le plus proche à %s m "
                 "(compteur (c))" % (res["recu"], pr["pas"], fr(dist(pr["positions"][7], pr["B9"]), 2), fr(pr["proche"], 2)))
    reporter("S79 : W par pas (u) : %s ; k_W : %s" % (", ".join(fr(x, 2) for x in ws), ", ".join(str(li["kW"]) for li in vol(res))))

    if res.get("acces"):
        a_lire("B9 %s au pas 2 selon l'approximation de 2.1e : à comparer à la trame du moteur (motif `reception`)"
               % ("attend" if res["acces"][2] else "attaque"))

    print("  Variante « en-retard » : le calage écrit par la spécification, A7 (42 ; 1,5). DÉFAUT CONNU de R126.")
    er = jouer79(scene79(A={4: (39.5, 0.5), 7: (42.0, 1.5)}))
    le = er["lignes"][0]
    controle("en-retard, A7 : course jusqu'à K*", le["mes"][7]["d"], 2.26, 0.1, 2)
    controle("en-retard, A7 : k (à temps : limite k_W + 2 = 12)", le["mes"][7]["k"], 11)
    controle_vrai("en-retard : A7 désigné au pas 2, Σ2 seul, drapeau « presse »", designe_au_pas(er, 2) == 7
                  and le["sig"] is not None and le["sig"]["Σ2"] and not le["sig"]["Σ1"] and le["drapeau"] == "presse")
    controle_vrai("en-retard : A7 perd la sortie en vol au profit de A4 (un changement ; le moteur : au pas 5)",
                  er["changements"] == 1 and vol(er)[-1]["designe"] == 4)

    print("  Variante « sans-regle » (R126 et R127 éteintes) :")
    sr = jouer79(scene79(regles=()))
    controle_vrai("sans-regle : personne n'est désigné pendant le vol", all(li["designe"] is None for li in vol(sr)))
    if sr["recu"] is not None:
        p = sr["arret_b9"]
        lig = [li for li in sr["lignes"] if li["k"] == sr["recu"]]
        v9 = (0.0, 0.0)
        pa = {n: q for n, q in sc["A"].items()}
        choix = []
        for n, q in sorted(pa.items()):
            kk, _m, dd = DP.mesure(q, p, v9, point_de_cadrage)
            rang = 1 if (kk is not None and dd <= rayon_de_sortie(3)) else (2 if dist(q, p) <= rayon_de_sortie(3) else 0)
            if rang:
                choix.append((rang, kk if rang == 1 else 0, dd, n))
        premier = min(choix)[3] if choix else None
        a_lire("sans-regle : R115 à la réception mesurée porteur ARRÊTÉ en %s (sa vitesse à la réception n'est pas prolongée ici)" % ecrire(p))
        a_lire("sans-regle : à la réception, estimation porteur arrêté et défenseurs à leur poste : %s sortirait (choix : %s). "
               "Le moteur fait sortir A7 au pas 12 : B9 bouge encore à la réception. « Probablement A4 » était écrit, sans être un constat."
               % ("A%d" % premier if premier else "personne", ", ".join("A%d rang %d k %s" % (n, r, kk) for r, kk, _d, n in sorted(choix))))
        del lig

    print("  Variante « loin » : A7 (47 ; 6), A4 (34 ; 0).")
    for nom, effort in (("loin", 3), ("loin-cran-5", 5)):
        lo = jouer79(scene79(A={4: (34.0, 0.0), 7: (47.0, 6.0)}, effort=effort))
        l2 = lo["lignes"][0]
        controle_vrai("%s : personne n'est désigné en vol (k A4 %s, A7 %s, limite %s ; rayon %s m)"
                      % (nom, l2["mes"][4]["k"], l2["mes"][7]["k"], l2["kW"] + 2, fr(rayon_de_sortie(effort), 1)),
                      all(li["designe"] is None for li in vol(lo)))

    print("  Variante « retrait » TELLE QU'ÉCRITE : B6 (40 ; 0) passe vers (52 ; 0) ; B9 libre en (52 ; 0) ; A7 (49 ; 2) ; "
          "A4 (39,5 ; 0,5) et B10 (45 ; −8) gardés (la scène ne les nomme pas).")
    base_retrait = dict(passeur=(40.0, 0.0), D=(52.0, 0.0), B9=(52.0, 0.0))
    ecrite = jouer79(scene79(A={4: (39.5, 0.5), 7: (49.0, 2.0)}, **base_retrait), bavard=True)
    l2 = ecrite["lignes"][0]
    controle_vrai("relecture : telle qu'écrite, A7 n'est pas à temps au pas 2 (k %s > k_W + 2 = %s) et personne n'est "
                  "désigné au pas 2" % (l2["mes"][7]["k"], l2["kW"] + 2), not l2["mes"][7]["temps"] and designe_au_pas(ecrite, 2) is None)
    print("  Variante « retrait » PROPOSÉE : A7 en (47,5 ; 1,5).")
    prop = jouer79(scene79(A={4: (39.5, 0.5), 7: (47.5, 1.5)}, **base_retrait), bavard=True)
    l2 = prop["lignes"][0]
    chas = chasseurs_r57(base_retrait["passeur"], base_retrait["D"], base_retrait["B9"], {7: (47.5, 1.5)})
    controle_vrai("retrait proposée : A7 n'est pas chasseur de R57 (estimation)", not chas)
    controle_vrai("retrait proposée : A7 désigné au pas 2, Σ3 vrai, drapeau « presse »", designe_au_pas(prop, 2) == 7
                  and l2["sig"] is not None and l2["sig"]["Σ3"] and l2["drapeau"] == "presse")
    reporter("S79 retrait proposée : W au pas 2 %s, k_W %s, K* %s, A7 k %s (course %s m)"
             % (ecrire(l2["W"]), l2["kW"], ecrire(l2["K"]), l2["mes"][7]["k"], fr(l2["mes"][7]["d"], 2)))
    # Le moteur (2026-12-20) : la passe dans l'axe traverse K*. A7, qui y court, touche le ballon (R58) : il coupe la passe.
    ecart_axe = distance_a_la_droite(l2["K"], base_retrait["passeur"], base_retrait["D"])
    controle_vrai("retrait proposée : K* est à %s m du trajet du ballon, moins que controle.rayon (%s m) : sur le moteur, "
                  "A7 coupe la passe au pas 8 ; la scène ne montre pas « A7 presse le receveur »"
                  % (fr(ecart_axe, 2), fr(R["controle.rayon"], 1)), ecart_axe < R["controle.rayon"])
    print("  Variante « retrait » RETENUE d'après le moteur : B6 (42 ; −9) passe vers (52 ; 0), B9 libre en (52 ; 0), "
          "A7 (47,5 ; 0,5), A4 (44 ; −1), B10 (45 ; −8).")
    base_ret = dict(passeur=(42.0, -9.0), D=(52.0, 0.0), B9=(52.0, 0.0))
    ret = jouer79(scene79(A={4: (44.0, -1.0), 7: (47.5, 0.5)}, **base_ret), bavard=True)
    l2 = ret["lignes"][0]
    controle("retrait retenue : W au pas 2, u", l2["W"][0], 50.41, 0.05, 2)
    controle("retrait retenue : W au pas 2, v", l2["W"][1], -1.43, 0.05, 2)
    controle("retrait retenue : k_W au pas 2", l2["kW"], 9)
    controle("retrait retenue : A7, course jusqu'à K*", l2["mes"][7]["d"], 2.06, 0.05, 2)
    controle("retrait retenue : A7, k (limite k_W + 2 = 11)", l2["mes"][7]["k"], 11)
    controle_vrai("retrait retenue : A4 n'est pas à temps (k %s)" % l2["mes"][4]["k"], not l2["mes"][4]["temps"])
    controle_vrai("retrait retenue : A7 désigné au pas 2, Σ3 seul vrai, drapeau « presse »", designe_au_pas(ret, 2) == 7
                  and l2["sig"] is not None and l2["sig"]["Σ3"] and not (l2["sig"]["Σ1"] or l2["sig"]["Σ2"] or l2["sig"]["Σ4"])
                  and l2["drapeau"] == "presse")
    controle_vrai("retrait retenue : A7 reste désigné pendant tout le vol", ret["changements"] == 0
                  and all(li["designe"] == 7 for li in vol(ret)))
    ecart_diag = distance_a_la_droite(l2["K"], base_ret["passeur"], base_ret["D"])
    controle_vrai("retrait retenue : K* est à %s m du trajet du ballon, plus que controle.rayon : A7 ne coupe pas la passe"
                  % fr(ecart_diag, 2), ecart_diag > R["controle.rayon"])
    pr = ret["premiere"]
    if pr:
        controle_vrai("retrait retenue : à la première décision de B9, A7 est couvert par A4 (motif `pressing` sur le moteur)", pr["couvert"])
        reporter("S79 retrait retenue : contact au pas %s ; A7 à %s m de B9 à la première décision (le moteur : 1,59 m)"
                 % (ret["recu"], fr(dist(pr["positions"][7], pr["B9"]), 2)))

    laterale()


def distance_a_la_droite(q, a, b):
    """La distance du point q à la droite (a, b)."""
    ux, uy = unitaire(a, b)
    return abs((q[0] - a[0]) * uy - (q[1] - a[1]) * ux)


def laterale():
    base = dict(passeur=(43.0, 16.0), D=(43.0, 2.0), B9=(43.0, 2.0))
    print("  Variante « laterale » TELLE QU'ÉCRITE : B6 (43 ; 16) passe vers (43 ; 2), B9 libre en (43 ; 2), B10 (45 ; −8) ; "
          "A4 (39,5 ; 0,5) ; A7 calé en (39,5 ; 5,5) (calage proposé, voir plus bas).")
    ecr = jouer79(scene79(A={4: (39.5, 0.5), 7: (39.5, 5.5)}, **base), bavard=True)
    l2 = ecr["lignes"][0]
    controle_vrai("relecture : avec B10 en (45 ; −8), B10 est à %s m de W (> 10) : Σ4 est vrai, A7 PRESSE (« cadre » écrit)"
                  % fr(dist((45.0, -8.0), l2["W"]), 2), l2["sig"] is not None and l2["sig"]["Σ4"])
    print("  Variante « laterale » PROPOSÉE : B10 figé en (45 ; 0). Recherche du calage de A7 (grille de 0,5 m).")
    trouves = []
    for iu in range(0, 13):
        for iv in range(0, 15):
            a7 = (37.0 + 0.5 * iu, 1.0 + 0.5 * iv)
            if abs(a7[0] - 43.0) < 1.5 or dist(a7, (43.0, 2.0)) < 2.0:
                continue
            ok = True
            for regles in (("r126", "r127"), ("r126", "r127", "r124")):
                r = jouer79(scene79(A={4: (39.5, 0.5), 7: a7}, soutiens={10: (45.0, 0.0)}, regles=regles, **base))
                if not bon_calage(r):
                    ok = False
                    break
            if ok:
                trouves.append(a7)
    reporter("S79 laterale : calages de A7 qui montrent « cadre » sans signal, pas posé avant le contact et à 0,5 m ou "
             "moins de son point de cadrage à la première décision, avec et sans R124 : %s" % (", ".join(ecrire(q, 1) for q in trouves[:12]) or "AUCUN"))
    controle_vrai("laterale proposée : le calage écrit (39,5 ; 5,5) convient", (39.5, 5.5) in trouves)
    for regles, nom in ((("r126", "r127"), "sans R124"), (("r126", "r127", "r124"), "avec R124")):
        r = jouer79(scene79(A={4: (39.5, 0.5), 7: (39.5, 5.5)}, soutiens={10: (45.0, 0.0)}, regles=regles, **base), bavard=True)
        if r["premiere"]:
            reporter("S79 laterale proposée, %s : contact au pas %s, A7 à %s m de B9 et à %s m de son point de cadrage à la "
                     "première décision (tacle.distance %s m)"
                     % (nom, r["recu"], fr(dist(r["premiere"]["positions"][7], r["premiere"]["B9"]), 2),
                        fr(dist(r["premiere"]["positions"][7], point_de_cadrage(r["premiere"]["B9"])), 2), fr(R["tacle.distance"], 1)))
    iso = jouer79(scene79(A={4: (39.5, 0.5), 7: (39.5, 5.5)}, soutiens={}, **base))
    l2 = iso["lignes"][0]
    controle_vrai("isolee (laterale proposée sans B10) : Σ4 vrai, A7 presse", designe_au_pas(iso, 2) == 7
                  and l2["sig"] is not None and l2["sig"]["Σ4"] and l2["drapeau"] == "presse")


def bon_calage(r):
    """laterale : A7 désigné au pas 2 sans signal, drapeau « ferme » jusqu'à la première décision, pas posé sur sa cible
    avant le contact (sinon Σ1 deviendrait vrai), au point de cadrage à la première décision à 0,5 m près, et à plus de
    tacle.distance de B9 à ce moment. (Tranché d'après le moteur le 2026-12-20 : la tolérance était de 0,25 m, et aucun
    calage de la grille ne la tenait avec et sans R124 ; le moteur donne 0,42 m sans R124 et 0,27 m avec.)"""
    if r["recu"] is None or r["premiere"] is None or designe_au_pas(r, 2) != 7:
        return False
    if any(d != 7 or f != "ferme" for _k, d, f in r["flags"]):
        return False
    pr = r["premiere"]
    k_pose = None
    for li in r["lignes"]:
        if li["cible"] is None:
            continue
        nxt = [x for x in r["lignes"] if x["k"] == li["k"] + 1]
        pos = nxt[0]["mes"][7]["pos"] if (nxt and nxt[0]["mes"]) else None
        if pos is not None and dist(pos, li["cible"]) <= 0.05:
            k_pose = li["k"]
            break
    # « au point de cadrage » à la décision : à 0,5 m près (B9 finit de freiner après le contact, K bouge encore un peu,
    # et avec R124 le désigné finit son approche à petite allure).
    pose_finale = dist(pr["positions"][7], point_de_cadrage(pr["B9"])) <= 0.5
    pose_avant_contact = k_pose is not None and k_pose < r["recu"]
    return pose_finale and not pose_avant_contact and dist(pr["positions"][7], pr["B9"]) > R["tacle.distance"]


# ---------------------------------------------------------------------------------------- R130 dans le code du lot 2

_ALLURE_LOT2 = DP.allure_r124


def _allure_avec_r130(sc, d, w_p, m):
    """R130 : w_P remplacé par w_fuite (sortant J et porteur P lus dans le pas de declenchement_pression.jouer)."""
    if sc.get("fuite_seule"):
        appelant = sys._getframe(1).f_locals
        w_p = w_fuite(appelant["reel"][appelant["n"]], appelant["p"], appelant["vp"])
    return _ALLURE_LOT2(sc, d, w_p, m)


DP.allure_r124 = _allure_avec_r130


def s80():
    titre("S80 « le porteur vient vers le sortant » (R124, R130) : A3 seul en (28 ; 0) ; B8 conduit de (40 ; 0) à (31 ; 0), "
          "3 m/s, pas 1 à 31.")
    vmax = 7.0
    controle("R124 seule, plafond à 2 m, porteur à 3 m/s", allure_approche(2.0, 3.0, vmax) * vmax, 5.33, 0.006, 2)
    controle("R130, w_fuite = 0, plafond à 2 m", allure_approche(2.0, 0.0, vmax) * vmax, 2.33, 0.006, 2)
    controle("test (10) : porteur latéral, w_fuite", w_fuite((28.0, 0.0), (35.0, 0.0), (0.0, 3.0)), 0.0, 1e-12, 3)
    controle("test (10) : fuite dans l'axe, w_fuite = |V_P|", w_fuite((28.0, 0.0), (35.0, 0.0), (3.0, 0.0)), 3.0, 1e-12, 3)
    sc = DP.scene(8, {8: DP.deplace((40.0, 0.0), (31.0, 0.0), 1, 31)}, {3: (28.0, 0.0)}, 40, regles={"r124"}, ligne=(3,))
    plafond_124 = None
    for nom, scn in (("R124 seule", sc), ("R124 et R130", DP.variante(sc, fuite_seule=True))):
        res = DP.jouer(scn)
        # Tranché d'après le moteur (2026-12-20) : au pas 1 le porteur est à 12 m, hors du rayon de sortie (8 m) ; A3 est
        # désigné à la première période où le porteur y entre, au pas 6. Le plafond se lit après cette désignation.
        pas_designe = next((d[0] for d in res["designations"] if d[1] == 3), None)
        controle_vrai("%s : A3 désigné au pas 6, à la première période (%s)" % (nom, DP.dire_designations(res)), pas_designe == 6)
        lig = DP.suivi(res, scn, 3)
        a2 = next((x for x in lig if pas_designe is not None and x[0] > pas_designe and x[3] <= 2.0 + 1e-9), None)
        if a2 is None:
            controle_vrai("%s : A3 arrive à 2 m de sa cible" % nom, False)
            continue
        reporter("S80 %s : option %s ; premier pas à 2 m ou moins de sa cible : pas %d (%s m), plafond %s m/s, vitesse %s m/s"
                 % (nom, res["options"][0][2] if res["options"] else "—", a2[0], fr(a2[3], 2), fr(a2[5], 2), fr(a2[1], 2)))
        if nom == "R124 seule":
            plafond_124 = a2[5]
        elif plafond_124 is not None:
            controle_vrai("R130 : plafond plus bas que R124 seule au premier pas à 2 m (%s < %s)" % (fr(a2[5], 2), fr(plafond_124, 2)),
                          a2[5] < plafond_124)

    print("  Variante « il-fuit » : s77-il-fuit proposée (sans A6) avec R130.")
    fuite = DP.deplace((35.0, 0.0), (45.0, 0.0), 11, 36)
    a_sans6 = {n: q for n, q in DP.LIGNE_S71.items() if n != 6}
    sc_p = DP.scene(8, {8: fuite}, a_sans6, 40, regles={"r124"}, ligne=(2, 3, 4, 5))
    sans, avec = DP.jouer(sc_p), DP.jouer(DP.variante(sc_p, fuite_seule=True))
    lp = DP.suivi(avec, sc_p, 3)
    controle_vrai("il-fuit avec R130 : A3 désigné à toutes les désignations", all(n == 3 for n in DP.designes(avec)))
    controle_vrai("il-fuit avec R130 : de 12 à 36, la distance au porteur ne dépasse jamais celle du pas 12 (A3 ne décroche pas)",
                  max(x[2] for x in lp[11:36]) <= lp[11][2] + 1e-9)
    reporter("il-fuit : distance de A3 au porteur au pas 36 : %s m avec R130, %s m sans ; trames identiques : %s"
             % (fr(lp[35][2], 2), fr(DP.suivi(sans, sc_p, 3)[35][2], 2), "oui" if DP.memes_trames(sans, avec) else "non"))


def main():
    print("PRESSING SUR LA PASSE (R126 à R130, 2026-12-20), pas de 0,1 s. Repère de l'équipe A, qui défend le but en u = 0.")
    if ABSENTS:
        print("Valeurs absentes de agents.json, prises au tableau de la section 3 : " + ", ".join(sorted(ABSENTS)))
    for nom, ici in (("passe.vitesse_max", pl.VITESSE_MAX_PASSE), ("passe.vitesse_arrivee", pl.ARRIVEE),
                     ("ballon.roulement_base", pl.BASE), ("ballon.roulement_par_vitesse", pl.PAR_VITESSE), ("ballon.air", pl.AIR),
                     ("controle.rayon", pl.RAYON), ("anticipation.reaction_moyenne", pl.REACTION)):
        controle("passeur_ligne.py et le fichier de réglage : %s" % nom, ici, R[nom], 1e-9)
    controle("controle.delai", int(R["controle.delai"]), 2)
    controle("compensation.marge", R["compensation.marge"], 1.0, 1e-9, 1)
    s79()
    s80()
    print()
    print("VALEURS À REPORTER dans la spécification (section 4 et relecture) :")
    for ligne in A_REPORTER:
        print("  - " + ligne)
    print()
    print("RÉSULTAT : aucun écart" if course.ECARTS == 0 else "RÉSULTAT : %d écart(s)" % course.ECARTS)


if __name__ == "__main__":
    main()
