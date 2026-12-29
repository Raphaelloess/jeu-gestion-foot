#!/usr/bin/env python3
"""Lot 52 : d'où viennent les passes en trop de la configuration F (616 par équipe et par match pour environ 409 dans le réel) : longueur, zone, direction, tempo, retours, séquences.
Réel (Wyscout ouvert 2017-18, cinq championnats) et moteur, même définition des deux côtés, aucune cible.

Usage (depuis la racine du dépôt, données en lecture seule) :
  python3 -I specs/moteur-de-match/calculs/passes_en_trop_lot_52.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/passes_en_trop_lot_52.py moteur journal1.jsonl [journal2.jsonl ...]
  python3 -I specs/moteur-de-match/calculs/passes_en_trop_lot_52.py situations journal1.jsonl decisions1.jsonl [journal2.jsonl decisions2.jsonl ...]
  python3 -I specs/moteur-de-match/calculs/passes_en_trop_lot_52.py possessions decisions1.jsonl [decisions2.jsonl ...]
  python3 -I specs/moteur-de-match/calculs/passes_en_trop_lot_52.py gamma

DÉFINITIONS (celles des lots 47 à 49 : événements normalisés de `entrees_dans_la_zone_lot_48.py`) : une passe = événement « passe » hors centre, hors remise en jeu ; longueur = distance du départ à l'arrivée
(positions[1] du réel, point visé du moteur) ; « vers l'avant » : l'arrivée est à plus de 5 m plus loin en x que le départ, « arrière » à plus de 5 m moins loin, « latérale » sinon ; tiers de départ : x < -17,5
défensif, < 17,5 milieu, sinon offensif. Intervalle entre deux passes = temps de début à temps de début de deux passes consécutives d'une même séquence (celle du lot 47). RETOUR : une passe précise suivie
dans les 3 s par une passe de la même équipe qui part à 4 m ou moins de son arrivée et arrive à 3 m ou moins de son départ (lieux seulement : le réel n'a pas le receveur).

Mode « situations » (moteur seul : le réel n'a pas la position des adversaires) : chaque passe du journal est jointe à la décision du passeur (même pas, même équipe, même numéro) des notes du porteur ;
sorties : la passe par pression du passeur, par distance de l'adversaire le plus proche du passeur, par distance de l'adversaire du receveur, et les passes courtes qui ne gagnent rien
(moins de 10 m, gain de 5 m ou moins vers l'avant) selon la pression, la valeur du lieu d'arrivée (q de la passe contre q de la meilleure conduite de la même décision) et la durée de garde.
"""
import importlib.util
import json
import math
import os
import sys
from collections import Counter, defaultdict

ICI = os.path.dirname(os.path.abspath(__file__))
_spec = importlib.util.spec_from_file_location("l48", os.path.join(ICI, "entrees_dans_la_zone_lot_48.py"))
L = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(L)
L47 = L.L47
LONGUEURS = ((0, 5, "moins de 5 m"), (5, 10, "5 a 10 m"), (10, 20, "10 a 20 m"), (20, 30, "20 a 30 m"), (30, 1e9, "30 m et plus"))
TIERS = ("defensif", "milieu", "offensif")


def tiers(x):
    return "defensif" if x < -17.5 else ("milieu" if x < 17.5 else "offensif")


def direction(e):
    dx = e["x1"] - e["x0"]
    return "avant" if dx > 5 else ("arriere" if dx < -5 else "lat")


def longueur(e):
    return math.hypot(e["x1"] - e["x0"], e["y1"] - e["y0"])


def classe(d):
    for lo, hi, nom in LONGUEURS:
        if lo <= d < hi:
            return nom
    return LONGUEURS[-1][2]


def quantile(l, q):
    if not l:
        return float("nan")
    s = sorted(l)
    i = q * (len(s) - 1)
    a = int(i)
    b = min(a + 1, len(s) - 1)
    return s[a] + (s[b] - s[a]) * (i - a)


