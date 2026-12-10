# Cohérence : section « Ce qui le rend différent » de `memoire/contexte-jeu.md`

VERDICT : **NON VÉRIFIABLE**

En clair : rien dans la section ne contredit le chapitre 1, et tout ce que le chapitre 1 permet de vérifier est fidèle. Mais 29 affirmations sur 41 portent sur des sujets que le chapitre 1 ne traite pas. Avec le seul chapitre 1, on ne peut donc pas dire que la section entière est fidèle au doc.

| Résultat | Nombre |
|---|---|
| CONFIRMÉE | 12 |
| CONTREDITE | 0 |
| LE CHAPITRE 1 N'EN PARLE PAS | 29 |
| Total | 41 |

CHAPITRES LUS : chapitre 1 seulement (`conception/version-independant/01-vision-et-principes-fondateurs.md`), comme le demande la mission.
AUTRES SOURCES LUES : `memoire/contexte-jeu.md` (lignes 24 à 31 vérifiées, le reste lu sans être contrôlé), `memoire/questions-tranchees.md`.
NON LU : les autres chapitres, le sommaire `README.md` du doc, le dossier `memoire/decisions/`.

Vocabulaire : la mission impose CONFIRMÉE / CONTREDITE / LE CHAPITRE 1 N'EN PARLE PAS. Pour qui connaît la méthode de l'équipe : CONFIRMÉE correspond à CONFORME, CONTREDITE à CONTREDIT. « Le chapitre 1 n'en parle pas » ne correspond pas à AJOUTE : l'affirmation peut très bien venir d'un autre chapitre que je n'ai pas lu.

## Pourquoi ce verdict et pas un autre

- Pas **À REPRENDRE** : aucune contradiction trouvée. Je n'ai aucun écart à faire corriger.
- Pas **ACCEPTÉ** : je n'ai pu vérifier que 12 affirmations sur 41. Dire « accepté » ferait croire que les 29 autres ont été contrôlées, ce qui est faux. L'une d'elles est en plus en tension apparente avec un principe du chapitre 1 (voir « Deux points d'attention », point 1).
- Si la question posée est seulement « la section contredit-elle le chapitre 1 ? », la réponse est **non**.

## Détail, affirmation par affirmation

Les numéros de ligne renvoient à `memoire/contexte-jeu.md`. Les citations entre guillemets sont recopiées mot pour mot du chapitre 1.

### Puce 1, ligne 24 : « Aucune vérité affichée »

| N° | Affirmation | Résultat | Phrase du chapitre 1, ou remarque |
|---|---|---|---|
| 1.1 | Aucune vérité n'est affichée. | CONFIRMÉE | « **Aucune vérité affichée** : les attributs sont décrits par des mots et des fourchettes, signés par un membre du staff. » |
| 1.2 | Il n'y a pas de note globale. | LE CHAPITRE 1 N'EN PARLE PAS | Les mots « note globale » n'y figurent pas. La règle existe dans `CLAUDE.md` (« pas de note globale »), qui n'est pas une source de cette mission. |
| 1.3 | Il n'y a pas d'attributs exacts. | CONFIRMÉE | Découle directement de « attributs cachés » (second pilier) et de « les attributs sont décrits par des mots et des fourchettes ». |
| 1.4 | Les attributs sont donnés par des mots et des fourchettes. | CONFIRMÉE | « les attributs sont décrits par des mots et des fourchettes » |
| 1.5 | Ils sont signés par un membre du staff. | CONFIRMÉE | « signés par un membre du staff » |
| 1.6 | Le signataire est celui qui a fait l'estimation. | LE CHAPITRE 1 N'EN PARLE PAS | Le chapitre dit « un membre du staff », sans dire que c'est lui qui estime. |
| 1.7 | Il existe trois niveaux d'information, au choix du joueur. | LE CHAPITRE 1 N'EN PARLE PAS | Aucun renvoi dans le chapitre 1. |
| 1.8 | Ces trois niveaux sont : mots, fourchettes, chiffres exacts. | LE CHAPITRE 1 N'EN PARLE PAS | Voir « Deux points d'attention », point 1. |

### Puce 2, ligne 25 : « Tactique en six couches »

