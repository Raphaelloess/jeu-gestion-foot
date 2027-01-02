# Contexte du jeu

Ce fichier est la mémoire commune du board : chaque membre le lit avant de donner son avis.

- **Source :** le doc « Le jeu de gestion de football parfait — document de conception » (https://claude.ai/artifact/5V1ZKbmy7J513SvdLygCz8), onglet **Version indépendant**, lu le 2026-12-10. Raphaël a confirmé le même jour que c'est cette version qui est à construire, pas le jeu idéal de l'autre onglet.
- **Détail complet :** `conception/version-independant/`, un fichier par chapitre (sommaire dans son `README.md`). À consulter par chapitre quand un sujet l'exige ; ne pas tout lire.
- Les sections Équipe, Projet, Joueur visé et Modèle économique ont été complétées par Raphaël le 2026-12-10. Ce qui reste « À DÉCIDER » est un sujet possible pour le board.

## Le jeu en une phrase

Une simulation de gestion de club de foot sur ordinateur, dans un monde fictif, pensée pour être terminée par une à trois personnes, et bâtie sur deux piliers : une tactique profonde que le moteur de match exécute réellement, et un marché des joueurs fondé sur l'information imparfaite.

## Ce que fait le joueur

Il est entraîneur principal, et rien d'autre. Il construit sa tactique, dirige les séances, recrute, négocie les transferts et les contrats, gère son vestiaire et rend des comptes à un président.

- **Carrière :** choisir un club, ou débuter sans poste et postuler en bas de la pyramide. Licenciement, chômage, offres, retraite, puis nouveau personnage dans le même monde.
- **Agenda de présence :** chaque demi-journée, il est à un seul endroit. Ce qu'il voit lui-même est fiable ; le reste lui arrive par son staff, au niveau du staff. Il n'y a pas de points d'action.
- **Embauche :** un entretien dont les réponses deviennent des engagements que le président vérifiera.
- **Pas de condition de victoire.**

## Ce qui le rend différent

- **Aucune vérité affichée.** Pas de note globale, pas d'attributs exacts : des mots et des fourchettes, signés par le membre du staff qui les estime. Trois niveaux d'information au choix (mots, fourchettes, chiffres exacts).
- **Tactique en six couches**, de la philosophie de jeu (cinq axes) jusqu'aux circuits de passes. Chaque réglage correspond à un mécanisme du moteur. Aucune tactique toute faite n'est fournie. Un budget de complexité garde un plan simple compétitif.
- **Moteur de match à vingt-deux agents, en deux dimensions.** Le match produit le résultat, jamais l'inverse. C'est le chantier le plus lourd : près de la moitié du temps de développement.
- **Marché sans valeur marchande.** Chaque club calcule son propre prix à partir de ce qu'il croit savoir. Le marché se trompe de façon systématique, et ces erreurs s'exploitent.
- **Recrutement = information contre temps.** Six niveaux de connaissance d'un joueur, une connaissance qui vieillit.
- **Symétrie :** les clubs adverses suivent les mêmes règles, les mêmes budgets, la même information imparfaite.
- **Vestiaire sans jauge :** on constate les problèmes à des signes. Les promesses engagent.
- **Analyse ouverte mais jamais obligatoire :** plus de deux cents mesures tirées d'événements réellement simulés ; le jeu est équilibré pour qui n'ouvre jamais le centre d'analyse.

## Plateforme et format

- Ordinateur d'abord, sous les trois grands systèmes. Tablette plus tard. Pas de console à la sortie.
- Solo. Multijoueur local à tour de rôle. Pas de jeu en ligne.
- Modes : carrière, création de club, cinq à dix défis, banc d'essai tactique, laboratoire de simulation en lot, observateur.
- Une saison se joue en huit à vingt heures.
- Interface classique : boîte de messages comme fil conducteur, écrans effectif, tactique, entraînement, recrutement, finances, club.

## Le monde

- Fictif et généré à partir d'une graine : un à huit pays, 200 à 400 clubs, 8 000 à 15 000 joueurs.
- Vingt saisons d'histoire simulées avant le début de la partie.
- Moteur complet pour le championnat du joueur, calcul rapide calibré pour le reste.
- **Aucune licence**, aucune base réelle fournie. Fichiers ouverts, éditeur intégré, partage par l'atelier de la plateforme de distribution : c'est la communauté qui renomme.

## Joueur visé

Le même public que les grands jeux de gestion de foot sur PC (type Football Manager), mais plus précisément **les vrais passionnés de gestion et de tactique** : ceux qui veulent régler leur jeu au millimètre et acceptent un jeu exigeant, sans chiffres affichés. Pas le joueur occasionnel.

## Modèle économique envisagé

- **Décidé :** un jeu PC **payant** (achat). Pas de free-to-play, pas d'achats intégrés pour gagner.
- Sortie en **accès anticipé**, puis livraison par paliers (doc).
- **À DÉCIDER :** le prix, et les plateformes de distribution (voir `memoire/questions-ouvertes.md`).

## Équipe et moyens

- Hypothèse du doc : une à trois personnes, trois à six ans de travail selon la taille de l'équipe, aucun budget de licence.
- Règle de tri : chaque système doit pouvoir être écrit, équilibré et maintenu par une seule personne.
- **Réalité au 2026-12-10 :** Raphaël est **seul**. Il peut y consacrer **5 à 7 heures par jour**. **Il ne sait pas coder** : le code sera écrit par Claude (Claude Code), Raphaël dirige, teste et décide. Budget : **200 à 300 € par mois**, outils compris ; le forfait Claude est à part (décision du 2027-01-02).
- **Son ordinateur :** un Mac à puce Apple (fichiers Arm64), sous macOS 27.2 (donné le 2026-12-10). Technologies validées : C# sur .NET 10.
- **La durée de développement n'est pas une contrainte** (décision de Raphaël, 2026-12-10) : on verra quand ce sera fini. Elle ne sert pas d'argument pour couper ou réduire une fonctionnalité.

## Où en est le projet

Au 2026-12-10 : **seulement le doc de conception.** Aucun code, aucun moteur de jeu choisi, aucun prototype.

Choix techniques arrêtés dans le doc :

- Simulation dans une bibliothèque séparée de l'affichage, qui tourne seule en ligne de commande.
- Interface dans un moteur de jeu généraliste (non nommé).
- Décisions des joueurs et des clubs par fonctions d'utilité écrites à la main, sans apprentissage automatique.
- Textes par gabarits à variables. Deux dimensions minimalistes, portraits par calques.
- Des milliers de saisons simulées chaque nuit, avec alertes sur les dérives.

Ordre de construction prévu :

1. Générateur de monde, calcul rapide des matchs, boucle de saison : une version jouable en texte au bout de quelques mois.
2. Prototype du moteur de match en parallèle, avec une date limite pour choisir entre les agents et le plan de repli.
3. Éditeur tactique simple, puis intermédiaire.
4. Recrutement à fourchettes et transferts.
5. Vestiaire, promesses, incidents.
6. Entraînement, médecine, finances, président.
7. Synthèses de l'analyste et tableaux de bord.
8. Médias, supporters, histoire.
9. Accès anticipé, puis éditeur expert, atelier d'analyse libre, marché avancé, sélectionneur jouable, zones d'ombre, outils de modification.

## Contraintes et points sensibles

Les trois pièges nommés par le doc :

- **Le moteur de match sans fin :** lui fixer un budget de temps et s'y tenir.
- **La tentation de la base réelle :** elle coûte plus cher à tenir à jour que tout le reste du jeu.
- **Le mode sans chiffres mal réglé :** sans tests réguliers avec de vrais joueurs, il frustre au lieu d'intriguer.

Hors périmètre, par décision : le langage naturel au cœur du jeu, la trois dimensions, les licences, le journal causal, le jeu en ligne, la vie personnelle du manager, les postes autres qu'entraîneur principal, les consoles à la sortie.

Aucun chapitre n'est allégé pour financer les deux piliers : ce choix se paie en durée de développement.

## Critère de réussite du jeu

Des scripts simulent des milliers de saisons et vérifient que buts, cartons, blessures, classements et montants de transferts restent plausibles. Stabilité vérifiée sur cinquante ans. Les résultats de ces tests sont publiés avec chaque version.

## Objectif à 12 mois

**À DÉCIDER** (voir `memoire/questions-ouvertes.md`). Raphaël n'a pas encore d'objectif : bon sujet pour un premier board.

## Décisions prises

Elles sont dans `memoire/questions-tranchees.md`. Ce qui reste à décider est dans `memoire/questions-ouvertes.md`.
