#!/usr/bin/env python3
"""Lot 64 : ce que choisit le tireur d'un coup franc de faute à 30 m ou moins (notes du porteur, `./simu match --notes-du-porteur`) : l'option retenue, la meilleure note de chaque option, la place du partenaire visé
par rapport au ballon et au cercle de 9,15 m. Rien ici ne touche au moteur.

Usage : python3 -I specs/moteur-de-match/calculs/choix_du_tireur_coup_franc_lot_64.py DOSSIER_DES_MATCHS GRAINE1 GRAINE2 ... (DOSSIER_DES_MATCHS contient match-N.journal.jsonl et match-N.decisions.jsonl)

Définitions : coup franc de faute = ligne « remise_en_jeu » de sorte « coup_franc » dont la ligne « ballon_mort » qui précède a pour issue « faute » ; proche = ballon à 30 m ou moins du centre du but ; la décision lue est la dernière du
tireur dans les 3 pas qui précèdent la remise et les 2 qui la suivent ; « profondeur » = distance à la ligne de but visée ; « devant le mur » = le point visé est à moins de 9,15 m du ballon.
"""
import json
import math
import sys
from collections import Counter


def main():
    dossier = sys.argv[1]
    graines = [int(g) for g in sys.argv[2:]]
    choix = Counter()
    lignes = []
    meilleures = {}
    devant = 0
    total = 0
    chance_tir = {}
    for g in graines:
        ev = [json.loads(l) for l in open("%s/match-%d.journal.jsonl" % (dossier, g), encoding="utf-8") if l.startswith('{"type":"evenement"')]
        dec = [json.loads(l) for l in open("%s/match-%d.decisions.jsonl" % (dossier, g), encoding="utf-8")][1:]
        periodes = [(e["pas"], e["sens"]) for e in ev if e["genre"] == "debut_de_periode"]
        morts = [e for e in ev if e["genre"] == "ballon_mort"]
        idx = {}
        for x in dec:
            if x.get("genre") == "decision":
                idx.setdefault((x["equipe"], x["numero"]), []).append(x)
        for e in ev:
            if e["genre"] != "remise_en_jeu" or e.get("sorte") != "coup_franc":
                continue
            p = e["pas"]
            bx, by = e["position"]
            sens = [s for q, s in periodes if q <= p][-1][e["equipe"]]
            d = math.hypot(52.5 * sens - bx, by)
            avant = [z for z in morts if z["pas"] <= p]
            if not avant or avant[-1].get("issue") != "faute" or d > 30.0:
                continue
            c = [x for x in idx.get((e["equipe"], e["joueur"]), []) if p - 3 <= x["pas"] <= p + 2]
            if not c:
                continue
            x = c[-1]
            total += 1
            choix[x["choix"]] += 1
            best = {}
            for o in x["options"]:
                k = o["option"]
                if k not in best or o["note"] > best[k]["note"]:
                    best[k] = o
            for k, o in best.items():
                meilleures.setdefault(k, []).append(o["note"])
            if "tir" in best:
                bande = "moins de 20 m" if d < 20.0 else ("20 a 25 m" if d < 25.0 else "25 a 30 m")
                chance_tir.setdefault(bande, []).append(best["tir"]["p"])
            ch = [o for o in x["options"] if o["option"] == x["choix"] and o.get("cible") == x.get("choix_cible")]
            if ch and ch[0].get("point"):
                px, py = ch[0]["point"]
                dist_ballon = math.hypot(px - bx, py - by)
                if dist_ballon < 9.15:
                    devant += 1
                lignes.append("  graine %d pas %d (%d:%04.1f) %s n° %d, %.1f m du but : %s vers n° %s, point à %.1f m du ballon, profondeur %.1f m, réussite %.2f, note %.3f ; meilleures notes %s" % (
                    g, p, p // 600, (p % 600) / 10.0, e["equipe"], e["joueur"], d, x["choix"], x.get("choix_cible"), dist_ballon, 52.5 - sens * px, ch[0]["p"], ch[0]["note"],
                    {k: round(max(v["note"] for v in x["options"] if v["option"] == k), 3) for k in best}))
    print("Coups francs de faute à 30 m ou moins avec une décision lue : %d (graines %s)" % (total, ", ".join(str(g) for g in graines)))
    print("Option retenue : %s" % dict(choix))
    for k, v in sorted(meilleures.items()):
        print("  meilleure note « %s » : %d décisions, moyenne %.3f" % (k, len(v), sum(v) / len(v)))
    for bande in ("moins de 20 m", "20 a 25 m", "25 a 30 m"):
        v = chance_tir.get(bande, [])
        if v:
            print("  chance estimée du tir direct (« p » de l'option tir) à %s : %d coups francs, moyenne %.3f, médiane %.3f, au moins 0,05 dans %d cas ; réel Wyscout : 12,5 %% de buts par tir direct à moins de 20 m, 7,8 %% de 20 à 25 m, 6,8 %% de 25 à 30 m (lot-64-reel-wyscout.txt)" % (bande, len(v), sum(v) / len(v), sorted(v)[len(v) // 2], sum(1 for x in v if x >= 0.05)))
    print("Partenaire visé à moins de 9,15 m du ballon (entre le ballon et le mur) : %d sur %d" % (devant, sum(1 for l in lignes)))
    for l in lignes[:60]:
        print(l)


if __name__ == "__main__":
    main()
