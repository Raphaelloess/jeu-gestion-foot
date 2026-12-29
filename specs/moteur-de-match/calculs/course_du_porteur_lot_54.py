#!/usr/bin/env python3
"""Lot 54 : la course du porteur, la loi du moteur (R7, R8, R61) comparée aux mesures réelles. Rien ici ne touche au moteur.

Modes :
  loi [ATTR_VITESSE ATTR_ACCEL]        : la loi du moteur, rejouée en Python (copie de Match.Agents.Etat/PasDuJoueur.Deplacer, étapes 1 à 4, sans les bornes du terrain), pour un joueur
                                         qui part de l'arrêt : 5, 10 et 20 m en ligne droite sans et avec ballon (la loi actuelle puis les paramètres du lot 54), et le zigzag de 20 m.
  longs JOURNAL...                     : les possessions de joueur de champ les plus longues en distance (début, durée, distance, vitesse moyenne) : où regarder.
  distance JOURNAL...                  : la distance parcourue par chaque équipe (joueurs de champ), en km.
  decisions                            : le porteur qui conduit en ligne droite avec une décision toutes les 0,5 s : la vitesse tenue avec et sans le freinage de R8 vers le point visé (R279).
  virages                              : 20 m avec ballon après un virage de 0, 45, 90, 135 et 180°, loi actuelle contre R278 et R279.
  reel                                 : les valeurs réelles lues (voir les sources plus bas) et leurs rapports.
  journaux JOURNAL...                  : courbes de vitesse du porteur sur journaux de match (réception, démarrage, croisière) ; temps de 20 m avec ballon depuis l'arrêt et depuis un virage.
  (les paramètres du lot 54 se donnent par --part-vitesse, --part-acceleration, --virage)

SOURCES (lues le 2026-12-29, Europe PMC, texte intégral) :
- Preissler et coll., Sci. Rep. 2023, PMC9807573 : 33 joueuses professionnelles, sprint de 20 m (départ à 30 cm de la première cellule, chronométré aux cellules), moyenne de vitesse sur 20 m : sans ballon 22,39 km/h,
  avec ballon 20,37 km/h (5 à 8 touches de balle, extérieur du pied), zigzag de 20 m (4 sections de 5 m, cônes à 100°) sans ballon 13,81 km/h.
- Jaziri et coll. (J Hum Kinet, 2026, 10.5114/jhk/204820, PMC13551331) : 52 joueurs professionnels (première division tunisienne), sprint de 30 m sur herbe, départ de l'arrêt (vidéo 240 images par seconde),
  au moins quatre touches de balle en dribble. Tableau 1 : T5 et T20 sans ballon et avec ballon ; V0 et F0 du profil force-vitesse (Samozino) sans et avec ballon, par poste.
  (Le nom de l'auteur principal n'est pas dans le texte lu : la référence est donnée par le DOI.)
"""
import math
import sys

# ------------------------------------------------------------------ valeurs réelles (Tableau 1 de PMC13551331, par poste cD, WD, cM, WM, F ; effectifs 10, 10, 12, 11, 9)
EFFECTIFS = (10, 10, 12, 11, 9)
T5_SANS = (1.30, 1.25, 1.24, 1.23, 1.25)
T5_AVEC = (1.49, 1.49, 1.47, 1.40, 1.40)
T20_SANS = (3.37, 3.34, 3.27, 3.24, 3.24)
T20_AVEC = (3.78, 3.66, 3.68, 3.54, 3.52)
V0_SANS = (8.29, 8.57, 8.34, 8.56, 8.68)
V0_AVEC = (7.60, 8.20, 7.90, 8.05, 8.23)
F0_SANS = (8.93, 8.87, 10.02, 9.76, 9.63)
F0_AVEC = (6.69, 6.74, 7.10, 7.80, 7.70)


def moyenne_ponderee(valeurs):
    return sum(v * n for v, n in zip(valeurs, EFFECTIFS)) / sum(EFFECTIFS)


