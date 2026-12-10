# Questions ouvertes

Le registre de ce qui n'est pas encore décidé ou pas encore vérifié. Quand une question est tranchée, elle quitte ce fichier pour `memoire/questions-tranchees.md`.

## À décider

| Question | Ouverte le | Comment la trancher |
|---|---|---|
| Quel objectif à 12 mois ? | 2026-12-10 | `/board` |
| Godot pour les vrais écrans du jeu : confirmé ou non ? | 2026-12-10 | Un essai de raccordement entre la simulation en .NET et Godot, après le verdict sur le moteur de match |
| Quel prix, en accès anticipé puis en version finale ? | 2026-12-10 | Mission Finances (étude de prix), puis `/board` |
| Quelles plateformes de distribution ? | 2026-12-10 | Mission Finances, puis `/board` |

## Hypothèses à vérifier

| Hypothèse | Notée le | Comment la vérifier |
|---|---|---|
| Un projet de cette taille peut être construit par Claude qui code et Raphaël qui teste, sans développeur. | 2026-12-10 | Un premier prototype jouable, vérifié par Raphaël avec une fiche de test |
| Les passionnés de gestion acceptent un jeu sans chiffres affichés. | 2026-12-10 | Mission Marketing (veille), puis tests de joueurs sur maquette |
| Un moteur de match à vingt-deux agents peut être équilibré par quelqu'un qui ne lit pas le code. | 2026-12-10 | Le prototype du moteur et une première simulation en lot |

## Points à valider par Raphaël

Les points que les agents ont rencontrés et que le doc ne tranche pas.

- **Chiffres exacts en option ?** Le chapitre 1 pose « aucune vérité affichée », et le chapitre 25 prévoit trois niveaux d'information, dont « chiffres exacts pour ceux qui les préfèrent ». Les deux sont dans le doc. À confirmer : l'option reste-t-elle, et les mots sont-ils bien le réglage par défaut ? (relevé le 2026-12-10, `qualite/rapports/2026-12-10-coherence-contexte-jeu.md`)
- **La chaîne chef → sous-agent sur ton ordinateur.** Dans le cloud, le chef rend son plan et le CEO lance les sous-agents. À essayer une fois dans Claude Code sur le Mac pour savoir si le chef peut y lancer son équipe lui-même.

### Le garde-fou du board (2026-12-10)

- **« Moins de cinq tests décidables : retour au board » : quelle lecture ?** 23 tests écrits ; 4 seulement sur des repères chiffrés solides (3 indicateurs) ; 9 tests de sens appuyés par une source. Le Game Director compte les tests de sens (franchi) ; la lecture stricte ne compte que les chiffrés (pas franchi). Détail : `memoire/missions/2026-12-10-tests-et-spec-etapes-1-2.md`.

### Les cinq choix de jeu de la spécification des étapes 1 et 2 (2026-12-10)

Triés par le Game Director. Proposition à chaque fois : oui. Tant que Raphaël ne dit rien, l'équipe avance avec ces propositions ; rien n'est codé, tout est révisable.

1. Les consignes d'équipe (hauteur du bloc, compacité, jeu court ou long, tirs de loin) agissent dès le prototype.
2. Un match du prototype dure 56 minutes fixes de ballon en jeu, plutôt que 90 minutes d'horloge.
3. Le jeu s'arrête déjà (faute sur tacle, touche, six mètres, coup franc), sans corner, penalty ni carton.
4. Les tests chiffrés n'entrent dans la règle des trois cycles qu'à l'étape 2 (à l'étape 1, un ballon tenu ne peut pas être pris).
5. Le test à l'œil (regarder un match en pastilles et dire si cela ressemble à du football) est gardé à côté du tableau, hors compte.

Choix de construction pris par l'équipe, notés dans la spécification (`specs/moteur-de-match/01-etapes-1-2.md`, section « À VALIDER PAR RAPHAËL », points 8 à 23) et dans la liste des tests (conventions M1 à M10) : révisables, à valider en bloc. Parmi eux : la définition d'un duel, la possession comptée en temps, dix attributs de joueur que le chapitre 3 ne nomme pas, le freinage des joueurs, la « ligne du milieu », 1 000 matchs par lot.

### Sur le plan technique (2026-12-10)

- **Le repli garde la même porte, pas les mêmes positions.** En cas de repli vers le moteur par zones, la visionneuse en pastilles serait à réécrire, les mesures de positions seraient perdues et 7 tests sur 23 tomberaient. Le garde-fou du board (« même interface ») n'est tenu qu'en partie. À accepter tel quel, ou à repasser au board.
- **Le socle en parallèle des derniers préalables ?** L'Architecte garde l'ordre décidé (préalables d'abord). Sans objet si Raphaël valide la suite.
- **Le compteur de cycles** : tenu par la Qualité dans `qualite/cycles-de-correction.md` ; « sans test vert supplémentaire » compris comme « sans battre le record de tests verts ». À confirmer.
- **Le Mac de Raphaël** : version de macOS et puce (Apple ou Intel). Demandé le 2026-12-10, pas encore de réponse. Le guide fait vérifier cela en quatre étapes, sans rien installer.
- **GitHub Desktop** pour récupérer le projet sur le Mac (application gratuite, en anglais) : proposé par le guide, à valider.
- **Les liens que la Qualité n'a pas pu ouvrir** : les ouvrir soi-même (listes à la fin des rapports de `qualite/rapports/`), ou autoriser les sites dans les réglages de l'environnement du projet.

### Sur les repères du football réel (2026-12-10)

- Un repère « à vérifier » ne compte pas parmi les indicateurs établis (hypothèse du chef de la recherche, appliquée par la liste des tests).
- Niveau de référence : les premières divisions.
- Rien n'est établi sur les duels : à reprendre par la Recherche football avant de juger l'étape 2 (demande du chef : les duels aériens).
