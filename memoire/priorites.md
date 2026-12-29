# Priorités

Ce sur quoi on travaille, dans l'ordre. Le CEO tient ce fichier à jour après chaque board et chaque mission.

## Maintenant (2026-12-25) : un moteur réaliste, statistiques et visuel

Décision de Raphaël (25/12, 00 h 10) : « on oublie les règles, la seule chose qui compte c'est un moteur de match réaliste » : viser les chiffres réels est permis (Wyscout, `recherche/statistiques/05, 09, 09b, 09c`). Fait le 25/12 : dispersion du tir à 8, banc de tirs isolés (le gardien seul est bon), puis lots 19 à 25 (garde serrée dans la surface, réception disputée, jeu sur les ailes, centres de l'ailier, sorties de la défense, hors-jeu et fautes, dégagement de première et tacles mesurés), tous éteints par défaut ; listes de lots : `qualite/balayage/2026-12-23/candidate-plus6.txt`. Cumul (12 graines, par équipe et par match) : tirs 15,6 (réel 11 à 14), buts 2,3 (1,3), centres 17 (16), tacles 16,5, hors-jeu 2,9, fautes 8,3 (11 à 13), corners 1,1 (5). Reste : corners, buts, part de passes reçues, scénario différencié et fiche d'arrêt avec le cumul, regard de Raphaël sur les 4 passes de pénétration (`/mnt/project-files/moteur/cas-a-regarder-passes-de-penetration.md`) et sur un match rejoué. Carte : `qualite/balayage/2026-12-23/carte-des-causes.md`, détail des lots dans `jeu/LISEZMOI.md`.

## Avant (2026-12-24)

Fin du moteur : outils et carte des causes faits (`qualite/balayage/2026-12-23/carte-des-causes.md`, journal du 2026-12-23). Prochain : lancer, avec l'accord de Raphaël, dribbles/penaltys dans la surface, centres/corners et cartons en parallèle, puis lots 3 à 5 en série ; micro-scénarios.

## Avant (2026-12-21)

Programme de fin du moteur (PR 39 fusionnée, tout éteint par défaut) : chantiers 1 à 4, corrections du diagnostic et valeur de la possession codés, voir `memoire/journal/2026-12-21.md`. Reste : chantier 5 (contacts et duels), chantier 6 (variété), R161 à récrire, R164 à comprendre, tirs encore trop nombreux, fiche de regard pour Raphaël. Rien n'est allumé dans le jeu : l'allumage est sa décision.

## Maintenant (2026-12-16, fin de l'étape 2 : la défense est codée, prochain pas = cycle de correction 2.6)

**Fait et fusionné dans main (PR 34 et 35, fiche validée 9 sur 9 le 16)** : 2.3a à 2.3f, 2.4 (jeu aérien R85, R86, R108 à R112), R113 (tir de loin), 2.5b (mesures du lot : fautes, duels, tacles). 1 678 tests ; graine 42 `6adb.4c65.52ef`, graine 18 `6902.564c.223a`. Seule 2.5a (vitesse du lot) n'est pas faite : le lot de 130 matchs tourne en 4 min 46 s. **Bilan chiffré** : `memoire/bilan-avant-cycle-2026-12-16.md` (31,9 buts, 110 tirs, 1,9 faute par équipe : très loin du réel).

**Cycle de correction 2.6 (état du 2026-12-20)** : lot 1 (fermeture des lignes R116 à R118) validé 11 sur 11 et fusionné, éteint par défaut. **Lot 2 « sortir ou tenir » (R119 à R125) codé et accepté par Qualité et CTO, éteint par défaut** (1 798 tests ; graine 42 `6adb.4c65.52ef` éteint, `abde.a9d4.c182` lot 1, `5f2f.eb47.40a2` lots 1 et 2). Fiche à passer : `qualite/fiches-de-test/2026-12-20-cycle-2-6-lot-2-sortir-ou-tenir.md`. **`./simu rejouer` accepte désormais `--avec-fermeture-des-lignes` et `--avec-sortir-ou-tenir`** : le regard de Raphaël sur le lot 1 (ligne 10 de sa fiche) avait porté sur le match éteint. **Avant d'allumer le lot 2 : retouche de R119** (la sortie change de mains toutes les 0,5 s quand le sortant arrive ; à trancher par `design-tactique` sur A9 de la fiche 08, puis `tech-moteur-ia`), composante de fuite de R124 (sans effet en match), 7 lignes à ajouter au tableau des valeurs de `01-etapes-1-2.md`, mesure du coût du lot de 100 matchs (avant/après), remesure des tirs et des cadreurs dépassés (lots allumés : 128 tirs, 35,6 %). Lots 3 (coulissement du bloc) et 4 (déclencheurs du pressing) : non spécifiés, après validation du lot 2 à l'œil.

