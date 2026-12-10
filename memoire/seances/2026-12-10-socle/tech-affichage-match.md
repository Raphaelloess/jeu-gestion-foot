# Le Développeur affichage du match (`tech-affichage-match`)

Mission « socle du prototype », 2026-12-10, tâche 2 sur 3 (étape S4 : la Visionneuse et la commande rejouer). Ce fichier ne contient que ce que cet agent a dit, mot pour mot.

## Rapport

```
FAIT : le module Visionneuse fabrique, à partir du fichier d'un journal, une page HTML autonome (terrain,
ronds, carrés, ballon, horloge, lecture, pause, sept vitesses, barre, liste d'événements cliquable, panneau
En-tête, bandeau tiré de l'en-tête). La commande ./simu rejouer est construite, avec ses trois cas.
./simu verifier : 200 tests réussis sur 200. Empreinte de la graine 42 : 2bc9.97be.63b1, celle de la tâche 1.

FICHIERS
  Créés :
    jeu/src/Visionneuse/Visionneuse.csproj, FabriqueDePage.cs
    jeu/src/Visionneuse/modele/page.html, style.css, visionneuse.js
    jeu/src/Commande/OuvertureDuNavigateur.cs
    jeu/tests/Visionneuse/TestsDeLaVisionneuse.cs, jeu/tests/Commande/TestsDeRejouer.cs
    memoire/seances/2026-12-10-socle/tech-affichage-match.md (ce rapport)
  Modifiés :
    jeu/src/Commande/Commandes/CommandeRejouer.cs (le bouche-trou est remplacé), CommandeAide.cs (une option)
    jeu/src/Commande/Commande.csproj, jeu/tests/Tests.csproj, jeu/Simu.slnx (le module est branché)
    jeu/tests/Architecture/TestsDArchitecture.cs (trois tests ajoutés)
    jeu/tests/Commande/TestsDesCommandes.cs (rejouer retirée du test « pas encore construite »)
    jeu/simu (voir TOUCHÉ HORS DE MA TÂCHE), jeu/LISEZMOI.md
  Hors du dépôt (jeu/sorties/ est ignoré) : trois captures d'écran, voir plus bas.

COMMENT VÉRIFIER
  Commande à copier (depuis le dossier jeu/) : ./simu verifier
  Ce que tu dois voir : « RÉSULTAT : TOUS LES TESTS PASSENT (200 sur 200). »
  Commande à copier : ./simu rejouer --graine 42      (deux fois de suite)
  Ce que tu dois voir : la première fois « Aucun journal enregistré pour cette graine : rien à comparer. »
  (ou « Identique au journal enregistré : OUI » si ./simu match --graine 42 a déjà été lancé) ; la seconde fois
  « Identique au journal enregistré : OUI ». Les deux fois « Empreinte : 2bc9.97be.63b1 », puis une page
  s'ouvre dans le navigateur. Ce qu'on doit y voir est détaillé plus bas, point par point.
  Si tu vois autre chose : copie le message et donne-le au CEO.

À VALIDER PAR RAPHAËL
  Aucun point de conception : la page est un outil de diagnostic, elle n'ajoute aucune règle de jeu.
  Les choix ci-dessous sont techniques, pour le CTO.

CE QUI RESTE
  - Page non ouverte dans Safari : non lancé. La session n'a que Chromium (le moteur WebKit de Playwright
    est absent, rien n'a été installé). La page n'emploie que du HTML, du SVG et du JavaScript anciens
    (pas de module, pas de fonction récente), mais seul le Mac le prouvera.
  - L'ouverture automatique n'a jamais été vue : « open » (macOS) non lancé, « xdg-open » absent de la
    session. Ce qui a été vu : le cas « rien ne peut s'ouvrir », qui donne le chemin de la page.
  - Ce que fait le script dans le navigateur (tri, dessin, lecture, clic) n'est pas contrôlé par
    ./simu verifier : il faudrait un navigateur ou une bibliothèque de plus. Les tests contrôlent ce que la
    page contient ; le comportement a été contrôlé à la main dans Chromium (détail plus bas).
  - jeu/simu.cmd (Windows) : non touché, non essayé. Il prépare à chaque lancement, donc il n'a pas besoin
    du changement fait dans jeu/simu.
  - Rien de la demande 8 (état du ballon, jeu effectif, phase, motif, calques, « GARDIEN PROVISOIRE ») :
    hors de cette tâche. La page ignore déjà sans erreur les champs qui les porteront.
  - Mesures, Lot, commande lot : tâche 3.
```

