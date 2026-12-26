#!/usr/bin/env python3
"""Lot 30 (R237 la passe de retrait, R238 le coût d'une perte, R239 le receveur vient au ballon) : compare des dossiers de journaux.

Quatre usages, depuis la racine du dépôt :
  1. des journaux (chaque dossier contient les match-N.journal.jsonl d'une même configuration, graines 1 à 8, fabriqués par
     « ./simu match --graine N --lots <liste> » depuis jeu/ et copiés ailleurs) :
         python3 -I specs/moteur-de-match/calculs/comparer_lot_30.py journaux nom1=dossier1 nom2=dossier2 ...
  2. garder les passes d'un dossier de journaux dans un fichier CSV (une ligne par passe du jeu, hors centres) :
         python3 -I specs/moteur-de-match/calculs/comparer_lot_30.py extraire nom=dossier fichier.csv
     (ajoute les lignes du dossier au fichier, une colonne « configuration » les distingue ; les tirs, buts, penaltys, corners et
     fautes ne sont pas gardés : ils se lisent dans le CSV du balayage, « comparer_lot_29.py csv »)
  3. le fichier d'un balayage (« ./simu balayage --plan lot-30 --graines 1-8 --nom lot-30 ») : par configuration, par équipe et par
     match, tirs, cadrés, buts, penaltys, corners, fautes, passes (centres compris) et part reçue (Wilson 95 %) :
         python3 -I specs/moteur-de-match/calculs/comparer_lot_30.py csv jeu/sorties/balayage/lot-30.csv
  4. les tableaux de passes depuis ce fichier, sans les journaux :
         python3 -I specs/moteur-de-match/calculs/comparer_lot_30.py passes fichier.csv

Pour chaque dossier : par équipe et par match, les passes (hors centres), la précision totale et par direction (le sens d'attaque
est lu dans « debut_de_periode »), les tirs, les buts, les penaltys, les corners, les fautes ; les passes de retrait (moins de
10 m de gain : « arrière » de precision_des_passes_moteur.py) ; les passes interceptées. Les intervalles sont ceux de Wilson à 95 %.
Les repères réels (Wyscout, fiche 10) sont des signaux, jamais des cibles.
"""
import csv
import glob
import sys

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402

REEL = {"avant": (35.7, 75.3), "latérale": (51.5, 88.5), "arrière": (12.8, 96.0)}
REEL_TIERS = {("1 défensif", "arrière"): 96.7, ("1 défensif", "avant"): 74.3, ("1 défensif", "latérale"): 89.4,
              ("2 médian", "arrière"): 96.8, ("2 médian", "avant"): 76.3, ("2 médian", "latérale"): 90.9,
              ("3 offensif", "arrière"): 93.5, ("3 offensif", "avant"): 74.2, ("3 offensif", "latérale"): 82.6}


def compter_evenements(chemins):
    """Tirs, buts, penaltys, corners, fautes : une ligne du journal par événement."""
    c = {"tirs": 0, "buts": 0, "penaltys": 0, "corners": 0, "fautes": 0}
    for chemin in chemins:
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if not ligne.startswith('{"type":"evenement"'):
                    continue
                if '"genre":"tir"' in ligne:
                    c["tirs"] += 1
                elif '"genre":"but"' in ligne:
                    c["buts"] += 1
                elif '"genre":"faute"' in ligne:
                    c["fautes"] += 1
                elif '"genre":"remise_en_jeu"' in ligne:
                    if '"sorte":"penalty"' in ligne:
                        c["penaltys"] += 1
                    elif '"sorte":"corner"' in ligne:
                        c["corners"] += 1
    return c


def pct(k, n):
    return 100.0 * k / n if n else 0.0


