#!/usr/bin/env python3
"""Lot 47 : les séquences de possession qui atteignent la zone de moins de 25 m du but, et leur séjour (réel et moteur, même définition, aucune cible).

Usage (lancer hors du dossier des données, données en lecture seule) :
  python3 -I specs/moteur-de-match/calculs/sequences_dans_la_zone_lot_47.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/sequences_dans_la_zone_lot_47.py moteur journal1.jsonl [journal2.jsonl ...]

LA SÉQUENCE. Les événements d'une période sont lus dans l'ordre du temps. Une séquence est une suite d'événements d'UNE équipe ; elle se termine :
  - « perte » : un événement de l'autre équipe (passe, centre, tir, dégagement, geste sur le ballon) ;
  - « tir » : le tir de l'équipe (la séquence est close après le premier tir) ;
  - « faute_commise », « faute_obtenue », « hors_jeu », « sortie » (ballon sorti, interruption), « but » (autre que par tir : jamais) ;
  - une remise en jeu (touche, corner, coup franc, sortie de but, coup d'envoi) COMMENCE une séquence et n'est pas comptée comme une passe.
Événements du réel (Wyscout ouvert 2017-18, cinq championnats, 1 826 matchs) : eventId 8 (passe, centre compris, sauf sous-événements de remise), 10 (tir),
7 (« Clearance » : dégagement ; les autres gestes sur le ballon : événement neutre de l'équipe), 2 (faute, équipe du fautif), 6 (hors-jeu), 5 (interruption),
3 (remise en jeu ou coup franc direct). Les duels (1) et les arrêts du gardien (9) ne sont pas lus. Événements du moteur : « passe » et « centre » (remise « non » :
une passe, sinon une remise), « tir », « degagement » et « tete » (issue « degagement » : dégagement ; sinon neutre), « conduite » (neutre), « faute », « hors_jeu »,
« ballon_mort » (issues touche, sortie_de_but, but, fin_de_periode : interruption ; faute et hors_jeu sont déjà des événements).
Précision de la passe : tag 1801 du réel, issue « recue » du moteur. Arrivée : positions[1] du réel, point visé du moteur (comme le lot 38).

LA ZONE. Moins de 25 m du centre du but attaqué (repère 105 x 68 m). Une séquence ATTEINT la zone au premier événement i0 qui est soit une passe précise (hors remise) arrivant dans la
zone, soit un événement (hors remise) qui commence dans la zone. Entrée « passe » : i0 est une passe précise qui part de 25 m ou plus ; entrée « prise » : l'équipe a le ballon dans la zone
sans y être arrivée par une passe de ce genre (récupération, ballon libre, remise suivie d'une passe de la zone).
LE SÉJOUR : de i0 à la fin de la séquence. « durée » = heure de l'événement qui termine la séquence moins heure du début de i0 (l'heure d'un événement est celle de son début : les deux
sources donnent la même chose ; pour une perte, le moteur attend la première passe ou le premier tir adverse, comme le réel attend le premier événement lu de l'adversaire).
« passes suivantes » = passes tentées (hors remise, centres compris) qui partent après i0. « retraits » = passes précises qui partent de la zone et arrivent à 25 m ou plus ; « entrées » = passes précises qui partent de 25 m ou plus et arrivent dans la zone.
Sorties : par équipe et par match.
"""
import json
import math
import sys
from collections import Counter, defaultdict

FICHIERS = ["England", "France", "Germany", "Italy", "Spain"]
SOUS_REMISES = ("Corner", "Throw in", "Goal kick", "Free Kick", "Free kick", "Goalkeeper leaving line", "Hand pass")
PERIODES = {"1H": 0, "2H": 1, "E1": 2, "E2": 3, "P": 4}
ISSUES = ("tir", "perte", "faute_obtenue", "faute_commise", "hors_jeu", "sortie")
LONGUEUR, LARGEUR = 105.0, 68.0


def dist_but(x, y):
    """Distance au centre du but attaqué ; (x ; y) en mètres, repère centré, l'équipe attaque vers x croissant."""
    return math.hypot(LONGUEUR / 2.0 - x, y)


def evt(t, equipe, genre, x0=None, y0=None, x1=None, y1=None, ok=False, centre=False, trajectoire=None):
    return {"t": t, "equipe": equipe, "genre": genre, "x0": x0, "y0": y0, "x1": x1, "y1": y1, "ok": ok, "centre": centre, "traj": trajectoire}