def reel():
    t5s, t5a = moyenne_ponderee(T5_SANS), moyenne_ponderee(T5_AVEC)
    t20s, t20a = moyenne_ponderee(T20_SANS), moyenne_ponderee(T20_AVEC)
    v0s, v0a = moyenne_ponderee(V0_SANS), moyenne_ponderee(V0_AVEC)
    f0s, f0a = moyenne_ponderee(F0_SANS), moyenne_ponderee(F0_AVEC)
    print("RÉEL, 52 joueurs professionnels (PMC13551331, moyennes pondérées par l'effectif de chaque poste) :")
    print(f"  T5  : sans ballon {t5s:.3f} s, avec ballon {t5a:.3f} s (rapport des vitesses {t5s / t5a:.3f})")
    print(f"  T20 : sans ballon {t20s:.3f} s ({20 / t20s:.2f} m/s), avec ballon {t20a:.3f} s ({20 / t20a:.2f} m/s) (rapport {t20s / t20a:.3f})")
    print(f"  V0  : sans ballon {v0s:.2f} m/s, avec ballon {v0a:.2f} m/s (rapport {v0a / v0s:.3f})")
    print(f"  F0  : sans ballon {f0s:.2f} N/kg, avec ballon {f0a:.2f} N/kg (rapport {f0a / f0s:.3f})")
    print("RÉEL, 33 joueuses professionnelles (PMC9807573) : 20 m sans ballon 22,39 km/h (6,22 m/s), avec ballon 20,37 km/h (5,66 m/s), rapport 0,910 ; zigzag 13,81 km/h (3,84 m/s), rapport zigzag / ligne droite 0,617.")
    return t5s / t5a, t20s / t20a, v0a / v0s, f0a / f0s


# ------------------------------------------------------------------ la loi du moteur (copie de PasDuJoueur)
DT = 0.1
MARGE = 1e-9


def vitesse_d_approche(distance, baisse, arret_net, plafond):
    if not baisse > 0.0:
        return 0.0, False
    besoin = distance / DT
    bas = 0.0
    n = 0
    while True:
        haut = arret_net + n * baisse
        candidat = (besoin + baisse * n * (n + 1) / 2.0) / (n + 1)
        if candidat <= haut:
            v = candidat if candidat > bas else bas
            return (plafond, False) if v > plafond else (v, n == 0)
        if haut >= plafond:
            return plafond, False
        bas = haut
        n += 1


def deplacer(vmax, amax, part_freinage, vitesse_arret_net, part_demarrage, cible, allure, sans_freinage, etat):
    """R8 étapes 1 à 4 ; etat = [x, y, vx, vy]. Les bornes du terrain (R9) ne servent pas ici."""
    x, y, vx, vy = etat
    baisse = amax * part_freinage * DT
    arret_net = vitesse_d_approche_plancher(vitesse_arret_net, baisse)
    w = math.hypot(vx, vy)
    voulue = voulue_x = voulue_y = 0.0
    arrive = False
    if cible is not None and allure > 0.0:
        dx, dy = cible[0] - x, cible[1] - y
        distance = math.hypot(dx, dy)
        if distance > 0.0:
            plafond = allure * vmax
            if sans_freinage:
                besoin = distance / DT
                arrive = besoin <= plafond
                voulue = besoin if arrive else plafond
            else:
                voulue, arrive = vitesse_d_approche(distance, baisse, arret_net, plafond)
            voulue_x = voulue * dx / distance
            voulue_y = voulue * dy / distance
    ecart_x, ecart_y = voulue_x - vx, voulue_y - vy
    ecart = math.hypot(ecart_x, ecart_y)
    limite = 0.0
    if w <= arret_net * (1.0 + MARGE) and voulue <= w:
        atteinte = True
    else:
        if ecart_x * vx + ecart_y * vy < 0.0:
            limite = baisse
        else:
            part = 1.0
            if vmax > 0.0:
                part = w / vmax if w / vmax < 1.0 else 1.0
            limite = amax * (1.0 + part_demarrage * (1.0 - 2.0 * part)) * DT
        atteinte = ecart <= limite * (1.0 + MARGE)
    if atteinte:
        vx, vy = voulue_x, voulue_y
    else:
        vx += ecart_x * limite / ecart
        vy += ecart_y * limite / ecart
    if vx == 0.0 and vy == 0.0:
        etat[2], etat[3] = 0.0, 0.0
        return
    if atteinte and arrive:
        nx, ny = cible
    else:
        nx, ny = x + vx * DT, y + vy * DT
    etat[0], etat[1], etat[2], etat[3] = nx, ny, vx, vy


def vitesse_d_approche_plancher(arret_net, baisse):
    return arret_net if arret_net > baisse else baisse


# Valeurs de donnees/reglages/agents.json (lues le 2026-12-29)
PLANCHER_V, ETENDUE_V, PLANCHER_A, ETENDUE_A = 5.0, 4.0, 2.0, 4.0
PART_FREINAGE, ARRET_NET, PART_DEMARRAGE = 1.5, 1.2, 0.25
PART_VITESSE_ACTUELLE = 0.8


def limites(attr_vitesse=50.0, attr_acceleration=50.0):
    return PLANCHER_V + ETENDUE_V * attr_vitesse / 100.0, PLANCHER_A + ETENDUE_A * attr_acceleration / 100.0


