#!/usr/bin/env python3
"""Lot 63 : les coups francs (mur, attaquants seuls dans la surface) et les buts qui n'ont pas de tir (un centre qui entre dans le but), lus sur les journaux du moteur.
Rien ici ne touche au moteur. Définitions (écrites avant les chiffres, les mêmes partout) :

 - un pas dure 0,1 s ; le terrain fait 105 x 68 m, centré en (0 ; 0) ; l'équipe qui attaque au pas p attaque la ligne x = sens x 52,5, « sens » étant lu à la ligne « debut_de_periode » la plus récente ;
 - « coup franc » : une ligne « remise_en_jeu » de sorte « coup_franc » (le pas est celui où le ballon est joué) ; « de faute » : la ligne « ballon_mort » qui le précède (issue « faute ») ; les autres sont des coups francs de hors-jeu ;
   « près du but » : à 35 m ou moins du centre du but (tir.distance_max, la limite où le mur de R208 se place) ;
 - « distance » : du ballon au centre du but ; « angle latéral » : atan(|y| / distance au plan de la ligne de but), en degrés ; « ouverture » : l'angle sous lequel les deux poteaux (y = ±3,66) se voient du ballon, en degrés ;
 - « le mur » : les défenseurs de champ à 8,5 m ou plus et 9,8 m ou moins du ballon (le mur de R208 se place à 9,15 m), dans l'angle qui va du ballon aux deux poteaux, élargi de 0,15 rad de chaque côté (état du pas qui précède le coup franc ;
   le plan de R208 n'est pas écrit dans le journal) ;
 - « la surface » : à 16,5 m ou moins de la ligne de but et |y| <= 20,16 m ; « attaquants dans la surface » : les joueurs de champ de l'équipe qui attaque, hors le tireur ; « défenseurs dans la surface » : les joueurs de champ de l'équipe qui défend, hors le gardien ;
 - « attaquant seul » : un attaquant dans la surface dont le défenseur de champ le plus proche est à plus de 3,0 m (« seul avec le gardien » : le gardien compte comme défenseur) ; les états lus sont ceux du pas qui précède l'événement (la photo d'un pas montre l'état après le pas) ;
 - « marqueurs dans la surface » : les défenseurs dans la surface dont le motif de la trame est « marquage » ;
 - « la suite d'un coup franc » : le premier événement « tir », « centre » ou « tete » de l'équipe qui tire, dans les 100 pas qui suivent le coup franc (10 s) ; « tireur seul » : son défenseur de champ le plus proche est à plus de 3,0 m ;
 - « tir de loin » : une ligne « tir » à plus de 18 m du centre du but ; « angle fermé » : une ligne « tir » dont l'ouverture est inférieure à 15 degrés ; « latéral » : le joueur n° 2 ou n° 5 (les deux arrières latéraux de l'en-tête, positions de départ à |y| = 26,7 m) ;
 - « but sans tir » : une ligne « but » qu'aucune ligne « tir » de l'équipe n'explique (pas_fin égal au pas du but) ; « centre direct » : une ligne « centre » (ou « passe ») sans « touche_par » dont le pas_fin est celui du but.

Modes :
  extraire J.jsonl SORTIE.json    garde, d'un journal, les coups francs, les tirs, les buts et les comptes du match ; le journal peut alors être effacé
  resume SORTIE1.json ...         le tableau d'un jeu de graines
  ecart A1.json,A2.json... -- B1.json,B2.json...   l'écart apparié graine par graine (B moins A), moyenne et intervalle à 95 % (1,96 écart-type / racine de n)
  scene J.jsonl PAS_DEBUT PAS_FIN   les lignes et les positions d'une scène (trames toutes les 10 pas), pour la regarder
"""
import json
import math
import sys
from collections import Counter

