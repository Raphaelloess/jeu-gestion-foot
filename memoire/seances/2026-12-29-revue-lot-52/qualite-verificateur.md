# Vérification : lot 52 (R274 et R275, le porteur libre garde le ballon)

VERDICT : ACCEPTÉ (aucune réserve bloquante ; 4 réserves de texte non bloquantes)

## Ce que j'ai réellement fait
- Lu : LISEZMOI « Le lot 52 » (l. 6422 à 6530), LeLot52.cs, InterrupteursDuLot52.cs, TestsDuLot52.cs (noms des tests), les 13 fichiers `qualite/balayage/2026-12-23/lot-52*`, `recherche/statistiques/08`, l'entrée `regard.duree_min` de agents.json.
- `dotnet build Tests.csproj -c Release` : 0 erreur, 5 avertissements, tous dans des tests d'avant (TestsDuLot46, TestsDeLAnticipation, TestsDuPressingSurLaPasse, TestsDuLot15, TestsDeLUsure) : aucun nouveau, aucun dans le lot 52 ni dans `src/`.
- TestsDesInterdits + architecture : 213 réussis, 0 échec (141 ms) ; la liste donne bien 202 cas d'interdits (11 d'architecture).
- TestsDuLot52 (sans `InterrupteurMatchs`, le test long) + TestsDesDonneesDuMoteurAgents + TestsDeLaPhysiqueMinimale + TestsDuMoteurAgents : 96 réussis (8 + 17 + 49 + 22), 0 échec. Je n'ai pas lancé le test d'empreintes long ni la suite complète.
- Empreintes (`./simu match`) : graine 42 = 6adb.4c65.52ef ; graine 18 = 6902.564c.223a ; F graine 1 = ebe4.e6ed.25ba ; F+R274+R275 graine 1 = cbc7.0ee2.b4aa. Conformes aux annonces. (F+R274 seule et F+R275 seule non relancées : couvertes par le test long, non lancé.)
- Commande « Pour regarder » du LISEZMOI lancée telle quelle : `Identique au journal enregistré : OUI`, `Empreinte : cbc7.0ee2.b4aa` (1 min 50). Puis `--notes-du-porteur` et `minutes_a_regarder_lot_52.py` : la minute 00:07,8 (B8, note 0,0483 contre 0,0468), 00:10,3 (B4), 01:59,9 et 02:21,5 y sont, valeurs identiques au texte.
- `resume_du_lot_52.py csv` relancé : sortie identique octet pour octet à `lot-52-resume.txt`.
- Intervalles recalculés depuis `lot-52.csv` + `lot-52-graines-9-16.csv` (écarts graine par graine, 1,96 écart-type / racine de 16, valeurs par match divisées par 2) : passes −76,53 [−84,80 ; −68,27], tirs +2,47 [−0,50 ; +5,44], buts +0,84, tirs de 11 à 18 m +3,06 [+1,38 ; +4,75], 25 m et plus −0,84 : conformes.
- Loi gamma (forme 2,29, échelle 1,09) intégrée à la main : 4,6 % à 0,5 s, 8,8 % à 0,7 s, 5e centile 0,52 s, 10e 0,75 s : conformes à `lot-52-possessions-du-moteur.txt`.
- Disque : `/tmp/simu-tests-*` 175 avant, 209 après mes tests, 175 après nettoyage de mes 34 dossiers (seulement les miens, par date).

