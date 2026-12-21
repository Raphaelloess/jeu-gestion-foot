# Cohérence : specs/progression/01-regles-progression.md

VERDICT : À REPRENDRE (écarts à corriger + points à faire valider par Raphaël). Aucune vérité affichée : pas de note globale, pas de valeur marchande, pas de jauge de moral. Pas de point d'action, pas de vrai nom, pas de hors-périmètre. Les clubs adverses suivent les mêmes règles.
CHAPITRES LUS : 03, 09, 10, 13 ; fiches 01 et 02 ; modèle de données 4.1 ; `questions-tranchees.md` (aucune entrée sur le sujet).

## (1) Chiffres qui ne collent pas à la recherche
- P39 / critère 5 : la spec annonce « environ 9 fois sur 10 aux trois niveaux ». Mon calcul à partir de ses formules donne environ 90 % à n=0 et à n=50, mais environ 82 % à n=100 (ε ~ N(0 ; 0,15), fourchette ± 20 %). À corriger : soit la formule, soit le critère.
- P35 intro : « reprise du tableau de la fiche 02, 24 lignes ». La fiche en a 19. Les lignes Quadriceps, Mollet et les 3 « Autre » sont des ajouts.
- P35 syndesmose : « 34 (moyenne 39) ». La fiche ne donne que la moyenne 39 j, pas de médiane 34. Même cas pour les médianes 5 / 16 / 45 des 3 lignes « Autre » : non marquées ✱.
- P35 ischio structurel : s = 12,0, alors que la fiche donne 13,8 ou 11,9 « à vérifier » (S7-B). La valeur n'est pas marquée ✱.
- P39 : la fiche propose ± 50 à 100 % de la médiane pour un soigneur moyen. La spec donne w = 0,5 (borne basse), et c'est un pourcentage de E, pas de la médiane.
- Choix de jeu 1 : « ±30 % du gain annuel ». Or E va de 0,5 à 1,3, donc de -50 % à +30 %.

## (2) « Sans source » mal étiqueté ou sans ligne V
- Sans source mais non marqué : P32 (séance de 1,5 h) ; P24 et P31 (effet du professionnalisme sur r : la fiche 02 S3 dit « aucune source », jamais citée) ; P36 (facteur 1,05 - 0,10 × prof) ; P42 (seuils 0,9 / 0,75) ; P9 (ampleur ±2 ans de la maturité, et formule (24 - âge)/6) ; P20 (réserve comptée 0,5, seuils 0,30 / 0,60).
- Critère 4 : « 2 à 3 blessures par joueur et par saison ». La fiche 02 dit explicitement « sans source » pour ce nombre. Il est présenté comme un critère sans étiquette ni V.
- Choix 3 : « le doc veut des carrières longues pour les gardiens et centraux ». Aucun des chapitres 03, 09, 10, 13 ne le dit, et le mot n'apparaît nulle part dans `conception/version-independant/`. AJOUTE.

