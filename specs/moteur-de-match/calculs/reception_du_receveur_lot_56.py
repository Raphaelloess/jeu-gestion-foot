#!/usr/bin/env python3
"""Lot 56 : la réception et la reprise de course, mesurées pas à pas sur les journaux du moteur.
Rien ici ne touche au moteur. Définitions (écrites avant les chiffres, les mêmes partout) :

 - un pas dure 0,1 s ; la vitesse au pas p d'un joueur est la distance entre ses positions aux trames p-1 et p, divisée par 0,1 s ;
 - une « réception » est un événement « controle » réussi d'un joueur de champ (pas le gardien, numéro 1) : au pas p0 de l'événement, la trame montre le ballon « tenu » par ce joueur ;
   « nature » : « reception » (passe d'un partenaire), « ballon_libre » (ballon libre repris), « interception » (passe adverse coupée) ;
 - « avant le contrôle » : la vitesse au pas p0-1 ; « pendant le contrôle » : les vitesses aux pas p0, p0+1 et p0+2 (« controle.delai » vaut 2 pas : la première décision tombe au pas p0+2) ;
   « 0,5 s, 1 s, 2 s après » : les vitesses aux pas p0+5, p0+10 et p0+20 ;
 - « le cap avant » : la direction de la course entre les trames p0-3 et p0-1 (définie si le joueur court à 1 m/s ou plus) ;
 - « la direction demandée » : celle du porteur au point visé de sa première décision de jeu à partir de p0 (fichier des notes du porteur), si c'est une conduite ;
   « le virage demandé » : l'angle entre le cap avant et cette direction ;
 - « freine à zéro » : la vitesse tombe à moins de 1 m/s à l'un des pas p0+1 à p0+5, alors qu'elle était d'au moins 3 m/s avant le contrôle ;
 - « pas de porteur » : une trame où un joueur de champ tient le ballon et le tenait à la trame d'avant ; le temps depuis l'obtention est (p - p0) / 10 ;
   le sens d'attaque vient de « debut_de_periode » du journal (jamais d'un pas coupé à la main).

Modes (JOURNAL:DECISIONS pour chaque match, un ou plusieurs) :
  receptions J:D ...   le tableau des réceptions (vitesses, virage demandé, part qui freine à zéro, première décision)
  porteur J:D ...      la vitesse du porteur selon le temps depuis l'obtention (0-0,5 s, 0,5-1 s, 1-2 s, après), vitesse moyenne, part des pas sous 1 et 3 m/s
  minute J:D MIN_DEBUT MIN_FIN   les réceptions des minutes de jeu [MIN_DEBUT, MIN_FIN) du journal (période 1, minute de jeu = pas / 600) avec leurs vitesses
"""
import json
import math
import sys

DT = 0.1


# ------------------------------------------------------------------ lecture
def charger(chemin):
    """Les trames (pas -> (état du ballon, porteur, joueurs {(équipe, numéro): (x, y, motif)})), les événements « controle » et « passe », et les sens d'attaque."""
    trames = {}
    controles = []
    passes = []
    sens = {}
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
                g = d["genre"]
                if g == "controle":
                    controles.append(d)
                elif g == "passe":
                    passes.append(d)
                elif g == "debut_de_periode":
                    sens[d["pas"]] = d["sens"]
    return trames, controles, passes, sens


