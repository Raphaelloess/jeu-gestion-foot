"""Lot 44 : diagnostic par journaux de trois défauts vus par Raphaël (26 et 27/12) :
  (a) les joueurs s'arrêtent avec le ballon, (b) personne ne presse à la perte du ballon,
  (d) le porteur remonte le terrain entouré d'adversaires sans être pressé.
Usage : python3 -I diagnostic_lot_44.py match-1.journal.jsonl match-2.journal.jsonl ...
Les journaux viennent de ./simu match --graine N --lots "$L" (L = qualite/balayage/2026-12-23/candidate-ensemble.txt).
Rien ici ne touche au moteur. Le sens d'attaque se lit dans debut_de_periode (trames_lot_44.py), jamais à un pas fixe.
Définitions : « tiers offensif » = u >= 17,5 m (u = abscisse × sens d'attaque de l'équipe en possession) ;
vitesse = déplacement sur 3 pas / 0,3 s ; « immobile » = moins de 0,5 m/s ; les pas d'attente d'une remise en jeu
(de phase_arretee à remise_en_jeu) sont écartés ; « presseur » = motif pressing, cadrage, engagement, interception ou ballon_libre.
"""
import sys
import os
import math
import collections
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from trames_lot_44 import charger

MOTIFS_PRESSEURS = ('pressing', 'cadrage', 'engagement', 'interception', 'ballon_libre')


def vitesses(m):
    """vit[p, e, i] : vitesse (m/s) du joueur i au pas p, sur 3 pas."""
    v = np.zeros((m.n, 2, 11))
    d = m.pos[3:] - m.pos[:-3]
    v[:-3] = np.hypot(d[..., 0], d[..., 1]) / 0.3
    return v


def pas_d_attente(m):
    """Les pas d'attente d'une remise en jeu : de la dernière phase_arretee à la remise jouée."""
    attente = np.zeros(m.n, dtype=bool)
    debut = None
    for e in sorted(m.ev, key=lambda e: e['pas']):
        if e['genre'] == 'phase' and e['issue'] == 'phase_arretee':
            debut = e['pas']
        elif e['genre'] == 'remise_en_jeu' and debut is not None:
            attente[debut:min(e['pas'] + 1, m.n)] = True
            debut = None
    attente |= np.array([s == 'mort' for s in m.etat])
    return attente


def u_de(m, p, eq):
    return m.balle[p, 0] * m.sens[p, eq]


def immobilite(m, v, attente):
    """(a) Le porteur et ses coéquipiers pendant la possession."""
    r = collections.defaultdict(float)
    longueurs = []
    courant = 0
    for p in range(m.n - 3):
        e, num = m.porteur[p]
        if e < 0 or attente[p]:
            if courant >= 5: longueurs.append((courant, 'x'))
            courant = 0
            continue
        tier = u_de(m, p, e) >= 17.5
        cles = ['tout'] + (['offensif'] if tier else [])
        vp = v[p, e, num - 1]
        mates = [v[p, e, i] for i in range(1, 11) if i != num - 1 and not np.isnan(v[p, e, i])]
        if not mates: continue
        for c in cles:
            r[c + ' pas'] += 1
            r[c + ' porteur immobile'] += vp < 0.5
            r[c + ' vitesse porteur'] += vp
            r[c + ' vitesse coequipiers'] += float(np.mean(mates))
            r[c + ' coequipiers immobiles (part)'] += float(np.mean([x < 0.5 for x in mates]))
            r[c + ' porteur et 3 coequipiers ou plus immobiles'] += (vp < 0.5) and sum(x < 0.5 for x in mates) >= 3
            r[c + ' porteur et tous les coequipiers immobiles'] += (vp < 0.5) and all(x < 0.5 for x in mates)
        if vp < 0.5:
            courant += 1
        else:
            if courant >= 5: longueurs.append((courant, 't' if tier else 'o'))
            courant = 0
    r['arrets >= 0,5 s'] = len(longueurs)
    r['arrets >= 1 s'] = sum(1 for l, _ in longueurs if l >= 10)
    r['arrets >= 2 s'] = sum(1 for l, _ in longueurs if l >= 20)
    return r


