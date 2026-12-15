# chef-cto : relecture technique de R114 (tacle sans objet face à une frappe au même pas)

## Tour 1

IMPOSSIBLE DANS CETTE SESSION : je n'ai ni Bash ni Write. Je n'ai donc pas lancé `git diff`, `./simu verifier` ni aucune situation, et je n'ai pas pu créer `/home/user/jeu-gestion-foot/memoire/seances/2026-12-15-tacle-et-passe/chef-cto.md`. Le CEO doit y recopier le texte ci-dessous, mot pour mot. J'ai relu en ouvrant les fichiers eux-mêmes, état actuel : le code, les tests, la spec et les deux rapports. Ce que j'ai lu, je le donne pour vérifié ; les chiffres des matchs et les « 1492 sur 1492 » viennent du rapport du développeur, je ne les ai pas rejoués.

**VERDICT : ACCEPTÉ avec réserves.** Le code est juste. Les réserves portent sur la documentation et sur la vérification : aucune retouche de code n'est demandée.

**(1) Le code suit R114, sans effet de bord.**
- **Ordre du pas : inchangé.** `Appliquer` (fichier `LeBallonJoue.cs`, lignes 227 à 257) contrôle d'abord les actions et remplit `gestes`, puis appelle `JouerLesDuelsAuSol`, puis `AppliquerLesEliminations`, puis l'opération 3. Au moment de R114, la frappe du porteur est donc lue dans les gestes déjà acceptés. Elle n'est pas encore jouée, et la boucle ne retire que TACLER et DRIBBLER. Le test `EstUneFrappe(gestes[vise])` (`DuelsAuSol.cs`, ligne 125) lit exactement ce que R114 demande : « frappe acceptée par le contrôle des actions ». Il compte aussi une frappe acceptée qui ne s'exécutera pas, comme le veut le cas limite 4.
- **Tirages : aucun.** La branche sans objet fait `continue` avant `ResoudreLeDuel`. Rien n'est donc tiré, ni par l'arbitre ni par la physique. Aucune ligne, ni `PasDuDernierDuelAuSol` (donc pas de délai R84), ni `ElimineJusquAuPas`, ni `EnRetourContre`. `DeplaceParLaSituation` reste aussi intact (cas limite 6). Le déplacement du défenseur n'est pas touché : il s'applique à l'opération 4.
- **Trame : un seul changement**, `DernierGeste = null` (voir le point 2).
- **Compteur.** Il suit le modèle déjà en place de `CompteursDeCourse` : une instance par `PhysiqueDuPas`, recréée à chaque match et à chaque situation (`MoteurAgents.cs`, lignes 287 à 289 et 483 à 485). Il ne modifie ni le match ni le journal.
- **Un cas que le code ne couvre pas, et qui ne peut pas arriver :** `gestes[vise]` est lu avant `AppliquerLesEliminations`. Un porteur éliminé qui frapperait serait donc vu comme frappant. Mais un éliminé ne peut ni gagner ni recevoir le ballon pendant son élimination (R57, R58). Rien à faire.

**(2) Doute 1, la trame : la lecture du développeur est la bonne.** La convention écrite dans `LeBallonJoue.cs`, ligne 231, dit : « La trame dit ce que le joueur a TENTÉ, même refusé : l'anomalie dit pourquoi rien ne s'est passé. » Elle fonctionne en paire : un geste montré dans la trame est toujours expliqué par une ligne du journal (`duel` ou `anomalie_technique`). R114 interdit justement toute ligne. Si la trame montrait le TACLER, Raphaël verrait dans la visionneuse un tacle sans suite et sans explication : exactement le genre d'énigme qu'il ne peut pas résoudre sans lire le code.
- Le précédent du DRIBBLER sans objet (précision de R81) garde son geste dans la trame. Il ne contredit pas ce choix : la ligne `duel` du tacle, au même pas, l'explique.
- J'ai vérifié que l'empreinte porte bien sur les trames (`JournalDuMatch.cs`, lignes 39 à 46). Le test 2 de la spec (« même empreinte ») impose donc bien d'effacer ce geste. Le retour de `s55` à son empreinte d'avant la tâche 2.3c confirme cette lecture.
- **Réserve 1 (documentation, pour `design-tactique` ou `design-technique`)** : écrire l'exception dans R114 (« la trame ne montre pas le TACLER sans objet ») et au même endroit que la convention de la trame. Sinon, le prochain développeur la « corrigera ».

