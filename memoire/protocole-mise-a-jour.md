# Protocole de mise à jour

Le second cerveau ne vaut que s'il est à jour. C'est le CEO qui le tient. Les agents lisent la mémoire ; ils n'y écrivent pas, sauf dans leur dossier de livrables. Seule exception : l'équipe Opérations dépose ses audits dans `memoire/audits/`, et propose des corrections que le CEO applique.

## Quel fichier, quand

| Il se passe ceci | Le CEO met à jour |
|---|---|
| N'importe quel travail fait dans une session | `memoire/journal/AAAA-MM-JJ.md` : ce qui a été fait, appris, décidé |
| Raphaël décide quelque chose | `memoire/questions-tranchees.md` (une ligne), et la question sort de `questions-ouvertes.md` |
| Une question apparaît sans réponse | `memoire/questions-ouvertes.md` |
| Un agent remonte un point « à valider par Raphaël » | `memoire/questions-ouvertes.md`, section « Points à valider » |
| Un agent intervient (board ou mission) | `memoire/seances/AAAA-MM-JJ-sujet/<agent>.md` : ce qu'il a dit, mot pour mot, et rien d'autre. Recopié automatiquement par un hook dans le dossier nommé par `memoire/seances/EN-COURS` ; le CEO écrit ce nom avant de lancer les agents et vérifie qu'aucun fichier ne manque. Puis `memoire/equipes/<equipe>.md`, fabriqué à partir de ces fichiers par `python3 outils/regrouper-par-equipe.py` : un fil de discussion par équipe |
| Un board se termine | `memoire/decisions/AAAA-MM-JJ-sujet.md` (compte rendu complet) |
| Une mission se termine | `memoire/missions/AAAA-MM-JJ-sujet.md` (rapport complet) |
| Un conseil de personnalités se termine | `memoire/conseils/AAAA-MM-JJ-sujet.md` |
| Un agent rapporte une ligne « RECHERCHES WEB » | `recherche/index-recherches-web.md` : une ligne (date, question, fichier, équipe) |
| Une mission ou un board se termine avec des reprises ou des écarts | `memoire/methode-eprouvee.md` (portée générale) ou la section « Règles de métier » de la fiche de l'agent (règle d'action, sans date, six au plus), selon l'étape 6 du skill `mission` |
| Une tâche se termine : agent accepté du premier coup ou repris | `memoire/autonomie-agents.md` (journal OUI/NON et tableau de score) |
| L'ordre du travail change | `memoire/priorites.md` |
| L'état du projet change : une technologie choisie, un prototype qui tourne, l'équipe, le budget | `memoire/contexte-jeu.md` |
| Le doc de conception change | le chapitre concerné dans `conception/version-independant/`, et une ligne au journal |
| Un agent ou un skill est ajouté, retiré ou modifié | `ORGANIGRAMME.md` |

## Les règles

- **À la fin de chaque session**, avant de rendre la main : le journal du jour est écrit, et tout est enregistré par un commit en français qui dit ce qui a changé.
- **Sauvegarde régulière du travail en cours** (vidéo de Gauthier, adoptée le 2026-12-26) : le cloud efface ce qui n'est pas poussé. Après chaque lot de sous-agents rendu, chaque tâche finie et au moins toutes les 30 minutes de travail, le CEO fait un commit et pousse sur la branche du fil. Un travail inachevé se commit avec un message commençant par `WIP :` et se vérifie au fil suivant (`methode-eprouvee.md` §2, agent interrompu). Rien de secret dans ces commits.
- **Daté, toujours.** Chaque entrée porte sa date. Git garde en plus l'historique de chaque fichier.
- **On corrige, on n'empile pas.** Une information devenue fausse est corrigée là où elle est, pas contredite ailleurs. Le journal, lui, ne se réécrit pas : c'est l'historique.
- **Un fait, un endroit.** Une décision vit dans `questions-tranchees.md` ; les autres fichiers y renvoient.
- **Court.** Une entrée de journal tient en quelques lignes. Le détail est dans le compte rendu lié.
- **Rien de secret.** Pas de mot de passe ni de clé dans ce dépôt.

