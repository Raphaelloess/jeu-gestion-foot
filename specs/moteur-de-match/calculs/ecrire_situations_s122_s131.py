#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Écrit les situations S122 à S131 du lot « jeu ouvert » (R174 à R185) dans jeu/donnees/situations/.

Les scènes sont celles de la section 6 de specs/moteur-de-match/11-lot-jeu-ouvert.md. Repère : A attaque vers u = 105,
positions en (u ; v) de A ; dans le journal, x = u − 52,5 et y = −v. Toutes les règles des lots précédents sont allumées
(chantiers 1 à 4, corrections du diagnostic sans R161, valeur de la possession et duel prévu « comme le moteur »,
contacts et duels), plus les dix règles codées du lot (R174 à R177, R179 à R184), sauf mention contraire de la scène.
Une variante « sans-regle » éteint la règle (ou les règles) que la scène montre, et rien d'autre.

S126 (R178, la tête au but) et les variantes « avec-tete » et « sans-tete » de S125 NE SONT PAS ÉCRITES : R178 n'est pas
codée (ses réglages attendent la réponse de la Recherche, question 1 de la spécification).

Ce que ce programme NE FAIT PAS : il ne calcule aucun nombre. Les textes des descriptions sont dans
textes_situations_s122_s131.json : le texte commun d'une scène, et le « constat » de chaque variante, qui est ce que le
MOTEUR RÉEL donne (2026-12-22, tech-moteur-ia), relevé par « ./simu situation NOM --graine 1 --notes-du-porteur
--sans-ouvrir » ; un écart avec la spécification (ses nombres sont faits à la main) est dit dans le constat et dans
jeu/LISEZMOI.md. Quand une scène ne montrait pas son constat, ce sont ses POSITIONS qui ont été changées, jamais une
valeur de réglage : le texte commun de la scène le dit.

