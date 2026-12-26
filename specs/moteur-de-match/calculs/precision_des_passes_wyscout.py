#!/usr/bin/env python3
"""Précision des passes réelles (Wyscout ouvert 2017-18, figshare 7770599) : par tiers, direction, longueur, zone latérale.

Usage (les données sont non fiables : on ne les exécute jamais, on les lit seulement ; lancer hors du dossier des données) :
    python3 -I specs/moteur-de-match/calculs/precision_des_passes_wyscout.py /tmp/wyscout

Lit events_England/France/Germany/Italy/Spain.json (l'Euro 2016 et la Coupe du monde 2018 sont exclus, comme pour la fiche 09c).

Définitions (elles sont reprises dans recherche/statistiques/10-wyscout-precision-des-passes.md) :
- Passe : événement eventName == "Pass", sauf sous-événement "Cross" (centre) et "Hand pass" (relance du gardien à la main).
  Les coups de pied arrêtés (touches, corners, coups francs, dégagements de but) sont d'autres eventName : exclus d'office.
- Précise : tag 1801 ; imprécise : tag 1802. Une passe sans l'un des deux tags est écartée et comptée à part.
- Positions : 0 à 100, x vers le but attaqué, y sur la largeur. Longueur en mètres : dx * 1,05 et dy * 0,68 (terrain 105 x 68).
- Tiers : selon le x de départ (< 33,3 défensif ; < 66,7 médian ; sinon offensif).
- Direction : gain en x en mètres, > 10 vers l'avant ; de -10 à 10 latérale ; < -10 vers l'arrière.
- Longueur : < 15 m, 15 à 30 m, > 30 m (distance entre départ et arrivée).
- Zone latérale de départ : y de 33,3 à 66,7 axe ; 20-33,3 ou 66,7-80 couloir intérieur ; y < 20 ou > 80 aile.
- Équipe et match : passes par (matchId, teamId), centres compris pour le total (le repère de 429 les contient), précision totale hors centres.
"""
import json
import math
import sys
from collections import defaultdict

PAYS = ["England", "France", "Germany", "Italy", "Spain"]
L, W = 105.0, 68.0


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return (100 * (c - r) / d, 100 * (c + r) / d)


def tiers(x):
    return "1 défensif" if x < 100 / 3 else ("2 médian" if x < 200 / 3 else "3 offensif")


def direction(dxm):
    return "avant (> 10 m)" if dxm > 10 else ("arrière (< -10 m)" if dxm < -10 else "latérale (-10 à 10 m)")


def longueur(d):
    return "< 15 m" if d < 15 else ("15 à 30 m" if d <= 30 else "> 30 m")


def zone(y):
    if y < 20 or y > 80:
        return "aile"
    if y < 100 / 3 or y > 200 / 3:
        return "couloir intérieur"
    return "axe"


def ligne(nom, k, n):
    lo, hi = wilson(k, n)
    return f"| {nom} | {n} | {k} | {100 * k / n:.1f} % | {lo:.1f} à {hi:.1f} |" if n else f"| {nom} | 0 | 0 | - | - |"


def tableau(titre, cles, stats):
    print(f"\n### {titre}\n\n| Classe | Passes | Précises | Précision | Wilson 95 % |\n|---|---|---|---|---|")
    for c in sorted(cles):
        k, n = stats[c]
        print(ligne(c, k, n))


def main(dossier):
    dims = {"tiers": defaultdict(lambda: [0, 0]), "direction": defaultdict(lambda: [0, 0]),
            "longueur": defaultdict(lambda: [0, 0]), "zone": defaultdict(lambda: [0, 0]),
            "tiers x direction": defaultdict(lambda: [0, 0])}
    tot = [0, 0]
    ecartees = {"sans tag 1801/1802": 0, "moins de 2 positions": 0}
    par_equipe_tous = defaultdict(int)  # toutes passes (centres et passes de la main compris)
    par_equipe_sans_centre = defaultdict(lambda: [0, 0])
    centres = [0, 0]
    dist_somme = 0.0
    for pays in PAYS:
        with open(f"{dossier}/events_{pays}.json", encoding="utf-8") as f:
            events = json.load(f)
        for e in events:
            if e.get("eventName") != "Pass":
                continue
            cle = (e["matchId"], e["teamId"])
            par_equipe_tous[cle] += 1
            tags = {t["id"] for t in e.get("tags", [])}
            ok = 1801 in tags
            if not ok and 1802 not in tags:
                ecartees["sans tag 1801/1802"] += 1
                continue
            sous = e.get("subEventName")
            if sous == "Cross":
                centres[0] += ok
                centres[1] += 1
                continue
            if sous == "Hand pass":
                continue
            pos = e.get("positions", [])
            if len(pos) < 2:
                ecartees["moins de 2 positions"] += 1
                continue
            x0, y0, x1, y1 = pos[0]["x"], pos[0]["y"], pos[1]["x"], pos[1]["y"]
            dxm, dym = (x1 - x0) * L / 100, (y1 - y0) * W / 100
            d = math.hypot(dxm, dym)
            valeurs = {"tiers": tiers(x0), "direction": direction(dxm), "longueur": longueur(d), "zone": zone(y0),
                       "tiers x direction": f"{tiers(x0)} / {direction(dxm)}"}
            for nom, v in valeurs.items():
                dims[nom][v][0] += ok
                dims[nom][v][1] += 1
            tot[0] += ok
            tot[1] += 1
            dist_somme += d
            par_equipe_sans_centre[cle][0] += ok
            par_equipe_sans_centre[cle][1] += 1

    print("# Précision des passes réelles (Wyscout ouvert, cinq championnats 2017-18, hors centres et coups de pied arrêtés)")
    print(f"\nPasses retenues : {tot[1]} ; précises : {tot[0]} ({100 * tot[0] / tot[1]:.2f} %, Wilson {wilson(*tot)[0]:.2f} à {wilson(*tot)[1]:.2f}). Écartées : {ecartees}.")
    print(f"Longueur moyenne : {dist_somme / tot[1]:.1f} m. Centres (à part) : {centres[1]}, précis {centres[0]} ({100 * centres[0] / centres[1]:.1f} %).")
    for titre, nom in (("Par tiers du terrain (départ)", "tiers"), ("Par direction", "direction"), ("Par longueur", "longueur"),
                       ("Par zone latérale de départ", "zone"), ("Tiers x direction", "tiers x direction")):
        tableau(titre, dims[nom].keys(), dims[nom])
    n_eq = len(par_equipe_tous)
    print(f"\n### Par équipe et par match ({n_eq} équipes-matchs)\n")
    print(f"- Toutes passes (événements Pass, centres et passes de la main compris) : {sum(par_equipe_tous.values()) / n_eq:.1f} par équipe et par match.")
    print(f"- Passes retenues hors centres : {tot[1] / n_eq:.1f} par équipe et par match.")
    taux = sorted(100 * k / n for k, n in par_equipe_sans_centre.values() if n >= 100)
    if taux:
        q = lambda p: taux[int(p * (len(taux) - 1))]
        print(f"- Précision d'une équipe sur un match (équipes à 100 passes ou plus, {len(taux)} cas) : médiane {q(0.5):.1f} %, "
              f"5e centile {q(0.05):.1f} %, 95e centile {q(0.95):.1f} %.")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "/tmp/wyscout")
