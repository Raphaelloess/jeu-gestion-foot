#!/usr/bin/env python3
"""Lot 12 : où est le gardien quand le tir part ? (la cause nommée de la conversion des tirs de 12 à 25 m)

Ce que ça fait : lit un ou plusieurs journaux de match (sorties/matchs/match-<graine>.journal.jsonl) et, pour chaque
tir cadré, regarde le gardien adverse sur la trame du pas d'avant la frappe (la photo sur laquelle le tir est jugé :
le gardien arrête depuis sa place de ce pas-là). Il écrit, par distance du tireur au but et par issue (but ou arrêt) :
- l'avancée du gardien devant sa ligne ;
- son écart à la ligne « tireur → centre du but », mesuré dans son plan (0 : il est bien placé) ;
- son écart à la ligne visée et au ballon réel (le point « franchit ») ;
- sa vitesse au pas de la frappe (il court encore vers sa place, ou il attend) ;
- le temps que met le ballon à traverser son plan, la chance estimée par le tireur.
Puis, pour les tirs de 12 à 25 m, la part de buts selon que le gardien est près ou loin de cette ligne, avec
l'intervalle à 95 % de Wilson.

Des signaux, jamais des cibles : ce programme sert à nommer une cause, pas à régler une valeur.

Commande à copier, depuis le dossier jeu/, après avoir joué le match (./simu match --graine 18 et les options voulues) :
    python3 ../specs/moteur-de-match/calculs/gardien_au_tir.py sorties/matchs/match-18.journal.jsonl
Ce qu'on doit voir : « N tirs cadrés lus », puis une ligne par bande de distance et par issue, puis trois lignes
« 12-25 m : gardien à … m ou moins de la ligne tireur-centre du but : … tirs, … buts ».
"""
import json
import math
import sys

PAS = 0.1  # secondes par pas de décision (en-tête du journal : 10 pas par seconde)
DEMI_LONGUEUR = 52.5


def wilson(k, n):
    if n == 0:
        return "sans objet (0 cas)"
    z = 1.96
    p = k / n
    centre = (p + z * z / (2 * n)) / (1 + z * z / n)
    demi = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / (1 + z * z / n)
    bas, haut = max(0.0, centre - demi), min(1.0, centre + demi)
    return "%.1f %% [%.1f ; %.1f] (%d sur %d)" % (100 * p, 100 * bas, 100 * haut, k, n)


def lire(chemin):
    trames, tirs, buts, arrets = {}, [], set(), set()
    for ligne in open(chemin, encoding="utf-8"):
        o = json.loads(ligne)
        if o["type"] == "trame":
            trames[o["pas"]] = {e: {j["numero"]: j["position"] for j in o["joueurs"][e]} for e in "AB"}
        elif o["type"] == "evenement":
            if o["genre"] == "but":
                buts.add(o["pas"])
            elif o["genre"] == "arret":
                arrets.add(o["pas"])
            elif o["genre"] == "tir":
                tirs.append(o)
    lus = []
    for t in tirs:
        p = t["pas"]
        if t["issue"] != "cadre" or not t.get("vise_but") or p - 1 not in trames or p - 2 not in trames:
            continue
        adverse = "B" if t["equipe"] == "A" else "A"
        if 1 not in trames[p - 1][adverse] or 1 not in trames[p - 2][adverse]:
            continue
        x, y = t["position"]
        gx, gy = trames[p - 1][adverse][1]
        ax, ay = trames[p - 2][adverse][1]
        sens = 1 if gx > 0 else -1
        if sens * (sens * DEMI_LONGUEUR - x) <= 0 or sens * (gx - x) <= 0:
            continue
        part = (gx - x) / (sens * DEMI_LONGUEUR - x)
        vise_y, franchit_y = t["vise_but"][0], t["franchit"][0]
        au_plan = y + part * (franchit_y - y)
        lus.append({
            "distance": math.hypot(sens * DEMI_LONGUEUR - x, y),
            "issue": "but" if t["pas_fin"] in buts else "arret" if t["pas_fin"] in arrets else "autre",
            "avancee": abs(sens * DEMI_LONGUEUR - gx),
            "axe": abs(y + part * (0.0 - y) - gy),
            "visee": abs(y + part * (vise_y - y) - gy),
            "ballon": abs(au_plan - gy),
            "vitesse": math.hypot(gx - ax, gy - ay) / PAS,
            "temps": math.hypot(gx - x, au_plan - y) / t["vitesse"] if t.get("vitesse") else float("nan"),
            "p": t.get("p_estime"),
        })
    return lus


def moyenne(valeurs):
    valeurs = [v for v in valeurs if v is not None and not math.isnan(v)]
    return sum(valeurs) / len(valeurs) if valeurs else float("nan")


def rapport(lus):
    print("%d tirs cadrés lus" % len(lus))
    for bas, haut in [(0, 6), (6, 12), (12, 18), (18, 25), (25, 999)]:
        for issue in ("but", "arret"):
            r = [x for x in lus if bas <= x["distance"] < haut and x["issue"] == issue]
            if not r:
                continue
            bande = "%d m et plus" % bas if haut == 999 else "%d à %d m" % (bas, haut)
            print("%s, %s (%d) : gardien avancé de %.1f m ; à %.2f m de la ligne tireur-centre du but, %.2f m de la ligne visée, "
                  "%.2f m du ballon réel ; il va à %.1f m/s ; le ballon traverse son plan en %.2f s ; chance estimée %.2f"
                  % (bande, "buts" if issue == "but" else "arrêts", len(r), moyenne([x["avancee"] for x in r]),
                     moyenne([x["axe"] for x in r]), moyenne([x["visee"] for x in r]), moyenne([x["ballon"] for x in r]),
                     moyenne([x["vitesse"] for x in r]), moyenne([x["temps"] for x in r]), moyenne([x["p"] for x in r])))
    r = [x for x in lus if 12 <= x["distance"] < 25 and x["issue"] in ("but", "arret")]
    for seuil in (0.5, 1.0, 1.5):
        pres = [x for x in r if x["axe"] <= seuil]
        loin = [x for x in r if x["axe"] > seuil]
        print("12-25 m : gardien à %.1f m ou moins de la ligne tireur-centre du but : buts %s ; plus loin : buts %s"
              % (seuil, wilson(sum(x["issue"] == "but" for x in pres), len(pres)), wilson(sum(x["issue"] == "but" for x in loin), len(loin))))
    for seuil in (1.0, 2.0, 3.0):
        lent = [x for x in r if x["vitesse"] <= seuil]
        vite = [x for x in r if x["vitesse"] > seuil]
        print("12-25 m : gardien à %.0f m/s ou moins au pas de la frappe : buts %s ; plus vite : buts %s"
              % (seuil, wilson(sum(x["issue"] == "but" for x in lent), len(lent)), wilson(sum(x["issue"] == "but" for x in vite), len(vite))))


if __name__ == "__main__":
    if len(sys.argv) < 2:
        print("ERREUR : il manque le journal à lire.\nExemple (depuis jeu/) : python3 ../specs/moteur-de-match/calculs/gardien_au_tir.py sorties/matchs/match-18.journal.jsonl")
        sys.exit(1)
    tous = []
    for chemin in sys.argv[1:]:
        tous += lire(chemin)
    rapport(tous)
