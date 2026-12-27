#!/usr/bin/env python3
"""Lot 45 : les minutes à regarder dans un journal rejoué avec R261 à R263 (heure = pas / 10, comme « ./simu rejouer --a MM:SS »).
Emploi : python3 -I minutes_a_regarder_lot_45.py journal_avec_regles.jsonl decisions_avec_regles.jsonl [journal_de_reference.jsonl]
(les décisions viennent de ./simu match --graine N --lots "$L,r261-...,r262-...,r263-..." --notes-du-porteur).
Sort : (0) le premier pas où le journal diffère de la référence (trames seules) ; (1) les décisions où le porteur a joué une passe alors que le dégagement était mieux noté (R261 : seule
règle qui prend le pas sur un dégagement) ; (2) les dégagements d'un joueur de champ choisis par la note, avec l'angle du point visé (R262 : 49 degrés de l'axe) et l'issue ; (3) les tacles
donnés par un défenseur qui n'a pas le motif d'un désigné (cadrage, pressing, coupe_ligne, engagement) : le deuxième défenseur de R263.
"""
import json
import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from trames_lot_44 import charger

MOTIFS_DU_DESIGNE = ("cadrage", "pressing", "coupe_ligne", "engagement")


def hms(pas):
    s = pas / 10.0
    return '%d:%04.1f' % (int(s // 60), s % 60)


def premiere_difference(a, b):
    def trames(chemin):
        for l in open(chemin):
            if l.startswith('{"type":"trame"'):
                yield l
    for x, y in zip(trames(a), trames(b)):
        if x != y:
            return json.loads(x)['pas']
    return None


def main(chemin, decisions, ref=None):
    m = charger(chemin)
    if ref:
        p = premiere_difference(chemin, ref)
        print('(0) premier pas où une trame diffère de la référence : %s (%s)' % (p, hms(p) if p is not None else '-'))
    dec = [json.loads(l) for l in open(decisions) if l.startswith('{"genre":"decision"')]
    print('(1) le porteur joue une passe alors que le dégagement était mieux noté (R261)')
    cas = []
    for d in dec:
        if not d['choix'] or not d['choix'].startswith('passe') or d['cas'] != 'jeu':
            continue
        dg = next((o for o in d['options'] if o['option'] == 'degagement'), None)
        ch = next((o for o in d['options'] if o['option'] == d['choix'] and o.get('cible') == d['choix_cible']), None)
        if dg and ch and dg['note'] > ch['note']:
            cas.append((d, ch, dg))
    for d, ch, dg in cas[:8]:
        print('   %s (pas %d) %s%d, pression %.2f, joue %s vers le %d (réussite estimée %.2f, adversaire du receveur à %.1f m, note %.4f) au lieu du dégagement (note %.4f)' % (
            hms(d['pas']), d['pas'], d['equipe'], d['numero'], d['pression'], d['choix'], d['choix_cible'], ch['p'], ch.get('adv_receveur_m') or 0, ch['note'], dg['note']))
    print('   décisions concernées : %d' % len(cas))
    print('(2) les dégagements d\'un joueur de champ choisis par la note : angle du point visé avec l\'axe de la longueur, issue')
    choisis = {(d['pas'], d['equipe'], d['numero']) for d in dec if d['choix'] == 'degagement'}
    n = 0
    for e in sorted(m.ev, key=lambda e: e['pas']):
        if e['genre'] != 'degagement' or e['joueur'] == 1 or (e['pas'], e['equipe'], e['joueur']) not in choisis:
            continue
        dx, dy = e['point_vise'][0] - e['position'][0], e['point_vise'][1] - e['position'][1]
        sens = m.sens[min(e['pas'], m.n - 1), 0 if e['equipe'] == 'A' else 1]
        angle = math.degrees(math.atan2(abs(dy), dx * sens))
        n += 1
        if n <= 8:
            print('   %s (pas %d) %s%d : angle %.0f degrés, %s' % (hms(e['pas']), e['pas'], e['equipe'], e['joueur'], angle, e['issue']))
    print('   dégagements choisis par la note : %d' % n)
    print('(3) tacles d\'un défenseur qui n\'a pas le motif d\'un désigné (R263)')
    seconds = []
    for e in sorted(m.ev, key=lambda e: e['pas']):
        if e['genre'] != 'duel' or e.get('declencheur') not in ('tacle', 'tacle_et_dribble'):
            continue
        p = max(0, e['pas'] - 1)
        porteur_eq = m.porteur[p][0]
        if porteur_eq < 0:
            continue
        eq = 1 - porteur_eq   # l'équipe du défenseur : celle qui n'a pas le ballon
        motif = m.motif[p, eq, e['defenseur'] - 1]
        if motif not in MOTIFS_DU_DESIGNE:
            seconds.append((e, motif))
    for e, motif in seconds[:8]:
        print('   %s (pas %d) %s%d tacle le %d avec le motif « %s » : %s' % (hms(e['pas']), e['pas'], 'AB'[1 - m.porteur[max(0, e['pas'] - 1)][0]], e['defenseur'], e['porteur'], motif, e['issue']))
    print('   tacles concernés : %d sur %d' % (len(seconds), sum(1 for e in m.ev if e['genre'] == 'duel' and e.get('declencheur') in ('tacle', 'tacle_et_dribble'))))
    return 0


if __name__ == '__main__':
    sys.exit(main(*sys.argv[1:4]))
