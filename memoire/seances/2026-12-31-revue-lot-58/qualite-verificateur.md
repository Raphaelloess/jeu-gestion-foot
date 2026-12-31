# Vérification du lot 58 (R286, R287)

VERDICT : ACCEPTÉ AVEC 2 RÉSERVES NON BLOQUANTES (textes). Aucun chiffre faux, aucune empreinte divergente.

## Refait par moi
- Build Release --no-incremental : 0 erreur ; 5 avertissements, tous dans des tests d'avant (xUnit2029 x3, xUnit2000, CS8603 TestsDuLot46.cs:157) ; aucun dans les fichiers du lot 58. Le LISEZMOI du lot ne dit rien de contraire.
- TestsDesInterdits : 215 passés (215 annoncés). Architecture : 11 passés.
- Ciblés (Lot58 sauf le test « interrupteurs, matchs », DonneesDuMoteurAgents (396), MoteurAgents, PhysiqueMinimale) : 125 passés, 0 échec.
- Empreintes (./simu match / rejouer) : 42 = 6adb.4c65.52ef ; 18 = 6902.564c.223a ; F graine 1 = ebe4.e6ed.25ba ; G = 0d1f.71c5.7d19 ; G+R286+R287 (--a 45:10) = 0791.7753.51ea. Toutes identiques. Les empreintes des graines 1 à 16 sont gardées dans lot-58-empreintes.txt.
- Chiffres retrouvés dans les fichiers gardés (25 contrôlés) : 7/84, 1/71, 82,0 % (41/50), 18,8 % (9/48), tirs -1,00 [-2,41 ; +0,41], buts +0,31 [-0,57 ; +1,19] (2,81-2,50), 34,5 % (20/58) contre 1,5 %, 11,2 % [6,0 ; 20,0] (9/80), 8,59 % [7,79 ; 9,47] (367/4271), 0,017500 contre 0,017397 (écart 0,000103), 0,007923 (sans lui 0,0096 : exact), 28 mutants / 25 tués (28 lignes comptées), 38 cas (17 tests + 21 InlineData), 3,4 %->4,1 %, 12,6 %->9,5 %, 13,1 %->8,5 %, 627->593, 95,2 %->88,2 %, 1,31->1,12, 7,8 %. Divisions refaites : toutes justes.
- Mutations : 3 survivants (M10, M14, M15) signalés dans le LISEZMOI comme équivalents, avec M28 qui prouve les deux gardes ; acceptable.
- « Aucun résultat de contrôle réel » : justifié (le script Wyscout n'a aucune catégorie de contrôle ; le LISEZMOI et agents.json disent « hypothèse » / « SANS SOURCE »).
- Conclusion honnête : mixte, tirs et buts sans effet décelable, « ne pas allumer R286 en l'état », 16 graines et non 200 dit en clair. Retour d'expérience présent (ligne 7022). Pas de marqueur @@ . Chemins cités existent. git status propre (rien modifié). /tmp/simu-tests-* : supprimés après mes tests.
- Non lancé : le test long InterrupteurMatchs (remplacé par les 5 empreintes ci-dessus) ; suite complète (non demandée). L'affirmation du LISEZMOI « 3 408 dossiers restent » ne se vérifie pas ici (3 présents ici, d avant mes essais, laissés).

## Réserves (non bloquantes)
1. Étiquettes L58 incohérentes. jeu/donnees/reglages/agents.json : vitesse_min et vitesse_pleine = L58-1, part_max = L58-2, duree/part_dribble/part_tir = L58-3, part_lobee = L58-4. jeu/LISEZMOI.md « Lectures à valider » : L58-1 = part_max, L58-2 = vitesses, L58-3 = tout controle_suite.* (part_lobee compris), L58-4 = allumer ou non ; et la ligne « Sept réglages... (points L58-1 à L58-4) » mélange les deux. Correction : aligner l'un sur l'autre (par ex. renuméroter le LISEZMOI comme agents.json et mettre « allumer ou non » en L58-5, ou corriger les 7 mecanisme de agents.json) et dire dans la ligne des sept réglages quel réglage va à quel point.
2. Retouche mineure : la consigne annonçait « L58-1 à L58-3 », le LISEZMOI en compte quatre ; à harmoniser avec la réserve 1.

## À VALIDER PAR RAPHAËL
Les lectures L58-1 à L58-4 du LISEZMOI (valeurs sans source ; allumer ou non : recommandation = ne pas allumer R286).
