#!/usr/bin/env python3
"""Lot 43. Les balles perdues sur un duel (tacle ou ballon libre après un duel) par tiers du terrain, à comparer aux duels offensifs au sol perdus de Wyscout (duels_et_dribbles_wyscout_lot_43.py).

Usage : python3 -I pertes_par_tiers_lot_43.py match-N.journal.jsonl ...
Une perte = une ligne « possession » d'issue « tacle » (le porteur est dépossédé par un tacle) ; « ballon_libre » est écrit à part (ballon qui traîne, pas un duel gagné). Le tiers est celui
de la position de la perte vu de l'équipe qui perd le ballon (0 à 35 m de son but : tiers défensif). Par équipe et par match.
Définitions non identiques au réel : Wyscout compte un duel « perdu » même quand le ballon reste à l'équipe ; le moteur ne compte que le ballon perdu (comparaison à la baisse du réel).
"""
import json
import sys
from collections import Counter

DEMI_LONG = 52.5


def main(chemins):
    c = Counter(); n_eq = 2 * len(chemins)
    for ch in chemins:
        sens = {}; pos = []
        with open(ch, encoding='utf-8') as f:
            for l in f:
                if not l.startswith('{"type":"evenement"'):
                    continue
                e = json.loads(l)
                if e['genre'] == 'debut_de_periode': sens[e['pas']] = e['sens']
                elif e['genre'] == 'possession' and e['issue'] in ('tacle', 'ballon_libre') and e.get('perdue_par') is not None:
                    pos.append(e)
        for e in pos:
            perdant = 'B' if e['equipe'] == 'A' else 'A'
            sg = None
            for p in sorted(sens):
                if p <= e['pas']: sg = sens[p][perdant]
            u = sg * e['position'][0] + DEMI_LONG
            tiers = 'défensif' if u < 35.0 else ('offensif' if u > 70.0 else 'médian')
            c[(e['issue'], tiers)] += 1
    for issue in ('tacle', 'ballon_libre'):
        tot = sum(v for (i, _), v in c.items() if i == issue)
        print('%s : %.2f par équipe et par match (%s)' % (issue, tot / n_eq, ' ; '.join('%s %.2f' % (t, c[(issue, t)] / n_eq) for t in ('défensif', 'médian', 'offensif'))))


if __name__ == '__main__':
    main(sys.argv[1:])
