#!/usr/bin/env python3
"""Lot 50. Les duels au sol du vrai football (Wyscout ouvert 2017-18) : combien par match et par minute, qui les gagne, et un ordre de grandeur de la perte du ballon par seconde de possession.

Usage (données en lecture seule, lancer hors du dossier des données) :
    python3 -I specs/moteur-de-match/calculs/duels_wyscout_lot_50.py /tmp/wyscout

Définitions (tags Wyscout) : « Ground attacking duel » = le porteur dans un duel au sol ; « Ground defending duel » = le défenseur dans le même duel ; « Ground loose ball duel » = ballon libre.
Issue : tag 703 gagné, 702 neutre, 701 perdu (du point de vue du joueur de l'événement). Dribble (« take on ») : tag 503 ou 504. Tacle glissé : tag 1601. Cinq championnats
(l'Euro 2016 et la Coupe du monde 2018 sont exclus, comme aux lots 43 et 45). Une équipe-match = un match vu d'une équipe.
Durée d'un match : pour chaque mi-temps, la dernière seconde d'événement (« eventSec ») ; deux mi-temps additionnées.
Possession (ORDRE DE GRANDEUR, pas une mesure du ballon) : la durée entre une passe, un tir ou un « autre geste avec ballon » d'une équipe et l'événement suivant du match (hors arrêt de jeu : interruption,
coup franc, hors-jeu, faute), attribuée à cette équipe, si elle fait au plus 10 s (au-delà, c'est une interruption). Wyscout ne donne PAS de durée de contact : le seul dénominateur réel est ce temps de possession.
Sortie : par équipe et par match (sauf mention) : les duels au sol, leur issue, les dribbles, les tacles glissés, les duels au sol par minute de match, et les pertes de duel par minute de possession.
"""
import json
import math
import sys
from collections import Counter, defaultdict

PAYS = ["England", "France", "Germany", "Italy", "Spain"]


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return (100 * (c - r) / d, 100 * (c + r) / d)


def pc(k, n):
    lo, hi = wilson(k, n)
    return '%.1f %% [%.1f ; %.1f] (%d sur %d)' % (100 * k / n if n else 0.0, lo, hi, k, n)


def issue(tags):
    return 'gagne' if 703 in tags else ('perdu' if 701 in tags else ('neutre' if 702 in tags else 'inconnu'))


