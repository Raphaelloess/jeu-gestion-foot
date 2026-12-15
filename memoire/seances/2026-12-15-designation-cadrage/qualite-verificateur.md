# Vérification : R115, qui sort sur le porteur (désignation par le temps d'accès au point de cadrage, deux rangs, cas (e) relu)

## Tour 1

VERDICT : ACCEPTÉ AVEC RÉSERVES. Le code suit R115 sans valeur nouvelle, les 1 566 tests passent, toutes les empreintes demandées sont retrouvées, le programme de calcul dit « aucun écart ». Trois réserves : (1) le va-et-vient de la désignation est réel et la spécification se trompe sur sa cause (voir 6) ; (2) le texte du point 106 décrit un comportement que le moteur n'a pas ; (3) deux tests ont perdu une assertion sans version « R115 éteinte » (voir 2).

## Ce que j'ai réellement fait

- Lu : R115 (cas limites 1 à 12, tests 16 à 24), S63, points 106 à 111 dans `specs/moteur-de-match/01-etapes-1-2.md` ; `design-tactique.md` et `tech-moteur-ia.md` ; `designation_cadrage-sortie.txt` ; `SortirSurLePorteur.cs` en entier ; les diffs de `LeDefenseurDesigne.cs`, `DecisionDesJoueurs.cs`, `ImpositionsDeLaSituation.cs`, `MoteurAgents.cs`, `LectureDesSituations.cs`, `CommandeMatch.cs` ; le diff de tous les tests modifiés.
- Lancé dans le dépôt : `./simu verifier` ; `python3 specs/moteur-de-match/calculs/designation_cadrage.py` ; `./simu match --graine 42 --sans-positions` et `--graine 18` ; `./simu situation <nom> --graine 1 --sans-ouvrir` pour s63 (et ses 4 variantes), s62, s62-seul, s57, s57-sans-compensation, s62-sans-compensation.
- Pour ce que la ligne de commande ne permet pas (interrupteur éteint, journaux pas à pas), j'ai copié le dépôt dans `/tmp/verif` et ajouté là un fichier de test jetable (`VerifTmp.cs`). Rien n'a été modifié dans `/home/user/jeu-gestion-foot` (hors ce rapport).

## Constats

**(1) Code conforme à R115, sans valeur nouvelle : CONFORME.**
- Mesure : k = t/0,1 s en boucle, P(t) borné coordonnée par coordonnée, K(t) = point de R76 sur P(t), durée de course « départ arrêté » (R7), sans réaction, `controle.rayon` non retiré ; d_J = distance au point de rencontre. Conforme.
- Rangs : rang 1 si d_J ≤ rayon (borne comprise), rang 2 si le porteur est dans le rayon. Choix : rang 1, sinon rang 2, sinon personne. Départage : plus petit k, puis désigné en place, puis plus courte course, puis plus petit numéro. Conforme.
- Cas (e) relu : D n'est pas de rang 1 et un autre candidat l'est ; ordre (a), (b), (c), (e), (d) ; couvreur non écarté au cas (d) quand R115 est allumée. Conforme.
- Seule constante : `DistanceDeLaMesureDuCeo = 15.0`, qui sert au compteur (c) (mesure du CEO, citée par la spec) et ne change aucun comportement. Aucune valeur de réglage nouvelle ; aucun tirage ; pas de mémoire.
- `SansTacleNiDribble` n'est pas étendu (`AccesAuPointEteint` ne lit que `SansAccesAuPointDeCadrage`).