def ligne_droite(vmax, amax, distances=(5.0, 10.0, 20.0, 30.0), part_acceleration=1.0):
    """Temps pour parcourir chaque distance de l'arrêt, cible lointaine (la conduite vise un point à 5 m, recalculé à chaque pas : même résultat en ligne droite)."""
    etat = [0.0, 0.0, 0.0, 0.0]
    t = 0.0
    sortie = {}
    restantes = list(distances)
    while restantes and t < 30.0:
        deplacer_avec_acceleration(vmax, amax, part_acceleration, (etat[0] + 5.0, etat[1]), False, etat)
        t += DT
        while restantes and etat[0] >= restantes[0]:
            avant = etat[0] - etat[2] * DT
            sortie[restantes[0]] = t - (etat[0] - restantes[0]) / etat[2]
            restantes.pop(0)
            del avant
    return sortie


def zigzag(vmax, amax, deviation, decision_tous_les=1, longueur_section=5.0, sections=4):
    """Le zigzag de 20 m (4 sections de 5 m) joué comme un porteur : tous les « decision_tous_les » pas, il vise le point à 5 m dans la direction du prochain cône ;
    il change de section quand il a parcouru la longueur de la section le long de son axe. Les cônes sont à gauche puis à droite : déviation « deviation » degrés."""
    pts = [(0.0, 0.0)]
    cap = 0.0
    for s in range(sections):
        pts.append((pts[-1][0] + longueur_section * math.cos(cap), pts[-1][1] + longueur_section * math.sin(cap)))
        cap += math.radians(deviation) * (1 if s % 2 == 0 else -1)
    etat = [0.0, 0.0, 0.0, 0.0]
    section = 0
    t = 0.0
    pas = 0
    direction = None
    while section < sections and t < 60.0:
        a, b = pts[section], pts[section + 1]
        if pas % decision_tous_les == 0 or direction is None:
            dx, dy = b[0] - etat[0], b[1] - etat[1]
            n = math.hypot(dx, dy) or 1.0
            direction = (dx / n, dy / n)
        cible = (etat[0] + 5.0 * direction[0], etat[1] + 5.0 * direction[1])
        deplacer(vmax, amax, PART_FREINAGE, ARRET_NET, PART_DEMARRAGE, cible, 1.0, False, etat)
        t += DT
        pas += 1
        # il a atteint le cône quand il est à moins de 0,5 m de lui (arrondi du virage), ou l'a dépassé le long de la section
        if math.hypot(b[0] - etat[0], b[1] - etat[1]) < 0.5 or (etat[0] - a[0]) * (b[0] - a[0]) + (etat[1] - a[1]) * (b[1] - a[1]) >= longueur_section ** 2:
            section += 1
            direction = None
    return t


def conduite_avec_decisions(vmax, amax, tous_les, sans_freinage, distance_visee=5.0, pas_total=100, part_acceleration=1.0):
    """Le porteur qui conduit en ligne droite : tous les « tous_les » pas (la décision, 0,5 s), son point D est remis à « distance_visee » devant lui (R44, R61) ; entre deux décisions il va vers ce point D.
    Rend (vitesses de chaque pas, distance parcourue)."""
    etat = [0.0, 0.0, 0.0, 0.0]
    cible = None
    vitesses_ = []
    for k in range(pas_total):
        if k % tous_les == 0:
            cible = (etat[0] + distance_visee, 0.0)
        deplacer_avec_acceleration(vmax, amax, part_acceleration, cible, sans_freinage, etat)
        vitesses_.append(math.hypot(etat[2], etat[3]))
    return vitesses_, etat[0]


def decisions(attr_vitesse=50.0, attr_acceleration=50.0, part_vitesse=0.94, part_acceleration=0.76):
    vmax, amax = limites(attr_vitesse, attr_acceleration)
    print("CONDUITE EN LIGNE DROITE AVEC UNE DÉCISION TOUTES LES 0,5 s (le point visé D est remis à 5 m devant le porteur à chaque décision) ; vitesse moyenne de la 4e à la 6e seconde de course de l'arrêt (plus bas : la plus basse) :")
    for nom, vm, pa in (("loi actuelle (plafond 0,8, accélération entière)", vmax * PART_VITESSE_ACTUELLE, 1.0), ("R278 (plafond %g, accélération %g)" % (part_vitesse, part_acceleration), vmax * part_vitesse, part_acceleration)):
        for sans in (False, True):
            v, x = conduite_avec_decisions(vm, amax, 5, sans, part_acceleration=pa)
            v1, _ = conduite_avec_decisions(vm, amax, 1, sans, part_acceleration=pa)
            print(f"  {nom}, {'sans freinage vers D (R279)' if sans else 'avec le freinage de R8 vers D'} : {sum(v[40:60]) / 20:.2f} m/s (plafond {vm:.2f} ; plus bas {min(v[40:60]):.2f}) ; distance en 10 s {x:.1f} m ; point D remis à chaque pas : {sum(v1[40:60]) / 20:.2f} m/s")

