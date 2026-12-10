# Mission : le plan technique

Lancée le 2026-12-10, après la décision de Raphaël du même jour (`memoire/decisions/2026-12-10-que-construire-en-premier.md`).

## La fiche

```
MISSION : écrire le plan technique du jeu, précis sur ce qu'il faut pour le socle et pour les étapes 1 et 2
du moteur de match, et proposer les technologies sans les arrêter.

POURQUOI : le board du 2026-12-10 a décidé de construire d'abord le prototype du moteur de match.
Rien ne se code avant que ce plan existe.

LIVRABLE :
  - technique/plan-technique.md, au format du skill plan-technique.
  - technique/decisions/2026-12-10-choix-des-technologies.md : les options comparées, la recommandation,
    et ce qui la ferait changer.

CRITÈRES D'ACCEPTATION :
  1. Deux ou trois options de technologies comparées selon les critères du skill plan-technique, avec une
     recommandation. Chaque fait sur un outil (version actuelle, licence et droit de vendre un jeu fait
     avec, systèmes pris en charge, installation sur Mac) est vérifié sur sa documentation officielle,
     avec le lien et la date. Ce qui n'a pas pu être vérifié est écrit « non vérifié ».
  2. Le choix n'est pas arrêté : il figure dans « À VALIDER PAR RAPHAËL », en mots qu'il comprend
     sans savoir coder (ce qu'il devra installer, ce qu'il tapera, ce qu'il verra).
  3. Le socle est décrit : bibliothèque de simulation en ligne de commande, graine, rejeu à l'identique,
     journal d'événements, simulation en lot avec tableau vert ou rouge, affichage du match en pastilles
     (jetable, simple lecteur du journal d'événements).
  4. Le moteur à vingt-deux agents et le plan de repli par zones ont la même interface : les réglages
     tactiques en entrée, le journal d'événements en sortie. Le plan dit si c'est tenable, et sinon pourquoi.
  5. Les commandes que Raphaël lancera sont écrites : jouer un match, le rejouer par sa graine en pastilles,
     lancer 1 000 matchs.
  6. Le plan dit où vivent les valeurs de réglage, les seuils des tests et le compteur de cycles de
     correction (règle des 3 cycles consécutifs sans test vert supplémentaire).
  7. Aucun coût mensuel nouveau, ou alors chiffré.

SOURCES : conception/version-independant/28-technologies.md et 07-le-moteur-de-match.md ;
memoire/contexte-jeu.md ; memoire/questions-tranchees.md ;
memoire/decisions/2026-12-10-que-construire-en-premier.md (section « La synthèse », garde-fous).

CONTRAINTES : Raphaël ne code pas et travaille sur un Mac ; Claude écrit le code. 200 à 300 euros par mois,
tout compris. Jeu solo, hors ligne, vendu sur ordinateur, trois grands systèmes. La durée n'est pas un critère.
La simulation ne dépend jamais de l'affichage. Le match produit le résultat. Aucun vrai nom.
Garde-fous du board : buts exclus des cibles des étapes 1 et 2 ; gardien provisoire ; visionneuse jetable ;
aucune mission Art avant le verdict.

HORS MISSION : écrire du code ; installer quoi que ce soit ; spécifier les règles du moteur (c'est la
Conception) ; fixer les seuils chiffrés (c'est la Recherche football et l'Équilibreur).
```

## Le rapport

**État au 2026-12-10 : livré, relu, contrôlé. Pas accepté. En attente du choix de Raphaël.**

| Étape | Qui | Résultat |
|---|---|---|
| Plan de mission | `chef-cto` | une tâche, confiée à `tech-architecte` |
| Livrables | `tech-architecte` | `technique/plan-technique.md` et `technique/decisions/2026-12-10-choix-des-technologies.md` |
| Relecture du chef | `chef-cto` | les sept critères remplis ; à reprendre sur trois points (portée du repli, rejeu entre deux machines, règle par défaut des commandes) |
| Reprise | `tech-architecte` | faite : plan en version 0.2 |
| Vérification | `qualite-verificateur`, sur le plan de `chef-bon-sens` | contenu : **à reprendre, en une passe courte**. Sources : **non vérifiable** |

Ce que la Qualité a relevé (`qualite/rapports/2026-12-10-verification-plan-technique.md`) :

- Critères 2 à 7 remplis. Critère 1 : la forme y est, l'exactitude n'a pas pu être contrôlée en entier.
- **Écart principal :** le plan laisse coder le socle avant les repères et la liste des tests, alors que la décision enregistrée met ces préalables avant le socle. Le plan ne soumettait pas ce point à Raphaël.
- Huit écarts mineurs (deux gestes attribués à tort au doc, graines du lot, `rejouer` sans journal enregistré, trois manques dans la note, deux citations approximatives). Sept choix proches de règles du moteur, à placer sous « à confirmer par la spécification ».
- Critère 4, tenu en partie : le moteur à agents et le repli ont la même entrée et les mêmes événements, pas les mêmes positions. En cas de repli, la visionneuse serait à réécrire et les mesures de positions seraient perdues.
- Sources : huit liens essayés. Deux confirmés (.NET gratuit, usage commercial compris ; version 10.0.16), plus deux sur le même site (support long jusqu'au 14 novembre 2028). Six inaccessibles : le réseau de la session refuse github.com, learn.microsoft.com, godotengine.org et rust-lang.org. Aucun contredit. Rien n'est confirmé sur Godot ni sur Rust.

Ce qui n'a pas été fait : aucune commande n'a été lancée (aucun code n'existe) ; le kit .NET n'a pas été installé dans la session ; la reprise demandée par la Qualité attend le choix des technologies, pour ne reprendre le plan qu'une fois.

Traces : `memoire/seances/2026-12-10-plan-technique/` et `memoire/seances/2026-12-10-verification-qualite/`.

## Suite du 2026-12-10 : la reprise après la Qualité

Raphaël a validé l'option A. `tech-architecte` a repris le plan une fois (version 0.3) : les neuf écarts de la Qualité traités, l'ordre aligné sur la décision (tous les préalables avant le socle), le coût du repli écrit (même porte, pas les mêmes positions), l'essai du kit .NET dans le cloud noté. La version 0.3 n'a pas été recontrôlée par la Qualité. Sources sur Godot et Rust : toujours non relues.

Reste pour la Technique, avant l'étape 1 du moteur : reprendre dans le plan les demandes 1 à 17 de la spécification (champs du journal, gardien et ligne défensive dans l'en-tête, ce qu'une situation de test doit pouvoir imposer) et le lot à deux scénarios dont seize tests ont besoin.
