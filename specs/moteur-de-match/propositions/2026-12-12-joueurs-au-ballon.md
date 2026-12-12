# Proposition du 2026-12-12 : joueurs envoyés au ballon, passes coupées dès la frappe

Écrite par `design-technique`. Le CEO la reportera dans `specs/moteur-de-match/01-etapes-1-2.md` après relecture : sous R57 pour le sujet 1, sous R58 et R37 pour le sujet 2. Elle reste à relire par `design-tactique`.

Sources : la relecture du CTO (`memoire/seances/2026-12-12-etape-2-tache-2-1e/chef-cto-relecture-retouche.md`, point 2) et le diagnostic (`tech-moteur-physique-diagnostic.md`, point 5, même dossier). Règles lues : R57 et sa variante 2.1e retouchée, R58, R59, R32 à R45, R75, R76, R79, ainsi que l'ordre des opérations d'un pas (sous R1). Repères réels : `recherche/statistiques/01-reperes-moteur-etapes-1-2.md` et `03-duels-fautes-tacles.md`. Aucune recherche web n'a été faite.

Calcul : `python3 specs/moteur-de-match/calculs/joueurs_au_ballon.py`, depuis la racine du dépôt. **Il n'a jamais été lancé, parce que je n'ai aucun outil pour le faire. Le CEO doit le lancer.** La sortie doit finir par « RÉSULTAT : aucun écart ». Le bloc « VALEURS À REPORTER » remplit les cases marquées « à confirmer par le CEO » ci-dessous.

```
RELECTURE TECHNIQUE — 2026-12-12 (proposition, pas encore dans la spec)
VERDICT : codable une fois les deux points « À VALIDER PAR RAPHAËL » tranchés (valeurs par défaut écrites)
À PRÉCISER : rien pour coder ; les valeurs de la section 1 du calcul sont à confirmer par le CEO
CONTRADICTIONS : aucune avec R75, R79 (précision avant 2.3a) ni avec la variante 2.1e. Une ressemblance à vérifier pour R55 (tir contré), voir la fin.
AJOUTS AU MODÈLE DE DONNÉES : deux réglages, `chasse.k_interception` et `controle.rayon_surpris` ; aucun champ d'état nouveau
```

---

## Sujet 1 : au plus k joueurs par équipe au ballon

### Pourquoi 9 défenseurs courent sur la même passe

R57 dit aujourd'hui : « tout adversaire de champ qui a un point d'accès y court ». La variante 2.1e cherche le point d'accès sur **toute** la trajectoire prévue, jusqu'à l'arrêt du ballon. Or un ballon qui s'arrête finit toujours par être rejoint. Après 6 à 9 secondes, presque tout adversaire peut être au point d'arrêt à temps, ou à un point situé juste avant. Presque tout le bloc a donc un point d'accès, et tout le bloc court.

Ces points ne servent que si le receveur rate son contrôle. Pourtant, ceux qui les visent quittent leur place pendant toute la passe. Si la coupe échoue, il n'y a plus de bloc, et la hausse des tirs des deux côtés en découle. C'est l'hypothèse du CTO. Le calcul (section 1) la montre sur une passe type, et les compteurs ci-dessous doivent la prouver sur le lot.

### La règle proposée (remplace la dernière phrase du point « Ballon au sol en mouvement » de R57)

