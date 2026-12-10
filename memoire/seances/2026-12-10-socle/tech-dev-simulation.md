# Le Développeur simulation (`tech-dev-simulation`)

Mission « socle du prototype », 2026-12-10, tâche 1 sur 3 (étapes S1, S2 et S3). Ce fichier ne contient que ce que cet agent a dit, mot pour mot.

## Rapport

```
FAIT : le dossier jeu/ existe, compile et se lance : lanceur ./simu, modules Noyau, Donnees, Match.Contrat,
Match.Factice et Commande, commandes aide, verifier et match, messages d'erreur en français, références.
./simu verifier : 163 tests réussis sur 163. ./simu match --graine 42 donne deux fois la même empreinte.

FICHIERS (tous créés, rien de modifié ailleurs) :
  jeu/simu, jeu/simu.cmd (non essayé), jeu/LISEZMOI.md, jeu/global.json, jeu/Directory.Build.props,
  jeu/Simu.slnx, jeu/.gitignore, jeu/.gitattributes
  jeu/src/Noyau/ : Hasard.cs, Maths.cs, Geometrie.cs, Empreinte.cs, Valeur.cs, Noyau.csproj
  jeu/src/Donnees/ : LectureStricte.cs, DonneesDuJeu.cs, Donnees.csproj
  jeu/src/Match.Contrat/ : Entree.cs, Moteur.cs, Lignes.cs, EmpreintesDesEntrees.cs, EcritureDuJournal.cs,
    JournalDuMatch.cs, LectureDuJournal.cs, Match.Contrat.csproj
  jeu/src/Match.Factice/ : MoteurFactice.cs, Match.Factice.csproj
  jeu/src/Commande/ : Programme.cs, Application.cs, Arguments.cs, Moteurs.cs, PreparationDuMatch.cs,
    Commande.csproj, Commandes/CommandeAide.cs, CommandeVerifier.cs, CommandeMatch.cs,
    CommandeRejouer.cs (bouche-trou), CommandeLot.cs (bouche-trou)
  jeu/donnees/par-defaut.json ; jeu/donnees/factice/ : reglages.json, scenario-essai.json, equipe-a.json,
    equipe-b.json, tactique-essai.json
  jeu/tests/ : Tests.csproj, Depot.cs, Noyau/, Donnees/, Match.Contrat/, Match.Factice/, Commande/,
    Architecture/ ; jeu/tests/references/empreintes-factice.json et mathematiques.json
  memoire/seances/2026-12-10-socle/tech-dev-simulation.md (ce rapport)

COMMENT VÉRIFIER :
  Commande à copier (depuis le dossier jeu/) : ./simu verifier
  Ce que tu dois voir : une dernière ligne « RÉSULTAT : TOUS LES TESTS PASSENT (163 sur 163). »
  Commande à copier : ./simu match --graine 42     (deux fois de suite)
  Ce que tu dois voir : sept lignes, dont « Empreinte : 2bc9.97be.63b1 », la même les deux fois, et la
  même que sous Linux. Avec --graine 43 : « Empreinte : 174b.5453.2b8d ».
  Si tu vois autre chose : copie le message et donne-le au CEO.

À VALIDER PAR RAPHAËL :
  Aucun point de conception nouveau : le socle ne contient aucune règle de jeu. Le moteur factice reste la
  proposition déjà marquée « À VALIDER PAR RAPHAËL » dans le plan technique. Les choix techniques
  ci-dessous sont pour le CTO.

CE QUI RESTE :
  - Rien n'a été lancé sur le Mac : l'égalité des empreintes entre Linux et le Mac (puce Apple) n'est pas
    prouvée. Deux tests la diront : « Maths : empreinte au bit près » et « Références : l'empreinte de la
    graine est retrouvée ».
  - Un seul kit essayé : 10.0.115. Aucun kit 10.0.4xx essayé.
  - jeu/simu.cmd : écrit, non essayé (aucune machine Windows).
  - LC_ALL=fr_FR.UTF-8 : commande lancée, même affichage, mais cette langue n'est pas installée sur la
    machine de la session (langues présentes : C, C.utf8, POSIX). L'essai ne prouve donc presque rien ;
    la garantie vient du réglage « InvariantGlobalization » et de l'écriture des nombres à partir d'entiers.
  - Visionneuse, rejouer, Mesures, Lot, seuils d'essai : pas faits, ce sont les tâches 2 et 3.
  - La loi normale (demande 6) et les situations de test (demande 4) : hors de cette tâche.
```

