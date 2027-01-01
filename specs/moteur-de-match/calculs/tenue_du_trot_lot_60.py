#!/usr/bin/env python3
"""Lot 60 : une attente qui commence en course tient-elle le trot ? (mesure qui a fait ajouter la marge de calcul à R290 ; aucun moteur touché)

  python3 -I specs/moteur-de-match/calculs/tenue_du_trot_lot_60.py NOM=journal:decisions,journal:decisions,... [NOM2=...]

Les « attentes » mesurées : une suite d'au moins 8 pas de motif « temporisation » qui suit un pas de conduite à 3 m/s ou plus, avec un adversaire de champ à 2,5 m ou plus pendant ces 8 pas
(R290 ne protège le ballon qu'à moins de 1,5 m : « attente_course.protection »). Pour chacune : la vitesse du porteur au 8e pas d'attente. « tient » = entre 1,8 et 2,6 m/s (le trot de R290 est 2,0) ; « plus bas » = sous 1,8 m/s
(le porteur s'est arrêté) ; « plus haut » = au-dessus de 2,6 m/s.
"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import conduite_avec_ballon_lot_60 as c  # noqa: E402


def attentes(chemins):
    sortie = []
    for chemin in chemins:
        m = c.charger(*chemin.split(":"))
        for poss in c.possessions(m):
            pas = list(c.pas_de_porteur(m, poss))
            i = 0
            while i < len(pas):
                if pas[i][3] == "temporisation" and i > 0 and pas[i - 1][2] >= 3.0 and pas[i - 1][3] == "conduite":
                    j = i
                    while j < len(pas) and pas[j][3] == "temporisation":
                        j += 1
                    seg = pas[i:j]
                    if len(seg) >= 8 and min(s[4] for s in seg[:8]) >= 2.5:
                        sortie.append(seg[7][2])
                    i = j
                else:
                    i += 1
    return sortie


def main():
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    for arg in sys.argv[1:]:
        nom, liste = arg.split("=", 1)
        v = sorted(attentes(liste.split(",")))
        if not v:
            print(nom, ": aucune attente")
            continue
        tient = sum(1 for x in v if 1.8 <= x <= 2.6)
        bas = sum(1 for x in v if x < 1.8)
        haut = len(v) - tient - bas
        print("%s : %d attentes ; tient le trot %d (%.0f %%) ; plus bas %d (%.0f %%) ; plus haut %d ; vitesse au 8e pas : p10 %.2f, médiane %.2f, p90 %.2f" % (
            nom, len(v), tient, 100.0 * tient / len(v), bas, 100.0 * bas / len(v), haut, v[len(v) // 10], v[len(v) // 2], v[9 * len(v) // 10]))


if __name__ == "__main__":
    main()
