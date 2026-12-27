#!/usr/bin/env python3
"""Lot 43. La conduite sous pression : la réussite que le porteur lui note, et ce qui lui arrive vraiment.

Usage (depuis jeu/sorties/matchs, après `./simu match --graine N --lots ... --notes-du-porteur`) :
    python3 -I conduite_sous_pression_lot_43.py match-1.journal.jsonl match-2.journal.jsonl ...   (les fichiers match-N.decisions.jsonl sont lus à côté)

Une décision « conduite » ou « dribble » ou « temporisation » du porteur (cas « jeu ») est classée par la distance de l'adversaire le plus proche (« adv_proche_m » : moins de 1 m,
1 à 2 m, 2 à 4 m, 4 m ou plus) et par tiers du terrain (le tiers de son propre but, le médian, l'offensif). Pour chaque classe : le nombre de décisions, la réussite « p » que le porteur
a notée pour l'option qu'il a choisie (moyenne, et part de décisions notées p = 1), et le sort réel du ballon : perdu par ce porteur dans les « fenetre » pas qui suivent la décision
(ligne « possession » du journal avec « perdue_par » = ce porteur, issue « tacle » ou « ballon_libre » ; l'issue « interception » est la fin d'une passe, pas d'une conduite : comptée à part
et écartée), ou ballon qui reste à lui. Les intervalles sont ceux de Wilson à 95 %. Une décision du porteur tombe tous les 5 pas (0,5 s) tant qu'il garde le ballon : la fenêtre est de 5 pas.
"""
import json
import sys
from collections import defaultdict

sys.path.insert(0, __file__.rsplit('/', 1)[0] if '/' in __file__ else '.')
import precision_des_passes_moteur as pm  # noqa: E402

FENETRE = 5
DEMI_LONG = 52.5


def pc(k, n):
    lo, hi = pm.wilson(k, n)
    return '%.1f %% [%.1f ; %.1f] (%d sur %d)' % (100 * k / n if n else 0.0, lo, hi, k, n)


def classe_pression(a):
    if a is None: return '4 m ou plus'
    return 'moins de 1 m' if a < 1.0 else ('1 à 2 m' if a < 2.0 else ('2 à 4 m' if a < 4.0 else '4 m ou plus'))


def main(chemins):
    sens_de = {}
    stats = defaultdict(lambda: {'n': 0, 'p1': 0, 'psum': 0.0, 'perdu': 0, 'tacle': 0, 'libre': 0, 'cas_choix': defaultdict(int)})
    nb_matchs = len(chemins)
    for ch in chemins:
        sens = {}; pertes = defaultdict(list)
        with open(ch, encoding='utf-8') as f:
            for l in f:
                if l.startswith('{"type":"evenement"'):
                    e = json.loads(l)
                    if e['genre'] == 'debut_de_periode': sens[e['pas']] = e['sens']
                    elif e['genre'] == 'possession' and e['issue'] in ('tacle', 'ballon_libre') and e.get('perdue_par') is not None:
                        # le nouveau détenteur est de l'autre équipe : le perdant est l'équipe adverse de « equipe »
                        pertes[('B' if e['equipe'] == 'A' else 'A', e['perdue_par'])].append((e['pas'], e['issue']))
        dec = ch.replace('.journal.jsonl', '.decisions.jsonl')
        with open(dec, encoding='utf-8') as f:
            for l in f:
                if not l.startswith('{"genre": "decision"') and not l.startswith('{"genre":"decision"'): continue
                d = json.loads(l)
                if d['cas'] != 'jeu' or not (d['choix'].startswith('conduite') or d['choix'] in ('dribble', 'temporisation')): continue
                sg = None
                for p in sorted(sens):
                    if p <= d['pas']: sg = sens[p][d['equipe']]
                u = sg * d['position'][0] + DEMI_LONG
                tiers = 'tiers défensif' if u < 35.0 else ('tiers offensif' if u > 70.0 else 'tiers médian')
                choisie = [o for o in d['options'] if o['option'] == d['choix'] and (o.get('cible') == d.get('choix_cible'))]
                p = choisie[0]['p'] if choisie else None
                gen = 'temporisation' if d['choix'] == 'temporisation' else ('dribble' if d['choix'] == 'dribble' else 'conduite')
                perdu = [x for x in pertes.get((d['equipe'], d['numero']), []) if d['pas'] <= x[0] < d['pas'] + FENETRE]
                for cle in ((gen, classe_pression(d['adv_proche_m']), tiers), (gen, classe_pression(d['adv_proche_m']), 'tous les tiers')):
                    s = stats[cle]
                    s['n'] += 1
                    if p is not None:
                        s['psum'] += p
                        if p >= 0.9995: s['p1'] += 1
                    if perdu:
                        s['perdu'] += 1
                        s['tacle' if perdu[0][1] == 'tacle' else 'libre'] += 1
    ordre_p = ['moins de 1 m', '1 à 2 m', '2 à 4 m', '4 m ou plus']
    for gen in ('conduite', 'dribble', 'temporisation'):
        print('\n== %s (%d matchs, soit %d équipes-matchs)' % (gen, nb_matchs, 2 * nb_matchs))
        for t in ('tous les tiers', 'tiers défensif', 'tiers médian', 'tiers offensif'):
            for c in ordre_p:
                s = stats.get((gen, c, t))
                if not s or not s['n']: continue
                print('  %-15s adversaire à %-13s : %5d décisions (%.1f par équipe et par match) ; p notée moyenne %.3f, p = 1,00 dans %s ; ballon perdu dans les %d pas : %s (tacle %d, ballon libre %d)' % (
                    t, c, s['n'], s['n'] / (2 * nb_matchs), s['psum'] / s['n'], pc(s['p1'], s['n']), FENETRE, pc(s['perdu'], s['n']), s['tacle'], s['libre']))


if __name__ == '__main__':
    main(sys.argv[1:])