def lire(mode, args):
    per, n = [], 0
    if mode == "moteur":
        for ch in args:
            ps, _ = L.lire_moteur(ch)
            per += ps
            n += 1
    else:
        for nom in L47.FICHIERS:
            pm = defaultdict(list)
            for e in json.load(open(f"{args[0]}/events_{nom}.json")):
                pm[(e["matchId"], e["matchPeriod"])].append(e)
            n += len({m for m, _ in pm})
            for (m, p), evs in pm.items():
                if p not in ("1H", "2H"):
                    continue
                evs.sort(key=lambda e: (e["eventSec"], e["id"]))
                per.append(L.evenements_reel(evs))
    return per, n


def est_passe(e):
    return e["genre"] == "passe" and not e["centre"] and e["x1"] is not None


def mesurer(per, n):
    em = 2.0 * n
    toutes = []
    par_cellule = Counter()
    for norm in per:
        for e in norm:
            if not est_passe(e):
                continue
            toutes.append(e)
            par_cellule[(tiers(e["x0"]), direction(e), classe(longueur(e)))] += 1
    lg = [longueur(e) for e in toutes]
    centres = sum(1 for norm in per for e in norm if e["genre"] == "passe" and e["centre"])
    print(f"passes (hors centres, hors remises) : {len(toutes) / em:.2f} par equipe et par match ; centres : {centres / em:.2f}")
    print(f"longueur : mediane {quantile(lg, 0.5):.1f} m, moyenne {sum(lg) / len(lg):.1f} m, 1er quartile {quantile(lg, 0.25):.1f} m, 3e quartile {quantile(lg, 0.75):.1f} m")
    print("PAR LONGUEUR (par equipe et par match ; part)")
    for lo, hi, nom in LONGUEURS:
        k = sum(1 for d in lg if lo <= d < hi)
        print(f"  {nom:14s} {k / em:7.2f}  {100.0 * k / len(lg):5.1f} %")
    print("PAR TIERS DE DEPART x DIRECTION (par equipe et par match)")
    for t in TIERS:
        for d in ("avant", "lat", "arriere"):
            tot = sum(v for (tt, dd, _), v in par_cellule.items() if tt == t and dd == d)
            print(f"  {t:9s} {d:8s} {tot / em:7.2f}")
    print("PAR TIERS x DIRECTION x LONGUEUR (par equipe et par match) : cellule ; valeur")
    for t in TIERS:
        for d in ("avant", "lat", "arriere"):
            for lo, hi, nom in LONGUEURS:
                print(f"  CELLULE {t} {d} {nom} : {par_cellule[(t, d, nom)] / em:.3f}")
    # séquences et tempo
    nseq = 0
    passes_seq = []
    intervalles = []
    n_passes_seq = 0
    for norm in per:
        for equipe, evs, raison, fin in L47.sequences(norm):
            ps = [e for e in evs if est_passe(e)]
            if not ps and not evs:
                continue
            if evs[0]["genre"] == "remise" and False:
                continue
            nseq += 1
            passes_seq.append(len(ps))
            n_passes_seq += len(ps)
            for a, b in zip(ps, ps[1:]):
                intervalles.append(b["t"] - a["t"])
    print(f"SEQUENCES : {nseq / em:.2f} par equipe et par match, {n_passes_seq / nseq:.2f} passes par sequence ; au moins 4 passes : {100.0 * sum(1 for k in passes_seq if k >= 4) / nseq:.1f} % ;"
          f" au moins 8 passes : {100.0 * sum(1 for k in passes_seq if k >= 8) / nseq:.1f} % ; sequences de 0 passe : {100.0 * sum(1 for k in passes_seq if k == 0) / nseq:.1f} %")
    print(f"INTERVALLE ENTRE DEUX PASSES D'UNE MEME SEQUENCE ({len(intervalles)} cas) : mediane {quantile(intervalles, 0.5):.2f} s, 1er quartile {quantile(intervalles, 0.25):.2f} s, "
          f"3e quartile {quantile(intervalles, 0.75):.2f} s, moins de 1,5 s : {100.0 * sum(1 for v in intervalles if v < 1.5) / len(intervalles):.1f} %, plus de 4 s : {100.0 * sum(1 for v in intervalles if v > 4) / len(intervalles):.1f} %")
    bornes = ((0, 1), (1, 1.5), (1.5, 2), (2, 3), (3, 4), (4, 6), (6, 1e9))
    print("  histogramme de l'intervalle : " + " ; ".join(f"{lo} a {hi if hi < 1e8 else 'plus'} s : {100.0 * sum(1 for v in intervalles if lo <= v < hi) / len(intervalles):.1f} %" for lo, hi in bornes))
    par_tiers_i = defaultdict(list)
    for norm in per:
        for equipe, evs, raison, fin in L47.sequences(norm):
            ps = [e for e in evs if est_passe(e)]
            for a, b in zip(ps, ps[1:]):
                par_tiers_i[tiers(a["x0"])].append(b["t"] - a["t"])
    print("  intervalle moyen par tiers de la premiere passe : " + " ; ".join(f"{t} {sum(par_tiers_i[t]) / len(par_tiers_i[t]):.2f} s" for t in TIERS))
    # passes courtes qui ne gagnent rien, et retours
    sur_place = sum(1 for e in toutes if longueur(e) < 10 and e["x1"] - e["x0"] <= 5)
    sur_place_ok = sum(1 for e in toutes if longueur(e) < 10 and e["x1"] - e["x0"] <= 5 and e["ok"])
    print(f"PASSES COURTES SANS GAIN (moins de 10 m, gain d'au plus 5 m vers l'avant) : {sur_place / em:.2f} par equipe et par match ({100.0 * sur_place / len(toutes):.1f} % des passes) ; precises {sur_place_ok / em:.2f}")
    retours = precises = 0
    for norm in per:
        ps = [e for e in norm if est_passe(e)]
        for i, a in enumerate(ps):
            if not a["ok"]:
                continue
            precises += 1
            for b in ps[i + 1:i + 4]:
                if b["t"] - a["t"] > 3.0:
                    break
                if b["equipe"] == a["equipe"] and math.hypot(b["x0"] - a["x1"], b["y0"] - a["y1"]) <= 4.0 and math.hypot(b["x1"] - a["x0"], b["y1"] - a["y0"]) <= 3.0:
                    retours += 1
                    break
    print(f"RETOURS (A vers B puis B vers A en 3 s) : {retours / em:.2f} par equipe et par match ({100.0 * retours / precises:.1f} % des passes precises)")
    ok = sum(1 for e in toutes if e["ok"])
    print(f"precision : {100.0 * ok / len(toutes):.1f} %")


