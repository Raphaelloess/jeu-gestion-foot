#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Écrit les situations S153 à S161 du lot 15 « coups de pied arrêtés et cartons » (R202 à R211) dans jeu/donnees/situations/.

Les scènes sont celles de la section 6 de specs/moteur-de-match/15-lot-coups-de-pied-arretes-et-cartons.md. A attaque vers
u = 105 : le but de B est en u = 105, positions (u ; v). Dans le journal, x = u − 52,5 et y = −v. Toutes les règles des
lots précédents sont allumées (jusqu'au lot 14 ; le coefficient du lot 14b n'a pas de nom de règle pour une situation : il
vaut 1 ici), plus les dix règles du lot (R202 à R211, R206 étant « tete_au_but »), sauf mention contraire de la scène. Une
variante « sans-regle » éteint la règle (ou les règles) que la scène montre, et rien d'autre. Tout à 50, crans 3.

S162 (« les scènes d'avant tiennent ») n'a pas de fichier : c'est un test (TestsDuLot15, « S162 ») qui rejoue les scènes
nommées avec les règles du lot ajoutées et compare les empreintes. Les nombres de S153 (arrêt du penalty selon le côté) et
de S158 (hauteur au mur selon la vitesse) sont des tests directs du modèle du tir (TestsDuLot15), comme S150 au lot 14.

Ce que ce programme NE FAIT PAS : il ne calcule aucun nombre. Les textes des descriptions sont dans
textes_situations_s153_s162.json : le texte commun d'une scène, et le « constat » de chaque variante, qui est ce que le
MOTEUR RÉEL donne (2026-12-23, tech-moteur-ia), relevé par « ./simu situation NOM --graine 1 --sans-ouvrir » puis lu dans
le journal de la situation ; un écart avec la spécification est dit dans le constat et dans jeu/LISEZMOI.md. Quand une
scène ne montrait pas son constat, ce sont ses POSITIONS qui ont été changées, jamais une valeur de réglage.

À lancer depuis n'importe où :  python3 specs/moteur-de-match/calculs/ecrire_situations_s153_s162.py
Ce qu'on doit voir : une ligne par fichier écrit, puis le nombre de situations écrites.
"""
import json
import os

import ecrire_situations_s110_s116 as lot
import ecrire_situations_s147_s152 as lot_14

ICI = os.path.dirname(os.path.abspath(__file__))
SPEC = " (specs/moteur-de-match/15-lot-coups-de-pied-arretes-et-cartons.md, section 6)."
TEXTES = json.load(open(os.path.join(ICI, "textes_situations_s153_s162.json"), encoding="utf-8"))

(R202, R203, R204, R205, R206, R207, R208, R209, R210, R211) = (
    "penalty", "corner", "arret_repousse", "placement_sur_corner", "tete_au_but", "coup_franc_direct", "mur",
    "coup_franc_dans_la_surface", "cartons", "exclusion")
LOT_15 = [R202, R203, R204, R205, R206, R207, R208, R209, R210, R211]
# Tout ce qui est allumé avant le lot : chantiers 1 à 5, corrections, valeur de la possession, duel prévu, jeu ouvert, lots 12 à 14.
AVANT = lot_14.AVANT + lot_14.LOT_14


def regles(sans=()):
    return [r for r in AVANT + LOT_15 if r not in sans]


def texte(nom):
    return TEXTES[nom.split("-")[0]] + " " + TEXTES[nom + ":constat"] + SPEC


def poste(nom, u, v, **attributs):
    """Un joueur libre, « posté en (u ; v) » : il y est au départ, et sa place de photo (R21) est ce point."""
    j = lot.libre(nom, u, v, **attributs)
    j["poste"] = [u, v]
    return j


def fautif(nom, u, v, victime):
    """Un défenseur dont le tacle est imposé au pas 1, avec faute (tirage de la faute à 0 : elle est sifflée quelle que soit sa chance) ; il décide lui-même ensuite."""
    j = lot.joueur(nom, "force", u, v)
    j["geste"] = {"nom": "TACLER", "parametres": {"adversaire": int(victime[1:]), "agressivite": 5}, "erreur": "imposee", "tirages": [0.0, 0.5]}
    return j


def frappeur(nom, u, v, geste, **parametres):
    """Un joueur dont le geste est imposé au pas 1, sans erreur ; figé ensuite."""
    j = lot.joueur(nom, "force_puis_fige", u, v)
    j["geste"] = {"nom": geste, "parametres": parametres, "erreur": "sans_erreur", "tirages": None}
    return j


# Les vingt-deux joueurs, A installé dans le camp de B : la place de chacun au départ (libres, ils jouent ensuite leur rôle).
ONZE = {"A1": (20, 0), "A2": (55, -20), "A3": (55, 20), "A4": (50, -7), "A5": (50, 7), "A6": (72, -18), "A7": (72, 18),
        "A8": (70, -5), "A10": (70, 5), "A9": (88, -4), "A11": (88, 6),
        "B1": (104, 0), "B2": (92, 20), "B3": (92, -20), "B4": (94, 7), "B5": (94, -7), "B6": (84, 18), "B7": (84, -18),
        "B8": (86, 5), "B10": (86, -5), "B9": (70, 0), "B11": (72, 10)}


def tous(*autres, places=None, attributs=None):
    """Les vingt-deux, libres, sauf ceux que la scène écrit elle-même (« autres ») ; « places » déplace certains d'entre eux."""
    ecrits = {(j["equipe"], j["numero"]) for j in autres}
    places = {**ONZE, **(places or {})}
    reste = [lot.libre(nom, *places[nom], **((attributs or {}).get(nom, {}))) for nom in ONZE if (nom[0], int(nom[1:])) not in ecrits]
    return list(autres) + reste


def scene(nom, joueurs, allumees, duree, porteur=None, ballon=None, remise=None, frappe=None, vise=None, avertis=None, pastille="A9"):
    """Écrit une scène : ballon tenu par « porteur », ou libre (« ballon » = (u, v, vu, vv)), ou mort avec une remise."""
    if porteur is not None:
        b = {"etat": "tenu", "porteur": {"equipe": porteur[0], "numero": int(porteur[1:])}, "position": None, "hauteur": 0, "vitesse": [0, 0, 0], "remise": None}
    elif remise is not None:
        b = {"etat": "mort", "porteur": None, "position": list(remise[1]), "hauteur": 0, "vitesse": [0, 0, 0], "remise": {"sorte": remise[0], "equipe": "A"}}
    else:
        u, v, vu, vv = ballon[:4]
        hauteur, vz = ballon[4:] if len(ballon) == 6 else (0, 0)
        b = {"etat": "libre", "porteur": None, "position": [u, v], "hauteur": hauteur, "vitesse": [vu, vv, vz], "remise": None}
    o = {"version_format": 1, "format": "situation-de-test", "nom": nom, "moteur": "agents", "description": texte(nom),
         "equipes": {"A": {"equipe": "equipe-a", "tactique": "base-442"}, "B": {"equipe": "equipe-b", "tactique": "base-442"}},
         "terrain": {"longueur": 105, "largeur": 68}, "duree": duree, "possession": (porteur or frappe or "A")[0],
         "ballon": b, "joueurs": joueurs, "regles_allumees": list(allumees), "deplacements": [],
         "affichage": {"pastille": {"equipe": pastille[0], "numero": int(pastille[1:])}, "hauteur_du_ballon": True}}
    if frappe is not None:
        o["frappe_en_cours"] = {"passeur": {"equipe": frappe[0], "numero": int(frappe[1:])}, "vise": vise}
    if avertis:
        o["avertis_au_depart"] = [{"equipe": a[0], "numero": int(a[1:])} for a in avertis]
    with open(os.path.join(lot.DOSSIER, nom + ".json"), "w", encoding="utf-8") as f:
        json.dump(o, f, ensure_ascii=False, indent=2)
        f.write("\n")
    print("écrit : jeu/donnees/situations/%s.json" % nom)
    return 1


def s153():
    def variante(nom, allumees, faute=(94, 5)):
        u, v = faute
        j = tous(lot.libre("A10", u, v), fautif("B4", u + 1, v, "A10"), attributs={"A9": {"tir": 70}})
        return scene(nom, j, allumees, 200, porteur="A10")
    return (variante("s153", regles()) + variante("s153-sans-regle", regles((R202,)))
            + variante("s153-limite", regles(), faute=(88.5, 20.16)) + variante("s153-dehors", regles(), faute=(88.4, 0)))


def s154():
    def variante(nom, allumees, toucheur="B4", v=12):
        j = [lot.libre("B4", 95, v), lot.libre("A9", 90, 0), lot.libre("B1", 104, 0), lot.libre("A7", 80, 20), lot.libre("B6", 85, 10),
             lot.libre("A8", 75, -10), lot.libre("B5", 96, -8)]
        return scene(nom, j, allumees, 200, ballon=(102, v, 8, 0), frappe=toucheur, pastille="A7")
    return (variante("s154", regles()) + variante("s154-sans-regle", regles((R203,))) + variante("s154-attaquant", regles(), toucheur="A9")
            + variante("s154-gardien", regles(), toucheur="B1") + variante("s154-personne", regles(), toucheur=None)
            + variante("s154-autre-cote", regles(), v=-12))


def s155():
    def variante(nom, allumees, ecart):
        j = [frappeur("A10", 87, 0, "TIRER", vise_but=[-ecart, 1.22], vitesse=23), poste("B1", 104, 0), poste("A9", 98, 8),
             lot.fige("B4", 80, 20), lot.fige("A8", 70, -10)]
        return scene(nom, j, allumees, 80, porteur="A10")
    return (variante("s155", regles(), 0.5) + variante("s155-repousse", regles(), 2.44) + variante("s155-repousse-sans-regle", regles((R204,)), 2.44)
            + variante("s155-revient", regles(), 1.3))


def s156():
    def variante(nom, allumees, fige=None, duree=150):
        autres = [lot.fige(fige, 40, 0)] if fige else []
        return scene(nom, tous(*autres), allumees, duree, remise=("corner", (105, 34)))
    return (variante("s156", regles()) + variante("s156-sans-regle", regles((R205,))) + variante("s156-presse", regles(), fige="A9", duree=360))


def s157():
    def variante(nom, allumees, vers=(96, 1), tete="A9", autre="B4", cote=1, autres=()):
        # La mise en scène de S118, ramenée devant le but de B : un ballon en vol (passe lobée de A7, déjà partie), à 6 m de
        # haut, 10 m/s vers le but, qui redescend à hauteur de tête (2,03 m) au point « vers », 9 m plus loin. « tete » l'y
        # attend ; « autre », parti à 6 m de là, est envoyé au point de chute : le ballon est disputé, il se joue de la tête,
        # sans duel (un receveur que personne ne dispute le contrôle au pied : R57, R108).
        u, v = vers
        j = [lot.fige("A7", 60, 20), lot.libre(tete, u, v), lot.libre(autre, u + 6 * cote, v + 3.5), lot.libre("B1", 104, 0),
             lot.fige("B5", 101, -15)] + list(autres)
        return scene(nom, j, allumees, 60, ballon=(u - 9, v, 10, 0, 6.0, 0.0), frappe="A7", vise=9 if tete == "A9" else None)
    return (variante("s157", regles()) + variante("s157-sans-regle", regles((R206,)))
            + variante("s157-loin", regles(), vers=(80, 0), autres=[poste("A10", 88, -6)])
            + variante("s157-sa-surface", regles(), tete="B4", autre="A9", cote=-1))


def s158():
    # « Seul » : la scène de la spécification, où le tireur n'a aucun partenaire devant lui (ils sont figés dans leur camp) :
    # le tir direct est alors sa meilleure note. « partenaires » : les vingt-deux ; les cinq attaquants que R209 place dans
    # la surface y valent plus que le tir (constat du moteur, dit dans la description et au LISEZMOI).
    SEUL = {"A2": (30, -20), "A3": (30, 20), "A4": (25, -7), "A5": (25, 7), "A6": (40, -18), "A7": (40, 18), "A9": (38, -4), "A11": (38, 6)}

    def variante(nom, allumees, u=83, faute=True, seul=True):
        if seul:
            # R209 éteinte dans ces variantes : elle appellerait cinq attaquants dans la surface, et la scène n'en a pas de libre.
            allumees = [r for r in allumees if r != R209]
            fixes = [lot.fige(n, *place) for n, place in SEUL.items()]
            autres = [lot.libre("A10", u - 13, 5, tir=70), lot.libre("A1", 20, 0)] + fixes + [lot.libre(n, *ONZE[n]) for n in ONZE if n[0] == "B" and n != "B6"]
            if faute:
                return scene(nom, [lot.libre("A8", u, 0), fautif("B6", u + 1, 0, "A8")] + autres, allumees, 250, porteur="A8", pastille="A10")
            return scene(nom, [lot.libre("A8", u, 0), lot.libre("B6", u + 1, 10)] + autres, allumees, 250, remise=("coup_franc", (u, 0)), pastille="A10")
        j = tous(lot.libre("A8", u, 0), fautif("B6", u + 1, 0, "A8"), attributs={"A10": {"tir": 70}})
        return scene(nom, j, allumees, 250, porteur="A8", pastille="A10")
    return (variante("s158", regles()) + variante("s158-sans-regle", regles((R207, R208))) + variante("s158-sans-mur", regles((R208,)))
            + variante("s158-loin", regles(), u=65) + variante("s158-hors-jeu", regles(), faute=False)
            + variante("s158-partenaires", regles(), seul=False))


def s159():
    def variante(nom, allumees, hors_jeu=False):
        autres = [lot.libre("A8", 70, 20), fautif("B6", 71, 20, "A8")]
        if hors_jeu:
            autres.append(lot.fige("A11", 101, -5))
        return scene(nom, tous(*autres), allumees, 340, porteur="A8")
    return variante("s159", regles()) + variante("s159-sans-regle", regles((R209,))) + variante("s159-hors-jeu", regles(), hors_jeu=True)


def s160():
    def variante(nom, allumees, faute, cote, derriere=(), avertis=None):
        u, v = faute
        j = [lot.libre("A10", u, v), fautif("B4", u + cote, v, "A10"), lot.libre("B1", 104, 0), lot.libre("A9", u - 12, -10)]
        j += [poste(nom_b, *place) for nom_b, place in derriere]
        return scene(nom, j, allumees, 150, porteur="A10", avertis=avertis, pastille="B4")
    quatre = (("B2", (70, 15)), ("B3", (70, -15)), ("B5", (72, 5)), ("B6", (72, -5)))
    deux = (("B2", (92, 5)), ("B3", (92, -5)))
    return (variante("s160", regles(), (85, 0), 1) + variante("s160-sans-regle", regles((R210,)), (85, 0), 1)
            + variante("s160-surface", regles(), (92, 0), 1)
            + variante("s160-de-dos", regles(), (50, 0), -1, quatre)
            + variante("s160-prometteuse", regles(), (80, 10), 1, deux)
            + variante("s160-rien", regles(), (50, 0), 1, quatre)
            + variante("s160-deuxieme", regles(), (50, 0), -1, quatre, avertis=["B4"]))


def s161():
    def variante(nom, allumees):
        # Tous les autres défenseurs de B sont plus haut que la faute : B4 est le dernier défenseur, il n'y a que le gardien derrière lui.
        places = {"B2": (78, 20), "B3": (78, -20), "B5": (76, -7), "B6": (74, 18), "B7": (74, -18), "B8": (76, 5), "B10": (72, -5),
                  "A9": (80, -8), "A11": (78, 10)}
        j = tous(lot.libre("A10", 85, 0), fautif("B4", 86, 0, "A10"), places=places)
        return scene(nom, j, allumees, 400, porteur="A10", pastille="B4")
    return variante("s161", regles()) + variante("s161-sans-regle", regles((R211,)))


if __name__ == "__main__":
    total = s153() + s154() + s155() + s156() + s157() + s158() + s159() + s160() + s161()
    print("%d situations écrites" % total)
