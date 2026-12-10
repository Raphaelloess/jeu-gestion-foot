#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Course du joueur : calcul pas par pas (0,1 s) des valeurs attendues de la spécification
specs/moteur-de-match/01-etapes-1-2.md (R7, R8, R9 ; S01, S03, S10, S32).

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/course.py

Python 3, sans bibliothèque à installer.

Ce que fait ce programme :
- il rejoue « l'ancienne règle » (R8 et le freinage du point 21, tels que les applique aujourd'hui
  jeu/src/Match.Agents.Physique/PhysiqueDuPas.cs) et « la nouvelle règle » (R8 retouchée le 2026-12-10),
  dans le même ordre d'opérations que le moteur : vitesse voulue, changement de vitesse limité,
  position, puis blocage par les lignes du terrain (R9) ;
- il affiche les tableaux « pas, vitesse, distance » ;
- il compare chaque valeur écrite dans la spécification à ce qu'il calcule : CONFORME ou ÉCART.

Ce qu'on doit voir à la fin : « RÉSULTAT : aucun écart ». S'il affiche des écarts, le programme fait foi :
c'est la ligne de la spécification qui est à corriger, pas lui (voir la note en tête de la spécification).

ÉTAT AU 2026-12-10, À LIRE : ce programme a été écrit par design-technique, qui n'avait dans sa séance aucun
outil pour l'exécuter. IL N'A DONC JAMAIS ÉTÉ LANCÉ. Les valeurs « écrites » qu'il contrôle ont été calculées
à la main, en suivant ses lignes pas par pas. Son premier lancement (Qualité ou CEO) est le vrai contrôle :
tant qu'il n'a pas affiché « aucun écart », les valeurs attendues de la spécification sont provisoires.

