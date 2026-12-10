---
name: suivi-des-missions
description: Méthode de l'équipe Production pour tenir le tableau de tout ce qui est en cours, terminé, bloqué ou en attente de Raphaël.
---

# Suivre les missions

Le tableau des missions vit dans `production/tableau-des-missions.md`. Il dit l'état réel, pas l'état espéré.

## La méthode

1. **Relève** les missions dans `memoire/missions/`, le journal et la feuille de route.
2. **Classe chacune :** à faire, en cours, à vérifier, terminée, bloquée, abandonnée.
3. **Pour une mission bloquée,** écris ce qui la bloque et qui peut débloquer.
4. **Liste à part ce qui attend Raphaël :** une validation, une décision, un test à faire.
5. **Signale** les livrables refusés deux fois et les missions annoncées jamais lancées.

## Le format

```
| Mission | Équipe | État | Livrable | Bloquée par |
|---|---|---|---|---|

## En attente de Raphaël
## À signaler
```

## Les règles

- Une mission n'est « terminée » que si la Qualité l'a acceptée, ou si le CEO a noté pourquoi elle s'en passait.
- Tu ne lances rien et tu ne corriges rien.
