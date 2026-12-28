#!/usr/bin/env python3
"""Lot 47 : que fait l'équipe qui a le ballon à moins de 35 m du but, action par action ? Réel et moteur, même définition, aucune cible.
Et les passes hautes de moins de 20 m : où sont-elles jouées dans le réel ?

Usage (lancer hors du dossier des données, données en lecture seule) :
  python3 -I specs/moteur-de-match/calculs/actions_dans_la_zone_lot_47.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/actions_dans_la_zone_lot_47.py moteur journal1.jsonl [journal2.jsonl ...]

Les événements sont ceux de sequences_dans_la_zone_lot_47.py (mêmes lectures du réel et du moteur, mêmes remises exclues). Pour chaque BANDE de distance du POINT DE DÉPART au centre du but
attaqué (moins de 11 m, 11 à 18 m, 18 à 25 m, 25 à 35 m), par équipe et par match :
  - passes (sans les centres), centres, tirs ; part des tirs parmi les passes, centres et tirs qui partent de la bande ;
  - passes selon la direction (gain de distance au but : plus de 10 m = avant, moins de 10 m en arrière = retrait, entre les deux = latérale), la longueur (moins de 10 m, 10 à 20 m, 20 m et plus),
    la trajectoire (réel : « High pass », « Launch », « Head pass » = haute ; le reste = sol ; moteur : « lobee » / « sol ») et la réussite.
Puis, pour les passes HAUTES de moins de 20 m (sans les centres) : combien par équipe et par match, depuis quelle bande, arrivée dans la surface de réparation, direction, réussite, sous-type.
Surface de réparation : x du point d'arrivée à 16,5 m ou moins de la ligne de but et y à 20,16 m ou moins de l'axe. Les positions des défenseurs ne sont PAS dans les données du réel :
« au-dessus du défenseur » et « dans le dos de la défense » ne se mesurent pas ici.
"""
import json
import math
import sys
from collections import defaultdict

sys.path.insert(0, __file__.rsplit("/", 1)[0])
from sequences_dans_la_zone_lot_47 import FICHIERS, evenements_moteur, evenements_reel, dist_but  # noqa: E402

BANDES = [(0, 11, "moins de 11 m"), (11, 18, "11 a 18 m"), (18, 25, "18 a 25 m"), (25, 35, "25 a 35 m")]


def bande(d):
    for lo, hi, nom in BANDES:
        if lo <= d < hi:
            return nom
    return None


def direction(e):
    gain = dist_but(e["x0"], e["y0"]) - dist_but(e["x1"], e["y1"])
    return "avant" if gain > 10 else ("retrait" if gain < -10 else "laterale")


def longueur(e):
    d = math.hypot(e["x1"] - e["x0"], e["y1"] - e["y0"])
    return "moins de 10 m" if d < 10 else ("10 a 20 m" if d < 20 else "20 m et plus")


def dans_la_surface(e):
    return 52.5 - e["x1"] <= 16.5 and abs(e["y1"]) <= 20.16


def lire(evenements_par_periode, c, hautes):
    for evs in evenements_par_periode:
        for e in evs:
            if e["genre"] not in ("passe", "tir"):
                continue
            b = bande(dist_but(e["x0"], e["y0"]))
            if b is None:
                continue
            if e["genre"] == "tir":
                c[(b, "tir")] += 1
                continue
            if e["centre"]:
                c[(b, "centre")] += 1
                continue
            c[(b, "passe")] += 1
            c[(b, "passe_reussie")] += 1 if e["ok"] else 0
            for cle in (("dir", direction(e)), ("long", longueur(e)), ("traj", e["traj"] or "?")):
                c[(b,) + cle] += 1
                c[(b,) + cle + ("reussie",)] += 1 if e["ok"] else 0
            if e["traj"] == "lobee" and math.hypot(e["x1"] - e["x0"], e["y1"] - e["y0"]) < 20.0:
                hautes.append(e)


