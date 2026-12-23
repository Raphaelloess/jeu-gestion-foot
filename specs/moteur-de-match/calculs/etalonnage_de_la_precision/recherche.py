#!/usr/bin/env python3
"""Lot 14b « étalonnage de la précision » : la recherche du coefficient de dispersion en match, par dichotomie.

Décision de Raphaël (2026-12-23) : la précision du tireur en match n'a pas de source publiée (toutes les études tirent un
ballon posé, de 11 m, sans défenseur : fiche recherche/tactique/10-tir-et-gardien.md, ligne « SS »). On l'étalonne donc
UNE FOIS, sur la part de tirs cadrés réelle (35 à 41 %, recherche/statistiques/05-table-de-reference-du-moteur.md,
ligne 2), JAMAIS sur les buts. Ce programme ne lit que la part cadrée : il ne regarde ni les buts, ni les arrêts.

Ce qu'il cherche : UN nombre k, « tir.coefficient_dispersion_match » (jeu/donnees/reglages/agents.json), qui multiplie les
deux écarts-types de R131 (largeur et hauteur) pour tous les tirs. La loi mesurée (v^0,505 et v^2,06, cou-de-pied, pied
faible) ne bouge pas.

La mesure f(k) : part des tirs dont l'issue est « cadre » (but ou arrêt ; un tir contré n'est pas cadré, comme dans la
table), les deux équipes ensemble, sur le lot « base », graines 3 à 12 (les graines des lots 13 et 14), toutes les options
jusqu'au lot 14 allumées, plus l'étalonnage (règles e3,lot,c5,jo,l12,l13,l14,l14b), coefficient passé par « coef=k ».

La méthode, fixée avant le premier essai :
  1. Cible : 38 %, le milieu du couloir 35 à 41 %.
  2. Borne basse : k = 1 (la dispersion ballon posé telle quelle). f(1) n'est pas rejouée : multiplier par 1 ne change
     aucun bit (vérifié : graine 42, empreinte 8cc6.783c.62e7 avec « l14b coef=1 », celle du lot 14), c'est donc la
     mesure gardée dans ../mesures_lot_14/L14-base.txt (mêmes graines) : 447 cadrés sur 609 tirs, 73,4 %.
  3. Borne haute : k = 5 ; si f(5) est encore au-dessus de la cible, 9, puis 17 (au-delà : arrêt, on le dit).
  4. Dichotomie : on joue le milieu ; au-dessus de la cible, il devient la borne basse, sinon la borne haute.
  5. Arrêt : dès qu'un essai tombe à 1 point ou moins de la cible (37 à 39 %), ou quand les bornes sont à 0,25 ou moins
     l'une de l'autre (plus fin serait une fausse précision : sur environ 600 tirs, l'intervalle à 95 % d'une part fait
     plus ou moins 4 points).
  6. Retenu : l'essai le plus proche de la cible.

Chaque essai garde son rapport brut ici (essai-coef-<k>.txt) ; relancé, le programme relit les essais déjà faits au lieu
de les rejouer. Le compte rendu s'écrit dans recherche-sortie.txt.

Commandes à copier, depuis la racine du dépôt (un essai dure environ un quart d'heure sur 4 cœurs) :
    dotnet build -c Release specs/moteur-de-match/calculs/mesure_valeur_de_la_possession --artifacts-path /tmp/mesure-possession
    python3 specs/moteur-de-match/calculs/etalonnage_de_la_precision/recherche.py
Ce qu'on doit voir : une ligne par essai (« k = … : … cadrés sur … tirs, … % […] »), puis « RETENU : k = … ».
"""
import math
import os
import re
import subprocess
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
RACINE = os.path.abspath(os.path.join(ICI, "..", "..", "..", ".."))
PROGRAMME = "/tmp/mesure-possession/bin/mesure_valeur_de_la_possession/release/mesure_valeur_de_la_possession.dll"
REGLES = "e3,lot,c5,jo,l12,l13,l14,l14b"
SCENARIO, PREMIERE, DERNIERE = "base", 3, 12
CIBLE = 38.0          # le milieu du couloir réel
COULOIR = (35.0, 41.0)
TOLERANCE = 1.0       # points
LARGEUR_MIN = 0.25
# f(1) : la mesure du lot 14 (../mesures_lot_14/L14-base.txt, mêmes graines), voir le point 2 ci-dessus.
ESSAI_A_UN = (1.0, 609, 447)


def fr(x, chiffres=1):
    return ("%.*f" % (chiffres, x)).replace(".", ",")


def wilson(k, n):
    z = 1.959963984540054
    p = k / n
    d = 1 + z * z / n
    c = (p + z * z / (2 * n)) / d
    h = z * math.sqrt(p * (1 - p) / n + z * z / (4.0 * n * n)) / d
    return 100 * (c - h), 100 * (c + h)


def nom(k):
    return os.path.join(ICI, "essai-coef-%s.txt" % ("%g" % k))


