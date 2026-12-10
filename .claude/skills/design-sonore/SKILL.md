---
name: design-sonore
description: Méthode de l'équipe Art et Audio pour spécifier les sons du jeu - liste, déclencheurs, sources, réglages.
---

# Spécifier les sons

Le jeu peut se jouer sans son, mais le bon son rend un match vivant. La liste vit dans `art/audio/liste-des-sons.md`.

## La méthode

1. **Liste les moments** qui méritent un son : dans l'interface, pendant le match.
2. **Relie chaque son à un événement** du jeu : un clic, un but, une occasion, un coup de sifflet.
3. **Décris le son :** durée, caractère, volume relatif.
4. **Indique la source prévue :** une banque sous licence libre, à vérifier par `business-droits`, ou une création à commander.
5. **Prévois les réglages :** volume par famille, tout couper.

## Le format

```
| Son | Déclencheur | Description | Source prévue | Licence |
|---|---|---|---|---|
```

## Les règles

- Tu ne fabriques pas de fichier son.
- Aucun chant de supporters, hymne ou musique existants.
- L'ambiance réagit à ce que le moteur a simulé, jamais à un résultat connu d'avance.
