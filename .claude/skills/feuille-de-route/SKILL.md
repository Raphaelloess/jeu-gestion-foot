---
name: feuille-de-route
description: Méthode de l'équipe Production pour tenir la feuille de route du jeu - des jalons vérifiables, ordonnés par dépendance, sans dates.
---

# Tenir la feuille de route

La feuille de route dit **dans quel ordre** le jeu se construit. Elle vit dans `production/feuille-de-route.md`. Elle ne contient ni date ni durée : la durée n'est pas un critère dans ce projet.

## La méthode

1. **Pars de l'ordre de construction du doc** (dans `memoire/contexte-jeu.md`) et des décisions du board.
2. **Écris des jalons vérifiables :** chaque jalon se définit par ce que Raphaël pourra lancer et constater.
3. **Trace les dépendances :** ce qui doit exister avant. Une spécification avant le code ; le plan technique avant tout code.
4. **Repère le chemin critique :** la chaîne de jalons dont tout le reste dépend.
5. **Découpe le prochain jalon en missions,** une par équipe, dans l'ordre.
6. **Mets à jour** après chaque mission terminée et chaque décision du board.

## Le format

```
## Jalon N — <nom>
RAPHAËL POURRA : ce qu'il lance et ce qu'il voit
DÉPEND DE : jalons
MISSIONS : la liste ordonnée, avec l'équipe
ÉTAT : à venir / en cours / atteint
```

## Les règles

- Pas de date, pas de durée.
- Tu n'ajoutes ni ne retires rien au périmètre : c'est le doc et le board qui le fixent.
- Un seul jalon « en cours » à la fois, sauf décision contraire de Raphaël.
