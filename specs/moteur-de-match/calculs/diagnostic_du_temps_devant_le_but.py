#!/usr/bin/env python3
"""Combien de temps le porteur attend-il devant le but, et que choisit-il quand il pourrait jouer ou tirer ? (lot 35)

Usage : python3 -I specs/moteur-de-match/calculs/diagnostic_du_temps_devant_le_but.py [--csv sortie.csv] nom=match-1.decisions.jsonl [nom=match-2... ]
(fichiers fabriqués par « ./simu match --graine N --lots <liste> --notes-du-porteur » depuis jeu/ ; les fichiers d'un même nom se cumulent.)

Une « possession » est la suite des décisions d'un même porteur depuis l'obtention du ballon (équipe, numéro, pas d'obtention). Un pas dure
un dixième de seconde ; le porteur décide au pas 2 de sa possession (controle.delai) puis tous les 5 pas (decision.periode).
Le tiers offensif est la définition de diagnostic_du_tiers_offensif.py : abscisse, vue de son but, d'au moins 2/3 de la longueur. Le sens
d'attaque est celui de l'option « conduite_but » de la décision (elle vise le but adverse), comme dans ce script.

Ce que le programme compte, pour chaque nom (seules les décisions du jeu, cas « jeu », sauf pour les durées) :
 1. La durée de possession à la décision où le porteur joue (passe, tir, centre, dégagement), en secondes : tout le terrain et le tiers offensif ;
    repère réel : 2,49 s en moyenne, tous gestes et tout le terrain (recherche/statistiques/08, fait 1 : 95 matchs, J1 League).
    Les possessions qui finissent sans geste (le ballon est pris pendant une conduite ou une attente) n'ont pas de durée connue : comptées à part.
 2. Dans le tiers offensif : la part de chaque choix parmi les décisions du jeu ; le temps passé dans le tiers offensif avant de jouer.
 3. Quand un partenaire est démarqué devant (une passe au sol de 70 % de réussite attendue ou plus, qui gagne plus de 10 m, dont le receveur a
    un adversaire à 5 m ou plus), ou en profondeur (gain de 20 m ou plus, 50 % ou plus de réussite attendue, adversaire à 5 m ou plus) :
    la part de décisions où le porteur joue une passe vers l'avant ; le tir ou le centre ; une temporisation ; une conduite.
 4. Quand un tir est possible à moins de 18 m (l'option « tir » est notée et le but est à moins de 18 m du porteur) : la part de décisions où il tire,
    et la chance brute de l'option (colonne « p ») ; le même compte à moins de 11 m.
 5. Par possession (et non par décision : un porteur décide toutes les demi-secondes, une attente de deux secondes fait quatre décisions) : à la
    première décision du tiers offensif où une occasion existe (partenaire démarqué devant, ou tir à moins de 18 m avec une chance brute d'au moins
    0,10), le délai jusqu'au geste, et ce que le geste est. Une possession sans geste final (ballon pris) est comptée à part.
 6. Le nombre de temporisations de chaque possession dans le tiers offensif (une temporisation dure une décision, 0,5 s).
 7. Les temporisations choisies dans le tiers offensif : la composante qui les note (« attente » : N* de R144, la meilleure passe dans une demi-seconde,
    dépasse la valeur de rester), et, pour celles qui attendent le démarquage, N* contre la meilleure passe notée à la décision suivante (0,5 s plus tard).
"""
import csv
import json
import sys
from collections import Counter, defaultdict

LONGUEUR = 105.0
GESTES = ("passe_sol", "passe_lobee", "tir", "centre", "degagement")
# Les seuils de R244 et R245 (lot 35), les mêmes que donnees/reglages/agents.json : « occasion.* » et « passe_sure.* ».
DEMARQUE = 4.0        # occasion.demarque_min : un adversaire à moins de 4 m du receveur ne le laisse pas libre (Jordet : le regard se stabilise vers 4 m)
GAIN_MIN = 10.0       # occasion.gain_min : la borne de la classe « avant » des passes réelles (Wyscout, fiche 10)
PARI = 0.70           # passe_sure.pari
LONGUEUR_MAX = 25.0   # passe_sure.longueur_max
TIR_DISTANCE = 18.0   # occasion.tir_distance_max : la borne de la zone « 11 à 18 m » (fiche 09c)
TIR_CHANCE = 0.113    # occasion.tir_chance_min : les buts par tir de la zone 11 à 18 m (fiche 09c)


def sens_de(d):
    for o in d["options"]:
        if o["option"] == "conduite_but":
            return 1 if o["point"][0] - d["position"][0] > 0 else -1
    return None


def classe(choix):
    if choix in ("conduite_but", "conduite_droite", "conduite_gauche", "conduite_aile"):
        return "conduite"
    return choix or "rien"


