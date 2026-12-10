# simu : le banc d'essai du moteur de match

Socle terminé, étape 1 du moteur en cours (tâche 1.1, 2026-12-10). Les matchs (`match`, `rejouer`, `lot`) sont encore joués par le **MOTEUR FACTICE** : des pastilles qui se promènent et un ballon qui rebondit. **Ce n'est pas du football.** Il sert à prouver que la chaîne marche : lancer, rejouer à l'identique, voir, mesurer.

Le vrai moteur, le **moteur à agents**, existe en version 1 : il ne sait encore rien faire bouger. Il joue seulement des situations de test (`situation`), comme `immobile` : vingt-deux joueurs posés qui ne bougent pas. Chaque tâche suivante lui apprend quelque chose.

## Où se placer

Ouvre le Terminal et place-toi dans le dossier `jeu/` du dépôt (le guide `operations/guides/01-installer-le-necessaire.md` dit où le dépôt est rangé). Toutes les commandes se tapent depuis ce dossier.

La première fois, une ligne « Préparation… » s'affiche et la commande met jusqu'à une minute à partir : elle prépare le programme. Ensuite, elle part tout de suite.

## Les sept commandes

| Commande | Ce qu'elle fait | Ce que tu dois voir |
|---|---|---|
| `./simu aide` | Affiche la liste des commandes et de leurs options | La liste, en français |
| `./simu verifier` | Lance tous les tests automatiques. La première fois, il faut internet (la bibliothèque de tests se télécharge) | Une dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (439 sur 439).` |
| `./simu match --graine 42` | Joue un match et écrit son journal dans `sorties/matchs/match-42.journal.jsonl` | Sept lignes, dont `Empreinte : 2bc9.97be.63b1` |
| `./simu rejouer --graine 42` | Rejoue le match, dit s'il est identique au journal déjà enregistré, fabrique la page `sorties/matchs/match-42.html` et l'ouvre dans le navigateur | Six à neuf lignes, puis une page avec un terrain vert et le bandeau rouge `MOTEUR FACTICE` |
| `./simu situation immobile --graine 1` | Joue une situation de test avec le moteur à agents, écrit son journal dans `sorties/situations/immobile-1.journal.jsonl`, fabrique la page `sorties/situations/immobile-1.html` et l'ouvre dans le navigateur | Dix lignes, dont `Empreinte : c437.e914.5f26`, puis une page au bandeau gris `Moteur agents, version 1` (voir plus bas) |
| `./simu nettoyer` | Vide `sorties/` et rien d'autre (jamais un fichier voisin). Les journaux gardés par `rejouer` en cas de NON (`….journal.ancien.jsonl`) sont effacés aussi : donne-les au CEO avant | `sorties/ vidé : 98.9 Mo libérés (5 fichiers). Tout se refabrique par ./simu rejouer.` |
| `./simu lot --matchs 1000` | Joue 1 000 matchs sans écrire leurs journaux, les mesure, compare aux seuils du fichier `donnees/factice/seuils-d-essai.md` | Un tableau de six lignes qui finissent toutes par `VERT`, puis `6 verts sur 6.` |

## Ce qu'il faut vérifier avec `match`

1. Lance `./simu match --graine 42` deux fois : la ligne `Empreinte :` doit être **la même, caractère pour caractère**.
2. Lance `./simu match --graine 43` : l'empreinte doit être **différente** (`174b.5453.2b8d`).
3. L'empreinte de la graine 42 doit être `2bc9.97be.63b1`, celle obtenue sous Linux. Si elle diffère sur ton Mac : copie les deux et donne-les au CEO.

## Ce qu'il faut vérifier avec `rejouer`

`rejouer` refait le match à partir de sa graine, écrit son journal, puis fabrique une page à partir de ce fichier. La page ne calcule rien : elle montre ce qui est écrit dans le journal.

**Dans le Terminal.** La quatrième ligne dit l'un de ces trois cas :

1. `Aucun journal enregistré pour cette graine : rien à comparer.` C'est normal la première fois, pour un match d'un lot, ou après avoir vidé `sorties/`. La commande ne dit alors ni OUI ni NON.
2. `Identique au journal enregistré : OUI` C'est ce que tu dois voir en relançant la même commande : le match rejoué est le même, ligne pour ligne. La ligne `Empreinte :` est celle de `./simu match --graine 42`.
3. `… ce n'est pas le même match, rien à comparer.` Le journal enregistré venait d'un autre moteur ou d'autres réglages (par exemple si tu as changé une valeur dans `donnees/factice/reglages.json` entre-temps). La ligne suivante dit ce qui diffère. Ce n'est pas une panne.

