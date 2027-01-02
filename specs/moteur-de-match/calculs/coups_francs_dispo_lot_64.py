#!/usr/bin/env python3
"""Lot 64 : la disposition d'un coup franc (mur, marqueurs, attaquants, gardien) et l'origine des buts de plus de 18 m, lues sur les journaux du moteur.
Rien ici ne touche au moteur. Ce programme s'appuie sur celui du lot 63 (coups_francs_et_buts_directs_lot_63.py : mêmes définitions, même lecture du journal) et ajoute ce que le lot 64 mesure.
Définitions (écrites avant les chiffres, les mêmes partout ; un pas dure 0,1 s ; l'état lu est celui du pas qui précède la remise en jeu, la photo d'un pas montrant l'état après le pas) :

 - « coup franc proche » : une ligne « remise_en_jeu » de sorte « coup_franc » dont le ballon est à 30 m ou moins du centre du but ; « de faute » : le ballon mort qui le précède a pour issue « faute » ;
 - « profondeur » d'un joueur : sa distance à la ligne de but que l'équipe qui attaque vise (52,5 m moins sens x abscisse) ; plus elle est petite, plus il est près du but ;
 - « le mur » : défenseurs de champ à 8,5-9,8 m du ballon dans l'angle des poteaux (définition du lot 63) ;
 - « la couronne » : défenseurs de champ à 8,5-10,15 m du ballon, dans n'importe quelle direction (le mur, plus les marqueurs que la loi 13 ramène sur le cercle de 9,15 m) ;
 - « alignés » : le plus grand nombre de défenseurs de champ dont la profondeur tient dans une bande de 2,0 m (le mur compris) ; « alignés hors mur » : le même nombre sans les hommes du mur ;
 - « attaquant dans la surface » : joueur de champ de l'équipe qui tire, hors le tireur, à 16,5 m ou moins de la ligne de but et |y| <= 20,16 m ; « seul » : aucun défenseur de champ à 3,0 m ou moins (définition du lot 63) ;
 - « attaquant sur le cercle du mur » : attaquant de la surface à 8,5-10,15 m du ballon ;
 - « le gardien » : profondeur (m) et y du côté du ballon (y multiplié par le signe du y du ballon : positif = côté du ballon, 1er poteau).

Modes :
  extraire J.jsonl SORTIE.json      garde, d'un journal, tout ce que le lot 63 garde, plus la disposition de chaque coup franc proche et les buts de plus de 18 m avec leur contexte ; le journal peut alors être effacé
  resume S1.json S2.json ...        le tableau d'un jeu de graines
  ecart A1.json,A2.json -- B1.json,B2.json   l'écart apparié graine par graine (B moins A), intervalle à 95 % = 1,96 écart-type / racine de n
  scene J.jsonl PAS_DEBUT PAS_FIN   (du lot 63) les lignes et les positions d'une scène
"""
import importlib.util
import json
import math
import os
import sys
from collections import Counter

ICI = os.path.dirname(os.path.abspath(__file__))
_spec = importlib.util.spec_from_file_location("lot63", os.path.join(ICI, "coups_francs_et_buts_directs_lot_63.py"))
L = importlib.util.module_from_spec(_spec)
sys.modules["lot63"] = L
_spec.loader.exec_module(L)

DISTANCE_PROCHE = 30.0
BANDE_ALIGNES = 2.0


def profondeur(x, sens):
    return L.DEMI_LONGUEUR - sens * x


def plus_grand_groupe_en_bande(profondeurs, bande):
    """Le plus grand nombre de valeurs qui tiennent dans une bande de « bande » mètres."""
    v = sorted(profondeurs)
    best = 0
    for i in range(len(v)):
        n = sum(1 for w in v[i:] if w - v[i] <= bande + 1e-9)
        best = max(best, n)
    return best