def apres_un_virage(vmax, amax, angle, part_acceleration=1.0, sans_freinage=False, distance=20.0, vitesse_avant=None):
    """Le porteur court à sa vitesse de croisière (ou « vitesse_avant ») dans la direction +x, puis sa décision lui donne une direction qui fait « angle » degrés avec son cap : temps pour parcourir « distance » mètres de chemin
    depuis ce moment, avec une décision toutes les 0,5 s (le point D remis à 5 m devant lui dans la nouvelle direction)."""
    v0 = vmax if vitesse_avant is None else vitesse_avant
    etat = [0.0, 0.0, v0, 0.0]
    ux, uy = math.cos(math.radians(angle)), math.sin(math.radians(angle))
    cible = None
    chemin = 0.0
    t = 0.0
    vit_min = v0
    for k in range(200):
        if k % 5 == 0:
            cible = (etat[0] + 5.0 * ux, etat[1] + 5.0 * uy)
        x0, y0 = etat[0], etat[1]
        deplacer_avec_acceleration(vmax, amax, part_acceleration, cible, sans_freinage, etat)
        chemin += math.hypot(etat[0] - x0, etat[1] - y0)
        t += DT
        vit_min = min(vit_min, math.hypot(etat[2], etat[3]))
        if chemin >= distance:
            return t, vit_min
    return None, vit_min


def deplacer_avec_acceleration(vmax, amax, part_acceleration, cible, sans_freinage, etat):
    """La loi du moteur avec la part d'accélération de R278 : l'accélération (pas le freinage) est multipliée par « part_acceleration »."""
    x, y, vx, vy = etat
    baisse = amax * PART_FREINAGE * DT
    arret_net = vitesse_d_approche_plancher(ARRET_NET, baisse)
    w = math.hypot(vx, vy)
    dx, dy = cible[0] - x, cible[1] - y
    distance = math.hypot(dx, dy)
    voulue = voulue_x = voulue_y = 0.0
    arrive = False
    if distance > 0.0:
        if sans_freinage:
            besoin = distance / DT
            arrive = besoin <= vmax
            voulue = besoin if arrive else vmax
        else:
            voulue, arrive = vitesse_d_approche(distance, baisse, arret_net, vmax)
        voulue_x, voulue_y = voulue * dx / distance, voulue * dy / distance
    ecart_x, ecart_y = voulue_x - vx, voulue_y - vy
    ecart = math.hypot(ecart_x, ecart_y)
    if w <= arret_net * (1.0 + MARGE) and voulue <= w:
        atteinte = True
    else:
        if ecart_x * vx + ecart_y * vy < 0.0:
            limite = baisse
        else:
            part = min(1.0, w / vmax) if vmax > 0.0 else 1.0
            limite = amax * (1.0 + PART_DEMARRAGE * (1.0 - 2.0 * part)) * DT * part_acceleration
        atteinte = ecart <= limite * (1.0 + MARGE)
    if atteinte:
        vx, vy = voulue_x, voulue_y
    else:
        vx += ecart_x * limite / ecart
        vy += ecart_y * limite / ecart
    if vx == 0.0 and vy == 0.0:
        etat[2], etat[3] = 0.0, 0.0
        return
    nx, ny = (cible if (atteinte and arrive) else (x + vx * DT, y + vy * DT))
    etat[0], etat[1], etat[2], etat[3] = nx, ny, vx, vy


def virages(attr_vitesse=50.0, attr_acceleration=50.0, part_vitesse=0.94, part_acceleration=0.76):
    vmax, amax = limites(attr_vitesse, attr_acceleration)
    print("20 M AVEC BALLON APRÈS UN VIRAGE (le porteur courait à sa croisière, une décision toutes les 0,5 s) : temps pour 20 m de chemin depuis la décision du virage ; vitesse minimale entre-temps.")
    configurations = (("loi actuelle (plafond 0,8)", vmax * PART_VITESSE_ACTUELLE, 1.0, False), ("R278 (plafond %g, accélération %g)" % (part_vitesse, part_acceleration), vmax * part_vitesse, part_acceleration, False),
                      ("R278 + R279 (sans freinage vers D)", vmax * part_vitesse, part_acceleration, True))
    for nom, vm, pa, sans in configurations:
        ligne = []
        for angle in (0.0, 45.0, 90.0, 135.0, 180.0):
            t, vmin = apres_un_virage(vm, amax, angle, pa, sans)
            ligne.append(f"{angle:g}° : {t:.2f} s (min {vmin:.1f} m/s)" if t else f"{angle:g}° : pas en 20 s")
        print(f"  {nom} : " + " ; ".join(ligne))
    print("  depuis l'arrêt (virage de 0°, vitesse avant 0) : ", end="")
    for nom, vm, pa, sans in configurations:
        t, _ = apres_un_virage(vm, amax, 0.0, pa, sans, vitesse_avant=0.0)
        print(f"{nom} {t:.2f} s ; ", end="")
    print()


