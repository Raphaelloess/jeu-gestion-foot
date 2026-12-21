#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Écrit les situations S118 à S121 du chantier 5, « contacts et duels » (R170 à R173), dans jeu/donnees/situations/.

Les scènes sont celles de la section 6 de specs/moteur-de-match/10-chantier-5-contacts-et-duels.md. Repère : A attaque
vers u = 105, positions en (u ; v) de A ; dans le journal, x = u − 52,5 et y = −v. Chantiers 1 à 4 allumés dans toutes
les scènes, plus les règles du chantier 5 que la scène nomme (une variante « sans-regle » n'en allume aucune de plus que
celles que la scène dit garder).

Les scènes aériennes (S118, S119, S121) posent le ballon en vol au pas 0, avec la clé « frappe_en_cours » : la passe est
celle du joueur nommé, déjà partie, et les réactions sont écoulées pour tous. Le passeur est posé loin, figé.

Ce que ce programme NE FAIT PAS : il ne calcule aucun nombre. Les textes des descriptions sont dans
textes_situations_s118_s121.json : le texte commun d'une scène vient de la spécification (nombres faits à la main), et
le « constat » de chaque variante est ce que le MOTEUR RÉEL donne (2026-12-21, tech-moteur-physique), relevé par
« ./simu situation NOM --graine 1 --sans-ouvrir » ; un écart avec la spécification est dit dans le constat et dans
jeu/LISEZMOI.md.

