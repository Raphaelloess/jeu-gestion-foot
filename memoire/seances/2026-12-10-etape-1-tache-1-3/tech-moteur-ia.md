FAIT : module `Match.Agents.Decision` créé : possession, phase, zones, photos interpolées, R23 à R29, lignes dans l'en-tête. `./simu verifier` : 542 sur 542 (38 nouveaux, 5 anciens mis à jour). Graine 42, lot (6 sur 6), `immobile`, S01 à S03 inchangés.

FICHIERS : `jeu/src/Match.Agents.Decision/` (5 fichiers), `jeu/tests/Match.Agents.Decision/` (2), 15 situations, 13 tactiques variantes, `jeu/LISEZMOI.md`. Hors module : `MoteurAgents.cs` (branchement, en-tête, ligne `phase`), `ImpositionsDeLaSituation.cs` (déplacements datés, « posté »), `MiseEnPlace.cs` (joueur sur sa photo), `Simu.slnx`, deux `.csproj`, cinq fichiers de tests (comptes, listes). `PhysiqueDuPas.cs` intact.

COMMENT VÉRIFIER : `./simu situation <nom> --graine 1` ; chaque empreinte obtenue deux fois.
- S36 `6cf4.084a.24b7` : « Ligne défensive Équipe A : n° 2, 3, 4, 5 ; meneur : n° 2 », calque orange.
- s04 `7850.083e.73e6` : A7 (37 ; 7), (52,75 ; 7), (52,75 ; 13,8), conforme.
- s05-hauteur-1/5 `a00d.e7dc.6c43`, `42ed.ba76.7565` : 20 m. s05-ligne-1/5 `a33b.be65.d670`, `f3e0.aa20.2f34` : 12 m.
- s06-compacite-1/5 `e6ff.61b7.07cb`, `5388.fb7c.92e7` : 36,40 et 19,59 m (annoncé 19,6).
- s07-largeur-1/5 `6079.8b35.86ea`, `8c9a.4b1c.1227` : 44,8 et 67,2 m.
- s09-rayon-1/5 `a508.bcb7.8fe5`, `ea3f.2edf.d136` : immobile ; (65 ; 8) au pas 24.
- s10-rigueur-1/5 `7657.04e3.dd22`, `4318.3693.f874` : posé aux pas 47 et 30, conforme.
- s08 `10f8.46b9.6f56` : fin à 59,5, conforme.
Playwright : S04, S10, S36 sans erreur ; capture `/tmp/capture-1-3.png`.

ÉCARTS :
- S08 : attaquants à 74,19 m, annoncé 70,51 (+3,68 : 7,875 compté pour 13,125). Ils dépassent la ligne adverse de 0,30 m au plus, sept pas.
- S36 : centraux à 29,88, latéraux à 32,88 ; l'alignement (R77) est de l'étape 2.
- S32 : non écrite (étape 2). Poursuite testée avec ses hypothèses : conforme (pas 28, 1,361 m ; pas 39). Avec l'ordre du plan (déplacement avant décision) : pas 27 et 35.
- Journal : 29,875 s'écrit 29,87 (arrondi).

À VALIDER PAR RAPHAËL : moins de deux adversaires, pas de limite de hors-jeu (S09 l'exige) ; lignes d'en-tête limitées aux joueurs présents ; ligne `phase` au pas 1 d'une situation ; variantes en fichiers de tactique entiers.

CE QUI RESTE : gardien immobile, porteur libre refusé, course au ballon, ballon mort (1.4a à 1.4c). Non essayé : Mac, Safari, lecture animée, autres pages à l'œil, vingt graines.
