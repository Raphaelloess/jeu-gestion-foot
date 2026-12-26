#!/usr/bin/env python3
"""Les passes qui reviennent au passeur précédent (lot 30, R237 : le retrait ne doit pas faire tourner le ballon à vide).

Usage : python3 -I specs/moteur-de-match/calculs/boucles_de_passes.py journal1.jsonl [journal2.jsonl ...]

Une boucle : une passe du jeu (remise « non ») reçue par B, puis une passe de B vers son passeur A moins de 2 s après la réception de la
première (pas_fin de la première à la frappe de la seconde : 20 pas au plus). Rend la part des passes du jeu reçues qui bouclent
(Wilson 95 %). Le réel n'est pas chiffré par les sources lues : un signal pour comparer deux configurations, jamais une cible.
"""
import json
import sys

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402


def main(chemins):
    recues = boucles = 0
    for chemin in chemins:
        passes = []
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if ligne.startswith('{"type":"evenement"') and '"genre":"passe"' in ligne:
                    d = json.loads(ligne)
                    if d.get("remise") == "non":
                        passes.append(d)
        passes.sort(key=lambda d: d["pas"])
        for i, p in enumerate(passes):
            if p["issue"] != "recue":
                continue
            recues += 1
            for q in passes[i + 1:i + 4]:
                if q["pas"] - p["pas_fin"] > 20:
                    break
                if q["equipe"] == p["equipe"] and q["joueur"] == p["vise"] and q["vise"] == p["joueur"] and q["pas"] >= p["pas_fin"]:
                    boucles += 1
                    break
    lo, hi = pm.wilson(boucles, recues)
    print(f"{len(chemins)} journaux : {recues} passes du jeu reçues, dont {boucles} suivies d'un retour au passeur en moins de 2 s : {100 * boucles / recues:.1f} % [{lo:.1f} ; {hi:.1f}]")


if __name__ == "__main__":
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    main(sys.argv[1:])
