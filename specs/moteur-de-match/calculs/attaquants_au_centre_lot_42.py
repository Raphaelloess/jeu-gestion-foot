# Lot 42. Usage : python3 -I attaquants_au_centre_lot_42.py match-N.journal.jsonl ...  (depuis jeu/sorties/matchs)
# Pour chaque centre du jeu (ligne `centre`, remise « non » : R223, l'ailier), où sont les attaquants et les défenseurs
#  - au départ du centre (le pas de l'événement),
#  - à l'arrivée du ballon (pas_fin),
# et la vitesse de chaque attaquant (déplacement sur 5 pas, 0,5 s, avant le départ). Surface de réparation : 16,5 m de profondeur, 20,16 m de demi-largeur.
import json, sys, math, statistics as S
from collections import Counter

sys.path.insert(0, __file__.rsplit('/', 1)[0] if '/' in __file__ else '.')
import precision_des_passes_moteur as pm  # noqa: E402  (wilson : intervalle à 95 % d'une fréquence)


def pc(k, n):
    lo, hi = pm.wilson(k, n)
    return '%.1f %% [%.1f ; %.1f] (%d sur %d)' % (100 * k / n if n else 0.0, lo, hi, k, n)

LONG, DEMI_LARG, PROF = 105.0, 34.0, 16.5
SURF_Y = 20.16


def lire(ch):
    ev = []; sens = {}
    with open(ch, encoding='utf-8') as f:
        for l in f:
            if l.startswith('{"type":"evenement"'):
                e = json.loads(l)
                if e['genre'] == 'centre' and e.get('remise') == 'non': ev.append(e)
                if e['genre'] == 'debut_de_periode': sens[e['pas']] = e['sens']
    return ev, sens


def trames(ch, pas_utiles):
    t = {}
    with open(ch, encoding='utf-8') as f:
        for l in f:
            if l.startswith('{"type": "trame"') or l.startswith('{"type":"trame"'):
                # lecture rapide du pas avant de décoder toute la ligne
                d = json.loads(l)
                if d['pas'] in pas_utiles: t[d['pas']] = d
    return t