**Champ.** La règle vaut pour le ballon au sol en mouvement qui a un partenaire visé, motif `interception`. C'est le seul cas où R57 envoie aujourd'hui plusieurs joueurs d'une même équipe. Les autres cas ne changent pas :
- *Partenaire du receveur* : seul le partenaire visé court (`reception`). Ses coéquipiers gardent la cible de leur Décision. Un soutien du receveur relève des appels, donc de l'étape 3.
- *Ballon libre* (à l'arrêt, ou en mouvement sans partenaire visé) : un joueur par équipe, celui qui a le plus petit temps d'accès (`ballon_libre`). Rien ne change.
- *Ballon lobé* : un adversaire au plus, avec `chasse.marge_lobee`. Rien ne change.

**Les candidats.** À chaque pas, ce sont les adversaires de champ du passeur qui décident, dont la réaction est écoulée, et qui ont un point d'accès selon la variante 2.1e retouchée. Le point peut être gardé d'un pas précédent ou trouvé à ce pas.

**Le classement.** Les candidats sont rangés selon les critères suivants, dans cet ordre :
1. **le pas où le ballon atteint leur point d'accès**, compté en pas absolus, le plus petit d'abord. C'est « le premier au ballon », c'est-à-dire celui qui le touchera le premier s'il est là ;
2. à égalité, **celui qui court déjà** (motif `interception` dans l'état du pas, pour la même trajectoire) ;
3. à égalité, la **distance du joueur à son point d'accès** dans l'état du pas, la plus petite d'abord ;
4. à égalité, le **plus petit numéro**.

**Ceux qui courent.** Ce sont les `chasse.k_interception` premiers du classement. Chacun suit la variante 2.1e sans changement : il choisit entre attendre et attaquer, et le filet s'applique.

**Pourquoi « le premier au point » plutôt que « le plus rapide ».** La variante 2.1e donne déjà ce pas : c'est le k de « là au pas k », calculé avec le temps lancé. On ne compare pas les n_attente : ils disent quand un joueur est posé, pas quand le ballon arrive. Un joueur rapide dont le point est loin sur la trajectoire passerait alors devant celui qui coupe la passe dès son début.

**Pas d'aller-retour.** Un joueur qui court n'est remplacé que par un candidat dont le pas est **strictement** plus petit (critère 2). Le pas du point d'un joueur qui court est fixe, puisque son point est gardé. Le plus grand pas parmi ceux qui courent ne peut donc que baisser, et il reste au moins égal au pas en cours. Il ne peut y avoir qu'un nombre fini de remplacements par trajectoire.

**Les autres.** Un adversaire candidat mais non retenu, ou qui vient d'être remplacé, garde ou reprend la cible de sa Décision du pas. Cette cible vient du placement corrigé par l'alignement (R77) et le marquage (R78). Pendant une passe, il n'y a pas de porteur, donc ni défenseur désigné (R75) ni couverture (R79). Son « choix de course au ballon » est vidé. S'il est retenu plus tard, c'est le cas (c) de la variante 2.1e : il choisit au pas où il est envoyé.

**Le premier qui échoue.** S'il touche le ballon et rate son contrôle, le ballon change de trajectoire, puis devient libre, et c'est la règle du ballon libre qui s'applique. Si le ballon passe sans qu'il l'ait eu (cas (b) de 2.1e), il perd son point : le classement se refait, et le suivant peut partir. Cela fait une « seconde vague » d'un joueur, pas de toute l'équipe.

### La valeur de k

| Réglage | Valeur de départ | Unité | Domaine | Rôle |
|---|---|---|---|---|
| `chasse.k_interception` | **1** | joueurs | entier de 1 à 10 (refusé avant le match hors de ce domaine) | Nombre maximal d'adversaires que R57 envoie vers une passe au sol. **À 10, on retrouve exactement la règle d'aujourd'hui** (10 joueurs de champ) : c'est le test de non-régression |

**Ce qui appuie k = 1 sur le football réel.** Ce n'est pas une source : `recherche/` ne contient aucun chiffre sur le nombre de défenseurs qui attaquent une même passe, et je n'ai pas fait de recherche web. C'est un raisonnement sur le principe défensif « un joueur attaque le ballon, les autres tiennent leur place ou couvrent ». Ce principe est celui que le doc donne déjà au jeu avec ballon : un seul défenseur face au porteur (chapitre 7 ; R75), un seul partenaire en couverture (R79), qui reste derrière et ne va pas au ballon.

Deux ordres de grandeur, tous deux « à vérifier » dans la fiche :
- 7 à 9,6 interceptions par équipe et par match (`03-duels-fautes-tacles.md`) ;
- 3,12 % des passes touchées par un adversaire dans les 0,4 s (R19, ligue allemande).

Ils décrivent un football où la plupart des passes passent sans qu'un défenseur ne les dispute. C'est incompatible avec 6 300 « attaque » `interception` par match.

**k = 2** reste possible : un défenseur attaque, et un second suit en cas de raté. Mais la seconde vague existe déjà avec k = 1, par le cas (b) ci-dessus. **À VALIDER PAR RAPHAËL** (question au bas du document).

### Le calcul : une passe type (section 1)

A6 en (0 ; 0) passe au sol à A10 en (20 ; 6), soit 20,9 m. Dix adversaires forment un bloc :
- quatre derrière : B2 à B5, vers x = 23 à 25 ;
- quatre au milieu : B6, B8, B9, et B7 qui cadre à 2 m du passeur ;
- deux devant : B10 et B11.

Tous ont des attributs à 50, sont immobiles pendant leur réaction de 3 pas, puis cherchent leur point avec la variante 2.1e retouchée. Le programme affiche le tableau suivant, que le CEO recopie ici depuis la sortie :

| | Valeur | À confirmer par le CEO |
|---|---|---|
| Joueurs au ballon **avant** (R57 d'aujourd'hui) | j'attends 8 à 10 sur 10 | oui |
| Joueurs au ballon **après**, k = 1 | 1 (contrôlé) ; nom à reporter | oui |
| Joueurs au ballon **après**, k = 2 | 2 (contrôlé) ; noms à reporter | oui |
| Points situés après le contact prévu de A10 | j'en attends la plupart | oui |

Ce que je prévois sans l'avoir lancé : le ballon s'arrête vers 45 m, après plus de 8 s. Les défenseurs de derrière (B3, B4, puis B5 et B2) et ceux de devant (B10, B11) trouvent un point loin sur la trajectoire, et c'est la cause des « 9 au ballon ». Si la sortie dit autre chose, c'est elle qui fait foi : il faut me la renvoyer.

**Remarque pour `design-tactique`, hors de la règle.** Un point situé après le contact prévu du receveur n'est utile que si le receveur rate son contrôle. Avec k = 1, seul le premier candidat court, et ce cas devient rare. Si le lot montre encore trop de courses inutiles, on peut ajouter une condition de plus : n'envoyer un adversaire que si son point est avant celui du receveur. Je ne l'ajoute pas ici.

### Les compteurs à ajouter au lot (pour prouver l'hypothèse avant de coder la règle)

Les deux compteurs se lisent dans le journal : les trames portent le motif de chaque joueur, et les événements `passe` portent `pas` et `pas_fin`. Ils se calculent donc **sans changer le moteur**. Le choix de les calculer dans le moteur ou par un script revient à la Technique.

1. **Joueurs envoyés au ballon par passe au sol.** Pour chaque `passe` au sol, on compte le nombre d'adversaires de champ distincts qui ont eu le motif `interception` entre `pas` et `pas_fin`, ainsi que leur nombre maximal au même pas. On rend la moyenne, le maximum et la répartition 0 / 1 / 2 / 3-4 / 5 et plus. **Attendu après la règle, avec k = 1 : le maximum au même pas vaut au plus 1.** Le nombre distinct peut valoir 2 ou plus, à cause des remplacements et de la seconde vague.
2. **Tirs dans les 10 s après une coupe ratée.** Une « coupe ratée » est une `passe` au sol dont l'issue est `recue` et pendant laquelle au moins un adversaire a eu le motif `interception`. On compte les `tir` de l'équipe du passeur dont le pas est dans ]`pas_fin` ; `pas_fin` + 100]. Chaque tir n'est compté qu'une fois, rattaché à la dernière coupe ratée qui le précède. On rend le taux « tirs pour 100 coupes ratées », **ventilé selon le nombre d'adversaires envoyés** (1, 2, 3-4, 5 et plus), et le même taux pour les passes `recue` sans aucun adversaire envoyé.
   - **Ce qui prouve l'hypothèse du CTO :** le taux monte avec le nombre d'adversaires envoyés.
   - **Ce qui la contredit :** le taux est plat.

