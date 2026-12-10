FAIT :
La note de décision compare trois options complètes de technologies selon les six critères du skill, avec liens officiels et date de lecture, recommande l'option A (C# sur .NET 10, visionneuse en page HTML, Godot plus tard) sans la trancher. Le plan technique, marqué « provisoire », est écrit pour cette option : socle et étapes 1 et 2 détaillés, monde et sauvegardes en principes. Aucun code, aucune installation.

FICHIERS :
- /home/user/jeu-gestion-foot/technique/decisions/2026-12-10-choix-des-technologies.md (créé)
- /home/user/jeu-gestion-foot/technique/plan-technique.md (créé)
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-plan-technique/tech-architecte.md (créé : ce rapport, mot pour mot)
Rien d'autre n'a été touché. Je n'ai rien écrit dans recherche/ ni ailleurs dans memoire/.

COMMENT VÉRIFIER :
Rien à lancer : ce sont deux documents à lire. Les sept critères de la mission, et où les trouver.
1. Options comparées et faits sourcés : note de décision, sections 3 à 5. On doit voir un tableau de trois options (A : C# / .NET ; B : Rust ; C : TypeScript / Node.js), puis des tableaux « Fait / Ce qui a été lu / Lien », puis la comparaison sur six critères. Ce qui est un jugement est marqué « appréciation », ce qui n'a pas pu être lu est marqué « non vérifié » et regroupé en section 12.
2. Choix non arrêté : la note commence par « État : PROPOSITION. Rien n'est tranché. », le plan par « PROVISOIRE ». La note finit par une section 13 « À VALIDER PAR RAPHAËL » (ce qu'il installe, tape, voit).
3. Socle : plan, sections « Modules », « Le journal de match », « Hasard », et « Ordre de construction » (tableau S1 à S6, avec ce que Raphaël lance à chaque étape).
4. Même interface pour agents et repli : plan, section « Le contrat du moteur de match ». On doit y voir l'interface unique (une entrée, un journal), la liste d'actions (un déplacement et au plus un geste, onze gestes), et le verdict : « Oui pour la porte, non pour tout ce qui passe par la porte ». Tenable pour l'entrée, l'enveloppe du journal, les événements de jeu et tout l'aval (mesures, lot, seuils, plus tard saison). Pas tenable à l'identique pour les positions continues des vingt-deux joueurs, donc pour la visionneuse et les mesures tirées des positions. Trois conditions sont écrites.
5. Les trois commandes : plan, section « Lancer et tester ». On doit voir `./simu match --graine 42`, `./simu rejouer --graine 42`, `./simu lot --matchs 1000`, la mention « NON TESTÉES », et une maquette de ce que chacune affiche.
6. Où vivent réglages, seuils et compteur : plan, section « Réglages, seuils et compteur de cycles » (un tableau « Quoi / Où / Qui le tient / Qui le lit »).
7. Coût : plan, section « Coût », et note, section 11. On doit lire « Coût mensuel nouveau : zéro ».
Contrôle rapide des sources : ouvrir deux ou trois liens de la section 4 de la note et retrouver la phrase citée (par exemple la page de licence de Godot, ou la page des versions de .NET).

À VALIDER PAR RAPHAËL :
1. Le choix des technologies (option A). Tu installes un seul programme gratuit, le « kit de développement .NET 10 » de Microsoft, une fois, en cliquant dans un installateur. Tu tapes trois commandes courtes dans le Terminal. Tu vois : quelques lignes de texte avec une « empreinte » du match, identique à chaque relance de la même graine ; une page de ton navigateur avec un terrain, onze ronds, onze carrés et un ballon qui bougent ; un tableau dont chaque ligne finit par VERT ou ROUGE. Godot (gratuit), pour les vrais écrans, viendrait plus tard et se confirmerait par un essai. Tu peux valider l'option A, ou demander un board (comité Technique) sur les trois options.
2. Le moteur factice. Avant le vrai moteur, le socle jouerait un « faux match » : vingt-deux pastilles qui bougent sans logique de football, seulement pour vérifier que les trois commandes marchent sur ton Mac. La page afficherait « MOTEUR FACTICE ».
3. Le compteur de cycles. Proposition : il est tenu dans `qualite/cycles-de-correction.md` par l'équipe Qualité, pas par ceux qui écrivent le moteur.
4. Ce que veut dire « sans test vert supplémentaire ». Proposition : un cycle est un progrès seulement s'il bat le meilleur nombre de tests verts déjà atteint à cette étape (5 verts, puis 4, puis 5 : deux cycles sans progrès). Ta décision du 2026-12-10 ne précise pas ce point.
5. Ton Mac. Pour confirmer que l'installation marchera : ta version de macOS et le type de puce, Apple ou Intel (menu Pomme, « À propos de ce Mac »). La liste officielle lue demande macOS 15 ou plus récent.

