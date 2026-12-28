#!/usr/bin/env python3
"""Lot 50. Le porteur au contact d'un adversaire : qui est à moins de 2 m, que fait-il, et combien de duels le moteur engage.

Usage (depuis la racine du dépôt ; les journaux sont ceux de `./simu match`, avec leurs trames) :
    python3 -I specs/moteur-de-match/calculs/contacts_lot_50.py <journal1.jsonl> [<journal2.jsonl> ...]

Pour chaque pas où le ballon est « tenu » par un joueur de champ et où au moins un adversaire de champ est à moins de 2 m de lui (la position est celle de la trame, état après le pas ; la décision que
la Décision en tire est écrite sur la trame du pas suivant, c'est elle qu'on lit pour le motif et le geste) :
l'adversaire le plus proche, son motif, sa vitesse (déplacement depuis le pas d'avant), s'il porte le geste TACLER, la distance.
Puis : les épisodes de contact (suite de pas du même porteur avec un adversaire à moins de 2 m), les duels au sol écrits au journal (tacle, dribble ; issue), la dépossession par seconde de contact.
Une « dépossession au contact » : un événement « possession » d'issue « tacle » (le défenseur gagne le ballon) ou « ballon_libre » (le porteur le lâche) dont le porteur perdant avait un adversaire de champ à
moins de 2 m au pas d'avant. Les interceptions de passes ne sont pas des dépossessions du porteur.
Les minutes sont celles de l'horloge du match du moteur (pas ÷ 600) ; le temps de ballon en jeu est celui des pas où le ballon n'est pas « mort ».
"""
import sys
import os
from collections import Counter, defaultdict
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from trames_lot_44 import charger  # noqa: E402


def moyenne(l):
    return sum(l) / len(l) if l else float('nan')


def mediane(l):
    return float(np.median(l)) if l else float('nan')


def pertes_du_porteur(m, tot=None):
    """Les pertes du ballon par le porteur (issue « tacle » ou « ballon_libre » d'un événement « possession »), classées « au contact » (un adversaire de champ à moins de 2 m au dernier pas où il tenait le ballon) ou « sans contact »."""
    pertes = Counter()
    for e in m.ev:
        if e['genre'] != 'possession' or e.get('issue') not in ('tacle', 'ballon_libre'):
            continue
        p = e['pas']
        num = e.get('perdue_par')
        if num is None:
            continue
        # le porteur perdant est celui qui tenait le ballon au dernier pas « tenu » avant l'événement
        q = p - 1
        while q > 0 and m.etat[q] != 'tenu':
            q -= 1
        if q <= 0 or m.porteur[q, 1] != num:
            if tot is not None:
                tot['perte_sans_porteur_lu_' + e['issue']] += 1
            continue
        eqp = int(m.porteur[q, 0])
        pp = m.pos[q, eqp, num - 1]
        dm = min(float(np.hypot(*(m.pos[q, 1 - eqp, k] - pp))) for k in range(1, 11))
        pertes[(e['issue'], 'au contact' if dm < 2.0 else 'sans contact')] += 1
    return pertes


