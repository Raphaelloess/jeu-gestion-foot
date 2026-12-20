FAIT : le lot 2 « sortir ou tenir » (R119 à R125) est codé, éteint par défaut, avec ses 7 réglages, ses 35 scènes S71 à S78 et son bloc de compteurs ; `./simu verifier` finit par `RÉSULTAT : TOUS LES TESTS PASSENT (1796 sur 1796).`
Travail partiel hérité : relu en entier, TOUT GARDÉ, rien jeté (il compilait, 1793 tests passaient, les 35 scènes collaient au programme). Ajouté par moi : les compteurs (a)/(f) manquants quand R115 est éteinte (P2), 3 tests (P1, P2, P10, chacun vérifié en cassant la règle), 2 programmes de vérification, le LISEZMOI complété.

FICHIERS (tous sous /home/user/jeu-gestion-foot/)
- Nouveaux : jeu/src/Match.Agents.Decision/SortirOuTenir.cs, ReglagesDeLaSortie.cs ; jeu/tests/Match.Agents.Decision/TestsDeSortirOuTenir.cs (36 tests) ; 35 fichiers jeu/donnees/situations/s71*.json à s78*.json ; jeu/donnees/tactiques/base-442-serrage-5.json ; specs/moteur-de-match/calculs/comparer_scenes_lot_2.py et s72_cote_selon_la_graine.py.
- Modifiés : jeu/src/Match.Agents.Decision/DecisionDesJoueurs.cs, LeDefenseurDesigne.cs, SortirSurLePorteur.cs ; jeu/src/Match.Agents.Etat/ListeDActions.cs (motif `resserrement`) ; jeu/src/Match.Agents/MoteurAgents.cs, NomsDesReglages.cs ; jeu/donnees/reglages/agents.json (225 valeurs) ; jeu/LISEZMOI.md ; 8 fichiers de tests et jeu/tests/references/empreintes-agents.json.
- Hors de ma ligne du plan (annoncé) : jeu/src/Donnees/LectureDesSituations.cs et jeu/src/Commande/Commandes/CommandeMatch.cs, CommandeAide.cs (option et bloc de compteurs). `FermerLesLignes.cs` n'est pas modifié : le frottement passe par le couvreur de R121 et la cible K_a de R120 qu'on lui donne.

COMMENT VÉRIFIER (depuis /home/user/jeu-gestion-foot/jeu ; si tu vois autre chose, copie le message et donne-le au CEO)
- `./simu verifier` (4 min) : dernière ligne `RÉSULTAT : TOUS LES TESTS PASSENT (1796 sur 1796).`
- `./simu match --graine 42` : `Empreinte : 6adb.4c65.52ef` (graine 18 : `6902.564c.223a`) ; avec `--avec-fermeture-des-lignes` : `abde.a9d4.c182` (18 : `fdfb.dd82.ccba`) ; avec en plus `--avec-sortir-ou-tenir` : `5f2f.eb47.40a2` (18 : `8051.0da9.2d2b`).
- `./simu situation s75 --graine 1` (ton exemple) : `1f3f.ec7d.f5d6` ; le rond 3 tient, le rond 6 sort, le rond 7 le couvre ; au pas 42 le carré 9 passe au carré 10. Les 34 autres scènes : tableau de la section « Sortir ou tenir » de jeu/LISEZMOI.md.
- Depuis la racine : `python3 -I specs/moteur-de-match/calculs/comparer_scenes_lot_2.py` (2 min) : `RÉSULTAT : 35 scènes comparées, 0 en écart` (moteur et programme, à 5 mm).

Signaux sur un match (graine 42 ; tout éteint → lot 1 → lots 1 et 2 ; rien n'a été réglé) : tirs 111 → 88 → 128 ; cadreurs dépassés 15,7 → 20,3 → 35,6 % ; profondeur moyenne des sorties de la ligne 5,23 → 5,69 → 0,85 m (max 21,31 → 5,00 m) ; pas hors zone sans défenseur désigné 11,3 → 9,7 → 17,9 %. Graine 18 : tirs 115 → 98 → 126 ; cadreurs dépassés 15,7 → 20,0 → 35,5 %.

À VALIDER PAR RAPHAËL
1. La hausse des tirs et des cadreurs dépassés vient de R119 et R123 (sans elles, lots allumés : 94 / 106 tirs, 16,5 / 17,6 %). Signal pour `design-equilibrage` et `qualite-realisme` ; je n'ai rien réglé.
2. R119 fait changer la sortie de mains toutes les 0,5 s quand le sortant arrive (pas de mémoire) : visible dans `s76-sans-regle`, `s76-il-avance`, `s78-conduite`. Le moteur fait ce que dit le programme, mais S78 « conduite » ne montre pas la ligne resserrée qu'annonçait la spec. Pour `design-tactique`.
3. R124 ne change presque rien en match (4,11 m/s contre 4,16 sans elle) et rien dans `s77-il-fuit` (même empreinte avec et sans) ; elle n'agit que porteur arrêté.
4. Rotation de R120 (point M) : sur 200 graines de S72 « cote », porteur vers la touche 98,0 % (Wilson 95,0 à 99,2) contre 41,5 % éteinte ; sortant dribblé 15,5 % contre 34,0 %.
5. Choix de la relecture technique à confirmer : P1, P10, « dribble » du porteur à 0 dans S72 « cote » et S75, S76 « il-avance » et S77 « il-fuit » sans le rond 6, les 7 valeurs sans source, et les points A à M de la spec (L : le latéral lâche l'ailier dans `s78-ailier`).
6. Lot éteint, six relevés hors journal tournent encore (pour l'avant/après) : +2 à 4 % de temps, aucune décision changée.

CE QUI RESTE
- `./simu rejouer` n'a aucune option de lot : il rejoue toujours le jeu par défaut. Après un match lots allumés, il répond `Identique au journal enregistré : NON`, empreinte `6adb.4c65.52ef`, page sans `ombre` ni `resserrement`. Donc le regard sur match du lot 1 (ligne 10 de sa fiche de test) a porté sur le match éteint, et le critère « rejouer graine 18, pas 1540, lot 2 allumé » n'est pas constatable. Module de `tech-outils` : signalé, pas touché.
- Le tableau des valeurs de specs/moteur-de-match/01-etapes-1-2.md n'a pas les 7 lignes nouvelles (fichier des designers, pas touché).
- Rien n'est commité. Mémoire utilisateur : rien utilisé.
