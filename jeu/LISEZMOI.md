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
| `./simu verifier` | Lance tous les tests automatiques. La première fois, il faut internet (la bibliothèque de tests se télécharge) | Une dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (1505 sur 1505).` |
| `./simu match --graine 42` | Joue un match complet du moteur à agents (quelques secondes) et écrit son journal dans `sorties/matchs/match-42.journal.jsonl` (80 Mo) | Sept lignes, dont `Moteur    : agents, version 1       (par défaut)` et `Empreinte : a31f.2919.28da`, puis une ligne vide et les douze lignes de la « Défense des tirs » (voir « Où sont les défenseurs au moment du tir ? » plus bas), puis une ligne vide et les deux lignes des tacles sans objet (voir « On ne tacle pas un ballon déjà parti » plus bas) |
| `./simu match --graine 42 --moteur factice --scenario essai` | Joue le même numéro de graine avec l'ancien moteur factice | Sept lignes, dont `Empreinte : 2bc9.97be.63b1`, comme au socle, puis une ligne vide et `  Aucun tir : rien à mesurer.` (le moteur factice ne tire jamais) |
| `./simu rejouer --graine 42` | Rejoue le match, dit s'il est identique au journal déjà enregistré, fabrique la page `sorties/matchs/match-42.html` et l'ouvre dans le navigateur | Six à neuf lignes, puis une page avec un terrain vert et le bandeau gris `Moteur agents, version 1` (avec `--moteur factice --scenario essai` : le bandeau rouge `MOTEUR FACTICE`) |
| `./simu situation immobile --graine 1` | Joue une situation de test avec le moteur à agents, écrit son journal dans `sorties/situations/immobile-1.journal.jsonl`, fabrique la page `sorties/situations/immobile-1.html` et l'ouvre dans le navigateur | Dix lignes, dont `Empreinte : b30e.835c.11d7`, puis une page au bandeau gris `Moteur agents, version 1` (voir plus bas) |
| `./simu banc controle` | Joue 1 000 fois la même passe, sans erreur, dans cinq situations (`s44` à `s48`) où une seule cause de contrôle raté change, et compte les ratés (une vingtaine de secondes ; rien n'est écrit dans `sorties/`). `--graines 200` pour en jouer 200 | Un tableau de cinq lignes, puis `SENS : conforme.`, `CAUSES : conforme.` et `BALLON RATÉ : conforme.` (voir « Le contrôle raté devient un geste » plus bas) |
| `./simu nettoyer` | Vide `sorties/` et rien d'autre (jamais un fichier voisin). Les journaux gardés par `rejouer` en cas de NON (`….journal.ancien.jsonl`) sont effacés aussi : donne-les au CEO avant | `sorties/ vidé : 98.9 Mo libérés (5 fichiers). Tout se refabrique par ./simu rejouer.` |
| `./simu lot --matchs 1000 --moteur factice --scenario essai` | Joue 1 000 matchs du moteur factice sans écrire leurs journaux, les mesure, compare aux seuils du fichier `donnees/factice/seuils-d-essai.md` | Un tableau de six lignes qui finissent toutes par `VERT`, puis `6 verts sur 6.` |
| `./simu lot --matchs 100` | Joue 100 matchs de chacun des 13 scénarios du moteur à agents (1 300 matchs), les mesure, compare aux 20 lignes de `../specs/equilibrage/seuils.md` | Vingt lignes `VERT`, `ROUGE` ou `NON MESURÉ`, `10 paquets sur 10` sur les tests de sens verts, `anomalies techniques 0, attendu 0. CORRECT`, puis `matchs avec un porteur bloqué (possession de plus de 300 pas) 0 sur 1300, attendu 0. CORRECT` (voir plus bas), puis les compteurs de la course au ballon, dont `filet « en retard » : 0 déclenchements`, puis ceux des joueurs au ballon et des passes coupées (voir « Un seul défenseur au ballon » plus bas), puis la « Défense des tirs » (voir plus bas) |

## Ce qu'il faut vérifier avec `match`

1. Lance `./simu match --graine 42` deux fois : les deux premières lignes disent `Moteur    : agents, version 1       (par défaut)` et `Scénario  : base                    (par défaut)`, et la ligne `Empreinte :` doit être **la même, caractère pour caractère**, les deux fois.
2. Cette empreinte doit être `a31f.2919.28da`, celle obtenue sous Linux avec R114 (2026-12-15 : un tacle tenté au pas même où le porteur passe, centre, dégage ou tire est sans objet, le ballon est déjà parti ; voir « On ne tacle pas un ballon déjà parti » plus bas ; au tour 3 de la tâche 2.3c : `024b.b2d3.1bc1`, 2026-12-15 : seul le défenseur qui voulait presser se tient à 2 m devant le porteur quand il retarde ; celui qui coupe une ligne de passe la garde ; c'est le match du tour 1 ; voir « Tacler, dribbler, retourner » plus bas ; au tour 2, quand tout défenseur qui retardait se tenait devant le porteur : `bf07.a0e6.7cda` ; au tour 1 de la tâche 2.3c : `024b.b2d3.1bc1`, 2026-12-15 : le défenseur désigné tacle quand il est couvert ou dernier, sinon il retarde ; le porteur dribble ; le défenseur battu revient côté but ; à la correction de la lecture du passeur : `23da.9090.8cd2`, 2026-12-15 : le passeur juge une ligne de passe jusqu'à l'endroit où son partenaire touchera le ballon, et un adversaire collé au receveur ne ferme plus la ligne, il rend la réception plus difficile ; voir « Le passeur lit la ligne jusqu'à la rencontre » plus bas ; à la correction du point de coupe : `2b41.e54a.fa97`, 2026-12-14 : le défenseur qui anticipe ne part plus que s'il peut passer devant le receveur ; voir « Anticiper une passe » plus bas ; à la tâche 2.2i : `1d34.aae5.bcc6`, 2026-12-14 : un défenseur qui lit une passe évidente part vers la ligne avant que la passe soit frappée ; à la retouche du point d'arrêt de l'axe : `b26e.c395.8c36`, 2026-12-14 : près du but, un défenseur garde chaque attaquant autre que le porteur, la couverture vient d'un joueur libre, la ligne descend avec le ballon ; voir « La retouche du 14 » plus bas ; à la tâche « protéger l'axe et le but » : `e872.1582.08ea`, 2026-12-13 : près de son but, l'équipe sans ballon met des joueurs entre le ballon et le but ; voir « Protéger l'axe et le but » plus bas ; à la tâche 2.2h : `5bb6.6063.391a`, 2026-12-13 : le receveur visé par une passe vient au ballon dès la frappe, sans attendre sa réaction ; voir « Le receveur visé n'attend pas » plus bas ; à la tâche 2.2g : `bd6c.7c62.ec9c`, 2026-12-13 : un contrôle facile n'est plus raté qu'une fois sur 200, et le ballon raté file devant le joueur ; voir « Le contrôle raté devient un geste » plus bas ; à la tâche 2.2f : `9efc.c089.77c1`, 2026-12-13 : le passeur juge une ligne de passe au sol au temps, réaction et course de chaque adversaire contre le temps du ballon ; voir « La ligne lue au temps » plus bas ; à la tâche 2.2e : `aff5.c431.55b8`, 2026-12-13 : un joueur part vers un ballon 0,7 s après l'avoir vu partir, au lieu de 0,3 s ; voir « Le temps de réaction » plus bas ; à la tâche 2.2, étape 3 : `af5d.9893.72f2`, 2026-12-12 : un seul défenseur, le premier que le ballon atteint avant le receveur, part couper une passe au sol, et un joueur collé au passeur ne coupe plus que la passe jouée dans ses jambes ; voir « Un seul défenseur au ballon » plus bas ; à la tâche 2.2 « usure » : `de8b.029f.5ec0`, 2026-12-12 : un porteur qui garde le ballon plus de trois secondes trouve peu à peu moins bon d'attendre ; voir « le porteur qui garde le ballon sans fin » plus bas ; à la retouche de la tâche 2.1e : `2de9.f32a.3305`, 2026-12-12 : un joueur qui court vers un ballon au sol rejoue sa course avec sa vitesse du moment, et choisit d'attendre le ballon en freinant ou de l'attaquer ; voir « Attendre ou attaquer un ballon au sol » plus bas ; à la première version de 2.1e : `f325.cc4c.2559` ; à la tâche 2.2b : `7964.a4e2.508c`, 2026-12-11 : la ligne défensive s'aligne sur son meneur, les joueurs sans ballon marquent l'adversaire proche, un partenaire couvre la place du défenseur qui sort ; à la tâche 2.2a2, où un défenseur s'est mis à sortir sur le porteur : `5b0f.ac0e.8649` ; avant, à la tâche 2.1d : `2244.d78b.932c`, à la tâche 2.1c : `f4b9.67c8.2e5c`, et à la tâche 2.1b : `0af8.d87c.2597`). **Elle reste à retrouver sur ton Mac.** Si elle diffère : copie les deux et donne-les au CEO.
3. Lance `./simu match --graine 43` : l'empreinte doit être **différente** (`8cae.0b7b.c18f`).
4. Lance `./simu match --graine 42 --moteur factice --scenario essai` : `Empreinte : 2bc9.97be.63b1`, comme au socle.

Les quatre empreintes de référence du moteur à agents (fichier `tests/references/empreintes-agents.json`, que `./simu verifier` recalcule) :

| Commande | Empreinte | Pas simulés | Événements |
|---|---|---|---|
| `./simu match --graine 1` | `9099.886d.dda3` | 45271 | 5819 |
| `./simu match --graine 42` | `a31f.2919.28da` | 43535 | 5708 |
| `./simu match --graine 43` | `8cae.0b7b.c18f` | 43996 | 5856 |
| `./simu match --graine 2026` | `ab38.6b3d.95f5` | 45669 | 5708 |

(Ce sont celles de R114, le 2026-12-15. Avant R114, celles du tour 1 de la tâche 2.3c, retrouvées au tour 3 : `b35d.7914.12d3`, `024b.b2d3.1bc1`, `ebe6.43fe.97e9`, `018c.fb1e.101f`. Au tour 2 : `7737.5a14.7e90`, `bf07.a0e6.7cda`, `4245.3784.6294`, `b642.98bc.f79d`. Avant la tâche 2.3c : `46d6.df60.8a55`, `23da.9090.8cd2`, `a4dc.b386.f223`, `993c.c648.70b8`.)

Un pas dure un dixième de seconde : le match de la graine 42 dure 73 minutes de terrain depuis R114 (2026-12-15), avec 46 buts (76 minutes et 52 buts au tour 3 de la tâche 2.3c, le même match qu'au tour 1 ; 75 minutes et 52 buts au tour 2 de la tâche 2.3c ; 76 minutes et 52 buts au tour 1 ; 78 minutes et 64 buts à la correction de la lecture du passeur ; 72 minutes et 42 buts à la correction du point de coupe ; 68 minutes et 26 buts à la tâche 2.2i ; 73 minutes et 48 buts à la retouche de l'axe du 14 ; 67 minutes et 25 buts à la tâche 2.2g ; 68 minutes et 25 buts à la tâche 2.2f ; 73 minutes et 37 buts à la tâche 2.2e ; 71 minutes et 31 buts à la tâche 2.2, étape 3 ; 74 minutes et 38 buts à la tâche 2.2 « usure » ; 71 minutes et 29 buts à la retouche de la tâche 2.1e ; 74 minutes et 40 buts à la première version de 2.1e ; 73 avant la mission « ballon naturel » du 2026-12-11 : les ballons morts durent plus longtemps, voir plus bas ; 77 après la tâche 2.1b ; 75 après la tâche 2.1c, avec 42 buts au lieu de 55, donc moins d'attentes avant un coup d'envoi ; 80 à la tâche 2.1d : c'est encore un autre match, avec 65 buts ; 70 à la tâche 2.2a2, avec 23 buts ; 68 à la tâche 2.2b, avec 15 buts), dont 56 de ballon en jeu (28 par période, valeur `match.jeu_effectif_par_periode` de `donnees/reglages/agents.json`). Une période ne s'arrête pas à une heure fixe : elle s'arrête quand le ballon a été en jeu 28 minutes.

### Le premier match complet (tâche 1.4c2) : quoi regarder

```
Commande pour rejouer le match de la graine 42 : ./simu rejouer --graine 42
Minute à regarder : le tout début (pas 0), puis la mi-temps : tire la barre jusqu'au pas 21110 (35 min 11 s depuis R114 ; 23400 à la tâche 2.2h ; 22040 à la tâche 2.2 « usure », 21042 aux tâches 2.2a2 et 2.2b, 24861 avant).
Ce qu'on doit voir : au pas 0, chaque pastille est dans son camp et immobile, les ronds bleus à gauche,
  le rond 7 au centre avec le ballon ; les ronds attaquent vers la droite. Au pas 21110, tout le monde est
  de nouveau posé, côtés échangés : les carrés jaunes à gauche, le carré 7 au centre ; les ronds attaquent
  maintenant vers la gauche.