def loi(attr_vitesse, attr_acceleration, part_vitesse, part_acceleration):
    vmax, amax = limites(attr_vitesse, attr_acceleration)
    print(f"LOI DU MOTEUR, joueur d'attributs vitesse {attr_vitesse:g} et accélération {attr_acceleration:g} : vitesse maximale {vmax:.2f} m/s, accélération maximale {amax:.2f} m/s², freinage {amax * PART_FREINAGE:.2f} m/s².")
    sans = ligne_droite(vmax, amax)
    actuelle = ligne_droite(vmax * PART_VITESSE_ACTUELLE, amax)
    print("  ligne droite, de l'arrêt :")
    for d in (5.0, 10.0, 20.0, 30.0):
        print(f"    {d:g} m : sans ballon {sans[d]:.2f} s ({d / sans[d]:.2f} m/s) ; avec ballon, loi actuelle (part {PART_VITESSE_ACTUELLE:g}) {actuelle[d]:.2f} s ({d / actuelle[d]:.2f} m/s, rapport {sans[d] / actuelle[d]:.3f})", end="")
        if part_vitesse is not None:
            nouvelle = ligne_droite(vmax * part_vitesse, amax, part_acceleration=part_acceleration)
            print(f" ; lot 54 (vitesse {part_vitesse:g}, accélération {part_acceleration:g}) {nouvelle[d]:.2f} s ({d / nouvelle[d]:.2f} m/s, rapport {sans[d] / nouvelle[d]:.3f})")
        else:
            print()
    print("  zigzag de 20 m (4 sections de 5 m), sans ballon, un porteur qui redécide à chaque pas / toutes les 0,5 s :")
    ligne = ligne_droite(vmax, amax, (20.0,))[20.0]
    for deviation in (80.0, 100.0):
        z1, z5 = zigzag(vmax, amax, deviation, 1), zigzag(vmax, amax, deviation, 5)
        print(f"    déviation de {deviation:g}° ({'cônes à 100° d' + chr(39) + 'angle intérieur' if deviation == 80.0 else 'cônes à 100° de déviation'}) : {z1:.2f} s ({20 / z1:.2f} m/s ; rapport au 20 m droit {ligne / z1:.3f}) ; toutes les 0,5 s {z5:.2f} s ({20 / z5:.2f} m/s ; rapport {ligne / z5:.3f})")
    print("    réel (Preissler) : 13,81 km/h contre 22,39 km/h en ligne droite : rapport 0,617.")


# ------------------------------------------------------------------ les journaux de match
def charger(chemin):
    """Les trames du journal (un pas = 0,1 s) : (pas, état du ballon, porteur ou None, {joueur: (x, y, motif)})."""
    import json
    trames = []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            if d["type"] != "trame":
                continue
            joueurs = {}
            for eq in ("A", "B"):
                for j in d["joueurs"][eq]:
                    joueurs[(eq, j["numero"])] = (j["position"][0], j["position"][1], j.get("motif"))
            pr = d["ballon"].get("porteur")
            trames.append((d["pas"], d["ballon"]["etat"], (pr["equipe"], pr["numero"]) if pr else None, joueurs))
    return trames


def possessions(trames):
    """Les suites de trames où le même joueur de champ tient le ballon : liste de (porteur, [(x, y, motif), ...]) ; le premier élément est la trame de l'obtention."""
    sortie = []
    courant = None
    for pas, etat, porteur, joueurs in trames:
        if etat == "tenu" and porteur is not None and porteur[1] != 1:
            if courant is not None and courant[0] == porteur and courant[2] == pas - 1:
                courant[1].append(joueurs[porteur])
                courant[2] = pas
            else:
                if courant is not None:
                    sortie.append((courant[0], courant[1]))
                courant = [porteur, [joueurs[porteur]], pas]
        else:
            if courant is not None:
                sortie.append((courant[0], courant[1]))
            courant = None
    if courant is not None:
        sortie.append((courant[0], courant[1]))
    return sortie


