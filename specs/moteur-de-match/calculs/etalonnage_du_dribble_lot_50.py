#!/usr/bin/env python3
"""Lot 50. La part des décisions éligibles où le porteur dribble (R271), par tiers : le taux réel de dribbles tentés moins ceux que la note choisit déjà, divisé par les décisions éligibles.

Usage (depuis la racine du dépôt) :
    python3 -I specs/moteur-de-match/calculs/etalonnage_du_dribble_lot_50.py qualite/balayage/2026-12-23/lot-50-decisions-du-dribble-base-1-4.txt /tmp/wyscout

Le réel : les dribbles tentés (tags 503 et 504 d'un duel offensif au sol) par équipe et par match et par tiers, Wyscout ouvert 2017-18 (programme duels_wyscout_lot_50.py, sortie lot-50-duels-wyscout.txt,
même définition que lot-43-duels-wyscout.txt). Le moteur : les décisions « éligibles » (decisions_du_dribble_lot_50.py : cas jeu, option dribble présente, conduite retenue) et les dribbles que la note
choisit déjà (le moteur de base en joue 4,4 par équipe et par match, tous dans le tiers offensif). Part = (réel − déjà choisis) / éligibles, par tiers.
Ce n'est PAS une mesure d'un comportement du réel : le réel ne dit pas combien de fois un porteur qui avance a un adversaire devant lui ; c'est l'ÉTALONNAGE d'une part par décision (point L50-1).
"""
import re
import sys

REEL = {0: 7487 / 3652, 1: 18773 / 3652, 2: 23931 / 3652}   # dribbles tentés par équipe et par match (lot-50-duels-wyscout.txt : 7487, 18773 et 23931 sur 3 652 équipes-matchs)


def main(fichier):
    lignes = open(fichier, encoding='utf-8').read().splitlines()
    eligibles, choisis = {}, {}
    for l in lignes:
        m = re.match(r'tiers (défensif|médian|offensif) .* éligibles \(option dribble et conduite retenue\) ([0-9.]+) ; dribble choisi aujourd\'hui ([0-9.]+)', l)
        if m:
            z = {'défensif': 0, 'médian': 1, 'offensif': 2}[m.group(1)]
            eligibles[z] = float(m.group(2)); choisis[z] = float(m.group(3))
    noms = ('défensif', 'médian', 'offensif')
    for z in range(3):
        part = (REEL[z] - choisis[z]) / eligibles[z]
        print('tiers %-8s : réel %.4f dribbles par équipe et par match ; déjà choisis %.4f ; décisions éligibles %.3f ; part = (%.4f - %.4f) / %.3f = %.4f' % (
            noms[z], REEL[z], choisis[z], eligibles[z], REEL[z], choisis[z], eligibles[z], part))


if __name__ == '__main__':
    main(sys.argv[1])
