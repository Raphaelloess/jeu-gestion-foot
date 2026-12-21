# Vérification : programme de fin du moteur (R126 à R169)

VERDICT : ACCEPTÉ AVEC RÉSERVES (aucune bloquante pour le code ; deux textes périmés à corriger)

## Ce que j'ai fait
1. `cd jeu && ./simu verifier` : 2230 réussis, 0 échec (6 min 23 s).
2. Non-régression : `match --graine 42` = `6adb.4c65.52ef` (41890 pas, 5397 événements) ; graine 18 = `6902.564c.223a` ; graine 42 `--avec-fermeture-des-lignes` = `abde.a9d4.c182`. Conformes.
3. Scènes jouées (`./simu situation Sxx --graine 1 --sans-ouvrir`, journal relu) :
   - S79 : A7 en `pressing` dès le pas 2, A4 en `couverture` : conforme au constat (04 §S79).
   - S83 : tir vise_but [-3,16 ; 0], 23 m/s, cou_de_pied, p_estime 0,379 : conforme (05).
   - S88 : A6 passe vers A4, conduite vers le but négative, temporisation 0,00410, Q 0,02460 : conforme. Écart mineur, voir R1.
   - S97 : A2 couvre en (16 ; 0), A3 cadre, A5 fermeur, A6 `resserrement` à v = 10 : conforme (07).
   - S104 : ballon franchit à 0,30 m de haut : conforme (08).
   - S117 (avec `--notes-du-porteur`) : tacle au pas 1, Pdef 0,7250, perte 0,6525 pour conduite et attente ; `s117-ancien-duel` : conduite p 1,0000, attente perte 0,5850 : conforme (09).
4. Tests : `git diff 9b28e35..HEAD -- jeu/tests` (19 fichiers, +6111 / -21). Les seules lignes supprimées sont des listes ou décomptes remplacés par des valeurs plus grandes : 225 -> 270 réglages, 192 -> 340 situations, liste des situations, liste des options de `rejouer`, `S99` -> `S999` (S99 existe désormais, commentaire dans le test), liste des règles allumables, `.Except(...)` des réglages lus. Les assertions « réglages lus » ajoutées sont plus strictes. `empreintes-agents.json` : seule l'empreinte « reglages » change (nouveaux réglages) ; aucune empreinte de match. Aucune assertion affaiblie.
5. LISEZMOI : empreintes, options, 340 situations, 270 réglages cohérents avec ce que j'observe. Deux défauts : R2, R3.
6. `rejouer --graine 42 --sans-ouvrir` avec les 8 options : « Identique : OUI » (empreinte `a1e5.bfaf.ff72`, présente au LISEZMOI). Avec en plus `--avec-sortie-gardee` : OUI (`9672.a16a.92e7`). Sans options : NON, avec la piste (comportement voulu).
7. Sources : les 45 réglages nouveaux de `agents.json` portent tous soit une source, soit « SANS SOURCE » avec un numéro de point. Aucune valeur justifiée par un nombre de buts ou de tirs (cherché dans les specs 04 à 09, `agents.json`, commentaires du code ajoutés). `tir.part_reprise` et `tir.sigma_v_ref` s'appuient sur des taux de cadrage/contre de la littérature, marqués SANS SOURCE pour la valeur. R161 est sortie du lot et laissée éteinte (critère non tenu, dit au LISEZMOI et à l'aide) : pas de valeur ajustée pour la sauver.

## Réserves (toutes non bloquantes)
- R1. S88 : le code donne p(passe vers A4) 0,8343, conduites 0,5375, note passe 0,01247 ; la spec écrit 0,8363, 0,5404, 0,01176 (le programme `valeur_du_jeu.py` donne 0,01254). Le test garde 0,01247 : écart connu de 0,002 en probabilité, constat inchangé. À aligner dans le texte de la spec.
- R2. `jeu/LISEZMOI.md` ligne 22 : annonce `TOUS LES TESTS PASSENT (2203 sur 2203)` ; réel : 2230 sur 2230. Texte périmé.
- R3. `jeu/LISEZMOI.md` ligne 348 : `(1160 sur 1160)` dans une procédure ancienne (tâche 2.2g) toujours présentée comme à lancer ; périmé.
- R4. `python3 -I specs/moteur-de-match/calculs/valeur_du_jeu.py` finit par « RÉSULTAT : 7 ÉCART(S) » (S89, S90, S91...). Ce sont des constats du chantier 3 que le code ne montre pas, et le LISEZMOI les dit (« Constat NON montré », s89 ligne 1185). Aucune trace que le CEO l'ait enregistré pour le programme lui-même : à noter pour que Raphaël ne le prenne pas pour une régression.

## Comment vérifier (Raphaël)
Depuis `jeu/` : `./simu verifier` doit finir par « 2230 sur 2230 » ; `./simu match --graine 42` doit donner `Empreinte : 6adb.4c65.52ef`.

## Ce qui reste
Je n'ai pas relancé les lots de 20 graines ni les tableaux E3/E4 du LISEZMOI (trop longs, et non demandés) : leurs chiffres ne sont pas vérifiés. S80-S116 hors échantillon non rejouées.