# ----------------------------------------------------------------------------- lecture du réel
def evenements_reel(evs):
    """Les événements normalisés d'une période du réel (déjà triée)."""
    sortie = []
    for e in evs:
        i, sous, equipe, t = e["eventId"], e["subEventName"], e["teamId"], e["eventSec"]
        pos = e.get("positions", [])
        if not pos:
            continue
        x0, y0 = (pos[0]["x"] - 50) * 1.05, (pos[0]["y"] - 50) * 0.68
        if i == 8:
            if sous in SOUS_REMISES:
                sortie.append(evt(t, equipe, "remise", x0, y0))
                continue
            if len(pos) < 2:
                continue
            tags = {a["id"] for a in e["tags"]}
            if 1801 not in tags and 1802 not in tags:
                continue
            x1, y1 = (pos[1]["x"] - 50) * 1.05, (pos[1]["y"] - 50) * 0.68
            sortie.append(evt(t, equipe, "passe", x0, y0, x1, y1, ok=1801 in tags, centre=sous == "Cross",
                              trajectoire="lobee" if sous in ("High pass", "Launch", "Head pass") else "sol"))
        elif i == 10:
            sortie.append(evt(t, equipe, "tir", x0, y0))
        elif i == 7:
            sortie.append(evt(t, equipe, "degagement" if sous == "Clearance" else "neutre", x0, y0))
        elif i == 2:
            sortie.append(evt(t, equipe, "faute", x0, y0))
        elif i == 6:
            sortie.append(evt(t, equipe, "hors_jeu", x0, y0))
        elif i == 5:
            sortie.append(evt(t, None, "sortie"))
        elif i == 3:
            sortie.append(evt(t, equipe, "remise", x0, y0))
    return sortie


# ----------------------------------------------------------------------------- lecture du moteur
def evenements_moteur(chemin):
    """Les périodes d'un journal : liste de listes d'événements normalisés (repère où l'équipe attaque vers x croissant)."""
    sens, brut = [], []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"evenement"'):
                e = json.loads(ligne)
                if e["genre"] == "debut_de_periode":
                    sens.append((e["pas"], e["sens"]))
                brut.append(e)
    debuts = [p for p, _ in sens]

    def s_de(e):
        s = sens[0][1]
        for p, d in sens:
            if p <= e["pas"]:
                s = d
        return s[e["equipe"]]

    def periode(e):
        k = 0
        for j, p in enumerate(debuts):
            if p <= e["pas"]:
                k = j
        return k

    periodes = defaultdict(list)
    for e in brut:
        g = e["genre"]
        t = e["pas"] / 10.0
        eq = e.get("equipe")
        if g in ("passe", "centre"):
            if not e.get("point_vise"):
                continue
            s = s_de(e)
            x0, y0 = e["position"][0] * s, e["position"][1] * s
            if e.get("remise", "non") != "non":
                periodes[periode(e)].append(evt(t, eq, "remise", x0, y0))
                continue
            x1, y1 = e["point_vise"][0] * s, e["point_vise"][1] * s
            periodes[periode(e)].append(evt(t, eq, "passe", x0, y0, x1, y1, ok=e["issue"] == "recue", centre=g == "centre",
                                            trajectoire=e.get("trajectoire")))
        elif g in ("tir", "degagement", "tete", "conduite", "faute", "hors_jeu"):
            s = s_de(e)
            x0, y0 = e["position"][0] * s, e["position"][1] * s
            genre = {"tir": "tir", "degagement": "degagement", "conduite": "neutre", "faute": "faute", "hors_jeu": "hors_jeu"}.get(g)
            if g == "tete":
                genre = "degagement" if e["issue"] == "degagement" else "neutre"
            periodes[periode(e)].append(evt(t, eq, genre, x0, y0))
        elif g == "ballon_mort" and e["issue"] in ("touche", "sortie_de_but", "but", "fin_de_periode"):
            periodes[periode(e)].append(evt(t, None, "sortie"))
        elif g == "remise_en_jeu":
            s = s_de(e)
            periodes[periode(e)].append(evt(t, eq, "remise", e["position"][0] * s, e["position"][1] * s))
    return [periodes[k] for k in sorted(periodes)]


