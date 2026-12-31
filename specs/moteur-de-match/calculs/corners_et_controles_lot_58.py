#!/usr/bin/env python3
"""Lot 58 : la première touche d'un ballon haut ou rapide (corner, centre, passe lobée, passe au sol rapide), mesurée sur les journaux du moteur.
Rien ici ne touche au moteur. Définitions (écrites avant les chiffres, les mêmes partout) :

 - un pas dure 0,1 s ; « la frappe » est un événement « centre » ou « passe » du journal qui a un « touche_par » (celui qui a touché le ballon en premier) ; son pas d'arrivée est « pas_fin » ;
 - « le corner centré » : la frappe de « remise » « corner » de genre « centre » ; « le corner joué à deux » : la frappe de remise « corner » de genre « passe » ;
 - « la première touche » : l'événement du joueur « touche_par » au pas « pas_fin » : « controle_reussi », « controle_rate », « tete » (ligne « tete » : remise ou dégagement), « tete_au_but » (ligne « tir » de partie « tete »),
   « gardien » (le gardien le prend ou le repousse), « autre » (rien lu) ; le moteur ne connaît ni volée ni tir direct du pied sans contrôle (aucune ligne « tir » au pas d'arrivée hors tête) ;
 - la vitesse du ballon à l'arrivée : le champ « vitesse » de la ligne « controle » (horizontale, au contact) ; pour une tête, la distance entre les trames pas_fin-2 et pas_fin-1 divisée par 0,1 s (lue sur trames) ;
 - la hauteur : celle de la ligne « controle » ou « tete » ;
 - « adversaires à moins de 2 m » : les joueurs de l'autre équipe (gardien compris) à 2 m ou moins du receveur sur la trame du pas pas_fin-1 (la photo d'un pas montre l'état après le pas) ;
 - « le temps » : (pas_fin - pas de la frappe) / 10, en secondes ;
 - « le geste suivant » : la première ligne « tir », « passe », « centre », « conduite » ou « duel » (dribble : déclencheur « dribble » ; sinon « duel ») du même joueur dans les 30 pas qui suivent pas_fin (3 s) ;
   « tir dans les 3 s » : une ligne « tir » du même joueur dans ces 30 pas.

Modes :
  tableau J.jsonl ...      le tableau par catégorie de frappe (corner centré, corner à deux, centre du jeu, passe lobée, passe au sol à 15 m/s ou plus, passe au sol plus lente)
  corners J.jsonl ...      un corner par ligne (pas, minute, receveur, première touche, vitesse, hauteur, adversaires à 2 m, geste suivant)
  minute J.jsonl DEBUT FIN  les frappes avec première touche d'un attaquant entre les minutes [DEBUT, FIN[ de la première période
  extraire J.jsonl SORTIE.json   garde, d'un journal, les lignes de « analyser » (sans les passes au sol à moins de 12 m/s), les comptes du match (tirs, buts, tirs de 11 à 18 m, corners, fautes, passes, tacles, interceptées, centres), les corners
                                 (qui tire, premier contact, but dans les 10 s, tir dans les 10 s) et les enchaînements « contrôle, dribble gagné, tir » ; le journal peut alors être effacé
  resume SORTIE1.json ...  le tableau d'un jeu de graines à partir des fichiers de « extraire » (moyennes par équipe et par match, première touche des corners, contrôles sur corner)
  ecart A1.json,A2.json... -- B1.json,B2.json...   l'écart apparié graine par graine entre deux séries (B moins A), moyenne, intervalle à 95 % (1,96 écart-type / racine de n)

 - « corner » (compte) : une ligne « remise_en_jeu » de sorte « corner » ; « but de corner » : un but de l'équipe qui tire dans les 100 pas qui suivent le pas du corner (la séquence de 10 s de CompteursDuLot15) ;
 - « tirs de 11 à 18 m » : une ligne « tir » dont la position est à 11 m ou plus et à moins de 18 m du centre du but attaqué (comme la colonne tirs_d2 du balayage) ;
 - « tacles » : une ligne « duel » de déclencheur « tacle » ou « tacle_et_dribble » ; « interceptées » : la part des lignes « passe » d'issue « interceptee » (comme le balayage : « passes » compte toutes les lignes « passe ») ;
 - « enchaînement » : un tir d'un joueur précédé, dans les 40 pas, d'un duel gagné au dribble par le même joueur (issue « defenseur_elimine », quel que soit le déclencheur : le défenseur a été éliminé) lui-même précédé,
   dans les 60 pas, d'un contrôle réussi du même joueur.
"""
import json
import math
import sys
from collections import Counter

