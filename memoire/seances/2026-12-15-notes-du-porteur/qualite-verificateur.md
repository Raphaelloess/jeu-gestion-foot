# Vérification : notes du porteur (`--notes-du-porteur`)

## Tour 1

VERDICT : ACCEPTÉ, avec réserves mineures qui ne bloquent pas.

FAIT : j'ai vérifié les 6 contrôles en relançant moi-même les commandes. J'ai copié le rapport dans `/home/user/jeu-gestion-foot/memoire/seances/2026-12-15-notes-du-porteur/qualite-verificateur.md` (titre `# …` puis `## Tour 1`). Ce fichier est un résumé du même contenu, pas une copie mot pour mot de ce message. Je n'ai modifié aucun code.

FICHIERS : `/home/user/jeu-gestion-foot/memoire/seances/2026-12-15-notes-du-porteur/qualite-verificateur.md`. Je n'ai rien écrit dans `qualite/rapports/`.

PREUVES, contrôle par contrôle :
1. **Logique de choix : conforme.** `Decider` fait Evaluer, puis Choisir, puis le repli R50 (`PasseAuPlusProche`) ou R71 (`Degager`), dans le même ordre qu'avant. Le geste imposé n'a toujours pas de repli. `Meilleure` est la boucle de `Choisir` extraite telle quelle, avec le même `>` strict. Dans `Evaluer`, l'ajout du détail se fait avant le bruit de R48 et ne tire rien : les deux tirages par option sont inchangés. Sans observateur, rien de plus n'est calculé.
2. **Empreintes : conformes.**
   - Graine 42 : `a31f.2919.28da`, sans l'option comme avec. Le md5 du journal est identique avant et après.
   - Graine 18 : `e392.8343.3336`, sans l'option comme avec.
   - Décisions notées : 4213 (graine 42) et 4125 (graine 18).
   - `s41` : l'option n'existe pas pour `situation`, donc je ne l'ai pas lancée. Je m'appuie sur le test qui compare s41, s20-adversaire, s14-longue et s40 avec et sans observateur. Il passe dans `verifier`, mais la preuve est indirecte.
3. **Tests : conformes.** `./simu verifier` donne 1505 sur 1505, 0 en échec, en 2 min 33. Le seul fichier de test touché est `TestsDesNotesDuPorteur.cs`, qui est nouveau. Aucun test existant n'est modifié, donc aucun n'est affaibli.
4. **Format du fichier de notes : conforme à la LISEZMOI.** Je l'ai relu avec un script Python en lecture seule.
   - Ligne 1 : l'en-tête, avec `format: notes-du-porteur` et `version_format: 1`.
   - Ensuite 4213 lignes `decision`, aux `pas` croissants. Les champs et leur ordre sont ceux décrits, avec `null` quand un champ est sans objet.
   - Dernière ligne : `fin`, avec `decisions: 4213` et l'empreinte `a31f.2919.28da`.
   - La première décision est le 7 de l'équipe A, `remise`, `choix: passe_sol`, cible 11, au pas 1.
   - Les fichiers pèsent environ 11 Mo.
5. **Sans l'option : aucun fichier ni coût mesurable.** Les dates des fichiers `.decisions.jsonl` n'ont pas bougé après `match --graine 18` sans l'option. `match --graine 43` sans l'option n'a créé que le journal. Durées : 7,8 s et 8,1 s sans l'option, 7,6 s et 8,3 s avec. L'écart est du bruit.
6. **Script de mesure : mêmes chiffres que le rapport.** `python3 -I jeu/outils/mesure_evitement_duel.py --notes-seulement 42 18` redonne tous les chiffres : 8061 décisions, 2591 sous 3 m (32,1 %), passe +0,0877 choisie à 73,2 %, dribble 16,5 % et 1,4 %, p = 0,731 contre 89,1 % reçues, 3,97 passes ouvertes par décision. Il redonne aussi « Dribble à la meilleure note mais passe choisie : 0 sur 2591 » et « Choix différent de la plus haute note : 0 ».

Règles fixes : monde fictif, le moteur produit le résultat, rien de hors périmètre, tout en français.

À VALIDER PAR RAPHAËL : rien. Les trois choix d'outillage signalés par l'auteur (fichier à part, gardien compté dans la distance, option réservée à `match`) ne touchent pas aux règles du jeu.

RÉSERVES (non bloquantes) :
- Le refus de l'option avec le moteur factice n'a pas été vu directement. Ma tentative a buté sur l'erreur « Scénario inconnu : base », qui arrive avant. Seul le test couvre ce refus, et il passe.
- Les fichiers `match-42.decisions.jsonl` et `match-18.decisions.jsonl` (environ 11 Mo chacun) restent dans `jeu/sorties/matchs/`. `./simu nettoyer` peut les effacer.
- Les chiffres ne portent que sur 2 matchs, comme l'auteur le dit lui-même. Les lectures « penche vers (b) » restent à confirmer par `qualite-simulation` et `design-equilibrage`. Je ne les valide pas.
- Hors de ma spécialité : le format `notes-du-porteur` v1 n'est pas décrit dans `specs/modele-de-donnees.md`. À signaler à `tech-architecte`.

CE QUI RESTE : rien de ma part. Je n'ai rien retenu de nouveau sur l'utilisateur à mettre en mémoire.
