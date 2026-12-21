#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Écrit les situations S110 à S116 du lot « valeur de la possession » (R164 à R169) dans jeu/donnees/situations/.

Les scènes sont celles de la section 6 de specs/moteur-de-match/09-lot-valeur-de-la-possession.md. Repère : A attaque vers
u = 105, positions en (u ; v) de A ; dans le journal, x = u − 52,5 et y = −v. Chantiers 1 à 4 et corrections du
diagnostic (sans R161) allumés dans toutes les scènes, plus les règles du lot que la scène nomme.

Ce que ce programme NE FAIT PAS : il ne calcule aucun nombre. La spécification n'a pas de programme de calcul (ses
nombres sont faits à la main) ; ceux des descriptions sont ceux que le MOTEUR RÉEL donne (2026-12-21, tech-moteur-ia),
relevés par « ./simu situation NOM --graine 1 --notes-du-porteur --sans-ouvrir » ; un écart avec la spécification est dit
dans la description et dans jeu/LISEZMOI.md.

Dans le moteur, le porteur décide au pas 2 sur la photo du pas 1. Un défenseur ne peut être « désigné » que s'il décide
lui-même (statut « libre ») : il a alors déjà joué un pas quand le porteur décide. Les positions de départ de S112 et de
S113 sont donc écrites un pas plus tôt que celles de la spécification, quand il le faut (la description le dit).

