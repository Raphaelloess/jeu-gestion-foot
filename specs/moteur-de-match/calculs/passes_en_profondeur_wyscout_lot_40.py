#!/usr/bin/env python3
"""Fréquence et réussite des passes « à fort risque » réelles : le sous-événement « Smart pass » de Wyscout (lot 40, 2026-12-26).

Usage (données en lecture seule, lancer hors du dossier des données) :
    python3 -I specs/moteur-de-match/calculs/passes_en_profondeur_wyscout_lot_40.py /tmp/wyscout

Définitions (mêmes que precision_des_passes_wyscout.py : cinq championnats 2017-18, Euro 2016 et Coupe du monde exclus ; précise = tag 1801,
imprécise = tag 1802 ; positions 0 à 100, terrain 105 x 68 ; un match = deux équipes).
- « Smart pass » : le sous-événement que Wyscout donne à une passe qui cherche à passer derrière la ligne défensive (« passe en profondeur »,
  au sol). C'est le repère le plus proche de « passe qui traverse une ligne défendue » : Wyscout ne donne PAS la position des défenseurs ;
  on ne sait donc pas combien de ces passes passaient avec un défenseur sur la ligne. Une passe en profondeur n'est pas forcément une passe
  à ligne coupée : c'est un majorant de la fréquence de ces dernières (hypothèse).
- Tag 901 : « through » (passe traversante) ; tag 302 : « key pass » (passe qui précède un tir) ; mêmes lectures, comptées à part.
- Les passes de comparaison : toutes les passes hors centres et hors passes de la main.
La sortie donne, par équipe et par match : nombre de Smart pass, part des passes, précision [Wilson 95 %], et la même chose par tiers de départ
et pour celles qui arrivent dans la surface (x d'arrivée > 83, y entre 21 et 79 : la surface fait 16,5 m sur 40,3 m).
"""
import json
import sys
from collections import defaultdict

sys.path.insert(0, __file__.rsplit("/", 1)[0])
from precision_des_passes_wyscout import PAYS, L, W, wilson, tiers  # noqa: E402


def ligne(nom, k, n, matchs_equipes):
    lo, hi = wilson(k, n)
    return f"| {nom} | {n} | {n / matchs_equipes:.2f} | {100 * k / max(n, 1):.1f} % | {lo:.1f} à {hi:.1f} |"


def main(dossier):
    cles = ("passes", "smart", "through", "key", "smart_sans_through")
    comptes = {c: [0, 0] for c in cles}  # précises, total
    par_tiers = defaultdict(lambda: [0, 0])
    smart_surface = [0, 0]
    smart_tiers_off_surface_depart = [0, 0]
    equipes_matchs = set()
    for pays in PAYS:
        with open(f"{dossier}/events_{pays}.json", encoding="utf-8") as f:
            events = json.load(f)
        for e in events:
            equipes_matchs.add((e["matchId"], e["teamId"]))
            if e.get("eventName") != "Pass":
                continue
            sous = e.get("subEventName")
            if sous in ("Cross", "Hand pass"):
                continue
            tags = {t["id"] for t in e.get("tags", [])}
            ok = 1801 in tags
            if not ok and 1802 not in tags:
                continue
            pos = e.get("positions", [])
            if len(pos) < 2:
                continue
            comptes["passes"][0] += ok
            comptes["passes"][1] += 1
            if sous == "Smart pass":
                comptes["smart"][0] += ok
                comptes["smart"][1] += 1
                par_tiers[tiers(pos[0]["x"])][0] += ok
                par_tiers[tiers(pos[0]["x"])][1] += 1
                if pos[1]["x"] > 83.0 and 21.0 < pos[1]["y"] < 79.0:
                    smart_surface[0] += ok
                    smart_surface[1] += 1
                if 901 not in tags:
                    comptes["smart_sans_through"][0] += ok
                    comptes["smart_sans_through"][1] += 1
            if 901 in tags:
                comptes["through"][0] += ok
                comptes["through"][1] += 1
            if 302 in tags:
                comptes["key"][0] += ok
                comptes["key"][1] += 1
    n = len(equipes_matchs)
    print(f"# Passes en profondeur réelles (Wyscout ouvert), {n} équipes-matchs ({n // 2} matchs)\n")
    print("| Passes | Nombre | Par équipe et par match | Précises | Wilson 95 % |\n|---|---|---|---|---|")
    for nom, c in (("toutes (hors centres)", "passes"), ("Smart pass", "smart"), ("tag 901 « through »", "through"),
                   ("tag 302 « key pass »", "key"), ("Smart pass sans tag 901", "smart_sans_through")):
        print(ligne(nom, comptes[c][0], comptes[c][1], n))
    print()
    print(f"Part des Smart pass dans les passes : {100 * comptes['smart'][1] / comptes['passes'][1]:.2f} %")
    print("\n| Smart pass, tiers de départ | Nombre | Par équipe et par match | Précises | Wilson 95 % |\n|---|---|---|---|---|")
    for t in sorted(par_tiers):
        print(ligne(t, par_tiers[t][0], par_tiers[t][1], n))
    print(ligne("arrivée dans la surface", smart_surface[0], smart_surface[1], n))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "/tmp/wyscout")
