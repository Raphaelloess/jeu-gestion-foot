#!/usr/bin/env python3
"""Lot 58 : les trois minutes du jugement de Raphaël (31/12), lues sur un journal (graine 1) : action 1 (perte de balle du 7 de B, pas 25570 à 25730), action 2 (le corner, pas 27140 à 27195),
action 3 (le but de A9, pas 28990 à 29020). Écrit les lignes « controle », « passe », « centre », « tir », « duel », « but », « remise_en_jeu » de chaque fenêtre.
Lancer : python3 -I trois_minutes_lot_58.py match-1.journal.jsonl"""
import json
import sys

FENETRES = [("action 1, perte de balle du 7 de B (but de A au pas 25721)", 25570, 25730), ("action 2, le corner (but contre son camp au pas 27189)", 27140, 27195), ("action 3, but de A9 (pas 29016)", 28990, 29020)]
GENRES = {"controle", "passe", "centre", "tir", "duel", "but", "remise_en_jeu", "tete"}
CHAMPS = ("issue", "nature", "vitesse", "hauteur", "pression", "chance_rate", "cause", "trajectoire", "touche_par", "pas_fin", "declencheur", "sorte", "remise", "pour")


def minute(pas):
    s = pas / 10.0
    return "%d:%04.1f" % (int(s // 60), s % 60)


evenements = []
with open(sys.argv[1], encoding="utf-8") as f:
    for ligne in f:
        d = json.loads(ligne)
        if d.get("type") == "evenement" and d.get("genre") in GENRES:
            evenements.append(d)
for titre, a, b in FENETRES:
    print("==", titre, "(pas %d à %d, %s à %s)" % (a, b, minute(a), minute(b)))
    for e in evenements:
        if a <= e["pas"] <= b:
            champs = " ".join("%s=%s" % (k, json.dumps(e[k], ensure_ascii=False)) for k in CHAMPS if k in e)
            print("  pas %d (%s) %s %s%s %s" % (e["pas"], minute(e["pas"]), e["genre"], e.get("equipe", ""), e.get("joueur", ""), champs))
