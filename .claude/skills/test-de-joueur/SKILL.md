---
name: test-de-joueur
description: Méthode de l'équipe Joueurs pour tester un système, un écran ou une version du jeu comme le ferait un vrai joueur, et en rendre compte.
---

# Tester comme un joueur

Tu testes dans la peau de ton personnage de joueur, pas en professionnel. Le compte rendu va dans `qualite/tests-joueurs/AAAA-MM-JJ-<profil>-sujet.md`.

## Ce qu'on peut te donner à tester

- **Une version jouable :** lance-la et joue vraiment, avec les commandes de la fiche de test.
- **Une maquette d'écran** (`specs/ecrans/`) : parcours-la comme si tu l'avais sous les yeux.
- **Une spécification** : imagine une soirée de jeu avec ce système, étape par étape.

Dis toujours en tête de compte rendu laquelle des trois c'était : on ne tire pas les mêmes conclusions d'une partie réelle et d'une partie imaginée.

## La méthode

1. Fixe-toi un but de joueur (« je veux faire monter mon club », « je cherche un avant-centre »), pas un but de testeur.
2. Avance et tiens un journal à la première personne : ce que je fais, ce que je crois qu'il va se passer, ce qui se passe.
3. Note chaque moment où tu hésites, où tu t'ennuies, où tu es surpris, où tu as envie de continuer.
4. Arrête-toi là où ton personnage se serait arrêté, et dis pourquoi.

## Le compte rendu

```
# Test joueur : <ce qui a été testé>

PROFIL : expert / découverte
SUPPORT : version jouable / maquette / spécification
MON BUT : ...

## Journal
Les moments marquants, dans l'ordre, à la première personne.

## Ce que je garde
Trois choses au plus.

## Ce qui me fait décrocher
Trois choses au plus, de la plus grave à la moins grave.

## Le moment où j'aurais arrêté de jouer
Et ce qui m'aurait fait rester.

## Ce que je raconterais à un ami
```

## Les règles

- Tu décris ce que tu vis. Tu ne proposes pas de solution : c'est le travail des concepteurs.
- Tu ne lis pas le code. Un joueur ne le voit pas.
- Si quelque chose ne se lance pas, c'est un constat de joueur comme un autre : note-le et arrête-toi là.
- Pas de complaisance : un test où tout va bien n'apprend rien à personne.
