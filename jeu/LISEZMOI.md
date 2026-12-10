# simu : le banc d'essai du moteur de match

Première version, écrite à la tâche 1 du socle (2026-12-10). Pour l'instant, c'est le **MOTEUR FACTICE** qui joue : des pastilles qui se promènent et un ballon qui rebondit. **Ce n'est pas du football.** Il sert à prouver que la chaîne marche : lancer, rejouer à l'identique, voir, mesurer.

## Où se placer

Ouvre le Terminal et place-toi dans le dossier `jeu/` du dépôt (le guide `operations/guides/01-installer-le-necessaire.md` dit où le dépôt est rangé). Toutes les commandes se tapent depuis ce dossier.

La première fois, une ligne « Préparation… » s'affiche et la commande met jusqu'à une minute à partir : elle prépare le programme. Ensuite, elle part tout de suite.

## Les commandes

| Commande | Ce qu'elle fait | Ce que tu dois voir |
|---|---|---|
| `./simu aide` | Affiche la liste des commandes | La liste, en français |
| `./simu verifier` | Lance tous les tests automatiques. La première fois, il faut internet (la bibliothèque de tests se télécharge) | Une dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT` |
| `./simu match --graine 42` | Joue un match et écrit son journal dans `sorties/matchs/match-42.journal.jsonl` | Sept lignes, dont une ligne `Empreinte :` |
| `./simu rejouer --graine 42` | **Pas encore construite** (étape S4 du socle) | `commande pas encore construite` |
| `./simu lot --matchs 1000` | **Pas encore construite** (étape S5 du socle) | `commande pas encore construite` |

## Ce qu'il faut vérifier avec `match`

1. Lance `./simu match --graine 42` deux fois : la ligne `Empreinte :` doit être **la même, caractère pour caractère**.
2. Lance `./simu match --graine 43` : l'empreinte doit être **différente**.
3. L'empreinte de la graine 42 doit être celle que donne le rapport de livraison (obtenue sous Linux). Si elle diffère sur ton Mac : copie les deux et donne-les au CEO.

Options : `--moteur <nom>` et `--scenario <nom>` remplacent, le temps d'une commande, ce que dit le fichier `donnees/par-defaut.json`. `--sans-positions` n'écrit pas les positions dans le fichier ; l'empreinte ne change pas.

## Les fichiers que tu peux ouvrir

- `donnees/par-defaut.json` : le moteur et le scénario pris quand la commande n'en nomme pas.
- `donnees/factice/reglages.json` : les valeurs de réglage du moteur factice, chacune avec son unité et ce qu'elle change. Changer une valeur change le match, donc l'empreinte. **Remets la valeur d'origine ensuite** : sinon `./simu verifier` te le signalera.
- `sorties/` : tout ce que produisent les commandes. Ce dossier peut être vidé à tout moment : tout s'y refabrique. Le journal d'un match complet pèse environ 50 Mo.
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
