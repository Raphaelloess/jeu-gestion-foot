#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Course vers le point de chute d'un ballon en l'air (R57, précision du 2026-12-11 ; tâche 2.1c) : calcul pas par
pas (0,1 s) de ce que change la règle corrigée, pour specs/moteur-de-match/01-etapes-1-2.md.

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/chute_lobee.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise course.py (R8) et defense.py (R85, le vol d'une
passe lobée), qui lit les valeurs de réglage dans jeu/donnees/reglages/agents.json.

Les deux règles comparées :
- ANCIENNE : un joueur qui court au point de chute d'un ballon lobé court « sans freinage » (R57 d'origine).
  Le point de chute ne bouge pas : le joueur arrive lancé, le dépasse, fait demi-tour, et recommence.
- CORRIGÉE : tant que le ballon est en l'air, cette course se fait avec le freinage de R8. Le joueur se pose sur
  le point de chute et y attend le ballon. Rien d'autre ne change dans R57.

- VARIANTE (section 4, proposée le 2026-12-11, en attente de la réponse de Raphaël ; à coder par la tâche 2.1d) :
  le joueur ne freine que s'il estime arriver au point avant le ballon ; sinon il l'attaque en courant, sans
  freinage. Il le décide une seule fois, au pas où il prend ce point d'accès. Trois règles sont alors comparées :
  « ancienne » (jamais de freinage), « toujours » (la règle corrigée, codée à la tâche 2.1c) et « variante ».

Ce qu'on doit voir : deux tableaux (la distance du joueur au point de chute, pas par pas, avec chaque règle), la
section 4 (les choix de la variante sur S35, puis le centre du test « R53_Centre » joué avec les trois règles),
le bloc « VALEURS À REPORTER », puis, en dernière ligne, « RÉSULTAT : aucun écart ».
Deux sortes de lignes, comme dans defense.py :
- CONFORME / ÉCART : une valeur écrite dans la spécification, ou mesurée sur le moteur, comparée à ce que le
  programme calcule ;
- À REPORTER : une valeur que personne ne pouvait calculer à la main ; elle n'est comparée à rien.

ÉTAT AU 2026-12-11, À LIRE : écrit par design-technique, qui n'a aucun outil pour exécuter un programme.
Les sections 1 à 3 ont été lancées par le CEO le 2026-12-11 (chute_lobee-sortie.txt : aucun écart).
LA SECTION 4 N'A JAMAIS ÉTÉ LANCÉE. En cas d'ÉCART, le programme fait foi, sauf erreur de programme : rendre la
ligne ÉCART à design-technique.