def vitesses(positions):
    """Vitesse (m/s) à chaque pas k >= 1 de la possession : distance parcourue depuis la trame d'avant / 0,1 s."""
    return [math.hypot(positions[k][0] - positions[k - 1][0], positions[k][1] - positions[k - 1][1]) / DT for k in range(1, len(positions))]


def mediane(l):
    l = sorted(l)
    if not l:
        return float("nan")
    m = len(l) // 2
    return l[m] if len(l) % 2 else (l[m - 1] + l[m]) / 2


def centile(l, q):
    l = sorted(l)
    return l[min(len(l) - 1, int(q * len(l)))] if l else float("nan")


def cap(positions, k0, k1):
    """Le cap (radians) du déplacement entre les trames k0 et k1 ; None si le joueur a bougé de moins de 0,3 m."""
    dx, dy = positions[k1][0] - positions[k0][0], positions[k1][1] - positions[k0][1]
    if math.hypot(dx, dy) < 0.3:
        return None
    return math.atan2(dy, dx)


def angle_entre(a, b):
    d = abs(a - b) % (2 * math.pi)
    return math.degrees(d if d <= math.pi else 2 * math.pi - d)


def temps_pour(positions, k_debut, distance):
    """Le temps (s) pour parcourir « distance » mètres de chemin depuis la trame k_debut, ou None si la possession finit avant."""
    longueur = 0.0
    for k in range(k_debut + 1, len(positions)):
        longueur += math.hypot(positions[k][0] - positions[k - 1][0], positions[k][1] - positions[k - 1][1])
        if longueur >= distance:
            avant = longueur - math.hypot(positions[k][0] - positions[k - 1][0], positions[k][1] - positions[k - 1][1])
            reste = (distance - avant) / (longueur - avant) if longueur > avant else 1.0
            return ((k - 1 - k_debut) + reste) * DT
    return None


