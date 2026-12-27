# Lot 42. Usage : python3 -I appel_du_receveur_lot_42.py match-N.decisions.jsonl ...  (depuis jeu/sorties/matchs, après `./simu match --graine N --lots ... --notes-du-porteur`)
# Mesure, sur les notes du porteur : quand il choisit de passer, le receveur choisi était-il déjà « offert » (ligne ouverte, passe sûre, adversaire loin) avant ?
# Combien de temps le porteur garde-t-il le ballon quand une passe sûre est ouverte ? A quel moment le receveur perd-il son avantage ?
# Définitions (toutes lues dans donnees/reglages/agents.json) : passe sûre = passe au sol, réussite estimée >= passe_sure.pari (0,70), longueur <= passe_sure.longueur_max (25 m) ;
# ouverte = ligne non fermée (fermeture 0) ; démarqué = adversaire le plus proche du receveur à occasion.demarque_min (4 m) ou plus ; « offert » = les trois.
# Une décision tombe tous les 5 pas (0,5 s) tant que le porteur garde le ballon ; « possession_pas » compte les pas depuis qu'il a le ballon.
import json, sys, statistics as S
from collections import Counter, defaultdict

sys.path.insert(0, __file__.rsplit('/', 1)[0] if '/' in __file__ else '.')
import precision_des_passes_moteur as pm  # noqa: E402  (wilson : intervalle à 95 % d'une fréquence)


def pc(k, n):
    lo, hi = pm.wilson(k, n)
    return '%.1f %% [%.1f ; %.1f] (%d sur %d)' % (100 * k / n if n else 0.0, lo, hi, k, n)

PARI, LONG_MAX, DEMARQUE = 0.70, 25.0, 4.0


def offert(o):
    return (o['option'] == 'passe_sol' and o['p'] >= PARI and o['longueur_m'] <= LONG_MAX
            and o['fermeture'] == 0 and (o['adv_receveur_m'] or 0) >= DEMARQUE)


def passe_sure(o):
    return o['option'] == 'passe_sol' and o['p'] >= PARI and o['longueur_m'] <= LONG_MAX


def lire(chemin):
    with open(chemin, encoding='utf-8') as f:
        for l in f:
            if l.startswith('{"genre":"decision"'):
                yield json.loads(l)


