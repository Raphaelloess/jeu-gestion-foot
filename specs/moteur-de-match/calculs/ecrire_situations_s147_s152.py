#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Écrit les situations S147 à S152 du lot 14 « fermer le tireur » (R198 à R201) dans jeu/donnees/situations/.

Les scènes sont celles de la section 6 de specs/moteur-de-match/14-lot-fermer-le-tireur.md. La spécification les écrit dans
le repère du but gardé, (profondeur depuis la ligne ; v), A défend et B attaque : c'est le repère (u ; v) de A, celui de
toutes les situations (A attaque vers u = 105 : son but est en u = 0). Aucune conversion. Dans le journal, x = u − 52,5 et
y = −v. Toutes les règles des lots précédents sont allumées (chantiers 1 à 5, corrections du diagnostic sans R161, valeur
de la possession et duel prévu « comme le moteur », jeu ouvert, lot 12, lot 13), plus les quatre règles du lot (R198 à
R201), sauf mention contraire de la scène. Une variante « sans-regle » éteint la règle (ou les règles) que la scène
montre, et rien d'autre. Crans 3 partout (tactique « base-442 »), sauf les variantes « cran » de S151.

S150 (R200) n'a pas de fichier : la spécification en fait un test direct du modèle du tir (TestsDuLot14, « S150 »).

Ce que ce programme NE FAIT PAS : il ne calcule aucun nombre. Les textes des descriptions sont dans
textes_situations_s147_s152.json : le texte commun d'une scène, et le « constat » de chaque variante, qui est ce que le
MOTEUR RÉEL donne (2026-12-22, tech-moteur-ia), relevé par « ./simu situation NOM --graine 1 --sans-ouvrir » puis lu dans
le journal de la situation ; un écart avec la spécification est dit dans le constat et dans jeu/LISEZMOI.md. Quand une
scène ne montrait pas son constat, ce sont ses POSITIONS qui ont été changées, jamais une valeur de réglage.

