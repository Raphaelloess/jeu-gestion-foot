#!/usr/bin/env python3
"""Lot 14 « fermer le tireur » (R198 à R201) : le tableau d'ablation, refait à partir des rapports bruts gardés dans mesures_lot_14/.

Ce que ça fait : lit chaque rapport du programme mesure_valeur_de_la_possession (un fichier par étape et par scénario :
L0-base.txt, R198-base.txt, R199-base.txt, R200-base.txt, R201-base.txt, L14-base.txt, L0-diff.txt, L14-diff.txt) et écrit,
pour chaque scénario, deux tableaux en Markdown :
1. les mesures de la table 05 (recherche/statistiques/05-table-de-reference-du-moteur.md), recopiées du rapport :
   moyennes par équipe et par match (± la demi-largeur de l'intervalle à 95 % de la moyenne), parts avec leur intervalle
   à 95 % de Wilson ;
2. les compteurs du lot (bloc « Lot 14 », ligne « ABLATION14 » du rapport : des nombres entiers), dont les parts sont
   recalculées ici avec leur intervalle à 95 % de Wilson.

Lecture de l'ablation (2026-12-22, consigne du CTO) : chaque règle est mesurée SEULE par-dessus le lot 13, puis le lot
entier. Ce n'est pas le cumul L1 à L4 de la section 7 de la spécification ; c'est dit au LISEZMOI.

Des signaux, jamais des cibles : ce tableau sert à nommer une cause pour chaque écart, pas à régler une valeur.

Commande à copier, depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/tableau_lot_14.py
Ce qu'on doit voir : « ### base » puis deux tableaux, « ### differencie » puis deux tableaux ; une étape pas encore
mesurée est dite « pas mesurée ».
"""
import math
import os
import re

ICI = os.path.dirname(os.path.abspath(__file__))
DOSSIER = os.path.join(ICI, "mesures_lot_14")

ETAPES = [
    ("L0", "Lot 13 seul (lot 14 éteint)"),
    ("R198", "+ R198 seule"),
    ("R199", "+ R199 seule"),
    ("R200", "+ R200 seule"),
    ("R201", "+ R201 seule"),
    ("L14", "Lot 14 entier (R198 à R201)"),
]

ENTETE_1 = ("Étape", "Matchs", "Tirs par équipe", "Buts par équipe", "Cadrés", "Contrés", "Hors surface", "Distance des tirs",
            "Buts par tir, dans la surface", "Buts par tir, hors surface", "Fautes par équipe", "Durée")
TABLE_05 = ("**Table 05 (réel)**", "—", "11,5 à 14", "1,2 à 1,5", "35 à 41 %", "sans source (L32)", "31,7 à 38 %",
            "13,6 à 16,1 m", "14,7 %", "4,2 %", "10,7 à 13", "—")

ENTETE_2 = ("Étape", "Défenseur le plus proche du tireur", "à 2 m ou moins", "Le plus proche devant lui", "devant, à 4 m ou moins",
            "Un corps au moins dans le triangle tireur–poteaux", "Tirs sous pression (celle que le tir lit)",
            "Tirs à 0,3 s ou moins de l'obtention", "dont, après une passe attendue : un désigné pendant le vol",
            "Passes arrivées près du but : un désigné pendant le vol", "Désigné à l'arrivée : distance à K*",
            "Milieux et attaquants derrière le ballon, par tir")
TABLE_05_2 = ("**Table 05 (réel)**", "—", "—", "—", "—", "—", "environ 65 % (L27)", "—", "—", "—", "—", "—")

BANDES = ("0_6", "6_12", "12_18", "18_25", "25_et_plus")


def fr(texte):
    return texte.replace(".", ",")


def wilson(k, n):
    """L'intervalle à 95 % de Wilson d'une part k sur n, écrit « p % [bas ; haut] (k sur n) »."""
    if n == 0:
        return "sans objet (0 cas)"
    z = 1.96
    p = k / n
    centre = (p + z * z / (2 * n)) / (1 + z * z / n)
    demi = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / (1 + z * z / n)
    return fr("%.1f %% [%.1f ; %.1f] (%d sur %d)" % (100 * p, 100 * max(0.0, centre - demi), 100 * min(1.0, centre + demi), k, n))


