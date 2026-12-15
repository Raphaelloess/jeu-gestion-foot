#!/usr/bin/env python3
"""
Correction du 2026-12-15 (lecture du passeur jusqu'à la rencontre, points lus au centième, terme de réception) :
les scènes de test de R104 écrites avant elle, relues avec la correction, pour reposer celles qui perdent leur sens.
Écrit par tech-moteur-ia le 2026-12-15 ; lit retarder_anticiper.py et passeur_ligne.py (un seul exemplaire des calculs).
Ne vise aucun chiffre : il dit, pour chaque place, si le défenseur est candidat, s'il a un point de coupe C, son retard
à la coupe, le terme de réception de la passe et l'avance de la passe sur la meilleure autre option.

Scènes :
  1. « R104, un seul par lecture » et « un seul à la fois » : comme S55 (A7 (40 ; 0), A10 (59,21 ; 0)), deux défenseurs
     à 100 d'anticipation, B5 en (54 ; v) et B6 en (54 ; −v'), B3 (66 ; −25) et B4 (66 ; 25) loin derrière.
  2. « Anticipation [11], preneur » : A7 (82 ; 0), A10 (92 ; −4), A9 (97 ; 8) ; B5 en (90 ; 6) puis (90 ; −4) ;
     B4 (103 ; 0) et B6 (103 ; 12). En (90 ; −4), B5 est désormais déjà à l'heure pour A10 (retard négatif) : la place
     du test devient (90 ; −4,5), où il n'est candidat que pour A10.
Places retenues pour la scène 1 : (54 ; ±3,5) (pr = 0, même retard, B5 part au plus petit numéro) et B6 en (54 ; −3,3)
(plus petit retard, pr = 0,034 : c'est lui qui part).
Lancer : python3 specs/moteur-de-match/calculs/places_du_15.py > specs/moteur-de-match/calculs/places_du_15-sortie.txt
"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import retarder_anticiper as RA  # noqa: E402
import defense as D  # noqa: E402

RA.regle(False)                      # la correction du 15
REACTION_100 = D.reaction_en_secondes(100)
REACTION_50 = D.reaction_en_secondes(50)


def lire_defenseur(porteur, receveur, b, reaction):
    e, ou = RA.retard_a_la_coupe(porteur, receveur, receveur, b, reaction)
    c = RA.point_de_coupe_devant(porteur, receveur, receveur, b)
    candidat = e is not None and 0.0 < e <= reaction and c is not None
    return e, c, candidat


def scene_deux(v5, v6):
    """
    Retards à la coupe, points de coupe et terme de réception pr de la passe vers A10. Les notes ne sont pas refaites
    ici : avec pr = 0 elles sont celles d'avant la correction, où les deux défenseurs lisaient la passe « évidente »
    (test du moteur du 14) ; un pr non nul baisse la passe de passe.perte_pression × pr × sa valeur (S55 : 0,0026
    pour pr = 0,097), assez, pour (54 ; ±3) (pr = 0,194), pour la faire passer sous lecture.ecart_evident.
    """
    a7, a10 = (40.0, 0.0), (59.21, 0.0)
    b5, b6 = (54.0, v5), (54.0, v6)
    pr = RA.passeur_ligne.pression_reception(a7, a10, a10, [b5, b6])
    print("  B5 (54 ; %.2f), B6 (54 ; %.2f) : terme de réception pr %.3f" % (v5, v6, pr))
    for nom, b in (("B5", b5), ("B6", b6)):
        e, c, cand = lire_defenseur(a7, a10, b, REACTION_100)
        print("     %s : retard à la coupe %s, C %s, candidat %s" % (nom, RA.ecrire_retard(e) if e is not None else "dans ses jambes",
              "aucun" if c is None else "Q_%d (%.2f ; %.2f)" % (c[0], c[2][0], c[2][1]), "oui" if cand else "non"))


def scene_preneur(b5):
    a7, a10, a9 = (82.0, 0.0), (92.0, -4.0), (97.0, 8.0)
    print("  B5 en (%.2f ; %.2f), réaction %.2f s :" % (b5[0], b5[1], REACTION_50))
    for nom, x in (("A9", a9), ("A10", a10)):
        e, c, cand = lire_defenseur(a7, x, b5, REACTION_50)
        print("     vers %s : retard à la coupe %s, C %s, candidat %s" % (nom, RA.ecrire_retard(e) if e is not None else "dans ses jambes",
              "aucun" if c is None else "Q_%d (%.2f ; %.2f)" % (c[0], c[2][0], c[2][1]), "oui" if cand else "non"))


def main():
    print("1. Deux défenseurs à 100 d'anticipation, scène de S55 (correction du 15)")
    for v5, v6 in ((3.0, -3.0), (3.0, -2.8), (3.5, -3.5), (3.5, -3.3), (3.8, -3.8), (3.8, -3.6), (4.0, -4.0), (4.0, -3.8)):
        scene_deux(v5, v6)
    print("2. Preneur (scène de « Anticipation [11] », correction du 15)")
    for b5 in ((90.0, 6.0), (90.0, -4.0), (89.0, -4.5), (90.0, -4.5), (90.0, -5.0)):
        scene_preneur(b5)
    return 0


if __name__ == "__main__":
    sys.exit(main())
