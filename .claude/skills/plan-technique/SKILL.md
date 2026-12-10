---
name: plan-technique
description: Méthode de l'Architecte pour choisir les technologies du jeu et écrire le plan technique que les développeurs suivent.
---

# Écrire le plan technique

Le plan technique est le document que tout développeur lit avant de coder. Il vit dans `technique/plan-technique.md`. Tant qu'il n'existe pas, personne ne code.

## Les critères de choix d'une technologie

Par ordre d'importance, vu les moyens réels du projet :

1. **Claude l'écrit bien.** Un langage et des outils très répandus et très documentés, parce que c'est Claude qui code.
2. **Raphaël peut lancer et tester sans expertise.** Installation simple, une commande pour lancer, des messages d'erreur lisibles.
3. **La simulation tourne seule.** La bibliothèque de simulation ne dépend pas de l'affichage et se lance en ligne de commande, vite, par milliers de matchs.
4. **Gratuit ou presque.** Le budget total est de 200 à 300 euros par mois.
5. **Les trois grands systèmes d'ordinateur** sont visés, et les fichiers de données restent ouverts.
6. **Durable.** Un outil vivant, pas une mode.

La durée de développement n'est pas un critère.

## Le contenu du plan

```
# Plan technique

## Technologies retenues
Pour chaque choix : ce qui a été comparé, pourquoi celui-ci, ce qui nous ferait changer.

## Modules
Chaque module, son rôle, ce dont il dépend. La simulation ne dépend jamais de l'interface.

## Arborescence de jeu/
Où va chaque type de fichier.

## Données
Les formats des fichiers ouverts : monde, joueurs, tactiques, réglages d'équilibrage.

## Sauvegardes
Le format, son numéro de version, et comment une ancienne sauvegarde est relue.

## Hasard
Une graine par monde et par match : même graine, même résultat.

## Lancer et tester
Les commandes exactes pour installer, lancer, tester. Raphaël doit pouvoir les copier.

## Ordre de construction
Les étapes, et ce que chacune permet de vérifier.
```

## Les règles

- Un choix lourd ou difficile à défaire (langage, moteur de jeu) se présente avec deux ou trois options comparées, et se propose au board : tu recommandes, tu ne tranches pas seul.
- Chaque choix important laisse une note datée dans `technique/decisions/AAAA-MM-JJ-sujet.md`.
- Vérifie sur le site officiel de chaque outil ce que tu affirmes sur lui (licence, prix, systèmes pris en charge), et donne le lien.
- Le plan se met à jour quand la réalité change : un plan faux est pire que pas de plan.