# ----------------------------------------------------------------------------- mode « situations » (moteur seul)
def lire_situations(args):
    """(liste de passes jointes à leur décision). Repère de l'équipe : x croissant vers le but adverse."""
    sorties = []
    nm = 0
    for jc, dc in zip(args[0::2], args[1::2]):
        nm += 1
        sens, evs = [], []
        with open(jc, encoding="utf-8") as f:
            for ligne in f:
                if ligne.startswith('{"type":"evenement"'):
                    e = json.loads(ligne)
                    if e["genre"] == "debut_de_periode":
                        sens.append((e["pas"], e["sens"]))
                    elif e["genre"] == "passe" and e.get("remise", "non") == "non" and e.get("point_vise"):
                        evs.append(e)
        decisions = {}
        with open(dc, encoding="utf-8") as f:
            for ligne in f:
                if ligne.startswith('{"genre":"decision"'):
                    d = json.loads(ligne)
                    decisions[(d["pas"], d["equipe"], d["numero"])] = d
        for e in evs:
            s = sens[0][1]
            for p, dd in sens:
                if p <= e["pas"]:
                    s = dd
            s = s[e["equipe"]]
            x0, y0 = e["position"][0] * s, e["position"][1] * s
            x1, y1 = e["point_vise"][0] * s, e["point_vise"][1] * s
            d = decisions.get((e["pas"], e["equipe"], e["joueur"]))
            sorties.append({"x0": x0, "y0": y0, "x1": x1, "y1": y1, "ok": e["issue"] == "recue", "vise": e.get("vise"), "d": d, "pas": e["pas"], "equipe": e["equipe"], "joueur": e["joueur"]})
    return sorties, nm


