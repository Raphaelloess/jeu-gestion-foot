#!/usr/bin/env python3
"""Lot 43. D'où viennent les tirs en plus ? Les centres de jeu (R223) et ce qui suit : tir de la même équipe dans les 5 secondes après l'arrivée du ballon.

Usage : python3 -I tirs_apres_centre_lot_43.py match-N.journal.jsonl ...
Sortie : par issue du centre, combien de centres ; combien sont suivis d'un tir de l'équipe du centreur dans les « 5 s » qui suivent la fin du vol (pas_fin à pas_fin + 50),
et la part des tirs du match qui suivent un centre de cette façon ; buts comptés dans les 8 s après l'arrivée. Réel : 16 % des centres de jeu ouvert donnent un tir (Coupe du monde 2018, 949 centres,
recherche/tactique/14-decision-de-centrer.md, fait 5 : 156 sur 949) ; 59,7 % des centres complétés mènent à un tir direct (Coupe du monde 2022, fait 7). Intervalles de Wilson à 95 %.
"""
import json
import sys
from collections import Counter

sys.path.insert(0, __file__.rsplit('/', 1)[0] if '/' in __file__ else '.')
import precision_des_passes_moteur as pm  # noqa: E402

FENETRE = 50


def pc(k, n):
    lo, hi = pm.wilson(k, n)
    return '%.1f %% [%.1f ; %.1f] (%d sur %d)' % (100 * k / n if n else 0.0, lo, hi, k, n)


def main(chemins):
    centres = Counter(); suivis = Counter(); buts_suivis = Counter(); tirs = 0; tirs_apres_centre = 0; buts = 0; buts_apres = 0
    for ch in chemins:
        cs, ts, bs = [], [], []
        with open(ch, encoding='utf-8') as f:
            for l in f:
                if not l.startswith('{"type":"evenement"'):
                    continue
                e = json.loads(l)
                if e['genre'] == 'centre' and e.get('remise') == 'non': cs.append(e)
                elif e['genre'] == 'tir': ts.append(e)
                elif e['genre'] == 'but': bs.append(e)
        apres = set()
        for c in cs:
            centres[c['issue']] += 1
            lies = [i for i, t in enumerate(ts) if t['equipe'] == c['equipe'] and c['pas_fin'] <= t['pas'] <= c['pas_fin'] + FENETRE]
            if lies:
                suivis[c['issue']] += 1
                apres.update(lies)
                if any(b['pour'] == c['equipe'] and c['pas_fin'] <= b['pas'] <= c['pas_fin'] + FENETRE + 30 for b in bs): buts_suivis[c['issue']] += 1
        tirs += len(ts); tirs_apres_centre += len(apres)
        buts += len(bs)
        buts_apres += sum(1 for b in bs if any(c['equipe'] == b['pour'] and c['pas_fin'] <= b['pas'] <= c['pas_fin'] + FENETRE + 30 for c in cs))
    n = sum(centres.values())
    print('centres de jeu : %d ; suivis d\'un tir de l\'équipe dans les 5 s après l\'arrivée : %s' % (n, pc(sum(suivis.values()), n)))
    for issue in ('recue', 'interceptee', 'contree', 'hors_jeu', 'sortie'):
        if centres[issue]:
            print('  %-12s %4d (%.1f %%) ; suivis d\'un tir : %s' % (issue, centres[issue], 100 * centres[issue] / n, pc(suivis[issue], centres[issue])))
    print('tirs du match : %d ; dont après un centre (5 s) : %s ; buts : %d, dont dans les 8 s après l\'arrivée d\'un centre : %d' % (tirs, pc(tirs_apres_centre, tirs), buts, buts_apres))


if __name__ == '__main__':
    main(sys.argv[1:])
