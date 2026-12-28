# Vérification : lot 50 (R271, le dribble s'engage), 2026-12-28

VERDICT : OK avec 4 réserves NON bloquantes (textes). Aucune bloquante. Rien corrigé, rien commité (branche claude/project-thread-mftm5h, `git status` propre).

## Refait, un par un
- TestsDesInterdits : 198/198 (conforme). Architecture : 209 (= 198 interdits + 11 architecture), 0 échec.
- Série ciblée : 97 tests (TestsDuLot50, comptes de réglages, TestsDeLaPhysiqueMinimale, TestsDuMoteurAgents, TestsDuMatchComplet.References_LesEntrees) + 209 = 306, 0 échec : égale au LISEZMOI. Suite complète non relancée (due au lot 53 au plus tard ; dernière : 3204 tests, lots 36 à 49).
- Éteint : graine 42 = 6adb.4c65.52ef, graine 18 = 6902.564c.223a. Conformes.
- Rejeu (commande du LISEZMOI, mot pour mot) : « Identique : OUI », ca77.1b46.44a8. Base seule (sans R271) : 2d39.bac7.782c. Empreintes des 16 matchs de lot-50.csv = celles du LISEZMOI (base et R271, graines 1 à 8).
- TestsDuLot50 : 5 Fact + 1 Theory (3 InlineData) = 6 tests, 8 cas, comptés dans le source. Réglages : 372 dans agents.json (compté), ValeursDeLaSpecification = 372, empreinte des réglages 5eaf.9b2e.57df dans tests/references/empreintes-agents.json.
- Arithmétique : 2,0501/150,75 = 0,0136 ; 5,1405/153,375 = 0,0335 ; (6,5528−4,6250)/36,5 = 0,0528 ; 2,05+5,14+6,55 = 13,74 ; 150,75+153,375+36,5 = 340,625 ; tiers 0,33333 × 105 m = 35 m ; 6,06+6,69+1,94 = 14,69 ; 45,5 % = 6,69/14,69 ; 13,2 % = 1,94/14,69 ; 40,5 % = 6,25/15,44 ; 33,3 % et 51,0 % = 5,06 et 7,75 sur 15,19 ; sommes des visites 47,69 et 45,43 ; rapports ×2,04/×2,14, 1,79/3,12/1,39/1,15 (R271) et 1,64/3,00/1,45/1,42 (base) ; 0,02239−0,01667 = 0,00572 ; 8,26/1,84/3,64 sur 13,74.
- Chiffres recalculés depuis les fichiers gardés, tous justes : moyennes 16 graines recalculées depuis les deux CSV (tirs 22,34/22,31 ; buts 3,16/3,19 ; corners 3,41/3,31 ; fautes 12,06/13,19 ; tacles 16,00/16,22 ; dribbles 4,66/14,47 ; passes 497,88/496,81) ; lot-50-resume.txt (écarts, intervalles) ; lot-50-journaux-1-8 (dribbles 4,00 → 14,69, tacles 5,06/7,75 → 6,25/6,25, dépossessions 0,043 → 0,058, 38,96 → 38,44 %, 67,50 → 65,63) ; lot-50-contacts (38,0 %, 719,6 s, motifs 41,4/26,7/9,8/9,0/4,8 %, 0,58 % sur 4 634 pas, 0,578 → 0,909 duels par minute) ; lot-50-notes-au-contact (17 702 / 6 347 / 3 868 = 60,9 % / 37 ; −0,003 contre 0,016 ; 0,46) ; lot-50-decisions-du-dribble ; lot-50-entrees-dans-la-zone (45,44 → 47,69 contre 22,28 ; conduite 9,31 → 6,88) ; lot-50-duels-wyscout (13,74, 60,1/13,4/26,5 %, 72,69, 145,38). Réels tirs/bandes/corners (lot-37, 38, 36) et 408,98 (lot-49) justes.
- Minute : lot-50-minutes-graine-1.txt = LISEZMOI (02:42,4 pas 1624, A10 contre B3 à 0,78 m, motif engagement, CONDUIRE → DRIBBLER ; 36 dribbles 16/14/6 contre 10 : 3/7).
- Flux « dribble » : MoteurAgents.cs crée `Hasard.Flux(graine, "dribble")` seulement si l'interrupteur est allumé ; LeLot50.cs sort avant tout tirage si éteint ou non éligible. Aucun flux existant n'est décalé : le premier écart avec la base est justement le premier dribble forcé (pas 1624). L'appariement est préservé.
- Code : modules touchés = `git show --stat HEAD` = liste du LISEZMOI. Pas de Math.Min/Max/Floor ni HashSet dans LeLot50.cs, InterrupteursDuLot50.cs, TestsDuLot50.cs. Fichiers cités (mecanisme, commentaires, LISEZMOI) : tous existent, y compris les 7 programmes lot_50 et recherche/statistiques/03. Pas de `@@TESTS@@`. Clé r271-le-dribble-s-engage et plan lot-50 présents.
- Honnêteté : « codé, éteint par défaut » (titre) ; « à ne pas allumer sans décision » ; L50-1 écrit comme étalonnage sur le nombre de dribbles du réel, marqueur « ÉTALONNAGE, HYPOTHÈSE » dans les 3 entrées d'agents.json ; résultat négatif (visites, tirs) assumé ; hypothèse « les défenseurs n'engagent pas » réfutée côté tacles, avec sa réserve (TACLER dans 0,58 % des pas à portée, cause non mesurée). Retour d'expérience présent (a à e).

