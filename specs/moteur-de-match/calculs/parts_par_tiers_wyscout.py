#!/usr/bin/env python3
"""Part des passes par direction, dans chaque tiers de départ, dans le vrai football (Wyscout ouvert 2017-18, lot 30, R237).

Usage (données en lecture seule, lancer hors du dossier des données) :
    python3 -I specs/moteur-de-match/calculs/parts_par_tiers_wyscout.py /tmp/wyscout

Mêmes définitions que precision_des_passes_wyscout.py (passe hors centres et passes de la main ; tiers selon le x de départ ; direction
selon le gain en x, en mètres : plus de 10 m avant, moins de -10 m arrière). Ce programme donne, par tiers de départ, la part de
chaque direction et la part de l'ensemble des passes que ce tiers représente. Aucune précision : voir la fiche 10.
"""
import json
import sys
from collections import defaultdict

sys.path.insert(0, __file__.rsplit("/", 1)[0])
from precision_des_passes_wyscout import PAYS, L, tiers, direction  # noqa: E402


def main(dossier):
    n = defaultdict(lambda: defaultdict(int))
    total = 0
    for pays in PAYS:
        with open(f"{dossier}/events_{pays}.json", encoding="utf-8") as f:
            evenements = json.load(f)
        for e in evenements:
            if e["eventName"] != "Pass" or e["subEventName"] in ("Cross", "Hand pass"):
                continue
            tags = {t["id"] for t in e.get("tags", [])}
            pos = e.get("positions", [])
            if len(pos) < 2 or not (1801 in tags or 1802 in tags):
                continue
            n[tiers(pos[0]["x"])][direction((pos[1]["x"] - pos[0]["x"]) * L / 100)] += 1
            total += 1
    print(f"Passes : {total}\n\n| Tiers de départ | Part des passes | arrière | latérale | avant |\n|---|---|---|---|---|")
    for t in sorted(n):
        s = sum(n[t].values())
        cle = lambda d: f"{100 * n[t][d] / s:.1f} %"
        print(f"| {t} | {100 * s / total:.1f} % | {cle('arrière (< -10 m)')} | {cle('latérale (-10 à 10 m)')} | {cle('avant (> 10 m)')} |")


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    main(sys.argv[1])
