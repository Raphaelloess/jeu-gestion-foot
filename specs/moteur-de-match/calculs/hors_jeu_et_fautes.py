#!/usr/bin/env python3
"""Lot 24 (R225, R226) : le diagnostic du hors-jeu et des fautes, lu dans le journal d'un match.

Emploi, depuis la racine du dépôt (plusieurs journaux s'additionnent) :
    python3 specs/moteur-de-match/calculs/hors_jeu_et_fautes.py jeu/sorties/matchs/match-1.journal.jsonl
    python3 specs/moteur-de-match/calculs/hors_jeu_et_fautes.py --balayage jeu/sorties/balayage/r225-essai.csv

Ce que le premier emploi écrit, par équipe et par match :
  HORS-JEU. Les hors-jeu sifflés ; à chaque passe ou centre frappé dans le jeu (pas sur une touche, un six mètres
  ni un corner, pas un dégagement : R62), la limite du hors-jeu recalculée sur la trame du pas d'avant (les places au moment de la frappe ; le plus grand du u
  du ballon, du u de l'avant-dernier adversaire et de la ligne médiane), l'écart de chaque partenaire à cette limite,
  celui du partenaire visé, et la hauteur de la ligne défensive (l'avant-dernier défenseur, depuis sa ligne de but).
  FAUTES. Les fautes par geste (tacle, tacle en retard de R226, dribble seul, duel aérien), leur lieu (tiers, surface
  du fautif), les penaltys, les cartons par motif, et la part des duels au sol qui finissent en faute.
  À REGARDER. La graine et la minute de chaque hors-jeu et de chaque tacle en retard sifflé.

Rien n'est jugé : ce sont des comptes. Les repères réels cités viennent de recherche/statistiques/03 et 05.
"""
import json
import math
import sys
from collections import Counter, defaultdict

LONGUEUR, LARGEUR = 105.0, 68.0
SURFACE_PROFONDEUR, SURFACE_DEMI_LARGEUR = 16.5, 20.16


def wilson(k, n):
    """Intervalle de Wilson à 95 % d'une part k sur n, en pour cent."""
    if n == 0:
        return "sans objet"
    z = 1.96
    p = k / n
    d = 1 + z * z / n
    c = (p + z * z / (2 * n)) / d
    e = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / d
    return f"{100 * p:.0f} % [{100 * (c - e):.0f} ; {100 * (c + e):.0f}] ({k} sur {n})"


def quantiles(valeurs):
    if not valeurs:
        return "sans objet"
    v = sorted(valeurs)
    q = lambda p: v[min(len(v) - 1, int(p * len(v)))]
    return f"médiane {q(0.5):.1f}, de {q(0.1):.1f} (1er décile) à {q(0.9):.1f} (9e décile)"


def minute(pas):
    s = pas // 10
    return f"{s // 60:02d}:{s % 60:02d}"


