#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Écrit les situations S140 à S146 du lot 13 « le gardien au moment du tir » (R193 à R197) dans jeu/donnees/situations/.

Les scènes sont celles de la section 6 de specs/moteur-de-match/13-lot-gardien-au-tir.md. La spécification les écrit dans
le repère du but gardé, (profondeur depuis la ligne ; v) ; ici, comme dans toutes les situations, les positions sont en
(u ; v) de A, qui attaque vers u = 105 : u = 105 − profondeur, même v. Dans le journal, x = u − 52,5 et y = −v.
Toutes les règles des lots précédents sont allumées (chantiers 1 à 5, corrections du diagnostic sans R161, valeur de la
possession et duel prévu « comme le moteur », jeu ouvert, lot 12), plus les cinq règles du lot (R193 à R197), sauf mention
contraire de la scène. Une variante « sans-regle » éteint la règle (ou les règles) que la scène montre, et rien d'autre.

S145 (R197) n'a pas de fichier : la mi-temps n'existe que dans un match ; c'est un test du moteur (TestsDuLot13).

Ce que ce programme NE FAIT PAS : il ne calcule aucun nombre. Les textes des descriptions sont dans
textes_situations_s140_s146.json : le texte commun d'une scène, et le « constat » de chaque variante, qui est ce que le
MOTEUR RÉEL donne (2026-12-22, tech-moteur-ia), relevé par « ./simu situation NOM --graine 1 --sans-ouvrir » puis lu dans
le journal de la situation ; un écart avec la spécification est dit dans le constat et dans jeu/LISEZMOI.md. Quand une
scène ne montrait pas son constat, ce sont ses POSITIONS qui ont été changées, jamais une valeur de réglage.

