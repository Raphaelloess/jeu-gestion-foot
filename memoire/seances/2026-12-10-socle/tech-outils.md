# Le Développeur outils (`tech-outils`)

Mission « socle du prototype », 2026-12-10, tâche 3 sur 3 (étape S5 : Mesures, Lot, commande lot ; LISEZMOI final ; rapport de livraison du socle). Ce fichier ne contient que ce que cet agent a dit, mot pour mot.

## Rapport

```
FAIT : les modules Mesures et Lot existent, la commande ./simu lot est construite (tableau VERT ou ROUGE lu
depuis le fichier des seuils, détail par match, bloc pour le compteur de cycles), jeu/LISEZMOI.md est en
version finale. ./simu verifier : 256 tests réussis sur 256. Un lot de 1 000 matchs prend une minute et demie
sur 4 cœurs et n'écrit aucun journal. Les empreintes des tâches 1 et 2 n'ont pas bougé.

FICHIERS
  Créés :
    jeu/src/Mesures/ : Mesures.csproj, Catalogue.cs, MesuresDUnMatch.cs
    jeu/src/Lot/ : Lot.csproj, LotDeMatchs.cs, TableauDesSeuils.cs, Verdicts.cs, RenduDuLot.cs
    jeu/donnees/factice/seuils-d-essai.md
    jeu/tests/Mesures/ : JournalALaMain.cs, TestsDesMesures.cs
    jeu/tests/Lot/ : TestsDuLot.cs, TestsDesSeuils.cs
    jeu/tests/Commande/TestsDeLot.cs
    memoire/seances/2026-12-10-socle/tech-outils.md (ce rapport)
  Modifiés :
    jeu/src/Commande/Commandes/CommandeLot.cs (le bouche-trou est remplacé), CommandeAide.cs (deux options)
    jeu/src/Commande/Commande.csproj, jeu/tests/Tests.csproj, jeu/Simu.slnx (les deux modules sont branchés)
    jeu/tests/Architecture/TestsDArchitecture.cs (deux tests ajoutés), TestsDesInterdits.cs (Mesures surveillé)
    jeu/tests/Commande/TestsDesCommandes.cs (lot n'est plus « pas encore construite »)
    jeu/LISEZMOI.md (version finale)

COMMENT VÉRIFIER (depuis le dossier jeu/)
  Commande à copier : ./simu verifier
  Ce que tu dois voir : « RÉSULTAT : TOUS LES TESTS PASSENT (256 sur 256). »

  Commande à copier : ./simu lot --matchs 1000
  Ce que tu dois voir : dix lignes « Avancement : », puis ce tableau, mot pour mot :
    Test      Grandeur                       Mesuré     Attendu                                Verdict
    ESSAI-1   rebonds_par_match              993.66     de 950 à 1050 rebonds par match        VERT
    ESSAI-2   ecart_typique_des_signaux      12.76      de 10 à 16 signaux                     VERT
    ESSAI-3   part_des_contacts_A            0.5020     de 0.45 à 0.55 du total des contacts   VERT
    ESSAI-4   contacts_par_match_B           179.83     de 160 à 200 contacts par match        VERT
    ESSAI-5   distance_du_ballon_par_match   64453.65   de 60000 à 70000 mètres par match      VERT
    ESSAI-6   hauteur_moyenne_du_ballon      1.2733     de 1.2 à 1.35 mètres                   VERT

    6 verts sur 6.
    Contrôle du code (hors compte) : anomalies techniques 0, attendu 0. CORRECT
  Seule la dernière ligne (« Durée de ce lot : … ») peut différer.

  La manipulation du critère 4 : elle est écrite pas à pas dans jeu/LISEZMOI.md, section « La manipulation à
  faire ». Dans donnees/factice/reglages.json, sous "ballon.hauteur_max", remplacer "valeur": 2, par
  "valeur": 3, puis relancer ./simu lot --matchs 1000.
  Ce que tu dois voir : la ligne ESSAI-6 devient
    ESSAI-6   hauteur_moyenne_du_ballon      1.9073     de 1.2 à 1.35 mètres                   ROUGE
  et le compte devient « 5 verts sur 6. 1 rouge. ». Les cinq autres lignes ne bougent pas. Valeur remise à 2 :
  le premier tableau revient, « 6 verts sur 6. ».

  Commande à copier : ./simu rejouer --graine 7 --sans-ouvrir
  Ce que tu dois voir : « Empreinte : 9cfa.9147.c61c », la même que sur la ligne qui commence par « 7; » dans
  sorties/lots/lot-factice-essai-graines-1-a-1000/matchs.csv.

  Si tu vois autre chose : copie le message et donne-le au CEO.

À VALIDER PAR RAPHAËL
  Aucune règle de jeu n'est en cause : le socle n'en contient pas. Un seul point touche ce que Raphaël lit :
  - Les nombres s'affichent avec un point, à l'écran comme dans le fichier des seuils (993.66 veut dire
    993 virgule 66 ; on écrit 2.5 et pas 2,5). C'est le choix provisoire du CTO. La liste des tests de la
    Conception écrit 2,5. Proposition : garder le point partout, pour qu'il n'y ait qu'une écriture.

CE QUI RESTE
  - Rien n'a été lancé sur le Mac (puce Apple, macOS 27.2, kit 10.0.405). Tout a tourné sous Linux, kit
    10.0.115, 4 cœurs. Non essayé sur Mac : l'égalité des empreintes ; l'égalité du tableau du lot au
    caractère près ; la durée d'un lot ; l'acceptation du kit 10.0.405 ; l'ouverture de la page dans Safari ;
    l'ouverture de matchs.csv dans Numbers.
  - Windows et jeu/simu.cmd : jamais essayés.
  - La page de la visionneuse : je l'ai fabriquée (./simu rejouer --graine 42 --sans-ouvrir), je ne l'ai pas
    ouverte dans un navigateur. Non lancé par moi ; la tâche 2 l'avait vue dans Chromium.
  - Le cas « DÉFAUT » n'a jamais été vu dans la commande elle-même : le moteur factice ne produit aucune
    anomalie. Il est couvert par un test du module Lot, sur un journal écrit à la main. Le code de sortie 1
    que la commande rend dans ce cas n'est contrôlé par aucun test.
  - Le fichier des seuils des vrais moteurs (specs/equilibrage/seuils.md) : le chemin est écrit dans la
    commande, jamais essayé, puisque aucun vrai moteur n'existe.
  - La colonne « etape » du fichier des seuils est lue et contrôlée, mais ne sert à rien encore : toutes les
    lignes comptent.
  - Hors de ma tâche, par consigne : le lot à deux scénarios, la règle des dix paquets, la colonne de sens,
    specs/equilibrage/seuils.md.
  - Avec peu de matchs, une ligne des seuils d'essai peut être ROUGE sans défaut : ./simu lot --matchs 20
    --premiere-graine 2001 affiche ESSAI-2 en ROUGE (9.48, attendu de 10 à 16). Les seuils d'essai sont posés
    pour 1 000 matchs. C'est écrit dans le LISEZMOI.
```