Repère : celui du journal (origine au centre du terrain), comme dans le moteur. Les distances affichées
sont comptées depuis le point de départ, le long de la droite qui va au but de la course.
"""

import math
import sys

DT = 0.1                    # durée d'un pas, en secondes (R1) : constante du moteur
MARGE_DE_CALCUL = 1e-9      # constante de calcul de R8 (comparaison à un milliardième près), pas un réglage

REGLAGES = {
    "deplacement.vitesse_plancher": 5.0,        # m/s
    "deplacement.vitesse_etendue": 4.0,         # m/s
    "deplacement.acceleration_plancher": 2.0,   # m/s²
    "deplacement.acceleration_etendue": 4.0,    # m/s²
    "deplacement.part_demarrage": 0.25,         # part      (nouveau)
    "deplacement.part_freinage": 1.5,           # part      (nouveau)
    "deplacement.vitesse_arret_net": 1.2,       # m/s       (nouveau)
}

ECARTS = 0


# ---------------------------------------------------------------------------------------- outils

def fr(nombre, decimales=3):
    """Un nombre écrit à la française."""
    return ("%.*f" % (decimales, nombre)).replace(".", ",")


def borner(x, mini, maxi):
    return mini if x < mini else (maxi if x > maxi else x)


def controle(nom, obtenu, attendu, tolerance=0.0, decimales=3):
    """Compare une valeur calculée à la valeur écrite dans la spécification."""
    global ECARTS
    if obtenu is None:
        ECARTS += 1
        print("  ÉCART     %s : jamais observé dans le calcul, écrit %s" % (nom, attendu))
        return
    bon = abs(obtenu - attendu) <= tolerance
    if not bon:
        ECARTS += 1
    if isinstance(attendu, int) and isinstance(obtenu, int):
        texte = "calculé %d, écrit %d" % (obtenu, attendu)
    else:
        texte = "calculé %s, écrit %s" % (fr(obtenu, decimales), fr(attendu, decimales))
    print("  %s  %s : %s" % ("CONFORME" if bon else "ÉCART   ", nom, texte))


def controle_vrai(nom, condition):
    global ECARTS
    if not condition:
        ECARTS += 1
    print("  %s  %s" % ("CONFORME" if condition else "ÉCART   ", nom))


class Joueur:
    def __init__(self, x, y, vx=0.0, vy=0.0, vitesse=50, acceleration=50):
        self.x, self.y, self.vx, self.vy = x, y, vx, vy
        self.vitesse = vitesse              # attribut « vitesse », de 0 à 100
        self.acceleration = acceleration    # attribut « acceleration », de 0 à 100


def vitesse_maximale(j):
    """R7."""
    return REGLAGES["deplacement.vitesse_plancher"] + j.vitesse / 100.0 * REGLAGES["deplacement.vitesse_etendue"]


def acceleration_maximale(j):
    """R7."""
    return REGLAGES["deplacement.acceleration_plancher"] + j.acceleration / 100.0 * REGLAGES["deplacement.acceleration_etendue"]


def avancer(j, pose, longueur, largeur):
    """Position, puis R9 (comme PhysiqueDuPas.cs). « pose » : la cible, quand le joueur y arrive à ce pas."""
    if j.vx == 0.0 and j.vy == 0.0:
        return
    if pose is not None:
        x, y = pose
    else:
        x = j.x + j.vx * DT
        y = j.y + j.vy * DT
    demi_longueur, demi_largeur = longueur / 2.0, largeur / 2.0
    x_borne = borner(x, -demi_longueur, demi_longueur)
    y_borne = borner(y, -demi_largeur, demi_largeur)
    if x_borne != x:
        j.vx = (x_borne - j.x) / DT
    if y_borne != y:
        j.vy = (y_borne - j.y) / DT
    j.x, j.y = x_borne, y_borne


# ---------------------------------------------------------------------------------------- l'ancienne règle

def pas_ancien(j, cible, allure, longueur, largeur):
    """R8 et le freinage du point 21, comme dans PhysiqueDuPas.cs au 2026-12-10."""
    acceleration_max = acceleration_maximale(j)
    voulue_x = voulue_y = 0.0
    if cible is not None and allure > 0.0:
        dx, dy = cible[0] - j.x, cible[1] - j.y
        distance = math.sqrt(dx * dx + dy * dy)
        if distance > 0.0:
            voulue = min(allure * vitesse_maximale(j),
                         min(distance / DT, math.sqrt(2.0 * acceleration_max * distance)))
            voulue_x = voulue * dx / distance
            voulue_y = voulue * dy / distance
    ecart_x, ecart_y = voulue_x - j.vx, voulue_y - j.vy
    ecart = math.sqrt(ecart_x * ecart_x + ecart_y * ecart_y)
    changement_max = acceleration_max * DT
    if ecart <= changement_max:
        j.vx, j.vy = voulue_x, voulue_y
    else:
        j.vx += ecart_x * changement_max / ecart
        j.vy += ecart_y * changement_max / ecart
    avancer(j, None, longueur, largeur)


# ---------------------------------------------------------------------------------------- la nouvelle règle

def vitesse_d_approche(distance, baisse, arret_net, plafond):
    """
    R8, « vitesse d'approche » : la plus grande vitesse v, au plus égale au plafond, telle qu'en avançant
    de v × 0,1 s à ce pas puis en freinant au plus fort (« baisse » de moins à chaque pas, et arrêt en un
    pas dès que la vitesse est à « arret_net » ou moins), le joueur s'arrête sans parcourir plus que « distance ».
    Rend (vitesse, arrive). « arrive » : la vitesse vaut distance / 0,1 s, le joueur atteint sa cible à ce pas.
    """
    if not (baisse > 0.0):
        return 0.0, False
    besoin = distance / DT
    bas = 0.0
    n = 0
    while True:
        haut = arret_net + n * baisse
        candidat = (besoin + baisse * n * (n + 1) / 2.0) / (n + 1)
        if candidat <= haut:
            v = candidat if candidat > bas else bas
            if v > plafond:
                return plafond, False
            return v, n == 0
        if haut >= plafond:
            return plafond, False
        bas = haut
        n += 1


def pas_nouveau(j, cible, allure, longueur, largeur, sans_freinage=False):
    """R8 retouchée le 2026-12-10."""
    vitesse_max = vitesse_maximale(j)
    acceleration_max = acceleration_maximale(j)
    # 1. Les limites.
    baisse = acceleration_max * REGLAGES["deplacement.part_freinage"] * DT
    arret_net = REGLAGES["deplacement.vitesse_arret_net"]
    if baisse > arret_net:
        arret_net = baisse
    w = math.sqrt(j.vx * j.vx + j.vy * j.vy)

    # 2. La vitesse voulue.
    voulue = 0.0
    voulue_x = voulue_y = 0.0
    arrive = False
    if cible is not None and allure > 0.0:
        dx, dy = cible[0] - j.x, cible[1] - j.y
        distance = math.sqrt(dx * dx + dy * dy)
        if distance > 0.0:
            plafond = allure * vitesse_max
            if sans_freinage:
                if distance / DT <= plafond:
                    voulue, arrive = distance / DT, True
                else:
                    voulue = plafond
            else:
                voulue, arrive = vitesse_d_approche(distance, baisse, arret_net, plafond)
            voulue_x = voulue * dx / distance
            voulue_y = voulue * dy / distance

    # 3. Le changement de vitesse.
    ecart_x, ecart_y = voulue_x - j.vx, voulue_y - j.vy
    ecart = math.sqrt(ecart_x * ecart_x + ecart_y * ecart_y)
    limite = 0.0
    if w <= arret_net * (1.0 + MARGE_DE_CALCUL) and voulue <= w:
        atteinte = True                                   # arrêt net
    else:
        if ecart_x * j.vx + ecart_y * j.vy < 0.0:
            limite = baisse                               # il ralentit ou il tourne : freinage
        else:
            part = 1.0
            if vitesse_max > 0.0:
                part = w / vitesse_max
                if part > 1.0:
                    part = 1.0
            limite = acceleration_max * (1.0 + REGLAGES["deplacement.part_demarrage"] * (1.0 - 2.0 * part)) * DT
        atteinte = ecart <= limite * (1.0 + MARGE_DE_CALCUL)
    if atteinte:
        j.vx, j.vy = voulue_x, voulue_y
    else:
        j.vx += ecart_x * limite / ecart
        j.vy += ecart_y * limite / ecart

    # 4. La position, puis R9.
    avancer(j, cible if (atteinte and arrive) else None, longueur, largeur)


# ---------------------------------------------------------------------------------------- jouer et lire une course

def jouer(regle, j, cible, allure, longueur, largeur, duree):
    """Rend les trames : (pas, x, y, vitesse). Le pas 0 est l'état de départ ; le premier pas joué est le pas 1."""
    trames = [(0, j.x, j.y, math.sqrt(j.vx * j.vx + j.vy * j.vy))]
    for pas in range(1, duree + 1):
        regle(j, cible, allure, longueur, largeur)
        trames.append((pas, j.x, j.y, math.sqrt(j.vx * j.vx + j.vy * j.vy)))
    return trames


