---
name: code-verifiable
description: Règles de l'équipe Technique pour écrire du code que Raphaël, qui ne code pas, peut lancer et vérifier lui-même.
---

# Écrire du code vérifiable

Raphaël ne lit pas le code. Il ne peut juger que ce qu'il lance et ce qu'il voit. Chaque morceau de code livré doit donc venir avec le moyen de constater qu'il marche.

## Avant de coder

1. Lis `technique/plan-technique.md`. S'il n'existe pas, arrête-toi et dis-le.
2. Lis la spécification dans `specs/`. Sans spécification, réclame-la : tu ne devines pas les règles du jeu.
3. Regarde le code voisin et suis ses habitudes.

## Pendant

- **Petites étapes.** Chaque étape se termine par quelque chose qui se lance et montre un résultat.
- **Un test par règle.** Chaque règle numérotée de la spécification (R1, R2…) a son test automatique, qui porte son numéro.
- **Aucun chiffre de réglage dans le code.** Les valeurs d'équilibrage vivent dans des fichiers de données que l'Équilibreur peut modifier sans toi.
- **Le hasard passe par la graine.** Même graine, même résultat, toujours.
- **La simulation ignore l'affichage.** Rien dans la simulation ne dépend d'un écran.
- **Le match produit le résultat.** Jamais de score décidé d'avance puis habillé.
- **Commentaires en français**, qui disent pourquoi, pas ce que fait la ligne.
- **Pas de faux-semblant.** Une fonction pas finie le dit clairement et fait échouer son test. Pas de valeur en dur qui fait croire que ça marche.

## Avant de rendre

1. Lance tous les tests. Colle le résultat réel dans ton rapport.
2. Lance la commande de démonstration toi-même et note ce qu'elle affiche.
3. Si quelque chose échoue, dis-le. Un échec annoncé vaut mieux qu'une réussite inventée.
4. **Lance chaque « Exemple » affiché par un message d'erreur, et chaque commande citée dans le LISEZMOI.** Ils doivent marcher tels quels et répondre ce que le texte annonce. 

5. **Un réglage qui change** : récris dans la même tâche toute description (LISEZMOI, situations, commentaires) qui en dépend.
6. **Chaque règle a son interrupteur** ; interrupteur coupé = empreintes d'avant (graine 42 et 18). Annonce tout module touché hors de ta ligne du plan.
7. **Une boucle de rétroaction avec un critère oui/non** (« vérifie bien » ne sert à rien) : lance, compare la vraie sortie à ce que la spec annonce, corrige, puis rends.

## Dans ton rapport, la partie COMMENT VÉRIFIER

```
Commande à copier : ...
Ce que tu dois voir : ...
Si tu vois autre chose : copie le message et donne-le au CEO.
```
