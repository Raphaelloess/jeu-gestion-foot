# Vérification : le socle du prototype (`jeu/`, commit 02eb5b1)

Fiche de mission : `memoire/missions/2026-12-10-socle.md`. Consigne : `memoire/seances/2026-12-10-socle/chef-bon-sens.md`, section 1, complétée par le CEO (266 tests, reprises R1 à R3, priorités du CTO).

VERDICT : ACCEPTÉ sous Linux (les huit critères sont constatés), avec une retouche de texte dans `jeu/LISEZMOI.md` (écart 1). Tout ce qui touche le Mac, Safari et Windows est NON VÉRIFIABLE ici.

Machine : Linux, 4 cœurs, kit .NET 10.0.115. Je n'ai rien corrigé. Toute modification a été faite dans une copie, `/tmp/socle`, supprimée à la fin. `jeu/sorties/` est vidé. `git status` ne montrait rien avant que j'écrive ce rapport.

## Ce que j'ai réellement fait

### C1. `./simu verifier` : CONSTATÉ

```
$ ./simu verifier
Tests réussis  : 266
Tests en échec : 0

RÉSULTAT : TOUS LES TESTS PASSENT (266 sur 266).
[code de sortie : 0]
```

Le fichier `sorties/verifier/resultats.trx` compte bien 266 tests réussis. Les trois tests exigés existent :

- même graine, même suite : `tests/Noyau/TestsDuHasard.cs`, `MemeGraine_MemeSuite` ;
- même graine, même empreinte : `tests/Match.Factice/TestsDuMoteurFactice.cs`, `MemeGraine_MemeEmpreinte` ;
- graine différente, empreinte différente : même fichier, `GraineDifferente_EmpreinteDifferente`.

Les tests savent échouer (tout dans la copie) :

| Ce que j'ai cassé | Ce que `./simu verifier` a rendu |
|---|---|
| Référence de la graine 42 faussée (`…63b1` devient `…63b2`) dans `tests/references/empreintes-factice.json` | 1 échec sur 266, nommé « Références : l'empreinte de la graine est retrouvée, caractère pour caractère (graine: 42) », les deux empreintes affichées, code de sortie 1 |
| Référence de `tests/references/mathematiques.json` faussée | 1 échec, « Maths : empreinte au bit près sur la grille de référence » |
| Moteur factice modifié (« court » et « long » inversés, réglage non lu plus déclaré) | 5 échecs : les quatre références (graines 1, 42, 43, 2026) et « le réglage tactique non lu […] est déclaré dans l'en-tête », code 1 |
| `ballon.hauteur_max` laissé à 3 | 7 échecs, dont « les fichiers de réglages par défaut n'ont pas été modifiés », qui nomme le fichier et dit de remettre la valeur |

Après chaque essai, la copie a été remise à l'identique du dépôt (contrôlé par `diff`), et elle rendait de nouveau 266 sur 266.

### C2. `./simu match` : CONSTATÉ

```
$ ./simu match --graine 42      (deux fois)
Match joué : 54000 pas simulés, 1537 événements.
Empreinte : 2bc9.97be.63b1
[code de sortie : 0]

$ ./simu match --graine 43
Match joué : 54000 pas simulés, 1529 événements.
Empreinte : 174b.5453.2b8d
[code de sortie : 0]
```

Sept lignes à chaque fois, comme l'annonce le LISEZMOI. Le journal pèse 51 605 922 octets. Avec `--sans-positions`, lancé depuis un autre dossier : même empreinte, fichier de 227 Ko. La forme longue (`dotnet run --project src/Commande -c Release -- match --graine 43`) et `sh simu aide` marchent aussi.

### C3. `./simu rejouer` et la page : CONSTATÉ

```
$ ./simu rejouer --graine 42 --sans-ouvrir      (deux fois)
Match rejoué à partir de la graine 42.
Identique au journal enregistré : OUI
Empreinte : 2bc9.97be.63b1
Page écrite dans : sorties/matchs/match-42.html
[code de sortie : 0]
```

Graine 7, dans la copie : première fois « Aucun journal enregistré pour cette graine : rien à comparer. », seconde fois « OUI », empreinte `9cfa.9147.c61c`.

