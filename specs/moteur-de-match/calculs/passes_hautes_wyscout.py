#!/usr/bin/env python3
"""Part et précision des passes hautes et des passes simples réelles (Wyscout ouvert 2017-18, cinq championnats), lot 29.

Usage (lancer hors du dossier des données, données en lecture seule) :
    python3 -I specs/moteur-de-match/calculs/passes_hautes_wyscout.py /tmp/wyscout

Mêmes définitions que precision_des_passes_wyscout.py (passe = événement « Pass », sans centre ni passe de la main ; précise = tag 1801).
Le sous-événement donne la hauteur : « Simple pass » (au sol ou presque), « High pass » (passe haute), « Launch » (longue balle),
« Smart pass » (passe en profondeur, au sol), « Head pass » (de la tête). Ce programme donne, par longueur et par direction,
la part de chaque sous-événement et sa précision. « Lobée » du moteur correspond à « High pass » et « Launch ».
"""
import json
import math
import sys
from collections import defaultdict

sys.path.insert(0, __file__.rsplit("/", 1)[0])
from precision_des_passes_wyscout import PAYS, L, W, wilson, direction, longueur  # noqa: E402


def main(dossier):
    # classe -> sous-événement -> [précises, total]
    par_long = defaultdict(lambda: defaultdict(lambda: [0, 0]))
    par_dir = defaultdict(lambda: defaultdict(lambda: [0, 0]))
    toutes = defaultdict(lambda: [0, 0])
    total = 0
    for pays in PAYS:
        with open(f"{dossier}/events_{pays}.json", encoding="utf-8") as f:
            events = json.load(f)
        for e in events:
            if e.get("eventName") != "Pass":
                continue
            tags = {t["id"] for t in e.get("tags", [])}
            ok = 1801 in tags
            if not ok and 1802 not in tags:
                continue
            sous = e.get("subEventName")
            if sous in ("Cross", "Hand pass"):
                continue
            pos = e.get("positions", [])
            if len(pos) < 2:
                continue
            dxm, dym = (pos[1]["x"] - pos[0]["x"]) * L / 100, (pos[1]["y"] - pos[0]["y"]) * W / 100
            d = math.hypot(dxm, dym)
            groupe = "lobée (haute ou longue balle)" if sous in ("High pass", "Launch") else "au sol et autres"
            for table, cle in ((par_long, longueur(d)), (par_dir, direction(dxm))):
                table[cle][groupe][0] += ok
                table[cle][groupe][1] += 1
            toutes[groupe][0] += ok
            toutes[groupe][1] += 1
            total += 1
    print(f"# Passes hautes réelles (Wyscout ouvert), {total} passes hors centres\n")
    for titre, table in (("Par longueur", par_long), ("Par direction", par_dir)):
        print(f"### {titre}\n\n| Classe | Passes | Part lobée | Précision lobée | Wilson 95 % | Précision au sol et autres |\n|---|---|---|---|---|---|")
        for cle in sorted(table):
            lob = table[cle]["lobée (haute ou longue balle)"]
            sol = table[cle]["au sol et autres"]
            n = lob[1] + sol[1]
            lo, hi = wilson(*lob)
            print(f"| {cle} | {n} | {100 * lob[1] / n:.1f} % | {100 * lob[0] / max(lob[1], 1):.1f} % | {lo:.1f} à {hi:.1f} | {100 * sol[0] / max(sol[1], 1):.1f} % |")
        print()
    lob = toutes["lobée (haute ou longue balle)"]
    print(f"Part lobée de toutes les passes : {100 * lob[1] / total:.1f} % ; précision lobée {100 * lob[0] / lob[1]:.1f} %")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "/tmp/wyscout")
