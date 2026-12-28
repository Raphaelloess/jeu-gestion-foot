#!/usr/bin/env python3
"""Lot 48 : par quels moyens, et d'où, une équipe entre dans la zone de moins de 25 m du but adverse (réel et moteur, même définition, aucune cible).

Usage (lancer hors du dossier des données, données en lecture seule) :
  python3 -I specs/moteur-de-match/calculs/entrees_dans_la_zone_lot_48.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/entrees_dans_la_zone_lot_48.py moteur journal1.jsonl [journal2.jsonl ...]

LES VISITES sont celles du lot 47 (`sequences_dans_la_zone_lot_47.py`, dont ce programme reprend la découpe en séquences, la zone et le premier événement i0 : 44,25 par équipe et par match
dans le moteur de base, 22,28 dans le réel). Ce programme ne change pas la définition : il CLASSE chaque visite selon ce qui précède i0 dans la séquence.

LE MOYEN D'ENTRÉE (même règle des deux côtés ; l'événement qui précède i0 dans la séquence s'appelle « avant ») :
  - « passe_sol », « passe_lobee », « centre » : i0 est une passe précise (hors remise) qui part de 25 m ou plus et arrive à moins de 25 m ; centre = passe étiquetée « Cross » (réel) ou événement
    « centre » (moteur) ; lobée = « High pass », « Launch », « Head pass » (réel), trajectoire « lobee » (moteur) ;
  - « remise_dans_la_zone » / « remise_hors_zone » : avant est la remise en jeu qui ouvre la séquence (touche, corner, coup franc, six mètres), prise dans la zone ou hors de la zone ;
  - « degagement » : avant est un dégagement de la même équipe (balle reprise par un partenaire) ;
  - « conduite » : i0 commence dans la zone et avant est une passe précise ou un geste neutre de l'équipe parti de 25 m ou plus (le porteur a reçu hors de la zone et y est entré avec le ballon) ;
  - « sans_avant » : i0 est le premier événement de la séquence et commence dans la zone (récupération dans la zone, OU récupération plus loin puis conduite : le réel ne montre pas le trajet) ;
  - « autre » : avant est une passe manquée de l'équipe elle-même, un événement parti de la zone, etc.
Le moteur écrit aussi ses « conduite » : ils sont lus comme un geste neutre (comme au lot 47), jamais comme une autre entrée.

LES ZONES DE DÉPART (repère où l'équipe attaque vers x croissant, 105 x 68 m) : tiers défensif (x < -17,5), du milieu, offensif (x >= 17,5) ; couloir = |y| >= 11,33 (le tiers de la largeur), sinon axe.
Pour une passe, le départ est celui de la passe ; pour la conduite, le point d'arrivée de la passe d'avant (là où le porteur a reçu).

LA REPRISE RAPIDE : la séquence précédente est une séquence de l'adversaire close par « perte » ; la visite commence moins de 5 s (la durée de contre.duree, 50 pas, de R258) après le premier événement de
l'adversaire. Les deux sources lisent la même chose : la durée écoulée entre le premier événement de la séquence adverse et le premier événement de la visite.

LE DÉTAIL PROPRE AU MOTEUR (le réel n'a pas la position des défenseurs ni les changements de possession) : le journal écrit chaque prise de ballon (« possession » : interception, tacle, ballon libre,
gardien, remise, avec la place) : on lit, pour chaque visite, comment la séquence a commencé (issue de la dernière prise de ballon de l'équipe), où (tiers) et combien de pas après la prise du ballon par l'adversaire
(la perte). C'est ce qui sépare une visite née d'une récupération haute rapide (le champ de R258) du reste.

Sorties : par équipe et par match.
"""
import importlib.util
import json
import math
import os
import sys
from collections import Counter, defaultdict

ICI = os.path.dirname(os.path.abspath(__file__))
_spec = importlib.util.spec_from_file_location("lot47", os.path.join(ICI, "sequences_dans_la_zone_lot_47.py"))
L47 = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(L47)

