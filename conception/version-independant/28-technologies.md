# 28. Technologies

Les choix techniques visent une seule chose : qu'une personne puisse tout tester et tout corriger.

| Besoin | Choix |
| --- | --- |
| Simulation | Une bibliothèque séparée de l'affichage, qui tourne seule en ligne de commande |
| Interface | Un moteur de jeu généraliste, utilisé pour ses outils d'interface |
| Tests | Des milliers de saisons simulées chaque nuit, avec alertes sur les dérives |
| Décisions des joueurs et des clubs | Fonctions d'utilité écrites à la main, sans apprentissage automatique |
| Textes | Gabarits à variables, dans des fichiers éditables |
| Graphismes | Deux dimensions minimalistes, portraits par calques, icônes |
| Son | Quelques boucles d'ambiance de stade |
| Données et sauvegardes | Fichiers ou base embarquée, sauvegarde compressée |

### Ordre de construction

1. Générateur de monde, calcul rapide des matchs et boucle de saison : une version jouable en texte au bout de quelques mois.
2. Prototype du moteur de match en parallèle, avec une date limite pour choisir entre les agents et le plan de repli.
3. Éditeur tactique au niveau simple, puis intermédiaire.
4. Recrutement à fourchettes et transferts.
5. Vestiaire, promesses et incidents.
6. Entraînement, médecine, finances, président.
7. Synthèses de l'analyste et tableaux de bord prêts.
8. Médias, supporters, histoire.
9. Accès anticipé, puis éditeur tactique expert, atelier d'analyse libre, marché avancé, sélectionneur jouable, zones d'ombre et outils de modification.

### Les trois pièges

1. Le moteur de match sans fin : il faut lui fixer un budget de temps et s'y tenir.
2. La tentation de la base réelle : elle coûte plus cher à tenir à jour que tout le reste du jeu.
3. Le mode sans chiffres mal réglé : sans tests réguliers avec de vrais joueurs, il frustre au lieu d'intriguer.
