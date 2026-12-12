# qualite-verificateur : vérification de 2.2b (2026-12-12)

VERDICT : accepté avec réserves

ÉCARTS :
- jeu/donnees/situations/s36.json (champ description) : elle écrit « alignement pour le 3, le 4 et le 5 ». Le journal de `./simu situation s36 --graine 1` donne « placement » pour le 5. Le 2 et le 5 sont latéraux, déjà à u = 32,875, et R77 ne les déplace pas. Le rapport dit pourtant avoir récrit cette description. Elle est fausse avec le code actuel et avec le rapport. À corriger : le 5 porte « placement ».
- Aucun autre écart entre le code et le texte. Fichiers lus : LaLigneLeMarquageLaCouverture.cs et, pour l'ordre, DecisionDesJoueurs.cs:387-473.
  - R77 (LaLigne…:64-68, DecisionDesJoueurs:391-394) : u du meneur pris après R23 et R24, membres alignés, meneur inchangé. Conforme.
  - R78 (LaLigne…:81-106) : X est l'adversaire de champ, hors porteur, le plus proche de T après R77. Le plus petit numéro l'emporte à égalité. Le rayon, le point M et k sont conformes. Au cran 1 (k = 0), pas de marquage. Un membre de la ligne ne change que v. Le défenseur désigné est exclu. Conforme.
  - R79 (:120-144) : T0 est la cible du désigné après R77, sans R78. Le partenaire est le plus proche de T0 mesuré depuis sa cible après R78, à égalité le plus petit numéro. Un membre de la ligne ne change que v. Conforme.
  - R29 : R21, R23, R24, R77, R78, R79, puis R75 en dernier, puis le terrain. Le motif est celui de la dernière correction qui a déplacé la cible (DecisionDesJoueurs:444-449 et LaLigne…:143). Conforme.
  - Ballon mort : R79 est sautée (DecisionDesJoueurs:457), R77 et R78 s'appliquent. Conforme.

Nombres s36, s37, s38 (journal relu avec un script) :
- s36 : numéros 2 à 5 en x = −19,63, soit u = 32,87. Empreinte 3dbb.9be5.cce1. Motifs : 2 et 5 « placement », 3 et 4 « alignement ». Conforme au rapport et à la spécification (32,875).
- s37-serrage-1 : A7 reste en (−12,5 ; 0), soit (40 ; 0), motif « placement ». Conforme.
- s37-serrage-5 : A7 en (−15,49 ; −2,27), soit (37,01 ; 2,27), au pas 16, motif « marquage ». Conforme.
- s38 : A7 en (−9,5 ; 0), soit (43 ; 0), au pas 14, motif « cadrage ». A8 en (−12,5 ; 5), soit (40 ; −5), au pas 18, motif « couverture ». Conforme.
- La commande `./simu situation` n'affiche pas ces positions. Elles se lisent dans le journal ou la page. Les lignes « COMMENT VÉRIFIER » du rapport (par exemple « x = −19,63 ») ne sont donc pas visibles dans la sortie texte seule.

Tests recalés (git show 3a717d9, huit fichiers de tests existants) : aucun affaibli.
- Les tolérances ne bougent pas. Les InRange ne sont pas touchés. EgalAUnCentimetre garde sa précision (2800 → 2500, 3640 → 3250, 1960 → 1750, valeurs de la spécification).
- Aucune assertion n'est retirée. Les seules suppressions sont des valeurs remplacées : empreintes, pas 81 → 78, 103 → 100. Les assertions du rapport sont toutes présentes dans le diff.
- Remplacement dans TestsDeNettoyer, TestsDesSituations et TestsDuMoteurAgents (« marquage » → « elimine » : le cas « motif non accepté » reste testé).
- Dans R88_LuEtNonLu (TestsDuPlacement), `serrage_marquage` est remplacé par `agressivite_duel` comme réglage non lu. C'est obligatoire, puisque `serrage_marquage` est désormais lu. Le test garde son sens.
- `SansMarquage` (TestsDuBallonJoue) met le marquage au cran 1 dans les tests R58 et R66. Cela change le scénario, pas l'assertion. Cela masque le marquage sur ces cas. Le comportement « marquage + égalité » n'y est plus couvert, mais les nouveaux tests s'en chargent.

POINTS À VALIDER :
1. Motif du 5 dans S36 : ce n'est pas le rapport qui contredit la spécification, c'est la consigne du CTO. R29 et sa précision (« un membre aligné et rien d'autre porte alignement ») donnent « placement » au 5. L'auteur a raison. Il reste à corriger s36.json (voir ÉCARTS) et la consigne.
2. Mise en place, seule R77 joue : choix. La spécification ne parle que du ballon mort, et les adversaires ne sont pas encore posés.
3. Tireur d'une remise marquable : choix, cohérent avec « autre que le porteur ». À noter : la spécification (R78) ne tranche pas.
4. Partenaire de la couverture, y compris un joueur qui court vers le ballon : c'est la lettre de la précision de R79 (« un joueur de champ qui décide »). Choix, mais il peut laisser personne couvrir. À signaler à `design-tactique`.
5. X plus près de son but que 2 m, M devient le centre du but : choix, la spécification est muette. Cohérent avec le cadrage.

RÉSERVES :
- La description de s36.json est à corriger avant de clore la tâche.
- Le rapport dit que T12 est inexact pour S04, S28 et S24. C'est à reporter dans la spécification par `design-technique`.
- SOU-C4a est à transmettre à `design-equilibrage`.
- Je n'ai pas écrit de fichier dans qualite/rapports/, parce que la consigne demandait ce format de réponse directe.
- `./simu nettoyer` est fait.

---
Suite donnée par le CEO : description de s36.json corrigée (le 5 porte « placement »), 977 sur 977, empreinte de s36 inchangée.
