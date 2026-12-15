# Le tableau de bord du studio

Une page qui lit le dépôt (le second cerveau) et se met à jour toute seule, sans agent qui la réécrive. Elle tourne **sur ton ordinateur seulement** (adresse 127.0.0.1) : rien n'est publié.

## Lancer

Dans un terminal, à la racine du dépôt :

```
./tableau
```

Ton navigateur s'ouvre sur `http://127.0.0.1:8765/`. Arrêt : `Ctrl+C` dans le terminal. Il faut `python3` (déjà présent sur un Mac avec les outils de développement). Options : `--port 9000`, `--ecriture` (autorise d'emblée les missions et les boards), `--sans-navigateur`.

## Ce que la page lit

| Rubrique | Source |
|---|---|
| Étapes et pourcentage (tâche par tâche : ✅ = 1, 🔄 = ½, ⏳ = 0) | `memoire/suivi-des-etapes.md` |
| Fiches à valider | `qualite/fiches-de-test/` |
| Ce qui t'attend | `memoire/questions-ouvertes.md` (« À décider ») |
| Priorités, « en attente de toi » | `memoire/priorites.md` |
| Journal | dernier fichier de `memoire/journal/` |
| Indicateurs du moteur (verts, rouges, tirs, passes) | dernier `qualite/lots/*-tableau.txt` |
| Pull requests ouvertes | `gh` si installé (sinon rubrique vide) |
| Activité, équipes au travail | `git log` et fichiers récents de `memoire/seances/` (moins de 20 min), plus les missions lancées d'ici |
| Journal d'une équipe | `memoire/equipes/<équipe>.md` |

**Fiche « à valider »** : une fiche est validée si elle a un titre `## Résultat`, si toutes ses lignes sont cochées, ou si elle est citée dans `memoire/questions-tranchees.md`. Les vieilles fiches validées autrement ne sont pas relues : seules comptent celles qui datent au plus tôt du jour de la dernière fiche validée. Si une fiche manque ou apparaît à tort, c'est cette règle (fonction `fiches()` de `tableau.py`).

Le campus : les employés sont de vrais agents de `.claude/agents/` rangés par bâtiment. Ils sont assis et immobiles au repos ; un bâtiment s'active (écran allumé, bulle de travail) quand son équipe a une séance récente ou une mission lancée depuis le tableau.

## Ce que tu peux faire depuis la page

- **Valider une fiche** : « Ouvrir et valider », tu réponds Oui/Non ligne par ligne ; le résultat est écrit dans la fiche (cases cochées et titre `## Résultat`).
- **Noter une décision ou une question** : une ligne ajoutée dans `questions-tranchees.md` ou `questions-ouvertes.md`.
- **Parler au chef de cabinet** (barre du bas) : lance `claude -p` sur ton Mac, dans le dépôt, donc avec `CLAUDE.md` et ton forfait. C'est une conversation à part de celle du projet sur claude.ai (aucune interface publique ne permet d'écrire dans celle-ci) ; elle est gardée entre deux ouvertures. Le bouton « Ouvrir le projet » mène à la vraie conversation.
- **Questions simples sans token** : « Où en est-on ? », « À valider ? », « Priorités ? », « Questions ouvertes ? » sont répondues depuis les fichiers que le tableau lit déjà, sans lancer Claude (0 token). Commence ton message par `!` pour l'envoyer quand même à Claude.
- **Commandes rapides** : `/mission …`, `/board …`, `/suivi`. Les commandes « / » ne marchent pas en mode `claude -p` : la page les transforme en phrases (« Utilise le skill mission pour… »).
- **Pièces jointes** : 📎, glisser-déposer ou coller une capture. Elles sont copiées dans `.tableau/pj/` et Claude les lit.

## Garde-fous (tokens et sécurité)

- **Conversation simple (2026-12-15)** : lancée en `sonnet`, sans la liste des 55 skills et avec le cache de prompt préservé (`--model`, `--disable-slash-commands`, `--exclude-dynamic-system-prompt-sections`), car une question simple coûtait 0,87 $ pour 220 k tokens. Mission, board et suivi gardent tous les skills. Pour un autre modèle : variable `TABLEAU_MODELE`. À mesurer au premier essai : écris « Bonjour » et compare le coût affiché à 0,87 $.

- La conversation est en **lecture seule** (outils Read, Grep, Glob). Les missions, boards et `/suivi` modifient le dépôt : ils demandent d'activer « Écriture » (case dans la confirmation, ou interrupteur de la discussion).
- Mission et board affichent un **coût estimé** et demandent une confirmation (case supplémentaire pour un board). Tant qu'aucun lancement n'a été mesuré, l'estimation est un ordre de grandeur relevé en décembre, et le dit.
- Chaque réponse affiche son coût (en dollars API, indicatif avec un forfait) et ses tokens ; le compteur de la conversation est en haut de la discussion. **Plafond** réglable : une fois dépassé, la page refuse un nouveau message tant que tu ne le relèves pas ou ne démarres pas une nouvelle conversation (le plafond s'applique avant l'envoi, pas pendant une réponse déjà lancée).
- Un seul lancement à la fois.
- Le serveur n'écoute que 127.0.0.1, refuse les autres noms d'hôte, et chaque action d'écriture exige un en-tête propre à la page (protection contre un autre site ouvert dans ton navigateur).
- Historique, coûts et pièces jointes : dossier `.tableau/`, ignoré par git.

## Limites connues

- Les « agents au travail » ne voient que les séances récentes du dépôt et les lancements du tableau, pas les sessions Claude lancées ailleurs.
- Le coût suivi ne compte que ce que le tableau lance lui-même.
- La discussion locale n'a pas la mémoire de la conversation du projet sur claude.ai.
- Non essayé sur un vrai `claude` : les tests ont utilisé un faux `claude` (variable `TABLEAU_CLAUDE`). Premier essai sur ton Mac : écris « Bonjour » et regarde le coût affiché.
