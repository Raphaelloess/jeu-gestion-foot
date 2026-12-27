# Vérification : lot 41 (R253 centre estimé comme un centre, R254 relance du défenseur pressé), 2026-12-27

VERDICT : OK avec 4 réserves non bloquantes (2 textes périmés à corriger). Rien corrigé, rien commité, branche claude/project-thread-mftm5h, `git status` propre.

## Refait, un par un
- Éteint : graine 42 = 6adb.4c65.52ef ; graine 18 = 6902.564c.223a. Conformes.
- R254 (ensemble + r254, graine 1, --notes-du-porteur) : Empreinte f0f7.5fd4.de9d. Pas 310 : A7, pression 0,6322, `passe_sol` vers le 8 (6,76 m, p 0,783) ; conduite_but p 1,0, note 0,0102 (sans bruit 0,0097, le « 0,0097 » du LISEZMOI est la note sans bruit) : conforme. Pas 454 (A4, 0,8946, vers le 3, 0,725) et 472 (A3, 0,6787, vers le 2) : conformes.
- R253 (ensemble + r253) : Empreinte 3144.69bc.4485. Pas 604 : A10 en (29,31 ; -23,86), `passe_lobee` vers le 8, p 0,438 exact (passe au sol 0,3096, sous le plafond 0,321). Pas 4941 et 5439 (B9 vers le 10) et 6272 (A5) : lobée à 0,438. Conformes.
- TestsDuLot41 : 13 réussis sur 13 (12 en 3 s, plus InterrupteurMatchs seul, 28 min 37 s : 42 et 18 éteintes, 42 avec ensemble 016e.9dc0.4925, avec R253 9697.7a97.ef52, avec R254 4a63.9dad.dd26).
- Réglages : agents.json = 346 valeurs ; Assert.Equal(346) dans TestsDeLaPhysiqueMinimale ; ValeursDeLaSpecification = 346 et DisplayName « 346 » dans les tests de données ; LISEZMOI l. 5198 « 346 (343 avant) ». Les 3 clés présentes (0,33333 ; 0,438 ; 0,321).
- Scripts : resume_du_lot_41.py sur ens-b-r247-r248.csv + lot-41.csv + lot-41-graines-9-16.csv = lot-41-resume.txt (identique). centres_wyscout_lot_41.py sur /tmp/wyscout = lot-41-centres-wyscout.txt (identique).
- Chiffres relus dans lot-41-resume.txt : centres 25,28 → 18,75 (−6,53 *) ; hors-jeu 2,09 → 3,25 (+1,16 *) ; R254 : tirs +2,56 *, fautes −3,97 *, passes 499,56 → 583,53 (+83,97), précision 81,7 % ; R253+R254 tirs −0,50 sans *, penaltys +0,22 * ; R246+R252 : tirs +6,34 *, buts +0,91 *, précision 88,5 % ; contre R246+R252, ajouter R253+R254 : tirs −0,72, buts +0,12 sans *. Journaux graines 1 à 4 (lot-41-journaux…txt) : tiers défensif 9,7 → 27,0 % ; défensif→défensif 17,5 → 97,0 ; interceptées 76,4 → 36,1 ; séries de 3 : 0,62 / 1,00 / 0,12 / 1,25 / 0,88 ; passes touchant la zone 36,63, 42,50, 38,75, 34,51, 52,62, 52,50 : tous justes.
- Plafonds : 43,8 % [43,2 ; 44,4] sur 26 342 centres hauts (tag 801) dans la surface ; 32,1 % [31,3 ; 32,9] sur 13 489 sans le tag. Hypothèse « tag 801 lu comme haut » écrite 5 fois (LISEZMOI 1.2 et L41-2, agents.json des deux clés, LeLot41.cs, script). Wyscout compte des centres « précis » (tag 1801), le moteur des centres « reçus » : le LISEZMOI le dit (« définitions voisines, pas identiques »).
- Textes : aucun @@TESTS@@ ; « 343 » restants datés lot 40 ; pas de Math.Min/Math.Max dans le code ajouté (LeLot41.cs utilise une comparaison directe) ; Plans.cs (« lot-41 », 5 configurations) et Interrupteurs.cs portent les clés ; modules touchés du LISEZMOI = `git show --stat` ; retour d'expérience (a à f) présent.
- Disque : 171 /tmp/simu-tests-* avant, 171 après (aucun des miens ne reste).

## Honnêteté
Oui sur tous les points demandés : surcirculation 584 contre 409 (Lecture, À valider, 1.4 du retour d'expérience f) ; « R254 ne fait pas partir la passe plus tôt, elle remplace une conduite » (À valider) et « faire partir la passe plus tôt » dans Ce qui n'est pas fait ; essai du premier contact abandonné (1.3) avec sa cause ; L41-1 (tiers sans source) « SANS SOURCE » dans agents.json ; L41-2 hypothèse tag 801 ; R254 seule sans l'ensemble non étudiée, dit.

## Réserves non bloquantes
1. Texte périmé (essai abandonné) : `jeu/src/Commande/Balayage/Interrupteurs.cs` l. 95 décrit R253 par « la chance que l'équipe gagne le premier contact face aux défenseurs et au gardien… » ; `jeu/src/Match.Agents/MoteurAgents.cs` l. 1037 : « qui gagne le premier contact ». La règle codée plafonne la réussite estimée par la réussite réelle des centres de cette hauteur. À réécrire (descriptions affichées par la liste des lots).
2. LeLot41.cs (résumé du haut) : « Aucune valeur de réglage n'est nouvelle sauf la limite du tiers » : faux, `centre.reussite_haut` et `centre.reussite_sol` sont aussi nouvelles (trois en tout).
3. « Centres 94 % lobés, 7 au sol sur 136 (graines 1 à 4) » : 129/136 = 94,9 %, soit 95 % arrondi ; et ce décompte n'est dans aucun fichier du dépôt (non recompté). Écrire 95 % ou le détail.
4. « Les passes interceptées tombent de 76,4 à 36,1 » (paragraphe « La base permet-elle… ») vient des 4 graines des journaux, alors que les tirs +6,34 et buts +0,91 viennent des 16 graines : à préciser « (graines 1 à 4) ».

## À reprendre
Rien de bloquant. Facultatif : réserves 1 à 4.

FAIT : lot 41 relu et rejoué : empreintes éteintes, rejeux f0f7.5fd4.de9d et 3144.69bc.4485 avec les scènes citées, 13 tests sur 13, 346 réglages, scripts et chiffres recalculés : OK.
FICHIERS : /home/user/jeu-gestion-foot/memoire/seances/2026-12-26-revue-lot-41/qualite-verificateur.md
COMMENT VÉRIFIER : depuis jeu/ : `./simu match --graine 42` (6adb.4c65.52ef) ; les deux commandes « Pour regarder R254 » / « R253 » du LISEZMOI ; `dotnet test tests/Tests.csproj --filter "FullyQualifiedName~TestsDuLot41"` (13 réussis, environ 30 min).
À VALIDER PAR RAPHAËL : L41-1 (un tiers), L41-2 (tag 801 = haut), réutilisation des réglages R235/R237/R46, surcirculation de R254, centres lobés à 95 %. Ne rien allumer seul.
CE QUI RESTE : suite complète, 131 tests annoncés, mutations, décompte 7/136 non refaits.