## EMPREINTE DE LA GRAINE 42 SOUS LINUX

```
2bc9.97be.63b1
```

C'est celle des rapports des tâches 1 et 2. Elle a été obtenue quatre fois dans cette tâche, depuis un dossier nettoyé : deux fois par `./simu match --graine 42`, une fois par `./simu rejouer --graine 42 --sans-ouvrir` (« Identique au journal enregistré : OUI »), une fois sur la ligne `42;` de `matchs.csv` dans le lot de 1 000 matchs. Graine 43 : `174b.5453.2b8d`, inchangée. Graine 7 : `9cfa.9147.c61c`, la même par `rejouer` et dans `matchs.csv`.

## DURÉES ET POIDS MESURÉS

Machine de la session : Linux, 4 cœurs, kit .NET 10.0.115.

| Quoi | Mesure |
|---|---|
| `./simu lot --matchs 1000`, quatre lancements | 1 min 30 s, 1 min 27 s, 1 min 25 s, 1 min 27 s |
| Temps de calcul cumulé sur les 4 cœurs, pour un lot de 1 000 | environ 5 min 30 s, soit un tiers de seconde par match |
| `./simu lot --matchs 20` | 2 s |
| `./simu verifier` (256 tests, dont un lot de 8 matchs complets) | 26 s, préparation comprise |
| Dossier d'un lot de 1 000 matchs | `matchs.csv` : 98 769 octets ; `tableau.txt` : 2 027 octets |
| Journaux écrits par un lot | aucun. Les mesures se calculent en mémoire, ligne par ligne |
| Rappel : journal d'un match complet | 51,6 Mo (mesuré à la tâche 1). 1 000 journaux feraient 51 Go |
| `jeu/sorties` à la fin de la livraison | 106 Mo : les journaux des graines 42 et 43 et la page de la 42 |

## CHOIX TECHNIQUES À REPORTER DANS LE PLAN

1. **Le lecteur du tableau des seuils est dans le module Lot**, pas dans Données, alors que le tableau « Modules » le range dans Données. Raison : la consigne interdit de toucher à Données. Il lève l'erreur de Données (`ErreurDeDonnees`), donc le message a la même forme que les autres. À déplacer ou à entériner.
2. **Forme du fichier des seuils.** Un fichier Markdown. Seules les lignes qui commencent par `|` sont lues ; le reste est du texte libre. La première ligne du tableau nomme les huit colonnes, dans l'ordre ; la deuxième est la ligne de tirets. Toute case vide est refusée. Un test écrit deux fois est refusé. `minimum` et `maximum` sont tous deux obligatoires (pas de seuil d'un seul côté). Les bornes sont comprises.
3. **Les nombres** : chiffres, un signe moins, un point au plus. Une virgule arrête la commande avec « écris 2.5 et pas 2,5 » et le numéro de la ligne.
4. **La colonne `scenario`** : la ligne est mesurée si la case est exactement le nom du scénario joué. Tout autre contenu (un autre nom, deux noms, quelle que soit la façon de les séparer) donne « NON MESURÉ (scénario non joué dans ce lot) ». L'écriture de deux scénarios reste donc libre.
5. **La colonne `etape`** est lue, pas employée : l'outil ne connaît pas encore l'étape en cours du moteur.
6. **Le verdict se calcule sur le nombre exact**, pas sur l'arrondi affiché. Un 1.3504 affiché « 1.3504 » est ROUGE pour un maximum de 1.35 ; le nombre de décimales affichées est déclaré par grandeur pour que cela se voie.
7. **L'écart typique** est celui de la série entière : on divise par le nombre de matchs, pas par ce nombre moins un. À confirmer avec `design-equilibrage` pour le test `FRA2`.
8. **Mesures rend des nombres entiers.** Quinze quantités élémentaires par match (comptes, et longueurs en centimètres arrondies à chaque pas). Le Lot additionne en entiers exacts et ne divise qu'à la fin : le tableau ne dépend ni de la machine ni du nombre de fils.
9. **Le catalogue est dans Mesures** : la liste des quantités, et la liste des grandeurs avec leur façon de résumer (total par match, rapport de deux totaux, écart typique), leur unité et leur nombre de décimales. Le calcul du résumé est dans Lot. Dix grandeurs existent ; six sont dans les seuils d'essai.
10. **Les genres `essai_rebond`, `essai_contact`, `essai_signal` sont écrits dans Mesures**, comme vocabulaire du journal. Mesures ne dépend pas du moteur factice ; un test vérifie que les deux écritures restent les mêmes.
11. **Anomalies techniques** (choix provisoire du CTO, appliqué) : événements de genre `anomalie_technique`, comptés par Mesures. Si le total n'est pas zéro : « DÉFAUT », et la commande rend le code de sortie 1. Une ligne ROUGE, elle, laisse le code 0 : c'est un résultat, pas une panne.
12. **Deux cas « NON MESURÉ » de plus que la consigne** : une grandeur tirée des positions quand le journal n'en contient pas ; un rapport dont le total du bas est nul.
13. **Le dossier du lot** : `sorties/lots/lot-<moteur>-<scénario>-graines-<première>-a-<dernière>/`, avec `tableau.txt` et `matchs.csv`. Relancer le même lot réécrit les mêmes fichiers.
14. **`matchs.csv`** : séparateur point-virgule, fins de ligne simples, que des nombres entiers. Colonnes : graine, empreinte, puis les quinze quantités.
15. **L'avancement** : une ligne à chaque dixième du lot, dix lignes au plus. Il s'affiche, il n'est pas enregistré dans `tableau.txt`.
16. **La durée** : dernière ligne de l'affichage, non enregistrée, avec le nombre de cœurs.
17. **Les fils** : autant que de cœurs vus par .NET ; un moteur neuf par match ; aucune option pour en choisir le nombre. Le test « un fil ou plusieurs » passe par le module, pas par la commande.
18. **Limite de l'outil** : un lot joue de 1 à 1 000 000 matchs.
19. **Écarts avec la maquette 3**, à accepter ou à défaire :
    - l'unité est écrite dans la colonne « Attendu » ;
    - « Pour voir un match du lot » donne une vraie graine (la première) au lieu de `<numéro>` : collé tel quel dans le Terminal du Mac, `<numéro>` serait pris pour une redirection ;
    - une ligne de plus : « Ce tableau est enregistré dans : … » ;
    - le compte ajoute « N non mesurés. » quand il y en a ;
    - dans le bloc du compteur de cycles, la version du code et la date sont laissées à remplir : la commande n'appelle ni git ni l'horloge.
