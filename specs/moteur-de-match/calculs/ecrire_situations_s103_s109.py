#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Écrit les situations S103 à S109 du lot de corrections du diagnostic (R158 à R163, D1) dans jeu/donnees/situations/.

Les scènes sont celles de la section 6 de specs/moteur-de-match/08-lot-de-corrections-du-diagnostic.md.
Repères : S103, S104, S107 et S109, celui du chantier 2 (A attaque vers u = 105, B1 garde ce but) ; S105, S106 et S108,
celui de A, qui défend le but en u = 0. Dans le journal, x = u − 52,5 et y = −v.

Ce que ce programme NE FAIT PAS : il ne calcule aucun nombre. Le programme calculs/corrections_du_diagnostic.py, que la
spécification annonce comme faisant foi, n'existait pas le jour du code (2026-12-21) : les nombres des descriptions sont
ceux de la spécification quand le moteur les retrouve, ceux du moteur sinon (la description le dit alors).

À lancer depuis n'importe où :  python3 specs/moteur-de-match/calculs/ecrire_situations_s103_s109.py
Ce qu'on doit voir : une ligne par fichier écrit, puis « 34 situations écrites ».
"""
import json
import os

ICI = os.path.dirname(os.path.abspath(__file__))
DOSSIER = os.path.normpath(os.path.join(ICI, "..", "..", "..", "jeu", "donnees", "situations"))

SPEC = " (specs/moteur-de-match/08-lot-de-corrections-du-diagnostic.md, section 6)."

TIR_ET_ARRET = ["dispersion_du_tir", "pied_du_tir", "chance_du_tir_unique", "choix_de_la_visee", "arret_du_gardien"]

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


def joueur(equipe, numero, statut, position=None, poste=None, vitesse=(0, 0), geste=None, attributs=None):
    return {"equipe": equipe, "numero": numero, "statut": statut, "position": None if position is None else list(position),
            "poste": None if poste is None else list(poste), "vitesse": list(vitesse), "cible": None, "allure": None,
            "geste": geste, "attributs": attributs or {}}


def libre(numero, place, depart=None):
    """Un joueur de A qui décide : sa place de poste, et sa position de départ (la même, sauf mention)."""
    return joueur("A", numero, "libre", depart or place, place)


def tir(vise=None, vitesse=None, erreur="sans_erreur", tirages=None, lecture=None):
    parametres = {"vise_but": None if vise is None else list(vise), "vitesse": vitesse}
    if lecture is not None:
        parametres["lecture_du_gardien"] = lecture
    return {"nom": "TIRER", "parametres": parametres, "erreur": erreur, "tirages": None if tirages is None else list(tirages)}


def situation(nom, description, porteur, joueurs, duree, allumees, ligne=None, deplacements=(), tactique_a="base-442",
              pastille=("A", 3), possession="B", equipes=("equipe-a", "equipe-b"), hauteur=False):
    o = {"version_format": 1, "format": "situation-de-test", "nom": nom, "moteur": "agents", "description": description + SPEC,
         "equipes": {"A": {"equipe": equipes[0], "tactique": tactique_a}, "B": {"equipe": equipes[1], "tactique": "base-442"}},
         "terrain": {"longueur": 105, "largeur": 68}, "duree": duree, "possession": possession,
         "ballon": {"etat": "tenu", "porteur": {"equipe": possession, "numero": porteur}, "position": None, "hauteur": 0, "vitesse": [0, 0, 0], "remise": None},
         "joueurs": joueurs}
    if ligne:
        o["lignes_defensives"] = {"A": {"membres": list(ligne[0]), "meneur": ligne[1]}}
    if allumees:
        o["regles_allumees"] = list(allumees)
    o["deplacements"] = [{"qui": {"equipe": e, "numero": n}, "du_pas": du, "au_pas": au, "depart": list(a), "arrivee": list(b)}
                         for e, n, du, au, a, b in deplacements]
    o["affichage"] = {"pastille": {"equipe": pastille[0], "numero": pastille[1]}, "hauteur_du_ballon": hauteur}
    chemin = os.path.join(DOSSIER, nom + ".json")
    with open(chemin, "w", encoding="utf-8") as f:
        json.dump(o, f, ensure_ascii=False, indent=2)
        f.write("\n")
    print("écrit : jeu/donnees/situations/%s.json" % nom)
    return 1


def s103():
    n = 0
    base = ("S103 « il ne connaît pas le gardien » (R158 ; R131 à R135 allumées). La scène S83 : A10 en (89 ; 0), seul, tire au pas 1 (tir "
            "imposé, exact ; sa visée et sa force, c'est lui qui les choisit, R134). Le gardien B1 décide, en (103 ; 0). Avec R158, A10 voit "
            "où est le gardien et sa taille, pas ses réflexes : il juge l'arrêt entre le gardien le plus lent et le plus vif. ")
    for nom, reflexes, texte in (
            ("s103", None, "Ce qu'on voit : la ligne « tir » porte le « p_estime » et le « vise_but » de A10 ; ils sont LES MÊMES dans les variantes « reflexes-20 » et « reflexes-80 » (sans la règle, S83 : 0,458 et 0,287). L'issue, elle, se joue avec les vrais réflexes du gardien."),
            ("s103-reflexes-20", 20, "Variante « reflexes-20 » : le gardien a 20 de réflexes ; A10 ne le sait pas : même « p_estime », même visée que dans S103."),
            ("s103-reflexes-80", 80, "Variante « reflexes-80 » : le gardien a 80 de réflexes ; A10 ne le sait pas : même « p_estime », même visée que dans S103.")):
        j = [joueur("A", 10, "force_puis_fige", (89, 0), geste=tir()),
             joueur("B", 1, "libre", (103, 0), attributs={} if reflexes is None else {"reflexes": reflexes})]
        n += situation(nom, base + texte, 10, j, 30, TIR_ET_ARRET + ["portee_du_gardien_estimee"], pastille=("B", 1), possession="A", hauteur=True)
    return n


def s104():
    n = 0
    base = ("S104 « la frappe forte monte » (R159 ; R131 allumée). A10 en (94 ; 0) tire au pas 1 vers le pied du poteau (v = +3,16 ; au "
            "journal « vise_but » [−3,16 ; h]), à 11,445 m ; écart de direction nul (z1 = 0), écart de hauteur imposé (z2). Le gardien B1 est "
            "figé hors du but. La hauteur du ballon sur la ligne de but se lit dans le champ « franchit » de la ligne « tir ». ")
    for nom, regle, h, vitesse, z2, texte in (
            ("s104", True, 0, 23, 0, "Frappe à 23 m/s visée au sol, z2 = 0 : avec la règle, le ballon monte de 1,508° et passe la ligne à 0,30 m."),
            ("s104-sans-regle", False, 0, 23, 0, "Variante « sans-regle » : la même frappe reste au sol : 0,00 m."),
            ("s104-vitesse-18", True, 0, 18, 0, "Variante « vitesse-18 » : à 18 m/s, la montée est de 0,91° : 0,18 m sur la ligne."),
            ("s104-vitesse-18-sans-regle", False, 0, 18, 0, "Variante « vitesse-18-sans-regle » : 0,00 m."),
            ("s104-z2", True, 0, 23, 1, "Variante « z2 » : 23 m/s, z2 = +1 (la dispersion verticale vaut 1,42°) : 0,59 m sur la ligne."),
            ("s104-z2-sans-regle", False, 0, 23, 1, "Variante « z2-sans-regle » : 0,28 m."),
            ("s104-haut", True, 1.94, 23, 1, "Variante « haut » : visée à 1,94 m, 23 m/s, z2 = +1 : 9,621° + 1,421° + 1,508° : le ballon passe à 2,55 m, AU-DESSUS de la barre (2,44 m) : non cadré."),
            ("s104-haut-sans-regle", False, 1.94, 23, 1, "Variante « haut-sans-regle » : le même tir sans la règle passe à 2,23 m : cadré.")):
        j = [joueur("A", 10, "force_puis_fige", (94, 0), geste=tir((-3.16, h), vitesse, "imposee", (0, z2))),
             joueur("B", 1, "fige", (100, 20))]
        n += situation(nom, base + texte, 10, j, 20, ["dispersion_du_tir"] + (["frappe_qui_monte"] if regle else []), pastille=("A", 10), possession="A", hauteur=True)
    return n


def s105():
    n = 0
    base = ("S105 « le porteur libre est fermé avant la surface » (R160 ; l'autre bouge). Chantiers 1 à 4 allumés. B9 conduit de (40 ; 2) à "
            "(14 ; 2) à 5 m/s. Ligne A2 à A5 libres, postes (30 ; 20), (30 ; 7), (30 ; −7), (30 ; −20), meneur A3. Milieux A6 à A9 figés en "
            "u = 60. Gardien A1 figé en (1 ; 0). ")
    for nom, regle, tactique, texte in (
            ("s105", True, "base-442-pressing-1", "« effort_pressing » au cran 1 (rayon de sortie 4 m) : personne ne sort par les rangs 1 et 2. Ce qu'on voit : quand B9, libre, arrive à 24,5 m de la ligne de but (là où la ligne ne peut plus reculer), un défenseur non dépassé sort et le cadre (rang 3, motif « cadrage » ou « engagement ») ; dès que B9 n'est plus libre, la ligne tient à 16,5 m."),
            ("s105-sans-regle", False, "base-442-pressing-1", "Variante « sans-regle » (R160 éteinte), cran 1 : personne n'est désigné sur B9 avant qu'il n'entre dans un rayon de sortie de 4 m."),
            ("s105-cran-5", True, "base-442-pressing-5", "Variante « cran-5 » : « effort_pressing » au cran 5 (rayon 12 m) : un défenseur est désigné par le rang 1 avant que B9 n'arrive à 24,5 m : aucune désignation de rang 3 (il ne joue que si les rangs 1 et 2 sont vides) ; de R160, seul le point 4 joue ensuite (la ligne tient à 16,5 m sous le porteur pressé).")):
        j = [joueur("A", 1, "fige", (1, 0))] + [libre(k, p) for k, p in ((2, (30, 20)), (3, (30, 7)), (4, (30, -7)), (5, (30, -20)))]
        j += [joueur("A", k, "fige", p) for k, p in ((6, (60, 20)), (7, (60, 7)), (8, (60, -7)), (9, (60, -20)))]
        j.append(joueur("B", 9, "deplace", (40, 2)))
        n += situation(nom, base + texte, 9, j, 60, CHANTIERS_1_A_4 + (["fermeture_du_porteur_libre"] if regle else []),
                       ligne=((2, 3, 4, 5), 3), deplacements=[("B", 9, 1, 53, (40, 2), (14, 2))], tactique_a=tactique)
    # R160, 4 hors zone de danger (sur l'aile) : dans l'axe, la protection de l'axe (R99) place déjà la ligne plus bas que 16,5 m.
    for nom, regle, texte in (
            ("s105-aile", True, "Ce qu'on voit : dès que B9, pressé, est à 24,5 m ou moins de la ligne de but, la ligne A2 à A5 descend tenir le bord de la surface (u = 16,5) au lieu de rester à sa hauteur."),
            ("s105-aile-sans-regle", False, "Variante « sans-regle » : la ligne descend avec B9, à sa hauteur (P4 de R151), jamais plus bas que lui.")):
        j = [joueur("A", 1, "fige", (1, 0))] + [libre(k, p) for k, p in ((2, (30, 20)), (3, (30, 7)), (4, (30, -7)), (5, (30, -20)))]
        j += [joueur("A", k, "fige", p) for k, p in ((6, (60, 20)), (8, (60, -7)), (9, (60, -20)))]
        j += [joueur("A", 7, "deplace", (42, 29)), joueur("B", 9, "deplace", (40, 28))]
        n += situation(nom, "S105 « aile » (R160, point 4 ; l'autre bouge). Chantiers 1 à 4 allumés, « effort_pressing » au cran 1. B9 conduit le long de l'aile, de (40 ; 28) à (18 ; 28) à 5 m/s, hors zone de danger ; A7 le suit à 2 m : B9 n'est jamais libre. Ligne A2 à A5 en u = 30, meneur A3. " + texte,
                       9, j, 65, CHANTIERS_1_A_4 + (["fermeture_du_porteur_libre"] if regle else []), ligne=((2, 3, 4, 5), 3),
                       deplacements=[("B", 9, 1, 45, (40, 28), (18, 28)), ("A", 7, 1, 45, (42, 29), (20, 29))], tactique_a="base-442-pressing-1")
    return n


def s106():
    n = 0
    base = ("S106 « le sortant garde la sortie » (R161 ; l'autre bouge). Chantiers 1 à 4 allumés, hors zone de danger. SCÈNE AJUSTÉE le jour du "
            "code (la scène de la spécification ne montrait aucun échange, avec ou sans la règle) : A3 et A4, libres, postés en (30 ; 6) et "
            "(30 ; −8), ne sont pas membres de la ligne ici (la ligne est A2, A5, en u = 30) : on isole le relais, sans R119 ni R123. Gardien A1 figé. ")
    aller_retour = "B9 conduit en travers, de (36 ; 0) à (36 ; −10) puis retour à (36 ; 0), à 5 m/s. "
    file = "Variante « il-file » (cas (iv)) : B9 file de (36 ; 0) à (36 ; −14) à 5 m/s et s'arrête. "
    for nom, regle, il_file, texte in (
            ("s106", True, False, "Ce qu'on voit : avec R161, celui qui est sorti garde la sortie tant qu'un autre n'arrive pas au point côté but au moins 5 pas plus tôt ; chaque changement porte la cause « un autre nettement mieux placé » au compteur (a) ; aucun aller-retour."),
            ("s106-sans-regle", False, False, "Variante « sans-regle » (R161 éteinte) : à chaque période, le premier arrivé reprend la sortie, même pour un pas d'avance ; le compteur (a) nomme la cause de chaque changement."),
            ("s106-il-file", True, True, "A3 est désigné au départ ; quand B9 file vers A4, A4 arrive au point côté but au moins 5 pas plus tôt : un seul changement A3 → A4, cause « un autre nettement mieux placé », aucun retour."),
            ("s106-il-file-sans-regle", False, True, "La même sans R161 : pour comparer le pas du changement et sa cause.")):
        j = [joueur("A", 1, "fige", (1, 0)), libre(2, (30, 20)), libre(3, (30, 6)), libre(4, (30, -8)), libre(5, (30, -20)), joueur("B", 9, "deplace", (36, 0))]
        if il_file:
            dep, duree = [("B", 9, 1, 29, (36, 0), (36, -14))], 45
        else:
            dep, duree = [("B", 9, 1, 21, (36, 0), (36, -10)), ("B", 9, 22, 42, (36, -10), (36, 0))], 50
        n += situation(nom, base + (file if il_file else aller_retour) + texte, 9, j, duree, CHANTIERS_1_A_4 + (["sortie_gardee"] if regle else []),
                       ligne=((2, 5), 2), deplacements=dep)
    # La disposition « il-file » de la spécification, A3 et A4 MEMBRES de la ligne : elle montre le point 1 de R161 (R123 lit la ligne tenue).
    for nom, regle, texte in (
            ("s106-ligne", True, "Ce qu'on voit : A3, désigné, garde la sortie jusqu'au bout : R123 mesure sa profondeur depuis la ligne TENUE (u = 30), pas depuis la ligne qui recule devant le porteur libre."),
            ("s106-ligne-sans-regle", False, "Variante « sans-regle » : à la désignation de période suivante, A3 perd la sortie et personne ne le remplace : la ligne de R151 a reculé de 2 m devant le porteur libre, et R123 juge alors A3 trop loin d'elle (le conflit R151-R123 du diagnostic).")):
        j = [joueur("A", 1, "fige", (1, 0)), libre(3, (34, 0)), libre(4, (30, -10)), joueur("B", 9, "deplace", (36, 0))]
        n += situation(nom, base.split("SCÈNE AJUSTÉE")[0] + "Variante « ligne » : B9 file de (36 ; 0) à (36 ; −14) à 5 m/s ; A3 libre en (34 ; 0), A4 libre en (30 ; −10), tous deux membres de la ligne, meneur A3. " + texte,
                       9, j, 40, CHANTIERS_1_A_4 + (["sortie_gardee"] if regle else []), ligne=((3, 4), 3), deplacements=[("B", 9, 1, 29, (36, 0), (36, -14))])
    return n


def s107():
    n = 0
    base = ("S107 « le gardien part avant la frappe » (R162 ; R131 à R135 allumées). La scène S83 : A10 en (89 ; 0) tire au pas 1, tir exact "
            "dans le coin bas droit à 23 m/s (le ballon passe à 2,94 m du gardien B1, en 0,62 s). La lecture du gardien est imposée par la scène. ")
    for nom, regle, lecture, texte in (
            ("s107-bon", True, "bon", "Variante « bon » : il a lu le bon côté et il est parti 0,22 s avant la frappe : il couvre 3,57 m : ARRÊTÉ ; la ligne « tir » porte « lecture » : « bon »."),
            ("s107-mauvais", True, "mauvais", "Variante « mauvais » : il est parti du mauvais côté, il doit s'arrêter et repartir : il ne couvre que 1,95 m : BUT ; la ligne « tir » porte « lecture » : « mauvais »."),
            ("s107-sans-regle", False, None, "Variante « sans-regle » (R162 éteinte) : il ne part qu'après la frappe et couvre 2,61 m : BUT ; aucun champ « lecture », aucun tirage de plus.")):
        j = [joueur("A", 10, "force_puis_fige", (89, 0), geste=tir((-3.16, 0), 23, lecture=lecture)), joueur("B", 1, "libre", (103, 0))]
        n += situation(nom, base + texte, 10, j, 30, TIR_ET_ARRET + (["gardien_qui_anticipe"] if regle else []), pastille=("B", 1), possession="A", hauteur=True)
    return n


def s108():
    n = 0
    regles = ["gardien_bissectrice", "gardien_monte", "gardien_entre_ses_poteaux", "gardien_ferme_l_angle"]
    base = "S108 « le gardien ferme l'angle » (R163 ; R136, R137 et R157 allumées). Le gardien A1 est libre, B9 porteur ; repère du but de A. "
    for nom, ballon, texte in (
            ("s108", (16, 0), "Ballon en (16 ; 0) : il s'avance jusqu'à (5,5 ; 0), le bord de sa surface de but (sans la règle : (2 ; 0))."),
            ("s108-11", (11, 0), "Ballon en (11 ; 0) : la cible est (5,26 ; 0)."),
            ("s108-8", (8, 0), "Ballon en (8 ; 0) : la cible est (3,83 ; 0)."),
            ("s108-4", (4, 0), "Ballon en (4 ; 0) : la cible est (2 ; 0), le plancher (« gardien.avancee_tir »)."),
            ("s108-cote", (15, 15), "Ballon sur le côté, en (15 ; 15) : la cible est (3,93 ; 3,66), sa largeur bornée au poteau (sans la règle : (1,44 ; 1,83))."),
            ("s108-loin", (45, 0), "Ballon loin, en (45 ; 0) : la cible est (8,34 ; 0), celle de R137 : la règle ne change rien.")):
        j = [joueur("A", 1, "libre", (2, 0)), joueur("B", 9, "fige", ballon)]
        n += situation(nom, base + texte, 9, j, 40, regles, pastille=("A", 1))
    j = [joueur("A", 1, "libre", (5.5, 0)), joueur("B", 9, "deplace", (16, 0))]
    n += situation("s108-il-avance", base + "Variante « il-avance » (l'autre bouge ; R138 allumée aussi) : B9 conduit de (16 ; 0) à (5 ; 0) à 5 m/s. Ce qu'on voit : "
                   "le gardien tient à 5,5 m tant que B9 est à plus de 11,5 m, puis il recule pour garder l'angle couvert ; quand B9 est à 3 m de lui, il ferme (motif « fermeture_gardien »).",
                   9, j, 30, regles + ["gardien_sort_ou_tient"], deplacements=[("B", 9, 1, 23, (16, 0), (5, 0))], pastille=("A", 1))
    return n


def s109():
    n = 0
    base = ("S109 « le gardien faible a ses réflexes » (D1). La scène S83 jouée avec les équipes du lot différencié : A10 en (89 ; 0) tire au "
            "pas 1, tir exact dans le coin bas droit à 21 m/s ; le gardien d'en face, B1, est en (103 ; 0). ")
    for nom, equipes, texte in (
            ("s109", ("equipe-forte", "equipe-faible"), "B1 est le gardien de « equipe-faible » : ses réflexes (80) sont lus dans son fichier (réaction 0,0728 s, plongeon 3,8 m/s) : ARRÊTÉ."),
            ("s109-gardien-fort", ("equipe-faible", "equipe-forte"), "Variante « gardien-fort » : les équipes sont échangées ; B1 est le gardien de « equipe-forte », réflexes 40 (réaction 0,1084 s, plongeon 3,4 m/s) : le même tir est un BUT.")):
        j = [joueur("A", 10, "force_puis_fige", (89, 0), geste=tir((-3.16, 0), 21)), joueur("B", 1, "libre", (103, 0))]
        n += situation(nom, base + texte, 10, j, 30, TIR_ET_ARRET, pastille=("B", 1), possession="A", equipes=equipes, hauteur=True)
    return n


if __name__ == "__main__":
    total = s103() + s104() + s105() + s106() + s107() + s108() + s109()
    print("%d situations écrites" % total)
