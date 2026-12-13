# Priorités

Ce sur quoi on travaille, dans l'ordre. Le CEO tient ce fichier à jour après chaque board et chaque mission.

## Maintenant (2026-12-13, étape 2 du moteur, la défense)

Fait et validé sur son Mac : 2.0a à 2.2b, puis 2.1e. 2.2c et 2.2d sont fusionnées et attendent sa fiche. Détail : `memoire/suivi-des-etapes.md`.

1. **Contrôles ratés** (comité du 2026-12-13), dès qu'il valide la carte :
   - en parallèle :
     - `recherche-statistiques` lit StatsBomb Open Data et le jeu Wyscout de Pappalardo (2019) : contenu, licence commerciale, effectifs par situation ; il écrit la définition commune « raté = perte au premier contact » ;
     - `tech-moteur-physique` code le raté physique (le ballon garde une part de sa vitesse, dans sa direction ; fini le ballon posé à 2 m au hasard) ;
     - `tech-outils` code un compteur des pertes de balle par cause (coupée au départ, coupée en route, contrôle raté du receveur, reprise après un contre ou une interception) ;
   - puis `design-technique` réécrit R59 cause par cause (4 causes au plus ; le malus de 0,25 est remplacé par un temps de préparation) ; chaque valeur est sourcée ou marquée « sans source » ;
   - banc d'essai pour Raphaël : la même passe jouée 1 000 fois.
2. **Passes coupées en route** (321 dans le match 42, 87 % des pertes) : nouveau sujet, le plus gros levier. D'abord la Recherche (comment une vraie passe est choisie et dosée, et comment un défendeur coupe en route), puis le diagnostic, puis la règle. Les passes lobées sont encore touchées à 27,5 % dans les 0,4 s.
3. **Placement de la défense devant la surface** : l'axe n'est fermé par personne (84 tirs sur 102 sans défenseur sur la ligne). D'abord la Recherche, puis `design-tactique`.
4. Ensuite :
   - le presseur collé de R76 et l'option (b) de R37 (`design-tactique`) ;
   - la lenteur du lot (1 h 45, `tech-performance`) ;
   - l'indicateur buts et tirs (`qualite-simulation`) ;
   - S43 « au pas 100 » et « 56 situations » à corriger dans la spec ;
   - la tâche « un joueur envoyé au ballon ne couvre pas » ;
   - puis 2.3a à 2.6. Aucun cycle de 2.6 tant que des matchs bloqués restent.
5. Fixer l'objectif à 12 mois (prochain `/board`).

## Ensuite

4. Coder les étapes 1 et 2 du moteur de match d'après la spécification (mission Technique), puis les cycles de correction jugés sur la liste des tests.
5. Fait le 2026-12-11 : repères sur les duels, fautes et tacles (`recherche/statistiques/03-duels-fautes-tacles.md`). Suite : 2.0b (`design-equilibrage`, trois seuils).

## Plus tard

- Étude de prix et choix des plateformes (missions Business).
- Premiers repères du football réel pour le système choisi (mission Recherche football).
- Feuille de route et registre des risques (mission Production), une fois le premier board rendu.
- Charte graphique (mission Art et Audio), quand les premiers écrans sont spécifiés.
- Première veille sur ce que les passionnés reprochent aux jeux actuels (mission Marketing).

## En attente de Raphaël (mis à jour le 2026-12-13, 7 h Paris)

- **Fiche de test 2.2c et 2.2d** (`qualite/fiches-de-test/2026-12-13-etape-2-taches-2-2c-2-2d.md`, 8 lignes). Les deux tâches sont fusionnées dans main : 1 030 tests, graine 42 `af5d.9893.72f2`, graine 18 `10ed.38e1.5e97`.
- **Carte de décision « Valides-tu le plan du comité sur les contrôles ratés ? »**. Option recommandée : « Oui, taux réels par situation ». Compte rendu : `memoire/decisions/2026-12-13-controles-sans-source.md`.
- Écart de la Qualité, à lui faire trancher plus tard : faut-il refuser `temporisation.delai_usure` hors de 28 à 100 et `temporisation.usure` au-dessus de 0,05 ?

## Historique de cette section


- **2026-12-12 : fiche de test 2.2b** (`qualite/fiches-de-test/2026-12-12-etape-2-tache-2-2b.md`), 2.2b acceptée par Qualité et CTO (977 tests, graine 42 `7964.a4e2.508c`).
- **2.1e acceptée par le CTO**, sur la branche `etape-2-1e` (987 tests, graine 42 `2de9.f32a.3305`) : à fusionner dans main **après** la fiche 2.2b de Raphaël, puis Qualité et fiche 2.1e.
- **Ordre (CTO, 2026-12-12, fin de journée)** : fusion de 2.1e ; en parallèle spec du blocage de la graine 18 (`design-technique`), `tech-performance` (lot 38 min 45 s → 15 min), indicateur buts et tirs au lot (`qualite-simulation`) ; puis code du blocage (`tech-moteur-ia`), compteurs et règle « au plus k joueurs au ballon » ; « un joueur envoyé au ballon ne couvre pas » ; 2.3a à 2.6. Aucun cycle de 2.6 tant que des matchs bloqués restent. Consignes : `memoire/seances/2026-12-12-etape-2-tache-2-1e/chef-cto-relecture-retouche.md`.

- Fait le 2026-12-10 : guide d'installation suivi jusqu'à la récupération du projet, fiche de test du socle entièrement cochée.
- Les cinq choix de jeu de la spécification.
- Les points à valider sur le plan technique et sur les repères (`memoire/questions-ouvertes.md`).