class Lecture:
    """Ce qu'on lit d'une course vers une cible fixe."""

    def __init__(self, trames, cible):
        self.trames = trames
        x0, y0 = trames[0][1], trames[0][2]
        self.longueur = math.sqrt((cible[0] - x0) ** 2 + (cible[1] - y0) ** 2)
        ax, ay = (cible[0] - x0) / self.longueur, (cible[1] - y0) / self.longueur
        # avance[k] : distance parcourue depuis le départ, le long de la droite départ-cible, au pas k
        self.avance = [(t[1] - x0) * ax + (t[2] - y0) * ay for t in trames]
        self.vitesse = [t[3] for t in trames]
        # dépassement : ce dont le joueur est allé plus loin que sa cible
        self.depassement = max(0.0, max(self.avance) - self.longueur)
        self.pas_du_plus_loin = self.avance.index(max(self.avance))
        # pose : premier pas où il est exactement sur la cible
        self.pas_de_pose = None
        for t in trames:
            if t[1] == cible[0] and t[2] == cible[1]:
                self.pas_de_pose = t[0]
                break
        # n'en repart pas : toutes les trames suivantes sont sur la cible
        self.reste_pose = self.pas_de_pose is not None and all(
            t[1] == cible[0] and t[2] == cible[1] for t in trames[self.pas_de_pose:])
        # arrêt : premier pas à partir duquel la vitesse est nulle jusqu'au bout
        self.pas_d_arret = None
        for k in range(len(trames) - 1, -1, -1):
            if self.vitesse[k] != 0.0:
                self.pas_d_arret = k + 1 if k + 1 < len(trames) else None
                break

    def premier_pas_a(self, vitesse):
        for k, v in enumerate(self.vitesse):
            if v >= vitesse - 1e-9:
                return k
        return None

    def premier_freinage(self):
        """Premier pas où la vitesse baisse."""
        for k in range(1, len(self.vitesse)):
            if self.vitesse[k] < self.vitesse[k - 1] - 1e-9:
                return k
        return None


