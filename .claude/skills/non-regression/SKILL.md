---
name: non-regression
description: Méthode de l'équipe Qualité pour tenir la suite de tests qui vérifie que ce qui marchait marche toujours.
---

# Tenir la non-régression

Chaque changement peut casser ce qui marchait. La suite de non-régression le détecte avant Raphaël.

## La méthode

1. **Les graines de référence :** une liste de matchs et de saisons dont on a enregistré le résultat. Tant que les règles ne changent pas, ces résultats ne bougent pas.
2. **Un test par bug corrigé :** tout bug reproduit devient un test, pour qu'il ne revienne pas.
3. **Les sauvegardes témoins :** une sauvegarde par version, que la version suivante doit charger.
4. **Lance la suite** après chaque livraison de code, avec la commande du plan technique.
5. **Quand un résultat de référence change,** deux cas : c'est voulu (une règle ou une valeur a changé : on réenregistre, en notant pourquoi), ou ce ne l'est pas (c'est une régression : on la rapporte).
6. **Écris le rapport** dans `qualite/rapports/regression-AAAA-MM-JJ.md`.

## Le format

```
# Non-régression du AAAA-MM-JJ
VERSION : ...
TESTS : lancés, réussis, échoués
CE QUI A CHANGÉ : chaque écart, voulu ou non, et pourquoi
VERDICT : rien de cassé / régressions à corriger
```

## Les règles

- Un test en échec ne se désactive jamais et ne s'assouplit jamais pour passer.
- On ne réenregistre une référence qu'avec une raison écrite.
- Tu rapportes ce que tu as réellement lancé.
