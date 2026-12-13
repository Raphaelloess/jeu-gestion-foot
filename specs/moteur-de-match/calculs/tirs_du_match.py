#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
PÉRIMÉ (2026-12-13) pour le triangle : ce script lit la trame de la fin du vol du tir, pas celle de la frappe. La mesure officielle est `./simu match` (bloc « Défense des tirs », `jeu/src/Mesures/DefenseDesTirs.cs`).

Tâche 2.2, étape 3 (tech-moteur-physique) : d'où viennent les tirs d'un match ? Une lecture du journal, sans rien régler.

Pour chaque tir : la distance au centre du but attaqué, s'il part de la surface, les adversaires de champ dans le triangle
tireur-poteaux (ceux qui peuvent se trouver sur la trajectoire), ceux qui sont plus près de leur but que le tireur (« le
bloc derrière le ballon »), l'adversaire le plus proche du tireur, la position du gardien, la manière dont l'équipe a pris
le ballon (événement « possession ») et le temps écoulé depuis, le nombre de passes de la possession, et la phase de jeu.
Tout se lit dans la trame du pas d'avant le tir (l'état du pas où le tireur décide).

À lancer depuis la racine du dépôt, après ./simu match --graine 42 (dans jeu/) :

    python3 specs/moteur-de-match/calculs/tirs_du_match.py jeu/sorties/matchs/match-42.journal.jsonl

