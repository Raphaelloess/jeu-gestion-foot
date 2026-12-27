# Vérification : lot 43 (R256 la ligne se replie, R257 les milieux suivent), 2026-12-27

VERDICT : À REPRENDRE, pour des textes seulement (2 bloquantes légères, 2 non bloquantes). Moteur, empreintes, rejeux, tests et chiffres sont bons. Rien corrigé, rien commité, branche claude/project-thread-mftm5h, `git status` propre.

## Refait, un par un
- Éteint : graine 42 = 6adb.4c65.52ef ; graine 18 = 6902.564c.223a. Conformes. Ensemble seul graine 1 = e717.89fa.101e.
- `./simu match --graine 1 --lots "$L,r256-repli-de-la-ligne,r257-les-milieux-suivent"` : c542.f5f4.d4d9 (aussi par `rejouer ... --a 13:30`). Scènes lues avec un script à moi (/tmp/verif-lot43/c.py, sur le journal) : pas 8147 = 13:34,7 A2, reçu, 3 défenseurs, ligne 11,9 m ; pas 1721 = 2:52,1 A11, contré, 3, 10,2 m ; contre-exemples 10671 (17:47,1, B6) et 11001 (18:20,1, A9) : 0 défenseur, lignes 19,5 et 18,7 m. Sans règles (e717...) : pas 2927 = 4:52,7 A9, 0 défenseur, ligne 17,4 m. Tout conforme au LISEZMOI.
- Tests : `dotnet test --filter TestsDuLot43` : 8 réussis, 0 échec (31 min). 7 tests (6 Fact, 1 Theory à 2 valeurs) = 8 cas, comme annoncé. Le « 96 réussis » du LISEZMOI (avec comptes de réglages et TestsDuMoteurAgents) n'est pas relancé.
- 348 : agents.json compte 348 (script), `Assert.Equal(348)` (TestsDeLaPhysiqueMinimale l. 103), `ValeursDeLaSpecification = 348` et DisplayName (TestsDesDonnees...), LISEZMOI l. 5414 (« 348 valeurs, 347 avant »). Conforme.
- Chiffres : `resume_du_lot_43.py` relancé sur les 6 CSV : sortie IDENTIQUE à lot-43-resume.txt. Tableau « Écart avec la référence » vérifié ligne par ligne (tirs 12,38 / 16,06 / 14,75 ; buts 1,56 / 2,09 / 2,66 ; centres 25,28 / 27,22 / 27,62 ; centres reçus 5,53 / 8,81 / 8,16 ; passes, fautes, hors-jeu, corners, précision, bandes de distance, astérisques, lignes R246+R252 et R253) : tous justes. Journaux 1 à 3 (copies texte) : 94,8 % de 174 centres à 0-3 défenseurs ; aucun défenseur 59,2 % → 22,1 % → 17,9 % ; ligne 18,2 → 13,2 → 13,0 m ; reçus 22,4 → 30,7 → 30,1 % ; 1 but sur 10, 11 sur 24, 13 sur 26 ; 12,6 / 17,1 / 18,4 % ; 3,70 / 3,64 / 4,03 défenseurs aux tirs de la surface ; p = 1,00 dans 99,7 %, pertes 0,5 % [0,2 ; 0,9] (7 sur 1 532) ; Wyscout 16,20 duels perdus (1,84 / 6,12 / 8,24 par tiers), 13,74 dribbles, 26,5 % perdus, 60,1 % gagnés ; moteur tacle 7,88 (0,88 / 3,25 / 3,75) : justes. Non rejouables : les scripts de journaux (aucun journal gardé, seulement les copies texte).
- Fichiers cités : tous existent (14-decision-de-centrer.md, 01 et 02 tactique, statistiques 03, 05 et 10, defense_au_tir_lot_43.py, lot-43-*.txt/csv, candidate-ensemble.txt, precision_des_passes_moteur.py). Les valeurs citées des fiches (29,1 / 60,5 / 10,4 ; 16 % ; 59,7 % ; 28,9 % ; 15,7 à 18,8) y sont.
- Textes : pas de `@@TESTS@@` ; pas de Math.Min/Math.Max (LeLot43.cs : ternaires) ; clés et plan `lot-43` dans Interrupteurs.cs et Plans.cs ; modules touchés = `git show --stat` ; retour d'expérience (a à e) présent ; interrupteurs : seule la clé de la règle (R257 sans R256 ne fait rien, testé).
- Disque : 171 /tmp/simu-tests-* avant, 171 après ; rien de moi à supprimer.

