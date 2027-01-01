#!/usr/bin/env python3
"""Tableau d'ensemble n°3 : configurations au-dessus de G (= F + R276 + R277 + R282 + R283), 14 indicateurs du CSV, seize graines (1 à 16).

Usage, depuis la racine du dépôt :
    python3 -I qualite/balayage/2026-12-23/tableau-ensemble-3.py qualite/balayage/2026-12-23/*.csv
Lit les CSV de `./simu balayage --plan lots` (comptes par match pour deux équipes ; on divise par deux), reconnaît chaque configuration par l'ENSEMBLE
des lots qu'elle ajoute à G (jamais par le nom du fichier) ; deux fichiers qui donnent la même (configuration, graine) doivent avoir la même empreinte
(sinon : DIVERGENCE). Intervalle à 95 % = 1,96 écart-type / racine de 16 ; « dans la cible » = l'intervalle touche la cible ; (xN) = facteur à la borne la plus proche.
Les écarts à G sont APPARIÉS par graine ; * = l'intervalle ne contient pas zéro. Rien n'est réglé, aucun chiffre n'est visé : c'est une lecture.
"""
import csv, math, sys
from collections import defaultdict, OrderedDict

REP = __file__.rsplit("/", 1)[0] if "/" in __file__ else "."
F = open(REP + "/candidate-ensemble-2.txt").read().strip().split(",")
G4 = ["r276", "r277", "r282", "r283"]


def court(n):
    return n.split("-")[0]


GSET = set(F) | {x for x in ("r276-l-attente-ne-dure-pas", "r277-le-porteur-lance-garde-son-cap", "r282-le-receveur-lance-garde-sa-vitesse", "r283-la-reprise-part-deja-vers-l-avant")}
CIBLES = OrderedDict([
    ("tirs", (11.5, 14.0)), ("buts", (1.3, 1.3)), ("tirs_d1", (2.1, 2.1)), ("tirs_d2", (3.9, 3.9)), ("tirs_d4", (2.8, 2.8)),
    ("centres", (17.0, 18.0)), ("corners", (4.7, 5.4)), ("erreur_passes", (15.3, 15.3)), ("fautes", (11.0, 13.0)),
    ("jaunes", (1.6, 2.4)), ("penaltys", (0.15, 0.15)), ("tacles", (15.0, 18.0)), ("dribbles", (13.7, 13.7)), ("passes", (409.0, 409.0)),
])
# nom : lots ajoutés à G
CONFIGS = OrderedDict([
    ("G  (F + lots 53 et 56)", ()),
    ("K1 G + R249 R250 (lecture de la course)", ("r249", "r250")),
    ("K2 G + R249 R250 R252", ("r249", "r250", "r252")),
    ("K3 G + R249 R250 R251 R252 (lots 39 et 40)", ("r249", "r250", "r251", "r252")),
    ("K4 K2 + R246 (défenseur qui rate)", ("r246", "r249", "r250", "r252")),
    ("K5 G + R274 R275 (lot 52)", ("r274", "r275")),
    ("K6 G + R284 R285 (lot 57)", ("r284", "r285")),
    ("K7 G + R286 R287 (lot 58)", ("r286", "r287")),
    ("K8 G + R287 seule", ("r287",)),
    ("K9 G + R288 R289 (lot 59)", ("r288", "r289")),
    ("K10 K2 + R288", ("r249", "r250", "r252", "r288")),
    ("K11 K2 + R286 R287", ("r249", "r250", "r252", "r286", "r287")),
    ("K12 K11 + R284 R285", ("r249", "r250", "r252", "r284", "r285", "r286", "r287")),
    ("K13 K12 + R274 R275", ("r249", "r250", "r252", "r274", "r275", "r284", "r285", "r286", "r287")),
    ("K14 G + R286 R287 R288 (corner, finition, pari)", ("r286", "r287", "r288")),
    ("(ref) G + R284", ("r284",)), ("(ref) G + R285", ("r285",)), ("(ref) G + R288", ("r288",)), ("(ref) G + R289", ("r289",)),
])