def essai(k):
    """Joue (ou relit) le lot à ce coefficient ; rend (tirs, cadrés)."""
    chemin = nom(k)
    if not os.path.exists(chemin):
        commande = ["dotnet", PROGRAMME, os.path.join(RACINE, "jeu"), SCENARIO, str(PREMIERE), str(DERNIERE), REGLES, "coef=%g" % k]
        r = subprocess.run(commande, cwd=RACINE, capture_output=True, text=True)
        if r.returncode != 0 and "ETALONNAGE;" not in r.stdout:
            sys.exit("L'essai k = %g a échoué (code %d). Sortie d'erreur :\n%s\nCommande : %s" % (k, r.returncode, r.stderr, " ".join(commande)))
        with open(chemin, "w", encoding="utf-8") as f:
            f.write(r.stdout)
    texte = open(chemin, encoding="utf-8").read()
    ligne = re.search(r"^ETALONNAGE;%s;[^;]*;([\d.]+);(\d+);(\d+);(\d+);" % SCENARIO, texte, re.M)
    if ligne is None:
        sys.exit("Le rapport %s n'a pas de ligne « ETALONNAGE; » : essai incomplet, efface ce fichier et relance." % chemin)
    if abs(float(ligne.group(1)) - k) > 1e-9 or int(ligne.group(2)) != DERNIERE - PREMIERE + 1:
        sys.exit("Le rapport %s ne décrit pas l'essai attendu (coefficient %s, %s matchs)." % (chemin, ligne.group(1), ligne.group(2)))
    return int(ligne.group(3)), int(ligne.group(4))


def main():
    lignes = []
    essais = []

    def dire(texte):
        print(texte, flush=True)
        lignes.append(texte)

    def noter(k, tirs, cadres, origine=""):
        bas, haut = wilson(cadres, tirs)
        part = 100.0 * cadres / tirs
        essais.append((k, tirs, cadres, part))
        dire("k = %s : %d cadrés sur %d tirs, %s %% [%s ; %s]%s" % (fr(k, 3).rstrip("0").rstrip(","), cadres, tirs, fr(part), fr(bas), fr(haut), origine))
        return part

    dire("RECHERCHE DE L'ÉTALONNAGE DE LA PRÉCISION (lot 14b) : part de tirs cadrés seulement, jamais les buts.")
    dire("Lot « %s », graines %d à %d, règles %s. Cible : %s %% (couloir réel %s à %s %%, table 05, ligne 2)."
         % (SCENARIO, PREMIERE, DERNIERE, REGLES, fr(CIBLE, 0), fr(COULOIR[0], 0), fr(COULOIR[1], 0)))
    bas = ESSAI_A_UN[0]
    noter(*ESSAI_A_UN, origine=" (repris de mesures_lot_14/L14-base.txt : coefficient 1 = aucun changement)")
    haut = None
    for k in (5.0, 9.0, 17.0):
        part = noter(k, *essai(k))
        if part <= CIBLE:
            haut = k
            break
        bas = k
    if haut is None:
        dire("ARRÊT : même à k = 17, la part cadrée reste au-dessus de la cible. La dispersion seule ne l'explique pas : à signaler.")
        ecrire(lignes)
        return 1
    while True:
        meilleur = min(essais, key=lambda e: abs(e[3] - CIBLE))
        if abs(meilleur[3] - CIBLE) <= TOLERANCE:
            dire("Arrêt : un essai est à %s point ou moins de la cible." % fr(TOLERANCE, 0))
            break
        if haut - bas <= LARGEUR_MIN + 1e-9:
            dire("Arrêt : les bornes (%s et %s) sont à %s ou moins l'une de l'autre." % (fr(bas, 3), fr(haut, 3), fr(LARGEUR_MIN, 2)))
            break
        milieu = (bas + haut) / 2.0
        part = noter(milieu, *essai(milieu))
        if part > CIBLE:
            bas = milieu
        else:
            haut = milieu
    meilleur = min(essais, key=lambda e: abs(e[3] - CIBLE))
    b, h = wilson(meilleur[2], meilleur[1])
    dire("RETENU : k = %s (%s %% [%s ; %s] de tirs cadrés, %d sur %d ; %s)."
         % (fr(meilleur[0], 3).rstrip("0").rstrip(","), fr(meilleur[3]), fr(b), fr(h), meilleur[2], meilleur[1],
            "dans le couloir" if COULOIR[0] <= meilleur[3] <= COULOIR[1] else "HORS du couloir"))
    dire("À écrire dans jeu/donnees/reglages/agents.json, valeur de « tir.coefficient_dispersion_match ».")
    ecrire(lignes)
    return 0


def ecrire(lignes):
    with open(os.path.join(ICI, "recherche-sortie.txt"), "w", encoding="utf-8") as f:
        f.write("\n".join(lignes) + "\n")


if __name__ == "__main__":
    sys.exit(main())
