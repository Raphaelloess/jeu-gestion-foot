"""Lot 45 : diagnostic par journaux de trois points (a) le dégagement, (b) le tir pris juste après une passe, (c) le deuxième défenseur.
Usage : python3 -I diagnostic_lot_45.py match-1.journal.jsonl:match-1.decisions.jsonl ...
(les décisions viennent de ./simu match --graine N --lots "$L" --notes-du-porteur ; la configuration est celle du balayage).
Les repères réels sont ceux de reel_wyscout_lot_45.py (sortie : qualite/balayage/2026-12-23/lot-45-reel-wyscout.txt).
Définitions :
 - dégagement d'un joueur de champ : événement « degagement » dont l'auteur n'est pas le numéro 1 (le gardien) ;
 - « libre et sûr » : passe notée avec une réussite estimée de 0,70 ou plus (passe_sure.pari), un adversaire à 4 m ou plus du receveur
   (occasion.demarque_min), à 25 m ou moins (passe_sure.longueur_max) ; le tiers défensif est u <= 35 m (u = abscisse × sens d'attaque + 52,5) ;
 - tir « juste après une passe » : l'événement de jeu d'avant (hors phase, anticipation, contrôle, possession, conduite) est une passe, un centre,
   une tête ou un dégagement de la même équipe, touché par le tireur, 4 s ou moins (40 pas) avant le tir ; passe aérienne = trajectoire lobée,
   centre ou tête, passe au sol sinon ; « tête » = le champ partie du tir ; cadré = issue cadre, arrete ou but ;
 - le deuxième défenseur : sur les trames, un pas où le porteur est à 1,5 m (tacle.distance) ou moins d'un adversaire de champ.
"""
import sys
import os
import json
import math
import collections
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from trames_lot_44 import charger


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    h = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return (100 * (c - h) / d, 100 * (c + h) / d)


def ligne(nom, k, n):
    lo, hi = wilson(k, n)
    return "  %-70s %5.1f %% [%5.1f ; %5.1f] (%d sur %d)" % (nom, 100 * k / n if n else 0.0, lo, hi, k, n)


def sens_a(m, pas, equipe):
    return m.sens[min(pas, m.n - 1), 0 if equipe == 'A' else 1]


def decisions(chemin):
    dec = {}
    for l in open(chemin):
        if l.startswith('{"genre":"decision"'):
            d = json.loads(l)
            dec[(d['pas'], d['equipe'], d['numero'])] = d
    return dec


def libres_sures(d):
    return [o for o in d['options'] if o['option'].startswith('passe') and o['p'] >= 0.70 and (o.get('adv_receveur_m') or 0) >= 4.0 and o.get('longueur_m', 99) <= 25.0]


