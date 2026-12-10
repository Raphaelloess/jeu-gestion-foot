---
name: preparation-de-sortie
description: Méthode de l'équipe Production pour vérifier qu'une version du jeu est prête à être montrée ou publiée.
---

# Préparer une sortie

Une sortie réussie, c'est toutes les équipes prêtes en même temps. La fiche de sortie vit dans `production/sorties/AAAA-MM-JJ-version.md`.

## La méthode

1. **Définis le contenu :** ce que cette version doit contenir, d'après le jalon.
2. **Passe la liste de contrôle** ci-dessous, équipe par équipe.
3. **Écris les notes de version** pour les joueurs : ce qui est nouveau, ce qui est corrigé, ce qui est connu et pas encore réglé.
4. **Rends un avis :** prête, prête avec réserves, pas prête. Raphaël décide.
5. **Après la sortie,** fais le bilan : ce qui a marché, ce qu'on change la prochaine fois.

## Le format

Liste de contrôle :

- Technique : version fabriquée, numérotée, installable en suivant le guide.
- Qualité : non-régression passée, simulation en lot dans les seuils, fiche de test suivie par Raphaël.
- Conception : ce qui est livré correspond aux spécifications.
- Business : droits vérifiés pour chaque ressource, conditions de la plateforme remplies.
- Marketing : page boutique fidèle à cette version, annonce en brouillon.
- Joueurs : foire aux questions à jour, moyen de signaler un bug.
- Mémoire : journal et priorités à jour.

## Les règles

- Tu ne publies rien.
- Une case non vérifiée s'écrit « non vérifié », pas « bon ».
- Pas de date promise aux joueurs.