def arrets_et_choix(m, v, attente, chemin_decisions):
    """(a2) Pourquoi le porteur s'arrête-t-il : la décision prise pendant l'arrêt (choix, adversaire le plus proche, pression)."""
    import json
    dec = collections.defaultdict(list)
    for l in open(chemin_decisions):
        if not l.startswith('{"genre":"decision"'): continue
        d = json.loads(l)
        dec[(d['equipe'], d['numero'])].append(d)
    runs = []
    courant = None
    for p in range(m.n - 3):
        e, num = m.porteur[p]
        immobile = e >= 0 and not attente[p] and v[p, e, num - 1] < 0.5
        if immobile and courant is None:
            courant = (p, e, num)
        elif courant is not None and (not immobile or (e, num) != (courant[1], courant[2])):
            if p - courant[0] >= 10: runs.append((courant[0], p, courant[1], courant[2]))
            courant = None
    out = []
    for (a, b, e, num) in runs:
        ds = [d for d in dec[('AB'[e], num)] if a - 5 <= d['pas'] <= b]
        if not ds: continue
        d0 = ds[0]
        out.append({'duree_s': (b - a) / 10, 'choix': [d['choix'] for d in ds], 'adv': d0['adv_proche_m'], 'pression': d0['pression'],
                    'u': m.balle[a, 0] * m.sens[a, e], 'phase': d0['phase']})
    return out


def distance_parcourue(m):
    d = np.hypot(*(m.pos[1:] - m.pos[:-1]).transpose(3, 0, 1, 2)) if False else np.sqrt(((m.pos[1:] - m.pos[:-1]) ** 2).sum(-1))
    d = np.nan_to_num(d)
    # km par équipe, gardien compris ; et vitesse moyenne d'un joueur de champ
    return d.sum(axis=(0, 2)) / 1000.0, d[:, :, 1:].sum() / (m.n * 20) * 10.0


def perdes(m, v):
    """(b) Chaque perte de balle en jeu (interception, tacle, ballon libre, gardien) : que fait l'équipe qui la subit ?"""
    sortie = []
    for e in m.ev:
        if e['genre'] != 'possession' or e['perdue_par'] is None or e['issue'] == 'remise':
            continue
        p = e['pas']
        if p + 70 >= m.n: continue
        eq_gagne = 0 if e['equipe'] == 'A' else 1
        eq = 1 - eq_gagne  # l'équipe qui a perdu le ballon
        b = m.balle[p]
        u = b[0] * m.sens[p, eq]
        d = np.hypot(*(m.pos[p:p + 61, eq] - m.balle[p:p + 61, None, :]).transpose(2, 0, 1))  # (61, 11)
        d = np.nan_to_num(d, nan=1e9)  # un joueur expulsé n'est plus sur le terrain
        d[:, 0] = 1e9  # le gardien ne compte pas
        d0 = d[0].copy()
        proches = np.argsort(d0)[:4]
        res = {'pas': p, 'eq': eq, 'u': u, 'issue': e['issue'], 'dist': d0[proches], 'rayon_8': int((d0 < 8).sum()), 'rayon_15': int((d0 < 15).sum())}
        # le porteur adverse : le joueur qui vient de prendre le ballon
        # courses vers le ballon pendant 3 s : vitesse moyenne des 4 plus proches, et leur part de motifs « presseur »
        res['v_moy_3s'] = float(np.mean([np.nan_to_num(v[p:p + 30, eq, i]).mean() for i in proches]))
        res['presseurs_0_3s'] = sum(any(m.motif[q, eq, i] in MOTIFS_PRESSEURS for q in range(p, p + 30)) for i in proches)
        res['presseurs_pas0'] = sum(m.motif[p + 1, eq, i] in MOTIFS_PRESSEURS for i in proches)
        # un joueur expulsé dans les 5 s (distance 1e9) ne compte pas dans ces deux moyennes
        valides = [i for i in proches if d[:51, i].max() < 1e8]
        res['approche_5s'] = float(np.mean([d0[i] - d[50, i] for i in valides])) if valides else float('nan')
        res['plus_proche_5s'] = float(np.mean([d[:51, i].min() for i in valides])) if valides else float('nan')
        # récupération par l'équipe dans les 6 s
        rec = False
        for f in m.ev:
            if f['genre'] == 'possession' and p < f['pas'] <= p + 60 and f['equipe'] == 'AB'[eq] and f['issue'] != 'remise':
                rec = True
        res['recupere_6s'] = rec
        # le ballon est-il perdu pour de bon (tir, sortie) ? on ne le sait pas ici : seul « récupéré en jeu » est compté
        sortie.append(res)
    return sortie


