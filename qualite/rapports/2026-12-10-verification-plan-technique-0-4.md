# Vérification : plan technique 0.4 (`technique/plan-technique.md`, commit 8616ce6)

VERDICT : ACCEPTÉ, avec trois réserves mineures (aucune sur les règles fixes).

## Ce que j'ai réellement fait
- Lu la fiche de mission, la liste « 4. Plan 0.4 » du CTO (l. 490-498), les sections du plan : journal (l. 247-340), ordre de construction (l. 756-810), socle (l. 811), demandes (l. 831), à valider (l. 870), et des lignes ciblées (Modules, Hasard, Lancer et tester).
- Lu les demandes 1 à 17 de `specs/moteur-de-match/01-etapes-1-2.md` (l. 1220 et suivantes).
- Ouvert dans `jeu/src/` : `Match.Contrat/Lignes.cs`, `EcritureDuJournal.cs`, `Moteur.cs`, `Noyau/Hasard.cs`, `Donnees/LectureStricte.cs`.
- Lancé dans `jeu/` : `./simu verifier`, `./simu match --graine 42`, `./simu rejouer --graine 42`, `./simu lot --matchs 1000`. Puis vidé `jeu/sorties/` (0 élément restant).

## Constats
**Critère 1 (liste du CTO)** : tous les points ont leur réponse.
- Empreinte hors en-tête : « Les conventions », « L'empreinte du match… ni l'en-tête ni la ligne de fin ».
- Sens d'attaque : même section, dans `debut_de_periode`, champ `sens`.
- Poids, plafond 150 Mo, remède, ménage : « Le poids » et « Le ménage de sorties/ ».
- Noyau : Modules l. 63. Pas par seconde : l. 119. Terrain dans `conditions` : en-tête l. 274-275. `IMoteurDeMatch` : l. 124. Aucun réel libre : « Les conventions ». Graine 2^53 − 1 : l. 538.
- Codes de sortie, cas de `rejouer`, page : « Lancer et tester » l. 576-580. Bibliothèque de tests (xunit 2.9.3) : l. 40. Version figée : l. 47.
- 22 choix de tech-outils : « Ce que le socle a établi » (22 choix traités, lecteur des seuils vers Données). Coût du lot, un tiers de seconde : l. 582.
- Aucun manquant.

**Critère 2** : les 17 demandes ont chacune un sort écrit dans le tableau l. 831+ (15 acceptées, la 7 reportée à l'étape 3, la 17 « sans objet » car redondante avec la 1). Vérifié dans le code :
- Demande 1 : `Evenement.Equipe` existe (`Lignes.cs` l. 128), écrit juste après `joueur` (`EcritureDuJournal.cs` l. 144-146). Conforme.
- Demande 6 : flux nommés « decision », « physique », « arbitre » présents (`Hasard.cs` l. 41). Conforme ; la loi normale est bien annoncée « en 1.0a », pas déjà faite.
- Demande 5 : `LectureStricte.cs` a `Brut(cle)` qui accepte `null` sans contrôle de forme (l. 118-119). Conforme. Le plan écrit « Acceptée » et non « déjà faite ».

**Critère 3** : les tâches 1.0a à 1.6 ont toutes une colonne « Raphaël lance » et « Raphaël voit ». Trois sont faibles :
- 1.5a : « Rien », il lit un fichier. Pas de commande (acceptable, mais à dire à Raphaël).
- 1.4a et 1.4b : commande avec `<nom>` « liste dans le rapport » : la commande exacte n'est pas écrite d'avance.
- 1.6 : l'affichage est une ligne dans un fichier, pas un affichage de commande.

**Critère 4** : plafond (150 Mo journal, 20 Mo page, test dès 1.4), remède en deux temps, `./simu nettoyer`, avertissement à 2 Go, tâche 1.0b : présents.

**Critère 5** : aucun vrai nom, aucune « note globale / valeur marchande / jauge / moral » (recherche textuelle). « Valeur du terrain » est un calque interne du moteur, pas une valeur affichée d'un joueur. La Physique décide des issues (l. 170). Conforme.

**Critère 6** : trois points seulement (compteur de cycles, repli, place sur le disque). Court. Conforme.

**Trois chiffres comparés à la réalité** (relancés)
- Journal graine 42 : 51 605 922 octets, 55 540 lignes, 54 001 trames. Réel : identique aux trois. 
- Page : 7,4 Mo. Réel : 7 437 664 octets. Conforme.
- 266 tests : `./simu verifier` donne « TOUS LES TESTS PASSENT (266 sur 266) ». Empreinte graine 42 `2bc9.97be.63b1` : conforme. Références 1, 42, 43, 2026 et mathématiques présentes dans `tests/references/`.
- Lot de 1 000 : « 6 sur 6 », anomalies 0 ; durée 1 min 16 s sur 4 cœurs (plan : 1 min 25 s, ligne qui varie ; le tiers de seconde par match tient).

## À reprendre (réserves, non bloquantes)
1. Section « Ordre de construction », tâches 1.4a et 1.4b : écrire les noms de situations dans la colonne « Raphaël lance » au lieu de `<nom>`.
2. Tâche 1.5a : dire que Raphaël n'a aucune commande à lancer (c'est le cas, à préciser en toutes lettres) ou prévoir une commande.
3. Tableau des demandes, n° 17 : « Sans objet » n'est ni accepté, ni refusé, ni reporté ; mot à harmoniser.

## Non vérifié
- La trame de 1 800 octets et l'ordre de grandeur 60 à 110 Mo : estimations, le plan le dit lui-même.
- Le tableau du lot « au caractère près » : je n'ai pas comparé ligne à ligne avec `LISEZMOI.md` (seulement 6 sur 6 et 993.66 présent dans le LISEZMOI).
- Les valeurs des situations S01 à S42 : non refaites.
- Pas de contrôle du commit lui-même (pas de dépôt git ici).
