#!/usr/bin/env python3
"""Mesure de l'évitement du duel, à partir des journaux jsonl de jeu/sorties/matchs/.
Lecture seule : ne touche ni au moteur ni aux réglages.
Usage : python3 -I jeu/outils/mesure_evitement_duel.py 1 2 3 ... 42 18

Section 5 (ajoutée le 2026-12-15, « notes du porteur ») : relit aussi, pour chaque graine, le fichier
sorties/matchs/match-N.decisions.jsonl écrit par « ./simu match --graine N --notes-du-porteur ».
Pour ne lancer que cette section : python3 -I jeu/outils/mesure_evitement_duel.py --notes-seulement 42 18
"""
import json, sys, math, collections, os

DOSSIER = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'sorties', 'matchs')
OPP = {'A': 'B', 'B': 'A'}


def eq_porteur(e):
    # dans un duel, 'equipe' est celle de e['joueur'] : le porteur si le défenseur est éliminé, sinon le défenseur
    if e['issue'] == 'defenseur_elimine':
        return e['equipe']
    return OPP[e['equipe']]


def charge(g):
    ev, tr = [], {}
    with open(os.path.join(DOSSIER, f'match-{g}.journal.jsonl')) as f:
        for l in f:
            if l.startswith('{"type":"trame"'):
                d = json.loads(l)
                tr[d['pas']] = d
            elif l.startswith('{"type":"evenement"'):
                ev.append(json.loads(l))
    return ev, tr


def pos(tr, pas, eq, num):
    for j in tr[pas]['joueurs'][eq]:
        if j['numero'] == num:
            return j['position']


def dmin(tr, pas, eq_def, p, exclure_gardien=False):
    best = 1e9
    for j in tr[pas]['joueurs'][eq_def]:
        q = j['position']
        d = math.hypot(q[0] - p[0], q[1] - p[1])
        best = min(best, d)
    return best


def dist_seg(p, a, b):
    ax, ay = a; bx, by = b; px, py = p
    dx, dy = bx - ax, by - ay
    L2 = dx * dx + dy * dy
    t = 0 if L2 == 0 else max(0, min(1, ((px - ax) * dx + (py - ay) * dy) / L2))
    return math.hypot(px - (ax + t * dx), py - (ay + t * dy))


