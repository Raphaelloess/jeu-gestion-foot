#!/usr/bin/env python3
"""Lot 40 : les passes risquées choisies par le porteur, et ce qu'elles deviennent (journal + notes du porteur, par équipe et par match).

Usage : python3 -I specs/moteur-de-match/calculs/risque_des_passes_lot_40.py match-1 [match-2 ...]
        (chaque argument est le chemin du match SANS suffixe : « .journal.jsonl » et « .decisions.jsonl » sont lus à côté)

On rattache chaque passe du jeu (ligne « passe » du journal, remise « non ») à la décision du même pas et du même joueur (le « pas » des notes du porteur est celui
des événements du journal). Une passe est :
  - « au sol, fermeture f » : l'option choisie est « passe_sol », f est la fermeture de R37 que le porteur a lue (R249 comprise quand elle est allumée) ;
    « ligne coupée » : f >= 0,5 (le seuil « risque.fermeture_min ») ;
  - « lobée avec adversaire à 3 m ou moins du passeur » : l'option choisie est « passe_lobee » et l'adversaire le plus proche du passeur (champ « adv_proche_m », gardien
    compris) est à 3 m ou moins : une approximation de l'écran de R250 (la photo exacte n'est pas dans les notes).
« Reçue » : l'issue du journal est « recue ». Intervalle de Wilson à 95 %. Aucune cible, aucun jugement.
"""
import json
import sys
from collections import Counter

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402


def lire_passes(chemin):
    passes = {}
    centres = 0
    with open(chemin + ".journal.jsonl", encoding="utf-8") as f:
        for ligne in f:
            if not ligne.startswith('{"type":"evenement"'):
                continue
            e = json.loads(ligne)
            if e["genre"] == "passe" and e.get("remise") == "non" and e.get("point_vise"):
                passes[(e["pas"], e["equipe"], e["joueur"])] = e
            elif e["genre"] == "centre" and e.get("remise") == "non":
                centres += 1
    return passes, centres


def main(chemins):
    c = Counter()
    n = 2 * len(chemins)
    for chemin in chemins:
        passes, centres = lire_passes(chemin)
        c["centres"] += centres
        with open(chemin + ".decisions.jsonl", encoding="utf-8") as f:
            for ligne in f:
                d = json.loads(ligne)
                if d.get("genre") != "decision":
                    continue
                cle = (d["pas"], d["equipe"], d["numero"])
                if cle not in passes:
                    continue
                e = passes[cle]
                ok = e["issue"] == "recue"
                c["passes"] += 1
                c["passes_ok"] += ok
                if d["choix"] == "passe_sol":
                    cible = [o for o in d["options"] if o["option"] == "passe_sol" and o["cible"] == d["choix_cible"]]
                    if not cible:
                        continue
                    f_ = cible[0]["fermeture"]
                    classe = "sol_coupee" if f_ >= 0.5 else ("sol_f_0_a_0,5" if f_ > 0.0 else "sol_f_0")
                    c[classe] += 1
                    c[classe + "_ok"] += ok
                    if f_ >= 0.5:
                        c["sol_coupee_longueur_%s" % ("<10m" if cible[0]["longueur_m"] < 10 else (">=10m <20m" if cible[0]["longueur_m"] < 20 else ">=20m"))] += 1
                elif d["choix"] == "passe_lobee":
                    c["lobee"] += 1
                    c["lobee_ok"] += ok
                    if d.get("adv_proche_m") is not None and d["adv_proche_m"] <= 3.0:
                        c["lobee_ecran"] += 1
                        c["lobee_ecran_ok"] += ok
    print(f"{len(chemins)} matchs ; par équipe et par match")
    print(f"  passes du jeu : {c['passes'] / n:.2f} ; reçues {100 * c['passes_ok'] / c['passes']:.1f} % [{pm.wilson(c['passes_ok'], c['passes'])[0]:.1f} ; {pm.wilson(c['passes_ok'], c['passes'])[1]:.1f}] ; centres du jeu {c['centres'] / n:.2f}")
    for nom, k in (("au sol, ligne coupée (f >= 0,5)", "sol_coupee"), ("au sol, f entre 0 et 0,5", "sol_f_0_a_0,5"), ("au sol, ligne ouverte (f = 0)", "sol_f_0"),
                   ("lobées", "lobee"), ("lobées avec adversaire à 3 m ou moins du passeur", "lobee_ecran")):
        t, r = c[k], c[k + "_ok"]
        if t:
            lo, hi = pm.wilson(r, t)
            print(f"  {nom} : {t / n:.2f} ({t} passes), reçues {100 * r / t:.1f} % [{lo:.1f} ; {hi:.1f}]")
        else:
            print(f"  {nom} : 0")
    for k in sorted(k for k in c if k.startswith("sol_coupee_longueur")):
        print(f"  ligne coupée, {k[len('sol_coupee_longueur_'):]} : {c[k] / n:.2f} par équipe et par match ({c[k]})")


if __name__ == "__main__":
    main(sys.argv[1:])