À lancer depuis n'importe où :  python3 specs/moteur-de-match/calculs/ecrire_situations_s118_s121.py
Ce qu'on doit voir : une ligne par fichier écrit, puis « 22 situations écrites ».
"""
import json
import os

import ecrire_situations_s110_s116 as lot

ICI = os.path.dirname(os.path.abspath(__file__))
SPEC = " (specs/moteur-de-match/10-chantier-5-contacts-et-duels.md, section 6)."
TEXTES = json.load(open(os.path.join(ICI, "textes_situations_s118_s121.json"), encoding="utf-8"))

R170, R171, R172, R173 = "tete_a_sa_portee", "premier_contact_dispute", "faute_sur_dribble", "faute_aerienne"
GARDIEN_A = lot.fige("A1", 1, 0)
GARDIEN_B = lot.fige("B1", 103, 0)


def texte(nom):
    return TEXTES[nom.split("-")[0]] + " " + TEXTES[nom + ":constat"] + SPEC


def ecrire(nom, objet):
    with open(os.path.join(lot.DOSSIER, nom + ".json"), "w", encoding="utf-8") as f:
        json.dump(objet, f, ensure_ascii=False, indent=2)
        f.write("\n")
    print("écrit : jeu/donnees/situations/%s.json" % nom)
    return 1


def base(nom, duree, possession, ballon, joueurs, regles, pastille):
    return {"version_format": 1, "format": "situation-de-test", "nom": nom, "moteur": "agents", "description": texte(nom),
            "equipes": {"A": {"equipe": "equipe-a", "tactique": "base-442"}, "B": {"equipe": "equipe-b", "tactique": "base-442"}},
            "terrain": {"longueur": 105, "largeur": 68}, "duree": duree, "possession": possession, "ballon": ballon,
            "joueurs": joueurs, "regles_allumees": lot.CHANTIERS_1_A_4 + list(regles), "deplacements": [],
            "affichage": {"pastille": {"equipe": pastille[0], "numero": int(pastille[1:])}, "hauteur_du_ballon": True}}


def aerienne(nom, regles, ballon, vitesse, hauteur, vz, passeur, vise, joueurs, tirages=None, duree=30):
    """Une scène aérienne : le ballon en vol au pas 0, la passe de « passeur » (posé, figé) vers « vise », réactions écoulées."""
    o = base(nom, duree, passeur[0],
             {"etat": "libre", "porteur": None, "position": list(ballon), "hauteur": hauteur, "vitesse": [vitesse[0], vitesse[1], vz], "remise": None},
             joueurs + [GARDIEN_A, GARDIEN_B], regles, vise)
    o["frappe_en_cours"] = {"passeur": {"equipe": passeur[0], "numero": int(passeur[1:])}, "vise": int(vise[1:])}
    if tirages is not None:
        o["tirages_du_premier_duel_aerien"] = {"u_physique": tirages[0], "u_arbitre": tirages[1], "z": tirages[2]}
    return ecrire(nom, o)


def s118():
    def scene(nom, regles, **attributs):
        j = [lot.fige("A6", 8, 0), lot.libre("A9", 39, 0, **attributs), lot.libre("B4", 45, 3.5, **attributs_de_b(attributs))]
        return aerienne(nom, regles, (30, 0), (10, 0), 6.0, 0, "A6", "A9", j)

    def attributs_de_b(attributs):
        # Le test exact (« portées ≥ 2,6 m pour tous ») grandit aussi B4 ; « grand » et « petit » ne changent que A9.
        return attributs if attributs.get("taille") == 200 else {}

    return (scene("s118", [R170]) + scene("s118-sans-regle", [])
            + scene("s118-grand", [R170], taille=195, detente=80) + scene("s118-petit", [R170], taille=165, detente=20)
            + scene("s118-tous-grands", [R170], taille=200, detente=100) + scene("s118-tous-grands-sans-regle", [], taille=200, detente=100))


def s119():
    def scene(nom, regles, b4=(36.3, 0.6), miroir=False):
        def m(u, v):
            return (105 - u, -v) if miroir else (u, v)
        att, dfn = ("B", "A") if miroir else ("A", "B")
        j = [lot.fige(att + "6", *m(8, 0)), lot.libre(att + "9", *m(34.8, 1.0)), lot.libre(dfn + "4", *m(*b4))]
        return aerienne(nom, regles, m(30, 0), (-12, 0) if miroir else (12, 0), 2.3, 1.0, att + "6", att + "9", j)
    return (scene("s119", [R170, R171]) + scene("s119-sans-regle", [R170])
            + scene("s119-trop-loin", [R170, R171], b4=(37.5, 1.8)) + scene("s119-trop-loin-sans-regle", [R170], b4=(37.5, 1.8))
            + scene("s119-miroir", [R170, R171], miroir=True))


def s120():
    def scene(nom, regles, tirages, a7=(70, 0), b6=(71.8, 0), b6_vitesse=None):
        porteur = lot.joueur("A7", "force", a7[0], a7[1])
        porteur["geste"] = {"nom": "DRIBBLER", "parametres": {"adversaire": 6}, "erreur": "imposee", "tirages": list(tirages)}
        o = base(nom, 30, "A", {"etat": "tenu", "porteur": {"equipe": "A", "numero": 7}, "position": None, "hauteur": 0, "vitesse": [0, 0, 0], "remise": None},
                 [porteur, GARDIEN_A, GARDIEN_B], regles, "A7")
        if b6_vitesse is None:
            o["joueurs"].insert(1, lot.fige("B6", *b6))
        else:
            # B6 porté par la situation : au pas du duel (le premier), il est en (71,8 ; 0) et court vers A7 à 3 m/s.
            j, d = lot.deplace("B6", b6[0], b6[1], b6_vitesse[0], b6_vitesse[1], 1)
            o["joueurs"].insert(1, j)
            o["deplacements"].append(d)
        return ecrire(nom, o)
    return (scene("s120", [R172], (0.05, 0.70)) + scene("s120-pas-de-faute", [R172], (0.50, 0.70)) + scene("s120-sans-regle", [], (0.05,))
            + scene("s120-de-dos", [R172], (0.20, 0.70), b6=(68.2, 0)) + scene("s120-de-face", [R172], (0.20, 0.70))
            + scene("s120-il-arrive", [R172], (0.10, 0.70), b6_vitesse=(-3, 0))
            + scene("s120-surface", [R172], (0.05, 0.70), a7=(90, 5), b6=(91.8, 5)))


def s121():
    def scene(nom, regles, tirages):
        j = [lot.fige("A6", 8, 0), lot.libre("A9", 39, 0.5), lot.libre("B4", 39, -0.5)]
        return aerienne(nom, regles, (30, 0), (10, 0), 6.0, 0, "A6", "A9", j, tirages)

    def dans_sa_surface(nom):
        j = [lot.fige("B6", 60, 0), lot.libre("A4", 12, 0.5), lot.libre("B9", 12, -0.5)]
        return aerienne(nom, [R170, R173], (30, 0), (-20, 0), 6.0, 0, "B6", "B9", j, (0.70, 0.05, None))

    return (scene("s121", [R170, R173], (0.30, 0.05, None)) + scene("s121-pas-de-faute", [R170, R173], (0.30, 0.50, None))
            + scene("s121-sans-regle", [R170], (0.30, None, None)) + dans_sa_surface("s121-dans-sa-surface"))


if __name__ == "__main__":
    print("%d situations écrites" % (s118() + s119() + s120() + s121()))