def option_choisie(d):
    if d is None:
        return None
    for o in d["options"]:
        if o["option"] == d["choix"] and o.get("cible") == d["choix_cible"]:
            return o
    return None


def meilleure_conduite(d):
    meilleure = None
    for o in d["options"]:
        if o["option"].startswith("conduite") and (meilleure is None or o["note"] > meilleure["note"]):
            meilleure = o
    return meilleure


def part(k, n):
    return f"{k:7.2f} ({100.0 * k / n:5.1f} %)" if n else "-"


def situations(args):
    ps, nm = lire_situations(args)
    em = 2.0 * nm
    print(f"{nm} matchs, {len(ps)} passes jointes ; sans decision jointe : {sum(1 for p in ps if p['d'] is None)}")
    jointes = [p for p in ps if p["d"] is not None]
    tot = len(jointes)
    print(f"PASSES (hors centres) par equipe et par match : {len(ps) / em:.2f}")
    # pression et adversaire le plus proche du passeur
    print("PAR PRESSION DU PASSEUR (R35) : par equipe et par match (part)")
    for nom, lo, hi in (("aucune (0)", -1, 1e-9), ("0 a 0,5 exclu", 1e-9, 0.5), ("0,5 a 0,9", 0.5, 0.9), ("0,9 et plus", 0.9, 9)):
        k = sum(1 for p in jointes if lo < p["d"]["pression"] <= hi) if lo < 0 else sum(1 for p in jointes if lo < p["d"]["pression"] <= hi)
        print(f"  {nom:16s} {part(k / em, tot / em)}")
    print("PAR DISTANCE DE L'ADVERSAIRE LE PLUS PROCHE DU PASSEUR")
    for nom, lo, hi in (("moins de 2 m", 0, 2), ("2 a 5 m", 2, 5), ("5 a 10 m", 5, 10), ("10 m et plus", 10, 1e9)):
        k = sum(1 for p in jointes if p["d"]["adv_proche_m"] is not None and lo <= p["d"]["adv_proche_m"] < hi)
        print(f"  {nom:16s} {part(k / em, tot / em)}")
    print("PAR DISTANCE DE L'ADVERSAIRE LE PLUS PROCHE DU RECEVEUR (option jouee)")
    for nom, lo, hi in (("moins de 2 m", 0, 2), ("2 a 5 m", 2, 5), ("5 a 10 m", 5, 10), ("10 m et plus", 10, 1e9)):
        k = 0
        for p in jointes:
            o = option_choisie(p["d"])
            if o is not None and o.get("adv_receveur_m") is not None and lo <= o["adv_receveur_m"] < hi:
                k += 1
        print(f"  {nom:16s} {part(k / em, tot / em)}")
    # passes courtes qui ne gagnent rien
    def courte_sans_gain(p):
        return math.hypot(p["x1"] - p["x0"], p["y1"] - p["y0"]) < 10 and p["x1"] - p["x0"] <= 5

    csg = [p for p in jointes if courte_sans_gain(p)]
    print(f"PASSES COURTES SANS GAIN (moins de 10 m, gain d'au plus 5 m) : {len(csg) / em:.2f} par equipe et par match ({100.0 * len(csg) / tot:.1f} % des passes)")
    for nom, lo, hi in (("passeur sans pression (0)", -1, 1e-9), ("passeur sous pression (> 0)", 1e-9, 9)):
        k = sum(1 for p in csg if lo < p["d"]["pression"] <= hi)
        print(f"  {nom:30s} {part(k / em, len(csg) / em)}")
    print("  dont, la meilleure conduite de la meme decision, apres la passe jouee :")
    delta = []
    for p in csg:
        o = option_choisie(p["d"])
        c = meilleure_conduite(p["d"])
        if o is None or c is None:
            continue
        delta.append((o["q"] - c["q"], o["note"], c["note"], o["p"], c["p"], c["longueur_m"]))
    if delta:
        dq = [x[0] for x in delta]
        print(f"    q de la passe moins q de la meilleure conduite : mediane {quantile(dq, 0.5) * 1000:.2f} pour mille, quartiles {quantile(dq, 0.25) * 1000:.2f} ; {quantile(dq, 0.75) * 1000:.2f}")
        print(f"    note de la passe moins note de la conduite : mediane {quantile([x[1] - x[2] for x in delta], 0.5) * 1000:.2f} pour mille ; passe meilleure par la note : {100.0 * sum(1 for x in delta if x[1] > x[2]) / len(delta):.1f} %")
        print(f"    reussite estimee de la passe : mediane {quantile([x[3] for x in delta], 0.5):.3f} ; de la conduite : mediane {quantile([x[4] for x in delta], 0.5):.3f}")
    print("  par possession (garde du ballon avant la passe, pas de 0,1 s) :")
    for nom, lo, hi in (("moins de 1 s", 0, 10), ("1 a 2 s", 10, 20), ("2 a 4 s", 20, 40), ("4 s et plus", 40, 10 ** 9)):
        k = sum(1 for p in csg if lo <= p["d"]["possession_pas"] < hi)
        print(f"    {nom:14s} {part(k / em, len(csg) / em)}")
    print("  par choix de R49 avant la regle de lot (non lisible : le journal garde le choix final) ; par la cible : joueur qui passe vers un partenaire a moins de 10 m dont l'adversaire est a plus de 5 m :")
    libres = 0
    for p in csg:
        o = option_choisie(p["d"])
        if o is not None and o.get("adv_receveur_m") is not None and o["adv_receveur_m"] > 5:
            libres += 1
    print(f"    receveur libre (adversaire a plus de 5 m) : {part(libres / em, len(csg) / em)}")
    # espace devant : la conduite etait-elle libre ?
    print("ESPACE DEVANT LE PASSEUR (decision ou une conduite vers le but ou l'aile existe, adversaire le plus proche du point d'arrivee de la conduite)")
    n_esp = 0
    libre = 0
    for p in jointes:
        c = meilleure_conduite(p["d"])
        if c is None:
            continue
        n_esp += 1
        if c.get("fermeture") is not None and c["fermeture"] < 0.05 and p["d"]["pression"] < 0.2:
            libre += 1
    print(f"  passes dont le passeur avait une conduite sans fermeture (< 0,05) et sans pression (< 0,2) : {part(libre / em, n_esp / em)}")
    # passes jouees par une regle de lot : l'option jouee n'a pas la note la plus haute (R49 retiendrait l'autre)
    par_regle = [p for p in jointes if option_choisie(p["d"]) is not None and option_choisie(p["d"])["note"] < max(o["note"] for o in p["d"]["options"]) - 1e-12]
    print(f"PASSES JOUEES PAR UNE REGLE DE LOT (la note de la passe jouee n'est pas la plus haute de la decision) : {part(len(par_regle) / em, tot / em)}")
    print(f"  dont passeur sous pression (> 0) {part(sum(1 for p in par_regle if p['d']['pression'] > 0) / em, len(par_regle) / em)} ; passes de moins de 10 m {part(sum(1 for p in par_regle if math.hypot(p['x1'] - p['x0'], p['y1'] - p['y0']) < 10) / em, len(par_regle) / em)}")
    # premiere decision : la passe lachee 0,2 s apres le controle
    premiere = [p for p in jointes if p["d"]["possession_pas"] <= 2]
    libres_premiere = [p for p in premiere if p["d"]["adv_proche_m"] is None or p["d"]["adv_proche_m"] >= 4.0]
    print(f"PASSES A LA PREMIERE DECISION (0,2 s apres le controle) : {part(len(premiere) / em, tot / em)} ; avec l'adversaire le plus proche a 4 m ou plus : {part(len(libres_premiere) / em, len(premiere) / em)}")
    # valeur du lieu d'arrivee : la passe contre la meilleure conduite sure, passeur libre (a 4 m ou plus)
    libres = [p for p in jointes if p["d"]["adv_proche_m"] is None or p["d"]["adv_proche_m"] >= 4.0]
    n_libres = len(libres)
    inutiles = []
    for p in libres:
        o = option_choisie(p["d"])
        sures = [x for x in p["d"]["options"] if x["option"].startswith("conduite") and x["p"] >= 0.7]
        if o is None or not sures:
            continue
        c = max(sures, key=lambda x: x["note"])
        if o["q"] <= c["q"]:
            inutiles.append(p)
    print(f"PASSEUR LIBRE (adversaire a 4 m ou plus) : {part(n_libres / em, tot / em)} ; sa passe a un lieu d'arrivee qui ne vaut pas plus que celui de sa meilleure conduite sure (q de la passe <= q de la conduite) : {part(len(inutiles) / em, n_libres / em)}")
    print(f"  dont de moins de 10 m : {part(sum(1 for p in inutiles if math.hypot(p['x1'] - p['x0'], p['y1'] - p['y0']) < 10) / em, len(inutiles) / em)}")
    # tiers
    print("PAR TIERS DE DEPART (passes courtes sans gain, par equipe et par match)")
    for t in TIERS:
        k = sum(1 for p in csg if tiers(p["x0"]) == t)
        tt = sum(1 for p in jointes if tiers(p["x0"]) == t)
        print(f"  {t:9s} {k / em:6.2f} sur {tt / em:6.2f} passes")


