#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Lot 59 : la décision du porteur en contre-attaque ou sous pression, lue sur les journaux du moteur (`./simu match --graine N --lots ... --notes-du-porteur` écrit match-N.journal.jsonl et match-N.decisions.jsonl).
Rien ici ne touche au moteur.

Définitions (écrites avant les chiffres, les mêmes partout) :
 - un pas dure 0,1 s ; la décision et l'événement « passe » d'une passe ont le même pas ; la photo d'un pas est l'état APRÈS le pas : ce que le porteur voit à la décision du pas P est la trame P-1 ;
 - une passe « perdue » : passe du jeu (remise « non »), au sol ou lobée, dont l'issue n'est pas « recue » (interceptée, contrée, sortie) ;
 - « garder » : les options temporisation et conduite_* de la même décision ; « note du garder » : la plus haute note (avec le bruit, celle que R49 compare) de ces options ; « l'écart » = note de la passe − note du garder ;
 - « note proche » : l'écart est inférieur à 0,001 (valeur absolue) ;
 - « le bonus de lot la fait gagner » : la passe porte un bonus d'aile (R222, champ « aile » de l'option) et sa note moins ce bonus est INFÉRIEURE à la note du garder, alors que sa note est au moins égale ;
 - « pari » : réussite estimée de la passe sous 0,7 (`passe_sure.pari`, R235) ;
 - « ignore la course du défenseur » : un adversaire de champ ferme la ligne quand on lui laisse sa vitesse du moment (e_elan < 0,3 s, la marge `passe.marge_ligne` ; comme passes_a_ligne_coupee_lot_39.py)
   alors que le départ arrêté qu'estime la Décision (R249 éteinte) la lit ouverte pour lui (e_arret >= 0,3 s : fermeture 0) ; « coupée par la course » : même chose avec e_elan <= 0 ;
 - « contre-attaque » : la dernière ligne « possession » du journal est une prise du ballon EN JEU (issue interception, tacle ou ballon_libre) par l'équipe du passeur, 8 s (80 pas) ou moins avant la passe ;
   « lignes adverses ouvertes » : au plus 5 adversaires de champ (la moitié des dix) sont plus près de leur but que le ballon, lus sur la trame P-1.
Modes :
  action1 J.jsonl D.jsonl PAS EQUIPE NUMERO     la décision de ce joueur à ce pas : options triées, défenseurs près de la ligne, e_arret et e_elan de chacun, contexte de la récupération
  passes J1 D1 [J2 D2 ...]                       les passes perdues de ces matchs rangées par ces définitions (et, pour comparer, toutes les passes)
  gestes J1 D1 [J2 D2 ...]                       ce que le porteur choisit en contre-attaque et ailleurs (passe, conduite, temporisation, tir, dribble)
