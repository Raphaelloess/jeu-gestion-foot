# tech-moteur-physique : tâche 1.4a, le ballon joué (2026-12-10)

Mission : `memoire/missions/2026-12-10-etape-1-tache-1-4a.md`. Rapport tenu au fil de l'eau : un paragraphe par morceau vert.

## Annonces, avant de toucher (leçon 1.2a)

Ma ligne du plan ne nomme que `Match.Agents.Physique`. Je touche aussi, et je le dis ici avant de le faire :

1. `jeu/src/Match.Agents.Etat/ListeDActions.cs` : l'option « sans freinage » du déplacement (annoncée par le CEO dans la fiche).
2. `jeu/src/Match.Agents.Etat/EtatDuMatch.cs` : un drapeau du ballon, « porté par la situation ». Raison : dans S04 le ballon est libre, à l'arrêt, et glissé par le fichier ; sans ce drapeau, R57 enverrait un joueur le chercher et l'empreinte de S04 bougerait.
3. `jeu/src/Match.Agents/ImpositionsDeLaSituation.cs` : il pose ce drapeau (une ligne) quand la situation déplace le ballon.
4. `jeu/src/Match.Agents/MoteurAgents.cs` : seulement si la boucle doit passer une information à la Physique ; dit plus bas si c'est fait.
5. `jeu/donnees/situations/` : les situations de la tâche (fichiers nouveaux), `jeu/tests/` et `jeu/LISEZMOI.md`.
6. Les tests existants qui affirmaient « pas encore construit (tâche 1.4a) » ou « douze réglages lus, 159 non lus » : ils décrivent l'état d'avant la tâche, ils changent forcément ; liste exacte en fin de rapport.

## Choix de construction, à relire par le CTO

- R57 (qui court vers le ballon, et où) et R58 (qui tente le contrôle) sont dans la Physique, comme le dit la ligne 1.4a, alors que R87 fait écrire les motifs `reception`, `interception`, `ballon_libre`, `remise` par la Décision. La Physique remplace donc le déplacement d'un joueur qui décide (motif non vide, autre que `impose`) quand R57 ou R66 le désignent. Un joueur figé (motif vide) ou au mouvement imposé ne court pas au ballon et ne tente pas de contrôle.

## Morceau 1 (vert à la main, tests à suivre) : le code et les six situations

Écrit : `Deplacement.SansFreinage` (faux par défaut ; la vitesse voulue devient le plus petit du plafond et de distance / 0,1 s) ; `BallonSurLeTerrain.PorteParLaSituation` ; dans `Match.Agents.Physique`, `LeBallonJoue.cs` (pas complet, gestes, contacts), `CourseAuBallon.cs` (R57), `BallonMort.cs` (R62 à R67, R4, `CommencerLaPeriode`). Situations écrites : `s03-b`, `s22`, `s23`, `s24`, `s25-passe`, `s26`. Les 21 situations d'avant rendent la même empreinte (rejouées une à une).

Constat sur R57 : recalculé à chaque pas avec sa formule « départ arrêté », le point d'accès de B6 dans S22 disparaît au troisième pas (marge de 0,01 s) et il renonce. Le joueur garde donc son point d'accès tant que la trajectoire ne change pas. Avec cela B6 coupe la passe à u = 61,26 (annoncé : « vers 61,3 »).

## Morceau 2 (vert) : tests, 599 sur 599

`./simu verifier` : « TOUS LES TESTS PASSENT (599 sur 599) ». Fichier nouveau : `jeu/tests/Match.Agents/TestsDuBallonJoue.cs` (58 cas). Les 21 anciennes empreintes inchangées.