## Honnêteté : oui, sauf un point
« À ne pas allumer sans décision » dans le titre ; résultat négatif écrit (tirs +3,69 *, buts +1,09 *, centres reçus 22 → 30 %, « R256 l'aggrave ») ; L43-1 `repli.profondeur` 11 m « SANS SOURCE » (agents.json, LISEZMOI, LeLot43.cs) ; hypothèses marquées « non mesurée » ; répartition réelle non atteinte dit en clair (94 % contre 29,1 %).

## À reprendre
Bloquantes (texte)
1. `jeu/donnees/reglages/agents.json`, clé `repli.profondeur`, « mecanisme » : « à mi-profondeur de la surface (16,5 m) » est faux : 11 m = les deux tiers de 16,5 m (la moitié = 8,25 m). Écrire « aux deux tiers de la profondeur de la surface ».
2. `LISEZMOI.md` 1.2 (« Définitions non identiques… le moteur perd environ la moitié de ce que Wyscout appelle perdu », 0,48 / 0,53 / 0,46), « Signalé » et retour d'expérience (a) : le moteur est comparé avec les seuls tacles (7,88) ; le même script `pertes_par_tiers_lot_43.py` sort aussi `ballon_libre` 17,88 par équipe et par match (lot-43-journaux-1 l. 108 ; 22,88 avec R256, 20,12 avec R256+R257), laissé de côté (« ballon qui traîne »). Avec lui le moteur dépasse les 16,2 de Wyscout. La conclusion « le vrai écart est plus bas, le moteur prend la moitié des ballons » dépend donc d'un choix de définition non dit : citer les deux chiffres (7,88 et 17,88) et reformuler en « selon la définition retenue », avant de renvoyer à `design-equilibrage`.

Non bloquantes
3. `LISEZMOI.md` zone « Les centres » : « 28,9 à 31,3 % complétés (Coupe du monde 2022, Wyscout) » : 28,9 % vient de la FIFA (Coupe du monde 2022, fiche tactique 14, fait 7) ; 31,3 % vient de Wyscout ouvert 2017-18 (58 634 centres, statistiques/10). Citer chaque source à sa valeur.
4. `LISEZMOI.md` l. 5198 (lot 41) : « 346 valeurs en tout (343 avant ; 347 avec le lot 42) » : ajouter « ; 348 avec le lot 43 » comme le lot 42 l'a fait pour 347.

## À signaler (hors de ma spécialité)
Le lot est une mesure négative honnête : R256 fait centrer et tirer plus ; la décision (bloc bas contre volume de centres, défenseur qui presse resté dehors) revient à Raphaël (déjà dans « Lectures à valider »). Cas 3 et cas 2 de Raphaël non concernés.

FAIT : lot 43 relu et rejoué : empreintes éteintes, rejeu c542.f5f4.d4d9 et 5 scènes, 8 tests réussis, 348 réglages, tableaux recalculés (résumé identique). Corrections : 4 textes.
FICHIERS : /home/user/jeu-gestion-foot/memoire/seances/2026-12-27-revue-lot-43/qualite-verificateur.md
COMMENT VÉRIFIER : depuis jeu/ : `./simu match --graine 42` (6adb.4c65.52ef) ; la commande « Pour regarder » du LISEZMOI (c542.f5f4.d4d9) ; `grep -n "mi-profondeur" donnees/reglages/agents.json` (réserve 1) ; `grep -n ballon_libre ../qualite/balayage/2026-12-23/lot-43-journaux-1-ensemble.txt` (réserve 2).
À VALIDER PAR RAPHAËL : L43-1 (11 m sans source) ; accepter ou non que la défense en bloc bas concède plus de centres, de tirs et de buts ; le latéral qui presse reste dehors.
CE QUI RESTE : suite complète, tests des lots 41/42 et TestsDuMoteurAgents non relancés ; scripts de journaux (conduite, tirs après centre) non rejoués faute de journaux gardés.
