---
name: ia-par-utilite
description: Méthode de l'équipe Technique pour écrire les décisions des clubs et des personnes contrôlés par l'ordinateur, par fonctions d'utilité écrites à la main.
---

# Écrire une décision par utilité

Le doc écarte l'apprentissage automatique : les clubs, les joueurs, les agents et les présidents décident par des **fonctions d'utilité écrites à la main**, que l'on peut lire, expliquer et régler.

## La méthode

1. **Liste les options** que le décideur a réellement devant lui.
2. **Liste ce qu'il sait.** Uniquement l'information qu'un club dans sa situation peut avoir : ses rapports de recrutement, avec leurs erreurs, pas les valeurs cachées.
3. **Écris l'utilité de chaque option** comme une somme de critères nommés, chacun avec un poids. Les poids vivent dans un fichier de réglage.
4. **Ajoute le tempérament :** deux clubs dans la même situation ne décident pas pareil. Le tempérament modifie les poids, pas la règle.
5. **Choisis** la meilleure option, avec une part de hasard issue de la graine.
6. **Garde la trace :** pour chaque décision importante, les options, les notes, l'option retenue. C'est ce qui permet de répondre à « pourquoi ce club a fait ça ? ».

## Le format

Pour chaque décision codée, joins un exemple :

```
DÉCIDEUR : ...
CE QU'IL SAVAIT : ...
OPTIONS ET NOTES : ...
CHOIX : ...
POURQUOI : le critère qui a fait pencher
```

## Les règles

- Symétrie : l'ordinateur suit les règles du joueur, avec la même information imparfaite. Il ne triche jamais.
- Pas de boîte noire : une décision qu'on ne sait pas expliquer est à réécrire.
- Les erreurs de l'ordinateur doivent venir de son information imparfaite, pas d'un tirage au hasard.
