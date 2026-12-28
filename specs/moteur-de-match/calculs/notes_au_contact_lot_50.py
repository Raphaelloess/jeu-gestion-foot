#!/usr/bin/env python3
"""Lot 50. Les décisions du porteur qui a un adversaire à moins de 2 m (notes du porteur) : l'option dribble est-elle là, que choisit-il, et que valent les notes.

Usage (depuis la racine du dépôt) :
    python3 -I specs/moteur-de-match/calculs/notes_au_contact_lot_50.py <match-N.decisions.jsonl> [<autre fichier> ...]
Sortie : le nombre de décisions « jeu » (ni remise ni gardien), celles où l'adversaire le plus proche est à moins de 2 m, parmi elles celles où l'option dribble existe, le choix du porteur selon que
l'option existe, et pour les décisions où elle existe : la réussite estimée médiane du dribble, sa note médiane et celle de la meilleure option.
"""
import json
import statistics
import sys
from collections import Counter

c = Counter(); total = 0; contact = 0; dr = []
for chemin in sys.argv[1:]:
    for l in open(chemin):
        d = json.loads(l)
        if d.get('genre') != 'decision' or d['cas'] != 'jeu':
            continue
        total += 1
        a = d['adv_proche_m']
        if a is not None and a < 2.0:
            contact += 1
            opts = {o['option'] for o in d['options']}
            c[('avec option dribble' if 'dribble' in opts else 'sans option dribble', d['choix'])] += 1
            if 'dribble' in opts:
                o = [o for o in d['options'] if o['option'] == 'dribble'][0]
                best = max(d['options'], key=lambda o: o['note'])
                dr.append((o['p'], o['note'], best['note'], best['option']))
print('décisions du jeu : %d ; adversaire le plus proche à moins de 2 m : %d' % (total, contact))
avec = sum(v for (k, _), v in c.items() if k == 'avec option dribble')
print('  dont avec l\'option dribble : %d (%.1f %%) ; le dribble est choisi dans %d d\'entre elles' % (avec, 100.0 * avec / max(1, contact), c[('avec option dribble', 'dribble')]))
for (k, ch), v in sorted(c.items(), key=lambda x: -x[1])[:12]:
    print('  %-20s %-18s %d' % (k, ch, v))
if dr:
    print('décisions avec l\'option dribble : réussite estimée médiane %.4f ; note médiane du dribble %.6f ; note médiane de la meilleure option %.6f' % (
        statistics.median(x[0] for x in dr), statistics.median(x[1] for x in dr), statistics.median(x[2] for x in dr)))
    print('  meilleure option : ' + ', '.join('%s %d' % kv for kv in Counter(x[3] for x in dr).most_common(6)))