## EMPREINTE DE LA GRAINE 42 SOUS LINUX

```
2bc9.97be.63b1
```

Les quatre références (moteur factice version 1, scénario essai, fichiers par défaut) : graine 1 : `d40d.3447.9513` ; graine 42 : `2bc9.97be.63b1` ; graine 43 : `174b.5453.2b8d` ; graine 2026 : `f69f.58f7.8abf`. Référence des mathématiques : `7116.c4ba.06ec`.

## CHOIX TECHNIQUES À REPORTER DANS LE PLAN

1. **Hasard.** xoshiro256** (Blackman et Vigna, 2018), amorcé par SplitMix64 (Vigna, 2015) : quatre tirages de SplitMix64 font l'état de départ. Entiers seulement. Source des valeurs de référence : les tests du dépôt public `rust-random/rngs` (`rand_xoshiro`, fichiers `xoshiro256starstar.rs` et `splitmix64.rs`), qui disent les avoir produites avec le programme de référence des auteurs. **Relues en ligne le 2026-12-10** sur raw.githubusercontent.com. Le site des auteurs (prng.di.unimi.it) est refusé par le réseau de la session : non relu.
2. **Flux nommés.** État du flux = premier tirage de SplitMix64 sur la graine, combiné (ou exclusif) avec FNV-1a 64 bits du nom en UTF-8, puis amorçage comme ci-dessus. Les valeurs de test de FNV-1a sont **citées de mémoire, non relues** (le calcul les retrouve). Les premiers tirages des flux decision, physique et arbitre de la graine 42 sont figés dans un test.
3. **Graine.** Entier de 0 à 9007199254740991 (2 puissance 53, moins 1), pour qu'un navigateur relise la graine exactement dans l'en-tête. Limite de format, pas réglage.
4. **Mathématiques.** Sinus et cosinus : réduction de l'angle par la méthode de Cody et Waite (constantes de fdlibm, citées de mémoire, non relues), puis série de Taylor en forme de Horner ; uniquement + − × ÷. Racine : `Math.Sqrt`. Angle admis : de −1 000 000 à +1 000 000 radians, refus au-delà. Justesse contrôlée à 1e-12 contre des valeurs connues et contre les fonctions du langage (dans les tests seulement).
5. **Empreinte.** SHA-256 (fourni par .NET, norme FIPS 180-4) du texte en UTF-8 ; on garde les 6 premiers octets, écrits `xxxx.xxxx.xxxx`. Une seule fonction : `Empreinte.FormeCourte`. Empreinte du match : chaque ligne trame et evenement, dans l'ordre, suivie d'un saut de ligne. Valeur de test SHA-256 de « abc » : citée de mémoire, non relue.
6. **Version figée.** `jeu/global.json` : `"version": "10.0.100"`, `"rollForward": "latestFeature"`, `"allowPrerelease": false` ; `Directory.Build.props` : `net10.0`. Tout kit 10.0.x à partir de 10.0.100 convient, dont la série 10.0.4xx. **Essayé avec un seul kit, 10.0.115.** Essayé aussi : en demandant 10.0.200, le lanceur refuse avec le message en français prévu. Constat utile : quand aucun kit ne convient, `dotnet --version` échoue mais écrit quand même la liste des kits ; le lanceur regarde donc le code de sortie.
7. **Bibliothèque de tests.** xunit 2.9.3, xunit.runner.visualstudio 3.1.4, Microsoft.NET.Test.Sdk 17.14.1, versions exactes. Un seul projet de tests (`jeu/tests/Tests.csproj`) avec un dossier par module, au lieu d'un projet par module : un seul fichier de résultats à lire.
8. **Lecture et écriture des fichiers** : `System.Text.Json` (bibliothèque standard), confirmé. Les avertissements ne sont pas des erreurs. `InvariantGlobalization` activé. `UseAppHost` désactivé (on lance par `dotnet Commande.dll` : rien ne dépend du processeur). `NuGetAudit` désactivé. Essayé : `./simu match` depuis zéro, réseau coupé et cache de paquets vide, marche ; `./simu verifier` dans le même état affiche le message « bibliothèque de tests pas téléchargée ».

**Écarts avec le plan ou la consigne :**