À lancer depuis n'importe où :  python3 specs/moteur-de-match/calculs/ecrire_situations_s140_s146.py
Ce qu'on doit voir : une ligne par fichier écrit, puis le nombre de situations écrites.
"""
import json
import os

import ecrire_situations_s110_s116 as lot
import ecrire_situations_s132_s139 as lot_12

ICI = os.path.dirname(os.path.abspath(__file__))
SPEC = " (specs/moteur-de-match/13-lot-gardien-au-tir.md, section 6)."
TEXTES = json.load(open(os.path.join(ICI, "textes_situations_s140_s146.json"), encoding="utf-8"))

(R193, R194, R195, R196, R197) = (
    "gardien_suit_la_passe", "gardien_garde_la_passe", "gardien_pose", "contre_pied_du_gardien", "pause_efface_les_duels")
LOT_13 = [R193, R194, R195, R196, R197]
# Tout ce qui est allumé avant le lot : chantiers 1 à 5, corrections, valeur de la possession, duel prévu, jeu ouvert, lot 12.
AVANT = lot_12.AVANT + lot_12.LOT_12
RAYON_1 = lot_12.RAYON_1


def regles(sans=()):
    return [r for r in AVANT + LOT_13 if r not in sans]


def texte(nom):
    return TEXTES[nom.split("-")[0]] + " " + TEXTES[nom + ":constat"]


def scene(nom, porteur, joueurs, allumees, duree=30, pastille="B1"):
    lot.SPEC = SPEC
    n = lot.situation(nom, texte(nom), duree, int(porteur[1:]), joueurs, allumees)
    chemin = os.path.join(lot.DOSSIER, nom + ".json")
    o = json.load(open(chemin, encoding="utf-8"))
    o["equipes"]["A"]["tactique"] = RAYON_1
    o["affichage"]["pastille"] = {"equipe": pastille[0], "numero": int(pastille[1:])}
    with open(chemin, "w", encoding="utf-8") as f:
        json.dump(o, f, ensure_ascii=False, indent=2)
        f.write("\n")
    return n


def du_but(profondeur, v):
    """Du repère du but gardé (profondeur ; v) de la spécification au repère (u ; v) des situations."""
    return (round(105 - profondeur, 5), v)


def passeur(nom, u, v, vers, partenaire):
    """Un joueur dont la passe au sol est imposée au pas 1, sans erreur, vers ce point, pour ce partenaire ; figé ensuite."""
    j = lot.joueur(nom, "force_puis_fige", u, v)
    j["geste"] = {"nom": "PASSER", "parametres": {"point_vise": list(vers), "partenaire": int(partenaire[1:]), "trajectoire": "sol", "vitesse": None},
                  "erreur": "sans_erreur", "tirages": None}
    return j


def s140():
    def variante(nom, allumees, a9=(14, 12)):
        j = [lot.fige("A10", *du_but(20, 0))]
        if a9 is not None:
            j.append(lot.fige("A9", *du_but(*a9)))
        j += [lot.fige("B4", *du_but(10, -15)), lot.libre("B1", *du_but(4, 0))]
        return scene(nom, "A10", j, allumees, duree=40)
    return (variante("s140", regles()) + variante("s140-sans-regle", regles((R194,)))
            + variante("s140-seul", regles(), a9=None) + variante("s140-en-retrait", regles(), a9=(33, 0)))


def s141():
    def variante(nom, allumees, b1, coupee=False):
        j = [passeur("A7", *du_but(20, -8), du_but(20, 8), "A10"), lot.libre("A10", *du_but(20, 10.35)),
             lot.fige("B4", *du_but(10, -15)), lot.libre("B1", *du_but(*b1))]
        if coupee:
            j.insert(2, lot.libre("B6", *du_but(20, 2)))
        return scene(nom, "A7", j, allumees, duree=40)
    return (variante("s141", regles(), S141_PLACE_ALLUMEE) + variante("s141-sans-regle", regles((R193, R194, R195)), S141_PLACE_ETEINTE)
            + variante("s141-r193-seule", regles((R194, R195)), S141_PLACE_ETEINTE) + variante("s141-coupee", regles(), S141_PLACE_ALLUMEE, coupee=True))


# La place de B1 quand A7 tient le ballon en (20 ; −8) : relevée sur le moteur (B1 posé là ne bouge pas avant la passe).
S141_PLACE_ALLUMEE = (1.86, -0.95)
S141_PLACE_ETEINTE = (5.13, -2.22)


def s142():
    def variante(nom, allumees):
        j = [passeur("A7", *du_but(20, -8), du_but(20, 8), "A10"), lot.libre("A10", *du_but(20, 10.35)),
             lot.fige("B4", *du_but(10, -15)), lot.libre("B1", *du_but(5, -3))]
        return scene(nom, "A7", j, allumees, duree=50)
    return variante("s142", regles()) + variante("s142-sans-regle", regles((R195,)))


def s143():
    def variante(nom, allumees, course):
        j = [lot_12.tireur("A10", 82, 0, (-3.16, 0)), lot.libre("B1", 99.5, 0, vitesse=(0, course))]
        return scene(nom, "A10", j, allumees)
    return (variante("s143", regles(), -3) + variante("s143-vers-le-ballon", regles(), 3) + variante("s143-pret", regles(), -1.2)
            + variante("s143-sans-regle", regles((R196,)), -3))


def s144():
    def variante(nom, allumees):
        j = [lot.deplace("A7", *du_but(15, -15), 0, 5, 60), lot.libre("B1", *du_but(*S144_PLACE))]
        return scene(nom, "A7", j, allumees, duree=60)
    return variante("s144", regles()) + variante("s144-sans-regle", regles((R195,)))


# La place de B1 quand A7 tient le ballon en (15 ; −15) : relevée sur le moteur.
S144_PLACE = (2.0, -2.0)


def s146():
    """S146 : les scènes d'avant, rejouées avec le lot : la même situation, les cinq règles du lot ajoutées à ses règles allumées."""
    total = 0
    for nom in ("s85", "s86", "s87", "s101", "s108", "s132", "s133"):
        o = json.load(open(os.path.join(lot.DOSSIER, nom + ".json"), encoding="utf-8"))
        o["nom"] = "s146-" + nom
        o["description"] = TEXTES["s146"] + " " + TEXTES["s146-" + nom + ":constat"] + SPEC
        o["regles_allumees"] = o.get("regles_allumees", []) + [r for r in LOT_13 if r not in o.get("regles_allumees", [])]
        with open(os.path.join(lot.DOSSIER, "s146-" + nom + ".json"), "w", encoding="utf-8") as f:
            json.dump(o, f, ensure_ascii=False, indent=2)
            f.write("\n")
        print("écrit : jeu/donnees/situations/s146-%s.json" % nom)
        total += 1
    return total


if __name__ == "__main__":
    total = s140() + s141() + s142() + s143() + s144() + s146()
    print("%d situations écrites" % total)
