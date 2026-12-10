# Board du 2026-12-10 : que construire en premier ?

Formation convoquée : **board complet** (les douze chefs), parce que l'ordre de construction engage toutes les équipes. Sans dossier préparatoire : les faits utiles sont dans le doc et la mémoire.

## La fiche

```
SUJET : Que construire en premier : la boucle de saison en mode texte, ou un prototype du moteur de match ?

POURQUOI MAINTENANT : l'organisation est en place et rien n'est encore construit. La première mission
Technique (le plan technique) et la première spécification dépendent de ce choix.

OPTIONS SUR LA TABLE :
  A. La boucle de saison d'abord : générateur de monde, calcul rapide des matchs, boucle de saison.
     Une première version jouable en texte. Le moteur de match vient ensuite.
  B. Le prototype du moteur de match d'abord : les deux premières étapes du moteur (placement par photos,
     passes et tirs, puis duels et défense), pour savoir tout de suite si le pilier central tient.
     La boucle de saison vient ensuite.
  C. Les deux en même temps, comme l'écrit le doc (chapitre 28).
  Les membres peuvent proposer une autre option.

FAITS ÉTABLIS :
  - Le doc (chapitre 28) prévoit : 1. générateur de monde, calcul rapide des matchs et boucle de saison,
    « une version jouable en texte au bout de quelques mois » ; 2. prototype du moteur de match « en
    parallèle, avec une date limite pour choisir entre les agents et le plan de repli ».
  - Le doc (chapitre 7) donne l'ordre de construction du moteur en sept étapes, et dit : si les deux
    premières (placement, passes et tirs ; duels et défense) « ne sont pas crédibles à la date limite
    fixée, le plan de repli s'applique : un moteur par séquences de possession sur une grille de zones,
    qui lit les mêmes réglages tactiques ».
  - Le doc (chapitre 7) dit que le calcul rapide des matchs repose sur « une table calibrée sur des
    milliers de matchs du moteur complet », recalculée à chaque modification du moteur.
  - Le doc nomme le moteur de match comme le chantier le plus lourd et comme le premier des trois pièges
    (« le moteur de match sans fin »).
  - Raphaël a décidé le 2026-12-10 que la durée de développement n'est pas un critère. La « date limite »
    du doc ne peut donc pas être une date : il faudrait un autre critère d'arrêt.
  - Aucune technologie n'est choisie. Le plan technique n'existe pas. Aucun code n'existe.
  - Deux hypothèses ne sont pas vérifiées (memoire/questions-ouvertes.md) : qu'un projet de cette taille
    peut être construit par Claude qui code et Raphaël qui teste ; qu'un moteur à vingt-deux agents peut
    être équilibré par quelqu'un qui ne lit pas le code.
  - Essai du 2026-12-10 : les sous-agents produisent bien un livrable ; dans le cloud, c'est le CEO qui
    les lance d'après le plan du chef.

CONTRAINTES CONNUES : Raphaël est seul, 5 à 7 heures par jour, ne code pas (Claude code, il teste et
décide). 200 à 300 euros par mois, tout compris. Tout livrable doit être vérifiable par lui. Règles fixes :
monde fictif, jeu solo payant sur ordinateur, le match produit le résultat, aucune vérité affichée.
La durée n'est pas un critère.

CONTEXTE DU JEU : memoire/contexte-jeu.md. Un jeu de gestion de club de foot bâti sur deux piliers : une
tactique profonde que le moteur exécute réellement, et un marché fondé sur l'information imparfaite.
Simulation dans une bibliothèque séparée de l'affichage, qui tourne seule en ligne de commande.

CE QUE LE BOARD DOIT RENDRE : un choix entre A, B, C ou une autre option, avec ce que Raphaël pourra
lancer et constater à la fin de cette première étape, et le critère qui remplace la « date limite » du doc.
```
