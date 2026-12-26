#!/usr/bin/env python3
"""Lot 29 (R235 la passe sûre, R236 le choix du lob) : compare la référence et les configurations du lot.

Deux lectures, à lancer depuis la racine du dépôt :
  1. le fichier d'un balayage : « ./simu balayage --plan lot-29 --graines 1-8 --nom lot-29 », puis
       python3 -I specs/moteur-de-match/calculs/comparer_lot_29.py csv jeu/sorties/balayage/lot-29.csv
     -> par configuration, par équipe et par match : tirs, cadrés, buts, penaltys, corners, passes, part reçue (Wilson 95 %).
  2. des journaux rejoués (« ./simu rejouer --graine N --lots <liste> --a 00:10 --sans-ouvrir », le journal copié ailleurs) :
       python3 -I specs/moteur-de-match/calculs/comparer_lot_29.py journaux nom1=dossier1 nom2=dossier2 ...
     -> par dossier (les match-*.journal.jsonl) : passes par équipe et par match, précision par direction et par tiers, part de
        passes par direction, part de passes lobées (par longueur), avec les repères réels de Wyscout
        (precision_des_passes_wyscout.py, passes_hautes_wyscout.py). Le sens d'attaque est lu dans le journal.
Les repères réels sont des signaux, jamais des cibles.
"""
import csv
import glob
import sys
from collections import defaultdict

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402

REEL = {"avant": (35.7, 75.3), "latérale": (51.5, 88.5), "arrière": (12.8, 96.0)}  # part des passes, précision (Wyscout)
REEL_TIERS = {"1 défensif": 83.0, "2 médian": 86.7, "3 offensif": 82.5}


def csv_(chemin):
    lignes = list(csv.DictReader(open(chemin, encoding="utf-8"), delimiter=";"))
    configs = []
    for l in lignes:
        if l["configuration"] not in configs:
            configs.append(l["configuration"])
    print("| Configuration | Matchs | Tirs | Cadrés | Buts | Penaltys | Corners | Passes | Reçues |\n|---|---|---|---|---|---|---|---|---|")
    for c in configs:
        ls = [l for l in lignes if l["configuration"] == c]
        n = len(ls)
        eq = 2.0 * n

        def somme(cle):
            return sum(float(l[cle]) for l in ls)

        pr, pa = somme("passes_recues"), somme("passes")
        lo, hi = pm.wilson(pr, pa)
        nom = "référence" if "r235-passe-sure" not in c and "r236-choix-du-lob" not in c else "+ " + " + ".join(
            x for x in c.split("+") if x in ("r235-passe-sure", "r236-choix-du-lob"))
        print("| %s | %d | %.1f | %.2f | %.2f | %.2f | %.2f | %.0f | %.1f %% [%.1f ; %.1f] |" % (
            nom, n, somme("tirs") / eq, somme("tirs_cadres") / eq, somme("buts") / eq, somme("penaltys") / eq, somme("corners") / eq,
            pa / eq, 100 * pr / pa if pa else 0, lo, hi))
    print("\nRéel (Wyscout, fiche 09) : tirs 11,5 à 14 ; buts 1,3 ; penaltys 0,15 ; corners ~5 ; passes 409 hors centres (429 avec), 84,7 % précises.")


def journaux(args):
    for arg in args:
        nom, dossier = arg.split("=", 1)
        chemins = sorted(glob.glob(dossier + "/match-*.journal.jsonl"))
        passes, n = pm.lire(chemins)
        total = len(passes)
        ok = sum(1 for p in passes if p["ok"])
        lo, hi = pm.wilson(ok, total)
        lob = [p for p in passes if p["traj"] == "lobee"]
        print(f"\n## {nom} ({n} journaux)\n")
        print(f"Passes hors centres par équipe et par match : {total / n / 2:.0f} (réel 409) ; précision {100 * ok / total:.1f} % [{lo:.1f} ; {hi:.1f}] (réel 84,7) ; "
              f"part de passes lobées {100 * len(lob) / total:.1f} % (réel 11,1) ; précision des lobées {100 * sum(1 for p in lob if p['ok']) / max(len(lob), 1):.1f} % (réel 55,9)\n")
        print("| Direction | Part des passes | (réel) | Précision | Wilson 95 % | (réel) | Lobées |\n|---|---|---|---|---|---|---|")
        for d in ("avant", "latérale", "arrière"):
            g = [p for p in passes if p["dir"] == d]
            k = sum(1 for p in g if p["ok"])
            a, b = pm.wilson(k, len(g))
            lg = sum(1 for p in g if p["traj"] == "lobee")
            print(f"| {d} | {100 * len(g) / total:.1f} % | {REEL[d][0]} % | {100 * k / max(len(g), 1):.1f} % | {a:.1f} à {b:.1f} | {REEL[d][1]} % | {100 * lg / max(len(g), 1):.1f} % |")
        print("\n| Tiers x direction | Passes | Précision | Wilson 95 % |\n|---|---|---|---|")
        for t in sorted({p["tiers"] for p in passes}):
            for d in ("avant", "latérale", "arrière"):
                g = [p for p in passes if p["tiers"] == t and p["dir"] == d]
                if g:
                    k = sum(1 for p in g if p["ok"])
                    a, b = pm.wilson(k, len(g))
                    print(f"| {t} / {d} | {len(g)} | {100 * k / len(g):.1f} % | {a:.1f} à {b:.1f} |")
        print("\n| Longueur | Passes | Part lobée | Précision au sol | Précision lobée |\n|---|---|---|---|---|")
        for lg_ in ("< 15 m", "15 à 30 m", "> 30 m"):
            g = [p for p in passes if p["long"] == lg_]
            sol = [p for p in g if p["traj"] == "sol"]
            lb = [p for p in g if p["traj"] == "lobee"]
            print(f"| {lg_} | {len(g)} | {100 * len(lb) / max(len(g), 1):.1f} % | {100 * sum(1 for p in sol if p['ok']) / max(len(sol), 1):.1f} % | "
                  f"{100 * sum(1 for p in lb if p['ok']) / max(len(lb), 1):.1f} % |")
    print("\nRéel : part lobée 1,2 % (< 15 m), 5,4 % (15 à 30 m), 52,0 % (> 30 m) ; précision au sol et autres 86,8 / 90,6 / 85,1 % ; lobée 37,9 / 54,0 / 57,5 %.")


if __name__ == "__main__":
    if len(sys.argv) >= 3 and sys.argv[1] == "csv":
        csv_(sys.argv[2])
    elif len(sys.argv) >= 3 and sys.argv[1] == "journaux":
        journaux(sys.argv[2:])
    else:
        print(__doc__)
        sys.exit(1)
