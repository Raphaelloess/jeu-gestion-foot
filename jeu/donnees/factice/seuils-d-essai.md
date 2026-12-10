# Seuils d'essai du moteur factice

Ce fichier est lu par la commande `./simu lot`. Il sert pendant le socle seulement, pour prouver
que la chaîne marche : jouer des matchs, les mesurer, comparer à des fourchettes, dire VERT ou ROUGE.

**Ces seuils n'ont aucune valeur de football.** Le moteur factice fait rebondir un ballon entre des
pastilles ; les fourchettes ci-dessous sont simplement posées autour de ce qu'il produit avec ses
réglages par défaut (`donnees/factice/reglages.json`).

Comment l'écrire :

- seules les lignes qui commencent par une barre verticale sont lues par l'outil ; le reste est du texte libre ;
- les huit colonnes sont toujours celles-ci, dans cet ordre ;
- les nombres s'écrivent avec un point : 2.5 et pas 2,5 ;
- la colonne `grandeur` doit porter un nom que le module Mesures connaît, sinon la ligne s'affiche « NON MESURÉ ».

| test | grandeur | scenario | minimum | maximum | unite | etape | source |
|---|---|---|---|---|---|---|---|
| ESSAI-1 | rebonds_par_match | essai | 950 | 1050 | rebonds par match | socle | seuil d'essai, sans valeur de football |
| ESSAI-2 | ecart_typique_des_signaux | essai | 10 | 16 | signaux | socle | seuil d'essai, sans valeur de football |
| ESSAI-3 | part_des_contacts_A | essai | 0.45 | 0.55 | du total des contacts | socle | seuil d'essai, sans valeur de football |
| ESSAI-4 | contacts_par_match_B | essai | 160 | 200 | contacts par match | socle | seuil d'essai, sans valeur de football |
| ESSAI-5 | distance_du_ballon_par_match | essai | 60000 | 70000 | mètres par match | socle | seuil d'essai, sans valeur de football |
| ESSAI-6 | hauteur_moyenne_du_ballon | essai | 1.2 | 1.35 | mètres | socle | seuil d'essai, sans valeur de football |

Ce que chaque ligne mesure :

- `ESSAI-1` : tirée des événements seuls ; un total divisé par le nombre de matchs.
- `ESSAI-2` : tirée des événements seuls ; un écart typique entre matchs.
- `ESSAI-3` : par équipe (équipe A) ; un rapport de deux totaux.
- `ESSAI-4` : par équipe (équipe B) ; un total divisé par le nombre de matchs.
- `ESSAI-5` : tirée des positions ; un total divisé par le nombre de matchs.
- `ESSAI-6` : tirée des positions ; un rapport de deux totaux.