- **Le poids du journal : 51,6 Mo pour un match complet** (55 540 lignes), contre « une dizaine de mégaoctets » estimés par le plan. À regarder avant la tâche 2 : la page de la visionneuse se fabrique à partir de ce fichier.
- **Le Noyau contient un arbre de valeurs (`Valeur`) et la lecture du JSON.** Raison : Données ne dépend que du Noyau, et Match.Contrat aussi ; les deux ont besoin du même arbre (réglages tactiques opaques, champs propres). Le rôle du Noyau dans le tableau « Modules » est à compléter.
- **Le terrain s'écrit `105.00` et `68.00` dans l'en-tête**, pas `105` et `68` : toute longueur passe par les centimètres et s'écrit avec deux décimales. Même nombre pour tout lecteur JSON.
- **Aucun nombre à virgule libre dans un journal.** L'écrivain n'accepte que des entiers et des nombres « fixes » (`Valeur.Fixe`, `Valeur.Metres`) ; un réel brut est refusé. C'est ce qui garantit le même texte partout.
- **La porte unique** s'écrit `JournalDuMatch.Jouer(moteur, entrée)` : elle rend les lignes une à une (le journal n'est jamais gardé entier en mémoire) et ajoute la ligne de fin. Le moteur n'émet que l'en-tête, les trames et les événements.
- **Le terrain est rangé dans `conditions`** (l'entrée n'a que six champs) ; **le nombre de pas par seconde est un réglage du moteur.**
- **Chaque moteur déclare** les réglages qu'il demande et les clés tactiques qu'il connaît : c'est ce qui permet au module Données de lire strictement sans connaître aucun moteur.
- **Fichiers du moteur factice** à plat dans `jeu/donnees/factice/` (`scenario-<nom>.json`, `reglages.json`…). Pour les autres moteurs, Données cherche déjà dans `donnees/reglages/`, `scenarios/`, `equipes/`, `tactiques/`.
- **Option ajoutée : `--sans-positions`** sur `match`, pour que l'option du contrat soit vérifiable à la main.
- **Le moteur factice a neuf réglages**, et trois genres d'événements : `essai_rebond` (sans joueur), `essai_contact` (joueur, équipe, un champ objet ou null), `essai_signal` (issue différée, `pas_fin`, écrit hors de l'ordre des pas).
- **Codes de sortie** : 0 réussite, 1 erreur prévue, 2 erreur imprévue.
- **Test des noms interdits** : il interdit aussi tout dictionnaire non trié dans les trois modules, faute de pouvoir reconnaître « un parcours qui produit une sortie ».

## POUR LES DEUX DÉVELOPPEURS SUIVANTS

**Lire un journal** (module Match.Contrat) :

- `LectureDuJournal.LireFichier(chemin)` rend les lignes une à une : `Entete`, `Trame`, `Evenement`, `Fin`. Une sorte de ligne inconnue est sautée ; un `version_format` plus grand lève `JournalIllisible` (message en français).
- Les positions sont des `PointCm` (centimètres entiers). Les champs inconnus sont gardés dans `ChampsAjoutes` (en-tête, équipe, joueur, ballon) et `ChampsPropres` (événement, avec `ChampPropre("pas_fin")`).
- **Ne suppose jamais l'ordre des pas** : le moteur factice écrit exprès ses `essai_signal` en retard.
- Terrain et nombre de joueurs : dans l'en-tête, jamais en dur.
- Relire une ligne puis la réécrire par `EcritureDuJournal.Ecrire` redonne le même texte : l'empreinte d'un fichier avec positions se recalcule par `Empreinte.DeLignes`.
- Sans passer par un fichier (pour le Lot) : `JournalDuMatch.Jouer(moteur, entree)` rend des `LigneEcrite` (la ligne typée et son texte) ; la dernière est la `Fin` avec l'empreinte. Un match prend environ 0,9 seconde avec l'écriture du fichier.

**Brancher une commande** (module Commande) :

