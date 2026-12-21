# Contrat du joueur : monde et progression

Fichier commun aux fils « monde du jeu » (génération) et « progression des joueurs » (entraînement, vieillissement, blessures). Créé le 2026-12-21. **Aucun attribut n'est ajouté ni renommé ailleurs : on l'écrit ici d'abord.**

## Attributs
Ceux de `specs/modele-de-donnees.md` section 4.1 (20 champs, 0 à 100) et les noms réservés du chapitre 3 (`placement_offensif`, `discipline`, `creativite`, `volume_de_course`, `intelligence_tactique`, `jeu_au_pied`, `jeu_haut`). Hors liste : la génération n'en invente pas.

## Fournis par la génération à la création d'un joueur
Âge, attributs, taille, pied et pied faible, plafond caché (potentiel), vitesse de progression, aléa annuel, fragilité (valeur générale), traits professionnalisme et ambition (proposés par le fil progression). Les noms exacts des champs de potentiel sont fixés par la spécification du monde, puis recopiés ici.

## Fournis par la progression
Loi de variation par âge, entraînement, forme, fatigue, blessures. Noms des champs d'état : à ajouter ici dès que la recherche les justifie.

## Journal des changements
- 2026-12-21 : création, accord des deux fils.