**(2) `./simu verifier` : 1 566 sur 1 566, 0 échec. Tests modifiés relus : réserves mineures.**
- Version « R115 éteinte » qui garde l'ancienne assertion, vérifié sur le diff : la seule ligne changée est l'appel (`sansAcces: true`), les assertions sont intactes, plus des assertions ajoutées pour R115 allumée.
  - `TestsDeLaCompensation` : S62 (test 10), S62 et S57 « sans-compensation », interrupteur, et les tests sur photo (Decision avec `SansAccesAuPointDeCadrage = true`).
  - `TestsDuDefenseurDesigne` : S29-loin et S31-approche (R75 relue éteinte ; R115 allumée ajoutée : B4 au pas 6, B4 au pas 1).
  - `TestsDuTacleEtDuDribble` : S31 (tacle au pas 14, 20 graines, élimination, retour) éteinte ; R115 allumée ajoutée (tacle au pas 12).
  - `TestsDeLaProtectionDeLAxe` : s50-cran-3 (deux tests), s50-ballon-bas, `MoteurSansLAxe`, `MoteurDu13`, etc.
  - `TestsDeLAnticipation` [11] : ancienne assertion gardée éteinte, nouvelle ajoutée (B5 désigné en (90 ; −4,5)).
  - Les autres fichiers (`TestsDuControleRate`, `TestsDuReceveurVise`, `TestsDuTempsDeReaction`, `TestsDeLaLigneLueAuTemps`, `TestsDesJoueursAuBallon`, `TestsDuPorteur`, `TestsDesDuelsAuSol`, `TestsDuTacleSansObjet`) : l'interrupteur est ajouté aux anciens moteurs, aucune assertion touchée.
