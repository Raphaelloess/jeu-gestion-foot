# Contrat du joueur : monde et progression

Fichier commun aux fils « monde du jeu » (génération) et « progression des joueurs » (entraînement, vieillissement, blessures). Créé le 2026-12-21. **Aucun attribut n'est ajouté ni renommé ailleurs : on l'écrit ici d'abord.**

## Attributs
Ceux de `specs/modele-de-donnees.md` section 4.1 (20 champs, 0 à 100) et les noms réservés du chapitre 3 (`placement_offensif`, `discipline`, `creativite`, `volume_de_course`, `intelligence_tactique`, `jeu_au_pied`, `jeu_haut`). Hors liste : la génération n'en invente pas.

## Fournis par la génération à la création d'un joueur
Âge, attributs, taille, pied et pied faible, plafond caché (potentiel), vitesse de progression, aléa annuel, fragilité (valeur générale), traits professionnalisme et ambition (proposés par le fil progression). Les noms exacts des champs de potentiel sont fixés par la spécification du monde, puis recopiés ici.

**Noms fixés par `01-generation-du-monde.md` (2026-12-21)** : `plafond` (20 à 99, même échelle que la moyenne des attributs clés du poste), `vitesse_progression` (0,6 à 1,4), `alea_annuel` (0,5 à 3, points par an), `fragilite` (5 à 95), `professionnalisme` et `ambition` (5 à 95, tirés N(50 ; 15) en attendant le fil progression), `poste_origine` (G, DC, LAT, MDEF, MC, MOFF, AIL, AC : sert à la génération, pas au moteur), `jeune` (groupe de 16 à 19 ans). Le plafond d'un joueur d'effectif de moins de 27 ans est `niveau + (27 − âge) × 1,8 × V` (V de 0 à 1) : courbe provisoire que le fil progression peut remplacer sans changer les noms. Les sept noms réservés du chapitre 3 ne sont pas générés.

## Fournis par la progression
Loi de variation par âge, entraînement, forme, fatigue, blessures. Noms des champs d'état : à ajouter ici dès que la recherche les justifie.

## Journal des changements
- 2026-12-21 : création, accord des deux fils.
