#!/usr/bin/env python3
"""Lot 62 : l'horizon sur lequel le porteur juge le duel de sa conduite, mesuré sur les notes du porteur et les journaux. Rien ici ne touche au moteur.

  python3 -I specs/moteur-de-match/calculs/horizon_du_duel_lot_62.py horizon JOURNAL:DECISIONS [JOURNAL:DECISIONS ...]
  python3 -I specs/moteur-de-match/calculs/horizon_du_duel_lot_62.py notes DECISIONS [DECISIONS ...]   (seulement les fichiers de notes d'une configuration AVEC R294 ou R295 : champs « long_* »)

JOURNAL et DECISIONS sont ceux de « ./simu match --graine N --lots ... --notes-du-porteur » (sorties/matchs/match-N.journal.jsonl et match-N.decisions.jsonl).

Définitions (écrites avant les chiffres, les mêmes partout) :
 - une décision « de jeu » est une ligne « cas = jeu » des notes du porteur ; une « option de conduite » est une option « conduite_but », « conduite_droite », « conduite_gauche » ou « conduite_aile » ;
 - l'« horizon » d'une option de conduite est le nombre de pas que la Décision déroule pour la prévoir : « t_d » × 10 (le pas où elle pose le porteur en D, ou celui où un corps l'arrête, au plus 30) ;
 - « tacle prévu » : le champ « tacle_au_pas » n'est pas nul ; son pas est celui du tacle (1 à 30) ; la « période de décision » est decision.periode = 5 pas, l'intervalle entre deux décisions du porteur (le moteur redécide tous les 5 pas) ;
 - la « vitesse du porteur » à la décision est celle des deux trames qui précèdent le pas de la décision (la photo lue est la trame du pas d'avant), en m/s ;
 - la conduite « retenue » est celle que la décision choisit (champ « choix » : le nom de l'option) ;
 - mode « notes » : avec R294 ou R295 allumée, une option de conduite dont la fenêtre a écarté un tacle porte « long_tacle_au_pas », « long_pdef » et « long_perte » : le premier tacle du duel prévu SANS la règle (à la même décision, même état).
   La note d'une conduite est p × V − w × (1 − p) × Qadv + bonus, avec p = 1 − perte, V le champ « q », Qadv le champ « q_adv » et w = « decision.poids_risque » (LePorteurDecide.cs, NoteEnBut) : elle est linéaire en la perte ;
   la note « longue » (sans la règle, avant bruit) vaut donc note_sans_bruit + (perte − long_perte) × (q + w × q_adv), et la note bruitée longue ajoute le même bruit. Le programme vérifie d'abord cette formule sur les options sans « long_* »
   (écart entre la note lue et p × q − w × (1 − p) × q_adv).
"""
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import conduite_avec_ballon_lot_60 as c  # noqa: E402

PERIODE = 5
TRANCHES_HORIZON = ((1, 5), (6, 10), (11, 15), (16, 20), (21, 29), (30, 30))
VITESSES = (("< 2 m/s", 0.0, 2.0), ("2 à 4 m/s", 2.0, 4.0), ("4 à 5,6 m/s", 4.0, 5.6), ("5,6 m/s ou plus", 5.6, 99.0))


def nom_de_tranche(a, b):
    return "%d à %d" % (a, b) if a != b else "%d (borne)" % a


def tranche(h):
    for a, b in TRANCHES_HORIZON:
        if a <= h <= b:
            return nom_de_tranche(a, b)
    return "autre"


def classe_de_vitesse(v):
    for nom, a, b in VITESSES:
        if a <= v < b:
            return nom
    return VITESSES[-1][0]


def est_conduite(nom):
    return nom is not None and nom.startswith("conduite")


def pct(a, b):
    return 0.0 if b == 0 else 100.0 * a / b


def horizon(args):
    matchs = c.charger_tout(args)
    n = 0
    par_tranche = {}
    tacles = []            # (pas du tacle, horizon)
    par_vitesse = {}       # classe -> [options, tacle prévu, tacle après 5, somme des horizons, retenues, retenues avec tacle prévu]
    decisions = 0
    for m in matchs:
        for cle, liste in m["decisions"].items():
            for d in liste:
                p = d["pas"]
                v = c.vitesse(m, p - 1, cle)
                classe = classe_de_vitesse(v) if v is not None else None
                decisions += 1
                for o in d["options"]:
                    if not est_conduite(o["option"]) or o.get("t_d") is None:
                        continue
                    h = int(round(o["t_d"] * 10.0))
                    n += 1
                    t = tranche(h)
                    par_tranche[t] = par_tranche.get(t, 0) + 1
                    k = o.get("tacle_au_pas")
                    if k is not None:
                        tacles.append((k, h))
                    if classe is not None:
                        ligne = par_vitesse.setdefault(classe, [0, 0, 0, 0, 0, 0])
                        ligne[0] += 1
                        ligne[3] += h
                        if k is not None:
                            ligne[1] += 1
                            if k > PERIODE:
                                ligne[2] += 1
                        if d["choix"] == o["option"]:
                            ligne[4] += 1
                            if k is not None:
                                ligne[5] += 1
    print("%d match(s) ; %d décisions de jeu ; %d options de conduite avec un horizon" % (len(matchs), decisions, n))
    print("Horizon prévu (pas) des options de conduite : " + " ; ".join("%s : %.1f %%" % (nom_de_tranche(a, b), pct(par_tranche.get(nom_de_tranche(a, b), 0), n)) for a, b in TRANCHES_HORIZON))
    moy = sum(h for _, h in tacles) / max(1, len(tacles))
    print("Tacle prévu : %d options sur %d (%.1f %%) ; pas du tacle : au plus 5 : %.1f %% ; 6 à 10 : %.1f %% ; 11 à 15 : %.1f %% ; 16 et plus : %.1f %% (des options avec tacle prévu) ; horizon moyen de ces options %.1f pas"
          % (len(tacles), n, pct(len(tacles), n), pct(sum(1 for k, _ in tacles if k <= 5), len(tacles)), pct(sum(1 for k, _ in tacles if 6 <= k <= 10), len(tacles)),
             pct(sum(1 for k, _ in tacles if 11 <= k <= 15), len(tacles)), pct(sum(1 for k, _ in tacles if k >= 16), len(tacles)), moy))
    print("  tacle prévu APRÈS la période de décision (pas > 5) : %.1f %% de toutes les options de conduite (%.1f %% de celles qui ont un tacle prévu)"
          % (pct(sum(1 for k, _ in tacles if k > PERIODE), n), pct(sum(1 for k, _ in tacles if k > PERIODE), len(tacles))))
    print("Par vitesse du porteur à la décision :")
    for nom, _a, _b in VITESSES:
        ligne = par_vitesse.get(nom)
        if not ligne:
            continue
        print("  %-16s %6d options ; horizon moyen %.1f pas ; tacle prévu %.1f %% ; dont après 5 pas %.1f %% ; conduites retenues %d (dont avec tacle prévu %.1f %%)"
              % (nom, ligne[0], ligne[3] / ligne[0], pct(ligne[1], ligne[0]), pct(ligne[2], ligne[0]), ligne[4], pct(ligne[5], ligne[4])))