def lire(chemin):
    texte = open(chemin, encoding="utf-8").read()
    deux = re.search(r"Les deux équipes : tirs ([\d.]+ ± [\d.]+) ; buts ([\d.]+ ± [\d.]+) ; cadrés ([\d.]+ % \[[^\]]*\]) ; "
                     r"contrés ([\d.]+ % \[[^\]]*\]) ; hors surface ([\d.]+ % \[[^\]]*\]) ; distance moyenne des tirs ([\d.]+) m ; "
                     r"buts par tir dans la surface ([\d.]+ % \[[^\]]*\]) ; hors surface ([\d.]+ % \[[^\]]*\])", texte)
    ligne = re.search(r"^ABLATION14;[a-z]+;[^;]*;(.*)$", texte, re.M)
    if deux is None or ligne is None:
        return None
    c = {cle: int(valeur) for cle, valeur in (x.split("=") for x in ligne.group(1).split(";"))}
    fautes = re.search(r"^\s*fautes\s+moyenne\s+([\d,]+)\s+écart-type\s+[\d,]+\s+± ([\d,]+)", texte, re.M)
    duree = re.search(r"Durée de ce lot : (\d+) s", texte)

    def somme(cle):
        return sum(c[cle + "." + b] for b in BANDES)

    frappes = somme("frappes")
    par_equipe = "—"
    if fautes:
        par_equipe = fr("%.2f ± %.2f" % (float(fautes.group(1).replace(",", ".")) / 2, float(fautes.group(2).replace(",", ".")) / 2))
    un = (str(c["matchs"]), fr(deux.group(1)), fr(deux.group(2)), fr(deux.group(3)), fr(deux.group(4)), fr(deux.group(5)),
          fr(deux.group(6)) + " m", fr(deux.group(7)), fr(deux.group(8)), par_equipe, (duree.group(1) + " s") if duree else "—")

    def metres(cm, n):
        return fr("%.2f m" % (cm / 100.0 / n)) if n else "sans objet"

    # La pression que le tir lit : celle de R200 si la règle est allumée, sinon celle de R35.
    sous_pression = somme("sous_pression_de_face") if c["regle.r200"] else somme("sous_pression")
    hors_ligne = fr("%.2f sur %.2f" % (somme("hors_ligne_derriere_le_ballon") / frappes, somme("hors_ligne_au_tir") / frappes)) if frappes else "—"
    deux_ = (metres(somme("plus_proche_cm"), somme("frappes_avec_un_defenseur")),
             wilson(somme("plus_proche_a_2_m"), frappes),
             metres(somme("devant_cm"), somme("frappes_avec_un_defenseur_devant")),
             wilson(somme("devant_a_4_m"), frappes),
             wilson(frappes - somme("corps_0.tirs"), frappes),
             wilson(sous_pression, frappes),
             wilson(c["tirs_immediats"], c["tirs_avec_obtention"]),
             wilson(c["tirs_immediats_avec_un_designe"], c["tirs_immediats_apres_une_passe"]),
             wilson(c["arrivees_avec_un_designe_en_vol"], c["arrivees_pres_du_but"]),
             metres(c["designe_a_k_etoile_cm"], c["arrivees_avec_un_designe"]),
             hors_ligne)
    return un, deux_


def tableau(scenario, suffixe):
    print("### %s" % scenario)
    print()
    lus = []
    for nom, titre in ETAPES:
        chemin = os.path.join(DOSSIER, "%s-%s.txt" % (nom, suffixe))
        if suffixe == "diff" and nom not in ("L0", "L14"):
            continue  # sur « differencie », seuls le lot 13 seul et le lot entier sont mesurés (consigne : limiter le temps)
        lus.append((titre, lire(chemin) if os.path.exists(chemin) else None))
    for rang, entete, reel in ((0, ENTETE_1, TABLE_05), (1, ENTETE_2, TABLE_05_2)):
        print("| " + " | ".join(entete) + " |")
        print("|" + "---|" * len(entete))
        print("| " + " | ".join(reel) + " |")
        for titre, valeurs in lus:
            if valeurs is None:
                print("| %s | pas mesurée |%s" % (titre, " |" * (len(entete) - 2)))
            else:
                print("| " + " | ".join((titre,) + valeurs[rang]) + " |")
        print()


if __name__ == "__main__":
    tableau("base", "base")
    tableau("differencie", "diff")