- Empreintes de 16 situations et du match 42/18 remplacées par les nouvelles valeurs (`TestsDuBallonJoue`, `TestsDuTirEtDuGardien`, `TestsDesNotesDuPorteur`, `TestsDeLaDefenseDesTirs`, `TestsDeLaRetoucheDeLAxe`, `empreintes-agents.json`). Normal, mais les anciennes valeurs de mesure du match 42 (134 tirs, 30 contrés, etc.) ne sont plus assertées nulle part en version éteinte : seules les empreintes d'avant le sont.
- Réserve A, assertion perdue sans équivalent : `TestsDeLEtatDeLEtape2.VitesseHorsDeplacement`. L'ancienne assertion « vitesse (−3 ; 4) dès le pas 10 » est remplacée par « (0 ; 0) au pas 10, (−3 ; 4) au pas 11 ». Il n'y a pas de version « éteinte » : le changement de `ImpositionsDeLaSituation.cs` est inconditionnel (non couvert par l'interrupteur). C'est exactement le cas limite 12 / demande (b) de la spec. J'ai vérifié qu'il ne touche aucune empreinte d'avant : seuls S62, S62-seul, S62-sans-compensation et S63 (et variantes) ont un déplacement de joueur avec « du_pas » ≥ 1 ; les 121 situations d'avant retrouvent leur empreinte (voir 3 et 5).
- Réserve B, assertion perdue : `TestsDeLaCompensation.LesCompteursDuMatch` passe de 6 à 5 assertions. La ligne « Relais de compensation (R106) » n'est plus affichée quand R115 est allumée, donc plus testée ; elle n'est atteignable par aucune commande (seulement avec l'interrupteur). C'est voulu par la spec (demande (d)), mais ce chemin n'a plus de test.

**(3) Empreintes : CONFORME, refaites par moi.**
- R115 allumée : graine 42 `b318.a678.e3f9`, graine 18 `8708.c627.e00f` (sorties de `./simu match`, copiées).
- `SansAccesAuPointDeCadrage` seul (harness) : graine 42 `5f64.729b.7f25`, graine 18 `f75c.e36f.bc40`. Avec `SansCompensation` en plus : `a31f.2919.28da` et `e392.8343.3336`. `SansTacleNiDribble` + éteinte : `23da.9090.8cd2` / `bb27.28cf.bbce` sont assertées par un test qui passe ; l'interrupteur `SansTacleNiDribble` seul garde R115 allumée (test `SansTacleNEteintPasR115`).
- `empreintes-avant-cadrage.json` : ses 4 empreintes de match (graines 1, 42, 43, 2026) sont identiques à celles de `empreintes-agents.json` au dernier commit (je les ai comparées avec `git show HEAD:`). Les 121 situations : éteinte, 0 écart ; allumée, **exactement 16** changent : s14-courte, s14-longue, s24, s27, s27-engagement, s28, s29-loin, s31, s50-ballon-bas, s50-cran-3, s55-fort, s55-sans-anticipation, s56, s56-fort, s56-part, s62. C'est la liste du développeur.
- Trois situations tirées au hasard (`shuf` : s62, s27-engagement, s55-fort). Journal éteint comparé à journal allumé, ligne par ligne, et désignations pas par pas :
  - s62 : tout est identique jusqu'à la trame du pas 2 ; à ce pas, A4 est désigné (éteinte : A6 reste désigné). Première différence = une désignation.
  - s27-engagement : identique jusqu'à la trame du pas 142 ; à ce pas, A10 est désigné (éteinte : personne). Première différence = une désignation. Remarque : le tableau du développeur écrit « mêmes événements » que s27 (pas 92) ; pour l'engagement, la première différence est au pas 142.
  - s55-fort : identique jusqu'à la trame du pas 18 ; A7 est désigné à la place de A10 (désigné au pas 17). Première différence = une désignation (cas (e) relu).

**(4) S63 et variantes, comparées au calcul : CONFORME.** Empreintes relancées : s63 `51ab.75ff.3d12`, s63-sans-regle `b884.df5f.89d9`, s63-arret `43f3.8425.9609`, s63-arret-sans-regle `43f3.8425.9609`, s63-miroir `5944.1b49.084a`, s62 `80ad.96cd.ec30`, s62-seul `b4ee.6ccf.ad2b`, s57 `8ec6.b6cf.9b8e`, s57-sans-compensation `b34b.4097.4e94`, s62-sans-compensation `ea53.1492.2e61`. Les tests 16 à 24 passent (A7 au pas 1, A3 au pas 2 puis à chaque désignation, poses au pas 40 ; symétrie). Écart de spécification, signalé par le développeur et confirmé par moi : la spec attend, pour `arret-sans-regle`, A3 désigné vers le pas 18 « à la main » ; le programme et le moteur donnent A7 seul, et la même empreinte que `arret`. Le test écrit ce que le programme dit.

**(5) Vitesse du joueur « déplacé par la situation » : CONFORME.** Nulle au premier pas du déplacement, puis déplacement/0,1 s. Aucune empreinte d'avant n'est altérée : 121 situations à leur empreinte avec l'interrupteur éteint, dont S62-seul et S62-sans-compensation, les seules d'avant avec « du_pas » ≥ 1 sur un joueur. Voir la réserve A pour l'unique test dont l'assertion change.

**(6) Compteurs et allers-retours : chiffres confirmés, ANOMALIE À EXPLIQUER (va-et-vient réel).**
- Graine 42 : cadreurs dépassés 1 967 sur 13 210 (14,9 %) allumée, 3 279 sur 12 168 (26,9 %) éteinte. Graine 18 : 14,8 % contre 28,5 %. Rang 2 : 724 / 742. Relais (e) relu : 447 / 466. Test 23 : 0, CORRECT. Allers-retours : **84 contre 26** (graine 42), 78 contre 22 (graine 18). Tout est identique au rapport du développeur.
- Nuance sur le compteur : il compte A → B(…) → A, B pouvant rester désigné plusieurs périodes. En ne gardant que les triplets stricts A@t1 → B@t2 → A@t3 consécutifs, je retrouve 36 cas sur la graine 42 ; j'en ai lu 21 en détail (porteur, vitesse du porteur, k et course de chacun).
- Causes concrètes trouvées (graine 42), de la plus fréquente à la plus rare :
  1. **Le porteur n'a pas changé de direction, contrairement à ce que dit la spec.** La spec écrit : « un aller-retour A → B → A demande que le porteur change de direction ». Faux sur au moins : pas 14341 à 14354 (B3 → B4 → B3 → B4, porteur à (5,53 ; 0,90) m/s constant, sans interruption) ; pas 15468 à 15478 (porteur à (−5,07 ; 2,38) constant) ; pas 26018 à 26028 (porteur à (5,37 ; −1,01) constant).
  2. **Le départ arrêté ignore la vitesse du candidat.** Exemple pas 14343 : B4 court à 4,4 m/s dans le sens opposé au porteur (il remonte avec sa ligne, motif `alignement`). Mesuré « à l'arrêt », il est de rang 1 (course 6,94 m ≤ 8) et il est désigné (cas (e), pas 14344). Mais il doit freiner et faire demi-tour ; en 5 pas, il s'éloigne encore de 1,3 m, sa course passe à 8,41 m > 8 : il perd le rang 1, B3 (qui avait été désigné puis rendu à `marquage`, sa vitesse tombée de −1,65 à +0,7) est repris au pas 14349. Le point 111 de la spec décrit ce choix (« départ arrêté, comme aujourd'hui ») mais ne prévoit pas ce va-et-vient. Même mécanisme pas 2046 à 2056 (A4 puis A3 puis A4).
  3. **Le seuil du rang 1 (rayon de 8 m) bascule au pas près.** Pas 21434 à 21436 : A4 course 8,45 m (pas de rang 1), A7 7,65 m (rang 1) → (e) donne A7 ; au pas suivant A7 passe à 8,22 m, A4 à 7,91 m : (e) redonne A4. Aller-retour en 2 pas, sans mouvement notable du porteur (v passe de 2,20 à 2,25 m/s). Pas 24394 à 24397 et pas 457 à 464 : même schéma (écart de 2 pas).
  4. **Deux candidats de rang 2 qui ne se rejoignent jamais** : pas 14348, B4 course 8,41 m (hors rayon, à 8,07 m du porteur) et B3 course 18,9 m (k = 36) à 5,9 m du porteur : B3 est pris « faute de mieux » alors qu'il n'atteindra le point qu'après 3,6 s. À la période suivante, la comparaison de k entre rangs 2 les alterne.
  5. Accélération du porteur (pas 2050 à 2055 : 4,0 à 5,6 m/s) : sa course au point passe de 6,2 à 9,1 m, A3 perd le rang 1.
- Sur les 21 cas lus : 15 sont à 5 pas (redésignation de période), 6 à 1 ou 2 pas (cas (e)). La protection n° 3 de la spec (« le désigné en place gagne les égalités ») ne joue qu'à k exactement égal ; elle ne protège pas contre ces cas.
- Le code fait ce que R115 écrit : ce n'est pas une faute du développeur. C'est un défaut de la règle, à trancher par `design-tactique` : tenir compte de la vitesse du candidat, ou une marge (la spec l'a refusée, « valeur inventée »). Je ne propose pas de valeur. Les 84 allers-retours sont un signal de plus de 3 fois l'état d'avant.

**(7) Programme de calcul : CONFORME.** `python3 specs/moteur-de-match/calculs/designation_cadrage.py` : dernière ligne « RÉSULTAT : aucun écart. » ; sa sortie est identique caractère pour caractère à `designation_cadrage-sortie.txt`.

**Règles fixes : CONFORME.** Aucun vrai nom ; le match produit le résultat ; aucune vérité affichée ; pas de hors-périmètre repéré.

## À reprendre / à signaler (aucune n'oblige à refuser)

1. **Va-et-vient (point 6)** : à faire arbitrer par `design-tactique` ; la phrase « un aller-retour demande que le porteur change de direction » et la protection n° 3 sont à corriger dans la spec, car les cas ci-dessus les contredisent. À VALIDER PAR RAPHAËL : tenir compte ou non de la vitesse du candidat dans le temps d'accès ; accepter ou non une marge d'hystérésis (valeur à sourcer).
2. **Spec, point 106, « Ce qu'il regarde »** : dit que `s63-arret-sans-regle` montre le 3 qui sort vers le pas 18. Faux (A7 seul, même empreinte que `arret`). Raphaël qui suivrait ce texte ne verrait pas ce qui est écrit. Le texte de test 17 et la ligne S63 de la spec le disent aussi. À corriger par `design-tactique`.
3. **Spec périmée** : « Spécification seulement : rien n'est codé », « [à créer avec la tâche de R115] », « jamais lancé : à lancer par le CEO » sont à mettre à jour.
4. **Réserves A et B du contrôle 2** : une assertion de vitesse remplacée sans version éteinte (justifiée par le cas limite 12) ; la ligne R106 de `./simu match` n'est plus testée.
5. **Compteurs « éteinte »** (26,9 %, 28,5 %, allers-retours 26 et 22) : aucun test ne les fixe ; je les ai seulement refaits (identiques au rapport).

## Comment Raphaël peut vérifier lui-même

- `cd jeu && ./simu verifier` : doit finir par « TOUS LES TESTS PASSENT (1566 sur 1566) ».
- `./simu match --graine 42` : la ligne « Empreinte » vaut `b318.a678.e3f9` ; le bloc « Défenseur qui sort sur le porteur (R115) » montre 14,9 % de cadreurs dépassés et 84 allers-retours.
- `./simu situation s63 --graine 1` : le carré 7 est désigné au pas 1, le carré 3 sort dès le pas 2. `./simu situation s63-arret-sans-regle --graine 1` : le 7 seul (et non le 3 vers le pas 18, comme l'écrit le point 106).
