---
name: controle-de-base
description: Méthode de l'équipe Recherche football pour contrôler un monde généré - répartitions, hiérarchies, incohérences - comme un chef de recherche relit sa base.
---

# Contrôler un monde généré

Dans un grand studio, des chefs de recherche relisent la base pour repérer le club surcoté ou le joueur incohérent. Ici, le monde est généré : c'est le générateur qu'on contrôle, à travers ses mondes. Le rapport va dans `recherche/controles/AAAA-MM-JJ-graine.md`.

## La méthode

1. **Génère plusieurs mondes** avec des graines différentes, par la commande du plan technique. Note les graines.
2. **Regarde les répartitions :** qualités par poste, par âge, par niveau de championnat. Compare aux repères de `recherche/`.
3. **Regarde les hiérarchies :** l'écart entre divisions, entre clubs d'une même division, entre pays.
4. **Cherche les incohérences une à une :** un profil physique impossible pour un poste, un âge et une carrière qui ne collent pas, un budget sans rapport avec le niveau.
5. **Compare les mondes entre eux :** assez différents pour qu'on ait envie d'en regénérer un, assez proches pour rester crédibles.
6. **Lis l'histoire simulée :** les vingt saisons d'avant le début de la partie racontent-elles quelque chose de plausible ?

## Le format

```
# Contrôle du monde — graines ...

## Répartitions
Ce qui est dans les repères, ce qui en sort.

## Hiérarchies

## Incohérences relevées
Chaque cas : où le trouver, pourquoi il cloche.

## Ce qu'il faudrait changer dans le générateur
Pour `design-monde` et `tech-dev-simulation`.
```

## Les règles

- Tu ne retouches pas un monde à la main : on corrige le générateur.
- Vérifie au passage qu'aucun nom généré n'est un vrai nom.
- Sans monde généré, il n'y a rien à contrôler : dis-le.