Limites, dites telles quelles : le gardien provisoire ne bouge pas (le ballon reste dans l'axe, R68 ne le déplace
pas) ; aucun tirage n'est fait ; la passe est sans erreur ; le vol est celui de defense.py (R13).
Limites de la section 4 : un seul joueur est rejoué (A9) ; le contact est cherché par centièmes de pas tant que
le ballon est en l'air, et seulement à la fin de chaque pas une fois qu'il roule ; quand le ballon roule, le joueur
court vers la place du ballon dans l'état du pas (le point d'accès de R57 pour un ballon au sol n'est pas rejoué).
Ce qui se passe après la dernière retombée est donc une indication, jamais une ligne CONFORME.
s14-longue et s28 ne sont pas rejouées ici : ce sont des situations à onze contre onze, avec des tirages, que
seul le moteur sait jouer. Elles se constatent à la tâche 2.1d (voir la spécification, sous R57).
"""

import math
import os
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, ICI)
import course  # noqa: E402
import ballon  # noqa: E402
import defense  # noqa: E402

R = defense.R
DT = course.DT
fr = course.fr
controle = course.controle
controle_vrai = course.controle_vrai
jr = defense.jr
dist = defense.dist
ou = defense.ou
joueur = defense.joueur

A_REPORTER = []


def noter(texte):
    A_REPORTER.append(texte)
    print("  À REPORTER  " + texte)


def reaction_en_pas(j):
    """R57 : nombre de pas pendant lesquels le joueur garde la cible de sa Décision (comme dans defense.vol_lobe)."""
    # Tâche 2.2e : la formule de la spécification, sous R57 « Le temps de réaction » (7 pas à 50 ; 3 avant).
    return defense.reaction_en_pas(j.anticipation)


def course_au_point(u, v, chute, sans_freinage, duree):
    """
    Un joueur (attributs à 50) part de (u ; v), à l'arrêt, vers le point de chute, sa réaction écoulée.
    Rend (trames, réaction). Une trame : (pas, distance au point de chute, vitesse, de quel côté du point : avant
    ou après, le long de la droite départ-chute).
    """
    j = joueur("A", 10, u, v)
    depart = ou(j)
    longueur = dist(depart, chute)
    ax, ay = (chute[0] - depart[0]) / longueur, (chute[1] - depart[1]) / longueur
    reaction = reaction_en_pas(j)
    trames = [(0, longueur, 0.0, -longueur)]
    for k in range(1, duree + 1):
        if k > reaction:
            course.pas_nouveau(j, chute, 1.0, 105.0, 68.0, sans_freinage=sans_freinage)
        avance = (j.x - depart[0]) * ax + (j.y - depart[1]) * ay
        trames.append((k, dist(ou(j), chute), defense.rapidite(j), avance - longueur))
    return trames, reaction


def lire(trames):
    """
    Ce qu'on lit d'une course : dépassement le plus grand ; pas de pose (le premier pas à partir duquel le joueur est
    sur le point dans toutes les trames, ou None : avec l'ancienne règle il peut passer exactement sur le point, lancé,
    et en repartir) ; s'il reste posé ; nombre de traversées du point.
    """
    depassement = max(0.0, max(t[3] for t in trames))
    pose = None
    for t in reversed(trames):
        if t[1] != 0.0:
            break
        pose = t[0]
    reste = pose is not None
    passages = 0
    for avant, apres in zip(trames, trames[1:]):
        # À un milliardième de mètre près, le joueur est « sur » le point : ce n'est pas une traversée.
        if (avant[3] < -1e-9 and apres[3] > 1e-9) or (avant[3] > 1e-9 and apres[3] < -1e-9):
            passages += 1
    return depassement, pose, reste, passages


def tableau(titre, trames, pas_a_montrer):
    print()
    print(titre)
    print("   pas | distance au point de chute (m) | vitesse (m/s) | où il est")
    for t in trames:
        if t[0] in pas_a_montrer:
            cote = "posé dessus" if t[1] == 0.0 else ("avant le point" if t[3] < 0.0 else "après le point (il l'a dépassé)")
            print("  %4d | %30s | %13s | %s" % (t[0], fr(t[1]), fr(t[2]), cote))


# ---------------------------------------------------------------------------------------- la variante (section 4)

def duree_de_course(j, x):
    """R57 : la durée de course estimée par le joueur sur la distance x, comme s'il partait arrêté."""
    a = course.acceleration_maximale(j)
    m = course.vitesse_maximale(j)
    if x <= m * m / (2.0 * a):
        return math.sqrt(2.0 * x / a)
    return m / a + (x - m * m / (2.0 * a)) / m


def choix(j, point, reaction_restante, vol_restant):
    """
    La variante, au pas où le joueur prend son point d'accès : rend (attend, temps d'accès estimé, vol restant).
    « attend » est vrai s'il estime arriver avant le ballon, ou en même temps (égalité comprise, à un
    milliardième de seconde près) : il court alors avec le freinage de R8. Sinon il attaque, sans freinage.
    """
    x = max(0.0, dist(ou(j), point) - R["controle.rayon"])
    temps = reaction_restante + duree_de_course(j, x)
    return temps <= vol_restant + 1e-9, temps, vol_restant


def vols_du_ballon(longueur):
    """
    Un ballon lobé sans erreur sur « longueur » mètres, le long de l'axe des x, frappé à l'instant 0 depuis x = 0
    (R13, R14) : son premier vol et ses rebonds. Rend (la liste des vols, l'instant où il se met à rouler, sa
    place à cet instant, sa vitesse à cet instant).
    """
    vs, g = R["passe.lobee_vitesse"], R["ballon.gravite"]
    liste = []
    t, x, vx, vz = 0.0, 0.0, vs, g * (longueur / vs) / 2.0
    for _ in range(int(R["ballon.rebonds_max"]) + 1):
        duree = 2.0 * vz / g
        liste.append({"t": t, "x": x, "vx": vx, "vz": vz, "duree": duree})
        t, x = t + duree, x + vx * duree
        vx, vz = vx * R["ballon.conservation_rebond"], vz * R["ballon.rebond"]
    return liste, t, x, vx


