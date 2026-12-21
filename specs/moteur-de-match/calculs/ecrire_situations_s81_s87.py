#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Écrit les fichiers des situations S81 à S87 du chantier 2 (R131 à R139) dans jeu/donnees/situations/.

À lancer depuis la racine du dépôt :  python3 specs/moteur-de-match/calculs/ecrire_situations_s81_s87.py
On doit lire : « 24 situations écrites dans jeu/donnees/situations/ ». Relancé, il réécrit les mêmes fichiers, à l'octet près.

Les positions sont celles de la spécification (specs/moteur-de-match/05-chantier-2-tir-et-gardien.md, section 4) et, pour
S86, les lignes « À REPORTER » du programme tir_et_gardien.py, qui fait foi. Positions en (u ; v), repère de l'équipe A,
comme S16 et S42 ; « vise_but » en [y ; h], comme dans le journal (y = −v).
"""
import json
import math
import os

RACINE = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "..", "jeu", "donnees", "situations")
L, DEMI_BUT = 105.0, 3.66
SPEC = "(specs/moteur-de-match/05-chantier-2-tir-et-gardien.md, section 4 ; calculs/tir_et_gardien.py)."


def joueur(equipe, numero, statut, position, geste=None, attributs=None):
    return {"equipe": equipe, "numero": numero, "statut": statut, "position": position, "poste": None, "vitesse": [0, 0],
            "cible": None, "allure": None, "geste": geste, "attributs": attributs or {}}


def tirer(vise_but, vitesse, erreur="imposee", tirages=None, pied=None):
    parametres = {"vise_but": vise_but, "vitesse": vitesse}
    if pied:
        parametres["pied_du_tir"] = pied
    return {"nom": "TIRER", "parametres": parametres, "erreur": erreur, "tirages": tirages}


def situation(nom, description, duree, porteur, joueurs, regles, deplacements=None, pastille=("B", 1), ballon=None):
    s = {
        "version_format": 1, "format": "situation-de-test", "nom": nom, "moteur": "agents", "description": description + " " + SPEC,
        "equipes": {"A": {"equipe": "equipe-a", "tactique": "base-442"}, "B": {"equipe": "equipe-b", "tactique": "base-442"}},
        "terrain": {"longueur": 105, "largeur": 68}, "duree": duree, "possession": "A",
        "ballon": ballon or {"etat": "tenu", "porteur": {"equipe": "A", "numero": porteur}, "position": None, "hauteur": 0, "vitesse": [0, 0, 0], "remise": None},
        "joueurs": joueurs,
    }
    if regles:
        s["regles_allumees"] = regles
    s["deplacements"] = deplacements or []
    s["affichage"] = {"pastille": {"equipe": pastille[0], "numero": pastille[1]}, "hauteur_du_ballon": True}
    return s


def cible_r136(bu, bv, a=2.0):
    """R136 : le point de la bissectrice de l'angle poteau – ballon – poteau, à a de la ligne de but (comme tir_et_gardien.py)."""
    gu, gv = L - bu, -DEMI_BUT - bv
    du, dv = L - bu, DEMI_BUT - bv
    ng, nd = math.hypot(gu, gv), math.hypot(du, dv)
    bis_u, bis_v = gu / ng + du / nd, gv / ng + dv / nd
    s = (L - a - bu) / bis_u
    return bu + s * bis_u, bv + s * bis_v


