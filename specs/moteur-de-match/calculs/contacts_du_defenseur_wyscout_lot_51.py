#!/usr/bin/env python3
"""Lot 51 : ce que devient le ballon quand un défenseur ou le gardien le touche près de sa ligne de but (Wyscout ouvert 2017-18, cinq championnats).

Usage (données en lecture seule, lancer hors du dossier des données) :
    python3 -I specs/moteur-de-match/calculs/contacts_du_defenseur_wyscout_lot_51.py /tmp/wyscout

Un CONTACT est un événement E (« Others on the ball / Touch », « Others on the ball / Clearance » ou « Save attempt ») de l'équipe qui défend, dont l'événement
juste avant dans le même match et la même période (P, 4 s au plus avant) est de l'autre équipe : tir (« Shot »), centre (« Pass / Cross » ou « Free Kick / Free kick cross »),
autre passe ou autre. E est PRÈS DE LA LIGNE si son x (0 à 100 dans le sens d'attaque de l'équipe de E ; 0 = sa ligne de but) est de 16 ou moins (16,2 m environ : 16 x 1,05).
Issue de E : l'événement qui suit E (hors fautes et coups de sifflet) est une « Interruption » (le ballon sort), puis le premier « Free Kick » qui suit (90 s au plus) dit où :
« Corner » (le ballon est sorti derrière la ligne de but après le toucher du défenseur), « Throw in » (touche), « Goal kick » (6 mètres : l'attaquant l'avait touché en dernier) ; sinon le
jeu continue (un autre événement suit). Aucune cible : ce sont des repères. Wyscout ne dit pas qui a touché en dernier, seulement l'événement enregistré le plus près : ordre de grandeur.
Pour les dégagements (« Clearance ») près de la ligne : la direction de E vers sa position d'arrivée (positions[1]) : angle avec la perpendiculaire à la ligne de but, distance.
"""
import json
import math
import sys
from collections import Counter, defaultdict

PAYS = ["England", "France", "Germany", "Italy", "Spain"]
LIMITE_X = 16.0  # sur 100 : 16,8 m ; arrondi au centimètre près, 16 x 1,05 = 16,8 m


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return (100 * (c - r) / d, 100 * (c + r) / d)


def ligne(nom, k, n):
    lo, hi = wilson(k, n)
    return "  %-66s %6.1f %% [%5.1f ; %5.1f] (%d sur %d)" % (nom, 100 * k / n if n else 0.0, lo, hi, k, n)


def classe_precedent(p):
    if p["eventName"] == "Shot":
        return "tir"
    if p["subEventName"] in ("Cross", "Free kick cross"):
        return "centre"
    if p["eventName"] == "Pass":
        return "autre passe"
    return "autre"


def classe_contact(e):
    if e["eventName"] == "Save attempt":
        return "arrêt du gardien"
    if e["subEventName"] == "Clearance":
        return "dégagement"
    return "toucher"


