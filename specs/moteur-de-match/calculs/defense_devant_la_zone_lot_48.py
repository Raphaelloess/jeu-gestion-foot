#!/usr/bin/env python3
"""Lot 48 : la défense devant la zone de moins de 25 m, lue sur les trames (moteur seulement : le réel n'a pas la position des défenseurs).

Usage : python3 -I specs/moteur-de-match/calculs/defense_devant_la_zone_lot_48.py journal1.jsonl [journal2.jsonl ...]

Toutes les secondes de jeu (une trame sur dix) où le ballon est TENU par une équipe et à D du but adverse, D dans une bande (25-30, 30-35, 35-45, 45-60 m), on lit pour l'équipe qui défend (sans le gardien) :
  - la ligne : la moyenne des quatre joueurs de champ les plus proches de leur ligne de but, distance à cette ligne ;
  - les « devant » : les défenseurs de champ plus près de leur ligne de but que le ballon ;
  - dans le couloir central (|y| < 20 m) et dans la bande 15-25 m du but : leur nombre ;
  - le défenseur de champ le plus proche du porteur (m) ; le nombre de défenseurs de champ à moins de 5 m, de 10 m du porteur.
Moyennes sur l'ensemble des trames lues. Repère de référence (une seule match UEFA et la moyenne du Mondial 2022, toutes phases) : ligne à 33,5 à 35,7 m de sa ligne de but
(recherche/tactique/01-effets-tactiques-etapes-1-2.md, S4 ; recherche/tactique/10-tir-et-gardien.md, 13,1 m + 20,4 m). Le bloc médian de la Coupe du monde 2022 : longueur de 22,5 m à 29,1 m, largeur de
39,6 m (recherche/tactique/01-effets-tactiques-etapes-1-2.md, S1, ligne 92).
"""
import json
import math
import sys
from collections import defaultdict

BANDES = ((25, 30), (30, 35), (35, 45), (45, 60))


def lire(chemin):
    sens, trames = [], []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"evenement"'):
                e = json.loads(ligne)
                if e["genre"] == "debut_de_periode":
                    sens.append((e["pas"], e["sens"]))
            elif ligne.startswith('{"type":"trame"') and True:
                trames.append(ligne)
    return sens, trames


def main(chemins):
    cumul = {b: defaultdict(float) for b in BANDES}
    n = {b: 0 for b in BANDES}
    for chemin in chemins:
        sens, trames = lire(chemin)
        for ligne in trames:
            t = json.loads(ligne)
            pas = t["pas"]
            if pas % 10:
                continue
            b = t["ballon"]
            if b["etat"] != "tenu" or b["porteur"] is None:
                continue
            s = sens[0][1]
            for p, d in sens:
                if p <= pas:
                    s = d
            att = b["porteur"]["equipe"]
            deff = "B" if att == "A" else "A"
            sa = s[att]
            bx, by = b["position"][0] * sa, b["position"][1] * sa
            dbut = math.hypot(52.5 - bx, by)
            bande = next((x for x in BANDES if x[0] <= dbut < x[1]), None)
            if bande is None:
                continue
            sd = s[deff]  # la défense attaque vers sd ; son but est du côté -sd
            # distance à sa ligne de but : 52,5 + x * sd (x dans le repère absolu, la défense attaque vers x * sd croissant)
            joueurs = []
            for j in t["joueurs"][deff]:
                if j["numero"] == 1:
                    continue
                x, y = j["position"]
                joueurs.append((52.5 + x * sd, x * sa, y * sa, y))
            distances_ligne = sorted(j[0] for j in joueurs)
            ligne = sum(distances_ligne[:4]) / 4.0
            bd = 52.5 - bx  # distance du ballon à la ligne de but adverse (repère de l'attaque)
            devant = sum(1 for j in joueurs if j[0] < bd)
            central = sum(1 for j in joueurs if abs(j[2]) < 20 and j[0] < 25)
            # distance de chaque défenseur au centre du but
            bande_1525 = sum(1 for j in joueurs if 15 <= math.hypot(j[0], j[2]) < 25)
            dp = sorted(math.hypot(j[1] - bx, j[2] - by) for j in joueurs)
            c = cumul[bande]
            n[bande] += 1
            c["ligne"] += ligne
            c["devant"] += devant
            c["central25"] += central
            c["bande"] += bande_1525
            xs = sorted(j[0] for j in joueurs)  # distances à leur ligne de but, croissantes
            c["longueur"] += xs[-1] - xs[0]
            c["longueur8"] += xs[7] - xs[0]  # les huit plus bas : la longueur du bloc sans les deux plus hauts (définition de bloc médian de la FIFA : huit joueurs de champ)
            ys = sorted(j[3] for j in joueurs)
            c["largeur"] += ys[-1] - ys[0]
            c["ecart_lignes"] += sum(xs[4:8]) / 4.0 - ligne
            c["proche"] += dp[0]
            c["a5"] += sum(1 for d in dp if d < 5)
            c["a10"] += sum(1 for d in dp if d < 10)
    print(f"MOTEUR : {len(chemins)} matchs ; trames lues : une par seconde de ballon tenu")
    for b in BANDES:
        if n[b] == 0:
            continue
        c = cumul[b]
        k = n[b]
        print(f"  ballon a {b[0]}-{b[1]} m du but ({k} secondes) : ligne des quatre a {c['ligne'] / k:.1f} m de sa ligne de but ; longueur du bloc (dix joueurs de champ) {c['longueur'] / k:.1f} m, des huit plus bas {c['longueur8'] / k:.1f} m, largeur {c['largeur'] / k:.1f} m, ecart entre la ligne des quatre et les quatre suivants {c['ecart_lignes'] / k:.1f} m ; defenseurs de champ plus pres de leur ligne que le ballon {c['devant'] / k:.2f} ; "
              f"a moins de 25 m du but et |y| < 20 : {c['central25'] / k:.2f} ; entre 15 et 25 m du centre du but : {c['bande'] / k:.2f} ; plus proche du porteur {c['proche'] / k:.1f} m ; a moins de 5 m {c['a5'] / k:.2f}, de 10 m {c['a10'] / k:.2f}")


if __name__ == "__main__":
    if len(sys.argv) >= 2:
        main(sys.argv[1:])
    else:
        print(__doc__)
