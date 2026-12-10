---
name: audit-de-memoire
description: Méthode de l'équipe Opérations pour contrôler que le second cerveau est à jour, cohérent et sans doublon.
---

# Auditer la mémoire

Une mémoire fausse est pire que pas de mémoire : tous les agents s'y fient. L'audit va dans `memoire/audits/AAAA-MM-JJ.md`.

## La méthode

1. **Relis le protocole** (`memoire/protocole-mise-a-jour.md`).
2. **Journal :** l'historique du dépôt montre-t-il des jours de travail sans entrée ?
3. **Décisions :** chaque décision du journal et des comptes rendus est-elle dans `questions-tranchees.md` ? Une question tranchée traîne-t-elle encore dans `questions-ouvertes.md` ?
4. **Priorités :** correspondent-elles aux dernières missions ?
5. **Contexte :** `contexte-jeu.md` décrit-il encore l'état réel ?
6. **Contradictions :** deux fichiers disent-ils l'inverse ? L'organigramme liste-t-il bien les agents et les skills qui existent ?
7. **Poids :** un fichier est-il devenu trop long pour être lu avant d'agir ?

## Le format

```
# Audit de la mémoire — AAAA-MM-JJ

VERDICT : à jour / écarts mineurs / écarts gênants
## Écarts
Chaque écart : le fichier, ce qui est écrit, ce qui est vrai, la correction proposée.
## Fichiers à alléger ou à découper
```

## Les règles

- Tu ne corriges pas : tu proposes au CEO.
- Le journal ne se réécrit pas : une erreur s'y corrige par une nouvelle entrée.
- Tu n'écris que dans `memoire/audits/`.