- `rejouer` : remplir `jeu/src/Commande/Commandes/CommandeRejouer.cs` ; `lot` : `CommandeLot.cs`. Elles sont déjà dans la liste `Application.Commandes` et dans l'aide (retirer « PAS ENCORE CONSTRUITE » du résumé).
- Options : `Arguments.Lire(nom, arguments, optionsAValeur, drapeaux)`, puis `Graine(nom)`.
- Moteur, scénario, fichiers, entrée : `PreparationDuMatch.Preparer(contexte, arguments)`, puis `.Entree(graine, ecrireLesPositions)` et `.AfficherLeChoix(sortie)` pour les deux premières lignes de la maquette.
- Nom du fichier du journal : `CommandeMatch.FichierDuJournal(graine)`.
- Erreur prévue : lever `ErreurDeCommande` avec un message en français. Écrire dans `contexte.Sortie`, jamais dans la console directement (les tests appellent `Application.Lancer`).
- Nouveau module : créer `jeu/src/<Module>/<Module>.csproj`, l'ajouter aux références de `Commande.csproj` et de `tests/Tests.csproj` ; le test d'architecture contrôle ses dépendances.
- Les tests qui abîment des fichiers travaillent sur `Depot.CopieDesDonnees()`.

## COMMANDES LANCÉES

Toutes lancées dans la session, sous Linux, kit 10.0.115, depuis un dossier nettoyé (ni `bin`, ni `obj`, ni `sorties`). Notes : les trois premières lignes du journal sont longues, elles sont recopiées entières ; pour l'erreur imprévue, le code affiché (0) est celui de `head` : le vrai code de sortie est 2, contrôlé par un test.

