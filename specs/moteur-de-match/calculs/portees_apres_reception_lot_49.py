#!/usr/bin/env python3
"""Lot 49 : que fait le receveur du ballon avant de le rejouer ? Pour chaque passe précise (centres et remises exclus), l'événement suivant de la MÊME équipe (passe, tir ou dégagement ; les gestes neutres, donc les
conduites écrites par le moteur, sont sautés des deux côtés) : la distance de l'arrivée de la passe au départ de cet événement (le ballon porté, en mètres), le temps entre le départ de la passe et celui de
l'événement suivant (secondes), et l'événement suivant lui-même. Le réel (Wyscout ouvert 2017-18, 1 826 matchs) et le moteur ont la même définition.

Usage (lancer hors du dossier des données) :
  python3 -I specs/moteur-de-match/calculs/portees_apres_reception_lot_49.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/portees_apres_reception_lot_49.py moteur journal1.jsonl [journal2.jsonl ...]

La suite est coupée (rien n'est compté) si un événement de l'autre équipe, une remise, une interruption, une faute ou un hors-jeu vient avant l'événement suivant de l'équipe. Le tiers est celui de l'arrivée de la passe
(repère de l'équipe, x < -17,5 : défensif ; < 17,5 : milieu ; sinon offensif). Sorties : par tiers, le nombre de suites par équipe et par match, la distance portée (médiane, quartiles, 90e centile, part de plus de
10 m), le temps (médiane, quartiles) et la part de chaque événement suivant ; puis la même chose pour une passe qui vient de l'arrière (la passe d'arrivée est vers l'arrière) ou non.
"""
import importlib.util
import json
import math
import os
import sys
from collections import Counter, defaultdict

ICI = os.path.dirname(os.path.abspath(__file__))
_spec = importlib.util.spec_from_file_location("l48", os.path.join(ICI, "entrees_dans_la_zone_lot_48.py"))
L = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(L)
L47 = L.L47
TIERS = (("defensif", -1e9, -17.5), ("milieu", -17.5, 17.5), ("offensif", 17.5, 1e9))


def centile(v, q):
    if not v:
        return float("nan")
    v = sorted(v)
    k = (len(v) - 1) * q
    a = int(k)
    b = min(a + 1, len(v) - 1)
    return v[a] + (v[b] - v[a]) * (k - a)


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


def suites(per):
    """(tiers d'arrivée -> liste de (distance, temps, suivant, vers_l_avant_de_la_passe))."""
    sortie = defaultdict(list)
    for norm in per:
        for i, e in enumerate(norm):
            if e["genre"] != "passe" or e["centre"] or not e["ok"] or e["x1"] is None:
                continue
            for e2 in norm[i + 1:]:
                g = e2["genre"]
                if g == "neutre":
                    continue
                if e2["equipe"] != e["equipe"] or g not in ("passe", "tir", "degagement"):
                    break
                if g == "passe" and e2["x1"] is None:
                    break
                d = math.hypot(e2["x0"] - e["x1"], e2["y0"] - e["y1"])
                dx = e["x1"] - e["x0"]
                sortie[e["x1"]].append((d, e2["t"] - e["t"], g, "avant" if dx > 5 else ("arriere" if dx < -5 else "lat")))
                break
    return sortie


def main():
    mode = sys.argv[1]
    per, n = lire(mode, sys.argv[2:])
    s = suites(per)
    em = 2 * n
    print(f"{mode} : {n} matchs")
    for nom, a, b in TIERS:
        lots = [v for x, vs in s.items() if a <= x < b for v in vs]
        ds = [v[0] for v in lots]
        ts = [v[1] for v in lots]
        suiv = Counter(v[2] for v in lots)
        tot = max(len(lots), 1)
        print(f"  arrivee en tiers {nom} : {len(lots) / em:.2f} suites par equipe et par match")
        print(f"      distance portee : mediane {centile(ds, .5):.1f} m, quartiles {centile(ds, .25):.1f} et {centile(ds, .75):.1f}, 90e centile {centile(ds, .9):.1f} m, plus de 10 m : {100 * sum(1 for d in ds if d > 10) / tot:.1f} %")
        print(f"      temps jusqu'a l'evenement suivant : mediane {centile(ts, .5):.1f} s, quartiles {centile(ts, .25):.1f} et {centile(ts, .75):.1f}, 90e centile {centile(ts, .9):.1f} s, 95e centile {centile(ts, .95):.1f} s, plus de 6 s : {100 * sum(1 for t in ts if t > 6) / tot:.1f} %")
        print("      evenement suivant : " + " ; ".join(f"{k} {100 * v / tot:.1f} %" for k, v in suiv.most_common()))
        for dr in ("avant", "lat", "arriere"):
            sous = [v for v in lots if v[3] == dr]
            if sous:
                print(f"      apres une passe {dr} ({len(sous) / em:.2f}) : distance portee mediane {centile([v[0] for v in sous], .5):.1f} m, temps median {centile([v[1] for v in sous], .5):.1f} s, suivante = passe {100 * sum(1 for v in sous if v[2] == 'passe') / len(sous):.1f} %")


if __name__ == "__main__":
    main()
