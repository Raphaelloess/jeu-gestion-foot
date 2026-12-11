# chef-cto : relecture du ballon naturel et réponses avant 1.5b (recopiée mot pour mot par le CEO)

RELECTURE CTO (lecture seule : ni `git log` ni lancement possibles ici ; lu : les quatre rapports sauf recherche, `BallonMort.cs`, `seuils.md`, `performance.md` ; Décision non relue).

**1. AVIS sur A : oui sous réserve.** Dans `BallonMort.cs`, tout passe par la Physique : aucun tirage, aucun événement nouveau, le ballon mort ne touche personne, donc aucun effet sur le résultat pendant l'arrêt. Réserve : R91 dit « chaque coordonnée ramenée », le code arrête le ballon au point de contact ; le texte de la spécification est à aligner par `design-technique`.

**2. Points de A**
- 6 m / 2 m : constantes maintenant ; passage dans l'en-tête à la prochaine tâche qui change déjà les empreintes agents, pas avant.
- Arrêt au point où la course touche la limite : accepté (évite le glissement le long du bord, conforme à `ballon.py`).
- Renvoi qui roule 17 m après le centre : accepté tel quel, sans effet sur le jeu ; à montrer à Raphaël. Correction possible : renvoi calculé pour s'arrêter au centre.
- `gardien_provisoire.vitesse` non lue (S25, s25-passe, S27) : écart accepté, à corriger dans le même lot de changements d'empreintes ; je n'ai pas vérifié qu'elle figure dans `reglages_moteur_non_lus`.
- Engagement 11,5 s : accepté, valeur de la spécification à mettre à jour.
- Conséquence : les chiffres « ordre de grandeur » de `seuils.md` (159 à 174 tirs) et les empreintes de `performance.md` datent d'avant ; match 42 : 130 tirs.

**3. Cinq questions de B**
1. Étape courante : déclarée par le moteur dans le code, hors journal ; affichée en tête du tableau.
2. Pourcentages : oui, `unite` `%` multiplie le rapport par 100 ; pas de colonne en plus.
3. `FRA2` : d'accord, écart autour de 50, mode de résumé propre.
4. D'accord : Mesures rend numérateur et dénominateur par match, Lot divise les totaux ; noms de `seuils.md` repris.
5. Les quatre tactiques : `tech-dev-simulation`, avant 1.5b (Données, comme 1.0c) ; les douze scénarios : `tech-outils`.

Risque : un lot complet joue 13 000 matchs. À 1,75 match par seconde (Linux, 4 cœurs), environ 2 h ; Mac estimé 45 min, non mesuré. Le budget proposé de 10 min ne tient pas.

**4. CONSIGNE pour `tech-outils`**

« Tâche 1.5b : applique la ligne 1.5b du tableau de `technique/plan-technique.md` et sa section « Le lot à deux scénarios ». Lis `specs/equilibrage/seuils.md` (dix colonnes, cases `—`) et la liste des tests. Réponses du CTO : étape courante déclarée par le moteur, hors journal ; `unite` `%` : rapport multiplié par 100 ; `FRA2` : écart autour de 50 ; rapports de deux totaux, noms du fichier repris, nom inconnu : NON MESURÉ. Tu écris les douze scénarios ; si une des quatre tactiques manque, arrête-toi et dis-le. Modules : Mesures, Lot, Données, Commande. Ne bougent pas : empreintes agents et factice, tableau du lot factice. Affiche la durée estimée avant de jouer. Lance chaque exemple affiché. Raphaël lance `./simu lot --matchs 100`, puis `--matchs 1000`, et voit : vingt lignes VERT, ROUGE ou NON MESURÉ, « 10 paquets sur 10 », « anomalies techniques 0, attendu 0. CORRECT ». Rapport : durées mesurées, ce que tu n'as pas essayé. »

Fichiers : `/home/user/jeu-gestion-foot/jeu/src/Match.Agents.Physique/BallonMort.cs`, `/home/user/jeu-gestion-foot/jeu/src/Visionneuse/modele/visionneuse.js` (l. 22 à 25), `/home/user/jeu-gestion-foot/jeu/src/Donnees/TableauDesSeuils.cs` (l. 29, 76), `/home/user/jeu-gestion-foot/specs/equilibrage/seuils.md`.