def afficher(titre, c, hautes, equipes_matchs):
    print(titre)
    print("bande de depart ; passes ; centres ; tirs ; part des tirs ; passes reussies ; passes avant / laterales / retrait (par equipe et par match)")
    for lo, hi, nom in BANDES:
        p, ce, t = c[(nom, "passe")], c[(nom, "centre")], c[(nom, "tir")]
        tot = p + ce + t
        d = [c[(nom, "dir", k)] for k in ("avant", "laterale", "retrait")]
        r = 100 * c[(nom, "passe_reussie")] / max(p, 1)
        print(f"{nom} ; {p / equipes_matchs:.2f} ; {ce / equipes_matchs:.2f} ; {t / equipes_matchs:.2f} ; {100 * t / max(tot, 1):.1f} % ; {r:.1f} % ; "
              f"{d[0] / equipes_matchs:.2f} / {d[1] / equipes_matchs:.2f} / {d[2] / equipes_matchs:.2f}")
    print("passes selon la longueur, par bande de depart (par equipe et par match ; reussite) :")
    for lo, hi, nom in BANDES:
        morceaux = []
        for k in ("moins de 10 m", "10 a 20 m", "20 m et plus"):
            n = c[(nom, "long", k)]
            morceaux.append(f"{k} {n / equipes_matchs:.2f} ({100 * c[(nom, 'long', k, 'reussie')] / max(n, 1):.1f} %)")
        print(f"  {nom} : " + " ; ".join(morceaux))
    print("part des passes hautes (toutes longueurs) par bande :")
    for lo, hi, nom in BANDES:
        n = c[(nom, "traj", "lobee")]
        print(f"  {nom} : {n / equipes_matchs:.2f} par equipe et par match, {100 * n / max(c[(nom, 'passe')], 1):.1f} % des passes, reussite {100 * c[(nom, 'traj', 'lobee', 'reussie')] / max(n, 1):.1f} %")
    n = len(hautes)
    print(f"passes hautes de moins de 20 m (hors centres), de moins de 35 m du but : {n / equipes_matchs:.2f} par equipe et par match ; reussies {100 * sum(1 for e in hautes if e['ok']) / max(n, 1):.1f} %")
    if n:
        print(f"  arrivee dans la surface : {100 * sum(1 for e in hautes if dans_la_surface(e)) / n:.1f} % ; direction : "
              + ", ".join(f"{k} {100 * sum(1 for e in hautes if direction(e) == k) / n:.1f} %" for k in ("avant", "laterale", "retrait")))
        sous = defaultdict(int)
        for e in hautes:
            sous[e.get("sous", "?")] += 1
        if "sous" in hautes[0]:
            print("  sous-types : " + ", ".join(f"{k} {100 * v / n:.1f} %" for k, v in sorted(sous.items())))


def reel(dossier):
    c, hautes, matchs = defaultdict(int), [], 0
    for nom in FICHIERS:
        par_match = defaultdict(list)
        for e in json.load(open(f"{dossier}/events_{nom}.json")):
            par_match[(e["matchId"], e["matchPeriod"])].append(e)
        matchs += len({m for m, _ in par_match})
        for (m, p), evs in par_match.items():
            if p not in ("1H", "2H"):
                continue
            evs.sort(key=lambda e: (e["eventSec"], e["id"]))
            norm = evenements_reel(evs)
            lire([norm], c, hautes)
    afficher(f"REEL : {matchs} matchs Wyscout", c, hautes, 2 * matchs)


def passes_hautes_reel(dossier):
    """Toutes les passes hautes réelles de moins de 20 m (sans les centres), tous endroits du terrain : sous-type, bande de départ, arrivée dans la surface, réussite."""
    sous_types = defaultdict(lambda: [0, 0])
    par_bande = defaultdict(lambda: [0, 0])
    total_passes, matchs = 0, set()
    for nom in FICHIERS:
        for e in json.load(open(f"{dossier}/events_{nom}.json")):
            matchs.add(e["matchId"])
            if e["eventId"] != 8 or e["subEventName"] in ("Cross", "Corner", "Throw in", "Goal kick", "Free Kick", "Free kick", "Goalkeeper leaving line", "Hand pass") or len(e["positions"]) < 2:
                continue
            tags = {a["id"] for a in e["tags"]}
            if 1801 not in tags and 1802 not in tags:
                continue
            total_passes += 1
            (x0, y0), (x1, y1) = [((p["x"] - 50) * 1.05, (p["y"] - 50) * 0.68) for p in e["positions"][:2]]
            if math.hypot(x1 - x0, y1 - y0) >= 20.0 or e["subEventName"] not in ("High pass", "Launch", "Head pass"):
                continue
            d0 = dist_but(x0, y0)
            b = "moins de 25 m" if d0 < 25 else ("25 a 35 m" if d0 < 35 else ("35 m et plus, camp adverse" if x0 > 0 else "camp propre"))
            sous_types[e["subEventName"]][0] += 1 if 1801 in tags else 0
            sous_types[e["subEventName"]][1] += 1
            par_bande[b][0] += 1 if 1801 in tags else 0
            par_bande[b][1] += 1
    em = 2 * len(matchs)
    n = sum(v[1] for v in sous_types.values())
    print(f"REEL : {len(matchs)} matchs Wyscout, passes hautes de moins de 20 m (sans centres, hors remises) : {n / em:.2f} par equipe et par match = {100 * n / total_passes:.1f} % des {total_passes / em:.1f} passes")
    for k, v in sorted(sous_types.items()):
        print(f"  {k} : {v[1] / em:.2f} par equipe et par match, reussies {100 * v[0] / v[1]:.1f} %")
    for k, v in sorted(par_bande.items()):
        print(f"  depart {k} : {v[1] / em:.2f} par equipe et par match, reussies {100 * v[0] / v[1]:.1f} %")


def moteur(chemins):
    c, hautes = defaultdict(int), []
    for chemin in chemins:
        lire(evenements_moteur(chemin), c, hautes)
    afficher(f"MOTEUR : {len(chemins)} matchs", c, hautes, 2 * len(chemins))


if __name__ == "__main__":
    if len(sys.argv) == 3 and sys.argv[1] == "reel":
        reel(sys.argv[2])
        passes_hautes_reel(sys.argv[2])
    elif len(sys.argv) >= 3 and sys.argv[1] == "moteur":
        moteur(sys.argv[2:])
    else:
        print(__doc__)