Il faut aussi rendre le nombre d'« attaque » `interception` par match, pour le comparer aux 6 300 de 2.1e, ainsi que les buts et les tirs par match. Ce dernier indicateur est déjà demandé à `qualite-simulation`.

### Ordre de travail proposé

1. Les deux compteurs, sur main après la fusion de 2.1e.
2. La règle, d'abord testée avec `chasse.k_interception` = 10 : l'empreinte doit rester identique.
3. Puis avec k = 1 : le lot et le match 42 sont comparés à main.

C'est l'ordre du CTO (point 5, étape 3).

---

## Sujet 2 : les 291 passes coupées dès la frappe

### Pourquoi un adversaire collé au passeur touche le ballon au pas de la frappe

L'ordre des opérations d'un pas (sous R1) explique tout :
- en 3, le ballon part **de la position du porteur dans l'état du pas** ;
- en 4, les joueurs se déplacent ;
- en 6, R58 cherche un contact le long du premier segment du ballon, avec les positions d'après l'opération 4.

Le segment commence au pied du passeur. Sa distance à tout joueur est donc au plus la distance de ce joueur au passeur. Avec un presseur à 0,77 m, sous `controle.rayon` (1 m), le contact est **certain**, quelle que soit la direction de la passe : vers lui, à côté de lui, ou à l'opposé, dans son dos.

