VERDICT : À REPRENDRE (un seul écart sur les règles fixes suffit : M32, noms ressemblant à de vrais noms). Le code, lui, est conforme et reproductible.

FAIT (refait par moi, pas copié du rapport)
- `./simu monde --graine 42` (deux fois), 7, 18 : 15 OK, 0 ÉCHEC chaque fois. Empreinte 42 `b9f6.edb7.807f` ; contrôle 42 `8acaf32abc09c0e7`, 7 `d20fa038581e1818`, 18 `73b512382f65f099` : identiques à l'attendu. Empreintes de fichiers 7 : `b550.02f0.1c50`, 18 : `9cf3.c10c.c88f`. Les trois JSON de 42 : sha256 identiques entre deux lancements (M1).
- `dotnet test --filter Monde` : 82 réussis, 0 échec. `git diff --stat` : 9 fichiers modifiés (LISEZMOI, Simu.slnx, Application.cs, Commande.csproj, 3 tests d'architecture/commande, Tests.csproj, contrat joueur) ; aucun `Match.*`. Suite entière de 6 min non lancée.
- Programme Python TEL QUE LIVRÉ : donne 269127570f3c558c (42), pas 8acaf... Avec la ligne M10 alignée (copie dans /tmp, dépôt intact) : 8acaf32abc09c0e7, d20fa038581e1818, 73b512382f65f099 = code. Écart 1 du développeur confirmé.
- JSON de 42 : 334 clubs, 10 460 joueurs ; 18 champs joueur = exactement ceux de la spec ; 14 attributs (15 avec `reflexes`, gardiens seulement) ; zéro attribut hors liste, zéro nom réservé ; plafonds 20 à 99 ; champs clubs conformes.
- Relu GenerateurDeMonde.cs et FluxDuMonde.cs contre M1 à M31 : M2 à M31 codées comme écrites (stade = division par effets 1,24/1,17/1,06 équivaut à 1/0,81/0,69/0,65 ; M30 « × 0,4 si l'origine est plus riche » compare R1). Aucune horloge ni Random ; validations « Cas limites » présentes (clubs 200 à 400, joueurs 8 000 à 15 000, division ≥ 4).

POINTS À REPRENDRE
1. BLOQUANT, règle fixe M32 : le générateur produit de vrais noms. Dans les graines 42/7/18 : « Nuno Mendes » (42, 7), « Nelson Oliveira » (7, 18) = vrais footballeurs. Autres combinaisons possibles de l'espace (prénom + racine + suffixe) : Diego Lopez, Tiago Mendes, Pedro Mendes. Villes/clubs réels générés : Novara (club italien), Oberhausen, Nordhausen (clubs allemands), Hradec (Hradec Králové), Villanova, Albano, Cascia, Kamenice, Velice, Lyngby (dans l'espace). Sources : mes connaissances, la recherche web n'étant pas disponible ici ; à confirmer par la Recherche. Attendu : retirer les racines/suffixes qui recomposent ces noms (Lop+ez, Mend+es/ez, Oliv+eira, Teix+eira, Zan+etti, Nov+ara, Ober/Nord+hausen, Hrad+ec, Lyng+by, Villa+nova, etc.), puis relire noms.json entièrement. Aussi à revoir : formes de clubs « Rudnik/Sloga {L} », « Real {L} », « Sporting {L} » (préfixes de vrais clubs).
2. Non bloquant : le programme Python livré ne donne pas les mêmes empreintes que le code (une ligne M10) ; critère d'acceptation de la spec non tenu tel quel. Corriger la ligne dans le .py ou le texte M10.
3. Non bloquant, textes périmés dans la spec : « Il n'a pas pu être lancé », « 14 OK » (le code en a 15, T1b), chemin `donnees/monde/genere/<graine>/` (le code écrit `sorties/monde/<graine>/`), « version_format » vs `version` dans noms.json.
4. Non bloquant, écart 6 : M1 dit graine 64 bits, le code borne à 2^53−1. Acceptable (JSON) mais à corriger dans M1. Écarts 2, 3, 4, 5 : acceptables (emplacement = À VALIDER PAR RAPHAËL ; coupures jamais atteintes ; T10 plus strict).

SIGNAUX HORS FOURCHETTE (non réglés)
- Haut/bas D1 124 (Aurelia, 60 à 98 selon la graine) et part des 2 premiers 60 à 71 % (repère 40 à 55) : conséquence directe des choix de la spec (C4 Aurelia « 2 × 8 » avec rapport D1/D2 de 9) ; le code applique le texte. Défaut de paramètre de spec, pas de code ; la spec interdit de régler sur la fourchette.
- Champions 1 sur 20 ans (Aurelia, Hessmark, Dravinia) : η = 0,30 (choix C3) face à des écarts de revenus de géants ; le repère R1 est « source faible ». Choix assumé, mais l'effet (un seul champion) est plus fermé que les 4 à 6 annoncés pour C3 : à signaler à Raphaël.
- D1 sur 10 ans 0,81 à 0,91 contre 0,68 : M16 (rappel 0,25) et η = 0,30 rendent les promus peu menaçants ; règle de la spec (SS non sourcées), pas un défaut du code.

COMMENT VÉRIFIER : `cd jeu && ./simu monde --graine 42` : `Empreinte : b9f6.edb7.807f`, `15 OK, 0 ÉCHEC`. Puis chercher « Nuno Mendes » dans `jeu/sorties/monde/42/joueurs.json`.
FICHIERS : aucun modifié (seulement ce rapport).
CE QUI RESTE : recherche web non faite (outil absent) ; suite complète non lancée.
