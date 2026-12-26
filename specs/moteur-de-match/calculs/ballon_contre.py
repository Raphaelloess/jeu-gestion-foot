#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Lot 33 : que fait le ballon juste après un contre ? (tir contré, centre contré)

Lit des journaux de match avec trames (jeu/sorties/matchs/match-N.journal.jsonl, SANS --sans-positions) et, pour chaque
ligne « tir » d'issue « contre » et chaque ligne « centre » d'issue « contree » :
  - la vitesse du ballon avant (champ « vitesse » du tir ; pour un centre, la vitesse lue entre deux trames avant le contact) ;
  - la vitesse du ballon au pas qui suit le contact (écart de position entre deux trames, × 10 : un pas = 0,1 s) et sa part de la
    vitesse d'avant ;
  - l'angle entre la direction d'avant et la direction d'après (0 = tout droit, 180 = renvoyé vers l'envoyeur) ;
  - ce qui arrive ensuite : le ballon sort (« ballon_mort » : sortie_de_but, touche), ou l'équipe qui le reprend (« controle »
    ou « possession »), et si c'est un corner.
Sortie : une ligne par cas (CSV sur la sortie standard avec --csv), puis le résumé. Rien n'est jugé.

Usage, depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/ballon_contre.py [--csv] jeu/sorties/matchs/match-1.journal.jsonl [...]
"""
import json
import math
import sys


def lire(chemin):
    trames, evenements = {}, []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            if d.get("type") == "trame":
                trames[d["pas"]] = d
            elif d.get("type") == "evenement":
                evenements.append(d)
    return trames, evenements


def vitesse_entre(trames, p0, p1):
    """Vecteur vitesse (m/s) du ballon entre les trames p0 et p1 (positions au sol, un pas = 0,1 s)."""
    if p0 not in trames or p1 not in trames or p1 == p0:
        return None
    a, b = trames[p0]["ballon"]["position"], trames[p1]["ballon"]["position"]
    k = 10.0 / (p1 - p0)
    return ((b[0] - a[0]) * k, (b[1] - a[1]) * k)


def angle(u, v):
    nu, nv = math.hypot(*u), math.hypot(*v)
    if nu < 1e-9 or nv < 1e-9:
        return None
    c = (u[0] * v[0] + u[1] * v[1]) / (nu * nv)
    return math.degrees(math.acos(max(-1.0, min(1.0, c))))


def suite(evenements, trames, pas):
    """Ce qui arrive au ballon après le contact : (premier événement qui compte, équipe qui le reprend, corner ?)."""
    sortie, repris = None, None
    for e in evenements:
        if e["pas"] <= pas:
            continue
        if e["genre"] == "ballon_mort" and sortie is None and repris is None:
            sortie = e
        if e["genre"] == "remise_en_jeu" and sortie is not None:
            return "sort:%s" % sortie.get("issue"), e.get("sorte"), e["pas"]
        if e["genre"] in ("controle", "possession") and sortie is None:
            return "repris", e.get("equipe"), e["pas"]
        if e["pas"] > pas + 600:
            break
    return "?", None, None


def cas(chemin):
    trames, ev = lire(chemin)
    graine = chemin.split("match-")[-1].split(".")[0]
    sorties = []
    for e in ev:
        if e["genre"] == "tir" and e.get("issue") == "contre":
            contact, avant = e["pas_fin"], e.get("vitesse")
            genre = "tir"
            # direction d'avant : du tireur vers le ballon au contact
            tireur = e["position"]
            distance = None
            if e["pas"] in trames and e.get("contre_par"):
                c = e["contre_par"]
                p = next((j["position"] for j in trames[e["pas"]]["joueurs"][c["equipe"]] if j["numero"] == c["numero"]), None)
                if p is not None:
                    distance = math.hypot(p[0] - tireur[0], p[1] - tireur[1])
            b = trames[contact]["ballon"]["position"] if contact in trames else None
            u = (b[0] - tireur[0], b[1] - tireur[1]) if b else None
        elif e["genre"] == "centre" and e.get("issue") == "contree":
            contact = e["pas_fin"]
            genre = "centre"
            distance = None
            v0 = vitesse_entre(trames, contact - 2, contact - 1)
            u = v0
            # La vitesse d'avant est celle que la ligne « controle » du contreur écrit au contact ; pour une tête, la vitesse entre deux trames.
            toucheur = e["touche_par"]["numero"] if e.get("touche_par") else None
            lu = next((x["vitesse"] for x in ev if x["genre"] == "controle" and x["pas"] == contact and x.get("joueur") == toucheur), None)
            avant = lu if lu is not None else (math.hypot(*v0) if v0 else None)
        else:
            continue
        # Une tête part « au pas suivant » : on lit la vitesse un pas plus tard ; un tir contré ou un contrôle raté part au pas même.
        tete = any(x["genre"] == "tete" and contact - 1 <= x["pas"] <= contact + 1 for x in ev) if genre == "centre" else False
        decalage = 1 if tete else 0
        v1 = vitesse_entre(trames, contact + decalage, contact + decalage + 1)
        apres = math.hypot(*v1) if v1 else None
        sorte, equipe, pas_suite = suite(ev, trames, contact)
        # Un joueur qui prend le ballon au pas même fausse la lecture (le ballon saute à ses pieds) : pas de vitesse lue dans ce cas.
        if sorte == "repris" and pas_suite is not None and pas_suite <= contact + decalage + 1:
            apres, v1 = None, None
        sorties.append({
            "graine": graine, "pas": e["pas"], "contact": contact, "genre": genre if not tete else "centre_tete", "equipe": e["equipe"],
            "avant": avant, "apres": apres, "distance_au_tireur": distance,
            "part": (apres / avant) if avant and apres is not None else None,
            "angle": angle(u, v1) if u and v1 else None,
            "suite": sorte, "reprise_par": equipe, "pas_suite": pas_suite,
        })
    return sorties


def moyenne(xs):
    xs = [x for x in xs if x is not None]
    return sum(xs) / len(xs) if xs else float("nan")


def main(args):
    csv = "--csv" in args
    chemins = [a for a in args if not a.startswith("--")]
    toutes = []
    for c in chemins:
        toutes += cas(c)
    if csv:
        cles = ["graine", "pas", "contact", "genre", "equipe", "avant", "apres", "distance_au_tireur", "part", "angle", "suite", "reprise_par", "pas_suite"]
        print(",".join(cles))
        for r in toutes:
            print(",".join("" if r[k] is None else ("%.2f" % r[k] if isinstance(r[k], float) else str(r[k])) for k in cles))
        return
    for genre in ("tir", "centre", "centre_tete"):
        lot = [r for r in toutes if r["genre"] == genre]
        if not lot:
            continue
        corners = [r for r in lot if r["suite"].startswith("sort:sortie_de_but") and r["reprise_par"] == "corner"]
        print("%s contrés : %d ; vitesse avant %.1f m/s ; après (pas suivant) %.1f m/s ; part gardée %.2f ; angle moyen %.0f degrés ; corners %d ; sorties %d"
              % (genre, len(lot), moyenne([r["avant"] for r in lot]), moyenne([r["apres"] for r in lot]), moyenne([r["part"] for r in lot]),
                 moyenne([r["angle"] for r in lot]), len(corners), sum(1 for r in lot if r["suite"].startswith("sort:"))))


if __name__ == "__main__":
    main(sys.argv[1:])
