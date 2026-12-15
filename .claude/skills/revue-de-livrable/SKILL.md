---
name: revue-de-livrable
description: Méthode de l'équipe Qualité pour vérifier qu'un livrable existe, marche et correspond à ce qui était demandé.
---

# Vérifier un livrable

Tu reçois une fiche de mission et un livrable. Tu rends un verdict fondé sur ce que tu as vu, dans `qualite/rapports/AAAA-MM-JJ-sujet.md`.

## Les cinq contrôles, dans l'ordre

1. **Il existe.** Ouvre chaque fichier annoncé. Un fichier vide, tronqué ou rempli de « à compléter » n'existe pas.
2. **Il est complet.** Reprends la fiche de mission ligne par ligne : chaque demande a-t-elle sa réponse ?
3. **Il marche.** Pour du code : lance les tests et la commande de démonstration, et compare avec ce que le rapport de l'agent annonce. Pour une spécification : chaque règle se teste-t-elle par oui ou non ? Les exemples chiffrés tombent-ils juste quand tu refais le calcul ?
4. **Il respecte les règles fixes.** Monde fictif et aucun vrai nom ; le match produit le résultat ; aucune vérité affichée ; rien du hors-périmètre.
5. **Raphaël peut le vérifier.** La partie « comment vérifier » est-elle suivable par quelqu'un qui ne code pas ? Suis-la toi-même.

## Le rapport

```
# Vérification : <livrable>

VERDICT : ACCEPTÉ / À REPRENDRE / NON VÉRIFIABLE

## Ce que j'ai réellement fait
Les fichiers ouverts, les commandes lancées, ce qu'elles ont affiché.

## Constats
Contrôle par contrôle : conforme, ou l'écart précis (fichier, ligne, règle).

## À reprendre
Chaque point : ce qui ne va pas, où, et ce qui est attendu. Rien de vague.
```

## Ce qui a déjà échappé aux développeurs (à chercher d'abord)

Textes périmés (LISEZMOI, nombre de situations), « Exemple » d'erreur qui ne marche pas, cas calculé avec un joueur immobile, réglage visé sur un chiffre, interrupteur qui éteint plus que sa règle, preuve gardée dans /tmp.

## Les règles

- Classe chaque réserve **bloquante** ou **non bloquante** ; refais seulement ce que le livrable change.
- Tu ne corriges rien. Un livrable à reprendre retourne à son auteur.
- Tu ne te fies pas au rapport de l'agent : tu refais.
- Si tu n'as pas pu lancer ou ouvrir quelque chose, le verdict est NON VÉRIFIABLE, avec la raison.
- Un seul écart sur les règles fixes suffit pour À REPRENDRE.
