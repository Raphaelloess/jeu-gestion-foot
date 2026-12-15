---
name: simulation-en-lot
description: Méthode pour lancer des centaines de saisons simulées et vérifier que les chiffres du jeu restent crédibles. Utilisée par l'équipe Qualité et par l'Équilibreur.
---

# Simuler en lot et vérifier la plausibilité

Le critère de réussite du jeu est écrit dans le doc : des scripts simulent des milliers de saisons et vérifient que buts, cartons, blessures, classements et montants de transferts restent plausibles, avec une stabilité sur cinquante ans.

## La méthode

1. **Fixe les graines.** Une liste de graines écrite dans le rapport, pour que n'importe qui rejoue exactement la même simulation.
2. **Lance sans affichage**, avec la commande prévue par `technique/plan-technique.md`.
3. **Mesure**, par saison et en moyenne, les grandeurs du tableau ci-dessous.
4. **Compare aux seuils** de `specs/equilibrage/seuils.md`.
5. **Regarde la dérive** : les mêmes mesures à la saison 1, 10, 25 et 50.
6. **Écris le rapport** dans `qualite/rapports/simulation-AAAA-MM-JJ.md`.

## Ce qu'on mesure

| Grandeur | Ce qui alerte |
|---|---|
| Buts par match | une moyenne loin du foot réel, ou trop de scores fleuves |
| Répartition victoires à domicile, nuls, victoires à l'extérieur | un avantage du terrain absent ou écrasant |
| Cartons jaunes et rouges par match | des matchs sans faute, ou des hécatombes |
| Blessures par club et par saison | des effectifs décimés, ou jamais touchés |
| Écart de points entre le premier et le dernier | un championnat joué d'avance, ou une loterie |
| Nombre de champions différents sur vingt saisons | un seul club qui gagne tout, ou aucun grand club |
| Montants des transferts, année après année | une inflation ou un effondrement continus |
| Âge de pic et de déclin des joueurs | des carrières impossibles |
| Tactique la plus gagnante | une tactique qui domine toutes les autres |

Les seuils chiffrés ne sont pas dans ce skill : ils vivent dans `specs/equilibrage/seuils.md`, tenu par l'Équilibreur à partir de statistiques réelles sourcées. Si ce fichier n'existe pas, le premier travail est de l'écrire et de le faire valider.

## Le rapport

```
# Simulation du AAAA-MM-JJ

VERSION DU JEU : ...
GRAINES : ...
VOLUME : nombre de saisons et de matchs

## Résultats
Le tableau : grandeur, valeur mesurée, seuil, verdict.

## Alertes
Ce qui sort des seuils, avec une graine et une saison où on le voit.

## Dérive sur cinquante saisons
Ce qui bouge avec le temps.

## Propositions
Quelle valeur changer, dans quel fichier, et l'effet attendu.
```

## Les interdits

- Ne jamais corriger un chiffre en forçant le résultat d'un match : on change une valeur de réglage ou une règle, pas l'issue.
- Ne jamais rapporter une simulation que tu n'as pas lancée.
- Ne jamais changer plusieurs valeurs à la fois : on ne saurait plus laquelle a eu quel effet.

## Acquis du 10 au 15 décembre

- 100 matchs ≈ 1 h 45 (pas 1 300) : pour une règle, match 42 + 10 à 20 graines, comparaison appariée ; le lot complet pour un jalon seulement.
- Un chiffre anormal est un signal noté pour 2.6, jamais une cible ni une condition d'arrêt.
- Intervalle à 95 % avant de parler d'écart ; mesures de comportement (défenseurs dans le triangle) plutôt que de score.
