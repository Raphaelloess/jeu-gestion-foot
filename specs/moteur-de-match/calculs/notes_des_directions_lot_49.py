#!/usr/bin/env python3
"""Lot 49 : pourquoi le porteur choisit-il la passe vers l'avant ? Les notes du porteur (`./simu match --graine N --lots ... --notes-du-porteur`) lues par direction de la passe, par tiers de départ.

Usage (lancer hors du dossier des données) :
  python3 -I specs/moteur-de-match/calculs/notes_des_directions_lot_49.py journal1.jsonl decisions1.jsonl [journal2.jsonl decisions2.jsonl ...]

Une décision du jeu (cas « jeu », ni remise ni gardien) est classée par le tiers de départ du porteur (repère de l'équipe, x < -17,5 : défensif ; < 17,5 : milieu ; sinon offensif ; le sens d'attaque est lu dans
« debut_de_periode » du journal, jamais coupé à un pas fixe). Une option « passe au sol » ou « passe lobée » a une direction, celle du lot 49 (`direction_des_passes_lot_49.py`) : avant si le point visé est à plus de
5 m plus loin en x que le porteur, arrière à plus de 5 m moins loin, latérale sinon. Une passe est « ouverte » quand sa réussite attendue p est d'au moins P_OUVERTE et qu'aucun adversaire (gardien compris) n'est à
moins de ADV_FRANC m du receveur (champ « adv_receveur_m » des notes : le receveur est « démarqué »). Ces deux seuils décrivent la lecture ; ils ne sont pas des réglages du moteur.
Sorties :
  1. le choix du porteur par tiers : part de chaque classe de choix (passe avant, latérale, arrière, conduite, attente, tir, centre, dribble, dégagement) ;
  2. la conduite contre la meilleure passe ouverte : la part de choix qui n'est pas la note la plus haute (une règle de lot l'a changé) et, quand une conduite et une passe ouverte existent, la part où la conduite
     a la note la plus haute, l'écart moyen et le choix ;
  3. les décisions où une passe avant ouverte ET une passe latérale ouverte existent : la part des choix (avant / latérale / arrière / autre), la note moyenne de la meilleure de chaque direction avant le bruit,
     l'écart de note moyen (avant moins latérale), la valeur q du lieu d'arrivée (la valeur de la position d'arrivée, en probabilité de but), la réussite estimée p, et la composante de la meilleure passe avant ;
  4. les décisions où les trois directions ont une passe ouverte : même lecture ;
  5. la passe choisie et l'adversaire de son receveur, par direction ; pour une passe avant vers un receveur à moins de ADV_FRANC m d'un adversaire, existait-il une passe latérale ou arrière ouverte ?
"""
import json
import sys
from collections import Counter, defaultdict

P_OUVERTE = 0.80
ADV_FRANC = 4.0
TIERS = ("defensif", "milieu", "offensif")


def tiers(x):
    return "defensif" if x < -17.5 else ("milieu" if x < 17.5 else "offensif")


def sens_du_journal(chemin):
    sens = []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if '"genre":"debut_de_periode"' in ligne:
                e = json.loads(ligne)
                sens.append((e["pas"], e["sens"]))
    return sens


def sens_a(sens, pas, equipe):
    s = sens[0][1]
    for p, d in sens:
        if p <= pas:
            s = d
    return s[equipe]


def direction(dx):
    return "avant" if dx > 5 else ("arriere" if dx < -5 else "lat")


def classe_de_choix(choix, cible, options, dx_du_choix):
    if choix in ("passe_sol", "passe_lobee"):
        return "passe_" + direction(dx_du_choix)
    return {"conduite_but": "conduite", "conduite_droite": "conduite", "conduite_gauche": "conduite", "conduite_aile": "conduite",
            "temporisation": "attente", "tir": "tir", "centre": "centre", "degagement": "degagement"}.get(choix, "autre:" + str(choix))


