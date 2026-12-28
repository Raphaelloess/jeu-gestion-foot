#!/usr/bin/env python3
"""Lot 49 : les minutes à regarder d'un match pour R270 (la relance ne s'éternise pas), lues dans les notes du porteur d'un match joué AVEC R270 (graine N, base + r270).

Usage, depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/minutes_a_regarder_lot_49.py JOURNAL_R270.jsonl DECISIONS_R270.jsonl [JOURNAL_BASE.jsonl DECISIONS_BASE.jsonl]

Sorties (l'heure est « mm:ss.d », pas / 10 ; le pas est donné pour « ./simu rejouer » et la visionneuse) :
  1. les décisions où R270 a joué : cas « jeu », porteur à 35 m (relance.tiers_jusqu_a × 105 m) ou moins de sa ligne de but, au moins 55 pas de possession (relance.duree_max, 5,5 s), la note la plus haute
     est une conduite ou la temporisation, et le choix est une passe au sol ; avec la passe, son receveur et la distance de son adversaire le plus proche (champ « adv_receveur_m ») ;
  2. avec le match de base : les mêmes porteurs, dans la base, à ces pas (ce que le porteur faisait sans la règle : le choix de la base à la première décision de ce porteur au pas voisin) ;
  3. le premier pas où les deux matchs diffèrent (premier événement du journal qui n'est pas identique).
Les bornes sont celles de donnees/reglages/agents.json (relance.duree_max, relance.receveur_franc) et de R254 (relance.tiers_jusqu_a).
"""
import json
import sys

LONGUEUR, TIERS, DUREE_PAS = 105.0, 1.0 / 3.0, 55


def heure(pas):
    s = pas / 10.0
    return f"{int(s // 60):02d}:{s % 60:04.1f} (pas {pas})"


def sens_du(journal):
    sens = []
    with open(journal, encoding="utf-8") as f:
        for ligne in f:
            if '"genre":"debut_de_periode"' in ligne:
                e = json.loads(ligne)
                sens.append((e["pas"], e["sens"]))
    return sens


def sens_a(sens, pas, equipe):
    s = sens[0][1]
    for p, d in sens:
        if p <= pas:
            s = d
    return s[equipe]


def cas_de_r270(journal, decisions):
    sens = sens_du(journal)
    trouves = []
    with open(decisions, encoding="utf-8") as f:
        for ligne in f:
            if not ligne.startswith('{"genre":"decision"'):
                continue
            d = json.loads(ligne)
            if d["cas"] != "jeu" or d["choix"] != "passe_sol" or d["possession_pas"] < DUREE_PAS:
                continue
            s = sens_a(sens, d["pas"], d["equipe"])
            u = d["position"][0] * s + LONGUEUR / 2.0
            if u > TIERS * LONGUEUR:
                continue
            haute = max(d["options"], key=lambda o: o["note"])
            if not (haute["option"].startswith("conduite") or haute["option"] == "temporisation"):
                continue
            choisie = [o for o in d["options"] if o["option"] == "passe_sol" and o.get("cible") == d["choix_cible"]][0]
            trouves.append((d, u, haute["option"], choisie))
    return trouves


def premier_ecart(a, b):
    with open(a, encoding="utf-8") as fa, open(b, encoding="utf-8") as fb:
        for la, lb in zip(fa, fb):
            if la.startswith('{"type":"evenement"') and la != lb:
                return json.loads(la)["pas"], json.loads(lb)["pas"]
    return None


def main():
    if len(sys.argv) not in (3, 5):
        print(__doc__)
        return 1
    cas = cas_de_r270(sys.argv[1], sys.argv[2])
    print(f"1. R270 a joué dans {len(cas)} décisions (la note la plus haute est une conduite ou l'attente, le choix est une passe au sol, tiers défensif, au moins {DUREE_PAS} pas de possession)")
    for d, u, haute, choisie in cas[:12]:
        print(f"   {heure(d['pas'])} : {d['equipe']}{d['numero']} à {u:.1f} m de son but, possession {d['possession_pas'] / 10:.1f} s, aurait joué {haute}, joue la passe vers {d['choix_cible']} "
              f"(réussite estimée {choisie['p']:.2f}, adversaire du receveur à {choisie['adv_receveur_m']:.1f} m, longueur {choisie['longueur_m']:.1f} m)")
    if len(sys.argv) == 5:
        e = premier_ecart(sys.argv[1], sys.argv[3])
        print(f"3. Premier pas où les journaux de la base et de R270 diffèrent : {e}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