def toutes():
    r131 = ["dispersion_du_tir"]
    r131_132 = ["dispersion_du_tir", "pied_du_tir"]
    r131_135 = ["dispersion_du_tir", "pied_du_tir", "chance_du_tir_unique", "choix_de_la_visee", "arret_du_gardien"]
    gardien_hors_du_but = joueur("B", 1, "fige", [103, 20])
    coin = [-3.16, 1.0]

    def s81(nom, vitesse, regles, texte, autres=()):
        return situation(nom, "S81 « la force disperse » (R131, chantier 2 de l'audit, le tir et le gardien, 2026-12-20). A10 en (94 ; 0) tire, "
                         "« vise_but » = le coin droit du tireur à 0,5 m du poteau, à 1 m de haut ([−3,16 ; 1,00] au journal) ; tirages imposés "
                         "z1 = −1 (vers sa droite, donc vers l'extérieur) et z2 = +1 (plus haut). Le gardien B1 est figé hors du but : il ne joue pas. " + texte,
                         30, 10, [joueur("A", 10, "force_puis_fige", [94, 0], tirer(coin, vitesse, tirages=[-1.0, 1.0]))] + list(autres) + [gardien_hors_du_but],
                         regles, pastille=("A", 10))

    yield s81("s81", 18, r131, "Ici la frappe est à 18 m/s, de l'intérieur du pied : écarts-types 2,0° en largeur et 0,7° en hauteur. Ce qu'on voit : "
              "le ballon franchit la ligne en [−3,58 ; 1,15], DANS le cadre ; la ligne « tir » porte « vitesse » 18,00 et « surface » interieur.")
    yield s81("s81-vitesse-23", 23, r131, "Variante « vitesse-23 » : la même frappe à 23 m/s, la pleine force du tireur, donc au cou-de-pied : 2,77° et 1,42°. "
              "Ce qu'on voit : le ballon franchit en [−3,74 ; 1,31], À CÔTÉ du poteau (3,66) : frapper plus fort disperse davantage, surtout en hauteur.")
    yield s81("s81-sans-regle", 18, [], "Variante « sans-regle » : R131 éteinte, 18 m/s : l'erreur est celle d'avant (4° et 3°, quelle que soit la vitesse). "
              "Ce qu'on voit : le ballon franchit en [−4,01 ; 1,64], à côté ; la ligne « tir » ne porte ni « vitesse » ni « surface ».")
    yield s81("s81-vitesse-23-sans-regle", 23, [], "Variante « vitesse-23-sans-regle » : R131 éteinte, 23 m/s. Ce qu'on voit : le même point franchi "
              "qu'à 18 m/s sans la règle, [−4,01 ; 1,64] : sans R131, la force de la frappe ne change pas la précision.")
    yield s81("s81-pression", 18, r131, "Variante « pression » : B4 figé en (93 ; 0), à 1 m derrière A10, hors de la trajectoire ; 18 m/s. La pression vaut "
              "0,75 et le facteur d'erreur 1,75 : les deux écarts-types sont multipliés par 1,75. Ce qu'on voit : le ballon franchit en [−3,90 ; 1,27], à côté.",
              autres=[joueur("B", 4, "fige", [93, 0])])

    def s82(nom, v_b4, texte, attributs=None):
        return situation(nom, "S82 « le mauvais pied » (R131 et R132, chantier 2). C'est S81 à 18 m/s (A10 en (94 ; 0), « vise_but » [−3,16 ; 1,00], tirages "
                         "−1 et +1, gardien figé hors du but), avec B4 figé à 2 m de A10 : pression 0,5, facteur d'erreur 1,5. A10 est droitier. " + texte,
                         30, 10, [joueur("A", 10, "force_puis_fige", [94, 0], tirer(coin, 18, tirages=[-1.0, 1.0]), attributs),
                                  joueur("B", 4, "fige", [94, v_b4]), gardien_hors_du_but], r131_132, pastille=("A", 10))

    yield s82("s82", 2, "Ici B4 est en (94 ; +2), à la DROITE de A10 : il ferme son bon pied, A10 frappe du pied faible (écarts-types 4,11° et 1,27°). "
              "Ce qu'on voit : le ballon franchit en [−4,03 ; 1,29], et la ligne « tir » porte « pied_du_tir » faible.")
    yield s82("s82-gauche", -2, "Variante « gauche » : B4 est en (94 ; −2), à la GAUCHE de A10 : même pression, mais A10 frappe du pied fort (3,0° en largeur). "
              "Ce qu'on voit : le ballon franchit en [−3,79 ; 1,23], « pied_du_tir » fort. Seul le pied change entre les deux scènes.")
    yield s82("s82-ambidextre", 2, "Variante « ambidextre » : B4 à droite comme dans S82, mais A10 a un « pied_faible » de 100 : son pied faible vaut son pied fort. "
              "Ce qu'on voit : le même point franchi que dans « gauche », [−3,79 ; 1,23], alors que « pied_du_tir » vaut quand même faible.", {"pied_faible": 100})

    def s83(nom, texte, gardien_v=0, attributs_du_gardien=None, autres=()):
        return situation(nom, "S83 « il choisit son coin » (R131 à R135, chantier 2). A10 en (89 ; 0), seul, tire au pas 1 : le tir est imposé, mais pas sa visée "
                         "(« vise_but » null : c'est A10 qui choisit son point et sa force, R134), et il est exact (sans erreur). Le gardien B1 décide. " + texte,
                         30, 10, [joueur("A", 10, "force_puis_fige", [89, 0], tirer(None, None, erreur="sans_erreur"))] + list(autres)
                         + [joueur("B", 1, "libre", [103, gardien_v], attributs=attributs_du_gardien)], r131_135)

    yield s83("s83", "Ici B1 est en (103 ; 0), sur la bissectrice, à 2 m de sa ligne. Ce qu'on voit : A10 frappe fort (23 m/s, au cou-de-pied), à ras de terre, "
              "dans un coin ; les deux coins se valent exactement, l'ordre fixe prend sa droite : « vise_but » [−3,16 ; 0,00], « p_estime » 0,379 ; le tir exact "
              "est un but (une frappe moins forte aurait été arrêtée).")
    yield s83("s83-defenseur", "Variante « defenseur » : B4 figé en (93 ; +0,79), sur la ligne du coin droit, à 4,08 m de A10. Ce qu'on voit : A10 choisit "
              "L'AUTRE coin, « vise_but » [3,16 ; 0,00].", autres=[joueur("B", 4, "fige", [93, 0.79])])
    yield s83("s83-gardien-decale", "Variante « gardien-decale » : B1 part de (103 ; +1,5), décalé vers la droite du tireur. Ce qu'on voit : A10 vise le côté "
              "ouvert, à sa gauche (« vise_but » en y positif : [2,37 ; 0,00]), et frappe moins fort (18,40 m/s, de l'intérieur) : « p_estime » 0,904.", gardien_v=1.5)
    yield s83("s83-reflexes-80", "Variante « reflexes-80 » : B1 a des réflexes de 80. Ce qu'on voit : A10 croit moins à son tir : « p_estime » 0,287 (0,379 "
              "contre un gardien à 50, 0,458 contre un gardien à 20).", attributs_du_gardien={"reflexes": 80})
    yield s83("s83-reflexes-20", "Variante « reflexes-20 » : B1 a des réflexes de 20. Ce qu'on voit : A10 croit davantage à son tir : « p_estime » 0,458.",
              attributs_du_gardien={"reflexes": 20})

    def s84(nom, regles, texte):
        cu, cv = cible_r136(90.0, -15.0)
        return situation(nom, "S84 « le porteur se déplace, le gardien suit la bissectrice » (R136, chantier 2). A7, déplacé par la situation avec le ballon, va de "
                         "(90 ; −15) à (90 ; +15) à 5 m/s. Le gardien B1, libre, part de sa cible pour le ballon en (90 ; −15). " + texte,
                         60, 7, [joueur("A", 7, "deplace", [90, -15]), joueur("B", 1, "libre", [round(cu, 4), round(cv, 4)])], regles,
                         deplacements=[{"qui": {"equipe": "A", "numero": 7}, "du_pas": 0, "au_pas": 60, "depart": [90, -15], "arrivee": [90, 15]}])

    yield s84("s84", ["gardien_bissectrice"], "Ce qu'on voit : après la première seconde, le gardien reste à 0,2 m ou moins de sa cible, toujours à 2 m de sa "
              "ligne, entre la droite centre du but – ballon et le poteau le plus proche du ballon ; quand le ballon passe en (90 ; 0), sa cible est (103 ; 0).")
    yield s84("s84-sans-regle", [], "Variante « sans-regle » : R136 éteinte. Ce qu'on voit : le gardien suit la droite centre du but – ballon (R68), "
              "à 2 m du centre du but : il est plus près de l'axe que dans S84 quand le ballon est sur un côté.")

    def s85(nom, regles, texte, autres=(), deplacements=()):
        return situation(nom, "S85 « l'attaquant seul » (R138, chantier 2). A9, déplacé par la situation avec le ballon, va vers le but à 5,6 m/s (0,56 m par "
                         "pas) : la photo du pas 1 le montre en (93 ; 0), celle du pas k en (93 + 0,56 × (k − 1) ; 0). Le gardien B1, libre, tient en (103 ; 0). " + texte,
                         17, 9, [joueur("A", 9, "deplace", [92.44, 0])] + list(autres) + [joueur("B", 1, "libre", [103, 0])], regles,
                         deplacements=[{"qui": {"equipe": "A", "numero": 9}, "du_pas": 0, "au_pas": 17, "depart": [92.44, 0], "arrivee": [101.96, 0]}] + list(deplacements))

    r136_138 = ["gardien_bissectrice", "gardien_sort_ou_tient"]
    yield s85("s85", r136_138, "Ce qu'on voit : la photo du pas 13 montre A9 à 3,28 m de B1, celle du pas 14 à 2,72 m : au pas 14, B1 ferme (motif "
              "« fermeture_gardien », cible le ballon, à pleine allure), et à chaque pas ensuite ; avant, motif « gardien » : aucun pas entre les deux.")
    yield s85("s85-pas-seul", r136_138, "Variante « pas-seul » : B4, déplacé par la situation, suit A9 à 1 m. Ce qu'on voit : l'attaquant n'est pas seul, "
              "B1 tient jusqu'au bout (motif « gardien »).", autres=[joueur("B", 4, "deplace", [91.44, 0])],
              deplacements=[{"qui": {"equipe": "B", "numero": 4}, "du_pas": 0, "au_pas": 17, "depart": [91.44, 0], "arrivee": [100.96, 0]}])
    yield s85("s85-sans-regle", [], "Variante « sans-regle » : R138 éteinte. Ce qu'on voit : B1 reste à sa place de R68, motif « gardien ».")

    def s86(nom, regles, a9, texte):
        passe = {"nom": "PASSER", "parametres": {"point_vise": [92, -6], "partenaire": None, "trajectoire": "sol", "vitesse": None}, "erreur": "sans_erreur", "tirages": None}
        return situation(nom, "S86 « la passe en profondeur » (R138, chantier 2). Au pas 1, A6, en (72 ; −18), passe au sol vers le point (92 ; −6), dans la "
                         "surface de B (23,32 m, frappée à 16,53 m/s), pour personne en particulier. Le gardien B1, libre, est en (103 ; 0) ; B5, figé en "
                         "(104 ; −30), est là pour le hors-jeu. " + texte,
                         45, 6, [joueur("A", 6, "force_puis_fige", [72, -18], passe), joueur("A", 9, "libre", a9), joueur("B", 5, "fige", [104, -30]),
                                 joueur("B", 1, "libre", [103, 0])], regles)

    yield s86("s86", ["gardien_sort_ou_tient"], [91.32, 6.23], "A9 part de (91,32 ; 6,23), 4 m plus loin que B1 de son point d'accès. Ce qu'on voit : sa "
              "réaction écoulée, B1 sort (motif « sortie_gardien ») vers le point où il coupe la passe, y arrive avant A9 et prend le ballon (R70).")
    yield s86("s86-attaquant-devant", ["gardien_sort_ou_tient"], [95.43, -0.63], "Variante « attaquant-devant » : A9 part de (95,43 ; −0,63), 4 m plus près. "
              "Ce qu'on voit : A9 est le premier au ballon ; B1 tient (motif « gardien », jamais « sortie_gardien »).")
    yield s86("s86-sans-regle", [], [91.32, 6.23], "Variante « sans-regle » : R138 éteinte, A9 comme dans S86. Ce qu'on voit : B1 ne sort pas ; il reste "
              "devant son but (motif « gardien ») et A9 arrive le premier au ballon.")

    def s87(nom, u, duree, regles, texte):
        return situation(nom, "S87 « ballon loin » (R137 avec R136, chantier 2). " + texte, duree, 8,
                         [joueur("A", 8, "fige", [u, 0]), joueur("B", 1, "libre", [103, 0])], regles)

    r136_137 = ["gardien_bissectrice", "gardien_monte"]
    yield s87("s87", 60, 80, r136_137, "A8, figé, tient le ballon en (60 ; 0), à 45 m du but que garde B1, parti de (103 ; 0). Ce qu'on voit : B1 monte et "
              "se pose à 8,34 m de sa ligne, en (96,66 ; 0) : 2 + 11,1 × (45 − 35) / 17,5.")
    yield s87("s87-loin", 40, 120, r136_137, "Variante « loin » : A8 tient le ballon en (40 ; 0), à 65 m du but. Ce qu'on voit : B1 monte à 13,1 m de sa "
              "ligne, en (91,9 ; 0) : au-delà de 52,5 m, il ne monte plus.")
    yield s87("s87-sans-monter", 60, 80, ["gardien_bissectrice"], "Variante « sans-monter » : R137 éteinte, A8 en (60 ; 0). Ce qu'on voit : B1 reste à 2 m "
              "de sa ligne, en (103 ; 0).")


def main():
    nombre = 0
    for s in toutes():
        chemin = os.path.join(RACINE, s["nom"] + ".json")
        with open(chemin, "w", encoding="utf-8") as f:
            json.dump(s, f, ensure_ascii=False, indent=2)
            f.write("\n")
        nombre += 1
    print("%d situations écrites dans jeu/donnees/situations/" % nombre)


if __name__ == "__main__":
    main()
