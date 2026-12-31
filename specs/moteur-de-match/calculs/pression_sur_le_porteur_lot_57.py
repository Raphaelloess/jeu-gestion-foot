#!/usr/bin/env python3
"""Lot 57 : la pression sur le porteur, mesurée sur les journaux du moteur (et le réel Wyscout ouvert). Rien ici ne touche au moteur.

Définitions (écrites avant les chiffres, les mêmes partout) :
 - un pas dure 0,1 s ; un « porteur » est un joueur de champ (pas le gardien) que la trame montre « tenu » ; une « possession » est une suite de trames où le même joueur tient le ballon ;
   « de 1 s ou plus » : au moins 10 pas ; « de remise » : sa fin tombe (à 2 pas près) sur une remise en jeu jouée par le même joueur (touche, corner, coup franc, six mètres, engagement) : écartée de toutes les mesures ;
 - « u » est la position dans le sens d'attaque du porteur (u = sens × x, le sens vient de « debut_de_periode » du journal, jamais d'un pas coupé à la main) : u > 0 = la moitié que le porteur attaque,
   c'est la moitié défensive des défenseurs en face ;
 - « adversaires » : les joueurs de champ de l'autre équipe ; « à 3, 5, 8 m » : distance centre à centre au pas ; « devant » : produit scalaire (adversaire - porteur) . (vitesse du porteur) positif ;
 - « le porteur avance » : il court à 3 m/s ou plus et sa vitesse a une composante de plus de 2 m/s vers le but qu'il attaque ;
 - « un engagement » : un événement « duel » au sol dont le porteur est celui-ci, pendant sa possession ou au pas qui la suit (declencheur « tacle » ou « dribble ») ; le premier engagement est le plus ancien ;
 - « le désigné » (R75) : l'adversaire de motif « cadrage », « pressing » ou « coupe_ligne » à ce pas (le motif « pressing » existe aussi pour R258 et R281, éteintes ici) ;
 - la vitesse au pas p est la distance entre les trames p-1 et p divisée par 0,1 s.

Modes :
  mesure J.jsonl ...      les mesures de pression (pas-pondérées et par possession), un fichier journal par match
  duels J.jsonl ...       les duels au sol, tacles, fautes, interceptions et le PPDA du moteur, par équipe et par match
  reel DOSSIER            les mêmes grandeurs dans le Wyscout ouvert 2017-18 (DOSSIER contient events_*.json)
  minutes J.jsonl DEBUT FIN   les possessions de 1 s ou plus des minutes [DEBUT, FIN[ de la première période (minute de jeu = pas / 600) : l'heure, le porteur, la durée, la distance, la vitesse,
                          les adversaires à 3 m (moyenne et maximum), le premier engagement et la façon dont elle se termine
"""
import json
import math
import sys
from collections import Counter

DT = 0.1
MOTIFS_DU_DESIGNE = ("cadrage", "pressing", "coupe_ligne")


# ------------------------------------------------------------------ outils
def moyenne(v):
    return sum(v) / len(v) if v else float("nan")


def centile(v, q):
    if not v:
        return float("nan")
    s = sorted(v)
    k = q * (len(s) - 1)
    i = int(k)
    if i >= len(s) - 1:
        return s[-1]
    return s[i] + (s[i + 1] - s[i]) * (k - i)


def part(n, d):
    return 100.0 * n / d if d else float("nan")


def wilson(k, n):
    if n == 0:
        return (float("nan"), float("nan"))
    z = 1.96
    p = k / n
    d = 1 + z * z / n
    c = (p + z * z / (2 * n)) / d
    h = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / d
    return (100 * (c - h), 100 * (c + h))


def autre(e):
    return "B" if e == "A" else "A"


# ------------------------------------------------------------------ lecture
def charger(chemin):
    """Les trames (pas -> (état du ballon, porteur, joueurs {(équipe, numéro): (x, y, motif)})), les événements et les sens d'attaque."""
    trames = {}
    evenements = []
    sens = {}
    gardiens = {"A": 1, "B": 1}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            t = d.get("type")
            if t == "trame":
                joueurs = {}
                for eq in ("A", "B"):
                    for j in d["joueurs"][eq]:
                        joueurs[(eq, j["numero"])] = (j["position"][0], j["position"][1], j.get("motif"))
                pr = d["ballon"].get("porteur")
                trames[d["pas"]] = (d["ballon"]["etat"], (pr["equipe"], pr["numero"]) if pr else None, joueurs)
            elif t == "evenement":
                evenements.append(d)
                if d["genre"] == "debut_de_periode":
                    sens[d["pas"]] = d["sens"]
            elif t == "entete":
                for eq in ("A", "B"):
                    gardiens[eq] = d["equipes"][eq]["gardien"]
    return trames, evenements, sens, gardiens


