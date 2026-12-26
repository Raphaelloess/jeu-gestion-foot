# simu : le banc d'essai du moteur de match

Socle terminé, étape 1 du moteur en cours (tâche 1.4c2, 2026-12-11 : **le premier match complet du moteur à agents**). Depuis cette tâche, `match` et `rejouer` jouent par défaut le vrai moteur, le **moteur à agents**, version 1, avec le scénario `base` : deux équipes de onze, la tactique `base-442` des deux côtés, deux périodes. Chaque joueur perçoit, décide et agit ; le score sort de ce qui se passe sur le terrain.

**Ce match n'est pas encore du football crédible, et c'est attendu à l'étape 1.** Il n'y a ni duel ni tacle (suite de l'étape 2 ; depuis la tâche 2.2a2, un défenseur sort sur le porteur pour le cadrer, couper une passe ou le presser ; depuis la tâche 2.2b, la ligne défensive s'aligne, les autres marquent l'adversaire proche et un partenaire couvre la place du défenseur qui sort), et le gardien est provisoire : les équipes se passent le ballon, tirent beaucoup et marquent beaucoup trop (6 à 9 pour la graine 42). Aucun chiffre n'a été retouché pour faire joli : l'écart est signalé à l'Équilibrage et à la Qualité.

L'ancien **MOTEUR FACTICE** (des pastilles qui se promènent, un ballon qui rebondit) n'est plus pris par défaut, mais il reste appelable par son nom : ajoute `--moteur factice --scenario essai` à la commande. Son empreinte de la graine 42 n'a pas bougé : `2bc9.97be.63b1`. La commande `lot` du moteur à agents, elle, existe depuis la tâche 1.5b (voir « Le lot du moteur à agents » plus bas) ; le lot du factice garde ses deux options.

Le moteur à agents joue aussi des situations de test (`situation`) : faire courir un joueur et rouler un ballon (tâche 1.2a), placer les joueurs (1.3), jouer le ballon, le sortir et le remettre en jeu (1.4a), tirer, contrer, arrêter (1.4b), laisser le porteur choisir son geste (1.4c1), faire sortir un défenseur sur le porteur (2.2a2), aligner la ligne défensive, marquer et couvrir (2.2b).

## Où se placer

Ouvre le Terminal et place-toi dans le dossier `jeu/` du dépôt (le guide `operations/guides/01-installer-le-necessaire.md` dit où le dépôt est rangé). Toutes les commandes se tapent depuis ce dossier.

La première fois, une ligne « Préparation… » s'affiche et la commande met jusqu'à une minute à partir : elle prépare le programme. Ensuite, elle part tout de suite.

## Les huit commandes

| Commande | Ce qu'elle fait | Ce que tu dois voir |
|---|---|---|
| `./simu aide` | Affiche la liste des commandes et de leurs options | La liste, en français |
| `./simu verifier` | Lance tous les tests automatiques. La première fois, il faut internet (la bibliothèque de tests se télécharge) | Une dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (2639 sur 2639).` |
| `./simu match --graine 42` | Joue un match complet du moteur à agents (quelques secondes) et écrit son journal dans `sorties/matchs/match-42.journal.jsonl` (80 Mo) | Sept lignes, dont `Moteur    : agents, version 2       (par défaut)` et `Empreinte : 6adb.4c65.52ef`, puis une ligne vide et les douze lignes de la « Défense des tirs » (voir « Où sont les défenseurs au moment du tir ? » plus bas), puis une ligne vide et les huit lignes « Fautes, duels et tacles » (étape 2.5b, voir « Fautes, duels et tacles » plus bas ; le moteur factice ne les affiche pas), puis une ligne vide et les deux lignes des tacles sans objet (voir « On ne tacle pas un ballon déjà parti » plus bas), puis une ligne vide, les six lignes « Défenseur qui sort sur le porteur (R115) » et la ligne des retours de ligne en course de R107 (voir « Qui sort sur le porteur » plus bas), puis quatre lignes de compteurs, la ligne « Retouche du va-et-vient » et la ligne « Détail … allers-retours.txt » (voir « Le va-et-vient de celui qui sort »), puis les blocs « Sortir ou tenir » et, depuis le 2026-12-20, « Pressing sur la passe (R126 à R130) » et ses six lignes (a) à (f) (voir « Le pressing sur la passe »), puis les blocs des chantiers suivants ; le dernier, depuis le 2026-12-21, est « Contacts et duels (R170 à R173 ; …) : chantier éteint (par défaut), mêmes mesures. », ses quatre lignes (a) à (d) (la (c) a une ligne de suite) et la ligne « Pour allumer le chantier : … » (voir « Les contacts et les duels ») |
| `./simu match --graine 42 --moteur factice --scenario essai` | Joue le même numéro de graine avec l'ancien moteur factice | Sept lignes, dont `Empreinte : 2bc9.97be.63b1`, comme au socle, puis une ligne vide et `  Aucun tir : rien à mesurer.` (le moteur factice ne tire jamais) |
| `./simu rejouer --graine 42` (ajouter `--avec-fermeture-des-lignes`, `--avec-sortir-ou-tenir`, `--avec-pressing-sur-la-passe`, `--avec-tir-et-gardien`, `--avec-valeur-du-jeu`, `--avec-defense-collective`, `--avec-corrections-du-diagnostic`, `--avec-sortie-gardee`, `--avec-valeur-de-la-possession`, `--avec-contacts-et-duels`, `--avec-jeu-ouvert`, `--avec-lot-12`, `--avec-lot-13`, `--avec-lot-14` et/ou `--avec-lot-14b` si le match a été joué avec) | Rejoue le match, dit s'il est identique au journal déjà enregistré, fabrique la page `sorties/matchs/match-42.html` et l'ouvre dans le navigateur | Six à neuf lignes, puis une page avec un terrain vert et le bandeau gris `Moteur agents, version 1` (avec `--moteur factice --scenario essai` : le bandeau rouge `MOTEUR FACTICE`) |
| `./simu situation immobile --graine 1` | Joue une situation de test avec le moteur à agents, écrit son journal dans `sorties/situations/immobile-1.journal.jsonl`, fabrique la page `sorties/situations/immobile-1.html` et l'ouvre dans le navigateur | Dix lignes, dont `Empreinte : b30e.835c.11d7`, puis une page au bandeau gris `Moteur agents, version 1` (voir plus bas) |
| `./simu banc controle` | Joue 1 000 fois la même passe, sans erreur, dans cinq situations (`s44` à `s48`) où une seule cause de contrôle raté change, et compte les ratés (une vingtaine de secondes ; rien n'est écrit dans `sorties/`). `--graines 200` pour en jouer 200 | Un tableau de cinq lignes, puis `SENS : conforme.`, `CAUSES : conforme.` et `BALLON RATÉ : conforme.` (voir « Le contrôle raté devient un geste » plus bas) |
| `./simu nettoyer` | Vide `sorties/` et rien d'autre (jamais un fichier voisin). Les journaux gardés par `rejouer` en cas de NON (`….journal.ancien.jsonl`) sont effacés aussi : donne-les au CEO avant | `sorties/ vidé : 98.9 Mo libérés (5 fichiers). Tout se refabrique par ./simu rejouer.` |
| `./simu lot --matchs 1000 --moteur factice --scenario essai` | Joue 1 000 matchs du moteur factice sans écrire leurs journaux, les mesure, compare aux seuils du fichier `donnees/factice/seuils-d-essai.md` | Un tableau de six lignes qui finissent toutes par `VERT`, puis `6 verts sur 6.` |
| `./simu lot --matchs 100` | Joue 100 matchs de chacun des 13 scénarios du moteur à agents (1 300 matchs), les mesure, compare aux 20 lignes de `../specs/equilibrage/seuils.md` | Vingt lignes `VERT`, `ROUGE` ou `NON MESURÉ`, `10 paquets sur 10` sur les tests de sens verts, `anomalies techniques 0, attendu 0. CORRECT`, puis `matchs avec un porteur bloqué (possession de plus de 300 pas) 0 sur 1300, attendu 0. CORRECT` (voir plus bas), puis les compteurs de la course au ballon, dont `filet « en retard » : 0 déclenchements`, puis ceux des joueurs au ballon et des passes coupées (voir « Un seul défenseur au ballon » plus bas), puis la « Défense des tirs » (voir plus bas), puis les huit lignes « Fautes, duels et tacles » (voir « Fautes, duels et tacles » plus bas) |
| `./simu lot --matchs 20 --differencie` | Joue 20 matchs d'un scénario de mesure (équipe forte au pressing haut contre équipe faible en bloc bas), sans écrire leurs journaux, et affiche le tableau de bord du chantier 0 (voir « Le lot différencié » plus bas). Ne compare à aucun seuil | Un rapport en neuf sections, puis `Contrôle du code : anomalies techniques 0, attendu 0. CORRECT` |

## Les outils de la fin du moteur (2026-12-23)

Quatre commandes, décidées par le board du 23/12, pour finir le moteur sans viser aucun chiffre. Aucune ne touche une règle : toutes lisent la même liste des seize lots (`src/Commande/Balayage/Interrupteurs.cs`), la configuration **candidate** étant les treize options du lot 15 plus la fermeture des lignes et sortir ou tenir.

| Commande | Ce qu'elle fait | Ce que tu dois voir |
|---|---|---|
| `./simu cas --graines 1-20 --types tir_cadre,penalty,corner,rouge --hasard 5` | Joue les graines dans la configuration candidate (`--sans-lots` pour le jeu éteint, `--lots a,b,c` pour d'autres), range chaque événement du journal dans un type de cas et affiche une liste NUMÉROTÉE ; le tirage au hasard est fixe (`--tirage`). `--liste-des-types` donne les 21 types et leur définition | Pour chaque type : le nombre de cas, un avertissement s'il y en a moins de 5, puis les cas numérotés (graine, minute, équipe, joueur, issue). Les cas d'une graine sont gardés dans `sorties/cas/` : un match déjà joué n'est pas rejoué |
| `./simu rejouer --cas 12` | Rejoue le cas n° 12 de la dernière liste, dans sa configuration, et ouvre la page 5 secondes avant l'événement. Aussi : `--graine 3 --a 34:12` (minute:seconde), `--graine 3 --pas 20400`, `--candidate` ou `--lots lot-12,lot-15` | La page s'ouvre déjà placée ; l'empreinte est celle du match de cette configuration |
| `./simu fiche-d-arret --graines 1-20 --hasard 5` | Range les cas par ligne de la fiche d'arrêt (1 à 7, 9, 10), donne les comptes par équipe et par match, et fait les contrôles : ligne 13 (20 matchs sur 20 vont au bout), ligne 14 (même graine = même match, jeu éteint = `6adb.4c65.52ef`) ; `--tests-de-sens` lance aussi la ligne 12 (lourd). Écrit `sorties/fiche-d-arret/fiche.md` | La fiche, avec OK ou ÉCHEC pour les lignes automatiques. Les lignes 8 et 11 donnent la commande à lancer |
| `./simu balayage --plan seuls --graines 1-20 --nom seuls` puis `./simu synthese --fichier seuls` | Joue les configurations d'un plan (`seuls`, `tous-sauf-un`, `paires`, `bissection`, `possession`, `sans-source`, `candidate`, `lots`), sans journal, et écrit un CSV par match dans `sorties/balayage/` (reprise possible) ; la synthèse range les moyennes par équipe et par match et l'écart à la base | Un tableau, sans seuil ni verdict. Une configuration que le moteur refuse (par exemple la valeur du jeu sans le tir et le gardien) est rangée comme refusée, avec la raison |

**Durée.** Un match prend de l'ordre de 5 à 10 s lots éteints, mais de 2 à 3 minutes avec la configuration candidate : le lot « valeur de la possession » (R164) pèse à lui seul 57 s. Compte donc environ 12 minutes pour 20 graines candidates sur 4 cœurs.

## Ce qu'il faut vérifier avec `match`

1. Lance `./simu match --graine 42` deux fois : les deux premières lignes disent `Moteur    : agents, version 2       (par défaut)` (version 1 jusqu'à la fin de la tâche 2.4) et `Scénario  : base                    (par défaut)`, et la ligne `Empreinte :` doit être **la même, caractère pour caractère**, les deux fois.
2. Cette empreinte doit être `6adb.4c65.52ef`, celle obtenue sous Linux avec R113 (2026-12-15 : un porteur libre devant un bloc fermé, sans partenaire à servir devant, tire de loin, faute de mieux ; voir « Tirer de loin, faute de mieux » plus bas ; à la fin de la tâche 2.4, juste avant : `b5b8.face.35d0`, R112, 2026-12-15 : tant qu'un ballon aérien est disputé, un partenaire couvre le défenseur qui va au duel ; voir « Le jeu de tête » plus bas ; avec la première moitié de la tâche 2.4, juste avant : `8a99.2ff2.31e8`, même jour : sur un ballon aérien disputé, le joueur qui peut le jouer de la tête le premier va à sa rencontre ; il le joue de la tête, seul ou en duel ; devant son but, la tête dégage haut, large et loin ; voir « Le jeu de tête » plus bas ; avec R115, juste avant : `b318.a678.e3f9`, 2026-12-15 : le défenseur qui sort sur le porteur est celui qui peut arriver le premier devant lui, côté but, là où le porteur sera ; voir « Qui sort sur le porteur » plus bas ; avec R106 et R107, juste avant : `5f64.729b.7f25`, 2026-12-15 : quand le défenseur qui sort est dépassé par le porteur, un partenaire placé côté but prend le relais ; un défenseur de la ligne passé par le ballon revient en courant, avec le motif de ce qu'il va faire ; voir « Compenser un partenaire dépassé » plus bas ; au premier code de R107, qui lui donnait le motif `retour` : `b2ff.387f.0f8b` ; avec R114 : `a31f.2919.28da`, 2026-12-15 : un tacle tenté au pas même où le porteur passe, centre, dégage ou tire est sans objet, le ballon est déjà parti ; voir « On ne tacle pas un ballon déjà parti » plus bas ; au tour 3 de la tâche 2.3c : `024b.b2d3.1bc1`, 2026-12-15 : seul le défenseur qui voulait presser se tient à 2 m devant le porteur quand il retarde ; celui qui coupe une ligne de passe la garde ; c'est le match du tour 1 ; voir « Tacler, dribbler, retourner » plus bas ; au tour 2, quand tout défenseur qui retardait se tenait devant le porteur : `bf07.a0e6.7cda` ; au tour 1 de la tâche 2.3c : `024b.b2d3.1bc1`, 2026-12-15 : le défenseur désigné tacle quand il est couvert ou dernier, sinon il retarde ; le porteur dribble ; le défenseur battu revient côté but ; à la correction de la lecture du passeur : `23da.9090.8cd2`, 2026-12-15 : le passeur juge une ligne de passe jusqu'à l'endroit où son partenaire touchera le ballon, et un adversaire collé au receveur ne ferme plus la ligne, il rend la réception plus difficile ; voir « Le passeur lit la ligne jusqu'à la rencontre » plus bas ; à la correction du point de coupe : `2b41.e54a.fa97`, 2026-12-14 : le défenseur qui anticipe ne part plus que s'il peut passer devant le receveur ; voir « Anticiper une passe » plus bas ; à la tâche 2.2i : `1d34.aae5.bcc6`, 2026-12-14 : un défenseur qui lit une passe évidente part vers la ligne avant que la passe soit frappée ; à la retouche du point d'arrêt de l'axe : `b26e.c395.8c36`, 2026-12-14 : près du but, un défenseur garde chaque attaquant autre que le porteur, la couverture vient d'un joueur libre, la ligne descend avec le ballon ; voir « La retouche du 14 » plus bas ; à la tâche « protéger l'axe et le but » : `e872.1582.08ea`, 2026-12-13 : près de son but, l'équipe sans ballon met des joueurs entre le ballon et le but ; voir « Protéger l'axe et le but » plus bas ; à la tâche 2.2h : `5bb6.6063.391a`, 2026-12-13 : le receveur visé par une passe vient au ballon dès la frappe, sans attendre sa réaction ; voir « Le receveur visé n'attend pas » plus bas ; à la tâche 2.2g : `bd6c.7c62.ec9c`, 2026-12-13 : un contrôle facile n'est plus raté qu'une fois sur 200, et le ballon raté file devant le joueur ; voir « Le contrôle raté devient un geste » plus bas ; à la tâche 2.2f : `9efc.c089.77c1`, 2026-12-13 : le passeur juge une ligne de passe au sol au temps, réaction et course de chaque adversaire contre le temps du ballon ; voir « La ligne lue au temps » plus bas ; à la tâche 2.2e : `aff5.c431.55b8`, 2026-12-13 : un joueur part vers un ballon 0,7 s après l'avoir vu partir, au lieu de 0,3 s ; voir « Le temps de réaction » plus bas ; à la tâche 2.2, étape 3 : `af5d.9893.72f2`, 2026-12-12 : un seul défenseur, le premier que le ballon atteint avant le receveur, part couper une passe au sol, et un joueur collé au passeur ne coupe plus que la passe jouée dans ses jambes ; voir « Un seul défenseur au ballon » plus bas ; à la tâche 2.2 « usure » : `de8b.029f.5ec0`, 2026-12-12 : un porteur qui garde le ballon plus de trois secondes trouve peu à peu moins bon d'attendre ; voir « le porteur qui garde le ballon sans fin » plus bas ; à la retouche de la tâche 2.1e : `2de9.f32a.3305`, 2026-12-12 : un joueur qui court vers un ballon au sol rejoue sa course avec sa vitesse du moment, et choisit d'attendre le ballon en freinant ou de l'attaquer ; voir « Attendre ou attaquer un ballon au sol » plus bas ; à la première version de 2.1e : `f325.cc4c.2559` ; à la tâche 2.2b : `7964.a4e2.508c`, 2026-12-11 : la ligne défensive s'aligne sur son meneur, les joueurs sans ballon marquent l'adversaire proche, un partenaire couvre la place du défenseur qui sort ; à la tâche 2.2a2, où un défenseur s'est mis à sortir sur le porteur : `5b0f.ac0e.8649` ; avant, à la tâche 2.1d : `2244.d78b.932c`, à la tâche 2.1c : `f4b9.67c8.2e5c`, et à la tâche 2.1b : `0af8.d87c.2597`). **Elle reste à retrouver sur ton Mac.** Si elle diffère : copie les deux et donne-les au CEO.
3. Lance `./simu match --graine 43` : l'empreinte doit être **différente** (`9843.38ba.bd52` ; `6d5c.c2f3.2226` avant R113, `4239.ef61.65e2` avant R112, `243a.f965.b0f1` avant la tâche 2.4).
4. Lance `./simu match --graine 42 --moteur factice --scenario essai` : `Empreinte : 2bc9.97be.63b1`, comme au socle.

Les quatre empreintes de référence du moteur à agents (fichier `tests/references/empreintes-agents.json`, que `./simu verifier` recalcule) :

| Commande | Empreinte | Pas simulés | Événements |
|---|---|---|---|
| `./simu match --graine 1` | `87bd.115b.0fcb` | 43348 | 5478 |
| `./simu match --graine 42` | `6adb.4c65.52ef` | 41890 | 5397 |
| `./simu match --graine 43` | `9843.38ba.bd52` | 42822 | 5416 |
| `./simu match --graine 2026` | `6067.dd09.7ec1` | 42374 | 5463 |

(Ce sont celles de R113, le tir de loin faute de mieux, le 2026-12-15. Avec R112, fin de la tâche 2.4, juste avant : `d67b.ec00.4a0a`, `b5b8.face.35d0`, `6d5c.c2f3.2226`, `609a.18a7.bd8a` (42130, 42068, 40710 et 42027 pas). Avec R115, avant la tâche 2.4 : `a00e.4f70.de3c`, `b318.a678.e3f9`, `243a.f965.b0f1`, `9e48.17a1.bde0` (41414, 42837, 43061 et 43288 pas). Avec R106 et R107, tour 2 : `378c.c486.2da6`, `5f64.729b.7f25`, `4688.cbd5.6546`, `17e3.28a7.5430` (42884, 42498, 44765 et 42840 pas). Au premier code de R107, avec le motif `retour` : `da05.72de.37f8`, `b2ff.387f.0f8b`, `47bd.1f2a.e833`, `e6ba.571a.f5eb`. Avec R114, juste avant : `9099.886d.dda3`, `a31f.2919.28da`, `8cae.0b7b.c18f`, `ab38.6b3d.95f5`. Avant R114, celles du tour 1 de la tâche 2.3c, retrouvées au tour 3 : `b35d.7914.12d3`, `024b.b2d3.1bc1`, `ebe6.43fe.97e9`, `018c.fb1e.101f`. Au tour 2 : `7737.5a14.7e90`, `bf07.a0e6.7cda`, `4245.3784.6294`, `b642.98bc.f79d`. Avant la tâche 2.3c : `46d6.df60.8a55`, `23da.9090.8cd2`, `a4dc.b386.f223`, `993c.c648.70b8`.)

Un pas dure un dixième de seconde : le match de la graine 42 dure 70 minutes de terrain depuis R113 (2026-12-15), avec 31 buts (69 minutes et 36 buts depuis le jeu de tête, tâche 2.4 ; 71 minutes et 39 buts avec R115 ; 71 minutes et 35 buts avec R106 et R107, tour 2 ; 73 minutes et 39 buts au premier code de R107 ; 73 minutes et 46 buts avec R114 ; 76 minutes et 52 buts au tour 3 de la tâche 2.3c, le même match qu'au tour 1 ; 75 minutes et 52 buts au tour 2 de la tâche 2.3c ; 76 minutes et 52 buts au tour 1 ; 78 minutes et 64 buts à la correction de la lecture du passeur ; 72 minutes et 42 buts à la correction du point de coupe ; 68 minutes et 26 buts à la tâche 2.2i ; 73 minutes et 48 buts à la retouche de l'axe du 14 ; 67 minutes et 25 buts à la tâche 2.2g ; 68 minutes et 25 buts à la tâche 2.2f ; 73 minutes et 37 buts à la tâche 2.2e ; 71 minutes et 31 buts à la tâche 2.2, étape 3 ; 74 minutes et 38 buts à la tâche 2.2 « usure » ; 71 minutes et 29 buts à la retouche de la tâche 2.1e ; 74 minutes et 40 buts à la première version de 2.1e ; 73 avant la mission « ballon naturel » du 2026-12-11 : les ballons morts durent plus longtemps, voir plus bas ; 77 après la tâche 2.1b ; 75 après la tâche 2.1c, avec 42 buts au lieu de 55, donc moins d'attentes avant un coup d'envoi ; 80 à la tâche 2.1d : c'est encore un autre match, avec 65 buts ; 70 à la tâche 2.2a2, avec 23 buts ; 68 à la tâche 2.2b, avec 15 buts), dont 56 de ballon en jeu (28 par période, valeur `match.jeu_effectif_par_periode` de `donnees/reglages/agents.json`). Une période ne s'arrête pas à une heure fixe : elle s'arrête quand le ballon a été en jeu 28 minutes.

### Le premier match complet (tâche 1.4c2) : quoi regarder

```
Commande pour rejouer le match de la graine 42 : ./simu rejouer --graine 42
Minute à regarder : le tout début (pas 0), puis la mi-temps : tire la barre jusqu'au pas 20490 (34 min 9 s depuis R113 ; 20363 depuis le jeu de tête, tâche 2.4 ; 21375 avec R115 ; 20634 avec R106 et R107, tour 2 ; 21683 au premier code de R107 ; 21110 avec R114 ; 23400 à la tâche 2.2h ; 22040 à la tâche 2.2 « usure », 21042 aux tâches 2.2a2 et 2.2b, 24861 avant).
Ce qu'on doit voir : au pas 0, chaque pastille est dans son camp et immobile, les ronds bleus à gauche,
  le rond 7 au centre avec le ballon ; les ronds attaquent vers la droite. Au pas 20490, tout le monde est
  de nouveau posé, côtés échangés : les carrés jaunes à gauche, le carré 7 au centre ; les ronds attaquent
  maintenant vers la gauche.
```

Dans la liste des événements, les premières lignes du match sont, au pas 0 : `debut_de_periode` (période 1), `possession` (Équipe A, remise), `phase` (Équipe A, `phase_arretee`), `remise_en_jeu` (Équipe A n° 7, `coup_d_envoi`) ; puis au pas 1 `phase` (`attaque_placee`) et la première `passe`, du 7 vers le 11. Au pas 20489 (depuis R113 ; 20362 depuis le jeu de tête ; 21374 avec R115) : `ballon_mort` (`fin_de_periode`) et `fin_de_periode` (période 1). Au pas 20490, les quatre mêmes lignes pour l'Équipe B (coup d'envoi par le n° 7). La dernière ligne du match est `fin_de_periode` (période 2), au pas 41890. Depuis la tâche 2.2b, dès le pas 1, la ligne jaune s'aligne (`Motif : alignement`) et le carré 6 marque un bleu (`Motif : marquage`) ; au pas 7 (`00:00`), le carré 10 sort sur le porteur (`Motif : cadrage`) et le carré 7 couvre sa place (`Motif : couverture`) (relevé depuis R115 ; la phrase d'avant parlait du carré 2 au pas 16, qui n'était plus juste).

Ce que la page ne montre pas encore bien : les calques (zones, ligne défensive) restent du côté de la première période après la mi-temps, et la liste ne dit pas le destinataire d'une passe. Ces deux retouches de la page viennent juste après cette tâche.

Si un match ne finissait jamais (un ballon mort que personne ne remettrait en jeu), le moteur s'arrêterait de lui-même avec un message qui commence par `Le moteur agents s'arrête : la période … dure depuis plus de 216000 pas` : copie-le et donne-le au CEO. Cela ne doit pas arriver.

## Ce qu'il faut vérifier avec `rejouer`

`rejouer` refait le match à partir de sa graine, écrit son journal, puis fabrique une page à partir de ce fichier. La page ne calcule rien : elle montre ce qui est écrit dans le journal.

**Dans le Terminal.** La quatrième ligne dit l'un de ces trois cas :

1. `Aucun journal enregistré pour cette graine : rien à comparer.` C'est normal la première fois, pour un match d'un lot, ou après avoir vidé `sorties/`. La commande ne dit alors ni OUI ni NON.
2. `Identique au journal enregistré : OUI` C'est ce que tu dois voir en relançant la même commande : le match rejoué est le même, ligne pour ligne. La ligne `Empreinte :` est celle de `./simu match --graine 42`.
3. `… ce n'est pas le même match, rien à comparer.` Le journal enregistré venait d'un autre moteur ou d'autres réglages (par exemple si tu viens de jouer la même graine avec `--moteur factice --scenario essai`, ou si tu as changé une valeur de réglage entre-temps). La ligne suivante dit ce qui diffère. Ce n'est pas une panne.

Si tu vois `Identique au journal enregistré : NON` : c'est une panne. Le même moteur, les mêmes réglages et la même graine doivent donner le même match. Copie tout ce que la commande affiche et donne-le au CEO. L'ancien journal est gardé à côté, sous le nom `match-42.journal.ancien.jsonl`.

**Dans le navigateur.** La page s'ouvre toute seule sur le Mac. Tu dois voir :

1. En haut, un bandeau gris : `Moteur agents, version 2`. Avec `./simu rejouer --graine 42 --moteur factice --scenario essai`, c'est un bandeau rouge : `MOTEUR FACTICE : ce n'est pas encore du football`. Il reste en haut quand tu fais défiler la page.
2. Un terrain vert avec ses lignes blanches, onze ronds bleus et onze carrés jaunes numérotés de 1 à 11, et un petit rond blanc : le ballon.
3. Les boutons `Lecture`, `Pause`, `Retour au début`, et les vitesses de `×1` à `×64`. Clique sur `Lecture` : l'horloge avance, les pastilles et le ballon bougent. À `×64`, le match passe en un peu plus d'une minute.
4. Sous les boutons, une barre : tire-la pour aller n'importe où dans le match.
5. À droite, la liste des événements. Clique sur une ligne : le match saute à ce moment, la ligne passe en jaune, et un cercle rouge montre l'endroit sur le terrain.
6. En bas, le panneau `En-tête du journal` : le moteur, la graine, le terrain, les équipes, tels qu'ils sont écrits dans le fichier.

Si la page affiche un cadre jaune qui commence par `La page a rencontré une erreur :`, copie ce message et donne-le au CEO.

Si la page ne s'ouvre pas toute seule, la commande donne le chemin du fichier : double-clique dessus dans le Finder. L'option `--sans-ouvrir` fabrique la page sans ouvrir le navigateur. La page est un seul fichier, qui marche sans internet.

## Ce qu'il faut vérifier avec `situation`

Une situation de test est un petit morceau de match écrit dans un fichier de `donnees/situations/` : qui est sur le terrain, où, ce qu'on impose. Cent trente-six sont écrites : `immobile` (tâche 1.1), puis `s01`, `s01-vitesse-90`, `s01-cible-dehors`, `s02` et `s03` (tâche 1.2a, plus bas), puis les quinze du placement, de `s04` à `s10` et `s36` (tâche 1.3, plus bas), puis les six du ballon joué, `s03-b`, `s22`, `s23`, `s24`, `s25-passe` et `s26` (tâche 1.4a, plus bas), puis les neuf du tir et du gardien, `s16`, `s17`, `s25`, `s27`, `s28`, `s42`, `s42-arret`, `s42-non-cadre` et `s42-pression` (tâche 1.4b, plus bas), puis celles de la décision du porteur (tâche 1.4c1, plus bas), puis les quatre du défenseur désigné, `s29`, `s29-loin`, `s30-pressing-1` et `s30-coupe` (tâche 2.2a2, plus bas), puis les trois de la ligne, du marquage et de la couverture, `s37-serrage-1`, `s37-serrage-5` et `s38` (tâche 2.2b, plus bas), puis les cinq du banc du contrôle, `s44` à `s48` (tâche 2.2g, plus bas), et celles des tâches suivantes, décrites plus bas, jusqu'aux douze de la tâche 2.3c (« Tacler, dribbler, retourner ») aux neuf de R114 (`s61` et ses variantes, « On ne tacle pas un ballon déjà parti ») aux sept de R106 et R107 (`s57`, `s62` et leurs variantes, « Compenser un partenaire dépassé ») et aux huit du jeu de tête (`s35`, `s58` et leurs variantes, « Le jeu de tête » ; 136 fichiers en tout le 2026-12-15). Le nom se tape en minuscules ou en majuscules : `S01` et `s01` désignent le même fichier, `donnees/situations/s01.json`.

### `immobile` : rien ne bouge

Les vingt-deux joueurs sont posés et **figés** (ils ne décident rien), le ballon arrêté au centre, pendant 50 pas (5 secondes).

**Dans le Terminal**, `./simu situation immobile --graine 1` affiche :

```
Moteur    : agents, version 2       (écrit dans la situation)
Situation : immobile                (donnees/situations/immobile.json)
Ce qu'elle montre : Tâche 1.1 (situation du plan technique, pas de la spécification). Les 22 joueurs sont posés et figés : …
Graine    : 1
Équipes   : Équipe A (ronds) contre Équipe B (carrés)
Situation jouée : 50 pas simulés, 2 événements.
Empreinte : b30e.835c.11d7
Journal écrit dans : sorties/situations/immobile-1.journal.jsonl
Page écrite dans : sorties/situations/immobile-1.html
Ouverture dans le navigateur…
```

Lance-la deux fois : la ligne `Empreinte :` doit être la même, caractère pour caractère.

**Dans le navigateur** :

1. En haut, un bandeau **gris** : `Moteur agents, version 2` (et non le bandeau rouge du moteur factice).
2. Onze ronds bleus dans la moitié gauche, onze carrés jaunes dans la moitié droite, le ballon blanc au centre.
3. Clique sur `Lecture` : l'horloge va de `00:00` à `00:05` (`pas 50 sur 50`) et **rien ne bouge**. La liste des événements n'a que les deux lignes de la fin de situation, au dernier pas : `ballon_mort` (issue `fin_de_periode`) et `fin_de_periode` (voir « La fin d'une situation », juste dessous).
4. Dans le panneau `En-tête du journal` : `gardien` vaut 1 dans chaque équipe ; `gardien_provisoire` vaut `true` ; `reglages_moteur_non_lus` est vide depuis la tâche 2.4 du 2026-12-15 (le jeu de tête lit les neuf `duel_aerien.…`, les dernières non lues des 216 valeurs d'`agents.json` ; depuis le 2026-12-16, 218 valeurs : les deux `ombre.…` du lot 1 du cycle 2.6 sont lues même lot éteint, la liste reste vide ; puis 225 : les sept `sortie.…`, `approche.…` et `ligne.intervalle_max` du lot 2, lues de même ; puis 228 le 2026-12-20 : les deux `declenchement.…` et `designation.marge_maintien` du chantier 1 (pressing sur la passe), lues de même ; puis 257 le 2026-12-21 : les quinze `tir.…` et les quatorze `gardien.…` du chantier 2 (le tir et le gardien), lues de même ; puis 260 le même jour : `menace.max`, `menace.points_de_tir` et `course.distance_arret` du chantier 3 (la valeur du jeu du porteur), lues de même ; puis 262 le même jour : `ligne.ecart_recul` et `corps.rayon` du chantier 4 (la défense collective), lues de même ; il en listait 8 depuis la tâche 2.3c, et 32 des 212 depuis la tâche 2.2i du 2026-12-14 : 199 valeurs depuis la tâche 2.2g, plus les neuf `axe.…` du 13, `axe.part_prise` du 14 et les trois `lecture.…` de la tâche 2.2i, toutes lues par la décision des joueurs ; la physique en lit 71 : les sept `deplacement.…`, neuf `ballon.…`, depuis le 2026-12-11 les deux `hors_terrain.…` et `engagement.rayon_rond`, depuis la tâche 1.4a celles des passes, du contrôle, de la course au ballon, des remises et du jeu effectif, et depuis la tâche 1.4b sept `tir.…` et quatre `gardien_provisoire.…`, depuis la tâche 2.1b `gardien_provisoire.vitesse` et `gardien_provisoire.acceleration` ; le placement en lit quinze depuis la tâche 1.3 : `phase.…`, `ligne.tolerance`, `bloc.…`, `progression.part_largeur`, `placement.…`, `passe.couloir_ouvert` ; la décision du porteur en lit soixante de plus depuis la tâche 1.4c1 : `decision.…`, `vision.…`, `valeur.…`, celles des passes, du tir, du centre, de la conduite, du dégagement et de la relance du gardien, et deux de plus depuis le 2026-12-12 : `temporisation.usure` et `temporisation.delai_usure` ; le défenseur désigné en lit treize de plus depuis la tâche 2.2a2 : les `defense.…` sauf `defense.part_couverture` ; le marquage et la couverture en lisent quatre de plus depuis la tâche 2.2b : `marquage.rayon`, `marquage.distance`, `marquage.part_base` et `defense.part_couverture`) ; `reglages_tactiques_non_lus` liste les réglages de la tactique `base-442` que le moteur ne lit pas encore (`consignes.bloc.hauteur` n'y est plus : le placement la lit ; `consignes.relance.type`, `consignes.dernier_tiers.tirs_de_loin` et les curseurs `risque_passe`, `longueur_passe`, `tir`, `centre`, `conduite` non plus : le porteur les lit ; `roles.defense.effort_pressing` non plus depuis la tâche 2.2a2, ni `roles.defense.serrage_marquage` depuis la tâche 2.2b) ; `zones` donne les limites des vingt zones ; chaque équipe a `ligne_defensive` (2, 3, 4, 5), `meneur_ligne` (2) et `ligne_du_milieu` (6, 7, 8, 9) ; `situation` nomme `immobile`. L'empreinte ne porte pas sur l'en-tête : la changer n'a pas changé celle d'`immobile`. Elle a changé une fois, le 2026-12-10, avec la fin de situation (ci-dessous).

### La fin d'une situation (reprise du 2026-12-10)

Au dernier pas de sa durée, une situation **se ferme comme une période de match** (spécification, « Conventions communes »). La liste des événements de chaque page finit donc par :

- deux lignes au dernier pas, écrites `ballon_mort → fin_de_periode` puis `fin_de_periode → periode_1` ; sous le terrain, à la toute dernière image, `Ballon : état mort` ;
- seulement `fin_de_periode` si le ballon était déjà mort (`s42` et `s42-non-cadre`, où le but ou la sortie arrivent deux secondes avant la fin) ou s'il n'y a pas de ballon (`s01` et ses deux variantes) ;
- avant ces deux lignes, une passe ou un tir encore en route reçoit l'issue `sans_suite` et une conduite en cours écrit sa ligne `conduite` (on le voit depuis la tâche 1.4c1 : `s41` finit par `passe · … → sans_suite`, `s20` par une ligne `conduite` écrite au dernier pas ; il y a cinquante-cinq situations).

C'est pour cela que les empreintes des vingt-sept situations ont toutes changé, une seule fois, ce jour-là. Rien d'autre n'a changé : jusqu'à l'avant-dernière image, chaque journal est resté le même, ligne pour ligne. Les empreintes du moteur factice (`./simu match`, `./simu lot`) n'ont pas bougé.

### `s01`, `s02`, `s03` : la physique minimale (tâche 1.2a)

Lance chacune deux fois : la ligne `Empreinte :` doit être la même les deux fois, et celle du tableau. Chaque commande affiche aussi `Situation jouée : … pas simulés, 1 événements.` pour `s01` et ses deux variantes (pas de ballon : la seule ligne `fin_de_periode`), `2 événements.` pour `s02` et `s03` (`ballon_mort` puis `fin_de_periode`, au dernier pas).

| Commande | Empreinte | Ce que tu dois voir dans la page, après `Lecture` |
|---|---|---|
| `./simu situation S01 --graine 1` | `9f24.376f.ae93` | Petit terrain de 40 m sur 30. Un seul rond bleu, le 7, part de la gauche, démarre vivement, atteint 7 m/s au bout de 1,8 s, freine franchement et s'arrête net, sans dépasser, à 5 m de la ligne de droite, 15 m à droite du centre (au pas 55, `00:05`). Horloge de `00:00` à `00:08` |
| `./simu situation S02 --graine 1` | `1d22.445b.1471` | Terrain de 60 m sur 30, aucun joueur. Le ballon blanc part de la gauche à 12 m/s et roule tout droit : **il freine fort d'abord, de plus en plus doucement ensuite**, et s'arrête au bout de 9 secondes, 35,59 m plus loin (48 m avant le 2026-12-11). Il ne bouge plus de `00:09` à `00:12`. Terminal : `120 pas simulés, 2 événements.` |
| `./simu situation S03 --graine 1` | `21de.5fd3.ac45` | Grand terrain, deux ronds bleus immobiles (7 et 8). Le ballon part du 7 en l'air : sous le terrain, `Ballon : hauteur` monte jusqu'à `4,91 m` au-dessus du 8 (à `00:01`), retombe à `0,00 m` à `00:02`, rebondit deux fois, de moins en moins haut (`1,23 m`, puis `0,29 m`), puis roule doucement et s'arrête à `00:08`, à 48,36 m de son départ (45,2 m avant le 2026-12-11 : un ballon lent freine moins qu'avant). Terminal : `120 pas simulés, 2 événements.` |
| `./simu situation s01-vitesse-90 --graine 1` | `179a.f6da.2db1` | Comme S01, avec un joueur plus rapide : il arrive plus tôt (pas 51) |
| `./simu situation s01-cible-dehors --graine 1` | `6d3c.c992.8086` | Comme S01, mais la cible est derrière la ligne de droite : le rond s'arrête sur la ligne, il ne sort pas |

Ce qu'il faut savoir, parce que la page le montre :

- **S01 : la course suit la règle récrite le 2026-12-10 à la demande de Raphaël.** Démarrage plus vif, fin d'accélération plus douce, freinage plus fort, arrêt net sous 1,2 m/s. Le joueur ne dépasse jamais sa cible et n'en repart pas. Les valeurs attendues sortent du programme `specs/moteur-de-match/calculs/course.py` (à lancer depuis la racine du projet : `python3 specs/moteur-de-match/calculs/course.py`, qui doit finir par « RÉSULTAT : aucun écart »).
- **S01 : pas de ballon.** La situation n'a pas de ballon ; le journal l'écrit `absent`, et la page ne le dessine pas (sous le terrain : `Ballon : état absent, porteur : aucun.`).
- **S03 : le ballon est posé déjà parti.** Cette situation date d'avant le geste de la passe : son fichier donne au ballon la vitesse que la spécification calcule pour cette passe. `s03-b` (plus bas) joue la même passe par le vrai geste. Le second rebond monte à 0,31 m entre deux pas ; la page, qui montre un pas sur un, affiche 0,29 m.
- Dans le panneau `En-tête du journal`, `situation` nomme `s01`, `s02` ou `s03`.

### `s04` à `s10`, `s36` : les joueurs se placent (tâche 1.3)

Ici les joueurs **décident eux-mêmes où aller** : chacun lit la tactique de son équipe (ses quarante « photos »), la place du ballon et l'équipe qui l'a, et marche ou court vers sa position. Changer un réglage dans la tactique change ce qu'on voit. Quand une ligne compare deux réglages, il y a deux situations : joue les deux avec la même graine et compare.

Lance chacune deux fois : même `Empreinte :` les deux fois, celle du tableau. Chaque commande affiche `Situation jouée : … pas simulés, 3 événements.` (la ligne `phase` au premier pas, puis `ballon_mort` et `fin_de_periode` au dernier).

| Commande | Empreinte | Ce que tu dois voir dans la page |
|---|---|---|
| `./simu situation S36 --graine 1` | `3dbb.9be5.cce1` | Onze ronds bleus en 4-4-2, un carré jaune (le porteur adverse) au centre. Sous le terrain : `Ligne défensive Équipe A : n° 2, 3, 4, 5 ; meneur : n° 2.` Coche `Ligne défensive` : un trait orange relie les quatre défenseurs, double anneau autour du 2 ; **depuis la tâche 2.2b, le trait est droit** : les quatre sont à la même hauteur, `x = -19,63` (u = 32,875). Désigne le 3 : `Motif : alignement` (le 4 aussi) ; le 2, meneur, et le 5, déjà à sa hauteur : `Motif : placement`. Coche `Zones` : vingt cases jaunes. Rien ne bouge : chacun est déjà à sa place |
| `./simu situation S04 --graine 1` | `b529.8cec.06e8` | Clique sur `Lecture` (vitesse ×4). Le ballon blanc reste 5 s, glisse vers la droite pendant 10 s, attend, puis glisse vers le haut de l'écran : **tout le bloc bleu glisse avec lui**, en ligne droite. Le 7 (contour bleu clair) passe de `(-15,50 ; -7,00)` à `(0,25 ; -7,00)` à `00:20`, puis à `(0,25 ; -13,80)` à `00:35`. Depuis la tâche 2.2b, les quatre défenseurs restent alignés (`Motif : alignement` pour les centraux 3 et 4) |
| `./simu situation s05-hauteur-1 --graine 1` puis `s05-hauteur-5` | `9694.1f06.6302` puis `9e01.8e08.70ba` | Le même bloc, **20 m plus haut** (plus à droite) dans la seconde page. Le 3 désigné : `(-29,63 ; -6,00)` puis `(-9,63 ; -6,00)` (3 m plus haut qu'avant la tâche 2.2b : aligné sur le meneur) |
| `./simu situation s05-ligne-1 --graine 1` puis `s05-ligne-5` | `4ac1.d538.08f3` puis `7d46.3645.8fd9` | Seuls les quatre défenseurs changent de place, de **12 m** ; les milieux et les attaquants sont aux mêmes endroits. Le 3 : `(-25,63 ; -6,00)` puis `(-13,63 ; -6,00)` |
| `./simu situation s06-compacite-1 --graine 1` puis `s06-compacite-5` | `55f8.291b.c009` puis `c676.d404.f997` | Bloc étiré (32,5 m entre la ligne défensive et les attaquants) puis resserré (17,5 m). Avant la tâche 2.2b, les centraux n'étaient pas alignés : 36,4 m et 19,6 m |
| `./simu situation s07-largeur-1 --graine 1` puis `s07-largeur-5` | `b5ab.2eb1.e60a` puis `8748.7bd0.16e8` | L'équipe bleue a le ballon (le 7, au centre). Les arrières latéraux 2 et 5 sont à 44,8 m l'un de l'autre, puis à 67,2 m (presque sur les lignes de touche) |
| `./simu situation S08 --graine 1` | `4974.57fc.05a4` | Quatre carrés jaunes alignés montent vers la gauche pendant 10 s. Quand ils arrivent à la hauteur des attaquants bleus 10 et 11, ceux-ci **reculent avant qu'elle les atteigne** et finissent un mètre devant la ligne jaune : le 10 en `(6,50 ; -8,00)` |
| `./simu situation s09-rayon-1 --graine 1` puis `s09-rayon-5` | `3a04.9c00.4e18` puis `f7dc.649d.482c` | Trois joueurs : le 7 bleu a le ballon, un carré jaune est entre lui et le 10 bleu. Première page : le 10 ne bouge pas. Seconde : le 10 **s'écarte de 8 m vers le haut de l'écran** (sa droite, puisqu'il attaque vers la droite) et s'arrête en `(12,50 ; -8,00)`, `Motif : demarquage` |
| `./simu situation s10-rigueur-1 --graine 1` puis `s10-rigueur-5` | `874d.6bef.431f` puis `b070.8a46.8d99` | Le 6 bleu, parti à 12 m de sa place, y revient : `(-12,50 ; 0,00)`, en trottinant (arrivé à `pas 47`), puis en sprintant (arrivé à `pas 30`). Il ne dépasse pas, il ne repart pas |

Ce qu'il faut savoir :

- **Les positions affichées** sont celles du journal : `x` compté depuis le centre du terrain (négatif à gauche), `y` positif vers le bas de l'écran. La spécification compte `u` depuis la ligne de but de gauche : `u = x + 52,5`.
- **Les variantes sont des tactiques différentes**, écrites en entier dans `donnees/tactiques/` : `base-442-hauteur-1.json` est `base-442.json` avec `bloc.hauteur` à 1, et ainsi de suite. Depuis la tâche 2.2a2, `s05-…` et `s06-…` jouent `base-442-hauteur-1-pressing-1.json` et ses cinq sœurs : les mêmes, avec le curseur `effort_pressing` au cran 1 pour les dix joueurs de champ (spécification, mise en place de S05) : un bleu ne sort sur le porteur jaune que s'il en est à 4 m ou moins, et aucun ne l'est. Sans cela, un attaquant bleu sortirait sur lui et la photo du bloc serait faussée. Les empreintes n'avaient pas changé à la tâche 2.2a2 ; elles ont changé à la tâche 2.2b, avec l'alignement de la ligne. Pour essayer un autre cran, change le chiffre dans ce fichier et relance : l'empreinte change.
- **S36** : depuis la tâche 2.2b, les quatre défenseurs sont alignés sur leur meneur (R77) : les deux centraux, 3 m plus bas que les latéraux dans la tactique, remontent à leur hauteur. Ils y sont posés dès le départ : rien ne bouge.
- **S08** : les attaquants ne reculent que lorsque la ligne adverse les atteint ; ils sont alors derrière elle de 30 cm au plus pendant sept dixièmes de seconde (écart à la spécification, signalé).
- **Le gardien bleu se place devant son but** (depuis la tâche 1.4c1) : écrit à 5 m de sa ligne, il recule en une seconde à 2 m du centre de son but, face au ballon, puis le suit. C'est pour cela que les empreintes de `s04` à `s08` et de `S36` ont changé une fois, le 2026-12-11 ; celles de `s09` et `s10`, sans gardien, n'ont pas changé.
- **La phase** s'affiche sous le terrain à partir du premier pas : `Phase : Équipe B en attaque placée, Équipe A en bloc défensif.`
- **Dans ces situations, le porteur est figé** : il garde le ballon sans rien tenter, pour qu'on ne regarde que le placement. Le porteur qui choisit son geste se voit dans `s11` à `s21`, `s40` et `s41` (plus bas).
- **La marge du hors-jeu (réglage validé le 2026-12-10)** : dans `s08`, les deux attaquants bleus commencent à reculer avant que la ligne jaune ne les atteigne, et finissent 1 m devant elle (en 59,0) au lieu de 0,5 m (59,5). Avant, ils se laissaient dépasser de 30 cm pendant sept dixièmes de seconde ; plus jamais maintenant. La valeur est `placement.marge_hors_jeu` dans `donnees/reglages/agents.json` (1,0 ; avant : 0,5).

### `s03-b`, `s22` à `s26` : le ballon joué (tâche 1.4a)

Ici un joueur fait **une passe écrite dans le fichier de la situation** (celle-là, il ne la choisit pas ; depuis la tâche 1.4c1, le joueur qui obtient ensuite le ballon choisit lui-même la suite), et tout le reste vient des règles : le ballon part avec la vitesse de la règle, les joueurs qui décident courent vers lui, tentent un contrôle quand il passe à un mètre d'eux, le ballon sort, l'arbitre signale un hors-jeu, un joueur vient remettre le ballon en jeu.

Lance chacune deux fois : même `Empreinte :` les deux fois, celle du tableau. Dans la page, la liste `Événements` à droite est la preuve : clique sur une ligne pour aller à ce moment.

| Commande | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation s03-b --graine 1` | `1dd1.7426.5248` (`f5e3.1fd1.3685` avant la tâche 2.2h, `a563.4b43.4bea` avant la tâche 2.2g, `7861.37bd.ff70` avant la tâche 2.2e) | Trois ronds bleus alignés. Le 7 lance le ballon en l'air vers le 10. `Ballon : hauteur` monte à `4,91 m` au-dessus du 8, qui ne fait rien (trop haut pour lui). À `00:02` le 10 le contrôle juste avant qu'il touche le sol : lignes `controle · Équipe A n° 10 → reussi` et `passe · Équipe A n° 7 → recue` ; puis le 10 attend deux dixièmes de seconde et part balle au pied vers le but (ligne `conduite`, écrite à la fin). Terminal : `80 pas simulés, 7 événements.` |
| `./simu situation S22 --graine 1` | `d37d.c7fe.fd9b` (`c3e9.0c67.ed17` avant la tâche 2.3c, `b0cd.3a73.0dc7` avant la tâche 2.2h, `7285.c5c9.543b` avant la tâche 2.2g, `4888.b2af.5ab8` avant la tâche 2.2e) | **Depuis la tâche 2.2e** (réaction de 0,7 s) : le 7 bleu passe au sol vers le 10 bleu, 20 m plus loin ; le carré jaune 6, placé à 2 m de la trajectoire, réagit en 0,62 s (anticipation 90) et n'a plus le temps de couper la passe : le 10 bleu la contrôle au pas 13 (au pas 15 avant la tâche 2.2h : visé, il vient maintenant au ballon dès la frappe, `Motif : reception` au pas 2) (`controle · Équipe A n° 10 → reussi`, `passe · Équipe A n° 7 → recue`), puis part balle au pied. **Depuis la tâche 2.3c**, le carré jaune 6 le rattrape et le tacle au pas 18 : `duel · … ballon_gagne` (déclencheur `tacle`) ; au pas 35, le carré 6 tente de dribbler le 10 bleu, qui reprend le ballon (`duel`, déclencheur `dribble`). Terminal (graine 1) : `40 pas simulés, 14 événements.` (6 avant la tâche 2.3c) Avant la tâche 2.2e : Le 7 bleu passe au sol vers le 10 bleu, 20 m plus loin. Le carré jaune 6, placé à 2 m de la trajectoire, s'avance et coupe la passe à 11 m du départ (`Motif : interception`). **Depuis la tâche 2.1e**, il a de l'avance : il **ralentit et se pose** au bord de la trajectoire au lieu d'y arriver lancé (`00:00` à `00:01`). Avec la graine 1 il rate son contrôle (`controle · Équipe B n° 6 → rate`, `passe · … → contree`), le ballon s'arrête à 2 m, il va le chercher et le prend à `00:01` (`possession · Équipe B n° 6 → ballon_libre`). Avec `--graine 3`, il réussit du premier coup : `passe · … → interceptee` et `possession · … → interception`. Ensuite il part balle au pied (ligne `conduite`) ; **depuis la tâche 2.2a2**, le rond bleu 10 sort sur lui à `00:02` (`Motif : cadrage`) et recule devant lui. Terminal (graine 1) : `40 pas simulés, 9 événements.` |
| `./simu situation S23 --graine 1` | `d8de.6a3f.bcdf` (`683d.b46b.90bb` avant la tâche 2.2h, `a641.52c1.6acc` avant la tâche 2.2g, `5a6f.1625.9747` avant la tâche 2.2f, `5bfd.47d2.6b16` avant la tâche 2.2e) | **Depuis la tâche 2.2g, le raté est imposé par la situation** (`"tirages_du_premier_controle": [0.99, 1]` dans `donnees/situations/s23.json` : sans cela il n'arriverait plus qu'une fois sur trente). Passe très forte (partie à 25 m/s) vers le 10 bleu, un carré jaune immobile à 1 m de lui. Au pas 4 le 10 rate son contrôle (`controle · Équipe A n° 10 → rate` ; dans le journal : `"vitesse":21.45`, `"pression":0.6764`, `"chance_rate":0.0337`, `"cause":"vitesse"` ; avant la tâche 2.2h : 21.33, 0.7500, 0.0354 : le 10, visé, fait maintenant 29 cm vers le ballon avant le contact et s'éloigne d'autant du carré jaune). Le ballon **ne s'arrête plus à 2 m de côté** : il file devant le 10, sur sa gauche, à 6,4 m/s. Le 10 repart après sa réaction, le rattrape et le contrôle au pas 29 (32 avant la tâche 2.2h), 9 m plus loin, puis avance balle au pied (ligne `conduite`). Toute graine donne la même empreinte. Terminal : `40 pas simulés, 7 événements.` Avant la tâche 2.2g : le ballon s'arrêtait à 2 m et le 10 le reprenait au pas 16. |
| `./simu situation S24 --graine 1` | `55a1.73c0.2703` (`df21.82fa.404b` avant R115 ; `6569.e728.ac84` avant la tâche 2.3c : mêmes événements, un tirage de la décision du porteur décalé par l'option dribble ; `8b40.bbb3.8257` avant la tâche 2.2h, `cbf3.3e19.f805` avant la tâche 2.2g, `52aa.eebf.9830` avant la tâche 2.2e) (`a31c.8a19.e3a0` avant la tâche 2.2, étape 3) ; avec la retouche du va-et-vient de R115 allumée (tour 2, éteinte par défaut depuis le 2026-12-15 : voir « Le va-et-vient de celui qui sort ») : `e992.3af8.1597` | Le 7 bleu envoie le ballon en touche (haut de l'écran). Lignes `passe · … → sortie`, `ballon_mort · Équipe A n° 7 → touche`, `possession · Équipe B → remise`, puis `phase · Équipe B → phase_arretee`. Sous le terrain, `Ballon : état mort` : **l'horloge `Jeu effectif` ne bouge plus**. **Le ballon ne se fige plus sur la ligne** : il continue de rouler derrière elle, ralentit, et s'arrête contre la limite des abords, six mètres plus loin, à `00:01`. Le carré jaune 6 trotte le chercher (`Motif : remise`), **sort du terrain**, le prend à `00:05`, le rapporte, et se pose avec lui sur la ligne à `00:07` (`00:08` avant la tâche 2.2b). À ce pas, `remise_en_jeu · Équipe B n° 6 → jouee`, `phase · Équipe B → attaque_placee`, et aussitôt `passe · Équipe B n° 6 → recue` : **il joue la touche lui-même**, vers le carré 7 (dans le fichier `sorties/situations/s24-1.journal.jsonl`, cette ligne porte `"remise":"touche"`). L'horloge repart. Le 7 contrôle et part balle au pied. **Depuis la tâche 2.2a2**, le carré jaune 6 sort sur le 7 bleu dès `00:00` (`Motif : cadrage`) ; **depuis la tâche 2.2b**, dès que le 7 bleu a frappé, le 6 le **marque** (`Motif : marquage`, `00:00`) : il part donc chercher le ballon d'un peu plus près, et la touche est jouée trois dixièmes plus tôt (pas 78 au lieu de 81). Puis, quand le 7 jaune part balle au pied, le rond bleu 8 sort sur lui (`00:11` depuis la tâche 2.1e, `00:10` avant, `Motif : cadrage`) et, jusqu'à la tâche 2.2, étape 3, contrait son tir à `00:15`. **Depuis la tâche 2.2, étape 3** (un seul bleu part vers une passe, et seulement s'il l'atteint avant le receveur), le rond bleu 8 ne court plus vers la touche jouée au 7 jaune (il n'y serait arrivé qu'après le receveur) : il garde sa place (`Motif : placement`), sort sur le 7 jaune à `00:12` (`Motif : cadrage`) et ne le rattrape qu'à `00:19`. Le 7 jaune conduit de `00:09` à `00:19`, jusqu'à 12 m du but bleu, et son tir est contré par le 8 bleu (`tir · Équipe B n° 7 → contre`). **Depuis la tâche 2.2h** (le receveur visé vient au ballon dès la frappe), la fin change : la touche est jouée au pas 80, le 7 jaune la contrôle au pas 96, conduit jusqu'au pas 123, puis redonne au 6 jaune (`passe · Équipe B n° 7 → recue`, pas 131), qui conduit jusqu'à la fin ; plus de tir. **Depuis R115 (2026-12-15)**, le rond bleu 8 sort sur le 7 jaune dès `00:10` (pas 102, `Motif : cadrage`) : le 7 jaune vient vers lui, et le 8 peut être le premier devant lui. Les deux jaunes se font alors quatre passes (pas 118, 141, 181), toutes reçues ; toujours pas de tir. Terminal : `200 pas simulés, 21 événements.` (15 avant R115, 13 avant la tâche 2.2h) |
| `./simu situation s25-passe --graine 1` | `4982.e100.a1da` (`5509.1c79.fec1` avant la tâche 2.2e) | Le carré jaune 4 envoie le ballon derrière sa propre ligne de but (à droite). `ballon_mort · Équipe B n° 4 → sortie_de_but` : pas de corner. Le ballon roule encore derrière la ligne et s'arrête contre la limite ; le gardien jaune 1 sort le chercher, le porte devant son but et le remet à `00:11` (`remise_en_jeu · Équipe B n° 1 → jouee` ; `00:08` avant la tâche 2.1b : il va maintenant chercher le ballon à 3 m/s). Il joue aussitôt le six mètres vers le 4, son seul partenaire ; mais le 4 est figé par le fichier : le ballon file en touche (`passe · Équipe B n° 1 → sortie`) et roule jusqu'à la limite. Le 10 bleu, seul, va le chercher, fait la touche à `00:28` et part balle au pied. Terminal : `300 pas simulés, 15 événements.` (La durée de cette situation est passée de 200 à 300 pas le 2026-12-11, pour que la touche ait le temps d'être jouée.) |
| `./simu situation S26 --graine 1` | `d364.1e8a.7a24` (`6077.7e84.e445` avant la tâche 2.2h, `f246.997e.3c48` avant la tâche 2.2g, `ee9e.395b.332c` avant la tâche 2.2e) (`552b.2a87.d854` avant la tâche 2.2, étape 3) | Le 7 bleu passe vers le 10 bleu, qui est derrière le dernier défenseur jaune. Quand le 10 touche le ballon (`00:01`), le jeu s'arrête : `hors_jeu · Équipe A n° 10 → coup_franc`, `ballon_mort · … → hors_jeu`, `passe · … → hors_jeu`. **Le ballon reste où le 10 l'a touché** ; le carré jaune 4 vient le prendre, le porte là où était le 10 au départ de la passe, le remet à `00:06`, puis joue le coup franc : une passe en retrait vers son gardien, le seul partenaire présent ; le gardien la lui rend trois secondes plus tard. **Depuis la tâche 2.2a2**, le rond bleu 10 sort alors sur le 4 jaune (`00:13`, `Motif : cadrage`, puis `pressing`), et le 4 dégage loin à `00:15` (`degagement · Équipe B n° 4 → sans_suite`). Depuis la tâche 2.2b, le rond bleu 10 **marque** aussi le 4 jaune par moments (`Motif : marquage`). **Depuis la tâche 2.1e**, le 10 bleu attend la passe en freinant : il la touche un peu plus loin (en (74,6 ; 0) au lieu de (74,3 ; 0)), et toute la suite se décale d'un dixième de seconde ; il ne touche plus le dégagement du 4 (avant : `degagement · … → contree` à `00:15`, puis un second dégagement). **Depuis la tâche 2.2, étape 3**, le 4 jaune ne conduit plus jusqu'à la fin : il conduit une seconde et demie puis dégage à `00:14` (`degagement · Équipe B n° 4 → sans_suite`). **Depuis la tâche 2.2h**, la fin change : le hors-jeu est sifflé au pas 15, le coup franc joué au pas 65 ; le 4 jaune et son gardien se font ensuite quatre passes, toutes reçues (pas 79, 124, 154 et 199), le 4 conduisant une seconde entre deux ; plus de dégagement. Terminal : `200 pas simulés, 19 événements.` (17 avant la tâche 2.2h) |

Ce qu'il faut savoir :

- **Le passeur ne bouge plus après sa passe.** Il est « forcé puis figé » dans le fichier, pour que la passe soit toujours la même. Les autres joueurs, eux, décident : celui qui obtient le ballon attend deux dixièmes de seconde (le temps du contrôle), puis choisit son geste.
- **Après une remise en jeu, le joueur qui remet le ballon le joue aussitôt par une passe** (depuis la tâche 1.4c1). Il ne regarde que les passes ; s'il ne voit aucun partenaire, il passe au plus proche ; seul sur le terrain, il part balle au pied.
- **L'allure du joueur qui va remettre le ballon (réglage validé le 2026-12-10)** : il trotte (4,2 m/s) au lieu de marcher (2,1 m/s). La valeur est `remise.allure` dans `donnees/reglages/agents.json` (0,6 ; avant : 0,3). Depuis le 2026-12-11 (ballon naturel), ce n'est plus le délai minimal de 5 secondes (`remise.delai`) qui fixe le moment de la remise, mais le temps d'aller chercher le ballon et de le rapporter : dans `S24`, la touche est jouée 7,3 secondes après la sortie (5,0 avant) ; dans `S27`, l'engagement 5,5 secondes après le but (5,2 avant la tâche 2.1b), et 11,5 secondes dans `s27-engagement`, où le buteur doit revenir dans son camp.
- **La ligne `passe` est écrite en haut de la liste**, à l'instant de son départ, mais elle n'existe qu'une fois son issue connue (reçue, interceptée, contrée, sortie, hors-jeu).
- **Le hasard** : dans `s03-b` et `S22`, la réussite d'un contrôle est tirée au sort avec la graine. Change `--graine` et l'issue peut changer (depuis la tâche 2.2g, bien plus rarement : 3 fois sur 100 dans `s03-b`, 1 fois sur 200 dans `S22`) ; la même graine redonne toujours la même. `S23` impose son raté depuis la tâche 2.2g : toute graine y donne le même journal. Depuis la tâche 1.4c1, `S24`, `s25-passe` et `S26` ont une suite jouée (choix du porteur, contrôles) : elles changent aussi avec la graine.
- **Le gardien prend le ballon** qui passe à sa portée, et les tirs existent, depuis la tâche 1.4b (juste dessous).

### `s16`, `s17`, `s25`, `s27`, `s28`, `s42` : le tir et le gardien provisoire (tâche 1.4b)

Ici un joueur fait **un tir écrit dans le fichier de la situation** (celui-là, il ne le choisit pas ; un tir choisi par le joueur se voit dans `s18-tirs-de-loin-5`, plus bas). Le reste vient des règles : le ballon part en ligne droite à 23 m/s en montant vers le point visé, avec une erreur de direction et de hauteur ; un joueur de champ sur sa route le contre ; s'il arrive dans le but, le gardien l'arrête quand le point d'arrivée est à sa portée (1,2 m, plus ce que son plongeon couvre pendant le vol), sinon c'est un but ; à côté ou au-dessus, c'est un six mètres.

Lance chacune deux fois : même `Empreinte :` les deux fois, celle du tableau. Dans la page, la ligne `Ballon : hauteur` (sous le terrain) monte pendant le vol ; la liste `Événements` est la preuve. La ligne `tir` est écrite en haut de la liste, à l'instant du départ ; clique dessus puis sur `Lecture`.

| Commande | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation S42 --graine 1` | `4170.561e.3b2c` (`f3e4.e982.0e7c` avant R113 : mêmes événements, la ligne `tir` porte en plus `repli` : `non`) | Le 10 bleu tire de 16 m, sans aucune erreur, vers le coin du but (à 1 m du poteau). `tir · Équipe A n° 10 → cadre`, puis `but · Équipe A n° 10 → valide` et `ballon_mort · … → but` : le gardien jaune, au milieu de son but, est trop court de 3 cm. Le ballon finit au fond du filet, 2 m derrière la ligne, et retombe ; le gardien va l'y prendre et le renvoie vers le centre. Terminal : `30 pas simulés, 7 événements.` |
| `./simu situation s42-arret --graine 1` | `6a06.b1b7.7f91` (`aa41.f0b6.0213` avant R113 : mêmes événements, la ligne `tir` porte en plus `repli` : `non`) | Le même tir, dévié de 2 degrés vers le gardien et de 3 degrés vers le haut : `tir · … → cadre`, puis `arret · Équipe B n° 1 → capte` et `possession · Équipe B n° 1 → gardien`. Pendant le vol, le gardien glisse devant son but en suivant le ballon (son plongeon, lui, n'est pas dessiné) ; le ballon saute dans ses mains et il le garde (sa relance viendrait trois secondes après, la situation s'arrête avant). Terminal : `30 pas simulés, 7 événements.` |
| `./simu situation s42-non-cadre --graine 1` | `994a.fdde.7e54` (`9907.f680.9005` avant R113 : mêmes événements, la ligne `tir` porte en plus `repli` : `non`) | Le même tir, encore plus haut : il passe un centimètre au-dessus de la barre. `tir · … → non_cadre`, `ballon_mort · … → sortie_de_but` : le ballon continue derrière le but, s'arrête contre la limite et retombe ; le gardien part le chercher pour le six mètres (la situation s'arrête avant). Terminal : `30 pas simulés, 6 événements.` |
| `./simu situation s42-pression --graine 1` | `ee01.7f10.2640` (`3237.7d0d.6f51` avant R113 : mêmes événements, la ligne `tir` porte en plus `repli` : `non`) | Comme `s42-arret`, avec un carré jaune immobile 2 m derrière le tireur : sous pression, la même erreur est une fois et demie plus grande. Arrêt aussi, mais le ballon arrive ailleurs (voir sous le tableau). Terminal : `30 pas simulés, 7 événements.` |
| `./simu situation S16 --graine 1` | `4773.674a.ab6e` (`d50b.1c16.b898` avant R113 : mêmes événements, la ligne `tir` porte en plus `repli` : `non`) | Tir de 17 m, excentré, **avec une erreur tirée au sort**. Graine 1 : `tir · … → cadre`, `arret · Équipe B n° 1 → capte`. Avec `--graine 2` : non cadré, six mètres (empreinte `fa7b.64ed.3860`). Avec `--graine 3` : but (empreinte `990f.278a.b6e0`). Le gardien jaune glisse devant son but en suivant le ballon. Terminal (graine 1) : `30 pas simulés, 7 événements.` |
| `./simu situation S17 --graine 1` | `ecb8.78f5.e34a` (`6c79.4158.8644` avant R113 : mêmes événements, la ligne `tir` porte en plus `repli` : `non`) | Le carré jaune 4 est planté à 3 m du tireur, sur la route du ballon : `tir · Équipe A n° 10 → contre`. Le ballon s'arrête à 3 m du 4, du côté du tireur, et y reste (les deux joueurs sont immobiles). Change `--graine` : le ballon rebondit ailleurs, toujours à 3 m du 4. Terminal : `30 pas simulés, 4 événements.` |
| `./simu situation S25 --graine 1` | `9fcf.6e83.632f` (`f5a5.9d71.3d00` avant R113 : mêmes événements, la ligne `tir` porte en plus `repli` : `non`) (`8bb0.666d.67fb` avant la retouche de l'axe du 14, `58af.71c4.cf12` avant « protéger l'axe », `c3a8.5173.465e` avant la tâche 2.2h, `b410.c37b.6ba6` avant la tâche 2.2g, `21ec.f4b1.8bdc` avant la tâche 2.2e) | Le 10 bleu tire exprès à côté du but (2,3 m à l'extérieur du poteau). `tir · … → non_cadre`, `ballon_mort · … → sortie_de_but`, `possession · Équipe B → remise` : pas de corner. **Le ballon continue derrière le but**, s'arrête contre la limite et retombe (`Ballon : hauteur` revient à `0,00 m` à `00:01`). Le gardien jaune sort le chercher, le porte devant son but, le remet à `00:09` (`remise_en_jeu · Équipe B n° 1 → jouee`) et joue aussitôt le six mètres vers le carré 4, qui contrôle et remonte le terrain balle au pied. Terminal : `200 pas simulés, 13 événements.` |
| `./simu situation S27 --graine 1` | `92a2.eb32.95d6` (`a7c1.833b.37cd` avant R113 : mêmes événements, la ligne `tir` porte en plus `repli` : `non`) (`de83.f29d.5e57` avant R115 ; `5182.53c5.baf0` avant « protéger l'axe », `6925.d9b1.63db` avant la tâche 2.2h, `436e.3b5b.21f5` avant la tâche 2.2g, `d9b6.74da.60cd` avant la tâche 2.2e) (`720d.4635.7f84` avant la tâche 2.2, étape 3 : mêmes événements, moins de bleus courent vers les passes jaunes) ; avec la retouche du va-et-vient de R115 allumée (tour 2, éteinte par défaut depuis le 2026-12-15 : voir « Le va-et-vient de celui qui sort ») : `062d.1770.4841` | Tir de 8 m dans le coin : le gardien n'a pas le temps (portée 1,28 m pour 2,66 m). `tir · … → cadre`, `but · Équipe A n° 10 → valide`. **Le ballon finit au fond du filet**, 2 m derrière la ligne, et tombe. Le gardien jaune va l'y prendre (`Motif : remise`) et le renvoie au sol vers le rond central à `00:02` ; le carré jaune 10, qui a trotté jusqu'au centre, l'y reçoit et engage à `00:05` (`remise_en_jeu · Équipe B n° 10 → jouee`), par une passe vers le 11 ; le 11 part balle au pied (depuis la tâche 2.2a2, le rond bleu 7 sort sur lui, à `00:11` depuis la tâche 2.1e, `Motif : cadrage`) ; depuis la tâche 2.1e, son tir est contré à `00:18`, il reprend le ballon et tire à côté à `00:19` (avant : un seul tir, au-dessus, à `00:19`). Le buteur bleu, figé par le fichier, reste dans le camp jaune : pour voir l'engagement attendre son retour, lance `s27-engagement`, juste dessous. **Depuis la tâche 2.2h**, la fin change : l'engagement est joué au pas 59, le 11 jaune contrôle au pas 71, conduit jusqu'au pas 193 et tire à côté (`tir · Équipe B n° 11 → non_cadre`, un seul tir). **Depuis R115 (2026-12-15)**, le rond bleu 7 sort sur le 11 jaune dès `00:09` (pas 92 ; le 11 arrive vers lui à 5,6 m/s, le 7 peut être le premier devant lui) ; au pas 120 il le tacle et gagne le ballon (`duel`, déclencheur `tacle`, `ballon_gagne`), conduit jusqu'au pas 182, où le carré 10 lui reprend le ballon quand il tente de le dribbler (`duel`, déclencheur `dribble`, `ballon_gagne`), puis dégage (pas 184). Plus de tir jaune. Terminal : `200 pas simulés, 22 événements.` (16 avant R115, 18 avant la tâche 2.2h) |
| `./simu situation s27-engagement --graine 1` | `def4.6450.fdd7` (`871c.1b91.7304` avant R113 : mêmes événements, la ligne `tir` porte en plus `repli` : `non`) (`4ef5.dc9a.ce05` avant R115 : mêmes treize événements ; `1431.5bda.620e` avant R106 et R107 ; `165d.5996.88a6` avant la tâche 2.2i : mêmes treize événements, des tirages de plus ; `f5d6.1573.1dc6` avant « protéger l'axe », `81eb.6f00.7755` avant la tâche 2.2h, `ca63.213b.f8c0` avant la tâche 2.2g, `42ca.ee3c.d532` avant la tâche 2.2e) (`a892.2195.1ab9` avant la tâche 2.2, étape 3 : mêmes événements, moins de bleus courent vers les passes jaunes) ; avec la retouche du va-et-vient de R115 allumée (tour 2, éteinte par défaut depuis le 2026-12-15 : voir « Le va-et-vient de celui qui sort ») : `3643.0313.0a6a` | Le même but, mais le buteur bleu n'est plus figé : après son tir il revient dans son camp **au trot**. Le ballon est au centre à `00:05`, aux pieds du carré jaune 10, qui **attend** (`Ballon : état mort`). L'engagement n'est joué qu'à `00:11`, au moment où le 10 bleu se pose sur la ligne médiane, hors du rond central : `remise_en_jeu · Équipe B n° 10 → jouee`. Depuis la tâche 2.2a2, le rond bleu 7 sort ensuite sur le porteur jaune (`00:16` depuis la tâche 2.1e, `00:17` à la tâche 2.2b, `00:18` avant, `Motif : cadrage`) ; depuis la tâche 2.2b, le rond 10 marque ou couvre (`Motif : marquage`, `couverture`). Depuis R106 et R107 (2026-12-15), le rond 10 sort le premier (`00:14`, `Motif : cadrage`, le 7 couvre) ; le porteur le dépasse, et le 7 prend le relais (`cadrage`) pendant que le 10 couvre : depuis R115, au pas 149 (`00:14`), sept dixièmes après la sortie du 10 (pas 142), au lieu de `00:16`. Les événements sont les mêmes. Terminal : `200 pas simulés, 13 événements.` |
| `./simu situation S28 --graine 1` | `a5b5.dbe6.a971` (`9bfe.df2d.46e9` avant R115 : mêmes événements, le rond bleu 10 sort une demi-seconde sur le carré 4, `Motif : cadrage` aux pas 62 à 66 ; `4da9.e7f3.2d00` avant « protéger l'axe », `4924.1bdd.3a8f` avant la tâche 2.2h, `6727.b905.12d0` avant la tâche 2.2g, `1332.384f.3af1` avant la tâche 2.2f, `d685.b1a1.573c` avant la tâche 2.2e) | Pas de tir : le 7 bleu fait une passe trop longue, à ras de terre, droit sur le gardien jaune. Quand le ballon arrive à 1,2 m de lui (`00:01`), il le prend : `controle · Équipe B n° 1 → reussi`, `passe · Équipe A n° 7 → interceptee`, `possession · Équipe B n° 1 → gardien`. Il garde le ballon trois secondes, puis relance à `00:04` vers le carré 4 (`passe · Équipe B n° 1 → recue`). **Depuis la tâche 2.2f**, cette relance part au sol (la ligne vers le carré 4, lue au temps, est jugée ouverte) et le carré 4 la contrôle au `pas 63`, puis part balle au pied ; ce qui suit dans cette case décrit la relance en l'air d'avant. **Depuis la tâche 2.1e**, le carré 4 compte sa vitesse du moment : en freinant, il peut être sous le ballon un dixième de seconde avant lui (1,7 s de course pour 1,82 s de vol). Il **l'attend** : il ralentit, se pose sur le point de chute et le contrôle à `00:06` (`pas 68`), comme pendant la tâche 2.1c. (Aux tâches 2.1d à 2.2b, il estimait arriver après le ballon, l'attaquait en courant et le contrôlait au `pas 69`, 2 m après le point.) Depuis la tâche 2.2b, le rond bleu 10 **marque** un moment le carré 4 qui s'approche (`Motif : marquage`, vers `00:03`) ; les événements sont les mêmes. Terminal : `100 pas simulés, 10 événements.` |

Ce qu'il faut savoir :

- **Où lire le point d'arrivée du tir.** La page n'affiche pas les champs `vise_but` et `franchit` de la ligne `tir` (ils sont réservés aux agents). Ils sont dans le journal : ouvre `sorties/situations/s42-arret-1.journal.jsonl` avec TextEdit et cherche `"genre":"tir"`. Tu dois lire `"vise_but":[-2.66,1.00]` (le point visé : 2,66 m à droite du centre du but pour le tireur, 1 m de haut) et `"franchit":[-2.09,1.85]` (là où le ballon est arrivé). Dans `s42` : `[-2.66,1.00]`. Dans `s42-non-cadre` : `[-2.09,2.45]` (la barre est à 2,44 m). Dans `s42-pression` : `[-1.81,2.27]`. Ce sont les quatre valeurs de l'exemple 2 de la spécification.
- **Le tireur et le passeur ne bougent plus après leur geste**, et leur point visé est écrit dans le fichier, pour que le tir soit toujours le même. Depuis la tâche 1.4c1, la règle calcule ce même point (à 1 m à l'intérieur du poteau le plus éloigné du gardien) quand un joueur choisit de tirer.
- **Le gardien suit le ballon devant son but** (à 2 m du centre du but, sur la ligne qui va vers le ballon) et **il relance** trois secondes après un arrêt ou une prise : par une passe, ou par un dégagement s'il ne voit aucun partenaire. Depuis la tâche 1.4c1 ; c'est ce qui a changé les empreintes de ce tableau le 2026-12-11.
- **Pendant qu'un tir vole, personne ne court vers le ballon** : un tir ne se contrôle pas. Chacun garde sa place.
- **La vitesse du gardien provisoire (tâche 2.1b, 2026-12-11)** : il ne lit plus ses attributs. Sa vitesse maximale est `gardien_provisoire.vitesse` (5 m/s) et son accélération `gardien_provisoire.acceleration` (4 m/s²), dans `donnees/reglages/agents.json` ; avant, le code lui donnait la vitesse d'un joueur à 50 (7 m/s). Il va donc chercher un ballon mort à 3 m/s au lieu de 4,2. Dans `S25` : sortie au pas 8, ballon ramassé 3,2 s après (2,4 avant), posé au six mètres 8,8 s après (7,0 avant), remise au pas 96 (78 avant). Dans `S27` : but au pas 4, ballon ramassé dans le filet 1,5 s après (1,2 avant), pris au centre par le carré 10 5,5 s après (5,2 avant). Ce sont les valeurs de `python3 specs/moteur-de-match/calculs/defense.py`, partie 8. Les empreintes de toutes les situations où un gardien se déplace ont changé ce jour-là (24 sur 56 en graine 1), et celles des quatre matchs.
- **Le hasard** : `S16` (l'erreur du tir), `S17` (la direction du rebond) et, depuis la tâche 1.4c1, `S25`, `S27` et `S28` (la suite jouée) changent avec la graine. Les quatre formes de `S42` n'ont aucun tirage : toute graine donne la même empreinte.
- **Sur 200 graines, `S16`** donne 77 arrêts, 54 buts et 69 tirs non cadrés. Le calcul (`python3 specs/moteur-de-match/calculs/tir.py`, à lancer depuis la racine du projet, qui doit finir par « RÉSULTAT : aucun écart ») en attend 72, 68 et 59, à une vingtaine près.

### `s11` à `s21`, `s40`, `s41` : le porteur décide (tâche 1.4c1)

Ici **le joueur qui a le ballon choisit lui-même** : il note chaque geste possible (passe au sol ou en l'air vers les partenaires qu'il voit, tir, centre, conduite vers le but ou de côté, dégagement, attendre), et retient la meilleure note. Il attend deux dixièmes de seconde après avoir obtenu le ballon, puis choisit ; ensuite il choisit de nouveau toutes les cinq dixièmes de seconde. Les notes viennent de la spécification ; un peu de hasard s'y ajoute, d'autant plus que le joueur décide mal (`qualite_decision`) ou perd son sang-froid sous pression.

Lance chacune deux fois : même `Empreinte :` les deux fois, celle du tableau. Dans la page, la liste `Événements` est la preuve ; clique sur la pastille du porteur pour lire `Geste :` et `Motif :` sous le terrain.

| Commande | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation s41 --graine 1` | `16cf.370c.cb37` (`2e57.0f4b.13d9` avant la tâche 2.2h, `8356.cea2.86a3` avant la tâche 2.2e) | L'exemple 1 de la spécification. La première ligne de la liste est `passe · Équipe A n° 7 → sans_suite` : le 7 bleu passe au 10 plutôt qu'au 6 ou que de partir balle au pied (la situation s'arrête pendant le trajet du ballon, d'où `sans_suite`). Pareil sur toutes les graines essayées (1 à 200). Terminal : `10 pas simulés, 4 événements.` |
| `./simu situation s11 --graine 1` | `38be.c2fc.755e` (`837f.b18d.ab65` avant la tâche 2.2h, `d32d.08c5.83a8` avant la tâche 2.2g, `9cf9.c3e9.cac3` avant la tâche 2.2e) | Le 7 bleu attend deux dixièmes de seconde (`Geste : TEMPORISER`), passe au 10 ; le 10 contrôle, attend deux dixièmes à son tour, puis part balle au pied. Lignes `controle`, `passe · … → recue`, `conduite`. Terminal : `40 pas simulés, 6 événements.` |
| `./simu situation s12-qualite-90 --graine 1` puis `s12-qualite-10` | `2750.5c05.36ad` (`8dc6.ea4d.d928` avant la correction de la lecture du passeur du 2026-12-15, `7d25.0721.5765` avant la tâche 2.2h, `d6b6.d34a.6fa8` avant la tâche 2.2f, `d0c0.e478.0d95` avant la tâche 2.2e) puis `fdaf.3411.7832` (`2e1f.cd15.46ed` avant la correction du 2026-12-15, `9a7f.087b.7665` avant la tâche 2.2h, `1d35.8975.d280` avant la tâche 2.2f, `ab00.7236.d1be` avant la tâche 2.2e) | Deux partenaires, le 10 (en bas) libre, le 11 (en haut) avec un carré jaune près de la ligne de passe. Bon décideur (90) : toujours le 10. Mauvais décideur (10) : il se trompe parfois et passe au 11 ; c'est le cas avec la graine 1. Mesuré sur 200 graines : 62 fois vers le 11 depuis le 2026-12-15 (annoncé : 35 sur 100 ; avant le 15 : 61 mesurées, 32 annoncées). Le carré jaune est à 1,19 m de la ligne vers le 11 depuis le 2026-12-15 (1,15 m depuis la tâche 2.2f, 2,85 m avant) : la ligne se lit au temps, jusqu'à l'endroit où le 11 touchera le ballon et tous les centièmes de seconde, et il fallait le replacer pour qu'elle reste fermée à 5 % (3,75 %) |
| `./simu situation s13-risque-1 --graine 1` puis `s13-risque-5` | `bf8e.ecbb.26ec` (`7e62.2775.8536` avant la tâche 2.2f) puis `ee42.4cd2.bc87` (`cc35.5bff.18e0` avant la tâche 2.2h, `1524.168a.11a9` avant la tâche 2.2g, `0efe.4609.b898` avant la tâche 2.2f, `a578.73f3.9f1f` avant la tâche 2.2e) | Un carré jaune près de la ligne de passe (à 1,01 m depuis la tâche 2.2f, 1,8 m avant). Curseur `risque_passe` au cran 1 : le 7 garde le ballon sans bouger (aucune ligne `passe`). Au cran 5 : il tente la passe vers le 10 |
| `./simu situation s14-courte --graine 1` puis `s14-longue` | `c222.bf25.ea02` (depuis R113, le tir de loin faute de mieux ; `f981.87a1.f44c` depuis R112, fin de la tâche 2.4 ; `4ff3.f5b4.24e3` depuis le jeu de tête ; `62b3.83a7.b10f` avec R115 ; `03df.0889.d23d` avec R106 et R107, tour 2 ; `bc15.93fc.8808` au premier code de R107 ; `814b.a22b.b6b0` depuis le tour 3 de la tâche 2.3c, comme au tour 1 ; `ac67.40ee.07b9` au tour 2, `33a5.f02e.de64` avant la tâche 2.3c, `0102.89b6.03df` avant la correction de la lecture du passeur du 2026-12-15, `da68.716a.4ada` avant la correction du point de coupe du 14, `ff61.d410.8b7a` avant la tâche 2.2i, `a2f1.8020.d3f7` avant la retouche de l'axe du 14, `4da2.c953.4dbd` avant « protéger l'axe », `82c0.1fc2.4819` avant la tâche 2.2h, `ff3d.885f.4767` avant la tâche 2.2g, `4ba6.8097.5cef` avant la tâche 2.2f, `b805.51b0.718c` avant la tâche 2.2e) puis `958e.05df.25c7` (depuis R113 ; `1673.baff.0eff` depuis R112, fin de la tâche 2.4 ; `2038.a02a.cf62` depuis le jeu de tête ; `82de.417d.53cd` avec R115 ; `a751.4319.9e1e` avec R106 et R107, tour 2 ; `e9a5.5f69.273c` au premier code de R107 ; `f9d1.bdeb.1289` depuis le tour 3 de la tâche 2.3c, comme au tour 1 ; `88b2.fada.f8cd` au tour 2, `4302.3aae.fbfc` avant la tâche 2.3c, `f144.e535.9677` avant la correction du 2026-12-15, `57f1.fdfc.e48e` avant la correction du point de coupe du 14, `a2c5.3b99.d407` avant la tâche 2.2i, `4061.ac2c.d0d7` avant la retouche de l'axe du 14, `ccf6.f6f6.e2a5` avant « protéger l'axe », `3d6b.2cd0.f647` avant la tâche 2.2h, `3b03.c037.95d5` avant la tâche 2.2g, `925c.e5a3.dbd9` avant la tâche 2.2f, `09d5.fd21.fb8f` avant la tâche 2.2e) (`9f8e.f9af.e9c8` puis `1d16.9f10.8c5f` avant la tâche 2.2, étape 3 : la relance est la même, la suite du jeu change) ; avec la retouche du va-et-vient de R115 allumée (tour 2, éteinte par défaut depuis le 2026-12-15 : voir « Le va-et-vient de celui qui sort ») : `e159.bb27.26a4` puis `ebe7.268e.8ba0` | Onze contre onze, une minute de jeu, six mètres pour les bleus. Ligne `phase · Équipe A → phase_arretee`, le gardien bleu vient au ballon, `remise_en_jeu` à `00:05`, `phase → relance`. Consigne `relance.type` « courte » : il passe à un défenseur central, à 11 m. « longue » : il passe plus loin, à plus de 20 m (avec la graine 1 : vers le latéral 2, à 31 m, depuis la tâche 2.2b ; avant, vers le milieu 7, et un jaune coupait la passe). Ensuite le jeu continue tout seul : passes, conduites, tirs ; depuis la tâche 2.2a2, un défenseur sort sur chaque porteur (`Motif : cadrage`, `coupe_ligne` ou `pressing`). Depuis la tâche 2.2b, les jaunes s'alignent, marquent et couvrent pendant le six mètres aussi (`Motif : alignement`, `marquage`, `couverture`) : en « courte », la passe va toujours au central 3, à 11 m ; en « longue », elle change de destinataire (voir plus haut). Depuis la tâche 2.3c, la relance est la même et la suite change : dans `s14-longue`, deux tacles (`duel`, déclencheur `tacle`, pas 181 et 204) ; au tour 2, les deux tacles restaient et le reste du jeu changeait un peu (un défenseur qui coupait une ligne de passe sans être couvert se tenait devant le porteur) ; au tour 3, il garde de nouveau sa ligne et les deux situations retrouvent le jeu du tour 1. Depuis R106 et R107 (2026-12-15), la relance est encore la même et la suite change : dans `s14-longue`, plus aucun tacle, un tir contré au pas 210 et un tir non cadré au pas 412 ; dans `s14-courte`, un but au pas 286 et un tacle au pas 566. Depuis R115 (2026-12-15), la relance est encore la même et la suite change (un défenseur jaune sort plus tôt sur un porteur qui vient vers lui) : dans `s14-longue`, un seul tir, non cadré, au pas 362 ; dans `s14-courte`, ni tir, ni but, ni tacle. Depuis le jeu de tête (tâche 2.4, 2026-12-15), la relance est encore la même et la suite change, parce qu'un ballon en l'air se joue maintenant de la tête : dans `s14-courte`, une tête du rond 10 au pas 150 (`tete`, `remise`), un tir contré au pas 234 et un tir non cadré au pas 364 ; dans `s14-longue`, une tête du carré 3 au pas 107, deux tacles gagnés (pas 144 et 207) et un tir cadré au pas 482. Depuis R112 (fin de la tâche 2.4, 2026-12-15 : un partenaire couvre le joueur qui va au duel aérien), la relance est encore la même : dans `s14-courte`, les mêmes faits (tête du rond 10 au pas 150, tir contré au pas 234, tir non cadré au pas 364), le jeu entre eux change un peu ; dans `s14-longue`, la suite change : la tête du carré 3 au pas 107, plus aucun tacle, une tête du rond 10 au pas 435 et un **but** du rond 10 au pas 581. Depuis R113 (2026-12-15 : le tir de loin faute de mieux), la relance est encore la même et la suite change : dans `s14-courte`, le rond 10 tire de repli au pas 229, à 15 m du but (ligne `tir`, `repli` : `oui`, contré), puis le rond 11 tire au pas 266 par sa note (`repli` : `non`, cadré) ; dans `s14-longue`, le rond 11 tire de repli au pas 547, à 21 m du but, hors de la surface (`repli` : `oui`, cadré). **Ce n'est pas encore un match** |
| `./simu situation s15-vision-90 --graine 1` puis `s15-vision-10` | `5e8d.3e3e.7952` (`8e54.1c33.573d` avant la tâche 2.2h, `3453.d2db.7785` avant la tâche 2.2e) puis `5056.f3f5.e8f0` | Un partenaire à 35 m. Vision 90 : le 7 le voit et lui passe. Vision 10 : il ne voit pas si loin et part balle au pied |
| `./simu situation s18-tirs-de-loin-5 --graine 1` puis `s18-tirs-de-loin-1` | `d3b9.5fe2.6724` (`11c1.5297.a747` avant R113 : mêmes événements, la ligne `tir` porte en plus `repli` : `non`) puis `65e3.96ca.b130` | Le 7 bleu à 20 m du but. Consigne `tirs_de_loin` au cran 5 : il tire (`tir · Équipe A n° 7 → cadre`, puis `arret`). Au cran 1 : il avance balle au pied |
| `./simu situation s19-centre-5 --graine 1` puis `s19-centre-1` | `bdd2.af65.dcb8` (`c263.7bcb.715a` avant la tâche 2.2e) puis `f476.d0df.1ad2` (`a692.3a67.3482` avant la tâche 2.2h, `1859.88d5.89bd` avant la tâche 2.2e) | Le 6 bleu sur l'aile, trois partenaires devant le but. Curseur `centre` au cran 5 : ligne `centre`. Au cran 1 : une passe au sol vers le 10 |
| `./simu situation s20 --graine 1` puis `s20-adversaire` | `9611.0115.1b79` puis `acd9.b0e3.766e` (`1066.26d7.9916` avant la tâche 2.3c ; `59bf.f544.4159` avant la correction de la lecture du passeur du 2026-12-15 : la passe au 4 est la même, la suite change ; `5586.02c1.2db7` avant la tâche 2.2h, `cbb3.634b.4d07` avant la tâche 2.2g, `57b0.378e.1fa1` avant la tâche 2.2f) | Personne devant : le 7 avance tout droit vers le but. Avec un carré jaune 1 m devant lui : **depuis la tâche 2.3c**, il le **dribble** à sa première décision (`duel`, déclencheur `dribble`, pas 2 ; avec la graine 1 il passe : issue `defenseur_elimine`, il conduit, puis passe au 4 au pas 12) : le dribble a la meilleure note (R47). La spécification annonçait la passe en retrait : écart signalé à `design-technique`. De la tâche 2.2f à la tâche 2.3c, il passait en retrait au 4 (`passe · Équipe A n° 7 → recue`, pas 2), parce que le carré jaune, devant lui, ne peut pas couper une passe qui part derrière ; avant, il partait en biais, à 45 degrés, vers le haut de l'écran (c'est encore ce qu'il fait sans le 4 : un test le vérifie). La spécification annonçait la conduite : écart signalé à `design-technique` |
| `./simu situation s21 --graine 1` puis `s21-un-adversaire` | `9054.b2db.90f7` (`e520.30f5.faa0` avant la tâche 2.2e) puis `3568.5d27.24b7` | Le 4 bleu près de son but, deux jaunes sur lui : il dégage loin devant (ligne `degagement`, le ballon monte). Avec un seul jaune à 3 m : il garde le ballon |
| `./simu situation s40 --graine 1` | `35e1.b94f.50b5` | Trois jaunes à 5 m barrent les trois directions : le 7 reste sur place avec le ballon (`Motif : temporisation`), aucune ligne `conduite` ni `passe`. Terminal : `30 pas simulés, 3 événements.` |

Ce qu'il faut savoir :

- **Les deux équipes jouent vers le but adverse, mais personne ne défend encore** : les adversaires se replacent, ils ne pressent pas et ne taclent pas (étape 2). Un porteur avance donc souvent jusqu'au but.
- **Le hasard.** `s13-risque-1`, `s20`, `s21-un-adversaire` et `s40` donnent la même empreinte pour toute graine (le porteur n'a pas de bruit de décision, ou rien d'autre n'est tiré). Les autres changent avec `--graine`, `s20-adversaire` aussi depuis la tâche 2.2f : son premier geste (la passe au 4) est le même sur toute graine, mais le 4, qui a un bruit de décision, rejoue ensuite le ballon.
- **Un écart avec la spécification, dans `s14-longue`, disparu à la tâche 2.2f** : elle annonce une passe vers un arrière latéral sur toute graine. Depuis la tâche 2.2f, mesuré sur 200 graines : 99 fois vers le latéral 2, 101 fois vers le latéral 5, jamais vers un milieu. Avant, mesuré sur 200 graines : 94 fois vers un latéral, 106 fois vers un milieu axial. Raison : pendant le ballon mort, les milieux se démarquent (leur rayon de liberté), ce que le calcul à la main ne comptait pas ; la passe vers eux vaut alors à peu près autant. Les notes vers les centraux et les latéraux sont bien celles de la spécification. À trancher par la Conception.
- **Les mêmes situations sur d'autres graines** (empreintes sous Linux, graines 42, 43 et 2026 ; tout le tableau recalculé à la tâche 2.3c, le 2026-12-15 : `s11`, `s13-risque-5`, `s14` (les deux), `s15-vision-90`, `s19-centre-1`, `s20-adversaire` et `s41` ont changé, là où un défenseur tacle ou un porteur peut dribbler ; recalculées à la tâche 2.2g, le 2026-12-13, pour toutes les lignes : `s11`, `s13-risque-5`, `s14` et `s20-adversaire` ont changé, là où un contrôle est joué ; les lignes `s12`, `s14` et `s20-adversaire` recalculées le 2026-12-15, à la correction de la lecture du passeur ; **à savoir** : relues le même jour, les lignes `s11`, `s13-risque-5`, `s15-vision-90`, `s19-centre-1` et `s41` ne sont déjà plus à jour depuis des tâches antérieures, signalé au CEO) :

| Situation | Graine 42 | Graine 43 | Graine 2026 |
|---|---|---|---|
| `s11` | `c3d5.f030.380e` | `7a74.e3aa.bd2a` | `ea7e.cadb.9408` |
| `s12-qualite-10` | `35a3.aec1.1b82` | `36a3.fc95.4d33` | `5c93.d5a7.ec1e` |
| `s12-qualite-90` | `35a3.aec1.1b82` | `36a3.fc95.4d33` | `bbfa.f407.5b37` |
| `s13-risque-1` | `bf8e.ecbb.26ec` | `bf8e.ecbb.26ec` | `bf8e.ecbb.26ec` |
| `s13-risque-5` | `b919.09e4.88f6` | `d53b.f513.082c` | `71f9.7524.663c` |
| `s14-courte` | `034c.b4eb.98b7` | `9ad7.19c7.6599` | `33f4.0b56.0ff3` |
| `s14-longue` | `8187.657a.e561` | `f75e.63e2.95e6` | `2454.9fa2.fe3e` |
| `s15-vision-10` | `3dc9.b25d.b372` | `3dc9.b25d.b372` | `5056.f3f5.e8f0` |
| `s15-vision-90` | `bca7.02a9.54cf` | `7f3a.3ffa.13c9` | `70f4.a8a5.67cb` |
| `s18-tirs-de-loin-1` | `65e3.96ca.b130` | `1d9c.2d42.ba05` | `65e3.96ca.b130` |
| `s18-tirs-de-loin-5` | `1368.82e1.108d` | `26e0.296f.a8e2` | `a9c8.8e39.ea07` |
| `s19-centre-1` | `02f3.056e.4ba0` | `f257.f567.a876` | `e980.d430.3f60` |
| `s19-centre-5` | `4cc3.a92b.6103` | `aebe.89e0.864d` | `fb75.d766.3381` |
| `s20-adversaire` | `d720.2fef.8fe1` | `b9cb.5b6b.d767` | `5c0a.5ab2.d31a` |
| `s20` | `9611.0115.1b79` | `9611.0115.1b79` | `9611.0115.1b79` |
| `s21-un-adversaire` | `3568.5d27.24b7` | `3568.5d27.24b7` | `3568.5d27.24b7` |
| `s21` | `9ace.afac.168f` | `b1ca.9407.2fea` | `d459.fc19.0ffd` |
| `s40` | `35e1.b94f.50b5` | `35e1.b94f.50b5` | `35e1.b94f.50b5` |
| `s41` | `9146.b7b7.2363` | `0c43.8fed.7aff` | `57d1.fbf1.bf93` |

- **Refaire le compte sur 200 graines** : `SIMU_MESURES=/tmp/mesures.txt ./simu verifier`, puis ouvre le fichier `/tmp/mesures.txt` : une ligne par situation, avec ce que la spécification annonce, le compte mesuré et son intervalle à 95 %.

### `s43`, `s43-blocage-sans-usure` : le porteur qui garde le ballon sans fin (usure de la temporisation, 2026-12-12)

Sur la graine 18, un défenseur bleu (le rond 4) gardait le ballon devant son but pendant 19 minutes : l'attaquant adverse restait planté sur sa ligne de passe, et rien ne lisait le temps. Depuis cette tâche, **plus un porteur garde le ballon, moins attendre lui paraît bon** : pendant 3 secondes rien ne change, puis attendre perd 0,01 de note par seconde (`temporisation.usure` et `temporisation.delai_usure` dans `donnees/reglages/agents.json`). Le compteur part du moment où il a reçu le ballon et ne repart pas à zéro s'il fait quelques pas balle au pied.

| Commande | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation s43 --graine 1` | `d1e9.61fe.49a4` (`654a.b0f4.9cae` au seul tour 2 de la tâche 2.3c, avec un carré 3 couvreur retiré au tour 3 ; `d924.78c0.b306` avant la tâche 2.2f, `bae1.202c.d842` avant la tâche 2.2e) (`672b.70eb.092a` avant la tâche 2.2, étape 3) | Le rond 4 (pastille désignée) reste sur place avec le ballon, motif `temporisation` ; le carré 10, à 3,7 m, motif `coupe_ligne`, ne bouge pas : depuis la tâche 2.3c, il n'est ni couvert ni dernier, donc il **retarde** sans tacler ; et comme son option est « couper », il garde sa ligne (fermer la ligne, c'est déjà retarder ; décision du 2026-12-15, tour 3 ; au tour 2, il la quittait pour se mettre devant le porteur, et un carré 3 avait été ajouté pour le couvrir). À `00:06` (pas 67), le rond 4 part balle au pied en biais, vers l'axe : ligne `conduite`. Ce qui suit n'est pas attendu (graine 1, depuis la tâche 2.2f : il passe en l'air vers le 9, `passe · Équipe A n° 4 → sans_suite` ; avant, il passait au sol et le carré 10 coupait la passe ; depuis la tâche 2.2, étape 3, le carré 10, collé au rond 4, ne contre plus son dégagement de `00:08`). Terminal : `100 pas simulés, 6 événements.` (13 avant la tâche 2.2f). Sur les graines 1 à 20, il part entre les pas 57 et 67 (la spécification annonce 52 à 77) |
| `./simu situation s43-blocage-sans-usure --graine 1` | `c35e.ecc8.9c83` (`84e8.7125.455f` au seul tour 2 de la tâche 2.3c, avec le carré 3) | La même mise en place, usure éteinte : la ligne `"reglages": {"temporisation.usure": 0}` du fichier `donnees/situations/s43-blocage-sans-usure.json` remplace la valeur d'`agents.json` pour cette situation seulement. Rien ne bouge pendant les 100 pas, aucune ligne `conduite` ni `passe`. Terminal : `100 pas simulés, 3 événements.` C'est le blocage de la graine 18 |

La mise en place de `s43` est celle que suppose la spécification (un test de mécanisme), pas les positions réelles de la graine 18. La preuve sur le vrai match : `./simu match --graine 18` affichait alors `Match joué : 43741 pas simulés, 7996 événements.` et `Empreinte : b417.952f.649b` (avant : `36564 pas simulés, 2819 événements.`) ; depuis la tâche 2.2f : `Match joué : 41948 pas simulés, 4974 événements.` et `Empreinte : 03f0.3367.a8b5`. Le 4 des ronds obtient le ballon au pas 6 773 et le passe au 5 au pas 6 820, 4,7 secondes plus tard, au lieu de le garder jusqu'à la mi-temps. Les graines 8 et 10, qui avaient aussi peu d'événements, étaient bloquées de la même façon (un défenseur jaune, carré 4 puis carré 3, gardait le ballon 22 et 27 minutes) : elles ont maintenant 7700 et 8141 événements.

**Ce qui a changé ailleurs** : tous les matchs (tableau des références plus haut). Les situations gardent leur empreinte en graine 1, `s40` comprise (sa dernière décision est au pas 27, avant le délai de 30 pas). Sur d'autres graines, `s14-courte` (graines 3, 42, 2026) et `s27` (graine 43) changent, parce qu'un joueur y garde le ballon plus de 3 secondes.

### La page d'une situation : ce qu'elle montre en plus (tâche 1.2b)

La page d'une situation est titrée `Situation <nom>, graine N : …` (un match reste `Match rejoué, graine N : …`). Sous le terrain, des lignes lisent le journal, sans rien calculer d'autre que l'horloge de jeu effectif :

- une ligne bleue qui dit ce que la situation montre : `Pastille désignée : Équipe A n° 7`, `Hauteur du ballon : affichée` ou `non affichée` ;
- `Ballon : état …, porteur …, hauteur … m` (la hauteur n'est écrite que si la situation la montre ; un ballon `absent` n'est pas dessiné) ;
- `Jeu effectif : mm:ss` : le temps où le ballon est `tenu` ou `libre`. Elle s'arrête quand il est `mort` ;
- `Phase : …`, d'après les événements `phase` du journal ;
- `Pastille désignée : …` : sa position affichée, son motif (`aucun` pour un joueur figé) et son geste. Clique sur une pastille pour en désigner une autre, reclique pour la lâcher (le contour bleu clair la montre) ;
- les cases `Zones`, `Ligne défensive` et `Valeur du terrain`, avec la ligne `Ligne défensive … : n° …, meneur …` : elles n'apparaissent que si l'en-tête du journal porte `zones`, `ligne_defensive` ou `carte_de_valeur`, le moteur à agents écrit `zones` (terrain entier) et les lignes depuis la tâche 1.3 ; `carte_de_valeur` arrivera plus tard ;
- le bandeau jaune `GARDIEN PROVISOIRE`, quand l'en-tête dit `gardien_provisoire` à `true` ;
- dans la liste des événements, une `anomalie_technique` est écrite en rouge : `ANOMALIE TECHNIQUE · … : action « … » refusée, raison : …`.

Pour voir tout cela d'un coup sans moteur, `./simu verifier` fabrique la page d'un journal écrit à la main (`tests/Visionneuse/journal-d-essai.journal.jsonl`) : ouvre `sorties/essai-visionneuse/page-du-journal-d-essai.html` (double-clic dans le Finder), coche les trois cases, clique sur le carré jaune 9 : un contour bleu clair l'entoure et la ligne `Pastille désignée` donne `Équipe B n° 9`, `Motif : pressing`.

Ce que le moteur ne sait pas encore faire, ou ce qu'une règle interdit, il le refuse en le disant ; il ne joue jamais une situation à moitié. Trois exemples :

- un gardien à qui l'on ferait tenter un tir, une conduite ou un centre garde le ballon : le geste est refusé et compté comme une `anomalie_technique` (aucune situation livrée ne le montre, ce sont les tests automatiques qui le vérifient) ;
- un joueur « libre » à qui le fichier impose une cible, s'il porte le ballon, choisit quand même son geste : aucune situation du dépôt n'est dans ce cas ;
- `./simu match --graine 42 --moteur factice` (sans `--scenario essai`) répond `Scénario inconnu : « base » (écrit dans donnees/par-defaut.json).`, `Scénarios possibles pour le moteur factice : essai.` et `Exemple : ./simu match --graine 42 --moteur factice --scenario essai` : chaque moteur a ses propres scénarios.

### Ballon naturel (mission du 2026-12-11) : ce qui a changé et comment le voir

Le ballon obéit maintenant à la même physique, en jeu ou non : il freine fort quand il va vite et doucement quand il va lentement (trois valeurs `ballon.roulement_base`, `ballon.roulement_par_vitesse`, `ballon.air` remplacent `ballon.frottement`) ; quand il sort, il continue derrière la ligne jusqu'à la limite des abords (6 m, `hors_terrain.marge`) ou jusqu'au fond du filet (2 m, `hors_terrain.profondeur_filet`) ; un joueur va le chercher et le rapporte ; après un but, le gardien le renvoie au centre et l'engagement attend que chacun soit dans son camp, hors du rond central (`engagement.rayon_rond`).

Quoi lancer, quoi voir :

1. `./simu situation S24 --graine 1`, `./simu situation S27 --graine 1`, `./simu situation s27-engagement --graine 1` : les lignes du tableau plus haut.
2. `./simu match --graine 42`, puis `python3 ../specs/moteur-de-match/calculs/controle_ballon_naturel.py sorties/matchs/match-42.journal.jsonl` (une dizaine de secondes). Tu dois lire, depuis la retouche de la tâche 2.1e, `Score : A 19 - B 10. Tirs : 88 (cadrés 50, non cadrés 30, contrés 8). Pas joués : 42502.`, puis `mort -> mort      2.45 m` (le ballon mort ne saute jamais : son plus grand pas est le renvoi du gardien), `29 coups d'envoi après un but ; au pire 0 joueur dans le camp adverse et 0 adversaire dans le rond central`, et la dernière ligne `RÉSULTAT : aucun écart`. À la tâche 2.2b : A 6 - B 9, 63 tirs, 40671 pas, 15 coups d'envoi après un but. Le jour de la mission, le même match donnait A 33 - B 32, 148 tirs et 65 coups d'envoi après un but ; avant elle, A 31 - B 32 et 171 tirs.
3. Pour lire un journal de situation pas à pas : `python3 ../specs/moteur-de-match/calculs/lire_journal.py sorties/situations/s24-1.journal.jsonl`.

**Ce que la page ne montre pas encore** (la page n'a pas été modifiée par cette mission) : elle ne dessine que 3,15 m autour du terrain. Le ballon et le joueur qui va le chercher **disparaissent du dessin** au-delà, jusqu'à la limite des 6 m, puis reviennent ; les filets ne sont pas dessinés. Les positions, elles, sont bien dans le journal.

Toutes les empreintes n'ont pas changé : celles des quatre matchs et de 21 situations sur 55 ont changé ; les 34 situations où le ballon ne roule pas, ne sort pas et n'est pas passé gardent la leur. Empreintes des matchs, avant la mission → aujourd'hui (après les tâches 2.1b, 2.1c et 2.1d, qui les ont changées à leur tour) : graine 1 `a5f6.65e2.3a67` → `fb18.9229.02b1` ; graine 42 `2aa2.640e.cc02` → `2244.d78b.932c` ; graine 43 `ba3d.95b0.56fc` → `f331.0d04.e0d9` ; graine 2026 `49a2.628d.905d` → `fbd4.ca91.21c2`.

### Attendre ou attaquer un ballon en l'air (tâches 2.1c et 2.1d, 2026-12-11) : ce qui a changé et comment le voir

Avant la tâche 2.1c, un joueur qui courait vers le point où un ballon en l'air allait retomber y arrivait toujours lancé : quand il y était trop tôt, il le dépassait, faisait demi-tour et recommençait, au lieu d'y attendre. La tâche 2.1c l'a fait **toujours** freiner et se poser sur le point ; mais un joueur qui arrivait juste à temps freinait aussi, et manquait le ballon. Depuis la tâche 2.1d (choix de Raphaël, option B), **il choisit une fois, au moment où il part vers le point** :

- s'il estime y arriver **avant le ballon** (ou en même temps), il **l'attend** : il freine en arrivant, se pose sur le point et y reste, à l'arrêt ;
- sinon, il **l'attaque** : il court sans préparer d'arrêt, comme vers un ballon qui roule.

Il ne change pas d'avis en route ; il choisit de nouveau seulement si le ballon prend une autre trajectoire ou rebondit. Pour un ballon **au sol**, voir la section suivante (tâche 2.1e). Qui court, vers quel point et à partir de quand n'a pas changé.

Quoi lancer, quoi voir :

1. `./simu verifier` : la dernière ligne est `RÉSULTAT : TOUS LES TESTS PASSENT (2639 sur 2639).` (2538 avant le lot 15, 2532 avant le lot 14b, 2471 avant le lot 14, 2426 avant le lot 13, 2285 avant le lot « jeu ouvert », 1149 à la tâche 2.2g, 1048 avant la tâche 2.2g, 1030 à la tâche 2.2, étape 3, 998 à la tâche 2.2 « usure », 987 avant la tâche 2.2 « usure », 977 à la tâche 2.2b, 965 à la tâche 2.2a2, 942 à la tâche 2.1d). Les tests qui portent « tâche 2.1c » dans leur nom montrent un joueur qui attend : à 2,69 m du point de chute, il part au pas 4, freine à partir du pas 12, est posé sur le point au pas 16 et n'en bouge plus (le calcul `../specs/moteur-de-match/calculs/chute_lobee.py`, section 1). Ceux qui portent « variante du 2026-12-11 » montrent le choix : sur un centre, un joueur à 6 m du point attaque et contrôle le ballon au pas 18, un joueur à 4 m attend et le contrôle au pas 17 (même calcul, section 4).
2. (Jusqu'à la tâche 2.2a2.) `./simu situation s14-longue --graine 1` donnait `Empreinte : 06e3.fc39.ded4` : le 10 bleu recevait le dégagement **en pleine course** et le contrôlait au `pas 231`. Depuis la tâche 2.2a2, un défenseur sort sur chaque porteur et cette suite n'a plus lieu : l'empreinte était `1167.346f.9b27`, puis `fc7c.f6fa.b602` à la tâche 2.2b, puis `7773.10e8.d3b5` à la tâche 2.1e, puis `1d16.9f10.8c5f` depuis sa retouche, et elle est `09d5.fd21.fb8f` depuis la tâche 2.2, étape 3 ; la course vers un ballon en l'air reste prouvée par les tests « tâche 2.1c » et « variante du 2026-12-11 ».
3. `./simu situation S28 --graine 1` : `Empreinte : d685.b1a1.573c` depuis la tâche 2.1e (`61c2.2286.bc15` à la tâche 2.2b, `d0e8.c2ac.2b2b` avant ; voir la ligne de `S28` plus haut).
4. `./simu match --graine 42` : `Empreinte : 2de9.f32a.3305` depuis la retouche de la tâche 2.1e (`f325.cc4c.2559` à sa première version, `7964.a4e2.508c` à la tâche 2.2b, `5b0f.ac0e.8649` à la tâche 2.2a2, `2244.d78b.932c` à la tâche 2.1d ; voir plus haut).

Les empreintes : en graine 1, `s14-courte`, `s14-longue` et `s28`, les seules situations où un joueur court vers un ballon en l'air depuis assez loin, ont retrouvé celles d'avant la tâche 2.1c (`4a6a.ddb3.8a01`, `06e3.fc39.ded4`, `d0e8.c2ac.2b2b`) : chaque joueur y attaque le ballon. Les 53 autres situations gardent la leur. Les quatre matchs ont une troisième empreinte, ni celle d'avant la tâche 2.1c ni celle de la tâche 2.1c : on y voit des joueurs qui attendent et d'autres qui attaquent. C'est aussi le cas de `s14-courte` et `s14-longue` sur d'autres graines (tableau plus haut).

Ce qu'il faut savoir :

- **Aucune situation ne montre encore un joueur posé qui attend longtemps le ballon** : celle qui le fera (S35, avec un gardien) arrive avec la tâche 2.4. D'ici là, ce sont les tests qui le prouvent.
- **Ce qu'il estime.** Aux tâches 2.1c et 2.1d : le temps qu'il lui faudrait en partant arrêté, comparé au temps de vol qui reste au ballon. **Depuis la tâche 2.1e**, la même estimation que pour un ballon au sol (section suivante) : sa course rejouée avec sa vitesse du moment, en freinant, plus un dixième de seconde de marge. Il n'attend que s'il peut freiner et être là à temps.
- **Un détail invisible.** Le point de chute est recalculé à chaque pas et son dernier chiffre bouge par arrondi (moins d'un millième de milliardième de mètre). Le joueur posé le suit : dans la page et dans le journal, écrits au centimètre, il est immobile. Son choix, lui, ne bouge pas pour autant.

### Attendre ou attaquer un ballon au sol (tâche 2.1e, 2026-12-12) : ce qui a changé et comment le voir

Raphaël trouvait que le receveur d'une passe au sol la dépassait souvent : il arrivait lancé à son point, trop tôt, le passait, et le ballon filait derrière lui. Son choix : « même règle que le ballon long ». Depuis la tâche 2.1e :

- **Le joueur compte sa vitesse du moment.** Pour savoir où il peut prendre le ballon, il rejoue sa course pas à pas (accélération, virage, freinage), au lieu de supposer qu'il part arrêté. **Depuis la retouche du même jour**, il ne se demande plus « quand est-ce que j'entre près du point ? » mais « où serai-je quand le ballon y passera ? » : un joueur tout près du point mais lancé dans l'autre sens ne compte plus comme déjà arrivé. Le point qu'il vise est le premier de la trajectoire où il peut être au moment où le ballon y passe, en courant ou en freinant.
- **Il choisit une fois, comme pour un ballon long.** S'il peut y être posé, en freinant, au moins un dixième de seconde avant le ballon et y rester (`chasse.marge_attente`, 0,1 s, valeur de `donnees/reglages/agents.json`), il **l'attend** : il ralentit et se pose sur la trajectoire. Sinon il **l'attaque** : il court sans préparer d'arrêt. S'il ne peut y être qu'en freinant, sans avance, il attend aussi (cas rare).
- **Un ballon arrêté** est une cible fixe : le joueur y va en freinant, il n'arrive plus lancé dessus.
- **S'il se voit en retard** sur son point, il en cherche un autre au même instant. Ce « filet » ne devrait jamais servir : sur le lot de 100 matchs, il n'a servi **aucune fois** depuis la retouche (environ 98 fois par match avant).

Quoi lancer, quoi voir :

1. `./simu situation S22 --graine 1` : `Empreinte : d37d.c7fe.fd9b` depuis la tâche 2.3c (le carré 6 tacle le 10 au pas 18) ; `c3e9.0c67.ed17` depuis la tâche 2.2h (`b0cd.3a73.0dc7` à la tâche 2.2g ; `7285.c5c9.543b` à la tâche 2.2e : même scène, la ligne `controle` porte sept champs de plus) (le carré jaune 6 ne coupe plus la passe : voir « Le temps de réaction » plus bas). Avant : `4888.b2af.5ab8` (`09ca.8318.ad35` avant 2.1e ; la retouche ne l'a pas changée) : le carré jaune 6 ralentissait en approchant de la passe et se posait au bord de la trajectoire ; il la coupait au pas 9. Les tests « R57 (variante 2.1e) » rejouent ce cas avec l'ancienne réaction.
2. `./simu rejouer --graine 42`, puis tire la barre vers `01:19` : le carré jaune 10 passe au sol vers le carré jaune 11. Le 11 **attend** : il ralentit de 3,4 à 0,2 m/s, se pose, et contrôle à `01:21` (`controle · Équipe B n° 11 → reussi`). Puis vers `02:10` : le rond bleu 5 passe au sol vers le rond bleu 9, qui **attaque** : il accélère de 4,7 à 6,2 m/s et prend le ballon en pleine course à `02:11`.
3. `./simu verifier` : les tests dont le nom commence par « R57 (variante 2.1e) » ou « R57 (retouche du 2026-12-12) » rejouent les cas du calcul `../specs/moteur-de-match/calculs/course_sol.py`.
4. `./simu lot --matchs 100` affiche, après le tableau, les **compteurs de la course au ballon** (choix « attend » et « attaque » par motif, et le filet) ; ils sont aussi dans `sorties/lots/lot-agents-tous-graines-1-a-100/compteurs-course-au-ballon.txt`. Ils ne viennent pas du journal et ne comptent dans aucun verdict. La dernière ligne doit dire `filet « en retard » : 0 déclenchements`.

Les empreintes : à la première version, 12 situations sur 63 et les quatre matchs ont changé ; à la retouche, 4 situations de plus (`S24`, `S26`, `s14-courte`, `s14-longue` : un joueur de la suite prend un autre point) et les quatre matchs. `S22`, `S23` et `S28` gardent celle de la première version.

Ce qu'il faut savoir :

- **Combien attendent, combien attaquent.** Sur le lot de 100 matchs (1 300 matchs), par match : receveurs d'une passe au sol, 545 « attend » et 205 « attaque » ; défenseurs qui coupent une passe au sol, 417 « attend » et 6 300 « attaque » (chaque défenseur qui peut atteindre un point de la passe, même loin, y court et choisit) ; ballon libre au sol, 0,2 et 53.
- **Le match de la graine 42 a changé** : 29 buts (40 à la première version de 2.1e, 15 avant), 88 tirs (118, 63 avant). Rien n'a été réglé pour le corriger : c'est signalé à l'Équilibrage et à la Qualité.
- **Le calcul est plus lent** : le lot de 100 matchs a pris 38 min 45 s, au lieu de 23 minutes à la première version et 10 avant 2.1e, sur la machine de test.

### `s29`, `s29-loin`, `s30-pressing-1`, `s30-coupe` : le défenseur désigné (tâche 2.2a2)

Dans l'équipe qui n'a pas le ballon, **un seul joueur sort sur le porteur** : celui qui l'atteindrait le plus vite, à condition que le porteur soit à sa portée (8 m au cran 3 du curseur `effort_pressing`, 4 m au cran 1, 12 m au cran 5). Il choisit une fois sur trois options, et le dit par son motif : **cadrer** (se tenir 2 m devant le porteur, entre lui et son but : `Motif : cadrage`), **couper une passe** (se mettre sur la ligne entre le porteur et le partenaire le plus dangereux : `Motif : coupe_ligne`) ou **presser** (aller sur le porteur : `Motif : pressing`). Ce choix est revu toutes les demi-secondes ; entre deux, il suit le porteur. Les autres joueurs gardent leur place. Il n'y a pas encore de tacle (tâche 2.3c) : un défenseur qui presse vient au contact et y reste.

| Commande | Empreinte | Ce que tu dois voir dans la page |
|---|---|---|
| `./simu situation s29 --graine 1` | `9b11.1465.fd9d` | Le rond bleu 7 avance vers la droite avec le ballon, à 2 m/s. Le carré jaune 4 (contour clair, `Motif : cadrage` dès `00:00`) vient à sa rencontre, s'approche à moins d'un mètre (au plus près au `pas 17` : 0,55 m), puis **recule avec lui** en restant devant lui, entre lui et le but jaune, à 1,78 m à la fin (`pas 60`). **Il ne tacle jamais** : depuis la tâche 2.3c, l'équipe jaune joue avec l'agressivité au cran 1 (tactique `base-442-agressivite-1`, comme le demande la spécification), et sa chance estimée (0,633 au plus) reste sous le seuil de 0,70. Terminal : `60 pas simulés, 3 événements.` |
| `./simu situation s29-loin --graine 1` | `1de7.20da.c423` (`6491.1923.6f84` avant R115) ; avec la retouche du va-et-vient de R115 allumée (tour 2, éteinte par défaut depuis le 2026-12-15 : voir « Le va-et-vient de celui qui sort ») : `fee4.7e2c.04c1` | Le même porteur, mais le carré 4 commence 9 m plus loin, à 13,8 m du porteur. **Depuis R115 (2026-12-15)**, le 4 ne regarde plus seulement où est le porteur, mais où il sera : le 7 vient vers lui à 2 m/s, et le 4 peut être devant lui, côté but, par une course de moins de 8 m. Il **sort dès le pas 6** (`00:00`, `Motif : cadrage`) et va à sa rencontre ; au pas 27 il tacle et le manque (`duel`, `defenseur_elimine`, il reste planté, `Motif : elimine`). Avant R115, le porteur n'arrivait jamais à 8 m de lui, le 4 ne bougeait pas (`Motif : placement`), et ils finissaient à 9 m l'un de l'autre. Terminal : `30 pas simulés, 4 événements.` (3 avant R115) |
| `./simu situation s30-pressing-1 --graine 1` | `16d1.1bdd.5819` | Le rond 7, immobile avec le ballon ; le carré 4 juste devant lui, à 2 m, curseur `effort_pressing` au cran 1. Il **cadre et ne bouge pas** : `Motif : cadrage` pendant toute la situation, en `(4,50 ; 0,00)`. Au cran 5, il presse et tacle : `s30-pressing-5`, plus bas (« Tacler, dribbler, retourner »). Terminal : `40 pas simulés, 3 événements.` |
| `./simu situation s30-coupe --graine 1` | `a54e.74d5.1e17` | Le rond 7 avec le ballon, le rond 10 seul plus loin à droite, le carré 4 un peu au-dessus de la ligne qui les relie. Le 4 **descend se mettre sur cette ligne**, `Motif : coupe_ligne`, et s'y pose au `pas 14` en `(9,50 ; 0,00)`. Terminal : `40 pas simulés, 3 événements.` |

Ce qu'il faut savoir :

- **Dans un match** (`./simu rejouer --graine 42`), dès `00:01` un joueur jaune sort sur le porteur bleu (`Motif : cadrage`) au lieu de le laisser avancer. Tout au long du match, un joueur de l'équipe sans ballon porte presque toujours l'un des trois motifs. À la tâche 2.2a2, le match de la graine 42 avait 23 buts (6 à 17) au lieu de 65 ; à la tâche 2.2b, 15 (6 à 9), mi-temps au `pas 21042` ; depuis la tâche 2.1e, 40 (20 à 20), mi-temps au `pas 22040`.
- **Les situations où un défenseur libre fait face à un porteur ont changé d'empreinte** à la tâche 2.2a2 : `S14` (les deux), `S22`, `S24`, `S26`, `S27`, `s27-engagement` (voir leurs lignes plus haut : ce qu'elles montrent jusqu'ici n'a pas changé, la suite si). Les empreintes de ce tableau-ci n'ont pas changé à la tâche 2.2b : aucun adversaire à marquer, personne pour couvrir.
- **Le hasard ne joue pas** : qui sort et ce qu'il choisit sont des calculs. `s29`, `s29-loin`, `s30-pressing-1` et `s30-coupe` donnent la même empreinte avec toute graine.
- **Les chiffres viennent de la spécification**, recalculés pas à pas par `../specs/moteur-de-match/calculs/defense.py` (sections 1 et 2) : `python3 ../specs/moteur-de-match/calculs/defense.py` affiche `CONFORME` sur ces lignes.

### `s36`, `s37-serrage-1`, `s37-serrage-5`, `s38` : la ligne, le marquage, la couverture (tâche 2.2b)

Trois corrections s'ajoutent à la place de chaque joueur de l'équipe qui n'a pas le ballon, dans cet ordre :

- **la ligne s'aligne** : les quatre défenseurs se mettent à la hauteur de leur meneur (le 2 dans `base-442`) : `Motif : alignement` pour ceux qui ont bougé ;
- **on marque** : un joueur qui a un adversaire (pas le porteur) à 8 m ou moins de sa place fait une partie du chemin vers un point à 2 m de cet adversaire, côté de son propre but : `Motif : marquage`. La part dépend du curseur `serrage_marquage` du rôle défense : rien au cran 1, 0,3 au cran 3, 0,6 au cran 5. Un défenseur de la ligne ne glisse qu'en largeur, pour que la ligne reste droite ;
- **on couvre** : quand un joueur sort sur le porteur, son partenaire le plus proche de la place qu'il a quittée fait la moitié du chemin vers elle : `Motif : couverture`.

Le motif affiché est celui de la dernière correction qui a vraiment déplacé le joueur ; s'il n'a pas bougé, `placement`.

| Commande | Empreinte | Ce que tu dois voir dans la page |
|---|---|---|
| `./simu situation S36 --graine 1` | `3dbb.9be5.cce1` | Voir la ligne de `S36` plus haut : les quatre défenseurs bleus sur une même verticale, `x = -19,63`. Rien ne bouge. Terminal : `100 pas simulés, 3 événements.` |
| `./simu situation s37-serrage-1 --graine 1` | `21a4.03c9.9671` | Le rond bleu 7 et, juste à sa gauche, le carré jaune 10, immobile ; le porteur jaune 8 est loin, en haut à droite. Curseur `serrage_marquage` du 7 au cran 1 : **le 7 ne bouge pas**, `(-12,50 ; 0,00)`, `Motif : placement`. Terminal : `40 pas simulés, 3 événements.` |
| `./simu situation s37-serrage-5 --graine 1` | `8ec6.3353.4794` | La même scène, curseur au cran 5 : **le 7 va se coller au 10**, entre lui et le but bleu, `Motif : marquage`, et s'arrête au `pas 16` en `(-15,49 ; -2,27)`. Terminal : `40 pas simulés, 3 événements.` |
| `./simu situation S38 --graine 1` | `4813.b639.2ec6` | Le carré jaune 9 avec le ballon, immobile ; deux ronds bleus, le 7 devant lui et le 8 plus bas. Le 7 sort sur le porteur (`Motif : cadrage`) et s'arrête au `pas 14` en `(-9,50 ; 0,00)`, 2 m devant lui. Le 8 (contour clair) **glisse vers la place que le 7 a quittée**, `Motif : couverture`, et s'arrête à mi-chemin au `pas 18`, en `(-12,50 ; 5,00)`. Terminal : `40 pas simulés, 3 événements.` |

Ce qu'il faut savoir :

- **Les positions de la page** : `x = u − 52,5` et `y = −v`. La spécification écrit S37 en (37,01 ; 2,27) et S38 en (43 ; 0) et (40 ; −5) : ce sont les positions de la page, en `u` et `v`.
- **Le hasard ne joue pas** : ces trois corrections sont des calculs. Ces situations donnent la même empreinte avec toute graine.
- **Les chiffres viennent de la spécification**, recalculés par `../specs/moteur-de-match/calculs/defense-sortie.txt`, section 7 (S36 : u = 32,875 ; S37 : (37,01 ; 2,27), posé au pas 16 ; S38 : posés aux pas 14 et 18).
- **Ce qui a changé ailleurs** : `s04` à `s06` et `S36` (les centraux sont maintenant alignés), `S14` (les deux), `S24`, `S26`, `s27-engagement`, `S28` (les jaunes ou les bleus marquent et couvrent ; les événements de `S26`, `s27-engagement` et `S28` sont les mêmes, `S24` joue sa touche trois dixièmes plus tôt) et les quatre matchs. Les autres situations gardent leur empreinte.
- **Deux joueurs peuvent marquer le même adversaire** : rien ne les répartit encore (étape 4).
- **Pendant un ballon mort**, l'alignement et le marquage continuent, mais personne ne sort sur le porteur, donc personne ne couvre.

### Un seul défenseur au ballon (tâche 2.2, étape 3, 2026-12-12) : ce qui a changé et comment le voir

Deux règles du vrai football (spécification, sous R57 « Au plus k adversaires » et sous R58 « Contact d'un joueur surpris » ; points 42 et 43) :

- **Un seul défenseur part couper une passe au sol** (`chasse.k_interception` = 1, choisi par Raphaël) : le premier que le ballon atteint, et seulement s'il y arrive **avant le receveur**. Les autres gardent leur place, leur marquage, leur alignement. Avant, presque tout le bloc courait vers chaque passe.
- **Un joueur collé au passeur ne coupe plus que la passe jouée dans ses jambes** (`controle.rayon_surpris` = 0,4 m) : tant que sa réaction n'est pas écoulée (0,3 s à 50 d'anticipation à cette tâche ; 0,7 s depuis la tâche 2.2e), il ne touche le ballon que s'il passe à 40 cm de lui, au lieu d'1 m.

**À regarder** (`./simu rejouer --graine 42`, puis tirer la barre) :

```
Commande pour rejouer le match de la graine 42 : ./simu rejouer --graine 42
Minute à regarder : 00:34 (pas 345 à 361)
Ce qu'on doit voir : le rond bleu 5 joue une touche au sol vers le rond 10. Au pas 348, un seul carré jaune, le 4,
  part vers le ballon (Motif : interception) ; les autres restent en marquage, placement ou alignement : le bloc
  garde sa forme. Le 4 touche le ballon au pas 361 et rate son contrôle (controle · Équipe B n° 4 → rate,
  passe · Équipe A n° 5 → contree).

Minute à regarder : 07:23 (pas 4431 à 4437)
Ce qu'on doit voir : le rond bleu 6 a le ballon, le carré jaune 5 est collé à lui (à 0,94 m, Motif : cadrage).
  Le 6 passe au sol vers le rond 10, à côté du carré 5 (74° de l'axe de la passe) : le 5 ne la touche pas,
  le 10 la contrôle au pas 4437 (passe · Équipe A n° 6 → recue). Avant cette tâche, le 5 l'aurait touchée au premier pas.
```

Pour trouver d'autres moments du même genre, depuis la racine du dépôt, après `./simu match --graine 42` : `python3 specs/moteur-de-match/calculs/moments_joueurs_au_ballon.py jeu/sorties/matchs/match-42.journal.jsonl`.

**Les compteurs du lot** (`./simu lot --matchs 100`, à la suite des compteurs de la course au ballon) mesurent ces comportements. Ce sont des constats, comparés à des repères réels, jamais des cibles. Sur les 1 300 matchs, avant (règle d'avant : `chasse.k_interception` = 10, sans filtre, `controle.rayon_surpris` = 1,0) puis après :

| Compteur | Avant | Après | Repère réel |
|---|---|---|---|
| Adversaires envoyés vers une passe au sol (moyenne par passe) | 6,03 | 0,26 | un seul défenseur part au ballon |
| Le plus grand nombre envoyé au même pas | 10 | 1 | 1 |
| Passes touchées par un adversaire dans les 0,4 s (toutes) | 42,2 % | 9,9 % | environ 3 % (une source, « à vérifier ») |
| dont passes au sol | 28,8 % | 4,4 % | |
| dont passes lobées | 70,0 % | 27,5 % | |
| Tirs dans les 10 s pour 100 passes au sol reçues après une coupe ratée | 14,7 | 7,4 | aucun |
| Tirs par match (ligne ETA3) | 103,20 | 110,75 | 23 à 28 |

Ce qu'il faut savoir :

- **Le test de non-régression** : avec `chasse.k_interception` = 10, le filtre « avant le receveur » éteint et `controle.rayon_surpris` = 1,0, les 65 situations et les quatre matchs retrouvent leur empreinte d'avant (`tests/references/empreintes-avant-joueurs-au-ballon.json`). Le filtre n'a pas de réglage (c'est une règle) : seul un test peut l'éteindre.
- **Ce qui a changé ailleurs** : `S14` (les deux), `S24`, `S26`, `S27`, `s27-engagement`, `S43` et les quatre matchs. Les autres situations gardent leur empreinte.
- **Le lot est plus lent** (voir « Combien de temps », plus bas). Cause probable, pas encore mesurée : un défenseur qui n'est pas envoyé au ballon recherche son point d'accès à chaque pas, au lieu de le garder pendant sa course.

### Le temps de réaction (tâche 2.2e, 2026-12-13) : ce qui a changé et comment le voir

Un vrai joueur ne part vers une passe qu'après l'avoir vue partir : il lui faut 0,65 à 0,75 s (fiche `../recherche/tactique/03-passes-coupees-en-route.md`, repère 1). Le moteur donnait 0,3 s à tous nos joueurs (anticipation 50), et 0 s à un joueur d'anticipation 100. Depuis la tâche 2.2e (spécification, sous R57, « Le temps de réaction ») :

- **La réaction vaut 0,7 s à anticipation 50**, 0,8 s à 0 et 0,6 s à 100 : `anticipation.reaction_moyenne` (0,7 s, sourcée) plus ou moins `anticipation.reaction_ecart` (0,1 s, **sans source**, point 44, à valider par Raphaël), valeurs de `donnees/reglages/agents.json`. `anticipation.reaction_max` n'existe plus. En pas d'un dixième de seconde : 8, 7 ou 6 pas.
- **Elle compte partout où l'ancienne comptait** : pour partir vers une passe, un ballon dévié ou un contrôle raté (R57), pour le joueur « surpris » qui ne touche que le ballon passé dans ses jambes (R58 : 7 pas au lieu de 3, et un joueur d'anticipation 100 n'est plus « jamais surpris »), et pour classer les candidats au défenseur désigné (R75 : tant que tous ont 50, le choix ne change pas).

**À regarder** :

```
Commande pour rejouer le match de la graine 42 : ./simu rejouer --graine 42
Minute à regarder : 00:31 (pas 316 à 325)
Ce qu'on doit voir : le rond bleu 6 passe au sol vers le rond 10 (pas 316). Pendant sept dixièmes de seconde (pas 316 à 322),
  le carré jaune 8 continue son placement (Motif : placement) sans aller vers le ballon ; au pas 323 il part
  vers la ligne (Motif : interception) et prend le ballon au pas 325 (passe · Équipe A n° 6 → interceptee).
```

Sur tout le match 42, les 291 passes au sol vers lesquelles un adversaire part le voient partir **exactement 7 pas** après la frappe, jamais avant (calcul fait sur le journal, tâche 2.2e).

Ce qu'il faut savoir :

- **Le test de non-régression** : avec `anticipation.reaction_moyenne` = `anticipation.reaction_ecart` = 0,3 (l'ancienne formule), les 65 situations et les quatre matchs retrouvent leur empreinte d'avant (`tests/references/empreintes-avant-reaction.json`). Les tests qui éprouvent un autre mécanisme (freinage, attendre ou attaquer, touche) gardent l'ancienne réaction dans leur copie des données ; leur nom ne change pas, un commentaire le dit.
- **Ce qui a changé ailleurs** : 22 situations sur 65 (`s03-b`, `s11`, `s12` (les deux), `s13-risque-5`, `s14` (les deux), `s15-vision-90`, `s19` (les deux), `s21`, `S22`, `S23`, `S24`, `S25`, `s25-passe`, `S26`, `S27`, `s27-engagement`, `S28`, `s41`, `s43` ; nouvelles empreintes dans les tableaux plus haut, l'ancienne entre parenthèses), les quatre matchs et l'empreinte des réglages (`63a4.664c.78f6`). Dans `S22`, le carré jaune 6 (anticipation 90) réagit en 0,62 s au lieu de 0,06 s : il ne coupe plus la passe au pas 9. Dans `S23`, le rond 10 n'a pas encore bougé quand le ballon lui arrive (u = 60,00 au lieu de 59,95).
- **Signal, pas cible** (match 42, programme `../specs/moteur-de-match/calculs/passes_coupees.py`) : 436 passes coupées par l'adversaire, dont 102 au départ et 334 en route (454, 133 et 321 avant). Le nombre de coupes en route ne baisse pas : la réaction seule n'explique pas ces coupes.

### La ligne lue au temps (tâche 2.2f, 2026-12-13) : ce qui a changé et comment le voir

Un vrai passeur choisit une ligne qu'aucun défenseur ne peut atteindre à temps, ou il renonce : il compare, pour chaque adversaire, le temps qu'il lui faut pour y être (réaction + course) au temps que met le ballon (fiche `../recherche/tactique/03-passes-coupees-en-route.md`, repère 3). Le moteur ne regardait que la distance des adversaires à la ligne (moins de 3 m : ligne en partie fermée), sans savoir quand le ballon passe ni qui peut y être. Depuis la tâche 2.2f (spécification, sous R38, « La ligne lue au temps ») :

- **Pour chaque adversaire, le passeur compte son retard** sur le ballon, le long de la trajectoire prévue de la passe (la même que celle que la Physique fait rouler) : sa réaction (0,7 s à anticipation 50) plus sa course, moins le temps du ballon. À l'arrivée, il compte aussi la distance de l'adversaire au partenaire visé (le marqueur qui le suit).
- **La ligne est fermée** si un adversaire est à l'heure ou en avance, ou s'il est « dans les jambes » du ballon (à 0,4 m de la ligne ou moins) ; **ouverte** s'il a au moins `passe.marge_ligne` de retard (0,3 s, nouvelle valeur de `donnees/reglages/agents.json`, **sans source**, point 45, à valider par Raphaël) ; entre les deux, en partie.
- **Ce que ça change** : un adversaire à 1 ou 2 m du milieu d'une passe de 15 à 20 m ne la ferme plus (le ballon y passe pendant sa réaction) ; un marqueur à moins de 2 ou 3 m du receveur la ferme. Une passe plus courte, ou plus appuyée (`passe.vitesse_arrivee` plus grand), est jugée plus sûre. Les passes lobées ne changent pas.
- `passe.couloir_ouvert` reste dans le fichier : le placement sans ballon (R27) le lit toujours ; le porteur ne le lit plus.

**À regarder** :

```
Commande pour rejouer le match de la graine 42 : ./simu rejouer --graine 42
Minute à regarder : 01:02 (pas 622 à 636)
Ce qu'on doit voir : le carré jaune 8 passe au sol vers le carré 11, à 15 m (pas 622). Le rond bleu 7 (Motif : marquage)
  est à 1 m de la ligne, à mi-chemin : la règle d'avant aurait jugé la ligne à moitié fermée. Le ballon passe devant
  lui aux pas 628 et 629, pendant sa réaction : il ne le touche pas, et le carré 11 contrôle au pas 636
  (passe · Équipe B n° 8 → recue).
```

Deux situations le montrent aussi : `s20-adversaire` (le 7, un carré jaune 1 m devant lui, passe en retrait au 4 au lieu de partir en biais) et `s12-qualite-90` (le carré jaune 4 a été rapproché à 1,15 m de la ligne vers le 11 pour qu'elle reste fermée à 4,5 % ; le 7 passe toujours au 10).

Ce qu'il faut savoir :

- **Le test de non-régression** : avec la ligne lue à l'ancienne (un interrupteur réservé aux tests, `MoteurAgents.LigneDePasseALAncienne`, hors du fichier de réglages) et le carré jaune 4 de `s12` et `s13` remis à sa place d'avant, les 65 situations et les quatre matchs retrouvent leur empreinte d'avant (`tests/references/empreintes-avant-ligne.json`). Les tests de non-régression des tâches 2.2e et 2.2, étape 3, rejouent eux aussi l'ancienne ligne.
- **Ce qui a changé ailleurs** : 10 situations sur 65 en graine 1 (`s12` (les deux) et `s13` (les deux), où le carré jaune 4 a été déplacé ; `s14` (les deux), `s20-adversaire`, `S23`, `S28`, `s43`, où un choix de passe change ; nouvelles empreintes dans les tableaux plus haut, l'ancienne entre parenthèses), les quatre matchs et l'empreinte des réglages (`a47a.a789.85af`). `s11` et `s41` n'ont pas changé.
- **Signal, pas cible** (match 42 ; programmes `../specs/moteur-de-match/calculs/passes_coupees.py` et `tirs_du_match.py`) : 1 240 passes dont 1 039 au sol (1 176 et 928 avant) ; 344 coupées par l'adversaire, dont 93 au départ et 251 en route (436, 102 et 334 avant ; au sol, en route : 208 au lieu de 289) ; 85 tirs (95 avant) et 25 buts (37 avant). À la frappe d'une passe au sol, l'adversaire le plus proche de la ligne en est à 2,13 m en médiane (2,61 avant), et 8,6 % des passes vont à un partenaire qui a un adversaire à moins de 2 m (14,0 % avant) : le passeur se méfie du marqueur du receveur, plus de l'adversaire posé au milieu.

### Le contrôle raté devient un geste (tâche 2.2g, 2026-12-13) : ce qui a changé et comment le voir

Un vrai joueur perd le ballon à son premier contact une fois sur 100 à 200 au sol, cinq fois plus sur un ballon en l'air (fiche `../recherche/statistiques/04-passes-controles-choix.md`). Le moteur ratait au mieux un contrôle sur vingt, près d'un sur trois dès que le ballon venait d'un adversaire, et le ballon raté sautait à 2 m dans une direction au hasard, à l'arrêt. La règle est récrite (spécification, sous R59, « Le contrôle raté devient un geste ») :

- **Quatre causes font rater** : le ballon en l'air, le ballon rapide (au-dessus de 14 m/s), la pression d'un adversaire, et la surprise (le ballon arrive avant que la réaction du joueur soit écoulée ; le partenaire visé n'est jamais surpris). Un contrôle facile est raté 5 fois sur 1 000. Un ballon à l'arrêt se prend sans tirage.
- **Le défenseur qui a lu la passe et s'est posé n'est plus puni** : le malus de 0,25 pour un ballon venu de l'adversaire est retiré. Seul le joueur touché avant d'avoir réagi rate souvent (une fois sur deux à bout portant) : c'est un contre.
- **Le ballon raté roule** : il garde 0,3 fois sa vitesse et sa direction, à 30 degrés près. Il file devant le joueur, qui court après.
- **La ligne `controle` du journal dit pourquoi** : `vise`, `vitesse`, `hauteur`, `pression`, `surprise`, `chance_rate` et `cause` (`aucune`, `hauteur`, `vitesse`, `pression`, `surprise`).

Ce que tu peux vérifier :

1. `./simu banc controle` (une vingtaine de secondes). Tu dois lire :

```
Banc d'essai du contrôle (R59) : la même passe, sans erreur, jouée sur les graines 1 à 1000 dans cinq situations.
Une seule cause de raté change d'une situation à l'autre. Les nombres sont des repères de lecture, pas des cibles.

Situation            Cause du titre   Contrôles   Ratés  Pour mille  Cause des ratés    Vitesse au contact  Ballon raté, 6 pas  Repris par le fautif
S44 banc-reference   aucune                1000       6         6,0  aucune                      10,27 m/s              1,50 m                     4
S45 banc-rapide      vitesse               1000      19        19,0  vitesse                     21,45 m/s              3,53 m                     0
S46 banc-haut        hauteur               1000      26        26,0  hauteur                     15,00 m/s              2,47 m                     0
S47 banc-presse      pression              1000      18        18,0  pression                    10,27 m/s              1,59 m                     6
S48 banc-surpris     surprise              1000     525       525,0  surprise                    15,24 m/s              2,51 m                     0

SENS : conforme. La référence (S44) a le moins de ratés (6) ; chacune des quatre autres en a au moins autant.
CAUSES : conforme. Dans chaque situation, la cause la plus fréquente des ratés est celle du titre.
BALLON RATÉ : conforme. Aucun ballon raté n'est reparti en arrière : il continue devant le joueur, ralenti et dévié.
```

   La ligne de référence a le moins de ratés, chacune des quatre autres en a davantage, et la cause affichée est celle du titre. Si une des trois lignes du bas dit `ÉCART`, donne le tableau au CEO. Les nombres attendus par le calcul (`../specs/moteur-de-match/calculs/controle_rate-sortie.txt`, partie 5) : 5, 14, 31, 12 et 509 sur 1 000, à quelques unités près ; ce sont des repères, pas des seuils.
2. `./simu situation s23 --graine 1` : `Empreinte : 683d.b46b.90bb`. Tire la barre du temps : à `00:00` le 10 bleu rate son contrôle, le ballon file devant lui en biais au lieu de sauter à 2 m de côté ; il court après et le reprend à `00:02` (pas 29).
3. Chaque situation du banc se regarde aussi seule : `./simu situation s48 --graine 1` (`Empreinte : 652c.bbe0.aa20` depuis la tâche 2.3c, `19e1.78e6.07d1` avant ; le carré jaune 6, collé au passeur, est touché dans les jambes avant d'avoir réagi ; depuis la tâche 2.3c, son équipe joue avec l'agressivité au cran 1, tactique `base-442-rayon-1-agressivite-1`, pour qu'il ne tacle pas le passeur au pas même de la passe). Les quatre autres : `s44` `c57c.3684.dc14`, `s45` `228a.8f42.1ca8`, `s46` `3164.43d6.eff7`, `s47` `f965.c02c.f0d3` (`b9ad.b767.5887` avant la tâche 2.3c : après le contrôle, le 10 bleu tente un dribble au pas 15 ; le premier contrôle ne change pas) (avant la tâche 2.2h : `2bd0.eb66.d48d`, `9f06.77fb.c625`, `a8bf.1842.6e92`, `765a.6e01.3589`).
4. `./simu match --graine 42`, puis, depuis la racine du dépôt, `python3 specs/moteur-de-match/calculs/controles_du_match.py jeu/sorties/matchs/match-42.journal.jsonl`. Tu dois lire (ce sont des signaux, pas des cibles ; entre parenthèses, le même compte sur le journal d'avant la tâche) :

```
contrôles : 1696, dont ratés 75 sur 1696 (4,4 %)
réceptions ratées du partenaire visé (définition commune) : 17 sur 1379 (1,2 %)
  par cause : aucune 6, hauteur 10, pression 1
premier contact d'un partenaire non visé, raté : 2 sur 14 (14,3 %)
reprises de nature « interception », ratées : 56 sur 289 (19,4 %)
  surpris : 52 sur 168 (31,0 %)
  préparé : 4 sur 121 (3,3 %)
tirs : 155 (cadre 100, contre 1, non_cadre 54)
buts : 54 (A 27, B 27)
```

   Ce relevé est celui d'aujourd'hui (tâche 2.2h). À la tâche 2.2g, le même programme écrivait : 66 ratés sur 1 451 contrôles (4,5 %) ; réceptions ratées du visé 11 sur 900 (1,2 % ; aucune 2, hauteur 5, pression 4) ; reprises ratées 50 sur 507 (9,9 % ; surpris 42 sur 122, préparé 8 sur 385) ; 68 tirs, 25 buts. Avant la tâche 2.2g : 255 ratés sur 1 564 contrôles (16,3 %) ; réceptions ratées du visé 66 sur 876 (7,5 %) ; reprises ratées 147 sur 401 (36,7 %) ; 85 tirs, 25 buts. Les passes coupées en route (`python3 specs/moteur-de-match/calculs/passes_coupees.py jeu/sorties/matchs/match-42.journal.jsonl`), à la tâche 2.2g : `coupées par l'adversaire : 413, dont au départ 72 et en route 341` (avant : 344, dont 93 et 251 ; depuis la tâche 2.2h : 200, dont 99 et 101, voir « Le receveur visé n'attend pas »). **Elles montent** : le défenseur qui coupe une passe garde maintenant presque toujours le ballon, et le match compte plus de passes (1 336 au lieu de 1 240).

- **Deux écarts connus avec la spécification**, chiffrés dans celle-ci (« Relevé de la Technique ») : dans `s44` et `s47`, le receveur va au-devant du ballon et le touche à 10,27 m/s depuis la tâche 2.2h (9,76 à la tâche 2.2g ; le calcul, receveur immobile, dit 9,30) ; le carré jaune de `s47` est donc placé en (57,83 ; 0) depuis la tâche 2.2h ((59,5 ; 0) à la tâche 2.2g) et non en (61 ; 0), pour rester à 1 m de lui. Et un ballon lent raté repasse dans les pieds du fautif, qui le reprend six dixièmes de seconde plus tard (colonne `Repris par le fautif` : 4 fois sur 6 dans `s44`, 6 fois sur 18 dans `s47` depuis la tâche 2.2h ; à la tâche 2.2g : 5 fois sur 6 dans `s44`, 16 fois sur 18 dans `s47`) : à faire trancher par Raphaël (point 46 a).
- **Ce qui n'est pas fait** : la visionneuse n'écrit pas encore la cause en mots (« contrôle raté du 10 : ballon trop rapide ») ; la cause se lit dans le journal, champ `cause`.
- **Le test de non-régression** : avec le contrôle d'avant (un interrupteur réservé aux tests, `MoteurAgents.ControleALAncienne`, hors du fichier de réglages), les 65 situations d'avant et les quatre matchs retrouvent leur empreinte d'avant (`tests/references/empreintes-avant-controle.json`) : rien d'autre que le contrôle n'a changé.
- **Ce qui a changé ailleurs** : 14 situations sur 65 en graine 1 (`s03-b`, `s11`, `s13-risque-5`, `s14` (les deux), `s20-adversaire`, `S22`, `S23`, `S24`, `S25`, `S26`, `S27`, `s27-engagement`, `S28` : une ligne `controle` y est écrite, avec ses champs nouveaux), les quatre matchs, et l'empreinte des réglages (`d402.7984.8ac7` ; sept valeurs `controle.…` retirées, huit ajoutées : 199 valeurs). `./simu match --graine 18` affichait alors `Match joué : 42448 pas simulés, 5188 événements.` et `Empreinte : 64f1.6a65.7aeb` (depuis la tâche 2.2h : `45101 pas simulés, 5603 événements.` et `a665.fcd6.6545`).

### Le receveur visé n'attend pas (tâche 2.2h, 2026-12-13) : ce qui a changé et comment le voir

Un vrai receveur sait que la passe est pour lui : il vient au ballon (fiche `../recherche/tactique/02-comportements-defensifs.md`, repère « le receveur vient au ballon »). Depuis la tâche 2.2e, le moteur le faisait attendre 0,7 s comme tout le monde : il continuait son placement, s'écartait, et le ballon filait derrière lui. La règle (spécification, sous R57, « Le receveur visé n'attend pas ») :

- **Le partenaire visé par une passe part vers le ballon dès le pas qui suit la frappe** (`Motif : reception`), pour cette passe seulement. Dès que quelqu'un a touché le ballon, il retrouve sa réaction de 0,7 s comme les autres.
- **Tous les autres gardent leur réaction** : les adversaires, et aussi un partenaire qui n'est pas le visé (7 pas à 50 d'anticipation).
- Rien d'autre ne change. Le visé n'était déjà jamais « surpris » (R58) et n'avait déjà aucun manque de préparation (R59). Aucun réglage n'est ajouté.

Ce que tu peux vérifier :

```
Commande pour rejouer le match de la graine 42 : ./simu rejouer --graine 42
Minute à regarder : 01:27 (pas 872 à 884)
Ce qu'on doit voir : le rond bleu 10 passe au rond bleu 11. Dès le dixième de seconde suivant, le 11 quitte son placement (Motif : reception) et vient vers la ligne du ballon ; il le contrôle à 01:28 (pas 884). Avant cette tâche, un receveur visé gardait son placement sept dixièmes de seconde avant de partir (c'est ce que Raphaël avait vu à cette même minute sur le match d'alors).
```

1. (Relevé du jour de la tâche 2.2h ; depuis « protéger l'axe et le but », sa retouche du 14 puis la tâche 2.2i et sa correction, plus bas, ces deux matchs ont changé : `2b41.e54a.fa97` et `bdb3.d5a0.2942`.) `./simu match --graine 42` : `Match joué : 46008 pas simulés, 5644 événements.` et `Empreinte : 5bb6.6063.391a`. `./simu match --graine 18` : `Match joué : 45101 pas simulés, 5603 événements.` et `Empreinte : a665.fcd6.6545`.
2. `./simu situation s11 --graine 1` : `Empreinte : 38be.c2fc.755e`. Clique sur le rond bleu 10 pour lire son `Motif :` sous le terrain et tire la barre du temps : le 7 passe au pas 2, le 10 a `Motif : reception` dès le pas 3 (au pas 9 avant cette tâche) et contrôle au pas 11.
3. Après `./simu match --graine 42`, depuis la racine du dépôt : `python3 specs/moteur-de-match/calculs/passes_coupees.py jeu/sorties/matchs/match-42.journal.jsonl`. Tu dois lire (ce sont des signaux, pas des cibles) :

```
passes : 1596 (lobee 256, sol 1340)
coupées par l'adversaire : 200, dont au départ 99 et en route 101
  au départ : lobee 42, sol 57
  en route : lobee 42, sol 59
passes coupées qui ont un point visé, selon l'endroit du contact adverse (tâche 2.2h) :
  lobee : perdues derrière le receveur 20 (au départ 0, en route 20) ; vraies interceptions 64 (au départ 42, en route 22)
  sol : perdues derrière le receveur 6 (au départ 0, en route 6) ; vraies interceptions 110 (au départ 57, en route 53)
```

   Sur le journal d'avant la tâche (`bd6c.7c62.ec9c`), le même programme écrivait : `passes : 1336 (lobee 168, sol 1168)` ; `coupées par l'adversaire : 413, dont au départ 72 et en route 341` ; `sol : perdues derrière le receveur 157 (au départ 1, en route 156) ; vraies interceptions 196 (au départ 50, en route 146)` ; `lobee : perdues derrière le receveur 16 (au départ 0, en route 16) ; vraies interceptions 44 (au départ 21, en route 23)`. « Perdue derrière le receveur » : l'adversaire touche le ballon au-delà du point visé, mesuré le long de la droite du passeur au point visé ; ce compte est nouveau, écrit dans ce programme. Les autres compteurs du match 42 (contrôles, tirs, buts) sont au point 4 de la section « Le contrôle raté devient un geste », juste au-dessus.

- **À savoir, et à ne pas prendre pour une réussite** : sur le match 42, les passes au sol perdues derrière le receveur tombent de 157 à 6, mais **les tirs montent de 68 à 155 et les buts de 25 à 54** (27 à 27). C'est un signal anormal, pas un résultat voulu. Explication probable, pas encore vérifiée : les équipes perdent moins le ballon (1 596 passes au lieu de 1 336, 200 coupées au lieu de 413) et arrivent plus souvent devant un gardien qui est encore provisoire. Rien n'a été réglé pour le cacher ; c'est signalé à la Qualité et à l'Équilibrage.
- **Les situations du banc bougent** : le receveur de `s44`, `s45`, `s47` et de `S23` vient plus tôt au ballon et le touche plus près du passeur, donc un peu plus vite (10,27 m/s au lieu de 9,76 dans `s44` ; 21,45 au lieu de 21,33 dans `s45` et `S23`). Dans `s47`, le carré jaune 4 a été déplacé de (59,5 ; 0) en (57,83 ; 0) pour rester à 1 m du receveur (pression 0,75) ; dans `S23`, il n'a pas été déplacé : la pression y vaut 0,68 au lieu de 0,75, et le raté reste imposé par la situation.
- **Le test de non-régression** : avec le receveur visé à l'ancienne (un interrupteur réservé aux tests, `MoteurAgents.ReceveurViseALAncienne`, hors du fichier de réglages) et le carré jaune 4 de `s47` à sa place d'avant, les 70 situations et les matchs des graines 1, 42, 43, 2026 et 18 retrouvent leur empreinte d'avant (`tests/references/empreintes-avant-receveur.json`) : rien d'autre que l'attente du visé n'a changé.
- **Ce qui a changé ailleurs** : 23 situations sur 70 en graine 1 (`s03-b`, `s11`, `s12` (les deux), `s13-risque-5`, `s14` (les deux), `s15-vision-90`, `s19-centre-1`, `s20-adversaire`, `S22`, `S23`, `S24`, `S25`, `S26`, `S27`, `s27-engagement`, `S28`, `s41`, `s44`, `s45`, `s46`, `s47`) et tous les matchs. L'empreinte des réglages ne change pas (`d402.7984.8ac7`). Dans le tableau des situations, les empreintes sont à jour ; les descriptions de `S22`, `S23`, `S24`, `S26` et `S27` ont été relues sur leur journal ; **celles des autres situations changées n'ont été contrôlées que sur leur ligne `Terminal`, quand elles en ont une** (même nombre d'événements qu'avant), pas minute par minute.

### `s49`, `s50`, `s50-cran-3`, `s50-sans-axe`, `s51` : protéger l'axe et le but (R97 à R101, 2026-12-13)

Le défaut de départ : sur le match 42, 155 tirs sur 155 partaient sans un seul défenseur de champ entre le tireur et le but. Un vrai bloc, quand le ballon approche de sa surface, se met entre le ballon et le but (fiche `../recherche/tactique/04-proteger-l-axe.md`). Les règles (spécification, section J, « Protéger l'axe et le but ») :

- **La zone de danger (R97)** : le ballon est à 25 m ou moins du centre du but de l'équipe sans ballon. Les règles montent peu à peu sur les trois premiers mètres (de 25 à 22 m), sans à-coup.
- **Le défenseur qui sort se place côté but, un peu à l'intérieur (R98)** : `Motif : cadrage`. Il laisse le couloir, pas l'axe.
- **Le bloc se resserre (R99)** autour de la ligne ballon-but : chacun retire jusqu'à 30 % de son écart en largeur.
- **Deux fermeurs (R100)** : les deux joueurs les plus proches d'une ligne de tir (à 8 m ou moins) viennent s'y placer, chacun sur une moitié du but, sans reculer de plus de 1 m. `Motif : fermeture_axe` (nouveau).
- **Le couvreur (R101)** : un partenaire se place derrière celui qui sort, sur la ligne ballon-but, à 6 m du porteur. `Motif : couverture`.
- **Aucun réglage de l'éditeur tactique ne change ce comportement** : c'est une base commune aux deux équipes. Les dix valeurs `axe.…` d'`agents.json` (neuf le 13, plus `axe.part_prise` le 14) portent toutes la mention « SANS SOURCE » : ce sont des valeurs de départ, à régler plus tard (étape 2.6).

| Commande à copier | Empreinte (graine 1) | Ce que tu dois voir (coche la case « Cône du tir ») |
|---|---|---|
| `./simu situation S49 --graine 1` | `8abb.7bb0.b06c` | Un carré jaune (le 9) immobile avec le ballon, à droite de la surface bleue ; le rond bleu 4 part du côté et vient se poser **entre lui et le but**, à 2 m, vers `00:02` (pas 22). Panneau du rond bleu 4 : `Motif : cadrage`. Il est dans le triangle en pointillé |
| `./simu situation S50 --graine 1` | `e1aa.37c7.34ee` (`5d73.0e91.cbe4` le 13 : depuis la retouche du 14 les deux fermeurs courent, ils se posent au même pas) | Le carré jaune 9 plein axe, à 14 m du but. Les deux ronds bleus 4 et 5, écartés de 14 m, **rentrent tous les deux dans le triangle** et s'arrêtent côte à côte vers `00:02` (pas 21), à 1,70 m l'un de l'autre. `Motif : fermeture_axe` pour les deux |
| `./simu situation s50-sans-axe --graine 1` | `af36.1a87.9022` | La même scène, règle éteinte (`axe.distance_danger` à 0 dans le fichier de la situation) : **les deux ronds bleus ne bougent pas**, le triangle reste vide. `Motif : placement`. C'est le moteur d'avant |
| `./simu situation s50-cran-3 --graine 1` | `3c5e.9c7b.4585` (`f0eb.75b9.76a2` avant R115, `0597.70d4.01de` avant la tâche 2.3c, `ca7c.9616.8b4b` le 13) | La même scène avec le pressing normal (cran 3) : les deux rentrent, puis à `00:01` (pas 11) le rond bleu 4 **sort sur le porteur** (`Motif : cadrage`) ; le rond bleu 5 se place **derrière lui** (`Motif : couverture`). **Depuis la tâche 2.3c**, le 4, qui rattrape son point avec du retard, passe à moins de 1,5 m du porteur ; couvert par le 5, il **tacle** au pas 31 (`duel`, déclencheur `tacle` ; graine 1 : `defenseur_elimine`, il reste planté, `Motif : elimine`), et le 5 prend sa place (`Motif : cadrage`). Avant, il s'arrêtait à 2 m du porteur, les trois pastilles alignées vers le but. **Depuis R115 (2026-12-15)**, le 4 sort plus tôt, **au pas 6** (`00:00`) au lieu du pas 11 : il peut atteindre le point à 2 m devant le porteur, côté but, par une course de 7,47 m, dans son rayon de sortie. Arrivé à l'heure, il se pose en (12 ; 0) au pas 26, à 2 m du porteur, le 5 posé derrière lui en (8 ; 0) depuis le pas 22 (`Motif : couverture`) : **plus de tacle**, aucune ligne `duel`, les trois pastilles alignées vers le but, comme avant la tâche 2.3c |
| `./simu situation S51 --graine 1` | `0e92.682c.94d4` (`8b85.10ea.9227` le 13) | Le carré jaune 9 à gauche de la surface. Le rond bleu 4 sort sur lui (`Motif : cadrage`, posé au pas 17) ; le rond bleu 5 traverse **en courant** et vient **derrière lui, sur la ligne ballon-but** (`Motif : couverture`, posé au pas 26 depuis la retouche du 14 ; pas 27 le 13). Les trois pastilles sont presque alignées vers le but |

Si tu vois autre chose : copie le message ou décris l'image, et donne-le au CEO.

- **Sur un match** (relevé du 13 ; depuis la retouche du 14, voir « La retouche du 14 » juste après) : `./simu match --graine 42` donnait `Match joué : 43352 pas simulés, 5761 événements.` et `Empreinte : e872.1582.08ea` ; `./simu match --graine 18` : `43687 pas simulés, 5704 événements.` et `Empreinte : 3819.d398.ac05`. Puis `./simu rejouer --graine 42`, case « Cône du tir » cochée : près des surfaces, des pastilles de l'équipe qui défend rentrent vers la ligne ballon-but (`Motif : fermeture_axe`, `couverture`, `cadrage`).
- **À savoir, et à ne pas prendre pour une réussite ni pour un échec** (relevé du 13) : sur le match 42, la « Défense des tirs » passait de 155 tirs tous ouverts à **142 tirs dont 134 ouverts** (8 avec un défenseur dans le triangle), et les **tirs contrés de 1 à 33** ; les buts de 54 (27 à 27) à 47 (24 à 23). Ce sont des relevés, pas des cibles : rien n'a été réglé pour les obtenir. Le triangle se lit au moment où le tireur décide ; un tireur qui voit le cône plein tire moins, donc les tirs réellement pris restent plus « ouverts » que la moyenne des instants (biais annoncé par la spécification).
- **Pour éteindre la règle et comparer** : mettre `axe.distance_danger` à 0 dans `donnees/reglages/agents.json` (puis la remettre à 25). `./simu match --graine 42` redonne alors `Empreinte : 5bb6.6063.391a`, celle d'avant la tâche : rien d'autre n'a changé. Un test le vérifie à chaque `./simu verifier`.
- **Le test de non-régression** : avec la règle éteinte (un interrupteur réservé aux tests, `MoteurAgents.SansProtectionDeLAxe`), les 70 situations d'avant et les matchs des graines 1, 42, 43, 2026 et 18 retrouvent leur empreinte d'avant (`tests/references/empreintes-avant-axe.json`).
- **Ce qui a changé ailleurs** : 6 situations sur 70 en graine 1 (`s14` (les deux), `S25`, `S27`, `s27-engagement`, `S28` : celles où le ballon arrive près d'un but défendu) et tous les matchs. L'empreinte des réglages devient `facc.f093.9283` (neuf valeurs de plus). Les descriptions de ces six situations restent justes : dans `s14`, la relance est la même et la suite du jeu change ; dans `S27`, le tir de `00:19` passe toujours à côté.
- **Limites, dites telles quelles** : `S52` (un défenseur battu, un autre prend sa place) attend les duels au sol ; dans `S51`, le 13, le rond bleu 5 était membre de la ligne défensive (la spécification le suppose hors de la ligne) ; depuis le 14 le fichier de la situation le dit lui-même (clé `lignes_defensives`), et sa position finale est la même.

### La retouche du 14 : `s60` et ses variantes, `s50-ballon-bas` (R97, R99, R100, R101 retouchées, 2026-12-14)

Le défaut vu par Raphaël dans le match 42 : un défenseur sort sur le tireur, l'autre central vient couvrir derrière lui, le second attaquant reste seul, passe, but. Un vrai bloc marque avant de couvrir (« marking, covering and defending the goal », dans cet ordre). La retouche (spécification, bloc « Retouche du point d'arrêt (2026-12-14) » ; code dans `src/Match.Agents.Decision/ProtegerLAxe.cs`) :

- **Les preneurs (R101)** : près du but, chaque attaquant autre que le porteur est gardé par le défenseur le plus proche (à 8 m ou moins), qui le serre de plus près et **ne va ni couvrir ni fermer**. `Motif : marquage`. La consigne `serrage_marquage` garde son effet (50 %, 65 %, 80 % du chemin aux crans 1, 3, 5, ballon dans la surface).
- **Le couvreur (R101)** vient d'un joueur libre, souvent un milieu qui redescend ; s'il n'y en a pas, personne ne couvre.
- **Ils courent (R97)** : celui qui garde, celui qui couvre, ceux qui ferment et la ligne qui redescend vont à pleine allure (plus au trot), sauf pendant un ballon mort.
- **La ligne descend avec le ballon (R99)** : quand le ballon passe sous la ligne défensive, toute la ligne descend avec lui, sans aller sous 5,5 m de son but.
- **Fermer la ligne de tir (R100)** : un joueur plus haut que le ballon peut maintenant venir fermer ; il se place côté but, jamais à moins de 2 m du ballon.
- Une valeur nouvelle, `axe.part_prise` (0,5), **sans source** (point 91 de la spécification).

| Commande à copier | Empreinte (graine 1) | Ce que tu dois voir (coche la case « Cône du tir ») |
|---|---|---|
| `./simu situation s60 --graine 1` | `9ddb.673b.2016` | Deux carrés jaunes immobiles : le 9 avec le ballon à droite, le 10 plus près du but, de l'autre côté. Trois ronds bleus : le 4 sort sur le porteur (`Motif : cadrage`), le 5 **reste contre le carré 10**, côté but, à 2,5 m (`Motif : marquage`), et le 6, le milieu, **redescend en courant** se placer derrière le 4 (`Motif : couverture`, posé vers `00:02`, pas 28). Le carré 10 n'est jamais seul |
| `./simu situation s60-sans-prise --graine 1` | `35e3.4447.ce62` | La même scène avec le moteur du 13 (retouche éteinte dans le fichier de la situation) : le rond bleu 5 **quitte le carré 10** pour aller couvrir derrière le 4 ; le 6 ne bouge presque pas ; **le carré 10 est seul**, à 8 m du premier bleu. C'est le défaut |
| `./simu situation s60-passe --graine 1` | `0178.b287.5b7c` | Comme `s60`, puis à `00:03` (pas 30) le carré 9 passe au carré 10. Pendant que le ballon roule, le rond 5 reste contre le 10 ; le 10 contrôle avec le 5 sur lui (ligne `controle` du journal : `pression` 0,45), le 5 le cadre (`Motif : cadrage`), et le 10, pressé, rejoue en arrière. **Pas de tir** |
| `./simu situation s60-passe-sans-prise --graine 1` | `aad7.524a.0c18` (`42bb.0f32.f9c0` avant R113 : mêmes événements, la ligne `tir` porte en plus `repli` : `non`) | La même passe avec le moteur du 13 : le carré 10 reçoit **seul** (ligne `controle` du journal : `pression` 0), tire à `00:04` (pas 42) et **marque** (ligne `but`, pas 49). C'est exactement ce que Raphaël a vu dans le match 42 |
| `./simu situation s50-ballon-bas --graine 1` | `319a.0f9a.b300` (`a9df.88fd.acbd` avant R115) ; avec la retouche du va-et-vient de R115 allumée (tour 2, éteinte par défaut depuis le 2026-12-15 : voir « Le va-et-vient de celui qui sort ») : `d539.6c1e.e88f` | Le carré jaune 9 avec le ballon tout près de la ligne de but, sur le côté. Les deux ronds bleus 4 et 5, d'abord 2 m plus haut que lui, **descendent en courant plus bas que le ballon** (`Motif : fermeture_axe`). **Depuis R115 (2026-12-15)**, au pas 11 (`00:01`), le 5 **sort sur le 9** (`Motif : cadrage`) : en descendant, il est arrivé à moins de 4 m (son rayon de sortie, pressing au cran 1) du point où il le cadre, côté but ; le 4 le couvre (`Motif : couverture`). Au pas 25, le 5 tacle et le manque (`duel`, `defenseur_elimine`) : il reste planté jusqu'au pas 34, puis ressort au pas 36. Avant R115, personne ne sortait : les deux s'arrêtaient vers `00:01` (pas 16 et 19) en `fermeture_axe`, hors du triangle en pointillé, ce qui était voulu (le ballon est excentré ; se mettre dans le triangle est le rôle de celui qui sort, absent alors). Terminal : `40 pas simulés, 4 événements.` |

Si tu vois autre chose : copie le message ou décris l'image, et donne-le au CEO.

- **Sur un match** (relevé du jour de la retouche ; depuis la tâche 2.2i, « Anticiper une passe » plus bas, et sa correction, ces deux matchs ont changé : `2b41.e54a.fa97` et `bdb3.d5a0.2942`) : `./simu match --graine 42` donnait `Match joué : 44036 pas simulés, 5782 événements.` et `Empreinte : b26e.c395.8c36` ; `./simu match --graine 18` : `43010 pas simulés, 5964 événements.` et `Empreinte : 1387.191d.1fbc`. Puis `./simu rejouer --graine 42` : près des surfaces, un bleu ou un jaune reste contre le second attaquant (`Motif : marquage`) pendant qu'un autre sort sur le porteur.
- **À savoir, et à ne prendre ni pour une réussite ni pour un échec** : sur le match 42, la « Défense des tirs » passe de 142 tirs dont 134 ouverts à **152 tirs dont 124 ouverts** (28 avec un défenseur dans le triangle, contre 8), les tirs contrés de 33 à 35, les buts de 47 (24 à 23) à 48 (22 à 26). Ce sont des relevés, pas des cibles : rien n'a été réglé pour les obtenir. Les mesures qui diront si le second attaquant est mieux gardé (distance du tireur à son défenseur avant la réception, attaquants sans preneur) sont dans le relevé depuis le 2026-12-14 (voir « Les sept lignes de plus » plus bas).
- **Deux clés nouvelles dans un fichier de situation, facultatives** : `lignes_defensives` (qui est membre de la ligne défensive et qui la mène, à la place de ce que donne la tactique ; `s51`, `s50-ballon-bas`, `s60`) et `regles_eteintes` (une variante éteint une règle par son nom ; seule `axe_retouche_du_14` existe ; `s60-sans-prise`, `s60-passe-sans-prise`). Un geste imposé peut aussi être daté (`"au_pas": 30` dans `geste` ; `s60-passe`). Aucune n'est une option du jeu : un match ne les lit jamais.
- **Le test de non-régression** : avec la retouche éteinte (un interrupteur réservé aux tests, `MoteurAgents.SansLaRetoucheDeLAxeDu14`), les matchs des graines 1, 42, 43, 2026 et 18 retrouvent exactement leur empreinte du 13 (`e872.1582.08ea` pour la 42, `3819.d398.ac05` pour la 18), et 74 situations sur 75 la leur (`tests/references/empreintes-avant-retouche-axe.json` ; `s51` exceptée, son fichier ayant changé). Les deux interrupteurs ensemble redonnent `5bb6.6063.391a`, le match d'avant « protéger l'axe ».
- **Ce qui a changé ailleurs** : 6 situations sur 75 en graine 1 (`s14` (les deux), `S25`, `S50`, `s50-cran-3`, `S51`) et tous les matchs. L'empreinte des réglages devient `5279.b882.b3f3` (une valeur de plus). Les descriptions restent justes : dans `s14`, la relance est la même et la suite du jeu change ; dans `S25`, les treize événements sont les mêmes, seules des positions de joueurs changent ; `S50` et `s50-cran-3` gardent les mêmes positions et les mêmes pas de pose.

### Anticiper une passe : `s55`, `s56` et leurs variantes (tâche 2.2i, R104 et R105, 2026-12-14 ; S56 reposée le 2026-12-15)

**Ce qui a changé.** Un pas avant que le porteur décide, un défenseur de l'équipe sans ballon qui est un peu trop loin d'une ligne de passe (trop loin pour la couper en réagissant, assez près pour la couper en partant plus tôt) **lit** les options du porteur. Il les lit avec une erreur que son attribut `anticipation` réduit (aucune erreur à 100). Si la passe au sol qu'il peut couper lui paraît nettement la meilleure option du porteur (« évidente »), ou, plus rarement, sur une intuition, **il part vers la ligne avant que la passe soit frappée** (`Motif : anticipation`). Un seul défenseur par équipe à la fois. Si la passe attendue part, il y va sans temps de réaction (anticipation **juste**). Si elle ne part pas, il a quitté sa place pour rien pendant son temps de réaction (anticipation **fausse**). Une passe lobée n'est jamais anticipée. Le journal a une ligne de plus par départ : `anticipation`, avec `issue` (`juste`, `fausse`, `interrompue`), `cause` (`evidente`, `intuition`), `receveur` et `point_vise`.

Trois réglages nouveaux dans `donnees/reglages/agents.json`, **tous sans source** (valeurs de départ de la spécification, à confirmer) : `lecture.ecart_evident` (0,02), `lecture.bruit` (0,02), `lecture.chance_intuition` (0,05).

**Correction du 2026-12-14 : on coupe devant le receveur.** Le receveur vient au ballon (tâche 2.2h) : il le touche à sa « rencontre », avant le point visé. Le défenseur ne cherche plus son point de coupe que sur la partie de la trajectoire **avant** cette rencontre : s'il ne peut pas y être avant le receveur, il ne part pas (il serre le receveur, comme avant). Près du but, un défenseur qui garde un attaquant (un « preneur ») ne lit que la passe vers cet attaquant (**à valider par Raphaël**, point 97). Une marque encore ouverte à la fin d'une période écrit maintenant sa ligne `anticipation` (issue `interrompue`, ou `juste` si la passe attendue était partie). Les places du carré 5 ont changé dans `s55` et `s56` ; `s55-derriere` est nouvelle.

| Commande à copier | Empreinte | Ce que tu dois voir (la pastille suit le carré jaune 5) |
|---|---|---|
| `./simu situation s55 --graine 3` | `3834.ee3f.eb9a` (`deaf.2ea2.db11` avant la tâche 2.3c) | Le rond bleu 7 a le ballon, le rond bleu 10 est 19 m devant lui, le carré jaune 5 est **entre les deux**, 3 m à côté de la ligne. À `00:00`, pas 1, **le carré 5 part vers la ligne de passe avant la passe** (`Motif : anticipation`) ; la passe du 7 part au pas 2. Au pas 11 (`00:01`), **le carré 5 prend le ballon devant le 10** (`controle · Équipe B n° 5`, nature `interception`), le 10 étant encore 4,3 m plus loin. Journal : `anticipation · Équipe B n° 5 → juste`. Depuis la tâche 2.3c, le 10 le tacle ensuite au pas 26 et le manque (`duel · … defenseur_elimine`). (Jusqu'au 2026-12-15, c'était le cas de la graine 1.) |
| `./simu situation s55 --graine 1` | `8390.94a2.f204` depuis R114, la même qu'avant la tâche 2.3c (`790e.eb30.5f07` de la tâche 2.3c à R114, `d179.7880.2784` avant la correction du 2026-12-15) | La même scène, mais cette fois le carré 5 **ne part pas** : `Motif : marquage`, aucune ligne `anticipation` ; le 10 contrôle la passe au pas 13, le carré 5 à 3,3 m de lui. Au pas 25, le 10 rend le ballon au 7 (`passe` du pas 25, reçue au pas 30). De la tâche 2.3c à R114, le carré 5 le taclait à ce pas même et gagnait le ballon, et la passe disparaissait sans trace : depuis R114, ce tacle est sans objet (voir « On ne tacle pas un ballon déjà parti » plus bas). Depuis le 2026-12-15, il part environ une fois sur deux (10 des 20 premières graines : 3, 4, 5, 6, 12, 13, 14, 18, 19, 20 ; six sur dix avant) |
| `./simu situation s55 --graine 2` | `c782.4a00.6c58` (`37f0.a60c.af4d` avant la tâche 2.3c) | Le carré 5 ne part pas non plus ; sur cette graine-là, la passe, frappée un peu de travers, passe près de lui et il la prend quand même, au pas 13 ; depuis la tâche 2.3c, il tente ensuite de dribbler le 10, qui reprend le ballon au pas 20 |
| `./simu situation s55-fort --graine 1` | `2004.698f.36c3` (`20bc.4a35.c5dd` avant R115 : depuis R115, au pas 18, le rond 7, placé côté but, prend la place du rond 10, dépassé par le carré 5 qui conduit, par le cas (e) relu ; le 10 ne reprend plus le ballon par un tacle au pas 22, le carré 5 conduit jusqu'à la fin ; `f91f.ce57.c2b0` avant R106 et R107 : au pas 25, le carré 5, un centimètre plus haut que le ballon, revient en courant vers sa place (R107) ; il est un centimètre plus loin, la pression qu'il met sur le contrôle du 10 change à la quatrième décimale, les événements sont les mêmes ; `d179.7880.2784` avant la tâche 2.3c ; depuis, le 10 reprend le ballon au carré 5 par un tacle au pas 22) ; avec la retouche du va-et-vient de R115 allumée (tour 2, éteinte par défaut depuis le 2026-12-15 : voir « Le va-et-vient de celui qui sort ») : `20bc.4a35.c5dd` | Le carré 5 a 90 d'anticipation : il part presque à chaque graine (chance 0,93 depuis le 2026-12-15 ; sur les graines 1 à 20, il part à chacune). Graine 1 : il coupe la passe et contrôle au pas 11, puis conduit jusqu'à la fin. Terminal : `40 pas simulés, 9 événements.` |
| `./simu situation s55-sans-anticipation --graine 1` | `7487.d504.07c2` (`c5b2.2c84.f124` avant R115 : mêmes événements, le carré 5 ressort sur le 7 au pas 27 ; `2426.9eb0.1123` avant le 2026-12-15 : les 32 premiers pas sont les mêmes, la suite change) | La règle éteinte (clé `regles_eteintes` du fichier) : le carré 5 ne part jamais avant la passe ; le 10 contrôle au pas 13, le carré 5 à 3,3 m de lui |
| `./simu situation s55-derriere --graine 1` | `f260.10e4.f1a7` | Le carré 5 à la place d'avant la correction, 5 m sur le côté du 10 : il ne pourrait toucher le ballon qu'après le 10. **Il ne part sur aucune graine** (`Motif : marquage`), et le 10 contrôle au pas 13. Avant la correction, ce joueur partait six fois sur dix et arrivait dans le dos du receveur |
| `./simu situation s56 --graine 1` | `a9b7.a210.3a61` (`97df.45b4.02fa` avant R115 ; `5e4a.8090.ddea` à la S56 reposée, avant la correction de la lecture du passeur du même jour : le 7 conduit désormais jusqu'au pas 22 au lieu du pas 17, la suite change) | **Reposée le 2026-12-15** : l'équipe bleue joue `base-442-rayon-1` (rayon de liberté au cran 1, la règle des petites scènes) et le carré 5 (0 d'anticipation) est en (54 ; 1,46), presque sur la ligne. Le rond 10 **ne se démarque pas** (`Motif : placement`, il reste à sa place) ; au pas 2, **le rond 7 conduit le ballon** (`Geste : CONDUIRE`), il ne passe pas. Le carré 5 ne part pas au pas 1 (il ne part plus qu'environ une fois sur six cents graines depuis la correction de la lecture du passeur, deux sur cent avant) : il va marquer le 10. **Depuis R115 (2026-12-15)**, il sort ensuite sur le 7 qui conduit vers lui (pas 6, `Motif : coupe_ligne` ; pas 16, `cadrage`), coupe sa passe au pas 27 et la contrôle ; le 7 lui reprend aussitôt le ballon par un tacle (pas 28, `ballon_gagne`) et passe au 10 (contrôle au pas 36). Terminal : `40 pas simulés, 14 événements.` |
| `./simu situation s56-fort --graine 1` | `dc55.f9e0.1eb4` (`9d9d.73a0.855c` avant R115) | Le carré 5 a 100 d'anticipation, en (54 ; 1,99) : il lit juste, il ne part sur aucune graine ; le 7 conduit, comme dans `s56`, et la suite est la même que dans `s56` depuis R115 (passe coupée au pas 27, reprise par un tacle au pas 28) |
| `./simu situation s56-part --graine 1` | `2408.a8cb.da0f` (`90f7.9920.af6b` avant R115) | **La fausse anticipation, à coup sûr** : la même scène, mais le fichier impose au carré 5 de lire la passe comme évidente (clé `tirages_de_lecture`). Au pas 1, **le carré 5 part vers la ligne** (`Motif : anticipation`) ; le 7 conduit et ne passe pas. Le carré 5 court vers son point de coupe jusqu'au pas 9 (`00:00`), où il est sur la ligne, devant le 7, à 1,7 m de sa place ; au pas 10 il redevient un joueur ordinaire (`Motif : marquage`). Journal : `anticipation · Équipe B n° 5 → fausse` (fin au pas 10). **Depuis R115 (2026-12-15)**, il sort ensuite sur le 7 (pas 11, `coupe_ligne` ; pas 16, `cadrage`), coupe la passe du 7 (pas 22) et la contrôle au pas 24, puis conduit. Terminal : `40 pas simulés, 10 événements.` |

Si tu vois autre chose : copie le message ou décris l'image, et donne-le au CEO.

- **S56 reposée (2026-12-15)** : jusqu'au 14, le rond 10 se démarquait et le 7 lui passait, si bien que la « fausse » anticipation ne se voyait pas dans `s56`. La scène suit maintenant la règle des petites scènes (rayon de liberté au cran 1) et `s56-part` montre le départ pour rien sur toute graine. Une clé facultative nouvelle dans un fichier de situation, `tirages_de_lecture`, impose les tirages de lecture d'un défenseur à un pas donné (jamais lue par un match).
- **Sur un match** (relevé de la correction du point de coupe ; depuis la correction de la lecture du passeur, plus bas, ces deux matchs ont changé : `23da.9090.8cd2` et `bb27.28cf.bbce`) : `./simu match --graine 42` donnait `Match joué : 43053 pas simulés, 5856 événements.` et `Empreinte : 2b41.e54a.fa97` ; `./simu match --graine 18` : `43631 pas simulés, 5951 événements.` et `Empreinte : bdb3.d5a0.2942`. Puis, depuis la racine du dépôt, `python3 specs/moteur-de-match/calculs/anticipations_du_match.py jeu/sorties/matchs/match-42.journal.jsonl` : `Anticipations … : 48`, `par issue : juste 41 ; fausse 6 ; interrompue 1`, `par cause : evidente 45 ; intuition 3`.
- **À savoir, et à ne prendre ni pour une réussite ni pour un échec** : sur le match 42, depuis la correction, les buts passent de 26 (tâche 2.2i) à **42** (48 sans la règle), les tirs de 97 à **133** (152 sans la règle), les ballons pris par interception de 298 à **177** (196 sans la règle). Le défenseur parti prend lui-même le ballon 17 fois sur 41 anticipations justes (56 sur 166 à la tâche 2.2i). Ce sont des relevés, pas des cibles : rien n'a été réglé pour les obtenir, et les trois valeurs `lecture.…` sont sans source.
- **Le test de non-régression** : avec la règle éteinte (un interrupteur réservé aux tests, `MoteurAgents.SansAnticipation`, hors du fichier de réglages ; depuis le 2026-12-15, avec aussi `MoteurAgents.LectureDuPasseurJusquaD`, voir plus bas), les 80 situations d'avant et les matchs des graines 1, 42, 43, 2026 et 18 retrouvent exactement leur empreinte d'avant (`tests/references/empreintes-avant-anticipation.json` ; `b26e.c395.8c36` pour la graine 42, `1387.191d.1fbc` pour la 18).
- **Ce qui a changé ailleurs** : à la tâche 2.2i, 3 situations sur 80 en graine 1 (`s14-courte`, `s14-longue`, `s27-engagement`) et tous les matchs ; l'empreinte des réglages devient `3898.12d4.1ea3` (trois valeurs de plus). À la correction du point de coupe, `s14-courte` (`0102.89b6.03df`) et `s14-longue` (`f144.e535.9677`) changent encore, et tous les matchs ; aucun réglage ne change. Les descriptions restent justes : dans `s14`, la relance est la même et la suite du jeu change ; dans `s27-engagement`, les treize événements sont les mêmes.

### Le passeur lit la ligne jusqu'à la rencontre (correction du 2026-12-15, sous R38 ; R37, R104)

Depuis la tâche 2.2h, le partenaire visé vient au-devant du ballon et le touche à sa « rencontre », avant le point visé. Le passeur, lui, jugeait encore la ligne jusqu'au point visé, receveur immobile : il comptait des adversaires qui ne pouvaient arriver qu'après son partenaire, ou dans son dos, et renonçait à des passes jouables. **Ce qui change** (comportement réel reproduit : on ne coupe une passe que si on arrive à temps devant le receveur ; un défenseur collé au receveur ne coupe pas la passe, il conteste la réception ; sources : `recherche/tactique/03-passes-coupees-en-route.md`, `recherche/tactique/02-comportements-defensifs.md`, `recherche/statistiques/04-passes-controles-choix.md`) :
- la fermeture d'une ligne se lit jusqu'à la rencontre du receveur, avec la position du ballon **tous les centièmes de seconde** (un pas de calcul, pas un réglage) ;
- un adversaire planté derrière le receveur ne ferme plus la ligne ; un marqueur proche du receveur (à moins de 4 m de lui ou de la rencontre) baisse la réussite prévue de la passe, comme la pression baisse celle du passeur (**proposition à valider par Raphaël**, point 98) ;
- le défenseur qui anticipe (R104) lit son retard sur exactement le même calcul, et ne part plus que s'il a un point où couper à temps.

Aucun réglage ne change. Ce que tu peux voir :

| Commande à copier | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation s12-qualite-90 --graine 1` | `2750.5c05.36ad` | Le carré jaune 4 a été déplacé d'environ 4 cm (1,19 m de la ligne vers le 11) pour que la ligne reste fermée à moins de 5 % (3,75 %) ; le 7 passe au 10, comme avant |
| `./simu situation s56 --graine 1` | `a9b7.a210.3a61` (`97df.45b4.02fa` avant R115) | Le carré 5, à 2,5 m de l'endroit où le 10 toucherait le ballon, rend la passe moins sûre : le 7 conduit au pas 2 (comme avant), et le carré 5 ne part presque plus jamais à tort |
| `./simu situation s56-part --graine 1` | `2408.a8cb.da0f` (`90f7.9920.af6b` avant R115) | Inchangée par cette correction : le départ pour rien, à coup sûr (la suite change avec R115, voir plus haut) |

- **Sur un match** : `./simu match --graine 42` donne `Match joué : 46593 pas simulés, 5826 événements.` et `Empreinte : 23da.9090.8cd2` ; `./simu match --graine 18` : `44837 pas simulés, 5734 événements.` et `Empreinte : bb27.28cf.bbce`. Puis, depuis la racine du dépôt, `python3 specs/moteur-de-match/calculs/anticipations_du_match.py jeu/sorties/matchs/match-42.journal.jsonl` : `Match : 64 buts, 183 tirs, 1579 passes`, `Anticipations … : 32`, `par issue : juste 22 ; fausse 10 ; interrompue 0`, `par cause : evidente 25 ; intuition 7`. Depuis R106 et R107 (empreinte `b2ff.387f.0f8b`, section « Compenser un partenaire dépassé ») : `Match : 39 buts, 143 tirs, 1484 passes`, `Anticipations … : 49`, `par issue : juste 38 ; fausse 11 ; interrompue 0`, `par cause : evidente 36 ; intuition 13`. Avec R114 (empreinte `a31f.2919.28da`, section « On ne tacle pas un ballon déjà parti ») : `Match : 46 buts, 157 tirs, 1531 passes`, `Anticipations … : 43`, `par issue : juste 32 ; fausse 11 ; interrompue 0`, `par cause : evidente 35 ; intuition 8`. Au tour 2 de la tâche 2.3c (empreinte `bf07.a0e6.7cda`, section « Tacler, dribbler, retourner ») : `Match : 52 buts, 165 tirs, 1536 passes`, `Anticipations … : 30`, `par issue : juste 23 ; fausse 5 ; interrompue 2`, `par cause : evidente 24 ; intuition 6` (au tour 1, `024b.b2d3.1bc1` : 52 buts, 153 tirs, 1520 passes, 43 anticipations, juste 38, fausse 5, interrompue 0, evidente 36, intuition 7).
- **À savoir, et à ne prendre ni pour une réussite ni pour un échec** : sur le match 42, les buts passent de 42 à **64**, les tirs de 133 à **183**, les passes lobées de 208 à **92** (le passeur ne craint plus le marqueur dans le dos du receveur et joue plus souvent à terre), les passes interceptées de 145 à 135. Ce sont des relevés, pas des cibles : rien n'a été réglé pour les obtenir ; le nombre de buts est un signal, transmis à l'équilibrage.
- **Le test de non-régression** : avec la lecture d'avant (un interrupteur réservé aux tests, `MoteurAgents.LectureDuPasseurJusquaD`, hors du fichier de réglages) et le carré jaune 4 de `s12` remis à sa place d'avant, les 87 situations et les matchs des graines 1, 42, 43, 2026 et 18 retrouvent exactement leur empreinte d'avant (`tests/references/empreintes-avant-passeur.json` ; `2b41.e54a.fa97` pour la graine 42, `bdb3.d5a0.2942` pour la 18). Il n'y a pas d'option de `./simu` pour comparer un match avec et sans la correction.
- **Ce qui a changé ailleurs** : 8 situations sur 87 en graine 1 (`s12` (les deux), `s14` (les deux), `s20-adversaire`, `s55`, `s55-sans-anticipation`, `s56` ; nouvelles empreintes dans les tableaux plus haut, l'ancienne entre parenthèses) et tous les matchs. Les descriptions de `s12`, `s55` et ses variantes, `s56` et ses variantes ont été relues sur leur journal ; dans `s14` la relance est la même et la suite change ; dans `s20-adversaire` la passe au 4 est la même. Un match dure environ 9 s au lieu de 7,8 s sur la machine de test (journal compris).

### Le duel au sol et la faute : `s31-force`, `s33-force`, `s34-force` et leurs variantes (tâches 2.3a et 2.3b, 2026-12-15)

Un défenseur peut maintenant tacler le porteur, et le porteur dribbler un défenseur (R81, R83, R84) ; un tacle peut être une faute, sifflée en coup franc (R82, R65). **À ces deux tâches, rien ne changeait dans un match** : aucun joueur ne choisissait de tacler ou de dribbler avant la tâche 2.3c (section suivante). Seules ces six petites scènes, où le fichier impose le geste et ses tirages, le montrent. Dans les pages, les ronds sont l'équipe A, les carrés l'équipe B.

| Commande à copier | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation s31-force --graine 1` | `6dd2.00c5.8b09` (`b482.a3b3.8b25` avant la tâche 2.3c) | Le carré 4 tacle le rond 7 au pas 1 et **le manque** : journal `duel` (issue `defenseur_elimine`). Le 7 garde le ballon. Le carré 4 reste planté une seconde (`Motif : elimine` jusqu'au pas 10), puis, depuis la tâche 2.3c, **revient côté but** au pas 11 (`Motif : retour`, R103 : le 7 qui l'a battu tient toujours le ballon) ; au pas 12 il est de nouveau désigné et cadre (`Motif : cadrage`). Avant la tâche 2.3c, le pas 11 disait `Motif : placement` |
| `./simu situation s31-force-gagne --graine 1` | `4a53.c787.38db` | Le même tacle **gagne le ballon** : au pas 1, `duel` (issue `ballon_gagne`) puis `possession` (issue `tacle`) ; le carré 4 tient le ballon |
| `./simu situation s33-force --graine 1` | `adf6.cbd4.8e3e` | Le rond 7 **dribble** le carré 4 au pas 1 et passe : `duel` (déclencheur `dribble`, issue `defenseur_elimine`), puis le 7 part en conduite tout droit (son dribble compte comme sa décision : il ne redécide pas avant le pas 6) ; dans le journal, la ligne `conduite` porte `"arrivee":[3.22,0.00]`, soit (55,72 ; 0) au pas 5. Le carré 4 porte `Motif : elimine`. Aucune faute |
| `./simu situation s33-force-perdu --graine 1` | `adf3.f029.4126` | Le dribble **rate** : `duel` (issue `ballon_gagne`), `possession` ; le ballon reste aux pieds du carré 4 |
| `./simu situation s34-force --graine 1` | `a813.eb34.2dcf` | Le carré 6 tacle le rond 7 **par derrière** : au pas 1, `duel` (issue `faute`), `faute` (victime 7), `ballon_mort` (issue `faute`). Cinq secondes plus tard (pas 51), le 7 tire le **coup franc** à l'endroit de la faute (`remise_en_jeu`, sorte `coup_franc`) et passe au 8 |
| `./simu situation s34-force-surface --graine 1` | `eb1f.92d5.7f83` | La même faute **dans la surface** du carré 6 : **pas de penalty** à cette étape. Le 7 porte le ballon jusqu'au bord de la surface et tire le coup franc de là, au pas 51 (`remise_en_jeu` en `[36.00, 0.00]`) |

- **Sur un match** : à ces deux tâches, `./simu match --graine 42` donnait toujours `Empreinte : 23da.9090.8cd2`, et `./simu match --graine 18` `Empreinte : bb27.28cf.bbce` : les matchs n'avaient pas changé (ils changent à la tâche 2.3c).
- **Le test de non-régression** : avec les duels éteints (un interrupteur réservé aux tests, `MoteurAgents.SansDuelsAuSol`, hors du fichier de réglages), les 87 autres situations et ces deux matchs donnent exactement la même empreinte qu'avec les duels allumés. Il n'y a pas d'option de `./simu` pour éteindre les duels.
- **Aucun réglage ne change** : les quinze valeurs `duel_sol.*` et `faute.*` étaient déjà dans `donnees/reglages/agents.json` ; elles sont maintenant lues, et ne figurent plus dans `reglages_moteur_non_lus` de l'en-tête du journal (14 noms au lieu de 32).

### Tacler, dribbler, retourner : `s30-pressing-5`, `s31`, `s32`, `s33`, `s34`, `s53`, `s54` (tâche 2.3c, 2026-12-15)

Les joueurs choisissent maintenant eux-mêmes de tacler et de dribbler. **Le défenseur qui sort sur le porteur tacle** (R80) quand il est à 1,5 m de lui ou moins et que sa chance de gagner le duel, estimée par la même formule que celle qui tire l'issue, atteint un seuil : 0,50 au cran 3, 0,70 à l'agressivité la plus basse (curseur `agressivite_duel` et consigne `bloc.agressivite_tacles` au cran 1), 0,30 à la plus haute (cran 5). **Mais il ne tacle que s'il est couvert** par un partenaire placé plus près du but, à 8 m du porteur au plus, **ou s'il est le dernier défenseur** ; sinon il **retarde** : il reste à 2 m devant le porteur (`Motif : cadrage`) au lieu de lui courir dessus (R102). S'il avait choisi de **couper une ligne de passe**, il y reste (`Motif : coupe_ligne`) : fermer la ligne, c'est déjà retarder sans s'engager (décision de `design-tactique`, tour 3 du 2026-12-15 ; au tour 2, il la quittait lui aussi pour se mettre devant le porteur). **Le porteur peut dribbler** un adversaire à moins de 2 m devant lui, si c'est sa meilleure option (R47 ; curseur `dribble`). **Le défenseur dribblé ou manqué revient côté but** (R103) : une fois son temps d'arrêt fini, il court se placer 2 m derrière le ballon (`Motif : retour`), tant que le joueur qui l'a battu garde le ballon. Un joueur au sol (`Motif : elimine`) ne sort pas sur le porteur, ne couvre personne et ne compte pas comme partenaire. Ronds : équipe A ; carrés : équipe B.

| Commande à copier | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation s30-pressing-5 --graine 1` | `7212.df82.5ea3` | Le carré 4, curseur `effort_pressing` au cran 5, court sur le rond 7 (`Motif : pressing`) et le **tacle au pas 6** : `duel` (déclencheur `tacle`, issue `ballon_gagne` avec la graine 1), puis `possession` (issue `tacle`) ; le carré 4 part balle au pied. Terminal : `40 pas simulés, 7 événements.` |
| `./simu situation s31 --graine 1` | `e501.d776.9704` (`750f.b785.6859` avant R115 : tacle au pas 14, `retour` au pas 24) | Le rond 7 fonce à 5 m/s sur le carré 4, qui cadre dès le pas 1 (depuis R115 : le 7 vient vers lui, le 4 peut être devant lui côté but) ; **au pas 12, le 4 tacle** : avec la graine 1, il **le manque** (`duel`, issue `defenseur_elimine`) : il reste planté une seconde (`Motif : elimine`), puis revient (`Motif : retour` au pas 22, `cadrage` ensuite) ; le 7, libre, part balle au pied. Terminal : `40 pas simulés, 5 événements.` |
| `./simu situation s32-agressivite-1 --graine 1` | `7794.7e21.1112` | Le carré 6, très rapide (vitesse 90), rattrape le rond 7 par derrière, le dépasse et se place devant lui (`Motif : cadrage`) : **aucun tacle** en 60 pas (agressivité au cran 1). Terminal : `60 pas simulés, 3 événements.` |
| `./simu situation s32-agressivite-5 --graine 1` | `d4d9.3f22.5d78` | La même poursuite, agressivité au cran 5 : **le carré 6 tacle par derrière au pas 30** (`duel`, déclencheur `tacle` ; graine 1 : `defenseur_elimine`) |
| `./simu situation s33 --graine 1` | `21d5.171c.b2db` | Le rond 7 (dribble 80, curseur `dribble` au cran 5) face au carré 4 figé à 1,5 m : il temporise au pas 1, puis **dribble au pas 2** (`duel`, déclencheur `dribble`, issue `defenseur_elimine` avec la graine 1) et conduit ; jamais de faute |
| `./simu situation s34 --graine 3` | `08cb.8f01.f926` | S32 au cran 5, graine 3 (la première des graines 1 à 20 où ce tacle est une faute) : au pas 30, `duel` (issue `faute`), `faute` (victime 7), `ballon_mort` ; le 7 revient sur le lieu de la faute et tire le **coup franc au pas 80** (`remise_en_jeu`, sorte `coup_franc`, en `[14.50, 0.00]`) vers le 8. Terminal : `100 pas simulés, 12 événements.` |
| `./simu situation s34-surface --graine 3` | `49bf.6525.7173` | La même faute dans la surface du carré 6, en (97 ; 0) : **pas de penalty**, le coup franc est tiré au bord de la surface, au pas 80 (`remise_en_jeu` en `[36.00, 0.00]`) |
| `./simu situation s53 --graine 1` | `97b1.0853.3a30` | **Retarder** : le rond 4 (pressing au cran 5) devrait presser le carré 9, mais un partenaire, le rond 5, est derrière lui à 11,66 m : trop loin pour le couvrir. Le 4 **reste à 2 m** du porteur pendant les 40 pas (`Motif : cadrage`), sans tacler. Terminal : `40 pas simulés, 3 événements.` |
| `./simu situation s53-couvert --graine 1` puis `s53-dernier` | `5fb3.ddbc.cedc` puis `4c36.b54c.92bb` | Le rond 5 à 5,83 m derrière (couvert), ou pas de rond 5 du tout (dernier défenseur) : le 4 presse (`Motif : pressing`) et **tacle au pas 6** (graine 1 : `ballon_gagne`) |
| `./simu situation s54 --graine 1` | `4420.c3e2.1f54` | **Revenir côté but** : le rond 4, battu par le carré 9, est planté du pas 1 au pas 10 (`Motif : elimine`), puis **court** se placer en (48 ; 5), 2 m derrière le ballon (`Motif : retour`), où il se pose au pas 33 ; le rond 5 cadre le porteur |
| `./simu situation s54-sans-retour --graine 1` | `f2bb.b07a.990c` | Le même joueur sans la marque « battu » : au pas 11 il **trottine** vers (51 ; 5), plus haut que le ballon (`Motif : couverture`), et s'y pose au pas 30 |

Ce qu'il faut savoir :

- **S31 sur vingt graines** (la fiche de test) : `./simu situation s31 --graine 1`, puis `--graine 2`, … jusqu'à `--graine 20`. Le tacle part toujours au pas 14 ; l'issue dépend de la graine. Sous Linux : `ballon_gagne` 15 fois (graines 3, 6 à 12, 14 à 20), `defenseur_elimine` 3 fois (graines 1, 2, 13), `faute` 2 fois (graines 4, 5) ; inchangé aux tours 2 et 3 (le carré 4, seul, est le dernier défenseur). Le programme `../specs/moteur-de-match/calculs/defense.py` annonce, sur vingt graines, `ballon_gagne` 6 à 15, `defenseur_elimine` 3 à 12, `faute` 0 à 5 : les trois comptes sont dedans, deux au bord de l'intervalle (un signal à lire, pas une cible). Ce n'est pas un écart entre la décision et le tirage : le joueur qui décide et la Physique qui tire lisent la même photo du pas, et les duels se jouent avant tout déplacement ; la chance tirée est donc exactement celle que le carré 4 a estimée, 0,590.
- **Sur un match** (relevé de la tâche 2.3c ; depuis R114, ces deux matchs ont changé : voir « On ne tacle pas un ballon déjà parti » juste dessous) : `./simu match --graine 42` donnait `Match joué : 45489 pas simulés, 5794 événements.` et `Empreinte : 024b.b2d3.1bc1` au tour 3, comme au tour 1 (`bf07.a0e6.7cda` au tour 2, `23da.9090.8cd2` avant la tâche) ; `./simu match --graine 18` : `46143 pas simulés, 5789 événements.` et `Empreinte : 9c7b.fe0a.be79` (`50f6.b5e4.5030` au tour 2, `bb27.28cf.bbce` avant). Dans le match 42 : 37 tacles (15 ballons gagnés, 16 manqués, 6 fautes ; deux d'entre eux au même pas qu'un dribble), 13 dribbles (5 réussis), 52 buts, 153 tirs, 1520 passes (au tour 2 : 36 tacles, 15 dribbles plus un au même pas qu'un tacle, 52 buts, 165 tirs, 1536 passes ; avant la tâche : 64 buts, 183 tirs, 1579 passes). Des signaux, jamais des cibles.
- **Le test de non-régression** : avec la tâche éteinte (un interrupteur réservé aux tests, `MoteurAgents.SansTacleNiDribble`, hors du fichier de réglages), les 93 situations d'avant (les six situations forcées comprises) et les matchs des graines 1, 42, 43, 2026 et 18 retrouvent leur empreinte d'avant (`tests/references/empreintes-avant-tacle.json`). Il n'y a pas d'option de `./simu` pour l'éteindre.
- **Ce qui a changé ailleurs** : 11 situations sur 93 en graine 1 (`s14` (les deux), `s20-adversaire`, `S22`, `S24`, `s31-force`, `s47`, `s48`, `s50-cran-3`, `s55`, `s55-fort` ; nouvelles empreintes dans les tableaux plus haut, l'ancienne entre parenthèses), et tous les matchs. `s29` garde la sienne (son équipe jaune passe au cran 1 d'agressivité). L'empreinte des réglages devient `1cad.9b2b.0b4a` : deux valeurs nouvelles, `retard.distance_couverture` (8 m) et `retour.marge` (2 m), toutes deux sans source. Six valeurs `tacle.*` et `dribble.*` sont maintenant lues : `reglages_moteur_non_lus` n'a plus que les huit `duel_aerien.*`. **Au tour 2** (le défenseur qui retarde se plaçait à 2 m devant le porteur quelle que soit son option, « couper » compris), `s14` (les deux), `s43` (les deux) et tous les matchs avaient changé, et un carré 3 couvreur avait été ajouté à `s43`. **Au tour 3** (décision de `design-tactique` : seul « presser » devient le point de cadrage ; « couper » garde sa ligne), le carré 3 est retiré et tout revient exactement au tour 1 : mêmes empreintes de situations et de matchs. Aucune valeur de réglage ne change.

### On ne tacle pas un ballon déjà parti : `s61` et ses variantes (R114, 2026-12-15)

Raphaël a vu un défaut de logique : un défenseur pouvait tacler un porteur **au dixième de seconde même** où celui-ci passait. Dans un pas, tout le monde décide en même temps, et les tacles étaient joués avant les passes : selon le tirage, la passe disparaissait sans trace (le défenseur « gagnait » un ballon déjà parti), le ballon mourait sur une faute, ou le défenseur restait planté une seconde pendant que la passe partait. **Depuis R114, un tacle tenté au pas même où le porteur passe, centre, dégage ou tire est sans objet** : pas de duel, pas de tirage, pas de faute, personne n'est éliminé, rien n'est écrit, et la trame ne montre pas ce tacle. Le défenseur continue sa course ; il ne peut toucher que le ballon qui part, s'il passe dans ses jambes. **Un tacle lancé un pas plus tôt, ballon encore au pied, reste un vrai duel** (faute possible, ballon gagné, ou défenseur battu qui reste planté pendant que la passe part : ce dernier cas est voulu). Même règle pour les deux équipes ; aucun réglage nouveau. Ronds : équipe A ; la pastille suit le carré jaune 4.

| Commande à copier | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation s61 --graine 1` | `7400.fbca.7c3c` | Le rond 7 a le ballon, le rond 10 est 15 m devant lui, le carré 4 est **collé au 7, sur le côté** (1,30 m). Au pas 1 (`00:00`), le 7 passe au 10 et le 4 tente de le tacler au même instant : **une ligne `passe`, aucune ligne `duel`**, ni `faute`, ni `anomalie_technique`. Le carré 4 **n'est pas figé** : il bouge dès le pas 1 (`Motif : cadrage`, puis `marquage`). Le 10 contrôle au pas 11. Terminal : `20 pas simulés, 6 événements.` |
| `./simu situation s61-sans-tacle --graine 1` | `7400.fbca.7c3c` | La même scène sans le tacle écrit dans le fichier : **la même empreinte que `s61`**, caractère pour caractère. C'est la preuve que le tacle sans objet ne laisse aucune trace et ne prend aucun tirage |
| `./simu situation s61-centre --graine 1` | `49d5.8372.d3a0` | Le 7 centre au lieu de passer : ligne `centre` au pas 1, aucune ligne `duel` ; le 10 reçoit au pas 10 |
| `./simu situation s61-degagement --graine 1` | `dda2.ec37.acc7` | Le 7 dégage : ligne `degagement` au pas 1, aucune ligne `duel` |
| `./simu situation s61-tir --graine 1` | `b021.8c99.6ea1` (`0621.8d42.d11a` avant R113 : mêmes événements, la ligne `tir` porte en plus `repli` : `non`) | Le 7 tire de 55 m : ligne `tir` au pas 1, aucune ligne `duel`, le carré 4 ne le contre pas |
| `./simu situation s61-conduite --graine 1` | `7221.a76e.2462` | Le 7 **conduit** au lieu de passer : le ballon est encore au pied, le tacle est un vrai duel, comme avant R114 : au pas 1, `duel` (`ballon_gagne`, tirages écrits dans le fichier) puis `possession` ; le carré 4 part balle au pied |
| `./simu situation s61-avant --graine 1` | `fd35.8452.069e` | Le tacle part **un pas avant** la passe : au pas 1, `duel` (`defenseur_elimine`) ; le carré 4 reste planté du pas 1 au pas 10 (`Motif : elimine`) ; au pas 2, la passe du 7 part et file à travers lui. C'est voulu : le défenseur s'est jeté et a manqué le ballon. **Ne le prends pas pour le même défaut** : en visionneuse, un défenseur figé avec une passe qui part 0,1 s plus tard est ce cas-là |
| `./simu situation s61-avant-faute --graine 1` | `a3b2.bfa5.a79d` | Le même tacle un pas avant, mais il touche le 7 : au pas 1, `duel` (`faute`), `faute`, `ballon_mort` ; **aucune passe**. Au pas 2, une ligne `anomalie_technique` (PASSER refusé, le ballon est mort) : c'est la passe écrite dans le fichier qui ne peut plus partir, c'est attendu dans cette situation |
| `./simu situation s61-jambes --graine 1` | `cd05.f901.139b` | Le carré 4 est **sur la trajectoire** de la passe : au pas 1 la passe part et lui arrive dans les jambes (`controle` du carré 4, passe `contree`), **sans ligne `duel` au pas 1**. La suite (le 7 reprend le ballon, nouveaux duels ballon au pied) est produite par le jeu |

Ce qu'il faut savoir :

- **Le compteur dans `./simu match`** : sous la « Défense des tirs », une ligne vide puis deux lignes. `Tacles sans objet (ballon parti au même pas, R114) : …` compte les tacles devenus sans objet dans le match (compté pendant le jeu, rien n'est écrit dans le journal ; une ligne de journal `tacle_sans_objet` pour les voir en visionneuse reste **à valider** par Raphaël, point 102, format à confirmer par le CTO). `Duels au sol au pas d'une frappe du même porteur : 0, attendu 0. CORRECT` relit le journal : il doit valoir 0 sur toute graine. S'il affiche autre chose que `0` et `CORRECT`, copie l'écran et donne-le au CEO.
- **Sur un match** (avant R106 et R107 ; depuis, voir « Compenser un partenaire dépassé » juste après : le match 42 a 9 tacles sans objet, le 18 en a 10) : `./simu match --graine 42` donnait `Match joué : 43535 pas simulés, 5708 événements.`, `Empreinte : a31f.2919.28da`, puis `Tacles sans objet (ballon parti au même pas, R114) : 17` et `Duels au sol au pas d'une frappe du même porteur : 0, attendu 0. CORRECT` ; `./simu match --graine 18` : `44510 pas simulés, 5776 événements.`, `Empreinte : e392.8343.3336`, `Tacles sans objet … : 12`, `… : 0, attendu 0. CORRECT`. Dans le match 42 : 26 tacles (16 ballons gagnés, 7 manqués, 3 fautes ; deux au même pas qu'un dribble), 14 dribbles seuls (6 réussis), 46 buts, 157 tirs, 1531 passes (avant R114 : 37 tacles, dont 6 duels au même pas qu'une passe du même porteur, tous `defenseur_elimine` ; 52 buts, 153 tirs, 1520 passes). Des signaux, jamais des cibles : rien n'a été réglé pour les obtenir.
- **Ce qui a changé ailleurs** : une seule situation sur 105, `s55` en graine 1 : le carré 5 y taclait le 10 au pas même de sa passe et gagnait un ballon déjà parti ; elle retrouve exactement son empreinte d'avant la tâche 2.3c (`8390.94a2.f204`). Les autres, dont S20, S30, S31 à S34, S50 `cran-3`, S53 et S54, n'ont pas bougé. Tous les matchs changent (nouvelles empreintes dans le tableau du haut). Avec la tâche 2.3c éteinte (`MoteurAgents.SansTacleNiDribble`, réservé aux tests), les matchs gardent leurs empreintes d'avant : `23da.9090.8cd2` pour la graine 42, `bb27.28cf.bbce` pour la 18.

## Compenser un partenaire dépassé (R106 et R107, 2026-12-15)

Deux comportements de vrais défenseurs, écrits par `design-tactique` (spécification, section J, « Compenser un partenaire dépassé », sources : fiches de recherche 04 et 05, fiabilité faible à moyenne). **R106** : quand le défenseur qui sort sur le porteur est **dépassé** (le porteur est passé devant lui, plus près du but d'au moins `compensation.marge`, 1 m, valeur sans source), un partenaire placé côté but qui a le porteur à portée **prend le relais au dixième de seconde même** ; s'il n'y a personne, le dépassé continue à poursuivre le porteur, faute de mieux. Le couvreur ne reprend pas non plus la place de celui qu'il couvre. **R107** : un défenseur de la ligne qui se retrouve plus haut que le ballon, avec sa place derrière le ballon, y revient **en courant** au lieu de trottiner, avec le motif de ce qu'il va faire (`alignement`, `couverture`, `fermeture_axe`, `marquage`… : seule son allure change ; `retour` reste le motif du défenseur battu en duel) ; dès qu'il est repassé à hauteur du ballon, il finit à son allure habituelle. Aucun réglage tactique, aucun attribut : le même comportement pour les deux équipes.

| Commande à copier | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation s62 --graine 1` | `80ad.96cd.ec30` (`5700.1878.2d85` avant R115 : le 4 sortait au pas 4) | Le carré jaune 9 avance balle au pied (glissé par la situation, 7 m/s pendant une demi-seconde). Le rond 6, tout près de lui, sort (`Motif : cadrage`) mais le 9 le dépasse aussitôt. **Au pas 2** (`00:00`, depuis R115 ; pas 4 avant), **le rond 4, placé plus bas, sort à sa place** (`Motif : cadrage`) : il peut être devant le 9, côté but, en 9 dixièmes, le 6 en 82 ; le 6 passe en `couverture`. À la fin (`00:04`), le 4 est posé à 2 m devant le 9, entre lui et le but, en (44,5 ; 0), depuis le pas 17 ; le 6 est posé en (45,25 ; 1,5), lui aussi plus près du but que le 9, décalé sur le côté, depuis le pas 19 (20 avant R115). Aucune ligne `duel`. Terminal : `40 pas simulés, 3 événements.` |
| `./simu situation s62-sans-compensation --graine 1` | `ea53.1492.2e61` | La même scène, R106 et R107 éteintes (et R115 avec elles, depuis le 2026-12-15 : la scène reste « comme avant R106 ») : le 6 reste le défenseur qui sort et poursuit le 9 par derrière ; le 4 ne sort pas au pas 4. Le 4 ne sort qu'au pas 26, le 6 de nouveau au pas 36 ; à la fin, aucun des deux n'est posé. Aucune ligne `duel` |
| `./simu situation s62-seul --graine 1` | `b4ee.6ccf.ad2b` | Sans le rond 4 : personne ne peut prendre le relais, le 6, dépassé, reste le défenseur qui sort, faute de mieux, aux pas 1, 6, 11, … 36. Aucune ligne `duel` |
| `./simu situation s57 --graine 1` | `8ec6.b6cf.9b8e` | Le carré 9 est arrêté avec le ballon. Le rond 6 est plus près de lui, mais 3 m plus haut : dépassé. **C'est le rond 4, placé plus bas, qui sort** (`Motif : cadrage`) et se pose en (38 ; 0), à 2 m devant le 9 ; le 6 vient couvrir, en (38,5 ; 1,5), plus près du but que le 9 (`Motif : couverture`) ; en chemin il passe tout près du 9, mais ne lui reprend jamais sa place. Aucune ligne `duel`. Terminal : `40 pas simulés, 3 événements.` |
| `./simu situation s57-sans-compensation --graine 1` | `b34b.4097.4e94` | La même scène, R106 éteinte (et R115 avec elle, depuis le 2026-12-15) : le 6, le plus proche, sort, alors qu'il est dépassé, et passe au travers du 9 (le moteur n'a pas de collision) pour se poser en (38 ; 0) au pas 18 ; le 4 couvre, en (38,5 ; 1,5). Aucune ligne `duel` |
| `./simu situation s57-ligne --graine 1` | `23f8.1d6e.254c` | Le carré 9 est arrêté avec le ballon à 30 m du but bleu. Le rond 4, défenseur de la ligne, est 11 m plus haut que le ballon : **il court** vers sa place dans la ligne (`Motif : alignement` tout du long) jusqu'à repasser à hauteur du ballon, au pas 24, puis finit au trot et se pose au pas 33 |
| `./simu situation s57-ligne-sans-compensation --graine 1` | `3910.9be0.a13e` | La même scène, R107 éteinte : le 4 trottine tout du long (`Motif : alignement`), repasse à hauteur du ballon au pas 28 seulement, se pose au pas 37 |

Ce qu'il faut savoir :

- **Les compteurs dans `./simu match`** (avant R115 ; depuis, la première ligne est remplacée par les six lignes de R115, voir « Qui sort sur le porteur » juste après) : après les deux lignes des tacles sans objet, une ligne vide puis deux lignes, comptées pendant le jeu (rien n'est écrit dans le journal, l'empreinte n'en dépend pas). `Relais de compensation (R106, cas (e)) : …` compte les fois où un partenaire a pris le relais d'un défenseur dépassé, et, à côté, les désignations où un joueur dépassé, le plus rapide, a cédé la place à un joueur côté but. `Retours de ligne en course (R107) : … joueurs-pas (… s de course cumulées)` compte, pas par pas, les défenseurs de la ligne qui reviennent en courant (ceux pour qui les conditions de R107 sont vraies ; leur motif n'y entre pas, puisque R107 ne le change pas). Des signaux, jamais des cibles : aucune n'a de valeur attendue.
- **Sur un match** (avant R115 ; depuis, voir « Qui sort sur le porteur » juste après) : `./simu match --graine 42` donnait `Match joué : 42498 pas simulés, 5671 événements.`, `Empreinte : 5f64.729b.7f25`, `Tacles sans objet (ballon parti au même pas, R114) : 9`, `Duels au sol au pas d'une frappe du même porteur : 0, attendu 0. CORRECT`, puis `Relais de compensation (R106, cas (e)) : 200 ; désignations où un joueur dépassé a cédé la place : 655` et `Retours de ligne en course (R107) : 8031 joueurs-pas (803,1 s de course cumulées)`. `./simu match --graine 18` : `45283 pas simulés, 5677 événements.`, `Empreinte : f75c.e36f.bc40`, `Tacles sans objet … : 10`, puis `Relais de compensation (R106, cas (e)) : 228 ; désignations où un joueur dépassé a cédé la place : 731` et `Retours de ligne en course (R107) : 8115 joueurs-pas (811,5 s de course cumulées)`. Dans le match 42 : 26 tacles (15 ballons gagnés, 8 manqués dont un au même pas qu'un dribble, 3 fautes), 15 dribbles seuls (8 réussis), 35 buts, 134 tirs dont 30 contrés, 1500 passes (au premier code de R107, avec le motif `retour` : 27 tacles, 11 dribbles seuls, 39 buts, 143 tirs dont 24 contrés, 1484 passes ; avec R114 : 26 tacles, 14 dribbles seuls, 46 buts, 157 tirs dont 43 contrés, 1531 passes). Des signaux, jamais des cibles : rien n'a été réglé pour les obtenir.
- **Ce qui a changé ailleurs** : 4 situations sur 114 en graine 1 : `s14-courte`, `s14-longue` et `s27-engagement` (un relais de R106, et des défenseurs qui reviennent en courant) ; `s55-fort` (au pas 25, le carré 5, un centimètre plus haut que le ballon, revient en courant : un centimètre de différence, les mêmes événements). Nouvelles empreintes dans les tableaux plus haut, l'ancienne entre parenthèses. `s25`, `s50-ballon-bas`, `s56-part`, `s61-tir` et `s61-jambes` gardent leur empreinte : au premier code de R107 (motif `retour`), elles changeaient, et pour les quatre premières seul ce motif changeait. Tous les matchs changent. Le défenseur de la ligne qui ferme l'axe ou couvre et revient en courant garde son motif : il est lu comme couvreur par la désignation (le couvreur ne reprend pas la place de celui qu'il couvre) et compté en `couverture` ou `fermeture de l'axe` dans la « Défense des tirs ». L'empreinte des réglages devient `05d4.662e.9b13` : une valeur nouvelle, `compensation.marge` (1 m, sans source). Avec R106 et R107 éteintes (`MoteurAgents.SansCompensation`, réservé aux tests), les 114 situations d'avant et les matchs gardent leurs empreintes d'avant (`a31f.2919.28da` pour la graine 42, `e392.8343.3336` pour la 18 : fichier `tests/references/empreintes-avant-compensation.json`) ; avec la tâche 2.3c éteinte (`MoteurAgents.SansTacleNiDribble`, qui éteint aussi R106 et R107) : `23da.9090.8cd2` et `bb27.28cf.bbce`.
- **Des scènes où personne ne peut tacler** : dans `s57`, `s57-sans-compensation`, `s62`, `s62-sans-compensation` et `s62-seul` (et dans `s63` et ses variantes, plus bas), les ronds 4 et 6 ont `tacle` à 0 et le carré 9 `dribble` à 100 (le reste à 50). Leur chance de gagner un tacle ne dépasse jamais 0,15, sous le plus petit seuil où ils osent tacler (0,30) : aucune ligne `duel` ni `faute` sur les 40 pas, et ces scènes montrent seulement qui sort et qui couvre, comme le programme de contrôle `specs/moteur-de-match/calculs/compensation_tete_tir.py`. `s57-ligne` n'est pas touchée.

## Qui sort sur le porteur (R115, 2026-12-15)

Un défaut de logique vu dans le match 42 et corrigé à la demande de Raphaël (spécification R115, écrite par `design-tactique` ; sources : fiches de recherche 02 et 04, « the nearest player has to sprint towards the ball », « get back goal-side », le défenseur qui sort vise un point entre le porteur et le but ; fiabilité moyenne). Avant, le défenseur qui sortait sur le porteur était choisi parmi ceux qui l'avaient **déjà** à 8 m d'eux, le plus proche d'abord : un milieu passé par le porteur, qui lui courait après de dos, restait désigné, et le défenseur central vers qui le porteur courait n'était que `couverture`. **Depuis R115**, on regarde **où le porteur sera** (sa position plus sa vitesse) et le point où l'on doit le cadrer, 2 m devant lui côté but ; pour chaque défenseur de champ, on cherche le premier dixième de seconde où il peut y être (course départ arrêté, sa vitesse et son accélération). Est **de rang 1** celui dont la course jusqu'à ce point tient dans son rayon de sortie (8 m au cran 3) ; **de rang 2**, faute de mieux, celui qui a seulement le porteur dans ce rayon. On choisit d'abord un rang 1, puis le plus tôt arrivé ; à égalité, celui qui est déjà désigné, puis la course la plus courte, puis le plus petit numéro. Et dès qu'un autre est de rang 1 alors que le désigné ne l'est pas, il prend sa place au dixième de seconde même (le cas (e) de R106, relu). Aucun réglage nouveau, aucune valeur changée ; le même comportement pour les deux équipes.

| Commande à copier | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation s63 --graine 1` | `51ab.75ff.3d12` | Le carré jaune 9 avance balle au pied vers le but bleu (glissé par la situation, 5 m/s pendant deux secondes, de (50 ; 0) à (40 ; 0)). Le rond 7, milieu, est **derrière lui** ; le rond 3, défenseur central, est plus bas, à 13 m. Au pas 1, personne ne peut être devant le 9 à moins de 8 m de course : le 7, qui a le 9 à portée, sort, faute de mieux (`Motif : cadrage`), le 3 couvre. **Au pas 2 (`00:00`), le 3 sort à sa place** (`Motif : cadrage`) : il peut être devant le 9, en (40 ; 0), en 15 dixièmes (16 depuis la retouche du va-et-vient, qui compte le freinage du bout ; même scène, même empreinte) ; le 7 passe en `couverture`. Le 3 reste celui qui sort jusqu'au bout. À la fin (`00:04`), le 3 est en (37,88 ; 0,16), presque posé à 2 m devant le 9 ; le 7 est posé en (46,75 ; 1,5) depuis le pas 28. Aucune ligne `duel`. Terminal : `40 pas simulés, 3 événements.` |
| `./simu situation s63-sans-regle --graine 1` | `b884.df5f.89d9` | La même scène, R115 éteinte (comme avant) : le 7 sort au pas 1 et poursuit le 9 de dos ; au pas 6, personne ; le 3 ne sort qu'au **pas 11** (`00:01`), quand le 9 est arrivé à 8 m de lui. À la fin, le 3 est posé en (38 ; 0) depuis le pas 36, le 7 en (46,75 ; 1,5) depuis le pas 37 |
| `./simu situation s63-arret --graine 1` | `43f3.8425.9609` | Le 9 est arrêté en (50 ; 0). Le 7, derrière lui, arrive le premier au point qui le cadre, (48 ; 0), **en passant au travers du 9** (le moteur n'a pas de collision) : il sort à chaque fois, jamais le 3. Le 7 est posé en (48 ; 0) depuis le pas 24, le 3 en (46,75 ; 1,5) depuis le pas 28 (`Motif : couverture`). Que le milieu passe au travers du porteur est un point à valider par Raphaël (106) |
| `./simu situation s63-arret-sans-regle --graine 1` | `43f3.8425.9609` | La même scène arrêtée, R115 éteinte : **la même empreinte**, le 7 sort à chaque fois. La spécification attendait que le 3 sorte vers le pas 18 ; le programme de contrôle et le moteur disent non : quand le 3 arrive à 8 m du 9, le 7 est déjà repassé devant le 9 et n'est plus dépassé |
| `./simu situation s63-miroir --graine 1` | `5944.1b49.084a` | La même scène pour l'autre équipe, tournée d'un demi-tour : le rond bleu 9 avance vers le but jaune, le carré 7 sort au pas 1, **le carré 3 au pas 2**, puis le 3 jusqu'au bout ; chaque pastille est, à chaque pas, à la place tournée de celle de `s63` |

Ce qu'il faut savoir :

- **Les compteurs dans `./simu match`** (depuis le tour 2 de R115, cinq lignes de plus : voir la section suivante) : après les deux lignes des tacles sans objet, une ligne vide puis six lignes (comptées pendant le jeu, rien n'est écrit dans le journal, l'empreinte n'en dépend pas), puis la ligne de R107. Des signaux, jamais des cibles, sauf la dernière des six, qui est un test de logique :
  - `Pas avec un défenseur désigné : … ; dont en cadrage : …` ;
  - `Cadreurs dépassés (plus loin de leur but que le porteur, de plus de compensation.marge) : N sur M pas en cadrage (p %)` puis `dont avec un autre défenseur non dépassé à 15 m du ballon ou moins : …` (la mesure du CEO qui a fait voir le défaut) ;
  - `Désignations au rang 2 (faute de mieux) : … ; relais par le cas (e) relu : …` ;
  - `Allers-retours (la place rendue à celui qui l'avait juste avant, même porteur) : …` ;
  - `Pas où le désigné n'est pas de rang 1 alors qu'un autre l'est (test 23) : 0, attendu 0. CORRECT`. S'il affiche autre chose que `0` et `CORRECT`, copie l'écran et donne-le au CEO.
- **Sur un match, depuis R113** (le tir de loin faute de mieux, 2026-12-15 ; retouche du va-et-vient éteinte) : `./simu match --graine 42` donne `Match joué : 41890 pas simulés, 5397 événements.`, `Empreinte : 6adb.4c65.52ef`, `Tacles sans objet (ballon parti au même pas, R114) : 8`, puis `Cadreurs dépassés … : 1945 sur 12422 pas en cadrage (15,7 %) (A 939, B 1006) ; dont avec un autre défenseur non dépassé à 15 m du ballon ou moins : 1793 (A 865, B 928)`, `Désignations au rang 2 (faute de mieux) : 722 (A 354, B 368) ; relais par le cas (e) relu : 425 (A 199, B 226)`, `Allers-retours … : 81 (A 31, B 50)`, `… (test 23) : 0, attendu 0. CORRECT`, et `Retours de ligne en course (R107) : 12342 joueurs-pas (1234,2 s de course cumulées)`. `./simu match --graine 18` : `42323 pas simulés, 5499 événements.`, `Empreinte : 6902.564c.223a`, `1919 sur 12201 pas en cadrage (15,7 %)`, rang 2 `679`, relais `400`, allers-retours `70 (A 31, B 39)`, `Retours de ligne en course (R107) : 12066 joueurs-pas (1206,6 s de course cumulées)`. Des relevés, pas des cibles.
- **Avant R113, depuis R112** (fin de la tâche 2.4) : `./simu match --graine 42` donnait `Match joué : 42068 pas simulés, 5397 événements.`, `Empreinte : b5b8.face.35d0`, `Tacles sans objet (ballon parti au même pas, R114) : 14`, puis `Cadreurs dépassés … : 1939 sur 13007 pas en cadrage (14,9 %) (A 1085, B 854) ; dont avec un autre défenseur non dépassé à 15 m du ballon ou moins : 1805 (A 998, B 807)`, `Désignations au rang 2 (faute de mieux) : 665 (A 372, B 293) ; relais par le cas (e) relu : 447 (A 235, B 212)`, `Allers-retours … : 64 (A 37, B 27)`, `… (test 23) : 0, attendu 0. CORRECT`, et `Retours de ligne en course (R107) : 11333 joueurs-pas (1133,3 s de course cumulées)`. `./simu match --graine 18` : `42153 pas simulés, 5402 événements.`, `Empreinte : f333.a40f.607d`, `2048 sur 13417 pas en cadrage (15,3 %)`, rang 2 `794`, relais `442`, allers-retours `92 (A 53, B 39)`, `Retours de ligne en course (R107) : 12616 joueurs-pas (1261,6 s de course cumulées)`. Des relevés, pas des cibles.
- **Sur un match, avec le jeu de tête, avant R112** (première moitié de la tâche 2.4, 2026-12-15) : `./simu match --graine 42` donnait `Match joué : 41723 pas simulés, 5256 événements.`, `Empreinte : 8a99.2ff2.31e8`, `Tacles sans objet (ballon parti au même pas, R114) : 11`, puis `Cadreurs dépassés … : 1838 sur 12664 pas en cadrage (14,5 %) (A 1009, B 829) ; dont avec un autre défenseur non dépassé à 15 m du ballon ou moins : 1640 (A 893, B 747)`, `Désignations au rang 2 (faute de mieux) : 691 (A 388, B 303) ; relais par le cas (e) relu : 401 (A 216, B 185)`, `Allers-retours … : 85 (A 50, B 35)`, `… (test 23) : 0, attendu 0. CORRECT`, et `Retours de ligne en course (R107) : 13040 joueurs-pas (1304,0 s de course cumulées)`. `./simu match --graine 18` donnait `42367 pas simulés, 5579 événements.`, `Empreinte : 2f53.b0d6.98b5`, `2087 sur 13093 pas en cadrage (15,9 %)`, rang 2 `768`, relais `438`, allers-retours `104 (A 62, B 42)`, `Retours de ligne en course (R107) : 10604 joueurs-pas (1060,4 s de course cumulées)`. Des relevés, pas des cibles.
- **Sur un match, avec R115 du 15, avant le jeu de tête** (la retouche du va-et-vient étant éteinte par défaut ; ses chiffres, une fois allumée, sont dans la section suivante) : `./simu match --graine 42` donnait `Match joué : 42837 pas simulés, 5506 événements.`, `Empreinte : b318.a678.e3f9`, `Tacles sans objet (ballon parti au même pas, R114) : 11`, puis `Cadreurs dépassés … : 1967 sur 13210 pas en cadrage (14,9 %) (A 872, B 1095) ; dont avec un autre défenseur non dépassé à 15 m du ballon ou moins : 1827 (A 826, B 1001)`, `Désignations au rang 2 (faute de mieux) : 724 (A 325, B 399) ; relais par le cas (e) relu : 447 (A 208, B 239)`, `Allers-retours … : 84 (A 44, B 40)`, `… (test 23) : 0, attendu 0. CORRECT` et `Retours de ligne en course (R107) : 12281 joueurs-pas (1228,1 s de course cumulées)`. Le même match avec R115 éteinte (mesuré par les mêmes compteurs, dans un test) : 3279 cadreurs dépassés sur 12168 pas en cadrage (26,9 %), dont 3161 avec un autre à 15 m, et 26 allers-retours ; le CEO avait trouvé 28 % en lisant le journal (cadreur plus loin de son but que le ballon). `./simu match --graine 18` : `42444 pas simulés, 5587 événements.`, `Empreinte : 8708.c627.e00f`, `Tacles sans objet … : 25`, `1976 sur 13324 pas en cadrage (14,8 %)` (28,5 % R115 éteinte), 742 au rang 2, 466 relais, 78 allers-retours (22 R115 éteinte), test 23 à 0. Dans le match 42 : 39 buts, 110 tirs dont 12 contrés et 108 ouverts, 26 tacles (18 ballons gagnés, 5 manqués, 3 fautes), 16 dribbles seuls (9 réussis), 1452 passes (avant R115 : 35 buts, 134 tirs dont 30 contrés et 126 ouverts, 26 tacles, 15 dribbles seuls, 1500 passes). Dans le match 18 : 38 buts et 105 tirs dont 16 contrés (avant : 50 buts et 145 tirs dont 26 contrés). Des signaux, jamais des cibles : rien n'a été réglé pour les obtenir.
- **Ce qui a changé ailleurs, avec R115 du 15** (la retouche du va-et-vient, si on l'allume, en change huit de plus : voir la section suivante) : 16 situations sur 121 en graine 1, toutes parce que le défenseur qui sort n'est plus le même ou sort plus tôt (le premier écart, à chaque fois, est une désignation ; tout ce qui la précède est identique). Les événements ne changent pas dans `s27-engagement`, `s28` et `s55-sans-anticipation` ; ils changent dans `s14-courte`, `s14-longue`, `s24`, `s27`, `s29-loin`, `s31`, `s50-ballon-bas`, `s50-cran-3`, `s55-fort`, `s56`, `s56-fort`, `s56-part` et `s62`. Nouvelles empreintes dans les tableaux plus haut, l'ancienne entre parenthèses. `s57`, `s62-seul` et toutes les autres gardent la leur. Tous les matchs changent ; l'empreinte des réglages ne change pas (`05d4.662e.9b13`).
- **Un joueur glissé par la situation a désormais la vitesse de son glissement du dixième de seconde d'avant** : au premier pas d'un glissement, il est encore à l'arrêt (avant, il avait sa vitesse dès ce pas). Sans cela, `s62` et `s63` ne montrent rien : le défenseur ne voit le porteur avancer qu'à partir du pas 2. Cela ne change aucune empreinte d'avant.
- **Pour revenir à « comme avant »** : la clé `regles_eteintes` d'une situation accepte `acces_au_point_de_cadrage` (c'est ce que font `s63-sans-regle` et `s63-arret-sans-regle`) ; `s57-sans-compensation` et `s62-sans-compensation` l'éteignent aussi, pour rester « comme avant R106 ». Dans les tests, `MoteurAgents.SansAccesAuPointDeCadrage` (jamais réglé par le jeu) redonne les 121 situations et les matchs d'avant (`5f64.729b.7f25` pour la graine 42, `f75c.e36f.bc40` pour la 18 : fichier `tests/references/empreintes-avant-cadrage.json`) ; avec `SansCompensation` en plus, ceux d'avant R106 (`a31f.2919.28da`, `e392.8343.3336`). `SansTacleNiDribble` ne l'éteint pas : un interrupteur par règle.

## Le va-et-vient de celui qui sort (retouche de R115, tour 2, 2026-12-15 : codée, éteinte par défaut)

**Éteinte dans le jeu** (décision de Raphaël du 2026-12-15) : sur un match, cette retouche fait **monter** les allers-retours (84 → 136 pour la graine 42) et la part des cadreurs dépassés (14,9 % → 25,9 %) au lieu de les faire baisser. Le jeu joue donc R115 telle que codée le 15 (`./simu match --graine 42` : `Empreinte : b318.a678.e3f9` le 15, `8a99.2ff2.31e8` depuis le jeu de tête, tâche 2.4). La retouche reste dans le code, pour la regarder : `./simu match --graine 42 --avec-retouche-du-va-et-vient` (pour ce match seulement), ou `./simu situation s64 --graine 1` (le fichier de la situation l'allume). Ce qui suit décrit la retouche **allumée**.

Un défaut de R115 relevé par la Qualité dans le match 42 : avec un porteur qui ne change pas de vitesse, la place de celui qui sort sur lui passait de l'un à l'autre, puis revenait (allers-retours). Cause : chaque défenseur était jugé comme s'il partait arrêté, alors qu'un joueur lancé dans l'autre sens doit d'abord freiner et faire demi-tour. Spécification de `design-tactique` (R115, retouche du tour 2) ; aucun réglage nouveau, aucune valeur changée, aucune règle « le plus proche » posée à l'avance. Ce qui change :

1. **Le temps pour arriver au point de cadrage** est celui d'une copie du joueur, **lancée à sa vitesse** du moment, qui court vers ce point et **s'y pose** (accélération, freinage, demi-tour compris, la même règle de course que sur le terrain). La course comptée est le chemin qu'elle fait.
2. **Le désigné est jugé sur sa propre cible** (cadrer, couper ou presser), pas sur le point de cadrage.
3. **Le désigné garde la place tant qu'il n'est pas dépassé** : à la désignation des cinq dixièmes, il reste s'il est de rang 1, ou de rang 2 quand personne d'autre n'est de rang 1.
4. **Au rang 2**, faute de mieux, c'est celui qui peut atteindre le porteur le plus tôt.
5. **Aucune marge** ajoutée pour garder la place.

| Commande à copier | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation s64 --graine 1` | `2744.ec03.b153` | Le carré jaune 9 avance balle au pied vers le but bleu, à vitesse constante, du début à la fin (glissé par la situation de (50 ; 0) à (28,55 ; 0)). Le rond 3, milieu, est derrière lui ; le rond 4, défenseur central, **remonte dans le mauvais sens** à 4,4 m/s pendant six dixièmes (glissé), puis décide seul (clé `puis_libre`). La retouche est allumée par la clé `regles_allumees` du fichier. Le 3 sort au pas 1 (`Motif : cadrage`) et **garde la sortie au pas 6** ; personne au pas 11 ; le 4 sort aux pas 16, 21 et 26 (faute de mieux : il n'arrive jamais à temps devant le 9) ; personne aux pas 31 et 36. **Aucun aller-retour.** Aucune ligne `duel`. Terminal : `40 pas simulés, 3 événements.` |
| `./simu situation s64-regle-du-15 --graine 1` | `a288.1143.fe76` | La même scène, retouche éteinte, comme dans le jeu (R115 telle qu'écrite le 15 : pas de clé `regles_allumees`) : le 3 au pas 1, **le 4 dès le pas 6** (jugé comme s'il partait arrêté, il paraît à 6 m alors qu'il court dans l'autre sens), personne au pas 11 (en freinant il perd sa place), le 4 de nouveau au pas 16, personne au pas 31. C'est la trace du flottement ; ce n'est pas un aller-retour au sens strict (A, puis B, puis A) : le programme de contrôle le note en ÉCART, et le CEO l'a gardé ainsi. La preuve du défaut est un test sur photos (test 31 : 49 positions où l'ancienne règle met un joueur au rang 1 à tort, 0 avec la retouche) |

Ce qu'il faut savoir :

- **Les compteurs dans `./simu match`**, après les six lignes de R115 (des signaux, jamais des cibles ; ils s'affichent aussi quand la retouche est éteinte) :
  - `Pas où le désigné, au pas de sa désignation, reçoit une option dont la cible est hors de son rayon (cas limite de la retouche) : …` : un cas que la spécification dit rare ; il est compté à part du test 23, qui reste à `0, attendu 0. CORRECT` ;
  - `Changements de désigné, même porteur (h) : … : cas (e) relu …, période …, désigné qui ne peut plus l'être … ; allers-retours pour 100 changements : …` ;
  - `Allers-retours rangés par le test du porteur figé (i) : porteur …, cible …, course …` : « porteur » si l'aller-retour vient de ce que le porteur a changé de vitesse (avec la vitesse qu'il avait quand il a été désigné, celui qui rend la place serait resté au rang 1), « cible » si celui qui rend la place ne cadrait pas (il pressait ou coupait une ligne), « course » sinon ;
  - `Retouche du va-et-vient (tour 2) : éteinte par défaut (R115 du 15) ; pour l'allumer : --avec-retouche-du-va-et-vient` dans le jeu ; `Retouche du va-et-vient (tour 2) : allumée` avec l'option ;
  - `Détail de chaque aller-retour (j) écrit dans : sorties/matchs/match-42.allers-retours.txt` : un fichier texte, une ligne par aller-retour (pas, équipe, porteur, les deux joueurs, ce qui a causé chaque changement, l'écart au rayon de chacun). Il ne touche pas au journal.
- **Sur un match, retouche allumée** (depuis R112, fin de la tâche 2.4, pour la graine 18 : `./simu match --graine 18 --avec-retouche-du-va-et-vient` donne `Empreinte : bd1b.41e4.7032`, `3357 sur 12940 pas en cadrage (25,9 %)`, rang 2 `1412`, relais `706`, `Allers-retours … : 142 (A 69, B 73)`, `Retours de ligne en course (R107) : 11716 joueurs-pas` ; avec le jeu de tête avant R112, il donnait `Empreinte : 8e7f.e63b.43a2`, `3484 sur 13435 pas en cadrage (25,9 %)`, rang 2 `1500`, relais `650`, `Allers-retours … : 139 (A 81, B 58)`, `Retours de ligne en course (R107) : 9293 joueurs-pas` ; les nombres qui suivent, pour la graine 42, sont ceux d'avant le jeu de tête) : `./simu match --graine 42 --avec-retouche-du-va-et-vient` donnait `Match joué : 42829 pas simulés, 5347 événements.`, `Empreinte : 9630.0fb4.e57f`, la ligne `Retouche du va-et-vient (R115, tour 2) allumée par l'option --avec-retouche-du-va-et-vient : éteinte dans le jeu, l'empreinte n'est pas celle du jeu.`, `Cadreurs dépassés … : 3318 sur 12817 pas en cadrage (25,9 %)`, `Désignations au rang 2 (faute de mieux) : 1419 … ; relais par le cas (e) relu : 667`, `Allers-retours … : 136 (A 67, B 69)`, `… (test 23) : 0, attendu 0. CORRECT`, `… (cas limite de la retouche) : 2 (A 2, B 0)`, `Changements de désigné, même porteur (h) : 762 …`, `… (i) : porteur 43, cible 2, course 91`. `./simu match --graine 18 --avec-retouche-du-va-et-vient` : `Empreinte : 348f.8056.472f`, 3446 cadreurs dépassés sur 13022 (26,5 %), 1505 au rang 2, 661 relais, 136 allers-retours, test 23 à 0. **Avec R115 du 15**, c'était 84 allers-retours et 14,9 % de cadreurs dépassés pour la graine 42, 78 et 14,8 % pour la 18 : **la retouche n'a pas fait baisser les allers-retours sur un match, ils ont augmenté**, et la part des cadreurs dépassés a presque doublé. La plupart sont rangés « course » : le désigné court vers le point de cadrage du moment, prend de la vitesse vers le porteur, puis sa copie lancée doit freiner et faire demi-tour pour le nouveau point, et il perd le rang 1. C'est signalé à `design-tactique` et `design-equilibrage` ; rien n'a été réglé pour changer ces chiffres, et Raphaël a décidé de garder la retouche éteinte. Dans le match 42 : 117 tirs dont 14 contrés et 112 ouverts (110, 12 et 108 avec R115 du 15).
- **Ce qu'elle change, allumée** : 8 situations sur 126 en graine 1 : `s14-courte`, `s14-longue`, `s24`, `s27`, `s27-engagement`, `s29-loin`, `s50-ballon-bas` et `s55-fort` (qui retrouve l'empreinte d'avant R115). Dans les tableaux plus haut, l'empreinte du jeu vient d'abord, celle de la retouche allumée à la fin de la case. `s57`, `s62`, `s63` et leurs variantes gardent la leur. Tous les matchs changent ; l'empreinte des réglages ne change pas (`05d4.662e.9b13`).
- **La clé `puis_libre`** (facultative, dans un déplacement de joueur) : `"du_pas": 1, "au_pas": 6, "puis_libre": true` glisse le joueur du pas 1 au pas 6, puis le laisse décider seul, avec la vitesse de son glissement. Elle est refusée, avec un message en français et un exemple, sur le ballon ou sur un déplacement sans aucun pas (`du_pas` égal à `au_pas`).
- **Pour l'allumer** : dans une situation, la clé facultative `regles_allumees` (`"regles_allumees": ["retouche_du_va_et_vient"]`, c'est ce que fait `s64`) ; dans `./simu match`, l'option `--avec-retouche-du-va-et-vient` (pour ce match seulement ; `./simu rejouer` ne l'a pas, il rejoue le jeu : juste après un match joué avec l'option, il répond donc `Identique au journal enregistré : NON`, ce qui est attendu ; relance `./simu match --graine 42` sans l'option pour retrouver `OUI`) ; dans les tests, `MoteurAgents.AvecRetoucheDuVaEtVient`. Sans eux, et avec le jeu de tête éteint (`MoteurAgents.SansJeuDeTete`, tests seulement), le jeu redonne les 126 situations et les matchs de R115 du 15 (`b318.a678.e3f9` pour la graine 42, `8708.c627.e00f` pour la 18 : fichier `tests/references/empreintes-avant-retouche.json`) ; avec `SansAccesAuPointDeCadrage` en plus, ceux d'avant R115 (`5f64.729b.7f25`, `f75c.e36f.bc40`). L'interrupteur `SansRetoucheDuVaEtVient` du tour 2 est retiré, et `regles_eteintes` n'accepte plus `retouche_du_va_et_vient` (message d'erreur en français, avec un exemple).

## Le jeu de tête (tâche 2.4 : R85, R86, R108 à R112, 2026-12-15)

Avant, personne ne jouait jamais de la tête sur un centre : les joueurs allaient attendre le ballon là où il touche le sol, où il arrive dans les pieds. Les vrais défenseurs vont à sa rencontre et cherchent le premier contact ; devant leur but, ils dégagent haut, large et loin (spécification R108 à R111, écrite par `design-tactique` ; source : fiche de recherche `recherche/tactique/05`, H1 et H2 ; fiabilité moyenne). Ce qui change :

1. **Aller au ballon (R108).** Quand un ballon en l'air est disputé (un joueur de chaque équipe est envoyé vers lui), le joueur envoyé est celui qui peut le jouer de la tête le plus tôt sur sa trajectoire, et il court vers ce point (son « point de tête »), pas vers le point de chute. Le partenaire visé par une passe reste envoyé.
2. **Le duel aérien (R85)**, écrit dans la spécification depuis longtemps, est codé : deux joueurs de champ des deux équipes sous un ballon qui redescend à hauteur de tête (entre 1 m et 2,6 m) se le disputent ; la chance dépend de la taille, de la détente et du timing. Ligne `duel`, sorte `aerien`.
3. **La tête seule (R109)** : un joueur envoyé, seul sous le ballon, le joue de la tête, sans duel.
4. **Dégager ou remettre (R110, R111)** : à 25 m de son but ou moins (la zone de danger), la tête dégage : le ballon repart en l'air, de la hauteur de la tête, vers l'extérieur et loin du but, et retombe 15 m plus loin (`duel_aerien.distance_degagement`, valeur nouvelle, **sans source**). Ailleurs, elle remet le ballon au sol vers le partenaire le plus proche (R86).
5. **Une ligne `tete`** dans le journal pour toute tête : le joueur, le point, la hauteur, l'issue (`degagement` ou `remise`), `duel` (`oui` ou `non`) et `point_vise`. Le dégagement de la tête n'écrit pas de ligne `degagement` (celle-là reste celle du pied).
6. **Couvrir celui qui va au duel (R112, seconde moitié de la tâche)** : dans l'équipe qui défend, tant que le ballon est disputé, le joueur envoyé au ballon compte comme le défenseur qui sort, pour la couverture seulement. Loin du but (ballon à plus de 25 m), un partenaire glisse à mi-chemin de la place qu'il a quittée (R79) ; près du but, il se pose **4 m derrière son point de tête, sur la ligne vers le but** (R101), `Motif : couverture`. Le couvreur est choisi par ces deux règles, comme pour tout défenseur qui sort ; un partenaire qui garde un attaquant proche le garde (« marquer avant de couvrir », retouche du 14) et ne couvre pas. L'équipe qui attaque ne reçoit rien. Source : fiche `recherche/tactique/05`, H1 (« mark, cover and defend the goal »), fiche 04, G3 (le deuxième défenseur couvre) ; fiabilité moyenne ; **sans source** : la place exacte du couvreur (les 4 m de R101 repris). Le moteur passe à la **version 2** (étape 2 construite) : `Moteur agents, version 2` dans l'en-tête et sur le bandeau ; l'empreinte d'un match ne dépend pas de ce numéro.

| Commande à copier | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation s58 --graine 1` | `034f.1c48.8d7d` (`0703.3aaf.542c` avant R112) | Près du but bleu (à gauche). Le carré jaune 7, sur le côté, centre vers le point de penalty. Le rond 4, placé sous la trajectoire, avance d'un mètre vers le ballon (`Motif : interception`) et le joue **de la tête au pas 15** (`00:01`), ballon à 2,60 m : ligne `tete · Équipe A n° 4 → degagement`, aucune ligne `duel`. Le ballon repart **en l'air** vers le côté et loin du but (point visé (17,15 ; 18,44), à 25 m du but au lieu de 11 m), monte à 5,7 m et retombe au pas 34. Le rond 5, plus près du point de chute, **ne va pas** au ballon : il **couvre** le rond 4 (R112). Clique sur la pastille du rond 5 et fais glisser la barre du temps (le compteur dit `pas N sur 60`) : aux pas 3 et 4, `Motif : couverture`, il glisse vers la place du rond 4 ; aux pas 5 et 6, `Motif : marquage` (le carré 9 est à moins de 8 m de sa place : il le garde) ; du pas 7 au pas 14, de nouveau `Motif : couverture` : il court vers le point situé 4 m derrière le point de tête, côté but, (5,92 ; 2,89). Il n'y arrive pas avant la tête (à 2,5 m au pas 14), parce qu'il a d'abord marqué le carré 9. Après la tête, plus de couverture. Toute graine donne la même tête ; la direction exacte du dégagement change avec la graine (une petite erreur tirée au sort) |
| `./simu situation s58-sans-regle --graine 1` | `265b.f9cf.07c5` | La même scène, R108 à R112 éteintes (clé `regles_eteintes`), comme avant : le rond 5 et le carré 9 courent vers le point de chute ; le ballon arrive dans les pieds : le rond 5 le **contrôle du pied** au pas 18, ballon à 0,34 m. Aucune ligne `tete` |
| `./simu situation s58-duel --graine 1` | `71af.c9ab.ebfe` (`d316.179e.866f` avant R112 ; mêmes événements, le rond 5 couvre pendant le vol) | Le carré 9 est collé au rond 4 : les deux vont au même point ; au pas 15, ligne `duel` (sorte `aerien`) puis ligne `tete`. Graine 1 : le carré 9 gagne et **remet** au sol vers le but bleu (aucun partenaire à moins de 15 m). Graine 4 (`0c09.8dea.3861` ; `050e.0a8d.3529` avant R112) : le rond 4 gagne et **dégage**. Une chance sur deux chacun (tailles égales) |
| `./simu situation s35 --graine 1` | `f63e.91a1.bf16` (`af19.1a8e.fdee` avant R112) | Le rond 7 lobe le ballon à 45 m vers le rond 10 (190 cm), marqué par le carré 4 (170 cm). Les deux font un mètre et demi vers le ballon et l'attendent ; au pas 29 (`00:02`), duel aérien à 2,60 m de haut, gagné par le rond 10 (environ quatre fois sur cinq) : la tête part **au sol** vers le rond 11 (`remise`). Pendant le vol, le carré 5 **couvre** le carré 4, qui va au duel (`Motif : couverture`, R112) ; aucun rond ne couvre : l'équipe qui a le ballon ne reçoit pas cette règle. Graine 13 (`fa87.2be5.a4d5` ; `0387.67ce.d19f` avant R112) : le carré 4 gagne ; à 23 m de son but, il **dégage** : le ballon repart en l'air vers (71,57 ; −10,61), à 35 m de son but |
| `./simu situation s35-30m --graine 1` | `eefc.8517.e863` (`45a9.d254.1b99` avant R112) | Une passe de 30 m : pas de duel, mais le rond 10 avance de 4,5 m et joue le ballon **seul de la tête** au pas 17 (`tete`, `duel` : `non`, `remise`) ; le carré 4, qui n'arrive pas à temps (à 0,02 s près), va au point de chute |
| `./simu situation s35-gardien-duel --graine 1` | `5881.1f54.4551` (`0e69.37f6.5e79` avant R113 : mêmes événements, la ligne `tir` porte en plus `repli` : `non`) | Devant le but jaune : le rond 10 et le carré 4 vont au ballon et le disputent de la tête au pas 29, 3,3 m devant le gardien, avant qu'il puisse le prendre |
| `./simu situation s35-sans-b --graine 1` puis `s35-gardien` | `dc5a.6784.9153` (`6886.243a.e147` avant R113 : mêmes événements, la ligne `tir` porte en plus `repli` : `non`) puis `3e8e.225f.ba78` | Sans adversaire, le ballon n'est pas disputé : le rond 10 l'attend et le **contrôle du pied** au pas 30 ; seul devant le gardien, c'est le gardien qui le **prend** (ligne `controle`, issue `reussi`). Aucune ligne `tete` |

Ce qu'il faut savoir :

- **Sur un match** : `./simu match --graine 42` donne `Empreinte : 6adb.4c65.52ef` (depuis R113, le tir de loin faute de mieux). Dans son journal, 68 lignes `tete` (dont 2 dégagements) et 7 duels aériens ; graine 18 (`6902.564c.223a`) : 58 têtes (4 dégagements) et 6 duels (à la fin de la tâche 2.4, avant R113 : `b5b8.face.35d0`, 41 têtes, 1 dégagement, 6 duels ; graine 18 `f333.a40f.607d`, 54 têtes, 4 dégagements, 6 duels ; avant R112 : `8a99.2ff2.31e8`, 52 têtes, 3 dégagements, 8 duels ; graine 18 `2f53.b0d6.98b5`, 62 têtes, 2 dégagements, 7 duels). Des signaux, pas des cibles : rien n'a été réglé pour les obtenir. Dans la liste des événements de la page, les lignes `tete` et `duel` (sorte `aerien`) se lisent comme les autres.
- **Ce qui a changé ailleurs avec R112** : en graine 1, sur les 136 situations, changent `s14-courte`, `s14-longue` et `s34` (un partenaire couvre le joueur envoyé à un ballon disputé pendant la suite du jeu ; voir leur ligne plus haut ; `s34` garde les mêmes événements, `2b7d.050c.255a` au lieu de `c321.144c.38df`), `s35`, `s35-30m`, `s58` et `s58-duel` (tableau ci-dessus) ; tous les matchs ; aucun réglage nouveau, l'empreinte des réglages ne change pas. La commande `lot` compte désormais les lignes de l'étape 2 du fichier des seuils dans « N verts sur M » (le moteur déclare l'étape 2).
- **Ce qui avait changé avec la première moitié** : en graine 1, sur les 128 situations d'avant, seules `s14-courte` et `s14-longue` changent (une tête pendant la suite du jeu ; voir leur ligne plus haut) ; tous les matchs ; l'empreinte des réglages devient `73fd.3784.d7cc` (une valeur de plus, 216). Plus aucune valeur de réglage n'est déclarée non lue.
- **La mise en place de S35 et S58 a deux écarts avec la spécification**, à faire valider : le gardien jaune est ajouté en (103 ; 0) dans `s35` et `s35-30m`, sans quoi le rond 10 est **hors-jeu** (avec deux défenseurs seulement, le carré 5 serait l'avant-dernier) ; et S58 joue `base-442-rayon-1`, la convention des situations à effectif réduit, sans quoi le carré 9 se démarque et s'éloigne du ballon.
- **Pour revenir à « comme avant »** : dans une situation, la clé `regles_eteintes` accepte `duel_aerien` (R85), `point_de_tete` (R108), `tete_sans_duel` (R109), `degagement_de_la_tete` (R110 et R111) et `couverture_du_duel` (R112) ; `s58-sans-regle` éteint les quatre dernières. Dans les tests, un interrupteur par règle (`MoteurAgents.SansDuelAerien`, `SansPointDeTete`, `SansTeteSansDuel`, `SansDegagementDeLaTete`, `SansCouvertureDuDuel` ; les cinq d'un coup : `SansJeuDeTete`), jamais réglé par le jeu. Depuis R113, ces empreintes « d'avant » demandent aussi `SansTirDeRepli` (voir « Tirer de loin, faute de mieux »). `SansCouvertureDuDuel` seul redonne les 136 situations et les matchs d'avant R112 (`8a99.2ff2.31e8` pour la graine 42, `2f53.b0d6.98b5` pour la 18 : fichier `tests/references/empreintes-avant-couverture-du-duel.json`) ; les cinq éteints, ceux d'avant la tâche 2.4 (`b318.a678.e3f9`, `8708.c627.e00f` : fichier `tests/references/empreintes-avant-jeu-aerien.json`). Les tests de non-régression des tâches précédentes empilent `SansJeuDeTete` sur leur propre interrupteur.
- **À savoir** : `axe.distance_danger` (25 m) sert aussi à R110 : la mettre à 0 dans `donnees/reglages/agents.json` éteint la protection de l'axe **et** le dégagement de la tête (toute tête devient une remise).

## Tirer de loin, faute de mieux (R113, 2026-12-15)

Avant, le moteur ne tirait **jamais** de loin : 0 tir hors de la surface sur 115 dans le match 42. Ce n'était pas un chiffre à corriger, c'était un défaut de logique : la carte de valeur provisoire du terrain (R34) ne regarde que la distance au but, pas la défense ; garder le ballon à 20 m y « vaut » trois fois un tir, même devant un bloc fermé, et un porteur bloqué préférait toujours attendre ou repartir sur le côté. Un vrai joueur, dans ce cas, frappe : le tir de loin est un **choix de repli**, plus rare et bien moins efficace que le tir dans la surface (fiche `recherche/tactique/06`, S1 : 31,7 % des tirs, 4,2 % de buts contre 14,7 %) ; il vient quand l'espace devant le tireur est libre et la surface encombrée (S4, S5) ; et un tireur ne guette pas un tir parfaitement ouvert, il tire aussi quand un défenseur est sur la trajectoire, au risque d'être contré (fiche `recherche/tactique/08`, sujet 6). Fiabilité : bonne pour les chiffres, **faible pour les causes** (hypothèses d'analystes). Aucun chiffre n'est visé.

**La règle (R113, écrite par `design-tactique`).** À chaque décision où il pourrait tirer (35 m ou moins du but), le porteur **tire** si quatre choses sont vraies ensemble, quelle que soit la note des autres options : (a) **il a le temps** : aucun adversaire de champ à moins de 4 m de lui ; (b) **il ne peut plus avancer** : un adversaire de champ est à moins de 4 m de ses 5 prochains mètres vers le but ; (c) **il n'a personne à servir devant** : aucun partenaire, plus près du but que lui, à qui une passe au sol passerait sans adversaire sur la ligne ; (d) **il y croit un peu** : sa réussite estimée, sans compter les défenseurs devant lui, dépasse 5 %. Les trois distances (4 m, 5 m, 5 %) sont des valeurs qui existaient déjà (pression, conduite, plancher), **sans source** ; « il tire à chaque fois » aussi. Jusqu'où il y croit, dans l'axe (programme `specs/moteur-de-match/calculs/compensation_tete_tir.py`, partie 4) : environ 22 m pour un joueur moyen, 25 m pour un très bon tireur, 31 m avec la consigne `dernier_tiers.tirs_de_loin` au cran 5, 17 m au cran 1. Aucun tirage au sort de plus ; aucun réglage nouveau.

**Dans le journal**, chaque ligne `tir` porte désormais le champ `repli` : `oui` si le tir vient de R113, `non` s'il est retenu par sa note (ou forcé par une situation). C'est ce qui permet de les distinguer.

| Commande à copier | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation s59 --graine 1` | `e81f.5e3f.0e7e` | Près du but jaune (à droite). Le rond 8, ballon aux pieds à 20 m, dans l'axe ; le carré 6 immobile 7 m devant lui ; les carrés 4 et 5 côte à côte à 7,5 m du but ; le rond 6 en retrait sur le côté. Au pas 2 (`00:00`), ligne `tir · Équipe A n° 8 → contre` (contré par le carré 6) : clique sur la ligne `tir` du journal, elle porte `repli` : `oui`. Change de graine : le tir part toujours au pas 2 ; l'issue change avec l'erreur de frappe : `--graine 2` non cadré, `--graine 3` arrêt du gardien, `--graine 6` **but**. Sur les graines 1 à 30 : 12 contrés, 9 arrêts, 7 non cadrés, 2 buts |
| `./simu situation s59-sans-regle --graine 1` | `0aba.9775.20fa` | La même scène, R113 éteinte : c'est le moteur d'avant. Au pas 2, **aucun tir** : le rond 8 part balle au pied **sur le côté** (ligne `conduite`), puis tire plus tard, au pas 22, par sa note ; la ligne `tir` n'a pas de champ `repli` |
| `./simu situation s59-axe-ouvert --graine 1` | `34c1.15b2.2b6b` | Sans le carré 6 : le chemin vers le but est libre, le rond 8 **avance** au pas 2 (ligne `conduite` vers le but). Arrivé à 15 m, les carrés 4 et 5 lui barrent la route : il tire de repli au pas 17 (`repli` : `oui`) |
| `./simu situation s59-cran-1 --graine 1` | `20f5.aba9.537e` | Consigne `tirs_de_loin` au cran 1 : à 20 m, il n'y croit pas ; au pas 2, il conduit sur le côté. Arrivé à 16,6 m, il tire de repli au pas 17 |

Ce qu'il faut savoir :

- **Sur un match** (des signaux, pas des cibles ; rien n'a été réglé pour les obtenir) : `./simu match --graine 42` (`6adb.4c65.52ef`) affiche `Tirs pris hors de la surface : 16 sur 111 (14,4 %), dont de repli (R113) : 16 ; tirs de repli en tout : 35 sur 111`. Graine 18 (`6902.564c.223a`) : 24 sur 115 hors de la surface, 44 tirs de repli. Les tirs de repli marquent moins (match 42 : 6 buts sur 35, contre 25 sur 76 pour les autres). Sur ces 35, 9 auraient été choisis de toute façon par leur note : quand les quatre conditions sont vraies, la règle passe en premier et le tir est écrit `repli` : `oui` (lecture à faire valider ; avec `--notes-du-porteur`, on le voit dans `match-42.decisions.jsonl`). Une partie des tirs de repli part **de l'intérieur** de la surface (19 sur 35 dans le match 42), quand le porteur y est bloqué et seul : la règle ne regarde pas la surface.
- **Ce qui a changé ailleurs** : en graine 1, sur les 136 situations d'avant, deux changent de jeu (`s14-courte` et `s14-longue` : un tir de repli pendant la suite du jeu ; voir leur ligne plus haut) ; quinze ne changent que par le champ `repli` : `non` de leur ligne `tir` (`s16`, `s17`, `s18-tirs-de-loin-5`, `s25`, `s27`, `s27-engagement`, `s34-surface`, `s35-gardien-duel`, `s35-sans-b`, `s42` et ses trois variantes, `s60-passe-sans-prise`, `s61-tir`) ; tous les matchs ; aucun réglage nouveau, l'empreinte des réglages ne change pas. `s18` ne change pas de jeu : sans adversaire de champ, rien ne barre la route du porteur.
- **Pour revenir à « comme avant »** : dans une situation, la clé `regles_eteintes` accepte `tir_de_repli` (`s59-sans-regle`). Dans les tests, l'interrupteur `MoteurAgents.SansTirDeRepli`, jamais réglé par le jeu, redonne les 136 situations et les matchs d'avant R113 (`b5b8.face.35d0` pour la graine 42, `f333.a40f.607d` pour la 18 : fichier `tests/references/empreintes-avant-tir-de-repli.json`). Il n'est pas dans `SansJeuDeTete` : les deux éteints, ce sont les empreintes d'avant la tâche 2.4 (`b318.a678.e3f9`, `8708.c627.e00f`).
- **À savoir** : un défenseur qui lit le jeu (R104, anticiper une passe) ne connaît pas R113 : il peut attendre une passe là où le porteur va tirer. La spécification le veut ainsi.

## Fermer les lignes de passe (cycle 2.6, lot 1 : R116 à R118, 2026-12-16 : codé, éteint par défaut)

Le défaut : les joueurs de l'équipe qui défend qui ne sortent pas sur le porteur **marquent un adversaire** (collés à lui, côté but) ou ne font rien s'il est loin ; personne ne se place **sur la ligne de passe**. Dans un vrai match, un milieu ferme une passe en se mettant entre le ballon et le receveur (« ombre de couverture »), les joueurs se partagent les passes vers l'avant, la plus dangereuse d'abord, et une passe déjà coupée par le corps d'un partenaire n'en demande pas un second (fiches `recherche/tactique/08`, A1 à A4, A8, A10, et `recherche/tactique/02`, D5, D6 ; forte pour le sens, aucune mesure). Trois règles, écrites par `design-tactique` (spécification `specs/moteur-de-match/02-cycle-2-6-lot-1-fermeture-des-lignes.md`) :

- **R116, l'ombre** : un joueur du lot (ni gardien, ni ligne défensive, ni le défenseur qui sort, ni son couvreur) qui a la ligne ballon – adversaire « dans sa zone » (à 8 m ou moins de sa place) se pose **sur le trait**. Où, sur le trait : le curseur `serrage_marquage` (rôle défense) : près de sa place au cran 1, au milieu au cran 3, à 2 m du receveur au cran 5. Motif `ombre` ; la trame du joueur porte alors `ferme_la_ligne_de` (le numéro de l'adversaire).
- **R117, le partage** : les menaces sont prises dans l'ordre de leur danger ; chacune va au joueur du lot qui arrive **le premier** sur son point d'ombre ; aucun rôle « le plus proche » posé d'avance. Éteinte : chacun pour soi (deux joueurs peuvent fermer la même ligne).
- **R118, pas de doublon** (décision de Raphaël du 16) : une ligne que le passeur **lirait déjà fermée** (la même lecture que celle du porteur depuis 2.2f) par le défenseur qui sort, le couvreur, la ligne ou un partenaire déjà placé n'est pas fermée une seconde fois. Aucune valeur nouvelle.

Deux réglages nouveaux dans `donnees/reglages/agents.json`, **sans source** (points 1 et 2) : `ombre.rayon` (8 m) et `ombre.distance_receveur` (2 m) ; une valeur négative est refusée au chargement. Aucun tirage au sort de plus.

**Éteint dans le jeu** (proposition B de la spécification) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; toutes les situations d'avant gardent leur empreinte. Pour le regarder : `./simu match --graine 42 --avec-fermeture-des-lignes` (les trois règles, pour ce match seulement), ou les scènes ci-dessous (le fichier de chaque scène les allume par sa clé `regles_allumees`). Dans toutes les scènes, l'équipe A (ronds bleus) défend le but de gauche ; le rond 1 (gardien) et le rond 4 (en u = 30, il tient le hors-jeu) sont immobiles ; le porteur jaune est immobile ; 10 pas = 1 seconde.

| Commande à copier | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation s65 --graine 1` | `1d30.ce08.b6fa` | Le carré 6 tient le ballon au milieu ; le carré 10 est entre les lignes, devant le rond 8. Dès le pas 1, le rond 8 se décale et **se pose sur le trait entre le ballon et le carré 10**, en (42,90 ; 5,69), immobile depuis le pas 20 (`00:02`). Sa fiche : `Motif : ombre`. Terminal : `30 pas simulés, 3 événements.` |
| `./simu situation s65-sans-regle --graine 1` | `941d.eca9.8d0a` | La même scène, lot éteint (le jeu d'aujourd'hui) : le rond 8 **ne bouge pas** (`placement`) ; le carré 10 est à 10 m, trop loin pour le marquage : la passe est libre |
| `./simu situation s65-serrage-1 --graine 1` | `5149.89d9.d91d` | `serrage_marquage` du rond 8 au cran 1 : il se pose sur le trait **près de sa place**, en (45,99 ; 4,24) |
| `./simu situation s65-serrage-5 --graine 1` | `f706.9b63.2bee` | Au cran 5 : sur le trait, **à 2 m du carré 10**, en (39,81 ; 7,15) |
| `./simu situation s65-appel --graine 1` | `d787.64ff.7321` | Le carré 10 court vers le but bleu à 5 m/s (pas 1 à 21). Le rond 8 vise la passe **là où le carré 10 va** (au pas 2, 4,4 m plus près de son but qu'en S65). Quand le carré 10 passe derrière le rond 4, il est hors-jeu : le rond 8 n'a plus rien à fermer et repart vers sa place (`placement` au pas 30) |
| `./simu situation s66 --graine 1` | `d7e4.c164.6e7f` | Deux attaquants jaunes devant deux milieux bleus. Le rond 8 ferme la ligne vers le carré 10, en (40,91 ; 2,97), posé au pas 14 ; le rond 7 celle vers le carré 11, en (43,83 ; −7,45), posé au pas 17. **Deux ronds, deux traits fermés** |
| `./simu situation s66-chacun-pour-soi --graine 1` | `5c6f.c89f.e003` | Sans le partage (R117 éteinte) : les ronds 7 et 8 vont **tous les deux** sur la ligne vers le carré 10, à 0,6 m l'un de l'autre ; **le carré 11 reste seul** |
| `./simu situation s66-sans-regle --graine 1` | `445d.2d99.cb59` | Lot éteint : les ronds 7 et 8 ne bougent pas |
| `./simu situation s67 --graine 1` | `599d.f885.efe8` | Le rond 6 sort sur le porteur et le cadre en (53 ; 0) ; le rond 7 le couvre en (51 ; 2,5). La passe vers le carré 10, juste derrière le rond 6, est **déjà fermée** par lui : le rond 8 ferme celle vers le carré 11, en (44,44 ; −8,45), posé au pas 21 |
| `./simu situation s67-doublon --graine 1` | `2c21.da13.37dd` | Sans R118 : le rond 8 se pose **derrière le rond 6**, sur la même ligne, en (43,04 ; 0,40) ; le carré 11 reste seul |
| `./simu situation s67-sans-regle --graine 1` | `dba8.de21.b965` | Lot éteint : le rond 8 **marque le carré 10** (`marquage`), vers (42,20 ; −1,26) : un sortant, un couvreur, un troisième qui double, une ligne ouverte. C'est le défaut d'aujourd'hui |
| `./simu situation s68 --graine 1` | `8c24.4f62.5f88` | Onze contre onze sur une moitié de terrain ; le carré 8 tient le ballon sur le côté, immobile 41 pas, puis libre. Le rond 8 sort et **cadre** le carré 8 jusqu'au pas 40 (`Motif : cadrage`, à chaque pas), le rond 6 le couvre. Dès le pas 1 : le rond 10 ferme la ligne vers le carré 10, le rond 7 celle vers le carré 9, le rond 11 (pastille) celle vers le carré 11 (`Motif : ombre`) ; le rond 9 n'a aucune ligne dans sa zone (`placement`) ; jamais deux ronds sur une même ligne ; le rond 5 marque le carré 9. Les trois lignes sont encore tenues au pas 40. Au pas 42, le carré 8 lit les passes vers les carrés 10 et 11 fermées et ne les joue pas : il **dribble le rond 8**, collé à lui (ligne `duel`, `defenseur_elimine`), conduit, puis passe au sol **au carré 7**, large, au pas 47. Terminal : `60 pas simulés, 6 événements.` |
| `./simu situation s68-sans-regle --graine 1` | `b865.d28e.4ca6` | Lot éteint : personne ne se pose sur les lignes ; au pas 42, le carré 8 **passe au sol au carré 10**, entre les lignes : sa ligne est libre. Terminal : `60 pas simulés, 4 événements.` |
| `./simu situation s69 --graine 1` | `4739.0834.eb49` | Le carré 10 s'écarte sur le côté à 4 m/s (pas 1 à 41), puis s'arrête. Le rond 8 ferme sa ligne au pas 1 ; **dès le pas 2, le rond 7 la reprend** (il arrive le premier) et la suit jusqu'au bout, le rond 8 revient à sa place. Jamais deux ronds sur la ligne, jamais personne |
| `./simu situation s69-seul --graine 1` | `7542.5bde.7e5a` | Sans le rond 7 : le rond 8 suit la ligne, puis **la lâche au pas 21** (elle sort de sa zone) et revient en (44 ; 0), posé vers le pas 55 : la passe est ouverte. C'est le déséquilibre créé par l'appel |
| `./simu situation s70 --graine 1` | `26b9.d889.3349` | Les ronds 7 et 8 ferment les lignes vers les carrés 11 et 10 (posés aux pas 17 et 14). Le carré 6, immobile 31 pas, décide au pas 32 (rythme de décision du porteur) : il **conduit vers le but** (ligne `conduite`), il ne passe ni au 10 ni au 11. Plus tard (pas 52), il tente la passe vers le carré 11 : le rond 7 l'avait lue (`anticipation`) et l'intercepte. Terminal : `60 pas simulés, 10 événements.` |
| `./simu situation s70-sans-regle --graine 1` | `148d.509b.49a8` | Lot éteint : au pas 32, le carré 6 **passe au carré 11** (la ligne vers le carré 10 est déjà gênée par le rond 8 à sa place ; c'est le passeur qui le lit) |

Ce qu'il faut savoir :

- **Sur un match, lot allumé** (des signaux, pas des cibles ; rien n'a été réglé pour les obtenir) : `./simu match --graine 42 --avec-fermeture-des-lignes` donne `Match joué : 41258 pas simulés, 5701 événements.`, `Empreinte : abde.a9d4.c182`, la ligne `Fermeture des lignes (R116 à R118) allumée par l'option --avec-fermeture-des-lignes : éteinte dans le jeu, l'empreinte n'est pas celle du jeu.`, puis le bloc `Fermeture des lignes (R116 à R118) : des signaux, pas des cibles. Règles allumées : R116, R117, R118.` : joueurs-pas en `ombre` 59405, `marquage` 70869, `coupe_ligne` 812 ; 29497 équipes-pas où le lot joue ; par équipe-pas, 2,94 menaces vues, 2,30 fermées dont 0,29 déjà fermées (R118) ; 17872 menaces restées ouvertes faute de candidat ; 3122 relais, 12111 changements de menace d'un même joueur. Tirs : 88 (111 lot éteint). Graine 18 : `Empreinte : fdfb.dd82.ccba`, 58073 joueurs-pas en `ombre`, 2,91 menaces vues et 2,29 fermées par équipe-pas, 2984 relais, 98 tirs (115 lot éteint). Dans la bande d'entrée de la zone de danger, une ligne prise par le lot puis rendue aux preneurs (qui passent après lui) n'est pas comptée fermée (retouche du CTO du 16 ; avant : 2,33 et 2,32 fermées, les empreintes n'ont pas changé). Lot éteint, le bloc dit seulement `Fermeture des lignes (R116 à R118) : éteinte par défaut ; pour l'allumer : --avec-fermeture-des-lignes`.
- **S68, reprise le 16 par `design-technique`** (quatre positions changées : le carré 9 et les postes des ronds 7, 9 et 11) : le programme de calcul (`python3 -I specs/moteur-de-match/calculs/fermeture_des_lignes.py`, depuis la racine du dépôt) finit par `RÉSULTAT : aucun écart`, et le moteur fait ce qu'il calcule : le rond 8 cadre jusqu'au bout, les trois lignes sont tenues, et lot éteint le carré 8 passe au carré 10. **Un point diffère** : lot allumé, le programme attend la passe au sol vers le carré 7 (note 0,0407), mais il ne note pas le dribble (un défenseur à 2 m : « à lire dans le jeu ») ; le moteur le note 0,0467, à peine plus, sous le bruit de la décision. Avec la graine 1, le carré 8 dribble donc d'abord, puis passe au carré 7. Les notes des passes sont les mêmes au dix-millième dans le programme et dans le moteur (le test le vérifie) ; le test ne fixe pas le choix exact, seulement « ni le carré 10, ni le carré 11 ». Signalé à `design-technique` ; le moteur n'a pas été retouché.
- **La première décision après « immobile puis libre »** tombe sur le rythme de décision du porteur (R31) : pas 32 pour S70 (libre au pas 31), pas 42 pour S68.
- **Pour l'allumer** : dans une situation, la clé `regles_allumees` accepte `ombre_de_couverture` (R116), `repartition_des_lignes` (R117) et `lignes_deja_fermees` (R118) ; dans `./simu match`, l'option `--avec-fermeture-des-lignes` (les trois ; `./simu rejouer --graine 42 --avec-fermeture-des-lignes` l'accepte aussi : après un match joué avec l'option, il répond `Identique au journal enregistré : OUI` ; sans l'option, `NON`, avec une ligne `Piste la plus courante` qui dit de la redonner, car le journal ne garde pas les options) ; dans les tests, `MoteurAgents.AvecOmbreDeCouverture`, `AvecRepartitionDesLignes`, `AvecLignesDejaFermees` (les trois : `AvecFermetureDesLignes`). R117 ou R118 sans R116, ou R118 sans R117, ne changent rien.
- **Les tests** : `tests/Match.Agents.Decision/TestsDeLaFermetureDesLignes.cs` (26 tests : les scènes aux nombres du programme, les quatre états des interrupteurs, hors-jeu, miroir, zone de danger à h = 1 et dans sa bande d'entrée, ballon mort, aucune mémoire, et « R118 = ce que lit le passeur »).
- **À savoir** : la visionneuse montre le motif `ombre` ; elle n'affiche pas encore le numéro de l'adversaire (`ferme_la_ligne_de` est dans le journal), c'est à l'affichage de l'ajouter.

## Sortir ou tenir (cycle 2.6, lot 2 : R119 à R125, 2026-12-16 : codé, éteint par défaut)

Le défaut : le défenseur qui sort sur le porteur est celui qui arrive le premier (R115), même s'il laisse un trou derrière lui, s'il sort très loin devant sa ligne ou s'il s'y jette à pleine vitesse ; la ligne ne se resserre pas derrière lui. Dans un vrai match, on ne sort que couvert, on ne sort pas trop loin de sa ligne, on cadre en fermant la passe la plus dangereuse, on freine en arrivant, et les latéraux rentrent (fiche `recherche/tactique/09-principes-de-raphael-defense.md` et la section 1 de la spécification `specs/moteur-de-match/03-cycle-2-6-lot-2-declenchement-de-la-pression.md`). Sept règles :

- **R119, sortie couverte** : un défenseur de la ligne ne sort que si un autre défenseur de la ligne peut être derrière lui (sur la ligne, face au point de couverture) au plus tard quand il arrive au porteur. Sinon il tient, et la sortie passe à un autre (souvent un milieu, par-derrière).
- **R120, angle de sortie** : le sortant cadre **sur le trait ballon – passe la plus dangereuse** quand elle est à 45° ou moins du chemin du but ; près d'une touche, sans passe, il se décale de 20° **vers l'axe**.
- **R121, couvreur au point** : le couvreur va **derrière le sortant**, entre lui et le but, et c'est celui qui y arrive le premier.
- **R122, partage de la ligne** : deux défenseurs de la ligne ne marquent jamais le même adversaire ; l'adversaire le plus dangereux est pris en premier par celui qui arrive le premier.
- **R123, profondeur de sortie** : un défenseur de la ligne ne sort pas si sa rencontre avec le porteur est à plus de 5 m devant la ligne (7,5 m au cran 5 d'`effort_pressing`).
- **R124, approche freinée** : à moins de 6 m de son point, le sortant ralentit (jamais sous 30 % de sa vitesse maximale) ; un porteur qui s'en va ne le fait pas décrocher.
- **R125, resserrement** : quand un défenseur de la ligne sort, les autres se resserrent vers le couvreur, 10 m au plus entre deux voisins. Motif nouveau `resserrement`.

Sept réglages nouveaux dans `donnees/reglages/agents.json`, **tous sans source** (valeurs de départ de la spécification) : `sortie.profondeur_ligne` (5 m), `sortie.angle_max` (45°), `sortie.angle_interieur` (20°), `sortie.demi_largeur_axe` (9,16 m), `approche.distance` (6 m), `approche.allure_min` (0,3), `ligne.intervalle_max` (10 m). Une valeur hors de ses bornes (négative, angle au-delà de 90°, allure hors de 0 à 1, intervalle nul) est refusée au chargement, avec son nom. Aucun tirage au sort de plus ; aucun rôle « le plus proche » posé d'avance.

**Éteint dans le jeu** : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; avec le lot 1 seul (`--avec-fermeture-des-lignes`), toujours `abde.a9d4.c182` et `fdfb.dd82.ccba` ; toutes les situations d'avant gardent leur empreinte. Pour le regarder : `./simu match --graine 42 --avec-sortir-ou-tenir` (les sept règles, pour ce match seulement ; on peut ajouter `--avec-fermeture-des-lignes`), ou les scènes ci-dessous (chaque fichier allume ses règles par sa clé `regles_allumees`). Dans toutes les scènes, l'équipe A (ronds bleus) défend le but de gauche ; le rond 1 (gardien) est immobile ; dans S72 et S73, le rond 4 aussi, en u = 30 (il tient le hors-jeu) ; 10 pas = 1 seconde. Chaque scène a été rejouée contre le programme de calcul (`python3 -I specs/moteur-de-match/calculs/declenchement_pression.py`, qui finit par `RÉSULTAT : aucun écart`) : à chaque pas, chaque rond bleu est à la même place (à moins de 1 cm) avec le même motif. Pour le revérifier d'un coup (2 minutes) : depuis la racine du dépôt, `python3 -I specs/moteur-de-match/calculs/comparer_scenes_lot_2.py` joue les 35 scènes par `./simu situation` et finit par `RÉSULTAT : 35 scènes comparées, 0 en écart`.

| Commande à copier | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation s71 --graine 1` | `4f7b.9532.b710` | Le carré 8 tient le ballon devant la ligne bleue (2, 3, 4, 5). Dès le pas 1, le rond 3 (pastille) **sort** et cadre en (33 ; 0), posé au pas 23 ; le rond 4 vient **derrière lui**, en (28 ; 0), `couverture`, posé au pas 20. Le rond 6, derrière le porteur, ne sort pas |
| `./simu situation s71-seul --graine 1` | `bac4.6f75.a8e4` | Sans le rond 4 : personne ne peut couvrir le rond 3 à temps. Le rond 3 **ne sort jamais** : il reste dans la ligne (u = 28) et glisse vers (28 ; 3), `couverture` ; c'est **le rond 6 qui sort**, par-derrière, et cadre en (33 ; 0), posé au pas 25 |
| `./simu situation s71-seul-sans-regle --graine 1` | `c1d9.5e57.6499` | Règle éteinte (le jeu d'aujourd'hui) : le rond 3 sort quand même, sans personne derrière lui ; le rond 2 fait la moitié du chemin, (28 ; 13) : **un trou de 33 m** entre les ronds 2 et 5 |
| `./simu situation s72 --graine 1` | `3a4f.6a8b.53c7` | Le carré 6 tient le ballon dans l'axe ; le carré 10 attend entre les lignes. Le rond 6 (pastille) sort (4,62 m, contre 5,81 pour le rond 7) et **se pose sur le trait entre le ballon et le carré 10**, en (53,19 ; 0,85), posé au pas 17 ; le rond 7 le couvre en (50 ; 0,10) |
| `./simu situation s72-sans-regle --graine 1` | `5e36.7448.b04b` | Règle éteinte : c'est **le rond 7** (pastille) qui sort, droit devant le ballon, en (53 ; 0), posé au pas 18 : la passe vers le carré 10 reste ouverte |
| `./simu situation s72-appel --graine 1` | `50ce.3f2f.5650` | Le carré 10 s'écarte vers la touche à 4 m/s (pas 1 à 31). Jusqu'au pas 8, le rond 6 reste tourné vers lui, à 2 m du porteur ; **au pas 9**, la passe sort de l'angle (45°) : sa cible saute de 1,53 m vers (53 ; 0), où il est posé au pas 20 |
| `./simu situation s72-deux-menaces --graine 1` | `eba6.356d.e192` | Lot 1 allumé aussi ; un carré 11 en plus, en (40 ; −10), et le rond 8 (pastille) en (45 ; −3). Le rond 6 ferme déjà la passe vers le carré 10 de son corps : le rond 8 **ferme celle vers le carré 11**, en (44,18 ; −7,21), `ombre`, posé au pas 17 |
| `./simu situation s72-cote --graine 1` | `513e.4450.589d` | Le carré 6 est seul, près de la touche, en (55 ; 15), immobile 21 pas, « dribble » 0. Le rond 6 se pose en (53,37 ; 13,85), **0,69 m plus près de l'axe** que le point de cadrage, posé au pas 16. Au pas 22, libéré, le carré 6 **conduit vers la touche** (il finit vers (48,6 ; 17,9)). Terminal : `40 pas simulés, 4 événements.` |
| `./simu situation s72-cote-sans-regle --graine 1` | `012e.450d.6918` | Règle éteinte : le rond 6 se pose en (53,07 ; 14,47). Au pas 22, le carré 6 **conduit vers l'axe**, élimine le rond 6 en dribble en route (ligne `duel` au pas 27) et finit vers (50,7 ; 11,3). Le programme dit ce choix « selon la graine » : l'écart de notes est sous le bruit |
| `./simu situation s73 --graine 1` | `acb5.ed8a.539a` | Le rond 7 sort et cadre le carré 8 en (43,05 ; 9,57). Le rond 6 (pastille) vient **derrière lui, entre lui et le but**, en (39,14 ; 8,70), `couverture`, posé au pas 21 ; le rond 8 ne bouge pas |
| `./simu situation s73-sans-regle --graine 1` | `ae10.5a03.1d01` | Règle éteinte : c'est le rond 8 qui couvre, en (40 ; 16), **à côté** du rond 7 et non derrière ; le rond 6 ne bouge pas |
| `./simu situation s73-conduite --graine 1` | `0354.3ebf.7f5d` | Le carré 8 conduit vers la touche à 2 m/s (pas 1 à 51). Le rond 6 reste le couvreur **à tous les pas** et suit, derrière le rond 7 ; il finit posé en (39,52 ; 17,56) au pas 53 |
| `./simu situation s74 --graine 1` | `d374.3247.da99` | Personne ne sort (porteur loin). Le rond 3 prend le carré 9, en (30 ; 1,6) ; le rond 4 (pastille) **prend le carré 10**, en (30 ; −8,02), posé au pas 15 ; les ronds 2 et 5 restent à leur place |
| `./simu situation s74-sans-regle --graine 1` | `9e5b.90bf.dbb1` | Règle éteinte : les ronds 3 et 4 marquent **tous deux le carré 9** (le rond 4 en (30 ; −1,8)) ; le carré 10 reste seul |
| `./simu situation s74-appel --graine 1` | `3326.85ce.0ba0` | Le carré 9 s'écarte à 2 m/s (pas 1 à 51). Le rond 4 garde le carré 10 tout du long, en (30 ; −8,02) ; le rond 3 suit le carré 9 et s'arrête avec lui en (30 ; 7,24), au pas 51 |
| `./simu situation s74-appel-sans-regle --graine 1` | `92b9.cbd2.fc99` | Règle éteinte : le rond 4 double le carré 9 jusqu'au pas 12, puis repart vers le carré 10 ; il n'y est posé qu'au pas 41 |
| `./simu situation s75 --graine 1` | `1f3f.ec7d.f5d6` | Ton exemple : l'avant-centre (carré 9, porteur) a décroché, le carré 10 attend entre les lignes. Lots 1 et 2 allumés. Le rond 3 **tient** (sa sortie serait à 6 m devant la ligne) ; **le rond 6, le milieu, sort** et cadre en (34 ; 1,89), posé au pas 28 ; le rond 7 le couvre en (30,01 ; 1,67) ; le rond 2 garde le carré 10 par-derrière, en (28 ; 14,59). La ligne reste à quatre. Au pas 42, le carré 9 **passe au carré 10** (passe au sol). Terminal : `60 pas simulés, 4 événements.` |
| `./simu situation s75-sans-profondeur --graine 1` | `3525.e226.4f66` | Tout allumé sauf R123 : le rond 3 sort et cadre ; le rond 4 le couvre en (28 ; 1,67) ; **le rond 6 ferme la passe vers le carré 10** en (33,87 ; 9,12), `ombre` ; les ronds 2 et 5 se resserrent à 11,67 et −8,33, `resserrement`. Au pas 42, le carré 9 **ne passe pas** au carré 10 : il conduit, puis dribble le rond 3 au pas 52 |
| `./simu situation s75-lot-1-seul --graine 1` | `b634.edea.d7ef` | Lot 2 éteint (le défaut d'avant) : le rond 3 sort ; le rond 6 descend couvrir en (31,62 ; 7,35) et lâche la passe : au pas 42, le carré 9 **passe au carré 10** |
| `./simu situation s76 --graine 1` | `be47.309f.7d18` | Le carré 8 tient le ballon 9 m devant la ligne. Les ronds 3 (pastille) et 4 **tiennent** (leur sortie serait à 7,01 m devant la ligne) ; **le rond 6 sort par-derrière** et cadre en (35,01 ; 2,84), posé au pas 26 ; la ligne reste à u = 28 toute la scène |
| `./simu situation s76-sans-regle --graine 1` | `deb7.2761.cbd1` | R123 éteinte (R119 allumée) : le rond 3 **sort tout de suite** et attend le porteur 7 m devant sa ligne : c'est ton « trop tôt ». Puis la sortie change de mains (rond 4 au pas 21, rond 6 au pas 31, rond 4 au pas 36) |
| `./simu situation s76-effort-5 --graine 1` | `deb7.2761.cbd1` | `effort_pressing` au cran 5 : la profondeur permise passe à 7,5 m, le rond 3 sort (mêmes mouvements que `s76-sans-regle`, même empreinte) : le réglage du joueur garde son effet |
| `./simu situation s76-il-avance --graine 1` | `15c9.3a31.4a20` | Sans le rond 6 ; le carré 8, immobile 20 pas, avance ensuite vers la ligne à 2 m/s. **Jusqu'au pas 25, personne ne sort**, la ligne attend ; **au pas 26**, le porteur venu à elle, le rond 3 sort (rencontre à 3,21 m devant la ligne). Ensuite la sortie passe d'un central à l'autre, toujours près de la ligne |
| `./simu situation s76-il-avance-sans-regle --graine 1` | `5b78.42e2.8b1b` | Tout éteint : le rond 3 sort dès le pas 1 et attend le porteur 7 m devant sa ligne |
| `./simu situation s77 --graine 1` | `564d.24b0.a5b6` | La scène S71, R124 seule. Le rond 3 sort comme dans S71 mais **ralentit en approchant** : au premier pas à 4 m du porteur (pas 17), il va à 3,05 m/s ; il est posé au pas 29 (6 pas plus tard que sans la règle) |
| `./simu situation s77-sans-regle --graine 1` | `4f7b.9532.b710` | Tout éteint : le rond 3 monte à 5,91 m/s et arrive encore à 5,31 m/s à 4 m du porteur (pas 16) ; posé au pas 23. Même empreinte que `s71` (R119 n'y change rien) |
| `./simu situation s77-il-fuit --graine 1` | `668e.980a.f22c` | Sans le rond 6 ; le carré 8 s'en va vers son camp à 4 m/s (pas 11 à 36). Le rond 3 **ne décroche pas** : il se rapproche du porteur, jusqu'à 3,28 m au pas 36 |
| `./simu situation s77-il-fuit-sans-regle --graine 1` | `668e.980a.f22c` | Règle éteinte : **exactement les mêmes mouvements** (même empreinte) : quand le porteur s'en va, R124 ne freine pas le sortant |
| `./simu situation s78 --graine 1` | `633c.72cc.9e2c` | La scène S71, avec R119, R121 et R125. Le rond 3 sort, le rond 4 couvre en (28 ; 0), et **les latéraux rentrent** : le rond 2 (pastille) de (28 ; 20) à (28 ; 10), le rond 5 de (28 ; −20) à (28 ; −10), `resserrement`, posés au pas 28 : deux intervalles de 10 m derrière le sortant |
| `./simu situation s78-sans-regle --graine 1` | `4f7b.9532.b710` | R125 éteinte : les ronds 2 et 5 restent à ±20 : deux trous de 20 m de chaque côté du couvreur. C'est ton « les latéraux ne participent pas ». Même empreinte que `s71` |
| `./simu situation s78-ailier --graine 1` | `e2ec.f6c6.2b55` | R122 aussi, un ailier jaune (carré 7) près de la touche en (30 ; 21). Le rond 2 est ramené à (28 ; 10) : **il lâche l'ailier**, qui se retrouve à 11,18 m de lui. C'est le choix « l'axe d'abord » (point L) : tu juges à l'œil |
| `./simu situation s78-ailier-sans-regle --graine 1` | `ebf5.beb8.840a` | R125 éteinte : le rond 2 reste sur l'ailier, en (28 ; 19,96), `marquage`, à 20 m du couvreur |
| `./simu situation s78-cote --graine 1` | `86c3.7687.bf28` | Le porteur est décalé, en (35 ; 12). Le rond 3 sort ; **le latéral rond 2 couvre**, en (28 ; 10,05), posé au pas 22 ; le rond 4 glisse à (28 ; 0,05) et le rond 5 à (28 ; −9,95), `resserrement` |
| `./simu situation s78-cote-sans-regle --graine 1` | `a3af.6e34.4292` | Tout éteint : le rond 2 couvre à mi-chemin, (28 ; 11,5), le rond 4 reste à −6 : **un trou de 17,5 m dans l'axe** |
| `./simu situation s78-conduite --graine 1` | `ec19.ea67.fcc6` | Le carré 8 conduit vers la touche à 2 m/s (pas 1 à 51). **Ce que le moteur montre, comme le programme, mais pas comme l'annonçait la spécification** : le rond 3 sort et la ligne se resserre ; **au pas 6**, le porteur bouge et le couvreur du rond 3 arriverait trop tard (R119) : le rond 6 prend la sortie par-derrière, le rond 3 rentre, la ligne reprend ses places (posée au pas 17). Le rond 6 finit en (33,08 ; 9,45) |

Ce qu'il faut savoir :

- **Sur un match, les deux lots allumés** (des signaux, pas des cibles ; rien n'a été réglé pour les obtenir) : `./simu match --graine 42 --avec-fermeture-des-lignes --avec-sortir-ou-tenir` donne `Match joué : 42774 pas simulés, 5756 événements.`, `Empreinte : 5f2f.eb47.40a2`, la ligne `Sortir ou tenir (R119 à R125) allumé par l'option --avec-sortir-ou-tenir : éteint dans le jeu, l'empreinte n'est pas celle du jeu.`, puis, à la fin, le bloc `Sortir ou tenir (R119 à R125) : des signaux, pas des cibles ; règles allumées : R119, R120, R121, R122, R123, R124, R125.` et ses dix lignes (a) à (j). Graine 18 : `Empreinte : 8051.0da9.2d2b`. Le lot 2 seul : graine 42 `41b7.1d3e.7633`. Ce qui change (graine 42 ; tout éteint → lot 1 seul → lots 1 et 2) : tirs 111 → 88 → **128** ; cadreurs dépassés 15,7 % → 20,3 % → **35,6 %** des pas en cadrage ; (b) pas hors zone sans défenseur désigné 11,3 % → 9,7 % → 17,9 % ; (g) profondeur moyenne des sorties de la ligne 5,23 m → 5,69 m → **0,85 m** (jamais plus de 5,00 m, contre 21,31 m au plus tout éteint) ; (h) vitesse du sortant à 4 m du porteur 3,73 → 3,77 → **4,11 m/s** ; (i) plus grand intervalle de la ligne pendant une sortie 22,60 → 22,70 → 20,44 m ; (e) deux défenseurs de la ligne sur un même adversaire : 0. Graine 18 : 126 tirs, 35,5 % de cadreurs dépassés. **Trois signaux à lire** (signalés à `design-equilibrage`, rien n'a été retouché) : plus de tirs, deux fois plus de cadreurs dépassés, et une approche plus rapide, alors que R124 devait la ralentir.
- **D'où viennent ces signaux** (un match par état, graines 42 / 18, les deux lots allumés moins une règle ; une mesure, pas un réglage) : sans R119 ni R123, les tirs retombent à 94 / 106 et les cadreurs dépassés à 16,5 % / 17,6 % : la hausse vient de ces deux règles (sans R119 seule : 30,8 % / 31,3 % ; sans R123 seule : 35,1 % / 34,5 %). Sans R124, la vitesse (h) est 4,16 / 4,20 m/s contre 4,11 / 4,21 : **R124 ne change presque rien en match** (dès que le porteur bouge, l'allure revient à 1 ; elle n'agit que porteur arrêté, comme dans S77). Sans R125, (i) vaut 22,72 / 22,54 m contre 20,44 / 20,00. Sans R121, (d) vaut 572 / 877 contre 80 / 83.
- **R119 fait changer la sortie de mains** : elle est relue sur la photo, sans mémoire, à chaque désignation (toutes les 0,5 s). Quand le sortant arrive près du porteur, son couvreur n'est plus « à temps » s'il n'est pas déjà posé : le sortant est écarté et un autre prend la sortie. On le voit dans `s76-sans-regle` (pas 21, 31, 36), `s76-il-avance` (pas 31, 41, 46, 56, 66) et `s78-conduite` (pas 6). Le moteur fait ce que dit le programme ; c'est signalé à `design-tactique` et `qualite-realisme`, pas retouché.
- **S72 « cote » sur 200 graines** (`python3 -I specs/moteur-de-match/calculs/s72_cote_selon_la_graine.py`, 3 minutes, intervalles de Wilson à 95 %) : R120 allumée, le porteur part vers la touche 196 fois sur 200 (98,0 % ; 95,0 à 99,2 %) et élimine le sortant en dribble 31 fois (15,5 %) ; éteinte, vers la touche 83 fois (41,5 % ; 34,9 à 48,4 %) et il l'élimine 68 fois (34,0 % ; 27,8 à 40,8 %).
- **Pour regarder les lots allumés sur la page** : `./simu match --graine 42 --avec-fermeture-des-lignes --avec-sortir-ou-tenir` puis `./simu rejouer --graine 42 --avec-fermeture-des-lignes --avec-sortir-ou-tenir` : `Identique au journal enregistré : OUI`, `Empreinte : 5f2f.eb47.40a2`, et des motifs `ombre` et `resserrement` sur la page. Redonne les mêmes options qu'à `match` : le journal ne les garde pas (son en-tête reste celui du jeu, les empreintes ne changent pas). Sans elles, `rejouer` rejoue le jeu par défaut et répond `NON` avec une ligne `Piste la plus courante`.
- **Le bloc existe aussi lot éteint** : il dit `éteint par défaut ; pour l'allumer : --avec-sortir-ou-tenir.`, et donne quand même les relevés (b), (d), (e), (g), (h) et (i), qui ne changent aucune décision (pour comparer avant et après) ; (a), (c), (f) et (j) restent à 0 : rien des règles n'est calculé quand elles sont éteintes.
- **Pour l'allumer** : dans une situation, la clé `regles_allumees` accepte `sortie_couverte` (R119), `angle_de_sortie` (R120), `couvreur_au_point` (R121), `partage_de_la_ligne` (R122), `profondeur_de_sortie` (R123), `approche_freinee` (R124), `resserrement_de_la_ligne` (R125) ; dans `./simu match`, l'option `--avec-sortir-ou-tenir` (les sept ; `./simu rejouer` l'accepte aussi, avec `--avec-fermeture-des-lignes` si le match l'avait) ; dans les tests, `MoteurAgents.AvecSortieCouverte` … `AvecResserrementDeLaLigne` (les sept : `AvecSortirOuTenir`).
- **S76 « il-avance » et S77 « il-fuit »** se jouent sans le rond 6, et S78 « conduite », S73 « conduite », S74 « appel » durent 60 pas (relecture technique du 16).
- **S78 « conduite » ne montre pas ce qu'annonçait la spécification** (une ligne resserrée pendant toute la conduite) : le moteur et le programme montrent la même chose, le rond 3 rappelé au pas 6 par R119. Signalé à `design-tactique` ; le moteur n'a pas été retouché.
- **Les tests** : `tests/Match.Agents.Decision/TestsDeSortirOuTenir.cs` (36 tests : les scènes aux nombres du programme, P1 « un écarté n'est pas un autre de rang 1 », P2 les filtres quand R115 est éteinte, P10 pas de couvreur au point pendant un duel, les interrupteurs, les réglages, les empreintes d'avant, la zone de danger, les angles nuls, la couverture, le doublon, aucune mémoire, le miroir, la profondeur, l'approche, le resserrement).

## Le pressing sur la passe (chantier 1 de l'audit : R126 à R130, 2026-12-20 : codé, éteint par défaut)

Le défaut (audit du 2026-12-20, S1) : pendant qu'une passe roule, personne ne va vers celui qui va la recevoir ; le défenseur qui sort n'est choisi qu'après le contrôle, donc le receveur a presque toujours le temps. Dans un vrai match, le défenseur qui voit la passe partir ferme le receveur pendant le trajet du ballon, s'il peut arriver avant le contrôle ; il presse sur un signal (passe lente, receveur dos au jeu, passe en retrait, receveur isolé, mauvais contrôle), sinon il ferme sans se jeter (sources : `recherche/tactique/08-comportements-defense-attaque.md`, sujets 1 et 4 ; `recherche/tactique/02-comportements-defensifs.md`, question 3 ; `recherche/tactique/09-principes-de-raphael-defense.md` ; section 1 de `specs/moteur-de-match/04-chantier-1-pressing-sur-la-passe.md`). Cinq règles, un interrupteur chacune :

- **R126, désigné dès la frappe** : dès qu'une passe au sol part vers un joueur de champ, l'équipe qui défend désigne un sortant sur le receveur. Il n'est retenu que s'il arrive **à temps** (au plus tard 2 pas après le ballon), à portée, et s'il n'est pas écarté par R119 ou R123. Parmi ceux qui ne sont pas dépassés, c'est **le plus haut** (le plus loin de son but) qui sort, pas le premier arrivé. Sans personne à temps, personne ne sort pendant le trajet.
- **R127, déclencheurs** : le désigné de R126 **presse** (motif `pressing`) si un signal est vrai : passe lente (il arrive avant le ballon), receveur dos au jeu, passe vers l'arrière, receveur isolé (aucun partenaire à 10 m) ; sinon il **ferme** (motif `cadrage`). Après la réception, un mauvais contrôle ou un receveur devenu isolé le fait presser. Une fois qu'il presse, il ne revient pas à « ferme ».
- **R128, sortant engagé** : le désigné déjà en place n'est plus rappelé par R119 (« faute de couverture ») à la désignation suivante.
- **R129, marge de maintien** : le désigné en place garde le rang 1 de R115 avec 1 m de marge.
- **R130, fuite seule** : dans l'approche freinée (R124), on ne compte plus toute la vitesse du porteur, seulement la part qui l'éloigne du sortant. Un porteur qui vient vers le sortant ne le fait plus accélérer.

Trois réglages nouveaux dans `donnees/reglages/agents.json`, **tous sans source** (valeurs de départ de la spécification, points C1-5, C1-6 et C1-11) : `declenchement.demi_angle` (45°), `declenchement.rayon_soutien` (10 m), `designation.marge_maintien` (1 m). Une valeur hors de ses bornes est refusée au chargement, avec son nom. Aucun tirage au sort de plus.

**Éteint dans le jeu** : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; toutes les situations d'avant gardent leur empreinte. Pour le regarder : `./simu match --graine 42 --avec-pressing-sur-la-passe` (les cinq règles, pour ce match seulement), ou les scènes ci-dessous (chaque fichier allume ses règles par sa clé `regles_allumees`). L'équipe A (ronds bleus) défend le but de gauche ; 10 pas = 1 seconde. Les scènes S79 et S80 ont été rejouées contre le programme de calcul (`python3 -I specs/moteur-de-match/calculs/pression_sur_la_passe.py`, depuis la racine du dépôt, qui finit par `RÉSULTAT : aucun écart`).

| Commande à copier | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation s79 --graine 1` | `62de.0a92.2d46` | Le carré 6 passe au carré 9, 15 m dans l'axe. **Dès le pas 2, pendant que le ballon roule**, le rond 7 (le milieu) est désigné et va se placer 2 m devant le point où le carré 9 recevra, motif `pressing` ; le rond 4 (le central), qui y serait le premier, **tient sa place**, `couverture`. Le rond 7 reste le désigné jusqu'à la passe du carré 9 (pas 13). À la première décision du carré 9 (pas 13), il est à 2,33 m de lui, côté but |
| `./simu situation s79-sans-regle --graine 1` | `5b32.9c1f.6cdb` | Règles éteintes (le jeu d'aujourd'hui) : du pas 2 au pas 11, **personne ne va vers le carré 9**. Le rond 7 n'est désigné qu'au pas 12, après le contrôle, `cadrage`. Il est à 1,99 m du carré 9 au pas 13 : dans cette scène il était posté tout près |
| `./simu situation s79-en-retard --graine 1` | `fcf0.9ad5.6356` | **Un défaut connu de R126**, gardé pour être vu (calage écrit par la spécification : le rond 7 en (42 ; 1,5)). Le rond 7 est désigné au pas 2 et part ; **au pas 5 il perd la sortie au profit du rond 4**, puis la reprend au pas 12. Voir « Ce qu'il faut savoir » |
| `./simu situation s79-laterale --graine 1` | `c75b.1807.2e83` | Une passe latérale de 14 m ; le carré 10 est à côté du receveur. Aucun signal : le rond 7 **ferme sans se jeter**, motif `cadrage`, du pas 2 à la passe du carré 9. Au pas 12 il est à 2,11 m de lui et ne tacle pas |
| `./simu situation s79-isolee --graine 1` | `3321.3fee.2540` | La même sans le carré 10 : le receveur est isolé, le rond 7 **presse**, motif `pressing` |
| `./simu situation s79-retrait --graine 1` | `6bc5.8314.6c7c` | Une passe vers l'arrière, en diagonale : le rond 7 **presse** dès le pas 2, couvert par le rond 4. Au pas 12 il est à 1,59 m du carré 9 |
| `./simu situation s79-loin --graine 1` | `5b40.ff09.0034` | Les ronds 7 et 4 sont trop loin pour arriver à temps : **personne n'est désigné pendant que le ballon roule** (pas 2 à 11). Le rond 7 est désigné au pas 12, comme aujourd'hui ; au pas 13 l'adversaire le plus proche du carré 9 est à 7,53 m |
| `./simu situation s79-loin-cran-5 --graine 1` | `2d99.8630.814b` | La même avec `effort_pressing` au cran 5 : toujours personne pendant le trajet. Le réglage dit jusqu'où un joueur va, il ne fait pas sortir un joueur qui arriverait trop tard |
| `./simu situation s80 --graine 1` | `e30d.2d97.51f8` | R124 et R130. Le carré 8 conduit **vers** le rond 3. Le rond 3 sort au pas 6, ne dépasse pas 4,3 m/s, freine dès le pas 16 et **s'arrête au pas 23 devant le porteur**, en (32,15 ; 0) ; puis il recule avec lui et finit en (29 ; 0), à 2 m du porteur arrêté |
| `./simu situation s80-sans-regle --graine 1` | `8346.62a1.f743` | R124 seule : le rond 3 monte à 4,8 m/s et **croise le porteur** : au pas 24 il est en (33,20 ; 0), derrière le carré 8 qui est en (33,10 ; 0) |
| `./simu situation s80-il-fuit --graine 1` | `668e.980a.f22c` | Le porteur s'en va droit devant le sortant : **mêmes mouvements que `s77-il-fuit`** (même empreinte) : R130 n'y change rien |
| `./simu situation s76-sans-regle-engage --graine 1` | `3f79.2ddb.64d6` | `s76-sans-regle` avec R128 : le rond 3 sort au pas 1 et **garde la sortie jusqu'à la fin** (sans R128, elle change de mains aux pas 21, 31 et 36) |
| `./simu situation s76-il-avance-engage --graine 1` | `a33c.e444.cadb` | `s76-il-avance` avec R128 : le rond 3 sort au pas 26 et garde la sortie jusqu'au pas 55 (sans R128 : changements aux pas 31, 41, 46, 56, 66). Au pas 56 elle passe au rond 4 par une désignation ordinaire, pas faute de couverture |
| `./simu situation s78-conduite-engage --graine 1` | `dfd3.ca21.5720` | `s78-conduite` avec R128 : le rond 3 garde la sortie pendant toute la conduite et finit en (33,08 ; 9,45) ; **la ligne reste resserrée derrière lui** (sans R128, il est rappelé au pas 6) |

Si tu vois autre chose : copie le message et donne-le au CEO.

Ce qu'il faut savoir :

- **Sur un match** (des signaux, pas des cibles ; rien n'a été réglé pour les obtenir) : `./simu match --graine 42 --avec-pressing-sur-la-passe` donne `Match joué : 41742 pas simulés, 5388 événements.`, `Empreinte : bed3.477c.ffda`, la ligne `Pressing sur la passe (R126 à R130) allumé par l'option --avec-pressing-sur-la-passe : éteint dans le jeu, l'empreinte n'est pas celle du jeu.`, puis, à la fin, le bloc `Pressing sur la passe (R126 à R130) : des signaux, pas des cibles ; règles allumées : R126, R127, R128, R129, R130.` et ses six lignes (a) à (f). Graine 18 : `Empreinte : 4be9.b6ca.24b6`.
- **Ce que disent les six lignes**, graine 42, éteint puis allumé : (a) passes au sol avec un défenseur désigné pendant le trajet : 0 sur 1267, puis 295 sur 1301 (22,7 %) ; (b) 301 désignations en vol, signaux : passe lente 163, dos au jeu 26, vers l'arrière 1, isolé 204, aucun 27 ; (c) à la première décision du receveur, adversaire à 2 m ou moins : 9,6 % puis 12,2 % ; pression nulle : 57,4 % puis 47,0 % ; distance moyenne 5,09 m puis 4,55 m ; (d) changements de désigné pendant un trajet : 6, tous « il n'était plus à temps » ; (e) allers-retours : 81 sur 679 changements, puis 85 sur 745 ; (f) vitesse du sortant à l'approche : 3,73 puis 3,85 m/s.
- **Le bloc existe aussi option éteinte** : il dit `éteint par défaut ; pour l'allumer : --avec-pressing-sur-la-passe.` et donne quand même (a), (c), (e) et (f), qui ne changent aucune décision (pour comparer avant et après).
- **R128 et R130 ne font rien sans le lot 2** : R128 retouche R119 et R130 retouche R124, toutes deux éteintes dans le jeu. Pour les voir en match : `./simu match --graine 42 --avec-sortir-ou-tenir --avec-pressing-sur-la-passe` (`Empreinte : bf30.08c2.99e5`). Contre le lot 2 seul (`41b7.1d3e.7633`) : (e) sorties perdues faute de couverture 45 puis 0 ; allers-retours 117 sur 773 changements puis 85 sur 716 ; vitesse à l'approche 4,21 puis 3,97 m/s ; (a) 143 passes sur 1290 (11,1 %) ont un désigné en vol (R119 et R123 écartent plus de monde).
- **Défaut connu 1, « il n'était plus à temps »** : R126 relit à chaque pas si le désigné arrive à temps, avec la mesure de R115 qui le compte **comme s'il repartait arrêté**, alors qu'il court déjà. Un désigné parti juste à temps est donc jugé en retard au bout de quelques pas ; si un autre défenseur est à temps, il lui prend la sortie (`s79-en-retard` : pas 5). En match : 6 fois (graine 42), 2 fois (graine 18). Le moteur fait ce qu'écrit la règle ; signalé à `design-tactique`, pas retouché.
- **Défaut connu 2, presser n'amène pas au contact** : en vol, le désigné vise le point 2 m devant le receveur, côté but (point sans source C1-3). À la réception il est donc à environ 2,3 m, pas à 1 m. Dans S79 le receveur a même un adversaire un peu plus près sans la règle (1,99 m) qu'avec (2,33 m), parce que le rond 7 était posté à côté.
- **Peu de passes sont concernées** : 22,7 % des passes au sol (graine 42) ont un désigné en vol ; pour les autres, personne n'arrive à temps ou n'est à portée. C'est un constat, pas un réglage à corriger ici.
- **Scènes recalées** (dit aussi dans chaque fichier et dans l'en-tête du programme) : S79 se joue avec le rond 7 en (40,5 ; 1) et non (42 ; 1,5) ; « retrait » se joue en diagonale (dans l'axe, le sortant coupe la passe au lieu de presser le receveur) ; « laterale » se lit « à 0,5 m de son point au plus », aucun calage ne pose le rond 7 exactement ; dans S80 le rond 3 n'est désigné qu'au pas 6.
- **Pour regarder sur la page** : `./simu match --graine 42 --avec-pressing-sur-la-passe` puis `./simu rejouer --graine 42 --avec-pressing-sur-la-passe` : `Identique au journal enregistré : OUI`, `Empreinte : bed3.477c.ffda`. Redonne les mêmes options qu'à `match` : le journal ne les garde pas. Sans elle, `rejouer` répond `NON` avec une ligne `Piste la plus courante`.
- **Sur un lot** : `./simu lot --matchs 20 --differencie --avec-pressing-sur-la-passe` (voir « Le lot différencié »). L'option est refusée sans `--differencie`.
- **Pour l'allumer** : dans une situation, la clé `regles_allumees` accepte `pression_sur_la_passe` (R126), `declencheurs_de_pression` (R127), `sortant_engage` (R128), `marge_de_maintien` (R129), `fuite_seule` (R130) ; dans `./simu match`, `./simu rejouer` et `./simu lot --differencie`, l'option `--avec-pressing-sur-la-passe` (les cinq) ; dans les tests, `MoteurAgents.AvecPressionSurLaPasse`, `AvecDeclencheurs`, `AvecSortantEngage`, `AvecMargeDeMaintien`, `AvecFuiteSeule` (les cinq : `AvecPressingSurLaPasse`). R127 sans R126 ne change rien ; R128 sans R119, R130 sans R124 non plus.
- **Les tests** : `tests/Match.Agents.Decision/TestsDuPressingSurLaPasse.cs` (27 tests : les scènes aux nombres du programme, chaque interrupteur seul, les empreintes d'avant, les empreintes allumées, chaque signal, le plus haut d'abord, le chasseur jamais désigné, le mauvais contrôle, le sortant engagé, la marge, la fuite seule, le miroir, aucune mémoire, les commandes `match`, `rejouer` et `lot`).

## Le tir et le gardien (chantier 2 de l'audit : R131 à R139, 2026-12-21 : codé, éteint par défaut)

Le défaut : dans le jeu d'aujourd'hui, la précision d'un tir ne dépend pas de sa force, le tireur vise toujours le même point, le gardien arrête un tir par un rayon et un tirage, et il reste sur la droite centre du but – ballon, à 2 m de son centre, quoi qu'il arrive (lot différencié : 88 buts par match pour l'équipe forte). Le comportement réel (`../recherche/tactique/10-tir-et-gardien.md`) : frapper fort disperse ; le pied faible est moins précis ; le tireur choisit son coin et sa force selon le gardien et les défenseurs ; le gardien se place sur la bissectrice, monte quand le ballon est loin, ferme l'attaquant seul, sort sur le ballon qu'il atteint le premier. Spécification : `../specs/moteur-de-match/05-chantier-2-tir-et-gardien.md`. Les nombres des scènes viennent de `../specs/moteur-de-match/calculs/tir_et_gardien.py` (`python3 ../specs/moteur-de-match/calculs/tir_et_gardien.py` finit par `RÉSULTAT : aucun écart`).

Neuf règles, **un interrupteur chacune**, toutes éteintes dans le jeu :

- **R131, la force disperse** (`dispersion_du_tir`) : les écarts-types du tir (largeur et hauteur) grandissent avec la vitesse de frappe ; au-dessus de `tir.part_vitesse_interieur` de sa vitesse maximale, le joueur frappe au cou-de-pied, moins précis en hauteur. La ligne `tir` du journal gagne `vitesse` et `surface` (`interieur`, `cou_de_pied`).
- **R132, le pied du tir** (`pied_du_tir`) : un défenseur qui presse du côté du pied fort oblige à frapper du pied faible, moins précis selon l'attribut `pied_faible`. La ligne `tir` gagne `pied_du_tir` (`fort`, `faible`). Sans R131, la règle ne change rien (elle multiplie les écarts-types de R131).
- **R133, une seule chance du tir** (`chance_du_tir_unique`) : la réussite estimée par le porteur est calculée par la même fonction que celle qui joue le tir : 14 × 14 erreurs possibles, pesées par des poids entiers (somme 100 000 par axe), chacune suivie jusqu'au but : contrée, à côté, arrêtée, ou but. La ligne `tir` gagne `p_estime`. (Avec R158 du lot de corrections du diagnostic, éteinte dans le jeu, le porteur ne lit plus l'arrêt exact : il l'estime sans connaître les réflexes du gardien ; la Physique garde le calcul exact.)
- **R134, il choisit son point** (`choix_de_la_visee`) : 9 largeurs × 3 hauteurs × 3 forces = 81 candidats, il prend le meilleur (ordre fixe à égalité, aucun tirage).
- **R135, l'arrêt dans le plan du gardien** (`arret_du_gardien`) : temps de réaction (attribut `reflexes`), puis plongeon ; il arrête ce que son envergure atteint dans le temps qui reste. Plus de tirage au sort pour l'arrêt.
- **R136, la bissectrice** (`gardien_bissectrice`) : il se place sur la bissectrice de l'angle ballon – poteaux, à `gardien.avancee_tir` de sa ligne.
- **R137, il monte** (`gardien_monte`) : ballon à plus de `gardien.distance_loin` de son but, il avance jusqu'à `gardien.avancee_loin` de plus (ne fait rien sans R136).
- **R138, fermer, sortir ou tenir** (`gardien_sort_ou_tient`) : il ferme l'attaquant seul arrivé à `gardien.distance_fermeture` (motif `fermeture_gardien`) ; il sort sur un ballon libre qu'il atteint le premier dans sa surface (motif `sortie_gardien`) ; sinon il tient.
- **R139, il court avec ses attributs** (`gardien_attributs_de_course`) : sa vitesse, son accélération et sa réaction viennent de ses attributs et non plus des valeurs `gardien_provisoire.…`.

29 réglages nouveaux dans `donnees/reglages/agents.json` (257 valeurs alors, 260 depuis le chantier 3, 262 depuis le chantier 4, 268 depuis le lot de corrections du diagnostic, 270 depuis le lot « valeur de la possession », 271 depuis le lot 12, 272 depuis le lot 14b, 280 depuis le lot 15) : 15 `tir.…` et 14 `gardien.…`, valeurs de départ de la spécification, **aucune ajustée pour obtenir un chiffre**. Les trois parts de vitesse de R134 s'appellent `tir.part_vitesse_basse`, `tir.part_vitesse_moyenne` et `tir.part_vitesse_haute` (la spécification écrit `tir.parts_de_vitesse`, une liste : le fichier n'a pas de liste, et un nom de réglage n'a pas de chiffre). Trois attributs de joueur facultatifs : `pied` (`droit` ou `gauche`), `pied_faible` et `reflexes` (0 à 100) ; absents du fichier d'équipe, ils valent `droit`, 50 et 50, et l'en-tête du journal le dit (`attributs_par_defaut` ; depuis D1, 2026-12-21, `reflexes` n'y est cité que si un GARDIEN ne l'a pas : il ne se lit que pour lui). Aucun tirage au sort de plus : R135 en retire un.

**Éteint dans le jeu** : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; `--avec-fermeture-des-lignes` donne toujours `abde.a9d4.c182` et `--avec-pressing-sur-la-passe` `bed3.477c.ffda` ; les 206 situations d'avant gardent leur empreinte. Pour le regarder : les scènes ci-dessous (chaque fichier allume ses règles par sa clé `regles_allumees`), ou `./simu match --graine 42 --avec-tir-et-gardien` (les neuf règles, pour ce match seulement). Dans les scènes, l'équipe A (ronds bleus) attaque vers la droite ; le gardien est le carré 1.

| Commande à copier | Empreinte | Ce que tu dois voir |
|---|---|---|
| `./simu situation s81 --graine 1` | `52a9.72f8.374a` | Le rond 10 tire à 18 m/s, de l'intérieur du pied, vers le coin. Le ballon entre **dans le cadre**, à 8 cm du poteau. Dans la liste des événements, la ligne `tir` porte `vitesse` 18,00 et `surface` `interieur` |
| `./simu situation s81-vitesse-23 --graine 1` | `ad3c.65f0.7826` | La même frappe à 23 m/s, au cou-de-pied : le ballon passe **à côté** du poteau (8 cm) : frapper plus fort disperse |
| `./simu situation s81-pression --graine 1` | `315f.ffcd.ed79` | Un carré à 1 m derrière le tireur : le ballon passe à côté (24 cm) |
| `./simu situation s81-sans-regle --graine 1` puis `s81-vitesse-23-sans-regle` | `2b01.7236.fd05` puis `06ed.e9e3.3696` | Règle éteinte (le jeu d'aujourd'hui) : le ballon franchit la ligne **au même point** à 18 et à 23 m/s ; la ligne `tir` n'a ni `vitesse` ni `surface` |
| `./simu situation s82 --graine 1` | `0ebe.08cb.921f` | Le carré 4 est à la droite du rond 10, droitier : il frappe du pied faible (`pied_du_tir` `faible`), le ballon passe à 37 cm du poteau |
| `./simu situation s82-gauche --graine 1` | `084e.a8d2.dc15` | Le carré 4 est à sa gauche : `pied_du_tir` `fort`, le ballon passe à 13 cm du poteau. Seul le pied a changé |
| `./simu situation s82-ambidextre --graine 1` | `79bc.ba39.c12f` | Le rond 10 a un `pied_faible` de 100 : `pied_du_tir` `faible`, mais le même point franchi que dans `s82-gauche` |
| `./simu situation s83 --graine 1` | `dc8c.7a4c.bdd8` | Le rond 10, seul à 16 m, choisit lui-même : ras de terre, dans le coin à sa droite, à pleine force (`vitesse` 23,00, `surface` `cou_de_pied`, `p_estime` 0,379). **But** : le carré 1 plonge et n'y est pas |
| `./simu situation s83-gardien-decale --graine 1` | `541b.88e0.526e` | Le carré 1 part décalé de 1,5 m : le rond 10 vise **le côté ouvert**, moins fort (18,40 m/s, de l'intérieur), `p_estime` 0,904 |
| `./simu situation s83-defenseur --graine 1` | `63a7.ad7c.d016` | Un carré sur la ligne du coin droit : le rond 10 choisit **l'autre coin** |
| `./simu situation s83-reflexes-20 --graine 1` puis `s83-reflexes-80` | `bbd5.871c.400e` puis `707a.a7f2.d72f` | Le gardien a des réflexes de 20 puis de 80 : `p_estime` 0,458 puis 0,287 (0,379 à 50) |
| `./simu situation s84 --graine 1` | `bdd8.6f0f.18a0` | Le rond 7 traverse le terrain avec le ballon, à 15 m du but. Le carré 1 le suit en restant à 2 m de sa ligne, un peu plus près du poteau du côté du ballon que la droite centre du but – ballon |
| `./simu situation s84-sans-regle --graine 1` | `90a5.0baa.bdc2` | Règle éteinte : le carré 1 tourne sur un arc à 2 m du centre du but |
| `./simu situation s85 --graine 1` | `d0b0.109b.d039` | Le rond 9 arrive seul. Le carré 1 tient (motif `gardien`) jusqu'au pas 13 ; **au pas 14**, le rond 9 est à 2,72 m (3 m ou moins) : il ferme, motif `fermeture_gardien`, à pleine allure vers le ballon |
| `./simu situation s85-pas-seul --graine 1` | `9121.c9ad.d8c5` | Un carré suit le rond 9 à 1 m : l'attaquant n'est pas seul, le carré 1 tient jusqu'au bout |
| `./simu situation s85-sans-regle --graine 1` | `cb7f.78eb.681c` | Règle éteinte : le carré 1 ne bouge pas de sa place |
| `./simu situation s86 --graine 1` | `4146.8f18.77dc` | Une passe en profondeur dans la surface. Sa réaction écoulée (**pas 8**), le carré 1 sort, motif `sortie_gardien`, et **prend le ballon au pas 25**, avant le rond 9 |
| `./simu situation s86-attaquant-devant --graine 1` | `32f0.06cf.6b6e` | Le rond 9 part 4 m plus près : il est le premier au ballon, le carré 1 **tient** (jamais `sortie_gardien`) |
| `./simu situation s86-sans-regle --graine 1` | `6a94.b84c.82ab` | Règle éteinte : le carré 1 reste devant son but, le rond 9 arrive le premier |
| `./simu situation s87 --graine 1` | `6647.93bd.1db3` | Le ballon est à 45 m du but : le carré 1 monte et se pose à 8,34 m de sa ligne |
| `./simu situation s87-loin --graine 1` | `85d8.38b4.496e` | Ballon à 65 m : il se pose à 13,1 m de sa ligne, pas plus loin |
| `./simu situation s87-sans-monter --graine 1` | `76eb.50af.c3e6` | R137 éteinte : il reste à 2 m de sa ligne |

Ce qu'il faut savoir :

- **Sur un match** (des signaux, pas des cibles ; rien n'a été réglé pour les obtenir) : `./simu match --graine 42 --avec-tir-et-gardien` donne `Match joué : 40932 pas simulés, 5232 événements.`, `Empreinte : 27e9.128b.bd9c`, la ligne `Tir et gardien (R131 à R139) allumés par l'option --avec-tir-et-gardien : éteints dans le jeu, l'empreinte n'est pas celle du jeu.`, et un bloc de quatre lignes à la fin :
  - `(b) Tirs frappés : 123, dont 33 du pied faible. Par part de la vitesse maximale et par surface : part 0,8, interieur : 7 cadrés, 3 non cadrés, 1 contrés ; part 1, cou_de_pied : 74 cadrés, 31 non cadrés, 7 contrés.`
  - `(c) Arrêts sur tirs cadrés, par hauteur au plan du but : bas (moins de 0,8 m) 47 sur 74 ; mi-hauteur 4 sur 5 ; haut (plus de 1,6 m) 2 sur 2.`
  - `(d) Points visés (de la gauche du tireur à sa droite, 9 points) : ras de terre [41 8 7 0 1 0 4 14 48] ; mi-hauteur [0 0 0 0 0 0 0 0 0] ; haut [0 0 0 0 0 0 0 0 0] ; hors de la carte (R134 éteinte, ou tir forcé) : 0.`
  - `(e) Distance du gardien à sa ligne au pas du tir : moins de 1 m : 0 ; 1 à 2,5 m : 112 ; 2,5 à 4 m : 1 ; 4 à 6 m : 3 ; 6 à 10 m : 7 ; 10 m et plus : 0 ; tirs sans gardien adverse : 0. Pas en fermeture_gardien : 0 ; en sortie_gardien : 206 ; ballons pris en sortie : 6.`

  Graine 18 : `Empreinte : a699.f837.7f77`. Avec `--avec-pressing-sur-la-passe` en plus, graine 42 : `ef32.f470.a8c9`. Option éteinte, le bloc dit comment l'allumer et les empreintes sont celles d'avant.
- **Pour regarder sur la page** : `./simu match --graine 42 --avec-tir-et-gardien` puis `./simu rejouer --graine 42 --avec-tir-et-gardien` : `Identique au journal enregistré : OUI`, `Empreinte : 27e9.128b.bd9c`. Redonne l'option : le journal ne la garde pas. Sans elle, `rejouer` répond que ce n'est pas le même match et dit pourquoi : `le gardien provisoire (enregistré : non ; aujourd'hui : oui) : l'un des deux matchs a été joué avec l'option --avec-tir-et-gardien`.
- **Sur un lot** : `./simu lot --matchs 20 --differencie --avec-tir-et-gardien` (voir « Le lot différencié », où sont les chiffres sans et avec). L'option est refusée sans `--differencie`.
- **Le coût** : le lot de 20 matchs dure le même temps sans et avec (21,0 s puis 20,2 s, 4 cœurs). Le choix de la visée (81 candidats × 196 erreurs) coûte 1,17 ms par décision de tir avec les réductions de coût, 33,7 ms sans (mesure sur une photo de 22 joueurs). Les réductions ne changent aucun résultat : un test compare les 81 sommes, sur 11 photos, à la fonction sans réduction (`SommeDeReference`), au nombre entier près. Trois réductions sur les quatre prévues : les tests sans boucle d'abord, le contre une fois par direction au sol, les seuls joueurs du triangle tireur – poteaux ; la « borne haute » n'est pas une étape à part (la somme sans contre se calcule dans la même boucle, sans coût de plus).
- **Lectures retenues, là où la spécification laissait le choix** (à valider) : (1) R138, sortir : on compare les pas où le ballon arrive au point d'accès de chacun (celui de R57) ; le gardien sort s'il y est **strictement** le premier, si ce point est dans sa surface, si sa réaction est écoulée, et si le ballon n'est ni un tir ni une passe de son équipe. Un vrai gardien sort quand il juge qu'il y sera le premier. (2) Sa réaction dans R57 : son attribut `anticipation` quand R139 est allumée, sinon `gardien_provisoire.niveau` (à 50 : 0,7 s, comme un joueur de champ). (3) R138, fermer : l'attaquant est « seul » si aucun partenaire de champ du gardien n'est strictement plus près du ballon que le gardien.
- **Défaut connu 1, R136 fait quitter le but pour un ballon près de la ligne de but** : « à 2 m de la ligne, sur la bissectrice » tombe hors des poteaux quand le ballon est près de la ligne de but et loin de l'axe. Match 42 allumé : le gardien est à moins de 3 m de sa ligne et hors de ses poteaux pendant 799 de ses 79 054 pas (1,0 %), jusqu'à 13,6 m de l'axe ; au pas 10937, ballon à 4,04 m de la ligne et à 18,19 m de l'axe, sa cible est à 9,36 m de l'axe, 5,7 m à l'extérieur du poteau. Le moteur fait ce qu'écrit la règle ; un test fige ce comportement sous le nom « ÉCART SIGNALÉ ». Signalé à `design-tactique` ; proposition : garder la cible entre les poteaux.
- **Défaut connu 2, le gardien monté est battu de loin** : avec R137, un gardien à 4 m ou plus de sa ligne ne revient pas à temps sur une frappe tendue de 25 à 35 m, et le tir du moteur n'a ni courbe ni lob à juger. Lot différencié allumé : 41,3 % de conversion à 25 m et plus (66 sur 160). Signalé à `design-tactique` et `design-equilibrage` ; rien n'a été réglé.
- **Défaut connu 3** : un ballon au sol frappé à bout portant droit sur le gardien debout passe (son centre est à 1 m de haut, son rayon sans bouger 0,90 m : l'exemple 2 de la spécification). **Défaut connu 4** : en courant sur un ballon qui sort, le gardien peut dépasser sa ligne de but de 1,37 m au plus (ses cibles, elles, restent dans sa surface). **Défaut connu 5** : l'estimation `p_estime` est devenue un peu optimiste, de 3 à 9 points par bande de distance (elle fige les joueurs ; avant le chantier elle était pessimiste de 10 à 30 points).
- **Écart de texte** : la spécification dit pour `s83-defenseur` « 168 nœuds sur 196 contrés » ; le programme, qui fait foi, et le moteur en trouvent 140.
- **Pour l'allumer** : dans une situation, la clé `regles_allumees` accepte les neuf noms entre parenthèses ci-dessus ; dans `./simu match`, `./simu rejouer` et `./simu lot --differencie`, l'option `--avec-tir-et-gardien` (les neuf) ; dans les tests, `MoteurAgents.AvecTirEtGardien`.
- **Les tests** : `tests/Match.Agents/TestsDuTirEtDuGardienChantier2.cs` (44 tests : les scènes aux nombres du programme, chaque interrupteur seul, les empreintes d'avant, l'empreinte allumée, la somme exacte sur 196 nœuds, les réductions de coût sans effet, les tests de sens, l'arrêt, la bissectrice, la montée, fermer et sortir branche par branche, les attributs de course, le tir de repli, un tir forcé par une Décision factice, les commandes `match`, `rejouer` et `lot`).

## La valeur du jeu du porteur (chantier 3 de l'audit : R140 à R148, 2026-12-21 : codé, éteint par défaut)

Spécification : `specs/moteur-de-match/06-chantier-3-valeur-du-jeu.md`. Ce chantier change la façon dont le porteur NOTE ses options : chaque option vaut une probabilité de but (ce qu'on gagne si elle réussit, moins ce que l'adversaire gagne si elle échoue), au lieu d'une distance au but. Neuf règles, **un interrupteur chacune, toutes éteintes dans le jeu** :

| Règle (nom dans `regles_allumees`) | Ce qu'elle fait |
|---|---|
| R140 (`unite_de_but`) | Toutes les notes en probabilité de but ; les 12 constantes de note sont lues multipliées par e = `menace.max` / `valeur.max` (0,2083). Exige R133 (chantier 2) : refus en clair sinon |
| R141 (`lieu_lit_la_defense`) | Un lieu vaut le plus grand de trois nombres : la carte de fond B (0,0625 au but), sa chance de tir, la chance de tir au bout de sa course libre ; la défense est projetée au moment où le ballon y arrive |
| R142 (`course_libre`) | La course libre : jusqu'où le joueur peut courir vers le but avant qu'un adversaire le rejoigne |
| R143 (`perte_lue`) | Ce que vaut le ballon perdu : la carte de fond de l'adversaire ou sa chance de tir |
| R144 (`attente_du_demarquage`) | Temporiser vaut aussi la meilleure passe d'une demi-seconde plus tard (N*) |
| R145 (`dribble_comme_le_duel`) | La réussite du dribble est celle du duel même (1 − la chance du défenseur de R83) |
| R146 (`centre_aile_libre`) | Le centre s'évalue sur l'aile dans le dernier tiers et vaut la remise de la tête |
| R147 (`conduite_le_long_de_l_aile`) | Une quatrième conduite, `conduite_aile`, tout droit vers la ligne de but |
| R148 (`sans_tir_de_repli`) | Plus de tir de repli (R113). Exige R140 et R141 |

3 réglages nouveaux dans `donnees/reglages/agents.json` (260 valeurs alors, 262 depuis le chantier 4, 268 depuis le lot de corrections du diagnostic, 270 depuis le lot « valeur de la possession », 271 depuis le lot 12, 272 depuis le lot 14b, 280 depuis le lot 15) : `menace.max` (0,0625), `menace.points_de_tir` (3), `course.distance_arret` (11 m), valeurs de la spécification, **aucune ajustée pour obtenir un chiffre**.

**Éteint dans le jeu** : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; `--avec-fermeture-des-lignes` `abde.a9d4.c182`, `--avec-pressing-sur-la-passe` `bed3.477c.ffda`, `--avec-tir-et-gardien` `27e9.128b.bd9c`.

**Pour l'allumer** : dans une situation, la clé `regles_allumees` accepte les neuf noms du tableau ; dans `./simu match`, `./simu rejouer` et `./simu lot --differencie`, l'option `--avec-valeur-du-jeu` (les neuf), **toujours avec `--avec-tir-et-gardien`** (seule, elle est refusée avec un message qui donne la commande à écrire) ; dans les tests, `MoteurAgents.AvecValeurDuJeu`.

```
Commande à copier : ./simu match --graine 42 --avec-tir-et-gardien --avec-valeur-du-jeu
Ce que tu dois voir : Match joué : 41973 pas simulés, 5185 événements.
                      Empreinte : 3118.66ba.35cd
                      Valeur du jeu (R140 à R148) allumée par l'option --avec-valeur-du-jeu : éteinte dans le jeu, l'empreinte n'est pas celle du jeu.
                      plus bas, le bloc « Valeur du jeu (R140 à R148), compteurs hors journal » : (a) Décisions du porteur : 3984 ...
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Autres empreintes allumées : graine 18, `2993.3403.0821` ; graine 42 avec `--avec-pressing-sur-la-passe` en plus (chantiers 1, 2 et 3), `04fc.677c.b452`. `./simu rejouer --graine 42 --avec-tir-et-gardien --avec-valeur-du-jeu` répond `Identique au journal enregistré : OUI`.

**Lire pourquoi le porteur a choisi** : `./simu situation NOM --graine 1 --notes-du-porteur --sans-ouvrir` affiche, à chaque décision, une ligne par option : la réussite `p`, la note sans bruit et avec bruit, puis (R140 allumée) `Q` (la valeur du lieu), la composante retenue (`tir`, `course` ou `fond`), la course libre en mètres, le presseur imaginé, le moment `t` où le ballon arrive, `Qadv` (la valeur de la perte) ; pour la temporisation `N*` et l'option qui le donne (`par attente` si N* dépasse la valeur de rester) ; pour le centre `remise 9 vers 10`.

```
Commande à copier : ./simu situation s88 --graine 1 --notes-du-porteur --sans-ouvrir
Ce que tu dois voir : Pas 2 : A6 décide (cas « jeu », phase attaque_placee, pression 0,310, possession 2 pas). Choix : passe_sol 4.
                      une ligne « passe_sol 4 » avec : note 0,01247 ... Q 0,01840 (fond, course libre 6 m, presseur 8)  t 0,900 s
Si tu vois autre chose : copie le message et donne-le au CEO.
```

### Les situations S88 à S94 (23 fichiers ; graine 1, notes sans bruit)

Écrites par `python3 specs/moteur-de-match/calculs/ecrire_situations_s88_s94.py` (on doit lire `23 situations écrites dans jeu/donnees/situations/`). **Quatre scènes sur sept ne montrent pas le constat que la spécification attendait** : c'est dit ici et dans la description de chaque fichier ; aucune valeur n'a été réglée pour les faire réussir.

| Situation | Empreinte | Ce qu'on voit sur le moteur réel |
|---|---|---|
| `s88` | `805a.1f9a.e8e0` | **Constat montré.** A6, pressé, passe EN ARRIÈRE à A4 au pas 2 (note 0,0125 ; conduire vers le but vaut moins que 0) |
| `s88-sans-regle` | `8606.e809.aaa6` | Chantier 3 éteint : A6 temporise, puis passe à A4 au pas 7 |
| `s88-unite-seule` | `805a.1f9a.e8e0` | R140 seule : la passe vers A4 garde la meilleure note |
| `s89` | `f9ce.f156.aa9b` | **Constat NON montré.** A7 tire de 33 m (chance 0,19 du chantier 2) ; le renversement vers A11 ne vaut que la carte de fond (0,0296), moins que la passe vers A8 |
| `s89-cote-ouvert` | `2dd9.86ef.1566` | A7 tire aussi (la spécification attendait une conduite vers le but) |
| `s89-sans-course` | `f9ce.f156.aa9b` | R142 éteinte : mêmes notes que `s89` |
| `s90` | `e5df.479a.b226` | **Constat NON montré.** La temporisation porte bien N* = 0,0244 (la passe vers A9, fermée aujourd'hui, ouverte dans une demi-seconde), mais A10 conduit vers le but (0,0347) |
| `s90-sans-attente` | `e5df.479a.b226` | R144 éteinte : plus de N*, même choix |
| `s90-immobile` | `d30e.be29.b397` | A9 ne court pas : A10 lui passe au pas 2 |
| `s91` | `8c00.8d93.00d9` | **Constat montré, par un autre geste.** A8 joue dans le dos de la ligne pour A9, par une passe lobée (attendue : au sol) ; les deux passes portent la composante `course` |
| `s91-rapide` | `672a.7c48.31f9` | La passe au sol perd sa composante `course` ; la lobée la garde et reste choisie (écart) |
| `s91-sans-course` | `8c00.8d93.00d9` | R142 éteinte : plus de composante `course` ; la lobée reste choisie par la chance de tir de son point de chute (écart) |
| `s92` | `a52c.1a6f.91da` | **Constat montré.** A7 dribble B2 (réussite 0,57, celle du duel ; course libre 21 m derrière) |
| `s92-couvert` | `9f56.fcc4.f32f` | **Constat montré, scène ajustée** (A2 ajouté en soutien). La note du dribble tombe de 0,380 à 0,015 ; A7 remet en retrait à A2 (0,0175 : écart mince) |
| `s92-sans-regle`, `s92-couvert-sans-regle` | `606e.f90f.b09b`, `9c32.8cfd.f609` | Chantier 3 éteint : mêmes notes avec ou sans couverture, il dribble |
| `s93` | `bb8f.980d.8173` | **Constat NON montré.** Le centre est évalué (réussite 0,50, remise de A9 vers A10, note 0,189) et `conduite_aile` existe (0,182), mais A7 passe au sol à A9 (0,467) |
| `s93-seul` | `cbf4.b516.c5d6` | Sans second partenaire, le centre ne vaut que la carte de fond (0,0526) |
| `s93-presse` | `88a0.52a4.a95e` | La réussite du centre baisse de 0,125 (0,375) |
| `s93-sans-regle` | `d6ae.1e95.cafe` | Chantier 3 éteint : A7 tire de 33 m sur l'aile (chance 0,38 du chantier 2) |
| `s94-il-arrive` | `8db8.604a.3391` | A8 ne tire pas au pas 2 : un pas de côté vaut plus (0,182) que sa chance de tir (0,161) ; aucun tir « de repli » |
| `s94-il-reste` | `8d6b.5f60.3a7a` | A8 garde et conduit à 45° vers un lieu qui vaut 0,383 |
| `s94-sans-regle` | `aef6.32aa.41e3` | Chantier 3 éteint : R113 joue, A8 tire au pas 2, `repli` « oui » |

Deux scènes ont été ajustées par le développeur (jamais une valeur) : dans `s90`, A9 part de (83 ; −1,4) pour être en (83 ; −2) sur la photo que lit A10 ; dans `s92`, A2 est ajouté en soutien, sans quoi la scène n'offrait aucune autre issue que le dribble.

### Ce que disent les écarts (des signaux, à trancher par Raphaël ; rien n'a été réglé)

1. **La chance de tir du chantier 2 domine tout.** Elle vaut 0,19 à 33 m dans l'axe, 0,38 à 33 m sur l'aile, 0,67 à 8 m, quand la carte de fond ne dépasse pas 0,0625. Dans l'unité « probabilité de but », tout lieu d'où l'on voit le but vaut donc trois à dix fois plus que le reste : S89, S91 `sans-course` et S93 `sans-regle` viennent de là. Le défaut est en amont (modèle du tir et gardien), pas dans R140 à R148.
2. **Avancer librement bat attendre et renverser** (point P3 de la note de relecture) : une conduite sans adversaire réussit à 0,95, une passe à 0,70 ou 0,75 vers un lieu qui ne vaut guère plus : S89 et S90.
3. **Le centre ne vaut que la remise** (question D de la spécification) : une passe au sol vers le même partenaire vaut sa chance de tir entière : S93 ; sur 20 matchs, le centre est évalué 1315 fois et jamais choisi.
4. **Lecture choisie par le développeur, à valider** : quand le porteur GARDE le ballon (conduite, dribble, temporisation), les adversaires n'ont pas de temps de réaction dans le calcul de la course libre ; ils gardent leurs 0,7 s pour une passe ou un centre (une frappe). La lettre de R142 donnait 0,7 s à tous, ce qui laissait passer le porteur devant un défenseur à 2 m. Sources : `recherche/tactique/04-proteger-l-axe.md` (« 0,65 à 0,75 s pour tout défenseur qui réagit à la frappe »), fiches 08 et 09 (le défenseur qui recule devant le porteur le suit, il ne réagit pas à une frappe). La lettre du texte reste jouable dans les tests (`CourseLibreAvecReactionDePasse`).

### Sur un lot (graines 1 à 20, mesure du 2026-12-21 ; des constats, jamais des cibles)

`./simu lot --matchs 20 --differencie --avec-tir-et-gardien --avec-valeur-du-jeu` ; le rapport s'écrit dans `sorties/lots/lot-agents-differencie-tir-et-gardien-valeur-du-jeu-graines-1-a-20/` et sa section 3 porte le bloc `Choix du porteur (valeur du jeu, R140 à R148 ...)` : options évaluées et choisies, temporisations « par attente », tirs hors de la surface, composante au tir, coût.

| Mesure (par match, équipe forte A / faible B) | Tout éteint | Chantier 2 | Chantiers 2 et 3 | Chantiers 1, 2 et 3 |
|---|---|---|---|---|
| Buts | 88,5 / 5,5 | 46,0 / 5,1 | 111,5 / 6,5 | 105,4 / 6,0 |
| Tirs | 179,9 / 22,3 | 137,5 / 19,7 | 148,2 / 17,1 | 143,4 / 14,9 |
| Passes | 765,3 / 451,2 | 882,9 / 386,0 | 691,9 / 570,1 | 763,8 / 541,7 |
| Possession de A | 40,1 % | 51,0 % | 34,6 % | 36,2 % |
| Passes vers l'avant / latérales / vers l'arrière | 59,0 / 29,7 / 11,4 % | 61,9 / 16,7 / 21,4 % | 51,1 / 44,2 / 4,8 % | 52,7 / 42,4 / 4,9 % |
| Changements d'aile | 63,4 | 79,7 | 40,0 | 47,0 |
| Dribbles (duels « dribble », les 20 matchs) | 353 | 120 | 615 | 798 |
| Centres choisis (les 20 matchs) | 6 sur 514 évalués | 4 sur 454 | 0 sur 1315 | 0 sur 1116 |
| Tirs hors de la surface | 3,2 % | 65,7 % | 6,3 % | 7,1 % |
| Tirs de repli (R113) | 20,2 % | 4,5 % | 0 | 0 |
| Conduites le long de l'aile choisies | (n'existe pas) | (n'existe pas) | 34,7 | 31,4 |
| Temporisations « par attente » | 0 | 0 | 263,4 | 285,2 |
| Durée du lot (4 cœurs) | 22 s | 22 s | 38 s | 38 s |

Ce que ça dit : avec la valeur du jeu, le porteur ne tire plus de loin, il **avance jusqu'à 6 à 12 m du but** (2478 des 3306 tirs, contre 146 sur 3143 avec le chantier 2 seul) et il y marque 78 fois sur 100 : **111 buts par match, c'est plus absurde qu'avant**. La règle fait ce qu'elle dit (elle cherche le lieu où la chance de tir est la plus haute) ; ce qu'elle révèle est en amont : personne n'arrête un porteur qui avance, et le gardien n'arrête que 7,8 % des tirs cadrés. Les passes vers l'arrière et les changements d'aile baissent au lieu de monter. Signalé à `design-equilibrage` et à `qualite-realisme` ; rien n'a été réglé.

**Le coût** : chaque décision du porteur évalue environ 40 lieux (165 500 par match), dont 131 000 demandent une chance de tir. Réductions exactes appliquées (elles ne changent aucune empreinte) : la chance de tir d'un lieu n'est cherchée qu'à portée de tir (sur les 3 points visés de `menace.points_de_tir`), après la carte de fond et la course, et le contre n'est cherché que si le point peut encore dépasser ce qui est déjà acquis ; la valeur de la perte au porteur est calculée une fois par décision ; une projection de la défense par lieu ; les lectures de R104 sans candidat sautent l'évaluation (964 par match sur 4249). Lot de 20 matchs : 22 s éteint (23,6 s avant ce chantier), 38 s allumé.

**Les tests** : `tests/Match.Agents.Decision/TestsDeLaValeurDuJeuChantier3.cs` (23 tests : les empreintes d'avant, l'empreinte allumée, chaque règle sur sa scène, chaque interrupteur seul ne change que ce qu'il nomme, les refus, les 12 constantes à l'échelle, la chance de tir d'un lieu exacte, aucun tir de repli sur 20 graines, les commandes). Non testé : « t plus grand ne fait jamais monter Q », le miroir des deux équipes, et R145 sur trois orientations (une seule, de face).

## La défense collective (chantier 4 de l'audit : R149 à R157, 2026-12-21 : codé, éteint par défaut)

Spécification : `specs/moteur-de-match/07-chantier-4-defense-collective.md` ; le programme `python3 specs/moteur-de-match/calculs/defense_collective.py` (lancé depuis la racine du dépôt) fait foi pour les scènes (on doit lire `RÉSULTAT : aucun écart`). Ce chantier change la façon dont l'équipe SANS ballon se place devant un porteur qui avance. Neuf règles, **un interrupteur chacune, toutes éteintes dans le jeu** :

| Règle (nom dans `regles_allumees`) | Ce qu'elle fait |
|---|---|
| R149 (`menace_sans_ballon`) | En zone de danger, chaque attaquant sans ballon dangereux est lu là où il va (le point qu'il vise) et pris par UN seul défenseur (à la place du choix des preneurs du 14) |
| R150 (`bloc_qui_glisse`) | Le bloc se place sur le ballon d'une demi-seconde plus tard (B\* = B + vitesse du porteur × 0,5 s) |
| R151 (`ligne_qui_recule`) | Devant un porteur libre (personne à 4 m), la ligne vise min(u_M ; max(u du porteur − 8 ; 16,5)) ; porteur pressé (proposition P4, appliquée, à valider) : min(u_M ; max(u du porteur ; 16,5)) |
| R152 (`engagement_couvert`) | En zone, le défenseur désigné qui est couvert, ou le dernier, vise un point à `tacle.distance` (1,5 m) du porteur, motif `engagement`, et tacle |
| R153 (`couvreur_premier_arrive`) | En zone, le couvreur est celui qui arrive le premier au point de couverture (et non plus celui dont la place visée en est la plus proche) |
| R154 (`resserrement_en_zone`) | En zone, les membres de la ligne sans rôle se resserrent derrière celui qui sort ou couvre, motif `resserrement` |
| R155 (`corps_qui_bloque`) | Côté Physique : un porteur qui conduit s'arrête à `corps.rayon` (0,5 m) d'un adversaire sur son chemin, vitesse nulle ; la ligne `conduite` du journal porte `bloquee_par` ; il redécide au pas suivant |
| R156 (`defense_projetee`) | La défense que le porteur imagine (chantier 3) compte aussi le presseur que la défense désignerait vraiment (R126), son couvreur, et la ligne qui recule. Sans effet sans R141 |
| R157 (`gardien_entre_ses_poteaux`) | La cible du gardien sur la bissectrice reste entre ses poteaux (\|v\| ≤ 3,66 m). Sans effet sans R136 |

2 réglages nouveaux dans `donnees/reglages/agents.json` (262 valeurs alors, 268 depuis le lot de corrections du diagnostic, 270 depuis le lot « valeur de la possession », 271 depuis le lot 12, 272 depuis le lot 14b, 280 depuis le lot 15) : `ligne.ecart_recul` (8 m) et `corps.rayon` (0,5 m), valeurs de la spécification, toutes deux sans source, **aucune ajustée pour obtenir un chiffre**.

**Éteint dans le jeu** : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; `--avec-fermeture-des-lignes` `abde.a9d4.c182`, `--avec-pressing-sur-la-passe` `bed3.477c.ffda`, `--avec-tir-et-gardien` `27e9.128b.bd9c`, `--avec-tir-et-gardien --avec-valeur-du-jeu` `3118.66ba.35cd`, chantiers 1, 2 et 3 ensemble `04fc.677c.b452`.

**Pour l'allumer** : dans une situation, la clé `regles_allumees` accepte les neuf noms du tableau ; dans `./simu match`, `./simu rejouer` et `./simu lot --differencie`, l'option `--avec-defense-collective` allume les neuf **et, avec elles, les lots 1 et 2 (R116 à R125)**, **toujours avec `--avec-pressing-sur-la-passe`** (seule, elle est refusée avec un message qui donne la commande à écrire) ; dans les tests, `MoteurAgents.AvecDefenseCollective`.

```
Commande à copier : ./simu match --graine 42 --avec-pressing-sur-la-passe --avec-defense-collective
Ce que tu dois voir : Match joué : 44274 pas simulés, 5612 événements.
                      Empreinte : dcde.a4f4.df7e
                      Défense collective (R149 à R157, avec les lots 1 et 2, R116 à R125) allumée par l'option --avec-defense-collective : éteinte dans le jeu, l'empreinte n'est pas celle du jeu.
                      plus bas, le bloc « Défense collective (R149 à R157 ; compteurs hors journal, des signaux, jamais des cibles) : règles du chantier allumées. », six lignes (a), (b), (c), (d), (e), (g), puis « Règles allumées : R149, R150, R151, R152, R153, R154, R155, R156, R157. »
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Autres empreintes allumées : graine 18, mêmes options, `cef2.1f65.ddb1` ; graine 42 avec les chantiers 1, 2, 3 et 4 (`--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective`), `c76d.2df9.9e10`. `./simu rejouer --graine 42 --avec-pressing-sur-la-passe --avec-defense-collective` répond `Identique au journal enregistré : OUI`.

**Le bloc de compteurs** (écrit aussi chantier éteint : ce sont alors les mêmes mesures sur le jeu d'avant) : (a) les tirs de 12 m ou moins : mètres parcourus balle au pied par le tireur dans les 3 s d'avant, défenseur à 2 m, tacle tenté, conduites arrêtées, défenseurs dans le triangle tireur-poteaux ; (b) la ligne : où elle est quand le porteur entre dans la zone, part des pas où le porteur est libre, pas où R151 baisse la ligne ; (c) la zone : menaces vues, prises, sans preneur, changements de preneur ; (d) les engagements et les tacles gagnés, en zone et hors zone ; (e) les corps qui bloquent et ce que le porteur arrêté décide ensuite ; (g) le gardien : cible hors de ses poteaux. La stabilité (f) se lit dans les lignes « Allers-retours », « Changements de désigné » et « Cadreurs dépassés » déjà là ; le coût (h), dans la durée du lot.

### Les situations S95 à S102 (30 fichiers ; graine 1)

Écrites par `python3 specs/moteur-de-match/calculs/ecrire_situations_s95_s102.py`, lancé depuis la racine du dépôt (on doit lire, en dernière ligne, `30 situations écrites`). Repère : (u ; v), u = distance à la ligne de but de l'équipe qui défend.

```
Commande à copier : ./simu situation s99 --graine 1 --sans-ouvrir
Ce que tu dois voir : Situation jouée : 40 pas simulés, 7 événements.
                      Empreinte : e8c2.5bac.d953
Si tu vois autre chose : copie le message et donne-le au CEO.
```

| Situation | Empreinte | Ce qu'on voit |
|---|---|---|
| `s95` | `bcdc.7108.42df` | R151. B9 conduit vers le but à 5 m/s, personne ne le presse : la ligne A2 à A5 recule devant lui (8 m d'avance, jamais sous 16,5 m) et reste entre lui et le but jusqu'à l'entrée dans la zone (pas 31) |
| `s95-presse` | `c24a.7c8a.e82c` | A7 suit B9 à 2 m, de dos : B9 n'est jamais libre ; la ligne descend à sa hauteur (proposition P4). Le programme, lui, garde la lettre du texte (la ligne tient à 30 et B9 la traverse au pas 22) et le signale « À LIRE » |
| `s95-sans-regle` | `e2ef.a69d.e580` | R151 éteinte : la ligne reste en u = 30 ; B9 la traverse au pas 22 |
| `s96` | `d460.26a4.6687` | R152. A4 désigné, couvert par A3 : il vise (18,5 ; 0), motif `engagement`, et tacle |
| `s96-dernier` | `c1fd.4561.9c03` | A4 est le dernier défenseur : il engage aussi |
| `s96-seul` | `ac07.9318.ef9a` | Ni couvert ni dernier : A4 reste à 2 m et retarde |
| `s96-il-conduit` | `5aa5.836a.6a9a` | B9 avance à 1 m/s : avec R152, A4 tacle ; sans elle, il l'escorte à 1,9 m sans pouvoir tacler |
| `s96-il-conduit-vite` | `69b5.af57.b8f0` | À 3 m/s : A4 tacle avec ou sans R152 (point P6 de la relecture) |
| `s96-sans-regle` | `a51f.a540.3099` | A4 reste en (18 ; 0), motif `cadrage` : aucun tacle en 30 pas |
| `s97` | `b33c.3c72.a829` | R153 et R154. A4 battu : A3 sort ; A2, le premier arrivé, couvre en (16 ; 0) ; A5 ferme ; A6 se resserre à v = −10, motif `resserrement` |
| `s97-il-repart` | `9c04.0f2b.3c07` | B9 repart vers le but : le point de couverture suit le ballon (2 changements de couvreur en 30 pas ; 1 sans les règles) |
| `s97-sans-regle` | `81d1.2c8d.d38d` | C'est A5 qui couvre alors qu'il est à 10,4 m ; A6 reste à v = −17,88 |
| `s98` | `aa66.1070.1cc2` | R149. B10 court dans la surface : A4 le prend dès le pas 2 (motif `marquage`) ; A5 prend B11 |
| `s98-sans-regle` | `2006.b582.bc84` | A4 ne prend B10 qu'au pas 13 : B10 entre libre pendant 0,8 s |
| `s99` | `e8c2.5bac.d953` | R155. B9, lancé à 5,6 m/s, s'arrête au pas 4 en (27,40 ; 0), à 0,5 m de A6, vitesse nulle ; la ligne `conduite` porte `bloquee_par` = 6 ; il décide au pas 5 |
| `s99-de-cote` | `ae5f.d4d1.1b49` | A6 à 1,5 m du chemin : B9 n'est pas arrêté |
| `s99-elimine` | `9d1e.ea07.eaca` | A6 éliminé : il ne bloque pas |
| `s99-sans-regle` | `c33b.19d1.e90a` | B9 passe au travers de A6, à 0,30 m, sans s'arrêter |
| `s100` | `411b.2223.4be2` | R156, dans les notes du porteur (pas 2, conduite vers le but) : `presseur 4, couvreur 3`, Q 0,04366 |
| `s100-passe` | `bc0d.dea8.5214` | Pour la passe vers A9, le presseur des notes est B7, celui que la défense désigne vraiment pendant le vol (R126) ; R156 éteinte, les notes disent B8 |
| `s100-sans-regle` | `411b.2223.4be2` | R156 éteinte : aucun couvreur dans les notes ; même Q, même match (le couvreur ne change pas la valeur ici : signal 6) |
| `s101` | `f521.3d46.d23d` | R157. Ballon en (15 ; 15) : la cible du gardien est (1,44 ; 1,83) (sans R157 : (2 ; 2,38)) |
| `s101-axe` | `ad6f.6cdf.8c0b` | Ballon dans l'axe : (2 ; 0), comme sans R157 |
| `s101-ligne` | `72cb.266e.4432` | Ballon en (5 ; 20) : cible (0,50 ; 2,57), entre les poteaux |
| `s101-loin` | `f636.e58a.52d7` | Ballon en (30 ; 30), avec R137 : cible (4,76 ; 3,66), v borné au poteau |
| `s101-sans-regle` | `5d5e.452c.9474` | Ballon en (5 ; 20) : cible (2 ; 8,38), à 4,7 m hors du poteau : le défaut que R157 corrige |
| `s102` | `1fa8.facd.0907` | R150. B8 conduit en travers : au pas 31 le bloc de A est décalé du côté où va le ballon (v moyen des places 1,25 m) |
| `s102-retour` | `103d.1432.c33d` | Le trajet inverse donne le décalage opposé |
| `s102-sans-regle` | `e90f.6b26.f1e6` | Le bloc est centré sur le ballon |
| `s84-entre-poteaux` | `3c76.3716.e32a` | S84 rejouée avec R157 : la cible du gardien ne dépasse jamais 3,66 m en largeur |

```
Commande à copier : ./simu situation s100 --graine 1 --notes-du-porteur --sans-ouvrir
Ce que tu dois voir : Pas 2 : A10 décide (cas « jeu », phase attaque_placee, pression 0,261, possession 2 pas). Choix : conduite_droite.
                      une ligne « conduite_but » avec : Q 0,04366 (fond, course libre 0 m, presseur 4, couvreur 3)  t 0,893 s
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Scènes adaptées par le développeur (jamais une valeur) : dans `s99`, B9 part lancé (5,6 m/s depuis (29,4 ; 0)) : l'arrêt tombe au pas 4 au lieu du pas 11 du programme (départ arrêté), au même endroit ; dans `s96-il-conduit`, l'écart d'escorte se lit comme le programme le calcule (position de A4 au pas, de B9 au pas d'avant) : 1,90 m ; `s100-passe` a été composée pour que R126 désigne vraiment quelqu'un (B7, le plus haut, contre B8, le premier arrivé). Les notes du porteur portent, R156 allumée, deux champs de plus : `couvreur` et `recul_ligne` (« ligne reculée de X m ») ; le second est le seul moyen de voir le point 3 de R156, que la valeur Q ne montre dans aucune scène essayée.

### Sur un lot (graines 1 à 20, mesure du 2026-12-21 ; des constats, jamais des cibles)

`./simu lot --matchs 20 --differencie --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective` ; le rapport s'écrit dans `sorties/lots/lot-agents-differencie-pressing-sur-la-passe-tir-et-gardien-valeur-du-jeu-defense-collective-graines-1-a-20/` et sa section 8 porte le bloc `Défense collective`. **Depuis D1 (2026-12-21, les réflexes des deux gardiens écrits dans leurs fichiers : 40 et 80), cette commande ne redonne plus les nombres du tableau, mesurés avant** : E2 d'aujourd'hui est dans la section « Le lot de corrections du diagnostic » (116,8 buts par match pour A, contre 110,3 ici). E0 : chantiers 1, 2 et 3 ; E1 : E0 avec les lots 1 et 2 (`--avec-fermeture-des-lignes --avec-sortir-ou-tenir`) ; E2 : E0 avec `--avec-defense-collective`.

| Mesure (par match, équipe forte A / faible B) | E0 : chantiers 1, 2, 3 | E1 : E0 + lots 1 et 2 | E2 : E0 + chantier 4 |
|---|---|---|---|
| Buts | 105,4 / 6,0 | 86,7 / 11,1 | 110,3 / 4,3 |
| Tirs | 143,4 / 14,9 | 114,8 / 28,8 | 136,4 / 13,0 |
| Tirs par distance (moins de 6 m ; 6 à 12 ; 12 à 18 ; 18 à 25 ; 25 m et plus ; les 20 matchs) | 233 ; 2291 ; 453 ; 85 ; 102 | 209 ; 2080 ; 409 ; 105 ; 69 | 157 ; 2381 ; 369 ; 67 ; 13 |
| Tirs cadrés ; arrêtés (des cadrés) | 76,8 % ; 8,9 % | 75,7 % ; 10,3 % | 82,2 % ; 6,8 % |
| Passes | 763,8 / 541,7 | 632,6 / 561,3 | 625,6 / 603,0 |
| Passes vers l'avant / latérales / vers l'arrière | 52,7 / 42,4 / 4,9 % | 49,7 / 43,1 / 7,2 % | 51,1 / 42,7 / 6,2 % |
| Changements d'aile | 47,0 | 38,6 | 34,8 |
| Possession de A | 36,2 % | 35,8 % | 33,2 % |
| Dribbles (duels « dribble », les 20 matchs) | 798 | 472 | 563 |
| Cadreurs dépassés (des pas en cadrage) | 24,8 % | 44,2 % | 31,1 % |
| Allers-retours de désignation | 31,2 ± 2,7 | 48,3 | 63,6 ± 4,2 |
| Changements de désigné (même porteur) | 343,6 | 496,2 | 712,9 |
| (a) Au moins un défenseur dans le triangle, tirs de 12 m ou moins | 83,8 % (1,39 par tir) | 77,8 % (1,28) | 90,9 % (1,47) |
| (a) Mètres balle au pied du tireur dans les 3 s d'avant | 9,62 m | 10,43 m | 12,84 m |
| (a) Un défenseur à 2 m du tireur ; un tacle tenté sur lui dans les 3 s | 16,8 % ; 0,8 % | 16,4 % ; 1,4 % | 11,6 % ; 0,3 % |
| (b) Écart porteur-ligne à l'entrée dans la zone ; porteur déjà passé toute la ligne | 3,34 m ; 16,8 % | 1,73 m ; 33,4 % | 5,53 m ; 11,7 % |
| (b) Porteurs qui passent toute la ligne balle au pied hors zone | 69,3 | 168,3 | 132,2 |
| (c) Menaces vues / prises / sans preneur, par équipe-pas en zone | 1,64 / 1,43 / 0,21 | 1,55 / 1,31 / 0,24 | 2,42 / 2,05 / 0,38 |
| (d) Pas en motif `engagement` ; tacles en zone (gagnés) | 0 ; 14,8 (59,0 %) | 0 ; 22,6 (58,8 %) | 1169,8 ; 10,6 (62,1 %) |
| (e) Conduites arrêtées par un corps (R155) | 0 | 0 | 13,7 |
| (g) Cible du gardien hors de ses poteaux, au tir | 1,1 % (35 sur 3164) | 1,3 % (38 sur 2872) | 0,0 % (1 sur 2987) |
| Durée du lot (4 cœurs) | 38 s | 38 s | 47 s |

### Ce que disent les écarts (des signaux pour `design-equilibrage` et `design-tactique` ; rien n'a été réglé)

1. **Le critère de l'audit n'est pas tenu.** Les défenseurs dans le triangle au tir montent (83,8 % → 90,9 %), mais les allers-retours de désignation doublent (31,2 → 63,6 par match) et les changements de désigné aussi (343,6 → 712,9). Les lots 1 et 2 seuls en donnent déjà une part (E1 : 48,3 et 496,2). Sur `s97-il-repart`, le programme lui-même compte 2 changements de couvreur avec R153 et R154, contre 1 sans.
2. **La chaîne de la section 0 n'est pas confirmée.** La ligne recule bien (écart à l'entrée dans la zone 3,34 → 5,53 m ; porteur déjà derrière la ligne 16,8 % → 11,7 %), mais le porteur conduit plus loin avant de tirer (9,62 → 12,84 m), il a moins souvent un défenseur à 2 m (16,8 % → 11,6 %), il tire toujours de 6 à 12 m (2381 tirs sur 2987) et y marque plus (77,6 % → 83,8 %) : 110 buts par match. Reculer sans que quelqu'un sorte laisse le porteur avancer.
3. **On engage, mais on tacle moins.** 1170 pas par match en motif `engagement`, et les tacles en zone baissent (14,8 → 10,6 par match) ; les tacles tentés sur les tireurs aussi (0,8 % → 0,3 %).
4. **Le coût** : le lot passe de 38 s à 47 s (+ 24 %) ; la relecture annonçait une durée « quasi inchangée ».
5. **Un compteur ne bouge jamais** : « pas où le désigné n'a pas de couvreur » vaut 0 dans les trois lots (en zone, R101 trouve toujours un couvreur) : il ne mesure rien tel qu'il est défini.
6. **R156 ne change la valeur d'aucun lieu dans les scènes** : `s100` et `s100-sans-regle` ont la même empreinte et le même Q (0,0437, comme le dit le programme) ; seules les notes diffèrent.

**Les tests** : `tests/Match.Agents/TestsDeLaDefenseCollectiveChantier4.cs` (les empreintes d'avant, chaque règle sur sa scène aux nombres du programme, chaque interrupteur, les deux réglages, le refus sans `--avec-pressing-sur-la-passe`, la symétrie de R156 avec R126, le miroir des deux équipes sur dix scènes). Retouches du CTO faites dans la même passe, sans changer une empreinte : une seule fonction de point de marquage, une seule durée de course aux capacités maximales, `CouvrirAuPoint` écrit toujours le motif `couverture`.

## Le lot de corrections du diagnostic (R158 à R163 et D1, 2026-12-21 : codé, éteint par défaut)

Spécification : `specs/moteur-de-match/08-lot-de-corrections-du-diagnostic.md` ; le diagnostic qui l'a demandé : `memoire/seances/2026-12-21-diagnostic-fin-moteur/qualite-realisme.md`. Six règles, **un interrupteur chacune, toutes éteintes dans le jeu**, et une donnée (D1).

**R161 est à part depuis le 2026-12-21.** Elle a été codée à la lettre de la spécification, puis mesurée : elle ne tient pas son critère (« les allers-retours et les désignations par match ne montent pas »). Sur le lot de 20 graines, les allers-retours de désignation passent de 72,4 à 1043,5 par match. La cause est nommée par le compteur (a) : 1086,1 fois par match, un défenseur désigné qui est dépassé est remplacé par un autre défenseur lui-même dépassé (la règle dit « dépassé : il est remplacé par le choix de R115, lui exclu » ; quand tous les candidats sont derrière le porteur, ce choix est un autre dépassé, relevé à son tour au pas suivant). **La règle est à récrire** ; rien n'a été réglé pour faire baisser ce nombre. En attendant, son code est gardé tel quel, l'option `--avec-corrections-du-diagnostic` **ne l'allume plus**, et elle a sa propre option, `--avec-sortie-gardee`, pour la remesurer.

| Règle (nom dans `regles_allumees`) | Ce qu'elle fait |
|---|---|
| R158 (`portee_du_gardien_estimee`) | Le tireur voit où est le gardien et sa taille, pas ses réflexes : pour choisir sa visée et juger sa chance, il estime l'arrêt entre le gardien le plus lent et le plus vif (une part d'arrêt entre 0 et 1, et non plus oui ou non). La Physique, elle, joue toujours le vrai gardien. Sans effet sans R133 et R135 |
| R159 (`frappe_qui_monte`) | Côté Physique : plus une frappe est forte, plus elle monte ; l'angle de départ gagne `tir.montee_ref` (0,91° à 18 m/s) × (v ÷ `tir.vitesse_ref`) puissance `tir.exposant_v` (à 23 m/s : 1,508°, soit 0,30 m de haut sur la ligne à 11,4 m). Le tireur le sait (sa chance estimée en tient compte). Sans effet sans R131 |
| R160 (`fermeture_du_porteur_libre`) | Un porteur libre (personne à 4 m) arrivé à 24,5 m de la ligne de but ou moins, sans défenseur désigné : le premier défenseur non dépassé qui peut se mettre entre lui et le but sort, même hors du rayon de sortie (« rang 3 », option `cadrage`). Et, porteur pressé à 24,5 m ou moins, la ligne tient le bord de la surface (16,5 m) au lieu de rester à sa hauteur |
| R161 (`sortie_gardee`) **hors du groupe, option `--avec-sortie-gardee`** | Celui qui est sorti garde la sortie, sauf s'il ne peut plus être désigné, s'il est dépassé, si R123 le rappelle (trop loin de sa ligne, mesurée depuis la ligne tenue et non depuis la ligne qui recule), ou si un autre arrive `designation.marge_relais` (5) pas plus tôt. **Critère non tenu : telle qu'elle est écrite, elle fait monter les allers-retours au lieu de les baisser (1086 remplacements d'un dépassé par un autre dépassé par match). À récrire** |
| R162 (`gardien_qui_anticipe`) | Côté Physique : avant la frappe, le gardien lit le côté (bon avec une chance entre `gardien.lecture_lente` 0,66 et `gardien.lecture_vive` 0,76, selon son attribut `anticipation`) et part `gardien.depart_anticipe` (0,22 s) plus tôt ; s'il s'est trompé, il doit s'arrêter et repartir. **Un tirage de plus par tir** (flux `physique`). La ligne `tir` gagne `lecture` (`bon`, `mauvais`). Sans effet sans R135 |
| R163 (`gardien_ferme_l_angle`) | Ballon à portée de tir, le gardien s'avance sur la bissectrice jusqu'où son plongeon couvre l'angle du but, au plus `gardien.avancee_max_tir` (5,5 m, le bord de sa surface de but). Sans effet sans R157 (elle-même sans effet sans R136) |
| D1 (données) | Dans le lot différencié, les deux gardiens ont maintenant leur attribut `reflexes` écrit dans leur fichier : 40 pour `equipe-forte`, 80 pour `equipe-faible` (avant, 50 par défaut des deux côtés) |

6 réglages nouveaux dans `donnees/reglages/agents.json` (268 valeurs alors, 270 depuis le lot « valeur de la possession », 271 depuis le lot 12, 272 depuis le lot 14b, 280 depuis le lot 15) : `tir.montee_ref` (0,91°), `gardien.depart_anticipe` (0,22 s), `gardien.lecture_lente` (0,66), `gardien.lecture_vive` (0,76), `gardien.avancee_max_tir` (5,5 m), `designation.marge_relais` (5 pas), valeurs de la spécification, **aucune ajustée pour obtenir un chiffre**.

**Éteint dans le jeu** : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; `--avec-fermeture-des-lignes` `abde.a9d4.c182` ; les chantiers 1, 2, 3 et 4 ensemble `c76d.2df9.9e10`.

**Pour l'allumer** : dans une situation, la clé `regles_allumees` accepte les six noms du tableau ; dans `./simu match`, `./simu rejouer` et `./simu lot --differencie`, l'option `--avec-corrections-du-diagnostic` allume R158, R159, R160, R162 et R163 (**pas R161**), **toujours avec les quatre options des chantiers 1 à 4** (sinon elle est refusée, et le message donne la commande entière à écrire) ; l'option `--avec-sortie-gardee` allume R161 en plus, **toujours avec `--avec-corrections-du-diagnostic`** (sinon elle est refusée ; le message dit pourquoi elle est à part et donne la commande entière) ; dans les tests, `MoteurAgents.AvecCorrectionsDuDiagnostic` (les cinq) et `MoteurAgents.AvecSortieGardee` (R161).

```
Commande à copier : ./simu match --graine 42 --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic
Ce que tu dois voir : Match joué : 40330 pas simulés, 5024 événements.
                      Empreinte : fa94.50ba.c2cc
                      Corrections du diagnostic (R158, R159, R160, R162, R163 ; R161 à part, option --avec-sortie-gardee) allumées par l'option --avec-corrections-du-diagnostic : éteintes dans le jeu, l'empreinte n'est pas celle du jeu.
                      tout en bas, le bloc « Corrections du diagnostic (R158 à R163 ; compteurs hors journal, des signaux, jamais des cibles) : règles du lot allumées. », quatre lignes (a), (b), (c), (d) (deux d'entre elles ont une ligne de suite ; la ligne (a) dit « R161 éteinte »), puis « Règles allumées : R158, R159, R160, R162, R163. »
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Graine 18, mêmes options : `ee05.beba.be6b`. `./simu rejouer --graine 42 --sans-ouvrir` suivi des cinq mêmes options répond `Identique au journal enregistré : OUI`. Le refus, à essayer : `./simu match --graine 42 --avec-pressing-sur-la-passe --avec-corrections-du-diagnostic` répond `ERREUR : L'option --avec-corrections-du-diagnostic exige aussi les options des chantiers 1 à 4 […]`, puis `Il manque : --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective.` et la commande entière à écrire.

**Avec R161 en plus** (pour la remesurer ; ce n'est plus le lot de corrections) :

```
Commande à copier : ./simu match --graine 42 --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-sortie-gardee
Ce que tu dois voir : Match joué : 40150 pas simulés, 4675 événements.
                      Empreinte : cc10.4fb1.f799
                      Sortie gardée (R161) allumée par l'option --avec-sortie-gardee : éteinte dans le jeu et hors du lot de corrections, critère de la spécification non tenu […] ; règle à récrire. L'empreinte n'est pas celle du lot de corrections.
                      tout en bas : « Règles allumées : R158, R159, R160, R161, R162, R163. », et la ligne (a) dit « R161 allumée »
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Graine 18, mêmes options : `ded6.0d44.5b97`. Ce sont les empreintes que donnait `--avec-corrections-du-diagnostic` seule avant que R161 sorte du groupe : le code de R161 n'a pas changé. Le refus, à essayer : `./simu match --graine 42 --avec-sortie-gardee` répond `ERREUR : L'option --avec-sortie-gardee exige aussi --avec-corrections-du-diagnostic : R161 (le sortant garde la sortie) a été sortie de ce lot, critère de la spécification non tenu […] ; règle à récrire. Elle ne se mesure qu'avec lui.`, puis la commande entière à écrire.

**Le bloc de compteurs** (écrit aussi lot éteint : il dit alors `lot éteint (par défaut), mêmes mesures.`) : (a) chaque changement du défenseur désigné sur un même porteur, avec **sa cause** (il ne pouvait plus l'être ; dépassé ; rappelé par R123 ; un autre nettement mieux placé ; et, R161 éteinte : rang perdu, cas (e), devancé de peu), les changements entre deux voisins de la ligne, ceux d'un dépassé vers un autre dépassé ; (b) le porteur libre près de la surface : pas où la condition de R160 est vraie, désignations de rang 3, où le porteur cesse d'être libre, distance du défenseur le plus proche au moment du tir ; (c) le tir : non cadrés passés au-dessus, chance estimée par le tireur contre chance exacte ; (d) le gardien : lectures bonnes et mauvaises, arrêts dans chaque cas.

### Les situations S103 à S109 (34 fichiers ; graine 1)

Écrites par `python3 specs/moteur-de-match/calculs/ecrire_situations_s103_s109.py`, lancé depuis la racine du dépôt (on doit lire, en dernière ligne, `34 situations écrites`). Le programme `corrections_du_diagnostic.py` que la spécification annonce (« fait foi pour les scènes ») **n'existe pas** : les nombres ci-dessous sont ceux de la spécification, retrouvés par le moteur.

```
Commande à copier : ./simu situation s107-bon --graine 1 --sans-ouvrir
Ce que tu dois voir : Situation jouée : 30 pas simulés, 7 événements.
                      Empreinte : 2520.0164.f7cb
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Pour voir la scène bouger : la même commande sans `--sans-ouvrir`. Pour lire un nombre du tableau : ouvre `sorties/situations/<nom>-1.journal.jsonl` et cherche la ligne `"genre":"tir"` (S103, S104, S107, S109) ; pour S105, S106 et S108, regarde la page : le défenseur qui sort porte le motif `cadrage` ou `engagement`.

| Commande (`./simu situation … --graine 1`) | Empreinte | Ce qu'on doit voir |
|---|---|---|
| `s103`, `s103-reflexes-20`, `s103-reflexes-80` | `5b62.7437.d7b6` les trois | R158. Le gardien a 50, 20 puis 80 de réflexes ; le tireur ne le sait pas : la ligne `tir` porte le même `p_estime` (0,369) et le même `vise_but` dans les trois (sans la règle, `s83-reflexes-20` et `-80` donnent 0,458 et 0,287) |
| `s104` puis `s104-sans-regle` | `fb3a.d5f4.db92` puis `228d.ae27.3bb6` | R159. Frappe à 23 m/s visée au sol : `franchit` [−3,16 ; 0,30] avec la règle, [−3,16 ; 0,00] sans |
| `s104-vitesse-18` puis `-sans-regle` | `7bd9.b25b.2c56` puis `83bd.d944.ea44` | À 18 m/s : 0,18 m puis 0,00 m |
| `s104-z2` puis `-sans-regle` | `0c7b.7e30.a071` puis `f64f.bf88.d8ab` | Avec un écart de hauteur d'un écart-type : 0,59 m puis 0,28 m |
| `s104-haut` puis `-sans-regle` | `48ca.f516.5872` puis `e92f.bf4e.bd3a` | Visée en haut (1,94 m) : 2,55 m, `issue` `non_cadre` (au-dessus de la barre) ; sans la règle 2,23 m, `cadre` |
| `s105` puis `s105-sans-regle` | `b21c.0c9a.2300` puis `635b.0cd2.571e` | R160. `effort_pressing` au cran 1 : B9 conduit seul vers le but. Avec la règle, A3 sort au pas 32 (B9 à 24,5 m ; sur la page, A3 porte le motif `cadrage`) ; sans, personne ne sort avant le pas 46 |
| `s105-cran-5` | `d342.8215.0768` | Cran 5 : un défenseur sort par le rang 1 avant le pas 32, aucune désignation de rang 3 |
| `s105-aile` puis `-sans-regle` | `9a35.60a7.689a` puis `350d.e679.b084` | R160, point 4. B9, pressé, descend l'aile : avec la règle, la ligne A2 à A5 descend tenir 16,5 m dès qu'il est à 24,5 m (au dernier pas, elle est à 16,5 m de sa ligne de but) ; sans, elle reste à sa hauteur (18,0 m) |
| `s106` puis `s106-sans-regle` | `45c7.1206.1baf` puis `11af.dd59.b61f` | R161, **scène ajustée** (voir sous le tableau). B9 conduit en travers puis revient : deux changements A3 → A4 (pas 2) → A3 (pas 23 avec la règle, 25 sans), de cause « nettement mieux placé » dans les deux cas |
| `s106-il-file` puis `-sans-regle` | `b875.b84a.003f` les deux | Cas (iv) : B9 file vers A4 : un seul changement A3 → A4, aucun retour (avec comme sans la règle) |
| `s106-ligne` puis `-sans-regle` | `8bcb.8505.8480` puis `3256.d710.5056` | R161, point 1 : A3, membre de la ligne, garde la sortie ; sans la règle, il la perd au pas 11 (R151 a reculé la ligne, R123 le juge trop loin d'elle) et personne ne le remplace |
| `s107-bon`, `s107-mauvais`, `s107-sans-regle` | `2520.0164.f7cb`, `899b.c699.303f`, `f25e.ceb8.0686` | R162. Même tir au coin bas à 23 m/s. Bonne lecture : `"lecture":"bon"`, puis `"genre":"arret"`. Mauvaise : `"lecture":"mauvais"`, puis `"genre":"but"`. Sans la règle : pas de champ `lecture`, but |
| `s108`, `s108-11`, `s108-8`, `s108-4` | `712f.73ad.2ab5`, `d055.24fa.2e66`, `d63f.813e.b8c9`, `9513.755c.589d` | R163. Ballon dans l'axe à 16, 11, 8 puis 4 m du but : le gardien vise 5,5 m, 5,26 m, 3,83 m puis 2 m devant sa ligne (sans la règle : 2 m) |
| `s108-cote`, `s108-loin` | `0b4f.8959.a98e`, `1de5.ef04.1f11` | Ballon sur le côté (15 ; 15) : cible (3,93 ; 3,66), bornée au poteau. Ballon à 45 m : la règle ne change rien |
| `s108-il-avance` | `cc55.1bca.2d1d` | Le porteur avance de 16 m à 5 m : le gardien tient à 5,5 m, recule quand le porteur passe 11,5 m, puis ferme (`fermeture_gardien`) quand il est à 3 m |
| `s109` puis `s109-gardien-fort` | `33c5.5532.84f0` puis `5ed0.7d7c.8747` | D1. Même tir à 21 m/s : le gardien de `equipe-faible` (réflexes 80) l'arrête ; celui de `equipe-forte` (réflexes 40) le laisse entrer |

**Ce que les scènes n'ont pas confirmé** (tranché d'après le moteur réel ; aucune valeur changée pour obtenir un chiffre) :
- **S105** : en zone de danger, la protection de l'axe amène déjà les centraux devant le porteur. Avec la règle il cesse d'être libre à 19,0 m, sans elle à 18,5 m : la différence visible est la désignation au pas 32 au lieu du pas 46, pas la distance. Le point 4 (la ligne tient 16,5 m) ne se voit pas dans l'axe (la ligne y est déjà à 15,3 m) : d'où `s105-aile`.
- **S106** : la scène de la spécification ne montre aucun échange A3 ↔ A4, avec ou sans la règle (A3 y est éliminé par un duel). Elle a été ajustée (A3 et A4 hors de la ligne). Aucune scène construite ne montre un échange « pour un pas d'avance » que R161 supprimerait ; l'extrait du match de la graine 7 que la spécification prévoit dans ce cas n'a pas été construit.

### Sur un lot (graines 1 à 20, mesure du 2026-12-21 ; des constats, jamais des cibles)

`./simu lot --matchs 20 --differencie --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective` (E2, la référence, **avec les fichiers de D1** : elle ne donne plus les nombres de la section « La défense collective », mesurés avant D1), puis la même avec `--avec-corrections-du-diagnostic` (E3, **sans R161** ; le rapport s'écrit dans `sorties/lots/lot-agents-differencie-pressing-sur-la-passe-tir-et-gardien-valeur-du-jeu-defense-collective-corrections-du-diagnostic-graines-1-a-20/`), puis la même avec `--avec-corrections-du-diagnostic --avec-sortie-gardee` (E3 + R161 : l'ancienne E3, les six règles ; dossier `…-corrections-du-diagnostic-sortie-gardee-graines-1-a-20/` ; **cette commande finit par `DÉFAUT` et le code de sortie 1** : un des 20 matchs compte une anomalie technique, les deux autres lots n'en comptent aucune).

| Mesure (par match, équipe forte A / faible B) | E2 : chantiers 1 à 4, avec D1 | E3 : E2 + corrections (sans R161) | E3 + R161 (hors groupe) |
|---|---|---|---|
| Buts | 116,8 / 4,9 | 33,7 / 2,3 | 38,1 / 2,3 |
| Tirs | 139,2 / 13,9 | 121,5 / 14,0 | 122,5 / 14,0 |
| Tirs par distance (moins de 6 m ; 6 à 12 ; 12 à 18 ; 18 à 25 ; 25 m et plus ; les 20 matchs) | 245 ; 2434 ; 310 ; 54 ; 18 | 95 ; 457 ; 1697 ; 438 ; 22 | 130 ; 481 ; 1694 ; 398 ; 26 |
| Tirs cadrés | 85,0 % [83,7 ; 86,2] (2602 sur 3061) | 64,9 % [63,1 ; 66,7] (1758 sur 2709) | 67,4 % [65,6 ; 69,1] (1839 sur 2729) |
| Arrêts, sur les tirs cadrés | 6,6 % [5,7 ; 7,6] (171 sur 2602) | 59,6 % [57,3 ; 61,9] (1048 sur 1758) | 56,9 % [54,7 ; 59,2] (1047 sur 1839) |
| Tirs cadrés à mi-hauteur ; en haut (et part arrêtée) | 30 (50,0 %) ; 5 (80,0 %) | 269 (76,6 %) ; 38 (78,9 %) | 246 (75,6 %) ; 48 (87,5 %) |
| Non cadrés passés au-dessus de la barre | 0,4 % (1 sur 244) | 2,1 % (8 sur 377) | 2,4 % (9 sur 373) |
| Passes | 611,0 / 609,1 | 677,7 / 418,1 | 665,7 / 429,4 |
| Possession de A | 32,9 % | 43,7 % | 43,2 % |
| Dribbles choisis ; duels « dribble » gagnés par le dribbleur ; par le défenseur (les 20 matchs) | 30,9 ; 339 ; 255 | 37,0 ; 455 ; 256 | 35,4 ; 423 ; 245 |
| Cadreurs dépassés (des pas en cadrage) | 29,7 % [29,4 ; 29,9] (44635 sur 150386) | 24,5 % [24,3 ; 24,7] (34215 sur 139693) | 14,7 % [14,5 ; 14,9] (20549 sur 139647) |
| Allers-retours de désignation | 72,4 (écart-type 8,6) | 72,9 (écart-type 7,3) | **1043,5** (écart-type 132,2) |
| Changements de désigné (même porteur) | 735,2 | 558,4 | **1692,5** |
| (a) dont : il ne pouvait plus être désigné | 29,0 | 17,1 | 18,0 |
| (a) dont : dépassé | 365,5 | 197,8 | 1340,1 |
| (a) dont : rappelé par R123 | 0,3 | 4,1 | 54,3 |
| (a) dont : un autre nettement mieux placé | 120,7 | 127,6 | 279,7 |
| (a) dont : rang perdu ; cas (e) ; devancé de peu (R161 éteinte seulement) | 44,1 ; 33,6 ; 141,4 | 90,6 ; 26,6 ; 94,3 | sans objet |
| (a) Un dépassé remplacé par un autre dépassé | 123,6 | 68,8 | **1086,1** |
| (b) Désignations de rang 3 | 0 | 247,7 | 184,5 |
| (b) Où le porteur cesse d'être libre ; déjà dans la surface | 13,7 m ; 68,9 % | 16,9 m ; 43,9 % | 16,6 m ; 43,4 % |
| (b) Un défenseur de champ à 2 m ou moins du tireur à la frappe | 15,6 % [14,3 ; 16,9] (476 sur 3061) | 31,3 % [29,6 ; 33,1] (848 sur 2709) | 31,2 % [29,5 ; 33,0] (852 sur 2729) |
| (d) Lectures du gardien ; du bon côté ; arrêts après une bonne, après une mauvaise | sans objet | 1623 ; 75,2 % ; 72,7 % ; 15,2 % | 1671 ; 74,5 % ; 71,6 % ; 10,3 % |
| Anomalies techniques (attendu 0) | 0 | 0 | **1** |
| Durée du lot (4 cœurs) | 51 s | 45 s | 46 s |

### Ce que disent les écarts (des signaux pour `design-equilibrage` et `design-tactique` ; rien n'a été réglé)

1. **R161 manque son but : le critère de la spécification n'est pas tenu, elle est sortie du groupe.** Avec elle, les allers-retours passent de 72 à 1043 par match et les changements de désigné de 735 à 1692. La cause est nommée par le compteur : 1086 changements par match remplacent un défenseur dépassé par un autre défenseur lui-même dépassé. La règle dit « dépassé : il est remplacé par le choix de R115, lui exclu » ; quand tous les candidats sont derrière le porteur, ce choix est un autre dépassé, relevé à son tour au pas suivant, et ainsi de suite. Le code suit la lettre de la règle ; la correction est à écrire par `design-tactique` et `design-technique`. D'ici là, `--avec-corrections-du-diagnostic` ne l'allume plus (option à part : `--avec-sortie-gardee`). Le lot avec R161 compte aussi une anomalie technique sur 20 matchs (aucune sans elle) : à regarder au moment de la récrire.
2. **Sans R161, le critère est tenu** : allers-retours 72,9 par match contre 72,4 sur E2 (écart de 0,5, très en dessous de la dispersion entre matchs : ± 3,2 et ± 3,8), changements de désigné 558 contre 735.
3. **La cause supposée des échanges entre centraux n'est pas la bonne.** Le compteur (a), relevé sur E2 : R123 ne cause que 0,3 changement sur 735 par match ; la moitié (365,5) arrivent parce que le désigné est dépassé, 141,4 parce qu'un autre le devance de peu à une période.
4. **Les arrêts passent de 6,6 % à 59,6 % des tirs cadrés, les buts de l'équipe forte de 117 à 34 par match.** 34 buts reste absurde ; l'équipe forte tire encore 121 fois par match, mais de plus loin (1697 tirs de 12 à 18 m, contre 310).
5. **Le porteur est fermé plus tôt, et plus souvent accompagné au tir** (un défenseur à 2 m : 15,6 % → 31,3 %) ; le repère de la fiche 10 est 65 % de tirs sous pression.
6. **La frappe monte** : 307 tirs cadrés franchissent la ligne à mi-hauteur ou en haut (35 avant), 8 non cadrés passent au-dessus (1 avant).
7. **Ce que R161 changeait d'autre, et qui disparaît avec elle** : les cadreurs dépassés (14,7 % des pas en cadrage avec elle, 24,5 % sans, 29,7 % sur E2), parce qu'elle relevait tout de suite un désigné dépassé ; et la lecture de R123 sur la ligne tenue (son point 1) : sans elle, la ligne que lit R123 bascule 160,7 fois par match entre porteur libre et pressé (273,9 sur E2). À reprendre dans la règle récrite.
8. **Le coût** : aucun (51 s, 45 s et 46 s ; un match : 14 s).

**Les tests** : `tests/Match.Agents/TestsDesCorrectionsDuDiagnostic.cs` (les empreintes d'avant, chaque règle sur sa scène aux nombres de la spécification, chaque interrupteur, les six réglages, le calcul exact de R162 sur 196 points et deux lectures, le refus sans les chantiers 1 à 4, le miroir des deux équipes ; R161 hors du groupe : l'option du lot ne l'allume pas, `--avec-sortie-gardee` est refusée sans `--avec-corrections-du-diagnostic` avec la raison et la commande entière, et acceptée avec elle par `match`, `rejouer` et `lot --differencie` ; les tests de R161 elle-même, S106 et ses cas, sont inchangés).

## La valeur de la possession (R164 à R169, 2026-12-21 : codé, éteint par défaut ; reprise du même jour : le duel prévu fait les mêmes pas que le moteur)

Spécification : `specs/moteur-de-match/09-lot-valeur-de-la-possession.md` ; le diagnostic qui l'a demandé : `memoire/seances/2026-12-21-diagnostic-tirs/qualite-realisme.md`. Six règles et, depuis la reprise du 21/12 (section « Reprise du 21/12 » en tête de la spécification), la façon de lire le duel prévu : **sept interrupteurs, tous éteints dans le jeu**. Elles ne touchent qu'à ce que le porteur **croit** : la Physique (le ballon, le duel joué, le tir joué) n'a pas changé, et aucun tirage n'est ajouté.

**À lire d'abord.** Le lot du matin (duel prévu d'avant) rendait le jeu moins crédible : 72,5 buts par match pour l'équipe forte, 1322 tirs sur 1930 pris à moins de 6 m, le porteur conduisait près de trois fois plus et ne voyait jamais venir le tacle. **La reprise du même jour** (le duel prévu fait les mêmes pas que le moteur, sous son propre interrupteur) corrige cette lecture : la perte que le porteur prévoit en conduisant (2,2 %) est maintenant celle qu'il subit (2,4 %), les conduites retombent de 100 319 à 50 419 sur 20 matchs, les passes remontent (430 → 592 par match), les passes vers l'arrière aussi (3,7 % → 7,0 %), et le lot de 20 matchs prend 11 min 43 s au lieu de 33 min. **Il reste des signaux anormaux, notés et non réglés** : 48,3 buts par match pour l'équipe forte (33,7 sans le lot), 656 tirs sur 1468 à moins de 6 m, 884 conduites arrêtées par un corps par match ; l'étape qui les fait monter est R164 (voir « La reprise : mesure par étapes »). **Aucune valeur n'a été réglée pour obtenir un chiffre.**

| Règle (nom dans `regles_allumees`) | Ce qu'elle fait |
|---|---|
| R164 (`possession_a_plusieurs_coups`) | Un lieu vaut aussi la passe qu'on y fera ensuite. Pour juger où mène une option (une passe, une conduite), le porteur compte `possession.passes_suivantes` (1) passe de plus, imaginée depuis ce lieu : le lieu vaut le plus grand de ce qu'il vaut seul (V0) et de la meilleure passe suivante. Quand c'est la passe suivante, l'option porte la composante `suite` et `suite_de` la nomme. Sans effet sans R141 |
| R165 (`meme_tir_partout`) | La chance de tir d'un lieu est celle du tir même du porteur : les 81 visées de R134 (9 largeurs × 3 hauteurs × 3 vitesses), au lieu de 3 points à ras de terre. Sans effet sans R141 et R133 |
| R166 (`conduite_comme_le_duel`) | La chance de garder le ballon en conduisant se lit dans **le duel prévu** : le porteur avance, le défenseur qui vient sur lui (le désigné, sinon le premier arrivé) s'approche jusqu'à 1,5 m s'il est couvert ou dernier défenseur, sinon s'arrête à 2 m ; s'il y a contact, la chance du duel est celle de la Physique (R83, la même fonction), et un tacle n'est prévu que si elle atteint `tacle.seuil` (l'agressivité de la défense d'en face est supposée moyenne). Remplace, pour les conduites, la fermeture du chemin (R44). Sans effet sans R140 |
| R167 (`attente_comme_le_duel`) | La même lecture pour la temporisation, sur une demi-seconde. Remplace la part de pression de R141. Sans effet sans R141 |
| Reprise, DP1 à DP5 (`duel_prevu_comme_le_moteur`) | **Le duel prévu de R166 et R167 fait les mêmes pas que le moteur** (les deux lignes au-dessus décrivent le duel d'avant la reprise, celui qu'on lit quand cet interrupteur est éteint). Le défenseur est le désigné de la photo (R115) ; à chaque pas de 0,1 s, la Décision demande au vrai code du défenseur s'il tacle (R80, R116, R119, R120, R152 : la même fonction, l'agressivité d'en face supposée nulle) ; sinon le porteur et le défenseur avancent par le vrai déplacement de la Physique (R8, un seul exemplaire du code), les autres sont placés par Π, et un corps sur le chemin arrête la conduite (R155, un seul exemplaire). Perte = chance du duel (R83) × (1 − chance de faute) au premier pas où il tacle ; la conduite est suivie jusqu'à son but ou son arrêt, l'attente pendant `decision.periode` (5 pas). Un test rejoue chaque option dans le moteur et compare, pas par pas, places, vitesses, pas du tacle, chance et point d'arrêt : égaux au dernier chiffre. **Avec lui, la portée du dribble (R47) est aussi lue comme la Physique la juge** (R81 : la distance des deux places sur le terrain) : sans cela, un défenseur arrêté pile à 2 m d'un porteur qui attend faisait proposer un dribble que la Physique refusait (3 anomalies techniques sur 20 matchs, 0 depuis ; un test le montre). Sans effet sans R166 ni R167 |
| R168 (`tir_consomme_la_possession`) | Tirer met fin à la possession : note du tir = c + (1 − c) × (`tir.part_reprise` × valeur du lieu − (1 − `tir.part_reprise`) × `valeur.plancher`). Un tir raté rend le ballon à l'équipe qui tire 15 fois sur 100. Sans effet sans R140 |
| R169 (`attente_sans_le_meme_tir`) | Attendre ne vaut pas le tir qu'on pourrait prendre tout de suite : la part « rester » de la temporisation ne compte plus ce tir ; sa composante n'est jamais `tir`. Sans effet sans R141 |

2 réglages nouveaux dans `donnees/reglages/agents.json` (270 valeurs alors, 271 depuis le lot 12, 272 depuis le lot 14b, 280 depuis le lot 15) : `possession.passes_suivantes` (1 passe ; entier de 0 à 2) et `tir.part_reprise` (0,15), valeurs de la spécification, toutes deux **sans source** (points PV-1 et PV-4), **aucune ajustée pour obtenir un chiffre**. L'empreinte des réglages devient `ae82.fd8d.cb42`.

**Éteint dans le jeu** : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; `--avec-fermeture-des-lignes` `abde.a9d4.c182` ; les chantiers 1, 2, 3 et 4 ensemble `c76d.2df9.9e10` ; avec `--avec-corrections-du-diagnostic` en plus, `fa94.50ba.c2cc` (graine 18 : `ee05.beba.be6b`). Les 317 situations d'avant le lot et les 20 du lot (S110 à S116) gardent leur empreinte ; la Physique lit maintenant le déplacement d'un joueur (R8) et l'arrêt par un corps (R155) dans l'état commun (`Match.Agents.Etat/PasDuJoueur.cs`), le même code que le duel prévu, sans changer un seul chiffre.

**Pour l'allumer** : dans une situation, la clé `regles_allumees` accepte les sept noms du tableau ; dans `./simu match`, `./simu rejouer` et `./simu lot --differencie`, l'option `--avec-valeur-de-la-possession` allume les sept, **toujours avec les quatre options des chantiers 1 à 4 et `--avec-corrections-du-diagnostic`** (sinon elle est refusée, et le message donne la commande entière à écrire) ; dans les tests, `MoteurAgents.AvecValeurDeLaPossession` (les sept) ou une propriété par interrupteur (`AvecPossessionAPlusieursCoups`, `AvecMemeTirPartout`, `AvecConduiteCommeLeDuel`, `AvecAttenteCommeLeDuel`, `AvecTirQuiConsommeLaPossession`, `AvecAttenteSansLeMemeTir`, `AvecDuelPrevuCommeLeMoteur`).

```
Commande à copier : ./simu match --graine 42 --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession
Ce que tu dois voir : (après une minute et demie à deux minutes d'attente, au lieu d'une quinzaine de secondes)
                      Match joué : 37463 pas simulés, 3289 événements.
                      Empreinte : a1e5.bfaf.ff72
                      Valeur de la possession (R164 à R169) allumée par l'option --avec-valeur-de-la-possession : éteinte dans le jeu, l'empreinte n'est pas celle du jeu.
                      tout en bas, le bloc « Valeur de la possession (R164 à R169 ; compteurs hors journal, des signaux, jamais des cibles) : règles allumées : R164, R165, R166, R167, R168, R169 ; passes suivantes comptées : 1 ; duel prévu comme le moteur (DP1 à DP5) : oui. », treize lignes dessous ((a) et sa suite, (b) pour A puis pour B, (c) : trois lignes pour les conduites puis trois pour les attentes, (d), (e), (f)), puis « Règles allumées : R164, R165, R166, R167, R168, R169. »
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Graine 18, mêmes options : `763e.c559.3db0` (avant la reprise : `f5b6.5647.6500` pour la 42, `892e.8091.9ba0` pour la 18). `./simu rejouer --graine 42 --sans-ouvrir` suivi des six mêmes options répond `Identique au journal enregistré : OUI`. Le refus, à essayer : `./simu match --graine 42 --avec-valeur-de-la-possession` répond `ERREUR : L'option --avec-valeur-de-la-possession exige aussi les options des chantiers 1 à 4 et --avec-corrections-du-diagnostic […]`, puis `Il manque : --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic.` et la commande entière à écrire. `./simu lot --matchs 2 --avec-valeur-de-la-possession` répond que l'option ne s'emploie, dans un lot, qu'avec `--differencie`.

**Le bloc de compteurs** (écrit aussi lot éteint, avec les mêmes mesures : il dit alors `lot éteint (par défaut)` ; allumé, sa première ligne finit par `duel prévu comme le moteur (DP1 à DP5) : oui` ou `non`) : (a) les options choisies « par la suite », et parmi elles les passes vers l'arrière (plus de 3 m) et les changements d'aile (plus de 25 m de côté) ; toutes les passes choisies du match, vers l'avant, vers l'arrière ; (b) par équipe : les possessions, leur durée, celles qui arrivent à moins de 25 m du but, celles qui finissent par un tir, les tirs par possession arrivée, les tirs à la première décision, la part des décisions à 12-18 m où le tir est choisi ; (c) **le duel prévu face au moteur, compteur réécrit à la reprise** : chaque conduite ou attente choisie est suivie **jusqu'à la décision suivante du porteur** (c'est ce que le duel prévu prévoit), et une perte n'est comptée que si elle vient d'un **tacle** du défenseur ; trois lignes pour les conduites puis trois pour les attentes : la perte prévue en moyenne et la perte constatée, la part des gardes où un tacle était prévu, et, parmi les pertes, si un tacle était prévu, au même pas ou à un autre, et si le tacleur est le défenseur prévu ; puis **par tranche de perte prévue** (0 ; moins de 0,1 ; 0,1 à 0,3 ; 0,3 à 0,6 ; 0,6 et plus), la perte prévue en moyenne → la perte constatée ; puis la part des gardes où le défenseur désigné a changé avant la décision suivante (PV-7), les arrêts par un corps prévus et constatés, et l'**ancienne mesure** (tout duel perdu dans 0,9 s pour une conduite, 0,5 s pour une attente) avec ce qu'elle mêlait : les tacles d'avant la décision suivante, ceux d'après, les dribbles du porteur ; (d) après un tir non marqué, la part où l'équipe du tireur retient le ballon dans les 3 s ; (e) les passes qui reviennent au passeur précédent en moins de 2 s ; (f) le coût : décisions du porteur, lieux évalués (et par décision), suites évaluées, chances du même tir, candidats de tir écourtés, visées calculées en entier par chance, duels prévus, et ce que les réductions de la reprise ont épargné (duels réglés sans rien dérouler, C4 ; passes de suite écartées par la borne, C1 ; chances de tir qui lisent d'abord la visée gagnante d'un lieu voisin, C3).

**Les notes du porteur** (`--notes-du-porteur`) portent en plus, règles allumées : `v0` (ce que le lieu vaut seul), `suite` et `suite_de` (la passe suivante qui vaut plus, par exemple `passe_sol 7`) ; et, pour les conduites et la temporisation, le duel prévu : `presseur_du_duel`, `contact` (le pas, ou rien), `pdef` (la chance du défenseur), `perte`. À l'écran : `V0 0,03544  suite 0,10378 (passe_sol 7)` et `duel prévu : presseur 6, contact au pas 9, Pdef 0,5500, perte 0,4950`. Avec le duel prévu « comme le moteur », `contact` est remplacé par `tacle_au_pas` (le pas où le défenseur tacle, ou rien) et `arret_par` s'ajoute (le numéro du joueur dont le corps arrête la conduite) ; à l'écran : `duel prévu : presseur 6, tacle au pas 1, Pdef 0,7250, perte 0,6525`, ou `duel prévu : presseur 7, aucun tacle, arrêté par le corps du 7 au pas 2, perte 0,0000`.

### Les situations S110 à S116 (20 fichiers ; graine 1)

Écrites par `python3 specs/moteur-de-match/calculs/ecrire_situations_s110_s116.py`, lancé depuis la racine du dépôt (on doit lire, en dernière ligne, `20 situations écrites`) ; les textes sont dans `textes_situations_s110_s116.json`, à côté.

```
Commande à copier : ./simu situation s110 --graine 1 --notes-du-porteur --sans-ouvrir
Ce que tu dois voir : Situation jouée : 30 pas simulés, 4 événements.
                      Empreinte : eeca.447c.8247
                      Pas 2 : A10 décide (cas « jeu », phase attaque_placee, pression 0,213, possession 2 pas). Choix : passe_sol 6.
                      la ligne « passe_sol 6 » : note 0,08623, « Q 0,10378 (suite, … », « V0 0,03544  suite 0,10378 (passe_sol 7) »
                      la ligne « tir » : p 0,0622, note 0,06415
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Pour voir la scène bouger : la même commande sans `--sans-ouvrir`. Dans S110, on doit voir le rond 10, face à trois carrés, **rendre le ballon en arrière au rond 6**.

| Commande (`./simu situation … --graine 1 --notes-du-porteur --sans-ouvrir`) | Empreinte | Ce qu'on doit lire au pas 2 |
|---|---|---|
| `s110` | `eeca.447c.8247` | R164, **scène ajustée** (voir sous le tableau). A10 passe en retrait à A6 : le lieu de A6 ne vaut que 0,035 seul, mais 0,104 par la suite (`passe_sol 7` : A6 renverse vers A7) ; note 0,086, au-dessus du tir (0,064) et de la conduite vers le but (0,074) |
| `s110-sans-suite` | `932a.4a02.47dc` | R164 éteinte : la passe vers A6 vaut 0,035, sans `suite` ; A10 conduit vers le but |
| `s110-aile-fermee` | `6c62.6751.6677` | Un carré à 2,5 m de A7 : la suite vers A7 tombe ; la passe vers A6 garde une suite plus faible (`passe_sol 10`, le une-deux : 0,078) ; A10 conduit vers le but |
| `s111-ressortir` | `4ee6.1ed9.5aba` | S88 rejouée, lot allumé. **Constat non montré** : A6 ne passe plus vers A4, il conduit de côté (voir sous le tableau) |
| `s111-attendre` | `c343.f94d.9032` | S90 rejouée, lot allumé. A10 conduit (comme avant le lot : S90 ne montrait déjà pas « il attend puis passe ») ; la temporisation a la composante `course`, jamais `tir`, et p = 1 |
| `s112` | `35c2.41f7.7141` | R166. Ligne `conduite_but` : `duel prévu : presseur 6, contact au pas 9, Pdef 0,5500, perte 0,4950`, p 0,5050 |
| `s112-il-arrive` | `37ad.6c20.552c` | Le carré 6 arrive en courant : contact au pas 7, même chance, p 0,5050 |
| `s112-pas-couvert` | `12a2.8df9.6613` | Le carré 6 n'est ni couvert ni dernier : aucune perte prévue, p 1,0000 |
| `s112-dribbleur` | `dce3.bb9b.bd7c` | A7 a 70 en dribble : Pdef 0,4300, sous le seuil 0,5 : pas de tacle prévu, p 1,0000 |
| `s112-sans-regle` | `501c.5479.83aa` | R166 éteinte : p 0,8425, sans duel prévu (0,85 à la main) |
| `s113` | `ded6.6fcf.7b1c` | R167. Ligne `temporisation` : `duel prévu : presseur 6, contact au pas 4, Pdef 0,6500, perte 0,5850`, p 0,4150 |
| `s113-pas-couvert` | `3e74.57e4.dec5` | Le carré 6 n'est ni couvert ni dernier : aucun contact, p 1,0000 |
| `s113-sans-regle` | `36d0.e095.d673` | R167 éteinte : p 0,5000 |
| `s114` puis `s114-sans-regle` | `316a.78e6.1c70` les deux | R168. Ligne `tir` : p 0,1939, note 0,19599 avec la règle, 0,18987 sans (le choix ne change pas, d'où la même empreinte : A10 conduit). Les nombres de la spécification pour une chance de 0,10 (0,10233 ; 0,0955 ; 0,00259 ; 1) sont vérifiés par un test |
| `s115` | `2f4a.8c76.0ed3` | R169. Ligne `temporisation` : `(attente, …`, `N* 0,31185 (passe_sol 9, par attente)`, jamais `tir` ; A10 ne tire pas, il conduit de côté |
| `s115-sans-regle` | `abd0.b776.1e86` | R169 éteinte : la temporisation a la composante `tir` (le défaut du diagnostic, « il attend puis tire », montré pour mémoire) |
| `s115-sans-mur` | `c471.26db.0229` | **Constat non montré** : sans les deux carrés devant lui, A10 ne tire pas à la première décision, il conduit vers le but (voir sous le tableau) |
| `s116` puis `s116-sans-regle` | `7bc7.fbfd.7b08` puis `9fd5.242a.f7cc` | R165. Ligne `conduite_but` : Q 0,287 avec la règle (81 visées), 0,244 sans (3 points au sol). Un test vérifie que la chance de tir du lieu du porteur est celle de son tir, au bit près |

**Ce que les scènes n'ont pas confirmé** (tranché d'après le moteur réel ; aucune valeur changée pour obtenir un chiffre) :
- **S110, places ajustées.** Aux places de la spécification, le tir de A10 n'était pas gêné (chance 0,178 : il tirait), la suite de A6 allait vers A11 et non vers A7, et le lieu de A7, à 29 m du but, ne valait presque rien. Le mur a été resserré sur la ligne de tir (B4 en (89 ; 5,05), B3 en (91,7 ; 7,6)), A7 rapproché en (92 ; −16), B7 posé en (88,7 ; −3,9), B2 en (95 ; −5,5). Le constat de la spécification est alors montré tel quel.
- **S111 `ressortir` : R166 change le choix de S88.** A6 conduit de côté au lieu de ressortir vers A4 : le duel prévu de cette conduite donne au défenseur une chance de 0,40, sous le seuil du tacle, donc aucune perte prévue (p = 1). L'ablation par interrupteur (un test la refait) : R166 éteinte seule, A6 passe vers A4 ; chacune des cinq autres éteinte seule, il conduit. À relire avec `design-tactique` avant tout code de plus, comme la spécification le demande.
- **S115 `sans-mur` : A10 ne tire pas.** Libre à 16 m, il conduit vers le but (note 0,635 contre 0,196 pour le tir) : personne ne peut l'arrêter (p = 1), et 5 m plus près le lieu vaut plus. Rapprocher la scène ne change rien (à 9 m, la conduite vaut 0,95) ; c'était déjà le cas avant le lot (`s114-sans-regle`). C'est le même défaut que sur le lot : la conduite libre vaut trop.
- **S112 `pas-couvert`** : dans la scène jouée, le carré 6 a déjà fait un pas quand A7 décide ; le contact est prévu au pas 9 (aucun aux places exactes de la spécification, vérifiées par un test), sans tacle prévu : p = 1 dans les deux cas.

### La situation S117 et ses deux variantes (reprise ; graine 1)

Écrites par `python3 specs/moteur-de-match/calculs/ecrire_situations_s117.py`, lancé depuis la racine du dépôt (on doit lire, en dernière ligne, `3 situations écrites`). Le cas chiffré de la spécification (R.1) : A7, à l'arrêt en (75 ; 0), décide ; B6, désigné, arrive sur lui à 3 m/s et se trouve à 1,4 m sur la photo de la décision ; B4 le couvre.

```
Commande à copier : ./simu situation s117 --graine 1 --notes-du-porteur --sans-ouvrir
Ce que tu dois voir : Situation jouée : 30 pas simulés, 17 événements.
                      Empreinte : a1a3.e5a8.bca2
                      Pas 2 : A7 décide (cas « jeu », phase attaque_placee, pression 0,650, possession 2 pas). Choix : conduite_but.
                      les lignes « conduite_but », « conduite_droite », « conduite_gauche » et « temporisation » : p 0,3475, et à la fin « duel prévu : presseur 6, tacle au pas 1, Pdef 0,7250, perte 0,6525 »
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Dans la scène jouée (la même commande sans `--sans-ouvrir`), on doit voir le carré 6 tacler le rond 7 dès le pas 2 : c'est ce que le porteur avait prévu (spécification, R.1 : Pdef = 0,50 + 0,15 de face + 0,075 d'élan = 0,7250 ; perte = 0,7250 × 0,90 = 0,6525).

| Commande (`./simu situation … --graine 1 --notes-du-porteur --sans-ouvrir`) | Empreinte | Ce qu'on doit lire au pas 2 |
|---|---|---|
| `s117` | `a1a3.e5a8.bca2` | Les trois conduites et l'attente : `tacle au pas 1, Pdef 0,7250, perte 0,6525`, p 0,3475 |
| `s117-seul` | `d495.4f78.3da4` | B6 n'est ni couvert ni dernier défenseur : il vient cadrer sans tacler. `aucun tacle`, p 1,0000 ; la conduite vers le but porte `arrêté par le corps du 6 au pas 4` |
| `s117-ancien-duel` | `b6eb.99ae.3f14` | L'interrupteur éteint, R166 et R167 allumées : le duel d'avant la reprise. Conduites de côté : `contact au pas 1, Pdef 0,4000, perte 0,0000`, p 1,0000 (il ne voit pas le danger) ; attente : `Pdef 0,6500, perte 0,5850` |

### Sur un lot, AVANT la reprise (graines 1 à 20, mesure du 2026-12-21 ; des constats, jamais des cibles)

**Cette section et les trois suivantes décrivent le lot tel qu'il était avant la reprise** (duel prévu d'avant). `./simu lot … --avec-valeur-de-la-possession` allume maintenant aussi le duel prévu « comme le moteur » : ses nombres sont ceux de la section « La reprise : mesure par étapes », plus bas. Les nombres d'ici se retrouvent avec le programme de mesure et `e3,lot,-dp` (voir « Sur le scénario `base` »). La ligne (c) du tableau est celle de l'ancien compteur, corrigé depuis (voir « La reprise : le compteur (c) corrigé »).


`./simu lot --matchs 20 --differencie --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic` (E3, la référence : tout allumé sauf R161), puis la même avec `--avec-valeur-de-la-possession` (E4 ; **35 minutes avant la reprise, 12 minutes depuis, et depuis la reprise cette commande donne la dernière colonne de « La reprise : mesure par étapes », pas la colonne E4 du tableau ci-dessous** ; le rapport s'écrit dans `sorties/lots/lot-agents-differencie-pressing-sur-la-passe-tir-et-gardien-valeur-du-jeu-defense-collective-corrections-du-diagnostic-valeur-de-la-possession-graines-1-a-20/`). Les deux rapports se lisent côte à côte avec `python3 specs/moteur-de-match/calculs/releve_lot_valeur_de_la_possession.py <rapport E3> <rapport E4>` (depuis la racine du dépôt).

| Mesure (par match, équipe forte A / faible B) | E3 : tout sauf R161 | E4 : E3 + valeur de la possession |
|---|---|---|
| Buts | 33,7 / 2,3 | **72,5** / 3,2 |
| Tirs | 121,5 / 14,0 | 83,1 / 13,5 |
| Tirs par distance (moins de 6 m ; 6 à 12 ; 12 à 18 ; 18 à 25 ; 25 m et plus ; les 20 matchs) | 95 ; 457 ; 1697 ; 438 ; 22 | **1322** ; 219 ; 205 ; 176 ; 8 |
| Tirs cadrés ; arrêts sur les tirs cadrés | 64,9 % ; 59,6 % | 85,5 % ; 9,8 % |
| Passes | 677,7 / 418,1 | 430,1 / 191,9 |
| Possession de A | 43,7 % | 45,8 % |
| Durée des possessions de A (médiane ; moyenne) ; de B | 7,9 s ; 8,5 s ; B 8,1 s ; 10,9 s | 8,9 s ; 10,6 s ; B 7,9 s ; 12,7 s |
| Passes par possession de A | 3,0 | 2,0 |
| Possessions de A finies par une passe coupée ; par un tacle | 27,1 % [25,8 ; 28,4] ; 4,7 % [4,1 ; 5,3] | 22,7 % [21,5 ; 24,0] ; 13,3 % [12,3 ; 14,3] |
| Passes vers l'avant ; latérales ; vers l'arrière (passes frappées) | 64,0 % [63,3 ; 64,6] ; 30,1 % [29,5 ; 30,8] ; 5,9 % [5,6 ; 6,2] | 67,5 % [66,7 ; 68,3] ; 28,8 % [28,0 ; 29,6] ; 3,7 % [3,4 ; 4,1] |
| Changements d'aile | 60,8 | 33,7 |
| Cadreurs dépassés (des pas en cadrage) | 24,5 % [24,3 ; 24,7] | 18,2 % [18,0 ; 18,3] |
| Allers-retours de désignation | 72,9 | **608,9** |
| Conduites arrêtées par un corps (R155) | 8,5 | **1816,4** |
| (a) Options choisies par la suite ; dont passes ; parmi ces passes, vers l'arrière ; changements d'aile | 0 | 1015,0 ; 193,8 ; 6,7 % [6,0 ; 7,6] ; 7,2 % [6,4 ; 8,0] |
| (b) A : possessions arrivées à moins de 25 m ; finies par un tir | 64,4 % ; 76,5 % [74,9 ; 78,0] | 60,4 % ; 64,0 % [62,1 ; 65,8] |
| (b) Tirs par possession arrivée, A ; B | 0,83 ; 0,77 | 0,65 ; 0,38 |
| (b) A : tirs par possession | 0,535 | 0,394 |
| (b) A : tirs à la première décision | 49,5 % [47,6 ; 51,5] | 21,6 % [19,7 ; 23,7] |
| (b) A : décisions à 12-18 m où le tir est choisi | 35,2 % [33,8 ; 36,6] | 1,8 % [1,5 ; 2,2] |
| (c) Conduites choisies (les 20 matchs) | 35 293 | **100 319** |
| (c) Conduites : perte prévue ; perte constatée | 13,8 % ; 2,5 % [2,3 ; 2,6] | **0,1 %** ; **6,5 %** [6,3 ; 6,6] |
| (c) Conduites : contact prévu ; tacle prévu | sans objet (R44) | 58,4 % ; 0,1 % |
| (c) Parmi les pertes de conduite : contact prévu ; tacle prévu ; par le presseur prévu | sans objet | 73,7 % [72,6 ; 74,8] ; 1,0 % [0,8 ; 1,3] ; 74,5 % [73,4 ; 75,5] |
| (c) Attentes : perte prévue ; perte constatée | 8,1 % ; 0,5 % [0,4 ; 0,7] | 0,0 % ; 2,0 % [1,8 ; 2,2] |
| (d) Ballon repris dans les 3 s après un tir non marqué | 11,5 % [10,2 ; 13,1] | 5,6 % [3,6 ; 8,6] (19 sur 337) |
| (e) Passes en boucle | 9,0 % [8,6 ; 9,4] | 2,5 % [2,3 ; 2,8] |
| (f) Lieux évalués ; suites évaluées ; chances du même tir | 134 798 ; 0 ; 0 | 3 352 386 ; 254 638 ; 2 973 439 |
| Anomalies techniques (attendu 0) | 0 | 0 |
| Durée du lot (4 cœurs) | 50 s | **35 min 18 s** |

### Sur le scénario `base`, AVANT la reprise (graines 1 à 10, deux équipes égales ; mêmes mesures)

`./simu lot` ne prend pas ces options sur le scénario `base` : la mesure se fait avec le programme gardé `specs/moteur-de-match/calculs/mesure_valeur_de_la_possession/` (il joue les mêmes matchs que `./simu match` et écrit le même rapport que le lot différencié ; il sait aussi allumer ou éteindre une seule des six règles). Depuis la racine du dépôt :

```
Commande à copier : dotnet build -c Release specs/moteur-de-match/calculs/mesure_valeur_de_la_possession --artifacts-path /tmp/mesure-possession
puis : dotnet /tmp/mesure-possession/bin/mesure_valeur_de_la_possession/release/mesure_valeur_de_la_possession.dll jeu base 1 10 e3
puis (huit à neuf minutes) : dotnet /tmp/mesure-possession/bin/mesure_valeur_de_la_possession/release/mesure_valeur_de_la_possession.dll jeu base 1 10 e3,lot,-dp
Ce que tu dois voir : dix lignes « graine N : empreinte … », dont « graine 1 : empreinte 41a6.1293.25c2 » (e3) puis « graine 1 : empreinte bafa.975f.5e8b » (e3,lot,-dp : le lot d'avant la reprise ; sans « -dp », le lot d'aujourd'hui : « graine 1 : empreinte 949b.e551.ee6a »), le tableau de bord, « Anomalies techniques : 0 (attendu 0). »
Si tu vois autre chose : copie le message et donne-le au CEO.
```

| Mesure (par match, A / B) | E3 | E4 |
|---|---|---|
| Buts | 15,4 / 14,8 | **29,1 / 28,5** |
| Tirs | 66,2 / 62,5 | 41,3 / 41,5 |
| Tirs par distance (moins de 6 m ; 6 à 12 ; 12 à 18 ; 18 à 25 ; 25 m et plus ; les 10 matchs) | 2 ; 43 ; 481 ; 621 ; 140 | 212 ; 161 ; 322 ; 122 ; 11 |
| Passes | 615,2 / 612,0 | **236,6 / 216,7** |
| Possession de A | 49,7 % | 50,1 % |
| Durée des possessions de A (médiane ; moyenne) | 9,1 s ; 9,4 s | 7,0 s ; 8,9 s |
| Passes par possession de A | 2,9 | **0,9** |
| Possessions de A finies par une passe coupée ; par un tacle | 41,8 % [39,7 ; 43,9] ; 4,2 % [3,4 ; 5,2] | 9,1 % [8,0 ; 10,4] ; **55,6 %** [53,5 ; 57,7] |
| Passes vers l'avant ; latérales ; vers l'arrière | 73,4 % [72,6 ; 74,2] ; 23,6 % [22,9 ; 24,4] ; 3,0 % [2,7 ; 3,3] | 64,1 % [62,7 ; 65,5] ; 32,4 % [31,0 ; 33,7] ; 3,5 % [3,0 ; 4,1] |
| Changements d'aile | 89,9 | 23,8 |
| Cadreurs dépassés | 40,6 % [40,3 ; 40,9] | 15,8 % [15,7 ; 16,0] |
| Allers-retours de désignation | 79,1 | **584,5** |
| (a) Options choisies par la suite ; dont passes ; parmi elles, vers l'arrière | 0 | 877,5 ; 38,1 ; 27,0 % [22,8 ; 31,7] |
| (b) A : possessions arrivées à moins de 25 m ; tirs par possession arrivée | 32,4 % ; 0,96 | 39,3 % ; 0,48 |
| (b) A : tirs à la première décision ; tir choisi à 12-18 m | 73,0 % [69,5 ; 76,2] ; 44,9 % [40,7 ; 49,2] | 66,8 % [62,2 ; 71,2] ; 6,9 % [6,0 ; 8,0] |
| (c) Conduites choisies (les 10 matchs) ; perte prévue ; perte constatée | 18 673 ; 8,4 % ; 0,3 % [0,3 ; 0,4] | 49 212 ; **0,1 %** ; **9,9 %** [9,7 ; 10,2] |
| (c) Parmi les pertes de conduite : contact prévu ; tacle prévu ; par le presseur prévu | sans objet | 69,5 % [68,2 ; 70,8] ; 0,9 % [0,7 ; 1,3] ; 81,6 % [80,4 ; 82,6] |
| (c) Attentes : perte prévue ; perte constatée | 10,1 % ; 0,7 % [0,5 ; 1,1] | 0,7 % ; 4,2 % [3,7 ; 4,7] |
| (d) Ballon repris dans les 3 s après un tir non marqué | 9,9 % [8,1 ; 12,0] | 9,5 % [6,4 ; 14,0] |
| (e) Passes en boucle | 13,0 % [12,4 ; 13,6] | 5,4 % [4,8 ; 6,2] |
| (f) Lieux évalués | 127 147 | 2 124 251 |
| Durée des 10 matchs (4 cœurs) ; d'un match seul | 44 s ; 11 s | 503 s ; 115 s |

### Les ablations, AVANT la reprise (graines 1 à 4 du scénario différencié : un petit échantillon, pour dire quelle règle fait quoi)

Même programme : `… mesure_valeur_de_la_possession.dll jeu differencie 1 4 e3,lot,-166,-167` joue E4 sans R166 ni R167 (on doit lire `graine 1 : empreinte c08d.406b.1bcc`, la même qu'avant la reprise : sans ces deux règles, le duel prévu n'est pas lu) ; `-164`, `-165`, `-168`, `-169` éteignent les autres, **et il faut ajouter `-dp` pour retrouver les colonnes du tableau, mesurées avec le duel prévu d'avant**. Quatre matchs seulement : les intervalles sont larges, seuls les grands écarts se lisent. Les ablations sur 20 graines sont maintenant faites, dans l'autre sens (une règle de plus à chaque étape) : voir « La reprise : mesure par étapes ».

| Mesure (par match ; équipe forte A) | E3 | E4 | sans R164 | sans R165 | sans R166 ni R167 | sans R168 | sans R169 |
|---|---|---|---|---|---|---|---|
| Buts de A | 34,8 | 76,0 | 60,8 | 71,5 | **40,5** | 75,3 | 82,5 |
| Tirs de A | 124,0 | 88,3 | 71,3 | 93,0 | 90,5 | 88,0 | 90,3 |
| Passes de A | 688,0 | 452,3 | 394,3 | 442,0 | **859,3** | 439,5 | 446,5 |
| Passes par possession de A | 3,0 | 2,0 | 1,7 | 1,9 | 3,8 | 1,9 | 2,0 |
| Possessions de A finies par un tacle | 4,3 % | 11,7 % | 13,7 % | 12,9 % | 5,7 % | 11,9 % | 14,4 % |
| Passes vers l'arrière | 5,3 % [4,7 ; 6,0] | 3,6 % [3,0 ; 4,4] | 2,2 % [1,7 ; 2,9] | 3,7 % [3,0 ; 4,5] | **7,7 %** [7,0 ; 8,5] | 3,4 % [2,8 ; 4,2] | 3,5 % [2,8 ; 4,2] |
| Changements d'aile | 62,8 | 32,8 | 25,0 | 32,3 | 62,5 | 33,3 | 31,3 |
| Allers-retours de désignation | 69,3 | 334,3 | 944,8 | 355,5 | **63,5** | 364,8 | 371,0 |
| (a) Options choisies par la suite | 0 | 1063,5 | 0 | 1077,8 | 603,8 | 1083,0 | 1033,3 |
| (b) A : tirs à la première décision | 49,0 % [44,6 ; 53,4] | 23,5 % [19,4 ; 28,2] | 24,6 % [19,9 ; 29,9] | 30,1 % [25,7 ; 35,0] | **76,8 %** [72,2 ; 80,8] | 24,4 % [20,2 ; 29,2] | 22,2 % [18,2 ; 26,7] |
| (b) A : décisions à 12-18 m où le tir est choisi | 35,8 % [32,8 ; 39,0] | 1,9 % [1,3 ; 2,7] | 2,4 % [1,7 ; 3,5] | 4,4 % [3,5 ; 5,6] | 21,0 % [18,4 ; 23,8] | 1,7 % [1,1 ; 2,5] | 2,0 % [1,4 ; 2,8] |
| (c) Conduites choisies (les 4 matchs) | 7 098 | 15 064 | 25 684 | 14 753 | 6 776 | 15 242 | 15 157 |
| (c) Conduites : perte prévue ; constatée | 13,9 % ; 2,5 % | 0,1 % ; 8,6 % | 0,0 % ; 4,9 % | 0,1 % ; 8,7 % | 14,7 % ; 2,9 % | 0,1 % ; 8,9 % | 0,1 % ; 8,8 % |
| (e) Passes en boucle | 9,1 % | 2,4 % | 3,9 % | 2,4 % | 11,4 % | 3,0 % | 3,2 % |
| (f) Lieux évalués | 136 239 | 2 677 535 | 309 591 | 2 534 188 | 1 617 187 | 2 637 957 | 2 681 141 |
| Durée des 4 matchs (4 cœurs) | 13 s | 188 s | 88 s | 80 s | 107 s | 182 s | 189 s |

Ce qu'on y lit : **c'est le duel prévu (R166, R167) qui casse le jeu** ; sans lui, les quatre autres règles font monter les passes (688 → 859), les passes vers l'arrière (5,3 % → 7,7 %) et laissent les buts près d'où ils étaient (34,8 → 40,5), mais les tirs à la première décision montent (49,0 % → 76,8 %) au lieu de baisser : à regarder avant de les allumer seules. R165, R168 et R169, éteintes une à une, ne changent presque rien à E4. R164 éteinte, le porteur conduit encore plus (25 684 conduites). Le coût se partage entre R164 (les lieux), R165 (80 s sans elle, 188 s avec) et les conduites en plus de R166.

### Ce que disent les écarts, AVANT la reprise (des signaux pour `design-equilibrage`, `design-tactique` et `design-technique` ; rien n'a été réglé)

**Ces sept points ont demandé la reprise ; ils sont gardés pour mémoire.** Le point 1 est corrigé par elle sur deux chiffres : la perte constatée des conduites était de 3,2 % et non de 6,5 % (l'ancien compteur comptait aussi les tacles subis après la décision suivante), et les points PV-6 et PV-8 n'existent plus (le duel prévu lit maintenant la vraie cible et le vrai déplacement du défenseur). Ce qu'on sait aujourd'hui est dans « La reprise : ce que disent les écarts ».

1. **Le duel prévu se trompe de plus du simple au double, dans les deux sens, et c'est lui qui casse le jeu** (les ablations le confirment : sans R166 ni R167, les buts, les tacles et les allers-retours reviennent près de E3). Avant le lot (R44), le porteur qui conduit croyait perdre le ballon 13,8 fois sur 100 et le perdait 2,5 fois : trop prudent. Avec R166, il croit le perdre 0,1 fois sur 100 et le perd 6,5 fois (9,9 sur `base`) : il ne voit plus le danger. Il conduit alors près de trois fois plus (100 319 conduites contre 35 293), passe moins (678 → 430 passes ; 0,9 passe par possession sur `base`), bute dans les défenseurs (1816 conduites arrêtées par un corps par match, contre 8,5), se fait tacler (sur `base`, 55,6 % des possessions finissent par un tacle, contre 4,2 %), ou passe et va tirer à bout portant (1322 tirs à moins de 6 m, contre 95). Le compteur dit où est l'erreur : quand il perd le ballon, le porteur avait vu le bon défenseur 3 fois sur 4 (74,5 %) et prévu le contact 3 fois sur 4 (73,7 %), mais **un tacle 1 fois sur 100**. Ce n'est donc pas « qui vient » ni « s'il arrive » qui est faux, c'est « s'il tacle ». Points sans source en cause, dans l'ordre : **PV-8** (le défenseur arrivé est supposé à l'arrêt : sa chance du duel retombe à 0,55 de face et sous le seuil 0,5 dès qu'il vient de côté ou que le porteur dribble mieux que la moyenne ; dans le moteur, il arrive lancé), **PV-6** (non couvert et pas dernier, il est supposé s'arrêter à 2 m : dans le moteur la couverture change pendant la conduite), **PV-5** (l'agressivité d'en face supposée moyenne, alors que le seuil du tacle en dépend). PV-7 et PV-9 comptent peu (le bon défenseur est vu). L'attente (R167) a le même écart : 0,0 % prévu, 2,0 % constaté.
2. **Le tir à 12-18 m disparaît** (35,2 % → 1,8 % des décisions) et les tirs à la première décision baissent (49,5 % → 21,6 %) : c'est ce que le lot cherchait, mais pour une mauvaise raison (conduire vaut toujours plus, point 1), pas parce que la suite vaut plus que le tir.
3. **À ne pas casser, et cassé** : la distance des tirs (68 % à moins de 6 m) ; les passes interceptées de l'équipe faible (39,2 % → 6,8 % de ses possessions finissent par une passe coupée) ; la durée des possessions reste dans sa plage (8,9 s de médiane). Buts de A : 72,5 par match (33,7 avant) : 78 % des tirs sont des buts.
4. **Les passes vers l'arrière ne montent pas** : 3,7 % des passes frappées (5,9 % avant ; repère 30 à 37 %, définition inconnue). Les passes choisies « par la suite » vont vers l'arrière 6,7 fois sur 100 (27,0 sur `base`), mais elles sont rares : 194 des 1015 choix par la suite sont des passes, les autres sont des conduites.
5. **Les allers-retours de désignation montent de 73 à 609 par match** : le porteur qui conduit de côté le long du bloc fait changer le défenseur désigné. À regarder avec la récriture de R161.
6. **Le ballon repris après un tir non marqué** : 5,6 % (19 sur 337) avec le lot, 11,5 % avant ; `tir.part_reprise` dit 15 %. L'intervalle est large (peu de tirs non marqués) : à remesurer une fois le point 1 repris.
7. **Le coût : 42 fois le temps d'un lot (50 s → 35 min 18 s pour 20 matchs différenciés ; 26 fois en temps de calcul : les deux derniers matchs ont tourné seuls sur un cœur), 10 fois sur `base` (11 s → 115 s par match).** Les réductions exactes sont en place (mêmes empreintes avec et sans, un test le vérifie) : valeur déjà acquise, directions qui ne peuvent pas cadrer, points que le gardien arrête à coup sûr. Avant les deux dernières, un match `base` prenait 202 s. Ce qui reste : 81 visées au lieu de 3 pour 3 millions de lieux par match (R165), et 25 fois plus de lieux (R164 : chaque lieu regarde ses passes suivantes). La mémoire des valeurs prévue par la spécification ne sert jamais avec une seule passe suivante (0 relecture). **Le lot de 20 graines reste utilisable mais lent ; au-delà, il faut choisir (À VALIDER D de la spécification) : attendre, ou baisser la profondeur. `possession.passes_suivantes` n'a pas été baissé.** Une partie du coût vient aussi du point 1 : près de trois fois plus de conduites, donc de décisions près du but.

### La reprise : le compteur (c) corrigé (ce qu'on sait vraiment des « 6,5 % »)

L'ancien compteur (c) comptait comme « perte de la conduite » tout duel perdu dans les 0,9 s, y compris après que le porteur avait redécidé, et y compris ses propres dribbles. Réécrit (spécification, R.4), il suit la garde **jusqu'à la décision suivante du porteur** et ne compte que les **tacles**. Relevé sur les mêmes 20 graines, avant tout autre changement :

| Conduites choisies (20 matchs différenciés) | E3 (R44) | E4 d'avant la reprise (`e3,lot,-dp`) |
|---|---|---|
| Nombre | 35 293 | 100 319 |
| Perte prévue en moyenne | 13,8 % | 0,1 % |
| Ancienne mesure (tout duel perdu dans 0,9 s) | 2,5 % (869) | **6,5 %** (6 482) |
| dont : tacle avant la décision suivante ; tacle après elle ; dribble du porteur | 506 ; 285 ; 78 | **3 201** ; **3 237** ; 44 |
| **Perte constatée, compteur corrigé** | 1,4 % [1,3 ; 1,6] | **3,2 %** [3,1 ; 3,3] |
| Par tranche de perte prévue (prévue → constatée) | moins de 0,1 : 5,2 % → 0,1 % ; 0,1 à 0,3 : 19,8 % → 1,8 % ; 0,3 à 0,6 : 41,6 % → 5,9 % ; 0,6 et plus : 70,2 % → 14,0 % | 0 : 0,0 % → 3,1 % (3 145 sur 100 209) ; 0,3 à 0,6 : 57,6 % → 51,0 % (53 sur 104) ; 0,6 et plus : 3 sur 6 |
| Défenseur désigné changé avant la décision suivante | (non relevé) | 28,8 % [28,6 ; 29,1] |
| Conduites arrêtées par un corps : prévues ; constatées | 0 ; 162 | 0 ; **36 226** |

Ce qu'on en sait : **la moitié des « 6,5 % » venait de tacles subis après la décision suivante du porteur** (3 237 sur 6 482), que le duel prévu n'avait pas à prévoir. La vraie part était 3,2 %, contre 0,1 % prévu : l'écart restait de 1 à 30, et il était tout entier dans la tranche « aucune perte prévue ». Quand l'ancien duel prévoyait une perte (110 conduites sur 100 319), il ne se trompait pas de beaucoup. Et la fermeture d'avant le lot (R44, colonne E3) se trompait dans l'autre sens, de 5 à 50 fois selon la tranche.

### La reprise : mesure par étapes (graines 1 à 20 ; des constats, jamais des cibles)

Chaque colonne allume une chose de plus. Mesuré avec le programme gardé (depuis la racine du dépôt, après le `dotnet build` de la section « Sur le scénario `base` ») ; la dernière colonne est aussi ce que donne `./simu lot --matchs 20 --differencie` suivi des six options.

```
Commande à copier : dotnet /tmp/mesure-possession/bin/mesure_valeur_de_la_possession/release/mesure_valeur_de_la_possession.dll jeu differencie 1 20 e3,+166,+167,+dp
Ce que tu dois voir : (après une minute) vingt lignes « graine N : empreinte … », dont « graine 1 : empreinte b5df.c601.467f », le tableau de bord, « Anomalies techniques : 0 (attendu 0). »
Si tu vois autre chose : copie le message et donne-le au CEO. (Une anomalie technique s'écrit en clair sous les empreintes : « ANOMALIE TECHNIQUE : graine …, pas …, … ».)
```

Les cinq listes de règles, dans l'ordre des colonnes : `e3` (graine 1 : `1bb2.5f4d.0927`) ; `e3,+166,+167,+dp` (`b5df.c601.467f`) ; `e3,+166,+167,+dp,+168,+169` (`6d4f.a6ee.6aa9`) ; `e3,+166,+167,+dp,+168,+169,+165` (`a95e.c26a.e547`) ; `e3,lot` (`5989.8dc3.b795`). Les deux rapports se lisent côte à côte avec `python3 specs/moteur-de-match/calculs/releve_lot_valeur_de_la_possession.py <rapport> <rapport> …`.

**Scénario différencié** (équipe forte A / équipe faible B ; par match sauf mention) :

| Mesure | E3 | + R166, R167 (duel comme le moteur) | + R168, R169 | + R165 | + R164 (E4 réécrit) |
|---|---|---|---|---|---|
| Buts A / B | 33,7 / 2,3 | 29,6 / 3,3 | 27,5 / 2,1 | 29,7 / 1,7 | **48,3** / 2,1 |
| Tirs A / B | 121,5 / 14,0 | 71,3 / 10,5 | 69,3 / 9,8 | 62,8 / 9,4 | 64,7 / 8,8 |
| Tirs par distance, les 20 matchs (moins de 6 m ; 6 à 12 ; 12 à 18 ; 18 à 25 ; 25 m et plus) | 95 ; 457 ; 1697 ; 438 ; 22 | 213 ; 302 ; 732 ; 353 ; 34 | 208 ; 273 ; 635 ; 414 ; 51 | 335 ; 221 ; 473 ; 362 ; 51 | **656** ; 357 ; 257 ; 180 ; 18 |
| Tirs par possession arrivée à moins de 25 m, A ; B | 0,83 ; 0,77 | 0,75 ; 0,74 | 0,75 ; 0,83 | 0,69 ; 0,85 | 0,60 ; 0,81 |
| A : tirs à la première décision ; tir choisi à 12-18 m | 49,5 % ; 35,2 % | 54,5 % ; 21,4 % | 54,8 % ; 21,9 % | 49,6 % ; 13,0 % | 46,0 % ; 4,5 % |
| Passes A / B | 677,7 / 418,1 | 541,5 / 313,7 | 539,4 / 288,8 | 540,5 / 293,4 | 591,7 / 291,3 |
| Passes vers l'avant ; latérales ; vers l'arrière | 64,0 % ; 30,1 % ; 5,9 % [5,6 ; 6,2] | 68,2 % ; 26,9 % ; 4,9 % [4,6 ; 5,3] | 69,2 % ; 26,0 % ; 4,8 % [4,5 ; 5,2] | 68,2 % ; 27,1 % ; 4,7 % [4,4 ; 5,0] | 63,5 % ; 29,5 % ; **7,0 %** [6,7 ; 7,4] |
| Changements d'aile | 60,8 | 49,1 | 53,6 | 46,6 | 44,8 |
| Possession de A | 43,7 % | 47,9 % | 47,8 % | 48,4 % | 47,1 % |
| Passes par possession de A | 3,0 | 2,4 | 2,5 | 2,5 | 2,9 |
| Possessions de A finies par un tacle | 4,7 % [4,1 ; 5,3] | 6,3 % [5,7 ; 7,1] | 5,9 % [5,2 ; 6,6] | 7,0 % [6,3 ; 7,8] | 8,4 % [7,6 ; 9,3] |
| Cadreurs dépassés (des pas en cadrage) | 24,5 % [24,3 ; 24,7] | 19,0 % [18,8 ; 19,1] | 17,2 % [17,0 ; 17,3] | 17,0 % [16,8 ; 17,2] | 14,5 % [14,4 ; 14,7] |
| Allers-retours de désignation | 72,9 | 128,9 | 121,5 | 134,5 | 184,8 |
| Conduites choisies arrêtées par un corps (R155 ; compteur c) | 8,1 | 114,8 | **661,2** | 393,1 | **884,4** |
| (a) Options choisies par la suite | 0 | 0 | 0 | 0 | 1037,2 (dont 260,0 passes ; 13,3 % d'elles vers l'arrière) |
| (c) Conduites choisies (les 20 matchs) | 35 293 | 27 004 | 36 746 | 32 755 | 50 419 |
| (c) Conduites : perte prévue ; constatée | 13,8 % ; 1,4 % [1,3 ; 1,6] | 3,5 % ; 3,9 % [3,7 ; 4,1] | 2,4 % ; 2,7 % [2,5 ; 2,9] | 3,0 % ; 3,2 % [3,1 ; 3,4] | 2,2 % ; 2,4 % [2,3 ; 2,6] |
| (c) Tranche « aucune perte prévue » : constatée | sans objet | 1,0 % [0,9 ; 1,1] | 0,7 % [0,6 ; 0,8] | 0,9 % [0,8 ; 1,0] | 0,5 % [0,5 ; 0,6] |
| (c) Tranche 0,3 à 0,6 : prévue → constatée | 41,6 % → 5,9 % | 46,7 % → 37,4 % [35,0 ; 39,8] | 46,7 % → 38,3 % [35,9 ; 40,8] | 46,8 % → 35,4 % [33,2 ; 37,8] | 46,8 % → 39,4 % [37,3 ; 41,7] |
| (c) Tranche 0,6 et plus : prévue → constatée | 70,2 % → 14,0 % | 72,4 % → 68,6 % [62,9 ; 73,7] | 72,5 % → 69,4 % [63,4 ; 74,8] | 72,1 % → 67,9 % [62,4 ; 73,0] | 73,0 % → 67,6 % [62,2 ; 72,6] |
| (c) Parmi les pertes : un tacle était prévu ; au même pas ; par le défenseur prévu | sans objet | 75,8 % ; 73,0 % ; 84,9 % | 76,0 % ; 73,3 % ; 85,3 % | 74,7 % ; 71,8 % ; 83,5 % | 79,0 % ; 75,5 % ; 86,0 % |
| (c) Arrêts par un corps, les 20 matchs : prévus ; constatés | 0 ; 162 | 5 128 ; 2 296 | 16 203 ; 13 223 | 11 305 ; 7 861 | 22 061 ; 17 688 |
| (c) Attentes choisies ; perte prévue ; constatée | 8 644 ; 8,1 % ; 0,5 % | 34 345 ; 0,3 % ; 1,1 % [1,0 ; 1,3] | 33 150 ; 0,2 % ; 1,0 % | 34 277 ; 0,3 % ; 1,2 % | 32 041 ; 0,3 % ; 1,1 % [1,0 ; 1,3] |
| (e) Passes en boucle | 9,0 % | 8,1 % | 8,0 % | 8,3 % | 9,6 % |
| (f) Décisions du porteur ; lieux évalués | 3 569 ; 134 799 | 4 138 ; 157 102 | 4 535 ; 162 294 | 4 394 ; 163 508 | 5 206 ; 2 193 027 |
| Anomalies techniques (attendu 0) | 0 | 0 | 0 | 0 | 0 |
| Durée des 20 matchs (4 cœurs) | 47 s | 51 s | 54 s | 93 s | **11 min 43 s** |

**Scénario `base`** (deux équipes égales ; mêmes commandes avec `base` à la place de `differencie` ; graine 1 : `41a6.1293.25c2` pour `e3`, `949b.e551.ee6a` pour `e3,lot`) :

| Mesure | E3 | + R166, R167 (duel comme le moteur) | + R168, R169 | + R165 | + R164 (E4 réécrit) |
|---|---|---|---|---|---|
| Buts A / B | 15,7 / 15,0 | 9,5 / 11,0 | 8,2 / 8,9 | 11,0 / 10,0 | 15,1 / 15,6 |
| Tirs A / B | 64,3 / 63,3 | 41,9 / 42,9 | 43,6 / 45,5 | 46,4 / 42,9 | 36,3 / 36,0 |
| Tirs par possession arrivée, A | 0,96 | 0,86 | 0,91 | 0,92 | 0,71 |
| A : tirs à la première décision ; tir choisi à 12-18 m | 72,7 % ; 45,1 % | 68,7 % ; 32,7 % | 62,6 % ; 31,6 % | 61,7 % ; 29,1 % | 77,4 % ; 17,2 % |
| Passes de A | 616,0 | **286,2** | 281,2 | 293,9 | 318,3 |
| Passes vers l'avant ; latérales ; vers l'arrière | 73,0 % ; 23,8 % ; 3,2 % | 83,4 % ; 14,8 % ; 1,8 % | 85,1 % ; 13,5 % ; 1,4 % | 83,3 % ; 15,2 % ; 1,5 % | 72,2 % ; 19,8 % ; 8,0 % [7,5 ; 8,4] |
| Changements d'aile | 90,9 | 56,0 | 63,6 | 58,9 | 41,4 |
| Possession de A | 49,8 % | 49,9 % | 49,9 % | 49,8 % | 49,5 % |
| Passes par possession de A | 2,9 | 1,9 | 1,9 | 1,9 | 2,1 |
| Possessions de A finies par un tacle | 4,1 % [3,5 ; 4,7] | **11,7 %** [10,6 ; 12,9] | 10,7 % | 10,7 % | 14,3 % [13,1 ; 15,6] |
| Cadreurs dépassés | 40,3 % | 20,5 % | 21,6 % | 21,4 % | 18,9 % |
| Allers-retours de désignation | 81,4 | **354,7** | 339,7 | 345,0 | 358,4 |
| Conduites choisies arrêtées par un corps (compteur c) | 3,4 | 88,7 | 85,4 | 90,1 | 102,8 |
| (c) Conduites choisies ; perte prévue ; constatée | 37 320 ; 8,4 % ; 0,1 % | 62 380 ; 0,0 % ; 0,3 % [0,3 ; 0,4] | 61 637 ; 0,0 % ; 0,3 % | 60 788 ; 0,1 % ; 0,3 % | 63 138 ; 0,4 % ; 0,5 % [0,4 ; 0,5] |
| (c) Tranche 0,3 à 0,6 : prévue → constatée | 40,8 % → 0,9 % | 49,4 % → 24,4 % (11 sur 45) | 49,6 % → 20,0 % (7 sur 35) | 49,8 % → 25,0 % (14 sur 56) | **50,4 % → 15,1 %** [12,0 ; 18,7] (67 sur 445) |
| (c) Arrêts par un corps, les 20 matchs : prévus ; constatés | 0 ; 67 | **7 214 ; 1 773** | 7 119 ; 1 707 | 7 120 ; 1 801 | 7 951 ; 2 055 |
| (c) Attentes choisies ; perte prévue ; constatée | 6 236 ; 10,1 % ; 0,7 % | 18 508 ; 0,2 % ; 0,9 % | 17 488 ; 0,2 % ; 0,8 % | 18 725 ; 0,3 % ; 0,9 % | 20 067 ; 0,2 % ; 0,9 % [0,8 ; 1,1] |
| Anomalies techniques (attendu 0) | 0 | 0 | 0 | 0 | 0 |
| Durée des 20 matchs (4 cœurs) | 47 s | 58 s | 57 s | 79 s | 7 min 55 s |

### La reprise : le coût (réductions exactes C1 à C4 ; jamais d'approximation)

| | Avant la reprise (E4, duel d'avant) | Après (E4 réécrit) |
|---|---|---|
| Lot de 20 matchs différenciés, 4 cœurs | 33 min 14 s | **11 min 43 s** |
| Un match différencié, temps de calcul d'un cœur | 242 s | 146 s |
| `./simu match --graine 42` avec les six options | deux à trois minutes | 89 s |
| Décisions du porteur ; lieux évalués ; chances du même tir (par match) | (non relevé) ; 3 352 386 ; 2 973 439 | 5 206 ; 2 193 027 ; 1 370 291 |

**Le gain vient presque tout du jeu lui-même, pas des réductions** : le porteur conduit deux fois moins au ras de la défense, il y a donc moins de lieux et de chances de tir à calculer. Les réductions exactes demandées par la spécification sont codées et prouvées (même empreinte et mêmes notes sans aucune réduction : `ReductionsExactes_MemeEmpreinte`, `ReductionsExactes_Scenes`, `C4_ReductionExacte_Scenes`), mais leur effet est petit :

- **C1, la borne vraie** : la seule borne haute de la valeur d'un lieu qui s'écrit sans rien calculer est 1 (une chance de tir ne dépasse pas l'unité, la carte de fond ne dépasse pas `menace.max`). Elle écarte 84 041 passes de suite sur 2 091 768 par match (4 %). Une borne plus serrée de la chance de tir, visée par visée (hors cadre, trop haut, disque du gardien), existait déjà dans la fonction du tir et reçoit déjà le seuil de la passe : la refaire avant coûterait ce qu'elle épargne. **Aucune borne « presque vraie » n'a été écrite.**
- **C2, l'ordre des passes de suite** : de la plus prometteuse à la moins prometteuse (p × carte de fond − perte) ; à note égale, la passe que l'ordre d'origine donnait la première est gardée.
- **C3, la visée gagnante d'un lieu voisin lue la première** : sert pour 68 % des chances de tir ; les visées calculées en entier passent de 3,8 à 3,3 sur 81 par chance.
- **C4, le duel sans rien dérouler quand personne ne peut arriver à portée de tacle** : 2 698 duels prévus sur 31 083 par match (9 %).
- **C5 (les options d'une décision en parallèle) n'est pas faite** : un lot occupe déjà les quatre cœurs avec quatre matchs ; elle n'accélérerait qu'un match joué seul.

Le temps par fonction se relève avec le mot `chrono` à la fin de la commande du programme de mesure (le moteur n'a pas d'horloge, elle y est interdite : c'est ce programme qui lui en prête une, et elle ne nourrit que cette ligne hors journal ; l'empreinte est la même avec ou sans) :

```
Commande à copier : dotnet /tmp/mesure-possession/bin/mesure_valeur_de_la_possession/release/mesure_valeur_de_la_possession.dll jeu differencie 1 4 e3,lot chrono
Ce que tu dois voir : (après deux minutes et demie) « graine 1 : empreinte 5989.8dc3.b795 », puis, sous la ligne (f) du bloc, « Temps de calcul par match (chronomètre de mesure, temps propre de chaque partie, en secondes d'un cœur) : … »
Si tu vois autre chose : copie le message et donne-le au CEO. (Les secondes changent d'une machine à l'autre et d'une fois à l'autre, de 5 à 10 % ; les empreintes, jamais.)
```

| Temps propre par match (secondes d'un cœur ; graines 1 à 4) | Avant C1, C2, C3 | Après |
|---|---|---|
| Chance de tir d'un lieu (81 visées) | 77,3 | 74,1 (66,9 et 67,3 sur deux autres relevés) |
| Passes de suite (S_k : réussite et perte de chaque passe imaginée) | 42,8 | 43,3 |
| Valeur d'un lieu hors tir (V_0) | 13,5 | 13,9 |
| Π et Σ (la défense projetée) | 2,0 | 2,1 |
| Duel prévu (DP1 à DP5) | 1,4 | 1,3 |
| Reste de la décision du porteur ; reste du match | 3,5 ; 7,1 | 3,5 ; 7,5 |

**Ce que ces temps disent** : le gain de C1 à C3 n'est pas plus grand que l'écart d'un relevé à l'autre. Le coût est dans les 1,4 million de chances de tir par match (53 millionièmes de seconde chacune : la préparation des 27 colonnes de visée et le début de chaque visée, même écourtée) et dans les 2 millions de passes de suite. Le duel prévu « comme le moteur » ne coûte presque rien (1,3 s). Le lot de 20 graines est de nouveau utilisable (12 minutes) ; le choix « attendre ou baisser la profondeur » (À VALIDER D et G de la spécification) n'a pas eu à être fait, et `possession.passes_suivantes` n'a pas été touché.

### La reprise : ce que disent les écarts (des signaux pour `design-equilibrage`, `design-tactique` et `design-technique` ; rien n'a été réglé)

1. **Le duel prévu ne se trompe plus du simple au double là où il prévoit une perte** (scénario différencié) : 46,8 % prévu → 39,4 % constaté ; 73,0 % → 67,6 %. En moyenne : 2,2 % prévu, 2,4 % constaté. Quand le porteur perd le ballon, il avait prévu le tacle 79 fois sur 100, au bon pas 75 fois, par le bon défenseur 86 fois.
2. **Écart de plus du simple au double, tranche « aucune perte prévue »** : 0 prévu, 0,5 à 1,0 % constaté pour les conduites, 0,8 à 0,9 % pour les attentes. Pour l'attente, c'est l'essentiel des pertes : 0,3 % prévu en moyenne, 1,1 % constaté ; 262 des 365 pertes n'étaient pas prévues, et le tacleur n'est le défenseur prévu que 70 fois sur 100. Points sans source en cause : **PV-7** (le désigné change avant la décision suivante dans 20 à 30 % des conduites et 15 % des attentes : un autre arrive), **PV-5** (l'agressivité d'en face supposée nulle : un défenseur plus agressif tacle sous le seuil prévu), **PV-9** (un seul tacle lu).
3. **Écart de plus du simple au double sur `base`, tranche 0,3 à 0,6** : 50,4 % prévu → 15,1 % constaté (67 sur 445 ; 11 sur 45 dès la deuxième étape). Le tacle prévu n'a pas lieu. Points en cause : **PV-5** dans l'autre sens (des équipes moins agressives que supposé), **PV-7** (28 % de désignés changés). À regarder avant de conclure : l'échantillon est petit (0,7 % des conduites).
4. **Les arrêts par un corps sont prévus de 2 à 4 fois trop souvent** : 5 128 prévus pour 2 296 constatés à la deuxième étape du scénario différencié, 7 214 pour 1 773 sur `base`. Point en cause : **PV-11** (les autres défenseurs sont placés par Π, pas par leur vraie décision). Lecture de la spécification à relire avec `design-tactique` : la prévision d'une conduite s'arrête au corps qui la bloque (DP2), donc le tacle qui suit l'arrêt n'est jamais prévu.
5. **Le porteur attend quatre fois plus** dès que le duel est lu comme le moteur (8 644 → 34 345 attentes) et tire moins (121,5 → 71,3 tirs de A) ; sur `base`, les passes tombent de moitié (616 → 286) et les possessions finies par un tacle triplent (4,1 % → 11,7 %). Le compteur (c) n'explique pas ces tacles (0,3 % des conduites, 0,9 % des attentes) : ils viennent d'ailleurs (après un arrêt par un corps, ou après la décision suivante). À diagnostiquer avant tout code.
6. **R164 est l'étape qui fait remonter les buts** (29,7 → 48,3 pour A) **et les tirs à bout portant** (335 → 656 à moins de 6 m), sans plus de tirs (62,8 → 64,7) : les tirs sont pris de plus près. Elle fait aussi ce qu'on attendait d'elle : passes vers l'arrière 4,7 % → 7,0 % (8,0 % sur `base`), passes 540 → 592, tir à 12-18 m 13,0 % → 4,5 %. Sur `base`, les buts reviennent au niveau de E3 (15,1 contre 15,7) avec presque deux fois moins de tirs.
7. **Les conduites arrêtées par un corps montent de 8 à 884 par match** (661 dès R168 et R169). Le porteur conduit dans un défenseur qu'il a pourtant prévu (17 287 des 17 688 arrêts constatés étaient prévus) : s'arrêter contre un corps ne lui coûte rien dans sa note (aucune perte prévue). Aucune source ne dit ce que cela devrait coûter : à confier à `design-tactique`.
8. **Le ballon repris après un tir non marqué** : 5,3 % [3,5 ; 8,0] (11,5 % en E3 ; `tir.part_reprise` dit 15 %).

**Les tests** : `tests/Match.Agents.Decision/TestsDeLaValeurDeLaPossession.cs` (les empreintes d'avant, lot éteint ; chaque interrupteur ; les deux réglages et leurs refus ; R164 sur S110 et ses variantes, V ≥ V0, `possession.passes_suivantes` = 0 au bit près de R164 éteinte, aucun tirage nouveau ; R165 : la chance du lieu du porteur est celle de son tir, au bit près, sur cinq scènes ; le duel prévu aux nombres de S112 et S113, R83 au bit près à la photo de contact, ses tests de sens ; R168 aux nombres de S114 ; R169 : jamais `tir` ; l'ablation de S111 ; le miroir des deux équipes ; les réductions exactes : mêmes notes et même empreinte avec et sans ; le refus de l'option sans les chantiers 1 à 4 et les corrections, avec la commande entière, et son acceptation par `match`, `rejouer` et `lot --differencie` ; le bloc de compteurs). Les 20 scènes sont aussi dans les trois listes de situations (`TestsDesSituations`, `TestsDeNettoyer`, `TestsDuBallonJoue`, avec leur empreinte). **La reprise** : `tests/Match.Agents.Decision/TestsDuDuelPrevuCommeLeMoteur.cs` (l'interrupteur, seul et dans le groupe, sans effet sans R166 ni R167 ; S117 aux nombres de la spécification, et l'ancien duel interrupteur éteint ; **« prévision = journal du moteur »** : sur sept scènes, chaque option qui garde le ballon est prévue puis jouée par le moteur en geste imposé, et le porteur, le défenseur, le pas du tacle, la chance du duel et le point d'arrêt par un corps sont comparés au dernier chiffre, sur 5 pas puis jusqu'au bout de la conduite avec `decision.periode` portée à 20 dans une copie des réglages ; R8 appelée par la Décision donne le dernier chiffre de la Physique sur 3 000 cas ; le compteur (c) sur S117 ; la réduction C4 : mêmes notes et même empreinte avec et sans, sur six scènes et sur le cas où elle sert ; la portée du dribble lue comme la Physique). Les réductions C1, C3 et C4 sont aussi prouvées sur un match (`ReductionsExactes_MemeEmpreinte` : même empreinte sans aucune réduction). Les trois scènes S117 sont dans les trois listes de situations.

## Les contacts et les duels (chantier 5 : R170 à R173, 2026-12-21 : codé, éteint par défaut)

Spécification : `specs/moteur-de-match/10-chantier-5-contacts-et-duels.md`. Quatre règles de la Physique, **un interrupteur chacune, toutes éteintes dans le jeu**. **Aucune valeur de réglage nouvelle** (270 alors, 271 depuis le lot 12, 272 depuis le lot 14b, 280 depuis le lot 15) : seuls les textes « mécanisme » de `ballon.hauteur_tete`, `faute.base` et `faute.part_dos` disent leur nouvel emploi.

| Règle (nom dans `regles_allumees`) | Ce qu'elle fait |
|---|---|
| R170 (`tete_a_sa_portee`) | Chacun joue de la tête un ballon **à sa portée** : sa fenêtre de tête va du pied (`ballon.hauteur_pied`) à H = le plus petit de `ballon.hauteur_tete` (2,60 m) et de sa portée de tête (la formule du duel aérien, R85 : taille, détente, timing ; 2,10 m pour un joueur de 1,80 m aux attributs de 50). Éteinte : 2,60 m pour tous. Un duel aérien demande un joueur de chaque équipe dans le rayon **et** dans sa propre fenêtre |
| R171 (`premier_contact_dispute`) | Au premier pas d'un ballon aérien disputé, celui des deux envoyés qui aurait le ballon le plus tard va au point où l'autre le touchera d'abord, s'il peut y être à temps, à `duel_aerien.rayon` ÷ sa vitesse maximale près (0,214 s à 7 m/s). Éteinte : chacun va à son propre point |
| R172 (`faute_sur_dribble`) | Un dribble sans tacle peut finir en faute du défenseur dribblé : l'arbitre tire d'abord (flux « arbitre »), chance `faute.base` (0,10), plus `faute.part_dos` (0,15) si le défenseur est dans le dos. **Un tirage de plus par dribble seul.** Éteinte : l'arbitre ne tire pas |
| R173 (`faute_aerienne`) | Un duel aérien peut finir en faute : après le tirage du gagnant, l'arbitre tire, chance `faute.base` (0,10) ; le **perdant** est fautif. Lignes `duel`, la frappe en cours, `faute`, `ballon_mort` ; aucune ligne `tete`. **Un tirage de plus par duel aérien.** Éteinte : l'arbitre ne tire pas |

**Éteint dans le jeu** (vérifié le 2026-12-21, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; `--avec-fermeture-des-lignes` `abde.a9d4.c182` ; les chantiers 1 à 4 ensemble `c76d.2df9.9e10` ; avec `--avec-corrections-du-diagnostic` `fa94.50ba.c2cc` ; avec `--avec-valeur-de-la-possession` en plus `a1e5.bfaf.ff72`.

**Pour l'allumer** : dans une situation, la clé `regles_allumees` accepte les quatre noms du tableau ; dans `./simu match`, `./simu rejouer` et `./simu lot --differencie`, l'option `--avec-contacts-et-duels` allume les quatre, **toujours avec les quatre options des chantiers 1 à 4** (sinon elle est refusée, et le message donne la commande entière à écrire) ; dans les tests, `MoteurAgents.AvecContactsEtDuels` (les quatre) ou `AvecTeteASaPortee`, `AvecPremierContactDispute`, `AvecFauteSurDribble`, `AvecFauteAerienne` (une à une).

```
Commande à copier : ./simu match --graine 42 --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-contacts-et-duels
Ce que tu dois voir : Match joué : 42848 pas simulés, 5370 événements.
                      Empreinte : e78e.95e7.0e18
                      Contacts et duels (R170 à R173) allumés par l'option --avec-contacts-et-duels : éteints dans le jeu, l'empreinte n'est pas celle du jeu.
                      tout en bas, le bloc « Contacts et duels (R170 à R173 ; compteurs hors journal, des signaux, jamais des cibles) : les quatre règles allumées. », quatre lignes (a), (b), (c), (d) (la ligne (c) a une ligne de suite, le lieu des fautes), puis « Règles allumées : R170, R171, R172, R173. »
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Graine 18, mêmes options : `6764.3252.7f1c`. Avec `--avec-corrections-du-diagnostic` en plus : `5b4a.867a.8d41` (42) et `dbf8.fc97.af2d` (18) ; avec `--avec-valeur-de-la-possession` encore en plus : `b011.9de0.71f5` (42 ; 1 min 39 s). `./simu rejouer --graine 42 --sans-ouvrir` suivi des cinq mêmes options répond `Identique au journal enregistré : OUI`. Le refus, à essayer : `./simu match --graine 42 --avec-contacts-et-duels` répond `ERREUR : L'option --avec-contacts-et-duels exige aussi les options des chantiers 1 à 4 : ses règles (R170 à R173 : la tête à sa portée, le premier contact disputé, la faute sur un dribble, la faute dans un duel aérien) se jugent sur le moteur de ces chantiers.`, puis `Il manque : --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective.` et la commande entière à écrire. Dans un lot ordinaire (`./simu lot --matchs 20 --avec-contacts-et-duels`) : `ERREUR : L'option --avec-contacts-et-duels ne s'emploie, dans un lot, qu'avec --differencie : le lot ordinaire juge le jeu tel qu'il est réglé, ces règles y sont éteintes.`, puis `Ajoute --differencie.` et la commande entière.

### Les compteurs

`./simu match` (moteur à agents) et `./simu lot --differencie` affichent le bloc « Contacts et duels (R170 à R173 ; …) », **chantier éteint aussi** (il dit alors `chantier éteint (par défaut), mêmes mesures.` et finit, dans `match`, par `Pour allumer le chantier : …` et les cinq options) : on compare ainsi le jeu d'avant et le jeu d'après avec les mêmes mesures. Hors journal : ils ne changent aucune empreinte. Le match 42 du jeu (rien d'allumé) :

```
Contacts et duels (R170 à R173 ; compteurs hors journal, des signaux, jamais des cibles) : chantier éteint (par défaut), mêmes mesures.
  (a) Têtes jouées : 68,0 par match, dont sans duel : 89,7 % [80,2 ; 94,9] (61 sur 68) ; hauteur moyenne du ballon à la tête : 2,11 m. Vols où la portée d'un joueur refuse un contact que la fenêtre commune donnait (R170) : 0,0 par match.
  (b) Vols disputés (un envoyé par équipe, comptés à leur premier pas) : 142,0 par match ; envoyés portés au point du premier contact (R171) : 0,0 par match, dont pris ensuite dans un duel aérien : sans objet (0 cas).
  (c) Fautes : 2,0 par match (1,0 de A, 1,0 de B) ; par type : sur un tacle (R82) : 2,0 ; sur un dribble seul (R172) : 0,0 ; dans un duel aérien (R173) : 0,0. Duels au sol avec un tacle : 19,0 par match ; dribbles seuls : 4,0 par match.
      Lieu de la faute, vu de l'équipe du fautif : son tiers défensif 50,0 % [9,5 ; 90,5] (1 sur 2), le tiers du milieu 0,0 % [0,0 ; 65,8] (0 sur 2), son tiers offensif 50,0 % [9,5 ; 90,5] (1 sur 2) ; dans sa propre surface (coup franc ramené sur la limite, aucun penalty) : 1,0 par match.
  (d) Duels aériens : 7,0 par match, gagnés par A : 71,4 % [35,9 ; 91,8] (5 sur 7), par B : 28,6 % [8,2 ; 64,1] (2 sur 7).
  Pour allumer le chantier : --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-contacts-et-duels
```

Le lieu d'une faute se lit du côté du fautif : un tiers = un tiers de la longueur du terrain, une faute pile sur une limite de tiers va au « milieu ». Le coût, compteur (e) de la spécification, est la durée affichée par le lot (voir les mesures plus bas).

### Les 22 situations S118 à S121

Écrites par `python3 specs/moteur-de-match/calculs/ecrire_situations_s118_s121.py`, lancé depuis la racine du dépôt (on doit lire, en dernière ligne, `22 situations écrites`) ; leurs textes sont dans `specs/moteur-de-match/calculs/textes_situations_s118_s121.json`. Toutes durent 30 pas, chantiers 1 à 4 allumés, attributs à 50 et taille 180 sauf mention.

```
Commande à copier : ./simu situation s118 --graine 1 --sans-ouvrir
Ce que tu dois voir : Situation jouée : 30 pas simulés, 6 événements.
                      Empreinte : 9072.407c.28ef
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Pour regarder la scène, enlève `--sans-ouvrir` : la page s'ouvre dans le navigateur. Même commande pour les autres noms.

| Situation | Empreinte (graine 1) | Ce qu'on voit |
|---|---|---|
| `s118` | `9072.407c.28ef` | R170 allumée. Un long ballon descend sur A9, seul. Tête de A9 au pas 9, à **2,10 m**, sa portée, au point (38,92 ; 0) |
| `s118-sans-regle` | `cd72.02fd.26df` | R170 éteinte : la tête à **2,60 m**, au point (38,33 ; 0), 50 cm plus haut que sa tête ne monte |
| `s118-grand` | `53db.bdcc.7e9f` | A9 de 1,95 m, détente 80 : portée 2,43 m. Tête à 2,43 m au point (38,53 ; 0) : plus haut, donc plus tôt |
| `s118-petit` | `399e.b3ed.31cb` | A9 de 1,65 m, détente 20 : portée 1,77 m. Tête au pas 10, à 1,77 m, au point (39,29 ; 0) : plus bas, donc plus tard |
| `s118-tous-grands`, `s118-tous-grands-sans-regle` | `cd72.02fd.26df` les deux | Test exact : portées de 2,60 m, la règle allumée donne le journal de la règle éteinte, au bit près |
| `s119` | `d0f3.7db7.2a76` | R171 allumée (et R170). A9 est sous le ballon, premier contact prévu en (34,8 ; 0) au pas 4. B4 y serait en 0,555 s, dans la tolérance (0,614 s) : dès le pas 1 sa cible est **(34,8 ; 0)**, il court vers A9. Tête de A9 au pas 4, sans duel (B4 est encore à près de 2 m) |
| `s119-sans-regle` | `0b0b.5c0a.2d00` | R171 éteinte : la cible de B4 est (36 ; 0), son propre point, derrière A9 |
| `s119-trop-loin`, `s119-trop-loin-sans-regle` | `2b01.1458.cdcb` les deux | B4 à 1,06 s du premier contact, hors tolérance : il va au point de chute (39,53 ; 0), règle allumée ou non |
| `s119-miroir` | `acde.d54d.1d8d` | La même scène jouée par B dans l'autre sens : mêmes pas, mêmes cibles en miroir |
| `s120` | `422f.8bd7.a421` | R172 allumée. A7 dribble B6, de face, sans tacle ; tirages imposés (arbitre 0,05 ; duel 0,70). 0,05 < 0,10 : **faute de B6**, coup franc pour A en (70 ; 0) |
| `s120-pas-de-faute` | `b1d6.d1c1.49a6` | Tirages (0,50 ; 0,70) : pas de faute ; 0,70 ≥ 0,65, B6 est éliminé |
| `s120-sans-regle` | `f189.7d66.7d6d` | R172 éteinte, un seul tirage (0,05), celui du duel : B6 gagne le ballon, l'arbitre ne tire pas |
| `s120-de-dos` | `0f29.7d3f.c438` | B6 dans le dos : chance de faute 0,25. Tirages (0,20 ; 0,70) : faute |
| `s120-de-face` | `b1d6.d1c1.49a6` | Les mêmes tirages, B6 de face : 0,20 ≥ 0,10, pas de faute (même empreinte que `s120-pas-de-faute` : le même journal) |
| `s120-il-arrive` | `27ca.f46c.e208` | L'autre bouge : B6 arrive à 3 m/s. Sa chance au duel monte à 0,725, la chance de faute reste 0,10. Tirages (0,10 ; 0,70) : pas de faute, B6 gagne le ballon |
| `s120-surface` | `60d1.1e85.f10c` | La faute dans la surface de B : aucun penalty, le coup franc est ramené sur la limite, en (88,5 ; 5) |
| `s121` | `774f.f791.b0e7` | R173 allumée (et R170). A9 et B4 sous le ballon : duel aérien au pas 9 ; tirages imposés (duel 0,30 ; arbitre 0,05). A9 gagne, **B4, le perdant, est fautif** ; lignes `duel`, `passe` (reçue), `faute`, `ballon_mort`, aucune `tete` ; coup franc pour A en (38,92 ; 0) |
| `s121-pas-de-faute`, `s121-sans-regle` | `3982.fb58.fbf3` les deux | Arbitre 0,50, ou règle éteinte : la tête de A9, duel gagné, à 2,10 m |
| `s121-dans-sa-surface` | `a61b.2d35.0fe8` | Le duel dans la surface de A, gagné par B9 : A4 fautif au point (12,17 ; 0) ; aucun penalty, coup franc de B ramené en (16,5 ; 0) |

**Une scène ajustée, aucune valeur touchée.** Dans la spécification, le B4 de S118 part de (44 ; 6). De là, la règle R57 (qui estime toujours la course d'un joueur comme s'il partait arrêté) cesse de l'envoyer au pas 7 : le ballon n'est plus « disputé » et A9 le contrôle du pied, sans tête. La scène ne montrait pas son constat : B4 part maintenant de (45 ; 3,5). Deux nombres de la spécification précisés par le moteur : dans `s121-dans-sa-surface` le contact est en (12,17 ; 0) (la spécification écrit (12 ; 0), le point de la découpe) ; dans `s120-il-arrive` les tirages sont (0,10 ; 0,70), pour montrer à la fois que la chance de faute reste 0,10 et que la chance au duel monte à 0,725.

**Trois ajouts au format d'une situation** (décrits dans `specs/modele-de-donnees.md`, §4.7 ; **à valider par Raphaël**) : la clé `frappe_en_cours` (un ballon déjà en vol au pas 0 est la passe d'un joueur pour un autre), la clé `tirages_du_premier_duel_aerien` (tirage du gagnant, de l'arbitre, de la tête), et les deux tirages d'un `DRIBBLER` imposé quand R172 est allumée (arbitre, puis duel).

### Ce que mesurent les lots (20 graines, différencié ; 10 graines, `base`)

**Avec la commande `./simu lot`**, chantiers 1 à 4 et corrections du diagnostic (sans R161), sans la valeur de la possession (un lot : 45 s) :

```
Commande à copier : ./simu lot --matchs 20 --differencie --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-contacts-et-duels
Ce que tu dois voir : dans la section 7, « Fautes par match : moyenne 16,0 » et « Duels aériens par match : moyenne 2,5 » ;
                      sous la section 8, le bloc « Contacts et duels (R170 à R173 ; …) : les quatre règles allumées. » dont la ligne (c) commence par « Fautes : 16,0 par match (10,5 de A, 5,6 de B) ; par type : sur un tacle (R82) : 10,2 ; sur un dribble seul (R172) : 5,6 ; dans un duel aérien (R173) : 0,2. » ;
                      à la fin, « Contrôle du code : anomalies techniques 0, attendu 0. CORRECT »
Si tu vois autre chose : copie le message et donne-le au CEO.
```

| Par match (20 graines) | Sans l'option | Avec `--avec-contacts-et-duels` |
|---|---|---|
| Buts de A ; de B | 33,7 (écart-type 5,6) ; 2,3 | 38,3 (écart-type 6,3) ; 2,7 |
| Tirs de A ; de B | 121,5 ; 14,0 | 124,6 ; 14,6 |
| Possession de A | 43,7 % | 43,0 % |
| Fautes (tacle ; dribble ; aérienne) | 10,0 (10,0 ; 0 ; 0) | 16,0 (10,2 ; 5,6 ; 0,2) |
| Fautes de A ; de B ; dans la surface du fautif | 9,5 ; 0,5 ; 0,6 | 10,5 ; 5,6 ; 3,0 |
| Duels aériens | 18,2 | **2,5** |
| Têtes ; dont sans duel | 119,6 ; 84,8 % | 111,5 ; 98,0 % |
| Hauteur moyenne du ballon à la tête | 2,26 m | 2,00 m |
| Envoyés portés au premier contact (R171) ; dont en duel | 0 | 25,4 ; 0,8 % (4 sur 508) |
| Durée du lot | 46 s | 42 s |

**Avec la valeur de la possession sans R164** (R165 à R169 ; la commande `./simu lot` ne sait pas séparer R164, le programme de mesure `specs/moteur-de-match/calculs/mesure_valeur_de_la_possession/` le fait ; son en-tête dit comment le lancer ; liste de règles `e3,+166,+167,+dp,+168,+169,+165`, puis la même suivie de `,c5`) :

| Par match | Différencié, 20 graines : sans | avec | `base`, 10 graines : sans | avec |
|---|---|---|---|---|
| Buts de A ; de B | 29,7 ; 1,7 | 29,9 ; 2,1 | 10,5 ; 10,0 | 11,6 ; 10,7 |
| Tirs de A ; de B | 62,8 ; 9,4 | 64,9 ; 10,3 | 47,0 ; 44,6 | 44,7 ; 43,4 |
| Possession de A | 48,4 % | 48,3 % | 49,7 % | 50,1 % |
| Fautes (tacle ; dribble ; aérienne) | 26,5 (26,5 ; 0 ; 0) | 30,8 (25,3 ; 5,3 ; 0,2) | 5,9 (5,9 ; 0 ; 0) | 13,2 (4,5 ; 3,7 ; 5,0) |
| Fautes de A ; de B | 25,7 ; 0,8 | 24,2 ; 6,6 | 2,8 ; 3,1 | 6,6 ; 6,6 |
| Duels aériens gagnés par A | 96,6 % (368 sur 381) | 89,7 % (61 sur 68) | 54,3 % (150 sur 276) | 47,5 % (207 sur 436) |
| Fautes dans la surface du fautif | 0,4 | 2,7 | 0,6 | 0,7 |
| Duels aériens | 19,1 | **3,4** | 27,6 | **43,6** |
| Têtes ; dont sans duel | 120,0 ; 84,1 % | 115,0 ; 97,2 % | 167,7 ; 83,5 % | 166,7 ; 76,8 % |
| Hauteur moyenne du ballon à la tête | 2,36 m | 2,08 m | 2,29 m | 1,92 m |
| Envoyés portés au premier contact ; dont en duel | 0 | 30,8 ; 1,0 % (6 sur 616) | 0 | 38,9 ; 28,8 % (112 sur 389) |
| Durée du lot | 86 s | 83 s | 56 s | 58 s |

Les ablations (différencié, 20 graines, les quatre règles moins une) :

| Par match | Sans R170 | Sans R171 | Sans R172 | Sans R173 |
|---|---|---|---|---|
| Buts de A ; de B | 31,7 ; 2,3 | 30,0 ; 2,3 | 30,3 ; 2,3 | 33,0 (écart-type 7,1) ; 2,2 |
| Tirs de A ; de B | 65,2 ; 8,8 | 62,9 ; 9,4 | 63,5 ; 11,0 | 66,2 ; 9,2 |
| Possession de A | 48,5 % | 48,4 % | 48,1 % | 47,2 % |
| Fautes (tacle ; dribble ; aérienne) | 33,7 (27,3 ; 4,0 ; 2,4) | 32,4 (26,7 ; 5,3 ; 0,5) | 27,4 (27,2 ; 0 ; 0,3) | 32,5 (26,9 ; 5,7 ; 0) |
| Fautes de B ; dans la surface du fautif | 7,6 ; 2,8 | 6,6 ; 2,6 | 1,3 ; 0,6 | 6,6 ; 3,0 |
| Duels aériens | **22,3** | 3,4 | 3,2 | 3,8 |
| Têtes ; dont sans duel | 117,3 ; 83,0 % | 109,6 ; 97,4 % | 113,7 ; 97,4 % | 113,7 ; 96,7 % |
| Hauteur moyenne du ballon à la tête | 2,34 m | 2,06 m | 2,09 m | 2,06 m |
| Envoyés portés au premier contact ; dont en duel | 20,4 ; 17,4 % (71 sur 407) | 0 | 32,2 ; 0,6 % (4 sur 644) | 31,3 ; 1,1 % (7 sur 625) |
| Durée du lot | 87 s | 92 s | 84 s | 91 s |

Anomalies techniques : 0 partout. **Coût : aucun qu'on puisse mesurer** (42 à 46 s et 83 à 92 s par lot de 20, 56 à 58 s pour 10 matchs de `base` ; un match seul, 13,6 s).

### Ce que disent les écarts (des signaux ; rien n'a été réglé)

1. **Défaut principal : R170 fait presque disparaître les duels aériens quand les portées diffèrent.** Scénario différencié : 19,1 → 3,4 duels aériens par match (22,3 sans R170, les trois autres allumées) ; sur `base`, où tous ont la même portée, ils montent (27,6 → 43,6). La cause est dans la lettre de la règle (point 2) : le duel a lieu au premier point où un joueur **de chaque équipe** a le ballon dans sa fenêtre, et la tête seule au premier point où un envoyé l'a dans la sienne ; celui qui monte le plus haut touche donc le ballon seul, avant qu'il ne descende à la portée de l'autre, même si l'autre est contre lui. R171 amène bien l'autre envoyé au contact (30,8 par match), mais il n'y trouve un duel que 1 fois sur 100 (17 fois sur 100 sans R170). Point sans source en cause : **C5-1** (la portée du duel, faite pour comparer deux joueurs, sert aussi de hauteur de contact). À confier à la conception : dire quand deux joueurs dans le rayon se disputent un ballon que l'un seul peut encore atteindre.
2. **Fiche 03, après coup** (24 à 31 duels aériens par match, 48 à 52 % gagnés par équipe, 10,7 à 13 fautes par équipe) : `base` passe de 27,6 à 43,6 duels aériens et de 5,9 à 13,2 fautes pour les deux équipes ; le différencié tombe à 3,4 duels. Écarts notés pour 2.6, rien n'a été réglé.
3. **Des fautes dans la surface sans penalty** : 2,7 à 3,0 par match dans le différencié (0,4 à 0,6 avant) ; elles viennent de R172 (0,6 sans elle, les trois autres allumées) et vont avec les fautes de B, l'équipe qui défend bas (0,8 → 6,6 par match). Le coup franc est ramené sur la limite (point B de la spécification, à valider par Raphaël).
4. **Les buts de A** montent de 33,7 à 38,3 dans le lot de la commande (écart-type 6, 20 graines) et restent à 29,7 → 29,9 avec la valeur de la possession : **pas d'écart à affirmer sans 200 graines.**
5. **R57 estime la course départ arrêté** (comportement d'avant, vu en écrivant S118) : un adversaire qui court déjà vers le point de chute peut cesser d'être « envoyé » en plein vol ; le ballon n'est alors plus disputé et se contrôle du pied, sans tête.
6. **La Décision ne sait rien de R172** : le porteur ne compte pas le coup franc qu'un dribble peut lui valoir (signal pour `tech-moteur-ia` et la conception).
7. Lectures de la Technique, à valider : dans une faute aérienne (R173), le ballon est noté touché par la victime (ligne de la frappe et `ballon_mort`) ; le tir contré (R55) lit toujours `ballon.hauteur_tete` (la spécification ne cite que R108, R85 et R109).

**Les tests** : `tests/Match.Agents/TestsDesContactsEtDuelsChantier5.cs` (30 tests : les interrupteurs et leurs noms ; R170 sur S118 et ses variantes, le test exact, « un plus grand ne touche jamais plus tard », la fenêtre vide ; R171 sur S119, la limite de la tolérance, le miroir ; R172 sur S120 et ses variantes, l'ordre des tirages ; R173 sur S121, la surface, l'ordre des tirages, le duel sans frappe en cours ; la lecture des trois ajouts au format et leurs refus ; les compteurs ; chaque interrupteur seul sur un match ; les commandes et leurs refus) et `tests/Match.Agents/TestsDuBallonJoue.cs` (les 22 empreintes des situations).

## Le jeu ouvert (lot du 2026-12-22 : R174 à R185 ; dix règles codées, éteintes par défaut ; R178 codée le 2026-12-23 par le lot 15, R185 réservée)

Spécification : `specs/moteur-de-match/11-lot-jeu-ouvert.md` (elle répond à l'audit `memoire/seances/2026-12-22-audit-2/qualite-realisme.md`). Dix règles, **un interrupteur chacune, toutes éteintes dans le jeu**. **Aucune valeur de réglage nouvelle** (270 alors, 271 depuis le lot 12, 272 depuis le lot 14b, 280 depuis le lot 15), **aucun tirage nouveau**. R178 (la tête au but) et R185 (le tir en première touche) **ne sont pas codées** : elles attendent les réponses de la Recherche (questions 1 et 2 de la spécification) ; leur nom et leur interrupteur existent, et les allumer est **refusé en clair**.

| Règle (nom dans `regles_allumees`) | Ce qu'elle fait | Où |
|---|---|---|
| R174 (`reception_disputee`) | Recevoir n'est pas garder : pour chaque joueur qui reçoit, le porteur déroule un « duel d'accueil » (le duel prévu, depuis la défense projetée, le receveur posé au lieu de réception) et en tire deux chances de garder : g0 (tacle prévu pendant le contrôle) et g1 (avant sa première décision). Tirer ou partir ne demande que g0, garder demande g1. Sans effet sans R141 et le duel prévu « comme le moteur » | Décision |
| R175 (`espace_qui_vaut`) | Une course libre vaut le terrain gagné : la plus grande de la chance de tir et du fond de son point d'arrêt (elle valait 0 au-delà de `tir.distance_max`) ; sur l'aile, une seconde course est lue le long de la touche (composante `course_aile`) | Décision |
| R176 (`suite_du_choc`) | Quand la prévision d'une conduite finit contre un corps, elle continue `decision.periode` pas, porteur arrêté : le tacle trouvé là est la perte de la conduite | Décision |
| R177 (`centre_vers_un_partenaire`) | Le centre vise un partenaire dans la surface : réussite = vol × premier contact (la chance du duel aérien de la Physique, au bit près) ; aucun partenaire dans la surface : pas d'option centre | Décision |
| R178 (`tete_au_but`) | La tête au but. **Codée le 2026-12-23 par le lot 15 (R206)**, avec deux valeurs provisoires ; `--avec-jeu-ouvert` seule ne l'allume pas, `--avec-lot-15` l'allume | voir « Le lot 15 » |
| R179 (`appels_dans_la_surface`) | Porteur sur l'aile dans le dernier tiers : trois joueurs (les plus rapides à y être, hors ligne défensive) courent au premier poteau, au point de penalty et au second poteau, sans dépasser la ligne de hors-jeu ; motif `appel_surface` | Décision |
| R180 (`retard_qui_ralentit`) | Le désigné qui retarde, non dépassé, à `approche.distance` ou moins d'un porteur qui vient sur lui, a son allure plafonnée à `placement.allure_base` | Décision |
| R181 (`suivant_qui_sort`) | Un porteur que personne ne tient (aucun désigné, ou désigné dépassé) : le joueur non dépassé le mieux placé sort, sans rayon de sortie (hors ligne d'abord) ; un joueur à `tacle.distance` du porteur prend le relais d'un désigné plus loin | Décision |
| R182 (`tacle_sur_la_situation`) | Le défenseur décide de tacler sur la chance de la situation (angle, vitesse), sans les attributs ; l'issue du duel garde les attributs | Décision |
| R183 (`faute_du_retard`) | La chance de faute est multipliée par ρ = (1 − Pdef) / (1 − chance de la situation) : le dominé fait plus de fautes, le dominant moins ; attributs égaux : rien ne change | Physique, et duel prévu |
| R184 (`dernier_qui_engage`) | Le désigné qui est le dernier défenseur, à `tacle.distance` ou moins, tacle sans condition de seuil | Décision |
| R185 (`premiere_touche`) | **Réservée, refusée** : le tir en première touche (question 2 de la Recherche) | — |

Modules touchés hors de la Décision : la Physique (`DuelsAuSol.cs`, `ContactsEtDuels.cs` pour ρ ; `JeuDeTete.cs`, qui lit maintenant la chance du duel aérien dans `Match.Agents.Etat/ChanceDuDuelAerien.cs`, le seul exemplaire, lu aussi par R177), l'État (`ChanceDuDuelAuSol.cs` : la chance de la situation et ρ), les Données, la Commande et le Lot (l'option, les noms, le bloc de compteurs).

**Pour l'allumer** : dans une situation, la clé `regles_allumees` accepte les dix noms codés ; dans `./simu match`, `./simu rejouer` et `./simu lot --differencie`, l'option `--avec-jeu-ouvert` allume les dix, **toujours avec les sept options d'avant** (chantiers 1 à 5, corrections, valeur de la possession ; sinon elle est refusée, et le message donne la commande entière à écrire) ; dans les tests, `MoteurAgents.AvecJeuOuvert` (les dix) ou une propriété par règle (`AvecReceptionDisputee`, `AvecEspaceQuiVaut`, `AvecSuiteDuChoc`, `AvecCentreVersUnPartenaire`, `AvecAppelsDansLaSurface`, `AvecRetardQuiRalentit`, `AvecSuivantQuiSort`, `AvecTacleSurLaSituation`, `AvecFauteDuRetard`, `AvecDernierQuiEngage`). **Dans un lot ordinaire (`./simu lot` sans `--differencie`) l'option n'existe pas** : ce lot refuse par construction toutes les options `--avec-…` (des tests le gardent) ; les mesures sur `base` passent par le programme de mesure (plus bas).

**Éteint dans le jeu** (vérifié le 2026-12-22, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; `--avec-fermeture-des-lignes` `abde.a9d4.c182` ; les chantiers 1 à 4 ensemble `c76d.2df9.9e10` ; avec `--avec-corrections-du-diagnostic` `fa94.50ba.c2cc` ; avec `--avec-contacts-et-duels` (sans les corrections) `e78e.95e7.0e18` ; avec `--avec-valeur-de-la-possession` `a1e5.bfaf.ff72` ; tout ce qui précède le lot `b011.9de0.71f5`.

```
Commande à copier : ./simu match --graine 42 --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert
Ce que tu dois voir : Match joué : 39496 pas simulés, 4130 événements.
                      Empreinte : a9e4.05d9.376f
                      Jeu ouvert (R174 à R177, R179 à R184 ; R178, la tête au but, s'allume avec le lot 15 ; R185 pas encore codée) allumé par l'option --avec-jeu-ouvert : éteint dans le jeu, l'empreinte n'est pas celle du jeu.
                      tout en bas, le bloc « Jeu ouvert (R174 à R185 ; compteurs hors journal, des signaux, jamais des cibles) : règles allumées : R174, … », une ligne par règle codée, puis « Règles allumées : R174, R175, R176, R177, R179, R180, R181, R182, R183, R184. »
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Le match prend **3 min 10 s** (1 min 39 s sans l'option). Graine 18, mêmes options : `0e36.74e6.4277` (38475 pas, 3886 événements). `./simu rejouer --graine 42 --sans-ouvrir` suivi des huit mêmes options répond `Identique au journal enregistré : OUI`. Le refus, à essayer : `./simu match --graine 42 --avec-jeu-ouvert` répond `ERREUR : L'option --avec-jeu-ouvert exige aussi les options des chantiers 1 à 5, des corrections du diagnostic et de la valeur de la possession […]`, puis `Il manque : …` et `Commande entière à écrire : …`. Dans un lot : `./simu lot --matchs 1 --differencie` suivi des huit options écrit le même bloc et range son rapport dans un dossier dont le nom finit par `-jeu-ouvert-graines-1-a-1` ; sans `--differencie`, l'option est refusée (`ne s'emploie, dans un lot, qu'avec --differencie`).

Quand aucune règle du lot n'est allumée, `./simu match` n'écrit pas le bloc « Jeu ouvert » (les blocs des autres chantiers gardent leur forme).

### Les compteurs (bloc « Jeu ouvert », hors journal ; clés `jeu_ouvert.*` dans un lot)

Une ligne par règle : R174, les duels d'accueil déroulés, la part où un tacle est prévu avant la décision du receveur (g1 < 1) et dès son contrôle (g0 < 1), la part des passes choisies vers un receveur disputé ; R175, les courses libres lues, la part où la course le long de la touche l'emporte, la part des courses qui finissent hors de portée de tir ; R176, les conduites prévues arrêtées par un corps et la part où un tacle est trouvé dans les pas ajoutés ; R177, les centres évalués, sans candidat, choisis, la réussite prévue ; R179, les pas avec appels ; R180, les pas où l'allure est plafonnée ; R181, les désignations du suivant et les relais au contact ; R182, les tacles en plus et en moins ; R183, les duels lus, ρ moyen, les parts ρ > 1 et ρ < 1 ; R184, les tacles du dernier. Sur la graine 42, `base` : 1 533 598 duels d'accueil, 3,8 % avec un tacle prévu, 2,0 % dès le contrôle ; 60 % des courses lues finissaient hors de portée de tir ; 2129 chocs prévus (60,5 % avec tacle) ; 74 centres évalués (71,6 % sans partenaire dans la surface) ; R180 : 1022 pas ; R181 : 494 désignations, 462 relais ; R182 : 0 et 0 et ρ = 1,000 (tous les joueurs de `base` sont à 50 : c'est attendu) ; R184 : 3 tacles.

**Pas faits, dits tels quels** : les compteurs « prévu contre observé » de la section 5 de la spécification (la suite tient-elle ? le tacle prévu au duel d'accueil et après un choc arrive-t-il ?) ; le test « miroir » sur un match. Les mesures (a), (e), (f) de la section 5 (tirs par numéro, passes vers l'avant et l'arrière, conduites longues, centres, fautes, couloirs) sont lues dans les journaux par le programme de mesure.

### Les 39 situations S122 à S131 (graine 1)

`./simu situation NOM --graine 1 --notes-du-porteur --sans-ouvrir` ; chaque fichier dit dans sa `description` ce qu'on doit voir. Fabriquées par `specs/moteur-de-match/calculs/ecrire_situations_s122_s131.py` (textes dans `textes_situations_s122_s131.json`). **Quand une scène ne montrait pas son constat, ses positions ont été changées, jamais une valeur ; c'est dit dans sa description et ci-dessous.**

| Scène (variantes) | Règle | Ce que le moteur montre | Nombres de la spécification |
|---|---|---|---|
| `s122` (`-sans-regle`, `-demarque`, `-loin`) | R174 | Passe au sol vers l'attaquant marqué : note 0,0315 → **0,0094** (g0 1, g1 0,4101) ; vers le milieu libre 0,0239 inchangée : la meilleure passe change de receveur. Le porteur, libre à 25 m du but, garde le ballon dans les deux cas. `demarque` : A10 vaut plus que A8 | 0,0238 → 0,0060 ; 0,0200. **Positions changées** (passe de 8 m, dans la zone de danger). `s122-loin` garde celles de la spécification : la passe au sol **ne change pas** (0,0202), seule la lobée est disputée (g1 0,3986) |
| `s123` (`-sans-regle`, `-ferme`) | R175 | Lieu de l'ailier (passe lobée) : 0,0252 → **0,0296**, `course_aile`, 8 m ; `ferme` : 0 m, 0,0252 | 0,0252 → 0,0285, 6 m (la spécification comptait une lobée à 13 m/s ; le réglage est 15) |
| `s124` (`-sans-regle`) | R176 | Conduite vers le but : « arrêté par le corps du 8 au pas 4 », p 1 → **0,370** (tacle au pas 8, perte 0,630) ; le porteur change de conduite | p = 0,415 (défenseur à l'arrêt ; ici il arrive lancé). Positions fixées par le développeur, comme prévu |
| `s125` (`-sans-regle`, `-seul`, `-personne`) | R177 | Centre vers A9 : vol 0,6796 × contact 0,5000 = **0,3398** ; `seul` 0,6796 ; `personne` : pas d'option centre ; sans la règle 0,4000 | 0,340 ; 0,680 : retrouvés. Les variantes `avec-tete` et `sans-tete`, et S126, attendent R178 |
| `s127` (`-sans-regle`, `-au-centre`) | R179 | A10, A11 et A8 courent (`appel_surface`) vers (96 ; 3,66), (94 ; 0), (96 ; −3,66) ; personne au-delà de u = 96 ; la ligne de A reste ; `au-centre` : aucun appel | retrouvé (A8, plus rapide à y être, à la place de A7) |
| `s128` (`-sans-regle`, `-couvert`) | R180 | **La règle ne s'applique pas une fois** (compteur à 0) et le journal est celui de la scène sans la règle. B8 ne tient déjà pas 2 m : écart 0,90 m au pas 10 | « sans la règle B8 garde 2 m ; avec, environ 12 m de course » : **non retrouvé** (voir les écarts) |
| `s129` (`-sans-regle`, `-contact`, `-contact-sans-regle`) | R181 | B8 désigné dès le pas 1 (sans la règle : B9, dépassé, jusqu'au pas 14) ; la ligne ne sort pas. `contact` : B4, membre de la ligne, prend le relais au pas 4 | retrouvé. **Positions changées** (B8 à 27 m ; `contact` avec un membre de la ligne) |
| `s130` et huit autres (`-fort`, `-fort-de-dos`, `-egaux`, `-dernier`, chacune avec `-sans-regle`) | R182, R183, R184 | Faible : ne taclait pas, **tacle**, faute 0,10 → 0,160. Fort : tacle, 0,10 → 0,031. Fort de dos : taclait, **attend**. Égaux : même tacle, 0,10. Dernier : aucun geste → **tacle** | retrouvé (Pdef 0,44, 0,89, 0,59, 0,65) |
| `s131-s88`, `-s90`, `-s110`, `-s112`, `-s115`, `-s117` | toutes | S88, S90, S110, S115 : les mêmes événements ; S112 : même première décision, le défenseur éliminé au pas 18 au lieu de 17 ; S117 : même duel au pas 2, suite différente après le pas 6 | « les scènes d'avant tiennent » |

### Ce que mesurent les lots (`base`, graines 1 à 10 ; `differencie`, graines 1 à 20 ; mesure du 2026-12-22 ; des constats, jamais des cibles)

Programme : `specs/moteur-de-match/calculs/mesure_valeur_de_la_possession` (il joue les mêmes matchs que `./simu lot`, règle par règle, et lit dans les journaux les mesures de l'audit : passe vers l'avant ou l'arrière = gain de plus de 3 m ; conduite = un événement `conduite`, longueur de son départ à son arrivée ; intervalle à 95 % de Wilson pour chaque part). Les rapports bruts sont gardés dans `specs/moteur-de-match/calculs/mesures_jeu_ouvert/` et le tableau se refait par `python3 specs/moteur-de-match/calculs/tableau_jeu_ouvert.py`.

```
Commandes à copier (depuis le dossier du dépôt) :
  dotnet build -c Release specs/moteur-de-match/calculs/mesure_valeur_de_la_possession --artifacts-path /tmp/mesure-possession
  dotnet /tmp/mesure-possession/bin/mesure_valeur_de_la_possession/release/mesure_valeur_de_la_possession.dll jeu base 1 10 e3,lot,c5,jo
Ce que tu dois voir : après une douzaine de minutes, un rapport qui finit par une ligne « ABLATION;base;e3,lot,c5,jo;10;30.7;29.7;11.2;10.9;… »
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Les règles se nomment : `e3` (chantiers 1 à 4 et corrections), `lot` (R164 à R169 et le duel prévu), `c5` (chantier 5), `jo` (les dix règles du lot), `+174` … `+184` (une règle en plus), `-174` … `-184` (une règle en moins). J0 est la configuration de l'audit : `e3,+166,+167,+dp,+168,+169,+165,c5` (tout sauf R164).

**Par étapes, scénario `base` (deux équipes égales, tous les joueurs à 50), par match et par équipe :**

| Configuration | Tirs A / B | Buts A / B | Tirs des n° 10 et 11, A (%) | Passes vers l'arrière, A (%) | Centres A / B | Conduites ≥ 15 m, A (%) | Conduites ≥ 30 m, A (%) | Fautes A / B | Passes (2 éq.) | Durée (s) |
|---|---|---|---|---|---|---|---|---|---|---|
| J0 (audit, sans R164) | 44,7 / 43,4 | 11,6 / 10,7 | 99,3 [98,0 ; 99,8] | 1,2 [0,9 ; 1,7] | 0,0 / 0,0 | 20,2 [18,8 ; 21,6] | 6,6 [5,8 ; 7,5] | 6,6 / 6,6 | 596,8 | 101 |
| J1 = J0 + R180 à R184 | 47,5 / 45,1 | 11,7 / 9,2 | 99,4 [98,2 ; 99,8] | 1,5 [1,1 ; 2,0] | 0,0 / 0,0 | 18,6 [17,3 ; 20,0] | 5,8 [5,1 ; 6,7] | 7,9 / 9,8 | 628,3 | 111 |
| J2 = J1 + R174 à R176 | 38,9 / 39,3 | 8,8 / 9,5 | 98,7 [97,0 ; 99,4] | 1,0 [0,7 ; 1,4] | 0,0 / 0,0 | 9,4 [8,5 ; 10,3] | 1,1 [0,8 ; 1,5] | 7,3 / 6,8 | 740,5 | 106 |
| J3 = J2 + R177, R179 | 42,5 / 39,0 | 11,0 / 9,9 | 98,1 [96,3 ; 99,0] | 1,0 [0,8 ; 1,4] | 0,1 / 0,3 | 9,2 [8,3 ; 10,2] | 1,8 [1,5 ; 2,3] | 7,7 / 6,4 | 748,4 | 107 |
| J4 = J3 + R164 (`--avec-jeu-ouvert`) | 30,7 / 29,7 | 11,2 / 10,9 | 98,0 [95,8 ; 99,1] | 6,0 [5,3 ; 6,7] | 0,1 / 0,0 | 8,3 [7,5 ; 9,2] | 1,3 [1,0 ; 1,6] | 7,2 / 8,7 | 800,2 | 752 |

**Par étapes, scénario `differencie` (A forte, B faible) :**

| Configuration | Tirs A / B | Buts A / B | Tirs des n° 10 et 11, A (%) | Passes vers l'arrière, A (%) | Centres A / B | Conduites ≥ 15 m, A (%) | Conduites ≥ 30 m, A (%) | Fautes A / B | Passes (2 éq.) | Durée (s) |
|---|---|---|---|---|---|---|---|---|---|---|
| J0 (audit, sans R164) | 64,8 / 10,3 | 29,9 / 2,1 | 99,5 [99,0 ; 99,8] | 1,3 [1,1 ; 1,5] | 0,0 / 0,0 | 3,3 [2,9 ; 3,8] | 0,4 [0,3 ; 0,6] | 24,2 / 6,5 | 852,2 | 155 |
| J1 = J0 + R180 à R184 | 70,0 / 8,0 | 35,0 / 1,6 | 99,4 [98,9 ; 99,7] | 1,4 [1,2 ; 1,6] | 0,0 / 0,1 | 3,4 [2,9 ; 3,9] | 0,4 [0,3 ; 0,7] | 6,8 / 20,1 | 844,6 | 225 |
| J2 = J1 + R174 à R176 | 71,0 / 7,4 | 36,5 / 1,4 | 99,4 [98,9 ; 99,7] | 1,4 [1,2 ; 1,5] | 0,0 / 0,1 | 0,9 [0,7 ; 1,3] | 0,0 [0,0 ; 0,1] | 6,2 / 16,8 | 1080,8 | 217 |
| J3 = J2 + R177, R179 | 64,0 / 8,4 | 32,4 / 1,8 | 99,1 [98,4 ; 99,5] | 1,4 [1,2 ; 1,6] | 0,3 / 0,0 | 0,9 [0,7 ; 1,3] | 0,0 [0,0 ; 0,1] | 6,5 / 17,1 | 1071,9 | 204 |
| J4 = J3 + R164 (`--avec-jeu-ouvert`) | 63,0 / 4,7 | 44,6 / 0,7 | 98,3 [97,4 ; 98,8] | 5,3 [5,0 ; 5,7] | 0,3 / 0,0 | 2,0 [1,6 ; 2,3] | 0,0 [0,0 ; 0,1] | 5,8 / 19,4 | 1060,0 | 1845 |

**Une règle à la fois, sur J0, `base`** (R182 et R183 n'y changent rien, à l'empreinte près : un test le garde) :

| Configuration | Tirs A / B | Buts A / B | Tirs des n° 10 et 11, A (%) | Passes vers l'arrière, A (%) | Centres A / B | Conduites ≥ 15 m, A (%) | Conduites ≥ 30 m, A (%) | Fautes A / B | Passes (2 éq.) | Durée (s) |
|---|---|---|---|---|---|---|---|---|---|---|
| J0 + R174 seule | 43,7 / 44,4 | 10,4 / 10,1 | 99,5 [98,3 ; 99,9] | 4,0 [3,4 ; 4,8] | 0,0 / 0,0 | 21,5 [20,1 ; 23,0] | 7,2 [6,3 ; 8,1] | 5,5 / 6,3 | 582,9 | 108 |
| J0 + R175 seule | 36,8 / 42,8 | 8,3 / 10,0 | 100,0 [99,0 ; 100,0] | 1,3 [1,0 ; 1,8] | 0,0 / 0,0 | 10,3 [9,4 ; 11,4] | 1,0 [0,7 ; 1,4] | 5,9 / 6,1 | 724,2 | 102 |
| J0 + R176 seule | 40,6 / 41,8 | 9,3 / 10,0 | 99,8 [98,6 ; 100,0] | 1,3 [0,9 ; 1,7] | 0,1 / 0,0 | 20,7 [19,3 ; 22,2] | 6,4 [5,6 ; 7,3] | 6,3 / 6,6 | 589,4 | 102 |
| J0 + R177 seule | 44,1 / 40,8 | 11,0 / 10,1 | 99,5 [98,4 ; 99,9] | 1,3 [1,0 ; 1,8] | 0,0 / 0,0 | 21,2 [19,8 ; 22,7] | 6,9 [6,1 ; 7,9] | 5,9 / 7,2 | 579,9 | 98 |
| J0 + R179 seule | 41,5 / 49,4 | 9,9 / 12,3 | 98,8 [97,2 ; 99,5] | 1,1 [0,8 ; 1,5] | 0,1 / 0,0 | 21,0 [19,6 ; 22,5] | 5,9 [5,1 ; 6,8] | 6,3 / 6,8 | 603,4 | 99 |
| J0 + R180 seule | 42,4 / 43,8 | 10,0 / 9,7 | 99,5 [98,3 ; 99,9] | 0,8 [0,5 ; 1,2] | 0,0 / 0,0 | 21,3 [19,9 ; 22,7] | 6,5 [5,7 ; 7,4] | 4,8 / 6,9 | 581,6 | 101 |
| J0 + R181 seule | 43,3 / 43,8 | 9,7 / 11,3 | 99,3 [98,0 ; 99,8] | 1,1 [0,8 ; 1,5] | 0,0 / 0,0 | 19,4 [18,1 ; 20,8] | 6,7 [5,9 ; 7,7] | 8,2 / 7,8 | 606,7 | 107 |
| J0 + R184 seule | 45,1 / 43,3 | 13,0 / 9,7 | 99,1 [97,7 ; 99,7] | 1,4 [1,0 ; 1,9] | 0,0 / 0,0 | 20,6 [19,2 ; 22,0] | 6,5 [5,7 ; 7,4] | 6,6 / 6,4 | 600,5 | 101 |
| J4 sans R174 | 32,1 / 35,8 | 11,7 / 13,9 | 98,4 [96,4 ; 99,3] | 5,2 [4,6 ; 6,0] | 0,0 / 0,0 | 8,7 [7,9 ; 9,6] | 1,6 [1,2 ; 2,0] | 7,9 / 8,6 | 809,9 | 460 |

**Une règle à la fois, sur J0, `differencie`**, puis J1 sans une règle de défense :

| Configuration | Tirs A / B | Buts A / B | Tirs des n° 10 et 11, A (%) | Passes vers l'arrière, A (%) | Centres A / B | Conduites ≥ 15 m, A (%) | Conduites ≥ 30 m, A (%) | Fautes A / B | Passes (2 éq.) | Durée (s) |
|---|---|---|---|---|---|---|---|---|---|---|
| J0 + R175 seule | 61,5 / 8,2 | 28,7 / 1,8 | 99,5 [98,9 ; 99,8] | 2,2 [2,0 ; 2,5] | 0,0 / 0,0 | 2,1 [1,7 ; 2,6] | 0,0 [0,0 ; 0,1] | 23,9 / 5,5 | 1105,2 | 123 |
| J0 + R176 seule | 62,9 / 9,8 | 29,1 / 2,1 | 99,6 [99,1 ; 99,8] | 1,2 [1,0 ; 1,4] | 0,0 / 0,0 | 3,6 [3,2 ; 4,2] | 0,4 [0,3 ; 0,6] | 25,0 / 5,6 | 841,0 | 136 |
| J0 + R177 seule | 64,8 / 10,4 | 30,8 / 2,0 | 99,5 [99,0 ; 99,8] | 1,3 [1,1 ; 1,5] | 0,6 / 0,0 | 3,3 [2,9 ; 3,8] | 0,6 [0,4 ; 0,8] | 24,6 / 5,8 | 846,0 | 131 |
| J0 + R179 seule | 65,9 / 10,7 | 31,6 / 2,1 | 99,6 [99,1 ; 99,8] | 1,3 [1,1 ; 1,5] | 0,0 / 0,1 | 3,5 [3,0 ; 4,0] | 0,7 [0,6 ; 1,0] | 24,9 / 6,4 | 860,4 | 127 |
| J0 + R180 seule | 66,8 / 9,9 | 31,5 / 2,1 | 99,6 [99,1 ; 99,8] | 1,1 [0,9 ; 1,3] | 0,0 / 0,1 | 3,7 [3,2 ; 4,2] | 0,7 [0,5 ; 0,9] | 27,1 / 5,8 | 864,6 | 177 |
| J0 + R181 seule | 70,8 / 9,7 | 38,5 / 2,1 | 99,9 [99,5 ; 100,0] | 1,1 [0,9 ; 1,3] | 0,0 / 0,0 | 7,3 [6,7 ; 8,0] | 0,9 [0,7 ; 1,2] | 24,2 / 8,7 | 877,5 | 186 |
| J0 + R182 seule | 50,9 / 52,3 | 21,8 / 4,7 | 99,6 [99,0 ; 99,8] | 1,1 [0,9 ; 1,4] | 0,0 / 0,0 | 2,9 [2,4 ; 3,4] | 0,2 [0,1 ; 0,4] | 6,5 / 6,8 | 691,4 | 166 |
| J0 + R183 seule | 66,1 / 9,9 | 31,1 / 2,7 | 99,5 [99,0 ; 99,8] | 1,5 [1,3 ; 1,7] | 0,0 / 0,1 | 3,2 [2,8 ; 3,7] | 0,6 [0,4 ; 0,8] | 11,9 / 9,0 | 886,6 | 132 |
| J0 + R184 seule | 66,5 / 9,3 | 33,0 / 2,3 | 99,7 [99,2 ; 99,9] | 1,4 [1,2 ; 1,7] | 0,0 / 0,1 | 3,6 [3,2 ; 4,2] | 0,6 [0,4 ; 0,8] | 25,4 / 7,0 | 850,5 | 102 |
| J4 sans R174 | 60,6 / 5,8 | 42,5 / 0,8 | 97,9 [97,0 ; 98,6] | 4,6 [4,3 ; 5,0] | 0,2 / 0,0 | 2,1 [1,8 ; 2,5] | 0,1 [0,0 ; 0,2] | 7,3 / 17,2 | 1062,2 | 1328 |
| J1 sans R181 | 63,6 / 9,4 | 26,8 / 1,9 | 99,6 [99,1 ; 99,8] | 1,4 [1,2 ; 1,6] | 0,0 / 0,0 | 2,1 [1,7 ; 2,5] | 0,3 [0,2 ; 0,5] | 8,0 / 12,7 | 788,2 | 233 |
| J1 sans R182 | 73,2 / 8,2 | 37,8 / 2,2 | 99,6 [99,1 ; 99,8] | 1,5 [1,3 ; 1,7] | 0,1 / 0,1 | 6,8 [6,2 ; 7,4] | 1,0 [0,7 ; 1,2] | 9,9 / 11,9 | 890,7 | 242 |
| J1 sans R183 | 68,0 / 9,2 | 32,5 / 1,4 | 99,3 [98,7 ; 99,6] | 1,1 [0,9 ; 1,3] | 0,0 / 0,0 | 3,4 [2,9 ; 3,9] | 0,4 [0,2 ; 0,5] | 21,8 / 10,3 | 846,7 | 217 |
| J1 sans R184 | 59,0 / 36,4 | 29,6 / 3,9 | 99,5 [98,9 ; 99,8] | 1,5 [1,3 ; 1,7] | 0,0 / 0,1 | 5,7 [5,1 ; 6,4] | 0,5 [0,4 ; 0,8] | 2,7 / 16,1 | 743,4 | 227 |

Les ablations « J4 sans une règle » n'ont été faites que pour R174 : une configuration avec R164 et le lot coûte 12 minutes (`base`) et 31 minutes (`differencie`) ; les neuf autres demanderaient environ six heures. Les lignes « une règle à la fois » les remplacent.

**Le coût** : sans R164, le lot ne coûte rien de mesurable (J3 : 107 s contre 101 s pour J0, dix matchs en parallèle). Avec R164, la durée est multipliée par sept (752 s) : chaque passe de chaque suite déroule un duel d'accueil (1,5 million par match). Sans R174, J4 prend 460 s. Un match seul : 3 min 10 s au lieu de 1 min 39 s.

### Ce que disent les écarts (des signaux pour `design-tactique`, `design-equilibrage` et la Recherche ; rien n'a été réglé)

Couloirs de `recherche/statistiques/05-table-de-reference-du-moteur.md`, par équipe et par match : tirs 11,5 à 14 ; buts 1,2 à 1,5 ; passes en arrière 30 à 37 % (définition du fournisseur inconnue) ; centres 9,5 à 12 ; fautes 10,7 à 13 (les équipes faibles deux de plus que les fortes) ; passes tentées 425 à 475.

1. **Les longues courses en solitaire tombent, et c'est R175 qui le fait** : sur `base`, les conduites de 15 m ou plus passent de 20,2 % à 8,3 % (J4), celles de 30 m ou plus de 6,6 % à 1,3 % ; R175 seule donne 10,3 % et 1,0 %. Les passes montent de 597 à 800 par match (deux équipes), dans le couloir.
2. **Les tirs baissent mais restent au double du couloir** : 44,7 → 30,7 par équipe sur `base` (couloir 11,5 à 14) ; la baisse vient de R175 et de R164. **Les buts ne bougent pas : 11 par équipe** (couloir 1,2 à 1,5), soit un tir sur trois au but. Cause nommée : hors de ce lot, la chance d'un tir et le gardien (chantier 2) ; dans S125, un tir de l'aile à 28 m du but, sans défenseur, est estimé à 0,58.
3. **Les numéros 10 et 11 tirent toujours 98 % des tirs** (99,3 % avant) et reçoivent 95 ballons par match chacun, contre 50 pour les milieux et moins de 9 pour les autres. R174 ne les décharge pas : sur une passe au sol, le lieu lu est le point de rencontre, plusieurs mètres devant le receveur, où le marqueur projeté n'arrive pas dans les 7 pas ; hors de la zone de danger, celui qui cadre reste à 2 m et ne tacle pas. 3,8 % des duels d'accueil prévoient un tacle ; 5,5 % des passes choisies vont à un receveur disputé (scène `s122-loin`). Cause nommée : la lecture de R174 (lieu, fenêtre de `controle.delai` + `decision.periode` pas, option « cadrer »), à revoir par `design-tactique`.
4. **Les passes en arrière montent de 1,2 % à 5,9 %** (R174 : 4,0 % seule ; R164), loin du couloir (30 à 37 %, définition incertaine).
5. **Les centres restent à zéro** (0,1 par match ; couloir 9,5 à 12) : attendu tant que R178 (la tête au but) n'est pas codée, le centre ne vaut que sa remise. R177 évalue 110 centres par match, dont 54 % sans partenaire dans la surface malgré R179 (243 pas d'appels par match).
6. **R180 ne fait pas ce qu'elle annonce.** Quand le porteur vient sur le désigné, celui-ci a déjà une allure sous 0,7 (R124 avec R130 : seule la vitesse de fuite compte) et R8 le freine vers un point de cadrage tout proche : il ne « garde » pas 2 m (S128 : 0,90 m au pas 10, avec la règle comme sans elle), et, ni couvert ni dernier, il ne tacle pas : le porteur passe. La règle ne plafonne que des défenseurs à plus de 4 m de leur point de cadrage (1058 pas par match), c'est-à-dire des joueurs qui reviennent. Seule, elle ne change aucune mesure. À récrire par `design-tactique` : le défaut des courses n'est pas la vitesse de recul du désigné, mais qu'un désigné non couvert se laisse dépasser sans geste.
7. **R176 prévoit une attente que le moteur ne joue pas** : après un arrêt contre un corps, le porteur redécide à chaque pas (S124 : pas 6, 7, 8), alors que la prévision le fait attendre `decision.periode` pas. Seule, elle ne change aucune mesure.
8. **Les fautes s'inversent sur `differencie`** : A (forte) 24,2 et B 6,5 avant ; 5,8 et 19,4 avec le lot (couloir : 10,7 à 13, les faibles deux de plus). Le sens est celui du football réel, l'ampleur non. R182 seule ramène A à 6,5 (ses défenseurs ne taclent plus de dos) ; R183 seule : 11,9 et 9,0.
9. **Le favori écrase davantage** : sur `differencie`, les buts de A passent de 29,9 à 44,6 par match et les tirs de B de 10,3 à 4,7. R164 en porte une part (J3 : 32,4 buts ; J4 : 44,6). Dans la défense : R181 fait marquer le favori (J1 sans R181 : 26,8 buts ; avec : 35,0 ; R181 seule : 38,5 ; le « suivant » de l'équipe faible sort et ouvre l'espace) ; R184 retire ses tirs à l'équipe faible (J1 sans R184 : B tire 36,4 fois ; avec : 8,0 ; le dernier défenseur du favori engage et gagne) ; R182 seule fait l'inverse (A 50,9 tirs, B 52,3 tirs pour 4,7 buts : les défenseurs du favori ne taclent plus dans une mauvaise situation) ; R183 inverse les fautes (J1 sans R183 : 21,8 et 10,3). À lire par `design-equilibrage` et `design-tactique` avant tout allumage.
10. **Le duel prévu ne suit pas un changement de désigné** pendant son horizon (relais de R181, ou désigné dépassé) : sur `s129-contact`, la prévision s'écarte du moteur de quelques centimètres dès le pas 2 ou 3, avec R181 comme sans elle. Les autres scènes du lot sont prévues au bit près (test DP5).
11. **Lectures faites, à valider** : R181 est appliquée sur le résultat de la désignation du pas (après les cas (a) à (f)), avec la mémoire du désigné sorti par le cas « g » ; le relais au contact prend l'option `cadrage` ; R177 : le gardien qui peut être sur le point visé avant le ballon rend le centre perdu (contact 0), et la remise est lue pour le partenaire à sa place de la photo ; R174 : l'ordre de R32 remplace la borne de rang C2 ; R180 n'est pas appliquée pendant un vol ; R179 mesure la course par la durée « départ arrêté ».

## Le lot 12 : gardien, visée, soutien (R186 à R192, 2026-12-22 : codé, éteint par défaut)

Spécification : `specs/moteur-de-match/12-lot-gardien-soutien-visee.md` (elle répond à l'audit `memoire/seances/2026-12-22-audit-3/qualite-realisme.md`). Sept règles, **un interrupteur chacune, toutes éteintes dans le jeu**. **Une valeur de réglage nouvelle**, `appel.course_max` (40 m, SANS SOURCE, point L12-4 ; 271 valeurs en tout alors, 272 depuis le lot 14b, 280 depuis le lot 15). Hasard : R186 retire un tirage par tir (la lecture du gardien), R187 en ajoute un par tir décidé (le point de la zone, flux « decision ») ; les autres, aucun.

| Règle (nom dans `regles_allumees`) | Ce qu'elle fait | Où |
|---|---|---|
| R186 (`gardien_qui_reagit`) | En jeu, le gardien réagit au ballon : il ne part plus d'un côté avant la frappe (R162 ne joue plus nulle part, elle est réservée au penalty, qui n'est pas codé). Il couvre selon R135 (réaction, puis plongeon) ; le tireur l'estime selon R158. Sans effet sans R135 et R162 | État (`ModeleDuTir.cs`), Physique (`TirEtGardien.cs` : le tirage de lecture n'est plus fait) |
| R187 (`visee_par_zone`) | Le tireur vise un tiers du but, pas un point : 3 colonnes × 3 bandes × 3 vitesses ; une zone vaut la moyenne de ses trois points (la fonction même de R133) ; le point tiré est un des trois, au sort. Les neuf largeurs vont de −3,25 à +3,25 m, les hauteurs 0,41 ; 1,22 ; 2,03 m : plus jamais de visée au ras du poteau ni à h = 0. Sans effet sans R133 et R134 | État (`ModeleDuTir.cs`), Décision (`Lot12.cs`, `TirerDeLoin.cs`, `ValeurDeLaPossession.cs`) |
| R188 (`soutien`) | Suivre l'action : un joueur de l'équipe qui a le ballon, dont la place est devant lui, court à l'allure 1 dès qu'elle est à plus de `placement.distance_sprint` × (5 − cran) / 4 (cran 1 : 15 m, comme avant ; cran 3 : 7,5 m ; cran 5 : toujours). Curseur `soutien` | Décision (`Lot12.cs`) |
| R189 (`arrivee_deuxieme_ligne`) | Arriver de la deuxième ligne : quand un partenaire tient le ballon à 35 m du but ou moins (hors de l'aile, où R179 décide), **un** joueur parti de derrière le ballon court vers le point le plus ouvert de trois, à hauteur du point de penalty : l'axe ou un des deux bords de la surface de but. Course d'au plus `appel.course_max` × (cran − 1) / 4 (cran 3 : 20 m). Motif `appel_surface`, allure 1. Curseur `entree_surface` | Décision (`Lot12.cs`) |
| R190 (`entre_les_lignes`) | Se montrer entre les lignes : quand un partenaire tient le ballon, **un** joueur de couloir intérieur va vers le point le plus ouvert de trois, à mi-chemin entre la défense et le milieu adverses. Il doit rester quelqu'un derrière le ballon, sinon personne ne part. Motif `entre_les_lignes`. Curseur `entre_les_lignes` | Décision (`Lot12.cs`) |
| R191 (`decrochage_ou_profondeur`) | La place de photo recule de 8 m (cran 1) ou avance de 8 m (cran 5). Curseur `decrochage_profondeur` | Décision (`Lot12.cs`) |
| R192 (`interieur_ou_largeur`) | La place de photo rentre de 8 m vers l'axe (cran 1) ou s'écarte de 8 m vers la touche (cran 5), sans changer de côté. Curseur `interieur_largeur` | Décision (`Lot12.cs`) |

Les cinq curseurs sont lus dans le rôle de la phase (`relance` ou `attaque_placee` ; `entree_surface` et `entre_les_lignes` en `attaque_placee` seulement), **jamais dans `defense`**. Règle allumée, son curseur quitte la liste `reglages_tactiques_non_lus` de l'en-tête du journal (R88). R191 et R192 ne changent rien au match de base (tous les crans y sont à 3) : elles sont là pour qu'un curseur proposé au joueur ait un effet.

Modules touchés hors de la Décision : l'État (`ModeleDuTir.cs`, `InterrupteursDuLot12.cs`, `CompteursDuLot12.cs`, `ListeDActions.cs` : le motif `entre_les_lignes` et le paramètre `point_de_zone`), la Physique (`TirEtGardien.cs`), le moteur (`MoteurAgents.cs`, `NomsDesReglages.cs`), les Données (`LectureDesSituations.cs`, `agents.json`), la Commande et le Lot (l'option, le bloc de compteurs ; `rejouer` dit maintenant pourquoi un journal joué avec l'option n'est pas « le même match » que sans elle).

**Pour l'allumer** : dans une situation, la clé `regles_allumees` accepte les sept noms ; dans `./simu match`, `./simu rejouer` et `./simu lot --differencie`, l'option `--avec-lot-12` allume les sept, **toujours avec les huit options d'avant** (chantiers 1 à 5, corrections, valeur de la possession, jeu ouvert ; pas `--avec-sortie-gardee` ; sinon elle est refusée, et le message donne la commande entière à écrire) ; dans les tests, `MoteurAgents.AvecLot12` (les sept) ou une propriété par règle (`AvecGardienQuiReagit`, `AvecViseeParZone`, `AvecSoutien`, `AvecArriveeDeLaDeuxiemeLigne`, `AvecEntreLesLignes`, `AvecDecrochageOuProfondeur`, `AvecInterieurOuLargeur`). Un tir forcé d'une situation, sans visée, peut imposer le point de la zone par le paramètre `point_de_zone` (0, 1 ou 2 ; absent : 1, sans tirage).

**Éteint dans le jeu** (vérifié le 2026-12-22, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; `--avec-fermeture-des-lignes` `abde.a9d4.c182` ; les chantiers 1 à 4 ensemble `c76d.2df9.9e10` ; avec `--avec-corrections-du-diagnostic` `fa94.50ba.c2cc` ; avec `--avec-contacts-et-duels` (sans les corrections) `e78e.95e7.0e18` ; avec `--avec-valeur-de-la-possession` `a1e5.bfaf.ff72` ; tout ce qui précède le jeu ouvert `b011.9de0.71f5` ; avec `--avec-jeu-ouvert` `a9e4.05d9.376f`. L'empreinte des réglages de l'en-tête passe de `ae82.fd8d.cb42` à `6249.d062.6de9` (une valeur de plus dans le fichier) : elle ne compte pas dans l'empreinte du match.

```
Commande à copier : ./simu match --graine 42 --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert --avec-lot-12
Ce que tu dois voir : Match joué : 39624 pas simulés, 4060 événements.
                      Empreinte : f6c4.ac64.8fb7
                      Lot 12 (R186 à R192 : le gardien réagit au ballon, le tireur vise un tiers du but, les milieux accompagnent et arrivent) allumé par l'option --avec-lot-12 : éteint dans le jeu, l'empreinte n'est pas celle du jeu.
                      tout en bas, le bloc « Lot 12 (R186 à R192 ; compteurs hors journal, des signaux, jamais des cibles) : règles allumées : R186, R187, R188, R189, R190, R191, R192. », puis les lignes (a) à (e)
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Le match prend **2 min 53 s** sur la machine libre (2 min 21 s avec `--avec-jeu-ouvert` seul ; voir « Le coût »). Graine 18, mêmes options : `996e.5773.52fa` (40702 pas, 4245 événements). `./simu rejouer --graine 42 --sans-ouvrir` suivi des neuf mêmes options répond `Identique au journal enregistré : OUI`. Sans `--avec-lot-12` (les huit autres options seulement), il ne répond pas « NON » mais `Le journal enregistré pour cette graine vient d'un autre moteur ou d'autres réglages : ce n'est pas le même match, rien à comparer.`, puis `Ce qui diffère : les réglages tactiques non lus (enregistrés : 24 ; aujourd'hui : 32) : l'un des deux matchs a été joué avec l'option --avec-lot-12, qui fait lire cinq curseurs de rôle, l'autre sans ; pour comparer, rejoue avec la même option que la commande match.` ; il rejoue alors le match sans le lot (`a9e4.05d9.376f`) et **remplace le journal** : le lot change l'en-tête du journal (R88), pas seulement le match. Le refus, à essayer : `./simu match --graine 42 --avec-lot-12` répond `ERREUR : L'option --avec-lot-12 exige aussi les options des chantiers 1 à 5, des corrections du diagnostic, de la valeur de la possession et du jeu ouvert […]`, puis `Il manque : …` et `Commande entière à écrire : …`. Dans un lot : `./simu lot --matchs 1 --differencie` suivi des neuf options écrit le même bloc et range son rapport dans un dossier dont le nom finit par `-lot-12-graines-1-a-1` ; sans `--differencie`, l'option est refusée (`ne s'emploie, dans un lot, qu'avec --differencie`).

Quand aucune règle du lot n'est allumée, `./simu match` n'écrit pas le bloc « Lot 12 ».

### Les compteurs (bloc « Lot 12 », hors journal ; clés `lot_12.*` dans un lot)

(a) **Le gardien** : les tirs cadrés qu'il juge, ses arrêts et les buts, par distance du tireur au but (moins de 6 m, 6 à 12, 12 à 18, 18 à 25, 25 m et plus), et les tirs où le ballon passe son plan avant la fin de sa réaction. (b) **La visée** : les zones choisies (trois bandes, trois colonnes), la vitesse, le point tiré ; la chance estimée par le tireur contre les buts marqués, par tranche ; les tirs non cadrés, à côté et au-dessus. (c) **Le soutien** : les joueurs-pas où R188 fait courir ; les courses de R189 et de R190, leur durée, comment elles finissent (le coureur reçoit, son équipe tire, le ballon est perdu, autrement), les changements de point ; les pas où R190 est retenue par l'équilibre ; les coéquipiers du tireur dans la surface au moment du tir. (d) **Les tirs** frappés hors de la surface et ceux d'une possession jamais entrée dans la surface. (e) **Le prix des courses** : les ballons perdus pendant une course, et ceux que suit un tir adverse dans les 15 secondes. Chaque part porte son intervalle à 95 % (Wilson). Les compteurs (a), (b, chance contre buts) et (d) se lisent aussi lot éteint, par le programme de mesure : c'est le match de référence.

Les mesures par numéro (tirs, réceptions et temps à moins de 25 m du but adverse) se lisent dans les journaux, par le programme de mesure (bloc « MESURES DU LOT 12 LUES AU JOURNAL »).

### Les 35 situations S132 à S139 (graine 1)

`./simu situation NOM --graine 1 --sans-ouvrir` ; chaque fichier dit dans sa `description` ce qu'on doit voir. Fabriquées par `python3 specs/moteur-de-match/calculs/ecrire_situations_s132_s139.py` (textes dans `textes_situations_s132_s139.json`), avec neuf tactiques de variante, copies de `base-442-rayon-1` où un seul curseur de l'emplacement 7 ou 8 change (`base-442-rayon-1-soutien-8-a-1`, `-soutien-8-a-5`, `-entree-surface-8-a-1`, `-entre-les-lignes-7-a-1`, `-decrochage-8-a-1`, `-profondeur-8-a-5`, `-interieur-8-a-1`, `-largeur-8-a-5`, `-defense-8-a-5`). **Quand une scène ne montrait pas son constat, ses positions ou le pas de son geste ont été changés, jamais une valeur ; c'est dit dans sa description et ci-dessous.**

| Scène (variantes) | Règle | Ce que le moteur montre | Nombres de la spécification |
|---|---|---|---|
| `s132` (`-sans-regle`) | R186 | Tir de 23 m vers le bas du poteau, 23 m/s : allumée, le gardien attend, plonge et **arrête** (« capte », pas 11), aucun champ `lecture` ; sans la règle, lecture imposée « mauvais » : **but** | C = 3,05 m contre Δ = 2,46 : arrêté ; 2,39 du mauvais côté : but. Retrouvés |
| `s133` (`-exterieur`, `-sans-regle`) | R186 | À 2 m du gardien : v = +2,44, **arrêté** par le corps ; `exterieur`, v = +3,25 : **but**. `sans-regle` : le même journal que la scène allumée (R162 ne joue pas non plus quand le ballon vient sur le gardien) | Retrouvés. **Scène ajustée** : le tir part au pas 2, pour que le gardien soit en `fermeture_gardien` sur la photo de la frappe |
| `s134` (`-sans-regle`, `-gardien-decale`, `-impose`) | R187 | Zone basse droite à 23 m/s, visée à h = 0,41 vers un des trois points (+1,63 ; +2,44 ; +3,25), chance écrite **0,148** ; sans la règle : coin (+3,16 ; 0,00), 0,230. `gardien-decale` : la zone est de l'autre côté. `impose` : point du milieu sans tirage, chance 0,138. Sur 300 graines : 3 points, chacun entre 80 et 120 fois | « La zone vaut 0,20 au nœud central » : sur les 196 nœuds elle vaut **0,138**. **Scène ajustée** : deux défenseurs viennent sur A10 pour qu'il tire de lui-même (seul, il conduit vers le but) ; `impose` garde les positions de la spécification |
| `s135` (`-sans-regle`, `-cran-1`, `-cran-5`) | R188 | A8 finit à u = **70,34** (67,32 sans la règle : 3 m de mieux) ; `cran-1` : le journal de `sans-regle` ; `cran-5` : 70,70 | 69,9 contre 66,7, « environ 3 m de mieux » : retrouvé |
| `s136` (`-sans-regle`, `-cran-1`, `-aile`, `-il-le-suit`) | R189 | A8, seul, court (`appel_surface`) vers (94 ; −9,16) et y est au pas 40 ; A7 reste ; `cran-1` et `sans-regle` : personne ; `aile` : R179 seule ; `il-le-suit` : un seul changement de point | Retrouvé. **Scène ajustée** (`il-le-suit` : B2 en (92 ; 5,5), pour qu'un autre point s'ouvre). **Limite vue** : en changeant de point, A8 déborde la limite de hors-jeu de 2 m (sa cible ne la dépasse jamais) |
| `s137` (`-sans-regle`, `-seul`, `-ballon-passe`, `-cran-1`) | R190 | A7 va (`entre_les_lignes`) vers (77,5 ; +13,6) ; A8 reste derrière le ballon, A6 et A9 restent larges ; `seul` : A7 reste (équilibre) ; `cran-1`, `sans-regle` : personne | Retrouvé (u_I = 77,5). `ballon-passe` : R190 ne joue pas, **mais R189 envoie A7 vers la surface** (ballon à 25 m du but) |
| `s138` (`-decrochage`, `-profondeur`, `-interieur`, `-largeur`, `-defense`, `-sans-regle`) | R191, R192 | Place de A8 : u = 55,36 ; 63,36 ; 71,36 aux crans 1, 3, 5 ; v = 0 ; −8 ; −16 ; `defense` et `sans-regle` : le journal du cran 3 | 55,4 ; 63,4 ; 71,4 et 0 ; −8 ; −16 : retrouvés |
| `s139-s85`, `-s108`, `-s122`, `-s123`, `-s127` | toutes | S85, S108, S123, S127 : le même journal, au bit près. S122 : son constat tient (0,0094 et 0,0239), le geste retenu passe de `temporisation` à `conduite_but` ; **par ablation, R186 seule en est la cause** (le tir de loin n'est plus surestimé) | « les scènes d'avant tiennent » |

S83, S103 et S107 gardent R186 et R187 éteintes (leurs constats décrivent les candidats de R134 et la lecture de R162) : elles ne sont pas rejouées.

### Ce que mesurent les lots (`base`, graines 3 à 12 ; `differencie`, graines 1 à 20 ; mesure du 2026-12-22 ; des constats, jamais des cibles)

Programme : `specs/moteur-de-match/calculs/mesure_valeur_de_la_possession` (il joue les mêmes matchs que `./simu lot`, règle par règle ; règles `e3,lot,c5,jo` pour tout ce qui précède le lot, puis `+186`, `+187`… pour allumer une règle, `-186`… pour en retirer une, `l12` pour les sept). Il écrit le bloc de compteurs du lot et, lu dans les journaux, le bloc « MESURES DU LOT 12 LUES AU JOURNAL » : tirs, buts, cadrés, hors surface, distance, buts par tir, tirs par poste (défenseurs 2 à 5, milieux 6 à 9, attaquants 10 et 11), réceptions et temps à moins de 25 m du but adverse. Les rapports bruts sont gardés dans `specs/moteur-de-match/calculs/mesures_lot_12/` et le tableau se refait par :

```
Commande à copier (depuis la racine du dépôt) : python3 specs/moteur-de-match/calculs/tableau_lot_12.py
Ce que tu dois voir : « ### base » puis un tableau, « ### differencie » puis un tableau, les mêmes que ci-dessous.
```

Par équipe et par match ; « ± » : la demi-largeur de l'intervalle à 95 % de la moyenne ; « [a ; b] » : l'intervalle à 95 % de Wilson d'une part. L0 = tout ce qui précède le lot (les huit options) ; L1 = L0 + R186 ; L2 = L1 + R187 ; L3 = L2 + R188, R189, R190 ; « L3 sans X » = L3 moins une règle. La dernière colonne est la durée du lot sur quatre cœurs **partagés avec d'autres mesures et avec les tests** : elle ne sert pas à comparer les coûts (voir « Le coût »).

**`base`** (deux équipes égales, graines 3 à 12)

| Étape | Matchs | Tirs par équipe | Buts par équipe | Cadrés | Hors surface | Distance des tirs | Buts par tir, dans la surface | Buts par tir, hors surface | Tirs des milieux (6 à 9) | Réceptions des milieux à moins de 25 m | Coéquipiers dans la surface au tir | Arrêts de 18 à 25 m | Durée |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| **Table 05 (réel)** | — | 11,5 à 14 | 1,2 à 1,5 | 35 à 41 % | 31,7 à 38 % | 13,6 à 16,1 m | 14,7 % | 4,2 % | sans source | sans source | — | — | — |
| L0 : tout ce qui précède le lot | 10 | 31,05 ± 2,74 | 11,50 ± 1,23 | 70,2 % [66,5 ; 73,7] | 44,6 % [40,7 ; 48,5] | 17,4 m | 55,8 % [50,5 ; 61,0] | 13,7 % [10,2 ; 18,3] | 2,1 % [1,2 ; 3,5] | 2,60 ± 0,76 | 0,47 | 75,0 % [66,7 ; 81,8] (93 sur 124) | 677 s |
| L1 : L0 + R186 | 10 | 32,25 ± 2,56 | 18,85 ± 1,81 | 73,0 % [69,5 ; 76,3] | 30,7 % [27,3 ; 34,4] | 15,9 m | 73,4 % [69,1 ; 77,3] | 24,7 % [19,3 ; 31,2] | 2,0 % [1,2 ; 3,4] | 2,95 ± 0,67 | 0,57 | 55,6 % [44,7 ; 65,9] (45 sur 81) | 714 s |
| L2 : L1 + R187 | 10 | 32,70 ± 2,22 | 17,65 ± 1,43 | 77,2 % [73,8 ; 80,3] | 31,5 % [28,1 ; 35,2] | 15,5 m | 68,8 % [64,3 ; 72,9] | 21,8 % [16,7 ; 28,0] | 2,8 % [1,7 ; 4,3] | 4,05 ± 0,90 | 0,57 | 65,9 % [57,1 ; 73,6] (81 sur 123) | 1217 s |
| L3 : L2 + R188 à R190 | 10 | 36,30 ± 2,47 | 19,80 ± 1,39 | 74,7 % [71,4 ; 77,7] | 24,9 % [21,9 ; 28,2] | 15,0 m | 67,0 % [62,9 ; 70,8] | 17,1 % [12,3 ; 23,3] | 13,2 % [11,0 ; 15,9] | 25,65 ± 2,55 | 1,01 | 69,1 % [59,2 ; 77,6] (65 sur 94) | 1049 s |
| L3 sans R186 | 10 | 35,80 ± 2,11 | 13,15 ± 1,68 | 73,2 % [69,8 ; 76,3] | 34,9 % [31,5 ; 38,5] | 15,7 m | 49,6 % [45,1 ; 54,1] | 12,8 % [9,2 ; 17,5] | 11,6 % [9,4 ; 14,1] | 25,50 ± 2,15 | 0,85 | 79,2 % [71,8 ; 85,0] (114 sur 144) | 1403 s |
| L3 sans R187 | 10 | 34,45 ± 2,09 | 20,35 ± 1,53 | 74,3 % [70,9 ; 77,4] | 31,2 % [27,9 ; 34,8] | 15,5 m | 73,6 % [69,5 ; 77,4] | 27,0 % [21,5 ; 33,3] | 12,9 % [10,6 ; 15,6] | 23,40 ± 2,73 | 0,86 | 54,7 % [44,7 ; 64,4] (52 sur 95) | 837 s |
| L3 sans R188 | 10 | 35,80 ± 2,19 | 18,60 ± 1,76 | 75,7 % [72,4 ; 78,7] | 27,1 % [24,0 ; 30,5] | 15,1 m | 61,7 % [57,4 ; 65,8] | 25,8 % [20,1 ; 32,4] | 14,7 % [12,3 ; 17,4] | 25,95 ± 1,37 | 0,94 | 58,9 % [49,4 ; 67,7] (63 sur 107) | 976 s |
| L3 sans R189 | 10 | 34,90 ± 1,96 | 20,25 ± 1,69 | 75,4 % [72,0 ; 78,4] | 29,8 % [26,5 ; 33,3] | 15,3 m | 72,7 % [68,5 ; 76,4] | 23,6 % [18,3 ; 29,8] | 3,2 % [2,1 ; 4,7] | 8,20 ± 1,59 | 0,66 | 59,5 % [50,2 ; 68,1] (66 sur 111) | 682 s |
| L3 sans R190 | 10 | 30,20 ± 2,54 | 16,65 ± 1,51 | 77,0 % [73,5 ; 80,2] | 26,8 % [23,4 ; 30,5] | 15,3 m | 65,2 % [60,6 ; 69,5] | 27,8 % [21,5 ; 35,1] | 13,4 % [10,9 ; 16,4] | 20,55 ± 2,29 | 0,94 | 54,7 % [44,2 ; 64,7] (47 sur 86) | 958 s |

**`differencie`** (équipe forte contre équipe faible, graines 1 à 20 ; moyenne des deux équipes)

| Étape | Matchs | Tirs par équipe | Buts par équipe | Cadrés | Hors surface | Distance des tirs | Buts par tir, dans la surface | Buts par tir, hors surface | Tirs des milieux (6 à 9) | Réceptions des milieux à moins de 25 m | Coéquipiers dans la surface au tir | Arrêts de 18 à 25 m | Durée |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| **Table 05 (réel)** | — | 11,5 à 14 | 1,2 à 1,5 | 35 à 41 % | 31,7 à 38 % | 13,6 à 16,1 m | 14,7 % | 4,2 % | sans source | sans source | — | — | — |
| L0 : tout ce qui précède le lot | 20 | 33,85 ± 9,26 | 22,65 ± 6,97 | 81,8 % [79,7 ; 83,8] | 12,9 % [11,2 ; 14,8] | 10,6 m | 74,8 % [72,3 ; 77,2] | 13,7 % [9,4 ; 19,6] | 2,7 % [1,9 ; 3,7] | 3,90 ± 1,09 | 0,82 | 77,6 % [67,7 ; 85,2] (66 sur 85) | 1431 s |
| L1 : L0 + R186 | 20 | 36,80 ± 10,43 | 29,75 ± 8,96 | 85,2 % [83,3 ; 86,9] | 7,7 % [6,4 ; 9,1] | 9,4 m | 85,0 % [83,0 ; 86,8] | 31,0 % [23,2 ; 40,0] | 2,2 % [1,5 ; 3,1] | 3,70 ± 1,17 | 0,90 | 36,2 % [24,0 ; 50,5] (17 sur 47) | 885 s |
| L2 : L1 + R187 | 20 | 34,95 ± 9,54 | 22,95 ± 6,78 | 76,9 % [74,6 ; 79,0] | 12,4 % [10,8 ; 14,3] | 10,5 m | 71,4 % [68,8 ; 73,9] | 25,3 % [19,4 ; 32,2] | 2,6 % [1,9 ; 3,6] | 4,33 ± 1,31 | 0,84 | 58,0 % [47,2 ; 68,2] (47 sur 81) | 2041 s |
| L3 : L2 + R188 à R190 | 20 | 37,33 ± 10,47 | 25,27 ± 7,51 | 77,4 % [75,2 ; 79,5] | 8,4 % [7,1 ; 9,9] | 10,2 m | 71,0 % [68,5 ; 73,3] | 32,0 % [24,5 ; 40,6] | 16,0 % [14,2 ; 18,0] | 20,88 ± 5,66 | 1,46 | 49,4 % [38,5 ; 60,3] (38 sur 77) | 1394 s |
| L3 sans R186 | 20 | 35,55 ± 9,30 | 18,43 ± 5,61 | 74,8 % [72,5 ; 77,0] | 10,0 % [8,5 ; 11,7] | 10,6 m | 56,6 % [53,9 ; 59,3] | 8,5 % [4,9 ; 14,2] | 15,6 % [13,8 ; 17,6] | 22,23 ± 5,95 | 1,39 | 85,1 % [75,3 ; 91,5] (63 sur 74) | 1801 s |
| L3 sans R187 | 20 | 44,50 ± 12,33 | 36,12 ± 10,69 | 84,4 % [82,7 ; 86,0] | 6,1 % [5,1 ; 7,3] | 9,2 m | 84,0 % [82,2 ; 85,7] | 37,0 % [28,5 ; 46,4] | 13,1 % [11,6 ; 14,7] | 18,15 ± 4,85 | 1,48 | 46,2 % [33,3 ; 59,5] (24 sur 52) | 726 s |
| L3 sans R188 | 20 | 36,98 ± 10,15 | 23,60 ± 6,87 | 75,7 % [73,4 ; 77,8] | 9,3 % [8,0 ; 10,9] | 10,6 m | 68,2 % [65,7 ; 70,7] | 21,0 % [15,0 ; 28,6] | 12,9 % [11,3 ; 14,7] | 18,35 ± 5,04 | 1,36 | 68,2 % [57,7 ; 77,2] (58 sur 85) | 1060 s |
| L3 sans R189 | 20 | 37,17 ± 10,10 | 24,68 ± 7,22 | 77,5 % [75,3 ; 79,5] | 9,7 % [8,3 ; 11,3] | 10,5 m | 70,4 % [67,9 ; 72,8] | 28,5 % [21,7 ; 36,3] | 5,9 % [4,8 ; 7,2] | 9,47 ± 2,98 | 1,05 | 58,6 % [48,1 ; 68,4] (51 sur 87) | 1071 s |
| L3 sans R190 | 20 | 40,08 ± 11,05 | 27,38 ± 8,13 | 78,5 % [76,5 ; 80,5] | 8,7 % [7,4 ; 10,1] | 10,1 m | 72,3 % [69,9 ; 74,5] | 26,6 % [20,0 ; 34,5] | 10,0 % [8,7 ; 11,6] | 13,53 ± 3,27 | 1,22 | 57,5 % [46,1 ; 68,2] (42 sur 73) | 1000 s |

Sur `differencie`, l'équipe forte et l'équipe faible sont très loin l'une de l'autre : à L3, l'équipe forte tire 70,3 fois et marque 48,8 buts par match, l'équipe faible 4,35 et 1,75 (les moyennes du tableau mêlent les deux).

**Le soutien fait ce qu'il annonce** (L2 → L3, `base`) : les milieux reçoivent **25,65** ballons par équipe et par match à moins de 25 m du but adverse, contre 4,05 (2,60 avant le lot ; l'audit 3 en comptait 10 en quatre matchs pour les numéros 7 et 8) ; ils prennent **13,2 %** des tirs contre 2,8 % (numéros 7 et 8 : 2,55 et 1,70 tirs par match) ; au moment du tir, le tireur a **1,01** coéquipier dans la surface contre 0,57 (0,47 avant le lot), et 32 % des tirs partent sans aucun coéquipier dans la surface contre 48 %. R189 : 427 courses par match (les deux équipes), de 1,4 s ; 24 % finissent par une réception du coureur, 16 % par un tir de son équipe, 15 % par une perte du ballon. R190 : 386 courses de 2,0 s, 23 % finissent par une réception ; la règle est retenue par l'équilibre pendant 4 792 pas par match (personne d'autre ne resterait derrière le ballon : dans ce 4-4-2, les deux seuls joueurs de couloir intérieur hors ligne sont le 7 et le 8). Le prix : 86 ballons perdus par match pendant une course, dont 5,2 % [3,9 ; 6,9] suivis d'un tir adverse dans les 15 secondes.

**Ce que dit l'ablation** (L3 moins une règle, chaque ligne à lire contre L3 ; sur `differencie`, les moyennes mêlent une équipe qui tire 70 fois et une qui tire 4 fois : leurs « ± » sont larges, les parts sont plus sûres) :

- **sans R186** : 13,15 buts par équipe au lieu de 19,80. C'est R186 qui porte la hausse des buts (écart 1). Les arrêts de 18 à 25 m remontent à 79 %, les tirs hors surface à 34,9 %. Le soutien ne bouge pas (tirs 35,8 ; réceptions des milieux 25,5). `differencie` : 18,43 buts au lieu de 25,27, arrêts de 18 à 25 m 85 % au lieu de 49 %.
- **sans R187** : 20,35 buts (les intervalles se recouvrent : pas de différence visible sur `base`) ; 31,2 % de tirs hors surface au lieu de 24,9 %, qui marquent 27,0 % du temps au lieu de 17,1 % ; dans la surface, 73,6 % au lieu de 67,0 %. La visée par zone fait moins tirer de loin et marquer moins souvent que la visée au coin. Sur `differencie` l'effet est net : sans elle, 36,12 buts au lieu de 25,27, et 84,0 % [82,2 ; 85,7] de buts par tir dans la surface au lieu de 71,0 % [68,5 ; 73,3] (de même, de L1 à L2 : 29,75 buts, puis 22,95).
- **sans R188** : presque rien ne change (tirs 35,8 ; buts 18,6 ; réceptions des milieux 25,95 ; tirs des milieux 14,7 %). Au cran 3 du match de base, courir plus tôt vers sa place ne se voit pas dans ces mesures ; cela se voit dans la scène S135 (3 m de mieux). `differencie` : pareil (tirs 37,0 ; buts 23,6 ; réceptions 18,35). Une anomalie technique sur la graine 9, qui ne vient pas du lot : écart 10.
- **sans R189** : les réceptions des milieux à moins de 25 m tombent de 25,65 à **8,20**, leur part des tirs de 13,2 % à **3,2 %**, les coéquipiers dans la surface au tir de 1,01 à 0,66. **C'est R189 qui fait arriver les milieux.** Les tirs (34,9) et les buts (20,25) ne changent pas : les tirs des milieux remplacent des tirs d'attaquants. `differencie` : réceptions 9,47 au lieu de 20,88, part des tirs 5,9 % au lieu de 16,0 %.
- **sans R190** : **6 tirs de moins par équipe** (30,2 au lieu de 36,3 : moins qu'à L0) et 3 buts de moins (16,65) ; réceptions des milieux 20,55 ; 61 ballons perdus par match pendant une course au lieu de 86. **Sur `base`, c'est R190 qui ajoute des tirs** : le joueur trouvé entre les lignes reçoit face au but. **`differencie` ne le confirme pas** : sans elle, 40,08 tirs au lieu de 37,33 (les « ± » de 10 se recouvrent) ; les réceptions des milieux y tombent de 20,88 à 13,53 et leur part des tirs de 16,0 % à 10,0 %.

**La visée** (L2, `base`) : la zone choisie est **toujours dans la bande basse** (42 % à gauche, 10 % au centre, 48 % à droite) ; les trois points sortent à parts voisines (34, 28, 38 % à L2 ; 33, 35, 33 % à L3 ; 33, 33, 34 % sur `differencie`) ; plus aucune visée à h = 0. Les tirs cadrés franchissent pourtant la ligne à des hauteurs plus variées qu'avant : sur les graines 18 et 42, 72 % dans le tiers bas, 24 % au milieu, 4 % en haut (117 tirs), contre 91, 7 et 2 % avant le lot (graine 42, 46 tirs). La chance estimée par le tireur reste juste (à L3 : 0,30 estimé, 28 % de buts ; 0,55 estimé, 51 % ; 0,87 estimé, 82 %).

### Le coût

Un match avec le lot prend **2 min 53 s** (graine 42) et **2 min 43 s** (graine 18) sur la machine libre, contre 2 min 21 s et 2 min 12 s avec `--avec-jeu-ouvert` seul, mesurés le même jour : **près d'un quart de plus** (23 à 24 %). Sur la machine partagée avec les mesures et les tests : 3 min 30 s à 4 min. R187 ne calcule pas plus de trajectoires de référence (81, à d'autres points) ; R188 à R190 ajoutent des passes et des tirs près du but, donc des décisions de porteur plus chères. Un lot `base` de dix matchs : onze à vingt-trois minutes sur quatre cœurs selon la charge ; un lot `differencie` de vingt matchs : douze à trente-quatre minutes.

### Ce que disent les écarts (des signaux pour `design-equilibrage`, `design-tactique` et la Recherche ; rien n'a été réglé)

1. **Les buts montent au lieu de descendre** : 11,50 par équipe et par match à L0, 18,85 avec R186, 17,65 avec R187, 19,80 à L3 (table 05 : 1,2 à 1,5). De 12 à 18 m, le gardien n'arrête que 22 % des tirs cadrés à L3 (38 % à L0) ; de 6 à 12 m, 7 %. **Cause nommée : le gardien n'est pas à sa place quand le tir part, et R186 lui retire l'avance qui le cachait.** Mesure (programme `specs/moteur-de-match/calculs/gardien_au_tir.py`, graines 18 et 42, lot allumé, 93 tirs cadrés de 12 à 25 m) : au pas de la frappe il est avancé de **5,3 m** devant sa ligne et court à 3 m/s (11 tirs sur 93 seulement le trouvent à 1 m/s ou moins) ; quand il est à 0,5 m ou moins de la ligne « tireur → centre du but », 29 % de buts [13 ; 53] (5 sur 17) ; plus loin, **71 %** [60 ; 80] (54 sur 76). Sur les buts de 12 à 18 m, il est en moyenne à 1,35 m de cette ligne ; sur les arrêts, à 0,72 m. C'était déjà vrai avant le lot (graine 42, L0 : 9 % de buts quand il est à 0,5 m ou moins, 63 % plus loin), mais R162 lui donnait 0,22 s d'avance sept fois sur dix, ce qui couvrait une partie de l'écart. Avancé de 5,3 m face à un ballon à 15 m, sa place sur la ligne du tir bouge de 35 % du déplacement en largeur du ballon (calcul) : une passe de 12 m en travers lui demande 4,2 m, plus d'une seconde à 3 m/s, et le tir part avant. Ce n'est ni R186 ni R187 : c'est la place du gardien (R136, R157, R163) et sa vitesse à la rejoindre. **À voir par `design-equilibrage` et `tech-moteur-physique` avant toute autre retouche du tir.**
2. **Même bien placé et arrêté, il laisse passer un tir sur trois** (à 1 m/s ou moins : 36 % de buts [15 ; 65], 4 sur 11 ; réel hors surface : 4,2 %). Le point extérieur de la zone basse, à 23 m/s, sort de ce qu'il couvre : sur `s134-impose`, il porte presque toute la valeur de la zone (0,138 pour les trois points ensemble). Petit échantillon : à remesurer une fois le point 1 traité.
3. **Les tirs hors surface descendent sous le repère** : 44,6 % à L0, 31,5 % à L2 (dans le couloir : 31,7 à 38 %), 24,9 % à L3. Les milieux qui arrivent reçoivent dans la surface, et le tir de loin, mieux estimé (R186), est moins choisi. Leur conversion reste quatre fois le repère (17,1 % contre 4,2 %) : même cause que le point 1.
4. **Trop de tirs** (36,3 par équipe à L3, 31,05 à L0 ; table 05 : 11,5 à 14) et **trop de tirs cadrés** (75 % ; 35 à 41 %) : le tireur vise un tiers entier du but, dont le point le plus proche du poteau est encore à 41 cm à l'intérieur, toujours dans la bande basse : 7,9 tirs à côté et 0,3 au-dessus par match pour les deux équipes. Le lot n'a pas à faire baisser le nombre de tirs (la passe ne vaut toujours rien pour la circulation, audit 3, C6), mais il en ajoute : par ablation sur `base`, **R190 en apporte 6 par équipe** (30,2 sans elle ; `differencie` ne le confirme pas : 40,1 sans elle, 37,3 avec).
5. **La hauteur visée ne varie pas** : bande basse 100 % du temps (K5 annonce 57, 30, 13 % ou 31, 36, 33 % selon l'étude). Avec R159 (la frappe forte monte), viser la bande du milieu envoie une partie des tirs au-dessus, et le bas reste le plus loin du centre du gardien. Les hauteurs réelles, elles, varient (voir plus haut).
6. **Sous pression, la zone vaut plus** (test de sens 4 de la spécification, tenu seulement hors du rayon de pression) : sur `s134-impose`, un adversaire à 1 ou 2 m du tireur, qui n'est pas sur la trajectoire, fait monter la chance de la zone de 0,138 à 0,146 – 0,155. La pression et le pied faible élargissent la dispersion ; deux des trois points visés sont à la portée du gardien, et un tir plus dispersé en sort plus souvent. Avec R134 (visée au coin) l'effet était inverse. À trancher par l'auteur de la spécification : c'est la règle telle qu'elle est écrite (R187, 5), pas un réglage.
7. **Un coureur déborde la limite de hors-jeu quand il change de point** (`s136-il-le-suit` : jusqu'à 2 m au-delà, pendant le virage). Sa cible ne la dépasse jamais ; sa course lancée, si. Non mesuré en match.
8. **S133 `sans-regle` est identique à la scène allumée**, et la spécification ne le disait pas : à bout portant dans l'axe du gardien, R162 ne jouait déjà pas.
9. **`rejouer` sans l'option** répond « ce n'est pas le même match » au lieu de « NON » : le lot change l'en-tête du journal (les curseurs lus). Le message nomme l'option à remettre.
10. **Une anomalie technique, qui ne vient pas du lot** (lot `base`, graine 9, L3 sans R188 : quatre lignes « ANOMALIE TECHNIQUE », pas 20101 à 20104). B7 est éliminé par un duel au pas 20095 (R84, jusqu'au pas 20104) ; la mi-temps est sifflée au pas 20099 ; B7 donne le coup d'envoi de la seconde période au pas 20100, **encore éliminé** : la Physique refuse sa passe pendant quatre pas (0,4 s), puis il la joue. L'élimination n'est pas levée à la fin d'une période : c'est le chantier 5 (R84) et la remise en jeu, pas ce lot ; rien n'a été corrigé. Aucun des dix-sept autres lots mesurés n'en a. À rejouer (environ 3 min ; après le `dotnet build` du programme de mesure, section « Sur le scénario `base` ») : `dotnet /tmp/mesure-possession/bin/mesure_valeur_de_la_possession/release/mesure_valeur_de_la_possession.dll jeu base 9 9 e3,lot,c5,jo,+186,+187,+188,+189,+190,-188 trace=20090-20106:/tmp/trace-9.jsonl` écrit « Anomalies techniques : 4 (attendu 0). » et, dans `/tmp/trace-9.jsonl`, le duel, la fin de période, le coup d'envoi et les quatre refus.

**Pas faits, dits tels quels** : la réponse du contrôleur de réalisme sur deux matchs (critère de fin de la spécification : c'est son travail) ; `specs/modele-de-donnees.md` (les cinq curseurs « non lus », le motif `entre_les_lignes`, la valeur `appel.course_max`, la clé `point_de_zone`), qui revient à `design-technique` ; le compteur du débordement de hors-jeu en match.

## Le lot 13 : le gardien au moment du tir (R193 à R197, 2026-12-22 : codé, éteint par défaut)

Spécification : `specs/moteur-de-match/13-lot-gardien-au-tir.md` (elle répond à l'écart 1 du lot 12 : au pas de la frappe, le gardien est avancé de 5,3 m et court à 3 m/s). Cinq règles, **un interrupteur chacune, toutes éteintes dans le jeu**. **Aucune valeur de réglage nouvelle** (271 valeurs, comme avant ; 272 depuis le lot 14b, 280 depuis le lot 15) : le lot relit dix valeurs existantes (tableau de `specs/moteur-de-match/01-etapes-1-2.md`). Hasard : aucun tirage ajouté ni retiré.

| Règle (nom dans `regles_allumees`) | Ce qu'elle fait | Où |
|---|---|---|
| R193 (`gardien_suit_la_passe`) | Pendant le vol d'une passe attendue, le gardien se place face à l'endroit où elle arrive (le point de rencontre de la passe), plus face au ballon en vol. Si la passe est coupée ou déviée, il revient au vrai ballon. Sans effet sans R136 et R157 | Décision (`Lot13.cs`, `LeGardienSePlace.cs`) |
| R194 (`gardien_garde_la_passe`) | Il ne s'avance que si cela laisse moins de but ouvert : il essaie neuf avancées, de `gardien.avancee_tir` (2 m) au plafond de R137 et R163, et garde celle où le plus grand danger (tir immédiat du porteur, ou passe à un partenaire puis tir) est le plus petit ; à égalité, la plus grande. Seul face au porteur, il sort ; avec un partenaire du porteur à servir, il reste près de sa ligne. Sans effet sans R163 | Décision (`Lot13.cs`, `LeGardienSePlace.cs`), État (`ModeleDuTir.cs` : la couverture, qu'elle demande sans la recopier) |
| R195 (`gardien_pose`) | Il se pose avant la frappe : pendant une passe vers un joueur à portée de tir, il freine à temps pour être arrêté quand le ballon arrive ; à 1,91 m ou moins de sa place, il s'ajuste en pas chassés (3 m/s au plus, `gardien.vitesse_laterale`). Seule son allure change, jamais sa cible. Sans effet sans R193 | Décision (`Lot13.cs`) |
| R196 (`contre_pied_du_gardien`) | Le gardien qui court en largeur à plus de 1,2 m/s (la vitesse d'où il s'arrête en un pas) n'est pas prêt : il dérive pendant sa réaction, et si le ballon part du côté opposé à sa course il freine avant de plonger. Le tireur le voit (sa chance estimée en tient compte). À 1,2 m/s ou moins : l'arrêt de R135, au bit près. Sans effet sans R135 et R186 | État (`ModeleDuTir.cs`), lue par la Décision et par la Physique (`TirEtGardien.cs`) |
| R197 (`pause_efface_les_duels`) | À l'ouverture de chaque période, plus aucun joueur n'est « éliminé » par un duel de la période d'avant, ni dans le délai entre deux duels. Un défaut de logique (écart 10 du lot 12), sans valeur ; un ballon mort ordinaire n'efface rien | le moteur (`MoteurAgents.cs`) |

Modules touchés hors de la Décision et de la Physique : l'État (`ModeleDuTir.cs`, `InterrupteursDuLot13.cs`, `CompteursDuLot13.cs`), le moteur (`MoteurAgents.cs`), les Données (`LectureDesSituations.cs` : les cinq noms), la Commande et le Lot (l'option, le bloc de compteurs), le programme de mesure. Dans la Physique : `TirEtGardien.cs` (R196 et les compteurs au pas de la frappe) et `DuelsAuSol.cs` (une lecture publique du délai entre deux duels, pour le compteur de R197).

**Pour l'allumer** : dans une situation, la clé `regles_allumees` accepte les cinq noms ; dans `./simu match`, `./simu rejouer` et `./simu lot --differencie`, l'option `--avec-lot-13` allume les cinq, **toujours avec les neuf options d'avant** (chantiers 1 à 5, corrections, valeur de la possession, jeu ouvert, lot 12 ; pas `--avec-sortie-gardee` ; sinon elle est refusée, et le message donne la commande entière à écrire) ; dans les tests, `MoteurAgents.AvecLot13` (les cinq) ou une propriété par règle (`AvecGardienQuiSuitLaPasse`, `AvecGardienQuiGardeLaPasse`, `AvecGardienPose`, `AvecContrePiedDuGardien`, `AvecPauseQuiEffaceLesDuels`).

**Éteint dans le jeu** (vérifié le 2026-12-22, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; `--avec-fermeture-des-lignes` `abde.a9d4.c182` ; les chantiers 1 à 4 ensemble `c76d.2df9.9e10` ; avec `--avec-corrections-du-diagnostic` `fa94.50ba.c2cc` ; avec `--avec-contacts-et-duels` (sans les corrections) `e78e.95e7.0e18` ; avec `--avec-valeur-de-la-possession` `a1e5.bfaf.ff72` ; tout ce qui précède le jeu ouvert `b011.9de0.71f5` ; avec `--avec-jeu-ouvert` `a9e4.05d9.376f` ; avec `--avec-lot-12` `f6c4.ac64.8fb7` (graine 18 : `996e.5773.52fa`). L'empreinte des réglages ne change pas (aucune valeur nouvelle).

```
Commande à copier : ./simu match --graine 42 --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert --avec-lot-12 --avec-lot-13
Ce que tu dois voir : Match joué : 40268 pas simulés, 4115 événements.
                      Empreinte : f3cb.04d7.0807
                      Lot 13 (R193 à R197 : pendant la passe le gardien se place face à l'endroit où elle arrive, il recule quand la passe suivante est le plus grand danger, il est posé quand le ballon arrive, le gardien en course part de sa vitesse, la pause efface les duels) allumé par l'option --avec-lot-13 : éteint dans le jeu, l'empreinte n'est pas celle du jeu.
                      tout en bas, le bloc « Lot 13 (R193 à R197 ; compteurs hors journal, des signaux, jamais des cibles) : règles allumées : R193, R194, R195, R196, R197. », puis les lignes (a) à (e) et la ligne « R197 »
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Graine 18, mêmes options : `19a1.4cf0.60ef` (40309 pas, 4084 événements). `./simu rejouer --graine 42 --sans-ouvrir` suivi des dix mêmes options répond `Identique au journal enregistré : OUI`. Sans `--avec-lot-13` (les neuf autres options seulement), il répond `Identique au journal enregistré : NON`, puis `Empreinte écrite à la fin du journal enregistré : f3cb.04d7.0807` et `Empreinte du match rejoué : f6c4.ac64.8fb7` (celle du lot 12) : le lot ne change pas l'en-tête du journal, seulement le match. Le refus, à essayer : `./simu match --graine 42 --avec-lot-13` répond `ERREUR : L'option --avec-lot-13 exige aussi les options des chantiers 1 à 5, des corrections du diagnostic, de la valeur de la possession, du jeu ouvert et du lot 12 […]`, puis `Il manque : …` et `Commande entière à écrire : …`. Dans un lot : `./simu lot --matchs 1 --differencie` suivi des dix options écrit le même bloc et range son rapport dans un dossier dont le nom finit par `-lot-12-lot-13-graines-1-a-1` ; sans `--differencie`, l'option est refusée (`ne s'emploie, dans un lot, qu'avec --differencie`).

Quand aucune règle du lot n'est allumée, `./simu match` n'écrit pas le bloc « Lot 13 ».

### Les compteurs (bloc « Lot 13 », hors journal ; clés `lot_13.*` dans un lot)

Tout est relevé **au pas de la frappe**, par distance du tireur au but (moins de 6 m, 6 à 12, 12 à 18, 18 à 25, 25 m et plus). (a) **Où est le gardien** : son avancée devant sa ligne, son écart à la ligne « tireur → centre du but », son écart à sa place (la cible que la Décision lui donne à ce pas), sa vitesse, la part des frappes où il va à la vitesse d'arrêt net ou moins (1,2 m/s), et où il est « prêt » au sens de R196 (sa vitesse en largeur à 1,2 m/s ou moins). (b) **Ce que cela donne** : les tirs cadrés qu'il juge et leurs buts, selon qu'il est prêt ou en course, sur la ligne (0,5 m ou moins) ou plus loin ; la part des buts encaissés avec le gardien sur la ligne. (c) **R194** : les avancées choisies (neuf rangs, du plus petit au plafond), le plafond, la part des pas où le plus grand danger est la passe suivante, la part sans aucun danger calculé. (d) **R195** : les passes attendues arrivées à portée de tir, la part où le gardien est à l'arrêt quand le ballon arrive, la distance qui lui manquait ; ses pas de freinage et ses pas chassés. (e) **R196** : les tirs cadrés à contre-pied et leurs buts. Une ligne **R197** : à l'ouverture de la seconde période, les joueurs encore éliminés par un duel et ceux encore dans le délai entre deux duels. Chaque part porte son intervalle à 95 % (Wilson). Les compteurs (a), (b), (d, les arrivées) et la ligne R197 se lisent aussi lot éteint, par le programme de mesure : c'est le match de référence. Dans `./simu lot --differencie`, les clés `lot_13.*` ne sont écrites que si une règle du lot est allumée.

### Les 23 situations S140 à S146 (graine 1)

`./simu situation NOM --graine 1 --sans-ouvrir` ; chaque fichier dit dans sa `description` ce qu'on doit voir. Fabriquées par `python3 specs/moteur-de-match/calculs/ecrire_situations_s140_s146.py` (textes dans `textes_situations_s140_s146.json`). Repère du but gardé : (profondeur ; largeur), en mètres. **Quand une scène ne montrait pas son constat, ses positions ont été changées, jamais une valeur ; c'est dit dans sa description et ci-dessous.** Il n'y a pas de fichier `s145` : c'est un test du moteur (un match).

| Scène (variantes) | Règle | Ce que le moteur montre | Nombres de la spécification |
|---|---|---|---|
| `s140` (`-sans-regle`, `-seul`, `-en-retrait`) | R194 | A10 tient le ballon à 20 m dans l'axe, A9 est à servir en (14 ; 12) : B1 se pose en **(2 ; 0)**. `sans-regle`, `seul` (A9 retiré) et `en-retrait` (A9 en (33 ; 0)) : **(5,5 ; 0)** | Dangers à 2 m : tir 0,16 m, passe **0,80 m** ; à 5,5 m : tir 0, passe **3,38 m** (spécification, à la main : 0,81 et 3,40 ; même choix). T = 1,03 s, R = 1,28 m : retrouvés |
| `s141` (`-sans-regle`, `-r193-seule`, `-coupee`) | R193, R194 | A7 passe de (20 ; −8) à A10 en (20 ; +8). Allumées : B1 est **à l'arrêt quand A10 contrôle** (pas 13), en (1,87 ; +0,93), à 0,05 m de sa place. `sans-regle` : il court encore à 3,5 m/s, 1,17 m lui manquent. `r193-seule` : 3,6 m/s, 0,95 m lui manquent : il faut les deux règles. `coupee` : B6 coupe au pas 7, B1 revient vers la place du vrai ballon | Retrouvés. **Scène ajustée** : un joueur figé ne touche pas le ballon ; A10 est libre, posté en (20 ; 10,35), et vient au ballon ; B6 est libre, en (20 ; 2) |
| `s142` (`-sans-regle`) | R195 | S141, B1 parti de (5 ; −3). Allumée : cinq pas de freinage ; quand A10 contrôle il va à **0,60 m/s**, à 2,41 m de sa place. `sans-regle` : 4,0 m/s | « À l'arrêt, à 2,3 m environ » : **écart** (0,60 m/s et non 0) : il freine pour le pas que la passe annonce, et A10, qui vient au ballon, l'a pris un pas plus tôt. Signalé, non corrigé (voir « Lectures à valider ») |
| `s143` (`-vers-le-ballon`, `-pret`, `-sans-regle`) | R196 | Le tir de S132 (23 m, 23 m/s, bas du poteau), B1 à 3 m/s à l'opposé du ballon : **but**. `vers-le-ballon` (3 m/s vers le ballon) : arrêté. `pret` (1,2 m/s) : arrêté, même empreinte que `s132`. `sans-regle` : arrêté | Δ = 2,64 m contre C = 2,15 (dérive 0,18 m, freinage 0,30 s) ; 2,29 contre 3,05 ; 2,46 contre 3,05 : retrouvés |
| `s144` (`-sans-regle`) | R195 | A7 traverse avec le ballon de (15 ; −15) à (15 ; +15) à 5 m/s : B1 le suit sans jamais dépasser **3,0 m/s** (1,7 à 2,0 m/s quand A7 passe dans l'axe). `sans-regle` : jusqu'à 3,6 m/s | « 1,8 m/s au centre, jamais plus de 3 » : retrouvé |
| S145 (pas de fichier : test `S145_R197_LaMiTempsEffaceLeDuel`) | R197 | Match de cinq minutes, graine 52 : à l'ouverture de la seconde période, un joueur est encore éliminé et deux sont dans le délai entre deux duels ; allumée, plus aucun. Graine 18 : A3, éliminé jusqu'au pas 4402, le reste après la sortie de but du pas 4399, règle allumée ou non. Graine 1, rien à effacer : même empreinte avec et sans la règle | La graine 9 de l'écart 10 du lot 12 : voir plus bas |
| `s146-s85`, `-s86`, `-s87`, `-s101`, `-s108`, `-s132`, `-s133` | toutes | S85, S86, S87, S132, S133 : la même empreinte que la scène d'origine. S101 et S108 : le gardien garde sa place ((1,44 ; 1,83) et (5,5 ; 0)), le constat tient ; son allure change (pas chassés de R195), donc l'empreinte | « les scènes d'avant tiennent » |

```
Commande à copier : ./simu situation s143 --graine 1
Ce que tu dois voir : Situation jouée : 30 pas simulés, 7 événements.
                      Empreinte : cfc5.f50d.bc5b
                      dans la page, le gardien (carré 1) court d'un côté quand le tir part de l'autre : il freine, plonge trop tard, but au pas 11 (1,1 s)
                      puis ./simu situation s143-sans-regle --graine 1 : Empreinte : ca89.7a4b.85ed, le même tir est arrêté
Si tu vois autre chose : copie le message et donne-le au CEO.
```

### Ce que mesurent les lots (`base`, graines 3 à 12 ; `differencie`, graines 1 à 20 ; mesure du 2026-12-22 ; des constats, jamais des cibles)

Programme : `specs/moteur-de-match/calculs/mesure_valeur_de_la_possession` (règles `e3,lot,c5,jo,l12` pour tout ce qui précède le lot, puis `l13` pour les cinq règles, `+193`… pour en allumer une, `-193`… pour en retirer une). Il écrit le bloc « Lot 13 », **règles éteintes aussi** (c'est le « avant »), et une ligne `ABLATION13`. Les rapports bruts sont gardés dans `specs/moteur-de-match/calculs/mesures_lot_13/` et les tableaux se refont par :

```
Commande à copier (depuis la racine du dépôt) : python3 specs/moteur-de-match/calculs/tableau_lot_13.py
Ce que tu dois voir : « ### base » puis deux tableaux, « ### differencie » puis deux tableaux, les mêmes que ci-dessous.
```

Par équipe et par match ; « ± » : la demi-largeur de l'intervalle à 95 % de la moyenne ; « [a ; b] » : l'intervalle à 95 % de Wilson d'une part. M0 = tout jusqu'au lot 12 (c'est la ligne L3 du lot 12, retrouvée au chiffre près) ; M1 = M0 + R197 ; M2 = M0 + les cinq règles ; « M2 sans X » = M2 moins une règle. La durée est celle du lot sur quatre cœurs **partagés avec les tests et d'autres commandes** pour plusieurs lignes : elle ne sert pas à comparer les coûts (voir « Le coût »).

**`base`** (deux équipes égales, graines 3 à 12)

| Étape | Matchs | Tirs par équipe | Buts par équipe | Cadrés | Hors surface | Distance des tirs | Buts par tir, dans la surface | Buts par tir, hors surface | Buts par tir cadré, 12 à 18 m | Buts par tir cadré, 18 à 25 m | Durée |
|---|---|---|---|---|---|---|---|---|---|---|---|
| **Table 05 (réel)** | — | 11,5 à 14 | 1,2 à 1,5 | 35 à 41 % | 31,7 à 38 % | 13,6 à 16,1 m | 14,7 % | 4,2 % | — | — | — |
| M0 : le lot 12 seul (tout ce qui précède le lot 13) | 10 | 36,30 ± 2,47 | 19,80 ± 1,39 | 74,7 % [71,4 ; 77,7] | 24,9 % [21,9 ; 28,2] | 15,0 m | 67,0 % [62,9 ; 70,8] | 17,1 % [12,3 ; 23,3] | 77,6 % [72,5 ; 82,0] (232 sur 299) | 30,9 % [22,4 ; 40,8] (29 sur 94) | 751 s |
| M1 : M0 + R197 seule | 10 | 36,30 ± 2,47 | 19,80 ± 1,39 | 74,7 % [71,4 ; 77,7] | 24,9 % [21,9 ; 28,2] | 15,0 m | 67,0 % [62,9 ; 70,8] | 17,1 % [12,3 ; 23,3] | 77,6 % [72,5 ; 82,0] (232 sur 299) | 30,9 % [22,4 ; 40,8] (29 sur 94) | 1094 s |
| M0 + R196 seule | 10 | 30,10 ± 2,97 | 18,05 ± 2,08 | 75,2 % [71,6 ; 78,5] | 12,0 % [9,6 ; 14,8] | 13,5 m | 64,5 % [60,4 ; 68,5] | 26,4 % [17,6 ; 37,6] | 79,6 % [74,4 ; 84,0] (211 sur 265) | 36,1 % [22,5 ; 52,4] (13 sur 36) | 739 s |
| M2 : M0 + R193 à R197 (le lot entier) | 10 | 34,30 ± 2,04 | 14,25 ± 1,11 | 73,0 % [69,6 ; 76,2] | 28,9 % [25,6 ; 32,4] | 14,7 m | 51,0 % [46,6 ; 55,4] | 18,2 % [13,4 ; 24,1] | 49,0 % [42,2 ; 55,8] (100 sur 204) | 30,9 % [22,6 ; 40,7] (30 sur 97) | 827 s |
| M2 sans R193 | 10 | 38,15 ± 2,46 | 17,80 ± 1,00 | 74,2 % [71,0 ; 77,2] | 37,5 % [34,1 ; 41,0] | 15,8 m | 57,2 % [52,8 ; 61,6] | 29,0 % [24,1 ; 34,5] | 70,0 % [64,3 ; 75,2] (187 sur 267) | 37,3 % [30,3 ; 44,8] (63 sur 169) | 691 s |
| M2 sans R194 | 10 | 41,80 ± 2,22 | 22,90 ± 1,79 | 75,4 % [72,3 ; 78,2] | 43,9 % [40,6 ; 47,3] | 17,1 m | 71,4 % [67,2 ; 75,3] | 33,5 % [28,9 ; 38,5] | 86,9 % [82,6 ; 90,2] (258 sur 297) | 54,3 % [47,7 ; 60,7] (121 sur 223) | 587 s |
| M2 sans R195 | 10 | 29,45 ± 1,91 | 14,85 ± 1,56 | 78,6 % [75,1 ; 81,7] | 14,3 % [11,7 ; 17,3] | 12,3 m | 55,2 % [50,9 ; 59,5] | 21,4 % [14,0 ; 31,3] | 52,9 % [45,1 ; 60,7] (81 sur 153) | 28,6 % [17,8 ; 42,4] (14 sur 49) | 763 s |
| M2 sans R196 | 10 | 37,25 ± 2,00 | 16,40 ± 1,18 | 73,4 % [70,1 ; 76,5] | 32,6 % [29,3 ; 36,1] | 15,1 m | 56,6 % [52,2 ; 60,8] | 18,1 % [13,8 ; 23,4] | 62,8 % [55,8 ; 69,2] (123 sur 196) | 29,7 % [22,5 ; 38,1] (38 sur 128) | 596 s |

| Étape | Avancée du gardien à la frappe | Écart à la ligne tireur–centre du but | Écart à sa place | Vitesse à la frappe | À la vitesse d'arrêt net ou moins | Buts encaissés gardien sur la ligne (0,5 m ou moins) | Tirs cadrés, gardien prêt et sur la ligne : buts | Arrivées d'une passe : gardien à l'arrêt | Tirs à contre-pied (buts) |
|---|---|---|---|---|---|---|---|---|---|
| M0 : le lot 12 seul (tout ce qui précède le lot 13) | 5,11 m | 1,31 m | 1,40 m | 2,84 m/s | 13,1 % [10,8 ; 15,8] (94 sur 718) | 10,3 % [7,7 ; 13,7] (40 sur 388) | 52,0 % [38,5 ; 65,2] (26 sur 50) | 0,0 % [0,0 ; 0,2] (0 sur 2550) | 0,0 par match ; sans objet (0 cas) |
| M1 : M0 + R197 seule | 5,11 m | 1,31 m | 1,40 m | 2,84 m/s | 13,1 % [10,8 ; 15,8] (94 sur 718) | 10,3 % [7,7 ; 13,7] (40 sur 388) | 52,0 % [38,5 ; 65,2] (26 sur 50) | 0,0 % [0,0 ; 0,2] (0 sur 2550) | 0,0 par match ; sans objet (0 cas) |
| M0 + R196 seule | 4,93 m | 1,53 m | 1,62 m | 2,57 m/s | 18,3 % [15,4 ; 21,6] (109 sur 595) | 13,0 % [9,9 ; 16,9] (46 sur 354) | 50,0 % [36,6 ; 63,4] (25 sur 50) | 0,0 % [0,0 ; 0,1] (0 sur 2761) | 1,8 par match ; 88,9 % [67,2 ; 96,9] (16 sur 18) |
| M2 : M0 + R193 à R197 (le lot entier) | 2,83 m | 0,87 m | 1,28 m | 0,99 m/s | 70,9 % [67,4 ; 74,2] (478 sur 674) | 35,5 % [30,1 ; 41,4] (97 sur 273) | 42,5 % [35,5 ; 49,8] (76 sur 179) | 67,4 % [65,5 ; 69,2] (1635 sur 2426) | 1,3 par match ; 76,9 % [49,7 ; 91,8] (10 sur 13) |
| M2 sans R193 | 3,68 m | 1,10 m | 1,92 m | 2,21 m/s | 16,3 % [13,8 ; 19,1] (123 sur 755) | 13,5 % [10,3 ; 17,5] (47 sur 347) | 44,0 % [33,9 ; 54,7] (37 sur 84) | 0,0 % [0,0 ; 0,2] (0 sur 2424) | 0,9 par match ; 77,8 % [45,3 ; 93,7] (7 sur 9) |
| M2 sans R194 | 5,08 m | 1,65 m | 1,72 m | 0,88 m/s | 76,3 % [73,3 ; 79,0] (636 sur 834) | 6,4 % [4,5 ; 9,0] (29 sur 456) | 43,5 % [30,2 ; 57,8] (20 sur 46) | 71,1 % [69,2 ; 72,9] (1642 sur 2309) | 0,4 par match ; 50,0 % [15,0 ; 85,0] (2 sur 4) |
| M2 sans R195 | 2,60 m | 0,63 m | 0,94 m | 1,73 m/s | 42,2 % [38,3 ; 46,3] (242 sur 573) | 49,1 % [43,3 ; 54,9] (139 sur 283) | 48,1 % [41,0 ; 55,3] (89 sur 185) | 3,3 % [2,7 ; 4,0] (97 sur 2978) | 4,9 par match ; 81,6 % [68,6 ; 90,0] (40 sur 49) |
| M2 sans R196 | 2,99 m | 0,99 m | 1,44 m | 1,12 m/s | 66,1 % [62,6 ; 69,5] (484 sur 732) | 27,0 % [22,4 ; 32,1] (85 sur 315) | 46,2 % [38,2 ; 54,3] (66 sur 143) | 69,0 % [67,2 ; 70,8] (1829 sur 2650) | 0,0 par match ; sans objet (0 cas) |

**`differencie`** (équipe forte contre équipe faible, graines 1 à 20 ; moyenne des deux équipes)

| Étape | Matchs | Tirs par équipe | Buts par équipe | Cadrés | Hors surface | Distance des tirs | Buts par tir, dans la surface | Buts par tir, hors surface | Buts par tir cadré, 12 à 18 m | Buts par tir cadré, 18 à 25 m | Durée |
|---|---|---|---|---|---|---|---|---|---|---|---|
| **Table 05 (réel)** | — | 11,5 à 14 | 1,2 à 1,5 | 35 à 41 % | 31,7 à 38 % | 13,6 à 16,1 m | 14,7 % | 4,2 % | — | — | — |
| M0 : le lot 12 seul (tout ce qui précède le lot 13) | 20 | 37,33 ± 10,47 | 25,27 ± 7,51 | 77,4 % [75,2 ; 79,5] | 8,4 % [7,1 ; 9,9] | 10,2 m | 71,0 % [68,5 ; 73,3] | 32,0 % [24,5 ; 40,6] | 78,5 % [73,0 ; 83,1] (197 sur 251) | 50,6 % [39,7 ; 61,5] (39 sur 77) | 1366 s |
| M0 + R196 seule | 20 | 36,75 ± 10,32 | 26,02 ± 7,71 | 77,6 % [75,4 ; 79,7] | 4,7 % [3,7 ; 5,9] | 9,4 m | 73,2 % [70,9 ; 75,5] | 21,7 % [13,6 ; 32,8] | 76,3 % [69,9 ; 81,7] (151 sur 198) | 34,5 % [19,9 ; 52,7] (10 sur 29) | 1106 s |
| M2 : M0 + R193 à R197 (le lot entier) | 20 | 39,88 ± 10,89 | 23,75 ± 7,04 | 75,2 % [73,0 ; 77,2] | 13,1 % [11,5 ; 14,8] | 10,8 m | 64,3 % [61,7 ; 66,8] | 28,2 % [22,6 ; 34,7] | 58,6 % [51,9 ; 65,0] (126 sur 215) | 43,5 % [34,8 ; 52,6] (50 sur 115) | 1813 s |

| Étape | Avancée du gardien à la frappe | Écart à la ligne tireur–centre du but | Écart à sa place | Vitesse à la frappe | À la vitesse d'arrêt net ou moins | Buts encaissés gardien sur la ligne (0,5 m ou moins) | Tirs cadrés, gardien prêt et sur la ligne : buts | Arrivées d'une passe : gardien à l'arrêt | Tirs à contre-pied (buts) |
|---|---|---|---|---|---|---|---|---|---|
| M0 : le lot 12 seul (tout ce qui précède le lot 13) | 3,79 m | 1,30 m | 1,43 m | 3,08 m/s | 10,4 % [8,9 ; 12,1] (145 sur 1390) | 13,1 % [11,1 ; 15,5] (119 sur 905) | 57,8 % [48,4 ; 66,6] (63 sur 109) | 0,0 % [0,0 ; 0,1] (0 sur 5152) | 0,0 par match ; sans objet (0 cas) |
| M0 + R196 seule | 3,53 m | 1,35 m | 1,45 m | 2,88 m/s | 14,4 % [12,7 ; 16,4] (197 sur 1364) | 16,6 % [14,3 ; 19,1] (151 sur 911) | 66,4 % [58,2 ; 73,8] (91 sur 137) | 0,0 % [0,0 ; 0,1] (0 sur 5401) | 2,2 par match ; 90,7 % [78,4 ; 96,3] (39 sur 43) |
| M2 : M0 + R193 à R197 (le lot entier) | 2,80 m | 1,02 m | 1,32 m | 1,39 m/s | 57,3 % [54,8 ; 59,8] (845 sur 1474) | 28,8 % [25,8 ; 32,0] (236 sur 819) | 59,3 % [53,1 ; 65,2] (150 sur 253) | 60,9 % [59,6 ; 62,2] (3121 sur 5124) | 3,2 par match ; 90,5 % [80,7 ; 95,6] (57 sur 63) |

Sur `differencie`, les moyennes mêlent deux équipes très inégales : à M2, l'équipe forte tire 74,2 fois et marque 45,95 buts (± 2,02) par match, contre 70,3 tirs et 48,80 buts (± 2,73) à M0 ; l'équipe faible 5,55 tirs et 1,55 but, contre 4,35 et 1,75.

**Le lot fait ce qu'il annonce** (les trois questions de la spécification, M0 → M2) :

- **Le gardien est-il plus souvent arrêté à la frappe ? Oui.** Il va à 1,2 m/s ou moins sur **70,9 %** [67,4 ; 74,2] des frappes contre 13,1 % [10,8 ; 15,8] (`differencie` : 57,3 % contre 10,4 %) ; sa vitesse moyenne tombe de 2,84 à 0,99 m/s (3,08 à 1,39). Quand une passe arrive à portée de tir, il est à l'arrêt 67,4 % du temps (jamais avant le lot) et à 1,2 m/s ou moins 90,6 % du temps (29,3 % avant).
- **Est-il plus près de la ligne tireur–but ? Oui.** 0,87 m contre 1,31 m (`differencie` : 1,02 contre 1,30) ; il est avancé de 2,83 m au lieu de 5,11 (2,80 au lieu de 3,79).
- **S'avance-t-il toujours quand le porteur est seul ? Oui.** `s140-seul` : (5,5 ; 0). En match il garde le plafond 72,7 % des pas (`differencie` : 82,6 %) et ne prend la plus petite avancée que 13,3 % des pas (8,6 %) ; la passe suivante est le plus grand danger 15,3 % des pas (13,0 %).
- **Les buts** : sur `base`, **14,25 ± 1,11** par équipe contre 19,80 ± 1,39 (un quart de moins) ; de 12 à 18 m, un tir cadré sur deux est un but (49,0 % [42,2 ; 55,8]) contre trois sur quatre (77,6 % [72,5 ; 82,0]) ; de 6 à 12 m, 79,9 % contre 93,0 % ; de 18 à 25 m, rien ne change (30,9 % et 30,9 %). Sur `differencie` la baisse est plus petite : 23,75 contre 25,27 par équipe (les « ± » de 7 se recouvrent ; équipe forte seule : 45,95 ± 2,02 contre 48,80 ± 2,73) ; de 12 à 18 m, 58,6 % [51,9 ; 65,0] contre 78,5 % [73,0 ; 83,1].

**Sur les graines 18 et 42** (programme `specs/moteur-de-match/calculs/gardien_au_tir.py`, la mesure du diagnostic ; tirs cadrés de 12 à 25 m) : avant le lot, 93 tirs, gardien avancé de 5,3 m, à 3 m/s ; avec le lot, 63 tirs, avancé de 2,2 à 3,0 m (de 12 à 18 m), à 1 m/s environ. Gardien à 0,5 m ou moins de la ligne tireur–centre du but : 43 % de buts [24 ; 63] (9 sur 21) avec le lot, 29 % [13 ; 53] (5 sur 17) avant ; plus loin : 67 % [52 ; 79] (28 sur 42), 71 % [60 ; 80] (54 sur 76) avant. Deux matchs : les intervalles se recouvrent.

**Ce que dit l'ablation** (`base` ; chaque ligne « sans » se lit contre M2) :

- **R197 seule (M1)** : les dix matchs ont l'empreinte de M0, au bit près (aucun joueur éliminé ni dans le délai à la pause, sur ces graines). **Sans R197** : identique à M2 sur `base` pour la même raison (non rejouée) ; sur `differencie`, 0,1 joueur par match est encore dans le délai à la pause : deux matchs sur vingt au plus changeraient (non mesuré).
- **R196 seule** : 18,05 buts par équipe contre 19,80 à M0, 30,1 tirs contre 36,3 : voir l'écart 4.
- **sans R194 : 22,90 ± 1,79 buts, plus qu'avant le lot** (19,80 à M0 ; 14,25 à M2). Le gardien est posé (0,88 m/s ; à 1,2 m/s ou moins 76,3 % du temps) mais il reste avancé de 5,08 m et il est à 1,65 m de la ligne du tir : il s'arrête pour le ballon avant d'avoir rejoint une place trop loin de lui (c'est `s141-r193-seule`). De 12 à 18 m, 86,9 % de buts par tir cadré ; de 18 à 25 m, 54,3 % (30,9 % à M2). **C'est R194 qui porte la baisse des buts, et R193 et R195 ne doivent pas être allumées sans elle.**
- **sans R193** (R195 ne joue alors plus : elle n'a pas d'effet sans R193) : 17,80 ± 1,00 buts contre 14,25 ± 1,11. Le gardien court de nouveau à la frappe (2,21 m/s ; à 1,2 m/s ou moins 16,3 % du temps) et il est à 1,92 m de sa place. R194 avec R196, sans les deux autres, vaut 2 buts sur M0 ; R193 et R195 en valent 3,5 de plus.
- **sans R195** : 14,85 ± 1,56 buts contre 14,25 ± 1,11 : pas de différence visible. Le gardien est plus près de la ligne (0,63 m contre 0,87) et de sa place (0,94 m contre 1,28), mais il va à 1,73 m/s (à 1,2 m/s ou moins 42,2 % du temps) et il est pris à contre-pied 4,9 fois par match (40 buts sur 49) au lieu de 1,3. Les tirs tombent à 29,45 par équipe (34,30 à M2), la part hors surface à 14,3 % (28,9 %). **R195 échange de la distance contre du repos, sans gain de buts mesurable sur dix matchs** ; elle est gardée (comportement sourcé), et c'est un signal pour `design-equilibrage`.
- **sans R196** : 16,40 ± 1,18 buts contre 14,25 ± 1,11 (les intervalles se touchent) ; de 12 à 18 m, 62,8 % [55,8 ; 69,2] de buts par tir cadré contre 49,0 % [42,2 ; 55,8]. **Dans le lot entier, R196 fait donc baisser les buts** : le gardien, presque toujours posé, est rarement pris à contre-pied, et quand il glisse encore vers le côté du ballon son élan le rapproche (R196, 2). Explication à vérifier, non démontrée.
- **`differencie`** : M0, R196 seule et M2 sont mesurées. Les quatre « M2 sans une règle » n'y ont pas été jouées (dix-huit à trente minutes chacune, une heure et demie à deux heures pour les quatre) ; règles à donner au programme : `e3,lot,c5,jo,l12,l13,-193` (puis `-194`, `-195`, `-196`), scénario `differencie`, graines 1 à 20.

### Le coût

Pas de surcoût net mesurable : un match avec le lot prend **3 min 31 s** (graine 42) et **3 min 14 s** (graine 18), contre 3 min 03 s et 3 min 32 s avec le lot 12 seul, les deux graines jouées en même temps sur la machine. Un lot `base` de dix matchs, machine libre : 751 s avec le lot 12 seul, 827 s avec le lot entier (la fin partagée avec les tests), 587 à 763 s pour les quatre ablations (le temps suit le nombre de tirs et de passes du match plus que les règles). R194 essaie neuf avancées par gardien et par pas, sans trajectoire de référence de plus ; R196 ne coûte que lorsque le gardien court (la réduction (e) du modèle du tir est alors coupée). Un lot `differencie` de vingt matchs : dix-huit minutes machine libre (R196 seule), vingt-trois à trente minutes machine partagée.

### Ce que disent les écarts (des signaux pour `design-equilibrage`, `design-tactique` et la Recherche ; rien n'a été réglé)

1. **Les buts restent dix fois le repère** : 14,25 par équipe sur `base` (table 05 : 1,2 à 1,5), 51,0 % de buts par tir dans la surface (14,7 %), 18,2 % hors surface (4,2 %). Le lot corrige ce qu'il annonce (le gardien mal placé et lancé), et cela vaut un quart des buts. Trois causes restent, nommées par les compteurs :
   - **prêt et sur la ligne, il laisse encore passer 42,5 % des tirs cadrés** [35,5 ; 49,8] (76 sur 179 ; `differencie` : 59,3 %, 150 sur 253). C'est la géométrie annoncée par la spécification (« le point près du poteau reste un but » : à 15 m et 23 m/s, Δ ≈ 2,9 m contre C ≈ 2,5 m) et les tirs de près : de 6 à 12 m, 71,4 % de buts même gardien sur la ligne (50 sur 70) ; à moins de 6 m, 100 % (20 sur 20). À voir par `design-equilibrage` (couverture de R135, vitesse du tir) et par la Recherche (conversion réelle par distance) ;
   - **il est encore à plus de 0,5 m de la ligne pour 57 % des tirs cadrés** (280 sur 489), et à 1,28 m de sa place en moyenne au pas de la frappe : sa place bouge plus vite qu'il ne la rejoint (un dribble la déplace, il la suit à 3 m/s au plus ; au départ arrêté il fait 5 m en 1,5 s environ, contre 1,22 s mesurées chez des jeunes gardiens, fiche 10). Loin de la ligne et prêt : 59,6 % de buts (133 sur 223) ;
   - **trop de tirs et trop de tirs cadrés**, que ce lot ne touche pas : 34,3 tirs par équipe (11,5 à 14), 73,0 % cadrés (35 à 41 %).
2. **De 18 à 25 m, rien ne bouge** : 30,9 % de buts par tir cadré avant et après (`base`). Le gardien y était déjà moins en retard ; sur `differencie`, 43,5 % [34,8 ; 52,6] contre 50,6 % [39,7 ; 61,5].
3. **La part des tirs hors surface remonte vers le repère** : 28,9 % [25,6 ; 32,4] contre 24,9 % (table 05 : 31,7 à 38 %) ; la distance moyenne des tirs, 14,7 m, est dans le couloir (13,6 à 16,1 m).
4. **R196 seule ne fait pas monter les buts par match, elle fait monter les buts par tir** (`base`) : 18,05 ± 2,08 buts par équipe contre 19,80 ± 1,39 (les intervalles se recouvrent), mais 60 % de buts par tir contre 55 %, et contre un gardien en course 88,2 % [84,1 ; 91,4] de buts par tir cadré (269 sur 305) contre 80,2 % [75,9 ; 83,8] (315 sur 393) ; en course et sur la ligne : 72,4 % (21 sur 29) contre 36,8 % (14 sur 38). La spécification l'annonçait : elle retire au gardien un avantage gratuit. Ce qui compense : **6 tirs de moins par équipe** (30,1 contre 36,3), surtout de 18 à 25 m (3,6 tirs cadrés par match contre 9,4 ; part hors surface 12,0 % contre 24,9 %). Sur `differencie`, R196 seule donne 26,02 buts par équipe contre 25,27 (équipe forte : 50,15 ± 2,93 contre 48,80 ± 2,73 : une hausse dans les intervalles) ; contre un gardien en course et loin de la ligne, 94,5 % [92,4 ; 96,1] de buts par tir cadré contre 91,9 % [89,5 ; 93,7] ; la part des tirs hors surface y tombe aussi (4,7 % contre 8,4 %). **Cause non établie** : le tireur voit la course du gardien (R196, 4) et la valeur d'aller plus près monte ; à vérifier par `design-equilibrage` avant de le tenir pour acquis.
5. **Le contre-pied est rare et presque toujours un but** : 1,3 tir cadré par match sur `base` (10 buts sur 13), 3,2 sur `differencie` (57 sur 63 : 90,5 % [80,7 ; 95,6]). Avec le lot entier le gardien court peu ; la règle sert surtout à ce que le tireur et l'arrêt lisent la même chose.
6. **Sur `differencie`, le lot pèse peu sur le score** : l'équipe forte tire de près (10,3 m en moyenne ; 84 à 95 % de buts par tir cadré à moins de 12 m), là où la place du gardien ne décide pas.
7. **S142 ne montre pas « à l'arrêt » au pas exact** (0,60 m/s et non 0) : R195 freine pour le pas que la passe annonce, et ce pas change d'un cran quand le receveur vient au ballon. En match, le gardien est à l'arrêt à l'arrivée de 67,4 % des passes et à 1,2 m/s ou moins pour 90,6 % ; il lui manque 0,96 m jusqu'à sa place (0,91 m avant le lot : il arrive posé, pas plus près).
8. **Aucun corner** dans les quatre journaux lus (graines 18 et 42, avec et sans le lot ; table 05 : 4,6 à 5,7 par équipe) : le ballon repoussé par le gardien est hors du lot (section 9 de la spécification). La réussite des passes n'est pas relevée par le programme de mesure.
9. **L'anomalie technique de la graine 9 disparaît avec R197** (écart 10 du lot 12). À rejouer (environ 3 min chacune ; après le `dotnet build` du programme de mesure) : `dotnet /tmp/mesure-possession/bin/mesure_valeur_de_la_possession/release/mesure_valeur_de_la_possession.dll jeu base 9 9 e3,lot,c5,jo,+186,+187,+188,+189,+190,-188` écrit « Anomalies techniques : 4 (attendu 0). » ; la même commande avec `,+197` au bout de la liste écrit « Anomalies techniques : 0 (attendu 0). ». Dans les deux rapports, la ligne « R197 » compte un joueur encore éliminé à l'ouverture de la seconde période et deux dans le délai entre deux duels.
10. **R197 seule ne change aucun des dix matchs de `base`** (M1 : les dix empreintes de M0), ni, par construction, les vingt de `differencie` à M0 (aucun joueur éliminé ni dans le délai à la pause) : M1 n'y a pas été rejouée.

**Lectures faites, à valider** (la spécification ne les tranche pas ; le code suit la lecture dite ici) : R196 est lue aussi dans les photos projetées de la valeur du jeu, avec la vitesse que le gardien a sur la photo du pas ; R193 et R194 ne jouent pas à la mise en place ; « ballon tenu » comprend le joueur qui fait une remise en jeu ; les partenaires de R194 sont lus à leur position de la photo, le passeur compris pendant une passe attendue ; dans R195, w est la norme de la vitesse du gardien ; R195 vise le pas d'arrivée que la passe annonce (voir l'écart 7) ; la mesure cumulée L1 à L4 de la section 7 de la spécification est remplacée ici par M0, M1, M2 et « M2 sans chacune », comme demandé pour cette tâche.

**Pas faits, dits tels quels** : les quatre « M2 sans une règle » sur `differencie` (coût : une heure et demie à deux heures) ; la réponse du contrôleur de réalisme sur deux matchs (critère de fin de la spécification : c'est son travail) ; la réussite des passes et les corners par le programme de mesure ; l'historique de `specs/modele-de-donnees.md` et de `01-etapes-1-2.md` ne porte pas de ligne pour le lot 12 (celle du lot 13 y est), ce qui revient à `design-technique`.

## Le lot 14 : fermer le tireur (R198 à R201, 2026-12-22 : codé, éteint par défaut)

Spécification : `specs/moteur-de-match/14-lot-fermer-le-tireur.md` (elle répond à ce que le lot 13 laisse : le tireur est trop peu gêné). Quatre règles, **un interrupteur chacune, toutes éteintes dans le jeu**. **Aucune valeur de réglage nouvelle** (271 valeurs, comme avant ; 272 depuis le lot 14b, 280 depuis le lot 15) : le lot relit quatre valeurs existantes (`axe.distance_danger`, `ligne.ecart_recul`, `pression.rayon`, `placement.allure_base` ; tableau de `specs/moteur-de-match/01-etapes-1-2.md`). Hasard : aucun tirage ajouté ni retiré.

| Règle (nom dans `regles_allumees`) | Ce qu'elle fait | Où |
|---|---|---|
| R198 (`defense_lit_l_arrivee`) | Pendant une passe au sol attendue qui arrive à 25 m ou moins du but, la défense se place d'après l'endroit où la passe arrive, plus d'après le ballon en vol : la zone de danger, le couvreur, le fermeur de l'axe, le bloc, le recul de la ligne, les menaces. Le receveur n'est plus à garder si un désigné sort sur lui. Passe coupée, déviée ou contrôlée : on relit le ballon. Sans effet si `axe.distance_danger` vaut 0 | Décision (`Lot14.cs`, `ProtegerLAxe.cs`, `DefenseCollective.cs`) |
| R199 (`fermeture_des_la_frappe`) | Quand la passe arrive près du but (à 24,5 m ou moins de la ligne), le premier défenseur non dépassé qui peut arriver sort dès la frappe de la passe, même s'il arrivera après le ballon. Il reste désigné jusqu'à la réception. S'il n'est pas « à temps » au sens de R126, il ferme sans se jeter (il vise le point de cadrage, côté but, jamais le ballon). Aucun candidat : le choix de R126. Sans effet sans R126 | Décision (`Lot14.cs`, `PresserSurLaPasse.cs`) |
| R200 (`pression_de_face`) | Pour un tir seulement, un adversaire gêne selon sa place : entièrement s'il est devant le tireur sur la ligne du but, de moins en moins vers le côté (cosinus de l'angle), plus du tout de côté ou dans le dos. Le pied fermé (R132) se lit aussi parmi les seuls adversaires de devant. Le tireur le sait (sa chance estimée en tient compte). Passes, contrôles et décision sous pression : inchangés | État (`ModeleDuTir.cs`), lue par la Décision et par la Physique (`TirEtGardien.cs`) |
| R201 (`retour_defensif`) | Un milieu ou un attaquant plus haut que le ballon, quand le ballon est dans sa moitié de terrain et que sa place est derrière le ballon, y revient plus vite : son allure de placement (réglée par `rigueur_replacement`) plus 0,30, au plus 1. Cran 1 : 0,70 au lieu de 0,40 ; cran 3 : 1 au lieu de 0,70 ; cran 5 : 1, inchangé. Cible et motif inchangés. Sans effet sans R107 | Décision (`Lot14.cs`, `DecisionDesJoueurs.cs`) |

Modules touchés hors de la Décision et de la Physique : l'État (`ModeleDuTir.cs`, `InterrupteursDuLot14.cs`, `CompteursDuLot14.cs`), le moteur (`MoteurAgents.cs`), les Données (`LectureDesSituations.cs` : les quatre noms), la Commande et le Lot (l'option, le bloc de compteurs), le programme de mesure. Dans la Physique : `TirEtGardien.cs` (les compteurs au pas de la frappe ; R200 y passe par le modèle du tir, sans code propre).

**Pour l'allumer** : dans une situation, la clé `regles_allumees` accepte les quatre noms ; dans `./simu match`, `./simu rejouer` et `./simu lot --differencie`, l'option `--avec-lot-14` allume les quatre, **toujours avec les dix options d'avant** (chantiers 1 à 5, corrections, valeur de la possession, jeu ouvert, lots 12 et 13 ; pas `--avec-sortie-gardee` ; sinon elle est refusée, et le message donne la commande entière à écrire) ; dans les tests, `MoteurAgents.AvecLot14` (les quatre) ou une propriété par règle (`AvecDefenseQuiLitLArrivee`, `AvecFermetureDesLaFrappe`, `AvecPressionDeFace`, `AvecRetourDefensif`).

**Éteint dans le jeu** (vérifié le 2026-12-22, après le code, en rejouant chaque match) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; `--avec-fermeture-des-lignes` `abde.a9d4.c182` ; les chantiers 1 à 4 ensemble `c76d.2df9.9e10` ; avec `--avec-corrections-du-diagnostic` `fa94.50ba.c2cc` ; avec `--avec-contacts-et-duels` (sans les corrections) `e78e.95e7.0e18` ; avec `--avec-valeur-de-la-possession` `a1e5.bfaf.ff72` ; tout ce qui précède le jeu ouvert `b011.9de0.71f5` ; avec `--avec-jeu-ouvert` `a9e4.05d9.376f` ; avec `--avec-lot-12` `f6c4.ac64.8fb7` (graine 18 : `996e.5773.52fa`) ; avec `--avec-lot-13` `f3cb.04d7.0807` (graine 18 : `19a1.4cf0.60ef`). L'empreinte des réglages ne change pas (aucune valeur nouvelle). Les compteurs du lot se relèvent aussi lot éteint ; ils ne changent aucune empreinte.

```
Commande à copier : ./simu match --graine 42 --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert --avec-lot-12 --avec-lot-13 --avec-lot-14
Ce que tu dois voir : Match joué : 39419 pas simulés, 4291 événements.
                      Empreinte : 8cc6.783c.62e7
                      Lot 14 (R198 à R201 : pendant la passe la défense se place face à l'endroit où elle arrive, près du but le premier arrivé sort dès la frappe, seul un défenseur placé devant le tireur le gêne, les milieux dépassés reviennent en courant) allumé par l'option --avec-lot-14 : éteint dans le jeu, l'empreinte n'est pas celle du jeu.
                      tout en bas, le bloc « Lot 14 (R198 à R201 ; compteurs hors journal, des signaux, jamais des cibles) : règles allumées : R198, R199, R200, R201. », puis les lignes (a) à (g)
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Graine 18, mêmes options : `3cc4.300d.399a` (39391 pas, 4205 événements). `./simu rejouer --graine 42 --sans-ouvrir` suivi des onze mêmes options répond `Identique au journal enregistré : OUI`. Sans `--avec-lot-14` (les dix autres options seulement), il répond `Identique au journal enregistré : NON` : le lot ne change pas l'en-tête du journal, seulement le match. Le refus, à essayer : `./simu match --graine 42 --avec-lot-14` répond `ERREUR : L'option --avec-lot-14 exige aussi […]`, puis `Il manque : …` et `Commande entière à écrire : …`. Dans un lot : `./simu lot --matchs 1 --differencie` suivi des onze options écrit le même bloc et range son rapport dans un dossier dont le nom finit par `-lot-13-lot-14-graines-1-a-1` ; sans `--differencie`, l'option est refusée.

Quand aucune règle du lot n'est allumée, `./simu match` n'écrit pas le bloc « Lot 14 ».

### Les compteurs (bloc « Lot 14 », hors journal ; clés `lot_14.*` dans un lot)

**Au pas de chaque frappe**, par distance du tireur au but (moins de 6 m, 6 à 12, 12 à 18, 18 à 25, 25 m et plus). (a) **Qui est près du tireur** : la distance du défenseur de champ le plus proche, et du plus proche **devant** lui (du côté du but visé) ; la part à 2 m et à 4 m ou moins. (b) **Qui est sur le chemin du ballon** : les défenseurs de champ dans le triangle que font le tireur et les deux poteaux (aucun, un, deux et plus ; c'est le centre du joueur qui compte) ; pour chaque cas, les tirs, les buts, les tirs contrés. (c) **Le temps qu'on lui laisse** : le délai entre l'obtention du ballon et le tir ; pour les tirs à 0,3 s ou moins après une passe au sol attendue : y avait-il un désigné pendant le vol, un couvreur, et sinon ce qui manquait au choix de R126. (d) **La pression lue par le tir**, calculée des deux façons (R35 et R200). **Pendant le jeu** : (e) à l'arrivée d'une passe attendue près du but : un désigné pendant le vol, sa distance au point de cadrage à l'arrivée, celle du couvreur à son point, un corps dans le triangle vu du point d'arrivée ; (f) **R199** : les désignations faites pendant un vol, dont celles que R126 aurait refusées, et les changements de désigné pendant un vol ; (g) **R201** : les joueurs-pas où la règle joue (éteinte : où elle jouerait), et, au pas de la frappe, les milieux et attaquants de l'équipe qui défend plus près de leur but que le ballon.

### Les compteurs AVANT le lot (lot éteint, `base`, graines 3 à 12, 686 tirs) : le diagnostic est confirmé

La spécification demandait de relever les compteurs avant de coder les règles, et de s'arrêter si la plupart des tirs pris à 0,3 s ou moins avaient déjà un désigné pendant le vol. Relevé du 2026-12-22 (`mesures_lot_14/L0-base.txt` ; mêmes dix empreintes que la mesure M2 du lot 13 : les compteurs ne changent rien) :

- **(a)** le défenseur le plus proche du tireur est à **3,31 m** en moyenne (à 2 m ou moins : 19,7 % [16,9 ; 22,8]) ; le plus proche **devant** lui à **4,51 m** (à 4 m ou moins : 48,5 % [44,8 ; 52,3]) ;
- **(b)** **aucun défenseur dans le triangle tireur–poteaux : 84,4 % [81,5 ; 86,9] des tirs** (buts 42,0 %, contrés 7,4 %) ; un : 14,7 % (buts 37,6 %, contrés 30,7 %) ;
- **(c)** 64,6 % [60,9 ; 68,1] des tirs partent à 0,3 s ou moins de l'obtention du ballon ; 91,6 % d'entre eux suivent une passe au sol attendue, et **pendant le vol de cette passe un désigné ne sortait que dans 9,1 % [6,7 ; 12,3] des cas** (37 sur 406), un couvreur dans 9,1 % ; sans désigné, ce qui manquait à R126 : « à portée mais pas à temps » dans 94,9 % des cas (350 sur 369) ;
- **(d)** 69,4 % des tirs sous pression au sens de R35, 48,5 % au sens de R200 ;
- **(e)** 179,5 passes attendues par match arrivent près du but ; un désigné pendant le vol : 11,1 % [9,7 ; 12,6] ; à l'arrivée, le désigné est à 5,09 m de son point de cadrage ;
- **(g)** au pas de la frappe, 0,06 milieu ou attaquant sur 6 est plus près de son but que le ballon.

Le diagnostic de la spécification tient donc : la défense ne sort pas pendant la passe (elle n'est « pas à temps »), et le triangle est vide. Les règles ont été codées ensuite.

### Les 40 situations S147 à S152 (graine 1)

`./simu situation NOM --graine 1 --sans-ouvrir` ; chaque fichier dit dans sa `description` ce qu'on doit voir. Fabriquées par `python3 specs/moteur-de-match/calculs/ecrire_situations_s147_s152.py` (textes dans `textes_situations_s147_s152.json`). Repère du but que garde A : (profondeur depuis la ligne ; largeur), en mètres. **Quand une scène ne montrait pas son constat, ses positions ont été changées, jamais une valeur ; c'est dit dans sa description et ci-dessous.** Il n'y a pas de fichier `s150` : c'est un test direct du modèle du tir.

| Scène (variantes) | Règle | Ce que le moteur montre | Nombres de la spécification |
|---|---|---|---|
| `s147` (`-sans-regle`, `-coupee`, `-en-retrait`, `-en-retrait-sans-regle`) | R198 | B7 passe de (20 ; −12) vers (16 ; 0) ; B10 reçoit au pas 12 en (15,84 ; 0,48). A5 est désigné dans les deux cas. Allumée : A4 **couvre** du pas 2 au pas 14 et va vers (10 ; 0) ; au pas 14 il est en **(10,18 ; −0,64), dans le triangle** de B10 et des poteaux. `sans-regle` : A4 **marque** B10, en (11,01 ; −1,29) au pas 14, **hors du triangle**. `coupee` : A6 coupe au pas 6, la défense relit le vrai ballon au pas 7. `en-retrait` (arrivée à 30 m) : le même journal avec et sans la règle | K = (10 ; 0) et « dedans » : retrouvés ((10,3 ; −1,2) annoncé). **Écart** : sans la règle, la spécification annonçait A4 courant vers (14,9 ; −8,9), du côté du passeur ; le moteur lui donne un marquage du receveur. Le constat (dehors) tient, pas le mécanisme. Ici B10 ne tire pas (il temporise puis rend le ballon) |
| `s148` (`-sans-regle`, `-loin-du-but`, `-depasse`, `-depasse-sans-regle`) | R199 | A5 posté en (13 ; 4,5), trop loin pour être à temps. Allumée : **A5 sort dès le pas 2** (« cadrage »), A4 couvre ; B10 reçoit sous pression (0,37) ; quand il tire (pas 14) A5 est à **2,0 m devant lui et contre le tir**. `sans-regle` : personne ne sort pendant le vol, réception sans pression, A5 à **5,1 m** au tir (le tir est contré par A4, resté dans l'axe). `loin-du-but` (arrivée à 30 m) : personne ne sort, même journal que sans la règle. `depasse` : A5 est plus haut que le receveur, c'est A4 qui sort | « 2,9 m » annoncé : **2,0 m** (A5 coupe vers le point de cadrage, il arrive plus près). « 4,5 m » sans la règle : 5,1 m. **Scène ajustée** (`depasse`) : A5 en (17,5 ; 3) au lieu de (18 ; 1), et un gardien figé, sinon B10 est hors-jeu puis A5 coupe la passe |
| `s149` (`-sans-regle`) | R198 et R199 | B10 court déjà vers (16 ; 6) ; il reçoit au pas 13. Allumées : A5, désigné au pas 2, le reste jusqu'à la réception (aucun changement de désigné), A4 couvre tout le vol ; au tir (pas 15) A5 est à **2,3 m** devant B10. `sans-regle` : personne ne sort ni ne couvre pendant le vol, A5 est à **6,0 m** | Retrouvé (compteur (f) des changements : 0) |
| S150 (pas de fichier : test `S150_R200_DeFaceDeDos`) | R200 | Tireur en (14 ; 0), un adversaire à 2 m. Devant : pression 0,50, E = 1,50 ; à 45° : 0,35 et 1,35 ; de côté et derrière : 0 et 1,00 ; sans la règle : 1,50 partout. Derrière du côté du pied fort : pied fort (allumée), pied faible (sans la règle). Une passe : 1,50 dans les deux cas | Retrouvés |
| `s151` (`-sans-regle`, `-cran-1`, `-cran-1-sans-regle`, `-cran-5`, `-cran-5-sans-regle`, `-reste-devant`, `-camp-adverse`) | R201 | B10 avance avec le ballon de (40 ; 3) à (36 ; 3) ; A8, milieu, part de (48 ; −6), sa place est en (34 ; −5). Allumée, cran 3 : il revient à **7 m/s**, à la hauteur du ballon au pas 25 ; `sans-regle` : **4,9 m/s**, au pas 30. `cran-1` : 4,9 m/s (2,8 sans la règle). `cran-5` : 7 m/s avec et sans. `reste-devant` et `camp-adverse` : la règle ne joue pas, même journal que sans elle | Vitesses retrouvées. **Scène ajustée** : reculée de 18 m (la spécification la posait à 22 m du but, dans la zone de danger, où A8 reçoit un rôle et court déjà) ; A5, membre de la ligne, est le désigné |
| `s152-s50`, `-s79`, `-s85` à `-s87`, `-s95` à `-s102`, `-s105`, `-s127` à `-s129`, `-s140` à `-s142` | toutes | Dix-sept scènes : la même empreinte que la scène d'origine. **S95** : le constat tient (la ligne recule) ; seule la dispersion du tir final change (R200 seule : A3, éliminé, est derrière le tireur). **S100** : le constat tient (même conduite décidée au pas 2) ; A10 tire ensuite au pas 12 (R200 seule : B4, éliminé, est dans son dos, le tir vaut plus). **S129** : le constat tient (mêmes rôles) ; B9, couvreur dépassé, revient plus vite (R201 seule) | « les scènes d'avant tiennent ». S126 n'a pas de fichier (elle attend R178) |

```
Commande à copier : ./simu situation s148 --graine 1
Ce que tu dois voir : Situation jouée : 40 pas simulés, 11 événements.
                      Empreinte : d8bf.25d3.755d
                      dans la page, pendant que la passe roule vers le joueur 10 de B, le défenseur 5 de A sort sur lui ; au tir (1,4 s) il est à deux mètres, devant, et le tir est contré
                      puis ./simu situation s148-sans-regle --graine 1 : Empreinte : c73d.ee81.a5c4, le défenseur 5 recule vers son but pendant la passe, il est à cinq mètres au tir
Si tu vois autre chose : copie le message et donne-le au CEO.
```

### Ce que mesurent les lots (`base`, graines 3 à 12 ; `differencie`, graines 1 à 20 ; mesure du 2026-12-22 ; des constats, jamais des cibles)

Programme : `specs/moteur-de-match/calculs/mesure_valeur_de_la_possession` (règles `e3,lot,c5,jo,l12,l13` pour tout ce qui précède le lot, puis `l14` pour les quatre règles, `+198`… pour en allumer une, `-198`… pour en retirer une). Il écrit le bloc « Lot 14 », **règles éteintes aussi** (c'est le « avant »), et une ligne `ABLATION14`. Les rapports bruts sont gardés dans `specs/moteur-de-match/calculs/mesures_lot_14/` et les tableaux se refont par :

```
Commande à copier (depuis la racine du dépôt) : python3 specs/moteur-de-match/calculs/tableau_lot_14.py
Ce que tu dois voir : « ### base » puis deux tableaux de sept lignes, « ### differencie » puis deux tableaux de trois lignes : ceux qui suivent
Si tu vois autre chose : copie le message et donne-le au CEO.
```

**Lecture de l'ablation** (consigne du CTO) : chaque règle est mesurée **seule** par-dessus le lot 13, puis le lot entier ; ce n'est pas le cumul L1 à L4 de la section 7 de la spécification. Sur `differencie`, seuls le lot 13 seul et le lot entier sont mesurés (pour limiter le temps). Aucune anomalie technique dans aucune mesure.

**Scénario `base`** (deux équipes égales, graines 3 à 12) :

| Étape | Matchs | Tirs par équipe | Buts par équipe | Cadrés | Contrés | Hors surface | Distance des tirs | Buts par tir, dans la surface | Buts par tir, hors surface | Fautes par équipe | Durée |
|---|---|---|---|---|---|---|---|---|---|---|---|
| **Table 05 (réel)** | — | 11,5 à 14 | 1,2 à 1,5 | 35 à 41 % | sans source (L32) | 31,7 à 38 % | 13,6 à 16,1 m | 14,7 % | 4,2 % | 10,7 à 13 | — |
| Lot 13 seul (lot 14 éteint) | 10 | 34,30 ± 2,04 | 14,25 ± 1,11 | 73,0 % [69,6 ; 76,2] | 10,8 % [8,7 ; 13,3] | 28,9 % [25,6 ; 32,4] | 14,7 m | 51,0 % [46,6 ; 55,4] | 18,2 % [13,4 ; 24,1] | 9,25 ± 0,94 | 708 s |
| + R198 seule | 10 | 34,85 ± 3,43 | 16,60 ± 1,62 | 75,5 % [72,1 ; 78,5] | 10,2 % [8,2 ; 12,7] | 28,7 % [25,5 ; 32,2] | 14,6 m | 57,5 % [53,2 ; 61,8] | 23,0 % [17,7 ; 29,3] | 9,35 ± 1,23 | 675 s |
| + R199 seule | 10 | 31,95 ± 2,19 | 12,00 ± 1,33 | 66,8 % [63,1 ; 70,4] | 14,2 % [11,7 ; 17,2] | 32,6 % [29,0 ; 36,3] | 15,4 m | 47,3 % [42,7 ; 52,0] | 17,3 % [12,8 ; 23,0] | 9,40 ± 1,27 | 692 s |
| + R200 seule | 10 | 36,65 ± 2,64 | 15,95 ± 1,83 | 73,0 % [69,7 ; 76,1] | 12,6 % [10,3 ; 15,1] | 31,1 % [27,9 ; 34,5] | 15,3 m | 52,3 % [47,9 ; 56,6] | 24,1 % [19,0 ; 30,1] | 8,55 ± 1,10 | 708 s |
| + R201 seule | 10 | 32,60 ± 2,55 | 14,60 ± 1,76 | 71,2 % [67,6 ; 74,5] | 13,2 % [10,8 ; 16,0] | 30,7 % [27,3 ; 34,3] | 14,9 m | 55,1 % [50,5 ; 59,6] | 21,5 % [16,4 ; 27,7] | 9,95 ± 1,14 | 798 s |
| Lot 14 entier (R198 à R201) | 10 | 30,45 ± 1,87 | 12,55 ± 1,19 | 73,4 % [69,8 ; 76,8] | 12,5 % [10,1 ; 15,3] | 34,0 % [30,3 ; 37,8] | 15,8 m | 49,3 % [44,4 ; 54,1] | 25,6 % [20,1 ; 32,0] | 9,35 ± 1,23 | 833 s |

| Étape | Défenseur le plus proche du tireur | à 2 m ou moins | Le plus proche devant lui | devant, à 4 m ou moins | Un corps au moins dans le triangle tireur–poteaux | Tirs sous pression (celle que le tir lit) | Tirs à 0,3 s ou moins de l'obtention | dont, après une passe attendue : un désigné pendant le vol | Passes arrivées près du but : un désigné pendant le vol | Désigné à l'arrivée : distance à K* | Milieux et attaquants derrière le ballon, par tir |
|---|---|---|---|---|---|---|---|---|---|---|---|
| **Table 05 (réel)** | — | — | — | — | — | environ 65 % (L27) | — | — | — | — | — |
| Lot 13 seul (lot 14 éteint) | 3,31 m | 19,7 % [16,9 ; 22,8] (135 sur 686) | 4,51 m | 48,5 % [44,8 ; 52,3] (333 sur 686) | 15,6 % [13,1 ; 18,5] (107 sur 686) | 69,4 % [65,8 ; 72,7] (476 sur 686) | 64,6 % [60,9 ; 68,1] (443 sur 686) | 9,1 % [6,7 ; 12,3] (37 sur 406) | 11,1 % [9,7 ; 12,6] (199 sur 1795) | 5,09 m | 0,06 sur 6,00 |
| + R198 seule | 3,47 m | 17,4 % [14,7 ; 20,3] (121 sur 697) | 4,66 m | 45,8 % [42,1 ; 49,5] (319 sur 697) | 13,8 % [11,4 ; 16,5] (96 sur 697) | 65,7 % [62,1 ; 69,1] (458 sur 697) | 69,7 % [66,2 ; 73,0] (486 sur 697) | 10,8 % [8,2 ; 14,0] (48 sur 445) | 15,5 % [13,9 ; 17,2] (297 sur 1919) | 5,06 m | 0,07 sur 6,00 |
| + R199 seule | 3,10 m | 25,0 % [21,8 ; 28,5] (160 sur 639) | 4,21 m | 57,1 % [53,3 ; 60,9] (365 sur 639) | 18,2 % [15,4 ; 21,3] (116 sur 639) | 74,2 % [70,6 ; 77,4] (474 sur 639) | 70,3 % [66,6 ; 73,7] (449 sur 639) | 92,1 % [89,0 ; 94,4] (363 sur 394) | 99,3 % [98,9 ; 99,6] (1808 sur 1820) | 4,26 m | 0,09 sur 6,00 |
| + R200 seule | 3,28 m | 22,4 % [19,5 ; 25,5] (164 sur 733) | 4,74 m | 46,4 % [42,8 ; 50,0] (340 sur 733) | 13,5 % [11,2 ; 16,2] (99 sur 733) | 46,4 % [42,8 ; 50,0] (340 sur 733) | 68,5 % [65,0 ; 71,7] (502 sur 733) | 10,9 % [8,4 ; 14,1] (50 sur 457) | 11,9 % [10,5 ; 13,5] (218 sur 1827) | 5,04 m | 0,05 sur 6,00 |
| + R201 seule | 3,36 m | 18,9 % [16,0 ; 22,0] (123 sur 652) | 4,51 m | 48,2 % [44,3 ; 52,0] (314 sur 652) | 15,5 % [12,9 ; 18,5] (101 sur 652) | 68,3 % [64,6 ; 71,7] (445 sur 652) | 68,7 % [65,1 ; 72,2] (448 sur 652) | 9,8 % [7,3 ; 13,1] (40 sur 407) | 12,0 % [10,5 ; 13,6] (203 sur 1698) | 4,97 m | 0,08 sur 6,00 |
| Lot 14 entier (R198 à R201) | 2,90 m | 31,0 % [27,5 ; 34,8] (189 sur 609) | 4,17 m | 57,1 % [53,2 ; 61,0] (348 sur 609) | 16,1 % [13,4 ; 19,2] (98 sur 609) | 57,1 % [53,2 ; 61,0] (348 sur 609) | 69,3 % [65,5 ; 72,8] (422 sur 609) | 94,4 % [91,7 ; 96,3] (357 sur 378) | 99,7 % [99,2 ; 99,9] (1465 sur 1470) | 4,14 m | 0,08 sur 6,00 |

**Scénario `differencie`** (équipe forte contre équipe faible, graines 1 à 20) :

| Étape | Matchs | Tirs par équipe | Buts par équipe | Cadrés | Contrés | Hors surface | Distance des tirs | Buts par tir, dans la surface | Buts par tir, hors surface | Fautes par équipe | Durée |
|---|---|---|---|---|---|---|---|---|---|---|---|
| **Table 05 (réel)** | — | 11,5 à 14 | 1,2 à 1,5 | 35 à 41 % | sans source (L32) | 31,7 à 38 % | 13,6 à 16,1 m | 14,7 % | 4,2 % | 10,7 à 13 | — |
| Lot 13 seul (lot 14 éteint) | 20 | 39,88 ± 10,89 | 23,75 ± 7,04 | 75,2 % [73,0 ; 77,2] | 16,2 % [14,5 ; 18,1] | 13,1 % [11,5 ; 14,8] | 10,8 m | 64,3 % [61,7 ; 66,8] | 28,2 % [22,6 ; 34,7] | 11,50 ± 1,25 | 1544 s |
| Lot 14 entier (R198 à R201) | 20 | 39,70 ± 11,00 | 22,88 ± 6,86 | 77,0 % [74,9 ; 79,0] | 14,0 % [12,4 ; 15,8] | 17,9 % [16,1 ; 19,8] | 11,8 m | 64,7 % [62,1 ; 67,3] | 25,0 % [20,3 ; 30,3] | 11,53 ± 1,19 | 1326 s |

| Étape | Défenseur le plus proche du tireur | à 2 m ou moins | Le plus proche devant lui | devant, à 4 m ou moins | Un corps au moins dans le triangle tireur–poteaux | Tirs sous pression (celle que le tir lit) | Tirs à 0,3 s ou moins de l'obtention | dont, après une passe attendue : un désigné pendant le vol | Passes arrivées près du but : un désigné pendant le vol | Désigné à l'arrivée : distance à K* | Milieux et attaquants derrière le ballon, par tir |
|---|---|---|---|---|---|---|---|---|---|---|---|
| **Table 05 (réel)** | — | — | — | — | — | environ 65 % (L27) | — | — | — | — | — |
| Lot 13 seul (lot 14 éteint) | 3,53 m | 26,7 % [24,6 ; 28,9] (426 sur 1595) | 5,08 m | 45,1 % [42,7 ; 47,5] (719 sur 1595) | 55,5 % [53,0 ; 57,9] (885 sur 1595) | 64,3 % [61,9 ; 66,6] (1026 sur 1595) | 59,2 % [56,8 ; 61,6] (945 sur 1595) | 9,2 % [7,4 ; 11,5] (72 sur 780) | 6,4 % [5,7 ; 7,3] (231 sur 3596) | 8,36 m | 0,60 sur 6,00 |
| Lot 14 entier (R198 à R201) | 3,15 m | 31,1 % [28,9 ; 33,4] (494 sur 1588) | 4,67 m | 50,5 % [48,0 ; 53,0] (802 sur 1588) | 47,9 % [45,4 ; 50,3] (760 sur 1588) | 50,5 % [48,0 ; 53,0] (802 sur 1588) | 61,3 % [58,9 ; 63,7] (974 sur 1588) | 91,7 % [89,6 ; 93,4] (718 sur 783) | 97,7 % [97,1 ; 98,1] (3059 sur 3132) | 6,68 m | 0,75 sur 6,00 |

**Le contrôle du comportement, par oui ou non** (`base`, lot entier contre lot 13 seul) :

1. *Le défenseur le plus proche est-il plus près du tireur à la frappe ?* **Oui** : 3,31 m → 2,90 m ; à 2 m ou moins : 19,7 % [16,9 ; 22,8] → 31,0 % [27,5 ; 34,8] ; devant lui à 4 m ou moins : 48,5 % → 57,1 %. C'est R199 qui le fait (seule : 3,10 m, 25,0 %).
2. *Y a-t-il plus souvent un corps dans le triangle ?* **Non** : 15,6 % [13,1 ; 18,5] → 16,1 % [13,4 ; 19,2]. Celui qui sort arrive près du tireur, pas sur la ligne du but.
3. *Les milieux sont-ils plus nombreux derrière le ballon ?* **Non** : 0,06 → 0,08 par tir, sur 6. R201 joue pourtant beaucoup (18 349 joueurs-pas par match) : les milieux courent, mais le tir part avant qu'ils soient revenus.

**Sur `differencie`** (lot entier contre lot 13 seul) : tirs et buts ne bougent pas (39,88 ± 10,89 → 39,70 ± 11,00 tirs ; 23,75 ± 7,04 → 22,88 ± 6,86 buts par équipe : l'équipe forte en marque 44 par match). 1. *Plus près du tireur ?* **Oui** (3,53 m → 3,15 m). 2. *Un corps dans le triangle ?* **Non, moins souvent** : 55,5 % [53,0 ; 57,9] → 47,9 % [45,4 ; 50,3], une baisse hors des deux intervalles. Cause probable, **non confirmée** : dans ce scénario l'équipe faible défend près de son but, beaucoup de défenseurs sont déjà dans l'axe, et celui qui sort sur le receveur quitte le triangle. C'est la question B de la spécification. 3. *Milieux derrière le ballon ?* À peine (0,60 → 0,75 par tir, sur 6). Quelqu'un sort pendant le vol dans 97,7 % des cas (6,4 % avant).

Ce que le lot fait de plus, sur `base` : pendant le vol d'une passe qui arrive près du but, **quelqu'un sort dans 99,7 % des cas** (11,1 % avant) ; à l'arrivée il est à 4,14 m de son point de cadrage (5,09 m avant) ; les passes qui arrivent près du but passent de 179,5 à 147,0 par match ; la part des tirs pris de 6 à 12 m baisse (27,7 % → 22,0 %) : R199 n'ouvre pas le trou que la spécification craignait. R199 fait 191 désignations par match, dont 87,7 % que R126 aurait refusées ; le désigné change pendant un vol 3,8 fois par match (il part couper le ballon, ou il devient dépassé).

### Le coût

Pas de surcoût net au-delà du bruit de la machine : un match avec le lot prend **3 min 21 s** (graine 42) et **3 min 16 s** (graine 18), contre 3 min 13 s et 2 min 51 s avec `--avec-lot-13` seul (mesure du 2026-12-22, deux matchs à la fois sur quatre cœurs, rien d'autre en marche) : + 4 % et + 15 %. Les mesures par lot disent la même chose dans le désordre (833 s contre 708 s sur `base`, 1 326 s contre 1 544 s sur `differencie`, machine plus ou moins chargée) : elles ne servent pas à juger le coût. Les compteurs, relevés aussi lot éteint, ne coûtent rien de mesurable (708 s pour les dix matchs de `base`, 827 s lors de la même mesure du lot 13).

### Ce que disent les écarts (des signaux pour `design-equilibrage`, `design-tactique` et la Recherche ; rien n'a été réglé)

Contre la table 05 (`recherche/statistiques/05-table-de-reference-du-moteur.md`), `base`, lot entier :

1. **Buts par tir dans la surface : 49,3 % [44,4 ; 54,1], réel 14,7 %** (lot 13 : 51,0 %). Le lot ne bouge pas ce chiffre. Cause nommée : le triangle reste vide dans 84 % des tirs (question 2), et un tir sans corps sur son chemin fait but 4 fois sur 10 ; 69 % des tirs partent encore à 0,3 s ou moins de l'obtention : le désigné, parti à la frappe de la passe, est encore à 4 m de son point à la réception. Le reste est hors du lot : 73 % de tirs cadrés (la dispersion), comme la spécification l'annonçait.
2. **Buts par tir hors de la surface : 25,6 % [20,1 ; 32,0], réel 4,2 %** (lot 13 : 18,2 % [13,4 ; 24,1]). Il **monte**. Cause nommée : R200 (seule : 24,1 %) : un défenseur de côté ou de dos ne gêne plus la frappe ; de loin, c'est le cas le plus fréquent.
3. **Buts par équipe : 12,55 ± 1,19, réel 1,2 à 1,5** (lot 13 : 14,25 ± 1,11). Baisse de 1,70, plus que la demi-largeur de chacun des deux lots ; à confirmer sur d'autres graines. Elle vient de R199 (seule : 12,00 ± 1,33) et du nombre de tirs.
4. **Tirs par équipe : 30,45 ± 1,87, réel 11,5 à 14** (lot 13 : 34,30 ± 2,04). Baisse de 3,85, plus que la demi-largeur de chacun des deux lots. Cause du reste : la valeur des passes vers la surface, hors de ce lot.
5. **Part cadrée : 73,4 %, réel 35 à 41 %** : inchangée ; la dispersion ballon vivant, hors de ce lot.
6. **Tirs hors de la surface : 34,0 % [30,3 ; 37,8], réel 31,7 à 38 %** (lot 13 : 28,9 %) et **distance moyenne : 15,8 m, réel 13,6 à 16,1 m** (14,7 m) : les deux entrent dans le couloir réel. Le tireur est repoussé plus loin.
7. **Tirs sous pression : 57,1 % [53,2 ; 61,0] (pression de face, celle que le tir lit), réel environ 65 %** (définition du fournisseur, non comparable terme à terme). Avec R35, lot 13 : 69,4 %.
8. **Tirs contrés : 12,5 % [10,1 ; 15,3]** (lot 13 : 10,8 %) : pas de repère réel (L32).
9. **Fautes par équipe : 9,35 ± 1,23, réel 10,7 à 13** : inchangées (9,25 ± 0,94). Les sorties tardives de R199 ne font pas de fautes en plus.
10. **Réussite des passes** (réel 77 à 86 %) : non relevée par le programme de mesure.

Trois signaux sur les règles, à lire avant de décider d'allumer le lot :

- **R198 seule fait monter les buts** : 16,60 ± 1,62 contre 14,25 ± 1,11 (l'écart dépasse les deux demi-largeurs) ; buts par tir dans la surface 57,5 % [53,2 ; 61,8] contre 51,0 % [46,6 ; 55,4] ; le défenseur le plus proche est plus loin (3,47 m). Cause probable, **non confirmée** : sans R199 personne ne sort, et la ligne, qui lit le receveur comme un porteur libre dès la frappe de la passe (R151), recule plus tôt au lieu de rester près de lui. La mesure « lot entier sans R198 » le dirait ; elle n'est pas faite (voir « Ce qui n'est pas fait »). La règle n'a pas été retirée : elle est sourcée, et la spécification la veut avec R199.
- **R200 seule fait monter les buts**, comme la spécification l'annonçait : 15,95 ± 1,83 contre 14,25 ± 1,11 (dans le bruit), tirs 36,65 ± 2,64, buts par tir hors surface 24,1 %. Ce n'est pas une raison de l'éteindre : elle retire la gêne d'un défenseur de dos.
- **R201 seule ne change rien de lisible** (buts 14,60 ± 1,76 ; milieux derrière le ballon au tir : 0,08 contre 0,06 par tir).

### Lectures à valider (À VALIDER PAR RAPHAËL)

Les trois questions de la spécification restent posées : **A.** près du but, quelqu'un sort toujours (R199), même s'il arrive après le contrôle (la mesure dit : il sort dans 99,7 % des cas, et les buts baissent un peu) ; **B.** le triangle reste vide (16 % des tirs avec un corps) : un marqueur peut-il lâcher son attaquant pour se mettre entre le tireur et le but ? ; **C.** un défenseur dans le dos ne gêne plus du tout la visée (R200) : la mesure montre que les buts de loin montent.

Lectures retenues là où la spécification ne tranche pas (dites en tête de `Lot14.cs`) :

1. R198, 4 : « un désigné sort sur lui » se lit sur la désignation du pas en cours.
2. R199, 4 : la règle « garder » s'applique dès que R199 joue pour cette passe, y compris si le désigné vient du choix de R126.
3. R199, 5 : « retenu au sens de R126 » est le test entier de R126, 1 ; dans la zone de danger le désigné cadre sans le drapeau « ferme ».
4. R201 : « ballon en jeu » est le test de R107 ; « l'allure de R28 » est celle de sa cible finale. Elle s'applique aussi au couvreur dépassé (S129).
5. R200 : tireur exactement sur le centre du but (aucune direction) : tout adversaire compte comme avec R35.
6. Compteur (b) : « dans le triangle » veut dire le centre du joueur dans le triangle, sans élargir du rayon de contre.
7. Compteur (g) : « plus près de leur but que le ballon », lu à la lettre, donne 0,06 joueur par tir : le ballon est alors à 15 m du but. Une autre lecture (derrière le ballon de moins de 10 m, par exemple) dirait autre chose.
8. L'ablation : chaque règle seule par-dessus le lot 13, pas le cumul de la section 7.

### Ce qui n'est pas fait

- Le cumul L1 à L4 et « le lot entier sans chacune » (section 7 de la spécification) : non mesurés. Le plus utile serait « sans R198 » et « sans R200 » (environ 13 minutes chacun sur `base`).
- Les ablations par règle sur `differencie` (consigne : le lot 13 seul et le lot entier seulement).
- La réussite des passes n'est pas dans le programme de mesure.
- S126 n'est pas rejouée dans S152 : elle n'avait pas de fichier (elle attendait R178 ; depuis le lot 15, c'est S157).
- Le miroir gauche-droite n'est pas testé sur S149 ni sur `s147-coupee` : un joueur libre non posté y a une place de tactique qui ne se met pas en miroir. Le miroir des deux équipes n'est testé que pour R200 (le modèle du tir), pas pour R198, R199 et R201 : les scènes ne se décrivent que du côté de A.
- Le contrôleur de réalisme n'a pas regardé deux matchs (critère de fin de la spécification) : les trois questions sont répondues par les compteurs.

## Le lot 14b : étalonnage de la précision du tireur (2026-12-23 : codé, éteint par défaut)

**Décision de Raphaël du 2026-12-23** : la précision du tireur en match n'a pas de source publiée, on l'étalonne donc **une fois**, sur la part de tirs cadrés réelle (35 à 41 %, `recherche/statistiques/05-table-de-reference-du-moteur.md`, ligne 2), **jamais sur les buts**. Il n'y a pas de fichier de spécification : la règle tient dans cette section (consigne du CTO du même jour) ; elle n'a pas de numéro de règle.

**Pourquoi il fallait étalonner.** Avant ce lot, 73,4 % des tirs étaient cadrés (réel : 35 à 41 %). La dispersion du tir (R131) vient d'études où le ballon est posé, à 11 m, sans défenseur (fiche `recherche/tactique/10-tir-et-gardien.md`). Les valeurs qui fixent la dispersion en match, et ce qu'on sait de chacune :

| Ce qui fixe la dispersion du tireur en match | Valeur | Source |
|---|---|---|
| L'exposant de la vitesse en largeur et en hauteur (`tir.exposant_h`, `tir.exposant_v`) ; le cou-de-pied (`tir.facteur_cou_de_pied`) ; le pied faible (`tir.pied_faible_h`, `tir.pied_faible_v`) | 0,505 et 2,06 ; 1,225 ; 1,37 et 1,21 | **Mesurés** (ballon posé). Ce lot n'y touche pas |
| L'écart-type de référence en largeur (`tir.sigma_h_ref`) | 2,0° | Calcul de la spécification sur un exemple de l'étude (ballon posé) ; le niveau du joueur de référence (attribut `tir` 50) est **sans source** (C2-1) |
| L'écart-type de référence en hauteur (`tir.sigma_v_ref`) | 0,7° | **Sans source** (C2-2 : marge de 0,5 m sous la barre) |
| L'effet de la pression, de la course et de la technique (le facteur E de R51 : `execution.part_pression`, `execution.part_course`, `execution.base_technique`) | 1,0 ; 0,5 ; 1,5 (la dispersion double sous pression maximale, fait une fois et demie à pleine course) | Le sens est sourcé, **l'ampleur est sans source** (C2-6, C2-7) |
| Le ballon en mouvement (qui roule, de volée, de première) | aucun terme : le moteur tire comme sur un ballon posé | **Sans source** (fiche 10 : « aucune dispersion publiée ») |
| La distance (l'erreur est un angle, la distance n'agit que par la géométrie) | — | **Sans source** (C2-3) |
| La montée de la frappe (`tir.montee_ref`, R159) : elle déplace le centre, pas la dispersion | 0,91° | **Sans source** pour la valeur (CD-3, CD-4) |
| Le déclencheur du pied faible et l'échelle de `pied_faible` | — | **Sans source** (C2-4, C2-5) |

**Ce que fait le lot.** Un seul nombre, `tir.coefficient_dispersion_match` (**4 au lot 14b, 8 depuis le 25/12** : calibrage 1, dispersion 8 adoptée ; dans `donnees/reglages/agents.json`), multiplie en match les deux écarts-types de R131, en largeur comme en hauteur, pour tous les tirs : pas un coefficient par situation. La loi mesurée reste (la dispersion grandit comme la vitesse puissance 0,505 en largeur et 2,06 en hauteur, le cou-de-pied et le pied faible dispersent davantage) : **seul le niveau bouge**. La montée de R159 et le facteur E ne changent pas. Le coefficient passe par la seule fonction qui calcule une dispersion (`ModeleDuTir.Dispersion`) : la frappe réelle (Physique) et la chance qu'estime le porteur (Décision, R133) lisent donc la même ; le tireur sait qu'il est moins précis, et il choisit sa visée et sa force en conséquence. Dans le fichier, la valeur est marquée « ÉTALONNÉ sur la part de tirs cadrés réelle, pas sur les buts, valeur sans source publiée » : **c'est la seule valeur du fichier fixée d'après une mesure du moteur**. 272 valeurs de réglage (271 avant). Hasard : aucun tirage ajouté ni retiré.

Modules touchés : l'État (`ModeleDuTir.cs`, `InterrupteursDuLot14.cs` : un cinquième interrupteur, à part des quatre règles du lot 14), le moteur (`MoteurAgents.cs`, `NomsDesReglages.cs`), la Commande (l'option, dans `match`, `rejouer`, `lot --differencie` et l'aide), le programme de mesure (règle `l14b`, argument `coef=`). **Aucune ligne dans la Décision ni dans la Physique** : elles reçoivent l'interrupteur avec ceux du lot 14.

**Pour l'allumer** : dans `./simu match`, `./simu rejouer` et `./simu lot --differencie`, l'option `--avec-lot-14b`, **toujours avec les onze options d'avant** (chantiers 1 à 5, corrections, valeur de la possession, jeu ouvert, lots 12, 13 et 14 ; pas `--avec-sortie-gardee` ; sinon elle est refusée, et le message donne la commande entière à écrire) ; dans les tests, `MoteurAgents.AvecPrecisionEtalonnee`. `--avec-lot-14` seule ne l'allume pas. Une situation ne peut pas l'allumer (aucun nom dans `regles_allumees`).

**Éteint dans le jeu** (vérifié le 2026-12-23, après le code, en rejouant chaque match) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; avec `--avec-lot-14` (et ses dix options), la 42 donne toujours `8cc6.783c.62e7` et la 18 `3cc4.300d.399a`. Allumé avec un coefficient de 1, le match est le même qu'éteint, au bit près (un test le vérifie sur cinq minutes de jeu ; vérifié aussi sur la graine 42 entière).

```
Commande à copier : ./simu match --graine 42 --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert --avec-lot-12 --avec-lot-13 --avec-lot-14 --avec-lot-14b
Ce que tu dois voir : Match joué : 39236 pas simulés, 4217 événements.
                      Empreinte : 6954.435b.5bca
                      Lot 14b (étalonnage de la précision : la dispersion de chaque tir, en largeur et en hauteur, est multipliée par tir.coefficient_dispersion_match = 4 (4 au lot 14b, 8 depuis le 25/12 ; la ligne est celle de l'époque), une valeur ÉTALONNÉE sur la part de tirs cadrés réelle, pas sur les buts, sans source publiée) allumé par l'option --avec-lot-14b : éteint dans le jeu, l'empreinte n'est pas celle du jeu.
                      plus bas, sous « Tir et gardien (R131 à R139), compteurs hors journal » : (b) Tirs frappés : 45, dont 9 du pied faible. Par part de la vitesse maximale et par surface : part 0,6, interieur : 4 cadrés, 2 non cadrés, 1 contrés ; part 0,8, interieur : 9 cadrés, 2 non cadrés, 3 contrés ; part 1, cou_de_pied : 11 cadrés, 12 non cadrés, 1 contrés.
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Graine 18, mêmes options : `e5ad.15c2.4afe` (38207 pas, 4064 événements ; 56 tirs frappés). `./simu rejouer --graine 42 --sans-ouvrir` suivi des douze mêmes options répond `Identique au journal enregistré : OUI`. Sans `--avec-lot-14b` (les onze autres options seulement), il répond `Identique au journal enregistré : NON` (empreinte du match rejoué : `8cc6.783c.62e7`, celle du lot 14) : le lot ne change pas l'en-tête du journal, seulement le match. Le refus, à essayer : `./simu match --graine 42 --avec-lot-14b` répond `ERREUR : L'option --avec-lot-14b exige aussi […]`, puis `Il manque : …` et `Commande entière à écrire : …`. Dans un lot : `./simu lot --matchs 1 --differencie` suivi des douze options range son rapport dans un dossier dont le nom finit par `-lot-13-lot-14-lot-14b-graines-1-a-1` ; sans `--differencie`, l'option est refusée. L'empreinte des réglages de l'en-tête passe de `6249.d062.6de9` à `bcef.4b41.d2f9` (une valeur de plus dans le fichier ; `tests/references/empreintes-agents.json` le dit) : elle ne compte pas dans l'empreinte du match.

### La recherche du coefficient (2026-12-23)

Méthode **fixée avant le premier essai** et écrite en tête de `specs/moteur-de-match/calculs/etalonnage_de_la_precision/recherche.py` : une dichotomie sur le lot `base` (graines 3 à 12, celles des lots 13 et 14, toutes les options jusqu'au lot 14), qui **ne lit que la part de tirs cadrés** (issue `cadre` : un but ou un arrêt ; un tir contré n'est pas cadré, comme dans la table), jamais les buts ni les arrêts. Cible : 38 %, le milieu du couloir 35 à 41 %. Arrêt dès qu'un essai tombe entre 37 et 39 %, ou quand les deux bornes sont à 0,25 ou moins l'une de l'autre ; on retient l'essai le plus proche de la cible. Sortie recopiée de `specs/moteur-de-match/calculs/etalonnage_de_la_precision/recherche-sortie.txt` :

| Coefficient essayé | Tirs cadrés (intervalle à 95 %) | Sur |
|---|---|---|
| 1 (aucun changement : la mesure du lot 14) | 73,4 % [69,8 ; 76,8] | 447 sur 609 |
| 5 | 36,3 % [32,5 ; 40,3] | 207 sur 570 |
| 3 | 52,2 % [48,0 ; 56,4] | 283 sur 542 |
| **4 (retenu)** | **39,4 % [35,5 ; 43,4]** | 230 sur 584 |
| 4,5 | 36,4 % [32,5 ; 40,5] | 202 sur 555 |
| 4,25 | 43,9 % [39,6 ; 48,2] | 222 sur 506 |

Arrêt : les bornes 4,25 et 4,5 sont à 0,25 l'une de l'autre. **Retenu : 4**, le plus proche de 38 %. Chaque essai a 0 anomalie technique ; son rapport brut est gardé à côté (`essai-coef-<k>.txt`). Un test (`TestsDuLot14b.Reglage`) vérifie que la valeur du fichier de réglages est celle de la ligne « RETENU » de cette sortie.

**À lire avec prudence, et dit tel quel** : la mesure n'est pas régulière. À 4,25, la part cadrée (43,9 %) est plus haute qu'à 4 (39,4 %), alors que la dispersion est plus grande : c'est le bruit de dix matchs (le coefficient change le déroulé de chaque match, et l'intervalle à 95 % fait plus ou moins 4 points). Une droite passée par les cinq essais de 3 à 5 mettrait 38 % vers un coefficient de 4,6 et donnerait environ 43 % à 4. **Le coefficient est donc connu à une demi-unité près (4 à 5)**, pas mieux. La règle écrite d'avance a été suivie, elle n'a pas été changée après coup.

**Contrôle sur dix graines que la recherche n'a pas vues** (`base`, graines 13 à 22, coefficient 4 du fichier ; `specs/moteur-de-match/calculs/mesures_lot_14b/L14b-base-graines-13-a-22.txt`, 0 anomalie technique) : **44,3 % [40,2 ; 48,5]** de tirs cadrés (245 sur 553), au-dessus du couloir ; son intervalle n'y touche que par le bas. Les vingt matchs `base` ensemble (graines 3 à 22) : 41,8 % [38,9 ; 44,7] (475 sur 1137), au bord haut du couloir. C'est ce que la droite annonçait : **à 4, la vraie part cadrée est sans doute vers 42 %, un peu haute ; un coefficient vers 4,5 serait sans doute plus juste.** Le coefficient n'a **pas** été retouché d'après ce contrôle : ce serait un deuxième étalonnage, et la décision dit « une fois ». Les autres mesures de ce contrôle sont celles des graines 3 à 12, au bruit près : 27,65 ± 2,27 tirs et 6,10 ± 1,06 buts par équipe, 29,7 % [25,4 ; 34,5] de buts par tir dans la surface, 4,2 % [2,1 ; 8,4] hors de la surface, 50,6 % [44,4 ; 56,8] des tirs cadrés arrêtés.

Pour refaire la recherche (environ un quart d'heure par essai sur 4 cœurs ; les essais déjà gardés sont relus, pas rejoués : pour tout rejouer, effacer les fichiers `essai-coef-*.txt`) :

```
Commande à copier, depuis la racine du dépôt :
    dotnet build -c Release specs/moteur-de-match/calculs/mesure_valeur_de_la_possession --artifacts-path /tmp/mesure-possession
    python3 specs/moteur-de-match/calculs/etalonnage_de_la_precision/recherche.py
Ce que tu dois voir : une ligne par essai (« k = 4 : 230 cadrés sur 584 tirs, 39,4 % [35,5 ; 43,4] »), puis « RETENU : k = 4 (39,4 % [35,5 ; 43,4] de tirs cadrés, 230 sur 584 ; dans le couloir). »
Si tu vois autre chose : copie le message et donne-le au CEO.
```

### Ce que donne l'étalonnage, sans rien régler d'autre (2026-12-23)

Mesures faites **après** avoir écrit 4 dans le fichier, avec le coefficient du fichier : `base` graines 3 à 12 (10 matchs, 20 équipes-matchs) et `differencie` graines 1 à 20 (20 matchs). Rapports bruts dans `specs/moteur-de-match/calculs/mesures_lot_14b/` (0 anomalie technique dans chacun) ; tableaux refaits par `python3 specs/moteur-de-match/calculs/tableau_lot_14b.py`. Moyennes par équipe et par match (± la demi-largeur de l'intervalle à 95 %), parts avec leur intervalle à 95 %. **Seule la part cadrée du lot `base` a été réglée : tout le reste est un constat, un signal, jamais une cible.** Peu de matchs (10 et 20, pas 200) : les intervalles sont donnés pour cela.

**Scénario `base`, graines 3 à 12 (deux équipes de même niveau)**

Lot 14 + étalonnage (lot 14b) : tir.coefficient_dispersion_match = 4 (fichier de réglages ; 4 au lot 14b, 8 depuis le 25/12 : les mesures de cette section sont celles de 4).

| Étape | Matchs | Tirs par équipe | Cadrés par équipe | Part cadrée | Buts par équipe | Contrés | Hors surface | Distance des tirs | Buts par tir, dans la surface | Buts par tir, hors surface | Arrêts par équipe | Part des cadrés jugés qui sont arrêtés |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| **Table 05 (réel)** | — | 11,5 à 14 (L1) | 4,0 à 5,5 (L2) | 35 à 41 % (L2) | 1,2 à 1,5 (L3) | sans source (L32) | 31,7 à 38 % (L4, L5) | 13,6 à 16,1 m (L28) | 14,7 % (L4) | 4,2 % (L4) | 2,5 à 4,3 (calcul : cadrés − buts) | 62 à 78 % (calcul : 1 − buts ÷ cadrés) |
| Lot 14 (étalonnage éteint) | 10 | 30,45 ± 1,87 | 22,35 | 73,4 % [69,8 ; 76,8] (447 sur 609) | 12,55 ± 1,19 | 12,5 % [10,1 ; 15,3] | 34,0 % [30,3 ; 37,8] | 15,8 m | 49,3 % [44,4 ; 54,1] | 25,6 % [20,1 ; 32,0] | 9,80 | 43,8 % [39,3 ; 48,5] (196 sur 447) |
| Lot 14 + étalonnage (lot 14b) | 10 | 29,20 ± 2,43 | 11,50 | 39,4 % [35,5 ; 43,4] (230 sur 584) | 6,05 ± 1,07 | 24,0 % [20,7 ; 27,6] | 29,5 % [25,9 ; 33,3] | 14,6 m | 26,9 % [22,9 ; 31,4] | 5,8 % [3,2 ; 10,4] | 5,55 | 48,3 % [41,9 ; 54,7] (111 sur 230) |

| Bande de distance au but | Étape | Tirs | Part des tirs | Cadrés (ceux que le gardien juge) | Buts par tir | Arrêtés, sur les cadrés |
|---|---|---|---|---|---|---|
| moins de 6 m | Lot 14 (étalonnage éteint) | 14 | 2,3 % | 85,7 % [60,1 ; 96,0] (12 sur 14) | 85,7 % [60,1 ; 96,0] (12 sur 14) | 0,0 % [0,0 ; 24,3] (0 sur 12) |
| moins de 6 m | Lot 14 + étalonnage (lot 14b) | 48 | 8,2 % | 66,7 % [52,5 ; 78,3] (32 sur 48) | 60,4 % [46,3 ; 73,0] (29 sur 48) | 12,5 % [5,0 ; 28,1] (4 sur 32) |
| 6 à 12 m | Lot 14 (étalonnage éteint) | 134 | 22,0 % | 81,3 % [73,9 ; 87,0] (109 sur 134) | 64,9 % [56,5 ; 72,5] (87 sur 134) | 20,2 % [13,7 ; 28,7] (22 sur 109) |
| 6 à 12 m | Lot 14 + étalonnage (lot 14b) | 115 | 19,7 % | 60,0 % [50,9 ; 68,5] (69 sur 115) | 38,3 % [29,9 ; 47,4] (44 sur 115) | 36,2 % [25,9 ; 48,0] (25 sur 69) |
| 12 à 18 m | Lot 14 (étalonnage éteint) | 269 | 44,2 % | 74,0 % [68,4 ; 78,9] (199 sur 269) | 39,0 % [33,4 ; 45,0] (105 sur 269) | 47,2 % [40,4 ; 54,2] (94 sur 199) |
| 12 à 18 m | Lot 14 + étalonnage (lot 14b) | 274 | 46,9 % | 36,5 % [31,0 ; 42,3] (100 sur 274) | 14,2 % [10,6 ; 18,9] (39 sur 274) | 61,0 % [51,2 ; 70,0] (61 sur 100) |
| 18 à 25 m | Lot 14 (étalonnage éteint) | 165 | 27,1 % | 64,8 % [57,3 ; 71,7] (107 sur 165) | 26,1 % [20,0 ; 33,2] (43 sur 165) | 59,8 % [50,3 ; 68,6] (64 sur 107) |
| 18 à 25 m | Lot 14 + étalonnage (lot 14b) | 136 | 23,3 % | 19,1 % [13,4 ; 26,5] (26 sur 136) | 6,6 % [3,5 ; 12,1] (9 sur 136) | 69,2 % [50,0 ; 83,5] (18 sur 26) |
| 25 m et plus | Lot 14 (étalonnage éteint) | 27 | 4,4 % | 74,1 % [55,3 ; 86,8] (20 sur 27) | 14,8 % [5,9 ; 32,5] (4 sur 27) | 80,0 % [58,4 ; 91,9] (16 sur 20) |
| 25 m et plus | Lot 14 + étalonnage (lot 14b) | 11 | 1,9 % | 27,3 % [9,7 ; 56,6] (3 sur 11) | 0,0 % [0,0 ; 25,9] (0 sur 11) | 100,0 % [43,8 ; 100,0] (3 sur 3) |

**Scénario `differencie`, graines 1 à 20 (équipes de niveaux différents)**

Lot 14 + étalonnage (lot 14b) : tir.coefficient_dispersion_match = 4 (fichier de réglages ; 4 au lot 14b, 8 depuis le 25/12 : les mesures de cette section sont celles de 4).

| Étape | Matchs | Tirs par équipe | Cadrés par équipe | Part cadrée | Buts par équipe | Contrés | Hors surface | Distance des tirs | Buts par tir, dans la surface | Buts par tir, hors surface | Arrêts par équipe | Part des cadrés jugés qui sont arrêtés |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| **Table 05 (réel)** | — | 11,5 à 14 (L1) | 4,0 à 5,5 (L2) | 35 à 41 % (L2) | 1,2 à 1,5 (L3) | sans source (L32) | 31,7 à 38 % (L4, L5) | 13,6 à 16,1 m (L28) | 14,7 % (L4) | 4,2 % (L4) | 2,5 à 4,3 (calcul : cadrés − buts) | 62 à 78 % (calcul : 1 − buts ÷ cadrés) |
| Lot 14 (étalonnage éteint) | 20 | 39,70 ± 11,00 | 30,57 | 77,0 % [74,9 ; 79,0] (1223 sur 1588) | 22,88 ± 6,86 | 14,0 % [12,4 ; 15,8] | 17,9 % [16,1 ; 19,8] | 11,8 m | 64,7 % [62,1 ; 67,3] | 25,0 % [20,3 ; 30,3] | 8,03 | 26,2 % [23,9 ; 28,8] (321 sur 1223) |
| Lot 14 + étalonnage (lot 14b) | 20 | 31,05 ± 7,94 | 19,18 | 61,8 % [59,0 ; 64,4] (767 sur 1242) | 15,20 ± 4,64 | 19,4 % [17,3 ; 21,7] | 10,5 % [8,9 ; 12,3] | 9,5 m | 53,6 % [50,7 ; 56,5] | 9,2 % [5,4 ; 15,4] | 4,22 | 22,0 % [19,2 ; 25,1] (169 sur 767) |

| Bande de distance au but | Étape | Tirs | Part des tirs | Cadrés (ceux que le gardien juge) | Buts par tir | Arrêtés, sur les cadrés |
|---|---|---|---|---|---|---|
| moins de 6 m | Lot 14 (étalonnage éteint) | 332 | 20,9 % | 82,8 % [78,4 ; 86,5] (275 sur 332) | 80,7 % [76,1 ; 84,6] (268 sur 332) | 4,7 % [2,8 ; 7,9] (13 sur 275) |
| moins de 6 m | Lot 14 + étalonnage (lot 14b) | 454 | 36,6 % | 76,7 % [72,5 ; 80,3] (348 sur 454) | 72,9 % [68,6 ; 76,8] (331 sur 454) | 6,9 % [4,7 ; 10,1] (24 sur 348) |
| 6 à 12 m | Lot 14 (étalonnage éteint) | 586 | 36,9 % | 79,9 % [76,4 ; 82,9] (468 sur 586) | 68,3 % [64,4 ; 71,9] (400 sur 586) | 15,0 % [12,0 ; 18,5] (70 sur 468) |
| 6 à 12 m | Lot 14 + étalonnage (lot 14b) | 412 | 33,2 % | 62,1 % [57,4 ; 66,7] (256 sur 412) | 50,5 % [45,7 ; 55,3] (208 sur 412) | 19,1 % [14,8 ; 24,4] (49 sur 256) |
| 12 à 18 m | Lot 14 (étalonnage éteint) | 395 | 24,9 % | 71,9 % [67,3 ; 76,1] (284 sur 395) | 44,1 % [39,2 ; 49,0] (174 sur 395) | 40,1 % [34,6 ; 45,9] (114 sur 284) |
| 12 à 18 m | Lot 14 + étalonnage (lot 14b) | 257 | 20,7 % | 49,4 % [43,4 ; 55,5] (127 sur 257) | 22,2 % [17,5 ; 27,6] (57 sur 257) | 56,7 % [48,0 ; 65,0] (72 sur 127) |
| 18 à 25 m | Lot 14 (étalonnage éteint) | 206 | 13,0 % | 72,3 % [65,9 ; 78,0] (149 sur 206) | 27,2 % [21,6 ; 33,6] (56 sur 206) | 63,1 % [55,1 ; 70,4] (94 sur 149) |
| 18 à 25 m | Lot 14 + étalonnage (lot 14b) | 95 | 7,6 % | 33,7 % [25,0 ; 43,7] (32 sur 95) | 12,6 % [7,4 ; 20,8] (12 sur 95) | 62,5 % [45,3 ; 77,1] (20 sur 32) |
| 25 m et plus | Lot 14 (étalonnage éteint) | 69 | 4,3 % | 68,1 % [56,4 ; 77,9] (47 sur 69) | 24,6 % [16,0 ; 36,0] (17 sur 69) | 63,8 % [49,5 ; 76,0] (30 sur 47) |
| 25 m et plus | Lot 14 + étalonnage (lot 14b) | 24 | 1,9 % | 16,7 % [6,7 ; 35,9] (4 sur 24) | 0,0 % [0,0 ; 13,8] (0 sur 24) | 100,0 % [51,0 ; 100,0] (4 sur 4) |

**Écart à la table 05, lot `base`** (par équipe et par match) :

| Mesure | Moteur, étalonnage allumé | Réel (table 05) | Lecture |
|---|---|---|---|
| Part de tirs cadrés | 39,4 % [35,5 ; 43,4] | 35 à 41 % | **Dans le couloir** : c'est la valeur réglée (73,4 % avant) |
| Tirs | 29,20 ± 2,43 | 11,5 à 14 | **Hors couloir, 2,1 à 2,5 fois trop** ; l'étalonnage n'y change rien (30,45 avant) |
| Tirs cadrés | 11,50 | 4,0 à 5,5 | **Hors couloir, 2 à 3 fois trop** : la part est juste, il y a deux fois trop de tirs |
| Buts | 6,05 ± 1,07 | 1,2 à 1,5 | **Hors couloir, 4 à 5 fois trop** (12,55 avant : divisés par deux) |
| Buts par tir, dans la surface | 26,9 % [22,9 ; 31,4] | 14,7 % | **Hors couloir, 1,8 fois trop** (49,3 % avant) |
| Buts par tir, hors de la surface | 5,8 % [3,2 ; 10,4] | 4,2 % | Pas d'écart établi : l'intervalle contient 4,2 % (25,6 % avant) |
| Part des tirs hors de la surface | 29,5 % [25,9 ; 33,3] | 31,7 à 38 % | Au bord bas ; l'intervalle touche le couloir |
| Distance moyenne des tirs | 14,6 m | 13,6 à 16,1 m | Dans le couloir |
| Arrêts du gardien | 5,55 | 2,5 à 4,3 (calcul : cadrés moins buts) | Hors couloir, parce qu'il y a trop de tirs cadrés |
| Part des tirs cadrés qui sont arrêtés | 48,3 % [41,9 ; 54,7] | 62 à 78 % (calcul) | **Hors couloir : le gardien arrête trop peu** (43,8 % avant) |
| Tirs contrés | 24,0 % [20,7 ; 27,6] | sans source | A doublé (12,5 % avant) : signal à lire, pas un écart |

**Lot `differencie`** : la part cadrée y reste à **61,8 % [59,0 ; 64,4]**, hors du couloir, avec le même coefficient. La raison se lit dans le second tableau : les tirs y partent de bien plus près (9,5 m en moyenne ; 70 % à moins de 12 m, contre 28 % dans `base`), et de près une erreur d'angle ne fait pas sortir le ballon du cadre. Le reste : 31,05 ± 7,94 tirs, 19,18 cadrés, 15,20 ± 4,64 buts par équipe (l'équipe forte : 56,1 tirs et 29,60 ± 2,11 buts par match, contre 74,2 et 44,15 ± 3,15 avant ; l'équipe faible : 6,0 tirs et 0,80 ± 0,34 but, contre 5,2 et 1,60 ± 0,56 avant) ; 53,6 % [50,7 ; 56,5] de buts par tir dans la surface, 9,2 % [5,4 ; 15,4] hors de la surface ; 4,22 arrêts par équipe, 22,0 % [19,2 ; 25,1] des tirs cadrés arrêtés. Tout cela est hors des couloirs de la table (qui décrit des équipes moyennes d'un même championnat).

**Trois constats, sans rien régler** :

1. **La précision n'était qu'une partie de l'écart.** Avec une part cadrée réelle, il reste 4 à 5 fois trop de buts dans `base` : deux fois trop de tirs, et dans la surface un tir marque presque deux fois trop souvent.
2. **Le tireur s'approche.** Il sait qu'il est moins précis (la Décision lit la même dispersion) : dans `base`, les tirs à moins de 6 m passent de 14 à 48 sur dix matchs, et de 332 à 454 sur vingt dans `differencie`. À moins de 6 m, 60 à 73 % des tirs sont des buts, et le gardien arrête 7 à 13 % des tirs cadrés.
3. **Un coefficient unique ne met pas tous les lots dans le couloir** : la part cadrée dépend d'abord de l'endroit d'où l'on tire. Ce que `differencie` montre est en amont du tir (la défense laisse tirer de trop près), pas dans la précision.

### Ce qui n'est pas fait, et ce qu'il faut valider

- **À VALIDER PAR RAPHAËL** : le coefficient valait 4 au lot 14b (8 depuis le 25/12, calibrage 1 : la dispersion 8 est adoptée), connu à une demi-unité près, et le contrôle sur dix autres graines le dit un peu bas (44,3 % de tirs cadrés, 41,8 % sur les vingt matchs réunis). Deux choix : garder 4 (la recherche prévue, faite une fois), ou refaire la même recherche avec plus de graines par essai (40 graines : environ une heure par essai sur 4 cœurs, intervalle de plus ou moins 2 points). Rien n'a été retouché en attendant (réglé depuis : 8, le 25/12).
- **À VALIDER PAR RAPHAËL** : le coefficient s'applique à **tous** les tirs. Quand les coups de pied arrêtés existeront (penalty, coup franc direct : ballon posé, sans défenseur près, c'est-à-dire la situation des études), il faudra dire s'ils le reçoivent : la mesure ballon posé y vaut sans doute telle quelle.
- **À VALIDER PAR RAPHAËL** : l'étalonnage a été fait avec le lot 14 allumé. Tout lot qui change les tirs (d'où ils partent, sous quelle pression) déplace la part cadrée : la décision dit « une fois », le coefficient n'est donc pas recalculé ; on relit la part cadrée à chaque lot, comme un signal.
- Pas de fichier de spécification ni de numéro de règle pour ce lot (à `design-tactique` de les donner si besoin). Pas de situation : aucune ne peut l'allumer.
- Le lot ne règle rien d'autre : ni le nombre de tirs, ni les arrêts, ni les buts.

## Le lot 15 : coups de pied arrêtés et cartons (R202 à R211, 2026-12-23 : codé, éteint par défaut)

Spécification : `specs/moteur-de-match/15-lot-coups-de-pied-arretes-et-cartons.md`. Dix règles, **un interrupteur chacune, toutes éteintes dans le jeu**. C'est la version **automatique** des coups de pied arrêtés : l'éditeur par emplacements du chapitre 6 viendra par-dessus. Les quatre décisions de la spécification (A à D) sont appliquées telles que proposées : le gardien repousse un ballon atteint au bout des bras, la tête au but part à une vitesse provisoire, les cartons se donnent sans hasard, à dix personne ne prend la place vide. **Huit valeurs de réglage nouvelles** (280 valeurs, 272 avant), toutes dans `donnees/reglages/agents.json` : `penalty.part_gauche` 0,42 et `penalty.part_centre` 0,25 (mesurées), `remise.marge_surface` 0,5 m, `remise.attente_max` 300 pas, `arret.part_vitesse` 0,4, `tete_but.vitesse` 15 m/s (provisoire), `tete_but.facteur_dispersion` 1, `mur.ecartement` 0,5 m (les six dernières **sans source**, dit dans le fichier). Les distances des Lois du jeu (11 m, 9,15 m, 5,5 m, 16,5 m), les seuils des cartons (35 m, 0 et 2 défenseurs) et les 45 m de R209 sont des constantes nommées dans le code (`LoisDuJeu`, `Lot15.cs`). Hasard : trois tirages de plus **par penalty** (la colonne du tireur puis son point de visée dans le flux `decision`, le côté du gardien dans le flux `physique`), en plus de ceux de tout tir ; un tirage de plus par tête au but (le second écart de la dispersion, flux `physique`) ; aucun ailleurs : l'arrêt repoussé et les cartons ne tirent rien.

| Règle (nom dans `regles_allumees`) | Ce qu'elle fait | Où |
|---|---|---|
| R202 (`penalty`) | Une faute dans la surface du fautif (lignes comprises) donne un penalty à 11 m. Le tireur est le meilleur attribut `tir` de l'équipe, pas forcément la victime. Le gardien se met sur sa ligne, tous les autres sortent de la surface, à 9,15 m ou plus et derrière le ballon ; le tir ne part que quand c'est fait. Le tireur ne peut que tirer : une colonne (gauche, centre, droite) tirée au sort selon les parts mesurées, puis la bande et la vitesse de plus grande chance. Le gardien choisit son côté avant la frappe. Sans effet sans R135 | Physique (`Lot15.cs`, `DuelsAuSol.cs`, `TirEtGardien.cs`), Décision (`Lot15.cs`), État (`ModeleDuTirLot15.cs`) |
| R203 (`corner`) | Le ballon sorti derrière la ligne de but, hors du cadre, donne un corner si le dernier toucheur est un joueur de l'équipe qui défend ce but (gardien compris), au coin du côté de la sortie ; sinon six mètres, comme avant. Tireur : le meilleur attribut `passe` | Physique (`Lot15.cs`, `BallonMort.cs`) |
| R204 (`arret_repousse`) | Un arrêt fait au-delà de la portée des bras (r0) ne capte plus le ballon : il le repousse, à 0,4 fois sa vitesse, vers l'extérieur ; plus le contact est au bout des bras, plus il part vers la ligne de but. Dans les bras : capté, comme avant. Aucun tirage. Sans effet sans R135 | Physique (`Lot15.cs`, `TirEtGardien.cs`) |
| R205 (`placement_sur_corner`) | Sur corner, les deux équipes se placent avant la frappe : cinq attaquants à 5,5 m de leur point d'arrivée (premier poteau, second poteau, point de penalty, entrée de la surface de but…), deux à l'entrée de la surface, deux en couverture ; en face, trois hommes en zone, un au premier poteau, quatre marqueurs, un à l'entrée, un devant. Les attaquants courent quand le ballon part. Le tireur centre vers le point le mieux noté (R177). La remise attend que chacun soit en place, au plus `remise.attente_max`. Sans effet sans R203 | Décision (`Lot15.cs`), Physique (`Lot15.cs` : l'attente) |
| R206 = R178 (`tete_au_but`) | Hors de sa surface, le joueur qui joue de la tête compare la tête au but (15 m/s, vol avec gravité, dispersion d'un tir) à la remise vers un partenaire, et prend la meilleure. La tête au but s'écrit comme un `tir` (champ `partie` = `tete`). Sans effet sans R133 | Physique (`JeuDeTete.cs`, `Lot15.cs`), État (`ModeleDuTirLot15.cs`) |
| R207 (`coup_franc_direct`) | Coup franc né d'une faute à 35 m ou moins du but (`tir.distance_max`) : le meilleur tireur vient le tirer, et il note le tir direct **en plus** des passes. Le tir vole avec gravité (une courbe, pas une droite) : frapper fort passe à côté du mur, passer par-dessus laisse du temps au gardien. Un coup franc de hors-jeu reste indirect. Sans effet sans R133 | Décision (`Lot15.cs`, `LePorteurDecide.cs`), Physique (`TirEtGardien.cs`), État (`ModeleDuTirLot15.cs`) |
| R208 (`mur`) | Sur ce même coup franc, la défense place un mur de 2 à 5 hommes à 9,15 m du ballon, un homme tous les 0,5 m depuis la ligne ballon-poteau proche vers le centre du but. La remise attend le mur | Décision (`Lot15.cs`) |
| R209 (`coup_franc_dans_la_surface`) | Coup franc à 45 m ou moins du but : cinq attaquants se rangent à la hauteur de la ligne défensive adverse (en jeu), courent vers les cinq points à la frappe, et le tireur note un centre par point en plus des passes. Le hors-jeu s'applique | Décision (`Lot15.cs`), Physique (`Lot15.cs` : l'attente) |
| R210 (`cartons`) | Le carton suit la nature de la faute, **sans tirage** : occasion nette détruite (la victime a le ballon à 35 m ou moins du but, aucun défenseur de champ derrière) : rouge, ou jaune si la faute donne un penalty ; faute par derrière : jaune ; attaque prometteuse arrêtée (dernier tiers, deux défenseurs ou moins derrière) : jaune ; le reste : rien. Deuxième jaune : exclusion. Ligne `carton` au journal | Physique (`Lot15.cs`, `DuelsAuSol.cs`), État |
| R211 (`exclusion`) | L'exclu quitte le terrain à la fin du pas de son carton rouge. Son équipe finit à dix, personne ne prend sa place. Sans effet sans R210 | Physique (`Lot15.cs`), boucle (`MoteurAgents.cs`, `ImpositionsDeLaSituation.cs`) |

Le **plan de remise** (R202, R205, R208, R209) : la Décision calcule une fois la place de chaque joueur nommé, la boucle l'écrit dans l'état du match, il ne change plus jusqu'à la remise et s'efface au premier contact qui suit la frappe.

Modules touchés (mon rôle est la Décision ; le reste est fait à la demande de la consigne et dit ici) : l'État (`InterrupteursDuLot15.cs`, `CompteursDuLot15.cs`, `ModeleDuTirLot15.cs`, `EtatDuMatch.cs`, `PhotoDeLInstant.cs`, `ModeleDuTir.cs`), la Physique (`Lot15.cs`, `BallonMort.cs`, `DuelsAuSol.cs`, `LeBallonJoue.cs`, `TirEtGardien.cs`, `JeuDeTete.cs`, `LeControle.cs`, `ContactsEtDuels.cs`), la Décision (`Lot15.cs`, `DecisionDesJoueurs.cs`, `LePorteurDecide.cs`, `FermerLesLignes.cs`, `Lot13.cs`), le moteur (`MoteurAgents.cs`, `ImpositionsDeLaSituation.cs`, `NomsDesReglages.cs`), les Données (`LectureDesSituations.cs` : sortes de remise `corner` et `penalty`, neuf noms de règles, clé `avertis_au_depart`), la Commande et le Lot (l'option, le bloc de compteurs), le programme de mesure. **Rien dans la physique du vol du ballon en jeu ni dans l'affichage.**

**Pour l'allumer** : dans une situation, la clé `regles_allumees` accepte les dix noms ; dans `./simu match`, `./simu rejouer` et `./simu lot --differencie`, l'option `--avec-lot-15` allume les dix, **toujours avec les douze options d'avant** (jusqu'à `--avec-lot-14b` ; pas `--avec-sortie-gardee` ; sinon elle est refusée, et le message donne la commande entière à écrire) ; dans les tests, `MoteurAgents.AvecLot15` (les dix) ou une propriété par règle (`AvecPenalty`, `AvecCorner`, `AvecArretRepousse`, `AvecPlacementSurCorner`, `AvecTeteAuBut`, `AvecCoupFrancDirect`, `AvecMur`, `AvecCoupFrancDansLaSurface`, `AvecCartons`, `AvecExclusion`). `--avec-jeu-ouvert` seule n'allume toujours pas R178.

**Éteint dans le jeu** (vérifié le 2026-12-23, après le code, en rejouant chaque match) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; avec `--avec-lot-14b` (et ses onze options), la 42 donne toujours `6954.435b.5bca` et la 18 `e5ad.15c2.4afe` ; lot éteint, les dix matchs `base` (graines 3 à 12) du programme de mesure donnent les dix empreintes du lot 14b (`mesures_lot_15/L0-base.txt`). Les compteurs du lot se relèvent aussi lot éteint ; ils ne changent aucune empreinte. L'empreinte des réglages de l'en-tête passe de `bcef.4b41.d2f9` à `c8e0.57ce.4b8d` (huit valeurs de plus dans le fichier ; `tests/references/empreintes-agents.json` le dit) : elle ne compte pas dans l'empreinte du match.

```
Commande à copier : ./simu match --graine 42 --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert --avec-lot-12 --avec-lot-13 --avec-lot-14 --avec-lot-14b --avec-lot-15
Ce que tu dois voir : Match joué : 39919 pas simulés, 4102 événements.
                      Empreinte : a181.2c32.b704
                      Lot 15 (R202 à R211 : une faute dans la surface donne un penalty, un ballon sorti par un défenseur derrière sa ligne donne un corner, l'arrêt au bout des bras repousse le ballon, on se place et on centre sur corner, la tête peut aller au but, un coup franc proche peut se tirer par-dessus un mur ou s'envoyer dans la surface, le carton suit la nature de la faute et l'exclu sort) allumé par l'option --avec-lot-15 : éteint dans le jeu, l'empreinte n'est pas celle du jeu.
                      tout en bas, le bloc « Lot 15 (R202 à R211 ; compteurs hors journal, des signaux, jamais des cibles) : règles allumées : R202, R203, R204, R205, R206, R207, R208, R209, R210, R211. », puis les lignes (a) à (i)
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Graine 18, mêmes options : `a657.857a.cf13` (39732 pas, 4274 événements). `./simu rejouer --graine 42 --sans-ouvrir` suivi des treize mêmes options répond `Identique au journal enregistré : OUI`. Sans `--avec-lot-15` (les douze autres options seulement), il répond `Identique au journal enregistré : NON` (empreinte du match rejoué : `6954.435b.5bca`, celle du lot 14b). Le refus, à essayer : `./simu match --graine 42 --avec-lot-15` répond `ERREUR : L'option --avec-lot-15 exige aussi […]`, puis `Il manque : …` et `Commande entière à écrire : …`. Dans un lot : `./simu lot --matchs 1 --differencie` suivi des treize options écrit le même bloc et range son rapport dans un dossier dont le nom finit par `-lot-15-graines-1-a-1` ; sans `--differencie`, l'option est refusée. Quand aucune règle du lot n'est allumée, `./simu match` n'écrit pas le bloc « Lot 15 ».

```
Commande à copier : ./simu situation s153 --graine 1 --sans-ouvrir
Ce que tu dois voir : Empreinte : 43a3.c04f.d277
                      et, dans le journal qu'elle nomme, dans cet ordre : une ligne « faute », une ligne « carton » (issue « jaune »), « ballon_mort », « remise_en_jeu » de sorte « penalty » au pas 73, puis au pas 74 un « tir » du joueur A9 avec « remise » = « penalty », et un but
Si tu vois autre chose : copie le message et donne-le au CEO.
```

### Les compteurs (bloc « Lot 15 », hors journal ; clés `lot_15.*` dans un lot)

(a) **Fautes et penaltys** : les fautes, celles commises dans la surface du fautif, les penaltys accordés, tirés, marqués, arrêtés, à côté ; la colonne choisie par le tireur ; le gardien parti du bon ou du mauvais côté ; les penaltys frappés avec un joueur encore dans la surface (doit valoir 0) et ceux partis à `remise.attente_max` (voir « Lectures à valider », 2). (b) **Cartons** : les fautes par cas de R210, les jaunes, deuxièmes jaunes et rouges par équipe. (c) **Sorties derrière la ligne de but** : par dernier toucheur (attaquant, défenseur, gardien, personne), la nature du dernier contact du défenseur, les corners accordés et joués. (d) **Arrêts** : dans les bras ou au bout des bras ; ce que devient le ballon repoussé (corner, repris par l'attaque, par la défense, but dans les 5 s). (e) **Corners** : le point visé, le premier contact (attaque, défense, gardien), disputé ou non, tir au premier contact ; dans les 10 s : tir, but, ballon tenu par la défense. (f) **Têtes** : jugées, au but, leur distance, cadrées, buts. (g) **Coups francs proches** : tir, centre ou passe ; les murs et leur taille ; les tirs directs par-dessus ou à côté du mur, par distance. (h) **Passes près de la limite du hors-jeu** (la spécification ne donne pas de règle au hors-jeu piège : compteur seul). (i) **À dix** : les exclus sortis, le temps de jeu avec un joueur de moins ; les paires de joueurs à moins de 0,5 m l'un de l'autre à la remise. Les compteurs marqués d'une étoile dans la spécification se relèvent aussi lot éteint.

### Les 39 situations S153 à S161 (graine 1), et S162

`./simu situation NOM --graine 1 --sans-ouvrir` ; chaque fichier dit dans sa `description` ce qu'on doit voir. Fabriquées par `python3 specs/moteur-de-match/calculs/ecrire_situations_s153_s162.py` (textes dans `textes_situations_s153_s162.json`). Repère : A attaque vers u = 105 ; (u ; v) en mètres. Les fautes sont imposées (un tacle forcé, tirage de la faute à 0). **Quand une scène ne montrait pas son constat, ses positions ont été changées, jamais une valeur ; c'est dit dans sa description et ci-dessous.** S162 n'a pas de fichier : c'est un test qui rejoue 31 scènes d'avant, lot allumé.

| Scène (variantes) | Règle | Ce que le moteur montre | Écart avec la spécification |
|---|---|---|---|
| `s153` (`-sans-regle`, `-limite`, `-dehors`) | R202 | Faute de B4 en (94 ; 5), dans sa surface : carton jaune, les vingt autres joueurs sortent de la surface, à 9,15 m ou plus ; `remise_en_jeu` de sorte `penalty` en (94 ; 0) au pas 73, par A9 (meilleur `tir`) et non par la victime ; tir au pas 74, but. `sans-regle` : coup franc ramené sur la limite, en (88,5 ; 5), carton rouge. `limite` : faute sur le coin de la surface (88,5 ; 20,16) : penalty. `dehors` : faute 10 cm hors de la surface : coup franc, pas de penalty | Aucun. Les « 70 % de buts » de la vérification à la main ne se lisent pas sur une scène : voir les mesures |
| `s154` (`-sans-regle`, `-attaquant`, `-gardien`, `-personne`, `-autre-cote`) | R203 | Dernier toucheur le défenseur B4 : `ballon_mort`, issue `sortie_de_but`, remise pour A au coin (105 ; 34), sorte `corner` au pas 149. `sans-regle` : six mètres en (99,5 ; 0). `attaquant` et `personne` : six mètres. `gardien` : corner. `autre-cote` : corner en (105 ; −34) | Aucun |
| `s155` (`-repousse`, `-repousse-sans-regle`, `-revient`) | R204 | Visée à 0,5 m du centre : `arret`, issue `capte`. `repousse` (visée à 2,44 m) : issue `repousse`, le ballon coupe la ligne de but en v = 4,70 au pas 11 : corner. `repousse-sans-regle` : le même arrêt, capté. `revient` (visée à 1,3 m) : le ballon revient en jeu vers (99 ; 8), A9 le contrôle au pas 19 et tire | v = 4,70 au lieu de 4,4 (le gardien s'est avancé avant le tir). `revient` : A9 placé à 4 m du point de chute ; plus loin, R57 ne l'envoie qu'une fois le ballon retombé |
| `s156` (`-sans-regle`, `-presse`) | R205 | À la frappe (pas 106) : cinq attaquants à leur départ, deux à l'entrée de la surface, deux en couverture ; pour B, trois en zone, un au premier poteau, un au rond central, quatre marqueurs à 1 m côté but de leur homme, un à l'entrée. A11 centre au premier poteau, A9 gagne le duel aérien et marque de la tête (R206). `sans-regle` : personne ne se place, le tireur joue une passe. `presse` : un attaquant figé loin : la remise part au pas 300 (`remise.attente_max`) | La spécification pose le défenseur « entrée » en (88,5 ; 0), **sur le départ d'un attaquant** (signalé). `sans-regle` : une passe lobée, pas la « passe courte » annoncée |
| `s157` (`-sans-regle`, `-loin`, `-sa-surface`) | R206 | A9 à 9 m du but, sans partenaire : au pas 9, une ligne `tir` avec `partie` = `tete`, 15 m/s, but ; aucune ligne `tete`. `sans-regle` : ligne `tete`, issue `remise`. `loin` (25 m du but, un partenaire mieux placé) : remise vers lui. `sa-surface` : un défenseur dans sa surface dégage (R111), inchangé | Scène posée sur le modèle de S118 (ballon disputé) : sans adversaire, le receveur contrôle du pied et ne joue pas de la tête |
| `s158` (`-sans-regle`, `-sans-mur`, `-loin`, `-hors-jeu`, `-partenaires`) | R207, R208 | A10 vient tirer à la place de la victime ; mur de quatre hommes à 9,15 m, en (92,15 ; 1,52), (92,15 ; 1,02), (92,15 ; 0,52), (92,15 ; 0,02) ; au pas 52, `tir` avec `remise` = `coup_franc`, 25 m/s, du côté sans mur : il passe à côté du mur et sort à côté du but. `sans-regle` : pas de mur, la victime joue une passe. `sans-mur` : le même tir, sans mur. `loin` (40 m) : ni mur ni tir. `hors-jeu` (coup franc indirect) : ni mur ni tir. **`partenaires`** (les vingt-deux libres, R209 allumée) : A10 préfère une passe vers un attaquant placé dans la surface (note 0,45) au tir (0,08) | Pour montrer le tir, la scène principale fige les partenaires et éteint R209 : dès qu'un partenaire est libre devant, **le tir direct n'est jamais choisi** (voir les mesures) |
| `s159` (`-sans-regle`, `-hors-jeu`) | R209 | À la frappe (pas 74) : cinq attaquants en ligne à u = 81,63, un mètre avant la ligne de B (82,63), en jeu ; des centres sont notés en plus des passes ; A8 choisit une passe au sol mieux notée (0,26 contre 0,02). `sans-regle` : personne ne se place, remise dès le pas 51. `hors-jeu` : un attaquant figé hors-jeu : la remise part au pas 301 | Le centre est noté mais pas choisi dans cette scène |
| `s160` (`-sans-regle`, `-surface`, `-de-dos`, `-prometteuse`, `-rien`, `-deuxieme`) | R210 | Faute de face en (85 ; 0), aucun défenseur derrière : `carton`, issue `rouge`, motif `occasion_nette`. `sans-regle` : aucune ligne `carton`. `surface` : penalty et jaune seulement. `de-dos` : jaune, motif `par_derriere`. `prometteuse` : jaune, motif `attaque_prometteuse`. `rien` : aucun carton. `deuxieme` : B4 déjà averti : issue `deuxieme_jaune`, il est exclu | `deuxieme` emploie une clé de situation ajoutée, `avertis_au_depart` (hors spécification) |
| `s161` (`-sans-regle`) | R211 | Dès la trame du pas 1 et jusqu'au pas 400, B a dix joueurs ; B4 n'est plus dans aucune trame, personne ne prend sa place ; le jeu continue (coup franc, tir et but de A, coup d'envoi de B à dix). `sans-regle` : le rouge est écrit, B4 reste | Aucun |
| S162 (test, pas de fichier) | toutes | 31 scènes d'avant rejouées, lot allumé : 29 gardent leur journal. Deux changent : `s34-force` (un jaune « par derrière » en plus) et `s34-force-surface` (un rouge en plus) | La spécification annonce que S25 devient un corner et S34-surface un penalty : dans S25 le dernier toucheur est l'attaquant (six mètres), et `s34-force-surface` n'allume pas R135, que R202 exige (pas de penalty) |

Les 39 empreintes sont dans le test `FinDeSituation_ToutesLesSituations` (`tests/Match.Agents/TestsDuBallonJoue.cs`), qui rejoue les 538 situations du dépôt.

### Ce que mesurent les lots (`base`, graines 3 à 12 ; `differencie`, graines 1 à 20 ; mesure du 2026-12-23 ; des constats, jamais des cibles)

Programme de mesure : `specs/moteur-de-match/calculs/mesure_valeur_de_la_possession/` (règle `l15` ; `-202` à `-211` pour ôter une règle, `+202` à `+211` pour en ajouter une seule). Sorties gardées dans `specs/moteur-de-match/calculs/mesures_lot_15/` : `L0-base.txt` (lot éteint), `L15-base.txt`, `L15-diff.txt`, et les ablations. Le tableau ci-dessous sort de `python3 specs/moteur-de-match/calculs/tableau_lot_15.py specs/moteur-de-match/calculs/mesures_lot_15/L15-base.txt` (il divise des comptes, il ne règle rien). Intervalles à 95 % : Wilson pour une fréquence ; pour un nombre par équipe et par match, l'intervalle d'un compte de Poisson (il suppose des événements indépendants : une approximation). Réel : `recherche/statistiques/05-table-de-reference-du-moteur.md` (lignes 3, 20, 21, 24) et, pour le penalty, le corner et le coup franc, la section 5 de la spécification. **Rien n'a été réglé.**

**Avant le lot (compteurs à étoile, lot éteint, `base`)** : 22,0 fautes par match, dont **6,2 dans la surface du fautif (28,2 % [22,7 ; 34,5], 62 sur 220)** ; 22,0 sorties derrière la ligne de but par match, **toutes après un attaquant** (220 sur 220 : aucune ne donnerait un corner) ; 81,1 % des arrêts au bout des bras (90 sur 111) ; fautes par cas de R210 : occasion nette 8,6 %, par derrière 9,5 %, attaque prometteuse 7,3 %, le reste 74,5 %. Le lot hérite donc de deux défauts qui ne sont pas les siens : **presque trois fautes sur dix sont commises dans la surface**, et **les défenseurs ne mettent presque jamais le ballon derrière leur ligne**.

**Par équipe et par match** (les deux lots, lot 15 allumé) :

| Mesure | `base` (10 matchs) | `differencie` (20 matchs) | Réel | Lecture |
|---|---|---|---|---|
| Buts | 9,35 ± 1,59 (lot 14b : 6,05 ± 1,07) | 19,80 ± 6,16 (lot 14b : 15,20 ± 4,64) | 1,2 à 1,5 (L3) | **Hors couloir, et le lot l'aggrave**, comme la spécification l'annonçait (« les buts monteront sans doute ») : voir la décomposition plus bas |
| Fautes | 10,05 [8,71 ; 11,54] | 13,22 [12,12 ; 14,40] | 10,7 à 13 (L20) | Dans le couloir ou à son bord |
| Penaltys accordés | **2,95 [2,25 ; 3,81]** (59) | **5,20 [4,52 ; 5,96]** (208) | **pas de ligne dans la table 05 ni dans la spécification** ; ordre de grandeur courant, **sans source dans `recherche/`** : 0,13 à 0,15, soit un penalty tous les trois à quatre matchs pour les deux équipes (question pour la Recherche) | **Hors de toute plausibilité : plusieurs penaltys par équipe et par match.** C'est le nombre de fautes dans la surface, déjà là avant le lot |
| Corners | **1,35 [0,89 ; 1,96]** (27) | **1,05 [0,76 ; 1,42]** (42) | 4,6 à 5,7 (L24) | **Hors couloir, 4 fois trop peu** : 3 sorties sur 251 viennent d'un défenseur dans `base` ; 24 corners sur 27 viennent d'un arrêt repoussé (R204) |
| Cartons jaunes (deuxièmes jaunes compris) | 2,70 [2,03 ; 3,52] (54) | 3,83 [3,24 ; 4,48] (153) | 1,6 à 2,4 (L21) | Au-dessus du couloir dans `differencie` ; l'intervalle touche le couloir dans `base` |
| Cartons rouges | **0,70 [0,38 ; 1,17]** (14, dont 12 deuxièmes jaunes) | **1,25 [0,93 ; 1,65]** (50, dont 39 deuxièmes jaunes) | 0,08 à 0,12 (L21) | **Hors couloir, 6 à 12 fois trop** : presque tous sont des deuxièmes jaunes |
| Têtes au but | 3,05 [2,33 ; 3,92] | 3,08 [2,56 ; 3,67] | pas de mesure retenue | À 17,9 m du but en moyenne dans `base` (11,2 m dans `differencie`) : lecture 4 |

**Fréquences** :

| Mesure | `base` | `differencie` | Réel | Lecture |
|---|---|---|---|---|
| Penalty marqué | 54,2 % [41,7 ; 66,3] (32 sur 59) | 50,5 % [43,7 ; 57,2] (105 sur 208) | 75 à 90 % | **Hors couloir (trop bas)** |
| Penalty arrêté | 23,7 % [14,7 ; 36,0] | 27,4 % [21,8 ; 33,8] | 7 à 26 % | Au bord haut du couloir. Le gardien part du bon côté 27 fois sur 37 dans `base`, 97 sur 121 dans `differencie` (hors ballons dans l'axe) : c'est la chance q de R162, que la spécification nomme comme première cause à chercher |
| Penalty à côté ou au-dessus | **22,0 %** [13,4 ; 34,1] | **22,1 %** [17,0 ; 28,2] | le reste ; la spécification ne donne pas ce nombre (100 % moins 75 à 90 % marqués et 7 à 26 % arrêtés) | **Signal** : un penalty sur cinq hors du cadre ; le coefficient de dispersion du lot 14b (×4) s'applique au penalty (lecture 1) |
| Corner suivi d'un tir dans les 10 s | 7,4 % [2,1 ; 23,4] (2 sur 27) | 61,9 % [46,8 ; 75,0] (26 sur 42) | 26 à 39 % | Sous le couloir dans `base`, au-dessus dans `differencie` ; petits échantillons |
| Corner suivi d'un but dans les 10 s | 3,7 % [0,7 ; 18,3] (1 sur 27) | **26,2 % [15,3 ; 41,1]** (11 sur 42) | 2,6 à 4,1 % | `base` : pas d'écart établi. `differencie` : **hors couloir** (l'attaque a le premier contact 40 fois sur 42, et il n'est jamais disputé ; 40 corners sur 42 sont à l'équipe forte) |
| Coup franc proche tiré directement | **0 sur 63** [0,0 ; 5,7] | **0 sur 129** [0,0 ; 2,9] | 19 à 25 % | **Hors couloir : R207 ne joue jamais en match.** Le tir direct est noté 0,08 ; la passe vers un des cinq attaquants que R209 place dans la surface, 0,36 à 0,45 (scène `s158-partenaires`). Centres : 9,5 % et 7,0 % ; passes : 90,5 % et 93,0 % |
| Mur | 6,3 par match, 3,6 hommes | 6,45 par match, 3,2 hommes | sans source | Le mur se place à chaque coup franc proche |
| Arrêts au bout des bras (repoussés) | 80,7 % [74,0 ; 86,1] (130 sur 161) | 75,5 % [69,8 ; 80,4] (191 sur 253) | sans source | **Signal** : quatre arrêts sur cinq sont repoussés. Ensuite, dans `base` : corner 18,5 %, repris par l'attaque 16,9 %, par la défense 64,6 % ; but de l'attaque dans les 5 s : 3,1 % (4 sur 130) |
| Temps de jeu à dix | 22,8 min par match (1,4 exclu) | 30,1 min par match (2,5 exclus) | — | Suite des cartons rouges |

**Le tir, avant et après le lot** (`base`, par équipe) : tirs 33,20 ± 3,22 (29,20 ± 2,43 avant) ; part cadrée **52,4 % [48,6 ; 56,2]** (39,4 % avant : l'étalonnage du lot 14b ne tient plus, parce que les penaltys et les têtes au but sont des tirs de plus, cadrés plus souvent) ; contrés 13,7 % (24,0 %) ; buts par tir dans la surface 38,0 % [33,7 ; 42,4] (26,9 %) ; hors de la surface 2,2 % [0,9 ; 5,5] (5,8 %). Conformément à la décision « une fois », le coefficient n'est pas recalculé.

**D'où viennent les buts de plus** (`base`, 3,30 buts de plus par équipe et par match). Ce que les compteurs voient passer : penaltys marqués 1,60 (32 en 10 matchs) ; têtes au but marquées 0,30 (6) ; buts dans les 5 s après un arrêt repoussé 0,20 (4) ; buts sur corner 0,05 (1). **Ces comptes ne sont pas des causes** : les ablations (lot entier moins une règle, `base`, graines 3 à 12) montrent qu'ôter une règle ne retire pas ce qu'elle semblait apporter :

| `base`, graines 3 à 12 | Buts par équipe | Tirs par équipe | Part cadrée | Buts par tir dans la surface | Penaltys par équipe | Corners par équipe | Jaunes par équipe | Rouges par équipe |
|---|---|---|---|---|---|---|---|---|
| Lot éteint (lot 14b) | 6,05 ± 1,07 | 29,20 ± 2,43 | 39,4 % [35,5 ; 43,4] | 26,9 % [22,9 ; 31,4] | 0 | 0 | 0 | 0 |
| **Lot 15 entier** | **9,35 ± 1,59** | 33,20 ± 3,22 | 52,4 % [48,6 ; 56,2] | 38,0 % [33,7 ; 42,4] | 2,95 [2,25 ; 3,81] | 1,35 [0,89 ; 1,96] | 2,70 [2,03 ; 3,52] | 0,70 [0,38 ; 1,17] |
| sans R202 (penalty) | 9,10 ± 1,38 | 33,10 ± 2,67 | 51,4 % [47,6 ; 55,1] | 36,0 % [31,8 ; 40,4] | 0 | 1,20 [0,77 ; 1,79] | 2,60 [1,94 ; 3,41] | **1,55 [1,05 ; 2,20]** |
| sans R204 (arrêt repoussé) | 8,50 ± 1,40 | 33,05 ± 2,19 | 47,8 % [44,0 ; 51,6] | 32,4 % [28,5 ; 36,7] | 3,00 [2,29 ; 3,86] | **0** | 3,00 [2,29 ; 3,86] | 0,85 [0,49 ; 1,36] |
| sans R211 (exclusion) | 8,95 ± 1,26 | 33,45 ± 2,60 | 48,4 % [44,7 ; 52,2] | 35,6 % [31,5 ; 40,0] | 2,70 [2,03 ; 3,52] | 1,15 [0,73 ; 1,73] | 2,85 [2,16 ; 3,69] | 1,00 [0,61 ; 1,54] (le joueur reste) |

**Ce que disent ces trois ablations** : aucune ne ramène les buts près du lot éteint (8,50 à 9,10 contre 6,05), et leurs intervalles se recouvrent tous : **sur dix matchs, l'effet d'une règle seule sur les buts n'est pas établi**. Ôter le penalty ne retire presque rien (9,10) : la même faute donne alors un coup franc sur la limite de la surface, avec cinq attaquants placés par R209, et, quand l'occasion était nette, un carton rouge au lieu d'un jaune (1,55 rouge par équipe au lieu de 0,70). Sans R204 il n'y a **plus aucun corner** (0 sur dix matchs) : tous les corners du moteur passent par l'arrêt repoussé. Ôter l'exclusion ne change pas les buts de façon lisible. Les autres ablations (R203, R205 à R210) ne sont pas mesurées.

**Dans `differencie`** : l'équipe forte passe de 29,60 ± 2,11 à 38,25 ± 4,25 buts et de 56,1 à 68,65 ± 5,74 tirs ; l'équipe faible de 0,80 ± 0,34 à 1,35 ± 0,52 but. 10,4 penaltys par match (39,3 % des fautes sont dans la surface), 2,0 corners par match pour l'équipe forte et 0,1 pour la faible ; 5,80 jaunes par match à l'équipe faible contre 1,85 à la forte. 13 penaltys sur 208 sont partis à `remise.attente_max` (lecture 2) ; 0,76 paire de joueurs à moins de 0,5 m l'un de l'autre par penalty ou corner joué (0,22 dans `base`).

### Ce que disent les écarts (des signaux pour `design-equilibrage`, `design-tactique` et la Recherche ; rien n'a été réglé)

1. **Trop de penaltys parce que trop de fautes dans la surface** (28 % des fautes dans `base`, 39 % dans `differencie`, avant comme après le lot). Cause à chercher en amont (hypothèses, non vérifiées) : rien ne retient un défenseur de tacler dans sa surface, et le jeu se passe très près du but (les tirs à moins de 12 m relevés par le lot 14b). Tant que ce défaut est là, chaque équipe tire trois penaltys par match ; les ôter ne retire pourtant presque aucun but (ablation « sans R202 ») : la faute dans la surface coûte cher avec ou sans penalty.
2. **Trop peu de corners parce que le défenseur ne sort presque jamais le ballon** : 3 sorties sur 251 dans `base` (deux têtes, un contrôle raté ; aucun tir contré, aucun dégagement, aucun tacle), 13 sur 341 dans `differencie`. La spécification l'avait annoncé : un tir contré ne part pas derrière la ligne (sa section 8). Le corner n'existe aujourd'hui que par l'arrêt repoussé.
3. **Trop de rouges parce que les jaunes se donnent sans retenue** : R210 avertit toute faute par derrière et toute attaque prometteuse arrêtée (21 % des fautes), le joueur averti ne change pas de comportement (la spécification le dit, L15-10), et le deuxième jaune suit. Aucune part « cartons par faute » n'entre dans la règle : c'est la décision C, à relire avec ces nombres.
4. **Le coup franc direct n'est jamais choisi** dès que R209 place des partenaires dans la surface : la passe vers eux vaut cinq fois le tir. Soit la chance du tir direct est sous-estimée (coefficient du lot 14b, mur), soit la passe vers un joueur marqué dans la surface est surestimée.
5. **Le penalty est trop souvent raté** : un sur cinq hors du cadre (coefficient du lot 14b), et le gardien part trop souvent du bon côté (q de R162, CD-11).
6. **Quatre arrêts sur cinq repoussés** : le seuil r0 (les bras) est la valeur la moins appuyée du lot (point A de la spécification).
7. **Les têtes au but partent de trop loin** dans `base` (17,9 m en moyenne ; 9,8 % de buts) : lecture 4.

### Lectures à valider (À VALIDER PAR RAPHAËL)

Les quatre questions de la spécification (A à D) sont appliquées « oui », comme la consigne le dit. Lectures retenues là où la spécification ne tranche pas (dites en tête des deux `Lot15.cs`) :

1. **Le coefficient du lot 14b s'applique au penalty, au coup franc direct et à la tête au but** (décision par défaut de la consigne ; le lot 14b posait la question). Effet mesuré : 22 % des penaltys partent à côté ou au-dessus (le réel n'est pas dans `recherche/` ; marqués et arrêtés font déjà 82 à 100 %). La mesure « ballon posé, sans défenseur » des études vaut sans doute telle quelle pour un penalty : à trancher.
2. **Le penalty n'attendait pas sans fin dans la spécification, il n'avait simplement aucune limite** : sur un lot, deux matchs ne finissaient pas (un marqueur et son homme envoyés au même point de l'arc des 9,15 m se bloquent l'un l'autre, la remise n'était jamais permise). **Ajout hors de la lettre de la spécification** : le penalty part, comme le corner et le coup franc, après `remise.attente_max` pas (30 s) ; un compteur dit combien de fois (13 penaltys sur 208 dans `differencie`, 0 sur 59 dans `base`). Le défaut d'origine (deux joueurs qui visent le même point) reste : signalé.
3. **La clé de situation `avertis_au_depart`** (hors spécification) : la liste des joueurs qui ont déjà un jaune au début de la scène. Sans elle, le deuxième jaune ne se montrait pas dans une scène courte.
4. R206 : sans partenaire à qui remettre, la chance de la remise vaut 0 et **toute tête qui a une chance non nulle va au but**, même de loin (têtes au but à 17,9 m du but en moyenne dans `base`). La lettre de la règle est suivie ; le constat est donné à `design-tactique`.
5. R206 : la tête au but n'écrit que la ligne `tir` (champ `partie` = `tete`), pas de ligne `tete`. Le champ `remise` de la ligne `tir` est écrit aussi pour un coup franc direct (`coup_franc`).
6. R205 : la spécification place le défenseur « entrée » en (16,5 ; 0), **sur le point de départ d'un attaquant** : codé tel quel, compté (paires de joueurs à moins de 0,5 m à la remise). Le marquage « côté but » est lu « vers le centre du but gardé ».
7. R209 : la remise attend que les cinq attaquants soient à 1 m ou moins de leur place (elle suit la ligne adverse, qui bouge), ou `remise.attente_max`.
8. Le plan de remise est écrit au pas qui **suit** le ballon mort (la Décision ne décide pas au pas où il meurt).
9. R202 : le tireur lit le vrai gardien pour choisir sa bande ; R204 : un gardien posé sur sa ligne qui repousse vers l'arrière fait longer la ligne au ballon (règle 5 de R204).
10. R211 : le joueur est retiré à la fin du pas de sa faute ; la trame de ce pas le montre encore. Les mémoires de la Décision indexées par rang qui ne servent qu'aux compteurs n'ont pas toutes été relues une à une : aucun plantage sur les trente matchs mesurés (64 exclusions).
11. Compteur (e) : la « contre-attaque » de la spécification est lue « ballon tenu par la défense dans les 10 s ».
12. S162 : S25 ne devient pas un corner et `s34-force-surface` ne devient pas un penalty, contrairement à la phrase de la spécification (tableau ci-dessus).
13. La ligne `faute` d'un penalty garde son issue `coup_franc` : la spécification ne change que la `sorte` de la remise (`penalty`) et ajoute le champ `remise` au tir. Qui lit le journal doit regarder la remise, pas la faute.

### Ce qui n'est pas fait

- **L'échelle L0 à L5 et « L5 sans chacune »** (section 7 de la spécification) : seuls L0 (lot éteint) et L5 (lot entier) sont mesurés sur `base`, avec trois ablations (sans R202, sans R204, sans R211 ; `base`, graines 3 à 12). Les sept autres ablations, les marches L1 à L4 et toute ablation sur `differencie` manquent. Chaque ablation prend environ 15 minutes sur 4 cœurs.
- Les tests de sens « chaque interrupteur seul » au-delà des variantes `-sans-regle`, et les miroirs (gauche-droite, deux équipes) : non écrits. Les nombres de la vérification à la main du penalty (bon côté, mauvais côté) ne sont pas vérifiés par un test direct du modèle ; un test vérifie qu'un meilleur gardien n'arrête jamais moins.
- **La visionneuse** : la page de `s161` (dix joueurs dès le départ) s'écrit sans erreur, et la visionneuse sait déjà marquer un joueur absent d'une trame ; **personne n'a regardé à l'écran** un joueur qui sort en cours de match. À faire par `tech-affichage-match`.
- Le contrôleur de réalisme n'a pas regardé deux matchs (critère de fin de la spécification).
- Rien n'a été réglé : aucun des écarts ci-dessus n'a donné lieu à un changement de valeur.

## Le lot 19 : la garde serrée dans la surface (R220, 2026-12-25 : codé, éteint par défaut)

**Le comportement reproduit.** Devant son but, un défenseur garde de près l'attaquant qui est dans la surface ou à son bord : il se tient contre lui, entre lui et le but, décalé du côté du ballon, et le suit quand il court. **Le constat** (`qualite/balayage/2026-12-23/carte-des-causes.md`, sections de fin) : à l'arrivée d'une passe au sol dans la surface, le défenseur le plus proche du receveur est à 3,5 m en moyenne, 96 % de ces passes sont reçues (réel : 56 % environ), et aucun réglage du marquage existant ne rapproche le défenseur. Il n'y a pas encore de fichier dans `specs/` : la règle est écrite en tête de `src/Match.Agents.Decision/LaGardeSerree.cs`.

**La règle**, pour l'équipe sans ballon, à chaque pas où le ballon est en jeu :

1. Elle joue quand le ballon est à `garde.portee_ballon` (30 m) ou moins du centre du but défendu.
2. À garder : tout adversaire de champ, autre que le porteur, dans la surface de réparation défendue ou à `garde.rayon_surface` (8 m) ou moins d'elle.
3. Les gardes : les joueurs de champ libres (ni le défenseur désigné, ni un joueur envoyé au ballon, éliminé ou en anticipation). Un garde par attaquant, les paires prises de la plus courte à la plus longue ; à distance égale, l'attaquant le plus proche du but. Celui qui tient déjà son attaquant le garde donc au pas suivant.
4. Sa cible : le point à `garde.distance` (1,5 m) de l'attaquant, côté but et côté ballon ; il y court (allure 1, motif `marquage`). Un attaquant qui court est lu en avance, de la distance qu'il faut au garde pour s'arrêter depuis cette vitesse (sans cela, le freinage de R8 le laisse en retard d'autant). Le garde a le rôle de preneur : il n'est plus ni couvreur ni fermeur, et le seul receveur qu'il lit (R104) est son attaquant.

**Éteint dans le jeu** (vérifié le 2026-12-25, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a`. L'interrupteur est `AvecGardeSerree` dans le moteur, la clé `r220-garde-serree` pour `--lots`.

**Pour le regarder** : `./simu rejouer --graine 1 --lots candidate,r220-garde-serree --a 06:44` (une minute et demie de calcul ; `Empreinte : 1d0e.e3a6.c9d4`). Ce qu'on doit voir : à 06:44, les carrés attaquent ; quatre d'entre eux sont dans la surface des ronds ou à son bord, et chacun a un rond à moins de 2 m de lui.

**Pour le mesurer** :

- `./simu balayage --plan lot-19 --graines 1-4 --nom r220-essai` puis `./simu synthese --fichier r220-essai` : la candidate, puis la candidate avec R220 (7 minutes sur deux cœurs).
- `python3 specs/moteur-de-match/calculs/garde_serree.py jeu/sorties/matchs/match-1.journal.jsonl` (depuis la racine du dépôt, après un `rejouer`) : la part des attaquants à garder qui ont un défenseur à moins de 2 m, et, pour les passes au sol qui entrent dans une surface, la part reçue (intervalle à 95 %, Wilson) et la distance du défenseur le plus proche du receveur à l'arrivée.

**Ce que ça donne** (mesure du 2026-12-25, scénario `base`, par équipe et par match ; 4 graines seulement : un bruit de ±1,5 but et de ±3 tirs) :

| Configuration, graines 1 à 4 | Tirs | Cadrés | Buts | Penaltys | Passes | Passes entrant dans la surface (reçues) |
|---|---|---|---|---|---|---|
| Candidate | 37,5 | 10,5 | 4,75 | 2,9 | 434 | 27,8 (82 %) |
| Candidate + R220 | 30,0 | 8,9 | 4,5 | 2,25 | 394 | 23,4 (70 %) |

| Graine 1 | Attaquants à garder ayant un défenseur à moins de 2 m (médiane) | Passes au sol entrant dans une surface, reçues | Défenseur le plus proche du receveur à l'arrivée | Défenseurs à moins de 3 m du receveur |
|---|---|---|---|---|
| Candidate | 13 % (5,05 m) | 31 sur 34 (91 % [77 ; 97]) | 3,36 m | 0,59 |
| Candidate + R220 | 41 % (2,64 m) | 28 sur 36 (78 % [62 ; 88]) | 2,07 m | 1,00 |

**Ce que disent ces chiffres** (des signaux) : la règle rapproche les défenseurs (2,07 m au lieu de 3,36 m) et fait baisser les passes reçues dans la surface et les tirs d'un cinquième ; elle reste loin du réel (11 tirs, 56 % de passes reçues). Deux constats sur le journal de la graine 1 avec R220 : (a) six attaquants à garder sur dix n'ont pas leur garde à moins de 2 m à l'instant où on regarde (le garde part parfois de loin quand l'attaquant entre dans la zone) ; au départ de ces 36 passes, le receveur a un défenseur à moins de 2 m une fois sur deux (18 sur 36) ; (b) une passe est reçue même avec un défenseur tout près : sur les 28 passes reçues, le défenseur le plus proche à l'arrivée est 13 fois un garde (motif `marquage`, à 1,69 m en moyenne) et 15 fois le défenseur désigné posé en `cadrage` (à 2,69 m) ; aucun des deux ne dispute la réception. Trois autres écritures de la règle ont été essayées sur les mêmes graines (le plus dangereux servi d'abord, avec ou sans ballon mort ; l'avance sans le pas joué) : 30,0 à 33,3 tirs, 70 à 76 % de passes reçues, 1,0 à 2,0 penaltys. Elles ne se distinguent pas à 4 graines.

### Les tests

`tests/Match.Agents/TestsDuLot19.cs` (15 tests) : le point de garde, l'avance donnée à l'attaquant qui court et la distance à la surface, calculés de tête ; la scène (B4 part à 6 m de A9 et vient se tenir à 1,5 m de lui, côté but et côté ballon, hors zone de danger, en zone et en miroir ; éteinte, il s'éloigne) ; la scène qui bouge (A9 traverse la surface à 4 m/s, B4 reste entre 1 m et 2 m de lui) ; un garde par attaquant ; ballon mort, hors de portée du ballon ou hors du rayon : même empreinte qu'éteinte ; l'interrupteur ; les trois réglages refusés s'ils sont négatifs.

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. « Le plus dangereux » est lu « le plus proche du centre du but », et ne départage que des paires de même longueur : les paires se font de la plus courte à la plus longue.
2. « Côté but et côté ballon » : la direction attaquant → but, plus la part de la direction attaquant → ballon qui lui est perpendiculaire (ballon dans le dos de l'attaquant : plein côté but ; ballon sur l'aile, à angle droit : à mi-chemin).
3. Un attaquant en position de hors-jeu est gardé comme un autre (le garde, côté but, le remet en jeu).
4. La règle ne joue pas pendant un ballon mort. Essayée ballon mort (graine 1, coup franc de la minute 5), elle fait reculer la défense pas à pas jusqu'à 5,5 m de sa ligne : les gardes passent côté but, la ligne descend, les attaquants de R209, posés à la hauteur de la ligne, la suivent.
5. L'avance donnée à un attaquant qui court n'est pas dans la consigne : sans elle, derrière un attaquant qui court à 4 m/s, le garde reste à 1,5 m de son point de garde (la distance qu'il lui faut pour s'arrêter).
6. Les trois valeurs `garde.*` sont SANS SOURCE (points L19-1 à L19-3) : ce sont les valeurs de départ de la consigne.

### Ce qui n'est pas fait

- Pas de spécification dans `specs/`, pas de fichier de situation ni de clé `regles_allumees` : les scènes vivent dans le test, montées sur `s125`.
- La défense projetée du porteur (R156) ne lit pas R220.
- Le garde ne dispute pas la réception (constat (b) ci-dessus) : c'est R221, le lot 20, section suivante.
- Pas mesurée avec les lots 16, 17 et 18, ni sur le scénario `differencie`, ni sur 20 graines ; aucune valeur réglée.

## Le lot 20 : disputer la réception dans la surface (R221, 2026-12-25 : codé, éteint par défaut)

**Le comportement reproduit.** Dans sa surface, le défenseur qui garde un attaquant ne regarde pas la passe lui arriver : il part au ballon en même temps que lui, passe devant s'il le peut, et sinon le gêne au moment du contrôle. Dans le vrai football, une passe qui entre dans la surface n'est réussie qu'environ 56 fois sur 100 (Wyscout 2017-18, hors centres ; `qualite/balayage/2026-12-23/carte-des-causes.md`). **Le constat** (lot 19, constat (b)) : avec la garde serrée, ces passes sont encore reçues 4 fois sur 5, même avec un défenseur à 1,7 m ou 2,7 m du receveur : le garde attend sa réaction, il est « surpris » si le ballon passe près de lui, et rien ne gêne le contrôle d'un receveur serré. Il n'y a pas encore de fichier dans `specs/` : la règle est écrite en tête de `src/Match.Agents.Physique/LaReceptionDisputeeDansLaSurface.cs`.

**La règle**, pour une passe (au sol ou lobée ; ni centre, ni dégagement, ni tir) qui vise un partenaire de champ X :

1. **Le disputeur** est choisi une fois, au pas de la frappe. Il n'y en a un que si X est dans la surface de l'équipe qui défend ou à `reception_surface.portee` (5 m) ou moins d'elle. C'est le garde de X (R220), s'il est à `reception_surface.distance_defenseur` (4 m) ou moins de X ; à défaut, le défenseur de champ le plus proche de X, à cette distance ou moins.
2. **Il part dès la frappe** : pour cette passe, il n'attend pas sa réaction (comme le partenaire visé).
3. **Où il va**, ballon au sol : à son point d'interception si le ballon y passe avant d'arriver à X, même si un autre défenseur court déjà couper la passe (il vient en plus de `chasse.k_interception`) ; sinon au point de réception, sans freiner. Motif `interception`. Ballon en l'air : si personne de son équipe n'est envoyé au point de chute, c'est lui qui y va.
4. **Le ballon passe à sa portée** : il n'est pas « surpris », il le touche (passe `interceptee`, ou `contree` s'il rate son contrôle).
5. **X touche le ballon le premier, le disputeur à `tacle.distance` (1,5 m) ou moins de lui** : le contrôle est un duel. X a une chance de rater de plus : `reception_surface.part_duel` (1) × la chance du défenseur du duel au sol (R83 : 0,50 à égalité, 0,65 s'il est devant X, 0,35 s'il est dans son dos, ± 0,10 selon les vitesses, et l'écart entre le tacle de l'un et le dribble de l'autre). Raté, le ballon file, ralenti et dévié (le « raté » de R59). La cause écrite au journal est `dispute`. La passe reste `recue` (R60 : X l'a touchée).

**Éteint dans le jeu** (vérifié le 2026-12-25, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; la candidate avec R220 seule garde ses empreintes (graine 1 : `1d0e.e3a6.c9d4`). L'interrupteur est `AvecReceptionDisputeeSurface` dans le moteur, la clé `r221-reception-disputee-surface` pour `--lots`.

**Pour le regarder** : `./simu rejouer --graine 1 --lots candidate,r220-garde-serree,r221-reception-disputee-surface --a 02:24` (une minute et demie de calcul ; `Empreinte : 46a2.85fd.9219`). Ce qu'on doit voir : à 02:23, le rond 8 passe au rond 11, à l'entrée de la surface des carrés ; le carré 7, collé dans son dos, part au ballon en même temps que lui ; à 02:24 le rond 11 rate son contrôle, le ballon file, et le carré 8 le ramasse à 02:25.

**Pour le mesurer** :

- `./simu balayage --plan lot-20 --graines 1-4 --nom r221-essai` puis `./simu synthese --fichier r221-essai` : la candidate avec R220, puis la même avec R221 (5 minutes sur trois cœurs).
- `python3 specs/moteur-de-match/calculs/reception_disputee.py jeu/sorties/matchs/match-1.journal.jsonl` (depuis la racine du dépôt, après un `rejouer` ; plusieurs journaux à la suite s'additionnent) : pour les passes qui entrent dans une surface, au sol puis lobées, la part reçue, la part reçue et contrôlée, la part interceptée ou contrée (intervalles à 95 %, Wilson) ; les contrôles disputés et leurs ratés ; la distance du défenseur le plus proche du receveur à l'arrivée.

**Ce que ça donne** (mesure du 2026-12-25, scénario `base`, par équipe et par match ; 4 graines seulement : un bruit de ±1,5 but et de ±3 tirs) :

| Configuration, graines 1 à 4 | Tirs | Cadrés | Buts | Penaltys | Fautes | Passes | Passes entrant dans la surface (reçues) |
|---|---|---|---|---|---|---|---|
| Candidate + R220 | 30,0 | 8,9 | 4,5 | 2,25 | 10,1 | 394 | 23,4 (70 %) |
| Candidate + R220 + R221 | 22,5 | 4,9 | 2,1 | 1,4 | 8,9 | 380 | 17,1 (61 %) |

| Journaux des graines 1 à 4 (les deux équipes) | Passes au sol entrant dans une surface | Reçues | Reçues et contrôlées | Interceptées ou contrées | Lobées reçues | Défenseur le plus proche du receveur à l'arrivée | Contrôles disputés |
|---|---|---|---|---|---|---|---|
| Candidate + R220 | 130 | 105 (81 % [73 ; 87]) | 104 (80 % [72 ; 86]) | 25 (19 % [13 ; 27]) | 25 sur 57 (44 %) | 2,18 m | 0 |
| Candidate + R220 + R221 | 90 | 63 (70 % [60 ; 78]) | 54 (60 % [50 ; 70]) | 27 (30 % [22 ; 40]) | 20 sur 47 (43 %) | 2,30 m | 68, dont 34 ratés (50 % [38 ; 62]) |

Graine par graine (total du match) : tirs 59 → 47, 52 → 45, 66 → 43, 63 → 45 ; buts 10 → 2, 9 → 4, 9 → 4, 8 → 7 ; penaltys 3 → 2, 4 → 1, 6 → 4, 5 → 4.

**Ce que disent ces chiffres** (des signaux) : les tirs baissent d'un quart, les buts de moitié, les penaltys de plus d'un tiers ; la part des passes au sol reçues et contrôlées dans la surface passe de 80 % à 60 %, et son intervalle contient le réel (56 %). Il reste deux fois trop de tirs (réel : 11) et environ neuf fois trop de penaltys (réel : 0,14 à 0,17 par équipe et par match, `recherche/statistiques/05-reperes-fiche-d-arret.md`). Trois constats : (a) il entre moins de passes dans la surface (187 → 137 sur quatre matchs) ; (b) les passes lobées ne changent pas (44 % → 43 % reçues) : elles étaient déjà disputées par R57 et le jeu de tête ; (c) un contrôle disputé sur deux est raté, ce qui suit la valeur de départ de `part_duel` (un duel entier), sans source.

Une première écriture a été mesurée sur les mêmes graines (le disputeur choisi au pas qui suit la frappe ; la dispute comptée à 1,5 m du ballon et non du receveur) : 24,6 tirs, 2,4 buts, 1,0 penalty, 62 % de passes reçues. Elle a été abandonnée pour deux défauts vus dans les scènes de test : le garde placé côté but suit le receveur à 1,1 m ou 1,3 m, donc à plus de 2 m du ballon, et ne disputait jamais le contrôle ; et, au pas qui suit la frappe, le pressing sur la passe (R126) a parfois déjà pris le garde pour cadrer le receveur.

### Les tests

`tests/Match.Agents/TestsDuLot20.cs` (14 tests) : la formule (0,005 devient 0,5025 avec un duel à 0,5, la cause, le plafond) ; le garde placé côté but part dès la frappe et le contrôle devient un duel (cause `dispute`, chance de rater entre 0,30 et 0,45 ; éteinte, moins de 0,02) ; `part_duel` à 0 ; le garde placé côté ballon coupe la passe ; sans R220, le plus proche dispute ; le garde passe avant le plus proche ; la distance du défenseur et la portée (hors d'elles : même empreinte qu'éteinte) ; la passe lobée ; l'interrupteur ; les réglages refusés.

**Les tests ciblés** (`Jeu.Tests.Agents`, `Jeu.Tests.Architecture` et les données du moteur à agents, lancés le 2026-12-25 : 59 minutes) : 1 627 tests, 1 623 réussis, 1 sauté, 3 en échec. Les trois échecs étaient déjà rouges avant ce lot et ne viennent pas de R221 : « Lot 14b, réglage » attend `tir.coefficient_dispersion_match` = 4 alors que `agents.json` dit 8 depuis un étalonnage antérieur ; « Fin de situation » attend 538 situations alors que le dépôt en compte 539 ; « Références agents (1.4c2) » compare l'empreinte des réglages à celle de `tests/references/empreintes-agents.json` (`c8e0.57ce.4b8d`, celle du lot 15), déjà dépassée avant ce lot (`a7d6.93a5.7c33`) ; avec les trois réglages de R221 elle vaut `6168.9a28.04de`. Ce fichier de références n'a pas été touché.

### Modules touchés hors de la Décision

La règle vit dans `Match.Agents.Physique` : c'est elle qui envoie les joueurs au ballon (R57), dit qui le touche (R58) et joue le contrôle (R59). La Décision ne fait que dire à la Physique qui garde qui (`Deplacement.Garde`, qui n'entre ni dans la trame ni dans le journal). Le calcul de la distance à la surface est passé dans `Match.Agents.Etat` (`SurfaceDeReparation`), en un seul exemplaire pour R220 et R221. Un avertissement de compilation ancien de la Physique (`valeur != valeur`) a été récrit en `double.IsNaN(valeur)` : même résultat, plus d'avertissement.

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. « Dès que la passe est jouée » : le disputeur est choisi au pas de la frappe et part au pas suivant (R57 ne se calcule pour personne au pas de la frappe).
2. Le garde n'est le disputeur que s'il est lui aussi à 4 m ou moins de l'attaquant visé : un garde parti de loin ne dispute rien.
3. « Il arrive en même temps ou avant » : il est à `tacle.distance` (1,5 m) du receveur quand celui-ci touche le ballon.
4. « Le contrôle devient plus difficile » : une chance de rater de plus, égale à la chance du défenseur du duel au sol (R83) multipliée par `part_duel`. R83 lit le dribble du receveur, pas son contrôle.
5. Un centre n'est pas une passe : R221 ne joue pas sur lui (le jeu de tête a ses règles).
6. La cause `dispute` est une valeur nouvelle du champ `cause` de la ligne `controle` du journal ; elle n'apparaît que règle allumée.
7. Les trois valeurs `reception_surface.*` sont SANS SOURCE (points L20-1 à L20-3) : ce sont les valeurs de départ de la consigne, et un duel entier pour `part_duel`.

### Ce qui n'est pas fait

- Pas de spécification dans `specs/`, pas de fichier de situation ni de clé `regles_allumees` : les scènes vivent dans le test, montées sur `s125`.
- Le passeur ne lit pas R221 : ses notes comptent encore la réaction du garde, il donne donc des passes que le garde coupe. À décider : lui faire lire le garde sans réaction (dans la Décision).
- Pas mesurée sans R220, ni avec les lots 16, 17 et 18, ni sur le scénario `differencie`, ni sur 20 graines ; aucune valeur réglée.

## Le lot 21 : le jeu sur les ailes (R222, 2026-12-25 : codé, éteint par défaut)

**Le comportement reproduit.** Serré de près, ou devant un bloc regroupé dans l'axe, le porteur écarte le jeu : il sert le partenaire démarqué dans un couloir (l'ailier sur son côté, le latéral qui déborde), au sol ou par-dessus. Dans le vrai football, 54 % des actions du dernier tiers et 46 % de celles du milieu de terrain se jouent sur l'aile (`recherche/statistiques/09-wyscout-ouvert-repartition-par-zone.md`), et une équipe entre dans le dernier tiers par les couloirs 63 à 75 fois sur 100 (`recherche/statistiques/06-jeu-par-les-cotes.md`, fait 3). Il n'y a pas encore de fichier dans `specs/` : la règle est écrite en tête de `src/Match.Agents.Decision/LeJeuSurLesAiles.cs`.

**Le diagnostic, avant le code** (graine 1, configuration de référence du 25/12, « candidate-plus » : la candidate avec R220 et R221 ; notes du porteur et journal). Dans la moitié adverse, le porteur a presque toujours un partenaire dans un couloir (2 128 décisions sur 2 243), et il lui donne le ballon 7 fois sur 4 466 occasions. Ce qui est en cause, et ce qui ne l'est pas :

| Question | Mesure | En cause ? |
|---|---|---|
| Le joueur large est-il libre ? | Adversaire le plus proche à 7,5 m en médiane ; à 5 m ou plus : 80 % [79 ; 81] | Non |
| Est-il à portée de passe ? | À 24,5 m du porteur en médiane (la vue porte à 40 m) | Non |
| La ligne de passe est-elle bloquée ? | Fermeture lue : 0 en médiane | Non |
| Est-il vu ? | Aucune passe notée vers lui : 42 % [41 ; 44]. R33 ne montre au porteur que ses six partenaires les plus proches ; le joueur large est l'un des plus loin | **Oui** |
| Que vaut la passe quand elle est notée ? | Réussite crue 0,72 contre 1 pour l'option choisie (une conduite ou une attente) ; valeur du lieu 0,027 contre 0,030 ; note 0,016 contre 0,032. Elle est à moins de 0,002 de la meilleure 25 fois sur 2 578 | **Oui** |

La passe vers l'aile est longue et le couloir ne vaut pas plus que l'axe : garder le ballon l'emporte toujours. Autre constat : la mesure « 13 % sur l'aile » comptait les deux tiers d'extrémité, donc aussi les passes du tiers défensif (42 des 53 passes) ; dans le tiers offensif seul, 3 % des passes arrivent sur l'aile (11 sur 346).

**La règle**, pour le porteur, dans le jeu (jamais sur une remise en jeu) :

1. **Large et libre** : un joueur de champ à `centre.largeur_min` (20 m) ou plus de l'axe, sans adversaire de champ à moins de `ailes.liberte_min` (5 m).
2. **Il est vu** : le porteur voit, en plus des six partenaires de R33, tout partenaire large et libre à portée de sa vue.
3. **Il est servi** : pour un porteur qui n'est pas lui-même dans un couloir, la passe (au sol et lobée) vers un partenaire large et libre reçoit une préférence, ajoutée à sa note : sa réussite crue × `ailes.preference` (1) × la valeur du lieu du porteur × le besoin d'écarter.
4. **Le besoin d'écarter**, de 0 à 1 : le plus grand de la pression sur le porteur (R35) et du bloc dans l'axe (les adversaires de champ entre le ballon et leur but, dans le tiers axial de la largeur, divisés par `ailes.bloc_plein`, 2, plafonné à 1). Sans adversaire devant lui dans l'axe ni pression, le porteur n'écarte pas.

**Éteint dans le jeu** (vérifié le 2026-12-25, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; la configuration de référence garde son empreinte (graine 1 : `46a2.85fd.9219`). L'interrupteur est `AvecJeuSurLesAiles` dans le moteur, la clé `r222-jeu-sur-les-ailes` pour `--lots`.

**Pour le regarder** : `./simu rejouer --graine 1 --lots candidate,r220-garde-serree,r221-reception-disputee-surface,r222-jeu-sur-les-ailes --a 09:06` (une minute et demie de calcul ; `Empreinte : b4c2.ab1e.a3b4`). Ce qu'on doit voir : à 09:06, le carré 7, dans l'axe à 23 m du but des ronds, serré par deux ronds (à 1,7 m et 2,8 m de lui), donne au carré 6, seul le long de la touche (le rond le plus proche est à 10,7 m) ; à 09:07 le carré 6 envoie le ballon par-dessus vers le carré 11, dans la surface ; le 11 tire à 09:09, but à 09:10. Dans les notes du porteur, la passe du 7 vers le 6 porte `"aile":0.024801` : sans cette préférence elle valait 0,020, contre 0,041 pour attendre ; avec elle, 0,045. Dans tout le match, le ballon passe par les couloirs au milieu de terrain.

**Pour le mesurer** :

- `./simu balayage --plan lot-21 --graines 1-4 --nom r222-essai` (la configuration de référence, puis la même avec R222 : 4 minutes sur quatre cœurs), puis, depuis la racine du dépôt, `python3 specs/moteur-de-match/calculs/jeu_sur_les_ailes.py --balayage jeu/sorties/balayage/r222-essai.csv` : pour chaque configuration (« SANS R222 », « AVEC R222 »), les passes, les tirs, les buts, les centres et les trois répartitions par couloir du tableau ci-dessous, avec leur intervalle à 95 % (Wilson). `./simu synthese --fichier r222-essai` donne aussi les tirs, les buts et les passes, sans les couloirs.
- `python3 specs/moteur-de-match/calculs/jeu_sur_les_ailes.py jeu/sorties/matchs/match-1.journal.jsonl` (depuis la racine du dépôt, après un `rejouer` ou un `match` ; plusieurs journaux s'additionnent) : les mêmes comptes pour un match, lus dans son journal. Avec `--notes jeu/sorties/matchs/match-1.decisions.jsonl` en plus (fichier écrit par `./simu match --graine 1 --lots candidate,r220-garde-serree,r221-reception-disputee-surface --notes-du-porteur`) : le tableau du diagnostic ci-dessus.

**Ce que ça donne** (mesure du 2026-12-25, scénario `base`, graines 1 à 4, par équipe et par match ; 4 graines seulement : un bruit de ±1,5 but et de ±3 tirs) :

| | Référence | Référence + R222 | Réel |
|---|---|---|---|
| Passes arrivant dans le tiers offensif : aile / couloirs intérieurs / axe | 2 % / 9 % / 89 % | 21 % / 22 % / 56 % | |
| Actions parties du tiers offensif : aile / couloirs / axe | 6 % / 17 % / 77 % | 27 % / 24 % / 49 % | 54 % / 22 % / 24 % |
| Actions parties du milieu de terrain : aile / couloirs / axe | 19 % / 36 % / 44 % | 49 % / 31 % / 20 % | aile 46 % |
| Passes (part reçue) | 380 (75 %) | 492 (74 %) | 429 (83 %) |
| Tirs (cadrés) | 22,5 (4,9) | 15,5 (5,8) | 11 à 12 |
| Buts | 2,1 | 2,1 | 1,3 |
| Penaltys | 1,4 | 0,9 | 0,15 |
| Corners | 0,4 | 0,0 | 5 |
| Centres du moteur (option « centre ») | 0,5 | 0,4 | 16 |
| Passes lobées de l'aile du tiers offensif vers la surface | 1,5 | 11,4 | |

« Aile » : à plus de 20,2 m de l'axe ; « couloirs intérieurs » : de 11,3 m à 20,2 m ; « tiers offensif » : les 35 derniers mètres vers le but attaqué. Les « actions » sont les passes, centres, tirs, têtes, dégagements, duels et remises en jeu, rangés à leur place de départ, comme la fiche 09. Graine par graine, les quatre vont dans le même sens : passes arrivant sur l'aile du tiers offensif 3, 2, 1, 2 % → 21 % les quatre fois ; tirs du match 47 → 32, 45 → 33, 43 → 26, 45 → 33. Avec la mesure d'avant (les deux tiers d'extrémité, graine 1) : aile 13 % → 29 %, couloirs 6 % → 21 %, axe 80 % → 50 %.

**Ce que disent ces chiffres.** Le milieu de terrain rejoint le réel (49 % d'actions sur l'aile pour 46 %). Le dernier tiers fait la moitié du chemin (27 % pour 54 %) et ne monte plus avec la préférence (31 % avec `ailes.preference` à 4). Les tirs baissent d'un tiers. Les passes dépassent le réel (492 pour 429). Trois défauts restent, mesurés sur la graine 1 :

1. **Le joueur large qui a le ballon attend** : dans le dernier tiers, sur l'aile, il temporise à une décision sur deux (47 %), il avance le long de la touche 7 fois sur 100. Dans le vrai football il dribble (15 % des actions de l'aile) ou centre (10 %). C'était déjà vrai avant le lot (52 %).
2. **Le centre du moteur n'est presque jamais choisi** (0,4 par match) : le joueur large envoie une passe lobée dans la surface à la place (11,4 par match), ce qu'une base de données réelle compte comme un centre. L'option « centre » perd contre cette passe.
3. **Aucun corner** : les passes lobées vers la surface sont reçues ou renvoyées de la tête dans le terrain, jamais derrière le but.

**L'étalonnage** (graines 1 et 2 ; valeurs SANS SOURCE, points L21-1 à L21-3 ; données : `qualite/balayage/2026-12-23/lot-21-etalonnage-bloc-4.csv` et `lot-21-etalonnage-bloc-2.csv`, le tableau ci-dessus dans `lot-21.csv`). Part des actions sur l'aile, au milieu de terrain puis dans le tiers offensif, selon `ailes.preference` : avec `ailes.bloc_plein` à 4, 26 % et 12 % (0,5), 43 % et 20 % (1), 52 % et 27 % (2), 57 % et 31 % (4) ; avec `ailes.bloc_plein` à 2, 42 % et 20 % (0,7), 49 % et 27 % (1), 51 % et 27 % (1,5). Les valeurs gardées (2 et 1) donnent le milieu de terrain le plus proche du réel (46 %) ; les passes montent avec la préférence (471 à 0,7, 500 à 1, 540 à 1,5 sur ces deux graines). Trois écritures abandonnées : la préférence donnée aussi au porteur placé dans un couloir (46 % des passes vont alors d'un joueur de couloir à un autre du même côté, en va-et-vient, 1 485 passes dans le match) ; une préférence fixe, sans la réussite ni la valeur du lieu (59 % des actions du milieu sur l'aile, 27 % dans le dernier tiers, 71 % de passes reçues) ; `ailes.bloc_plein` à 4 (devant la surface il ne reste que deux ou trois défenseurs entre le ballon et le but : le besoin y tombait à 0,5).

### Les tests

`tests/Match.Agents/TestsDuLot21.cs` (13 tests) : large et libre, et le besoin d'écarter, calculés de tête ; la scène (A7 dans l'axe à 35 m du but, A9 seul dans le couloir, un défenseur devant : la passe vers A9 reçoit p × 1 × 0,02929375 × 0,5, au sol et lobée ; éteinte, A7 garde le ballon ; allumée, il sert A9) ; entouré de sept partenaires plus proches, A7 ne voit A9 que règle allumée ; A9 serré à 3 m, A9 à 15 m de l'axe, porteur dans un couloir, personne devant le porteur : aucune préférence, même empreinte qu'éteinte ; `ailes.preference` à 0 ; l'interrupteur ; les trois réglages refusés.

**Les tests lancés** (2026-12-25) : tout l'espace `Jeu.Tests.Agents` (dont les 13 tests du lot 21) : 1 477 tests, 1 473 réussis, 1 ignoré, 3 rouges, tous trois déjà rouges avant ce lot et sans lien avec lui : « Références agents (1.4c2) » (l'empreinte des réglages enregistrée, `c8e0.57ce.4b8d`, date d'avant le lot 20 ; elle vaut maintenant `2b01.b0f0.6595`), « Lot 14b, réglage » (le test attend un coefficient que le fichier ne porte plus) et « Fin de situation » (le compte de situations du dépôt). `Jeu.Tests.Decision` : 603 sur 603. Ligne de commande, données et architecture : 2 rouges déjà là avant ce lot (`TestsDeNettoyer`, deux tests « situation inconnue » dont la liste attendue ignore `banc-tir-essai`). La suite complète n'a pas été lancée.

### Modules touchés hors de la Décision

- `src/Commande/Commandes/CommandeMatch.cs` : la commande `match` accepte `--lots a,b,c`, comme `rejouer` (sans elle, les notes du porteur d'une configuration qui contient R212 à R222 ne pouvaient pas s'écrire).
- `src/Commande/Balayage/Partie.cs` et `CommandeBalayage.cs` : onze colonnes de plus dans le fichier d'un balayage, lues dans le journal : `passes_recues`, `passes_t3off_aile`, `passes_t3off_couloir`, `passes_t3off_axe`, `passes_lobees_aile_vers_surface`, `actions_off_aile`, `actions_off_couloir`, `actions_off_axe`, `actions_mil_aile`, `actions_mil_couloir`, `actions_mil_axe`.
- `src/Commande/NotesDuPorteurEnFichier.cs` : règle allumée, une passe préférée porte le champ `aile` (la préférence ajoutée à sa note).

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. « Large » se lit sur le seuil du centre (`centre.largeur_min`, 20 m de l'axe) ; « libre » : aucun adversaire de champ à moins de 5 m de sa place.
2. Le bloc compte les adversaires de champ plus près de leur but que le ballon, dans le tiers axial de la largeur ; deux suffisent pour un besoin entier.
3. Le porteur placé dans un couloir n'a pas de préférence (il n'« écarte » pas) ; il voit quand même les partenaires larges et libres.
4. La préférence se mesure à la valeur du lieu du porteur : écarter garde ce que valait l'attaque là où elle était. Avec une valeur fixe, la règle pesait trois fois plus au milieu que devant la surface.
5. Le gardien qui a le ballon en jeu suit la règle ; une remise en jeu, non.
6. Les trois valeurs `ailes.*` sont SANS SOURCE (points L21-1 à L21-3) ; `ailes.preference` et `ailes.bloc_plein` sont étalonnées sur deux graines.

### Ce qui n'est pas fait

- Pas de spécification dans `specs/`, pas de fichier de situation ni de clé `regles_allumees` : les scènes vivent dans le test, montées sur `s125`.
- Le joueur large qui a le ballon (déborder, dribbler, centrer) : les défauts 1 à 3 ci-dessus. Le défaut 2 (le centre) est repris par R223, le lot 22, section suivante : c'était d'abord un problème de comptage.
- Pas mesurée avec les lots 16, 17 et 18, ni sur le scénario `differencie`, ni sur 20 graines.
- La défense ne lit pas R222 : elle ne se décale pas plus vite vers le joueur large (dans le dernier tiers, son adversaire le plus proche est à 4,4 m en médiane quand il a le ballon).

## Le lot 22 : les centres de l'ailier (R223, 2026-12-25 : codé, éteint par défaut)

**Le comportement reproduit.** Le joueur de côté qui a le ballon dans le dernier tiers et un partenaire dans la surface centre, à ras de terre ou en l'air. Un centre n'est pas une passe : il part vers une zone que l'attaquant et les défenseurs attaquent ensemble, et il n'arrive qu'une fois sur quatre : 16,1 centres par équipe et par match (Wyscout, `recherche/statistiques/09-wyscout-ouvert-repartition-par-zone.md`, fait 4), dont 24 à 29 % réussis (la consigne ; 23,6 % et 28,9 % dans `recherche/tactique/14-decision-de-centrer.md`, faits 11 et 7). Dans la zone large du dernier tiers, 31 % des possessions du porteur finissent par un centre (`recherche/tactique/14-decision-de-centrer.md`, fait 1, un club). Il n'y a pas encore de fichier dans `specs/` : la règle est écrite en tête de `src/Match.Agents.Decision/LesCentresDeLAilier.cs`.

**Le diagnostic, avant le code** (graines 1 à 4, configuration de référence du 25/12, « candidate-plus2 » : la candidate avec R220, R221 et R222 ; journaux et notes du porteur ; 1 257 décisions du joueur large, à 20 m ou plus de l'axe dans les 35 derniers mètres). **C'est d'abord un problème de comptage.**

| Question | Mesure | En cause ? |
|---|---|---|
| Le joueur large envoie-t-il le ballon dans la surface ? | 19,6 fois par équipe et par match (réel : 16). 38 % [33 ; 42] de ses possessions dans la zone finissent ainsi (réel : 31 %) | Non |
| Comment ces ballons sont-ils écrits ? | « passe » lobée 13,0, « passe » au sol 6,5, « centre » 0,1 : le journal ne compte presque aucun centre | **Oui** |
| Combien arrivent ? | 43 % [35 ; 50] (67 sur 157) ; réel : 24 à 29 %. Ils sont joués comme des passes : le partenaire visé part au ballon sans attendre sa réaction, n'est jamais surpris, contrôle sans manque de préparation | **Oui** |
| Que vaut l'option « centre » face à la passe lobée ? | Notée dans 565 décisions, la meilleure 1 fois. Vers le même partenaire, même réussite (0,58 contre 0,59), mais le centre ne vaut que la remise de la tête (Q médian 0,037) et la lobée ce que fera le receveur (Q médian 0,128) : la lobée est au-dessus 96 fois sur 100 | Oui, mais sans effet : la lobée EST le centre |
| Et face à l'attente ? | L'option « centre » vaut moins que l'attente 99 fois sur 100 (note médiane 0,020 contre 0,084). Mais l'attente ne retient pas le ballon : il temporise à une décision sur deux (50 %), et une possession dans la zone dure 1,0 s (3,1 décisions) | Non |
| Y a-t-il un receveur dans la surface ? | Un partenaire de champ est dans la surface à 12 % des décisions ; l'option « centre » est alors notée 93 fois sur 100 (elle l'est aussi quand il y court : 45 % des décisions) | Non |
| À quelle distance de la ligne de but ? | 96 % des décisions à plus de 16,5 m, aucune à moins de 5,5 m ; les centres partent de 26 m en médiane | **Oui, non corrigé** : il ne déborde pas |

**La règle**, pour le porteur de champ, dans le jeu (jamais sur une remise en jeu) :

1. **Le centreur** : il est sur l'aile, dans le dernier tiers (la zone de R146 : à `centre.largeur_min`, 20 m, ou plus de l'axe, à un tiers de la longueur ou moins de la ligne de but adverse).
2. **Son ballon vers la surface est un centre** : quand l'option qu'il retient est une passe, au sol ou lobée, dont le point visé est dans la surface de réparation adverse, le geste est CENTRER vers ce point, avec la trajectoire de l'option : à ras de terre ou en l'air. Les notes, les tirages et le choix ne changent pas.
3. **Personne n'est désigné** : le geste ne porte pas de partenaire. Ce ballon est joué comme tout centre du moteur : chacun, partenaire compris, attend sa réaction avant d'y courir, peut être surpris, et contrôle avec son manque de préparation ; R126 et R221, écrites pour une passe, ne jouent pas ; le jeu de tête, oui. Le journal écrit une ligne `centre`, avec sa trajectoire (`sol` ou `lobee`).

Aucun réglage nouveau : la zone est celle de R146, la surface est une donnée du terrain. `agents.json` et `NomsDesReglages.cs` ne changent pas.

**Éteint dans le jeu** (vérifié le 2026-12-25, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; la configuration de référence garde ses empreintes (graines 1 à 4 : `b4c2.ab1e.a3b4`, `70fa.acac.5134`, `711c.907a.27d4`, `bdb8.cdd1.7298`). L'interrupteur est `AvecCentresDeLAilier` dans le moteur, la clé `r223-centres-de-l-ailier` pour `--lots`.

**Pour le regarder** : `./simu rejouer --graine 1 --lots candidate,r220-garde-serree,r221-reception-disputee-surface,r222-jeu-sur-les-ailes,r223-centres-de-l-ailier --a 33:33` (une minute et demie de calcul ; `Empreinte : 943e.afb4.249c`). Ce qu'on doit voir : à 33:30 le rond 6 prend le ballon au carré 9 le long de la touche, à 30 m de la ligne de but ; à 33:33 il centre à ras de terre vers l'entrée de la surface des carrés, où le rond 11 court ; le 11 reçoit dans la surface à 33:35, tire à 33:36, le gardien carré repousse, le carré 2 ramasse à 33:37. Dans le journal, la ligne de 33:33 est `"genre":"centre"`, `"trajectoire":"sol"`, `"issue":"recue"`. Un centre en l'air repris : à 46:12, le carré 2 centre, le carré 8 tire à 46:14.

**Pour le mesurer** :

- `./simu balayage --plan lot-22 --graines 1-4 --nom r223-essai` (la configuration de référence, puis la même avec R223 : 3 minutes sur quatre cœurs), puis, depuis la racine du dépôt, `python3 specs/moteur-de-match/calculs/centres_de_l_ailier.py --balayage jeu/sorties/balayage/r223-essai.csv` : pour chaque configuration (« SANS R223 », « AVEC R223 »), les centres du jeu et leur part reçue (intervalle à 95 %, Wilson), les corners, les tirs, les buts, les penaltys, les passes et les trois répartitions par couloir.
- `python3 specs/moteur-de-match/calculs/centres_de_l_ailier.py jeu/sorties/matchs/match-1.journal.jsonl` (depuis la racine du dépôt, après un `rejouer` ou un `match` ; plusieurs journaux s'additionnent) : les ballons envoyés de l'aile vers la surface, comment le journal les écrit, la part reçue, ce qui suit (tir, tête, corner). Avec `--notes jeu/sorties/matchs/match-1.decisions.jsonl` en plus (fichier écrit par `./simu match --graine 1 --lots … --notes-du-porteur` ; autant de fichiers de notes que de journaux, dans le même ordre) : le tableau du diagnostic ci-dessus.

**Ce que ça donne** (mesure du 2026-12-25, scénario `base`, graines 1 à 4, par équipe et par match ; 4 graines seulement : un bruit de ±1,5 but et de ±3 tirs ; données : `qualite/balayage/2026-12-23/lot-22.csv`) :

| | Référence | Référence + R223 | Réel |
|---|---|---|---|
| Centres du jeu (lignes `centre`, hors corner et coup franc) | 0,1 | 19,0 (13,6 en l'air, 5,4 à ras de terre) | 16 |
| Centres reçus | (les mêmes ballons écrits « passe » : 43 % [35 ; 50]) | 24 % [18 ; 32] (37 sur 152) ; en l'air 23 %, à ras de terre 28 % | 24 à 29 % |
| Un tir de la même équipe dans les 5 s après le centre | 22 % [16 ; 29] | 11 % [7 ; 17] | 16 % (fiche 14, fait 5) |
| Corners | 0,0 | 0,25 | 5 |
| Tirs (cadrés) | 15,5 (5,8) | 14,8 (4,4) | 11 à 12 |
| Buts | 2,1 | 2,1 | 1,3 |
| Penaltys | 0,9 | 0,75 | 0,15 |
| Passes (part reçue) | 492 (74 %) | 475 (75 %) ; avec les centres : 494 | 429 (83 %) |
| Passes arrivant dans le tiers offensif : aile / couloirs intérieurs / axe | 21 % / 22 % / 56 % | 19 % / 24 % / 57 % (les centres n'y sont plus comptés) | |
| Actions parties du tiers offensif : aile / couloirs / axe | 27 % / 24 % / 49 % | 26 % / 24 % / 50 % | 54 % / 22 % / 24 % |
| Actions parties du milieu de terrain : aile / couloirs / axe | 49 % / 31 % / 20 % | 49 % / 30 % / 21 % | aile 46 % |

Graine par graine (total du match) : centres du jeu 0, 0, 1, 0 → 38, 34, 37, 43 ; tirs 32, 33, 26, 33 → 31, 37, 25, 25 ; buts 5, 2, 5, 5 → 4, 6, 3, 4 ; corners 0 → 1, 1, 0, 0 ; penaltys 1, 2, 3, 1 → 1, 2, 1, 2.

**Ce que disent ces chiffres.** Les centres sont maintenant comptés (19 pour 16 réels) et réussis comme dans le vrai football (24 % pour 24 à 29 %). Sur 152 centres : 37 reçus, 89 interceptés (32 par le gardien, 57 par un défenseur), 24 renvoyés, 2 sortis. Les tirs, les buts et les parts par couloir ne bougent pas plus que le bruit de quatre graines. Trois défauts restent :

1. **Presque aucun corner** (0,25 pour 5) : la défense reprend un centre de la tête 12 fois sur 100, et elle le renvoie dans le terrain, jamais derrière son but. Cela se joue dans la Physique (où part une tête de dégagement, un tir contré, un arrêt du gardien), pas dans la décision du centreur.
2. **Le joueur large ne déborde pas** : ses centres partent de 26 m de la ligne de but en médiane, aucun de moins de 5,5 m. Dans le vrai football, plus il est près de la ligne de but, plus il centre (fiche 14, fait 3). C'est la conduite de l'ailier (`recherche/tactique/15-conduite-de-l-ailier.md`), un autre lot.
3. **Le centreur se trompe sur sa réussite** : il note encore ce ballon comme une passe (réussite médiane 0,59) alors qu'il n'arrive qu'une fois sur quatre.

**Une écriture essayée et abandonnée** (mêmes graines) : le centre qui garde son partenaire désigné (le même ballon qu'une passe, écrit `centre`) : 20,6 centres, reçus 43 % [36 ; 51], 17,8 tirs. Le comptage était corrigé, pas la réussite.

### Les tests

`tests/Match.Agents/TestsDuLot22.cs` (9 tests) : le centreur et la surface, bords compris, calculés de tête ; la scène (A7 sur l'aile à 25 m de la ligne de but, A9 dans la surface : éteinte, une ligne `passe` qui vise A9 ; allumée, au même pas, une ligne `centre`, même point visé, même trajectoire, sans partenaire visé, et les mêmes décisions option par option) ; le centre à ras de terre (le ballon ne quitte pas le sol) ; le centre aérien (un défenseur sur la ligne au sol : le ballon monte à plus d'un mètre) ; personne n'est désigné (A9 contrôle sans être « visé ») ; A7 à 15 m de l'axe, A7 à 37 m de la ligne de but, A9 hors de la surface : la frappe reste une passe, même empreinte qu'éteinte ; l'interrupteur.

**Les tests lancés** (2026-12-25) : `Jeu.Tests.Agents`, `Jeu.Tests.Architecture` et `Jeu.Tests.Decision` (54 minutes) : 2 239 tests, 2 235 réussis, 1 ignoré, 3 rouges, tous trois déjà rouges avant ce lot et sans lien avec lui (les mêmes qu'au lot 21) : « Fin de situation » (le compte de situations du dépôt), « Lot 14b, réglage » (le test attend un coefficient que le fichier ne porte plus) et « Références agents (1.4c2) » (l'empreinte des réglages enregistrée date d'avant le lot 20). Les 9 tests du lot 22 : 9 sur 9. La suite complète n'a pas été lancée.

### Modules touchés hors de la Décision

- `src/Match.Agents.Physique/LeBallonJoue.cs` (une ligne) : le geste CENTRER accepte le paramètre `trajectoire` ; `sol` : le centre est frappé comme une passe au sol. Sans ce paramètre (tous les centres d'avant le lot), il est lobé comme avant. La physique du ballon ne change pas.
- `src/Commande/Balayage/Partie.cs` et `CommandeBalayage.cs` : trois colonnes de plus dans le fichier d'un balayage, lues dans le journal : `centres_du_jeu`, `centres_du_jeu_recus`, `centres_du_jeu_au_sol`.

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. « Dans la surface » se lit sur le point visé de la passe (la place du partenaire plus sa course), comme l'option « centre » de R177 : un ballon donné vers un partenaire qui va entrer dans la surface est un centre.
2. Un centre n'a pas de partenaire désigné. C'est ce choix qui fait passer la part reçue de 43 % à 24 % ; avec un partenaire désigné, le centre est une passe sous un autre nom.
3. Aucune préférence « centrer plutôt qu'attendre » n'est ajoutée : le nombre de centres dépasse déjà le réel (19 pour 16), et l'attente ne dure qu'une seconde.
4. Le centreur note encore ce ballon comme une passe (défaut 3). Lui faire lire la vraie réussite ferait baisser le nombre de centres ; il faudrait alors régler une préférence pour le retrouver.
5. Le gardien qui a le ballon ne centre pas ; une remise en jeu non plus (corners et coups francs ont leurs règles, lot 15).

### Ce qui n'est pas fait

- Pas de spécification dans `specs/`, pas de fichier de situation ni de clé `regles_allumees` : les scènes vivent dans le test, montées sur `s125`.
- Les corners et le débordement de l'ailier (défauts 1 et 2). Le défaut 1 est repris par R224, le lot 23, section suivante : les corners ne viennent pas des têtes de dégagement.
- Les notes du porteur écrivent encore `passe_sol` ou `passe_lobee` pour ce choix ; le journal, lui, écrit `centre`.
- La liste d'actions de `technique/plan-technique.md` et de la spécification (ligne `CENTRER` : « le point Z ») ne dit pas encore le paramètre `trajectoire` : à ajouter par le CTO et `design-technique`.
- L'option « centre » du moteur (R177, R219) reste notée et presque jamais retenue : elle fait double emploi avec la passe vers la surface.
- Pas mesurée avec les lots 16, 17 et 18, ni sur le scénario `differencie`, ni sur 20 graines.

## Le lot 23 : les sorties de la défense (R224, 2026-12-25 : codé, éteint par défaut)

**Le comportement reproduit.** La défense ne renvoie pas tout proprement dans le terrain. Un défenseur qui joue le ballon de la tête avec un adversaire au duel ne choisit pas où il part : il le renvoie d'où il vient (`recherche/tactique/05-jeu-de-tete-tacle-compensation.md`, source H2 : « clear back the way the ball came »), et ce ballon finit souvent en touche ou derrière sa ligne de but. Un gardien garde dans ses mains le tir lent qui arrive près de lui ; celui qu'il ne peut pas garder, il le pousse sur le côté, pas devant son but. Dans le vrai football, une équipe obtient 4,7 à 5,4 corners par match (`recherche/statistiques/05-reperes-fiche-d-arret.md`). **D'où viennent ces corners (tête, tir contré, arrêt) et quelle part des arrêts est captée : aucune source publiée** (même fiche : « non trouvé »). Il n'y a pas encore de fichier dans `specs/` : la règle est écrite en tête de `src/Match.Agents.Physique/LesSortiesDeLaDefense.cs`.

**Le diagnostic, avant le code** (graines 1 à 4, configuration de référence du 25/12, « candidate-plus3 » : la candidate avec R220 à R223 ; journaux, lus par `specs/moteur-de-match/calculs/sorties_de_la_defense.py`). La consigne supposait que les têtes de dégagement repartent mal ; la mesure dit autre chose : **les ballons qui feraient des corners ne sont presque jamais joués de la tête.**

| Geste de la défense | Mesure (quatre matchs) | Où part le ballon |
|---|---|---|
| Tête de dégagement dans un duel | 25. À 21,3 m de sa ligne de but en médiane (de 14,6 à 24,4), aucune à moins de 11 m ; 24 sur un long ballon (passe lobée ou dégagement), 1 sur un centre | Loin et large (R111) : 0 corner, 0 touche |
| Tête de dégagement sans duel | 54. À 17,8 m en médiane ; 4 à moins de 11 m | Loin et large : 0 corner, 1 touche |
| Tir contré | 24, soit 3,0 par équipe et par match (réel : 3,0 à 3,9) | Posé à 3 m du contreur, **à l'arrêt** (R55 : vitesse 0,0 m/s) : 0 sortie |
| Arrêt du gardien | 19 : **2 captés (11 % [3 ; 31]), 17 repoussés** ; tirs repoussés à 18,4 m/s en médiane (15 à 23) | Repoussés : vers la touche 17 sur 17, mais vers le terrain 11 sur 17 ; 6,5 m en médiane ; repris par la défense 14, par l'attaque 2 ; 1 corner |
| Centre du jeu : qui le touche le premier | 152 : **un défenseur du pied, contrôle réussi, 57 (38 % [30 ; 45])** ; le gardien dans ses mains 32 (21 %) ; l'attaque du pied 31 (20 %) ; un défenseur de la tête 19 (12 %, dont 18 sans duel) ; l'attaque de la tête 6 ; un défenseur, contrôle raté, 5 ; personne 2 | Le défenseur garde le ballon dans les pieds |

Deux corners en quatre matchs (0,25 par équipe et par match), dont un sur un arrêt repoussé.

**La règle** :

1. **Le dégagement de la tête disputé.** Une tête de dégagement (R110 : dans sa zone de danger) jouée dans un duel aérien (R85) ne suit plus R111 (« loin du but » et « large »). Le ballon repart **d'où il vient** : la direction opposée à sa vitesse au sol au contact, tournée de z × `sorties.tete_erreur_angle` (45°) au lieu de z × `duel_aerien.erreur_angle` (20°). Ballon tombé droit : vers la touche la plus proche. Le vol ne change pas (lobé, 8 m/s, retombée à 15 m). Un long ballon repart vers l'avant ; un centre repart vers son aile, un corner vers son coin, et avec la dispersion ce ballon-là recule souvent vers la ligne de but. Une tête de dégagement sans duel garde R111 (même fiche, source H1 : haut, large, loin).
2. **L'arrêt capté.** Pour un arrêt fait au-delà des bras (R204 : e va de 0, près du corps, à 1, au bout du plongeon), le gardien garde le ballon si e ne dépasse pas la part captée, qui baisse avec la vitesse v du tir : 1 jusqu'à `sorties.vitesse_captee` (12 m/s), 0 à partir de `sorties.vitesse_repoussee` (26 m/s), droite entre les deux (un tir à 19 m/s : 0,5 ; à 23 m/s : 3/14). Sans effet sans R204.
3. **Le ballon repoussé part sur le côté.** R204 le renvoie à 1 en largeur pour (2e − 1) en profondeur vers la ligne de but : négatif quand e < 0,5, le ballon revient alors devant le but. Règle allumée, la profondeur est e : de 0 (le long de la ligne de but) à 1 (à 45° derrière la ligne). Le côté, la vitesse du ballon repoussé et la garde du poteau (jamais de but par le gardien) ne changent pas.

Aucun tirage de plus : la tête emploie le z déjà tiré, l'arrêt n'en tire pas.

**Éteint dans le jeu** (vérifié le 2026-12-25, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; la configuration de référence garde ses empreintes (graines 1 à 4 : `943e.afb4.249c`, `325d.81e8.1e1e`, `5d5e.7360.0a9f`, `db85.da6c.0b09`, les mêmes que dans le balayage `plus3-12` fait avant le code). L'interrupteur est `AvecSortiesDeLaDefense` dans le moteur, la clé `r224-sorties-de-la-defense` pour `--lots`.

**Pour le regarder** : `./simu rejouer --graine 3 --lots candidate,r220-garde-serree,r221-reception-disputee-surface,r222-jeu-sur-les-ailes,r223-centres-de-l-ailier,r224-sorties-de-la-defense --a 35:45` (une minute et demie de calcul ; `Empreinte : b277.a165.d216`). Ce qu'on doit voir (seconde période, les carrés attaquent à droite) : à 35:49 le carré 10 tire, à 9 m de la ligne de but ; à 35:50 le gardien rond, sorti à 3 m de sa ligne, repousse le ballon sur le côté ; à 35:51 le ballon sort derrière la ligne de but, à 9 m du centre du but : corner ; à 36:02 le carré 9 le tire ; à 36:04 le rond 3 gagne son duel de la tête à 12,6 m de sa ligne et renvoie le ballon du côté d'où il vient ; le carré 5 le reprend et tire à côté à 36:07. Un arrêt capté : à 44:14 le rond 9 tire à 13,8 m/s, le gardien carré garde le ballon à 44:15. Dans le journal : `"genre":"arret"`, `"issue":"repousse"` au pas 21501, puis `"issue":"sortie_de_but"`, `"equipe_remise":"B"` au pas 21515 ; `"issue":"capte"` au pas 26557.

**Pour le mesurer** :

- `./simu balayage --plan lot-23 --graines 1-4 --nom r224-essai` (la configuration de référence, puis la même avec R224 : 3 minutes et demie sur quatre cœurs), puis, depuis la racine du dépôt, `python3 specs/moteur-de-match/calculs/sorties_de_la_defense.py --balayage jeu/sorties/balayage/r224-essai.csv` : pour chaque configuration (« SANS R224 », « AVEC R224 »), les corners, les tirs, les buts, les arrêts captés et repoussés (intervalle à 95 %, Wilson), les centres du jeu et leur part reçue, les penaltys, les passes.
- `python3 specs/moteur-de-match/calculs/sorties_de_la_defense.py jeu/sorties/matchs/match-3.journal.jsonl` (depuis la racine du dépôt, après un `rejouer` ou un `match` ; plusieurs journaux s'additionnent) : le tableau du diagnostic ci-dessus pour ce match, et la minute de chaque corner né d'un de ces gestes (« à regarder : graine 3, 35:50 (pas 21501), corner »).

**Ce que ça donne** (mesure du 2026-12-25, scénario `base`, par équipe et par match ; données : `qualite/balayage/2026-12-23/lot-23.csv`, `lot-23-avec-r217.csv`, `lot-23-graines-5-12.csv`, `lot-23-reference-12-graines.csv`) :

| Graines 1 à 4 | Référence | Référence + R224 | + R224 et R217 (le tir dévié, lot 16) | Réel |
|---|---|---|---|---|
| Corners | 0,25 | 0,25 | 1,25 | 4,7 à 5,4 |
| Tirs (cadrés ; contrés) | 14,8 (4,4 ; 3,0) | 13,8 (4,2 ; 2,8) | 14,1 (4,5 ; 2,5) | 11,5 à 14 (3,9 à 4,7 ; 3,0 à 3,9) |
| Buts | 2,12 | 2,00 | 2,12 | 1,3 |
| Arrêts du gardien | 2,4 | 2,5 | 2,4 | 2,9 (10 631 arrêts en 1 826 matchs, même fiche) |
| Arrêts captés | 2 sur 19, 11 % [3 ; 31] | 15 sur 20, 75 % [53 ; 89] | 11 sur 19, 58 % [36 ; 77] | sans source |
| Centres du jeu (part reçue) | 19,0 (24 %) | 20,0 (26 %) | 17,2 (19 %) | 16 (24 à 29 %) |
| Penaltys | 0,75 | 0,88 | 1,38 | 0,15 |
| Passes | 475 | 477 | 505 | 429 |

Graine par graine (total du match), référence → avec R224 : corners 1, 1, 0, 0 → 0, 0, 2, 0 ; tirs 31, 37, 25, 25 → 27, 22, 36, 25 ; buts 4, 6, 3, 4 → 3, 1, 6, 6. Avec R217 en plus : corners 0, 4, 4, 2.

Sur douze graines (1 à 12 ; la référence est le balayage `plus3-12`), par match et avec l'intervalle à 95 % de la moyenne : corners 0,25 ± 0,26 → 0,83 ± 0,58 ; tirs 27,3 ± 3,2 → 28,9 ± 2,5 ; buts 3,25 ± 0,97 → 3,58 ± 1,50 ; penaltys 1,08 ± 0,45 → 2,00 ± 0,76 ; arrêts captés avec R224 : 48 sur 65, 74 % [62 ; 83] ; centres reçus 21 % → 24 %. Douze graines ne suffisent pas pour annoncer un écart sur les tirs, les buts ou les penaltys (il en faut 200) ; la hausse des penaltys est à surveiller.

Dans les journaux des graines 1 à 4 avec R224 : 5 arrêts repoussés, tous vers la ligne de but (11 sur 17 revenaient vers le terrain) : 2 corners, 2 repris par la défense, 1 par l'attaque. 17 têtes de dégagement en duel : une seule recule vers sa ligne de but, aucune ne sort ; l'attaque reprend 10 de ces ballons sur 17 (12 sur 25 avant).

**Ce que disent ces chiffres.** Le gardien capte maintenant trois arrêts sur quatre, et le ballon qu'il repousse ne revient plus devant son but. **Les corners ne viennent pas** (0,25 pour 5 ; 0,4 sur douze graines) : la règle fait bien ce qu'elle dit, mais les gestes qu'elle touche sont trop rares ou trop loin du but. Trois causes, dans l'ordre de leur poids :

1. **Le défenseur contrôle le centre au lieu de le dégager** : 38 centres sur 100 finissent dans les pieds d'un défenseur, contrôle réussi (7 par équipe et par match). Un vrai défenseur, attaquant dans le dos, dégage de volée ou de la tête, souvent en corner ou en touche. C'est une décision (contrôler ou dégager de première), donc un lot de `tech-moteur-ia`, avec sa source à chercher.
2. **Le tir contré s'arrête net** à 3 m du contreur (R55). R217 (le tir dévié, lot 16, hors de la configuration de référence) le fait repartir : avec elle, 1,25 corner par équipe et par match sur ces quatre graines (10 corners, pour 2 sans elle). Elle porte un nombre en dur (`0.6` dans `TirEtGardien.cs`, « Contrer ») et n'a pas été mesurée seule ici.
3. **Les têtes de dégagement se jouent loin du but** (18 à 21 m en médiane) : même tournées vers l'arrière, elles n'atteignent pas la ligne. Elles ne s'en approcheront que si les centres arrivent plus près du but (le débordement de l'ailier, défaut 2 du lot 22).

Le gardien prend aussi 21 % des centres dans ses mains (32 sur 152), ce qui paraît beaucoup ; non étudié ici.

**Écritures essayées et abandonnées** (mêmes graines ; données : `qualite/balayage/2026-12-23/lot-23-sans-la-regle-3.csv` et `lot-23-sans-la-regle-3-graines-5-12.csv`) : la tête disputée envoyée « vers le côté » (la touche la plus proche, 45° de dispersion), première lecture de la consigne : 12 de ces têtes sur 17 reculaient vers leur propre surface, aucune ne sortait, parce qu'elles se jouent dans l'axe à 20 m du but. La règle sans son point 3 (le ballon repoussé garde la direction de R204) : 0 corner sur les graines 1 à 4, 0,38 par équipe sur les graines 5 à 12 ; capter plus d'arrêts retire des ballons repoussés, donc des corners.

### Les tests

`tests/Match.Agents/TestsDuLot23.cs` (16 tests) : la direction « d'où il vient », calculée de tête, vitesse nulle comprise (7 cas) ; la scène `s58-duel` sur vingt graines (A4 vainqueur dégage au même pas, du même point ; éteinte il vise loin et large, allumée il vise D = C + 15 × (3 ; 27) / √738, soit (11,27 ; 20,38) ; même vitesse, et la même erreur tirée 2,25 fois plus grande ; B9 vainqueur remet : même empreinte ; sans duel, `s58` : même empreinte) ; la part captée aux réglages du dépôt ; les scènes `s155-repousse` et `s155-revient` (part captée 0,5 : l'une reste repoussée et file en corner, l'autre est captée ; tir lent pour le gardien : tout est capté ; tir rapide : tout est repoussé, et le ballon de « revient » part à e en profondeur vers la ligne de but au lieu de revenir vers le terrain, à la même vitesse, du même côté ; éteinte : rien ne change) ; sans R204 : même empreinte ; l'interrupteur ; les quatre réglages refusés.

**Les tests lancés** (2026-12-25) : `Jeu.Tests.Agents`, `Jeu.Tests.Architecture` et la classe `TestsDesDonneesDuMoteurAgents` (56 minutes 39) : 1 671 tests, 1 667 réussis, 1 ignoré, 3 rouges, tous trois déjà rouges avant ce lot et sans lien avec lui (les mêmes qu'aux lots 21 et 22) : « Fin de situation » (le compte de situations du dépôt), « Lot 14b, réglage » (le test attend un coefficient que le fichier ne porte plus) et « Références agents (1.4c2) » (l'empreinte des réglages enregistrée, `c8e0.57ce.4b8d`, date d'avant le lot 20 ; avec les trois valeurs `sorties.*` elle vaut maintenant `3a58.dd4e.0745`). Les 16 tests du lot 23 : 16 sur 16. `Jeu.Tests.Decision` et la suite complète n'ont pas été lancés.

### Modules touchés hors de la Physique

- `src/Match.Agents.Etat/InterrupteursDuLot23.cs` (nouveau) ; `src/Match.Agents/MoteurAgents.cs` (`AvecSortiesDeLaDefense`, donné aux deux constructions de la Physique) ; `src/Match.Agents/NomsDesReglages.cs` et `donnees/reglages/agents.json` (trois valeurs `sorties.*`, 293 en tout).
- `src/Commande/Balayage/Interrupteurs.cs` (la clé), `Plans.cs` (le plan `lot-23`), `Partie.cs` et `Commandes/CommandeBalayage.cs` : deux colonnes de plus dans le fichier d'un balayage, lues dans le journal : `arrets_captes`, `arrets_repousses`.
- Tests retouchés pour le compte des réglages (290 → 293) : `tests/Donnees/TestsDesDonneesDuMoteurAgents.cs`, `tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`, `tests/Match.Agents/TestsDuMoteurAgents.cs`.
- Dans la Physique : `LesSortiesDeLaDefense.cs` (nouveau), une ligne dans `JeuDeTete.cs` (le choix du dégagement), deux dans `Lot15.cs` (l'arrêt repoussé), une dans `PhysiqueDuPas.cs` (les réglages).

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. « Sous pression » se lit « dans un duel aérien » (un adversaire à 1,5 m du ballon) ; un défenseur seul sous le ballon dégage comme avant.
2. La tête disputée repart « d'où vient le ballon » (fiche 05, H2), et non « vers le côté et vers l'arrière » comme la consigne le disait : pour un centre c'est le côté, pour un long ballon c'est l'avant.
3. Une tête disputée peut finir dans son propre but : aucune garde n'est ajoutée (le vol lobé passe au-dessus de la barre, sauf en fin de course). Non vu dans les quatre journaux lus.
4. Le ballon repoussé ne revient plus jamais vers le terrain : le « ballon relâché » devant le but, que l'attaquant reprend, n'existe plus règle allumée (1 ballon repoussé sur 5 est quand même repris par l'attaque).
5. Les trois valeurs `sorties.*` sont SANS SOURCE (points L23-1 à L23-3), valeurs de départ, non étalonnées. La part d'arrêts captés (75 %) et la part de corners parmi les ballons repoussés n'ont pas de repère réel : à demander à la Recherche.

### Ce qui n'est pas fait

- Pas de spécification dans `specs/`, pas de fichier de situation ni de clé `regles_allumees` : les scènes des tests sont celles du jeu de tête (`s58`) et du lot 15 (`s155`), l'interrupteur s'allume par le moteur.
- Le tir contré : non touché (R55, R217). Le dégagement de première du défenseur sur un centre : non codé (cause 1 ci-dessus, hors de la Physique). Repris par R227, le lot 25 ; R217 y est mesurée seule sur douze graines, et son nombre en dur sorti en réglage (`tir_devie.part_vitesse`).
- Pas mesurée avec les lots 16, 17 et 18 en entier, ni sur le scénario `differencie`, ni sur 200 graines.
- `./simu rejouer` avec `--lots` écrit encore, quand le journal enregistré diffère, « ici : aucune, jeu par défaut » dans sa piste : le message ignore `--lots` (vu pendant la mesure, non corrigé : hors de ce lot).

## Le lot 24 : le hors-jeu et les fautes (R225 et R226, 2026-12-25 : codé, éteint par défaut)

**Le comportement reproduit.** Dans le vrai football, une équipe est sifflée hors-jeu 2,3 à 3,2 fois par match, commet 11 à 13 fautes et reçoit 1,6 à 2,4 cartons jaunes (`recherche/statistiques/05-table-de-reference-du-moteur.md` et `03-duels-fautes-tacles.md`). L'attaquant joue sur la ligne des défenseurs, pas un mètre derrière ; quand cette ligne remonte, il met un temps à la suivre, et le passeur, de loin, ne voit pas qu'il la dépasse d'un pied (`recherche/tactique/08-comportements-defense-attaque.md`, les appels dans le dos ; `01-effets-tactiques-etapes-1-2.md`, le piège du hors-jeu). Le défenseur qui se jette une fraction de seconde trop tard, quand le ballon vient de partir, ne touche plus que le joueur : c'est la faute la plus banale. Dans sa propre surface, il reste debout, parce qu'une faute y coûte un penalty : environ 1 faute sur 80 (`recherche/tactique/13-defenseur-dans-sa-surface.md`, F1 à F3). Il n'y a pas encore de fichier dans `specs/` : les deux règles sont écrites en tête de `src/Match.Agents.Decision/LeHorsJeuDuComportement.cs` (R225) et de `src/Match.Agents.Physique/LesFautesDeContact.cs` (R226).

**Le diagnostic, avant le code** (graines 1 à 4, configuration de référence « candidate-plus3 » ; journaux lus par `specs/moteur-de-match/calculs/hors_jeu_et_fautes.py`) :

| Question | Mesure (quatre matchs, par équipe et par match sauf mention) | Ce que ça dit |
|---|---|---|
| La loi du hors-jeu existe-t-elle ? | Oui : R62, dans la Physique, signale à la frappe et siffle au premier contact. 0 hors-jeu sifflé | Elle est branchée et ne se déclenche jamais |
| Le passeur sert-il un partenaire hors-jeu ? | Sur 3 840 passes et centres, un partenaire est au-delà de la limite 79 fois (2 %) ; il est visé 0 fois | **Le passeur écarte tout partenaire hors-jeu avec le test même de l'arbitre (R37) : il lit la ligne au centimètre** |
| L'attaquant joue-t-il sur la ligne ? | Le partenaire visé est à moins de 1 m de la limite pour 2 % des passes (65 sur 3 688) ; en médiane il est 11,2 m dessous | **Non : il se tient 1 m en jeu (`placement.marge_hors_jeu`, R26)** |
| La défense tient-elle une ligne haute ? | L'avant-dernier défenseur est à 42,0 m de sa ligne de but en médiane, ballon dans le camp adverse ; 28,6 m, ballon entre le milieu et 35 m du but ; 18,6 m ensuite | Oui : elle n'est pas en cause |
| D'où viennent les fautes ? | 6,5 : 3,75 sur un tacle (R82), 2,0 dans un duel aérien (R173), 0,75 sur un dribble seul (R172) | Les trois lois existent |
| Qu'est-ce qui manque ? | 11 duels au sol sur 100 finissent en faute (36 sur 334 ; réel : 28). **41 tacles par match sont lancés au pas même où le porteur frappe** (48, 41, 43, 33) : R114 les déclare « sans objet », sans contact ni sifflet | **Le tacle en retard n'existe pas** |
| Les fautes dans la surface | 12 % des fautes sont commises dans la surface du fautif (6 sur 52), dix fois la part réelle ; toutes donnent un penalty : 0,75 | Le défenseur tacle dans sa surface comme ailleurs |
| Les cartons | 1,0 jaune, 0 rouge | Ils suivent les fautes : trop peu de fautes, trop peu de cartons |

**Les deux règles**, chacune avec son interrupteur.

R225, le hors-jeu vient du comportement (Décision) :

1. **L'attaquant joue sur la ligne** (R26, R27). Sa marge de recul sous la limite du hors-jeu devient `hors_jeu.marge_attaquant` (0 m) au lieu de 1 m. Il vise la hauteur de l'avant-dernier défenseur ; quand la ligne remonte, il se retrouve au-delà le temps de la rattraper.
2. **Le passeur lit la ligne de loin** (R37). Il n'écarte un partenaire pour hors-jeu que s'il dépasse la limite de plus de `hors_jeu.lecture_passeur` (0,02) × sa distance au passeur : 40 cm à 20 m, 60 cm à 30 m. En deçà, il le croit en jeu, note la passe comme une autre, et s'il la joue, la Physique siffle (R62) quand ce partenaire touche le ballon le premier. Aucun tirage.

R226, le tacle en retard et la prudence dans sa surface (Physique) :

1. **Le tacle en retard.** Un tacle « à portée » lancé au pas où le porteur visé frappe (R114) n'est plus sans suite : l'arbitre tire (flux `arbitre`). Chance de faute : la loi de R82 avec `faute.part_retard` en plus. Au lot 24 la valeur était 0,25 (0,35 de face pour un défenseur moyen, 0,50 de dos) ; **la valeur retenue est 0,45 depuis le calibrage 12** (`qualite/balayage/2026-12-23/carte-des-causes.md`), soit 0,55 de face et 0,60 de dos (0,70 ramené à `faute.max`). Les chiffres de mesure et d'étalonnage de ce lot (tableaux plus bas) sont ceux de 0,25. Sous cette chance : faute, le ballon est mort avant la frappe, coup franc où était le porteur. Sans faute : rien, comme avant.
2. **La prudence dans sa surface.** Pour un contact dans la surface de réparation du fautif, la chance de faute, quelle qu'en soit la loi (tacle, tacle en retard, dribble, duel aérien), est multipliée par `faute.coefficient_surface` (0,2).
3. **Le carton du tacle en retard** (R210, sans tirage). Le porteur avait joué : cette faute ne « détruit » jamais « une occasion nette » (pas de rouge à ce titre). Si elle ne remplit aucun autre cas et que le tacleur courait à `faute.vitesse_imprudente` (5 m/s) ou plus, carton jaune, motif `tacle_en_retard`.

**Éteint dans le jeu** (vérifié le 2026-12-25, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; la configuration de référence garde ses empreintes (graines 1 à 6 : `943e.afb4.249c`, `325d.81e8.1e1e`, `5d5e.7360.0a9f`, `db85.da6c.0b09`, `6c26.bead.1b57`, `caaa.1c01.e907`, les mêmes que dans `lot-23-reference-12-graines.csv`). Les interrupteurs sont `AvecHorsJeuDuComportement` et `AvecFautesDeContact` dans le moteur, les clés `r225-hors-jeu` et `r226-fautes` pour `--lots` (deux clés : une règle de la Décision, une de la Physique, qu'on peut mesurer chacune seule).

**Pour le regarder** : `./simu rejouer --graine 2 --lots candidate,r220-garde-serree,r221-reception-disputee-surface,r222-jeu-sur-les-ailes,r223-centres-de-l-ailier,r225-hors-jeu,r226-fautes --a 23:38` (une minute et demie de calcul ; `Empreinte : ed9e.0756.8e57`). Ce qu'on doit voir (première période, les ronds attaquent à droite) :

- à **23:42**, dans le camp des ronds, le rond 8 vient d'intercepter le ballon ; le carré 10, lancé, le tacle au moment où il joue : faute, **carton jaune**, coup franc pour les ronds ;
- à **24:56**, à 16 m de la ligne de but des carrés, le rond 6 donne au rond 8, à 5 m de lui ; le rond 8 était 80 cm derrière la défense une demi-seconde plus tôt, le carré 5 recule vers lui, et il le dépasse encore de 6 cm à la frappe : **hors-jeu**, coup franc pour les carrés ;
- à **25:40**, le rond 11 revient d'une position de hors-jeu (1 m au-delà une demi-seconde plus tôt) ; il dépasse encore le carré 4 de 17 cm quand le rond 9 lui donne le ballon, à 14 m : **hors-jeu** sifflé à 25:41, quand il touche le ballon.

Le hors-jeu le plus net du match (34 cm) est à 52:44 : long ballon du rond 2 vers le rond 10, sifflé à 52:46. Dans le journal : `"genre":"duel"`, `"issue":"faute"`, `"en_retard":true`, puis `"genre":"carton"`, `"motif":"tacle_en_retard"` au pas 14221 ; `"genre":"passe"`, `"issue":"hors_jeu"` au pas 14960, `"genre":"hors_jeu"` au pas 14963.

**Pour le mesurer** :

- `./simu balayage --plan lot-24 --graines 1-6 --nom lot-24` (la configuration de référence, puis la même avec R225 et R226 : six minutes sur quatre cœurs ; si `sorties/balayage/lot-24.csv` existe déjà, seuls les matchs qui manquent sont joués), puis, depuis la racine du dépôt, `python3 specs/moteur-de-match/calculs/hors_jeu_et_fautes.py --balayage jeu/sorties/balayage/lot-24.csv` : pour chaque configuration (« SANS LE LOT 24 », « AVEC LE LOT 24 »), les hors-jeu, les fautes, les jaunes, les rouges, les penaltys, les tirs, les buts et les passes, par équipe et par match, avec l'intervalle à 95 % et le détail graine par graine.
- `python3 specs/moteur-de-match/calculs/hors_jeu_et_fautes.py jeu/sorties/matchs/match-2.journal.jsonl` (depuis la racine du dépôt, après un `rejouer` ou un `match` ; plusieurs journaux s'additionnent) : le tableau du diagnostic ci-dessus pour ce match, et la minute de chaque hors-jeu, de chaque tacle en retard et de son carton (« graine 2, 24:56 (pas 14963) : hors-jeu du n° 8 de A »).

**Ce que ça donne** (mesure du 2026-12-25, scénario `base`, par équipe et par match ; données : `qualite/balayage/2026-12-23/lot-24.csv`, `lot-24-graines-7-12.csv`, `lot-24-r225-seule.csv`, `lot-24-r226-seule.csv`, et `lot-23-reference-12-graines.csv` pour la référence des graines 7 à 12) :

| | Référence, graines 1 à 6 | + lot 24, graines 1 à 6 | R225 seule | R226 seule | Référence, 12 graines | + lot 24, 12 graines | Réel |
|---|---|---|---|---|---|---|---|
| Hors-jeu | 0,00 | **2,33** | 3,00 | 0,00 | 0,04 | **2,54** | 2,3 à 3,2 |
| Fautes | 6,50 | **12,00** | 6,58 | 11,92 | 6,12 | **12,38** | 11 à 13 |
| Jaunes | 0,92 | **2,58** | 0,92 | 2,25 | 0,71 | **2,54** | 1,6 à 2,4 |
| Rouges | 0,08 | 0,08 | 0,00 | 0,00 | 0,08 | 0,12 | 0,08 à 0,12 |
| Penaltys | 0,58 | 0,33 | 0,75 | 0,58 | 0,54 | 0,29 | 0,15 |
| Tirs | 13,2 | 13,2 | 15,7 | 14,8 | 13,6 | 14,5 | 11,5 à 14 |
| Buts | 2,00 | 1,83 | 1,92 | 1,58 | 1,62 | 1,67 | 1,3 |
| Passes | 472 | 469 | 477 | 481 | 472 | 475 | 429 |

Graine par graine (total du match, graines 1 à 6), référence → avec le lot 24 : hors-jeu 0, 0, 0, 0, 0, 0 → 4, 9, 2, 2, 5, 6 ; fautes 9, 16, 11, 16, 14, 12 → 18, 21, 26, 33, 27, 19 ; jaunes 2, 2, 1, 3, 1, 2 → 6, 4, 5, 7, 3, 6 ; penaltys 1, 2, 1, 2, 0, 1 → 0, 0, 1, 3, 0, 0 ; tirs 31, 37, 25, 25, 22, 18 → 26, 24, 30, 32, 18, 28 ; buts 4, 6, 3, 4, 2, 5 → 4, 1, 4, 3, 8, 2.

Sur douze graines, par match et avec l'intervalle à 95 % de la moyenne, avec le lot 24 : hors-jeu 5,08 ± 1,66 ; fautes 24,75 ± 2,83 (référence : 12,25 ± 1,64) ; jaunes 5,08 ± 0,95 (1,42 ± 0,45) ; rouges 0,25 ± 0,26 ; penaltys 0,58 ± 0,51 (1,08 ± 0,45) ; tirs 29,0 ± 3,5 (27,3 ± 3,2) ; buts 3,33 ± 1,03 (3,25 ± 0,97) ; passes 950 ± 23 (944 ± 13). Les graines 7 à 12 n'ont pas servi à l'étalonnage : seules, elles donnent 2,75 hors-jeu, 12,75 fautes, 2,50 jaunes, 0,17 rouge, 0,25 penalty.

Dans les journaux des graines 1 à 4 avec le lot 24 : 12,25 fautes, dont 5,25 sur un tacle en retard, 3,88 sur un tacle, 2,50 dans un duel aérien, 0,62 sur un dribble ; 21 duels au sol sur 100 finissent en faute (78 sur 377 ; réel : 28) ; 4 fautes sur 98 dans la surface du fautif (4 % ; 12 % avant) ; cartons jaunes par motif : tacle en retard 11, par derrière 8, attaque prometteuse 2, occasion nette 1. Un partenaire est au-delà de la limite à 6 % des frappes (2 % avant) ; le partenaire visé est à moins de 1 m de la limite pour 6 % des passes (2 % avant), et au-delà 23 fois (0 avant) : 17 hors-jeu sifflés.

**Ce que disent ces chiffres.** Les hors-jeu, les fautes et les jaunes passent de presque rien à la fourchette réelle, sur les graines de l'étalonnage comme sur les six autres ; les tirs, les buts et les passes ne bougent pas plus que le bruit ; les penaltys baissent (0,54 → 0,29 sur douze graines) sans atteindre 0,15. **Douze graines ne suffisent pas pour annoncer un écart** sur les rouges, les penaltys, les tirs ou les buts : il en faut 200. Ce qui reste faux ou à surveiller :

1. **Tous les hors-jeu sifflés sont courts** : de 1 à 34 cm dans le match de la graine 2. À l'œil, l'attaquant est sur la ligne. Les vrais hors-jeu d'un mètre ou deux (l'attaquant parti trop tôt) n'existent pas : la règle ne laisse passer que ce que le passeur ne peut pas voir.
2. **Les jaunes sont au haut de la fourchette** (2,5 pour 1,6 à 2,4), dont un sur deux pour un tacle en retard.
3. **Les tacles tentés restent deux fois trop nombreux** (44 par équipe et par match, réel 15 à 18) : la faute du tacle en retard vient de là. C'est une décision du défenseur, donc un lot de `tech-moteur-ia`. Repris par R228, le lot 25, section suivante : avec elle, 16,5 tacles, et les fautes retombent à 8,3 (`faute.part_retard` est à reprendre).
4. **Les dribbles réussis baissent** dans les quatre journaux lus (22 sur 33 avant, 6 sur 22 avec le lot 24) : non expliqué, non étudié, petits nombres.
5. La colonne `fautes_surface` du balayage ne compte pas comme le script (elle donne 1,0 par équipe pour 0,33 penalty) : non étudié.

**L'étalonnage** (graines 1 à 6 ; données : `qualite/balayage/2026-12-23/lot-24-etalonnage.csv`, `lot-24-premier-essai.csv`, `lot-24-essai-lecture-0025-vitesse-55.csv`) :

| `hors_jeu.lecture_passeur` ; `faute.part_retard` ; `faute.vitesse_imprudente` | Hors-jeu | Fautes | Jaunes | Rouges | Penaltys |
|---|---|---|---|---|---|
| 0,03 ; 0,20 ; 5,0 | 3,58 | 10,42 | 1,75 | 0,08 | 0,17 |
| 0,02 ; 0,20 ; 5,0 | 2,25 | 11,33 | 2,33 | 0,08 | 0,17 |
| **0,02 ; 0,25 ; 5,0 (retenu)** | 2,33 | 12,00 | 2,58 | 0,08 | 0,33 |
| 0,025 ; 0,25 ; 5,5 | 3,67 | 11,67 | 1,33 | 0,25 | 0,17 |

Premier essai, sans le point 3 de R226 (graines 1 à 4) : 0,62 jaune et 0,25 rouge par équipe, parce que le tacle en retard près du but était jugé « occasion nette détruite » ; d'où le point 3. Le nombre de hors-jeu d'un match varie de 0 à 10 : six graines ne séparent pas 0,025 de 0,03.

### Les tests

`tests/Match.Agents/TestsDuLot24.cs` (45 cas ; 42 au lot, trois cas de la chance de faute ajoutés le 2026-12-26). R225 : l'erreur de lecture calculée de tête ; A9 à 40 cm au-delà de la limite, à 22,7 m du passeur (éteinte : aucune passe vers lui dans les options ; allumée : il y en a ; à 80 cm, il est écarté) ; un partenaire en jeu : même empreinte ; la passe vers le partenaire hors-jeu de 40 cm est sifflée (ligne `hors_jeu`, `ballon_mort`, passe d'issue `hors_jeu`), à 50 cm sous la limite il la contrôle ; scène `s08` : la ligne remonte, l'attaquant vise la limite au lieu de rester 1 m dessous. R226 : la chance calculée de tête (0,55 de face ; 0,60 de dos, plafonné par `faute.max` ; crans d'agressivité ; ρ ; bornes) ; scène `s61` : arbitre à 0,54, faute, duel « en retard », ballon mort, la passe ne part pas ; à 0,56, rien, même partie que règle éteinte ; le tacle en retard sur un centre, un dégagement, un tir ; un tacle à l'heure : même empreinte ; deux tacles en retard au même pas ; la fréquence sur 200 graines dans l'intervalle à 95 % de 0,55 (0,481 à 0,619) ; dans sa surface (0,11 : faute à 0,109, pas à 0,111) ; le tacle, le dribble et le duel aérien dans sa surface (`s153`, `s120`, `s121`) ; le carton du tacle imprudent et son seuil ; un tacle en retard ne donne pas de rouge pour occasion nette ; la ligne `en_retard` refusée hors d'un tacle fautif ; les interrupteurs, les clés, le plan `lot-24`, les réglages refusés (sept cas).

**Les tests lancés** (2026-12-25) : `Jeu.Tests.Agents`, `Jeu.Tests.Architecture` et la classe `TestsDesDonneesDuMoteurAgents` (15 minutes 57) : 1 716 tests, 1 712 réussis, 1 ignoré, 3 rouges, les trois mêmes qu'aux lots 21 à 23, sans lien avec ce lot : « Fin de situation » (le compte de situations du dépôt), « Lot 14b, réglage » (le test attend un coefficient que le fichier ne porte plus) et « Références agents (1.4c2) » (l'empreinte des réglages enregistrée, `c8e0.57ce.4b8d`, date d'avant le lot 20 ; avec les cinq valeurs du lot 24 elle vaut maintenant `5734.af39.615f`). Les 42 cas du lot 24 : 42 sur 42. Un premier passage avait un quatrième rouge, causé par ce lot : deux anciens tests comptent les réglages dont le nom commence par `faute.` (15 attendus, 18 trouvés) ; ils écartent maintenant les trois du lot 24. `Jeu.Tests.Decision` et la suite complète n'ont pas été lancés.

**Reprise du 2026-12-26 (tests du lot 24).** Dix cas de R226 échouaient depuis le calibrage 12 : leurs calculs de tête supposaient `faute.part_retard` à 0,25, le fichier le met à 0,45. Les attentes sont recalculées avec 0,45 (0,55 de face, 0,60 de dos après le plafond ; arbitre imposé à 0,54 et 0,56 ; surface 0,55 × 0,2 = 0,11 ; fréquence 0,481 à 0,619), avec trois cas de plus (ρ de 0,8, dos à ρ de 0,5, cran 5 à ρ de 0,8) qui restent sous le plafond et montrent la somme. Dans `S153`, le test ne regarde plus que la faute du pas 1 : avec 0,45, un autre tacle en retard siffle plus tard dans la scène (A10, pas 11, graine 1). Lancés : 45 sur 45. Aucun code du moteur n'a changé, et les empreintes de 42 et 18 éteint non plus.

**Note d'usage : `--lots` veut la liste elle-même.** `--lots` attend les clés des lots séparées par des virgules, pas le nom d'un fichier. Pour rejouer avec une liste gardée dans un fichier (par exemple la configuration `candidate-plus8`), lire le fichier dans une variable : `cd jeu && L=$(tr -d '\n' < ../qualite/balayage/2026-12-23/candidate-plus8.txt); ./simu rejouer --graine 3 --a 45:15 --lots "$L" --sans-ouvrir`. Donné au chemin d'un fichier, `--lots` répond « Lot inconnu ».

### Modules touchés hors de la Physique

- Décision : `src/Match.Agents.Decision/LeHorsJeuDuComportement.cs` (nouveau, R225), une ligne dans `DecisionDesJoueurs.cs` (la marge de l'attaquant) et une dans `LePorteurDecide.cs` (le partenaire écarté pour hors-jeu), plus la lecture des deux réglages.
- État : `src/Match.Agents.Etat/InterrupteursDuLot24.cs` (nouveau) ; `LignesDesDuels.cs` (le champ `en_retard` de la ligne « duel », refusé hors d'un tacle fautif).
- `src/Match.Agents/MoteurAgents.cs` (`AvecHorsJeuDuComportement`, `AvecFautesDeContact`, donnés aux deux constructions de la Décision et de la Physique) ; `src/Match.Agents/NomsDesReglages.cs` et `donnees/reglages/agents.json` (cinq valeurs : `hors_jeu.marge_attaquant`, `hors_jeu.lecture_passeur`, `faute.part_retard`, `faute.coefficient_surface`, `faute.vitesse_imprudente` ; 298 en tout).
- `src/Commande/Balayage/Interrupteurs.cs` (les deux clés), `Plans.cs` (le plan `lot-24`).
- Tests retouchés pour le compte des réglages (293 → 298) : `tests/Donnees/TestsDesDonneesDuMoteurAgents.cs`, `tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`, `tests/Match.Agents/TestsDuMoteurAgents.cs` ; et pour le compte des `faute.*` des tâches 2.3a et 2.3b, qui écarte maintenant les trois du lot 24 : `TestsDeLaPhysiqueMinimale.cs`, `tests/Match.Agents/TestsDesDuelsAuSol.cs`.
- Dans la Physique : `LesFautesDeContact.cs` (nouveau), `DuelsAuSol.cs` (le tacle en retard dans la branche de R114, la chance au lieu pour R82 et R172, deux paramètres de plus à `CommettreLaFaute`), `JeuDeTete.cs` (la chance au lieu pour R173), `Lot15.cs` (`JugerLaFaute` : jamais « occasion nette » pour un tacle en retard, le carton du tacle imprudent), `PhysiqueDuPas.cs` (les réglages).

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. L'erreur du passeur ne va que dans un sens et sans hasard : il sert un partenaire hors-jeu de peu, il ne prive jamais d'un ballon un partenaire en jeu de peu.
2. Les cinq valeurs sont SANS SOURCE (points L24-1 à L24-5). Trois sont étalonnées sur les graines 1 à 6 pour approcher les nombres réels de hors-jeu, de fautes et de jaunes (ce que ta consigne du 25/12 permet) ; `hors_jeu.marge_attaquant` (0 m) et `faute.coefficient_surface` (0,2) sont des valeurs de départ.
3. Un dégagement reste sans hors-jeu (R62), alors que la loi du jeu n'en exempte que la touche, le coup de pied de but et le corner : non changé ici.
4. Pas d'avantage : la faute d'un tacle en retard arrête le jeu avant la frappe ; la passe ou le tir ne part pas.
5. Un tacle en retard ne vaut jamais « occasion nette détruite » ; « imprudent » se lit « le tacleur courait à 5 m/s ou plus » et vaut un jaune.
6. « Le défenseur reste debout dans sa surface » est écrit comme une chance de faute divisée par cinq, pour toutes les lois de faute : un raccourci de la Physique. Le vrai comportement est un choix du défenseur (tacler ou non), donc de `tech-moteur-ia`.
7. Dans les comptes hors journal, la faute d'un tacle en retard est rangée avec le type « tacle » ; le journal la distingue par le champ `en_retard`.

### Ce qui n'est pas fait

- Pas de spécification dans `specs/`, pas de fichier de situation ni de clé `regles_allumees` : les scènes des tests sont celles du dépôt (`s08`, `s61`, `s120`, `s121`, `s125`, `s153`), modifiées dans une copie ; les interrupteurs s'allument par le moteur. Le plan technique ne nomme ni le champ `en_retard` ni le motif de carton `tacle_en_retard`.
- La faute de contact sans tacle (le corps qui bloque une conduite, R155 : 47 par match), le tirage de maillot : non codés ; le tacle en retard suffit à atteindre le nombre réel de fautes.
- Le départ trop tôt de l'attaquant (hors-jeu d'un mètre ou plus) et le piège du hors-jeu joué exprès par la défense : non codés.
- Pas mesuré sur 200 graines, ni avec les lots 16 à 18 ou R224, ni sur le scénario `differencie`.

## Le lot 25 : le dégagement de première et les tacles mesurés (R227 et R228, 2026-12-25 : codé, éteint par défaut)

**Le comportement reproduit.** Dans sa surface, un défenseur qui reçoit un centre ou un ballon en l'air avec un attaquant sur lui ne le contrôle pas : il le frappe aussitôt hors du danger, en touche, derrière sa ligne de but ou loin devant (`recherche/tactique/05-jeu-de-tete-tacle-compensation.md`, H2 : « clear back the way the ball came, or into space » ; H1 : haut, large, loin). Et un défenseur ne se jette pas à pile ou face : il retarde, et n'engage que quand il pense gagner le ballon (même fiche, question 2, T1 ; `13-defenseur-dans-sa-surface.md`, F1). Dans le vrai football, une équipe obtient 4,7 à 5,4 corners par match, tente 15 à 18 tacles et en gagne environ 60 % (`recherche/statistiques/05-reperes-fiche-d-arret.md` et `03-duels-fautes-tacles.md`). Il n'y a pas encore de fichier dans `specs/` : les deux règles sont écrites en tête de `src/Match.Agents.Decision/LeDegagementDePremiere.cs` (R227) et `LesTaclesMesures.cs` (R228).

**Le diagnostic, avant le code** (graines 1 à 4, configuration de référence du 25/12, « candidate-plus5 » : la candidate avec R220 à R226 ; journaux lus par `specs/moteur-de-match/calculs/tacles_et_degagements.py`) :

| Question | Mesure (par équipe et par match sauf mention) | Ce que ça dit |
|---|---|---|
| Combien de tacles ? | 43,6 tentés (tacles en retard sifflés par R226 compris), 47 % gagnés ; réel : 15 à 18, 60 % | Deux fois et demie trop |
| D'où sont-ils lancés ? | Graine 1, 108 tacles à l'heure : 52 de face (52 % gagnés), 44 de côté (55 %), 12 de dos (1 gagné sur 12) | Il tacle de partout |
| Pourquoi ? | « tacle.seuil » vaut 0,5, et la chance que le défenseur estime (R83) vaut 0,5 de côté à vitesses égales : **il se jette à pile ou face** dès qu'il est à 1,5 m du porteur, une fois par seconde (R84) | **Le seuil** |
| Le dernier défenseur, sans seuil (R184) ? | 4 tacles par match (graine 2) | Non |
| Les tacles lancés au pas de la frappe (R114) ? | 36 par match (graine 2) : un tacle sur quatre tombe, par hasard, au pas où le porteur joue (il décide un pas sur cinq). Ce sont les tacles en retard de R226, pas des tacles de trop | Non |
| Les tacles en chaîne ? | 3 tacles sur 29 suivent un autre tacle de moins de 3 s (mesuré au premier essai, seuil à 0,60) | Non |
| Que fait le défenseur qui prend un centre dans sa surface ? | 57 centres sur 152 (38 %, diagnostic du lot 23) : il contrôle, temporise 0,2 s, puis conduit ou passe. Au pas du contrôle, l'attaquant le plus proche est à 3,0 m en médiane ; à 4 m ou moins 29 fois sur 47, à 2 m ou moins 14 fois (journaux du premier essai) | **Il relance comme un meneur de jeu** |
| Le tir dévié (R217) ajouté seul à la référence ? | Graines 1 à 4 : 3 corners en quatre matchs, pour 4 sans elle. Sur douze graines : 0,58 corner par équipe et par match pour 0,38 (par match : 1,17 ± 0,63 pour 0,75 ± 0,43, les intervalles se recouvrent) ; tirs 16,0 pour 15,8 ; buts 2,38 pour 2,08 ; penaltys 0,17 pour 0,25 | Elle n'apporte pas les corners |

**Les deux règles**, chacune avec son interrupteur, lues par la Décision seule.

R227, le dégagement de première. Au pas qui suit son contrôle (là où il temporiserait, R31), le joueur DÉGAGE si tout est vrai :

1. il est joueur de champ, dans le jeu (pas une remise), dans **sa** surface de réparation (lignes comprises) ;
2. le ballon qu'il vient de contrôler était, un pas plus tôt, un centre adverse (au sol ou en l'air) ou un ballon en l'air ;
3. un adversaire de champ est à `premiere.distance_adversaire` (4 m) ou moins de lui.

Une frappe de première ne tourne pas le ballon : il **repart d'où il vient** ou **continue sa route**, celle des deux directions qui s'éloigne de l'adversaire le plus proche (à égalité : d'où il vient). Jamais vers son but : si la direction retenue coupe sa ligne de but à 9,16 m de l'axe ou moins (la surface de but), il prend l'autre. Ballon tombé droit : la touche la plus proche. La Physique fixe le reste comme pour tout dégagement (R53 : 45 m, lobé, 10° d'erreur). Un centre venu de l'aile repart donc vers sa touche, ou file derrière la ligne de but de l'autre côté ; un long ballon repart loin devant. Aucun tirage.

R228, les tacles mesurés. Dans le test de R80, `tacle_mesure.seuil` (0,7) remplace `tacle.seuil` (0,5) : le défenseur désigné ne tacle que si la chance qu'il estime atteint 0,7 − A × `tacle.part_agressivite`. À attributs égaux, il tacle de face quand il arrive au moins 2 m/s plus vite que le porteur (0,65 + 0,1 × 0,5), jamais de côté ni de dos. Rien d'autre ne change : la chance (R83), couvert ou dernier (R102), le dernier qui engage sans seuil (R184), l'agressivité, l'issue du duel. Quand il ne tacle pas, il garde son option (presser, cadrer, couper). Aucun tirage.

Le lot sort aussi du code le nombre que R217 (lot 16, le tir dévié) portait en dur : `tir_devie.part_vitesse` (0,6), la part de sa vitesse que garde un tir qui effleure le contreur. La valeur ne change pas : avec R217, la graine 1 garde son empreinte (`278d.d2ac.fa59`).

**Éteint dans le jeu** (vérifié le 2026-12-25, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; la configuration de référence garde ses empreintes (graines 1 à 4 : `5adb.fdb7.2b92`, `1a97.86a0.9e03`, `08a0.dec5.ae63`, `0dbf.3aa4.8b8d`, les mêmes que dans le balayage `plus5-12` fait avant le code). Les interrupteurs sont `AvecDegagementDePremiere` et `AvecTaclesMesures` dans le moteur, les clés `r227-degagement-de-premiere` et `r228-tacles-mesures` pour `--lots`.

**Pour le regarder** : `./simu rejouer --graine 3 --lots candidate,r220-garde-serree,r221-reception-disputee-surface,r222-jeu-sur-les-ailes,r223-centres-de-l-ailier,r224-sorties-de-la-defense,r225-hors-jeu,r226-fautes,r227-degagement-de-premiere,r228-tacles-mesures --a 45:15` (une minute et demie de calcul ; `Empreinte : 3d0c.d5c6.8d12`). Ce qu'on doit voir (seconde période, les ronds attaquent à gauche) :

- à **45:17**, le rond 6 centre en l'air depuis l'aile, à 21 m de la ligne de but ; à **45:19**, le carré 2 prend le ballon à l'entrée de sa surface, le rond 11 à 2,9 m de lui, et le frappe aussitôt dans le sens de sa course : le ballon file derrière la ligne de but, tout près du poteau de corner, à 45:21 ; **corner** tiré par le rond 9 à 45:33 ;
- à **45:49**, le rond 11 arrive lancé (5 m/s) sur le carré 7, presque arrêté, et lui prend le ballon : c'est le tacle qui reste ; le reste du temps, le défenseur le plus proche du porteur reste près de lui sans se jeter (27 tacles dans ce match, pour 73 sans le lot).

Dans le journal : `"genre":"controle"` du n° 2 de B au pas 27195, puis `"genre":"degagement"`, `"issue":"sortie"` au pas 27196, `"genre":"ballon_mort"`, `"issue":"sortie_de_but"`, `"equipe_remise":"A"` au pas 27216.

**Pour le mesurer** :

- `./simu balayage --plan lot-25 --graines 1-4 --nom lot-25` (la configuration de référence, puis la même avec R227 et R228 : quatre minutes sur quatre cœurs ; si `sorties/balayage/lot-25.csv` existe déjà, seuls les matchs qui manquent sont joués), puis, depuis la racine du dépôt, `python3 specs/moteur-de-match/calculs/tacles_et_degagements.py --balayage jeu/sorties/balayage/lot-25.csv` : pour chaque configuration (« SANS LE LOT 25 », « AVEC LE LOT 25 »), les corners, les tirs, les buts, les penaltys, les tacles tentés et gagnés, les fautes, les centres du jeu et leur part reçue, les passes, par équipe et par match, graine par graine. Le fichier d'un balayage a deux colonnes de plus : `tacles`, `tacles_gagnes`.
- `python3 specs/moteur-de-match/calculs/tacles_et_degagements.py jeu/sorties/matchs/match-3.journal.jsonl` (depuis la racine du dépôt, après un `rejouer` ou un `match` ; plusieurs journaux s'additionnent) : le tableau du diagnostic ci-dessus pour ce match, et la minute de chaque dégagement de première et de chaque corner (« graine 3, 45:19 (pas 27196) : le n° 2 de B dégage de première : corner »).

**Ce que ça donne** (mesure du 2026-12-25, scénario `base`, par équipe et par match ; données : `qualite/balayage/2026-12-23/lot-25.csv`, `lot-25-graines-5-12.csv`, `lot-25-reference-12-graines.csv` (la copie du balayage `plus5-12`, fait avant le code), `lot-25-12-graines.csv` (les trois réunis), `lot-25-avec-r217.csv`, `lot-25-r217-seule.csv`) :

| | Référence, graines 1 à 4 | + lot 25, graines 1 à 4 | + lot 25 et R217, graines 1 à 4 | Référence, 12 graines | + lot 25, 12 graines | Réel |
|---|---|---|---|---|---|---|
| Corners | 0,50 | **0,88** | 1,25 | 0,38 | **1,12** | 4,7 à 5,4 |
| Tirs (cadrés ; contrés) | 16,0 (4,1 ; 3,5) | 16,5 (5,1 ; 2,5) | 17,1 (5,8 ; 1,5) | 15,8 (4,5 ; 2,9) | 15,6 (4,5 ; 2,5) | 11,5 à 14 |
| Buts | 1,88 | 2,62 | 3,25 | 2,08 | 2,33 | 1,3 |
| Penaltys | 0,50 | 0,12 | 0,25 | 0,25 | 0,29 | 0,15 |
| Tacles tentés (tacles en retard sifflés compris) | 43,6 | **13,8** | 15,8 | 41,9 | **16,5** | 15 à 18 |
| Tacles gagnés, sur tous | 47 % [42 ; 53] | 46 % [37 ; 56] | 48 % [39 ; 56] | | 44 % [39 ; 49] | environ 60 % |
| Fautes | 9,50 | 7,38 | 7,62 | 11,42 | **8,33** | 11 à 13 |
| Jaunes | 1,88 | 1,12 | 1,12 | 1,83 | 1,46 | 1,6 à 2,4 |
| Centres du jeu (part reçue) | 20,4 (20 %) | 15,5 (19 %) | 17,5 (21 %) | 19,2 (21 %) | 17,4 (20 %) | 16 (24 à 29 %) |
| Passes (part reçue) | 457 (74 %) | 433 (72 %) | 432 (74 %) | 473 (74 %) | 436 (73 %) | 429 (83 %) |
| Touches | 8,1 | 5,9 | 6,1 | 6,9 | 6,5 | |
| Hors-jeu | 2,38 | 2,50 | 2,38 | 2,96 | 2,88 | 2,3 à 3,2 |

Graine par graine (total du match, graines 1 à 4), référence → avec le lot 25 : corners 1, 1, 0, 2 → 1, 1, 3, 2 ; tirs 32, 32, 32, 32 → 31, 34, 27, 40 ; buts 6, 3, 4, 2 → 7, 3, 4, 7 ; penaltys 1, 0, 0, 3 → 0, 0, 1, 0 ; tacles 113, 85, 73, 78 → 19, 34, 27, 30 ; fautes 16, 20, 17, 23 → 8, 18, 14, 19.

Sur douze graines, par match et avec l'intervalle à 95 % de la moyenne, référence → avec le lot 25 : corners 0,75 ± 0,43 → 2,25 ± 0,55 ; tirs 31,5 ± 2,1 → 31,2 ± 2,5 ; buts 4,17 ± 1,02 → 4,67 ± 1,14 ; penaltys 0,50 ± 0,51 → 0,58 ± 0,45 ; fautes 22,8 ± 3,1 → 16,7 ± 2,9 ; tacles 83,8 ± 7,9 → 33,0 ± 3,8.

Dans le journal de la graine 3 avec le lot 25 : 27 tacles, dont 7 en retard ; sur les 20 à l'heure, 15 gagnés (75 % [53 ; 89]), 17 lancés de face. 5 centres contrôlés par un défenseur dans sa surface : 3 dégagés de première, 2 gardés (attaquant à plus de 4 m). 4 dégagements de première : 2 en touche, 1 corner, 1 repris par la défense. 3 corners : 2 après un arrêt repoussé, 1 après un dégagement de première.

**Ce que disent ces chiffres.** Les tacles tentés passent de 42 à 16,5, dans la fourchette réelle, et les passes se rapprochent du réel (473 → 436 pour 429). Les corners triplent (0,38 → 1,12), et l'écart dépasse le bruit de douze graines ; **ils restent quatre fois sous le réel**. Les tirs, les buts et les penaltys ne bougent pas plus que le bruit : douze graines ne suffisent pas pour annoncer un écart sur eux (il en faut 200). Ce qui reste faux ou à surveiller :

1. **Les fautes retombent sous le réel** (11,4 → 8,3 pour 11 à 13) et les jaunes avec elles (1,8 → 1,5). La faute la plus fréquente du lot 24 est le tacle en retard ; moins de tacles, moins de tacles en retard. `faute.part_retard` (0,25 alors ; 0,45 depuis le calibrage 12) avait été étalonnée sur 44 tacles. Un essai, sans rien retenir (lot 25 allumé, graines 1 à 4 ; données : `qualite/balayage/2026-12-23/lot-25-part-retard.csv`) : à 0,25, 7,4 fautes, 1,1 jaune, 0 rouge, 0,12 penalty ; à 0,40, 10,6 fautes, 2,1 jaunes, 0,38 rouge, 0,25 penalty ; à 0,55, 11,1 fautes, 3,0 jaunes, 0,25 rouge, 0,88 penalty. Vers 0,40 les fautes et les jaunes reviennent dans la fourchette, mais les rouges montent (3 en quatre matchs) : à régler par `design-equilibrage`, sur plus de graines.
2. **La part de tacles gagnés ne monte pas** (44 % pour 60 %) quand on compte les tacles en retard, qui sont toujours des fautes : ils pèsent maintenant un tacle sur quatre. Les tacles à l'heure, eux, sont gagnés 3 fois sur 4 (graine 3). La fiche 03 ne dit pas si le « tacle tenté » d'Opta compte la faute et le défenseur éliminé : définition à demander à la Recherche avant de régler.
3. **Les corners** : un dégagement de première sur sept seulement sort derrière la ligne de but (5 sur 35 au premier essai, avec le seuil de tacle à 0,6), un sur deux sort en touche. Avec R217 en plus : 1,25 corner sur les graines 1 à 4 (10 en quatre matchs, pour 7 sans elle), avec 26 buts dont un match à 12 : non concluant sur quatre graines. Les centres partent toujours de 26 m de la ligne de but (le débordement de l'ailier, défaut 2 du lot 22) : un centre tiré de la ligne de fond, contré par le latéral, est la source de corners qui manque.
4. **Les buts restent au-dessus du réel** (2,3 pour 1,3), avec ou sans le lot.

**L'étalonnage du seuil** (R228 seule au-dessus de la référence, graines 1 à 4 ; données : `qualite/balayage/2026-12-23/lot-25-seuil.csv` ; le premier essai du lot entier, seuil à 0,60 : `lot-25-premier-essai-seuil-060.csv`, 1,12 corner, 35,6 tacles, 2,75 buts) :

| `tacle_mesure.seuil` | Tacles tentés | Fautes | Tirs | Buts | Penaltys | Passes |
|---|---|---|---|---|---|---|
| 0,50 (éteinte) | 43,6 | 9,50 | 16,0 | 1,88 | 0,50 | 457 |
| 0,60 | 34,5 | 11,38 | 12,1 | 2,12 | 0,25 | 455 |
| 0,65 | 29,9 | 10,62 | 14,5 | 2,62 | 0,12 | 465 |
| **0,70 (retenu)** | 16,1 | 8,12 | 14,4 | 2,12 | 0,12 | 426 |

À 0,60, les tacles à l'heure sont gagnés 60 fois sur 100 (140 sur 234, [53 ; 66]) mais restent deux fois trop nombreux (29 par équipe, plus 6 en retard). Le nombre tombe d'un coup entre 0,65 et 0,70 : à attributs égaux, 0,65 est la chance d'un tacle de face à vitesses égales ; au-dessus, il faut arriver plus vite que le porteur.

### Les tests

`tests/Match.Agents/TestsDuLot25.cs` (24 cas). R227 : le ballon à dégager (centre adverse, ballon en l'air ; pas une passe au sol) ; la direction calculée de tête (8 cas : d'où il vient, sa route prolongée, l'égalité, la surface de but évitée dans les deux sens, le ballon tombé droit) ; la scène, montée sur `s58` (B7 centre à ras de terre vers (9 ; 0), A4 va au-devant du ballon et le contrôle vers (9,6 ; 5,2) dans sa surface) : B9 à moins de 4 m de l'autre côté, éteinte A4 garde le ballon, allumée même contrôle puis dégagement au pas suivant vers (3 ; 27) / √738, à 45 m ; B9 du côté d'où vient le ballon : il le prolonge, touche de l'autre côté pour B ; B9 à 11 m, ou tout 10 m plus haut (hors de sa surface) : même empreinte qu'éteinte ; le réglage (7 m : B9 à 5,7 m suffit ; 2 m : B9 à 2,7 m ne suffit plus). R228 : `s31` (éteinte, B4 tacle ; allumée, il ne tacle ni à ce pas ni avant) ; l'agressivité garde sa part (`s32`, crans 1 et 5, et le seuil à 0,60) ; le réglage (0,5 : la partie éteinte ; 1 : aucun tacle). Les interrupteurs, les clés, le plan `lot-25`, les trois réglages dans le fichier et refusés hors de leur plage (cinq cas).

**Les tests lancés** (2026-12-25) : le lot 25 (24 cas), l'architecture, les données et les tests du compte des réglages (`TestsDeLaPhysiqueMinimale`, `TestsDesDonneesDuMoteurAgents`) : **250 réussis, 0 échec** (`dotnet test --filter` sur ces noms) ; `TestsDuMoteurAgents` : 22 réussis, 0 échec. Pas de suite complète (consigne). Lancés aussi, sans que la série finisse (les tests à 200 graines des lots 12, 13, 15 sont longs) : les lots 12, 13, 24 et 25 ; **10 échecs, tous des tests de R226 (lot 24)** : leurs calculs de tête supposent `faute.part_retard` à 0,25, que le calibrage 12 (commit 2eadd7b, avant ce lot) a mis à 0,45 ; ils échoueraient sans le lot 26. Le test `FinDeSituation_AucuneSituationOubliee` échoue aussi avant le lot (voir « Ce qui n'est pas fait »). **Repris le 2026-12-26 : les dix cas de R226 sont réécrits pour 0,45 (voir « Reprise du 2026-12-26 » dans le lot 24) et « Fin de situation » compte 539 situations.** Build : 0 erreur ; 4 avertissements xUnit déjà là dans les tests (`TestsDuLot15.cs`, `TestsDeLAnticipation.cs`, `TestsDeLUsure.cs`, `TestsDuPressingSurLaPasse.cs`), aucun dans le code du lot

### Modules touchés hors de la Décision

- État : `src/Match.Agents.Etat/InterrupteursDuLot25.cs` (nouveau).
- `src/Match.Agents/MoteurAgents.cs` (`AvecDegagementDePremiere`, `AvecTaclesMesures`, donnés aux deux constructions de la Décision) ; `src/Match.Agents/NomsDesReglages.cs` et `donnees/reglages/agents.json` (trois valeurs : `premiere.distance_adversaire`, `tacle_mesure.seuil`, `tir_devie.part_vitesse` ; 301 en tout ; l'empreinte des réglages vaut maintenant `c669.47f5.9eb5`).
- Physique, à la demande de la consigne : `TirEtGardien.cs` (le `0.6` de R217 devient `tir_devie.part_vitesse`, lu au fichier), une ligne dans `PhysiqueDuPas.cs` (la demande du réglage). Aucun comportement ne change.
- Données : une ligne dans `src/Donnees/LectureDesSituations.cs` : un CENTRER imposé par une situation peut dire sa `trajectoire` (`sol` ou `lobee`), comme le geste du moteur depuis le lot 22 ; sans elle, rien ne change. Nécessaire à la scène de R227.
- `src/Commande/Balayage/Interrupteurs.cs` (les deux clés), `Plans.cs` (le plan `lot-25`), `Partie.cs` et `Commandes/CommandeBalayage.cs` (les colonnes `tacles` et `tacles_gagnes`).
- Tests retouchés pour le compte des réglages (298 → 301) : `tests/Donnees/TestsDesDonneesDuMoteurAgents.cs`, `tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`, `tests/Match.Agents/TestsDuMoteurAgents.cs`.
- Dans la Décision : `LeDegagementDePremiere.cs` et `LesTaclesMesures.cs` (nouveaux), deux lignes dans `DecisionDesJoueurs.cs` (les réglages, le ballon retenu un pas), une dans `LePorteurDecide.cs` (le dégagement avant la temporisation), deux dans `TaclerEtDribbler.cs` (la base du seuil).

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. « De première » est joué comme un contrôle suivi d'une frappe au pas d'après (un dixième de seconde) : la Décision ne frappe qu'un ballon tenu. Le journal écrit une ligne `controle` puis une ligne `degagement` ; le contrôle peut encore être raté (R59). Une vraie volée, sans contrôle, serait un geste nouveau de la Physique.
2. La direction : d'où vient le ballon, ou sa route prolongée, du côté libre. Le défenseur ne choisit pas entre la touche, le corner et le long ballon : c'est la course du ballon qui en décide. La fiche 05 ne donne aucune mesure de la destination des dégagements.
3. « Pressé » se lit « un adversaire de champ à 4 m ou moins » (`premiere.distance_adversaire`, SANS SOURCE, point L25-1, égale à `pression.rayon`, non étalonnée) ; « ballon en l'air » se lit « hauteur plus grande que zéro un pas avant le contrôle ». Tout joueur de champ dans sa surface est concerné, pas seulement les quatre défenseurs.
4. `tacle_mesure.seuil` (0,7) est SANS SOURCE (point L25-2), étalonnée sur le nombre de tacles tentés des graines 1 à 4 (ce que ta consigne du 25/12 permet). Elle revient à dire : à niveau égal, on ne tacle que de face et en arrivant plus vite que le porteur. Le déclencheur que la Recherche décrit, le ballon qui s'éloigne du pied, n'existe pas dans le moteur (le ballon tenu colle au porteur).
5. Le dernier défenseur tacle toujours sans condition de seuil (R184) : 7 tacles sur 27 dans le match de la graine 3.
6. Les fautes sous le réel (point 1 ci-dessus) : régler `faute.part_retard` revient à `design-equilibrage`.

### Ce qui n'est pas fait

- Pas de spécification dans `specs/`, pas de fichier de situation ni de clé `regles_allumees` : les scènes des tests sont celles du dépôt (`s58`, `s31`, `s32`), modifiées dans une copie ; les interrupteurs s'allument par le moteur. Le plan technique ne nomme pas les deux règles.
- Les notes du porteur n'écrivent rien pour un dégagement de première (comme pour la temporisation qu'il remplace) ; aucun compteur hors journal : le script les compte dans le journal.
- Le tir contré qui repart (R55) : seul le nombre de R217 est sorti en réglage ; R217 reste hors de la configuration de référence.
- La volée de dégagement sans contrôle, le centre contré par le latéral près de la ligne de fond, le débordement de l'ailier : non codés.
- Pas mesuré sur 200 graines, ni avec les lots 16 à 18, ni sur le scénario `differencie`. R227 et R228 n'ont pas été mesurées chacune seule sur douze graines (R228 seule : le tableau de l'étalonnage, quatre graines).

## Le lot 26 : le gardien de près et les tirs de loin (R229 et R230, 2026-12-25 : codé, éteint par défaut)

**Le comportement reproduit.** (1) Un gardien qui sort sur un attaquant ne se laisse pas passer le ballon à ras de terre entre les jambes : son corps est un mur, des pieds à la tête. (2) Un quart des tirs du vrai football partent de 25 m ou plus, surtout de milieux de terrain libres, et se perdent presque tous (2,1 % de buts) : on les tente parce qu'on le peut (`recherche/statistiques/09c-wyscout-tirs-par-distance.md` ; `recherche/tactique/06-dribbler-tirer-de-loin.md`, S1, S2, S4). Il n'y a pas encore de fichier dans `specs/` : les deux règles sont écrites en tête de `src/Match.Agents.Etat/ModeleDuTir.cs` (R229, sur `BlocheLeBallon`) et de `src/Match.Agents.Decision/LesTirsDeLoin.cs` (R230).

**Le diagnostic, avant le code** (20 journaux, graines 1 à 20, configuration de référence « candidate-plus6 » ; lus par `specs/moteur-de-match/calculs/gardien_de_pres.py` ; détail dans `qualite/balayage/2026-12-23/lot-26-diagnostic-gardien.txt`) :

| Question | Mesure | Ce que ça dit |
|---|---|---|
| Le gardien est-il faible de près à cause des têtes ou des rebonds ? | Tirs cadrés à moins de 11 m : 58, dont 6 de la tête (4 buts) et 52 du pied (39 buts) | Non |
| Après une passe, un centre ? | Avant le tir : une conduite 33 fois (26 buts), une passe 15 (10 buts), un centre 9 (7 buts) | Non : le tireur vient de dribbler |
| Un gardien sorti ? | Gardien à moins de 2 m du tireur : 19 cadrés, **18 buts**. De 2 à 4 m : 11 cadrés, 7 buts | **Oui, c'est là** |
| La vitesse du tir ? | À 13,8 m/s (la plus lente des trois candidates de R134) : 36 cadrés, **34 buts**. À 18,4 m/s : 14 cadrés, 3 buts | Le tireur choisit le tir lent, le plus précis, quand il estime que le gardien ne peut pas l'atteindre |
| Où passe le ballon dans le plan du gardien ? | À 0,5 m ou moins de son axe : 18 cadrés, **6 arrêtés** ; 0,5 à 0,9 m : 8 et 5 ; 0,9 à 1,5 m : 8 et 4 ; 1,5 à 2,2 m : 13 et 0 ; plus de 2,2 m : 11 et 0 | **Un ballon qui passe à 0,5 m de son axe est un but 12 fois sur 18** : défaut |

**La cause du défaut.** R135 (3) arrête un ballon si l'écart √(écart en largeur² + écart en hauteur²) entre lui et le centre du gardien tient dans ce qu'il couvre, et ce centre est à 1 m de haut. Un ballon à ras de terre, droit sur lui, est donc à 1,0 m de son centre : plus que ses bras (0,5 × 1,90 = 0,95 m), et il n'a pas le temps de plonger (le tireur est à 1 ou 2 m). Le ballon passe entre ses jambes. Les 12 buts à moins de 0,5 m de son axe sont de ce genre. Les 24 autres buts passent à plus de 1,5 m, plus loin que ce qu'il couvre en moins de 0,3 s (1,8 m) : le modèle est juste.

**La règle R229, le gardien de près bloque.** Un ballon qui traverse le plan du gardien à `gardien.part_bloc` (0,25) × sa taille (0,475 m pour 1,90 m) ou moins de son axe, entre le sol et sa taille, est arrêté, quel que soit le temps dont il dispose. Elle s'ajoute à R135 (ce que R135 arrête, elle l'arrête encore) et vaut pour l'arrêt réel (Physique) comme pour la chance qu'estime le tireur (Décision) : il sait que le corps bloque et vise ailleurs. Aucun tirage. Sans effet sans R135.

**La règle R230, les tirs de loin du porteur libre.** À une décision, le porteur retient le tir, quelle que soit la note des autres options, si : il est joueur de champ, dans le jeu (pas une remise) ; le tir est évalué (à `tir.distance_max`, 35 m, ou moins du but) ; il est à `tir_loin.distance_min` (25 m) ou plus du centre du but ; sa pression (R35) vaut 0 ; et un tirage U du flux « decision » est plus petit que p = `tir_loin.probabilite` (0,12) × (0,5 + attribut tir) × (1 + `tir_loin.part_reglage` (0,25) × (s du curseur « tir » du rôle + s de la consigne `dernier_tiers.tirs_de_loin`)), borné de 0 à 1. Le tirage n'est fait que si les quatre conditions sont vraies. Le geste porte `repli` = `oui`. Les deux réglages de l'éditeur tactique ont leur mécanisme : un rôle et une consigne qui demandent de tirer au cran extrême ajoutent ou retirent la moitié de la chance. Pourquoi R113 et la note ne le faisaient pas : la chance de but qu'un porteur estime à 25 m et plus vaut 0,000 à 0,046 (graine 3 : 106 décisions de porteurs libres entre 25 et 35 m, aucun tir) ; la dispersion de match (`tir.coefficient_dispersion_match`, 8) et un gardien qui couvre ses poteaux la rendent nulle, donc la condition (d) de R113 (« il y croit ») n'est jamais vraie.

**Éteint dans le jeu** (vérifié le 2026-12-25, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; la configuration de référence garde ses empreintes (graines 1, 2 et 3 : `1e60.843b.a4c3`, `86b0.0744.2c6a`, `15c6.e52a.ab3f`, les mêmes avant et après le code). Les interrupteurs sont `AvecGardienQuiBloque` et `AvecTirsDeLoin` dans le moteur, les clés `r229-gardien-de-pres` et `r230-tirs-de-loin` pour `--lots` ; chacun n'allume que sa règle.

**Pour le regarder** : `./simu rejouer --graine 3 --lots fermeture-des-lignes,sortir-ou-tenir,pressing-sur-la-passe,tir-et-gardien,valeur-du-jeu,defense-collective,corrections-du-diagnostic,valeur-de-la-possession,contacts-et-duels,jeu-ouvert,lot-12,lot-13,lot-14,lot-14b,lot-15,r220-garde-serree,r221-reception-disputee-surface,r222-jeu-sur-les-ailes,r223-centres-de-l-ailier,r224-sorties-de-la-defense,r225-hors-jeu,r226-fautes,r227-degagement-de-premiere,r228-tacles-mesures,r229-gardien-de-pres,r230-tirs-de-loin --a 53:15` (une minute et demie de calcul ; `Empreinte : 5113.e900.570a`). Ce qu'on doit voir :

- à **53:19**, le rond 10 tire à 3,4 m, le gardien est à 1,1 m devant lui, le ballon passe à 0,16 m de son axe, à ras de terre : arrêté (journal : `"genre":"tir"` au pas 31996, `"genre":"arret"`, `"issue":"capte"`) ;
- à **18:40** (`--a 18:30`), le rond 11 tire de 33 m, libre, non cadré ; à **24:20**, le carré 9 de 27 m, libre ; dans le journal, `"repli":"oui"` (le match a 6 tirs de 25 m ou plus, dont 4 avec ce champ ; la configuration de référence n'en a aucun : `./simu rejouer --graine 3 --lots` de la liste sans les deux dernières clés, `Empreinte : 15c6.e52a.ab3f`).

Pour lire un journal : `python3 specs/moteur-de-match/calculs/gardien_de_pres.py jeu/sorties/matchs/match-3.journal.jsonl` (les cadrés à moins de 11 m avec l'écart à l'axe du gardien, et les tirs de 25 m et plus avec leur minute).

**Pour le mesurer** : `./simu balayage --plan lot-26 --graines 1-8 --nom lot-26` (quatre configurations : la référence, avec R229 seule, avec R230 seule, avec les deux ; 32 matchs, 13 minutes sur quatre cœurs), puis, depuis la racine du dépôt, `python3 specs/moteur-de-match/calculs/tirs_par_distance.py jeu/sorties/balayage/lot-26.csv` : pour chaque configuration, la part des tirs, les buts par tir et les arrêts sur cadrés par bande de distance (intervalle de Wilson à 95 %), à côté du réel, puis les tirs, cadrés, buts, penaltys et passes par équipe et par match.

**Ce que ça donne** (mesure du 2026-12-25, scénario `base`, graines 1 à 8, `tir_loin.probabilite` à 0,12 ; données : `qualite/balayage/2026-12-23/lot-26.csv` (les quatre configurations), `lot-26-premier-essai-p008.csv` (la chance de tenter à 0,08 : 18,6 % des tirs à 25 m et plus), `lot-26-bloc-050.csv` (le bloc à 0,5)).

Part des tirs, buts par tir, arrêts sur cadrés (le réel : Wyscout, 41 880 tirs) :

| Bande | Réel (part ; buts par tir ; arrêts) | Référence | + R229 seule | + R230 seule | + R229 et R230 |
|---|---|---|---|---|---|
| moins de 11 m | 19 % ; 26,8 % ; 46 % | 13 % ; 33 % ; 29 % (4/14) | 22 % ; 47 % ; 16 % (5/31) | 16 % ; 46 % ; 21 % (6/28) | 16 % ; 34 % ; 32 % (7/22) |
| 11 à 18 m | 35 % ; 11,3 % ; 71 % | 55 % ; 14,5 % ; 55 % | 46 % ; 10,2 % ; 61 % | 39 % ; 11,3 % ; 43 % | 39 % ; 14,8 % ; 52 % |
| 18 à 25 m | 22 % ; 4,7 % ; 84 % | 24 % ; 3,3 % ; 75 % (6/8) | 25 % ; 1,6 % ; 75 % (3/4) | 19 % ; 1,8 % ; 83 % (5/6) | 20 % ; 0 % ; 100 % (12/12) |
| 25 m et plus | 25 % ; 2,1 % ; 92 % | **7 %** [5 ; 11] ; 0 % | 7 % ; 5,9 % | **25 %** [20 ; 30] ; 0 % (0/73) | **25 %** [21 ; 31] ; 0 % (0/71) |

Par équipe et par match : tirs 15,6 / 16,0 / 18,3 / 17,5 (réel 11,5 à 14) ; cadrés 4,19 / 4,31 / 4,00 / 4,38 ; buts 2,06 / 2,56 / 2,31 / 1,94 (réel 1,3) ; penaltys 0,44 / 0,31 / 0,38 / 0,38 (réel 0,15) ; passes 430 / 429 / 419 / 430 (réel 429).

**Ce que disent ces chiffres.**

1. **R230 fait ce qu'on lui demande** : la part des tirs de 25 m et plus passe de 7 % à 25 % (le réel : 25 %), celle des tirs de 11 à 18 m de 55 % à 39 % (le réel : 35 %). C'est la chance de tenter (`tir_loin.probabilite`) qu'on a étalonnée sur cette part ; le comportement vient de la fiche 06.
2. **Les tirs de loin sont trop mal cadrés** : 3 cadrés sur 71 (4 %) ; réel 25 %. C'est la dispersion de match (coefficient 8, étalonné au lot 14b sur tous les tirs) : à 30 m elle envoie presque tout hors du cadre. Zéro but sur 71 (réel 2,1 % : 1,5 attendu) : pas de signal. À signaler à `design-equilibrage`.
3. **R229 ne rend pas le gardien assez fort de près** : à moins de 11 m, les arrêts sur cadrés passent de 29 % à 32 % avec les deux règles et à 16 % avec R229 seule : les intervalles à 95 % se recouvrent tous (moins de 30 cadrés par configuration), et le réel (46 %) n'est pas atteint. Le bloc à 0,5 (les bras tendus) donne le même résultat (`lot-26-bloc-050.csv` : 32 %). Pourquoi : le tireur sait maintenant que le corps bloque et vise ailleurs ; les buts qui restent passent à plus de 0,9 m de l'axe du gardien, dans le temps où il ne peut pas plonger. Le défaut du corps est corrigé (les 12 buts à moins de 0,5 m de l'axe ne peuvent plus arriver), mais il n'expliquait qu'une partie de l'écart.
4. **Ce qui manque encore à moins de 11 m** : le vrai gardien lit le tireur (son corps, son pied d'appui) et part avant la frappe, côté probable ; R162 le fait (76 % de bon côté, départ 0,22 s plus tôt, mesuré sur des penaltys) mais le lot 12 l'a réservée au penalty. Le gardien du moteur ne part qu'après sa réaction : un ballon à 1,5 à 3 m de son axe, en moins de 0,3 s, est toujours un but. C'est la piste du prochain lot (À VALIDER PAR RAPHAËL : étendre R162 au jeu ?).
5. **À signaler** : les tirs par équipe et par match montent de 15,6 à 17,5 avec les deux règles (réel 11,5 à 14) ; les buts à 11-18 m restent 14,8 % pour 11,3 % ; à 18-25 m le gardien arrête 12 sur 12 (réel 84 %) : trop fort.

### Les tests

`tests/Match.Agents/TestsDuLot26.cs` (24 cas). R229 : la scène, montée sur `banc-tir-essai` (R135 allumée par la situation : A10 en (96 ; 0) tire à ras de terre, B1 à 1,5 m devant lui) : le ballon passe à 0,2 m de l'axe, éteinte but, allumée arrêt ; à 0,6 m, but des deux côtés (même empreinte) ; à 0,45 m, arrêt ; le réglage (0 : la partie éteinte ; 0,5 : le ballon à 0,6 m est arrêté). R230 : la chance de tenter calculée de tête (8 cas : la base, l'attribut tir à 0 et 100, les deux réglages de l'éditeur, la borne à 1, la part à 0) ; la scène montée sur `s18-tirs-de-loin-1` (A7 libre à 30 m) : éteinte il ne tire pas, allumée avec la chance à 1 il tire à sa première décision (`repli` = `oui`) ; la chance à 0, ou A7 à 20 m : même empreinte qu'éteinte ; B9 à 2 m de lui (pression) : même empreinte ; la consigne et le curseur (chance 0,75, 0,5, 0,25 aux crans 5, 3, 1, et sur la graine 1 : A7 tire au cran 5 de la consigne, pas au cran 1). Les interrupteurs, les clés, le plan `lot-26`, les quatre réglages dans le fichier et refusés hors de leur plage (sept cas). Pas de test sur la hauteur du bloc : d'aussi près, un tir passe à moins de 0,4 m de haut quelle que soit la hauteur visée.

**Les tests lancés** (2026-12-26, à la reprise de la relecture de la Qualité) : le lot 26 : **24 sur 24** (`dotnet test tests/Tests.csproj --filter "FullyQualifiedName~TestsDuLot26"`). Avec les lots 12, 13, 14b, 24, 25 et 27, « Fin de situation » (539 situations), « Références agents » et l'architecture, en une seule passe (29 minutes) : **880 réussis, 0 échec**. Les cas du lot 26 : R229 trois cas (le corps qui bloque à 0,2 m de l'axe ; la largeur du bloc, 0,6 m but et 0,45 m arrêt ; le réglage `gardien.part_bloc` à 0 et à 0,5) ; R230 huit cas de la chance de tenter calculée de tête (la base, `tir` à 0 et à 100, les deux réglages de l'éditeur, la borne à 1, la part à 0) et quatre scènes (le porteur libre à 30 m tire ; la chance à 0 ou A7 à 20 m : même empreinte ; le porteur sous pression ne tire pas ; la consigne `tirs_de_loin` et le curseur du rôle) ; puis les interrupteurs et les clés (un cas), les valeurs de départ du fichier (un cas) et les réglages refusés hors de leur plage (sept cas).

### Modules touchés hors de la Décision

- État : `src/Match.Agents.Etat/InterrupteursDuLot26.cs` (nouveau) ; `ModeleDuTir.cs` (le bloc : `AvecBlocDuGardien`, `PartDuBloc`, `BlocheLeBallon` dans `Arrete` et `PartDArret`, deux champs de `GardienAuTir`). Le modèle du tir est lu par la Décision et la Physique : un seul exemplaire de l'arrêt.
- `src/Match.Agents/MoteurAgents.cs` (`AvecGardienQuiBloque`, `AvecTirsDeLoin`, donnés aux quatre constructions) ; `NomsDesReglages.cs` et `donnees/reglages/agents.json` (quatre valeurs : `gardien.part_bloc`, `tir_loin.distance_min`, `tir_loin.probabilite`, `tir_loin.part_reglage` ; 305 en tout).
- Physique, à la demande de la consigne : `TirEtGardien.cs` (la propriété `Lot26`, qui règle le modèle du tir). Aucun comportement ne change éteint.
- `src/Commande/Balayage/Interrupteurs.cs` (les deux clés), `Plans.cs` (le plan `lot-26`).
- Tests retouchés pour le compte des réglages (301 → 305) : `tests/Donnees/TestsDesDonneesDuMoteurAgents.cs`, `tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`, `tests/Match.Agents/TestsDuMoteurAgents.cs`.
- Dans la Décision : `LesTirsDeLoin.cs` (nouveau), deux lignes dans `DecisionDesJoueurs.cs`, trois dans `NotesDuPorteur.cs` (R230 passe devant le choix de R49, comme R113).

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. Le corps d'un gardien bloque sur `gardien.part_bloc` × sa taille, SANS SOURCE (point L26-1) : 0,25 donne 0,475 m de part et d'autre de son axe (épaules et jambes) ; le choix de la hauteur (du sol à sa taille) est le même.
2. Un porteur libre tente un tir de loin avec une chance (`tir_loin.probabilite`, point L26-3) étalonnée sur la part de la fiche 09c, pas sur une mesure de la décision ; il n'y a pas de poste dans le moteur : les « milieux de terrain » de la fiche sont approchés par l'attribut tir, le curseur « tir » du rôle et la consigne `tirs_de_loin`. La distance de 25 m est la bande de la fiche (point L26-2).
3. « Libre » = aucun adversaire de champ à `pression.rayon` (4 m) ; la règle ne regarde ni la ligne de passe vers l'avant ni la fermeture de la conduite.
4. Étendre R162 (le gardien lit le tireur et part avant la frappe) au jeu, pour les ballons proches du gardien : voir point 4 de « Ce que disent ces chiffres ».

### Ce qui n'est pas fait

- Pas de spécification dans `specs/` ni de situation à clé `regles_allumees` : les scènes des tests sont celles du dépôt (`banc-tir-essai`, `s18-tirs-de-loin-1`), modifiées dans une copie.
- R229 ne ramène pas les arrêts à moins de 11 m au réel (point 3 ci-dessus) ; R162 au jeu n'est pas codée.
- Pas mesuré sur 20 graines ni sur 200 : huit graines, moins de 30 cadrés à moins de 11 m par configuration.
- Le test `FinDeSituation_AucuneSituationOubliee` (`tests/Match.Agents/TestsDuBallonJoue.cs`) échoue avant et après le lot : `banc-tir-essai.json` (commit 777efd3) n'est pas dans sa liste de 538 situations.

## Le lot 27 : le gardien lit le tireur, la dispersion par distance (R231 et R232, 2026-12-26 : codé, éteint par défaut ; pas de R233)

**Le comportement reproduit.** (1) Un gardien ne reste pas planté devant un tireur proche : il lit son geste (hanche, pied d'appui) et part avant la frappe ; sur penalty il part 0,22 s avant le contact en moyenne (Frontiers 2018, `recherche/tactique/10-tir-et-gardien.md` §2) ; au jeu, de près, le tireur est devant lui, l'usage est le même (point L27-1, sans source au jeu). Le moteur ne le faisait que pour le penalty (R162, rallumée pour cette seule sorte par R202 ; en jeu R186 la met en réserve). (2) Dans le vrai football, la part de tirs cadrés baisse deux fois moins vite que l'angle du but ne se ferme : 49 % à moins de 11 m, 39, 30, puis 25 % à 25 m et plus (`recherche/statistiques/09c-wyscout-tirs-par-distance.md`) ; un tir de loin est pris libre, sans hâte. Il n'y a pas encore de fichier dans `specs/` : les deux règles sont écrites en tête de `src/Match.Agents.Etat/ModeleDuTir.cs` (interrupteurs `AvecLectureDuTireur`, `AvecDispersionParDistance`) et de `src/Match.Agents.Decision/LeLot27.cs`.

**Le diagnostic, avant le code** (graines 1 à 8, configuration de référence du 25/12 « candidate-plus7 » : `qualite/balayage/2026-12-23/candidate-plus7.txt`) :

| Question | Mesure | Ce que ça dit |
|---|---|---|
| Où se perdent les tirs de 25 m et plus ? | 3 cadrés sur 71 (4 %) ; sur 68 tirs du jeu lus dans les journaux : 12 % passent entre les poteaux, 59 % sous la barre ; l'écart-type en largeur vaut 8 × 2,0° × (23 / 18)^0,505 × 1,225 (cou-de-pied) = 22°, fois E, quelle que soit la distance | **La dispersion de match (coefficient 8) est étalonnée sur tous les tirs, au même niveau à 8 m et à 30 m** |
| Que donne le coefficient en bande ? | Cadrés par tir joués : 50 % (moins de 11 m), 31 % (11 à 18 m), 21 % (18 à 25 m), 4 % (25 m et plus) ; réel 49, 39, 30, 25 | Le près est juste, la pente est trop forte |
| Le gardien à moins de 11 m ? | 7 arrêts sur 22 cadrés (32 %, réel 46 %) ; sur 16 matchs : 20 sur 58 (34 %) | Il couvre ses bras seulement : le ballon passe en moins de 0,1 s, avant sa réaction (0,055 à 0,144 s) |
| D'où viennent les sorties derrière la ligne de but ? | 8 matchs, 176 sorties, 16 corners : 9 après un arrêt repoussé, 5 après un dégagement, 2 après un centre contré ; 156 sorties sont des tirs non cadrés (six mètres) | Le seul geste qui rapporte des corners est l'arrêt repoussé |
| Où va un tir contré (R55) ? | Posé à l'arrêt à 3 m du contreur : 40 tirs contrés en 8 matchs, 0 corner. Avec R217 (le tir dévié) : 55 contrés, 1 corner, 44 restent en jeu | Il ne sort presque jamais |

**Les deux règles**, chacune avec son interrupteur, lues par le modèle du tir seul (un seul exemplaire pour la Décision et la Physique).

R231, le gardien lit le tireur. Un tir du jeu (ni penalty, ni coup franc, ni tête) parti à `gardien_lit.distance_max` (11 m) ou moins du centre du but, dont le ballon passe hors des bras du gardien (« avec angle » : |écart en largeur| > bras, comme R162, 1), est arrêté comme R162 l'arrête : un tirage de la Physique (flux « physique », au pas de la frappe, après z1 et z2) dit si le gardien a lu le bon côté (chance q de R162, de 0,66 à 0,76 selon son anticipation) ; bon : il couvre avec `gardien.depart_anticipe` (0,22 s) d'avance ; mauvais : il perd ce temps en plus de sa réaction. Le tireur compte la lecture dans la chance qu'il estime (R133, comme R162, 5), pour les tirs du jeu seulement. La ligne « tir » porte `"lecture":"bon"` ou `"mauvais"` quand l'arrêt l'a employée. Sans effet sans R135. Un gardien qui court (R196) n'est pas rejugé : la lecture passe devant.

R232, la dispersion par distance. Pour un tir du jeu, le coefficient du lot 14b est multiplié par un facteur qui vaut 1 jusqu'à `tir_distance.proche` (11 m), `tir_distance.facteur_lointain` (0,3) à `tir_distance.lointaine` (25 m) et au-delà, et décroît en ligne droite entre les deux. Les deux distances sont les bornes des bandes de la fiche 09c ; seul le facteur est étalonné (sur la part de cadrés à 25 m et plus, pas sur les buts). Les têtes, les coups francs et les penaltys gardent le coefficient seul. Sans effet sans R131 et le lot 14b. Le choix du facteur : `specs/moteur-de-match/calculs/dispersion_par_distance.py` rejoue le modèle de dispersion sur les tirs des journaux de la référence (E = 1,8, la valeur qui redonne les parts jouées à facteur 1) : facteur 0,40 → 16,5 % de cadrés à 25 m et plus ; 0,30 → 23,4 % ; 0,25 → 28,6 % ; puis quatre facteurs joués sur huit graines, la pente allant jusqu'à 30 m (`qualite/balayage/2026-12-23/lot-27-calibrage-r232.csv` : 0,65, 0,5, 0,4 et 0,3 donnent 18, 18, 22 et 25 % de cadrés à 25 m et plus ; la fin de pente est ensuite ramenée à 25 m, la borne de la fiche) ; le coefficient global (8) n'a pas bougé.

**Pas de R233 (les corners)** (le numéro R233 a été repris le 2026-12-26 par le lot 28, la pression de construction ; la piste « l'ailier jusqu'à la ligne » est R234, lot 28). Le diagnostic ne trouve pas de règle à coder sans inventer : (a) la répartition réelle des corners par origine (tir contré, dévié, arrêté, dégagement) n'est trouvée nulle part (`recherche/statistiques/05-reperes-fiche-d-arret.md`, « non trouvé ») ; (b) R217, mesurée avec la référence sur huit graines, donne 1,19 corner par équipe et par match pour 1,00 (graine par graine : bruit) et 1,38 but pour 1,94 ; (c) R231 et R232 portent déjà les corners de 1,00 à 1,75 (graines 1 à 8 ; 1,44 à 1,88 sur seize) parce que des arrêts de plus sont des arrêts repoussés de plus (environ deux ballons repoussés sur trois finissent en corner : 12 sur 18 avec R217, 9 sur 12 dans la référence) ; (d) ce qui manque est en amont : les attaquants n'arrivent presque jamais sur la ligne de fond (les centres partent de 26 m de la ligne de but, défaut 2 du lot 22), donc aucun tir contré par le latéral ni aucun centre dévié près du poteau. Pistes, **À VALIDER PAR RAPHAËL** : mettre R217 dans la référence (un tir contré qui s'arrête net en face du contreur n'a pas de modèle dans le vrai football) ; reprendre le débordement de l'ailier jusqu'à la ligne de fond (lot 22). Le script `specs/moteur-de-match/calculs/origine_des_corners.py` donne l'origine de chaque sortie derrière la ligne de but pour des journaux.

**Éteint dans le jeu** (vérifié le 2026-12-26, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; la configuration de référence garde ses empreintes (graines 1 et 3 : `5ea6.d361.fa46`, `5113.e900.570a`, les mêmes avant et après le code). Les interrupteurs sont `AvecLectureDuTireur` et `AvecDispersionParDistance` dans le moteur, les clés `r231-gardien-lit-le-tireur` et `r232-dispersion-par-distance` pour `--lots` ; chacun n'allume que sa règle.

**Pour le regarder** (la liste des lots de la référence est dans `qualite/balayage/2026-12-23/candidate-plus7.txt` ; on y ajoute les deux clés) :

`./simu rejouer --graine 7 --lots <la liste de candidate-plus7>,r231-gardien-lit-le-tireur,r232-dispersion-par-distance --a 12:55` (deux minutes de calcul ; **`Empreinte du match rejoué : 8042.101c.94b2`**, sans tenir compte du message sur le journal enregistré si le dernier match joué était une autre configuration). Ce qu'on doit voir (graine 7) :

- à **13:02** (pas 7825), le rond 11 tire à 9,5 m, le gardien est hors de la ligne du ballon : arrêt capté (journal : `"genre":"tir"` avec `"lecture":"bon"`, puis `"genre":"arret"`, `"issue":"capte"`) ; à **32:27** et **39:27** de la graine 8, deux arrêts repoussés, lecture « bon » aussi ; à **22:12** de la graine 2, le ballon passe trop loin du gardien pour que sa lecture suffise : but (la lecture n'est pas une garantie) ;
- à **16:13**, le rond 9 tire de 29,8 m, libre (`"repli":"oui"`), le tir est cadré ; autres tirs de loin cadrés : graine 1 à **12:32** (31,5 m, `--graine 1`, `Empreinte : 43d8.8202.764d`), graine 7 à **42:07**.

**Pour le mesurer** :

- `./simu balayage --plan lot-27 --graines 1-8 --nom lot-27` (cinq configurations : la référence, avec R217, avec R231 seule, avec R232 seule, avec les deux ; 40 matchs, 19 minutes sur quatre cœurs), puis `python3 specs/moteur-de-match/calculs/tirs_par_distance.py jeu/sorties/balayage/lot-27.csv` (bandes de distance : part des tirs, cadrés, buts, arrêts ; tirs, cadrés, buts, penaltys, passes, corners, contrés par équipe et par match) ;
- les graines 9 à 16 de la référence et de la configuration à deux règles : `./simu balayage --plan calibrage --lots <la liste> --graines 9-16 --nom lot27-ref-9-16` (et la même liste plus les deux clés, `--nom lot27-nouvelle-9-16`), puis, depuis la racine du dépôt, `python3 specs/moteur-de-match/calculs/comparer_lot_27.py` (les seize graines réunies, avec les intervalles de Wilson à 95 %, à côté du réel) ;
- `python3 specs/moteur-de-match/calculs/origine_des_corners.py jeu/sorties/matchs/match-7.journal.jsonl` après un `match` ou un `rejouer`.

**Ce que ça donne** (mesure du 2026-12-26, scénario `base`, par bande de distance ; données : `qualite/balayage/2026-12-23/lot-27.csv` (graines 1 à 8, cinq configurations), `lot-27-reference-graines-9-16.csv`, `lot-27-nouvelle-graines-9-16.csv`, `lot-27-calibrage-r232.csv`). Seize graines, référence → avec R231 et R232, intervalle de Wilson à 95 % :

| Bande | Cadrés par tir : réel | référence | + R231 et R232 | Buts par tir : réel | référence | + lot 27 | Arrêts sur cadrés : réel | référence | + lot 27 |
|---|---|---|---|---|---|---|---|---|---|
| moins de 11 m | 49 % | 62 % [52 ; 71] | 53 % [40 ; 65] | 26,8 % | 40 % | 29 % | 46 % | 35 % [24 ; 47] (20/58) | **45 % [28 ; 62] (13/29)** |
| 11 à 18 m | 39 % | 30 % [24 ; 36] | 35 % [29 ; 41] | 11,3 % | 15 % | 13 % | 71 % | 51 % [39 ; 63] | 65 % [55 ; 74] |
| 18 à 25 m | 30 % | 17 % [12 ; 25] | **32 % [24 ; 41]** | 4,7 % | 0,8 % | 6,2 % | 84 % | 95 % | 81 % [65 ; 90] |
| 25 m et plus | 25 % | 8,5 % [5 ; 14] | **25,9 % [20 ; 33]** (48/185) | 2,1 % | 0 % | **2,2 %** | 92 % | 100 % | **92 % [80 ; 97]** |

Part des tirs par bande (réel 19, 35, 22, 25 %) : référence 16, 37, 21, 26 % ; avec le lot 27 : **9**, 44, 18, 30 %. Par équipe et par match : tirs 18,3 → 19,5 (réel 11,5 à 14) ; cadrés 4,9 → 6,5 ; contrés 2,8 → 2,4 ; buts 2,22 → 1,94 (réel 1,3) ; penaltys 0,28 → 0,34 (réel 0,15) ; passes 422 → 415 (réel 429) ; corners 1,44 → 1,88 (réel 4,7 à 5,4).

Graines 1 à 8 seules, chaque règle à part (par équipe et par match) : référence 17,5 tirs, 4,38 cadrés, 1,94 but, 1,00 corner ; + R217 19,1 / 4,25 / 1,38 / 1,19 ; + R231 17,6 / 4,75 / 1,88 / 1,19 ; + R232 18,9 / 6,56 / 2,69 / 1,69 ; les deux 18,4 / 6,00 / 1,94 / 1,75.

**Ce que disent ces chiffres.**

1. **R232 fait ce qu'on lui demande** : les cadrés de 25 m et plus passent de 8,5 % à 25,9 % (réel 25 %), ceux de 18 à 25 m de 17 % à 32 % (réel 30 %), les buts par tir de loin de 0 à 2,2 % (réel 2,1 %). Sans R231, R232 seule redonne 2,69 buts par équipe et par match : plus de tirs cadrés sont plus de buts de près.
2. **R231 remonte les arrêts de près** de 35 % à 45 % (réel 46 %), mais l'intervalle est large (29 cadrés) et il recouvre la référence : à confirmer sur plus de graines (il en faut une centaine). Ses effets sur le jeu sont minces par construction : en huit matchs la lecture n'a servi que six fois (six « bon »), les ballons dans les bras du gardien ou venant de loin n'étant pas lus.
3. **Les arrêts de 11 à 18 m et la part des tirs** : 65 % d'arrêts (réel 71 %) ; mais **la part des tirs à moins de 11 m tombe à 9 % (réel 19 %) et celle de 11 à 18 m monte à 44 % (réel 35 %)** : avec une dispersion plus basse de loin, le porteur tire plus tôt. Signal pour `design-equilibrage` : la décision de tirer de près (note du tir, R113) est à revoir, pas les nombres de ce lot.
4. **Les buts restent au-dessus du réel** (1,94 pour 1,3) et les tirs aussi (19,5 pour 11,5 à 14) ; les penaltys (0,34 pour 0,15) aussi. Pas de signal nouveau : ces trois écarts viennent d'avant le lot.
5. **Les corners : 1,88 pour 4,7 à 5,4** (voir « Pas de R233 »).

### Les tests

`tests/Match.Agents/TestsDuLot27.cs` (21 cas). R231 : la scène, montée sur `banc-tir-essai` (A10 en (96 ; 0) tire à ras de terre vers (0 ; 0), B1 en (97,5 ; 1,5) : écart de R135 √(1,5² + 1²) = 1,80 m pour 0,95 m de bras) : éteinte, but ; allumée avec la bonne lecture imposée (`lecture_du_gardien` : « bon »), arrêt et `lecture = bon` ; la mauvaise lecture : but ; la distance (`gardien_lit.distance_max` à 8 m : même empreinte qu'éteinte ; à 9,5 m : arrêt ; tireur à 15 m : même empreinte) ; le ballon dans les bras (B1 en (97,5 ; 0,3)) : pas de champ « lecture » ; sans R135 : même empreinte ; ce que le tireur estime (le modèle donne 0,7 d'arrêt avec q = 0,7 à 9 m, 0 à 20 m et pour une tête ou un coup franc). R232 : le facteur de distance calculé de tête (5 cas) ; la dispersion du modèle (à 30 m exactement 0,5 fois celle du lot 14b, à 20,5 m 0,75, à 5 et 11 m rien, sans distance rien, éteinte rien) ; la scène de 30 m (A10 en (75 ; 0), z1 = 2 : éteinte non cadré, allumée cadré ; facteur 1 : éteinte ; à 11 m : même empreinte) ; sans le lot 14b : même empreinte. Les interrupteurs, les clés, le plan `lot-27`, les quatre réglages dans le fichier et refusés hors de leur plage (cinq cas).

**Les tests lancés** (2026-12-26) : le lot 27 (21 cas), le lot 26, l'architecture, les données et les tests du compte des réglages (`TestsDeLaPhysiqueMinimale`, `TestsDesDonneesDuMoteurAgents`, `TestsDuMoteurAgents`) : **307 réussis, 0 échec** (`dotnet test --filter` sur ces noms). Lancés aussi : les lots 14b, 16, 25, le chantier 2 du tir et les corrections du diagnostic (111 cas, 18 minutes) : **110 réussis, 1 échec**, `Lot 14b, réglage` : le fichier de réglages porte `tir.coefficient_dispersion_match` à 8 et `specs/moteur-de-match/calculs/etalonnage_de_la_precision/recherche-sortie.txt` retient 4 : l'échec est celui du dépôt avant ce lot (la valeur 8 est antérieure), pas de ce lot. Pas de suite complète (consigne). Build : 0 erreur, 0 avertissement dans le code ; les 4 avertissements xUnit des tests étaient déjà là

### Modules touchés hors de la Décision

- État : `src/Match.Agents.Etat/InterrupteursDuLot27.cs` (nouveau) ; `ModeleDuTir.cs` (`AvecLectureDuTireur`, `AvecDispersionParDistance`, `LitLeTireur`, `FacteurDeDistance`, `DistanceAuCentreDuBut`, un paramètre `distanceAuBut` facultatif de `Dispersion`, un paramètre `tirDuJeu` facultatif de `PartDArret`, la chance de lecture lue aussi quand R231 joue) ; `ModeleDuTirLot15.cs` (une condition : R204 relit la lecture de R231). Le modèle du tir est lu par la Décision et la Physique : un seul exemplaire.
- Physique, à la demande de la consigne : `TirEtGardien.cs` (la propriété `Lot27`, le tirage de la lecture pour un tir proche du jeu, la distance donnée à la dispersion). Aucun comportement ne change éteint.
- `src/Match.Agents/MoteurAgents.cs` (`AvecLectureDuTireur`, `AvecDispersionParDistance`, donnés aux quatre constructions) ; `NomsDesReglages.cs` et `donnees/reglages/agents.json` (quatre valeurs : `gardien_lit.distance_max`, `tir_distance.proche`, `tir_distance.lointaine`, `tir_distance.facteur_lointain` ; 309 en tout).
- `src/Commande/Balayage/Interrupteurs.cs` (les deux clés), `Plans.cs` (le plan `lot-27`).
- Tests retouchés pour le compte des réglages (305 → 309) : `tests/Donnees/TestsDesDonneesDuMoteurAgents.cs`, `tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`, `tests/Match.Agents/TestsDuMoteurAgents.cs`.
- Dans la Décision : `LeLot27.cs` (nouveau : règle le modèle du tir de la Décision).
- Programmes gardés : `specs/moteur-de-match/calculs/origine_des_corners.py`, `dispersion_par_distance.py`, `comparer_lot_27.py` ; `tirs_par_distance.py` lit aussi le plan `lot-27` (colonne « cadrés par tir », corners, contrés).

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. Le gardien lit le tireur au jeu de près avec la chance et l'avance du penalty (`gardien.lecture_lente`, `lecture_vive`, `depart_anticipe`) : SANS SOURCE au jeu (point L27-1). Au jeu le geste est moins lisible qu'un penalty ; une valeur plus faible est possible. La distance de 11 m est la bande de la fiche 09c.
2. La dispersion baisse avec la distance (point L27-2) : le facteur 0,3 est étalonné sur les cadrés de 25 m et plus, il n'a pas de source publiée ; le comportement (un tir de loin est un tir libre) vient de la fiche 09c et de `recherche/tactique/06`.
3. Les corners : R217 dans la référence, ou la ligne de fond de l'ailier (voir « Pas de R233 »).

### Ce qui n'est pas fait

- Pas de spécification dans `specs/` ni de situation à clé `regles_allumees` : les scènes des tests sont celles du dépôt (`banc-tir-essai`), modifiées dans une copie.
- La piste des corners (ancien R233) : reprise en R234, lot 28, résultat négatif (voir « Le lot 28 »).
- Pas mesuré sur 200 graines ; seize graines, 29 cadrés à moins de 11 m avec le lot.
- La part des tirs de près (9 % pour 19 %) : à `design-equilibrage`.
- (Repris le 2026-12-26.) La ligne « Les tests lancés » du lot 26 avait gardé le marqueur de remplacement des tests : elle est remplie. Le test `FinDeSituation_AucuneSituationOubliee` comptait 538 situations sans `banc-tir-essai` : il en compte 539.

## Le lot 28 : la pression de construction et l'ailier jusqu'à la ligne (R233 et R234, 2026-12-26 : codé, éteint par défaut ; mesuré : aucune des deux n'est un levier)

**Ce que la Qualité avait vu** (graine 3, 45:15 à 45:35 de `qualite-verificateur.md`) : cinq réceptions de suite à pression 0,0 sur 60 m, aucun joueur adverse ne ferme le porteur ni le receveur avant l'interception ; et, avec les lots 21 à 27, 1,9 corner par équipe et par match pour 5 réels. Cette section répond aux deux : la pression sur le porteur et le receveur (R233), la conduite de l'ailier jusqu'à la zone de la ligne de but (R234). Les numéros R233 et R234 n'étaient pas pris (le lot 27 écrit « pas de R233 » : le numéro est repris ici). Il n'y a pas encore de fichier dans `specs/` : les deux règles sont écrites en tête de `src/Match.Agents.Decision/LeLot28.cs`.

### 1. La pression : la mesure d'abord

Programme gardé : `specs/moteur-de-match/calculs/pression_de_construction.py` (lit les trames et les lignes `passe` et `controle` des journaux ; ne pas jouer avec `--sans-positions`). Quatre journaux (graines 1 à 4, configuration de référence « candidate-plus8 » = `qualite/balayage/2026-12-23/candidate-plus8.txt`), 2 220 passes reçues du jeu. « Adversaire le plus proche » : un joueur de champ de l'équipe qui défend, à l'arrivée du ballon chez le receveur. Tiers vu de l'équipe qui construit.

| Où le receveur reçoit | Réceptions | Adversaire le plus proche (médiane) | À moins de 3 m (Wilson 95 %) | Pression R35 non nulle | Passeur : adversaire à moins de 3 m |
|---|---|---|---|---|---|
| son tiers défensif | 108 | 8,1 m | 3 % [1 ; 8] | 11 % [6 ; 18] | 10 % |
| le milieu de terrain | 1 258 | 6,8 m | **12 % [11 ; 14]** | 18 % [16 ; 20] | 33 % |
| son tiers offensif | 854 | 3,0 m | 49 % [46 ; 53] | 49 % [45 ; 53] | 43 % |
| tout le terrain | 2 220 | 5,4 m | 26 % [24 ; 28] | 27 % [25 ; 29] | 36 % |

La plus longue série de réceptions de suite sans adversaire à moins de 3 m : 9, 9, 8, 6, 12, 7, 6, 7 (une valeur par équipe et par journal) : la scène de la Qualité n'est pas un cas isolé au milieu de terrain. Les défenseurs à plus de 6 m du receveur sont en « placement » ou en « ombre » (ils ferment une ligne, pas le receveur) : au milieu, sur 1 258 réceptions, l'adversaire le plus proche est en « cadrage » 82 fois seulement (7 %). Pendant le vol, au milieu de terrain, l'adversaire qui sera le plus près à l'arrivée passe de 9,6 m à 7,2 m (tiers défensif 9,3 → 8,5 m ; tiers offensif 6,3 → 3,6 m ; vol de 1,1 à 1,4 s).

**Le repère réel.** Aucune source ne chiffre la distance du plus proche adversaire à la réception (`recherche/statistiques/04-passes-controles-choix.md` : « aucun taux moyen sous pression lu » ; Driblab compte une passe sous pression à moins de 2 m du passeur). Le seul chiffre est un volume : un joueur de champ subit 9,2 pressions de forte intensité par match, un défenseur central 7,6, un milieu 12 à 16, un ailier 13,7 (CIES n° 93, 28 championnats) : soit, pour une équipe qui joue autour de 430 passes, de l'ordre d'une réception sur cinq (calcul de cette section, pas une mesure de la source ; une pression forte n'est pas « un adversaire à moins de 3 m »). Les fiches de coaching (`recherche/tactique/02`, D3, D7, D10) disent le comportement : un joueur qui voit partir la passe ferme le receveur ; le mauvais ou le premier contrôle déclenche le pressing. **Ce que la mesure dit** : il n'y a pas d'absence de pression en moyenne (26 % à moins de 3 m, 27 % de R35 non nulle : le même ordre que « une sur cinq »), le défaut est ailleurs : la répartition est celle d'un bloc médian qui laisse construire (tiers défensif libre, 12 % de réceptions fermées au milieu) et ferme tout devant sa surface. Un défenseur central est moins pressé qu'un milieu dans le réel aussi (7,6 contre 12 à 16). Le milieu de terrain est la seule zone où l'écart est net, et rien n'en donne la cible.

**La cause, lue dans le code** (`PresserSurLaPasse.cs`, `MesurerEnVol`) : R126 désigne un défenseur pendant le vol seulement s'il est « à temps » (il arrive avant la première décision du receveur : k_J ≤ k_W + `controle.delai`, soit 1,2 s environ) et « à portée » (la course tient dans son rayon de sortie, 8 m au cran moyen). C'est le temps qui retient, pas le rayon : à 9,6 m du receveur à la frappe, personne n'est retenu (l'ancien test « S79 loin » le dit : une sortie tardive était jugée pire que pas de sortie) et la désignation ne naît qu'à la réception.

**R233, la pression de construction.** Le comportement : le défenseur qui voit partir la passe vers un receveur qui construit dans sa moitié part dès la frappe et arrive à la réception ou juste après (au premier contrôle, déclencheur de pressing de la fiche 02). La règle : quand le point de rencontre W du ballon et du receveur est dans la moitié de terrain de l'équipe qui construit (u ≤ la moitié de la longueur, repère de cette équipe), le défenseur peut arriver `pression_construction.marge_temps` (10 pas, SANS SOURCE, point L28-1) après la limite « à temps » de R126. Le rayon de sortie (curseur `effort_pressing`), R119, R123, le choix du défenseur et R127 ne changent pas. Sans effet sans R126 (la référence l'allume). Interrupteur `AvecPressionDeConstruction`, clé `r233-pression-de-construction`.

### 2. Les corners : la conduite de l'ailier

**Ce que la fiche 15 dit** (`recherche/tactique/15-conduite-de-l-ailier.md`) : aucune part ni distance chiffrée ; le principe : « espace devant et défenseur en face → conduire ; ligne de but proche et partenaires dans la surface → centrer ou donner en retrait ». La fiche 14 (fait 3) : plus le porteur est près de la ligne de but, plus il centre (−0,125 par mètre, le facteur le plus fort) ; mais (fait 4) un centre réussit plus quand il part de plus loin de la ligne, et (fait 12) des ailiers vont moins souvent jusqu'à la ligne (récit, sans chiffre) ; le bord de la surface est la zone la plus rentable (fait 11). La consigne du 26/12 (« un vrai ailier centre souvent depuis la zone de ligne de but, moins de 10 m ») est donc un principe de la fiche 14 sans chiffre : `debordement.zone` (10 m) est cette valeur, pas une mesure (À VALIDER PAR RAPHAËL).

**Le diagnostic** (graines 1 à 4, journaux, puis notes du porteur graines 1 et 2) : les centres du jeu sont 147 (18 par équipe et par match), partis de 27,9 m de la ligne de but en médiane, 4 à moins de 10 m (3 %), 13 à moins de 16,5 m. Les conduites du joueur large dans le dernier tiers : 82, un gain moyen de 1,7 m, 3 arrivées à moins de 10 m de la ligne. Les notes d'une décision type : attente 0,07 à 0,14, passe lobée vers la surface 0,05 à 0,12, conduites 0,03 à 0,04 ; sur 276 décisions de 25 à 35 m de la ligne, 124 temporisations, 96 passes, 55 conduites ; l'option « conduite_aile » existe (R147) mais ne gagne que 15 fois. Le joueur attend, puis lobe la passe vers la surface de loin (R223).

**R234, l'ailier jusqu'à la ligne.** À une décision du porteur, il retient la conduite le long de la touche (`conduite_aile`, R147) à la place de ce qu'il avait retenu quand c'était l'attente, l'option « centre » ou une passe, au sol ou lobée, dont le point visé est dans la surface adverse, et que tout est vrai : joueur de champ dans le jeu ; large (|v| ≥ `centre.largeur_min`), dans le dernier tiers et plus loin de la ligne de but que `debordement.zone` ; pression R35 nulle ; aucun adversaire de champ plus avancé que lui à moins de `ailes.liberte_min` (5 m) du segment de sa conduite ; curseur `conduite` de son rôle au-dessus du cran 1 (un rôle qui interdit de conduire attend : le réglage de l'éditeur a son mécanisme). Un partenaire démarqué hors de la surface, un tir, un dribble, une autre conduite l'emportent comme avant. Aucun tirage. Dans la zone, R223 (le centre) reprend. Premier essai, abandonné : remplacer seulement l'attente. Après quelques pas de conduite, la passe lobée vers la surface reprend l'avantage et la conduite s'arrête (3,1 m de gain moyen avec la règle complète, 1,8 m avec l'attente seule). Interrupteur `AvecAilierJusquALaLigne`, clé `r234-ailier-jusqu-a-la-ligne` ; sans R147, sans effet.

### Éteint dans le jeu et pour le regarder

**Éteint dans le jeu** (vérifié le 2026-12-26, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; la configuration de référence « candidate-plus8 » garde ses empreintes (graines 1, 3 et 7 : `43d8.8202.764d`, `d482.4442.7ddf`, `8042.101c.94b2`, les mêmes qu'avant le lot). Chaque interrupteur n'allume que sa règle.

**Pour le regarder** (graine 1, minute 34:05 ; une minute et demie de calcul) :

```
L=$(tr -d '\n' < qualite/balayage/2026-12-23/candidate-plus8.txt); cd jeu
./simu rejouer --graine 1 --a 34:05 --lots "$L,r233-pression-de-construction,r234-ailier-jusqu-a-la-ligne" --sans-ouvrir
```

(`Empreinte : 4509.2aba.77ce` ; la première ligne se lance depuis la racine du dépôt, la seconde depuis `jeu/`). Ce qu'on doit voir : à **34:12** le joueur 6 de B reçoit sur l'aile, à 14 m de la ligne de but ; il file le long de la touche et centre à **34:13** de 7,7 m de la ligne (journal : `"genre":"centre"`, `"trajectoire":"lobee"`, `"issue":"contree"`). Dans la référence il centre de loin. À **00:48 de la graine 3**, première différence de R233 : le receveur, le 10 de B, est pressé un peu plus tôt (pression 0,2964 au lieu de 0,2937) : l'effet est mince partout.

### Ce que ça donne (mesure du 2026-12-26 ; scénario `base`, graines 1 à 8 ; données : `qualite/balayage/2026-12-23/lot-28.csv`)

`./simu balayage --plan lot-28 --graines 1-8 --nom lot-28` (quatre configurations : la référence, avec chaque règle seule, avec les deux ; 32 matchs, 17 minutes sur quatre cœurs), puis `python3 specs/moteur-de-match/calculs/comparer_lot_28.py jeu/sorties/balayage/lot-28.csv`. Le fichier du balayage a deux colonnes de plus : `receptions` et `receptions_sous_pression` (réceptions contrôlées ou ratées, et celles dont la pression R35 est non nulle). Par équipe et par match :

| | Référence | + R233 | + R234 | + R233 et R234 | Réel |
|---|---|---|---|---|---|
| Corners | 1,75 | 2,19 | 1,88 | 1,44 | ~5 |
| Centres du jeu | 17,3 | 16,8 | 15,8 | 15,1 | 16 |
| Centres reçus | 17 % [13 ; 22] (47/277) | 22 % [18 ; 28] | 22 % [17 ; 27] | 24 % [19 ; 29] | 24 à 29 % |
| Réceptions sous pression | 30,5 % [29,3 ; 31,8] | 31,9 % [30,6 ; 33,2] | 29,9 % [28,6 ; 31,2] | 32,0 % [30,7 ; 33,4] | (pas de repère) |
| Passes (part reçue) | 414 (73,4 %) | 418 (73,2 %) | 408 (71,7 %) | 407 (72,6 %) | 429 (83 %) |
| Tirs | 18,4 | 20,1 | 18,9 | 18,8 | 11,5 à 14 |
| Buts | 1,94 | 1,88 | 1,75 | 1,88 | 1,3 |
| Penaltys | 0,25 | 0,50 | 0,12 | 0,44 | 0,15 |

Journaux de contrôle (graines 1 à 4, avec les deux règles, comparés à la référence ci-dessus) : milieu de terrain, adversaire le plus proche 7,0 m (6,8 m), à moins de 3 m 13 % (12 %) ; tiers défensif 6,4 m (8,1 m), 7 % (3 %) ; tiers offensif 3,0 m (3,0 m). Centres : 106 (147), partis de 24,2 m de la ligne en médiane (27,9 m), 9 à moins de 10 m (4).

**Ce que disent ces chiffres.**

1. **R233 n'est pas un levier.** La part des réceptions sous pression passe de 30,5 % à 31,9 % : les intervalles à 95 % se recouvrent. Au milieu de terrain, la médiane ne bouge pas (6,8 → 7,0 m). Des défenseurs sont bien désignés plus tôt (la scène du test le montre ; la première différence d'un match est à 00:48 de la graine 3), mais ils ne sont pas plus proches à l'arrivée du ballon. Pourquoi : non établi. Hypothèse, non vérifiée : un défenseur qui part de 9 à 10 m n'a pas gagné assez de temps (réaction, course d'un joueur arrêté, R57) pour changer la distance à l'arrivée, et le receveur joue dans les deux pas qui suivent son contrôle (R144) avant qu'il arrive. À mesurer sur notes du porteur avant tout nouveau réglage.
2. **R234 fait ce qu'on lui demande, un peu** : la médiane de départ des centres passe de 27,9 m à 24,2 m, les centres partis de moins de 10 m de la ligne de 4 sur 147 à 9 sur 106 (graines 1 à 4). Les corners ne suivent pas : 1,44 à 2,19 pour 1,75, bruit de huit graines. Un centre depuis la ligne est plus souvent contré (22 sur 106 contre 30 sur 147 : la même part) que renvoyé derrière le but ; le lot 27 l'avait déjà montré (un tir contré s'arrête net en face du contreur).
3. **Pourquoi la course s'arrête** (graine 1, notes du porteur, 184 décisions du joueur large de 10 à 35 m de la ligne) : 96 (52 %) sont prises avec la pression R35 non nulle (le latéral adverse est à moins de 4 m), 36 (20 %) avec le couloir fermé, 48 seulement laissent la course libre, dont 36 retiennent la conduite le long de la touche. La limite n'est pas la décision de l'ailier, c'est le latéral adverse, qui est sur lui dans la moitié des cas. Les décisions du joueur large sont prises sous pression (52 %) bien plus souvent que les réceptions du milieu de terrain (18 %) : un joueur large du moteur est servi dans un couloir où le latéral l'attend. Pas un bug : une piste pour la suite, à `qualite-realisme` et `design-equilibrage` (les latéraux montent-ils trop vite sur le joueur large ? la décision de dribbler le latéral n'est pas lue ici).
4. **Les écarts de la consigne restent** : corners 1,4 à 2,2 pour 5, buts 1,9 pour 1,3, penaltys 0,12 à 0,50 pour 0,15, passes reçues 72 à 73 % pour 83 %. Aucune des deux règles ne les ferme, et aucun chiffre n'a été visé. Les écarts de la ligne « penaltys » (0,12 à 0,50) viennent de la variance (2 à 8 penaltys sur 16 équipes-matchs par configuration).

### Les tests

`tests/Match.Agents/TestsDuLot28.cs` (9 cas). R233 : la scène, montée sur `s79` (R126 et R127 allumées par la situation) décalée dans la moitié de B : B6 en (85 ; 0) passe au sol vers (70 ; 0) pour B9 (W ≈ (72,3 ; 0), 10 pas), A7 posté en (65 ; 0) arrive à 5,3 m de son point de cadrage, environ 16 pas pour une limite de 12 : éteinte, personne n'est désigné au pas 2 ; allumée, A7 est désigné sur B9 dès le pas 2 ; la même scène dans la moitié où B attaque : même empreinte ; la marge à 0 : même empreinte ; sans R126 : même empreinte. R234 : la scène, montée sur `s125` (A7 libre en (72 ; 26), le curseur « conduite » de son rôle au cran 2 et `conduite.bonus_role` à 1 : ses conduites valent 0,035, l'attente 0,125) : éteinte, la première décision est la temporisation ; allumée, c'est `conduite_aile`, avec les mêmes notes ; ce qui l'arrête (même empreinte qu'éteinte) : un défenseur à 2 m du bout de la conduite, A7 à 8 m de la ligne, `debordement.zone` à 40 m, le curseur « conduite » au cran 1. Les interrupteurs, les clés, le plan `lot-28`, les deux réglages dans le fichier et refusés hors de leur plage (trois cas).

**Les tests lancés** (2026-12-26) : le lot 28 : **9 sur 9** (`dotnet test tests/Tests.csproj --filter "FullyQualifiedName~TestsDuLot28"`). Avec le compte des réglages (`TestsDeLaPhysiqueMinimale`, `TestsDesDonneesDuMoteurAgents`, `TestsDuMoteurAgents`), l'architecture et les lots 22 et 27 : **291 réussis, 0 échec**. Avec `TestsDuPressingSurLaPasse`, tous les tests de la Décision (`Jeu.Tests.Decision`), les lots 19, 21 et 26, les outils de balayage et la ligne de commande : **664 réussis, 0 échec** (13 min 25 s). La suite complète n'a pas été lancée.

### Modules touchés hors de la Décision

- État : `src/Match.Agents.Etat/InterrupteursDuLot28.cs` (nouveau).
- `src/Match.Agents/MoteurAgents.cs` (`AvecPressionDeConstruction`, `AvecAilierJusquALaLigne`, donnés aux deux constructions de la Décision) ; `NomsDesReglages.cs` et `donnees/reglages/agents.json` (deux valeurs : `pression_construction.marge_temps`, `debordement.zone` ; **311** en tout).
- `src/Commande/Balayage/Interrupteurs.cs` (les deux clés), `Plans.cs` (le plan `lot-28`), `Partie.cs` et `CommandeBalayage.cs` (deux colonnes : `receptions`, `receptions_sous_pression`).
- Tests retouchés pour le compte des réglages (309 → 311) : `tests/Donnees/TestsDesDonneesDuMoteurAgents.cs`, `tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`, `tests/Match.Agents/TestsDuMoteurAgents.cs`.
- Dans la Décision : `LeLot28.cs` (nouveau), une ligne dans `DecisionDesJoueurs.cs`, une dans `PresserSurLaPasse.cs` (la limite « à temps »), trois dans `NotesDuPorteur.cs` et deux dans `LePorteurDecide.cs` (R234 passe après R230 et avant le geste). Aucun module de la Physique ni de l'affichage.
- Programmes gardés : `specs/moteur-de-match/calculs/pression_de_construction.py`, `comparer_lot_28.py`.

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. `pression_construction.marge_temps` (10 pas) : SANS SOURCE (point L28-1). La « moitié de terrain de l'équipe qui construit » comme zone de construction est une lecture, pas une mesure.
2. `debordement.zone` (10 m) : la valeur de la consigne du 26/12, sans source chiffrée (fiche 15 : « aucun chiffre » ; point L28-2). Le principe (plus près de la ligne, plus de centres) est de la fiche 14, fait 3 ; mais le fait 4 (un centre réussit plus de loin) et le fait 12 (des ailiers vont moins souvent jusqu'à la ligne) vont dans l'autre sens : le doc ne tranche pas.
3. R234 remplace l'attente, l'option « centre » et la passe vers la surface ; pas un partenaire démarqué ailleurs, un tir ou un dribble. L'ailier ne dribble pas son latéral : c'est le comportement manquant (point 3 ci-dessus).
4. Garder ou non ces deux règles éteintes : mesurées, aucune ne ferme un écart ; R234 est correcte mais son effet est borné par la pression du latéral.

### Ce qui n'est pas fait

- Aucun des écarts de la consigne n'est fermé (corners, centres reçus, penaltys, passes reçues).
- Pas mesuré sur 16 ni 200 graines : huit graines, intervalles larges.
- Le comportement qui manquerait pour les corners n'est pas trouvé : le dribble de l'ailier contre son latéral (non lu par ce lot), et le tir contré ou la tête de dégagement qui sortent derrière la ligne (Physique, hors de ma ligne).
- Pas de spécification dans `specs/` ni de situation à clé `regles_allumees` : les scènes des tests sont celles du dépôt (`s79`, `s125`), modifiées dans une copie.

## Le lot 29 : la passe sûre et le choix du lob (R235 et R236, 2026-12-26 : codé, éteint par défaut ; mesuré : les deux règles rapprochent les passes du réel)

**Ce que la consigne disait.** Les journaux des graines 1 à 9 donnaient, contre le réel Wyscout, des passes latérales (72,5 % pour 88,5 %) et vers l'arrière (74 % pour 96 %) « trop perdues », la moitié des passes arrière lobées, 20 % des passes latérales au sol interceptées, et des passes vers l'avant correctes (74 %). **Cette lecture reposait sur un sens d'attaque faux** : elle coupait la partie au pas 27 000, or la première période ne finit pas à un pas fixe (pas 19 056, 18 929, 18 717, 19 838, 19 466, 19 313, 19 214, 19 068 pour les graines 1 à 8) ; entre la fin réelle de la période et le pas 27 000, le sens de chaque équipe était inversé, donc des passes vers l'avant comptées vers l'arrière, et inversement. Le sens se lit dans la ligne `debut_de_periode` du journal (champ `sens`, +1 vers +x) : `specs/moteur-de-match/calculs/precision_des_passes_moteur.py` le fait. Refaite ainsi (graines 1 à 8, référence « candidate-plus8 »), la mesure dit autre chose, et la consigne (« corriger au plus simple en reproduisant un vrai comportement ») reste vraie pour d'autres raisons : voir le diagnostic.

### 1. Le diagnostic (journaux et notes du porteur, graines 1 à 8, tout rejouable)

| | Moteur (référence) | Réel (Wyscout, 1 493 587 passes hors centres) |
|---|---|---|
| Passes hors centres par équipe et par match | 382 | 409 |
| Précision totale | 72,3 % [71,1 ; 73,4] | 84,7 % |
| Vers l'avant (plus de 10 m de gain) : part, précision | 53,6 %, 65,4 % [63,8 ; 67,1] | 35,7 %, 75,3 % |
| Latérale (±10 m) : part, précision | 44,1 %, 80,1 % [78,6 ; 81,6] | 51,5 %, 88,5 % |
| Vers l'arrière (moins de −10 m) : part, précision | **2,3 %**, 80,7 % (environ 140 passes sur 6 100) | **12,8 %**, 96,0 % |
| Part de passes lobées | **26,8 %** | **11,1 %** |
| Part lobée sous 15 m, de 15 à 30 m, au-delà de 30 m | 0 %, **25,7 %**, 61,0 % | 1,2 %, **5,4 %**, 52,0 % |
| Précision au sol sous 15 m, de 15 à 30 m, au-delà de 30 m | 84,7 %, 75,9 %, 48,5 % | 86,8 %, 90,6 %, 85,1 % |
| Précision lobée, de 15 à 30 m, au-delà de 30 m | 61,2 %, 63,7 % | 54,0 %, 57,5 % |

Les chiffres du réel sont ceux de `precision_des_passes_wyscout.py` (déjà dans le dépôt) et du nouveau `passes_hautes_wyscout.py` (passe haute ou longue balle = lobée). Lire : le moteur ne perd pas ses passes arrière ni ses passes latérales du milieu (86,5 % contre 90,9 % dans le réel, 94 % dans le tiers défensif) ; **il en joue presque aucune vers l'arrière, il joue trop de passes lobées de 15 à 30 m, et il perd ses passes vers l'avant et dans le tiers offensif** (latérale 66,6 % pour 82,6 % ; avant 45,2 % pour 74,2 %). Les lobées sont à 5,6 % des passes latérales et 4,3 % des passes arrière (réel 2,1 % et 1,3 %) : pas le défaut annoncé ; 45 % des passes vers l'avant sont lobées (réel 27,7 %).

| Question | Mesure | Ce que ça dit |
|---|---|---|
| Qui intercepte, d'où ? (`diagnostic_des_passes_perdues.py`, 4 474 passes au sol, 1 052 perdues touchées par un adversaire) | l'adversaire est en « ombre » 298 fois, « cadrage » 176, « couverture » 138, « placement » 130, « marquage » 114, « coupe_ligne » 77, « anticipation » 68 ; il est à 13,0 m du passeur et à 1,5 m de la ligne de passe (médianes) au départ ; 15 % seulement étaient à moins de 3 m du passeur | La passe perdue est coupée **sur sa ligne**, loin du passeur : ce n'est pas la pression sur le passeur (pression médiane 3,1 m pour les perdues, 3,8 m pour les reçues) ni R126 |
| Les lignes sont-elles lues à l'avance ? | 90 % des passes perdues avaient un adversaire à moins de 3 m de leur ligne au départ ; 61 % des passes reçues aussi | Le passeur joue à travers une ligne gardée une fois sur deux, et la perd 24 % du temps |
| Le passeur se trompe-t-il sur sa chance ? (`calibrage_des_passes_choisies.py`, graines 3 et 5, 1 547 passes choisies jointes à leur décision) | réussite attendue 77,6 % pour 76,3 % obtenus (passes au sol) ; 57,4 % pour 58,5 % (lobées) ; par tranche : 0,5 à 0,7 → 56,3 % ; 0,7 à 0,85 → 78,9 % ; 0,85 et plus → 88,6 % | **L'estimation est juste.** Ce n'est pas la Physique qui perd les passes : c'est le choix, qui prend des paris |
| Combien de paris ? | sans pression, 25 % des passes jouées ont une réussite attendue sous 70 % (178 sur 716) et, dans 164 de ces cas, une passe au sol à 85 % et plus, à 25 m ou moins, existait ; sous forte pression (R35 au-dessus de 0,3) : 433 paris sur 610 passes, une passe sûre dans 1 cas | Le passeur maximise p × V(D) − w × (1 − p) × Qadv avec Qadv de 0,006 : perdre le ballon coûte presque rien dans la note ; les paris sont rentables dans le modèle. Sous pression, p baisse pour toutes les passes (R35) : aucune n'est sûre |
| Pourquoi des lobées de 15 à 30 m ? (graines 3 et 5, 436 lobées retenues) | de 20 à 30 m : 227 lobées, dont 135 (59 %) avec une ligne au sol fermée (fermeture 0,5 et plus) et 72 (32 %) avec une ligne ouverte ; dans 40 de ces cas la passe au sol avait 70 % et plus | Une passe haute par-dessus une ligne fermée est le vrai comportement ; la même passe par-dessus une ligne ouverte ne l'est pas (réel : 54 % de réussite contre 90,6 % au sol) |

Mesures reproductibles : `python3 -I specs/moteur-de-match/calculs/precision_des_passes_moteur.py <journaux>`, `diagnostic_des_passes_perdues.py <journaux>`, `calibrage_des_passes_choisies.py 3 5` (depuis `jeu/`, après `./simu match --graine N --lots <liste> --notes-du-porteur`), `passes_hautes_wyscout.py /tmp/wyscout`. Les tables du diagnostic sont gardées dans `qualite/balayage/2026-12-23/lot-29-precision-des-passes.md`.

### 2. Les deux règles (`src/Match.Agents.Decision/LeLot29.cs`, interrupteurs dans `InterrupteursDuLot29.cs`)

**R235, la passe sûre** (clé `r235-passe-sure`, `AvecPasseSure`). Le comportement reproduit : un joueur qui a une passe franche ne tente pas le pari. Quand l'option que R49 retient est une passe (hors centre de l'ailier, R223) dont la réussite attendue est sous `passe_sure.pari` (0,70), et qu'une passe au sol d'au moins `passe_sure.reussite` (0,85) existe à `passe_sure.longueur_max` (25 m) ou moins du porteur, il joue cette passe sûre (la mieux notée) ; sans passe sûre, R49 reste. Le jeu seulement (ni remise ni gardien), aucun tirage, R234 passe devant. Les trois valeurs sont SANS SOURCE comme seuils (point L29-1) ; 0,85 est la précision moyenne réelle (84,7 %), 25 m la consigne du CTO (réel : 88,7 % de précision de 15 à 30 m).

**R236, le choix du lob** (clé `r236-choix-du-lob`, `AvecChoixDuLob`). Le comportement reproduit : la passe haute passe par-dessus ce qui ferme la ligne ou couvre une longue distance (réel : 1,2 % de passes hautes sous 15 m, 5,4 % de 15 à 30 m, 52,0 % au-delà de 30 m). Vers un partenaire à moins de `lobee.longueur_libre` (30 m, la borne « longue » de Wyscout) du porteur, l'option lobée n'est pas notée (aucun tirage) quand la fermeture de la ligne au sol vers lui (celle de R37) est sous `lobee.fermeture_min` (0,5, SANS SOURCE, point L29-2). Les mêmes cibles sont écartées de la meilleure passe suivante de R144 (`ValeurDuJeu.cs`) et de R164 (`ValeurDeLaPossession.cs`) : une passe que le porteur ne jouera pas ne vaut pas dans la valeur d'un lieu.

Ce qui n'est pas réglé en cible : les cinq seuils viennent du diagnostic (84,7 % réel, 30 m de la fiche Wyscout, 25 m de la consigne, 0,70 et 0,5 sans source) ; aucun n'a été tourné pour rapprocher un chiffre, et une seule configuration a été mesurée.

### Éteint dans le jeu et pour le regarder

**Éteint dans le jeu** (vérifié le 2026-12-26, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; la configuration de référence « candidate-plus8 » garde ses empreintes (graines 1, 3, 7 : `43d8.8202.764d`, `d482.4442.7ddf`, `8042.101c.94b2`). Chaque interrupteur n'allume que sa règle (graine 1 : R235 seule `4a6d.ada8.bc80`, R236 seule `b417.9366.a43f`, les deux `4795.6328.29df`).

**Pour le regarder** (graine 1, minute 00:12 ; deux minutes de calcul) :

```
L=$(tr -d '\n' < qualite/balayage/2026-12-23/candidate-plus8.txt); cd jeu
./simu rejouer --graine 1 --a 00:12 --lots "$L,r235-passe-sure,r236-choix-du-lob" --sans-ouvrir
```

(`Empreinte du match rejoué : 4795.6328.29df` ; la première ligne se lance depuis la racine du dépôt, la seconde depuis `jeu/`). Ce qu'on doit voir : à **00:12** (pas 121), le rond 9 de A, pressé à 0,18, avait pour meilleure note une passe lobée vers le 8 (réussite attendue 0,61) : il joue une passe au sol de 9,6 m vers le 5 (0,86). Pour le voir dans les notes : `./simu match --graine 1 --lots "$L,r235-passe-sure,r236-choix-du-lob" --notes-du-porteur`, puis la décision du pas 121 de `sorties/matchs/match-1.decisions.jsonl` (son `choix` n'est pas l'option à la plus haute `note`). Autres cas de la même graine : 00:16 (A9 : lob vers 7 à 0,58 → passe au sol vers 11, 0,87), 00:46 (B6), 02:22 (A11).

### Ce que ça donne (mesure du 2026-12-26 ; scénario `base`, graines 1 à 8, huit matchs par configuration ; données : `qualite/balayage/2026-12-23/lot-29.csv` et `lot-29-precision-des-passes.md`)

`./simu balayage --plan lot-29 --graines 1-8 --nom lot-29` (quatre configurations : la référence, chaque règle seule, les deux ; 32 matchs, une vingtaine de minutes sur quatre cœurs), puis `python3 -I specs/moteur-de-match/calculs/comparer_lot_29.py csv jeu/sorties/balayage/lot-29.csv` ; les journaux rejoués (`./simu rejouer --graine N --lots <liste> --a 00:10 --sans-ouvrir`, copiés ailleurs) se lisent avec `comparer_lot_29.py journaux ref=<dossier> both=<dossier> …`. Par équipe et par match (« passes » du balayage : centres compris ; « hors centres » : lu dans les journaux) :

| | Référence | + R235 | + R236 | + R235 et R236 | Réel |
|---|---|---|---|---|---|
| Passes hors centres | 382 | 440 | 385 | 436 | 409 |
| Précision totale | 72,3 % [71,1 ; 73,4] | 77,1 % [76,1 ; 78,1] | 71,7 % [70,6 ; 72,8] | **76,7 % [75,7 ; 77,7]** | 84,7 % |
| Avant : part, précision | 53,6 %, 65,4 % | 42,6 %, 66,6 % | 50,6 %, 64,0 % | 41,3 %, 67,2 % [65,5 ; 68,9] | 35,7 %, 75,3 % |
| Latérale : part, précision | 44,1 %, 80,1 % | 53,8 %, 84,7 % | 46,9 %, 79,2 % | 55,1 %, 83,1 % [81,9 ; 84,3] | 51,5 %, 88,5 % |
| Arrière : part, précision | 2,3 %, 80,7 % | 3,6 %, 89,8 % | 2,5 %, 86,0 % | 3,5 %, 88,6 % [84,0 ; 92,0] | 12,8 %, 96,0 % |
| Tiers défensif, latérale | 94,1 % | 95,1 % | 91,6 % | 95,6 % | 89,4 % |
| Tiers médian, latérale | 86,5 % | 89,0 % | 85,2 % | 87,5 % | 90,9 % |
| Tiers offensif, latérale / avant | 66,6 % / 45,2 % | 72,8 % / 54,5 % | 66,5 % / 45,0 % | 69,1 % / 52,9 % | 82,6 % / 74,2 % |
| Part de passes lobées | 26,8 % | 14,6 % | 22,3 % | **11,8 %** | 11,1 % |
| Lobées : de 15 à 30 m, plus de 30 m | 25,7 %, 61,0 % | 15,5 %, 53,2 % | 16,0 %, 63,2 % | **9,6 %, 52,1 %** | 5,4 %, 52,0 % |
| Précision au sol, de 15 à 30 m, plus de 30 m | 75,9 %, 48,5 % | 76,3 %, 47,0 % | 75,8 %, 45,5 % | 76,1 %, 48,2 % | 90,6 %, 85,1 % |
| Tirs | 18,4 | 18,8 | 19,9 | 18,0 | 11,5 à 14 |
| Cadrés | 6,00 | 6,44 | 6,44 | 5,81 | (pas de repère) |
| Buts | 1,94 | 2,25 | 2,38 | 1,88 | 1,3 |
| Penaltys | 0,25 | 0,56 | 0,56 | 0,25 | 0,15 |
| Corners | 1,75 | 1,81 | 1,81 | 1,75 | ~5 |
| Passes du balayage (centres compris), part reçue | 414, 73,4 % [72,3 ; 74,5] | 471, 77,8 % [76,8 ; 78,7] | 420, 72,5 % [71,4 ; 73,6] | 467, 77,4 % [76,4 ; 78,3] | 429, 83 % |

**Ce que disent ces chiffres.**

1. **R235 fait ce qu'on lui demande** : la précision passe de 72,3 % à 77,1 % (les deux intervalles de Wilson à 95 % ne se recouvrent pas), les passes latérales et arrière montent (84,7 % et 89,8 %), la part de passes vers l'avant baisse de 53,6 % à 42,6 % (réel 35,7 %), les passes par match montent de 382 à 440 (réel 409). La part de passes arrière ne bouge presque pas (2,3 → 3,6 % pour 12,8 %) : **le geste manquant, rendre le ballon en retrait, n'est pas codé** (voir « Ce qui n'est pas fait »).
2. **R236 seule ne change pas la précision** (71,7 %, intervalle recouvrant la référence) : retirer un lob pour un autre geste n'améliore pas la passe suivante ; elle ramène la part de lobées de 26,8 % à 22,3 %. Avec R235 (qui retire les paris, dont des lobés), les deux donnent **11,8 % de passes lobées pour 11,1 %**, 9,6 % de 15 à 30 m (réel 5,4 %) et 52,1 % au-delà de 30 m (réel 52,0 %) : le lob est redevenu une passe longue, jouée par-dessus une ligne fermée.
3. **Tirs, buts, penaltys, corners** : avec les deux règles 18,0 tirs (référence 18,4), 1,88 but (1,94), 0,25 penalty (0,25), 1,75 corner (1,75) : rien ne monte. R235 seule ou R236 seule donnent 2,25 et 2,38 buts et 0,56 penalty : huit matchs (16 équipes-matchs, 9 penaltys contre 4) ne départagent pas ces écarts du bruit (le lot 28 montre le même bruit : corners de 1,44 à 2,19 pour la même règle) ; à confirmer sur seize graines avant de les citer.
4. **Ce qui reste, hors de ce lot** (signalé à `design-equilibrage` et à `qualite-realisme`) : la précision au sol sur 30 m et plus (48 % pour 85 %) ; les passes vers l'avant (67 % pour 75 %) ; tout le tiers offensif (latérale 69 % pour 83 %, avant 53 % pour 74 %) ; la part de passes arrière (3,5 % pour 12,8 %). Le diagnostic dit où chercher : la passe perdue est coupée sur sa ligne à 13 m du passeur par un défenseur en « ombre » ou en « cadrage », et le passeur joue à travers une ligne gardée une fois sur deux.

### Les tests

`tests/Match.Agents/TestsDuLot29.cs` (14 cas). R236 : la scène montée sur `s125` (A7 porteur en (60 ; 0), A9 figé en (85 ; 4) à 25,3 m, B4 écarté) : éteinte, la lobée vers 9 est notée, allumée non (la passe au sol vers 9 garde sa note) ; B4 sur la ligne (fermeture de 0,5 ou plus) : la lobée revient avec la même note ; A9 à 35 m : la lobée reste une option ; `lobee.longueur_libre` à 0 : même empreinte qu'éteinte. R235 : les seuils sont lus dans les notes de la première décision (la réussite attendue du pari, celle de la passe sûre, les conduites coûtées comme au lot 28 pour que les passes passent devant) et réglés entre les deux : éteinte, A7 retient la passe de 25 m (réussite 0,80), allumée il joue la passe au sol de 10 m (0,89), les notes des options sont identiques ; la passe retenue n'est pas un pari, aucune passe n'est assez sûre, la passe sûre est trop loin : même empreinte qu'éteinte. Les interrupteurs, les clés, le plan `lot-29`, les cinq réglages dans le fichier, sept valeurs refusées hors de leur plage.

**Les tests lancés** (2026-12-26) : le lot 29 (14 cas) : **14 réussis, 0 échec** ; avec les tests du compte des réglages (`TestsDeLaPhysiqueMinimale`, `TestsDesDonneesDuMoteurAgents`, `TestsDuMoteurAgents`), l'architecture et le lot 28 : **263 réussis, 0 échec** (`dotnet test --filter` sur ces noms). Pas de suite complète (consigne). Build : 0 erreur, 0 avertissement dans le code ; les 4 avertissements xUnit des tests étaient déjà là.

### Modules touchés hors de la Décision

- État : `src/Match.Agents.Etat/InterrupteursDuLot29.cs` (nouveau).
- `src/Match.Agents/MoteurAgents.cs` (`AvecPasseSure`, `AvecChoixDuLob`, donnés aux deux constructions de la Décision) ; `NomsDesReglages.cs` et `donnees/reglages/agents.json` (cinq valeurs : `passe_sure.pari`, `passe_sure.reussite`, `passe_sure.longueur_max`, `lobee.longueur_libre`, `lobee.fermeture_min` ; **316** en tout).
- `src/Commande/Balayage/Interrupteurs.cs` (les deux clés), `Plans.cs` (le plan `lot-29`).
- Tests retouchés pour le compte des réglages (311 → 316) : `tests/Donnees/TestsDesDonneesDuMoteurAgents.cs`, `tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`, `tests/Match.Agents/TestsDuMoteurAgents.cs`.
- Dans la Décision : `LeLot29.cs` (nouveau), une ligne dans `DecisionDesJoueurs.cs`, deux lignes dans `NotesDuPorteur.cs`, les deux boucles de passes de `LePorteurDecide.cs`, de `ValeurDuJeu.cs` (R144) et de `ValeurDeLaPossession.cs` (R164). Aucun module de la Physique ni de l'affichage.
- Programmes gardés : `specs/moteur-de-match/calculs/precision_des_passes_moteur.py`, `diagnostic_des_passes_perdues.py`, `calibrage_des_passes_choisies.py`, `passes_hautes_wyscout.py`, `comparer_lot_29.py` (et `precision_des_passes_wyscout.py`, le programme de la consigne, versionné).

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. `passe_sure.pari` (0,70), `passe_sure.reussite` (0,85), `passe_sure.longueur_max` (25 m) : SANS SOURCE comme seuils (point L29-1). Le doc ne dit pas à partir de quelle réussite attendue un joueur « ne tente pas ».
2. `lobee.fermeture_min` (0,5) : SANS SOURCE (point L29-2) ; `lobee.longueur_libre` (30 m) est la borne « longue » de la fiche Wyscout.
3. R235 ne remplace que le pari de passe (ni conduite, ni tir, ni centre de l'ailier) ; sous forte pression, p baisse pour toutes les passes et R235 ne joue presque jamais : un porteur très pressé tente ce qu'il a. C'est un choix de lecture, pas un fait.
4. Garder ou non ces deux règles éteintes : mesurées, ensemble elles ramènent les lobées au réel et la précision de 72,3 à 76,7 % sans monter tirs ni buts (huit graines) ; le jeu les garde éteintes tant que `design-equilibrage` n'a pas jugé l'ensemble.

### Ce qui n'est pas fait

- **Le retrait (passe vers l'arrière) n'était pas codé** (codé ensuite au lot 30, R237, plus bas) : 3,5 % des passes pour 12,8 % dans le réel. Le diagnostic le localise (les conduites et l'attente valent plus que la passe en retrait dans la note de valeur) ; une règle « rendre le ballon au partenaire derrière quand le porteur est coupé de l'avant » n'est pas écrite faute de source chiffrée sur la fréquence (InStat : 30 à 37 % d'« arrière » avec une définition inconnue, fiche 04).
- Les passes perdues sur leur ligne (interception par « ombre » et « cadrage », R116) : diagnostic fait, rien codé.
- Pas mesuré sur 16 ni 200 graines : huit graines, un seul réglage de seuils (aucun balayage de seuils : un seuil tourné pour viser un chiffre n'est pas un levier).
- Pas de spécification dans `specs/` ni de situation à clé `regles_allumees` : la scène des tests est celle du dépôt (`s125`), modifiée dans une copie.

## Le lot 30 : la passe de retrait (R237, 2026-12-26 : codé, éteint par défaut ; R239 NON codée ; R238 : la première lecture était fausse, corrigée au lot 31 plus bas)

**Ce que la consigne demandait.** Trois comportements, mesure d'abord : (1) la passe de retrait (3,2 % des passes vers l'arrière contre 12,8 % dans le réel, Wyscout) ; (2) le coût d'une perte dans la note (Qadv de 0,006 « presque nul ») ; (3) les passes coupées sur leur ligne par un défenseur en « ombre » ou en « cadrage », et un receveur qui vient au ballon. Le lot a trouvé le défaut de la (1) et codé R237. La (3) est un résultat négatif, gardé avec ses chiffres (`qualite/balayage/2026-12-23/lot-30-mesures.md`). **La (2) avait été classée « aucun défaut mesuré » : c'était faux** (relecture Qualité du 2026-12-26) ; le tableau de la section 2 montre lui-même que le rapport gain / coût du dernier cinquième du terrain est de 7,59 pour 75,75 dans le réel. Voir le lot 31 plus bas, qui code R238. **Une précision sur la référence :** `candidate-plus9.txt` contient déjà `r235-passe-sure` et `r236-choix-du-lob` (32 clés : les lots 19 à 29, y compris R233 et R234) ; ajouter les deux clés une seconde fois aurait doublé la liste. `candidate-plus10.txt` en est donc la copie exacte, sous le nom que la consigne lui donne.

### 1. La passe de retrait (R237) : la mesure d'abord

Programmes gardés : `specs/moteur-de-match/calculs/diagnostic_du_retrait.py` (notes du porteur), `comparer_lot_30.py`, `parts_par_tiers_wyscout.py` (le réel). Notes du porteur de la graine 3 (plus10 : `./simu match --graine 3 --lots "$L" --notes-du-porteur`, 4 457 décisions du jeu) :

| Question | Mesure | Ce que ça dit |
|---|---|---|
| L'option est-elle absente de la liste ? | une passe au sol vers un partenaire à 10 m ou plus derrière le porteur, à 25 m ou moins, est une option dans 65 % des décisions | **Non : elle est dans la liste** |
| Est-elle notée trop bas ? | sa réussite attendue (quartiles de la meilleure) : 0,65 ; 0,74 ; 0,82 ; au moins 0,70 dans 41 % des décisions, au moins 0,85 dans 7 % ; le porteur la retient dans 0,6 % des décisions | **Oui** : sous la conduite et l'attente dans la note, et rarement assez « sûre » (0,85 de R235) à cause de la pression du passeur dans R37 |
| Quand le porteur n'a qu'un pari | l'option retenue a une réussite attendue sous 0,70 dans 245 décisions (5,5 %) ; dans 79 d'entre elles (32 %), une passe de retrait d'au moins 0,70 existait | C'est le cas que R237 remplace |

Le réel par tiers de départ (`parts_par_tiers_wyscout.py`, 1 493 587 passes) : vers l'arrière 8,0 % dans le tiers défensif, 14,6 % au milieu, 15,2 % dans le tiers offensif ; le moteur de la référence : 0,1 %, 2,8 % et 6,2 %. Le comportement (recherche/tactique/02, D9 et D10) : « le premier passeur sous pression joue souvent court, en retrait ou sur le côté, à quelques mètres » ; la fiche 06 (fait 7) donne la passe en retrait vers la zone devant le but comme la plus rentable après la passe en profondeur.

**R237, la passe de retrait.** Quand l'option que R49 retient (après R234 et R235) n'est ni un tir, ni un centre, ni un dribble, ni un dégagement, et que sa réussite attendue est sous `passe_sure.pari` (0,70 : le pari de R235 ; une conduite ou une attente dont la réussite, celle du duel prévu (R166), est sous ce seuil y entre aussi : dans les notes de la graine 3, 5 conduites et aucune attente), le porteur joue la passe au sol la mieux notée vers un partenaire dont le point visé est à `retrait.recul_min` (10 m) ou plus derrière lui, à `passe_sure.longueur_max` (25 m) ou moins, et qui n'est pas elle-même un pari (réussite d'au moins `passe_sure.pari`). Sans telle passe, R49 reste. Le jeu seulement (ni remise, ni gardien), aucun tirage, R234 et R235 passent devant. Une seule valeur nouvelle : `retrait.recul_min` ; le seuil du pari et la longueur sont ceux de R235. Interrupteur `AvecPasseDeRetrait`, clé `r237-passe-de-retrait`. Le code est en tête de `src/Match.Agents.Decision/LeLot30.cs`.

### 2. Le coût d'une perte (R238) : la lecture du lot 30 était fausse (corrigée au lot 31)

La note d'une passe est `p × Q(lieu) − w × (1 − p) × Qadv(E)` (R140, R143). Elle pèse déjà la perte **selon la zone** : Qadv(E) vaut la carte de fond au but de l'équipe et le tir d'un adversaire posé en E, donc grand près de son but, petit près du but adverse. Comparé au réel (`cout_d_une_perte_wyscout.py` : la part des passes perdues dans une zone suivies d'un but adverse dans les 15 s ; la part des passes réussies arrivées dans la zone suivies d'un but de leur équipe) et à la médiane des options notées (`valeur_de_la_perte_par_zone.py`, graine 3) :

| Zone d'arrivée, vue du passeur | Q moteur | Qadv moteur | Q / Qadv moteur | Q réel | Qadv réel | Q / Qadv réel |
|---|---|---|---|---|---|---|
| 0 à 20 % (son but) | 0,0060 | 0,1565 | 0,04 | 0,0007 | 0,0134 | 0,05 |
| 20 à 40 % | 0,0104 | 0,0278 | 0,37 | 0,0019 | 0,0077 | 0,25 |
| 40 à 60 % | 0,0187 | 0,0165 | 1,13 | 0,0043 | 0,0039 | 1,10 |
| 60 à 80 % | 0,0289 | 0,0094 | 3,09 | 0,0091 | 0,0019 | 4,79 |
| 80 à 100 % (but adverse) | 0,0438 | 0,0058 | 7,59 | 0,0303 | 0,0004 | 75,75 |

Les valeurs ne se comparent pas (horizon du moteur : une à deux secondes ; réel : 15 s) ; leur **rapport** si. Le rapport gain / coût du moteur est proche de celui du réel dans les quatre premières zones (0,04 pour 0,05 ; 0,37 pour 0,25 ; 1,13 pour 1,10 ; 3,1 pour 4,8) **mais pas dans la dernière : 7,59 pour 75,75, dix fois trop bas** : le moteur pèse dix fois trop la perte de balle devant le but adverse (cause et correction : lot 31). Le Qadv de 0,006 de la consigne est la médiane des passes jouées vers l'avant. *Le lot 30 en avait conclu que « perdre le ballon coûte presque rien dans un tiers où le réel dit que c'est presque rien » : le coût du moteur y est en fait dix fois celui du réel, rapporté au gain (voir le lot 31).* L'expérience « `decision.poids_risque` de 1 à 2 » (sans code, graines 1 à 8, `lot-30-poids-risque.csv`) : passes 463 → 294 par équipe et par match, reçues 76,6 % → 68,6 %, tirs 21,4 → 17,1 ; **peser davantage la perte, partout et d'un même facteur, fait moins de passes et moins de réussies** (le porteur garde le ballon). Elle ne dit rien du dernier cinquième : elle double aussi le coût des zones déjà justes. La règle de zone est au lot 31 (R238).

### 3. Les passes coupées sur leur ligne et le receveur qui vient au ballon (R239) : résultat négatif, rien de codé

`receveur_et_interception.py` (graines 1 à 4 de plus10, 513 passes au sol interceptées, lues avec leur trame) : le ballon est touché à 0,62 de la passe en médiane (13 m du passeur pour 21 m de passe), au bout de 0,80 s ; l'adversaire est à 3,7 m du point touché au départ, le receveur à 8,2 m. Un défenseur en « ombre » ou « cadrage » qui coupe à 13 m du passeur n'est pas irréaliste en soi : R116 les place SUR la ligne (« cover shadow », recherche/tactique/08, fiche 02, D5 et D6), et « ombre » touche à 0,68 de la passe, près du receveur (6,0 m) ; « cadrage » (0,43) et « couverture » (0,48) touchent plus près du passeur. Le vrai défaut est du côté du passeur, qui joue à travers une ligne gardée une fois sur deux (lot 29) ; R235 et R237 le traitent. Les données réelles ne disent pas où le défenseur touche le ballon (la position de l'événement suivant est celle du ballon : `interceptions_wyscout.py`) : aucune distance réelle au passeur n'est mesurable. Un receveur qui vient au ballon **existe déjà** : R57 (« le receveur visé n'attend pas », Physique, `CourseAuBallon.cs`) : sa réaction est nulle pour sa passe et il part dès la frappe. À sa portée (il y serait à 8 m/s ou moins quand le ballon y passe) : 42,5 % [38,3 ; 46,8] des interceptions, 78 % de celles de l'« ombre » ; ce n'est pas la preuve qu'il pouvait les empêcher (le défenseur y est aussi), seulement qu'une règle de plus dans la Décision n'est pas ce qui manque : la course du receveur et le choix « attendre ou attaquer » de R57 sont de la Physique. Signalé à `tech-moteur-physique` et `qualite-realisme` (voir « Ce qui n'est pas fait »). La clé `r239-receveur-vient-au-ballon` n'existe pas.

### Éteint dans le jeu et pour le regarder

**Éteint dans le jeu** (vérifié le 2026-12-26, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; la configuration de référence plus10 garde ses empreintes (graines 1 à 8 : `709e.8a65.bbd2`, `ecfe.8436.5cc5`, `48b1.25fb.5730`, `acf1.546a.b618`, `0927.5ad7.9ea4`, `35e2.a201.9b51`, `a715.d930.75ef`, `31f4.cdfd.6727`, les mêmes avant et après le code du lot). Avec R237 : `4c42.f65c.f6a2`, `0e48.bbf1.d2a7`, `8caf.9215.549a`, `bb64.14a3.b585`, `4e2c.51d9.ab00`, `aca7.a560.b172`, `0215.30ab.f05e`, `c8f4.86ce.7319` (graines 1 à 8).

**Pour le regarder** (graine 1, minute 00:37 ; une minute et demie de calcul) :

```
L=$(tr -d '\n' < qualite/balayage/2026-12-23/candidate-plus10.txt); cd jeu
./simu rejouer --graine 1 --a 00:37 --lots "$L,r237-passe-de-retrait" --sans-ouvrir
```

(`Empreinte : 4c42.f65c.f6a2`, « Identique au journal enregistré : OUI » ; la première ligne se lance depuis la racine du dépôt, la seconde depuis `jeu/`). Ce qu'on doit voir : à **00:37** (pas 370) le rond 7 de A, en (−6 ; −4), rend le ballon au rond 3, 11 m derrière lui (journal : `"genre":"passe"`, `"vise":3`, `"issue":"recue"`). Dans la référence il joue au même pas une passe vers l'avant au rond 6, contrée par le 9 de B à 00:38,5 (`"issue":"contree"`). Les mêmes cas, par la ligne de commande sans R237 : `./simu rejouer --graine 1 --a 00:37 --lots "$L" --sans-ouvrir` (`Empreinte : 709e.8a65.bbd2`).

### Ce que ça donne (mesure du 2026-12-26 ; scénario `base`, graines 1 à 8, huit matchs par configuration ; données : `qualite/balayage/2026-12-23/lot-30.csv`, `lot-30-passes.csv`, `lot-30-mesures.md`)

`./simu balayage --plan lot-30 --graines 1-8 --nom lot-30` (deux configurations : plus10 et plus10 avec R237 ; 16 matchs, 7 minutes sur quatre cœurs), puis `python3 -I specs/moteur-de-match/calculs/comparer_lot_30.py csv qualite/balayage/2026-12-23/lot-30.csv` (les comptes) et `... comparer_lot_30.py passes qualite/balayage/2026-12-23/lot-30-passes.csv` (les passes, lues dans les journaux : `comparer_lot_30.py extraire`). Par équipe et par match :

| | plus10 | plus10 + R237 | Réel |
|---|---|---|---|
| Passes hors centres | 431 | 469 | 409 |
| Précision totale | 75,9 % [74,9 ; 76,9] | **78,3 % [77,4 ; 79,2]** | 84,7 % |
| Vers l'arrière : part, précision | 3,2 %, 90,1 % [85,5 ; 93,4] | **11,4 %**, 85,3 % [82,7 ; 87,5] | 12,8 %, 96,0 % |
| Latérale : part, précision | 54,4 %, 83,4 % | 53,5 %, 84,4 % | 51,5 %, 88,5 % |
| Vers l'avant : part, précision | 42,4 %, 65,2 % | 35,2 %, 66,7 % [64,9 ; 68,5] | 35,7 %, 75,3 % |
| Arrière, part par tiers (défensif, médian, offensif) | 0,1 ; 2,8 ; 6,2 % | 1,0 ; 11,5 ; 16,6 % | 8,0 ; 14,6 ; 15,2 % |
| Tiers offensif, latérale / avant | 73,3 % / 49,6 % | 70,7 % / 48,4 % | 82,6 % / 74,2 % |
| Au sol, de 15 à 30 m, plus de 30 m | 74,5 %, 49,2 % | 75,8 %, 44,6 % | 90,6 %, 85,1 % |
| Passes lobées | 12,7 % | 6,8 % | 11,1 % |
| Interceptées (part des passes) | 17,7 % | 16,7 % | au moins 5,1 % |
| Retour au passeur en moins de 2 s | 18,0 % [17,0 ; 19,1] | 16,8 % [15,9 ; 17,8] | (pas de repère) |
| Tirs | 21,4 | 12,6 | 11,5 à 14 |
| Cadrés | 7,12 | 3,62 | (pas de repère) |
| Buts | 1,81 | 1,06 | 1,3 |
| Penaltys | 0,31 | 0,12 | 0,15 |
| Corners | 2,62 | 1,12 | ~5 |
| Fautes | 10,3 | 9,0 | (voir lot 24) |
| Passes du balayage (centres compris), part reçue | 463, 76,6 % [75,7 ; 77,6] | 495, 78,6 % [77,7 ; 79,5] | 429, 83 % |

**Ce que disent ces chiffres.**

1. **R237 fait ce qu'on lui demande, sans réglage de cible** : la part de passes vers l'arrière passe de 3,2 % à 11,4 % (réel 12,8 %), et dans chaque tiers elle se rapproche du réel (milieu 2,8 → 11,5 % pour 14,6 % ; tiers offensif 6,2 → 16,6 % pour 15,2 %) ; la part vers l'avant, de 42,4 % à 35,2 % (réel 35,7 %). La seule valeur nouvelle, 10 m, est la borne de la classe de la statistique : aucune valeur n'a été tournée pour viser un de ces chiffres (une seule configuration mesurée). La précision totale monte de 2,4 points (les intervalles de Wilson à 95 % ne se recouvrent pas : 74,9 à 76,9 et 77,4 à 79,2), les retours au passeur en moins de 2 s ne montent pas (18,0 → 16,8 %).
2. **Les passes de retrait du moteur ne sont pas aussi sûres que celles du réel** : 85,3 % [82,7 ; 87,5] pour 96,0 %. Un porteur qui rend le ballon sous pression à un partenaire qui reçoit à 70 % de réussite attendue ou plus reste exposé. Le même défaut que celui du lot 29 : les passes perdues (interceptées : 17,7 % des passes pour 5,1 % au moins dans le réel). R237 n'y change presque rien (16,7 %).
3. **Effet de bord, non cherché : les tirs, les buts, les corners tombent** (21,4 → 12,6 tirs, 1,81 → 1,06 but, 2,62 → 1,12 corner). Le mécanisme se lit dans les passes : un pari vers l'avant de moins de 70 % est devenu un retrait, et les passes vers l'avant dans le tiers offensif passent de 230 à 157 (huit matchs). C'est le sens du comportement, mais au tiers offensif la part vers l'avant (12,4 % des passes de ce tiers) s'éloigne du réel (20,5 %) pendant que la part vers l'arrière s'en rapproche : le jeu fait moins de passes de pénétration. Les tirs entrent dans la fourchette réelle (11,5 à 14), les buts passent sous le réel (1,06 pour 1,3), les corners s'en éloignent (1,12 pour ~5). Huit matchs, seize équipes-matchs : à confirmer sur seize graines avant de citer ces écarts ; **signalé à `design-equilibrage` et à `qualite-realisme`**.
4. **Les écarts qui restent, hors de ce lot** : précision au sol de 15 à 30 m (75,8 % pour 90,6 %) et de plus de 30 m (44,6 % pour 85,1 %) ; précision des passes vers l'avant (66,7 % pour 75,3 %) ; tiers offensif (latérale 70,7 % pour 82,6 %, avant 48,4 % pour 74,2 %). Ils viennent des passes interceptées, 3 fois le minimum du réel : voir « Ce qui n'est pas fait ».

### Les tests

`tests/Match.Agents/TestsDuLot30.cs` (6 cas). R237 : la scène montée sur `s125` (A7 porteur en (60 ; 0), A9 figé en (85 ; 4) à 25,3 m devant lui, A8 figé en (45 ; 3) à 15,1 m derrière lui, B4 écarté, les conduites de A7 coûtées comme au lot 29 pour que les passes passent devant) : le seuil du pari est réglé entre la réussite de la passe vers A9 que A7 retient et celle du retrait vers A8, lues dans les notes ; éteinte, A7 passe à A9 ; allumée, il passe au sol à A8, les notes des options sont identiques ; ce qui l'arrête (même empreinte qu'éteinte) : la passe retenue n'est pas un pari, le retrait est lui-même un pari, il n'est pas assez derrière (`retrait.recul_min` à 20 m), il est trop loin (`passe_sure.longueur_max` à 1 m) ; `retrait.recul_min` à 0 garde le retrait ; un partenaire devant (A8 en (70 ; 3)) n'est pas un retrait : même empreinte. L'interrupteur, la clé, le plan `lot-30`, la valeur dans le fichier (10 m), une valeur négative refusée.

**Les tests lancés** (2026-12-26) : le lot 30 : **6 réussis, 0 échec** (`dotnet test tests/Tests.csproj --filter "FullyQualifiedName~TestsDuLot30"`). Avec les lots 28 et 29, le compte des réglages (`TestsDeLaPhysiqueMinimale`, `TestsDesDonneesDuMoteurAgents`, `TestsDuMoteurAgents`), l'architecture et les interdits : **285 réussis, 0 échec**. Les tests de la ligne de commande et du balayage (`Jeu.Tests.LigneDeCommande`) : **102 réussis, 0 échec** (5 min 30 s). La suite complète n'a pas été lancée (consigne). Build : 0 erreur, 0 avertissement dans le code ; les 4 avertissements xUnit des tests étaient déjà là.

### Modules touchés hors de la Décision

- État : `src/Match.Agents.Etat/InterrupteursDuLot30.cs` (nouveau).
- `src/Match.Agents/MoteurAgents.cs` (`AvecPasseDeRetrait`, donné aux deux constructions de la Décision) ; `NomsDesReglages.cs` et `donnees/reglages/agents.json` (une valeur : `retrait.recul_min` ; **317** en tout, 318 depuis le lot 31).
- `src/Commande/Balayage/Interrupteurs.cs` (la clé), `Plans.cs` (le plan `lot-30`).
- Tests retouchés pour le compte des réglages (316 → 317) : `tests/Donnees/TestsDesDonneesDuMoteurAgents.cs`, `tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`, `tests/Match.Agents/TestsDuMoteurAgents.cs`.
- Dans la Décision : `LeLot30.cs` (nouveau), une ligne dans `DecisionDesJoueurs.cs`, une dans `NotesDuPorteur.cs`. Aucun module de la Physique ni de l'affichage.
- Programmes gardés : `specs/moteur-de-match/calculs/` : `diagnostic_du_retrait.py`, `valeur_de_la_perte_par_zone.py`, `receveur_et_interception.py`, `boucles_de_passes.py`, `comparer_lot_30.py`, et pour le réel `cout_d_une_perte_wyscout.py`, `parts_par_tiers_wyscout.py`, `interceptions_wyscout.py`.

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. `retrait.recul_min` (10 m) : SANS SOURCE comme seuil (point L30-1) ; c'est la borne de la classe « arrière » de la statistique réelle, pas une mesure de ce que le joueur appelle « derrière lui ».
2. R237 réutilise `passe_sure.pari` (0,70) et `passe_sure.longueur_max` (25 m), sans source (point L29-1) : un seul seuil pour « pas de pari ».
3. R237 s'applique aussi dans le tiers offensif. Le réel y joue 20,5 % de passes vers l'avant ; le moteur 15,3 % avant la règle, 12,4 % après : défaut de portée ; la variante qui ne s'y applique pas est R240 (lot 31, codée, mesurée).
4. Garder ou non R237 éteinte : mesurée, elle donne la part de retraits du réel et +2,4 points de précision, au prix de 40 % de tirs en moins (huit graines) : à juger par `design-equilibrage`.

### Ce qui n'est pas fait

- **R239 n'est pas codée** (voir 3) : la mesure ne trouve pas de défaut qu'elle corrigerait. **R238 non plus au lot 30, à tort** : codée au lot 31.
- **Les passes interceptées** (17 % des passes, au moins 5,1 % dans le réel) restent le premier écart : la Décision n'a pas de règle manquante identifiée ; le receveur part déjà dès la frappe (R57) ; le choix « attendre ou attaquer » du receveur et le point d'accès à une passe lente sont de la Physique (`CourseAuBallon.cs`). Signalé à `tech-moteur-physique`.
- Pas mesuré sur 16 ni 200 graines : huit graines, un seul réglage (aucun balayage de seuils).
- Pas de spécification dans `specs/` ni de situation à clé `regles_allumees` : la scène des tests est celle du dépôt (`s125`), modifiée dans une copie.

## Le lot 31 : le coût d'une perte et le retrait hors du tiers offensif (R238 et R240, 2026-12-26 : codé, éteint par défaut ; mesuré : R238 corrige le rapport de la dernière zone mais ne fait pas monter les passes vers l'avant du tiers offensif ; R240 les fait monter)

**Ce que la consigne disait.** La relecture Qualité du lot 30 (`memoire/seances/2026-12-26-revue-lot-30/qualite-verificateur.md`) a relevé que la table gain / coût par zone du lot 30 montre, pour le dernier cinquième du terrain (devant le but adverse), 7,59 pour le moteur et 75,75 pour le réel, alors que le texte concluait « aucun défaut mesuré » et « suit le réel zone par zone ». Trois travaux : (1) vérifier ce chiffre ; (2) coder R238, un coût de perte dont le rapport gain / coût monte vers le but adverse comme dans le réel, et dire pourquoi le moteur est à 7,59 ; (3) coder R240, la passe de retrait de R237 limitée hors du tiers offensif. Les phrases fausses du lot 30 sont corrigées plus haut (« Le lot 30 », sections 2 et « Ce qui n'est pas fait ») et dans `LeLot30.cs`.

### 1. Le chiffre de la dernière zone, vérifié

Refait le 2026-12-26, du début : le réel avec `python3 -I specs/moteur-de-match/calculs/cout_d_une_perte_wyscout.py /tmp/wyscout` (gardé : `qualite/balayage/2026-12-23/lot-31-reel-cout-d-une-perte.csv`), le moteur avec `./simu match --graine 3 --lots "$L" --notes-du-porteur` (`L` : `candidate-plus10.txt`) puis `python3 -I specs/moteur-de-match/calculs/valeur_de_la_perte_par_zone.py --csv ... match-3.decisions.jsonl` (gardé : `lot-31-perte-par-zone-plus10-graine3.csv`). Les deux tables du lot 30 se retrouvent à l'identique. Dernière zone, 80 à 100 % : Q du moteur 0,0438, Qadv du moteur 0,0058, rapport **7,59** ; réel : 3,03 % de buts après une passe réussie arrivée là, 0,04 % [0,03 ; 0,06] de buts adverses dans les 15 s après une passe perdue là (50 425 passes perdues), rapport **75,75**, de 50 à 101 avec l'intervalle du dénominateur. **Le moteur pèse la perte dix fois trop, rapporté au gain, dans le dernier cinquième** : le lot 30 s'est trompé en concluant à l'absence de défaut.

### 2. Pourquoi : un plancher de 0,005 dans le coût d'une perte

Le coût d'une perte est Qadv(E) = max(Badv(E) ; QtirAdv(E)) (R143), et Badv est la carte de fond vue de l'adversaire : `valeur.plancher` + (`menace.max` − `valeur.plancher`) × part². Le plancher (0,005) est la valeur minimale d'un lieu, posée pour qu'aucun lieu ne vaille zéro ; il n'est pas un danger. Il n'est ni un plafond ni une erreur du gain : le gain Q de cette zone (0,0438) est du bon ordre contre le réel (0,0303). C'est le coût qui ne peut pas descendre : à 80 à 100 % le Qadv médian est 0,0058, dont 0,005 de plancher ; à 60 à 80 %, 0,0094 dont 0,005. Le rapport Q / (Qadv − plancher), calculé sans code sur les mêmes notes (`valeur_de_la_perte_par_zone.py`, colonne « Q / (Qadv sans plancher) »), donne 0,04 ; 0,46 ; 1,62 ; 6,65 ; 57,0 pour 0,05 ; 0,25 ; 1,10 ; 4,8 ; 75,75 dans le réel : l'ordre de grandeur de chaque zone.

### 3. Les deux règles (`src/Match.Agents.Decision/LeLot31.cs`, interrupteurs dans `InterrupteursDuLot31.cs`)

**R238, le coût d'une perte** (clé `r238-cout-d-une-perte`, `AvecCoutDUnePerte`). Le comportement reproduit : perdre le ballon devant le but adverse ne coûte presque rien (réel : 0,04 % de buts adverses dans les 15 s, 0,3 % de tirs ; Wyscout, 50 425 passes perdues dans ce cinquième) alors que le perdre devant son but coûte cher (1,34 % de buts). La règle : le coût d'une perte est la menace au-dessus du plancher de la carte de fond, Qadv(E) − `valeur.plancher`. Aucune valeur nouvelle. Le changement est dans `ValeurDeLaPerte` (`ValeurDuJeu.cs`), donc il vaut pour toutes les notes qui lisent Qadv (passes, conduites, tir, centre, réception disputée, valeur de la possession) ; le gain Q, qui lit lui-même la perte du lieu, peut monter un peu (0,0438 → 0,0470 dans la dernière zone). Sans R140 à R148 (aucune perte lue), la règle ne change rien.

**R240, le retrait hors du tiers offensif** (clé `r240-retrait-hors-tiers-offensif`, `AvecRetraitHorsTiersOffensif`). R237 retire des passes vers l'avant du tiers offensif, où le réel en joue 20,5 % (le moteur 15,3 % avant R237, 12,4 % après). R240 est R237 qui ne s'applique pas quand l'abscisse du porteur, vue de son but, atteint `retrait.tiers_offensif_depuis` (0,66667, les deux tiers de la longueur : le tiers de la statistique réelle, `parts_par_tiers_wyscout.py`). R240 allumée, R237 l'est ou non (même empreinte : la limite compte) ; la configuration mesurée la met à la place de R237. Une valeur nouvelle, SANS SOURCE comme seuil (point L31-1).

### 4. Éteint dans le jeu, et pour le regarder

**Éteint dans le jeu** (vérifié le 2026-12-26, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; la référence plus11 garde ses empreintes (graines 1 à 8 : `4c42.f65c.f6a2`, `0e48.bbf1.d2a7`, `8caf.9215.549a`, `bb64.14a3.b585`, `4e2c.51d9.ab00`, `aca7.a560.b172`, `0215.30ab.f05e`, `c8f4.86ce.7319`). Avec R238 (graines 1 à 8) : `b096.9def.0dbb`, `b716.04f9.1ae5`, `c7e8.044b.4cdd`, `720d.96ac.2ae7`, `eed1.692f.1e24`, `70e9.61ae.16b4`, `1eb7.7cdc.2bd3`, `1679.2c1b.d12b`. Avec R238 et R240 à la place de R237 : `2d07.0547.38be`, `74ff.f27c.e5f9`, `669f.7c59.b035`, `fa5b.e16c.ca92`, `d2a6.8733.3b8b`, `56e9.5948.baf5`, `8369.6556.0fac`, `b0e9.1c6b.a6e2`. Avec R240 seule à la place de R237 : `2ecf.2ac3.ed45`, `a774.437d.14e5`, `83ab.df5b.ee50`, `9eee.8d91.59ea`, `e067.6d23.e030`, `eaf4.e095.8bf2`, `548f.478c.3018`, `4233.6fef.2377`.

**Pour le regarder.** R238, graine 1, minute **00:11** (pas 111) :

```
L=$(tr -d '\n' < qualite/balayage/2026-12-23/candidate-plus11.txt); cd jeu
./simu rejouer --graine 1 --a 00:11 --lots "$L,r238-cout-d-une-perte" --sans-ouvrir
```

(`Empreinte du match rejoué : b096.9def.0dbb` ; la première ligne se lance depuis la racine du dépôt, la seconde depuis `jeu/` ; la ligne « Identique au journal enregistré » dit OUI si le dernier match joué de la graine 1 est celui de la même liste, NON sinon : l'empreinte, elle, ne change pas). Ce qu'on doit voir : le rond 11 de A, en (−0,3 ; 3,4), joue au pas 111 une passe au sol au rond 9, reçue (journal : `"genre":"passe"`, `"vise":9`, `"issue":"recue"`) ; sans R238, au pas 111 il garde le ballon (la ligne du journal est une conduite terminée) et sa passe vers le 9, au pas 126, est interceptée (`"issue":"interceptee"`).

R240, graine 1, minute **02:32** (pas 1522), la seule différence entre plus11 et plus11 avec R240 est le tiers offensif :

```
./simu rejouer --graine 1 --a 02:32 --lots "$L,r240-retrait-hors-tiers-offensif" --sans-ouvrir
```

(`Empreinte du match rejoué : 2ecf.2ac3.ed45`). Ce qu'on doit voir : le rond A en (28,4 ; −11,0), à 77 % de la longueur du terrain depuis son but, joue au pas 1522 une passe au sol vers le rond 10, reçue (journal : `"vise":10`, `"issue":"recue"` ; le contrôle du 10 est raté au pas 1529) ; avec R237 seule, au même pas, il rend le ballon au rond 3, 17 m derrière lui. Pour les notes : `./simu match --graine 1 --lots "$L,r240-retrait-hors-tiers-offensif" --notes-du-porteur`, puis la décision du pas 1522 de `sorties/matchs/match-1.decisions.jsonl`.

### 5. Ce que ça donne (mesure du 2026-12-26 ; scénario `base`, graines 1 à 8, huit matchs par configuration ; données : `qualite/balayage/2026-12-23/lot-31.csv` (comptes), `lot-31-passes.csv` (une ligne par passe du jeu), `lot-31-tableaux.md` (tableaux complets, par direction, par tiers et par longueur))

`./simu balayage --plan lot-31 --graines 1-8 --nom lot-31` (quatre configurations, 32 matchs, 14,9 minutes sur quatre cœurs) ; les journaux de chaque configuration : `./simu match --graine N --lots <liste>` (graines 1 à 8, copiés ailleurs), puis `python3 -I specs/moteur-de-match/calculs/comparer_lot_30.py extraire "<nom>=<dossier>" qualite/balayage/2026-12-23/lot-31-passes.csv` ; `python3 -I specs/moteur-de-match/calculs/comparer_lot_31.py resume qualite/balayage/2026-12-23/lot-31-passes.csv qualite/balayage/2026-12-23/lot-31.csv`. Le sens d'attaque est lu dans `debut_de_periode`. Par équipe et par match :

| | plus11 | + R238 | R238 et R240 (à la place de R237) | R240 (à la place de R237) | Réel |
|---|---|---|---|---|---|
| Passes hors centres | 469 | **562** | 561 | 455 | 409 |
| Précision totale | 78,3 % [77,4 ; 79,2] | 79,7 % [78,8 ; 80,5] | 80,2 % [79,3 ; 81,0] | 78,2 % [77,2 ; 79,1] | 84,7 % |
| Avant : part, précision | 35,2 %, 66,7 % | 36,4 %, 68,5 % | 36,0 %, 69,2 % | 35,9 %, 67,9 % | 35,7 %, 75,3 % |
| Latérale : part, précision | 53,5 %, 84,4 % | 52,1 %, 85,7 % | 53,1 %, 85,8 % | 54,7 %, 83,1 % | 51,5 %, 88,5 % |
| Arrière : part, précision | 11,4 %, 85,3 % | 11,4 %, 87,9 % | 10,9 %, 89,0 % | 9,4 %, 88,6 % | 12,8 %, 96,0 % |
| Tiers offensif : part des passes vers l'arrière / latérales / vers l'avant | 16,6 / 70,9 / **12,4 %** | 17,5 / 71,4 / **11,1 %** | 10,0 / 74,0 / **16,0 %** | 6,8 / 76,6 / **16,7 %** | 15,2 / 64,2 / 20,5 % |
| Tiers offensif, passes vers l'avant : nombre, précision | 157, 48,4 % [40,7 ; 56,2] | 129, 46,5 % [38,1 ; 55,1] | 191, 47,1 % [40,2 ; 54,2] | 231, 55,4 % [49,0 ; 61,7] | 74,2 % |
| Tiers offensif, latérales : nombre, précision | 895, 70,7 % | 833, 73,5 % | 885, 73,7 % | 1 061, 69,6 % | 82,6 % |
| Interceptées (part des passes) | 16,7 % | 15,4 % | 15,6 % | 16,8 % | au moins 5,1 % |
| Tirs | 12,62 | 13,56 | 15,50 | 14,75 | 11,5 à 14 |
| Cadrés | 3,62 | 4,62 | 4,44 | 4,62 | (pas de repère) |
| Buts | 1,06 | 1,81 | 1,31 | 1,62 | 1,3 |
| Penaltys | 0,12 | 0,38 | 0,44 | 0,75 | 0,15 |
| Corners | 1,12 | 1,44 | 1,81 | 1,44 | ~5 |
| Fautes | 9,00 | 8,31 | 7,31 | 9,75 | (voir lot 24) |

La même table, avec le coût d'une perte par zone du moteur (graine 3, plus10, `lot-31-perte-par-zone-plus10-graine3.csv` et `lot-31-perte-par-zone-plus10-r238-graine3.csv`) :

| Zone d'arrivée | Q / Qadv, moteur sans R238 | Q / (Qadv sans plancher), même mesure | Q / Qadv, moteur avec R238 | Q / Qadv, réel |
|---|---|---|---|---|
| 0 à 20 % (son but) | 0,04 | 0,04 | 0,04 | 0,05 |
| 20 à 40 % | 0,37 | 0,46 | 0,47 | 0,25 |
| 40 à 60 % | 1,13 | 1,62 | 1,67 | 1,10 |
| 60 à 80 % | 3,09 | 6,65 | 6,58 | 4,79 |
| 80 à 100 % (but adverse) | **7,59** | 57,0 | **61,8** | **75,75** (de 50 à 101) |

**Ce que disent ces chiffres.**

1. **R238 fait ce qu'on lui demande sur le rapport** : il passe de 7,59 à 61,8 dans la dernière zone (réel 75,75, de 50 à 101 avec l'intervalle ; **le 61,8 est une mesure sur un seul match, la graine 3, le rapport de deux médianes sur 1 340 options de cette zone : `lot-31-perte-par-zone-plus10-r238-graine3.csv` ne garde que les médianes, aucun intervalle n'est donné pour le moteur, et 61,8 se situe dans l'intervalle du réel sans qu'on puisse dire de combien il s'en approche**) et reste dans l'ordre de grandeur des quatre autres (0,04 ; 0,47 ; 1,67 ; 6,58 pour 0,05 ; 0,25 ; 1,10 ; 4,79). C'est un écart d'une même loi, pas d'un tour de réglage : une seule valeur retirée, le plancher du fichier.
2. **R238 ne fait pas ce qu'on espérait des passes vers l'avant du tiers offensif.** La consigne y voyait la cause probable du manque de passes de ce tiers. Mesuré : les passes vers l'avant du tiers offensif passent de 157 à 129 (part de 12,4 % à 11,1 %, réel 20,5 %), leur précision de 48,4 % à 46,5 %. Les passes totales montent de 469 à 562 (+20 %) : retirer 0,005 du coût touche toutes les zones, et les passes (qui peuvent être perdues) gagnent sur les conduites (qui ne le sont pas) partout, pas seulement devant le but. La précision totale monte de 1,4 point, intervalles qui se touchent à peine (78,8 à 79,2). **L'hypothèse « le coût d'une perte dans la dernière zone est la cause du manque de passes d'avant du tiers offensif » est réfutée sur ces huit matchs.**
3. **Ce qui prend la place des passes, dans les notes du porteur** (graines 3 et 5, plus11, `diagnostic_du_tiers_offensif.py`, gardé : `lot-31-tiers-offensif-graines-3-et-5.md`) : dans le tiers offensif, sur 1 183 décisions du jeu, 312 sont une temporisation (26 %), 421 une conduite (36 %), 46 un tir, 48 une passe au sol vers l'avant ; avec R238 : 328 temporisations sur 1 132. Quand une passe vers l'avant d'au moins 70 % de réussite attendue existe (132 décisions), le porteur en joue une dans 20 % des cas (27) ; avec R238 dans 28 % (42 sur 150). **Le premier suspect est donc la temporisation devant le but (R144) et la conduite, pas le coût d'une perte** : non codé, signalé à `qualite-realisme` et à `design-equilibrage`.
4. **R240 fait ce qu'on lui demande dans le tiers offensif** : la part des passes vers l'avant de ce tiers monte de 12,4 % à 16,7 % (R240 à la place de R237) ou 16,0 % (avec R238), réel 20,5 % ; le nombre de ces passes de 157 à 231 ou 191 ; la précision de ces passes ne baisse pas (55,4 % [49,0 ; 61,7] contre 48,4 % [40,7 ; 56,2] : intervalles qui se recouvrent). Le prix : la part de retraits de ce tiers tombe à 6,8 % ou 10,0 % (réel 15,2 %) et la part de latérales monte à 76,6 % ou 74,0 % (réel 64,2 %). La part de retraits de l'ensemble du terrain : 9,4 % et 10,9 % (R237 : 11,4 %, réel 12,8 %).
5. **Tirs, buts, penaltys, corners** : les tirs remontent de 12,62 à 14,75 (R240) ou 15,50 (R238 et R240), un peu au-dessus de la fourchette réelle (11,5 à 14) ; les buts à 1,62 et 1,31 (réel 1,3) ; les penaltys à 0,75 et 0,44 (réel 0,15) ; les corners restent à 1,44 et 1,81 (réel ~5). Huit matchs, seize équipes-matchs : 12 penaltys contre 2 ne se départagent pas du bruit (le lot 29 donnait déjà des écarts de ce genre) ; à confirmer sur seize graines avant de les citer. Signalé à `design-equilibrage` et à `qualite-realisme`.
6. **Signal hors lot** : la part des passes par tiers de départ du moteur (9 % dans le tiers défensif, 74 % au milieu, 17 % dans le tiers offensif pour 30 %, 50 %, 20 % dans le réel, `lot-31-tableaux.md`) : le jeu se joue au milieu du terrain. Non cherché ; signalé à `qualite-realisme`.

**Retour d'expérience.** (a) Une table se lit par sa pire cellule : le lot 30 concluait « suit le réel » avec une dernière ligne à 7,59 pour 75,75 sous les yeux. (b) Un défaut réel corrigé n'est pas forcément la cause du symptôme qu'on lui prête : R238 corrige le rapport de la dernière zone et ne fait pas monter une seule passe d'avant du tiers offensif ; il fallait le mesurer avant de l'annoncer, et le diagnostic sur les notes du porteur (la temporisation, 26 % des décisions de ce tiers) a donné le suspect suivant à moindre coût. (c) Le rapport de deux petites probabilités est instable : donner l'intervalle du dénominateur (de 50 à 101), pas un seul chiffre. (d) Retirer une constante du coût déplace toutes les zones : un effet attendu dans une zone se mesure aussi sur le total (passes +20 %).

### Les tests

`tests/Match.Agents/TestsDuLot31.cs` (10 cas). R238 : la scène de `s125` du lot 30 avec R140 à R148 allumées (sans elles, aucune perte n'est lue) ; pour chaque option notée de la première décision de A7, la valeur de la perte allumée vaut celle d'éteinte moins `valeur.plancher` (au douzième chiffre), la liste des options et leur réussite sont identiques, Q ne baisse pas, la note d'une passe qui peut être perdue monte ; sans R140 à R148, même empreinte qu'éteinte. R240 : A7 en (60 ; 0), hors du tiers offensif : le retrait vers A8 comme R237 (même empreinte), notes des options identiques ; A7 en (71 ; 0), dans le tiers offensif (seuil du pari réglé entre les deux réussites lues dans les notes, temporisation rendue coûteuse pour que la passe vers A9 passe devant) : R237 rend le ballon à A8, R240 ne le fait pas (même empreinte qu'éteinte), R237 et R240 ensemble non plus ; `retrait.tiers_offensif_depuis` à 1 : A7 en (71 ; 0) rend le ballon, à 0,5 : A7 en (60 ; 0) ne le rend plus. Les interrupteurs, les deux clés, le plan `lot-31`, la valeur dans le fichier (0,66667), trois valeurs refusées (0, −0,5, 1,5).

**Les tests lancés** (2026-12-26) : le lot 31 (10 cas) : **10 réussis, 0 échec** (`dotnet test tests/Tests.csproj --filter "FullyQualifiedName~TestsDuLot31"`). Avec les lots 28 à 30, le compte des réglages (`TestsDeLaPhysiqueMinimale`, `TestsDesDonneesDuMoteurAgents`, `TestsDuMoteurAgents`) et l'architecture : **297 réussis, 0 échec** ; les interdits (`TestsDesInterdits`, `TestsDArchitecture`) : 159 réussis ; les outils de balayage (`TestsDesOutilsDeBalayage`) : 9 réussis. La suite complète n'a pas été lancée (consigne). Build : 0 erreur, 0 avertissement dans le code ; les 4 avertissements xUnit des tests étaient déjà là.

### Modules touchés hors de la Décision

- État : `src/Match.Agents.Etat/InterrupteursDuLot31.cs` (nouveau).
- `src/Match.Agents/MoteurAgents.cs` (`AvecCoutDUnePerte`, `AvecRetraitHorsTiersOffensif`, donnés aux deux constructions de la Décision) ; `NomsDesReglages.cs` et `donnees/reglages/agents.json` (une valeur : `retrait.tiers_offensif_depuis` ; **318** en tout).
- `src/Commande/Balayage/Interrupteurs.cs` (les deux clés), `Plans.cs` (le plan `lot-31`).
- Tests retouchés pour le compte des réglages (317 → 318) : `tests/Donnees/TestsDesDonneesDuMoteurAgents.cs`, `tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`, `tests/Match.Agents/TestsDuMoteurAgents.cs`.
- Dans la Décision : `LeLot31.cs` (nouveau), `ValeurDuJeu.cs` (`ValeurDeLaPerte` : un appel à `ValeurBruteDeLaPerte`, l'ancien corps), `LeLot30.cs` (la porte de R240 et deux phrases corrigées), une ligne dans `DecisionDesJoueurs.cs`. Aucun module de la Physique ni de l'affichage.
- Programmes gardés : `specs/moteur-de-match/calculs/` : `valeur_de_la_perte_par_zone.py` (colonnes « part de Qadv au plancher », « Q / (Qadv sans plancher) », option `--csv`), `comparer_lot_31.py`, `diagnostic_du_tiers_offensif.py`.

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. R238 lit le plancher de la carte de fond (0,005) comme une valeur de repère et non comme un danger : le doc de conception ne le dit pas. Le plancher sert aussi de valeur minimale d'un lieu pour le gain ; seul le coût d'une perte le perd.
2. `retrait.tiers_offensif_depuis` (0,66667) : SANS SOURCE comme seuil (point L31-1), la borne du tiers offensif de la statistique réelle.
3. L'horizon de Qadv (une à deux secondes) n'est pas celui du réel (15 s) : seul le rapport gain / coût d'une zone à l'autre se compare ; le réel de la dernière zone repose sur une vingtaine de buts (0,04 % de 50 425 passes) : intervalle large.
4. Garder ou non R238 et R240 éteintes : mesurées, R238 donne des rapports par zone du réel mais 20 % de passes de plus et aucune passe d'avant de plus dans le tiers offensif ; R240 donne la part d'avant du tiers offensif qui se rapproche du réel (16,7 % pour 20,5 %) au prix des retraits du tiers (6,8 % pour 15,2 %) ; le jeu les garde éteintes tant que `design-equilibrage` n'a pas jugé l'ensemble.

### Ce qui n'est pas fait

- **Les passes vers l'avant du tiers offensif** restent à 16 % pour 20,5 % avec 55 % de précision pour 74 % : le suspect est la temporisation devant le but (26 % des décisions de ce tiers) et la conduite ; non codé (un comportement vient du vrai football avec une source : à chercher avant de coder).
- Les passes perdues sur leur ligne (interceptées : 15 à 17 % des passes, réel au moins 5,1 %) : voir « Le lot 30 », rien de plus ici.
- Pas mesuré sur 16 ni 200 graines : huit graines, une seule valeur de seuil par règle, aucun balayage de seuils.
- Pas de spécification dans `specs/` ni de situation à clé `regles_allumees` : la scène des tests est celle du dépôt (`s125`), modifiée dans une copie.

## Le lot 32 : la retenue du défenseur proche (R241, 2026-12-26 : codé, éteint par défaut ; le réétalonnage de `faute.part_retard` seul est mesuré et ne marche pas)

**Ce que la consigne disait.** Les fautes étaient étalonnées au lot 24 (12,0 par équipe et par match), puis `faute.part_retard` est passé à 0,45 (calibrage 12) quand le moteur lançait 44 tacles ; le lot 25 (R228) les a ramenés à 16,5, et les fautes sont tombées à 8,0 (plus11, 16 graines neuves, `qualite/balayage/2026-12-23/plus11-16.csv` : fautes 8,03 pour 11 à 13, jaunes 1,25 pour 1,6 à 2,4, rouges 0,00 pour ~0,1, penaltys 0,22 pour 0,15). Trois travaux : (1) dire d'où viennent les fautes aujourd'hui et lesquelles manquent ; (2) corriger au plus simple, par `faute.part_retard` seulement si le diagnostic le montre ; (3) dire clairement si c'est un réétalonnage (réglage seul) ou une règle nouvelle (interrupteur éteint). **Réponse : c'est une règle nouvelle, R241, éteinte par défaut ; aucun réglage existant n'est changé.**

### 1. Le diagnostic (graines 1 à 4, configuration plus11, par équipe et par match ; données : `qualite/balayage/2026-12-23/lot-32-diagnostic-plus11-graines-1-a-4.csv`, lu par `specs/moteur-de-match/calculs/diagnostic_des_fautes.py`)

| Question | Mesure | Ce que ça dit |
|---|---|---|
| D'où viennent les 8,88 fautes ? | tacle en retard sifflé (R226) **6,50** (52 sur 71) ; tacle (R82) 1,25 ; duel aérien (R173) 0,88 ; dribble seul (R172) 0,25 ; contact sans tacle ni duel : **0** | 73 % des fautes sont des tacles en retard ; il n'existe aucune faute de contact sans tacle (retenir, charger, pousser) |
| Combien de tacles en retard ? | 90 lancés sur les 4 matchs (11,25 par équipe et par match), 52 sifflés : 58 % | la chance (0,55 de face, 0,60 de dos) est déjà au plafond `faute.max` (0,6) ; la ligne « Tacles sans objet (R114) » de `./simu match` compte tous les tacles en retard, sifflés ou non |
| Quelle part des tacles finit en faute ? | 62 fautes sur 157 tacles lancés (119 « tentés » + 38 en retard non sifflés) : **40 %** ; hors tacles en retard : 10 sur 67 (15 %) | le réel : 17,4 % des tacles sont des fautes (`recherche/tactique/13`, F3) : le tacle ordinaire est au réel, le tacle en retard double le total |
| Fautes de tacle par équipe | 7,75 (6,50 + 1,25) | environ 3 dans le réel si les 15 à 18 tacles de la fiche 03 et les 17,4 % de la fiche 13 se combinent (à vérifier) : **le moteur a déjà deux fois et demie trop de fautes de tacle, et presque aucune faute de contact** |
| Combien de tacles ? | 14,88 « tentés » (fautes en retard comprises) ; sur 16 graines : 14,94 tentés, 5,53 gagnés (`plus11-16.csv`) | les tacles propres (gagnés ou perdus sans faute) sont environ 7 par équipe (57 sur 8 équipes-matchs) pour 15 à 18 dans le réel, gagnés 60 % |
| Fautes dans la surface, penaltys | 0 sur 71 dans les 4 journaux ; sur 16 graines : penaltys 0,22 (7 sur 32 équipes-matchs) | R226 (surface × 0,2) tient ; rien à corriger |
| Cartons | jaunes 0,88 (7), rouges 0 | ils suivent les fautes |

**Ce que la fiche 03 ne dit pas.** `recherche/statistiques/03-duels-fautes-tacles.md` (75 lignes, relue en entier) ne ventile pas les fautes : ni bras, ni maillot, ni faute sur le porteur de dos, ni faute tactique. Les seuls chiffres par manière sont `recherche/tactique/13` (17,4 % des tacles sont des fautes, de 10,3 à 35,4 % selon la manière ; 13,6 à 20,7 % des penaltys sont des mains) et la question (v) du chantier 5 (fautes tactiques : part, zones, phase), restée sans réponse (`specs/moteur-de-match/10-chantier-5-contacts-et-duels.md`, section 12). Les fautes manquantes sont donc connues par leur absence (zéro faute sans tacle), pas par leur fréquence.

**Le réétalonnage de `faute.part_retard` ne marche pas seul** (graines 1 à 8, plus11 ; `qualite/balayage/2026-12-23/lot-32-retard.csv`, lu par `resume_du_lot_32.py`) :

| `faute.part_retard` ; `faute.max` | Fautes | Jaunes | Penaltys | Fautes dans la surface (colonne du balayage) |
|---|---|---|---|---|
| 0,45 ; 0,6 (le fichier) | 9,00 [7,80 ; 10,20] | 1,06 | 0,12 | 0,50 |
| 0,60 ; 0,6 | 9,25 [8,29 ; 10,21] | 1,25 | 0,38 | 0,62 |
| 0,75 ; 0,6 | 9,25 (**les mêmes 8 matchs, bit pour bit** : 0,6 et 0,75 donnent les mêmes empreintes) | 1,25 | 0,38 | 0,62 |
| 0,75 ; 0,9 | 11,19 [9,75 ; 12,62] | 1,62 | 0,25 | 0,75 |

La chance d'un tacle en retard est `borner(base + part_retard + …)` : 0,10 + 0,45 = 0,55 de face, 0,60 de dos (0,70 ramené à `faute.max`). Passer `part_retard` à 0,6 puis 0,75 ne change presque rien tant que le plafond de 0,6 tient. Avec le plafond relevé à 0,9, les fautes arrivent à 11,2 : **c'est un réétalonnage de deux réglages (réglage seul, pas de règle), il atteint le nombre mais aggrave la composition** : la plupart des fautes seraient des tacles en retard (estimation : 8,5 par équipe sur 11,2, soit 76 %, non mesurée par origine pour ce réglage, aucun CSV ne la garde ; 3 fautes de tacle dans le réel). Non retenu ici ; mesuré et laissé à `design-equilibrage` (voir « À valider »).

### 2. La règle (`src/Match.Agents.Physique/LaRetenue.cs`, interrupteur dans `InterrupteursDuLot32.cs`)

**R241, la retenue du défenseur proche** (clé `r241-retenue`, `AvecRetenue`). Le comportement reproduit : un défenseur collé au porteur le retient (maillot, bras, charge, pied), sans tacler. À chaque pas où un joueur de champ tient le ballon, après les duels au sol et avant son geste : l'adversaire de champ le plus proche, s'il est à `retenue.portee` (1,5 m) ou moins, retient le porteur avec la chance `retenue.taux` (0,012 par seconde, soit 0,0012 par pas) × `retenue.facteur_dos` (2,5) si le défenseur est dans son dos × `faute.coefficient_surface` (0,2) dans la surface du fautif ; un tirage du flux « arbitre » par pas où un défenseur est à portée. Sous la chance : faute (ligne « faute » avec le champ `"retenue":true`), ballon mort, coup franc. Ni le porteur qui frappe à ce pas, ni celui qui vient de disputer un duel à ce pas, ni le gardien, ni un défenseur éliminé (R84) ne sont concernés.

**Le carton (R210).** Premier essai : toute retenue de dos reçoit le cas « par derrière » : 3,2 jaunes (réel 1,6 à 2,4 ; `lot-32-premier-essai-avec-jaune-par-derriere.csv`). Deuxième essai : aucun carton de dos : 1,0 (`lot-32-taux-avec-jaune-conditionnel-absent.csv`). Retenu : le cas « par derrière » (celui d'un tacle par derrière) ne s'applique à une retenue que si le défenseur est dans le dos d'un porteur qui court à `retenue.vitesse_lancee` (4,5 m/s) ou plus : il arrête une course ; l'attaque prometteuse et l'occasion nette restent jugées comme pour toute faute. Sur 35 retenues des graines 1 à 4 : 22 de dos, 7 avec un jaune (`lot-32-retenues-graines-1-a-4.csv`, `retenues_du_lot_32.py`).

Les quatre valeurs sont **SANS SOURCE** (points L32-1 à L32-4) : la recherche du studio ne donne ni la part des fautes qui sont des retenues, ni la portée d'une retenue. Le nombre d'occasions est mesuré : un adversaire de champ est à 1,5 m ou moins du porteur pendant 25 % de ses pas (20 624 sur 82 713, `lot-32-exposition-plus11-graines-1-a-4.txt`, `exposition_du_porteur.py`). **Deux limites notées pour les points L32-1 et L32-4** (relecture Qualité) : (L32-1) la retenue du rejeu de la graine 2 (54:53) se joue au bord de la portée, le défenseur à 1,49 m pour 1,5 m, à côté et un peu derrière la direction de course : la portée d'une retenue est une valeur de départ, pas une mesure, et le bord compte comme une retenue ; (L32-4) le « de dos » du carton vient de l'angle du duel (R83, le défenseur est derrière la direction du porteur), pas de sa position sur le terrain : un jaune « par derrière » pour une retenue latérale est généreux, et c'est pour cela que le seuil de vitesse (4,5 m/s) existe.

### 3. Éteint dans le jeu, et pour le regarder

**Éteint dans le jeu** (vérifié le 2026-12-26, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; la configuration plus11 garde ses empreintes (graines 1 à 8 : `4c42.f65c.f6a2`, `0e48.bbf1.d2a7`, `8caf.9215.549a`, `bb64.14a3.b585`, `4e2c.51d9.ab00`, `aca7.a560.b172`, `0215.30ab.f05e`, `c8f4.86ce.7319`, les mêmes que dans `lot-31.csv`). Avec R241 (plus11 et `r241-retenue`, graines 1 à 8) : `91b6.a358.c8f7`, `e0b7.8baa.8c81`, `81e9.134e.101c`, `008e.2b7d.7984`, `5bf0.1df1.5694`, `0c40.b6be.5b4b`, `5cec.6049.7c15`, `a226.442c.e316`. La liste « plus11 et R241 » est dans `qualite/balayage/2026-12-23/candidate-plus12.txt`.

**Pour le regarder** : graine 2, minute **54:53** (pas 32930), deuxième période :

```
L=$(tr -d '\n' < qualite/balayage/2026-12-23/candidate-plus12.txt); cd jeu
./simu rejouer --graine 2 --a 54:53 --lots "$L" --sans-ouvrir
```

(`Empreinte : e0b7.8baa.8c81` ; la première ligne se lance depuis la racine du dépôt, la seconde depuis `jeu/` ; « Identique au journal enregistré : OUI » si le dernier match joué de la graine 2 est celui de la même liste). Ce qu'on doit voir : le rond 7 (A), derrière le carré 11 (B) qui court à 5,7 m/s, à 31 m du but des ronds, le retient par derrière : dans le journal, au pas 32930, `"genre":"faute"` avec `"retenue":true` et `"victime":11`, `"genre":"carton"` jaune, motif `par_derriere`, puis `"genre":"ballon_mort"` ; coup franc pour les carrés. Autres retenues : `lot-32-retenues-graines-1-a-4.csv` (graine, pas, fautif, victime, vitesse du porteur, de dos, distance au but, carton) ; le pas divisé par 10 donne la seconde (minute = seconde ÷ 60).

### 4. Ce que ça donne (mesure du 2026-12-26 ; scénario `base`, par équipe et par match, intervalle à 95 % de la moyenne ; `./simu balayage --plan lot-32 --graines 1-8 --nom lot-32`, puis `--graines 9-16 --nom lot-32-graines-9-16` : 32 matchs, 11 minutes chacun sur quatre cœurs ; `python3 -I specs/moteur-de-match/calculs/resume_du_lot_32.py qualite/balayage/2026-12-23/lot-32.csv qualite/balayage/2026-12-23/lot-32-graines-9-16.csv`)

| | plus11, graines 1 à 8 | + R241, graines 1 à 8 (l'étalonnage) | plus11, graines 9 à 16 | + R241, graines 9 à 16 (non étalonnées) | plus11, 16 graines | + R241, 16 graines | Réel |
|---|---|---|---|---|---|---|---|
| Fautes | 9,00 [7,80 ; 10,20] | **11,31** [10,04 ; 12,58] | 7,31 [6,06 ; 8,57] | **13,06** [10,26 ; 15,87] | 8,16 [7,21 ; 9,10] | **12,19** [10,64 ; 13,74] | 11 à 13 |
| Jaunes | 1,06 | **1,94** [1,26 ; 2,62] | 1,12 | 3,06 [2,31 ; 3,81] | 1,09 [0,77 ; 1,42] | **2,50** [1,93 ; 3,07] | 1,6 à 2,4 |
| Rouges | 0,00 | 0,06 | 0,06 | 0,00 | 0,03 (1 sur 16 matchs) | 0,03 (1 sur 16) | ~0,1 |
| Penaltys | 0,12 | 0,19 | 0,31 | 0,25 | 0,22 [0,00 ; 0,44] | **0,22** [0,06 ; 0,37] | 0,15 |
| Fautes dans la surface (colonne du balayage) | 0,50 | 0,75 | 0,81 | 1,00 | 0,66 [0,35 ; 0,96] | 0,88 [0,53 ; 1,22] | (~1/80 des fautes) |
| Tirs | 12,62 | 14,50 | 14,56 | 16,25 | 13,59 [12,12 ; 15,07] | 15,38 [14,29 ; 16,46] | 11,5 à 14 |
| Buts | 1,06 | 1,56 | 1,50 | 1,75 | 1,28 | 1,66 [1,29 ; 2,02] | 1,3 |
| Passes | 494,9 | 502,3 | 495,6 | 486,3 | 495,2 | 494,3 | 429 |
| Corners | 1,12 | 1,31 | 1,56 | 1,31 | 1,34 | 1,31 | ~5 |

Les tirs, les buts, les passes et les corners de l'étalonnage et de la confirmation ne se séparent pas du bruit sauf peut-être les tirs sur 16 graines (13,6 → 15,4 ; les intervalles se recouvrent de 14,3 à 15,1) ; ils montent parce que quatre fautes de plus par équipe font quatre coups francs de plus. Les journaux des graines 1 à 4 avec R241 (`lot-32-diagnostic-r241-graines-1-a-4.csv`) : 11,5 fautes, dont 4,38 retenues (38 %), 6,12 tacles en retard, 0,38 tacles, 0,50 duels aériens, 0,12 dribble ; 1,62 jaune ; 0,25 rouge (deux sur huit équipes-matchs : le script `diagnostic_des_fautes.py` compte un « deuxième jaune » comme un rouge et comme un jaune, alors que le balayage le compte comme un jaune seulement et ne compte « rouges » que les rouges directs : sur la graine 3 avec R241, 2 rouges au script, 1 au balayage ; le 0,25 du script et le 0,03 du balayage ne sont pas comparables) ; aucun penalty ; aucune retenue à moins de 31 m du but adverse (la plus proche : 31,0 m), donc aucune dans la surface.

**Ce que disent ces chiffres.**

1. **Les fautes entrent dans la fourchette** (12,2 sur 16 graines, 11,3 sur l'étalonnage, 13,1 sur les graines neuves), **sans penaltys de plus** (0,22 contre 0,22, 7 sur 32 équipes-matchs dans les deux cas ; réel 0,15 : l'écart d'avant reste). Les fautes dans la surface (colonne du balayage, qui ne compte pas comme le script, voir le lot 24) passent de 0,66 à 0,88 : intervalles qui se recouvrent largement.
2. **Les jaunes sont au-dessus de la fourchette** (2,50 [1,93 ; 3,07] sur 16 graines pour 1,6 à 2,4 dans le réel ; 1,94 sur l'étalonnage, 3,06 sur les graines neuves) : le point `retenue.vitesse_lancee` est étalonné sur huit graines et les neuf à seize le dépassent. Non repris ici (une seule valeur essayée) ; à reprendre avec seize graines.
3. **Un rouge sur seize matchs**, comme sans R241 (0,03 par équipe pour ~0,1) : le balayage ne voit aucun rouge de plus (un rouge direct sur seize matchs, avec et sans R241 ; un deuxième jaune y est compté comme jaune). Un rouge direct vient de l'occasion nette, que la retenue n'atteint pas sur les quatre matchs lus (aucune retenue à moins de 31 m du but) : constat de quatre matchs et 35 retenues, pas une propriété de la règle (au rythme réel, 0 retenue dans la surface sur 35 est compatible, voir le point 1).
4. **La composition change** : sur les graines 1 à 4, 43 % des fautes sont sans tacle (retenues 4,38, duels aériens 0,50, dribbles 0,12 sur 11,5) contre 13 % avant (1,13 sur 8,88) ; dans le réel, environ 75 % si 17,4 % de 15 à 18 tacles sont des fautes (calcul fragile ; à vérifier). Les tacles en retard restent 6,1 par équipe sur 11,5 fautes, encore le double des fautes de tacle de la fiche 13.
5. **Une graine isole le bruit** : la graine 16 avec R241 donne 45 fautes (31 hors retenue) pour 12 sans ; la même graine n'a que 14 retenues. Les matchs divergent dès la première retenue, et le nombre de fautes d'un match varie de 10 à 25 sans R241 : huit graines ne séparent pas 0,010 de 0,014 pour `retenue.taux` (10,8 ; 11,4 ; 13,1 pour 0,008 ; 0,012 ; 0,016 : `lot-32-taux-avec-jaune-conditionnel-absent.csv`).

**Retour d'expérience.** (a) Un réglage qui ne bouge pas est peut-être au plafond : `faute.part_retard` à 0,6 et à 0,75 a donné les mêmes huit matchs, parce que `faute.max` coupait à 0,6 ; lire les bornes avant de mesurer un balayage. (b) Atteindre le nombre de fautes avec deux réglages (11,2 sans règle) cachait que les fautes restaient surtout des tacles en retard (estimation : 8,5 sur 11,2, soit 76 % ; la décomposition par origine de ce réglage n'a pas été mesurée, aucun CSV ne la garde) : décomposer le compteur par origine avant de choisir entre un réétalonnage et une règle. (c) Étalonner sur huit graines et confirmer sur huit autres : les jaunes ont dit 1,94 puis 3,06 ; un seul jeu de huit graines ne suffit pas. (d) Une règle de faute reprend les cas de carton existants : le « par derrière » d'un tacle donnait 3,2 jaunes appliqué à une retenue, et aucun carton donnait 1,0 ; la valeur retenue est une troisième voie, mesurée.

### Les tests

`tests/Match.Agents/TestsDuLot32.cs` (28 cas). R241 : la chance d'un pas (0,0012 ; 0,003 de dos) ; le défenseur à 1,4 m siffle au pas 1 (la même graine, la même faute ; ligne « faute » avec `retenue`, ballon mort), à 1,6 m rien et la même empreinte qu'éteinte (aucun tirage pris) ; la portée est un réglage (2 m, 1,2 m) ; un taux nul ; le plus proche est le fautif (B5 à 1,0 m avant B4 à 1,4 m, B4 avant B5 à égalité) ; le gardien adverse à portée ne retient pas ; le gardien porteur n'est pas retenu ; le dos (facteur 0 : rien de dos, faute de face) ; la surface (coefficient 1 : faute, 0 : rien, au milieu du terrain 0 : faute) ; le porteur qui frappe n'est pas retenu à ce pas ; le défenseur éliminé ne retient pas (faute au pas 11, quand il rejoue) ; le pas d'un duel est sans retenue (B5 retient au pas 2, non au pas 1) ; le carton : de dos sans carton à l'arrêt, jaune `par_derriere` si le seuil vaut 0, jamais de face ; le seuil du porteur lancé ; la ligne du journal ; les compteurs ; l'interrupteur, la clé, le plan, les quatre réglages dans le fichier, l'empreinte éteinte inchangée par des réglages extrêmes ; cinq valeurs refusées. Contrôle par mutation : sans le test du porteur qui frappe, du défenseur éliminé, du pas d'un duel, de la surface ou du carton, le test correspondant échoue (cinq retraits essayés un par un).

**Les tests lancés** (2026-12-26) : les lots 24, 31 et 32, les comptes de réglages (`TestsDeLaPhysiqueMinimale`, `TestsDesDonneesDuMoteurAgents`, `TestsDuMoteurAgents`), les contacts et duels (`TestsDesContactsEtDuelsChantier5`), les interdits, l'architecture et les outils de balayage : **382 cas, 381 réussis au premier passage**, le 382e (`EnteteDImmobile`, la liste des réglages non lus, à qui il manquait les quatre `retenue.*`) réussi après correction, avec les 28 du lot 32. La suite complète n'a pas été lancée (consigne). Build : 0 erreur, 0 avertissement dans le code ; les 4 avertissements xUnit des tests étaient déjà là. Dossiers `/tmp/simu-tests-*` : 0 avant, 232 après les tests, vidés.

### Modules touchés hors de la Physique

- État : `src/Match.Agents.Etat/InterrupteursDuLot32.cs` (nouveau), `LignesDesDuels.cs` (le champ `retenue` de la ligne « faute », absent des autres), `CompteursDesContactsEtDuels.cs` (le type de faute `retenue`).
- Lots : `src/Lot/RenduDuLotDifferencie.cs` (la ligne « par type » du bloc « contacts et duels » ne cite la retenue que s'il y en a eu : l'écran d'un match sans R241 reste celui d'avant).
- `src/Match.Agents/MoteurAgents.cs` (`AvecRetenue`, donné aux deux constructions de la Physique), `NomsDesReglages.cs` et `donnees/reglages/agents.json` (quatre valeurs : `retenue.portee`, `retenue.taux`, `retenue.facteur_dos`, `retenue.vitesse_lancee` ; **322** en tout).
- `src/Commande/Balayage/Interrupteurs.cs` (la clé), `Plans.cs` (le plan `lot-32`).
- Tests retouchés pour le compte des réglages (318 → 322) : `tests/Donnees/TestsDesDonneesDuMoteurAgents.cs`, `tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`, `tests/Match.Agents/TestsDuMoteurAgents.cs`.
- Dans la Physique : `LaRetenue.cs` (nouveau), une ligne dans `LeBallonJoue.cs` (l'appel, après les duels au sol), une dans `PhysiqueDuPas.cs` (les réglages), un paramètre dans `DuelsAuSol.cs` (`CommettreLaFaute`). Aucun module de la Décision.
- Programmes gardés : `specs/moteur-de-match/calculs/` : `diagnostic_des_fautes.py`, `retenues_du_lot_32.py`, `exposition_du_porteur.py`, `resume_du_lot_32.py`.

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. **Garder R241 éteinte, ou l'allumer** (liste `candidate-plus12.txt`) : elle ramène les fautes de 8,2 à 12,2 sur 16 graines sans penalty de plus, mais ajoute quatre valeurs sans source et une chance de contact qui n'est pas dans le doc de conception.
2. **Ou réétalonner `faute.part_retard` à 0,75 et `faute.max` à 0,9** (réglage seul, 11,2 fautes, 1,6 jaune sur huit graines) : plus simple, mais les fautes restent surtout des tacles en retard (estimation : 8,5 sur 11,2, soit 76 % ; non mesurée par origine, aucun CSV ne la garde). Les deux ne se cumulent pas (non mesuré : chacun ajoute des fautes à l'autre).
3. Le carton d'une retenue : « par derrière » seulement pour un porteur lancé à 4,5 m/s ou plus (point L32-4, sans source) ; le doc ne dit rien d'un carton pour une retenue.
4. Le bras (la main) et la faute tactique liée à la consigne `transition_defensive` (étape 4) ne sont pas codés : aucune source de fréquence (`recherche/tactique/13` : 13,6 à 20,7 % des penaltys sont des mains).

### Ce qui n'est pas fait

- Les fautes de main (bras) et la faute tactique de la consigne `transition_defensive` : pas de source de fréquence ; non codés.
- Les jaunes (2,50 sur 16 graines, au-dessus de la fourchette de 1,6 à 2,4) et les tirs (15,4 pour 11,5 à 14) montent un peu avec R241 : non repris.
- Pas mesuré sur 200 graines : seize graines, un seul `retenue.taux` et un seul `retenue.vitesse_lancee` gardés ; les rouges et les penaltys ne se séparent pas du bruit (1 rouge sur 16 matchs).
- Les corners restent à 1,3 pour ~5 (non cherché ici) ; le tacle gagné à 5 sur 15 (réel 60 %) non plus.
- Pas de spécification dans `specs/` ni de situation à clé `regles_allumees` : les scènes des tests sont celles du dépôt (`s153`), modifiées dans une copie.

## Le lot 33 : le ballon contré garde sa vitesse et sa direction déviée (R242, 2026-12-26 : codé, éteint par défaut ; mesuré : le mécanisme est celui du réel, l'effet sur les corners n'est pas séparé du bruit sur 16 graines)

**Ce que la consigne disait.** Les corners sont à 1,3 par équipe et par match pour 4,7 à 5,4 réels (`recherche/statistiques/05-reperes-fiche-d-arret.md`). Les diagnostics des lots 23, 27 et 28 donnaient, sur 16 corners : 9 après un arrêt repoussé, 5 après un dégagement, 2 après un centre contré, aucun après un tir contré (0 sur 40) : un tir contré est posé à l'arrêt à 3 m du contreur (R55). Dans le réel, un ballon contré change de direction et garde une grande part de sa vitesse. Trois travaux : mesurer ce que fait le ballon après un contre ; le corriger pour un tir et pour un centre ; mesurer plus12 contre plus12 + lot 33. **Réponse : une règle, R242, éteinte par défaut, clé `r242-ballon-contre-devie` ; elle reprend la géométrie de R217 (lot 16) avec une loi de collision validée, et l'étend au centre qu'un adversaire rate au contrôle.**

### 1. Le diagnostic (graines 1 à 4, configuration plus12 ; programme `specs/moteur-de-match/calculs/ballon_contre.py`, une ligne par cas dans `qualite/balayage/2026-12-23/lot-33-ballon-contre-ref-graines-1-a-4.csv`, `-r217-` et `-r242-` ; vitesse du ballon = écart de position entre deux trames × 10 ; angle = entre la direction d'avant et celle d'après)

| Question | plus12 (R55, R59) | plus12 + R217 | plus12 + R242 | Ce que ça dit |
|---|---|---|---|---|
| Tirs contrés (4 matchs, pieds et têtes au but) | 20 ; **0,0 m/s** après le contact pour 20,9 avant ; le ballon est posé à l'arrêt à 3 m du contreur | 17 ; 11,2 m/s, **0,53** de la vitesse ; 90 degrés de la direction d'avant | 11 ; 11,8 m/s, **0,68** ; 106 degrés | R55 ne garde rien ; R217 et R242 rendent la moitié de la vitesse de face (0,50 sur les cas de face du CSV) et plus à l'effleurement |
| Centres que l'adversaire rate au contrôle | 11 ; **0,30** de la vitesse (R59, `controle.vitesse_gardee`) ; 29 degrés : il repart devant lui, jamais en arrière | 17 ; 0,30 ; 27 degrés (R217 ne touche pas les centres) | 10 ; 8,3 m/s, **0,55** ; 140 degrés (les cas lus : le ballon sans prise immédiate) | le centre raté repartait au tiers de sa vitesse, dans sa direction |
| Centres contrés par une tête (R85, R111, R224) | 50 sur 61 centres contrés (82 %) : **8,0 m/s quelle que soit la vitesse d'arrivée** (15,0), 154 degrés : renvoyé d'où il vient | 46 ; 8,0 ; 140 | 36 ; 8,0 ; 153 | la tête n'est pas touchée par R242 (voir « Ce qui n'est pas fait ») |
| Corners de ces quatre matchs (`origine_des_corners.py`, fichiers `lot-33-origine-des-corners-*`) | 14 : 7 arrêts repoussés, 5 dégagements, 2 centres contrés, **0 tir contré** | 19 : 11, 7, 1, **0** | 6 : 4, 0, 1, **1** | quatre graines ne séparent rien (voir le retour d'expérience) |

**La vérification de R217** (lot 16, jamais validée comme comportement). Sa géométrie est la bonne : le tir est contré à l'entrée du cercle de `tir.rayon_contre` (0,5 m) du joueur, la normale va du joueur au point d'entrée. Sa loi de vitesse ne l'est qu'à moitié : de face, elle rend `ballon.rebond` (0,5) de la part normale, ce qui est un coefficient de restitution ; à l'effleurement, elle ne garde que 0,6 de la part tangente (`ballon.conservation_rebond`, un frottement de sol, pas de corps), et un ballon qui s'éloigne déjà du joueur garde `tir_devie.part_vitesse` (0,6) au lieu de passer sans le toucher. Son 0,6 est bien sorti en réglage (`tir_devie.part_vitesse`, lot 25, point L25-3). Aucune de ses valeurs n'a de source. R217 reste telle quelle (ses empreintes ne bougent pas) ; R242 la remplace quand elle est allumée.

### 2. La règle (`src/Match.Agents.Physique/LeBallonContre.cs`, interrupteur dans `InterrupteursDuLot33.cs`)

**R242, le ballon contré garde sa vitesse et sa direction déviée** (clé `r242-ballon-contre-devie`, `AvecBallonContreDevie`). **Le modèle** : la collision du ballon contre un corps, restitution seule. Au point de contact, le corps est une paroi de normale n (du centre du joueur vers le point de contact). Si le ballon va vers le corps (v · n < 0), sa vitesse horizontale devient v' = v − (1 + e)(v · n)n : la part normale est renvoyée multipliée par e (« coefficient de restitution » : 0, le ballon colle ; 1, il rebondit sans perte), la part tangente est gardée (un contact bref sur une paroi lisse ne l'entame pas). Si le ballon s'éloigne déjà (v · n ≥ 0), aucune impulsion : v' = v. Conséquences vérifiables : de face, le ballon repart à e fois sa vitesse en sens inverse ; à l'effleurement, il garde presque toute sa vitesse en changeant de direction ; |v'| ≤ |v| toujours (|v'|² = |v|² − (1 − e²)(v · n)²). **La valeur** : `ballon_contre.restitution` = 0,5, **SANS SOURCE (point L33-1)** : la fiche `recherche/statistiques/02-physique-du-ballon.md` (relue) ne traite que le roulement et la traînée, aucun coefficient de collision ballon-corps ; la valeur est celle du rebond vertical du ballon sur le sol dans le moteur (`ballon.rebond`, 0,5), un ordre de grandeur pour un corps plus souple qu'une plaque d'acier (rebond bien plus haut) et moins qu'une pelouse. À faire chercher par la Recherche (point 3 de « À valider »).

**Ce qu'elle touche.** (1) Le tir contré (`TirEtGardien.cs`, « Contrer ») : même point de contact que R217, ballon à la hauteur qu'il avait, vitesse v' ; en plus, un ballon qui part du cercle d'un joueur en s'en éloignant ou en le frôlant (v · n ≥ 0 au départ du pas) ne le touche pas : ce n'est plus un contre. (2) Le centre qu'un adversaire rate au contrôle (`LeBallonJoue.cs`, « Toucher » : frappe de genre « centre », contrôle raté par un joueur de l'autre équipe) : le contact est au bord du cercle de jeu du joueur (`controle.rayon`, 1 m), la normale va du joueur au ballon, et le ballon repart par la collision au lieu de `controle.vitesse_gardee` et de la déviation tirée (le tirage du contrôle est pris quand même, même flux, même ordre). Ni les passes ratées, ni le contrôle raté d'un partenaire, ni les têtes, ni le gardien ne changent. **Aucun tirage de plus.**

### 3. Éteint dans le jeu, et pour le regarder

**Éteint dans le jeu** (vérifié le 2026-12-26, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; la configuration plus12 garde ses empreintes (les 16 graines du balayage, comparées à celles de `lot-32.csv` et `lot-32-graines-9-16.csv` : identiques). Avec R242 (plus12 et `r242-ballon-contre-devie`) : graines 1 à 4 `a25c.ab5f.cde5`, `d8b4.5172.3480`, `a324.3332.02b2`, `04f3.ea62.edb2`.

**Pour le regarder** (deux minutes de calcul chacun, depuis `jeu/` ; `L` : la liste de `qualite/balayage/2026-12-23/candidate-plus12.txt`) :

```
L=$(tr -d '\n' < ../qualite/balayage/2026-12-23/candidate-plus12.txt)
./simu rejouer --graine 4 --a 04:03 --lots "$L,r242-ballon-contre-devie" --sans-ouvrir
./simu rejouer --graine 1 --a 05:14 --lots "$L,r242-ballon-contre-devie" --sans-ouvrir
```

(graine 4 : `Empreinte : 04f3.ea62.edb2` ; graine 1 : `a25c.ab5f.cde5` ; « Identique au journal enregistré : OUI » si le dernier match joué de cette graine est celui de la même liste). **Graine 4, 04:03 à 04:05** : le carré 10 de B tire du pied à 23 m/s depuis (−29,4 ; 24,2) (pas 2437) ; le rond 4 de A contre au pas 2441 près de (−38,8 ; 19,0) : le ballon n'est pas posé, il repart sur le côté à environ 18 m/s (journal : `"genre":"tir"`, `"issue":"contre"`, `"contre_par":{"equipe":"A","numero":4}`), le rond 3 de A le contrôle au pas 2445. Sans R242 (plus12), le même tir est contré par le même rond 4 au même pas 2441 et le ballon reste à l'arrêt en (−38,35 ; 22,0) du journal, jusqu'à ce qu'on le reprenne. **Graine 1, 05:14 à 05:15** : une tête au but du rond 10 de A (pas 3145, champ `"partie":"tete"`) est contrée par le carré 5 de B à 2,1 m de haut ; le ballon file vers la ligne de fond, franchit la ligne au pas 3155 (`"genre":"ballon_mort"`, issue `sortie_de_but`) : corner pour A, joué au pas 3305.

### 4. Ce que ça donne (mesure du 2026-12-26 ; scénario `base`, par équipe et par match, intervalle à 95 % de la moyenne ; `./simu balayage --plan lot-33 --graines 1-8 --nom lot-33`, puis `--graines 9-16 --nom lot-33-graines-9-16` : 48 matchs en 9,5 min chaque série ; `python3 -I specs/moteur-de-match/calculs/resume_du_lot_33.py qualite/balayage/2026-12-23/lot-33.csv qualite/balayage/2026-12-23/lot-33-graines-9-16.csv`, copie du résultat : `lot-33-resume.txt`)

| 16 graines | plus12 | plus12 + R217 | plus12 + R242 | Réel |
|---|---|---|---|---|
| Corners | 1,31 [0,91 ; 1,71] | 1,69 [1,23 ; 2,14] | **1,66** [1,03 ; 2,28] | 4,7 à 5,4 |
| Tirs contrés | 2,47 [2,03 ; 2,91] | 2,75 [2,13 ; 3,37] | 2,22 [1,63 ; 2,81] | 3,0 à 3,9 |
| Tirs | 15,38 [14,29 ; 16,46] | 14,84 [13,44 ; 16,25] | 15,38 [13,96 ; 16,79] | 11,5 à 14 |
| Buts | 1,66 [1,29 ; 2,02] | 1,50 [1,10 ; 1,90] | 1,88 [1,45 ; 2,30] | 1,3 |
| Penaltys | 0,22 [0,06 ; 0,37] | 0,22 [0,06 ; 0,37] | 0,19 [−0,03 ; 0,40] | 0,15 |
| Fautes | 12,19 [10,64 ; 13,74] | 11,44 [10,59 ; 12,29] | 12,25 [11,18 ; 13,32] | 11 à 13 |
| Passes | 494 [485 ; 503] | 489 [482 ; 496] | 505 [496 ; 514] | 429 |
| Centres reçus (par équipe ; part des centres) | 5,38 ; 23,0 % (172/747) | 5,00 ; 19,4 % (160/825) | 5,75 ; 23,7 % (184/777) | 24 à 29 % |

Huit graines seules (les deux fichiers), corners : plus12 1,31 et 1,31 ; R217 1,88 et 1,50 ; R242 1,81 et 1,50.

**Ce que disent ces chiffres.**

1. **Aucun écart n'est séparé du bruit sur 16 graines**, y compris les corners : 1,31 → 1,66 (les intervalles se recouvrent de 1,03 à 1,71). L'écart de 0,35 corner pour une erreur-type d'environ 0,38 n'est pas un résultat ; il faudrait de l'ordre de 200 graines (environ 1 h 25 de calcul par configuration sur quatre cœurs), non jouées. **Les corners restent à environ un tiers du réel** (1,7 pour 4,7 à 5,4) : le tir contré, même dévié, n'est pas le levier principal.
2. **R242 et R217 donnent les mêmes corners** (1,66 et 1,69) : de face, les deux lois rendent la moitié de la vitesse (0,5 et 0,5), et elles ne diffèrent qu'à l'effleurement. R242 a l'avantage d'une loi dont chaque terme a un sens (une seule valeur, une restitution) et d'agir aussi sur le centre.
3. **Les tirs contrés ne montent pas** (2,2 à 2,8 par équipe pour 3,0 à 3,9 réels) : le contre se décide au contact (une trajectoire à 0,5 m d'un joueur), pas à la sortie ; la règle change ce que le ballon fait après, pas le nombre de joueurs qui se mettent sur sa route. Un manque de blocs de 30 % est un défaut de placement des défenseurs devant le tireur, à `tech-moteur-ia` et à `qualite-realisme` (lot 14, « fermer le tireur », est déjà dans plus12).
4. **Le centre raté par l'adversaire est rare** : 11 cas en quatre matchs (2,75 par match) contre 50 centres contrés de la tête. R242 ne touche que les 18 % ; c'est pour cela que la part de centres reçus (23,0 → 23,7 %) ne bouge pas.
5. **Le ballon repart bien en changeant de direction** : sur les quatre graines, 106 degrés de moyenne et 0,68 de la vitesse gardée pour les tirs, contre 0,0 m/s en R55.

**Retour d'expérience.** (a) **Quatre graines ne disent rien sur les corners** : le même mécanisme a donné 5 corners après un tir contré sur ces quatre matchs dans un premier essai, puis 1 avec le code final, parce que les matchs divergent au premier contact différent (le premier essai, journaux non gardés, n'est cité qu'à ce titre). Seules les 16 graines du balayage comptent, et elles ne séparent rien. (b) **Mesurer le nombre de cas avant de coder une règle de plus** : l'idée que beaucoup de « contres » de R55 étaient des ballons qui s'éloignent du joueur (règle ajoutée à R242) ne s'est pas confirmée : aucun des 20 contreurs de la configuration plus12 n'était à 0,5 m ou moins du tireur au pas de la frappe (colonne `distance_au_tireur` de `lot-33-ballon-contre-ref-graines-1-a-4.csv` : de 0,79 m à 14,6 m) ; la règle ne sert qu'aux défenseurs qui entrent dans la trajectoire en cours de vol, elle est gardée parce que le modèle l'exige (aucune impulsion sans collision), pas parce qu'elle pèse. (c) **Deux lois qui se ressemblent de face se distinguent par un seul cas** : R217 et R242 rendent la moitié de la vitesse de face, et ne diffèrent qu'à l'effleurement ; le test le dit (`R242_GouverneEtR217_ResteCeQuElleEtait`). (d) **Une lecture de vitesse sur trames se vérifie** : un joueur qui prend le ballon au pas suivant le fait sauter à ses pieds et donne une vitesse fausse (part gardée de 1,1 pour un centre) ; le programme écarte ces cas. (e) **Le levier n'est pas ici** : sur les quatre graines, 12 des 14 corners viennent d'un arrêt repoussé (7) ou d'un dégagement (5), pas d'un contre ; le prochain lot sur les corners est le dégagement de la tête (8,0 m/s fixe, renvoyé d'où il vient) ou l'arrêt repoussé, pas le tir contré.

### Les tests

`tests/Match.Agents/TestsDuLot33.cs` (16 cas). Le modèle : de face à e = 0,5, 0 et 1 (le ballon repart à moitié, colle, rebondit), une normale non unitaire, un ballon oblique (garde sa part tangente, rend la moitié de la normale), un ballon qui s'éloigne ou frôle (vitesse inchangée), une normale nulle, et une grille de 24 × 24 × 6 cas où la vitesse ne monte jamais. Le tir contré (S17) : éteinte, le ballon est à l'arrêt ; allumée, il revient vers le tireur à la moitié de sa vitesse, la restitution est un réglage (à 1, la vitesse double ; à 0, il colle), B4 décalé de 0,45 m l'effleure (il garde sa direction, plus de vitesse) ; R242 gouverne R217 (même match avec les deux, matchs différents à l'effleurement, R217 seule garde son modèle) ; le ballon qui s'éloigne n'est pas contré. Le centre (S23 retouchée) : éteinte, 0,30 de la vitesse ; allumée, la vitesse de la formule avec la normale lue sur les trames ; une passe ratée par l'adversaire et un centre raté par un partenaire donnent le même match, allumée ou non. L'interrupteur, la clé, le plan, le réglage dans le fichier, deux valeurs refusées. **Contrôle par mutation** (essayé, un retrait à la fois) : sans la règle du ballon qui s'éloigne, sans le genre « centre » ou sans l'adversaire dans la condition du centre, le test correspondant échoue (3 sur 3).

**Les tests lancés** (2026-12-26) : le lot 33, les lots 23, 25, 31 et 32, les comptes de réglages (`TestsDeLaPhysiqueMinimale`, `TestsDesDonneesDuMoteurAgents`, `TestsDuMoteurAgents`), le tir et le gardien, l'architecture, les interdits et les outils de balayage : **498 cas, 498 réussis**. La suite complète n'a pas été lancée (consigne). Build : 0 erreur, 0 avertissement dans le code (les 4 avertissements xUnit des tests étaient déjà là). Dossiers `/tmp/simu-tests-*` : 0 avant, 208 puis 172 après les séries de tests, tous vidés.

### Modules touchés hors de la Physique

- État : `src/Match.Agents.Etat/InterrupteursDuLot33.cs` (nouveau).
- `src/Match.Agents/MoteurAgents.cs` (`AvecBallonContreDevie`, donné aux deux constructions de la Physique), `NomsDesReglages.cs` et `donnees/reglages/agents.json` (une valeur : `ballon_contre.restitution` ; **323** en tout).
- `src/Commande/Balayage/Interrupteurs.cs` (la clé), `Plans.cs` (le plan `lot-33` : plus12, plus12 + R217, plus12 + R242).
- Tests retouchés pour le compte des réglages (322 → 323) : `tests/Donnees/TestsDesDonneesDuMoteurAgents.cs`, `tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`, `tests/Match.Agents/TestsDuMoteurAgents.cs`.
- Dans la Physique : `LeBallonContre.cs` (nouveau), une branche dans `TirEtGardien.cs` (« Contrer », plus le saut du ballon qui s'éloigne), une dans `LeBallonJoue.cs` (« Toucher »), une ligne dans `PhysiqueDuPas.cs` (le réglage). Aucun module de la Décision.
- Programmes gardés : `specs/moteur-de-match/calculs/ballon_contre.py`, `resume_du_lot_33.py` (et `origine_des_corners.py`, du lot 27, relancé).
- Aussi dans ce lot : les cinq réserves de texte de la relecture Qualité des lots 31 et 32 (`memoire/seances/2026-12-26-revue-lots-31-et-32/qualite-verificateur.md`) sont corrigées dans « Le lot 31 » et « Le lot 32 » : définition des rouges (script contre balayage), « 85 % » devenu estimation à 76 %, jaunes « au-dessus de la fourchette », limites des points L32-1 et L32-4, et le 61,8 du lot 31 donné pour un seul match sans intervalle.

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. **Allumer R242 ou la laisser éteinte** : un tir ou un centre contré qui s'arrête net devant le défenseur n'existe pas dans le football ; R242 le corrige avec une loi physique à une valeur. Mais l'effet sur les corners n'est pas mesurable à 16 graines (1,31 → 1,66). Recommandation : l'allumer dans la référence (elle remplace R217, qui n'a jamais été validée), sans en attendre les corners.
2. **`ballon_contre.restitution` (0,5) : SANS SOURCE (point L33-1).** À faire chercher par la Recherche (coefficient de restitution ballon-corps ; la fiche 02 n'en donne pas).
3. **Le cercle de contact du centre** (`controle.rayon`, 1 m) est la portée de jeu du joueur, pas la largeur de son corps : un centre raté rebondit sur un cercle plus grand qu'un tir contré (0,5 m). Une lecture, pas une mesure.
4. **R217 reste codée** (empreintes d'avant) ; R242 la remplace quand elle est allumée. La retirer du code est une décision de Raphaël.

### Ce qui n'est pas fait

- **Les têtes ne sont pas touchées** : 82 % des centres contrés (50 sur 61, graines 1 à 4) sont des têtes qui repartent à 8,0 m/s fixe quelle que soit la vitesse d'arrivée, à 154 degrés (R86, R111, R224 : une décision de direction, pas une collision). C'est le premier lot à écrire pour les corners de centre, avec l'arrêt repoussé (7 corners sur 14) et le dégagement (5 sur 14) ; à `design-tactique`.
- Pas mesuré sur 200 graines : seize graines, une seule valeur de restitution (0,5) ; aucune autre valeur essayée.
- Pas de spécification dans `specs/` ni de situation à clé `regles_allumees` : les scènes des tests sont celles du dépôt (`s17`, `s23`), modifiées dans une copie.

## Le lot 34 : les têtes de dégagement (R243, 2026-12-26 : codé, éteint par défaut ; mesuré : les têtes partent à la bonne vitesse, 3 % puis 53 % finissent hors du terrain, les touches montent, les corners ne se séparent pas du bruit sur 16 graines)

**Ce que la consigne disait.** Les corners sont à 1,7 par équipe et par match pour 4,7 à 5,4 réels. Diagnostic du lot 33 : 82 % des centres contrés sont des têtes à 8,0 m/s fixe renvoyées d'où le ballon vient, et le gardien repousse presque tout. Dans le réel, un défenseur qui dégage de la tête envoie le ballon haut, long et large (12 à 25 m/s selon l'élan, plus de 30 degrés de dispersion), souvent en touche ou derrière la ligne de fond ; le gardien capte 65 à 70 % des tirs cadrés qu'il arrête et repousse le reste sur le côté ou vers la ligne. Quatre travaux : mesurer, corriger au plus simple, interrupteur éteint, mesurer plus13 contre plus13 + lot 34. **Réponse : une règle, R243, éteinte par défaut, clé `r243-tetes-de-degagement` ; le gardien n'est pas touché (voir le 1).**

### 1. Le diagnostic (graines 1 à 4, configuration plus13 = `qualite/balayage/2026-12-23/candidate-plus13.txt` ; programme `specs/moteur-de-match/calculs/tetes_de_degagement.py`, une ligne par cas dans `qualite/balayage/2026-12-23/lot-34-tetes-plus13-graines-1-a-4.csv`, résumé `.txt` ; vitesse = écart de position entre deux trames × 10 ; portée = distance du contact au premier retour du ballon au sol ; « avant » = angle entre la sortie et le sens d'attaque de l'équipe qui dégage, lu dans `debut_de_periode`)

| Question | plus13 (R242 comprise) | plus13 + R243 | Ce que ça dit |
|---|---|---|---|
| Têtes de dégagement (R110, R111) | **61** (10 en duel, 51 sans) | 74 (13, 61) | plus de 30 cas : on peut mesurer |
| Vitesse de sortie | **8,0 m/s, écart-type 0,0** (7,9 à 8,1), pour une arrivée du ballon de 0 à 15 m/s | 17,9 (14,9 à 20,1) | « vitesse fixe » confirmée : la vitesse ne dépendait ni de l'arrivée ni de l'élan |
| Hauteur : sommet du ballon | 5,2 m (3,0 à 8,1) ; contact à 1,7 m en moyenne (1,0 à 2,1) | 4,7 m (3,9 à 5,0) | déjà haut ; R243 le garde haut |
| Portée au premier retour au sol | **14,7 m** (13,0 à 27,8) | 30,5 m (21,6 à 35,7) | le ballon retombait à une distance fixée (`duel_aerien.distance_degagement`) |
| Direction (sens d'attaque) | vers l'avant (moins de 60°) 29, sur le côté 31, vers l'arrière 1 | 39, 32, 3 | la direction moyenne (R111, R224) était déjà « large et vers l'avant » ; seule la dispersion était trop étroite |
| Sorties du terrain | **2 sur 61** (3,3 % [0,9 ; 11,2]) : 1 touche, 1 derrière la ligne | **39 sur 74** (52,7 % [41,5 ; 63,7]) : 30 touches, 9 derrière la ligne | le ballon sort enfin ; 9 de ces sorties sont des corners (1 avant) |
| Élan du joueur au contact (colonne `elan` du CSV) | de 0 à 7,1 m/s, médiane 3,6 | 0 à 7,0, médiane 2,2 | le terme d'élan a de quoi varier |

**Le gardien (mesuré, pas touché).** Les têtes n'agissent pas sur lui : les deux journaux (plus13 : 10 repoussés, 18 captés ; plus13 + R243 : 20 repoussés, 13 captés) donnent **30 ballons repoussés** avec la même logique. **0 part vers l'avant, 15 sur le côté (60° à 120° de l'axe « s'éloigner de la ligne de but »), 15 vers la ligne de but** ; **13 sur 30 sortent derrière la ligne (13 corners)**, 16 sont repris par l'équipe du gardien, 1 par l'adversaire. Part captée : 31 sur 61 arrêts (50,8 % [38,6 ; 62,9]) ; sur les 16 graines du balayage, 1,72 capté pour 1,38 repoussé par équipe et par match (56 %). Le réel (65 à 70 %) n'est pas séparé du bruit, et le ballon repoussé va déjà sur le côté ou vers la ligne : **rien à coder pour le gardien** (R224 du lot 23 en fait déjà le travail). Seuls 30 cas : un lot de plus, avec un écart mesuré sur 200 graines, serait nécessaire pour dire que la part captée est trop basse.

### 2. La règle (`src/Match.Agents.Physique/LesTetesDeDegagement.cs`, interrupteur dans `InterrupteursDuLot34.cs`)

**R243, la tête de dégagement n'est pas à vitesse fixe** (clé `r243-tetes-de-degagement`, `AvecTetesDeDegagement`). Toute tête de dégagement (R110 : dans la zone de danger), avec ou sans duel :

1. **La vitesse horizontale** : v = borner(`tetes.vitesse_min` + `tetes.part_arrivee` × vitesse horizontale du ballon à l'arrivée + `tetes.part_elan` × vitesse du joueur au contact ; `tetes.vitesse_min` ; `tetes.vitesse_max`). Valeurs : 12 + 0,3 × arrivée + 0,5 × élan, bornée à 12 et 25 m/s.
2. **La vitesse verticale** est `tetes.vitesse_verticale` (7,5 m/s) : le ballon monte d'environ 2,9 m au-dessus du contact et retombe à v × le temps de vol (environ 1,7 s : de 1,65 s à 1,0 m de hauteur de contact à 1,76 s à 2,1 m), soit de 22 à 36 m mesurés : un dégagement plus rapide va plus loin et peut franchir la touche ou la ligne de fond.
3. **La dispersion** d'un dégagement sans duel passe de `duel_aerien.erreur_angle` (20°) à `tetes.erreur_angle` (35°, z × cet angle) ; un dégagement disputé garde `sorties.tete_erreur_angle` (R224, 45°, déjà au-dessus de 30°).

**La direction moyenne ne change pas** (R111 « loin du but et large » ; R224 « d'où vient le ballon » dans un duel) : mesurée, elle était déjà vers l'avant et sur le côté (fiche tactique `recherche/tactique/05-jeu-de-tete-tacle-compensation.md`, H1 et H2). **Aucun tirage de plus** : le z de la tête est celui d'avant. Six valeurs dans `donnees/reglages/agents.json`, toutes **SANS SOURCE** (points L34-1 à L34-4) : la fiche 05 ne donne aucune vitesse ; `vitesse_min` et `vitesse_max` sont celles de la consigne du CTO (12 à 25 m/s), les trois autres ont été réglées sur le comportement (voir le retour d'expérience), pas sur un chiffre cible.

### 3. Éteint dans le jeu, et pour le regarder

**Éteint dans le jeu** (vérifié le 2026-12-26, après le code et les tests) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a`. Plus13 sans R243 : graines 1 à 4 `a25c.ab5f.cde5`, `d8b4.5172.3480`, `a324.3332.02b2`, `04f3.ea62.edb2` ; ce sont celles de « plus12 + R242 » du lot 33 : les 16 graines de `lot-34.csv` et `lot-34-graines-9-16.csv` (sans R243) ont les mêmes empreintes que celles de `lot-33.csv` et `lot-33-graines-9-16.csv` (avec R242, sans R217). Avec R243 : graines 1 à 4 `fb43.db2c.16a6`, `a367.c0e3.77f5`, `8f17.c2b3.1c26`, `7323.b13b.f459`.

**Pour le regarder** (2 minutes de calcul ; depuis `jeu/`) :

```
L=$(tr -d '\n' < ../qualite/balayage/2026-12-23/candidate-plus13.txt)
./simu rejouer --graine 1 --a 02:49 --lots "$L,r243-tetes-de-degagement" --sans-ouvrir
./simu rejouer --graine 1 --a 16:18 --lots "$L,r243-tetes-de-degagement" --sans-ouvrir
```

(graine 1 : `Empreinte : fb43.db2c.16a6`, « Identique au journal enregistré : OUI » si le dernier match joué de cette graine est celui de la même liste). **Graine 1, 02:49** (pas 1697) : le rond 3 de A dégage de la tête sans duel, du point (−35,8 ; 4,6) ; plus13 : le ballon part à 8,0 m/s et retombe à 13 m ; avec R243 : 19,8 m/s (12 + 0,3 × 15 d'arrivée + 0,5 × 6,4 d'élan), sommet à 4,0 m, retombée à 33 m, reprise par l'adversaire. **Graine 1, 16:18 à 16:20** (pas 9785) : le carré 5 de B dégage de la tête dans un duel à 14,9 m/s ; le ballon sort derrière la ligne de B au pas 9801 : corner pour A. Les lignes à lire dans le journal : `"genre":"tete"`, `"issue":"degagement"`, puis `"genre":"ballon_mort"`.

### 4. Ce que ça donne (mesure du 2026-12-26 ; scénario `base`, par équipe et par match, intervalle à 95 % de la moyenne ; `./simu balayage --plan lot-34 --graines 1-8 --nom lot-34` puis `--graines 9-16 --nom lot-34-graines-9-16` : 32 matchs en 6 min chaque série ; `python3 -I specs/moteur-de-match/calculs/resume_du_lot_34.py qualite/balayage/2026-12-23/lot-34.csv qualite/balayage/2026-12-23/lot-34-graines-9-16.csv`, copie : `lot-34-resume.txt`)

| 16 graines | plus13 | plus13 + R243 | Réel |
|---|---|---|---|
| Corners | 1,66 [1,03 ; 2,28] | 2,12 [1,49 ; 2,76] | 4,7 à 5,4 |
| Touches | **7,31 [6,39 ; 8,24]** | **10,41 [9,21 ; 11,60]** | non cherché |
| Sorties derrière la ligne de but | 10,09 [8,97 ; 11,22] | 10,38 [9,39 ; 11,36] | |
| Tirs | 15,38 [13,96 ; 16,79] | 14,53 [13,18 ; 15,89] | 11,5 à 14 |
| Buts | 1,88 [1,45 ; 2,30] | 1,69 [1,32 ; 2,06] | 1,3 |
| Penaltys | 0,19 [−0,03 ; 0,40] | 0,25 [0,10 ; 0,40] | 0,15 |
| Fautes | 12,25 [11,18 ; 13,32] | 11,75 [10,79 ; 12,71] | 11 à 13 |
| Passes | 505 [496 ; 514] | 505 [496 ; 514] | 429 |
| Centres reçus (par équipe ; part des centres) | 5,75 ; 23,7 % (184/777) | 5,16 ; 19,5 % (165/845) | 24 à 29 % |

Huit graines seules (les deux fichiers), corners : plus13 1,81 et 1,50 ; R243 2,00 et 2,25. **Origine des corners** (graines 1 à 4, `origine_des_corners.py`, fichiers `lot-34-origine-des-corners-*`) : plus13 6 corners (4 arrêts repoussés, 1 tir contré, 1 centre contré) ; plus13 + R243 **20** (9 arrêts repoussés, 5 centres contrés, 2 têtes de dégagement, 2 dégagements du pied, 2 passes contrées) : 2,50 par équipe et par match sur ces quatre graines.

**Ce que disent ces chiffres.**

1. **Ce qui est séparé du bruit** : la tête de dégagement a une vitesse (8,0 → 17,9 m/s), une portée (14,7 → 30,5 m) et une fin (3 % → 53 % hors du terrain) ; les touches montent de 7,3 à 10,4 par équipe et par match (intervalles qui ne se recouvrent pas).
2. **Ce qui n'est pas séparé** : les corners (1,66 → 2,12, intervalles qui se recouvrent), les tirs, buts, penaltys, fautes, passes, la part de centres reçus (23,7 → 19,5 %, intervalles de Wilson [20,8 ; 26,8] et [17,0 ; 22,3] qui se touchent). Il faudrait de l'ordre de 200 graines (non jouées).
3. **Les corners restent à 40 % du réel** (2,1 pour 4,7 à 5,4) : sur les quatre graines lues, les têtes de dégagement ne donnent que 2 des 20 corners ; la majorité vient de l'arrêt repoussé (9) et du centre contré (5). Le dégagement de la tête n'était pas le levier principal.
4. **Les têtes finissent désormais en touche** (30 sur 74) plus souvent que derrière la ligne (9 sur 74) ; l'équipe qui dégage perd le ballon (touche pour l'adversaire) : ce qu'un vrai dégagement fait aussi, mais le moteur ne montre pas d'effet sur les tirs ni les buts.

**Retour d'expérience.** (a) **Compter avant de coder** : 61 têtes de dégagement sur 4 graines, vitesse à 0,0 d'écart-type, 2 sorties sur 61 ; le gardien, lui, n'avait rien à corriger (30 repoussés, tous sur le côté ou vers la ligne). Une consigne qui décrit un défaut (« le gardien repousse presque tout ») se vérifie sur la configuration visée : avec R224, il en capte la moitié (31 sur 61). (b) **Un premier réglage trop fort** : 0,5 d'arrivée, 1,0 d'élan et 9 m/s de vitesse verticale donnaient 22 m/s, 39 m de portée et **49 têtes sur 70 en touche** (`lot-34-tetes-premier-essai-graines-1-a-4.csv`) ; réglé sur le comportement (30 m de portée, 30 touches sur 74), pas sur un chiffre cible. Les valeurs restent SANS SOURCE. (c) **Une lecture de portée se vérifie** : le premier script prenait le dernier retour au sol (47 m pour un ballon retombé à 33 m, puis rebondi) ; la portée est maintenant le premier retour au sol. (d) **La photo d'un pas montre l'état APRÈS le pas** : le test de l'arrivée lit le ballon sur la photo du pas d'avant ; aucune des trois scènes du dépôt avec une tête de dégagement (`s58`, `s154-autre-cote`, `s157-sa-surface`) n'a un joueur en course (élan 0 dans les trois) : l'élan est testé en appelant le lancer avec un joueur de vitesse (3 ; 4). (e) **Le gain est dans les touches, pas dans les corners** : un défaut réel corrigé (la tête à vitesse fixe) ne fait pas forcément monter le symptôme visé ; les corners viennent de l'arrêt repoussé (9 sur 20) et du centre contré (5), à regarder au prochain lot.

### Les tests

`tests/Match.Agents/TestsDuLot34.cs` (26 cas). La formule de la vitesse (6 cas : arrivée et élan nuls, tout grand, une part nulle) ; le temps de vol ; S58 (A4 dégage sans duel) : éteinte 8 m/s ; allumée avec les parts à 0, 14 m/s exactement, vitesse verticale et point de chute à 14 × le temps de vol, même direction moyenne ; la part d'arrivée ajoute la vitesse du ballon lue sur la photo du pas d'avant ; le plafond ; la dispersion (1,75 fois celle de R111) ; S58 « duel » sur vingt graines (avec R224, même direction, vitesse de R243, dispersion de R224 ; sans R224, dispersion de R243) ; le lancer avec un joueur en course ; l'interrupteur, la clé, le plan, les six valeurs du fichier, 11 valeurs refusées (chaque borne des six réglages), une situation sans tête de dégagement qui donne le même match. **Contrôle par mutation** (essayé, un retrait à la fois) : sans le terme d'élan, sans la branche du duel disputé, avec l'ancienne dispersion, sans le plafond : le test correspondant échoue (4 sur 4).

**Les tests lancés** (2026-12-26) : les lots 34, 33, 23, 25, 31 et 32, les comptes de réglages (`TestsDeLaPhysiqueMinimale`, `TestsDesDonneesDuMoteurAgents`, `TestsDuMoteurAgents`), le jeu de tête, le tir et le gardien, l'architecture, les interdits et les outils de balayage : **549 cas, 549 réussis**. La suite complète n'a pas été lancée (consigne). Build : 0 erreur, 0 avertissement dans le code. Dossiers `/tmp/simu-tests-*` : 0 avant, 352 après les deux séries de tests, tous vidés.

### Modules touchés hors de la Physique

- État : `src/Match.Agents.Etat/InterrupteursDuLot34.cs` (nouveau).
- `src/Match.Agents/MoteurAgents.cs` (`AvecTetesDeDegagement`, donné aux deux constructions de la Physique), `NomsDesReglages.cs` et `donnees/reglages/agents.json` (six valeurs : `tetes.*` ; **329** en tout).
- `src/Commande/Balayage/Interrupteurs.cs` (la clé), `Plans.cs` (le plan `lot-34` : plus13, plus13 + R243).
- Tests retouchés pour le compte des réglages (323 → 329) : `tests/Donnees/TestsDesDonneesDuMoteurAgents.cs`, `tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`, `tests/Match.Agents/TestsDuMoteurAgents.cs`.
- Dans la Physique : `LesTetesDeDegagement.cs` (nouveau), une branche dans `JeuDeTete.cs` (« DegagerDeLaTete »), une dans `LesSortiesDeLaDefense.cs` (« DegagerDeLaTeteDisputee »), une ligne dans `PhysiqueDuPas.cs` (les réglages). Aucun module de la Décision.
- Programmes gardés : `specs/moteur-de-match/calculs/tetes_de_degagement.py`, `resume_du_lot_34.py` (et `origine_des_corners.py`, du lot 27, relancé). Données : `qualite/balayage/2026-12-23/lot-34*`.

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. **Allumer R243 ou la laisser éteinte** : une tête de dégagement à 8 m/s qui retombe à 15 m n'existe pas dans le football ; R243 le corrige. Effet mesuré : les touches (7,3 → 10,4) ; les corners ne sont pas séparés du bruit à 16 graines (1,66 → 2,12). Recommandation : l'allumer dans la référence.
2. **Les six valeurs `tetes.*` sont SANS SOURCE** (points L34-1 à L34-4) : la Recherche n'a trouvé aucune vitesse ni distance de dégagement de la tête (fiche 05) ; `vitesse_min` 12 et `vitesse_max` 25 sont ceux de la consigne. À faire chercher.
3. **Un dégagement de 22 à 36 m**, avec 35° de dispersion, peut finir dans son propre but : aucune garde n'est ajoutée (comme au lot 23). Non vu dans les quatre journaux lus (0 but contre son camp sur 8 buts).
4. **Le gardien n'est pas modifié** : 30 cas, la part captée (51 %) ne se sépare pas du réel (65 à 70 %).

### Ce qui n'est pas fait

- Pas mesuré sur 200 graines ; une seule série de valeurs retenue (plus un essai écarté).
- L'origine des corners n'est lue que sur les graines 1 à 4 (les journaux des 16 graines du balayage ne sont pas gardés).
- Les corners : le prochain lot est l'arrêt repoussé (9 corners sur 20) et le centre contré (5), pas la tête de dégagement.
- Pas de spécification dans `specs/` ni de situation à clé `regles_allumees` : les scènes des tests sont celles du dépôt (`s58`, `s58-duel`, `s17`).

## Le lot 35 : l'occasion devant le but (R244 et R245, 2026-12-26 : codé, éteint par défaut ; mesuré : le porteur n'attendait pas trop longtemps ; la passe sûre devant se joue plus tôt, les passes d'avant du tiers offensif passent de 12,7 à 16,2 % et leur précision de 46 à 61,5 % ; le tir sans attendre ne change pas la part des tirs de près)

**Ce que la consigne demandait.** Les passes vers l'avant du tiers offensif restent à 16 % pour 20,5 % dans le réel, avec 55 % de précision pour 74 % ; le diagnostic du lot 31 voyait dans la temporisation (26 % des décisions de ce tiers) et la conduite (36 %) le suspect. Trois travaux : (1) mesurer, sur journaux et notes du porteur, le temps de possession dans le tiers offensif, la part de chaque geste, ce que le porteur fait quand un partenaire est libre devant ou qu'un tir est possible à moins de 18 m ; (2) coder le correctif minimal d'un vrai comportement (« un attaquant avec un partenaire libre ou un angle de tir n'attend pas ») ; (3) mesurer plus14 contre plus14 avec le lot sur seize graines. **La première hypothèse de la consigne, « il attend trop longtemps », est réfutée par la mesure** (section 1) ; le lot code ce que la mesure trouve (une attente surévaluée), pas ce qu'elle ne trouve pas.

### 1. La mesure d'abord (graines 1 à 4, configuration plus14 = `qualite/balayage/2026-12-23/candidate-plus14.txt` ; notes du porteur : `./simu match --graine N --lots "$L" --notes-du-porteur` ; programmes gardés : `specs/moteur-de-match/calculs/diagnostic_du_temps_devant_le_but.py` et `biais_de_l_attente_et_de_la_conduite.py` ; données : `qualite/balayage/2026-12-23/lot-35-diagnostic-plus14-graines-1-a-4.csv`, `lot-35-biais-attente-conduite-graines-1-a-4.txt`)

Le sens d'attaque est celui de l'option « conduite_but » de chaque décision. Le tiers offensif est celui des lots 29 à 31 (au moins 70 m depuis son but). Un porteur décide à 0,2 s de son obtention, puis toutes les 0,5 s : une temporisation dure donc une demi-seconde, et une possession compte plusieurs décisions.

| Question | Mesure | Ce que ça dit |
|---|---|---|
| Combien de temps le porteur garde-t-il le ballon avant de jouer ? | au geste (passe, tir, centre, dégagement), tout le terrain : 1,85 s en moyenne, médiane 0,70 s, 90e centile 4,80 s (4 174 gestes) ; tiers offensif : 1,59 s, médiane 0,70 s, 4,20 s (1 038 gestes) ; depuis l'entrée dans le tiers : 0,73 s. Seize graines : 1,90 s et 1,75 s. Réel : 2,49 s en moyenne, tous gestes, tout le terrain (recherche/statistiques/08, fait 1, J1 League) | **Le moteur garde le ballon moins longtemps que le réel, pas plus** (les 83 possessions finies sans geste, 2 %, ne sont pas dans la moyenne) |
| Pourquoi 26 % de temporisations ? | 722 décisions sur 2 652 sont une temporisation, mais sur 1 073 possessions passées par le tiers offensif, 680 n'en ont aucune, 214 une, 102 deux, 41 trois, 36 quatre ou plus (3,4 %) | un compteur de **décisions** : une temporisation d'une demi-seconde à la réception compte autant qu'une longue attente |
| Quand un partenaire est libre devant (une passe au sol de 70 % de réussite attendue ou plus, qui gagne plus de 10 m, dont le receveur a un adversaire à 4 m ou plus) | 152 possessions ; le geste vient en 2 s ou moins dans 141 (92,8 %), en 1 s ou moins dans 113 ; délai moyen 0,73 s. Le geste est une passe avant dans 76 cas, latérale dans 55, arrière dans 9, un tir dans 10, un centre dans 2 | il ne **attend** pas ; il joue souvent une passe latérale (36 %) à la place |
| Quand un tir est possible à moins de 18 m (chance brute 0,10 ou plus) | 43 possessions ; geste en 2 s ou moins dans 36 ; le geste est un tir dans 25, une passe latérale dans 11, une passe arrière dans 2, le ballon est pris dans 5 | idem |
| Ce qui note la temporisation | 664 des 722 temporisations du tiers offensif (92 %) sont notées par l'attente de R144 (N* : la meilleure passe dans une demi-seconde, plus haute que la valeur de rester) | l'attente est la raison de la temporisation |
| N* est-elle tenue une demi-seconde plus tard ? | 658 paires : N* vaut en moyenne 0,0903, la meilleure passe notée à la décision suivante 0,0725 (rapport 0,80), sous N* dans 68,5 % des cas. Seize graines : 2 613 paires, 0,0916 contre 0,0757 (0,83), 64,3 % | **N* est une prédiction trop haute de 20 %** : l'attente est surévaluée |
| La conduite est-elle surévaluée ? | 847 conduites du tiers offensif : note annoncée 0,0528, meilleure option notée à la décision suivante 0,0797 (rapport 1,51), sous la note annoncée dans 18,3 % des cas. Seize graines : 3 503 cas, 0,0535 contre 0,0824 (1,54), 18,6 % | **non** : « le gain de la conduite est trop haut » est réfuté ; la conduite est plutôt sous-évaluée par la note |

**Les cas comptés avant de coder** (les mêmes graines, les mêmes seuils que les règles) : sur les 722 temporisations du tiers offensif, 37 ont sous les yeux une passe au sol sûre devant un partenaire libre (R244), 17 un tir à 18 m ou moins de chance brute au moins 0,113 (R245), 54 l'une ou l'autre. La règle est donc petite : 7 % des temporisations du tiers offensif, environ sept décisions par équipe et par match.

**Le comportement reproduit** (recherche/statistiques/08, faits 1, 5 et 6 : un joueur de champ garde le ballon 2,5 s en moyenne, la perte d'une passe monte quand le défenseur le plus rapide est près, le porteur regarde moins ses options quand l'adversaire est à moins de 4 m ; recherche/tactique/02, D9 et D10) : un attaquant qui a déjà sous les yeux un partenaire libre devant lui ne reporte pas la passe sur une meilleure à venir. Ce que le code lui faisait faire : attendre N*, une prédiction qui ne se réalise pas (rapport 0,80).

### 2. Les deux règles (`src/Match.Agents.Decision/LeLot35.cs`, interrupteurs dans `InterrupteursDuLot35.cs`)

Porte commune : le porteur est dans le tiers offensif (`retrait.tiers_offensif_depuis`, comme R240), dans le jeu (ni remise, ni gardien), et l'option que R49 retient est la temporisation. Aucun tirage ; les notes des options ne changent pas. R234 (l'ailier), R235 et R237 passent devant.

**R244, la passe sûre devant sans attendre** (clé `r244-passe-devant-sans-attendre`, `AvecPasseDevantSansAttendre`). Le porteur joue la passe au sol la mieux notée qui (a) gagne au moins `occasion.gain_min` (10 m) vers le but adverse, (b) a une réussite attendue d'au moins `passe_sure.pari` (0,70), (c) mesure `passe_sure.longueur_max` (25 m) ou moins, (d) va vers un partenaire dont l'adversaire le plus proche (gardien compris) est à `occasion.demarque_min` (4 m) ou plus, (e) n'est pas un centre de l'ailier (R223). Sans telle passe, R49 reste.

**R245, le tir sans attendre** (clé `r245-tir-devant-sans-attendre`, `AvecTirDevantSansAttendre`). Le porteur tire si l'option « tir » est notée, que le but est à `occasion.tir_distance_max` (18 m) ou moins et que la chance brute du tir atteint `occasion.tir_chance_min` (0,113). Les deux allumées : la mieux notée des deux options (passe ou tir) est jouée.

Quatre valeurs nouvelles dans `donnees/reglages/agents.json` (333 réglages en tout), toutes SANS SOURCE directe (points L35-1 à L35-4, voir « Lectures à valider »).

### 3. Éteint dans le jeu, et pour le regarder

**Éteint dans le jeu** (vérifié le 2026-12-26, après le code et les tests) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; plus14 garde ses empreintes (graine 1 : `fb43.db2c.16a6` avant et après le code). Graines 1 à 8, plus14 : `fb43.db2c.16a6`, `a367.c0e3.77f5`, `8f17.c2b3.1c26`, `7323.b13b.f459`, `5267.c394.79ac`, `47a5.eebe.9c72`, `8fea.b78c.15a7`, `183c.6450.082d` ; avec R244 : `5413.a3ae.90d7`, `2314.d05d.98cc`, `0138.89a8.16bc`, `efda.80d3.a091`, `26fd.7143.f33a`, `6089.fb92.0717`, `1a1a.1951.67d7`, `0601.22b0.0dd2` ; avec R245 : `441b.d059.d6d2`, `9d71.6773.a472`, `7c33.701a.3efd`, `b5cc.e056.2092`, `500e.d8d8.69df`, `8df4.65e1.4f13`, `eea8.d6d5.dc7a`, `f8cf.caac.dbc5` ; avec les deux : `9d77.656a.f3d2`, `cd6b.93f2.1d3d`, `cb5d.6e4e.b33c`, `2a73.bb74.076b`, `e7a4.6656.e19d`, `a063.ef63.8f4d`, `bc61.e8e0.bd8c`, `3ad4.541c.37a7` (colonne `empreinte` de `lot-35.csv`).

**Pour le regarder.** R244, graine 1, minute **07:33** (pas 4534) :

```
L=$(tr -d '\n' < qualite/balayage/2026-12-23/candidate-plus14.txt); cd jeu
./simu rejouer --graine 1 --a 07:33 --lots "$L,r244-passe-devant-sans-attendre" --sans-ouvrir
```

(`Empreinte du match rejoué : 5413.a3ae.90d7` ; la première ligne se lance depuis la racine du dépôt, la seconde depuis `jeu/` ; la ligne « Identique au journal enregistré » dit OUI seulement si le dernier match joué de la graine 1 est celui de la même liste). Ce qu'on doit voir : le rond 11 de A, en (18,2 ; 10,4), à 70 m de son but, joue au pas 4534 une passe au sol au rond 10, reçue (journal : `"genre":"passe"`, `"joueur":11`, `"vise":10`, `"issue":"recue"`) ; sans R244, au même pas, il temporise (notes : `choix` = `temporisation`, composante `attente`). Une passe jouée sans attendre n'est pas toujours reçue : graine 3, minute 04:32 (pas 2726), le rond 9 de A joue au rond 11 une passe interceptée (`"issue":"interceptee"`) ; sur les quatre premières graines, trois des quatre premiers cas sont reçus.

R245, graine 1, minute **20:55** (pas 12556), avec `--lots "$L,r245-tir-devant-sans-attendre"` (`Empreinte : 441b.d059.d6d2`) : le rond 10 de A, en (39,5 ; 5,2), à 13 m du but, tire au pas 12556 (journal : `"genre":"tir"`, `"joueur":10`, `"p_estime":0.122`, `"issue":"non_cadre"`) ; sans R245 il temporise à ce pas (notes : chance brute du tir 0,1216).

### 4. Ce que ça donne (mesure du 2026-12-26 ; scénario `base`, par équipe et par match, intervalle à 95 % de la moyenne ; `./simu balayage --plan lot-35 --graines 1-8 --nom lot-35` puis `--graines 9-16 --nom lot-35-graines-9-16` : 64 matchs, 12 minutes chaque série ; `python3 -I specs/moteur-de-match/calculs/resume_du_lot_35.py qualite/balayage/2026-12-23/lot-35.csv qualite/balayage/2026-12-23/lot-35-graines-9-16.csv` (copie : `lot-35-resume.txt`) ; passes : journaux de plus14 et de plus14 avec les deux règles, graines 1 à 16, `./simu match --graine N --lots <liste> --notes-du-porteur`, puis `comparer_lot_30.py extraire` et `comparer_lot_35.py qualite/balayage/2026-12-23/lot-35-passes.csv` (copie : `lot-35-passes-16-graines.md`, tableaux par huit graines : `lot-35-tableaux.md`) ; tirs par distance : `tirs_par_distance.py` sur `lot-35-16-graines.csv` (copie : `lot-35-tirs-par-distance-16-graines.txt`))

**Les passes** (seize graines, journaux ; les graines 1 à 8 et 9 à 16 donnent le même sens, voir `lot-35-tableaux.md`) :

| | plus14 | plus14 + R244 + R245 | Réel |
|---|---|---|---|
| Passes hors centres | 469 | 467 | 409 |
| Précision totale | 79,7 % [79,0 ; 80,3] | 79,4 % [78,7 ; 80,0] | 84,7 % |
| Vers l'avant : part, précision | 34,9 %, 68,0 % [66,7 ; 69,2] | 36,4 %, 69,3 % [68,0 ; 70,5] | 35,7 %, 75,3 % |
| Tiers offensif : part des passes vers l'arrière / latérales / vers l'avant | 17,9 / 69,3 / **12,7 %** | 15,9 / 67,9 / **16,2 %** | 15,2 / 64,2 / 20,5 % |
| Tiers offensif, passes vers l'avant : nombre, précision | 338, 46,4 % [41,2 ; 51,8] | 441, **61,5 % [56,8 ; 65,9]** | 74,2 % |
| Tiers offensif, latérales : précision | 73,5 % [71,5 ; 75,5] | 71,2 % [69,1 ; 73,2] | 82,6 % |
| Part des passes jouées depuis le tiers défensif / médian / offensif | 9,2 / 73,1 / 17,7 % | 9,4 / 72,4 / 18,2 % | 30 / 50 / 20 % |
| Interceptées (part des passes) | 15,4 % | 16,1 % | au moins 5,1 % |

**Les comptes** (seize graines, `lot-35-resume.txt`) :

| | plus14 | + R244 | + R245 | + R244 et R245 | Réel |
|---|---|---|---|---|---|
| Tirs | 14,53 [13,18 ; 15,89] | 15,69 [14,46 ; 16,91] | 15,91 [14,48 ; 17,33] | 15,25 [13,91 ; 16,59] | 11,5 à 14 |
| Buts | 1,69 [1,32 ; 2,06] | 2,00 [1,48 ; 2,52] | 1,69 [1,42 ; 1,95] | 1,59 [1,17 ; 2,02] | 1,3 |
| Penaltys | 0,25 [0,10 ; 0,40] | 0,16 [0,04 ; 0,27] | 0,09 [−0,01 ; 0,19] | 0,19 [0,04 ; 0,34] | 0,15 |
| Corners | 2,12 [1,49 ; 2,76] | 2,25 [1,65 ; 2,85] | 2,12 [1,46 ; 2,79] | 2,38 [1,60 ; 3,15] | ~5 |
| Fautes | 11,75 [10,79 ; 12,71] | 11,47 [10,58 ; 12,36] | 10,56 [9,04 ; 12,08] | 12,38 [11,16 ; 13,59] | (voir lot 24) |
| Centres | 26,41 [24,79 ; 28,03] | 26,09 [24,57 ; 27,61] | 26,91 [24,91 ; 28,90] | 24,78 [23,24 ; 26,32] | (pas de repère) |

Graines 1 à 8 puis 9 à 16, plus14 contre les deux règles : tirs 15,06 et 14,00 contre 15,19 et 15,31 ; buts 1,44 et 1,94 contre 1,44 et 1,75 ; penaltys 0,31 et 0,19 contre 0,19 et 0,19 ; corners 2,00 et 2,25 contre 2,25 et 2,50.

**Les tirs par distance** (seize graines, part des tirs ; réel : 19 / 35 / 22 / 25 %) : plus14 11,8 % [9,2 ; 15,1] (55 sur 465) à moins de 11 m, 34,6 % de 11 à 18 m, 13,3 % de 18 à 25 m, 40,2 % à 25 m et plus ; avec les deux règles 11,7 % [9,1 ; 14,8] (57 sur 488), 37,7 %, 10,0 %, 40,6 % ; R245 seule 10,6 % [8,2 ; 13,6] à moins de 11 m, R244 seule 13,9 % [11,2 ; 17,2]. **R245 ne fait pas monter la part des tirs de près** : elle remplace une temporisation par un tir au même endroit, elle n'amène pas le porteur plus près du but.

**La durée de possession** (graines 1 à 16, notes du porteur, `lot-35-diagnostic-16-graines.csv`) : au geste, tout le terrain 1,90 s contre 1,92 s avec les deux règles ; dans le tiers offensif 1,75 s contre 1,77 s. Les possessions passées par le tiers offensif avec quatre temporisations ou plus (deux secondes d'attente et plus) : 155 sur 3 969 (3,9 %) contre 124 sur 4 020 (3,1 %). Quand un partenaire est libre devant : geste en 1 s ou moins dans 468 cas sur 609 (76,8 %) contre 482 sur 577 (83,5 %), délai moyen 0,74 s contre 0,55 s ; le geste est une passe avant dans 339 cas (55,7 %) contre 367 (63,6 %).

**Ce que disent ces chiffres.**

1. **R244 fait ce qu'on lui demande, sans réglage de cible** : les passes vers l'avant du tiers offensif passent de 338 à 441 (12,7 % à 16,2 % des passes de ce tiers, réel 20,5 %), et **leur précision de 46,4 % à 61,5 %** (les intervalles de Wilson à 95 % ne se recouvrent pas : 41,2 à 51,8 et 56,8 à 65,9 ; réel 74,2 %). La précision monte parce que la règle ne joue que des passes de 70 % de réussite attendue ou plus, vers un receveur libre : elle remplace une attente par une passe sûre, et la part des passes de retrait du tiers (17,9 % → 15,9 %, réel 15,2 %) et des latérales (69,3 % → 67,9 %) baisse.
2. **Le lot ferme environ la moitié de l'écart de ce tiers (45 % pour la part, 54 % pour la précision)** : 16,2 % pour 20,5 %, 61,5 % pour 74,2 %. Le reste n'est ni de l'attente (1 et 2) ni du coût d'une perte (lot 31) : les passes interceptées restent à 16 % des passes pour au moins 5 % dans le réel, hors de la Décision (voir « Ce qui n'est pas fait »).
3. **Les tirs, buts, penaltys, corners, fautes ne se séparent pas du bruit** : tirs 14,53 → 15,25, buts 1,69 → 1,59, penaltys 0,25 → 0,19, corners 2,12 → 2,38 (tous les intervalles se recouvrent). Le lot ne relève ni les buts ni les penaltys. Les corners (2,4 pour ~5) ne dépendent pas de cette règle : le jeu devant le but ne les fait pas monter sur seize graines.
4. **Les passes jouées depuis le tiers médian (72 % pour 50 % dans le réel) et le tiers défensif (9 % pour 30 %) ne bougent pas** : le moteur joue haut sur le terrain, ce n'est ni l'attente ni la décision d'un porteur du tiers offensif. Signalé à `qualite-realisme`.
5. **La durée de possession ne bouge pas** (1,90 s et 1,92 s) : la règle déplace le geste de quelques dixièmes dans les cas où une passe sûre existait, elle ne raccourcit pas les possessions.

**Retour d'expérience.** (a) **Une hypothèse de consigne se mesure avant de se coder** : « il attend trop longtemps » était faux (1,59 s dans le tiers offensif, 92,8 % des occasions jouées en 2 s ou moins) ; le compteur « 26 % de décisions de temporisation » comptait des demi-secondes, pas des attentes (une possession sur 29 attend deux secondes ou plus). (b) **Deux défauts nommés dans une consigne se vérifient chacun** : « le coût d'attente est trop faible » est vrai en un sens précis (N* est surévaluée de 17 % sur seize graines (20 % sur les quatre premières)), « le gain de la conduite est trop haut » est faux (la note de la conduite est sous ce qu'elle vaut une demi-seconde plus tard). (c) **Une prédiction du moteur se compare à ce qui arrive une demi-seconde après** : c'est la mesure qui a trouvé le défaut (rapport 0,80), aucun chiffre réel n'y entre. (d) **Une règle qui ne touche que 7 % des décisions donne un effet mesurable sur les passes (précision +15 points dans un tiers) et aucun sur les comptes** : ne pas la juger sur les tirs. (e) Le décompte « par possession » et le décompte « par décision » ne disent pas la même chose : définir l'unité avant de comparer.

### Les tests

`tests/Match.Agents/TestsDuLot35.cs` (12 cas). La scène est `s125` retouchée dans une copie (A7 porteur en (73 ; 0), A9 figé en (96 ; 4), B4 écarté, les conduites de A7 coûtées comme au lot 31). R244 : éteinte, A7 temporise ; allumée, il joue la passe au sol vers A9, les notes des options sont identiques ; ce qui l'arrête (même empreinte qu'éteinte) : un adversaire à 2 m de A9, `passe_sure.pari` à 0,999, `occasion.gain_min` à 30 m, `passe_sure.longueur_max` à 1 m, `retrait.tiers_offensif_depuis` à 1 ; `occasion.demarque_min` est lu (à 0 m la passe vers A9 marquée se joue). R245 : A7 en (90 ; 0) temporise ; allumée avec une chance minimale sous la chance brute lue dans les notes, il tire (notes identiques) ; ce qui l'arrête : une chance minimale au-dessus, `occasion.tir_distance_max` à 5 m, R245 éteinte (R244 seule). Les deux ensemble : la mieux notée des deux options ; chacune seule ne joue que la sienne. Les interrupteurs, les deux clés, le plan `lot-35`, les quatre valeurs du fichier, cinq valeurs refusées.

**Les tests lancés** (2026-12-26) : le lot 35 : **12 réussis, 0 échec** (`dotnet test tests/Tests.csproj --filter "FullyQualifiedName~TestsDuLot35"`). Avec les lots 30 à 34, le compte des réglages (`TestsDeLaPhysiqueMinimale`, `TestsDesDonneesDuMoteurAgents`, `TestsDuMoteurAgents`), l'architecture, les interdits et les outils de balayage : **373 réussis, 0 échec**. Les tests de la ligne de commande (`Jeu.Tests.LigneDeCommande`) : **102 réussis, 0 échec** (5 min 32 s). La suite complète n'a pas été lancée (consigne). Build : 0 erreur, 0 avertissement dans le code ; les 4 avertissements xUnit des tests étaient déjà là.

### Modules touchés hors de la Décision

- État : `src/Match.Agents.Etat/InterrupteursDuLot35.cs` (nouveau).
- `src/Match.Agents/MoteurAgents.cs` (`AvecPasseDevantSansAttendre`, `AvecTirDevantSansAttendre`, donnés aux deux constructions de la Décision) ; `NomsDesReglages.cs` et `donnees/reglages/agents.json` (quatre valeurs : `occasion.*` ; **333** en tout).
- `src/Commande/Balayage/Interrupteurs.cs` (les deux clés), `Plans.cs` (le plan `lot-35` : plus14, plus14 + R244, plus14 + R245, plus14 + les deux).
- Tests retouchés pour le compte des réglages (329 → 333) : `tests/Donnees/TestsDesDonneesDuMoteurAgents.cs`, `tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`, `tests/Match.Agents/TestsDuMoteurAgents.cs`.
- Dans la Décision : `LeLot35.cs` (nouveau), une ligne dans `DecisionDesJoueurs.cs`, une dans `NotesDuPorteur.cs`. Aucun module de la Physique ni de l'affichage.
- Programmes gardés : `specs/moteur-de-match/calculs/` : `diagnostic_du_temps_devant_le_but.py`, `biais_de_l_attente_et_de_la_conduite.py`, `resume_du_lot_35.py`, `comparer_lot_35.py` ; données : `qualite/balayage/2026-12-23/lot-35*`.

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. Les quatre valeurs `occasion.*` sont SANS SOURCE directe : `occasion.demarque_min` (4 m, point L35-2) est la distance où le regard du porteur se stabilise (Jordet et al., fiche 08, fait 5), pas une mesure de ce que le joueur appelle « libre » ; `occasion.gain_min` (10 m, L35-1) est la borne de la classe « avant » de la statistique réelle ; `occasion.tir_distance_max` (18 m, L35-3) et `occasion.tir_chance_min` (0,113, L35-4) sont la borne et les buts par tir de la zone « 11 à 18 m » (fiche 09c), alors que la chance brute du moteur y est plus basse (0,08 en moyenne).
2. R244 réutilise `passe_sure.pari` (0,70) et `passe_sure.longueur_max` (25 m), sans source (point L29-1).
3. R244 et R245 ne remplacent que la temporisation : la conduite (33 % des décisions du tiers offensif) n'est pas touchée, parce que la mesure la trouve sous-évaluée, pas surévaluée.
4. Garder ou non R244 et R245 éteintes : mesurées, R244 donne des passes d'avant du tiers offensif plus nombreuses et plus sûres (+3,5 points de part, +15 points de précision) sans effet mesurable sur les tirs et les buts ; R245 ne change aucune mesure. À juger par `design-equilibrage`.

### Ce qui n'est pas fait

- **L'attente surévaluée (N* à 0,80 de ce qui se réalise) n'est pas corrigée à sa source** : la prédiction de R144 prolonge les vitesses des receveurs pendant une demi-seconde, et les receveurs s'arrêtent à leur place (hypothèse, non vérifiée) ; R244 et R245 ne corrigent que les cas où une passe sûre ou un tir existe déjà. Une correction de N* est du calcul de la valeur (`ValeurDuJeu.cs`), pas une règle de comportement : non codée, signalée à `design-technique`.
- **Les passes interceptées** (16 % des passes pour au moins 5 % dans le réel) et la précision (79 % pour 85 %) restent le premier écart du tiers offensif : hors de la Décision (lot 30, `tech-moteur-physique`).
- **Les tirs de près** (11,8 % des tirs à moins de 11 m pour 19 %) : la décision de tirer de près n'a pas été changée ; dans les notes, 33 décisions seulement en quatre matchs ont un tir possible à moins de 11 m, et 6 d'entre elles sont un tir ; seize graines : 169 décisions, 29 tirs (`lot-35-diagnostic-16-graines.csv`, ligne « tir possible à moins de 11 m ») : le défaut est surtout le petit nombre de fois où un porteur y arrive. Non codé.
- **Les corners** (2,4 pour ~5) : aucun effet de ce lot ; voir les lots 33 et 34.
- Pas mesuré sur 200 graines : seize graines, une seule valeur de seuil par règle, aucun balayage de seuils.
- Pas de spécification dans `specs/` ni de situation à clé `regles_allumees` : la scène des tests est celle du dépôt (`s125`), modifiée dans une copie.

## Le lot 36 : le défenseur ne touche pas à coup sûr la passe qui file (R246, 2026-12-26 : codé, éteint par défaut ; mesuré : les passes interceptées passent de 16,1 à 7,8 % des passes, les corners de 2,4 à 4,1 ; mais les tirs montent de 15,3 à 23,4 : à ne pas allumer sans décision)

**Ce que la consigne demandait.** (1) Mesurer, sur les journaux des graines 1 à 4 de la référence plus15, qui coupe les passes au sol (vitesse de la passe, vitesse et place du défenseur, distance à la ligne à la frappe, ce que fait le receveur) et dire si le moteur fait intercepter par des défenseurs trop loin ; (2) corriger au plus simple ce que la mesure désigne ; (3) si le temps le permet, les corners après arrêt repoussé ; (4) mesurer plus15 contre plus15 + lot 36 sur 16 graines. Tout ce qui suit se recalcule depuis les fichiers de `qualite/balayage/2026-12-23/` (liste en fin de section).

### 1. La mesure d'abord (graines 1 à 4, plus15 : 3 445 passes au sol du jeu, 567 interceptées, 16,5 % [15,3 ; 17,7])

Programme : `specs/moteur-de-match/calculs/interceptions_physique.py` (`extraire` : une ligne par passe, lue sur les trames ; `resume` : les tableaux). Une passe est lue à l'état du pas d'avant la frappe (la photo d'un pas montre l'état APRÈS le pas) ; la vitesse d'un joueur est l'écart des deux trames d'avant. Le **modèle de portée** est celui de la fiche tactique 03 : réaction 0,7 s pendant laquelle le joueur garde sa vitesse, puis course lancée (4 m/s², 7 m/s : la pointe et l'accélération d'un joueur moyen du moteur, réglages `deplacement.*`), au rayon de contact (1 m) du ballon. Données : `lot-36-diagnostic-plus15-graines-1-a-4.csv` et `.txt`.

| Question | Mesure | Ce que ça dit |
|---|---|---|
| Les défenseurs qui coupent sont-ils trop loin ? | à la frappe, le défenseur qui touche est à 3,46 m de la trajectoire du ballon (médiane), 31,4 % [27,7 ; 35,3] à plus de 5 m, et court déjà à 4,46 m/s (2,5 % à l'arrêt) ; il a couru 3,7 m (médiane) en 1,0 s ; 83,4 % [80,1 ; 86,3] sont à portée du modèle ou à moins de 0,1 s, **5,8 % [4,2 ; 8,1] (33 sur 567) à plus de 0,3 s hors de portée** | **Non** : le moteur ne fait pas intercepter par des défenseurs hors de l'enveloppe de course réelle (réaction 0,7 s, pointe 7 m/s ; le réel va à 8 à 8,8 m/s, fiche 03, 2.2) ; la vitesse de pointe, l'accélération et la réaction ne sont pas le défaut |
| Un défenseur immobile sur la ligne ? | le ballon passe à 1 m ou moins d'un défenseur à la frappe dans 5,3 % des interceptions seulement (30 sur 567) ; 24,5 % ont leur trajectoire à moins de 1 m une réaction plus tard s'ils vont tout droit | peu d'interceptions « passives » : le défenseur bouge vers la ligne |
| Qui coupe ? | motif à la frappe : ombre 24 %, placement 19 %, couverture 17 %, coupe-ligne 12 %, cadrage 11 %, anticipation 8 %, marquage 6 % | les défenseurs que R116 place sur la ligne et ceux qui y vont : le défaut est du côté du passeur (lot 29, R235, R237) |
| Que fait le receveur ? | à la frappe il court à 4,30 m/s (4,4 % à l'arrêt), motif « placement » 293, « démarquage » 171, « appel » 103 ; il est à 8,9 m du point touché (médiane) et 43,2 % [39,2 ; 47,3] des interceptions étaient à sa portée (7,8 m/s en médiane pour y être à temps) | R57 envoie déjà le receveur au PREMIER point de la trajectoire qu'il atteint à temps (`CourseAuBallon.cs`) : une interception n'a lieu que si un défenseur atteint un point plus tôt que lui (`FiltrePasse`). Rien à corriger du côté du receveur |
| **Ce qui se passe quand un défenseur est à portée** | passes avec **aucun** adversaire à portée : 7,0 % [6,1 ; 8,0] interceptées (206 sur 2 947) ; avec **un** : **72,4 % [68,3 ; 76,2]** (354 sur 489) ; avec deux : 77,8 % (7 sur 9) | **Le contact est (presque) certain** dès qu'un défenseur peut y être : le moteur le joue sans chance de manquer |
| La vitesse de la passe | à longueur égale (15 à 25 m) : 17,7 % [14,3 ; 21,7] de 12 à 14 m/s, 20,0 % [17,3 ; 23,0] de 14 à 16, 19,1 % [14,9 ; 24,1] de 16 à 18 | **plat** ; le laboratoire de la fiche 03 (1.2 et 2.6, une étude, amateurs) dit « plus la passe est rapide, moins elle est coupée » |
| Longueur | 6,1 % de 0 à 10 m, 8,3 % de 10 à 15, 17,1 % de 15 à 20, 25,0 % de 20 à 30, **45,2 %** au-delà de 30 m | |
| Distance du défenseur le plus proche de la ligne à la frappe | de 0 à 1 m : 35,7 % [30,2 ; 41,7] interceptées ; 1 à 2 m : 25,9 % ; 2 à 3 m : 17,4 % ; 3 à 5 m : 11,9 % ; 5 à 8 m : 7,9 % ; au-delà de 8 m : 0,5 % (1 sur 188) | |
| Corde de contact | le ballon passe à 11,7 m/s au contact (médiane) ; le temps qu'il reste dans un cercle d'un mètre est de 0,147 s (médiane) | à ce temps, un joueur qui contrôle à 4,3 par seconde (modèle de contrôle du terrain, fiche 03, question 3) touche le ballon dans 45 % des cas, pas dans 100 % |

**Le comportement réel reproduit** (`recherche/tactique/03-passes-coupees-en-route.md`, question 3 : « une fois sur place, un joueur contrôle le ballon à un taux λ = 4,3 par seconde dans le code lu et dans arXiv 2504.18250, 3,99 chez Rios-Neto : les sources divergent » ; niveau « probable (reprises concordantes, 3,99 divergent) ») : un défenseur à portée n'a pas la certitude de toucher un ballon qui file ; sa chance est 1 − exp(−λ × le temps que le ballon passe à sa portée). Le moteur lui donnait la certitude.

### 2. La règle (`src/Match.Agents.Physique/LesInterceptionsManquees.cs`, interrupteur dans `src/Match.Agents.Etat/InterrupteursDuLot36.cs`)

**R246, le défenseur ne touche pas à coup sûr la passe au sol qui file** (clé `r246-interceptions-manquees`, `AvecInterceptionsManquees`). Au premier contact d'un joueur de champ de l'équipe qui défend avec une passe au sol (ni le partenaire visé, ni le gardien, ni les centres, dégagements, tirs, ni un ballon en l'air), le moteur tire un U dans le flux « physique » ; le défenseur touche le ballon si U est sous p = 1 − exp(−`interception.taux` × fenêtre), la fenêtre étant la longueur de la corde du cercle de contact encore devant le ballon (rayon du cercle : celui de R58, 1 m, ou 0,4 m pour un joueur encore surpris) divisée par la vitesse du ballon au contact. Manqué, il ne retente pas cette passe et le ballon continue : l'autre défenseur, puis le receveur, ont leur contact comme avant. **Le hasard** : un tirage de plus par contact de défenseur avec une passe au sol (règle allumée seulement). Une seule valeur nouvelle dans `donnees/reglages/agents.json` : `interception.taux` = 4,3 par seconde (**334 réglages** en tout), source « probable » (point L36-1). Aucune cible : la valeur est celle de la source, pas réglée sur un résultat.

### 3. Éteint dans le jeu, et pour le regarder

**Éteint dans le jeu** (vérifié le 2026-12-26, après le code) : `./simu match --graine 42` donne toujours `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a` ; plus15 garde ses empreintes (graines 1 à 8 : `9d77.656a.f3d2`, `cd6b.93f2.1d3d`, `cb5d.6e4e.b33c`, `2a73.bb74.076b`, `e7a4.6656.e19d`, `a063.ef63.8f4d`, `bc61.e8e0.bd8c`, `3ad4.541c.37a7`, celles de « les deux » du lot 35). Avec R246 : `662c.808e.6c6d`, `f13e.799a.01a6`, `b3b5.1420.4817`, `1dff.9bb9.63ea`, `8a24.1c71.6d20`, `94c0.1d3e.9154`, `03a7.e856.47be`, `4de5.5cd1.f13d` (colonne `empreinte` de `lot-36.csv`).

**Pour le regarder** (graine 1, minute **00:00**, pas 7 ; une minute et demie de calcul ; depuis la racine du dépôt puis `jeu/`) :

```
L=$(tr -d '\n' < qualite/balayage/2026-12-23/candidate-plus15.txt); cd jeu
./simu rejouer --graine 1 --a 00:00 --lots "$L,r246-interceptions-manquees" --sans-ouvrir
```

(`Empreinte : 662c.808e.6c6d`, « Identique au journal enregistré : OUI »). Ce qu'on doit voir dans le journal (`sorties/matchs/match-1.journal.jsonl`) : au pas 7, le rond 11 de A, en (−0,07 ; 5,37), joue une passe au sol au rond 9, en (4,56 ; 22,81) ; le rond 10 de B, posé à 2,8 m devant lui sur la ligne (motif « cadrage »), **ne la touche pas** : `"issue":"recue"`, `"touche_par":{"equipe":"A","numero":9}`, `"pas_fin":17`. Sans R246 (même commande avec `L` seul, `Empreinte : 9d77.656a.f3d2`), B10 la coupe au pas 8 : `"issue":"interceptee"`, `"touche_par":{"equipe":"B","numero":10}`, `"arrivee":[0.47,7.46]`.

### 4. Ce que ça donne (mesure du 2026-12-26 ; scénario `base`, par équipe et par match, intervalle à 95 % de la moyenne ; `./simu balayage --plan lot-36 --graines 1-8 --nom lot-36` puis `--graines 9-16 --nom lot-36-graines-9-16` : 16 matchs, 6,7 puis 6,6 min ; `python3 -I specs/moteur-de-match/calculs/resume_du_lot_36.py qualite/balayage/2026-12-23/lot-36.csv qualite/balayage/2026-12-23/lot-36-graines-9-16.csv` (copie : `lot-36-resume.txt`) ; passes : journaux des graines 1 à 16 des deux configurations, `./simu match --graine N --lots <liste>`, puis `comparer_lot_30.py extraire` et `comparer_lot_36.py qualite/balayage/2026-12-23/lot-36-passes.csv` (copie : `lot-36-passes-16-graines.md`))

| 16 graines | plus15 | plus15 + R246 | Réel |
|---|---|---|---|
| Passes hors centres | 467 | 453 | 409 |
| Précision | 79,4 % [78,7 ; 80,0] | **88,6 % [88,1 ; 89,1]** | 84,7 % |
| **Passes interceptées** (part des passes) | **16,1 % [15,5 ; 16,7]** | **7,8 % [7,4 ; 8,2]** | au moins 5,1 % |
| — vers l'avant / latérales / vers l'arrière | 22,2 / 12,8 / 11,5 % | 11,1 / 5,9 / 6,3 % | |
| — tiers défensif / médian / offensif | 13,6 / 14,4 / 24,0 % | 6,4 / 6,6 / 11,6 % | |
| — au sol : moins de 15 m / 15 à 30 m / plus de 30 m | 7,8 / 20,0 / 44,9 % | 3,7 / 8,8 / 19,0 % | |
| Tiers offensif, passes vers l'avant : part, précision | 16,2 %, 61,5 % [56,8 ; 65,9] | 14,9 %, 72,5 % [68,5 ; 76,1] | 20,5 %, 74,2 % |
| Tirs | 15,25 [13,91 ; 16,59] | **23,38 [21,24 ; 25,51]** | 11,5 à 14 |
| Buts | 1,59 [1,17 ; 2,02] | 2,06 [1,53 ; 2,60] | 1,3 |
| Penaltys | 0,19 [0,04 ; 0,34] | 0,41 [0,20 ; 0,61] | 0,15 |
| **Corners** | **2,38 [1,60 ; 3,15]** | **4,06 [3,39 ; 4,74]** | 4,7 à 5,4 |
| Fautes | 12,38 [11,16 ; 13,59] | 12,03 [10,95 ; 13,11] | 11 à 13 |
| Centres : nombre ; part reçue | 24,78 ; 21,8 % (173/793) | **31,72** [30,30 ; 33,14] ; 21,3 % (216/1 015) | 17,3 à 18,4 (FBref, fiche 05) ; 24 à 29 % |
| Touches | 9,91 [8,78 ; 11,04] | 12,12 [10,92 ; 13,33] | |

Graines 1 à 8 puis 9 à 16, plus15 contre plus15 + R246 : tirs 15,19 et 15,31 contre 24,50 et 22,25 ; buts 1,44 et 1,75 contre 2,31 et 1,81 ; penaltys 0,19 et 0,19 contre 0,44 et 0,38 ; corners 2,25 et 2,50 contre 3,88 et 4,25 : le même sens dans les deux séries.

**Ce que disent ces chiffres.**

1. **R246 fait ce qu'on lui demande**, sans réglage de cible : les passes interceptées sont divisées par 2,1 (16,1 → 7,8 %, intervalles qui ne se recouvrent pas), dans toutes les directions, tous les tiers et toutes les longueurs ; la valeur est celle de la source. À longueur égale, la vitesse de la passe ne sépare toujours pas les interceptions (graines 1 à 4 : 7,5 % de 12 à 14 m/s, 8,6 % de 14 à 16, 9,1 % de 16 à 18 ; `lot-36-diagnostic-plus15-r246-graines-1-a-4.txt`) : le sens du laboratoire n'est pas reproduit, il est seulement dans la formule.
2. **La précision dépasse le réel** (88,6 % pour 84,7 %) : sans interception, il reste très peu de passes ratées dans le moteur (11,4 % des passes ne sont pas reçues, dont 7,8 % interceptées et 2,2 % contrées ; le réel compte 15,3 % d'imprécises dont 5,1 % interceptées, soit 10,1 % de passes ratées sans interception, contre 3,6 % dans le moteur dont 2,2 % contrées). Un autre défaut, hors de ce lot : l'erreur de la passe elle-même (`passe.erreur_angle` 2°, `passe.erreur_vitesse` 5 %) est très petite ; non mesuré ici.
3. **Les corners montent et se séparent du bruit** (2,38 → 4,06, intervalles [1,60 ; 3,15] et [3,39 ; 4,74]) : plus de passes arrivent aux centres et aux tirs. **Mais les tirs montent de 53 % (15,3 → 23,4), les penaltys de 0,19 à 0,41, les centres à 31,7, et les buts à 2,06** : avec des interceptions réalistes, le moteur attaque trop. Hypothèse (non mesurée) : les lots 19 à 35 ont réglé les tirs en présence d'un défenseur qui coupait 16 % des passes ; ce défenseur-là disparaît, et ce qui le remplace dans le réel (tacles à 15 à 18 par équipe, tirs contrés, fautes) ne suit pas. **R246 corrige un mécanisme faux ; elle n'est pas à allumer seule.** Signalé à `design-equilibrage` et à `qualite-realisme`.
4. **Les tirs de près, les passes d'avant du tiers offensif** : la précision de ces passes (72,5 % pour 74,2 %) rejoint le réel, leur part (14,9 %) reste sous le réel (20,5 %).

### 5. Les corners après un arrêt repoussé (travail 3)

Réel (`origine_des_corners_wyscout.py`, 1 826 matchs, cinq championnats 2017-18 ; ordre de grandeur : Wyscout ne dit pas qui a touché le ballon en dernier ; `lot-36-origine-des-corners-wyscout.txt`) : 4,98 corners par équipe et par match ; le dernier événement avant la sortie du ballon est un arrêt du gardien (« Save attempt », tous arrêts, captés ou repoussés) dans **8,7 % des corners (0,43 par équipe et par match)** et **9,5 % des arrêts finissent en corner** ; un contact adverse (« Touch » ou « Clearance ») après un centre dans 27,9 % (1,38), après un tir dans 8,9 % (0,44). La fiche `recherche/statistiques/05-reperes-fiche-d-arret.md` dit « origine des corners : non trouvé » ; ce calcul la remplace par un ordre de grandeur, à faire relire.

Le moteur (`origine_des_corners.py`, 16 graines, 32 équipes-matchs ; `lot-36-origine-des-corners-plus15-graines-1-a-16.txt` et `...-r246-...`) :

| Origine du corner | Réel (par équipe et par match) | plus15 | plus15 + R246 |
|---|---|---|---|
| Arrêt du gardien | 0,43 (8,7 %) | **31 corners, 0,97 (41 %)** | 42, 1,31 (32 %) |
| Centre contré ou dégagé | 1,38 (27,9 %) | 17, 0,53 | 34, 1,06 |
| Tir contré | 0,44 (8,9 %) | 8, 0,25 | 9, 0,28 |
| Dégagement du pied sorti | (dans « Clearance ») | 16, 0,50 | 34, 1,06 |
| Passe contrée | | 4, 0,13 | 7, 0,22 |

**Le gardien fait deux à trois fois trop de corners** : 0,97 par équipe et par match pour 0,43, soit 28 % de ses arrêts (captés 1,72 + repoussés 1,69 = 3,41 par équipe et par match, `lot-36.csv`) pour 9,5 % dans le réel ; 57 % de ses ballons repoussés finissent derrière la ligne. **La cause n'est donc pas un gardien qui repousse trop peu vers la ligne : c'est l'inverse.** Les corners qui manquent sont ceux des centres contrés ou dégagés (0,53 pour 1,38) et des tirs contrés (0,25 pour 0,44). Rien n'est codé pour le gardien (la direction de ses repoussés vient de R224, lot 23, le point suivant) : **un réglage de la direction du ballon repoussé est à étudier**, et il ferait baisser les corners avant que R246 et d'autres les fassent monter.

### Les tests

`tests/Match.Agents/TestsDuLot36.cs` (17 cas). La formule (8 cas : plein centre à 10, 5 et 20 m/s, à 0,6 m de l'axe, taux nul, ballon à l'arrêt, ballon hors du cercle, ballon déjà passé) ; la scène `s22` avec B6 posé sur la ligne à 0,3 m : éteinte il coupe, aucun compteur ne bouge ; taux 0 : il ne touche jamais, A10 reçoit, **une seule chance tirée** (il ne retente pas) ; taux 100 : comme éteinte sur 10 graines ; valeur du fichier sur 40 graines : entre 8 et 32 manqués, et chaque manquée donne la passe reçue ; la passe lobée ne tire aucune chance ; le partenaire visé non plus ; l'interrupteur sur un match (graine 42 : `6adb.4c65.52ef` éteinte, une autre allumée), la clé, le plan `lot-36`, la valeur du fichier, deux valeurs refusées (−1 et 101). **Contrôle par mutation** (essayé) : sans la liste des manqués, 2 tests échouent.

**Les tests lancés** (2026-12-26) : les lots 33 à 36, les comptes de réglages (`TestsDeLaPhysiqueMinimale`, `TestsDesDonneesDuMoteurAgents`, `TestsDuMoteurAgents`), le ballon joué, le contrôle raté, le receveur visé, le temps de réaction, l'architecture et les interdits : **1 098 cas, 1 098 réussis**. La suite complète n'a pas été lancée (consigne). Build : 0 erreur, 0 avertissement dans le code ; les 4 avertissements xUnit des tests étaient déjà là. Dossiers `/tmp/simu-tests-*` : 0 avant, 366 après les séries de tests, tous vidés.

### Modules touchés hors de la Physique

- État : `src/Match.Agents.Etat/InterrupteursDuLot36.cs` et `CompteursDuLot36.cs` (nouveaux : deux compteurs hors journal, contacts tirés et manqués).
- `src/Match.Agents/MoteurAgents.cs` (`AvecInterceptionsManquees`, `CompteursDuLot36`, donnés aux deux constructions de la Physique), `NomsDesReglages.cs` et `donnees/reglages/agents.json` (une valeur : `interception.taux` ; **334** en tout).
- `src/Commande/Balayage/Interrupteurs.cs` (la clé), `Plans.cs` (le plan `lot-36` : plus15, plus15 + R246).
- Tests retouchés pour le compte des réglages (333 → 334) : `tests/Donnees/TestsDesDonneesDuMoteurAgents.cs`, `tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`, `tests/Match.Agents/TestsDuMoteurAgents.cs`.
- Dans la Physique : `LesInterceptionsManquees.cs` (nouveau), `LeBallonJoue.cs` (la recherche du premier contact devient une fonction locale rejouée après un contact manqué, et deux appels de la règle) et `PhysiqueDuPas.cs` (une ligne : le réglage). Aucun module de la Décision.
- Programmes gardés (`specs/moteur-de-match/calculs/`) : `interceptions_physique.py`, `comparer_lot_36.py`, `resume_du_lot_36.py`, `origine_des_corners_wyscout.py` (et `origine_des_corners.py`, relancé). Données (`qualite/balayage/2026-12-23/`) : `lot-36.csv`, `lot-36-graines-9-16.csv`, `lot-36-resume.txt`, `lot-36-passes.csv`, `lot-36-passes-16-graines.md`, `lot-36-diagnostic-plus15-graines-1-a-4.csv` et `.txt`, `lot-36-diagnostic-plus15-r246-graines-1-a-4.csv` et `.txt`, `lot-36-origine-des-corners-*.txt`.

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. **Allumer R246 ou la laisser éteinte** : elle reproduit un mécanisme sourcé (un défenseur ne touche pas à coup sûr une passe qui file) et divise les interceptions par deux, mais **sans autre changement les tirs montent de 53 %, les penaltys de 0,19 à 0,41, les centres de 24,8 à 31,7**. Recommandation : ne pas l'allumer dans la référence avant que `design-equilibrage` ait dit ce qui doit remplacer le défenseur trop parfait (tirs contrés, tacles, fautes, retour du bloc).
2. `interception.taux` (4,3 par seconde) : niveau « probable » ; deux sources divergent (4,3 et 3,99) ; la valeur n'est pas une mesure de footballeur (modèles de contrôle du terrain).
3. Le rayon de la corde est `controle.rayon` (1 m), « un joueur de 1,80 m tend le pied à environ 1 m de son centre » (fiche 03, 2.4 : SANS SOURCE).

### Ce qui n'est pas fait

- **Le gardien qui repousse trop souvent derrière la ligne** (28 % de ses arrêts pour 9,5 % dans le réel) : mesuré, non corrigé (hors de la consigne de ce lot : mesure seulement). Le réel est un ordre de grandeur Wyscout.
- **L'erreur de passe trop petite** (11 % de passes non reçues pour 15 % dans le réel, dont presque aucune sans défenseur) : vue, non mesurée.
- Pas mesuré sur 200 graines : seize graines, une seule valeur de taux ; aucun balayage du taux.
- Les compteurs de R246 ne sont pas affichés par `./simu match` (testés seulement) ; le journal ne note pas la passe manquée (le contact qui n'a pas lieu n'est pas un événement).
- Pas de spécification dans `specs/` ni de situation à clé `regles_allumees` : la scène des tests est `s22`, modifiée dans une copie.

**Retour d'expérience.** (a) **Une mesure de portée se vérifie contre le moteur** : le premier modèle (course à l'arrêt, sans réaction) disait 37 % d'interceptions « hors de portée » ; avec la réaction de 0,7 s à vitesse gardée et la course lancée, 5,8 % : la photo d'un pas montre l'état après le pas, et les défenseurs courent déjà. (b) **Un composant corrigé peut en démasquer un autre** : R246 est le mécanisme réel et divise les interceptions par deux ; il fait monter les tirs de 53 % parce que les lots 19 à 35 ont réglé la défense en présence d'un défenseur trop parfait. Mesurer l'effet sur les tirs avant de recommander d'allumer. (c) **Compter les cas avant de coder** : 567 interceptions sur 4 graines, 72,4 % interceptées avec un défenseur à portée, une chance de toucher de 45 % à la corde de 1 m. (d) **Une consigne qui suppose un défaut se vérifie** : « des défenseurs trop loin » : non (5,8 %). (e) Le corner après un arrêt repoussé est trop fréquent dans le moteur (0,97 pour 0,43), pas trop rare : la consigne en supposait l'inverse.

## Le lot 37 : le tir de loin seulement quand la surface est encombrée (R247, 2026-12-26 : codé, éteint par défaut ; mesuré : les tirs de 25 m et plus passent de 8,4 à 3,8 par équipe et par match (réel 2,8) et les tirs de 23,4 à 19,3 ; mais les buts montent de 2,06 à 2,69 et les corners baissent de 4,06 à 2,44 : à ne pas allumer sans décision)

**Ce que la consigne demandait.** R246 (lot 36) corrige un mécanisme faux (passes interceptées 16,1 → 7,8 %), mais les tirs montent de 15,3 à 23,4 (réel 11,5 à 14), les penaltys à 0,41 (réel 0,15), les centres à 31,7. (1) Diagnostiquer sur journaux (graines 1 à 4, puis confirmer sur 16) d'où viennent les tirs en trop et ce qui, dans le vrai football, les empêche ; compter les cas avant de coder ; (2) coder une ou deux règles derrière des interrupteurs éteints, chacune avec son comportement réel et sa source ; (3) mesurer plus16 (plus15 + R246) contre plus16 + lot 37 sur les graines 1 à 8 puis 9 à 16. Tout ce qui suit se recalcule depuis `qualite/balayage/2026-12-23/` (liste en fin de section). Une seule règle est livrée : aucun second comportement à la fois sourcé et compté n'a été trouvé (voir « Ce qui n'est pas fait »).

### 1. La mesure d'abord

**1.1 Où sont les tirs en trop (graines 1 à 4, 8 équipes-matchs : plus15 sans R246 132 tirs, plus16 210 tirs).** Programmes : `specs/moteur-de-match/calculs/tirs_en_trop_lot_37.py` (`extraire` : une ligne par tir et une par passe, lues sur les trames ; le sens d'attaque vient de `debut_de_periode`) puis `tableaux_des_tirs_en_trop_lot_37.py` (les tableaux ci-dessous : `lot-37-diagnostic-tableaux-graines-1-a-4.txt`, fabriqués depuis `lot-37-diagnostic-tirs-plus15-graines-1-a-4.csv`, `...-passes-plus15-...`, `...-tirs-plus16-...`, `...-passes-plus16-...`). Un tir est écrit à sa fin : son état est lu sur la trame du pas d'avant.

| Ce qu'on compte (graines 1 à 4) | plus15 | plus16 | Écart |
|---|---|---|---|
| Tirs après une passe d'un partenaire | 90 | 161 | **+71 sur les +78 de tirs** |
| Tirs sans passe avant (prise de balle, coups de pied arrêtés) | 42 | 49 | +7 |
| Passe de départ dans le tiers offensif / médian | 54 / 36 | 107 / 54 | +53 / +18 |
| Passe de moins de 10 m | 18 | 49 | +31 |
| Passe latérale (gain vers le but entre −10 et +10 m) | 47 | 96 | +49 |
| Tir au plus 0,5 s après la réception | 60 | 114 | +54 |
| Chaîne de la passe : au moins une passe « frôlée » (un adversaire à moins de 1 m du ballon qui n'y touche pas) | 33 sur 90 | 114 sur 161 | +81 |
| Tirs sans défenseur de champ dans le triangle tireur-poteaux | 120 sur 132 | 194 sur 210 | 91 % et 92 % |
| Tirs de moins de 11 m / 11 à 18 / 18 à 25 / 25 m et plus | 19 / 41 / 13 / 59 | 26 / 65 / 40 / 79 | +7 / +24 / +27 / +20 |
| Dont tirs « de repli » de R230 à 25 m et plus | 44 | 57 | +13 |

Lecture : les tirs en trop sont des tirs après une passe courte et latérale, jouée dans le tiers offensif, près du bord de la surface, et pris dans la demi-seconde qui suit la réception. R246 laisse passer ces passes (les « frôlées » : 33 → 114 chaînes) ; ce que le moteur en fait, c'est un tir. Ce n'est pas la cause à elle seule : le « frôlé » du détecteur existe aussi sans R246 (faux positifs de l'ordre de 8 % des passes reçues). Les passes précises par équipe et par match, du tiers offensif vers le tiers offensif : 42,0 → 74,4 ; du tiers médian vers l'offensif : 55,6 → 67,0 (`lot-37-diagnostic-tableaux-graines-1-a-4.txt`, dernier tableau). Les passes arrivant dans le dernier tiers (précises) : réel 93,2 (`lot-37-entrees-et-tirs-wyscout.txt`), plus15 97,6, plus16 141,5 ; tirs par passe précise arrivant dans ce tiers : réel 0,119 (fichier Wyscout), plus15 0,169 (16,50 tirs ÷ 97,6), plus16 0,186 (26,25 ÷ 141,5).

**1.2 Ce que fait le réel avant un tir** (Wyscout, 1 826 matchs, 40 461 tirs ; `tirs_wyscout_lot_37.py`, `lot-37-tirs-wyscout.txt`) : 11,08 tirs par équipe et par match ; 59,0 % pris dans la surface (6,5), 41,0 % dehors (4,5) ; **contrés : 23,6 % (18,6 % dans la surface, 30,8 % dehors)** ; l'événement de la même équipe juste avant le tir est une passe d'un partenaire dans 46,2 % des cas et un duel dans 38,3 % ; le délai entre le début de la passe et le tir est de 1,6 s en médiane dans la surface et de 2,1 s dehors. **Mise en garde** : « Duel » (Wyscout) n'a pas d'équivalent exact dans le moteur (3 % de tirs précédés d'un duel d'équipe) : cette comparaison n'est pas à armes égales, elle est notée sans être codée. Passes entrant dans la surface (`entrees_et_tirs_wyscout_lot_37.py`) : réel 12,1 tentées et 6,84 reçues par équipe et par match ; plus15 10,25 et 7,03, plus16 13,09 et 9,94 (colonnes `passes_entrant_surface` et `..._recues` de `lot-36.csv` et `lot-36-graines-9-16.csv`).

**1.3 Le moteur par bande de distance** (16 graines, par équipe et par match ; réel = part de la fiche `recherche/statistiques/09c-wyscout-tirs-par-distance.md` × 11,08) :

| Tirs | plus15 | plus16 (+ R246) | Réel |
|---|---|---|---|
| moins de 11 m | 1,78 | 2,69 | 2,1 |
| 11 à 18 m | 5,75 | 8,66 | 3,9 |
| 18 à 25 m | 1,53 | 3,62 | 2,4 |
| 25 m et plus | **6,19** | **8,41** | 2,8 |
| Total | 15,25 | 23,38 | 11,08 (Wyscout) ; 11,5 à 14 (FBref) |

**Le tireur est réaliste ; c'est le nombre de tirs qui ne l'est pas** (`calibration_du_tireur_lot_37.py`, `lot-37-calibration-du-tireur-r246-16-graines.txt`, 748 tirs de 16 journaux) : buts par tir, moins de 11 m 24,4 % [16,6 ; 34,5] (réel 26,8) ; 11 à 18 m 9,7 % [6,8 ; 13,8] (11,3) ; 18 à 25 m 6,9 % [3,5 ; 13,0] (4,7) ; 25 m et plus 3,3 % [1,8 ; 6,2] (2,1). Un point à noter, sans l'avoir creusé : pour les tirs que le tireur croit à 5-10 % (366 tirs), il en marque 1,4 % [0,6 ; 3,2].

**1.4 Qui sème les tirs de loin : R230** (lot 26, `LesTirsDeLoin.cs` : un porteur libre à 25 m ou plus du but tire avec une probabilité `tir_loin.probabilite` (0,12) × (0,5 + notes de tir), quelles que soient les notes, étiquette `repli: oui`). Sur 16 graines plus16 : **194 des 269 tirs de 25 m et plus (72 % ; 6 tirs de 25 m et plus ont un champ `repli` vide dans les journaux, non expliqués) sont des tirs de R230, 0 but, chance estimée moyenne 5,3 %** ; les 69 autres (note) marquent 9 buts, chance estimée 13,4 %. **Retirer R230 de plus16 (graines 1 à 8, `lot-37-sans-r230-tirs-de-loin.csv`) : 18,25 tirs, 25 m et plus : 2,5 (réel 2,8)** ; retirer R245 donne 22,06 tirs et R244 24,38 (`lot-37-sans-r245-...csv`, `lot-37-sans-r244-...csv`, à comparer aux 24,50 de plus16 : R244 ne bouge pas les tirs, R245 en enlève 2,4).

**1.5 Ce que dit la source de R230, et ce qui n'a pas été codé.** La fiche `recherche/tactique/06` (S4/S5) donne le tir de loin comme un choix de repli « quand l'espace devant le tireur est libre **et que la surface est encombrée** » ; R230 n'a codé que le premier terme. Mesuré sur les 57 tirs de repli de 25 m et plus des graines 1 à 4 de plus16 (`tirs_de_repli_et_surface_lot_37.py`, `lot-37-tirs-de-repli-et-surface-plus16-graines-1-a-4.txt`) : **surface vide (aucun défenseur de champ) : 34 (60 %) ; 1 ou 2 défenseurs : 10 ; 3 ou plus : 13 (23 %)**. Les tirs de repli sont donc, en majorité, des tirs pris alors que la surface est vide : le contraire de la source. Les 81 % de tirs de R230 sans partenaire libre devant (`tirs_de_loin_options_lot_37.py`, `lot-37-tirs-de-loin-options-plus16-graines-1-a-4.csv`) montrent que le premier terme du repli (pas de meilleure option) est déjà respecté.

Pas codé : (a) le tir de loin tardif : parmi les tirs pris dehors après une passe d'un partenaire, 73,9 % sont pris plus de 1,5 s après le début de la passe dans le réel (`lot-37-tirs-wyscout.txt`, parts de 26,1 % jusqu'à 1,5 s) et 36 sur 101 dans le moteur plus16, graines 1 à 4 (`lot-37-diagnostic-tirs-plus16-graines-1-a-4.csv`, colonnes `surface` = 0 et `delai_passe_tir`) : la valeur seuil n'a pas de source, rien de codé ; (b) les dribbles : le moteur en fait 3,69 par équipe et par match avec R246 (2,62 sans, colonne `dribbles`) pour 15,7 à 18,8 tentés dans le réel (`recherche/statistiques/05-reperes-fiche-d-arret.md`, FBref/Opta 2023-24) : constaté, non corrigé ; (c) le jeu de construction : le moteur lance 8,6 % de ses passes depuis le tiers défensif, 67,2 % du médian et 24,3 % de l'offensif (`lot-37-passes-16-graines.md`), et 14,6 passes par équipe et par match de défenseur à défenseur (`lot-37-diagnostic-tableaux-graines-1-a-4.txt`) : je n'ai pas de repère réel recalculé pour cette répartition, **hypothèse** : le territoire est trop haut ; à mesurer sur Wyscout avant de conclure ; non corrigé.

### 2. La règle (`src/Match.Agents.Decision/LeLot37.cs`, `LesTirsDeLoin.cs`, interrupteur dans `src/Match.Agents.Etat/InterrupteursDuLot37.cs`)

**R247, le tir de loin de repli seulement si la surface est encombrée** (clé `r247-tir-de-loin-surface-encombree`, `AvecTirDeLoinSurfaceEncombree`). R230 ne fait tirer le porteur libre à 25 m ou plus que si **au moins `tir_loin.defenseurs_surface_min` adversaires de champ sont dans la surface de réparation** qu'il vise : abscisse au plus à 16,5 m de la ligne de but (`ModeleDuTir.ProfondeurDeLaSurface`), à moins de 20,16 m de l'axe (`DemiLargeurDeLaSurface`) ; le gardien ne compte pas ; ceux qui sont devant la surface non plus. Source : fiche `recherche/tactique/06`, synthèse de la fiche, le second terme du repli (« la surface est encombrée »). **Le hasard** : le tirage de R230 n'est pas consommé quand la règle l'interdit (la condition est testée avant le tirage) ; **conséquence mesurée** : les matchs divergent du moment où un porteur libre à 25 m a la surface vide (graine 1 : au pas 373, minute 0,6), les paires de graines ne sont pas des paires de matchs. Sans R230 allumée, R247 ne fait rien (test). **Une valeur nouvelle** dans `donnees/reglages/agents.json` : `tir_loin.defenseurs_surface_min` = 3 (**335 réglages**), unité « joueurs », lue par la Décision (`ReglagesLusParLaDecision`), refusée hors de 0 à 10 ; **la valeur 3 est SANS SOURCE** (reprise de `tir.cone_plein`, 3 adversaires : point L37-1, à valider ; la source dit « encombrée », pas combien).

### 3. Éteint dans le jeu, et pour le regarder

**Éteint dans le jeu** (vérifié le 2026-12-26, après le code et en fin de lot) : `./simu match --graine 42` donne `Empreinte : 6adb.4c65.52ef` et la 18 `6902.564c.223a`. plus16 garde les empreintes du lot 36 (colonne `empreinte` de `lot-37.csv`, graines 1 à 8 : `662c.808e.6c6d`, `f13e.799a.01a6`, `b3b5.1420.4817`, `1dff.9bb9.63ea`, `8a24.1c71.6d20`, `94c0.1d3e.9154`, `03a7.e856.47be`, `4de5.5cd1.f13d` ; graines 9 à 16 : `6049.d174.9376`, `b658.0fba.b2e3`, `a55d.f4bb.5529`, `ba7c.9eae.7c54`, `d5d2.3b25.14ff`, `d9a0.1ce3.7f5b`, `b9bf.c512.5296`, `040c.e471.5095`). Avec R247 : graines 1 à 8 `eaae.e693.e8bf`, `dea3.4783.8ac4`, `196e.01bd.01a6`, `c6b9.54de.bc15`, `66a2.3df4.b7f4`, `0eb2.5be7.2a7f`, `6b79.6e64.b2ee`, `37a8.2c33.a93d` ; graines 9 à 16 `ccc0.39f0.3135`, `f710.7694.1aae`, `0570.1e2b.6e97`, `b144.4732.7e35`, `427e.cc0f.03cb`, `905c.210b.a6f5`, `d4df.0e48.c1b8`, `9fd5.2320.94c1`. La liste de plus16 + R247 : `qualite/balayage/2026-12-23/candidate-plus17-r247.txt`.

**Pour le regarder** (graine 1, une minute et demie de calcul ; depuis la racine du dépôt puis `jeu/`) :

```
L=$(tr -d '\n' < qualite/balayage/2026-12-23/candidate-plus16-r246.txt); cd jeu
./simu rejouer --graine 1 --a 06:40 --lots "$L" --sans-ouvrir
./simu rejouer --graine 1 --a 30:30 --lots "$L,r247-tir-de-loin-surface-encombree" --sans-ouvrir
```

La première (`Empreinte du match rejoué : 662c.808e.6c6d` ; « Identique au journal enregistré : NON » si le journal sur le disque vient d'une autre configuration, ce qui est normal : l'empreinte du rejoué est celle qui compte) : au pas 4003 (minute **06:40**), le rond 9 de A, libre en (34,98 ; 21,45), à 27,7 m du but et à 9,2 m de l'adversaire le plus proche, **tire avec la surface vide** (aucun défenseur de champ dedans ; `"repli":"oui"`, `"issue":"non_cadre"`) : sur les 14 tirs de repli de cette graine avec R246 seule, 10 sont dans ce cas et le tir de la minute 6:40 est le premier ; on le relit avec `python3 -I specs/moteur-de-match/calculs/tirs_de_repli_et_surface_lot_37.py jeu/sorties/matchs/match-1.journal.jsonl` juste après la première commande (le journal qu'elle écrit contient les positions). La seconde (`Empreinte : eaae.e693.e8bf`, « Identique au journal enregistré : OUI »), avec R247 : **un seul tir de repli dans tout le match**, au pas 18319 (minute **30:32**), le rond 7 de B en (−25,29 ; 1,4), à 27,2 m du but : **5 défenseurs de champ dans la surface**, ce qui est le cas où le tir de repli est conservé (`"repli":"oui"`, `"issue":"non_cadre"`). Les deux matchs ne sont pas les mêmes à partir de la minute 0,6 (voir R247, le hasard) : ce qu'on compare est le nombre de tirs de repli (14 puis 1) et la surface au moment du tir (vide puis encombrée), pas le même instant.

### 4. Ce que ça donne (mesure du 2026-12-26 ; scénario `base`, par équipe et par match, intervalle à 95 % de la moyenne ; `./simu balayage --plan lot-37 --graines 1-8 --nom lot-37` puis `--graines 9-16 --nom lot-37-graines-9-16` ; `python3 -I specs/moteur-de-match/calculs/resume_du_lot_37.py qualite/balayage/2026-12-23/lot-37.csv qualite/balayage/2026-12-23/lot-37-graines-9-16.csv` (copie : `lot-37-resume.txt`) ; passes : journaux des graines 1 à 16 des deux configurations, `comparer_lot_30.py extraire` puis `comparer_lot_36.py qualite/balayage/2026-12-23/lot-37-passes.csv` (copie : `lot-37-passes-16-graines.md`))

| 16 graines | plus16 | plus16 + R247 | Réel |
|---|---|---|---|
| **Tirs** | 23,38 [21,24 ; 25,51] | **19,34 [17,69 ; 20,99]** | 11,5 à 14 |
| Tirs cadrés / contrés | 6,09 / 4,41 (18,9 %) | 6,34 / 3,81 (19,7 %) | contrés 23,6 % (Wyscout) |
| Tirs dans la surface / dehors | 11,41 / 11,97 | 12,34 / 7,00 | 6,5 / 4,5 |
| Tirs de moins de 11 m / 11 à 18 / 18 à 25 / 25 m et plus | 2,69 / 8,66 / 3,62 / **8,41** | 3,06 / **9,75** / 2,75 / **3,78** | 2,1 / 3,9 / 2,4 / 2,8 |
| **Buts** | 2,06 [1,53 ; 2,60] | **2,69 [2,14 ; 3,24]** | 1,3 |
| Buts par tir, moins de 11 m | 24,4 % [16,6 ; 34,5] | **41,8 % [32,6 ; 51,7]** | 26,8 % |
| Penaltys | 0,41 [0,20 ; 0,61] | 0,22 [0,04 ; 0,40] | 0,15 |
| Centres | 31,72 [30,30 ; 33,14] | 32,75 [30,42 ; 35,08] | 17 à 18 |
| **Corners** | 4,06 [3,39 ; 4,74] | **2,44 [1,71 ; 3,17]** | 4,7 à 5,4 |
| Fautes | 12,03 | 11,78 | 11 à 13 |
| Tacles | 17,47 | 15,38 | 15 à 18 |
| Passes (hors centres, par équipe et par match) | 453 | 457 | 409 |
| Précision des passes | 88,6 % [88,1 ; 89,1] | 88,5 % [88,0 ; 89,0] | 84,7 % |
| Passes interceptées | 7,8 % [7,4 ; 8,2] | 7,5 % [7,1 ; 8,0] | au moins 5,1 % |
| Sorties de but (coups de pied de but) | 17,12 | 12,16 | |
| Passes entrant dans la surface : tentées / reçues | 13,09 / 9,94 | 14,06 / 10,03 | 12,1 / 6,84 |
| Dribbles tentés | 3,69 | 4,31 | 15,7 à 18,8 |

Graines 1 à 8 puis 9 à 16, plus16 contre plus16 + R247 : tirs 24,50 et 22,25 contre 19,69 et 19,00 ; buts 2,31 et 1,81 contre 2,19 et 3,19 ; corners 3,88 et 4,25 contre 3,12 et 1,75 ; penaltys 0,44 et 0,38 contre 0,12 et 0,31 : les tirs baissent dans les deux séries, les corners aussi ; les buts montent surtout sur 9 à 16.

**Ce que disent ces chiffres** (pas de « suit le réel » : une zone sur quatre seulement s'en approche).

1. **R247 fait ce qu'on lui demande**, sans réglage de cible : les tirs de 25 m et plus passent de 8,41 à 3,78 (réel 2,8 ; l'écart restant, 3,78 pour 2,8, n'est pas testé), les tirs dehors de 11,97 à 7,00 (réel 4,5), les passes ne changent pas (précision 88,6 → 88,5 %, interceptées 7,8 → 7,5 %, `lot-37-passes-16-graines.md`).
2. **Elle ne ramène pas les tirs au réel** : 19,34 pour 11,5 à 14. Le surplus est maintenant dans la surface et à 11-18 m : 9,75 pour 3,9, et 3,06 à moins de 11 m pour 2,1. Aucune cause sourcée n'a été trouvée pour ce surplus : **hypothèse** (non mesurée) : tirs pris après une passe « frôlée » (1.1) que le défenseur ne contrait pas.
3. **Régressions** : les buts montent (2,06 → 2,69 ; intervalles qui se recouvrent) parce que la part de buts à moins de 11 m monte (24,4 → 41,8 %, intervalles qui se recouvrent à peine : [16,6 ; 34,5] et [32,6 ; 51,7]) ; **les corners baissent (4,06 → 2,44, intervalles [3,39 ; 4,74] et [1,71 ; 3,17] qui ne se recouvrent pas)** : les tirs de loin, contrés ou déviés, faisaient des corners. Comme R246 avait fait remonter les corners de 2,38 à 4,06, R247 défait ce que R246 avait réparé. La conversion de près et la direction des ballons repoussés sont du ressort de `design-equilibrage` : signalé.
4. **Les tacles baissent (17,47 → 15,38)** : encore dans la fourchette 15 à 18, au bord.

### Les tests

`tests/Match.Agents/TestsDuLot37.cs` (**9 cas** : 8 faits et un à deux valeurs). La scène est `s18-tirs-de-loin-1` (A7 libre à 30 m, `tir_loin.probabilite` à 1, des adversaires posés immobiles dans la surface) : la surface vide (R230 seule fait tirer ; avec R247 il ne tire pas et la partie est celle de R230 éteinte) ; la surface encombrée (3 adversaires : il tire, repli « oui », même empreinte que R230 seule) ; le compte et le réglage (2 adversaires ne suffisent pas ; minimum 2 : il tire ; minimum 0 : il tire surface vide) ; seule la surface compte (3 adversaires devant la ligne de 16,5 m, ou le gardien seul avec un minimum de 1 : pas de tir) ; sans R230, R247 ne change rien ; l'interrupteur sur un match (graine 42 : `6adb.4c65.52ef` éteint, et R247 seule aussi ; R230 + R247 : une autre empreinte) ; la clé, le plan `lot-37`, la valeur 3 du fichier ; la valeur refusée (−1 et 11, en français, avec la clé).

**Les tests lancés** (2026-12-26, après toutes les modifications) : `TestsDuLot37`, `TestsDuLot26`, `TestsDuLot36`, `TestsDeLaPhysiqueMinimale`, `TestsDesDonneesDuMoteurAgents`, `TestsDuMoteurAgents` : **138 cas, 138 réussis** (sortie : `Passed!  - Failed: 0, Passed: 138, Skipped: 0, Total: 138`) ; `TestsDuLot37` seul : 9 cas, 9 réussis. La suite complète n'a pas été lancée (consigne). Build : 0 erreur, aucun avertissement dans le code ; les 4 avertissements xUnit des tests (`TestsDeLUsure.cs`, `TestsDeLAnticipation.cs`, `TestsDuPressingSurLaPasse.cs`, `TestsDuLot15.cs`) étaient déjà là. Dossiers `/tmp/simu-tests-*` : 0 avant, 38 après, tous vidés. **Contrôle par mutation : non fait.**

### Modules touchés

- Décision : `src/Match.Agents.Decision/LeLot37.cs` (nouveau : le compte des défenseurs de champ dans la surface, la lecture du réglage), `LesTirsDeLoin.cs` (un test avant le tirage), `DecisionDesJoueurs.cs` (l'appel de la lecture du réglage).
- État : `src/Match.Agents.Etat/InterrupteursDuLot37.cs` (nouveau). `src/Match.Agents/MoteurAgents.cs` (`AvecTirDeLoinSurfaceEncombree`, `Lot37`), `NomsDesReglages.cs` et `donnees/reglages/agents.json` (une valeur : `tir_loin.defenseurs_surface_min` ; **335** en tout).
- `src/Commande/Balayage/Interrupteurs.cs` (la clé), `Plans.cs` (le plan `lot-37` : plus16, plus16 + R247).
- Tests retouchés pour le compte des réglages (334 → 335) : `tests/Donnees/TestsDesDonneesDuMoteurAgents.cs`, `tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`, `tests/Match.Agents/TestsDuMoteurAgents.cs`. Les descriptions plus haut qui disent 334 (lot 36) sont celles du jour où elles ont été écrites.
- Aucun module de la Physique ni de l'affichage.
- Programmes gardés (`specs/moteur-de-match/calculs/`) : `tirs_en_trop_lot_37.py`, `tableaux_des_tirs_en_trop_lot_37.py`, `tirs_wyscout_lot_37.py`, `entrees_et_tirs_wyscout_lot_37.py`, `tirs_de_loin_options_lot_37.py`, `tirs_de_repli_et_surface_lot_37.py`, `calibration_du_tireur_lot_37.py`, `resume_du_lot_37.py` (et `comparer_lot_30.py`, `comparer_lot_36.py` réutilisés). Données (`qualite/balayage/2026-12-23/`) : `lot-37.csv`, `lot-37-graines-9-16.csv`, `lot-37-resume.txt`, `lot-37-passes.csv`, `lot-37-passes-16-graines.md`, `lot-37-sans-r230-tirs-de-loin.csv`, `lot-37-sans-r244-passe-devant-sans-attendre.csv`, `lot-37-sans-r245-tir-devant-sans-attendre.csv`, `lot-37-diagnostic-*` (tirs, passes, tableaux, graines 1 à 4), `lot-37-tirs-de-loin-options-plus16-graines-1-a-4.csv`, `lot-37-tirs-de-repli-et-surface-plus16-graines-1-a-4.txt`, `lot-37-calibration-du-tireur-r246-16-graines.txt`, `lot-37-tirs-wyscout.txt`, `lot-37-entrees-et-tirs-wyscout.txt`, `candidate-plus17-r247.txt`.

### Lectures à valider (À VALIDER PAR RAPHAËL)

1. **Allumer R247 ou la laisser éteinte** : elle reproduit le second terme du repli de la fiche tactique 06 et ramène les tirs de loin à 3,78 (réel 2,8), mais **les buts montent (+0,63), les corners baissent (−1,6)** et la conversion à moins de 11 m monte à 41,8 %. Recommandation : ne pas l'allumer dans la référence avant que `design-equilibrage` ait regardé la conversion de près et les corners.
2. **`tir_loin.defenseurs_surface_min` = 3 : SANS SOURCE (L37-1).** La source dit « surface encombrée », pas combien. 3 est repris de `tir.cone_plein`. Le compte est à valider ; la règle ne vaut pas plus que cette valeur.
3. **« Surface encombrée » est une hypothèse non mesurée** : la fiche 06 (l. 24 et 34) demande de valider ces déclencheurs comme hypothèses.
4. **Un seul comportement livré** : le doc ne dit rien du tir de loin tardif ni du bloc qui revient ; rien n'a été décidé à sa place.

### Ce qui n'est pas fait

- **Le surplus de tirs à 11-18 m** (9,75 pour 3,9) : vu, cause non trouvée ; non corrigé. R245 y compte 2,4 tirs (graines 1 à 8) ; R244 aucun.
- **Les dribbles** (3,7 pour 15,7 à 18,8) et **le jeu de construction** (passes depuis le tiers défensif 8,6 % pour 30 %) : constatés, non corrigés.
- **Le tir de loin tardif** (pris plus de 1,5 s après la passe : 74 % dans le réel, 36 % dans le moteur) : non codé, pas de seuil sourcé.
- Pas mesuré sur 200 graines ; une seule valeur du compte (3), aucun balayage de cette valeur (ce serait régler un chiffre sur un résultat).
- **Le tirage n'est pas consommé quand R247 interdit le tir** : les matchs allumé et éteint divergent dès la première occasion, et les 16 graines ne sont pas des paires. Un tirage consommé quand même avant le veto aurait gardé les matchs alignés.
- Pas de situation dans `specs/` ni de clé `regles_allumees` : la scène des tests est `s18-tirs-de-loin-1`.

**Retour d'expérience.** (a) **Compter les cas avant de coder** a désigné la bonne règle : sur 4 graines, +71 des +78 tirs suivent une passe, et sur 57 tirs de repli de 25 m et plus, 34 sont pris surface vide ; sans ce décompte, on aurait réglé la probabilité de R230 (13 sur 13 sur les tirs, un réglage isolé). (b) **Une règle qui n'a codé qu'un terme de sa source se retrouve en lisant la source** : R230 disait « espace libre ET surface encombrée » et n'avait que le premier terme ; R247 complète le second. (c) **Une règle qui coupe 17 % des tirs déplace la défense du jeu** : les buts, les corners et la conversion de près bougent plus que les tirs ; mesurer tout, pas seulement la cible. (d) **Un veto avant le tirage casse l'appariement des graines** : la graine 1 diverge au pas 373, avant le premier tir retiré ; la prochaine fois, tirer d'abord, refuser ensuite, pour que l'écart entre deux configurations soit celui de la règle. (e) **Mon propre détecteur de passes « frôlées » a un faux positif d'environ 8 %** : à utiliser en comparaison, pas en valeur absolue. (f) **Les intervalles de 8 graines sont larges** : seize graines ne séparent ni les buts ni la conversion de près ; ne rien conclure d'un chiffre isolé (41,8 % vs 24,4 % se touchent presque).

## Le lot du moteur à agents (tâche 1.5b)

```
./simu lot --matchs 100
```

C'est le constat de l'étape 1. La commande joue **100 matchs de chacun des 13 scénarios** que nomme `../specs/equilibrage/seuils.md` (`base`, puis six paires : hauteur du bloc, compacité, largeur du bloc, relance, tirs de loin, largeur en progression), soit 1 300 matchs, sur les mêmes graines 1 à 100. Elle mesure chaque match et affiche **vingt lignes**, une par test du fichier des seuils.

**Combien de temps.** Mesuré dans la session Linux où elle a été écrite (4 cœurs) : `--matchs 100` a pris 8 min 43 s (10 min 12 s à la tâche 2.2b, 22 min 56 s à la tâche 2.1e, 38 min 45 s depuis sa retouche : chaque joueur qui court vers un ballon qui roule rejoue deux fois sa course pas à pas, jusqu'au passage du ballon, pour chaque point essayé ; 41 min 23 s depuis la tâche 2.2 « usure » du 2026-12-12, 41 min 12 s juste avant : les matchs bloqués, où rien ne bougeait, se jouaient vite ; **102 min 59 s depuis la tâche 2.2, étape 3**, mesuré alors que d'autres calculs tournaient en même temps sur la machine pendant une partie du lot : compte entre une heure et demie et deux heures, voir « Un seul défenseur au ballon »). `--matchs 1000` (13 000 matchs) n'a pas été lancé en entier ; au même rythme, il prendrait environ 15 à 17 heures sur cette machine (6 h 30 avant la tâche 2.2, étape 3). Sur ton Mac, la durée sera différente (elle dépend du nombre de cœurs). La commande affiche `Durée estimée de ce lot : environ …` après la deuxième vague de matchs (un match par cœur et par vague) : la première vague, ralentie par le démarrage, n'est pas comptée dans l'estimation, mais ses matchs sont gardés. Elle refait l'estimation au premier dixième. L'écran affiche `Avancement : 130 / 1300` à chaque dixième.

**Comment lire les vingt lignes.**

- **Six lignes à fourchette** (`ETA1` à `ETA4`, `FRA1`, `FRA2`) : le nombre mesuré et la fourchette du football réel. Elles sont **affichées mais ne comptent pas** : le verdict dit `ROUGE ; hors compte avant l'étape 2`. Elles ne compteront qu'à partir de l'étape 2 (décision du 2026-12-10 : à l'étape 1, rien n'arrête le porteur du ballon, ces six nombres sont attendus hors fourchette).
- **Quatorze lignes de sens** : la colonne `Mesuré` donne la grandeur dans le premier scénario, dans le second, et l'écart (second moins premier). La colonne `Attendu` dit le sens voulu. Le verdict est `VERT (10 paquets sur 10)` si l'écart va dans le bon sens dans **les dix paquets** de graines (100 matchs en dix paquets de 10 ; 1 000 matchs en dix paquets de 100) ; sinon `ROUGE (8 paquets sur 10)` : un seul paquet à l'envers suffit. Une égalité n'est pas dans le bon sens. Si la grandeur n'existe pas dans un paquet (aucun tir, par exemple), la ligne est `NON MESURÉ`, jamais verte.
- **La ligne « N verts sur M »** ne compte que les quatorze lignes de sens (« 13 verts sur 14 »), puis dit combien de lignes sont affichées hors compte.
- **`Contrôle du code`** : doit dire `anomalies techniques 0, attendu 0. CORRECT`. Sinon, copie tout l'écran et donne-le au CEO.
- **Le porteur bloqué** (depuis le 2026-12-12, spécification sous R45) : la ligne suivante compte, sur les 1 300 matchs, ceux où un joueur a gardé le ballon plus de 300 pas (30 secondes de jeu) d'affilée : `Contrôle du code (hors compte) : matchs avec un porteur bloqué (possession de plus de 300 pas) 0 sur 1300, attendu 0. CORRECT`. Puis `Plus longue possession du lot : … pas (graine …, scénario …)` et `Graines concernées : aucune.` Une graine citée là est un match à rejouer (`./simu rejouer --graine N`) : copie la ligne et donne-la au CEO. Avant la règle de l'usure (même lot, `temporisation.usure` à 0), la ligne disait `179 sur 1300` : 196 porteurs bloqués, dont 14 matchs du scénario `base` (parmi eux les graines 8, 10, 18 et 42), jusqu'à 16 642 pas.

**Ce qui s'écrit dans `sorties/lots/lot-agents-tous-graines-1-a-100/`** : `tableau.txt` (le tableau), `matchs.csv` (une ligne par match et par scénario, 33 mesures entières de plus que pour le factice, dont depuis le 2026-12-12 `porteurs_bloques` et `plus_longue_possession_pas`), `paquets.csv` (une ligne par test de sens et par paquet : les deux valeurs, l'écart, `oui` ou `non`). Depuis la tâche 2.1e, aussi `compteurs-course-au-ballon.txt` : les choix « attend » et « attaque » par motif et le filet de la course au ballon (R57), comptés pendant le jeu, hors du journal ; ils ne servent à aucun verdict. Les deux derniers s'ouvrent dans Numbers ou Excel ; `paquets.csv` montre quel paquet est à l'envers.

**Ce que tu peux contrôler toi-même.**

1. L'empreinte des seuils (`Seuils lus dans : … (empreinte …)`) change si on touche au fichier des seuils : un test ne peut pas devenir vert en changeant son seuil sans que cela se voie.
2. Relance le même lot : tout est identique au caractère près, sauf les lignes `Durée estimée` et `Durée de ce lot`.
3. Pour vérifier une mesure sans faire confiance au code du jeu : `./simu match --graine 3 --scenario bloc-large`, puis, depuis la racine du dépôt, `python3 specs/equilibrage/mesures_de_controle.py jeu/sorties/matchs/match-3.journal.jsonl jeu/sorties/lots/lot-agents-tous-graines-1-a-100/matchs.csv bloc-large` : un programme écrit à part recalcule les 31 mesures de ce match depuis son journal et doit finir par `RÉSULTAT : aucun écart`.
4. Pour lire un taux « de justesse » : `python3 specs/equilibrage/wilson.py jeu/sorties/lots/lot-agents-tous-graines-1-a-100/matchs.csv` donne l'intervalle de Wilson à 95 % de `ETA2`, `FRA1` et `ETA4`.

**Limites.** `--scenario` est refusé avec le moteur à agents (le lot joue les scénarios du fichier des seuils) ; `--premiere-graine` marche. Un lot de moins de 10 matchs ne peut pas être découpé en dix paquets : les quatorze lignes de sens sont `NON MESURÉ`. Un test de sens fondé sur un événement rare (les centres, `SOU-C5b`) peut être ROUGE à 100 matchs sans que rien soit cassé : dix matchs par paquet donnent six à dix centres, et un tirage à égalité suffit. Le constat complet est `--matchs 1000`. **Sous 1 000 matchs, un test de sens ROUGE s'affiche `ROUGE (8 paquets sur 10) ; à confirmer à 1 000`** : un test de sens ne se déclare rouge qu'à 1 000 matchs (il reste compté rouge dans `N verts sur M`).

**Ne rejouer qu'un test** : `./simu lot --matchs 1000 --seulement SOU-C5b` ne joue que les scénarios dont ce test a besoin (ici `bloc-etroit` et `bloc-large`) et n'affiche que sa ligne, avec la mention `Lot partiel`. Il s'écrit dans `sorties/lots/lot-agents-seulement-SOU-C5b-graines-1-a-1000/`. Un nom inconnu arrête la commande avant de jouer et donne la liste des tests. Ce lot ne remplace pas le constat complet.

## Le lot différencié : le tableau de bord du chantier 0 (outil de mesure, 2026-12-20)

Pourquoi : le lot ordinaire joue deux équipes identiques. Il ne dit donc pas si le moteur sait faire gagner la meilleure équipe, et il ne mesure ni les possessions, ni la première touche, ni la conversion des tirs. Ce lot-ci joue **un scénario de mesure** (`donnees/mesure/differencie.json`) : l'équipe A est forte (attributs de 70 à 80, tactique de pressing haut, passes courtes), l'équipe B est faible (attributs de 30 à 40, bloc bas, jeu long). Les gardiens ont aussi des attributs différents (40 pour A, 80 pour B), **mais le moteur du jeu ne les lit pas** : son gardien est provisoire, identique des deux côtés. Le rapport le rappelle. Depuis D1 (2026-12-21), leurs fichiers écrivent aussi `reflexes` (40 pour A, 80 pour B) : cet attribut n'est lu qu'avec `--avec-tir-et-gardien` (R135). Sans cette option, le lot est le même qu'avant, match pour match (vérifié sur les 20 graines) ; avec elle, **les mesures des chantiers 2, 3 et 4 écrites dans ce LISEZMOI, faites avant D1, ne se retrouvent plus à l'identique**. **Rien ne change dans le jeu** : aucune règle, aucun réglage, aucune empreinte (les empreintes de la graine 42 et de la graine 18 sont les mêmes qu'avant).

Commande à copier : `./simu lot --matchs 20 --differencie` (environ 20 secondes sur 4 cœurs ; 200 matchs : environ 4 minutes, à lancer pour toute comparaison sérieuse).

Ce que tu dois voir : l'avancement, puis un rapport en neuf sections, puis `Contrôle du code : anomalies techniques 0, attendu 0. CORRECT`, deux lignes sur les fichiers écrits, et la durée.

1. **Domination** : matchs gagnés par A (avec intervalle de Wilson), buts, tirs, passes, part de possession.
2. **Par possession**, pour chaque équipe : durée (médiane, moyenne, 90e centile), passes par possession, pression moyenne du porteur, quart de terrain le plus avancé atteint, issue (but, tir, passe coupée, tacle, ballon libre, sortie).
3. **Première touche** : part des décisions du porteur prises à 7 pas (0,7 s) ou moins après l'obtention du ballon, et part des tirs décidés dans ces 0,7 s.
4. **Le tir** : conversion en buts par bande de distance et par bande d'angle d'ouverture, avec l'intervalle de Wilson, la part de tirs cadrés, l'estimation `p` du porteur (moyenne) et l'écart conversion moins `p`.
5. **Pression à la réception** : à la première décision après chaque réception, part de pression nulle, médiane de la distance de l'adversaire le plus proche, part à moins de 2 m.
6. **Passes** : part vers l'avant, latérales, vers l'arrière ; gain moyen ; longueur médiane ; changements d'aile (25 m de côté ou plus) ; passes de 30 m et plus.
7. **Fautes et duels** : fautes, duels au sol par déclencheur et issue, duels aériens, têtes sans duel.
8. **Défense sur le porteur** : cadreurs dépassés, allers-retours et changements de désignation (compteurs que le moteur tient hors du journal). Depuis le chantier 1 (2026-12-20), un bloc `Pressing sur la passe (R126 à R130 ; compteurs de la Décision, hors journal)` de cinq lignes : part des passes au sol avec un défenseur désigné pendant le trajet, première décision du receveur d'une passe au sol (adversaire à 2 m ou moins ; pression nulle), changements de désigné pendant un trajet par match, sorties perdues faute de couverture. Depuis le chantier 5 (2026-12-21), le dernier bloc sous cette section est `Contacts et duels (R170 à R173 ; compteurs hors journal, des signaux, jamais des cibles)`, six lignes, chantier éteint ou allumé (voir « Les contacts et les duels »).
9. **Dispersion entre matchs** : pour chaque métrique par match, la moyenne, l'écart-type et la demi-largeur de l'intervalle à 95 % de la moyenne. C'est ce qui dit si un écart entre deux lots est du bruit.

Comment lire : ce sont des **constats, jamais des cibles**. L'intervalle `[a ; b]` est celui de Wilson (le même calcul que `specs/equilibrage/wilson.py`) ; il suppose des essais indépendants, ce que les passes ou les tirs d'un même match ne sont pas : il est plus étroit que l'incertitude réelle, et l'écart-type entre matchs complète. Le format de chaque mesure est écrit dans `../specs/modele-de-donnees.md`, section 12.

Fichiers écrits : `sorties/lots/lot-agents-differencie-graines-1-a-20/rapport.txt` (le rapport) et `matchs.csv` (une ligne par match : graine, empreinte, puis les métriques de la section 9, pour un tableur). La ligne de durée n'est pas enregistrée.

**Avec le pressing sur la passe** (chantier 1, R126 à R130, éteint dans le jeu) : `./simu lot --matchs 20 --differencie --avec-pressing-sur-la-passe` joue les mêmes graines avec les cinq règles allumées. Le rapport dit en tête `Pressing sur la passe (R126 à R130) allumé par l'option --avec-pressing-sur-la-passe : éteint dans le jeu, ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option.` et s'écrit dans un autre dossier, `sorties/lots/lot-agents-differencie-pressing-sur-la-passe-graines-1-a-20/` : les deux rapports se comparent ligne à ligne. Mesure du 2026-12-20, graines 1 à 20, sans puis avec (des constats, jamais des cibles ; ± = demi-largeur à 95 % de la moyenne entre matchs) : passes au sol avec un désigné pendant le trajet 0 sur 20512, puis 2687 sur 21372 (12,6 % [12,1 ; 13,0]) ; première décision du receveur d'une passe au sol, adversaire à 2 m ou moins 9,2 % [8,8 ; 9,6] puis 9,9 % [9,5 ; 10,3] ; pression nulle 68,8 % [68,1 ; 69,4] puis 64,3 % [63,6 ; 65,0] ; pression nulle à toute réception (section 5) 55,7 % ± 1,0 puis 52,6 % ± 1,0 ; adversaire à moins de 2 m à toute réception 24,2 % ± 0,7 puis 24,3 % ± 0,6 (inchangé) ; allers-retours de désignation par match 22,7 ± 2,3 puis 25,1 ± 1,9 (dans le bruit) ; changements de désigné par match 233,1 puis 260,6 ; cadreurs dépassés 30,6 % puis 25,6 % des pas en cadrage ; passes de l'équipe B par match 451 ± 12 puis 491 ± 10 ; buts de A par match 88,5 ± 4,4 puis 91,2 ± 4,2, tirs de A 179,9 ± 7,5 puis 186,6 ± 6,6 (dans le bruit ; ces nombres anormaux sont ceux du chantier 2, le tir et le gardien). Changements de désigné pendant un trajet : 1,9 par match, dont 31 « plus à temps » en 20 matchs (le défaut connu 1 de la section « Le pressing sur la passe »).

**Avec le tir et le gardien** (chantier 2, R131 à R139, éteints dans le jeu) : `./simu lot --matchs 20 --differencie --avec-tir-et-gardien` joue les mêmes graines avec les neuf règles allumées. Le rapport dit en tête `Tir et gardien (R131 à R139) allumés par l'option --avec-tir-et-gardien : éteints dans le jeu, ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option.` et s'écrit dans `sorties/lots/lot-agents-differencie-tir-et-gardien-graines-1-a-20/`. La section 4 porte, dans les deux rapports, un bloc `Tir et gardien (R131 à R139 ; compteurs de la Physique, hors journal ; des signaux, jamais des cibles)` : tirs cadrés et arrêts (en tout et par hauteur), tirs du pied faible, tirs par part de vitesse et par surface, points visés, distance du gardien à sa ligne, ses pas en fermeture et en sortie. Option éteinte, les lignes y sont aussi : aucun tir du pied faible, la surface vaut `sans_surface`, tous les points visés sont « hors de la carte », aucun pas en fermeture ni en sortie. Mesure du 2026-12-21, graines 1 à 20, sans puis avec (des constats, jamais des cibles ; **aucune valeur n'a été ajustée pour les obtenir**) :

| Mesure | Sans l'option | Avec `--avec-tir-et-gardien` |
|---|---|---|
| Buts par match, A puis B | 88,5 puis 5,5 | 46,0 puis 5,1 |
| Tirs par match, A puis B | 179,9 puis 22,3 | 137,5 puis 19,7 |
| Tirs en tout | 4044 | 3143 |
| Conversion, moins de 6 m | 41,8 % (124 sur 297) | 91,7 % (11 sur 12) |
| Conversion, 6 à 12 m | 60,3 % (659 sur 1092) | 65,8 % (96 sur 146) |
| Conversion, 12 à 18 m | 42,4 % (1079 sur 2545) | 33,0 % (574 sur 1740) |
| Conversion, 18 à 25 m | 15,5 % (17 sur 110) | 25,3 % (275 sur 1085) |
| Conversion, 25 m et plus | aucun tir | 41,3 % (66 sur 160) |
| Tirs cadrés | 59,2 % [57,7 ; 60,7] (2395 sur 4044) | 60,5 % [58,8 ; 62,2] (1901 sur 3143) |
| Arrêts, sur les tirs cadrés | 23,1 % [21,5 ; 24,9] (554 sur 2395) | 46,6 % [44,3 ; 48,8] (885 sur 1901) |
| Écart conversion − p estimé, par bande | +10 à +30 points | −3 à −9 points |

Avec l'option encore : arrêts par hauteur, bas 45,6 % (790 sur 1733), mi-hauteur 55,6 % (85 sur 153), haut 66,7 % (10 sur 15) ; tirs du pied faible 8,9 % (279 sur 3143) ; 2876 tirs à pleine force au cou-de-pied, 237 à 0,8 et 29 à 0,6 de l'intérieur ; points visés à ras de terre, de la gauche du tireur à sa droite, `1117 114 25 8 7 8 27 97 1688` (les coins), 52 à mi-hauteur, aucun en haut ; par match, 1,1 pas en fermeture, 222 pas en sortie, 16,6 ballons pris en sortie. Ce que ça dit : le gardien arrête deux fois plus de tirs cadrés et les buts de l'équipe forte sont divisés par deux, mais **46 buts par match reste absurde** : l'équipe forte tire encore 137 fois par match, et ce chantier ne touche pas à ce qui amène au tir. Les tirs se prennent de plus loin (1245 à 18 m et plus, contre 110) et ceux de 25 m et plus entrent quatre fois sur dix (défaut connu 2 de la section « Le tir et le gardien »). Signalé à `qualite-realisme` et à `design-equilibrage`.

**Avec la défense collective** (chantier 4, R149 à R157, éteinte dans le jeu) : `./simu lot --matchs 20 --differencie --avec-pressing-sur-la-passe --avec-defense-collective` (avec ou sans les chantiers 2 et 3). Le rapport dit en tête `Défense collective (R149 à R157, avec les lots 1 et 2, R116 à R125) allumée par l'option --avec-defense-collective : éteinte dans le jeu, ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option.` La section 8 porte, dans tous les rapports, le bloc `Défense collective (R149 à R157 ; compteurs hors journal, des signaux, jamais des cibles)` : option éteinte, il dit `chantier éteint (par défaut), mêmes mesures.` Mesures et lecture : section « La défense collective ».

**Avec les corrections du diagnostic** (R158, R159, R160, R162, R163, éteintes dans le jeu ; R161 à part) : `./simu lot --matchs 20 --differencie --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic` (les quatre autres options sont exigées). Le rapport dit en tête `Corrections du diagnostic (R158, R159, R160, R162, R163 ; R161 à part, option --avec-sortie-gardee) allumées par l'option --avec-corrections-du-diagnostic : éteintes dans le jeu, ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option.` Avec `--avec-sortie-gardee` en plus (R161, critère non tenu, à récrire), une ligne `Sortie gardée (R161) allumée par l'option --avec-sortie-gardee […]` suit, et le rapport s'écrit dans un dossier à part (`…-corrections-du-diagnostic-sortie-gardee-graines-…`). La section 8 porte, dans tous les rapports, le bloc `Corrections du diagnostic (R158 à R163 ; compteurs hors journal, des signaux, jamais des cibles)` : option éteinte, il dit `lot éteint (par défaut), mêmes mesures.` Mesures et lecture : section « Le lot de corrections du diagnostic ».

Erreurs prévues (code de sortie 1, message en français, avec un exemple qui marche) : `--avec-pressing-sur-la-passe` ou `--avec-tir-et-gardien` sans `--differencie` ; `--avec-corrections-du-diagnostic` sans `--differencie` ou sans l'une des quatre options des chantiers 1 à 4 ; `--avec-sortie-gardee` sans `--avec-corrections-du-diagnostic` ; `--avec-valeur-du-jeu` sans `--avec-tir-et-gardien` ; `--avec-defense-collective` sans `--avec-pressing-sur-la-passe` ; `--differencie` avec `--seulement`, avec `--scenario`, avec `--moteur` autre que `agents`, ou si le fichier `donnees/mesure/differencie.json` manque. Code 1 aussi si un match du lot produit une anomalie technique (`DÉFAUT`).

Si tu vois autre chose : copie le message et donne-le au CEO.

## Ce qu'il faut vérifier avec `lot` (moteur factice)

```
./simu lot --matchs 1000 --moteur factice --scenario essai
```

Sans ces deux options, la commande prend le moteur à agents : voir la section suivante.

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

1. Lance `./simu lot --matchs 1000 --moteur factice --scenario essai` et garde la fenêtre ouverte : tu dois voir le tableau ci-dessus, `6 verts sur 6.`
2. Ouvre le fichier `donnees/factice/reglages.json` avec TextEdit (dans le Finder : clic droit sur le fichier, « Ouvrir avec », « TextEdit »).
3. Cherche la ligne `"ballon.hauteur_max": {`. Juste en dessous, il y a `"valeur": 2,`. Remplace le `2` par `3`, pour obtenir `"valeur": 3,`. Ne touche à rien d'autre, garde la virgule. Enregistre.
4. Relance `./simu lot --matchs 1000 --moteur factice --scenario essai`. Quatre lignes ont changé, et seulement celles-là (la durée du lot, elle, varie toujours un peu) :

```
ESSAI-6   hauteur_moyenne_du_ballon      1.9073     de 1.2 à 1.35 mètres                   ROUGE
5 verts sur 6. 1 rouge.
  Empreinte des réglages   : fa30.c696.1165      (donnees/factice/reglages.json)
  Tests verts sur le total : 5 sur 6
```

   La ligne `ESSAI-6` est passée de VERT à ROUGE : le ballon monte plus haut, sa hauteur moyenne sort de la fourchette. Les cinq autres lignes du tableau n'ont pas bougé.
5. Rouvre le fichier, remets `"valeur": 2,` à la même place, enregistre.
6. Relance `./simu lot --matchs 1000 --moteur factice --scenario essai` : tu retrouves exactement le premier tableau, `6 verts sur 6.`, et `Empreinte des réglages   : bbc6.3e4f.e830`.

Si tu oublies de remettre la valeur, `./simu verifier` te le signalera : des tests échoueront.

## Les notes du porteur : pourquoi il a choisi la passe (outil de mesure, 2026-12-15)

Un outil pour comprendre, pas une règle : **rien du match ne change**. À chaque décision du porteur (deux dixièmes de seconde après avoir reçu le ballon, puis toutes les cinq dixièmes), le moteur note chaque geste possible (passe au sol ou lobée vers chaque partenaire vu, tir, centre, conduite vers le but, à droite, à gauche, dribble, dégagement, attendre) et garde la meilleure note. L'option `--notes-du-porteur` écrit ces notes dans un fichier à part, **hors du journal** : l'empreinte est la même avec ou sans elle.

```
Commande à copier : ./simu match --graine 42 --notes-du-porteur
Ce que tu dois voir : les sept lignes habituelles, dont `Empreinte : 6adb.4c65.52ef` (la même que sans l'option),
  puis la ligne `Notes du porteur écrites dans : sorties/matchs/match-42.decisions.jsonl (3942 décisions ; hors du journal,
  l'empreinte est la même que sans l'option).`, puis les blocs habituels de fin.
  Avec la graine 18 : `Empreinte : 6902.564c.223a` et `(3932 décisions ; …)`.
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Le fichier `sorties/matchs/match-42.decisions.jsonl` (environ 11 Mo) se lit avec un éditeur de texte : une ligne par décision.
- La première ligne : `{"genre":"entete","format":"notes-du-porteur","version_format":1,"graine":42,"journal":"match-42.journal.jsonl"}`.
- Puis une ligne `"genre":"decision"` par décision : `pas` (le pas où le geste est joué, le même que dans le journal), `equipe`, `numero`, `position` du porteur, `phase`, `pression` (R35), `adv_proche_m` (distance du porteur à l'adversaire le plus proche, gardien compris), `possession_pas` (pas depuis qu'il a le ballon), `cas` (`jeu`, `remise` ou `gardien` ; sur une remise et pour le gardien, seules les passes sont notées), `choix` (l'option à la meilleure note) et `choix_cible`, puis `options` : pour chacune, `option`, `cible` (le partenaire visé, ou l'adversaire d'un dribble), `point` visé, `p` (la réussite qu'il en attend), `note_sans_bruit` et `note` (celle qu'il compare, avec le petit hasard de la décision), `fermeture` (passe au sol : la menace qu'il lit sur la ligne ; conduite : la gêne sur le chemin ; tir : la part du cône occupée), `reception` (passe au sol : la pression qu'il lit autour du receveur ; passe lobée : la gêne à la réception), `longueur_m`, et `adv_receveur_m` (pour une passe : la distance du partenaire visé à son adversaire le plus proche). `null` quand le champ est sans objet.
- La dernière ligne : `{"genre":"fin","decisions":3942,"empreinte":"6adb.4c65.52ef"}` : l'empreinte du journal joué en même temps.

La première décision du match de la graine 42 est celle du coup d'envoi (pas 1, Équipe A n° 7, `"cas":"remise"`, `"choix":"passe_sol","choix_cible":11`) : c'est la première `passe` de la liste des événements, du 7 vers le 11.

Pour lire ces notes en chiffres (section 5 du programme de mesure de l'évitement du duel ; il faut Python 3, déjà sur le Mac) :

```
Commande à copier : python3 -I outils/mesure_evitement_duel.py --notes-seulement 42 18
  (après ./simu match --graine 42 --notes-du-porteur et ./simu match --graine 18 --notes-du-porteur)
Ce que tu dois voir : `== 5. Notes du porteur … ==`, une ligne par graine qui finit par `identique au journal`, la note
  moyenne de la passe, du dribble, de la conduite et de l'attente quand un défenseur est à moins de 3 m, puis la ligne
  `Dribble à la meilleure note mais passe choisie (fichier) : 0 sur 2282 décisions sous pression (0.00 %) ; attendu 0, …` (2410 avant R115, 2407 au premier code de R107, 2591 avant R106 et R107).
Si une graine n'a pas son fichier de notes, le programme le dit et donne la commande à lancer.
```

Sans `--notes-seulement`, le programme fait aussi ses quatre premières sections (mesure du 2026-12-15) et ajoute la cinquième si chaque graine a son fichier de notes.

## Les options

- `--moteur <nom>` et `--scenario <nom>` (commandes `match`, `rejouer`, `lot`) remplacent, le temps d'une commande, ce que dit le fichier `donnees/par-defaut.json`.
- `--sans-positions` (commande `match`) n'écrit pas les positions dans le fichier ; l'empreinte ne change pas.
- `--lots a,b,c` (commandes `match`, `rejouer`, `cas`, `fiche-d-arret` et `balayage`, moteur à agents seulement) allume, pour cette commande seulement, les lots nommés par leur clé (la liste est dans `src/Commande/Balayage/Interrupteurs.cs` ; `candidate` vaut les quinze lots de la configuration candidate) ; **l'empreinte change**. Depuis le 2026-12-25 la commande `match` l'accepte aussi : `./simu match --graine 1 --lots candidate,r220-garde-serree,r221-reception-disputee-surface --notes-du-porteur` donne `Empreinte : 46a2.85fd.9219` et écrit les notes du porteur de cette configuration.
- `--notes-du-porteur` (commande `match`, moteur à agents seulement) écrit en plus, dans un fichier à part, les notes que le porteur donne à chaque option à chaque décision ; le journal et l'empreinte ne changent pas (voir « Les notes du porteur » juste au-dessus). Avec la valeur du jeu allumée, chaque option porte en plus `q`, `t_d`, `composante`, `course_libre`, `presseur`, `q_adv` (et `n_etoile`, `attente_de` pour la temporisation, `remise` pour le centre). Avec la valeur de la possession allumée : `v0`, `suite`, `suite_de` et, pour les conduites et la temporisation, `presseur_du_duel`, `contact`, `pdef`, `perte` (voir « La valeur de la possession »). Avec la commande `situation`, la même option affiche ces notes à l'écran, décision par décision (voir « La valeur du jeu du porteur »).
- `--avec-retouche-du-va-et-vient` (commande `match`, moteur à agents seulement) allume, pour ce match seulement, la retouche du va-et-vient de R115 (tour 2), éteinte dans le jeu ; **l'empreinte change** (`9630.0fb4.e57f` pour la graine 42 ; voir « Le va-et-vient de celui qui sort »).
- `--avec-fermeture-des-lignes` (commande `match`, moteur à agents seulement) allume, pour ce match seulement, les trois règles de la fermeture des lignes (R116 à R118), éteintes dans le jeu ; **l'empreinte change** (`abde.a9d4.c182` pour la graine 42 ; voir « Fermer les lignes de passe »).
- `--avec-sortir-ou-tenir` (commande `match`, moteur à agents seulement) allume, pour ce match seulement, les sept règles de « sortir ou tenir » (R119 à R125), éteintes dans le jeu ; **l'empreinte change** (`41b7.1d3e.7633` pour la graine 42, `5f2f.eb47.40a2` avec `--avec-fermeture-des-lignes` aussi ; voir « Sortir ou tenir »).
- `--avec-pressing-sur-la-passe` (commandes `match`, `rejouer`, et `lot` avec `--differencie` ; moteur à agents seulement) allume, pour cette commande seulement, les cinq règles du pressing sur la passe (R126 à R130), éteintes dans le jeu ; **l'empreinte change** (`bed3.477c.ffda` pour la graine 42, `bf30.08c2.99e5` avec `--avec-sortir-ou-tenir` aussi ; voir « Le pressing sur la passe »).
- `--avec-tir-et-gardien` (commandes `match`, `rejouer`, et `lot` avec `--differencie` ; moteur à agents seulement) allume, pour cette commande seulement, les neuf règles du tir et du gardien (R131 à R139), éteintes dans le jeu ; **l'empreinte change** (`27e9.128b.bd9c` pour la graine 42, `ef32.f470.a8c9` avec `--avec-pressing-sur-la-passe` aussi ; voir « Le tir et le gardien »).
- `--avec-valeur-du-jeu` (commandes `match`, `rejouer`, et `lot` avec `--differencie` ; moteur à agents seulement ; **toujours avec `--avec-tir-et-gardien`**, refusée sinon) allume, pour cette commande seulement, les neuf règles de la valeur du jeu du porteur (R140 à R148), éteintes dans le jeu ; **l'empreinte change** (`3118.66ba.35cd` pour la graine 42 ; voir « La valeur du jeu du porteur »).
- `--avec-defense-collective` (commandes `match`, `rejouer`, et `lot` avec `--differencie` ; moteur à agents seulement ; **toujours avec `--avec-pressing-sur-la-passe`**, refusée sinon) allume, pour cette commande seulement, les neuf règles de la défense collective (R149 à R157) et, avec elles, les lots 1 et 2 (R116 à R125), éteints dans le jeu ; **l'empreinte change** (`dcde.a4f4.df7e` pour la graine 42 ; voir « La défense collective »).
- `--avec-corrections-du-diagnostic` (commandes `match`, `rejouer`, et `lot` avec `--differencie` ; moteur à agents seulement ; **toujours avec `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective`**, refusée sinon) allume, pour cette commande seulement, cinq règles du lot de corrections du diagnostic (R158, R159, R160, R162, R163 ; **pas R161**), éteintes dans le jeu ; **l'empreinte change** (`fa94.50ba.c2cc` pour la graine 42 ; voir « Le lot de corrections du diagnostic »).
- `--avec-sortie-gardee` (commandes `match`, `rejouer`, et `lot` avec `--differencie` ; moteur à agents seulement ; **toujours avec `--avec-corrections-du-diagnostic`**, refusée sinon) allume en plus, pour cette commande seulement, R161 (le sortant garde la sortie), sortie du lot de corrections parce qu'elle ne tient pas son critère (les allers-retours de désignation montent de 72 à 1043 par match : un désigné dépassé est remplacé par un autre dépassé, 1086 fois par match) ; règle à récrire, option gardée pour la remesurer ; **l'empreinte change** (`cc10.4fb1.f799` pour la graine 42).
- `--avec-valeur-de-la-possession` (commandes `match`, `rejouer`, et `lot` avec `--differencie` ; moteur à agents seulement ; **toujours avec `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic`**, refusée sinon) allume, pour cette commande seulement, les six règles de la valeur de la possession (R164 à R169), éteintes dans le jeu ; **l'empreinte change** (`a1e5.bfaf.ff72` pour la graine 42 depuis la reprise du 2026-12-21, `f5b6.5647.6500` avant ; voir « La valeur de la possession ») ; **un match prend deux à trois minutes au lieu d'une quinzaine de secondes, un lot différencié de 20 matchs 35 minutes**.
- `--avec-contacts-et-duels` (commandes `match`, `rejouer`, et `lot` avec `--differencie` ; moteur à agents seulement ; **toujours avec `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective`**, refusée sinon) allume, pour cette commande seulement, les quatre règles du chantier « contacts et duels » (R170 à R173 : la tête à sa portée, le premier contact disputé, la faute sur un dribble, la faute dans un duel aérien), éteintes dans le jeu ; **l'empreinte change** (`e78e.95e7.0e18` pour la graine 42 ; voir « Les contacts et les duels ») ; aucun coût mesurable.
- `--avec-jeu-ouvert` (commandes `match`, `rejouer`, et `lot` avec `--differencie` ; moteur à agents seulement ; **toujours avec `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels`**, refusée sinon) allume, pour cette commande seulement, les dix règles codées du lot « jeu ouvert » (R174 à R177, R179 à R184 ; R178 s'allume avec `--avec-lot-15`, R185 n'est pas codée), éteintes dans le jeu ; **l'empreinte change** (`a9e4.05d9.376f` pour la graine 42 ; voir « Le jeu ouvert ») ; **un match prend trois minutes**.
- `--avec-lot-12` (commandes `match`, `rejouer`, et `lot` avec `--differencie` ; moteur à agents seulement ; **toujours avec `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert`**, refusée sinon) allume, pour cette commande seulement, les sept règles du lot 12 (R186 à R192 : le gardien réagit au ballon, le tireur vise un tiers du but, les milieux suivent l'action, arrivent dans la surface et se montrent entre les lignes, deux curseurs décalent la place de photo), éteintes dans le jeu ; **l'empreinte change** (`f6c4.ac64.8fb7` pour la graine 42 ; voir « Le lot 12 ») ; l'en-tête du journal change aussi (cinq curseurs de rôle ne sont plus « non lus ») : `rejouer` sans l'option dit alors « ce n'est pas le même match » et nomme l'option ; **un match prend trois minutes et demie à quatre minutes**.
- `--avec-lot-13` (commandes `match`, `rejouer`, et `lot` avec `--differencie` ; moteur à agents seulement ; **toujours avec `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert --avec-lot-12`**, refusée sinon) allume, pour cette commande seulement, les cinq règles du lot 13 (R193 à R197 : pendant une passe le gardien se place face à l'endroit où elle arrive, il ne s'avance que si la passe suivante le permet, il se pose avant la frappe, pris à contre-pied il freine avant de plonger, la mi-temps efface les suites d'un duel), éteintes dans le jeu ; **l'empreinte change** (`f3cb.04d7.0807` pour la graine 42 ; voir « Le lot 13 ») ; l'en-tête du journal ne change pas : `rejouer` sans l'option répond « NON » ; **un match prend à peu près le temps du lot 12** (trois minutes à trois minutes et demie ; voir « Le coût » du lot 13).
- `--avec-lot-14` (commandes `match`, `rejouer`, et `lot` avec `--differencie` ; moteur à agents seulement ; **toujours avec `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert --avec-lot-12 --avec-lot-13`**, refusée sinon) allume, pour cette commande seulement, les quatre règles du lot 14 (R198 à R201 : pendant une passe la défense se place face à l'endroit où elle arrive, près du but le premier arrivé sort dès la frappe, seul un défenseur placé devant le tireur le gêne, les milieux dépassés reviennent en courant), éteintes dans le jeu ; **l'empreinte change** (`8cc6.783c.62e7` pour la graine 42 ; voir « Le lot 14 ») ; l'en-tête du journal ne change pas : `rejouer` sans l'option répond « NON » ; **un match prend à peu près le temps du lot 13** (un peu plus de trois minutes ; voir « Le coût » du lot 14).
- `--avec-lot-14b` (commandes `match`, `rejouer`, et `lot` avec `--differencie` ; moteur à agents seulement ; **toujours avec `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert --avec-lot-12 --avec-lot-13 --avec-lot-14`**, refusée sinon) allume, pour cette commande seulement, l'étalonnage de la précision du tireur (lot 14b : la dispersion de chaque tir est multipliée par `tir.coefficient_dispersion_match`, 4, une valeur étalonnée sur la part de tirs cadrés réelle, pas sur les buts, sans source publiée), éteint dans le jeu ; **l'empreinte change** (`6954.435b.5bca` pour la graine 42 ; voir « Le lot 14b ») ; l'en-tête du journal ne change pas : `rejouer` sans l'option répond « NON » ; un match prend le temps du lot 14.
- `--avec-lot-15` (commandes `match`, `rejouer`, et `lot` avec `--differencie` ; moteur à agents seulement ; **toujours avec `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert --avec-lot-12 --avec-lot-13 --avec-lot-14 --avec-lot-14b`**, refusée sinon, avec la commande entière à écrire) allume, pour cette commande seulement, les dix règles du lot 15 (R202 à R211 : penalty, corner, arrêt repoussé, placement et centre sur corner, tête au but, coup franc direct et mur, coup franc envoyé dans la surface, cartons, exclusion), éteintes dans le jeu ; **l'empreinte change** (`a181.2c32.b704` pour la graine 42 ; voir « Le lot 15 ») ; l'en-tête du journal ne change pas : `rejouer` sans l'option répond « NON » ; un match prend le temps du lot 14.
- `--avec-fermeture-des-lignes`, `--avec-sortir-ou-tenir`, `--avec-pressing-sur-la-passe`, `--avec-tir-et-gardien`, `--avec-valeur-du-jeu`, `--avec-defense-collective`, `--avec-corrections-du-diagnostic`, `--avec-sortie-gardee`, `--avec-valeur-de-la-possession`, `--avec-contacts-et-duels`, `--avec-jeu-ouvert`, `--avec-lot-12`, `--avec-lot-13`, `--avec-lot-14`, `--avec-lot-14b` et `--avec-lot-15` s'écrivent aussi avec la commande `rejouer`, avec les mêmes options que pour `match` (moteur à agents seulement).
- `--differencie` (commande `lot`, moteur à agents seulement) joue le scénario de mesure `differencie` et affiche le tableau de bord du chantier 0 (voir « Le lot différencié ») ; incompatible avec `--seulement`, `--scenario` et un `--moteur` autre que `agents`.
- `--sans-ouvrir` (commandes `rejouer` et `situation`) fabrique la page sans ouvrir le navigateur.
- `--premiere-graine <numéro>` (commande `lot`) : la première graine du lot, à la place de 1. `./simu lot --matchs 1000 --premiere-graine 2001 --moteur factice --scenario essai` joue les graines 2001 à 3000.

## Les fichiers que tu peux ouvrir

- `donnees/par-defaut.json` : le moteur et le scénario pris quand la commande n'en nomme pas. Depuis la tâche 1.4c2 : `agents` et `base`.
- `donnees/scenarios/base.json` : le scénario du match complet du moteur à agents : `equipe-a` contre `equipe-b`, la tactique `base-442` des deux côtés, un terrain de 105 m sur 68.
- `donnees/factice/reglages.json` : les valeurs de réglage du moteur factice, chacune avec son unité et ce qu'elle change. Changer une valeur change le match, donc l'empreinte. **Remets la valeur d'origine ensuite.**
- `donnees/factice/seuils-d-essai.md` : le tableau des seuils que lit la commande `lot`. Tu peux le lire tel quel. Les nombres s'y écrivent avec un point (`2.5`, pas `2,5`) : une virgule arrête la commande avec un message qui le dit.
- `donnees/reglages/agents.json` : les 280 valeurs de réglage du moteur à agents, recopiées de sa spécification, sauf une : `tir.coefficient_dispersion_match`, étalonnée sur la part de tirs cadrés réelle (lot 14b). Chaque valeur a son unité et son mécanisme, en français. `situation` exige qu'elles y soient toutes (une valeur retirée arrête la commande en la nommant et en disant comment la réécrire). Le moteur les lit toutes (l'en-tête du journal a `reglages_moteur_non_lus` vide depuis la tâche 2.4) : changer l'une d'elles change ce qu'on voit, par exemple `ballon.roulement_base` à 0.8 (au lieu de 0.4) arrête le ballon de `s02` à 28,55 m au lieu de 35,59.
- `donnees/situations/` : les 538 situations de test du moteur à agents : `immobile`, puis `s01` à `s161` et leurs variantes (pas de `s126` : elle est devenue `s157` avec le lot 15 ; pas de `s162` : c'est un test ; pas de `s145` : c'est un test sur un match ; pas de `s150` : c'est un test direct du modèle du tir) (le nom de chaque variante dit ce qu'elle change, par exemple `s68-sans-regle`). Chaque fichier dit ce qu'il montre dans sa `description` ; les commandes et les empreintes sont dans les sections de ce LISEZMOI.
- `donnees/tactiques/` : `base-442.json`, la tactique d'essai, et ses variantes pour les situations du placement (un seul réglage changé dans chacune, dit par son nom) ; depuis le lot 12, neuf variantes de `base-442-rayon-1` où un seul curseur de l'emplacement 7 ou 8 change (`-soutien-8-a-1`, `-soutien-8-a-5`, `-entree-surface-8-a-1`, `-entre-les-lignes-7-a-1`, `-decrochage-8-a-1`, `-profondeur-8-a-5`, `-interieur-8-a-1`, `-largeur-8-a-5`, `-defense-8-a-5`), pour S135 à S138 ; depuis le lot 14, `base-442-rigueur-8-a-1` et `base-442-rigueur-8-a-5` (le curseur `rigueur_replacement` de l'emplacement 8, en défense), pour S151.
- `donnees/equipes/` : les deux équipes d'essai du moteur à agents, onze joueurs chacune, avec leurs dix-sept champs (tous les attributs à 50, la taille à 180). Trois champs facultatifs depuis le chantier 2 (`pied`, `pied_faible`, `reflexes`) n'y sont pas écrits : ils valent `droit`, 50 et 50 (voir « Le tir et le gardien »). Les deux équipes du lot différencié, `equipe-forte` et `equipe-faible`, sont dans le même dossier ; depuis D1 (2026-12-21), leur gardien y a son attribut `reflexes` (40 et 80).
- `sorties/` : tout ce que produisent les commandes. Ce dossier peut être vidé à tout moment par `./simu nettoyer` : tout s'y refabrique. Quand il dépasse 2 Go, `match`, `rejouer` et `situation` le disent sur leur dernière ligne : `sorties/ pèse 2.4 Go. ./simu nettoyer le vide sans rien perdre.` Le journal d'un match complet pèse environ 50 Mo, sa page environ 7 Mo. Un lot de 1 000 matchs ne pèse presque rien (moins de 200 Ko) : il n'écrit aucun journal.
- `tests/references/` : les empreintes de référence. Aucune commande ne les réécrit.

## Le cône du tir dans la visionneuse (P11, 2026-12-13)

Un calque de diagnostic, **coupé par défaut**, qui montre si des défenseurs se placent entre le tireur et le but. Il ne simule rien : il lit les événements « tir » et les positions que la page a déjà. Aucun changement du moteur ni du journal.

- Au moment de chaque tir, et pendant la seconde qui le précède, un **triangle en pointillé** relie le tireur aux deux poteaux du but qu'il attaque. Les **défenseurs de champ** adverses qui s'y trouvent (le gardien n'est pas compté) ont un **contour épais noir et blanc** : le sens passe par la forme, pas par la couleur seule.
- Le cône est celui de l'état du pas d'avant le tir : il se fige à ce pas-là. La ligne de légende sous le terrain dit, au moment d'un tir, « Tir de Équipe A n° 11 (non_cadre) : aucun défenseur de champ dans le triangle », ou « 1 défenseur de champ ».
- Si le journal ne donnait pas le sens d'attaque, la légende le dirait et aucun cône ne serait tracé.

**Commande** : `./simu rejouer --graine 18`, cocher la case **Cône du tir** (sous le terrain), puis cliquer dans la liste d'événements une ligne `tir`. Graine 18 : un tir sur 147 a un défenseur de champ dans le triangle (cherche la légende « 1 défenseur de champ »). **Graine 42** : les 155 tirs montrent « aucun défenseur de champ dans le triangle ».

Contrôle automatique (rejoue la page dans un navigateur sans fenêtre et recompte chaque tir depuis le fichier du journal) :
`./simu rejouer --graine 42 --sans-ouvrir` puis `node outils/essais-visionneuse/essai-cone-du-tir.js` (dernière ligne attendue : `TOUT EST BON`). Il demande le paquet Node « playwright ».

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
- **Le match complet du moteur à agents (tâche 1.4c2)** : joué sous Linux seulement, graines 1, 42, 43 et 2026, deux fois chacune (mêmes empreintes). Sa page a été fabriquée (10,0 Mo depuis le 2026-12-11) mais **n'a pas été ouverte dans un navigateur** : personne n'a encore regardé un match entier à l'écran. Aucune autre graine n'a été jouée en match complet. Un lot de 100 matchs par scénario du moteur à agents a été joué sous Linux (tâche 1.5b, 8 min 43 s) ; aucun lot de 1 000.
- **Le ballon naturel (mission du 2026-12-11)** : joué sous Linux seulement ; douze matchs complets (graines 1 à 9, 42, 43, 2026) contrôlés par programme, aucun ne se bloque. **Aucune page n'a été ouverte dans un navigateur** après cette mission. Jamais essayé : une faute (elle n'existe pas encore), un renvoi du gardien dont le départ et l'arrivée seraient au même point, un joueur qui traverse le filet (rien ne l'en empêche : le gardien passe au travers pour aller derrière son but).
- **Windows.** Aucune machine Windows n'a servi.
- **`simu.cmd`**, le lanceur pour Windows : écrit, jamais lancé.
- **Les situations de la tâche 1.4a** (`s03-b`, `s22` à `s26`) : jouées deux fois chacune sous Linux ; seules les pages de `S22` et de `S24` ont été ouvertes (Chromium sans fenêtre). Un match complet avec ces règles n'existe pas encore : aucune suite de plusieurs passes n'a été jouée.
- **Les situations de la tâche 1.4b** (`s16`, `s17`, `s25`, `s27`, `s28`, `s42` et ses trois variantes) : jouées sous Linux ; leurs neuf pages ont été ouvertes dans un navigateur Chrome sans fenêtre (aucun cadre d'erreur, la liste des événements est celle du tableau), mais personne n'a regardé le ballon voler à l'écran, ni dans Safari. `S16` a été jouée sur les graines 1 à 200. Depuis la tâche 1.4c1, des tirs choisis par un joueur et des relances du gardien sont joués (`s18-tirs-de-loin-5`, `S24`, `S27`, `S28`).
- **Les situations de la tâche 1.4c1** (`s11` à `s15`, `s18` à `s21`, `s40`, `s41` et leurs variantes, dix-neuf en tout) : jouées sous Linux sur les graines 1 à 200 ; les pages de `s41`, `s24` et `s14-courte` ont été ouvertes dans un navigateur Chrome sans fenêtre (aucun cadre d'erreur, la liste des événements est celle annoncée), les seize autres pages n'ont pas été ouvertes, et personne n'a regardé un joueur choisir à l'écran, ni dans Safari. Aucun match complet : il arrive avec la tâche 1.4c2. Le dribble et les duels sont de l'étape 2.
- **`s01`, `s02`, `s03` sur le Mac** : leurs empreintes et leurs pages n'ont été vues que sous Linux (pages ouvertes dans un navigateur Chromium sans fenêtre, pas dans Safari ni Chrome). Les deux variantes de `s01` ont été jouées deux fois, mais leurs pages n'ont pas été ouvertes.

## Si la forme courte ne marche pas

La forme longue fait la même chose, sans le lanceur :

```
dotnet run --project src/Commande -c Release -- match --graine 42
```

## Où sont les défenseurs au moment du tir ? (mesures P12, 2026-12-13)

Avant de toucher à la défense de l'axe, on mesure. Trois signaux, lus dans le journal, sans seuil ni verdict (ils ne sont pas dans `specs/equilibrage/seuils.md`) : rien n'est visé, on regarde.

1. **Défenseurs dans le triangle tireur-poteaux** : pour chaque tir, le nombre d'adversaires de champ (le gardien ne compte jamais) dans le triangle dont les trois sommets sont le tireur et les deux poteaux du but attaqué, à l'état du pas d'avant le tir (le moment où le tireur décide). Un **tir ouvert** n'a aucun défenseur dans ce triangle.
2. **Tirs contrés** : les tirs d'issue `contre`.
3. **Tirs pris hors de la surface** : plus de 16,5 m de la ligne de but, ou à plus de 20,16 m de l'axe.

Commande à copier : `./simu match --graine 42`. Après les sept lignes habituelles, tu dois voir une ligne vide puis douze lignes dont les cinq premières commencent ainsi, à partir de `Défense des tirs, sur 1 match (111 tirs)` (les sept autres sont décrites juste après) : `0 : 100 ; 1 : 11 ; 2 : 0 ; 3 et plus : 0`, `Tirs ouverts … 100 sur 111 (90,1 %)`, `Tirs contrés : 23 sur 111 (20,7 %)`, `Tirs pris hors de la surface : 16 sur 111 (14,4 %), dont de repli (R113) : 16 ; tirs de repli en tout : 35 sur 111` (empreinte `6adb.4c65.52ef`, depuis R113, 2026-12-15 : la fin de cette ligne, « dont de repli », n'apparaît que si le journal porte le champ `repli` ; voir « Tirer de loin, faute de mieux »). **Depuis R112** (fin de la tâche 2.4, `b5b8.face.35d0`) : 115 tirs, `0 : 109 ; 1 : 6`, 20 contrés, `0 sur 115` hors de la surface. **Avec R115** (`b318.a678.e3f9`) : 110 tirs, `0 : 108 ; 1 : 2 ; 2 : 0 ; 3 et plus : 0`, `Tirs ouverts … 108 sur 110 (98,2 %)`, `Tirs contrés : 12 sur 110 (10,9 %)`, `Tirs pris hors de la surface : 0 sur 110 (0,0 %)`. **Depuis le jeu de tête** (tâche 2.4, 2026-12-15, `8a99.2ff2.31e8`) : `Défense des tirs, sur 1 match (104 tirs)`, `0 : 100 ; 1 : 4 ; 2 : 0 ; 3 et plus : 0`, `Tirs ouverts … 100 sur 104 (96,2 %)`, `Tirs contrés : 15 sur 104 (14,4 %)`, `Tirs pris hors de la surface : 0 sur 104 (0,0 %)`. (Avec R106 et R107, tour 2 : 134 tirs, `0 : 126 ; 1 : 8`, 30 contrés, empreinte `5f64.729b.7f25`. Au premier code de R107, qui donnait le motif `retour` : 143 tirs, `0 : 140 ; 1 : 3`, 24 contrés, empreinte `b2ff.387f.0f8b`. Avec R114 : 157 tirs, `0 : 134 ; 1 : 23`, 43 contrés, empreinte `a31f.2919.28da`. Au tour 3 de la tâche 2.3c, le même match qu'au tour 1 : 153 tirs, `0 : 135 ; 1 : 18`, 32 contrés, empreinte `024b.b2d3.1bc1`. Au tour 2 de la tâche 2.3c : 165 tirs, `0 : 145 ; 1 : 20`, 45 contrés, empreinte `bf07.a0e6.7cda`. À la correction de la lecture du passeur, avant la tâche 2.3c : 183 tirs, `0 : 157 ; 1 : 26`, 42 contrés, empreinte `23da.9090.8cd2`. À la correction du point de coupe, avant celle de la lecture du passeur : 133 tirs, `0 : 118 ; 1 : 15`, 37 contrés, empreinte `2b41.e54a.fa97`. À la tâche 2.2i, avant la correction du point de coupe : 97 tirs, `0 : 82 ; 1 : 15`, 23 contrés, empreinte `1d34.aae5.bcc6`. Avant la tâche 2.2i, « anticiper une passe », à la retouche de l'axe du 14 : 152 tirs, `0 : 124 ; 1 : 28`, 124 ouverts sur 152 (81,6 %), 35 contrés, empreinte `b26e.c395.8c36`. Le 13, avant la retouche de l'axe du 14 : 142 tirs, `0 : 134 ; 1 : 8`, 33 contrés, empreinte `e872.1582.08ea`. Avant « protéger l'axe et le but », 2026-12-13 : 155 tirs, `0 : 155`, 155 ouverts sur 155, 1 contré, empreinte `5bb6.6063.391a`.) Avec `--sans-positions`, le triangle et la surface disent « non mesurable » (le journal n'a pas les positions) ; les tirs contrés restent comptés.

### Les sept lignes de plus (retouche de l'axe, 2026-12-14)

Sous les cinq lignes, sept lignes de plus départagent les causes, toujours sur les **positions réelles** du journal. Des signaux, jamais des cibles ; ajouter ces lignes n'a pas changé le moteur. Les nombres ci-dessous sont ceux du match 42 avec R115 (empreinte `b318.a678.e3f9`) ; depuis R113 (`6adb.4c65.52ef`) : une seconde avant, `101 sur 111 (91,0 %)`, moyenne `0,10` ; par motif, `cadrage 0,99 ; couverture 1,00 ; fermeture de l'axe 0,10 ; marquage 4,48`, `3,4 m` ; ballon reçu puis tir, `111 sur 111 (100,0 %)`, `0,8 s`, `110 sur 111 (99,1 %)` ; ballon plus bas que la ligne, `6 sur 111 (5,4 %)` ; contrés, `cadrage 17, couverture 4` ; tireur une seconde avant, `4,0 m`, `1 sur 111` ; autres attaquants, `185, dont 1`, `1 sur 111 (0,9 %)` ; depuis R112 (`b5b8.face.35d0`) : `101 sur 115 (87,8 %)`, moyenne `0,12` ; depuis le jeu de tête (tâche 2.4, `8a99.2ff2.31e8`) : une seconde avant, `83 sur 104 (79,8 %)`, moyenne `0,20` ; par motif, `cadrage 1,00 ; couverture 1,00 ; fermeture de l'axe 0,07 ; marquage 4,76`, `3,2 m` ; ballon reçu puis tir, `103 sur 104 (99,0 %)`, `1,0 s`, `96 sur 104 (92,3 %)` ; ballon plus bas que la ligne, `8 sur 104 (7,7 %)` ; contrés, `cadrage 10, couverture 5` ; tireur une seconde avant, `4,0 m`, `0 sur 103` ; autres attaquants, `211, dont 2`, `2 sur 104 (1,9 %)`. Plus anciens : avec R106 et R107, tour 2, `5f64.729b.7f25` : `121 sur 134 (90,3 %)`, moyenne `0,10` ; au premier code de R107, `b2ff.387f.0f8b` : `127 sur 143 (88,8 %)`, moyenne `0,11` ; avec R114, `a31f.2919.28da` : `120 sur 157 (76,4 %)`, moyenne `0,24` ; au tour 3 de la tâche 2.3c, `024b.b2d3.1bc1`, comme au tour 1 : `123 sur 153 (80,4 %)`, moyenne `0,20` ; au tour 2, `bf07.a0e6.7cda` : `133 sur 165 (80,6 %)`, moyenne `0,19` ; à la correction de la lecture du passeur, `23da.9090.8cd2` : `143 sur 183 (78,1 %)`, moyenne `0,22` ; à la correction du point de coupe, `2b41.e54a.fa97` : `101 sur 133 (75,9 %)`, moyenne `0,25` ; à la tâche 2.2i, `1d34.aae5.bcc6` : `73 sur 97 (75,3 %)`, moyenne `0,26` ; avant elle, `b26e.c395.8c36` : `107 sur 152 (70,4 %)`, moyenne `0,30`.

1. **Une seconde avant le tir** : le même triangle, lu une seconde avant le départ et depuis la place qu'avait le tireur à ce moment-là. Sur le match 42 : `98 sur 110 (89,1 %)` sans défenseur dedans, moyenne `0,11`.
2. **Défenseurs au tir, par motif** : combien de défenseurs de champ ont le motif `cadrage`, `couverture`, `fermeture_axe` ou `marquage` à l'état du pas d'avant le tir, par tir en moyenne, et le chemin qu'ils ont fait pendant la dernière seconde. **À savoir** : la distance qui leur reste jusqu'à leur cible n'est pas écrite dans le journal (le moteur n'y met que le motif et la position), et la modifier changerait l'empreinte ; on lit donc le chemin déjà fait, qui dit s'ils sont encore en course.
3. **Ballon reçu puis tir** : combien de tirs suivent une passe que le tireur a reçue dans les 10 s d'avant, le délai moyen entre la fin de la passe et le tir, et combien sont pris dans les 3 s après une passe reçue à 25 m ou moins du but.
4. **Ballon plus bas que la ligne** : la part des tirs où le ballon est plus près de la ligne de but que le meneur de la ligne défensive (la position réelle du meneur, pas celle qu'il visait).
5. **Tirs contrés** : l'équipe du contreur, son motif, et sa distance moyenne à la trajectoire au départ du tir (du point de départ au point où le ballon franchit la ligne de but).
6. **Tireur seul, attaquants sans preneur** : la distance du tireur à son défenseur de champ le plus proche une seconde avant qu'il reçoive le ballon, et, au moment du tir, combien d'autres attaquants dans la zone de danger (25 m du but) n'ont aucun défenseur de champ à moins de 8 m.

Les seuils de lecture (10 s, 3 s, 25 m, 8 m) sont des conventions de mesure, écrites dans `jeu/src/Mesures/DefenseDesTirs.cs` ; un test vérifie que les 25 m restent ceux du réglage `axe.distance_danger`. Avec `--sans-positions`, seules les mesures de la réception (3) restent, tirées des événements ; les autres disent « non mesurable ».

Ce que tu dois voir avec `./simu match --graine 42` : douze lignes sous `Défense des tirs, sur 1 match (111 tirs)`, dont `Tirs qui suivent un ballon reçu par le tireur (10 s au plus) : 111 sur 111`, `Ballon plus bas que la ligne défensive … : 6 sur 111 (5,4 %)`, `Tirs contrés, le contreur : de l'équipe adverse 23, de l'équipe du tireur 0`, et `Autres attaquants dans la zone de danger (25 m du but) : 185, dont 1 sans défenseur à moins de 8 m` (depuis R113, `6adb.4c65.52ef` ; avec R115, `b318.a678.e3f9` : 110 tirs, 109 sur 110, 14 sur 110, 12 contrés, 202 dont 0 ; avec R106 et R107, tour 2 : 134 tirs, 133 sur 134, 8 sur 134, 30 contrés, 276 dont 0 ; au premier code de R107, motif `retour` : 143 tirs, 143 sur 143, 12 sur 143, 24 contrés, 258 dont 0 ; avec R114 : 157 tirs, 157 sur 157, 15 sur 157, 43 contrés, 320 dont 5 ; au tour 3 de la tâche 2.3c : 153 tirs, 153 sur 153, 11 sur 153, 32 contrés, 307 dont 4 ; au tour 2 de la tâche 2.3c : 165 tirs, 165 sur 165, 10 sur 165, 45 contrés, 347 dont 6 ; à la correction de la lecture du passeur : 183 tirs, 182 sur 183, 13 sur 183, 42 contrés, 385 dont 6 ; à la correction du point de coupe : 133 tirs, 133 sur 133, 8 sur 133, 37 contrés, 284 dont 3 ; à la tâche 2.2i : 97 tirs, 97 sur 97, 13 sur 97, 23 contrés, 193 dont 0 ; avant elle : 152 tirs, 151 sur 152, 13 sur 152, 35 contrés, 318 dont 4).

`./simu lot --matchs 100` affiche les mêmes lignes sur tous les matchs, à la suite des compteurs des joueurs au ballon, et les écrit dans `compteurs-course-au-ballon.txt`.

**Un écart à connaître avec `specs/moteur-de-match/calculs/tirs_du_match.py`.** Le moteur écrit un tir à sa fin (3 à 6 pas après son départ). Le script lit la dernière trame écrite avant la ligne du tir, donc l'état de la fin du tir (ballon en vol) : sur le match 42 il trouve 146 tirs à 0 défenseur et 9 à 1. Les mesures du jeu lisent, comme la consigne le dit, l'état du pas d'avant le **départ** du tir : sur le match 42, 155 tirs à 0. Les deux lectures disent la même chose (presque aucun défenseur sur la trajectoire) ; seule la première est celle de la décision du tireur.

## Fautes, duels et tacles (étape 2.5b, 2026-12-15)

Le match et le lot comptent, dans le journal, les fautes, les coups francs, les duels au sol et les tacles, les duels aériens, les têtes et les tirs contrés, et les écrivent sous la « Défense des tirs ». **Ce sont des signaux, jamais des cibles ni des seuils** : rien n'est vert ni rouge, rien n'a été réglé pour obtenir ces chiffres, et le moteur ne change pas (empreintes inchangées : graine 42 `6adb.4c65.52ef`, graine 18 `6902.564c.223a`, les 114 situations). À côté de chaque mesure, la ligne donne le **repère réel** de la recherche du studio (première division, `../recherche/statistiques/03-duels-fautes-tacles.md` et `../recherche/tactique/05-jeu-de-tete-tacle-compensation.md`) avec sa source, pour comparer, pas pour viser.

Commande à copier : `./simu match --graine 42`. Ce que tu dois voir : après les douze lignes de la « Défense des tirs », une ligne vide, puis huit lignes qui commencent ainsi (relevé du 2026-12-15, empreinte `6adb.4c65.52ef`) :

- `Fautes, duels et tacles, sur 1 match : des signaux à lire, pas des seuils. …`
- `  Fautes : A 1, B 1, en tout 2 (1,0 par équipe et par match). Repère réel : 11 à 13 par équipe et par match (FBref/Opta, …)`
- `  Coups francs tirés : A 1, B 1, en tout 2 …` (le repère réel : aucun trouvé par la recherche)
- `  Duels au sol : 23 (23,0 par match) ; gagnés par le défenseur 11 (47,8 %), par le porteur 10 (43,5 %), faute du défenseur 2 (8,7 %). …`
- `  Tacles (…) : tentés 19 (9,5 par équipe et par match), gagnés 10 (5,0 par équipe et par match, 52,6 %), perdus 9 (4,5 …), dont 2 fautes. Repère réel : tentés 15 à 18, gagnés 9 à 10,5, soit environ 60 % gagnés …`
- `  Duels aériens : 7 (7,0 par match) ; gagnés par A 5 (perdus par B), gagnés par B 2 (perdus par A) ; part gagnée par A 71,4 %. Repère réel : 24 à 31 par match …`
- `  Têtes : 68 (68,0 par match) ; sans duel 61 (89,7 %), dégagements de la tête 2 (2,9 %). Repère réel : 5,6 à 7,1 têtes par défenseur et par match … non comparable tel quel`
- `  Tirs contrés : 23 sur 111 tirs (20,7 %) (23,0 par match). Repère réel : aucun trouvé pour une division entière …`

Avec `./simu lot --matchs 2`, le même bloc est écrit sous la « Défense des tirs », sur la somme des matchs (« sur 26 matchs »), et enregistré dans `sorties/lots/…/compteurs-course-au-ballon.txt`. Le détail par match (`matchs.csv`) gagne seize colonnes : `fautes_A`, `fautes_B`, `coups_francs_A`, `coups_francs_B`, `duels_sol`, `duels_sol_gagnes_defenseur`, `duels_sol_gagnes_porteur`, `duels_sol_fautes`, `tacles_gagnes`, `tacles_perdus`, `tacles_dont_fautes`, `duels_aeriens_gagnes_A`, `duels_aeriens_gagnes_B`, `tetes`, `tetes_sans_duel`, `tetes_degagements`.

**Ce que chaque mot veut dire** (les définitions sont celles du journal, pas celles d'un fournisseur de données) :

- **Faute** : un événement `faute`, compté pour l'équipe du fautif. **Coup franc tiré** : une `remise_en_jeu` de sorte `coup_franc`, pour l'équipe du tireur (il suit une faute ou un hors-jeu).
- **Duel au sol** : un événement `duel` de sorte `sol` (un tacle, un dribble, ou les deux au même pas). Gagné par le défenseur : issue `ballon_gagne` ; par le porteur : `defenseur_elimine` ; fini en faute : `faute`.
- **Tacle** : un duel au sol dont le déclencheur est `tacle` ou `tacle_et_dribble` (un dribble seul n'est pas un tacle). **Gagné** : `ballon_gagne`. **Perdu** : `defenseur_elimine` ou `faute` (la faute est comptée aussi à part, « dont N fautes »). Opta compte un tacle gagné quand l'équipe garde le ballon : la définition est proche, pas identique.
- **Duel aérien** : un événement `duel` de sorte `aerien`. Il y a un vainqueur et un perdant : les duels perdus par A sont les gagnés de B. **Tête** : un événement `tete`. **Sans duel** : son champ `duel` vaut `non` (un seul joueur saute). **Dégagement de la tête** : issue `degagement` (les autres têtes sont des remises).
- **Par équipe et par match** : le total des deux équipes divisé par deux fois le nombre de matchs, pour se comparer aux repères réels, qui sont donnés ainsi.
- **Tirs contrés** : les tirs d'issue `contre` (déjà compté dans la « Défense des tirs » ; répété ici pour avoir les duels et les contres sous les yeux).

**À lire avec prudence.** Les repères réels viennent d'un seul fournisseur (FBref/Opta) pour les tacles et les duels aériens, et la recherche note « à vérifier » ; les fautes sont recoupées par deux autres sources. Le nombre de duels au sol n'est pas comparable (quatre définitions de « duel », de 70 à 235 par match). Les têtes réelles sont comptées par joueur, pas par équipe. Aucun repère réel trouvé pour les coups francs et pour les tirs contrés d'une division entière. Les repères sont du texte écrit dans `src/Lot/RenduDuLot.cs` : aucune règle du jeu ne les lit.

**Premier relevé (sur des chiffres du moteur, sans jugement).** Sur le match 42 : 2 fautes (repère 11 à 13 par équipe), 7 duels aériens (repère 24 à 31), 19 tacles tentés (9,5 par équipe, repère 15 à 18). Sur le lot de 26 matchs : 1,7 faute par équipe et par match, 6,7 duels aériens par match, 13,4 tacles tentés par équipe et par match dont 56,7 % gagnés ; 87,8 % des têtes sans duel. Ces écarts sont à lire par l'Équilibreur et le CEO ; l'outil ne les juge pas et n'a rien réglé.

Si une ligne dit autre chose, ou si le bloc manque avec le moteur à agents : copie l'écran et donne-le au CEO. Avec `--moteur factice`, le bloc n'apparaît pas (le moteur factice n'a ni faute ni duel) : c'est normal.

Tests : `tests/Mesures/TestsDesDuelsEtDesFautes.cs` (un journal écrit à la main, chaque chiffre vérifiable de tête, puis le match 42).