```

Dans la liste des événements, les premières lignes du match sont, au pas 0 : `debut_de_periode` (période 1), `possession` (Équipe A, remise), `phase` (Équipe A, `phase_arretee`), `remise_en_jeu` (Équipe A n° 7, `coup_d_envoi`) ; puis au pas 1 `phase` (`attaque_placee`) et la première `passe`, du 7 vers le 11. Au pas 21109 (depuis R114) : `ballon_mort` (`fin_de_periode`) et `fin_de_periode` (période 1). Au pas 21110, les quatre mêmes lignes pour l'Équipe B (coup d'envoi par le n° 7). La dernière ligne du match est `fin_de_periode` (période 2), au pas 43535. Depuis la tâche 2.2b, dès le pas 1, la ligne jaune s'aligne (`Motif : alignement`) et le carré 6 marque un bleu (`Motif : marquage`) ; au pas 16 (`00:01`), le carré 2 couvre la place du défenseur qui est sorti (`Motif : couverture`).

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

1. En haut, un bandeau gris : `Moteur agents, version 1`. Avec `./simu rejouer --graine 42 --moteur factice --scenario essai`, c'est un bandeau rouge : `MOTEUR FACTICE : ce n'est pas encore du football`. Il reste en haut quand tu fais défiler la page.
2. Un terrain vert avec ses lignes blanches, onze ronds bleus et onze carrés jaunes numérotés de 1 à 11, et un petit rond blanc : le ballon.
3. Les boutons `Lecture`, `Pause`, `Retour au début`, et les vitesses de `×1` à `×64`. Clique sur `Lecture` : l'horloge avance, les pastilles et le ballon bougent. À `×64`, le match passe en un peu plus d'une minute.
4. Sous les boutons, une barre : tire-la pour aller n'importe où dans le match.
5. À droite, la liste des événements. Clique sur une ligne : le match saute à ce moment, la ligne passe en jaune, et un cercle rouge montre l'endroit sur le terrain.
6. En bas, le panneau `En-tête du journal` : le moteur, la graine, le terrain, les équipes, tels qu'ils sont écrits dans le fichier.

Si la page affiche un cadre jaune qui commence par `La page a rencontré une erreur :`, copie ce message et donne-le au CEO.

Si la page ne s'ouvre pas toute seule, la commande donne le chemin du fichier : double-clique dessus dans le Finder. L'option `--sans-ouvrir` fabrique la page sans ouvrir le navigateur. La page est un seul fichier, qui marche sans internet.

## Ce qu'il faut vérifier avec `situation`

Une situation de test est un petit morceau de match écrit dans un fichier de `donnees/situations/` : qui est sur le terrain, où, ce qu'on impose. Cent quatorze sont écrites : `immobile` (tâche 1.1), puis `s01`, `s01-vitesse-90`, `s01-cible-dehors`, `s02` et `s03` (tâche 1.2a, plus bas), puis les quinze du placement, de `s04` à `s10` et `s36` (tâche 1.3, plus bas), puis les six du ballon joué, `s03-b`, `s22`, `s23`, `s24`, `s25-passe` et `s26` (tâche 1.4a, plus bas), puis les neuf du tir et du gardien, `s16`, `s17`, `s25`, `s27`, `s28`, `s42`, `s42-arret`, `s42-non-cadre` et `s42-pression` (tâche 1.4b, plus bas), puis celles de la décision du porteur (tâche 1.4c1, plus bas), puis les quatre du défenseur désigné, `s29`, `s29-loin`, `s30-pressing-1` et `s30-coupe` (tâche 2.2a2, plus bas), puis les trois de la ligne, du marquage et de la couverture, `s37-serrage-1`, `s37-serrage-5` et `s38` (tâche 2.2b, plus bas), puis les cinq du banc du contrôle, `s44` à `s48` (tâche 2.2g, plus bas), et celles des tâches suivantes, décrites plus bas, jusqu'aux douze de la tâche 2.3c (« Tacler, dribbler, retourner ») et aux neuf de R114 (`s61` et ses variantes, « On ne tacle pas un ballon déjà parti » ; 114 fichiers en tout le 2026-12-15). Le nom se tape en minuscules ou en majuscules : `S01` et `s01` désignent le même fichier, `donnees/situations/s01.json`.