def sens_a(sens, pas, equipe):
    dernier = max(p for p in sens if p <= pas)
    return sens[dernier][equipe]


def possessions(trames, gardiens):
    """Les suites de trames où le même joueur de champ tient le ballon : (équipe, numéro, premier pas, dernier pas)."""
    res = []
    courant = None
    for p in sorted(trames):
        etat, porteur, _ = trames[p]
        cle = porteur if etat == "tenu" and porteur is not None and porteur[1] != gardiens[porteur[0]] else None
        if courant is not None and cle == courant[0] and p == courant[2] + 1:
            courant[2] = p
            continue
        if courant is not None:
            res.append((courant[0][0], courant[0][1], courant[1], courant[2]))
        courant = [cle, p, p] if cle is not None else None
    if courant is not None:
        res.append((courant[0][0], courant[0][1], courant[1], courant[2]))
    return res


def remises_jouees(evenements):
    """Les pas où un joueur joue une remise : {(équipe, joueur): [pas, ...]}."""
    r = {}
    for e in evenements:
        if e["genre"] == "remise_en_jeu":
            r.setdefault((e["equipe"], e["joueur"]), []).append(e["pas"])
    return r


def duels_du_porteur(evenements):
    """Les duels au sol par numéro de porteur : {numéro: [(pas, declencheur, issue), ...]}."""
    r = {}
    for e in evenements:
        if e["genre"] == "duel" and e.get("sorte") == "sol" and e.get("porteur") is not None:
            r.setdefault(e["porteur"], []).append((e["pas"], e.get("declencheur"), e["issue"]))
    return r


def vitesse_du_porteur(trames, p, cle):
    a, b = trames.get(p - 1), trames.get(p)
    if a is None or b is None:
        return None
    return ((b[2][cle][0] - a[2][cle][0]) / DT, (b[2][cle][1] - a[2][cle][1]) / DT)