def main(chemins):
    prises = []            # une prise = les décisions consécutives d'un même joueur dans une même possession
    for ch in chemins:
        cur = None
        for d in lire(ch):
            cle = (ch, d['equipe'], d['numero'])
            if cur and cur['cle'] == cle and d['possession_pas'] > cur['dern']['possession_pas'] and d['pas'] - cur['dern']['pas'] <= 15:
                cur['d'].append(d); cur['dern'] = d
            else:
                if cur: prises.append(cur)
                cur = {'cle': cle, 'd': [d], 'dern': d}
        if cur: prises.append(cur)
    n_eq_match = 2 * len(chemins)
    passes = [p for p in prises if p['dern']['cas'] == 'jeu' and p['dern']['choix'].startswith('passe') and p['dern']['choix_cible'] is not None]
    print('prises :', len(prises), '; terminées par une passe (jeu) :', len(passes), '(%.1f par équipe et par match)' % (len(passes) / n_eq_match))

    # 1. durée de possession avant la passe
    duree = [p['dern']['possession_pas'] / 10 for p in passes]
    ds = sorted(duree)
    print('1. possession avant la passe : médiane %.2f s, moyenne %.2f s, p25 %.2f, p75 %.2f, p90 %.2f' % (S.median(ds), S.mean(ds), ds[len(ds) // 4], ds[3 * len(ds) // 4], ds[9 * len(ds) // 10]))

    # 2. une passe sûre ouverte existait-elle, et depuis combien de temps le porteur la laisse-t-il passer ?
    avec_offert_au_depart = 0; attente_offerte = []; attente_offerte_pression = []
    choix_offert = Counter(); delai_perdu = []; perdu = 0; jamais_offert = 0; offert_au_choix = 0
    sure_ouverte_choix = Counter(); tenu_avec_passe_ouverte = []
    pas_par_decision = 5
    for p in passes:
        ds_ = p['d']; dern = ds_[-1]
        tn = dern['choix_cible']; typ = dern['choix']
        # premier pas de la prise où un receveur quelconque est offert
        premier = None
        for d in ds_:
            if any(offert(o) for o in d['options']): premier = d; break
        if premier is not None:
            tenu = (dern['pas'] - premier['pas']) / 10
            attente_offerte.append(tenu)
        # le receveur choisi : offert au dernier pas ?
        opt = [o for o in dern['options'] if o['option'] == typ and o['cible'] == tn]
        if not opt: continue
        o = opt[0]
        est_offert = offert(o)
        # receveur choisi offert plus tôt dans la prise ?
        offert_avant = [d for d in ds_[:-1] if any(x['option'] == 'passe_sol' and x['cible'] == tn and offert(x) for x in d['options'])]
        if est_offert: offert_au_choix += 1
        else:
            if offert_avant:
                perdu += 1
                delai_perdu.append((dern['pas'] - offert_avant[-1]['pas']) / 10)
            else:
                jamais_offert += 1
        sure_ouverte_choix['passe ouverte au choix' if any(offert(x) for x in dern['options']) else 'aucune passe offerte au choix'] += 1
    n = len(passes)
    n = len(passes)
    print('2. au pas où il passe, le receveur choisi est offert (ligne ouverte, sûre, démarqué) : %d sur %d (%.1f %%)' % (offert_au_choix, n, 100 * offert_au_choix / n))
    print('   receveur choisi non offert au pas du choix : %d (%.1f %%) ; dont il l\'avait été plus tôt dans la même prise (avantage perdu) : %d (%.1f %% des passes), délai médian depuis son dernier pas offert %.1f s' % (n - offert_au_choix, 100 * (n - offert_au_choix) / n, perdu, 100 * perdu / n, S.median(delai_perdu) if delai_perdu else 0))
    print('   jamais offert dans la prise : %d (%.1f %% des passes)' % (jamais_offert, 100 * jamais_offert / n))
    print('   aucune passe offerte du tout au pas du choix (le porteur passe sans receveur offert) : %d (%.1f %%)' % (sure_ouverte_choix['aucune passe offerte au choix'], 100 * sure_ouverte_choix['aucune passe offerte au choix'] / n))
    ao = sorted(attente_offerte)
    print('3. prises terminées par une passe où un receveur était offert à un moment : %d (%.1f %%) ; délai entre le premier pas offert et la passe : médiane %.1f s, moyenne %.2f s, p75 %.1f, p90 %.1f ; plus de 1 s : %d (%.1f %%)' % (len(ao), 100 * len(ao) / n, S.median(ao), S.mean(ao), ao[3 * len(ao) // 4], ao[9 * len(ao) // 10], sum(1 for x in ao if x > 1.0), 100 * sum(1 for x in ao if x > 1.0) / len(ao)))

    # 4. toutes les prises (pas seulement celles qui finissent en passe) : combien de décisions de conduite/attente avec une passe offerte ?
    dec = Counter(); dec_p = Counter()
    for p in prises:
        for d in p['d']:
            if d['cas'] != 'jeu': continue
            of = any(offert(o) for o in d['options'])
            kind = 'passe' if d['choix'].startswith('passe') else ('conduite' if d['choix'].startswith('conduite') else ('tir' if d['choix'].startswith('tir') else d['choix']))
            dec[(of, kind)] += 1
            if d['pression'] >= 0.5: dec_p[(of, kind)] += 1
    tot = sum(dec.values()); totof = sum(v for (of, k), v in dec.items() if of)
    print('4. décisions du jeu : %d ; avec un receveur offert : %d (%.1f %%) ; dans ces décisions le porteur choisit :' % (tot, totof, 100 * totof / tot), {k: round(100 * v / totof, 1) for (of, k), v in dec.items() if of})
    totp = sum(dec_p.values()); totpo = sum(v for (of, k), v in dec_p.items() if of)
    print('   sous pression (>= 0,5) : %d décisions ; avec un receveur offert : %d (%.1f %%) ; il choisit :' % (totp, totpo, 100 * totpo / totp), {k: round(100 * v / totpo, 1) for (of, k), v in dec_p.items() if of})
    print('   sous pression sans receveur offert (%d, %.1f %%) : il choisit' % (totp - totpo, 100 * (totp - totpo) / totp), {k: round(100 * v / (totp - totpo), 1) for (of, k), v in dec_p.items() if not of})

    # 5. combien de receveurs offerts en moyenne, et la raison de l'absence (ligne fermée, receveur marqué, passe peu sûre)
    raisons = Counter(); nbo = []
    for p in prises:
        for d in p['d']:
            if d['cas'] != 'jeu' or d['pression'] < 0.5: continue
            sol = [o for o in d['options'] if o['option'] == 'passe_sol' and o['longueur_m'] <= LONG_MAX]
            nbo.append(sum(1 for o in sol if offert(o)))
            for o in sol:
                if offert(o): raisons['offert'] += 1
                elif o['fermeture'] != 0: raisons['ligne fermée'] += 1
                elif o['p'] < PARI: raisons['réussite < 0,70 (ligne ouverte)'] += 1
                else: raisons['receveur marqué (adversaire < 4 m), ligne ouverte et sûre'] += 1
    print('5. sous pression, passes au sol à 25 m ou moins notées, par état :', dict(raisons), '; receveurs offerts par décision : moyenne %.2f' % S.mean(nbo))

    # 6. les passes qui visent la zone (moins de 25 m du but adverse) : le jugement de Raphaël (passe trop tardive, passe sur une ligne fermée)
    def sens(d):
        for o in d['options']:
            if o['option'] == 'conduite_but': return 1 if o['point'][0] - d['position'][0] > 0 else -1
        return None
    zone = []
    for p in passes:
        dern = p['d'][-1]; sg = sens(dern)
        if sg is None: continue
        o = [x for x in dern['options'] if x['option'] == dern['choix'] and x['cible'] == dern['choix_cible']]
        if not o: continue
        o = o[0]
        if o['point'][0] * sg + 52.5 >= 80.0: zone.append((p, o))
    nz = len(zone)
    print('6. passes qui visent la zone (moins de 25 m du but) : %d (%.1f par équipe et par match)' % (nz, nz / n_eq_match))
    if nz:
        ferm = sum(1 for p, o in zone if o['fermeture'] not in (0, None)); mar = sum(1 for p, o in zone if (o['adv_receveur_m'] or 0) < DEMARQUE)
        of = sum(1 for p, o in zone if offert(o))
        perdu_z = 0; del_z = []
        for p, o in zone:
            tn = p['d'][-1]['choix_cible']
            av = [d for d in p['d'][:-1] if any(x['option'] == 'passe_sol' and x['cible'] == tn and offert(x) for x in d['options'])]
            if not offert(o) and av: perdu_z += 1; del_z.append((p['d'][-1]['pas'] - av[-1]['pas']) / 10)
        lob = sum(1 for p, o in zone if o['option'] == 'passe_lobee')
        print('   lobées %d (%.1f %%) ; au sol sur ligne fermée (fermeture > 0) %d (%.1f %%) ; receveur à moins de 4 m d\'un adversaire %d (%.1f %%) ; receveur offert %d (%.1f %%) ; avantage perdu plus tôt dans la prise %d (%.1f %%, délai médian %.1f s)' % (lob, 100 * lob / nz, ferm, 100 * ferm / nz, mar, 100 * mar / nz, of, 100 * of / nz, perdu_z, 100 * perdu_z / nz, S.median(del_z) if del_z else 0))
        ds_z = sorted(p['dern']['possession_pas'] / 10 for p, o in zone)
        print('   possession avant la passe : médiane %.2f s, moyenne %.2f s' % (S.median(ds_z), S.mean(ds_z)))
        reus = [o['p'] for p, o in zone]
        print('   réussite estimée : médiane %.2f ; sous 0,50 : %d (%.1f %%)' % (S.median(reus), sum(1 for x in reus if x < 0.5), 100 * sum(1 for x in reus if x < 0.5) / nz))

    print('Intervalles de Wilson à 95 %% : receveur offert au choix %s ; avantage perdu plus tôt dans la prise %s ; jamais offert %s ; décisions avec un receveur offert %s ; sous pression avec un receveur offert %s'
          % (pc(offert_au_choix, n), pc(perdu, n), pc(jamais_offert, n), pc(totof, tot), pc(totpo, totp)))
    if nz:
        print('   zone : avantage perdu %s ; receveur à moins de 4 m d\'un adversaire %s ; lobées %s ; receveur offert %s' % (pc(perdu_z, nz), pc(mar, nz), pc(lob, nz), pc(of, nz)))


main(sys.argv[1:])
