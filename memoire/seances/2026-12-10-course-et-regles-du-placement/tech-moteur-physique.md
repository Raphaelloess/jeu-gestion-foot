# tech-moteur-physique : application de la nouvelle course (2026-12-10)

**Note du CEO.** L'agent a été coupé par la limite d'usage du compte avant de rendre son rapport : aucun texte de lui n'a été reçu, il n'y a donc rien à recopier mot pour mot. Le CEO a constaté son travail lui-même, à la reprise (20 h 52, heure de Paris) :

- Fichiers modifiés : `donnees/reglages/agents.json` (186 valeurs, trois ajouts de la demande 18), `Match.Agents.Etat/ControleDesActions.cs` et `ListeDActions.cs`, `Match.Agents.Physique/PhysiqueDuPas.cs`, `Match.Agents/ImpositionsDeLaSituation.cs`, `MoteurAgents.cs`, `NomsDesReglages.cs`, `Visionneuse/FabriqueDePage.cs`, `modele/page.html`, `modele/visionneuse.js`, et cinq fichiers de tests.
- `./simu verifier` : 504 sur 504.
- Inchangés : graine 42 `2bc9.97be.63b1`, graine 7 `9cfa.9147.c61c`, lot 6 verts sur 6, `immobile` `c437.e914.5f26`, S02 `2150.96ce.a1a0`, S03 `e3fe.73ad.16b5`.
- Nouveaux : S01 `3c74.2552.d38d`, `s01-vitesse-90` `db38.5ca2.5910`, `s01-cible-dehors` `1b13.40f1.d240`.
- Journal de S01 lu par programme : 7 m/s au pas 18 après 7,30 m ; 6,5 m/s au pas 46 ; posé sur la cible (15,00 m) au pas 55 ; vitesse nulle au pas 56 ; aucune vitesse négative, aucun dépassement. Conforme aux valeurs de `specs/moteur-de-match/calculs/course.py`.
- Page : la ligne de présentation se déduit du journal (S01 « Équipe A : 1 joueur … Équipe B : aucun joueur », sans ballon ; graine 42 inchangée), aucune erreur de page.
- `jeu/LISEZMOI.md` : mis à jour par le CEO (l'agent ne l'avait pas fait).