Le passeur est écarté par `controle.delai_passeur`. Le presseur est donc « le premier rencontré » sur le segment. Il n'y a ni réaction, ni tirage. Il en va de même pour un partenaire non visé à moins d'1 m : ce sont les 61 cas « par un partenaire ».

**Pourquoi le presseur est là.** L'option « presser » de R76 a le porteur lui-même pour cible. Rien ne tient le presseur à distance, et il finit collé au porteur (0,77 m en médiane).

**Pourquoi le porteur passe quand même.** Dans R37, la fermeture d'une ligne vaut f = borner01(1 − dseg / 3) :
- un presseur à 0,77 m ferme **toutes** les lignes à 0,743, qu'il soit à côté, derrière ou de biais ;
- il ne les ferme à 1 que si la passe part droit sur lui.

Le porteur ne distingue donc pas la passe dans le dos du presseur, qui ne risque rien dans la réalité, de la passe dans sa jambe. La pression (R35) baisse aussi la conduite et la temporisation. La passe reste donc souvent la meilleure note.

### Est-ce réaliste ?

Non, pas dans cette proportion.
- **Le repère réel** : 3,12 % des passes sont touchées par un adversaire dans les 0,4 s qui suivent (R19, ligue allemande, toutes passes, une seule source, « à vérifier »).
- **Le moteur, match 42** : 230 passes sur 1 100 touchées par un adversaire en 0,2 s seulement, soit 20,9 %, environ 7 fois le repère. À cela s'ajoutent 61 passes (5,5 %) touchées par un coéquipier, ce qui n'arrive presque jamais.
- **Ce qui est réaliste**, c'est la passe jouée dans la jambe du presseur : elle est contrée. La passe jouée loin de lui ne l'est pas, parce qu'il n'a pas le temps de réagir : à 15 m/s, le ballon fait 1,5 m en un dixième de seconde.

### Les trois corrections demandées

| Option | Ce qu'elle fait | Avis |
|---|---|---|
| (a) Exception de R58 au départ du ballon | Pendant sa réaction, un joueur surpris ne touche que le ballon qui passe dans ses jambes | **Recommandée** : sans tirage, et elle sépare le devant du derrière |
| (b) Le porteur évite la passe dans la jambe | R37 ne compte plus, dans f, l'adversaire placé au niveau du ballon ou derrière lui | **Recommandée en complément de (a)**, à décider par `design-tactique` |
| (c) Chance de contre selon la distance | Un tirage (flux `physique`) avec une chance qui baisse avec la distance | Écartée pour l'instant : un tirage de plus, qui change l'ordre des tirages ; sans un angle, elle ne sépare pas le devant du derrière. Gardée en réserve si (a) donne trop peu de passes contrées |

### La règle proposée (a), à ajouter sous R58

**Contact d'un joueur surpris.** Après une frappe (passe au sol ou lobée, centre, dégagement, renvoi), un joueur est **surpris** tant que R57 ne le laisse pas encore changer de cible pour cette frappe. Le test est le même que dans R57, sur la même réaction : `anticipation.reaction_max` × (1 − n(anticipation)), soit 3 pas à 50 d'anticipation, le pas de la frappe comptant pour le premier. Celle du gardien provisoire vaut 0,3 s.

Pour un joueur surpris, le rayon de contact de R58 est `controle.rayon_surpris` au lieu de `controle.rayon`. Le reste de R58 ne change pas : segment du ballon pendant le pas, position de fin de pas, premier rencontré, délais.

Ne sont **jamais** surpris :
- le partenaire visé, qui attend le ballon ;
- le passeur, déjà écarté par `controle.delai_passeur` ;
- le gardien provisoire qui prend le ballon (R70) ;
- un joueur après sa réaction.

Le tir n'est pas concerné (R55, voir la fin).

| Réglage | Valeur de départ | Unité | Domaine | Rôle |
|---|---|---|---|---|
| `controle.rayon_surpris` | **0,4** | m | de 0 à `controle.rayon` ; refusé hors de cette plage | Distance au ballon en deçà de laquelle un joueur encore surpris par la frappe le touche quand même (ballon « dans les jambes »). **À `controle.rayon`, on retrouve exactement la règle d'aujourd'hui** |

