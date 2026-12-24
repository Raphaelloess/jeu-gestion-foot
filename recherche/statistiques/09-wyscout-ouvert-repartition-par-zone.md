# Répartition des actions par zone du terrain (données ouvertes Wyscout, saison 2017-18)

*Calculé le 2026-12-25 par le fil « fin du moteur » (calcul, pas lecture d'article). Comportement réel, jamais une cible.*

**Source** : Pappalardo et al., « A public data set of spatio-temporal match events in soccer competitions », Scientific Data 2019 ; jeu de données figshare 7770599 (`events.zip`, 77 Mo) ; 1 941 matchs, 3 251 294 événements (cinq championnats et l'Euro 2016). Positions de 0 à 100 ; x vers le but attaqué, y sur la largeur.

**Méthode** : zone = (profondeur : dernier tiers x ≥ 66,7, milieu, défense) × (largeur : aile y ≤ 20 ou ≥ 80, demi-espace 20-33,3 et 66,7-80, axe). Un événement est compté à sa position de départ. L'aile ainsi définie correspond à |y| ≥ 20 m du moteur (seuil `centre.largeur_min`). Les événements défensifs et les coups de pied arrêtés sont inclus : lecture de sens, pas de taux exact.

**Résultats**
1. Répartition des événements du **dernier tiers** : aile 54 % (481 759), demi-espaces 22 % (196 253), axe 24 % (217 047). Dans le milieu de terrain : aile 46 %.
2. Dans le dernier tiers sur l'aile : passes simples 30,6 %, **duels au sol offensifs (dribbles) 15,2 %**, **centres 9,8 %**, remises en touche 6,3 %, corners 4,0 %.
3. Dans le dernier tiers dans l'axe : passes 26,7 %, tirs 14,4 %, duels aériens 13,1 %.
4. **Centres : 32,1 par match, 16,1 par équipe** (confirme les 17 à 18 des fiches 06 et 14).

**Non tiré de cette base** : conduites de balle (Wyscout n'a pas d'événement « conduite » ; les parts conduite, rentrer, retrait de la fiche 15 restent non trouvées), pied fort.

**Comment vérifier** : télécharger `events.zip` du lien figshare, lire `events_*.json` (champs `positions[0].x/y`, `eventName`, `subEventName`) ; le script est celui du fil (comptage par zone).

## Valeur des lieux calculée sur les mêmes données (xT, méthode de Singh)
Grille 16 (profondeur) × 12 (largeur) ; p(tir), p(but sachant le tir), p(passe réussie vers chaque case) tirés des 1 941 matchs (hors Euro) ; 60 itérations. Fichier : `recherche/statistiques/09b-xt-wyscout-grille-16x12.csv`. Lecture : valeurs au but (colonne 16) : 0,41 et 0,39 dans l'axe, 0,14 et 0,12 aux cases voisines, 0,03 à 0,05 vers la touche ; **mais** la valeur des cases d'aile du dernier tiers (colonnes 13 à 15, lignes 0-2 et 9-11) est 0,03 à 0,05, soit 2 à 3 fois celle de la même profondeur au milieu de terrain (0,01 à 0,02). Réserve : xT est une valeur d'une action en un coup ; il ne décrit pas pourquoi les joueurs vont sur l'aile (l'espace), et la base compte les tirs de tous types.
