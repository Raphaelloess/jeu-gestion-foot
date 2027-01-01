#!/usr/bin/env python3
"""Lot 61 : la temporisation du porteur et le duel qu'il prévoit, mesurés sur les journaux et les notes du porteur. Rien ici ne touche au moteur.

  python3 -I specs/moteur-de-match/calculs/temporisation_du_porteur_lot_61.py mesure JOURNAL:DECISIONS [JOURNAL:DECISIONS ...]
  python3 -I specs/moteur-de-match/calculs/temporisation_du_porteur_lot_61.py duel    JOURNAL:DECISIONS [JOURNAL:DECISIONS ...]
  python3 -I specs/moteur-de-match/calculs/temporisation_du_porteur_lot_61.py arrets  JOURNAL:DECISIONS [JOURNAL:DECISIONS ...]
  python3 -I specs/moteur-de-match/calculs/temporisation_du_porteur_lot_61.py sous3   JOURNAL:DECISIONS [JOURNAL:DECISIONS ...]
  python3 -I specs/moteur-de-match/calculs/temporisation_du_porteur_lot_61.py horizon DECISIONS [DECISIONS ...]   (seulement les fichiers de notes)

JOURNAL et DECISIONS sont ceux de « ./simu match --graine N --lots ... --notes-du-porteur » (sorties/matchs/match-N.journal.jsonl et match-N.decisions.jsonl).

Définitions (écrites avant les chiffres, les mêmes partout ; celles du lot 60 pour la vitesse, les possessions et les arrêts) :
 - une décision « de jeu » d'un joueur de champ est une ligne « cas = jeu » des notes du porteur ; son pas est le pas où le geste est joué ; la photo lue est la trame du pas d'avant ;
 - « adversaire proche » : la distance du plus proche adversaire de CHAMP (pas le gardien) sur la trame du pas d'avant ;
 - « coéquipier libre devant » : un coéquipier de champ à 5 m ou plus devant le porteur (sens de l'attaque), à 40 m ou moins, dont l'adversaire le plus proche (gardien compris) est à 4 m ou plus ;
 - « appel » (ce que la règle R292 lit, LeLot61.cs) : un coéquipier de champ devant le porteur, à 25 m ou moins de lui, dont l'adversaire le plus proche (gardien compris) est à 4 m ou plus, et dont la vitesse (distance entre les trames d'avant
   divisée par 0,1 s) dans le sens de l'attaque est de 3 m/s ou plus (les seuils « passe_sure.longueur_max », « occasion.demarque_min » et « elan.vitesse_min » du fichier de réglages) ;
 - « appel large » (la première mesure du lot, gardée pour comparaison) : un coéquipier libre devant à 5 m ou plus, à 40 m ou moins, qui court vers l'avant à 2,5 m/s ou plus ;
 - une « attente » est une suite de décisions « temporisation » du même porteur, à « decision.periode » (5 pas) d'intervalle, dans la même possession ; sa durée réelle est le nombre de pas, depuis la première décision, où le motif de la trame est « temporisation » et le ballon est tenu, sans interruption ;
 - « gain attendu » d'une temporisation : n_etoile − q quand sa composante est « attente » (la meilleure passe dans une demi-seconde vaut plus que la valeur du lieu), sinon 0 : ce que la note de temporisation promet de plus que garder le ballon sans attendre ;
 - « vitesse avant » : la moyenne des 5 pas qui précèdent la décision (le ballon tenu) ; « vitesse après » : la moyenne des 5 pas qui la suivent ; « arrêt » : le porteur va à 3 m/s ou plus puis passe sous 1 m/s dans la seconde qui suit (lot 60).
"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import conduite_avec_ballon_lot_60 as c  # noqa: E402

DT = 0.1
CATEGORIES = (("< 2 m", 0.0, 2.0), ("2 à 4 m", 2.0, 4.0), ("4 m ou plus", 4.0, 1e9))


def categorie(adv):
    for nom, a, b in CATEGORIES:
        if a <= adv < b:
            return nom
    return CATEGORIES[-1][0]


def vecteur(m, p, cle):
    """La vitesse (vx, vy) en m/s entre les trames p-1 et p."""
    a, b = c.position(m, p - 1, cle), c.position(m, p, cle)
    if a is None or b is None:
        return None
    return ((b[0] - a[0]) / DT, (b[1] - a[1]) / DT)


def coequipiers_devant(m, p, cle, sens):
    """Sur la trame p : (un coéquipier libre devant ?, un appel large ?, un appel au sens de la règle ?), tels que définis en tête de fichier."""
    t = m["trames"][p]
    px, py = t[2][cle][:2]
    libre, appel_large, appel = False, False, False
    for autre, (ax, ay, _mo, _ge) in t[2].items():
        if autre[0] != cle[0] or autre[1] == 1 or autre == cle:
            continue
        proche = min(((bx - ax) ** 2 + (by - ay) ** 2) ** 0.5 for b, (bx, by, _m, _g) in t[2].items() if b[0] != cle[0])
        d = ((ax - px) ** 2 + (ay - py) ** 2) ** 0.5
        v = vecteur(m, p, autre)
        devant = sens * (ax - px)
        if devant > 0.0 and d <= 25.0 and proche >= 4.0 and v is not None and sens * v[0] >= 3.0:
            appel = True
        if devant < 5.0 or d > 40.0 or proche < 4.0:
            continue
        libre = True
        if v is not None and sens * v[0] >= 2.5:
            appel_large = True
    return libre, appel_large, appel


def vitesse_moyenne(m, cle, a, b):
    """La vitesse moyenne des pas a à b inclus, ballon tenu par cle, ou None."""
    vs = [c.vitesse(m, p, cle) for p in range(a, b + 1) if c.tient(m, p, cle) and c.vitesse(m, p, cle) is not None]
    return sum(vs) / len(vs) if vs else None


def decisions_du_match(m):
    """Les décisions de jeu des joueurs de champ, avec leur possession (p0, p1) et ce qu'il faut pour les classer."""
    sortie = []
    poss_par_joueur = {}
    for poss in c.possessions(m):
        poss_par_joueur.setdefault(poss["cle"], []).append(poss)
    for cle, decs in m["decisions"].items():
        if cle[1] == 1:
            continue
        for d in sorted(decs, key=lambda x: x["pas"]):
            p = d["pas"] - 1
            if p not in m["trames"] or (p - 5) not in m["trames"]:
                continue
            poss = next((q for q in poss_par_joueur.get(cle, []) if q["p0"] <= p <= q["p1"]), None)
            if poss is None:
                continue
            sortie.append((cle, d, poss))
    return sortie


