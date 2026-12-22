#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Écrit les situations S132 à S139 du lot 12 « gardien, visée, soutien » (R186 à R192) dans jeu/donnees/situations/,
et les neuf tactiques de variante qu'elles emploient dans jeu/donnees/tactiques/.

Les scènes sont celles de la section 7 de specs/moteur-de-match/12-lot-gardien-soutien-visee.md. Repère : A attaque vers
u = 105, positions en (u ; v) de A ; dans le journal, x = u − 52,5 et y = −v. Toutes les règles des lots précédents sont
allumées (chantiers 1 à 5, corrections du diagnostic sans R161, valeur de la possession et duel prévu « comme le
moteur », jeu ouvert), plus les sept règles du lot (R186 à R192), sauf mention contraire de la scène. Une variante
« sans-regle » éteint la règle (ou les règles) que la scène montre, et rien d'autre.

Ce que ce programme NE FAIT PAS : il ne calcule aucun nombre. Les textes des descriptions sont dans
textes_situations_s132_s139.json : le texte commun d'une scène, et le « constat » de chaque variante, qui est ce que le
MOTEUR RÉEL donne (2026-12-22, tech-moteur-ia), relevé par « ./simu situation NOM --graine 1 --sans-ouvrir » puis lu dans
le journal de la situation ; un écart avec la spécification (ses nombres sont faits à la main) est dit dans le constat et
dans jeu/LISEZMOI.md. Quand une scène ne montrait pas son constat, ce sont ses POSITIONS qui ont été changées, jamais une
valeur de réglage : le texte commun de la scène le dit.

Les tactiques de variante sont la tactique « base-442-rayon-1 » (tous les rayons de liberté au cran 1 : personne ne se
démarque, les places de photo se lisent telles quelles) où UN curseur de l'emplacement 8 change, dans les rôles dits.

À lancer depuis n'importe où :  python3 specs/moteur-de-match/calculs/ecrire_situations_s132_s139.py
Ce qu'on doit voir : une ligne par fichier écrit, puis le nombre de tactiques et de situations écrites.
"""
import json
import os

import ecrire_situations_s110_s116 as lot
import ecrire_situations_s122_s131 as jeu_ouvert

ICI = os.path.dirname(os.path.abspath(__file__))
TACTIQUES = os.path.normpath(os.path.join(ICI, "..", "..", "..", "jeu", "donnees", "tactiques"))
SPEC = " (specs/moteur-de-match/12-lot-gardien-soutien-visee.md, section 7)."
TEXTES = json.load(open(os.path.join(ICI, "textes_situations_s132_s139.json"), encoding="utf-8"))

(R186, R187, R188, R189, R190, R191, R192) = (
    "gardien_qui_reagit", "visee_par_zone", "soutien", "arrivee_deuxieme_ligne", "entre_les_lignes",
    "decrochage_ou_profondeur", "interieur_ou_largeur")
LOT_12 = [R186, R187, R188, R189, R190, R191, R192]
# Tout ce qui est allumé avant le lot : chantiers 1 à 5, corrections, valeur de la possession, duel prévu, jeu ouvert.
AVANT = jeu_ouvert.AVANT + jeu_ouvert.JEU_OUVERT
RAYON_1 = "base-442-rayon-1"
RELANCE, ATTAQUE, DEFENSE = "relance", "attaque_placee", "defense"


def regles(sans=()):
    return [r for r in AVANT + LOT_12 if r not in sans]


def texte(nom):
    return TEXTES[nom.split("-")[0]] + " " + TEXTES[nom + ":constat"]


def tactique(nom, curseur, cran, roles, emplacement=8, source=RAYON_1):
    """Écrit la tactique « nom » : la tactique « source » où le curseur de l'emplacement vaut « cran » dans ces rôles."""
    lignes = open(os.path.join(TACTIQUES, source + ".json"), encoding="utf-8").read().split("\n")
    debut = lignes.index('    "roles": {')
    place = lignes.index('      "%d": {' % emplacement, debut)
    faits = 0
    for i in range(place + 1, place + 4):
        role = lignes[i].strip().split('"')[1]
        if role not in roles:
            continue
        avant = '"%s": 3' % curseur
        assert lignes[i].count(avant) == 1, (nom, role, curseur)
        lignes[i] = lignes[i].replace(avant, '"%s": %d' % (curseur, cran))
        faits += 1
    assert faits == len(roles), (nom, roles)
    ligne_du_nom = '  "nom": "%s",' % source
    assert lignes.count(ligne_du_nom) == 1
    lignes[lignes.index(ligne_du_nom)] = '  "nom": "%s",' % nom
    with open(os.path.join(TACTIQUES, nom + ".json"), "w", encoding="utf-8") as f:
        f.write("\n".join(lignes))
    print("écrit : jeu/donnees/tactiques/%s.json" % nom)
    return 1


