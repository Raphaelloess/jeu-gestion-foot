#!/usr/bin/env python3
"""Lot 49 : où commencent les séquences de possession, combien de passes elles comptent, jusqu'où elles montent (réel et moteur, même définition de la séquence : celle du lot 47, `sequences_dans_la_zone_lot_47.py`).

Usage (lancer hors du dossier des données) :
  python3 -I specs/moteur-de-match/calculs/possessions_par_tiers_lot_49.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/possessions_par_tiers_lot_49.py moteur journal1.jsonl [journal2.jsonl ...]

Le tiers de départ d'une séquence est celui de son premier événement (repère de l'équipe : x < -17,5 : défensif ; < 17,5 : milieu ; sinon offensif). Pour chaque tiers de départ : le nombre de séquences par équipe et par
match, leur nombre moyen de passes (centres exclus, remises exclues), la part qui dure plus de 3 passes (au moins quatre passes), la part qui atteint le tiers offensif (un événement qui y commence, ou une passe précise qui y
arrive), et le nombre de passes jouées avant la première arrivée dans le tiers offensif. Puis les passes par séquence qui ne quittent jamais leur tiers de départ.
"""
import importlib.util
import json
import os
import sys
from collections import Counter, defaultdict

ICI = os.path.dirname(os.path.abspath(__file__))
_spec = importlib.util.spec_from_file_location("l48", os.path.join(ICI, "entrees_dans_la_zone_lot_48.py"))
L = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(L)
L47 = L.L47
NOMS = ("defensif", "milieu", "offensif")


def tiers(x):
    return 0 if x < -17.5 else (1 if x < 17.5 else 2)


def lire(mode, args):
    per, n = [], 0
    if mode == "moteur":
        for ch in args:
            ps, _ = L.lire_moteur(ch)
            per += ps
            n += 1
    else:
        for nom in L47.FICHIERS:
            pm = defaultdict(list)
            for e in json.load(open(f"{args[0]}/events_{nom}.json")):
                pm[(e["matchId"], e["matchPeriod"])].append(e)
            n += len({m for m, _ in pm})
            for (m, p), evs in pm.items():
                if p not in ("1H", "2H"):
                    continue
                evs.sort(key=lambda e: (e["eventSec"], e["id"]))
                per.append(L.evenements_reel(evs))
    return per, n


def main():
    mode = sys.argv[1]
    per, n = lire(mode, sys.argv[2:])
    em = 2 * n
    nb = Counter()
    passes = Counter()
    longues = Counter()
    montent = Counter()
    passes_avant_montee = Counter()
    restent = Counter()
    passes_qui_restent = Counter()
    par_depart = Counter()
    for norm in per:
        for equipe, evs, raison, fin in L47.sequences(norm):
            premier = next((e for e in evs if e["x0"] is not None), None)
            if premier is None:
                continue
            t0 = tiers(premier["x0"])
            k = (t0, premier["genre"] == "remise")
            nb[k] += 1
            ps = [e for e in evs if e["genre"] == "passe" and not e["centre"]]
            passes[k] += len(ps)
            longues[k] += len(ps) >= 4
            nb_avant = 0
            monte = False
            for e in evs:
                if e["x0"] is not None and tiers(e["x0"]) == 2 and e["genre"] != "remise":
                    monte = True
                    break
                if e["genre"] == "passe" and e["x1"] is not None and e["ok"] and tiers(e["x1"]) == 2:
                    nb_avant += 1
                    monte = True
                    break
                if e["genre"] == "passe" and not e["centre"]:
                    nb_avant += 1
            if monte:
                montent[k] += 1
                passes_avant_montee[k] += nb_avant
            else:
                restent[k] += 1
    print(f"{mode} : {n} matchs ; sequences par equipe et par match, selon le tiers de depart et selon que la sequence ouvre sur une remise en jeu")
    for t0 in range(3):
        for remise in (False, True):
            k = (t0, remise)
            m = max(nb[k], 1)
            print(f"  depart {NOMS[t0]:9s} {'remise' if remise else 'jeu   '} : {nb[k] / em:6.2f} sequences ; passes par sequence {passes[k] / m:5.2f} ; au moins 4 passes {100 * longues[k] / m:5.1f} % ; "
                  f"atteint le tiers offensif {100 * montent[k] / m:5.1f} % ; passes avant d'y arriver {passes_avant_montee[k] / max(montent[k], 1):5.2f}")
    tot = sum(nb.values())
    print(f"  total : {tot / em:.2f} sequences par equipe et par match ; passes {sum(passes.values()) / em:.2f}")
    for t0 in range(3):
        k = nb[(t0, False)] + nb[(t0, True)]
        print(f"  part des sequences qui commencent dans le tiers {NOMS[t0]} : {100 * k / tot:.1f} %")


if __name__ == "__main__":
    main()
