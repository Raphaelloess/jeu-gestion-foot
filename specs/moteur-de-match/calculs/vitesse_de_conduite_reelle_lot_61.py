#!/usr/bin/env python3
"""Lot 61 : à quelle vitesse un joueur garde-t-il le ballon avant de le jouer, dans le réel (Wyscout ouvert 2017-18) et dans le moteur ? Rien ici ne touche au moteur.

  python3 -I specs/moteur-de-match/calculs/vitesse_de_conduite_reelle_lot_61.py reel DOSSIER [CHAMPIONNAT ...]
  python3 -I specs/moteur-de-match/calculs/vitesse_de_conduite_reelle_lot_61.py moteur JOURNAL:DECISIONS [JOURNAL:DECISIONS ...]

DOSSIER contient events_England.json, ... (Wyscout ouvert, 1 826 matchs en tout ; le dossier de la Recherche est /tmp/wyscout). Sans nom de championnat : England seulement (380 matchs).

Définitions (écrites avant les chiffres ; la même estimation des deux côtés) :
 - RÉEL : pour une passe précise (tag 1801) d'un joueur A, suivie au plus 8 s plus tard, dans la même période, par un événement de ballon (Pass, Shot, Free Kick ; pas un duel) d'un AUTRE joueur B de la même équipe qui n'a pas été précédé d'un événement de l'autre équipe :
   « durée de garde » = (instant de l'événement de B) − (instant de la passe de A) − (longueur de la passe / 13 m/s, la vitesse du ballon supposée) ; on ne garde que les gardes d'au moins 1,5 s ;
   « vitesse de garde » = distance entre le point d'arrivée de la passe de A et le point de départ de l'événement de B, divisée par la durée de garde (une vitesse de DÉPLACEMENT en ligne droite : elle sous-estime la vitesse de course si le joueur tourne) ;
   les positions sont en pour cent du terrain (x sur 105 m, y sur 68 m) ;
 - MOTEUR : pour chaque possession d'un joueur de champ (lot 60) de 1,5 s ou plus, « durée de garde » = nombre de pas × 0,1 s, « vitesse de garde » = distance entre sa position au premier pas tenu et sa position au dernier pas tenu, divisée par cette durée (même estimation) ; les possessions finies par une perte de ballon ne sont pas écartées (on ne sait pas les reconnaître sans le journal d'événements) : le moteur a donc un peu plus de pertes que le réel dans cet échantillon.
Sorties : nombre de gardes, vitesse moyenne et médiane, part sous 1 m/s et sous 3 m/s, par classe de durée (1,5 à 2,5 s ; 2,5 à 4 s ; 4 s et plus) ; et la part des gardes où le point de départ de l'événement de B est EXACTEMENT le point d'arrivée de la passe de A.
RÉSULTAT À LIRE AVANT TOUT CHIFFRE (lot 61) : côté réel, cette estimation NE MESURE PAS la vitesse du joueur. Dans Wyscout ouvert, l'annotation copie le point d'arrivée de la passe comme point de départ de l'événement suivant
(88,9 % des 388 755 gardes d'au moins 1,5 s ont un déplacement nul à un centimètre près ; médiane 0,00 m/s dans chaque classe) : le déplacement du receveur pendant qu'il garde le ballon n'est pas dans les données. La vitesse d'un porteur réel
ne se lit donc pas dans ces événements ; les seuls repères de vitesse avec ballon du dépôt restent recherche/statistiques/11 et 12. Le mode « moteur » reste utile comme mesure du moteur seul.
"""
import json
import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

CLASSES = (("1,5 à 2,5 s", 1.5, 2.5), ("2,5 à 4 s", 2.5, 4.0), ("4 s et plus", 4.0, 1e9), ("toutes (1,5 s et plus)", 1.5, 1e9))
BALLON = {"Pass", "Shot", "Free Kick"}
VITESSE_DU_BALLON = 13.0


def tags(e):
    return {t["id"] for t in e["tags"]}


