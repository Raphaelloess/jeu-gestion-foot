#!/usr/bin/env python3
"""Lot 31 (R238 le coût d'une perte, R240 le retrait hors du tiers offensif) : le tableau « par direction et par tiers » de plusieurs
configurations, depuis un seul CSV des passes (celui que fabrique « comparer_lot_30.py extraire »), et les comptes de buts, tirs, penaltys,
corners, fautes depuis le CSV du balayage (« ./simu balayage --plan lot-31 --graines 1-8 --nom lot-31 »).

Usage, depuis la racine du dépôt :
  python3 -I specs/moteur-de-match/calculs/comparer_lot_31.py resume qualite/balayage/2026-12-23/lot-31-passes.csv qualite/balayage/2026-12-23/lot-31.csv
Une colonne par configuration (dans l'ordre du CSV des passes) : passes par équipe et par match, précision (Wilson 95 %), part et précision
par direction, part des passes par direction dans le tiers offensif, précision dans le tiers offensif (latérale, avant), tirs, cadrés,
buts, penaltys, corners, fautes. Le sens d'attaque a été lu dans « debut_de_periode » à l'extraction. Les repères réels (Wyscout, fiche 10)
sont des signaux, jamais des cibles.
"""
import csv
import sys

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402


def pct(k, n):
    return 100.0 * k / n if n else 0.0


def lire_passes(chemin):
    configs, ordre = {}, []
    with open(chemin, encoding="utf-8") as f:
        for r in csv.DictReader(f, delimiter=";"):
            c = r["configuration"]
            if c not in configs:
                configs[c] = {"passes": [], "graines": set()}
                ordre.append(c)
            configs[c]["passes"].append({"dir": r["direction"], "tiers": r["tiers"], "ok": r["issue"] == "recue", "issue": r["issue"]})
            configs[c]["graines"].add(r["graine"])
    return configs, ordre


def lire_comptes(chemin):
    """Par nom court de configuration (la même clé que dans le CSV des passes, voir nom_court) : somme des colonnes, nombre de matchs."""
    sommes = {}
    with open(chemin, encoding="utf-8") as f:
        for r in csv.DictReader(f, delimiter=";"):
            nom = nom_court(r["configuration"])
            s = sommes.setdefault(nom, {"matchs": 0})
            s["matchs"] += 1
            for cle in ("tirs", "tirs_cadres", "buts", "penaltys", "corners", "fautes"):
                s[cle] = s.get(cle, 0.0) + float(r[cle])
    return sommes


def nom_court(configuration):
    """Le nom que « extraire » donne à la configuration : « plus11 » (plus10 et R237), « + R238 », « + R240 à la place de R237 »."""
    cles = configuration.replace("+", ",").split(",")
    r237, r238, r240 = "r237-passe-de-retrait" in cles, "r238-cout-d-une-perte" in cles, "r240-retrait-hors-tiers-offensif" in cles
    nom = "plus11" if r237 and not r240 else ("plus10" if not r240 else "plus11 (R240 à la place de R237)")
    return nom + (" + R238" if r238 else "")


def main(chemin_passes, chemin_comptes):
    configs, ordre = lire_passes(chemin_passes)
    comptes = lire_comptes(chemin_comptes)
    noms = ordre
    lignes = {}

    def ajouter(cle, valeur):
        lignes.setdefault(cle, []).append(valeur)

    for c in noms:
        passes, n = configs[c]["passes"], len(configs[c]["graines"])
        eq, total = 2.0 * n, len(configs[c]["passes"])
        ok = sum(1 for p in passes if p["ok"])
        lo, hi = pm.wilson(ok, total)
        ajouter("Passes hors centres", f"{total / eq:.0f}")
        ajouter("Précision totale", f"{pct(ok, total):.1f} % [{lo:.1f} ; {hi:.1f}]")
        for d in ("avant", "latérale", "arrière"):
            g = [p for p in passes if p["dir"] == d]
            k = sum(1 for p in g if p["ok"])
            a, b = pm.wilson(k, len(g))
            ajouter(f"{d} : part, précision", f"{pct(len(g), total):.1f} %, {pct(k, len(g)):.1f} % [{a:.1f} ; {b:.1f}]")
        for t in ("1 défensif", "2 médian", "3 offensif"):
            g = [p for p in passes if p["tiers"] == t]
            ajouter(f"{t} : part des passes ; arrière, latérale, avant",
                    f"{pct(len(g), total):.1f} % ; " + ", ".join(f"{pct(sum(1 for p in g if p['dir'] == d), len(g)):.1f} %" for d in ("arrière", "latérale", "avant")))
        for d in ("latérale", "avant"):
            g = [p for p in passes if p["tiers"] == "3 offensif" and p["dir"] == d]
            k = sum(1 for p in g if p["ok"])
            a, b = pm.wilson(k, len(g))
            ajouter(f"Tiers offensif, {d} : passes, précision", f"{len(g)}, {pct(k, len(g)):.1f} % [{a:.1f} ; {b:.1f}]")
        interceptees = sum(1 for p in passes if p["issue"] == "interceptee")
        ajouter("Interceptées (part des passes)", f"{pct(interceptees, total):.1f} %")
        cp = comptes.get(c)
        for cle, nom in (("tirs", "Tirs"), ("tirs_cadres", "Cadrés"), ("buts", "Buts"), ("penaltys", "Penaltys"), ("corners", "Corners"), ("fautes", "Fautes")):
            ajouter(nom, f"{cp[cle] / (2.0 * cp['matchs']):.2f}" if cp else "?")
    print("| | " + " | ".join(noms) + " | Réel |\n|---|" + "---|" * (len(noms) + 1))
    reel = {"Passes hors centres": "409", "Précision totale": "84,7 %", "avant : part, précision": "35,7 %, 75,3 %", "latérale : part, précision": "51,5 %, 88,5 %",
            "arrière : part, précision": "12,8 %, 96,0 %", "1 défensif : part des passes ; arrière, latérale, avant": "30,0 % ; 8,0 %, 45,4 %, 46,6 %",
            "2 médian : part des passes ; arrière, latérale, avant": "50,1 % ; 14,6 %, 50,2 %, 35,2 %", "3 offensif : part des passes ; arrière, latérale, avant": "19,9 % ; 15,2 %, 64,2 %, 20,5 %",
            "Tiers offensif, latérale : passes, précision": "82,6 %", "Tiers offensif, avant : passes, précision": "74,2 %", "Interceptées (part des passes)": "au moins 5,1 %",
            "Tirs": "11,5 à 14", "Buts": "1,3", "Penaltys": "0,15", "Corners": "~5"}
    for cle, vals in lignes.items():
        print(f"| {cle} | " + " | ".join(vals) + f" | {reel.get(cle, '')} |")


if __name__ == "__main__":
    if len(sys.argv) == 4 and sys.argv[1] == "resume":
        main(sys.argv[2], sys.argv[3])
    else:
        sys.exit(__doc__)
