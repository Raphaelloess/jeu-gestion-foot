#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Écrit les fichiers des situations S88 à S94 du chantier 3 (R140 à R148, la valeur du jeu du porteur) dans
jeu/donnees/situations/.

À lancer depuis la racine du dépôt :  python3 specs/moteur-de-match/calculs/ecrire_situations_s88_s94.py
On doit lire : « 23 situations écrites dans jeu/donnees/situations/ ». Relancé, il réécrit les mêmes fichiers, à l'octet près.

Les positions sont celles de la spécification (specs/moteur-de-match/06-chantier-3-valeur-du-jeu.md, section 4), en (u ; v),
repère de l'équipe A qui attaque vers u = 105. Ce qui s'en écarte est dit dans la description de la situation et dans
jeu/LISEZMOI.md : le MOTEUR RÉEL fait foi (2026-12-21, tech-moteur-ia). Dans le moteur, le porteur décide au pas 2 sur la
photo du pas 1 : un joueur « libre » a déjà joué un pas. Un joueur qui doit avoir une vitesse à cette photo est donc soit
« déplacé » par la situation (vitesse exacte, mais jamais désigné), soit « libre » et parti un pas plus tôt.

Pour lire les notes d'une scène :  cd jeu && ./simu situation s88 --graine 1 --notes-du-porteur --sans-ouvrir
"""
import json
import math
import os

RACINE = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "..", "jeu", "donnees", "situations")
SPEC = "(specs/moteur-de-match/06-chantier-3-valeur-du-jeu.md, section 4.)"

CHANTIER_1 = ["pression_sur_la_passe", "declencheurs_de_pression", "sortant_engage", "marge_de_maintien", "fuite_seule"]
CHANTIER_2 = ["dispersion_du_tir", "pied_du_tir", "chance_du_tir_unique", "choix_de_la_visee", "arret_du_gardien", "gardien_bissectrice",
              "gardien_monte", "gardien_sort_ou_tient", "gardien_attributs_de_course"]
CHANTIER_3 = ["unite_de_but", "lieu_lit_la_defense", "course_libre", "perte_lue", "attente_du_demarquage", "dribble_comme_le_duel",
              "centre_aile_libre", "conduite_le_long_de_l_aile", "sans_tir_de_repli"]
AVANT = CHANTIER_1 + CHANTIER_2


def regles(sauf=(), seulement=None):
    """Chantiers 1 et 2 allumés, plus les règles du chantier 3 voulues."""
    c3 = [r for r in CHANTIER_3 if r not in sauf] if seulement is None else list(seulement)
    return AVANT + c3


def joueur(equipe, numero, statut, position, vitesse=(0, 0), attributs=None, poste=None):
    return {"equipe": equipe, "numero": numero, "statut": statut, "position": position, "poste": poste, "vitesse": list(vitesse),
            "cible": None, "allure": None, "geste": None, "attributs": attributs or {}}


def fige(nom, u, v, **attributs):
    return joueur(nom[0], int(nom[1:]), "fige", [u, v], attributs=attributs)


def libre(nom, u, v, vitesse=(0, 0), **attributs):
    return joueur(nom[0], int(nom[1:]), "libre", [u, v], vitesse, attributs=attributs)


def deplace(nom, u, v, vu, vv, pas, **attributs):
    """Un joueur porté par la situation : à la photo du pas 1 il est en (u ; v), à la vitesse (vu ; vv) m/s, pendant « pas » pas."""
    depart = [round(u - 0.1 * vu, 5), round(v - 0.1 * vv, 5)]
    arrivee = [round(depart[0] + 0.1 * vu * pas, 5), round(depart[1] + 0.1 * vv * pas, 5)]
    j = joueur(nom[0], int(nom[1:]), "deplace", depart, attributs=attributs)
    return j, {"qui": {"equipe": nom[0], "numero": int(nom[1:])}, "du_pas": 0, "au_pas": pas, "depart": depart, "arrivee": arrivee}


def situation(nom, description, duree, porteur, joueurs, regles_allumees, pastille):
    posee, deplacements = [], []
    for j in joueurs:
        if isinstance(j, tuple):
            posee.append(j[0])
            deplacements.append(j[1])
        else:
            posee.append(j)
    s = {
        "version_format": 1, "format": "situation-de-test", "nom": nom, "moteur": "agents", "description": description + " " + SPEC,
        "equipes": {"A": {"equipe": "equipe-a", "tactique": "base-442"}, "B": {"equipe": "equipe-b", "tactique": "base-442"}},
        "terrain": {"longueur": 105, "largeur": 68}, "duree": duree, "possession": "A",
        "ballon": {"etat": "tenu", "porteur": {"equipe": "A", "numero": porteur}, "position": None, "hauteur": 0, "vitesse": [0, 0, 0], "remise": None},
        "joueurs": posee,
    }
    if regles_allumees:
        s["regles_allumees"] = regles_allumees
    s["deplacements"] = deplacements
    s["affichage"] = {"pastille": {"equipe": pastille[0], "numero": int(pastille[1:])}, "hauteur_du_ballon": True}
    return s


GARDIEN = fige("B1", 103, 0)


NB = " (notes sans bruit, graine 1, moteur réel)"


def toutes():
    # ------------------------------------------------------------------ S88
    def s88(nom, regles_allumees, texte):
        return situation(nom, "S88 « ressortir par l'arrière » (R140, R141 ; chantier 3 de l'audit, la valeur du jeu du porteur, 2026-12-21). A6, porteur, en "
                         "(60 ; 0), à 45 m du but, décide au pas 2. B8, le seul adversaire qui bouge, part de (63,1 ; 0) à 3 m/s vers A6 : désigné au pas 1, "
                         "il est à environ 2,8 m de A6 quand celui-ci décide. L'avant est fermé : B7 en (64 ; 5), B9 en (64 ; −5) ; A9 en (72 ; 0) est "
                         "hors-jeu (B5 en (71 ; 0) est l'avant-dernier adversaire) ; A10 en (70 ; 10) a B6 dans les jambes de la passe, en (68,5 ; 9). "
                         "A4 en (52 ; −4) est seul, en arrière. Gardien B figé en (96,66 ; 0). " + texte,
                         30, 6, [libre("A6", 60, 0), libre("B8", 63.1, 0, (-3, 0)), fige("B7", 64, 5), fige("B9", 64, -5), fige("A9", 72, 0), fige("B5", 71, 0),
                                 fige("A10", 70, 10), fige("B6", 68.5, 9), fige("A4", 52, -4), fige("B1", 96.66, 0)], regles_allumees, "A6")

    yield s88("s88", regles(), "Ce qu'on voit : A6 passe au sol vers A4, EN ARRIÈRE (événement « passe », partenaire 4), au pas 2, sur toute graine : "
              "garder le ballon ne vaut presque rien parce que, dans une demi-seconde, B8 sera sur lui (la pression qui vient, R141).")
    yield s88("s88-sans-regle", AVANT, "Variante « sans-regle » : chantier 3 éteint. Ce qu'on voit : l'ancienne note ne lit que la distance au but : "
              "temporiser et passer vers A4 se valent presque, le choix dépend de la graine.")
    yield s88("s88-unite-seule", regles(seulement=["unite_de_but"]), "Variante « unite-seule » : R140 sans R141. Ce qu'on voit : la temporisation lit la "
              "pression d'aujourd'hui, pas celle qui vient : elle reste proche de la passe vers A4, le choix dépend de la graine. C'est R141 qui fait ressortir.")

    # ------------------------------------------------------------------ S89
    def s89(nom, regles_allumees, texte, cote_ouvert=False):
        js = [libre("A7", 80, -22, vision=70)]
        if not cote_ouvert:
            js.append(libre("B2", 82.7, -22, (-2, 0)))
        js += [fige("B3", 84, -16), fige("B6", 78, -17), fige("A8", 84, -12), fige("B4", 85, -11), fige("A11", 80, 24), fige("B5", 92, 12), GARDIEN]
        return situation(nom, "S89 « renverser vers l'aile libre » (R141, R142 ; chantier 3). A7, porteur, en (80 ; −22), « vision » 70 (il voit à 50 m). "
                         "Son côté est chargé : B2 devant lui (parti de (82,7 ; −22) à 2 m/s vers lui, désigné), B3 en (84 ; −16), B6 en (78 ; −17) ; "
                         "A8 en (84 ; −12) est marqué par B4 en (85 ; −11). De l'autre côté, A11 en (80 ; 24) est seul : son adversaire le plus proche, B5 en "
                         "(92 ; 12), est à 17 m. Gardien B figé en (103 ; 0). " + texte, 30, 7, js, regles_allumees, "A7")

    yield s89("s89", regles(), "Ce qu'on voit : A7 TIRE au pas 2, de 33 m : la chance de tir du chantier 2 (0,19 à cette distance) dépasse toutes les "
              "valeurs de lieu (note 0,186). Ce qu'on lit dans les notes du porteur (option --notes-du-porteur) : la passe lobée vers A11 ne porte que la "
              "composante « fond » (Q 0,0296 : pendant les 3,3 s du vol, B5 est projeté sur A11, course libre 1 m) et vaut moins que la passe vers A8 "
              "(Q 0,0366). Le constat de la spécification (A7 renverse) n'est PAS montré : écart signalé, rien n'est réglé" + NB + ".")
    yield s89("s89-cote-ouvert", regles(), "Variante « cote-ouvert » : B2 retiré. Ce qu'on voit : A7 tire aussi (note 0,187) ; la conduite vers le but vaut "
              "0,027 et les conduites vers l'axe 0,126 (composante « tir » du lieu d'arrivée). Le constat de la spécification (il conduit vers le but) "
              "n'est PAS montré" + NB + ".", cote_ouvert=True)
    yield s89("s89-sans-course", regles(sauf=["course_libre"]), "Variante « sans-course » : R142 éteinte. Ce qu'on lit : toutes les courses libres valent "
              "0 m et les notes sont celles de S89 (aucune n'y portait la composante « course ») : A7 tire" + NB + ".")

    # ------------------------------------------------------------------ S90
    def s90(nom, regles_allumees, texte, immobile=False):
        a9 = fige("A9", 83, -2) if immobile else deplace("A9", 83, -1.4, 0, -6, 14)
        return situation(nom, "S90 « attendre le démarquage » (R144 ; chantier 3). A10, porteur, en (75 ; 5). A9 court à 6 m/s vers la droite de l'attaque : "
                         "parti de (83 ; −1,4) (ajusté par le développeur : A10 décide au pas 2 sur la photo d'un pas plus tôt), il est vers (83 ; −2) quand A10 décide, (83 ; −5) une demi-seconde plus tard. La passe vise devant sa course : aujourd'hui elle passe "
                         "dans les jambes de B5, figé en (82,60 ; −6,31) ; dans une demi-seconde elle passe hors de sa portée. B3 en (90 ; −8), B4 en "
                         "(90 ; 4), gardien B en (103 ; 0), figés. Aucun défenseur désigné. " + texte,
                         30, 10, [libre("A10", 75, 5), a9, fige("B5", 82.60, -6.31), fige("B3", 90, -8), fige("B4", 90, 4), GARDIEN], regles_allumees, "A10")

    yield s90("s90", regles(), "Ce qu'on lit dans les notes du porteur au pas 2 : la passe vers A9 est fermée aujourd'hui (réussite 0,20) ; la "
              "temporisation porte N* = 0,0244, la note de cette passe dans une demi-seconde, donnée par A9 (« attente_de »). Ce qu'on voit : A10 conduit "
              "vers le but (note 0,0347) : avancer librement vaut plus que N*. Le constat de la spécification (il attend, puis passe) n'est PAS montré : "
              "c'est le point P3 de la note de relecture" + NB + ".")
    yield s90("s90-sans-attente", regles(sauf=["attente_du_demarquage"]), "Variante « sans-attente » : R144 éteinte. Ce qu'on lit : la temporisation n'a "
              "plus de N* ; A10 conduit vers le but de la même façon" + NB + ".")
    yield s90("s90-immobile", regles(), "Variante « immobile » : A9 ne court pas, en (83 ; −2). Ce qu'on voit : la passe vers lui est ouverte tout de suite "
              "(réussite 0,89, composante « course ») : A10 passe au pas 2, il n'attend pas" + NB + ".",
              immobile=True)

    # ------------------------------------------------------------------ S91
    def s91(nom, regles_allumees, texte, rapide=False):
        d = math.hypot(25.0, -1.0)
        b5 = deplace("B5", 79, 1, 2, 0, 20, vitesse=100) if rapide else deplace("B5", 80.5, 6, 2, 0, 20)
        return situation(nom, "S91 « dans le dos de la ligne » (R142 ; chantier 3). A8, porteur, en (65 ; 0), libre de toute pression. La ligne B recule à 2 m/s : "
                         "B4 en (80,5 ; −4) et B5 en (80,5 ; 6) quand A8 décide au pas 2. A9, en (80 ; 1), en jeu, court vers le but à 7 m/s. A6 en "
                         "(62 ; −8), seul, en soutien. Gardien B figé en (103 ; 0). " + texte,
                         30, 8, [libre("A8", 65, 0), deplace("B4", 80.5, -4, 2, 0, 20), b5, deplace("A9", 80, 1, 7.0 * 25.0 / d, -7.0 / d, 20), fige("A6", 62, -8), GARDIEN],
                         regles_allumees, "A8")

    yield s91("s91", regles(), "Ce qu'on voit : A8 joue dans le dos de la ligne pour A9, par une passe LOBÉE (la spécification attendait une passe au "
              "sol). Ce qu'on lit dans les notes du porteur : les deux passes vers A9 portent la composante « course » (les défenseurs, qui doivent réagir à "
              "la frappe, sont derrière lui à la réception) ; le point de chute de la lobée, plus profond, vaut 0,77 contre 0,19 pour la passe au sol"
              + NB + ".")
    yield s91("s91-rapide", regles(), "Variante « rapide » : B5, vitesse 100, est en (79 ; 1), un mètre derrière A9. Ce qu'on lit : la passe au sol perd "
              "sa composante « course » (réussite 0,14, composante « fond ») ; la passe lobée la garde et reste choisie : écart signalé" + NB + ".", rapide=True)
    yield s91("s91-sans-course", regles(sauf=["course_libre"]), "Variante « sans-course » : R142 éteinte. Ce qu'on lit : plus aucune composante « course » ; "
              "la passe lobée reste choisie par la chance de tir de son point de chute (composante « tir », 0,38) : écart signalé" + NB + ".")

    # ------------------------------------------------------------------ S92
    def s92(nom, regles_allumees, texte, couvert=False):
        js = [libre("A7", 77.5, 24, (5, 0), dribble=70), fige("B2", 79.8, 24), fige("A2", 68, 20)]
        if couvert:
            js.append(fige("B3", 83, 22))
        js.append(GARDIEN)
        return situation(nom, "S92 « un contre un sans couverture » (R145, R142 ; chantier 3). A7, porteur, « dribble » 70, lancé à 5 m/s vers le but adverse, "
                         "est à environ 1,8 m de B2 (« tacle » 50, figé en (79,8 ; 24), de face) quand il décide au pas 2. A2 figé en (68 ; 20), en "
                         "soutien derrière lui (ajout du développeur : la spécification ne posait aucun partenaire, et la scène n'offrait alors aucune autre "
                         "issue que le dribble). Gardien B figé en (103 ; 0). " + texte, 30, 7, js, regles_allumees, "A7")

    yield s92("s92", regles(), "Ce qu'on voit : A7 dribble B2 au pas 2 (événement « duel », déclencheur « dribble »). Dans les notes, la réussite du dribble "
              "est 0,57, celle du duel même (R83), et sa valeur porte la composante « course » (course libre 21 m, Q 0,67) : B2 passé, personne ne ferme "
              "sa course vers le but" + NB + ".")
    yield s92("s92-couvert", regles(), "Variante « couvert » : B3 figé en (83 ; 22), 3,8 m derrière B2. Ce qu'on lit dans les notes : la course libre "
              "derrière le dribble tombe de 21 m à 0 m, sa valeur de 0,67 (« course ») à 0,032 (« fond ») et sa note de 0,380 à 0,015. Ce qu'on voit : A7 "
              "remet en retrait à A2 (note 0,0175 ; l'écart est mince, il peut s'inverser sur une autre graine)" + NB + ".", couvert=True)
    yield s92("s92-sans-regle", AVANT, "Variante « sans-regle » : chantier 3 éteint. Ce qu'on voit : A7 dribble aussi (l'ancienne formule donne 0,57 ici, par "
              "coïncidence ; note 0,0746 contre 0,0728 pour la passe en retrait, écart mince)" + NB + ".")
    yield s92("s92-couvert-sans-regle", AVANT, "Variante « couvert-sans-regle » : B3 en couverture, chantier 3 éteint. Ce qu'on lit : les mêmes notes qu'en "
              "« sans-regle », au chiffre près : l'ancienne note ne voit pas la couverture, A7 dribble quand même" + NB + ".", couvert=True)

    # ------------------------------------------------------------------ S93
    def s93(nom, regles_allumees, texte, seul=False, presse=False):
        js = [libre("A7", 88, 28), fige("B2", 88, 26.5) if presse else fige("B2", 80, 24), fige("A9", 97, 2)]
        if not seul:
            js.append(fige("A10", 96, -3))
        js += [fige("B4", 98, 0), fige("B5", 97, -5), GARDIEN]
        return situation(nom, "S93 « aile libre, surface occupée » (R146, R147 ; chantier 3). A7, porteur, sur l'aile en (88 ; 28), dans le dernier tiers. "
                         "Dans la surface : A9 en (97 ; 2) et A10 en (96 ; −3), avec B4 en (98 ; 0) et B5 en (97 ; −5). Gardien B figé en (103 ; 0). "
                         + texte, 30, 7, js, regles_allumees, "A7")

    yield s93("s93", regles(), "B2, l'adversaire le plus proche, est à 8,9 m, en (80 ; 24). Ce qu'on lit dans les notes du porteur : le centre est évalué "
              "(dernier tiers, sur l'aile), sa réussite est 0,50 et il vaut la remise de A9 vers A10 (Q 0,38, note 0,189) ; l'option « conduite_aile » "
              "existe (note 0,182). Ce qu'on voit : A7 passe au sol à A9 (note 0,467 : A9, à 8 m du but, porte une chance de tir de 0,67). Le constat de "
              "la spécification (il centre) n'est PAS montré : le centre ne vaut que la remise (question D de la spécification)" + NB + ".")
    yield s93("s93-seul", regles(), "Variante « seul » : A10 retiré. Ce qu'on lit : sans second partenaire, le centre ne vaut que la carte de fond (0,0526) : "
              "note 0,015, pas de centre" + NB + ".", seul=True)
    yield s93("s93-presse", regles(), "Variante « presse » : B2 est à 1,5 m de A7, en (88 ; 26,5). Ce qu'on lit : la réussite du centre baisse de 0,125 "
              "(0,375 : un centreur pressé centre moins bien) ; pas de centre" + NB + ".", presse=True)
    yield s93("s93-sans-regle", AVANT, "Variante « sans-regle » : chantier 3 éteint. Ce qu'on voit : le centre est évalué (u = 88 ≥ 80, note 0,122) mais perd ; "
              "A7 tire (note 0,352 : la chance de tir du chantier 2 vaut 0,38 à 33 m sur l'aile)" + NB + ".")

    # ------------------------------------------------------------------ S94
    def s94(nom, regles_allumees, texte, arrive):
        b6 = libre("B6", 91.4, 0, (-4, 0)) if arrive else fige("B6", 91, 0)
        return situation(nom, "S94 « la fenêtre de tir » (R148 ; chantier 3). La scène de S59 : A8, porteur, en (85 ; 0), à 20 m du but, « qualite_decision » 100 "
                         "(aucun bruit) ; A6 en (80 ; 12), en retrait ; B4 et B5 figés en (97,53 ; −0,85) et (97,53 ; 0,85) ; gardien B figé en (103 ; 0). " + texte,
                         30, 8, [libre("A8", 85, 0, qualite_decision=100), fige("A6", 80, 12), b6, fige("B4", 97.53, -0.85), fige("B5", 97.53, 0.85), GARDIEN],
                         regles_allumees, "A8")

    yield s94("s94-il-arrive", regles(), "Variante « il-arrive » : B6 part de (91,4 ; 0) à 4 m/s vers A8, désigné. Ce qu'on voit : A8 ne tire pas à la "
              "première décision : sa chance de tir (0,161) est sous la valeur d'un pas de côté (note 0,182 : le lieu voisin porte une chance de tir de "
              "0,191) ; il conduit à 45°. Aucune ligne « tir » ne porte « repli » « oui »" + NB + ".", True)
    yield s94("s94-il-reste", regles(), "Variante « il-reste » : B6 figé en (91 ; 0), à 6 m, non désigné. Ce qu'on lit : garder vaut la chance de tir du "
              "lieu (temporisation : Q 0,191, note 0,182) ; A8 conduit à 45° vers un lieu qui vaut 0,383 (composante « course »)" + NB + ".", False)
    yield s94("s94-sans-regle", AVANT, "Variante « sans-regle » : chantier 3 éteint, B6 figé en (91 ; 0). Ce qu'on voit : R113 joue comme dans S59 : A8 tire "
              "faute de mieux, la ligne « tir » porte « repli » « oui ».", False)


def main():
    os.makedirs(RACINE, exist_ok=True)
    n = 0
    for s in toutes():
        with open(os.path.join(RACINE, s["nom"] + ".json"), "w", encoding="utf-8", newline="\n") as f:
            json.dump(s, f, ensure_ascii=False, indent=2)
            f.write("\n")
        n += 1
    print("%d situations écrites dans jeu/donnees/situations/" % n)


if __name__ == "__main__":
    main()
