#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Compteur de la tâche 2.2g (2026-12-13, sous R59, « Le contrôle raté devient un geste ») : les contrôles d'un journal
de match. Un SIGNAL, pas une cible : il sert à voir ce que la nouvelle chance de rater change, rien d'autre.

Ce qu'il compte :
  - les RÉCEPTIONS du partenaire visé, selon la définition commune avec Wyscout (sous R59) : une passe d'issue
    « recue » dont « touche_par » est le joueur visé ; le contrôle de ce joueur au pas « pas_fin » ; ratée si son
    issue est « rate ». Ventilées par « cause » quand le journal porte ce champ (il date de la tâche 2.2g) ;
  - à part, le premier contact d'un partenaire NON visé ;
  - les REPRISES de nature « interception » (ballon venu d'un adversaire), ratées ou non, séparées en « surpris »
    (champ « surprise » plus grand que zéro) et « préparé » quand le journal porte ce champ ;
  - les tirs, par issue, et les buts.

Commande, depuis la racine du dépôt (après « cd jeu && ./simu match --graine 42 ») :
    python3 specs/moteur-de-match/calculs/controles_du_match.py jeu/sorties/matchs/match-42.journal.jsonl
Pour les passes coupées en route : specs/moteur-de-match/calculs/passes_coupees.py, même argument.
"""
import collections
import json
import sys


def part(n, d):
    return "%d sur %d (%s %%)" % (n, d, ("%.1f" % (100.0 * n / d)).replace(".", ",")) if d else "0 sur 0"


def main():
    if len(sys.argv) != 2:
        print("Il manque le journal du match.\nExemple : python3 specs/moteur-de-match/calculs/controles_du_match.py "
              "jeu/sorties/matchs/match-42.journal.jsonl")
        return 1
    evenements = [d for d in (json.loads(l) for l in open(sys.argv[1], encoding="utf-8")) if d.get("type") == "evenement"]
    controles = {}
    for d in evenements:
        if d["genre"] == "controle":
            controles.setdefault((d["pas"], d["equipe"], d["joueur"]), d)
    tous = [d for d in evenements if d["genre"] == "controle"]
    avec_cause = any("cause" in d for d in tous)

    vises, vises_rates, causes = 0, 0, collections.Counter()
    non_vises, non_vises_rates = 0, 0
    for d in evenements:
        if d["genre"] != "passe" or d.get("issue") != "recue" or not d.get("touche_par"):
            continue
        tp = d["touche_par"]
        c = controles.get((d["pas_fin"], tp["equipe"], tp["numero"]))
        if c is None or c.get("nature") != "reception":
            continue
        rate = c["issue"] == "rate"
        if tp["equipe"] == d["equipe"] and tp["numero"] == d.get("vise"):
            vises += 1
            if rate:
                vises_rates += 1
                causes[c.get("cause", "non écrite")] += 1
        elif tp["numero"] != d["joueur"]:
            non_vises += 1
            non_vises_rates += rate

    print("contrôles : %d, dont ratés %s" % (len(tous), part(sum(1 for d in tous if d["issue"] == "rate"), len(tous))))
    print("réceptions ratées du partenaire visé (définition commune) : %s" % part(vises_rates, vises))
    if avec_cause:
        print("  par cause : %s" % (", ".join("%s %d" % (k, v) for k, v in sorted(causes.items())) or "aucun raté"))
    else:
        print("  par cause : le journal ne porte pas le champ « cause » (il date d'avant la tâche 2.2g)")
    print("premier contact d'un partenaire non visé, raté : %s" % part(non_vises_rates, non_vises))

    reprises = [d for d in tous if d.get("nature") == "interception"]
    print("reprises de nature « interception », ratées : %s" % part(sum(1 for d in reprises if d["issue"] == "rate"), len(reprises)))
    if avec_cause:
        for nom, garde in (("surpris", lambda d: d.get("surprise", 0) > 0), ("préparé", lambda d: not d.get("surprise", 0) > 0)):
            lot = [d for d in reprises if garde(d)]
            print("  %s : %s" % (nom, part(sum(1 for d in lot if d["issue"] == "rate"), len(lot))))
    else:
        print("  surpris / préparé : le journal ne porte pas le champ « surprise »")

    tirs = collections.Counter(d.get("issue") for d in evenements if d["genre"] == "tir")
    print("tirs : %d (%s)" % (sum(tirs.values()), ", ".join("%s %d" % (k, v) for k, v in sorted(tirs.items(), key=str))))
    buts = collections.Counter(d.get("pour") for d in evenements if d["genre"] == "but" and d.get("issue") == "valide")
    print("buts : %d (%s)" % (sum(buts.values()), ", ".join("%s %d" % (k, v) for k, v in sorted(buts.items(), key=str))))
    return 0


if __name__ == "__main__":
    sys.exit(main())