def resume(nom, vitesses_par_classe):
    print(nom)
    for cl, a, b in CLASSES:
        v = sorted(vitesses_par_classe.get(cl, []))
        if not v:
            continue
        n = len(v)
        print("  %-24s %6d gardes : moyenne %.2f m/s, médiane %.2f, centiles 25 / 75 : %.2f / %.2f, sous 1 m/s %.1f %%, sous 3 m/s %.1f %%" % (
            cl, n, sum(v) / n, v[n // 2], v[n // 4], v[(3 * n) // 4], 100.0 * sum(1 for x in v if x < 1.0) / n, 100.0 * sum(1 for x in v if x < 3.0) / n))


def classer(resultats, duree, vitesse):
    for cl, a, b in CLASSES:
        if a <= duree < b:
            resultats.setdefault(cl, []).append(vitesse)


def part_identique(vitesses_par_classe):
    """La part des gardes dont le déplacement est nul (à un centimètre près : vitesse inférieure à 0,01 / 1,5 m/s)."""
    toutes = vitesses_par_classe.get(CLASSES[-1][0], [])
    return sum(1 for v in toutes if v < 0.01 / 1.5) / len(toutes) if toutes else float("nan")


def reel(dossier, championnats):
    resultats = {}
    for champ in championnats:
        with open(os.path.join(dossier, "events_%s.json" % champ), encoding="utf-8") as f:
            evenements = json.load(f)
        par_match = {}
        for e in evenements:
            par_match.setdefault((e["matchId"], e["matchPeriod"]), []).append(e)
        del evenements
        for liste in par_match.values():
            liste.sort(key=lambda e: e["eventSec"])
            for i, e1 in enumerate(liste[:-1]):
                if e1["eventName"] != "Pass" or 1801 not in tags(e1) or len(e1["positions"]) < 2:
                    continue
                # le premier événement de ballon qui suit
                e2 = None
                for e in liste[i + 1:i + 6]:
                    if e["eventName"] in BALLON:
                        e2 = e
                        break
                    if e["eventName"] == "Duel" and e["teamId"] != e1["teamId"]:
                        break
                if e2 is None or e2["teamId"] != e1["teamId"] or e2["playerId"] == e1["playerId"] or not e2["positions"]:
                    continue
                if e2["eventSec"] - e1["eventSec"] > 8.0:
                    continue
                (x0, y0), (x1, y1) = (e1["positions"][0]["x"] * 1.05, e1["positions"][0]["y"] * 0.68), (e1["positions"][1]["x"] * 1.05, e1["positions"][1]["y"] * 0.68)
                vol = math.hypot(x1 - x0, y1 - y0) / VITESSE_DU_BALLON
                duree = e2["eventSec"] - e1["eventSec"] - vol
                if duree < 1.5:
                    continue
                sx, sy = e2["positions"][0]["x"] * 1.05, e2["positions"][0]["y"] * 0.68
                classer(resultats, duree, math.hypot(sx - x1, sy - y1) / duree)
        print("(%s lu)" % champ, file=sys.stderr)
    resume("RÉEL, Wyscout ouvert 2017-18 (%s) : vitesse de déplacement du joueur qui garde le ballon, avant sa passe ou son tir" % ", ".join(championnats), resultats)
    print("  déplacement exactement nul (point de départ de l'événement = point d'arrivée de la passe) : %.1f %% des gardes d'au moins 1,5 s : l'annotation copie le point, cette vitesse n'est pas mesurable" % (100.0 * part_identique(resultats)))


def moteur(args):
    import conduite_avec_ballon_lot_60 as c
    resultats = {}
    matchs = c.charger_tout(args)
    for m in matchs:
        for poss in c.possessions(m):
            n = poss["p1"] - poss["p0"] + 1
            duree = n * 0.1
            if duree < 1.5:
                continue
            cle = poss["cle"]
            a, b = m["trames"][poss["p0"]][2][cle][:2], m["trames"][poss["p1"]][2][cle][:2]
            classer(resultats, duree, math.hypot(b[0] - a[0], b[1] - a[1]) / duree)
    resume("MOTEUR, %d match(s) : même estimation (déplacement en ligne droite / durée, possessions de 1,5 s et plus)" % len(matchs), resultats)


def main():
    if len(sys.argv) < 3 or sys.argv[1] not in ("reel", "moteur"):
        sys.exit(__doc__)
    if sys.argv[1] == "reel":
        reel(sys.argv[2], sys.argv[3:] or ["England"])
    else:
        moteur(sys.argv[2:])


if __name__ == "__main__":
    main()
