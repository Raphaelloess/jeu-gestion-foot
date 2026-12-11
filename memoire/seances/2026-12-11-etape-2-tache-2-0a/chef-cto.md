# chef-cto : relecture de 2.0a (recopiée mot pour mot par le CEO)

RELECTURE CTO : tâche 2.0a

**1. AVIS : oui, sous réserve.** T1 à T13 sont répondus sous leurs règles, les quatre situations forcées sont complètes, le programme est sans écart. Le code de 2.1 peut partir. Trois réserves, aucune ne bloque 2.1 :
- Ligne 716 (sous R76) : il reste « 0,35 m », le programme dit 0,55 m. La ligne 1118 dit encore « pas encore été lancé ». Au CEO de corriger.
- `specs/modele-de-donnees.md` n'a pas reçu les ajouts : `design-technique`, avant 2.2a.
- 2.2a attend les deux fiches de l'étape 1 cochées par Raphaël (plan, point 4).

**2. S29 : `tacle` 40.** Une marge de 0,007 saute au premier réglage de l'Équilibreur. `design-technique` l'écrit (lignes 1082, 1122, 1175 et `defense.py`), le CEO relance le programme, avant 2.2a.

**3. Les trois demandes.**
- Tirages imposés d'un duel : 2.1, lus et transportés ; employés en 2.3a.
- Défenseur désigné dans la photo (option, partenaire X, porteur vu) : 2.1.
- Fin du statut `deplace` au premier duel : 2.3a, car aucun duel n'existe avant.

**4. Oscillation de R57 :** nouvelle tâche 2.1c, `tech-moteur-physique`, seule, après 2.1b et avant 2.2a. Elle change tout match avec passes lobées, donc elle passe avant la défense. `design-technique` écrit la règle et son calcul pendant 2.1. S35 « gardien » en dépend.

**5. Valeurs en dur :** acceptées. Ce sont des fractions du terrain (105/8, 105/4, 68 × 0,4, 68/5), pas des réglages. `design-technique` les écrit comme calculs à la retouche S29.

**6. À Raphaël.**
- 36 : le défenseur qui sort sur le porteur est rechoisi toutes les demi-secondes, ou à chaque changement de porteur.
- 37 : deux joueurs peuvent marquer le même adversaire ; celui qui couvre ne glisse qu'en largeur.
- 38 : après un duel, une seconde sans autre duel pour les deux joueurs ; le défenseur battu freine, il ne se fige pas.
- 39 : duel de la tête aussi après un rebond ; un hors-jeu est sifflé avant le duel.

**7. CONSIGNE 2.1** (pour `tech-moteur-physique` ; hors des 250 mots)

« Tâche 2.1 : état et contrat de l'étape 2, sans aucun changement de comportement. Contexte : jeu de gestion de foot solo ; le moteur de match produit le résultat ; Raphaël ne lit pas le code et vérifie en lançant des commandes ; tout est en français.

Lis : `technique/plan-technique.md`, « L'étape 2 du moteur » (ligne 2.1 et « Ce qui ne doit jamais bouger »). Dans `specs/moteur-de-match/01-etapes-1-2.md` : la note de relecture du 2026-12-11 en tête (« AJOUTS AU MODÈLE DE DONNÉES »), les précisions du 2026-12-11 sous R75 (« Ce que la photo doit porter »), R80 (le cran) et R84, le tableau de R87, « Vocabulaire ajouté pour les gestes forcés de l'étape 2 », et les événements `duel` et `faute` dans « Sortie : les événements du journal ».

Construis, dans `jeu/` seulement :
1. État et photo. Par équipe : défenseur désigné, pas de sa désignation, son option (`cadrage`, `coupe_ligne`, `pressing`), partenaire X d'une coupe, porteur vu à la désignation. Par joueur : « éliminé jusqu'au pas », « pas du dernier duel au sol ». Pour le match : le joueur qui a raté le dernier contrôle, tant que personne n'a touché le ballon depuis. Aucune règle ne lit ces champs à cette tâche.
2. `ControleDesActions` : `DRIBBLER`, `TACLER` et `DISPUTER_DE_LA_TETE` sont acceptés et sans effet. `TACLER` porte l'adversaire visé et `agressivite`, entier de 1 à 5 ; hors de 1 à 5, refusé et compté.
3. `LectureDesSituations.cs` : paramètre `agressivite` de `TACLER`. Tirages imposés d'un duel : deux nombres entre 0 et 1 pour `TACLER`, un pour `DRIBBLER`. Ils sont lus et transportés avec le geste, pas encore employés. La règle des tirages z de S42 ne change pas pour les autres gestes.
4. Les événements `duel` et `faute`, avec les champs de la spécification : écrits et relus, test d'aller-retour.
5. Vitesse d'un joueur « déplacé par la situation » : dis ce que l'état porte aujourd'hui. Si ce n'est pas la vitesse de son déplacement, corrige seulement si aucune empreinte ne change ; sinon arrête-toi et rapporte.

Ne fais pas : la fin du statut `deplace` au premier duel (tâche 2.3a), aucune règle R75 à R86, la vitesse du gardien (tâche 2.1b). N'écris rien dans `specs/` ni dans `technique/`.

Critère : `./simu verifier` affiche « TOUS LES TESTS PASSENT (N sur N) », N jamais plus petit qu'avant ; `./simu match --graine 42` affiche `Empreinte : bfca.f943.0f09` ; aucune empreinte de `tests/references/empreintes-agents.json`, des situations de `jeu/LISEZMOI.md` ni du moteur factice ne change ; `reglages_moteur_non_lus` est inchangé ; `jeu/sorties/` est vidé ; aucun paquet nouveau. Écris les tests de ton code. Lance chaque exemple affiché dans tes messages d'erreur.

Rapport, 250 mots : fichiers touchés, N, les commandes lancées et leur dernière ligne, ta réponse au point 5, ce qui n'est pas fait. »

Vérifié dans le dépôt : l'empreinte `bfca.f943.0f09` (`/home/user/jeu-gestion-foot/jeu/LISEZMOI.md`, `/home/user/jeu-gestion-foot/jeu/tests/references/empreintes-agents.json`) ; les tirages imposés voyagent déjà avec le geste (`/home/user/jeu-gestion-foot/jeu/src/Match.Agents.Etat/ListeDActions.cs`). Je n'ai pas vérifié ce que l'état porte comme vitesse pour un joueur déplacé, d'où le point 5 de la consigne.

Lus : `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md`, `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/defense.py` (l. 430-464), `/home/user/jeu-gestion-foot/technique/plan-technique.md` (l. 862-961, 1045), les deux rapports de séance. Rien ne vient de la mémoire utilisateur.

---
Note du CEO : lignes 716 et 1118 corrigées par le CEO.
