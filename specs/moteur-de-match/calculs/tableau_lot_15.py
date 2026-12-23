#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Le tableau du lot 15 : ce que le moteur donne, à côté du réel, pour les coups de pied arrêtés et les cartons.

Lit les sorties du programme de mesure (mesure_valeur_de_la_possession) gardées dans mesures_lot_15/ : la ligne
« ABLATION15; » (les compteurs bruts du lot, sommés sur les matchs) et, pour les buts, les lignes « but » comptées par le
rapport. Il n'invente rien et ne règle rien : il divise des comptes par le nombre de matchs et d'équipes.

Intervalles à 95 % :
- une fréquence (k cas sur n) : intervalle de Wilson ;
- un nombre par équipe et par match (un compte N sur m matchs) : N / (2 m), avec l'intervalle exact d'un compte de Poisson
  approché par la formule de Wilson-Hilferty ; il suppose des événements indépendants, ce qui est une approximation
  (dit dans le LISEZMOI).
Le réel : recherche/statistiques/05-table-de-reference-du-moteur.md (lignes 3, 20, 21, 24, 25) et, pour le penalty, le coup
franc et le corner, la section 5 de specs/moteur-de-match/15-lot-coups-de-pied-arretes-et-cartons.md.

À lancer depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/tableau_lot_15.py specs/moteur-de-match/calculs/mesures_lot_15/L15-base.txt
Ce qu'on doit voir : une ligne par mesure, « moteur [intervalle] | réel ».
"""
import math
import sys


def wilson(k, n):
    if n == 0:
        return None
    z = 1.959964
    p = k / n
    centre = (p + z * z / (2 * n)) / (1 + z * z / n)
    demi = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / (1 + z * z / n)
    return max(0.0, centre - demi), min(1.0, centre + demi)


def poisson(n):
    """Intervalle à 95 % d'un compte de Poisson observé n (Wilson-Hilferty)."""
    z = 1.959964
    bas = 0.0 if n == 0 else n * (1 - 1 / (9 * n) - z / (3 * math.sqrt(n))) ** 3
    haut = (n + 1) * (1 - 1 / (9 * (n + 1)) + z / (3 * math.sqrt(n + 1))) ** 3
    return bas, haut


def fr(x, chiffres=2):
    return ("%.*f" % (chiffres, x)).replace(".", ",")


def lire(chemin):
    compteurs, matchs, buts = {}, 0, None
    for ligne in open(chemin, encoding="utf-8"):
        if ligne.startswith("ABLATION15;"):
            for champ in ligne.strip().split(";")[3:]:
                cle, _, valeur = champ.partition("=")
                if cle == "matchs":
                    matchs = int(valeur)
                else:
                    compteurs[cle] = int(valeur)
    return compteurs, matchs


def par_equipe(nom, compte, matchs, reel):
    bas, haut = poisson(compte)
    d = 2 * matchs
    print("%-46s %s [%s ; %s] (%d en %d matchs) | réel : %s" % (nom, fr(compte / d), fr(bas / d), fr(haut / d), compte, matchs, reel))


def part(nom, k, n, reel):
    w = wilson(k, n)
    if w is None:
        print("%-46s sans objet (0 cas) | réel : %s" % (nom, reel))
    else:
        print("%-46s %s %% [%s ; %s] (%d sur %d) | réel : %s" % (nom, fr(100 * k / n, 1), fr(100 * w[0], 1), fr(100 * w[1], 1), k, n, reel))


if __name__ == "__main__":
    for chemin in sys.argv[1:]:
        c, m = lire(chemin)
        g = lambda cle: c.get(cle, 0)
        print("== %s : %d matchs ; règles du lot allumées : %d" % (chemin.split("/")[-1], m, g("regles_allumees")))
        print("Par équipe et par match :")
        par_equipe("Fautes", g("fautes"), m, "10,7 à 13")
        par_equipe("Fautes dans la surface du fautif", g("fautes_dans_la_surface"), m, "pas de mesure retenue")
        par_equipe("Penaltys accordés", g("penaltys.accordes"), m, "aucune ligne dans la table 05 ni dans la spécification (ordre de grandeur courant, SANS SOURCE dans recherche/ : 0,13 à 0,15 ; question pour la Recherche)")
        par_equipe("Corners accordés", g("corners.a") + g("corners.b"), m, "4,6 à 5,7")
        par_equipe("Cartons jaunes (deuxièmes jaunes compris)", g("jaunes.a") + g("jaunes.b"), m, "1,6 à 2,4")
        par_equipe("Cartons rouges (directs et deuxièmes jaunes)", g("rouges.a") + g("rouges.b"), m, "0,08 à 0,12")
        par_equipe("Joueurs exclus sortis", g("dix.sortis"), m, "0,08 à 0,12")
        par_equipe("Têtes au but", g("tetes.au_but"), m, "pas de mesure retenue")
        print("Fréquences :")
        part("Penalty marqué", g("penaltys.marques"), g("penaltys.tires"), "75 à 90 %")
        part("Penalty arrêté", g("penaltys.arretes"), g("penaltys.tires"), "7 à 26 %")
        part("Penalty à côté ou au-dessus", g("penaltys.a_cote"), g("penaltys.tires"), "le reste (la spécification ne donne pas ce nombre)")
        part("Corner suivi d'un tir de l'attaque (10 s)", g("corners.avec_tir"), g("corners.joues"), "26 à 39 %")
        part("Corner suivi d'un but (10 s)", g("corners.avec_but"), g("corners.joues"), "2,6 à 4,1 %")
        part("Coup franc proche tiré directement", g("coups_francs.tires"), g("coups_francs.proches"), "19 à 25 % des coups francs offensifs")
        tirs = sum(g("cf_tirs.bande.%d" % k) for k in range(4))
        part("Coup franc direct marqué", sum(g("cf_buts.bande.%d" % k) for k in range(4)), tirs, "2,4 à 3,4 %")
        part("Arrêts repoussés (au bout des bras)", g("arrets.au_bout_des_bras"), g("arrets.au_bout_des_bras") + g("arrets.dans_les_bras"), "pas de mesure retenue")
        part("Sorties derrière la ligne par un défenseur", g("sorties_de_but.defenseur") + g("sorties_de_but.gardien"), g("sorties_de_but.attaquant") + g("sorties_de_but.defenseur") + g("sorties_de_but.gardien") + g("sorties_de_but.aucun"), "pas de mesure retenue (c'est la source des corners)")
        print()