def lire(chemin):
    """Rend la graine, les événements, et les trames par pas (seulement celles des pas utiles)."""
    graine, evenements, lignes_de_trame = None, [], {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"trame"'):
                # Lecture paresseuse : le pas est en tête de ligne, la trame n'est décodée que si un événement la demande.
                debut = ligne.index('"pas":') + 6
                lignes_de_trame[int(ligne[debut:ligne.index(',', debut)])] = ligne
            elif ligne.startswith('{"type":"evenement"'):
                evenements.append(json.loads(ligne))
            elif ligne.startswith('{"type":"entete"'):
                graine = json.loads(ligne)["graine"]
    return graine, evenements, lignes_de_trame


def analyser(chemin, t):
    graine, evenements, trames = lire(chemin)
    t["matchs"] += 1
    sens = {"A": 1, "B": -1}
    duel_du_pas = {}
    for e in evenements:
        g = e["genre"]
        pas = e["pas"]
        if g == "debut_de_periode":
            sens = e["sens"]
        elif g == "hors_jeu":
            t["hors_jeu"] += 1
            t["a_regarder"].append(f"graine {graine}, {minute(pas)} (pas {pas}) : hors-jeu du n° {e['joueur']} de {e['equipe']}")
        elif g == "duel":
            duel_du_pas[pas] = e
            if e.get("sorte") == "sol":
                t["duels_sol"] += 1
                if e["issue"] == "faute":
                    t["duels_sol_faute"] += 1
                if e.get("declencheur") in ("tacle", "tacle_et_dribble"):
                    t["tacles"] += 1
            elif e.get("sorte") == "aerien":
                t["duels_aeriens"] += 1
        elif g == "faute":
            t["fautes"] += 1
            d = duel_du_pas.get(pas)
            if d is None:
                geste = "sans duel"
            elif d.get("sorte") == "aerien":
                geste = "duel aérien"
            elif d.get("en_retard"):
                geste = "tacle en retard"
            elif d.get("declencheur") == "dribble":
                geste = "dribble seul"
            else:
                geste = "tacle"
            t["fautes_par_geste"][geste] += 1
            x, y = e["position"]
            u = sens[e["equipe"]] * x + LONGUEUR / 2  # depuis la ligne de but du fautif
            tiers = "son tiers défensif" if u < LONGUEUR / 3 else "le tiers du milieu" if u < 2 * LONGUEUR / 3 else "son tiers offensif"
            t["fautes_par_tiers"][tiers] += 1
            if u <= SURFACE_PROFONDEUR and abs(y) <= SURFACE_DEMI_LARGEUR:
                t["fautes_surface"] += 1
                t["fautes_surface_par_geste"][geste] += 1
            if geste == "tacle en retard":
                t["a_regarder"].append(f"graine {graine}, {minute(pas)} (pas {pas}) : tacle en retard du n° {e['joueur']} de {e['equipe']} sur le n° {e.get('victime')}")
        elif g == "carton":
            t["cartons"][e["issue"]] += 1
            t["cartons_par_motif"][e.get("motif", "?")] += 1
            if e.get("motif") == "tacle_en_retard":
                t["a_regarder"].append(f"graine {graine}, {minute(pas)} (pas {pas}) : carton {e['issue']} du n° {e['joueur']} de {e['equipe']}, tacle en retard imprudent")
        elif g == "remise_en_jeu" and e.get("sorte") == "penalty":
            t["penaltys"] += 1
        elif g in ("passe", "centre"):
            if g == "passe":
                t["passes"] += 1
            if e.get("remise") in ("touche", "six_metres", "corner"):
                continue
            # La trame d'un pas est écrite APRÈS le déplacement des joueurs (opération 4), la frappe est jugée AVANT
            # (opération 3) : les places du jugement sont donc celles de la trame du pas d'avant.
            ligne = trames.get(pas - 1) or trames.get(pas)
            if ligne is None:
                continue
            trame = json.loads(ligne)
            eq = e["equipe"]
            autre = "B" if eq == "A" else "A"
            s = sens[eq]
            us_adv = sorted((s * j["position"][0] for j in trame["joueurs"][autre]), reverse=True)
            if len(us_adv) < 2:
                continue
            u_ballon = s * e["position"][0]
            limite = max(u_ballon, us_adv[1], 0.0)
            t["frappes"] += 1
            # La hauteur de la ligne : l'avant-dernier défenseur, depuis sa propre ligne de but.
            hauteur = LONGUEUR / 2 - us_adv[1]
            zone = "ballon dans le camp de l'attaque" if u_ballon < 0 else "ballon entre le milieu et 35 m du but" if u_ballon < LONGUEUR / 2 - 35 else "ballon à 35 m du but ou moins"
            t["hauteur_ligne"][zone].append(hauteur)
            ecarts = []
            for j in trame["joueurs"][eq]:
                if j["numero"] == e["joueur"]:
                    continue
                ecart = s * j["position"][0] - limite
                ecarts.append(ecart)
                if j["numero"] == e.get("vise"):
                    t["ecart_du_vise"].append(ecart)
                    if ecart > 0:
                        t["vises_au_dela"] += 1
                    if ecart > -1.0:
                        t["vises_a_un_metre"] += 1
            if ecarts:
                plus_haut = max(ecarts)
                t["ecart_du_plus_haut"].append(plus_haut)
                if plus_haut > 0:
                    t["frappes_avec_un_partenaire_au_dela"] += 1
                if plus_haut > -1.5:
                    t["frappes_avec_un_partenaire_a_la_limite"] += 1
                t["partenaires_au_dela"] += sum(1 for x in ecarts if x > 0)


def rendre(t):
    n = t["matchs"]
    pe = lambda x: f"{x / (2 * n):.2f}".replace(".", ",")
    print(f"Lot 24, diagnostic du hors-jeu et des fautes, sur {n} match(s). Tout est donné par équipe et par match, sauf mention.")
    print()
    print("HORS-JEU")
    print(f"  Hors-jeu sifflés : {pe(t['hors_jeu'])} (repère réel : 2,3 à 3,2 ; recherche/statistiques/05-table-de-reference-du-moteur.md, ligne 25).")
    print(f"  Passes et centres frappés dans le jeu (R62 s'y applique) : {pe(t['frappes'])}.")
    print(f"  Frappes avec un partenaire au-delà de la limite : {wilson(t['frappes_avec_un_partenaire_au_dela'], t['frappes'])} ; partenaires au-delà, en tout : {pe(t['partenaires_au_dela'])}.")
    print(f"  Frappes avec un partenaire à 1,5 m ou moins sous la limite, ou au-delà : {wilson(t['frappes_avec_un_partenaire_a_la_limite'], t['frappes'])}.")
    print(f"  Écart à la limite du partenaire le plus haut, en mètres (négatif : en jeu) : {quantiles(t['ecart_du_plus_haut'])}.")
    print(f"  Écart à la limite du partenaire VISÉ : {quantiles(t['ecart_du_vise'])} ; visé au-delà : {t['vises_au_dela']} ; visé à moins de 1 m sous la limite ou au-delà : {wilson(t['vises_a_un_metre'], len(t['ecart_du_vise']))}.")
    for zone, h in t["hauteur_ligne"].items():
        print(f"  Hauteur de la ligne défensive (avant-dernier défenseur, depuis sa ligne de but), {zone} : {quantiles(h)} ({len(h)} frappes).")
    print()
    print("FAUTES")
    print(f"  Fautes : {pe(t['fautes'])} (repère réel : 11 à 13 ; recherche/statistiques/03-duels-fautes-tacles.md).")
    for geste, k in sorted(t["fautes_par_geste"].items(), key=lambda kv: -kv[1]):
        print(f"    {geste} : {pe(k)} ({k} en tout, dont {t['fautes_surface_par_geste'][geste]} dans la surface du fautif)")
    print(f"  Duels au sol : {pe(t['duels_sol'])} ; finis en faute : {wilson(t['duels_sol_faute'], t['duels_sol'])} (repère réel : 28 %, soit 19,9 fautes pour 50 duels au sol et 19,9 fautes, fiche 03, section 2).")
    print(f"  Tacles tentés : {pe(t['tacles'])} (repère réel : 15 à 18) ; duels aériens : {pe(t['duels_aeriens'])} (repère réel : 12 à 15,5).")
    for tiers, k in t["fautes_par_tiers"].items():
        print(f"    lieu, vu du fautif, {tiers} : {wilson(k, t['fautes'])}")
    print(f"  Fautes dans la surface du fautif : {wilson(t['fautes_surface'], t['fautes'])} ; penaltys : {pe(t['penaltys'])} (repère réel : 0,15, soit 1 faute sur 80).")
    jaunes = t["cartons"]["jaune"] + t["cartons"]["deuxieme_jaune"]
    rouges = t["cartons"]["rouge"] + t["cartons"]["deuxieme_jaune"]
    print(f"  Jaunes : {pe(jaunes)} (repère réel : 1,6 à 2,4) ; rouges : {pe(rouges)} (repère réel : 0,08 à 0,12) ; par motif : " + ", ".join(f"{m} {k}" for m, k in sorted(t["cartons_par_motif"].items())) + ".")
    print(f"  Passes : {pe(t['passes'])}.")
    if t["a_regarder"]:
        print()
        print("À REGARDER")
        for ligne in t["a_regarder"][:60]:
            print("  " + ligne)
        if len(t["a_regarder"]) > 60:
            print(f"  … et {len(t['a_regarder']) - 60} autres.")


def balayage(chemin):
    """Résume un fichier de balayage : une ligne par configuration, moyennes par équipe et par match."""
    import csv
    par_config = defaultdict(list)
    with open(chemin, encoding="utf-8", newline="") as f:
        for ligne in csv.DictReader(f, delimiter=";"):
            par_config[ligne["configuration"]].append(ligne)
    colonnes = ["hors_jeu", "fautes", "fautes_surface", "jaunes", "rouges", "penaltys", "tirs", "cadres", "buts", "passes", "corners", "duels_sol", "duels_aeriens"]
    for config, lignes in par_config.items():
        n = len(lignes)
        nom = "AVEC LE LOT 24" if "r225" in config or "r226" in config else "SANS LE LOT 24"
        print(f"{nom} ({n} graines : {', '.join(l['graine'] for l in lignes)})")
        for c in colonnes:
            if c not in lignes[0]:
                continue
            v = [float(l[c] or 0) for l in lignes]
            m = sum(v) / n
            et = math.sqrt(sum((x - m) ** 2 for x in v) / (n - 1)) if n > 1 else 0.0
            print(f"  {c:16s} {m / 2:7.2f} par équipe et par match   (par match : {m:6.2f} ± {1.96 * et / math.sqrt(n):.2f}, intervalle à 95 % de la moyenne ; graine par graine : {' '.join(str(int(x)) for x in v)})")
        print()


def main():
    args = sys.argv[1:]
    if not args:
        print(__doc__)
        return 1
    if args[0] == "--balayage":
        if len(args) != 2:
            print("Après --balayage, donne un fichier, par exemple : python3 specs/moteur-de-match/calculs/hors_jeu_et_fautes.py --balayage jeu/sorties/balayage/r225-essai.csv")
            return 1
        balayage(args[1])
        return 0
    t = defaultdict(int)
    for cle in ("fautes_par_geste", "fautes_par_tiers", "fautes_surface_par_geste", "cartons", "cartons_par_motif"):
        t[cle] = Counter()
    t["hauteur_ligne"] = defaultdict(list)
    for cle in ("ecart_du_vise", "ecart_du_plus_haut", "a_regarder"):
        t[cle] = []
    for chemin in args:
        analyser(chemin, t)
    rendre(t)
    return 0


if __name__ == "__main__":
    sys.exit(main())
