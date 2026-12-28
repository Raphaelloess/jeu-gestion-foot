#!/usr/bin/env python3
"""Lot 48 : le receveur est-il disputé à l'accueil ? Les contrôles de réception du moteur, par pression et par lieu (moteur seulement : le réel n'a pas la pression sur le receveur).

Usage : python3 -I specs/moteur-de-match/calculs/controles_dans_la_zone_lot_48.py journal1.jsonl [journal2.jsonl ...]

Lit les événements « controle » de nature « reception » (issue « reussi » ou « rate », avec « pression » du receveur) ; le lieu est la distance au but que le receveur attaque (zone : moins de 25 m).
Lit aussi les passes précises de moins de 3 m dans la zone et compte, pour chacune, si l'adversaire reprend le ballon dans les 2 s qui suivent le début de la passe (première prise de ballon de l'adversaire, « possession »).
Sorties : par équipe et par match.
"""
import json
import math
import sys


def main(chemins):
    pm = 2 * len(chemins)
    lieux = {"zone": [0, 0], "hors": [0, 0]}
    classes = {}
    courtes = [0, 0, 0]  # passes précises de moins de 3 m dans la zone, perdues dans les 2 s, toutes
    for chemin in chemins:
        sens, ev, prises = [], [], []
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if ligne.startswith('{"type":"evenement"'):
                    e = json.loads(ligne)
                    if e["genre"] == "debut_de_periode":
                        sens.append((e["pas"], e["sens"]))
                    ev.append(e)
        def s_de(e):
            s = sens[0][1]
            for p, d in sens:
                if p <= e["pas"]:
                    s = d
            return s[e["equipe"]]
        prises = [(e["pas"], e["equipe"]) for e in ev if e["genre"] == "possession"]
        for e in ev:
            if e["genre"] == "controle" and e.get("nature") == "reception":
                s = s_de(e)
                x, y = e["position"][0] * s, e["position"][1] * s
                lieu = "zone" if math.hypot(52.5 - x, y) < 25 else "hors"
                lieux[lieu][0] += 1
                lieux[lieu][1] += 1 if e["issue"] == "rate" else 0
                p = e["pression"]
                c = "pression 0 a 0,25" if p < 0.25 else ("0,25 a 0,5" if p < 0.5 else ("0,5 a 0,75" if p < 0.75 else "0,75 a 1"))
                k = (lieu, c)
                classes.setdefault(k, [0, 0])
                classes[k][0] += 1
                classes[k][1] += 1 if e["issue"] == "rate" else 0
            elif e["genre"] == "passe" and e.get("remise", "non") == "non" and e.get("point_vise") and e["issue"] == "recue":
                s = s_de(e)
                x0, y0 = e["position"][0] * s, e["position"][1] * s
                x1, y1 = e["point_vise"][0] * s, e["point_vise"][1] * s
                if math.hypot(52.5 - x0, y0) < 25 and math.hypot(52.5 - x1, y1) < 25 and math.hypot(x1 - x0, y1 - y0) < 3:
                    courtes[2] += 1
                    adv = "B" if e["equipe"] == "A" else "A"
                    if any(p[1] == adv and e["pas"] <= p[0] <= e["pas"] + 20 for p in prises):
                        courtes[1] += 1
    print(f"MOTEUR : {len(chemins)} matchs")
    for lieu in ("zone", "hors"):
        n, r = lieux[lieu]
        print(f"  receptions {lieu} : {n / pm:.2f} par equipe et par match ; controle rate {r / pm:.2f} ({100 * r / max(n, 1):.2f} %)")
    for k in sorted(classes):
        n, r = classes[k]
        print(f"    {k[0]}, {k[1]} : {n / pm:.2f} ; rate {100 * r / max(n, 1):.2f} %")
    print(f"  passes precises de moins de 3 m dans la zone : {courtes[2] / pm:.2f} par equipe et par match ; l'adversaire prend le ballon dans les 2 s : {courtes[1] / pm:.2f} ({100 * courtes[1] / max(courtes[2], 1):.1f} %)")


if __name__ == "__main__":
    if len(sys.argv) >= 2:
        main(sys.argv[1:])
    else:
        print(__doc__)