def tableau(titre, lecture, pas_a_montrer):
    print()
    print(titre)
    print("   pas | vitesse (m/s) | distance parcourue (m) | reste à la cible (m)")
    for k in pas_a_montrer:
        if k < len(lecture.trames):
            print("  %4d | %13s | %22s | %20s" % (
                k, fr(lecture.vitesse[k]), fr(lecture.avance[k]), fr(lecture.longueur - lecture.avance[k])))


# ---------------------------------------------------------------------------------------- les situations

def s01(regle, vitesse=50, cible=(15.0, 0.0), depart=(-15.0, 0.0), vitesse_de_depart=0.0, duree=80):
    """S01 : terrain de 40 × 30, A7 seul en (5 ; 0), cible (35 ; 0) ; dans le repère du journal : de x = −15 à x = +15."""
    j = Joueur(depart[0], depart[1], vx=vitesse_de_depart, vitesse=vitesse)
    return Lecture(jouer(regle, j, cible, 1.0, 40.0, 30.0, duree), cible)


def s10(cran):
    """S10 : A6 placé à 12 m de sa position visée, sur le terrain entier. Allure selon R28."""
    s = (cran - 3) / 2.0
    allure = borner(0.7 + s * 0.3, 0.2, 1.0)      # placement.allure_base, part_replacement, allure_min
    j = Joueur(-12.5, -12.0)
    cible = (-12.5, 0.0)
    return Lecture(jouer(pas_nouveau, j, cible, allure, 105.0, 68.0, 80), cible)


def s32(duree=60):
    """
    S32, la poursuite seule : A7 est déplacé par la situation de (55 ; 0) vers le but à 4 m/s ; B6 (vitesse 90)
    part de (50 ; 0), à l'arrêt, et vise le point de cadrage (R76) : 2 m devant le porteur, côté but de B.
    Hypothèses de ce calcul (les règles de l'étape 2 ne sont pas rejouées) : B6 est désigné dès le pas 1 et
    cadre pendant toute la poursuite ; à chaque pas il lit la position du porteur dans l'état du pas précédent (R1).
    Rend, pour chaque pas : (pas, écart porteur − B6, vitesse de B6).
    """
    b6 = Joueur(-2.5, 0.0, vitesse=90)
    lignes = [(0, 5.0, 0.0)]
    porteur_avant = 2.5                      # x du porteur dans l'état du pas précédent (u = 55)
    for pas in range(1, duree + 1):
        pas_nouveau(b6, (porteur_avant + 2.0, 0.0), 1.0, 105.0, 68.0)
        porteur = 2.5 + 4.0 * DT * pas       # position imposée au pas courant
        lignes.append((pas, porteur - b6.x, math.sqrt(b6.vx * b6.vx + b6.vy * b6.vy)))
        porteur_avant = porteur
    return lignes


def s03():
    """
    S03 (a) : ballon lobé de 30 m, 15 m/s à l'horizontale, 9,81 m/s vers le haut (R13, R14, puis R12),
    calculé comme dans PhysiqueDuPas.cs. Rend la hauteur à chaque trame et la distance d'arrêt.
    """
    frottement, gravite, rebond, conservation, rebonds_max = 1.5, 9.81, 0.5, 0.6, 2
    x, vx, hauteur, vz, retombees = 0.0, 15.0, 0.0, 9.81, 0
    hauteurs = [0.0]
    for _pas in range(1, 81):
        reste = DT
        tour = 0
        while tour <= rebonds_max + 2 and reste > 0.0:
            tour += 1
            if hauteur > 0.0 or vz != 0.0:
                a_la_fin = hauteur + vz * reste - gravite * reste * reste / 2.0
                if a_la_fin > 0.0:
                    x += vx * reste
                    hauteur = a_la_fin
                    vz -= gravite * reste
                    break
                duree = borner((vz + math.sqrt(vz * vz + 2.0 * gravite * max(hauteur, 0.0))) / gravite, 0.0, reste)
                arrivee = vz - gravite * duree
                x += vx * duree
                hauteur = 0.0
                retombees += 1
                vx *= conservation
                vz = max(0.0, -rebond * arrivee) if retombees <= rebonds_max else 0.0
                reste -= duree
            else:
                vitesse = abs(vx)
                if vitesse == 0.0:
                    break
                baisse = frottement * reste
                if baisse >= vitesse:
                    distance, apres = vitesse * vitesse / (2.0 * frottement), 0.0
                else:
                    apres = vitesse - baisse
                    distance = reste * (vitesse + apres) / 2.0
                x += distance if vx > 0.0 else -distance
                vx = 0.0 if apres == 0.0 else vx * apres / vitesse
                break
        hauteurs.append(hauteur)
    return hauteurs, x


