# qualite-verificateur : vérification de 2.2c et 2.2d (2026-12-13, nuit)

Branche vérifiée : `etape-2-2-ballon` (contient 2.2c). Rapport rendu, mot pour mot :

VERDICT 2.2c (usure) : ACCEPTÉ avec réserves mineures.
VERDICT 2.2d (un défenseur au ballon, joueur surpris) : ACCEPTÉ avec réserves.
Je n'ai pas écrit de fichier dans qualite/rapports/ (consigne : rapport rendu dans ce message). La copie de travail /tmp/verif-2-2 est supprimée.

CE QUE J'AI LANCÉ (sur etape-2-2-ballon)
- `./simu verifier` : 1 030 sur 1 030 passent, comme annoncé.
- Graine 42 jouée deux fois : `af5d.9893.72f2` les deux fois, 42 736 pas, 5 523 événements. Conforme.
- Graine 18 : `10ed.38e1.5e97`, 44 498 pas. J'ai recalculé la plus longue possession depuis le journal : 77 pas (A11), très loin des 300 pas du critère « porteur bloqué ». Pas de blocage.
- s43-blocage-sans-usure : `c35e.ecc8.9c83` (graines 1 et 42). Conforme.
- s43 : à la graine 1, la valeur de la branche est `bae1.202c.d842`. Ce n'est pas `672b.70eb.092a`.
  - `672b…` est la valeur de la branche usure et la référence « avant » du test de non-régression. 2.2d la change légitimement : test mis à jour dans TestsDuBallonJoue.cs, ancien chiffre conservé comme référence.
  - L'annonce est donc exacte pour la référence « avant », et non pour la branche courante.
- Test de non-régression (k = 10, filtre éteint, rayon 1,0) : il existe, `NonRegression_Situations` et `NonRegression_Matchs`, dans tests/Match.Agents/TestsDesJoueursAuBallon.cs, lignes 234 à 266.
  - Il couvre 65 situations et les graines 1, 42, 43 et 2026, contre tests/references/empreintes-avant-joueurs-au-ballon.json.
  - Je l'ai relancé seul : 5 tests passent en 55 s, donc il tourne vraiment.
  - Le filtre s'éteint par `MoteurAgents.SansFiltreAvantLeReceveur`, sans toucher au fichier de réglages, comme la spec le demande.

CODE CONTRE SPEC
- R45 et R31 (usure) : conformes.
  - LePorteurDecide.cs : `PasDePossession` = pas + 1 − pas d'obtention.
  - L'usure vaut `usure × max(0, t − délai) × 0,1`, retirée de la note de la temporisation avant le bruit.
  - Elle compte depuis l'obtention : une conduite ne remet pas le compteur à zéro.
  - Pendant `controle.delai`, la décision n'a pas lieu, donc pas d'usure.
  - S40 inchangée (test dédié).
- R57 (CourseAuBallon.cs, `LesAdversairesEnvoyes`, vers les lignes 441 à 530) : conforme.
  - Candidats : adversaires de champ qui décident, réaction écoulée, avec un point d'accès.
  - Filtre strict sur l'abscisse sur la trajectoire (`FiltrePasse`), et non sur le u du repère d'équipe.
  - Pas de filtre si le visé n'a pas de point ou est encore dans sa réaction.
  - Classement : pas absolu, puis celui qui court déjà, puis la distance, puis le numéro, comme la spec.
  - k pris dans `chasse.k_interception`, refusé hors de 1 à 10 ou non entier.
  - Les non-retenus reprennent leur cible, et leur choix de course est vidé (`OublierLesChoixDeCourse`).
- R58 (LeBallonJoue.cs, `RayonDeContact`, lignes 708 à 718) : conforme.
  - Jamais surpris : le visé (ReferenceEquals), le passeur, le gardien (branche `_gardienPortee` à part), et le tir.
  - Réaction : `reaction_max × (1 − anticipation/100) − temps écoulé`, le pas de la frappe comptant pour le premier. À 50 d'anticipation, le joueur est surpris 3 pas. À 100, jamais.
  - Rayon surpris refusé hors de 0 à `controle.rayon`.

TESTS EXISTANTS MODIFIÉS : aucun affaibli.
- J'ai comparé les lignes retirées de tests/ entre main, usure et ballon.
- Les retraits sont uniquement des comptes de réglages (192 → 194 → 196, 68 → 70 lus par la Physique), le nombre de situations (63 → 65), des listes de situations et des empreintes.
- Aucun test ni aucune assertion n'a été supprimé.
- Les empreintes qui changent à 2.2d sont s24, s26, s27, s27-engagement, s14-courte, s14-longue et s43, plus les quatre matchs de référence (empreintes-agents.json).
- Elles sont attendues, car R58 change le contact au premier pas.

ÉCARTS
1. `temporisation.delai_usure` (ReglagesDuPorteur.cs:172 avec `EnPas`, :190-194) : minimum 0 et aucun maximum, alors que la spec donne une plage de 28 à 100.
   - `temporisation.usure` (:~165) : aucun plafond à 0,05.
   - Un délai de 10 ferait changer S40 sans erreur.
   - La spec écrit « plage » sans dire « refusé ». C'est un trou de spec, pas une faute de code. Les deux options (refuser, ou laisser) sont à VALIDER PAR RAPHAËL.
2. La spec parle de « 56 situations » dans le test 1 de R57. Le test en compte 65. C'est le texte de la spec qui est périmé.

RÉSERVES
- Je n'ai pas relancé le lot (1 h 45), conformément à la consigne. Je reprends les chiffres du rapport sans les avoir vus :
  - 13 verts sur 14 après 2.2c, puis 11 sur 14 après 2.2d ;
  - SOU-C4a à +30,05 en rouge, NSO-C2 en rouge ;
  - passes touchées en 0,4 s : 42,2 % → 9,9 % (repère de la spec : 3,12 %) ;
  - tirs 103 → 111 par match.
  Le rapport reconnaît ces rouges et les renvoie à 1 000 matchs : les chiffres ne sont pas des cibles, mais deux indicateurs en rouge sont à regarder avant d'accepter 2.2d pour de bon.
- Le principe « chaque règle reproduit un comportement réel, avec sa source » : la spec dit elle-même qu'aucune source chiffrée n'appuie k = 1 (« un joueur attaque le ballon »). Et 0,4 m est « un raisonnement, pas une source ». Je n'ai pas relu recherche/tactique/02-comportements-defensifs.md pour vérifier que la fiche couvre ces deux points : à confirmer par la Recherche.
- Le rapport 2.2d signale lui-même que le compteur 2 est rattaché à la dernière passe au sol reçue, alors que la spec dit « dernière coupe ratée ». Écart de définition assumé, à valider par Raphaël.
- Non couvert par un test : la lobée qui retombe et roule (`NoterLInterception`), aveu du rapport.
- Je n'ai pas vérifié que `_frappe` est bien renouvelé après une déviation. Il est affecté en LeBallonJoue.cs:559 et remis à nul en :849.
- Hors périmètre, signalé par le rapport : le presseur collé de R76 et le tir contré de R55 (même défaut probable que R58).

COMMENT RAPHAËL PEUT VÉRIFIER : taper `./simu verifier` depuis jeu/ (attendu : « TOUS LES TESTS PASSENT (1030 sur 1030) »), puis `./simu match --graine 42` deux fois (attendu : `af5d.9893.72f2` les deux fois).
