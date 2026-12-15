# chef-cto : relecture technique de R115 (qui sort sur le porteur)

## Tour 1

# Relecture technique de R115 (qui sort sur le porteur) : chef-cto

**VERDICT : ACCEPTÉ AVEC RÉSERVES.** Le code fait ce que dit R115. Quand on l'éteint, il redonne exactement l'ancien code. Il ne crée aucun effet de bord dans l'ordre du pas ni dans les tirages. Le commit peut se faire. Les réserves ne demandent aucune retouche du code de la règle. Une seule est un préalable avant toute autre correction : la mesure des allers-retours (point 6). Les autres portent sur la spécification et sur les tests.

**Limite de ma relecture.** Je n'avais pas d'accès au terminal. Je n'ai donc lancé ni `git diff`, ni les tests, ni un match. J'ai lu les fichiers tels qu'ils sont aujourd'hui. Les huit tests dont seule l'empreinte de référence a changé (`TestsDuBallonJoue`, `TestsDuTirEtDuGardien`, etc.) n'ont pas été relus un par un. Les chiffres du match viennent du rapport de `tech-moteur-ia`.

## (1) Le code suit-il R115, sans effet de bord ?

**Oui.**

*Ce qui est conforme à R115 :*
- **Le point à tenir.** K(t) est calculé sur le porteur prolongé, avec la formule de R76. Il sert aussi en zone de danger. `SortirSurLePorteur.cs`, `AccesAuPoint` et `PointDeCadrage`.
- **La mesure.**
  - t = k / 10, sans réaction, sans retrait de `controle.rayon`, départ arrêté (R7).
  - Une fois P(t) arrêté, le raccourci vers le bon k est correct : il part d'un arrondi, puis il est corrigé par la même comparaison que la boucle.
  - La boucle se termine toujours. La vitesse et l'accélération ont un plancher, et un porteur plus rapide que J finit sur une ligne.
- **Les rangs.** Ils sont « borne comprise », comme la spécification le demande.
- **Le choix.**
  - L'ordre est le bon : rang, puis k, puis désigné en place, puis plus courte course, puis plus petit numéro.
  - L'ordre des cas est (a), (b), (c), (e) relu, (d).
  - Le couvreur n'est plus écarté au cas (d).
  - `RangDecisif` et `Relais` ne sont plus comptés quand R115 est allumée : la demande (d) est traitée.

*Ce qui n'a pas d'effet de bord :*
- **Les tirages.** Le nouveau code n'en fait aucun.
- **Les compteurs.**
  - `CompterLaDesignation` et `SuivreLesAllersRetours` ne font que lire.
  - Aucune décision ne relit ce qu'ils notent.
  - `CompterLaDesignation` passe après les cibles finales du pas (`DecisionDesJoueurs.cs`, l. 337).
- **Le cache des mesures (`AccesMemorise`).**
  - Il est vidé à chaque nouvelle photo, et `Photographier` crée bien une nouvelle photo à chaque pas.
  - Le test 19 vérifie aussi ce vidage.
- **La règle éteinte.** Chaque branche nouvelle s'ouvre par `!AccesAuPointEteint` et s'arrête là quand la règle est éteinte. Le chemin d'avant est donc repris tel quel. Les 121 situations et les 5 graines retrouvent leur empreinte d'avant, et le test `Interrupteur_Matchs` le vérifie.

*Deux points mineurs, sans effet aujourd'hui :*
- **La clé du cache ne contient pas le porteur.** Elle est (équipe, numéro). Dans une photo il n'y a qu'un porteur, donc pas de bug. Mais un test qui appellerait ces méthodes avec deux porteurs sur la même photo lirait une valeur périmée. Il faut l'écrire en commentaire, ou mettre le porteur dans la clé.
- **Le désigné en place gagne les égalités aussi au cas (b)**, quand le porteur vient de changer : `avant?.NumeroDuDefenseur` est passé à `ChoixDeR115`. La lettre de la spécification le permet (« le défenseur déjà désigné »). L'effet est négligeable, puisqu'il faut une égalité exacte au pas près. `design-tactique` doit confirmer cette lecture en une ligne.

## (2) L'interrupteur : conforme à ma recommandation d'hier ?