DEMI_LONGUEUR = 52.5
DEMI_BUT = 3.66
SURFACE_PROFONDEUR = 16.5
SURFACE_DEMI_LARGEUR = 20.16
DISTANCE_MAX_MUR = 35.0
SEUL = 3.0


def charger(chemin):
    """Les événements (dans l'ordre) et, par pas, (ballon, {(équipe, numéro): (x, y, motif)})."""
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
                        joueurs[(eq, j["numero"])] = (j["position"][0], j["position"][1], j.get("motif"))
                trames[d["pas"]] = (d["ballon"], joueurs)
    return evenements, trames


def autre(eq):
    return "B" if eq == "A" else "A"


class Match:
    def __init__(self, chemin):
        self.ev, self.tr = charger(chemin)
        self.periodes = [(e["pas"], e["sens"]) for e in self.ev if e["genre"] == "debut_de_periode"]

    def sens(self, equipe, pas):
        s = None
        for p, sn in self.periodes:
            if p <= pas:
                s = sn
        return s[equipe]

    def joueurs(self, pas):
        """L'état du pas qui précède (la photo d'un pas montre l'état après le pas)."""
        p = pas - 1
        while p not in self.tr and p > 0:
            p -= 1
        return self.tr[p][1]


def dans_la_surface(x, y, sens):
    return sens * x >= DEMI_LONGUEUR - SURFACE_PROFONDEUR and abs(y) <= SURFACE_DEMI_LARGEUR


def distance_au_but(x, y, sens):
    return math.hypot(sens * DEMI_LONGUEUR - x, y)


def ouverture(x, y, sens):
    gx = sens * DEMI_LONGUEUR
    a1 = math.atan2(DEMI_BUT - y, abs(gx - x))
    a2 = math.atan2(-DEMI_BUT - y, abs(gx - x))
    return math.degrees(abs(a1 - a2))


def angle_lateral(x, y, sens):
    return math.degrees(math.atan2(abs(y), max(0.01, abs(sens * DEMI_LONGUEUR - x))))


def plus_proche_defenseur(joueurs, equipe_att, x, y, avec_gardien=False):
    adv = autre(equipe_att)
    best = 999.0
    for (eq, n), (jx, jy, _) in joueurs.items():
        if eq != adv or (n == 1 and not avec_gardien):
            continue
        d = math.hypot(jx - x, jy - y)
        if d < best:
            best = d
    return best


def etat_de_la_surface(joueurs, equipe_att, sens, tireur=None):
    """Attaquants et défenseurs dans la surface, attaquants seuls (sans et avec le gardien), marqueurs."""
    adv = autre(equipe_att)
    att = [(n, x, y) for (eq, n), (x, y, _) in joueurs.items() if eq == equipe_att and n != 1 and n != tireur and dans_la_surface(x, y, sens)]
    dfs = [(n, x, y, m) for (eq, n), (x, y, m) in joueurs.items() if eq == adv and n != 1 and dans_la_surface(x, y, sens)]
    dist = [plus_proche_defenseur(joueurs, equipe_att, x, y, False) for n, x, y in att]
    seuls = [n for n, x, y in att if plus_proche_defenseur(joueurs, equipe_att, x, y, False) > SEUL]
    seuls_gk = [n for n, x, y in att if plus_proche_defenseur(joueurs, equipe_att, x, y, True) > SEUL]
    marqueurs = sum(1 for n, x, y, m in dfs if m == "marquage")
    return {"att": len(att), "def": len(dfs), "seuls": len(seuls), "seuls_gk": len(seuls_gk), "marqueurs": marqueurs, "loin5": sum(1 for v in dist if v > 5.0), "dist": dist}


