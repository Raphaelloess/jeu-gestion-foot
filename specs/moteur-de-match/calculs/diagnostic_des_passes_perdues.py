#!/usr/bin/env python3
"""Pourquoi une passe au sol est-elle perdue ? Lecture des journaux (lot 29, diagnostic).

Usage : python3 -I specs/moteur-de-match/calculs/diagnostic_des_passes_perdues.py journal1.jsonl [journal2.jsonl ...]

Pour chaque passe du jeu (remise « non »), au pas du départ, lit la trame : la pression sur le passeur (adversaire le plus
proche du passeur), la liberté du receveur (adversaire le plus proche du receveur), le plus proche adversaire du segment de passe
(départ -> point visé), et pour une passe perdue le joueur qui a touché le ballon (distance au passeur, au segment, motif).
Les passes sont classées comme dans precision_des_passes_moteur.py (sens lu dans « debut_de_periode »).
"""
import json
import math
import sys
from collections import defaultdict

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402


def distance_au_segment(px, py, ax, ay, bx, by):
    dx, dy = bx - ax, by - ay
    n = dx * dx + dy * dy
    t = 0.0 if n == 0 else max(0.0, min(1.0, ((px - ax) * dx + (py - ay) * dy) / n))
    return math.hypot(px - (ax + t * dx), py - (ay + t * dy))


def lire(chemins):
    resultats = []
    for chemin in chemins:
        passes = []
        sens_des_equipes = {"A": 1.0, "B": -1.0}
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if not ligne.startswith('{"type":"evenement"'):
                    continue
                if '"genre":"debut_de_periode"' in ligne:
                    sens_des_equipes = {k: float(v) for k, v in json.loads(ligne)["sens"].items()}
                elif '"genre":"passe"' in ligne:
                    d = json.loads(ligne)
                    if d.get("remise") == "non" and d["trajectoire"] == "sol":
                        d["_sens"] = sens_des_equipes[d["equipe"]]
                        passes.append(d)
        voulus = {d["pas"]: [] for d in passes}
        for d in passes:
            voulus[d["pas"]].append(d)
        trames = {}
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if ligne.startswith('{"type":"trame","pas":'):
                    pas = int(ligne[22:ligne.index(",", 22)])
                    if pas in voulus:
                        trames[pas] = json.loads(ligne)
        for d in passes:
            t = trames.get(d["pas"])
            if t is None:
                continue
            eq, adv = d["equipe"], "B" if d["equipe"] == "A" else "A"
            mes = {j["numero"]: j for j in t["joueurs"][eq]}
            ads = {j["numero"]: j for j in t["joueurs"][adv]}
            x0, y0 = d["position"]
            x1, y1 = d["point_vise"]
            rec = mes.get(d["vise"])
            champ = [j for j in ads.values() if j["motif"] != "gardien"]
            if rec is None or not champ:
                continue
            pression = min(math.hypot(j["position"][0] - x0, j["position"][1] - y0) for j in champ)
            libre = min(math.hypot(j["position"][0] - rec["position"][0], j["position"][1] - rec["position"][1]) for j in champ)
            seg = min(distance_au_segment(j["position"][0], j["position"][1], x0, y0, rec["position"][0], rec["position"][1]) for j in champ)
            gain = (x1 - x0) * d["_sens"]
            info = {
                "dir": pm.direction(gain), "tiers": pm.tiers(x0 * d["_sens"]), "ok": d["issue"] == "recue", "issue": d["issue"],
                "pression": pression, "libre": libre, "segment": seg,
                "longueur": math.hypot(x1 - x0, y1 - y0), "pas": d["pas"],
                "equipe": eq, "joueur": d["joueur"], "vise": d["vise"], "chemin": chemin,
            }
            tp = d.get("touche_par")
            if tp is not None and tp.get("equipe") == adv and tp["numero"] in ads:
                j = ads[tp["numero"]]
                info["inter_motif"] = j["motif"]
                info["inter_dist_passeur"] = math.hypot(j["position"][0] - x0, j["position"][1] - y0)
                info["inter_dist_segment"] = distance_au_segment(j["position"][0], j["position"][1], x0, y0, rec["position"][0], rec["position"][1])
                info["inter_numero"] = tp["numero"]
            resultats.append(info)
    return resultats


def mediane(valeurs):
    v = sorted(valeurs)
    return v[len(v) // 2] if v else float("nan")


def main(chemins):
    res = lire(chemins)
    print(f"{len(res)} passes au sol lues avec leur trame\n")
    print("| Classe | Passes | Perdues | Pression médiane (reçues / perdues) | Receveur libre médian (reçues / perdues) | Adversaire à moins de 3 m du segment : reçues / perdues |")
    print("|---|---|---|---|---|---|")
    groupes = defaultdict(list)
    for r in res:
        groupes[f"{r['tiers']} / {r['dir']}"].append(r)
    groupes["toutes"] = res
    for cle in sorted(groupes):
        g = groupes[cle]
        bon = [r for r in g if r["ok"]]
        mauvais = [r for r in g if not r["ok"]]
        if not bon or not mauvais:
            continue
        pb = 100 * sum(1 for r in bon if r["segment"] < 3) / len(bon)
        pm_ = 100 * sum(1 for r in mauvais if r["segment"] < 3) / len(mauvais)
        print(f"| {cle} | {len(g)} | {100 * len(mauvais) / len(g):.0f} % | {mediane([r['pression'] for r in bon]):.1f} m / {mediane([r['pression'] for r in mauvais]):.1f} m "
              f"| {mediane([r['libre'] for r in bon]):.1f} m / {mediane([r['libre'] for r in mauvais]):.1f} m | {pb:.0f} % / {pm_:.0f} % |")
    inter = [r for r in res if not r["ok"] and "inter_motif" in r]
    print(f"\nPasses au sol perdues touchées par un adversaire : {len(inter)}")
    motifs = defaultdict(int)
    for r in inter:
        motifs[r["inter_motif"]] += 1
    print("Motif de l'adversaire qui touche le ballon (au départ de la passe) :", dict(sorted(motifs.items(), key=lambda kv: -kv[1])))
    print(f"Distance médiane de ce joueur au passeur : {mediane([r['inter_dist_passeur'] for r in inter]):.1f} m ; au segment : {mediane([r['inter_dist_segment'] for r in inter]):.1f} m")
    print("Part des perdues dont l'adversaire était à moins de 3 m du passeur au départ :",
          f"{100 * sum(1 for r in inter if r['inter_dist_passeur'] < 3) / max(len(inter), 1):.0f} %")
    print("Part des perdues dont l'adversaire était à moins de 2 m du segment au départ :",
          f"{100 * sum(1 for r in inter if r['inter_dist_segment'] < 2) / max(len(inter), 1):.0f} %")
    print("Issues :", {k: sum(1 for r in res if r["issue"] == k) for k in sorted({r["issue"] for r in res})})


if __name__ == "__main__":
    if len(sys.argv) < 2:
        print(__doc__)
        sys.exit(1)
    main(sys.argv[1:])