20. **Les seuils d'essai** sont posés autour des valeurs du lot de 1 000 matchs. Ils ne valent pas pour un petit lot.
21. **Mesures est ajouté au test des noms interdits** (pas d'horloge, pas de dictionnaire non trié, pas de fils). Lot ne peut pas l'être : il emploie les fils.
22. **Le poids** : le plan estime le journal à « une dizaine de mégaoctets » ; il en fait 51,6.

Remarque hors de ma spécialité, sans y toucher : quand `./simu lot` reçoit un scénario inconnu, la ligne d'exemple du message dit `./simu match --graine 42 --scenario essai`. Elle vient de la préparation commune aux trois commandes.

## TOUCHÉ HORS DE MA TÂCHE

- **`jeu/tests/Architecture/TestsDesInterdits.cs`** : `Mesures` ajouté à la liste des modules surveillés, et les deux intitulés qui la nomment.
- **`jeu/tests/Commande/TestsDesCommandes.cs`** : le test « lot répond pas encore construite » est retiré ; le test de l'aide attend les deux options du lot et vérifie que « PAS ENCORE CONSTRUITE » n'apparaît plus.
- **`jeu/sorties/` a été supprimé**, comme la consigne le demande pour le rapport de livraison. Il contenait trois captures d'écran de la tâche 2 (`capture-visionneuse-*.png`), qui ne se refabriquent pas par une commande : je les ai copiées avant, puis remises dans `jeu/sorties/`. Les journaux et les pages des graines 42 et 2026 de la tâche 2 ont été supprimés ; ils se refabriquent par `./simu rejouer`.
- **Rien dans** Noyau, Match.Contrat, Donnees, Match.Factice, Visionneuse, `tests/references/`, `technique/`, `specs/`, `operations/`. Aucune dépendance nouvelle. Aucun commit, aucun `git add`.
- **Aucune empreinte de référence n'a bougé.**
- **Le fichier de réglages** `jeu/donnees/factice/reglages.json` est identique à ma sauvegarde (`cmp`, dernière vérification en fin de livraison).
- Constaté sans y toucher : `git status` montre aussi `operations/guides/01-installer-le-necessaire.md` modifié et `memoire/seances/2026-12-10-socle/ops-poste.md` nouveau. Ce n'est pas mon travail.
- Aucun garde-fou de la session n'a refusé de commande.

## RAPPORT DE LIVRAISON DU SOCLE, critère par critère

Toutes les commandes ci-dessous ont été lancées depuis un dossier nettoyé (`jeu/sorties` et tous les dossiers `bin` et `obj` supprimés). Leur affichage complet est dans « COMMANDES LANCÉES, 2 ».

| Critère | Preuve lancée | Résultat |
|---|---|---|
| 1. `./simu verifier` : tous les tests passent | `./simu verifier` | « RÉSULTAT : TOUS LES TESTS PASSENT (256 sur 256). » Les trois tests exigés existent depuis la tâche 1 (même graine, même suite ; même graine, même empreinte ; graine différente, empreinte différente). |
| 2. Même graine, même empreinte | `./simu match --graine 42` deux fois, puis `--graine 43` | `2bc9.97be.63b1`, `2bc9.97be.63b1`, puis `174b.5453.2b8d`. |
| 3. `rejouer` fabrique une page | `./simu rejouer --graine 42 --sans-ouvrir` | « Identique au journal enregistré : OUI », page de 7,4 Mo écrite, elle contient « MOTEUR FACTICE ». **Ouverture dans un navigateur : non lancé par moi** (vue dans Chromium à la tâche 2 ; jamais dans Safari). |
| 4. `lot` : tableau VERT ou ROUGE lu depuis les seuils ; une valeur changée change une ligne | `./simu lot --matchs 1000` ; la manipulation est dans « COMMANDES LANCÉES, 1 » | Six lignes VERT, « 6 verts sur 6. ». Avec `ballon.hauteur_max` à 3 : ESSAI-6 passe à ROUGE, « 5 verts sur 6. 1 rouge. ». Valeur remise : `diff` ne trouve aucune différence avec le premier tableau. |
| 5. Moteur factice derrière l'interface unique, nommé partout | Tests d'architecture dans `./simu verifier` ; l'affichage de chaque commande | « MOTEUR FACTICE » sur la première ligne de `match`, `rejouer`, `lot`, dans `aide` et dans la page. Le Lot et les Mesures ne nomment aucun moteur (deux tests). |
| 6. Chaque commande lancée pour de vrai | Les deux sections « COMMANDES LANCÉES » | Tout y est recopié. Non lancé : voir « CE QUI RESTE ». |
| 7. Aucune dépendance hors .NET 10 et la bibliothèque de tests | `dotnet list <projet> package` sur les neuf projets | Huit projets sans aucun paquet ; le projet de tests a `Microsoft.NET.Test.Sdk` 17.14.1, `xunit` 2.9.3, `xunit.runner.visualstudio` 3.1.4. |
| 8. Messages d'erreur en français | .NET absent ; commande inconnue ; graine pas un nombre ; réglages absents ; réglages mal formés (deux façons) ; `lot --matchs abc` | Chaque message dit quoi faire. Fichier de réglages remis après chaque essai et contrôlé par `cmp`. |

Note de lecture : pour les essais « fichier absent » et « fichier mal formé », le code de sortie écrit (0) est celui de `cmp`, lancé en dernier sur la même ligne. Le vrai code de la commande est 1 ; un test le contrôle.

## COMMANDES LANCÉES, 1 : la tâche

Linux, kit 10.0.115, 4 cœurs. `$` précède la commande tapée depuis `jeu/`.

```
$ dotnet --version
10.0.115
[code de sortie : 0]

$ nproc
4
[code de sortie : 0]

$ ./simu verifier
Vérification : lancement de tous les tests automatiques…
(La première fois, la bibliothèque de tests se télécharge : il faut internet, et une à deux minutes.)

Tests réussis  : 256
Tests en échec : 0

RÉSULTAT : TOUS LES TESTS PASSENT (256 sur 256).
[code de sortie : 0]

$ ./simu lot --matchs 1000
Lot : 1000 matchs, graines 1 à 1000, moteur factice version 1 (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football), scénario essai (par défaut)
Seuils lus dans : donnees/factice/seuils-d-essai.md      (empreinte c67e.842e.f72c)
Avancement : 100 / 1000
Avancement : 200 / 1000
Avancement : 300 / 1000
Avancement : 400 / 1000
Avancement : 500 / 1000
Avancement : 600 / 1000
Avancement : 700 / 1000
Avancement : 800 / 1000
Avancement : 900 / 1000
Avancement : 1000 / 1000

Test      Grandeur                       Mesuré     Attendu                                Verdict
ESSAI-1   rebonds_par_match              993.66     de 950 à 1050 rebonds par match        VERT
ESSAI-2   ecart_typique_des_signaux      12.76      de 10 à 16 signaux                     VERT
ESSAI-3   part_des_contacts_A            0.5020     de 0.45 à 0.55 du total des contacts   VERT
ESSAI-4   contacts_par_match_B           179.83     de 160 à 200 contacts par match        VERT
ESSAI-5   distance_du_ballon_par_match   64453.65   de 60000 à 70000 mètres par match      VERT
ESSAI-6   hauteur_moyenne_du_ballon      1.2733     de 1.2 à 1.35 mètres                   VERT

6 verts sur 6.
Contrôle du code (hors compte) : anomalies techniques 0, attendu 0. CORRECT
Pour voir un match du lot, par exemple le premier : ./simu rejouer --graine 1
(Toute graine de 1 à 1000 convient. L'empreinte affichée doit être celle de cette graine dans le détail par match.)
Détail par match (tableur) : sorties/lots/lot-factice-essai-graines-1-a-1000/matchs.csv
Ce tableau est enregistré dans : sorties/lots/lot-factice-essai-graines-1-a-1000/tableau.txt

À recopier dans le compteur de cycles :
  Moteur                   : factice, version 1
  Scénario                 : essai
  Version du code          : à remplir
  Empreinte des réglages   : bbc6.3e4f.e830      (donnees/factice/reglages.json)
  Empreinte des seuils     : c67e.842e.f72c      (donnees/factice/seuils-d-essai.md)
  Graines                  : 1 à 1000 (1000 matchs)
  Tests verts sur le total : 6 sur 6
  Contrôle du code         : anomalies techniques 0, attendu 0
  Le reste de la ligne du cycle (numéro, date, meilleur nombre atteint, progrès, coût, lien vers le rapport) est tenu par la Qualité.

Durée de ce lot : 1 min 30 s, sur 4 cœurs. (Cette ligne varie d'une machine à l'autre ; tout le reste doit être identique.)
[code de sortie : 0]

$ cp sorties/lots/lot-factice-essai-graines-1-a-1000/tableau.txt /tmp/socle-outils/tableau-1.txt && cp sorties/lots/lot-factice-essai-graines-1-a-1000/matchs.csv /tmp/socle-outils/matchs-1.csv
[code de sortie : 0]

$ cp donnees/factice/reglages.json /tmp/socle-outils/reglages.sauvegarde.json
[code de sortie : 0]

$ sed -i '/"ballon.hauteur_max"/,/"valeur"/ s/"valeur": 2,/"valeur": 3,/' donnees/factice/reglages.json && grep -n -A 1 '"ballon.hauteur_max"' donnees/factice/reglages.json
30:    "ballon.hauteur_max": {
31-      "valeur": 3,
[code de sortie : 0]

$ ./simu lot --matchs 1000
Lot : 1000 matchs, graines 1 à 1000, moteur factice version 1 (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football), scénario essai (par défaut)
Seuils lus dans : donnees/factice/seuils-d-essai.md      (empreinte c67e.842e.f72c)
Avancement : 100 / 1000
Avancement : 200 / 1000
Avancement : 300 / 1000
Avancement : 400 / 1000
Avancement : 500 / 1000
Avancement : 600 / 1000
Avancement : 700 / 1000
Avancement : 800 / 1000
Avancement : 900 / 1000
Avancement : 1000 / 1000

Test      Grandeur                       Mesuré     Attendu                                Verdict
ESSAI-1   rebonds_par_match              993.66     de 950 à 1050 rebonds par match        VERT
ESSAI-2   ecart_typique_des_signaux      12.76      de 10 à 16 signaux                     VERT
ESSAI-3   part_des_contacts_A            0.5020     de 0.45 à 0.55 du total des contacts   VERT
ESSAI-4   contacts_par_match_B           179.83     de 160 à 200 contacts par match        VERT
ESSAI-5   distance_du_ballon_par_match   64453.65   de 60000 à 70000 mètres par match      VERT
ESSAI-6   hauteur_moyenne_du_ballon      1.9073     de 1.2 à 1.35 mètres                   ROUGE

5 verts sur 6. 1 rouge.
Contrôle du code (hors compte) : anomalies techniques 0, attendu 0. CORRECT
Pour voir un match du lot, par exemple le premier : ./simu rejouer --graine 1
(Toute graine de 1 à 1000 convient. L'empreinte affichée doit être celle de cette graine dans le détail par match.)
Détail par match (tableur) : sorties/lots/lot-factice-essai-graines-1-a-1000/matchs.csv
Ce tableau est enregistré dans : sorties/lots/lot-factice-essai-graines-1-a-1000/tableau.txt

À recopier dans le compteur de cycles :
  Moteur                   : factice, version 1
  Scénario                 : essai
  Version du code          : à remplir
  Empreinte des réglages   : fa30.c696.1165      (donnees/factice/reglages.json)
  Empreinte des seuils     : c67e.842e.f72c      (donnees/factice/seuils-d-essai.md)
  Graines                  : 1 à 1000 (1000 matchs)
  Tests verts sur le total : 5 sur 6
  Contrôle du code         : anomalies techniques 0, attendu 0
  Le reste de la ligne du cycle (numéro, date, meilleur nombre atteint, progrès, coût, lien vers le rapport) est tenu par la Qualité.

Durée de ce lot : 1 min 27 s, sur 4 cœurs. (Cette ligne varie d'une machine à l'autre ; tout le reste doit être identique.)
[code de sortie : 0]

$ cp sorties/lots/lot-factice-essai-graines-1-a-1000/tableau.txt /tmp/socle-outils/tableau-2.txt
[code de sortie : 0]

$ diff /tmp/socle-outils/tableau-1.txt /tmp/socle-outils/tableau-2.txt
10c10
< ESSAI-6   hauteur_moyenne_du_ballon      1.2733     de 1.2 à 1.35 mètres                   VERT
---
> ESSAI-6   hauteur_moyenne_du_ballon      1.9073     de 1.2 à 1.35 mètres                   ROUGE
12c12
< 6 verts sur 6.
---
> 5 verts sur 6. 1 rouge.
23c23
<   Empreinte des réglages   : bbc6.3e4f.e830      (donnees/factice/reglages.json)
---
>   Empreinte des réglages   : fa30.c696.1165      (donnees/factice/reglages.json)
26c26
<   Tests verts sur le total : 6 sur 6
---
>   Tests verts sur le total : 5 sur 6
[code de sortie : 1]

$ sed -i '/"ballon.hauteur_max"/,/"valeur"/ s/"valeur": 3,/"valeur": 2,/' donnees/factice/reglages.json && grep -n -A 1 '"ballon.hauteur_max"' donnees/factice/reglages.json
30:    "ballon.hauteur_max": {
31-      "valeur": 2,
[code de sortie : 0]

$ cmp donnees/factice/reglages.json /tmp/socle-outils/reglages.sauvegarde.json && echo 'cmp : fichiers identiques'
cmp : fichiers identiques
[code de sortie : 0]

$ ./simu lot --matchs 1000
Lot : 1000 matchs, graines 1 à 1000, moteur factice version 1 (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football), scénario essai (par défaut)
Seuils lus dans : donnees/factice/seuils-d-essai.md      (empreinte c67e.842e.f72c)
Avancement : 100 / 1000
Avancement : 200 / 1000
Avancement : 300 / 1000
Avancement : 400 / 1000
Avancement : 500 / 1000
Avancement : 600 / 1000
Avancement : 700 / 1000
Avancement : 800 / 1000
Avancement : 900 / 1000
Avancement : 1000 / 1000

Test      Grandeur                       Mesuré     Attendu                                Verdict
ESSAI-1   rebonds_par_match              993.66     de 950 à 1050 rebonds par match        VERT
ESSAI-2   ecart_typique_des_signaux      12.76      de 10 à 16 signaux                     VERT
ESSAI-3   part_des_contacts_A            0.5020     de 0.45 à 0.55 du total des contacts   VERT
ESSAI-4   contacts_par_match_B           179.83     de 160 à 200 contacts par match        VERT
ESSAI-5   distance_du_ballon_par_match   64453.65   de 60000 à 70000 mètres par match      VERT
ESSAI-6   hauteur_moyenne_du_ballon      1.2733     de 1.2 à 1.35 mètres                   VERT

6 verts sur 6.
Contrôle du code (hors compte) : anomalies techniques 0, attendu 0. CORRECT
Pour voir un match du lot, par exemple le premier : ./simu rejouer --graine 1
(Toute graine de 1 à 1000 convient. L'empreinte affichée doit être celle de cette graine dans le détail par match.)
Détail par match (tableur) : sorties/lots/lot-factice-essai-graines-1-a-1000/matchs.csv
Ce tableau est enregistré dans : sorties/lots/lot-factice-essai-graines-1-a-1000/tableau.txt

À recopier dans le compteur de cycles :
  Moteur                   : factice, version 1
  Scénario                 : essai
  Version du code          : à remplir
  Empreinte des réglages   : bbc6.3e4f.e830      (donnees/factice/reglages.json)
  Empreinte des seuils     : c67e.842e.f72c      (donnees/factice/seuils-d-essai.md)
  Graines                  : 1 à 1000 (1000 matchs)
  Tests verts sur le total : 6 sur 6
  Contrôle du code         : anomalies techniques 0, attendu 0
  Le reste de la ligne du cycle (numéro, date, meilleur nombre atteint, progrès, coût, lien vers le rapport) est tenu par la Qualité.

Durée de ce lot : 1 min 25 s, sur 4 cœurs. (Cette ligne varie d'une machine à l'autre ; tout le reste doit être identique.)
[code de sortie : 0]

$ cp sorties/lots/lot-factice-essai-graines-1-a-1000/tableau.txt /tmp/socle-outils/tableau-3.txt
[code de sortie : 0]

$ diff /tmp/socle-outils/tableau-1.txt /tmp/socle-outils/tableau-3.txt && echo 'diff : tableaux identiques'
diff : tableaux identiques
[code de sortie : 0]

$ diff /tmp/socle-outils/matchs-1.csv sorties/lots/lot-factice-essai-graines-1-a-1000/matchs.csv && echo 'diff : détails par match identiques'
diff : détails par match identiques
[code de sortie : 0]

$ ./simu lot --matchs 20 --premiere-graine 2001
Lot : 20 matchs, graines 2001 à 2020, moteur factice version 1 (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football), scénario essai (par défaut)
Seuils lus dans : donnees/factice/seuils-d-essai.md      (empreinte c67e.842e.f72c)
Avancement : 2 / 20
Avancement : 4 / 20
Avancement : 6 / 20
Avancement : 8 / 20
Avancement : 10 / 20
Avancement : 12 / 20
Avancement : 14 / 20
Avancement : 16 / 20
Avancement : 18 / 20
Avancement : 20 / 20

Test      Grandeur                       Mesuré     Attendu                                Verdict
ESSAI-1   rebonds_par_match              995.60     de 950 à 1050 rebonds par match        VERT
ESSAI-2   ecart_typique_des_signaux      9.48       de 10 à 16 signaux                     ROUGE
ESSAI-3   part_des_contacts_A            0.4993     de 0.45 à 0.55 du total des contacts   VERT
ESSAI-4   contacts_par_match_B           177.50     de 160 à 200 contacts par match        VERT
ESSAI-5   distance_du_ballon_par_match   64455.84   de 60000 à 70000 mètres par match      VERT
ESSAI-6   hauteur_moyenne_du_ballon      1.2733     de 1.2 à 1.35 mètres                   VERT

5 verts sur 6. 1 rouge.
Contrôle du code (hors compte) : anomalies techniques 0, attendu 0. CORRECT
Pour voir un match du lot, par exemple le premier : ./simu rejouer --graine 2001
(Toute graine de 2001 à 2020 convient. L'empreinte affichée doit être celle de cette graine dans le détail par match.)
Détail par match (tableur) : sorties/lots/lot-factice-essai-graines-2001-a-2020/matchs.csv
Ce tableau est enregistré dans : sorties/lots/lot-factice-essai-graines-2001-a-2020/tableau.txt

À recopier dans le compteur de cycles :
  Moteur                   : factice, version 1
  Scénario                 : essai
  Version du code          : à remplir
  Empreinte des réglages   : bbc6.3e4f.e830      (donnees/factice/reglages.json)
  Empreinte des seuils     : c67e.842e.f72c      (donnees/factice/seuils-d-essai.md)
  Graines                  : 2001 à 2020 (20 matchs)
  Tests verts sur le total : 5 sur 6
  Contrôle du code         : anomalies techniques 0, attendu 0
  Le reste de la ligne du cycle (numéro, date, meilleur nombre atteint, progrès, coût, lien vers le rapport) est tenu par la Qualité.

Durée de ce lot : 2 s, sur 4 cœurs. (Cette ligne varie d'une machine à l'autre ; tout le reste doit être identique.)
[code de sortie : 0]

$ ./simu rejouer --graine 7 --sans-ouvrir
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Match rejoué à partir de la graine 7.
Aucun journal enregistré pour cette graine : rien à comparer.
Le match vient d'être joué. Journal écrit dans : sorties/matchs/match-7.journal.jsonl
Empreinte : 9cfa.9147.c61c
Page écrite dans : sorties/matchs/match-7.html
Page non ouverte (option --sans-ouvrir). Pour la voir, double-clique sur ce fichier :
/home/user/jeu-gestion-foot/jeu/sorties/matchs/match-7.html
[code de sortie : 0]

$ grep '^7;' sorties/lots/lot-factice-essai-graines-1-a-1000/matchs.csv
7;9cfa.9147.c61c;54000;54001;1524;0;987;366;184;182;171;90;81;6444148;6876000;23637108;23635120
[code de sortie : 0]

$ rm -f sorties/matchs/match-7.journal.jsonl sorties/matchs/match-7.html
[code de sortie : 0]

$ ./simu lot --matchs abc
ERREUR : Le nombre de matchs « abc » n'est pas un nombre entier.
Écris-le en chiffres seulement, sans espace, sans point et sans virgule.
Exemple : ./simu lot --matchs 1000
[code de sortie : 1]

$ ./simu lot --matchs 10 --scenario inconnu
ERREUR : Scénario inconnu : « inconnu » (demandé par --scenario).
Scénarios possibles pour le moteur factice : essai.
Exemple : ./simu match --graine 42 --scenario essai
[code de sortie : 1]

$ ./simu lot
ERREUR : Il manque le nombre de matchs.
Écris-le après --matchs.
Exemple : ./simu lot --matchs 1000
[code de sortie : 1]

$ ls sorties/lots sorties/lots/lot-factice-essai-graines-1-a-1000 && du -sh sorties/lots
sorties/lots:
lot-factice-essai-graines-1-a-1000
lot-factice-essai-graines-1-a-8
lot-factice-essai-graines-2001-a-2020

sorties/lots/lot-factice-essai-graines-1-a-1000:
matchs.csv
tableau.txt
136K	sorties/lots
[code de sortie : 0]
```

## COMMANDES LANCÉES, 2 : le rapport de livraison, depuis un dossier nettoyé

Avant la première commande : `jeu/sorties` et tous les dossiers `bin` et `obj` de `jeu/` ont été supprimés.

```
$ ls -A
.gitattributes
.gitignore
Directory.Build.props
LISEZMOI.md
Simu.slnx
donnees
global.json
simu
simu.cmd
src
tests
[code de sortie : 0]

$ find . -type d \( -name bin -o -name obj -o -name sorties \) | wc -l
0
[code de sortie : 0]

$ dotnet --version
10.0.115
[code de sortie : 0]

$ ./simu verifier
Préparation… (la première fois, cela peut prendre une minute)
Vérification : lancement de tous les tests automatiques…
(La première fois, la bibliothèque de tests se télécharge : il faut internet, et une à deux minutes.)

Tests réussis  : 256
Tests en échec : 0

RÉSULTAT : TOUS LES TESTS PASSENT (256 sur 256).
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

$ ./simu match --graine 42
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Graine    : 42
Équipes   : Équipe A (ronds) contre Équipe B (carrés)
Match joué : 54000 pas simulés, 1537 événements.
Empreinte : 2bc9.97be.63b1
Journal écrit dans : sorties/matchs/match-42.journal.jsonl
[code de sortie : 0]

$ ./simu match --graine 43
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Graine    : 43
Équipes   : Équipe A (ronds) contre Équipe B (carrés)
Match joué : 54000 pas simulés, 1529 événements.
Empreinte : 174b.5453.2b8d
Journal écrit dans : sorties/matchs/match-43.journal.jsonl
[code de sortie : 0]

$ ./simu rejouer --graine 42 --sans-ouvrir
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Match rejoué à partir de la graine 42.
Identique au journal enregistré : OUI
Empreinte : 2bc9.97be.63b1
Page écrite dans : sorties/matchs/match-42.html
Page non ouverte (option --sans-ouvrir). Pour la voir, double-clique sur ce fichier :
/home/user/jeu-gestion-foot/jeu/sorties/matchs/match-42.html
[code de sortie : 0]

$ ls -l sorties/matchs/ && grep -c 'MOTEUR FACTICE' sorties/matchs/match-42.html
total 108064
-rw-r--r-- 1 root root  7437664 Dec 10 15:10 match-42.html
-rw-r--r-- 1 root root 51605922 Dec 10 15:10 match-42.journal.jsonl
-rw-r--r-- 1 root root 51606881 Dec 10 15:10 match-43.journal.jsonl
1
[code de sortie : 0]

$ ./simu lot --matchs 1000
Lot : 1000 matchs, graines 1 à 1000, moteur factice version 1 (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football), scénario essai (par défaut)
Seuils lus dans : donnees/factice/seuils-d-essai.md      (empreinte c67e.842e.f72c)
Avancement : 100 / 1000
Avancement : 200 / 1000
Avancement : 300 / 1000
Avancement : 400 / 1000
Avancement : 500 / 1000
Avancement : 600 / 1000
Avancement : 700 / 1000
Avancement : 800 / 1000
Avancement : 900 / 1000
Avancement : 1000 / 1000

Test      Grandeur                       Mesuré     Attendu                                Verdict
ESSAI-1   rebonds_par_match              993.66     de 950 à 1050 rebonds par match        VERT
ESSAI-2   ecart_typique_des_signaux      12.76      de 10 à 16 signaux                     VERT
ESSAI-3   part_des_contacts_A            0.5020     de 0.45 à 0.55 du total des contacts   VERT
ESSAI-4   contacts_par_match_B           179.83     de 160 à 200 contacts par match        VERT
ESSAI-5   distance_du_ballon_par_match   64453.65   de 60000 à 70000 mètres par match      VERT
ESSAI-6   hauteur_moyenne_du_ballon      1.2733     de 1.2 à 1.35 mètres                   VERT

6 verts sur 6.
Contrôle du code (hors compte) : anomalies techniques 0, attendu 0. CORRECT
Pour voir un match du lot, par exemple le premier : ./simu rejouer --graine 1
(Toute graine de 1 à 1000 convient. L'empreinte affichée doit être celle de cette graine dans le détail par match.)
Détail par match (tableur) : sorties/lots/lot-factice-essai-graines-1-a-1000/matchs.csv
Ce tableau est enregistré dans : sorties/lots/lot-factice-essai-graines-1-a-1000/tableau.txt

À recopier dans le compteur de cycles :
  Moteur                   : factice, version 1
  Scénario                 : essai
  Version du code          : à remplir
  Empreinte des réglages   : bbc6.3e4f.e830      (donnees/factice/reglages.json)
  Empreinte des seuils     : c67e.842e.f72c      (donnees/factice/seuils-d-essai.md)
  Graines                  : 1 à 1000 (1000 matchs)
  Tests verts sur le total : 6 sur 6
  Contrôle du code         : anomalies techniques 0, attendu 0
  Le reste de la ligne du cycle (numéro, date, meilleur nombre atteint, progrès, coût, lien vers le rapport) est tenu par la Qualité.

Durée de ce lot : 1 min 27 s, sur 4 cœurs. (Cette ligne varie d'une machine à l'autre ; tout le reste doit être identique.)
[code de sortie : 0]

$ diff /tmp/socle-outils/tableau-1.txt sorties/lots/lot-factice-essai-graines-1-a-1000/tableau.txt && echo 'diff : même tableau que le premier lot de la tâche'
diff : même tableau que le premier lot de la tâche
[code de sortie : 0]

$ grep '^42;' sorties/lots/lot-factice-essai-graines-1-a-1000/matchs.csv
42;2bc9.97be.63b1;54000;54001;1537;0;999;346;180;166;192;83;109;6446118;6876000;23636814;23637257
[code de sortie : 0]

$ ./simu aide
simu : le banc d'essai du moteur de match.
Pour l'instant, c'est le MOTEUR FACTICE qui joue : ce n'est pas encore du football.

Commandes (à taper depuis le dossier jeu/) :
  ./simu match --graine 42      Joue un match et écrit son journal. Même graine, même empreinte.
  ./simu rejouer --graine 42    Rejoue un match par sa graine et le montre en pastilles dans le navigateur.
  ./simu lot --matchs 1000      Joue beaucoup de matchs et affiche le tableau vert ou rouge, d'après le fichier des seuils.
  ./simu verifier               Lance tous les tests automatiques et dit s'ils passent.
  ./simu aide                   Affiche cette liste.

Options des commandes match, rejouer et lot :
  --moteur <nom>                Le moteur à utiliser, à la place de celui de donnees/par-defaut.json.
                                Moteurs construits : factice. Prévus, pas encore construits : agents, zones.
  --scenario <nom>              Le scénario à utiliser (qui joue contre qui), à la place de celui par défaut.
Options de la commande lot :
  --matchs <nombre>             Le nombre de matchs à jouer. Sans autre option, ce sont les graines 1 à <nombre>.
  --premiere-graine <numéro>    La première graine du lot, à la place de 1. Exemple : 2001 pour les graines 2001 à 3000.
Option de la commande rejouer :
  --sans-ouvrir                 Fabrique la page sans ouvrir le navigateur, et donne son chemin.
Option de la commande match :
  --sans-positions              N'écrit pas les positions dans le fichier du journal. Le match et son empreinte ne changent pas.

Si une commande affiche autre chose que prévu : copie le message et donne-le au CEO.
[code de sortie : 0]

$ env -i PATH=/var/empty /bin/sh ./simu aide
ERREUR : .NET n'est pas installé sur cet ordinateur (le programme « dotnet » est introuvable).
Ce qu'il faut faire : suivre le guide operations/guides/01-installer-le-necessaire.md (dans le dépôt, hors du dossier jeu/),
qui installe le kit .NET 10. Ensuite, ferme le Terminal, rouvre-le, et relance la même commande.
[code de sortie : 1]

$ ./simu macth --graine 42
ERREUR : Commande inconnue : « macth ».
Commandes possibles : match, rejouer, lot, verifier, aide.
Pour le détail : ./simu aide
[code de sortie : 1]

$ ./simu match --graine abc
ERREUR : La graine « abc » n'est pas un nombre entier.
Écris-la en chiffres seulement, sans espace, sans point et sans virgule.
Exemple : ./simu match --graine 42
[code de sortie : 1]

$ ./simu match
ERREUR : Il manque la graine.
La graine est le nombre entier qui désigne le match : même graine, même match.
Exemple : ./simu match --graine 42
[code de sortie : 1]

$ mv donnees/factice/reglages.json /tmp/socle-outils/reglages.absent.json && ./simu match --graine 42; mv /tmp/socle-outils/reglages.absent.json donnees/factice/reglages.json; cmp donnees/factice/reglages.json /tmp/socle-outils/reglages.sauvegarde.json && echo 'cmp : fichier de réglages remis, identique à la sauvegarde'
ERREUR : Fichier introuvable : donnees/factice/reglages.json
Ce fichier contient les valeurs de réglage du moteur « factice ». Il fait partie du dépôt : remets-le en place (ou récupère de nouveau le dépôt), puis relance.
cmp : fichier de réglages remis, identique à la sauvegarde
[code de sortie : 0]

$ sed -i 's/"valeur": 12,/"valeur": 12/' donnees/factice/reglages.json && ./simu match --graine 42; cp /tmp/socle-outils/reglages.sauvegarde.json donnees/factice/reglages.json; cmp donnees/factice/reglages.json /tmp/socle-outils/reglages.sauvegarde.json && echo 'cmp : fichier de réglages remis, identique à la sauvegarde'
ERREUR : Fichier mal formé : donnees/factice/reglages.json, ligne 22
Défaut : le texte n'est pas du JSON correct (accolade, guillemet ou virgule en trop ou en moins).
Corrige cette ligne (ou la précédente), ou reprends le fichier d'origine du dépôt, puis relance.
cmp : fichier de réglages remis, identique à la sauvegarde
[code de sortie : 0]

$ sed -i 's/"valeur": 12,/"valeur": "douze",/' donnees/factice/reglages.json && ./simu lot --matchs 10; cp /tmp/socle-outils/reglages.sauvegarde.json donnees/factice/reglages.json; cmp donnees/factice/reglages.json /tmp/socle-outils/reglages.sauvegarde.json && echo 'cmp : fichier de réglages remis, identique à la sauvegarde'
ERREUR : Mauvaise valeur dans donnees/factice/reglages.json, clé « valeurs → ballon.vitesse → valeur »
Attendu : un nombre (avec un point pour les décimales). Le fichier contient un texte. Corrige la valeur, puis relance.
cmp : fichier de réglages remis, identique à la sauvegarde
[code de sortie : 0]

$ ./simu lot --matchs abc
ERREUR : Le nombre de matchs « abc » n'est pas un nombre entier.
Écris-le en chiffres seulement, sans espace, sans point et sans virgule.
Exemple : ./simu lot --matchs 1000
[code de sortie : 1]

$ grep -rn 'PackageReference\|<Reference ' --include=*.csproj --include=*.props . | grep -v '/obj/\|/bin/'
./tests/Tests.csproj:10:    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />
./tests/Tests.csproj:11:    <PackageReference Include="xunit" Version="2.9.3" />
./tests/Tests.csproj:12:    <PackageReference Include="xunit.runner.visualstudio" Version="3.1.4" />
[code de sortie : 0]

$ for p in src/*/*.csproj tests/Tests.csproj; do echo "== $p"; dotnet list "$p" package 2>&1 | grep -v '^$'; done
== src/Commande/Commande.csproj
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'Commande' has the following package references
   [net10.0]: No packages were found for this framework.
== src/Donnees/Donnees.csproj
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'Donnees' has the following package references
   [net10.0]: No packages were found for this framework.
== src/Lot/Lot.csproj
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'Lot' has the following package references
   [net10.0]: No packages were found for this framework.
== src/Match.Contrat/Match.Contrat.csproj
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'Match.Contrat' has the following package references
   [net10.0]: No packages were found for this framework.
== src/Match.Factice/Match.Factice.csproj
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'Match.Factice' has the following package references
   [net10.0]: No packages were found for this framework.
== src/Mesures/Mesures.csproj
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'Mesures' has the following package references
   [net10.0]: No packages were found for this framework.
== src/Noyau/Noyau.csproj
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'Noyau' has the following package references
   [net10.0]: No packages were found for this framework.
== src/Visionneuse/Visionneuse.csproj
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'Visionneuse' has the following package references
   [net10.0]: No packages were found for this framework.
== tests/Tests.csproj
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'Tests' has the following package references
   [net10.0]: 
   Top-level Package                Requested   Resolved
   > Microsoft.NET.Test.Sdk         17.14.1     17.14.1 
   > xunit                          2.9.3       2.9.3   
   > xunit.runner.visualstudio      3.1.4       3.1.4   
[code de sortie : 0]

$ grep -c 'ProjectReference' src/*/*.csproj
src/Commande/Commande.csproj:7
src/Donnees/Donnees.csproj:1
src/Lot/Lot.csproj:4
src/Match.Contrat/Match.Contrat.csproj:1
src/Match.Factice/Match.Factice.csproj:2
src/Mesures/Mesures.csproj:2
src/Noyau/Noyau.csproj:0
src/Visionneuse/Visionneuse.csproj:1
[code de sortie : 0]

$ ls -l simu && du -sh sorties sorties/lots sorties/matchs && ls -l sorties/lots/lot-factice-essai-graines-1-a-1000
-rwxr-xr-x 1 root root 3528 Dec 10 14:39 simu
106M	sorties
total 104
-rw-r--r-- 1 root root 98769 Dec 10 15:12 matchs.csv
-rw-r--r-- 1 root root  2027 Dec 10 15:12 tableau.txt
[code de sortie : 0]

$ cmp donnees/factice/reglages.json /tmp/socle-outils/reglages.sauvegarde.json && echo 'cmp final : le fichier de réglages est identique à la sauvegarde'
cmp final : le fichier de réglages est identique à la sauvegarde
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

$ ./simu verifier
Vérification : lancement de tous les tests automatiques…
(La première fois, la bibliothèque de tests se télécharge : il faut internet, et une à deux minutes.)

Tests réussis  : 256
Tests en échec : 0

RÉSULTAT : TOUS LES TESTS PASSENT (256 sur 256).
[code de sortie : 0]
```
