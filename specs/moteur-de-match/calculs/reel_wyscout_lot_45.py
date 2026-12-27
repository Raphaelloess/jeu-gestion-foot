#!/usr/bin/env python3
"""Lot 45 : trois repères réels sur les données ouvertes Wyscout 2017-18 (cinq championnats, 1 826 matchs ; licence : voir recherche/statistiques/04).

Usage (données en lecture seule, lancer hors du dossier des données) :
    python3 -I specs/moteur-de-match/calculs/reel_wyscout_lot_45.py /tmp/wyscout

(a) Le dégagement : « Others on the ball / Clearance » (sous-événement 71). Par équipe et par match ; part par tiers (x de départ, 0 à 100, dans le sens
    de l'attaque de l'équipe : tiers défensif x < 33,3) ; précis = tag 1801 ; l'événement suivant du match (hors coups de sifflet et fautes) est à la même équipe
    (le ballon reste), à l'adversaire, ou est une sortie du ballon (« Interruption / Ball out of the field »).
(b) Le tir de première : un « Shot » dont l'événement juste avant, dans le même match et la même période, est une passe de la même équipe par un autre joueur,
    commencée 4 s ou moins avant le tir. Passe aérienne = High pass, Launch, Cross, Head pass ; passe au sol = Simple pass, Smart pass. Précis = tag 1801 ;
    but = tag 101 ; tête = tag 403 (les autres sont des tirs du pied). « Autres tirs » : tous les autres Shot. Aucune distinction du « tir de volée » n'existe
    dans les données : un tir du pied juste après une passe aérienne est la meilleure approximation (HYPOTHÈSE, à lire comme telle).
(c) Le deuxième défenseur : « Duel / Ground defending duel » (les tacles et duels défensifs au sol). Par équipe et par match ; part des duels défensifs dont
    l'événement juste avant (même match, même période, 3 s ou moins) est un duel défensif de la même équipe par un autre joueur (un deuxième joueur s'engage
    sur la même action).
Définitions et intervalles de Wilson à 95 % (même calcul que specs/equilibrage/wilson.py). Rien n'est jugé : ce sont des repères.
"""
import json
import math
import sys
from collections import Counter, defaultdict

PAYS = ["England", "France", "Germany", "Italy", "Spain"]
AERIENNES = ("High pass", "Launch", "Cross", "Head pass")
AU_SOL = ("Simple pass", "Smart pass")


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
    return "  %-62s %6.1f %% [%5.1f ; %5.1f] (%d sur %d)" % (nom, 100 * k / n if n else 0.0, lo, hi, k, n)


def tags(e):
    return {t["id"] for t in e["tags"]}


def tiers(e):
    x = e["positions"][0]["x"]
    return 0 if x < 100 / 3 else (1 if x < 200 / 3 else 2)


