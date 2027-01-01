#!/usr/bin/env python3
"""Lot 60 : la vitesse du porteur avec le ballon, mesurée pas à pas sur les journaux du moteur. Rien ici ne touche au moteur.

Définitions (écrites avant les chiffres, les mêmes partout) :
 - un pas dure 0,1 s ; la trame du pas p montre les positions APRÈS le pas p ; la vitesse au pas p est la distance entre les trames p-1 et p, divisée par 0,1 s ;
 - une « possession » est une suite de trames où le même joueur de champ tient le ballon (« tenu ») ; elle commence à la trame p0 (la première trame « tenu ») ; le temps depuis l'obtention d'un pas p est (p - p0) / 10 ;
   un « pas de porteur » est une trame p > p0 de la possession (le joueur tenait le ballon à la trame d'avant) ;
 - la « situation » d'une possession (comment le ballon est obtenu) : « lancée » (contrôle réussi, le joueur courait à 3 m/s ou plus à la trame p0-1), « lente » (1 à 3 m/s), « arrêtée » (moins de 1 m/s),
   « duel » (un événement « duel » gagné par ce joueur entre p0-3 et p0+1), « autre » (remise en jeu, gardien, ballon libre sans contrôle noté) ; le gardien (numéro 1) est écarté ;
 - « adversaire proche » : la distance du plus proche adversaire de champ (pas le gardien) à la trame du pas ;
 - « conduite » : le motif de la trame est « conduite » ; « temporisation » : le motif est « temporisation » (R31) ; une « période de décision » dure 5 pas (mesuré : 3 275 intervalles sur 3 322 pour la graine 1),
   la première décision du porteur tombe au pas p0+2 ;
 - les joueurs de la configuration mesurée ont tous les attributs à 50 (scénario base) : vitesse maximale 7 m/s (R7), plafond de conduite 5,6 m/s (0,8) ; les décisions donnent, par option de conduite, le point D à 5 m ;
   le sens d'attaque vient de « debut_de_periode » du journal (jamais d'un pas coupé à la main).

Modes (JOURNAL:DECISIONS pour chaque match, un ou plusieurs) :
  courbe J:D ...     la vitesse du porteur par seconde depuis l'obtention, jusqu'à 6 s, par situation et selon l'adversaire proche (moins de 3 m, 3 m ou plus)
  conduite J:D ...   les pas de conduite (motif « conduite », hors temporisation) : distribution des vitesses, et ce qui les plafonne (virage, freinage vers D, distance à D, corps devant)
  rejeu J:D ...      le rejeu de R8 (et de R278 et R279) sur chaque période de conduite, à partir de l'état réel, pour dire ce que la loi seule donne
  bilan NOM=J:D,J:D ...   la vitesse du porteur d'une configuration (moyenne, parts sous 1 et 3 m/s, temporisation, par tranche de temps, arrêts par match)
  retour J:D ...     la temporisation d'un porteur qui court : il dépasse son point d'attente et y revient (R61) : part des cas, distance
  departs J:D ...    d'où vient chaque départ lent (sous 3 m/s) d'une période de conduite
  budget J:D ...     le déficit au plafond de conduite, réparti sur tous les pas de porteur (temporisation, départ, virage, adversaire, libre)
  deficit J:D ...    par classe de période de conduite (départ lent, virage, adversaire, libre) : part, vitesse réelle, déficit au plafond, vitesse si le virage se faisait sans perte
"""
import json
import math
import sys

DT = 0.1

# Les valeurs de donnees/reglages/agents.json dont le rejeu a besoin (attributs 50 : R7 donne 7 m/s et 4 m/s² ; freinage 1,5 ; arrêt net 1,2 ; démarrage 0,25 ; conduite.part_vitesse 0,8 ; conduite.distance 5).
VMAX = 7.0
ACC = 4.0
PART_FREINAGE = 1.5
ARRET_NET = 1.2
PART_DEMARRAGE = 0.25
PART_CONDUITE = 0.8
PART_COURSE_BALLON = 0.94
PART_ACC_BALLON = 0.76
DISTANCE_CONDUITE = 5.0


