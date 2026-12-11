#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Le premier match complet du moteur à agents (tâche 1.4c2) : contrôle, sur le JOURNAL seul, de ce que R4 et
R5 promettent. Ce programme ne partage aucune ligne avec le moteur : il relit le fichier que le moteur a
écrit et recompte lui-même. Écrit à la tâche 1.4c2.

À lancer depuis la racine du dépôt, après avoir joué le match :

    cd jeu && ./simu match --graine 42 && cd ..
    python3 specs/moteur-de-match/calculs/match_complet.py jeu/sorties/matchs/match-42.journal.jsonl

Python 3, sans bibliothèque à installer.

Ce qu'il contrôle :
- R4 : deux périodes ; dans chacune, le nombre de pas joués dont la trame précédente montre un ballon « tenu »
  ou « libre » vaut exactement « match.jeu_effectif_par_periode » (lu dans jeu/donnees/reglages/agents.json),
  et la période s'arrête à ce pas ; la somme des intervalles entre une « remise_en_jeu » et le « ballon_mort »
  suivant vaut deux fois cette valeur (la vérification écrite sous R4) ; rien après le second « fin_de_periode » ;
- R5 : le pas d'ouverture de la seconde période suit le « fin_de_periode » de la première ; aux deux ouvertures,
  quatre lignes au même pas, dans l'ordre ; A engage puis B ; les sens sont échangés ; chaque joueur est dans son
  camp ; le tireur est au centre et tient le ballon ; l'équipe qui n'engage pas est à « remise.distance_adverse »
  au moins du ballon ; la première passe de la période porte « remise » : « coup_d_envoi » ;