def disposition(joueurs, equipe_att, sens, bx, by, tireur):
    """La disposition d'un coup franc au pas qui précède la frappe."""
    adv = L.autre(equipe_att)
    defs = {n: (x, y, m) for (eq, n), (x, y, m) in joueurs.items() if eq == adv and n != 1}
    gk = joueurs.get((adv, 1))
    att = {n: (x, y, m) for (eq, n), (x, y, m) in joueurs.items() if eq == equipe_att and n != 1 and n != tireur}
    # le mur : mêmes bornes que le lot 63
    gx = sens * L.DEMI_LONGUEUR
    a1 = math.atan2(L.DEMI_BUT - by, gx - bx)
    a2 = math.atan2(-L.DEMI_BUT - by, gx - bx)
    lo, hi = min(a1, a2), max(a1, a2)
    mur = set()
    couronne = 0
    for n, (x, y, _) in defs.items():
        d = math.hypot(x - bx, y - by)
        a = math.atan2(y - by, x - bx)
        if 8.5 <= d <= 9.8 and lo - 0.15 <= a <= hi + 0.15:
            mur.add(n)
        if 8.5 <= d <= 10.15:
            couronne += 1
    profs = [profondeur(x, sens) for (x, y, m) in defs.values()]
    profs_hors_mur = [profondeur(x, sens) for n, (x, y, m) in defs.items() if n not in mur]
    dans = {n: v for n, v in att.items() if L.dans_la_surface(v[0], v[1], sens)}
    seuls = 0
    sur_cercle = 0
    dist_att = []
    for n, (x, y, _) in dans.items():
        proche = min([math.hypot(dx - x, dy - y) for (dx, dy, _) in defs.values()] or [999.0])
        dist_att.append(proche)
        if proche > L.SEUL:
            seuls += 1
        if 8.5 <= math.hypot(x - bx, y - by) <= 10.15:
            sur_cercle += 1
    defs_surface = [n for n, (x, y, m) in defs.items() if L.dans_la_surface(x, y, sens)]
    marqueurs = [n for n, (x, y, m) in defs.items() if m == "marquage"]
    sg = 1.0 if by >= 0 else -1.0
    r = {
        "mur": len(mur), "couronne": couronne,
        "alignes": plus_grand_groupe_en_bande(profs, BANDE_ALIGNES), "alignes_hors_mur": plus_grand_groupe_en_bande(profs_hors_mur, BANDE_ALIGNES),
        "att_surface": len(dans), "seuls": seuls, "att_sur_cercle": sur_cercle, "dist_att": dist_att,
        "def_surface": len(defs_surface), "def_surface_hors_mur": len([n for n in defs_surface if n not in mur]), "marqueurs": len(marqueurs),
        "prof_ballon": profondeur(bx, sens),
        "prof_att": sorted(round(profondeur(v[0], sens), 1) for v in dans.values()),
        "prof_def_hors_mur": sorted(round(profondeur(x, sens), 1) for n, (x, y, m) in defs.items() if n not in mur),
    }
    if gk is not None:
        r["gk_prof"] = profondeur(gk[0], sens)
        r["gk_y_cote_ballon"] = gk[1] * sg
    return r


def contexte_avant(m, pas, fenetre=60):
    """Les événements utiles qui précèdent un pas, sous forme de courtes chaînes (« passe@-12 », « remise_en_jeu:coup_franc@-30 »...)."""
    sortie = []
    for e in m.ev:
        if pas - fenetre <= e["pas"] < pas and e["genre"] not in ("phase", "possession", "anticipation", "conduite", "controle", "debut_de_periode"):
            g = e["genre"]
            if e.get("sorte"):
                g += ":" + str(e["sorte"])
            elif e.get("issue"):
                g += ":" + str(e["issue"])
            sortie.append("%s@%d" % (g, e["pas"] - pas))
    return sortie[-8:]


