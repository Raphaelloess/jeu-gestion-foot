#!/usr/bin/env python3
"""Lot 36 : d'où viennent les corners du réel, et combien d'arrêts du gardien finissent en corner (Wyscout ouvert 2017-18, cinq championnats).

Usage (données en lecture seule, lancer hors du dossier des données) :
    python3 -I specs/moteur-de-match/calculs/origine_des_corners_wyscout.py /tmp/wyscout

Corner : événement « Free Kick », sous-type « Corner ». Origine : l'« Interruption » (balle sortie) qui le précède de 90 s au plus ; le dernier événement enregistré avant elle (8 s au plus) et celui d'avant ;
on note leur type, et si le dernier est de l'équipe qui tire le corner (« propre ») ou de l'autre. Arrêt du gardien : événement « Save attempt » ; il « finit en corner » quand le corner suivant, tiré par l'équipe
adverse du gardien, a cet arrêt pour origine. Une lecture de l'ordre des événements : Wyscout ne dit pas qui a touché le ballon en dernier, seulement
l'événement enregistré le plus près ; c'est un ordre de grandeur, pas une mesure exacte de l'origine d'un corner.
"""
import json
import sys
from collections import Counter, defaultdict

PAYS = ["England", "France", "Germany", "Italy", "Spain"]


def main(dossier):
    corners = 0
    origines = Counter()
    arrets = 0
    arrets_en_corner = 0
    arrets_en_corner_apres_touche = 0
    matchs = set()
    for pays in PAYS:
        with open(f"{dossier}/events_{pays}.json", encoding="utf-8") as f:
            evenements = json.load(f)
        par_periode = defaultdict(list)
        for e in evenements:
            matchs.add(e["matchId"])
            par_periode[(e["matchId"], e["matchPeriod"])].append(e)
        for liste in par_periode.values():
            liste.sort(key=lambda e: (e["eventSec"], e["id"]))
            for i, e in enumerate(liste):
                if e["eventName"] == "Save attempt":
                    arrets += 1
                if not (e["eventName"] == "Free Kick" and e["subEventName"] == "Corner"):
                    continue
                corners += 1
                # le dernier événement d'avant la sortie du ballon : on remonte jusqu'à l'« Interruption » la plus proche (90 s au plus), puis on prend
                # les deux événements enregistrés avant elle (8 s au plus entre eux et la sortie) : « avant-dernier -> dernier »
                k = i - 1
                while k >= 0 and liste[k]["eventName"] != "Interruption" and e["eventSec"] - liste[k]["eventSec"] <= 90.0:
                    k -= 1
                if k < 0 or liste[k]["eventName"] != "Interruption":
                    origines[("(pas d'interruption à 90 s)", "", "")] += 1
                    continue
                sortie = liste[k]["eventSec"]
                k -= 1
                while k >= 0 and liste[k]["eventName"] == "Interruption":
                    k -= 1
                if k < 0 or sortie - liste[k]["eventSec"] > 8.0:
                    origines[("(aucun événement à 8 s)", "", "")] += 1
                    continue
                dernier = liste[k]
                avant = liste[k - 1] if k >= 1 and dernier["eventSec"] - liste[k - 1]["eventSec"] <= 8.0 and liste[k - 1]["eventName"] != "Interruption" else None
                camp = "propre" if dernier["teamId"] == e["teamId"] else "adverse"
                nom = dernier["eventName"] + " / " + dernier["subEventName"]
                precedent = (avant["eventName"] + " / " + avant["subEventName"]) if avant else "-"
                origines[(nom, camp, precedent)] += 1
                if dernier["eventName"] == "Save attempt" and dernier["teamId"] != e["teamId"]:
                    arrets_en_corner += 1
                elif dernier["eventName"] == "Others on the ball" and avant and avant["eventName"] == "Save attempt" and avant["teamId"] != e["teamId"]:
                    arrets_en_corner_apres_touche += 1
    equipes_matchs = 2 * len(matchs)
    print(f"Matchs : {len(matchs)} ; corners : {corners} ({corners / equipes_matchs:.2f} par équipe et par match) ; arrêts du gardien (Save attempt) : {arrets} ({arrets / equipes_matchs:.2f} par équipe et par match)")
    print(f"Arrêts qui finissent en corner (le corner suivant a l'arrêt pour origine) : {arrets_en_corner} ({100.0 * arrets_en_corner / arrets:.1f} % des arrêts ; {arrets_en_corner / equipes_matchs:.2f} par équipe et par match ; {100.0 * arrets_en_corner / corners:.1f} % des corners)")
    print(f"Arrêts suivis d'une « touche » ou d'un dégagement enregistrés avant la sortie, puis corner : {arrets_en_corner_apres_touche} ({arrets_en_corner_apres_touche / equipes_matchs:.2f} par équipe et par match)")
    print("\n| Dernier événement avant la sortie du ballon | Camp (vs l'équipe du corner) | Avant-dernier événement | Corners | Part | Par équipe et par match |\n|---|---|---|---|---|---|")
    for (nom, camp, precedent), n in origines.most_common(22):
        print(f"| {nom} | {camp} | {precedent} | {n} | {100.0 * n / corners:.1f} % | {n / equipes_matchs:.2f} |")


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    main(sys.argv[1])
