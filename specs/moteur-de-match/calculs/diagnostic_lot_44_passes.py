"""Lot 44 : diagnostic par journaux des points (c) dégagement, (e) passe difficile et (f) tir sans attendre.
Usage : python3 -I diagnostic_lot_44_passes.py match-1.journal.jsonl:match-1.decisions.jsonl ...
(les décisions viennent de ./simu match --graine N --lots "$L" --notes-du-porteur).
Définitions : passe « reçue » = issue « recue » du journal ; « libre » = receveur dont l'adversaire le plus proche est à 4 m ou plus
(occasion.demarque_min) ; « sûre » = réussite estimée de 0,70 ou plus (passe_sure.pari) ; le tiers offensif commence à u >= 17,5.
"""
import sys
import json
import math
import collections
import numpy as np


def wilson(k, n, z=1.96):
    if n == 0: return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    h = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return ((c - h) / d, (c + h) / d)


def lire(chemin_j, chemin_d):
    ev, sens = [], []
    for l in open(chemin_j):
        if l.startswith('{"type":"evenement"'):
            e = json.loads(l)
            ev.append(e)
            if e['genre'] == 'debut_de_periode': sens.append((e['pas'], e['sens']))
    dec = {}
    for l in open(chemin_d):
        if l.startswith('{"genre":"decision"'):
            d = json.loads(l)
            dec[(d['pas'], d['equipe'], d['numero'])] = d
    return ev, sorted(sens, key=lambda x: x[0]), dec


def sens_a(sens, pas, equipe):
    s = sens[0][1]
    for p, x in sens:
        if p <= pas: s = x
    return s[equipe]


