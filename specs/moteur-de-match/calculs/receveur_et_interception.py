#!/usr/bin/env python3
"""Un receveur qui vient au ballon aurait-il évité l'interception ? (lot 30, R239 : mesure sur journaux)

Usage : python3 -I specs/moteur-de-match/calculs/receveur_et_interception.py journal1.jsonl [journal2.jsonl ...]

Pour chaque passe au sol du jeu perdue par une interception (issue « interceptee » ; remise « non »), au pas de la frappe :
- le point d'interception I : « arrivee » (où le ballon a été touché) ; sa fraction f le long de la passe (départ -> point visé) ;
- le temps t que le ballon met à I : (pas_fin − pas) / 10 ;
- la distance du receveur à I, et la vitesse moyenne qu'il lui aurait fallu pour y être au moment où le ballon y passe : d_receveur / t ;
- la distance de l'adversaire qui a touché le ballon à I et la vitesse qu'il a dû tenir : d_adversaire / t.
Une interception est « à portée du receveur » quand la vitesse qu'il lui aurait fallu est au plus « vitesse_max » (8 m/s, la pointe d'un
joueur de champ : la valeur des réglages « course.vitesse_max » arrondie ; seulement pour cette lecture). Mesure d'un défaut : aucune cible.
"""
import json
import math
import sys
from collections import defaultdict

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402

VITESSE_MAX = 8.0


def mediane(v):
    v = sorted(v)
    return v[len(v) // 2] if v else float("nan")


def lire(chemin):
    passes = []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"evenement"') and '"genre":"passe"' in ligne:
                d = json.loads(ligne)
                if d.get("remise") == "non" and d["trajectoire"] == "sol" and d["issue"] == "interceptee":
                    passes.append(d)
    voulus = {d["pas"] for d in passes}
    trames = {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"trame","pas":'):
                pas = int(ligne[22:ligne.index(",", 22)])
                if pas in voulus:
                    trames[pas] = json.loads(ligne)
    res = []
    for d in passes:
        t = trames.get(d["pas"])
        tp = d.get("touche_par")
        if t is None or tp is None:
            continue
        eq = d["equipe"]
        adv = "B" if eq == "A" else "A"
        mes = {j["numero"]: j for j in t["joueurs"][eq]}
        ads = {j["numero"]: j for j in t["joueurs"][adv]}
        rec = mes.get(d["vise"])
        tou = ads.get(tp["numero"]) if tp.get("equipe") == adv else None
        if rec is None or tou is None:
            continue
        x0, y0 = d["position"]
        x1, y1 = d["point_vise"]
        xi, yi = d["arrivee"]
        longueur = math.hypot(x1 - x0, y1 - y0)
        temps = (d["pas_fin"] - d["pas"]) / 10.0
        if longueur < 5 or temps <= 0:
            continue
        ux, uy = (x1 - x0) / longueur, (y1 - y0) / longueur
        res.append({
            "f": ((xi - x0) * ux + (yi - y0) * uy) / longueur, "longueur": longueur, "temps": temps,
            "d_rec": math.hypot(rec["position"][0] - xi, rec["position"][1] - yi),
            "d_adv": math.hypot(tou["position"][0] - xi, tou["position"][1] - yi),
            "motif": tou["motif"],
        })
    return res


def main(chemins):
    res = []
    for c in chemins:
        res += lire(c)
    n = len(res)
    print(f"{n} passes au sol interceptées, lues avec leur trame\n")
    print(f"- fraction de la passe où le ballon est touché : médiane {mediane([r['f'] for r in res]):.2f} ; "
          f"moins de 0,3 : {100 * sum(1 for r in res if r['f'] < 0.3) / n:.0f} % ; de 0,3 à 0,7 : {100 * sum(1 for r in res if 0.3 <= r['f'] <= 0.7) / n:.0f} % ; plus de 0,7 : {100 * sum(1 for r in res if r['f'] > 0.7) / n:.0f} %")
    print(f"- temps du ballon jusqu'au point touché : médiane {mediane([r['temps'] for r in res]):.2f} s")
    print(f"- distance du receveur à ce point : médiane {mediane([r['d_rec'] for r in res]):.1f} m ; de l'adversaire : {mediane([r['d_adv'] for r in res]):.1f} m")
    a_portee = [r for r in res if r["d_rec"] / r["temps"] <= VITESSE_MAX]
    print(f"- à portée du receveur (il y serait en courant à {VITESSE_MAX:.0f} m/s ou moins, ballon compris) : {100 * len(a_portee) / n:.1f} % [{pm.wilson(len(a_portee), n)[0]:.1f} ; {pm.wilson(len(a_portee), n)[1]:.1f}] ({len(a_portee)} sur {n})")
    par_motif = defaultdict(list)
    for r in res:
        par_motif[r["motif"]].append(r)
    print("\n| Motif de l'adversaire | Passes | Fraction médiane | Distance du receveur au point (m) | À portée du receveur |\n|---|---|---|---|---|")
    for m, g in sorted(par_motif.items(), key=lambda kv: -len(kv[1])):
        p = sum(1 for r in g if r["d_rec"] / r["temps"] <= VITESSE_MAX)
        print(f"| {m} | {len(g)} | {mediane([r['f'] for r in g]):.2f} | {mediane([r['d_rec'] for r in g]):.1f} | {100 * p / len(g):.0f} % |")


if __name__ == "__main__":
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    main(sys.argv[1:])