def tableaux(nom, passes, n, ev=None):
    total = len(passes)
    ok = sum(1 for p in passes if p["ok"])
    lo, hi = pm.wilson(ok, total)
    eq = 2.0 * n
    interceptees = sum(1 for p in passes if p["issue"] == "interceptee")
    print(f"\n## {nom} ({n} matchs)\n")
    if ev is not None:
        print(f"Par équipe et par match : passes hors centres {total / eq:.0f} ; tirs {ev['tirs'] / eq:.2f} ; buts {ev['buts'] / eq:.2f} ; "
              f"penaltys {ev['penaltys'] / eq:.2f} ; corners {ev['corners'] / eq:.2f} ; fautes {ev['fautes'] / eq:.2f}")
    else:
        print(f"Par équipe et par match : passes hors centres {total / eq:.0f}")
    print(f"Précision totale {pct(ok, total):.1f} % [{lo:.1f} ; {hi:.1f}] (réel 84,7) ; passes interceptées {pct(interceptees, total):.1f} % des passes "
          f"(réel : au moins 5,1 %, `interceptions_wyscout.py`)\n")
    print("| Direction | Passes | Part | (réel) | Précision | Wilson 95 % | (réel) |\n|---|---|---|---|---|---|---|")
    for d in ("avant", "latérale", "arrière"):
        g = [p for p in passes if p["dir"] == d]
        k = sum(1 for p in g if p["ok"])
        a, b = pm.wilson(k, len(g))
        print(f"| {d} | {len(g)} | {pct(len(g), total):.1f} % | {REEL[d][0]} % | {pct(k, len(g)):.1f} % | {a:.1f} à {b:.1f} | {REEL[d][1]} % |")
    print("\n| Tiers, direction | Passes | Précision | Wilson 95 % | (réel) |\n|---|---|---|---|---|")
    for t in ("1 défensif", "2 médian", "3 offensif"):
        for d in ("arrière", "latérale", "avant"):
            g = [p for p in passes if p["tiers"] == t and p["dir"] == d]
            if g:
                k = sum(1 for p in g if p["ok"])
                a, b = pm.wilson(k, len(g))
                print(f"| {t}, {d} | {len(g)} | {pct(k, len(g)):.1f} % | {a:.1f} à {b:.1f} | {REEL_TIERS[(t, d)]} % |")
    print("\n| Tiers de départ | Part des passes | arrière | latérale | avant | (réel : part, arrière, latérale, avant) |\n|---|---|---|---|---|---|")
    for t, reel in (("1 défensif", "30,0 % ; 8,0 % ; 45,4 % ; 46,6 %"), ("2 médian", "50,1 % ; 14,6 % ; 50,2 % ; 35,2 %"), ("3 offensif", "19,9 % ; 15,2 % ; 64,2 % ; 20,5 %")):
        g = [p for p in passes if p["tiers"] == t]
        print(f"| {t} | {pct(len(g), total):.1f} % | " + " | ".join(f"{pct(sum(1 for p in g if p['dir'] == d), len(g)):.1f} %" for d in ("arrière", "latérale", "avant")) + f" | {reel} |")
    print("\n| Longueur (au sol) | Passes | Précision | Wilson 95 % | (réel) |\n|---|---|---|---|---|")
    for lg, reel in (("< 15 m", 86.8), ("15 à 30 m", 90.6), ("> 30 m", 85.1)):
        g = [p for p in passes if p["long"] == lg and p["traj"] == "sol"]
        k = sum(1 for p in g if p["ok"])
        a, b = pm.wilson(k, len(g))
        print(f"| {lg} | {len(g)} | {pct(k, len(g)):.1f} % | {a:.1f} à {b:.1f} | {reel} % |")
    lob = [p for p in passes if p["traj"] == "lobee"]
    print(f"\nPart de passes lobées {pct(len(lob), total):.1f} % (réel 11,1).")


CHAMPS = ["configuration", "graine", "pas", "equipe", "direction", "tiers", "longueur", "trajectoire", "issue", "gain_m", "distance_m"]