def main(args):
    passes = []   # (option, p, longueur, recue, adv_receveur, pression, u, issue)
    deg = []
    tirs_premiere = []
    matchs = 0
    for a in args:
        cj, cd = a.split(':')
        ev, sens, dec = lire(cj, cd)
        matchs += 1
        for e in ev:
            d = dec.get((e['pas'], e['equipe'], e['joueur'])) if e.get('joueur') else None
            u = (e['position'][0] * sens_a(sens, e['pas'], e['equipe']) + 52.5) if e.get('position') and e.get('equipe') else 0.0
            if e['genre'] == 'passe' and d and d['choix'].startswith('passe') and d.get('choix_cible') == e.get('vise'):
                o = next((o for o in d['options'] if o['option'] == d['choix'] and o.get('cible') == d['choix_cible']), None)
                if o:
                    passes.append({'option': d['choix'], 'p': o['p'], 'L': o['longueur_m'], 'recue': e['issue'] == 'recue', 'issue': e['issue'], 'adv': o.get('adv_receveur_m'),
                                   'pression': d['pression'], 'u': u, 'q': o.get('q'), 'note': o['note'], 'pas': e['pas'], 'eq': e['equipe'], 'num': e['joueur']})
            if e['genre'] == 'degagement' and d and d['choix'] == 'degagement':
                passes_o = [o for o in d['options'] if o['option'].startswith('passe')]
                libres = [o for o in passes_o if o['p'] >= 0.70 and (o.get('adv_receveur_m') or 0) >= 4.0 and o.get('longueur_m', 99) <= 25.0]
                libres_p = [o for o in passes_o if o['p'] >= 0.60 and (o.get('adv_receveur_m') or 0) >= 4.0]
                meilleure = max(passes_o, key=lambda o: o['note']) if passes_o else None
                dg = next(o for o in d['options'] if o['option'] == 'degagement')
                vx, vy = e['point_vise'][0] - e['position'][0], e['point_vise'][1] - e['position'][1]
                ax, ay = e['arrivee'][0] - e['position'][0], e['arrivee'][1] - e['position'][1]
                ang = math.degrees(abs(math.atan2(vx * ay - vy * ax, vx * ax + vy * ay)))
                deg.append({'u': u, 'issue': e['issue'], 'libres_sures': len(libres), 'libres_060': len(libres_p), 'note_deg': dg['note'], 'meilleure_passe': meilleure['note'] if meilleure else None,
                            'p_meilleure': meilleure['p'] if meilleure else None, 'pression': d['pression'], 'angle': ang, 'pas': e['pas'], 'eq': e['equipe'], 'num': e['joueur']})
        # tir sans attendre : le tireur a reçu le ballon (passe reçue ou tête) au même pas ou dans les 3 pas
        recus = collections.defaultdict(list)
        for e in ev:
            if e['genre'] == 'passe' and e['issue'] == 'recue' and e.get('touche_par'):
                t = e['touche_par']
                recus[(e['equipe'], t['numero'])].append((e['pas_fin'], e))
        for e in ev:
            if e['genre'] != 'tir': continue
            ls = [(pf, pe) for pf, pe in recus.get((e['equipe'], e['joueur']), []) if 0 <= e['pas'] - pf <= 12]
            if not ls: continue
            pf, pe = max(ls, key=lambda x: x[0])
            tirs_premiere.append({'delai': e['pas'] - pf, 'traj': pe.get('trajectoire'), 'L': math.hypot(pe['arrivee'][0] - pe['position'][0], pe['arrivee'][1] - pe['position'][1]),
                                  'issue': e['issue'], 'pas': e['pas'], 'eq': e['equipe'], 'tireur': e['joueur'], 'passeur': pe['joueur']})
    n = matchs
    print('=== (e) la réussite estimée des passes choisies, contre la réussite réelle (%d journaux, %d passes avec décision) ===' % (n, len(passes)))
    print('par type et par tranche de réussite estimée (p) : jouées par match ; reçues ; réussite estimée moyenne ; réussite réelle [Wilson 95 %]')
    for typ in ('passe_sol', 'passe_lobee'):
        for lo, hi in ((0, 0.4), (0.4, 0.5), (0.5, 0.6), (0.6, 0.7), (0.7, 0.8), (0.8, 0.9), (0.9, 1.01)):
            x = [r for r in passes if r['option'] == typ and lo <= r['p'] < hi]
            if not x: continue
            k = sum(r['recue'] for r in x)
            lw = wilson(k, len(x))
            print('  %-11s p de %.1f à %.1f : %6.1f par match ; réussite estimée %.2f ; réelle %.2f [%.2f ; %.2f] (%d)' % (typ, lo, min(hi, 1.0), len(x) / n, np.mean([r['p'] for r in x]), k / len(x), lw[0], lw[1], len(x)))
    for nom, f in (('lobées de 20 m ou plus', lambda r: r['option'] == 'passe_lobee' and r['L'] >= 20), ('lobées de 20 m ou plus arrivant à moins de 25 m du but (u de l\'arrivée non lu : passeur dans le tiers médian ou offensif, p < 0,5)', lambda r: r['option'] == 'passe_lobee' and r['L'] >= 20 and r['p'] < 0.5 and r['u'] >= -17.5), ('passes choisies avec p < 0,5', lambda r: r['p'] < 0.5), ('passes choisies avec p < 0,5 et un passeur sous pression (>= 0,8)', lambda r: r['p'] < 0.5 and r['pression'] >= 0.8)):
        x = [r for r in passes if f(r)]
        if not x: continue
        k = sum(r['recue'] for r in x); lw = wilson(k, len(x))
        print('  %s : %.1f par match, estimée %.2f, réelle %.2f [%.2f ; %.2f] (%d) ; valeur d\'arrivée q moyenne %.3f' % (nom, len(x) / n, np.mean([r['p'] for r in x]), k / len(x), lw[0], lw[1], len(x), np.mean([r['q'] or 0 for r in x])))
    tous = len(passes)
    k = sum(r['recue'] for r in passes)
    print('  toutes les passes avec décision : réussite estimée moyenne %.3f ; réelle %.3f' % (np.mean([r['p'] for r in passes]), k / tous))
    print('  part des passes choisies avec p < 0,5 : %.1f %% ; p < 0,6 : %.1f %%' % (100 * np.mean([r['p'] < 0.5 for r in passes]), 100 * np.mean([r['p'] < 0.6 for r in passes])))
    print('  repère réel : passes longues (32 m et plus) 10,5 %% des passes, réussite 40 à 65 %% ; passes en profondeur (smart pass) 1,9 %% des passes, 40,0 %% précises (Wyscout), fiches statistiques/05-table ligne 15, lot 40 §1.1')
    print()
    print('=== (c) le dégagement d\'un joueur de champ (%d dégagements, %.1f par match) ===' % (len(deg), len(deg) / n))
    if deg:
        k = len(deg)
        print('  issue : ' + ', '.join('%s %d' % (c, x) for c, x in collections.Counter(d['issue'] for d in deg).most_common()))
        print('  dans sa surface (u <= 16,5) : %.0f %% ; pression moyenne %.2f' % (100 * np.mean([d['u'] <= 16.5 for d in deg]), np.mean([d['pression'] for d in deg])))
        print('  au moins un coéquipier libre et sûr (réussite estimée >= 0,70, adversaire à 4 m ou plus, 25 m au plus) : %d sur %d (%.0f %%) ; avec p >= 0,60 : %d (%.0f %%)' % (sum(d['libres_sures'] > 0 for d in deg), k, 100 * np.mean([d['libres_sures'] > 0 for d in deg]), sum(d['libres_060'] > 0 for d in deg), 100 * np.mean([d['libres_060'] > 0 for d in deg])))
        print('  note du dégagement (médiane %.4f) contre la meilleure passe (médiane %.4f) ; meilleure passe positive dans %d cas' % (np.median([d['note_deg'] for d in deg]), np.median([d['meilleure_passe'] for d in deg if d['meilleure_passe'] is not None]), sum(1 for d in deg if d['meilleure_passe'] is not None and d['meilleure_passe'] > 0)))
        print('  angle entre la visée et l\'arrivée (degrés) : médiane %.0f, p90 %.0f, plus de 45° dans %.0f %% des dégagements (erreur de base : écart-type 10° ; facteur d\'erreur de la pression en plus)' % (np.median([d['angle'] for d in deg]), np.percentile([d['angle'] for d in deg], 90), 100 * np.mean([d['angle'] > 45 for d in deg])))
        sortie = [d for d in deg if d['issue'] == 'sortie']
        if sortie:
            print('  dégagements sortis en touche ou en fond : %d (%.0f %%) ; parmi eux, un coéquipier libre et sûr existait : %d (%.0f %%)' % (len(sortie), 100 * len(sortie) / k, sum(d['libres_sures'] > 0 for d in sortie), 100 * np.mean([d['libres_sures'] > 0 for d in sortie])))
        print('  le cas de Raphaël : A7, pas 25069 (graine 1) : voir plus bas, 1 ligne par dégagement avec coéquipier libre')
        for d in sorted(deg, key=lambda d: -d['libres_sures'])[:8]:
            print('     pas %d %s%d : %s, %d libres sûrs, dégagement %.4f, meilleure passe %s (p %.2f), pression %.2f, angle %.0f°' % (d['pas'], d['eq'], d['num'], d['issue'], d['libres_sures'], d['note_deg'], ('%.4f' % d['meilleure_passe']) if d['meilleure_passe'] is not None else '-', d['p_meilleure'] or 0, d['pression'], d['angle']))
    print()
    print('=== (f) le tir pris juste après une réception (%d tirs, %.1f par match) ===' % (len(tirs_premiere), len(tirs_premiere) / n))
    if tirs_premiere:
        k = len(tirs_premiere)
        print('  délai entre l\'arrivée du ballon et le tir : médiane %.1f s ; au même pas (tête ou volée) %d ; en 0,5 s ou moins %d' % (np.median([t['delai'] for t in tirs_premiere]) / 10, sum(t['delai'] == 0 for t in tirs_premiere), sum(t['delai'] <= 5 for t in tirs_premiere)))
        for traj in ('sol', 'lobee'):
            x = [t for t in tirs_premiere if t['traj'] == traj]
            if x: print('  passe %s : %d tirs, longueur médiane %.1f m, tirs cadrés %d' % (traj, len(x), np.median([t['L'] for t in x]), sum(1 for t in x if t['issue'] in ('cadre',))))
        x = [t for t in tirs_premiere if t['traj'] == 'lobee' and t['L'] >= 20]
        print('  tirs après une passe lobée de 20 m ou plus : %d (%.2f par match) ; au même pas : %d' % (len(x), len(x) / n, sum(t['delai'] == 0 for t in x)))
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
