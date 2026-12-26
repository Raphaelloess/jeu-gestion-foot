#!/usr/bin/env python3
"""Lot 36 (R246, le défenseur ne touche pas à coup sûr la passe au sol qui file) : les passes de deux configurations, graines 1 à 16.

Usage, depuis la racine du dépôt :
  python3 -I specs/moteur-de-match/calculs/comparer_lot_36.py qualite/balayage/2026-12-23/lot-36-passes.csv
Le fichier est celui que fabrique « comparer_lot_30.py extraire plus15=<dossier> lot-36-passes.csv » puis « ... extraire plus15+r246=<dossier> ... »
(une ligne par passe du jeu, hors centres, hors remises ; le sens d'attaque est lu dans « debut_de_periode » à l'extraction ; les dossiers contiennent
les match-N.journal.jsonl des graines 1 à 16). Donne, par configuration : les passes par équipe et par match, la précision, la part des passes
interceptées (toutes, puis au sol seules, puis par direction, par tiers de départ, par longueur), avec les intervalles de Wilson à 95 %. Aucun repère
n'est une cible : réel = Wyscout (interceptions_wyscout.py : au moins 5,1 % des passes, précision 84,7 %).
"""
import csv
import sys
from collections import OrderedDict

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402


def fmt(k, n):
    lo, hi = pm.wilson(k, n)
    return f"{100.0 * k / n:.1f} % [{lo:.1f} ; {hi:.1f}] ({k}/{n})" if n else "-"


def main(chemin):
    configs = OrderedDict()
    with open(chemin, encoding="utf-8") as f:
        for r in csv.DictReader(f, delimiter=";"):
            configs.setdefault(r["configuration"], []).append(r)
    noms = list(configs)
    for nom in noms:
        ps = configs[nom]
        graines = len({r["graine"] for r in ps})
        print(f"\n## {nom} ({graines} graines, {len(ps)} passes hors centres, {len(ps) / (2.0 * graines):.0f} par équipe et par match)\n")
        print(f"- précision : {fmt(sum(1 for r in ps if r['issue'] == 'recue'), len(ps))}")
        print(f"- interceptées : {fmt(sum(1 for r in ps if r['issue'] == 'interceptee'), len(ps))} ; contrées : {fmt(sum(1 for r in ps if r['issue'] == 'contree'), len(ps))}")
        sol = [r for r in ps if r["trajectoire"] == "sol"]
        lob = [r for r in ps if r["trajectoire"] == "lobee"]
        print(f"- au sol ({len(sol)}) : précision {fmt(sum(1 for r in sol if r['issue'] == 'recue'), len(sol))} ; interceptées {fmt(sum(1 for r in sol if r['issue'] == 'interceptee'), len(sol))}")
        print(f"- lobées ({len(lob)}) : précision {fmt(sum(1 for r in lob if r['issue'] == 'recue'), len(lob))} ; interceptées {fmt(sum(1 for r in lob if r['issue'] == 'interceptee'), len(lob))}")
        print("\n| Direction | Part | Précision | Interceptées |\n|---|---|---|---|")
        for d in ("avant", "latérale", "arrière"):
            g = [r for r in ps if r["direction"] == d]
            print(f"| {d} | {100.0 * len(g) / len(ps):.1f} % | {fmt(sum(1 for r in g if r['issue'] == 'recue'), len(g))} | {fmt(sum(1 for r in g if r['issue'] == 'interceptee'), len(g))} |")
        print("\n| Tiers de départ | Part | Précision | Interceptées |\n|---|---|---|---|")
        for t in ("1 défensif", "2 médian", "3 offensif"):
            g = [r for r in ps if r["tiers"] == t]
            print(f"| {t} | {100.0 * len(g) / len(ps):.1f} % | {fmt(sum(1 for r in g if r['issue'] == 'recue'), len(g))} | {fmt(sum(1 for r in g if r['issue'] == 'interceptee'), len(g))} |")
        g3 = [r for r in ps if r["tiers"] == "3 offensif"]
        av = [r for r in g3 if r["direction"] == "avant"]
        print(f"\n- tiers offensif, passes vers l'avant : {len(av)} ({100.0 * len(av) / len(g3):.1f} % des passes du tiers, réel 20,5 %), précision {fmt(sum(1 for r in av if r['issue'] == 'recue'), len(av))} (réel 74,2 %)")
        print("\n| Longueur | Passes | Précision | Interceptées |\n|---|---|---|---|")
        for lg in ("< 15 m", "15 à 30 m", "> 30 m"):
            g = [r for r in ps if r["longueur"] == lg and r["trajectoire"] == "sol"]
            print(f"| {lg} (au sol) | {len(g)} | {fmt(sum(1 for r in g if r['issue'] == 'recue'), len(g))} | {fmt(sum(1 for r in g if r['issue'] == 'interceptee'), len(g))} |")


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    main(sys.argv[1])