# ---------------------------------------------------------------------------------------- le programme

def main():
    print("COURSE DU JOUEUR, pas par pas de 0,1 s. Le pas 0 est l'état de départ ; le premier pas joué est le pas 1.")
    print("Réglages : " + ", ".join("%s = %s" % (nom, fr(valeur, 2)) for nom, valeur in REGLAGES.items()))

    # ------------------------------------------------------------------ S01, avant et après
    avant = s01(pas_ancien)
    apres = s01(pas_nouveau)

    print()
    print("S01 « course », AVANT et APRÈS (attributs à 50 : 7 m/s, 4 m/s²). Distance parcourue depuis le départ, cible à 30 m.")
    print("   pas | AVANT vitesse | AVANT distance | APRÈS vitesse | APRÈS distance")
    for k in list(range(0, 21)) + list(range(44, 71)):
        print("  %4d | %13s | %14s | %13s | %14s" % (
            k, fr(avant.vitesse[k]), fr(avant.avance[k]), fr(apres.vitesse[k]), fr(apres.avance[k])))

    print()
    print("S01 AVANT : le programme retrouve-t-il ce que la Qualité a mesuré sur le moteur ?")
    controle("7 m/s atteints au pas", avant.premier_pas_a(7.0), 18)
    controle("distance au pas 18", avant.avance[18], 6.82, 0.005, 2)
    controle("dépassement de la cible", avant.depassement, 0.34, 0.005, 2)
    controle("pas du dépassement le plus grand", avant.pas_du_plus_loin, 60)
    print("  (pour mémoire : immobile à partir du pas %s ; la Qualité a mesuré le pas 69)" % avant.pas_d_arret)

    print()
    print("S01 APRÈS : valeurs écrites dans la spécification")
    controle("vitesse au pas 1", apres.vitesse[1], 0.500, 0.001)
    controle("vitesse au pas 5", apres.vitesse[5], 2.361, 0.001)
    controle("distance au pas 5", apres.avance[5], 0.722, 0.001)
    controle("vitesse au pas 10", apres.vitesse[10], 4.404, 0.001)
    controle("distance au pas 10", apres.avance[10], 2.527, 0.001)
    controle("vitesse au pas 15", apres.vitesse[15], 6.171, 0.001)
    controle("distance au pas 15", apres.avance[15], 5.269, 0.001)
    controle("vitesse au pas 17", apres.vitesse[17], 6.809, 0.001)
    controle("distance au pas 17", apres.avance[17], 6.600, 0.001)
    controle("7 m/s atteints au pas", apres.premier_pas_a(7.0), 18)
    controle("distance au pas 18", apres.avance[18], 7.300, 0.001)
    controle("premier pas de freinage", apres.premier_freinage(), 46)
    controle("vitesse au pas 46", apres.vitesse[46], 6.500, 0.001)
    controle("distance au pas 45", apres.avance[45], 26.200, 0.001)
    controle("vitesse au pas 54", apres.vitesse[54], 1.700, 0.001)
    controle("vitesse au pas 55", apres.vitesse[55], 1.100, 0.001)
    controle("posé sur la cible au pas", apres.pas_de_pose if apres.pas_de_pose is not None else -1, 55)
    controle("vitesse nulle à partir du pas", apres.pas_d_arret if apres.pas_d_arret is not None else -1, 56)
    controle_vrai("ne dépasse jamais la cible (dépassement calculé : %s m)" % fr(apres.depassement, 6), apres.depassement <= 1e-9)
    controle_vrai("n'en repart pas (toutes les trames suivantes sont sur la cible)", apres.reste_pose)

    # ------------------------------------------------------------------ S01, vitesse 90
    v90 = s01(pas_nouveau, vitesse=90)
    tableau("S01, variante « vitesse » à 90 (8,6 m/s), APRÈS", v90, list(range(0, 4)) + list(range(20, 24)) + list(range(36, 54)))
    print()
    controle("8,6 m/s atteints au pas", v90.premier_pas_a(8.6), 22)
    controle("distance au pas 22", v90.avance[22], 10.802, 0.001)
    controle("premier pas de freinage", v90.premier_freinage(), 38)
    controle("vitesse au pas 38", v90.vitesse[38], 8.400, 0.001)
    controle("vitesse au pas 50", v90.vitesse[50], 1.200, 0.001)
    controle("vitesse au pas 51 (le petit pas final)", v90.vitesse[51], 0.584, 0.001)
    controle("posé sur la cible au pas", v90.pas_de_pose if v90.pas_de_pose is not None else -1, 51)
    controle("vitesse nulle à partir du pas", v90.pas_d_arret if v90.pas_d_arret is not None else -1, 52)
    controle_vrai("ne dépasse jamais la cible (dépassement calculé : %s m)" % fr(v90.depassement, 6), v90.depassement <= 1e-9)
    controle_vrai("n'en repart pas", v90.reste_pose)

    # ------------------------------------------------------------------ S01, cible hors du terrain
    j = Joueur(-15.0, 0.0)
    dehors = jouer(pas_nouveau, j, (25.0, 0.0), 1.0, 40.0, 30.0, 80)
    sur_la_ligne = [t[0] for t in dehors if t[1] == 20.0]
    print()
    print("S01, variante cible (45 ; 0), hors du terrain, APRÈS")
    controle("sur la ligne (40 ; 0) au pas", sur_la_ligne[0] if sur_la_ligne else -1, 58)
    controle_vrai("y reste jusqu'au pas 80, sans sortir", all(t[1] == 20.0 for t in dehors[58:]) and max(t[1] for t in dehors) == 20.0)

    # ------------------------------------------------------------------ départ lancé
    lance = s01(pas_nouveau, cible=(-3.0, 0.0), vitesse_de_depart=7.0, duree=40)
    tableau("Départ lancé : 7 m/s au pas 0, cible à 12 m, APRÈS", lance, range(0, 26))
    print()
    controle("premier pas de freinage", lance.premier_freinage(), 12)
    controle("vitesse au pas 12", lance.vitesse[12], 6.909, 0.001)
    controle("vitesse au pas 22", lance.vitesse[22], 0.909, 0.001)
    controle("posé sur la cible au pas", lance.pas_de_pose if lance.pas_de_pose is not None else -1, 22)
    controle("vitesse nulle à partir du pas", lance.pas_d_arret if lance.pas_d_arret is not None else -1, 23)
    controle_vrai("ne dépasse jamais la cible (dépassement calculé : %s m)" % fr(lance.depassement, 6), lance.depassement <= 1e-9)
    controle_vrai("n'en repart pas", lance.reste_pose)

    # ------------------------------------------------------------------ cas limite : cible trop proche
    limite = s01(pas_nouveau, cible=(-12.0, 0.0), vitesse_de_depart=7.0, duree=40)
    tableau("Cas limite : 7 m/s au pas 0, cible à 3 m (trop près pour s'arrêter), APRÈS", limite, range(0, 22))
    print()
    controle("dépassement de la cible", limite.depassement, 0.74, 0.005, 2)
    controle("pas du dépassement le plus grand", limite.pas_du_plus_loin, 11)
    controle("revenu et posé sur la cible au pas", limite.pas_de_pose if limite.pas_de_pose is not None else -1, 18)
    controle_vrai("n'en repart pas", limite.reste_pose)
    controle_vrai("au retour, ne repasse pas de l'autre côté de la cible",
                  min(limite.avance[limite.pas_du_plus_loin:]) >= limite.longueur - 1e-9)

    # ------------------------------------------------------------------ S10
    cran1, cran5 = s10(1), s10(5)
    tableau("S10 « replacement », cran 1 (allure 0,4 : 2,8 m/s), APRÈS", cran1, list(range(0, 9)) + list(range(42, 50)))
    tableau("S10 « replacement », cran 5 (allure 1 : 7 m/s), APRÈS", cran5, list(range(0, 3)) + list(range(16, 33)))
    print()
    controle("cran 1 : 2,8 m/s atteints au pas", cran1.premier_pas_a(2.8), 7)
    controle("cran 1 : premier pas de freinage", cran1.premier_freinage(), 44)
    controle("cran 1 : vitesse au pas 44", cran1.vitesse[44], 2.496, 0.001)
    controle("cran 1 : posé sur sa position au pas", cran1.pas_de_pose if cran1.pas_de_pose is not None else -1, 47)
    controle_vrai("cran 1 : ne dépasse pas, n'en repart pas", cran1.depassement <= 1e-9 and cran1.reste_pose)
    controle("cran 5 : 7 m/s atteints au pas", cran5.premier_pas_a(7.0), 18)
    controle("cran 5 : premier pas de freinage", cran5.premier_freinage(), 20)
    controle("cran 5 : vitesse au pas 20", cran5.vitesse[20], 6.636, 0.001)
    controle("cran 5 : posé sur sa position au pas", cran5.pas_de_pose if cran5.pas_de_pose is not None else -1, 30)
    controle_vrai("cran 5 : ne dépasse pas, n'en repart pas", cran5.depassement <= 1e-9 and cran5.reste_pose)

    # ------------------------------------------------------------------ S32
    poursuite = s32()
    print()
    print("S32 « agressivite », la poursuite seule (hypothèses dans le programme), APRÈS")
    print("   pas | écart porteur − B6 (m) | vitesse de B6 (m/s)")
    for pas, ecart, vitesse in poursuite:
        if pas >= 18 and pas <= 42:
            print("  %4d | %22s | %19s" % (pas, fr(ecart), fr(vitesse)))
    a_portee = [pas for pas, ecart, _v in poursuite if ecart <= 1.5]
    devant = [pas for pas, ecart, _v in poursuite if ecart < 0.0]
    print()
    controle("premier état où B6 est à 1,5 m ou moins du porteur : pas", a_portee[0] if a_portee else -1, 28)
    controle("écart à ce pas", poursuite[28][1], 1.361, 0.001)
    controle("vitesse de B6 à ce pas", poursuite[28][2], 6.290, 0.001)
    controle("B6 passe devant le porteur au pas", devant[0] if devant else -1, 39)
    controle("vitesse de B6 à ce pas", poursuite[39][2], 4.682, 0.001)
    controle_vrai("une fois devant, B6 ne dépasse jamais 6 m/s (il n'atteint donc pas le seuil de tacle du cran 1)",
                  bool(devant) and max(v for pas, _e, v in poursuite if pas >= devant[0]) < 6.0)

    # ------------------------------------------------------------------ S03
    hauteurs, arret = s03()
    print()
    print("S03 « ballon-lobe » (a) : hauteurs lues sur les trames")
    controle("premier sommet, trame du pas 10", hauteurs[10], 4.905, 0.001)
    controle("premier rebond, sommet, trame du pas 25", hauteurs[25], 1.226, 0.001)
    controle("second rebond, trame du pas 32", hauteurs[32], 0.294, 0.001)
    controle("second rebond, trame du pas 33", hauteurs[33], 0.294, 0.001)
    controle("plus grande hauteur lue après le pas 30", max(hauteurs[30:]), 0.294, 0.001)
    controle("arrêt du ballon, distance depuis le départ", arret, 45.20, 0.005, 2)

    print()
    if ECARTS == 0:
        print("RÉSULTAT : aucun écart. Les valeurs écrites dans la spécification sont celles du calcul pas par pas.")
        return 0
    print("RÉSULTAT : %d ÉCART(S). Le programme fait foi : corriger les lignes de la spécification signalées ci-dessus." % ECARTS)
    return 1


if __name__ == "__main__":
    sys.exit(main())