def journaux(chemins):
    toutes = []
    for c in chemins:
        toutes.extend(possessions(charger(c)))
    pas_tous = [v for _, pos in toutes for v in vitesses(pos)]
    n = len(pas_tous)
    print(f"JOURNAUX : {len(chemins)} match(s), {len(toutes)} possessions de joueurs de champ, {n} pas de porteur ({n * DT / 60:.1f} min).")
    print(f"  vitesse moyenne du porteur {sum(pas_tous) / n:.2f} m/s ; médiane {mediane(pas_tous):.2f} ; p10 {centile(pas_tous, .1):.2f} ; p90 {centile(pas_tous, .9):.2f} ; p98 {centile(pas_tous, .98):.2f} ; maximum {max(pas_tous):.2f}")
    print(f"  part des pas à moins de 1 m/s {100 * sum(1 for v in pas_tous if v < 1) / n:.1f} % ; à moins de 3 m/s {100 * sum(1 for v in pas_tous if v < 3) / n:.1f} % ; à 5 m/s ou plus {100 * sum(1 for v in pas_tous if v >= 5) / n:.1f} %")
    # 1. La réception : la vitesse selon le temps depuis l'obtention du ballon
    print("  RÉCEPTION (vitesse moyenne du porteur selon le temps écoulé depuis l'obtention du ballon ; toutes les possessions encore en cours à cet instant) :")
    ligne = []
    for k in (1, 2, 3, 5, 8, 10, 15, 20, 30, 40, 50):
        vs = [vitesses(pos)[k - 1] for _, pos in toutes if len(pos) > k]
        if vs:
            ligne.append(f"{k * DT:.1f} s : {sum(vs) / len(vs):.2f} (n={len(vs)})")
    print("    " + " ; ".join(ligne))
    longues = [(p, vitesses(p)) for _, p in toutes if len(p) > 31]
    print(f"    possessions d'au moins 3 s ({len(longues)}) : " + " ; ".join(f"{k * DT:.1f} s : {sum(v[k - 1] for _, v in longues) / len(longues):.2f}" for k in (1, 2, 3, 5, 8, 10, 15, 20, 30)))
    # 2. Le démarrage : la possession où le porteur est (presque) arrêté (moyenne de ses 5 derniers pas à moins de 1 m/s), puis repart
    departs = []
    for _, pos in toutes:
        v = vitesses(pos)
        k = 5
        while k < len(v) - 1:
            if sum(v[k - 5:k]) / 5 < 1.0 and v[k] >= 1.0:
                departs.append((pos, k))  # la trame k est la dernière trame arrêtée de pos (vitesses[k] va de pos[k] à pos[k+1])
                k += 15
            else:
                k += 1
    print(f"  DÉMARRAGE (le porteur était à moins de 1 m/s sur ses 5 derniers pas, puis repart ; {len(departs)} départs) :")
    for d in (5.0, 10.0, 20.0):
        ts = [temps_pour(pos, k, d) for pos, k in departs]
        ok = [t for t in ts if t is not None]
        if ok:
            print(f"    {d:g} m parcourus avec ballon depuis l'arrêt : {len(ok)} départs sur {len(departs)} vont jusque-là sans perdre le ballon ; temps médian {mediane(ok):.2f} s (p10 {centile(ok, .1):.2f} ; p90 {centile(ok, .9):.2f}) ; vitesse moyenne {d / mediane(ok):.2f} m/s")
    courbe = []
    for t in (0.5, 1.0, 1.5, 2.0, 3.0, 4.0):
        k = int(round(t / DT))
        vs = [sum(vitesses(pos)[kk] for kk in range(k_dep, min(k_dep + 5, len(pos) - 1))) / max(1, min(5, len(pos) - 1 - k_dep)) for pos, k_dep in departs if len(pos) > k_dep + k + 5]
        # vitesse moyenne de la demi-seconde qui commence t secondes après le départ
        vs = []
        for pos, k_dep in departs:
            v = vitesses(pos)
            if len(v) >= k_dep + k + 5:
                vs.append(sum(v[k_dep + k:k_dep + k + 5]) / 5)
        if vs:
            courbe.append(f"{t:g} s : {sum(vs) / len(vs):.2f} (n={len(vs)})")
    print("    vitesse moyenne de la demi-seconde qui commence t après le départ : " + " ; ".join(courbe))
    # 3. Le virage : cap des 5 pas d'avant et des 5 pas d'après, à toute trame où le porteur allait à 3 m/s ou plus
    print("  VIRAGE (cap sur les 0,5 s d'avant contre cap sur les 0,5 s d'après ; le porteur courait à 3 m/s ou plus avant ; une mesure par virage, espacées de 1 s) :")
    classes = [(0, 20), (20, 45), (45, 90), (90, 135), (135, 181)]
    for a0, a1 in classes:
        entrees, sorties_, pas_minimaux, vingt = [], [], [], []
        for _, pos in toutes:
            k = 5
            suivant = 0
            while k + 5 < len(pos):
                if k >= suivant:
                    c0, c1 = cap(pos, k - 5, k), cap(pos, k, k + 5)
                    v_avant = math.hypot(pos[k][0] - pos[k - 5][0], pos[k][1] - pos[k - 5][1]) / 0.5
                    if c0 is not None and c1 is not None and v_avant >= 3.0 and a0 <= angle_entre(c0, c1) < a1:
                        entrees.append(v_avant)
                        v = vitesses(pos)
                        sorties_.append(sum(v[k:k + 5]) / 5)
                        pas_minimaux.append(min(sum(v[kk:kk + 3]) / 3 for kk in range(k - 2, min(k + 12, len(v) - 2))))
                        t20 = temps_pour(pos, k, 20.0)
                        if t20 is not None:
                            vingt.append(t20)
                        suivant = k + 10
                k += 1
        if entrees:
            extra = f" ; 20 m avec ballon depuis le virage : {len(vingt)} cas, médiane {mediane(vingt):.2f} s" if vingt else " ; 20 m avec ballon depuis le virage : aucun cas"
            print(f"    virage de {a0} à {min(a1, 180)}° : {len(entrees)} cas ; vitesse avant {sum(entrees) / len(entrees):.2f} m/s, vitesse minimale (3 pas) dans la seconde qui suit {sum(pas_minimaux) / len(pas_minimaux):.2f}, 0,5 s après {sum(sorties_) / len(sorties_):.2f}{extra}")
    # 4. La croisière : les pas en « conduite » du moteur
    conduite = [v for _, pos in toutes for v, p in zip(vitesses(pos), pos[1:]) if p[2] == "conduite"]
    tempo = [v for _, pos in toutes for v, p in zip(vitesses(pos), pos[1:]) if p[2] == "temporisation"]
    print(f"  CROISIÈRE : {len(conduite)} pas de conduite ; vitesse moyenne {sum(conduite) / len(conduite):.2f} m/s ; p50 {mediane(conduite):.2f} ; p90 {centile(conduite, .9):.2f} ; p98 {centile(conduite, .98):.2f} ; "
          f"{len(tempo)} pas de temporisation ({100 * len(tempo) / n:.1f} % des pas) à {sum(tempo) / max(1, len(tempo)):.2f} m/s")
    return {"vitesse_moyenne": sum(pas_tous) / n, "part_moins_de_1": sum(1 for v in pas_tous if v < 1) / n, "part_moins_de_3": sum(1 for v in pas_tous if v < 3) / n, "p98": centile(pas_tous, .98), "pas": n}