```

$ dotnet --version
10.0.115
[code de sortie : 0]

$ ./simu aide
Préparation… (la première fois, cela peut prendre une minute)
simu : le banc d'essai du moteur de match.
Pour l'instant, c'est le MOTEUR FACTICE qui joue : ce n'est pas encore du football.

Commandes (à taper depuis le dossier jeu/) :
  ./simu match --graine 42      Joue un match et écrit son journal. Même graine, même empreinte.
  ./simu rejouer --graine 42    Rejoue un match par sa graine et le montre en pastilles. PAS ENCORE CONSTRUITE.
  ./simu lot --matchs 1000      Joue beaucoup de matchs et affiche le tableau vert ou rouge. PAS ENCORE CONSTRUITE.
  ./simu verifier               Lance tous les tests automatiques et dit s'ils passent.
  ./simu aide                   Affiche cette liste.

Options des commandes match, rejouer et lot :
  --moteur <nom>                Le moteur à utiliser, à la place de celui de donnees/par-defaut.json.
                                Moteurs construits : factice. Prévus, pas encore construits : agents, zones.
  --scenario <nom>              Le scénario à utiliser (qui joue contre qui), à la place de celui par défaut.
Option de la commande match :
  --sans-positions              N'écrit pas les positions dans le fichier du journal. Le match et son empreinte ne changent pas.

Si une commande affiche autre chose que prévu : copie le message et donne-le au CEO.
[code de sortie : 0]

$ ./simu verifier
Vérification : lancement de tous les tests automatiques…
(La première fois, la bibliothèque de tests se télécharge : il faut internet, et une à deux minutes.)

Tests réussis  : 163
Tests en échec : 0

RÉSULTAT : TOUS LES TESTS PASSENT (163 sur 163).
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

$ cd / && /home/user/jeu-gestion-foot/jeu/simu match --graine 42; cd /home/user/jeu-gestion-foot/jeu
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Graine    : 42
Équipes   : Équipe A (ronds) contre Équipe B (carrés)
Match joué : 54000 pas simulés, 1537 événements.
Empreinte : 2bc9.97be.63b1
Journal écrit dans : sorties/matchs/match-42.journal.jsonl
[code de sortie : 0]

$ LC_ALL=fr_FR.UTF-8 ./simu match --graine 42
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Graine    : 42
Équipes   : Équipe A (ronds) contre Équipe B (carrés)
Match joué : 54000 pas simulés, 1537 événements.
Empreinte : 2bc9.97be.63b1
Journal écrit dans : sorties/matchs/match-42.journal.jsonl
[code de sortie : 0]

$ ./simu match --graine 42 --sans-positions
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Graine    : 42
Équipes   : Équipe A (ronds) contre Équipe B (carrés)
Match joué : 54000 pas simulés, 1537 événements.
Empreinte : 2bc9.97be.63b1
Journal écrit dans : sorties/matchs/match-42.journal.jsonl
Positions non écrites dans le fichier (option --sans-positions) : l'empreinte est la même qu'avec elles.
[code de sortie : 0]

$ ./simu match --graine 42 --moteur factice --scenario essai
Moteur    : factice, version 1      (demandé par --moteur ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (demandé par --scenario)
Graine    : 42
Équipes   : Équipe A (ronds) contre Équipe B (carrés)
Match joué : 54000 pas simulés, 1537 événements.
Empreinte : 2bc9.97be.63b1
Journal écrit dans : sorties/matchs/match-42.journal.jsonl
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

$ ./simu match
ERREUR : Il manque la graine.
La graine est le nombre entier qui désigne le match : même graine, même match.
Exemple : ./simu match --graine 42
[code de sortie : 1]

$ ./simu match --graine abc
ERREUR : La graine « abc » n'est pas un nombre entier.
Écris-la en chiffres seulement, sans espace, sans point et sans virgule.
Exemple : ./simu match --graine 42
[code de sortie : 1]

$ ./simu match --graine -5
ERREUR : La graine « -5 » est négative.
Une graine est un nombre entier entre 0 et 9007199254740991.
Exemple : ./simu match --graine 42
[code de sortie : 1]

$ ./simu match --graine 9007199254740992
ERREUR : La graine « 9007199254740992 » est trop grande.
Une graine est un nombre entier entre 0 et 9007199254740991.
Exemple : ./simu match --graine 42
[code de sortie : 1]

$ ./simu match --graine 42 --vitesse 3
ERREUR : Option inconnue : « --vitesse ».
Options possibles pour la commande match : --graine <valeur>, --moteur <valeur>, --scenario <valeur>, --sans-positions.
Pour le détail : ./simu aide
[code de sortie : 1]

$ ./simu match --graine 42 --moteur turbo
ERREUR : Moteur inconnu : « turbo » (demandé par --moteur).
Moteurs construits : factice. Prévus, pas encore construits : agents, zones.
Exemple : ./simu match --graine 42 --moteur factice
[code de sortie : 1]

$ ./simu match --graine 42 --moteur agents
ERREUR : Le moteur « agents » (demandé par --moteur) n'est pas encore construit.
Moteurs construits : factice. Prévus, pas encore construits : agents, zones.
Exemple : ./simu match --graine 42 --moteur factice
[code de sortie : 1]

$ ./simu match --graine 42 --scenario finale
ERREUR : Scénario inconnu : « finale » (demandé par --scenario).
Scénarios possibles pour le moteur factice : essai.
Exemple : ./simu match --graine 42 --scenario essai
[code de sortie : 1]

$ ./simu rejouer --graine 42
ERREUR : commande pas encore construite : rejouer.
Elle arrive à l'étape S4 du socle, avec la visionneuse. En attendant : ./simu match --graine 42
[code de sortie : 1]

$ ./simu lot --matchs 1000
ERREUR : commande pas encore construite : lot.
Elle arrive à l'étape S5 du socle, avec les mesures et le tableau des seuils. En attendant : ./simu match --graine 42
[code de sortie : 1]

$ mv donnees/factice/reglages.json /tmp/reglages.absent && ./simu match --graine 42
ERREUR : Fichier introuvable : donnees/factice/reglages.json
Ce fichier contient les valeurs de réglage du moteur « factice ». Il fait partie du dépôt : remets-le en place (ou récupère de nouveau le dépôt), puis relance.
[code de sortie : 1]

$ sed -i 's/"valeur": 12,/"valeur": 12/' donnees/factice/reglages.json && ./simu match --graine 42
ERREUR : Fichier mal formé : donnees/factice/reglages.json, ligne 22
Défaut : le texte n'est pas du JSON correct (accolade, guillemet ou virgule en trop ou en moins).
Corrige cette ligne (ou la précédente), ou reprends le fichier d'origine du dépôt, puis relance.
[code de sortie : 1]

$ sed -i 's/"unite": "minutes",/"unite": "minutes", "note": 3,/' donnees/factice/reglages.json && ./simu match --graine 42
ERREUR : Clé inconnue dans donnees/factice/reglages.json : « valeurs → temps.duree_du_match → note »
Clés attendues à cet endroit : valeur, unite, mecanisme.
Corrige le nom de la clé ou retire-la, puis relance.
[code de sortie : 1]

$ sed -i 's/"valeur": 12,/"valeur": 13,/' donnees/factice/reglages.json && ./simu match --graine 42
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Graine    : 42
Équipes   : Équipe A (ronds) contre Équipe B (carrés)
Match joué : 54000 pas simulés, 1605 événements.
Empreinte : 5a25.10d9.f2b2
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

$ ls -l simu
-rwxr-xr-x 1 root root 3381 Dec 10 14:28 simu
[code de sortie : 0]

$ ls -l sorties/matchs/match-42.journal.jsonl && wc -l sorties/matchs/match-42.journal.jsonl
-rw-r--r-- 1 root root 51605922 Dec 10 14:29 sorties/matchs/match-42.journal.jsonl
55540 sorties/matchs/match-42.journal.jsonl
[code de sortie : 0]

$ head -n 3 sorties/matchs/match-42.journal.jsonl
{"type":"entete","format":"journal-de-match","version_format":1,"moteur":{"nom":"factice","version":1},"graine":42,"pas_par_seconde":10,"terrain":{"longueur":105.00,"largeur":68.00},"equipes":{"A":{"nom":"Équipe A","joueurs":[{"numero":1},{"numero":2},{"numero":3},{"numero":4},{"numero":5},{"numero":6},{"numero":7},{"numero":8},{"numero":9},{"numero":10},{"numero":11}]},"B":{"nom":"Équipe B","joueurs":[{"numero":1},{"numero":2},{"numero":3},{"numero":4},{"numero":5},{"numero":6},{"numero":7},{"numero":8},{"numero":9},{"numero":10},{"numero":11}]}},"fournit":"continues","reglages_tactiques_non_lus":["essai.inutilise"],"empreintes":{"reglages":"bbc6.3e4f.e830","equipes":"6931.93af.90d7","tactiques":"9939.29fa.297b","conditions":"541a.7705.c294"}}
{"type":"trame","pas":0,"ballon":{"position":[0.00,0.00],"hauteur":0.00},"joueurs":{"A":[{"numero":1,"position":[-22.32,-0.35]},{"numero":2,"position":[-45.89,2.31]},{"numero":3,"position":[-45.60,-7.57]},{"numero":4,"position":[-16.15,-21.08]},{"numero":5,"position":[-21.34,-12.13]},{"numero":6,"position":[-50.93,-21.64]},{"numero":7,"position":[-41.37,7.17]},{"numero":8,"position":[-11.40,4.55]},{"numero":9,"position":[-42.74,30.69]},{"numero":10,"position":[-52.27,33.71]},{"numero":11,"position":[-21.50,1.64]}],"B":[{"numero":1,"position":[23.54,-18.67]},{"numero":2,"position":[34.32,18.74]},{"numero":3,"position":[0.92,26.78]},{"numero":4,"position":[13.38,3.93]},{"numero":5,"position":[14.07,-28.15]},{"numero":6,"position":[33.84,22.42]},{"numero":7,"position":[48.77,21.82]},{"numero":8,"position":[14.32,-16.01]},{"numero":9,"position":[8.31,10.13]},{"numero":10,"position":[9.36,-5.46]},{"numero":11,"position":[11.41,-16.42]}]}}
{"type":"trame","pas":1,"ballon":{"position":[0.82,-0.88],"hauteur":0.21},"joueurs":{"A":[{"numero":1,"position":[-22.66,-0.56]},{"numero":2,"position":[-45.54,2.49]},{"numero":3,"position":[-45.20,-7.59]},{"numero":4,"position":[-15.77,-21.19]},{"numero":5,"position":[-21.61,-11.83]},{"numero":6,"position":[-50.61,-21.40]},{"numero":7,"position":[-40.97,7.19]},{"numero":8,"position":[-11.75,4.73]},{"numero":9,"position":[-42.35,30.60]},{"numero":10,"position":[-52.24,33.31]},{"numero":11,"position":[-21.15,1.82]}],"B":[{"numero":1,"position":[23.14,-18.60]},{"numero":2,"position":[33.96,18.57]},{"numero":3,"position":[1.31,26.70]},{"numero":4,"position":[13.01,4.09]},{"numero":5,"position":[13.73,-27.95]},{"numero":6,"position":[33.45,22.32]},{"numero":7,"position":[48.38,21.91]},{"numero":8,"position":[14.68,-15.85]},{"numero":9,"position":[7.96,10.32]},{"numero":10,"position":[9.00,-5.29]},{"numero":11,"position":[11.11,-16.15]}]}}
[code de sortie : 0]

$ tail -n 1 sorties/matchs/match-42.journal.jsonl
{"type":"fin","pas":54000,"trames":54001,"evenements":1537,"empreinte":"2bc9.97be.63b1"}
[code de sortie : 0]

$ grep -m 3 "\"type\":\"evenement\"" sorties/matchs/match-42.journal.jsonl
{"type":"evenement","pas":19,"genre":"essai_contact","joueur":1,"equipe":"B","position":[15.58,-16.65],"issue":"devie","precedent":null,"pastille":[16.03,-17.47]}
{"type":"evenement","pas":36,"genre":"essai_rebond","joueur":null,"equipe":null,"position":[25.45,-33.50],"issue":"bord_de_largeur"}
{"type":"evenement","pas":83,"genre":"essai_rebond","joueur":null,"equipe":null,"position":[52.28,15.87],"issue":"bord_de_longueur"}
[code de sortie : 0]

$ time ./simu match --graine 42
Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)
Scénario  : essai                   (par défaut)
Graine    : 42
Équipes   : Équipe A (ronds) contre Équipe B (carrés)
Match joué : 54000 pas simulés, 1537 événements.
Empreinte : 2bc9.97be.63b1
Journal écrit dans : sorties/matchs/match-42.journal.jsonl

real	0m0.909s
user	0m0.802s
sys	0m0.171s
[code de sortie : 0]

$ rm -rf sorties/matchs && touch sorties/matchs && ./simu match --graine 42 2>&1 | head -n 6; rm -f sorties/matchs
ERREUR IMPRÉVUE : copie ce message et donne-le au CEO.
Commande tapée : simu match --graine 42
Détail technique :
System.IO.IOException: The file '/home/user/jeu-gestion-foot/jeu/sorties/matchs' already exists.
   at System.IO.FileSystem.CreateDirectory(String fullPath, UnixFileMode unixCreateMode)
   at System.IO.Directory.CreateDirectory(String path)
[code de sortie : 0]

$ ./simu verifier
Vérification : lancement de tous les tests automatiques…
(La première fois, la bibliothèque de tests se télécharge : il faut internet, et une à deux minutes.)

Tests réussis  : 163
Tests en échec : 0

RÉSULTAT : TOUS LES TESTS PASSENT (163 sur 163).
[code de sortie : 0]
```