| N° | Affirmation | Résultat | Phrase du chapitre 1, ou remarque |
|---|---|---|---|
| 2.1 | La tactique compte six couches. | LE CHAPITRE 1 N'EN PARLE PAS | Le chapitre évoque « les couches tactiques et de marché les plus fines », sans donner de nombre. Renvoi : « Chapitres 6 et 7. » |
| 2.2 | La première couche est la philosophie de jeu. | LE CHAPITRE 1 N'EN PARLE PAS | Renvoi : chapitres 6 et 7. |
| 2.3 | La philosophie de jeu a cinq axes. | LE CHAPITRE 1 N'EN PARLE PAS | Renvoi : chapitres 6 et 7. |
| 2.4 | La dernière couche est celle des circuits de passes. | LE CHAPITRE 1 N'EN PARLE PAS | Renvoi : chapitres 6 et 7. |
| 2.5 | Chaque réglage correspond à un mécanisme du moteur. | CONFIRMÉE | « chaque réglage offert au joueur correspond à un mécanisme du moteur. » |
| 2.6 | Aucune tactique toute faite n'est fournie. | LE CHAPITRE 1 N'EN PARLE PAS | Renvoi : chapitres 6 et 7. |
| 2.7 | Il existe un budget de complexité. | LE CHAPITRE 1 N'EN PARLE PAS | Renvoi : chapitres 6 et 7. |
| 2.8 | Ce budget garde un plan simple compétitif. | LE CHAPITRE 1 N'EN PARLE PAS | Renvoi : chapitres 6 et 7. |

### Puce 3, ligne 26 : « Moteur de match à vingt-deux agents, en deux dimensions »

| N° | Affirmation | Résultat | Phrase du chapitre 1, ou remarque |
|---|---|---|---|
| 3.1 | Le moteur de match fait jouer vingt-deux agents. | LE CHAPITRE 1 N'EN PARLE PAS | Renvoi : chapitres 6 et 7 (cités pour le pilier tactique). |
| 3.2 | Le moteur est en deux dimensions. | LE CHAPITRE 1 N'EN PARLE PAS | Le chapitre exclut seulement « la trois dimensions » (hors périmètre). C'est compatible, mais il ne dit pas « deux dimensions ». |
| 3.3 | Le match produit le résultat. | CONFIRMÉE | « **Le match produit le résultat** pour le championnat du joueur. » Voir « Deux points d'attention », point 2 : la fin de la phrase manque dans la section. |
| 3.4 | Ce n'est jamais l'inverse. | LE CHAPITRE 1 N'EN PARLE PAS | Les mots « jamais l'inverse » n'y figurent pas. La règle existe dans `CLAUDE.md`, qui n'est pas une source de cette mission. |
| 3.5 | Le moteur est le chantier le plus lourd. | LE CHAPITRE 1 N'EN PARLE PAS | Aucun renvoi. |
| 3.6 | Il prend près de la moitié du temps de développement. | LE CHAPITRE 1 N'EN PARLE PAS | Le chapitre dit seulement : « ce choix se paie en durée de développement », sans proportion. Aucun renvoi sur ce point (le chapitre 28 n'est cité que pour l'ordre de livraison). |

### Puce 4, ligne 27 : « Marché sans valeur marchande »

| N° | Affirmation | Résultat | Phrase du chapitre 1, ou remarque |
|---|---|---|---|
| 4.1 | Il n'y a pas de valeur marchande. | LE CHAPITRE 1 N'EN PARLE PAS | Les mots « valeur marchande » n'y figurent pas. Renvoi : « Chapitres 11 et 12. » La règle existe dans `CLAUDE.md`. |
| 4.2 | Chaque club calcule son propre prix. | CONFIRMÉE | « transferts où chaque club a sa propre idée du prix » |
| 4.3 | Ce prix est calculé à partir de ce que le club croit savoir. | LE CHAPITRE 1 N'EN PARLE PAS | Le chapitre dit que les clubs ont « la même connaissance imparfaite », mais ne dit pas que le prix en est tiré. Renvoi : chapitres 11 et 12. |
| 4.4 | Le marché se trompe de façon systématique. | LE CHAPITRE 1 N'EN PARLE PAS | Renvoi : chapitres 11 et 12. |
| 4.5 | Ces erreurs s'exploitent. | LE CHAPITRE 1 N'EN PARLE PAS | Renvoi : chapitres 11 et 12. |

