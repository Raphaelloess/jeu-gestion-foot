#!/usr/bin/env python3
"""Lot 46 : les passes du moteur, une ligne par configuration, lues dans des journaux (aucune cible).

Usage, depuis la racine du dépôt (chaque dossier contient les match-N.journal.jsonl d'une même configuration) :
    python3 -I specs/moteur-de-match/calculs/resume_des_journaux_lot_46.py NOM=dossier [NOM=dossier ...]

Par configuration, par équipe et par match : passes hors centres (remise « non » ; les centres sont une autre ligne), précision (issue « recue » ; Wilson 95 %), précision par direction
et par tiers de départ (définitions de precision_des_passes_moteur.py : gain de plus de 10 m = avant, de moins de -10 m = arrière ; tiers vu de l'équipe qui passe), part des passes
interceptées, contrées, sorties, et part des passes « ratées sans interception » (toute issue autre que « recue » et « interceptee », contrées comprises : la définition du lot 36), passes
réussies dont le départ et l'arrivée sont à moins de 25 m du centre du but (passes et centres, comme passes_dans_la_zone_lot_38.py), séries de 3 passes réussies ou plus dans cette zone (comme
series_dans_la_zone_lot_38.py : une passe d'une autre sorte, un tir ou une passe ratée l'arrête), et tirs, buts, centres (ligne « centre »), corners (remise_en_jeu « corner »), fautes du journal.
"""
import glob
import json
import math
import os
import sys
from collections import OrderedDict, defaultdict

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import precision_des_passes_moteur as pm  # noqa: E402


def zone(x, y, s):
    return math.hypot(x - s * 52.5, y) < 25.0


def lire(chemin):
    """Les mesures d'un journal : un dictionnaire de comptes."""
    c = defaultdict(float)
    sens = []
    evs = []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if not ligne.startswith('{"type":"evenement"'):
                continue
            e = json.loads(ligne)
            g = e["genre"]
            if g == "debut_de_periode":
                sens.append((e["pas"], e["sens"]))
            elif g in ("passe", "centre", "tir"):
                evs.append(e)
            elif g == "but":
                c["buts"] += 1
            elif g == "faute":
                c["fautes"] += 1
            elif g == "remise_en_jeu" and e.get("sorte") == "corner":
                c["corners"] += 1

    def sens_de(e):
        s = sens[0][1][e["equipe"]]
        for p, d in sens:
            if p <= e["pas"]:
                s = d[e["equipe"]]
        return float(s)

    courant, equipe = 0, None
    longueurs = []
    for e in evs:
        g = e["genre"]
        if g == "tir":
            c["tirs"] += 1
        elif g == "centre":
            c["centres"] += 1
        if g == "passe" and e.get("remise") == "non" and e.get("point_vise"):
            s = sens_de(e)
            x0, y0 = e["position"]
            x1, y1 = e["point_vise"]
            gain = (x1 - x0) * s
            d = pm.direction(gain)
            t = pm.tiers(x0 * s)
            ok = e["issue"] == "recue"
            c["passes"] += 1
            c["recues"] += ok
            c["interceptees"] += e["issue"] == "interceptee"
            c["contrees"] += e["issue"] == "contree"
            c["sorties"] += e["issue"] == "sortie"
            c["sans_interception"] += e["issue"] not in ("recue", "interceptee")
            c["lobees"] += e["trajectoire"] == "lobee"
            for cle in (("dir", d), ("tiers", t), ("tiers_dir", t, d)):
                c[("n",) + cle] += 1
                c[("ok",) + cle] += ok
        zone_ok = False
        if g != "tir" and e.get("remise", "non") == "non" and e.get("point_vise"):
            s = sens_de(e)
            if zone(e["position"][0], e["position"][1], s) and zone(e["point_vise"][0], e["point_vise"][1], s):
                c["zone_tentees"] += 1
                if e["issue"] == "recue":
                    c["zone_reussies"] += 1
                    zone_ok = True
        if g == "tir" or e.get("remise", "non") == "non":
            if zone_ok and (equipe is None or equipe == e["equipe"]):
                courant += 1
                equipe = e["equipe"]
            else:
                if courant:
                    longueurs.append(courant)
                courant, equipe = (1, e["equipe"]) if zone_ok else (0, None)
    if courant:
        longueurs.append(courant)
    c["series3"] = sum(1 for v in longueurs if v >= 3)
    return c


def pct(k, n):
    return 100.0 * k / n if n else 0.0


def main(specs):
    for spec in specs:
        nom, dossier = spec.split("=", 1)
        chemins = sorted(glob.glob(f"{dossier}/match-*.journal.jsonl"), key=lambda p: int(p.rsplit("-", 1)[1].split(".")[0]))
        tot = defaultdict(float)
        for chemin in chemins:
            for k, v in lire(chemin).items():
                tot[k] += v
        em = 2.0 * len(chemins)
        n, ok = tot["passes"], tot["recues"]
        lo, hi = pm.wilson(int(ok), int(n))
        print(f"== {nom} : {len(chemins)} matchs (graines {', '.join(p.rsplit('-', 1)[1].split('.')[0] for p in chemins)})")
        print(f"   passes hors centres par équipe et par match : {n / em:.1f} ; lobées {pct(tot['lobees'], n):.1f} % ; précision {pct(ok, n):.1f} % [{lo:.1f} ; {hi:.1f}]")
        print(f"   interceptées {pct(tot['interceptees'], n):.1f} % ; contrées {pct(tot['contrees'], n):.1f} % ; sorties {pct(tot['sorties'], n):.1f} % ; ratées sans interception (contrées, sorties et autres, hors interceptées) {pct(tot['sans_interception'], n):.1f} %")
        dirs = " ; ".join(f"{d} {pct(tot[('ok', 'dir', d)], tot[('n', 'dir', d)]):.1f} % ({int(tot[('n', 'dir', d)])})" for d in ("avant", "latérale", "arrière"))
        print(f"   précision par direction : {dirs}")
        ts = " ; ".join(f"{t} {pct(tot[('ok', 'tiers', t)], tot[('n', 'tiers', t)]):.1f} % ({int(tot[('n', 'tiers', t)])})" for t in ("1 défensif", "2 médian", "3 offensif"))
        print(f"   précision par tiers : {ts}")
        td = " ; ".join(f"{t[:1]}/{d} {pct(tot[('ok', 'tiers_dir', t, d)], tot[('n', 'tiers_dir', t, d)]):.1f} %" for t in ("1 défensif", "2 médian", "3 offensif") for d in ("arrière", "avant", "latérale"))
        print(f"   tiers x direction : {td}")
        print(f"   passes et centres réussis à moins de 25 m du but (départ et arrivée) par équipe et par match : {tot['zone_reussies'] / em:.2f} sur {tot['zone_tentees'] / em:.2f} tentés ; séries de 3 passes ou plus : {tot['series3'] / em:.2f}")
        print(f"   tirs {tot['tirs'] / em:.2f} ; buts {tot['buts'] / em:.2f} ; centres {tot['centres'] / em:.2f} ; corners {tot['corners'] / em:.2f} ; fautes {tot['fautes'] / em:.2f}")


if __name__ == "__main__":
    if len(sys.argv) < 2:
        print(__doc__)
        sys.exit(1)
    main(sys.argv[1:])
