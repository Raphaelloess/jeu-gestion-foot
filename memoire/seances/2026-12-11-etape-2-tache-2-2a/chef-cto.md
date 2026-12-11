# chef-cto : consignes de 2.2a1 et 2.2a2 (recopiées mot pour mot par le CEO ; lancé sur Opus)

**Je coupe 2.2a en deux tâches, 2.2a1 puis 2.2a2**, confiées toutes deux à `tech-moteur-ia`, une à la fois. 2.2a1 met en place le chemin par lequel la boucle écrit la désignation, sans aucune règle : elle se vérifie par des empreintes qui ne bougent pas. 2.2a2 ajoute les règles R75 et R76 : elle se vérifie par les valeurs visées. Faites ensemble, une empreinte changée ne dirait plus si elle vient du chemin ou des règles. Écart avec ta fiche : le plan range S36 à S38 en 2.2b, je les y laisse. S31 et S38 entrent ici seulement par des tests.

---

**CONSIGNE 2.2a1** (mot pour mot)

« Tâche 2.2a1 : la boucle écrit la désignation, sans règle. Contexte : jeu de gestion de foot solo ; le moteur produit le résultat ; Raphaël ne lit pas le code et vérifie par des commandes ; tout en français.

Lis : `technique/plan-technique.md`, « Détail ordonné de 2.2a », point 6 ; R75 et ses précisions (`specs/moteur-de-match/01-etapes-1-2.md`, l. 764-772).

Construis (Match.Agents.Décision ; `Match.Agents/MoteurAgents.cs` ; tests) :
- `Preparer` rend, à côté de l'`AnnonceDePhase`, zéro à deux annonces de désignation. Pour l'instant, elle n'en rend aucune.
- La boucle les écrit dans `DesignationDeA` ou `DesignationDeB`, aux deux appels de `Preparer`, et remet les deux champs à vide dans `OuvrirLaPeriode`.
- Corrige les deux commentaires périmés de `EtatDuMatch.cs`.
- `IDecision` ne change pas.

