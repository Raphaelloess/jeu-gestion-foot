#!/usr/bin/env python3
"""Lot 27 : d'où viennent les sorties derrière la ligne de but, et lesquelles sont des corners.

Pour chaque ligne « ballon_mort » d'issue « sortie_de_but » des journaux donnés : le dernier geste du match avant la
sortie (tir non cadré, tir contré, arrêt repoussé, dégagement, tête, passe, centre, conduite...), l'équipe du dernier
toucheur, et la remise qui suit (corner = le ballon sort derrière la ligne de l'équipe du dernier toucheur ; sinon, six
mètres). Le but : savoir QUELS gestes envoient le ballon derrière la ligne de sa propre équipe, donc donnent un corner.
Rien n'est jugé : le réel (4,7 à 5,4 corners par équipe et par match, recherche/statistiques/05-reperes-fiche-d-arret.md)
est donné pour comparer, la répartition par origine n'est pas publiée (« non trouvé », même fiche).

Usage, depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/origine_des_corners.py jeu/sorties/matchs/match-3.journal.jsonl [autre.jsonl ...]
"""
import json
import sys
from collections import Counter

GESTES = {"tir", "arret", "degagement", "tete", "passe", "centre", "duel"}


def minute(pas):
    # 16 800 pas de jeu effectif par période : le journal compte les pas du match entier ; la minute est celle de la visionneuse.
    return f"{pas // 600}:{(pas % 600) // 10:02d}"


def lire(chemin):
    evenements = []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            e = json.loads(ligne)
            if e.get("type") == "evenement":
                evenements.append(e)
    return evenements


def analyser(chemin, total, exemples):
    ev = lire(chemin)
    graine = chemin.split("match-")[-1].split(".")[0]
    # Pour chaque tir, le journal écrit la ligne à sa fin d'issue, au pas de la frappe : on trie sur la fin (pas_fin).
    def fin(e):
        return e.get("pas_fin", e["pas"])
    gestes = sorted((e for e in ev if e["genre"] in GESTES), key=fin)
    remises = [e for e in ev if e["genre"] == "remise_en_jeu"]
    for m in ev:
        if m["genre"] != "ballon_mort" or m.get("issue") != "sortie_de_but":
            continue
        # La remise qui suit : la première remise_en_jeu après la sortie.
        suite = next((r for r in remises if r["pas"] >= m["pas"]), None)
        sorte = suite.get("sorte") if suite else "?"
        avant = [g for g in gestes if fin(g) <= m["pas"]]
        dernier = avant[-1] if avant else None
        if dernier is None:
            nom = "rien"
        else:
            meme = "même équipe" if dernier.get("equipe") == m["equipe"] else "autre équipe"
            nom = f"{dernier['genre']}:{dernier.get('issue')} ({meme} que le dernier toucheur)"
        total[(sorte, nom)] += 1
        if sorte == "corner":
            exemples.append(f"graine {graine}, {minute(m['pas'])} (pas {m['pas']}) : corner après {nom}")


def main(chemins):
    total, exemples = Counter(), []
    for c in chemins:
        analyser(c, total, exemples)
    n = len(chemins)
    corners = sum(v for (s, _), v in total.items() if s == "corner")
    sorties = sum(total.values())
    print(f"{n} match(s) : {sorties} sorties derrière la ligne de but, dont {corners} corners ({corners / n / 2:.2f} par équipe et par match ; réel 4,7 à 5,4)")
    for (sorte, nom), v in sorted(total.items(), key=lambda kv: (kv[0][0] != "corner", -kv[1])):
        print(f"  {sorte:12} {v:4}  {nom}")
    if exemples:
        print("À regarder :")
        for x in exemples[:12]:
            print("  " + x)


if __name__ == "__main__":
    main(sys.argv[1:])