Il ne calcule rien du match : il lit le journal. Les repères réels cités viennent de
recherche/statistiques/01-reperes-moteur-etapes-1-2.md (des couloirs de plausibilité, pas des cibles).
"""
import json
import math
import sys
from collections import Counter

DEMI_LONGUEUR = 52.5
POTEAU = 3.66
SURFACE_PROFONDEUR = 16.5
SURFACE_DEMI_LARGEUR = 20.16


def dans_le_triangle(p, a, b, c):
    def signe(p1, p2, p3):
        return (p1[0] - p3[0]) * (p2[1] - p3[1]) - (p2[0] - p3[0]) * (p1[1] - p3[1])
    d1, d2, d3 = signe(p, a, b), signe(p, b, c), signe(p, c, a)
    neg = d1 < 0 or d2 < 0 or d3 < 0
    pos = d1 > 0 or d2 > 0 or d3 > 0
    return not (neg and pos)


def tranche(valeur, bornes, noms):
    for borne, nom in zip(bornes, noms):
        if valeur < borne:
            return nom
    return noms[-1]


def main(chemin):
    sens = {}          # (équipe) -> +1/-1, par période
    gardien = {}
    trame_precedente = None
    trame_courante = None
    tirs = []
    possession = {}    # équipe -> (pas, issue, x) de la dernière prise du ballon
    passes_depuis = {"A": 0, "B": 0}
    phase = {"A": None, "B": None}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            o = json.loads(ligne)
            t = o.get("type")
            if t == "entete":
                for e in ("A", "B"):
                    gardien[e] = o["equipes"][e].get("gardien")
            elif t == "trame":
                trame_precedente, trame_courante = trame_courante, o
            elif t == "evenement":
                g = o["genre"]
                if g == "debut_de_periode":
                    sens = dict(o["sens"])
                elif g == "possession":
                    possession[o["equipe"]] = (o["pas"], o["issue"], o["position"][0] if o["position"] else 0.0)
                    passes_depuis[o["equipe"]] = 0
                elif g == "passe" and o.get("issue") == "recue":
                    passes_depuis[o["equipe"]] += 1
                elif g == "phase":
                    phase[o["equipe"]] = o["issue"]
                elif g == "tir":
                    tirs.append((o, dict(sens), trame_courante if trame_courante and trame_courante["pas"] < o["pas"] else trame_precedente,
                                 possession.get(o["equipe"]), passes_depuis[o["equipe"]], phase[o["equipe"]]))

    lignes = []
    for o, s, trame, poss, nb_passes, ph in tirs:
        e = o["equipe"]
        adv = "B" if e == "A" else "A"
        bx = s[e] * DEMI_LONGUEUR
        x, y = o["position"]
        distance = math.hypot(bx - x, y)
        surface = abs(bx - x) <= SURFACE_PROFONDEUR and abs(y) <= SURFACE_DEMI_LARGEUR
        triangle = 0
        derriere = 0
        plus_proche = 99.0
        distance_gardien = None
        if trame:
            for j in trame["joueurs"][adv]:
                jx, jy = j["position"]
                if j["numero"] == gardien[adv]:
                    distance_gardien = abs(bx - jx)
                    continue
                if dans_le_triangle((jx, jy), (x, y), (bx, -POTEAU), (bx, POTEAU)):
                    triangle += 1
                if abs(bx - jx) < abs(bx - x):
                    derriere += 1
                plus_proche = min(plus_proche, math.hypot(jx - x, jy - y))
        depuis = (o["pas"] - poss[0]) / 10.0 if poss else None
        lignes.append({
            "pas": o["pas"], "equipe": e, "issue": o["issue"], "distance": distance, "surface": surface,
            "triangle": triangle, "derriere": derriere, "plus_proche": plus_proche, "gardien": distance_gardien,
            "prise": poss[1] if poss else "?", "depuis": depuis, "passes": nb_passes, "phase": ph,
            "prise_x": (poss[2] * s[e]) if poss else None,
        })

    n = len(lignes)
    print(f"Journal : {chemin}")
    print(f"Tirs : {n} (A : {sum(1 for l in lignes if l['equipe'] == 'A')} ; B : {sum(1 for l in lignes if l['equipe'] == 'B')})")
    print("Issues : " + " ; ".join(f"{k} {v}" for k, v in Counter(l["issue"] for l in lignes).most_common()))
    print()

    def repartition(titre, cle, bornes, noms):
        c = Counter(tranche(l[cle], bornes, noms) for l in lignes if l[cle] is not None)
        print(titre + " : " + " ; ".join(f"{nom} {c.get(nom, 0)}" for nom in noms))

    print("1. Distance au centre du but attaqué")
    print(f"   moyenne {sum(l['distance'] for l in lignes) / n:.1f} m ; dans la surface : {sum(l['surface'] for l in lignes)} sur {n}"
          " (repère réel : 14,9 à 19 m de moyenne, 52 à 68 % des tirs dans la surface)")
    repartition("   tranches", "distance", [11, 16.5, 25, 30], ["moins de 11 m", "11-16,5 m", "16,5-25 m", "25-30 m", "30 m et plus"])
    print()
    print("2. Défenseurs (adversaires de champ) dans le triangle tireur-poteaux, à l'état du pas d'avant le tir")
    print("   " + " ; ".join(f"{k} : {v}" for k, v in sorted(Counter(min(l['triangle'], 3) for l in lignes).items())).replace("3 :", "3 et plus :"))
    print("   adversaires de champ plus près de leur but que le tireur : " +
          " ; ".join(f"{k} : {v}" for k, v in sorted(Counter(min(l['derriere'], 6) for l in lignes).items())).replace("6 :", "6 et plus :"))
    repartition("   adversaire le plus proche du tireur", "plus_proche", [1, 2, 4, 8], ["moins de 1 m", "1-2 m", "2-4 m", "4-8 m", "8 m et plus"])
    repartition("   gardien, distance à sa ligne de but", "gardien", [1, 3, 6, 11], ["moins de 1 m", "1-3 m", "3-6 m", "6-11 m", "11 m et plus"])
    print()
    print("3. Ce qui précède le tir")
    print("   prise du ballon par l'équipe du tireur : " + " ; ".join(f"{k} {v}" for k, v in Counter(l["prise"] for l in lignes).most_common()))
    repartition("   temps depuis cette prise", "depuis", [5, 10, 20, 40], ["moins de 5 s", "5-10 s", "10-20 s", "20-40 s", "40 s et plus"])
    repartition("   lieu de la prise (x dans le sens d'attaque : -52,5 = propre but)", "prise_x", [-17.5, 0, 17.5], ["tiers défensif", "milieu défensif", "milieu offensif", "tiers offensif"])
    print("   passes reçues pendant la possession : " + " ; ".join(f"{k} : {v}" for k, v in sorted(Counter(min(l['passes'], 6) for l in lignes).items())).replace("6 :", "6 et plus :"))
    print("   phase de l'équipe du tireur : " + " ; ".join(f"{k} {v}" for k, v in Counter(l["phase"] for l in lignes).most_common()))
    print()
    print("4. Détail, un tir par ligne : pas, équipe, issue, distance, surface, triangle, derrière, plus proche, gardien, prise, depuis, passes")
    for l in lignes:
        print(f"   {l['pas']:>6} {l['equipe']} {l['issue']:<9} {l['distance']:5.1f} m {'S' if l['surface'] else '-'} "
              f"tri {l['triangle']} der {l['derriere']} pp {l['plus_proche']:4.1f} g {l['gardien'] if l['gardien'] is None else round(l['gardien'], 1)} "
              f"{l['prise']:<12} {l['depuis'] if l['depuis'] is None else round(l['depuis'], 1)} s {l['passes']} p")


if __name__ == "__main__":
    if len(sys.argv) != 2:
        print("Usage : python3 specs/moteur-de-match/calculs/tirs_du_match.py jeu/sorties/matchs/match-42.journal.jsonl")
        sys.exit(1)
    main(sys.argv[1])