Si tu vois `Identique au journal enregistré : NON` : c'est une panne. Le même moteur, les mêmes réglages et la même graine doivent donner le même match. Copie tout ce que la commande affiche et donne-le au CEO. L'ancien journal est gardé à côté, sous le nom `match-42.journal.ancien.jsonl`.

**Dans le navigateur.** La page s'ouvre toute seule sur le Mac. Tu dois voir :

1. En haut, un bandeau rouge : `MOTEUR FACTICE : ce n'est pas encore du football`. Il reste en haut quand tu fais défiler la page.
2. Un terrain vert avec ses lignes blanches, onze ronds bleus et onze carrés jaunes numérotés de 1 à 11, et un petit rond blanc : le ballon.
3. Les boutons `Lecture`, `Pause`, `Retour au début`, et les vitesses de `×1` à `×64`. Clique sur `Lecture` : l'horloge avance, les pastilles et le ballon bougent. À `×64`, les quatre-vingt-dix minutes passent en une minute et demie.
4. Sous les boutons, une barre : tire-la pour aller n'importe où dans le match.
5. À droite, la liste des événements. Clique sur une ligne : le match saute à ce moment, la ligne passe en jaune, et un cercle rouge montre l'endroit sur le terrain.
6. En bas, le panneau `En-tête du journal` : le moteur, la graine, le terrain, les équipes, tels qu'ils sont écrits dans le fichier.

Si la page affiche un cadre jaune qui commence par `La page a rencontré une erreur :`, copie ce message et donne-le au CEO.

Si la page ne s'ouvre pas toute seule, la commande donne le chemin du fichier : double-clique dessus dans le Finder. L'option `--sans-ouvrir` fabrique la page sans ouvrir le navigateur. La page est un seul fichier, qui marche sans internet.

## Ce qu'il faut vérifier avec `situation`

Une situation de test est un petit morceau de match écrit dans un fichier de `donnees/situations/` : qui est sur le terrain, où, ce qu'on impose. La seule écrite aujourd'hui est `immobile` : les vingt-deux joueurs posés et **figés** (ils ne décident rien), le ballon arrêté au centre, pendant 50 pas (5 secondes). Le moteur à agents, version 1, ne sait encore rien faire bouger : c'est voulu, la tâche 1.2a apprendra la course et le ballon qui roule.

**Dans le Terminal**, `./simu situation immobile --graine 1` affiche :

```
Moteur    : agents, version 1       (écrit dans la situation)
Situation : immobile                (donnees/situations/immobile.json)
Ce qu'elle montre : Tâche 1.1 (situation du plan technique, pas de la spécification). Les 22 joueurs sont posés et figés : …
Graine    : 1
Équipes   : Équipe A (ronds) contre Équipe B (carrés)
Situation jouée : 50 pas simulés, 0 événements.
Empreinte : c437.e914.5f26
Journal écrit dans : sorties/situations/immobile-1.journal.jsonl
Page écrite dans : sorties/situations/immobile-1.html
Ouverture dans le navigateur…
```

Lance-la deux fois : la ligne `Empreinte :` doit être la même, caractère pour caractère.

**Dans le navigateur** :