Les deux pages (graines 42 et 7) ont été ouvertes par moi dans Chromium sans fenêtre, réseau coupé, avec un script Playwright écrit pour l'occasion :

- bandeau « MOTEUR FACTICE : ce n'est pas encore du football », rouge, collé en haut ;
- 11 ronds bleus et 11 carrés jaunes numérotés de 1 à 11, un ballon, terrain vert ;
- boutons « Lecture | Pause | Retour au début | ×1 | ×2 | ×4 | ×8 | ×16 | ×32 | ×64 » ;
- Lecture pendant 2 secondes : l'horloge passe du pas 0 au pas 20, le ballon et les pastilles ont bougé ;
- Pause : rien ne bouge pendant 1,5 seconde ;
- ×64 pendant 2 secondes : environ 1 320 pas gagnés, contre 20 à ×1 ;
- clic sur une ligne d'événement : le match saute à ce moment, la ligne passe en jaune, le cercle rouge apparaît ;
- aucune erreur dans la console, cadre d'erreur caché, le mot « http » absent de la page, une seule requête : le fichier lui-même.

J'ai aussi regardé une capture d'écran de la page de la graine 7 : elle correspond aux six points du LISEZMOI.

Positions comparées au journal, lues ligne par ligne dans le fichier : 115 positions pour la graine 7 (pas 0, 1, 777, 30000, 54000 : le ballon et les 22 pastilles) et 69 pour la graine 42 (pas 0, 12345, 54000). Écart maximal : 0 centimètre.

La page suit le journal : dans une copie du journal de la graine 7, j'ai remplacé la position du numéro 1 de l'équipe A au pas 777 (`[4.21,-11.94]` devient `[0.00,0.00]`), puis refabriqué la page à partir de ce fichier. La page montre ce joueur en 0,0 au pas 777, et à sa place d'origine aux pas 776 et 778. Aucune commande de `./simu` ne fabrique une page à partir d'un journal choisi : j'ai appelé la fabrique de page de la copie par un petit programme jetable.

Ce même journal modifié, remis à la place du journal enregistré :

```
$ ./simu rejouer --graine 7 --sans-ouvrir
Identique au journal enregistré : NON
Empreinte écrite à la fin du journal enregistré : 9cfa.9147.c61c
Empreinte du match rejoué : 9cfa.9147.c61c
L'ancien journal est gardé dans : sorties/matchs/match-7.journal.ancien.jsonl
[code de sortie : 1]
```

### C4. `./simu lot --matchs 1000` : CONSTATÉ

Dans le dépôt, 1 min 29 s : le tableau est celui du LISEZMOI au caractère près, « 6 verts sur 6. », « anomalies techniques 0, attendu 0. CORRECT », code 0. Dans `matchs.csv`, les graines 7, 42 et 43 portent les empreintes des commandes `match` et `rejouer`.

Manipulation suivie avec le LISEZMOI seul, dans la copie (`"valeur": 2,` devient `"valeur": 3,` sous `"ballon.hauteur_max"`) :

```
ESSAI-6   hauteur_moyenne_du_ballon      1.9073     de 1.2 à 1.35 mètres                   ROUGE
5 verts sur 6. 1 rouge.
  Empreinte des réglages   : fa30.c696.1165      (donnees/factice/reglages.json)
```

Les cinq autres lignes du tableau n'ont pas bougé (comparaison par `diff` des deux `tableau.txt`). Une quatrième ligne change aussi : voir l'écart 1.

