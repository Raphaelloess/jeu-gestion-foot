#!/usr/bin/env python3
"""Lot 47 : les passes d'une zone à la zone (départ ET arrivée à moins de 25 m du but) : longueur, gain, réussite, retours au passeur. Réel et moteur, même définition, aucune cible.

Usage (lancer hors du dossier des données, données en lecture seule) :
  python3 -I specs/moteur-de-match/calculs/passes_de_la_zone_lot_47.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/passes_de_la_zone_lot_47.py moteur journal1.jsonl [journal2.jsonl ...]

Les événements sont ceux de sequences_dans_la_zone_lot_47.py (centres exclus). Sorties, par équipe et par match :
  A. les passes de la zone selon la longueur (moins de 2 m, 2 à 3, 3 à 5, 5 à 10, 10 à 20, 20 m et plus) ; leur réussite pour moins de 10 m et 10 m et plus ;
  B. les passes de la zone de moins de 5 m, et de 5 m et plus, selon le gain de distance au but (au plus 0, de 0 à 3 m, 3 m et plus) ;
  C. les RETOURS : une passe précise A, suivie dans les 3 s (heure du début à heure du début) par une passe de la même équipe qui arrive à moins de 3 m du point de départ de la première et qui part
     à moins de 4 m de son arrivée (l'identité du receveur n'est pas dans le réel : on lit les lieux). Sur tout le terrain, puis pour les paires de passes dont la première va de la zone à la zone ;
     le délai médian et le dixième centile du délai entre les deux passes.
"""
import json
import math
import sys
from collections import Counter, defaultdict

sys.path.insert(0, __file__.rsplit("/", 1)[0])
from sequences_dans_la_zone_lot_47 import FICHIERS, dist_but, evenements_moteur, evenements_reel  # noqa: E402

CLASSES = [(0, 2, "moins de 2 m"), (2, 3, "2 a 3 m"), (3, 5, "3 a 5 m"), (5, 10, "5 a 10 m"), (10, 20, "10 a 20 m"), (20, 1e9, "20 m et plus")]


def zz(e):
    return e["genre"] == "passe" and not e["centre"] and dist_but(e["x0"], e["y0"]) < 25.0 and dist_but(e["x1"], e["y1"]) < 25.0


def longueur(e):
    return math.hypot(e["x1"] - e["x0"], e["y1"] - e["y0"])


def gain(e):
    return dist_but(e["x0"], e["y0"]) - dist_but(e["x1"], e["y1"])


def afficher(titre, periodes, equipes_matchs):
    print(titre)
    c, ok = Counter(), Counter()
    g = Counter()
    n_zz = 0
    paires = retours = paires_zone = retours_zone = 0
    delais = []
    for evs in periodes:
        ps = [e for e in evs if e["genre"] == "passe" and not e["centre"]]
        for e in ps:
            if not zz(e):
                continue
            n_zz += 1
            d = longueur(e)
            for lo, hi, nom in CLASSES:
                if lo <= d < hi:
                    c[nom] += 1
                    ok[nom] += 1 if e["ok"] else 0
            k = "moins de 5 m" if d < 5 else "5 m et plus"
            gc = "gain au plus 0" if gain(e) <= 0 else ("gain de 0 a 3 m" if gain(e) < 3 else "gain de 3 m et plus")
            g[(k, gc)] += 1
        for a, b in zip(ps, ps[1:]):
            if not a["ok"] or a["equipe"] != b["equipe"]:
                continue
            dt = b["t"] - a["t"]
            if dt > 3.0:
                continue
            paires += 1
            en_zone = zz(a)
            paires_zone += 1 if en_zone else 0
            if math.hypot(b["x1"] - a["x0"], b["y1"] - a["y0"]) < 3.0 and math.hypot(b["x0"] - a["x1"], b["y0"] - a["y1"]) < 4.0:
                retours += 1
                retours_zone += 1 if en_zone else 0
                delais.append(dt)
    em = equipes_matchs
    print(f"A. passes d'une zone a la zone (sans centres) : {n_zz / em:.2f} par equipe et par match")
    for lo, hi, nom in CLASSES:
        print(f"   {nom} : {c[nom] / em:.2f} par equipe et par match, reussies {100 * ok[nom] / max(c[nom], 1):.1f} %")
    p10 = sum(c[n] for n in ("moins de 2 m", "2 a 3 m", "3 a 5 m", "5 a 10 m"))
    r10 = sum(ok[n] for n in ("moins de 2 m", "2 a 3 m", "3 a 5 m", "5 a 10 m"))
    print(f"   moins de 10 m : {p10 / em:.2f} par equipe et par match, reussies {100 * r10 / max(p10, 1):.1f} % ; 10 m et plus : {(n_zz - p10) / em:.2f}, "
          f"reussies {100 * (sum(ok.values()) - r10) / max(n_zz - p10, 1):.1f} %")
    print("B. selon la longueur et le gain de distance au but :")
    for k in ("moins de 5 m", "5 m et plus"):
        print("   " + k + " : " + " ; ".join(f"{gc} {g[(k, gc)] / em:.2f}" for gc in ("gain au plus 0", "gain de 0 a 3 m", "gain de 3 m et plus")))
    delais.sort()
    med = delais[len(delais) // 2] if delais else float("nan")
    p10d = delais[len(delais) // 10] if delais else float("nan")
    print(f"C. retours : passes precises suivies d'une passe de la meme equipe dans les 3 s : {paires / em:.1f} par equipe et par match ; retours {retours / em:.2f} ({100 * retours / max(paires, 1):.1f} %) ; "
          f"delai median {med:.2f} s, dixieme centile {p10d:.2f} s")
    print(f"   paires dont la premiere passe va de la zone a la zone : {paires_zone / em:.2f} ; retours : {retours_zone / em:.2f} ({100 * retours_zone / max(paires_zone, 1):.1f} %)")


def reel(dossier):
    periodes, matchs = [], 0
    for nom in FICHIERS:
        par_periode = defaultdict(list)
        for e in json.load(open(f"{dossier}/events_{nom}.json")):
            par_periode[(e["matchId"], e["matchPeriod"])].append(e)
        matchs += len({m for m, _ in par_periode})
        for (m, p), evs in par_periode.items():
            if p in ("1H", "2H"):
                evs.sort(key=lambda e: (e["eventSec"], e["id"]))
                periodes.append(evenements_reel(evs))
    afficher(f"REEL : {matchs} matchs Wyscout", periodes, 2 * matchs)


def moteur(chemins):
    periodes = []
    for chemin in chemins:
        periodes += evenements_moteur(chemin)
    afficher(f"MOTEUR : {len(chemins)} matchs", periodes, 2 * len(chemins))


if __name__ == "__main__":
    if len(sys.argv) == 3 and sys.argv[1] == "reel":
        reel(sys.argv[2])
    elif len(sys.argv) >= 3 and sys.argv[1] == "moteur":
        moteur(sys.argv[2:])
    else:
        print(__doc__)
