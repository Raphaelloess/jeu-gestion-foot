#!/usr/bin/env python3
"""Lot 32 (R241) : une ligne par retenue (faute avec le champ « retenue ») lue dans les journaux, avec ce qu'on a besoin de savoir pour
régler le carton : la vitesse du porteur (lue sur les deux trames qui précèdent le pas de la faute : (position au pas P-1 moins position
au pas P-2) / 0,1 s), l'angle « de dos » (le défenseur est dans le dos du porteur : cosinus entre la direction de jeu du porteur, sa vitesse
si elle dépasse 0,5 m/s, sinon la direction du but adverse, et la direction vers le défenseur, au plus -0,5 : la formule de R83 avec les
angles du fichier), la distance au but adverse, et le carton du même pas.

Emploi, depuis la racine du dépôt : python3 -I specs/moteur-de-match/calculs/retenues_du_lot_32.py --csv sortie.csv jeu/sorties/matchs/match-1.journal.jsonl ...
"""
import csv
import json
import math
import sys

LONGUEUR = 105.0
COLONNES = ["graine", "pas", "equipe_fautif", "fautif", "victime", "vitesse_porteur", "de_dos", "distance_but_adverse", "carton", "motif"]


def distance(a, b):
    return math.hypot(a[0] - b[0], a[1] - b[1])


def analyser(chemin):
    trames, evenements, graine = {}, [], None
    sens = {"A": 1, "B": -1}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"trame"'):
                debut = ligne.index('"pas":') + 6
                trames[int(ligne[debut:ligne.index(',', debut)])] = ligne
            elif ligne.startswith('{"type":"evenement"'):
                evenements.append(json.loads(ligne))
            elif ligne.startswith('{"type":"entete"'):
                graine = json.loads(ligne)["graine"]
    cartons = {e["pas"]: e for e in evenements if e["genre"] == "carton"}
    sorties = []
    for e in evenements:
        if e["genre"] == "debut_de_periode":
            sens = e["sens"]
        if e["genre"] != "faute" or not e.get("retenue"):
            continue
        pas = e["pas"]
        victime_equipe = "A" if e["equipe"] == "B" else "B"
        avant, avant2 = json.loads(trames[pas - 1]), json.loads(trames[pas - 2]) if (pas - 2) in trames else None
        def place(t, equipe, numero):
            return next(j["position"] for j in t["joueurs"][equipe] if j["numero"] == numero)
        p1 = place(avant, victime_equipe, e["victime"])
        d1 = place(avant, e["equipe"], e["joueur"])
        vitesse = distance(p1, place(avant2, victime_equipe, e["victime"])) / 0.1 if avant2 else 0.0
        s = sens[victime_equipe]
        if vitesse > 0.5 and avant2:
            p2 = place(avant2, victime_equipe, e["victime"])
            jeu = (p1[0] - p2[0], p1[1] - p2[1])
        else:
            jeu = (s * LONGUEUR / 2 - p1[0], -p1[1])
        vers = (d1[0] - p1[0], d1[1] - p1[1])
        n = math.hypot(*jeu) * math.hypot(*vers)
        cos = (jeu[0] * vers[0] + jeu[1] * vers[1]) / n if n > 0 else 0.0
        c = cartons.get(pas)
        sorties.append({"graine": graine, "pas": pas, "equipe_fautif": e["equipe"], "fautif": e["joueur"], "victime": e["victime"],
                        "vitesse_porteur": round(vitesse, 2), "de_dos": 1 if cos < -0.5 else 0,
                        "distance_but_adverse": round(distance(p1, (s * LONGUEUR / 2, 0.0)), 1),
                        "carton": c["issue"] if c else "", "motif": c.get("motif", "") if c else ""})
    return sorties


def main():
    args = sys.argv[1:]
    if len(args) < 3 or args[0] != "--csv":
        print(__doc__)
        return 1
    lignes = [l for ch in args[2:] for l in analyser(ch)]
    with open(args[1], "w", encoding="utf-8", newline="") as f:
        w = csv.DictWriter(f, fieldnames=COLONNES, delimiter=";")
        w.writeheader()
        w.writerows(lignes)
    print(f"{len(lignes)} retenues, dont {sum(l['de_dos'] for l in lignes)} de dos, {sum(1 for l in lignes if l['carton'])} avec un carton.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
