#!/usr/bin/env python3
"""Lot 28 (R233, la pression de construction) : l'équipe qui défend ferme-t-elle le porteur et le receveur ?

Lit un ou plusieurs journaux de match (jeu/sorties/matchs/match-N.journal.jsonl, avec les trames : ne pas jouer avec
--sans-positions). Pour chaque passe reçue (au sol ou lobée, jeu seulement : ni remise, ni corner) :
  - le passeur et le receveur, leur place au pas du départ et à celui de l'arrivée (les trames) ;
  - la distance de l'adversaire de champ le plus proche du RECEVEUR à l'arrivée, et du PASSEUR au départ ;
  - la part des réceptions avec un adversaire à moins de 3 m (le repère de Driblab : une passe est « sous pression » à
    moins de 2 m du passeur, recherche/statistiques/04-passes-controles-choix.md ; 3 m est le seuil de la consigne) ;
  - la pression du journal (R35, champ « pression » de la ligne « controle » du receveur), part non nulle ;
  - le tiers où le receveur reçoit (vu de l'équipe qui attaque : son tiers défensif, le milieu, son tiers offensif) ;
  - la ligne de pressing de l'équipe qui défend : la profondeur moyenne de ses dix joueurs de champ mesurée depuis sa
    propre ligne de but (m), et celle de son joueur de champ le plus avancé, au moment de l'arrivée ;
  - les séquences de réceptions sans aucun adversaire à moins de 3 m (le défaut vu par la Qualité : cinq réceptions de
    suite à pression 0,0 sur 60 m en 13 s) : la plus longue série de passes reçues de la même équipe sans qu'un adversaire
    soit à moins de 3 m du receveur.
Aucun repère réel chiffré n'existe pour la distance (recherche/statistiques/04 : « aucun taux moyen sous pression lu ») ;
le seul chiffre est le volume : 9,2 pressions de forte intensité subies par joueur de champ et par match (CIES, n° 93),
soit environ une réception sur cinq pour une équipe qui touche 430 ballons. Signal, jamais cible.

Lancer, depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/pression_de_construction.py jeu/sorties/matchs/match-1.journal.jsonl [autres journaux]
"""
import json
import math
import sys


def wilson(k, n, z=1.96):
    """Intervalle de Wilson à 95 % d'une fréquence k sur n, en pourcentage."""
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return (100 * (c - r) / d, 100 * (c + r) / d)