# ------------------------------------------------------------------ mode « mesure »
def mesure(chemins):
    pas_tot = Counter()          # pas-pondéré, porteur dans la moitié qu'il attaque, possession de 1 s ou plus
    comptes = {"tous": Counter(), "avance": Counter(), "avance_devant": Counter()}
    motifs_proche = Counter()    # le motif de l'adversaire le plus proche quand il est à 3 m ou moins
    designe = Counter()
    poss = []                    # une ligne par possession de 1 s ou plus commencée dans la moitié attaquée
    fenetres = []                # les séries de pas consécutifs avec un adversaire à 1,5 m ou moins
    entoures = []                # les séries de pas avec 3 adversaires ou plus à 8 m
    passages = []                # les adversaires devant le porteur à 3 m ou moins qui se retrouvent derrière lui : (engagé, motif, vitesse du porteur, distance)
    n_matchs = 0
    for chemin in chemins:
        trames, evenements, sens, gardiens = charger(chemin)
        n_matchs += 1
        remises = remises_jouees(evenements)
        duels = duels_du_porteur(evenements)
        for (eq, num, p0, p1) in possessions(trames, gardiens):
            if p1 - p0 + 1 < 10:
                continue
            if any(abs(r - p1) <= 2 for r in remises.get((eq, num), [])):
                continue
            cle = (eq, num)
            s = sens_a(sens, p0, eq)
            u0 = s * trames[p0][2][cle][0]
            engagements = [d for d in duels.get(num, []) if p0 <= d[0] <= p1 + 1]
            premier = min(engagements)[0] if engagements else None
            dist_avant, dist_totale, dernier = 0.0, 0.0, None
            plus_de_3_a_5, a2_a_5, devant_a_8 = 0, 0, 0
            serie_contact, serie_entoure = 0, 0
            devant_avant = {}
            de_ce_porteur = [d[0] for d in duels.get(num, [])]
            for p in range(p0, p1 + 1):
                x, y, _ = trames[p][2][cle]
                if dernier is not None:
                    dd = math.hypot(x - dernier[0], y - dernier[1])
                    dist_totale += dd
                    if premier is None or p <= premier:
                        dist_avant += dd
                dernier = (x, y)
                u = sens_a(sens, p, eq) * x
                v = vitesse_du_porteur(trames, p, cle)
                adv = []
                for (e2, n2), (xa, ya, m) in trames[p][2].items():
                    if e2 == eq or n2 == gardiens[e2]:
                        continue
                    adv.append((math.hypot(xa - x, ya - y), xa - x, ya - y, m, n2))
                adv.sort()
                sg = sens_a(sens, p, eq)
                if u > 0:
                    for a in adv:
                        du = sg * a[1]
                        if a[0] <= 3.0:
                            if du > 0.0:
                                devant_avant[a[4]] = (p, a[3])
                            elif a[4] in devant_avant and p - devant_avant[a[4]][0] <= 15:
                                p_avant, m_avant = devant_avant.pop(a[4])
                                sp_p = math.hypot(*v) if v is not None else 0.0
                                passages.append((any(p_avant - 3 <= q <= p + 3 for q in de_ce_porteur), m_avant, sp_p, a[0]))
                        elif a[4] in devant_avant and p - devant_avant[a[4]][0] > 15:
                            devant_avant.pop(a[4])
                if v is not None and u > 0:
                    sp = math.hypot(*v)
                    vu = sens_a(sens, p, eq) * v[0]
                    avance = sp >= 3.0 and vu > 2.0
                    c3 = sum(1 for a in adv if a[0] <= 3.0)
                    c5 = sum(1 for a in adv if a[0] <= 5.0)
                    c8 = sum(1 for a in adv if a[0] <= 8.0)
                    d8 = sum(1 for a in adv if a[0] <= 8.0 and a[1] * v[0] + a[2] * v[1] > 0.0)
                    for nom, ok in (("tous", True), ("avance", avance)):
                        if not ok:
                            continue
                        cc = comptes[nom]
                        cc["pas"] += 1
                        cc["n3"] += c3
                        cc["n5"] += c5
                        cc["n8"] += c8
                        cc["a1_3"] += c3 >= 1
                        cc["a1_5"] += c5 >= 1
                        cc["a1_8"] += c8 >= 1
                        cc["a2_8"] += c8 >= 2
                        cc["a3_8"] += c8 >= 3
                        cc["devant8"] += d8
                        cc["devant8_ge1"] += d8 >= 1
                        cc["engage"] += any(abs(p - d[0]) <= 0 for d in duels.get(num, []))
                    if avance:
                        dev = [a for a in adv if a[0] <= 8.0 and a[1] * v[0] + a[2] * v[1] > 0.0]
                        comptes["avance_devant"]["pas"] += 1
                        comptes["avance_devant"]["devant_ge1"] += len(dev) >= 1
                        if dev:
                            motifs_proche[("devant le plus proche", dev[0][3])] += 1
                    if adv and adv[0][0] <= 3.0:
                        motifs_proche[("le plus proche à 3 m", adv[0][3])] += 1
                    ds = [a for a in adv if a[3] in MOTIFS_DU_DESIGNE]
                    designe["pas"] += 1
                    designe["avec_designe"] += bool(ds)
                    if ds:
                        designe["designe_le_plus_proche"] += ds[0][4] == adv[0][4]
                        designe["designe_a_1_5"] += ds[0][0] <= 1.5
                        designe["designe_a_3"] += ds[0][0] <= 3.0
                        designe["designe_a_8"] += ds[0][0] <= 8.0
                        designe["motif_" + ds[0][3]] += 1
                        designe["dist_somme"] += ds[0][0]
                        pas_tot["dist_designe_n"] += 1
                if adv and adv[0][0] <= 1.5:
                    serie_contact += 1
                elif serie_contact:
                    fenetres.append((serie_contact, bool(engagements and any(p - serie_contact - 1 <= d[0] <= p for d in engagements))))
                    serie_contact = 0
                c8b = sum(1 for a in adv if a[0] <= 8.0)
                if c8b >= 3:
                    serie_entoure += 1
                elif serie_entoure:
                    entoures.append(serie_entoure)
                    serie_entoure = 0
            if serie_contact:
                fenetres.append((serie_contact, bool(engagements)))
            if serie_entoure:
                entoures.append(serie_entoure)
            if u0 > 0.0:
                # le contact : le meilleur résumé par possession
                tx = [d for d in engagements]
                poss.append({
                    "duree": (p1 - p0 + 1) * DT, "engage": premier is not None, "delai": (premier - p0) * DT if premier is not None else None,
                    "dist_avant": dist_avant, "dist_totale": dist_totale, "type": min(engagements)[1] if engagements else None,
                    "issue": min(engagements)[2] if engagements else None, "nb_eng": len(tx), "equipe": eq,
                })
    print(f"## mesure : {n_matchs} matchs ({', '.join(c.rsplit('/', 1)[-1] for c in chemins)})")
    for nom, titre in (("tous", "porteur dans la moitié qu'il attaque (u > 0), possessions de 1 s ou plus"), ("avance", "même population, le porteur avance (3 m/s ou plus, plus de 2 m/s vers le but)")):
        c = comptes[nom]
        n = c["pas"]
        print(f"\n[{nom}] {titre} : {n} pas")
        if not n:
            continue
        print(f"  adversaires à 3 m : moyenne {c['n3'] / n:.3f} ; à 5 m : {c['n5'] / n:.3f} ; à 8 m : {c['n8'] / n:.3f}")
        print(f"  part des pas avec au moins 1 adversaire à 3 m : {part(c['a1_3'], n):.1f} % ; à 5 m : {part(c['a1_5'], n):.1f} % ; à 8 m : {part(c['a1_8'], n):.1f} %")
        print(f"  au moins 2 adversaires à 8 m : {part(c['a2_8'], n):.1f} % ; au moins 3 à 8 m : {part(c['a3_8'], n):.1f} % ; adversaires devant à 8 m : moyenne {c['devant8'] / n:.3f}, au moins 1 devant : {part(c['devant8_ge1'], n):.1f} %")
        print(f"  un duel au sol sur le porteur à ce pas : {part(c['engage'], n):.3f} % des pas")
    cd = comptes["avance_devant"]
    if cd["pas"]:
        print(f"\n[avance] au moins un adversaire devant à 8 m : {part(cd['devant_ge1'], cd['pas']):.1f} % des pas du porteur qui avance")
    print("\nMotif de l'adversaire le plus proche, quand il est à 3 m ou moins (porteur dans la moitié attaquée, 1 s ou plus) :")
    tot = sum(v for (k, _), v in motifs_proche.items() if k == "le plus proche à 3 m")
    for (k, m), v in motifs_proche.most_common():
        if k == "le plus proche à 3 m":
            print(f"    {m} : {part(v, tot):.1f} % ({v})")
    tot = sum(v for (k, _), v in motifs_proche.items() if k == "devant le plus proche")
    print("Motif du plus proche des adversaires devant à 8 m, porteur qui avance :")
    for (k, m), v in motifs_proche.most_common():
        if k == "devant le plus proche":
            print(f"    {m} : {part(v, tot):.1f} % ({v})")
    n = designe["pas"]
    if n:
        print(f"\nLe désigné (motif cadrage, pressing ou coupe_ligne) : présent à {part(designe['avec_designe'], n):.1f} % des pas ; quand il est présent (sur {designe['avec_designe']}) :"
              f" le plus proche adversaire {part(designe['designe_le_plus_proche'], designe['avec_designe']):.1f} %, à 1,5 m ou moins {part(designe['designe_a_1_5'], designe['avec_designe']):.1f} %,"
              f" à 3 m ou moins {part(designe['designe_a_3'], designe['avec_designe']):.1f} %, à 8 m ou moins {part(designe['designe_a_8'], designe['avec_designe']):.1f} %, distance moyenne {designe['dist_somme'] / designe['avec_designe']:.2f} m")
        print("  son motif : " + ", ".join(f"{m} {part(designe['motif_' + m], designe['avec_designe']):.1f} %" for m in MOTIFS_DU_DESIGNE))
    print(f"\n[possessions] commencées dans la moitié attaquée, de 1 s ou plus, hors remises : {len(poss)} ({len(poss) / n_matchs / 2:.1f} par équipe et par match)")
    if poss:
        eng = [q for q in poss if q["engage"]]
        k, nn = len(eng), len(poss)
        lo, hi = wilson(k, nn)
        print(f"  avec au moins un engagement (tacle ou dribble disputé) pendant la possession : {part(k, nn):.1f} % [{lo:.1f} ; {hi:.1f}] ({k} sur {nn})")
        d = [q["delai"] for q in eng]
        print(f"  délai entre l'obtention et le premier engagement : médiane {centile(d, 0.5):.1f} s, p25 {centile(d, 0.25):.1f}, p75 {centile(d, 0.75):.1f}, moyenne {moyenne(d):.2f} s")
        da = [q["dist_avant"] for q in eng]
        print(f"  distance parcourue par le porteur avant le premier engagement : médiane {centile(da, 0.5):.1f} m, p25 {centile(da, 0.25):.1f}, p75 {centile(da, 0.75):.1f}, moyenne {moyenne(da):.2f} m")
        ne = [q for q in poss if not q["engage"]]
        print(f"  possessions sans aucun engagement : durée médiane {centile([q['duree'] for q in ne], 0.5):.1f} s, distance parcourue médiane {centile([q['dist_totale'] for q in ne], 0.5):.1f} m, p90 {centile([q['dist_totale'] for q in ne], 0.9):.1f} m")
        longues = [q for q in poss if q["duree"] > 3.0]
        kl = sum(1 for q in longues if q["engage"])
        lo, hi = wilson(kl, len(longues))
        print(f"  possessions de plus de 3 s : {len(longues)} ; engagées : {part(kl, len(longues)):.1f} % [{lo:.1f} ; {hi:.1f}] ; distance parcourue médiane {centile([q['dist_totale'] for q in longues], 0.5):.1f} m")
        print("  type du premier engagement : " + ", ".join(f"{k} {v}" for k, v in Counter(q['type'] for q in eng).most_common()))
        print("  issue du premier engagement : " + ", ".join(f"{k} {v}" for k, v in Counter(q['issue'] for q in eng).most_common()))
    if fenetres:
        ks = sum(1 for f in fenetres if f[1])
        lo, hi = wilson(ks, len(fenetres))
        print(f"\nSéries de pas où un adversaire est à 1,5 m ou moins du porteur (distance du tacle) : {len(fenetres)} ; durée médiane {centile([f[0] * DT for f in fenetres], 0.5):.1f} s ; "
              f"suivies d'un engagement : {part(ks, len(fenetres)):.1f} % [{lo:.1f} ; {hi:.1f}]")
    if passages:
        ke = sum(1 for q in passages if q[0])
        lo, hi = wilson(ke, len(passages))
        print(f"\nAdversaires devant le porteur à 3 m ou moins qui se retrouvent derrière lui en 1,5 s ou moins (dépassés) : {len(passages)} ({len(passages) / n_matchs / 2:.1f} par équipe et par match) ; avec un duel au sol sur ce porteur à 0,3 s près : {part(ke, len(passages)):.1f} % [{lo:.1f} ; {hi:.1f}]")
        print("  motif du dépassé juste avant : " + ", ".join(f"{k} {part(v, len(passages)):.1f} %" for k, v in Counter(q[1] for q in passages).most_common(6)))
        print(f"  vitesse du porteur à ce pas : médiane {centile([q[2] for q in passages], 0.5):.2f} m/s ; distance au dépassé quand il passe à sa hauteur : médiane {centile([q[3] for q in passages], 0.5):.2f} m, p25 {centile([q[3] for q in passages], 0.25):.2f}, p75 {centile([q[3] for q in passages], 0.75):.2f} ; à 1,5 m ou moins : {part(sum(1 for q in passages if q[3] <= 1.5), len(passages)):.1f} %")
    if entoures:
        print(f"Séries de pas avec trois adversaires ou plus à 8 m : {len(entoures)} ; durée médiane {centile([e * DT for e in entoures], 0.5):.1f} s, p90 {centile([e * DT for e in entoures], 0.9):.1f} s")