À lancer depuis n'importe où :  python3 specs/moteur-de-match/calculs/ecrire_situations_s110_s116.py
Ce qu'on doit voir : une ligne par fichier écrit, puis le nombre de situations écrites.
"""
import json
import os

ICI = os.path.dirname(os.path.abspath(__file__))
DOSSIER = os.path.normpath(os.path.join(ICI, "..", "..", "..", "jeu", "donnees", "situations"))

SPEC = " (specs/moteur-de-match/09-lot-valeur-de-la-possession.md, section 6)."

# Ce que les quatre options de match allument (chantiers 1 à 4, et les lots 1 et 2 avec --avec-defense-collective).
CHANTIERS_1_A_4 = ["ombre_de_couverture", "repartition_des_lignes", "lignes_deja_fermees",
                   "sortie_couverte", "angle_de_sortie", "couvreur_au_point", "partage_de_la_ligne", "profondeur_de_sortie", "approche_freinee",
                   "resserrement_de_la_ligne",
                   "pression_sur_la_passe", "declencheurs_de_pression", "sortant_engage", "marge_de_maintien", "fuite_seule",
                   "dispersion_du_tir", "pied_du_tir", "chance_du_tir_unique", "choix_de_la_visee", "arret_du_gardien", "gardien_bissectrice",
                   "gardien_monte", "gardien_sort_ou_tient", "gardien_attributs_de_course",
                   "unite_de_but", "lieu_lit_la_defense", "course_libre", "perte_lue", "attente_du_demarquage", "dribble_comme_le_duel",
                   "centre_aile_libre", "conduite_le_long_de_l_aile", "sans_tir_de_repli",
                   "menace_sans_ballon", "bloc_qui_glisse", "ligne_qui_recule", "engagement_couvert", "couvreur_premier_arrive", "resserrement_en_zone",
                   "corps_qui_bloque", "defense_projetee", "gardien_entre_ses_poteaux"]
# Ce que --avec-corrections-du-diagnostic allume (R161, la sortie gardée, est hors du groupe).
CORRECTIONS = ["portee_du_gardien_estimee", "frappe_qui_monte", "fermeture_du_porteur_libre", "gardien_qui_anticipe", "gardien_ferme_l_angle"]
AVANT = CHANTIERS_1_A_4 + CORRECTIONS
# Les six règles du lot, dans l'ordre (R164 à R169).
R164, R165, R166, R167, R168, R169 = ("possession_a_plusieurs_coups", "meme_tir_partout", "conduite_comme_le_duel", "attente_comme_le_duel",
                                      "tir_consomme_la_possession", "attente_sans_le_meme_tir")
LOT = [R164, R165, R166, R167, R168, R169]


def regles(sauf=()):
    return AVANT + [r for r in LOT if r not in sauf]


def joueur(nom, statut, u, v, vitesse=(0, 0), **attributs):
    return {"equipe": nom[0], "numero": int(nom[1:]), "statut": statut, "position": [u, v], "poste": None, "vitesse": list(vitesse),
            "cible": None, "allure": None, "geste": None, "attributs": attributs}


def fige(nom, u, v, **attributs):
    return joueur(nom, "fige", u, v, **attributs)


def libre(nom, u, v, vitesse=(0, 0), **attributs):
    return joueur(nom, "libre", u, v, vitesse, **attributs)


def deplace(nom, u, v, vu, vv, pas, **attributs):
    """Un joueur porté par la situation : à la photo du pas 1 il est en (u ; v), à la vitesse (vu ; vv) m/s, pendant « pas » pas."""
    depart = [round(u - 0.1 * vu, 5), round(v - 0.1 * vv, 5)]
    arrivee = [round(depart[0] + 0.1 * vu * pas, 5), round(depart[1] + 0.1 * vv * pas, 5)]
    j = joueur(nom, "deplace", depart[0], depart[1], **attributs)
    return j, {"qui": {"equipe": nom[0], "numero": int(nom[1:])}, "du_pas": 0, "au_pas": pas, "depart": depart, "arrivee": arrivee}


GARDIEN = fige("B1", 103, 0)


def situation(nom, description, duree, porteur, joueurs, allumees):
    poses, deplacements = [], []
    for j in joueurs:
        if isinstance(j, tuple):
            poses.append(j[0])
            deplacements.append(j[1])
        else:
            poses.append(j)
    o = {"version_format": 1, "format": "situation-de-test", "nom": nom, "moteur": "agents", "description": description + SPEC,
         "equipes": {"A": {"equipe": "equipe-a", "tactique": "base-442"}, "B": {"equipe": "equipe-b", "tactique": "base-442"}},
         "terrain": {"longueur": 105, "largeur": 68}, "duree": duree, "possession": "A",
         "ballon": {"etat": "tenu", "porteur": {"equipe": "A", "numero": porteur}, "position": None, "hauteur": 0, "vitesse": [0, 0, 0], "remise": None},
         "joueurs": poses, "regles_allumees": list(allumees), "deplacements": deplacements,
         "affichage": {"pastille": {"equipe": "A", "numero": porteur}, "hauteur_du_ballon": True}}
    with open(os.path.join(DOSSIER, nom + ".json"), "w", encoding="utf-8") as f:
        json.dump(o, f, ensure_ascii=False, indent=2)
        f.write("\n")
    print("écrit : jeu/donnees/situations/%s.json" % nom)
    return 1


TEXTES = json.load(open(os.path.join(ICI, "textes_situations_s110_s116.json"), encoding="utf-8"))


def texte(nom):
    """La description d'une scène : son texte commun, puis ce que le moteur y montre (relevé le jour du code)."""
    base = nom.split("-")[0]
    return TEXTES[base] + " " + TEXTES[nom + ":constat"]


def s110():
    def scene(nom, allumees, b7=(88.7, -3.9)):
        j = [libre("A10", 86, 6), fige("B3", 91.7, 7.6), fige("B4", 89, 5.05), fige("B5", 90, 1), fige("A9", 96, 2), fige("B6", 95, 2.5),
             fige("A11", 96, -6), fige("B2", 95, -5.5), fige("A6", 76, 2), fige("A7", 92, -16), fige("B7", b7[0], b7[1]), GARDIEN]
        return situation(nom, texte(nom), 30, 10, j, allumees)
    return (scene("s110", regles(sauf=[R166, R167])) + scene("s110-sans-suite", regles(sauf=[R164, R166, R167]))
            + scene("s110-aile-fermee", regles(sauf=[R166, R167]), b7=(92, -13.5)))


