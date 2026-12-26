#!/usr/bin/env python3
"""Lot 37 : les tableaux du diagnostic des tirs en trop, depuis les deux CSV de `tirs_en_trop_lot_37.py extraire` (aucune cible).

Usage : python3 -I specs/moteur-de-match/calculs/tableaux_des_tirs_en_trop_lot_37.py tirs-plus15.csv passes-plus15.csv tirs-plus16.csv passes-plus16.csv
(plus15 = la référence sans R246, plus16 = plus15 + R246 ; les deux jeux sur les mêmes graines). Comptes bruts sur l'ensemble des graines :
pour chaque tableau, « avant » et « après » R246 et la différence ; les tableaux d'entonnoir donnent des comptes par équipe et par match
(le nombre de graines est lu dans les fichiers : deux équipes par match).
"""
import csv
import sys
from collections import Counter


def lire(chemin):
    with open(chemin, encoding="utf-8") as f:
        return list(csv.DictReader(f))


def fl(x):
    return float(x) if x not in ("", None) else None


def classe(v, bornes, noms):
    for b, n in zip(bornes, noms):
        if v <= b:
            return n
    return noms[-1]


def tab(titre, tirs_a, tirs_b, cle, filtre=lambda t: True):
    print(f"\n## {titre}")
    ca = Counter(str(cle(t)) for t in tirs_a if filtre(t))
    cb = Counter(str(cle(t)) for t in tirs_b if filtre(t))
    for k in sorted(set(ca) | set(cb)):
        print(f"  {k:30s} plus15 {ca[k]:4d}  plus16 {cb[k]:4d}  écart {cb[k] - ca[k]:+4d}")


def entonnoir(nom, passes, matchs):
    def t(u):
        return "D" if u < -17.5 else ("M" if u < 17.5 else "O")
    n = Counter()
    for p in passes:
        if p["genre"] != "passe":
            continue
        k = t(fl(p["u0"])) + "->" + t(fl(p["u1"]))
        n[(k, "tentees")] += 1
        n[(k, "precises")] += p["issue"] == "recue"
    print(f"\n## Passes par tiers de départ -> tiers d'arrivée, {nom}, par équipe et par match (tentées / précises)")
    for k in sorted({a for a, _ in n}):
        print(f"  {k} : {n[(k, 'tentees')] / (2 * matchs):6.1f} / {n[(k, 'precises')] / (2 * matchs):6.1f}")


def main(ta, pa, tb, pb):
    a, b = lire(ta), lire(tb)
    graines = len({t["graine"] for t in a})
    print(f"{graines} graines ; tirs : plus15 {len(a)} ({len(a) / (2 * graines):.2f} par équipe et par match), plus16 {len(b)} ({len(b) / (2 * graines):.2f})")
    tab("origine du tir", a, b, lambda t: t["origine"].split("_")[0] if not t["origine"].startswith("remise") else t["origine"][:12])
    sp = lambda t: t["origine"] == "passe"  # noqa: E731
    tab("après une passe : tiers de départ de la passe", a, b, lambda t: t["passe_tiers"], sp)
    tab("après une passe : gain vers le but", a, b, lambda t: classe(fl(t["passe_gain"]), [-10, 10], ["arrière", "latérale", "avant"]), sp)
    tab("après une passe : longueur", a, b, lambda t: classe(fl(t["passe_dist_avant"]), [10, 20, 30], ["< 10 m", "10-20 m", "20-30 m", "> 30 m"]), sp)
    tab("après une passe : délai réception -> tir (s)", a, b, lambda t: classe(fl(t["delai_depuis_reception"]), [0.5, 1.5, 3], ["<= 0,5", "0,5-1,5", "1,5-3", "> 3"]), sp)
    tab("après une passe : délai début de la passe -> tir (s)", a, b, lambda t: classe(fl(t["delai_passe_tir"]), [1, 1.5, 2, 3, 5], ["<= 1", "1-1,5", "1,5-2", "2-3", "3-5", "> 5"]), sp)
    tab("après une passe : abscisse d'arrivée de la passe (vue de l'attaquant)", a, b, lambda t: classe(fl(t["passe_u1"]), [0, 17.5, 30, 36, 40], ["< 0", "0-17,5", "17,5-30", "30-36", "36-40", "> 40"]), sp)
    tab("après une passe : passes frôlées dans la chaîne (contact manqué)", a, b, lambda t: min(int(t["chaine_frolee"]), 3), sp)
    tab("défenseurs de champ plus près de leur but que le tireur", a, b, lambda t: t["def_derriere"])
    tab("défenseurs de champ dans le triangle tireur-poteaux", a, b, lambda t: t["def_couloir"])
    tab("défenseur de champ le plus proche du tireur (m)", a, b, lambda t: classe(fl(t["def_proche"]), [1, 2, 4, 7], ["<= 1", "1-2", "2-4", "4-7", "> 7"]))
    tab("issue du tir", a, b, lambda t: t["issue"])
    tab("distance au but (m)", a, b, lambda t: classe(fl(t["dist"]), [11, 18, 25], ["< 11", "11-18", "18-25", ">= 25"]))
    tab("tir de repli de R230 (oui) ou non, par distance", a, b, lambda t: t["repli"] + "/" + classe(fl(t["dist"]), [25], ["< 25", ">= 25"]))
    for nom, p in (("plus15", lire(pa)), ("plus16", lire(pb))):
        entonnoir(nom, p, graines)


if len(sys.argv) == 5:
    main(*sys.argv[1:])
else:
    print(__doc__)