FICHIERS = L47.FICHIERS
dist_but, zone, arrive = L47.dist_but, L47.zone, L47.arrive
CLASSES = ("passe_sol", "passe_lobee", "centre", "remise_dans_la_zone", "remise_hors_zone", "degagement", "conduite", "sans_avant", "autre")
TIERS = ("defensif", "milieu", "offensif")
SORTES = ("corner", "touche", "coup_franc", "six_metres", "autre")
REPRISE = 5.0  # secondes : contre.duree = 50 pas


def tiers(x):
    return "defensif" if x < -17.5 else ("milieu" if x < 17.5 else "offensif")


def couloir(y):
    return "couloir" if abs(y) >= 68.0 / 6.0 else "axe"


def sorte_reel(sous):
    if sous == "Corner":
        return "corner"
    if sous == "Throw in":
        return "touche"
    if sous in ("Goal kick", "Goalkeeper leaving line", "Hand pass"):
        return "six_metres"
    if sous in ("Free Kick", "Free kick", "Free kick cross", "Free kick shot", "Penalty"):
        return "coup_franc"
    return "autre"


# ----------------------------------------------------------------------------- lecture du réel (même logique que le lot 47, plus la sorte de remise)
def evenements_reel(evs):
    """Les événements normalisés d'une période du réel (même lecture que `evenements_reel` du lot 47 ; ajoute « sorte » aux remises)."""
    sortie = []
    for e in evs:
        i, sous, equipe, t = e["eventId"], e["subEventName"], e["teamId"], e["eventSec"]
        pos = e.get("positions", [])
        if not pos:
            continue
        x0, y0 = (pos[0]["x"] - 50) * 1.05, (pos[0]["y"] - 50) * 0.68
        if i == 8:
            if sous in L47.SOUS_REMISES:
                r = L47.evt(t, equipe, "remise", x0, y0)
                r["sorte"] = sorte_reel(sous)
                sortie.append(r)
                continue
            if len(pos) < 2:
                continue
            tags = {a["id"] for a in e["tags"]}
            if 1801 not in tags and 1802 not in tags:
                continue
            x1, y1 = (pos[1]["x"] - 50) * 1.05, (pos[1]["y"] - 50) * 0.68
            sortie.append(L47.evt(t, equipe, "passe", x0, y0, x1, y1, ok=1801 in tags, centre=sous == "Cross",
                                  trajectoire="lobee" if sous in ("High pass", "Launch", "Head pass") else "sol"))
        elif i == 10:
            sortie.append(L47.evt(t, equipe, "tir", x0, y0))
        elif i == 7:
            sortie.append(L47.evt(t, equipe, "degagement" if sous == "Clearance" else "neutre", x0, y0))
        elif i == 2:
            sortie.append(L47.evt(t, equipe, "faute", x0, y0))
        elif i == 6:
            sortie.append(L47.evt(t, equipe, "hors_jeu", x0, y0))
        elif i == 5:
            sortie.append(L47.evt(t, None, "sortie"))
        elif i == 3:
            r = L47.evt(t, equipe, "remise", x0, y0)
            r["sorte"] = sorte_reel(sous)
            sortie.append(r)
    return sortie


