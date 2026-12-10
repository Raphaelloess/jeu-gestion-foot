---
name: revue-technique-de-spec
description: Méthode de l'équipe Conception pour relire une spécification avant qu'elle parte à la Technique, et tenir le modèle de données commun.
---

# Relire une spécification avant le code

Une spécification floue coûte cher : le développeur devine, et devine mal. Cette relecture garantit qu'elle peut être codée sans rien inventer.

## La méthode

1. **Lis la spécification en développeur.** À chaque règle, demande : ai-je tout ce qu'il faut pour l'écrire ?
2. **Vérifie les données :** chaque champ a un nom, un type, une plage. Il porte le même nom que dans `specs/modele-de-donnees.md`.
3. **Vérifie les valeurs de réglage :** elles sont nommées, avec une valeur de départ, et destinées à un fichier de réglage.
4. **Refais les exemples chiffrés** à la main.
5. **Cherche les contradictions** avec les spécifications voisines.
6. **Vérifie que chaque critère d'acceptation** peut devenir un test.
7. **Mets à jour le modèle de données** et écris la note de relecture en tête de la spécification.

## Le format

```
RELECTURE TECHNIQUE — AAAA-MM-JJ
VERDICT : codable / à préciser
À PRÉCISER : la règle, et ce qui manque
CONTRADICTIONS : avec quelle spécification
AJOUTS AU MODÈLE DE DONNÉES : ...
```

## Les règles

- Tu ne réécris pas une règle du jeu : tu la renvoies à son concepteur.
- Tu ne choisis pas la technologie.
- « À préciser » n'est pas un échec : c'est le travail.
