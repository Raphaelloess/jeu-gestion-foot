#!/usr/bin/env python3
"""Lot 51 : la longueur et l'issue des dégagements du pied dans les journaux du moteur (à comparer au réel : `contacts_du_defenseur_wyscout_lot_51.py`, longueur médiane du dégagement 19,5 à 22,2 m).

Usage, depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/degagements_du_pied_lot_51.py journal1.jsonl [journal2.jsonl ...]

Un dégagement du pied est un événement « degagement » (de la décision, R46, R227, R261 ; la tête de dégagement est un événement « tete »). La longueur est la distance de sa position au point visé (« point_vise ») ;
la longueur d'arrivée est la distance à « arrivee », où le ballon a été touché ou est sorti. Issues du journal : contree, interceptee, recue, sortie. Rien n'est jugé.
"""
import json
import math
import sys
from collections import Counter


def main(chemins):
    visees, arrivees, issues = [], [], Counter()
    for c in chemins:
        with open(c, encoding="utf-8") as f:
            for ligne in f:
                if '"genre":"degagement"' not in ligne:
                    continue
                e = json.loads(ligne)
                if e.get("type") != "evenement" or e.get("genre") != "degagement":
                    continue
                x, y = e["position"]
                visees.append(math.hypot(e["point_vise"][0] - x, e["point_vise"][1] - y))
                arrivees.append(math.hypot(e["arrivee"][0] - x, e["arrivee"][1] - y))
                issues[e["issue"]] += 1
    n = len(visees)
    visees.sort()
    arrivees.sort()
    print("%d journaux ; %d dégagements du pied (%.2f par équipe et par match)" % (len(chemins), n, n / (2.0 * len(chemins))))
    print("longueur visée : quartiles %.1f ; %.1f ; %.1f m" % (visees[n // 4], visees[n // 2], visees[3 * n // 4]))
    print("longueur à l'arrivée : quartiles %.1f ; %.1f ; %.1f m" % (arrivees[n // 4], arrivees[n // 2], arrivees[3 * n // 4]))
    for k, v in issues.most_common():
        print("  issue %-12s %4d (%.1f %%)" % (k, v, 100.0 * v / n))
    return 0


if __name__ == "__main__":
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    sys.exit(main(sys.argv[1:]))