def poids_du_risque():
    chemin = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "..", "jeu", "donnees", "reglages", "agents.json")
    with open(chemin, encoding="utf-8") as f:
        return json.load(f)["valeurs"]["decision.poids_risque"]["valeur"]


def notes(fichiers):
    """Ce que la fenêtre du tacle change à la note de chaque conduite et à la décision (voir l'en-tête : le mode « notes »)."""
    w = poids_du_risque()
    conduites, formule, avec_long, ecarts, decisions, changent = 0, [], 0, [], 0, 0
    bascule_vers_conduite, bascule_depuis_conduite, entre_conduites, sans_accord, touchees = 0, 0, 0, 0, 0
    for chemin in fichiers:
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                d = json.loads(ligne)
                if d.get("genre") != "decision" or d["cas"] != "jeu":
                    continue
                decisions += 1
                longues = []
                touche = False
                for o in d["options"]:
                    long_note = o["note"]
                    if est_conduite(o["option"]) and o.get("q") is not None:
                        conduites += 1
                        perte = o["perte"] if o.get("perte") is not None else 0.0
                        formule.append(abs(o["note_sans_bruit"] - ((1.0 - perte) * o["q"] - w * perte * o["q_adv"])))
                        if o.get("long_tacle_au_pas") is not None:
                            avec_long += 1
                            touche = True
                            delta = (perte - o["long_perte"]) * (o["q"] + w * o["q_adv"])
                            ecarts.append(-delta)
                            long_note = o["note"] + delta
                    longues.append((o["option"], o.get("cible"), long_note))
                if not touche:
                    continue
                touchees += 1
                court = max(d["options"], key=lambda o: o["note"])
                long_ = max(longues, key=lambda t: t[2])
                nom_court = (court["option"], court.get("cible"))
                nom_long = (long_[0], long_[1])
                if nom_court != nom_long:
                    changent += 1
                    if est_conduite(nom_court[0]) and not est_conduite(nom_long[0]):
                        bascule_vers_conduite += 1
                    if est_conduite(nom_long[0]) and not est_conduite(nom_court[0]):
                        bascule_depuis_conduite += 1
                    if est_conduite(nom_court[0]) and est_conduite(nom_long[0]):
                        entre_conduites += 1
                if d["choix"] is not None and (d["choix"], d.get("choix_cible")) != nom_court:
                    sans_accord += 1
    formule.sort()
    print("%d décision(s) de jeu ; %d options de conduite avec valeur ; formule p × q − w × (1 − p) × q_adv : écart médian %.2e, maximal %.2e (w = %s)" % (decisions, conduites, formule[len(formule) // 2], formule[-1], w))
    print("Options de conduite dont la fenêtre a écarté un tacle : %d (%.1f %% des conduites)" % (avec_long, pct(avec_long, conduites)))
    ecarts.sort()
    print("  gain de note de ces options (note avec la règle − note sans la règle) : moyen %+.5f ; médian %+.5f ; centile 90 %+.5f" % (sum(ecarts) / len(ecarts), ecarts[len(ecarts) // 2], ecarts[int(len(ecarts) * 0.9)]))
    print("Décisions où au moins une conduite a une note changée : %d (%.1f %% des décisions de jeu) ; où la meilleure option change : %d (%.1f %% d'entre elles ; %.2f %% des décisions de jeu)" %
          (touchees, pct(touchees, decisions), changent, pct(changent, touchees), pct(changent, decisions)))
    print("  avec la règle la meilleure option est une conduite alors que sans elle c'était autre chose : %d (%.2f %% des décisions de jeu) ; l'inverse : %d ; une autre conduite : %d (meilleure option par la note bruitée, recomptée ; les règles de choix qui suivent R49 ne sont pas rejouées)"
          % (bascule_vers_conduite, pct(bascule_vers_conduite, decisions), bascule_depuis_conduite, entre_conduites))
    print("  contrôle : le choix écrit diffère de la meilleure note recomptée dans %d décisions touchées (règles qui changent le choix après R49)" % sans_accord)


def main():
    if len(sys.argv) < 3 or sys.argv[1] not in ("horizon", "notes"):
        sys.exit(__doc__)
    if sys.argv[1] == "horizon":
        horizon(sys.argv[2:])
    else:
        notes(sys.argv[2:])


if __name__ == "__main__":
    main()
