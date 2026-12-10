# Améliorer le studio d'agents

Recherche faite le 10 décembre 2026 (documentation officielle de Claude Code, version 2.1.341, et sources listées en bas). Lecture seule sur le dépôt : rien n'a été changé.

**Légende** : 🟢 utile maintenant · 🟡 utile plus tard · ⚪ pas utile pour toi aujourd'hui. Prix en dollars quand la source les donne en dollars.

## Le top : ce qui vaut le coup maintenant

J'en ai trouvé **7**. Pas plus : le reste de la liste est soit déjà fait, soit utile plus tard, soit cher pour un gain que rien ne prouve.

### 1. Recopier automatiquement chaque intervention d'agent

- **Quoi** : un « hook » (un petit script que Claude Code lance tout seul à un moment donné) qui, à chaque fois qu'un agent rend son rapport, l'écrit mot pour mot dans `memoire/seances/AAAA-MM-JJ-sujet/<agent>.md`.
- **Pourquoi** : c'est ta règle la plus coûteuse aujourd'hui. Le CEO recopie chaque rapport à la main, ce qui lui coûte des tokens et peut en oublier un. La documentation confirme que Claude Code transmet au script le nom de l'agent et le texte exact de son rapport (événement `SubagentStop` et outil `SubagentHandback`).
- **Coût** : gratuit. **Effort** : une petite mission (Technique, `tech-outils`), puis une fiche de test à cocher. **Qui** : l'équipe Technique, puis toi pour valider.
- Le fil par équipe reste à alimenter par le coordinateur : ça, le hook ne peut pas le faire.

### 2. Essayer la chaîne chef → sous-agents sur ton Mac

- **Quoi** : lancer Claude Code dans le dossier du projet sur ton Mac et demander à un chef de lancer un de ses sous-agents.
- **Pourquoi** : selon la documentation, un sous-agent peut lancer ses propres sous-agents par défaut, sur trois niveaux, si sa fiche lui donne l'outil `Agent` (c'est le cas des 10 chefs qui ont une équipe). **J'ai refait l'essai ici à 18 h** : dans une session du cloud, le chef n'a toujours que Read, Grep et Glob. Si ça marche sur ton Mac, les chefs dirigent vraiment leur équipe et le CEO garde moins de choses en tête, donc dépense moins.
- **Coût** : gratuit, environ 10 minutes. **Qui** : toi, avec une phrase que je te donne.

### 3. Ouvrir le réseau du cloud et installer .NET au démarrage

- **Quoi** : dans les réglages de l'environnement du projet, autoriser plus de sites (ou l'accès complet), et ajouter un script de démarrage qui installe .NET 10.
- **Pourquoi** : la Qualité ne peut pas ouvrir les sources qu'elle doit vérifier (erreur 403), et chaque session réinstalle .NET à la main.
- **Coût** : gratuit, 2 minutes. **Qui** : toi, dans Réglages du projet, menu Environnement cloud, roue dentée, Accès réseau. Je peux aussi préparer le changement et tu l'approuves sur une carte.

### 4. Voir où partent les tokens

- **Quoi** : sur ton Mac, dans Claude Code, la commande `/usage` montre la part de chaque sous-agent et de chaque skill dans ta consommation (touche `w` pour 7 jours), avec des conseils et une touche `f` pour les appliquer. `/insights` fait un rapport sur tes séances. Une ligne d'état peut afficher en permanence le pourcentage utilisé de ta limite de 5 heures et de ta limite de la semaine.
- **Pourquoi** : tu as atteint la limite une fois aujourd'hui, et un board coûte environ un million de tokens. Aujourd'hui `ops-couts` estime ; avec ça il mesure.
- **Coût** : gratuit. **Effort** : 5 minutes. **Qui** : toi pour lancer `/usage`, l'équipe Opérations pour lire les chiffres.

### 5. Choisir le bon forfait Claude

