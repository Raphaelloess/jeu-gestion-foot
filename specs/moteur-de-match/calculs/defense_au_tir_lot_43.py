#!/usr/bin/env python3
"""Lot 43. La défense au moment du tir et du centre : combien de défenseurs devant le but, à quelle hauteur est la ligne, et comment elle se replie.

Usage (depuis jeu/sorties/matchs) : python3 -I defense_au_tir_lot_43.py match-N.journal.jsonl ...

Pour chaque tir (ligne « tir ») et chaque centre de jeu (ligne « centre », remise « non », celui de R223), lu à l'état du pas d'avant l'événement (la décision) :
- « dans la surface » : défenseurs de champ à 16,5 m ou moins de la ligne de but et à 20,16 m ou moins de l'axe (le gardien, numéro 1, jamais compté) ;
- « côté but » : défenseurs de champ plus près de la ligne de but que le ballon, dans la largeur de la surface (au plus 20,16 m de l'axe) ;
- la ligne défensive : les joueurs de « ligne_defensive » de l'en-tête (les quatre arrières) : profondeur moyenne et profondeur du plus haut, en mètres depuis leur ligne de but ;
- les milieux : les joueurs de « ligne_du_milieu » de l'en-tête : combien sont dans la moitié de terrain de leur but, profondeur moyenne ;
- le repli : l'état trois secondes avant, et à l'entrée du ballon dans le dernier tiers (dernier pas depuis lequel le ballon est resté à 35 m ou moins de la ligne de but,
  la durée de cette séquence est notée) ; vitesse de repli de la ligne = recul de la profondeur moyenne de la ligne divisé par la durée.
Réel : centres de la Coupe du monde 2018 (949, recherche/tactique/14-decision-de-centrer.md, fait 5) : de 0 à 3 défenseurs dans la surface 29,1 %, de 4 à 6 60,5 %, 7 ou plus 10,4 % ;
tirs concédés dans la surface d'une équipe de Premier League : six défenseurs en moyenne (recherche/tactique/01-effets-tactiques-etapes-1-2.md, C3, S13, une équipe).
La sortie dit aussi « Quand l'adversaire a le ballon dans son dernier tiers » : la profondeur de la ligne sur tous les pas où le ballon est à 35 m ou moins du but défendu.
Les intervalles sont ceux de Wilson à 95 %.
"""
import json
import statistics as S
import sys
from collections import Counter

sys.path.insert(0, __file__.rsplit('/', 1)[0] if '/' in __file__ else '.')
import precision_des_passes_moteur as pm  # noqa: E402  (wilson : intervalle à 95 % d'une fréquence)

DEMI_LONG = 52.5
PROF_SURFACE, DEMI_SURFACE = 16.5, 20.16
DERNIER_TIERS = 35.0
TROIS_S = 30


def pc(k, n):
    lo, hi = pm.wilson(k, n)
    return '%.1f %% [%.1f ; %.1f] (%d sur %d)' % (100 * k / n if n else 0.0, lo, hi, k, n)


def lire(chemin):
    """Les événements utiles, les sens d'attaque, l'en-tête, et pour chaque pas les mesures de chaque équipe comme défenseur."""
    evs, sens, entete = [], {}, None
    with open(chemin, encoding='utf-8') as f:
        for l in f:
            if l.startswith('{"type": "entete"') or l.startswith('{"type":"entete"'):
                entete = json.loads(l)
            elif l.startswith('{"type":"evenement"'):
                e = json.loads(l)
                if e['genre'] == 'tir' or (e['genre'] == 'centre' and e.get('remise') == 'non'):
                    evs.append(e)
                elif e['genre'] == 'debut_de_periode':
                    sens[e['pas']] = e['sens']
    return evs, sens, entete


def sens_a(sens, pas, equipe):
    sg = None
    for p in sorted(sens):
        if p <= pas:
            sg = sens[p][equipe]
    return sg


