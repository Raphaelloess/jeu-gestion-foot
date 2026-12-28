#!/usr/bin/env python3
"""Lot 48 : les minutes à regarder d'un match, dans le journal de la base (config d'ensemble + R246 + R252 + R258 + R260 + R261, règles du lot éteintes).

Usage, depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/minutes_a_regarder_lot_48.py PREFIXE_BASE [JOURNAL_AVEC_R268.jsonl [JOURNAL_AVEC_R269.jsonl [JOURNAL_AVEC_LES_DEUX.jsonl]]]
où PREFIXE_BASE est le chemin sans extension (le programme lit PREFIXE_BASE.journal.jsonl et PREFIXE_BASE.decisions.jsonl).

Sorties (l'heure est « mm:ss.d », pas / 10 ; le pas est donné pour « ./simu rejouer » et la visionneuse) :
  1. R268 : les centres (événement « centre », hors remise) partis à plus de 27,3 m de la ligne de but adverse : le cas que la règle refuse ;
  2. R269 : les passes au sol ou lobées (hors centre, hors remise) qui partent à 25 m ou plus du but adverse, arrivent à moins de 25 m, vers un receveur dont l'adversaire le plus proche
     est à 2 m ou moins (la distance « adv_receveur_m » des notes du porteur, gardien compris) ;
  3. pour chaque journal avec une règle : le premier événement qui diffère de celui de la base (pas, genre, joueur).
Les bornes 27,3 m, 25 m et 2 m sont celles de donnees/reglages/agents.json (centre_proche.distance_max, entree_marquee.zone, entree_marquee.rayon).
"""
import json
import math
import sys

LONGUEUR = 105.0
DISTANCE_MAX, ZONE, RAYON = 27.3, 25.0, 2.0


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


def repere(e, sens, cle):
    """Le point de l'événement dans le repère où l'équipe attaque vers x croissant."""
    s = sens[0][1]
    for p, d in sens:
        if p <= e["pas"]:
            s = d
    s = s[e["equipe"]]
    return e[cle][0] * s, e[cle][1] * s


def centres_de_loin(evenements, sens):
    trouves = []
    for e in evenements:
        if e["genre"] != "centre" or e.get("remise", "non") != "non":
            continue
        x, y = repere(e, sens, "position")
        ligne = LONGUEUR / 2.0 - x
        if ligne > DISTANCE_MAX:
            trouves.append(f"{heure(e['pas'])} : {e['equipe']}{e['joueur']} centre à {ligne:.1f} m de la ligne de but (issue {e['issue']})")
    return trouves


def entrees_marquees(prefixe, evenements, sens):
    ev = {(e["pas"], e["equipe"], e["joueur"]): e for e in evenements if e["genre"] == "passe" and e.get("remise", "non") == "non" and e.get("point_vise")}
    trouves = []
    with open(prefixe + ".decisions.jsonl", encoding="utf-8") as f:
        for l in f:
            o = json.loads(l)
            if o["genre"] != "decision" or o["cas"] != "jeu" or o["choix"] not in ("passe_sol", "passe_lobee"):
                continue
            e = ev.get((o["pas"], o["equipe"], o["numero"]))
            if not e:
                continue
            x0, y0 = repere(e, sens, "position")
            x1, y1 = repere(e, sens, "point_vise")
            if math.hypot(LONGUEUR / 2.0 - x0, y0) < ZONE or math.hypot(LONGUEUR / 2.0 - x1, y1) >= ZONE:
                continue
            op = [q for q in o["options"] if q["option"] == o["choix"] and q.get("cible") == o["choix_cible"]]
            if op and op[0]["adv_receveur_m"] is not None and op[0]["adv_receveur_m"] <= RAYON:
                trouves.append(f"{heure(e['pas'])} : {e['equipe']}{e['joueur']} vers {e.get('vise')}, de {math.hypot(LONGUEUR / 2.0 - x0, y0):.1f} m du but, adversaire du receveur à {op[0]['adv_receveur_m']:.1f} m (issue {e['issue']})")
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
    prefixe = sys.argv[1]
    evenements, sens = lire(prefixe + ".journal.jsonl")
    c = centres_de_loin(evenements, sens)
    print(f"1. R268 : {len(c)} centres partis à plus de {DISTANCE_MAX} m de la ligne de but (base)")
    for l in c[:12]:
        print("   " + l)
    m = entrees_marquees(prefixe, evenements, sens)
    print(f"2. R269 : {len(m)} passes d'entrée dans la zone vers un receveur à {RAYON:.0f} m ou moins d'un adversaire (base)")
    for l in m[:12]:
        print("   " + l)
    for nom, chemin in zip(("R268", "R269", "R268 et R269"), sys.argv[2:5]):
        print(f"3. {nom} : premier événement qui diffère : " + premier_ecart(prefixe + ".journal.jsonl", chemin))
    return 0


if __name__ == "__main__":
    sys.exit(main())