- **Les forfaits aujourd'hui** : Pro 20 $/mois ; Max 100 $/mois (5 fois Pro) ; Ultra 200 $/mois (10 fois Pro sur la semaine, sans limite de 5 heures pour les comptes vérifiés). Sur Max et Ultra, Fable peut prendre jusqu'à la moitié de la limite de la semaine sans surcoût ; sur Pro, Fable se paie à part.
- **Pourquoi** : 11 de tes agents sont sur Fable. Si tu es sur Max à 100 $, passer à Ultra double ta marge et reste dans ton budget de 200 à 300 € par mois. Tu peux aussi activer les « crédits d'usage » avec un plafond mensuel, pour finir une mission au lieu d'attendre.
- **Je ne sais pas quel forfait tu as.** Dis-le-moi et je te dis si le changement vaut le coup.

### 6. Faire tourner les tests à chaque envoi de code

- **Quoi** : une vérification automatique sur GitHub (GitHub Actions) qui lance `./simu verifier` à chaque nouveau code et affiche une coche verte ou une croix rouge.
- **Pourquoi** : tu vois d'un coup d'œil sur GitHub que rien n'est cassé, sans rien lancer. Le moteur grossit (439 tests aujourd'hui) et deux conversations poussent sur `main`.
- **Coût** : gratuit (environ 2 000 minutes par mois incluses pour un dépôt privé ; une vérification prend une ou deux minutes). **Qui** : `tech-build`, une petite mission.

### 7. Essayer le board en « workflow »

- **Quoi** : Claude Code sait maintenant enregistrer une orchestration de nombreux agents sous forme de commande réutilisable (« workflow dynamique »). Ton `/board` pourrait en devenir un.
- **Pourquoi** : trois gains possibles. Les chefs lancés ensemble partagent leur cache, donc le même début de consigne n'est payé qu'une fois. Si ta limite d'usage tombe, le board se met en pause et repart seul après. Et le CEO ne reçoit que le résultat, pas les douze avis entiers.
- **Attention** : le gain n'est pas mesuré. Il faut l'essayer sur un comité restreint et comparer avec `/usage` (point 4). **Coût** : un comité restreint. **Qui** : l'équipe Opérations.

## La liste complète

### Forfaits et modèles

| Élément | Ce que c'est | Prix | Pour toi |
|---|---|---|---|
| Pro | Forfait de base, Fable payé à part | 20 $/mois | ⚪ trop juste pour 84 agents |
| Max | 5 fois Pro, Fable jusqu'à 50 % de la semaine | 100 $/mois | 🟢 minimum raisonnable |
| Ultra | 10 fois Pro, pas de limite de 5 h | 200 $/mois | 🟢 voir top 5 |
| Crédits d'usage | Continuer au-delà de la limite, au prix de l'API, avec plafond | à l'usage | 🟢 en filet de sécurité |
| Modèle par agent | Déjà fait (Fable, Opus, Sonnet, Haiku) | inclus | ✅ fait |
| Niveau de réflexion par agent (`effort`) | Régler la profondeur de réflexion dans chaque fiche | inclus | 🟡 à régler après mesure (top 4) |
| Mode rapide (`/fast`) | Réponses plus rapides, plus chères | crédits | ⚪ la vitesse n'est pas ton critère |

### Organiser les agents (Claude Code)

| Élément | Ce que c'est | Prix | Pour toi |
|---|---|---|---|
| Sous-agents imbriqués | Un chef lance ses sous-agents, jusqu'à 3 niveaux | inclus | 🟢 top 2 |
| Mémoire propre à chaque agent (`memory: project`) | Chaque agent tient un carnet qu'il relit seul | inclus | 🟡 coupée dans le cloud ; tes leçons dans les fiches marchent partout |
| `maxTurns` dans les fiches | Plafond d'actions d'un agent, pour éviter qu'il tourne en rond | inclus | 🟡 utile si un agent s'emballe |
| `background: true` | L'agent travaille en arrière-plan, la conversation reste libre | inclus | 🟡 répond au problème des 20 min sans réponse |
| `isolation: worktree` | L'agent travaille sur une copie du code | inclus | 🟡 quand deux développeurs codent en même temps |
| Skills préchargés dans une fiche | Déjà utilisé (`diriger-une-equipe`) | inclus | ✅ fait |
| Équipes d'agents (« agent teams ») | Plusieurs sessions qui se parlent, liste de tâches partagée | environ 7 fois plus de tokens | ⚪ expérimental, trop cher pour ta limite |
| Workflows dynamiques | Orchestration enregistrée en commande, pause à la limite | inclus (consomme) | 🟢 top 7 |
| `/deep-research` | Recherche web croisée et vérifiée, fournie avec Claude Code | inclus (consomme) | 🟡 pour la Recherche football, à comparer à l'index |
| `/goal` | Claude continue jusqu'à une condition (par exemple « tous les tests verts ») | inclus | 🟡 pour les cycles de correction du moteur |
| Messages entre sessions | Deux conversations s'envoient des résultats | inclus | ⚪ le projet le fait déjà |

