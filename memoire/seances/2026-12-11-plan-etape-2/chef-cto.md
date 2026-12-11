# chef-cto : relecture du plan de l'étape 2 (recopiée mot pour mot par le CEO)

**1. AVIS : oui sous réserve.** Découpage vérifiable, entrées listées, compte des 49 valeurs juste. Deux réserves : ajouter une tâche 2.1b (ci-dessous) ; aucun cycle ne se compte entre 2.4 et 2.5b (trois tests seraient « NON MESURÉ »).

**2. Décisions**
- Choix 1, `TACLER` porte A : confirmé. `ControleDesActions` refuse un A hors de 1 à 5.
- Choix 2, motif du pas précédent : confirmé côté technique (aucun recalcul de R57, déjà dans la photo). `design-technique` l'écrit sous R75 et R87.
- Choix 3, version 2 à la tâche 2.4 : confirmé, avec la réserve ci-dessus.
- `gardien_provisoire.vitesse` et `.acceleration` : vérifié, aucun code ne les demande (seulement nommées dans `jeu/src/Match.Agents/NomsDesReglages.cs`). Nouvelle tâche 2.1b, `tech-moteur-physique`, seule, avant 2.2a : ses empreintes changées ne se mêlent pas à celles de la défense.
- Lot de 15 000 matchs : accepté, coût nul ; 2.5a mesure avant qu'on le demande à Raphaël.
- Recherche sur les duels : nécessaire avant 2.0b (seuils `NSO-C8`, `ETA5`), pas avant le code. Autre équipe : au CEO de la lancer.

À Raphaël, en mots simples : (a) cinq essais sur son Mac pendant l'étape 2, ou un seul à la fin ? (b) alignement, marquage, couverture et définition du duel se jugent en les regardant ; (c) le gardien courra à sa vraie vitesse : trois situations de l'étape 1 changeront légèrement.

**3. Ordre**
1. En même temps : 2.0a (`design-technique`) et Recherche football (duels aériens, fautes, tacles).
2. Le CEO lance `defense.py` ; la Qualité contrôle ; je relis.
3. 2.0b, après la Recherche (pas en même temps que 2.0a ; exigée avant 2.5b seulement).
4. 2.1, puis 2.1b, puis 2.2a, une à la fois. Aucun code avant la fin de 2.0a.

**4. CONSIGNE 2.0a**

« Tâche 2.0a. Lis `technique/plan-technique.md`, section « L'étape 2 du moteur », et les règles [É2] de `specs/moteur-de-match/01-etapes-1-2.md`. Tu n'écris que dans `specs/moteur-de-match/`.
1. Réponds aux trous T1 à T13, chacun sous sa règle. Déjà confirmé par le CTO : T1, la Décision écarte un joueur dont le motif du pas précédent est `interception` ou `ballon_libre` ; T6, `TACLER` porte A (tableau de R87).
2. Écris la mise en place de `s31-force`, `s33-force`, `s34-force`, `s34-force-surface`, tirages imposés, comme S42.
3. Écris `calculs/defense.py` : il recalcule pas par pas S29 à S38 et ces quatre situations, avec les valeurs lues dans `jeu/donnees/reglages/agents.json`, et finit par « RÉSULTAT : aucun écart ». Lance-le, et lance chaque exemple affiché.
4. R68 : le gardien lit `gardien_provisoire.vitesse` et `.acceleration` ; recalcule S25 et S27.
Ce que le doc ne tranche pas va dans « À VALIDER PAR RAPHAËL ». Rapport : 250 mots. »

Fichiers lus : `/home/user/jeu-gestion-foot/technique/plan-technique.md` (l. 862-961), `/home/user/jeu-gestion-foot/memoire/seances/2026-12-11-plan-etape-2/tech-architecte.md`, `/home/user/jeu-gestion-foot/memoire/questions-ouvertes.md`. Non vérifié : l'empreinte `bfca.f943.0f09` citée en 2.1. Rien ne vient de la mémoire utilisateur.