def lire(chemin, c, durees):
    possessions = defaultdict(list)
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            if d.get("genre") != "decision":
                continue
            debut = d["pas"] + 1 - d["possession_pas"]
            possessions[(d["equipe"], d["numero"], debut)].append(d)
    for (_equipe, _numero, _debut), decisions in possessions.items():
        decisions.sort(key=lambda d: d["pas"])
        entree = None
        occasion = {}   # nom de l'occasion -> (pas de la première décision où elle existe)
        temporisations = 0
        dans_le_tiers = False
        for d in decisions:
            if d.get("cas") != "jeu":
                continue
            sens = sens_de(d)
            if sens is None:
                continue
            u = d["position"][0] * sens + 52.5
            offensif = u >= LONGUEUR * 2.0 / 3.0
            choix = d.get("choix")
            joue = choix in GESTES
            # durée de possession à la décision où il joue
            if joue:
                durees["tout le terrain"].append(d["possession_pas"] / 10.0)
                if offensif:
                    durees["tiers offensif"].append(d["possession_pas"] / 10.0)
                    if entree is not None:
                        durees["dans le tiers offensif (depuis l'entrée)"].append((d["pas"] - entree) / 10.0)
                    else:
                        durees["dans le tiers offensif (depuis l'entrée)"].append(0.0)
            if offensif and entree is None:
                entree = d["pas"]
            if not offensif:
                entree = None
            if not offensif:
                continue
            c["decisions du jeu dans le tiers offensif"] += 1
            dans_le_tiers = True
            if d.get("choix") == "temporisation":
                temporisations += 1
            cl = classe(choix)
            if choix in ("passe_sol", "passe_lobee"):
                cible = next((o for o in d["options"] if o["option"] == choix and o.get("cible") == d.get("choix_cible")), None)
                gain = (cible["point"][0] - d["position"][0]) * sens if cible else 0.0
                cl += " avant" if gain > 10 else (" arrière" if gain < -10 else " latérale")
            c["choix : " + cl] += 1
            # la temporisation, et N* contre la passe de la décision suivante
            if choix == "temporisation":
                t = next((o for o in d["options"] if o["option"] == "temporisation"), None)
                if t is not None:
                    c["temporisation : composante " + str(t.get("composante"))] += 1
                    suivante = next((x for x in decisions if x["pas"] == d["pas"] + 5), None)
                    if t.get("composante") == "attente" and t.get("n_etoile") is not None and suivante is not None and suivante.get("cas") == "jeu":
                        notes = [o["note_sans_bruit"] for o in suivante["options"] if o["option"] in ("passe_sol", "passe_lobee")]
                        if notes:
                            c["attente : paires N* / meilleure passe suivante"] += 1
                            c["  somme de N* (millionièmes)"] += int(round(t["n_etoile"] * 1e6))
                            c["  somme de la meilleure passe suivante (millionièmes)"] += int(round(max(notes) * 1e6))
                            if max(notes) < t["n_etoile"]:
                                c["  dont la passe suivante est sous N*"] += 1
            # les cas de R244 et R245 : la temporisation retenue alors qu'une passe sûre devant, ou un tir, existe
            if choix == "temporisation":
                passes = [o for o in d["options"] if o["option"] == "passe_sol" and (o["point"][0] - d["position"][0]) * sens >= GAIN_MIN
                          and o["p"] >= PARI and o["longueur_m"] <= LONGUEUR_MAX and (o.get("adv_receveur_m") or 0.0) >= DEMARQUE]
                tir_o = next((o for o in d["options"] if o["option"] == "tir"), None)
                du_but = 52.5 - d["position"][0] * sens
                distance_but = (du_but * du_but + d["position"][1] ** 2) ** 0.5
                tir_ok = tir_o is not None and distance_but <= TIR_DISTANCE and tir_o["p"] >= TIR_CHANCE
                if passes:
                    c["R244 : temporisations retenues avec une passe sûre devant"] += 1
                if tir_ok:
                    c["R245 : temporisations retenues avec un tir à 18 m ou moins, chance 0,113 ou plus"] += 1
                if passes or tir_ok:
                    c["R244 ou R245 : temporisations retenues avec l'une ou l'autre"] += 1
            # partenaire démarqué devant ou en profondeur
            avants = [o for o in d["options"] if o["option"] == "passe_sol" and (o["point"][0] - d["position"][0]) * sens > 10
                      and o["p"] >= 0.70 and (o.get("adv_receveur_m") or 0.0) >= DEMARQUE]
            profonds = [o for o in d["options"] if o["option"] == "passe_sol" and (o["point"][0] - d["position"][0]) * sens >= 20
                        and o["p"] >= 0.50 and (o.get("adv_receveur_m") or 0.0) >= DEMARQUE]
            for nom, liste in (("démarqué devant", avants), ("en profondeur", profonds)):
                if not liste:
                    continue
                occasion.setdefault(nom, d["pas"])
                c[nom + " : décisions"] += 1
                if choix in ("passe_sol", "passe_lobee") and cl.endswith("avant"):
                    c[nom + " : il joue une passe avant"] += 1
                elif choix in ("tir", "centre"):
                    c[nom + " : il tire ou centre"] += 1
                elif choix == "temporisation":
                    c[nom + " : il temporise"] += 1
                elif classe(choix) == "conduite":
                    c[nom + " : il conduit"] += 1
                else:
                    c[nom + " : autre"] += 1
            # tir possible à moins de 18 m
            tir = next((o for o in d["options"] if o["option"] == "tir"), None)
            if tir is not None:
                du = 105.0 / 2.0 - d["position"][0] * sens
                dist = (du * du + d["position"][1] ** 2) ** 0.5
                if dist < 11.0:
                    c["tir possible à moins de 11 m : décisions"] += 1
                    if choix == "tir":
                        c["  à moins de 11 m, dont il tire"] += 1
                if dist < 18.0:
                    if tir["p"] >= 0.10:
                        occasion.setdefault("tir à moins de 18 m, chance 0,10 ou plus", d["pas"])
                    c["tir possible à moins de 18 m : décisions"] += 1
                    c["  somme des chances brutes p (×1000)"] += int(round(tir["p"] * 1000))
                    if choix == "tir":
                        c["  dont il tire"] += 1
                    elif choix == "temporisation":
                        c["  dont il temporise"] += 1
                    elif classe(choix) == "conduite":
                        c["  dont il conduit"] += 1
                    elif choix in ("passe_sol", "passe_lobee"):
                        c["  dont il passe"] += 1
                    else:
                        c["  dont autre"] += 1
                    if tir["p"] >= 0.10:
                        c["  chance brute p de 0,10 ou plus : décisions"] += 1
                        if choix == "tir":
                            c["  chance brute p de 0,10 ou plus : il tire"] += 1
                        elif choix == "temporisation":
                            c["  chance brute p de 0,10 ou plus : il temporise"] += 1
                        elif classe(choix) == "conduite":
                            c["  chance brute p de 0,10 ou plus : il conduit"] += 1
        if dans_le_tiers:
            c["possessions passées par le tiers offensif"] += 1
            c["  dont avec " + (str(temporisations) if temporisations < 4 else "4 ou plus") + " temporisation(s) dans le tiers"] += 1
        # le délai de la première occasion au geste, par possession
        geste = next((d for d in decisions if d.get("cas") == "jeu" and d.get("choix") in GESTES), None)
        for nom, pas in occasion.items():
            c["occasion « " + nom + " » : possessions"] += 1
            if geste is None or geste["pas"] < pas:
                c["  " + nom + " : sans geste (ballon pris)"] += 1
                continue
            delai = (geste["pas"] - pas) / 10.0
            c["  " + nom + " : geste en 2 s ou moins"] += 1 if delai <= 2.0 else 0
            c["  " + nom + " : geste en 1 s ou moins"] += 1 if delai <= 1.0 else 0
            c["  " + nom + " : délai total (dixièmes de seconde)"] += int(round(delai * 10))
            choix = geste["choix"]
            if choix == "tir":
                c["  " + nom + " : le geste est un tir"] += 1
            elif choix in ("passe_sol", "passe_lobee"):
                sg = sens_de(geste)
                cible = next((o for o in geste["options"] if o["option"] == choix and o.get("cible") == geste.get("choix_cible")), None)
                gain = (cible["point"][0] - geste["position"][0]) * sg if cible and sg else 0.0
                c["  " + nom + " : le geste est une passe " + ("avant" if gain > 10 else ("arrière" if gain < -10 else "latérale"))] += 1
            else:
                c["  " + nom + " : le geste est " + choix] += 1
        # possessions finies sans geste
        dernier = decisions[-1]
        if dernier.get("cas") == "jeu":
            if dernier.get("choix") in GESTES:
                c["possessions finies par un geste"] += 1
            else:
                c["possessions sans geste final (ballon pris pendant une conduite ou une attente)"] += 1


