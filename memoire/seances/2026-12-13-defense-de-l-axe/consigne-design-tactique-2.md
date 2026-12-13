# Consigne de design-tactique, tour 2 : trancher les points de fond de la relecture (2026-12-13)

La relecture de `design-technique` (`memoire/seances/2026-12-13-defense-de-l-axe/design-technique.md`) juge R97 à R101 codables après retouches. Le calcul `specs/moteur-de-match/calculs/proteger_axe.py` a tourné (sortie : `proteger_axe-sortie.txt`, même dossier) : « RÉSULTAT : aucun écart », toutes les cibles de S49 à S51 sont dans le triangle.

Tranche dans la spec, avec la recherche `recherche/tactique/04-proteger-l-axe.md` (pas de nouvelle recherche web), les six problèmes de fond (lignes 6 à 11 du rapport) et la ligne 5 (S50 au cran 1) et 14 (A5 membre de la ligne en S51) :
1. Frontière à 25 m : saut de 5,74 m de la cible pour 10 cm de ballon. Propose une entrée progressive ou une marge, comme R18.
2. Ballon sur le côté : un central descend de 3,6 m sous sa ligne ; dis l'effet sur le hors-jeu (R26, R62) et si c'est voulu.
3. Deux fermeurs du même côté sur la même ligne de tir : corrige R100.
4. Fermeur qui devient désigné, les deux finissent alignés : dis si c'est voulu.
5. Allure des fermeurs et du couvreur (R28, 0,7) : garde ou change, avec une source ; sans source, mets-le aux valeurs à valider par Raphaël.
6. Ballon mort près du but (coup franc, touche) : dis ce qui joue.
Règles fixes : reproduire le vrai football, jamais viser un chiffre ; une valeur sans source va à la liste « à valider par Raphaël » (points 47 et suivants), elle n'est pas inventée comme sûre.

Si un choix change un nombre de S49 à S51, mets à jour la situation et dis-le : le CEO relancera le calcul.

Format du rapport (imposé) : 12 lignes au plus, numérotées : une ligne par point (décision, source ou « sans source »), puis NOMBRES CHANGÉS, VALEURS À VALIDER PAR RAPHAËL, FICHIERS. Ajoute ton rapport mot pour mot en section « Tour 2 » de `memoire/seances/2026-12-13-defense-de-l-axe/design-tactique.md`.
