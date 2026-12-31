#!/usr/bin/env python3
"""Lot 59 : dans le réel (Wyscout ouvert 2017-18, cinq championnats, 1 826 matchs), que fait un joueur qui vient de récupérer le ballon (la « transition ») et avec quel succès ?
Définitions écrites avant les chiffres :
 - un événement « de ballon » : eventName Pass, Shot, Free Kick, Others on the ball (accélération, touche, dégagement) ; les duels, fautes, interruptions et arrêts du gardien ne changent pas le camp qui a le ballon ;
 - une « possession » démarre au premier événement de ballon d'une équipe qui suit un événement de ballon de l'autre équipe (ou le début d'une période) ; elle compte « l'âge » de chaque événement : secondes depuis ce démarrage ;
   les possessions qui démarrent sur un coup franc, une touche, un corner, un six mètres, un coup d'envoi ou un penalty (sous-événements Free kick, Throw in, Corner, Goal kick, Kick off, Penalty) ne sont pas des récupérations
   de ballon : elles sont écartées de la comparaison « récupération » ;
 - passe : eventName Pass ; précise : tag 1801, ratée : tag 1802 (« Accurate », « Not accurate ») ; « contre-attaque » : tag 1901 (« Counter attack ») sur l'événement ;
 - avance en mètres : (x d'arrivée − x de départ) × 1,05 (les positions sont en pour cent de la longueur, l'équipe attaque vers x = 100) ; passe « vers l'avant » : avance de plus de 2 m ;
 - « conduite » : sous-événement « Acceleration » (le joueur emmène le ballon) ; « dribble » : « Ground attacking duel » du joueur.
Sorties : (1) réussite des passes selon l'âge dans la possession (récupérations seulement) et pour les passes taguées contre-attaque ; (2) part des gestes avec ballon (passe, conduite, dribble, tir) selon l'âge ;
(3) durée des suites taguées contre-attaque ; (4) la réussite des passes taguées contre-attaque selon la longueur et l'avance.
Usage : python3 -I contre_attaque_wyscout_lot_59.py DOSSIER   (DOSSIER contient events_England.json, ...)
"""
import json
import math
import os
import sys

CHAMPIONNATS = ["England", "France", "Germany", "Italy", "Spain"]
BALLON = {"Pass", "Shot", "Free Kick", "Others on the ball"}
REPRISES = {"Free kick", "Throw in", "Corner", "Goal kick", "Kick off", "Penalty", "Free Kick", "Free kick shot"}
CLASSES_D_AGE = [("0 à 4 s", 0.0, 4.0), ("4 à 8 s", 4.0, 8.0), ("8 à 15 s", 8.0, 15.0), ("15 s et plus", 15.0, 1e9)]


def wilson(k, n):
    if n == 0:
        return (float("nan"), float("nan"))
    z = 1.96
    p = k / n
    d = 1 + z * z / n
    c = (p + z * z / (2 * n)) / d
    h = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / d
    return (c - h, c + h)


def pc(k, n):
    if n == 0:
        return "sans objet (0 cas)"
    lo, hi = wilson(k, n)
    return "%.1f %% [%.1f ; %.1f] (%d sur %d)" % (100.0 * k / n, 100 * lo, 100 * hi, k, n)


def tags(e):
    return {t["id"] for t in e["tags"]}


def geste(e):
    n, s = e["eventName"], e["subEventName"]
    if n == "Pass":
        return "passe"
    if n == "Shot":
        return "tir"
    if n == "Others on the ball" and s == "Acceleration":
        return "conduite"
    if n == "Duel" and s == "Ground attacking duel":
        return "dribble"
    return None