def main(dossier):
    equipes_matchs = set()
    duree_mt = defaultdict(float)          # (match, période) -> dernière seconde
    att = Counter(); dfn = Counter(); loose = Counter(); drib = Counter()
    glisse = Counter()
    fautes = 0
    possession = 0.0                       # secondes, toutes équipes-matchs
    par_tiers_att = defaultdict(Counter)
    drib_tiers = defaultdict(Counter)
    for pays in PAYS:
        with open(f"{dossier}/events_{pays}.json", encoding="utf-8") as f:
            evenements = json.load(f)
        precedent = {}                     # (match, période) -> événement précédent
        for e in evenements:
            equipes_matchs.add((e["matchId"], e["teamId"]))
            cle = (e["matchId"], e["matchPeriod"])
            if e["eventSec"] > duree_mt[cle]:
                duree_mt[cle] = e["eventSec"]
            nom, sous = e["eventName"], e["subEventName"]
            if nom == "Foul":
                fautes += 1
            if nom == "Duel":
                tags = {t["id"] for t in e.get("tags", [])}
                r = issue(tags)
                if sous == "Ground attacking duel":
                    att[r] += 1
                    pos = e.get("positions", [])
                    if pos:
                        x = pos[0]["x"]
                        par_tiers_att[0 if x < 33.34 else (1 if x < 66.67 else 2)][r] += 1
                    if 503 in tags or 504 in tags:
                        drib[r] += 1
                        if pos:
                            drib_tiers[0 if pos[0]["x"] < 33.34 else (1 if pos[0]["x"] < 66.67 else 2)][r] += 1
                elif sous == "Ground defending duel":
                    dfn[r] += 1
                    if 1601 in tags:
                        glisse[r] += 1
                elif sous == "Ground loose ball duel":
                    loose[r] += 1
            # possession : du dernier geste avec ballon à l'événement suivant (de n'importe quelle équipe : ballon repris ou reçu)
            p = precedent.get(cle)
            if p is not None and p["eventName"] in ("Pass", "Shot", "Others on the ball") and nom not in ("Interruption", "Free Kick", "Offside", "Foul"):
                dt = e["eventSec"] - p["eventSec"]
                if 0.0 <= dt <= 10.0:
                    possession += dt
            precedent[cle] = e
    n_eq = len(equipes_matchs)
    n_matchs = n_eq / 2.0
    minutes_par_match = sum(duree_mt.values()) / 60.0 / n_matchs
    print('équipes-matchs : %d ; durée moyenne d\'un match (dernier événement de chaque mi-temps) : %.1f min' % (n_eq, minutes_par_match))
    ta, td, tl = sum(att.values()), sum(dfn.values()), sum(loose.values())
    print('duels au sol offensifs : %d, soit %.2f par équipe et par match' % (ta, ta / n_eq))
    for r in ('gagne', 'neutre', 'perdu'):
        print('  %s : %s' % (r, pc(att[r], ta)))
    print('duels au sol défensifs : %d, soit %.2f par équipe et par match' % (td, td / n_eq))
    for r in ('gagne', 'neutre', 'perdu'):
        print('  %s : %s' % (r, pc(dfn[r], td)))
    tg = sum(glisse.values())
    print('dont tacles glissés (tag 1601) : %d, soit %.2f par équipe et par match' % (tg, tg / n_eq))
    print('duels au sol sur ballon libre : %d, soit %.2f par équipe et par match' % (tl, tl / n_eq))
    tb = sum(drib.values())
    print('dribbles (tags 503 ou 504, duel offensif) : %d, soit %.2f par équipe et par match' % (tb, tb / n_eq))
    for r in ('gagne', 'neutre', 'perdu'):
        print('  %s : %s' % (r, pc(drib[r], tb)))
    print('fautes : %.2f par équipe et par match' % (fautes / n_eq))
    # duels engagés par minute : un duel porteur-défenseur = un événement offensif et un événement défensif ; on compte les offensifs des deux équipes
    print('duels au sol porteur-défenseur par match (les deux équipes) : %.2f, soit %.2f par minute de match' % (ta / n_matchs, ta / n_matchs / minutes_par_match))
    print('  dont dribbles : %.2f par match (%.3f par minute) ; hors dribbles : %.2f par match' % (tb / n_matchs, tb / n_matchs / minutes_par_match, (ta - tb) / n_matchs))
    # perte du ballon par duel, par minute de possession (ordre de grandeur)
    poss_min_par_eq = possession / 60.0 / n_eq
    print('temps de possession (ordre de grandeur, voir l\'en-tête) : %.1f min par équipe et par match' % poss_min_par_eq)
    print('pertes du ballon par duel offensif perdu (tag 701) : %.2f par équipe et par match, soit %.3f par minute de possession, %.5f par seconde de possession'
          % (att['perdu'] / n_eq, att['perdu'] / n_eq / poss_min_par_eq, att['perdu'] / n_eq / (poss_min_par_eq * 60.0)))
    pertes_dribble = drib['perdu']
    print('  dont pertes en dribble : %.2f par équipe et par match, soit %.5f par seconde de possession' % (pertes_dribble / n_eq, pertes_dribble / n_eq / (poss_min_par_eq * 60.0)))
    print('durée de contact : NON MESURABLE (Wyscout ne date que le début de chaque événement ; aucune fiche du dépôt ne donne de durée de contact entre un porteur et un défenseur)')
    for z, nom in enumerate(('tiers défensif', 'tiers médian', 'tiers offensif')):
        c = par_tiers_att[z]; n = sum(c.values())
        print('  duels offensifs, %s : %.2f par équipe et par match ; perdus %s' % (nom, n / n_eq, pc(c['perdu'], n)))
    for z, nom in enumerate(('tiers défensif', 'tiers médian', 'tiers offensif')):
        c = drib_tiers[z]; n = sum(c.values())
        print('  dribbles, %s : %.2f par équipe et par match ; gagnés %s ; perdus %s' % (nom, n / n_eq, pc(c['gagne'], n), pc(c['perdu'], n)))


if __name__ == "__main__":
    main(sys.argv[1])