def le_mur(joueurs, equipe_att, sens, bx, by):
    gx = sens * DEMI_LONGUEUR
    a1 = math.atan2(DEMI_BUT - by, gx - bx)
    a2 = math.atan2(-DEMI_BUT - by, gx - bx)
    lo, hi = min(a1, a2), max(a1, a2)
    n = 0
    for (eq, num), (x, y, _) in joueurs.items():
        if eq == equipe_att or num == 1:
            continue
        d = math.hypot(x - bx, y - by)
        a = math.atan2(y - by, x - bx)
        if 8.5 <= d <= 9.8 and lo - 0.15 <= a <= hi + 0.15:
            n += 1
    return n


def extraire(chemin):
    m = Match(chemin)
    ev = m.ev
    sortie = {"chemin": chemin, "fin": None, "coups_francs": [], "tirs": [], "buts": [], "comptes": {}}
    for e in ev:
        if e.get("type") == "fin":
            sortie["fin"] = e
    morts = [e for e in ev if e["genre"] == "ballon_mort"]
    # tirs
    for e in ev:
        if e["genre"] != "tir":
            continue
        eq = e["equipe"]
        s = m.sens(eq, e["pas"])
        x, y = e["position"]
        joueurs = m.joueurs(e["pas"])
        sortie["tirs"].append({
            "pas": e["pas"], "equipe": eq, "joueur": e["joueur"], "x": x, "y": y, "d": distance_au_but(x, y, s), "ouv": ouverture(x, y, s),
            "lat": angle_lateral(x, y, s), "issue": e["issue"], "vitesse": e.get("vitesse"), "surface": e.get("surface"), "p_estime": e.get("p_estime"),
            "pas_fin": e.get("pas_fin"), "seul": plus_proche_defenseur(joueurs, eq, x, y) > SEUL, "partie": e.get("partie"), "remise": e.get("remise"),
        })
    # buts
    for e in ev:
        if e["genre"] != "but":
            continue
        p = e["pas"]
        eq = e["pour"]
        tirs = [t for t in sortie["tirs"] if t["pas_fin"] == p and t["equipe"] == eq and t["issue"] == "cadre"]
        cen = [x for x in ev if x["genre"] in ("centre", "passe") and x.get("pas_fin") == p and x["equipe"] == eq]
        b = {"pas": p, "pour": eq, "joueur": e["joueur"]}
        if tirs:
            b["origine"] = "tir"
            b["tir_pas"] = tirs[0]["pas"]
        elif cen:
            c = cen[0]
            b["origine"] = "centre_direct" if c.get("touche_par") is None else "autre"
            b["genre"] = c["genre"]
            s = m.sens(eq, c["pas"])
            x, y = c["position"]
            b["x"], b["y"], b["d"] = x, y, distance_au_but(x, y, s)
            b["duree"] = p - c["pas"]
            b["point_vise"] = c.get("point_vise")
            b["arrivee"] = c.get("arrivee")
        else:
            b["origine"] = "autre"
        sortie["buts"].append(b)
    # coups francs
    pas_tirs = sorted(((e["pas"], e) for e in ev if e["genre"] in ("tir", "centre", "tete") and e.get("equipe") in ("A", "B")), key=lambda z: z[0])
    for e in ev:
        if e["genre"] != "remise_en_jeu" or e.get("sorte") != "coup_franc":
            continue
        p = e["pas"]
        eq = e["equipe"]
        s = m.sens(eq, p)
        bx, by = e["position"]
        avant = [z for z in morts if z["pas"] <= p]
        de_faute = bool(avant) and avant[-1].get("issue") == "faute"
        joueurs = m.joueurs(p)
        d = distance_au_but(bx, by, s)
        cf = {"pas": p, "equipe": eq, "de_faute": de_faute, "d": d, "lat": angle_lateral(bx, by, s), "ouv": ouverture(bx, by, s), "x": bx, "y": by,
              "mur": le_mur(joueurs, eq, s, bx, by) if d <= DISTANCE_MAX_MUR else None}
        etat0 = etat_de_la_surface(joueurs, eq, s, e["joueur"])
        cf.update({k: v for k, v in etat0.items() if k != "dist"})
        cf["dist"] = etat0["dist"]
        suite = next((z for q, z in pas_tirs if p < q <= p + 100 and z["equipe"] == eq), None)
        if suite is not None:
            q = suite["pas"]
            sj = m.joueurs(q)
            sx, sy = suite["position"]
            cf["suite"] = suite["genre"]
            cf["suite_dt"] = q - p
            cf["suite_issue"] = suite.get("issue")
            cf["suite_d"] = distance_au_but(sx, sy, m.sens(eq, q))
            cf["suite_tireur_seul"] = plus_proche_defenseur(sj, eq, sx, sy) > SEUL
            cf["suite_tireur_dist"] = plus_proche_defenseur(sj, eq, sx, sy)
            etat = etat_de_la_surface(sj, eq, m.sens(eq, q), suite["joueur"])
            cf["suite_att"], cf["suite_def"], cf["suite_seuls"], cf["suite_seuls_gk"], cf["suite_marqueurs"], cf["suite_loin5"] = etat["att"], etat["def"], etat["seuls"], etat["seuls_gk"], etat["marqueurs"], etat["loin5"]
            cf["suite_but"] = any(b["origine"] == "tir" and b["pour"] == eq and 0 <= b["pas"] - q <= 60 for b in sortie["buts"])
        sortie["coups_francs"].append(cf)
    # comptes
    c = Counter(e["genre"] for e in ev)
    arrets = Counter(e["issue"] for e in ev if e["genre"] == "arret")
    sortie["comptes"] = {
        "tirs": c["tir"], "buts": c["but"], "centres": c["centre"], "corners": sum(1 for e in ev if e["genre"] == "remise_en_jeu" and e.get("sorte") == "corner"),
        "fautes": c["faute"], "coups_francs": sum(1 for e in ev if e["genre"] == "remise_en_jeu" and e.get("sorte") == "coup_franc"),
        "arrets_captes": arrets["capte"], "arrets_repousses": arrets["repousse"],
        "tirs_loin": sum(1 for t in sortie["tirs"] if t["d"] > 18.0), "buts_loin": sum(1 for b in sortie["buts"] if b["origine"] == "tir" and next(t for t in sortie["tirs"] if t["pas"] == b["tir_pas"])["d"] > 18.0),
        "tirs_ferme": sum(1 for t in sortie["tirs"] if t["ouv"] < 15.0), "buts_ferme": sum(1 for b in sortie["buts"] if b["origine"] == "tir" and next(t for t in sortie["tirs"] if t["pas"] == b["tir_pas"])["ouv"] < 15.0),
        "tirs_laterals": sum(1 for t in sortie["tirs"] if t["joueur"] in (2, 5)), "buts_laterals": sum(1 for b in sortie["buts"] if b["origine"] == "tir" and b["joueur"] in (2, 5)),
        "buts_sans_tir": sum(1 for b in sortie["buts"] if b["origine"] != "tir"), "buts_centre_direct": sum(1 for b in sortie["buts"] if b["origine"] == "centre_direct"),
    }
    return sortie


