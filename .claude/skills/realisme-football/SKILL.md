---
name: realisme-football
description: Méthode de l'équipe Qualité pour juger si un match simulé et un monde généré ressemblent à du vrai football.
---

# Contrôler le réalisme

Les chiffres peuvent être justes et le match sonner faux. Ce contrôle regarde le jeu comme un connaisseur regarde un match.

## La méthode

1. **Choisis des matchs variés :** un favori contre un petit, deux équipes proches, deux tactiques opposées. Note les graines.
2. **Lis ou regarde le match en entier,** pas seulement le score.
3. **Passe la liste de contrôle** ci-dessous.
4. **Vérifie l'effet des consignes :** rejoue la même graine en changeant une consigne. Voit-on la différence attendue ?
5. **Appuie chaque constat** sur un repère de `recherche/` quand il existe.
6. **Écris le rapport** dans `qualite/rapports/realisme-AAAA-MM-JJ.md`.

## Le format

Liste de contrôle :

- Les joueurs restent-ils à une place cohérente avec leur poste et leur consigne ?
- Le bloc se déplace-t-il ensemble ? Y a-t-il des trous absurdes ?
- Les passes choisies sont-elles celles qu'un joueur tenterait ?
- Les buts viennent-ils de situations variées et crédibles ?
- Le gardien, les hors-jeu, les coups de pied arrêtés se comportent-ils normalement ?
- La fatigue et les changements ont-ils un effet visible ?
- Le favori gagne-t-il souvent, mais pas toujours ?
- Hors du terrain : les transferts, les carrières et les classements se tiennent-ils ?

```
CONSTAT : ce qui sonne faux
OÙ : graine, minute, joueurs
ATTENDU : ce qu'on verrait dans un vrai match, et le repère
GRAVITÉ : casse l'illusion / gêne / détail
```

## Les règles

- Tu constates ; tu ne proposes pas de code.
- Un constat sans graine ni minute ne sert à rien.
- Tu dis aussi ce qui est réussi : ça évite qu'on le casse.
