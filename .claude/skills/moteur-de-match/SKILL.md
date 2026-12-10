---
name: moteur-de-match
description: Règles de l'équipe Technique pour écrire le moteur de match à vingt-deux agents - perception, décision, action, journal d'événements, résultat jamais décidé d'avance.
---

# Écrire le moteur de match

Le moteur de match est le chantier le plus lourd du jeu et sa promesse centrale : **le match produit le résultat, jamais l'inverse**. Ces règles s'ajoutent à celles du skill `code-verifiable`.

## La méthode

1. **Un pas de simulation, trois temps.** À chaque pas, chaque joueur perçoit (ce qu'il peut voir, pas tout le terrain), décide, puis agit. La physique applique ensuite les actions.
2. **La décision et la physique sont séparées.** `tech-moteur-ia` écrit ce que le joueur tente ; `tech-moteur-physique` écrit ce qui se passe réellement. Ils se parlent par une liste d'actions définie dans le plan technique.
3. **Chaque réglage tactique a son mécanisme.** Pour chaque consigne de l'éditeur, note dans le code quel comportement elle modifie, et écris le test qui le prouve : même graine, consigne changée, comportement différent.
4. **Tout événement est journalisé :** passe, tir, duel, faute, course, avec le pas, le joueur, la position et l'issue. Les statistiques et l'analyse se calculent à partir de ce journal, jamais à côté.
5. **Le hasard passe par la graine du match.** Rejouer une graine redonne le même match, action pour action.
6. **Deux vitesses, un seul moteur.** Le même code joue avec ou sans affichage. Le calcul rapide des autres championnats est un module à part, calibré sur ce moteur.
7. **Une situation de test par comportement :** un terrain réduit, quelques joueurs, une graine, et ce qu'on doit observer.

## Le format

Dans ton rapport, la partie COMMENT VÉRIFIER donne :

```
Commande pour rejouer le match de la graine N : ...
Minute à regarder : ...
Ce qu'on doit voir : ...
```

## Les règles

- Jamais de score tiré d'avance, de « rattrapage » caché, ni d'aide à l'équipe qui perd.
- Jamais de valeur d'équilibrage dans le code : elles vivent dans les fichiers de réglage.
- Un comportement absurde se signale à `qualite-realisme` et à `design-equilibrage` ; il ne se maquille pas.
- Une optimisation ne change pas le résultat d'une graine.