def lire_moteur(chemin):
    """Un journal : (périodes d'événements normalisés avec « pas », liste des prises de ballon (pas, équipe, issue, x, y dans le repère de l'équipe))."""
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
    prises = defaultdict(list)
    for e in brut:
        g = e["genre"]
        t = e["pas"] / 10.0
        eq = e.get("equipe")
        n0 = len(periodes[periode(e)])
        if g in ("passe", "centre"):
            if not e.get("point_vise"):
                continue
            s = s_de(e)
            x0, y0 = e["position"][0] * s, e["position"][1] * s
            if e.get("remise", "non") != "non":
                r = L47.evt(t, eq, "remise", x0, y0)
                r["sorte"] = e["remise"] if e["remise"] in SORTES else "autre"
                periodes[periode(e)].append(r)
                continue
            x1, y1 = e["point_vise"][0] * s, e["point_vise"][1] * s
            periodes[periode(e)].append(L47.evt(t, eq, "passe", x0, y0, x1, y1, ok=e["issue"] == "recue", centre=g == "centre",
                                                trajectoire=e.get("trajectoire")))
        elif g in ("tir", "degagement", "tete", "conduite", "faute", "hors_jeu"):
            s = s_de(e)
            x0, y0 = e["position"][0] * s, e["position"][1] * s
            genre = {"tir": "tir", "degagement": "degagement", "conduite": "neutre", "faute": "faute", "hors_jeu": "hors_jeu"}.get(g)
            if g == "tete":
                genre = "degagement" if e["issue"] == "degagement" else "neutre"
            periodes[periode(e)].append(L47.evt(t, eq, genre, x0, y0))
        elif g == "ballon_mort" and e["issue"] in ("touche", "sortie_de_but", "but", "fin_de_periode"):
            periodes[periode(e)].append(L47.evt(t, None, "sortie"))
        elif g == "remise_en_jeu":
            s = s_de(e)
            r = L47.evt(t, eq, "remise", e["position"][0] * s, e["position"][1] * s)
            r["sorte"] = e["sorte"] if e["sorte"] in SORTES else "autre"
            periodes[periode(e)].append(r)
        elif g == "possession" and eq is not None and e.get("position"):
            s = s_de(e)
            prises[periode(e)].append((e["pas"], eq, e["issue"], e["position"][0] * s, e["position"][1] * s))
    for k in periodes:
        for ev in periodes[k]:
            ev["pas"] = int(round(ev["t"] * 10))
    return [periodes[k] for k in sorted(periodes)], [prises[k] for k in sorted(periodes)]


# ----------------------------------------------------------------------------- classer une visite
def classer(seqs, k, i0):
    """(classe, départ (x, y) ou None) de la visite : séquence k de « seqs », premier événement i0. Ne change pas la définition des visites du lot 47."""
    equipe, evs, raison, fin = seqs[k]
    e0 = evs[i0]
    avant = None
    for j in range(i0 - 1, -1, -1):
        avant = evs[j]
        break
    if arrive(e0) and not zone(e0):
        if e0["centre"]:
            return "centre", (e0["x0"], e0["y0"])
        return ("passe_lobee" if e0["traj"] == "lobee" else "passe_sol"), (e0["x0"], e0["y0"])
    if avant is None:
        return "sans_avant", None
    if avant["genre"] == "remise":
        return ("remise_dans_la_zone" if zone(avant) else "remise_hors_zone"), (avant["x0"], avant["y0"])
    if avant["genre"] == "degagement":
        return "degagement", (avant["x0"], avant["y0"])
    if avant["genre"] == "passe" and avant["ok"] and not zone({"x0": avant["x1"], "y0": avant["y1"]}):
        return "conduite", (avant["x1"], avant["y1"])
    if avant["genre"] == "neutre" and not zone(avant):
        return "conduite", (avant["x0"], avant["y0"])
    return "autre", None


def visites(seqs):
    """Les fiches de visite : comme `visites` du lot 47 (même i0), avec la classe, le départ, la durée du séjour, la reprise rapide et la raison de fin."""
    sortie = []
    for k, (equipe, evs, raison, fin) in enumerate(seqs):
        i0 = None
        for j, e in enumerate(evs):
            if e["genre"] == "remise":
                continue
            if arrive(e) or zone(e):
                i0 = j
                break
        if i0 is None:
            continue
        e0 = evs[i0]
        classe, depart = classer(seqs, k, i0)
        reprise = False
        if k > 0 and seqs[k - 1][0] is not None and seqs[k - 1][0] != equipe and seqs[k - 1][2] == "perte":
            reprise = evs[0]["t"] - seqs[k - 1][1][0]["t"] <= REPRISE + 1e-9
        sortie.append({"classe": classe, "depart": depart, "reprise": reprise, "tir": raison == "tir", "duree": fin - evs[i0]["t"],
                       "ouvre_remise": evs[0]["genre"] == "remise", "sorte": evs[0].get("sorte") if evs[0]["genre"] == "remise" else None,
                       "k": k, "t0": evs[0]["t"], "pas0": evs[0].get("pas"), "equipe": equipe, "e0": e0})
    return sortie


