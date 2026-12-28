#!/usr/bin/env python3
"""Lot 48 : les passes qui entrent dans la zone de moins de 25 m vers un receveur marqué (moteur seulement : les notes du porteur donnent « adv_receveur_m », le réel non).

Usage : python3 -I specs/moteur-de-match/calculs/receveurs_marques_lot_48.py match-1 match-2 ... (préfixes sans extension : le programme lit <préfixe>.journal.jsonl et <préfixe>.decisions.jsonl)

Pour chaque décision du jeu dont le choix est une passe au sol ou lobée (sans les centres) : la passe entre si elle part à 25 m ou plus du but adverse et que son point visé est à moins de 25 m. « adv_receveur_m » :
l'adversaire le plus proche du receveur à la décision (gardien compris). Sorties par équipe et par match : passes d'entrée, part reçue (issue « recue » de la passe jouée), et la part des passes d'entrée
dont le receveur a un adversaire à moins de 2 m, à moins de 3 m, à moins de 4 m.
"""
import json
import math
import sys


def main(prefixes):
    lignes = []
    for pref in prefixes:
        ev, sens = {}, []
        with open(pref + ".journal.jsonl", encoding="utf-8") as f:
            for l in f:
                if l.startswith('{"type":"evenement"'):
                    e = json.loads(l)
                    if e["genre"] == "debut_de_periode":
                        sens.append((e["pas"], e["sens"]))
                    if e["genre"] in ("passe", "centre") and e.get("remise", "non") == "non" and e.get("point_vise"):
                        ev[(e["pas"], e["equipe"], e["joueur"])] = e
        with open(pref + ".decisions.jsonl", encoding="utf-8") as f:
            for l in f:
                o = json.loads(l)
                if o["genre"] != "decision" or o["cas"] != "jeu" or o["choix"] not in ("passe_sol", "passe_lobee"):
                    continue
                e = ev.get((o["pas"], o["equipe"], o["numero"]))
                if not e or e["genre"] == "centre":
                    continue
                s = sens[0][1]
                for p, d in sens:
                    if p <= o["pas"]:
                        s = d
                sa = s[o["equipe"]]
                x0, y0 = e["position"][0] * sa, e["position"][1] * sa
                x1, y1 = e["point_vise"][0] * sa, e["point_vise"][1] * sa
                if math.hypot(52.5 - x0, y0) < 25 or math.hypot(52.5 - x1, y1) >= 25:
                    continue
                op = [q for q in o["options"] if q["option"] == o["choix"] and q.get("cible") == o["choix_cible"]]
                if op and op[0]["adv_receveur_m"] is not None:
                    lignes.append((op[0]["adv_receveur_m"], e["issue"] == "recue"))
    pm = 2 * len(prefixes)
    print(f"MOTEUR : {len(prefixes)} matchs ; passes au sol et lobees (sans les centres) qui entrent dans la zone : {len(lignes) / pm:.2f} par equipe et par match, recues {100 * sum(1 for l in lignes if l[1]) / max(len(lignes), 1):.1f} %")
    for r in (2, 3, 4):
        sel = [l for l in lignes if l[0] <= r]
        print(f"  receveur a {r} m ou moins d'un adversaire : {len(sel) / pm:.2f} par equipe et par match ({100 * len(sel) / max(len(lignes), 1):.1f} % des passes d'entree), recues {100 * sum(1 for l in sel if l[1]) / max(len(sel), 1):.1f} %")


if __name__ == "__main__":
    if len(sys.argv) >= 2:
        main(sys.argv[1:])
    else:
        print(__doc__)
