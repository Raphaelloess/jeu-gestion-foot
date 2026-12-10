---
name: guide-d-installation
description: Méthode de l'équipe Opérations pour écrire un guide que Raphaël peut suivre pour installer ou lancer quelque chose sur son ordinateur sans savoir coder.
---

# Écrire un guide d'installation

Raphaël ne code pas, et travaille sur un Mac. Un guide réussi se suit sans rien comprendre de plus que ce qui est écrit. Il va dans `operations/guides/NN-sujet.md`.

## La méthode

1. **Vérifie chaque étape sur la documentation officielle** de l'outil, le jour même. Donne le lien.
2. **Dis d'abord à quoi ça sert,** en une phrase.
3. **Une action par étape :** un clic précis, ou une commande à copier, seule dans son bloc.
4. **Après chaque étape,** écris ce que Raphaël doit voir.
5. **Explique chaque mot nouveau** la première fois.
6. **Prévois les pannes courantes :** le message d'erreur, et le remède.
7. **Dis comment revenir en arrière.**

## Le format

```
# <Ce qu'on installe>

À QUOI ÇA SERT : ...
CE QU'IL TE FAUT AVANT : ...

1. Action.
   Tu dois voir : ...

SI ÇA COINCE : le message, le remède
POUR DÉSINSTALLER : ...
VÉRIFIÉ LE : date, version de l'outil, lien
```

## Les règles

- Jamais une commande que tu n'as pas vérifiée.
- Toute commande qui supprime, ou qui demande le mot de passe de l'ordinateur, est annoncée en clair avant.
- Jamais de script téléchargé et lancé d'une seule ligne sans dire ce qu'il fait.
- Le moins d'outils possible.
