# qualite-verificateur

VERDICTS : CONTENU : À REPRENDRE (passe courte). SOURCES : NON VÉRIFIABLE. ENSEMBLE : À REPRENDRE.

FAIT : guide version 2 contrôlé en entier sur les dix contrôles de la consigne A. Rien corrigé, rien installé, rien confirmé de mémoire ; mémoire utilisateur non consultée.
- Conforme : format, rubriques, 47 étapes ; les 47 renvois « étape N » sont justes, les comptes aussi (cinq commandes, 31 pages, 17 points) ; sept cadres gris annoncés, aucun ne supprime ; aucun sudo, rm, curl, brew, script.
- Critères : 1, 3, 6 remplis ; 2, 4, 5, 7 en partie.
- Écarts : étape 42 (« Ouvre GitHub Desktop » : l'application n'a jamais été rangée, rien ne dit où la retrouver) ; étapes 8, 9, 10, 17 (Raphaël doit deviner) ; étapes 3 et 47 sans « Tu dois voir » ; titre « CE QUE ÇA COÛTE : rien » sur une ligne « non vérifié ». Onze points dans « À reprendre ».
- Essai réel (Linux) : `dotnet --version` affiche `10.0.115`, seul, même au premier lancement imité ; les deux listes ont la forme annoncée. `CLAUDE.md` et `memoire` existent. Numéro et dossiers d'un Mac : non contrôlables ici.
- Sources : 3 pages sur 31 ouvertes ([4], [5], [11]), toutes CONFIRMÉES (10.0.405 toujours premier bloc). 28 INACCESSIBLES : cinq sites refusés (403). Aucun CONTREDIT. **Le tableau de l'étape 3 (quel macOS peut installer) repose sur une page que la Qualité n'a pas lue.**
- Constat : seule la partie 1 (étapes 1 à 4) se suit aujourd'hui sans risque : rien à installer, rien à taper.

FICHIERS :
- /home/user/jeu-gestion-foot/qualite/rapports/2026-12-10-verification-guide-installation.md
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-verification-qualite-2/qualite-verificateur-guide-installation.md

COMMENT VÉRIFIER : ouvrir le guide. Étapes 3 et 47 : pas de « Tu dois voir ». Étape 18 (« Ne déplace rien pour l'instant ») puis étape 42 : rien pour retrouver l'application. Coûts : titre « rien », dernière ligne « non vérifié ». Dans un navigateur, l'adresse de l'étape 5 montre « Download .NET 10.0 » et un premier bloc « SDK 10.0.405 ».

À VALIDER PAR RAPHAËL :
- GitHub Desktop (déjà étiqueté dans le guide).
- « Désinstaller .NET : jamais seul » : imposé par le guide, sans étiquette.
- macOS 27 accepté : le guide cite une « décision du CEO » et une « réponse de la Technique » écrites dans aucun fichier de la mémoire.

CE QUI RESTE :
- Reprise par `ops-poste`, puis relecture.
- 28 pages non lues : autoriser les cinq sites pour une session Qualité, ou les faire ouvrir par Raphaël (passages attendus dans le rapport).
- Technique : cinq phrases du plan et de la note périmées par le guide (détail au contrôle 8).
- Aucun essai sur Mac.