def main(chemins):
    nb = 0; stats = Counter(); vit = []; d_pt_arr = []; dist_aut = []; par_cas = []
    n_eq = 2 * len(chemins)
    for ch in chemins:
        ev, sens = lire(ch)
        utiles = set()
        for e in ev:
            utiles |= {e['pas'], e['pas'] - 5, e['pas_fin']} | set(range(e['pas'] - 60, e['pas'] + 1))
        T = trames(ch, utiles)
        for e in ev:
            sg = None
            for p in sorted(sens):
                if p <= e['pas']: sg = sens[p][e['equipe']]
            if sg is None or e['pas'] not in T or e['pas_fin'] not in T or (e['pas'] - 5) not in T: continue
            but_x = sg * LONG / 2
            def dans_surface(pos): return 0 <= sg * (but_x - pos[0]) <= PROF and abs(pos[1]) <= SURF_Y
            nb += 1
            eq, adv = e['equipe'], ('B' if e['equipe'] == 'A' else 'A')
            row = {}
            for nom, pas in (('depart', e['pas']), ('arrivee', e['pas_fin'])):
                tr = T[pas]
                att = [j for j in tr['joueurs'][eq] if j['numero'] != e['joueur'] and j['numero'] != 1]
                dfn = [j for j in tr['joueurs'][adv] if j['numero'] != 1]
                row[nom + '_att_surface'] = sum(1 for j in att if dans_surface(j['position']))
                row[nom + '_def_surface'] = sum(1 for j in dfn if dans_surface(j['position']))
                pt = e['point_vise']
                row[nom + '_att_2m'] = sum(1 for j in att if math.dist(j['position'], pt) <= 2.0)
                row[nom + '_def_2m'] = sum(1 for j in dfn if math.dist(j['position'], pt) <= 2.0)
            # vitesse des attaquants qui sont à moins de 20 m de la zone visée au départ, et temps pour atteindre le point visé à cette vitesse
            tr0, trm = T[e['pas']], T[e['pas'] - 5]
            vol = (e['pas_fin'] - e['pas']) / 10
            row['vol_s'] = vol
            a_temps = 0
            for j in tr0['joueurs'][eq]:
                if j['numero'] in (e['joueur'], 1): continue
                j0 = [x for x in trm['joueurs'][eq] if x['numero'] == j['numero']][0]
                v = math.dist(j['position'], j0['position']) / 0.5
                d = math.dist(j['position'], e['point_vise'])
                if d <= 25: vit.append(v)
                # peut-il être au point visé à l'arrivée, à sa vitesse actuelle, avec une marge d'une seconde de réaction ? (borne basse : vitesse de course 7 m/s)
                if d <= 7.0 * (vol - 0.5 if vol > 0.5 else 0.0): a_temps += 1
            row['joueurs_pouvant_arriver'] = a_temps
            # l'avance de l'appel : depuis combien de pas consécutifs, avant le centre, au moins un joueur de l'équipe est en « appel_surface » ; combien le sont au départ
            row['appelants'] = sum(1 for j in tr0['joueurs'][eq] if j['motif'] == 'appel_surface')
            avance = 0
            for q in range(e['pas'], e['pas'] - 61, -1):
                if q not in T or not any(j['motif'] == 'appel_surface' for j in T[q]['joueurs'][eq]): break
                avance += 1
            row['avance_s'] = avance / 10
            pen = (sg * (LONG / 2 - 11.0), 0.0)
            row['dist_appelants'] = [math.dist(j['position'], pen) for j in tr0['joueurs'][eq] if j['motif'] == 'appel_surface']
            # le centreur : depuis quand a-t-il le ballon (fenêtre de 6 s), d'où (distance à la ligne de but adverse) ; la distance des appelants quand il a pris le ballon
            deb = e['pas']
            while deb - 1 in T and T[deb - 1]['ballon']['porteur'] == {'equipe': eq, 'numero': e['joueur']}: deb -= 1
            row['tenu_s'] = (e['pas'] - deb) / 10 if deb - 1 in T else None
            if deb in T and row['tenu_s'] is not None:
                pj = [j for j in T[deb]['joueurs'][eq] if j['numero'] == e['joueur']][0]['position']
                row['u_prise'] = LONG / 2 - sg * pj[0]
                row['u_centre'] = LONG / 2 - sg * e['position'][0]
            # la ligne de hors-jeu au départ du centre : l'avant-dernier adversaire (gardien compris), en distance à la ligne de but adverse
            dist = sorted(LONG / 2 - sg * j['position'][0] for j in tr0['joueurs'][adv])
            row['ligne_hj'] = dist[1]
            row['issue'] = e['issue']
            par_cas.append(row)
    n = len(par_cas)
    print('centres du jeu (R223) analysés : %d (%.1f par équipe et par match, %d graines)' % (n, n / n_eq, len(chemins)))
    def moy(k): return S.mean(r[k] for r in par_cas)
    def med(k): return S.median(r[k] for r in par_cas)
    for nom in ('depart', 'arrivee'):
        print('%s : attaquants dans la surface (hors centreur et gardien) moyenne %.2f médiane %.0f, aucun %.1f %%, au moins 2 %.1f %% ; défenseurs de champ dans la surface moyenne %.2f ; attaquants à 2 m du point visé : au moins un %.1f %% ; défenseurs à 2 m : au moins un %.1f %%'
              % (nom, moy(nom + '_att_surface'), med(nom + '_att_surface'), 100 * sum(1 for r in par_cas if r[nom + '_att_surface'] == 0) / n,
                 100 * sum(1 for r in par_cas if r[nom + '_att_surface'] >= 2) / n, moy(nom + '_def_surface'),
                 100 * sum(1 for r in par_cas if r[nom + '_att_2m'] >= 1) / n, 100 * sum(1 for r in par_cas if r[nom + '_def_2m'] >= 1) / n))
    for nom in ('depart', 'arrivee'):
        k = nom + '_att_surface'
        print('%s : attaquants dans la surface : 0 : %.1f %% ; 1 à 2 : %.1f %% ; 3 à 4 : %.1f %% ; 5 ou plus : %.1f %% (réel, CdM 2018, 949 centres : 1-2 : 60,8 %% ; 3-4 : 36,0 %% ; 5+ : 3,2 %%) ; défenseurs de champ : 0 à 3 : %.1f %% ; 4 à 6 : %.1f %% ; 7+ : %.1f %% (réel : 29,1 / 60,5 / 10,4)'
              % (nom, *(100 * sum(1 for r in par_cas if a <= r[k] <= b) / n for a, b in ((0, 0), (1, 2), (3, 4), (5, 11))),
                 *(100 * sum(1 for r in par_cas if a <= r[nom + '_def_surface'] <= b) / n for a, b in ((0, 3), (4, 6), (7, 11)))))
    print('durée de vol du centre : médiane %.1f s ; attaquants pouvant atteindre le point visé à 7 m/s avant l\'arrivée (réaction 0,5 s) : moyenne %.2f ; aucun : %.1f %%'
          % (med('vol_s'), moy('joueurs_pouvant_arriver'), 100 * sum(1 for r in par_cas if r['joueurs_pouvant_arriver'] == 0) / n))
    vit.sort()
    print('vitesse (m/s) des coéquipiers à 25 m ou moins du point visé au départ : médiane %.2f, p75 %.2f, p90 %.2f (n = %d)' % (S.median(vit), vit[3 * len(vit) // 4], vit[9 * len(vit) // 10], len(vit)))
    av = sorted(r['avance_s'] for r in par_cas)
    print('appel R179 au départ du centre : appelants moyenne %.2f ; aucun %.1f %% ; depuis combien de temps (secondes consécutives, plafond 6 s) : médiane %.1f, p75 %.1f ; moins de 1 s : %.1f %%' % (moy('appelants'), 100 * sum(1 for r in par_cas if r['appelants'] == 0) / n, S.median(av), av[3 * len(av) // 4], 100 * sum(1 for x in av if x < 1.0) / n))
    dd = sorted(x for r in par_cas for x in r['dist_appelants'])
    if dd: print('distance des appelants au point de penalty au départ du centre : médiane %.1f m, p75 %.1f m (n = %d)' % (S.median(dd), dd[3 * len(dd) // 4], len(dd)))
    tn = [r for r in par_cas if r.get('tenu_s') is not None]
    if tn:
        ts = sorted(r['tenu_s'] for r in tn); up = sorted(r['u_prise'] for r in tn)
        print('le centreur tient le ballon (fenêtre 6 s, n = %d) : médiane %.1f s, p75 %.1f s ; il l\'a pris à %.1f m de la ligne de but en médiane (p75 %.1f) et centre à %.1f m ; pris dans le dernier tiers (35 m ou moins) : %.1f %% ; pris plus loin que 45 m : %.1f %%'
              % (len(tn), S.median(ts), ts[3 * len(ts) // 4], S.median(up), up[3 * len(up) // 4], S.median(r['u_centre'] for r in tn), 100 * sum(1 for x in up if x <= 35) / len(up), 100 * sum(1 for x in up if x > 45) / len(up)))
    lh = sorted(r['ligne_hj'] for r in par_cas)
    print('ligne de hors-jeu (avant-dernier adversaire, gardien compris) au départ du centre : à %.1f m de la ligne de but en médiane (p25 %.1f, p75 %.1f) ; à plus de 16,5 m (hors de la surface) : %.1f %% des centres' % (S.median(lh), lh[len(lh) // 4], lh[3 * len(lh) // 4], 100 * sum(1 for x in lh if x > PROF) / len(lh)))
    sans = [r for r in par_cas if r['depart_att_surface'] == 0]
    print('centres sans attaquant dans la surface au départ : %d ; dont ligne de hors-jeu à plus de 16,5 m : %.1f %% ; ligne médiane %.1f m' % (len(sans), 100 * sum(1 for r in sans if r['ligne_hj'] > PROF) / max(len(sans), 1), S.median(r['ligne_hj'] for r in sans) if sans else 0))
    print('Intervalles de Wilson à 95 %% : au départ du centre, aucun attaquant dans la surface %s ; au moins deux %s ; à l\'arrivée, aucun %s ; appel depuis moins d\'une seconde %s ; aucun attaquant ne peut atteindre le point visé %s ; ligne de hors-jeu hors de la surface %s'
          % (pc(sum(1 for r in par_cas if r['depart_att_surface'] == 0), n), pc(sum(1 for r in par_cas if r['depart_att_surface'] >= 2), n), pc(sum(1 for r in par_cas if r['arrivee_att_surface'] == 0), n),
             pc(sum(1 for x in av if x < 1.0), n), pc(sum(1 for r in par_cas if r['joueurs_pouvant_arriver'] == 0), n), pc(sum(1 for x in lh if x > PROF), n)))
    print('issues :', dict(Counter(r['issue'] for r in par_cas)))


main(sys.argv[1:])