def distance_par_equipe(chemin):
    """La distance parcourue par chaque équipe (joueurs de champ, numéros 2 à 11) sur un journal, en km. Un déplacement de plus de 1,5 m en 0,1 s (15 m/s : un joueur replacé à une remise en jeu) n'est pas de la course."""
    total = {"A": 0.0, "B": 0.0}
    precedent = None
    with open(chemin, encoding="utf-8") as f:
        import json
        for ligne in f:
            if not ligne.startswith('{"type":"trame"'):
                continue
            d = json.loads(ligne)
            courant = {}
            for eq in ("A", "B"):
                for j in d["joueurs"][eq]:
                    if j["numero"] != 1:
                        courant[(eq, j["numero"])] = (j["position"][0], j["position"][1])
            if precedent is not None:
                for cle, (x, y) in courant.items():
                    if cle in precedent:
                        dist = math.hypot(x - precedent[cle][0], y - precedent[cle][1])
                        if dist <= 1.5:
                            total[cle[0]] += dist
            precedent = courant
    return {eq: v / 1000.0 for eq, v in total.items()}


def porteurs_longs(chemin, combien=8):
    """Les possessions les plus longues en distance (le porteur tient le ballon sans le lâcher) : joueur, minute:seconde du début (horloge du pas, 0 = coup d'envoi du journal), durée, distance, vitesse moyenne."""
    trames = charger(chemin)
    pas0 = {t[0]: i for i, t in enumerate(trames)}
    lignes = []
    courant = None
    suites = []
    for i, (pas, etat, porteur, joueurs) in enumerate(trames):
        if etat == "tenu" and porteur is not None and porteur[1] != 1:
            if courant is not None and courant["porteur"] == porteur and courant["dernier"] == pas - 1:
                courant["pos"].append(joueurs[porteur][:2])
                courant["dernier"] = pas
            else:
                if courant is not None:
                    suites.append(courant)
                courant = {"porteur": porteur, "pas": pas, "dernier": pas, "pos": [joueurs[porteur][:2]]}
        else:
            if courant is not None:
                suites.append(courant)
            courant = None
    if courant is not None:
        suites.append(courant)
    for c in suites:
        pos = c["pos"]
        dist = sum(math.hypot(pos[k][0] - pos[k - 1][0], pos[k][1] - pos[k - 1][1]) for k in range(1, len(pos)))
        duree = (len(pos) - 1) * DT
        if duree >= 3.0:
            lignes.append((dist, c["porteur"], c["pas"], duree, dist / duree))
    lignes.sort(reverse=True)
    for dist, porteur, pas, duree, vit in lignes[:combien]:
        seconde = pas / 10.0
        print(f"  {porteur[0]}{porteur[1]} : pas {pas} (horloge du journal {int(seconde // 60)}:{seconde % 60:04.1f}), {duree:.1f} s, {dist:.1f} m, vitesse moyenne {vit:.2f} m/s")


def main():
    args = [a for a in sys.argv[1:]]
    if not args:
        print(__doc__)
        return
    mode = args.pop(0)
    options = {}
    positionnels = []
    i = 0
    while i < len(args):
        if args[i].startswith("--"):
            options[args[i][2:]] = args[i + 1]
            i += 2
        else:
            positionnels.append(args[i])
            i += 1
    if mode == "reel":
        reel()
    elif mode == "loi":
        av = float(positionnels[0]) if positionnels else 50.0
        aa = float(positionnels[1]) if len(positionnels) > 1 else 50.0
        pv = float(options["part-vitesse"]) if "part-vitesse" in options else None
        pa = float(options.get("part-acceleration", "1"))
        reel()
        loi(av, aa, pv, pa)
    elif mode == "decisions":
        decisions()
    elif mode == "virages":
        virages()
    elif mode == "journaux":
        journaux(positionnels)
    elif mode == "longs":
        for c in positionnels:
            print(c)
            porteurs_longs(c)
    elif mode == "distance":
        for c in positionnels:
            d = distance_par_equipe(c)
            print(f"{c} : équipe A {d['A']:.1f} km, équipe B {d['B']:.1f} km (joueurs de champ)")
    else:
        print(f"Mode inconnu : {mode}. Exemple : python3 -I course_du_porteur_lot_54.py loi 50 50 --part-vitesse 0.94 --part-acceleration 0.77")
        sys.exit(1)


if __name__ == "__main__":
    main()