def main(dossier):
    equipes_matchs = set()
    degagements = []
    tirs = []
    duels_def = 0
    duels_def_seconds = 0
    duels_def_par_issue = Counter()
    seconds_par_issue = Counter()
    for pays in PAYS:
        with open(f"{dossier}/events_{pays}.json", encoding="utf-8") as f:
            evenements = json.load(f)
        # L'ordre du fichier est celui des matchs puis du temps ; on le garde et on se protège en triant par match, période, temps.
        evenements.sort(key=lambda e: (e["matchId"], e["matchPeriod"], e["eventSec"]))
        for e in evenements:
            equipes_matchs.add((e["matchId"], e["teamId"]))
        for i, e in enumerate(evenements):
            if len(e["positions"]) < 1:
                continue
            nom = e["subEventName"]
            # (a) le dégagement et ce qui vient après
            if nom == "Clearance":
                suivant = None
                for j in range(i + 1, min(i + 6, len(evenements))):
                    s = evenements[j]
                    if s["matchId"] != e["matchId"] or s["matchPeriod"] != e["matchPeriod"]:
                        break
                    if s["eventName"] in ("Foul", "Offside") or s["subEventName"] == "Whistle":
                        continue
                    suivant = s
                    break
                if suivant is None:
                    issue = "aucun"
                elif suivant["eventName"] == "Interruption":
                    issue = "sortie"
                elif suivant["teamId"] == e["teamId"]:
                    issue = "meme_equipe"
                else:
                    issue = "adversaire"
                fin = e["positions"][1] if len(e["positions"]) > 1 else None
                degagements.append((tiers(e), 1801 in tags(e), issue, fin, e["positions"][0]))
            # (b) le tir et la passe qui le précède
            if e["eventName"] == "Shot" and nom == "Shot":
                t = tags(e)
                classe = "autre"
                if i > 0:
                    p = evenements[i - 1]
                    if (p["matchId"] == e["matchId"] and p["matchPeriod"] == e["matchPeriod"] and p["eventName"] == "Pass" and p["teamId"] == e["teamId"]
                            and p["playerId"] != e["playerId"] and 0 <= e["eventSec"] - p["eventSec"] <= 4.0):
                        if p["subEventName"] in AERIENNES:
                            classe = "apres_passe_aerienne"
                        elif p["subEventName"] in AU_SOL:
                            classe = "apres_passe_au_sol"
                        else:
                            classe = "apres_autre_passe"
                tete = 403 in t
                x = e["positions"][0]["x"] * 1.05
                y = (e["positions"][0]["y"] - 50) * 0.68
                distance = math.hypot(105 - x, y)
                tirs.append((classe, tete, 1801 in t, 101 in t, distance))
            # (c) le deuxième défenseur
            if nom == "Ground defending duel":
                duels_def += 1
                t = tags(e)
                issue = "gagne" if 703 in t else ("perdu" if 701 in t else "neutre")
                duels_def_par_issue[issue] += 1
                if i > 0:
                    p = evenements[i - 1]
                    if (p["matchId"] == e["matchId"] and p["matchPeriod"] == e["matchPeriod"] and p["subEventName"] == "Ground defending duel"
                            and p["teamId"] == e["teamId"] and p["playerId"] != e["playerId"] and 0 <= e["eventSec"] - p["eventSec"] <= 3.0):
                        duels_def_seconds += 1
                        seconds_par_issue[issue] += 1
    n_eq = len(equipes_matchs)
    print("équipes-matchs : %d" % n_eq)
    print()
    print("=== (a) le dégagement ===")
    print("dégagements : %d, soit %.2f par équipe et par match" % (len(degagements), len(degagements) / n_eq))
    for k, nom_t in enumerate(("tiers défensif (x < 33,3)", "tiers médian", "tiers offensif")):
        n = sum(1 for d in degagements if d[0] == k)
        print(ligne("part dans le " + nom_t, n, len(degagements)))
    print(ligne("dégagements précis (tag 1801)", sum(1 for d in degagements if d[1]), len(degagements)))
    for issue in ("meme_equipe", "adversaire", "sortie", "aucun"):
        print(ligne("événement suivant : " + issue, sum(1 for d in degagements if d[2] == issue), len(degagements)))
    defensifs = [d for d in degagements if d[0] == 0]
    for issue in ("meme_equipe", "adversaire", "sortie"):
        print(ligne("tiers défensif seul, événement suivant : " + issue, sum(1 for d in defensifs if d[2] == issue), len(defensifs)))
    # La direction du dégagement : où finit le ballon (tiers défensif seul ; y de 0 à 100 = 68 m de large ; x vers le but adverse).
    avec_fin = [d for d in defensifs if d[3] is not None]
    lateral = [abs(d[3]["y"] - 50) * 0.68 for d in avec_fin]
    depart = [abs(d[4]["y"] - 50) * 0.68 for d in avec_fin]
    print("direction, tiers défensif seul (%d dégagements avec un point d'arrivée) :" % len(avec_fin))
    print(ligne("arrivée à 25 m ou plus de l'axe du terrain (près des touches)", sum(1 for v in lateral if v >= 25.0), len(avec_fin)))
    print(ligne("arrivée à 30 m ou plus de l'axe du terrain (touches comprises)", sum(1 for v in lateral if v >= 30.0), len(avec_fin)))
    print(ligne("arrivée plus éloignée de l'axe que le départ", sum(1 for a, b in zip(lateral, depart) if a > b), len(avec_fin)))
    print(ligne("arrivée à 40 m ou plus plus loin du but propre que le départ", sum(1 for d in avec_fin if (d[3]["x"] - d[4]["x"]) * 1.05 >= 40.0), len(avec_fin)))
    gain = sorted((d[3]["x"] - d[4]["x"]) * 1.05 for d in avec_fin)
    print("  gain en longueur du terrain : médiane %.1f m, quartiles %.1f et %.1f m ; écart latéral médian à l'axe : départ %.1f m, arrivée %.1f m" % (
        gain[len(gain) // 2], gain[len(gain) // 4], gain[3 * len(gain) // 4], sorted(depart)[len(depart) // 2], sorted(lateral)[len(lateral) // 2]))
    angles = sorted(math.degrees(math.atan2(abs(d[3]["y"] - d[4]["y"]) * 0.68, (d[3]["x"] - d[4]["x"]) * 1.05)) for d in avec_fin)
    na = len(angles)
    print("  angle du dégagement avec l'axe de la longueur (0 degré : droit devant ; 90 : vers la touche ; plus de 90 : vers l'arrière) : quartiles %.0f, médiane %.0f, %.0f degrés ; plus de 90 degrés : %.1f %%" % (
        angles[na // 4], angles[na // 2], angles[3 * na // 4], 100 * sum(1 for a in angles if a > 90.0) / na))
    print()
    print("=== (b) le tir de première ===")
    print("tirs de jeu : %d, soit %.2f par équipe et par match" % (len(tirs), len(tirs) / n_eq))
    for portee, filtre in (("tous les tirs", lambda d: True), ("tirs du pied à 20 m ou moins du but", lambda d: (not d[1]) and d[4] <= 20.0), ("têtes", lambda d: d[1])):
        sous = [d for d in tirs if filtre(d)]
        print("%s : %d (%.2f par équipe et par match)" % (portee, len(sous), len(sous) / n_eq))
        for classe in ("apres_passe_aerienne", "apres_passe_au_sol", "apres_autre_passe", "autre"):
            x = [d for d in sous if d[0] == classe]
            if not x:
                continue
            print(ligne("  " + classe + " : part des tirs", len(x), len(sous)))
            print(ligne("  " + classe + " : cadrés (tag 1801)", sum(1 for d in x if d[2]), len(x)))
            print(ligne("  " + classe + " : buts (tag 101)", sum(1 for d in x if d[3]), len(x)))
    print()
    print("=== (c) le deuxième défenseur (duels défensifs au sol) ===")
    print("duels défensifs au sol : %d, soit %.2f par équipe et par match" % (duels_def, duels_def / n_eq))
    for issue in ("gagne", "neutre", "perdu"):
        print(ligne("tag " + {"gagne": "703", "neutre": "702", "perdu": "701"}[issue], duels_def_par_issue[issue], duels_def))
    print(ligne("duel précédé, en 3 s ou moins, d'un duel d'un autre défenseur de la même équipe", duels_def_seconds, duels_def))
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1]))