"""
import json
import math
import sys

REACTION = 0.7
ACCEL = 4.0
VMAX = 7.0
RAYON = 1.0
HAUTEUR_PIED = 1.0
PAS = 0.1
RECUPERATIONS = ("interception", "tacle", "ballon_libre")
DUREE_CONTRE = 80
ADVERSAIRES_DEVANT_MAX = 5
PARI = 0.7
PROCHE = 0.001


def wilson(k, n):
    if n == 0:
        return (float("nan"), float("nan"))
    z = 1.96
    p = k / n
    d = 1 + z * z / n
    c = (p + z * z / (2 * n)) / d
    h = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / d
    return (100 * (c - h), 100 * (c + h))


def pc(k, n):
    if n == 0:
        return "sans objet (0 cas)"
    lo, hi = wilson(k, n)
    return "%.1f %% [%.1f ; %.1f] (%d sur %d)" % (100.0 * k / n, lo, hi, k, n)


def course_arretee(x):
    if x <= 0.0:
        return 0.0
    seuil = VMAX * VMAX / (2.0 * ACCEL)
    if x <= seuil:
        return math.sqrt(2.0 * x / ACCEL)
    return VMAX / ACCEL + (x - seuil) / VMAX


def course_lancee(x, s0):
    if x <= 0.0:
        return 0.0
    if s0 >= VMAX:
        return x / VMAX
    da = (VMAX * VMAX - s0 * s0) / (2.0 * ACCEL)
    if x <= da:
        return (-s0 + math.sqrt(s0 * s0 + 2.0 * ACCEL * x)) / ACCEL
    return (VMAX - s0) / ACCEL + (x - da) / VMAX


def dist_segment(px, py, ax, ay, bx, by):
    dx, dy = bx - ax, by - ay
    n2 = dx * dx + dy * dy
    t = 0.0 if n2 == 0 else ((px - ax) * dx + (py - ay) * dy) / n2
    t = 0.0 if t < 0 else (1.0 if t > 1 else t)
    return math.hypot(px - (ax + t * dx), py - (ay + t * dy))


def lire_journal(chemin):
    """Trames compactes {pas: (ballon, {A}, {B})}, passes du jeu, lignes « possession », sens d'attaque par période (debut_de_periode)."""
    trames, passes, possessions, sens = {}, [], [], {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if '"type":"trame"' in ligne:
                t = json.loads(ligne)
                b = t["ballon"]
                trames[t["pas"]] = ((b["position"][0], b["position"][1], b["hauteur"]),
                                    {j["numero"]: (j["position"][0], j["position"][1]) for j in t["joueurs"]["A"]},
                                    {j["numero"]: (j["position"][0], j["position"][1]) for j in t["joueurs"]["B"]})
            elif '"genre":"passe"' in ligne:
                e = json.loads(ligne)
                if e.get("remise") == "non":
                    passes.append(e)
            elif '"genre":"possession"' in ligne:
                possessions.append(json.loads(ligne))
            elif '"genre":"debut_de_periode"' in ligne:
                e = json.loads(ligne)
                sens[e["pas"]] = e
    return trames, passes, possessions, sens


def lire_decisions(chemin):
    """{(pas, équipe, numéro): décision complète}."""
    res = {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if '"genre":"decision"' not in ligne:
                continue
            d = json.loads(ligne)
            res[(d["pas"], d["equipe"], d["numero"])] = d
    return res


def option_choisie(d):
    for o in d["options"]:
        if o["option"] == d["choix"] and o["cible"] == d["choix_cible"]:
            return o
    return None


def garder(d):
    """La plus haute note (avec bruit) des options temporisation et conduite_*, avec l'option."""
    meilleure = None
    for o in d["options"]:
        if o["option"] == "temporisation" or o["option"].startswith("conduite"):
            if meilleure is None or o["note"] > meilleure["note"]:
                meilleure = o
    return meilleure


def recuperation_recente(possessions, pas, equipe):
    """Les pas écoulés depuis la prise du ballon en jeu par cette équipe, ou None (la dernière ligne « possession » avant ce pas)."""
    derniere = None
    for p in possessions:
        if p["pas"] >= pas:
            break
        derniere = p
    if derniere is None or derniere["equipe"] != equipe or derniere["issue"] not in RECUPERATIONS:
        return None
    return pas - derniere["pas"]


def sens_d_attaque(sens_periodes, pas, equipe):
    """+1 si l'équipe attaque vers les x croissants (journal : debut_de_periode, la période qui contient le pas)."""
    choisi = None
    for p in sorted(sens_periodes):
        if p <= pas:
            choisi = sens_periodes[p]
    if choisi is None:
        return None
    for cle in ("sens_de_A", "sens_a", "sensA", "sens"):
        if cle in choisi:
            s = choisi[cle]
            if isinstance(s, dict):
                return s.get(equipe)
            return s if equipe == "A" else -s
    return None


def adversaires_devant(trames, pas, equipe, bx, by, sens):
    """Nombre d'adversaires de champ plus près de leur but que le ballon (trame pas-1)."""
    if pas - 1 not in trames or sens is None:
        return None
    adv = trames[pas - 1][2 if equipe == "A" else 1]
    n = 0
    for num, (x, y) in adv.items():
        if num == 1:
            continue
        if (x - bx) * sens > 0.0:
            n += 1
    return n


def points_du_ballon(trames, e):
    """Les points (t, x, y) de la ligne que le porteur prévoit : droite du passeur au point visé à la vitesse de départ lue ; lobée : vol réel à 1 m ou moins du sol."""
    pas, fin = e["pas"], e["pas_fin"]
    ax, ay = e["position"]
    bx, by = e["point_vise"]
    lg = math.hypot(bx - ax, by - ay)
    pts = []
    if e["trajectoire"] == "sol":
        if e["issue"] == "contree" or fin - pas <= 2 or pas not in trames:
            return pts
        b1 = trames[pas][0]
        vit = math.hypot(b1[0] - ax, b1[1] - ay) / PAS
        if vit < 1.0 or lg <= 0.0:
            return pts
        ux, uy = (bx - ax) / lg, (by - ay) / lg
        t = PAS
        while vit * t <= lg - 3.0:
            pts.append((t, ax + ux * vit * t, ay + uy * vit * t))
            t += PAS
        return pts
    for k in range(pas, fin + 1):
        if k not in trames:
            break
        bal = trames[k][0]
        if bal[2] <= HAUTEUR_PIED:
            pts.append(((k - pas + 1) * PAS, bal[0], bal[1]))
    return pts


def retards(trames, e):
    """Par adversaire de champ : (numéro, d_ligne, e_arret, e_elan, vitesse) ; la lecture de passes_a_ligne_coupee_lot_39.py."""
    pas, eq = e["pas"], e["equipe"]
    adv = 2 if eq == "A" else 1
    if pas - 2 not in trames or pas - 1 not in trames:
        return []
    a0, a1 = trames[pas - 2][adv], trames[pas - 1][adv]
    ax, ay = e["position"]
    bx, by = e["point_vise"]
    pts = points_du_ballon(trames, e)
    sortie = []
    for num, (px, py) in a1.items():
        if num == 1:
            continue
        vx, vy = (px - a0[num][0]) / PAS, (py - a0[num][1]) / PAS
        qx, qy = px + vx * REACTION, py + vy * REACTION
        e_arret = e_elan = 1e9
        for t, x, y in pts:
            ea = REACTION + course_arretee(math.hypot(px - x, py - y) - RAYON) - t
            e_arret = min(e_arret, ea)
            dq = math.hypot(x - qx, y - qy)
            s0 = 0.0
            if dq > 0.0:
                s0 = max(0.0, (vx * (x - qx) + vy * (y - qy)) / dq)
            e_elan = min(e_elan, REACTION + course_lancee(dq - RAYON, s0) - t)
        sortie.append((num, dist_segment(px, py, ax, ay, bx, by), e_arret, e_elan, math.hypot(vx, vy)))
    return sortie


def ignore_la_course(trames, e):
    r = retards(trames, e)
    return any(el < 0.3 and ea >= 0.3 for _, _, ea, el, _ in r)


def coupee_par_la_course(trames, e):
    r = retards(trames, e)
    return any(el <= 0.0 and ea >= 0.3 for _, _, ea, el, _ in r)


# ------------------------------------------------------------------ action 1
def action1(chemin_j, chemin_d, pas, equipe, numero):
    trames, passes, possessions, sens = lire_journal(chemin_j)
    d = lire_decisions(chemin_d)[(pas, equipe, numero)]
    print("Décision de %s%d au pas %d (%d:%04.1f) : phase %s, pression %.4f, adversaire le plus proche %.2f m, possession individuelle depuis %d pas, choix %s vers %s"
          % (equipe, numero, pas, pas // 600, (pas % 600) / 10.0, d["phase"], d["pression"], d["adv_proche_m"], d["possession_pas"], d["choix"], d["choix_cible"]))
    print("options triées par note (note = ce que la Décision compare ; note_sans_bruit ; p = réussite estimée ; aile = bonus d'aile R222) :")
    for o in sorted(d["options"], key=lambda o: -o["note"]):
        print("  %-14s %-5s note %.6f sans bruit %.6f p %.4f composante %-11s longueur %5.2f aile %.6f fermeture %s"
              % (o["option"], o["cible"], o["note"], o["note_sans_bruit"], o["p"], o["composante"], o["longueur_m"], o.get("aile", 0.0), o["fermeture"]))
    ch = option_choisie(d)
    g = garder(d)
    if ch is not None and g is not None:
        aile = ch.get("aile", 0.0)
        print("écart passe - garder (avec bruit) %.6f ; sans le bonus d'aile %.6f ; garder = %s %.6f" % (ch["note"] - g["note"], ch["note"] - aile - g["note"], g["option"], g["note"]))
    rec = recuperation_recente(possessions, pas, equipe)
    print("prise du ballon en jeu par l'équipe, il y a %s pas" % rec)
    for e in passes:
        if e["pas"] == pas and e["equipe"] == equipe and e["joueur"] == numero:
            bx, by = e["position"]
            s = sens_d_attaque(sens, pas, equipe)
            print("passe %s vers %s (point %s), issue %s, touchée par %s, pas_fin %s ; adversaires de champ devant le ballon : %s (sens %s)"
                  % (e["trajectoire"], e["vise"], e["point_vise"], e["issue"], e.get("touche_par"), e["pas_fin"], adversaires_devant(trames, pas, equipe, bx, by, s), s))
            print("adversaires de champ près de la ligne (d_ligne <= 8 m) : numéro, distance à la ligne, e_arret, e_elan, vitesse m/s")
            for num, dl, ea, el, v in sorted(retards(trames, e), key=lambda r: r[1]):
                if dl <= 8.0:
                    print("   %s%d  d_ligne %.2f  e_arret %.3f  e_elan %.3f  vitesse %.2f" % ("A" if equipe == "B" else "B", num, dl, ea, el, v))
            print("ignore la course d'un défenseur (e_elan < 0,3 et e_arret >= 0,3) : %s ; coupée par la course (e_elan <= 0) : %s" % (ignore_la_course(trames, e), coupee_par_la_course(trames, e)))


# ------------------------------------------------------------------ passes perdues
def passes_perdues(chemins):
    toutes = []
    for i in range(0, len(chemins), 2):
        trames, passes, possessions, sens = lire_journal(chemins[i])
        decisions = lire_decisions(chemins[i + 1])
        for e in passes:
            d = decisions.get((e["pas"], e["equipe"], e["joueur"]))
            if d is None or d["choix"] not in ("passe_sol", "passe_lobee"):
                continue
            ch = option_choisie(d)
            g = garder(d)
            if ch is None or g is None:
                continue
            aile = ch.get("aile", 0.0)
            ecart = ch["note"] - g["note"]
            bx, by = e["position"]
            rec = recuperation_recente(possessions, e["pas"], e["equipe"])
            devant = adversaires_devant(trames, e["pas"], e["equipe"], bx, by, sens_d_attaque(sens, e["pas"], e["equipe"]))
            toutes.append({
                "graine": chemins[i], "perdue": e["issue"] != "recue", "issue": e["issue"], "traj": e["trajectoire"],
                "proche": abs(ecart) < PROCHE, "ecart": ecart,
                "bonus": aile > 0.0 and ch["note"] - aile < g["note"] <= ch["note"],
                "aile": aile > 0.0, "pari": ch["p"] < PARI, "p": ch["p"],
                "ignore": ignore_la_course(trames, e), "coupee": coupee_par_la_course(trames, e),
                "contre": rec is not None and rec <= DUREE_CONTRE,
                "ouvertes": devant is not None and devant <= ADVERSAIRES_DEVANT_MAX,
                "pression": d["pression"], "devant": devant,
            })
    return toutes


def ligne(titre, sel, tout):
    perdues = [r for r in sel if r["perdue"]]
    return "  %-92s %5d passes dont %5d perdues : %s" % (titre, len(sel), len(perdues), pc(len(perdues), len(sel)))


def mode_passes(chemins):
    t = passes_perdues(chemins)
    n_matchs = len(chemins) // 2
    perdues = [r for r in t if r["perdue"]]
    print("Passes du jeu avec leur décision : %d (%.1f par équipe et par match) dont %d perdues (%s)" % (len(t), len(t) / (2.0 * n_matchs), len(perdues), pc(len(perdues), len(t))))
    print("Issues des perdues : " + ", ".join("%s %d" % (k, sum(1 for r in perdues if r["issue"] == k)) for k in sorted({r["issue"] for r in perdues})))
    print("\nParmi les passes PERDUES (%d) :" % len(perdues))
    for titre, f in [
        ("note proche du garder (écart < 0,001)", lambda r: r["proche"]),
        ("le bonus d'aile la fait gagner", lambda r: r["bonus"]),
        ("le bonus d'aile la fait gagner, et pari (p < 0,7)", lambda r: r["bonus"] and r["pari"]),
        ("note proche ET bonus d'aile qui la fait gagner", lambda r: r["proche"] and r["bonus"]),
        ("ignore la course d'un défenseur (la course ferme la ligne, la Décision la lit ouverte)", lambda r: r["ignore"]),
        ("ligne coupée par la course (e_elan <= 0)", lambda r: r["coupee"]),
        ("contre-attaque (ballon pris en jeu il y a 8 s ou moins)", lambda r: r["contre"]),
        ("contre-attaque, lignes adverses ouvertes (au plus 5 adversaires devant le ballon)", lambda r: r["contre"] and r["ouvertes"]),
        ("contre-attaque, lignes ouvertes, note proche ou bonus qui la fait gagner", lambda r: r["contre"] and r["ouvertes"] and (r["proche"] or r["bonus"])),
        ("pari (p < 0,7)", lambda r: r["pari"]),
    ]:
        k = sum(1 for r in perdues if f(r))
        print("  %-92s %s" % (titre, pc(k, len(perdues))))
    print("\nLa part perdue selon la classe, parmi TOUTES les passes (la classe contre le reste) :")
    for titre, f in [
        ("bonus d'aile qui la fait gagner", lambda r: r["bonus"]),
        ("bonus d'aile qui la fait gagner et pari", lambda r: r["bonus"] and r["pari"]),
        ("note proche du garder", lambda r: r["proche"]),
        ("ignore la course d'un défenseur", lambda r: r["ignore"]),
        ("ligne coupée par la course (e_elan <= 0)", lambda r: r["coupee"]),
        ("contre-attaque", lambda r: r["contre"]),
        ("contre-attaque et lignes ouvertes", lambda r: r["contre"] and r["ouvertes"]),
        ("pari (p < 0,7)", lambda r: r["pari"]),
        ("passe avec bonus d'aile (qu'il la fasse gagner ou non)", lambda r: r["aile"]),
    ]:
        dans = [r for r in t if f(r)]
        hors = [r for r in t if not f(r)]
        print(ligne(titre, dans, t))
        print(ligne("  le reste", hors, t))


# ------------------------------------------------------------------ gestes
def mode_gestes(chemins):
    cles = ("passe", "conduite", "temporisation", "tir", "dribble", "autre")

    def rang(choix):
        if choix in ("passe_sol", "passe_lobee", "centre"):
            return "passe"
        if choix.startswith("conduite"):
            return "conduite"
        if choix == "temporisation":
            return "temporisation"
        if choix == "tir":
            return "tir"
        if choix == "dribble":
            return "dribble"
        return "autre"

    comptes = {"contre": dict.fromkeys(cles, 0), "contre_ouvert": dict.fromkeys(cles, 0), "ailleurs": dict.fromkeys(cles, 0)}
    for i in range(0, len(chemins), 2):
        trames, _, possessions, sens = lire_journal(chemins[i])
        for (pas, equipe, numero), d in lire_decisions(chemins[i + 1]).items():
            if d["cas"] != "jeu" or d["choix"] is None:
                continue
            rec = recuperation_recente(possessions, pas, equipe)
            contre = rec is not None and rec <= DUREE_CONTRE
            ouvert = False
            if contre:
                bx, by = d["position"]
                dv = adversaires_devant(trames, pas, equipe, bx, by, sens_d_attaque(sens, pas, equipe))
                ouvert = dv is not None and dv <= ADVERSAIRES_DEVANT_MAX
            c = rang(d["choix"])
            comptes["contre" if contre else "ailleurs"][c] += 1
            if ouvert:
                comptes["contre_ouvert"][c] += 1
    for nom, d in comptes.items():
        n = sum(d.values())
        print("  %-14s %s (n = %d décisions de jeu)" % (nom, " ; ".join("%s %.1f %%" % (c, 100.0 * d[c] / n) for c in cles if n), n))


if __name__ == "__main__":
    mode = sys.argv[1]
    if mode == "action1":
        action1(sys.argv[2], sys.argv[3], int(sys.argv[4]), sys.argv[5], int(sys.argv[6]))
    elif mode == "passes":
        mode_passes(sys.argv[2:])
    elif mode == "gestes":
        mode_gestes(sys.argv[2:])
    else:
        print(__doc__)
