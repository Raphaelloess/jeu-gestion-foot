---
name: maquette-ecran
description: Méthode de l'équipe Conception pour décrire un écran du jeu en maquette texte, avant qu'il soit codé.
---

# Dessiner une maquette d'écran

Une maquette décrit un écran assez précisément pour que le développeur interface le construise et que Raphaël dise « oui, c'est ça » avant qu'on code. Elle va dans `specs/ecrans/NN-nom-de-l-ecran.md`.

## Le format

```
# Écran : <nom>

À QUOI IL SERT : la question du joueur à laquelle cet écran répond
COMMENT ON Y ARRIVE : depuis quel écran, en combien de clics
SPÉCIFICATIONS LIÉES : les fichiers de specs/ dont viennent les données

## Disposition
Un schéma en texte : les zones de l'écran, de haut en bas et de gauche à droite.

## Contenu de chaque zone
Pour chaque information : d'où elle vient, sous quelle forme elle s'affiche
(mot, fourchette, chiffre exact selon le niveau d'information), et qui la signe.

## Actions
Chaque bouton ou clic : ce qu'il déclenche, et l'écran où il mène.

## États
Écran vide, écran chargé, information manquante, information périmée.

## Ce qu'on ne montre pas
Les données cachées qui ne doivent jamais apparaître ici.
```

## Les contrôles avant de rendre

- La réponse à « à quoi il sert » se lit en dix secondes sur le schéma.
- L'action la plus fréquente est à un clic.
- Chaque estimation porte le nom de celui qui la donne.
- L'écran reste lisible dans les trois niveaux d'information.
- Aucune règle de jeu n'est créée ici : si une donnée n'existe dans aucune spécification, réclame-la.