1. En haut, un bandeau **gris** : `Moteur agents, version 1` (et non le bandeau rouge du moteur factice).
2. Onze ronds bleus dans la moitié gauche, onze carrés jaunes dans la moitié droite, le ballon blanc au centre.
3. Clique sur `Lecture` : l'horloge va de `00:00` à `00:05` (`pas 50 sur 50`) et **rien ne bouge**. La liste des événements est vide.
4. Dans le panneau `En-tête du journal` : `gardien` vaut 1 dans chaque équipe ; `gardien_provisoire` vaut `true` ; `reglages_moteur_non_lus` liste les 183 valeurs d'`agents.json` (aucune n'est encore lue : rien ne bouge) ; `reglages_tactiques_non_lus` liste les réglages de la tactique `base-442` (aucun n'est encore lu) ; `situation` nomme `immobile`.

Ce que le moteur ne sait pas encore faire, il le refuse en le disant, avec la tâche qui l'apportera ; il ne joue jamais une situation à moitié. Par exemple `./simu match --moteur agents --graine 42` répond qu'il n'y a pas encore de scénario pour ce moteur (il arrive avec la tâche 1.4c).

## Ce qu'il faut vérifier avec `lot`

```
./simu lot --matchs 1000
```

La commande joue les graines 1 à 1000. Elle affiche dix lignes `Avancement :`, une tous les cent matchs. Dans la session Linux où elle a été écrite (4 cœurs), elle a mis une minute et demie ; sur ton Mac, la durée sera différente.

Ce que tu dois voir, mot pour mot (seule la dernière ligne, la durée, sera différente) :

```
Test      Grandeur                       Mesuré     Attendu                                Verdict
ESSAI-1   rebonds_par_match              993.66     de 950 à 1050 rebonds par match        VERT
ESSAI-2   ecart_typique_des_signaux      12.76      de 10 à 16 signaux                     VERT
ESSAI-3   part_des_contacts_A            0.5020     de 0.45 à 0.55 du total des contacts   VERT
ESSAI-4   contacts_par_match_B           179.83     de 160 à 200 contacts par match        VERT
ESSAI-5   distance_du_ballon_par_match   64453.65   de 60000 à 70000 mètres par match      VERT
ESSAI-6   hauteur_moyenne_du_ballon      1.2733     de 1.2 à 1.35 mètres                   VERT

6 verts sur 6.
Contrôle du code (hors compte) : anomalies techniques 0, attendu 0. CORRECT
```

Comment lire cet affichage :

- **Chaque ligne du tableau** est un test du fichier des seuils : ce qui a été mesuré, la fourchette attendue, puis `VERT` (dans la fourchette) ou `ROUGE` (en dehors), toujours en toutes lettres. Les nombres s'écrivent avec un point : `993.66` veut dire 993 virgule 66.
- **`NON MESURÉ`** à la place de VERT ou ROUGE : la ligne du fichier des seuils nomme une grandeur que l'outil ne sait pas mesurer, ou un scénario que le lot n'a pas joué. Une telle ligne ne compte jamais comme verte.
- **`Contrôle du code`** n'est pas un test. Il doit dire `CORRECT`. S'il dit `DÉFAUT`, le tableau n'est pas à lire : copie tout et donne-le au CEO.
- **`Pour voir un match du lot`** donne la commande `rejouer` à copier. L'empreinte qu'elle affiche doit être celle de la même graine dans le fichier `matchs.csv`.
- **`Détail par match (tableur)`** : le fichier `sorties/lots/lot-factice-essai-graines-1-a-1000/matchs.csv`, qui s'ouvre dans Numbers ou Excel. Une ligne par match : sa graine, son empreinte, ses mesures. À côté, `tableau.txt` garde le tableau.
- **`À recopier dans le compteur de cycles`** : un bloc pour l'équipe Qualité. Rien à faire pendant le socle.
- **La dernière ligne, `Durée de ce lot`**, est la seule qui change d'un lancement à l'autre.

Ces seuils n'ont **aucune valeur de football** : ils sont posés autour de ce que le moteur factice produit sur 1 000 matchs. Avec peu de matchs, une ligne peut être ROUGE sans que rien soit cassé : par exemple `./simu lot --matchs 20 --premiere-graine 2001` (les graines 2001 à 2020) affiche `ESSAI-2` en ROUGE, parce qu'un écart typique calculé sur vingt matchs bouge beaucoup.

### La manipulation à faire : changer une valeur, voir une ligne changer, la remettre

1. Lance `./simu lot --matchs 1000` et garde la fenêtre ouverte : tu dois voir le tableau ci-dessus, `6 verts sur 6.`
2. Ouvre le fichier `donnees/factice/reglages.json` avec TextEdit (dans le Finder : clic droit sur le fichier, « Ouvrir avec », « TextEdit »).
3. Cherche la ligne `"ballon.hauteur_max": {`. Juste en dessous, il y a `"valeur": 2,`. Remplace le `2` par `3`, pour obtenir `"valeur": 3,`. Ne touche à rien d'autre, garde la virgule. Enregistre.
4. Relance `./simu lot --matchs 1000`. Quatre lignes ont changé, et seulement celles-là (la durée du lot, elle, varie toujours un peu) :

```
ESSAI-6   hauteur_moyenne_du_ballon      1.9073     de 1.2 à 1.35 mètres                   ROUGE
5 verts sur 6. 1 rouge.
  Empreinte des réglages   : fa30.c696.1165      (donnees/factice/reglages.json)
  Tests verts sur le total : 5 sur 6
```

   La ligne `ESSAI-6` est passée de VERT à ROUGE : le ballon monte plus haut, sa hauteur moyenne sort de la fourchette. Les cinq autres lignes du tableau n'ont pas bougé.
5. Rouvre le fichier, remets `"valeur": 2,` à la même place, enregistre.
6. Relance `./simu lot --matchs 1000` : tu retrouves exactement le premier tableau, `6 verts sur 6.`, et `Empreinte des réglages   : bbc6.3e4f.e830`.

Si tu oublies de remettre la valeur, `./simu verifier` te le signalera : des tests échoueront.

## Les options

- `--moteur <nom>` et `--scenario <nom>` (commandes `match`, `rejouer`, `lot`) remplacent, le temps d'une commande, ce que dit le fichier `donnees/par-defaut.json`.
- `--sans-positions` (commande `match`) n'écrit pas les positions dans le fichier ; l'empreinte ne change pas.
- `--sans-ouvrir` (commandes `rejouer` et `situation`) fabrique la page sans ouvrir le navigateur.
- `--premiere-graine <numéro>` (commande `lot`) : la première graine du lot, à la place de 1. `./simu lot --matchs 1000 --premiere-graine 2001` joue les graines 2001 à 3000.

## Les fichiers que tu peux ouvrir

- `donnees/par-defaut.json` : le moteur et le scénario pris quand la commande n'en nomme pas.
- `donnees/factice/reglages.json` : les valeurs de réglage du moteur factice, chacune avec son unité et ce qu'elle change. Changer une valeur change le match, donc l'empreinte. **Remets la valeur d'origine ensuite.**
- `donnees/factice/seuils-d-essai.md` : le tableau des seuils que lit la commande `lot`. Tu peux le lire tel quel. Les nombres s'y écrivent avec un point (`2.5`, pas `2,5`) : une virgule arrête la commande avec un message qui le dit.
- `donnees/reglages/agents.json` : les 183 valeurs de réglage du moteur à agents, recopiées de sa spécification. Chaque valeur a son unité et son mécanisme, en français. `situation` exige qu'elles y soient toutes (une valeur retirée arrête la commande en la nommant), mais la version 1 n'en lit aucune : les changer ne change rien aujourd'hui, et l'en-tête du journal les déclare toutes dans `reglages_moteur_non_lus`.
- `donnees/situations/` : les situations de test du moteur à agents. Aujourd'hui, `immobile.json` seulement.
- `donnees/equipes/` : les deux équipes d'essai du moteur à agents, onze joueurs chacune, avec leurs dix-sept champs (tous les attributs à 50, la taille à 180).
- `sorties/` : tout ce que produisent les commandes. Ce dossier peut être vidé à tout moment par `./simu nettoyer` : tout s'y refabrique. Quand il dépasse 2 Go, `match`, `rejouer` et `situation` le disent sur leur dernière ligne : `sorties/ pèse 2.4 Go. ./simu nettoyer le vide sans rien perdre.` Le journal d'un match complet pèse environ 50 Mo, sa page environ 7 Mo. Un lot de 1 000 matchs ne pèse presque rien (moins de 200 Ko) : il n'écrit aucun journal.
- `tests/references/` : les empreintes de référence. Aucune commande ne les réécrit.

## Si ça coince

- **`permission denied` quand tu tapes `./simu …`** : tape `sh simu …` à la place (par exemple `sh simu aide`). Cela fait la même chose.
- **La première fois, c'est lent** : c'est normal. La ligne « Préparation… » peut rester une minute. `./simu verifier` est encore plus long la première fois (une à deux minutes), parce qu'il télécharge la bibliothèque de tests.
- **« La bibliothèque de tests n'a pas pu être téléchargée »** : vérifie la connexion à internet et relance `./simu verifier`. Seule cette commande a besoin d'internet, et seulement la première fois.
- **« .NET n'est pas installé »** ou **« a besoin du kit .NET 10 »** (le kit est refusé) : suis le guide `operations/guides/01-installer-le-necessaire.md`, ferme le Terminal, rouvre-le, relance. Le message donne la liste des kits trouvés sur l'ordinateur : copie-la pour le CEO si le guide ne suffit pas.
- **« la préparation du programme a échoué »** : copie le message et donne-le au CEO.
- **Tout autre message inattendu** : copie-le en entier et donne-le au CEO.

## Ce qui n'a jamais été essayé

Tout ce qui est écrit ici a été lancé sous Linux, avec le kit .NET 10.0.115. Les points suivants n'ont **jamais été essayés** :

- **Le Mac.** Aucune commande n'a tourné sur un Mac (puce Apple, macOS 27.2, kit .NET 10.0.405). C'est ton premier lancement qui le dira. En particulier : que les empreintes soient les mêmes que sous Linux (`2bc9.97be.63b1` pour la graine 42), que le tableau du lot soit le même au caractère près, que la page s'ouvre toute seule dans Safari, et que le kit 10.0.405 soit accepté.
- **Windows.** Aucune machine Windows n'a servi.
- **`simu.cmd`**, le lanceur pour Windows : écrit, jamais lancé.
- **`situation` sur le Mac** : l'empreinte `c437.e914.5f26` et la page de `immobile` n'ont été vues que sous Linux (page ouverte dans un navigateur Chromium sans fenêtre, pas dans Safari).

## Si la forme courte ne marche pas

La forme longue fait la même chose, sans le lanceur :

```
dotnet run --project src/Commande -c Release -- match --graine 42
```
