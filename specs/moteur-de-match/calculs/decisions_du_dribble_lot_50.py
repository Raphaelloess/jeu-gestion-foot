#!/usr/bin/env python3
"""Lot 50. Les décisions où le porteur pourrait dribbler : combien, par tiers du terrain, et ce qu'il choisit aujourd'hui.

Usage (depuis la racine du dépôt) :
    python3 -I specs/moteur-de-match/calculs/decisions_du_dribble_lot_50.py <dossier des journaux> <graine> [<graine> ...]
Le dossier contient match-N.journal.jsonl et match-N.decisions.jsonl (`./simu match --graine N --lots ... --notes-du-porteur`).

Une décision « éligible » (celle que R271 regarde) : cas « jeu » (ni remise ni gardien), l'option « dribble » existe (R47 : un adversaire de champ à moins de « dribble.distance », devant lui),
et l'option retenue par le porteur est une conduite (conduite_but, conduite_gauche, conduite_droite ou conduite_aile : il avance). Le tiers est celui de la position du porteur dans le repère de
son équipe : défensif u < 35 m (de sa ligne de but), médian 35 à 70 m, offensif 70 m et plus (terrain de 105 m). Sortie : par équipe et par match et par tiers, les décisions éligibles, les dribbles
choisis aujourd'hui, les dribbles joués au journal (événements « duel » déclenchés par un dribble, par tiers du lieu du duel), et la part de chaque issue.
"""
import json
import sys
from collections import Counter, defaultdict

CONDUITES = ('conduite_but', 'conduite_gauche', 'conduite_droite', 'conduite_aile')
LONGUEUR = 105.0


def tiers(u):
    return 0 if u < 35.0 else (1 if u < 70.0 else 2)


def main(dossier, graines):
    eligibles = Counter(); choisis = Counter(); avec_option = Counter(); toutes_decisions = Counter()
    duels = defaultdict(Counter)
    nb = 0
    for g in graines:
        nb += 1
        debuts = []
        for l in open(f'{dossier}/match-{g}.journal.jsonl'):
            if '"debut_de_periode"' in l:
                d = json.loads(l)
                if d.get('type') == 'evenement' and d['genre'] == 'debut_de_periode':
                    debuts.append((d['pas'], d['sens']))
        debuts.sort()

        def sens(pas, equipe):
            s = debuts[0][1][equipe]
            for p, ss in debuts:
                if p <= pas:
                    s = ss[equipe]
            return s

        for l in open(f'{dossier}/match-{g}.decisions.jsonl'):
            d = json.loads(l)
            if d.get('genre') != 'decision' or d['cas'] != 'jeu':
                continue
            u = sens(d['pas'], d['equipe']) * d['position'][0] + LONGUEUR / 2.0
            z = tiers(u)
            toutes_decisions[z] += 1
            if not any(o['option'] == 'dribble' for o in d['options']):
                continue
            avec_option[z] += 1
            if d['choix'] in CONDUITES:
                eligibles[z] += 1
            if d['choix'] == 'dribble':
                choisis[z] += 1
        for l in open(f'{dossier}/match-{g}.journal.jsonl'):
            if '"genre": "duel"' not in l and '"genre":"duel"' not in l:
                continue
            e = json.loads(l)
            if e.get('type') != 'evenement' or e['genre'] != 'duel' or e.get('sorte') != 'sol' or e.get('declencheur') != 'dribble':
                continue
            # « equipe » est celle de l'auteur de l'issue : le porteur, sauf quand le défenseur gagne le ballon.
            porteur = e['equipe'] if e['issue'] != 'ballon_gagne' else ('B' if e['equipe'] == 'A' else 'A')
            u = sens(e['pas'], porteur) * e['position'][0] + LONGUEUR / 2.0
            duels[tiers(u)][e['issue']] += 1
    eq = 2.0 * nb
    noms = ('tiers défensif (u < 35 m)', 'tiers médian (35 à 70 m)', 'tiers offensif (70 m et plus)')
    print('graines %s ; par équipe et par match' % ', '.join(str(g) for g in graines))
    for z in range(3):
        print('%s : décisions du jeu %.1f ; avec l\'option dribble %.1f ; éligibles (option dribble et conduite retenue) %.3f ; dribble choisi aujourd\'hui %.3f' % (
            noms[z], toutes_decisions[z] / eq, avec_option[z] / eq, eligibles[z] / eq, choisis[z] / eq))
    print('total : éligibles %.3f, dribbles choisis %.3f' % (sum(eligibles.values()) / eq, sum(choisis.values()) / eq))
    print('dribbles joués (événements duel déclenchés par un dribble), par tiers du lieu :')
    for z in range(3):
        c = duels[z]; n = sum(c.values())
        print('  %s : %.3f ; ' % (noms[z], n / eq) + ', '.join('%s %.3f' % (k, v / eq) for k, v in sorted(c.items())))
    tot = Counter()
    for z in range(3):
        tot.update(duels[z])
    print('  tous tiers : %.3f ; ' % (sum(tot.values()) / eq) + ', '.join('%s %.3f' % (k, v / eq) for k, v in sorted(tot.items())))


if __name__ == '__main__':
    main(sys.argv[1], [int(x) for x in sys.argv[2:]])