**Le choix de 0,4 m.** C'est un raisonnement, pas une source : environ l'écart des pieds d'un joueur debout, ce qu'il couvre sans faire de geste. La valeur se règle ensuite sur le repère R19 (environ 3 % de passes touchées par un adversaire en 0,4 s), avec le compteur ci-dessous.

**Ce que cela donne** (section 2 du calcul, valeurs contrôlées à la main par la géométrie) :
- presseur à 0,77 m, **derrière** ou **à côté** du passeur : plus de contact. Aujourd'hui : contact au pas 1 ;
- presseur à 0,77 m **devant**, dans l'axe de la passe : contact au pas 1, comme aujourd'hui ;
- part des directions où le presseur touche en 0,4 s, sur les passes de 10 m comme de 20 m :

| Distance au passeur | Aujourd'hui | Proposition |
|---|---|---|
| 0,3 m | 360 sur 360 | 360 sur 360 |
| 0,5 m | 360 sur 360 | 107 sur 360 (29,7 %) |
| 0,77 m | 360 sur 360 | 63 sur 360 (17,5 %) |
| 1,0 m | 360 sur 360 | 47 sur 360 (13,1 %) |

- **Estimation sur le match 42** : si les presseurs étaient répartis au hasard autour du passeur, les 230 coupes deviendraient environ 40, soit 3,7 % des passes au sol, au lieu de 20,9 % (à confirmer par le CEO : ligne « Section 2 » des valeurs à reporter). Ils ne sont pas répartis au hasard : le presseur arrive souvent de face, entre le porteur et son but. D'où l'utilité de (b).
- **Ce que devient une passe contrée** (R59) : pour un presseur de face à 0,77 m, la chance du contrôle vaut environ 0,56 (ballon à 15 m/s, pression 0,81, `controle.perte_interception`). La passe est donc interceptée un peu plus d'une fois sur deux et contrée sinon (valeur exacte à reporter).
- **L'anticipation compte enfin** : à 100, la réaction est nulle, le joueur n'est jamais surpris, et il touche tout ballon à 1 m comme aujourd'hui. À 0, il reste surpris 6 pas.

### Le complément proposé (b), sous R37, pour `design-tactique`

Dans la fermeture f de R37, un adversaire dont la projection sur la ligne [ballon, D] est nulle ou négative ne compte plus : il est au niveau du ballon ou derrière lui. La pression (R35) le compte toujours.

| Presseur à 0,77 m, θ | 0° (dans l'axe) | 45° | 90° (à côté) | 135° | 180° (derrière) |
|---|---|---|---|---|---|
| f aujourd'hui | 1 | 0,819 | 0,743 | 0,743 | 0,743 |
| f avec (b) | 1 | 0,819 | 0 | 0 | 0 |

Avec (b), le porteur pressé préfère jouer à l'opposé du presseur. C'est ce que fait un joueur réel. La Décision et la Physique disent alors la même chose, comme le veut déjà la précision sous R62 pour le hors-jeu.

Sans (b), (a) suffit à faire baisser les coupes, mais le porteur reste trop prudent : il voit fermée une passe qui ne risque plus rien.

### Le compteur à ajouter au lot

**Passes touchées au départ.** Pour chaque passe (au sol et lobée, comptées à part), le premier contact a-t-il lieu dans les 4 premiers pas, soit `pas_fin` − `pas` ≤ 3 ? On ventile par équipe du joueur qui touche, et on rend la distance passeur-toucheur au pas de la frappe ainsi que l'angle θ (0 = dans l'axe de la passe). **Attendu** : de 20,9 % aujourd'hui à quelques % par un adversaire (repère 3,12 %), et presque 0 par un coéquipier non visé.

### Tests à écrire (développeur)

