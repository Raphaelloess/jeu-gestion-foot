#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Lot 39 : lit, pour une passe du journal, ce que le porteur a vu et ce que les défenseurs ont fait.

Pour chaque passe demandée (pas de la frappe) : la décision du porteur (notes du porteur : réussite estimée,
fermeture de la ligne, adversaire le plus proche du receveur, passe jouée et ses concurrentes) ; puis, à la
décision (état du pas d'avant, la photo d'un pas montre l'état après le pas), à la mi-course du ballon et à
l'arrivée, les trois adversaires de champ les plus proches de la ligne de passe : distance à la ligne (segment
du passeur au point visé), distance au receveur, vitesse (écart des deux photos d'avant), et temps que mettrait
cet adversaire à atteindre le point de la ligne le plus proche (7 m/s, sans réaction) comparé au temps que le
ballon met à y arriver.

Commande, depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/les_quatre_cas_lot_39.py jeu/sorties/matchs/match-1.journal.jsonl \
        jeu/sorties/matchs/match-1.decisions.jsonl 14905 26207 31248 16003
"""
import json
import math
import sys


def dist_segment(px, py, ax, ay, bx, by):
    """Distance du point P au segment AB, et abscisse relative (0 à 1) du point le plus proche."""
    dx, dy = bx - ax, by - ay
    n2 = dx * dx + dy * dy
    t = 0.0 if n2 == 0 else ((px - ax) * dx + (py - ay) * dy) / n2
    t = 0.0 if t < 0 else (1.0 if t > 1 else t)
    cx, cy = ax + t * dx, ay + t * dy
    return math.hypot(px - cx, py - cy), t


def charger(chemin_journal, pas_voulus):
    trames, passes = {}, {}
    fenetre = set()
    with open(chemin_journal, encoding="utf-8") as f:
        for ligne in f:
            if '"type":"trame"' in ligne:
                pas = int(ligne.split('"pas":', 1)[1].split(",", 1)[0])
                if any(v - 3 <= pas <= v + 60 for v in pas_voulus):
                    trames[pas] = json.loads(ligne)
            elif '"genre":"passe"' in ligne:
                e = json.loads(ligne)
                if e["pas"] in pas_voulus:
                    passes[e["pas"]] = e
    return trames, passes


def joueurs(trame, equipe):
    return {j["numero"]: j for j in trame["joueurs"][equipe]}


def main():
    chemin_journal, chemin_notes = sys.argv[1], sys.argv[2]
    voulus = [int(a) for a in sys.argv[3:]]
    trames, passes = charger(chemin_journal, set(voulus))
    notes = {}
    with open(chemin_notes, encoding="utf-8") as f:
        for ligne in f:
            if '"genre":"decision"' in ligne:
                pas = int(ligne.split('"pas":', 1)[1].split(",", 1)[0])
                if pas in voulus:
                    notes[pas] = json.loads(ligne)
    for pas in voulus:
        e = passes[pas]
        eq = e["equipe"]
        adv = "B" if eq == "A" else "A"
        print("=" * 100)
        print("PASSE au pas %d : %s%d vers %s%d, %s, de %s au point visé %s, arrivée %s, pas_fin %d, issue %s"
              % (pas, eq, e["joueur"], eq, e["vise"], e["trajectoire"], e["position"], e["point_vise"], e["arrivee"],
                 e["pas_fin"], e["issue"]))
        d = notes.get(pas)
        if d:
            print("Décision : pression %.2f, adversaire le plus proche du porteur %.2f m, possession depuis %d pas, choix %s -> %s"
                  % (d["pression"], d["adv_proche_m"], d["possession_pas"], d["choix"], d["choix_cible"]))
            for o in d["options"]:
                if o["cible"] == d["choix_cible"] and o["option"] == d["choix"]:
                    print("  jouée : p=%.3f note=%.4f fermeture=%s réception=%s longueur=%.1f m adversaire du receveur=%s m composante=%s"
                          % (o["p"], o["note"], o["fermeture"], o["reception"], o["longueur_m"], o["adv_receveur_m"], o.get("composante")))
            autres = [o for o in d["options"] if o["option"] in ("passe_sol", "passe_lobee") and not (o["cible"] == d["choix_cible"] and o["option"] == d["choix"])]
            autres.sort(key=lambda o: -o["note"])
            for o in autres[:3]:
                print("  autre : %s vers %s p=%.3f note=%.4f fermeture=%s longueur=%.1f m adversaire du receveur=%s m"
                      % (o["option"], o["cible"], o["p"], o["note"], o["fermeture"], o["longueur_m"], o["adv_receveur_m"]))
        ax, ay = e["position"]
        bx, by = e["point_vise"]
        for nom, k in (("à la décision (pas %d)" % (pas - 1), pas - 1), ("à mi-course", (pas + e["pas_fin"]) // 2 - 1),
                       ("à l'arrivée (pas %d)" % (e["pas_fin"] - 1), e["pas_fin"] - 1)):
            if k not in trames or k - 1 not in trames:
                print("  (photo %d absente)" % k)
                continue
            t, t0 = trames[k], trames[k - 1]
            ball = t["ballon"]["position"]
            rec = joueurs(t, eq)[e["vise"]]["position"]
            lignes = []
            for num, j in joueurs(t, adv).items():
                if num == 1:
                    continue
                p = j["position"]
                p0 = joueurs(t0, adv)[num]["position"]
                v = math.hypot(p[0] - p0[0], p[1] - p0[1]) * 10.0
                dl, tt = dist_segment(p[0], p[1], ax, ay, bx, by)
                lignes.append((dl, num, p, v, tt, math.hypot(p[0] - rec[0], p[1] - rec[1]), j["motif"]))
            lignes.sort()
            print("  %s : ballon (%.1f ; %.1f) hauteur %.2f, receveur (%.1f ; %.1f)" % (nom, ball[0], ball[1], t["ballon"]["hauteur"], rec[0], rec[1]))
            for dl, num, p, v, tt, dr, motif in lignes[:3]:
                print("     %s%d en (%.1f ; %.1f) à %.2f m de la ligne (point le plus proche à %.0f %% de la passe), %.2f m du receveur, %.1f m/s, motif %s"
                      % (adv, num, p[0], p[1], dl, tt * 100, dr, v, motif))
        # Approche réelle : pour chaque adversaire de champ, la plus petite distance au ballon, pas par pas, pendant le vol.
        meilleurs = []
        for num in range(2, 12):
            m = None
            for k in range(pas, e["pas_fin"] + 1):
                if k not in trames:
                    continue
                b = trames[k]["ballon"]
                p = joueurs(trames[k], adv)[num]["position"]
                dd = math.hypot(p[0] - b["position"][0], p[1] - b["position"][1])
                if m is None or dd < m[0]:
                    m = (dd, k, b["hauteur"])
            if m:
                meilleurs.append((m[0], num, m[1], m[2]))
        meilleurs.sort()
        print("  Approches les plus proches du ballon pendant le vol : " + " ; ".join(
            "%s%d à %.2f m au pas %d (ballon à %.1f m de haut)" % (adv, n, d, k, h) for d, n, k, h in meilleurs[:3]))
        # Trajet du ballon : vitesse moyenne et hauteur maximale.
        hs = [trames[k]["ballon"]["hauteur"] for k in range(pas, e["pas_fin"]) if k in trames]
        long = math.hypot(bx - ax, by - ay)
        print("  Longueur %.1f m en %d pas (%.1f m/s en moyenne), hauteur maximale %.2f m" % (long, e["pas_fin"] - pas, long / ((e["pas_fin"] - pas) / 10.0), max(hs) if hs else -1))


main()