## Où vivent les livrables des équipes

| Équipe | Dossier |
|---|---|
| Conception | `specs/` (un sous-dossier par système, `specs/ecrans/`, `specs/textes/`, `specs/parcours/`, `specs/modele-de-donnees.md`) |
| Technique | `technique/` (plan, décisions, `versions.md`, `performance.md`), `jeu/` (le code) |
| Qualité | `qualite/rapports/`, `qualite/fiches-de-test/`, `qualite/bugs/` |
| Production | `production/` (feuille de route, tableau des missions, registre des risques, `sorties/`) |
| Recherche football | `recherche/` (un sous-dossier par domaine, `recherche/controles/`) |
| Art et Audio | `art/` (charte graphique, `interface/`, `audio/`) |
| Marketing | `marketing/` (`veille/`, `journal/`, `communaute/`, `presse/`) |
| Business | `finances/` (prix, budget), `business/` (`plateformes/`, `droits/`, prévisions) |
| Joueurs | `qualite/tests-joueurs/`, `qualite/tests-utilisateurs/`, `qualite/retours/`, `support/` |
| Opérations | `operations/` (`guides/`, `propositions/`, `couts.md`), `memoire/audits/` |
| Conseil de personnalités | `personnalites/` |

Ces dossiers se créent à la première mission qui en a besoin.

## Suivi des étapes (règle de Raphaël, 2026-12-12)

À chaque tâche finie, mettre à jour `memoire/suivi-des-etapes.md` et le copier dans `/mnt/project-files/suivi-etape-1.md`. Ne pas le lui envoyer ni le signaler : il va le voir lui-même.
Le suivi est aussi publié en artefact claude.ai (là où Raphaël le cherche) : « Suivi des étapes du moteur de match », slug `48c241bc-1509-4914-b973-796b9dbde0bf`, https://claude.ai/artifact/9z76B65FoRvrHqZnzJm4Vk. Après chaque mise à jour : `python3 outils/suivi-en-page.py` (écrit /home/user/suivi/index.html), puis republier ce fichier dans le même artefact (publish_files avec slug et la dernière version).

## Fils d'équipe, à chaque tâche finie (règle de Raphaël du 2026-12-13)

Sans attendre qu'il le demande : `python3 outils/regrouper-par-equipe.py`, puis un message au coordinateur avec la liste des équipes qui ont du nouveau et un résumé de 2 ou 3 lignes par équipe. Le coordinateur alimente leurs fils.

**2026-12-13 : recopie des rapports d'agents.** Le hook ne recopie plus les rapports (ils arrivent par message), et le mode auto refuse que le CEO les recopie lui-même. Chaque consigne demande donc à l'agent d'écrire lui-même son rapport final, mot pour mot, dans `memoire/seances/<dossier>/<agent>.md`, en plus de le rendre au CEO.

**2026-12-13 (11 h 27, Paris), règles de Raphaël :**
- **Fusion automatique** : dès qu'une tâche est acceptée par la Qualité et le CTO, le CEO la fusionne dans main de lui-même (pull request fusionnée aussitôt), sans demander « fusionne ». Raphaël passe ensuite la fiche sur main.
- **Modèles** : chaque agent tourne sur le modèle de sa fiche (11 sur Fable). Le CEO ne force plus `model: "opus"` au lancement depuis le retour du quota Fable (13 décembre, 11 h).

**2026-12-15 : recopie, version en vigueur.** Le hook (`.claude/settings.json`) n'a pas tourné le 15/12 et ne recopie pas les agents en arrière-plan. Chaque agent écrit donc lui-même son rapport dans `memoire/seances/<dossier>/<agent>.md` (ligne ajoutée à toutes les fiches), et le CEO contrôle en fin de tâche que chaque agent lancé a son fichier. Jamais de résumé à la place du mot pour mot.
