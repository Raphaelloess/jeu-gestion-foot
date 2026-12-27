"""Lecture des trames d'un journal de match pour les diagnostics du lot 44.

Charge un journal (une graine) dans des tableaux numpy : position de chaque joueur à chaque pas,
position du ballon, porteur, événements. Sert aux scripts du lot 44 (immobilité, contre-pressing,
pressing du porteur). Rien ici ne touche au moteur.

Usage en module : from trames_lot_44 import charger ; m = charger(chemin)
m.pos[pas, eq, num-1] = (x, y) ; eq 0 = A, 1 = B ; m.sens[pas, eq] = +1 si l'équipe attaque vers +x.
"""
import json
import numpy as np


class Match:
    pass


def charger(chemin):
    m = Match()
    trames = {}
    ev = []
    m.entete = None
    debuts = []
    for l in open(chemin):
        d = json.loads(l)
        t = d['type']
        if t == 'trame':
            trames[d['pas']] = d
        elif t == 'evenement':
            ev.append(d)
            if d['genre'] == 'debut_de_periode':
                debuts.append((d['pas'], d['sens']))
        elif t == 'entete':
            m.entete = d
    n = max(trames) + 1
    m.n = n
    m.pos = np.full((n, 2, 11, 2), np.nan)
    m.balle = np.full((n, 2), np.nan)
    m.haut = np.zeros(n)
    m.etat = [None] * n
    m.porteur = np.full((n, 2), -1, dtype=int)  # (equipe 0/1, numero) ; -1 si personne
    m.motif = np.full((n, 2, 11), None, dtype=object)  # motif écrit par la Décision pour ce joueur à ce pas
    m.geste = np.full((n, 2, 11), None, dtype=object)
    for p, d in trames.items():
        for e, k in ((0, 'A'), (1, 'B')):
            for j in d['joueurs'][k]:
                m.pos[p, e, j['numero'] - 1] = j['position']
                m.motif[p, e, j['numero'] - 1] = j.get('motif')
                m.geste[p, e, j['numero'] - 1] = j.get('geste')
        m.balle[p] = d['ballon']['position']
        m.haut[p] = d['ballon']['hauteur']
        m.etat[p] = d['ballon']['etat']
        pr = d['ballon'].get('porteur')
        if pr:
            m.porteur[p] = (0 if pr['equipe'] == 'A' else 1, pr['numero'])
    # sens d'attaque par pas, lu dans debut_de_periode (jamais un pas fixe)
    m.sens = np.zeros((n, 2))
    debuts.sort(key=lambda x: x[0])
    for i, (p, s) in enumerate(debuts):
        fin = debuts[i + 1][0] if i + 1 < len(debuts) else n
        m.sens[p:fin, 0] = s['A']
        m.sens[p:fin, 1] = s['B']
    m.ev = ev
    return m


def vitesse(m, pas_a, pas_b, e, num):
    """Vitesse (m/s) du joueur entre deux pas (10 pas par seconde)."""
    d = m.pos[pas_b, e, num - 1] - m.pos[pas_a, e, num - 1]
    return float(np.hypot(*d)) / ((pas_b - pas_a) / 10.0)