def main(graines):
    T = collections.Counter()      # compteurs cumulés
    poss_passes = []               # passes par possession
    causes = collections.Counter()
    recv_d = []                    # distance du défenseur le plus proche du receveur
    passeur_d = []                 # distance du défenseur le plus proche du passeur
    lignes = []                    # nb d'adversaires à < 2 m / < 3 m du segment
    lignes3 = []
    lignes_ouvertes_longues = []
    dec = collections.Counter()    # décisions du porteur avec défenseur < 3 m
    dec_tot = collections.Counter()
    duels = collections.Counter()
    episodes = collections.Counter(); ep_dur = []
    options = []
    par_match = []
    for g in graines:
        ev, tr = charge(g)
        # --- 1. possessions
        courant = None  # (equipe, passes, passes_reussies, dernier_evenement)
        ttour = 0
        def clos(fin_issue, fin_genre):
            nonlocal courant
            if courant is None:
                return
            eq, n, nr, last = courant
            poss_passes.append((n, nr))
            # cause de la perte selon le dernier acte de l'équipe en possession
            lg = last['genre'] if last else None
            li = last.get('issue') if last else None
            if fin_genre == 'possession':
                if fin_issue == 'tacle':
                    c = 'tacle/duel'
                elif fin_issue == 'interception':
                    c = {'passe': 'interception (passe)', 'degagement': 'interception (dégagement)'}.get(lg, 'interception (autre)')
                    if lg == 'passe' and li == 'contree':
                        c = 'passe contrée au départ'
                elif fin_issue == 'gardien':
                    c = 'tir arrêté par le gardien'
                elif fin_issue == 'ballon_libre':
                    c = {'controle': 'contrôle raté', 'passe': 'passe (ballon libre)', 'tir': 'tir (ballon libre)'}.get(lg, f'ballon libre après {lg}')
                    if lg == 'passe' and li == 'contree':
                        c = 'passe contrée au départ'
                else:
                    c = f'autre ({fin_issue})'
            else:  # ballon mort
                if fin_issue == 'but':
                    c = 'but (tir)'
                elif lg == 'tir':
                    c = 'tir sorti / contré'
                elif lg == 'passe':
                    c = 'sortie sur passe'
                elif fin_issue == 'faute':
                    c = 'faute'
                else:
                    c = f'sortie ({fin_issue}) après {lg}'
            causes[c] += 1
            courant = None
        for e in ev:
            gen = e['genre']
            if gen == 'possession':
                clos(e['issue'], 'possession')
                courant = [e['equipe'], 0, 0, None]
            elif gen == 'ballon_mort':
                clos(e['issue'], 'ballon_mort')
            elif courant is not None and e.get('equipe') == courant[0] and gen in ('passe', 'tir', 'controle', 'degagement', 'conduite', 'duel'):
                if gen == 'passe':
                    courant[1] += 1
                    if e['issue'] == 'recue':
                        courant[2] += 1
                if gen == 'controle' and e['issue'] == 'reussi':
                    continue
                if gen in ('conduite',):
                    continue
                courant[3] = e
        # --- 2. passes réussies
        for e in ev:
            if e['genre'] != 'passe':
                continue
            T['passes_total'] += 1
            eq = e['equipe']; pas = e['pas']
            if e['issue'] != 'recue':
                T['passes_non_recues'] += 1
            p0 = pos(tr, pas, eq, e['joueur'])
            dp = dmin(tr, pas, OPP[eq], p0)
            if e.get('remise') == 'non':
                passeur_d.append(dp)
            if e['issue'] == 'recue' and e.get('remise') == 'non' and e.get('touche_par'):
                r = e['touche_par']
                pf = e['pas_fin']
                if pf in tr and r['equipe'] == eq:
                    pr = pos(tr, pf, eq, r['numero'])
                    recv_d.append(dmin(tr, pf, OPP[eq], pr))
                    # lignes : adversaires près du segment passeur -> point d'arrivée, à l'instant de la frappe
                    arr = e['arrivee']
                    n2 = n3 = 0
                    for j in tr[pas]['joueurs'][OPP[eq]]:
                        if math.dist(j['position'], p0) < 2.5:
                            continue  # le presseur collé au passeur ne ferme pas la ligne : on l'écarte
                        d = dist_seg(j['position'], p0, arr)
                        if d < 2: n2 += 1
                        if d < 3: n3 += 1
                    lignes.append(n2); lignes3.append(n3)
        # --- 2b. options libres du passeur pressé (< 2 m) : coéquipiers 5-40 m, receveur >= 4 m de tout adversaire, ligne sans adversaire (hors presseur) à < 2 m
        for e in ev:
            if e['genre'] == 'passe' and e.get('remise') == 'non' and e['issue'] in ('recue', 'interceptee', 'contree'):
                eq = e['equipe']; o = OPP[eq]; pas = e['pas']; t = tr[pas]
                p = pos(tr, pas, eq, e['joueur'])
                if dmin(tr, pas, o, p) >= 2: continue
                n = 0
                for j in t['joueurs'][eq]:
                    if j['numero'] in (e['joueur'], 1): continue
                    q = j['position']
                    if not 5 <= math.dist(p, q) <= 40: continue
                    if dmin(tr, pas, o, q) < 4: continue
                    if any(math.dist(k['position'], p) >= 2.5 and dist_seg(k['position'], p, q) < 2 for k in t['joueurs'][o]): continue
                    n += 1
                options.append(n)
        # --- 3. décisions du porteur, par événements (le geste de la trame n'est pas fiable pour PASSER/TIRER : le ballon est déjà parti)
        for e in ev:
            gen = e['genre']; eq = e.get('equipe'); pas = e['pas']
            k = None
            if gen == 'passe' and e.get('remise') == 'non': k = 'passe'
            elif gen == 'tir': k = 'tir'
            elif gen == 'degagement': k = 'dégagement'
            elif gen == 'conduite': k = 'conduite'
            elif gen == 'duel' and e['declencheur'] in ('dribble', 'tacle_et_dribble'): k = 'dribble'
            if k is None or pas not in tr: continue
            who = e['porteur'] if k == 'dribble' else e['joueur']
            if k == 'dribble': eq = eq_porteur(e)
            p = pos(tr, pas - 1 if k == 'dribble' else pas, eq, who)
            d = dmin(tr, pas - 1 if k == 'dribble' else pas, OPP[eq], p)
            dec_tot[k] += 1
            if d < 3: dec[k] += 1
            if d < 2: dec['<2 ' + k] += 1
        # temporisation : début de chaque séquence de TEMPORISER
        prev = None
        for pas in sorted(tr):
            t = tr[pas]; por = t['ballon'].get('porteur')
            if not por:
                prev = None; continue
            eq, num = por['equipe'], por['numero']
            for j in t['joueurs'][eq]:
                if j['numero'] == num:
                    gst = j['geste']; pp = j['position']
            if gst == 'TEMPORISER' and prev != (eq, num, 'T'):
                d = dmin(tr, pas, OPP[eq], pp)
                dec_tot['temporiser'] += 1
                if d < 3: dec['temporiser'] += 1
                if d < 2: dec['<2 temporiser'] += 1
            prev = (eq, num, 'T') if gst == 'TEMPORISER' else (eq, num)
        # épisodes : porteur avec un défenseur < 3 m, que fait-il avant que ça cesse ?
        evpar = collections.defaultdict(list)
        for e in ev:
            if e['genre'] in ('passe', 'tir', 'degagement', 'duel'):
                who = e['porteur'] if e['genre'] == 'duel' else e['joueur']
                evpar[(eq_porteur(e) if e['genre'] == 'duel' else e['equipe'], who)].append(e)
        pas_list = sorted(tr)
        ep = None
        def fin_ep(ep, pas_fin, nouveau_porteur):
            eq, num, deb, nb = ep
            sel = [e for e in evpar[(eq, num)] if deb <= e['pas'] <= pas_fin + 1]
            res = None
            for e in sel:
                if e['genre'] == 'passe': res = 'passe'; break
            for e in sel:
                if e['genre'] == 'tir': res = res or 'tir'
                if e['genre'] == 'degagement': res = res or 'dégagement'
            if res is None:
                for e in sel:
                    if e['genre'] == 'duel': res = 'duel (dribble)' if e['declencheur'] != 'tacle' else 'tacle subi'; break
            if res is None:
                res = 'ballon perdu sans geste' if nouveau_porteur else 'dégagé de la pression en gardant le ballon'
            episodes[res] += 1
            ep_dur.append(nb)
        for pas in pas_list:
            t = tr[pas]; por = t['ballon'].get('porteur')
            if por is None or ep is not None and (por['equipe'], por['numero']) != (ep[0], ep[1]):
                if ep is not None:
                    fin_ep(ep, pas - 1, por is not None)
                    ep = None
            if por is None:
                continue
            eq, num = por['equipe'], por['numero']
            pp = pos(tr, pas, eq, num)
            d = dmin(tr, pas, OPP[eq], pp)
            if d < 3:
                if ep is None: ep = [eq, num, pas, 1]
                else: ep[3] += 1
            elif ep is not None:
                fin_ep(ep, pas - 1, False); ep = None
        # --- 4. duels
        nd = collections.Counter()
        for e in ev:
            if e['genre'] == 'duel':
                nd[e['declencheur']] += 1
                duels[(e['declencheur'], e['issue'])] += 1
        par_match.append((g, sum(nd.values()), dict(nd), sum(1 for e in ev if e['genre'] == 'passe'),
                          sum(1 for e in ev if e['genre'] == 'possession')))

    def part(l, f):
        return 100 * sum(1 for x in l if f(x)) / max(1, len(l))
    n = len(graines)
    print('GRAINES', graines)
    print('\n== 1. Possessions ==')
    print('possessions', len(poss_passes), 'soit', len(poss_passes) / n, 'par match')
    allp = [a for a, b in poss_passes]; rec = [b for a, b in poss_passes]
    print('passes tentées par possession : moyenne %.2f, médiane %s' % (sum(allp) / len(allp), sorted(allp)[len(allp) // 2]))
    print('passes réussies par possession : moyenne %.2f, médiane %s' % (sum(rec) / len(rec), sorted(rec)[len(rec) // 2]))
    for k in (0, 1, 2, 3):
        print('  possessions à %d passe(s) réussie(s) : %.1f %%' % (k, part(rec, lambda x: x == k)))
    print('  possessions à >= 5 passes réussies : %.1f %%' % part(rec, lambda x: x >= 5))
    print('  possessions à >= 10 passes réussies : %.1f %%' % part(rec, lambda x: x >= 10))
    tot = sum(causes.values())
    for c, v in causes.most_common():
        print('  %-40s %5d  %5.1f %%' % (c, v, 100 * v / tot))
    print('\n== 2. Passes réussies en jeu (remise = non) ==')
    print('passes totales', T['passes_total'], 'non reçues', T['passes_non_recues'], 'reçues en jeu mesurées', len(recv_d))
    for s in (1, 2, 3, 4, 6, 8):
        print('  défenseur le plus proche du receveur à la réception < %d m : %.1f %%' % (s, part(recv_d, lambda x: x < s)))
    print('  > 8 m : %.1f %%' % part(recv_d, lambda x: x > 8))
    print('  distance moyenne %.2f m, médiane %.2f m' % (sum(recv_d) / len(recv_d), sorted(recv_d)[len(recv_d) // 2]))
    print('  défenseur le plus proche du PASSEUR à la frappe : < 2 m %.1f %%, < 3 m %.1f %%, > 8 m %.1f %%' % (
        part(passeur_d, lambda x: x < 2), part(passeur_d, lambda x: x < 3), part(passeur_d, lambda x: x > 8)))
    print('  adversaires à < 2 m du segment passeur-arrivée (à la frappe) : moyenne %.2f ; 0 adversaire %.1f %%' % (
        sum(lignes) / len(lignes), part(lignes, lambda x: x == 0)))
    print('  adversaires à < 3 m du segment : moyenne %.2f ; 0 adversaire %.1f %% ; >= 2 : %.1f %%' % (
        sum(lignes3) / len(lignes3), part(lignes3, lambda x: x == 0), part(lignes3, lambda x: x >= 2)))
    print('  passeur pressé (< 2 m) : %d passes ; options libres : moyenne %.2f, 0 option %.1f %%, >= 3 options %.1f %%' % (
        len(options), sum(options) / len(options), part(options, lambda x: x == 0), part(options, lambda x: x >= 3)))
    print('\n== 3. Décisions du porteur, par événements ==')
    ks = ('passe', 'tir', 'dégagement', 'conduite', 'dribble', 'temporiser')
    for k in ks:
        print('  %-11s total %5d  dont défenseur < 3 m : %5d (%.1f %%) ; < 2 m : %5d' % (k, dec_tot[k], dec[k], 100 * dec[k] / max(1, dec_tot[k]), dec['<2 ' + k]))
    s3 = sum(dec[k] for k in ks)
    print('  répartition des décisions prises avec un défenseur < 3 m (%d) :' % s3)
    for k in ks:
        print('    %-11s %5.1f %%' % (k, 100 * dec[k] / max(1, s3)))
    print('  ÉPISODES (porteur avec un défenseur < 3 m, jusqu\'à la fin de la proximité) : %d, durée moyenne %.1f pas' % (sum(episodes.values()), sum(ep_dur) / max(1, len(ep_dur))))
    te = sum(episodes.values())
    for k, v in episodes.most_common():
        print('    %-45s %5d  %5.1f %%' % (k, v, 100 * v / te))
    print('\n== 4. Duels par match ==')
    for r in par_match:
        print('  graine %3s : duels %3d %s ; passes %d ; possessions %d' % r)
    print('  total duels', sum(r[1] for r in par_match), 'soit %.1f par match' % (sum(r[1] for r in par_match) / n))
    for k, v in sorted(duels.items()):
        print('   ', k, v)


# --- 5. Les notes du porteur (fichier match-N.decisions.jsonl, option --notes-du-porteur de ./simu match)

FAMILLES = {
    'passe': ('passe_sol', 'passe_lobee'),
    'dribble': ('dribble',),
    'conduite': ('conduite_but', 'conduite_droite', 'conduite_gauche'),
    'attente': ('temporisation',),
    'tir': ('tir',),
    'dégagement': ('degagement',),
    'centre': ('centre',),
}
FAMILLE_DE = {o: f for f, os_ in FAMILLES.items() for o in os_}
SEUIL_PRESSE = 3.0  # mètres : « un défenseur à moins de 3 m » (adversaire le plus proche du porteur, gardien compris)


def charge_notes(g):
    """Rend (décisions, empreinte de fin) ; lève une erreur claire si le fichier manque."""
    chemin = os.path.join(DOSSIER, f'match-{g}.decisions.jsonl')
    if not os.path.exists(chemin):
        sys.exit(f'Fichier absent : {chemin}\nLance d\'abord, depuis jeu/ : ./simu match --graine {g} --notes-du-porteur')
    dec, fin, entete = [], None, None
    with open(chemin) as f:
        for l in f:
            d = json.loads(l)
            if d['genre'] == 'decision': dec.append(d)
            elif d['genre'] == 'fin': fin = d
            elif d['genre'] == 'entete': entete = d
    if entete is None or entete.get('format') != 'notes-du-porteur' or fin is None or fin['decisions'] != len(dec):
        sys.exit(f'Fichier incomplet ou d\'un autre format : {chemin}. Relance ./simu match --graine {g} --notes-du-porteur')
    return dec, fin['empreinte']


def evenements_et_empreinte(g):
    """Les événements de geste du journal (sans les trames) et l'empreinte de sa ligne de fin."""
    gestes = collections.defaultdict(list)
    issues = {}  # (pas, équipe, joueur) -> issue de la passe frappée à ce pas
    empreinte = None
    with open(os.path.join(DOSSIER, f'match-{g}.journal.jsonl')) as f:
        for l in f:
            if l.startswith('{"type":"evenement"'):
                e = json.loads(l)
                if e['genre'] == 'passe':
                    gestes[(e['pas'], e['equipe'], e['joueur'])].append('passe')
                    issues[(e['pas'], e['equipe'], e['joueur'])] = e['issue']
                elif e['genre'] == 'duel' and e['declencheur'] in ('dribble', 'tacle_et_dribble'):
                    gestes[(e['pas'], eq_porteur(e), e['porteur'])].append('dribble')
            elif l.startswith('{"type":"fin"'):
                empreinte = json.loads(l)['empreinte']
    return gestes, issues, empreinte


def meilleure(options, famille, cle='note'):
    """L'option de la famille à la plus haute note (la première dans l'ordre de R32 à égalité), ou None."""
    m = None
    for o in options:
        if FAMILLE_DE.get(o['option']) == famille and o[cle] is not None and (m is None or o[cle] > m[cle]):
            m = o
    return m


def notes_du_porteur(graines):
    print('\n== 5. Notes du porteur (fichiers match-N.decisions.jsonl) ==')
    moy = lambda l: sum(l) / len(l) if l else float('nan')
    tout, sous = [], []
    incoherents_fichier = 0
    dribble_max_passe_jouee = 0  # d'après le journal
    dribble_max = 0
    for g in graines:
        dec, emp_notes = charge_notes(g)
        gestes, issues, emp_journal = evenements_et_empreinte(g)
        if emp_notes != emp_journal:
            sys.exit(f'Graine {g} : les notes ({emp_notes}) et le journal ({emp_journal}) ne viennent pas du même match. '
                     f'Relance ./simu match --graine {g} --notes-du-porteur')
        par_eq = collections.Counter(d['equipe'] for d in dec)
        print('  graine %s : %d décisions (A %d, B %d), empreinte %s identique au journal' % (g, len(dec), par_eq['A'], par_eq['B'], emp_notes))
        for d in dec:
            d['_g'] = g
            d['_issue'] = issues.get((d['pas'], d['equipe'], d['numero']))
            tout.append(d)
            if d['cas'] != 'jeu' or d['adv_proche_m'] is None or d['adv_proche_m'] >= SEUIL_PRESSE:
                continue
            sous.append(d)
            opts = d['options']
            best = None
            for o in opts:  # R49 : la plus haute note, la première à égalité
                if best is None or o['note'] > best['note']:
                    best = o
            fam_best = FAMILLE_DE[best['option']]
            if best['option'] != d['choix']:
                incoherents_fichier += 1
            if fam_best == 'dribble':
                dribble_max += 1
                if 'passe' in gestes.get((d['pas'], d['equipe'], d['numero']), []):
                    dribble_max_passe_jouee += 1
            d['_dribble_max_passe_choisie'] = fam_best == 'dribble' and FAMILLE_DE.get(d['choix']) == 'passe'
    n = len(sous)
    print('  décisions en jeu (hors remises et gardien) : %d ; dont avec un adversaire à moins de %g m du porteur : %d (%.1f %%)' % (
        sum(1 for d in tout if d['cas'] == 'jeu'), SEUIL_PRESSE, n, 100 * n / max(1, sum(1 for d in tout if d['cas'] == 'jeu'))))
    print('  Sous un défenseur à moins de %g m : note de la meilleure option de chaque famille (note comparée, bruit de R48 compris ; entre parenthèses sans bruit)' % SEUIL_PRESSE)
    for fam in ('passe', 'dribble', 'conduite', 'attente', 'tir', 'dégagement'):
        avec = [meilleure(d['options'], fam) for d in sous]
        avec = [o for o in avec if o is not None]
        sb = [meilleure(d['options'], fam, 'note_sans_bruit') for d in sous]
        sb = [o for o in sb if o is not None]
        choisis = sum(1 for d in sous if FAMILLE_DE.get(d['choix']) == fam)
        print('    %-11s évaluée dans %5.1f %% des décisions ; note moyenne %+.4f (%+.4f) ; p moyen %.3f ; choisie %5.1f %%' % (
            fam, 100 * len(avec) / max(1, n), moy([o['note'] for o in avec]), moy([o['note_sans_bruit'] for o in sb]),
            moy([o['p'] for o in avec]), 100 * choisis / max(1, n)))
    # Quand le dribble est évalué : la passe le bat-elle, et de combien ?
    duo = [(meilleure(d['options'], 'passe'), meilleure(d['options'], 'dribble'), d) for d in sous]
    duo = [(p, b, d) for p, b, d in duo if p is not None and b is not None]
    if duo:
        print('  Quand passe et dribble sont tous deux évalués (%d décisions) : la meilleure passe devance le dribble dans %.1f %% des cas, '
              'écart moyen %+.4f (sans bruit %+.4f)' % (len(duo), 100 * sum(1 for p, b, d in duo if p['note'] > b['note']) / len(duo),
              moy([p['note'] - b['note'] for p, b, d in duo]), moy([p['note_sans_bruit'] - b['note_sans_bruit'] for p, b, d in duo])))
    # La passe choisie sous pression : ce que le porteur a lu sur sa ligne
    pc = []
    for d in sous:
        if FAMILLE_DE.get(d['choix']) == 'passe':
            for o in d['options']:
                if o['option'] == d['choix'] and o['cible'] == d['choix_cible']:
                    o['_issue'] = d['_issue']
                    pc.append(o)
                    break
    if pc:
        sol = [o for o in pc if o['option'] == 'passe_sol']
        print('  Passes choisies sous pression : %d (dont au sol %d). Au sol : fermeture f lue en moyenne %.3f, nulle dans %.1f %% ; '
              'réception pr %.3f ; p %.3f ; receveur à %.2f m de son adversaire le plus proche (moins de 3 m : %.1f %%) ; longueur %.1f m' % (
              len(pc), len(sol), moy([o['fermeture'] for o in sol]), 100 * sum(1 for o in sol if o['fermeture'] == 0) / max(1, len(sol)),
              moy([o['reception'] for o in sol]), moy([o['p'] for o in sol]), moy([o['adv_receveur_m'] for o in sol]),
              100 * sum(1 for o in sol if o['adv_receveur_m'] < 3) / max(1, len(sol)), moy([o['longueur_m'] for o in sol])))
        def issues_de(l):
            c = collections.Counter(o['_issue'] for o in l)
            t = max(1, len(l))
            return 'reçue %.1f %%, interceptée %.1f %%, contrée %.1f %%, autre %.1f %%' % (
                100 * c['recue'] / t, 100 * c['interceptee'] / t, 100 * c['contree'] / t,
                100 * (t - c['recue'] - c['interceptee'] - c['contree']) / t)
        f0 = [o for o in sol if o['fermeture'] == 0]
        f1 = [o for o in sol if o['fermeture'] > 0]
        print('  Issue (journal) de ces passes au sol : ligne lue ouverte (f = 0, %d passes) : %s ; ligne lue gênée (f > 0, %d passes) : %s' % (
              len(f0), issues_de(f0), len(f1), issues_de(f1)))
        ouvertes = [sum(1 for o in d['options'] if o['option'] == 'passe_sol' and o['fermeture'] == 0) for d in sous]
        print('  Passes au sol à ligne lue tout à fait ouverte (f = 0) parmi les options, par décision sous pression : %.2f en moyenne ; aucune dans %.1f %%' % (
              moy(ouvertes), 100 * sum(1 for x in ouvertes if x == 0) / max(1, len(ouvertes))))
    nb = sum(1 for d in sous if d['_dribble_max_passe_choisie'])
    print('  Dribble à la meilleure note mais passe choisie (fichier) : %d sur %d décisions sous pression (%.2f %%) ; attendu 0, le choix est au maximum (R49)' % (
        nb, n, 100 * nb / max(1, n)))
    print('  Dribble à la meilleure note : %d décisions ; passe jouée à ce pas par ce porteur d\'après le journal : %d (%.2f %%)' % (
        dribble_max, dribble_max_passe_jouee, 100 * dribble_max_passe_jouee / max(1, dribble_max)))
    print('  Choix différent de la plus haute note du fichier (toutes options, sous pression) : %d (attendu 0 ; un écart viendrait des arrondis à 6 décimales)' % incoherents_fichier)


if __name__ == '__main__':
    args = sys.argv[1:]
    seulement = '--notes-seulement' in args
    gs = [int(x) for x in args if x != '--notes-seulement']
    if not seulement:
        main(gs)
    if seulement or all(os.path.exists(os.path.join(DOSSIER, f'match-{g}.decisions.jsonl')) for g in gs):
        notes_du_porteur(gs)
    else:
        print('\n(Section 5 sautée : il manque des fichiers match-N.decisions.jsonl ; lance ./simu match --graine N --notes-du-porteur)')