# ------------------------------------------------------------------ mode « duels »
def ppda_moteur(trames, evenements, sens):
    """Passes de l'adversaire jouées dans ses 60 % de terrain (u de 10,5 m ou moins, depuis son but), divisées par les actions défensives (duel au sol, interception, faute) de l'équipe qui presse dans la même zone."""
    passes = {"A": 0, "B": 0}
    actions = {"A": 0, "B": 0}
    for e in evenements:
        if e["genre"] in ("passe",) and e["issue"] in ("recue", "interceptee", "contree") and e.get("position"):
            eq = e["equipe"]
            u = sens_a(sens, e["pas"], eq) * e["position"][0]
            if u <= 10.5:
                passes[eq] += 1
    for e in evenements:
        eq = None
        if e["genre"] == "duel" and e.get("sorte") == "sol" and e.get("porteur") is not None:
            pr = trames.get(e["pas"], trames.get(e["pas"] - 1))
            if pr is None or pr[1] is None:
                continue
            eq = autre(pr[1][0])
            x = e["position"][0]
        elif e["genre"] == "possession" and e["issue"] == "interception":
            eq = e["equipe"]
            x = e["position"][0]
        elif e["genre"] == "faute":
            eq = e["equipe"]
            x = e["position"][0]
        else:
            continue
        # zone de l'adversaire de eq : u de l'adversaire <= 10,5 <=> u de eq >= -10,5
        if sens_a(sens, e["pas"], eq) * x >= -10.5:
            actions[eq] += 1
    return passes, actions