def extraire64(chemin):
    s = L.extraire(chemin)
    m = L.Match(chemin)
    morts = [e for e in m.ev if e["genre"] == "ballon_mort"]
    dispo = []
    for e in m.ev:
        if e["genre"] != "remise_en_jeu" or e.get("sorte") != "coup_franc":
            continue
        p = e["pas"]
        eq = e["equipe"]
        sens = m.sens(eq, p)
        bx, by = e["position"]
        d = L.distance_au_but(bx, by, sens)
        if d > 45.0:
            continue
        avant = [z for z in morts if z["pas"] <= p]
        de_faute = bool(avant) and avant[-1].get("issue") == "faute"
        r = disposition(m.joueurs(p), eq, sens, bx, by, e["joueur"])
        r.update({"pas": p, "equipe": eq, "d": d, "de_faute": de_faute, "x": bx, "y": by, "tireur": e["joueur"], "delai_pas": (p - avant[-1]["pas"]) if avant else None})
        dispo.append(r)
    s["dispo"] = dispo
    # les buts de plus de 18 m : d'où viennent-ils ?
    loin = []
    for b in s["buts"]:
        if b["origine"] != "tir":
            continue
        t = next(t for t in s["tirs"] if t["pas"] == b["tir_pas"])
        if t["d"] <= 18.0:
            continue
        ctx = contexte_avant(m, t["pas"])
        loin.append({"pas": t["pas"], "pas_but": b["pas"], "equipe": t["equipe"], "joueur": t["joueur"], "d": t["d"], "ouv": t["ouv"], "vitesse": t["vitesse"], "partie": t["partie"],
                     "remise": t["remise"], "p_estime": t["p_estime"], "seul": t["seul"], "contexte": ctx})
    s["buts_loin_detail"] = loin
    s["tirs_cf"] = [t for t in s["tirs"] if t.get("remise") == "coup_franc"]
    return s


def moy(l):
    l = [v for v in l if not (isinstance(v, float) and math.isnan(v))]
    return sum(l) / len(l) if l else float("nan")


def wilson(k, n, z=1.96):
    return L.wilson(k, n, z)


def ecrire_wilson(k, n):
    return L.ecrire_wilson(k, n)


