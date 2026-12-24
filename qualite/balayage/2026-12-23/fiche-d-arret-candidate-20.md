# Fiche d'arrêt du moteur : cas à rejouer (candidate, graines 1 à 20)

Chaque cas se rejoue par `./simu rejouer --cas N` (la page s'ouvre 5 s avant l'événement). Les listes sont tirées au hasard avec un tirage fixe : les mêmes d'une session à l'autre. **Aucun chiffre ne coche une ligne : tu regardes les cas et tu coches.**

## Ligne 1 : Gardien : il bouge, arrête certains tirs, en encaisse d'autres
- **tir_cadre** : 677 cas sur 20 matchs (16.93 par équipe et par match)
  - n° **1** : graine 2, minute 9.0, équipe A n°8, cadre → `./simu rejouer --cas 1`
  - n° **2** : graine 11, minute 26.0, équipe B n°11, cadre → `./simu rejouer --cas 2`
  - n° **3** : graine 13, minute 36.0, équipe B n°9, cadre → `./simu rejouer --cas 3`
  - n° **4** : graine 13, minute 42.0, équipe B n°11, cadre → `./simu rejouer --cas 4`
  - n° **5** : graine 20, minute 41.3, équipe B n°10, cadre → `./simu rejouer --cas 5`
- **arret** : 312 cas sur 20 matchs (7.80 par équipe et par match)
  - n° **6** : graine 2, minute 32.3, équipe A n°1, repousse → `./simu rejouer --cas 6`
  - n° **7** : graine 3, minute 46.6, équipe A n°1, repousse → `./simu rejouer --cas 7`
  - n° **8** : graine 12, minute 26.4, équipe A n°1, repousse → `./simu rejouer --cas 8`
  - n° **9** : graine 16, minute 2.5, équipe B n°1, capte → `./simu rejouer --cas 9`
  - n° **10** : graine 19, minute 65.3, équipe A n°1, repousse → `./simu rejouer --cas 10`

## Ligne 2 : Un tireur gêné tire moins bien qu'un tireur libre
- **tir_presse** : 475 cas sur 20 matchs (11.88 par équipe et par match)
  - n° **11** : graine 4, minute 20.0, équipe B n°11, cadre — adversaire le plus proche à 1.7 m → `./simu rejouer --cas 11`
  - n° **12** : graine 13, minute 41.3, équipe B n°6, cadre — adversaire le plus proche à 0.2 m → `./simu rejouer --cas 12`
  - n° **13** : graine 17, minute 34.8, équipe B n°10, non_cadre — adversaire le plus proche à 1.7 m → `./simu rejouer --cas 13`
  - n° **14** : graine 19, minute 6.2, équipe B n°11, cadre — adversaire le plus proche à 1.8 m → `./simu rejouer --cas 14`
  - n° **15** : graine 19, minute 65.3, équipe B n°10, cadre — adversaire le plus proche à 1.8 m → `./simu rejouer --cas 15`
- **tir_libre** : 315 cas sur 20 matchs (7.88 par équipe et par match)
  - n° **16** : graine 6, minute 17.0, équipe B n°10, non_cadre — adversaire le plus proche à 5.2 m → `./simu rejouer --cas 16`
  - n° **17** : graine 8, minute 56.3, équipe A n°11, contre — adversaire le plus proche à 4.5 m → `./simu rejouer --cas 17`
  - n° **18** : graine 10, minute 4.0, équipe A n°10, cadre — adversaire le plus proche à 5.5 m → `./simu rejouer --cas 18`
  - n° **19** : graine 16, minute 33.8, équipe A n°9, non_cadre — adversaire le plus proche à 4.4 m → `./simu rejouer --cas 19`
  - n° **20** : graine 20, minute 26.9, équipe A n°10, non_cadre — adversaire le plus proche à 5.4 m → `./simu rejouer --cas 20`

## Ligne 3 : Défense de la surface (obligatoire)
- **attaque_surface** : 929 cas sur 20 matchs (23.23 par équipe et par match)
  - n° **21** : graine 4, minute 6.4, équipe A n°10, cadre — à 10.8 m de la ligne de but → `./simu rejouer --cas 21`
  - n° **22** : graine 5, minute 18.1, équipe A n°11, cadre — à 15.6 m de la ligne de but → `./simu rejouer --cas 22`
  - n° **23** : graine 6, minute 9.2, équipe B n°11, cadre — à 11.0 m de la ligne de but → `./simu rejouer --cas 23`
  - n° **24** : graine 6, minute 48.4, équipe B n°10, cadre — à 3.5 m de la ligne de but → `./simu rejouer --cas 24`
  - n° **25** : graine 9, minute 42.7, équipe A n°7, cadre — à 11.0 m de la ligne de but → `./simu rejouer --cas 25`