def visuel(lots):
    """Défauts de Raphaël dont la règle est allumée (présence seulement ; l'effet se lit dans les journaux)."""
    l = set(lots)
    return OrderedDict([
        ("immobilité du porteur (R260 + lot 53/56 : dans G)", True),
        ("pressing à la perte (R258 : dans G)", True),
        ("dégagement malgré un libre (R261 : dans G)", True),
        ("dribbles (R271 : dans G)", True),
        ("corner contrôlé (R286)", "r286" in l),
        ("perte d'une passe risquée en contre-attaque (R249+R252, R251, R288 ou R289)", ("r249" in l and "r252" in l) or "r251" in l or "r288" in l or "r289" in l),
    ])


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
            if not GSET <= ls:
                continue
            k = frozenset(court(x) for x in ls - GSET)
            g = int(r["graine"])
            if g in L[k] and L[k][g]["empreinte"] != r["empreinte"]:
                print("DIVERGENCE", sorted(k), g, f)
            L[k].setdefault(g, r)
    return L


def stat(xs):
    m = sum(xs) / len(xs)
    sd = math.sqrt(sum((x - m) ** 2 for x in xs) / (len(xs) - 1)) if len(xs) > 1 else 0.0
    return m, 1.96 * sd / math.sqrt(len(xs))


COLS = ("tirs", "buts", "tirs_d1", "tirs_d2", "tirs_d4", "centres", "corners", "fautes", "jaunes", "penaltys", "tacles", "dribbles", "passes", "degagements", "tirs_cadres", "tirs_d3")


def serie(rows, c):
    return {g: float(r[c]) / 2 for g, r in rows.items()}


def serie_err(rows):
    return {g: 100 * (1 - float(r["passes_recues"]) / float(r["passes"])) for g, r in rows.items()}


def valeurs(rows):
    o = {c: stat(list(serie(rows, c).values())) for c in COLS}
    o["erreur_passes"] = stat(list(serie_err(rows).values()))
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


def apparie(a, b):
    gs = sorted(set(a) & set(b))
    d = [a[g] - b[g] for g in gs]
    return stat(d)


if __name__ == "__main__":
    L = charge([a for a in sys.argv[1:] if a.endswith(".csv")])
    noms = list(CIBLES)
    print("| Configuration | " + " | ".join(noms) + " | hors cible /14 | dont >= x1,5 | visuel /6 |")
    print("|---|" + "---|" * (len(noms) + 3))
    detail = []
    rg = L.get(frozenset())
    for nom, lots in CONFIGS.items():
        rows = L.get(frozenset(lots))
        if not rows or len(rows) < 16:
            print("| %s | (non mesurée : %d graines) |" % (nom, len(rows) if rows else 0))
            continue
        o = valeurs(rows)
        res = evalue(o)
        hors = [n for n, v in res.items() if not v[3]]
        gros = [n for n, v in res.items() if not v[3] and v[2] >= 1.5]
        vis = sum(1 for v in visuel(lots).values() if v)
        cel = ["%.2f%s" % (res[n][0], "" if res[n][3] else " (x%.1f)" % res[n][2]) for n in noms]
        print("| %s | %s | %d | %d | %d |" % (nom, " | ".join(cel), len(hors), len(gros), vis))
        pires = sorted(res.items(), key=lambda kv: -kv[1][2])
        meil = sorted(res.items(), key=lambda kv: (kv[1][2], abs(math.log(kv[1][0] / (sum(CIBLES[kv[0]]) / 2)))))
        detail.append((nom, lots, hors, pires[:3], meil[:3], o, rows))
    print()
    for nom, lots, hors, pires, meil, o, rows in detail:
        print("%s\n   hors cible : %s\n   pires : %s\n   meilleurs : %s" % (
            nom, ", ".join(hors) or "aucun", " ; ".join("%s x%.2f (%.2f)" % (k, v[2], v[0]) for k, v in pires), " ; ".join("%s %.2f" % (k, v[0]) for k, v in meil)))
        vv = visuel(lots)
        print("   visuel : " + " ; ".join("%s %s" % (k, "OUI" if v else "non") for k, v in vv.items()))
        if rg and lots:
            d = []
            for c in ("tirs", "buts", "tirs_d2", "centres", "corners", "passes", "dribbles", "tacles", "fautes", "penaltys"):
                m, h = apparie(serie(rows, c), serie(rg, c))
                d.append("%s %+.2f%s" % (c, m, "*" if abs(m) > h else ""))
            m, h = apparie(serie_err(rows), serie_err(rg))
            d.append("passes_non_reçues(pts) %+.2f%s" % (m, "*" if abs(m) > h else ""))
            print("   écart apparié à G : " + " ; ".join(d))
