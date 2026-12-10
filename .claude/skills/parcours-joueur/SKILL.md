---
name: parcours-joueur
description: Méthode de l'équipe Conception pour concevoir un parcours du joueur - premier lancement, apprentissage, délégation, accessibilité.
---

# Concevoir un parcours

Un parcours décrit ce que le joueur traverse pour atteindre un but, écran après écran. Il va dans `specs/parcours/NN-sujet.md`.

## La méthode

1. **Nomme le but du joueur,** avec ses mots.
2. **Écris les étapes :** ce qu'il voit, ce qu'il doit comprendre, ce qu'il fait.
3. **Repère où il peut se perdre,** et ce que le jeu fait alors : un message du staff vaut mieux qu'une bulle d'aide.
4. **Dose l'apprentissage :** une notion à la fois, au moment où elle sert.
5. **Prévois la délégation :** ce que le joueur peut confier à son staff pour avancer.
6. **Passe le contrôle d'accessibilité :** tout au clavier, texte agrandissable, rien par la couleur seule.

## Le format

```
# Parcours : <but du joueur>

POUR QUI : joueur qui découvre / habitué du genre
ÉTAPES : numérotées — ce qu'il voit, ce qu'il comprend, ce qu'il fait
POINTS DE DÉCROCHAGE : où, et la réponse du jeu
CE QU'IL PEUT DÉLÉGUER
ÉCRANS CONCERNÉS : les maquettes de specs/ecrans/
```

## Les règles

- Tu rends la profondeur abordable ; tu ne la retires pas.
- Pas de tutoriel obligatoire de vingt minutes.
- Le parcours se fait tester par l'équipe Joueurs, puis par de vrais joueurs.