def note_de(options, nom):
    return next((o for o in options if o["option"] == nom), None)


# ------------------------------------------------------------------ mode « mesure »
def mesure(matchs):
    toutes = 0
    choix = {}
    lignes = []  # une ligne par décision de temporisation
    par_categorie = {}
    for m in matchs:
        decs = decisions_du_match(m)
        precedente = {}  # cle -> (pas de la décision d'avant, poss p0, était une temporisation)
        episodes = []
        for cle, d, poss in decs:
            toutes += 1
            nom = d["choix"].split("_")[0] if d["choix"] else "(rien)"
            adv, _n3 = c.adversaire_proche(m, d["pas"] - 1, cle)
            cat = categorie(adv if adv is not None else 99.0)
            choix[nom] = choix.get(nom, 0) + 1
            par_categorie.setdefault(cat, {}).setdefault(nom, 0)
            par_categorie[cat][nom] += 1
            if d["choix"] != "temporisation":
                precedente[cle] = (d["pas"], poss["p0"], False)
                continue
            sens = c.sens_a(m["sens"], d["pas"], cle[0])
            libre, appel_large, appel = coequipiers_devant(m, d["pas"] - 1, cle, sens)
            temporisation = note_de(d["options"], "temporisation")
            autres = [o for o in d["options"] if o["option"] != "temporisation"]
            meilleure = max(autres, key=lambda o: o["note"]) if autres else None
            gain = 0.0
            if temporisation is not None and temporisation.get("composante") == "attente" and temporisation.get("n_etoile") is not None:
                gain = temporisation["n_etoile"] - temporisation["q"]
            ecart = (temporisation["note"] - meilleure["note"]) if (temporisation is not None and meilleure is not None) else None
            ecart_sans_bruit = (temporisation["note_sans_bruit"] - meilleure["note_sans_bruit"]) if (temporisation is not None and meilleure is not None) else None
            v_av = vitesse_moyenne(m, cle, d["pas"] - 5, d["pas"] - 1)
            v_ap = vitesse_moyenne(m, cle, d["pas"], d["pas"] + 4)
            v_min = min([c.vitesse(m, p, cle) for p in range(d["pas"], d["pas"] + 10) if c.tient(m, p, cle) and c.vitesse(m, p, cle) is not None] or [float("nan")])
            suite = precedente.get(cle) is not None and precedente[cle][2] and precedente[cle][1] == poss["p0"] and d["pas"] - precedente[cle][0] == 5
            ligne = {"cle": cle, "pas": d["pas"], "adv": adv if adv is not None else 99.0, "cat": cat, "libre": libre, "appel_large": appel_large, "appel": appel,
                     "gain": gain, "ecart": ecart, "ecart_sb": ecart_sans_bruit, "composante": (temporisation or {}).get("composante"),
                     "meilleure": meilleure["option"] if meilleure else None, "v_av": v_av, "v_ap": v_ap, "v_min": v_min, "suite": suite, "pression": d["pression"]}
            lignes.append(ligne)
            precedente[cle] = (d["pas"], poss["p0"], True)
            # la durée réelle de l'attente, comptée depuis la première décision de l'attente
            if not suite:
                n = 0
                p = d["pas"]
                while p <= poss["p1"] and c.tient(m, p, cle) and m["trames"][p][2][cle][2] == "temporisation" and n < 200:
                    n += 1
                    p += 1
                ligne["duree_pas"] = n
                episodes.append(ligne)
        m["_episodes"] = episodes
    n_t = len(lignes)
    print("%d match(s) ; %d décisions de jeu de joueurs de champ ; %d temporisations (%.1f %%)" % (len(matchs), toutes, n_t, 100.0 * n_t / toutes))
    print("choix : " + " ; ".join("%s %.1f %%" % (k, 100.0 * v / toutes) for k, v in sorted(choix.items(), key=lambda kv: -kv[1])))
    print()
    print("Part de temporisation par adversaire proche (toutes les décisions de jeu) :")
    for nom, _a, _b in CATEGORIES:
        tot = sum(par_categorie.get(nom, {}).values())
        if tot:
            print("  %-12s %6d décisions : %s" % (nom, tot, " ; ".join("%s %.1f %%" % (k, 100.0 * v / tot) for k, v in sorted(par_categorie[nom].items(), key=lambda kv: -kv[1])[:5])))
    print()
    print("Les %d temporisations, par adversaire proche et par présence d'un coéquipier libre devant / d'un appel :" % n_t)
    print("  %-12s %6s %8s %14s %12s %10s %10s %12s %12s %10s" % ("adversaire", "décis.", "part", "libre devant", "appel large", "appel", "gain>0", "vit. avant", "vit. après", "pression"))
    for nom, _a, _b in CATEGORIES + (("toutes", 0, 0),):
        sel = [l for l in lignes if nom == "toutes" or l["cat"] == nom]
        if not sel:
            continue
        def moy(cle_, filtre=lambda l: True):
            vs = [l[cle_] for l in sel if filtre(l) and l[cle_] is not None and l[cle_] == l[cle_]]
            return sum(vs) / len(vs) if vs else float("nan")
        print("  %-12s %6d %7.1f %% %13.1f %% %11.1f %% %9.1f %% %9.1f %% %10.2f %12.2f %10.2f" % (
            nom, len(sel), 100.0 * len(sel) / n_t, 100.0 * sum(1 for l in sel if l["libre"]) / len(sel), 100.0 * sum(1 for l in sel if l["appel_large"]) / len(sel), 100.0 * sum(1 for l in sel if l["appel"]) / len(sel),
            100.0 * sum(1 for l in sel if l["gain"] > 0) / len(sel), moy("v_av"), moy("v_ap"), moy("pression")))
    print()
    justifiees = [l for l in lignes if l["adv"] < 2.0 and not l["appel"]]
    loin = [l for l in lignes if l["adv"] >= 4.0]
    libres = [l for l in lignes if l["libre"]]
    print("Justifiées (adversaire de champ à moins de 2 m et aucun appel) : %d (%.1f %%)" % (len(justifiees), 100.0 * len(justifiees) / n_t))
    print("Adversaire à 4 m ou plus : %d (%.1f %%) ; coéquipier libre devant : %d (%.1f %%) ; appel large : %d (%.1f %%) ; appel (règle) : %d (%.1f %%)" % (
        len(loin), 100.0 * len(loin) / n_t, len(libres), 100.0 * len(libres) / n_t, sum(1 for l in lignes if l["appel_large"]), 100.0 * sum(1 for l in lignes if l["appel_large"]) / n_t,
        sum(1 for l in lignes if l["appel"]), 100.0 * sum(1 for l in lignes if l["appel"]) / n_t))
    print("Adversaire à 2 m ou plus ET aucun coéquipier libre devant (première mesure du lot : rien ne justifie de protéger, rien ne s'offre) : %d (%.1f %%)" % (
        sum(1 for l in lignes if l["adv"] >= 2.0 and not l["libre"]), 100.0 * sum(1 for l in lignes if l["adv"] >= 2.0 and not l["libre"]) / n_t))
    r292 = [l for l in lignes if l["adv"] >= 2.0 and not l["appel"]]
    print("Le champ de R292 (adversaire de champ à 2 m ou plus ET aucun appel au sens de la règle) : %d temporisations (%.1f %%)" % (len(r292), 100.0 * len(r292) / n_t))
    print("Adversaire à 2 m ou plus (pas à protéger) : %d (%.1f %%)" % (sum(1 for l in lignes if l["adv"] >= 2.0), 100.0 * sum(1 for l in lignes if l["adv"] >= 2.0) / n_t))
    print()
    print("Note de la temporisation contre la meilleure autre option (bruit compris) :")
    for nom, _a, _b in CATEGORIES + (("toutes", 0, 0),):
        sel = [l for l in lignes if (nom == "toutes" or l["cat"] == nom) and l["ecart"] is not None]
        if not sel:
            continue
        e = sorted(l["ecart"] for l in sel)
        esb = sorted(l["ecart_sb"] for l in sel)
        comp = {}
        for l in sel:
            comp[l["composante"]] = comp.get(l["composante"], 0) + 1
        gains = sorted(l["gain"] for l in sel if l["gain"] > 0)
        print("  %-12s écart médian %.4f (sans bruit %.4f), écart sous 0,005 : %.1f %% ; composante : %s ; gain attendu médian quand il y en a un : %s" % (
            nom, e[len(e) // 2], esb[len(esb) // 2], 100.0 * sum(1 for x in e if x < 0.005) / len(e),
            " ".join("%s %.0f %%" % (k, 100.0 * v / len(sel)) for k, v in sorted(comp.items(), key=lambda kv: -kv[1])),
            ("%.4f (%d cas)" % (gains[len(gains) // 2], len(gains))) if gains else "aucun"))
    autres = {}
    for l in lignes:
        autres[l["meilleure"]] = autres.get(l["meilleure"], 0) + 1
    print("  la meilleure autre option : " + " ; ".join("%s %.1f %%" % (k, 100.0 * v / n_t) for k, v in sorted(autres.items(), key=lambda kv: -kv[1])[:6]))
    print()
    eps = [l for m in matchs for l in m["_episodes"]]
    if eps:
        durees = sorted(l["duree_pas"] * DT for l in eps)
        print("Attentes (suites de temporisations) : %d, durée réelle médiane %.1f s, moyenne %.2f s, p90 %.1f s ; d'au moins 1 s : %.1f %% ; d'au moins 2 s : %.1f %%" % (
            len(eps), durees[len(durees) // 2], sum(durees) / len(durees), durees[int(0.9 * len(durees))],
            100.0 * sum(1 for x in durees if x >= 1.0) / len(durees), 100.0 * sum(1 for x in durees if x >= 2.0) / len(durees)))
        for nom, _a, _b in CATEGORIES:
            sel = sorted(l["duree_pas"] * DT for l in eps if l["cat"] == nom)
            if sel:
                print("    adversaire %-12s : %4d attentes, médiane %.1f s, moyenne %.2f s, d'au moins 1 s : %.1f %%" % (nom, len(sel), sel[len(sel) // 2], sum(sel) / len(sel), 100.0 * sum(1 for x in sel if x >= 1.0) / len(sel)))
        ap = [l for l in eps if l["v_av"] is not None and l["v_av"] >= 3.0]
        if ap:
            print("    attentes prises à 3 m/s ou plus (vitesse avant) : %d ; vitesse après %.2f m/s, minimum sur 1 s %.2f m/s" % (
                len(ap), sum(l["v_ap"] for l in ap if l["v_ap"] is not None) / max(1, sum(1 for l in ap if l["v_ap"] is not None)),
                sum(l["v_min"] for l in ap if l["v_min"] == l["v_min"]) / max(1, sum(1 for l in ap if l["v_min"] == l["v_min"]))))


# ------------------------------------------------------------------ mode « duel »
def duel(matchs):
    """Ce que la Décision prévoit pour ses options de conduite, selon la vitesse du porteur et l'adversaire proche."""
    cases = {}
    for m in matchs:
        for cle, d, poss in decisions_du_match(m):
            v = c.vitesse(m, d["pas"] - 1, cle)
            adv, _ = c.adversaire_proche(m, d["pas"] - 1, cle)
            if v is None or adv is None:
                continue
            vb = "< 2 m/s" if v < 2.0 else ("2 à 4 m/s" if v < 4.0 else "4 m/s ou plus")
            ab = categorie(adv)
            nom = d["choix"].split("_")[0] if d["choix"] else "(rien)"
            for o in d["options"]:
                if not o["option"].startswith("conduite"):
                    continue
                k = (ab, vb)
                e = cases.setdefault(k, {"n": 0, "tacle": 0, "arret": 0, "perte": 0.0, "pdef": [], "taclepas": [], "d": 0, "decisions": {}})
                e["n"] += 1
                if o.get("tacle_au_pas") is not None:
                    e["tacle"] += 1
                    e["taclepas"].append(o["tacle_au_pas"])
                if o.get("pdef") is not None:
                    e["pdef"].append(o["pdef"])
                if o.get("arret_par") is not None:
                    e["arret"] += 1
                e["perte"] += o.get("perte") or 0.0
            for k in [(ab, vb)]:
                e = cases.setdefault(k, {"n": 0, "tacle": 0, "arret": 0, "perte": 0.0, "pdef": [], "taclepas": [], "d": 0, "decisions": {}})
                e["d"] += 1
                e["decisions"][nom] = e["decisions"].get(nom, 0) + 1
    print("Options de conduite (les 3 ou 4 directions de chaque décision), par adversaire de champ proche et vitesse du porteur :")
    print("  %-12s %-14s %8s %9s %10s %10s %10s %11s | %s" % ("adversaire", "vitesse", "options", "tacle", "arrêt corps", "pdef moy.", "perte moy.", "pas du tacle", "choix (par décision)"))
    for ab, _a, _b in CATEGORIES:
        for vb in ("< 2 m/s", "2 à 4 m/s", "4 m/s ou plus"):
            e = cases.get((ab, vb))
            if not e or e["n"] == 0:
                continue
            ch = e["decisions"]
            tot = sum(ch.values())
            print("  %-12s %-14s %8d %8.1f %% %9.1f %% %10.3f %10.3f %11s | %s" % (
                ab, vb, e["n"], 100.0 * e["tacle"] / e["n"], 100.0 * e["arret"] / e["n"],
                sum(e["pdef"]) / len(e["pdef"]) if e["pdef"] else float("nan"), e["perte"] / e["n"],
                ("%.1f" % (sum(e["taclepas"]) / len(e["taclepas"]))) if e["taclepas"] else "-",
                " ".join("%s %.0f %%" % (k, 100.0 * v / tot) for k, v in sorted(ch.items(), key=lambda kv: -kv[1])[:4])))


# ------------------------------------------------------------------ mode « arrets »
def arrets(matchs):
    """Les arrêts du porteur et le choix de la décision en cours : part sur une temporisation, selon l'adversaire proche."""
    total, par_choix, par_adv = 0, {}, {}
    for m in matchs:
        for poss in c.possessions(m):
            for fin, choix, adv in c.arrets(m, poss):
                total += 1
                par_choix[choix] = par_choix.get(choix, 0) + 1
                cat = categorie(adv if adv is not None else 99.0)
                par_adv.setdefault(cat, {}).setdefault(choix, 0)
                par_adv[cat][choix] += 1
    print("%d match(s) : %d arrêts (%.1f par match)" % (len(matchs), total, total / len(matchs)))
    print("  par choix de la décision en cours : " + " ; ".join("%s %d (%.1f %%)" % (k, v, 100.0 * v / total) for k, v in sorted(par_choix.items(), key=lambda kv: -kv[1])))
    for nom, _a, _b in CATEGORIES:
        d = par_adv.get(nom, {})
        t = sum(d.values())
        if t:
            print("  adversaire %-12s : %4d arrêts : %s" % (nom, t, " ; ".join("%s %d" % (k, v) for k, v in sorted(d.items(), key=lambda kv: -kv[1])[:4])))


# ------------------------------------------------------------------ mode « sous3 »
def sous3(matchs):
    """D'où viennent les pas de porteur sous 3 m/s : par motif de la trame, par adversaire proche, par temps depuis l'obtention."""
    total, sous = 0, 0
    par_motif, par_adv, par_temps = {}, {}, {}
    vit_motif = {}
    for m in matchs:
        for poss in c.possessions(m):
            for _p, t, v, motif, adv, _n3 in c.pas_de_porteur(m, poss):
                total += 1
                mo = (motif or "?")
                vit_motif.setdefault(mo, []).append(v)
                if v >= 3.0:
                    continue
                sous += 1
                par_motif[mo] = par_motif.get(mo, 0) + 1
                ca = categorie(adv if adv is not None else 99.0)
                par_adv[ca] = par_adv.get(ca, 0) + 1
                ct = "0 à 0,5 s" if t <= 0.5 else ("0,5 à 1 s" if t <= 1.0 else ("1 à 2 s" if t <= 2.0 else "plus de 2 s"))
                par_temps[ct] = par_temps.get(ct, 0) + 1
    print("%d match(s) : %d pas de porteur, %d sous 3 m/s (%.1f %%)" % (len(matchs), total, sous, 100.0 * sous / total))
    print("  vitesse moyenne et part des pas par motif : " + " ; ".join("%s %.2f m/s (%.1f %% des pas)" % (k, sum(v) / len(v), 100.0 * len(v) / total) for k, v in sorted(vit_motif.items(), key=lambda kv: -len(kv[1]))[:5]))
    print("  pas sous 3 m/s par motif : " + " ; ".join("%s %.1f %%" % (k, 100.0 * v / sous) for k, v in sorted(par_motif.items(), key=lambda kv: -kv[1])[:5]))
    print("  pas sous 3 m/s par adversaire de champ proche : " + " ; ".join("%s %.1f %%" % (k, 100.0 * par_adv.get(k, 0) / sous) for k, _a, _b in CATEGORIES))
    print("  pas sous 3 m/s par temps depuis l'obtention : " + " ; ".join("%s %.1f %%" % (k, 100.0 * par_temps.get(k, 0) / sous) for k in ("0 à 0,5 s", "0,5 à 1 s", "1 à 2 s", "plus de 2 s")))


# ------------------------------------------------------------------ mode « horizon »
def horizon(fichiers):
    """Le pas où la Décision prévoit un tacle sur ses options de conduite (« tacle_au_pas »), par tranche de 5 pas (une décision tous les 5 pas) : l'écart entre deux configurations vient-il du duel (chance) ou de la durée prévue ?"""
    import json
    n, t, h, pdef = 0, 0, {}, []
    for chemin in fichiers:
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                d = json.loads(ligne)
                if d.get("genre") != "decision" or d["cas"] != "jeu":
                    continue
                for o in d["options"]:
                    if not o["option"].startswith("conduite"):
                        continue
                    n += 1
                    k = o.get("tacle_au_pas")
                    if k is not None:
                        t += 1
                        b = (k - 1) // 5 * 5 + 1
                        h[b] = h.get(b, 0) + 1
                        if o.get("pdef") is not None:
                            pdef.append(o["pdef"])
    print("%d fichier(s) : %d options de conduite, %d avec un tacle prévu (%.1f %%) ; chance du défenseur prévue moyenne %.3f" % (len(fichiers), n, t, 100.0 * t / n, sum(pdef) / len(pdef)))
    print("  part des options de conduite avec un tacle prévu, par tranche de pas : " + " ; ".join("%d à %d : %.1f %%" % (b, b + 4, 100.0 * v / n) for b, v in sorted(h.items())))
    print("  dont jusqu'au pas 15 : %.1f %% ; après le pas 15 : %.1f %%" % (100.0 * sum(v for b, v in h.items() if b <= 11) / n, 100.0 * sum(v for b, v in h.items() if b > 11) / n))


def main():
    if len(sys.argv) < 3 or sys.argv[1] not in ("mesure", "duel", "arrets", "sous3", "horizon"):
        sys.exit(__doc__)
    if sys.argv[1] == "horizon":
        horizon(sys.argv[2:])
        return
    matchs = c.charger_tout(sys.argv[2:])
    {"mesure": mesure, "duel": duel, "arrets": arrets, "sous3": sous3}[sys.argv[1]](matchs)


if __name__ == "__main__":
    main()
