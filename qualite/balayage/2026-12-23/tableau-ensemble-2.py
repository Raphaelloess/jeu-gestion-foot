#!/usr/bin/env python3
"""Tableau d'ensemble n°2 : 16 configurations au-dessus de plus15, 14 indicateurs du CSV, seize graines (1 à 16).

Usage, depuis la racine du dépôt :
    python3 -I qualite/balayage/2026-12-23/tableau-ensemble-2.py qualite/balayage/2026-12-23/*.csv
Lit les CSV de `./simu balayage` (colonnes des comptes par match, deux équipes ; on divise par deux), reconnaît chaque configuration par l'ENSEMBLE
des lots qu'elle ajoute à plus15 (candidate-plus15.txt), jamais par le nom du fichier ; deux fichiers qui donnent la même (configuration, graine)
doivent avoir la même empreinte (sinon : DIVERGENCE). Intervalle à 95 % = 1,96 écart-type / racine du nombre de graines ; « dans la cible » = l'intervalle touche la cible.
Écart = facteur multiplicatif à la borne la plus proche de la cible. Précision : le facteur porte sur la part de passes ratées (15,3 % réel).
Aucune moyenne ne masque rien : la sortie donne le compte hors cible, le compte des écarts d'au moins x1,5, et les trois meilleurs et trois pires.
Rien n'est réglé, aucun chiffre n'est visé : c'est une lecture.
"""
import csv, math, sys
from collections import defaultdict, OrderedDict

REP = __file__.rsplit("/", 1)[0] if "/" in __file__ else "."
BASE = set(open(REP + "/candidate-plus15.txt").read().strip().split(","))
CIBLES = OrderedDict([
    ("tirs", (11.5, 14.0)), ("buts", (1.3, 1.3)), ("tirs_d1", (2.1, 2.1)), ("tirs_d2", (3.9, 3.9)), ("tirs_d4", (2.8, 2.8)),
    ("centres", (17.0, 18.0)), ("corners", (4.7, 5.4)), ("erreur_passes", (15.3, 15.3)), ("fautes", (11.0, 13.0)),
    ("jaunes", (1.6, 2.4)), ("penaltys", (0.15, 0.15)), ("tacles", (15.0, 18.0)), ("dribbles", (13.7, 13.7)), ("passes", (409.0, 409.0)),
])
V = ("r253", "r254", "r258", "r260", "r261", "r263", "r271")
# nom : (lots ajoutés à plus15, défauts de Raphaël corrigés = clés, libellé)
CONFIGS = OrderedDict([
    ("A  ensemble n°1 (R247+R248)", ("r247", "r248")),
    ("B  visuel léger sans R246 (A+R258,R260,R261,R271)", ("r247", "r248", "r258", "r260", "r261", "r271")),
    ("C  visuel complet sans R246 (A+R253,R254,R258,R260,R261,R263,R271)", ("r247", "r248") + V),
    ("D  C + défense (R256,R257)", ("r247", "r248") + V + ("r256", "r257")),
    ("E  C + jeu de passes (R266,R267,R270)", ("r247", "r248") + V + ("r266", "r267", "r270")),
    ("F  C sans R248", ("r247",) + V),
    ("G  R246+R252 + R258,R260,R261", ("r246", "r247", "r248", "r252", "r258", "r260", "r261")),
    ("H  G + R271", ("r246", "r247", "r248", "r252", "r258", "r260", "r261", "r271")),
    ("I  R246+R252 + visuel complet", ("r246", "r247", "r248", "r252") + V),
    ("J  I + appels (R255)", ("r246", "r247", "r248", "r252") + V + ("r255",)),
    ("K  I + défense (R256,R257)", ("r246", "r247", "r248", "r252") + V + ("r256", "r257")),
    ("L  I + jeu de passes (R266,R267,R270)", ("r246", "r247", "r248", "r252") + V + ("r266", "r267", "r270")),
    ("M  I + cas 1 à 3 (R249,R250,R251)", ("r246", "r247", "r248", "r252") + V + ("r249", "r250", "r251")),
    ("N  tout (M + R255,R256,R257,R266,R267,R270)", ("r246", "r247", "r248", "r252") + V + ("r249", "r250", "r251", "r255", "r256", "r257", "r266", "r267", "r270")),
    ("O  F sans R254 (R247+R253,R258,R260,R261,R263,R271)", ("r247", "r253", "r258", "r260", "r261", "r263", "r271")),
    ("P  F + appels (R255)", ("r247",) + V + ("r255",)),
])
# défauts de Raphaël : noyau (consigne) puis étendu
NOYAU = OrderedDict([("immobilité du porteur", "r260"), ("pressing à la perte", "r258"), ("dégagement malgré un libre", "r261"), ("dribbles (4,7 pour 13,7)", "r271")])
ETENDU = OrderedDict([("défenseur qui rate sa touche (interceptées)", ("r246",)), ("cas 3 : passe coupée par l'élan", ("r246", "r249")),
                      ("cas 1-2 : passe millimétrée rare", ("r251",)), ("centre estimé comme un centre", ("r253",)),
                      ("défenseurs dans la surface sur un centre", ("r256",)), ("porteur pressé : 2e défenseur qui tacle", ("r263",))])