### Automatiser

| Élément | Ce que c'est | Prix | Pour toi |
|---|---|---|---|
| Hooks | Scripts lancés à des moments précis | inclus | 🟢 top 1 |
| Tâches planifiées du cloud | Une consigne lancée chaque jour ou semaine sans ton Mac | consomme ta limite | 🟡 par exemple un audit de mémoire hebdo (`ops-archiviste`) |
| Tâches planifiées du Mac | Pareil, sur ton ordinateur | consomme | 🟡 |
| `/loop` | Relancer une consigne toutes les X minutes | consomme | ⚪ |
| GitHub Actions | Vérifications automatiques sur GitHub | gratuit dans la limite | 🟢 top 6 |
| Claude dans GitHub (`claude-code-action`) | Claude relit chaque proposition de code sur GitHub | consomme | 🟡 ta Qualité le fait déjà |
| `/code-review` et fichier `REVIEW.md` | Relecture du code avec tes propres règles | inclus | 🟡 quand le code grossit |
| `/security-review` | Recherche de failles | inclus | ⚪ jeu solo hors ligne |

### Suivre les coûts

| Élément | Ce que c'est | Prix | Pour toi |
|---|---|---|---|
| `/usage` (part par agent et skill, conseils) | Dans Claude Code sur le Mac | inclus | 🟢 top 4 |
| `/insights` | Rapport sur ta façon de travailler | consomme un peu | 🟢 top 4 |
| Ligne d'état avec % de limite | Toujours visible en bas | inclus | 🟢 top 4 |
| `ccusage` | Outil gratuit qui lit l'historique de consommation | gratuit | 🟡 si `/usage` ne suffit pas |
| Cache d'une heure pour les sous-agents (`subagentPromptCacheTtl`) | Le cache des agents dure 1 h au lieu de 5 min | à mesurer | 🟡 à tester avec `/usage` |
| OpenTelemetry, Grafana, LiteLLM | Tableaux de bord d'entreprise | gratuit, mais technique | ⚪ |

### L'environnement du cloud

| Élément | Ce que c'est | Prix | Pour toi |
|---|---|---|---|
| Accès réseau élargi | Laisser la session ouvrir plus de sites | gratuit | 🟢 top 3 |
| Script de démarrage | Installer .NET à chaque session | gratuit | 🟢 top 3 |
| Secrets de l'environnement | Garder une clé (par exemple une clé de service) | gratuit | ⚪ pas de besoin |

### Mémoire et connaissance

| Élément | Ce que c'est | Prix | Pour toi |
|---|---|---|---|
| Le dépôt « second cerveau » | Déjà en place | gratuit | ✅ fait |
| Index des recherches web | Déjà en place | gratuit | ✅ fait |
| Mémoire du projet claude.ai | Notes partagées entre conversations | inclus | ✅ utilisée |
| Mémoire automatique de Claude Code | Claude note seul ce qu'il apprend | inclus | ⚪ coupée dans le cloud, doublon du dépôt |
| Context7 | Documentation à jour des bibliothèques (.NET, Godot) | gratuit | 🟡 déjà branché ici ; utile pour Technique quand Godot arrive |
| Obsidian | Lire le dépôt comme un carnet relié | gratuit | 🟡 confort de lecture (déjà jugé ainsi) |
| Graphify | Carte du code | gratuit | ⚪ écarté, peu de code |
| Claude Docs | Documents partagés et commentables | inclus | 🟡 pour les livrables que tu relis |

### Les endroits où tu travailles

