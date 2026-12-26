#!/usr/bin/env python3
"""Précision des passes du moteur, lue dans des journaux (lot 29), à comparer à precision_des_passes_wyscout.py.

Usage : python3 -I specs/moteur-de-match/calculs/precision_des_passes_moteur.py journal1.jsonl [journal2.jsonl ...]

Définitions (les mêmes que celles du programme réel) :
- Passe : ligne « passe » du journal, remise « non » (jeu en cours : ni coup d'envoi, ni coup franc, ni touche) ; les centres
  sont une autre ligne (« centre »), donc exclus. « Reçue » = précise ; « interceptée », « contrée », « hors-jeu », « sortie » = ratée.
- Sens d'attaque : lu dans les lignes « debut_de_periode » du journal (champ « sens » : +1 vers +x, -1 vers -x). Attention : la
  première période ne finit pas à un pas fixe (pas 18717 pour la graine 3) : ne jamais supposer un pas de mi-temps.
- Direction : gain vers le but attaqué, entre le départ et le point visé : > 10 m avant, de -10 à 10 m latérale, < -10 m arrière.
- Tiers : selon le départ, vu de l'équipe qui passe. Longueur : distance départ - point visé.
- Les intervalles sont ceux de Wilson à 95 %.
"""
import json
import math
import sys
from collections import defaultdict

DEMI_LONGUEUR = 52.5


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return (100 * (c - r) / d, 100 * (c + r) / d)


def direction(gain):
    return "avant" if gain > 10 else ("arrière" if gain < -10 else "latérale")


def tiers(u):
    # u : abscisse vue de l'équipe qui passe, de -52,5 (son but) à +52,5 (le but attaqué)
    return "1 défensif" if u < -DEMI_LONGUEUR / 3 * 1.0 else ("3 offensif" if u > DEMI_LONGUEUR / 3 * 1.0 else "2 médian")


def longueur(d):
    return "< 15 m" if d < 15 else ("15 à 30 m" if d <= 30 else "> 30 m")


def lire(chemins):
    """Rend la liste des passes : dictionnaires (dir, tiers, long, traj, ok, issue, joueur, equipe, pas, gain, dist, interceptant)."""
    passes = []
    matchs = 0
    for chemin in chemins:
        matchs += 1
        sens_des_equipes = {"A": 1.0, "B": -1.0}
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if not ligne.startswith('{"type":"evenement"'):
                    continue
                if '"genre":"debut_de_periode"' in ligne:
                    sens_des_equipes = {k: float(v) for k, v in json.loads(ligne)["sens"].items()}
                    continue
                if '"genre":"passe"' not in ligne:
                    continue
                d = json.loads(ligne)
                if d.get("remise") != "non":
                    continue
                sens = sens_des_equipes[d["equipe"]]
                x0, y0 = d["position"]
                x1, y1 = d["point_vise"]
                gain = (x1 - x0) * sens
                dist = math.hypot(x1 - x0, y1 - y0)
                passes.append({
                    "dir": direction(gain), "tiers": tiers(x0 * sens), "long": longueur(dist), "traj": d["trajectoire"],
                    "ok": d["issue"] == "recue", "issue": d["issue"], "joueur": d["joueur"], "equipe": d["equipe"],
                    "pas": d["pas"], "gain": gain, "dist": dist, "touche": d.get("touche_par"), "chemin": chemin,
                })
    return passes, matchs


def ligne(nom, lot):
    n = len(lot)
    k = sum(1 for p in lot if p["ok"])
    if n == 0:
        return f"| {nom} | 0 | - | - |"
    lo, hi = wilson(k, n)
    return f"| {nom} | {n} | {100 * k / n:.1f} % | {lo:.1f} à {hi:.1f} |"


def tableau(titre, passes, cle):
    print(f"\n### {titre}\n\n| Classe | Passes | Précision | Wilson 95 % |\n|---|---|---|---|")
    groupes = defaultdict(list)
    for p in passes:
        groupes[cle(p)].append(p)
    for c in sorted(groupes):
        print(ligne(c, groupes[c]))


def main(chemins):
    passes, matchs = lire(chemins)
    print(f"{matchs} journaux, {len(passes)} passes du jeu (hors centres), {len(passes) / matchs / 2:.0f} par équipe et par match")
    print(ligne("tout", passes))
    lobees = [p for p in passes if p["traj"] == "lobee"]
    print(f"Part de passes lobées : {100 * len(lobees) / len(passes):.1f} %")
    tableau("Direction", passes, lambda p: p["dir"])
    tableau("Direction x trajectoire", passes, lambda p: f"{p['dir']} / {p['traj']}")
    tableau("Tiers x direction", passes, lambda p: f"{p['tiers']} / {p['dir']}")
    tableau("Longueur", passes, lambda p: p["long"])
    tableau("Longueur x trajectoire", passes, lambda p: f"{p['long']} / {p['traj']}")
    print("\n### Part de passes lobées par direction\n\n| Direction | Passes | Lobées | Part |\n|---|---|---|---|")
    for dr in ("avant", "latérale", "arrière"):
        lot = [p for p in passes if p["dir"] == dr]
        lob = sum(1 for p in lot if p["traj"] == "lobee")
        print(f"| {dr} | {len(lot)} | {lob} | {100 * lob / max(len(lot), 1):.1f} % |")
    print("\n### Issues des passes au sol latérales et arrière\n")
    comptes = defaultdict(int)
    for p in passes:
        if p["traj"] == "sol" and p["dir"] != "avant":
            comptes[p["issue"]] += 1
    for k, v in sorted(comptes.items()):
        print(f"- {k} : {v}")


if __name__ == "__main__":
    if len(sys.argv) < 2:
        print(__doc__)
        sys.exit(1)
    main(sys.argv[1:])
