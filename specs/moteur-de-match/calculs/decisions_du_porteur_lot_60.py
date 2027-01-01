#!/usr/bin/env python3
"""Lot 60 : ce que la Décision du porteur choisit, selon la configuration. Rien ici ne touche au moteur.

  python3 -I specs/moteur-de-match/calculs/decisions_du_porteur_lot_60.py NOM=decisions1.jsonl,decisions2.jsonl ... [NOM2=...]

Les fichiers sont ceux de « ./simu match --graine N --lots ... --notes-du-porteur » (sorties/matchs/match-N.decisions.jsonl). Pour chaque configuration, sur les décisions « jeu » :
 - la part de chaque choix (conduite, temporisation, passe, tir...) ;
 - pour les options de conduite : la perte moyenne prévue, la réussite moyenne p, la part des options où la Décision prévoit un tacle (« tacle_au_pas »), la note moyenne de la conduite et celle de la temporisation.
Ce programme a servi à montrer que R278 et R279 (un porteur plus rapide) font prévoir plus de tacles à la Décision, qui conduit alors moins et temporise plus (lot 60, section « La mesure d'abord »).
"""
import json
import sys


def lire(chemins):
    choix = {}
    n = 0
    perte, arret, reussite, notes_c, notes_t = [], [], [], [], []
    for chemin in chemins:
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                d = json.loads(ligne)
                if d.get("genre") != "decision" or d["cas"] != "jeu":
                    continue
                n += 1
                c = d["choix"].split("_")[0]
                choix[c] = choix.get(c, 0) + 1
                for o in d["options"]:
                    if o["option"].startswith("conduite"):
                        perte.append(o.get("perte") or 0.0)
                        reussite.append(o["p"])
                        notes_c.append(o["note_sans_bruit"])
                        if o.get("tacle_au_pas") is not None:
                            arret.append(o["tacle_au_pas"])
                    elif o["option"] == "temporisation":
                        notes_t.append(o["note_sans_bruit"])
    return n, choix, perte, arret, reussite, notes_c, notes_t


def main():
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    for arg in sys.argv[1:]:
        nom, liste = arg.split("=", 1)
        n, choix, perte, arret, reussite, nc, nt = lire(liste.split(","))
        parts = {k: round(100 * v / n, 1) for k, v in sorted(choix.items(), key=lambda kv: -kv[1])}
        print(nom, n, "décisions ;", parts)
        print("   conduites : perte moyenne %.3f ; réussite p moyenne %.3f ; part des options de conduite avec un tacle prévu %.1f %% ; note moyenne conduite %.4f ; note temporisation %.4f" % (
            sum(perte) / len(perte), sum(reussite) / len(reussite), 100 * len(arret) / len(perte), sum(nc) / len(nc), sum(nt) / len(nt)))


if __name__ == "__main__":
    main()
