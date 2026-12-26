#!/usr/bin/env python3
"""Lot 32 (R241) : à quelle distance est l'adversaire de champ le plus proche du porteur ? Lu dans les trames d'un journal.

Emploi, depuis la racine du dépôt : python3 -I specs/moteur-de-match/calculs/exposition_du_porteur.py jeu/sorties/matchs/match-2.journal.jsonl ...
Pour chaque journal : le nombre de pas où le ballon est tenu par un joueur de champ, et la part de ces pas où l'adversaire de champ le plus proche
est à moins de 0,8 ; 1 ; 1,5 ; 2 ; 3 m (positions de la trame du pas). Rien n'est jugé.
"""
import json
import math
import sys

SEUILS = (0.8, 1.0, 1.5, 2.0, 3.0)


def analyser(chemin):
    pas_tenus, sous = 0, {s: 0 for s in SEUILS}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if not ligne.startswith('{"type":"trame"'):
                continue
            t = json.loads(ligne)
            p = t["ballon"].get("porteur")
            if not p:
                continue
            moi = next(j for j in t["joueurs"][p["equipe"]] if j["numero"] == p["numero"])
            if moi["motif"] == "gardien":
                continue
            autres = t["joueurs"]["B" if p["equipe"] == "A" else "A"]
            d = min(math.dist(moi["position"], o["position"]) for o in autres if o["motif"] != "gardien")
            pas_tenus += 1
            for s in SEUILS:
                if d < s:
                    sous[s] += 1
    return pas_tenus, sous


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 1
    for chemin in sys.argv[1:]:
        n, sous = analyser(chemin)
        print(f"{chemin.rsplit('/', 1)[-1]} : {n} pas où un joueur de champ tient le ballon ; adversaire de champ le plus proche à moins de "
              + " ; ".join(f"{s} m : {sous[s]} pas ({100 * sous[s] / n:.0f} %)" for s in SEUILS))
    return 0


if __name__ == "__main__":
    sys.exit(main())
