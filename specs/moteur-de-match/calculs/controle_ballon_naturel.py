#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Contrôle d'un journal de match après la mission « ballon naturel » (2026-12-11). Il lit le journal écrit par
« ./simu match --graine N » et répond à trois questions de Raphaël :
  1. Le ballon se téléporte-t-il encore ? Le plus grand déplacement du ballon entre deux trames, par état.
  2. L'équipe engage-t-elle avant que l'autre soit replacée ? À chaque coup d'envoi qui suit un but : combien
     de joueurs sont dans le camp adverse, combien d'adversaires dans le rond central (R95 : zéro et zéro).
  3. Combien de temps dure un ballon mort, selon sa cause ?
Il donne aussi le score et le compte des tirs.

Commande, depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/controle_ballon_naturel.py jeu/sorties/matchs/match-42.journal.jsonl
Dernière ligne attendue : « RÉSULTAT : aucun écart ».
"""
import json
import math
import sys

RAYON_DU_ROND = 9.15
MARGE = 1e-6


def main():
    chemin = sys.argv[1]
    trames, evenements = {}, []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            l = json.loads(ligne)
            if l.get("type") == "trame":
                trames[l["pas"]] = l
            elif l.get("type") == "evenement":
                evenements.append(l)
    ecarts = 0

    # --- score et tirs
    buts = [e for e in evenements if e["genre"] == "but"]
    tirs = [e for e in evenements if e["genre"] == "tir"]
    score = {"A": sum(1 for b in buts if b["pour"] == "A"), "B": sum(1 for b in buts if b["pour"] == "B")}
    print("Score : A %d - B %d. Tirs : %d (cadrés %d, non cadrés %d, contrés %d). Pas joués : %d."
          % (score["A"], score["B"], len(tirs), sum(1 for t in tirs if t["issue"] == "cadre"),
             sum(1 for t in tirs if t["issue"] == "non_cadre"), sum(1 for t in tirs if t["issue"] == "contre"), max(trames)))

    # --- 1. le plus grand déplacement du ballon entre deux trames, selon l'état du ballon à l'arrivée
    debuts = {e["pas"] for e in evenements if e["genre"] == "debut_de_periode"}
    plus_grand = {}
    for k in sorted(trames):
        if k - 1 not in trames or k in debuts:
            continue                       # la mi-temps est un saut voulu (R5) : la visionneuse montre un panneau
        a, b = trames[k - 1]["ballon"], trames[k]["ballon"]
        d = math.hypot(b["position"][0] - a["position"][0], b["position"][1] - a["position"][1])
        cle = a["etat"] + " -> " + b["etat"]
        if d > plus_grand.get(cle, (0.0, 0))[0]:
            plus_grand[cle] = (d, k)
    print("\n1. Plus grand déplacement du ballon en un pas (un dixième de seconde), mi-temps exclue :")
    for cle in sorted(plus_grand):
        print("   %-16s %5.2f m (pas %d)" % (cle, plus_grand[cle][0], plus_grand[cle][1]))
    # Un ballon mort ne fait jamais plus que le renvoi du gardien (25 m/s, soit 2,5 m par pas) ; ramassé ou remis, pas plus de 2,5 m non plus.
    for cle in ("mort -> mort", "mort -> tenu", "libre -> mort", "tenu -> mort"):
        if cle in plus_grand and plus_grand[cle][0] > 2.6:
            print("   ÉCART : le ballon saute de %.2f m (%s) au pas %d" % (plus_grand[cle][0], cle, plus_grand[cle][1]))
            ecarts += 1
    xs = [abs(t["ballon"]["position"][0]) for t in trames.values()]
    ys = [abs(t["ballon"]["position"][1]) for t in trames.values()]
    print("   Le ballon est allé jusqu'à %.2f m du centre en longueur (ligne de but : 52,50 ; limite : 58,50) et %.2f m en largeur (touche : 34,00 ; limite : 40,00)."
          % (max(xs), max(ys)))
    if max(xs) > 58.5 + MARGE or max(ys) > 40.0 + MARGE:
        print("   ÉCART : le ballon a dépassé la limite des abords")
        ecarts += 1

    # --- 2. les engagements après un but
    remises = [e for e in evenements if e["genre"] == "remise_en_jeu"]
    morts = [e for e in evenements if e["genre"] == "ballon_mort" and e["issue"] != "fin_de_periode"]
    print("\n2. Engagements après un but (R95) :")
    pire = (0, 0)
    durees = {}
    periodes = sorted((e["pas"], e["sens"]) for e in evenements if e["genre"] == "debut_de_periode")
    def sens_au(pas):
        s = periodes[0][1]
        for p, v in periodes:
            if p <= pas:
                s = v
        return s
    n_engagements = 0
    for m in morts:
        suivante = next((r for r in remises if r["pas"] > m["pas"]), None)
        if suivante is None:
            continue
        durees.setdefault(m["issue"], []).append(suivante["pas"] - m["pas"])
        if m["issue"] != "but":
            continue
        n_engagements += 1
        t = trames[suivante["pas"]]
        s = sens_au(suivante["pas"])
        dans_le_camp_adverse, dans_le_rond = 0, 0
        for equipe in ("A", "B"):
            for j in t["joueurs"][equipe]:
                x, y = j["position"]
                if s[equipe] * x > MARGE + 0.005:
                    dans_le_camp_adverse += 1
                if equipe != suivante["equipe"] and math.hypot(x, y) < RAYON_DU_ROND - 0.01:
                    dans_le_rond += 1
        pire = (max(pire[0], dans_le_camp_adverse), max(pire[1], dans_le_rond))
        if dans_le_camp_adverse or dans_le_rond:
            print("   ÉCART : coup d'envoi du pas %d : %d joueur(s) dans le camp adverse, %d adversaire(s) dans le rond central"
                  % (suivante["pas"], dans_le_camp_adverse, dans_le_rond))
            ecarts += 1
    print("   %d coups d'envoi après un but ; au pire %d joueur dans le camp adverse et %d adversaire dans le rond central au moment où il est joué."
          % (n_engagements, pire[0], pire[1]))

    # --- 3. durée des ballons morts
    print("\n3. Durée des ballons morts, du ballon mort à la remise jouée (secondes) :")
    for cause in sorted(durees):
        d = sorted(durees[cause])
        print("   %-14s %3d fois : de %4.1f à %4.1f s, médiane %4.1f s" % (cause, len(d), d[0] / 10.0, d[-1] / 10.0, d[len(d) // 2] / 10.0))

    print("\nRÉSULTAT : " + ("aucun écart" if ecarts == 0 else "%d écart(s)" % ecarts))


if __name__ == "__main__":
    main()