Tests d'avant modifiés, parce qu'ils décrivaient l'état d'avant la tâche :
- `TestsDeLaPhysiqueMinimale.cs` : réglages lus 12 → 48, non lus 159 → 123 ; les deux tests « sortie refusée (1.4a) » et « ballon mort refusé (1.4a) » retirés, remplacés par ceux de R63 et R67 du fichier nouveau.
- `TestsDuMoteurAgents.cs` : 159 → 123 ; le cas « CONTROLER pas encore construit » retiré (il l'est) ; l'aide `ImmobileAvec` donne le ballon à B11 figé, sinon le joueur libre du test irait chercher le ballon libre du centre (R57) ; le test « joueur libre sans possession » remet le ballon libre.
- `TestsDesImpositions.cs` : même aide. `TestsDeNettoyer.cs`, `TestsDesSituations.cs` : la liste des situations a six noms de plus.

Mesures contre annonces :
- S03 (b) : contrôle de A10 au pas 20, ballon en u = 59 ; chance annoncée 0,83, mesuré 166 sur 200 graines (19 sur 20).
- S22 : B6 coupe à u = 61,26 au pas 9 (annoncé « vers 61,3 ») ; chance 0,70, mesuré 136 sur 200 (17 sur 20).
- S23 : contact au pas 4 ; raté annoncé 37 %, mesuré 78 sur 200 (39 %) ; sur les graines 1 à 20 : 3 ratés (annoncé « environ 7 »), écart dû au petit nombre.
- S24 : sortie en (50 ; 34) au pas 7 ; remise au pas 71, soit 6,4 s (annoncé « 7 s environ », plus que 5 s). ÉCART : la passe de B6 vers B7 après la remise n'existe pas, c'est R50, décision du porteur, tâche 1.4c. L'étiquette `remise` de la passe est testée avec une Décision d'essai.
- S25 variante : sortie de but au pas 4, six mètres en (99,5 ; 0), remis par B1 au pas 54. ÉCART : pas de passe vers B4 ensuite (R50, 1.4c). La forme principale de S25 (tir) est de la tâche 1.4b.
- S26 : hors-jeu au contact, coup franc en (80 ; 0) remis par B4. ÉCART : pas de passe vers B1 ensuite (1.4c).

## Morceau 3 (vert) : pages, LISEZMOI, vérification finale

- `./simu verifier` : 599 sur 599. Graine 42 : `2bc9.97be.63b1`. Lot 1000 factice : 6 verts sur 6, ESSAI-1 à 993.66. `immobile`, S01 à S03, S36 et les quatorze autres du placement : empreintes inchangées. Les six situations de la tâche jouées deux fois : `s03-b` `ab54.f011.469a`, `s22` `8fd5.a762.0271`, `s23` `520a.9f22.d6ce`, `s24` `8694.a771.0403`, `s25-passe` `bcd8.2093.0ea0`, `s26` `4390.7d5f.83ce`.
- Pages de S22 et S24 ouvertes avec Playwright : aucune erreur ; liste des événements lisible ; sur S24 au pas 71, « Ballon : état tenu, porteur Équipe B n° 6 », « Motif : remise ». Capture : `/tmp/capture-1-4a.png`.
- `jeu/LISEZMOI.md` à jour (section « le ballon joué », compte des tests, des situations, des réglages lus). `./simu nettoyer` fait.
- `MoteurAgents.cs` n'a PAS été touché (annonce 4 sans objet).

## « Sans freinage », pour le plan (reprise 1 du CTO)

`Deplacement(CibleX, CibleY, Allure, Motif, SansFreinage = false)` dans `Match.Agents.Etat/ListeDActions.cs`. Vrai : la vitesse voulue est le plus petit de (allure × vitesse maximale) et de (distance / 0,1 s) ; elle est « d'arrivée » dans le second cas ; le reste de R8 s'applique. Seule la course au ballon (R57) l'écrit aujourd'hui, depuis la Physique. Test `R8_CourseSansFreinage` : au pas 50, 29,70 m contre 28,85 avec freinage ; au pas 51 le joueur a dépassé sa cible de 34 cm (il ne peut perdre que 0,6 m/s par pas). Sur une cible fixe il oscille : cette option n'est faite que pour rejoindre un ballon.

## Ce qui reste, ce qui n'a pas été essayé, à valider

Reste (hors de ce que la Physique seule peut faire) :
1. La passe après une remise (R50), la relance du gardien, toute suite d'actions : tâche 1.4c. S24, S25, S26 s'arrêtent donc à `remise_en_jeu`.
2. La seconde période dans la boucle : `PhysiqueDuPas.CommencerLaPeriode` existe et est testée seule (sens, engagement, coup d'envoi), mais la boucle ne l'appelle pas : il faut d'abord poser les joueurs sur leurs cibles de coup d'envoi (Décision, 1.4c), et la Décision garde aujourd'hui un sens fixe par équipe.
3. La « fin d'une situation fermée comme une période » (Conventions communes) n'est PAS appliquée : elle ajouterait `ballon_mort` et `fin_de_periode` à la fin de chaque situation et changerait les 21 empreintes qui ne doivent pas bouger. La fin de période par R4 (jeu effectif atteint) est faite et testée. À décider par le CTO.
4. La phase `phase_arretee` (R18) n'est pas écrite pendant un ballon mort : la ligne `phase` vient de la Décision, qui ne connaît pas l'état mort. Pour `tech-moteur-ia`.
5. La prise du ballon par le gardien (R70), le tir : 1.4b. D'ici là un ballon qui roule vers un gardien le traverse, et une passe dans le cadre est un but.
6. S25 forme principale (tir), S28 (gardien), S11 (choix du porteur), S35 (étape 2) : hors de cette tâche.

Pas essayé : R60 « le passeur retouche lui-même son ballon » ; R62 « les signalements tombent quand un autre joueur touche » (le code le fait, aucun test ne le montre) ; un coup franc sur faute (étape 2) ; un ballon lobé qui sort en l'air vers un joueur qui court ; le Mac.

À VALIDER PAR RAPHAËL (ou par la Conception) :
- R57 : le joueur garde son point d'accès tant que la trajectoire ne change pas (sinon il renonce en route).
- R58 : les deux délais comptent « pas du contact + délai » inclus (le passeur peut retoucher au sixième pas).
- R62 : au contact d'un joueur signalé, aucune tentative de contrôle, aucun tirage ; ordre des lignes `hors_jeu`, `ballon_mort`, `passe`.
- R1, opération 6 : contacts calculés avec les joueurs à leur place d'après l'opération 4 (texte de la spécification), alors que le plan dit « tous deux en mouvement pendant le pas ».
- R66 : un adversaire repoussé qui n'avait aucune allure marche à `remise.allure`.
- R63 : sans dernier joueur connu (ballon lancé par une situation), la touche n'est à personne.
- Un contrôle raté pose le ballon dans une direction tirée dans le repère du terrain.
