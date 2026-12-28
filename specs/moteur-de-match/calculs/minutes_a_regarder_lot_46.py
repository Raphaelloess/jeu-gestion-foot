#!/usr/bin/env python3
"""Lot 46 : les minutes à regarder d'un match avec R264 et R265 (graine donnée), et le premier pas où il diffère du même match sans elles.

Usage, depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/minutes_a_regarder_lot_46.py match-avec.journal.jsonl match-sans.journal.jsonl

Le journal « avec » est celui de la configuration avec R264 et R265, le journal « sans » celui de la même configuration sans elles, même graine. La sortie donne :
  1. le premier pas où les deux journaux diffèrent (les lignes d'événements sont comparées une à une) ;
  2. R265 : les passes au sol de moins de 15 m que le presseur du passeur (l'adversaire de champ le plus proche à la frappe, à 4 m ou moins : « pression.rayon ») touche, avec la
     distance du presseur à la ligne de passe ; les six premières de la partie ;
  3. R264 : les six passes au sol de 15 m ou plus dont le ballon part le plus loin de la ligne visée (écart latéral à la distance de la passe, lu au premier pas de vol comme dans
     mesure_lot_46.py), avec leur issue.
L'heure est pas ÷ 10 (mm:ss.d) ; « rejouer --graine N --lots ... --a mm:ss » ouvre la page à cette minute.
"""
import json
import math
import sys


def heure(pas):
    s = pas / 10.0
    return f"{int(s // 60):02d}:{s % 60:04.1f}"


def lignes_de_evenements(chemin):
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"evenement"'):
                yield ligne


def premier_ecart(a, b):
    for x, y in zip(lignes_de_evenements(a), lignes_de_evenements(b)):
        if x != y:
            return json.loads(x)["pas"], json.loads(y)["pas"]
    return None


def lire(chemin):
    passes = []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"evenement"') and '"genre":"passe"' in ligne:
                d = json.loads(ligne)
                if d.get("remise") == "non" and d.get("point_vise") and d["trajectoire"] == "sol":
                    passes.append(d)
    voulus = set()
    for d in passes:
        voulus.update((d["pas"] - 1, d["pas"]))
    trames = {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"trame","pas":'):
                pas = int(ligne[22:ligne.index(",", 22)])
                if pas in voulus:
                    t = json.loads(ligne)
                    trames[pas] = (t["ballon"]["position"], {e: {j["numero"]: j["position"] for j in t["joueurs"][e]} for e in "AB"})
    return passes, trames


def dist_segment(px, py, ax, ay, bx, by):
    dx, dy = bx - ax, by - ay
    n = dx * dx + dy * dy
    t = 0.0 if n == 0 else max(0.0, min(1.0, ((px - ax) * dx + (py - ay) * dy) / n))
    return math.hypot(px - (ax + t * dx), py - (ay + t * dy))


def main(avec, sans):
    e = premier_ecart(avec, sans)
    print(f"1. premier événement qui diffère : " + ("aucun" if e is None else f"pas {e[0]} ({heure(e[0])}) avec, pas {e[1]} ({heure(e[1])}) sans"))
    passes, trames = lire(avec)
    presseurs, ecarts = [], []
    for d in passes:
        p = d["pas"]
        if p - 1 not in trames or p not in trames:
            continue
        x0, y0 = d["position"]
        vx, vy = d["point_vise"]
        dist = math.hypot(vx - x0, vy - y0)
        eq = d["equipe"]
        adv = "B" if eq == "A" else "A"
        champ = {n: q for n, q in trames[p - 1][1][adv].items() if n != 1}
        if champ:
            n_pres, q = min(champ.items(), key=lambda t: (math.hypot(t[1][0] - x0, t[1][1] - y0), t[0]))
            dp = math.hypot(q[0] - x0, q[1] - y0)
            if dp <= 4.0 and dist < 15.0 and d.get("touche_par") and d["touche_par"]["equipe"] == adv and d["touche_par"]["numero"] == n_pres:
                presseurs.append((p, d, n_pres, dp, dist_segment(q[0], q[1], x0, y0, vx, vy), dist))
        bx, by = trames[p][0]
        ux, uy = bx - x0, by - y0
        if dist >= 15.0 and math.hypot(ux, uy) >= 0.5 and d["pas_fin"] > p:
            ang = math.atan2((vx - x0) * uy - (vy - y0) * ux, (vx - x0) * ux + (vy - y0) * uy)
            ecarts.append((abs(dist * math.sin(ang)), p, d, dist))
    print("\n2. R265 : passes au sol de moins de 15 m touchées par le presseur du passeur (heure ; passeur ; presseur ; sa distance au passeur ; sa distance à la ligne ; longueur ; issue)")
    for p, d, n, dp, dl, dist in presseurs[:6]:
        print(f"   {heure(p)} (pas {p}) : {d['equipe']}{d['joueur']} vers {d['vise']}, presseur {'B' if d['equipe'] == 'A' else 'A'}{n} à {dp:.2f} m du passeur, {dl:.2f} m de la ligne, passe de {dist:.1f} m, issue {d['issue']}")
    print(f"   ({len(presseurs)} passes de ce genre dans le match)")
    print("\n3. R264 : passes au sol de 15 m ou plus qui partent le plus loin de la ligne visée (heure ; passeur ; écart latéral à la distance de la passe ; longueur ; issue)")
    for ec, p, d, dist in sorted(ecarts, reverse=True)[:6]:
        print(f"   {heure(p)} (pas {p}) : {d['equipe']}{d['joueur']} vers {d['vise']}, {ec:.2f} m de côté pour {dist:.1f} m, issue {d['issue']}")
    return 0


if __name__ == "__main__":
    if len(sys.argv) != 3:
        print(__doc__)
        sys.exit(1)
    sys.exit(main(sys.argv[1], sys.argv[2]))