**Oui.**
- **`SansAccesAuPointDeCadrage` est un interrupteur propre.**
  - Il est hors du fichier de réglages.
  - On peut le régler dans le moteur (`MoteurAgents`, l. 229 et 320), ou par la clé `acces_au_point_de_cadrage` des situations (l. 520).
  - Le jeu ne le change jamais, et le test `Interrupteur_Situations` vérifie qu'il est éteint par défaut.
- **`SansTacleNiDribble` n'est pas étendu.**
  - Le test `SansTacleNEteintPasR115` le prouve sur S62 : avec R115 allumée, A4 est désigné au pas 2 ; avec les deux interrupteurs, c'est A6.
  - Les variantes `s57-sans-compensation` et `s62-sans-compensation` éteignent R115 dans leur fichier, comme la spécification le demande. Leurs empreintes ne changent pas.

## (3) Vitesse nulle au premier pas d'un joueur déplacé par la situation (cas limite 12)

**Risque nul pour les vrais matchs, faible pour les tests.**
- **Pourquoi nul en match.** Le changement est dans `ImpositionsDeLaSituation.cs`, l. 174 à 180. Il ne touche que les joueurs portés par un fichier de situation. En match, la vitesse vient de la physique.
- **Ce qui s'améliore.** Avant, la photo du pas 1 de S62 donnait 7 m/s à un joueur qui n'avait pas encore bougé. La nouvelle valeur suit la définition (déplacement du pas d'avant divisé par 0,1 s) et ne change aucune empreinte d'avant.

*Deux pièges pour les futures situations :*
- **La fausse téléportation.** Si un déplacement commence (avec un pas de départ « du » au moins égal à 1) à un autre point que celui où le joueur se trouve, la formule `(x − j.X) / 0,1` crée une vitesse énorme. Par exemple 5 m d'écart donnent 50 m/s. R115, R83 et toutes les règles qui lisent la vitesse du porteur la prendraient au sérieux.
- **Deux déplacements bout à bout au même pas.** Si un déplacement finit au pas N et que le suivant commence au pas N, le second écrase la vitesse du premier avec zéro. Le résultat dépend de l'ordre de la liste.

*Ce que je propose :* un contrôle au chargement de la situation, par `tech-outils` ou dans `LectureDesSituations`. Si le point de départ d'un déplacement dont le pas « du » vaut au moins 1 n'est pas la position du joueur au pas d'avant, le chargement s'arrête sur un message clair. Ce n'est pas bloquant aujourd'hui : seules S62 et ses variantes ont un « du » qui se joue.

## (4) P(t) borné coordonnée par coordonnée, ou « s'arrête sur la ligne » ?

**Le code est correct : il suit le programme de référence.** La spécification désigne ce programme comme source des nombres, et il utilise `borner_terrain`, qui borne x et y séparément.
- **La différence.** Un porteur qui file en diagonale vers la touche continue, dans la prévision, le long de la ligne à sa vitesse en x. Il ne s'y arrête pas.
- **Aucune des deux lectures n'a de source** (point 107). L'écart n'apparaît que pour un porteur qui sort par le côté dans l'horizon de la prévision. Comme K tire vers le centre du but, l'effet sur qui est désigné est faible.

*À faire :*
- **`design-tactique` réécrit le cas limite 3** pour l'aligner sur le code, par exemple : « chaque coordonnée s'arrête à sa ligne ; le porteur prolongé glisse le long de la ligne ». Si l'on préfère l'arrêt complet, c'est une retouche de trois lignes, avec des empreintes nouvelles.
- **Un test manque pour fixer la lecture choisie.** `CasLimites2Et3` ne donne au porteur qu'une vitesse en x et ne distingue donc pas les deux lectures. Il faut un porteur en diagonale vers la touche.

## (5) Égalité de t sans tolérance, au pas près

**Acceptable.**
- **Les égalités entre candidats sont exactes.** On compare des k entiers, donc il n'y a pas de bruit de calcul. La symétrie est exacte aussi : changer x en −x se fait sans erreur d'arrondi, et le test 24 le vérifie à 1e-9 près.
- **Le seul risque est la frontière `duree <= t`.** Une durée qui vaut exactement k × 0,1 s peut, à 1e-16 près, donner k + 1 dans le moteur et k dans le programme, qui ajoute 1e-9. Il en va de même sur la borne du rayon : le programme écrit `rayon + 1e-9`, le moteur `<=` strict.
  - En match, cette coïncidence n'arrive pratiquement jamais.
  - Dans un test construit à la main avec des nombres ronds, elle peut arriver. Le test 20 passe parce que √64 donne 8 exactement.

*À faire :* retirer les 1e-9 du programme, ou écrire l'écart dans la spécification, pour que la prochaine scène à nombres ronds ne casse pas sans raison. Je n'ajoute pas de tolérance au moteur : ce serait une valeur inventée.

## (6) Le va-et-vient : défaut de logique ou porteur qui change de direction ?

**Mon avis : rien ne permet de trancher, et rien ne se corrige avant une mesure.** Pas d'hystérésis maintenant : ce serait une valeur sans source, contraire au principe « reproduire le vrai football ».

**L'argument de la spécification a deux failles, que j'ai trouvées en lisant le code.**
- **Le seuil du rang 1 n'a aucune marge.** Le rang 1 est un test tout ou rien (course ≤ rayon). Un désigné dont la course reste juste autour de son rayon bascule au moindre changement de la vitesse du porteur, et un léger virage de conduite suffit. La protection 2 de la spécification (« sauf si le porteur a changé de direction ») tient donc pour un changement minime, pas seulement pour un vrai changement de direction.
- **Le désigné ne court pas toujours vers K.** La protection 3 suppose qu'il le fait. C'est faux en `coupe_ligne` : il va sur la ligne de passe, à l'écart de K, comme le prévoient R102 et `CibleDeLOption`. C'est aussi faux en `pressing` quand il est couvert : il va sur le porteur. En suivant sa propre cible, il peut sortir du rang 1 sans que le porteur ait changé quoi que ce soit, et le cas (e) relu rend alors la place. C'est une incohérence entre le point du choix et la cible (point 109). Ce serait un défaut de logique, pas une conséquence normale.

**Les chiffres bruts ne prouvent rien.** 84 allers-retours dans un match, c'est peu en absolu, et le nombre de changements de désigné a lui aussi augmenté (447 relais du cas (e) relu). Il faut comparer par rapport aux changements de désigné, pas en valeur brute.

**La mesure qui départage.** Elle ne passe que par des compteurs hors journal : aucune empreinte ne change. Pour chaque aller-retour A → B → A, relever :
1. Le nombre de pas pendant lesquels B a gardé la place, et ce qui a déclenché chacun des deux changements : (e) relu ou (d).
2. L'option et le motif de la cible de B : `cadrage`, `coupe_ligne`, `pressing`, ou zone de danger (R98).
3. Au retour vers A, l'écart entre la course de B et son rayon, et le même écart pour A.
4. **Le test du porteur figé**, qui sépare les deux causes sans aucun seuil. Au pas du retour vers A, on recalcule le rang de B avec la vitesse du porteur relevée au pas où B a été désigné, sur les positions du moment.
   - Si B est encore hors du rang 1 avec cette vitesse figée, le porteur n'y est pour rien : c'est la course de B ou sa cible. C'est un défaut de logique.
   - Si B redevient de rang 1, c'est bien le changement de direction du porteur qui a tout causé. C'est normal.
5. Le taux d'allers-retours pour 100 changements de désigné, avant et après R115, sur les 5 graines.

**Comment lire le résultat :**
- **Les allers-retours viennent surtout du porteur figé avec B en `coupe_ligne` ou en `pressing`.** On corrige par une règle de cohérence, à écrire par `design-tactique` : lire le rang 1 du désigné sur sa propre cible, ou trancher le point 109. Pas d'hystérésis.
- **Ils viennent surtout d'un B tout près de son seuil, avec un porteur à peine dévié.** Le défaut est l'absence de marge au seuil. La réponse doit alors avoir une source sur le temps qu'un défenseur met à céder la sortie : c'est une question à poser à la Recherche, pas une valeur posée par nous.
- **Ils viennent surtout du porteur.** On ne corrige rien.

*Qui fait quoi :* les compteurs pour `tech-moteur-ia`, le lot de 5 graines pour `qualite-simulation`.

**Les tirs contrés** (30 → 12, soit de 22 % à 11 % des tirs sur la graine 42) sont un signal à lire par `design-tactique`, pas une question de code. Un indice technique : la part de tirs sans défenseur dans le triangle bouge à peine (90,3 → 89,1 %). La baisse vient donc plutôt de qui se trouve sur la ligne du tir au moment de la frappe. Un central sorti tôt au-devant du porteur (point 109) en serait l'explication la plus plausible. La mesure qui vérifie : à chaque tir, le désigné et la distance de chaque défenseur au segment tir-but, avant et après R115.

## (7) Les tests : suffisants, aucun affaibli ?

**Aucun test affaibli**, sur ceux que j'ai relus : `R80_S50_Cran3_Tacle`, `Anticipation_11_Preneur`, `S29_Loin`, `S31`.
- Leurs vérifications d'avant sont gardées en entier, jouées avec R115 éteinte. Ils décrivent R80, R104 et R106, donc c'est légitime.
- La nouvelle conduite avec R115 allumée est vérifiée à côté.

Les tests 16 à 24 suivent le programme et sa sortie, qui existe : `designation_cadrage-sortie.txt`. Le test 17 « arret-sans-regle » dit lui-même son écart avec la spécification.

**Les tests sont suffisants pour accepter, mais quatre manques sont à combler :**
1. **La conduite R115 allumée est mal couverte dans S29-loin et S31.** Un seul relevé de désignation est vérifié, alors que les trajectoires d'avant sont vérifiées pas à pas. Or R115 allumée est la règle par défaut. De plus, le nom de test `S29_Loin_PersonneNEstDesigne` est désormais faux pour Raphaël : B4 est désigné au pas 6.
2. **Pas de test d'un désigné en `coupe_ligne` ou en `pressing` sous R115.** C'est précisément le cas suspect du point 6.
3. **Pas de test du porteur en diagonale vers la touche** (point 4).
4. **Le test 23 est presque une tautologie.** Il réutilise le même cache et la même fonction que la décision. Il vérifie l'ordre des cas, pas la mesure elle-même. La mesure est tenue par les tests 16, 18, 20, 21 et 22 face au programme : c'est suffisant, mais il faut le savoir.

## Réserves, à confier par le CEO

1. **Mesure des allers-retours** (point 6), avant toute correction du va-et-vient : `tech-moteur-ia` pour les compteurs, `qualite-simulation` pour les 5 graines.
2. **Alignement de la spécification** par `design-tactique` :
   - le cas limite 3, coordonnée par coordonnée ;
   - le test 17 « arret-sans-regle » ;
   - l'empreinte de s50-ballon-bas citée au point 105 ;
   - la table de S62 ;
   - le désigné en place qui gagne aussi au cas (b) ;
   - les 1e-9 du programme.
3. **Les tests** de la section (7), points 1 à 3.
4. **La vitesse de calcul.** `tech-performance` mesure la durée de `./simu match --graine 42` avant et après. La demande (e) de la spécification n'a pas reçu de chiffre : le choix et le compteur du test 23 mesurent environ 10 candidats à chaque pas, avec un cache recréé à chaque pas.
5. **Le contrôle au chargement des situations** (point 3) : `tech-outils`.

## Mon avis de chef

Le code est propre, fidèle à R115 et réversible au caractère près. Les doutes portent sur la règle, pas sur le code. Le va-et-vient a deux causes possibles nées de la logique elle-même, que la spécification n'a pas vues : le seuil sans marge, et une cible qui n'est pas K. Il faut les mesurer avant de les corriger, et ne jamais les masquer par une marge inventée.

---
Fichiers relus : SortirSurLePorteur.cs, LeDefenseurDesigne.cs, DecisionDesJoueurs.cs (l. 300 à 360), ImpositionsDeLaSituation.cs (l. 120 à 195), TestsDeLAccesAuPointDeCadrage.cs, extraits de TestsDeLAnticipation.cs, TestsDeLaProtectionDeLAxe.cs, TestsDuDefenseurDesigne.cs, specs/moteur-de-match/01-etapes-1-2.md (l. 2182 à 2303), designation_cadrage.py (extraits), memoire/seances/2026-12-15-designation-cadrage/tech-moteur-ia.md et design-tactique.md.

Je n'ai pas utilisé la mémoire utilisateur. Je n'ai lancé aucun sous-agent, conformément au « MODE MISSION, seul ». Je n'ai écrit aucun fichier : ce texte est à copier dans /home/user/jeu-gestion-foot/memoire/seances/2026-12-15-designation-cadrage/chef-cto.md.