def ballon_en_l_air(liste, t):
    """Rend (numéro du vol, x du ballon, hauteur) à l'instant t, avant qu'il ne roule."""
    dernier = len(liste) - 1
    for i, v in enumerate(liste):
        if t < v["t"] + v["duree"] or i == dernier:
            tau = t - v["t"]
            h = v["vz"] * tau - R["ballon.gravite"] * tau * tau / 2.0
            return i, v["x"] + v["vx"] * tau, max(0.0, h)
    return dernier, liste[dernier]["x"], 0.0


# Le centre du test « R53_Centre » (jeu/tests/Match.Agents/TestsDuBallonJoue.cs) : A6, en (95 ; 25), centre sans
# erreur vers Z = (96 ; 0). A9 attend en (96 − écart ; 0). Le calcul se fait dans un repère tourné : le ballon
# part de (0 ; 0) et vole le long de l'axe des x ; Z est en (longueur ; 0).
CENTRE_DX, CENTRE_DY = 1.0, 25.0


def centre(ecart, regle, duree=40):
    """
    Joue le centre pendant « duree » pas, avec A9 (attributs à 50) à « ecart » mètres de Z, à l'arrêt.
    « regle » : « ancienne » (jamais de freinage), « toujours » (freinage tant que le ballon est en l'air, tâche
    2.1c) ou « variante ». Rend un dictionnaire : trames (pas, distance de A9 à Z, vitesse de A9), choix (par numéro
    de vol : attend, temps d'accès estimé, vol restant, pas du choix), contact (pas, x, hauteur du ballon, en l'air
    ou non) ou None, fin_du_premier_rebond (le pas où le ballon retombe pour la deuxième fois).
    """
    longueur = math.hypot(CENTRE_DX, CENTRE_DY)
    liste, t_roule, x_roule, w_roule = vols_du_ballon(longueur)
    z = (longueur, 0.0)
    # A9 est à « ecart » de Z, du côté d'où vient le ballon de 1 m sur 25 : même géométrie que sur le terrain.
    j = joueur("A", 9, 52.5 + longueur - ecart * CENTRE_DX / longueur, 0.0 - ecart * CENTRE_DY / longueur)
    reaction = reaction_en_pas(j)
    choix_faits = {}
    trames = [(0, dist(ou(j), z), 0.0)]
    contact = None
    balle_x = 0.0                       # place du ballon dans l'état du pas (fin du pas précédent)
    roule_x, roule_w = x_roule, w_roule
    for k in range(1, duree + 1):
        t0 = (k - 1) * DT
        fin = k * DT
        if k > reaction:
            if t0 < t_roule:
                i, _bx, _h = ballon_en_l_air(liste, t0)
                v = liste[i]
                point = (v["x"] + v["vx"] * v["duree"], 0.0)
                if i not in choix_faits:
                    attend, temps, vol = choix(j, point, 0.0, v["t"] + v["duree"] - t0)
                    choix_faits[i] = (attend, temps, vol, k)
                if regle == "ancienne":
                    sans = True
                elif regle == "toujours":
                    sans = False
                else:
                    sans = not choix_faits[i][0]
                course.pas_nouveau(j, point, 1.0, 105.0, 68.0, sans_freinage=sans)
            else:
                course.pas_nouveau(j, (balle_x, 0.0), 1.0, 105.0, 68.0, sans_freinage=True)
        # Le ballon pendant ce pas : en l'air, le contact est cherché par centièmes de pas.
        for m in range(1, 101):
            t = t0 + m * DT / 100.0
            if t >= t_roule:
                break
            _i, bx, h = ballon_en_l_air(liste, t)
            if h <= R["ballon.hauteur_pied"] and dist(ou(j), (bx, 0.0)) <= R["controle.rayon"] + 1e-9:
                contact = {"pas": k, "x": bx, "h": h, "en_l_air": True}
                break
        if contact is None:
            if fin > t_roule:
                reste = fin - t_roule if t0 < t_roule else DT
                parcouru, roule_w, _a = ballon.pas_de_roulement(roule_w, "nouveau", reste)
                roule_x += parcouru
                balle_x = roule_x
                if dist(ou(j), (balle_x, 0.0)) <= R["controle.rayon"] + 1e-9:
                    contact = {"pas": k, "x": balle_x, "h": 0.0, "en_l_air": False}
            else:
                _i, balle_x, _h = ballon_en_l_air(liste, fin)
        trames.append((k, dist(ou(j), z), defense.rapidite(j)))
        if contact is not None:
            break
    fin_du_premier_rebond = int(math.ceil((liste[1]["t"] + liste[1]["duree"]) / DT - 1e-9))
    return {"trames": trames, "choix": choix_faits, "contact": contact, "fin_du_premier_rebond": fin_du_premier_rebond,
            "longueur": longueur, "chute": int(math.ceil(liste[0]["duree"] / DT - 1e-9))}