### Puce 5, ligne 28 : « Recrutement = information contre temps »

| N° | Affirmation | Résultat | Phrase du chapitre 1, ou remarque |
|---|---|---|---|
| 5.1 | Recruter, c'est échanger du temps contre de l'information. | LE CHAPITRE 1 N'EN PARLE PAS | Le chapitre dit seulement « recrutement incertain ». Renvoi : chapitres 11 et 12. |
| 5.2 | Il y a six niveaux de connaissance d'un joueur. | LE CHAPITRE 1 N'EN PARLE PAS | Renvoi : chapitres 11 et 12. |
| 5.3 | Cette connaissance vieillit. | LE CHAPITRE 1 N'EN PARLE PAS | Renvoi : chapitres 11 et 12. |

### Puce 6, ligne 29 : « Symétrie »

Phrase du chapitre 1 : « **Symétrie** : les clubs adverses suivent les mêmes règles, les mêmes budgets et la même connaissance imparfaite. »

| N° | Affirmation | Résultat | Phrase du chapitre 1, ou remarque |
|---|---|---|---|
| 6.1 | Les clubs adverses suivent les mêmes règles. | CONFIRMÉE | « les clubs adverses suivent les mêmes règles » |
| 6.2 | Ils ont les mêmes budgets. | CONFIRMÉE | « les mêmes budgets » |
| 6.3 | Ils ont la même information imparfaite. | CONFIRMÉE | « la même connaissance imparfaite ». La section écrit « information » là où le doc écrit « connaissance » : même sens. |

### Puce 7, ligne 30 : « Vestiaire sans jauge »

| N° | Affirmation | Résultat | Phrase du chapitre 1, ou remarque |
|---|---|---|---|
| 7.1 | Le vestiaire n'a pas de jauge. | CONFIRMÉE | « vestiaire sans jauge » |
| 7.2 | On constate les problèmes à des signes. | LE CHAPITRE 1 N'EN PARLE PAS | Aucun renvoi. |
| 7.3 | Les promesses engagent. | CONFIRMÉE | « promesses qui engagent » |

### Puce 8, ligne 31 : « Analyse ouverte mais jamais obligatoire »

| N° | Affirmation | Résultat | Phrase du chapitre 1, ou remarque |
|---|---|---|---|
| 8.1 | L'analyse est ouverte au joueur. | LE CHAPITRE 1 N'EN PARLE PAS | Le chapitre 1 ne contient pas le mot « analyse ». Aucun renvoi. |
| 8.2 | Elle n'est jamais obligatoire. | LE CHAPITRE 1 N'EN PARLE PAS | Aucun renvoi. |
| 8.3 | Il y a plus de deux cents mesures. | LE CHAPITRE 1 N'EN PARLE PAS | Aucun renvoi. |
| 8.4 | Ces mesures sont tirées d'événements réellement simulés. | LE CHAPITRE 1 N'EN PARLE PAS | Aucun renvoi. |
| 8.5 | Le jeu est équilibré pour qui n'ouvre jamais le centre d'analyse. | LE CHAPITRE 1 N'EN PARLE PAS | Aucun renvoi. |

## Écarts

Aucune affirmation CONTREDITE.

## Deux points d'attention

Ce ne sont pas des contradictions établies. Je les signale parce qu'ils touchent des règles fixes du projet.

**1. Le niveau « chiffres exacts » (affirmation 1.8).**
La section annonce un niveau d'information « chiffres exacts » au choix du joueur. Le chapitre 1 pose, sans exception : « **Aucune vérité affichée** : les attributs sont décrits par des mots et des fourchettes, signés par un membre du staff. » La même puce de la section écrit aussi « pas d'attributs exacts », puis propose des chiffres exacts une phrase plus loin.
Le chapitre 1 ne parle pas de niveaux d'information et ne renvoie à aucun chapitre sur ce sujet. Je ne peux donc pas dire si cette option est prévue ailleurs dans le doc, ni comment elle s'accorde avec le principe. À contrôler dans le chapitre qui traite des niveaux d'information.