def mesures(chemin, sens, entete):
    """Pour chaque pas : la balle (x, y) et, pour chaque équipe vue comme défenseur, ses mesures. Un seul passage dans le fichier."""
    ligne = {q: entete['equipes'][q]['ligne_defensive'] for q in 'AB'}
    milieu = {q: entete['equipes'][q]['ligne_du_milieu'] for q in 'AB'}
    res = {}
    with open(chemin, encoding='utf-8') as f:
        for l in f:
            if not (l.startswith('{"type":"trame"') or l.startswith('{"type": "trame"')):
                continue
            t = json.loads(l)
            pas = t['pas']
            bx, by = t['ballon']['position']
            m = {'balle': (bx, by)}
            for q in 'AB':
                sg = sens_a(sens, pas, q)   # sens d'attaque de q ; il défend le but opposé
                prof = lambda x: sg * x + DEMI_LONG          # distance de x à la ligne de but de q
                j = t['joueurs'][q]
                champ = [(p['numero'], prof(p['position'][0]), abs(p['position'][1])) for p in j if p['numero'] != 1]
                bprof = prof(bx)
                m[q] = {
                    'surface': sum(1 for _, d, y in champ if d <= PROF_SURFACE and y <= DEMI_SURFACE),
                    'cote_but': sum(1 for _, d, y in champ if d < bprof and y <= DEMI_SURFACE),
                    'ligne': S.mean(d for n, d, _ in champ if n in ligne[q]),
                    'ligne_haut': max(d for n, d, _ in champ if n in ligne[q]),
                    'milieu': S.mean(d for n, d, _ in champ if n in milieu[q]),
                    'milieux_chez_eux': sum(1 for n, d, _ in champ if n in milieu[q] and d <= DEMI_LONG),
                    'dans_son_tiers': sum(1 for _, d, _ in champ if d <= DERNIER_TIERS),
                    'balle_prof': bprof,
                }
            res[pas] = m
    return res


