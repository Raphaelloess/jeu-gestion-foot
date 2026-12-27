#!/usr/bin/env python3
"""Lot 43. Duels au sol offensifs (les « dribbles ») dans le vrai football : combien, où, et combien finissent par une perte du ballon (Wyscout ouvert 2017-18).

Usage (données en lecture seule, lancer hors du dossier des données) :
    python3 -I specs/moteur-de-match/calculs/duels_et_dribbles_wyscout_lot_43.py /tmp/wyscout

Définitions (les tags sont ceux de Wyscout) : un duel offensif au sol = événement « Duel », sous-événement « Ground attacking duel » ; issue : tag 703 gagné, 702 neutre, 701 perdu ;
tag 504 ou 503 : dribble (« take on » à droite ou à gauche) ; tag 1801 / 1802 : duel réussi / raté pour le dribble ; zone : le x de départ vu de l'équipe (0 = son but, 100 = le but adverse),
par tiers (0 à 33, 33 à 66, 66 à 100). Cinq championnats (l'Euro 2016 et la Coupe du monde 2018 sont exclus, comme aux fiches 09c et 10).
Sortie : par équipe et par match, nombre de duels offensifs au sol, part gagnée / neutre / perdue (Wilson à 95 %), par tiers ; et tentatives de dribble (tags 503 et 504).
"""
import json
import math
import sys
from collections import Counter, defaultdict

PAYS = ["England", "France", "Germany", "Italy", "Spain"]


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return (100 * (c - r) / d, 100 * (c + r) / d)


def tiers(x):
    return 0 if x < 33.34 else (1 if x < 66.67 else 2)


def pc(k, n):
    lo, hi = wilson(k, n)
    return '%.1f %% [%.1f ; %.1f] (%d sur %d)' % (100 * k / n if n else 0.0, lo, hi, k, n)


def main(dossier):
    equipes_matchs = set()
    issue = Counter(); par_tiers = defaultdict(Counter); dribble = Counter(); drib_tiers = defaultdict(Counter)
    for pays in PAYS:
        with open(f"{dossier}/events_{pays}.json", encoding="utf-8") as f:
            evenements = json.load(f)
        for e in evenements:
            equipes_matchs.add((e["matchId"], e["teamId"]))
            if e["eventName"] != "Duel" or e["subEventName"] != "Ground attacking duel":
                continue
            tags = {t["id"] for t in e.get("tags", [])}
            pos = e.get("positions", [])
            if not pos:
                continue
            z = tiers(pos[0]["x"])
            r = 'gagne' if 703 in tags else ('perdu' if 701 in tags else ('neutre' if 702 in tags else 'inconnu'))
            issue[r] += 1; par_tiers[z][r] += 1
            if 503 in tags or 504 in tags:
                dribble[r] += 1; drib_tiers[z][r] += 1
    n_eq = len(equipes_matchs)
    tot = sum(issue.values())
    print('équipes-matchs : %d' % n_eq)
    print('duels offensifs au sol : %d, soit %.2f par équipe et par match' % (tot, tot / n_eq))
    for r in ('gagne', 'neutre', 'perdu', 'inconnu'):
        print('  %s : %s' % (r, pc(issue[r], tot)))
    for z, nom in enumerate(('tiers défensif (0 à 33)', 'tiers médian (33 à 66)', 'tiers offensif (66 à 100)')):
        c = par_tiers[z]; n = sum(c.values())
        print('  %s : %.2f par équipe et par match ; perdus %s ; gagnés %s' % (nom, n / n_eq, pc(c['perdu'], n), pc(c['gagne'], n)))
    td = sum(dribble.values())
    print('dont dribbles (tags 503 ou 504) : %d, soit %.2f par équipe et par match' % (td, td / n_eq))
    for r in ('gagne', 'neutre', 'perdu'):
        print('  %s : %s' % (r, pc(dribble[r], td)))
    for z, nom in enumerate(('tiers défensif', 'tiers médian', 'tiers offensif')):
        c = drib_tiers[z]; n = sum(c.values())
        print('  dribbles, %s : %.2f par équipe et par match ; perdus %s' % (nom, n / n_eq, pc(c['perdu'], n)))


if __name__ == "__main__":
    main(sys.argv[1])