def moy(l):
    return sum(l) / len(l) if l else float("nan")


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * (p * (1 - p) / n + z * z / (4 * n * n)) ** 0.5
    return (100 * (c - r) / d, 100 * (c + r) / d)


def ecrire_wilson(k, n):
    lo, hi = wilson(k, n)
    return "%.1f %% [%.1f ; %.1f] (%d sur %d)" % (100.0 * k / n if n else 0.0, lo, hi, k, n)


def resume(fichiers):
    S = [json.load(open(f, encoding="utf-8")) for f in fichiers]
    nm = len(S)
    print("%d matchs (%s)" % (nm, ", ".join(s["chemin"].split("/")[-1] for s in S[:3]) + (" ..." if nm > 3 else "")))
    cf = [c for s in S for c in s["coups_francs"]]
    proches = [c for c in cf if c["d"] <= DISTANCE_MAX_MUR]
    de_faute = [c for c in proches if c["de_faute"]]
    print("Coups francs : %.2f par match ; à 35 m ou moins : %.2f par match ; de faute à 35 m ou moins : %.2f par match (%d coups francs au total)" % (len(cf) / nm, len(proches) / nm, len(de_faute) / nm, len(cf)))
    print("Mur (défenseurs de champ à 8,5-9,8 m dans l'angle des poteaux), coups francs de faute à 35 m ou moins, par tranche de distance :")
    for lo, hi in ((0, 20), (20, 25), (25, 30), (30, 35.01)):
        t = [c for c in de_faute if lo <= c["d"] < hi]
        if t:
            h = Counter(c["mur"] for c in t)
            print("   %2d à %2d m : %3d coups francs, mur moyen %.2f ; répartition %s" % (lo, min(hi, 35), len(t), moy([c["mur"] for c in t]), dict(sorted(h.items()))))
    if de_faute:
        print("   tous : mur moyen %.2f ; 0 homme : %d ; 5 hommes ou plus : %d" % (moy([c["mur"] for c in de_faute]), sum(1 for c in de_faute if c["mur"] == 0), sum(1 for c in de_faute if c["mur"] >= 5)))
    print("Mur par angle latéral (de faute, à 35 m ou moins) :")
    for lo, hi in ((0, 15), (15, 30), (30, 90)):
        t = [c for c in de_faute if lo <= c["lat"] < hi]
        if t:
            print("   angle %2d à %2d degrés : %3d coups francs, mur moyen %.2f" % (lo, hi, len(t), moy([c["mur"] for c in t])))
    dedans = [c for c in cf if c["d"] <= 45.0]
    print("Surface au moment où le coup franc est joué (coups francs à 45 m ou moins, %d) : attaquants %.2f, défenseurs de champ %.2f (dont marqueurs %.2f), attaquants seuls (sans défenseur de champ à 3 m) %.2f, seuls même avec le gardien %.2f" % (
        len(dedans), moy([c["att"] for c in dedans]), moy([c["def"] for c in dedans]), moy([c["marqueurs"] for c in dedans]), moy([c["seuls"] for c in dedans]), moy([c["seuls_gk"] for c in dedans])))
    print("   coups francs avec au moins un attaquant seul dans la surface au coup franc : %s" % ecrire_wilson(sum(1 for c in dedans if c["seuls"] >= 1), len(dedans)))
    dd = [v for c in dedans for v in c["dist"]]
    if dd:
        print("   distance du défenseur de champ le plus proche de chaque attaquant de la surface (%d attaquants) : moyenne %.2f m, médiane %.2f m, à plus de 5 m : %s" % (
            len(dd), moy(dd), sorted(dd)[len(dd) // 2], ecrire_wilson(sum(1 for v in dd if v > 5.0), len(dd))))
    sv = [c for c in dedans if "suite" in c]
    print("Suite d'un coup franc à 45 m ou moins (premier tir, centre ou tête dans les 10 s) : %s" % ecrire_wilson(len(sv), len(dedans)))
    for g in ("tir", "centre", "tete"):
        t = [c for c in sv if c["suite"] == g]
        if t:
            print("   %-6s %3d : délai médian %.1f s, distance médiane %.1f m, attaquants dans la surface %.2f, défenseurs %.2f, seuls %.2f (seuls avec gardien %.2f), tireur ou centreur sans défenseur à 3 m : %s, but dans les 6 s : %d" % (
                g, len(t), sorted(c["suite_dt"] for c in t)[len(t) // 2] / 10.0, sorted(c["suite_d"] for c in t)[len(t) // 2], moy([c["suite_att"] for c in t]), moy([c["suite_def"] for c in t]),
                moy([c["suite_seuls"] for c in t]), moy([c["suite_seuls_gk"] for c in t]), ecrire_wilson(sum(1 for c in t if c["suite_tireur_seul"]), len(t)), sum(1 for c in t if c["suite_but"])))
    frappes = [c for c in sv]
    if frappes:
        print("   à la frappe, attaquants de la surface à plus de 5 m de tout défenseur de champ : %.2f par frappe (sur %.2f attaquants)" % (moy([c["suite_loin5"] for c in frappes]), moy([c["suite_att"] for c in frappes])))
    print("   à la frappe (tir, centre ou tête) : au moins un attaquant seul dans la surface : %s" % ecrire_wilson(sum(1 for c in frappes if c["suite_seuls"] >= 1), len(frappes)))
    buts_cf = sum(1 for c in sv if c["suite_but"])
    print("Buts venus d'un coup franc (tir dans les 10 s suivies d'un but dans les 6 s) : %.2f par match (%d sur %d matchs)" % (buts_cf / nm, buts_cf, nm))
    direct = [t for s in S for t in s["tirs"] if t.get("remise") == "coup_franc"]
    print("Tirs directs de coup franc (champ « remise ») : %.2f par match" % (len(direct) / nm))
    # tirs et buts
    t = [x for s in S for x in s["tirs"]]
    b = [x for s in S for x in s["buts"]]
    cpt = {k: sum(s["comptes"][k] for s in S) for k in S[0]["comptes"]}
    print("Par équipe et par match : tirs %.2f ; buts %.2f ; centres %.2f ; corners %.2f ; fautes %.2f ; arrêts captés %.2f ; repoussés %.2f" % tuple(
        cpt[k] / nm / 2 for k in ("tirs", "buts", "centres", "corners", "fautes", "arrets_captes", "arrets_repousses")))
    print("Tirs de loin (plus de 18 m) : %.2f par équipe et par match, buts %d (%s)" % (cpt["tirs_loin"] / nm / 2, cpt["buts_loin"], ecrire_wilson(cpt["buts_loin"], cpt["tirs_loin"])))
    print("Tirs d'angle fermé (ouverture sous 15 degrés) : %.2f par équipe et par match, buts %d (%s)" % (cpt["tirs_ferme"] / nm / 2, cpt["buts_ferme"], ecrire_wilson(cpt["buts_ferme"], cpt["tirs_ferme"])))
    print("Tirs des latéraux (n° 2 et 5) : %.2f par équipe et par match (part des tirs %s), buts %d" % (cpt["tirs_laterals"] / nm / 2, ecrire_wilson(cpt["tirs_laterals"], cpt["tirs"]), cpt["buts_laterals"]))
    print("Buts sans tir (le ballon d'une passe ou d'un centre entre sans qu'un tir l'explique) : %d sur %d buts (%s) ; centres directs sans aucune touche : %d ; par match %.2f" % (
        cpt["buts_sans_tir"], cpt["buts"], ecrire_wilson(cpt["buts_sans_tir"], cpt["buts"]), cpt["buts_centre_direct"], cpt["buts_centre_direct"] / nm))
    cd = [x for x in b if x["origine"] == "centre_direct"]
    for x in cd:
        print("   but sans tir : pas %d (%s), joueur %d, %s de %.1f m, durée de vol %.1f s, but pour %s" % (x["pas"], "%d:%04.1f" % (x["pas"] // 600, (x["pas"] % 600) / 10.0), x["joueur"], x["genre"], x["d"], x["duree"] / 10.0, x["pour"]))


def ecart(argv):
    i = argv.index("--")
    A = [json.load(open(f, encoding="utf-8")) for f in argv[0].split(",")]
    B = [json.load(open(f, encoding="utf-8")) for f in argv[i + 1].split(",")]
    assert len(A) == len(B)

    def par_match(S, f):
        return [f(s) for s in S]

    mesures = {
        "tirs par équipe et par match": lambda s: s["comptes"]["tirs"] / 2,
        "buts": lambda s: s["comptes"]["buts"] / 2,
        "arrêts captés": lambda s: s["comptes"]["arrets_captes"] / 2,
        "arrêts repoussés": lambda s: s["comptes"]["arrets_repousses"] / 2,
        "centres": lambda s: s["comptes"]["centres"] / 2,
        "corners": lambda s: s["comptes"]["corners"] / 2,
        "fautes": lambda s: s["comptes"]["fautes"] / 2,
        "coups francs (tous)": lambda s: s["comptes"]["coups_francs"] / 2,
        "tirs de loin (plus de 18 m)": lambda s: s["comptes"]["tirs_loin"] / 2,
        "buts de loin (plus de 18 m)": lambda s: s["comptes"]["buts_loin"] / 2,
        "tirs d'angle fermé": lambda s: s["comptes"]["tirs_ferme"] / 2,
        "buts d'angle fermé": lambda s: s["comptes"]["buts_ferme"] / 2,
        "tirs des latéraux": lambda s: s["comptes"]["tirs_laterals"] / 2,
        "buts sans tir (centre qui entre)": lambda s: s["comptes"]["buts_sans_tir"] / 2,
        "mur moyen (faute, 35 m ou moins)": lambda s: moy([c["mur"] for c in s["coups_francs"] if c["de_faute"] and c["d"] <= DISTANCE_MAX_MUR]),
        "attaquants seuls dans la surface au coup franc (45 m ou moins)": lambda s: moy([c["seuls"] for c in s["coups_francs"] if c["d"] <= 45.0]),
        "défenseurs dans la surface au coup franc (45 m ou moins)": lambda s: moy([c["def"] for c in s["coups_francs"] if c["d"] <= 45.0]),
    }
    print("Écart apparié graine par graine (B moins A), intervalle à 95 %% = 1,96 écart-type / racine de %d ; * = l'intervalle exclut zéro" % len(A))
    for nom, f in mesures.items():
        a, b = par_match(A, f), par_match(B, f)
        paires = [(x, y) for x, y in zip(a, b) if not (math.isnan(x) or math.isnan(y))]
        if len(paires) < 2:
            continue
        diffs = [y - x for x, y in paires]
        mu = moy(diffs)
        sd = (sum((d - mu) ** 2 for d in diffs) / (len(diffs) - 1)) ** 0.5
        h = 1.96 * sd / len(diffs) ** 0.5
        print("  %-62s A %.3f  B %.3f  écart %+.3f [%+.3f ; %+.3f]%s" % (nom, moy([x for x, _ in paires]), moy([y for _, y in paires]), mu, mu - h, mu + h, " *" if (mu - h > 0 or mu + h < 0) else ""))


def scene(chemin, a, b):
    m = Match(chemin)
    for e in m.ev:
        if a <= e["pas"] <= b and e["genre"] not in ("phase", "possession", "anticipation", "conduite", "controle"):
            print(json.dumps(e, ensure_ascii=False)[:400])
    for p in range(a, b + 1, 10):
        if p in m.tr:
            bl, j = m.tr[p]
            print("pas %d ballon %s h=%.2f %s" % (p, bl["position"], bl["hauteur"], bl["etat"]))
            print("   " + " ".join("%s%d(%.1f;%.1f;%s)" % (eq, n, x, y, (mo or "-")[:4]) for (eq, n), (x, y, mo) in sorted(j.items())))


def main():
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    mode = sys.argv[1]
    if mode == "extraire":
        s = extraire(sys.argv[2])
        with open(sys.argv[3], "w", encoding="utf-8") as f:
            json.dump(s, f)
    elif mode == "resume":
        resume(sys.argv[2:])
    elif mode == "ecart":
        ecart(sys.argv[2:])
    elif mode == "scene":
        scene(sys.argv[2], int(sys.argv[3]), int(sys.argv[4]))
    else:
        sys.exit(__doc__)


if __name__ == "__main__":
    main()