def main(args):
    n_matchs = len(args)
    deg = []
    tirs = []
    tacles = 0
    deuxiemes = collections.Counter()
    contacts = collections.Counter()
    motifs_autres = collections.Counter()
    for a in args:
        cj, cd = a.split(':')
        m = charger(cj)
        dec = decisions(cd)
        ev = sorted(m.ev, key=lambda e: e['pas'])
        for e in ev:
            if e['genre'] == 'degagement' and e['joueur'] != 1:
                sens = sens_a(m, e['pas'], e['equipe'])
                u = e['position'][0] * sens + 52.5
                d = dec.get((e['pas'], e['equipe'], e['joueur']))
                ar = e.get('arrivee') or e['position']
                pv = e.get('point_vise') or e['position']
                r = {'u': u, 'issue': e['issue'], 'vise_lat': abs(pv[1]), 'vise_gain': (pv[0] - e['position'][0]) * sens, 'lat': abs(ar[1]), 'gain': (ar[0] - e['position'][0]) * sens, 'depart_lat': abs(e['position'][1]),
                     'pas': e['pas'], 'eq': e['equipe'], 'num': e['joueur'], 'choisi': d is not None and d['choix'] == 'degagement'}
                if d is not None and d['choix'] == 'degagement':
                    ls = libres_sures(d)
                    passes = [o for o in d['options'] if o['option'].startswith('passe')]
                    dg = next((o for o in d['options'] if o['option'] == 'degagement'), None)
                    r['libres'] = len(ls)
                    r['note_deg'] = dg['note'] if dg else None
                    r['note_meilleure_libre'] = max(o['note'] for o in ls) if ls else None
                    r['note_meilleure'] = max(o['note'] for o in passes) if passes else None
                    r['pression'] = d['pression']
                deg.append(r)
            if e['genre'] == 'tir':
                i = ev.index(e)
                prev = None
                for j in range(i - 1, -1, -1):
                    p = ev[j]
                    if p['genre'] in ('phase', 'anticipation', 'controle', 'possession', 'conduite'):
                        continue
                    prev = p
                    break
                classe = 'autre'
                if (prev and prev['genre'] in ('passe', 'centre', 'degagement', 'tete') and prev['equipe'] == e['equipe'] and prev.get('touche_par')
                        and prev['touche_par']['numero'] == e['joueur'] and e['pas'] - prev['pas'] <= 40 and prev['joueur'] != e['joueur']):
                    aerienne = prev.get('trajectoire') == 'lobee' or prev['genre'] in ('centre', 'tete')
                    classe = 'apres_passe_aerienne' if aerienne else 'apres_passe_au_sol'
                    longueur = math.hypot(prev['arrivee'][0] - prev['position'][0], prev['arrivee'][1] - prev['position'][1]) if prev.get('arrivee') else 0.0
                else:
                    longueur = 0.0
                tirs.append({'classe': classe, 'tete': e.get('partie') == 'tete', 'cadre': e['issue'] in ('cadre', 'arrete', 'but'), 'but': e['issue'] == 'but',
                             'issue': e['issue'], 'longueur': longueur, 'pas': e['pas'], 'eq': e['equipe']})
            if e['genre'] == 'duel' and e.get('declencheur') == 'tacle':
                tacles += 1
        # (c) les trames : le porteur et ses adversaires proches
        for p in range(0, m.n - 1):
            eq, num = m.porteur[p]
            if eq < 0:
                continue
            if m.etat[p] == 'mort':
                continue
            adv = 1 - eq
            pc = m.pos[p, eq, num - 1]
            if np.isnan(pc[0]):
                continue
            d = np.hypot(m.pos[p, adv, :, 0] - pc[0], m.pos[p, adv, :, 1] - pc[1])
            d[0] = 99.0   # le gardien adverse (numéro 1) ne compte pas
            if np.isnan(d).any():
                d = np.nan_to_num(d, nan=99.0)
            proches = [i for i in range(1, 11) if d[i] <= 1.5]
            presque = [i for i in range(1, 11) if d[i] <= 3.0]
            contacts['pas de possession'] += 1
            if proches:
                contacts['un défenseur à 1,5 m ou moins'] += 1
            if len(proches) >= 2:
                contacts['deux défenseurs à 1,5 m ou moins'] += 1
            if len(presque) >= 2:
                contacts['deux défenseurs à 3 m ou moins'] += 1
            if proches:
                tacle_a_ce_pas = [i for i in proches if m.geste[p, adv, i] == 'TACLER']
                if tacle_a_ce_pas:
                    contacts['un TACLER à ce pas parmi eux'] += 1
                for i in proches:
                    motifs_autres[m.motif[p, adv, i]] += 1
            if len(presque) >= 2:
                for i in presque:
                    deuxiemes[m.motif[p, adv, i]] += 1
    n = n_matchs
    print('=== (a) le dégagement d\'un joueur de champ (%d journaux ; %d dégagements, %.1f par match, %.1f par équipe et par match) ===' % (n, len(deg), len(deg) / n, len(deg) / n / 2))
    k = len(deg)
    print(ligne('dans son tiers défensif (u <= 35 m)', sum(1 for d in deg if d['u'] <= 35.0), k))
    print(ligne('dans sa surface (u <= 16,5 m)', sum(1 for d in deg if d['u'] <= 16.5), k))
    for issue in ('recue', 'contree', 'interceptee', 'sortie'):
        print(ligne('issue : ' + issue, sum(1 for d in deg if d['issue'] == issue), k))
    lat = [d['lat'] for d in deg]
    gain = sorted(d['gain'] for d in deg)
    print(ligne('arrivée à 25 m ou plus de l\'axe', sum(1 for v in lat if v >= 25.0), k))
    print(ligne('arrivée à 30 m ou plus de l\'axe', sum(1 for v in lat if v >= 30.0), k))
    print(ligne('arrivée plus éloignée de l\'axe que le départ', sum(1 for d in deg if d['lat'] > d['depart_lat']), k))
    print('  gain en longueur : médiane %.1f m, quartiles %.1f et %.1f m ; écart latéral médian à l\'axe : départ %.1f m, arrivée %.1f m' % (
        gain[len(gain) // 2], gain[len(gain) // 4], gain[3 * len(gain) // 4], sorted(d['depart_lat'] for d in deg)[k // 2], sorted(lat)[k // 2]))
    avec = [d for d in deg if d['choisi']]
    sans_note = [d for d in deg if not d['choisi']]
    for nom, x in (('choisis par la note (R46 : une décision notée avec le choix dégagement)', avec), ('les autres (dégagement de première R227, tête de dégagement)', sans_note)):
        if not x:
            continue
        print('  %s : %d' % (nom, len(x)))
        print('     issues : %s' % ', '.join('%s %d (%.0f %%)' % (c, v, 100 * v / len(x)) for c, v in collections.Counter(d['issue'] for d in x).most_common()))
        g = sorted(d['vise_gain'] for d in x)
        print('     point visé : gain en longueur médian %.1f m (quartiles %.1f et %.1f), écart latéral médian à l\'axe %.1f m ; arrivée à 25 m ou plus de l\'axe : %d sur %d' % (
            g[len(g) // 2], g[len(g) // 4], g[3 * len(g) // 4], sorted(d['vise_lat'] for d in x)[len(x) // 2], sum(1 for d in x if d['vise_lat'] >= 25.0), len(x)))
    print('  dégagements retenus par le choix du porteur (avec une décision notée) : %d sur %d' % (len(avec), k))
    if avec:
        ls = [d for d in avec if d['libres'] > 0]
        print(ligne('un coéquipier libre et sûr existait (0,70 ; 4 m ; 25 m)', len(ls), len(avec)))
        print('  note du dégagement : médiane %.4f ; meilleure passe : médiane %.4f ; meilleure passe libre et sûre : médiane %.4f ; passe libre et sûre notée plus haut que le dégagement : %d sur %d' % (
            np.median([d['note_deg'] for d in avec]), np.median([d['note_meilleure'] for d in avec if d['note_meilleure'] is not None]),
            np.median([d['note_meilleure_libre'] for d in ls]) if ls else float('nan'), sum(1 for d in ls if d['note_meilleure_libre'] > d['note_deg']), len(ls)))
        print('  pression moyenne %.2f ; issues avec un coéquipier libre et sûr : %s' % (np.mean([d['pression'] for d in avec]), ', '.join('%s %d' % (c, x) for c, x in collections.Counter(d['issue'] for d in ls).most_common())))
        sans = [d for d in avec if d['libres'] == 0]
        print('  issues sans coéquipier libre et sûr : %s' % ', '.join('%s %d' % (c, x) for c, x in collections.Counter(d['issue'] for d in sans).most_common()))
    print()
    print('=== (b) le tir pris juste après une passe (%d tirs, %.1f par match) ===' % (len(tirs), len(tirs) / n))
    for nom, f in (('tous les tirs', lambda t: True), ('tirs du pied', lambda t: not t['tete']), ('têtes', lambda t: t['tete'])):
        sous = [t for t in tirs if f(t)]
        print('%s : %d (%.1f par match)' % (nom, len(sous), len(sous) / n))
        for classe in ('apres_passe_aerienne', 'apres_passe_au_sol', 'autre'):
            x = [t for t in sous if t['classe'] == classe]
            if not x:
                continue
            print(ligne('  ' + classe + ' : part des tirs', len(x), len(sous)))
            print(ligne('  ' + classe + ' : cadrés', sum(1 for t in x if t['cadre']), len(x)))
            print(ligne('  ' + classe + ' : buts', sum(1 for t in x if t['but']), len(x)))
    longs = [t for t in tirs if t['classe'] == 'apres_passe_aerienne' and t['longueur'] >= 20.0]
    print('tirs après une passe aérienne de 20 m ou plus : %d (%.2f par match), dont têtes %d' % (len(longs), len(longs) / n, sum(1 for t in longs if t['tete'])))
    print()
    print('=== (c) le deuxième défenseur ===')
    print('tacles du journal (duel, déclencheur tacle) : %d, soit %.2f par équipe et par match' % (tacles, tacles / n / 2))
    pos = contacts['pas de possession']
    for nom in ('un défenseur à 1,5 m ou moins', 'un TACLER à ce pas parmi eux', 'deux défenseurs à 1,5 m ou moins', 'deux défenseurs à 3 m ou moins'):
        base = contacts['un défenseur à 1,5 m ou moins'] if nom.startswith('un TACLER') else pos
        print(ligne('pas de possession : ' + nom, contacts[nom], base))
    tot = sum(motifs_autres.values())
    print('motif des défenseurs à 1,5 m ou moins du porteur (%d joueur-pas) : %s' % (tot, ', '.join('%s %.0f %%' % (c, 100 * x / tot) for c, x in motifs_autres.most_common(8))))
    tot = sum(deuxiemes.values())
    print('motif des défenseurs à 3 m ou moins quand ils sont deux ou plus (%d joueur-pas) : %s' % (tot, ', '.join('%s %.0f %%' % (c, 100 * x / tot) for c, x in deuxiemes.most_common(8))))
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
