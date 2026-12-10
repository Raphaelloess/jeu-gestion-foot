# Décision technique : le journal du moteur à agents et le découpage de l'étape 1

- Date : 2026-12-10. Auteur : `tech-architecte`. Plan concerné : `technique/plan-technique.md`, version 0.4.
- Statut : proposition, à relire par `chef-cto`. Rien n'est codé.

## Le problème

Le socle a mesuré un journal de 51,6 Mo pour un match factice (l'estimation était d'une dizaine). La spécification des étapes 1 et 2 demande d'en ajouter (motif, geste, état du ballon dans chaque trame ; lignes et gardien dans l'en-tête), et de pouvoir jouer des « situations » qui imposent un départ. Il faut le faire sans faire bouger une seule empreinte du moteur factice, qui sert de banc d'essai.

## Ce qui est choisi

1. **Tout ajout passe par les « champs ajoutés »** que le contrat prévoit déjà (en-tête, équipe, joueur, ballon, trame). Un moteur qui ne fournit pas un champ ne l'écrit pas. Le moteur factice n'écrit aucun des nouveaux champs : son texte, donc ses empreintes, ne bougent pas.
2. **Plafond de 150 Mo pour le journal d'un match complet**, contrôlé par un test dès le premier match complet. Remède dans l'ordre : codes courts dans la page seulement, puis une trame compacte en `version_format` 2 pour le moteur à agents seul. Pas de compression : le fichier doit rester lisible.
3. **Rien ne s'efface tout seul dans `sorties/`** : une commande `./simu nettoyer` et un avertissement au-delà de 2 Go (à valider par Raphaël).
4. **Les situations entrent par un septième champ de l'entrée, `depart`**, et la boucle du match applique les impositions entre la Décision et la Physique. Ni la Décision ni la Physique ne contiennent de code propre aux situations, sauf l'emploi des « tirages imposés » qu'un geste forcé apporte avec lui.
5. **`regard` est retiré jusqu'à l'étape 3.**
6. **La loi normale** (Box et Muller, logarithme maison) a sa propre référence, pour ne pas toucher à celle des mathématiques.

## Les options écartées

- **Écrire les nouveaux champs vides pour tous les moteurs** : plus simple pour les lecteurs, mais change le texte du moteur factice, donc toutes ses empreintes de référence, validées sur le Mac.
- **Compresser le journal** : divise le poids, mais le fichier ne s'ouvre plus dans un éditeur de texte (doc, chapitre 27 : formats ouverts).
- **Effacer automatiquement les plus vieux journaux** : économise le disque, mais peut détruire le journal qu'on voulait comparer avec `rejouer`. Gardée comme autre option pour Raphaël.
- **Mettre les situations dans un module à part qui pilote le moteur de l'extérieur** : il faudrait ouvrir l'état du match en écriture hors du moteur, ce que le contrat interdit.

## Ce qui nous ferait changer

- Le premier match complet dépasse 150 Mo : remède 1, puis 2.
- La part du texte de l'empreinte domine la durée du lot (mesure de `tech-performance` avant la tâche 1.5b) : étudier une empreinte calculée sans fabriquer le texte, à empreinte égale.