| Élément | Ce que c'est | Prix | Pour toi |
|---|---|---|---|
| Claude Code sur le Mac (terminal ou onglet Code de l'app) | Toutes les commandes : `/usage`, workflows, hooks | inclus | 🟢 nécessaire pour les points 2, 4 et 7 |
| Remote Control | Suivre et répondre depuis ton téléphone à une session de ton Mac | inclus | 🟡 pratique |
| Claude in Chrome | Claude utilise ton navigateur | inclus | ✅ déjà utilisé |
| Artifacts | Pages web privées (tableau de bord, schéma) | inclus | 🟡 un tableau de suivi du moteur |
| Utilisation de l'ordinateur | Claude clique dans tes applications | inclus | 🟡 pour tester le jeu à ta place plus tard |
| Extension VS Code | Claude dans un éditeur de code | gratuit | ⚪ tu ne codes pas |

### Extensions (plugins, skills, connecteurs)

| Élément | Ce que c'est | Prix | Pour toi |
|---|---|---|---|
| Tes 55 skills maison | Déjà en place | — | ✅ fait |
| Plugin d'aide au C# (« code intelligence ») | Claude trouve son chemin dans le code sans tout relire | gratuit | 🟡 quand le moteur grossit |
| Plugins tout faits du marché | Paquets de skills d'autres gens | gratuit | ⚪ ta règle `/creer-un-skill` dit de s'en inspirer, pas de les installer |
| Connecteur GitHub | Déjà actif | gratuit | ✅ fait |
| Connecteur Godot, Steam, Discord | Pour l'éditeur de jeu, la boutique, la communauté | variable | 🟡 plus tard |

### Outils externes

| Élément | Ce que c'est | Prix | Pour toi |
|---|---|---|---|
| GitHub Desktop | Déjà en place | gratuit | ✅ fait |
| GitHub Projects | Tableau des tâches sur GitHub | gratuit | ⚪ doublon de `memoire/priorites.md` |
| Notion, Linear | Gestion de projet | gratuit à payant | ⚪ doublon du dépôt |
| tmux ou iTerm2 | Voir plusieurs agents côte à côte | gratuit | ⚪ seulement avec les équipes d'agents |
| Sentry | Rapports de plantage des joueurs | gratuit au début | 🟡 à la sortie du jeu |
| Discord | Communauté de joueurs | gratuit | 🟡 quand Marketing démarre |

## Ce que je déconseille pour l'instant

- **Les équipes d'agents** : expérimentales, environ 7 fois plus de tokens, alors que la limite d'usage est déjà ton goulot.
- **Réduire l'organisation** : rien dans les faits ne le justifie. Le coût vient surtout du nombre de lancements par board, et le top 7 s'y attaque sans toucher aux équipes.
- **Installer des plugins tout faits** : contraire à ta règle `/creer-un-skill`, et ils ajouteraient des consignes à chaque séance.

## Sources

- Documentation de Claude Code : [sous-agents](https://code.claude.com/docs/en/sub-agents), [hooks](https://code.claude.com/docs/en/hooks), [coûts et /usage](https://code.claude.com/docs/en/costs.md), [ligne d'état](https://code.claude.com/docs/en/statusline), [workflows dynamiques](https://code.claude.com/docs/en/workflows.md), [équipes d'agents](https://code.claude.com/docs/en/agent-teams), [tâches planifiées](https://code.claude.com/docs/en/scheduled-tasks.md), [tâches planifiées du cloud](https://code.claude.com/docs/en/routines.md), [journal des versions](https://code.claude.com/docs/en/changelog), [GitHub Actions](https://code.claude.com/docs/en/github-actions.md)
- Forfaits : [claude.com/pricing](https://claude.com/pricing), [Fable sur ton forfait](https://support.claude.com/en/articles/15424964-claude-fable-5-on-your-plan)
- Sous-agents imbriqués depuis la 2.1.172 : [DEV Community](https://dev.to/jessyt/claude-code-subagents-can-now-spawn-their-own-subagents-ab7)
- Nouveautés de décembre : [vandeblaak.com](https://www.vandeblaak.com/blog/friday-claude-code-nieuws-2026-12-04/?lang=en)
- GitHub Actions 2026 : [GitHub](https://github.com/resources/insights/2026-pricing-changes-for-github-actions)
- Essai du 10 décembre, 18 h : `chef-operations` lancé dans une session du cloud, réponse « Je n'ai que Read, Grep, Glob ».