def graine_du_chemin(chemin):
    return chemin.rsplit("match-", 1)[1].split(".")[0]


def journaux(args):
    for arg in args:
        nom, dossier = arg.split("=", 1)
        chemins = sorted(glob.glob(dossier + "/match-*.journal.jsonl"))
        passes, n = pm.lire(chemins)
        tableaux(nom, passes, n, compter_evenements(chemins))


def extraire(args):
    nom, dossier = args[0].split("=", 1)
    chemins = sorted(glob.glob(dossier + "/match-*.journal.jsonl"))
    passes, _ = pm.lire(chemins)
    nouveau = True
    try:
        nouveau = open(args[1], encoding="utf-8").read(1) == ""
    except FileNotFoundError:
        pass
    with open(args[1], "a", encoding="utf-8", newline="") as f:
        w = csv.writer(f, delimiter=";")
        if nouveau:
            w.writerow(CHAMPS)
        for p in passes:
            w.writerow([nom, graine_du_chemin(p["chemin"]), p["pas"], p["equipe"], p["dir"], p["tiers"], p["long"], p["traj"], p["issue"], f"{p['gain']:.2f}", f"{p['dist']:.2f}"])


def balayage(chemin):
    lignes = list(csv.DictReader(open(chemin, encoding="utf-8"), delimiter=";"))
    configs = []
    for l in lignes:
        if l["configuration"] not in configs:
            configs.append(l["configuration"])
    print("| Configuration | Matchs | Tirs | Cadrés | Buts | Penaltys | Corners | Fautes | Passes (centres compris) | Reçues |\n|---|---|---|---|---|---|---|---|---|---|")
    for c in configs:
        ls = [l for l in lignes if l["configuration"] == c]
        eq = 2.0 * len(ls)

        def somme(cle):
            return sum(float(l[cle]) for l in ls)

        pr, pa = somme("passes_recues"), somme("passes")
        lo, hi = pm.wilson(pr, pa)
        nom = "plus10 + R237" if "r237-passe-de-retrait" in c else ("plus10, poids de la perte à 2" if "poids_risque" in c else "plus10")
        print("| %s | %d | %.1f | %.2f | %.2f | %.2f | %.2f | %.2f | %.0f | %.1f %% [%.1f ; %.1f] |" % (
            nom, len(ls), somme("tirs") / eq, somme("tirs_cadres") / eq, somme("buts") / eq, somme("penaltys") / eq, somme("corners") / eq,
            somme("fautes") / eq, pa / eq, 100 * pr / pa if pa else 0, lo, hi))
    print("\nRéel (fiches 09 et 10) : tirs 11,5 à 14 ; buts 1,3 ; penaltys 0,15 ; corners ~5 ; passes 429 (centres compris), 83 % reçues.")


def depuis_le_csv(chemin):
    configs, ordre = {}, []
    with open(chemin, encoding="utf-8") as f:
        for r in csv.DictReader(f, delimiter=";"):
            c = r["configuration"]
            if c not in configs:
                configs[c] = ([], set())
                ordre.append(c)
            configs[c][0].append({"dir": r["direction"], "tiers": r["tiers"], "long": r["longueur"], "traj": r["trajectoire"],
                                  "ok": r["issue"] == "recue", "issue": r["issue"]})
            configs[c][1].add(r["graine"])
    for c in ordre:
        tableaux(c, configs[c][0], len(configs[c][1]))


if __name__ == "__main__":
    if len(sys.argv) >= 3 and sys.argv[1] == "journaux":
        journaux(sys.argv[2:])
    elif len(sys.argv) == 4 and sys.argv[1] == "extraire":
        extraire(sys.argv[2:])
    elif len(sys.argv) == 3 and sys.argv[1] == "csv":
        balayage(sys.argv[2])
    elif len(sys.argv) == 3 and sys.argv[1] == "passes":
        depuis_le_csv(sys.argv[2])
    else:
        sys.exit(__doc__)
