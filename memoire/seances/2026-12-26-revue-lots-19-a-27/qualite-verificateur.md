# Vérification : lots 19 à 27 (R220 à R232), relecture du 2026-12-26

VERDICT : À REPRENDRE (4 réserves bloquantes, aucune ne touche au comportement du jeu éteint ; rien n'a été corrigé).

## Ce que j'ai réellement lancé
- `./simu match --graine 42` : `Empreinte : 6adb.4c65.52ef` ; `--graine 18` : `6902.564c.223a`. Conformes. Tous les interrupteurs sont éteints dans le jeu par défaut : c'est la même empreinte pour les 13 règles (aucune commande par lot n'existe, seul l'interrupteur global).
- `dotnet test --filter` sur `TestsDuLot19` à `TestsDuLot27` : 178 tests, **168 réussis, 10 en échec** (tous dans `TestsDuLot24`, R226). Comptes par lot (`--list-tests`) : 15, 14, 13, 9, 16, 42, 24, 24, 21 = ceux du LISEZMOI. Puis les 3 tests rouges connus, relancés : toujours rouges.
- CSV de `qualite/balayage/2026-12-23/` : chiffres recalculés par script (moyennes, /2 pour « par équipe »). `/tmp/simu-tests-*` supprimés (ceux de mes lancements).
- `rejouer` graine 3 : voir point 7.

## Tableau lot par lot
| Lot | Empreintes 42/18 éteint | LISEZMOI sans texte périmé | Tests | Chiffres vs CSV | Code (Math.Min/Max, nombres en dur, modules) |
|---|---|---|---|---|---|
| 19 R220 | OK | OK ; pas de section « Modules touchés » alors que 3 fichiers de la Décision sont retouchés (une ligne chacun, même ligne : non bloquant) | 15/15 OK | OK : 37,5 → 30,0 tirs, 4,75 → 4,5 buts, 2,9 → 2,25 penaltys, 434 → 394 passes. Source : `jeu/sorties/balayage/r220-essai.csv`, **ignoré par git**, absent de `qualite/` | OK |
| 20 R221 | OK | À corriger (non bloquant) : « le dépôt en compte 539 » est vrai, mais le texte dit « 538 » ailleurs (voir point 6) | 14/14 OK | OK : 22,5 tirs, 380 passes, 17,1 passes entrantes dont 61 % reçues (10,38/17,12) dans `lot-21.csv`. Le CSV du 30,0 → 22,5 de la ligne R220+R221 seule : seulement dans `sorties/` ignoré | OK |
| 21 R222 | OK | OK | 13/13 OK | OK : 22,5 → 15,5 tirs, 380 → 492 passes, 2,12 buts, corners 0,38 → 0 | OK ; `x/6.0` (tiers axial) est structurel |
| 22 R223 | OK | OK (« aucun réglage nouveau » est vrai) | 9/9 OK | OK : 19,0 centres du jeu, 4,62 reçus (24 %), 14,75 tirs, corners 0,25, 475 passes | OK ; `longueur/3.0` = la zone de R146 |
| 23 R224 | OK | OK | 16/16 OK | OK : corners 0,25/0,25, 14,75 → 13,75 tirs, 2,12 → 2,00 buts, 0,75 → 0,88 penaltys, avec R217 1,25 corner et 505 passes | OK ; `Lot15.cs` et `JeuDeTete.cs` mentionnés |
| 24 R225+R226 | OK | **À corriger** : dit `faute.part_retard (0,25)` ; le fichier dit 0,45 depuis le calibrage 12 (commit 2eadd7b) | **10 sur 42 ROUGES** | OK (avec 0,25) : hors-jeu 2,33, fautes 12,00, jaunes, penaltys 0,33, tirs 13,17, buts 1,83 | OK |
| 25 R227+R228 | OK | À corriger : « Les tests lancés » écrit « le lot 26 (24 cas) » au lieu de « le lot 25 » ; annonce 10 échecs R226 sans qu'ils soient réglés | 24/24 OK | OK : corners 0,50 → 0,88, tirs 16,0 → 16,5, buts 1,88 → 2,62, tacles 43,6 → 13,8 | OK ; `0.6` de R217 sorti en réglage `tir_devie.part_vitesse` (annoncé) |
| 26 R229+R230 | OK | **À corriger** : `@@TESTS@@` ligne « Les tests lancés » (un seul marqueur dans le fichier) | 24/24 OK | OK : part des tirs de 25 m et plus 7,2 % → 25,4 % (réel 25 %), tirs 15,6/16,0/18,3/17,5, buts 2,06/2,56/2,31/1,94 | OK ; `0.5 + nTir` écrit dans la règle |
| 27 R231+R232 | OK | À corriger : ne mentionne ni les 10 rouges du lot 24, ni `@@TESTS@@` (cité seulement dans « Ce qui n'est pas fait ») | 21/21 OK | OK : cadrés de 25 m et plus 8,5 % → 25,9 % (48/185), part des tirs < 11 m 9 %, tirs 17,5/17,6/18,9/18,4 | OK |

Aucun `Math.Min`/`Math.Max` ajouté dans les 9 commits (relu sur les diffs de `jeu/src`). Pas de nombre en dur hors des constantes structurelles (0, 1, 0,5, tiers, moitié). Aucun module touché hors mention, sauf le point lot 19 ci-dessus.

## Point 6 : les 3 tests rouges d'avant, correction exacte (non faite)
1. **« Fin de situation »** (`jeu/tests/Match.Agents/TestsDuBallonJoue.cs`, ligne 2298) : le dépôt a 539 fichiers dans `donnees/situations/`, la liste du test en a 538 : il manque **`banc-tir-essai`** (premier de l'« Expected »). Ajouter `[InlineData("banc-tir-essai", "<empreinte>")]` à `FinDeSituation_ToutesLesSituations` (empreinte lue par `./simu situation banc-tir-essai --graine 1`), puis `Assert.Equal(538, …)` → `539` ligne 2297, et « 538 » → « 539 » dans le DisplayName (ligne 2291) avec « plus la scène du banc de tirs ».
2. **« Lot 14b, réglage »** (`TestsDuLot14b.cs`, ligne 107) : le test attend le `k` de `specs/…/etalonnage_de_la_precision/recherche-sortie.txt` (4) ; `agents.json` vaut 8 depuis le calibrage 1 (commit dc91301). Remplacer l'attente par 8 (avec un commentaire « calibrage 1, remplace le k de la recherche ») et garder `recherche-sortie.txt` comme trace d'histoire. À mettre à jour aussi : le texte `mecanisme` de `tir.coefficient_dispersion_match` (finit sur « à 4 : 39,4 % ») et LISEZMOI lignes 2638, 2692, 2715, 2762 (« vaut 4 »).
3. **« Références agents (1.4c2) »** : `jeu/tests/references/empreintes-agents.json`, clé `reglages` : `c8e0.57ce.4b8d` → **`c216.a792.208f`** (valeur obtenue aujourd'hui avec 309 réglages), et dire dans le texte `a_lire` que c'est le lot 27 qui la renouvelle.
4. **Un quatrième groupe rouge, non listé dans la consigne** : les 10 tests R226 du lot 24 supposent `faute.part_retard` = 0,25 (cas : `R226_ChanceEnRetard` 0,35/0,50/0,43/0,27/0,525/0,60 ; la fréquence 0,284 à 0,416 ; S61 arbitre 0,36 ; S153 ; le tacle dans la surface 0,07). Correction : recalculer les attentes avec 0,45 (base 0,10 + 0,45 = 0,55 de face, 0,70 de dos plafonné par `faute.max`), ou imposer 0,25 dans la copie de réglages de la scène ; et corriger la phrase du LISEZMOI lot 24.

## Point 7 : un match regardé (graine 3, 45:15 à 45:35)
- **La commande de la consigne ne marche pas telle quelle** : `--lots <chemin du fichier>` répond « Lot inconnu » ; `--lots` attend la liste elle-même. Qui marche : `L=$(tr -d '\n' < qualite/balayage/2026-12-23/candidate-plus8.txt); ./simu rejouer --graine 3 --a 45:15 --lots "$L" --sans-ouvrir` (`Empreinte du match rejoué : d482.4442.7ddf`). Cette option « fichier » n'est écrite nulle part dans le LISEZMOI (à signaler à tech-moteur-ia ; non bloquant). Le journal `match-3.journal.jsonl` a été réécrit (l'ancien est dans `match-3.journal.ancien.jsonl`).
- Séquence : 45:16 le gardien A remet de six mètres vers le latéral 2 (à 28 m sur le côté), 45:21 passe au milieu 6, 45:25 à l'avant 10, 45:28 au 7, 45:29 passe vers 10 lue et coupée par B8 (anticipation « juste, évidente »), contre-attaque de B (conduite 10 m, passe à l'aile, passe longue au 10 qui remet de la tête à 45:37), A reprend le ballon à 45:39. Les durées de passe sont crédibles (30 m en 2 s), l'anticipation et la remise de six mètres aussi.
- **Ce qui sonne faux (qualite-realisme)** : (a) cinq réceptions de suite de A, sur 60 m en 13 s, avec `pression` 0,0 : aucun joueur de B ne ferme le porteur ni le receveur avant que B8 coupe la ligne ; (b) à 45:08, B9 tire d'un angle très fermé (13,8 m du but, 24,7 m de l'axe, tir de repli, non cadré) : possible mais rare ; (c) la « tête » de 45:37 à 1,07 m de haut, sans duel, ressemble plus à un contrôle de la poitrine ; (d) en 20 s, une seule faute (45:47, tacle en retard sifflé, en dehors de la fenêtre) et rien de spectaculaire : lecture globale « football plausible mais trop propre en phase de construction ». À confier à qualite-realisme, avis non bloquant.

## Les 5 points les plus graves
1. **10 tests de R226 (lot 24) rouges** depuis le calibrage 12 (`part_retard` 0,25 → 0,45) ; le lot 24 n'a jamais été relancé, les lots 25 à 27 ne les mettent pas dans leurs listes de tests lancés. BLOQUANT.
2. **Le LISEZMOI du lot 24 dit toujours 0,25** : un lecteur qui refait le calcul de tête de la fiche obtient faux. BLOQUANT (texte périmé).
3. **`@@TESTS@@` jamais remplacé dans « Le lot 26 »** ; lot 27 le sait et ne le corrige pas. BLOQUANT (texte périmé, le lot 26 n'a donc pas de ligne de preuve de ses tests).
4. **Les 3 tests rouges d'avant sont toujours rouges** (corrections ci-dessus) : tant qu'ils le sont, personne ne voit un 4e rouge neuf arriver, et l'empreinte de référence des réglages (`c216.a792.208f`) n'est pas enregistrée. BLOQUANT.
5. **Preuves hors dépôt versionné et commande de rejeu inexacte** : les CSV des lots 19 et 20 (`r220-essai.csv`, `r221-essai.csv`) ne vivent que dans `jeu/sorties/` (ignoré par git) ; la consigne de rejeu avec fichier de lots échoue. Non bloquant : copier les deux CSV dans `qualite/balayage/` ; documenter ou ajouter l'option fichier.

## À valider par Raphaël
Rien de nouveau. Les « lectures à valider » des 9 lots sont déjà listées dans le LISEZMOI.

## Ce qui reste / limites
Pas de suite complète lancée (consigne). Empreintes « par lot » non rejouées une à une : seules 42 et 18 éteint ont été relancées. Je n'ai pas rejoué les « Pour le regarder » des 9 lots (une minute et demie chacun) : seul celui demandé.