- aucune « anomalie_technique » dans le match.
Il affiche aussi, sans les juger, le score et le nombre de tirs : ce sont des constats pour l'Équilibrage.
"""
import json
import os
import sys

ECARTS = 0


def controle(nom, vrai, detail=""):
    global ECARTS
    if not vrai:
        ECARTS += 1
    print("%-9s %s%s" % ("CONFORME" if vrai else "ÉCART", nom, (" : " + detail) if detail else ""))


def main():
    if len(sys.argv) != 2:
        print("Il manque le chemin du journal. Exemple, depuis la racine du dépôt :\n"
              "  python3 specs/moteur-de-match/calculs/match_complet.py jeu/sorties/matchs/match-42.journal.jsonl")
        sys.exit(2)
    ici = os.path.dirname(os.path.abspath(__file__))
    reglages = json.load(open(os.path.join(ici, "..", "..", "..", "jeu", "donnees", "reglages", "agents.json"), encoding="utf-8"))["valeurs"]
    effectif = int(reglages["match.jeu_effectif_par_periode"]["valeur"])
    distance = float(reglages["remise.distance_adverse"]["valeur"])

    entete, trames, faits, fin = None, {}, [], None
    with open(sys.argv[1], encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            if d["type"] == "entete":
                entete = d
            elif d["type"] == "trame":
                trames[d["pas"]] = (d["ballon"]["etat"], d)
            elif d["type"] == "evenement":
                faits.append(d)
            elif d["type"] == "fin":
                fin = d
    print("Journal : %s, graine %s, moteur %s" % (sys.argv[1], entete["graine"], entete["moteur"]))
    if not trames:
        print("Ce journal n'a pas de positions (option --sans-positions) : rejoue le match sans cette option.")
        sys.exit(2)

    debuts = [e for e in faits if e["genre"] == "debut_de_periode"]
    fins = [e for e in faits if e["genre"] == "fin_de_periode"]
    controle("R4, deux périodes", len(debuts) == 2 and [e["issue"] for e in fins] == ["periode_1", "periode_2"])
    controle("R4, le match s'arrête au second « fin_de_periode »", faits[-1] is fins[-1] and fin["pas"] == fins[-1]["pas"] == max(trames),
             "dernier pas %d" % fin["pas"])
    controle("R5, la seconde période s'ouvre au pas qui suit la fin de la première", debuts[0]["pas"] == 0 and debuts[1]["pas"] == fins[0]["pas"] + 1,
             "fin au pas %d, ouverture au pas %d" % (fins[0]["pas"], debuts[1]["pas"]))

    for p in range(2):
        ouverture, cloture = debuts[p]["pas"], fins[p]["pas"]
        compte = sum(1 for pas in range(ouverture + 1, cloture + 1) if trames[pas - 1][0] in ("tenu", "libre"))
        controle("R4, période %d : %d pas de ballon en jeu, arrêt à ce pas" % (p + 1, effectif),
                 compte == effectif and trames[cloture - 1][0] in ("tenu", "libre"),
                 "compté %d ; %d pas joués dans la période" % (compte, cloture - ouverture))

        engagement = "AB"[p]
        sens_de_a = 1 if p == 0 else -1
        lignes = [e for e in faits if e["pas"] == ouverture]
        controle("R5, période %d : quatre lignes au pas d'ouverture, dans l'ordre" % (p + 1),
                 [e["genre"] for e in lignes] == ["debut_de_periode", "possession", "phase", "remise_en_jeu"])
        controle("R5, période %d : %s engage, sens échangés" % (p + 1, engagement),
                 lignes[0]["engagement"] == engagement and lignes[0]["sens"] == {"A": sens_de_a, "B": -sens_de_a}
                 and lignes[1]["equipe"] == engagement and lignes[-1]["equipe"] == engagement and lignes[-1]["sorte"] == "coup_d_envoi")
        trame = trames[ouverture][1]
        tireur = lignes[-1]["joueur"]
        dans_son_camp, loin, au_centre = True, True, 0
        for equipe, sens in (("A", sens_de_a), ("B", -sens_de_a)):
            for j in trame["joueurs"][equipe]:
                x, y = j["position"]
                if sens * x > 0:
                    dans_son_camp = False
                if equipe != engagement and (x * x + y * y) ** 0.5 < distance - 0.01:
                    loin = False
                if equipe == engagement and (x, y) == (0, 0):
                    au_centre += 1 if j["numero"] == tireur else 99
        controle("R5, période %d : vingt-deux joueurs, chacun dans son camp" % (p + 1),
                 dans_son_camp and len(trame["joueurs"]["A"]) == 11 and len(trame["joueurs"]["B"]) == 11)
        controle("R5, période %d : le tireur (n° %d) seul au centre, ballon tenu par lui" % (p + 1, tireur),
                 au_centre == 1 and trame["ballon"]["etat"] == "tenu" and trame["ballon"]["porteur"] == {"equipe": engagement, "numero": tireur})
        controle("R66, période %d : l'équipe qui n'engage pas à %.2f m au moins du ballon" % (p + 1, distance), loin)
        passes = sorted((e for e in faits if e["genre"] == "passe" and e["pas"] > ouverture), key=lambda e: e["pas"])
        controle("R5, période %d : la première passe est le coup d'envoi, au premier pas joué" % (p + 1),
                 passes[0]["remise"] == "coup_d_envoi" and passes[0]["pas"] == ouverture + 1 and passes[0]["joueur"] == tireur)

    # La vérification écrite sous R4 : somme des intervalles « remise_en_jeu » → « ballon_mort » suivant.
    # Le journal n'est pas trié par pas (une frappe est écrite à son issue) : on trie ces deux genres-là.
    bornes = sorted((e["pas"], 0 if e["genre"] == "remise_en_jeu" else 1) for e in faits if e["genre"] in ("remise_en_jeu", "ballon_mort"))
    somme, depuis = 0, None
    for pas, genre in bornes:
        if genre == 0 and depuis is None:
            depuis = pas
        elif genre == 1 and depuis is not None:
            somme += pas - depuis
            depuis = None
    controle("R4, somme des intervalles remise → ballon mort = 2 × %d" % effectif, somme == 2 * effectif, "somme %d" % somme)

    anomalies = sum(1 for e in faits if e["genre"] == "anomalie_technique")
    controle("Aucune anomalie technique", anomalies == 0, "%d" % anomalies)

    buts = {"A": 0, "B": 0}
    for e in faits:
        if e["genre"] == "but":
            buts[e["pour"]] += 1
    tirs = sum(1 for e in faits if e["genre"] == "tir")
    print("CONSTAT   (non jugé ici, pour l'Équilibrage) : score A %d, B %d ; %d tirs ; %d passes ; %.1f minutes de terrain"
          % (buts["A"], buts["B"], tirs, sum(1 for e in faits if e["genre"] == "passe"), fin["pas"] / 600.0))

    if ECARTS:
        print("RÉSULTAT : %d écart(s). Copie tout cet affichage et donne-le au CEO." % ECARTS)
        sys.exit(1)
    print("RÉSULTAT : aucun écart")


if __name__ == "__main__":
    main()
