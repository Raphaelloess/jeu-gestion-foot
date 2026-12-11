# tech-moteur-physique : tâche 2.1 (rapport rendu, mot pour mot)

RAPPORT TÂCHE 2.1 (`tech-moteur-physique`)

**Résultat.** Tâche faite, critère tenu : 912 tests sur 912 (853 avant), aucune empreinte changée.

**Fichiers touchés** (tous sous `/home/user/jeu-gestion-foot/jeu/`)
- `src/Match.Agents.Etat/EtatDuMatch.cs`, `PhotoDeLInstant.cs`, `ListeDActions.cs`, `ControleDesActions.cs`
- `src/Match.Agents.Etat/LignesDesDuels.cs` (nouveau : lignes `duel` et `faute`)
- `src/Donnees/LectureDesSituations.cs`
- Hors de ma ligne du plan, pour le point 5 et le contrôle raté : `src/Match.Agents/ImpositionsDeLaSituation.cs` et `src/Match.Agents.Physique/LeBallonJoue.cs` (deux ajouts)
- `tests/Match.Agents/TestsDeLEtatDeLEtape2.cs` (nouveau)
- `tests/Match.Agents/TestsDuMoteurAgents.cs` : une ligne, le `TACLER` sans agressivité est maintenant refusé pour cette raison et non plus pour « étape 2 »

**Commandes lancées, dernière ligne**
- `./simu verifier` : `RÉSULTAT : TOUS LES TESTS PASSENT (912 sur 912).`
- `./simu match --graine 42` : `Empreinte : bfca.f943.0f09`
- `./simu match --graine 42 --moteur factice --scenario essai` : `Empreinte : 2bc9.97be.63b1`
- Les 56 situations en graine 1, avant puis après : empreintes identiques.
- `reglages_moteur_non_lus` (en-tête de `s08`) : 51 noms, liste identique avant et après.
- Cinq essais de `./simu situation` sur un fichier provisoire, supprimé ensuite : les trois messages d'erreur s'affichent, et leurs exemples recopiés dans le fichier sont acceptés.
- `./simu nettoyer` : `sorties/` vide. Aucun paquet nouveau.

**Point 5.** L'état portait une vitesse nulle pour un joueur déplacé par la situation. Je l'ai corrigé : il porte maintenant la vitesse de son déplacement écrit du pas `du_pas` au pas `au_pas`, et zéro en dehors ou pour un déplacement d'un seul pas. La Physique ne déplace plus ce joueur (nouveau drapeau `DeplaceParLaSituation`). Seule `s08` a des joueurs déplacés ; son empreinte `a0b8.733a.3fb3` n'a pas changé.

**Choix à confirmer**
- **Qui écrit la désignation.** Rien ne l'écrit : `IDecision` ne rend qu'une intention et la Décision n'a pas accès à l'état. À trancher par `tech-architecte` avant la tâche 2.2a.
- **`sans_erreur` sur `TACLER` ou `DRIBBLER` forcé.** Je le refuse dans le lecteur, parce qu'un duel n'a pas d'erreur d'exécution. La spécification n'en dit rien.
- **`porteur` et `defenseur` d'un duel aérien.** Je les écris `null` plutôt que de les omettre.
- **« Éliminé jusqu'au pas ».** J'ai retenu le dernier pas de l'élimination, compris.
- **Contrôle raté.** La Physique l'écrit déjà dans l'état à la fin de chaque pas, pour que la 2.2a le trouve rempli.

**Pas fait**
- Fin du statut `deplace` au premier duel, règles R75 à R86, vitesse du gardien : hors tâche.
- Motifs de l'étape 2 : toujours refusés, la consigne n'ouvrait que les gestes.
- `LISEZMOI.md`, `specs/`, `technique/` : non touchés.
- `DRIBBLER` et `TACLER` ne contrôlent pas encore l'adversaire visé ni la portée (tâche 2.3a).

---
Note du CEO : relancé par le CEO : 912 sur 912 ; graine 42 `bfca.f943.0f09` ; factice `2bc9.97be.63b1`.
