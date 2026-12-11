# chef-cto : relecture de 2.1, consignes 2.1b et 2.1c (recopiée mot pour mot par le CEO)

RELECTURE CTO : tâche 2.1

(Points 1 à 4 et l'avis sur 2.1b/2.1c : moins de 250 mots. Les deux consignes viennent après, hors compte, comme pour 2.0a.)

**1. AVIS : acceptée.** Critère tenu et recontrôlé deux fois (912 sur 912, `bfca.f943.0f09`, factice `2bc9.97be.63b1`, s08 inchangée). Les deux fichiers hors ligne du plan sont justifiés par le point 5 : la Qualité l'a prouvé par mutation. Les réserves de la Qualité sont levées par tes notes.

**2. Qui écrit la désignation : je tranche.** La Décision calcule, la boucle écrit. C'est le chemin qui existe déjà pour la phase : `Preparer` rend une `AnnonceDePhase`, `MoteurAgents.cs` (l. 195 et 341) la reporte. La désignation suit le même chemin. Je n'ai lu que les signatures, pas le détail de l'écriture.
- `tech-architecte` l'inscrit au plan (ligne 2.2a : ajouter `Match.Agents/MoteurAgents.cs` aux modules), avec le contrat de l'ordre des lignes, avant 2.2a.
- `tech-moteur-ia` le code dans 2.2a.

**3. Les trois choix : technique, rien à Raphaël.**
- `sans_erreur` refusé sur un duel forcé : accepté.
- `porteur` et `defenseur` à `null` : accepté.
- « Éliminé jusqu'au pas » inclusif : accepté si `defense.py` compte ainsi. `design-technique` le contrôle et écrit les trois dans la spécification et le modèle de données, avant 2.3a.

**4. Retouches S29 et R57 : acceptées.** Programmes sans écart, valeurs lues dans les deux sorties.

**Séparées, 2.1b puis 2.1c, avant 2.2a.** Les deux changent les empreintes du match pour deux raisons différentes : en une seule tâche, une empreinte changée ne dirait plus pourquoi.

---

**5. CONSIGNE 2.1b** (pour `tech-moteur-physique`, mot pour mot)

« Tâche 2.1b : le gardien provisoire lit sa vitesse et son accélération (R68). Contexte : jeu de gestion de foot solo ; le moteur de match produit le résultat ; Raphaël ne lit pas le code et vérifie en lançant des commandes ; tout est en français.

Lis : dans `specs/moteur-de-match/01-etapes-1-2.md`, R68, la ligne « Autres joueurs » sous R8 (vers la ligne 397), le tableau des valeurs `gardien_provisoire.*`, et les lignes S25 et S27 de « situations revues » (vers les lignes 1155 à 1157). Dans `specs/moteur-de-match/calculs/defense-sortie.txt`, la section 8.

Constat de départ, à confirmer : le code calcule la vitesse du gardien provisoire depuis ses attributs (`PhysiqueDuPas.VitesseMaximale`), pas depuis les réglages.

Construis, dans `jeu/` seulement : partout où la Physique calcule la vitesse maximale ou l'accélération maximale d'un joueur, le gardien provisoire prend `gardien_provisoire.vitesse` et `gardien_provisoire.acceleration`. Cela couvre son déplacement (R8) et son temps d'accès au ballon (R57, `CourseAuBallon.cs`). Dis dans ton rapport chaque endroit changé et chaque endroit laissé, avec la raison. Aucun autre joueur ne change.

Valeurs à viser, sur la situation S25 puis S27 (noms des fichiers dans `jeu/LISEZMOI.md`), graine 1 :
- S25 : sortie au pas 8 ; ballon ramassé 3,2 s après ; posé au six mètres 8,8 s après ; remise jouée vers le pas 96.
- S27 : but au pas 4 ; ballon ramassé 1,5 s après ; pris par B10 5,5 s après ; coup d'envoi 11,0 s après le but.
Donne pour chacune la valeur mesurée avant et après. Si une valeur mesurée s'écarte de plus de deux pas de la valeur visée, ne règle rien : arrête-toi et rapporte l'écart.

Empreintes :
- ont le droit de changer : `./simu match --graine 42`, `tests/references/empreintes-agents.json`, et les situations de `jeu/LISEZMOI.md` où un gardien provisoire se déplace ;
- ne changent pas : le moteur factice (`2bc9.97be.63b1`), `mathematiques.json`, le tableau du lot factice, toute situation où aucun gardien ne se déplace.
Donne la liste complète des 56 situations en graine 1, empreinte avant et après, avec pour chaque empreinte changée la raison en une ligne. Mets à jour `empreintes-agents.json` et les empreintes de `jeu/LISEZMOI.md`.

`reglages_moteur_non_lus` perd exactement `gardien_provisoire.vitesse` et `gardien_provisoire.acceleration`, et aucun autre nom. Donne le compte avant et après.

Ne fais pas : R57 avec freinage (tâche 2.1c), aucune règle R75 à R86. N'écris rien dans `specs/` ni dans `technique/`.

Critère : `./simu verifier` affiche « TOUS LES TESTS PASSENT (N sur N) », N au moins 912 ; `./simu match --graine 42` lancé deux fois donne deux fois la même empreinte, celle de ton rapport ; `jeu/sorties/` est vidé ; aucun paquet nouveau. Écris les tests de ton code, dont un qui échoue si le gardien relit ses attributs. Lance chaque exemple affiché dans tes messages d'erreur.

Rapport, 250 mots, plus le tableau des empreintes : fichiers touchés, N, les commandes lancées et leur dernière ligne, les valeurs de S25 et S27, ce qui n'est pas fait. »

**Comment le CEO vérifie 2.1b**
- `./simu verifier` : N sur N.
- `./simu match --graine 42`, deux fois : la même empreinte, celle du rapport, différente de `bfca.f943.0f09`.
- `./simu match --graine 42 --moteur factice --scenario essai` : `2bc9.97be.63b1`, inchangée.
- S25 et S27 en graine 1 : empreintes du rapport, et les pas annoncés lus dans le journal.
- Trois situations déclarées inchangées, tirées au hasard : même empreinte que dans `jeu/LISEZMOI.md` au commit actuel.
- En-tête d'un journal : les deux noms ont disparu de `reglages_moteur_non_lus`. Attendu : 49 noms, soit le compte du plan ; à constater.
- Ensuite `design-technique` retire la mention « Écart connu » (spécification, lignes 277 et 1543).

---

**6. CONSIGNE 2.1c** (pour `tech-moteur-physique`, mot pour mot, après 2.1b acceptée)

« Tâche 2.1c : on freine pour attendre un ballon en l'air (R57 précisée le 2026-12-11). Contexte : jeu de gestion de foot solo ; le moteur de match produit le résultat ; Raphaël ne lit pas le code et vérifie en lançant des commandes ; tout est en français.

Lis : dans `specs/moteur-de-match/01-etapes-1-2.md`, R57 et sa précision du 2026-12-11 en entier (vers les lignes 563 à 572), et R8 (vitesse d'approche, cas limite du joueur déjà lancé). `specs/moteur-de-match/calculs/chute_lobee.py` et `specs/moteur-de-match/calculs/chute_lobee-sortie.txt`.

Construis, dans `jeu/` seulement : tant que le ballon est en l'air (ballon lobé, ou ballon entre deux rebonds), la course d'un joueur vers son point d'accès se fait à l'allure 1 avec le freinage de R8 ; l'option `sans_freinage` est fausse. Ballon au sol, en mouvement ou à l'arrêt : rien ne change, la course reste sans freinage, et elle le redevient dès la dernière retombée. Ne change ni qui court, ni vers quel point, ni à partir de quand, ni le motif, ni la formule du temps d'accès.

Valeurs à viser, par un test qui rejoue la section 1 de `chute_lobee-sortie.txt` : A10, attributs à 50, part de (100 ; 1) à l'arrêt vers le point de chute (102,5 ; 0), ballon frappé au pas 1 depuis (57,5 ; 0).
- Il part au pas 4.
- Pas 11 : à 1,008 m du point, 3,622 m/s. Pas 12 : 0,686 m, 3,215 m/s. Pas 15 : 0,082 m, 1,415 m/s.
- Il est posé sur le point au pas 16, à l'arrêt au pas 17, et n'en bouge plus jusqu'au pas 40.
- Il ne dépasse jamais le point.
Écris aussi un test du joueur déjà lancé (il dépasse une fois, revient, se pose, n'oscille pas) et un test du ballon au sol (course inchangée). Si une valeur s'écarte, ne règle rien : arrête-toi et rapporte.

À surveiller : le point de chute est recalculé à chaque pas. S'il bouge par arrondi et qu'un joueur posé fait des pas minuscules, dis-le dans le rapport, avec la trame.

Empreintes :
- ont le droit de changer : `./simu match --graine 42`, `tests/references/empreintes-agents.json`, et les situations de `jeu/LISEZMOI.md` où un joueur court vers un ballon en l'air ;
- ne changent pas : le moteur factice (`2bc9.97be.63b1`), `mathematiques.json`, le tableau du lot factice, toute situation sans ballon en l'air.
Donne la liste complète des 56 situations en graine 1, empreinte avant (celle de 2.1b) et après, avec pour chaque empreinte changée la raison en une ligne. Mets à jour `empreintes-agents.json` et `jeu/LISEZMOI.md`. Donne à part la liste des situations changées dont le constat écrit dans `jeu/LISEZMOI.md` ou dans la spécification est à relire.

`reglages_moteur_non_lus` est inchangé.

Ne fais pas : les situations `s35*` (tâche 2.4), aucune règle R75 à R86, la variante « ne freiner que si le joueur estime arriver avant le ballon ». N'écris rien dans `specs/` ni dans `technique/`.

Critère : `./simu verifier` affiche « TOUS LES TESTS PASSENT (N sur N) », N jamais plus petit qu'après 2.1b ; `./simu match --graine 42` lancé deux fois donne deux fois la même empreinte, celle de ton rapport ; `jeu/sorties/` est vidé ; aucun paquet nouveau. Lance chaque exemple affiché dans tes messages d'erreur.

Rapport, 250 mots, plus le tableau des empreintes : fichiers touchés, N, les commandes lancées et leur dernière ligne, les valeurs mesurées du test, ta réponse sur le point de chute qui bouge, ce qui n'est pas fait. »

**Comment le CEO vérifie 2.1c**
- Les mêmes commandes que 2.1b : `verifier`, graine 42 deux fois, factice inchangé.
- Trois situations déclarées inchangées tirées au hasard, dont une de passes au sol.
- `reglages_moteur_non_lus` : même liste qu'après 2.1b.
- `python3 specs/moteur-de-match/calculs/chute_lobee.py` finit toujours par « RÉSULTAT : aucun écart ».
- Les constats à relire vont à `design-technique`, avant la fiche de test de 2.2a.

---

**Ce que je n'ai pas vérifié**
- Que le gardien lit bien ses attributs partout : vu seulement dans `/home/user/jeu-gestion-foot/jeu/src/Match.Agents.Physique/PhysiqueDuPas.cs` (l. 136) et `CourseAuBallon.cs` (l. 56), d'où le « constat à confirmer » de la consigne.
- Les noms exacts des fichiers de S25 et S27, et quelles situations ont un gardien qui bouge ou un ballon en l'air : la consigne demande la liste à l'auteur.
- Que `defense.py` compte l'élimination en inclusif.
- Je n'ai pas lancé `git show --stat HEAD~1` (pas d'outil d'exécution) : je m'appuie sur les rapports et sur les fichiers lus.

Lus : les quatre rapports de séance cités, `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/defense-sortie.txt` (section 8, S29, S35), `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/chute_lobee-sortie.txt`, `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (l. 561-572), `/home/user/jeu-gestion-foot/technique/plan-technique.md` (l. 874-923), `/home/user/jeu-gestion-foot/jeu/src/Match.Agents.Decision/DecisionDesJoueurs.cs`, `/home/user/jeu-gestion-foot/jeu/src/Match.Agents/MoteurAgents.cs` (par recherche). Rien ne vient de la mémoire utilisateur. Rien de nouveau à mémoriser.
