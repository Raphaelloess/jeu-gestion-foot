#!/usr/bin/env python3
"""Lot 37 : quand un tir de 25 m ou plus part, le porteur a-t-il un partenaire libre devant lui ? (mesure sur journaux, aucune cible)

Usage : python3 -I specs/moteur-de-match/calculs/tirs_de_loin_options_lot_37.py sortie.csv journal1.jsonl [journal2.jsonl ...]

Pour chaque tir pris à 25 m ou plus du centre du but (hors penalty, état du pas d'avant la frappe), on compte les partenaires de champ
« devant » : plus avancés que le tireur d'au moins 5 m vers le but attaqué, dont l'adversaire de champ le plus proche est à 4 m ou plus
(le rayon de pression du moteur, `pression.rayon`), et la ligne tireur-partenaire sans adversaire à moins de 2 m. C'est le
« partenaire libre devant » ; la lecture du porteur (note, sûreté de la passe) n'est pas rejouée : c'est une géométrie, pas sa décision.
Le champ « repli » est celui du journal : « oui » = tir de R230 (le porteur libre qui tente sa chance), « non » = tir choisi par la note.
"""
import csv
import math
import sys

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import tirs_en_trop_lot_37 as t37  # noqa: E402


def main(sortie, chemins):
    lignes = []
    for chemin in chemins:
        m = t37.Match(chemin)
        nom = chemin.rsplit("/", 1)[-1]
        for e in m.evenements:
            if e["genre"] != "tir":
                continue
            P, equipe = e["pas"], e["equipe"]
            sens = m.sens_de(equipe, P)
            x, y = e["position"]
            but = (sens * t37.DEMI_LONGUEUR, 0.0)
            d = math.hypot(x - but[0], y)
            if d < 25.0:
                continue
            tr = max(P - 1, 0)
            adv = m.adversaires(tr, equipe)
            mien = m.coequipiers(tr, equipe)
            libres = 0
            for numero in range(2, 12):
                if numero == e["joueur"]:
                    continue
                q = mien[numero - 1]
                if (q[0] - x) * sens < 5.0:
                    continue
                if min(math.hypot(a[0] - q[0], a[1] - q[1]) for a in adv) < 4.0:
                    continue
                if min(t37.dist_point_segment(a, (x, y), (q[0], q[1])) for a in adv) < 2.0:
                    continue
                libres += 1
            lignes.append({"journal": nom, "pas": P, "equipe": equipe, "joueur": e["joueur"], "dist": round(d, 1), "repli": e.get("repli", ""),
                           "issue": e["issue"], "partenaires_libres_devant": libres,
                           "adversaire_le_plus_proche": round(min(math.hypot(a[0] - x, a[1] - y) for a in adv), 2)})
    with open(sortie, "w", newline="", encoding="utf-8") as f:
        w = csv.DictWriter(f, fieldnames=list(lignes[0].keys()))
        w.writeheader()
        w.writerows(lignes)
    for repli in ("oui", "non"):
        sel = [l for l in lignes if l["repli"] == repli]
        if sel:
            avec = sum(1 for l in sel if l["partenaires_libres_devant"] > 0)
            print(f"repli = {repli} : {len(sel)} tirs à 25 m ou plus ; au moins un partenaire libre devant : {avec} ({100 * avec / len(sel):.0f} %)")


if len(sys.argv) >= 3:
    main(sys.argv[1], sys.argv[2:])
else:
    print(__doc__)
