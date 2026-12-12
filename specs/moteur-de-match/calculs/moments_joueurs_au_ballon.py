#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Tâche 2.2, étape 3 (tech-moteur-physique) : trouver, dans le journal d'un match, deux moments à regarder.

  1. Un défenseur seul part couper une passe au sol (un seul adversaire au motif « interception » pendant la passe),
     pendant que les autres gardent leur motif de bloc (placement, alignement, marquage, couverture).
  2. Une passe au sol jouée à côté d'un presseur collé (adversaire à moins d'1 m du passeur dans l'état du pas de la
     frappe, à 60-120° de l'axe de la passe), qui n'est pas contrée : elle est reçue par le partenaire visé.

À lancer depuis la racine du dépôt, après ./simu match --graine 42 (dans jeu/) :

    python3 specs/moteur-de-match/calculs/moments_joueurs_au_ballon.py jeu/sorties/matchs/match-42.journal.jsonl

Il ne calcule rien du match : il lit le journal. Le temps affiché est celui de la barre de la page (pas / 10 s).
"""
import json
import math
import sys

BLOC = {"placement", "alignement", "marquage", "couverture"}


def temps(pas):
    s = pas // 10
    return f"{s // 60:02d}:{s % 60:02d}"


def main(chemin):
    trames, passes = {}, []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            l = json.loads(ligne)
            if l["type"] == "trame":
                trames[l["pas"]] = l
            elif l["type"] == "evenement" and l["genre"] == "passe" and l.get("trajectoire") == "sol":
                passes.append(l)
    passes.sort(key=lambda p: p["pas"])

    print("1. Un seul défenseur part couper une passe au sol, le bloc tient (les 5 premières) :")
    n = 0
    for p in passes:
        adv = "B" if p["equipe"] == "A" else "A"
        coureurs, bloc = set(), 0
        for pas in range(p["pas"], p["pas_fin"] + 1):
            t = trames.get(pas)
            if t is None:
                continue
            for j in t["joueurs"][adv]:
                if j["motif"] == "interception":
                    coureurs.add(j["numero"])
        t = trames.get(p["pas_fin"])
        if len(coureurs) == 1 and t is not None and p["pas_fin"] - p["pas"] >= 8:
            bloc = sum(1 for j in t["joueurs"][adv] if j["motif"] in BLOC)
            if bloc >= 8:
                n += 1
                print(f"   pas {p['pas']} ({temps(p['pas'])}) : passe de {p['equipe']}{p['joueur']} vers {p['equipe']}{p['vise']}, "
                      f"issue {p['issue']} au pas {p['pas_fin']} ; seul {adv}{coureurs.pop()} court (motif interception), "
                      f"{bloc} autres en placement, alignement, marquage ou couverture")
                if n == 5:
                    break

    print("2. Passe au sol à côté d'un presseur collé (moins d'1 m, 60 à 120°), reçue par le visé (les 5 premières) :")
    n = 0
    for p in passes:
        t = trames.get(p["pas"] - 1)
        if t is None or p["issue"] != "recue" or p["touche_par"] is None or p["touche_par"]["numero"] != p["vise"]:
            continue
        adv = "B" if p["equipe"] == "A" else "A"
        px, py = p["position"]
        ax, ay = p["point_vise"][0] - px, p["point_vise"][1] - py
        la = math.hypot(ax, ay)
        for j in t["joueurs"][adv]:
            bx, by = j["position"][0] - px, j["position"][1] - py
            d = math.hypot(bx, by)
            if d >= 1.0 or d == 0.0 or la == 0.0:
                continue
            theta = math.degrees(math.acos(max(-1.0, min(1.0, (ax * bx + ay * by) / (la * d)))))
            if 60.0 <= theta <= 120.0:
                n += 1
                print(f"   pas {p['pas']} ({temps(p['pas'])}) : {p['equipe']}{p['joueur']} passe à {p['equipe']}{p['vise']} ; "
                      f"{adv}{j['numero']} à {d:.2f} m du passeur, à {theta:.0f}° de la passe ; reçue au pas {p['pas_fin']}")
                break
        if n == 5:
            break


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "jeu/sorties/matchs/match-42.journal.jsonl")
