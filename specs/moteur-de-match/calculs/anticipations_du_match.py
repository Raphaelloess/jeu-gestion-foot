# -*- coding: utf-8 -*-
"""
Relevé des anticipations d'un match (R104, R105, tâche 2.2i, 2026-12-14). Un SIGNAL à lire, jamais une cible :
aucun de ces nombres n'a de repère réel (recherche/tactique/07-anticiper-la-passe.md, question 3).

Usage : python3 specs/moteur-de-match/calculs/anticipations_du_match.py jeu/sorties/matchs/match-42.journal.jsonl

Il lit le journal d'un match (./simu match --graine 42) et compte :
- les événements « anticipation » par issue (juste, fausse, interrompue) et par cause (evidente, intuition) ;
- pour les anticipations justes, qui a touché la passe attendue le premier (le défenseur parti, un autre adversaire,
  le receveur, personne) et si le défenseur parti a pris le ballon (contrôle réussi) ;
- pour les fausses, ce que le porteur a fait à la place, et de combien le défenseur s'est éloigné de sa place ;
- les buts, les tirs, les passes et les prises de balle du match, pour comparer avec le match d'avant la tâche.
Les intervalles à 95 % sont ceux de Wilson.
"""
import json
import sys
from collections import Counter


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = (p + z * z / (2 * n)) / d
    h = z * ((p * (1 - p) / n + z * z / (4 * n * n)) ** 0.5) / d
    return (max(0.0, c - h), min(1.0, c + h))


def pct(k, n):
    if n == 0:
        return "0 sur 0"
    bas, haut = wilson(k, n)
    return ("%d sur %d (%.1f %% ; Wilson 95 %% : %.1f à %.1f %%)" % (k, n, 100.0 * k / n, 100 * bas, 100 * haut)).replace(".", ",")


def main():
    if len(sys.argv) != 2:
        print("Usage : python3 anticipations_du_match.py <journal.jsonl>")
        return 2
    evenements, trames = [], {}
    with open(sys.argv[1], encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            if d["type"] == "evenement":
                evenements.append(d)
            elif d["type"] == "trame":
                trames[d["pas"]] = d
    genres = Counter(e["genre"] for e in evenements)
    prises = Counter(e.get("issue") for e in evenements if e["genre"] == "possession")
    print("Match : %d buts, %d tirs, %d passes ; prises de balle : %s"
          % (genres.get("but", 0), genres.get("tir", 0), genres.get("passe", 0),
             ", ".join("%s %d" % (k, v) for k, v in prises.most_common())))

    anticipations = [e for e in evenements if e["genre"] == "anticipation"]
    n = len(anticipations)
    print("Anticipations (une ligne par défenseur parti avant la passe) : %d" % n)
    if n == 0:
        print("  aucune : la règle est éteinte, ou personne n'est parti.")
        return 0
    issues = Counter(e["issue"] for e in anticipations)
    causes = Counter(e["cause"] for e in anticipations)
    croise = Counter((e["cause"], e["issue"]) for e in anticipations)
    print("  par issue : juste %d ; fausse %d ; interrompue %d" % (issues["juste"], issues["fausse"], issues["interrompue"]))
    print("  par cause : evidente %d ; intuition %d" % (causes["evidente"], causes["intuition"]))
    for cause in ("evidente", "intuition"):
        jugees = croise[(cause, "juste")] + croise[(cause, "fausse")]
        print("    %s : juste %d ; fausse %d ; interrompue %d ; part fausse parmi les jugées : %s"
              % (cause, croise[(cause, "juste")], croise[(cause, "fausse")], croise[(cause, "interrompue")],
                 pct(croise[(cause, "fausse")], jugees)))
    jugees = issues["juste"] + issues["fausse"]
    print("  part fausse parmi les jugées : %s" % pct(issues["fausse"], jugees))
    equipes = Counter(e["equipe"] for e in anticipations)
    print("  par équipe : A %d ; B %d" % (equipes["A"], equipes["B"]))

    # Les passes au sol, pour retrouver celle qu'une anticipation juste attendait.
    passes = [e for e in evenements if e["genre"] == "passe" and e.get("trajectoire") == "sol"]
    controles = [e for e in evenements if e["genre"] == "controle"]
    qui = Counter()
    prises_par_lui = 0
    for a in (e for e in anticipations if e["issue"] == "juste"):
        attendue = None
        for p in passes:
            if p["equipe"] != a["equipe"] and p.get("vise") == a["receveur"] and a["pas"] < p["pas"] <= a["pas_fin"]:
                attendue = p
                break
        if attendue is None:
            qui["passe introuvable"] += 1
            continue
        t = attendue.get("touche_par")
        if t is None:
            qui["personne (sortie, hors-jeu, fin)"] += 1
        elif t["equipe"] == a["equipe"] and t["numero"] == a["joueur"]:
            qui["le défenseur parti"] += 1
            if any(c["equipe"] == a["equipe"] and c["joueur"] == a["joueur"] and c["pas"] == attendue["pas_fin"] and c["issue"] == "reussi" for c in controles):
                prises_par_lui += 1
        elif t["equipe"] == a["equipe"]:
            qui["un autre adversaire"] += 1
        else:
            qui["le receveur ou un partenaire"] += 1
    print("  anticipations justes, premier joueur à toucher la passe attendue : %s"
          % " ; ".join("%s %d" % (k, v) for k, v in qui.most_common()))
    print("    le défenseur parti a pris le ballon (contrôle réussi) : %s" % pct(prises_par_lui, issues["juste"]))

    # Les fausses : ce que le porteur a fait pendant la marque, et l'éloignement du défenseur à la chute de la marque.
    a_la_place = Counter()
    eloignements = []
    for a in (e for e in anticipations if e["issue"] == "fausse"):
        autre = "A" if a["equipe"] == "B" else "B"
        gestes = [e["genre"] + ((" " + e.get("trajectoire", "")) if e["genre"] == "passe" else "")
                  for e in evenements
                  if e["genre"] in ("passe", "tir", "centre", "degagement", "conduite") and e.get("equipe") == autre and a["pas"] < e["pas"] < a["pas_fin"]]
        a_la_place[gestes[0] if gestes else "rien (il garde le ballon)"] += 1
        fin = trames.get(a["pas_fin"] - 1)
        if fin is not None:
            for j in fin["joueurs"][a["equipe"]]:
                if j["numero"] == a["joueur"]:
                    dx, dy = j["position"][0] - a["position"][0], j["position"][1] - a["position"][1]
                    eloignements.append((dx * dx + dy * dy) ** 0.5)
    if issues["fausse"]:
        print("  anticipations fausses, premier geste du camp du porteur pendant la marque : %s"
              % " ; ".join("%s %d" % (k, v) for k, v in a_la_place.most_common()))
        if eloignements:
            print(("    éloignement du défenseur de sa place de départ quand la marque tombe : %.2f m en moyenne, %.2f m au plus"
                   % (sum(eloignements) / len(eloignements), max(eloignements))).replace(".", ","))
    durees = [a["pas_fin"] - a["pas"] for a in anticipations]
    print(("  durée d'une marque : %.1f pas en moyenne" % (sum(durees) / len(durees))).replace(".", ","))
    return 0


if __name__ == "__main__":
    sys.exit(main())
