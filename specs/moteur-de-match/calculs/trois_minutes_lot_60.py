#!/usr/bin/env python3
"""Lot 60 : trois minutes d'un match, lues sur le journal, possession par possession, pour VOIR le porteur (aucun moteur touché).

  python3 -I specs/moteur-de-match/calculs/trois_minutes_lot_60.py JOURNAL DECISIONS DEBUT FIN

DEBUT et FIN sont des temps de match « MM:SS » (ex. 13:00 16:00). Pour chaque possession d'un joueur de champ qui commence dans la fenêtre : l'heure, le joueur, la situation d'obtention (lancée, lente, arrêtée, duel, autre),
la vitesse d'arrivée, la durée, la distance parcourue, le plus proche adversaire à l'obtention, puis la vitesse du porteur par demi-seconde (moyenne des pas) et la suite des motifs, un caractère par pas (C conduite, T temporisation, sinon la première lettre du motif).
Une ligne « ARRÊT » signale un arrêt (3 m/s ou plus, puis moins de 1 m/s en 1 s, ballon tenu) avec l heure, le choix de la décision en cours et l adversaire le plus proche. En fin : le nombre de possessions, la vitesse moyenne et la part des pas sous 3 m/s de la fenêtre.
"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import conduite_avec_ballon_lot_60 as c  # noqa: E402


def pas_de(texte):
    mm, ss = texte.split(":")
    return int(round((int(mm) * 60 + float(ss)) * 10))


def heure(pas):
    s = pas / 10.0
    return "%d:%04.1f" % (int(s // 60), s % 60)


def main():
    if len(sys.argv) < 5:
        sys.exit(__doc__)
    m = c.charger(sys.argv[1], sys.argv[2])
    a, b = pas_de(sys.argv[3]), pas_de(sys.argv[4])
    tous, nb = [], 0
    for poss in c.possessions(m):
        if not (a <= poss["p0"] < b):
            continue
        nb += 1
        pas = list(c.pas_de_porteur(m, poss))
        if not pas:
            continue
        vit = [v for _, _, v, _, _, _ in pas]
        tous.extend(vit)
        cle = poss["cle"]
        x0, y0 = m["trames"][poss["p0"]][2][cle][0], m["trames"][poss["p0"]][2][cle][1]
        x1, y1 = m["trames"][poss["p1"]][2][cle][0], m["trames"][poss["p1"]][2][cle][1]
        dist = sum(v * c.DT for v in vit)
        adv0, _ = c.adversaire_proche(m, poss["p0"], cle)
        tranches = []
        for k in range(0, len(pas), 5):
            seg = vit[k:k + 5]
            tranches.append("%.1f" % (sum(seg) / len(seg)))
        motifs = "".join((mo or "?")[0].upper() for _, _, _, mo, _, _ in pas)
        print("%s %s%d %-8s arrivée %.1f m/s, %4.1f s, %5.1f m, adversaire %.1f m | %s | %s" % (
            heure(poss["p0"]), cle[0], cle[1], poss["situation"], poss["v_av"] if poss["v_av"] is not None else -1.0, len(pas) * c.DT, dist, adv0, " ".join(tranches), motifs))
        for fin, choix, adv in c.arrets(m, poss):
            print("      ARRÊT vers %s (choix : %s, adversaire %.1f m)" % (heure(fin), choix, adv))
    if tous:
        print("fenêtre %s à %s : %d possessions, %d pas de porteur, vitesse moyenne %.2f m/s, sous 3 m/s %.1f %%" % (
            heure(a), heure(b), nb, len(tous), sum(tous) / len(tous), 100.0 * sum(1 for v in tous if v < 3.0) / len(tous)))


if __name__ == "__main__":
    main()