**(3) Point 102 : je recommande le compteur seul, tel qu'il est codé.**
- R114 dit « aucune trace », et son test 2 compare les empreintes. Une ligne `tacle_sans_objet` casserait ce test tel qu'il est écrit : il faudrait réécrire la spec et prouver autrement qu'aucun tirage n'est consommé.
- Un nouveau genre d'événement touche le contrat du journal, la lecture, la visionneuse, les tests de format, et change une nouvelle fois l'empreinte de chaque match (environ 15 lignes de plus par match). C'est le cinquième report d'empreintes en quelques jours, avec autant de risques d'erreur de recopie.
- Le journal décrit ce qui se passe sur le terrain ; un tacle sans objet est un non-événement.
- Pour la vérification par Raphaël, `s61` suffit : au pas 1, une `passe`, aucun `duel`, le carré 4 qui bouge. Les deux compteurs de `./simu match` complètent.
- Limite assumée : dans un match, on ne peut pas retrouver le moment d'un tacle sans objet dans la visionneuse.
- Si Raphaël le demande, la version que je sais construire sans toucher au journal : `./simu match` affiche aussi les numéros de pas des premiers tacles sans objet, pour qu'il saute à l'un d'eux dans la visionneuse. C'est un petit outil, hors contrat, pour `tech-outils`.
- Le choix reste à Raphaël (point 102, À VALIDER).

**(4) Doute 2, « à portée » jugé avant R114 : d'accord.**
- R114 « complète R81 » : elle s'applique à un tacle qui aurait eu lieu. Un TACLER hors de portée (distance, éliminé, délai, gardien, adversaire qui ne tient pas le ballon) est invalide quoi que fasse le porteur. Il garde son anomalie, et le geste montré dans la trame reste expliqué.
- J'ai la même lecture de « aucune anomalie » : le tacle sans objet n'en crée pas, il n'efface pas celles des autres règles.
- L'ordre inverse masquerait des gestes invalides écrits par la Décision. On perdrait donc un signal de défaut.
- Sans effet sur les matchs : 0 anomalie selon le rapport.

**(5) Tests : suffisants, aucun n'est affaibli.**
- Les tests 1 à 7 de la spec sont tous couverts dans `TestsDuTacleSansObjet.cs`. Le test 1 porte sur les quatre frappes. Le test 2 compare `s61` et `s61-sans-tacle` sur 10 graines : c'est une vraie preuve qu'aucun tirage n'est consommé, puisque le tacle forcé n'a pas de tirages imposés (erreur « tiree »). Suivent la conduite, le tacle un pas avant (élimination et faute), le cas « dans ses jambes », 21 empreintes de non-régression, la symétrie, et le cas limite 4 avec le délai.
- Pour le délai, j'ai vérifié que `duel_sol.delai` vaut 10 pas : le retacle du pas 2 refusé prouverait bien un délai posé à tort. Le test n'est pas vide.
- Tests modifiés :
  - Le test R84 « un éliminé ne contrôle pas » garde son intention : la passe passe au pas 2, ce qui est le vrai cas voulu. L'ancien scénario devient un test R114 qui vérifie aussi le contact R58.
  - `s55` : le changement est expliqué, et l'empreinte revient à l'ancienne.
  - `TestsDeLaDefenseDesTirs` et `TestsDeLaRetoucheDeLAxe` : seules les valeurs relevées ont changé. Toutes les assertions sont toujours là, et l'historique des valeurs est gardé dans les titres.
  - Le nombre de situations passe de 105 à 114, avec la liste complète.
- **Réserve 2 (angle mort de la mesure, non bloquant).** `DuelsAuPasDUneFrappe` ne peut voir que les duels `defenseur_elimine` au pas d'une frappe. Après `ballon_gagne` ou `faute`, la frappe n'a jamais lieu, donc aucune ligne de frappe n'existe. C'est le même effet de sélection que celui que `design-tactique` a relevé. Le « 0 » des matchs est donc un signal partiel. Ce qui couvre toutes les issues, ce sont le code et le test 1, joué sans tirages imposés. Il faut le dire à Raphaël pour qu'il ne lise pas ce 0 comme une preuve complète.
- **Réserve 3 (vérification).** Je n'ai pu lancer ni `git diff` ni `./simu verifier` (pas d'outil de commande dans ma session). La Qualité doit rejouer `./simu verifier` (attendu : 1492 sur 1492), `./simu situation s61 --graine 1` et `s61-sans-tacle` (même empreinte, `7400.fbca.7c3c`), et `./simu match --graine 42` (`a31f.2919.28da`, 17 tacles sans objet, 0), puis la même chose sur le Mac.

**Hors R114, à noter.** La phrase du LISEZMOI sur le pas 16 du match 42 est fausse depuis avant R114 (signalée par le développeur). S57 n'existe pas encore et manque donc à la non-régression demandée par la spec. Il faudra l'y ajouter quand elle sera écrite.

**MON AVIS DE CHEF.** La correction est localisée : une condition et un compteur, dans l'opération 2, au bon endroit de l'ordre du pas. Elle ne crée aucune valeur nouvelle et aucun tirage. Le risque restant n'est pas dans le code : c'est une exception à la convention de la trame qui n'est écrite nulle part, et une mesure dans les matchs qui ne voit qu'une partie des cas.
