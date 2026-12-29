#!/usr/bin/env python3
"""Lot 52 : les minutes à regarder d'un match pour R274 (le porteur libre regarde avant de lâcher le ballon) et R275 (la passe qui ne rapporte rien reste dans le pied), lues dans les notes du porteur
d'un match joué AVEC les deux règles (F + R274 + R275).

Usage, depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/minutes_a_regarder_lot_52.py DECISIONS.jsonl [nombre]

Une décision où une règle a joué : cas « jeu », pas de gardien, l'option jouée est une conduite, l'adversaire le plus proche du porteur est à « avance.distance_libre » (4 m) ou plus, et l'option de la note
la plus haute de la décision est une passe au sol ou lobée (la règle l'a remplacée ; le journal garde seulement le choix final). R274 : la possession est de moins de 5 pas (« regard.duree_min », 0,5 s) ;
R275 sinon, quand le q de cette passe est au plus celui de la conduite jouée. L'heure est « mm:ss.d » (pas / 10) ; le pas est donné pour « ./simu rejouer --a ». Sorties : les « nombre » premières décisions de
chaque règle (10 par défaut), et le compte de chacune dans le match.
"""
import json
import sys


def heure(pas):
    s = pas / 10.0
    return f"{int(s // 60):02d}:{s % 60:04.1f}"


def main(chemin, nombre):
    r274, r275 = [], []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if not ligne.startswith('{"genre":"decision"'):
                continue
            d = json.loads(ligne)
            if d["cas"] != "jeu" or not (d["choix"] or "").startswith("conduite"):
                continue
            adv = d["adv_proche_m"]
            if adv is not None and adv < 4.0:
                continue
            meilleure = max(d["options"], key=lambda o: o["note"])
            if meilleure["option"] not in ("passe_sol", "passe_lobee"):
                continue
            joue = next((o for o in d["options"] if o["option"] == d["choix"]), None)
            if joue is None:
                continue
            if d["possession_pas"] < 5:
                r274.append((d, meilleure, joue))
            elif meilleure.get("q") is not None and joue.get("q") is not None and meilleure["q"] <= joue["q"]:
                r275.append((d, meilleure, joue))
    for titre, lot in (("R274", r274), ("R275", r275)):
        print(f"{titre} : {len(lot)} décisions où la règle a joué (par ce critère)")
        for d, passe, conduite in lot[:nombre]:
            print(f"  {heure(d['pas'])} (pas {d['pas']}) {d['equipe']}{d['numero']} en ({d['position'][0]:.1f} ; {d['position'][1]:.1f}), possession {d['possession_pas']} pas, adversaire à {adv_txt(d)} : "
                  f"jouait {passe['option']} vers {passe['cible']} (note {passe['note']:.4f}, q {passe['q']:.4f}, réussite {passe['p']:.2f}) ; joue {conduite['option']} (note {conduite['note']:.4f}, q {conduite['q']:.4f})")
    return 0


def adv_txt(d):
    return "aucun" if d["adv_proche_m"] is None else f"{d['adv_proche_m']:.1f} m"


if __name__ == "__main__":
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    sys.exit(main(sys.argv[1], int(sys.argv[2]) if len(sys.argv) > 2 else 10))