CE QUI RESTE :
- Rien n'est testé : aucun code n'existe. Les commandes et les affichages sont des maquettes, à corriger dans le plan à la livraison du socle.
- Non vérifié, faute d'avoir pu lire la page : la documentation de Godot (docs.godotengine.org). L'outil de lecture n'en a rendu que le menu, et le téléchargement direct a été refusé par le réseau de la session. Restent donc « non vérifié » : la version de .NET que Godot .NET exige, la façon dont Godot charge une bibliothèque .NET ordinaire, et l'état actuel du C# de Godot sur tablette. Le reste du web a fonctionné. Aucun numéro de version n'a été écrit de mémoire ; ceux de TypeScript et d'Electron, non affichés sur les pages lues, sont marqués « non vérifié ».
- Non vérifié aussi : toutes les vitesses (aucune mesure), le rejeu à l'identique entre Mac, Windows et Linux (non essayé), la bibliothèque de tests et la lecture de fichiers de .NET (laissées au premier développeur), les frais de distribution.
- Pas fait, parce que hors mission : la liste des événements du journal et le format des réglages tactiques (Conception) ; toute ligne du tableau des seuils (Recherche football et Équilibreur) ; le guide d'installation (`ops-poste`) ; le format détaillé du monde et des sauvegardes (après le verdict).
- La liste d'actions est une proposition technique tirée des mots du chapitre 7 : la spécification des étapes 1 et 2 doit la confirmer avant le code, y compris la répartition des gestes entre l'étape 1 et l'étape 2.

Signalé sans y toucher (hors de ma spécialité) :
- Pour le CEO et le board : le verdict sur l'interface touche deux points de « ce qui nous ferait revenir sur cette décision ». Pour ce que la boucle de saison consomme, agents et repli ont la même interface ; pour l'affichage et l'analyse fine, non ; la preuve complète attend la liste des événements. Et techniquement, un match se regarde en pastilles dès le socle puis dès l'étape 1.
- Pour la Conception : marquer chaque événement « commun aux deux moteurs » ou « agents seulement », et appuyer les tests du verdict sur des événements communs autant que possible, pour que le repli soit jugé avec le même tableau.
- Pour l'Équilibreur : le plan propose que la commande de lot lise directement `specs/equilibrage/seuils.md`, ce qui impose à ce fichier un tableau à forme fixe (colonnes proposées dans le plan, à arrêter avec lui).
- Pour Business ou `tech-build`, avant la première version distribuée : sous Windows, les fichiers .NET sont distribués sous une licence nommée « .NET Library License » (MIT sur Mac et Linux). J'en ai lu le nom, pas les conditions.
- Deux pages officielles de .NET ne donnent pas la même liste de macOS pour .NET 10 (27, 26, 15 pour l'une ; 26, 15, 14 pour l'autre, copie plus ancienne). macOS 15 et 26 sont sur les deux.
- Les recherches web n'ont contenu que des noms d'outils : rien sur le projet ni sur Raphaël. Je n'ai utilisé aucune information tirée de la mémoire utilisateur.

## Reprise après relecture du chef

FAIT :
Les trois points du CTO sont corrigés dans le plan (version 0.2), et la ligne manquante est ajoutée en section 12 de la note. Les deux besoins de la Recherche football sont notés sans fixer la liste des événements. Rien installé, aucun code.

FICHIERS :
- /home/user/jeu-gestion-foot/technique/plan-technique.md
- /home/user/jeu-gestion-foot/technique/decisions/2026-12-10-choix-des-technologies.md (section 12, une ligne, l. 190)
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-plan-technique/tech-architecte.md (cette section)

COMMENT VÉRIFIER :
Lire dans le plan :
- A : l. 71-72 et 674. En cas de repli : Visionneuse réécrite, mesures de positions perdues ; « le socle reste » a disparu.
- B : l. 481-489 (références créées sous Linux, valables une fois retrouvées sur le Mac, un seul jeu de références), l. 652 (S3 : comparaison d'empreinte entre les deux machines), l. 641 (préalable kit .NET).
- C : l. 473 et 542-563 (fichier `jeu/donnees/par-defaut.json`, options `--moteur` et `--scenario`, affichage de ce qui est utilisé), l. 503 (`cd ~/jeu-gestion-foot/jeu`, et le glisser-déposer du dossier).
- Recherche football : l. 270-281.

À VALIDER PAR RAPHAËL :
Rien de nouveau. L'emplacement du dépôt sur son Mac reste à connaître, pour le guide.

CE QUI RESTE :
- Kit .NET sous Linux : non essayé. Constaté seulement : `dotnet` absent de ma session ; Ubuntu 24.04 x64, présent dans la liste officielle relue ce jour.
- La règle par défaut est une proposition technique, non testée.
- Vu, non touché : le plan dit qu'un scénario fixe « sur quelles graines », alors que `lot` les numérote de 1 à N. À trancher par le CTO.
- Rien d'autre n'a été modifié. Aucune information tirée de la mémoire utilisateur.
