#!/usr/bin/env python3
"""Lot 51 : les duels au sol près de la ligne de but finissent-ils en corner dans le réel (Wyscout ouvert 2017-18, cinq championnats) ?

Usage (données en lecture seule, lancer hors du dossier des données) :
    python3 -I specs/moteur-de-match/calculs/duels_et_corners_wyscout_lot_51.py /tmp/wyscout

Un duel au sol près de la ligne de but : « Duel / Ground defending duel » dont la position (x de 0 à 100 dans le sens d'attaque de l'équipe de l'événement ; 0 = sa ligne de but) est de 16 ou moins
(16,8 m), c'est le duel d'un défenseur dans sa zone. L'issue : on saute les événements « Duel » qui suivent immédiatement (le même duel, côté de l'attaquant, ou le duel suivant de la même
séquence) et on regarde le premier autre événement (hors fautes et coups de sifflet) : si c'est « Interruption », on lit la remise qui suit (Free Kick : Corner, Throw in, Goal kick) ;
sinon le jeu continue. Résultat du duel par tag : 703 gagné, 702 neutre, 701 perdu (tags de Wyscout, déjà employés par `duels_wyscout_lot_50.py`).
Ordre de grandeur : Wyscout ne dit pas qui a touché le ballon en dernier.
"""
import json
import math
import sys
from collections import Counter

PAYS = ["England", "France", "Germany", "Italy", "Spain"]


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return (100 * (c - r) / d, 100 * (c + r) / d)


def ligne(nom, k, n):
    lo, hi = wilson(k, n)
    return "  %-62s %6.1f %% [%5.1f ; %5.1f] (%d sur %d)" % (nom, 100 * k / n if n else 0.0, lo, hi, k, n)


def main(dossier):
    equipes_matchs = set()
    duels = []  # (résultat, issue)
    for pays in PAYS:
        with open(f"{dossier}/events_{pays}.json", encoding="utf-8") as f:
            evenements = json.load(f)
        evenements.sort(key=lambda e: (e["matchId"], e["matchPeriod"], e["eventSec"]))
        n = len(evenements)
        for e in evenements:
            equipes_matchs.add((e["matchId"], e["teamId"]))
        for i in range(n):
            e = evenements[i]
            if e["subEventName"] != "Ground defending duel" or not e["positions"] or e["positions"][0]["x"] > 16.0:
                continue
            tags = {t["id"] for t in e["tags"]}
            resultat = "gagné" if 703 in tags else ("perdu" if 701 in tags else "neutre")
            j = i + 1
            while j < n and evenements[j]["eventName"] == "Duel" and evenements[j]["matchId"] == e["matchId"] and evenements[j]["matchPeriod"] == e["matchPeriod"] and evenements[j]["eventSec"] - e["eventSec"] <= 4.0:
                j += 1
            while j < n and (evenements[j]["eventName"] in ("Foul", "Offside") or evenements[j]["subEventName"] == "Whistle") and evenements[j]["matchId"] == e["matchId"]:
                j += 1
            issue = "le jeu continue"
            if j < n and evenements[j]["matchId"] == e["matchId"] and evenements[j]["matchPeriod"] == e["matchPeriod"] and evenements[j]["eventName"] == "Interruption":
                issue = "sortie"
                for k in range(j + 1, min(j + 12, n)):
                    r = evenements[k]
                    if r["matchId"] != e["matchId"] or r["eventSec"] - e["eventSec"] > 90.0:
                        break
                    if r["eventName"] == "Free Kick":
                        issue = {"Corner": "corner", "Throw in": "touche", "Goal kick": "six mètres"}.get(r["subEventName"], "sortie (autre remise)")
                        break
            duels.append((resultat, issue))
    n_eq = len(equipes_matchs)
    print("équipes-matchs : %d ; duels défensifs au sol à 16,8 m ou moins de la ligne de but : %d (%.2f par équipe et par match)" % (n_eq, len(duels), len(duels) / n_eq))
    for res in ("gagné", "neutre", "perdu", None):
        sous = [d for d in duels if res is None or d[0] == res]
        print("\n=== %s : %d duels (%.3f par équipe et par match) ===" % (res or "tous", len(sous), len(sous) / n_eq))
        for issue in ("corner", "touche", "six mètres", "le jeu continue"):
            print(ligne(issue, sum(1 for d in sous if d[1] == issue), len(sous)))
    k = sum(1 for d in duels if d[1] == "corner")
    print("\ncorners qui suivent un duel défensif au sol à 16,8 m ou moins de la ligne : %d, soit %.3f par équipe et par match" % (k, k / n_eq))
    return 0


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    sys.exit(main(sys.argv[1]))