## Ligne 4 : Penalty rare, sur faute nette
- **penalty** : 116 cas sur 20 matchs (2.90 par équipe et par match)
  - n° **26** : graine 2, minute 4.6, équipe A n°11, jouee → `./simu rejouer --cas 26`
  - n° **27** : graine 3, minute 16.9, équipe B n°11, jouee → `./simu rejouer --cas 27`
  - n° **28** : graine 6, minute 63.3, équipe A n°10, jouee → `./simu rejouer --cas 28`
  - n° **29** : graine 20, minute 6.5, équipe A n°9, jouee → `./simu rejouer --cas 29`
  - n° **30** : graine 20, minute 62.3, équipe A n°11, jouee → `./simu rejouer --cas 30`

## Ligne 5 : Corners
- **corner** : 51 cas sur 20 matchs (1.28 par équipe et par match)
  - n° **31** : graine 10, minute 48.5, équipe A n°9, jouee → `./simu rejouer --cas 31`
  - n° **32** : graine 12, minute 26.6, équipe B n°9, jouee → `./simu rejouer --cas 32`
  - n° **33** : graine 13, minute 28.8, équipe B n°6, jouee → `./simu rejouer --cas 33`
  - n° **34** : graine 13, minute 34.0, équipe A n°6, jouee → `./simu rejouer --cas 34`
  - n° **35** : graine 14, minute 31.2, équipe B n°9, jouee → `./simu rejouer --cas 35`

## Ligne 6 : Fautes sifflées sur de vrais contacts, coups francs
- **faute** : 392 cas sur 20 matchs (9.80 par équipe et par match)
  - n° **36** : graine 3, minute 50.1, équipe B n°7, coup_franc → `./simu rejouer --cas 36`
  - n° **37** : graine 4, minute 7.0, équipe B n°10, coup_franc → `./simu rejouer --cas 37`
  - n° **38** : graine 11, minute 22.6, équipe A n°2, coup_franc → `./simu rejouer --cas 38`
  - n° **39** : graine 16, minute 64.9, équipe A n°8, coup_franc → `./simu rejouer --cas 39`
  - n° **40** : graine 18, minute 27.7, équipe B n°7, coup_franc → `./simu rejouer --cas 40`
- **coup_franc** : 277 cas sur 20 matchs (6.93 par équipe et par match)
  - n° **41** : graine 2, minute 10.0, équipe B n°4, jouee → `./simu rejouer --cas 41`
  - n° **42** : graine 9, minute 2.5, équipe B n°11, jouee → `./simu rejouer --cas 42`
  - n° **43** : graine 12, minute 15.5, équipe B n°7, jouee → `./simu rejouer --cas 43`
  - n° **44** : graine 15, minute 17.2, équipe B n°7, jouee → `./simu rejouer --cas 44`
  - n° **45** : graine 17, minute 39.5, équipe B n°8, jouee → `./simu rejouer --cas 45`

## Ligne 7 : Jaunes plus fréquents que rouges
- **jaune** : 109 cas sur 20 matchs (2.73 par équipe et par match)
  - n° **46** : graine 2, minute 7.5, équipe B n°3, deuxieme_jaune — attaque_prometteuse → `./simu rejouer --cas 46`
  - n° **47** : graine 2, minute 16.9, équipe B n°4, jaune — occasion_nette → `./simu rejouer --cas 47`
  - n° **48** : graine 3, minute 17.3, équipe B n°4, jaune — par_derriere → `./simu rejouer --cas 48`
  - n° **49** : graine 13, minute 0.2, équipe B n°4, jaune — par_derriere → `./simu rejouer --cas 49`
  - n° **50** : graine 14, minute 60.8, équipe B n°2, jaune — attaque_prometteuse → `./simu rejouer --cas 50`
- **rouge** : 4 cas sur 20 matchs (0.10 par équipe et par match) ⚠ moins de 5 cas
  - n° **51** : graine 2, minute 22.1, équipe B n°4, rouge — occasion_nette → `./simu rejouer --cas 51`
  - n° **52** : graine 3, minute 28.4, équipe B n°3, rouge — occasion_nette → `./simu rejouer --cas 52`
  - n° **53** : graine 11, minute 4.6, équipe A n°4, rouge — occasion_nette → `./simu rejouer --cas 53`
  - n° **54** : graine 17, minute 60.3, équipe A n°3, rouge — occasion_nette → `./simu rejouer --cas 54`

## Ligne 9 : Variété : centres, longs ballons, dribbles
- **centre** : 65 cas sur 20 matchs (1.63 par équipe et par match)
  - n° **55** : graine 1, minute 32.4, équipe B n°11, recue → `./simu rejouer --cas 55`
  - n° **56** : graine 9, minute 39.3, équipe A n°6, contree → `./simu rejouer --cas 56`
  - n° **57** : graine 13, minute 24.9, équipe A n°7, recue → `./simu rejouer --cas 57`
  - n° **58** : graine 13, minute 28.8, équipe B n°6, interceptee → `./simu rejouer --cas 58`
  - n° **59** : graine 18, minute 3.1, équipe B n°6, contree → `./simu rejouer --cas 59`
