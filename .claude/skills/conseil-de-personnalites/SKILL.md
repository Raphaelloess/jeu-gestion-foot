---
name: conseil-de-personnalites
description: Réunit un conseil de personnalités reconstituées à partir de leurs prises de parole publiques, pour critiquer une idée ou un livrable du jeu sous des angles extérieurs. À utiliser quand l'utilisateur tape /conseil-de-personnalites ou veut l'avis « façon » de créateurs de jeux, d'entraîneurs ou d'analystes.
argument-hint: [le sujet ou le livrable à soumettre]
---

# Conseil de personnalités

Le board réunit les rôles du studio. Le conseil de personnalités réunit des **regards extérieurs** : des profils reconstitués à partir de ce que des personnalités ont dit publiquement de leur métier. Il sert à bousculer une idée, pas à décider.

Sujet reçu : $ARGUMENTS

**À dire à Raphaël à chaque séance :** ce sont des reconstitutions. Ce que le conseil répond est ce que ces profils *laissent penser*, pas l'avis réel de ces personnes.

## Étape 0 — Les profils

1. Regarde ce qui existe dans `personnalites/`.
2. Avec Raphaël, choisis trois à cinq profils dont les métiers se complètent pour le sujet.
3. Un profil manque : construis-le d'abord avec le skill `profil-personnalite`. Pas de profil, pas de siège : on n'improvise pas une personnalité de mémoire.

## Étape 1 — La fiche

La même pour tous, comme au board :

```
SUJET : ce qu'on soumet, en une phrase
CE QU'ON MONTRE : le livrable ou l'idée, en entier ou par son chemin de fichier
LE JEU EN BREF : l'essentiel de memoire/contexte-jeu.md
CE QU'ON ATTEND : une critique, ce qu'il faudrait changer, ce qu'il faudrait garder
```

## Étape 2 — Tour 1 : chacun de son côté

Lance un agent généraliste par profil, tous en parallèle. Chaque consigne contient le profil complet, la fiche, et ceci :

```
Réponds comme ce profil laisse penser que cette personne raisonnerait.
Appuie-toi uniquement sur les convictions du profil. Cite celle sur laquelle tu t'appuies.
Si le profil ne dit rien sur un point, écris : « le profil ne permet pas de le dire ».

CE QUI NE VA PAS : trois points au plus, du plus grave au moins grave
CE QUE JE GARDERAIS : ...
CE QUE JE CHANGERAIS EN PREMIER : ...
LA QUESTION QUE JE POSERAIS : ...
CONVICTIONS UTILISÉES : celles du profil sur lesquelles repose cette réponse
```

## Étape 3 — Tour 2 : la confrontation

Rassemble toutes les réponses, sans les résumer, et renvoie-les à chaque profil : avec qui est-il en désaccord, que concède-t-il, que maintient-il ?

## Étape 4 — La synthèse

1. **Ce que tous disent** — les critiques partagées par des regards différents sont les plus solides.
2. **Ce qui les oppose** — et sur quelle conviction repose chaque camp.
3. **Les trois changements les plus cités.**
4. **Ce que le conseil ne pouvait pas juger** — là où les profils étaient muets.
5. **Ce que tu proposes d'en faire :** rien, une mission, ou un passage au board.

Le conseil **ne vote pas et ne décide pas**. Une idée qui en sort et qui change le jeu passe par le board, puis par Raphaël.

## Étape 5 — La trace

Enregistre la séance dans `memoire/conseils/AAAA-MM-JJ-sujet.md`, ajoute une ligne au journal du jour, et fais un commit.

## Les règles

- Usage interne : rien de ce conseil ne se publie, et aucun nom ne sert à promouvoir le jeu.
- Aucun vrai nom n'entre dans le jeu.
- Les règles fixes du `CLAUDE.md` ne se rediscutent pas ici.
