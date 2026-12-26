#!/usr/bin/env python3
"""Lot 35 : la note d'une attente (N* de R144) et celle d'une conduite sont-elles tenues une demi-seconde plus tard ?

Usage : python3 -I specs/moteur-de-match/calculs/biais_de_l_attente_et_de_la_conduite.py match-1.decisions.jsonl [match-2.decisions.jsonl ...]
(fichiers fabriqués par « ./simu match --graine N --lots <liste> --notes-du-porteur » depuis jeu/.)

Pour chaque décision du jeu du tiers offensif (abscisse, vue de son but, d'au moins 70 m) dont le porteur a choisi la temporisation (notée par
l'attente, composante « attente », avec N* = « n_etoile »), ou une conduite : la note annoncée, et la plus haute note sans bruit (toutes options)
de la décision suivante du même porteur, cinq pas (0,5 s) plus tard. Pour l'attente, la prédiction est N* (la meilleure passe dans une demi-seconde) et
la réalisation est la meilleure PASSE de la décision suivante. Pour la conduite, la prédiction est la note de la conduite choisie et la réalisation
la meilleure option de la décision suivante. Une prédiction qui dépasse la réalisation dans la plupart des cas surévalue l'option ; l'inverse la sous-évalue.
Rien n'est jugé : ce sont des signaux (lot 35), jamais des cibles.
"""
import json
import sys
from collections import defaultdict


def lire(chemins):
    attente, conduite = [], []
    for chemin in chemins:
        poss = defaultdict(list)
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                d = json.loads(ligne)
                if d.get("genre") == "decision" and d.get("cas") == "jeu":
                    poss[(d["equipe"], d["numero"], d["pas"] + 1 - d["possession_pas"])].append(d)
        for ds in poss.values():
            ds.sort(key=lambda d: d["pas"])
            for i, d in enumerate(ds[:-1]):
                suivante = ds[i + 1]
                if suivante["pas"] - d["pas"] != 5:
                    continue
                sens = next((1 if o["point"][0] - d["position"][0] > 0 else -1 for o in d["options"] if o["option"] == "conduite_but"), None)
                if sens is None or d["position"][0] * sens + 52.5 < 70.0:
                    continue
                choix = d.get("choix") or ""
                o = next((x for x in d["options"] if x["option"] == choix), None)
                if o is None:
                    continue
                if choix == "temporisation" and o.get("composante") == "attente" and o.get("n_etoile") is not None:
                    passes = [x["note_sans_bruit"] for x in suivante["options"] if x["option"] in ("passe_sol", "passe_lobee")]
                    if passes:
                        attente.append((o["n_etoile"], max(passes)))
                elif choix.startswith("conduite"):
                    conduite.append((o["note_sans_bruit"], max(x["note_sans_bruit"] for x in suivante["options"])))
    return attente, conduite


def resume(titre, paires):
    n = len(paires)
    if n == 0:
        print(f"{titre} : aucun cas")
        return
    prevu = sum(a for a, _ in paires) / n
    reel = sum(b for _, b in paires) / n
    sous = sum(1 for a, b in paires if b < a)
    print(f"{titre} : {n} cas ; prédiction moyenne {prevu:.4f} ; réalisation moyenne {reel:.4f} (rapport {reel / prevu:.2f}) ; réalisation sous la prédiction dans {sous} cas ({100.0 * sous / n:.1f} %)")


if __name__ == "__main__":
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    a, c = lire(sys.argv[1:])
    resume("attente (N*, tiers offensif)", a)
    resume("conduite (tiers offensif)", c)
