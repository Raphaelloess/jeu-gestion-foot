#!/usr/bin/env python3
"""Ce que le porteur choisit dans le tiers offensif (lot 31 : R238 règle-t-elle le manque de passes vers l'avant du tiers offensif ?).

Usage : python3 -I specs/moteur-de-match/calculs/diagnostic_du_tiers_offensif.py nom=match-N.decisions.jsonl [nom=...]
(fichiers fabriqués par « ./simu match --graine N --lots <liste> --notes-du-porteur » depuis jeu/ ; les fichiers d'un même nom se cumulent.)

Pour chaque nom : les décisions du jeu (cas « jeu ») du porteur dont l'abscisse, vue de son but, est dans le dernier tiers (au moins 2/3 de la
longueur : la définition de parts_par_tiers_wyscout.py), le geste retenu (« choix »), et, pour les passes, la direction (gain de plus de
10 m : avant ; moins de −10 m : arrière). Le sens d'attaque est celui de l'option « conduite_but » de la décision (elle vise le but adverse).
Donne aussi, pour les décisions où une passe vers l'avant d'au moins 70 % de réussite attendue existe, la part où le porteur la joue.
"""
import json
import sys
from collections import Counter


def lire(chemin, compte):
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            if d.get("genre") != "decision" or d.get("cas") != "jeu":
                continue
            sens = None
            for o in d["options"]:
                if o["option"] == "conduite_but":
                    sens = 1 if o["point"][0] - d["position"][0] > 0 else -1
            if sens is None:
                continue
            u = d["position"][0] * sens + 52.5
            if u < 105.0 * 2.0 / 3.0:
                continue
            compte["decisions"] += 1
            choix = d.get("choix")
            if choix in ("passe_sol", "passe_lobee"):
                cible = next((o for o in d["options"] if o["option"] == choix and o.get("cible") == d.get("choix_cible")), None)
                gain = (cible["point"][0] - d["position"][0]) * sens if cible else 0.0
                choix += " avant" if gain > 10 else (" arrière" if gain < -10 else " latérale")
            compte["choix : " + str(choix)] += 1
            avant = [o for o in d["options"] if o["option"] == "passe_sol" and (o["point"][0] - d["position"][0]) * sens > 10 and o["p"] >= 0.70]
            if avant:
                compte["avec une passe avant sûre (0,70 et plus)"] += 1
                if choix and choix.startswith("passe") and choix.endswith("avant"):
                    compte["  dont il la joue (ou une autre passe avant)"] += 1


def main(args):
    par_nom = {}
    for a in args:
        nom, chemin = a.split("=", 1)
        lire(chemin, par_nom.setdefault(nom, Counter()))
    cles = sorted({k for c in par_nom.values() for k in c})
    print("| | " + " | ".join(par_nom) + " |\n|---|" + "---|" * len(par_nom))
    for k in ["decisions"] + [k for k in cles if k != "decisions"]:
        print(f"| {k} | " + " | ".join(str(c.get(k, 0)) for c in par_nom.values()) + " |")


if __name__ == "__main__":
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    main(sys.argv[1:])