## (3) Écarts avec le doc ou le modèle 4.1
- CONTREDIT, chapitre 10 « une trentaine de blessures » : le catalogue en a 24, et chaque blessure doit avoir « une gravité ». Il n'y a pas de colonne gravité (les classes légère / moyenne / grave ne sont définies que dans le contrôle).
- AJOUTE, P2, P17 et le chapitre 9 : « pas de séance un jour de match » n'est pas dans le doc, qui dit « un ou deux créneaux par jour ». P17 affirme « 3 à 4 créneaux restent » à deux matchs. Rien dans les règles ne le produit : 5 jours libres × 2 créneaux = 10. Le doc dit « presque rien pour apprendre du nouveau ».
- AJOUTE : `fatigue_fond`, `Fe`, `minutes_52s`, `minutes_28j`, `historique_blessures`. Le chapitre 3 ne donne qu'une « fatigue » et une « forme ».
- AJOUTE : les attributs sont stockés en réels (P3), alors que le modèle 4.1 les définit entiers. Le moteur lit l'arrondi : à faire valider.
- AJOUTE : le résumé annuel de l'adjoint sur la progression n'est pas dans le chapitre 9 (le chapitre 9 ne parle que de l'alerte de charge). Raphaël est consulté au choix 5, mais pas sur son principe.
- Chapitre 3 classe `volume_de_course` parmi les attributs mentaux. La spec le met en famille ENDU physique (appuyé par R2). Raphaël doit trancher, ou le doc se contredit.
- Chapitre 9 « une douzaine » de thèmes, alors que 8 sont listés (la spec en code 8). Le doc se contredit.
- MANQUE : `derniere_blessure_grave` (chapitre 3 : « souvenir de la dernière blessure grave ») est demandé, mais aucune règle ne le lit. La préparation spécifique d'un adversaire (chapitre 9) est absente. L'opposition est « jouée par le moteur » (chapitre 9), alors que la spec n'en fait qu'un poids.
- P43 : `p_operation` éteint par défaut, alors que « opération ou repos » est une fonction du doc. 2 des 4 blessures (cartilage 22 j, tendinopathie 12 j) ne sont pas « graves » (> 28 j). À VALIDER PAR RAPHAËL.
- Critère 3 : « le tardif dépasse le précoce vers 22 ans en moyenne ». Le chapitre 13 dit « pas toujours », et P9 / R7 disent « non garanti ». Cette cible est plus forte que le doc.
- Tableau des champs : « les 20 + 7 réservés » compte `numero`, `gardien`, `taille` et `pied` comme attributs. Il y a aussi `fragilite` / `fragilité` (accent).

## (4) Vérités affichées
Rien d'affiché en chiffres : fatigue en 4 mots avec bruit, risque en 3 mots, fourchette de blessure en semaines, progression en 4 mots. Seul point : P42 « calculé sur f mais bruité comme P39 » laisse ouvert si le mot révèle D (voir (5)).

## (5) Formules ambiguës ou non codables
- P42 : « bruités comme P39 » n'est pas défini (ε refait ? f = jours / E ?).
- P29 / P34 : « types muscle » n'est pas défini (contusion de cuisse, aine, mollet ?).
- P27 : « tous les attributs × (1 + forme/200) » inclut `taille`, `pied_faible`, `gardien`, et peut dépasser 100.
- P18 : « +0,2 UA par semaine » est ajouté à une charge calculée par jour (P24). Quel jour ? P19 : « E × 1,05 sur ce créneau » est ambigu (E global ou terme du créneau).
- P16 : REF_g dépend-il de `coef_coach` (1,0 ou celui du coach) ? P20 : « minutes de l'équipe » non défini, et une seule entière `minutes_52s` ne sépare pas réserve et prêt.
- Critère 2 / P26 : mon calcul d'ordre de grandeur en régime permanent (semaine de référence) donne Fe d'environ 55 à 70 la veille du match, pas 35-45. Le calendrier de la semaine de référence (jour du match) n'est pas fixé. À vérifier par test avant de retenir 0,03 / 0,9 / 0,5.
- Mots de progression (« nettement », etc.) : aucun seuil défini. Clubs adverses : « f ≥ 0,85 » n'est qu'approximativement équivalent à « fourchette ≤ 1 semaine ».

## Points CONFORMES vérifiés
Exemples 1 et 3 recalculés : justes (0,028 ; 13,4 ; [6,7 ; 20,1] ; 3,67 ; 11 ; 8,6 % ; 5,2 %). Somme des s = 100. Rapport 26 / 3,5 = 7,4. Récidive 60 j (69 %). Densité 4 j. Ischio × 1,3 × 2,0 = 2,6. Le chapitre 10 est couvert par les interrupteurs, sauf le moral, délégué (P45).

À VALIDER PAR RAPHAËL : volume_de_course (chap. 03), « douzaine » de thèmes (chap. 09), stockage en réels, résumé annuel de l'adjoint, `fatigue_fond`, p_operation, critère 3.
