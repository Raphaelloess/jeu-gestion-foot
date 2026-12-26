#!/usr/bin/env python3
"""Lot 32 (R241) : d'où viennent les fautes ? Une ligne par match, lue dans le journal.

Emploi, depuis la racine du dépôt (un ou plusieurs journaux ; le CSV est écrit en UTF-8, séparateur « ; ») :
    python3 -I specs/moteur-de-match/calculs/diagnostic_des_fautes.py --csv qualite/balayage/2026-12-23/lot-32-diagnostic-plus11.csv jeu/sorties/matchs/match-1.journal.jsonl ...
Option --sorties-de-match : les fichiers texte écrits par « ./simu match » (un par journal, même ordre) : on y lit la ligne
« Tacles sans objet (ballon parti au même pas, R114) : N » ; N compte TOUS les tacles lancés au pas où le porteur frappe, ceux que
l'arbitre a sifflés (R226) comme ceux qu'il a laissés passer ; le journal, lui, ne garde que les sifflés.

Colonnes (totaux du match, deux équipes ensemble : diviser par 2 pour « par équipe ») :
  fautes ; faute_retard (tacle en retard sifflé : ligne « duel » avec « en_retard ») ; faute_tacle (R82) ; faute_aerien (R173) ;
  faute_dribble (R172) ; faute_retenue (R241 : ligne « faute » avec le champ « retenue ») ; faute_sans_duel (le reste) ;
  fautes_surface (au point de la faute, dans la surface de réparation du fautif) ; jaunes ; rouges ; penaltys ; tacles_en_retard
  (tous, sifflés ou non, si --sorties-de-match) ; tacles_tentes (les duels au sol de déclencheur tacle ou tacle_et_dribble, fautes comprises).
Rien n'est jugé : ce sont des comptes.
"""
import csv
import json
import re
import sys

LONGUEUR = 105.0
PROFONDEUR, DEMI_LARGEUR = 16.5, 20.16
COLONNES = ["journal", "graine", "fautes", "faute_retard", "faute_tacle", "faute_aerien", "faute_dribble", "faute_retenue", "faute_sans_duel",
            "fautes_surface", "jaunes", "rouges", "penaltys", "tacles_tentes", "tacles_en_retard"]


def compter(chemin, sortie_de_match):
    c = {k: 0 for k in COLONNES}
    c["journal"] = chemin.rsplit("/", 1)[-1]
    sens = {"A": 1, "B": -1}
    duel_du_pas = {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if not ligne.startswith('{"type":"evenement"') and not ligne.startswith('{"type":"entete"'):
                continue
            e = json.loads(ligne)
            if e["type"] == "entete":
                c["graine"] = e["graine"]
                continue
            g, pas = e["genre"], e["pas"]
            if g == "debut_de_periode":
                sens = e["sens"]
            elif g == "duel":
                duel_du_pas[pas] = e
                if e.get("sorte") == "sol" and e.get("declencheur") in ("tacle", "tacle_et_dribble"):
                    c["tacles_tentes"] += 1
            elif g == "faute":
                c["fautes"] += 1
                d = duel_du_pas.get(pas)
                if e.get("retenue"):
                    cle = "faute_retenue"
                elif d is None:
                    cle = "faute_sans_duel"
                elif d.get("sorte") == "aerien":
                    cle = "faute_aerien"
                elif d.get("en_retard"):
                    cle = "faute_retard"
                elif d.get("declencheur") == "dribble":
                    cle = "faute_dribble"
                else:
                    cle = "faute_tacle"
                c[cle] += 1
                x, y = e["position"]
                if sens[e["equipe"]] * x + LONGUEUR / 2 <= PROFONDEUR and abs(y) <= DEMI_LARGEUR:
                    c["fautes_surface"] += 1
            elif g == "carton":
                if e["issue"] in ("jaune", "deuxieme_jaune"):
                    c["jaunes"] += 1
                if e["issue"] in ("rouge", "deuxieme_jaune"):
                    c["rouges"] += 1
            elif g == "remise_en_jeu" and e.get("sorte") == "penalty":
                c["penaltys"] += 1
    if sortie_de_match:
        with open(sortie_de_match, encoding="utf-8") as f:
            m = re.search(r"Tacles sans objet \(ballon parti au même pas, R114\) : (\d+)", f.read())
        c["tacles_en_retard"] = int(m.group(1)) if m else ""
    return c


def main():
    args = sys.argv[1:]
    if "--csv" not in args or len(args) < 3:
        print(__doc__)
        return 1
    i = args.index("--csv")
    sortie = args[i + 1]
    reste = args[:i] + args[i + 2:]
    sorties = []
    if "--sorties-de-match" in reste:
        j = reste.index("--sorties-de-match")
        sorties = reste[j + 1:]
        reste = reste[:j]
    lignes = [compter(ch, sorties[k] if k < len(sorties) else None) for k, ch in enumerate(reste)]
    with open(sortie, "w", encoding="utf-8", newline="") as f:
        w = csv.DictWriter(f, fieldnames=COLONNES, delimiter=";")
        w.writeheader()
        w.writerows(lignes)
    n = len(lignes)
    for k in COLONNES[2:]:
        v = [l[k] for l in lignes if l[k] != ""]
        if v:
            print(f"{k:18s} {sum(v) / len(v) / 2:6.2f} par équipe et par match ({len(v)} matchs)")
    return 0


if __name__ == "__main__":
    sys.exit(main())