def court(n):
    return n.split("-")[0]


def charge(fichiers):
    L = defaultdict(dict)
    for f in fichiers:
        try:
            rows = list(csv.DictReader(open(f), delimiter=";"))
        except Exception:
            continue
        for r in rows:
            if "configuration" not in r or "empreinte" not in r or "tirs_d1" not in r:
                break
            ls = set(r["configuration"].split("+"))
            if not BASE <= ls:
                continue
            k = frozenset(court(x) for x in ls - BASE)
            g = int(r["graine"])
            if g in L[k] and L[k][g]["empreinte"] != r["empreinte"]:
                print("DIVERGENCE", sorted(k), g, f)
            L[k].setdefault(g, r)
    return L


def stat(xs):
    m = sum(xs) / len(xs)
    sd = math.sqrt(sum((x - m) ** 2 for x in xs) / (len(xs) - 1)) if len(xs) > 1 else 0.0
    return m, 1.96 * sd / math.sqrt(len(xs))


def valeurs(rows):
    o = {c: stat([float(r[c]) / 2 for r in rows]) for c in ("tirs", "buts", "tirs_d1", "tirs_d2", "tirs_d4", "centres", "corners", "fautes", "jaunes", "penaltys", "tacles", "dribbles", "passes", "degagements")}
    o["erreur_passes"] = stat([100 * (1 - float(r["passes_recues"]) / float(r["passes"])) for r in rows])
    return o


def facteur(v, lo, hi):
    if lo <= v <= hi:
        return 1.0
    b = lo if v < lo else hi
    return max(v / b, b / v) if v > 0 else 99.0


def evalue(o):
    res = OrderedDict()
    for n, (lo, hi) in CIBLES.items():
        m, h = o[n]
        res[n] = (m, h, facteur(m, lo, hi), m + h >= lo and m - h <= hi)
    return res


if __name__ == "__main__":
    L = charge([a for a in sys.argv[1:] if a.endswith(".csv")])
    noms = list(CIBLES)
    print("| Configuration | " + " | ".join(noms) + " | hors cible /14 | dont >= x1,5 | visuel noyau /4 | visuel étendu /6 |")
    print("|---|" + "---|" * (len(noms) + 4))
    detail = []
    for nom, lots in CONFIGS.items():
        rows = L.get(frozenset(lots))
        if not rows or len(rows) < 16:
            print("| %s | (non mesurée : %d graines) |" % (nom, len(rows) if rows else 0))
            continue
        o = valeurs(list(rows.values()))
        res = evalue(o)
        hors = [n for n, v in res.items() if not v[3]]
        gros = [n for n, v in res.items() if not v[3] and v[2] >= 1.5]
        nov = sum(1 for r in NOYAU.values() if r in lots)
        etd = sum(1 for k in ETENDU.values() if all(x in lots for x in k))
        cel = ["%.2f%s" % (res[n][0], "" if res[n][3] else " (x%.1f)" % res[n][2]) for n in noms]
        print("| %s | %s | %d | %d | %d | %d |" % (nom, " | ".join(cel), len(hors), len(gros), nov, etd))
        pires = sorted(res.items(), key=lambda kv: -kv[1][2])
        meil = sorted([kv for kv in res.items()], key=lambda kv: (kv[1][2], abs(math.log(kv[1][0] / (sum(CIBLES[kv[0]]) / 2)))))
        detail.append((nom, hors, pires[:3], meil[:3], o))
    print()
    for nom, hors, pires, meil, o in detail:
        print("%s\n   pires : %s\n   meilleurs : %s\n   dégagements %.2f par équipe et par match" % (
            nom, " ; ".join("%s x%.2f (%.2f)" % (k, v[2], v[0]) for k, v in pires), " ; ".join("%s %.2f" % (k, v[0]) for k, v in meil), o["degagements"][0]))