def detail_moteur(seqs, fiches, prises):
    """Pour chaque visite du moteur : la dernière prise de ballon de l'équipe avant le début de la séquence (issue, tiers) et les pas écoulés depuis la prise précédente de l'adversaire."""
    par_equipe = {"A": [p for p in prises if p[1] == "A"], "B": [p for p in prises if p[1] == "B"]}
    for f in fiches:
        f["origine"], f["tiers_prise"], f["pas_depuis_perte"] = None, None, None
        if f["pas0"] is None or f["equipe"] is None:
            continue
        mes = [p for p in par_equipe[f["equipe"]] if p[0] <= f["pas0"]]
        if not mes:
            continue
        derniere = mes[-1]
        # Une séquence peut se poursuivre après plusieurs prises (ex. un ballon libre puis une interception) : on prend celle qui précède i0 de plus près, à condition que l'équipe n'ait pas perdu le ballon entre.
        autres = "B" if f["equipe"] == "A" else "A"
        perdu = [p for p in par_equipe[autres] if derniere[0] - 600 <= p[0] <= derniere[0]]
        f["origine"] = derniere[2]
        f["tiers_prise"] = tiers(derniere[3])
        f["pas_depuis_perte"] = (derniere[0] - perdu[-1][0]) if perdu else None
        f["ecart_prise"] = f["pas0"] - derniere[0]
    return fiches