## Constats
1. Build, tests, empreintes : conformes (voir ci-dessus). Éteint = empreintes d'avant.
2. Chiffres : 27 chiffres du LISEZMOI retrouvés dans les fichiers gardés, arithmétique refaite, tout juste : 616,34 → 539,81 (−76,53) ; 558,56 (−57,78) et 589,22 (−27,12) ; 539,81 − 558,56 = −18,75 (« environ −19 ») ; 15,75 → 18,22 ; tirs 11-18 m 6,88 → 9,94 ; visites 39,62 → 48,12 (+8,50) ; passes 578,12 contre 408,98 (+169,14) ; tiers +32,7 / +91,6 / +44,9 ; longueurs +18,0 / +43,0 / +97,5 / +26,4 / −15,8 ; 61 des 169 = 36 %, 97 = 58 %, 49 = 29 % ; 211,62 × 2,73 = 577,7 et 170,69 × 2,40 = 409,7 ; intervalles 1,70 s contre 2,59 s, 39,1 % contre 19,0 %, 2,80/2,19/1,84 contre 3,27/2,91/2,63 ; 38 % contre 4,6 % (37,9 %, 36,2 %, 1,52 s) ; 287,50/578,12 = 49,7 % ; 193,88 = 33,5 % ; 83,88 = 29,2 % ; 12,75 ; graine 1 : 38,4 % → 18,8 %, 36,7 % → 16,5 %, 1,56 → 1,92 s ; ×1,32 contre ×1,51 ; 18,26 → 15,40 par minute ; 374 valeurs (compté dans agents.json : 374).
3. Sources : `regard.duree_min` est marqué « SOURCE PARTIELLE, HYPOTHÈSE sur le choix du centile » (L52-1). Fait 1 (gamma 2,29 / 1,09 s, 95 matchs J1 League, arXiv 2308.05460) et fait 5 (0,44 regard/s, plateau vers 4 m) sont bien dans recherche/statistiques/08. Le 5e centile n'est pas dans la source : il est calculé par le programme (mode `gamma`), ce que le LISEZMOI et agents.json disent. R275 est dite hypothèse sans source (L52-2). Honnête. Le LISEZMOI dit aussi que le résultat est négatif sur les tirs et ne recommande pas d'allumer.
4. Règles fixes : monde fictif (aucun nom réel ; les noms de ligues/fournisseurs cités sont des sources de recherche, pas du jeu) ; les règles ne changent que le choix, pas le résultat du match ; aucun hasard ajouté ; hors périmètre : rien de touché hors des modules annoncés (git status propre après mes lancements).
5. Chemins cités : tous existent (les seuls « absents » sont des fragments de texte : `Tests.cs` = `Tests.csproj` tronqué, `match-1.decisions.jsonl` = sortie générée non versionnée). Aucun marqueur `@@`, aucun « à compléter ». 373 apparaît seulement comme « avant » (lot 51 et phrase du lot 52). Retour d'expérience (a à e) présent ; suite complète non lancée par l'auteur et annoncée comme telle ; dernière suite complète 28/12 (lots 36 à 49), donc la prochaine est due au plus tard après le lot 54.

## À reprendre (toutes NON BLOQUANTES, texte seulement)
R1. `jeu/LISEZMOI.md`, en-tête du lot 52, « Lecture » (2) : « 540 passes contre 409 (×1,32, contre ×1,51) ; 130 passes de trop au lieu de 207 » compare 539,81 (centres et remises compris) à 409 (centres et remises exclus), alors que le § 1.1 explique que cette comparaison mêle deux définitions. Correction : ajouter « (définition du CSV, centres et remises compris des deux côtés : non comparable au 409 du réel ; en définition du réel, il reste environ 120 à 130 de trop, à mesurer sur les journaux) » ou retirer « 130 ».
R2. `jeu/src/Match.Agents.Decision/LeLot52.cs` l. 15 : « 1 782 sur 4 674 passes » ne se retrouve dans aucun fichier gardé (les fichiers donnent 220,75 par équipe et par match × 8 = 1 766 sur 4 625 passes, soit 38,2 %). Correction : écrire « 1 766 sur 4 625 passes ». Même commentaire : « réel 21,2 % » de passes de moins de 10 m, les fichiers donnent 21,14 % (le LISEZMOI dit 21,1 %) : écrire 21,1 %. (Changement de commentaire seulement : ne change aucune empreinte.)
R3. `jeu/LISEZMOI.md` § 3 (« Pour regarder ») : `minutes_a_regarder_lot_52.py` sans second argument affiche 10 lignes par règle ; le fichier gardé `lot-52-minutes-graine-1.txt` en a 12 (il a été produit avec `... 12`). Les minutes citées (00:07,8 ; 00:10,3 ; 01:59,9 ; 02:21,5) sont dans les deux. Correction : ajouter « ` 12` » à la fin de la commande, ou dire que le fichier gardé est la version à 12 lignes.
R4. `jeu/LISEZMOI.md` § 1 : « moyenne 2,49 s » (source) et 2,50 s dans `lot-52-possessions-du-moteur.txt` (2,29 × 1,09 = 2,496) : sans conséquence, à harmoniser (2,49 = valeur de la source).

## À VALIDER PAR RAPHAËL (déjà posés par l'auteur, je les confirme)
L52-1 (0,5 s), L52-2 (R275 hypothèse), ne pas allumer R274 et R275 en l'état (tirs +2,47, buts +0,84 ; mesure à 16 graines seulement).

## Non fait
Test d'empreintes long de TestsDuLot52, suite complète, mesure à 200 graines (consigne). Les écarts de 16 graines sont des constats, pas une preuve.