Valeur remise à 2, puis seuil changé (maximum d'ESSAI-1 : 1050 devient 990) : seule ESSAI-1 passe ROUGE (« de 950 à 990 rebonds par match »), l'empreinte des seuils change, l'empreinte des réglages est revenue à `bbc6.3e4f.e830`, les cinq autres lignes sont celles du premier tableau.

En plus : une virgule dans un seuil arrête la commande avec un message en français (code 1) ; une grandeur inconnue donne « NON MESURÉ (grandeur inconnue du module Mesures) ».

### C5. Le moteur factice derrière la porte unique : CONSTATÉ, par lecture

Lus en entier : `src/Match.Contrat/Moteur.cs`, `src/Match.Contrat/Entree.cs`, `src/Match.Factice/MoteurFactice.cs` ; le début de `src/Mesures/MesuresDUnMatch.cs` ; tous les fichiers de projet.

- Une seule porte : `IMoteurDeMatch.Jouer(EntreeDuMatch)`, qui rend les lignes du journal. L'entrée porte la graine, les équipes avec leurs réglages tactiques, les conditions, les réglages du moteur.
- Le moteur factice : des pastilles qui marchent vers une cible tirée au hasard, un ballon qui rebondit sur les bords et qu'une pastille proche dévie, des « signaux », une hauteur en vague. Aucun but, aucun score, aucune passe, aucun tir, aucune règle de la spécification. Il ne lit aucun fichier ni l'heure.
- Moteur avant résultat : rien n'est tiré d'abord puis habillé. Il n'y a d'ailleurs ni score ni issue de match.
- Mesures : son projet ne dépend que du Noyau et de Match.Contrat ; son calcul reçoit les lignes du journal et rien d'autre. Un test d'architecture le surveille.
- « MOTEUR FACTICE » est affiché par `aide`, `match`, `rejouer`, `lot`, dans `tableau.txt` et sur la page. Voir l'écart 4 pour `verifier`.

### C6. Affichages du rapport `tech-outils` comparés aux miens : CONSTATÉ

- `./simu lot --matchs 20 --premiere-graine 2001` : les six lignes sont identiques (ESSAI-2 à 9.48, ROUGE).
- Lignes des graines 7 et 42 de `matchs.csv` : identiques, colonne par colonne.
- `./simu aide` : identique. Les cinq messages d'erreur : identiques.
- Seule différence, voulue : scénario inconnu sous `lot` (reprise R3).

### C7. Dépendances et version figée : CONSTATÉ, sauf l'essai du kit du Mac

Aucun paquet dans les huit projets de `src/`. `tests/Tests.csproj` en a trois, tous de la bibliothèque de tests, versions exactes : `Microsoft.NET.Test.Sdk` 17.14.1, `xunit` 2.9.3, `xunit.runner.visualstudio` 3.1.4.

`global.json` demande `10.0.100` avec `rollForward: latestFeature`. D'après la règle de .NET telle que je la connais (non relue sur la documentation aujourd'hui), cela accepte tout kit 10.0 à partir de 10.0.100, donc 10.0.405. NON VÉRIFIABLE par essai : ce kit n'est pas installable ici. Essai inverse fait dans la copie : en exigeant 10.0.200, le kit 10.0.115 est refusé, avec le message français prévu, la liste des kits trouvés et le code 1.

### C8. Les cinq erreurs : CONSTATÉ

Toutes en français, sur le canal d'erreur, code de sortie 1, aucune trace brute, chacune dit quoi faire :

| Cas | Première ligne affichée |
|---|---|
| .NET absent | `ERREUR : .NET n'est pas installé sur cet ordinateur (le programme « dotnet » est introuvable).` puis le renvoi au guide (qui existe) |
| Commande inconnue (`macth`) | `ERREUR : Commande inconnue : « macth ».` puis la liste des commandes |
| Graine `abc` | `ERREUR : La graine « abc » n'est pas un nombre entier.` puis un exemple |
| Réglages absents | `ERREUR : Fichier introuvable : donnees/factice/reglages.json` puis « remets-le en place » |
| Réglages mal formés | `ERREUR : Fichier mal formé : donnees/factice/reglages.json, ligne 22` puis « Corrige cette ligne (ou la précédente) » |

Essayés en plus, même tenue : graine `4,2`, graine négative, graine absente, fichier vide, valeur en texte, clé retirée, nombre de matchs `abc` et `0`.

### Les trois reprises du CTO : CONSTATÉ

- R1 : le test « Journal (reprise R1) : une trame porte des champs ajoutés à son niveau » existe. En retirant la lecture de ces champs dans la copie, il échoue (attendu `["periode", "sens", "arret"]`, obtenu `[]`).
- R2 : le test « Commande lot (reprise R2) » existe. En forçant le code de sortie à 0 dans la copie, il échoue (attendu 1, obtenu 0).
- R3 : `./simu lot --matchs 10 --scenario inconnu` affiche « Exemple : ./simu lot --matchs 1000 --scenario essai » ; sous `rejouer`, « Exemple : ./simu rejouer --graine 42 --scenario essai ». En remettant l'ancien exemple dans la copie, le test « Erreur (reprise R3) » échoue.
- Aucune empreinte n'a bougé : 42, 43 et 7 sont celles des références et des rapports.

