#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Écrit les situations S95 à S102 du chantier 4 (R149 à R157, la défense collective) dans jeu/donnees/situations/.

Les scènes sont celles de la section 6 de specs/moteur-de-match/07-chantier-4-defense-collective.md, aux positions du
programme defense_collective.py (qui fait foi pour les nombres). Repère : celui de A, qui défend le but en u = 0.
S100 (R156) se lit dans les notes du porteur (la défense projetée ne se voit pas dans une trame) :
  cd jeu && ./simu situation s100 --graine 1 --notes-du-porteur --sans-ouvrir

À lancer depuis n'importe où :  python3 specs/moteur-de-match/calculs/ecrire_situations_s95_s102.py
Ce qu'on doit voir : une ligne par fichier écrit, puis « 30 situations écrites ».
"""
import json
import os

ICI = os.path.dirname(os.path.abspath(__file__))
DOSSIER = os.path.normpath(os.path.join(ICI, "..", "..", "..", "jeu", "donnees", "situations"))


def joueur(equipe, numero, statut, position=None, poste=None, vitesse=(0, 0), geste=None):
    return {"equipe": equipe, "numero": numero, "statut": statut, "position": None if position is None else list(position),
            "poste": None if poste is None else list(poste), "vitesse": list(vitesse), "cible": None, "allure": None,
            "geste": geste, "attributs": {}}


def libre(numero, place, depart=None, vitesse=(0, 0)):
    """Un joueur de A qui décide : sa place de poste, et sa position de départ (la même, sauf mention)."""
    return joueur("A", numero, "libre", depart or place, place, vitesse)


def situation(nom, description, porteur, joueurs, duree, allumees, ligne=None, deplacements=(), elimines=(), tactique_a="base-442",
              pastille=("A", 3), possession="B"):
    o = {"version_format": 1, "format": "situation-de-test", "nom": nom, "moteur": "agents", "description": description,
         "equipes": {"A": {"equipe": "equipe-a", "tactique": tactique_a}, "B": {"equipe": "equipe-b", "tactique": "base-442"}},
         "terrain": {"longueur": 105, "largeur": 68}, "duree": duree, "possession": possession,
         "ballon": {"etat": "tenu", "porteur": {"equipe": possession, "numero": porteur}, "position": None, "hauteur": 0, "vitesse": [0, 0, 0], "remise": None},
         "joueurs": joueurs}
    if ligne:
        o["lignes_defensives"] = {"A": {"membres": list(ligne[0]), "meneur": ligne[1]}}
    if allumees:
        o["regles_allumees"] = list(allumees)
    if elimines:
        o["elimines_au_depart"] = [{"joueur": {"equipe": "A", "numero": n}, "jusqu_au_pas": fin, "battu_par": par} for n, fin, par in elimines]
    o["deplacements"] = [{"qui": {"equipe": e, "numero": n}, "du_pas": du, "au_pas": au, "depart": list(a), "arrivee": list(b)}
                         for e, n, du, au, a, b in deplacements]
    o["affichage"] = {"pastille": {"equipe": pastille[0], "numero": pastille[1]}, "hauteur_du_ballon": False}
    chemin = os.path.join(DOSSIER, nom + ".json")
    with open(chemin, "w", encoding="utf-8") as f:
        json.dump(o, f, ensure_ascii=False, indent=2)
        f.write("\n")
    print("écrit : jeu/donnees/situations/%s.json" % nom)
    return 1


GARDIEN = joueur("A", 1, "fige", (1, 0))


def s95():
    n = 0
    for nom, regles, presse, texte in (
            ("s95", ["ligne_qui_recule"], False, "Ce qu'on voit : la ligne A2 à A5 recule devant B9, que personne ne presse : sa cible en u vaut min(30 ; max(u de B9 − 8 ; 16,5)) ; elle est entre B9 et le but à chaque pas jusqu'à l'entrée dans la zone (pas 31)."),
            ("s95-sans-regle", [], False, "Variante « sans-regle » (R151 éteinte) : la ligne reste en u = 30 ; B9 la traverse entre A3 et A4 au pas 22 ; elle ne descend qu'en zone, derrière lui."),
            ("s95-presse", ["ligne_qui_recule"], True, "Variante « presse » : A7 suit B9 à 2 m, de dos. B9 n'est jamais libre. Avec la proposition P4 (appliquée, à valider), la ligne ne garde pas 8 m d'avance : elle descend avec lui, à sa hauteur (min(30 ; max(u de B9 ; 16,5))).")):
        j = [GARDIEN] + [libre(k, p) for k, p in ((2, (30, 20)), (3, (30, 7)), (4, (30, -7)), (5, (30, -20)))]
        j += [joueur("A", k, "fige", p) for k, p in ((6, (60, 20)), (8, (60, -7)), (9, (60, -20)))]
        dep = [("B", 9, 1, 53, (40, 0), (14, 0))]
        if presse:
            j.append(joueur("A", 7, "deplace", (42, 1)))
            dep.append(("A", 7, 1, 53, (42, 1), (16, 1)))
        else:
            j.append(joueur("A", 7, "fige", (60, 7)))
        j.append(joueur("B", 9, "deplace", (40, 0)))
        n += situation(nom, "S95 « la ligne recule devant le porteur libre » (R151 ; l'autre bouge). B9 conduit de (40 ; 0) à (14 ; 0) à 5 m/s. Ligne A2 à A5 en u = 30, meneur A3 ; effort_pressing au cran 1 (personne ne sort hors zone). " + texte,
                       9, j, 60, regles, ligne=((2, 3, 4, 5), 3), deplacements=dep, tactique_a="base-442-pressing-1")
    return n


def s96():
    n = 0
    base = "S96 « couvert, il engage » (R152). "
    for nom, regles, variante, texte in (
            ("s96", ["engagement_couvert"], "base", "B9 porteur figé en (20 ; 0). A4 désigné, A3 le couvre à 6 m. Ce qu'on voit : A4 vise (18,5 ; 0), motif « engagement », et tacle dès qu'il est à 1,5 m (R80)."),
            ("s96-sans-regle", [], "base", "Variante « sans-regle » : A4 reste en (18 ; 0), à 2 m, motif « cadrage » : aucun tacle en 30 pas."),
            ("s96-seul", ["engagement_couvert"], "seul", "Variante « seul » : pas de A3 ; A2 figé en (10 ; −25), plus près du but mais à 26,9 m. A4 n'est ni couvert ni dernier : il reste en (18 ; 0) et retarde."),
            ("s96-dernier", ["engagement_couvert"], "dernier", "Variante « dernier » : A4 est le dernier défenseur : il engage."),
            ("s96-il-conduit", ["engagement_couvert"], "il-conduit", "Variante « il-conduit » : B9 avance depuis (22 ; 0) vers le but à 1 m/s. Avec R152, A4 vise 1,5 m devant lui et tacle ; sans elle, il l'escorte à 1,9 m sans pouvoir tacler."),
            ("s96-il-conduit-vite", ["engagement_couvert"], "il-conduit-vite", "Variante « il-conduit-vite » : la même à 3 m/s. A4 tacle avec ou sans R152 (une cible qui fuit le fait freiner : il se retrouve à 1,2 m).")):
        j, dep, duree = [GARDIEN], [], 30
        if variante in ("base",):
            j += [libre(3, (14, 0)), libre(4, (17, 0)), joueur("B", 9, "fige", (20, 0))]
        elif variante == "seul":
            j += [joueur("A", 2, "fige", (10, -25)), libre(4, (17, 0)), joueur("B", 9, "fige", (20, 0))]
        elif variante == "dernier":
            j += [libre(4, (17, 0)), joueur("B", 9, "fige", (20, 0))]
        else:
            vite = variante == "il-conduit-vite"
            v = (-3, 0) if vite else (-1, 0)
            j += [libre(3, (16, 0), vitesse=v), libre(4, (20, 0), vitesse=v), joueur("B", 9, "deplace", (22, 0))]
            # Le déplacement doit finir dans la durée : 39 pas de 0,3 m (11,7 m) ou 59 pas de 0,1 m (5,9 m), à la vitesse de la spécification.
            dep = [("B", 9, 1, 40, (22, 0), (10.3, 0))] if vite else [("B", 9, 1, 60, (22, 0), (16.1, 0))]
            duree = 40 if vite else 60
        n += situation(nom, base + texte, 9, j, duree, regles, deplacements=dep, pastille=("A", 4))
    return n


def s97():
    n = 0
    for nom, regles, repart, texte in (
            ("s97", ["couvreur_premier_arrive", "resserrement_en_zone"], False, "Ce qu'on voit : A3 sort ; A2, le premier arrivé, couvre en K = (16 ; 0) ; A5 ferme ; A6, seul membre de la ligne sans rôle, se resserre à v = −10, motif « resserrement »."),
            ("s97-sans-regle", [], False, "Variante « sans-regle » : c'est A5 qui couvre (sa place visée est la plus proche de K) alors qu'il est à 10,4 m ; A6 reste à v = −17,88."),
            ("s97-il-repart", ["couvreur_premier_arrive", "resserrement_en_zone"], True, "Variante « il-repart » : B9 conduit de (22 ; 0) à (13,3 ; 0) à 3 m/s ; K suit le ballon ; on regarde qui couvre à chaque pas.")):
        j = [GARDIEN, libre(2, (14, -6)), libre(3, (16, 2)), joueur("A", 4, "libre", (20.5, 0.5), (20.5, 0.5)), libre(5, (15, 3), depart=(26, 3)), libre(6, (14, -20))]
        j.append(joueur("B", 9, "deplace" if repart else "fige", (22, 0)))
        # 29 pas de 0,3 m (8,7 m) : le déplacement doit finir dans la durée de 30 pas.
        dep = [("B", 9, 1, 30, (22, 0), (13.3, 0))] if repart else []
        n += situation(nom, "S97 « le battu, le relais, la ligne s'adapte » (R153, R154). B9 porteur en (22 ; 0). A4 éliminé toute la scène. Ligne A3, A2, A6, meneur A2. A5 part de (26 ; 3), sa place est (15 ; 3). " + texte,
                       9, j, 30, regles, ligne=((2, 3, 6), 2), deplacements=dep, elimines=[(4, 30, 9)], pastille=("A", 2))
    return n


def s98():
    n = 0
    for nom, regles, texte in (
            ("s98", ["menace_sans_ballon"], "Ce qu'on voit : dès le pas 2, A4 prend B10 (motif « marquage ») : le point que B10 vise, (18,92 ; −2,85), est à 19,1 m du but ; A5 prend B11."),
            ("s98-sans-regle", [], "Variante « sans-regle » : A4 couvre A3 et ne prend B10 qu'au pas 13 : B10 entre libre pendant 0,8 s.")):
        j = [GARDIEN, libre(3, (12, 6)), libre(4, (12, -3)), libre(5, (12, -12)),
             joueur("B", 8, "fige", (18, 12)), joueur("B", 10, "deplace", (27, -2)), joueur("B", 11, "fige", (12, -14))]
        n += situation(nom, "S98 « le coureur qui entre dans la surface » (R149 ; l'autre bouge). B8 porteur figé en (18 ; 12). B10 court de (27 ; −2) à (8 ; −4) à 6 m/s. B11 figé en (12 ; −14). Ligne A3, A4, A5, meneur A4. " + texte,
                       8, j, 40, regles, ligne=((3, 4, 5), 4), deplacements=[("B", 10, 1, 33, (27, -2), (8, -4))], pastille=("A", 4))
    return n


def s99():
    n = 0
    conduire = {"nom": "CONDUIRE", "parametres": {"direction": [-1, 0]}, "erreur": "sans_erreur", "tirages": None}
    for nom, regles, a6, elimine, texte in (
            ("s99", ["corps_qui_bloque"], (27, 0.3), False, "Ce qu'on voit : au pas 4, B9 s'arrête en (27,40 ; 0), à 0,5 m de A6, vitesse nulle ; la ligne « conduite » porte « bloquee_par » = 6 ; il décide au pas 5, sans attendre sa période."),
            ("s99-sans-regle", [], (27, 0.3), False, "Variante « sans-regle » : B9 passe à 0,30 m de A6, au travers, sans s'arrêter ; il ne redécide qu'au pas 6."),
            ("s99-de-cote", ["corps_qui_bloque"], (27, 1.5), False, "Variante « de-cote » : A6 en (27 ; 1,5) : le chemin passe à 1,5 m, B9 n'est pas arrêté."),
            ("s99-elimine", ["corps_qui_bloque"], (27, 0.3), True, "Variante « elimine » : A6 est éliminé des pas 1 à 20 : il ne bloque pas, B9 passe.")):
        # B9 part lancé à 5,6 m/s (la vitesse d'une conduite), de (29,4 ; 0) : le porteur d'un match redécide tous les 5 pas,
        # la conduite forcée doit donc atteindre A6 avant (4 pas de 0,56 m). Le constat (l'arrêt en (27,40 ; 0)) ne change pas.
        j = [GARDIEN, joueur("A", 6, "fige", a6), joueur("B", 9, "force", (29.4, 0), vitesse=(-5.6, 0), geste=conduire)]
        n += situation(nom, "S99 « on ne traverse pas un adversaire » (R155 ; l'autre bouge). B9, lancé à 5,6 m/s depuis (29,4 ; 0), conduit vers le but de A (geste forcé au pas 1). A6 figé sur son chemin. " + texte,
                       9, j, 40, regles, elimines=[(6, 20, None)] if elimine else (), pastille=("B", 9))
    return n


CHANTIERS_1_A_3 = ["pression_sur_la_passe", "declencheurs_de_pression", "sortant_engage", "marge_de_maintien", "fuite_seule",
                   "dispersion_du_tir", "pied_du_tir", "chance_du_tir_unique", "choix_de_la_visee", "arret_du_gardien", "gardien_bissectrice",
                   "gardien_monte", "gardien_sort_ou_tient", "gardien_attributs_de_course",
                   "unite_de_but", "lieu_lit_la_defense", "course_libre", "perte_lue", "attente_du_demarquage", "dribble_comme_le_duel",
                   "centre_aile_libre", "conduite_le_long_de_l_aile", "sans_tir_de_repli"]


def s100():
    """Repère du chantier 3 : A attaque vers u = 105. A10 décide au pas 2, sur la photo du pas 1 : B4, libre, est parti un pas plus
    tôt de (85,2 ; 0) à 2 m/s vers lui (désigné au pas 1), comme B8 dans S88."""
    n = 0
    base = ("S100 « le porteur prévoit le couvreur » (R156). Repère du chantier 3 : A attaque vers u = 105. A10 porteur en (82 ; 0). B4, parti de "
            "(85,2 ; 0) à 2 m/s vers lui, est désigné. B3 en (90 ; 6), B5 en (90 ; −6), B6 en (84 ; −10), gardien B en (103 ; 0), figés. Chantiers 1 à 3 allumés. ")
    for nom, regles, passe, texte in (
            ("s100", CHANTIERS_1_A_3 + ["defense_projetee"], False, "Ce qu'on lit dans les notes du porteur (option --notes-du-porteur), à la première décision de A10 (pas 2), pour la conduite vers le but : presseur 4, couvreur 3 (B3 et B5 sont à égale distance du point de couverture (93 ; 0) : le plus petit numéro)."),
            ("s100-sans-regle", CHANTIERS_1_A_3, False, "Variante « sans-regle » (R156 éteinte) : les notes ne nomment aucun couvreur ; la défense projetée n'a qu'un défenseur qui bouge (R141)."),
            ("s100-passe", CHANTIERS_1_A_3 + ["defense_projetee"], True, "Variante « passe » (test de symétrie) : A9, libre, posté en (80 ; 14), sur le côté. Deux défenseurs libres près du point où il recevrait le ballon : B7, posté en (81,6 ; 12,3), le plus haut ; B8, posté en (82,9 ; 10,8), plus bas et plus près du point de cadrage. Ce qu'on lit : pour la passe au sol de A10 vers A9, le presseur des notes est B7, le plus haut, celui que la défense désigne pendant le vol de cette passe (R126), et non B8, le premier arrivé.")):
        j = [joueur("A", 10, "libre", (82, 0)), joueur("B", 4, "libre", (85.2, 0), vitesse=(-2, 0)),
             joueur("B", 3, "fige", (90, 6)), joueur("B", 5, "fige", (90, -6)), joueur("B", 6, "fige", (84, -10)), joueur("B", 1, "fige", (103, 0))]
        if passe:
            j += [joueur("A", 9, "libre", (80, 14), (80, 14)), joueur("B", 7, "libre", (81.6, 12.3), (81.6, 12.3)), joueur("B", 8, "libre", (82.9, 10.8), (82.9, 10.8))]
        n += situation(nom, base + texte, 10, j, 30, regles, pastille=("A", 10), possession="A")
    return n


def s101():
    n = 0
    for nom, ballon, regles, texte in (
            ("s101-axe", (16, 0), ["gardien_bissectrice", "gardien_entre_ses_poteaux"], "Ballon dans l'axe, en (16 ; 0) : la cible est (2 ; 0), comme sans R157."),
            ("s101", (15, 15), ["gardien_bissectrice", "gardien_entre_ses_poteaux"], "Ballon en (15 ; 15) : la cible est (1,44 ; 1,83) (sans R157 : (2 ; 2,38))."),
            ("s101-sans-regle", (5, 20), ["gardien_bissectrice"], "Variante « sans-regle », ballon en (5 ; 20) : la cible de R136 est (2 ; 8,38), à 4,7 m hors du poteau : le défaut que R157 corrige."),
            ("s101-ligne", (5, 20), ["gardien_bissectrice", "gardien_entre_ses_poteaux"], "Ballon près de la ligne, en (5 ; 20) : la cible est (0,50 ; 2,57), entre les poteaux."),
            ("s101-loin", (30, 30), ["gardien_bissectrice", "gardien_monte", "gardien_entre_ses_poteaux"], "Ballon loin, en (30 ; 30), avec R137 (avancée 6,71 m) : la cible est (4,76 ; 3,66), v borné au poteau.")):
        j = [joueur("A", 1, "libre", (2, 0)), joueur("B", 9, "fige", ballon)]
        n += situation(nom, "S101 « le gardien entre ses poteaux » (R157, retouche de R136). Le gardien A1 est libre, B9 porteur figé. " + texte,
                       9, j, 40, regles, pastille=("A", 1))
    # S84 rejouée avec R157 : le porteur glisse de v = −15 à +15 devant le but de B.
    chemin = os.path.join(DOSSIER, "s84.json")
    with open(chemin, encoding="utf-8") as f:
        o = json.load(f)
    o["nom"] = "s84-entre-poteaux"
    o["description"] = ("S84 rejouée avec R157 (chantier 4) : le porteur glisse de v = −15 à v = +15 à 15 m du but. Ce qu'on voit : le gardien B1 "
                        "suit la bissectrice et la largeur de sa cible ne dépasse jamais 3,66 m (ses poteaux).")
    o["regles_allumees"] = ["gardien_bissectrice", "gardien_entre_ses_poteaux"]
    with open(os.path.join(DOSSIER, "s84-entre-poteaux.json"), "w", encoding="utf-8") as f:
        json.dump(o, f, ensure_ascii=False, indent=2)
        f.write("\n")
    print("écrit : jeu/donnees/situations/s84-entre-poteaux.json")
    return n + 1


def s102():
    n = 0
    for nom, regles, a, b, texte in (
            ("s102", ["bloc_qui_glisse"], (50, -15), (50, 15), "Ce qu'on voit : au pas 31, B8 est en v = 0 et va vers v positif : le bloc de A est décalé du côté où va le ballon (v moyen des places positif)."),
            ("s102-sans-regle", [], (50, -15), (50, 15), "Variante « sans-regle » : au pas 31, le bloc est centré sur le ballon (v moyen des places nul)."),
            ("s102-retour", ["bloc_qui_glisse"], (50, 15), (50, -15), "Variante « retour » : le trajet inverse donne le décalage opposé.")):
        j = [GARDIEN] + [joueur("A", k, "libre") for k in range(2, 12)] + [joueur("B", 8, "deplace", a)]
        n += situation(nom, "S102 « le bloc glisse vers où va le ballon » (R150 ; l'autre bouge). B8 conduit en travers du terrain à 5 m/s, de v = %d à v = %d, en u = 50. Les dix joueurs de champ de A sont à leur place de photo. " % (a[1], b[1]) + texte,
                       8, j, 62, regles, deplacements=[("B", 8, 1, 61, a, b)], pastille=("A", 6))
    return n


if __name__ == "__main__":
    total = s95() + s96() + s97() + s98() + s99() + s100() + s101() + s102()
    print("%d situations écrites" % total)