def tactiques():
    deux = (RELANCE, ATTAQUE)
    return (tactique("base-442-rayon-1-soutien-8-a-1", "soutien", 1, deux) + tactique("base-442-rayon-1-soutien-8-a-5", "soutien", 5, deux)
            + tactique("base-442-rayon-1-entree-surface-8-a-1", "entree_surface", 1, (ATTAQUE,))
            + tactique("base-442-rayon-1-entre-les-lignes-7-a-1", "entre_les_lignes", 1, (ATTAQUE,), emplacement=7)
            + tactique("base-442-rayon-1-decrochage-8-a-1", "decrochage_profondeur", 1, deux)
            + tactique("base-442-rayon-1-profondeur-8-a-5", "decrochage_profondeur", 5, deux)
            + tactique("base-442-rayon-1-interieur-8-a-1", "interieur_largeur", 1, deux)
            + tactique("base-442-rayon-1-largeur-8-a-5", "interieur_largeur", 5, deux)
            + tactique("base-442-rayon-1-defense-8-a-5", "decrochage_profondeur", 5, (DEFENSE,)))


def scene(nom, porteur, joueurs, allumees, duree=30, tactique_a=RAYON_1, pastille=None):
    lot.SPEC = SPEC
    n = lot.situation(nom, texte(nom), duree, int(porteur[1:]), joueurs, allumees)
    chemin = os.path.join(lot.DOSSIER, nom + ".json")
    o = json.load(open(chemin, encoding="utf-8"))
    o["equipes"]["A"]["tactique"] = tactique_a
    if pastille is not None:
        o["affichage"]["pastille"] = {"equipe": pastille[0], "numero": int(pastille[1:])}
    with open(chemin, "w", encoding="utf-8") as f:
        json.dump(o, f, ensure_ascii=False, indent=2)
        f.write("\n")
    return n


def tireur(nom, u, v, vise, vitesse=23, lecture=None, point=None, statut="force_puis_fige", pas=None):
    """Un tireur dont le TIRER est imposé au pas 1, sans erreur (z1 = z2 = 0) ; « vise » : (y ; h) du journal, ou None : il choisit."""
    parametres = {"vise_but": None if vise is None else list(vise), "vitesse": vitesse}
    if lecture is not None:
        parametres["lecture_du_gardien"] = lecture
    if point is not None:
        parametres["point_de_zone"] = point
    j = lot.joueur(nom, statut, u, v)
    j["geste"] = {"nom": "TIRER", "parametres": parametres, "erreur": "sans_erreur", "tirages": None}
    if pas is not None:
        j["geste"]["au_pas"] = pas
    return j


def cible(nom, u, v, vers, allure=1.0):
    """Un joueur qui décide lui-même mais dont la cible de déplacement est imposée (S01)."""
    j = lot.libre(nom, u, v)
    j["cible"] = list(vers)
    j["allure"] = allure
    return j


def a_sa_place(nom):
    """Un joueur de A posé sur sa place de photo (la situation l'y met au pas 0), qui décide lui-même."""
    j = lot.libre(nom, 0, 0)
    j["position"] = None
    return j


def s132():
    def variante(nom, allumees, lecture=None):
        j = [tireur("A10", 82, 0, (-3.16, 0), lecture=lecture), lot.libre("B1", 99.5, 0)]
        return scene(nom, "A10", j, allumees, pastille="B1")
    return variante("s132", regles()) + variante("s132-sans-regle", regles((R186,)), lecture="mauvais")


def s133():
    def variante(nom, allumees, v):
        # Le tir part au pas 2 : la posture basse du gardien (R135, 3) se lit sur son motif de la photo, et il n'a le
        # motif « fermeture_gardien » qu'après avoir décidé une fois (au pas 1). La spec le voulait « au pas de la frappe ».
        j = [tireur("A9", 97.5, 0, (-v, 0.407), pas=2), lot.libre("B1", 99.5, 0)]
        return scene(nom, "A9", j, allumees, pastille="B1")
    return (variante("s133", regles(), 2.440) + variante("s133-exterieur", regles(), 3.253)
            + variante("s133-sans-regle", regles((R186,)), 2.440))


def s134():
    # Positions ajustées d'après le moteur. La spec posait A10 seul devant le gardien : libre, il ne tire pas, il avance
    # balle au pied (la conduite vers le but vaut plus que le tir, tant que personne ne vient). Deux défenseurs qui
    # décident, B4 et B5 en (91,5 ; ±3), viennent sur lui : il tire à sa première décision (pas 2). La variante
    # « impose » garde la scène de la spec (A10 seul, tir imposé sans point visé : le point du milieu, sans tirage).
    def variante(nom, allumees, b1=(99.5, 0), force=False):
        if force:
            j = [tireur("A10", 89, 0, None, vitesse=None), lot.libre("B1", *b1)]
        else:
            j = [lot.libre("A10", 89, 0), lot.libre("B4", 91.5, 3), lot.libre("B5", 91.5, -3), lot.libre("B1", *b1)]
        return scene(nom, "A10", j, allumees)
    return (variante("s134", regles()) + variante("s134-sans-regle", regles((R187,)))
            + variante("s134-gardien-decale", regles(), b1=(99.5, 1.5)) + variante("s134-impose", regles(), force=True))


