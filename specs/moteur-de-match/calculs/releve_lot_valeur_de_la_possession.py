#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Relève, dans un ou plusieurs rapports de « ./simu lot --differencie », les mesures suivies par le lot « valeur de la
possession » (R164 à R169 ; specs/moteur-de-match/09-lot-valeur-de-la-possession.md, sections 5 et 7).

Il ne calcule rien : il recopie les lignes du rapport (moyennes, taux et intervalles de Wilson à 95 % déjà écrits par
le moteur), côte à côte, pour comparer deux états (E3, E4) sans relire 200 lignes. Des constats, jamais des cibles.

À lancer :  python3 specs/moteur-de-match/calculs/releve_lot_valeur_de_la_possession.py RAPPORT_E3.txt RAPPORT_E4.txt
(un rapport : la sortie de la commande, ou le fichier rapport.txt du dossier du lot dans jeu/sorties/lots/)
Ce qu'on doit voir : une ligne par mesure, une colonne par rapport.
"""
import re
import sys

MESURES = [
    ("Buts de A par match", r"Buts de A par match : moyenne (\d+(?:,\d+)?)"),
    ("Buts de B par match", r"Buts de B par match : moyenne (\d+(?:,\d+)?)"),
    ("Tirs de A par match", r"Tirs par match : A moyenne (\d+(?:,\d+)?)"),
    ("Tirs de B par match", r"Tirs par match : A moyenne \d+(?:,\d+)?.*? ; B moyenne (\d+(?:,\d+)?)"),
    ("Passes de A par match", r"Passes par match : A moyenne (\d+(?:,\d+)?)"),
    ("Passes de B par match", r"Passes par match : A moyenne \d+(?:,\d+)?.*? ; B moyenne (\d+(?:,\d+)?)"),
    ("Possession de A (%)", r"Part de possession de A.*?: moyenne (\d+(?:,\d+)?)"),
    ("Durée des possessions de A (s, médiane / moyenne)", r"Équipe A : \d+ possessions\n\s+durée \(s\) : médiane (\d+(?:,\d+)?, moyenne \d+(?:,\d+)?)"),
    ("Durée des possessions de B (s, médiane / moyenne)", r"Équipe B : \d+ possessions\n\s+durée \(s\) : médiane (\d+(?:,\d+)?, moyenne \d+(?:,\d+)?)"),
    ("Passes par possession de A (moyenne)", r"Équipe A : \d+ possessions\n.*\n\s+passes par possession : médiane \d+(?:,\d+)?, moyenne (\d+(?:,\d+)?)"),
    ("Possessions de A finies par une passe coupée", r"Équipe A : \d+ possessions\n(?:.*\n){1,12}?\s+issue « passe_coupee » : (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("Possessions de A finies par un tacle", r"Équipe A : \d+ possessions\n(?:.*\n){1,12}?\s+issue « tacle » : (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("Passes vers l'avant", r"Vers l'avant \(plus de 3 m\) : (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("Passes latérales", r"Latérales : (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("Passes vers l'arrière", r"Vers l'arrière : (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("Changements d'aile par match", r"Changements d'aile \(déplacement latéral de 25 m ou plus\) par match : moyenne (\d+(?:,\d+)?)"),
    ("Cadreurs dépassés (% des pas en cadrage)", r"Cadreurs dépassés : (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("Allers-retours de désignation par match", r"Allers-retours de désignation par match : moyenne (\d+(?:,\d+)?)"),
    ("(a) Choix par la suite, par match", r"options choisies par la suite.*?: (\d+(?:,\d+)?) par match"),
    ("(b) A : possessions arrivées à moins de 25 m", r"\(b\) Tirs\. A :.*?arrivées à moins de 25 m : (\d+(?:,\d+)? %)"),
    ("(b) A : arrivées finies par un tir choisi", r"\(b\) Tirs\. A :.*?finies par un tir choisi : (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("(b) A : tirs choisis par possession arrivée", r"\(b\) Tirs\. A :.*?tirs choisis par possession arrivée : (\d+(?:,\d+)?)"),
    ("(b) A : tirs choisis par possession", r"\(b\) Tirs\. A :.*?tirs choisis par possession : (\d+(?:,\d+)?)"),
    ("(b) A : tirs à la première décision", r"\(b\) Tirs\. A :.*?première décision après l'obtention : (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("(b) A : décisions à 12-18 m où le tir est choisi", r"\(b\) Tirs\. A :.*?décisions à 12-18 m où le tir est choisi : (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("(b) B : tirs choisis par possession arrivée", r"\n\s+B : \d+(?:,\d+)? possessions par match.*?tirs choisis par possession arrivée : (\d+(?:,\d+)?)"),
    # (c), compteur réécrit à la reprise du 2026-12-21 (R.4) : la garde est suivie jusqu'à la décision suivante du porteur,
    # et une perte ne compte que si elle vient d'un tacle.
    ("(c) Conduites choisies (lot)", r"Conduites \((\d+) choisies"),
    ("(c) Conduites : perte prévue (%)", r"Conduites \(\d+ choisies.*?perte prévue (\d+(?:,\d+)?) %"),
    ("(c) Conduites : perte constatée (par un tacle)", r"Conduites \(\d+ choisies.*?perte constatée \(par un tacle\) (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("(c) Conduites : tacle prévu", r"Conduites \(\d+ choisies.*? ; tacle prévu : (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("(c) Pertes de conduite : un tacle était prévu", r"Conduites .*?un tacle était prévu (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("(c) Pertes de conduite : au même pas", r"Conduites .*?au même pas (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("(c) Pertes de conduite : par le presseur prévu", r"Conduites .*?est le presseur prévu (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("(c) Conduites, tranche 0 (prévue → constatée)", r"Conduites .*\n\s+par tranche de perte prévue.*? : 0 : (.*?) ; moins de 0,1"),
    ("(c) Conduites, tranche moins de 0,1", r"Conduites .*\n\s+par tranche de perte prévue.*? ; moins de 0,1 : (.*?) ; 0,1 à 0,3"),
    ("(c) Conduites, tranche 0,1 à 0,3", r"Conduites .*\n\s+par tranche de perte prévue.*? ; 0,1 à 0,3 : (.*?) ; 0,3 à 0,6"),
    ("(c) Conduites, tranche 0,3 à 0,6", r"Conduites .*\n\s+par tranche de perte prévue.*? ; 0,3 à 0,6 : (.*?) ; 0,6 et plus"),
    ("(c) Conduites, tranche 0,6 et plus", r"Conduites .*\n\s+par tranche de perte prévue.*? ; 0,6 et plus : (.*?)\.\n"),
    ("(c) Conduites : désigné changé (PV-7)", r"Conduites .*\n.*\n\s+désigné changé avant la décision suivante \(PV-7\) : (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("(c) Conduites : arrêts par un corps (prévus, constatés, les deux)", r"Conduites .*\n.*\n.*?arrêts par un corps \(R155\) : (prévus \d+, constatés \d+, prévus et constatés \d+)"),
    ("(c) Conduites : ancienne mesure (tout duel perdu dans 0,9 s)", r"Conduites .*\n.*\n.*?ancienne mesure \(tout duel perdu dans 0,9 s\) : (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("(c) Conduites : ancienne mesure, dont tacle après la décision suivante", r"Conduites .*\n.*\n.*?par un tacle après elle (\d+)"),
    ("(c) Attentes choisies (lot)", r"Attentes \((\d+) choisies"),
    ("(c) Attentes : perte prévue (%)", r"Attentes \(\d+ choisies.*?perte prévue (\d+(?:,\d+)?) %"),
    ("(c) Attentes : perte constatée (par un tacle)", r"Attentes \(\d+ choisies.*?perte constatée \(par un tacle\) (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("(c) Attentes, tranche 0 (prévue → constatée)", r"Attentes .*\n\s+par tranche de perte prévue.*? : 0 : (.*?) ; moins de 0,1"),
    ("(c) Attentes, tranche 0,3 à 0,6", r"Attentes .*\n\s+par tranche de perte prévue.*? ; 0,3 à 0,6 : (.*?) ; 0,6 et plus"),
    ("(c) Attentes, tranche 0,6 et plus", r"Attentes .*\n\s+par tranche de perte prévue.*? ; 0,6 et plus : (.*?)\.\n"),
    ("(d) Ballon repris dans les 3 s après un tir non marqué", r"\(d\) Après un tir non marqué.*?: (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("(e) Passes en boucle", r"\(e\) Boucles de passes.*?: (\d+(?:,\d+)? % \[\d+(?:,\d+)? ; \d+(?:,\d+)?\])"),
    ("(f) Décisions du porteur par match", r"\(f\) Coût, par match : décisions du porteur (\d+(?:,\d+)?)"),
    ("(f) Lieux évalués par match", r"\(f\) Coût, par match : .*?lieux évalués (\d+(?:,\d+)?)"),
    ("(f) Lieux par décision", r"\(f\) Coût, par match : .*?\((\d+(?:,\d+)?) par décision\)"),
    ("(f) Suites évaluées par match", r"suites évaluées (\d+(?:,\d+)?)"),
    ("(f) Chances du même tir par match", r"chances du même tir \(R165\) (\d+(?:,\d+)?)"),
    ("(f) Visées calculées en entier par chance", r"visées calculées en entier par chance (\d+(?:,\d+)?)"),
    ("(f) Duels prévus par match", r"duels prévus (\d+(?:,\d+)?)"),
    ("(f) Duels réglés sans rien dérouler (C4)", r"dont réglés sans rien dérouler \(C4\) (\d+(?:,\d+)?)"),
    ("(f) Passes de suite écartées par la borne (C1)", r"écartées par la borne \(C1\) (\d+(?:,\d+)?)"),
    ("(f) Chances de tir avec une visée lue d'abord (C3)", r"d'un lieu voisin \(C3\) (\d+(?:,\d+)?)"),
    ("(f) Durée du lot", r"Durée de ce lot : (.*?)\."),
]


def relever(chemin):
    texte = open(chemin, encoding="utf-8").read()
    return [(m.group(1) if (m := re.search(motif, texte)) else "absent") for _, motif in MESURES]


if __name__ == "__main__":
    if len(sys.argv) < 2:
        sys.exit("ERREUR : donne au moins un rapport de lot. Exemple : python3 specs/moteur-de-match/calculs/releve_lot_valeur_de_la_possession.py /tmp/lot-e3.txt /tmp/lot-e4.txt")
    colonnes = [relever(c) for c in sys.argv[1:]]
    for i, (nom, _) in enumerate(MESURES):
        print("%-52s | %s" % (nom, " | ".join("%-24s" % c[i] for c in colonnes)))
