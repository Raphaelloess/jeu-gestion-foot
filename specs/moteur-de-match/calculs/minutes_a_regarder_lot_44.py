#!/usr/bin/env python3
"""Lot 44 : les minutes à regarder dans un journal rejoué avec les règles R258 à R260 (heure = pas / 10, comme « ./simu rejouer --a MM:SS »).
Emploi : python3 -I minutes_a_regarder_lot_44.py journal_avec_regles.jsonl [journal_de_reference.jsonl]
Sort : (0) le premier pas où le journal diffère de la référence (trames seules) ; (1) les pertes du ballon dans le tiers offensif de l'équipe qui perd, avec le
nombre de joueurs de cette équipe au motif « pressing » parmi les quatre plus proches dans les 2 s ; (2) les arrêts du porteur de champ de 1,5 s ou plus (les plus longs) ;
(3) les possessions d'un joueur de 5 s ou plus avec un adversaire à 3 m ou moins 70 % du temps, avec la part de pas où un adversaire a le motif pressing, cadrage,
engagement ou interception. Définitions de diagnostic_lot_44.py (tiers offensif u >= 17,5 m ; immobile < 0,5 m/s).
"""
import json
import os
import sys
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from trames_lot_44 import charger
import diagnostic_lot_44 as d


def hms(pas):
    s = pas / 10.0
    return '%d:%04.1f' % (int(s // 60), s % 60)


def premiere_difference(a, b):
    def trames(chemin):
        for l in open(chemin):
            if '"type":"trame"' in l[:20] or l.startswith('{"type":"trame"'):
                yield l
    for i, (x, y) in enumerate(zip(trames(a), trames(b))):
        if x != y:
            return json.loads(x)['pas']
    return None


def main(chemin, ref=None):
    m = charger(chemin)
    v = d.vitesses(m)
    att = d.pas_d_attente(m)
    if ref:
        p = premiere_difference(chemin, ref)
        print('(0) premier pas où une trame diffère de la référence : %s (%s)' % (p, hms(p) if p is not None else '-'))
    print('(1) pertes en jeu dans le tiers offensif de celui qui perd, avec presseurs (motif pressing) parmi les 4 plus proches dans les 2 s')
    lignes = []
    for r in d.perdes(m, v):
        if r['u'] < 17.5:
            continue
        p, eq = r['pas'], r['eq']
        dist = np.nan_to_num(np.hypot(*(m.pos[p, eq] - m.balle[p]).transpose(1, 0)), nan=1e9)
        dist[0] = 1e9
        proches = np.argsort(dist)[:4]
        n_press = sum(any(m.motif[q, eq, i] == 'pressing' for q in range(p, p + 20)) for i in proches)
        lignes.append((n_press, p, 'AB'[eq], r['u'], r['recupere_6s']))
    lignes.sort(key=lambda x: (-x[0], x[1]))
    for n_press, p, e, u, rec in lignes[:6]:
        print('   %s (pas %d) équipe %s perd à u = %.0f m : %d presseurs sur 4 ; ballon repris en 6 s : %s' % (hms(p), p, e, u, n_press, 'oui' if rec else 'non'))
    print('   pertes concernées : %d ; avec 2 presseurs ou plus : %d' % (len(lignes), sum(1 for x in lignes if x[0] >= 2)))
    print('(2) arrêts du porteur de champ de 1,5 s ou plus (les plus longs)')
    arrets = []
    courant, debut = 0, None
    for p in range(m.n - 3):
        e, num = m.porteur[p]
        if e < 0 or att[p] or num == 1 or v[p, e, num - 1] >= 0.5:  # le gardien qui tient le ballon n'est pas un porteur arrêté
            if courant >= 15:
                arrets.append((courant, debut, last))
            courant = 0
            continue
        if courant == 0:
            debut = p
            last = (e, num)
        courant += 1
    arrets.sort(reverse=True)
    for c, p, (e, num) in arrets[:5]:
        print('   %s (pas %d) %s%d immobile %.1f s' % (hms(p), p, 'AB'[e], num + 0, c / 10))
    print('   arrêts de 1,5 s ou plus : %d' % len(arrets))
    print('(3) possessions d\'un joueur de 5 s ou plus avec un adversaire à 3 m ou moins 70 %% du temps')
    cas = [c for c in d.porteur_escorte(m, v, att) if c['duree_s'] >= 5 and c['part_avec_adv_3m'] >= 0.7]
    cas.sort(key=lambda c: -c['duree_s'])
    for c in cas[:6]:
        print('   %s (pas %d) %s%d tient le ballon %.1f s, avance de %.0f m, adversaire à 3 m ou moins %.0f %% du temps, pas avec pressing ou engagement d\'un adversaire %.0f %%'
              % (hms(c['pas']), c['pas'], 'AB'[c['eq']], c['num'], c['duree_s'], c['avance_m'], 100 * c['part_avec_adv_3m'], 100 * c['pas_avec_pressing']))
    print('   possessions concernées : %d' % len(cas))
    return 0


if __name__ == '__main__':
    sys.exit(main(*sys.argv[1:3]))
