#!/usr/bin/env python3
"""Lot 41 : les comptes des journaux d'un jeu de matchs (graines 1 à 4), par équipe et par match, pour comparer des configurations.

Usage : python3 -I specs/moteur-de-match/calculs/mesure_des_journaux_lot_41.py match-1.journal.jsonl [match-2.journal.jsonl ...]

Passes du jeu = lignes « passe » du journal, remise « non » (ni centres, ni coups de pied arrêtés). Donne : passes, issue « recue » (précision, Wilson 95 %), « interceptee »,
« contree », « hors_jeu », « sortie » ; passes par tiers de départ (moins de 35 m de son but, 35 à 70 m, plus de 70 m) ; centres du jeu (remise « non ») et leurs issues ;
corners (centres de remise « corner ») ; tirs, buts, penaltys. Le tiers se lit avec le sens d'attaque de « debut_de_periode ». Rien n'est jugé.
"""
import json
import sys
from collections import Counter

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402


def lire(chemins):
    c = Counter()
    for chemin in chemins:
        sens = {}
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if not ligne.startswith('{"type":"evenement"'):
                    continue
                e = json.loads(ligne)
                g = e["genre"]
                if g == "debut_de_periode":
                    sens[e["pas"]] = e["sens"]
                elif g == "passe" and e.get("remise") == "non":
                    s = None
                    for p in sorted(sens):
                        if p <= e["pas"]:
                            s = sens[p][e["equipe"]]
                    u = 52.5 + s * e["position"][0]
                    k = 0 if u < 35.0 else (1 if u < 70.0 else 2)
                    c["passes"] += 1
                    c[("tiers", k)] += 1
                    c[("issue", e["issue"])] += 1
                    c[("tiers_ok", k)] += e["issue"] == "recue"
                elif g == "centre":
                    c["centres_corner" if e.get("remise") == "corner" else "centres"] += 1
                    if e.get("remise") != "corner":
                        c[("centre_issue", e["issue"])] += 1
                elif g == "tir":
                    c["tirs"] += 1
                elif g == "but":
                    c["buts"] += 1
                elif g == "faute":
                    c["fautes"] += 1
    return c


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 1
    chemins = sys.argv[1:]
    n = 2 * len(chemins)
    c = lire(chemins)
    lo, hi = pm.wilson(c[("issue", "recue")], c["passes"])
    print(f"{len(chemins)} matchs ; par équipe et par match : passes {c['passes'] / n:.1f} ; reçues {100 * c[('issue', 'recue')] / c['passes']:.1f} % [{lo:.1f} ; {hi:.1f}] ; "
          f"interceptées {c[('issue', 'interceptee')] / n:.1f} ({100 * c[('issue', 'interceptee')] / c['passes']:.1f} %) ; contrées {c[('issue', 'contree')] / n:.1f} ; hors-jeu {c[('issue', 'hors_jeu')] / n:.2f}")
    total = sum(c[("tiers", k)] for k in range(3))
    for k, nom in enumerate(["tiers défensif", "tiers médian", "tiers offensif"]):
        print(f"  {nom} : {c[('tiers', k)] / n:.1f} ({100 * c[('tiers', k)] / total:.1f} % des passes), précises {100 * c[('tiers_ok', k)] / max(1, c[('tiers', k)]):.1f} %")
    cen = c["centres"]
    print(f"  centres du jeu {cen / n:.2f} ; reçus {c[('centre_issue', 'recue')] / n:.2f} ; interceptés {c[('centre_issue', 'interceptee')] / n:.2f} ; contrés {c[('centre_issue', 'contree')] / n:.2f} ; corners {c['centres_corner'] / n:.2f}")
    print(f"  tirs {c['tirs'] / n:.2f} ; buts {c['buts'] / n:.2f} ; fautes {c['fautes'] / n:.2f}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
