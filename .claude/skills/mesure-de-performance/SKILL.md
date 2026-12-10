---
name: mesure-de-performance
description: Méthode de l'équipe Technique pour mesurer la vitesse et la mémoire du jeu avant d'optimiser quoi que ce soit.
---

# Mesurer avant d'optimiser

On n'accélère que ce qu'on a mesuré. Les mesures et les budgets vivent dans `technique/performance.md`.

## La méthode

1. **Fixe le scénario de mesure :** la graine, la taille du monde, le nombre de matchs. Toujours le même, pour comparer.
2. **Mesure trois fois** et garde la médiane. Note la machine.
3. **Compare au budget.** S'il n'y a pas encore de budget, propose-le : matchs simulés par seconde, durée d'une saison, durée de génération d'un monde, mémoire, taille d'une sauvegarde.
4. **Cherche où part le temps** avec un outil de profilage, avant toute hypothèse.
5. **Change une chose,** puis remesure.
6. **Vérifie que rien n'a changé :** mêmes graines, mêmes résultats qu'avant.

## Le format

```
## Mesure du AAAA-MM-JJ
SCÉNARIO : ...
MACHINE : ...
AVANT : ...
APRÈS : ...
CE QUI A ÉTÉ CHANGÉ : ...
RÉSULTATS IDENTIQUES : oui / non
```

## Les règles

- Une optimisation qui change le résultat d'une graine est un bug.
- Pas d'optimisation « au cas où ».
- Un code plus rapide mais illisible se justifie par un chiffre.