def stats(v):
    if not v:
        return "0 cas"
    v = sorted(v)
    n = len(v)
    return f"{n} gestes ; moyenne {sum(v) / n:.2f} s ; médiane {v[n // 2]:.2f} s ; 90e centile {v[min(n - 1, int(n * 0.9))]:.2f} s"


def main(args):
    sortie = None
    if args and args[0] == "--csv":
        sortie = args[1]
        args = args[2:]
    par_nom = {}
    duree_par_nom = {}
    for a in args:
        nom, chemin = a.split("=", 1)
        c = par_nom.setdefault(nom, Counter())
        dd = duree_par_nom.setdefault(nom, defaultdict(list))
        lire(chemin, c, dd)
    cles = []
    for c in par_nom.values():
        for k in c:
            if k not in cles:
                cles.append(k)
    lignes = [["mesure"] + list(par_nom)]
    for k in cles:
        lignes.append([k] + [str(c.get(k, 0)) for c in par_nom.values()])
    for qui in ("tout le terrain", "tiers offensif", "dans le tiers offensif (depuis l'entrée)"):
        lignes.append(["durée de possession au geste : " + qui] + [stats(duree_par_nom[n][qui]) for n in par_nom])
    print("| " + " | ".join(lignes[0]) + " |\n|---|" + "---|" * len(par_nom))
    for l in lignes[1:]:
        print("| " + " | ".join(l) + " |")
    if sortie:
        with open(sortie, "w", newline="", encoding="utf-8") as f:
            csv.writer(f, delimiter=";").writerows(lignes)


if __name__ == "__main__":
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    main(sys.argv[1:])