def main():
    args = sys.argv[1:]
    choix_par_tiers = {t: Counter() for t in TIERS}
    deux = {t: defaultdict(float) for t in TIERS}
    trois = {t: defaultdict(float) for t in TIERS}
    conduite = {t: defaultdict(float) for t in TIERS}
    franchise = {t: defaultdict(float) for t in TIERS}
    for i in range(0, len(args), 2):
        sens = sens_du_journal(args[i])
        with open(args[i + 1], encoding="utf-8") as f:
            for ligne in f:
                if not ligne.startswith('{"genre":"decision"'):
                    continue
                d = json.loads(ligne)
                if d["cas"] != "jeu":
                    continue
                s = sens_a(sens, d["pas"], d["equipe"])
                x0 = d["position"][0] * s
                t = tiers(x0)
                # La note du choix : l'option notée au plus haut (bruit compris), ou le repli.
                dx_choix = None
                ch = d["choix"]
                for o in d["options"]:
                    if o["option"] == ch and o.get("cible") == d.get("choix_cible"):
                        dx_choix = o["point"][0] * s - x0
                choix_par_tiers[t][classe_de_choix(ch, d.get("choix_cible"), d["options"], dx_choix if dx_choix is not None else 0.0)] += 1
                choix_par_tiers[t]["_n"] += 1
                meilleures = {}
                for o in d["options"]:
                    if o["option"] not in ("passe_sol", "passe_lobee"):
                        continue
                    dx = o["point"][0] * s - x0
                    dr = direction(dx)
                    ouverte = o["p"] >= P_OUVERTE and o.get("adv_receveur_m") is not None and o["adv_receveur_m"] >= ADV_FRANC
                    if not ouverte:
                        continue
                    if dr not in meilleures or o["note_sans_bruit"] > meilleures[dr]["note_sans_bruit"]:
                        meilleures[dr] = o
                cls = classe_de_choix(ch, d.get("choix_cible"), d["options"], dx_choix if dx_choix is not None else 0.0)
                # 5. la conduite contre la meilleure passe : la note de la meilleure conduite, de la meilleure passe ouverte (toute direction), si le choix est celui de R49 (la note la plus haute, bruit compris).
                c5 = conduite[t]
                c5["n"] += 1
                meilleure_note = max(d["options"], key=lambda o: o["note"])
                c5["choix_hors_r49"] += (meilleure_note["option"] != ch or meilleure_note.get("cible") != d.get("choix_cible"))
                conduites = [o["note_sans_bruit"] for o in d["options"] if o["option"].startswith("conduite")]
                if conduites and meilleures:
                    c5["avec_les_deux"] += 1
                    c5["conduite_plus_haute"] += max(conduites) > max(o["note_sans_bruit"] for o in meilleures.values())
                    c5["ecart_conduite_moins_passe"] += max(conduites) - max(o["note_sans_bruit"] for o in meilleures.values())
                    c5["choix_" + ("conduite" if cls == "conduite" else "autre")] += 1
                # 6. la passe choisie : la direction et l'adversaire le plus proche du receveur ; et, pour une passe avant choisie, l'existence d'une passe latérale ou arrière ouverte (p >= P_OUVERTE, receveur franc).
                if cls.startswith("passe_"):
                    f6 = franchise[t]
                    choisie = next(o for o in d["options"] if o["option"] == ch and o.get("cible") == d.get("choix_cible"))
                    adv = choisie.get("adv_receveur_m")
                    dr6 = cls[6:]
                    f6["n_" + dr6] += 1
                    if adv is not None:
                        for seuil in (2.0, 3.0, 4.0, 6.0):
                            f6[f"moins_{seuil:g}_{dr6}"] += adv < seuil
                    if dr6 == "avant":
                        autres = [o for o in d["options"] if o["option"] in ("passe_sol", "passe_lobee") and direction(o["point"][0] * s - x0) != "avant"
                                  and o["p"] >= P_OUVERTE and o.get("adv_receveur_m") is not None and o["adv_receveur_m"] >= ADV_FRANC]
                        if adv is not None and adv < ADV_FRANC:
                            f6["avant_marquee"] += 1
                            f6["avant_marquee_avec_autre_ouverte"] += bool(autres)
                for cible, ok in ((deux, "avant" in meilleures and "lat" in meilleures), (trois, len(meilleures) == 3)):
                    if not ok:
                        continue
                    a = cible[t]
                    a["n"] += 1
                    a["choix_" + cls] += 1
                    for dr, o in meilleures.items():
                        a["note_" + dr] += o["note_sans_bruit"]
                        a["q_" + dr] += o.get("q", 0.0)
                        a["p_" + dr] += o["p"]
                    if "avant" in meilleures and "lat" in meilleures:
                        a["ecart_av_lat"] += meilleures["avant"]["note_sans_bruit"] - meilleures["lat"]["note_sans_bruit"]
                        a["avant_plus_haute"] += meilleures["avant"]["note_sans_bruit"] > meilleures["lat"]["note_sans_bruit"]
                        a["comp_" + str(meilleures["avant"].get("composante"))] += 1
    print("1. LE CHOIX DU PORTEUR PAR TIERS DE DEPART (decisions du jeu, remises et gardien exclus)")
    for t in TIERS:
        n = choix_par_tiers[t]["_n"]
        print(f"  {t} : {n} decisions ; " + " ; ".join(f"{k} {100 * v / max(n, 1):.1f} %" for k, v in choix_par_tiers[t].most_common() if k != "_n"))
    print("2. LA CONDUITE CONTRE LA MEILLEURE PASSE OUVERTE (toute direction)")
    for t in TIERS:
        a = conduite[t]
        m = max(a["avec_les_deux"], 1)
        print(f"  {t} : {int(a['n'])} decisions, choix different de la note la plus haute (une regle l'a change) : {100 * a['choix_hors_r49'] / max(a['n'], 1):.1f} % ;"
              f" {int(a['avec_les_deux'])} decisions avec une conduite et une passe ouverte : la conduite a la note la plus haute dans {100 * a['conduite_plus_haute'] / m:.1f} %,"
              f" ecart de note moyen conduite moins meilleure passe (x1000) {1000 * a['ecart_conduite_moins_passe'] / m:.2f} ; choix : conduite {100 * a['choix_conduite'] / m:.1f} %, autre {100 * a['choix_autre'] / m:.1f} %")
    for titre, tab in (("3. UNE PASSE AVANT OUVERTE ET UNE PASSE LATERALE OUVERTE", deux), ("4. LES TROIS DIRECTIONS ONT UNE PASSE OUVERTE", trois)):
        print(f"{titre} (ouverte : p >= {P_OUVERTE}, adversaire du receveur a {ADV_FRANC} m ou plus)")
        for t in TIERS:
            a = tab[t]
            n = a["n"]
            if n == 0:
                print(f"  {t} : 0 decision")
                continue
            choix = " ; ".join(f"{k[6:]} {100 * v / n:.1f} %" for k, v in sorted(a.items(), key=lambda kv: -kv[1]) if k.startswith("choix_"))
            notes = " ; ".join(f"{dr} {1000 * a['note_' + dr] / n:.2f}" for dr in ("avant", "lat", "arriere") if a["note_" + dr])
            qs = " ; ".join(f"{dr} {1000 * a['q_' + dr] / n:.2f}" for dr in ("avant", "lat", "arriere") if a["q_" + dr])
            ps = " ; ".join(f"{dr} {a['p_' + dr] / n:.3f}" for dr in ("avant", "lat", "arriere") if a["p_" + dr])
            comp = " ; ".join(f"{k[5:]} {100 * v / n:.1f} %" for k, v in sorted(a.items(), key=lambda kv: -kv[1]) if k.startswith("comp_"))
            print(f"  {t} : {int(n)} decisions")
            print(f"      choix reel : {choix}")
            print(f"      note moyenne de la meilleure (x1000, sans bruit) : {notes}")
            print(f"      valeur q du lieu d'arrivee (x1000) : {qs}")
            print(f"      reussite p moyenne : {ps}")
            print(f"      ecart de note avant moins laterale (x1000) : {1000 * a['ecart_av_lat'] / n:.2f} ; l'avant a la note la plus haute : {100 * a['avant_plus_haute'] / n:.1f} %")
            print(f"      composante de la meilleure avant : {comp}")
    print("5. LA PASSE CHOISIE ET L'ADVERSAIRE DE SON RECEVEUR (champ adv_receveur_m : le receveur a la position du pas, pas celle du point visé)")
    for t in TIERS:
        a = franchise[t]
        for dr in ("avant", "lat", "arriere"):
            n = max(a["n_" + dr], 1)
            print(f"  {t} passe {dr} choisie : {int(a['n_' + dr])} ; adversaire du receveur a moins de 2 m {100 * a['moins_2_' + dr] / n:.1f} %, de 3 m {100 * a['moins_3_' + dr] / n:.1f} %, de 4 m {100 * a['moins_4_' + dr] / n:.1f} %, de 6 m {100 * a['moins_6_' + dr] / n:.1f} %")
        m = max(a["avant_marquee"], 1)
        print(f"  {t} : passes avant choisies vers un receveur a moins de {ADV_FRANC:g} m d'un adversaire : {int(a['avant_marquee'])} ; une passe laterale ou arriere ouverte existait dans {100 * a['avant_marquee_avec_autre_ouverte'] / m:.1f} % d'entre elles")

if __name__ == "__main__":
    main()