Tests : une annonce est écrite (le test échoue sans l'écriture) ; désignation sans défenseur ; effacement ; désignation incohérente refusée par `DesignationDuDefenseur`.

Rien ne change : N au moins 936 ; graine 42 `2244.d78b.932c` ; factice `2bc9.97be.63b1` ; les 56 situations ; `reglages_moteur_non_lus` (49 noms).

Critère : « TOUS LES TESTS PASSENT (N sur N) » ; `jeu/sorties/` vidé ; aucun paquet nouveau. Lance chaque exemple affiché. Rien dans `specs/` ni dans `technique/`.

Rapport, 150 mots : fichiers touchés, N, commandes lancées et leur dernière ligne. Dis aussi si `Preparer` est appelé quand `_decision` est fournie. »

---

**CONSIGNE 2.2a2** (mot pour mot, après 2.2a1 acceptée)

« Tâche 2.2a2 : le défenseur désigné cadre, presse ou coupe (R75, R76). Même contexte.

Lis : la ligne 2.2a du plan et les points 1 à 5 de son « Détail ordonné » ; R75, R76 et leurs précisions (l. 764-786) ; les mises en place de S05, S29, S30, S31 (l. 1104, 1152-1158) ; le tableau T12 (l. 1256 et suivantes) ; `specs/moteur-de-match/calculs/defense-sortie.txt`, sections 1 à 3.

Construis, dans Match.Agents.Décision :
- la désignation : quand (cas a à d) ; qui ; les exclus ; les cas sans désignation ; le contrôle raté ;
- les trois notes, calculées au pas de la désignation ;
- la cible, recalculée à chaque pas ; motifs `cadrage`, `coupe_ligne`, `pressing` ; allure 1.

Dans `donnees/` :
- les situations `s29`, `s29-loin`, `s30-pressing-1`, `s30-coupe` ;
- une tactique qui met `effort_pressing` au cran 1 pour chaque variante de S05 et S06.

Valeurs à viser, graine 1 :
- s29 : B4 désigné au pas 1, il cadre à chaque désignation, note 0,34. Il est à 0,55 m du porteur au pas 17, puis à 1,78 m au pas 60, toujours entre le porteur et son but.
- s29-loin : jamais désigné, immobile ; le porteur est à 9,00 m au pas 30.
- s30-pressing-1 : cadrer 0,325, presser 0,110 ; B4 reste en (57 ; 0), motif `cadrage`.
- s30-coupe : couper 0,3875, cadrer 0,325, presser 0,148 ; B4 se pose en (62 ; 0) au pas 14.
- Tests sans fichier de situation :
  - S30, cran 5 : presser 0,410, B4 presse ;
  - S31 jusqu'au pas 13 : personne au pas 1, B4 cadre au pas 6, distances du tableau ;
  - S05, S06 et S36 : aucune désignation.

Si une valeur s'écarte de plus de 0,01 ou d'un pas : ne règle rien, arrête-toi et rapporte.

Tests :
- ceux du point 6 : `DesignationDeB` lu après le pas 1 de s29, une désignation qui ne retient personne, un effacement ;
- s30-coupe, qui échoue sans R76.

Empreintes :
- Ont le droit de changer : la graine 42, `empreintes-agents.json`, les situations où l'équipe sans ballon a un joueur libre face à un porteur.
- Ne changent pas : le moteur factice, `mathematiques.json`, le tableau du lot factice.
- Donne les 60 situations, empreinte avant et après, avec une raison pour chaque changement et la mention « constat inchangé » ou le nouveau constat.
- Si un constat que T12 déclare inchangé change, arrête-toi.

`reglages_moteur_non_lus` perd exactement ces treize noms, et passe de 49 à 36 : `defense.rayon_sortie`, `part_sortie`, `periode`, `cadrer_base`, `cadrer_danger`, `distance_cadrage`, `couper_base`, `couper_valeur`, `portee_coupe`, `presser_base`, `presser_curseur`, `presser_par_metre`, `presser_ballon_libre`.

Ne fais pas : R77 à R86, aucun tacle, `s30-pressing-5`, S36 à S38. Rien dans `specs/` ni dans `technique/`.

Critère :
- `./simu verifier` : N sur N, N au moins celui de 2.2a1 ;
- `./simu match --graine 42`, deux fois : la même empreinte ;
- `./simu lot --matchs 100` : « anomalies techniques : 0 » ;
- `jeu/sorties/` vidé ; aucun paquet nouveau.

Lance chaque exemple affiché.

Rapport, 250 mots, plus :
- le tableau des empreintes ;
- les 14 lignes du lot, avant et après, sans rien régler ;
- un bloc « COMMENT VÉRIFIER » pour Raphaël. »

---

**Comment le CEO vérifie 2.2a**

1. Après 2.2a1 :
   - `./simu verifier` donne N sur N ;
   - la graine 42 redonne `2244.d78b.932c` ;
   - le moteur factice redonne `2bc9.97be.63b1` ;
   - trois situations tirées au hasard gardent leur empreinte.
2. Après 2.2a2 :
   - `./simu verifier` donne N sur N ;
   - `./simu match --graine 42`, lancé deux fois, donne deux fois la même empreinte ;
   - `./simu situation s30-coupe --graine 1` : le 4 est en (62 ; 0) au pas 14 ;
   - dans l'en-tête, 36 noms restent dans `reglages_moteur_non_lus` ;
   - `./simu lot --matchs 100` : « anomalies techniques : 0 » ;
   - `python3 specs/moteur-de-match/calculs/defense.py` finit par « aucun écart ».
3. La Qualité contrôle 2.2a1.

**Fiche de test de Raphaël, après 2.2a2**

- `./simu situation s29 --graine 1` : le défenseur 4 vient très près du porteur, puis recule devant lui à environ 2 m ; sa pastille dit « Motif : cadrage ».
- `./simu situation s29-loin --graine 1` : le 4 ne bouge pas.
- `./simu situation s30-coupe --graine 1` : le 4 se pose en (62 ; 0) ; sa pastille dit « Motif : coupe_ligne ».
- `./simu rejouer --graine 42` : un défenseur sort sur le porteur au lieu de le laisser avancer.

**À noter**

- Ce que je tranche :
  - je retiens la remise à vide à l'ouverture d'une période, proposée par `tech-architecte` ;
  - je mets S36 à S38 en 2.2b, comme le dit le plan.
- Le passage sur Opus ne change rien aux consignes.
- Je n'ai rien lancé. Rien ne vient de la mémoire utilisateur.