def dire_le_centre(r):
    c = r["contact"]
    if c is None:
        return "aucun contrôle en %d pas" % (len(r["trames"]) - 1)
    if c["en_l_air"]:
        return "contrôle au pas %d, à %s m après Z, ballon à %s m de haut" % (c["pas"], fr(c["x"] - r["longueur"], 2), fr(c["h"], 2))
    return "ballon rejoint au pas %d, quand il roule, à %s m après Z (indication)" % (c["pas"], fr(c["x"] - r["longueur"], 2))


def dire_les_choix(r):
    morceaux = []
    for i in sorted(r["choix"]):
        attend, temps, vol, k = r["choix"][i]
        morceaux.append("pas %d (%s) : estimé %s s, vol restant %s s : %s"
                        % (k, "premier vol" if i == 0 else "rebond %d" % i, fr(temps, 2), fr(vol, 2),
                           "il attend" if attend else "il attaque"))
    return " ; ".join(morceaux)


def section_variante():
    print()
    print("4. VARIANTE (proposée le 2026-12-11, en attente de Raphaël) : le joueur ne freine que s'il estime arriver avant le ballon.")
    print("   Le choix est fait une fois, au pas où il prend son point d'accès : temps d'accès de R57 (réaction restante + course")
    print("   estimée, départ arrêté) comparé à la durée de vol restante. Plus petit ou égal : il attend (freinage). Sinon : il attaque.")

    # ------------------------------------------------------------------ 4.1 S35
    print()
    print("4.1 S35 : chacun estime arriver avant le ballon, donc freine. Les sections 2 et 3 valent telles quelles pour la variante.")
    vs = R["passe.lobee_vitesse"]
    cas = [("variante « gardien, A10 et B4 », A10 en (100 ; 1)", joueur("A", 10, 100.0, 1.0), jr(102.5, 0.0), 45.0),
           ("variante « gardien, A10 et B4 », B4 en (100 ; −1)", joueur("B", 4, 100.0, -1.0), jr(102.5, 0.0), 45.0),
           ("45 m, A10 sur le point de chute", joueur("A", 10, 85.0, 0.0), jr(85.0, 0.0), 45.0),
           ("45 m, B4 à 0,5 m du point", joueur("B", 4, 85.5, 0.0), jr(85.0, 0.0), 45.0),
           ("44 m, B4 à 0,5 m du point", joueur("B", 4, 84.5, 0.0), jr(84.0, 0.0), 44.0),
           ("30 m, B4 à 0,5 m du point", joueur("B", 4, 70.5, 0.0), jr(70.0, 0.0), 30.0)]
    premier = None
    for nom, j, point, longueur in cas:
        reaction = reaction_en_pas(j)
        attend, temps, vol = choix(j, point, 0.0, longueur / vs - reaction * DT)
        if premier is None:
            premier = (temps, vol)
        controle_vrai("S35, %s : il attend (au pas %d : temps d'accès estimé %s s, vol restant %s s)"
                      % (nom, reaction + 1, fr(temps, 2), fr(vol, 2)), attend)
    controle("S35, A10 en (100 ; 1) : temps d'accès estimé au pas 4 (s)", premier[0], 0.92, 0.005, 2)
    controle("S35, A10 en (100 ; 1) : vol restant au pas 4 (s)", premier[1], 2.70, 0.005, 2)

    # ------------------------------------------------------------------ 4.2 le centre de R53_Centre
    print()
    print("4.2 Le centre du test « R53_Centre » : A6, en (95 ; 25), centre sans erreur vers Z = (96 ; 0) ; A9 (attributs à 50) à l'arrêt.")
    r6 = {regle: centre(6.0, regle) for regle in ("ancienne", "toujours", "variante")}
    print("   Le ballon retombe en Z pendant le pas %d, et une deuxième fois pendant le pas %d."
          % (r6["toujours"]["chute"], r6["toujours"]["fin_du_premier_rebond"]))
    controle("le ballon retombe en Z pendant le pas (mesuré sur le moteur : 17)", r6["toujours"]["chute"], 17)

    print()
    print("   A9 à 6 m de Z, en (90 ; 0) : la mise en place d'origine du test.")
    for regle in ("ancienne", "toujours", "variante"):
        print("   %-9s : %s. Choix : %s" % (regle, dire_le_centre(r6[regle]), dire_les_choix(r6[regle])))
    print("   pas | ancienne : distance à Z, vitesse | toujours : distance à Z, vitesse | variante : distance à Z, vitesse")
    for k in range(0, 27):
        ligne = "  %4d" % k
        for regle in ("ancienne", "toujours", "variante"):
            t = r6[regle]["trames"]
            ligne += " | %s" % ("%14s m, %s m/s" % (fr(t[k][1]), fr(t[k][2])) if k < len(t) else "%27s" % "(ballon contrôlé)")
        print(ligne)
    print()

    # La règle « toujours » : ce que le moteur a mesuré à la tâche 2.1c (test R57_CeQueCouteLeFreinage).
    t = r6["toujours"]["trames"]
    if len(t) > 17:
        controle("toujours freiner, 6 m : vitesse de A9 au pas 15 (mesuré sur le moteur)", t[15][2], 5.141, 0.001)
        controle("toujours freiner, 6 m : vitesse de A9 au pas 16 (mesuré sur le moteur)", t[16][2], 5.201, 0.001)
        controle("toujours freiner, 6 m : vitesse de A9 au pas 17 (mesuré sur le moteur)", t[17][2], 4.601, 0.001)
        controle("toujours freiner, 6 m : distance de A9 à Z au pas 17 (mesuré sur le moteur)", t[17][1], 1.50, 0.006, 2)
    else:
        controle_vrai("toujours freiner, 6 m : la course dure au moins 17 pas", False)
    c = r6["toujours"]["contact"]
    controle_vrai("toujours freiner, 6 m : A9 ne joue le ballon ni à sa retombée ni pendant son premier rebond (moteur : « sans_suite »)",
                  c is None or c["pas"] > r6["toujours"]["fin_du_premier_rebond"])

    # L'ancienne règle : le moteur d'avant la tâche 2.1c donnait « recue ».
    c = r6["ancienne"]["contact"]
    controle_vrai("ancienne règle, 6 m : A9 contrôle le ballon en l'air (moteur d'avant 2.1c : « recue »)",
                  c is not None and c["en_l_air"])

    # La variante.
    attend, temps, vol, k = r6["variante"]["choix"][0]
    controle("variante, 6 m : pas du choix", k, 4)
    controle("variante, 6 m : temps d'accès estimé, racine(2 × 5 / 4) (s)", temps, 1.58, 0.005, 2)
    controle("variante, 6 m : vol restant (s)", vol, 1.37, 0.005, 2)
    controle_vrai("variante, 6 m : il estime arriver après le ballon, il attaque (sans freinage)", not attend)
    controle_vrai("variante, 6 m : tous ses choix sont « il attaque »", all(not x[0] for x in r6["variante"]["choix"].values()))
    controle_vrai("variante, 6 m : la course de A9 est, trame pour trame, celle de l'ancienne règle",
                  r6["variante"]["trames"] == r6["ancienne"]["trames"])
    cv = r6["variante"]["contact"]
    controle_vrai("variante, 6 m : A9 contrôle le ballon, au même pas qu'avec l'ancienne règle (le centre redevient « recue »)",
                  cv is not None and c is not None and cv["pas"] == c["pas"] and cv["en_l_air"])
    noter("centre de R53_Centre, A9 à 6 m : ancienne règle : %s ; toujours freiner (2.1c) : %s ; variante : %s"
          % (dire_le_centre(r6["ancienne"]), dire_le_centre(r6["toujours"]), dire_le_centre(r6["variante"])))
    noter("centre de R53_Centre, A9 à 6 m, choix de la variante : %s" % dire_les_choix(r6["variante"]))
    if len(r6["ancienne"]["trames"]) > 17:
        noter("centre de R53_Centre, A9 à 6 m, au pas 17 (celui de la retombée) : A9 est à %s m de Z avec l'ancienne règle et la variante, à %s m quand il freine toujours"
              % (fr(r6["ancienne"]["trames"][17][1], 2), fr(r6["toujours"]["trames"][17][1], 2)))

    print()
    print("   A9 à 2 m de Z, en (94 ; 0) : la mise en place du test depuis la tâche 2.1c.")
    r2 = {regle: centre(2.0, regle) for regle in ("ancienne", "toujours", "variante")}
    for regle in ("ancienne", "toujours", "variante"):
        print("   %-9s : %s. Choix : %s" % (regle, dire_le_centre(r2[regle]), dire_les_choix(r2[regle])))
    attend, temps, vol, k = r2["variante"]["choix"][0]
    controle("variante, 2 m : temps d'accès estimé, racine(2 × 1 / 4) (s)", temps, 0.71, 0.005, 2)
    controle_vrai("variante, 2 m : il estime arriver avant le ballon, il attend (freinage)", attend)
    controle_vrai("variante, 2 m : la course de A9 est, trame pour trame, celle de la règle « toujours »",
                  r2["variante"]["trames"] == r2["toujours"]["trames"])
    c = r2["toujours"]["contact"]
    controle_vrai("toujours freiner et variante, 2 m : A9 contrôle le ballon en l'air (moteur : « recue »)",
                  c is not None and c["en_l_air"])
    noter("centre de R53_Centre, A9 à 2 m : toujours freiner et variante : %s" % dire_le_centre(r2["variante"]))

    # ------------------------------------------------------------------ 4.3 de 1 à 10 m
    print()
    print("4.3 Le même centre, A9 de 1 à 10 m de Z : ce que donne chaque règle en 40 pas (aucune ligne CONFORME : c'est une indication")
    print("    pour design-tactique, qui dira si la variante laisse un cas où le joueur manque encore le ballon).")
    print("   écart | choix de la variante au pas 4 | ancienne | toujours | variante")
    manques = {"ancienne": [], "toujours": [], "variante": []}
    bascule = None
    for metres in range(1, 11):
        r = {regle: centre(float(metres), regle) for regle in ("ancienne", "toujours", "variante")}
        attend, temps, vol, _k = r["variante"]["choix"][0]
        if not attend and bascule is None:
            bascule = metres
        print("   %3d m | %s (estimé %s s, vol %s s) | %s | %s | %s"
              % (metres, "il attend " if attend else "il attaque", fr(temps, 2), fr(vol, 2),
                 dire_le_centre(r["ancienne"]), dire_le_centre(r["toujours"]), dire_le_centre(r["variante"])))
        for regle in manques:
            c = r[regle]["contact"]
            if c is None or not c["en_l_air"] or c["pas"] > r[regle]["fin_du_premier_rebond"]:
                manques[regle].append(metres)

    def liste(nombres):
        return ", ".join("%d m" % x for x in nombres) if nombres else "aucune"

    noter("centre de R53_Centre, A9 de 1 à 10 m de Z, par pas de 1 m : la variante attaque à partir de %s ; distances où A9 n'a pas contrôlé "
          "le ballon avant sa deuxième retombée : ancienne règle : %s ; toujours freiner : %s ; variante : %s"
          % ("%d m" % bascule if bascule is not None else "aucune distance", liste(manques["ancienne"]),
             liste(manques["toujours"]), liste(manques["variante"])))


