#!/usr/bin/env python3
"""Lot 40 : les passes du jeu par tiers du terrain (tiers de départ vu du sens d'attaque), par équipe et par match, et leur précision.

Usage : python3 -I specs/moteur-de-match/calculs/passes_par_tiers_lot_40.py journal1.jsonl [journal2.jsonl ...]
        python3 -I specs/moteur-de-match/calculs/passes_par_tiers_lot_40.py --wyscout /tmp/wyscout     (le réel : Wyscout ouvert 2017-18, cinq championnats)

Passes du jeu = lignes « passe » du journal, remise « non » (ni centres, ni coups de pied arrêtés) ; tiers de départ = distance à sa propre ligne de but : moins de 35 m
(défensif), 35 à 70 m (médian), plus de 70 m (offensif) ; « reçue » = issue « recue ». Le réel (mêmes définitions que precision_des_passes_wyscout.py) : passes hors centres
et hors passes de la main, précise = tag 1801, tiers selon le x de départ (0 à 100). Intervalles de Wilson à 95 %. Rien n'est jugé.
"""
import json
import sys
from collections import Counter

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402

NOMS = ["tiers défensif", "tiers médian", "tiers offensif"]


def classe(u):
    return 0 if u < 35.0 else (1 if u < 70.0 else 2)


def moteur(chemins):
    c = Counter()
    for chemin in chemins:
        sens = {}
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if not ligne.startswith('{"type":"evenement"'):
                    continue
                e = json.loads(ligne)
                if e["genre"] == "debut_de_periode":
                    sens[e["pas"]] = e["sens"]
                elif e["genre"] == "passe" and e.get("remise") == "non" and e.get("point_vise"):
                    s = None
                    for p in sorted(sens):
                        if p <= e["pas"]:
                            s = sens[p][e["equipe"]]
                    u = 52.5 + s * e["position"][0]
                    k = classe(u)
                    c[k] += 1
                    c[(k, "ok")] += e["issue"] == "recue"
    afficher(c, 2 * len(chemins), "moteur")


def reel(dossier):
    c = Counter()
    equipes_matchs = set()
    for pays in ["England", "France", "Germany", "Italy", "Spain"]:
        with open(f"{dossier}/events_{pays}.json", encoding="utf-8") as f:
            events = json.load(f)
        for e in events:
            equipes_matchs.add((e["matchId"], e["teamId"]))
            if e.get("eventName") != "Pass" or e.get("subEventName") in ("Cross", "Hand pass"):
                continue
            tags = {t["id"] for t in e.get("tags", [])}
            if 1801 not in tags and 1802 not in tags:
                continue
            x = e["positions"][0]["x"]
            k = 0 if x < 100 / 3 else (1 if x < 200 / 3 else 2)
            c[k] += 1
            c[(k, "ok")] += 1801 in tags
    afficher(c, len(equipes_matchs), "réel (Wyscout)")


def afficher(c, n, titre):
    total = sum(c[k] for k in range(3))
    print(f"{titre} : {total / n:.1f} passes par équipe et par match ({n} équipes-matchs)")
    for k in range(3):
        lo, hi = pm.wilson(c[(k, "ok")], c[k])
        print(f"  {NOMS[k]} : {c[k] / n:.1f} ({100 * c[k] / total:.1f} % des passes), précises {100 * c[(k, 'ok')] / c[k]:.1f} % [{lo:.1f} ; {hi:.1f}]")


if __name__ == "__main__":
    if sys.argv[1] == "--wyscout":
        reel(sys.argv[2])
    else:
        moteur(sys.argv[1:])