## Réserves NON bloquantes
1. Compte périmé dans « Les tests » : « TestsDesInterdits compte 198 cas (192 au lot 49, plus 6 pour les 3 fichiers nouveaux) ». Le lot 49 en comptait 196 (mesuré à la revue des lots 48 et 49), donc +2, pas +6 ; et le retour (e) dit « 198, pas 196 ». 198 est juste, l'explication est fausse. Attendu : « 196 au lot 49, plus 2 ».
2. Chiffre « conduite notée avec une réussite de 1,00 » (LISEZMOI § 1 « Pourquoi le moteur ne dribble presque pas », « Signalé » design-equilibrage, LeLot50.cs, InterrupteursDuLot50.cs) : aucun fichier lot-50-* ne le contient (notes_au_contact_lot_50.py ne calcule que le dribble : 0,46). Il vient du lot 41 (LISEZMOI l. 5373, « 1,00 sous pression »). Attendu : renvoi explicite « lot 41 » dans le LISEZMOI, ou ajouter la réussite médiane de la conduite à notes_au_contact_lot_50.py.
3. « Réfutée côté tacles » : le LISEZMOI cite 15 tacles par équipe sans le repère réel (15 à 18 tentés, recherche/statistiques/03, cité seulement dans les commentaires du code). Et ce même repère donne 9 à 10,5 tacles gagnés (60 %) contre 5,06 (33,3 %) dans le moteur : non écrit dans « Signalé » (tech-moteur-physique dit seulement « à comparer à Wyscout »). Attendu : ajouter les deux repères réels.
4. Mineurs : le tableau « moyen d'entrée » omet la ligne réel « autre » 0,07 (la somme réelle 22,28 n'y est pas bouclée) ; « Passes (journal) 502,13 » et les passes du fichier des interceptées (462,94) n'ont pas la même définition (les deux sont étiquetées, mais le lecteur peut s'y tromper) ; −0,12 (bande 18 à 25 m) vient du résumé par graine : −0,13 sur les moyennes arrondies.

## Non refait
Mutations M1/M2 (je ne modifie pas le code) ; journaux des graines 9 à 16 (le LISEZMOI dit lui-même qu'ils manquent) ; suite complète.

## À signaler (hors de ma spécialité)
Remarques de Raphaël (pressing à la perte, le 9 bleu jamais pressé, passe 2 vers 10 irréaliste, tir en une touche) : toujours non traitées, le LISEZMOI le dit. Dribbles perdus 45,5 % contre 26,5 % : à la Physique.

FAIT : lot 50 relu et rejoué : interdits 198/198, architecture 209, empreintes éteintes, rejeu ca77.1b46.44a8 identique, 6 tests/8 cas, comptes 372, chiffres recalculés.
FICHIERS : /home/user/jeu-gestion-foot/memoire/seances/2026-12-28-revue-lot-50/qualite-verificateur.md
COMMENT VÉRIFIER : `cd jeu/tests && dotnet test Tests.csproj -c Release --filter "FullyQualifiedName~TestsDesInterdits"` (198) ; `./simu match --graine 42` (6adb.4c65.52ef) ; la ligne « Pour rejouer » du lot 50 (ca77.1b46.44a8).
À VALIDER PAR RAPHAËL : L50-1 (trois parts étalonnées sur 13,74 dribbles), seule la conduite éligible, allumer ou non R271 (le dossier dit : non).
CE QUI RESTE : suite complète et mutations non relancées. Disque : 172 /tmp/simu-tests-* avant, 229 après mes tests, 57 supprimés, 172 à la fin.