À lancer depuis n'importe où :  python3 specs/moteur-de-match/calculs/ecrire_situations_s147_s152.py
Ce qu'on doit voir : une ligne par fichier écrit, puis le nombre de situations écrites.
"""
import json
import os

import ecrire_situations_s110_s116 as lot
import ecrire_situations_s132_s139 as lot_12
import ecrire_situations_s140_s146 as lot_13

ICI = os.path.dirname(os.path.abspath(__file__))
SPEC = " (specs/moteur-de-match/14-lot-fermer-le-tireur.md, section 6)."
TEXTES = json.load(open(os.path.join(ICI, "textes_situations_s147_s152.json"), encoding="utf-8"))

(R198, R199, R200, R201) = ("defense_lit_l_arrivee", "fermeture_des_la_frappe", "pression_de_face", "retour_defensif")
LOT_14 = [R198, R199, R200, R201]
# Tout ce qui est allumé avant le lot : chantiers 1 à 5, corrections, valeur de la possession, duel prévu, jeu ouvert, lots 12 et 13.
AVANT = lot_13.AVANT + lot_13.LOT_13
BASE = "base-442"


def regles(sans=()):
    return [r for r in AVANT + LOT_14 if r not in sans]


def texte(nom):
    return TEXTES[nom.split("-")[0]] + " " + TEXTES[nom + ":constat"]


def scene(nom, porteur, joueurs, allumees, duree=30, pastille="A4", tactique_a=BASE):
    """Une scène où B attaque (il a le ballon) et A défend son but, en u = 0 ; crans 3 pour les deux équipes."""
    lot.SPEC = SPEC
    n = lot.situation(nom, texte(nom), duree, int(porteur[1:]), joueurs, allumees)
    chemin = os.path.join(lot.DOSSIER, nom + ".json")
    o = json.load(open(chemin, encoding="utf-8"))
    o["equipes"]["A"]["tactique"] = tactique_a
    o["possession"] = porteur[0]
    o["ballon"]["porteur"]["equipe"] = porteur[0]
    o["affichage"]["pastille"] = {"equipe": pastille[0], "numero": int(pastille[1:])}
    with open(chemin, "w", encoding="utf-8") as f:
        json.dump(o, f, ensure_ascii=False, indent=2)
        f.write("\n")
    return n


def poste(nom, u, v, vitesse=(0, 0)):
    """Un joueur libre, « posté en (u ; v) » : il y est au départ, et sa place de photo (R21) est ce point."""
    j = lot.libre(nom, u, v, vitesse)
    j["poste"] = [u, v]
    return j


def passeur(nom, u, v, vers, partenaire):
    """Un joueur dont la passe au sol est imposée au pas 1, sans erreur, vers ce point, pour ce partenaire ; figé ensuite."""
    return lot_13.passeur(nom, u, v, vers, partenaire)


# Les joueurs figés du décor, à plus de 30 m du but de A : ils ne jouent aucun rôle.
LOIN = [lot.fige("A9", 60, 10), lot.fige("B4", 70, -10)]


def s147():
    def variante(nom, allumees, depart=(20, -12), vers=(16, 0), b10=(15, 2.8), coupee=False):
        j = [passeur("B7", depart[0], depart[1], vers, "B10"), poste("B10", *b10), poste("A4", 11, -4), poste("A5", 13, 2.5)] + LOIN
        if coupee:
            j.insert(2, lot.libre("A6", 18, -6))
        return scene(nom, "B7", j, allumees, duree=40)
    return (variante("s147", regles()) + variante("s147-sans-regle", regles((R198,)))
            + variante("s147-coupee", regles(), coupee=True)
            + variante("s147-en-retrait", regles(), depart=(18, -6), vers=(30, 0), b10=(31, 2.8))
            + variante("s147-en-retrait-sans-regle", regles((R198,)), depart=(18, -6), vers=(30, 0), b10=(31, 2.8)))


def s148():
    def variante(nom, allumees, decalage=0, a5=(13, 4.5), gardien=False):
        d = decalage
        j = [passeur("B7", 20 + d, -12, (16 + d, 0), "B10"), poste("B10", 15 + d, 2.8), poste("A4", 11 + d, -4), poste("A5", a5[0] + d, a5[1])] + LOIN
        if gardien:
            # Scène ajustée d'après le moteur : A5 parti plus haut que B10, il faut un second défenseur derrière lui, sinon la
            # passe est sifflée hors-jeu. Le gardien A1, figé sur sa ligne, tient ce rôle (figé, il ne décide ni n'arrête).
            j.append(lot.fige("A1", 0.5, 0))
        return scene(nom, "B7", j, allumees, duree=40, pastille="A5")
    return (variante("s148", regles()) + variante("s148-sans-regle", regles((R199,)))
            + variante("s148-loin-du-but", regles(), decalage=14)
            + variante("s148-depasse", regles(), a5=(17.5, 3), gardien=True)
            + variante("s148-depasse-sans-regle", regles((R199,)), a5=(17.5, 3), gardien=True))


def s149():
    def variante(nom, allumees):
        # B10 court déjà vers (16 ; 6) à 5 m/s quand la passe part vers ce point.
        j = [passeur("B7", 20, -12, (16, 6), "B10"), lot.libre("B10", 15, 2.8, (1.5, 4.77)), poste("A4", 11, -4), poste("A5", 13, 4.5)] + LOIN
        return scene(nom, "B7", j, allumees, duree=40, pastille="A5")
    return variante("s149", regles()) + variante("s149-sans-regle", regles((R198, R199)))


def tactiques():
    return (lot_12.tactique("base-442-rigueur-8-a-1", "rigueur_replacement", 1, (lot_12.DEFENSE,), source=BASE)
            + lot_12.tactique("base-442-rigueur-8-a-5", "rigueur_replacement", 5, (lot_12.DEFENSE,), source=BASE))


def s151():
    def variante(nom, allumees, place=(34, -5), decalage=0, tactique_a=BASE):
        # Scène ajustée d'après le moteur (positions seulement) : dans la scène de la spécification (B10 de (22 ; 3) à
        # (18 ; 3)), le ballon est dans la zone de danger et A8, seul joueur libre, y reçoit un rôle (il ferme l'axe, puis il
        # est désigné) : il court déjà. Toute la scène est donc reculée de 18 m, hors de la zone (25 m), et A5, membre de la
        # ligne posté côté but devant le porteur, est le défenseur désigné : A8 reste un milieu sans rôle (hors zone, le
        # couvreur d'un membre de la ligne est un autre membre de la ligne, R121 : ici il n'y en a pas de libre).
        d = decalage
        a8 = lot.libre("A8", 48 + d, -6)
        a8["poste"] = [place[0] + d, place[1]]
        # B10, porté par la situation avec le ballon, avance de (40 ; 3) à (36 ; 3) à 2 m/s.
        j = [lot.deplace("B10", 40 + d, 3, -2, 0, 20), a8, poste("A5", 33 + d, 3), lot.fige("A4", 20 + d, 0), lot.fige("B4", 90, -10)]
        return scene(nom, "B10", j, allumees, duree=40, pastille="A8", tactique_a=tactique_a)
    return (variante("s151", regles()) + variante("s151-sans-regle", regles((R201,)))
            + variante("s151-cran-1", regles(), tactique_a="base-442-rigueur-8-a-1")
            + variante("s151-cran-1-sans-regle", regles((R201,)), tactique_a="base-442-rigueur-8-a-1")
            + variante("s151-cran-5", regles(), tactique_a="base-442-rigueur-8-a-5")
            + variante("s151-cran-5-sans-regle", regles((R201,)), tactique_a="base-442-rigueur-8-a-5")
            + variante("s151-reste-devant", regles(), place=(53, 0))
            + variante("s151-camp-adverse", regles(), decalage=20))


# S152 : les scènes d'avant que la spécification nomme (S50, S79, S85 à S87, S95 à S102, S105, S126 à S129, S140 à S142).
# S126 n'a pas de fichier : elle attend R178, qui n'est pas codée (jeu/LISEZMOI.md, lot « jeu ouvert »).
SCENES_D_AVANT = ("s50", "s79", "s85", "s86", "s87", "s95", "s96", "s97", "s98", "s99", "s100", "s101", "s102", "s105",
                  "s127", "s128", "s129", "s140", "s141", "s142")


def s152():
    """S152 : les scènes d'avant, rejouées avec le lot : la même situation, les quatre règles du lot ajoutées à ses règles allumées."""
    total = 0
    for nom in SCENES_D_AVANT:
        o = json.load(open(os.path.join(lot.DOSSIER, nom + ".json"), encoding="utf-8"))
        o["nom"] = "s152-" + nom
        o["description"] = TEXTES["s152"] + " " + TEXTES["s152-" + nom + ":constat"] + SPEC
        o["regles_allumees"] = o.get("regles_allumees", []) + [r for r in LOT_14 if r not in o.get("regles_allumees", [])]
        with open(os.path.join(lot.DOSSIER, "s152-" + nom + ".json"), "w", encoding="utf-8") as f:
            json.dump(o, f, ensure_ascii=False, indent=2)
            f.write("\n")
        print("écrit : jeu/donnees/situations/s152-%s.json" % nom)
        total += 1
    return total


if __name__ == "__main__":
    tactiques()
    total = s147() + s148() + s149() + s151() + s152()
    print("%d situations écrites" % total)
