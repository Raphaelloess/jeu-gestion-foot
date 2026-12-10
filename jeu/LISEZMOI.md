# simu : le banc d'essai du moteur de match

Écrit pendant le socle (2026-12-10) : tâche 1 pour `match` et `verifier`, tâche 2 pour `rejouer`. Pour l'instant, c'est le **MOTEUR FACTICE** qui joue : des pastilles qui se promènent et un ballon qui rebondit. **Ce n'est pas du football.** Il sert à prouver que la chaîne marche : lancer, rejouer à l'identique, voir, mesurer.

## Où se placer

Ouvre le Terminal et place-toi dans le dossier `jeu/` du dépôt (le guide `operations/guides/01-installer-le-necessaire.md` dit où le dépôt est rangé). Toutes les commandes se tapent depuis ce dossier.

La première fois, une ligne « Préparation… » s'affiche et la commande met jusqu'à une minute à partir : elle prépare le programme. Ensuite, elle part tout de suite.

## Les commandes

| Commande | Ce qu'elle fait | Ce que tu dois voir |
|---|---|---|
| `./simu aide` | Affiche la liste des commandes | La liste, en français |
| `./simu verifier` | Lance tous les tests automatiques. La première fois, il faut internet (la bibliothèque de tests se télécharge) | Une dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT` |
| `./simu match --graine 42` | Joue un match et écrit son journal dans `sorties/matchs/match-42.journal.jsonl` | Sept lignes, dont une ligne `Empreinte :` |
| `./simu rejouer --graine 42` | Rejoue le match, dit s'il est identique au journal déjà enregistré, fabrique la page `sorties/matchs/match-42.html` et l'ouvre dans le navigateur | Six à neuf lignes, puis une page avec un terrain vert et le bandeau rouge `MOTEUR FACTICE` |
| `./simu lot --matchs 1000` | **Pas encore construite** (étape S5 du socle) | `commande pas encore construite` |

## Ce qu'il faut vérifier avec `match`

1. Lance `./simu match --graine 42` deux fois : la ligne `Empreinte :` doit être **la même, caractère pour caractère**.
2. Lance `./simu match --graine 43` : l'empreinte doit être **différente**.
3. L'empreinte de la graine 42 doit être celle que donne le rapport de livraison (obtenue sous Linux). Si elle diffère sur ton Mac : copie les deux et donne-les au CEO.

## Ce qu'il faut vérifier avec `rejouer`

`rejouer` refait le match à partir de sa graine, écrit son journal, puis fabrique une page à partir de ce fichier. La page ne calcule rien : elle montre ce qui est écrit dans le journal.

**Dans le Terminal.** La quatrième ligne dit l'un de ces trois cas :

1. `Aucun journal enregistré pour cette graine : rien à comparer.` C'est normal la première fois, ou après avoir vidé `sorties/`. La commande ne dit alors ni OUI ni NON.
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

## Les options

Options : `--moteur <nom>` et `--scenario <nom>` remplacent, le temps d'une commande, ce que dit le fichier `donnees/par-defaut.json`. `--sans-positions` n'écrit pas les positions dans le fichier ; l'empreinte ne change pas.

## Les fichiers que tu peux ouvrir

- `donnees/par-defaut.json` : le moteur et le scénario pris quand la commande n'en nomme pas.
- `donnees/factice/reglages.json` : les valeurs de réglage du moteur factice, chacune avec son unité et ce qu'elle change. Changer une valeur change le match, donc l'empreinte. **Remets la valeur d'origine ensuite** : sinon `./simu verifier` te le signalera.
- `sorties/` : tout ce que produisent les commandes. Ce dossier peut être vidé à tout moment : tout s'y refabrique. Le journal d'un match complet pèse environ 50 Mo, sa page environ 7 Mo.
- `tests/references/` : les empreintes de référence. Aucune commande ne les réécrit.

## Si quelque chose ne marche pas

- **`permission denied` quand tu tapes `./simu …`** : tape `sh simu …` à la place (par exemple `sh simu aide`). Cela fait la même chose.
- **« .NET n'est pas installé »** ou **« a besoin du kit .NET 10 »** : suis le guide `operations/guides/01-installer-le-necessaire.md`, ferme le Terminal, rouvre-le, relance.
- **« La bibliothèque de tests n'a pas pu être téléchargée »** : vérifie la connexion à internet et relance `./simu verifier`. Seule cette commande a besoin d'internet, et seulement la première fois.
- **Tout autre message** : copie-le en entier et donne-le au CEO.

## Windows

Le fichier `simu.cmd` est écrit pour Windows, mais il est **non essayé** : aucune machine Windows n'a servi à le lancer.

## Si la forme courte ne marche pas

La forme longue fait la même chose, sans le lanceur :

```
dotnet run --project src/Commande -c Release -- match --graine 42
```