def possessions(m, attente):
    """Durées (s) de toutes les possessions individuelles : pas consécutifs d'un même porteur, hors attente d'une remise."""
    out = []
    p = 0
    while p < m.n:
        e, num = m.porteur[p]
        if e < 0 or attente[p]:
            p += 1; continue
        q = p
        while q < m.n and m.porteur[q][0] == e and m.porteur[q][1] == num and not attente[q]:
            q += 1
        out.append((q - p) / 10.0)
        p = q
    return out


def porteur_escorte(m, v, attente):
    """(d) Les possessions où le porteur avance avec un adversaire à 3 m ou moins, sans qu'aucun presseur ne l'engage."""
    cas = []
    p = 0
    n = m.n - 3
    while p < n:
        e, num = m.porteur[p]
        if e < 0 or attente[p]:
            p += 1; continue
        q = p
        while q < n and m.porteur[q][0] == e and m.porteur[q][1] == num and not attente[q]:
            q += 1
        if q - p >= 30:  # 3 s au moins
            ds = np.hypot(*(m.pos[p:q, 1 - e] - m.pos[p:q, e, num - 1][:, None, :]).transpose(2, 0, 1))
            ds[:, 0] = 1e9
            proche = (ds < 3.0).sum(axis=1)
            pr = sum(1 for k in range(p, q) if any(m.motif[k, 1 - e, i] in ('pressing', 'engagement') for i in range(11)))
            avance = (m.pos[q - 1, e, num - 1, 0] - m.pos[p, e, num - 1, 0]) * m.sens[p, e]
            cas.append({'pas': p, 'duree_s': (q - p) / 10, 'eq': e, 'num': num, 'avance_m': float(avance),
                        'part_avec_adv_3m': float((proche >= 1).mean()), 'part_avec_2_adv_3m': float((proche >= 2).mean()),
                        'pas_avec_pressing': pr / (q - p), 'vitesse_moy': float(v[p:q, e, num - 1].mean())})
        p = q
    return cas


def survie_gamma(x, k=2.29, theta=1.09, pas=0.001):
    """P(X > x) pour la durée d'une possession individuelle réelle (loi gamma, fiche statistiques/08 et tactique/02, D14)."""
    s = 0.0
    t = pas / 2
    c = math.lgamma(k) + k * math.log(theta)
    while t < x:
        s += math.exp((k - 1) * math.log(t) - t / theta - c) * pas
        t += pas
    return 1 - s


