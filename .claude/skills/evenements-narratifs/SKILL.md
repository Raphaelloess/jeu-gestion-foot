---
name: evenements-narratifs
description: Méthode de l'équipe Conception pour spécifier les histoires qui émergent du monde simulé - déclencheurs réels, mémoire, mise en récit.
---

# Spécifier une histoire émergente

Le jeu n'écrit pas d'histoire à l'avance. Il **reconnaît** celles qui se produisent dans la simulation et les fait remarquer au joueur.

## La méthode

1. **Pars d'un fait simulé :** une série de victoires, un jeune qui explose, un ancien joueur retrouvé en face.
2. **Écris le déclencheur** comme une condition sur des événements réellement simulés, qu'on peut tester.
3. **Dis qui en parle :** un média, les supporters, un membre du staff, le président.
4. **Dis ce que ça change,** s'il y a un effet : toujours par un mécanisme existant (attentes, pression, relation), jamais par un résultat forcé.
5. **Dis ce dont le monde se souvient,** et combien de temps.
6. **Commande les phrases** à `design-redacteur`.

## Le format

```
## <Histoire>
DÉCLENCHEUR : la condition, sur des événements simulés
FRÉQUENCE ATTENDUE : rare / parfois / souvent
QUI EN PARLE : ...
EFFET : aucun, ou le mécanisme touché
MÉMOIRE : ce qui est retenu, et combien de temps
TEXTES À ÉCRIRE : les situations pour le rédacteur
```

## Les règles

- Une histoire ne force jamais un résultat de match.
- Pas de scénario écrit d'avance.
- Une histoire trop fréquente n'en est plus une : vérifie sa fréquence en simulation.