## CE QUE RAPHAËL DOIT VOIR DANS LA PAGE, point par point

Après `./simu rejouer --graine 42`, dans la page `sorties/matchs/match-42.html` :

1. Tout en haut, un bandeau rouge sur toute la largeur : « MOTEUR FACTICE : ce n'est pas encore du football ». Il reste collé en haut quand on fait défiler la page.
2. Le titre « Match rejoué, graine 42 : Équipe A (ronds) contre Équipe B (carrés) », puis une ligne : « Équipe A : 11 joueurs, ronds bleus. Équipe B : 11 joueurs, carrés jaunes. Ballon : rond blanc. Terrain : 105,00 m sur 68,00 m. 10 pas par seconde. 54001 trames dans le journal. »
3. Les boutons « Lecture », « Pause », « Retour au début », puis « Vitesse : ×1 ×2 ×4 ×8 ×16 ×32 ×64 », puis l'horloge « 00:00 » suivie de « sur 90:00 · pas 0 sur 54000 ». Le bouton actif est noir.
4. Une barre sur toute la largeur, pour se déplacer dans le match.
5. Un terrain vert avec ses lignes blanches (bord, ligne médiane, rond central, deux surfaces, deux buts) ; onze ronds bleus et onze carrés jaunes numérotés de 1 à 11 ; un petit rond blanc bordé de noir, le ballon. Sous le terrain : « Ballon : hauteur … m. »
6. Après un clic sur « Lecture » : l'horloge avance, les pastilles et le ballon bougent. À ×64, quatre-vingt-dix minutes passent en une minute et demie environ. « Pause » fige tout.
7. À droite, « Événements (1537) » : une liste qui défile toute seule ; la ligne du dernier événement atteint est en jaune. Un clic sur une ligne fait sauter le match à ce moment ; un cercle rouge marque l'endroit de l'événement sur le terrain pendant deux secondes de match.
8. En bas, le panneau « En-tête du journal (tel qu'il est écrit dans le fichier) » : dix lignes pour ce journal (format, version_format, moteur, graine, pas_par_seconde, terrain, equipes, fournit, reglages_tactiques_non_lus, empreintes).
9. Touches : espace pour lecture ou pause, flèches gauche et droite pour cinq secondes.
10. Si un cadre jaune bordé de rouge apparaît avec « La page a rencontré une erreur : … Copie ce message et donne-le au CEO. » : faire ce qu'il dit.

## LA PAGE DANS UN NAVIGATEUR : ce qui a été vu

Navigateur : Chromium sans fenêtre, par Playwright, déjà présent dans la session. Rien n'a été installé. Fenêtre de 1400 sur 900. Page ouverte par son adresse de fichier, comme un double-clic.

Sur la page du match complet de la graine 42 (dernière version du code) :

- chargement en 0,5 seconde ; aucun message dans la console, aucune erreur de page ; une seule requête, celle du fichier lui-même ;
- bandeau : « MOTEUR FACTICE : ce n'est pas encore du football », visible, en haut ; zone d'erreur cachée ;
- 11 ronds (numéros 1 à 11), 11 carrés, 1 ballon ; 1537 lignes d'événements ; 10 lignes dans le panneau En-tête ;
- au départ : horloge « 00:00 », « sur 90:00 · pas 0 sur 54000 », ballon en (0 ; 0), joueur 1 de l'équipe A en (−22,32 m ; −0,35 m), ce qui est la première trame du journal ;
- après un clic sur « Lecture » et 3 secondes d'attente à ×1 : horloge « 00:03 », pas 30, ballon et joueur déplacés ;
- après un clic sur « ×64 » et 3 secondes : horloge « 03:16 », pas 1961 ;
- après « Pause » : pas 1993, et toujours 1993 une seconde plus tard ;
- clic sur la onzième ligne d'événements : horloge « 00:37 », pas 376, la ligne « 00:37 essai_rebond → bord_de_largeur » devient la ligne courante ;
- barre mise au milieu : horloge « 45:00 », pas 27000.

Sur des pages fabriquées à partir du petit journal des tests (terrain de 30 m sur 20 m, trois joueurs contre deux, événements écrits dans le désordre) :

- 3 ronds (numéros 4, 7, 9) et 2 carrés (1, 2), aux positions exactes du journal ; au pas 1, la trame écrite dans le désordre est bien rangée par numéro ; en lecture, entre deux pas, le ballon est entre les deux positions voisines ;
- les deux événements sont affichés dans l'ordre des pas, à l'inverse de l'ordre du fichier ;
- terrain réduit : le bord, la ligne médiane et le rond central seulement (les surfaces ne sont pas dessinées quand le terrain est trop petit pour elles) ;
- même journal avec le moteur « agents » dans l'en-tête : bandeau gris « Moteur agents, version 3 », pas de « MOTEUR FACTICE » ;
- journal sans positions : aucun joueur, aucun ballon, un avis jaune qui le dit, les événements restent ;
- page abîmée exprès (une trame raccourcie) : « La page a rencontré une erreur : la trame numéro 1 n'a pas la longueur attendue (24 octets au lieu de 30). Copie ce message et donne-le au CEO. » ; le bandeau et le panneau En-tête restent visibles ;
- script cassé exprès (faute de syntaxe) : « La page a rencontré une erreur : Uncaught SyntaxError: Unexpected token '=' (ligne 152 …). Copie ce message et donne-le au CEO. » La page n'est pas blanche.

Captures (hors du dépôt) : `jeu/sorties/capture-visionneuse-graine-42.png` (match complet, à la 45e minute), `jeu/sorties/capture-visionneuse-petit-terrain.png`, `jeu/sorties/capture-visionneuse-erreur.png`.

## POIDS MESURÉS

| Fichier | Octets | En clair |
|---|---|---|
| `sorties/matchs/match-42.journal.jsonl` | 51 605 922 | 51,6 Mo, 55 540 lignes |
| `sorties/matchs/match-42.html` | 7 437 664 | 7,4 Mo, soit sept fois moins que le journal |
| `sorties/matchs/match-2026.html` | 7 443 559 | 7,4 Mo |
| page du petit journal des tests (3 trames) | 29 234 | le poids du modèle seul : 29 Ko |

La page reste sous la vingtaine de mégaoctets : aucun remède n'est nécessaire. Si un moteur futur la faisait dépasser (terrain de plus de 327 mètres, ou bien davantage de joueurs), le remède le plus simple, sans toucher au journal, serait de ranger dans la page l'écart d'une trame à la suivante au lieu de la position : environ moitié moins. Non fait, non nécessaire.

Durées mesurées dans la session : `./simu rejouer --graine 42` prend environ 3 secondes (8 la première fois, avec la préparation) ; la page s'ouvre en une demi-seconde dans Chromium.

## CHOIX TECHNIQUES À REPORTER DANS LE PLAN

1. **Le dessin est en SVG**, pas en canevas : chaque pastille est un élément de la page. On peut donc les compter et lire leur position depuis un outil de contrôle. Le repère du dessin est en centimètres, celui du journal : aucune conversion.
2. **Rangement des positions dans la page.** Une ligne par trame, en base 64 : le pas sur quatre octets, puis, en centimètres entiers, le ballon (x, y, hauteur) et chaque joueur (x, y) dans l'ordre de l'en-tête, équipe A puis équipe B, petit bout d'abord. Deux octets par valeur tant que tout tient dans ±327 mètres ; quatre sinon (choisi tout seul, écrit dans la page). La plus petite valeur du format veut dire « joueur absent de cette trame ».
3. **Les événements et l'en-tête sont recopiés dans la page tels que le journal les écrit** (par l'unique écrivain du contrat), champs inconnus compris. C'est le script qui choisit ce qu'il lit (pas, genre, joueur, equipe, position, issue) et qui trie.
4. **Le modèle de la page est rangé dans le programme** (ressources du module Visionneuse) : la page se fabrique sans chercher de fichier. Conséquence : le lanceur doit refaire la préparation quand le modèle change (voir TOUCHÉ HORS DE MA TÂCHE).
5. **Le bandeau.** La Visionneuse ne connaît aucun moteur, mais elle connaît un nom : `factice`. Ce nom dans l'en-tête donne le bandeau rouge « MOTEUR FACTICE : ce n'est pas encore du football » (le mot FACTICE est le nom du moteur mis en majuscules, pas un texte fixe). Tout autre moteur a un bandeau gris « Moteur <nom>, version <n> ». Le bandeau et le panneau En-tête sont écrits par le programme, pas par le script : ils restent visibles même si le script échoue.
6. **« Identique » veut dire** : même en-tête, mêmes lignes d'événements et même ligne de fin dans le même ordre, et mêmes trames quand le journal enregistré en contient. Comparé par empreintes, sans garder les journaux en mémoire. Un journal enregistré par `match --sans-positions` est comparé sur ses événements et sa ligne de fin, et la commande le dit.
7. **« Ce n'est pas le même match » veut dire** : la ligne d'en-tête diffère (moteur, version, graine, terrain, équipes, empreintes des réglages, des équipes, des tactiques ou des conditions). La commande dit ce qui diffère.
8. **Le nouveau journal s'écrit d'abord à côté** (`….journal.jsonl.en-cours`), puis remplace l'ancien : un rejeu interrompu ne détruit pas le journal enregistré.
9. **Écarts avec la maquette 2 du plan**, à accepter ou à défaire :
   - une ligne « Empreinte : … » est ajoutée aussi dans le cas « OUI » ;
   - en cas de « NON » : code de sortie 1, l'ancien journal est gardé sous `match-<graine>.journal.ancien.jsonl`, et la commande demande de tout copier au CEO ;
   - un quatrième cas : journal enregistré inutilisable (pas un journal, coupé, ou d'un format plus récent) → « rien à comparer », avec la raison, jamais « NON » ;
   - quand le navigateur ne s'ouvre pas, ou avec `--sans-ouvrir`, le chemin complet de la page est affiché seul sur sa ligne.
10. **Les tracés du terrain** (surfaces, point de réparation, buts, rond central) sont des tailles de dessin écrites dans le script, tirées des Lois du jeu, citées de mémoire et non relues. Ils ne sont dessinés que si le terrain est assez grand. Ils ne viennent pas du journal : si un moteur doit un jour les fournir, il faudra un champ d'en-tête.
11. **La taille des pastilles** suit la taille du terrain (elles gardent la même taille à l'écran sur un terrain réduit). Sur 105 mètres, une pastille fait 1,10 m de rayon : plus grande qu'un joueur, pour que le numéro se lise.
12. **Un test joue un match complet** (« un match complet tient dans une page de moins de vingt mégaoctets ») : `./simu verifier` prend quelques secondes de plus.
13. **Le journal écrit par rejouer a toujours les positions**, même si le journal enregistré n'en avait pas.

## TOUCHÉ HORS DE MA TÂCHE

- **`jeu/simu`** (le lanceur de la tâche 1) : la liste des fichiers dont le changement relance la préparation reçoit `*.html`, `*.css` et `*.js`. Sans cela, une retouche du modèle de la page ne serait pas prise en compte. Un test d'architecture le surveille. Rien d'autre n'y est changé.
- **`jeu/tests/Commande/TestsDesCommandes.cs`** : le test « rejouer et lot répondent pas encore construite » ne garde que `lot`.
- **Rien dans** Noyau, Match.Contrat, Donnees, Match.Factice, `tests/references/`, `technique/`, `specs/`, `operations/`. Aucune dépendance nouvelle. Aucun commit, aucun `git add`.
- **Aucune empreinte de référence n'a bougé** : les tests des références passent, et les graines 42 et 2026 donnent `2bc9.97be.63b1` et `f69f.58f7.8abf`, comme dans le rapport de la tâche 1.
- **Laissé dans `jeu/sorties/`** (ignoré par le dépôt) : les journaux et les pages des graines 42 et 2026, et les trois captures.

## UN REFUS DE LA SESSION, ET CE QUI A ÉTÉ FAIT À LA PLACE

La consigne demandait `rm -rf sorties ; ./simu rejouer --graine 42`, puis de provoquer le cas « ce n'est pas le même match ». La commande groupée qui faisait les deux (vider `sorties/` et changer une valeur dans `donnees/factice/reglages.json` du dépôt) a été refusée par le garde-fou de la session. Elle n'a pas été contournée. À la place :

- dans le dépôt, le cas « rien à comparer » est montré avec une graine jamais jouée (2026), sans rien effacer ;
- le dossier `jeu/` a été recopié dans `/tmp/controle/copie` (sans `bin`, `obj` ni `sorties`), et la suite demandée y a été lancée : premier rejeu sans dossier `sorties`, second rejeu, valeur de réglage changée dans la copie, remise, contrôle final. Le fichier de réglages du dépôt n'a jamais été touché.

Plus tôt dans la session, pendant la mise au point, `rm -rf sorties/matchs ; ./simu rejouer --graine 42` avait été lancé dans le dépôt et avait affiché « Aucun journal enregistré pour cette graine : rien à comparer. » et « Empreinte : 2bc9.97be.63b1 ».

## COMMANDES LANCÉES

Toutes lancées dans la session, sous Linux, kit 10.0.115.

### Avant de coder (état laissé par la tâche 1)

```
$ dotnet --version
10.0.115

$ ./simu verifier
Vérification : lancement de tous les tests automatiques…
(La première fois, la bibliothèque de tests se télécharge : il faut internet, et une à deux minutes.)

Tests réussis  : 163
Tests en échec : 0

RÉSULTAT : TOUS LES TESTS PASSENT (163 sur 163).

$ ./simu match --graine 42
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Graine    : 42
Équipes   : Équipe A (ronds) contre Équipe B (carrés)
Match joué : 54000 pas simulés, 1537 événements.
Empreinte : 2bc9.97be.63b1
Journal écrit dans : sorties/matchs/match-42.journal.jsonl
```

### Dans le dépôt, code terminé

```

$ dotnet --version
10.0.115
[code de sortie : 0]

$ ./simu verifier
Préparation… (la première fois, cela peut prendre une minute)
Vérification : lancement de tous les tests automatiques…
(La première fois, la bibliothèque de tests se télécharge : il faut internet, et une à deux minutes.)

Tests réussis  : 200
Tests en échec : 0

RÉSULTAT : TOUS LES TESTS PASSENT (200 sur 200).
[code de sortie : 0]

$ ./simu rejouer --graine 42
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Match rejoué à partir de la graine 42.
Identique au journal enregistré : OUI
Empreinte : 2bc9.97be.63b1
Page écrite dans : sorties/matchs/match-42.html
Le navigateur n'a pas pu être ouvert depuis ici. Ouvre la page à la main : double-clique sur ce fichier :
/home/user/jeu-gestion-foot/jeu/sorties/matchs/match-42.html
[code de sortie : 0]

$ ./simu match --graine 42
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Graine    : 42
Équipes   : Équipe A (ronds) contre Équipe B (carrés)
Match joué : 54000 pas simulés, 1537 événements.
Empreinte : 2bc9.97be.63b1
Journal écrit dans : sorties/matchs/match-42.journal.jsonl
[code de sortie : 0]

$ ./simu rejouer --graine 42
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Match rejoué à partir de la graine 42.
Identique au journal enregistré : OUI
Empreinte : 2bc9.97be.63b1
Page écrite dans : sorties/matchs/match-42.html
Le navigateur n'a pas pu être ouvert depuis ici. Ouvre la page à la main : double-clique sur ce fichier :
/home/user/jeu-gestion-foot/jeu/sorties/matchs/match-42.html
[code de sortie : 0]

$ ./simu rejouer --graine 2026
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Match rejoué à partir de la graine 2026.
Aucun journal enregistré pour cette graine : rien à comparer.
Le match vient d'être joué. Journal écrit dans : sorties/matchs/match-2026.journal.jsonl
Empreinte : f69f.58f7.8abf
Page écrite dans : sorties/matchs/match-2026.html
Le navigateur n'a pas pu être ouvert depuis ici. Ouvre la page à la main : double-clique sur ce fichier :
/home/user/jeu-gestion-foot/jeu/sorties/matchs/match-2026.html
[code de sortie : 0]

$ ./simu rejouer --graine 2026 --sans-ouvrir
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Match rejoué à partir de la graine 2026.
Identique au journal enregistré : OUI
Empreinte : f69f.58f7.8abf
Page écrite dans : sorties/matchs/match-2026.html
Page non ouverte (option --sans-ouvrir). Pour la voir, double-clique sur ce fichier :
/home/user/jeu-gestion-foot/jeu/sorties/matchs/match-2026.html
[code de sortie : 0]

$ ./simu rejouer --graine abc
ERREUR : La graine « abc » n'est pas un nombre entier.
Écris-la en chiffres seulement, sans espace, sans point et sans virgule.
Exemple : ./simu rejouer --graine 42
[code de sortie : 1]

$ ./simu rejouer --graine 42 --moteur factice --scenario essai --sans-ouvrir
Moteur    : factice, version 1      (demandé par --moteur ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (demandé par --scenario)
Match rejoué à partir de la graine 42.
Identique au journal enregistré : OUI
Empreinte : 2bc9.97be.63b1
Page écrite dans : sorties/matchs/match-42.html
Page non ouverte (option --sans-ouvrir). Pour la voir, double-clique sur ce fichier :
/home/user/jeu-gestion-foot/jeu/sorties/matchs/match-42.html
[code de sortie : 0]

$ ./simu aide
simu : le banc d'essai du moteur de match.
Pour l'instant, c'est le MOTEUR FACTICE qui joue : ce n'est pas encore du football.

Commandes (à taper depuis le dossier jeu/) :
  ./simu match --graine 42      Joue un match et écrit son journal. Même graine, même empreinte.
  ./simu rejouer --graine 42    Rejoue un match par sa graine et le montre en pastilles dans le navigateur.
  ./simu lot --matchs 1000      Joue beaucoup de matchs et affiche le tableau vert ou rouge. PAS ENCORE CONSTRUITE.
  ./simu verifier               Lance tous les tests automatiques et dit s'ils passent.
  ./simu aide                   Affiche cette liste.

Options des commandes match, rejouer et lot :
  --moteur <nom>                Le moteur à utiliser, à la place de celui de donnees/par-defaut.json.
                                Moteurs construits : factice. Prévus, pas encore construits : agents, zones.
  --scenario <nom>              Le scénario à utiliser (qui joue contre qui), à la place de celui par défaut.
Option de la commande rejouer :
  --sans-ouvrir                 Fabrique la page sans ouvrir le navigateur, et donne son chemin.
Option de la commande match :
  --sans-positions              N'écrit pas les positions dans le fichier du journal. Le match et son empreinte ne changent pas.

Si une commande affiche autre chose que prévu : copie le message et donne-le au CEO.
[code de sortie : 0]

$ ls -l sorties/matchs/
total 115336
-rw-r--r-- 1 root root  7443559 Dec 10 14:47 match-2026.html
-rw-r--r-- 1 root root 51606935 Dec 10 14:47 match-2026.journal.jsonl
-rw-r--r-- 1 root root  7437664 Dec 10 14:47 match-42.html
-rw-r--r-- 1 root root 51605922 Dec 10 14:47 match-42.journal.jsonl
[code de sortie : 0]

$ grep -c http sorties/matchs/match-42.html
0
[code de sortie : 1]

$ grep -c -i 'www\.' sorties/matchs/match-42.html
0
[code de sortie : 1]
```

Note : `grep -c` affiche 0 et rend le code 1 quand il ne trouve rien ; c'est le résultat voulu (aucun « http », aucun « www. » dans la page).

### Dans la copie jetable `/tmp/controle/copie` : sorties vides, puis le cas « ce n'est pas le même match »

Comment le cas est provoqué : la valeur `12` du fichier `donnees/factice/reglages.json` de la copie passe à `13` entre deux rejeux, puis est remise à `12`.

```

$ ls sorties
ls: cannot access 'sorties': No such file or directory
[code de sortie : 2]

$ ./simu rejouer --graine 42
Préparation… (la première fois, cela peut prendre une minute)
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Match rejoué à partir de la graine 42.
Aucun journal enregistré pour cette graine : rien à comparer.
Le match vient d'être joué. Journal écrit dans : sorties/matchs/match-42.journal.jsonl
Empreinte : 2bc9.97be.63b1
Page écrite dans : sorties/matchs/match-42.html
Le navigateur n'a pas pu être ouvert depuis ici. Ouvre la page à la main : double-clique sur ce fichier :
/tmp/controle/copie/sorties/matchs/match-42.html
[code de sortie : 0]

$ ./simu rejouer --graine 42
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Match rejoué à partir de la graine 42.
Identique au journal enregistré : OUI
Empreinte : 2bc9.97be.63b1
Page écrite dans : sorties/matchs/match-42.html
Le navigateur n'a pas pu être ouvert depuis ici. Ouvre la page à la main : double-clique sur ce fichier :
/tmp/controle/copie/sorties/matchs/match-42.html
[code de sortie : 0]

$ sed -i 's/"valeur": 12,/"valeur": 13,/' donnees/factice/reglages.json && ./simu rejouer --graine 42 --sans-ouvrir
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Match rejoué à partir de la graine 42.
Le journal enregistré pour cette graine vient d'un autre moteur ou d'autres réglages : ce n'est pas le même match, rien à comparer.
Ce qui diffère : les réglages du moteur (empreinte enregistrée : bbc6.3e4f.e830 ; aujourd'hui : 064a.d050.80c8).
Le match vient d'être joué. Journal écrit dans : sorties/matchs/match-42.journal.jsonl (il remplace l'ancien)
Empreinte : 5a25.10d9.f2b2
Page écrite dans : sorties/matchs/match-42.html
Page non ouverte (option --sans-ouvrir). Pour la voir, double-clique sur ce fichier :
/tmp/controle/copie/sorties/matchs/match-42.html
[code de sortie : 0]

$ sed -i 's/"valeur": 13,/"valeur": 12,/' donnees/factice/reglages.json && ./simu rejouer --graine 42 --sans-ouvrir
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Match rejoué à partir de la graine 42.
Le journal enregistré pour cette graine vient d'un autre moteur ou d'autres réglages : ce n'est pas le même match, rien à comparer.
Ce qui diffère : les réglages du moteur (empreinte enregistrée : 064a.d050.80c8 ; aujourd'hui : bbc6.3e4f.e830).
Le match vient d'être joué. Journal écrit dans : sorties/matchs/match-42.journal.jsonl (il remplace l'ancien)
Empreinte : 2bc9.97be.63b1
Page écrite dans : sorties/matchs/match-42.html
Page non ouverte (option --sans-ouvrir). Pour la voir, double-clique sur ce fichier :
/tmp/controle/copie/sorties/matchs/match-42.html
[code de sortie : 0]

$ ./simu rejouer --graine 42 --sans-ouvrir
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Match rejoué à partir de la graine 42.
Identique au journal enregistré : OUI
Empreinte : 2bc9.97be.63b1
Page écrite dans : sorties/matchs/match-42.html
Page non ouverte (option --sans-ouvrir). Pour la voir, double-clique sur ce fichier :
/tmp/controle/copie/sorties/matchs/match-42.html
[code de sortie : 0]

$ diff -r donnees /home/user/jeu-gestion-foot/jeu/donnees && echo 'données de la copie identiques à celles du dépôt'
données de la copie identiques à celles du dépôt
[code de sortie : 0]
```

### Contrôle que les tests savent échouer

Deux fautes mises exprès dans `FabriqueDePage.cs` (x et y d'un joueur confondus ; bandeau sans majuscules), puis retirées :

```
$ ./simu verifier
…
RÉSULTAT : ÉCHEC. 5 test(s) sur 200 ne passent pas. Copie ce message et donne-le au CEO.
```

Quatre des cinq tests tombés ont été lus par leur nom : le bandeau « MOTEUR FACTICE », les positions relues depuis la page, le joueur absent d'une trame, le rangement sur quatre octets. Le cinquième cherchait aussi « MOTEUR FACTICE » ; son nom n'a pas été relevé. Fautes retirées, puis `./simu verifier` : 200 sur 200 (transcription ci-dessus).

## CE QUE LES TESTS AJOUTÉS CONTRÔLENT

- **Visionneuse (19 tests)**, à partir d'un petit journal écrit pour le test (terrain de 30 m sur 20 m, 3 joueurs contre 2, champs et sorte de ligne inconnus, événements dans le désordre) : le bandeau du moteur factice ; aucun « MOTEUR FACTICE » pour un autre moteur ; aucun nom de moteur dans le modèle ; le nombre de joueurs et le terrain viennent de l'en-tête ; ni 105, ni 68, ni onze en dur ; les positions relues depuis la page et comparées au journal, au centimètre ; le rangement sur quatre octets ; le joueur absent ; le joueur inconnu de l'en-tête (refus) ; les événements recopiés tels quels ; la présence du tri dans le script (lecture du texte du script, pas son exécution) ; le panneau En-tête avec les champs inconnus ; aucune adresse internet ; le message d'erreur de la page ; un nom d'équipe hostile ; le refus d'une version plus grande ; le journal sans positions ; même journal, même page ; le poids d'un match complet.
- **Rejouer (16 tests)** : les deux cas de la maquette ; rejouer après match, avec et sans positions ; le troisième cas par d'autres réglages et par un autre moteur ; « NON » par un événement changé et par une trame changée ; le journal enregistré inutilisable (trois formes) ; l'ouverture réussie, impossible, et `--sans-ouvrir` ; le choix de `open` ou `xdg-open` ; les erreurs ; l'aide. Aucun de ces tests n'ouvre de navigateur.
- **Architecture (3 tests)** : la Visionneuse ne dépend que de Match.Contrat, ne nomme aucun moteur et ne joue aucun match ; le modèle de la page ne fait appel à rien d'extérieur ; le lanceur surveille le modèle.
