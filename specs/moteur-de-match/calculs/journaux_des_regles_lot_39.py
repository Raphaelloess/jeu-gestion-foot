#!/usr/bin/env python3
"""Lot 39 : ce que font les passes dans les journaux d'une configuration (par équipe et par match, aucune cible).

Usage : python3 -I specs/moteur-de-match/calculs/journaux_des_regles_lot_39.py journal1.jsonl [journal2.jsonl ...]

Passes = lignes « passe » (remise « non », avec point visé) ; centres du jeu = lignes « centre » (remise « non »). Issues lues dans le champ « issue ».
Les passes réussies sont celles dont l'issue est « recue » ; on les range par la distance de leur point visé au centre du but attaqué (105 x 68 m) :
moins de 11 m, 11 à 18 m, 18 à 25 m, moins de 25 m en tout (le sens d'attaque est lu dans « debut_de_periode »). Longueur = distance du départ au point visé.
Intervalles de Wilson à 95 % pour les parts. Rien n'est jugé.
Dernière ligne : les tirs du jeu (remise « non » ou absente), rangés par le dernier événement de la même équipe parmi passe, centre, conduite, tir
(dans les 40 événements qui précèdent) : « après une passe », « après un centre », « après une conduite ».
"""
import json
import math
import sys
from collections import Counter

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402


def lire(chemin):
    sens, evs = [], []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"evenement"'):
                e = json.loads(ligne)
                if e["genre"] == "debut_de_periode":
                    sens.append((e["pas"], e["sens"]))
                elif e["genre"] in ("passe", "centre") and e.get("remise") == "non" and e.get("point_vise"):
                    evs.append(e)
    return sens, evs


def main(chemins):
    n = 2 * len(chemins)
    c = Counter()
    for chemin in chemins:
        sens, evs = lire(chemin)
        for e in evs:
            s = sens[0][1][e["equipe"]]
            for p, d in sens:
                if p <= e["pas"]:
                    s = d[e["equipe"]]
            (x0, y0), (x1, y1) = e["position"], e["point_vise"]
            g = e["genre"]
            c[g + "_t"] += 1
            c[g + "_" + e["issue"]] += 1
            if g != "passe":
                continue
            lg = math.hypot(x1 - x0, y1 - y0)
            for nom, bas, haut in (("moins de 11 m", 0, 11), ("11 à 18 m", 11, 18), ("18 à 25 m", 18, 25), ("25 m et plus", 25, 1000)):
                d = math.hypot(x1 - s * 52.5, y1)
                if bas <= d < haut:
                    c["arrive_" + nom + "_t"] += 1
                    if e["issue"] == "recue":
                        c["arrive_" + nom + "_r"] += 1
            if lg < 10.0:
                c["courte_t"] += 1
                if e["issue"] == "recue":
                    c["courte_r"] += 1
    t, r = c["passe_t"], c["passe_recue"]
    lo, hi = pm.wilson(r, t)
    print(f"{len(chemins)} matchs ; passes du jeu {t / n:.2f} par équipe et par match ; reçues {100 * r / t:.1f} % [{lo:.1f} ; {hi:.1f}]")
    for issue in sorted(k[len("passe_"):] for k in c if k.startswith("passe_") and k != "passe_t" and k != "passe_recue"):
        k = c["passe_" + issue]
        lo, hi = pm.wilson(k, t)
        print(f"  issue {issue} : {k / n:.2f} ({100 * k / t:.1f} % [{lo:.1f} ; {hi:.1f}])")
    tc, rc = c["centre_t"], c["centre_recue"]
    if tc:
        lo, hi = pm.wilson(rc, tc)
        print(f"  centres du jeu : {tc / n:.2f} ; reçus {100 * rc / tc:.1f} % [{lo:.1f} ; {hi:.1f}]")
    tcourt, rcourt = c["courte_t"], c["courte_r"]
    print(f"  passes de moins de 10 m : {tcourt / n:.2f} ({100 * tcourt / t:.1f} % des passes), reçues {100 * rcourt / tcourt:.1f} %")
    tout = 0.0
    for nom in ("moins de 11 m", "11 à 18 m", "18 à 25 m", "25 m et plus"):
        tt, rr = c["arrive_" + nom + "_t"], c["arrive_" + nom + "_r"]
        print(f"  arrivent à {nom} du but : tentées {tt / n:.2f}, réussies {rr / n:.2f}")
        if nom != "25 m et plus":
            tout += rr / n
    print(f"  passes réussies qui arrivent à moins de 25 m (hors centres) : {tout:.2f}")
    avant = Counter()
    for chemin in chemins:
        evs = []
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if ligne.startswith('{"type":"evenement"'):
                    evs.append(json.loads(ligne))
        for i, e in enumerate(evs):
            if e["genre"] != "tir" or e.get("remise") not in (None, "non"):
                continue
            avant["tirs"] += 1
            for j in range(i - 1, max(0, i - 40), -1):
                p = evs[j]
                if p["genre"] in ("passe", "centre", "tir", "conduite") and p.get("equipe") == e["equipe"]:
                    avant[p["genre"]] += 1
                    break
    print(f"  tirs du jeu : {avant['tirs']} ; après une passe {avant['passe']}, après un centre {avant['centre']}, après une conduite {avant['conduite']}, après un tir {avant['tir']}")
    return 0


if __name__ == "__main__":
    if len(sys.argv) < 2:
        print(__doc__)
        sys.exit(1)
    sys.exit(main(sys.argv[1:]))
