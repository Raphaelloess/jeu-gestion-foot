#!/usr/bin/env python3
"""
Intervalles de Wilson à 95 % (z = 1,96) pour les grandeurs du lot qui sont des fréquences (tâche 1.5b).

Sans argument : recalcule les marges écrites dans specs/equilibrage/seuils.md, section « L'incertitude de la mesure »
(850 000 passes, 23 000 tirs : le plus petit volume que le football réel donnerait en 1 000 matchs).

Avec un fichier matchs.csv d'un lot (`./simu lot`) : calcule, pour le scénario « base », l'intervalle de Wilson de
ETA2 (taux de passes réussies), FRA1 (part de tirs cadrés) et ETA4 (tirs pour 100 passes), et dit si la fourchette
du tableau des seuils est dans l'intervalle, au-dessus ou en dessous.

Limite connue : Wilson suppose des essais indépendants ; les passes d'un même match ne le sont pas. L'intervalle
est donc plus étroit que l'incertitude réelle. Il ne sert qu'à lire un ROUGE ou un VERT de justesse.
"""
import csv
import math
import sys

Z = 1.96
FOURCHETTES = {  # nom: (minimum, maximum, multiplicateur)
    "ETA2 taux de passes réussies (%)": (77, 86, 100),
    "FRA1 part de tirs cadrés (%)": (35, 41, 100),
    "ETA4 tirs pour 100 passes": (2.5, 3.4, 100),
}


def wilson(succes, essais):
    """Intervalle de Wilson d'une fréquence : (bas, haut), entre 0 et 1."""
    if essais == 0:
        return None
    p = succes / essais
    d = 1 + Z * Z / essais
    centre = (p + Z * Z / (2 * essais)) / d
    marge = Z * math.sqrt(p * (1 - p) / essais + Z * Z / (4 * essais * essais)) / d
    return centre - marge, centre + marge


def marges_du_fichier_des_seuils():
    print("Marges de seuils.md (95 %), aux bornes du tableau :")
    for nom, p, n, facteur in [
        ("ETA2 à 77 %, 850 000 passes", 0.77, 850000, 100),
        ("ETA4 à 2,5 tirs pour 100 passes", 0.025, 850000, 100),
        ("FRA1 à 35 %, 23 000 tirs", 0.35, 23000, 100),
        ("FRA1 à 41 %, 23 000 tirs", 0.41, 23000, 100),
    ]:
        bas, haut = wilson(p * n, n)
        print(f"  {nom:40} de {bas * facteur:.2f} à {haut * facteur:.2f}")


def du_lot(chemin):
    sommes = {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in csv.DictReader(f, delimiter=";"):
            if ligne.get("scenario", "base") != "base":
                continue
            for cle in ("passes_reussies", "passes_jugees", "tirs_cadres", "tirs_juges", "tirs", "passes_tentees"):
                sommes[cle] = sommes.get(cle, 0) + int(ligne[cle])
    cas = [
        ("ETA2 taux de passes réussies (%)", sommes["passes_reussies"], sommes["passes_jugees"]),
        ("FRA1 part de tirs cadrés (%)", sommes["tirs_cadres"], sommes["tirs_juges"]),
        ("ETA4 tirs pour 100 passes", sommes["tirs"], sommes["passes_tentees"]),
    ]
    for nom, succes, essais in cas:
        mini, maxi, facteur = FOURCHETTES[nom]
        bas, haut = wilson(succes, essais)
        mesure = succes / essais * facteur
        bas, haut = bas * facteur, haut * facteur
        if haut < mini:
            place = "intervalle entièrement en dessous de la fourchette"
        elif bas > maxi:
            place = "intervalle entièrement au-dessus de la fourchette"
        elif bas >= mini and haut <= maxi:
            place = "intervalle entièrement dans la fourchette"
        else:
            place = "l'intervalle touche une borne : le hasard peut décider"
        print(f"{nom:36} mesuré {mesure:7.3f}  Wilson 95 % de {bas:7.3f} à {haut:7.3f}  fourchette {mini} à {maxi} : {place}")


if __name__ == "__main__":
    if len(sys.argv) == 1:
        marges_du_fichier_des_seuils()
    elif len(sys.argv) == 2:
        du_lot(sys.argv[1])
    else:
        print(__doc__)
        sys.exit(2)