DT = 0.1


def charger(chemin):
    """Les événements du journal (dans l'ordre) et, par pas, la trame (ballon, positions des joueurs)."""
    evenements, trames = [], {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            t = d.get("type")
            if t == "evenement":
                evenements.append(d)
            elif t == "trame":
                joueurs = {}
                for eq in ("A", "B"):
                    for j in d["joueurs"][eq]:
                        joueurs[(eq, j["numero"])] = (j["position"][0], j["position"][1])
                trames[d["pas"]] = (d["ballon"]["position"], joueurs)
    return evenements, trames


def autre(eq):
    return "B" if eq == "A" else "A"


def adversaires_a(trames, pas, equipe, numero, rayon):
    t = trames.get(pas)
    if t is None or (equipe, numero) not in t[1]:
        return None, None
    x, y = t[1][(equipe, numero)]
    n, plus_proche = 0, 1e9
    for (eq, num), (px, py) in t[1].items():
        if eq == equipe:
            continue
        d = math.hypot(px - x, py - y)
        plus_proche = min(plus_proche, d)
        if d <= rayon:
            n += 1
    return n, plus_proche


def vitesse_ballon(trames, pas):
    a, b = trames.get(pas - 2), trames.get(pas - 1)
    if a is None or b is None:
        return None
    return math.hypot(b[0][0] - a[0][0], b[0][1] - a[0][1]) / DT


def categorie(f):
    if f["genre"] == "centre" and f.get("remise") == "corner":
        return "corner_centre"
    if f["genre"] == "passe" and f.get("remise") == "corner":
        return "corner_a_deux"
    if f["genre"] == "centre":
        return "centre_du_jeu"
    if f.get("trajectoire") == "lobee":
        return "passe_lobee"
    return "passe_sol"


def analyser(chemin):
    """Une ligne par frappe qui a un touche_par : sa catégorie, sa première touche et ce qui suit."""
    ev, trames = charger(chemin)
    par_pas = {}
    for e in ev:
        par_pas.setdefault(e["pas"], []).append(e)
    sortie = []
    for f in ev:
        if f["genre"] not in ("centre", "passe") or not f.get("touche_par"):
            continue
        tp = f["touche_par"]
        pf = f["pas_fin"]
        eq, num = tp["equipe"], tp["numero"]
        touche, vitesse, hauteur, chance, cause = "autre", None, None, None, None
        for e in par_pas.get(pf, []):
            if e.get("equipe") != eq or e.get("joueur") != num:
                continue
            if e["genre"] == "controle":
                touche = "gardien" if num == 1 else ("controle_reussi" if e["issue"] == "reussi" else "controle_rate")
                vitesse, hauteur, chance, cause = e["vitesse"], e["hauteur"], e["chance_rate"], e.get("cause")
            elif e["genre"] == "tir" and e.get("partie") == "tete":
                touche, hauteur = "tete_au_but", None
            elif e["genre"] == "tete":
                touche, hauteur = "tete", e["hauteur"]
            elif e["genre"] == "arret":
                touche = "gardien"
        if touche == "autre":
            for e in par_pas.get(pf, []):
                if e["genre"] == "arret" and e.get("equipe") == eq:
                    touche = "gardien"
        if vitesse is None:
            vitesse = vitesse_ballon(trames, pf)
        nadv, proche = adversaires_a(trames, pf - 1, eq, num, 2.0)
        # le geste suivant du receveur
        suivant, delai, tir3 = None, None, False
        for p in range(pf, pf + 31):
            for e in par_pas.get(p, []):
                if e.get("equipe") != eq or e.get("joueur") != num or e is f:
                    continue
                g = e["genre"]
                if g == "tir" and not (touche == "tete_au_but" and p == pf):
                    tir3 = True
                if suivant is None and g in ("tir", "passe", "centre", "conduite", "duel"):
                    if g == "duel" and e.get("issue") not in ("defenseur_elimine", "ballon_gagne", "faute"):
                        continue
                    suivant, delai = g, p - pf
        sortie.append({
            "pas": f["pas"], "pas_fin": pf, "categorie": categorie(f), "genre": f["genre"], "issue": f["issue"],
            "equipe_frappe": f["equipe"], "frappeur": f["joueur"], "receveur": (eq, num),
            "meme_equipe": eq == f["equipe"], "touche": touche, "vitesse": vitesse, "hauteur": hauteur,
            "chance_rate": chance, "cause": cause, "adversaires_2m": nadv, "adversaire_proche": proche,
            "temps": (pf - f["pas"]) * DT, "suivant": suivant, "delai": None if delai is None else delai * DT, "tir_3s": tir3,
            "vise": f.get("vise"),
        })
    return sortie


def moyenne(v):
    v = [x for x in v if x is not None]
    return sum(v) / len(v) if v else float("nan")


def mediane(v):
    v = sorted(x for x in v if x is not None)
    if not v:
        return float("nan")
    n = len(v)
    return v[n // 2] if n % 2 else (v[n // 2 - 1] + v[n // 2]) / 2


def wilson(k, n):
    if n == 0:
        return (float("nan"), float("nan"))
    z = 1.96
    p = k / n
    d = 1 + z * z / n
    c = (p + z * z / (2 * n)) / d
    h = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / d
    return (c - h, c + h)


def pc(k, n):
    if n == 0:
        return "sans objet (0 cas)"
    lo, hi = wilson(k, n)
    return f"{100.0 * k / n:.1f} % [{100 * lo:.1f} ; {100 * hi:.1f}] ({k} sur {n})"


def tableau(chemins):
    lignes = []
    for c in chemins:
        lignes += analyser(c)
    print(f"Journaux : {len(chemins)} ; frappes avec un touche_par : {len(lignes)}")
    cats = ["corner_centre", "corner_a_deux", "centre_du_jeu", "passe_lobee", "passe_sol_rapide", "passe_sol_lente"]

    def cat(l):
        c = l["categorie"]
        if c == "passe_sol":
            return "passe_sol_rapide" if (l["vitesse"] or 0) >= 15.0 else "passe_sol_lente"
        return c

    for c in cats:
        ls = [l for l in lignes if cat(l) == c and l["touche"] != "gardien"]
        att = [l for l in ls if l["meme_equipe"]]
        dfn = [l for l in ls if not l["meme_equipe"]]
        print(f"\n== {c} : {len(ls)} frappes touchées par un joueur de champ (attaquant {len(att)}, défenseur {len(dfn)}) ; temps médian {mediane([l['temps'] for l in ls]):.1f} s")
        for nom, sel in (("premier attaquant", att), ("premier défenseur", dfn)):
            if not sel:
                continue
            cnt = Counter(l["touche"] for l in sel)
            print(f"  {nom} ({len(sel)}) : " + " ; ".join(f"{k} {pc(v, len(sel))}" for k, v in sorted(cnt.items())))
            v = [l["vitesse"] for l in sel]
            h = [l["hauteur"] for l in sel]
            print(f"    vitesse à l'arrivée médiane {mediane(v):.1f} m/s (moyenne {moyenne(v):.1f}) ; hauteur médiane {mediane(h):.2f} m ; "
                  f"vitesse de 14 m/s ou plus {pc(sum(1 for x in v if x is not None and x >= 14.0), len([x for x in v if x is not None]))}")
            n2 = [l["adversaires_2m"] for l in sel if l["adversaires_2m"] is not None]
            print(f"    au moins un adversaire à 2 m : {pc(sum(1 for x in n2 if x >= 1), len(n2))} ; adversaire le plus proche médian {mediane([l['adversaire_proche'] for l in sel]):.1f} m")
            ctl = [l for l in sel if l["touche"] in ("controle_reussi", "controle_rate")]
            if ctl:
                ok = sum(1 for l in ctl if l["touche"] == "controle_reussi")
                print(f"    contrôles : réussis {pc(ok, len(ctl))} ; chance de rater moyenne {100 * moyenne([l['chance_rate'] for l in ctl]):.1f} %")
                reussis = [l for l in ctl if l["touche"] == "controle_reussi"]
                if reussis:
                    cs = Counter(l["suivant"] or "rien" for l in reussis)
                    print("    geste suivant d'un contrôle réussi : " + " ; ".join(f"{k} {v}" for k, v in sorted(cs.items())) + f" ; tir dans les 3 s {pc(sum(1 for l in reussis if l['tir_3s']), len(reussis))}")
                    print(f"    délai médian du geste suivant {mediane([l['delai'] for l in reussis]):.1f} s")
            if nom == "premier attaquant":
                # tout ce qui est tiré du pied sans que le ballon soit contrôlé : le moteur n'a pas ce geste
                pass
    return lignes


def corners(chemins):
    for c in chemins:
        ev, trames = charger(c)
        ls = [l for l in analyser(c) if l["categorie"].startswith("corner")]
        print(f"# {c} : {len(ls)} corners avec un toucheur")
        for l in ls:
            mn = l["pas"] / 600.0
            print(f"pas {l['pas']} ({int(mn):02d}:{(mn - int(mn)) * 60:04.1f}) {l['categorie']} {l['equipe_frappe']}{l['frappeur']} -> {l['receveur'][0]}{l['receveur'][1]} {'att' if l['meme_equipe'] else 'def'} "
                  f"{l['touche']} v={l['vitesse']} h={l['hauteur']} adv2m={l['adversaires_2m']} suivi={l['suivant']} tir3s={l['tir_3s']}")


def minute(chemin, debut, fin):
    for l in analyser(chemin):
        mn = l["pas"] / 600.0
        if debut <= mn < fin and l["meme_equipe"]:
            print(f"{int(mn):02d}:{(mn - int(mn)) * 60:04.1f} pas {l['pas']} {l['categorie']} {l['equipe_frappe']}{l['frappeur']} -> {l['receveur'][0]}{l['receveur'][1]} {l['touche']} v={l['vitesse']} h={l['hauteur']} adv2m={l['adversaires_2m']} suivi={l['suivant']}")


def comptes_du_match(chemin):
    """Les comptes du match, comme le balayage (Partie.cs), lus dans le journal ; et les corners, et les enchaînements."""
    ev, _ = charger_evenements(chemin)
    c = Counter()
    corners = []
    for e in ev:
        g = e["genre"]
        if g == "tir":
            c["tirs"] += 1
            pos = e.get("position") or [0.0, 0.0]
            dist = math.hypot(52.5 - abs(pos[0]), pos[1])
            if 11.0 <= dist < 18.0:
                c["tirs_d2"] += 1
        elif g == "but":
            c["buts"] += 1
        elif g == "faute":
            c["fautes"] += 1
        elif g == "passe":
            c["passes"] += 1
            if e["issue"] == "interceptee":
                c["interceptees"] += 1
        elif g == "centre":
            c["centres"] += 1
        elif g == "duel" and e.get("declencheur") in ("tacle", "tacle_et_dribble"):
            c["tacles"] += 1
        elif g == "remise_en_jeu" and e.get("sorte") == "corner":
            c["corners"] += 1
            corners.append({"pas": e["pas"], "equipe": e["equipe"], "but": False, "tir": False})
    # buts et tirs de l'équipe qui tire, dans les 100 pas qui suivent le corner
    for k in corners:
        for e in ev:
            if e["pas"] < k["pas"] or e["pas"] > k["pas"] + 100:
                continue
            if e["genre"] == "tir" and e["equipe"] == k["equipe"] and e["pas"] > k["pas"]:
                k["tir"] = True
            if e["genre"] == "but" and e.get("pour") == k["equipe"]:
                k["but"] = True
    # enchaînements contrôle, dribble gagné, tir
    par_joueur = {}
    for e in ev:
        if e.get("equipe") in ("A", "B") and e.get("joueur") is not None:
            par_joueur.setdefault((e["equipe"], e["joueur"]), []).append(e)
    buts_par_pas = {}
    for e in ev:
        if e["genre"] == "but":
            buts_par_pas.setdefault((e["pas"], e.get("pour")), 0)
            buts_par_pas[(e["pas"], e.get("pour"))] += 1
    enchainements = []
    for cle, liste in par_joueur.items():
        for t in liste:
            if t["genre"] != "tir":
                continue
            dribbles = [d for d in liste if d["genre"] == "duel" and d.get("issue") == "defenseur_elimine" and 0 <= t["pas"] - d["pas"] <= 40]
            if not dribbles:
                continue
            d = dribbles[-1]
            ctl = [x for x in liste if x["genre"] == "controle" and x["issue"] == "reussi" and 0 <= d["pas"] - x["pas"] <= 60]
            if not ctl:
                continue
            marque = any(e["genre"] == "but" and e["joueur"] == cle[1] and e["equipe"] != "" and 0 <= e["pas"] - t["pas"] <= 40 and e.get("pour") == cle[0] for e in ev if t["pas"] <= e["pas"] <= t["pas"] + 40)
            enchainements.append({"pas": t["pas"], "joueur": list(cle), "but": marque, "delai_controle_tir": (t["pas"] - ctl[-1]["pas"]) * DT})
    return dict(c), corners, enchainements


def charger_evenements(chemin):
    ev = []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if '"type":"evenement"' not in ligne[:20]:
                continue
            ev.append(json.loads(ligne))
    return ev, None


def extraire(chemin, sortie):
    lignes = analyser(chemin)
    comptes, corners, enchainements = comptes_du_match(chemin)
    # on ne garde pas les passes au sol à moins de 12 m/s (4 500 lignes par match, sans rapport avec la question) : leurs comptes sont dans « comptes »
    lignes = [l for l in lignes if l["categorie"] != "passe_sol" or (l["vitesse"] or 0.0) >= 12.0]
    for l in lignes:
        l["receveur"] = list(l["receveur"])
    with open(sortie, "w", encoding="utf-8") as f:
        json.dump({"journal": chemin, "lignes": lignes, "comptes": comptes, "corners": corners, "enchainements": enchainements}, f, ensure_ascii=False)


def charger_json(chemins):
    return [json.load(open(c, encoding="utf-8")) for c in chemins]


def resume(chemins):
    ms = charger_json(chemins)
    n = len(ms)
    equipes_matchs = 2.0 * n
    tot = Counter()
    for m in ms:
        tot.update(m["comptes"])
    print(f"Matchs : {n}")
    for k in ("tirs", "buts", "tirs_d2", "corners", "fautes", "passes", "tacles", "centres"):
        print(f"  {k} : {tot[k] / equipes_matchs:.2f} par équipe et par match")
    print(f"  interceptées : {100.0 * tot['interceptees'] / max(1, tot['passes']):.2f} % des passes")
    corners = [k for m in ms for k in m["corners"]]
    print(f"  buts de corner (dans les 100 pas) : {pc(sum(1 for k in corners if k['but']), len(corners))} ; tirs de corner : {pc(sum(1 for k in corners if k['tir']), len(corners))}")
    lignes = [l for m in ms for l in m["lignes"]]
    ce = [l for l in lignes if l["categorie"] == "corner_centre" and l["touche"] != "gardien"]
    att = [l for l in ce if l["meme_equipe"]]
    print(f"  corners centrés touchés par un joueur de champ : {len(ce)} ; premier toucheur attaquant : {len(att)}")
    cnt = Counter(l["touche"] for l in att)
    print("    première touche de l'attaquant : " + " ; ".join(f"{k} {pc(v, len(att))}" for k, v in sorted(cnt.items())))
    ctl = [l for l in att if l["touche"] in ("controle_reussi", "controle_rate")]
    print(f"    corners où le premier attaquant CONTRÔLE (réussi ou raté) : {pc(len(ctl), len(ce))} des corners touchés ; contrôle réussi : {pc(sum(1 for l in att if l['touche'] == 'controle_reussi'), len(ce))}")
    suivi = [l for l in att if l["touche"] == "controle_reussi"]
    if suivi:
        print(f"    après un contrôle réussi sur corner : tir dans les 3 s {pc(sum(1 for l in suivi if l['tir_3s']), len(suivi))}")
    dfn = [l for l in ce if not l["meme_equipe"]]
    cd = Counter(l["touche"] for l in dfn)
    print("    première touche du défenseur : " + " ; ".join(f"{k} {pc(v, len(dfn))}" for k, v in sorted(cd.items())))
    # tous les ballons hauts ou rapides : contrôle réussi sous pression
    hauts = [l for l in lignes if l["meme_equipe"] and l["touche"] in ("controle_reussi", "controle_rate") and (l["hauteur"] or 0) > 0.2 and (l["vitesse"] or 0) >= 12.0]
    proches = [l for l in hauts if l["adversaires_2m"] and l["adversaires_2m"] >= 1]
    print(f"  contrôles d'un attaquant sur ballon en l'air à 12 m/s ou plus : {len(hauts)} ; réussis {pc(sum(1 for l in hauts if l['touche'] == 'controle_reussi'), len(hauts))} ; avec un adversaire à 2 m : {len(proches)} dont réussis {pc(sum(1 for l in proches if l['touche'] == 'controle_reussi'), len(proches))}")
    sh = [l for l in proches if l["touche"] == "controle_reussi"]
    if sh:
        print(f"    puis un tir dans les 3 s : {pc(sum(1 for l in sh if l['tir_3s']), len(sh))}")
    enc = [e for m in ms for e in m["enchainements"]]
    print(f"  enchaînements contrôle, dribble gagné, tir : {len(enc) / equipes_matchs:.2f} par équipe et par match, dont buts {sum(1 for e in enc if e['but'])} ({pc(sum(1 for e in enc if e['but']), tot['buts'])} des buts)")


def ecart(args):
    i = args.index("--")
    a = [x for x in args[:i]]
    b = [x for x in args[i + 1:]]
    A, B = charger_json(a), charger_json(b)
    if len(A) != len(B):
        print("séries de longueurs différentes")
        sys.exit(1)
    print(f"Écart apparié (B moins A) sur {len(A)} graines, par équipe et par match ; * : l'intervalle à 95 % exclut zéro")
    for k in ("tirs", "buts", "tirs_d2", "corners", "fautes", "passes", "tacles", "centres", "interceptees"):
        d = [(mb["comptes"].get(k, 0) - ma["comptes"].get(k, 0)) / 2.0 for ma, mb in zip(A, B)]
        m = sum(d) / len(d)
        ec = math.sqrt(sum((x - m) ** 2 for x in d) / (len(d) - 1)) if len(d) > 1 else 0.0
        h = 1.96 * ec / math.sqrt(len(d))
        base = sum(ma["comptes"].get(k, 0) for ma in A) / (2.0 * len(A))
        etoile = " *" if (m - h > 0 or m + h < 0) else ""
        print(f"  {k} : A {base:.2f} ; écart {m:+.2f} [{m - h:+.2f} ; {m + h:+.2f}]{etoile}")


if __name__ == "__main__":
    if len(sys.argv) < 3:
        print(__doc__)
        sys.exit(1)
    mode = sys.argv[1]
    if mode == "tableau":
        tableau(sys.argv[2:])
    elif mode == "corners":
        corners(sys.argv[2:])
    elif mode == "minute":
        minute(sys.argv[2], float(sys.argv[3]), float(sys.argv[4]))
    elif mode == "extraire":
        extraire(sys.argv[2], sys.argv[3])
    elif mode == "resume":
        resume(sys.argv[2:])
    elif mode == "ecart":
        ecart(sys.argv[2:])
    else:
        print(__doc__)
        sys.exit(1)