def duels(chemins):
    c = Counter()
    n = 0
    ppda_p = ppda_a = 0
    for chemin in chemins:
        trames, evenements, sens, gardiens = charger(chemin)
        n += 1
        for e in evenements:
            g = e["genre"]
            if g == "duel":
                if e.get("sorte") == "sol":
                    c["duel_sol"] += 1
                    c["duel_sol_" + str(e.get("declencheur"))] += 1
                    c["duel_sol_issue_" + e["issue"]] += 1
                else:
                    c["duel_aerien"] += 1
            elif g == "faute":
                c["fautes"] += 1
            elif g == "possession" and e["issue"] == "interception":
                c["interceptions"] += 1
            elif g == "possession" and e["issue"] == "tacle":
                c["tacle_gagne_possession"] += 1
            elif g == "passe":
                c["passes"] += 1
                c["passe_" + e["issue"]] += 1
            elif g == "tir":
                c["tirs"] += 1
            elif g == "but":
                c["buts"] += 1
        p, a = ppda_moteur(trames, evenements, sens)
        ppda_p += p["A"] + p["B"]
        ppda_a += a["A"] + a["B"]
    print(f"## duels : {n} matchs, par équipe et par match")
    f = 2.0 * n
    print(f"  duels au sol : {c['duel_sol'] / f:.2f} (dont déclencheur tacle {c['duel_sol_tacle'] / f:.2f}, dribble {c['duel_sol_dribble'] / f:.2f}) ; duels aériens : {c['duel_aerien'] / f:.2f} ; tous les duels du journal : {(c['duel_sol'] + c['duel_aerien']) / f:.2f}")
    print("  issue des duels au sol : " + ", ".join(f"{k[len('duel_sol_issue_'):]} {v / f:.2f}" for k, v in sorted(c.items()) if k.startswith("duel_sol_issue_")))
    print(f"  fautes : {c['fautes'] / f:.2f} ; interceptions de passe (possession « interception ») : {c['interceptions'] / f:.2f} ; ballons repris par un tacle (possession « tacle ») : {c['tacle_gagne_possession'] / f:.2f}")
    print(f"  passes : {c['passes'] / f:.1f} ; tirs : {c['tirs'] / f:.2f} ; buts : {c['buts'] / f:.2f}")
    if ppda_a:
        print(f"  PPDA du moteur (passes adverses jouées dans leurs 60 % de terrain / actions défensives (duel au sol, interception, faute) dans cette zone) : {ppda_p / ppda_a:.2f}")


