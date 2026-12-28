#!/usr/bin/env python3
"""Lot 48 : les conduites qui font entrer le ballon dans la zone de moins de 25 m (moteur seulement : le réel n'a pas les conduites ni la position des défenseurs).

Usage : python3 -I specs/moteur-de-match/calculs/conduites_vers_la_zone_lot_48.py journal1.jsonl [journal2.jsonl ...]

Une « conduite » du journal (événement « conduite », de « position » à « arrivee ») FRANCHIT si elle part à 25 m ou plus du centre du but adverse et arrive à moins de 25 m. Pour chaque franchissement et,
comme témoin, pour les conduites qui avancent sans franchir et partent à 30-45 m du but, on lit la trame du pas de départ : le défenseur de champ adverse le plus proche (m), le nombre de défenseurs de champ à
moins de 5 m, le nombre de défenseurs à moins de 8 m qui sont plus près de leur ligne de but que le porteur (« devant »), et la longueur de la conduite (m ; durée en s).
Sorties : nombre par équipe et par match, et moyennes.
"""
import json
import math
import sys

def main(chemins):
    fr, te = [], []
    pm = 2 * len(chemins)
    for chemin in chemins:
        sens, brut, trames = [], [], {}
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if ligne.startswith('{"type":"evenement"'):
                    e = json.loads(ligne)
                    if e["genre"] == "debut_de_periode":
                        sens.append((e["pas"], e["sens"]))
                    elif e["genre"] == "conduite":
                        brut.append(e)
                elif ligne.startswith('{"type":"trame"'):
                    t = json.loads(ligne)
                    trames[t["pas"]] = t
        for e in brut:
            s = sens[0][1]
            for p, d in sens:
                if p <= e["pas"]:
                    s = d
            att = e["equipe"]
            deff = "B" if att == "A" else "A"
            sa, sd = s[att], s[deff]
            x0, y0 = e["position"][0] * sa, e["position"][1] * sa
            x1, y1 = e["arrivee"][0] * sa, e["arrivee"][1] * sa
            d0, d1 = math.hypot(52.5 - x0, y0), math.hypot(52.5 - x1, y1)
            franchit = d0 >= 25 and d1 < 25
            temoin = 30 <= d0 < 45 and d1 < d0 and not franchit
            if not (franchit or temoin) or e["pas"] not in trames:
                continue
            tr = trames[e["pas"]]
            ds, a5, devant = [], 0, 0
            for j in tr["joueurs"][deff]:
                if j["numero"] == 1:
                    continue
                x, y = j["position"][0] * sa, j["position"][1] * sa
                d = math.hypot(x - x0, y - y0)
                ds.append(d)
                if d < 5:
                    a5 += 1
                if d < 8 and 52.5 - x < 52.5 - x0:
                    devant += 1
            fiche = (min(ds), a5, devant, math.hypot(x1 - x0, y1 - y0), (e["pas_fin"] - e["pas"]) / 10.0)
            (fr if franchit else te).append(fiche)
    def moy(l, i):
        return sum(f[i] for f in l) / len(l) if l else float("nan")
    print(f"MOTEUR : {len(chemins)} matchs")
    for nom, l in (("conduites qui franchissent les 25 m", fr), ("temoins : conduites qui avancent, depart a 30-45 m du but, sans franchir", te)):
        print(f"  {nom} : {len(l) / pm:.2f} par equipe et par match ; defenseur le plus proche {moy(l, 0):.2f} m ; defenseurs a moins de 5 m {moy(l, 1):.2f} ; "
              f"devant a moins de 8 m {moy(l, 2):.2f} ; longueur {moy(l, 3):.2f} m ; duree {moy(l, 4):.2f} s ; "
              f"sans defenseur a moins de 5 m : {100 * sum(1 for f in l if f[1] == 0) / max(len(l), 1):.1f} % ; sans defenseur devant : {100 * sum(1 for f in l if f[2] == 0) / max(len(l), 1):.1f} %")

if __name__ == "__main__":
    if len(sys.argv) >= 2:
        main(sys.argv[1:])
    else:
        print(__doc__)