def s135():
    def variante(nom, allumees, tactique_a=RAYON_1):
        j = [lot.deplace("A10", 70, 0, 5, 0, 30), lot.libre("A8", 55, -8), lot.GARDIEN]
        return scene(nom, "A10", j, allumees, duree=30, tactique_a=tactique_a, pastille="A8")
    return (variante("s135", regles()) + variante("s135-sans-regle", regles((R188,)))
            + variante("s135-cran-1", regles(), "base-442-rayon-1-soutien-8-a-1")
            + variante("s135-cran-5", regles(), "base-442-rayon-1-soutien-8-a-5"))


def s136():
    def variante(nom, allumees, ballon=(85, 0), tactique_a=RAYON_1, b7=None, duree=40):
        # « il-le-suit », positions ajustées d'après le moteur : avec B2 en (92 ; 7), les deux autres points sont
        # fermés (ouverture 0 et 0,09 m) et A8 n'a aucune raison de changer : la scène ne montrait rien. B2 est en
        # (92 ; 5,5) : le point de gauche de l'attaque reste ouvert de 1,1 m, et A8 y passe quand B7 a fermé le sien.
        j = [lot.fige("A10", *ballon), lot.libre("A8", 77, -8), lot.libre("A7", 77, 8),
             lot.fige("B4", 93, 0), lot.fige("B2", 92, 5.5 if b7 else 7), lot.fige("B5", 95, 22)]
        if b7:
            j.append(cible("B7", 80, -9, (94, -9.16)))
        return scene(nom, "A10", j + [lot.GARDIEN], allumees, duree=duree, tactique_a=tactique_a, pastille="A8")
    return (variante("s136", regles()) + variante("s136-sans-regle", regles((R189,)))
            + variante("s136-cran-1", regles(), tactique_a="base-442-rayon-1-entree-surface-8-a-1")
            + variante("s136-aile", regles(), ballon=(92, 28)) + variante("s136-il-le-suit", regles(), b7=True, duree=70))


def s137():
    def variante(nom, allumees, ballon=(60, 0), a8=True, tactique_a=RAYON_1):
        j = [lot.fige("A4", *ballon), lot.libre("A7", 59.4, 8), lot.libre("A6", 69.4, 26), lot.libre("A9", 69.4, -26),
             lot.fige("B2", 85, 21), lot.fige("B4", 85, 7), lot.fige("B5", 85, -7), lot.fige("B3", 85, -21),
             lot.fige("B6", 70, 20), lot.fige("B7", 70, 0), lot.fige("B8", 70, -7), lot.fige("B9", 70, -20)]
        if a8:
            j.insert(2, lot.libre("A8", 59.4, -8))
        return scene(nom, "A4", j + [lot.GARDIEN], allumees, duree=40, tactique_a=tactique_a, pastille="A7")
    return (variante("s137", regles()) + variante("s137-sans-regle", regles((R190,))) + variante("s137-seul", regles(), a8=False)
            + variante("s137-ballon-passe", regles(), ballon=(80, 0))
            + variante("s137-cran-1", regles(), tactique_a="base-442-rayon-1-entre-les-lignes-7-a-1"))


def s138():
    def variante(nom, allumees, tactique_a=RAYON_1):
        j = [lot.fige("A10", 65.6, 0), a_sa_place("A8"), lot.GARDIEN]
        return scene(nom, "A10", j, allumees, duree=10, tactique_a=tactique_a, pastille="A8")
    return (variante("s138", regles())
            + variante("s138-decrochage", regles(), "base-442-rayon-1-decrochage-8-a-1")
            + variante("s138-profondeur", regles(), "base-442-rayon-1-profondeur-8-a-5")
            + variante("s138-interieur", regles(), "base-442-rayon-1-interieur-8-a-1")
            + variante("s138-largeur", regles(), "base-442-rayon-1-largeur-8-a-5")
            + variante("s138-defense", regles(), "base-442-rayon-1-defense-8-a-5")
            + variante("s138-sans-regle", regles((R191, R192)), "base-442-rayon-1-profondeur-8-a-5"))


def s139():
    """S139 : les scènes d'avant, rejouées avec le lot : la même situation, les sept règles du lot ajoutées à ses règles allumées."""
    total = 0
    for nom in ("s85", "s108", "s122", "s123", "s127"):
        o = json.load(open(os.path.join(lot.DOSSIER, nom + ".json"), encoding="utf-8"))
        o["nom"] = "s139-" + nom
        o["description"] = TEXTES["s139"] + " " + TEXTES["s139-" + nom + ":constat"] + SPEC
        o["regles_allumees"] = o.get("regles_allumees", []) + [r for r in LOT_12 if r not in o.get("regles_allumees", [])]
        with open(os.path.join(lot.DOSSIER, "s139-" + nom + ".json"), "w", encoding="utf-8") as f:
            json.dump(o, f, ensure_ascii=False, indent=2)
            f.write("\n")
        print("écrit : jeu/donnees/situations/s139-%s.json" % nom)
        total += 1
    return total


if __name__ == "__main__":
    nombre = tactiques()
    total = s132() + s133() + s134() + s135() + s136() + s137() + s138() + s139()
    print("%d tactiques et %d situations écrites" % (nombre, total))
