#!/usr/bin/env python3
"""Lot 47 : les minutes à regarder d'un match, dans le journal de la base (config d'ensemble + R246 + R252 + R258 + R260 + R261, règles du lot éteintes).

Usage, depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/minutes_a_regarder_lot_47.py JOURNAL_BASE.jsonl [JOURNAL_AVEC_R266.jsonl [JOURNAL_AVEC_R267.jsonl]]

Sorties (l'heure est « mm:ss.d », pas / 10 ; le pas est donné pour « ./simu rejouer » et la visionneuse) :
  1. R266 : les retours au passeur à moins de 25 m du but adverse (A passe à B, B rend à A dans les 20 pas, B étant à moins de 25 m du but) ;
  2. R267 : les passes de contact à moins de 25 m du but (hors remise et hors centre ; moins de 5 m ; elles rapprochent du but de moins de 3 m) ;
  3. pour chaque journal avec une règle : le premier événement qui diffère de celui de la base (pas, genre, joueur).
Les bornes 25 m, 20 pas, 5 m et 3 m sont celles de donnees/reglages/agents.json (passe_inutile.*).
"""
import json
import math
import sys

LONGUEUR = 105.0
ZONE, DUREE, LONGUEUR_MAX, GAIN_MAX = 25.0, 20, 5.0, 3.0


def heure(pas):
    s = pas / 10.0
    return f"{int(s // 60):02d}:{s % 60:04.1f} (pas {pas})"


def lire(chemin):
    evenements, sens = [], []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"evenement"'):
                e = json.loads(ligne)
                if e["genre"] == "debut_de_periode":
                    sens.append((e["pas"], e["sens"]))
                evenements.append(e)
    return evenements, sens


def dist_but(x, y):
    return math.hypot(LONGUEUR / 2.0 - x, y)


def passes(chemin):
    """Les passes (ni remise, ni centre) avec place de départ et d'arrivée dans le repère où l'équipe attaque vers x croissant."""
    evenements, sens = lire(chemin)
    sortie = []
    for e in evenements:
        if e["genre"] != "passe" or e.get("remise", "non") != "non" or not e.get("point_vise"):
            continue
        s = sens[0][1]
        for p, d in sens:
            if p <= e["pas"]:
                s = d
        s = s[e["equipe"]]
        sortie.append((e, e["position"][0] * s, e["position"][1] * s, e["point_vise"][0] * s, e["point_vise"][1] * s))
    return sortie


def retours(chemin):
    ps = passes(chemin)
    trouves = []
    for (a, ax, ay, bx, by), (b, cx, cy, dx, dy) in zip(ps, ps[1:]):
        if a["equipe"] == b["equipe"] and a["issue"] == "recue" and a.get("vise") == b["joueur"] and b.get("vise") == a["joueur"] \
                and b["pas"] - a["pas"] <= DUREE and dist_but(cx, cy) <= ZONE:
            trouves.append(f"{heure(a['pas'])} : {a['equipe']}{a['joueur']} passe à {b['joueur']} ; {b['joueur']} la lui rend {b['pas'] - a['pas']} pas après, à {dist_but(cx, cy):.1f} m du but")
    return trouves


def contacts(chemin):
    trouves = []
    for e, x0, y0, x1, y1 in passes(chemin):
        longueur = math.hypot(x1 - x0, y1 - y0)
        gain = dist_but(x0, y0) - dist_but(x1, y1)
        if dist_but(x0, y0) <= ZONE and longueur <= LONGUEUR_MAX and gain < GAIN_MAX:
            trouves.append(f"{heure(e['pas'])} : {e['equipe']}{e['joueur']} vers {e.get('vise')}, {longueur:.1f} m, gain {gain:+.1f} m, à {dist_but(x0, y0):.1f} m du but, issue {e['issue']}")
    return trouves


def premier_ecart(base, autre):
    a, _ = lire(base)
    b, _ = lire(autre)
    for x, y in zip(a, b):
        if x != y:
            return f"base : pas {x['pas']} {x['genre']} {x.get('equipe')}{x.get('joueur')} ; avec la règle : pas {y['pas']} {y['genre']} {y.get('equipe')}{y.get('joueur')} ({heure(min(x['pas'], y['pas']))})"
    return "aucun écart"


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 1
    base = sys.argv[1]
    r = retours(base)
    print(f"1. R266 : {len(r)} retours au passeur à moins de {ZONE:.0f} m du but (base)")
    for l in r[:12]:
        print("   " + l)
    c = contacts(base)
    print(f"2. R267 : {len(c)} passes de contact à moins de {ZONE:.0f} m du but (base)")
    for l in c[:12]:
        print("   " + l)
    for nom, chemin in zip(("R266", "R267"), sys.argv[2:4]):
        print(f"3. {nom} : premier événement qui diffère : " + premier_ecart(base, chemin))
    return 0


if __name__ == "__main__":
    sys.exit(main())
