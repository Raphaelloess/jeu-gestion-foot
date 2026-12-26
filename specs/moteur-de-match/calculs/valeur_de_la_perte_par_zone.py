#!/usr/bin/env python3
"""Le coût d'une perte dans la note du porteur, par zone, contre le réel (lot 30, R238 : diagnostic sur les notes du porteur).

Usage : python3 -I specs/moteur-de-match/calculs/valeur_de_la_perte_par_zone.py [--plancher 0.005] [--plancher-deja-retire] [--csv sortie.csv] match-N.decisions.jsonl [...]
(fichier fabriqué par « ./simu match --graine N --lots <liste> --notes-du-porteur », depuis jeu/).

La note d'une passe au sol est p × Q(lieu) − w × (1 − p) × Qadv(E) (R140). Pour chaque passe au sol notée, la zone est celle du point
visé, en cinquièmes de la longueur du terrain vu du passeur (0 = son but, 4 = le but adverse) ; ce programme donne la médiane de Q et
de Qadv par zone, et leur rapport. Le réel (cout_d_une_perte_wyscout.py, fenêtre de 15 s) est donné à côté : la part des passes réussies
arrivées dans la zone qui finissent par un but de leur équipe dans les 15 s (la « valeur » Q du réel), et la part des passes perdues dans
la zone qui finissent par un but de l'adversaire (le « coût » Qadv du réel). Les deux échelles ne sont pas les mêmes (horizon du moteur :
une à deux secondes et une passe de suite ; réel : 15 s) : on compare le rapport Q / Qadv d'une zone à l'autre, jamais les valeurs.
"""
import json
import statistics as st
import sys
from collections import defaultdict

REEL_Q = [0.07, 0.19, 0.43, 0.91, 3.03]       # % de buts dans les 15 s après une passe réussie arrivée dans la zone (cout_d_une_perte_wyscout.py)
REEL_QADV = [1.34, 0.77, 0.39, 0.19, 0.04]    # % de buts de l'adversaire dans les 15 s après une passe perdue dans la zone


def sens(d):
    for o in d["options"]:
        if o["option"] == "conduite_but":
            return 1 if o["point"][0] - d["position"][0] > 0 else -1
    return None


def main(chemins, plancher, deja_retire, chemin_csv):
    q, qa = defaultdict(list), defaultdict(list)
    for chemin in chemins:
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                d = json.loads(ligne)
                s = sens(d) if d.get("cas") == "jeu" else None
                if s is None:
                    continue
                for o in d["options"]:
                    if o["option"] != "passe_sol" or o.get("q") is None:
                        continue
                    u = (o["point"][0] * s + 52.5) / 105 * 100
                    z = min(4, max(0, int(u // 20)))
                    q[z].append(o["q"])
                    qa[z].append(o["q_adv"])
    # Lot 31 : la part de Qadv posée sur le plancher de la carte de fond (« valeur.plancher »), et le rapport quand ce plancher est retiré du coût.
    # Avec R238 allumée le plancher est déjà retiré de Qadv : la part « au plancher » devient la part de Qadv nul, et la dernière colonne est le rapport brut.
    titre = ("| Zone (vue du passeur) | Options notées | Q moteur | Qadv moteur | Q / Qadv moteur | Part de Qadv au plancher | Q / (Qadv sans plancher) | "
             "Q réel (but, 15 s) | Qadv réel | Q / Qadv réel |")
    print(titre + "\n|---|---|---|---|---|---|---|---|---|---|")
    noms = ["0 à 20 % (son but)", "20 à 40 %", "40 à 60 %", "60 à 80 %", "80 à 100 % (but adverse)"]
    lignes_csv = ["zone;options;q_mediane;qadv_mediane;rapport;part_au_plancher;rapport_sans_plancher;q_reel;qadv_reel;rapport_reel"]
    for z in range(5):
        mq, ma = st.median(q[z]), st.median(qa[z])
        if deja_retire:
            au_plancher = sum(1 for v in qa[z] if v <= 1e-9) / len(qa[z])
            sans = [v for v in qa[z]]
        else:
            au_plancher = sum(1 for v in qa[z] if abs(v - plancher) < 1e-6) / len(qa[z])
            sans = [v - plancher for v in qa[z]]
        ms = st.median(sans)
        r_sans = mq / ms if ms > 0 else float("inf")
        print(f"| {noms[z]} | {len(q[z])} | {mq:.4f} | {ma:.4f} | {mq / ma:.2f} | {100 * au_plancher:.1f} % | {r_sans:.2f} | {REEL_Q[z] / 100:.4f} | {REEL_QADV[z] / 100:.4f} | {REEL_Q[z] / REEL_QADV[z]:.2f} |")
        lignes_csv.append(f"{z};{len(q[z])};{mq:.6f};{ma:.6f};{mq / ma:.4f};{au_plancher:.4f};{r_sans:.4f};{REEL_Q[z] / 100:.6f};{REEL_QADV[z] / 100:.6f};{REEL_Q[z] / REEL_QADV[z]:.4f}")
    if chemin_csv:
        with open(chemin_csv, "w", encoding="utf-8") as f:
            f.write("\n".join(lignes_csv) + "\n")


if __name__ == "__main__":
    args = sys.argv[1:]
    plancher, deja, csv_ = 0.005, False, None
    while args and args[0].startswith("--"):
        if args[0] == "--plancher":
            plancher = float(args[1]); args = args[2:]
        elif args[0] == "--plancher-deja-retire":
            deja = True; args = args[1:]
        elif args[0] == "--csv":
            csv_ = args[1]; args = args[2:]
        else:
            sys.exit(__doc__)
    if not args:
        sys.exit(__doc__)
    main(args, plancher, deja, csv_)
