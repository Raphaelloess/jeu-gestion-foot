#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Lot 34 : que font les têtes de dégagement et les ballons repoussés par le gardien ?

Lit des journaux de match AVEC trames (jeu/sorties/matchs/match-N.journal.jsonl, sans --sans-positions) et écrit une ligne par cas :
  - « tete_degagement » : chaque ligne « tete » d'issue « degagement » (R110/R111 : tête jouée dans la zone de danger) ;
  - « arret_repousse » : chaque ligne « arret » d'issue « repousse » (R204) ;
  - « arret_capte » : chaque ligne « arret » d'issue « capte » (pour la part captée).
Mesures (le pas dure 0,1 s ; la vitesse est lue entre deux trames du ballon, × 10) :
  - v_avant : vitesse au sol du ballon à l'arrivée (trame du contact moins la trame d'avant : sous-estimée, le contact a lieu en cours de pas) ;
  - elan : vitesse du joueur au contact (sa position à la trame du contact moins celle d'avant, × 10) ; v_apres : au pas suivant le contact ;
  - angle_retour : angle entre la direction de sortie et « d'où vient le ballon » (0 = renvoyé d'où il vient, 180 = il continue tout droit) ;
  - angle_avant : angle entre la direction de sortie et le sens d'attaque de l'équipe qui dégage (0 = vers l'avant, 90 = sur le côté,
    180 = vers son propre but) ; pour un arrêt : angle entre la sortie et l'axe « s'éloigner de la ligne de but du gardien » ;
  - hauteur : hauteur du contact (têtes) ; sommet : hauteur maximale du ballon dans les 3 s qui suivent ; portee : distance au sol, du
    contact au premier retour du ballon à 0 m ;
  - destination : « sort:<issue> » si le ballon sort du terrain avant qu'un joueur le touche (« sortie_de_but » = derrière une ligne de
    fond, « touche »), sinon « reprise:<équipe qui le touche en premier> » ; « corner » = 1 si la remise qui suit la sortie est un corner.
Le sens d'attaque est lu dans « debut_de_periode » (jamais coupé à un pas fixe).