def main(dossier):
    equipes_matchs = set()
    contacts = []  # (classe_precedent, classe_contact, issue, angle, longueur)
    for pays in PAYS:
        with open(f"{dossier}/events_{pays}.json", encoding="utf-8") as f:
            evenements = json.load(f)
        evenements.sort(key=lambda e: (e["matchId"], e["matchPeriod"], e["eventSec"]))
        for e in evenements:
            equipes_matchs.add((e["matchId"], e["teamId"]))
        n = len(evenements)
        for i in range(1, n):
            e = evenements[i]
            if not ((e["eventName"] == "Others on the ball" and e["subEventName"] in ("Touch", "Clearance")) or e["eventName"] == "Save attempt"):
                continue
            if not e["positions"]:
                continue
            p = evenements[i - 1]
            if p["matchId"] != e["matchId"] or p["matchPeriod"] != e["matchPeriod"] or p["teamId"] == e["teamId"] or e["eventSec"] - p["eventSec"] > 4.0:
                continue
            if e["positions"][0]["x"] > LIMITE_X:
                continue
            # l'issue : l'événement suivant (hors fautes et coups de sifflet)
            suivant = None
            for j in range(i + 1, min(i + 6, n)):
                s = evenements[j]
                if s["matchId"] != e["matchId"] or s["matchPeriod"] != e["matchPeriod"]:
                    break
                if s["eventName"] in ("Foul", "Offside") or s["subEventName"] == "Whistle":
                    continue
                suivant = j
                break
            issue = "le jeu continue"
            if suivant is not None and evenements[suivant]["eventName"] == "Interruption":
                issue = "sortie (restart inconnu)"
                for k in range(suivant + 1, min(suivant + 12, n)):
                    r = evenements[k]
                    if r["matchId"] != e["matchId"] or r["matchPeriod"] != e["matchPeriod"] or r["eventSec"] - e["eventSec"] > 90.0:
                        break
                    if r["eventName"] == "Free Kick":
                        issue = {"Corner": "corner", "Throw in": "touche", "Goal kick": "six mètres"}.get(r["subEventName"], "sortie (autre remise : " + r["subEventName"] + ")")
                        break
            angle = longueur = None
            if e["subEventName"] == "Clearance" and len(e["positions"]) > 1:
                dx = e["positions"][1]["x"] - e["positions"][0]["x"]
                dy = e["positions"][1]["y"] - e["positions"][0]["y"]
                # x vers l'avant (le long du terrain), y sur la largeur : 0 = droit devant, 90 = parallèle à la ligne de but, 180 = vers la ligne de but
                angle = math.degrees(math.atan2(abs(dy) * 0.68, dx * 1.05))
                longueur = math.hypot(dx * 1.05, dy * 0.68)
            contacts.append((classe_precedent(p), classe_contact(e), issue, angle, longueur))
    n_eq = len(equipes_matchs)
    print("équipes-matchs : %d ; contacts du défenseur (ou du gardien) à 16 %% de sa ligne de but ou moins, juste après un ballon de l'adversaire : %d (%.2f par équipe et par match)" % (n_eq, len(contacts), len(contacts) / n_eq))
    for pc in ("tir", "centre", "autre passe", "autre"):
        for cc in ("arrêt du gardien", "dégagement", "toucher"):
            sous = [c for c in contacts if c[0] == pc and c[1] == cc]
            if not sous:
                continue
            print("\n=== après %s ; %s : %d contacts, %.3f par équipe et par match ===" % (pc, cc, len(sous), len(sous) / n_eq))
            for issue in sorted({c[2] for c in sous}, key=lambda x: -sum(1 for c in sous if c[2] == x)):
                print(ligne(issue, sum(1 for c in sous if c[2] == issue), len(sous)))
            if cc == "dégagement":
                a = sorted(c[3] for c in sous if c[3] is not None)
                lg = sorted(c[4] for c in sous if c[4] is not None)
                if a:
                    print("  angle avec la perpendiculaire à la ligne de but (0 droit devant, 90 le long de la ligne, 180 vers la ligne de but) : quartiles %.0f, %.0f, %.0f degrés ; plus de 135 degrés (vers la ligne de but) : %.1f %% ; longueur médiane %.1f m" % (
                        a[len(a) // 4], a[len(a) // 2], a[3 * len(a) // 4], 100 * sum(1 for v in a if v > 135.0) / len(a), lg[len(lg) // 2]))
    # le total par classe de contact, tous précédents confondus, et la part qui finit en corner
    print("\n=== tous contacts confondus (précédent : tir, centre, autre passe, autre) ===")
    for cc in ("arrêt du gardien", "dégagement", "toucher"):
        sous = [c for c in contacts if c[1] == cc]
        print(ligne("%s : finit en corner" % cc, sum(1 for c in sous if c[2] == "corner"), len(sous)))
    sous = [c for c in contacts if c[0] in ("tir", "centre")]
    print(ligne("après un tir ou un centre, tous contacts : finit en corner", sum(1 for c in sous if c[2] == "corner"), len(sous)))
    print("corners par équipe et par match donnés par ces contacts : %.3f" % (sum(1 for c in contacts if c[2] == "corner") / n_eq))
    return 0


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    sys.exit(main(sys.argv[1]))
