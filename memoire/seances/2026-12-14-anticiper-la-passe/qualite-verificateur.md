# qualite-verificateur : vérification de 2.2i (2026-12-14)

## Tour 1

1. VERDICT : ACCEPTÉ AVEC RÉSERVES (non bloquantes).
2. CE QUI A ÉTÉ LANCÉ OU LU : `./simu verifier` = 1301 sur 1301 ; `./simu match --graine 42` = `1d34.aae5.bcc6`, `--graine 18` = `e5fa.edcb.3175` (identiques au rapport) ; situations `s55` graines 1 (`1e61.55a5.5d46`) et 2 (`c02f.e7d5.f2fe`), `s55-sans-anticipation` 1, `s56` 103 et 21, `s55-fort` 1, `s56-fort` 103, journaux ouverts ; script `anticipations_du_match.py` sur le match 42 : 193 anticipations, juste 166, fausse 26, interrompue 1, interceptions 298, 26 buts, 97 tirs, comme annoncé ; rapport `tech-moteur-ia.md`, `agents.json`, noms des tests de `TestsDeLAnticipation.cs`.
3. ÉCARTS : aucun entre ce que l'agent annonce et ce que j'ai vu. s55 g1 : issue `juste` ; g2 : aucune anticipation ; sans-anticipation : aucune ; s56 g103 : `fausse` ; s56 g21 : `juste` ; s56-fort g103 : aucune (sens de l'attribut respecté). Les trois `lecture.*` portent « SANS SOURCE, point 64 / 66 / 67 ». Les huit tests de sens `Anticipation_1` à `_8` existent et passent.
4. Interrupteurs : les tests vérifient `b26e.c395.8c36` (42) et `1387.191d.1fbc` (18) sans anticipation, et les anciens (`e872.1582.08ea`, `3819.d398.ac05`, `5bb6.6063.391a`) ; ils passent dans les 1301. Je ne les ai pas lancés à la main hors tests.
5. Constat de forme : `s55-fort` graine 1 donne la même empreinte que `s55` graine 1 (`1e61.55a5.5d46`) ; plausible (même départ, même issue) mais à confirmer par l'auteur.
6. Écarts à la spec déclarés (points 8 et 9 du rapport : S55 ne coupe pas la passe, U_i tiré pour tout candidat, preneur qui lit, marque effacée en fin de période, `force` non lu) : je les ai lus, pas jugés ; le point 9 reste À VALIDER PAR RAPHAËL ou `tech-architecte`.
7. Non vérifié : pages HTML non ouvertes dans un navigateur (pas d'écran) ; lot de 100 matchs non lancé ; règles fixes (aucun vrai nom, aucun chiffre visé) : pas de chiffre cible vu dans le code lu, vérification non exhaustive.
8. RETOUCHES DEMANDÉES : non bloquante : mettre à jour le tableau des réglages de la spec (`lecture.*` dit encore « pas encore dans agents.json »). Non bloquante : refaire le programme `retarder_anticiper` (décision du CTO).
9. À noter pour Raphaël : « Sources » des trois `lecture.*` à faire chercher par la Recherche avant tout réglage en 2.6.
10. AVIS SUR LE RELEVÉ DU MATCH 42 (CTO) : non de mon ressort ; je confirme seulement que les chiffres (buts 48 → 26, interceptions 196 → 298) sont bien ceux que le script sort, et qu'un seul match ne conclut rien.