def main(chemins):
    tot = Counter()
    par_motif = defaultdict(lambda: {'n': 0, 'd': [], 'v': [], 'tacle': 0, 'pres1_5': 0, 'tacle1_5': 0})
    bandes = defaultdict(lambda: Counter())  # bande de distance -> compteurs
    episodes = []  # (durée en s, issue)
    duels = Counter()
    gestes = Counter()
    pertes = Counter()
    secondes_contact = {1.0: 0, 1.5: 0, 2.0: 0}
    nb_matchs = 0
    minutes = 0.0
    minutes_ballon = 0.0
    secondes_possession = 0.0
    adversaires2 = Counter()
    for chemin in chemins:
        m = charger(chemin)
        nb_matchs += 1
        minutes += m.n / 600.0
        n = m.n
        tenus = 0
        enjeu = sum(1 for p in range(n) if m.etat[p] != 'mort')
        minutes_ballon += enjeu / 600.0
        # gestes et duels du journal
        for e in m.ev:
            if e['genre'] == 'duel' and e.get('sorte') == 'sol':
                duels[(e['declencheur'], e['issue'])] += 1
        for p in range(n):
            for eq in (0, 1):
                for k in range(11):
                    g = m.geste[p, eq, k]
                    if g in ('TACLER', 'DRIBBLER'):
                        gestes[g] += 1
        # pas de contact
        contact_au_pas = np.zeros(n, dtype=bool)
        contact15 = np.zeros(n, dtype=bool)
        contact1 = np.zeros(n, dtype=bool)
        proche_porteur = {}
        for p in range(1, n):
            if m.etat[p] != 'tenu':
                continue
            eq, num = int(m.porteur[p, 0]), int(m.porteur[p, 1])
            if num < 1:
                continue
            motif_porteur = m.motif[p, eq, num - 1]
            if motif_porteur == 'gardien':
                continue
            secondes_possession += 0.1
            tenus += 1
            pp = m.pos[p, eq, num - 1]
            autre = 1 - eq
            dmin, jmin, nproches = 1e9, -1, 0
            for k in range(1, 11):  # joueurs de champ adverses (le gardien est le n° 1)
                d = float(np.hypot(*(m.pos[p, autre, k] - pp)))
                if d < 2.0:
                    nproches += 1
                if d < dmin:
                    dmin, jmin = d, k
            if dmin < 2.0:
                contact_au_pas[p] = True
                secondes_contact[2.0] += 0.1
                if dmin < 1.5:
                    secondes_contact[1.5] += 0.1; contact15[p] = True
                if dmin < 1.0:
                    secondes_contact[1.0] += 0.1; contact1[p] = True
                adversaires2[min(nproches, 3)] += 1
                # La décision lue sur la photo du pas p s'applique au pas p + 1 : motif et geste sont ceux de la trame suivante.
                suiv = min(p + 1, n - 1)
                motif = m.motif[suiv, autre, jmin] or 'aucun'
                v = float(np.hypot(*(m.pos[p, autre, jmin] - m.pos[p - 1, autre, jmin]))) * 10.0
                tacle = m.geste[suiv, autre, jmin] == 'TACLER'
                r = par_motif[motif]
                r['n'] += 1; r['d'].append(dmin); r['v'].append(v)
                if tacle:
                    r['tacle'] += 1
                if dmin <= 1.5:
                    r['pres1_5'] += 1
                    if tacle:
                        r['tacle1_5'] += 1
                tot['pas_contact'] += 1
                if tacle:
                    tot['pas_tacle'] += 1
                if dmin <= 1.5:
                    tot['pas_a_portee'] += 1
                    if tacle:
                        tot['pas_a_portee_tacle'] += 1
                bande = '< 0,75 m' if dmin < 0.75 else ('0,75 à 1,5 m' if dmin < 1.5 else '1,5 à 2 m')
                bandes[bande]['n'] += 1
                if tacle:
                    bandes[bande]['tacle'] += 1
            # épisodes : calculés plus bas à partir de contact_au_pas et du porteur
        tot['pas_tenus'] += tenus
        # dépossessions au contact
        pertes.update(pertes_du_porteur(m, tot))
        # épisodes : suites de pas consécutifs, même porteur, adversaire à moins de 2 m
        debut = None
        for p in range(1, n + 1):
            ok = p < n and contact_au_pas[p] and (debut is None or (m.porteur[p, 0] == m.porteur[debut, 0] and m.porteur[p, 1] == m.porteur[debut, 1]))
            if ok:
                if debut is None:
                    debut = p
                continue
            if debut is not None:
                episodes.append(((p - debut) / 10.0, int(m.porteur[debut, 0]), int(m.porteur[debut, 1])))
                debut = None
                if p < n and contact_au_pas[p]:
                    debut = p
    # --- sortie
    eqm = 2.0 * nb_matchs
    print('journaux lus : %d ; horloge du match du moteur : %.1f min en moyenne ; ballon en jeu : %.1f min ; pas de possession d\'un joueur de champ : %.1f s par match' % (
        nb_matchs, minutes / nb_matchs, minutes_ballon / nb_matchs, secondes_possession / nb_matchs))
    print()
    pc_ = tot['pas_contact']
    print('PAS OÙ LE PORTEUR A UN ADVERSAIRE DE CHAMP À MOINS DE 2 m : %d (%.1f %% des pas de possession ; %.1f s par match)' % (pc_, 100.0 * pc_ / max(1, tot['pas_tenus']), pc_ / 10.0 / nb_matchs))
    print('  nombre d\'adversaires à moins de 2 m : 1 : %.1f %%, 2 : %.1f %%, 3 ou plus : %.1f %%' % tuple(100.0 * adversaires2[i] / max(1, pc_) for i in (1, 2, 3)))
    print('  l\'adversaire le plus proche, par motif (part des pas ; distance médiane ; vitesse médiane ; part des pas avec geste TACLER ; à 1,5 m ou moins : part des pas, dont TACLER) :')
    for motif, r in sorted(par_motif.items(), key=lambda x: -x[1]['n']):
        print('    %-16s %5.1f %%  d %.2f m  v %.1f m/s  tacle %.1f %%  (à portée : %.1f %% des pas, dont tacle %.1f %%)' % (
            motif, 100.0 * r['n'] / pc_, mediane(r['d']), mediane(r['v']), 100.0 * r['tacle'] / r['n'],
            100.0 * r['pres1_5'] / r['n'], 100.0 * r['tacle1_5'] / max(1, r['pres1_5'])))
    print('  par bande de distance de l\'adversaire le plus proche :')
    for b in ('< 0,75 m', '0,75 à 1,5 m', '1,5 à 2 m'):
        c = bandes[b]
        print('    %-14s %6d pas (%.1f %%) ; geste TACLER dans %.2f %% d\'entre eux' % (b, c['n'], 100.0 * c['n'] / max(1, pc_), 100.0 * c['tacle'] / max(1, c['n'])))
    print('  à portée de tacle (1,5 m ou moins) : %d pas par match ; TACLER dans %.2f %% d\'entre eux' % (
        tot['pas_a_portee'] / nb_matchs, 100.0 * tot['pas_a_portee_tacle'] / max(1, tot['pas_a_portee'])))
    print()
    print('SECONDES DE CONTACT par match : adversaire à moins de 1 m %.1f s, à moins de 1,5 m %.1f s, à moins de 2 m %.1f s' % (
        secondes_contact[1.0] / nb_matchs, secondes_contact[1.5] / nb_matchs, secondes_contact[2.0] / nb_matchs))
    print()
    print('DUELS AU SOL ÉCRITS AU JOURNAL (par match, les deux équipes ; entre parenthèses : par équipe et par match) :')
    td = 0
    for (decl, iss), v in sorted(duels.items()):
        print('    %-8s %-18s %6.2f (%.2f)' % (decl, iss, v / nb_matchs, v / eqm))
        td += v
    print('    total       %.2f par match, %.2f par équipe et par match, %.3f par minute d\'horloge, %.3f par minute de ballon en jeu' % (
        td / nb_matchs, td / eqm, td / minutes, td / minutes_ballon))
    print('  pas portant un geste TACLER : %d par match ; DRIBBLER : %d par match (un geste dure un pas ou plus)' % (gestes['TACLER'] / nb_matchs, gestes['DRIBBLER'] / nb_matchs))
    print()
    print('PERTES DU BALLON PAR LE PORTEUR (par match, les deux équipes ; tacle = ballon gagné par un défenseur, ballon_libre = lâché) :')
    for (iss, c), v in sorted(pertes.items()):
        print('    %-12s %-13s %6.2f' % (iss, c, v / nb_matchs))
    pu = sum(v for (iss, c), v in pertes.items() if c == 'au contact')
    print('  dépossessions au contact : %.2f par match, soit %.5f par seconde de contact (adversaire à moins de 2 m : %.1f s), %.5f par seconde de possession' % (
        pu / nb_matchs, pu / max(1e-9, secondes_contact[2.0]), secondes_contact[2.0] / nb_matchs, pu / max(1e-9, secondes_possession)))
    print('  (pour mémoire : par seconde de possession tout compris, %.5f)' % (sum(pertes.values()) / max(1e-9, secondes_possession)))
    print()
    # épisodes
    longs = [e for e in episodes if e[0] >= 1.0]
    print('ÉPISODES DE CONTACT (suite de pas, même porteur, adversaire à moins de 2 m) : %.1f par match ; d\'au moins 1 s : %.1f par match, d\'au moins 3 s : %.1f, d\'au moins 5 s : %.1f' % (
        len(episodes) / nb_matchs, len(longs) / nb_matchs, sum(1 for e in episodes if e[0] >= 3.0) / nb_matchs, sum(1 for e in episodes if e[0] >= 5.0) / nb_matchs))
    print('  durée médiane %.1f s, moyenne %.2f s' % (mediane([e[0] for e in episodes]), moyenne([e[0] for e in episodes])))
    print('  part du temps de contact dans les épisodes d\'au moins 3 s : %.1f %%' % (100.0 * sum(e[0] for e in episodes if e[0] >= 3.0) / max(1e-9, sum(e[0] for e in episodes))))


if __name__ == '__main__':
    main(sys.argv[1:])
