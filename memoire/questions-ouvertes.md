# Questions ouvertes

Le registre de ce qui n'est pas encore décidé ou pas encore vérifié. Quand une question est tranchée, elle quitte ce fichier pour `memoire/questions-tranchees.md`.

## À décider

| Question | Ouverte le | Comment la trancher |
|---|---|---|
| Quel objectif à 12 mois ? | 2026-12-10 | `/board` |
| Quelles technologies ? Proposition : option A, C# sur .NET 10 pour la simulation, page HTML pour la visionneuse, Godot à confirmer plus tard. | 2026-12-10 | Raphaël valide l'option A, ou demande un comité Technique. Note : `technique/decisions/2026-12-10-choix-des-technologies.md` |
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

### Sur le plan technique (2026-12-10)

- **Le socle avant ou après les repères et la liste des tests ?** L'ordre décidé met les préalables avant le socle. L'Architecte fait remarquer que le socle ne contient pas de football et pourrait se coder en parallèle. Tant que Raphaël ne dit rien, l'ordre décidé tient.
- **Le repli garde la même porte, pas les mêmes positions.** En cas de repli vers le moteur par zones, la visionneuse en pastilles serait à réécrire et les mesures de positions seraient perdues. Le garde-fou du board (« même interface ») n'est tenu qu'en partie. À accepter tel quel, ou à repasser au board.
- **Le compteur de cycles** : tenu par la Qualité dans `qualite/cycles-de-correction.md` ; « sans test vert supplémentaire » compris comme « sans battre le record de tests verts ». À confirmer.
- **Le Mac de Raphaël** : version de macOS et puce (Apple ou Intel). .NET 10 demande macOS 15 ou plus récent.
- **Les liens que la Qualité n'a pas pu ouvrir** : les ouvrir soi-même (liste à la fin de `qualite/rapports/2026-12-10-verification-plan-technique.md`), ou autoriser les sites dans les réglages du projet.

### Sur les repères du football réel (2026-12-10)

- **Les deux indicateurs fragiles comptent-ils ?** Tirs cadrés et dispersion de la possession. Avec eux : cinq. Sans eux : trois, et la fiche de mission prévoyait alors un retour au board. Avis du chef de la recherche : pas de retour au board, parce que cinq effets tactiques à sens sourcé s'ajoutent comme tests décidables.
- Un repère « à vérifier » ne compte pas parmi les indicateurs établis (hypothèse du chef, à confirmer).
- Niveau de référence : les premières divisions.
- Les fautes existent-elles dès l'étape 2 du moteur ?
- Qu'appelle-t-on un duel ? La possession se compte-t-elle en temps ou en passes ?
- Comment le ballon revient-il en jeu avant l'étape 6 (coups de pied arrêtés) ?
- Les consignes collectives sont-elles branchées dès les étapes 1 et 2 ?

Ces cinq dernières questions sont des règles du jeu : elles iront à la mission Conception (spécification des étapes 1 et 2), qui proposera une réponse à valider.
