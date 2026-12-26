#!/usr/bin/env python3
"""Pourquoi le moteur joue-t-il si peu de passes vers l'arrière ? (lot 30, R237 : diagnostic sur les notes du porteur)

Usage : python3 -I specs/moteur-de-match/calculs/diagnostic_du_retrait.py match-N.decisions.jsonl [...]
(fichier fabriqué par « ./simu match --graine N --lots <liste> --notes-du-porteur », depuis jeu/ ; les journaux écrivent les positions
dans le repère du terrain : le sens d'attaque d'une décision est lu sur la direction de son option « conduite_but »).

Définitions : une décision « du jeu » (cas « jeu ») ; une passe de retrait est une passe au sol dont le point visé est à 10 m ou plus
derrière le porteur (« retrait.recul_min »), à 25 m ou moins (« passe_sure.longueur_max ») ; « pari » : l'option retenue (le « choix »
du journal) a une réussite attendue sous 0,70 (« passe_sure.pari »), et n'est ni un tir, ni un centre, ni un dribble, ni un dégagement.
"""
import json
import statistics as st
import sys
from collections import Counter


def sens(d):
    for o in d["options"]:
        if o["option"] == "conduite_but":
            return 1 if o["point"][0] - d["position"][0] > 0 else -1
    return None


def main(chemins):
    n = avec_retrait = retrait_p70 = retrait_p85 = choix_retrait = candidats = 0
    p_retrait = []
    par_categorie = Counter()
    for chemin in chemins:
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                d = json.loads(ligne)
                s = sens(d) if d.get("cas") == "jeu" else None
                if s is None:
                    continue
                n += 1
                pu = d["position"][0]
                retraits = [o for o in d["options"] if o["option"] == "passe_sol" and -(o["point"][0] - pu) * s >= 10 and o["longueur_m"] <= 25]
                if retraits:
                    avec_retrait += 1
                    meilleur = max(o["p"] for o in retraits)
                    p_retrait.append(meilleur)
                    retrait_p70 += meilleur >= 0.70
                    retrait_p85 += meilleur >= 0.85
                choisi = None
                for o in d["options"]:
                    if o["option"] == d["choix"] and (o["cible"] == d["choix_cible"]):
                        choisi = o
                if choisi is None:
                    continue
                if d["choix"] == "passe_sol" and -(choisi["point"][0] - pu) * s >= 10:
                    choix_retrait += 1
                if d["choix"] in ("tir", "centre", "degagement", "dribble"):
                    continue
                if choisi["p"] < 0.70:
                    par_categorie["pari : " + ("passe" if d["choix"].startswith("passe") else d["choix"])] += 1
                    candidats += bool(retraits and max(o["p"] for o in retraits) >= 0.70)
    print(f"{n} décisions du jeu\n")
    print(f"- une passe de retrait à 25 m ou moins est une option : {avec_retrait} décisions ({100 * avec_retrait / n:.0f} %) ; de réussite attendue d'au moins 0,70 : {retrait_p70} ({100 * retrait_p70 / n:.0f} %) ; d'au moins 0,85 : {retrait_p85} ({100 * retrait_p85 / n:.1f} %)")
    q = st.quantiles(p_retrait, n=4)
    print(f"- réussite attendue de la meilleure passe de retrait (quand il y en a une) : quartiles {q[0]:.2f} ; {q[1]:.2f} ; {q[2]:.2f}")
    print(f"- le porteur retient une passe de retrait : {choix_retrait} décisions ({100 * choix_retrait / n:.1f} %)")
    print(f"- l'option retenue est un pari (réussite sous 0,70) : {sum(par_categorie.values())} décisions ({100 * sum(par_categorie.values()) / n:.1f} %) : {dict(par_categorie)}")
    print(f"- parmi elles, une passe de retrait d'au moins 0,70 existait : {candidats} ({100 * candidats / max(sum(par_categorie.values()), 1):.0f} %) : ce que R237 remplace")


if __name__ == "__main__":
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    main(sys.argv[1:])