# ------------------------------------------------------------------ mode « reel »
def reel(dossier):
    pays = ["England", "France", "Germany", "Italy", "Spain"]   # les cinq championnats, comme le lot 55 (1 826 matchs)
    c = Counter()
    matchs = set()
    ppda_p = ppda_a = 0
    equipes_matchs = 0
    for p in pays:
        with open(f"{dossier}/events_{p}.json", encoding="utf-8") as f:
            ev = json.load(f)
        for e in ev:
            matchs.add(e["matchId"])
            nom, sous = e["eventName"], e["subEventName"]
            tags = {t["id"] for t in e["tags"]}
            if nom == "Duel":
                c[sous] += 1
                if sous == "Ground defending duel":
                    c["tacle_glisse"] += 1601 in tags
            elif nom == "Foul":
                c["fautes"] += 1
            if 1401 in tags:
                c["interceptions"] += 1
            if nom == "Pass" and e["positions"]:
                if e["positions"][0]["x"] <= 60:
                    ppda_p += 1
            # actions défensives de l'équipe qui presse : dans ses 40 % de l'avant (x du presseur >= 40)
            if e["positions"] and e["positions"][0]["x"] >= 40:
                if (nom == "Duel" and sous == "Ground defending duel") or nom == "Foul" or 1401 in tags:
                    ppda_a += 1
    n = len(matchs)
    f = 2.0 * n
    print(f"## reel : Wyscout ouvert 2017-18, {n} matchs")
    print(f"  duels au sol par équipe et par match : attaque {c['Ground attacking duel'] / f:.1f}, défense {c['Ground defending duel'] / f:.1f}, ballon libre {c['Ground loose ball duel'] / f:.1f} ; aériens {c['Air duel'] / f:.1f}")
    print(f"  tacles glissés (étiquette 1601 sur un duel défensif au sol) : {c['tacle_glisse'] / f:.2f}")
    print(f"  fautes {c['fautes'] / f:.1f} ; interceptions (étiquette 1401) {c['interceptions'] / f:.1f}")
    if ppda_a:
        print(f"  PPDA approché (passes dont le départ est dans les 60 % de terrain de l'équipe qui les joue / actions défensives (duel au sol défensif, faute, interception) dans les 60 % adverses des deux équipes) : {ppda_p / ppda_a:.2f}")


