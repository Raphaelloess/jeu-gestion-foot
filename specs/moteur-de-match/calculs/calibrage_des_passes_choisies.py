#!/usr/bin/env python3
"""La réussite que le passeur attend (« p » des notes du porteur) contre la réussite réelle de la passe choisie (lot 29, diagnostic).

Usage : python3 -I specs/moteur-de-match/calculs/calibrage_des_passes_choisies.py N [N ...]
  lit sorties/matchs/match-N.journal.jsonl et match-N.decisions.jsonl (depuis le dossier jeu/ ; le fichier de notes s'écrit avec
  ./simu match --graine N --lots <liste> --notes-du-porteur : le même match que le journal).

Rend, pour les passes choisies du jeu (remise « non »), la part de réussite attendue et obtenue, par trajectoire, par tranche de p,
par direction (sens lu dans « debut_de_periode »).
"""
import json
import sys
from collections import defaultdict

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402


def main(graines):
    lignes = []
    for g in graines:
        base = f"sorties/matchs/match-{g}"
        passes = {}
        sens = {"A": 1.0, "B": -1.0}
        with open(base + ".journal.jsonl", encoding="utf-8") as f:
            for ligne in f:
                if not ligne.startswith('{"type":"evenement"'):
                    continue
                if '"genre":"debut_de_periode"' in ligne:
                    sens = {k: float(v) for k, v in json.loads(ligne)["sens"].items()}
                elif '"genre":"passe"' in ligne:
                    d = json.loads(ligne)
                    d["_sens"] = sens[d["equipe"]]
                    passes[(d["pas"], d["equipe"], d["joueur"])] = d
        with open(base + ".decisions.jsonl", encoding="utf-8") as f:
            for ligne in f:
                if not ligne.startswith('{"genre":"decision"'):
                    continue
                dec = json.loads(ligne)
                if dec["choix"] not in ("passe_sol", "passe_lobee"):
                    continue
                p = passes.get((dec["pas"], dec["equipe"], dec["numero"]))
                if p is None or p.get("remise") != "non":
                    continue
                opt = next((o for o in dec["options"] if o["option"] == dec["choix"] and o["cible"] == dec["choix_cible"]), None)
                if opt is None:
                    continue
                x0, _ = p["position"]
                x1, _ = p["point_vise"]
                lignes.append({"traj": dec["choix"], "p": opt["p"], "ok": p["issue"] == "recue", "dir": pm.direction((x1 - x0) * p["_sens"]),
                               "long": opt["longueur_m"], "fermeture": opt.get("fermeture"), "pression": dec["pression"]})
    print(f"{len(lignes)} passes choisies jointes à leur décision\n")

    def resume(titre, cle):
        print(f"### {titre}\n\n| Classe | Passes | p attendue moyenne | Réussite réelle | Wilson 95 % |\n|---|---|---|---|---|")
        groupes = defaultdict(list)
        for r in lignes:
            groupes[cle(r)].append(r)
        for c in sorted(groupes):
            g = groupes[c]
            k = sum(1 for r in g if r["ok"])
            lo, hi = pm.wilson(k, len(g))
            print(f"| {c} | {len(g)} | {100 * sum(r['p'] for r in g) / len(g):.1f} % | {100 * k / len(g):.1f} % | {lo:.1f} à {hi:.1f} |")
        print()

    resume("Par trajectoire", lambda r: r["traj"])
    resume("Par trajectoire et direction", lambda r: f"{r['traj']} / {r['dir']}")
    resume("Passes au sol par tranche de p attendue", lambda r: ("a) p < 0,5" if r["p"] < 0.5 else "b) 0,5 à 0,7" if r["p"] < 0.7 else "c) 0,7 à 0,85" if r["p"] < 0.85 else "d) 0,85 et plus") if r["traj"] == "passe_sol" else "(lobées)")
    resume("Lobées par tranche de p attendue", lambda r: ("a) p < 0,5" if r["p"] < 0.5 else "b) 0,5 à 0,7" if r["p"] < 0.7 else "c) 0,7 et plus") if r["traj"] == "passe_lobee" else "(sol)")
    resume("Par pression sur le passeur (R35)", lambda r: "a) nulle" if r["pression"] == 0 else "b) jusqu'à 0,3" if r["pression"] <= 0.3 else "c) plus de 0,3")


if __name__ == "__main__":
    main([int(a) for a in sys.argv[1:]])