**2. « Le match produit le résultat » sans sa précision (affirmation 3.3).**
Le chapitre 1 limite la règle : « **Le match produit le résultat** pour le championnat du joueur. Les autres matchs passent par un calcul rapide, calibré sur le moteur. » La section vérifiée donne la règle sans cette limite. La précision figure ailleurs dans la fiche (ligne 45, section « Le monde », hors mission). L'affirmation reste CONFIRMÉE, mais lue seule, la section en dit un peu plus que le doc.

## Renvois notés, non suivis

| Renvoi du chapitre 1 | Affirmations qui en dépendent | Nombre |
|---|---|---|
| « Chapitres 6 et 7. » (pilier tactique) | 2.1, 2.2, 2.3, 2.4, 2.6, 2.7, 2.8, 3.1 | 8 |
| « Chapitres 11 et 12. » (pilier marché) | 4.1, 4.3, 4.4, 4.5, 5.1, 5.2, 5.3 | 7 |
| Aucun renvoi dans le chapitre 1 | 1.2, 1.6, 1.7, 1.8, 3.2, 3.4, 3.5, 3.6, 7.2, 8.1, 8.2, 8.3, 8.4, 8.5 | 14 |

Le chapitre 1 cite aussi le chapitre 28, mais seulement pour l'ordre de livraison, que la section vérifiée n'aborde pas.

## Décisions prises (`memoire/questions-tranchees.md`)

Aucune des six décisions du registre n'est contredite par la section.
Un point regardé de près : la décision « La durée de travail et de développement n'est pas un critère ». L'affirmation 3.6 (« près de la moitié du temps de développement ») décrit le poids du chantier, elle ne sert pas à réduire le périmètre. Pas de conflit.

## Pièges de l'équipe, passés en revue sur la section

- Note globale, valeur marchande, jauge de moral : citées uniquement pour dire qu'elles n'existent pas.
- Points d'action : absents de la section.
- Réglage tactique sans mécanisme : la section affirme l'inverse (2.5, confirmée).
- Club adverse hors règles : la section affirme l'inverse (puce 6, confirmée).
- Vrai nom : aucun dans la section.
- Hors périmètre du chapitre 1 (« le langage naturel au cœur du jeu, la trois dimensions, les licences, le journal causal ») : rien de tout cela ne revient dans la section.
- Fonctionnalité réduite pour gagner du temps : aucune.

## Ajouts à faire valider

Aucun à ce stade. Les 29 affirmations dont le chapitre 1 ne parle pas ne sont pas des ajouts tant que les chapitres concernés n'ont pas été lus.

## Observations hors mission, non comptées

- Deux principes du chapitre 1 n'apparaissent pas dans la section vérifiée : « **Événements causaux** autour du club du joueur : chaque incident dépend d'un état réel, même simple » et « président à deviner ». La section n'a pas l'obligation de tout reprendre ; je le note seulement.
- Pendant cette tâche, deux versions de `CLAUDE.md` m'ont été présentées : l'une décrit 8 chefs et 21 sous-agents, l'autre 12 chefs et 72 sous-agents. `memoire/questions-tranchees.md` dit « 12 chefs, 10 équipes ». Hors de ma spécialité : à faire regarder par qui tient la mémoire.

## Comment vérifier

1. Ouvrir côte à côte `memoire/contexte-jeu.md` (lignes 24 à 31) et `conception/version-independant/01-vision-et-principes-fondateurs.md` (18 lignes en tout).
2. Pour une ligne CONFIRMÉE : chercher la citation entre guillemets dans le chapitre 1. Elle doit s'y trouver mot pour mot.
3. Pour une ligne LE CHAPITRE 1 N'EN PARLE PAS : chercher le mot clé dans le chapitre 1 (par exemple « six », « vingt-deux », « deux cents », « analyse », « valeur marchande »). On ne doit rien trouver.
4. Recompter : 12 CONFIRMÉE, 0 CONTREDITE, 29 LE CHAPITRE 1 N'EN PARLE PAS, 41 au total.
