VERDICT : ACCEPTÉ avec réserves. Détail : `qualite/rapports/2026-12-10-verification-etape-1-tache-1-4a.md`.

Relancé : 599/599 ; graine 42 `2bc9.97be.63b1` ; lot 6/6 ; 27 situations, deux fois, toutes les empreintes conformes (S24, s25-passe, S26 identiques aux graines 1, 2, 7).

Écarts chiffrés : aucun. Passes recalculées en 0,1 s : journal à 0,004 m. S22 : départ 14,283 m/s, contact u = 61,26 (calcul continu 61,20) pour « 61,3 ». S23 : 24,454 m/s, p = 0,63. S24 : sortie pas 7, remise pas 71 = 6,4 s pour « 7 s environ » (écart expliqué, déclaré). Course de B6 conforme à R8.

Probabilités (200 graines, Wilson 95 %) : s03-b 166, 0,830 [0,772 ; 0,876], annoncé 0,83 ; S22 136, 0,680 [0,612 ; 0,741], annoncé 0,70 ; S23 122, 0,610 [0,541 ; 0,675], annoncé 0,63. S23 « 78 ratés sur 200 » : bruit (74 attendus, écart-type 6,8). Graines 1 à 20 : 3 ratés (p = 3 %), mais 21 à 200 : 42 %.

Moteur : la Physique ne reçoit que `physique` et `arbitre`, jamais `decision` ; l'issue est écrite après le tirage du contrôle.

Tests : cinq réglages changés dans /tmp ; empreintes qui bougent, 1 à 15 tests rouges.

Pages S22 et S24 : aucune erreur ; horloge de jeu effectif figée du pas 7 au pas 71.

Fiche de test : tous les « Tu dois voir » sont exacts. Lisibilité : à l'étape 6 l'horloge reste à 00:00 avant et pendant l'arrêt, donc figée plutôt qu'arrêtée ; étape 3, la ligne `passe` précède `controle` ; `s22.json` dit « vers 11,5 m » (réel 11,26).

À trancher (déclarés, confirmés) : R5 non branché (pas de seconde période) ; pas de `phase_arretee` pendant le ballon mort ; fin de situation non fermée comme une période.

Non vérifiable : Mac ; ouverture automatique du navigateur ; R60 passeur, R62 signalements ; avis de Raphaël. Copie /tmp supprimée, `./simu nettoyer` fait.
