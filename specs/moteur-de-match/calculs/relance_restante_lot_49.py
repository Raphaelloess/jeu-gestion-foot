#!/usr/bin/env python3
"""Lot 49 : dans un match joué AVEC R270, que reste-t-il des longues gardes de balle dans le tiers défensif ?

Usage : python3 -I specs/moteur-de-match/calculs/relance_restante_lot_49.py journal1.jsonl decisions1.jsonl [journal2.jsonl decisions2.jsonl ...]

Compte les décisions du jeu (cas « jeu ») prises à 35 m (un tiers de 105 m) de sa ligne de but ou moins, avec au moins 55 pas de possession (5,5 s), dont le choix est une conduite ou la temporisation, et,
parmi elles, celles où une passe au sol éligible à R270 existait (réussite estimée d'au moins 0,70, au plus 25 m, adversaire du receveur à plus de 2 m : les valeurs de donnees/reglages/agents.json,
passe_sure.pari, passe_sure.longueur_max, relance.receveur_franc). Avec R270 allumée, ce dernier nombre doit être zéro : sinon la règle ne fait pas ce qu'elle dit.
"""
import json
import sys

LONGUEUR, TIERS, DUREE_PAS, PARI, LONGUEUR_MAX, FRANC = 105.0, 1.0 / 3.0, 55, 0.70, 25.0, 2.0


def main():
    args = sys.argv[1:]
    n = garde = eligibles = 0
    for i in range(0, len(args), 2):
        sens = []
        with open(args[i], encoding="utf-8") as f:
            for ligne in f:
                if '"genre":"debut_de_periode"' in ligne:
                    e = json.loads(ligne)
                    sens.append((e["pas"], e["sens"]))
        with open(args[i + 1], encoding="utf-8") as f:
            for ligne in f:
                if not ligne.startswith('{"genre":"decision"'):
                    continue
                d = json.loads(ligne)
                if d["cas"] != "jeu":
                    continue
                s = sens[0][1]
                for p, dd in sens:
                    if p <= d["pas"]:
                        s = dd
                u = d["position"][0] * s[d["equipe"]] + LONGUEUR / 2.0
                if u > TIERS * LONGUEUR or d["possession_pas"] < DUREE_PAS:
                    continue
                n += 1
                if d["choix"].startswith("conduite") or d["choix"] == "temporisation":
                    garde += 1
                    if any(o["option"] == "passe_sol" and o["p"] >= PARI and o["longueur_m"] <= LONGUEUR_MAX and (o["adv_receveur_m"] is None or o["adv_receveur_m"] > FRANC) for o in d["options"]):
                        eligibles += 1
    print(f"{len(args) // 2} matchs : {n} décisions du tiers défensif à 5,5 s de possession ou plus ; {garde} conduites ou attentes ; dont {eligibles} avec une passe au sol éligible à R270")


if __name__ == "__main__":
    main()
