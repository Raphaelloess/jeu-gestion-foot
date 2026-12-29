#!/usr/bin/env python3
"""Lot 54 : la conduite du porteur change-t-elle de direction d'une décision à l'autre ?

  python3 -I specs/moteur-de-match/calculs/decisions_du_porteur_lot_54.py match-1.decisions.jsonl [match-2.decisions.jsonl ...]

Lit les fichiers de décisions écrits par « ./simu match --notes-du-porteur » (une ligne « decision » par décision d'un porteur, toutes les 5 pas = 0,5 s).
Définition (fixée avant la mesure) : deux décisions CONSÉCUTIVES du même joueur, séparées d'au plus 5 pas, qui choisissent toutes deux une option « conduite_* »
(but, aile, gauche, droite…). On compte la part des couples où l'option change. Le motif lu sur les trames (« conduite ») n'est pas utilisé ici.
Rien ici ne touche au moteur ; aucun chiffre n'est visé.
"""
import json
import sys
from collections import Counter


def lire(chemins):
    couples = 0
    changements = 0
    options = Counter()
    suites = Counter()
    for chemin in chemins:
        precedent = {}
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                o = json.loads(ligne)
                if o.get("genre") != "decision":
                    continue
                cle = (o["equipe"], o["numero"])
                choix = o["choix"]
                avant = precedent.get(cle)
                if choix.startswith("conduite"):
                    options[choix] += 1
                if avant is not None and o["pas"] - avant[0] <= 5 and avant[1].startswith("conduite") and choix.startswith("conduite"):
                    couples += 1
                    if choix != avant[1]:
                        changements += 1
                    suites[(avant[1], choix)] += 1
                precedent[cle] = (o["pas"], choix)
    return couples, changements, options, suites


def main(chemins):
    couples, changements, options, suites = lire(chemins)
    total = sum(options.values())
    print(f"{len(chemins)} fichier(s) de décisions : {total} décisions de conduite ; {couples} couples de décisions de conduite consécutives (à 5 pas au plus) du même joueur ;"
          f" l'option change dans {changements} ({100.0 * changements / couples if couples else 0.0:.1f} %).")
    print("  options choisies : " + " ; ".join(f"{k} {v}" for k, v in options.most_common()))


if __name__ == "__main__":
    if len(sys.argv) < 2:
        print(__doc__)
        sys.exit(1)
    main(sys.argv[1:])
