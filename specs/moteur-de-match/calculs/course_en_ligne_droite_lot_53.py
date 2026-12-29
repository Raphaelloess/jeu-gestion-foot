#!/usr/bin/env python3
"""Lot 53 : la course en ligne droite du moteur, comparée à la mesure du réel (Preissler et coll., Scientific Reports 2023, PMC9807573 : 20 m lancés de l'arrêt, joueuses professionnelles, 22,39 km/h sans ballon
et 20,37 km/h avec ballon, soit un rapport de 0,91 ; zigzag de 20 m 13,81 km/h).

Le calcul reprend la loi du moteur (Match.Agents.Etat/CopieQuiSePose.Pas, R7 et R8) pour un joueur qui part de l'arrêt vers un point lointain, en ligne droite : à chaque pas de 0,1 s l'écart entre la vitesse voulue
(la vitesse maximale du joueur, ou sa part « conduite.part_vitesse » avec le ballon) et sa vitesse actuelle est rattrapé de « limite » au plus, avec limite = accélération maximale × (1 + part_demarrage × (1 − 2 × part))
× 0,1 s et part = vitesse / vitesse maximale (bornée à 1). Valeurs : donnees/reglages/agents.json (vitesse_plancher 5, vitesse_etendue 4, acceleration_plancher 2, acceleration_etendue 4, part_demarrage 0,25,
conduite.part_vitesse 0,8) pour un joueur d'attributs 50. Ce n'est pas la mesure d'un match : c'est ce que la loi de la Physique donne en ligne droite ; le moteur n'est pas réglé sur ce calcul.

Usage : python3 -I specs/moteur-de-match/calculs/course_en_ligne_droite_lot_53.py [attribut_vitesse attribut_acceleration part_vitesse_avec_ballon]
"""
import sys


def temps_sur(distance, vmax, amax, part_demarrage):
    v, x, t = 0.0, 0.0, 0.0
    dt = 0.1
    while x < distance:
        part = min(1.0, v / vmax)
        limite = amax * (1.0 + part_demarrage * (1.0 - 2.0 * part)) * dt
        ecart = vmax - v
        v += ecart if ecart <= limite else limite
        x += v * dt
        t += dt
    # interpolation du dernier pas
    return t - (x - distance) / v


def main():
    attribut_vitesse = float(sys.argv[1]) if len(sys.argv) > 1 else 50.0
    attribut_acceleration = float(sys.argv[2]) if len(sys.argv) > 2 else 50.0
    part_balle = float(sys.argv[3]) if len(sys.argv) > 3 else 0.8
    vmax = 5.0 + 4.0 * attribut_vitesse / 100.0
    amax = 2.0 + 4.0 * attribut_acceleration / 100.0
    print(f"Joueur d'attributs vitesse {attribut_vitesse:g} et accélération {attribut_acceleration:g} : vitesse maximale {vmax:.2f} m/s, accélération {amax:.2f} m/s², part avec le ballon {part_balle:g}")
    for distance in (10.0, 20.0, 30.0):
        t0 = temps_sur(distance, vmax, amax, 0.25)
        t1 = temps_sur(distance, vmax * part_balle, amax, 0.25)
        print(f"  {distance:g} m lancés de l'arrêt : sans ballon {t0:.2f} s ({distance / t0:.2f} m/s, {3.6 * distance / t0:.1f} km/h) ; avec ballon {t1:.2f} s ({distance / t1:.2f} m/s, {3.6 * distance / t1:.1f} km/h) ; rapport {t0 / t1:.2f}")
    print("Réel (Preissler et coll. 2023, 20 m, joueuses professionnelles) : sans ballon 22,39 km/h (6,22 m/s) ; avec ballon 20,37 km/h (5,66 m/s) ; rapport 0,91.")


if __name__ == "__main__":
    main()
