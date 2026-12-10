# Questions ouvertes

Le registre de ce qui n'est pas encore décidé ou pas encore vérifié. Quand une question est tranchée, elle quitte ce fichier pour `memoire/questions-tranchees.md`.

## À décider

| Question | Ouverte le | Comment la trancher |
|---|---|---|
| Par quoi commencer : la boucle de saison en mode texte, ou un prototype du moteur de match ? | 2026-12-10 | `/board` |
| Quel objectif à 12 mois ? | 2026-12-10 | `/board` |
| Quelles technologies : langage, moteur de jeu pour l'interface ? | 2026-12-10 | Mission Technique (plan technique), puis `/board` |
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