## Reprise après la relecture du CTO

Reprise ciblée du socle (commit 8f147d8), le 2026-12-10, d'après les trois reprises R1, R2, R3 de la relecture de `chef-cto`. Les trois ont été confiées par le CEO à `tech-dev-simulation` (R2 était fléchée vers `tech-outils`). Rien d'autre n'a été touché. Aucun commit, aucun `git add`.

```
FAIT : les trois reprises R1, R2, R3 sont faites, chacune avec son test. Aucune empreinte n'a bougé
(graine 42 = 2bc9.97be.63b1, graine 7 = 9cfa.9147.c61c, tests/references/ inchangé) ; 266 tests sur 266.

FICHIERS :
R1 (champs ajoutés au niveau de la trame)
- jeu/src/Match.Contrat/Lignes.cs : « Trame » reçoit « ChampsAjoutes » (vide par défaut).
- jeu/src/Match.Contrat/EcritureDuJournal.cs : « EcrireTrame » les écrit après « joueurs » ; noms réservés
  type, pas, ballon, joueurs. Sans champ ajouté, le texte est celui d'avant, au caractère près.
- jeu/src/Match.Contrat/LectureDuJournal.cs : « LireTrame » les garde au lieu de les jeter.
- jeu/tests/Match.Contrat/TestsDuJournal.cs : 1 test relire-réécrire (texte exact, ordre gardé, effet sur
  l'empreinte, trame sans ajout inchangée) et 5 cas de nom réservé ou donné deux fois.
R2 (code de sortie 1 en cas de DÉFAUT)
- jeu/src/Commande/Commandes/CommandeLot.cs : un second constructeur reçoit la fabrique du moteur de chaque
  match ; le constructeur sans argument garde le comportement d'avant. C'est la seule couture ajoutée.
- jeu/tests/Commande/TestsDeLot.cs : 1 test au niveau de la commande. Un moteur d'essai (le factice, plus
  des anomalies techniques fabriquées) donne 3 anomalies sur 4 matchs : ligne DÉFAUT, code 1, tableau et
  matchs.csv tout de même enregistrés (colonne anomalies : 0, 1, 0, 2). Témoin sans anomalie : CORRECT, code 0,
  affichage identique à celui de la vraie commande.
R3 (exemple affiché quand le scénario est inconnu)
- jeu/src/Commande/PreparationDuMatch.cs : « Preparer » reçoit la ligne d'exemple de la commande qui appelle.
- jeu/src/Commande/Commandes/CommandeMatch.cs, CommandeRejouer.cs, CommandeLot.cs : chacune passe son exemple.
- jeu/tests/Commande/TestsDesCommandes.cs : 3 cas (match, rejouer, lot), une seule ligne d'exemple, la bonne.
Autre
- jeu/LISEZMOI.md : « 256 sur 256 » devient « 266 sur 266 » (seul endroit où le nombre était écrit).
- jeu/sorties/ : vidé.

COMMENT VÉRIFIER :
Commande à copier : ./simu verifier
Ce que tu dois voir : RÉSULTAT : TOUS LES TESTS PASSENT (266 sur 266).
Commande à copier : ./simu rejouer --graine 42 --sans-ouvrir
Ce que tu dois voir : Empreinte : 2bc9.97be.63b1
Commande à copier : ./simu lot --matchs 1000
Ce que tu dois voir : 6 lignes VERT, « 6 verts sur 6. », « anomalies techniques 0, attendu 0. CORRECT »
Commande à copier : ./simu lot --matchs 10 --scenario inconnu
Ce que tu dois voir : en dernière ligne, « Exemple : ./simu lot --matchs 1000 --scenario essai »
Si tu vois autre chose : copie le message et donne-le au CEO.

À VALIDER PAR RAPHAËL : rien de nouveau.

CE QUI RESTE :
- Même défaut que R3, non corrigé parce que hors des trois points : pour un MOTEUR inconnu ou pas encore
  construit, « Moteurs.Trouver » (jeu/src/Commande/Moteurs.cs, l. 23 et 26) affiche encore
  « Exemple : ./simu match --graine 42 --moteur factice » sous lot et sous rejouer. À décider par le CTO.
- Le plan ne dit pas quels champs iront au niveau de la trame (le sens d'attaque par période, point du
  plan 0.4, est un candidat) : R1 ouvre la place, elle ne la remplit pas.
- Les trois captures d'écran de la visionneuse qui se trouvaient dans jeu/sorties/ (capture-visionneuse-*.png,
  non suivies par git) ont été supprimées avec le reste, puisque la consigne était de vider le dossier.
- Mac non essayé, comme avant.
```