def quartiles(v):
    v = sorted(v)
    return '%.1f [%.1f ; %.1f]' % (S.median(v), v[len(v) // 4], v[3 * len(v) // 4])


def main(chemins):
    lignes = {'tir': [], 'tir_surface': [], 'centre': []}
    dernier_tiers = []  # une mesure par pas où la balle est dans le dernier tiers adverse
    for ch in chemins:
        evs, sens, entete = lire(ch)
        M = mesures(ch, sens, entete)
        for pas, m in M.items():
            for d in 'AB':
                if m[d]['balle_prof'] <= DERNIER_TIERS:
                    dernier_tiers.append((m[d]['ligne'], m[d]['surface'], m[d]['dans_son_tiers']))
        for e in evs:
            att = e['equipe']; dfn = 'B' if att == 'A' else 'A'
            pas = e['pas'] - 1
            if pas not in M or pas - TROIS_S not in M:
                continue
            a, av = M[pas][dfn], M[pas - TROIS_S][dfn]
            # entrée dans le dernier tiers : on remonte tant que le ballon reste à 35 m ou moins de la ligne de but défendue
            p0 = pas
            while p0 - 1 in M and M[p0 - 1][dfn]['balle_prof'] <= DERNIER_TIERS:
                p0 -= 1
            duree = (pas - p0) / 10.0
            r = {'surface': a['surface'], 'cote_but': a['cote_but'], 'ligne': a['ligne'], 'ligne_haut': a['ligne_haut'], 'milieu': a['milieu'],
                 'milieux_chez_eux': a['milieux_chez_eux'], 'ligne_3s': av['ligne'], 'surface_3s': av['surface'], 'duree': duree,
                 'ligne_entree': M[p0][dfn]['ligne'], 'surface_entree': M[p0][dfn]['surface'], 'balle_prof': a['balle_prof'],
                 'dans_son_tiers': a['dans_son_tiers'], 'dans_son_tiers_entree': M[p0][dfn]['dans_son_tiers']}
            if e['genre'] == 'tir':
                lignes['tir'].append(r)
                x, y = e['position']
                sg = sens_a(sens, e['pas'], att)
                if DEMI_LONG - sg * x <= PROF_SURFACE and abs(y) <= DEMI_SURFACE:
                    lignes['tir_surface'].append(r)
            else:
                lignes['centre'].append(r)
    n_eq = 2 * len(chemins)
    for nom, titre in (('tir', 'Tirs (tous)'), ('tir_surface', 'Tirs partis de la surface'), ('centre', 'Centres de jeu (R223)')):
        L = lignes[nom]
        n = len(L)
        if not n:
            continue
        print('\n== %s : %d (%.1f par équipe et par match)' % (titre, n, n / n_eq))
        print('  défenseurs de champ dans la surface : 0 à 3 : %s' % pc(sum(1 for r in L if r['surface'] <= 3), n))
        print('                                        4 à 6 : %s' % pc(sum(1 for r in L if 4 <= r['surface'] <= 6), n))
        print('                                        7 ou plus : %s' % pc(sum(1 for r in L if r['surface'] >= 7), n))
        print('  nombre dans la surface : moyenne %.2f, médiane %.1f ; aucun défenseur : %s' % (S.mean(r['surface'] for r in L), S.median(r['surface'] for r in L), pc(sum(1 for r in L if r['surface'] == 0), n)))
        print('  côté but du ballon (largeur de la surface) : moyenne %.2f ; 0 : %s ; 1 à 3 : %s ; 4 ou plus : %s' % (
            S.mean(r['cote_but'] for r in L), pc(sum(1 for r in L if r['cote_but'] == 0), n), pc(sum(1 for r in L if 1 <= r['cote_but'] <= 3), n), pc(sum(1 for r in L if r['cote_but'] >= 4), n)))
        print('  ballon à (m de la ligne de but, médiane [quartiles]) : %s' % quartiles([r['balle_prof'] for r in L]))
        print('  ligne défensive, profondeur moyenne des quatre arrières : au tir %s ; trois secondes avant %s ; à l\'entrée dans le dernier tiers %s' % (
            quartiles([r['ligne'] for r in L]), quartiles([r['ligne_3s'] for r in L]), quartiles([r['ligne_entree'] for r in L])))
        print('  le plus haut des quatre arrières : %s ; milieux (profondeur moyenne) : %s ; milieux dans leur moitié : moyenne %.2f sur 4 ; joueurs de champ dans leur tiers défensif : moyenne %.2f (à l\'entrée %.2f)' % (
            quartiles([r['ligne_haut'] for r in L]), quartiles([r['milieu'] for r in L]), S.mean(r['milieux_chez_eux'] for r in L),
            S.mean(r['dans_son_tiers'] for r in L), S.mean(r['dans_son_tiers_entree'] for r in L)))
        print('  défenseurs dans la surface à l\'entrée du ballon dans le dernier tiers : moyenne %.2f ; 3 s avant le tir : %.2f ; au tir : %.2f' % (
            S.mean(r['surface_entree'] for r in L), S.mean(r['surface_3s'] for r in L), S.mean(r['surface'] for r in L)))
        dur = sorted(r['duree'] for r in L)
        print('  durée du ballon dans le dernier tiers avant l\'événement : médiane %.1f s, p25 %.1f, p75 %.1f' % (S.median(dur), dur[n // 4], dur[3 * n // 4]))
        v = sorted((r['ligne_entree'] - r['ligne']) / r['duree'] for r in L if r['duree'] >= 2.0)
        if v:
            print('  vitesse de repli de la ligne depuis l\'entrée, séquences de 2 s et plus (%d) : médiane %.2f m/s [%.2f ; %.2f] (positif : la ligne recule)' % (len(v), S.median(v), v[len(v) // 4], v[3 * len(v) // 4]))
        rec = [r['ligne_entree'] - r['ligne'] for r in L]
        print('  recul total de la ligne entre l\'entrée et l\'événement : médiane %.1f m, quartiles [%.1f ; %.1f]' % (S.median(rec), sorted(rec)[n // 4], sorted(rec)[3 * n // 4]))
    if dernier_tiers:
        n = len(dernier_tiers)
        print('\n== Quand l\'adversaire a le ballon dans son dernier tiers (35 m ou moins de la ligne de but de la défense), tous les pas, les deux équipes : %d pas' % n)
        print('  profondeur moyenne de la ligne : %s ; défenseurs dans la surface : moyenne %.2f ; joueurs de champ dans leur tiers défensif : moyenne %.2f' % (
            quartiles([x[0] for x in dernier_tiers]), S.mean(x[1] for x in dernier_tiers), S.mean(x[2] for x in dernier_tiers)))


if __name__ == '__main__':
    main(sys.argv[1:])