def s111():
    n = 0
    # S88 (ressortir vers A4) : B8, le seul adversaire qui bouge, part de (63,1 ; 0) à 3 m/s vers A6.
    j88 = [libre("A6", 60, 0), libre("B8", 63.1, 0, (-3, 0)), fige("B7", 64, 5), fige("B9", 64, -5), fige("A9", 72, 0), fige("B5", 71, 0),
           fige("A10", 70, 10), fige("B6", 68.5, 9), fige("A4", 52, -4), fige("B1", 96.66, 0)]
    n += situation("s111-ressortir", texte("s111-ressortir"), 30, 6, j88, regles())
    # S90 (attendre le démarquage) : A9 court à 6 m/s vers la droite de l'attaque.
    j90 = [libre("A10", 75, 5), deplace("A9", 83, -1.4, 0, -6, 14), fige("B5", 82.60, -6.31), fige("B3", 90, -8), fige("B4", 90, 4), GARDIEN]
    n += situation("s111-attendre", texte("s111-attendre"), 30, 10, j90, regles())
    return n


def s112():
    def scene(nom, allumees, b6_vitesse=0.0, couvreur=("B4", 80, 3), dribble=None):
        attributs = {} if dribble is None else {"dribble": dribble}
        j = [libre("A7", 70, 0, **attributs), libre("B6", 78, 0, (-b6_vitesse, 0)), fige(*couvreur), GARDIEN]
        return situation(nom, texte(nom), 30, 7, j, allumees)
    seule = AVANT + [R166]
    return (scene("s112", seule) + scene("s112-il-arrive", seule, b6_vitesse=3.0) + scene("s112-pas-couvert", seule, couvreur=("B3", 95, 15))
            + scene("s112-dribbleur", seule, dribble=70) + scene("s112-sans-regle", AVANT))


def s113():
    def scene(nom, allumees, autre=None):
        j = [libre("A8", 80, 0), libre("B6", 83, 0, (-3, 0))] + ([fige(*autre)] if autre else []) + [GARDIEN]
        return situation(nom, texte(nom), 30, 8, j, allumees)
    seule = AVANT + [R167]
    return scene("s113", seule) + scene("s113-pas-couvert", seule, autre=("B4", 95, 10)) + scene("s113-sans-regle", AVANT)


def s114():
    # Le porteur à 16 m dans l'axe, seul devant le gardien : la note de son tir se lit dans les notes du porteur.
    def scene(nom, allumees):
        return situation(nom, texte(nom), 30, 10, [libre("A10", 89, 0), GARDIEN], allumees)
    return scene("s114", AVANT + [R168]) + scene("s114-sans-regle", AVANT)


def s115():
    def scene(nom, allumees, mur=True):
        j = [libre("A10", 89, 0)] + ([fige("B4", 93, -1), fige("B5", 93, 1.5)] if mur else []) + [fige("A9", 93, 9), fige("B3", 98, 8), GARDIEN]
        return situation(nom, texte(nom), 30, 10, j, allumees)
    return scene("s115", regles()) + scene("s115-sans-mur", regles(), mur=False) + scene("s115-sans-regle", regles(sauf=[R169]))


def s116():
    # La photo de S83 : A10 seul en (89 ; 0), le gardien B1 en (103 ; 0) ; ici A10 décide (il n'a pas de tir imposé).
    def scene(nom, allumees):
        return situation(nom, texte(nom), 30, 10, [libre("A10", 89, 0), libre("B1", 103, 0)], allumees)
    return scene("s116", AVANT + [R165]) + scene("s116-sans-regle", AVANT)


if __name__ == "__main__":
    total = s110() + s111() + s112() + s113() + s114() + s115() + s116()
    print("%d situations écrites" % total)