def main(dossier):
    # passes[(classe)] = [n, precises] ; gestes[classe][geste] = n
    passes_age = {c[0]: [0, 0] for c in CLASSES_D_AGE}
    passes_tout = [0, 0]
    passes_contre = [0, 0]
    passes_hors_contre = [0, 0]
    gestes_age = {c[0]: {} for c in CLASSES_D_AGE}
    gestes_contre, gestes_hors = {}, {}
    suites = []
    longueur_contre = {"moins de 10 m": [0, 0], "10 à 20 m": [0, 0], "20 à 30 m": [0, 0], "30 m et plus": [0, 0]}
    avance_contre = {"vers l'arrière ou sur place": [0, 0], "avance de 2 à 15 m": [0, 0], "avance de 15 m et plus": [0, 0]}
    recup_passes_avant = [0, 0]
    autres_passes_avant = [0, 0]
    matchs = 0
    for champ in CHAMPIONNATS:
        events = json.load(open(os.path.join(dossier, f"events_{champ}.json"), encoding="utf-8"))
        par_match = {}
        for e in events:
            par_match.setdefault(e["matchId"], []).append(e)
        for ev in par_match.values():
            matchs += 1
            equipe_courante, debut, periode, recuperation = None, 0.0, None, False
            suite = None
            for e in ev:
                nom = e["eventName"]
                t = tags(e)
                contre = 1901 in t
                # les suites taguées contre-attaque : même équipe, écart de 6 s ou moins entre deux événements taguées
                if contre:
                    if suite and suite[0] == e["teamId"] and e["matchPeriod"] == suite[3] and e["eventSec"] - suite[2] <= 6.0:
                        suite[2] = e["eventSec"]
                    else:
                        if suite:
                            suites.append(suite[2] - suite[1])
                        suite = [e["teamId"], e["eventSec"], e["eventSec"], e["matchPeriod"]]
                if nom not in BALLON and not (nom == "Duel" and geste(e)):
                    continue
                if nom in BALLON:
                    if e["teamId"] != equipe_courante or e["matchPeriod"] != periode:
                        equipe_courante, debut, periode = e["teamId"], e["eventSec"], e["matchPeriod"]
                        recuperation = e["subEventName"] not in REPRISES
                age = e["eventSec"] - debut
                g = geste(e)
                if g is None:
                    continue
                if nom == "Duel" and e["teamId"] != equipe_courante:
                    continue
                # (2) gestes selon l'âge, récupérations seulement
                if recuperation:
                    for c, a, b in CLASSES_D_AGE:
                        if a <= age < b:
                            gestes_age[c][g] = gestes_age[c].get(g, 0) + 1
                d = gestes_contre if contre else gestes_hors
                d[g] = d.get(g, 0) + 1
                if g != "passe":
                    continue
                precise = 1801 in t
                rate = 1802 in t
                if not (precise or rate):
                    continue
                passes_tout[0] += 1
                passes_tout[1] += 1 if precise else 0
                cible = passes_contre if contre else passes_hors_contre
                cible[0] += 1
                cible[1] += 1 if precise else 0
                p = e["positions"]
                avance = (p[1]["x"] - p[0]["x"]) * 1.05 if len(p) >= 2 else None
                if recuperation:
                    for c, a, b in CLASSES_D_AGE:
                        if a <= age < b:
                            passes_age[c][0] += 1
                            passes_age[c][1] += 1 if precise else 0
                    if avance is not None:
                        cible2 = recup_passes_avant if age < 8.0 else autres_passes_avant
                        cible2[0] += 1
                        cible2[1] += 1 if avance > 2.0 else 0
                if contre and len(p) >= 2:
                    lg = math.hypot((p[1]["x"] - p[0]["x"]) * 1.05, (p[1]["y"] - p[0]["y"]) * 0.68)
                    k = "moins de 10 m" if lg < 10 else "10 à 20 m" if lg < 20 else "20 à 30 m" if lg < 30 else "30 m et plus"
                    longueur_contre[k][0] += 1
                    longueur_contre[k][1] += 1 if precise else 0
                    k2 = "vers l'arrière ou sur place" if avance <= 2.0 else "avance de 2 à 15 m" if avance < 15.0 else "avance de 15 m et plus"
                    avance_contre[k2][0] += 1
                    avance_contre[k2][1] += 1 if precise else 0
            if suite:
                suites.append(suite[2] - suite[1])
    print("Wyscout ouvert 2017-18 : %d matchs" % matchs)
    print("\n(1) Réussite des passes (précises sur précises + ratées)")
    print("  toutes les passes : " + pc(passes_tout[1], passes_tout[0]))
    print("  taguées contre-attaque (1901) : " + pc(passes_contre[1], passes_contre[0]))
    print("  non taguées : " + pc(passes_hors_contre[1], passes_hors_contre[0]))
    print("  selon l'âge dans la possession (récupérations de ballon seulement, hors coups de pied arrêtés) :")
    for c, a, b in CLASSES_D_AGE:
        print("    %-14s %s" % (c, pc(passes_age[c][1], passes_age[c][0])))
    print("  part des passes vers l'avant (avance de plus de 2 m) : récupération, âge de moins de 8 s " + pc(recup_passes_avant[1], recup_passes_avant[0])
          + " ; plus tard " + pc(autres_passes_avant[1], autres_passes_avant[0]))
    print("\n(2) Part des gestes avec ballon selon l'âge dans la possession (récupérations seulement ; passe, conduite = « Acceleration », dribble = duel d'attaque au sol, tir)")
    for c, a, b in CLASSES_D_AGE:
        d = gestes_age[c]
        n = sum(d.values())
        print("    %-14s %s (n = %d)" % (c, " ; ".join("%s %.1f %%" % (g, 100.0 * d.get(g, 0) / n) for g in ("passe", "conduite", "dribble", "tir")), n))
    for nom, d in (("taguées contre-attaque", gestes_contre), ("non taguées", gestes_hors)):
        n = sum(d.values())
        print("    %-22s %s (n = %d)" % (nom, " ; ".join("%s %.1f %%" % (g, 100.0 * d.get(g, 0) / n) for g in ("passe", "conduite", "dribble", "tir")), n))
    print("\n(3) Durée des suites d'événements taguées contre-attaque (même équipe, 6 s ou moins entre deux) : %d suites" % len(suites))
    suites.sort()
    if suites:
        for q in (0.25, 0.5, 0.75, 0.9):
            print("    centile %d : %.1f s" % (int(100 * q), suites[int(q * (len(suites) - 1))]))
    print("\n(4) Passes taguées contre-attaque : réussite selon la longueur et l'avance")
    for k, (n, kk) in longueur_contre.items():
        print("    %-30s %s" % (k, pc(kk, n)))
    for k, (n, kk) in avance_contre.items():
        print("    %-30s %s" % (k, pc(kk, n)))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "/tmp/wyscout")
