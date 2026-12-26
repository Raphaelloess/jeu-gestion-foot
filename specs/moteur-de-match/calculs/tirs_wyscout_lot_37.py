#!/usr/bin/env python3
"""Lot 37 : les tirs réels (Wyscout ouvert, 2017-18, cinq championnats ; licence CC BY 4.0, fiche 09) pour comparer au moteur.

Usage : python3 -I specs/moteur-de-match/calculs/tirs_wyscout_lot_37.py /tmp/wyscout > sortie.txt
(le dossier contient events_England.json, events_France.json, events_Germany.json, events_Italy.json, events_Spain.json)

Mesures (par équipe et par match, ou parts de tirs) : tirs hors penaltys, part contrée (tag 2101), part cadrée (1801 ou but 101),
part prise de la surface (x >= 83, 21 <= y <= 79 : surface de 16,5 m sur 105 et de 40,3 m sur 68), type de l'événement de la même équipe
qui précède le tir (passe, duel, autre), délai entre le début de cet événement et le tir, et la part des tirs pris dans les
3 s qui suivent le début d'une passe d'un coéquipier. Positions de 0 à 100 ; x vers le but attaqué.
Réserve : l'heure d'un événement Wyscout est celle de son début ; le délai passe-tir contient donc le vol de la passe.
"""
import json
import sys
from collections import Counter, defaultdict

DOSSIER = sys.argv[1] if len(sys.argv) > 1 else "/tmp/wyscout"
FICHIERS = ["England", "France", "Germany", "Italy", "Spain"]


def tags(e):
    return {t["id"] for t in e["tags"]}


def en_surface(x, y):
    return x >= 100 - 16.5 / 105 * 100 and 50 - 20.16 / 68 * 100 <= y <= 50 + 20.16 / 68 * 100


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * (p * (1 - p) / n + z * z / (4 * n * n)) ** 0.5
    return (100 * (c - r) / d, 100 * (c + r) / d)


def main():
    matchs = set()
    n = Counter()
    delais = defaultdict(list)
    for nom in FICHIERS:
        events = json.load(open(f"{DOSSIER}/events_{nom}.json"))
        par_match = defaultdict(list)
        for e in events:
            par_match[e["matchId"]].append(e)
        for mid, evs in par_match.items():
            matchs.add(mid)
            evs.sort(key=lambda e: ({"1H": 0, "2H": 1, "E1": 2, "E2": 3, "P": 4}.get(e["matchPeriod"], 5), e["eventSec"]))
            for i, e in enumerate(evs):
                if e["eventId"] != 10:
                    continue
                t = tags(e)
                x, y = e["positions"][0]["x"], e["positions"][0]["y"]
                zone = "surface" if en_surface(x, y) else "dehors"
                n["tirs"] += 1
                n["tirs_" + zone] += 1
                if 2101 in t:
                    n["contres"] += 1
                    n["contres_" + zone] += 1
                if 101 in t or 1801 in t:
                    n["cadres"] += 1
                if 101 in t:
                    n["buts"] += 1
                # événement précédent de la même équipe (au plus 10 s avant)
                prev = None
                for j in range(i - 1, max(i - 8, -1), -1):
                    p = evs[j]
                    if p["matchPeriod"] != e["matchPeriod"]:
                        break
                    if p["teamId"] == e["teamId"]:
                        prev = p
                        break
                if prev is None:
                    n["sans_precedent"] += 1
                    continue
                dt = e["eventSec"] - prev["eventSec"]
                if prev["eventId"] == 8 and prev["playerId"] != e["playerId"]:
                    kind = "passe_d_un_partenaire"
                elif prev["eventId"] == 8:
                    kind = "passe_du_meme_joueur"
                else:
                    kind = "autre_" + prev["eventName"]
                n["prec_" + kind] += 1
                if kind == "passe_d_un_partenaire":
                    delais[zone].append(dt)
                    if dt <= 3.0:
                        n["passe_d_un_partenaire_3s"] += 1
    m = len(matchs)
    print(f"{m} matchs, {n['tirs']} tirs (tous types, penaltys compris), {n['tirs'] / m / 2:.2f} par équipe et par match")
    for cle in ("surface", "dehors"):
        print(f"tirs pris {cle} : {n['tirs_' + cle]} ({100 * n['tirs_' + cle] / n['tirs']:.1f} %)")
    lo, hi = wilson(n["contres"], n["tirs"])
    print(f"contrés (tag 2101) : {n['contres']} ({100 * n['contres'] / n['tirs']:.1f} % [{lo:.1f} ; {hi:.1f}]), par équipe et par match {n['contres'] / m / 2:.2f}")
    for cle in ("surface", "dehors"):
        lo, hi = wilson(n["contres_" + cle], n["tirs_" + cle])
        print(f"  contrés parmi les tirs {cle} : {100 * n['contres_' + cle] / n['tirs_' + cle]:.1f} % [{lo:.1f} ; {hi:.1f}]")
    print(f"cadrés (but ou 1801) : {100 * n['cadres'] / n['tirs']:.1f} % ; buts : {n['buts'] / m / 2:.2f} par équipe et par match")
    tot = sum(v for k, v in n.items() if k.startswith("prec_")) + n["sans_precedent"]
    print("Événement de la même équipe qui précède le tir (parts de tous les tirs) :")
    for k, v in sorted(n.items(), key=lambda kv: -kv[1]):
        if k.startswith("prec_"):
            print(f"  {k[5:]} : {v} ({100 * v / tot:.1f} %)")
    print(f"  aucun dans les 7 événements précédents : {n['sans_precedent']}")
    for z in ("surface", "dehors"):
        d = sorted(delais[z])
        if d:
            print(f"Délai début de la passe du partenaire -> tir, tirs pris {z} ({len(d)}) : médiane {d[len(d) // 2]:.1f} s, "
                  f"quartiles {d[len(d) // 4]:.1f} et {d[3 * len(d) // 4]:.1f}, 90e centile {d[int(0.9 * len(d))]:.1f}")
    for z in ("surface", "dehors"):
        d = delais[z]
        bornes = [1.0, 1.5, 2.0, 3.0, 5.0]
        parts = []
        bas = 0.0
        for b in bornes:
            parts.append(f"{bas:g} à {b:g} s : {100 * sum(1 for x in d if bas < x <= b) / len(d):.1f} %")
            bas = b
        print(f"Délai passe-tir, parts, tirs pris {z} : jusqu'à 1 s : {100 * sum(1 for x in d if x <= 1.0) / len(d):.1f} % ; " + " ; ".join(parts[1:]))
    print(f"Part des tirs pris dans les 3 s après le début d'une passe d'un partenaire : {100 * n['passe_d_un_partenaire_3s'] / n['tirs']:.1f} %")


main()