def lire(chemin):
    trames, evenements = {}, []
    sens = {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            ligne = ligne.strip()
            if not ligne:
                continue
            d = json.loads(ligne)
            if d.get("type") == "trame":
                trames[d["pas"]] = d
            elif d.get("type") == "evenement":
                evenements.append(d)
    return trames, evenements


def joueur(trame, equipe, numero):
    for j in trame["joueurs"][equipe]:
        if j["numero"] == numero:
            return j["position"]
    return None


def plus_proche_adversaire(trame, equipe, point):
    autre = "B" if equipe == "A" else "A"
    meilleure = None
    for j in trame["joueurs"][autre]:
        if j["motif"] == "gardien":
            continue
        d = math.hypot(j["position"][0] - point[0], j["position"][1] - point[1])
        if meilleure is None or d < meilleure:
            meilleure = d
    return meilleure


def ligne_de_pressing(trame, equipe_qui_defend, sens_defenseur):
    """Profondeur (m depuis sa propre ligne de but) moyenne des dix joueurs de champ, et du plus avancé."""
    profondeurs = []
    for j in trame["joueurs"][equipe_qui_defend]:
        if j["motif"] == "gardien":
            continue
        profondeurs.append(52.5 + sens_defenseur * j["position"][0])
    return sum(profondeurs) / len(profondeurs), max(profondeurs)


def main():
    chemins = [a for a in sys.argv[1:] if not a.startswith("--")]
    tiers_noms = ["tiers défensif", "milieu", "tiers offensif"]
    lignes = []
    series = []
    for chemin in chemins:
        trames, evenements = lire(chemin)
        sens = {"A": 1, "B": -1}
        controles = {}
        for e in evenements:
            if e["genre"] == "controle" and e.get("nature") == "reception":
                controles[(e["pas"], e["equipe"], e["joueur"])] = e
        courant = {"A": 0, "B": 0}
        plus_longue = {"A": 0, "B": 0}
        for e in evenements:
            if e["genre"] == "debut_de_periode" and "sens" in e:
                sens = e["sens"]
            if e["genre"] == "passe" and e["issue"] == "recue" and e.get("remise") in (None, "non", "") and e.get("touche_par"):
                eq = e["equipe"]
                rec = e["touche_par"]["numero"]
                fin = e.get("pas_fin", e["pas"])
                t0, t1 = trames.get(e["pas"]), trames.get(fin)
                if t0 is None or t1 is None:
                    continue
                place_r = joueur(t1, eq, rec)
                place_p = joueur(t0, eq, e["joueur"])
                if place_r is None or place_p is None:
                    continue
                dr = plus_proche_adversaire(t1, eq, place_r)
                dp = plus_proche_adversaire(t0, eq, place_p)
                u = sens[eq] * place_r[0]
                tiers = 0 if u < -17.5 else (2 if u > 17.5 else 1)
                autre = "B" if eq == "A" else "A"
                moy, avance = ligne_de_pressing(t1, autre, sens[autre])
                ctrl = None
                for dk in (0, 1, 2, -1):
                    ctrl = controles.get((fin + dk, eq, rec))
                    if ctrl:
                        break
                pr = ctrl["pression"] if ctrl else None
                lignes.append((tiers, dr, dp, pr, moy, avance))
                if dr is not None and dr < 3.0:
                    courant[eq] = 0
                else:
                    courant[eq] += 1
                    if courant[eq] > plus_longue[eq]:
                        plus_longue[eq] = courant[eq]
            if e["genre"] in ("passe", "centre", "degagement") and e["issue"] in ("interceptee", "contree"):
                courant[e["equipe"]] = 0
        series.append((plus_longue["A"], plus_longue["B"]))
    n = len(lignes)
    print("Journaux : %d ; passes reçues du jeu : %d" % (len(chemins), n))
    print("Plus longue série de réceptions sans adversaire à moins de 3 m, par journal (A, B) : %s" % series)

    def rapport(titre, sel):
        s = [x for x in lignes if sel(x)]
        k = len(s)
        if k == 0:
            print("%-16s aucune" % titre)
            return
        dr = sorted(x[1] for x in s if x[1] is not None)
        dp = sorted(x[2] for x in s if x[2] is not None)
        m3 = sum(1 for x in dr if x < 3.0)
        m2 = sum(1 for x in dr if x < 2.0)
        p3 = sum(1 for x in dp if x < 3.0)
        pr = [x[3] for x in s if x[3] is not None]
        pn = sum(1 for x in pr if x > 0.0)
        a, b = wilson(m3, len(dr))
        a2, b2 = wilson(p3, len(dp))
        a3, b3 = wilson(pn, len(pr))
        print("%-16s %5d réceptions | receveur : adversaire le plus proche médiane %.1f m ; < 3 m %.0f %% [%.0f ; %.0f] ; < 2 m %.0f %% ; pression R35 non nulle %.0f %% [%.0f ; %.0f] | passeur : < 3 m %.0f %% [%.0f ; %.0f], médiane %.1f m | ligne de pressing adverse : moyenne %.0f m, plus avancé %.0f m de sa ligne de but"
              % (titre, k, dr[len(dr) // 2], 100 * m3 / len(dr), a, b, 100 * m2 / len(dr), 100 * pn / len(pr) if pr else 0, a3, b3,
                 100 * p3 / len(dp), a2, b2, dp[len(dp) // 2],
                 sum(x[4] for x in s) / k, sum(x[5] for x in s) / k))

    rapport("toutes", lambda x: True)
    for i, nom in enumerate(tiers_noms):
        rapport(nom, lambda x, i=i: x[0] == i)


main()