def charger_decisions(chemin):
    """Les décisions de jeu du porteur, par joueur, dans l'ordre du match."""
    par_joueur = {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            if d.get("genre") != "decision" or d["cas"] != "jeu":
                continue
            par_joueur.setdefault((d["equipe"], d["numero"]), []).append(d)
    return par_joueur


def sens_a(sens, pas, equipe):
    dernier = max(p for p in sens if p <= pas)
    return sens[dernier][equipe]


# ------------------------------------------------------------------ géométrie
def pos(trames, p, cle):
    t = trames.get(p)
    return None if t is None else t[2][cle][:2]


def vitesse(trames, p, cle):
    a, b = pos(trames, p - 1, cle), pos(trames, p, cle)
    if a is None or b is None:
        return None
    return math.hypot(b[0] - a[0], b[1] - a[1]) / DT


def cap_avant(trames, p0, cle):
    """La direction (dx, dy) de la course entre les trames p0-3 et p0-1, ou None si le joueur court à moins de 1 m/s."""
    a, b = pos(trames, p0 - 3, cle), pos(trames, p0 - 1, cle)
    if a is None or b is None:
        return None
    dx, dy = b[0] - a[0], b[1] - a[1]
    if math.hypot(dx, dy) / (2 * DT) < 1.0:
        return None
    return dx, dy


def angle_entre(u, v):
    """L'angle en degrés, de 0 à 180, entre deux vecteurs non nuls."""
    nu, nv = math.hypot(*u), math.hypot(*v)
    if nu == 0.0 or nv == 0.0:
        return None
    c = (u[0] * v[0] + u[1] * v[1]) / (nu * nv)
    return math.degrees(math.acos(max(-1.0, min(1.0, c))))


def tient(trames, p, cle):
    t = trames.get(p)
    return t is not None and t[0] == "tenu" and t[1] == cle


# ------------------------------------------------------------------ les réceptions
def receptions(trames, controles, passes, sens, par_joueur):
    """La liste des réceptions mesurées (dictionnaires), dans l'ordre du match."""
    sortie = []
    for c in controles:
        if c["issue"] != "reussi" or c["joueur"] == 1:
            continue
        cle = (c["equipe"], c["joueur"])
        p0 = c["pas"]
        if not tient(trames, p0, cle) or (p0 - 1) not in trames or tient(trames, p0 - 1, cle):
            continue
        r = {"p0": p0, "cle": cle, "nature": c["nature"], "vise": c.get("vise"), "vitesse_ballon": c.get("vitesse")}
        r["v_av"] = vitesse(trames, p0 - 1, cle)
        for k in (0, 1, 2, 5, 10, 20):
            r["v%d" % k] = vitesse(trames, p0 + k, cle)
            r["tient%d" % k] = tient(trames, p0 + k, cle)
        r["cap"] = cap_avant(trames, p0, cle)
        sa = sens_a(sens, p0, cle[0])
        r["sens"] = sa
        if r["cap"] is not None:
            r["cap_vs_attaque"] = angle_entre(r["cap"], (sa, 0.0))
        # la première décision de jeu à partir de p0
        r["decision"] = None
        for d in par_joueur.get(cle, []):
            if p0 <= d["pas"] <= p0 + 12:
                r["decision"] = d
                break
            if d["pas"] > p0 + 12:
                break
        r["choix"] = r["decision"]["choix"] if r["decision"] else None
        r["delai"] = (r["decision"]["pas"] - p0) if r["decision"] else None
        r["virage"] = None
        r["demande_vs_attaque"] = None
        d = r["decision"]
        if d is not None and d["choix"].startswith("conduite"):
            for o in d["options"]:
                if o["option"] == d["choix"]:
                    dem = (o["point"][0] - d["position"][0], o["point"][1] - d["position"][1])
                    if r["cap"] is not None:
                        r["virage"] = angle_entre(r["cap"], dem)
                    r["demande_vs_attaque"] = angle_entre(dem, (sa, 0.0))
        # la passe qui l'a amené (cap de la passe) : celle dont il est le « touche_par » et qui finit à p0 (ou un pas avant)
        r["cap_passe_vs_cap"] = None
        for q in passes:
            tp = q.get("touche_par")
            if tp and (tp["equipe"], tp["numero"]) == cle and abs(q.get("pas_fin", -99) - p0) <= 1 and "arrivee" in q:
                pas_dep = (q["arrivee"][0] - q["position"][0], q["arrivee"][1] - q["position"][1])
                if r["cap"] is not None:
                    r["cap_passe_vs_cap"] = angle_entre(r["cap"], pas_dep)
                break
        r["freine"] = None
        if r["v_av"] is not None and r["v_av"] >= 3.0:
            lim = [vitesse(trames, p0 + k, cle) for k in range(1, 6)]
            r["freine"] = any(v is not None and v < 1.0 for v in lim)
        sortie.append(r)
    return sortie


def moyenne(xs):
    xs = [x for x in xs if x is not None]
    return sum(xs) / len(xs) if xs else float("nan")


def mediane(xs):
    xs = sorted(x for x in xs if x is not None)
    if not xs:
        return float("nan")
    n = len(xs)
    return xs[n // 2] if n % 2 else (xs[n // 2 - 1] + xs[n // 2]) / 2


def f(x, nd=2):
    return "nan" if x is None or x != x else ("%." + str(nd) + "f") % x


def lire(arguments):
    sortie = []
    for a in arguments:
        j, d = a.split(":")
        trames, controles, passes, sens = charger(j)
        sortie.append((trames, controles, passes, sens, charger_decisions(d)))
    return sortie


def toutes_les_receptions(arguments):
    tout = []
    for trames, controles, passes, sens, par_joueur in lire(arguments):
        tout.extend(receptions(trames, controles, passes, sens, par_joueur))
    return tout


def ligne_de_vitesses(titre, rs):
    cles = ("v_av", "v0", "v1", "v2", "v5", "v10", "v20")
    print("  %-34s n=%5d  " % (titre, len(rs)) + "  ".join("%s %s" % (k, f(moyenne([r[k] for r in rs]))) for k in cles))


def mode_receptions(arguments):
    rs = toutes_les_receptions(arguments)
    print("%d match(s) ; %d réceptions de joueurs de champ (contrôle réussi, ballon tenu au pas du contrôle)" % (len(arguments), len(rs)))
    for nat in ("reception", "ballon_libre", "interception"):
        print("  nature %-13s : %d" % (nat, sum(1 for r in rs if r["nature"] == nat)))
    print("\n## vitesses moyennes (m/s), toutes réceptions puis par vitesse d'arrivée (v_av : avant le contrôle ; v0, v1, v2 : pas p0, p0+1, p0+2 ; v5, v10, v20 : 0,5 s, 1 s, 2 s après)")
    ligne_de_vitesses("toutes", rs)
    for nat in ("reception", "ballon_libre", "interception"):
        ligne_de_vitesses("nature " + nat, [r for r in rs if r["nature"] == nat])
    classes = [("v_av < 1 m/s", lambda v: v < 1.0), ("1 <= v_av < 3", lambda v: 1.0 <= v < 3.0), ("3 <= v_av < 5", lambda v: 3.0 <= v < 5.0), ("v_av >= 5 m/s", lambda v: v >= 5.0), ("v_av >= 3 m/s", lambda v: v >= 3.0)]
    for nom, test in classes:
        ligne_de_vitesses(nom, [r for r in rs if r["v_av"] is not None and test(r["v_av"])])
    lances = [r for r in rs if r["v_av"] is not None and r["v_av"] >= 3.0]
    print("\n## le receveur lancé (v_av >= 3 m/s) : %d réceptions, %.1f %% des réceptions" % (len(lances), 100.0 * len(lances) / max(1, len(rs))))
    print("  rapport à la vitesse d'avant (moyenne des rapports) : p0 %s, p0+1 %s, p0+2 %s, 0,5 s %s, 1 s %s, 2 s %s" % tuple(
        f(moyenne([r[k] / r["v_av"] for r in lances if r[k] is not None])) for k in ("v0", "v1", "v2", "v5", "v10", "v20")))
    print("  rapport (médiane des rapports) : p0 %s, p0+1 %s, p0+2 %s, 0,5 s %s, 1 s %s, 2 s %s" % tuple(
        f(mediane([r[k] / r["v_av"] for r in lances if r[k] is not None])) for k in ("v0", "v1", "v2", "v5", "v10", "v20")))
    fr = [r for r in lances if r["freine"]]
    print("  freine à zéro (moins de 1 m/s à l'un des pas p0+1 à p0+5) : %d sur %d, %.1f %%" % (len(fr), len(lances), 100.0 * len(fr) / max(1, len(lances))))
    print("  encore le ballon à 0,5 s / 1 s / 2 s : %.1f %% / %.1f %% / %.1f %%" % tuple(100.0 * sum(1 for r in lances if r[k]) / max(1, len(lances)) for k in ("tient5", "tient10", "tient20")))
    print("\n## le délai de la première décision (pas depuis p0) : " + ", ".join("%s : %d" % (k, n) for k, n in sorted(compte([r["delai"] for r in rs]).items(), key=lambda kv: str(kv[0]))))
    print("\n## la première décision de jeu du receveur : " + ", ".join("%s %.1f %%" % (k, 100.0 * n / len(rs)) for k, n in sorted(compte([r["choix"] if r["choix"] is None or not r["choix"].startswith("passe") else "passe" for r in rs]).items(), key=lambda kv: -kv[1])))
    print("\n## le virage demandé à la première conduite (angle entre le cap avant et la direction demandée), receveurs qui courent à 1 m/s ou plus avant le contrôle")
    avec = [r for r in rs if r["virage"] is not None]
    print("  %d réceptions avec cap avant et première décision conduite (sur %d)" % (len(avec), len(rs)))
    bornes = [(0, 45), (45, 90), (90, 135), (135, 181)]
    for lo, hi in bornes:
        sel = [r for r in avec if lo <= r["virage"] < hi]
        ligne_de_vitesses("virage de %d à %d°" % (lo, min(hi, 180)), sel)
    for lo, hi in bornes:
        sel = [r for r in avec if lo <= r["virage"] < hi and r["v_av"] >= 3.0]
        ligne_de_vitesses("  et v_av >= 3 : %d à %d°" % (lo, min(hi, 180)), sel)
    print("  part des virages de 90° ou plus : %.1f %% ; de 45° ou plus : %.1f %% (v_av >= 3 : %.1f %% et %.1f %%)" % (
        100.0 * sum(1 for r in avec if r["virage"] >= 90) / max(1, len(avec)), 100.0 * sum(1 for r in avec if r["virage"] >= 45) / max(1, len(avec)),
        100.0 * sum(1 for r in avec if r["virage"] >= 90 and r["v_av"] >= 3) / max(1, sum(1 for r in avec if r["v_av"] >= 3)),
        100.0 * sum(1 for r in avec if r["virage"] >= 45 and r["v_av"] >= 3) / max(1, sum(1 for r in avec if r["v_av"] >= 3))))
    print("  angle médian du virage demandé : %s° (v_av >= 3 : %s°)" % (f(mediane([r["virage"] for r in avec]), 0), f(mediane([r["virage"] for r in avec if r["v_av"] >= 3.0]), 0)))
    print("\n## le cap de la course avant le contrôle, par rapport au sens d'attaque (0° = vers le but adverse), receveurs qui courent à 1 m/s ou plus")
    cv = [r for r in rs if r.get("cap_vs_attaque") is not None]
    for lo, hi in [(0, 45), (45, 90), (90, 135), (135, 181)]:
        print("  cap avant de %d à %d° du sens d'attaque : %.1f %%" % (lo, min(hi, 180), 100.0 * sum(1 for r in cv if lo <= r["cap_vs_attaque"] < hi) / max(1, len(cv))))
    dv = [r for r in rs if r["demande_vs_attaque"] is not None]
    print("  direction demandée par la première conduite, par rapport au sens d'attaque : médiane %s°, moins de 45° : %.1f %%" % (
        f(mediane([r["demande_vs_attaque"] for r in dv]), 0), 100.0 * sum(1 for r in dv if r["demande_vs_attaque"] < 45) / max(1, len(dv))))
    cp = [r for r in rs if r["cap_passe_vs_cap"] is not None]
    print("  angle entre le cap du receveur et le cap de la passe : médiane %s° (%d passes)" % (f(mediane([r["cap_passe_vs_cap"] for r in cp]), 0), len(cp)))


def compte(xs):
    c = {}
    for x in xs:
        c[x] = c.get(x, 0) + 1
    return c


# ------------------------------------------------------------------ le porteur
def pas_de_porteur(trames):
    """Les pas de porteur d'un match : liste de (temps depuis l'obtention en pas, vitesse, motif, clé du joueur)."""
    sortie = []
    debut = {}
    for p in sorted(trames):
        etat, porteur, joueurs = trames[p]
        if etat == "tenu" and porteur is not None and porteur[1] != 1:
            prec = trames.get(p - 1)
            if prec is not None and prec[0] == "tenu" and prec[1] == porteur:
                v = vitesse(trames, p, porteur)
                sortie.append((p - debut.get(porteur, p), v, joueurs[porteur][2], porteur))
            else:
                debut[porteur] = p
    return sortie


def mode_porteur(arguments):
    tous = []
    for trames, _, _, _, _ in lire(arguments):
        tous.extend(pas_de_porteur(trames))
    n = len(tous)
    print("%d match(s) ; %d pas de porteur de champ" % (len(arguments), n))
    print("  vitesse moyenne du porteur : %s m/s ; part des pas à moins de 1 m/s : %.1f %% ; à moins de 3 m/s : %.1f %% ; en temporisation : %.1f %%" % (
        f(moyenne([t[1] for t in tous])), 100.0 * sum(1 for t in tous if t[1] < 1.0) / n, 100.0 * sum(1 for t in tous if t[1] < 3.0) / n,
        100.0 * sum(1 for t in tous if t[2] == "temporisation") / n))
    print("  selon le temps depuis l'obtention (moyenne en m/s ; part des pas à moins de 3 m/s ; part des pas du porteur) :")
    for nom, lo, hi in (("0 à 0,5 s", 0, 5), ("0,5 à 1 s", 5, 10), ("1 à 2 s", 10, 20), ("après 2 s", 20, 10 ** 9)):
        sel = [t for t in tous if lo <= t[0] < hi]
        print("    %-10s : %s m/s ; %.1f %% sous 3 m/s ; %.1f %% des pas (%d)" % (nom, f(moyenne([t[1] for t in sel])), 100.0 * sum(1 for t in sel if t[1] < 3.0) / max(1, len(sel)), 100.0 * len(sel) / n, len(sel)))
    print("  conduite seule (motif « conduite »), selon le temps depuis l'obtention :")
    for nom, lo, hi in (("0 à 0,5 s", 0, 5), ("0,5 à 1 s", 5, 10), ("1 à 2 s", 10, 20), ("après 2 s", 20, 10 ** 9)):
        sel = [t for t in tous if lo <= t[0] < hi and t[2] == "conduite"]
        print("    %-10s : %s m/s (%d pas)" % (nom, f(moyenne([t[1] for t in sel])), len(sel)))


def mode_minute(argument, debut, fin):
    j, d = argument.split(":")
    trames, controles, passes, sens = charger(j)
    rs = receptions(trames, controles, passes, sens, charger_decisions(d))
    lo, hi = int(float(debut) * 600), int(float(fin) * 600)
    sel = [r for r in rs if lo <= r["p0"] < hi]
    print("minutes %s à %s : %d réceptions" % (debut, fin, len(sel)))
    for r in sel:
        m, s = divmod(r["p0"] / 10.0, 60)
        print("  %02d:%04.1f pas %5d %s%-2d %-12s v_av %s  v0 %s  v1 %s  v2 %s  0,5 s %s  1 s %s  2 s %s  virage %s°  choix %s" % (
            m, s, r["p0"], r["cle"][0], r["cle"][1], r["nature"], f(r["v_av"]), f(r["v0"]), f(r["v1"]), f(r["v2"]), f(r["v5"]), f(r["v10"]), f(r["v20"]), f(r["virage"], 0), r["choix"]))


if __name__ == "__main__":
    if len(sys.argv) < 3:
        print(__doc__)
        sys.exit(1)
    mode = sys.argv[1]
    if mode == "receptions":
        mode_receptions(sys.argv[2:])
    elif mode == "porteur":
        mode_porteur(sys.argv[2:])
    elif mode == "minute":
        mode_minute(sys.argv[2], sys.argv[3], sys.argv[4])
    else:
        print(__doc__)
        sys.exit(1)