def gamma():
    """La possession individuelle réelle (J1 League 2020-21, recherche/statistiques/08, fait 1) : loi gamma de forme 2,29 et d'échelle 1,09 s. Fonction de répartition par intégration (pas de 1 ms)."""
    k, th = 2.29, 1.09

    def pdf(x):
        return x ** (k - 1) * math.exp(-x / th) / (math.gamma(k) * th ** k)

    def cdf(t, n=4000):
        h = t / n
        return sum(pdf((i + 0.5) * h) * h for i in range(n))

    print(f"loi gamma de forme {k} et d'echelle {th} s : moyenne {k * th:.2f} s")
    for t in (0.2, 0.5, 0.7, 1.0, 1.5, 2.0, 3.0, 5.0):
        print(f"  possessions de {t} s ou moins : {100.0 * cdf(t):.1f} %")
    for q in (0.05, 0.10, 0.25, 0.50):
        lo, hi = 0.0, 30.0
        for _ in range(60):
            m = (lo + hi) / 2
            if cdf(m) < q:
                lo = m
            else:
                hi = m
        print(f"  centile {int(q * 100)} : {lo:.2f} s")


def possessions(args):
    """La possession individuelle du moteur : une suite de décisions du même joueur dont « possession_pas » croît ; sa durée est celle de la dernière décision de la suite (la décision qui rend le ballon)."""
    fins = []
    for chemin in args:
        courant = None
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if not ligne.startswith('{"genre":"decision"'):
                    continue
                d = json.loads(ligne)
                if d["cas"] != "jeu":
                    continue
                cle = (d["equipe"], d["numero"])
                if courant and cle == courant[0] and d["possession_pas"] > courant[1]:
                    courant = (cle, d["possession_pas"], d["choix"])
                else:
                    if courant:
                        fins.append(courant)
                    courant = (cle, d["possession_pas"], d["choix"])
        if courant:
            fins.append(courant)
    h = [x[1] * 0.1 for x in fins]
    print(f"{len(args)} matchs, {len(fins) / len(args):.1f} possessions individuelles par match ; moyenne {sum(h) / len(h):.2f} s, mediane {quantile(h, 0.5):.2f} s")
    for t in (0.3, 0.5, 1.0, 1.5, 2.0, 3.0, 5.0):
        print(f"  possessions de {t} s ou moins : {100.0 * sum(1 for x in h if x <= t + 1e-9) / len(h):.1f} %")
    passes = [x for x in fins if x[2] in ("passe_sol", "passe_lobee")]
    print(f"  possessions finies par une passe : {100.0 * len(passes) / len(fins):.1f} % ; par une passe a la premiere decision (0,2 s) : {100.0 * sum(1 for x in passes if x[1] <= 2) / len(fins):.1f} % des possessions")


def main():
    mode = sys.argv[1]
    if mode == "gamma":
        gamma()
        return
    if mode == "possessions":
        possessions(sys.argv[2:])
        return
    if mode == "situations":
        situations(sys.argv[2:])
        return
    per, n = lire(mode, sys.argv[2:])
    print(f"{mode} : {n} matchs")
    mesurer(per, n)


if __name__ == "__main__":
    main()
