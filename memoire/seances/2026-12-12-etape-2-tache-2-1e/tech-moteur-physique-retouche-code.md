# tech-moteur-physique : retouche du code de 2.1e (2026-12-12, lancé sur Opus)

Vérifié par le CEO sur la branche `etape-2-1e` : 987 sur 987 ; graine 42 `2de9.f32a.3305` deux fois ; factice inchangé ; course_sol.py sans écart. Commité sur la branche.
**Constat du CEO : le match bloqué de la graine 18 vient de 2.1e.** Sur main : 40 588 pas, 6 672 événements, `762e.c7fb.1920`. Sur la branche : 36 564 pas, 2 819 événements, `df33.c1a3.7cda`.

Rapport rendu (points principaux) :
- Filet : 0 déclenchement sur 1 300 matchs. Match 42 : 29 buts (limite 30), 88 tirs, 737 interceptions. 987 tests.
- Code : `LaEnAttaque`, `NAttente`, `EstUnPointDAcces`, `ChoixDeCourseAuSol` (troisième cas), filet rejouant la course choisie avec `DebutDuSegmentAuPoint` ; ballon en l'air : n_attente jusqu'au pas N. Compteurs dans `PhysiqueDuPas.Compteurs`, exposés par `MoteurAgents.CompteursDeCourse`, affichés par `lot` (fichier `compteurs-course-au-ballon.txt`). Hors de sa ligne : `CommandeLot.cs` et son test.
- Lot (1 300 matchs) : tirs 61,65 (main) / 99,24 (1re version) / 95,48 (retouche) ; passes réussies 44,96 / 40,80 / 39,90 % ; verts 12 / 13 / 12 sur 14 (rouges SOU-C4a −14,00, SOU-C5b −0,17) ; durée 10 min 12 s / 22 min 56 s / 38 min 45 s. Graines 1 à 20 sur la branche : 27,2 buts par match, 670,7 interceptions.
- Compteurs par match : au sol `reception` attend 544,88 / attaque 205,21 ; `interception` 416,50 / 6 300,16 ; `ballon_libre` 0,21 / 52,85 ; en l'air `reception` 94,67 / 228,76 ; `interception` 54,09 / 154,11. Troisième cas : 131,99 « attend » par match. 9 défenseurs prennent un point sur la même passe (« tout adversaire qui a un point d'accès y court »).
- Bascules : 12, chacune fait échouer au moins un test.
- COMMENT VÉRIFIER : match 42, 01:19 à 01:21, le carré 11 attend (3,4 → 0,2 m/s), contrôle réussi ; 02:10 à 02:11, le rond 9 attaque (4,7 → 6,2 m/s). Graines 1 `9294.b381.89c1`, 43 `ea25.176e.3e72`, 2026 `796d.ea51.90f8` ; S24 `a31c.8a19.e3a0`, S26 `552b.2a87.d854`, s14-courte `9f8e.f9af.e9c8`, s14-longue `1d16.9f10.8c5f` ; réglages `2cef.cd47.993b`.
- À VALIDER : buts encore ~2× main ; troisième cas lourd (132 par match) ; défenseurs qui coupent attaquent presque toujours.
- CE QUI RESTE : durée du lot (38 min 45 s) pour `tech-performance` ; buts et interceptions de main sur le lot jamais mesurés ; `diagnostic_passes_sol.py` à adapter ; cas 7 prouvé fonction par fonction ; graine 18 : le rond bleu 4 temporise du pas 6774 à la fin de la première période (19 minutes), un carré jaune 10 reste à 3,7 m en `coupe_ligne` et personne ne presse ; graines 8 et 10 ont aussi peu d'événements.