def resume(fichiers):
    S = [json.load(open(f, encoding="utf-8")) for f in fichiers]
    nm = len(S)
    print("%d matchs (%s)" % (nm, ", ".join(s["chemin"].split("/")[-1] for s in S[:3]) + (" ..." if nm > 3 else "")))
    D = [c for s in S for c in s.get("dispo", [])]
    proches = [c for c in D if c["d"] <= DISTANCE_PROCHE]
    faute = [c for c in proches if c["de_faute"]]
    print("Coups francs à %.0f m ou moins : %.2f par match (%d), dont de faute %.2f par match (%d)" % (DISTANCE_PROCHE, len(proches) / nm, len(proches), len(faute) / nm, len(faute)))
    for lo, hi in ((0, 20), (20, 25), (25, 30.01)):
        t = [c for c in faute if lo <= c["d"] < hi]
        if not t:
            continue
        print("  de faute, %2d à %2d m (%d coups francs) : mur %.2f, couronne à 9,15 m %.2f, alignés %.2f (hors mur %.2f), attaquants dans la surface %.2f dont seuls %.2f, sur le cercle du mur %.2f, défenseurs dans la surface hors mur %.2f, marqueurs %.2f" % (
            lo, min(hi, 30), len(t), moy([c["mur"] for c in t]), moy([c["couronne"] for c in t]), moy([c["alignes"] for c in t]), moy([c["alignes_hors_mur"] for c in t]),
            moy([c["att_surface"] for c in t]), moy([c["seuls"] for c in t]), moy([c["att_sur_cercle"] for c in t]), moy([c["def_surface_hors_mur"] for c in t]), moy([c["marqueurs"] for c in t])))
    if faute:
        print("  tous, de faute à %.0f m ou moins (%d) : mur %.2f ; couronne %.2f ; alignés %.2f ; alignés 6 ou plus : %s ; au moins un attaquant seul : %s" % (
            DISTANCE_PROCHE, len(faute), moy([c["mur"] for c in faute]), moy([c["couronne"] for c in faute]), moy([c["alignes"] for c in faute]),
            ecrire_wilson(sum(1 for c in faute if c["alignes"] >= 6), len(faute)), ecrire_wilson(sum(1 for c in faute if c["seuls"] >= 1), len(faute))))
        gk = [c for c in faute if "gk_prof" in c]
        print("  gardien (de faute, %d) : profondeur moyenne %.2f m, y côté du ballon moyen %+.2f m ; à moins de 1 m de la ligne de but : %s" % (
            len(gk), moy([c["gk_prof"] for c in gk]), moy([c["gk_y_cote_ballon"] for c in gk]), ecrire_wilson(sum(1 for c in gk if c["gk_prof"] < 1.0), len(gk))))
        print("  profondeur du ballon moyenne %.1f m ; profondeur moyenne des attaquants de la surface %.1f m ; des défenseurs hors mur %.1f m" % (
            moy([c["prof_ballon"] for c in faute]), moy([v for c in faute for v in c["prof_att"]]), moy([v for c in faute for v in c["prof_def_hors_mur"]])))
    dl = [c["delai_pas"] / 10.0 for c in faute if c.get("delai_pas") is not None]
    if dl:
        dl.sort()
        print("  délai entre le ballon mort et la frappe (de faute, %.0f m ou moins, %d) : médiane %.1f s, quartiles %.1f à %.1f s ; réel (Wyscout, faute à coup franc, moins de 25 m) : médiane 63,8 s" % (
            DISTANCE_PROCHE, len(dl), dl[len(dl) // 2], dl[len(dl) // 4], dl[(3 * len(dl)) // 4]))
    tous = [c for c in D if c["d"] <= 45.0]
    print("Coups francs à 45 m ou moins (%d) : au moins un attaquant seul %s ; attaquants seuls %.2f ; alignés %.2f" % (
        len(tous), ecrire_wilson(sum(1 for c in tous if c["seuls"] >= 1), len(tous)), moy([c["seuls"] for c in tous]), moy([c["alignes"] for c in tous])))
    # tirs de coup franc
    tcf = [t for s in S for t in s["tirs_cf"]]
    buts_cf = 0
    for s in S:
        pas_buts = {b["tir_pas"] for b in s["buts"] if b["origine"] == "tir"}
        buts_cf += sum(1 for t in s["tirs_cf"] if t["pas"] in pas_buts)
    print("Tirs directs de coup franc (champ « remise » = coup_franc) : %.2f par match (%d), buts %d" % (len(tcf) / nm, len(tcf), buts_cf))
    for t in sorted(tcf, key=lambda t: t["d"])[:12]:
        print("   pas %d %s joueur %d : %.1f m, vitesse %s, issue %s" % (t["pas"], t["equipe"], t["joueur"], t["d"], t.get("vitesse"), t["issue"]))
    cpt = {k: sum(s["comptes"][k] for s in S) for k in S[0]["comptes"]}
    print("Par équipe et par match : tirs %.2f ; buts %.2f ; centres %.2f ; corners %.2f ; fautes %.2f ; coups francs %.2f" % tuple(cpt[k] / nm / 2 for k in ("tirs", "buts", "centres", "corners", "fautes", "coups_francs")))
    print("Tirs de plus de 18 m : %.2f par équipe et par match, buts %d (%s)" % (cpt["tirs_loin"] / nm / 2, cpt["buts_loin"], ecrire_wilson(cpt["buts_loin"], cpt["tirs_loin"])))
    loin = [b for s in S for b in s["buts_loin_detail"]]
    print("Les %d buts de plus de 18 m :" % len(loin))
    for s in S:
        for b in s["buts_loin_detail"]:
            print("   %s pas %d (%d:%04.1f) %s n° %d : %.1f m, ouverture %.0f degrés, vitesse %s, partie %s, remise %s, seul %s ; avant : %s" % (
                os.path.basename(s["chemin"]).split(".")[0], b["pas"], b["pas"] // 600, (b["pas"] % 600) / 10.0, b["equipe"], b["joueur"], b["d"], b["ouv"], b.get("vitesse"),
                b["partie"], b["remise"], b["seul"], ", ".join(b["contexte"][-5:])))
    # tirs de loin par type
    tl = [t for s in S for t in s["tirs"] if t["d"] > 18.0]
    print("Tirs de plus de 18 m (%d) : partie %s ; remise %s ; joueurs n° 2 et 5 : %d ; de loin seuls (aucun défenseur à 3 m) : %d" % (
        len(tl), dict(Counter(t["partie"] for t in tl)), dict(Counter(t["remise"] for t in tl)), sum(1 for t in tl if t["joueur"] in (2, 5)), sum(1 for t in tl if t["seul"])))


def ecart(argv):
    i = argv.index("--")
    A = [json.load(open(f, encoding="utf-8")) for f in argv[0].split(",")]
    B = [json.load(open(f, encoding="utf-8")) for f in argv[i + 1].split(",")]
    assert len(A) == len(B)

    def coups_francs_faute(s):
        return [c for c in s.get("dispo", []) if c["de_faute"] and c["d"] <= DISTANCE_PROCHE]

    def buts_cf(s):
        pas_buts = {b["tir_pas"] for b in s["buts"] if b["origine"] == "tir"}
        return sum(1 for t in s["tirs_cf"] if t["pas"] in pas_buts)

    mesures = {
        "mur moyen (de faute, 30 m ou moins)": lambda s: moy([c["mur"] for c in coups_francs_faute(s)]),
        "couronne à 9,15 m (de faute, 30 m ou moins)": lambda s: moy([c["couronne"] for c in coups_francs_faute(s)]),
        "défenseurs alignés (de faute, 30 m ou moins)": lambda s: moy([c["alignes"] for c in coups_francs_faute(s)]),
        "attaquants seuls dans la surface (coups francs à 45 m ou moins)": lambda s: moy([c["seuls"] for c in s.get("dispo", [])]),
        "attaquants de la surface sur le cercle du mur (de faute, 30 m ou moins)": lambda s: moy([c["att_sur_cercle"] for c in coups_francs_faute(s)]),
        "tirs directs de coup franc par match": lambda s: len(s["tirs_cf"]) / 2.0,
        "buts de tir direct de coup franc par match": lambda s: buts_cf(s) / 2.0,
        "tirs par équipe et par match": lambda s: s["comptes"]["tirs"] / 2,
        "buts": lambda s: s["comptes"]["buts"] / 2,
        "buts de plus de 18 m": lambda s: s["comptes"]["buts_loin"] / 2,
        "tirs de plus de 18 m": lambda s: s["comptes"]["tirs_loin"] / 2,
        "centres": lambda s: s["comptes"]["centres"] / 2,
        "corners": lambda s: s["comptes"]["corners"] / 2,
        "fautes": lambda s: s["comptes"]["fautes"] / 2,
        "coups francs (tous)": lambda s: s["comptes"]["coups_francs"] / 2,
        "buts sans tir": lambda s: s["comptes"]["buts_sans_tir"] / 2,
    }
    print("Écart apparié graine par graine (B moins A), intervalle à 95 %% = 1,96 écart-type / racine de %d ; * = l'intervalle exclut zéro" % len(A))
    for nom, f in mesures.items():
        a, b = [f(s) for s in A], [f(s) for s in B]
        paires = [(x, y) for x, y in zip(a, b) if not (math.isnan(x) or math.isnan(y))]
        if len(paires) < 2:
            continue
        diffs = [y - x for x, y in paires]
        mu = moy(diffs)
        sd = (sum((d - mu) ** 2 for d in diffs) / (len(diffs) - 1)) ** 0.5
        h = 1.96 * sd / len(diffs) ** 0.5
        print("  %-72s A %.3f  B %.3f  écart %+.3f [%+.3f ; %+.3f]%s" % (nom, moy([x for x, _ in paires]), moy([y for _, y in paires]), mu, mu - h, mu + h, " *" if (mu - h > 0 or mu + h < 0) else ""))


def main():
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    mode = sys.argv[1]
    if mode == "extraire":
        s = extraire64(sys.argv[2])
        with open(sys.argv[3], "w", encoding="utf-8") as f:
            json.dump(s, f)
    elif mode == "resume":
        resume(sys.argv[2:])
    elif mode == "ecart":
        ecart(sys.argv[2:])
    elif mode == "scene":
        L.scene(sys.argv[2], int(sys.argv[3]), int(sys.argv[4]))
    else:
        sys.exit(__doc__)


if __name__ == "__main__":
    main()