À lancer depuis n'importe où :  python3 specs/moteur-de-match/calculs/ecrire_situations_s122_s131.py
Ce qu'on doit voir : une ligne par fichier écrit, puis le nombre de situations écrites.
"""
import json
import os

import ecrire_situations_s110_s116 as lot

ICI = os.path.dirname(os.path.abspath(__file__))
SPEC = " (specs/moteur-de-match/11-lot-jeu-ouvert.md, section 6)."
TEXTES = json.load(open(os.path.join(ICI, "textes_situations_s122_s131.json"), encoding="utf-8"))

DP = "duel_prevu_comme_le_moteur"
CHANTIER_5 = ["tete_a_sa_portee", "premier_contact_dispute", "faute_sur_dribble", "faute_aerienne"]
(R174, R175, R176, R177, R179, R180, R181, R182, R183, R184) = (
    "reception_disputee", "espace_qui_vaut", "suite_du_choc", "centre_vers_un_partenaire", "appels_dans_la_surface",
    "retard_qui_ralentit", "suivant_qui_sort", "tacle_sur_la_situation", "faute_du_retard", "dernier_qui_engage")
JEU_OUVERT = [R174, R175, R176, R177, R179, R180, R181, R182, R183, R184]
R164 = lot.R164
# Tout ce qui est allumé avant le lot : chantiers 1 à 4, corrections, valeur de la possession, duel prévu, chantier 5.
AVANT = lot.AVANT + lot.LOT + [DP] + CHANTIER_5
GARDIEN = lot.GARDIEN


def regles(sans=()):
    return [r for r in AVANT + JEU_OUVERT if r not in sans]


def texte(nom):
    return TEXTES[nom.split("-")[0]] + " " + TEXTES[nom + ":constat"]


def scene(nom, porteur, joueurs, allumees, duree=30, ballon=None):
    lot.SPEC = SPEC
    n = lot.situation(nom, texte(nom), duree, int(porteur[1:]), joueurs, allumees)
    if ballon is not None:
        chemin = os.path.join(lot.DOSSIER, nom + ".json")
        o = json.load(open(chemin, encoding="utf-8"))
        o["ballon"] = ballon
        with open(chemin, "w", encoding="utf-8") as f:
            json.dump(o, f, ensure_ascii=False, indent=2)
            f.write("\n")
    return n


def force(nom, u, v, geste, parametres, tirages=None, vitesse=(0, 0), **attributs):
    j = lot.joueur(nom, "force", u, v, vitesse, **attributs)
    j["geste"] = {"nom": geste, "parametres": parametres, "erreur": "imposee", "tirages": list(tirages or [])}
    return j


def s122():
    # Positions ajustées d'après le moteur (la spec écrivait A4 (55 ; 0), A10 (83 ; 0), B4 (84,4 ; 0), B5 (89 ; 4),
    # A8 (68 ; −14)) : la passe au sol est reçue au point de rencontre W, 5,6 m devant le receveur, où le marqueur
    # projeté (Σ) est à 5,3 m, et hors de la zone de danger celui qui « cadre » reste à 2 m : aucun tacle prévu, la
    # note ne bouge pas. La variante « loin » garde ces positions pour le montrer. Ici la passe est courte (8 m) et
    # la réception est dans la zone de danger, où le marqueur couvert engage (R152).
    def variante(nom, allumees, defenseurs=True, loin=False):
        if loin:
            j = [lot.libre("A4", 55, 0), lot.fige("A10", 83, 0), lot.fige("A8", 68, -14), lot.fige("B4", 84.4, 0), lot.fige("B5", 89, 4)]
        else:
            j = [lot.libre("A4", 80, 0), lot.fige("A10", 88, 0), lot.fige("A8", 72, -16)]
            if defenseurs:
                j += [lot.fige("B4", 89, 0), lot.fige("B5", 92, 3)]
        return scene(nom, "A4", j + [GARDIEN], allumees)
    sans = (R164, R175)
    return (variante("s122", regles(sans)) + variante("s122-sans-regle", regles(sans + (R174,)))
            + variante("s122-demarque", regles(sans), defenseurs=False) + variante("s122-loin", regles(sans), loin=True))


def s123():
    def variante(nom, allumees, b2=(78, 10)):
        j = [lot.libre("A8", 60, 0), lot.fige("A6", 72, 24), lot.fige("B2", *b2), GARDIEN]
        return scene(nom, "A8", j, allumees)
    return variante("s123", regles()) + variante("s123-sans-regle", regles((R175,))) + variante("s123-ferme", regles(), b2=(75, 24))


def s124():
    def variante(nom, allumees):
        # Positions fixées d'après le moteur (la spec les laissait au développeur) : A7 lancé à 5,6 m/s, le corps B8
        # (figé, non désigné) 3 m devant lui, B6 désigné 2,2 m derrière B8, couvert par B4, dans la zone de danger
        # (hors de la zone, celui qui « cadre » reste à 2 m et ne vient pas tacler le porteur arrêté).
        j = [lot.libre("A7", 83.5, 0, (5.6, 0)), lot.fige("B8", 86.5, 0), lot.libre("B6", 88.5, 1.0), lot.fige("B4", 92, 2), GARDIEN]
        return scene(nom, "A7", j, allumees)
    return variante("s124", regles()) + variante("s124-sans-regle", regles((R176,)))


def s125():
    def variante(nom, allumees, a9=(96, 2), b4=True):
        j = [lot.libre("A7", 94, 26), lot.fige("A9", *a9)]
        if b4:
            j.append(lot.fige("B4", a9[0] + 0.8, a9[1]))
        return scene(nom, "A7", j + [GARDIEN], allumees)
    return (variante("s125", regles()) + variante("s125-sans-regle", regles((R177,))) + variante("s125-seul", regles(), b4=False)
            + variante("s125-personne", regles(), a9=(80, 2), b4=False))


def s127():
    def variante(nom, allumees, a6=(92, 28)):
        j = [lot.fige("A6", *a6), lot.libre("A10", 90, 6), lot.libre("A11", 90, -6), lot.libre("A7", 82, 8), lot.libre("A8", 80, -10),
             lot.libre("A4", 70, 5), lot.libre("A5", 70, -5),
             lot.fige("B2", 97, 12), lot.fige("B4", 97, 4), lot.fige("B5", 97, -4), lot.fige("B3", 97, -12), GARDIEN]
        return scene(nom, "A6", j, allumees)
    return variante("s127", regles()) + variante("s127-sans-regle", regles((R179,))) + variante("s127-au-centre", regles(), a6=(92, 10))


def s128():
    def variante(nom, allumees, couvreur=None):
        j = [lot.libre("A4", 50, 0, (5.6, 0)), lot.libre("B8", 52, 0, (5.6, 0)), lot.fige("B5", 70, 20)]
        if couvreur:
            j.append(lot.fige("B4", *couvreur))
        return scene(nom, "A4", j + [GARDIEN], allumees, duree=60)
    return (variante("s128", regles()) + variante("s128-sans-regle", regles((R180,)))
            + variante("s128-couvert", regles(), couvreur=(58, 0)))


def s129():
    # Positions ajustées d'après le moteur. La spec posait B8 en (52 ; 6), à 13,4 m : R115 le désigne déjà sans la
    # règle. Il part de (66 ; 10), à 27 m : sans la règle le désigné reste B9, dépassé, pendant près de vingt pas.
    # « contact » : la spec posait B7 à 1,2 m du porteur à l'arrêt, mais le plus proche est toujours le désigné.
    # Ici le porteur lancé arrive à 1,5 m de B4, membre de la ligne (que le cas 1 ne sort pas tant que B8 a une
    # mesure), alors que B8, désigné, est encore à 13 m.
    def variante(nom, allumees, contact=False):
        ligne = 42.5 if contact else 70
        j = [lot.libre("A4", 40, 0, (5.6, 0)), lot.libre("B9", 38.5, 1), lot.libre("B8", *((55, 8) if contact else (66, 10))),
             lot.libre("B2", ligne, 15 if contact else 14), lot.libre("B4", ligne, 0.3 if contact else 5),
             lot.libre("B5", ligne, -9 if contact else -5), lot.libre("B3", ligne, -18 if contact else -14)]
        return scene(nom, "A4", j + [GARDIEN], allumees)
    return (variante("s129", regles()) + variante("s129-sans-regle", regles((R181,)))
            + variante("s129-contact", regles(), contact=True) + variante("s129-contact-sans-regle", regles((R181,)), contact=True))


def s130():
    def duel(nom, allumees, tacle, dribble, b6=(71.4, 0)):
        j = [lot.libre("A7", 70, 0, dribble=dribble), lot.libre("B6", *b6, tacle=tacle), lot.fige("B4", 74, 3), GARDIEN]
        return scene(nom, "A7", j, allumees)

    def dernier(nom, allumees):
        j = [lot.libre("A9", 80, 0, (5.6, 0)), lot.libre("B4", 78.6, 0, (7, 0)), lot.fige("B5", 70, 10), GARDIEN]
        return scene(nom, "A9", j, allumees)
    trois = (R182, R183, R184)
    total = 0
    for cas, tacle, dribble, b6 in (("faible", 40, 75, (71.4, 0)), ("fort", 70, 30, (71.4, 0)), ("fort-de-dos", 70, 30, (68.6, 0)), ("egaux", 50, 50, (71.4, 0))):
        suffixe = "" if cas == "faible" else "-" + cas
        total += duel("s130" + suffixe, regles(), tacle, dribble, b6) + duel("s130" + suffixe + "-sans-regle", regles(trois), tacle, dribble, b6)
    return total + dernier("s130-dernier", regles()) + dernier("s130-dernier-sans-regle", regles(trois))


def s131():
    """S131 : les scènes d'avant, rejouées avec le lot : la même situation, les dix règles du lot ajoutées à ses règles allumées."""
    total = 0
    for nom in ("s88", "s90", "s110", "s112", "s115", "s117"):
        o = json.load(open(os.path.join(lot.DOSSIER, nom + ".json"), encoding="utf-8"))
        o["nom"] = "s131-" + nom
        o["description"] = TEXTES["s131"] + " " + TEXTES["s131-" + nom + ":constat"] + SPEC
        o["regles_allumees"] = o["regles_allumees"] + [r for r in JEU_OUVERT if r not in o["regles_allumees"]]
        with open(os.path.join(lot.DOSSIER, "s131-" + nom + ".json"), "w", encoding="utf-8") as f:
            json.dump(o, f, ensure_ascii=False, indent=2)
            f.write("\n")
        print("écrit : jeu/donnees/situations/s131-%s.json" % nom)
        total += 1
    return total


if __name__ == "__main__":
    total = s122() + s123() + s124() + s125() + s127() + s128() + s129() + s130() + s131()
    print("%d situations écrites" % total)
