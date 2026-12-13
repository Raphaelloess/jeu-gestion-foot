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

Ajout de la tâche 2.2h (2026-12-13, sous R57, « Le receveur visé n'attend pas ») : parmi les passes coupées qui ont un
point visé, celles PERDUES DERRIÈRE LE RECEVEUR sont comptées à part des VRAIES INTERCEPTIONS. Perdue derrière le
receveur : le contact adverse (« arrivee ») est au-delà du point visé, c'est-à-dire que sa distance au passeur, mesurée
le long de la droite passeur → point visé, dépasse la distance du passeur au point visé. Le ballon a donc dépassé
l'endroit où le receveur devait le prendre sans que celui-ci l'ait touché : ce n'est pas un adversaire qui a coupé la
ligne, c'est le receveur qui n'y était pas. Vraie interception : contact adverse avant le point visé, ou juste dessus.
Repère du match 42 juste avant la tâche 2.2h (bd6c.7c62.ec9c) : écrit dans jeu/LISEZMOI.md, section de la tâche 2.2h.
"""
import collections
import json
import math
import sys

if len(sys.argv) != 2:
    print("Il manque le journal du match.\nExemple : python3 specs/moteur-de-match/calculs/passes_coupees.py "
          "jeu/sorties/matchs/match-42.journal.jsonl")
    sys.exit(1)


def derriere_le_receveur(d):
    """Vrai, faux, ou None si la passe n'a pas de point visé (ou un point visé sur le passeur)."""
    p, v, a = d.get("position"), d.get("point_vise"), d.get("arrivee")
    if not p or not v or not a:
        return None
    longueur = math.hypot(v[0] - p[0], v[1] - p[1])
    if longueur <= 0.0:
        return None
    le_long = ((a[0] - p[0]) * (v[0] - p[0]) + (a[1] - p[1]) * (v[1] - p[1])) / longueur
    return le_long > longueur


total = 0
par_trajectoire = collections.Counter()
coupees = collections.Counter()
lieu = collections.Counter()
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
        derriere = derriere_le_receveur(d)
        if derriere is not None:
            lieu[(d.get("trajectoire"), "derrière" if derriere else "avant")] += 1
            lieu[(d.get("trajectoire"), "derrière" if derriere else "avant", moment)] += 1
print("passes : %d (%s)" % (total, ", ".join("%s %d" % (k, v) for k, v in sorted(par_trajectoire.items(), key=str))))
print("coupées par l'adversaire : %d, dont au départ %d et en route %d"
      % (coupees["au départ"] + coupees["en route"], coupees["au départ"], coupees["en route"]))
for moment in ("au départ", "en route"):
    print("  %s : %s" % (moment, ", ".join("%s %d" % (k[1], v) for k, v in sorted(coupees.items(), key=str) if isinstance(k, tuple) and k[0] == moment)))
print("passes coupées qui ont un point visé, selon l'endroit du contact adverse (tâche 2.2h) :")
for trajectoire in sorted({k[0] for k in lieu}, key=str):
    n_derriere, n_avant = lieu[(trajectoire, "derrière")], lieu[(trajectoire, "avant")]
    print("  %s : perdues derrière le receveur %d (au départ %d, en route %d) ; vraies interceptions %d (au départ %d, en route %d)"
          % (trajectoire, n_derriere, lieu[(trajectoire, "derrière", "au départ")], lieu[(trajectoire, "derrière", "en route")],
             n_avant, lieu[(trajectoire, "avant", "au départ")], lieu[(trajectoire, "avant", "en route")]))
