#!/usr/bin/env python3
"""Lot 50. Les minutes à regarder dans un match (une graine) joué avec R271 : le premier endroit où le match diffère de la base, et les dribbles que R271 fait jouer.

Usage (depuis la racine du dépôt) :
    python3 -I specs/moteur-de-match/calculs/minutes_a_regarder_lot_50.py <journal de la base> <journal avec R271> [<notes du porteur avec R271>]

Le journal de la base et celui de R271 sont ceux de `./simu match --graine N --lots ...` (avec et sans r271-le-dribble-s-engage). Sortie : (1) le premier pas où les deux matchs diffèrent (positions des joueurs
ou du ballon), ce que le porteur y fait dans chacun, l'adversaire le plus proche et sa distance ; (2) les dribbles joués avec R271 : heure (pas ÷ 10), porteur, défenseur, tiers, issue ; (3) le même
décompte dans la base. Heure du match = pas ÷ 10 (mm:ss,d).
"""
import json
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from trames_lot_44 import charger  # noqa: E402


def heure(pas):
    s = pas / 10.0
    return '%d:%04.1f' % (int(s // 60), s % 60)


def dribbles(m):
    sortie = []
    for e in m.ev:
        if e['genre'] == 'duel' and e.get('sorte') == 'sol' and e.get('declencheur') == 'dribble':
            porteur_equipe = e['equipe'] if e['issue'] != 'ballon_gagne' else ('B' if e['equipe'] == 'A' else 'A')
            eq = 0 if porteur_equipe == 'A' else 1
            u = float(m.sens[e['pas'], eq]) * e['position'][0] + 52.5
            tiers = 'défensif' if u < 35 else ('médian' if u < 70 else 'offensif')
            sortie.append((e['pas'], porteur_equipe, e['porteur'], e['defenseur'], tiers, e['issue']))
    return sortie


def main(base, r271, notes=None):
    a, b = charger(base), charger(r271)
    n = min(a.n, b.n)
    diff = np.where((np.nan_to_num(a.pos[:n]) != np.nan_to_num(b.pos[:n])).reshape(n, -1).any(axis=1))[0]
    p = int(diff[0]) if len(diff) else None
    if p is None:
        print('les deux matchs sont identiques')
        return
    print('(1) PREMIER PAS OÙ LES DEUX MATCHS DIFFÈRENT : pas %d, %s' % (p, heure(p)))
    for nom, m in (('base', a), ('R271', b)):
        eq, num = int(m.porteur[p - 1, 0]), int(m.porteur[p - 1, 1])
        if num < 1:
            print('   %s : aucun porteur au pas %d' % (nom, p - 1))
            continue
        pp = m.pos[p - 1, eq, num - 1]
        ds = [(float(np.hypot(*(m.pos[p - 1, 1 - eq, k] - pp))), k + 1) for k in range(1, 11)]
        d, k = min(ds)
        geste = m.geste[p, eq, num - 1]
        print('   %s : %s%d tient le ballon (geste au pas %d : %s) ; adversaire le plus proche : %s%d à %.2f m (motif %s)' % (
            nom, 'AB'[eq], num, p, geste, 'AB'[1 - eq], k, d, m.motif[p, 1 - eq, k - 1]))
    print()
    for nom, m in (('R271', b), ('base', a)):
        ds = dribbles(m)
        par_issue = {}
        for x in ds:
            par_issue[x[5]] = par_issue.get(x[5], 0) + 1
        print('(%s) DRIBBLES JOUÉS AVEC %s : %d (%s)' % ('2' if nom == 'R271' else '3', nom, len(ds), ', '.join('%s %d' % kv for kv in sorted(par_issue.items()))))
        for x in ds[:12] if nom == 'R271' else ds[:6]:
            print('   %s (pas %d) : %s%d dribble %s%d, tiers %s, issue %s' % (heure(x[0]), x[0], x[1], x[2], 'AB'[1 - 'AB'.index(x[1])], x[3], x[4], x[5]))
        print()


if __name__ == '__main__':
    main(*sys.argv[1:])