### Règles fixes et dépôt

- Noms réels : recherche d'une quarantaine de noms de clubs, de joueurs et de compétitions dans `jeu/` (hors `bin`, `obj`, `sorties`) : aucun. Les équipes s'appellent « Équipe A » et « Équipe B », les joueurs sont des numéros.
- Dépôt : `jeu/simu` est en mode 100755 ; `bin/`, `obj/` et `sorties/` sont écartés par `jeu/.gitignore` et aucun de leurs fichiers n'est suivi.

## Constats

1. Il existe : conforme. `jeu/`, le lanceur, `LISEZMOI.md`, `tests/references/` (deux fichiers), les rapports de livraison.
2. Il est complet : conforme aux huit critères. Les modules du moteur à agents et du repli ne sont pas créés : ils sont hors mission.
3. Il marche : conforme sous Linux, tout relancé.
4. Règles fixes : conforme.
5. Raphaël peut le vérifier : conforme, à l'écart 1 près. J'ai suivi le LISEZMOI seul pour `match`, `rejouer`, la page et la manipulation du lot.

## À reprendre

Aucun de ces écarts ne porte sur un critère d'acceptation.

1. **`jeu/LISEZMOI.md`, manipulation du lot, étape 4.** Le texte dit « Trois lignes ont changé, et seulement celles-là ». J'en compte quatre : la ligne `  Tests verts sur le total : 5 sur 6`, dans le bloc « À recopier dans le compteur de cycles », change aussi. Attendu : la citer, ou dire « dans le tableau ». Auteur : `tech-outils`. À faire avant la fiche de test, puisque Raphaël compare mot pour mot.
2. **Moteur inconnu sous `lot` et `rejouer`.** `./simu lot --matchs 10 --moteur agents` affiche « Exemple : ./simu match --graine 42 --moteur factice ». Même défaut que R3, déjà signalé par son auteur, laissé au CTO.
3. **Erreur hors des cinq cas.** Quand le dossier `sorties` ne peut pas être créé (essai : un fichier nommé `sorties`), la commande affiche « ERREUR IMPRÉVUE : copie ce message et donne-le au CEO. » puis une trace technique en anglais, code 2. La consigne en français est là, la trace aussi. À décider par le CTO : un disque plein sur le Mac donnerait sans doute cet affichage (non essayé).
4. **`./simu verifier` n'affiche pas « MOTEUR FACTICE ».** Le critère 5 dit « partout ». La commande ne joue aucun match à l'écran : je le signale sans le compter comme un manque.
5. **`jeu/sorties/` n'était pas vide à mon arrivée** (un journal et une page de la graine 42), alors que le rapport de reprise le disait vidé. Fichiers non suivis, sans conséquence. Vidé à la fin.

## Ce qui n'a pas pu être vérifié

- Le Mac : les empreintes, le tableau du lot, la durée, le kit 10.0.405.
- Safari, et l'ouverture automatique de la page : toujours lancé avec `--sans-ouvrir`, page vue dans Chromium seulement.
- Windows et `simu.cmd` : non lancés.
- Le premier téléchargement de la bibliothèque de tests : elle était déjà sur la machine.
- La règle `latestFeature` : non relue sur la documentation de .NET aujourd'hui.

## Comment Raphaël peut contrôler lui-même

Dans le Terminal, depuis `jeu/` :

- `./simu verifier` : la dernière ligne doit être `RÉSULTAT : TOUS LES TESTS PASSENT (266 sur 266).`
- `./simu match --graine 42` : la ligne `Empreinte : 2bc9.97be.63b1`.
- `./simu rejouer --graine 42`, deux fois : la seconde fois, `Identique au journal enregistré : OUI`, puis la page avec le bandeau rouge.
- `./simu lot --matchs 1000` : six lignes `VERT`, puis `6 verts sur 6.`

Une empreinte différente sur le Mac n'est pas une erreur de sa part : c'est le renseignement attendu.