# ----------------------------------------------------------------------------- les séquences
def sequences(evenements):
    """Découpe une période en séquences : liste de (équipe, événements, raison, heure de fin)."""
    sortie = []
    cour, equipe = [], None

    def clore(raison, fin):
        nonlocal cour, equipe
        if cour:
            sortie.append((equipe, cour, raison, fin))
        cour, equipe = [], None

    for e in evenements:
        g = e["genre"]
        if g == "sortie":
            clore("sortie", e["t"])
            continue
        if g in ("faute", "hors_jeu"):
            if cour:
                clore("hors_jeu" if g == "hors_jeu" else ("faute_commise" if e["equipe"] == equipe else "faute_obtenue"), e["t"])
            continue
        if g == "remise":
            clore("sortie", e["t"])
            cour, equipe = [e], e["equipe"]
            continue
        if equipe is not None and e["equipe"] != equipe:
            clore("perte", e["t"])
        if equipe is None:
            equipe = e["equipe"]
        cour.append(e)
        if g == "tir":
            clore("tir", e["t"])
    clore("sortie", cour[-1]["t"] if cour else 0.0)
    return sortie


def zone(e):
    return e["x0"] is not None and dist_but(e["x0"], e["y0"]) < 25.0


def arrive(e):
    return e["genre"] == "passe" and e["ok"] and dist_but(e["x1"], e["y1"]) < 25.0


def visites(seqs):
    """Les séquences qui atteignent la zone : une fiche chacune."""
    sortie = []
    for equipe, evs, raison, fin in seqs:
        i0 = None
        for k, e in enumerate(evs):
            if e["genre"] == "remise":
                continue
            if arrive(e) or zone(e):
                i0 = k
                break
        if i0 is None:
            continue
        e0 = evs[i0]
        entree = "passe" if arrive(e0) and not zone(e0) else "prise"
        apres = [e for e in evs[i0:] if e["genre"] == "passe"]
        suivantes = [e for e in evs[i0 + (1 if arrive(e0) else 0):] if e["genre"] == "passe"]
        retraits = sum(1 for e in apres if e["ok"] and zone(e) and dist_but(e["x1"], e["y1"]) >= 25.0)
        recues = sum(1 for e in apres if arrive(e))
        entrees = sum(1 for e in apres if arrive(e) and not zone(e))
        sortie.append({"entree": entree, "raison": raison, "duree": fin - e0["t"], "suivantes": len(suivantes), "recues": recues,
                       "retraits": retraits, "entrees": entrees, "remise": evs[0]["genre"] == "remise", "tir_de_zone": raison == "tir" and zone(evs[-1])})
    return sortie


def moyenne(l):
    return sum(l) / len(l) if l else float("nan")


