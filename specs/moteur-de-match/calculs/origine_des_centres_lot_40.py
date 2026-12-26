#!/usr/bin/env python3
"""Lot 40 : d'où viennent les centres du moteur ? (journal + notes du porteur d'un match, par équipe et par match)

Usage : python3 -I specs/moteur-de-match/calculs/origine_des_centres_lot_40.py match-1 [match-2 ...]
        (chaque argument est le chemin du match SANS suffixe : « .journal.jsonl » et « .decisions.jsonl » sont lus à côté)

Un « centre » est une ligne « centre » du journal (remise « non » : hors corner et coup franc). On le rattache à la décision du même pas, du même joueur
(« pas » des notes du porteur = pas des événements du journal). Ce que le programme dit, par centre :
  - l'option que le porteur a choisie (« centre » : R43 ; « passe_sol » ou « passe_lobee » : un centre de l'ailier, R223, qui transforme la passe en centre) ;
  - le côté : |y| du porteur ; le tiers : le x vu du sens d'attaque (la ligne de but attaquée à 52,5) ; la pression ;
  - ce qu'il avait d'autre : la meilleure passe au sol notée qui n'est pas un centre (p, fermeture, gain vers le but) ; si une passe sûre (p >= 0,7)
    existait ; si une conduite ou la temporisation avait une note proche ; sa note sans bruit comparée à celle du centre.
  - l'issue (reçu, contré, intercepté, hors du terrain...).
Aucune cible, aucun jugement : des comptes, recalculables.
"""
import json
import sys
from collections import Counter


def lire(chemin):
    sens = {}
    centres = {}
    passes = 0
    with open(chemin + ".journal.jsonl", encoding="utf-8") as f:
        for ligne in f:
            if not ligne.startswith('{"type":"evenement"'):
                continue
            e = json.loads(ligne)
            g = e["genre"]
            if g == "debut_de_periode":
                sens[e["pas"]] = e["sens"]
            elif g == "centre" and e.get("remise") == "non":
                centres[(e["pas"], e["equipe"], e["joueur"])] = e
            elif g == "passe" and e.get("remise") == "non":
                passes += 1
    return sens, centres, passes


def sens_a(sens_par_periode, pas):
    s = None
    for p in sorted(sens_par_periode):
        if p <= pas:
            s = sens_par_periode[p]
    return s


def main(chemins):
    c = Counter()
    n_centres = 0
    detail = []
    for chemin in chemins:
        sens, centres, _ = lire(chemin)
        # sens[pas] = {"A": 1 ou -1, "B": ...} : le sens d'attaque de chaque équipe dans la période qui commence à ce pas.
        with open(chemin + ".decisions.jsonl", encoding="utf-8") as f:
            for ligne in f:
                d = json.loads(ligne)
                if d.get("genre") != "decision":
                    continue
                cle = (d["pas"], d["equipe"], d["numero"])
                if cle not in centres:
                    continue
                e = centres[cle]
                n_centres += 1
                sens_eq = sens_a(sens, d["pas"])[d["equipe"]]
                x, y = d["position"]
                u = 52.5 + sens_eq * x            # distance à sa propre ligne de but
                reste = 105.0 - u                 # distance à la ligne de but attaquée
                opts = d["options"]
                choisie = d["choix"]
                c["total"] += 1
                c["choix=" + str(choisie)] += 1
                c["issue=" + e["issue"]] += 1
                c["cote=" + ("|y| >= 20" if abs(y) >= 20 else ("10 <= |y| < 20" if abs(y) >= 10 else "|y| < 10"))] += 1
                c["tiers=" + ("reste <= 17,5 m" if reste <= 17.5 else ("reste <= 35 m" if reste <= 35 else "reste > 35 m"))] += 1
                c["pression=" + ("0" if d["pression"] == 0 else ("<= 0,5" if d["pression"] <= 0.5 else "> 0,5"))] += 1
                passes = [o for o in opts if o["option"] in ("passe_sol", "passe_lobee")]
                sures = [o for o in passes if o["p"] >= 0.7 and o["longueur_m"] <= 25]
                if sures:
                    c["une passe sure (p >= 0,7, <= 25 m) existait"] += 1
                libres = [o for o in passes if o.get("fermeture") is not None and o["fermeture"] == 0 and o["p"] >= 0.5]
                if libres:
                    c["une passe a ligne ouverte (f = 0, p >= 0,5) existait"] += 1
                if choisie == "centre":
                    cen = [o for o in opts if o["option"] == "centre"][0]
                    c["centre R43 : sa reussite estimee p < 0,3"] += cen["p"] < 0.3
                    c["centre R43 : sa reussite estimee 0,3 <= p < 0,5"] += 0.3 <= cen["p"] < 0.5
                    c["centre R43 : sa reussite estimee p >= 0,5"] += cen["p"] >= 0.5
                    autres = [o for o in opts if o["option"] != "centre"]
                    if autres:
                        meilleure = max(autres, key=lambda o: o["note_sans_bruit"])
                        c["centre R43 : meilleure autre option = " + meilleure["option"]] += 1
                        c["centre R43 : ecart de note (centre - meilleure autre) <= 0,002"] += (cen["note_sans_bruit"] - meilleure["note_sans_bruit"]) <= 0.002
                    detail.append((chemin, d["pas"], d["equipe"], d["numero"], round(x, 1), round(y, 1), d["pression"], cen["p"], len(sures), e["issue"]))
                else:
                    c["centre de l'ailier (R223) : passe transformee"] += 1
                    ch = [o for o in opts if o["option"] == choisie and o["cible"] == d["choix_cible"]]
                    sol = [o for o in opts if o["option"] == "passe_sol" and o["cible"] == d["choix_cible"]]
                    if ch and choisie == "passe_lobee":
                        c["lobee-centre : sa reussite estimee p < 0,5"] += ch[0]["p"] < 0.5
                        c["lobee-centre : sa reussite estimee 0,5 <= p < 0,7"] += 0.5 <= ch[0]["p"] < 0.7
                        c["lobee-centre : sa reussite estimee p >= 0,7"] += ch[0]["p"] >= 0.7
                        if sol:
                            c["lobee-centre : la passe au sol vers le meme receveur existe"] += 1
                            c["lobee-centre : ... sa ligne est coupee (f >= 0,5)"] += sol[0]["fermeture"] >= 0.5
                            c["lobee-centre : ... sa ligne est ouverte (f = 0)"] += sol[0]["fermeture"] == 0.0
                            c["lobee-centre : ... et elle a une reussite estimee plus haute que la lobee"] += sol[0]["p"] > ch[0]["p"]
                        else:
                            c["lobee-centre : pas de passe au sol vers ce receveur (R236 l'ecarte ou la distance)"] += 1
                    ordre = sorted(opts, key=lambda o: -o["note_sans_bruit"])
                    c["centre de l'ailier : option la mieux notee = le choix"] += ordre[0]["option"] == choisie and ordre[0].get("cible") == d["choix_cible"]
    print(f"# Origine des centres ({len(chemins)} matchs, {n_centres} centres du jeu, soit {n_centres / (2 * len(chemins)):.2f} par equipe et par match)\n")
    for k in sorted(c):
        v = c[k]
        print(f"{k} : {v} ({100 * v / max(n_centres, 1):.1f} % des centres)" if k != "total" else f"total : {v}")


if __name__ == "__main__":
    main(sys.argv[1:])