def minutes(chemin, debut, fin):
    trames, evenements, sens, gardiens = charger(chemin)
    duels = duels_du_porteur(evenements)
    remises = remises_jouees(evenements)
    par_pas = {}
    for e in evenements:
        if e.get("joueur") is not None and e["genre"] in ("passe", "tir", "centre", "degagement", "tete", "faute"):
            par_pas.setdefault((e["equipe"], e["joueur"]), []).append((e["pas"], e["genre"], e.get("issue")))
    print(f"## minutes {debut} à {fin} de {chemin.rsplit('/', 1)[-1]} (heure mm:ss ; porteur ; durée ; distance parcourue ; vitesse moyenne ; adversaires à 3 m : moyenne, maximum ; premier engagement ; fin)")
    v_tot = d_tot = n_pas = 0
    for (eq, num, p0, p1) in possessions(trames, gardiens):
        if not (debut * 600 <= p0 < fin * 600) or p1 - p0 + 1 < 10:
            continue
        if any(abs(r - p1) <= 2 for r in remises.get((eq, num), [])):
            continue
        cle = (eq, num)
        dist, c3, c3max = 0.0, 0, 0
        prev = None
        for p in range(p0, p1 + 1):
            x, y, _ = trames[p][2][cle]
            if prev is not None:
                dist += math.hypot(x - prev[0], y - prev[1])
            prev = (x, y)
            n3 = sum(1 for (e2, n2), (xa, ya, _) in trames[p][2].items() if e2 != eq and n2 != gardiens[e2] and math.hypot(xa - x, ya - y) <= 3.0)
            c3 += n3
            c3max = max(c3max, n3)
        duree = (p1 - p0 + 1) * DT
        eng = [d for d in duels.get(num, []) if p0 <= d[0] <= p1 + 1]
        premier = min(eng) if eng else None
        fin_txt = "perte ou autre"
        for (q, g, issue) in par_pas.get(cle, []):
            if p1 - 2 <= q <= p1 + 2:
                fin_txt = f"{g} {issue}"
        mm, ss = divmod(p0 / 10.0, 60.0)
        print(f"  {int(mm):02d}:{ss:04.1f} {eq}{num} durée {duree:.1f} s distance {dist:.1f} m vitesse {dist / duree:.2f} m/s adversaires à 3 m {c3 / (p1 - p0 + 1):.2f} (max {c3max}) "
              f"engagement {('à ' + format((premier[0] - p0) * DT, '.1f') + ' s ' + str(premier[1]) + ' ' + str(premier[2])) if premier else 'aucun'} ; fin : {fin_txt}")
        v_tot += dist
        d_tot += duree
        n_pas += 1
    if d_tot:
        print(f"  {n_pas} possessions, vitesse moyenne (distance / durée) {v_tot / d_tot:.2f} m/s")


if __name__ == "__main__":
    mode = sys.argv[1] if len(sys.argv) > 1 else ""
    if mode == "mesure":
        mesure([a.split(":")[0] for a in sys.argv[2:]])
    elif mode == "duels":
        duels([a.split(":")[0] for a in sys.argv[2:]])
    elif mode == "minutes":
        minutes(sys.argv[2].split(":")[0], int(sys.argv[3]), int(sys.argv[4]))
    elif mode == "reel":
        reel(sys.argv[2])
    else:
        print(__doc__)
