# Vérification : lot 36 (R246 interceptions manquées), 2026-12-26

VERDICT : OK, avec 3 réserves non bloquantes (formulation de la source, une pièce non citée, un arrondi). Rien corrigé, rien commité, branche inchangée (`git status` propre).

## Refait (un par un)
- Éteint : `./simu match --graine 42` = 6adb.4c65.52ef ; graine 18 = 6902.564c.223a. Conformes.
- Rejeu du LISEZMOI (graine 1, 00:00, plus15 + r246) : « Identique au journal enregistré : OUI », Empreinte 662c.808e.6c6d. Journal : pas 7, A11 en (-0,07 ; 5,37) passe au 9 visé en (4,56 ; 22,81), `"issue":"recue"`, `"touche_par":{"equipe":"A","numero":9}`, `"pas_fin":17` ; B10 en (0,22 ; 8,13), motif « cadrage », à 2,8 m devant lui : conforme au texte. Le cas « sans R246 » (9d77.656a.f3d2, coupe au pas 8) n'est pas rejoué ; 9d77 est la valeur du csv.
- Empreintes de `lot-36.csv` : les 16 (8 plus15, 8 avec R246) sont identiques à celles écrites au LISEZMOI.
- Tests : TestsDuLot36 = 17 réussis, 0 échec. Avec TestsDeLaPhysiqueMinimale, TestsDesDonneesDuMoteurAgents, TestsDuMoteurAgents : 105 réussis, 0 échec. 334 lu dans TestsDeLaPhysiqueMinimale l. 96 et TestsDesDonneesDuMoteurAgents l. 16 ; LISEZMOI dit 334 (le 333 de la ligne 4457 est l'historique du lot 35, juste). Les « 1 098 cas » du LISEZMOI ne sont pas refaits (pas de suite complète).
- Scripts : `resume_du_lot_36.py` et `comparer_lot_36.py` relancés, sortie identique à `lot-36-resume.txt` et `lot-36-passes-16-graines.md`.
- Chiffres relus dans les fichiers : passes interceptées 2400/14945 = 16,1 % → 1129/14503 = 7,8 % (rapport 2,06, « 2,1 » juste) ; précision 79,4 → 88,6 % ; corners 2,38 → 4,06 ; tirs 15,25 → 23,38 (+53,3 %, juste) ; penaltys 0,19 → 0,41 ; buts 1,59 → 2,06 ; centres 24,78 → 31,72 ; tiers offensif avant 61,5 → 72,5 % ; 354/489 = 72,4 % avec un défenseur à portée contre 206/2947 = 7,0 % sans ; 33/567 = 5,8 %, 83,4 %, 3,46 m, 31,4 %, 4,46 m/s, 43,2 %, 30/567 = 5,3 % : tous dans `lot-36-diagnostic-plus15-graines-1-a-4.txt`. Vitesses après R246 (7,5 / 8,6 / 9,1 %) justes. Corners par origine : 31/32 = 0,97 (41 % de 76), 17, 8, 16, 4 puis 42, 34, 9, 34, 7 : justes. Wyscout : 1581/18181 = 8,7 %, 0,43 par équipe et par match, 9,5 % des arrêts. 28 % (0,97/3,41) et 57 % (0,97/1,69) : justes. Séries 1-8 et 9-16 (tirs 15,19/15,31 → 24,50/22,25, etc.) : justes.
- Marqueurs : aucun `@@TESTS@@`. Aucun `Math.Min`/`Math.Max` dans LesInterceptionsManquees.cs, InterrupteursDuLot36.cs, CompteursDuLot36.cs, TestsDuLot36.cs. Modules touchés : liste du LISEZMOI conforme au `git show --stat` (Physique : LeBallonJoue.cs, PhysiqueDuPas.cs, LesInterceptionsManquees.cs ; aucun module de la Décision) ; clé et plan `lot-36` présents (Interrupteurs.cs l. 88, Plans.cs l. 9 et 230-240). Retour d'expérience (étape 6) présent (a à e).
- `/tmp/simu-tests-*` : 0 avant, 57 après mes tests, supprimés (0 restant).

## La source « fiche 03 »
`recherche/tactique/03-passes-coupees-en-route.md` existe, question 3 (l. 48-55). Elle dit bien : « λ = 4,3 par seconde dans le code lu et dans arXiv 2504.18250 (3,99 chez Rios-Neto : les sources divergent) ». Réserves :
1. Non bloquante : le LISEZMOI met entre guillemets une phrase qui n'est pas mot pour mot (« dans le code public lu », arXiv omis). À écrire « dans le code lu et dans arXiv 2504.18250 ».
2. Non bloquante : « niveau probable » n'est pas écrit sur cette puce de la fiche (la question 3 n'a pas d'étiquette) ; la fiche dit aussi que les articles de Spearman n'ont pas été lus (reprises seulement) et que ses paramètres sont des réglages ajustés, pas des mesures de joueurs. Le LISEZMOI le reconnaît (point 2 des lectures à valider : « pas une mesure de footballeur »). Mieux dit : « probable (reprises concordantes, 3,99 divergent) ». Le 2.2 (8 à 8,8 m/s, établi) et le 2.4 (1 m, SANS SOURCE) sont corrects.

## Honnêteté
- « Ne pas allumer seule » est écrit en titre de section, au point 3 des chiffres (« R246 corrige un mécanisme faux ; elle n'est pas à allumer seule »), et en lecture à valider n° 1 (recommandation : ne pas l'allumer dans la référence avant que `design-equilibrage` ait tranché). Oui.
- Tirs +53 % : visibles dans le titre, en gras dans le tableau (15,25 → 23,38), au point 3, et au point 1 des lectures. Oui. Penaltys, centres et buts aussi cités.
- La cause « les lots 19 à 35 ont réglé les tirs avec un défenseur trop parfait » est une explication plausible, non mesurée ; le texte l'affirme sans « probablement ». Non bloquant (reformuler en hypothèse).
- Hypothèse de la consigne (défenseurs trop loin) réfutée avec chiffres (5,8 %) ; corners après arrêt : écart inverse de l'attendu, dit clairement. « Rien codé pour le gardien » dit.

## Autres réserves non bloquantes
3. `qualite/balayage/2026-12-23/candidate-plus16-r246.txt` est dans le commit mais absent de la liste des données du LISEZMOI. Réel « 15,2 % d'imprécises » : 100 - 84,7 = 15,3 (arrondi).

## À reprendre
Rien de bloquant. Facultatif : corriger les trois points ci-dessus dans « Le lot 36 ».

FAIT : lot 36 relu et rejoué ; empreintes, rejeu, 17 tests, 334, chiffres, source et honnêteté vérifiés. OK, trois réserves non bloquantes.
FICHIERS : memoire/seances/2026-12-26-revue-lot-36/qualite-verificateur.md
COMMENT VÉRIFIER : `./simu match --graine 42` depuis jeu/ (6adb.4c65.52ef) ; la commande « Pour le regarder » du LISEZMOI (662c.808e.6c6d) ; `dotnet test tests/Tests.csproj --filter "FullyQualifiedName~TestsDuLot36"` (17 réussis).
À VALIDER PAR RAPHAËL : rien de nouveau ; allumer ou non R246 (recommandation : non, seule), valeur 4,3 (L36-1), rayon 1 m sans source.
CE QUI RESTE : suite complète (1 098 cas du LISEZMOI) non relancée ; rejeu « sans R246 » et journaux des 16 graines non refaits ; chiffres « réel » (tirs 11,5 à 14, etc.) repris des fiches, non revérifiés.
