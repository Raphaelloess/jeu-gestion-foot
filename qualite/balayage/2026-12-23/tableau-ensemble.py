#!/usr/bin/env python3
"""Tableau d'ensemble des sous-ensembles des lots 36 à 40 au-dessus de plus15 (seize graines), écart à chaque cible du réel.

Usage, depuis la racine du dépôt :
    python3 -I qualite/balayage/2026-12-23/tableau-ensemble.py [--apparie=r247+r248,r247] jeu/sorties/balayage/*.csv
Lit les CSV de `./simu balayage`, ne garde que les configurations qui contiennent tous les lots de plus15
(qualite/balayage/2026-12-23/candidate-plus15.txt), les nomme par les lots ajoutés (r246, r247...), et regroupe par nom.
Si un même (configuration, graine) apparaît dans deux fichiers, les empreintes doivent être égales (sinon le programme le dit).
Par équipe et par match = comptes du CSV divisés par deux. Intervalle à 95 % = 1,96 écart-type / racine du nombre de graines.
Écart = facteur multiplicatif entre la valeur du moteur et la borne la plus proche de la cible (1,00 = dans la cible) ;
pour la précision des passes, le facteur porte sur la part de passes ratées (15,3 % réel). « Dans la cible » : l'intervalle touche la cible.
Rien n'est réglé, aucun chiffre n'est visé : c'est une lecture.
"""
import csv
import math
import sys
from collections import defaultdict, OrderedDict

REP = __file__.rsplit("/", 1)[0]
BASE = set(open(REP + "/candidate-plus15.txt").read().strip().split(","))
# nom : (colonne ou calcul, borne basse, borne haute, libellé de la cible)
CIBLES = OrderedDict([
    ("tirs", (11.5, 14.0, "11,5 à 14")),
    ("buts", (1.3, 1.3, "1,3")),
    ("tirs_d1", (2.1, 2.1, "2,1 (< 11 m)")),
    ("tirs_d2", (3.9, 3.9, "3,9 (11-18 m)")),
    ("tirs_d4", (2.8, 2.8, "2,8 (25 m et +)")),
    ("centres", (17.0, 18.0, "17 à 18")),
    ("corners", (4.7, 5.4, "4,7 à 5,4")),
    ("erreur_passes", (15.3, 15.3, "15,3 % ratées (précision 84,7)")),
    ("fautes", (11.0, 13.0, "11 à 13")),
    ("jaunes", (1.6, 2.4, "1,6 à 2,4")),
    ("penaltys", (0.15, 0.15, "0,15")),
    ("tacles", (15.0, 18.0, "15 à 18")),
])


def court(nom):
    return nom.split("-")[0]


def charge(fichiers):
    lignes = defaultdict(dict)
    for f in fichiers:
        for r in csv.DictReader(open(f), delimiter=";"):
            if "configuration" not in r or "empreinte" not in r or "tirs_d1" not in r:
                break  # pas un fichier de balayage (par exemple un CSV de passes)
            ls = set(r["configuration"].split("+"))
            if not BASE <= ls:
                continue
            cle = "+".join(sorted(court(x) for x in ls - BASE)) or "plus15"
            g = int(r["graine"])
            if g in lignes[cle]:
                if lignes[cle][g]["empreinte"] != r["empreinte"]:
                    print("DIVERGENCE", cle, g, f)
            else:
                lignes[cle][g] = r
    return lignes


def valeurs(rows):
    out = {}
    def par_graine(fn):
        xs = [fn(r) for r in rows]
        m = sum(xs) / len(xs)
        sd = math.sqrt(sum((x - m) ** 2 for x in xs) / (len(xs) - 1)) if len(xs) > 1 else 0
        return m, 1.96 * sd / math.sqrt(len(xs))
    for c in ("tirs", "buts", "centres", "corners", "fautes", "jaunes", "penaltys", "tacles", "tirs_d1", "tirs_d2", "tirs_d3", "tirs_d4", "passes", "passes_recues"):
        out[c] = par_graine(lambda r, c=c: float(r[c]) / 2)
    out["erreur_passes"] = par_graine(lambda r: 100.0 * (1 - float(r["passes_recues"]) / float(r["passes"])))
    return out


def facteur(v, lo, hi):
    if lo <= v <= hi:
        return 1.0
    b = lo if v < lo else hi
    return max(v / b, b / v) if v > 0 else 99.0


def evalue(vals):
    res = OrderedDict()
    for nom, (lo, hi, _) in CIBLES.items():
        m, h = vals[nom]
        dans = (m + h >= lo) and (m - h <= hi)
        res[nom] = (m, h, facteur(m, lo, hi), dans)
    return res


def apparie(lignes, a, b):
    """Écart moyen A - B graine par graine (mêmes graines des deux côtés), intervalle à 95 %. * = l'intervalle ne contient pas zéro."""
    out = []
    for nom in ("tirs", "buts", "tirs_d1", "tirs_d2", "tirs_d4", "centres", "corners", "fautes", "jaunes", "penaltys", "tacles"):
        xs = [(float(lignes[a][g][nom]) - float(lignes[b][g][nom])) / 2 for g in sorted(lignes[a]) if g in lignes[b]]
        m = sum(xs) / len(xs)
        sd = math.sqrt(sum((x - m) ** 2 for x in xs) / (len(xs) - 1))
        h = 1.96 * sd / math.sqrt(len(xs))
        out.append("%s %+.2f [%+.2f ; %+.2f]%s" % (nom, m, m - h, m + h, " *" if (m - h > 0 or m + h < 0) else ""))
    return out


if __name__ == "__main__":
    args = sys.argv[1:]
    lignes = charge([a for a in args if a.endswith(".csv")])
    for a in args:
        if a.startswith("--apparie="):
            x, y = a.split("=")[1].split(",")
            print("Écart apparié %s moins %s (%d graines) : %s" % (x, y, len(lignes[x]), " ; ".join(apparie(lignes, x, y))))
            print()
    table = []
    for cle, rows in lignes.items():
        if len(rows) < 16:
            continue
        res = evalue(valeurs(list(rows.values())))
        hors = [n for n, v in res.items() if not v[3]]
        pires = sorted(res.items(), key=lambda kv: -kv[1][2])
        table.append((cle, len(rows), res, hors, pires))
    table.sort(key=lambda t: (len(t[3]), sum(math.log(v[2]) for v in t[2].values())))
    noms = list(CIBLES)
    print("| Configuration (lots ajoutés à plus15) | " + " | ".join(noms) + " | hors cible | somme des log(facteur) |")
    print("|---|" + "---|" * (len(noms) + 2))
    for cle, n, res, hors, pires in table:
        cel = []
        for nm in noms:
            m, h, f, d = res[nm]
            cel.append("%.2f%s" % (m, "" if d else " (x%.1f)" % f))
        print("| %s | %s | %d / %d | %.2f |" % (cle, " | ".join(cel), len(hors), len(noms), sum(math.log(v[2]) for v in res.values())))
    print()
    for cle, n, res, hors, pires in table:
        print("%s : %d graines ; trois pires : %s" % (cle, n, " ; ".join("%s x%.2f" % (k, v[2]) for k, v in pires[:3])))
