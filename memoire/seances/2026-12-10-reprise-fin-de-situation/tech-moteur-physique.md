# tech-moteur-physique : reprise « fin de situation »

**FAIT.** Au dernier pas, la situation se ferme comme une période : `sans_suite`, fin de conduite, `ballon_mort`, `fin_de_periode`. `Departager` corrigé (tirage après la boucle, si le contact a lieu) : sur 624 lancements témoins, zéro égalité, donc aucune issue changée.

**TESTS.** `./simu verifier` : 633 sur 633. Fermeture retirée à l'essai : 88 échecs. Graine 42 `2bc9.97be.63b1`, lot 6 verts sur 6.

**PREUVE.** `/tmp/outils/comparer.py` (provisoire), 27 sur 27 : lignes d'avant identiques ; s'ajoutent, au dernier pas, `ballon_mort` et `fin_de_periode` ; dernière trame : joueurs identiques, ballon `mort`.

| Situation | Ancienne | Nouvelle |
|---|---|---|
| immobile | c437.e914.5f26 | b30e.835c.11d7 |
| s01 | 3c74.2552.d38d | 9f24.376f.ae93 |
| s01-cible-dehors | 1b13.40f1.d240 | 6d3c.c992.8086 |
| s01-vitesse-90 | db38.5ca2.5910 | 179a.f6da.2db1 |
| s02 | 2150.96ce.a1a0 | 4c65.01ef.26c8 |
| s03 | e3fe.73ad.16b5 | 54f7.60e6.29ef |
| s03-b | ab54.f011.469a | c82d.7b84.56de |
| s04 | 7850.083e.73e6 | b586.0518.d221 |
| s05-hauteur-1 | a00d.e7dc.6c43 | b1e1.8e88.7b44 |
| s05-hauteur-5 | 42ed.ba76.7565 | 0eb4.2822.ecf0 |
| s05-ligne-1 | a33b.be65.d670 | 0f98.819c.46ad |
| s05-ligne-5 | f3e0.aa20.2f34 | 968b.c896.f537 |
| s06-compacite-1 | e6ff.61b7.07cb | 12de.3b71.bce4 |
| s06-compacite-5 | 5388.fb7c.92e7 | 9dbc.49d6.e21e |
| s07-largeur-1 | 6079.8b35.86ea | 3c11.23f8.ef76 |
| s07-largeur-5 | 8c9a.4b1c.1227 | b33d.9688.0efc |
| s08 | 10f8.46b9.6f56 | eb65.2a1a.8c63 |
| s09-rayon-1 | a508.bcb7.8fe5 | 3a04.9c00.4e18 |
| s09-rayon-5 | ea3f.2edf.d136 | f7dc.649d.482c |
| s10-rigueur-1 | 7657.04e3.dd22 | 874d.6bef.431f |
| s10-rigueur-5 | 4318.3693.f874 | b070.8a46.8d99 |
| s22 | 8fd5.a762.0271 | 4565.bc48.7016 |
| s23 | 520a.9f22.d6ce | 4a5e.d691.c34e |
| s24 | 8694.a771.0403 | b899.15a7.4c01 |
| s25-passe | bcd8.2093.0ea0 | b310.44bf.f2a3 |
| s26 | 4390.7d5f.83ce | acfa.7a34.91eb |
| s36 | 6cf4.084a.24b7 | ad57.f1b4.14d0 |

**FICHIERS.** `BallonMort.cs`, `LeBallonJoue.cs`, `MoteurAgents.cs`. Annoncés : `jeu/LISEZMOI.md`, `jeu/tests/FermetureDeSituation.cs`, cinq fichiers de tests (44 cas décrivaient l'ancienne fin).

**COMMENT VÉRIFIER.** `./simu situation S24 --graine 1` : `Empreinte : b899.15a7.4c01` ; la page finit par `ballon_mort → fin_de_periode`, `fin_de_periode → periode_1`.

**À VALIDER.** Sans ballon (S01), seule `fin_de_periode` est écrite.

**PAS ESSAYÉ.** Égalité devancée par une sortie ; ballon en l'air au dernier pas ; `sans_suite` d'un tir (1.4b) ; le Mac.