def main(chemins):
    tot = collections.defaultdict(float)
    toutes_pertes, tous_cas, tous_arrets, toutes_durees = [], [], [], []
    for ch in chemins:
        ch, _, chd = ch.partition(':')
        m = charger(ch)
        v = vitesses(m)
        att = pas_d_attente(m)
        r = immobilite(m, v, att)
        for k, x in r.items(): tot[k] += x
        km, vm = distance_parcourue(m)
        tot['km A'] += km[0]; tot['km B'] += km[1]; tot['vitesse champ'] += vm; tot['matchs'] += 1
        if chd: tous_arrets += arrets_et_choix(m, v, att, chd)
        toutes_pertes += perdes(m, v)
        tous_cas += porteur_escorte(m, v, att)
        toutes_durees += possessions(m, att)
        print('journal', ch, 'lu', file=sys.stderr)
    n = tot['matchs']
    print('=== (a) immobilité (%d journaux) ===' % n)
    print('distance parcourue par équipe et par match : %.1f km (A), %.1f km (B) ; réel 108 à 115 km (recherche/statistiques/05-table, ligne 29) ; vitesse moyenne d\'un joueur de champ sur l\'horloge du match (64,6 min) : %.2f m/s' % (tot['km A'] / n, tot['km B'] / n, tot['vitesse champ'] / n))
    for c in ('tout', 'offensif'):
        pas = tot[c + ' pas']
        print('possession, %s : %d pas (%.0f s par match)' % (c, pas, pas / n / 10))
        print('   vitesse moyenne du porteur %.2f m/s ; des coéquipiers %.2f m/s' % (tot[c + ' vitesse porteur'] / pas, tot[c + ' vitesse coequipiers'] / pas))
        print('   porteur immobile : %.1f %% des pas ; coéquipiers immobiles (part moyenne) : %.1f %%' % (100 * tot[c + ' porteur immobile'] / pas, 100 * tot[c + ' coequipiers immobiles (part)'] / pas))
        print('   porteur et 3 coéquipiers ou plus immobiles : %.1f %% ; porteur et tous les coéquipiers : %.2f %%' % (100 * tot[c + ' porteur et 3 coequipiers ou plus immobiles'] / pas, 100 * tot[c + ' porteur et tous les coequipiers immobiles'] / pas))
    if tous_arrets:
        k = len(tous_arrets)
        print('arrêts d\'au moins 1 s du porteur (avec une décision dans l\'arrêt) : %d (%.1f par match)' % (k, k / n))
        premiers = collections.Counter(a['choix'][0] for a in tous_arrets)
        print('   choix de la première décision de l\'arrêt : ' + ', '.join('%s %.0f %%' % (c, 100 * x / k) for c, x in premiers.most_common(6)))
        libres = [a for a in tous_arrets if a['adv'] >= 5.0]
        print('   adversaire le plus proche à 5 m ou plus : %.0f %% des arrêts ; pression nulle : %.0f %%' % (100 * len(libres) / k, 100 * sum(1 for a in tous_arrets if a['pression'] == 0) / k))
        print('   durée de l\'arrêt (s) : médiane %.1f, p90 %.1f ; dans le tiers offensif (u >= 17,5) : %.0f %% des arrêts' % (np.median([a['duree_s'] for a in tous_arrets]), np.percentile([a['duree_s'] for a in tous_arrets], 90), 100 * sum(1 for a in tous_arrets if a['u'] >= 17.5) / k))
        temp = [a for a in tous_arrets if a['choix'][0] == 'temporisation']
        if temp: print('   arrêts dont la première décision est la temporisation : %d (%.0f %%), adversaire médian à %.1f m, pression médiane %.2f' % (len(temp), 100 * len(temp) / k, np.median([a['adv'] for a in temp]), np.median([a['pression'] for a in temp])))
    print('arrêts du porteur par match : >= 0,5 s %.1f ; >= 1 s %.1f ; >= 2 s %.1f' % (tot['arrets >= 0,5 s'] / n, tot['arrets >= 1 s'] / n, tot['arrets >= 2 s'] / n))
    print()
    print('=== (b) la perte du ballon en jeu : que fait l\'équipe qui perd ? (%d pertes) ===' % len(toutes_pertes))
    for nom, f in (('toutes les pertes', lambda r: True), ('perte dans le tiers offensif de l\'équipe qui perd (u >= 17,5)', lambda r: r['u'] >= 17.5), ('perte dans sa surface adverse (u >= 36)', lambda r: r['u'] >= 36.0), ('perte dans son propre tiers défensif (u <= -17,5)', lambda r: r['u'] <= -17.5)):
        x = [r for r in toutes_pertes if f(r)]
        if not x: continue
        k = len(x)
        print('%s : %d' % (nom, k))
        print('   joueurs de champ à moins de 8 m du ballon au pas de la perte : %.2f ; à moins de 15 m : %.2f' % (np.mean([r['rayon_8'] for r in x]), np.mean([r['rayon_15'] for r in x])))
        print('   distance des 4 plus proches (m) : ' + ' / '.join('%.1f' % np.mean([r['dist'][i] for r in x]) for i in range(4)))
        print('   vitesse moyenne des 4 plus proches sur les 3 s qui suivent : %.2f m/s' % np.mean([r['v_moy_3s'] for r in x]))
        print('   parmi les 4 plus proches, avec un motif presseur à un moment des 3 s : %.2f ; au pas suivant la perte : %.2f' % (np.mean([r['presseurs_0_3s'] for r in x]), np.mean([r['presseurs_pas0'] for r in x])))
        print('   distance la plus courte au ballon atteinte en 5 s (moyenne des 4 plus proches) : %.1f m ; rapprochement en 5 s : %.1f m' % (np.nanmean([r['plus_proche_5s'] for r in x]), np.nanmean([r['approche_5s'] for r in x])))
        a = sum(r['recupere_6s'] for r in x)
        print('   ballon repris par l\'équipe dans les 6 s : %d sur %d (%.1f %%)' % (a, k, 100 * a / k))
    print()
    print('=== (d) le porteur qui avance (possession d\'au moins 3 s, un seul joueur) (%d cas, %.1f par match) ===' % (len(tous_cas), len(tous_cas) / n))
    d = tous_cas
    durees = [c['duree_s'] for c in d]
    print('durées : médiane %.1f s, p90 %.1f s, max %.1f s' % (np.median(durees), np.percentile(durees, 90), max(durees)))
    for seuil in (5, 8, 10):
        print('possessions d\'un joueur de plus de %d s : %d (%.2f par match)' % (seuil, sum(1 for x in durees if x > seuil), sum(1 for x in durees if x > seuil) / n))
    long_ = [c for c in d if c['duree_s'] >= 5 and c['part_avec_adv_3m'] >= 0.7]
    print('possessions d\'au moins 5 s avec un adversaire à 3 m ou moins pendant 70 %% du temps : %d (%.2f par match) ; avance médiane %.1f m ; part du temps avec 2 adversaires à 3 m : %.0f %% ; pas où un adversaire a le motif pressing ou engagement : %.1f %%' % (len(long_), len(long_) / n, np.median([c['avance_m'] for c in long_]) if long_ else 0, 100 * np.mean([c['part_avec_2_adv_3m'] for c in long_]) if long_ else 0, 100 * np.mean([c['pas_avec_pressing'] for c in long_]) if long_ else 0))
    print('repère réel : durée d\'une possession individuelle, loi gamma (forme 2,29 ; échelle 1,09 s ; moyenne 2,5 s ; D14, J1 League) : P(> 5 s) = %.3f, P(> 8 s) = %.4f, P(> 10 s) = %.5f' % (survie_gamma(5), survie_gamma(8), survie_gamma(10)))
    nd = len(toutes_durees)
    print('toutes les possessions individuelles du moteur (%d, %.0f par match) : durée moyenne %.2f s, médiane %.1f s' % (nd, nd / n, np.mean(toutes_durees), np.median(toutes_durees)))
    for seuil in (3, 5, 8, 10):
        k = sum(1 for x in toutes_durees if x > seuil)
        print('   plus de %d s : %d (%.2f %% des possessions du moteur) ; réel (gamma) : %.2f %%' % (seuil, k, 100 * k / nd, 100 * survie_gamma(seuil)))
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