def afficher(titre, fiches, equipes_matchs, moteur):
    n = len(fiches)
    pm = equipes_matchs
    print(titre)
    print(f"  visites (sequences qui atteignent la zone) : {n / pm:.2f} par equipe et par match")
    print("  moyen d'entree (par equipe et par match ; part des visites ; part terminee par un tir ; sejour moyen en s) :")
    for c in CLASSES:
        sel = [f for f in fiches if f["classe"] == c]
        tirs = sum(1 for f in sel if f["tir"])
        d = sum(f["duree"] for f in sel) / len(sel) if sel else float("nan")
        print(f"    {c} : {len(sel) / pm:.2f} ({100 * len(sel) / max(n, 1):.1f} %) ; tir {100 * tirs / max(len(sel), 1):.1f} % ; sejour {d:.2f}")
    # séquences ouvertes par une remise, par sorte
    print("  visites dont la sequence est ouverte par une remise (par equipe et par match) : "
          f"{sum(1 for f in fiches if f['ouvre_remise']) / pm:.2f} ; par sorte : "
          + ", ".join(f"{s} {sum(1 for f in fiches if f['sorte'] == s) / pm:.2f}" for s in SORTES))
    # d'où : tiers de départ x couloir pour les entrées par passe et par conduite
    for nom, classes in (("passes (sol, lobee, centre)", ("passe_sol", "passe_lobee", "centre")), ("conduite (lieu de la reception)", ("conduite",))):
        sel = [f for f in fiches if f["classe"] in classes and f["depart"] is not None]
        print(f"  depart des entrees par {nom} : {len(sel) / pm:.2f} par equipe et par match ; (tiers / couloir) en part :")
        cases = Counter((tiers(f["depart"][0]), couloir(f["depart"][1])) for f in sel)
        print("    " + " ; ".join(f"{t} {c} {100 * cases[(t, c)] / max(len(sel), 1):.1f} %" for t in TIERS for c in ("axe", "couloir")))
        if classes == ("passe_sol", "passe_lobee", "centre"):
            ds = [dist_but(f["depart"][0], f["depart"][1]) for f in sel]
            ds.sort()
            if ds:
                print(f"    distance du depart au but : mediane {ds[len(ds) // 2]:.1f} m ; de 25 a 35 m {100 * sum(1 for d in ds if d < 35) / len(ds):.1f} % ; de 35 a 50 m {100 * sum(1 for d in ds if 35 <= d < 50) / len(ds):.1f} % ; 50 m et plus {100 * sum(1 for d in ds if d >= 50) / len(ds):.1f} %")
    # lieu d'arrivee dans la zone (couloir)
    arr = [f for f in fiches if f["classe"] in ("passe_sol", "passe_lobee", "centre")]
    if arr:
        print(f"  arrivee des passes d'entree : couloir {100 * sum(1 for f in arr if couloir(f['e0']['y1']) == 'couloir') / len(arr):.1f} %, axe {100 * sum(1 for f in arr if couloir(f['e0']['y1']) == 'axe') / len(arr):.1f} %")
    # reprise rapide
    print(f"  visites nees d'une reprise rapide (moins de {REPRISE:.0f} s apres le premier evenement adverse) : {sum(1 for f in fiches if f['reprise']) / pm:.2f} par equipe et par match ({100 * sum(1 for f in fiches if f['reprise']) / max(n, 1):.1f} %)")
    for c in CLASSES:
        k = sum(1 for f in fiches if f["reprise"] and f["classe"] == c)
        if k:
            print(f"      dont {c} : {k / pm:.2f}")
    if moteur:
        print("  (moteur seulement) comment la sequence a commence (derniere prise de ballon de l'equipe : issue ; tiers de la prise) :")
        for o in ("interception", "tacle", "ballon_libre", "gardien", "remise"):
            sel = [f for f in fiches if f.get("origine") == o]
            print(f"    {o} : {len(sel) / pm:.2f} par equipe et par match ({100 * len(sel) / max(n, 1):.1f} %) ; tiers defensif/milieu/offensif : "
                  + " / ".join(f"{sum(1 for f in sel if f['tiers_prise'] == t) / pm:.2f}" for t in TIERS))
        rap = [f for f in fiches if f.get("origine") in ("interception", "tacle", "ballon_libre") and f.get("pas_depuis_perte") is not None and f["pas_depuis_perte"] <= 50]
        haut = [f for f in rap if f["tiers_prise"] == "offensif"]
        print(f"    prise (interception, tacle, ballon libre) moins de 50 pas apres la perte : {len(rap) / pm:.2f} par equipe et par match ; dont dans le tiers offensif {len(haut) / pm:.2f} ; "
              f"avec une visite ouverte par une prise du tiers offensif, toutes durees : {sum(1 for f in fiches if f.get('origine') in ('interception', 'tacle', 'ballon_libre') and f['tiers_prise'] == 'offensif') / pm:.2f}")


def reel(dossier):
    fiches, matchs = [], 0
    for nom in FICHIERS:
        par_match = defaultdict(list)
        for e in json.load(open(f"{dossier}/events_{nom}.json")):
            par_match[(e["matchId"], e["matchPeriod"])].append(e)
        matchs += len({m for m, _ in par_match})
        for (m, p), evs in par_match.items():
            if p not in ("1H", "2H"):
                continue
            evs.sort(key=lambda e: (e["eventSec"], e["id"]))
            fiches += visites(L47.sequences(evenements_reel(evs)))
    afficher(f"REEL : {matchs} matchs Wyscout", fiches, 2 * matchs, False)


def moteur(chemins):
    fiches = []
    for chemin in chemins:
        periodes, prises = lire_moteur(chemin)
        for norm, pr in zip(periodes, prises):
            seqs = L47.sequences(norm)
            fs = visites(seqs)
            fiches += detail_moteur(seqs, fs, pr)
    afficher(f"MOTEUR : {len(chemins)} matchs", fiches, 2 * len(chemins), True)


if __name__ == "__main__":
    if len(sys.argv) == 3 and sys.argv[1] == "reel":
        reel(sys.argv[2])
    elif len(sys.argv) >= 3 and sys.argv[1] == "moteur":
        moteur(sys.argv[2:])
    else:
        print(__doc__)
