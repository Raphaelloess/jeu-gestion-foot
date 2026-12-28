#!/usr/bin/env python3
"""Lot 46 : la précision des passes du moteur, zone par zone, à côté du réel (aucune cible : une lecture).

Usage, depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/comparaison_lot_46.py qualite/balayage/2026-12-23/lot-46-passes-1-4.csv qualite/balayage/2026-12-23/lot-46-reel-wyscout.txt [config ...]

Le premier fichier est celui de mesure_lot_46.py extraire (une ligne par passe du moteur) ; le second la sortie de reel_wyscout_lot_46.py (les lignes « bande / trajectoire : x % (k/n) »).
Pour chaque configuration : la part de passes reçues (issue « recue »), avec son intervalle de Wilson à 95 %, par bande de longueur et par trajectoire (sol ou lobée), puis pour les passes dont le
point visé est à moins de 25 m du centre du but, puis par direction et trajectoire ; à côté, la précision réelle de la même case. Une case du moteur dont l'intervalle contient la valeur réelle
est marquée « = », une case dont l'intervalle est au-dessus « + », en dessous « - ». Moins de 30 passes dans une case du moteur : « (peu) », la marque n'est pas donnée.
"""
import csv
import re
import sys
from collections import defaultdict

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402

BANDES = ["00 à 10 m", "10 à 15 m", "15 à 20 m", "20 à 30 m", "30 à 40 m", "40 m et plus"]


def reel(chemin):
    """Lit les lignes « titre : » puis « clé : x % (k/n) [lo ; hi] » du fichier réel : {(titre, clé): x}."""
    out = {}
    titre = None
    for ligne in open(chemin, encoding="utf-8"):
        if not ligne.startswith(" ") and ligne.rstrip().endswith(":") and not ligne.startswith("###"):
            titre = ligne.rstrip()[:-1].strip()
        m = re.match(r"^  (.+?) : ([0-9.]+) % \((\d+)/(\d+)\)", ligne)
        if m and titre:
            out[(titre, m.group(1))] = float(m.group(2))
    return out


def marque(k, n, valeur):
    if n < 30:
        return "(peu)"
    lo, hi = pm.wilson(k, n)
    return "=" if lo <= valeur <= hi else ("+" if lo > valeur else "-")


def case(k, n, valeur):
    if n == 0:
        return f"- (réel {valeur:.1f} %)"
    return f"{100 * k / n:.1f} % ({n}) {marque(k, n, valeur)} réel {valeur:.1f} %"


def main(chemin_passes, chemin_reel, noms):
    r = reel(chemin_reel)
    par = defaultdict(list)
    with open(chemin_passes, encoding="utf-8") as f:
        for ligne in csv.DictReader(f):
            par[ligne["config"]].append(ligne)
    for nom in (noms or list(par)):
        lignes = par[nom]
        print(f"\n===== {nom} : {len(lignes)} passes du jeu (hors centres)")

        def compter(filtre):
            sel = [x for x in lignes if filtre(x)]
            return sum(1 for x in sel if x["issue"] == "recue"), len(sel)

        def bande(x):
            d = float(x["dist"])
            for lo, hi, nom_b in ((0, 10, BANDES[0]), (10, 15, BANDES[1]), (15, 20, BANDES[2]), (20, 30, BANDES[3]), (30, 40, BANDES[4]), (40, 999, BANDES[5])):
                if lo <= d < hi:
                    return nom_b

        traj_reel = {"sol": "sol", "lobee": "haute"}
        print("Par longueur et trajectoire (part reçue ; nombre de passes ; « = » : le réel est dans l'intervalle de Wilson 95 % du moteur, « + » : le moteur est au-dessus du réel, « - » : au-dessous)")
        for t in ("sol", "lobee"):
            for b in BANDES:
                k, n = compter(lambda x, t=t, b=b: x["traj"] == t and bande(x) == b)
                print(f"  {b} / {t} : {case(k, n, r[('bandes du moteur x trajectoire', f'{b} / {traj_reel[t]}')])}")
            k, n = compter(lambda x, t=t: x["traj"] == t)
            print(f"  toutes longueurs / {t} : {case(k, n, r[('trajectoire', traj_reel[t])])}")
        k, n = compter(lambda x: True)
        print(f"  tout : {case(k, n, r[('tout', 'toutes')])}")
        print("Passes dont le point visé est à moins de 25 m du centre du but")
        for t in ("sol", "lobee"):
            for b in BANDES:
                k, n = compter(lambda x, t=t, b=b: x["traj"] == t and bande(x) == b and float(x["d_but"]) < 25.0)
                cle = ("bandes du moteur, arrivée à moins de 25 m du but", f"{b} / {traj_reel[t]}")
                print(f"  {b} / {t} : {case(k, n, r[cle])}")
            k, n = compter(lambda x, t=t: x["traj"] == t and float(x["d_but"]) < 25.0)
            print(f"  toutes longueurs / {t} : {case(k, n, r[('arrivée à moins de 25 m du but', traj_reel[t])])}")
        print("Par direction et trajectoire")
        for d in ("arrière", "latérale", "avant"):
            for t in ("sol", "lobee"):
                k, n = compter(lambda x, d=d, t=t: x["direction"] == d and x["traj"] == t)
                cle = ("direction x trajectoire", f"{d} / {traj_reel[t]}")
                print(f"  {d} / {t} : {case(k, n, r[cle])}")


if __name__ == "__main__":
    if len(sys.argv) < 3:
        print(__doc__)
        sys.exit(1)
    main(sys.argv[1], sys.argv[2], sys.argv[3:])
