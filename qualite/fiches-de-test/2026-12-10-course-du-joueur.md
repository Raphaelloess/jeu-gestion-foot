# Fiche de test : la course du joueur récrite

> **Note du 2026-12-11 (tâche 1.4c2).** Depuis le premier match complet, `./simu match`, `rejouer` et `lot` prennent par défaut le moteur à agents. Cette fiche vérifiait le moteur factice : ses commandes le nomment désormais (`--moteur factice --scenario essai`). Les deux premières lignes affichées disent alors « demandé par --moteur » et « demandé par --scenario » au lieu de « par défaut » ; le reste est inchangé.

Écrite par le CEO le 2026-12-10, à partir de ce qu'il a relancé lui-même sous Linux. Rien de cette fiche n'a été essayé sur un Mac.

**Ce que tu vérifies** : la course que tu as demandée. Le joueur démarre plus vivement, freine plus franchement, et s'arrête net sur son point sans le dépasser.

**Durée** : cinq minutes.

## Avant de commencer

1. Dans GitHub Desktop : « Fetch origin », puis « Pull origin ».
2. Ouvre le Terminal dans le dossier `jeu`.

## Les commandes

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| 1 | `./simu verifier` | Dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (504 sur 504).` | [ ] | [ ] |
| 2 | `./simu match --graine 42 --moteur factice --scenario essai` | `Empreinte : 2bc9.97be.63b1` | [ ] | [ ] |
| 3 | `./simu situation S01 --graine 1` | `Empreinte : 3c74.2552.d38d` (elle a changé, c'est normal : la course a changé). Une page s'ouvre. | [ ] | [ ] |
| 4 | Sur la page, sous le titre | `Équipe A : 1 joueur, ronds bleus. Équipe B : aucun joueur.` (avant, la page annonçait 11 joueurs) | [ ] | [ ] |
| 5 | Clique sur « Lecture » | Le rond 7 démarre vivement, court, freine franchement et s'arrête net vers `00:05`, sans dépasser puis revenir. | [ ] | [ ] |
| 6 | `./simu situation s01-vitesse-90 --graine 1` puis « Lecture » | `Empreinte : db38.5ca2.5910`. Même course avec un joueur plus rapide : il arrive un peu plus tôt. | [ ] | [ ] |
| 7 | `./simu situation S03 --graine 1` | `Empreinte : e3fe.73ad.16b5`, la même que la dernière fois (le ballon n'a pas changé). | [ ] | [ ] |
| 8 | `./simu nettoyer` | Une ligne qui commence par `sorties/ vidé :` | [ ] | [ ] |

## Ton avis, en une phrase

La course te paraît-elle plus naturelle ? Trop vive, pas assez, ou juste ? Les trois réglages qui la font (`deplacement.part_demarrage`, `deplacement.part_freinage`, `deplacement.vitesse_arret_net`) sont dans `donnees/reglages/agents.json` : ne les modifie pas toi-même, dis-moi seulement « plus » ou « moins ».

## Si tu vois autre chose

Ne répare rien. Copie tout l'affichage, note le numéro de l'étape, et donne-le au CEO.
