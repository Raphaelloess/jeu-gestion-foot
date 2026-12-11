#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Lit un journal de situation ou de match (jeu/sorties/…/*.journal.jsonl) et affiche, pas par pas, le ballon
(position, hauteur, état, vitesse mesurée entre deux trames) et quelques joueurs. Sert à comparer le moteur
aux valeurs de la section « Ballon naturel : situations revues » de 01-etapes-1-2.md (mission du 2026-12-11).

Commande, depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/lire_journal.py jeu/sorties/situations/s24-1.journal.jsonl [debut fin] [A7 B6 …]
Sans « debut fin » : seulement les événements, et le pas où le ballon s'immobilise après chaque ballon mort.
"""
import json
import math
import sys


def main():
    chemin = sys.argv[1]
    nombres = [int(a) for a in sys.argv[2:] if a.lstrip("-").isdigit()]
    suivis = [a for a in sys.argv[2:] if not a.lstrip("-").isdigit()]
    trames, evenements = {}, []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            l = json.loads(ligne)
            if l.get("type") == "trame":
                trames[l["pas"]] = l
            elif l.get("type") == "evenement":
                evenements.append(l)
    for e in evenements:
        if e["genre"] in ("phase", "controle", "conduite", "anomalie_technique"):
            continue
        reste = {k: v for k, v in e.items() if k not in ("type", "pas", "genre", "joueur", "equipe", "position", "issue")}
        print("pas %5d  %-14s %s%-3s %-14s %s %s" % (e["pas"], e["genre"], e["equipe"] or "", e["joueur"] or "", e["issue"], e["position"], reste))
    # Après chaque ballon mort : le pas où le ballon s'immobilise, celui où il est ramassé (il colle à un joueur), la remise.
    for e in evenements:
        if e["genre"] != "ballon_mort" or e["issue"] == "fin_de_periode":
            continue
        k = e["pas"]
        immobile, dernier = None, None
        while k in trames and trames[k]["ballon"]["etat"] == "mort":
            b = trames[k]["ballon"]
            p = (b["position"][0], b["position"][1], b["hauteur"])
            if p != dernier:
                immobile, dernier = k, p
            k += 1
        print("ballon mort au pas %d (%s) : dernier mouvement du ballon mort au pas %s, en %s ; mort jusqu'au pas %d"
              % (e["pas"], e["issue"], immobile, dernier, k - 1))
    if len(nombres) >= 2:
        avant = None
        for k in range(nombres[0], nombres[1] + 1):
            if k not in trames:
                continue
            t = trames[k]
            b = t["ballon"]
            p = b["position"]
            v = "" if avant is None else "%5.2f m/s" % (math.hypot(p[0] - avant[0], p[1] - avant[1]) * 10.0)
            avant = p
            texte = "pas %5d ballon (%7.2f ; %7.2f) h %5.2f %-5s %-9s" % (k, p[0], p[1], b["hauteur"], b["etat"], v)
            for s in suivis:
                for j in t["joueurs"][s[0]]:
                    if j["numero"] == int(s[1:]):
                        texte += "  %s (%7.2f ; %7.2f) %s" % (s, j["position"][0], j["position"][1], j["motif"])
            print(texte)


if __name__ == "__main__":
    main()
