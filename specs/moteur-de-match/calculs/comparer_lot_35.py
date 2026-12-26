#!/usr/bin/env python3
"""Lot 35 (R244 la passe sûre devant sans attendre, R245 le tir sans attendre) : les passes de plusieurs configurations, graines 1 à 8 et 9 à 16 réunies.

Usage, depuis la racine du dépôt :
  python3 -I specs/moteur-de-match/calculs/comparer_lot_35.py qualite/balayage/2026-12-23/lot-35-passes.csv
Le fichier est celui que fabrique « comparer_lot_30.py extraire "<nom> 1-8=<dossier>" lot-35-passes.csv » (une ligne par passe du jeu, hors centres ;
le sens d'attaque est lu dans « debut_de_periode » à l'extraction). Les configurations dont le nom ne diffère que par le suffixe « 1-8 » ou « 9-16 »
sont réunies. Donne, par configuration réunie : les passes par équipe et par match, la précision totale, la part et la précision de chaque direction,
la part des passes de chaque tiers de départ vers l'avant, et, dans le tiers offensif, le nombre, la part et la précision (Wilson 95 %) des passes vers
l'avant. Les repères réels (Wyscout, fiche 10) sont des signaux, jamais des cibles.
"""
import csv
import sys
from collections import OrderedDict

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402

REEL_TIERS_OFFENSIF = {"avant": 20.5, "latérale": 64.2, "arrière": 15.2}
REEL_PRECISION = {"avant": 75.3, "latérale": 88.5, "arrière": 96.0}


def fmt(k, n):
    lo, hi = pm.wilson(k, n)
    return f"{100.0 * k / n:.1f} % [{lo:.1f} ; {hi:.1f}] ({k}/{n})" if n else "-"


def main(chemin):
    configs = OrderedDict()
    graines = {}
    with open(chemin, encoding="utf-8") as f:
        for r in csv.DictReader(f, delimiter=";"):
            nom = r["configuration"].rsplit(" ", 1)[0]
            configs.setdefault(nom, []).append(r)
            graines.setdefault(nom, set()).add((r["configuration"], r["graine"]))
    noms = list(configs)
    print("| | " + " | ".join(noms) + " | Réel |\n|---|" + "---|" * (len(noms) + 1))
    colonnes = []
    for nom in noms:
        ps = configs[nom]
        c = OrderedDict()
        matchs = len(graines[nom])
        c["Passes hors centres, par équipe et par match"] = f"{len(ps) / (2.0 * matchs):.0f}"
        c["Précision totale"] = fmt(sum(1 for p in ps if p["issue"] == "recue"), len(ps))
        for d in ("avant", "latérale", "arrière"):
            sel = [p for p in ps if p["direction"] == d]
            c[f"{d} : part, précision"] = f"{100.0 * len(sel) / len(ps):.1f} %, " + fmt(sum(1 for p in sel if p["issue"] == "recue"), len(sel))
        for t, nt in (("1 défensif", "tiers défensif"), ("2 médian", "tiers médian"), ("3 offensif", "tiers offensif")):
            sel = [p for p in ps if p["tiers"] == t]
            c[f"Part des passes jouées depuis le {nt}"] = f"{100.0 * len(sel) / len(ps):.1f} %"
        off = [p for p in ps if p["tiers"] == "3 offensif"]
        for d in ("arrière", "latérale", "avant"):
            sel = [p for p in off if p["direction"] == d]
            c[f"Tiers offensif, {d} : part"] = f"{100.0 * len(sel) / len(off):.1f} % ({len(sel)}/{len(off)})"
        for d in ("latérale", "avant"):
            sel = [p for p in off if p["direction"] == d]
            c[f"Tiers offensif, {d} : précision"] = fmt(sum(1 for p in sel if p["issue"] == "recue"), len(sel))
        c["Interceptées (part des passes)"] = f"{100.0 * sum(1 for p in ps if p['issue'] == 'interceptee') / len(ps):.1f} %"
        colonnes.append(c)
    reel = {
        "Précision totale": "84,7 %",
        "avant : part, précision": "35,7 %, 75,3 %", "latérale : part, précision": "51,5 %, 88,5 %", "arrière : part, précision": "12,8 %, 96,0 %",
        "Part des passes jouées depuis le tiers défensif": "30 %", "Part des passes jouées depuis le tiers médian": "50 %", "Part des passes jouées depuis le tiers offensif": "20 %",
        "Tiers offensif, arrière : part": "15,2 %", "Tiers offensif, latérale : part": "64,2 %", "Tiers offensif, avant : part": "20,5 %",
        "Tiers offensif, latérale : précision": "82,6 %", "Tiers offensif, avant : précision": "74,2 %", "Interceptées (part des passes)": "au moins 5,1 %",
        "Passes hors centres, par équipe et par match": "409",
    }
    for cle in colonnes[0]:
        print(f"| {cle} | " + " | ".join(c[cle] for c in colonnes) + f" | {reel.get(cle, '')} |")


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    main(sys.argv[1])
