# chef-cto : relecture des tâches 1.0a et 1.0b (2026-12-10)

Mission : `memoire/missions/2026-12-10-etape-1-taches-1-0.md`. Rendu au CEO, recopié mot pour mot.

RELECTURE CTO : tâches 1.0a et 1.0b (commit 02b12dc)

1. AVIS : oui sous réserve. La 1.1 ne part qu'après la tâche 1.0c ci-dessous. Elle est bloquante : `donnees/tactiques/` est vide, alors que la situation `immobile` doit nommer une tactique pour chaque équipe. Sans `base-442`, la 1.1 ne peut pas se lancer.

2. Décisions
a. Validé. `pas_par_seconde` vaut 10 et reste une constante du moteur, écrite dans l'en-tête, absente d'`agents.json`. Il faut corriger la ligne 276 du plan, qui dit « tiré des réglages du moteur ».
b. Accepté. C'est de la forme, aucune valeur ne change.
c. Accepté comme formes techniques. Le plan doit les consigner. Ce n'est pas une question de jeu pour Raphaël.
d. Tâche 1.0c, confiée à `tech-dev-simulation` (module Données).
e. Normal. La 1.1 le prend en charge (voir la consigne).
f. Accepté. Le refus de `depart` par le moteur factice est exigé par le contrat, et les empreintes n'ont pas bougé. Il faut ajouter ces deux fichiers aux modules touchés de la ligne 1.0a.

3. Reprises avant 1.1
1. Tâche 1.0c (`tech-dev-simulation`), à faire avant tout le reste :
   - écrire `donnees/tactiques/base-442.json` selon la spécification (pages 687 à 799) ;
   - en faire une lecture stricte : onze emplacements ; trois rôles de seize curseurs chacun ; photos ; consignes ; réglages non lus à `null` ;
   - ajouter une fonction de Données qui produit la liste R88 : chemins à points triés, sans `null`, un curseur hors de son rôle compté une fois, `roles.1` pour le gardien ;
   - écrire les tests correspondants.
   Ce qui ne doit pas bouger reste identique : 370 tests et plus, empreintes 42 et 7.
2. Qualité : confronter un par un les 183 noms, valeurs et unités d'`agents.json` au tableau de la spécification. Le test actuel ne contrôle que leur nombre.
3. Plan technique (architecte ou CEO) : ajouter la ligne 1.0c, corriger la ligne 276, et consigner les formes du point c.

4. CONSIGNE 1.1 (`tech-moteur-physique`)
« Fais la tâche 1.1 telle que la décrit sa ligne dans `technique/plan-technique.md` ; cette ligne fait foi. Ce que la relecture de 1.0 ajoute :
- `pas_par_seconde` = 10 est une constante du moteur, pas un réglage.
- Le moteur demande chaque valeur qu'il lit par `ReglagesDuMoteur.Demander`. `reglages_moteur_non_lus` = les clés du fichier qu'il n'a pas demandées. Un test vérifie qu'une clé manquante arrête le match avec un message en français.
- Les positions de `depart` sont en mètres. Convertis-les une seule fois, par `Geometrie.EnCentimetres`.
- `reglages_tactiques_non_lus` vient de la fonction R88 de la tâche 1.0c, appliquée à `base-442`.
- Écris `immobile` dans la forme de `LectureDesSituations.cs`, sans la modifier.
- `situation` se termine par `Sorties.AvertirSiTropLourd`.
- Le moteur factice continue de refuser `depart`. Ses empreintes ne bougent pas.
- Vide `sorties/` à la fin. Donne dans ton rapport le nombre de tests et l'empreinte d'`immobile`. »

Fichiers relus : /home/user/jeu-gestion-foot/jeu/src/Match.Contrat/Entree.cs, Lignes.cs, /home/user/jeu-gestion-foot/jeu/src/Donnees/LectureDesSituations.cs, /home/user/jeu-gestion-foot/jeu/src/Noyau/Hasard.cs, /home/user/jeu-gestion-foot/jeu/src/Commande/Sorties.cs, /home/user/jeu-gestion-foot/jeu/donnees/reglages/agents.json. Je n'y ai trouvé aucune erreur. La loi normale consomme toujours deux tirages, et la valeur est bien ramenée entre −3 et +3. Reste non essayé : le comportement de `nettoyer` avec des liens symboliques, sur Mac et Windows.

> Note du CEO : la reprise 2 est couverte par le contrôle de la Qualité du même jour (183 noms et valeurs comparés par programme à la spécification, aucun écart ; dix unités relues à la main).