### `immobile` : rien ne bouge

Les vingt-deux joueurs sont posés et **figés** (ils ne décident rien), le ballon arrêté au centre, pendant 50 pas (5 secondes).

**Dans le Terminal**, `./simu situation immobile --graine 1` affiche :

```
Moteur    : agents, version 1       (écrit dans la situation)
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

1. En haut, un bandeau **gris** : `Moteur agents, version 1` (et non le bandeau rouge du moteur factice).
2. Onze ronds bleus dans la moitié gauche, onze carrés jaunes dans la moitié droite, le ballon blanc au centre.
3. Clique sur `Lecture` : l'horloge va de `00:00` à `00:05` (`pas 50 sur 50`) et **rien ne bouge**. La liste des événements n'a que les deux lignes de la fin de situation, au dernier pas : `ballon_mort` (issue `fin_de_periode`) et `fin_de_periode` (voir « La fin d'une situation », juste dessous).
4. Dans le panneau `En-tête du journal` : `gardien` vaut 1 dans chaque équipe ; `gardien_provisoire` vaut `true` ; `reglages_moteur_non_lus` liste 32 des 212 valeurs d'`agents.json` depuis la tâche 2.2i du 2026-12-14 (199 valeurs depuis la tâche 2.2g, plus les neuf `axe.…` du 13, `axe.part_prise` du 14 et les trois `lecture.…` de la tâche 2.2i, toutes lues par la décision des joueurs ; la physique en lit 71 : les sept `deplacement.…`, neuf `ballon.…`, depuis le 2026-12-11 les deux `hors_terrain.…` et `engagement.rayon_rond`, depuis la tâche 1.4a celles des passes, du contrôle, de la course au ballon, des remises et du jeu effectif, et depuis la tâche 1.4b sept `tir.…` et quatre `gardien_provisoire.…`, depuis la tâche 2.1b `gardien_provisoire.vitesse` et `gardien_provisoire.acceleration` ; le placement en lit quinze depuis la tâche 1.3 : `phase.…`, `ligne.tolerance`, `bloc.…`, `progression.part_largeur`, `placement.…`, `passe.couloir_ouvert` ; la décision du porteur en lit soixante de plus depuis la tâche 1.4c1 : `decision.…`, `vision.…`, `valeur.…`, celles des passes, du tir, du centre, de la conduite, du dégagement et de la relance du gardien, et deux de plus depuis le 2026-12-12 : `temporisation.usure` et `temporisation.delai_usure` ; le défenseur désigné en lit treize de plus depuis la tâche 2.2a2 : les `defense.…` sauf `defense.part_couverture` ; le marquage et la couverture en lisent quatre de plus depuis la tâche 2.2b : `marquage.rayon`, `marquage.distance`, `marquage.part_base` et `defense.part_couverture`) ; `reglages_tactiques_non_lus` liste les réglages de la tactique `base-442` que le moteur ne lit pas encore (`consignes.bloc.hauteur` n'y est plus : le placement la lit ; `consignes.relance.type`, `consignes.dernier_tiers.tirs_de_loin` et les curseurs `risque_passe`, `longueur_passe`, `tir`, `centre`, `conduite` non plus : le porteur les lit ; `roles.defense.effort_pressing` non plus depuis la tâche 2.2a2, ni `roles.defense.serrage_marquage` depuis la tâche 2.2b) ; `zones` donne les limites des vingt zones ; chaque équipe a `ligne_defensive` (2, 3, 4, 5), `meneur_ligne` (2) et `ligne_du_milieu` (6, 7, 8, 9) ; `situation` nomme `immobile`. L'empreinte ne porte pas sur l'en-tête : la changer n'a pas changé celle d'`immobile`. Elle a changé une fois, le 2026-12-10, avec la fin de situation (ci-dessous).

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
| `./simu situation S24 --graine 1` | `df21.82fa.404b` (`6569.e728.ac84` avant la tâche 2.3c : mêmes événements, un tirage de la décision du porteur décalé par l'option dribble ; `8b40.bbb3.8257` avant la tâche 2.2h, `cbf3.3e19.f805` avant la tâche 2.2g, `52aa.eebf.9830` avant la tâche 2.2e) (`a31c.8a19.e3a0` avant la tâche 2.2, étape 3) | Le 7 bleu envoie le ballon en touche (haut de l'écran). Lignes `passe · … → sortie`, `ballon_mort · Équipe A n° 7 → touche`, `possession · Équipe B → remise`, puis `phase · Équipe B → phase_arretee`. Sous le terrain, `Ballon : état mort` : **l'horloge `Jeu effectif` ne bouge plus**. **Le ballon ne se fige plus sur la ligne** : il continue de rouler derrière elle, ralentit, et s'arrête contre la limite des abords, six mètres plus loin, à `00:01`. Le carré jaune 6 trotte le chercher (`Motif : remise`), **sort du terrain**, le prend à `00:05`, le rapporte, et se pose avec lui sur la ligne à `00:07` (`00:08` avant la tâche 2.2b). À ce pas, `remise_en_jeu · Équipe B n° 6 → jouee`, `phase · Équipe B → attaque_placee`, et aussitôt `passe · Équipe B n° 6 → recue` : **il joue la touche lui-même**, vers le carré 7 (dans le fichier `sorties/situations/s24-1.journal.jsonl`, cette ligne porte `"remise":"touche"`). L'horloge repart. Le 7 contrôle et part balle au pied. **Depuis la tâche 2.2a2**, le carré jaune 6 sort sur le 7 bleu dès `00:00` (`Motif : cadrage`) ; **depuis la tâche 2.2b**, dès que le 7 bleu a frappé, le 6 le **marque** (`Motif : marquage`, `00:00`) : il part donc chercher le ballon d'un peu plus près, et la touche est jouée trois dixièmes plus tôt (pas 78 au lieu de 81). Puis, quand le 7 jaune part balle au pied, le rond bleu 8 sort sur lui (`00:11` depuis la tâche 2.1e, `00:10` avant, `Motif : cadrage`) et, jusqu'à la tâche 2.2, étape 3, contrait son tir à `00:15`. **Depuis la tâche 2.2, étape 3** (un seul bleu part vers une passe, et seulement s'il l'atteint avant le receveur), le rond bleu 8 ne court plus vers la touche jouée au 7 jaune (il n'y serait arrivé qu'après le receveur) : il garde sa place (`Motif : placement`), sort sur le 7 jaune à `00:12` (`Motif : cadrage`) et ne le rattrape qu'à `00:19`. Le 7 jaune conduit de `00:09` à `00:19`, jusqu'à 12 m du but bleu, et son tir est contré par le 8 bleu (`tir · Équipe B n° 7 → contre`). **Depuis la tâche 2.2h** (le receveur visé vient au ballon dès la frappe), la fin change : la touche est jouée au pas 80, le 7 jaune la contrôle au pas 96, conduit jusqu'au pas 123, puis redonne au 6 jaune (`passe · Équipe B n° 7 → recue`, pas 131), qui conduit jusqu'à la fin ; plus de tir. Terminal : `200 pas simulés, 15 événements.` (13 avant la tâche 2.2h) |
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
| `./simu situation S42 --graine 1` | `f3e4.e982.0e7c` | Le 10 bleu tire de 16 m, sans aucune erreur, vers le coin du but (à 1 m du poteau). `tir · Équipe A n° 10 → cadre`, puis `but · Équipe A n° 10 → valide` et `ballon_mort · … → but` : le gardien jaune, au milieu de son but, est trop court de 3 cm. Le ballon finit au fond du filet, 2 m derrière la ligne, et retombe ; le gardien va l'y prendre et le renvoie vers le centre. Terminal : `30 pas simulés, 7 événements.` |
| `./simu situation s42-arret --graine 1` | `aa41.f0b6.0213` | Le même tir, dévié de 2 degrés vers le gardien et de 3 degrés vers le haut : `tir · … → cadre`, puis `arret · Équipe B n° 1 → capte` et `possession · Équipe B n° 1 → gardien`. Pendant le vol, le gardien glisse devant son but en suivant le ballon (son plongeon, lui, n'est pas dessiné) ; le ballon saute dans ses mains et il le garde (sa relance viendrait trois secondes après, la situation s'arrête avant). Terminal : `30 pas simulés, 7 événements.` |
| `./simu situation s42-non-cadre --graine 1` | `9907.f680.9005` | Le même tir, encore plus haut : il passe un centimètre au-dessus de la barre. `tir · … → non_cadre`, `ballon_mort · … → sortie_de_but` : le ballon continue derrière le but, s'arrête contre la limite et retombe ; le gardien part le chercher pour le six mètres (la situation s'arrête avant). Terminal : `30 pas simulés, 6 événements.` |
| `./simu situation s42-pression --graine 1` | `3237.7d0d.6f51` | Comme `s42-arret`, avec un carré jaune immobile 2 m derrière le tireur : sous pression, la même erreur est une fois et demie plus grande. Arrêt aussi, mais le ballon arrive ailleurs (voir sous le tableau). Terminal : `30 pas simulés, 7 événements.` |
| `./simu situation S16 --graine 1` | `d50b.1c16.b898` | Tir de 17 m, excentré, **avec une erreur tirée au sort**. Graine 1 : `tir · … → cadre`, `arret · Équipe B n° 1 → capte`. Avec `--graine 2` : non cadré, six mètres (empreinte `fa7b.64ed.3860`). Avec `--graine 3` : but (empreinte `990f.278a.b6e0`). Le gardien jaune glisse devant son but en suivant le ballon. Terminal (graine 1) : `30 pas simulés, 7 événements.` |
| `./simu situation S17 --graine 1` | `6c79.4158.8644` | Le carré jaune 4 est planté à 3 m du tireur, sur la route du ballon : `tir · Équipe A n° 10 → contre`. Le ballon s'arrête à 3 m du 4, du côté du tireur, et y reste (les deux joueurs sont immobiles). Change `--graine` : le ballon rebondit ailleurs, toujours à 3 m du 4. Terminal : `30 pas simulés, 4 événements.` |
| `./simu situation S25 --graine 1` | `f5a5.9d71.3d00` (`8bb0.666d.67fb` avant la retouche de l'axe du 14, `58af.71c4.cf12` avant « protéger l'axe », `c3a8.5173.465e` avant la tâche 2.2h, `b410.c37b.6ba6` avant la tâche 2.2g, `21ec.f4b1.8bdc` avant la tâche 2.2e) | Le 10 bleu tire exprès à côté du but (2,3 m à l'extérieur du poteau). `tir · … → non_cadre`, `ballon_mort · … → sortie_de_but`, `possession · Équipe B → remise` : pas de corner. **Le ballon continue derrière le but**, s'arrête contre la limite et retombe (`Ballon : hauteur` revient à `0,00 m` à `00:01`). Le gardien jaune sort le chercher, le porte devant son but, le remet à `00:09` (`remise_en_jeu · Équipe B n° 1 → jouee`) et joue aussitôt le six mètres vers le carré 4, qui contrôle et remonte le terrain balle au pied. Terminal : `200 pas simulés, 13 événements.` |
| `./simu situation S27 --graine 1` | `de83.f29d.5e57` (`5182.53c5.baf0` avant « protéger l'axe », `6925.d9b1.63db` avant la tâche 2.2h, `436e.3b5b.21f5` avant la tâche 2.2g, `d9b6.74da.60cd` avant la tâche 2.2e) (`720d.4635.7f84` avant la tâche 2.2, étape 3 : mêmes événements, moins de bleus courent vers les passes jaunes) | Tir de 8 m dans le coin : le gardien n'a pas le temps (portée 1,28 m pour 2,66 m). `tir · … → cadre`, `but · Équipe A n° 10 → valide`. **Le ballon finit au fond du filet**, 2 m derrière la ligne, et tombe. Le gardien jaune va l'y prendre (`Motif : remise`) et le renvoie au sol vers le rond central à `00:02` ; le carré jaune 10, qui a trotté jusqu'au centre, l'y reçoit et engage à `00:05` (`remise_en_jeu · Équipe B n° 10 → jouee`), par une passe vers le 11 ; le 11 part balle au pied (depuis la tâche 2.2a2, le rond bleu 7 sort sur lui, à `00:11` depuis la tâche 2.1e, `Motif : cadrage`) ; depuis la tâche 2.1e, son tir est contré à `00:18`, il reprend le ballon et tire à côté à `00:19` (avant : un seul tir, au-dessus, à `00:19`). Le buteur bleu, figé par le fichier, reste dans le camp jaune : pour voir l'engagement attendre son retour, lance `s27-engagement`, juste dessous. **Depuis la tâche 2.2h**, la fin change : l'engagement est joué au pas 59, le 11 jaune contrôle au pas 71, conduit jusqu'au pas 193 et tire à côté (`tir · Équipe B n° 11 → non_cadre`, un seul tir). Terminal : `200 pas simulés, 16 événements.` (18 avant la tâche 2.2h) |
| `./simu situation s27-engagement --graine 1` | `1431.5bda.620e` (`165d.5996.88a6` avant la tâche 2.2i : mêmes treize événements, des tirages de plus ; `f5d6.1573.1dc6` avant « protéger l'axe », `81eb.6f00.7755` avant la tâche 2.2h, `ca63.213b.f8c0` avant la tâche 2.2g, `42ca.ee3c.d532` avant la tâche 2.2e) (`a892.2195.1ab9` avant la tâche 2.2, étape 3 : mêmes événements, moins de bleus courent vers les passes jaunes) | Le même but, mais le buteur bleu n'est plus figé : après son tir il revient dans son camp **au trot**. Le ballon est au centre à `00:05`, aux pieds du carré jaune 10, qui **attend** (`Ballon : état mort`). L'engagement n'est joué qu'à `00:11`, au moment où le 10 bleu se pose sur la ligne médiane, hors du rond central : `remise_en_jeu · Équipe B n° 10 → jouee`. Depuis la tâche 2.2a2, le rond bleu 7 sort ensuite sur le porteur jaune (`00:16` depuis la tâche 2.1e, `00:17` à la tâche 2.2b, `00:18` avant, `Motif : cadrage`) ; depuis la tâche 2.2b, le rond 10 marque ou couvre (`Motif : marquage`, `couverture`). Les événements sont les mêmes. Terminal : `200 pas simulés, 13 événements.` |
| `./simu situation S28 --graine 1` | `9bfe.df2d.46e9` (`4da9.e7f3.2d00` avant « protéger l'axe », `4924.1bdd.3a8f` avant la tâche 2.2h, `6727.b905.12d0` avant la tâche 2.2g, `1332.384f.3af1` avant la tâche 2.2f, `d685.b1a1.573c` avant la tâche 2.2e) | Pas de tir : le 7 bleu fait une passe trop longue, à ras de terre, droit sur le gardien jaune. Quand le ballon arrive à 1,2 m de lui (`00:01`), il le prend : `controle · Équipe B n° 1 → reussi`, `passe · Équipe A n° 7 → interceptee`, `possession · Équipe B n° 1 → gardien`. Il garde le ballon trois secondes, puis relance à `00:04` vers le carré 4 (`passe · Équipe B n° 1 → recue`). **Depuis la tâche 2.2f**, cette relance part au sol (la ligne vers le carré 4, lue au temps, est jugée ouverte) et le carré 4 la contrôle au `pas 63`, puis part balle au pied ; ce qui suit dans cette case décrit la relance en l'air d'avant. **Depuis la tâche 2.1e**, le carré 4 compte sa vitesse du moment : en freinant, il peut être sous le ballon un dixième de seconde avant lui (1,7 s de course pour 1,82 s de vol). Il **l'attend** : il ralentit, se pose sur le point de chute et le contrôle à `00:06` (`pas 68`), comme pendant la tâche 2.1c. (Aux tâches 2.1d à 2.2b, il estimait arriver après le ballon, l'attaquait en courant et le contrôlait au `pas 69`, 2 m après le point.) Depuis la tâche 2.2b, le rond bleu 10 **marque** un moment le carré 4 qui s'approche (`Motif : marquage`, vers `00:03`) ; les événements sont les mêmes. Terminal : `100 pas simulés, 10 événements.` |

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
| `./simu situation s14-courte --graine 1` puis `s14-longue` | `814b.a22b.b6b0` (depuis le tour 3 de la tâche 2.3c, comme au tour 1 ; `ac67.40ee.07b9` au tour 2, `33a5.f02e.de64` avant la tâche 2.3c, `0102.89b6.03df` avant la correction de la lecture du passeur du 2026-12-15, `da68.716a.4ada` avant la correction du point de coupe du 14, `ff61.d410.8b7a` avant la tâche 2.2i, `a2f1.8020.d3f7` avant la retouche de l'axe du 14, `4da2.c953.4dbd` avant « protéger l'axe », `82c0.1fc2.4819` avant la tâche 2.2h, `ff3d.885f.4767` avant la tâche 2.2g, `4ba6.8097.5cef` avant la tâche 2.2f, `b805.51b0.718c` avant la tâche 2.2e) puis `f9d1.bdeb.1289` (depuis le tour 3 de la tâche 2.3c, comme au tour 1 ; `88b2.fada.f8cd` au tour 2, `4302.3aae.fbfc` avant la tâche 2.3c, `f144.e535.9677` avant la correction du 2026-12-15, `57f1.fdfc.e48e` avant la correction du point de coupe du 14, `a2c5.3b99.d407` avant la tâche 2.2i, `4061.ac2c.d0d7` avant la retouche de l'axe du 14, `ccf6.f6f6.e2a5` avant « protéger l'axe », `3d6b.2cd0.f647` avant la tâche 2.2h, `3b03.c037.95d5` avant la tâche 2.2g, `925c.e5a3.dbd9` avant la tâche 2.2f, `09d5.fd21.fb8f` avant la tâche 2.2e) (`9f8e.f9af.e9c8` puis `1d16.9f10.8c5f` avant la tâche 2.2, étape 3 : la relance est la même, la suite du jeu change) | Onze contre onze, une minute de jeu, six mètres pour les bleus. Ligne `phase · Équipe A → phase_arretee`, le gardien bleu vient au ballon, `remise_en_jeu` à `00:05`, `phase → relance`. Consigne `relance.type` « courte » : il passe à un défenseur central, à 11 m. « longue » : il passe plus loin, à plus de 20 m (avec la graine 1 : vers le latéral 2, à 31 m, depuis la tâche 2.2b ; avant, vers le milieu 7, et un jaune coupait la passe). Ensuite le jeu continue tout seul : passes, conduites, tirs ; depuis la tâche 2.2a2, un défenseur sort sur chaque porteur (`Motif : cadrage`, `coupe_ligne` ou `pressing`). Depuis la tâche 2.2b, les jaunes s'alignent, marquent et couvrent pendant le six mètres aussi (`Motif : alignement`, `marquage`, `couverture`) : en « courte », la passe va toujours au central 3, à 11 m ; en « longue », elle change de destinataire (voir plus haut). Depuis la tâche 2.3c, la relance est la même et la suite change : dans `s14-longue`, deux tacles (`duel`, déclencheur `tacle`, pas 181 et 204) ; au tour 2, les deux tacles restaient et le reste du jeu changeait un peu (un défenseur qui coupait une ligne de passe sans être couvert se tenait devant le porteur) ; au tour 3, il garde de nouveau sa ligne et les deux situations retrouvent le jeu du tour 1. **Ce n'est pas encore un match** : ni jeu de tête, ni tir de loin travaillé (suite de l'étape 2) |
| `./simu situation s15-vision-90 --graine 1` puis `s15-vision-10` | `5e8d.3e3e.7952` (`8e54.1c33.573d` avant la tâche 2.2h, `3453.d2db.7785` avant la tâche 2.2e) puis `5056.f3f5.e8f0` | Un partenaire à 35 m. Vision 90 : le 7 le voit et lui passe. Vision 10 : il ne voit pas si loin et part balle au pied |
| `./simu situation s18-tirs-de-loin-5 --graine 1` puis `s18-tirs-de-loin-1` | `11c1.5297.a747` puis `65e3.96ca.b130` | Le 7 bleu à 20 m du but. Consigne `tirs_de_loin` au cran 5 : il tire (`tir · Équipe A n° 7 → cadre`, puis `arret`). Au cran 1 : il avance balle au pied |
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

1. `./simu verifier` : la dernière ligne est `RÉSULTAT : TOUS LES TESTS PASSENT (1160 sur 1160).` (1149 à la tâche 2.2g, 1048 avant la tâche 2.2g, 1030 à la tâche 2.2, étape 3, 998 à la tâche 2.2 « usure », 987 avant la tâche 2.2 « usure », 977 à la tâche 2.2b, 965 à la tâche 2.2a2, 942 à la tâche 2.1d). Les tests qui portent « tâche 2.1c » dans leur nom montrent un joueur qui attend : à 2,69 m du point de chute, il part au pas 4, freine à partir du pas 12, est posé sur le point au pas 16 et n'en bouge plus (le calcul `../specs/moteur-de-match/calculs/chute_lobee.py`, section 1). Ceux qui portent « variante du 2026-12-11 » montrent le choix : sur un centre, un joueur à 6 m du point attaque et contrôle le ballon au pas 18, un joueur à 4 m attend et le contrôle au pas 17 (même calcul, section 4).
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
| `./simu situation s29-loin --graine 1` | `6491.1923.6f84` | Le même porteur, mais le carré 4 commence 9 m plus loin : le porteur n'arrive jamais à 8 m de lui. Le 4 **ne bouge pas** (`Motif : placement`) ; à la fin (`pas 30`), ils sont encore à 9 m l'un de l'autre. Terminal : `30 pas simulés, 3 événements.` |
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
| `./simu situation s50-cran-3 --graine 1` | `f0eb.75b9.76a2` (`0597.70d4.01de` avant la tâche 2.3c, `ca7c.9616.8b4b` le 13) | La même scène avec le pressing normal (cran 3) : les deux rentrent, puis à `00:01` (pas 11) le rond bleu 4 **sort sur le porteur** (`Motif : cadrage`) ; le rond bleu 5 se place **derrière lui** (`Motif : couverture`). **Depuis la tâche 2.3c**, le 4, qui rattrape son point avec du retard, passe à moins de 1,5 m du porteur ; couvert par le 5, il **tacle** au pas 31 (`duel`, déclencheur `tacle` ; graine 1 : `defenseur_elimine`, il reste planté, `Motif : elimine`), et le 5 prend sa place (`Motif : cadrage`). Avant, il s'arrêtait à 2 m du porteur, les trois pastilles alignées vers le but |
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
| `./simu situation s60-passe-sans-prise --graine 1` | `42bb.0f32.f9c0` | La même passe avec le moteur du 13 : le carré 10 reçoit **seul** (ligne `controle` du journal : `pression` 0), tire à `00:04` (pas 42) et **marque** (ligne `but`, pas 49). C'est exactement ce que Raphaël a vu dans le match 42 |
| `./simu situation s50-ballon-bas --graine 1` | `a9df.88fd.acbd` | Le carré jaune 9 avec le ballon tout près de la ligne de but, sur le côté. Les deux ronds bleus 4 et 5, d'abord 2 m plus haut que lui, **descendent en courant plus bas que le ballon** et s'arrêtent vers `00:01` (pas 16 et 19), `Motif : fermeture_axe`. Ils ne sont pas dans le triangle en pointillé : c'est voulu (le ballon est excentré ; se mettre dans le triangle est le rôle de celui qui sort, absent ici) |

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
| `./simu situation s55-fort --graine 1` | `f91f.ce57.c2b0` (`d179.7880.2784` avant la tâche 2.3c ; depuis, le 10 reprend le ballon au carré 5 par un tacle au pas 22) | Le carré 5 a 90 d'anticipation : il part presque à chaque graine (chance 0,93 depuis le 2026-12-15 ; sur les graines 1 à 20, il part à chacune) |
| `./simu situation s55-sans-anticipation --graine 1` | `c5b2.2c84.f124` (`2426.9eb0.1123` avant le 2026-12-15 : les 32 premiers pas sont les mêmes, la suite change) | La règle éteinte (clé `regles_eteintes` du fichier) : le carré 5 ne part jamais avant la passe ; le 10 contrôle au pas 13, le carré 5 à 3,3 m de lui |
| `./simu situation s55-derriere --graine 1` | `f260.10e4.f1a7` | Le carré 5 à la place d'avant la correction, 5 m sur le côté du 10 : il ne pourrait toucher le ballon qu'après le 10. **Il ne part sur aucune graine** (`Motif : marquage`), et le 10 contrôle au pas 13. Avant la correction, ce joueur partait six fois sur dix et arrivait dans le dos du receveur |
| `./simu situation s56 --graine 1` | `97df.45b4.02fa` (`5e4a.8090.ddea` à la S56 reposée, avant la correction de la lecture du passeur du même jour : le 7 conduit désormais jusqu'au pas 22 au lieu du pas 17, la suite change) | **Reposée le 2026-12-15** : l'équipe bleue joue `base-442-rayon-1` (rayon de liberté au cran 1, la règle des petites scènes) et le carré 5 (0 d'anticipation) est en (54 ; 1,46), presque sur la ligne. Le rond 10 **ne se démarque pas** (`Motif : placement`, il reste à sa place) ; au pas 2, **le rond 7 conduit le ballon** (`Geste : CONDUIRE`), il ne passe pas. Le carré 5 ne part pas au pas 1 (il ne part plus qu'environ une fois sur six cents graines depuis la correction de la lecture du passeur, deux sur cent avant) : il va marquer le 10 |
| `./simu situation s56-fort --graine 1` | `9d9d.73a0.855c` | Le carré 5 a 100 d'anticipation, en (54 ; 1,99) : il lit juste, il ne part sur aucune graine ; le 7 conduit, comme dans `s56` |
| `./simu situation s56-part --graine 1` | `90f7.9920.af6b` | **La fausse anticipation, à coup sûr** : la même scène, mais le fichier impose au carré 5 de lire la passe comme évidente (clé `tirages_de_lecture`). Au pas 1, **le carré 5 part vers la ligne** (`Motif : anticipation`) ; le 7 conduit et ne passe pas. Le carré 5 court vers son point de coupe jusqu'au pas 9 (`00:00`), où il est sur la ligne, devant le 7, à 1,7 m de sa place ; au pas 10 il redevient un joueur ordinaire (`Motif : marquage`). Journal : `anticipation · Équipe B n° 5 → fausse` (fin au pas 10) |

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
| `./simu situation s56 --graine 1` | `97df.45b4.02fa` | Le carré 5, à 2,5 m de l'endroit où le 10 toucherait le ballon, rend la passe moins sûre : le 7 conduit au pas 2 (comme avant), et le carré 5 ne part presque plus jamais à tort |
| `./simu situation s56-part --graine 1` | `90f7.9920.af6b` | Inchangée : le départ pour rien, à coup sûr |

- **Sur un match** : `./simu match --graine 42` donne `Match joué : 46593 pas simulés, 5826 événements.` et `Empreinte : 23da.9090.8cd2` ; `./simu match --graine 18` : `44837 pas simulés, 5734 événements.` et `Empreinte : bb27.28cf.bbce`. Puis, depuis la racine du dépôt, `python3 specs/moteur-de-match/calculs/anticipations_du_match.py jeu/sorties/matchs/match-42.journal.jsonl` : `Match : 64 buts, 183 tirs, 1579 passes`, `Anticipations … : 32`, `par issue : juste 22 ; fausse 10 ; interrompue 0`, `par cause : evidente 25 ; intuition 7`. Depuis R114 (empreinte `a31f.2919.28da`, section « On ne tacle pas un ballon déjà parti ») : `Match : 46 buts, 157 tirs, 1531 passes`, `Anticipations … : 43`, `par issue : juste 32 ; fausse 11 ; interrompue 0`, `par cause : evidente 35 ; intuition 8`. Au tour 2 de la tâche 2.3c (empreinte `bf07.a0e6.7cda`, section « Tacler, dribbler, retourner ») : `Match : 52 buts, 165 tirs, 1536 passes`, `Anticipations … : 30`, `par issue : juste 23 ; fausse 5 ; interrompue 2`, `par cause : evidente 24 ; intuition 6` (au tour 1, `024b.b2d3.1bc1` : 52 buts, 153 tirs, 1520 passes, 43 anticipations, juste 38, fausse 5, interrompue 0, evidente 36, intuition 7).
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
| `./simu situation s31 --graine 1` | `750f.b785.6859` | Le rond 7 fonce à 5 m/s sur le carré 4, qui cadre ; **au pas 14, le 4 tacle** : avec la graine 1, il **le manque** (`duel`, issue `defenseur_elimine`) : il reste planté une seconde (`Motif : elimine`), puis revient (`Motif : retour` au pas 24, `cadrage` ensuite) ; le 7, libre, part balle au pied. Terminal : `40 pas simulés, 5 événements.` |
| `./simu situation s32-agressivite-1 --graine 1` | `7794.7e21.1112` | Le carré 6, très rapide (vitesse 90), rattrape le rond 7 par derrière, le dépasse et se place devant lui (`Motif : cadrage`) : **aucun tacle** en 60 pas (agressivité au cran 1). Terminal : `60 pas simulés, 3 événements.` |
| `./simu situation s32-agressivite-5 --graine 1` | `d4d9.3f22.5d78` | La même poursuite, agressivité au cran 5 : **le carré 6 tacle par derrière au pas 30** (`duel`, déclencheur `tacle` ; graine 1 : `defenseur_elimine`) |
| `./simu situation s33 --graine 1` | `21d5.171c.b2db` | Le rond 7 (dribble 80, curseur `dribble` au cran 5) face au carré 4 figé à 1,5 m : il temporise au pas 1, puis **dribble au pas 2** (`duel`, déclencheur `dribble`, issue `defenseur_elimine` avec la graine 1) et conduit ; jamais de faute |
| `./simu situation s34 --graine 3` | `08cb.8f01.f926` | S32 au cran 5, graine 3 (la première des graines 1 à 20 où ce tacle est une faute) : au pas 30, `duel` (issue `faute`), `faute` (victime 7), `ballon_mort` ; le 7 revient sur le lieu de la faute et tire le **coup franc au pas 80** (`remise_en_jeu`, sorte `coup_franc`, en `[14.50, 0.00]`) vers le 8. Terminal : `100 pas simulés, 12 événements.` |
| `./simu situation s34-surface --graine 3` | `b430.dba6.47ce` | La même faute dans la surface du carré 6, en (97 ; 0) : **pas de penalty**, le coup franc est tiré au bord de la surface, au pas 80 (`remise_en_jeu` en `[36.00, 0.00]`) |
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
| `./simu situation s61-tir --graine 1` | `0621.8d42.d11a` | Le 7 tire de 55 m : ligne `tir` au pas 1, aucune ligne `duel`, le carré 4 ne le contre pas |
| `./simu situation s61-conduite --graine 1` | `7221.a76e.2462` | Le 7 **conduit** au lieu de passer : le ballon est encore au pied, le tacle est un vrai duel, comme avant R114 : au pas 1, `duel` (`ballon_gagne`, tirages écrits dans le fichier) puis `possession` ; le carré 4 part balle au pied |
| `./simu situation s61-avant --graine 1` | `fd35.8452.069e` | Le tacle part **un pas avant** la passe : au pas 1, `duel` (`defenseur_elimine`) ; le carré 4 reste planté du pas 1 au pas 10 (`Motif : elimine`) ; au pas 2, la passe du 7 part et file à travers lui. C'est voulu : le défenseur s'est jeté et a manqué le ballon. **Ne le prends pas pour le même défaut** : en visionneuse, un défenseur figé avec une passe qui part 0,1 s plus tard est ce cas-là |
| `./simu situation s61-avant-faute --graine 1` | `a3b2.bfa5.a79d` | Le même tacle un pas avant, mais il touche le 7 : au pas 1, `duel` (`faute`), `faute`, `ballon_mort` ; **aucune passe**. Au pas 2, une ligne `anomalie_technique` (PASSER refusé, le ballon est mort) : c'est la passe écrite dans le fichier qui ne peut plus partir, c'est attendu dans cette situation |
| `./simu situation s61-jambes --graine 1` | `cd05.f901.139b` | Le carré 4 est **sur la trajectoire** de la passe : au pas 1 la passe part et lui arrive dans les jambes (`controle` du carré 4, passe `contree`), **sans ligne `duel` au pas 1**. La suite (le 7 reprend le ballon, nouveaux duels ballon au pied) est produite par le jeu |

Ce qu'il faut savoir :

- **Le compteur dans `./simu match`** : sous la « Défense des tirs », une ligne vide puis deux lignes. `Tacles sans objet (ballon parti au même pas, R114) : …` compte les tacles devenus sans objet dans le match (compté pendant le jeu, rien n'est écrit dans le journal ; une ligne de journal `tacle_sans_objet` pour les voir en visionneuse reste **à valider** par Raphaël, point 102, format à confirmer par le CTO). `Duels au sol au pas d'une frappe du même porteur : 0, attendu 0. CORRECT` relit le journal : il doit valoir 0 sur toute graine. S'il affiche autre chose que `0` et `CORRECT`, copie l'écran et donne-le au CEO.
- **Sur un match** : `./simu match --graine 42` donne `Match joué : 43535 pas simulés, 5708 événements.`, `Empreinte : a31f.2919.28da`, puis `Tacles sans objet (ballon parti au même pas, R114) : 17` et `Duels au sol au pas d'une frappe du même porteur : 0, attendu 0. CORRECT` ; `./simu match --graine 18` : `44510 pas simulés, 5776 événements.`, `Empreinte : e392.8343.3336`, `Tacles sans objet … : 12`, `… : 0, attendu 0. CORRECT`. Dans le match 42 : 26 tacles (16 ballons gagnés, 7 manqués, 3 fautes ; deux au même pas qu'un dribble), 14 dribbles seuls (6 réussis), 46 buts, 157 tirs, 1531 passes (avant R114 : 37 tacles, dont 6 duels au même pas qu'une passe du même porteur, tous `defenseur_elimine` ; 52 buts, 153 tirs, 1520 passes). Des signaux, jamais des cibles : rien n'a été réglé pour les obtenir.
- **Ce qui a changé ailleurs** : une seule situation sur 105, `s55` en graine 1 : le carré 5 y taclait le 10 au pas même de sa passe et gagnait un ballon déjà parti ; elle retrouve exactement son empreinte d'avant la tâche 2.3c (`8390.94a2.f204`). Les autres, dont S20, S30, S31 à S34, S50 `cran-3`, S53 et S54, n'ont pas bougé. Tous les matchs changent (nouvelles empreintes dans le tableau du haut). Avec la tâche 2.3c éteinte (`MoteurAgents.SansTacleNiDribble`, réservé aux tests), les matchs gardent leurs empreintes d'avant : `23da.9090.8cd2` pour la graine 42, `bb27.28cf.bbce` pour la 18.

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
Ce que tu dois voir : les sept lignes habituelles, dont `Empreinte : a31f.2919.28da` (la même que sans l'option),
  puis la ligne `Notes du porteur écrites dans : sorties/matchs/match-42.decisions.jsonl (4213 décisions ; hors du journal,
  l'empreinte est la même que sans l'option).`, puis les blocs habituels de fin.
  Avec la graine 18 : `Empreinte : e392.8343.3336` et `(4125 décisions ; …)`.
Si tu vois autre chose : copie le message et donne-le au CEO.
```

Le fichier `sorties/matchs/match-42.decisions.jsonl` (environ 11 Mo) se lit avec un éditeur de texte : une ligne par décision.
- La première ligne : `{"genre":"entete","format":"notes-du-porteur","version_format":1,"graine":42,"journal":"match-42.journal.jsonl"}`.
- Puis une ligne `"genre":"decision"` par décision : `pas` (le pas où le geste est joué, le même que dans le journal), `equipe`, `numero`, `position` du porteur, `phase`, `pression` (R35), `adv_proche_m` (distance du porteur à l'adversaire le plus proche, gardien compris), `possession_pas` (pas depuis qu'il a le ballon), `cas` (`jeu`, `remise` ou `gardien` ; sur une remise et pour le gardien, seules les passes sont notées), `choix` (l'option à la meilleure note) et `choix_cible`, puis `options` : pour chacune, `option`, `cible` (le partenaire visé, ou l'adversaire d'un dribble), `point` visé, `p` (la réussite qu'il en attend), `note_sans_bruit` et `note` (celle qu'il compare, avec le petit hasard de la décision), `fermeture` (passe au sol : la menace qu'il lit sur la ligne ; conduite : la gêne sur le chemin ; tir : la part du cône occupée), `reception` (passe au sol : la pression qu'il lit autour du receveur ; passe lobée : la gêne à la réception), `longueur_m`, et `adv_receveur_m` (pour une passe : la distance du partenaire visé à son adversaire le plus proche). `null` quand le champ est sans objet.
- La dernière ligne : `{"genre":"fin","decisions":4213,"empreinte":"a31f.2919.28da"}` : l'empreinte du journal joué en même temps.

La première décision du match de la graine 42 est celle du coup d'envoi (pas 1, Équipe A n° 7, `"cas":"remise"`, `"choix":"passe_sol","choix_cible":11`) : c'est la première `passe` de la liste des événements, du 7 vers le 11.

Pour lire ces notes en chiffres (section 5 du programme de mesure de l'évitement du duel ; il faut Python 3, déjà sur le Mac) :

```
Commande à copier : python3 -I outils/mesure_evitement_duel.py --notes-seulement 42 18
  (après ./simu match --graine 42 --notes-du-porteur et ./simu match --graine 18 --notes-du-porteur)
Ce que tu dois voir : `== 5. Notes du porteur … ==`, une ligne par graine qui finit par `identique au journal`, la note
  moyenne de la passe, du dribble, de la conduite et de l'attente quand un défenseur est à moins de 3 m, puis la ligne
  `Dribble à la meilleure note mais passe choisie (fichier) : 0 sur 2591 décisions sous pression (0.00 %) ; attendu 0, …`.
Si une graine n'a pas son fichier de notes, le programme le dit et donne la commande à lancer.
```

Sans `--notes-seulement`, le programme fait aussi ses quatre premières sections (mesure du 2026-12-15) et ajoute la cinquième si chaque graine a son fichier de notes.

## Les options

- `--moteur <nom>` et `--scenario <nom>` (commandes `match`, `rejouer`, `lot`) remplacent, le temps d'une commande, ce que dit le fichier `donnees/par-defaut.json`.
- `--sans-positions` (commande `match`) n'écrit pas les positions dans le fichier ; l'empreinte ne change pas.
- `--notes-du-porteur` (commande `match`, moteur à agents seulement) écrit en plus, dans un fichier à part, les notes que le porteur donne à chaque option à chaque décision ; le journal et l'empreinte ne changent pas (voir « Les notes du porteur » juste au-dessus).
- `--sans-ouvrir` (commandes `rejouer` et `situation`) fabrique la page sans ouvrir le navigateur.
- `--premiere-graine <numéro>` (commande `lot`) : la première graine du lot, à la place de 1. `./simu lot --matchs 1000 --premiere-graine 2001 --moteur factice --scenario essai` joue les graines 2001 à 3000.

## Les fichiers que tu peux ouvrir

- `donnees/par-defaut.json` : le moteur et le scénario pris quand la commande n'en nomme pas. Depuis la tâche 1.4c2 : `agents` et `base`.
- `donnees/scenarios/base.json` : le scénario du match complet du moteur à agents : `equipe-a` contre `equipe-b`, la tactique `base-442` des deux côtés, un terrain de 105 m sur 68.
- `donnees/factice/reglages.json` : les valeurs de réglage du moteur factice, chacune avec son unité et ce qu'elle change. Changer une valeur change le match, donc l'empreinte. **Remets la valeur d'origine ensuite.**
- `donnees/factice/seuils-d-essai.md` : le tableau des seuils que lit la commande `lot`. Tu peux le lire tel quel. Les nombres s'y écrivent avec un point (`2.5`, pas `2,5`) : une virgule arrête la commande avec un message qui le dit.
- `donnees/reglages/agents.json` : les 194 valeurs de réglage du moteur à agents, recopiées de sa spécification. Chaque valeur a son unité et son mécanisme, en français. `situation` exige qu'elles y soient toutes (une valeur retirée arrête la commande en la nommant et en disant comment la réécrire). La physique en lit 67 (course des joueurs, ballon, passes, contrôle, course au ballon, remises, abords du terrain, engagement, jeu effectif, tir, gardien provisoire) et le placement quinze : changer l'une d'elles change ce qu'on voit, par exemple `ballon.roulement_base` à 0.8 (au lieu de 0.4) arrête le ballon de `s02` à 28,55 m au lieu de 35,59. 49 autres ne sont pas encore lues : l'en-tête du journal les déclare dans `reglages_moteur_non_lus`.
- `donnees/situations/` : les situations de test du moteur à agents : `immobile`, `s01` à `s03` et leurs variantes, puis celles du placement (`s04` à `s10`, `s36`) et celles du ballon joué (`s03-b`, `s22` à `s26`).
- `donnees/tactiques/` : `base-442.json`, la tactique d'essai, et ses variantes pour les situations du placement (un seul réglage changé dans chacune, dit par son nom).
- `donnees/equipes/` : les deux équipes d'essai du moteur à agents, onze joueurs chacune, avec leurs dix-sept champs (tous les attributs à 50, la taille à 180).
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

Commande à copier : `./simu match --graine 42`. Après les sept lignes habituelles, tu dois voir une ligne vide puis douze lignes dont les cinq premières commencent ainsi, à partir de `Défense des tirs, sur 1 match (157 tirs)` (les sept autres sont décrites juste après) : `0 : 134 ; 1 : 23 ; 2 : 0 ; 3 et plus : 0`, `Tirs ouverts … 134 sur 157 (85,4 %)`, `Tirs contrés : 43 sur 157 (27,4 %)`, `Tirs pris hors de la surface : 0 sur 157 (0,0 %)`. L'empreinte est `a31f.2919.28da` (R114, 2026-12-15). (Au tour 3 de la tâche 2.3c, le même match qu'au tour 1 : 153 tirs, `0 : 135 ; 1 : 18`, 32 contrés, empreinte `024b.b2d3.1bc1`. Au tour 2 de la tâche 2.3c : 165 tirs, `0 : 145 ; 1 : 20`, 45 contrés, empreinte `bf07.a0e6.7cda`. À la correction de la lecture du passeur, avant la tâche 2.3c : 183 tirs, `0 : 157 ; 1 : 26`, 42 contrés, empreinte `23da.9090.8cd2`. À la correction du point de coupe, avant celle de la lecture du passeur : 133 tirs, `0 : 118 ; 1 : 15`, 37 contrés, empreinte `2b41.e54a.fa97`. À la tâche 2.2i, avant la correction du point de coupe : 97 tirs, `0 : 82 ; 1 : 15`, 23 contrés, empreinte `1d34.aae5.bcc6`. Avant la tâche 2.2i, « anticiper une passe », à la retouche de l'axe du 14 : 152 tirs, `0 : 124 ; 1 : 28`, 124 ouverts sur 152 (81,6 %), 35 contrés, empreinte `b26e.c395.8c36`. Le 13, avant la retouche de l'axe du 14 : 142 tirs, `0 : 134 ; 1 : 8`, 33 contrés, empreinte `e872.1582.08ea`. Avant « protéger l'axe et le but », 2026-12-13 : 155 tirs, `0 : 155`, 155 ouverts sur 155, 1 contré, empreinte `5bb6.6063.391a`.) Avec `--sans-positions`, le triangle et la surface disent « non mesurable » (le journal n'a pas les positions) ; les tirs contrés restent comptés.

### Les sept lignes de plus (retouche de l'axe, 2026-12-14)

Sous les cinq lignes, sept lignes de plus départagent les causes, toujours sur les **positions réelles** du journal. Des signaux, jamais des cibles ; ajouter ces lignes n'a pas changé le moteur. Les nombres ci-dessous sont ceux du match 42 depuis R114 (empreinte `a31f.2919.28da` ; au tour 3 de la tâche 2.3c, `024b.b2d3.1bc1`, comme au tour 1 : `123 sur 153 (80,4 %)`, moyenne `0,20` ; au tour 2, `bf07.a0e6.7cda` : `133 sur 165 (80,6 %)`, moyenne `0,19` ; à la correction de la lecture du passeur, `23da.9090.8cd2` : `143 sur 183 (78,1 %)`, moyenne `0,22` ; à la correction du point de coupe, `2b41.e54a.fa97` : `101 sur 133 (75,9 %)`, moyenne `0,25` ; à la tâche 2.2i, `1d34.aae5.bcc6` : `73 sur 97 (75,3 %)`, moyenne `0,26` ; avant elle, `b26e.c395.8c36` : `107 sur 152 (70,4 %)`, moyenne `0,30`).

1. **Une seconde avant le tir** : le même triangle, lu une seconde avant le départ et depuis la place qu'avait le tireur à ce moment-là. Sur le match 42 : `120 sur 157 (76,4 %)` sans défenseur dedans, moyenne `0,24`.
2. **Défenseurs au tir, par motif** : combien de défenseurs de champ ont le motif `cadrage`, `couverture`, `fermeture_axe` ou `marquage` à l'état du pas d'avant le tir, par tir en moyenne, et le chemin qu'ils ont fait pendant la dernière seconde. **À savoir** : la distance qui leur reste jusqu'à leur cible n'est pas écrite dans le journal (le moteur n'y met que le motif et la position), et la modifier changerait l'empreinte ; on lit donc le chemin déjà fait, qui dit s'ils sont encore en course.
3. **Ballon reçu puis tir** : combien de tirs suivent une passe que le tireur a reçue dans les 10 s d'avant, le délai moyen entre la fin de la passe et le tir, et combien sont pris dans les 3 s après une passe reçue à 25 m ou moins du but.
4. **Ballon plus bas que la ligne** : la part des tirs où le ballon est plus près de la ligne de but que le meneur de la ligne défensive (la position réelle du meneur, pas celle qu'il visait).
5. **Tirs contrés** : l'équipe du contreur, son motif, et sa distance moyenne à la trajectoire au départ du tir (du point de départ au point où le ballon franchit la ligne de but).
6. **Tireur seul, attaquants sans preneur** : la distance du tireur à son défenseur de champ le plus proche une seconde avant qu'il reçoive le ballon, et, au moment du tir, combien d'autres attaquants dans la zone de danger (25 m du but) n'ont aucun défenseur de champ à moins de 8 m.

Les seuils de lecture (10 s, 3 s, 25 m, 8 m) sont des conventions de mesure, écrites dans `jeu/src/Mesures/DefenseDesTirs.cs` ; un test vérifie que les 25 m restent ceux du réglage `axe.distance_danger`. Avec `--sans-positions`, seules les mesures de la réception (3) restent, tirées des événements ; les autres disent « non mesurable ».

Ce que tu dois voir avec `./simu match --graine 42` : douze lignes sous `Défense des tirs, sur 1 match (157 tirs)`, dont `Tirs qui suivent un ballon reçu par le tireur (10 s au plus) : 157 sur 157`, `Ballon plus bas que la ligne défensive … : 15 sur 157 (9,6 %)`, `Tirs contrés, le contreur : de l'équipe adverse 43, de l'équipe du tireur 0`, et `Autres attaquants dans la zone de danger (25 m du but) : 320, dont 5 sans défenseur à moins de 8 m` (au tour 3 de la tâche 2.3c : 153 tirs, 153 sur 153, 11 sur 153, 32 contrés, 307 dont 4 ; au tour 2 de la tâche 2.3c : 165 tirs, 165 sur 165, 10 sur 165, 45 contrés, 347 dont 6 ; à la correction de la lecture du passeur : 183 tirs, 182 sur 183, 13 sur 183, 42 contrés, 385 dont 6 ; à la correction du point de coupe : 133 tirs, 133 sur 133, 8 sur 133, 37 contrés, 284 dont 3 ; à la tâche 2.2i : 97 tirs, 97 sur 97, 13 sur 97, 23 contrés, 193 dont 0 ; avant elle : 152 tirs, 151 sur 152, 13 sur 152, 35 contrés, 318 dont 4).

`./simu lot --matchs 100` affiche les mêmes lignes sur tous les matchs, à la suite des compteurs des joueurs au ballon, et les écrit dans `compteurs-course-au-ballon.txt`.

**Un écart à connaître avec `specs/moteur-de-match/calculs/tirs_du_match.py`.** Le moteur écrit un tir à sa fin (3 à 6 pas après son départ). Le script lit la dernière trame écrite avant la ligne du tir, donc l'état de la fin du tir (ballon en vol) : sur le match 42 il trouve 146 tirs à 0 défenseur et 9 à 1. Les mesures du jeu lisent, comme la consigne le dit, l'état du pas d'avant le **départ** du tir : sur le match 42, 155 tirs à 0. Les deux lectures disent la même chose (presque aucun défenseur sur la trajectoire) ; seule la première est celle de la décision du tireur.