- **long_ballon** : 780 cas sur 20 matchs (19.50 par équipe et par match)
  - n° **60** : graine 3, minute 58.5, équipe B n°9, recue — 46 m → `./simu rejouer --cas 60`
  - n° **61** : graine 6, minute 8.0, équipe B n°1, recue — 33 m → `./simu rejouer --cas 61`
  - n° **62** : graine 10, minute 35.3, équipe B n°1, recue — 35 m → `./simu rejouer --cas 62`
  - n° **63** : graine 14, minute 41.2, équipe A n°7, contree — 37 m → `./simu rejouer --cas 63`
  - n° **64** : graine 20, minute 10.7, équipe A n°1, recue — 31 m → `./simu rejouer --cas 64`
- **dribble** : 599 cas sur 20 matchs (14.98 par équipe et par match)
  - n° **65** : graine 7, minute 26.5, équipe B n°8, ballon_gagne — ballon_gagne → `./simu rejouer --cas 65`
  - n° **66** : graine 8, minute 58.1, équipe A n°10, faute — faute → `./simu rejouer --cas 66`
  - n° **67** : graine 9, minute 3.7, équipe A n°4, ballon_gagne — ballon_gagne → `./simu rejouer --cas 67`
  - n° **68** : graine 14, minute 56.7, équipe A n°11, defenseur_elimine — defenseur_elimine → `./simu rejouer --cas 68`
  - n° **69** : graine 18, minute 1.2, équipe B n°3, ballon_gagne — ballon_gagne → `./simu rejouer --cas 69`

## Ligne 10 : Têtes : duel aérien lisible
- **tete** : 1873 cas sur 20 matchs (46.83 par équipe et par match)
  - n° **70** : graine 4, minute 34.0, équipe B n°11, remise — remise → `./simu rejouer --cas 70`
  - n° **71** : graine 4, minute 48.8, équipe A n°10, remise — remise → `./simu rejouer --cas 71`
  - n° **72** : graine 9, minute 6.2, équipe B n°11, remise — remise → `./simu rejouer --cas 72`
  - n° **73** : graine 11, minute 44.1, équipe A n°10, remise — remise → `./simu rejouer --cas 73`
  - n° **74** : graine 17, minute 40.4, équipe A n°11, remise — remise → `./simu rejouer --cas 74`
- **duel_aerien** : 313 cas sur 20 matchs (7.83 par équipe et par match)
  - n° **75** : graine 2, minute 12.9, équipe B n°4, tete_gagnee — tete_gagnee → `./simu rejouer --cas 75`
  - n° **76** : graine 2, minute 29.1, équipe A n°2, tete_gagnee — tete_gagnee → `./simu rejouer --cas 76`
  - n° **77** : graine 12, minute 24.4, équipe B n°3, tete_gagnee — tete_gagnee → `./simu rejouer --cas 77`
  - n° **78** : graine 13, minute 61.4, équipe B n°10, tete_gagnee — tete_gagnee → `./simu rejouer --cas 78`
  - n° **79** : graine 20, minute 22.9, équipe B n°10, tete_gagnee — tete_gagnee → `./simu rejouer --cas 79`

## Ligne 8 (obligatoire) : une équipe nettement plus forte domine
Se regarde sur le scénario de mesure « differencie » (équipe forte contre équipe faible), pas sur ces graines : `./simu lot --matchs 20 --differencie --avec-fermeture-des-lignes --avec-sortir-ou-tenir --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert --avec-lot-12 --avec-lot-13 --avec-lot-14 --avec-lot-14b --avec-lot-15`.

## Ligne 11 (obligatoire) : un match rejoué ressemble à un match
- graine 1, 15 minutes à regarder : `./simu rejouer --graine 1 --a 20:00 --lots candidate`
- graine 2, 15 minutes à regarder : `./simu rejouer --graine 2 --a 20:00 --lots candidate`
- graine 3, 15 minutes à regarder : `./simu rejouer --graine 3 --a 20:00 --lots candidate`

## Contrôles automatiques
- **Ligne 13** (aucun match bloqué : 20 matchs sur 20 vont au bout) : **OK**
- **Ligne 14** (même graine = même match ; jeu éteint = empreintes de référence) : **OK** — graine 42 rejouée deux fois : a181.2c32.b704 et a181.2c32.b704 (identiques) ; jeu éteint : 6adb.4c65.52ef (référence 6adb.4c65.52ef, identique). Les tests automatiques se lancent par `./simu verifier`.
- **Ligne 12** (tests de sens, 14 tests) : non lancée ici (lourde : 13 scénarios × 10 matchs dans la configuration). Option `--tests-de-sens`.