Usage, depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/tetes_de_degagement.py [--csv] journal1.jsonl journal2.jsonl ...
Le nom de chaque journal doit finir par « -N.jsonl » ou « match-N.journal.jsonl » (N : la graine).
"""
import json
import math
import re
import sys

TOUCHES = ("controle", "tete", "passe", "centre", "tir", "degagement", "arret", "duel", "possession")


def lire(chemin):
    ballon, evenements, sens, joueurs = {}, [], {}, {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if '"type":"trame"' in ligne[:20]:
                d = json.loads(ligne)
                ballon[d["pas"]] = (d["ballon"]["position"][0], d["ballon"]["position"][1], d["ballon"]["hauteur"])
                joueurs[d["pas"]] = {(eq, j["numero"]): j["position"] for eq in ("A", "B") for j in d["joueurs"][eq]}
            else:
                d = json.loads(ligne)
                if d.get("type") != "evenement":
                    continue
                evenements.append(d)
    return ballon, evenements, joueurs


def vitesse(ballon, p0, p1):
    if p0 not in ballon or p1 not in ballon:
        return None
    k = 10.0 / (p1 - p0)
    return ((ballon[p1][0] - ballon[p0][0]) * k, (ballon[p1][1] - ballon[p0][1]) * k)


def angle(u, v):
    nu, nv = math.hypot(*u), math.hypot(*v)
    if nu < 1e-9 or nv < 1e-9:
        return None
    c = (u[0] * v[0] + u[1] * v[1]) / (nu * nv)
    return math.degrees(math.acos(max(-1.0, min(1.0, c))))


def destination(evenements, depart, pas, joueur, equipe):
    """(destination, corner) : ce qui arrive au ballon après le geste du joueur « joueur » de « equipe » au pas « pas »."""
    for i in range(depart, len(evenements)):
        e = evenements[i]
        if e["pas"] <= pas:
            continue
        if e["pas"] > pas + 150:
            break
        if e["genre"] == "ballon_mort":
            corner = 0
            for e2 in evenements[i + 1:]:
                if e2["pas"] > e["pas"] + 400:
                    break
                if e2["genre"] == "remise_en_jeu":
                    corner = 1 if e2.get("sorte") == "corner" else 0
                    break
            return "sort:%s" % e.get("issue"), corner
        if e["genre"] in TOUCHES and e.get("equipe") and e["pas"] > pas:
            return "reprise:%s" % ("meme_equipe" if e["equipe"] == equipe else "adversaire"), 0
    return "?", 0


def cas(chemin):
    m = re.search(r"(\d+)(?:\.journal)?\.jsonl$", chemin)
    graine = m.group(1) if m else "?"
    ballon, ev, joueurs = lire(chemin)
    sens = {}
    for e in ev:
        if e["genre"] == "debut_de_periode":
            sens = e["sens"]
            e["_sens"] = sens
    lignes = []
    sens = {}
    for i, e in enumerate(ev):
        if e["genre"] == "debut_de_periode":
            sens = e["sens"]
            continue
        pas = e["pas"]
        if e["genre"] == "tete" and e.get("issue") == "degagement":
            sorte = "tete_degagement"
        elif e["genre"] == "arret" and e.get("issue") in ("repousse", "capte"):
            sorte = "arret_" + e["issue"]
        else:
            continue
        s = sens.get(e["equipe"], 1)
        # L'élan : la vitesse du joueur qui touche le ballon, lue entre la trame d'avant et celle du contact (ses positions).
        elan = None
        cle = (e["equipe"], e.get("joueur"))
        if pas - 1 in joueurs and pas in joueurs and cle in joueurs[pas] and cle in joueurs[pas - 1]:
            a, b = joueurs[pas - 1][cle], joueurs[pas][cle]
            elan = math.hypot(b[0] - a[0], b[1] - a[1]) * 10.0
        v_avant = vitesse(ballon, pas - 1, pas)
        v_apres = vitesse(ballon, pas, pas + 1)
        # Un ballon qui vient d'une frappe en l'air se lit sur la trame d'avant ; un ballon au sol à l'arrêt n'a pas de direction.
        n_av = math.hypot(*v_avant) if v_avant else None
        n_ap = math.hypot(*v_apres) if v_apres else None
        retour = angle((-v_avant[0], -v_avant[1]), v_apres) if v_avant and v_apres else None
        if sorte == "tete_degagement":
            axe = (float(s), 0.0)
        else:
            # le gardien s'éloigne de sa ligne de but : le but du gardien est du côté de sa position
            axe = (-1.0 if e["position"][0] > 0 else 1.0, 0.0)
        a_avant = angle(axe, v_apres) if v_apres else None
        sommet, portee = None, None
        if pas in ballon:
            hs = [ballon[p][2] for p in range(pas, pas + 31) if p in ballon]
            sommet = max(hs) if hs else None
            # Le premier retour au sol : la trame où la hauteur cesse de baisser (premier rebond) ou touche 0 m.
            for p in range(pas + 3, pas + 80):
                if p in ballon and p + 1 in ballon and (ballon[p][2] <= 0.0 or (ballon[p][2] <= ballon[p - 1][2] and ballon[p + 1][2] > ballon[p][2])):
                    portee = math.hypot(ballon[p][0] - ballon[pas][0], ballon[p][1] - ballon[pas][1])
                    break
        dest, corner = destination(ev, i + 1, pas, e.get("joueur"), e["equipe"])
        lignes.append({
            "graine": graine, "pas": pas, "minute": "%02d:%02d" % divmod(pas // 10, 60), "sorte": sorte, "equipe": e["equipe"], "joueur": e.get("joueur"),
            "x": e["position"][0], "y": e["position"][1], "duel": e.get("duel"), "hauteur": e.get("hauteur"),
            "v_avant": n_av, "elan": elan, "v_apres": n_ap, "angle_retour": retour, "angle_avant": a_avant, "sommet": sommet, "portee": portee,
            "destination": dest, "corner": corner,
        })
    return lignes


COLONNES = ["graine", "pas", "minute", "sorte", "equipe", "joueur", "x", "y", "duel", "hauteur", "v_avant", "elan", "v_apres", "angle_retour",
            "angle_avant", "sommet", "portee", "destination", "corner"]


def f(x):
    return "" if x is None else ("%.2f" % x if isinstance(x, float) else str(x))


def quantiles(xs):
    xs = sorted(x for x in xs if x is not None)
    if not xs:
        return "aucun cas"
    def q(p):
        return xs[min(len(xs) - 1, int(p * len(xs)))]
    return "n=%d  moy %.1f  écart-type %.1f  min %.1f  q25 %.1f  méd %.1f  q75 %.1f  max %.1f" % (
        len(xs), sum(xs) / len(xs), math.sqrt(sum((x - sum(xs) / len(xs)) ** 2 for x in xs) / len(xs)), xs[0], q(0.25), q(0.5), q(0.75), xs[-1])


def part(xs, borne_basse, borne_haute):
    xs = [x for x in xs if x is not None]
    if not xs:
        return "aucun cas"
    n = sum(1 for x in xs if borne_basse <= x < borne_haute)
    return "%d sur %d" % (n, len(xs))


def resume(toutes):
    for sorte in ("tete_degagement", "arret_repousse", "arret_capte"):
        L = [c for c in toutes if c["sorte"] == sorte]
        print("== %s : %d cas ==" % (sorte, len(L)))
        if sorte == "arret_capte":
            continue
        print("  v_avant  (m/s) :", quantiles([c["v_avant"] for c in L]))
        print("  élan du joueur (m/s) :", quantiles([c["elan"] for c in L]))
        print("  v_apres  (m/s) :", quantiles([c["v_apres"] for c in L]))
        if sorte == "tete_degagement":
            print("  hauteur du contact (m) :", quantiles([c["hauteur"] for c in L]))
            print("  sommet (m)     :", quantiles([c["sommet"] for c in L]))
            print("  portée (m)     :", quantiles([c["portee"] for c in L]))
            print("  angle_retour   :", quantiles([c["angle_retour"] for c in L]))
            for duel in ("oui", "non"):
                D = [c for c in L if c["duel"] == duel]
                print("  duel=%s : %d cas ; v_apres %s ; angle_retour %s" % (duel, len(D), quantiles([c["v_apres"] for c in D]), quantiles([c["angle_retour"] for c in D])))
        a = [c["angle_avant"] for c in L]
        print("  angle_avant    :", quantiles(a))
        print("  vers l'avant (< 60°) : %s ; sur le côté (60° à 120°) : %s ; vers l'arrière (≥ 120°) : %s" % (part(a, 0, 60), part(a, 60, 120), part(a, 120, 181)))
        dest = {}
        for c in L:
            dest[c["destination"]] = dest.get(c["destination"], 0) + 1
        print("  destination    :", ", ".join("%s %d" % kv for kv in sorted(dest.items(), key=lambda kv: -kv[1])), "; corners :", sum(c["corner"] for c in L))


def main(argv):
    csv = "--csv" in argv
    chemins = [a for a in argv if not a.startswith("--")]
    if not chemins:
        print("Usage : python3 -I specs/moteur-de-match/calculs/tetes_de_degagement.py [--csv] journal1.jsonl [journal2.jsonl ...]", file=sys.stderr)
        return 2
    toutes = []
    for ch in chemins:
        toutes += cas(ch)
    if csv:
        print(",".join(COLONNES))
        for c in toutes:
            print(",".join(f(c[k]) for k in COLONNES))
    else:
        resume(toutes)
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