def mediane(l):
    l = sorted(l)
    n = len(l)
    return float("nan") if n == 0 else (l[n // 2] if n % 2 else (l[n // 2 - 1] + l[n // 2]) / 2.0)


def quantile(l, q):
    l = sorted(l)
    return float("nan") if not l else l[min(len(l) - 1, int(q * len(l)))]


def afficher(titre, fiches, passes_zone, equipes_matchs, totaux):
    n = len(fiches)
    print(titre)
    print(f"  toutes les sequences : {totaux['sequences'] / equipes_matchs:.2f} par equipe et par match ; passes tentees (hors remise) {totaux['passes'] / equipes_matchs:.1f} ; "
          f"passes par sequence {totaux['passes'] / max(totaux['sequences'], 1):.2f} ; part des sequences qui atteignent la zone {100 * n / max(totaux['sequences'], 1):.1f} %")
    print(f"  passes reussies arrivant a moins de 25 m : {passes_zone / equipes_matchs:.2f} par equipe et par match (lot 38 : reel 18,85)")
    print(f"  sequences qui atteignent la zone : {n / equipes_matchs:.2f} par equipe et par match")
    for entree in ("passe", "prise"):
        k = sum(1 for f in fiches if f["entree"] == entree)
        print(f"    entree par {entree} : {k / equipes_matchs:.2f} par equipe et par match ({100 * k / max(n, 1):.1f} %)")
    print("  issue de la sequence (part des sequences qui atteignent la zone) :")
    for r in ISSUES:
        k = sum(1 for f in fiches if f["raison"] == r)
        print(f"    {r} : {k / equipes_matchs:.2f} par equipe et par match ({100 * k / max(n, 1):.1f} %)")
    d = [f["duree"] for f in fiches]
    print(f"  duree du sejour (s) : moyenne {moyenne(d):.2f}, mediane {mediane(d):.2f}, p75 {quantile(d, 0.75):.2f}, p90 {quantile(d, 0.9):.2f} ; "
          f"plus de 5 s {100 * sum(1 for x in d if x > 5) / max(n, 1):.1f} % ; plus de 10 s {100 * sum(1 for x in d if x > 10) / max(n, 1):.1f} %")
    sv = [f["suivantes"] for f in fiches]
    print(f"  passes tentees apres l'arrivee : moyenne {moyenne(sv):.2f} ; 0 : {100 * sum(1 for x in sv if x == 0) / max(n, 1):.1f} %, 1 : {100 * sum(1 for x in sv if x == 1) / max(n, 1):.1f} %, "
          f"2 : {100 * sum(1 for x in sv if x == 2) / max(n, 1):.1f} %, 3 ou plus : {100 * sum(1 for x in sv if x >= 3) / max(n, 1):.1f} %")
    rc = [f["recues"] for f in fiches]
    print(f"  passes reussies arrivant a moins de 25 m dans la sequence : moyenne {moyenne(rc):.2f} ; 1 : {100 * sum(1 for x in rc if x == 1) / max(n, 1):.1f} %, "
          f"2 : {100 * sum(1 for x in rc if x == 2) / max(n, 1):.1f} %, 3 ou plus : {100 * sum(1 for x in rc if x >= 3) / max(n, 1):.1f} % ; "
          f"sequences de 3 ou plus par equipe et par match : {sum(1 for x in rc if x >= 3) / equipes_matchs:.2f}")
    en = [f["entrees"] for f in fiches]
    print(f"  entrees dans la zone par une passe precise venue de 25 m ou plus, par sequence : moyenne {moyenne(en):.2f} ; 2 ou plus : {100 * sum(1 for x in en if x >= 2) / max(n, 1):.1f} % des sequences "
          f"({sum(1 for x in en if x >= 2) / equipes_matchs:.2f} par equipe et par match) ; sequences commencees par une remise : {100 * sum(1 for f in fiches if f['remise']) / max(n, 1):.1f} %")
    rt = sum(f["retraits"] for f in fiches)
    print(f"  retraits (passe precise de la zone vers 25 m ou plus) : {rt / equipes_matchs:.2f} par equipe et par match ; sequences avec au moins un retrait : "
          f"{100 * sum(1 for f in fiches if f['retraits'] > 0) / max(n, 1):.1f} %")
    # issue selon le séjour : plus la séquence dure, que devient-elle ?
    for bas, haut, nom in ((0, 3, "moins de 3 s"), (3, 8, "de 3 a 8 s"), (8, 1e9, "8 s ou plus")):
        sel = [f for f in fiches if bas <= f["duree"] < haut]
        if sel:
            tirs = sum(1 for f in sel if f["raison"] == "tir")
            pertes = sum(1 for f in sel if f["raison"] == "perte")
            print(f"    sejour {nom} : {len(sel) / equipes_matchs:.2f} par equipe et par match, tir {100 * tirs / len(sel):.1f} %, perte {100 * pertes / len(sel):.1f} %")


def reel(dossier):
    fiches, passes_zone, matchs = [], 0, 0
    totaux = {"sequences": 0, "passes": 0}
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
            passes_zone += sum(1 for e in norm if arrive(e))
            seqs = sequences(norm)
            totaux["sequences"] += len(seqs)
            totaux["passes"] += sum(1 for e in norm if e["genre"] == "passe")
            fiches += visites(seqs)
    afficher(f"REEL : {matchs} matchs Wyscout", fiches, passes_zone, 2 * matchs, totaux)


def moteur(chemins):
    fiches, passes_zone = [], 0
    totaux = {"sequences": 0, "passes": 0}
    for chemin in chemins:
        for norm in evenements_moteur(chemin):
            passes_zone += sum(1 for e in norm if arrive(e))
            seqs = sequences(norm)
            totaux["sequences"] += len(seqs)
            totaux["passes"] += sum(1 for e in norm if e["genre"] == "passe")
            fiches += visites(seqs)
    afficher(f"MOTEUR : {len(chemins)} matchs", fiches, passes_zone, 2 * len(chemins), totaux)


if __name__ == "__main__":
    if len(sys.argv) == 3 and sys.argv[1] == "reel":
        reel(sys.argv[2])
    elif len(sys.argv) >= 3 and sys.argv[1] == "moteur":
        moteur(sys.argv[2:])
    else:
        print(__doc__)
