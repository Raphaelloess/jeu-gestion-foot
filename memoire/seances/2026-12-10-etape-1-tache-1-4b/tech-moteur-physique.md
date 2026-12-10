FAIT : `TIRER` (R54 à R56, contre pas à pas, `sans_suite`), `ARRETER` (R69), prise du gardien (R70), part physique de R71 et R72. Tests R60 et R62 ajoutés. Les deux refus « 1.4b » retirés.

PAS FAIT : relance du gardien, placement R68, point visé R42, S18 : décisions, tâche 1.4c. Point visé et place du gardien : écrits à la main.

TESTS : 711 sur 711 (633 au départ). Trois cas « pas encore construit » remplacés ; réglages lus 48 → 60, situations 27 → 36. Graine 42 `2bc9.97be.63b1`, lot 6 sur 6, les 27 empreintes inchangées.

EMPREINTES (graine 1) : s16 `006a.8b5d.a54e`, s17 `88ce.1c64.4e2f`, s25 `8c63.53fa.07af`, s27 `5d26.b332.0cb8`, s28 `32e0.768b.b944`, s42 `f7d0.8fc8.bf8f`, s42-arret `7700.3818.f009`, s42-non-cadre `089c.d677.6921`, s42-pression `567d.3539.74c0`.

MESURÉ CONTRE ANNONCÉ : S42, quatre `franchit` identiques à l'annonce. S16, 200 graines : 77 arrêts, 54 buts, 69 non cadrés ; calculé (`specs/moteur-de-match/calculs/tir.py`) : 72 [52-93], 68 [48-88], 59 [40-79]. Sur 25 000 graines, non cadré 30,7 % contre 29,7 % : cela vient des deux premiers tirages de chaque graine (moyennes −0,014 et +0,015, 2,2 écarts types), hors module (Noyau). Spécification : deux arrondis au millimètre (portée 2,6245 ; hauteur 2,4484), issues inchangées.

TIRAGES (flux `physique`) : TIRER, z1 puis z2 ; contre, un U d'égalité seulement si deux équipes au même point, puis le U du rebond ; ARRETER et prise, aucun.

HORS MODULE : `jeu/donnees/situations/` (9 fichiers), `jeu/tests/` (1 nouveau, 5 modifiés), `jeu/LISEZMOI.md`, `specs/moteur-de-match/calculs/tir.py`. Commentaire périmé, non touché : `MoteurAgents.cs` ligne 22.

À VALIDER PAR RAPHAËL : pendant un tir, personne ne court au ballon ; le gardien ne reprend pas sa passe avant `controle.delai_passeur` ; le rebond d'un contre est tiré même « sans erreur ».

PAS ESSAYÉ : Mac, Safari ; pages vues dans Chrome sans fenêtre seulement ; tir en course, tir de B, seconde période.

VÉRIFIER : `./simu situation s42-arret --graine 1` ; voir `Empreinte : 7700.3818.f009`, `tir → cadre`, `arret → capte`.