Constats de Raphaël en tête du cycle : mauvais joueur qui sort, menaces ignorées, trop d'espace et de lignes de passe, 1 contre 1 trop rares, têtes sans cible. Retouches du CTO restantes : R79 et envoyés de R57, cas limite R108, coût de calcul des notes du porteur avec R113, `axe.distance_danger` partagé, numéro de l'adversaire fermé non affiché dans la visionneuse (`tech-affichage-match`), point H (texte et code de R38 divergent).

(Historique ci-dessous, daté du 14 : ne plus le lire comme l'état courant.)

1. Fait le 13 : 2.2e (réaction, validée) et 2.2f (le passeur lit la ligne au temps, acceptée, fiche à passer). Retouches du CTO à glisser dans la prochaine tâche de code : formule de course R7 en un seul exemplaire, réaction du gardien provisoire côté Physique, contrôle de `passe.couloir_ouvert`, `RoulementDuBallon` dans le plan technique ; variante de S20 à récrire (`design-technique`) ; passe lobée au temps (tâche à part).
2. Fait le 13 : 2.2g (contrôle raté, geste) et 2.2h (receveur visé sans réaction), fusionnées. **Signal : 54 buts, 155 tirs sur le match 42.** Retouches du CTO : retirer `ToucherALAncienne`, test des 4 interrupteurs, « est-il le visé ? » en une méthode ; spec sous R59 (9,76 m/s, (59,5 ; 0), pas 32) à reprendre (`design-technique`).
3. **Maintenant : méthode A validée par Raphaël** (`memoire/decisions/2026-12-13-methode-etape-2.md`). fiche 2.2g + 2.2h par Raphaël (bloque le nouveau code) ; en parallèle, recherche « protéger l'axe » élargie (inventaire des principes P16/P9, repères P17, anticipation receveur et marqueur) et diagnostic sans code du match 42 ; puis vitesse du lot (P14), mesures + cône (P12, P11), puis l'axe et son point d'arrêt. **Fait le 2026-12-13 après-midi** : P14, P12, P11 fusionnés ; spécification de l'axe (R97 à R101, S49 à S52) écrite par design-tactique, relue deux fois par design-technique, calcul `proteger_axe.py` sans écart. Ballon excentré corrigé (R100, tour 3, calcul sans écart). Liste fermée des 27 principes (`specs/moteur-de-match/principes-etape-2.md`) en attente de validation par Raphaël. Spécifiés aussi : R102 retarder avant de tacler (avec 2.3c), R103 le battu revient côté but ; à relire par design-technique. Recherches 05 (tête, tacle, compensation) et 06 (dribble, tir de loin) faites. Liste des 27 principes **validée par Raphaël** (principe 8 changé : anticiper une passe) ; anticipation spécifiée (R104, R105, S55, S56, tâche 2.2i après l'axe, avant 2.3a-b), recherche 07. **Toute la liste est spécifiée le 2026-12-13 au soir** (Raphaël : « on peut spécifier toute la liste »), R97 à R113 : compensation sans duel (R106, R107), jeu de tête (R108 à R112), tir de loin (R113, la carte de valeur ne lit que la distance : le tir ne passe devant que vers 15 m). Relectures techniques faites, calculs `proteger_axe`, `retarder_anticiper`, `compensation_tete_tir` sans écart. Trois lectures à confirmer par design-tactique avant de coder R106 et 2.4 (ligne 3 du tour 3 de design-technique). Précision du tir (ligne 27) : 2.6. Règle de Raphaël : on ne retouche rien avant l'étape 2 complète, sauf bug évident. Valeurs sans source 47 à 89 à valider.
4. Ensuite :
   - le presseur collé de R76 et l'option (b) de R37 (`design-tactique`) ;
   - la lenteur du lot (1 h 45, `tech-performance`) ;
   - l'indicateur buts et tirs (`qualite-simulation`) ;
   - S43 « au pas 100 » et « 56 situations » à corriger dans la spec ;
   - la tâche « un joueur envoyé au ballon ne couvre pas » ;
   - puis 2.3a à 2.6. Aucun cycle de 2.6 tant que des matchs bloqués restent.
5. Fixer l'objectif à 12 mois (prochain `/board`).

## Constat de Raphaël sur la fiche du 2026-12-16 (à traiter au cycle de correction 2.6, pas avant)

Fiche jeu aérien, tir de loin, mesures : lignes 3 à 9 « Oui » (1 et 2 non cochées). Son regard : **les joueurs qui font une tête ne visent rien ; très souvent, une tête mène à une perte de balle.** À instruire au cycle : où va la tête (cible, partenaire, direction), part des têtes suivies d'une perte, comportement réel (remise à un partenaire, dégagement vers l'espace) via `recherche/tactique/05`. Autres constats en tête du cycle : mauvais joueur qui sort sur le porteur, menaces ignorées, trop d'espace et de lignes de passe, 1 contre 1 trop rares ; bilan `memoire/bilan-avant-cycle-2026-12-16.md`.

## Ensuite

4. Coder les étapes 1 et 2 du moteur de match d'après la spécification (mission Technique), puis les cycles de correction jugés sur la liste des tests.
5. Fait le 2026-12-11 : repères sur les duels, fautes et tacles (`recherche/statistiques/03-duels-fautes-tacles.md`). Suite : 2.0b (`design-equilibrage`, trois seuils).

## Plus tard

- Étude de prix et choix des plateformes (missions Business).
- Premiers repères du football réel pour le système choisi (mission Recherche football).
- Feuille de route et registre des risques (mission Production), une fois le premier board rendu.
- Charte graphique (mission Art et Audio), quand les premiers écrans sont spécifiés.
- Première veille sur ce que les passionnés reprochent aux jeux actuels (mission Marketing).

## En attente de Raphaël (mis à jour le 2026-12-13, 7 h Paris)

- ~~Fiches 2.2c, 2.2d et 2.2e~~ (validées le 13). **Fusion puis fiche 2.2f** (`qualite/fiches-de-test/2026-12-13-etape-2-tache-2-2f.md`), point 45 (marge de 0,3 s, sans source). Ancien : fiche 2.2e (`qualite/fiches-de-test/2026-12-13-etape-2-tache-2-2e.md`) et le point 44 (écart de 0,1 s dû à l'anticipation, sans source). Ancienne ligne : (`qualite/fiches-de-test/2026-12-13-etape-2-taches-2-2c-2-2d.md`, 8 lignes). Les deux tâches sont fusionnées dans main : 1 030 tests, graine 42 `af5d.9893.72f2`, graine 18 `10ed.38e1.5e97`.
- ~~Carte sur les contrôles ratés~~ (validée le 13).. Option recommandée : « Oui, taux réels par situation ». Compte rendu : `memoire/decisions/2026-12-13-controles-sans-source.md`.
- Écart de la Qualité, à lui faire trancher plus tard : faut-il refuser `temporisation.delai_usure` hors de 28 à 100 et `temporisation.usure` au-dessus de 0,05 ?

## Moteur de match, 29/12

En cours : calibrage du réalisme (statistiques et visuel). Configuration F retenue (voir `memoire/journal/2026-12-29.md`). À faire : décision de Raphaël (allumer F par défaut, sort de R246), puis tirs de 11 à 18 m, corners, tempo du porteur.

## Historique de cette section


- **2026-12-12 : fiche de test 2.2b** (`qualite/fiches-de-test/2026-12-12-etape-2-tache-2-2b.md`), 2.2b acceptée par Qualité et CTO (977 tests, graine 42 `7964.a4e2.508c`).
- **2.1e acceptée par le CTO**, sur la branche `etape-2-1e` (987 tests, graine 42 `2de9.f32a.3305`) : à fusionner dans main **après** la fiche 2.2b de Raphaël, puis Qualité et fiche 2.1e.
- **Ordre (CTO, 2026-12-12, fin de journée)** : fusion de 2.1e ; en parallèle spec du blocage de la graine 18 (`design-technique`), `tech-performance` (lot 38 min 45 s → 15 min), indicateur buts et tirs au lot (`qualite-simulation`) ; puis code du blocage (`tech-moteur-ia`), compteurs et règle « au plus k joueurs au ballon » ; « un joueur envoyé au ballon ne couvre pas » ; 2.3a à 2.6. Aucun cycle de 2.6 tant que des matchs bloqués restent. Consignes : `memoire/seances/2026-12-12-etape-2-tache-2-1e/chef-cto-relecture-retouche.md`.

- Fait le 2026-12-10 : guide d'installation suivi jusqu'à la récupération du projet, fiche de test du socle entièrement cochée.
- Les cinq choix de jeu de la spécification.
- Les points à valider sur le plan technique et sur les repères (`memoire/questions-ouvertes.md`).
