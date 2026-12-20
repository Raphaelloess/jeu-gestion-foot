#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Sortir ou tenir (cycle 2.6, lot 2 : R119 à R125, 2026-12-16) : recalcul des scènes S71 à S78 de
specs/moteur-de-match/03-cycle-2-6-lot-2-declenchement-de-la-pression.md, pas par pas (0,1 s), à partir des règles
écrites et de la lecture du code existant (R7 et R8 : course.py ; R115 du 15, départ arrêté, porteur prolongé :
SortirSurLePorteur.cs, AccesDepartArrete ; R37 lue au temps : passeur_ligne.py ; lot 1 : fermeture_des_lignes.py).

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/declenchement_pression.py

Python 3.8 ou plus, sans bibliothèque à installer. Il importe course.py, passeur_ligne.py et fermeture_des_lignes.py
(dont le main n'est pas lancé). Compter une à trois minutes (S75 rejoue le lot 1, lecture du passeur au centième).

ÉTAT AU 2026-12-16, À LIRE : écrit par design-technique, qui n'a aucun outil pour exécuter un programme. CE PROGRAMME
N'A JAMAIS ÉTÉ LANCÉ. À lancer par le CEO ; en cas d'ÉCART ou d'erreur Python, rendre la sortie à design-technique.
Le programme fait foi sur les nombres de la spécification, sauf erreur de programme.

Ce qu'on doit voir :
- pour chaque scène, le pas 1 (désigné, couvreur, cibles et motifs), les désignations, les positions à la fin, et pour
  S72 `cote` et S75 les notes du porteur à sa décision ;
- des lignes CONFORME / ÉCART de trois sortes :
  (a) les nombres de la section 6, tels qu'écrits ou corrigés par la relecture (« écrit ... ») ;
  (b) les constats de la section 6 (« ce qu'on voit ») ;
  (c) les affirmations de la relecture (« relecture : ... »), qui montrent un défaut d'une scène telle qu'écrite ;
- des lignes À REPORTER (valeurs que personne n'a calculées à la main) et À LIRE (lecture choisie) ;
- en dernière ligne, « RÉSULTAT : aucun écart » ou « RÉSULTAT : N écart(s) ».

Les lectures que ce programme suppose (celles que la relecture propose ; à corriger ici si design-tactique tranche
autrement) :
- repère de l'équipe A, qui défend le but en u = 0 (G = (0 ; 0)) ; B attaque ce but ; V est la carte R34 de B ;
- un joueur de B « déplacé » l'est au début du pas ; au pas du_pas il est au départ, vitesse nulle ; sa vitesse est son
  déplacement du pas d'avant (convention de fermeture_des_lignes.py et de s63.json) ;
- A1 (gardien) et, dans S72 et S73, A4 sont figés : ni candidats, ni couvreurs ; ils comptent pour le hors-jeu, pour
  R102 et comme adversaires du porteur ;
- la place visée T d'un joueur est son poste ; la ligne est imposée par la scène (S72, S73 : aucune ligne, voir la
  relecture : la situation doit l'imposer) ; u_L est le u du poste du meneur ;
- R115 telle que codée (retouche du va-et-vient éteinte) : t_J = k × 0,1 s, k le premier entier tel que la durée de
  course départ arrêté (R7 à 50 : 7 m/s, 4 m/s²) jusqu'à K(k / 10) soit ≤ k / 10 ; K(t) sur le porteur prolongé P(t),
  borné au terrain ; rang 1 : course ≤ rayon ; rang 2 : porteur dans le rayon ; choix : plus petit k, puis le désigné en
  place, puis la course, puis le numéro (rang 2 : même clé) ; désignations au pas 1, au cas (e) relu, puis tous les
  defense.periode pas ;
- R123 et R119 (proposition de la relecture, précision P1) : un membre de la ligne écarté par l'une d'elles a le rang 0
  dans le choix ET dans le test « un autre est de rang 1 » du cas (e) ; le rang du désigné EN PLACE, dans ce test, n'est
  pas filtré (il n'est pas rappelé entre deux désignations) ;
- R119 : candidats couvreurs = autres membres de la ligne, mesurés de leur position réelle à (u_L ; v de C(M_J)), durée
  de course départ arrêté comparée à k_J / 10 (≤) ;
- R120 (précision P5) : X* et le sens de la rotation sont lus sur la photo ; dans la mesure de R115, K_a(t) se calcule
  sur P(t) avec D_X* fixe (sinon la rotation autour de P(t)) ; angle_max à 0 : pas de X* ;
- R76 : notes au pas de la désignation (positions réelles) ; R102 : « presser » non couvert ni dernier vise le point de
  cadrage (K_a si R120) ; aucun tacle (« tacle » 0) ;
- ordre de la section 2 : R77, R78 pour tous, cible du désigné, R121 (ou R79), R122, R125, lot 1, cible du désigné avec
  l'allure de R124 ; autres joueurs : allure de R28 (0,7) ou 1 au-delà de placement.distance_sprint ;
- porteur (R31 à R49) : options de fermeture_des_lignes.py (lecture du passeur 2.2f corrigée le 15), plus le dribble de
  R47 (TaclerEtDribbler.cs : adversaire de champ à moins de dribble.distance, borne exclue, devant à 90° ; D à
  dribble.distance_gagnee au-delà ; p = 0,45 + 0,6 × (dribble − tacle) / 100) ; usure de la temporisation au-delà de
  30 pas de possession (obtention supposée au pas 0) ; un adversaire à 2 m « à 10⁻⁹ près » est À LA BORNE : les deux
  branches (avec et sans dribble) sont données, le moteur tranche par l'arrondi (point 11 de la relecture du lot 1).

Limites, dites telles quelles : aucune passe n'est jouée ; on s'arrête à la décision du porteur ; la zone de danger
n'est jamais atteinte (contrôlé à chaque pas) ; les tests de sens (3), (7) et (8) ne sont pas rejoués.
"""

import math
import os
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, ICI)
import course  # noqa: E402
import passeur_ligne as pl  # noqa: E402
import fermeture_des_lignes as L1  # noqa: E402  (lot 1 : menaces, ombre, R118, options du porteur ; main non lancé)

R = L1.R
DT = course.DT
fr = course.fr
borner = course.borner
controle = course.controle
controle_vrai = course.controle_vrai
dist = L1.dist
jr = L1.jr
uv = L1.uv
v_b = L1.v_b
ecrire = L1.ecrire
controle_point = L1.controle_point

G = (0.0, 0.0)
TOL = 0.006
LONGUEUR, LARGEUR = 105.0, 68.0

# Valeurs de départ du tableau de la section 4 (elles entreront dans agents.json avec le code).
DEPART = {"sortie.profondeur_ligne": 5.0, "sortie.angle_max": 45.0, "sortie.angle_interieur": 20.0,
          "sortie.demi_largeur_axe": 9.16, "approche.distance": 6.0, "approche.allure_min": 0.3,
          "ligne.intervalle_max": 10.0}
ABSENTS = [nom for nom in DEPART if nom not in R]
for _nom in ABSENTS:
    R[_nom] = DEPART[_nom]

LOT1 = frozenset(["r116", "r117", "r118"])
LOT2 = frozenset(["r119", "r120", "r121", "r122", "r123", "r124", "r125"])
TOUT = LOT1 | LOT2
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


def duree(d):
    """R57 / R115 : durée de course départ arrêté, attributs à 50 (DureeDeCourse.DepartArrete)."""
    return pl.duree_de_course(d)


def rg(sc, nom):
    return sc["reglages"].get(nom, R[nom])


def rayon_de_sortie(cran):
    return R["defense.rayon_sortie"] * (1.0 + s(cran) * R["defense.part_sortie"])


def profondeur(sc):
    """R123 : sortie.profondeur_ligne × (1 + s(effort_pressing) × defense.part_sortie)."""
    return rg(sc, "sortie.profondeur_ligne") * (1.0 + s(sc["effort"]) * R["defense.part_sortie"])


def point_de_couverture(m):
    """C(M) = M + axe.distance_couverture × (G − M) / |G − M|, ou G si M en est plus près (R101 portée hors zone)."""
    return L1.vers(m, G, R["axe.distance_couverture"])


def allure_r28():
    return L1.allure_r28()


def intervalle_max(valeurs):
    vs = sorted(valeurs)
    return max([b - a for a, b in zip(vs, vs[1:])] + [0.0])


# ---------------------------------------------------------------------------------------- R120 : l'angle de sortie

def angle_entre(a, b):
    na, nb = math.hypot(a[0], a[1]), math.hypot(b[0], b[1])
    if na == 0.0 or nb == 0.0:
        return 0.0
    return math.degrees(math.acos(borner((a[0] * b[0] + a[1] * b[1]) / (na * nb), -1.0, 1.0)))


def x_etoile(sc, p, menaces):
    """R120 : la menace de plus grand g (ordre de les_menaces) avec θ ≤ angle_max (borne comprise) et |D − P| > dc."""
    amax = rg(sc, "sortie.angle_max")
    if not amax > 0.0:
        return None
    dc = R["defense.distance_cadrage"]
    for m in menaces:
        dv = (m["D"][0] - p[0], m["D"][1] - p[1])
        if math.hypot(dv[0], dv[1]) <= dc:
            continue
        if angle_entre(dv, (G[0] - p[0], G[1] - p[1])) <= amax:
            return m
    return None


def point_tourne(pt, a):
    """P + dc × w tourné de a (radians) ; w = (G − P) / |G − P| ; G si P en est à dc ou moins."""
    dc = R["defense.distance_cadrage"]
    d_g = dist(pt, G)
    if d_g <= dc:
        return G
    w = ((G[0] - pt[0]) / d_g, (G[1] - pt[1]) / d_g)
    wt = (w[0] * math.cos(a) - w[1] * math.sin(a), w[0] * math.sin(a) + w[1] * math.cos(a))
    return (pt[0] + dc * wt[0], pt[1] + dc * wt[1])


def sens_de_rotation(sc, p):
    """0 si le porteur est dans l'axe (|v| ≤ demi_largeur_axe, borne comprise) ; sinon le sens qui rapproche v de 0."""
    if abs(p[1]) <= rg(sc, "sortie.demi_largeur_axe"):
        return 0
    a = math.radians(min(rg(sc, "sortie.angle_interieur"), 90.0))
    if not a > 0.0:
        return 0
    return 1 if abs(point_tourne(p, a)[1]) < abs(point_tourne(p, -a)[1]) else -1


def k_a(sc, pt, xs, cote):
    dc = R["defense.distance_cadrage"]
    if xs is not None:
        d = dist(xs["D"], pt)
        if d > dc:
            return (pt[0] + dc * (xs["D"][0] - pt[0]) / d, pt[1] + dc * (xs["D"][1] - pt[1]) / d)
        return L1.vers(pt, G, dc)
    if cote != 0:
        return point_tourne(pt, cote * math.radians(min(rg(sc, "sortie.angle_interieur"), 90.0)))
    return L1.vers(pt, G, dc)


def photo(sc, reel, bpos, bvit):
    p = bpos[sc["porteur"]]
    tous_a = dict(reel)
    tous_a.update(sc["figes"])
    us = sorted(q[0] for q in tous_a.values())
    u_ad = us[1] if len(us) >= 2 else 0.0
    menaces = L1.les_menaces(p, sc["porteur"], bpos, bvit, sc["gardiens_B"], u_ad)
    xs, cote = None, 0
    avec = "r120" in sc["regles"]
    if avec:
        xs = x_etoile(sc, p, menaces)
        if xs is None:
            cote = sens_de_rotation(sc, p)

    def cadrage(pt):
        return k_a(sc, pt, xs, cote) if avec else L1.vers(pt, G, R["defense.distance_cadrage"])
    return {"menaces": menaces, "xs": xs, "cote": cote, "cadrage": cadrage}


# ---------------------------------------------------------------------------------------- R115 (règle du 15) et R76

def prolonge(p, vp, t):
    return (borner(p[0] + vp[0] * t, 0.0, LONGUEUR), borner(p[1] + vp[1] * t, -LARGEUR / 2.0, LARGEUR / 2.0))


def mesure(pos, p, vp, cible_de, pas_max=3000):
    """AccesDepartArrete : (k, M, course) ; (None, None, None) si jamais atteint."""
    for k in range(pas_max + 1):
        t = k / 10.0
        point = cible_de(prolonge(p, vp, t))
        d = dist(pos, point)
        if duree(d) <= t:
            return k, point, d
    return None, None, None


def option_r76(sc, d_pos, p, bpos):
    vp = v_b(p)
    notes = {"cadrage": R["defense.cadrer_base"] + R["defense.cadrer_danger"] * vp}
    xr = None
    for n in sorted(bpos):
        if n == sc["porteur"] or n in sc["gardiens_B"]:
            continue
        if L1.dseg(d_pos, p, bpos[n]) <= R["defense.portee_coupe"]:
            if xr is None or v_b(bpos[n]) > v_b(bpos[xr]):
                xr = n
    if xr is not None:
        notes["coupe_ligne"] = R["defense.couper_base"] + R["defense.couper_valeur"] * max(0.0, v_b(bpos[xr]) - vp)
    notes["pressing"] = (R["defense.presser_base"] + R["defense.presser_curseur"] * s(sc["effort"])
                         - R["defense.presser_par_metre"] * dist(d_pos, p))
    option = "cadrage"
    for nom in ("coupe_ligne", "pressing"):
        if nom in notes and notes[nom] > notes[option]:
            option = nom
    return option, notes, (xr if option == "coupe_ligne" else None)


def couvert_ou_dernier(sc, reel, d, p):
    """R102 (a) ou (b), positions réelles, figés compris, gardien exclu."""
    autres = [q for n, q in reel.items() if n != d] + [q for n, q in sc["figes"].items() if n not in sc["gardiens_A"]]
    devant = [q for q in autres if q[0] < p[0]]
    if not devant:
        return True
    return any(dist(q, p) <= R["retard.distance_couverture"] for q in devant)


def allure_r124(sc, d, w_p, m):
    ad = rg(sc, "approche.distance")
    if not ad > 0.0:
        return 1.0
    terme = 0.0 if sc["sans_terme"] else w_p / m
    return borner(d / ad + terme, rg(sc, "approche.allure_min"), 1.0)


# ---------------------------------------------------------------------------------------- la scène, pas par pas

def fixe(p):
    return {"fixe": p}


def deplace(a, b, du, au):
    return {"depart": a, "arrivee": b, "du": du, "au": au}


def scene(porteur, b, a, duree_pas, regles=(), ligne=(), figes=None, effort=3, serrage=3, reglages=None, sans_terme=False):
    return {"porteur": porteur, "B": dict(b), "A": dict(a), "duree": duree_pas,
            "figes": dict({1: (1.0, 0.0)} if figes is None else figes), "gardiens_A": {1}, "gardiens_B": set(),
            "ligne": tuple(ligne), "meneur": (ligne[0] if ligne else None), "regles": frozenset(regles),
            "effort": effort, "serrage": serrage, "reglages": dict(reglages or {}), "sans_terme": sans_terme}


def variante(sc, **changements):
    nouveau = dict(sc)
    for cle, valeur in changements.items():
        if cle == "regles":
            valeur = frozenset(valeur)
        nouveau[cle] = valeur
    return nouveau


def jouer(sc, duree_pas=None):
    duree_pas = duree_pas or sc["duree"]
    regles = sc["regles"]
    joueurs = {n: course.Joueur(*jr(q)) for n, q in sc["A"].items()}
    dec = sorted(sc["A"])
    ligne = set(sc["ligne"]) & set(dec)
    u_l = sc["A"][sc["meneur"]][0] if sc["meneur"] is not None else None
    rayon = rayon_de_sortie(sc["effort"])
    prof = profondeur(sc)
    periode = int(R["defense.periode"])
    dc = R["defense.distance_cadrage"]
    k78 = R["marquage.part_base"] * (1.0 + s(sc["serrage"]))
    designe = option = x_coupe = derniere = None
    res = {"etats": {}, "pas": [], "trames": [], "vitesses": [], "designations": [], "toutes": [], "options": []}
    for k in range(1, duree_pas + 1):
        bpos, bvit = L1.b_au_pas(sc, k)
        reel = {n: uv(j.x, j.y) for n, j in joueurs.items()}
        res["etats"][k] = (reel, bpos, bvit)
        p = bpos[sc["porteur"]]
        vp = bvit[sc["porteur"]]
        if dist(p, G) <= R["axe.distance_danger"]:
            raise RuntimeError("pas %d : le porteur est en zone de danger, la scène sort du lot" % k)
        ctx = photo(sc, reel, bpos, bvit)
        mes = {}
        ecartes = {}

        def m_de(n):
            if n not in mes:
                mes[n] = mesure(reel[n], p, vp, ctx["cadrage"])
            return mes[n]

        def couvert(n):
            kn, m_pt, _d = m_de(n)
            c_pt = point_de_couverture(m_pt)
            pt = (u_l, c_pt[1])
            return any(duree(dist(reel[q], pt)) <= kn / 10.0 for q in dec if q in ligne and q != n)

        def rang(n, filtre=True):
            kn, m_pt, d = m_de(n)
            r = 1 if (kn is not None and d <= rayon) else (2 if dist(reel[n], p) <= rayon else 0)
            if r and filtre and n in ligne:
                if "r123" in regles and (m_pt is None or m_pt[0] - u_l > prof):
                    ecartes[n] = "profondeur"
                    return 0
                if "r119" in regles and (m_pt is None or not couvert(n)):
                    ecartes[n] = "couverture"
                    return 0
            return r

        def cle(n, en_place):
            kn, _m, d = m_de(n)
            return (kn if kn is not None else 10 ** 9, 0 if n == en_place else 1, d if d is not None else float("inf"), n)

        def choisir(en_place):
            for niveau in (1, 2):
                cands = [n for n in dec if rang(n) == niveau]
                if cands:
                    return min(cands, key=lambda n: cle(n, en_place)), niveau
            return None, None

        cause = None
        if derniere is None:
            cause = "a"
        elif designe is not None and rang(designe, False) != 1 and any(rang(n) == 1 for n in dec if n != designe):
            cause = "e"
        elif k - derniere >= periode:
            cause = "d"
        if cause is not None:
            derniere = k
            nouveau, niveau = choisir(designe)
            res["toutes"].append((k, nouveau, cause, niveau, dict(ecartes)))
            if nouveau != designe or not res["designations"]:
                res["designations"].append((k, nouveau, cause, niveau))
            designe = nouveau
            if designe is not None:
                option, notes, x_coupe = option_r76(sc, reel[designe], p, bpos)
                res["options"].append((k, designe, option, notes))
            else:
                option = x_coupe = None
        rangs = {n: (rang(n, False), rang(n)) for n in dec}

        # R77, puis R78 pour tous (comme aujourd'hui).
        t = {n: sc["A"][n] for n in dec}
        motif = {n: "placement" for n in dec}
        for n in ligne:
            if t[n][0] != u_l:
                t[n], motif[n] = (u_l, t[n][1]), "alignement"
        t0, motif_t, c = dict(t), dict(motif), dict(t)
        adversaires = {n: bpos[n] for n in bpos if n != sc["porteur"] and n not in sc["gardiens_B"]}
        x78 = {}
        for n in dec:
            if n == designe or not adversaires:
                continue
            ici = t[n]
            xn = min(sorted(adversaires), key=lambda a: dist(ici, adversaires[a]))
            if dist(ici, adversaires[xn]) > R["marquage.rayon"]:
                continue
            x78[n] = xn
            m_pt = L1.vers(adversaires[xn], G, R["marquage.distance"])
            nouveau = (ici[0] if n in ligne else ici[0] + k78 * (m_pt[0] - ici[0]), ici[1] + k78 * (m_pt[1] - ici[1]))
            if nouveau != ici:
                c[n], motif[n] = nouveau, "marquage"

        # La cible du désigné, calculée d'avance (R76, R120, R102).
        cible_d = motif_d = None
        if designe is not None:
            opt = option
            if opt == "pressing" and not couvert_ou_dernier(sc, reel, designe, p):
                opt = "cadrage"
            if opt == "cadrage":
                cible_d = ctx["cadrage"](p)
            elif opt == "coupe_ligne":
                cible_d = L1.proche_sur_segment(reel[designe], p, bpos[x_coupe], dc)
            else:
                cible_d = p
            cible_d = (borner(cible_d[0], 0.0, LONGUEUR), borner(cible_d[1], -LARGEUR / 2.0, LARGEUR / 2.0))
            motif_d = opt

        # R121 (ou R79).
        couvreur = c_pt = None
        if designe is not None:
            if "r121" in regles:
                c_pt = point_de_couverture(cible_d)
                if designe in ligne:
                    cands = [n for n in dec if n in ligne and n != designe]

                    def pt_de(n, c_pt=c_pt):
                        return (u_l, c_pt[1])
                else:
                    cands = [n for n in dec if n not in ligne and n != designe]

                    def pt_de(n, c_pt=c_pt):
                        return c_pt
                if cands:
                    couvreur = min(cands, key=lambda n: (duree(dist(reel[n], pt_de(n))), n))
                    if pt_de(couvreur) != c[couvreur]:
                        c[couvreur], motif[couvreur] = pt_de(couvreur), "couverture"
            else:
                autres = [n for n in dec if n != designe]
                if autres:
                    td = t0[designe]
                    couvreur = min(autres, key=lambda n: (dist(c[n], td), n))
                    ici, part = c[couvreur], R["defense.part_couverture"]
                    nouveau = (ici[0] if couvreur in ligne else ici[0] + part * (td[0] - ici[0]), ici[1] + part * (td[1] - ici[1]))
                    if nouveau != ici:
                        c[couvreur], motif[couvreur] = nouveau, "couverture"

        # R122 : la ligne se partage les attaquants.
        marques = {}
        if "r122" in regles and ligne:
            conc = [n for n in dec if n in ligne and n != designe and n != couvreur]
            for n in conc:
                c[n], motif[n] = t[n], motif_t[n]
            libres = list(conc)

            def d_x(xn):
                q, vq = bpos[xn], bvit[xn]
                ll = dist(q, p)
                return (q[0] + vq[0] * ll / R["passe.vitesse_estimee"], q[1] + vq[1] * ll / R["passe.vitesse_estimee"])
            a_prendre = [xn for xn in adversaires if any(dist(t[n], adversaires[xn]) <= R["marquage.rayon"] for n in conc)]
            for xn in sorted(a_prendre, key=lambda xn: (-v_b(d_x(xn)), xn)):
                cands = [n for n in libres if dist(t[n], adversaires[xn]) <= R["marquage.rayon"]]
                if not cands:
                    continue
                m_pt = L1.vers(adversaires[xn], G, R["marquage.distance"])
                n = min(cands, key=lambda n: (duree(dist(reel[n], (t[n][0], m_pt[1]))), n))
                nouveau = (t[n][0], t[n][1] + k78 * (m_pt[1] - t[n][1]))
                if nouveau != t[n]:
                    c[n], motif[n] = nouveau, "marquage"
                marques[n] = xn
                libres.remove(n)

        # R125 : la ligne se resserre derrière un de ses membres qui sort.
        v_appui = None
        if "r125" in regles and designe is not None and designe in ligne:
            v_appui = c_pt[1] if ("r121" in regles and c_pt is not None) else t0[designe][1]
            imax = rg(sc, "ligne.intervalle_max")
            membres = [n for n in dec if n in ligne and n != designe and n != couvreur]
            haut, bas = [], []
            for n in membres:
                vt = c[n][1]
                if vt > v_appui or (vt == v_appui and p[1] >= v_appui):
                    haut.append(n)
                else:
                    bas.append(n)
            for groupe, sgn in ((haut, 1.0), (bas, -1.0)):
                precedent = v_appui
                for n in sorted(groupe, key=lambda n: (abs(c[n][1] - v_appui), n)):
                    if abs(c[n][1] - precedent) > imax:
                        c[n], motif[n] = (c[n][0], precedent + sgn * imax), "resserrement"
                    precedent = c[n][1]

        # Lot 1 (R116 à R118), lecture « passeur » de R118 (décision de Raphaël).
        info_lot = {"menaces": [], "prises": {}, "fermees_118": [], "ouvertes": [], "lot": []}
        if "r116" in regles:
            lot = [n for n in dec if n not in ligne and n != designe and n != couvreur]
            info_lot["lot"] = lot
            info_lot["menaces"] = ctx["menaces"]
            prises = {}
            if "r117" in regles:
                corps = []
                if cible_d is not None:
                    corps.append(cible_d)
                if couvreur is not None:
                    corps.append(c[couvreur])
                for n in sorted(ligne):
                    if n != couvreur and n != designe:
                        corps.append(c[n])
                libres = list(lot)
                for m in ctx["menaces"]:
                    if "r118" in regles and any(L1.ferme_par(q, p, m, "passeur") for q in corps):
                        info_lot["fermees_118"].append(m["num"])
                        continue
                    cands = []
                    for n in libres:
                        o = L1.ombre(t[n], p, m["D"], sc["serrage"])
                        if o is not None:
                            cands.append((duree(dist(reel[n], o["S"])), n, o))
                    if not cands:
                        info_lot["ouvertes"].append(m["num"])
                        continue
                    cands.sort(key=lambda q: (q[0], q[1]))
                    _d, n, o = cands[0]
                    prises[n] = (m["num"], o)
                    libres.remove(n)
                    corps.append(o["S"])
            else:
                for n in lot:
                    for m in ctx["menaces"]:
                        o = L1.ombre(t[n], p, m["D"], sc["serrage"])
                        if o is not None:
                            prises[n] = (m["num"], o)
                            break
            for n in lot:
                if n in prises:
                    c[n], motif[n] = prises[n][1]["S"], "ombre"
                else:
                    c[n], motif[n] = t[n], motif_t[n]
            info_lot["prises"] = {n: prises[n][0] for n in prises}

        # Le désigné, avec l'allure de R124.
        allures = {}
        if designe is not None:
            c[designe], motif[designe] = cible_d, motif_d
        for n in dec:
            if n == designe:
                a = 1.0
                if "r124" in regles and motif_d in ("cadrage", "pressing"):
                    a = allure_r124(sc, dist(reel[n], cible_d), math.hypot(vp[0], vp[1]), course.vitesse_maximale(joueurs[n]))
            else:
                a = 1.0 if dist(reel[n], c[n]) > R["placement.distance_sprint"] else allure_r28()
            allures[n] = a
        for n, j in joueurs.items():
            course.pas_nouveau(j, jr(c[n]), allures[n], LONGUEUR, LARGEUR)
        res["pas"].append({"cibles": dict(c), "motifs": dict(motif), "T": t, "designe": designe, "couvreur": couvreur,
                           "C": c_pt, "allures": allures, "xs": ctx["xs"]["num"] if ctx["xs"] else None,
                           "cote": ctx["cote"], "lot": info_lot, "marques": marques, "x78": x78, "rangs": rangs,
                           "ecartes": dict(ecartes), "mesures": dict(mes), "appui": v_appui, "option": motif_d})
        res["trames"].append({n: uv(j.x, j.y) for n, j in joueurs.items()})
        res["vitesses"].append({n: math.hypot(j.vx, j.vy) for n, j in joueurs.items()})
    bpos, bvit = L1.b_au_pas(sc, duree_pas + 1)
    res["etats"][duree_pas + 1] = ({n: uv(j.x, j.y) for n, j in joueurs.items()}, bpos, bvit)
    return res


def pose_depuis(res, n):
    return L1.pose_depuis(res, n)


def designes(res):
    return [n for _k, n, _c, _r, _e in res["toutes"]]


def dire_designations(res):
    return " ; ".join("pas %d : %s (%s%s)" % (k, "personne" if n is None else "A%d" % n, c, "" if n is None else ", rang %d" % r)
                      for k, n, c, r in res["designations"])


def dire_le_pas(res, k):
    pas = res["pas"][k - 1]
    print("    pas %d : désigné %s, couvreur %s%s%s" % (
        k, "personne" if pas["designe"] is None else "A%d" % pas["designe"],
        "personne" if pas["couvreur"] is None else "A%d" % pas["couvreur"],
        "" if not pas["ecartes"] else ", écartés : " + ", ".join("A%d (%s)" % (n, r) for n, r in sorted(pas["ecartes"].items())),
        "" if pas["xs"] is None else ", X* = B%d" % pas["xs"]))
    for n in sorted(pas["cibles"]):
        print("      A%d vise %s, motif %s, allure %s" % (n, ecrire(pas["cibles"][n]), pas["motifs"][n], fr(pas["allures"][n], 3)))


def dire_la_fin(res):
    fin, dernier = res["trames"][-1], res["pas"][-1]
    for n in sorted(fin):
        pose = pose_depuis(res, n)
        print("    A%d au pas %d : %s, motif %s, %s" % (n, len(res["trames"]), ecrire(fin[n]), dernier["motifs"][n],
              "posé depuis le pas %d" % pose if pose else "PAS POSÉ (cible %s)" % ecrire(dernier["cibles"][n])))


def memes_trames(a, b):
    return all(ta == tb for ta, tb in zip(a["trames"], b["trames"])) and len(a["trames"]) == len(b["trames"])


# ---------------------------------------------------------------------------------------- le porteur (R31 à R49)

def option_dribble(sc, etat, dribble_porteur=50):
    """R47 : (nom, note, distance, à la borne) ou None."""
    reel, bpos, _bvit = etat
    tous = dict(reel)
    tous.update(sc["figes"])
    por = L1.p_b(bpos[sc["porteur"]])
    but = (LONGUEUR, 0.0)
    ax = (but[0] - por[0], but[1] - por[1])
    nax = math.hypot(ax[0], ax[1])
    cos_devant = math.cos(math.radians(R["dribble.angle_devant"])) - 1e-9
    meilleur = None
    for n in sorted(tous):
        if n in sc["gardiens_A"]:
            continue
        a = L1.p_b(tous[n])
        d = dist(por, a)
        if not d > 0.0:
            continue
        if ((a[0] - por[0]) * ax[0] + (a[1] - por[1]) * ax[1]) / (d * nax) < cos_devant:
            continue
        if meilleur is None or d < meilleur[1]:
            meilleur = (n, d, a)
    if meilleur is None or not meilleur[1] < R["dribble.distance"] + 1e-9:
        return None
    n, d, a = meilleur
    borne = abs(d - R["dribble.distance"]) <= 1e-9
    gagne = R["dribble.distance_gagnee"]
    point = (a[0] + (a[0] - por[0]) * gagne / d, a[1] + (a[1] - por[1]) * gagne / d)
    pd = L1.borner_p(R["dribble.reussite_base"] + R["dribble.poids_attributs"] * (dribble_porteur / 100.0 - sc.get("tacle_A", 0) / 100.0))
    note = (L1.valeur(dist(point, but)) * pd - (1.0 - pd) * L1.valeur(dist(por, (0.0, 0.0)))
            + s(3) * R["dribble.bonus_role"])
    sens = "vers l'axe" if abs(point[1]) < abs(por[1]) - 1e-9 else ("vers la touche" if abs(point[1]) > abs(por[1]) + 1e-9 else "tout droit")
    return ("dribble sur A%d (%s)" % (n, sens), note, d, borne)


def cote_de(sc, etat, nom):
    """Pour une option de conduite : « touche », « axe » ou « droit » (|v| du point visé comparé à celui du porteur)."""
    por = L1.p_b(etat[1][sc["porteur"]])
    axe = math.atan2(0.0 - por[1], LONGUEUR - por[0])
    e = math.radians(R["conduite.angle_lateral"])
    angle = {"conduite vers le but": axe, "conduite de côté (1)": axe - e, "conduite de côté (2)": axe + e}.get(nom)
    if angle is None:
        return None
    dv = por[1] + R["conduite.distance"] * math.sin(angle)
    return "touche" if abs(dv) > abs(por[1]) + 1e-9 else ("axe" if abs(dv) < abs(por[1]) - 1e-9 else "droit")


def decider(titre_d, sc, etat, pas_de_decision, dribble_porteur=50):
    options, _non, pi, lues = L1.options_du_porteur(sc, etat)
    usure = R.get("temporisation.usure", 0.0) * max(0, pas_de_decision - R.get("temporisation.delai_usure", 30)) * DT
    options = [(nom, note - usure) if nom == "temporisation" else (nom, note) for nom, note in options]
    drib = option_dribble(sc, etat, dribble_porteur)
    bruit = R["decision.bruit"] * 0.5 + R["decision.bruit_pression"] * pi * 0.5
    print("  %s (pression %s, usure de la temporisation %s, dribble du porteur %d) :" % (titre_d, fr(pi, 3), fr(usure, 4), dribble_porteur))
    for nom, note in options:
        print("      %-36s note %s" % (nom, fr(note, 4)))
    for n in sorted(lues):
        print("      ligne vers B%d : f = %s, pr = %s" % (n, fr(lues[n][0], 3), fr(lues[n][1], 3)))
    if drib:
        print("      %-36s note %s (adversaire à %s m%s)" % (drib[0], fr(drib[1], 4), fr(drib[2], 9),
              " : À LA BORNE de dribble.distance, l'arrondi décide" if drib[3] else ""))

    def meilleure(opts):
        ret = opts[0]
        for o in opts[1:]:
            if o[1] > ret[1]:
                ret = o
        sec = max((o for o in opts if o is not ret), key=lambda o: o[1])
        return ret[0], ret[1] - sec[1] > 2.0 * bruit, ret[1] - sec[1]
    sans = meilleure(options)
    avec = meilleure(options + [(drib[0], drib[1])]) if drib else None
    print("      RETENUE sans dribble : %s (écart %s, bruit maximal %s : %s)" % (sans[0], fr(sans[2], 4), fr(bruit, 4), "sûr" if sans[1] else "selon la graine"))
    if avec:
        print("      RETENUE avec dribble : %s (écart %s : %s)" % (avec[0], fr(avec[2], 4), "sûr" if avec[1] else "selon la graine"))
    possibles = [avec] if (drib and not drib[3]) else ([sans, avec] if drib else [sans])
    return {"sans": sans, "avec": avec, "borne": bool(drib and drib[3]), "possibles": possibles, "lues": lues}


def passe_vers(choix, n):
    return choix.startswith("passe") and choix.endswith("B%d" % n)


# ---------------------------------------------------------------------------------------- S71

LIGNE_S71 = {2: (28.0, 20.0), 3: (28.0, 6.0), 4: (28.0, -6.0), 5: (28.0, -20.0), 6: (42.0, 0.0)}


def s71_scene(regles, sans=(), **plus):
    a = {n: q for n, q in LIGNE_S71.items() if n not in sans}
    return scene(8, {8: fixe((35.0, 0.0))}, a, 30, regles=regles, ligne=tuple(n for n in (2, 3, 4, 5) if n in a), **plus)


def s71():
    titre("S71 « le central tient la ligne faute de couverture » (R119) : B8 figé (35 ; 0) ; ligne A2 (28 ; 20), A3 (28 ; 6), "
          "A4 (28 ; −6), A5 (28 ; −20) ; A6 (42 ; 0). Durée 30.")
    sc = s71_scene({"r119"})
    res = jouer(sc)
    dire_le_pas(res, 1)
    m = res["pas"][0]["mesures"]
    controle_point("K", res["pas"][0]["cibles"][3], (33.0, 0.0))
    controle("course de A3 jusqu'à K", m[3][2], 7.81, TOL, 2)
    controle("course de A4 jusqu'à K (égalité)", m[4][2], 7.81, TOL, 2)
    controle_vrai("A3 et A4 au même k (%s pas) : départagés par le numéro" % m[3][0], m[3][0] == m[4][0])
    controle("A4 jusqu'à (28 ; 0), projection du point de couverture", dist((28.0, -6.0), (28.0, 0.0)), 6.0, 1e-9, 2)
    controle_vrai("R119 : A4 arrive en (28 ; 0) en %s s, au plus t_A3 = %s s" % (fr(duree(6.0), 3), fr(m[3][0] / 10.0, 1)),
                  duree(6.0) <= m[3][0] / 10.0)
    controle_vrai("A3 désigné au pas 1 au rang 1, et à toutes les désignations ; A6 jamais",
                  res["designations"][0][1:] == (3, "a", 1) and all(n == 3 for n in designes(res)))
    controle_vrai("A6 n'a que le rang 2 (course %s m > 8, porteur à 7 m)" % fr(m[6][2], 2), res["pas"][0]["rangs"][6][0] == 2)
    controle_vrai("relecture : le couvreur de R79 (R121 éteinte) est A4, qui vise (28 ; 0) : la même place que R121",
                  res["pas"][0]["couvreur"] == 4 and L1.meme(res["pas"][0]["cibles"][4], (28.0, 0.0), 1e-9))
    dire_la_fin(res)

    print("  Variante « seul » (sans A4) :")
    seul = jouer(s71_scene({"r119"}, sans=(4,)))
    dire_le_pas(seul, 1)
    controle_vrai("seul : A3 n'est jamais désigné (écarté : couverture), A6 désigné au pas 1 au rang 2",
                  3 not in designes(seul) and seul["designations"][0][1:] == (6, "a", 2)
                  and seul["pas"][0]["ecartes"].get(3) == "couverture")
    fin = seul["trames"][-1][3]
    controle_vrai("seul : A3 reste dans la ligne (u = 28)", abs(fin[0] - 28.0) < 1e-9)
    controle_vrai("relecture : seul, A3 n'est pas « en (28 ; 6) » : couvreur de A6 par R79, il vise (28 ; 3), motif couverture "
                  "(fin : %s)" % ecrire(fin), L1.meme(seul["pas"][-1]["cibles"][3], (28.0, 3.0), 1e-9)
                  and seul["pas"][-1]["motifs"][3] == "couverture")

    print("  Variante « seul-sans-regle » :")
    ssr = jouer(s71_scene(set(), sans=(4,)))
    dire_le_pas(ssr, 1)
    controle_vrai("seul-sans-regle : A3 désigné au pas 1, cadre en (33 ; 0)", ssr["designations"][0][1] == 3)
    c2 = ssr["pas"][0]["cibles"][2]
    controle_vrai("relecture : seul-sans-regle, A2 couvre par R79 et vise (28 ; 13)", ssr["pas"][0]["couvreur"] == 2
                  and L1.meme(c2, (28.0, 13.0), 1e-9))
    controle("relecture : trou entre A2 et A5 (40 m écrit)", c2[1] - ssr["pas"][0]["cibles"][5][1], 33.0, 1e-9, 2)

    print("  Note de S71 : R123 allumée aussi (profondeur 5,00 m, borne comprise) :")
    avec123 = jouer(s71_scene({"r119", "r123"}))
    controle("profondeur de la sortie de A3", avec123["pas"][0]["mesures"][3][1][0] - 28.0, 5.0, 1e-9, 2)
    controle_vrai("R123 allumée : A3 sort quand même (borne comprise)", avec123["designations"][0][1] == 3)


# ---------------------------------------------------------------------------------------- S72

def s72_scene(regles, b=None, a=None, duree_pas=30):
    b = b or {6: fixe((55.0, 0.0)), 10: fixe((38.0, 8.0))}
    a = a or {6: (50.0, 4.2), 7: (50.0, -4.0)}
    return scene(6, b, a, duree_pas, regles=regles, figes={1: (1.0, 0.0), 4: (30.0, 0.0)})


def s72():
    titre("S72 « l'angle choisit le sortant » (R120) : B6 figé (55 ; 0), B10 figé (38 ; 8) ; A6 (50 ; 4,2), A7 (50 ; −4) ; A4 figé (30 ; 0).")
    ballon, b10 = (55.0, 0.0), (38.0, 8.0)
    controle("θ de B10", angle_entre((b10[0] - 55.0, b10[1]), (-55.0, 0.0)), 25.2, 0.05, 1)
    res = jouer(s72_scene({"r120"}))
    dire_le_pas(res, 1)
    ka = res["pas"][0]["cibles"][6]
    controle_point("K_a", ka, (53.19, 0.85))
    controle("A6 jusqu'à K_a (4,63 écrit ; 4,62 au centième)", dist((50.0, 4.2), ka), 4.62, TOL, 2)
    controle("A7 jusqu'à K_a", dist((50.0, -4.0), ka), 5.81, TOL, 2)
    controle_vrai("A6 désigné, motif cadrage, X* = B10", res["designations"][0][1] == 6 and res["pas"][0]["motifs"][6] == "cadrage"
                  and res["pas"][0]["xs"] == 10)
    _k, _d, opt, notes = res["options"][0]
    reporter("S72 : notes de A6 : cadrer %s, couper %s, presser %s" % (fr(notes["cadrage"], 4), fr(notes.get("coupe_ligne", -1), 4), fr(notes["pressing"], 4)))
    controle_vrai("au pas 30, A6 est sur le trait ballon – B10 (à 1 cm près)", L1.dseg(res["trames"][-1][6], ballon, b10) <= 0.01)
    dire_la_fin(res)
    m10 = {"num": 10, "X": b10, "D": b10, "g": 0.0}
    f_on = max(L1.fermeture_passeur(ballon, m10, q) for q in list(res["trames"][-1].values()) + [(30.0, 0.0)])

    sans = jouer(s72_scene(set()))
    m = sans["pas"][0]["mesures"]
    controle("sans-regle : A7 jusqu'à K", m[7][2], 5.0, TOL, 2)
    controle("sans-regle : A6 jusqu'à K", m[6][2], 5.16, TOL, 2)
    controle_vrai("sans-regle : A7 sort et se pose en (53 ; 0)", sans["designations"][0][1] == 7
                  and L1.meme(sans["trames"][-1][7], (53.0, 0.0), 1e-6))
    f_off = max(L1.fermeture_passeur(ballon, m10, q) for q in list(sans["trames"][-1].values()) + [(30.0, 0.0)])
    reporter("S72 : f lue par le passeur sur la ligne vers B10 au pas 30 : règle allumée %s ; sans-regle %s" % (fr(f_on, 3), fr(f_off, 3)))

    print("  Variante « appel » : B10 de (38 ; 8) vers (38 ; 20) à 4 m/s, du pas 1 au pas 31.")
    app = jouer(s72_scene({"r120"}, b={6: fixe((55.0, 0.0)), 10: deplace((38.0, 8.0), (38.0, 20.0), 1, 31)}, duree_pas=40))
    suite = [q["xs"] for q in app["pas"]]
    sortie = next((k for k in range(2, len(suite) + 1) if suite[k - 2] == 10 and suite[k - 1] is None), None)
    print("    X* pas par pas : " + " ".join("-" if x is None else str(x) for x in suite))
    controle_vrai("appel : A6 reste le désigné à toutes les désignations", all(n == 6 for n in designes(app)))
    controle_vrai("appel : tant que X* = B10, la cible de A6 est à 2 m du porteur",
                  all(abs(dist(q["cibles"][6], ballon) - 2.0) < 1e-9 for q in app["pas"] if q["xs"] == 10))
    if sortie is not None:
        saut = dist(app["pas"][sortie - 2]["cibles"][6], app["pas"][sortie - 1]["cibles"][6])
        b10k = app["etats"][sortie][1][10]
        reporter("S72 appel : la ligne sort de l'angle au pas %d (B10 en %s) ; la cible de A6 saute de %s m vers (53 ; 0)"
                 % (sortie, ecrire(b10k), fr(saut, 2)))
        controle_vrai("appel : après la sortie de l'angle, A6 vise K = (53 ; 0)", L1.meme(app["pas"][sortie - 1]["cibles"][6], (53.0, 0.0), 1e-9))
        controle_vrai("relecture : le saut vaut au plus 2 × 2 × sin 22,5° = 1,53 m (1,41 écrit : c'est l'écart latéral)", saut <= 1.531)
    else:
        controle_vrai("appel : la ligne vers B10 sort de l'angle pendant la scène", False)

    print("  Variante « deux-menaces » (lot 1 allumé) : B11 figé (40 ; −10), A8 posté (45 ; −3).")
    dm = jouer(s72_scene({"r120"} | LOT1, b={6: fixe((55.0, 0.0)), 10: fixe(b10), 11: fixe((40.0, -10.0))},
                         a={6: (50.0, 4.2), 7: (50.0, -4.0), 8: (45.0, -3.0)}))
    dire_le_pas(dm, 1)
    lot = dm["pas"][0]["lot"]
    controle_vrai("deux-menaces : A6 sort sur K_a (X* = B10) ; B10 déjà fermée par son corps (R118) ; A8 ferme B11",
                  dm["designations"][0][1] == 6 and dm["pas"][0]["xs"] == 10 and 10 in lot["fermees_118"]
                  and lot["prises"].get(8) == 11)
    reporter("S72 deux-menaces : couvreur (R79) A%s ; cible de A8 %s" % (dm["pas"][0]["couvreur"], ecrire(dm["pas"][0]["cibles"][8])))

    print("  Variante « cote » : B6 figé (55 ; 15), seul adversaire ; A6 (50 ; 12) ; libéré au pas 21.")
    sc_c = s72_scene({"r120"}, b={6: fixe((55.0, 15.0))}, a={6: (50.0, 12.0), 7: (50.0, -4.0)}, duree_pas=20)
    cote = jouer(sc_c)
    cote0 = jouer(variante(sc_c, regles=()))
    k0 = cote0["pas"][0]["cibles"][6]
    kac = cote["pas"][0]["cibles"][6]
    controle_point("cote : K", k0, (53.07, 14.47))
    controle_point("cote : K_a", kac, (53.37, 13.85))
    controle("relecture : déplacement de K à K_a (0,68 écrit ; 2 × 2 × sin 10°)", dist(k0, kac), 0.69, TOL, 2)
    controle_vrai("cote : A6 sort dans les deux cas, posé avant le pas 21", cote["designations"][0][1] == 6 and cote0["designations"][0][1] == 6
                  and pose_depuis(cote, 6) is not None and pose_depuis(cote0, 6) is not None)
    on = decider("cote, règle allumée : décision de B6 au pas 21", sc_c, cote["etats"][21], 21)
    off = decider("cote, règle éteinte : décision de B6 au pas 21", sc_c, cote0["etats"][21], 21)
    on0 = decider("cote, règle allumée, dribble du porteur à 0 (proposition)", sc_c, cote["etats"][21], 21, 0)
    off0 = decider("cote, règle éteinte, dribble du porteur à 0 (proposition)", sc_c, cote0["etats"][21], 21, 0)
    controle_vrai("cote, sans dribble : règle allumée, B6 part vers la touche (%s)" % on["sans"][0],
                  cote_de(sc_c, cote["etats"][21], on["sans"][0]) == "touche")
    controle_vrai("relecture : cote, sans dribble, règle éteinte : B6 temporise, il ne part pas vers l'axe (%s)" % off["sans"][0],
                  off["sans"][0] == "temporisation")
    reporter("S72 cote : sans dribble, allumée « %s » (%s), éteinte « %s » (%s) ; avec dribble, allumée « %s », éteinte « %s » ; "
             "A6 à la borne des 2 m : %s ; dribble du porteur à 0 : allumée « %s », éteinte « %s »"
             % (on["sans"][0], "sûr" if on["sans"][1] else "selon la graine", off["sans"][0], "sûr" if off["sans"][1] else "selon la graine",
                on["avec"][0] if on["avec"] else "—", off["avec"][0] if off["avec"] else "—", "oui" if on["borne"] else "non",
                on0["possibles"][-1][0], off0["possibles"][-1][0]))


# ---------------------------------------------------------------------------------------- S73

def s73_scene(regles, b8=None, duree_pas=30):
    return scene(8, {8: b8 or fixe((45.0, 10.0))}, {6: (34.0, 5.0), 7: (40.0, 12.0), 8: (40.0, 20.0)}, duree_pas,
                 regles=regles, figes={1: (1.0, 0.0), 4: (30.0, 0.0)})


def s73():
    titre("S73 « qui couvre le milieu qui sort » (R121) : B8 figé (45 ; 10) ; A7 (40 ; 12), A6 (34 ; 5), A8 (40 ; 20) ; A4 figé (30 ; 0).")
    res = jouer(s73_scene({"r121"}))
    dire_le_pas(res, 1)
    p1 = res["pas"][0]
    controle_point("K", p1["cibles"][7], (43.05, 9.57))
    controle_point("C", p1["C"], (39.14, 8.70))
    controle("A6 jusqu'à C (6,34 écrit ; 6,33 au centième)", dist((34.0, 5.0), p1["C"]), 6.33, TOL, 2)
    controle("A8 jusqu'à C", dist((40.0, 20.0), p1["C"]), 11.33, TOL, 2)
    controle_vrai("A7 désigné ; A6 couvre, vise C, motif couverture", res["designations"][0][1] == 7 and p1["couvreur"] == 6
                  and p1["motifs"][6] == "couverture")
    controle_vrai("au pas 30, A6 posé sur C, entre A7 et le but (sur le segment K – G)",
                  pose_depuis(res, 6) is not None and L1.dseg(res["trames"][-1][6], p1["cibles"][7], G) <= 0.01)
    sans = jouer(s73_scene(set()))
    controle_vrai("sans-regle (R79) : A8 couvre et vise (40 ; 16)", sans["pas"][0]["couvreur"] == 8
                  and L1.meme(sans["pas"][0]["cibles"][8], (40.0, 16.0), 1e-9))
    print("  Variante « conduite » : B8 de (45 ; 10) à (45 ; 20) à 2 m/s, pas 1 à 51 (durée 60 : 30 ne suffit pas).")
    cd = jouer(s73_scene({"r121"}, b8=deplace((45.0, 10.0), (45.0, 20.0), 1, 51), duree_pas=60))
    fin = cd["pas"][-1]
    controle_point("conduite : K à la fin", L1.vers((45.0, 20.0), G, 2.0), (43.17, 19.19))
    controle_point("conduite : C à la fin", point_de_couverture(L1.vers((45.0, 20.0), G, 2.0)), (39.52, 17.56))
    suite = [q["couvreur"] for q in cd["pas"]]
    changements = [k for k in range(2, len(suite) + 1) if suite[k - 1] != suite[k - 2]]
    print("    couvreur pas par pas : " + " ".join("-" if x is None else str(x) for x in suite))
    reporter("S73 conduite : désignations %s ; changements de couvreur aux pas %s ; couvreur final A%s"
             % (dire_designations(cd), ", ".join(str(k) for k in changements) or "aucun", fin["couvreur"]))
    controle_vrai("conduite : au plus un changement de couvreur (compteur (d))", len(changements) <= 1)


# ---------------------------------------------------------------------------------------- S74

def s74_scene(regles, b9=None, duree_pas=30):
    return scene(6, {6: fixe((60.0, 0.0)), 9: b9 or fixe((32.0, 0.0)), 10: fixe((33.0, -11.0))},
                 {2: (30.0, 20.0), 3: (30.0, 4.0), 4: (30.0, -4.5), 5: (30.0, -22.0)}, duree_pas,
                 regles=regles, ligne=(2, 3, 4, 5), serrage=5)


def s74():
    titre("S74 « personne en double dans la ligne » (R122) : B6 (60 ; 0), B9 (32 ; 0), B10 (33 ; −11) ; serrage_marquage au cran 5.")
    res = jouer(s74_scene({"r122"}))
    dire_le_pas(res, 1)
    c1 = res["pas"][0]["cibles"]
    controle_vrai("personne n'est désigné", all(n is None for n in designes(res)))
    controle_point("A3 prend B9", c1[3], (30.0, 1.6))
    controle_point("A4 prend B10", c1[4], (30.0, -8.02))
    controle_vrai("A2 et A5 restent à leur place ; prises A3 → B9, A4 → B10", res["pas"][0]["marques"] == {3: 9, 4: 10}
                  and L1.meme(c1[2], (30.0, 20.0), 1e-9) and L1.meme(c1[5], (30.0, -22.0), 1e-9))
    sans = jouer(s74_scene(set()))
    cs = sans["pas"][0]["cibles"]
    controle_vrai("sans-regle (R78) : A3 et A4 sur B9 ; B10 seul", sans["pas"][0]["x78"].get(3) == 9 and sans["pas"][0]["x78"].get(4) == 9
                  and 10 not in sans["pas"][0]["x78"].values())
    controle_point("sans-regle : A4", cs[4], (30.0, -1.8))
    print("  Variante « appel » : B9 de (32 ; 0) vers (32 ; 10) à 2 m/s, pas 1 à 51 (durée 60 : 30 ne suffit pas).")
    app = jouer(s74_scene({"r122"}, b9=deplace((32.0, 0.0), (32.0, 10.0), 1, 51), duree_pas=60))
    controle_vrai("appel, lot allumé : A4 garde B10 à tous les pas", all(q["marques"].get(4) == 10 for q in app["pas"]))
    controle_point("appel, lot allumé : A3 suit B9 jusqu'à", app["pas"][-1]["cibles"][3], (30.0, 7.24))
    app0 = jouer(s74_scene(set(), b9=deplace((32.0, 0.0), (32.0, 10.0), 1, 51), duree_pas=60))
    bascule = next((k for k, q in enumerate(app0["pas"], start=1) if q["x78"].get(4) == 10), None)
    reporter("S74 appel, lot éteint : A4 double B9 jusqu'au pas %s, puis marque B10 (« 13 environ » écrit)"
             % ((bascule - 1) if bascule else "—"))


# ---------------------------------------------------------------------------------------- S75

def s75_scene(regles):
    a = {2: (28.0, 16.0), 3: (28.0, 5.0), 4: (28.0, -4.0), 5: (28.0, -16.0), 6: (37.0, 9.0), 7: (40.0, -6.0),
         8: (44.0, 20.0), 9: (44.0, -20.0), 10: (55.0, 5.0), 11: (55.0, -5.0)}
    return scene(9, {9: fixe((36.0, 2.0)), 10: fixe((33.0, 12.0))}, a, 40, regles=regles, ligne=(2, 3, 4, 5))


def s75():
    titre("S75 « l'avant-centre décroche » (lot 1 et lot 2) : B9 (36 ; 2) figé 40 pas puis libre ; B10 (33 ; 12).")
    tout = jouer(s75_scene(TOUT))
    dire_le_pas(tout, 1)
    p1 = tout["pas"][0]
    controle_point("K", L1.vers((36.0, 2.0), G, 2.0), (34.0, 1.89))
    controle("profondeur de la sortie de A3", p1["mesures"][3][1][0] - 28.0, 6.0, TOL, 2)
    controle("θ de B10", angle_entre((33.0 - 36.0, 12.0 - 2.0), (-36.0, -2.0)), 76.5, 0.05, 1)
    controle_vrai("tout allumé : A3 tient (profondeur), A6 sort au rang 1, K_a = K", p1["ecartes"].get(3) == "profondeur"
                  and tout["designations"][0][1:] == (6, "a", 1) and L1.meme(p1["cibles"][6], L1.vers((36.0, 2.0), G, 2.0), 1e-9))
    controle("A6 jusqu'à K", p1["mesures"][6][2], 7.72, TOL, 2)
    controle_point("C", p1["C"], (30.01, 1.67))
    controle_vrai("couvreur A7 (12,6 m contre 23,1 pour A8)", p1["couvreur"] == 7)
    controle("A7 jusqu'à C", dist((40.0, -6.0), p1["C"]), 12.6, 0.05, 1)
    controle("A8 jusqu'à C", dist((44.0, 20.0), p1["C"]), 23.1, 0.05, 1)
    controle("A2 garde B10 : v visé (14,60 écrit ; 14,59 au centième)", p1["cibles"][2][1], 14.59, TOL, 2)
    controle_vrai("R125 ne joue pas ; la ligne reste à u = 28 ; B10 reste ouverte (aucun joueur du lot dessus)",
                  p1["appui"] is None and all(abs(p1["cibles"][n][0] - 28.0) < 1e-9 for n in (2, 3, 4, 5))
                  and 10 in p1["lot"]["ouvertes"])

    sp = jouer(s75_scene(TOUT - {"r123"}))
    q1 = sp["pas"][0]
    dire_le_pas(sp, 1)
    controle_vrai("sans-profondeur : A3 sort, couvreur A4 en (28 ; 1,67), A6 ferme B10 (ombre)", sp["designations"][0][1] == 3
                  and q1["couvreur"] == 4 and L1.meme(q1["cibles"][4], (28.0, 1.67), TOL) and q1["lot"]["prises"].get(6) == 10)
    controle("sans-profondeur : A4 jusqu'à (28 ; 1,67)", dist((28.0, -4.0), q1["cibles"][4]), 5.67, TOL, 2)
    controle_point("sans-profondeur : point d'ombre de A6", q1["cibles"][6], (33.87, 9.12))
    controle("sans-profondeur : A2 resserré", q1["cibles"][2][1], 11.67, TOL, 2)
    controle("sans-profondeur : A5 resserré", q1["cibles"][5][1], -8.33, TOL, 2)

    l1 = jouer(s75_scene(LOT1))
    controle_vrai("lot-1-seul : A3 sort, R79 prend A6 comme couvreur, B10 reste ouverte", l1["designations"][0][1] == 3
                  and l1["pas"][0]["couvreur"] == 6 and 10 in l1["pas"][0]["lot"]["ouvertes"])
    reporter("S75 lot-1-seul : cible de couverture de A6 %s" % ecrire(l1["pas"][0]["cibles"][6]))

    decisions = {}
    for nom, res in (("tout allumé", tout), ("sans-profondeur", sp), ("lot-1-seul", l1)):
        print("  %s, positions au pas 41 : %s" % (nom, " ; ".join("A%d %s" % (n, ecrire(q)) for n, q in sorted(res["etats"][41][0].items()))))
        decisions[nom] = decider("S75 %s : décision de B9 au pas 41" % nom, s75_scene(TOUT), res["etats"][41], 41)
        decider("S75 %s, dribble du porteur à 0 (proposition)" % nom, s75_scene(TOUT), res["etats"][41], 41, 0)
    reporter("S75, pas 41 (sans dribble / avec dribble, borne %s) : tout allumé « %s » / « %s » ; sans-profondeur « %s » / « %s » ; "
             "lot-1-seul « %s » / « %s »" % ("oui" if decisions["tout allumé"]["borne"] else "non",
                                             *[x for nom in ("tout allumé", "sans-profondeur", "lot-1-seul")
                                               for x in (decisions[nom]["sans"][0], decisions[nom]["avec"][0] if decisions[nom]["avec"] else "—")]))
    controle_vrai("S75 (condition de la spécification) : sans dribble, « tout allumé » et « sans-profondeur » ne donnent pas la même décision",
                  decisions["tout allumé"]["sans"][0] != decisions["sans-profondeur"]["sans"][0])


# ---------------------------------------------------------------------------------------- S76

def s76_scene(regles, b8=None, avec_a6=True, effort=3, duree_pas=40, reglages=None):
    a = {2: (28.0, 20.0), 3: (28.0, 3.0), 4: (28.0, -1.0), 5: (28.0, -20.0)}
    if avec_a6:
        a[6] = (44.0, 0.0)
    return scene(8, {8: b8 or fixe((37.0, 3.0))}, a, duree_pas, regles=regles, ligne=(2, 3, 4, 5), effort=effort, reglages=reglages)


def s76():
    titre("S76 « trop tôt, ou tenu » (R123, avec R119) : B8 figé (37 ; 3) ; ligne A2 (28 ; 20), A3 (28 ; 3), A4 (28 ; −1), A5 (28 ; −20) ; A6 (44 ; 0).")
    res = jouer(s76_scene({"r119", "r123"}))
    dire_le_pas(res, 1)
    p1 = res["pas"][0]
    controle_point("K", p1["mesures"][3][1], (35.01, 2.84))
    controle("A3 jusqu'à K", p1["mesures"][3][2], 7.01, TOL, 2)
    controle("A4 jusqu'à K", p1["mesures"][4][2], 7.99, TOL, 2)
    controle("profondeur (A3 et A4)", p1["mesures"][3][1][0] - 28.0, 7.01, TOL, 2)
    controle("A6 jusqu'à K", p1["mesures"][6][2], 9.43, TOL, 2)
    controle("A6 au porteur", dist((44.0, 0.0), (37.0, 3.0)), 7.62, TOL, 2)
    controle_vrai("A3 et A4 écartés par la profondeur ; A6 désigné au rang 2 ; A3 jamais désigné",
                  p1["ecartes"].get(3) == "profondeur" and p1["ecartes"].get(4) == "profondeur"
                  and res["designations"][0][1:] == (6, "a", 2) and 3 not in designes(res))
    controle_vrai("la ligne reste à u = 28 pendant toute la scène", all(abs(tr[n][0] - 28.0) < 1e-9 for tr in res["trames"] for n in (2, 3, 4, 5)))
    reporter("S76 : désignations %s ; couvreur de R79 A%s" % (dire_designations(res), p1["couvreur"]))

    sr = jouer(s76_scene({"r119"}))
    controle_vrai("sans-regle : A3 sort au pas 1 et cadre en (35,01 ; 2,84)", sr["designations"][0][1] == 3)
    c3 = point_de_couverture(sr["pas"][0]["mesures"][3][1])
    controle("sans-regle : A4 jusqu'à (28 ; 2,52)", dist((28.0, -1.0), (28.0, c3[1])), 3.52, TOL, 2)
    controle("sans-regle : v de C", c3[1], 2.52, TOL, 2)

    e5 = jouer(s76_scene({"r119", "r123"}, effort=5))
    m5 = e5["pas"][0]["mesures"]
    controle_vrai("effort-5 : profondeur 7,5 m ; A3 sort ; A6 aussi de rang 1 (9,43 ≤ 12) mais plus tard (k %s contre %s)" % (m5[6][0], m5[3][0]),
                  e5["designations"][0][1] == 3 and e5["pas"][0]["rangs"][6][1] == 1 and m5[3][0] < m5[6][0])

    print("  Variante « il-avance » telle qu'écrite (avec A6) : B8 figé 20 pas puis de (37 ; 3) vers (29 ; 3) à 2 m/s (pas 21 à 61).")
    conduite = deplace((37.0, 3.0), (29.0, 3.0), 21, 61)
    ecrite = jouer(s76_scene({"r119", "r123"}, b8=conduite, duree_pas=70))
    print("    désignations : " + dire_designations(ecrite))
    controle_vrai("relecture : telle qu'écrite, au pas 22 A6 est déjà de rang 1 : le cas (e) ne peut pas désigner A3",
                  ecrite["pas"][21]["rangs"][6][0] == 1)
    d3 = next((k for k, n, _c, _r in ecrite["designations"] if n == 3), None)
    reporter("S76 il-avance telle qu'écrite : A3 désigné au pas %s" % (d3 if d3 else "— (jamais)"))

    print("  Variante « il-avance » PROPOSÉE (sans A6) :")
    prop = jouer(s76_scene({"r119", "r123"}, b8=conduite, avec_a6=False, duree_pas=70))
    print("    désignations : " + dire_designations(prop))
    d3 = next((k for k, n, _c, _r in prop["designations"] if n == 3), None)
    if d3 is None:
        controle_vrai("il-avance proposée : A3 sort pendant la scène", False)
    else:
        kk, mm, dd = prop["pas"][d3 - 1]["mesures"][3]
        reporter("S76 il-avance proposée : A3 désigné au pas %d (désignation %s) ; porteur en %s ; rencontre M = %s, profondeur %s m, "
                 "k = %d, course %s m" % (d3, next(c for k, n, c, _r in prop["designations"] if k == d3),
                                           ecrire(prop["etats"][d3][1][8]), ecrire(mm), fr(mm[0] - 28.0, 2), kk, fr(dd, 2)))
        controle_vrai("il-avance proposée : A3 tient jusqu'au départ du porteur, puis sort quand la rencontre est à 5 m au plus",
                      d3 >= 22 and mm[0] - 28.0 <= 5.0 and all(q["designe"] != 3 for q in prop["pas"][:21]))
    off = jouer(s76_scene(set(), b8=conduite, avec_a6=False, duree_pas=70))
    controle_vrai("il-avance proposée, lot éteint : A3 sort dès le pas 1", off["designations"][0][1] == 3)
    reporter("S76 il-avance, lot éteint : A3 posé (35,01 ; 2,84) depuis le pas %s, à attendre le porteur" % pose_depuis(jouer(s76_scene(set(), avec_a6=False, duree_pas=21)), 3))

    print("  Test de sens (9) : sortie.profondeur_ligne très grand = R123 éteinte.")
    grand = jouer(s76_scene({"r119", "r123"}, reglages={"sortie.profondeur_ligne": 1e9}))
    controle_vrai("test (9) : mêmes trames que R123 éteinte", memes_trames(grand, sr))
    def profondeurs_tenues(r_):
        for k, n, _c, _niv, _e in r_["toutes"]:
            if n in (2, 3, 4, 5) and r_["pas"][k - 1]["mesures"][n][1][0] - 28.0 > 5.0:
                return False
        return True
    controle_vrai("test (9) : à aucune désignation un membre de la ligne n'est retenu au-delà de 5 m (scène et il-avance proposée)",
                  profondeurs_tenues(res) and profondeurs_tenues(prop))


# ---------------------------------------------------------------------------------------- S77

def suivi(res, sc, n):
    """Par pas : (k, vitesse après le pas, distance au porteur après le pas, distance à la cible, allure, plafond)."""
    lignes = []
    vmax = 5.0 + 0.5 * 4.0
    for k, (tr, vi, pas) in enumerate(zip(res["trames"], res["vitesses"], res["pas"]), start=1):
        porteur = L1.b_au_pas(sc, k + 1)[0][sc["porteur"]]
        lignes.append((k, vi[n], dist(tr[n], porteur), dist(tr[n], pas["cibles"][n]), pas["allures"][n], pas["allures"][n] * vmax))
    return lignes


def s77():
    titre("S77 « cadrer sans se jeter » (R124) : la scène S71, R124 seule ; A3 de (28 ; 6) vers (33 ; 0), 7,81 m.")
    sc_on, sc_off = s71_scene({"r124"}), s71_scene(set())
    vmax = 7.0
    for d, attendu in ((3.0, 3.5), (2.0, 2.33), (1.8, 2.1), (1.0, 2.1)):
        controle("plafond de R124 à %s m de son point (porteur arrêté)" % fr(d, 1), allure_r124(sc_on, d, 0.0, vmax) * vmax, attendu, 0.006, 2)
    on, off = jouer(sc_on), jouer(sc_off)
    lon, loff = suivi(on, sc_on, 3), suivi(off, sc_off, 3)
    print("   pas | éteint : vitesse, au porteur | allumé : vitesse, au porteur, à son point, plafond")
    for a, b in zip(loff, lon):
        print("  %4d | %6s %6s | %6s %6s %6s %6s" % (a[0], fr(a[1], 2), fr(a[2], 2), fr(b[1], 2), fr(b[2], 2), fr(b[3], 2), fr(b[5], 2)))
    a4_off = next((x for x in loff if x[2] <= 4.0 + 1e-9), None)
    a4_on = next((x for x in lon if x[2] <= 4.0 + 1e-9), None)
    p_off, p_on = pose_depuis(off, 3), pose_depuis(on, 3)
    reporter("S77, lot éteint : vitesse la plus haute %s m/s ; premier pas à 4 m ou moins du porteur : pas %s, %s m/s (« environ 4,9 » écrit) ; posé au pas %s"
             % (fr(max(x[1] for x in loff), 2), a4_off[0], fr(a4_off[1], 2), p_off))
    reporter("S77, R124 : premier pas à 4 m ou moins du porteur : pas %s, %s m/s ; posé au pas %s (%s pas gagnés par la ligne)"
             % (a4_on[0], fr(a4_on[1], 2), p_on, (p_on - p_off) if (p_on and p_off) else "—"))
    exces = max(x[1] - x[5] for x in lon if x[3] > 0.0)
    reporter("S77, R124 : la vitesse réelle dépasse le plafond du pas d'au plus %s m/s (retard du freinage de R8)" % fr(max(exces, 0.0), 2))
    controle_vrai("R124 : plus lent au premier pas à 4 m du porteur, et posé plus tard", a4_on[1] < a4_off[1] and p_on > p_off)
    controle_vrai("test (10) : jamais une allure sous approche.allure_min", min(q["allures"][3] for q in on["pas"]) >= 0.3 - 1e-12)
    zero = jouer(s71_scene({"r124"}, reglages={"approche.distance": 0.0}))
    controle_vrai("test (10) : approche.distance = 0 donne les trames de R124 éteinte", memes_trames(zero, off))
    controle_vrai("variante « sans-couverture » : A3 n'est déjà pas couvert au sens de R102 dans la scène (A4 à 9,22 m du porteur au pas 1)",
                  not couvert_ou_dernier(sc_on, on["etats"][1][0], 3, (35.0, 0.0)))

    fuite = deplace((35.0, 0.0), (45.0, 0.0), 11, 36)
    print("  Variante « il-fuit » telle qu'écrite (A6 en (42 ; 0)) : B8 de (35 ; 0) vers (45 ; 0) à 4 m/s, pas 11 à 36 (durée 40).")
    sc_e = scene(8, {8: fuite}, LIGNE_S71, 40, regles={"r124"}, ligne=(2, 3, 4, 5))
    ecr = jouer(sc_e)
    print("    désignations : " + dire_designations(ecr))
    controle_vrai("relecture : telle qu'écrite, A6 (que le porteur vient chercher) prend la sortie pendant la conduite",
                  any(n == 6 and k >= 12 for k, n, _c, _r in ecr["designations"]))
    print("  Variante « il-fuit » PROPOSÉE (sans A6) :")
    a_sans6 = {n: q for n, q in LIGNE_S71.items() if n != 6}
    sc_p = scene(8, {8: fuite}, a_sans6, 40, regles={"r124"}, ligne=(2, 3, 4, 5))
    prop = jouer(sc_p)
    lp = suivi(prop, sc_p, 3)
    nt = jouer(variante(sc_p, sans_terme=True))
    lnt = suivi(nt, sc_p, 3)
    print("    désignations : " + dire_designations(prop))
    controle_vrai("il-fuit proposée : A3 est le désigné à toutes les désignations", all(n == 3 for n in designes(prop)))
    controle_vrai("il-fuit proposée : de 12 à 36, la distance au porteur ne dépasse jamais celle du pas 12 (A3 ne décroche pas)",
                  max(x[2] for x in lp[11:36]) <= lp[11][2] + 1e-9)
    reporter("S77 il-fuit proposée : distance de A3 au porteur au pas 12 %s m, au pas 36 %s m ; sans le terme w_P / m : %s m au pas 36"
             % (fr(lp[11][2], 2), fr(lp[35][2], 2), fr(lnt[35][2], 2)))
    controle_vrai("il-fuit : le terme w_P / m tient A3 plus près du porteur", lp[35][2] < lnt[35][2])


# ---------------------------------------------------------------------------------------- S78

def s78():
    titre("S78 « les latéraux se resserrent » (R125, avec R119 et R121) : la scène S71.")
    base = {"r119", "r121", "r125"}
    res = jouer(s71_scene(base))
    dire_le_pas(res, 1)
    c1 = res["pas"][0]["cibles"]
    controle_vrai("A3 sort en (33 ; 0), A4 couvre en (28 ; 0)", res["designations"][0][1] == 3 and res["pas"][0]["couvreur"] == 4
                  and L1.meme(c1[4], (28.0, 0.0), 1e-9))
    controle_point("A2 resserré", c1[2], (28.0, 10.0))
    controle_point("A5 resserré", c1[5], (28.0, -10.0))
    controle_vrai("motif resserrement pour A2 et A5", res["pas"][0]["motifs"][2] == "resserrement" and res["pas"][0]["motifs"][5] == "resserrement")
    controle_vrai("relecture : la ligne derrière A3 a DEUX intervalles de 10 m (« 10 m, 10 m, 10 m » écrit)",
                  intervalle_max([c1[n][1] for n in (2, 4, 5)]) == 10.0)
    reporter("S78 : A2 posé en (28 ; 10) depuis le pas %s" % pose_depuis(res, 2))
    off = jouer(s71_scene({"r119", "r121"}))
    controle_vrai("R125 éteinte : A2 et A5 restent à ±20", L1.meme(off["pas"][0]["cibles"][2], (28.0, 20.0), 1e-9)
                  and L1.meme(off["pas"][0]["cibles"][5], (28.0, -20.0), 1e-9))
    grand = jouer(s71_scene(base, reglages={"ligne.intervalle_max": 1e9}))
    controle_vrai("test (11) : ligne.intervalle_max très grand = R125 éteinte", memes_trames(grand, off))

    print("  Variante « ailier » (R122 aussi) : B7 figé (30 ; 21).")
    sc_a = s71_scene(base | {"r122"})
    sc_a["B"][7] = fixe((30.0, 21.0))
    ail = jouer(sc_a)
    sc_a0 = s71_scene({"r119", "r121", "r122"})
    sc_a0["B"][7] = fixe((30.0, 21.0))
    ail0 = jouer(sc_a0)
    controle_vrai("ailier : A3 cadre toujours (pas de coupe vers B7)", ail["options"][0][2] == "cadrage")
    controle("ailier, R125 éteinte : A2 prend B7, v visé", ail0["pas"][0]["cibles"][2][1], 19.96, TOL, 2)
    controle("ailier, R125 : A2 ramené à", ail["pas"][0]["cibles"][2][1], 10.0, 1e-9, 2)
    controle("ailier : B7 à ... de A2 ramené", dist((30.0, 21.0), ail["pas"][0]["cibles"][2]), 11.18, TOL, 2)

    print("  Variante « cote » : B8 figé (35 ; 12) ; ligne A2 (28 ; 17), A3 (28 ; 6), A4 (28 ; −6), A5 (28 ; −20).")
    a_c = {2: (28.0, 17.0), 3: (28.0, 6.0), 4: (28.0, -6.0), 5: (28.0, -20.0), 6: (42.0, 0.0)}
    sc_c = scene(8, {8: fixe((35.0, 12.0))}, a_c, 30, regles=base, ligne=(2, 3, 4, 5))
    cote = jouer(sc_c)
    dire_le_pas(cote, 1)
    q1 = cote["pas"][0]
    m = q1["mesures"]
    controle_point("cote : K", m[3][1], (33.11, 11.35))
    controle("cote : A3 jusqu'à K", m[3][2], 7.40, TOL, 2)
    controle("cote : A2 jusqu'à K", m[2][2], 7.62, TOL, 2)
    controle_vrai("cote : A3 et A2 au même k (%s, %s) : départagés par la course" % (m[3][0], m[2][0]), cote["designations"][0][1] == 3)
    controle_point("cote : C (29,33 écrit ; 29,32 au centième)", q1["C"], (29.32, 10.05))
    controle("cote : A2 jusqu'à (28 ; 10,05)", dist((28.0, 17.0), (28.0, q1["C"][1])), 6.95, TOL, 2)
    controle_vrai("cote : R119 passe pour A3 (A2 en %s s ≤ %s s)" % (fr(duree(dist((28.0, 17.0), (28.0, q1["C"][1]))), 3), fr(m[3][0] / 10.0, 1)),
                  duree(dist((28.0, 17.0), (28.0, q1["C"][1]))) <= m[3][0] / 10.0)
    controle_vrai("cote : le latéral A2 couvre", q1["couvreur"] == 2 and q1["motifs"][2] == "couverture")
    controle("cote : A4 glisse à", q1["cibles"][4][1], 0.05, TOL, 2)
    controle("cote : A5 glisse à", q1["cibles"][5][1], -9.95, TOL, 2)
    reporter("S78 cote : A2 posé depuis le pas %s ; A3 posé depuis le pas %s" % (pose_depuis(cote, 2), pose_depuis(cote, 3)))
    c0 = jouer(variante(sc_c, regles=()))
    controle_vrai("cote, lot éteint : A2 couvre (R79) en (28 ; 11,5), A4 reste à −6 : trou de 17,5 m", c0["pas"][0]["couvreur"] == 2
                  and L1.meme(c0["pas"][0]["cibles"][2], (28.0, 11.5), 1e-9) and L1.meme(c0["pas"][0]["cibles"][4], (28.0, -6.0), 1e-9))
    controle("cote, lot éteint : profondeur de la sortie", c0["pas"][0]["mesures"][3][1][0] - 28.0, 5.11, TOL, 2)

    print("  Variante « conduite » : B8 de (35 ; 0) vers (35 ; 10) à 2 m/s, pas 1 à 51 (durée 60 : 30 ne suffit pas).")
    sc_d = s71_scene(base)
    sc_d["B"] = {8: deplace((35.0, 0.0), (35.0, 10.0), 1, 51)}
    sc_d["duree"] = 60
    cd = jouer(sc_d)
    controle_point("conduite : K à la fin", L1.vers((35.0, 10.0), G, 2.0), (33.08, 9.45))
    controle_point("conduite : C à la fin", point_de_couverture(L1.vers((35.0, 10.0), G, 2.0)), (29.23, 8.35))
    ok_cibles = all(intervalle_max([q["cibles"][n][1] for n in (2, 3, 4, 5) if n != q["designe"]]) <= 10.0 + 1e-9
                    for q in cd["pas"] if q["designe"] in (2, 3, 4, 5))
    controle_vrai("conduite : à chaque pas, aucun intervalle entre les CIBLES de la ligne (sortant exclu) au-delà de 10 m", ok_cibles)
    reels = [intervalle_max([tr[n][1] for n in (2, 3, 4, 5) if n != q["designe"]]) for tr, q in zip(cd["trames"], cd["pas"])]
    premier = next((k for k in range(1, len(reels) + 1) if all(x <= 10.0 + 1e-9 for x in reels[k - 1:])), None)
    suite = [q["couvreur"] for q in cd["pas"]]
    changements = [k for k in range(2, len(suite) + 1) if suite[k - 1] != suite[k - 2]]
    fin = cd["pas"][-1]["cibles"]
    reporter("S78 conduite : désignations %s ; couvreurs %s (changements aux pas %s) ; intervalle réel le plus grand %s m (pas 1 à 60), "
             "toujours ≤ 10 m à partir du pas %s ; cibles finales A2 %s, A4 %s, A5 %s"
             % (dire_designations(cd), "-".join(sorted(set(str(x) for x in suite))), ", ".join(str(k) for k in changements) or "aucun",
                fr(max(reels), 2), premier, ecrire(fin[2]), ecrire(fin[4]), ecrire(fin[5])))


# ---------------------------------------------------------------------------------------- tests de sens (4)

def test_4():
    titre("Test de sens (4) : sortie.angle_max = 0 et sortie.angle_interieur = 0 donnent les cibles de R120 éteinte.")
    zero = {"sortie.angle_max": 0.0, "sortie.angle_interieur": 0.0}
    for nom, b, a in (("S72", None, None), ("S72 cote", {6: fixe((55.0, 15.0))}, {6: (50.0, 12.0), 7: (50.0, -4.0)})):
        on = s72_scene({"r120"}, b=b, a=a)
        on["reglages"] = dict(zero)
        controle_vrai("test (4), %s : mêmes trames que R120 éteinte" % nom, memes_trames(jouer(on), jouer(s72_scene(set(), b=b, a=a))))


def main():
    print("SORTIR OU TENIR (R119 à R125, 2026-12-16), pas de 0,1 s. Repère de l'équipe A, qui défend le but en u = 0.")
    if ABSENTS:
        print("Valeurs absentes de agents.json, prises au tableau de la section 4 : " + ", ".join(sorted(ABSENTS)))
    for nom in sorted(course.REGLAGES):
        controle("course.py et le fichier de réglage : %s" % nom, course.REGLAGES[nom], R[nom], 1e-9)
    for nom, ici in (("passe.marge_ligne", pl.MARGE), ("passe.vitesse_arrivee", pl.ARRIVEE), ("controle.rayon", pl.RAYON),
                     ("anticipation.reaction_moyenne", pl.REACTION), ("pression.rayon", pl.PRESSION_RAYON)):
        controle("passeur_ligne.py et le fichier de réglage : %s" % nom, ici, R[nom], 1e-9)
    controle("R7 à 50 (passeur_ligne.py) : vitesse", pl.VITESSE, R["deplacement.vitesse_plancher"] + 0.5 * R["deplacement.vitesse_etendue"], 1e-9)
    controle("R7 à 50 (passeur_ligne.py) : accélération", pl.ACCELERATION, R["deplacement.acceleration_plancher"] + 0.5 * R["deplacement.acceleration_etendue"], 1e-9)
    s71()
    s72()
    s73()
    s74()
    s75()
    s76()
    s77()
    s78()
    test_4()
    print()
    print("VALEURS À REPORTER dans la spécification (section 6 et relecture) :")
    for ligne in A_REPORTER:
        print("  - " + ligne)
    print()
    print("RÉSULTAT : aucun écart" if course.ECARTS == 0 else "RÉSULTAT : %d écart(s)" % course.ECARTS)


if __name__ == "__main__":
    main()
