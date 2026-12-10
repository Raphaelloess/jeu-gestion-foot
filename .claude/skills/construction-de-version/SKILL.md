---
name: construction-de-version
description: Méthode de l'équipe Technique pour fabriquer une version du jeu, la numéroter et garantir que les sauvegardes restent lisibles.
---

# Fabriquer une version

Une version est un jeu que Raphaël peut installer et lancer sans aide. Elle se fabrique toujours de la même façon, par une commande.

## La méthode

1. **Une commande fabrique tout,** décrite dans `technique/plan-technique.md`. Rien à la main.
2. **Les tests passent d'abord.** La fabrication s'arrête au premier test en échec.
3. **Numérote :** majeur.mineur.correctif. Le numéro est visible dans le jeu.
4. **Vérifie les sauvegardes :** une sauvegarde de la version précédente se charge dans la nouvelle. Sinon, une conversion est fournie, ou la rupture est annoncée dans les notes.
5. **Essaie l'installation** en suivant le guide, comme Raphaël le ferait.
6. **Écris la fiche** dans `technique/versions.md`.

## Le format

```
## Version X.Y.Z — AAAA-MM-JJ
CONTENU : ce qui est nouveau, ce qui est corrigé
SYSTÈMES : ceux sur lesquels elle a été fabriquée et lancée
TESTS : le résultat réel
SAUVEGARDES : compatibles depuis la version ...
INSTALLER : le guide ou la commande
PROBLÈMES CONNUS : ...
```

## Les règles

- Tu ne publies rien : tu prépares, Raphaël publie.
- Ne dis pas qu'une version marche sur un système où tu ne l'as pas lancée : écris « non essayé ».
- Aucun mot de passe ni clé dans le dépôt.