1. **k = 10** : l'empreinte des quatre matchs de référence et des 56 situations est identique à celle d'avant la règle.
2. **k = 1, passe type de la section 1** : seul le joueur que rend le programme a le motif `interception`.
3. **Égalités** : même pas, le joueur qui court déjà reste ; même pas et aucun ne court, la plus petite distance l'emporte ; même distance, le plus petit numéro.
4. **Remplacement** : un candidat strictement plus tôt remplace celui qui court. Celui-ci reprend la cible de sa Décision au même pas, et son choix de course est vidé.
5. **`controle.rayon_surpris` = 1,0** : même empreinte qu'avant (tout comme le test 1).
6. **Presseur à 0,77 m, passe de 20 m** : derrière (θ = 180°), aucun contact ; à côté (θ = 90°), aucun contact ; devant (θ = 0°), contact au pas 1. Avec 100 d'anticipation, contact au pas 1 dans les trois cas.
7. **Partenaire visé jamais surpris** : S23 ne change pas (contact au pas 4, A10 en u = 59,95).
8. **Variante (b)**, si elle est retenue : f vaut 0 pour θ = 90° et 180°, et 0,743 aujourd'hui.

Empreintes : tout match change, avec k = 1 comme avec 0,4 m. Les situations où plusieurs adversaires courent vers une passe, ou où un joueur est à moins d'1 m d'un passeur, changent aussi. La tâche de code les liste.

---

## À VALIDER PAR RAPHAËL (ce qu'il verra)

1. **Combien de défenseurs vont sur une passe ?** Recommandé : **un**, le premier qui peut l'atteindre. Les autres gardent leur place et leur marquage.
   - *Ce qu'il verra dans `./simu rejouer`* : sur une passe, un seul joueur adverse se détache vers le ballon, et le bloc garde sa forme. Aujourd'hui, presque tout le bloc court.
   - *Autre choix* : deux.
2. **Un joueur collé au passeur coupe-t-il toutes ses passes ?** Recommandé : non. Il ne coupe que la passe jouée dans ses jambes, sauf s'il a une très bonne anticipation. En complément, le porteur pressé joue à l'opposé de son presseur.
   - *Ce qu'il verra* : le presseur collé au porteur ne gagne plus le ballon à chaque passe ; les passes partent dans son dos ou à côté de lui.
   - *Autre choix* : une chance de contre tirée au hasard selon la distance.

## Hors de ma spécialité, signalé sans y toucher

- **R55, le tir contré** (pour le CTO et `tech-moteur-physique`) : le premier segment d'un tir part aussi du pied du tireur. Un défenseur à moins de `tir.rayon_contre` du tireur, même dans son dos, contre peut-être chaque tir. C'est à vérifier dans le journal, comme les 291 passes.
- **R76, l'option « presser »** (pour `design-tactique`) : sa cible est le porteur lui-même, sans distance de tenue. C'est ce qui colle le presseur à 0,77 m. Une cible « à `defense.distance_presse` du porteur » est une autre piste. Je ne la propose pas ici.

## Valeurs calculées par le programme (lancé par le CEO le 2026-12-12 : « RÉSULTAT : aucun écart » ; sortie dans calculs/joueurs_au_ballon-sortie.txt)

  Section 1 : passe 20,88 m à 15,68 m/s ; arrêt au pas 101 ; contact de A10 au pas 17
  Section 1 : avant, 10 au ballon (B2, B3, B4, B5, B6, B7, B8, B9, B10, B11) ; k = 1 : B4 ; k = 2 : B4, B5 ; points après A10 : B2, B3, B4, B5, B6, B7, B8, B9, B10, B11
    B2 : point au pas 48, à 27,25 m, attaque
    B3 : point au pas 25, à 10,78 m, attaque
    B4 : point au pas 18, à 5,02 m, attend
    B5 : point au pas 19, à 6,83 m, attaque
    B6 : point au pas 68, à 40,88 m, attaque
    B7 : point au pas 72, à 43,67 m, attaque
    B8 : point au pas 55, à 32,10 m, attaque
    B9 : point au pas 48, à 27,37 m, attaque
    B10 : point au pas 87, à 54,24 m, attaque
    B11 : point au pas 84, à 51,87 m, attaque
  Section 2 : à 0,77 m, 63 directions sur 360 touchent avec la proposition ; ~40 coupées sur 1 100 (3,7 %)
  Section 2 : R59, presseur de face à 0,77 m : ballon 14,87 m/s, chance 0,562


**Remarque du CEO :** dans ce cas type, les 10 adversaires ont leur point d'accès APRÈS le contact du receveur A10 (pas 17) : le ballon n'y arrivera jamais. R57 devrait peut-être écarter tout point situé au-delà du point d'accès du receveur visé. À trancher par le CTO.
