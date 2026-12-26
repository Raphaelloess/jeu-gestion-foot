#!/usr/bin/env python3
"""Part des passes réelles qui sont interceptées (Wyscout ouvert 2017-18, lot 30, R239 : repère du moteur).

Usage (données en lecture seule, lancer hors du dossier des données) :
    python3 -I specs/moteur-de-match/calculs/interceptions_wyscout.py /tmp/wyscout

Passe : événement « Pass » hors centres et passes de la main, tag 1801 (précise) ou 1802 (imprécise). Interceptée : une passe imprécise dont
l'événement suivant (3 s au plus, même période) est d'un joueur de l'AUTRE équipe et porte le tag 1401 (interception). C'est un minimum :
Wyscout ne pose pas toujours ce tag (un ballon repris par un duel n'est pas compté).
Ce que les données ne disent PAS : où sur la ligne de passe le défenseur a touché le ballon. La position de l'événement suivant est celle du
ballon, c'est-à-dire la fin de la passe ; elle ne donne pas la position du défenseur. Aucune mesure de la distance au passeur n'est possible
avec ces données (essayé le 2026-12-26 : la fraction « le long de la passe » sort à 1,00 pour toutes).
"""
import json
import sys
from collections import defaultdict

PAYS = ["England", "France", "Germany", "Italy", "Spain"]


def main(dossier):
    total = ratees = interceptees = 0
    for pays in PAYS:
        with open(f"{dossier}/events_{pays}.json", encoding="utf-8") as f:
            evenements = json.load(f)
        par_periode = defaultdict(list)
        for e in evenements:
            par_periode[(e["matchId"], e["matchPeriod"])].append(e)
        for liste in par_periode.values():
            liste.sort(key=lambda e: (e["eventSec"], e["id"]))
            for i, e in enumerate(liste[:-1]):
                if e["eventName"] != "Pass" or e["subEventName"] in ("Cross", "Hand pass"):
                    continue
                tags = {t["id"] for t in e.get("tags", [])}
                if 1801 in tags:
                    total += 1
                elif 1802 in tags:
                    total += 1
                    ratees += 1
                    s = liste[i + 1]
                    if s["teamId"] != e["teamId"] and s["eventSec"] - e["eventSec"] <= 3.0 and 1401 in {t["id"] for t in s.get("tags", [])}:
                        interceptees += 1
    print(f"Passes : {total} ; imprécises : {ratees} ({100 * ratees / total:.1f} %) ; interceptées (tag 1401 de l'événement suivant, 3 s) : "
          f"{interceptees} ({100 * interceptees / total:.1f} % des passes, {100 * interceptees / ratees:.1f} % des imprécises)")


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    main(sys.argv[1])
