# chef-cto : relecture de la tâche 1.4a (recopiée mot pour mot par le CEO)

RELECTURE 1.4a (chef-cto). Rien lancé ni rejoué : lecture seule.

**1. AVIS : oui sous réserve.** La Physique seule produit les effets : frappes, contacts, sorties, remises et fin de période modifient l'état, la Décision ne rend que des intentions. Tirages tous dans le flux `physique` : z1 puis z2 à la frappe, U au contrôle, U' seulement si raté ; aucun dans la course ni les remises. Un défaut mineur : `Departager` (`LeBallonJoue.cs`, l. 610) tire dès qu'il voit une égalité, même si un autre joueur ou une sortie passe devant ensuite. Réserve : la fin de situation (reprise 1).
Non vérifié : l'ordre des tirages contre le texte des règles, les tests, le reste de `PhysiqueDuPas.cs`.

**2. DÉCISIONS**
- R57 et R58 dans la Physique : accepté, le code suit le plan (comme S32). `design-technique` et `tech-architecte` tranchent R87 avant 1.4c.
- Point d'accès gardé : accepté. La spécification (l. 174) dit déjà la formule inexacte ; `design-technique` l'écrit dans R57 avant 1.4c.
- S23 : bruit. Sur 200 : attendu 74, écart-type 6,8 ; 78 est à 0,6 écart-type. Sur 20 : attendu 7,4 ; 3 ou moins arrive 3 fois sur 100. S03 (b), S22 et S23 lisent sans doute le même premier tirage par graine : un seul échantillon, pas trois. La Conception remplace « environ 7 » par une fourchette.
- S24, 6,4 s : accepté.
- S24 à S26 arrêtées à la remise : accepté, 1.4c.
- `CommencerLaPeriode` hors boucle, `phase_arretee` : `tech-architecte` les inscrit à la ligne 1.4c, avec le sens lu dans l'état et ce que la Physique retient (remise à jouer, frappe en cours) rendu visible à la Décision.
- Fin de situation : à appliquer (spécification l. 609 ; S15, S18, S20 et le `sans_suite` du tir en dépendent). Les empreintes changent une fois.
- Ballon « porté par la situation », deux tests retirés : acceptés.
- Délais, hors-jeu sans tirage, allure du repoussé, touche sans dernier joueur, direction du raté, contacts après l'opération 4 : acceptés ; `design-technique` les écrit.
- Raphaël : rien à trancher. En mots simples : un joueur parti couper une passe va jusqu'au bout ; après une touche le jeu s'arrête, la suite vient avec le premier match.

**3. REPRISES AVANT 1.4b**
1. `tech-moteur-physique` : fin de situation fermée comme une période ; les 27 empreintes, ancienne et nouvelle, avec la preuve que seules les lignes finales s'ajoutent.
2. Avant 1.4c : `design-technique`, R57, R87 et la liste ci-dessus.
3. Avant 1.4c : `tech-architecte`, ligne 1.4c complétée.

**4. CONSIGNE 1.4b (`tech-moteur-physique`)**

« Tâche 1.4b du plan 0.4 (`technique/plan-technique.md`, ligne 1.4b, qui fait foi) : `TIRER` (R54 à R56, contre pendant le vol, `sans_suite`), `ARRETER` et prise du gardien (R69 à R72), situations de tir, S25 forme principale et exemple 2 compris. Source : `specs/moteur-de-match/01-etapes-1-2.md`. Module : `Match.Agents.Physique` ; tout autre fichier s'annonce avant d'être touché. Le tir passe par la frappe en cours et les sorties existantes ; retire les deux refus « 1.4b ». La Physique seule produit les effets ; écris dans le rapport l'ordre des tirages de chaque geste. Ajoute les tests manquants de R60 (le passeur retouche) et R62 (signalements levés). Ne bougent pas : les 599 tests, les empreintes de `jeu/LISEZMOI.md` après la reprise de fin de situation. Lance chaque exemple affiché. Rapport : mesuré contre annoncé sur 200 graines, écarts chiffrés, ce qui n'a pas été essayé. »

Fichiers lus : `/home/user/jeu-gestion-foot/jeu/src/Match.Agents.Physique/LeBallonJoue.cs`, `CourseAuBallon.cs`, `BallonMort.cs` (même dossier), `/home/user/jeu-gestion-foot/technique/plan-technique.md` (l. 786-797), `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (l. 174, 609, 1299 seulement), la fiche et le rapport du développeur.