# ------------------------------------------------------------------ lecture
def charger(chemin_j, chemin_d):
    """Un match : trames {pas: (état du ballon, porteur, {(équipe, numéro): (x, y, motif, geste)})}, contrôles, duels, sens d'attaque, décisions par joueur."""
    trames = {}
    controles = []
    duels = []
    sens = {}
    with open(chemin_j, encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            t = d.get("type")
            if t == "trame":
                joueurs = {}
                for eq in ("A", "B"):
                    for j in d["joueurs"][eq]:
                        joueurs[(eq, j["numero"])] = (j["position"][0], j["position"][1], j.get("motif"), j.get("geste"))
                pr = d["ballon"].get("porteur")
                trames[d["pas"]] = (d["ballon"]["etat"], (pr["equipe"], pr["numero"]) if pr else None, joueurs)
            elif t == "evenement":
                g = d["genre"]
                if g == "controle":
                    controles.append(d)
                elif g == "duel":
                    duels.append(d)
                elif g == "debut_de_periode":
                    sens[d["pas"]] = d["sens"]
    par_joueur = {}
    with open(chemin_d, encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            if d.get("genre") != "decision" or d["cas"] != "jeu":
                continue
            par_joueur.setdefault((d["equipe"], d["numero"]), []).append(d)
    return {"trames": trames, "controles": controles, "duels": duels, "sens": sens, "decisions": par_joueur}


def sens_a(sens, pas, equipe):
    dernier = max(p for p in sens if p <= pas)
    return sens[dernier][equipe]


def position(m, p, cle):
    t = m["trames"].get(p)
    return None if t is None else t[2][cle][:2]


def vitesse(m, p, cle):
    a, b = position(m, p - 1, cle), position(m, p, cle)
    if a is None or b is None:
        return None
    return math.hypot(b[0] - a[0], b[1] - a[1]) / DT


def tient(m, p, cle):
    t = m["trames"].get(p)
    return t is not None and t[0] == "tenu" and t[1] == cle


def adversaire_proche(m, p, cle):
    """La distance du plus proche adversaire de champ, et le nombre d'adversaires de champ à 3 m ou moins, à la trame p."""
    t = m["trames"][p]
    x, y = t[2][cle][:2]
    plus, n3 = None, 0
    for autre, (ax, ay, _mo, _ge) in t[2].items():
        if autre[0] == cle[0] or autre[1] == 1:
            continue
        d = math.hypot(ax - x, ay - y)
        if plus is None or d < plus:
            plus = d
        if d <= 3.0:
            n3 += 1
    return plus, n3


# ------------------------------------------------------------------ les possessions
def possessions(m):
    """La liste des possessions de joueurs de champ : {cle, p0, p1 (dernière trame « tenu »), situation, v_av}."""
    sortie = []
    pas = sorted(m["trames"])
    courante = None
    for p in pas:
        t = m["trames"][p]
        cle = t[1] if t[0] == "tenu" else None
        if courante is not None and (cle != courante["cle"] or p != courante["p1"] + 1):
            sortie.append(courante)
            courante = None
        if cle is not None and cle[1] != 1:
            if courante is None:
                courante = {"cle": cle, "p0": p, "p1": p}
            else:
                courante["p1"] = p
    if courante is not None:
        sortie.append(courante)
    controles = {}
    for c in m["controles"]:
        if c["issue"] == "reussi":
            controles.setdefault((c["equipe"], c["joueur"]), []).append(c)
    duels = {}
    for d in m["duels"]:
        if d["issue"] == "ballon_gagne":
            duels.setdefault((d["equipe"], d["joueur"]), []).append(d["pas"])
    for poss in sortie:
        cle, p0 = poss["cle"], poss["p0"]
        v_av = vitesse(m, p0 - 1, cle) if (p0 - 2) in m["trames"] else None
        poss["v_av"] = v_av
        poss["controle"] = next((c for c in controles.get(cle, []) if abs(c["pas"] - p0) <= 1), None)
        en_duel = any(p0 - 3 <= q <= p0 + 1 for q in duels.get(cle, []))
        if en_duel:
            poss["situation"] = "duel"
        elif poss["controle"] is not None and v_av is not None:
            poss["situation"] = "lancée" if v_av >= 3.0 else ("lente" if v_av >= 1.0 else "arrêtée")
        else:
            poss["situation"] = "autre"
    return sortie


def pas_de_porteur(m, poss):
    """Les pas de porteur d'une possession : (p, temps depuis l'obtention, vitesse, motif, adversaire proche, adversaires à 3 m)."""
    cle = poss["cle"]
    for p in range(poss["p0"] + 1, poss["p1"] + 1):
        v = vitesse(m, p, cle)
        if v is None:
            continue
        adv, n3 = adversaire_proche(m, p, cle)
        yield p, (p - poss["p0"]) * DT, v, m["trames"][p][2][cle][2], adv, n3


def charger_tout(args):
    """« J:D » -> match chargé, pour chaque argument."""
    sortie = []
    for a in args:
        j, d = a.split(":")
        sortie.append(charger(j, d))
    return sortie


def moyenne(l):
    return sum(l) / len(l) if l else float("nan")


def centile(l, q):
    if not l:
        return float("nan")
    s = sorted(l)
    return s[min(len(s) - 1, int(q * len(s)))]


def mediane(l):
    return centile(l, 0.5)


# ------------------------------------------------------------------ mode « courbe »
SITUATIONS = ("lancée", "lente", "arrêtée", "duel", "autre")


def courbe(matchs):
    """La vitesse du porteur par seconde depuis l'obtention, jusqu'à 6 s."""
    cases = {}  # (situation, seconde, proche) -> [vitesses]
    possessions_par_situation = {}
    total = []
    for m in matchs:
        for poss in possessions(m):
            possessions_par_situation[poss["situation"]] = possessions_par_situation.get(poss["situation"], 0) + 1
            for p, t, v, motif, adv, n3 in pas_de_porteur(m, poss):
                total.append((v, motif))
                s = int(t * 10 + 1e-6 - 1e-6) // 10 if t < 6.0 else 6
                # le pas 1 est à 0,1 s : la seconde 0 va de 0,1 à 1,0 s inclus
                s = min(int((t - 1e-9) / 1.0), 6) if t > 0 else 0
                if s >= 6:
                    continue
                prox = "adv<3m" if (adv is not None and adv < 3.0) else "adv>=3m"
                for sit in (situation_de(poss), "toutes"):
                    for pr in (prox, "tous"):
                        cases.setdefault((sit, s, pr), []).append(v)
    print("%d match(s), %d possessions de joueurs de champ ; %d pas de porteur ; vitesse moyenne %.2f m/s ; pas sous 3 m/s %.1f %%" % (
        len(matchs), sum(possessions_par_situation.values()), len(total), moyenne([v for v, _ in total]),
        100.0 * sum(1 for v, _ in total if v < 3.0) / max(1, len(total))))
    print("possessions par situation : " + " ; ".join("%s %d" % (s, possessions_par_situation.get(s, 0)) for s in SITUATIONS))
    print("vitesse moyenne du porteur (m/s) par seconde depuis l'obtention (0 = de 0,1 à 1 s) ; entre parenthèses : nombre de pas ; part des pas sous 3 m/s")
    for sit in ("toutes",) + SITUATIONS:
        for pr in ("tous", "adv<3m", "adv>=3m"):
            ligne = []
            for s in range(6):
                l = cases.get((sit, s, pr), [])
                if len(l) < 30:
                    ligne.append("   -            ")
                else:
                    ligne.append("%.2f (%5d) %3.0f%%" % (moyenne(l), len(l), 100.0 * sum(1 for v in l if v < 3.0) / len(l)))
            print("  %-8s %-8s | " % (sit, pr) + " | ".join(ligne))
    print("  (colonnes : 0-1 s | 1-2 s | 2-3 s | 3-4 s | 4-5 s | 5-6 s)")


def situation_de(poss):
    return poss["situation"]


# ------------------------------------------------------------------ R8 rejoué (copie de PasDuJoueur.Deplacer, sans R9)
def vitesse_d_approche(distance, baisse, arret_net, plafond):
    if not baisse > 0.0:
        return 0.0, False
    besoin = distance / DT
    bas = 0.0
    n = 0
    while True:
        haut = arret_net + n * baisse
        candidat = (besoin + baisse * n * (n + 1) / 2.0) / (n + 1)
        if candidat <= haut:
            v = candidat if candidat > bas else bas
            return (plafond, False) if v > plafond else (v, n == 0)
        if haut >= plafond:
            return plafond, False
        bas = haut
        n += 1


def pas_r8(x, y, vx, vy, cible, plafond_vitesse, part_acceleration=1.0, sans_freinage=False):
    """Un pas de R8 (étapes 1 à 4), sans R9. Rend (x, y, vx, vy)."""
    baisse = ACC * PART_FREINAGE * DT
    arret_net = ARRET_NET if ARRET_NET > baisse else baisse
    w = math.hypot(vx, vy)
    voulue, vox, voy, arrive = 0.0, 0.0, 0.0, False
    dx, dy = cible[0] - x, cible[1] - y
    distance = math.hypot(dx, dy)
    if distance > 0.0:
        plafond = 1.0 * plafond_vitesse
        if sans_freinage:
            besoin = distance / DT
            arrive = besoin <= plafond
            voulue = besoin if arrive else plafond
        else:
            voulue, arrive = vitesse_d_approche(distance, baisse, arret_net, plafond)
        vox, voy = voulue * dx / distance, voulue * dy / distance
    ex, ey = vox - vx, voy - vy
    ecart = math.hypot(ex, ey)
    limite = 0.0
    if w <= arret_net * (1.0 + 1e-9) and voulue <= w:
        atteinte = True
    else:
        if ex * vx + ey * vy < 0.0:
            limite = baisse
        else:
            part = min(1.0, w / plafond_vitesse) if plafond_vitesse > 0 else 1.0
            limite = ACC * (1.0 + PART_DEMARRAGE * (1.0 - 2.0 * part)) * DT * part_acceleration
        atteinte = ecart <= limite * (1.0 + 1e-9)
    if atteinte:
        vx, vy = vox, voy
    else:
        vx += ex * limite / ecart
        vy += ey * limite / ecart
    if vx == 0.0 and vy == 0.0:
        return x, y, vx, vy
    if atteinte and arrive:
        return cible[0], cible[1], vx, vy
    return x + vx * DT, y + vy * DT, vx, vy


REGLES = {
    "K14 (R8 seule)": (PART_CONDUITE * VMAX, 1.0, False),
    "R279 (pas de freinage vers D)": (PART_CONDUITE * VMAX, 1.0, True),
    "R278 (0,94 et 0,76)": (PART_COURSE_BALLON * VMAX, PART_ACC_BALLON, False),
    "R278 + R279": (PART_COURSE_BALLON * VMAX, PART_ACC_BALLON, True),
}


def angle_entre(u, v):
    nu, nv = math.hypot(*u), math.hypot(*v)
    if nu == 0.0 or nv == 0.0:
        return None
    c = (u[0] * v[0] + u[1] * v[1]) / (nu * nv)
    return math.degrees(math.acos(max(-1.0, min(1.0, c))))


# ------------------------------------------------------------------ les périodes de conduite
def periodes(m):
    """Les périodes de conduite : une décision « conduite_* » du porteur au pas d (décision du journal, ballon tenu à d-1 et à d), qui dure jusqu'à la décision suivante ou la fin de la possession.
    Chaque période : le joueur, d, les pas d..f (f = dernier pas de conduite de la période), D, l'état avant (position et vitesse à la trame d-1), la vitesse réelle à chaque pas, le motif, si la période est la première de la possession."""
    sortie = []
    for poss in possessions(m):
        cle = poss["cle"]
        decs = [d for d in m["decisions"].get(cle, []) if poss["p0"] <= d["pas"] <= poss["p1"]]
        for i, d in enumerate(decs):
            if not d["choix"].startswith("conduite"):
                continue
            opt = next((o for o in d["options"] if o["option"] == d["choix"]), None)
            if opt is None or opt.get("point") is None:
                continue
            pas_d = d["pas"]
            fin = decs[i + 1]["pas"] - 1 if i + 1 < len(decs) else poss["p1"]
            fin = min(fin, poss["p1"], pas_d + 4)
            if fin < pas_d:
                continue
            if not all((p in m["trames"] and (p - 1) in m["trames"]) for p in range(pas_d - 2, fin + 1)):
                continue
            pa, pb = position(m, pas_d - 2, cle), position(m, pas_d - 1, cle)
            etat = (pb[0], pb[1], (pb[0] - pa[0]) / DT, (pb[1] - pa[1]) / DT)
            vit = [vitesse(m, p, cle) for p in range(pas_d, fin + 1)]
            motifs = [m["trames"][p][2][cle][2] for p in range(pas_d, fin + 1)]
            adv, n3 = adversaire_proche(m, pas_d, cle)
            sortie.append({"cle": cle, "d": pas_d, "f": fin, "D": tuple(opt["point"]), "choix": d["choix"], "etat": etat, "vitesses": vit,
                           "motifs": motifs, "premiere": i == 0 or decs[i - 1]["pas"] < poss["p0"], "poss": poss, "adv": adv,
                           "t": (pas_d - poss["p0"]) * DT, "dec_prec": decs[i - 1] if i > 0 else None, "option": opt,
                           "pos_fin": [position(m, p, cle) for p in range(pas_d, fin + 1)]})
    return sortie


def rejouer_periode(per, regle):
    plafond, part_acc, sans_frein = REGLES[regle]
    x, y, vx, vy = per["etat"]
    sortie = []
    for _ in range(per["d"], per["f"] + 1):
        ox, oy = x, y
        x, y, vx, vy = pas_r8(x, y, vx, vy, per["D"], plafond, part_acc, sans_frein)
        sortie.append(math.hypot(x - ox, y - oy) / DT)
    return sortie


def conduite(matchs):
    """Les pas de conduite et ce qui les plafonne."""
    pers = []
    for m in matchs:
        pers.extend(periodes(m))
    pas_conduite = []
    for per in pers:
        for k, (v, mo) in enumerate(zip(per["vitesses"], per["motifs"])):
            if mo == "conduite":
                pas_conduite.append((v, per, k))
    vit = [v for v, _, _ in pas_conduite]
    print("%d périodes de conduite ; %d pas de conduite ; vitesse moyenne %.2f m/s ; médiane %.2f ; p10 %.2f ; p90 %.2f ; p98 %.2f ; part sous 3 m/s %.1f %%" % (
        len(pers), len(pas_conduite), moyenne(vit), mediane(vit), centile(vit, 0.1), centile(vit, 0.9), centile(vit, 0.98), 100.0 * sum(1 for v in vit if v < 3.0) / len(vit)))
    print("plafond de conduite (R61, 0,8 de 7 m/s) : %.2f m/s ; avec R278 (0,94) : %.2f m/s" % (PART_CONDUITE * VMAX, PART_COURSE_BALLON * VMAX))
    # distribution
    bornes = [0, 1, 2, 3, 4, 4.5, 5, 5.3, 5.5, 5.7, 100]
    print("distribution des vitesses de conduite :")
    for a, b in zip(bornes, bornes[1:]):
        n = sum(1 for v in vit if a <= v < b)
        print("  [%.1f ; %s[ : %5.1f %%" % (a, "%.1f" % b if b < 100 else "...", 100.0 * n / len(vit)))

    # par temps depuis l'obtention, sans adversaire à 5 m
    print("vitesse de conduite selon le temps depuis l'obtention de la période, sans adversaire à 5 m au début de la période (moyenne ; part du plafond) :")
    for a, b in ((0, 0.5), (0.5, 1), (1, 2), (2, 3), (3, 5), (5, 99)):
        l = [v for v, per, k in pas_conduite if a <= per["t"] < b and per["adv"] is not None and per["adv"] >= 5.0]
        print("  %.1f à %s s : %.2f m/s (%d pas) ; médiane %.2f" % (a, b, moyenne(l), len(l), mediane(l)))

    # selon le rang du pas dans la période (0 = premier pas de la période)
    print("vitesse de conduite selon le rang du pas dans la période de décision (0 = le pas de la décision), t >= 2 s, sans adversaire à 5 m :")
    for k in range(5):
        l = [v for v, per, kk in pas_conduite if kk == k and per["t"] >= 2.0 and per["adv"] is not None and per["adv"] >= 5.0]
        print("  rang %d : %.2f m/s (%d pas)" % (k, moyenne(l), len(l)))

    # selon le virage demandé à la décision : angle entre la vitesse avant et la direction de D
    print("vitesse de conduite selon le virage demandé (angle entre la vitesse d'avant et la direction de D), vitesse d'avant >= 3 m/s, t >= 1 s, sans adversaire à 5 m :")
    for a, b in ((0, 20), (20, 45), (45, 90), (90, 135), (135, 181)):
        l = []
        l0 = []
        for v, per, k in pas_conduite:
            x, y, vx, vy = per["etat"]
            if math.hypot(vx, vy) < 3.0 or per["t"] < 1.0 or per["adv"] is None or per["adv"] < 5.0:
                continue
            ang = angle_entre((vx, vy), (per["D"][0] - x, per["D"][1] - y))
            if ang is not None and a <= ang < b:
                l.append(v)
                if k == 0:
                    l0.append(math.hypot(vx, vy))
        print("  virage de %3d à %3d° : %.2f m/s sur %d pas (vitesse d'avant %.2f)" % (a, b, moyenne(l), len(l), moyenne(l0)))
    # part de la conduite par classe de virage
    tous = 0
    classes = {}
    for per in pers:
        x, y, vx, vy = per["etat"]
        if math.hypot(vx, vy) < 3.0:
            continue
        ang = angle_entre((vx, vy), (per["D"][0] - x, per["D"][1] - y))
        if ang is None:
            continue
        tous += 1
        c = 0 if ang < 20 else 1 if ang < 45 else 2 if ang < 90 else 3 if ang < 135 else 4
        classes[c] = classes.get(c, 0) + 1
    print("part des périodes (vitesse d'avant >= 3 m/s) par classe de virage : " + " ; ".join("%s %.1f %%" % (n, 100.0 * classes.get(i, 0) / tous) for i, n in enumerate(("< 20°", "20-45°", "45-90°", "90-135°", ">= 135°"))))


def rejeu(matchs):
    """Le rejeu de R8 sur chaque période de conduite : la loi seule, à partir de l'état réel, avec et sans R278 et R279."""
    pers = []
    for m in matchs:
        pers.extend(periodes(m))
    # on ne garde que les périodes entièrement en conduite (pas de temporisation ni de tir dans la période)
    pleines = [p for p in pers if all(mo == "conduite" for mo in p["motifs"]) and len(p["motifs"]) == 5]
    print("%d périodes de conduite ; %d pleines (5 pas de conduite de suite)" % (len(pers), len(pleines)))
    groupes = {
        "toutes": pleines,
        "pas la première de la possession": [p for p in pleines if not p["premiere"]],
        "pas la première, sans adversaire à 5 m": [p for p in pleines if not p["premiere"] and p["adv"] is not None and p["adv"] >= 5.0],
        "pas la première, sans adversaire à 5 m, t >= 2 s": [p for p in pleines if not p["premiere"] and p["adv"] is not None and p["adv"] >= 5.0 and p["t"] >= 2.0],
    }
    for nom, liste in groupes.items():
        if not liste:
            continue
        reel = [moyenne(p["vitesses"]) for p in liste]
        print("%s : %d périodes ; vitesse moyenne réelle %.2f m/s" % (nom, len(liste), moyenne(reel)))
        ecarts_k14 = []
        for regle in REGLES:
            sim = [moyenne(rejouer_periode(p, regle)) for p in liste]
            print("    rejeu %-32s : %.2f m/s" % (regle, moyenne(sim)))
            if regle.startswith("K14"):
                ecarts_k14 = [abs(a - b) for a, b in zip(sim, reel)]
        ok = sum(1 for e in ecarts_k14 if e < 0.05)
        print("    le rejeu de R8 seule redonne la vitesse réelle à 0,05 m/s près pour %d périodes sur %d (%.1f %%) ; écart moyen %.3f m/s" % (ok, len(liste), 100.0 * ok / len(liste), moyenne(ecarts_k14)))


def rejouer_periode_tournee(per, regle, part_gardee=1.0):
    """Le même rejeu, mais la vitesse d'avant est d'abord tournée vers D (sa grandeur multipliée par « part_gardee ») : ce que donnerait un virage sans perte (1,0) ou avec perte."""
    plafond, part_acc, sans_frein = REGLES[regle]
    x, y, vx, vy = per["etat"]
    w = math.hypot(vx, vy)
    dx, dy = per["D"][0] - x, per["D"][1] - y
    n = math.hypot(dx, dy)
    if w > 0.0 and n > 0.0:
        vx, vy = part_gardee * w * dx / n, part_gardee * w * dy / n
    sortie = []
    for _ in range(per["d"], per["f"] + 1):
        ox, oy = x, y
        x, y, vx, vy = pas_r8(x, y, vx, vy, per["D"], plafond, part_acc, sans_frein)
        sortie.append(math.hypot(x - ox, y - oy) / DT)
    return sortie


def classe_de_periode(per):
    """La classe d'une période de conduite, dans l'ordre : départ lent (vitesse d'avant sous 3 m/s), virage de 45° ou plus, adversaire à moins de 5 m, libre."""
    x, y, vx, vy = per["etat"]
    w = math.hypot(vx, vy)
    if w < 3.0:
        return "départ sous 3 m/s"
    ang = angle_entre((vx, vy), (per["D"][0] - x, per["D"][1] - y))
    if ang is not None and ang >= 45.0:
        return "virage de 45° ou plus"
    if per["adv"] is not None and per["adv"] < 5.0:
        return "adversaire à moins de 5 m"
    return "libre (départ 3 m/s ou plus, virage < 45°)"


def deficit(matchs):
    """Ce qui fait la vitesse des périodes de conduite : par classe, la part des pas, la vitesse réelle, et la vitesse si le virage se faisait sans perte."""
    pers = []
    for m in matchs:
        pers.extend(periodes(m))
    pleines = [p for p in pers if all(mo == "conduite" for mo in p["motifs"]) and len(p["motifs"]) == 5]
    total = len(pleines)
    plafond = PART_CONDUITE * VMAX
    print("%d périodes de conduite pleines (5 pas de conduite de suite) ; plafond de conduite %.2f m/s" % (total, plafond))
    somme_deficit = sum(plafond - moyenne(p["vitesses"]) for p in pleines)
    print("classe | part des périodes | vitesse réelle | déficit au plafond (part du total) | vitesse avec virage sans perte | idem et adversaires ignorés (même loi)")
    for nom in ("départ sous 3 m/s", "virage de 45° ou plus", "adversaire à moins de 5 m", "libre (départ 3 m/s ou plus, virage < 45°)"):
        l = [p for p in pleines if classe_de_periode(p) == nom]
        if not l:
            continue
        reel = moyenne([moyenne(p["vitesses"]) for p in l])
        sans_perte = moyenne([moyenne(rejouer_periode_tournee(p, "K14 (R8 seule)")) for p in l])
        d = sum(plafond - moyenne(p["vitesses"]) for p in l)
        print("  %-45s | %5.1f %% (%d) | %.2f | %4.1f %% | %.2f" % (nom, 100.0 * len(l) / total, len(l), reel, 100.0 * d / somme_deficit, sans_perte))
    print("toutes : réel %.2f ; virage sans perte %.2f ; virage sans perte et R278 + R279 %.2f" % (
        moyenne([moyenne(p["vitesses"]) for p in pleines]),
        moyenne([moyenne(rejouer_periode_tournee(p, "K14 (R8 seule)")) for p in pleines]),
        moyenne([moyenne(rejouer_periode_tournee(p, "R278 + R279")) for p in pleines])))
    # les périodes qui suivent immédiatement une réception (première période de la possession), par situation
    print("première période de la possession, par situation (virage demandé = angle entre la vitesse d'avant et D) :")
    for sit in SITUATIONS:
        l = [p for p in pleines if p["premiere"] and p["poss"]["situation"] == sit]
        if len(l) < 20:
            continue
        angs = []
        for p in l:
            x, y, vx, vy = p["etat"]
            a = angle_entre((vx, vy), (p["D"][0] - x, p["D"][1] - y))
            if a is not None and math.hypot(vx, vy) >= 1.0:
                angs.append(a)
        print("  %-8s : %4d périodes ; vitesse d'avant %.2f m/s ; virage médian %.0f° ; vitesse réelle de la période %.2f ; avec virage sans perte %.2f ; avec R278 + R279 %.2f" % (
            sit, len(l), moyenne([math.hypot(p["etat"][2], p["etat"][3]) for p in l]), mediane(angs),
            moyenne([moyenne(p["vitesses"]) for p in l]),
            moyenne([moyenne(rejouer_periode_tournee(p, "K14 (R8 seule)")) for p in l]),
            moyenne([moyenne(rejouer_periode_tournee(p, "R278 + R279")) for p in l])))


def cause_du_depart_lent(per):
    """Pourquoi la période commence sous 3 m/s : première période de la possession (selon la situation), sinon ce qui précède (temporisation, passe non jouée, conduite précédente : virage ou adversaire)."""
    if per["premiere"]:
        return "1re période, " + per["poss"]["situation"]
    prec = per["dec_prec"]
    if prec is None:
        return "autre"
    if prec["choix"] == "temporisation":
        return "après une temporisation"
    if prec["choix"].startswith("conduite"):
        if per["d"] - prec["pas"] != 5:
            return "après une conduite interrompue"
        x, y, vx, vy = per["etat"]
        # le virage demandé PAR la décision précédente, et l'adversaire au début de la période précédente
        return "après une conduite (virage ou corps)"
    return "après " + prec["choix"]


def departs_lents(matchs):
    """Les périodes de conduite qui commencent sous 3 m/s : d'où viennent-elles, et à quelle vitesse vont-elles ?"""
    pers = []
    for m in matchs:
        pers.extend(periodes(m))
    lents = [p for p in pers if math.hypot(p["etat"][2], p["etat"][3]) < 3.0]
    print("%d périodes de conduite sur %d commencent sous 3 m/s (%.1f %%)" % (len(lents), len(pers), 100.0 * len(lents) / len(pers)))
    causes = {}
    for p in lents:
        causes.setdefault(cause_du_depart_lent(p), []).append(p)
    for nom, l in sorted(causes.items(), key=lambda x: -len(x[1])):
        print("  %-42s : %5d (%4.1f %%) ; vitesse d'avant %.2f ; vitesse de la période %.2f ; adversaire à moins de 3 m %.0f %%" % (
            nom, len(l), 100.0 * len(l) / len(lents), moyenne([math.hypot(p["etat"][2], p["etat"][3]) for p in l]),
            moyenne([moyenne(p["vitesses"]) for p in l]), 100.0 * sum(1 for p in l if p["adv"] is not None and p["adv"] < 3.0) / len(l)))
    # les périodes qui suivent une conduite : la vitesse de la période précédente et son virage
    l = causes.get("après une conduite (virage ou corps)", [])
    if l:
        virages = []
        for p in l:
            prec = p["dec_prec"]
            opt = next((o for o in prec["options"] if o["option"] == prec["choix"]), None)
            if opt is None or opt.get("point") is None:
                continue
            # cap de la décision précédente, cap de celle-ci
            virages.append(angle_entre((opt["point"][0] - prec["position"][0], opt["point"][1] - prec["position"][1]), (p["D"][0] - p["etat"][0], p["D"][1] - p["etat"][1])))
        virages = [v for v in virages if v is not None]
        print("  pour « après une conduite » : changement de direction entre les deux décisions : médiane %.0f° ; 45° ou plus : %.0f %% ; moins de 20° : %.0f %%" % (
            mediane(virages), 100.0 * sum(1 for v in virages if v >= 45.0) / len(virages), 100.0 * sum(1 for v in virages if v < 20.0) / len(virages)))


def budget(matchs):
    """Le budget de la vitesse de TOUS les pas de porteur : chaque pas est rangé dans une classe (avant la 1re décision, temporisation, conduite selon la classe de sa période, autre), avec la part des pas,
    la vitesse moyenne, et la part du déficit à la croisière (plafond de conduite 5,6 m/s)."""
    plafond = PART_CONDUITE * VMAX
    cases = {}
    total_pas = 0
    for m in matchs:
        pers = {(p["cle"], p["d"]): p for p in periodes(m)}
        for poss in possessions(m):
            cle = poss["cle"]
            decs = [d for d in m["decisions"].get(cle, []) if poss["p0"] <= d["pas"] <= poss["p1"]]
            for p, t, v, motif, adv, n3 in pas_de_porteur(m, poss):
                total_pas += 1
                courante = None
                for d in decs:
                    if d["pas"] <= p:
                        courante = d
                    else:
                        break
                if courante is None:
                    classe = "avant la 1re décision (contrôle, R31)"
                elif courante["choix"] == "temporisation" or motif == "temporisation":
                    classe = "temporisation (décision du porteur)"
                elif courante["choix"].startswith("conduite"):
                    per = pers.get((cle, courante["pas"]))
                    if per is None:
                        classe = "conduite sans période lisible"
                    else:
                        c = classe_de_periode(per)
                        if per["premiere"] and c.startswith("départ"):
                            c = "départ sous 3 m/s, 1re période de la possession"
                        classe = "conduite, " + c
                else:
                    classe = "autre (passe, tir, dribble...)"
                cases.setdefault(classe, []).append(v)
    tous = [v for l in cases.values() for v in l]
    deficit_total = sum(plafond - v for v in tous)
    print("%d pas de porteur ; vitesse moyenne %.2f m/s ; déficit au plafond de %.1f m/s réparti ainsi :" % (total_pas, moyenne(tous), plafond))
    print("classe | part des pas | vitesse moyenne | part du déficit")
    for nom, l in sorted(cases.items(), key=lambda x: -sum(plafond - v for v in x[1])):
        print("  %-55s | %5.1f %% | %.2f | %5.1f %%" % (nom, 100.0 * len(l) / total_pas, moyenne(l), 100.0 * sum(plafond - v for v in l) / deficit_total))


def arrets(m, poss):
    """Les arrêts d'une possession : le porteur va à 3 m/s ou plus, puis passe sous 1 m/s dans la seconde qui suit (ballon tenu). Rend la liste des (pas, choix de la décision en cours, adversaire proche)."""
    cle = poss["cle"]
    decs = [x for x in m["decisions"].get(cle, []) if poss["p0"] <= x["pas"] <= poss["p1"]]
    vs = {p: vitesse(m, p, cle) for p in range(poss["p0"] + 1, poss["p1"] + 1)}
    ps = sorted(vs)
    sortie = []
    i = 0
    while i < len(ps):
        p = ps[i]
        if vs[p] >= 3.0:
            fin = next((q for q in range(p + 1, min(p + 11, poss["p1"] + 1)) if vs.get(q, 9.0) < 1.0), None)
            if fin is not None:
                cur = None
                for dd in decs:
                    if dd["pas"] <= fin:
                        cur = dd
                adv, _n = adversaire_proche(m, fin, cle)
                sortie.append((fin, cur["choix"] if cur else "(avant la 1re décision)", adv))
                q = fin
                while q in vs and vs[q] < 1.0:
                    q += 1
                while i < len(ps) and ps[i] < q:
                    i += 1
                continue
        i += 1
    return sortie


def bilan(nom, matchs):
    """La vitesse du porteur d'une configuration : moyenne, part sous 1 et 3 m/s, temporisation, conduite, arrêts par match, par tranche de temps depuis l'obtention."""
    tous, tempo, cond = [], 0, []
    tranches = {(0, 0.5): [], (0.5, 1): [], (1, 2): [], (2, 99): []}
    nb_arrets, arrets_tempo, possessions_n = 0, 0, 0
    for m in matchs:
        for poss in possessions(m):
            possessions_n += 1
            for p, t, v, motif, adv, n3 in pas_de_porteur(m, poss):
                tous.append(v)
                if motif == "temporisation":
                    tempo += 1
                if motif == "conduite":
                    cond.append(v)
                for (a, b), l in tranches.items():
                    if a < t - 1e-9 <= b or (a == 0 and t <= b):
                        l.append(v)
                        break
            for _fin, choix, _adv in arrets(m, poss):
                nb_arrets += 1
                if choix == "temporisation":
                    arrets_tempo += 1
    n = len(tous)
    print("%s (%d matchs) : %d possessions, %d pas de porteur (%.1f par possession) ; vitesse moyenne %.2f m/s ; sous 1 m/s %.1f %% ; sous 3 m/s %.1f %% ; temporisation %.1f %% ; conduite %.2f m/s" % (
        nom, len(matchs), possessions_n, n, n / possessions_n, moyenne(tous), 100.0 * sum(1 for v in tous if v < 1.0) / n, 100.0 * sum(1 for v in tous if v < 3.0) / n, 100.0 * tempo / n, moyenne(cond)))
    print("    par tranche depuis l'obtention : " + " ; ".join("%s s %.2f" % (("%g-%g" % k), moyenne(l)) for k, l in tranches.items()) +
          " ; arrêts (3 m/s puis moins de 1 m/s en 1 s) par match : %.1f dont %.1f sur une temporisation" % (nb_arrets / len(matchs), arrets_tempo / len(matchs)))


def retour_sur_le_point(matchs):
    """R61 : « en temporisation, il reste sur place » vise l'endroit où le geste TEMPORISER est donné. Un porteur qui court freine sur plusieurs pas, dépasse ce point et y revient. Compte, pour chaque décision de
    temporisation prise à 3 m/s ou plus : la distance dont il dépasse le point, et s'il revient (un pas où sa vitesse est opposée à sa vitesse d'avant, à 0,5 m/s ou plus)."""
    n = 0
    revient = 0
    depassements = []
    reculs = []
    for m in matchs:
        for poss in possessions(m):
            cle = poss["cle"]
            decs = [d for d in m["decisions"].get(cle, []) if poss["p0"] <= d["pas"] <= poss["p1"]]
            for i, d in enumerate(decs):
                if d["choix"] != "temporisation":
                    continue
                pas = d["pas"]
                if (pas - 2) not in m["trames"] or pas + 4 > poss["p1"]:
                    continue
                va = vitesse(m, pas - 1, cle)
                if va is None or va < 3.0:
                    continue
                if i > 0 and decs[i - 1]["choix"] == "temporisation" and decs[i - 1]["pas"] == pas - 5:
                    continue  # la suite d'une attente : seul le premier pas d'attente est compté
                pa, pb = position(m, pas - 2, cle), position(m, pas - 1, cle)
                ux, uy = pb[0] - pa[0], pb[1] - pa[1]
                nrm = math.hypot(ux, uy)
                ux, uy = ux / nrm, uy / nrm
                point = pb
                n += 1
                maxi = 0.0
                recul = 0.0
                for q in range(pas, min(pas + 5, poss["p1"]) + 1):
                    a, b = position(m, q - 1, cle), position(m, q, cle)
                    if a is None or b is None:
                        break
                    dq = (b[0] - point[0]) * ux + (b[1] - point[1]) * uy
                    maxi = max(maxi, dq)
                    vx, vy = (b[0] - a[0]) / DT, (b[1] - a[1]) / DT
                    if vx * ux + vy * uy <= -0.5:
                        recul = max(recul, -(vx * ux + vy * uy))
                depassements.append(maxi)
                reculs.append(recul)
                if recul > 0.0:
                    revient += 1
    print("%d décisions de temporisation prises à 3 m/s ou plus (première de chaque attente), sur %d matchs" % (n, len(matchs)))
    print("  distance dont le porteur dépasse le point où il a décidé d'attendre (0,5 s) : médiane %.2f m ; p90 %.2f m ; plus de 1 m : %.0f %%" % (
        mediane(depassements), centile(depassements, 0.9), 100.0 * sum(1 for x in depassements if x > 1.0) / n))
    print("  il repart en arrière (vitesse opposée à sa course, 0,5 m/s ou plus, dans les 0,5 s) : %d sur %d (%.0f %%) ; vitesse de recul médiane %.2f m/s" % (
        revient, n, 100.0 * revient / n, mediane([r for r in reculs if r > 0])))


def main():
    if len(sys.argv) < 3:
        print(__doc__)
        return
    mode = sys.argv[1]
    if mode == "bilan":
        for arg in sys.argv[2:]:
            nom, liste = arg.split("=", 1)
            bilan(nom, charger_tout(liste.split(",")))
        return
    matchs = charger_tout(sys.argv[2:])
    if mode == "courbe":
        courbe(matchs)
    elif mode == "conduite":
        conduite(matchs)
    elif mode == "rejeu":
        rejeu(matchs)
    elif mode == "retour":
        retour_sur_le_point(matchs)
    elif mode == "budget":
        budget(matchs)
    elif mode == "departs":
        departs_lents(matchs)
    elif mode == "deficit":
        deficit(matchs)
    else:
        print("mode inconnu : %s" % mode)
        sys.exit(1)


if __name__ == "__main__":
    main()
