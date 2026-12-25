#!/usr/bin/env python3
"""Lot 26 : le gardien de près. Lit des journaux de match (jeu/sorties/matchs/match-N.journal.jsonl) et, pour chaque tir
cadré à moins de 11 m du centre du but, donne ce qui sépare le but de l'arrêt : le gardien est-il à moins de 2 m du tireur ?
à quelle distance de son axe le ballon traverse-t-il son plan ? à quelle vitesse ? Puis les tirs de 25 m et plus.

Usage, depuis la racine du dépôt (après « ./simu rejouer --graine N --lots ... --sans-ouvrir ») :
    python3 specs/moteur-de-match/calculs/gardien_de_pres.py jeu/sorties/matchs/match-3.journal.jsonl [autres journaux]

Le plan du gardien est reconstruit sur la trame du pas de la frappe : à quelques dixièmes de mètre près pour un gardien qui
bouge (la Physique lit la photo du pas d'avant). Les cas à moins de 0,5 m du tireur sont donc à prendre comme des ordres de grandeur.
"""
import json
import math
import sys
from collections import defaultdict


def lire(chemin):
    ev, tr = [], {}
    with open(chemin, encoding="utf-8") as f:
        for l in f:
            if '"type":"trame"' in l:
                d = json.loads(l)
                tr[d["pas"]] = d
            elif '"type":"evenement"' in l:
                ev.append(json.loads(l))
    return ev, tr


def main(chemins):
    cas, loin = [], []
    for chemin in chemins:
        ev, tr = lire(chemin)
        for i, e in enumerate(ev):
            if e["genre"] != "tir":
                continue
            x, y = e["position"]
            gx = 52.5 if x > 0 else -52.5
            d = math.hypot(gx - x, y)
            minute = f"{int(e['pas'] / 600)}:{int(e['pas'] / 10) % 60:02d}"
            if d >= 25:
                loin.append((chemin, e["pas"], minute, e["equipe"], e["joueur"], d, e["issue"], e.get("repli")))
                continue
            if d >= 11 or e["issue"] != "cadre" or not e.get("franchit"):
                continue
            res = "?"
            for f in ev[i + 1:i + 40]:
                if f["genre"] in ("but", "arret") and e["pas"] <= f["pas"] <= e.get("pas_fin", e["pas"]) + 30:
                    res = f["genre"]
                    break
            adv = "A" if e["equipe"] == "B" else "B"
            t0 = tr.get(e["pas"])
            g = next((j for j in t0["joueurs"][adv] if j["numero"] == 1), None) if t0 else None
            if not g:
                continue
            gxp, gyp = g["position"]
            long_ = abs(gx - x)
            if abs(gxp - x) >= long_:
                cas.append((chemin, e["pas"], minute, d, res, None, None, None, e.get("vitesse")))
                continue
            f_ = abs(gxp - x) / long_
            fy, fh = e["franchit"]
            ecart = y + (fy - y) * f_ - gyp
            cas.append((chemin, e["pas"], minute, d, res, abs(gxp - x), abs(ecart), fh * f_, e.get("vitesse")))
    print(f"Tirs cadrés à moins de 11 m : {len(cas)} ; buts {sum(c[4] == 'but' for c in cas)}, arrêts {sum(c[4] == 'arret' for c in cas)}")
    paliers = [(0.0, 0.5), (0.5, 0.9), (0.9, 1.5), (1.5, 2.2), (2.2, 99.0)]
    print("\nPar distance du ballon à l'axe du gardien, dans son plan (R229 : le corps bloque à 0,475 m pour un gardien de 1,90 m) :")
    for lo, hi in paliers:
        s = [c for c in cas if c[6] is not None and lo <= c[6] < hi]
        print(f"  {lo:3.1f} à {hi:4.1f} m : {len(s):3d} cadrés, {sum(c[4] == 'arret' for c in s):3d} arrêtés")
    s = [c for c in cas if c[6] is None]
    print(f"  tireur au niveau du gardien ou plus loin que lui : {len(s)} cadrés, {sum(c[4] == 'arret' for c in s)} arrêtés")
    print("\nPar vitesse du tir :")
    par = defaultdict(lambda: [0, 0])
    for c in cas:
        par[c[8]][0] += 1
        par[c[8]][1] += c[4] == "arret"
    for v, (n, a) in sorted(par.items(), key=lambda kv: str(kv[0])):
        print(f"  {v} m/s : {n} cadrés, {a} arrêtés")
    print("\nCadrés à moins de 11 m (journal, pas, minute) :")
    for c in cas:
        g = "-" if c[5] is None else f"gardien à {c[5]:.1f} m du tireur, ballon à {c[6]:.2f} m de son axe, à {c[7]:.2f} m de haut"
        print(f"  {c[0].split('/')[-1]} pas {c[1]} ({c[2]}) : {c[4]}, {c[3]:.1f} m, {g}")
    print(f"\nTirs à 25 m ou plus : {len(loin)}")
    for c in loin:
        print(f"  {c[0].split('/')[-1]} pas {c[1]} ({c[2]}) : {c[3]}{c[4]}, {c[5]:.1f} m, {c[6]}, repli {c[7]}")


if __name__ == "__main__":
    main(sys.argv[1:])
