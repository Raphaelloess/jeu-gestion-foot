---
name: fiche-de-test
description: Méthode de l'équipe Qualité pour écrire une fiche de test que Raphaël peut suivre sans savoir coder.
---

# Écrire une fiche de test pour Raphaël

Une fiche de test permet à Raphaël de constater par lui-même qu'une chose marche. Elle va dans `qualite/fiches-de-test/AAAA-MM-JJ-sujet.md`.

## Le format

```
# Test : <ce qu'on vérifie, en une phrase>

CE QUE ÇA PROUVE : ...

## Avant de commencer
Ce qui doit être installé ou ouvert. Une ligne par chose.

## Étapes
1. Une action par étape : une commande à copier, ou un clic précis.
   Tu dois voir : ...
2. ...
   Tu dois voir : ...

## Verdict
Ça marche si : ...
Ça ne marche pas si : ...

## Si quelque chose cloche
Copie le texte affiché à l'écran et donne-le au CEO, avec le numéro de l'étape.
```

## Les règles

- **Tu as suivi la fiche toi-même**, du début à la fin, avant de la rendre. Ce que tu écris sous « Tu dois voir » est ce que tu as vu.
- **Zéro mot de développeur** sans explication. « Ouvre le Terminal (l'application à l'écran noir) » plutôt que « lance un shell ».
- **Les commandes sont complètes et copiables**, une par bloc. Rien à modifier à la main.
- **Courte.** Tableau à cocher de 8 à 10 lignes au plus ; au-delà, deux tests. Les empreintes sont vérifiées par le CEO.
- **Chaque ligne existe** sur la vraie page (pas de case ou de calque absent, la console n'affiche pas les événements : dis d'ouvrir la page).
- Modèle à imiter : `qualite/fiches-de-test/2026-12-15-etape-2-tacler-dribbler.md`.
- **Un vrai verdict.** Raphaël doit pouvoir dire oui ou non sans interpréter.
- Dès que le jeu a un écran, préfère un test où l'on regarde le jeu à un test où l'on lit du texte.
