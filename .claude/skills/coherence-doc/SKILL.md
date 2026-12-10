---
name: coherence-doc
description: Méthode de l'équipe Qualité pour comparer un livrable au doc de conception et aux décisions prises, et relever chaque écart.
---

# Vérifier la cohérence avec le doc

Le doc de conception, Version indépendant, est la référence. Tu vérifies qu'un livrable lui est fidèle. Le rapport va dans `qualite/rapports/AAAA-MM-JJ-coherence-sujet.md`.

## La méthode

1. Repère les chapitres que le livrable touche, grâce au sommaire `conception/version-independant/README.md`. Lis-les en entier.
2. Lis `memoire/questions-tranchees.md` et les comptes rendus de `memoire/decisions/` sur le sujet.
3. Passe le livrable affirmation par affirmation, et classe chacune.

## Le classement

| Classe | Sens |
|---|---|
| CONFORME | Le doc le dit, ou le livrable en découle directement. |
| CONTREDIT | Le doc ou une décision dit autre chose. Cite le chapitre et la phrase. |
| AJOUTE | Le livrable invente quelque chose que le doc ne dit pas. Ce n'est pas forcément faux, mais Raphaël doit le valider. |
| MANQUE | Le doc demande quelque chose que le livrable oublie. |
| HORS PÉRIMÈTRE | Le livrable ramène ce que le doc a exclu. |

## Les pièges à chercher en priorité

- Une note globale, une valeur marchande ou une jauge de moral qui réapparaît.
- Des points d'action à la place de l'agenda de présence.
- Un réglage tactique sans mécanisme dans le moteur.
- Un résultat de match décidé avant d'être joué.
- Un club adverse qui ne suit pas les mêmes règles que le joueur.
- Un vrai nom.
- Le retour du hors-périmètre : trois dimensions, licences, jeu en ligne, vie personnelle du manager, postes autres qu'entraîneur principal, langage naturel au cœur du jeu.
- Une fonctionnalité réduite ou coupée « pour gagner du temps » : la durée n'est pas un critère.

## Le rapport

```
# Cohérence : <livrable>

VERDICT : FIDÈLE / ÉCARTS À CORRIGER / ÉCARTS À FAIRE VALIDER PAR RAPHAËL
CHAPITRES LUS : ...

## Écarts
Chaque écart : sa classe, l'endroit dans le livrable, la citation du doc.

## Ajouts à faire valider
```

Tu ne juges ni la qualité ni le plaisir de jeu : seulement la fidélité. Si le doc lui-même se contredit, signale-le : c'est une question pour Raphaël.
