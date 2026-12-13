#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Compteur de la tâche 2.2e (2026-12-13) : les passes coupées par l'adversaire dans un journal de match, « au départ »
(premier contact au plus 0,4 s après la frappe : pas_fin − pas ≤ 4, la définition du diagnostic du CEO du 2026-12-13 ;
le compteur de la tâche 2.2, étape 3, s'arrête à 3) et « en route » (plus de 0,4 s après la frappe). Une passe coupée : ligne « passe » (toute trajectoire) d'issue « interceptee » ou
« contree », touchée par un joueur de l'autre équipe. Un SIGNAL, pas une cible : il sert à voir si la réaction de
0,7 s change le nombre de passes coupées, rien d'autre.

Commande, depuis la racine du dépôt (après « cd jeu && ./simu match --graine 42 ») :
    python3 specs/moteur-de-match/calculs/passes_coupees.py jeu/sorties/matchs/match-42.journal.jsonl
Repère (diagnostic du CEO, journal d'avant la tâche 2.2e, af5d.9893.72f2) : 454 coupées, dont 321 en route.
"""
import collections
import json
import sys

total = 0
par_trajectoire = collections.Counter()
coupees = collections.Counter()
for ligne in open(sys.argv[1], encoding="utf-8"):
    d = json.loads(ligne)
    if d.get("type") != "evenement" or d.get("genre") != "passe":
        continue
    total += 1
    par_trajectoire[d.get("trajectoire")] += 1
    tp = d.get("touche_par")
    if d.get("issue") in ("interceptee", "contree") and tp and tp.get("equipe") != d.get("equipe"):
        moment = "au départ" if d["pas_fin"] - d["pas"] <= 4 else "en route"
        coupees[moment] += 1
        coupees[(moment, d.get("trajectoire"))] += 1
print("passes : %d (%s)" % (total, ", ".join("%s %d" % (k, v) for k, v in sorted(par_trajectoire.items(), key=str))))
print("coupées par l'adversaire : %d, dont au départ %d et en route %d"
      % (coupees["au départ"] + coupees["en route"], coupees["au départ"], coupees["en route"]))
for moment in ("au départ", "en route"):
    print("  %s : %s" % (moment, ", ".join("%s %d" % (k[1], v) for k, v in sorted(coupees.items(), key=str) if isinstance(k, tuple) and k[0] == moment)))