Affichages constatés sous Linux, après la reprise :

```
$ ./simu verifier
Tests réussis  : 266
Tests en échec : 0

RÉSULTAT : TOUS LES TESTS PASSENT (266 sur 266).

$ ./simu rejouer --graine 42 --sans-ouvrir
Match rejoué à partir de la graine 42.
Identique au journal enregistré : OUI
Empreinte : 2bc9.97be.63b1
[code de sortie : 0]
(le journal enregistré datait d'avant la reprise : le rejeu lui est identique)

$ ./simu rejouer --graine 7 --sans-ouvrir
Empreinte : 9cfa.9147.c61c

$ ./simu lot --matchs 1000
ESSAI-1   rebonds_par_match              993.66     de 950 à 1050 rebonds par match        VERT
ESSAI-2   ecart_typique_des_signaux      12.76      de 10 à 16 signaux                     VERT
ESSAI-3   part_des_contacts_A            0.5020     de 0.45 à 0.55 du total des contacts   VERT
ESSAI-4   contacts_par_match_B           179.83     de 160 à 200 contacts par match        VERT
ESSAI-5   distance_du_ballon_par_match   64453.65   de 60000 à 70000 mètres par match      VERT
ESSAI-6   hauteur_moyenne_du_ballon      1.2733     de 1.2 à 1.35 mètres                   VERT

6 verts sur 6.
Contrôle du code (hors compte) : anomalies techniques 0, attendu 0. CORRECT
Durée de ce lot : 1 min 19 s, sur 4 cœurs.
[code de sortie : 0]

$ ./simu lot --matchs 10 --scenario inconnu
ERREUR : Scénario inconnu : « inconnu » (demandé par --scenario).
Scénarios possibles pour le moteur factice : essai.
Exemple : ./simu lot --matchs 1000 --scenario essai
[code de sortie : 1]
```

Contrôle que le test de R2 sait échouer : avec le code de sortie forcé à 0 dans `CommandeLot.cs`, `./simu verifier` a rendu « ÉCHEC. 1 test(s) sur 266 ne passent pas » (attendu 1, obtenu 0) ; le code a été remis, puis 266 sur 266.
