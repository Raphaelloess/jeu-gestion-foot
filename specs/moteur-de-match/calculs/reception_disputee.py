#!/usr/bin/env python3
"""R221 (lot 20, disputer la réception dans la surface) : ce que deviennent les passes qui entrent dans une surface.

Pour chaque passe (centres exclus) partie hors d'une surface et arrivée dedans (la même définition que la colonne
« passes_entrant_surface » de ./simu balayage), au sol puis lobée, on compte dans le journal :
  - reçue : le premier joueur à toucher le ballon est un partenaire (issue « recue », R60), même s'il rate son contrôle ;
  - reçue et contrôlée : reçue, et le contrôle (du pied) de ce partenaire, au même pas, est « reussi » ; un ballon joué
    de la tête n'a pas de ligne « controle » : il n'est pas compté ici ;
  - interceptée ou contrée : le premier joueur à toucher le ballon est un adversaire ;
  - autre : hors-jeu, sortie, ballon que personne ne touche.
Puis les contrôles dont la cause écrite est « dispute » (R221, point 5 : le visé contrôle avec le défenseur qui dispute
à « tacle.distance » de lui) : combien, et combien de ratés.
Enfin, pour les passes au sol, la distance du défenseur de champ le plus proche du receveur à l'arrivée (le calcul de
garde_serree.py, relu ici).

Réel (Wyscout 2017-18, hors centres ; qualite/balayage/2026-12-23/carte-des-causes.md) : 56 % de ces passes réussies.

Lancer, depuis la racine du dépôt, après avoir joué les matchs (un journal par graine) :
    python3 specs/moteur-de-match/calculs/reception_disputee.py jeu/sorties/matchs/match-1.journal.jsonl

Les parts sont données avec leur intervalle à 95 % (Wilson). Rien n'est jugé : des comptes.
"""
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from garde_serree import dans_une_surface, mesurer, wilson  # noqa: E402


def lire(chemin):
    """Rend (passes, controles) : les passes entrant dans une surface, et les contrôles rangés par (pas, équipe, numéro)."""
    passes, controles = [], {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if '"genre":"controle"' in ligne:
                e = json.loads(ligne)
                controles[(e["pas"], e["equipe"], e["joueur"])] = e
                continue
            if '"genre":"passe"' not in ligne:
                continue
            e = json.loads(ligne)
            a, d = e.get("arrivee"), e.get("position")
            if not a or not d or e.get("sorte") == "centre":
                continue
            if dans_une_surface(d[0], d[1]) or not dans_une_surface(a[0], a[1]):
                continue
            passes.append(e)
    return passes, controles


def part(k, n):
    if n == 0:
        return "aucune"
    bas, haut = wilson(k, n)
    return f"{k} sur {n} ({100 * k / n:.0f} % [{100 * bas:.0f} ; {100 * haut:.0f}])"


def compter(passes, controles, trajectoire):
    groupe = [p for p in passes if p.get("trajectoire") == trajectoire]
    recues = [p for p in groupe if p.get("issue") == "recue"]
    controlees = 0
    for p in recues:
        t = p.get("touche_par") or {}
        c = controles.get((p.get("pas_fin"), t.get("equipe"), t.get("numero")))
        if c is not None and c.get("issue") == "reussi":
            controlees += 1
    coupees = sum(1 for p in groupe if p.get("issue") in ("interceptee", "contree"))
    return len(groupe), len(recues), controlees, coupees


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 1
    total = {"sol": [0, 0, 0, 0], "lobee": [0, 0, 0, 0]}
    disputes, rates, distances = 0, 0, []
    for chemin in sys.argv[1:]:
        passes, controles = lire(chemin)
        for t in total:
            for i, v in enumerate(compter(passes, controles, t)):
                total[t][i] += v
        d = [c for c in controles.values() if c.get("cause") == "dispute"]
        disputes += len(d)
        rates += sum(1 for c in d if c.get("issue") == "rate")
        distances += mesurer(chemin)
        print(f"{chemin} : {len(passes)} passes entrant dans une surface, {len(d)} contrôles disputés")
    for t, nom in (("sol", "au sol"), ("lobee", "lobées")):
        n, recues, controlees, coupees = total[t]
        print(f"Passes {nom} entrant dans une surface : {n}")
        print(f"  reçues : {part(recues, n)}")
        print(f"  reçues et contrôlées du pied (une tête n'est pas un contrôle) : {part(controlees, n)}")
        print(f"  interceptées ou contrées : {part(coupees, n)}")
        print(f"  autres (hors-jeu, sortie, personne) : {n - recues - coupees}")
    print(f"Contrôles disputés (cause « dispute », tout le terrain de la règle) : {disputes}, dont ratés : {part(rates, disputes)}")
    if distances:
        print("Passes au sol : défenseur de champ le plus proche du receveur à l'arrivée : "
              f"{sum(m[1] for m in distances) / len(distances):.2f} m en moyenne ; "
              f"défenseurs à moins de 3 m : {sum(m[2] for m in distances) / len(distances):.2f}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
