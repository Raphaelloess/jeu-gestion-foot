#!/usr/bin/env python3
"""R220 (lot 19, la garde serrée dans la surface) : la mesure qui a fait naître la règle, refaite sur des journaux de match.

Pour chaque passe AU SOL qui entre dans une surface (départ dehors, arrivée dedans ; la même définition que la colonne
« passes_entrant_surface » de ./simu balayage, centres exclus), on lit dans la trame du pas d'arrivée la distance du
défenseur de champ le plus proche du receveur (celui qui a touché le ballon si la passe est reçue, sinon le joueur visé),
et le nombre de défenseurs de champ à moins de 3 m de lui.

Seconde mesure, la règle elle-même : une fois par seconde, quand une équipe tient le ballon à 30 m ou moins du but qu'elle
attaque, pour chacun de ses joueurs de champ (hors porteur) dans la surface adverse ou à 8 m ou moins d'elle, la distance
du défenseur de champ le plus proche (les valeurs de départ de « garde.portee_ballon » et « garde.rayon_surface »).

Référence (qualite/balayage/2026-12-23/carte-des-causes.md, candidate, graines 1 à 6) : 96 % reçues, 3,5 m en moyenne,
0,48 défenseur à moins de 3 m. Réel (Wyscout 2017-18, hors centres) : 56 % de ces passes réussies.

Lancer, depuis la racine du dépôt, après avoir joué les matchs (un journal par graine) :
    python3 specs/moteur-de-match/calculs/garde_serree.py jeu/sorties/matchs/match-1.journal.jsonl

La part reçue est donnée avec son intervalle à 95 % (Wilson). Rien n'est jugé : des comptes.
"""
import json
import math
import sys

PROFONDEUR, DEMI_LARGEUR, DEMI_LONGUEUR, PRES = 16.5, 20.16, 52.5, 3.0
PORTEE, RAYON = 30.0, 8.0


def dans_une_surface(x, y):
    return abs(x) > DEMI_LONGUEUR - PROFONDEUR and abs(y) < DEMI_LARGEUR


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    centre = (p + z * z / (2 * n)) / (1 + z * z / n)
    demi = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / (1 + z * z / n)
    return (centre - demi, centre + demi)


def mesurer(chemin):
    """Rend la liste (recue, distance du plus proche, défenseurs à moins de 3 m) des passes au sol entrant dans une surface."""
    passes, gardiens = [], {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if '"type":"entete"' in ligne:
                e = json.loads(ligne)
                gardiens = {nom: equipe.get("gardien") for nom, equipe in e["equipes"].items()}
                continue
            if '"genre":"passe"' not in ligne:
                continue
            e = json.loads(ligne)
            a, d = e.get("arrivee"), e.get("position")
            if not a or not d or e.get("trajectoire") != "sol" or e.get("sorte") == "centre":
                continue
            if dans_une_surface(d[0], d[1]) or not dans_une_surface(a[0], a[1]):
                continue
            recue = e.get("issue") == "recue"
            receveur = (e.get("touche_par") or {}).get("numero") if recue else e.get("vise")
            if receveur is None or e.get("pas_fin") is None:
                continue
            passes.append((e["pas_fin"], e["equipe"], receveur, recue))
    voulus = {}
    for p in passes:
        voulus.setdefault(p[0], []).append(p)
    mesures = []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if not ligne.startswith('{"type":"trame"'):
                continue
            # Le pas est écrit en tête de ligne : on n'ouvre que les trames utiles.
            debut = ligne[:40]
            pas = int(debut.split('"pas":')[1].split(",")[0])
            if pas not in voulus:
                continue
            t = json.loads(ligne)
            for (_, equipe, receveur, recue) in voulus[pas]:
                autre = "B" if equipe == "A" else "A"
                r = next((j for j in t["joueurs"][equipe] if j["numero"] == receveur), None)
                if r is None:
                    continue
                distances = sorted(
                    math.dist(r["position"], j["position"]) for j in t["joueurs"][autre] if j["numero"] != gardiens.get(autre))
                if not distances:
                    continue
                mesures.append((recue, distances[0], sum(1 for x in distances if x < PRES)))
    return mesures


def instants(chemin):
    """Rend les distances (m) de chaque attaquant à garder à son défenseur de champ le plus proche, une trame par seconde."""
    distances, sens, gardiens = [], {"A": 1, "B": -1}, {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if '"type":"entete"' in ligne:
                gardiens = {nom: equipe.get("gardien") for nom, equipe in json.loads(ligne)["equipes"].items()}
                continue
            if '"genre":"debut_de_periode"' in ligne:
                sens = json.loads(ligne)["sens"]
                continue
            if not ligne.startswith('{"type":"trame"'):
                continue
            if int(ligne[:40].split('"pas":')[1].split(",")[0]) % 10:
                continue
            t = json.loads(ligne)
            b = t["ballon"]
            if b["etat"] != "tenu" or not b.get("porteur"):
                continue
            equipe = b["porteur"]["equipe"]
            autre = "B" if equipe == "A" else "A"
            s = sens[equipe]
            if math.dist(b["position"], (s * DEMI_LONGUEUR, 0.0)) > PORTEE:
                continue
            for j in t["joueurs"][equipe]:
                if j["numero"] in (b["porteur"]["numero"], gardiens.get(equipe)):
                    continue
                u, v = DEMI_LONGUEUR - s * j["position"][0], abs(j["position"][1])
                if math.hypot(max(0.0, u - PROFONDEUR), max(0.0, v - DEMI_LARGEUR)) > RAYON:
                    continue
                distances.append(min(math.dist(j["position"], k["position"]) for k in t["joueurs"][autre] if k["numero"] != gardiens.get(autre)))
    return distances


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 1
    toutes, gardes = [], []
    for chemin in sys.argv[1:]:
        m = mesurer(chemin)
        toutes += m
        gardes += instants(chemin)
        print(f"{chemin} : {len(m)} passes au sol entrant dans une surface")
    if gardes:
        gardes.sort()
        g = len(gardes)
        print(f"Attaquants à garder, ballon tenu à {PORTEE:.0f} m ou moins du but (une trame par seconde) : {g}")
        print("  défenseur de champ le plus proche à moins de 2 m : "
              f"{100 * sum(1 for d in gardes if d < 2.0) / g:.0f} % ; à moins de 3 m : {100 * sum(1 for d in gardes if d < 3.0) / g:.0f} % ; "
              f"médiane {gardes[g // 2]:.2f} m")
    n = len(toutes)
    if n == 0:
        print("Aucune passe au sol entrant dans une surface.")
        return 0
    recues = sum(1 for m in toutes if m[0])
    bas, haut = wilson(recues, n)
    print(f"Reçues : {recues} sur {n} ({100 * recues / n:.1f} % [{100 * bas:.1f} ; {100 * haut:.1f}])")
    print(f"Défenseur de champ le plus proche du receveur à l'arrivée : {sum(m[1] for m in toutes) / n:.2f} m en moyenne")
    print(f"Défenseurs de champ à moins de {PRES:.0f} m du receveur : {sum(m[2] for m in toutes) / n:.2f} en moyenne")
    for nom, groupe in (("reçues", [m for m in toutes if m[0]]), ("non reçues", [m for m in toutes if not m[0]])):
        if groupe:
            print(f"  dont {nom} ({len(groupe)}) : le plus proche à {sum(m[1] for m in groupe) / len(groupe):.2f} m")
    return 0


if __name__ == "__main__":
    sys.exit(main())