def main():
    print("COURSE AU POINT DE CHUTE D'UN BALLON EN L'AIR (R57), pas par pas de 0,1 s.")
    print("Réglages lus dans jeu/donnees/reglages/agents.json (%d valeurs)." % len(R))
    for nom in course.REGLAGES:
        course.REGLAGES[nom] = R[nom]

    chute = jr(102.5, 0.0)
    vol = int(round((102.5 - 57.5) / R["passe.lobee_vitesse"] / DT))

    # ------------------------------------------------------------------ 1. un joueur seul
    print()
    print("1. Un joueur seul : A10 (attributs à 50) part de (100 ; 1), à l'arrêt, vers le point de chute (102,5 ; 0).")
    print("   Le ballon, frappé au pas 1 depuis (57,5 ; 0), touche le sol au pas %d." % vol)
    ancien, reaction = course_au_point(100.0, 1.0, chute, True, 60)
    nouveau, _reaction = course_au_point(100.0, 1.0, chute, False, 60)
    controle("distance à parcourir (m) : racine(2,5² + 1²)", ancien[0][1], 2.693, 0.001)
    tableau("   ANCIENNE règle (sans freinage)", ancien, range(0, 41))
    tableau("   Règle CORRIGÉE (freinage de R8)", nouveau, range(0, 41))
    print()

    dep_a, pose_a, reste_a, passages_a = lire(ancien)
    dep_n, pose_n, reste_n, passages_n = lire(nouveau)

    controle_vrai("ancienne règle : le joueur dépasse le point de chute (dépassement calculé : %s m)" % fr(dep_a, 2), dep_a > 0.0)
    noter("ancienne règle (sans freinage), A10 seul, 2,69 m à faire : part au pas %d ; dépasse le point de chute de %s m au plus ; "
          "le traverse %d fois en 60 pas ; %s ; dans la trame du pas 28 (un pas avant le duel de S35), il est à %s m du point, à %s m/s"
          % (reaction + 1, fr(dep_a, 2), passages_a,
             "n'y est pas posé pour de bon en 60 pas" if not reste_a else "n'y est posé pour de bon qu'au pas %d" % pose_a,
             fr(ancien[28][1], 2), fr(ancien[28][2], 2)))

    controle_vrai("règle corrigée : le joueur ne dépasse jamais le point de chute (dépassement calculé : %s m)" % fr(dep_n, 6),
                  dep_n <= 1e-9)
    controle_vrai("règle corrigée : il ne traverse jamais le point", passages_n == 0)
    controle_vrai("règle corrigée : il se pose exactement sur le point de chute", pose_n is not None)
    controle_vrai("règle corrigée : il n'en repart pas (toutes les trames suivantes sont sur le point, à l'arrêt)", reste_n)
    controle_vrai("règle corrigée : il est posé avant que le ballon n'arrive (pas %s, le duel est au pas 29)" % pose_n,
                  pose_n is not None and pose_n < 29)
    if pose_n is not None:
        x = max(0.0, ancien[0][1] - R["controle.rayon"])
        a = R["deplacement.acceleration_plancher"] + 0.5 * R["deplacement.acceleration_etendue"]
        m = R["deplacement.vitesse_plancher"] + 0.5 * R["deplacement.vitesse_etendue"]
        estime = math.sqrt(2.0 * x / a) if x <= m * m / (2.0 * a) else m / a + (x - m * m / (2.0 * a)) / m
        noter("règle corrigée, A10 seul : part au pas %d, posé sur le point de chute au pas %d, soit %s s de course "
              "(la formule de R57, qui reste l'estimation du joueur, donne %s s pour arriver à controle.rayon du point)"
              % (reaction + 1, pose_n, fr((pose_n - reaction) * DT, 1), fr(estime, 2)))

    # ------------------------------------------------------------------ 2. S35, variante « gardien, A10 et B4 »
    print()
    print("2. S35, variante « gardien, A10 et B4 » : passe lobée de (57,5 ; 0) vers (102,5 ; 0) ; A10 en (100 ; 1), "
          "B4 en (100 ; −1) ; gardien provisoire en (103 ; 0)")

    def variante(sans_freinage):
        champ = [joueur("A", 10, 100.0, 1.0, taille=190), joueur("B", 4, 100.0, -1.0, taille=170)]
        return defense.vol_lobe(57.5, 102.5, champ, jr(103.0, 0.0), sans_freinage=sans_freinage), champ

    c, champ = variante(True)
    print("   ANCIENNE règle : " + defense.dire_le_contact(c))
    controle_vrai("ancienne règle : il y a duel", c["quoi"] == "duel")
    if c["quoi"] == "duel":
        # Ces trois nombres sont ceux que defense.py a affichés le 2026-12-11 (defense-sortie.txt) : les retrouver
        # prouve que ce programme calcule comme lui.
        controle("ancienne règle : pas du duel", c["pas"], 29)
        controle("ancienne règle : u du ballon au duel (m)", c["u"], 100.63, 0.006, 2)
        controle("ancienne règle : hauteur du ballon au duel (m)", c["h"], 1.76, 0.006, 2)
        controle("ancienne règle : distance du gardien au ballon (m)", c["gardien_a"], 2.37, 0.006, 2)
        noter("S35, gardien, A10 et B4, ancienne règle : au duel, A10 est à %s m du point de chute et B4 à %s m (ils ne l'attendent pas : ils oscillent)"
              % (fr(dist(ou(champ[0]), chute), 2), fr(dist(ou(champ[1]), chute), 2)))

    c, champ = variante(False)
    print("   Règle CORRIGÉE : " + defense.dire_le_contact(c))
    controle_vrai("règle corrigée : il y a duel, avant la prise du gardien", c["quoi"] == "duel")
    if c["quoi"] == "duel":
        controle_vrai("règle corrigée : A10 et B4 sont posés sur le point de chute au moment du duel",
                      all(defense.meme_point(ou(j), chute) and defense.rapidite(j) == 0.0 for j in champ))
        controle_vrai("règle corrigée : duel au pas 29 (ou 30 selon l'arrondi : égalité exacte, précision sous R85) : pas %d" % c["pas"],
                      c["pas"] in (29, 30))
        controle("règle corrigée : u du ballon au duel (m) : 102,5 − 1,5", c["u"], 101.0, 0.01, 2)
        controle("règle corrigée : hauteur du ballon au duel (m)", c["h"], 1.42, 0.01, 2)
        controle("règle corrigée : distance du gardien au ballon (m)", c["gardien_a"], 2.0, 0.01, 2)
        controle_vrai("règle corrigée : le gardien n'est pas à portée (portée %s m)" % fr(R["gardien_provisoire.portee"], 2),
                      c["gardien_a"] > R["gardien_provisoire.portee"])
        noter("S35, gardien, A10 et B4, règle corrigée : %s ; le gardien est alors à %s m du ballon"
              % (defense.dire_le_contact(c), fr(c["gardien_a"], 2)))

    # ------------------------------------------------------------------ 3. le reste de S35 ne change pas
    print()
    print("3. Le reste de S35 avec la règle corrigée (rien ne doit changer : A10 attend déjà au point de chute, B4 n'a que 0,5 m à faire)")

    def principale(u_depart, u_chute, avec_b=True):
        champ = [joueur("A", 10, u_chute, 0.0, taille=190)]
        if avec_b:
            champ.append(joueur("B", 4, u_chute + 0.5, 0.0, taille=170))
        return defense.vol_lobe(u_depart, u_chute, champ, None, sans_freinage=False)

    c = principale(40.0, 85.0)
    print("   45 m : " + defense.dire_le_contact(c))
    controle_vrai("45 m : duel aérien", c["quoi"] == "duel")
    if c["quoi"] == "duel":
        controle("45 m : u du ballon au duel (m)", c["u"], 83.5, 0.01, 2)
        controle("45 m : hauteur du ballon au duel (m)", c["h"], 1.42, 0.01, 2)
    c = principale(40.0, 84.0)
    print("   44 m : " + defense.dire_le_contact(c))
    controle_vrai("44 m : duel aérien", c["quoi"] == "duel")
    if c["quoi"] == "duel":
        controle("44 m : u du ballon au duel (m)", c["u"], 82.5, 0.01, 2)
        controle("44 m : hauteur du ballon au duel (m)", c["h"], 1.39, 0.01, 2)
    c = principale(40.0, 85.0, avec_b=False)
    print("   45 m, sans B4 : " + defense.dire_le_contact(c))
    controle_vrai("sans B4 : contrôle du pied par A10", c["quoi"] == "controle")
    if c["quoi"] == "controle":
        controle("sans B4 : hauteur du ballon au contrôle (m)", c["h"], 0.96, 0.01, 2)
    c = principale(40.0, 70.0)
    print("   30 m : " + defense.dire_le_contact(c))
    controle_vrai("30 m : pas de duel aérien", c["quoi"] != "duel")

    # ------------------------------------------------------------------ 4. la variante
    section_variante()

    # ------------------------------------------------------------------ fin
    print()
    print("VALEURS À REPORTER dans specs/moteur-de-match/01-etapes-1-2.md (sous R57, précision du 2026-12-11, et S35) :")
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
