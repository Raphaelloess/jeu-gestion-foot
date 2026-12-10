# Tests décidables du moteur de match, étapes 1 et 2 : la liste et les seuils proposés

Mission Conception du 2026-12-10, tâche 2 sur 3. Auteur : l'Équilibreur (`design-equilibrage`).
Reprise unique, le même jour, après la reprise de la spécification par `design-tactique` : la liste est ajustée à la spécification, pas refaite. Chaque changement est listé à la fin, section « Ce qui a changé à la reprise ».
Statut : **proposition**. Aucun seuil de ce fichier n'est une décision. `specs/equilibrage/seuils.md` n'existe pas : il sera créé quand Raphaël aura validé cette liste, et cette liste y renverra alors au lieu de recopier les fourchettes (une seule source pour les seuils, comme le demande le plan technique).

**À lire avant tout.**

- **Les sources n'ont pas été relues à l'œil.** Les deux fiches de recherche ont été établies par un outil de consultation, et la Qualité n'a pu ouvrir aucun lien. Chaque chiffre de ce fichier reste à relire à la source avant de devenir un seuil.
- **Aucune simulation n'a été lancée : le moteur n'existe pas.** Ce fichier ne contient aucun résultat mesuré. Les rares calculs à la main sont signalés comme tels.
- **Les commandes `./simu` citées n'existent pas encore.** Elles sont prévues par le plan technique.
- **Les fourchettes sont recopiées telles quelles** de `recherche/statistiques/01-reperes-moteur-etapes-1-2.md` (« fiche statistiques »), lignes marquées « Établi ». Aucune n'est élargie ni déplacée pour tenir compte de ce qui manque au moteur : l'écart attendu est écrit à côté. Les sens viennent de `recherche/tactique/01-effets-tactiques-etapes-1-2.md` (« fiche tactique »).
- **Les noms d'événements et de champs** sont ceux de `specs/moteur-de-match/01-etapes-1-2.md` (« la spécification »), tels quels. Après « Croisement », « Sources » ou le mot « source », R… et S… (R19, S7) désignent les sources des deux fiches de recherche. Une règle de la spécification est toujours écrite « règle R61 », et une situation de test « situation S05 ».
- **Les buts sont exclus**, et avec eux la conversion des tirs et les arrêts.

## Le compte

**Sous cinq, selon la lecture.** Comptée en repères chiffrés établis, hors fragiles, la liste donne : 5 tests sur 4 indicateurs distincts si les fautes et la durée de jeu effectif sont validées (cinq juste en tests, dont un à comparaison affaiblie ; sous cinq en indicateurs) ; 4 tests sur 3 indicateurs sans les fautes ; 2 tests si la durée de jeu effectif n'est pas validée. Elle ne dépasse cinq qu'en ajoutant les deux indicateurs fragiles (7 tests, 6 indicateurs) ou les tests de sens (9 tests appuyés par une source, sur 5 effets ; 8 si `SOU-C4a` n'entre pas, voir ci-dessous). Je ne dis pas quelle lecture vaut pour le garde-fou du board (« moins de cinq tests : retour au board ») : c'est à Raphaël.

**Avant la reprise : 22 tests décidables, et un 23e hors compte. Après la reprise : 23.** `SOU-C4a` (passes entre les lignes) entre dans le compte, sous deux conditions nommées plus bas. Aucun test n'est sorti du compte : aucune réponse de la spécification ne rend un test incalculable. Aucun test n'a changé de classe, aucune fourchette n'a bougé.

Le compte, si toutes les propositions de la spécification sont validées (Q1 à Q7, points 8 à 23) et si la Technique accepte les demandes 12 et 13 de la spécification :

| Classe | Tests décidables | Indicateurs ou effets distincts | Lesquels |
|---|---|---|---|
| Établis (repère chiffré, fourchette « Établi ») | 5 | 4 | `ETA1` à `ETA4` : passes par match, passes réussies, tirs par match, tirs pour 100 passes (3 indicateurs : les tirs en donnent deux). `ETA5` : fautes, étape 2, comparaison affaiblie |
| Fragiles (repère chiffré, réserve de la fiche) | 2 | 2 | `FRA1` part de tirs cadrés, `FRA2` dispersion de la possession |
| Sens appuyé par une source | 9 | 5 | `SOU-C1`, `SOU-C4a`, `SOU-C4b`, `SOU-C5a`, `SOU-C5b`, `SOU-C6a`, `SOU-C6b`, `SOU-C6c`, `SOU-C9`. `SOU-C4a` mesure l'effet C4, déjà compté par `SOU-C4b` : le nombre d'effets ne change pas |
| Sens sans source | 3 | 3 | `NSO-C2`, `NSO-C8`, `NSO-C10` |
| Exécution du réglage (effets de forme F1 à F3) | 4 | 3 | `EXE-F1`, `EXE-F2a`, `EXE-F2b`, `EXE-F3` |
| **Total** | **23** | **17** | |
| Dont : sous condition d'une demande à la Technique, non confirmée | 5 | — | `SOU-C4a` : les membres des deux lignes dans l'en-tête du journal (demande 12), et la définition de la ligne du milieu (point 20, règle R90). Les quatre `EXE` : le numéro du gardien dans l'en-tête (demande 13). Sans la demande 12 : 22 tests. Sans la demande 13 : 19. Sans les deux : 18 |

Les quatre tests `EXE` étaient déjà dans le compte avant la reprise, avec une condition que le plan technique ne permet pas (lire le fichier d'équipe) : la relecture technique les avait notés « non en l'état ». La spécification demande maintenant le gardien dans l'en-tête du journal ; leur condition porte ce nom.

Quatre limites à lire avec ce tableau.

1. **Tests ou indicateurs.** Un indicateur de la fiche peut donner plusieurs tests (les tirs : par match et pour 100 passes ; l'effet C6 : trois mesures). Ces tests ne sont pas indépendants. Compter en indicateurs ou en effets est la lecture la plus stricte ; les deux colonnes sont données pour que rien ne soit arrondi.
2. **Sous condition.** `ETA1` et `ETA3` (totaux par match) ne sont comparables que si la durée de jeu effectif est fixe et validée (Q6). `ETA5` dépend en plus de Q1. Sans condition aucune, il reste deux tests à repère établi : `ETA2` et `ETA4`. Parmi les tests de sens et d'exécution, `SOU-C4a` et les quatre `EXE` attendent la Technique (tableau ci-dessus).
3. **L'étape 2 n'ajoute presque rien.** À la fin de l'étape 1, 20 des 23 tests sont déjà mesurables. L'étape 2 n'en ajoute que trois : `ETA5` (comparaison affaiblie) et deux tests de sens sans source (`NSO-C8`, `NSO-C10`). Aucun indicateur propre aux duels n'est établi (fiche statistiques, section 2, « Limite à dire au board »). Le verdict de fin d'étape 2 sera donc rendu, pour l'essentiel, sur les tests de l'étape 1 rejoués avec les duels.
4. **À l'étape 1 seule, personne ne peut prendre le ballon dans les pieds d'un joueur** (règle R61 de la spécification). Les repères chiffrés du réel décrivent un football où cela arrive. Voir la convention M9.

### Ce que devient le compte selon les réponses de Raphaël

Une réponse changée à la fois, à partir du tableau ci-dessus. Colonnes : nombre de tests décidables par classe.

| Si Raphaël répond | Établis | Fragiles | Sens sourcé | Sens sans source | Exécution | Total | Ce qui change |
|---|---|---|---|---|---|---|---|
| Tout comme proposé | 5 | 2 | 9 | 3 | 4 | 23 | — |
| Q7 : les fragiles ne comptent pas | 5 | 0 | 9 | 3 | 4 | 21 | `FRA1`, `FRA2` sortent. Repères chiffrés : 5 tests, 4 indicateurs |
| Q1 : pas de fautes à l'étape 2 | 4 | 2 | 9 | 3 | 4 | 22 | `ETA5` tombe. Avec Q7 « non » en plus : 4 tests chiffrés, 3 indicateurs |
| Q6 : deux périodes de 45 minutes d'horloge | 2 | 2 | 9 | 3 | 4 | 20 | `ETA1`, `ETA3`, `ETA5` (totaux par match) cessent d'être comparables. Restent `ETA2`, `ETA4` |
| Q3 : possession comptée en passes | 5 | 1 | 9 | 3 | 4 | 22 | `FRA2` cesse d'être comparable à sa fourchette |
| Q2 : définition large du duel | 5 | 2 | 9 | 1 | 4 | 21 | `NSO-C8` et `NSO-C10` sont à réécrire ; non comptés tant qu'ils ne le sont pas |
| Q4 : pas de ballon mort | 1 | 2 | 9 | 3 | 4 | 19 | `ETA1` à `ETA4` perdent leur appui (spécification, Q4). Toute formule qui lit `remise` ou `remise_en_jeu` est à réécrire |
| Q5 : consignes collectives non branchées | 5 | 2 | 8 | 3 | 3 | 21 | `SOU-C9` devient douteux et `EXE-F3` tombe. `SOU-C1`, `SOU-C4a`, `SOU-C4b`, `NSO-C2`, `EXE-F1`, `EXE-F2a` restent, mais en redessinant les photos : ils prouvent alors que les photos sont suivies, pas qu'une consigne marche. `SOU-C6a` à `c`, `NSO-C8`, `NSO-C10` passent par les curseurs de rôle |
| Point 8, lignes « détection de la phase » et « hors-jeu » ; points 13, 14 (action des consignes du bloc, zone de relance) | 5 | 2 | 9 | 3 | 4 | 23 | Aucun test ne tombe si la proposition est validée. Refusés, ils ont le même effet que Q5 sur les tests du bloc et de la relance |
| Point 8, ligne ajoutée à la reprise : l'interception d'une passe dès l'étape 1 (règle R57). Autre option : à l'étape 2 | 5 | 2 | 9 | 3 | 4 | 23 | Le total ne change pas : l'interception arriverait à l'étape 2. Mais à la fin de l'étape 1, selon la spécification, la réussite des passes ne voudrait plus rien dire : `ETA2` et `SOU-C6b` ne seraient lisibles qu'à l'étape 2. Ma lecture, sans calcul : `SOU-C1` aussi, qui n'aurait plus que des récupérations de hasard. À la fin de l'étape 1 : 17 tests au lieu de 20 |
| Points 9 à 12, 15 à 19 | 5 | 2 | 9 | 3 | 4 | 23 | Aucun test n'en dépend directement. `SOU-C4a` lit la ligne défensive (point 15) : quelle que soit la façon de la désigner, il lui suffit que ses membres soient dans l'en-tête du journal |
| Point 20 : la ligne du milieu n'est pas définie | 5 | 2 | 8 | 3 | 4 | 22 | `SOU-C4a` sort du compte, comme avant la reprise |
| Point 21 : pas de freinage des joueurs | 5 | 2 | 9 | 3 | 4 | 23 | Aucun test ne tombe. Selon la spécification (estimation de son auteur, non calculée), les joueurs oscilleraient autour de leur position : les quatre `EXE` et `SOU-C4a`, qui lisent des positions, se calculeraient sur des joueurs qui bougent sans raison |
| Point 22 : le gardien provisoire ne lit pas `relance.type` | 5 | 2 | 9 | 3 | 4 | 23 | Aucun test ne tombe. Ses relances seraient les mêmes dans les deux scénarios : l'écart mesuré par `SOU-C6a`, `SOU-C6b`, `SOU-C6c` et `NSO-C8` serait dilué |
| Point 23 : l'autre convention de repère | 5 | 2 | 9 | 3 | 4 | 23 | Aucun test n'en dépend : les formules lisent u, la valeur absolue de y ou un écart entre deux y |

Trois autres lectures, qui ne dépendent pas d'une réponse de Raphaël :

- **À la fin de l'étape 1 :** 20 tests (établis 4, fragiles 2, sens sourcé 9, sens sans source 1, exécution 4).
- **Si le repli par zones est déclenché :** 14 tests se calculent à l'identique sur des événements communs aux deux moteurs (`ETA1` à `ETA5`, `FRA1`, `FRA2`, `SOU-C5a`, `SOU-C5b`, `SOU-C6b`, `SOU-C6c`, `NSO-C2`, `NSO-C8`, `NSO-C10`) ; 2 se calculent à la zone près, donc plus grossièrement (`SOU-C1`, `SOU-C4b`) ; 7 sont perdus (`SOU-C4a`, `SOU-C6a`, `SOU-C9` et les quatre `EXE`). Le test entré à la reprise est donc de ceux qu'un repli ferait perdre.
- **Selon les réponses de la Technique** aux demandes de la spécification, non confirmées : sans la demande 12, `SOU-C4a` sort (22 tests) ; sans la demande 13, les quatre `EXE` sortent (19 tests) ; sans les deux, 18. Les tests par équipe ne dépendent plus de la demande 1 : `equipe` est maintenant écrit parmi les champs propres de chaque événement (voir « Ce qui manque dans la spécification »).

## Conventions de méthode, à valider par Raphaël

Ce ne sont pas des repères du football. Ce sont des choix de méthode : aucun ne vient d'une source. Pour chacun : l'option proposée, sa raison en mots simples, et l'autre option.

**M1. Le nombre de matchs : 1 000 par scénario, graines 1 à 1000.**
Raison : c'est la taille du lot que montre le plan technique (`./simu lot --matchs 1000`), et elle se découpe en dix paquets de cent (M3). Les graines sont fixes : le même lot donne toujours le même verdict. Autre option : plus de matchs (verdict plus stable, lot plus long), ou moins.

**M2. La règle des tests à repère chiffré.**
La grandeur est calculée sur les 1 000 matchs du lot. VERT si elle est entre le minimum et le maximum, bornes comprises ; ROUGE sinon. La comparaison se fait sur la valeur non arrondie ; l'affichage arrondit à une décimale. Raison : une seule lecture possible, sans marge ajoutée par moi.

**M3. La règle des tests de sens : dix paquets sur dix.**
Les deux scénarios sont joués sur les mêmes graines. Les 1 000 graines sont découpées en dix paquets de cent (1 à 100, 101 à 200, et ainsi de suite). La grandeur est calculée dans chaque scénario, paquet par paquet, sur l'ensemble des 100 matchs du paquet. VERT si l'écart va dans le sens attendu **dans les dix paquets** ; ROUGE sinon. Une égalité compte comme « pas dans le sens attendu ». Si la grandeur ne peut pas être calculée dans un paquet (aucun tir, par exemple), le test est « NON MESURÉ », jamais vert.
Raison : si le réglage n'avait aucun effet, chaque paquet tomberait d'un côté ou de l'autre comme une pièce de monnaie ; tomber dix fois du bon côté n'arrive qu'une fois sur 1 024 (calcul : un demi, dix fois de suite). Raphaël peut relire les dix lignes lui-même. Autre option : neuf paquets sur dix suffisent (plus tolérant : un faux vert environ une fois sur cent, calcul : 11 sur 1 024).

**M4. Un test de sens ne juge pas la taille de l'effet.**
Aucune source ne donne la taille d'un effet isolé (fiche tactique, « Ce qu'on n'a pas pu établir »). Je ne propose donc aucune taille minimale : ce serait un chiffre inventé. L'écart mesuré est affiché à côté du verdict, sans seuil. Conséquence à connaître : un VERT dit « l'effet existe et va dans le bon sens », pas « il se voit à l'œil ». Le test à l'œil discuté au board n'est pas un test de cette liste.

**M5. Les scénarios de comparaison.**
Seule l'équipe A change un réglage ; l'équipe B garde la tactique `base-442`. On compare les deux crans extrêmes (1 contre 5), pas le cran neutre. Raison : la mesure se lit sur une équipe sans que l'autre bouge, et l'écart est le plus grand que le réglage permet. Les scénarios sont listés plus bas.

**M6. « Bloc étroit » et « bloc large ».**
La largeur du bloc n'est pas une consigne : elle vient des photos. Il faut donc deux tactiques d'essai. Proposition : dans chaque photo `sans_ballon` de la tactique `base-442`, soit v̄ la moyenne des v des dix joueurs de champ ; chaque v devient v̄ + (v − v̄) × 0,7 pour `base-442-etroit`, et v̄ + (v − v̄) × 1,3 pour `base-442-large`, puis v est ramené entre −33 et +33. Raison : c'est la même proportion (0,3) que la valeur de départ `bloc.part_compacite` donne à la compacité, pour comparer la largeur comme on compare la longueur. Ce 0,3 n'est pas un fait du football.

**M7. « Passe longue » : 32 mètres ou plus.**
C'est la borne proposée par la fiche statistiques (section 5, « Passes longues »), déjà marquée « À VALIDER PAR RAPHAËL » parce que deux autres fournisseurs la placent à 30 mètres. Elle ne sert ici qu'à définir une mesure de sens (`SOU-C6a`), jamais de seuil.

**M8. Trois définitions de mesure, sans paramètre.**
- « Passe sans gain de terrain » (`SOU-C4b`) : passe dont le lieu d'arrivée n'est pas plus proche de la ligne de but adverse que le lieu de départ. Une passe latérale qui avance d'un mètre compte donc comme une passe vers l'avant.
- « Séquence » (`SOU-C6c`) : intervalle de ballon en jeu pendant lequel la même équipe reste en possession sans interruption. Définition resserrée à la reprise. Une séquence de l'équipe E commence à l'un de ces deux événements, et à eux seuls : un `remise_en_jeu` dont `equipe` est E ; un `possession` dont `equipe` est E et dont `issue` n'est pas `remise`. Elle finit au premier événement `possession` ou `ballon_mort` qui suit. Un `possession` d'`issue` `remise` n'ouvre jamais de séquence : il est écrit pendant le ballon mort (règle R66), et c'est le `remise_en_jeu` qui le suit qui ouvre la séquence (règle R67) ; au coup d'envoi d'une période, les deux sont écrits au même pas, et seul le `remise_en_jeu` compte. Le nombre de séquences de E se compte donc sans rien suivre : événements `remise_en_jeu` dont `equipe` est E, plus événements `possession` dont `equipe` est E et dont `issue` est `interception`, `tacle`, `ballon_libre` ou `gardien`. Une séquence sans aucune passe compte pour une séquence.
- « Écart typique de possession » (`FRA2`) : on prend, match par match, l'écart entre la possession de l'équipe A et 50 ; on élève ces écarts au carré, on en fait la moyenne, on prend la racine carrée.

**M9. À quelle étape un test à repère chiffré compte-t-il pour le compteur de cycles ?**
À l'étape 1 seule, un ballon tenu ne peut pas être pris à son porteur (règle R61) : les duels n'arrivent qu'à l'étape 2. Proposition : les tests `ETA1` à `ETA4`, `FRA1` et `FRA2` sont calculés et affichés dès l'étape 1, mais ne comptent dans « N verts sur M » et dans le compteur de cycles qu'à partir de l'étape 2 ; à l'étape 1 comptent les tests de sens et d'exécution. Raison : régler des valeurs pour compenser l'absence de duels, puis tout régler de nouveau à l'étape 2, userait des cycles pour rien. Autre option : tous les tests comptent dès l'étape 1, comme le suggère la colonne « Mesurable aux étapes 1 et 2 » de la fiche statistiques. Cette question touche la règle des trois cycles décidée par Raphaël : je ne la tranche pas. Les fiches ci-dessous donnent l'étape où le test devient mesurable.

**M10. Le test des tirs cadrés et le compteur de cycles.**
`FRA1` dépend presque directement de deux valeurs de réglage (voir sa fiche). Proposition, à régler avec la Qualité : quelle que soit la réponse à Q7, un cycle où `FRA1` est le seul test devenu vert ne compte pas comme un progrès. Raison : sinon, une seule valeur changée suffirait à « acheter » un cycle. Autre option : il compte comme les autres.

## Définitions communes aux formules

- **Repère d'une équipe.** Pour une position `[x, y]` du journal et une équipe E, u = 52,5 + `sens` de E × x. Le `sens` de E est la valeur lue pour E (+1 ou −1) dans le champ `sens` du dernier événement `debut_de_periode` ; ce champ est un objet à deux valeurs, de la forme `{"A": 1, "B": -1}`. u est la distance à la ligne de but de E. La largeur se lit par la valeur absolue de y, ou par l'écart entre deux y : aucune formule ne lit le signe de y.
- **Équipe d'un événement.** Le champ `equipe`, écrit parmi les champs propres de chaque événement. C'est toujours l'équipe du `joueur` quand `joueur` est rempli (spécification, « Formes communes ») : le passeur pour `passe`, le tireur pour `tir` et `remise_en_jeu`, le centreur pour `centre`, le vainqueur pour `duel`. Pour `possession`, c'est l'équipe qui gagne le ballon ; pour `phase`, l'équipe en possession.
- **Ballon en jeu.** Les pas compris entre un événement `remise_en_jeu` et le `ballon_mort` suivant.
- **Équipe en possession à un pas donné.** Celle du dernier événement `possession` (champ `equipe`), comme dans le tableau « Ce que le journal permet de calculer » de la spécification.
- **Passe tentée.** Événement `passe` dont `remise` n'est pas `touche`. Les événements `centre` et `degagement` ne sont pas des passes.
- **Passe jugée.** Passe tentée dont `issue` n'est pas `sans_suite`.
- **Passe réussie.** Passe jugée dont `issue` est `recue`. La formule reste telle quelle après la reprise : elle lit `passe.issue`, et pas l'événement `controle`.
  - Ce qu'elle compte (règle R60) : une passe est `recue` dès que le premier joueur à toucher le ballon est un partenaire, même s'il rate son contrôle ; elle l'est aussi quand le passeur retouche lui-même son ballon (`touche_par` porte alors son propre numéro).
  - Pourquoi je ne lis pas `controle` : cet événement est « agents seulement ». Le lire ferait dépendre `ETA2` et `SOU-C6b` du moteur à agents, alors que le plan technique demande que les tests du verdict s'appuient autant que possible sur des événements communs.
  - En cas de repli : mon choix ne change rien. `ETA2` et `SOU-C6b` restent parmi les 14 tests calculés à l'identique. Avec l'autre choix, ils seraient passés parmi les tests perdus ou auraient changé de définition entre les deux moteurs.
  - L'écart avec le réel est écrit dans les fiches `ETA2` et `SOU-C6b`.
- **Longueur d'une passe.** Distance entre `position` et `arrivee`.
- **Tir.** Tout événement `tir`, quelle que soit son `issue`. Depuis la reprise, il y en a quatre : `cadre`, `non_cadre`, `contre` et `sans_suite` (règle R56 : la période s'est terminée pendant le vol du ballon ; deux par match au plus, un par période). Un tir `sans_suite` a bien été frappé : il compte comme un tir, de même qu'une passe `sans_suite` compte comme une passe tentée.
- **Tir jugé.** Tir dont `issue` n'est pas `sans_suite`.
- **Joueur de champ.** Tout joueur sauf le gardien de son équipe, comme dans la spécification (« Notations »). Le numéro du gardien se lit dans l'en-tête du journal, champ `gardien` de chaque équipe (demande 13 de la spécification à la Technique, non confirmée). Les mesures ne lisent que le journal : elles ne lisent pas le fichier d'équipe.
- **Couloirs extérieurs.** Les couloirs 1 et 5 de la règle R20 : valeur absolue de y supérieure à 20,4.

## Les scénarios

Le scénario `base` est celui de la spécification (« Le scénario de base ») : `equipe-a` contre `equipe-b`, tous les attributs à 50, tactique `base-442` des deux côtés. Les quatorze scénarios de comparaison ci-dessous ne changent **qu'une ligne de la tactique de l'équipe A** ; tout le reste est celui de `base`. Ces fichiers n'existent pas : ils seront écrits dans `jeu/donnees/scenarios/` avec le code.

| Paire | Premier scénario | Second scénario | Le seul réglage qui change, pour l'équipe A | Tests |
|---|---|---|---|---|
| Hauteur du bloc | `bloc-hauteur-1` | `bloc-hauteur-5` | Consigne `bloc.hauteur` : cran 1, cran 5 | `SOU-C1`, `NSO-C2`, `EXE-F1` |
| Compacité | `compacite-1` | `compacite-5` | Consigne `bloc.compacite` : cran 1, cran 5 | `SOU-C4a`, `SOU-C4b`, `EXE-F2a` |
| Largeur du bloc | `bloc-large` | `bloc-etroit` | Tactique `base-442-large`, `base-442-etroit` (M6) | `SOU-C5a`, `SOU-C5b`, `EXE-F2b` |
| Relance | `relance-courte` | `relance-longue` | Consigne `relance.type` : `courte`, `longue` | `SOU-C6a`, `SOU-C6b`, `SOU-C6c`, `NSO-C8` |
| Tirs de loin | `tirs-de-loin-1` | `tirs-de-loin-5` | Consigne `dernier_tiers.tirs_de_loin` : cran 1, cran 5 | `SOU-C9` |
| Largeur en progression | `largeur-1` | `largeur-5` | Consigne `progression.largeur` : cran 1, cran 5 | `EXE-F3` |
| Agressivité | `agressivite-1` | `agressivite-5` | Consigne `bloc.agressivite_tacles` : cran 1, cran 5 | `NSO-C10` |

Un lot complet joue donc quinze scénarios, soit 15 000 matchs. Sa durée n'est pas connue : aucun moteur n'existe.

## Les tests

Chaque fiche a les mêmes champs. « Ce que Raphaël lance » est le même partout : `./simu lot --matchs 1000` (commande prévue, pas encore construite), puis la ligne du tableau qui porte l'identifiant du test, avec « Mesuré », « Attendu » et le mot VERT ou ROUGE. Pour voir un test de sens de ses yeux : `./simu rejouer --graine 7 --scenario <premier scénario>`, puis la même commande avec le second scénario.

### A. Repères chiffrés établis

#### `ETA1`. Passes par match

- **Identifiant, étape :** `ETA1`, étape 1.
- **Ce qu'on mesure :** le nombre de passes tentées des deux équipes, divisé par le nombre de matchs. Formule : nombre d'événements `passe` dont `remise` n'est pas `touche`, sur tout le lot, divisé par 1 000.
- **Scénario :** `base`.
- **Nombre de matchs :** 1 000 (M1).
- **Repère :** minimum 850, maximum 950, en passes par match, touches non comptées.
- **D'où il vient :** fiche statistiques, section 1, indicateur 1, « Fourchettes, premières divisions », ligne « Établi » ; repris en section 5, ligne « Volume de passes, total ». Croisement : R2 et R19 ; R24 et R21 en appui.
- **Solidité :** établi. **Décidable sous condition :** la fourchette vaut pour 55 à 58 minutes de jeu effectif. Le test n'est comparable que si Raphaël valide une durée de jeu effectif fixe (Q6) et si `match.jeu_effectif_par_periode` reste dans cette fourchette (valeur de départ : 56 minutes par match). Cette valeur ne se règle pas pour faire passer un test.
- **Vert ou rouge :** règle M2.
- **Écart connu avec le réel :** vers le haut si la possession n'est jamais disputée, faute de pressing (raisonnement de la fiche de recherche, sans source). Les relances du gardien provisoire comptent toutes comme des passes, alors que le premier fournisseur écarte les relances à la main (source R1). Les centres ne sont pas comptés, comme chez ce fournisseur ; le second ne dit pas s'il les compte.
- **Moteurs :** événements communs aux deux moteurs.
- **Dépend de :** Q6 (condition), Q4 (le champ `remise` sert à écarter les touches).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `ETA1`.

#### `ETA2`. Taux de passes réussies

- **Identifiant, étape :** `ETA2`, étape 1.
- **Ce qu'on mesure :** 100 × passes réussies / passes jugées, les deux équipes ensemble, sur tout le lot. Soit : événements `passe` (`remise` autre que `touche`) d'`issue` `recue`, divisés par les événements `passe` (`remise` autre que `touche`) d'`issue` autre que `sans_suite`.
- **Scénario :** `base`.
- **Nombre de matchs :** 1 000 (M1).
- **Repère :** minimum 77, maximum 86, en pourcentage.
- **D'où il vient :** fiche statistiques, section 1, indicateur 2, « Fourchettes, premières divisions », ligne « Établi » ; section 5, ligne « Taux de passes réussies, toutes passes ». Croisement : R2, R19, R21, R26.
- **Solidité :** établi, **borne basse contestée** : une étude (source R17) placerait des moyennes entre 72 et 77 %. Je garde 77, la borne de la fiche.
- **Vert ou rouge :** règle M2.
- **Écart connu avec le réel :** vers le haut, parce qu'il n'y a pas de pressing (raisonnement de la fiche de recherche, sans source). Aucun des taux réels n'est « hors remises en jeu », sauf celui d'une source non comptée : la mesure garde donc les six mètres et les coups francs. Second écart, écrit à la reprise : le moteur compte réussie une passe que le partenaire touche sans réussir son contrôle, et une passe que le passeur retouche lui-même (règle R60 ; voir « Passe réussie »). La définition lue chez le premier fournisseur (source R1) demande que la passe aille à un partenaire sans qu'un adversaire la touche ; elle ne dit rien d'un contrôle manqué. Une étude (source R19) tient pour réussie une passe qui a un receveur. Aucune définition lue ne compte un ballon repris par son propre passeur. L'écart va donc vers le haut au plus, et sa taille n'est pas connue. Il se lira dans le journal, sans seuil : les passes `recue` dont `touche_par` désigne le passeur (commun aux deux moteurs) ; les passes `recue` dont le `controle` écrit au pas `pas_fin` a pour `issue` `rate` (agents seulement). La fourchette ne bouge pas.
- **Moteurs :** événements communs.
- **Dépend de :** Q4 (champ `remise`).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `ETA2`.

#### `ETA3`. Tirs par match

- **Identifiant, étape :** `ETA3`, étape 1.
- **Ce qu'on mesure :** le nombre d'événements `tir` des deux équipes, toutes issues confondues, divisé par 1 000. « Toutes issues » : `cadre`, `non_cadre`, `contre` et, depuis la reprise, `sans_suite` (règle R56). Un tir frappé juste avant la fin d'une période est un tir ; il y en a deux par match au plus.
- **Scénario :** `base`.
- **Nombre de matchs :** 1 000 (M1).
- **Repère :** minimum 23, maximum 28, en tirs par match, coups de pied arrêtés compris.
- **D'où il vient :** fiche statistiques, section 1, indicateur 3, « Fourchettes, premières divisions », première ligne « Établi ». Croisement : R5, R7, R19, R21, R23, R16.
- **Solidité :** établi. **Décidable sous condition :** comme `ETA1`, un total par match suppose une durée de jeu effectif fixe et validée (Q6).
- **Vert ou rouge :** règle M2.
- **Écart connu avec le réel :** vers le bas. Le moteur n'a ni corner, ni penalty, ni coup franc travaillé : les tirs qui en naissent manquent. Leur part est d'au moins 4,5 à 6,5 % d'après deux lectures d'un même fournisseur ; la part réelle est plus grande et n'est pas établie (fiche statistiques, sections 5 et 6). Le repère est donc trop haut pour ce moteur, d'une quantité inconnue. Je ne le déplace pas.
- **Moteurs :** événements communs.
- **Dépend de :** Q6 (condition), Q4 (pas de corner).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `ETA3`.

#### `ETA4`. Tirs pour 100 passes

- **Identifiant, étape :** `ETA4`, étape 1.
- **Ce qu'on mesure :** 100 × nombre d'événements `tir` / nombre de passes tentées, les deux équipes ensemble, sur tout le lot. Les tirs et les passes d'`issue` `sans_suite` comptent des deux côtés du rapport, comme dans `ETA1` et `ETA3`.
- **Scénario :** `base`.
- **Nombre de matchs :** 1 000 (M1).
- **Repère :** minimum 2,5, maximum 3,4, en tirs pour 100 passes.
- **D'où il vient :** fiche statistiques, section 1, indicateur 3, « Fourchettes », ligne « Établi par calcul à l'intérieur de trois fournisseurs » ; section 5, ligne « Volume de tirs ». Calculs de la fiche sur R19, R7 et R2, R16, R21.
- **Solidité :** établi, par calcul de la fiche. C'est un taux : il ne dépend pas de la durée de jeu effectif.
- **Vert ou rouge :** règle M2.
- **Écart connu avec le réel :** vers le bas, pour la même raison que `ETA3` (pas de tirs sur coup de pied arrêté). **Ce test n'est pas indépendant de `ETA1` et `ETA3`** : c'est leur rapport. Il vaut surtout si Q6 n'est pas validée.
- **Moteurs :** événements communs.
- **Dépend de :** Q4.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `ETA4`.

#### `ETA5`. Fautes par équipe et par match

- **Identifiant, étape :** `ETA5`, étape 2.
- **Ce qu'on mesure :** le nombre d'événements `faute` du lot, divisé par 2 000 (deux équipes, 1 000 matchs).
- **Scénario :** `base`.
- **Nombre de matchs :** 1 000 (M1).
- **Repère :** minimum 13,5, maximum 17, en fautes par équipe et par match.
- **D'où il vient :** fiche statistiques, section 1, indicateur 6, « Fourchette » ; section 5, ligne « Fautes, si elles existent à l'étape 2 ». Croisement : R16, R21, R22, R23.
- **Solidité :** établi dans le réel. **Décidable sous deux conditions :** les fautes existent dès l'étape 2 (Q1) et la durée de jeu effectif est fixe et validée (Q6).
- **Vert ou rouge :** règle M2.
- **Écart connu avec le réel :** vers le bas, de taille inconnue. Le moteur ne connaît que la faute née d'un tacle (règle R82, confirmée à la reprise : aucun tirage de faute sans geste `TACLER`, un dribble seul ne donne jamais de faute) : ni faute dans un duel aérien, ni main, ni obstruction. La part des fautes de tacle dans le réel n'a été lue dans aucune source. Ma lecture (raisonnement de l'Équilibreur, sans source) : un total au-dessus du maximum serait un vrai signal, puisque les seules fautes de tacle dépasseraient toutes les fautes du réel ; un total sous le minimum est attendu et n'apprend rien. Je ne transforme pas la fourchette en simple plafond : ce serait la déplacer. La comparaison est donc affaiblie, et ce test est à compter avec cette réserve.
- **Moteurs :** événements communs.
- **Dépend de :** Q1, Q6 (conditions).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `ETA5`.

### B. Repères chiffrés fragiles

#### `FRA1`. Part de tirs cadrés

- **Identifiant, étape :** `FRA1`, étape 1.
- **Ce qu'on mesure :** 100 × événements `tir` d'`issue` `cadre` / événements `tir` d'`issue` `cadre`, `non_cadre` ou `contre`, les deux équipes ensemble, sur tout le lot. Le diviseur est donc le nombre de tirs jugés : un tir d'`issue` `sans_suite` (règle R56) n'y entre pas, parce qu'on ne sait pas s'il aurait été contré. Un tir contré par un joueur de champ n'est pas cadré (règles R55 et R56), comme chez le fournisseur qui le précise (source R1).
- **Scénario :** `base`.
- **Nombre de matchs :** 1 000 (M1).
- **Repère :** minimum 35, maximum 41, en pourcentage des tirs.
- **D'où il vient :** fiche statistiques, section 1, indicateur 4, « Fourchette » et « Classement » ; section 5, ligne « Part de tirs cadrés ». Croisement : R21, R22, R23 ; R6 en appui partiel.
- **Solidité :** **fragile**, pour trois raisons.
  1. Celle de la fiche : la comparaison dépend de la part de tirs contrés, inconnue dans le réel, et deux des trois fournisseurs ne disent pas comment ils classent un tir contré.
  2. Celle que signale l'auteur de la spécification (Q7), et que je confirme : la mesure dépend presque directement de deux valeurs de réglage, `tir.erreur_angle` et `tir.erreur_hauteur`, et de la règle de visée (règle R42). Calcul à la main sur l'exemple 2 de la spécification (tireur à 16 mètres, attributs à 50, sans pression, cône vide, valeurs de départ ; ce n'est pas une mesure) : environ trois tirs sur quatre y seraient cadrés. Changer une seule de ces deux valeurs déplace ce chiffre. Un VERT prouve donc un réglage, pas la crédibilité du moteur.
  3. Le point visé dépend de la position du gardien provisoire (règle R42), qui sera remplacé à l'étape 7 : la mesure bougera à ce moment-là.
- **Vert ou rouge :** règle M2. Voir aussi M10.
- **Écart connu avec le réel :** incertain. Un tireur réel vise loin d'un vrai gardien ; un moteur sans vrai gardien cadrera sans doute davantage (raisonnement de la fiche de recherche, sans source).
- **Moteurs :** `tir.issue` est commun aux deux moteurs.
- **Dépend de :** Q7.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `FRA1`.

#### `FRA2`. Dispersion de la possession d'un match à l'autre

- **Identifiant, étape :** `FRA2`, étape 1.
- **Ce qu'on mesure :** pour chaque match, la possession de l'équipe A : 100 × pas de ballon en jeu où A est en possession / pas de ballon en jeu. Puis l'écart typique de possession sur les 1 000 matchs (M8).
- **Scénario :** `base`.
- **Nombre de matchs :** 1 000 (M1).
- **Repère :** minimum 7,5, maximum 8,5, en points de possession autour de 50 %.
- **D'où il vient :** fiche statistiques, section 1, indicateur 5, « Fourchettes », ligne « Établi, avec un second chiffre obtenu par calcul » ; section 5, ligne « Possession d'un match à l'autre ». R23 lu ; R22 par calcul de la fiche.
- **Solidité :** **fragile**. Le second fournisseur n'entre que par un calcul de la fiche.
- **Vert ou rouge :** règle M2.
- **Écart connu avec le réel :** entre deux équipes de force égale aux réglages identiques, la possession sera sans doute plus resserrée que dans le réel (raisonnement de la fiche de recherche, sans source). Dans le réel, la dispersion vient aussi des écarts de niveau et de style entre équipes, que le scénario `base` n'a pas. Un ROUGE par le bas est donc attendu et n'apprendrait rien.
- **Moteurs :** événements communs (`possession`, `remise_en_jeu`, `ballon_mort`).
- **Dépend de :** Q7, Q3 (possession en temps).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `FRA2`.

### C. Sens appuyé par une source

Pour tous les tests de sens : 1 000 matchs par scénario sur les mêmes graines (M1), règle des dix paquets (M3), aucune taille d'effet exigée (M4). Solidité commune : **sens seulement** ; l'ampleur n'est établie pour aucun effet (fiche tactique, « Ce qu'on n'a pas pu établir »).

#### `SOU-C1`. Bloc plus haut, ballons récupérés plus haut

- **Identifiant, étape :** `SOU-C1`, étape 1.
- **Ce qu'on mesure :** la hauteur moyenne des récupérations de A, en mètres. Formule : moyenne de u (repère de A) du champ `position`, sur les événements `possession` dont `equipe` est A et dont `issue` est `interception`, `tacle` ou `ballon_libre`. Les causes `remise` et `gardien` sont écartées : le lieu d'une remise est fixé par la règle R65, et ce qui dépend du gardien provisoire est hors des tests (règle R74).
- **Scénarios :** `bloc-hauteur-1` et `bloc-hauteur-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `bloc-hauteur-5` que dans `bloc-hauteur-1`.
- **D'où il vient :** fiche tactique, effet C1 ; « Ce que ça implique pour le jeu », point 3. Sources : S1 (constat sans chiffre), S23 ; S7 en illustration.
- **Solidité :** sens seulement, appuyé par une source.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** dans le réel, cette mesure mêle le placement et le pressing ; seule la part due au placement apparaîtra ici (fiche tactique, C1, « Limite »). À l'étape 1, il n'y a pas de tacle : seules les interceptions et les ballons libres comptent.
- **Moteurs :** événements communs ; le lieu est au mètre dans le moteur à agents, à la zone près dans le repli (quatre bandes de 26,25 mètres).
- **Dépend de :** Q5, point 13.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C1`.

#### `SOU-C4a`. Bloc compact, moins de passes adverses entre les lignes

Entré dans le compte à la reprise : la spécification définit maintenant la ligne du milieu (règle R90) et demande les membres des deux lignes dans l'en-tête du journal (demande 12).

- **Identifiant, étape :** `SOU-C4a`, étape 1.
- **Ce qu'on mesure :** le nombre par match de passes de B reçues entre la ligne défensive et la ligne du milieu de A. Formule : nombre de passes réussies de B, de `remise` `non`, dont u de `arrivee` (repère de A) est strictement plus grand que uD et strictement plus petit que uM, divisé par le nombre de matchs.
  - uD est la moyenne des u (repère de A) des joueurs de A nommés dans le champ `ligne_defensive` de l'en-tête du journal ; uM, la moyenne des u de ceux du champ `ligne_du_milieu`.
  - Les positions de ces joueurs sont lues dans la ligne `trame` dont le `pas` est le `pas_fin` de la passe : c'est le moment où le ballon est reçu.
  - Si uD n'est pas plus petit que uM à ce pas, la passe n'est pas comptée. Toute la largeur du terrain compte.
- **Scénarios :** `compacite-1` et `compacite-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus petite dans `compacite-5` que dans `compacite-1`.
- **D'où il vient :** fiche tactique, effet C4, première mesure (« nombre de passes adverses reçues entre la ligne défensive et la ligne du milieu »). Sources : S1, S4 ; mécanisme S16, S17.
- **Solidité :** sens seulement, appuyé par une source. **Ampleur contestée** (S21, S18, résumés seuls). **Décidable sous deux conditions**, toutes deux hors de ma main : Raphaël valide la définition de la ligne du milieu (point 20 de la spécification, règle R90) ; la Technique accepte d'écrire `ligne_defensive` et `ligne_du_milieu` dans l'en-tête du journal (demande 12, non confirmée). Si l'une des deux manque, le test ressort du compte, comme avant la reprise.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** trois réserves.
  1. Une part de l'écart est acquise par construction. La consigne rapproche les lignes (règle R24) : la bande où une passe est comptée est plus courte. Dans l'exemple 3 de la spécification, l'espace entre la ligne et les milieux passe de 15,60 à 8,40 mètres entre le cran 1 et le cran 5. Même si l'adversaire jouait exactement de la même façon, il y aurait donc moins de passes comptées. Un VERT prouve ici moins qu'il n'en a l'air : ce test est proche d'un test d'exécution. C'est `SOU-C4b` qui dit si le jeu adverse change.
  2. « Entre les lignes », lu par la moyenne des u de chaque ligne, est une définition de mesure de l'Équilibreur, sans paramètre : ce n'est celle d'aucun fournisseur. Elle ne sert qu'à comparer deux scénarios. Autre lecture possible : entre le défenseur le plus haut et le milieu le plus bas. À valider avec les conventions.
  3. Les deux lignes sont fixées au coup d'envoi (règles R22 et R90). Un membre qui quitte sa ligne en cours de jeu reste compté dans sa moyenne. À l'étape 1, la ligne défensive n'est pas encore alignée (règle R77, étape 2).
- **Moteurs :** **agents seulement** : les positions des joueurs sont lues dans la `trame`. Perdu en cas de repli.
- **Dépend de :** point 20 et demande 12 (conditions) ; Q5, point 13 ; point 15 (qui forme la ligne défensive) ; Q4 (champ `remise`).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C4a`. À l'œil : situation S06 de la spécification.

#### `SOU-C4b`. Bloc compact, jeu adverse repoussé

- **Identifiant, étape :** `SOU-C4b`, étape 1.
- **Ce qu'on mesure :** la part des passes de B qui ne gagnent pas de terrain, en pourcentage. Formule : 100 × passes jugées de B, de `remise` `non`, dont u de `arrivee` est inférieur ou égal à u de `position` (repère de B), divisées par les passes jugées de B de `remise` `non`.
- **Scénarios :** `compacite-1` et `compacite-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `compacite-5` que dans `compacite-1`.
- **D'où il vient :** fiche tactique, effet C4, deuxième mesure (« part des passes adverses jouées latéralement ou en retrait »). Sources : S1, S4.
- **Solidité :** sens seulement, appuyé par une source. **Ampleur contestée** (S21, S18, résumés seuls).
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** la mesure de la fiche compte aussi les passes latérales qui avancent un peu ; la mienne, sans paramètre, ne les compte pas (M8). Ce test ne remplace pas `SOU-C4a` : il mesure l'autre moitié de l'effet.
- **Moteurs :** événements communs ; à la zone près dans le repli.
- **Dépend de :** Q5, point 13, Q4 (champ `remise`).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C4b`.

#### `SOU-C5a`. Bloc étroit, jeu adverse reçu dans les couloirs

- **Identifiant, étape :** `SOU-C5a`, étape 1.
- **Ce qu'on mesure :** la part des passes réussies de B reçues dans un couloir extérieur, en pourcentage. Formule : 100 × passes réussies de B, de `remise` `non`, dont la valeur absolue de y de `arrivee` dépasse 20,4, divisées par les passes réussies de B de `remise` `non`.
- **Scénarios :** `bloc-large` et `bloc-etroit` (M6).
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `bloc-etroit` que dans `bloc-large`.
- **D'où il vient :** fiche tactique, effet C5. Sources : S5, S2, S3 (tendances de tournoi et avis d'experts, pas une mesure isolée).
- **Solidité :** sens seulement, appuyé par une source.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** aucun chiffre réel n'isole cet effet.
- **Moteurs :** événements communs, et sans perte : les couloirs extérieurs sont des zones du repli.
- **Dépend de :** M6 ; Q4 (champ `remise`). Ne dépend pas de Q5.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C5a`.

#### `SOU-C5b`. Bloc étroit, plus de centres adverses

- **Identifiant, étape :** `SOU-C5b`, étape 1.
- **Ce qu'on mesure :** le nombre d'événements `centre` de B par match.
- **Scénarios :** `bloc-large` et `bloc-etroit`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `bloc-etroit` que dans `bloc-large`.
- **D'où il vient :** fiche tactique, effet C5, seconde mesure. Sources : S5, S2, S3.
- **Solidité :** sens seulement, appuyé par une source.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** on compte les centres tentés ; ce qu'ils deviennent dépend des appels (étape 3) et du gardien (étape 7) (fiche tactique, C5, « Limite »). Même effet que `SOU-C5a`, autre mesure : les deux tests ne sont pas indépendants.
- **Moteurs :** événements communs.
- **Dépend de :** M6.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C5b`.

#### `SOU-C6a`. Jeu long, plus de passes longues

- **Identifiant, étape :** `SOU-C6a`, étape 1.
- **Ce qu'on mesure :** la part de passes longues de A, en pourcentage. Formule : 100 × passes jugées de A dont la longueur est d'au moins 32 mètres (M7), divisées par les passes jugées de A.
- **Scénarios :** `relance-courte` et `relance-longue`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `relance-longue` que dans `relance-courte`.
- **D'où il vient :** fiche tactique, effet C6. Définition de la passe longue : S8, S9 ; fiche statistiques, section 5, « Passes longues ».
- **Solidité :** sens seulement, appuyé par une source. La borne de 32 mètres est « à valider » dans la fiche statistiques.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** la consigne `relance.type` n'agit qu'en phase de relance (règle R39) : son effet est dilué dans l'ensemble des passes. La longueur d'une passe interceptée s'arrête au lieu de l'interception.
- **Le gardien provisoire, depuis la reprise (règles R71 et R73, point 22) :** ses passes, six mètres compris, sont des passes de A et entrent dans la mesure, comme avant. Ce qui change : la consigne `relance.type` s'applique maintenant à elles. Elles ne sont donc plus les mêmes dans les deux scénarios, et elles renforcent l'écart au lieu de le diluer. Si Raphaël refuse le point 22, elles redeviennent identiques et diluent l'écart. Cette part de l'écart vient d'un gardien qui sera remplacé à l'étape 7 (règle R74) : la mesure bougera à ce moment-là.
- **Un risque propre à ce test, lu dans la situation S14 de la spécification :** avec `relance.type` `longue`, le six mètres du gardien part vers un arrière latéral placé à 31,4 mètres (distance refaite à la main : exacte ; les notes du choix sont de l'auteur de la spécification, non refaites). C'est juste sous la borne de 32 mètres (M7) : la seule passe « longue » calculée à ce jour ne compterait pas comme longue. Je ne déplace pas la borne pour faire passer le test ; la question de la borne (32 ou 30 mètres) est déjà posée à Raphaël.
- **Moteurs :** **agents seulement** en pratique : une longueur à la zone près ne permet pas de placer une borne à 32 mètres.
- **Dépend de :** Q5, points 8 et 14 (phase de relance), point 22 (gardien provisoire), M7.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C6a`.

#### `SOU-C6b`. Jeu long, moins de passes réussies

- **Identifiant, étape :** `SOU-C6b`, étape 1.
- **Ce qu'on mesure :** le taux de passes réussies de A, en pourcentage : 100 × passes réussies de A / passes jugées de A.
- **Scénarios :** `relance-courte` et `relance-longue`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus petite dans `relance-longue` que dans `relance-courte`.
- **D'où il vient :** fiche tactique, effet C6. Sources : S12 et S10, pour le sens et sans chiffre.
- **Solidité :** sens seulement, appuyé par une source.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** une source nuance : plus de longs ballons sans baisse visible de la précision d'ensemble, sur cinquante matchs (S9). Même dilution que `SOU-C6a`. Second écart, écrit à la reprise, le même que pour `ETA2` : une passe touchée par un partenaire qui rate son contrôle, ou retouchée par son passeur, compte comme réussie (règle R60 ; voir « Passe réussie »). Si le jeu long fait surtout manquer des contrôles (un ballon lobé est plus dur à contrôler : règle R59) plutôt qu'il ne fait intercepter des passes, cette façon de compter cache une partie de la baisse que le test cherche (raisonnement de l'Équilibreur, non calculé). Elle jouerait alors contre le sens attendu, pas pour lui : un VERT reste un VERT, un ROUGE pourrait venir d'elle.
- **Le gardien provisoire, depuis la reprise (règles R71 et R73, point 22) :** ses relances suivent `relance.type` et entrent dans la mesure ; même lecture que dans `SOU-C6a`.
- **Moteurs :** événements communs. La formule ne lit pas `controle`, qui est « agents seulement » : elle se calcule à l'identique en cas de repli.
- **Dépend de :** Q5, points 8 et 14, point 22 (gardien provisoire), Q4.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C6b`.

#### `SOU-C6c`. Jeu long, séquences plus courtes

- **Identifiant, étape :** `SOU-C6c`, étape 1.
- **Ce qu'on mesure :** le nombre de passes par séquence de A. Formule : passes tentées de A, divisées par le nombre de séquences de A (M8).
- **Scénarios :** `relance-courte` et `relance-longue`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus petite dans `relance-longue` que dans `relance-courte`.
- **D'où il vient :** fiche tactique, effet C6. Sources : S7 (illustration), S6 et S25 (définitions).
- **Solidité :** sens seulement, appuyé par une source. Même effet que `SOU-C6a` et `SOU-C6b` : les trois tests ne sont pas indépendants.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** ma définition de la séquence (M8) n'est pas celle d'un fournisseur ; elle ne sert qu'à comparer deux scénarios entre eux. Elle a été resserrée à la reprise : une remise qui change la possession n'ouvre plus qu'une séquence, au lieu de deux.
- **Le gardien provisoire, depuis la reprise (règles R71 et R73, point 22) :** une séquence qui part du gardien (six mètres, ou ballon capté) commence par une passe qui suit `relance.type` ; même lecture que dans `SOU-C6a`.
- **Moteurs :** événements communs.
- **Dépend de :** Q5, points 8 et 14, point 22 (gardien provisoire), Q4.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C6c`.

#### `SOU-C9`. Tirs de loin : des tirs pris de plus loin

- **Identifiant, étape :** `SOU-C9`, étape 1.
- **Ce qu'on mesure :** la distance moyenne des tirs de A, en mètres. Formule : moyenne, sur les événements `tir` de A, de la distance entre `position` et le centre du but adverse (u = 105 dans le repère de A, y = 0). Les quatre issues comptent, `sans_suite` comprise (règle R56) : le lieu d'un tir est connu dès la frappe, quoi qu'il devienne.
- **Scénarios :** `tirs-de-loin-1` et `tirs-de-loin-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `tirs-de-loin-5` que dans `tirs-de-loin-1`.
- **D'où il vient :** fiche tactique, effet C9. Sources : S11, S14.
- **Solidité :** sens seulement, appuyé par une source.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** on mesure le lieu des tirs, pas ce qu'ils valent en buts : cela dépend du gardien (étape 7). Les sources réelles se contredisent sur la distance moyenne des tirs : aucun repère chiffré n'en est tiré.
- **Moteurs :** **agents seulement** (lieu du tir au mètre).
- **Dépend de :** Q5 (avec l'autre option, l'effet devient douteux selon la spécification).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C9`.

### D. Sens sans source

Mêmes règles que la section C. La fiche tactique les classe « sens seulement » : aucune source lue ne les mesure. Un ROUGE n'y contredirait donc aucune source ; il dirait seulement que le moteur ne fait pas ce que le bon sens attend.

#### `NSO-C2`. Bloc bas, terrain cédé

- **Identifiant, étape :** `NSO-C2`, étape 1.
- **Ce qu'on mesure :** la part des passes de B jouées dans le camp de A, en pourcentage. Formule : 100 × passes tentées de B, de `remise` `non`, dont u de `position` (repère de A) est inférieur à 52,5, divisées par les passes tentées de B de `remise` `non`.
- **Scénarios :** `bloc-hauteur-1` et `bloc-hauteur-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `bloc-hauteur-1` que dans `bloc-hauteur-5`.
- **D'où il vient :** fiche tactique, effet C2 ; « Ce que ça implique pour le jeu », point 4 : c'est la moitié « cède le terrain » de la seule vérité tactique du doc qui soit décidable à ces étapes.
- **Solidité :** sens seulement, **sans source**.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** aucun chiffre réel n'a été lu pour cette mesure. La possession n'est pas cette mesure.
- **Moteurs :** événements communs, et sans perte : le camp de A est fait des hauteurs 1 et 2.
- **Dépend de :** Q5, point 13, Q4.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `NSO-C2`.

#### `NSO-C8`. Jeu long, plus de duels aériens

- **Identifiant, étape :** `NSO-C8`, étape 2.
- **Ce qu'on mesure :** le nombre d'événements `duel` de `sorte` `aerien`, par match, les deux équipes ensemble. Le champ `sorte` remplace `type` depuis la reprise de la spécification.
- **Scénarios :** `relance-courte` et `relance-longue`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `relance-longue` que dans `relance-courte`.
- **D'où il vient :** fiche tactique, effet C8.
- **Solidité :** sens seulement, **sans source**.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** aucun total réel de duels n'est comparable (fiche statistiques, « Les duels »).
- **Le gardien provisoire, depuis la reprise (règles R71 et R73, point 22) :** ses relances suivent `relance.type`. Elles n'ajoutent un duel aérien que si elles sont lobées ; dans le seul cas calculé (situation S14), sa relance « longue » part au sol. Il ne dispute lui-même aucun duel (règle R72), et un duel entre joueurs de champ placés devant lui a lieu avant qu'il ne prenne le ballon (règle R70).
- **Risque de ROUGE au premier lot, annoncé par la spécification (règle R85, situations S14 et S35) :** aux valeurs de départ, des joueurs qui attendent au point de chute ne disputent un duel aérien que si la passe lobée dépasse 32 mètres environ (refait à la main : 32,1 mètres ; exact), et la consigne `longue` allonge les passes sans les lever. Le test risque donc de compter très peu de duels dans les deux scénarios. Or la règle M3 donne « pas dans le sens attendu » à un paquet où les deux comptes sont égaux, zéro compris. Le test reste calculable et reste dans le compte ; ce sont des valeurs de départ à régler pendant les cycles, ou une règle à renvoyer à son auteur.
- **Moteurs :** événements communs.
- **Dépend de :** Q2 (définition du duel), Q5, points 8 et 14, point 22 (gardien provisoire).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `NSO-C8`.

#### `NSO-C10`. Tacles plus agressifs, plus de tacles tentés

- **Identifiant, étape :** `NSO-C10`, étape 2.
- **Ce qu'on mesure :** le nombre par match d'événements `duel` de `sorte` `sol`, de `declencheur` `tacle` ou `tacle_et_dribble`, dont le `defenseur` est un joueur de A. L'équipe du `defenseur` n'est pas écrite : elle se déduit de `equipe`, qui est celle du vainqueur, et de l'`issue` (spécification, « Formes communes »). Le `defenseur` est de A dans deux cas, et dans ces deux cas seulement : `equipe` vaut A et `issue` vaut `ballon_gagne` (le défenseur a gagné) ; `equipe` vaut B et `issue` vaut `defenseur_elimine` ou `faute` (le porteur a gagné, ou obtenu le coup franc).
- **Scénarios :** `agressivite-1` et `agressivite-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `agressivite-5` que dans `agressivite-1`.
- **D'où il vient :** fiche tactique, effet C10.
- **Solidité :** sens seulement, **sans source**. Ce test est proche d'un test d'exécution : la consigne abaisse directement le seuil du tacle (règle R80).
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** aucun chiffre réel.
- **Moteurs :** événements communs.
- **Dépend de :** Q2, Q5. L'équipe du `defenseur` n'est plus à préciser : la spécification l'a écrite à la reprise.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `NSO-C10`.

### E. Exécution du réglage (effets de forme)

Mêmes règles que la section C. Ces tests prouvent que le moteur exécute le réglage, pas que le réglage change le match (fiche tactique, « Ce que ça implique pour le jeu », point 2). Ils se mesurent sur les positions des lignes `trame` : ils sont tous **agents seulement** et seraient perdus en cas de repli (plan technique, « Le verdict »). Les mesures se prennent sur les pas où le ballon est en jeu.

#### `EXE-F1`. Bloc plus haut, dernier défenseur plus haut

- **Identifiant, étape :** `EXE-F1`, étape 1.
- **Ce qu'on mesure :** la hauteur moyenne du dernier défenseur de A sans ballon, en mètres. Formule : moyenne, sur les lignes `trame` où B est en possession, du plus petit u (repère de A) parmi les joueurs de champ de A.
- **Scénarios :** `bloc-hauteur-1` et `bloc-hauteur-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `bloc-hauteur-5` que dans `bloc-hauteur-1`.
- **D'où il vient :** fiche tactique, effet F1. Sources de la mesure : S4, S1, S23.
- **Solidité :** exécution du réglage. Mesure sourcée, sens non sourcé : il tient à la définition du réglage.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** la fiche mesure la ligne défensive entière ; je mesure son joueur le plus bas. Dans la première version, c'était parce que le journal ne disait pas qui forme la ligne. Il le dira si la demande 12 est acceptée ; je garde pourtant la mesure telle quelle, pour que ce test ne dépende pas d'une demande de plus. Le point 21 (freinage, règle R8) le touche comme les trois autres `EXE` : sans freinage, les positions lues seraient celles de joueurs qui oscillent, selon l'auteur de la spécification.
- **Moteurs :** agents seulement.
- **Dépend de :** Q5, point 13 ; la désignation du gardien dans l'en-tête du journal (champ `gardien`, demande 13 de la spécification, non confirmée) : sans elle, « joueur de champ » ne se lit pas et le test n'est pas calculable. Il ne dépend pas de la demande 3 : la position de chaque joueur est déjà dans la `trame` du plan technique.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `EXE-F1`. À l'œil : situation S05 de la spécification.

#### `EXE-F2a`. Bloc plus compact, bloc plus court

- **Identifiant, étape :** `EXE-F2a`, étape 1.
- **Ce qu'on mesure :** la longueur moyenne du bloc de A sans ballon, en mètres. Formule : moyenne, sur les lignes `trame` où B est en possession, de (plus grand u − plus petit u) parmi les joueurs de champ de A.
- **Scénarios :** `compacite-1` et `compacite-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus petite dans `compacite-5` que dans `compacite-1`.
- **D'où il vient :** fiche tactique, effet F2 (longueur). Sources de la mesure : S1, S4.
- **Solidité :** exécution du réglage. Mesure sourcée, sens non sourcé.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** aucun repère chiffré n'en est tiré.
- **Moteurs :** agents seulement.
- **Dépend de :** Q5, point 13 ; la désignation du gardien dans l'en-tête du journal (champ `gardien`, demande 13 de la spécification, non confirmée) : sans elle, « joueur de champ » ne se lit pas et le test n'est pas calculable. Il ne dépend pas de la demande 3 : la position de chaque joueur est déjà dans la `trame` du plan technique.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `EXE-F2a`. À l'œil : situation S06.

#### `EXE-F2b`. Photos plus resserrées, bloc moins large

- **Identifiant, étape :** `EXE-F2b`, étape 1.
- **Ce qu'on mesure :** la largeur moyenne du bloc de A sans ballon, en mètres. Formule : moyenne, sur les lignes `trame` où B est en possession, de (plus grand y − plus petit y) parmi les joueurs de champ de A.
- **Scénarios :** `bloc-large` et `bloc-etroit`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus petite dans `bloc-etroit` que dans `bloc-large`.
- **D'où il vient :** fiche tactique, effet F2 (largeur). Sources de la mesure : S1, S4.
- **Solidité :** exécution du réglage. Mesure sourcée, sens non sourcé. Ce test prouve que les photos sont suivies.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** aucun repère chiffré n'en est tiré.
- **Moteurs :** agents seulement.
- **Dépend de :** M6 ; la désignation du gardien dans l'en-tête du journal (champ `gardien`, demande 13 de la spécification, non confirmée) : sans elle, le test n'est pas calculable. Il ne dépend ni de la demande 3 (la position de chaque joueur est déjà dans la `trame` du plan technique), ni de Q5.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `EXE-F2b`.

#### `EXE-F3`. Largeur demandée, équipe plus large avec le ballon

- **Identifiant, étape :** `EXE-F3`, étape 1.
- **Ce qu'on mesure :** la largeur moyenne de A en attaque placée, en mètres. Formule : moyenne, sur les lignes `trame` où A est en possession et où le dernier événement `phase` a pour `issue` `attaque_placee`, de (plus grand y − plus petit y) parmi les joueurs de champ de A. Précision de la reprise (règle R18) : un événement `phase` est maintenant écrit à chaque changement de possession, même quand le nom de la phase ne change pas, et son champ `equipe` nomme l'équipe en possession. La formule ne change pas ; elle n'a plus qu'une lecture : les lignes `trame` retenues sont celles où le dernier événement `phase` a pour `equipe` A et pour `issue` `attaque_placee`. Avant cette précision, une possession gagnée directement en attaque placée pouvait ne laisser aucune ligne `phase`.
- **Scénarios :** `largeur-1` et `largeur-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `largeur-5` que dans `largeur-1`.
- **D'où il vient :** fiche tactique, effet F3, seconde moitié de son sens : « plus grandes encore quand la largeur demandée augmente ». La fiche n'appuie cette moitié d'aucune source. Sources de la mesure : S18 (résumé seul ; surface et dispersion), S19 (pas du football à onze ; longueur et largeur), S20 (une seule équipe ; largeur de l'espace de jeu). Le sens que ces sources appuient est la première moitié de F3, « plus étalée avec le ballon que sans » : ce test ne la mesure pas, elle est écartée (section « Écartés, et pourquoi »).
- **Solidité :** exécution du réglage. Mesure sourcée, sur des sources minces ; sens non sourcé : il tient à la définition du réglage, comme pour `EXE-F1`, `EXE-F2a` et `EXE-F2b`. La fiche tactique classe F3 « sens sourcé » : ce classement vaut pour la moitié que ce test ne mesure pas.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** aucun repère chiffré n'en est tiré.
- **Moteurs :** agents seulement.
- **Dépend de :** Q5, point 8 (détection de la phase) ; la désignation du gardien dans l'en-tête du journal (champ `gardien`, demande 13 de la spécification, non confirmée) : sans elle, le test n'est pas calculable. Il ne dépend pas de la demande 3 : la position de chaque joueur est déjà dans la `trame` du plan technique.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `EXE-F3`. À l'œil : situation S07.

## Tableau récapitulatif

Les colonnes sont celles que le plan technique prévoit pour `specs/equilibrage/seuils.md`. Les noms de la colonne `grandeur` sont des propositions : le module Mesures n'existe pas. Pour un test de sens, la grandeur est calculée dans les deux scénarios et le verdict porte sur leur écart, second scénario moins premier.

| `test` | `grandeur` | `scenario` | `minimum` | `maximum` | `unite` | `etape` | `source` |
|---|---|---|---|---|---|---|---|
| `ETA1` | `passes_par_match` | `base` | 850 | 950 | passes par match | 1 | Fiche statistiques, indicateur 1, « Établi ». Sous condition Q6 |
| `ETA2` | `taux_passes_reussies` | `base` | 77 | 86 | % | 1 | Fiche statistiques, indicateur 2, « Établi », borne basse contestée |
| `ETA3` | `tirs_par_match` | `base` | 23 | 28 | tirs par match | 1 | Fiche statistiques, indicateur 3, « Établi ». Sous condition Q6 |
| `ETA4` | `tirs_pour_100_passes` | `base` | 2,5 | 3,4 | tirs pour 100 passes | 1 | Fiche statistiques, indicateur 3, « Établi par calcul » |
| `ETA5` | `fautes_par_equipe_par_match` | `base` | 13,5 | 17 | fautes par équipe et par match | 2 | Fiche statistiques, indicateur 6. Sous conditions Q1 et Q6 |
| `FRA1` | `part_tirs_cadres` | `base` | 35 | 41 | % | 1 | Fiche statistiques, indicateur 4. Fragile |
| `FRA2` | `ecart_typique_possession` | `base` | 7,5 | 8,5 | points de possession | 1 | Fiche statistiques, indicateur 5. Fragile |
| `SOU-C1` | `hauteur_recuperations_A` | `bloc-hauteur-1` puis `bloc-hauteur-5` | écart au-dessus de 0 | — | mètres | 1 | Fiche tactique, C1 |
| `SOU-C4a` | `passes_entre_les_lignes_B` | `compacite-1` puis `compacite-5` | — | écart au-dessous de 0 | passes par match | 1 | Fiche tactique, C4. Sous conditions : point 20, demande 12 |
| `SOU-C4b` | `part_passes_sans_gain_B` | `compacite-1` puis `compacite-5` | écart au-dessus de 0 | — | % | 1 | Fiche tactique, C4 |
| `SOU-C5a` | `part_passes_recues_couloirs_B` | `bloc-large` puis `bloc-etroit` | écart au-dessus de 0 | — | % | 1 | Fiche tactique, C5 |
| `SOU-C5b` | `centres_par_match_B` | `bloc-large` puis `bloc-etroit` | écart au-dessus de 0 | — | centres par match | 1 | Fiche tactique, C5 |
| `SOU-C6a` | `part_passes_longues_A` | `relance-courte` puis `relance-longue` | écart au-dessus de 0 | — | % | 1 | Fiche tactique, C6 |
| `SOU-C6b` | `taux_passes_reussies_A` | `relance-courte` puis `relance-longue` | — | écart au-dessous de 0 | % | 1 | Fiche tactique, C6 |
| `SOU-C6c` | `passes_par_sequence_A` | `relance-courte` puis `relance-longue` | — | écart au-dessous de 0 | passes par séquence | 1 | Fiche tactique, C6 |
| `SOU-C9` | `distance_tirs_A` | `tirs-de-loin-1` puis `tirs-de-loin-5` | écart au-dessus de 0 | — | mètres | 1 | Fiche tactique, C9 |
| `NSO-C2` | `part_passes_camp_adverse_B` | `bloc-hauteur-1` puis `bloc-hauteur-5` | — | écart au-dessous de 0 | % | 1 | Fiche tactique, C2. Sans source |
| `NSO-C8` | `duels_aeriens_par_match` | `relance-courte` puis `relance-longue` | écart au-dessus de 0 | — | duels par match | 2 | Fiche tactique, C8. Sans source |
| `NSO-C10` | `tacles_tentes_par_match_A` | `agressivite-1` puis `agressivite-5` | écart au-dessus de 0 | — | tacles par match | 2 | Fiche tactique, C10. Sans source |
| `EXE-F1` | `hauteur_dernier_defenseur_A` | `bloc-hauteur-1` puis `bloc-hauteur-5` | écart au-dessus de 0 | — | mètres | 1 | Fiche tactique, F1 |
| `EXE-F2a` | `longueur_bloc_A` | `compacite-1` puis `compacite-5` | — | écart au-dessous de 0 | mètres | 1 | Fiche tactique, F2 |
| `EXE-F2b` | `largeur_bloc_A` | `bloc-large` puis `bloc-etroit` | — | écart au-dessous de 0 | mètres | 1 | Fiche tactique, F2 |
| `EXE-F3` | `largeur_avec_ballon_A` | `largeur-1` puis `largeur-5` | écart au-dessus de 0 | — | mètres | 1 | Fiche tactique, F3 |

La colonne `etape` donne ici l'étape où le test devient mesurable. La convention M9 propose que les six tests chiffrés de l'étape 1 ne comptent qu'à partir de l'étape 2 : si Raphaël la valide, leur `etape` vaudra 2 dans `seuils.md`.

### Ce qu'un test qui compare deux scénarios demande de plus à l'outil

Le plan technique laisse ce point ouvert (« Les seuils : un seul fichier »). Voici ce dont ces tests ont besoin ; la forme exacte se règle avec la Technique.

1. **Deux scénarios par ligne.** La colonne `scenario` nomme le premier et le second, dans cet ordre.
2. **Un sens au lieu d'une fourchette.** Une colonne de plus, ou une écriture convenue de `minimum` et `maximum`, pour dire « l'écart doit être au-dessus de 0 » ou « au-dessous de 0 », zéro exclu.
3. **La règle des dix paquets (M3).** L'outil découpe les graines en dix paquets égaux, calcule la grandeur par paquet dans chaque scénario, et compte les paquets où l'écart va dans le sens attendu. Le nombre de paquets et le nombre exigé sont écrits dans le fichier des seuils, pas dans le code.
4. **Tous les scénarios dans un seul lot.** `./simu lot --matchs 1000` joue chaque scénario nommé dans le fichier des seuils, sur les mêmes graines, et le dit à l'écran. Aujourd'hui, la commande ne joue que le scénario par défaut.
5. **Ce que la ligne affiche.** La grandeur dans chaque scénario, l'écart, et « 10 paquets sur 10 » ou « 7 paquets sur 10 », puis VERT ou ROUGE. Le détail par paquet va dans le fichier du lot, pour que Raphaël puisse le relire.
6. **Des grandeurs par équipe.** Les mesures portent sur l'équipe A ou sur l'équipe B : le nom de la grandeur le dit.
7. **Trois façons de résumer un lot** pour les tests chiffrés : un total divisé par le nombre de matchs, un rapport de deux totaux, un écart typique entre matchs (`FRA2`).
8. **Les nombres à virgule** (2,5 ; 13,5) : à écrire comme l'outil les attend ; à fixer avec la Technique.
9. **L'en-tête du journal et la `trame`** (ajouté à la reprise). Les quatre `EXE` lisent le champ `gardien` de l'en-tête ; `SOU-C4a` lit `ligne_defensive` et `ligne_du_milieu`, puis rapproche chaque passe de la ligne `trame` de son `pas_fin`. Ces trois champs sont des demandes de la spécification à la Technique (12 et 13), non confirmées.

## Ce que les deux remarques de l'auteur de la spécification changent pour cette liste

**La part de tirs cadrés dépend de deux valeurs de réglage.** C'est exact, et cela affaiblit `FRA1` plus que la fiche de recherche ne le disait. Ce que j'en fais : le test reste dans la liste, classé fragile, avec trois réserves écrites dans sa fiche ; je propose qu'il ne puisse pas valoir un progrès à lui seul (M10) ; je ne change ni sa fourchette ni sa formule. Ce que cela ne change pas : tout test chiffré se règle par des valeurs, c'est le travail d'équilibrage. La différence est de degré. La réussite des passes sort de plusieurs mécanismes à la fois (placement, choix, erreur, interception) ; la part de tirs cadrés sort presque d'un seul. Les tests de sens, eux, ne se gagnent pas en tournant une valeur sans mécanisme derrière.

**Un porteur qui, dans son camp, préfère conduire que passer.** Je l'ai refait à la main sur un cas, avec les valeurs de départ et sans le bruit (porteur libre à 25 mètres de son but, aucun adversaire proche, tous les attributs à 50 ; ce n'est pas une mesure). Conduire vers l'avant est noté 0,009. Une passe de 15 mètres à un partenaire libre est notée −0,012 si elle est latérale, 0,005 si elle gagne 10 mètres de terrain, 0,017 si elle va droit devant : elle ne bat la conduite que si elle gagne au moins 12 de ses 15 mètres. La raison : une perte dans son camp pèse lourd dans la note, et la conduite libre est estimée plus sûre (0,95) que la passe (0,86). La remarque est donc exacte pour toutes les passes latérales, en retrait ou peu avancées. À l'étape 1, la conduite est en plus sans aucun risque réel (règle R61).

Ce que cela change pour la liste : rien dans les fourchettes, que je ne déplace pas. Ce que cela annonce : au premier lot, `ETA1` risque d'être rouge par le bas et `ETA4` rouge par le haut. Ce sont des valeurs de départ à régler, une à la fois, pendant les cycles (`conduite.*`, `passe.reussite_base`, `passe.perte_par_metre`, `decision.poids_risque`, `valeur.*`) ; si aucune valeur n'y suffit, la règle retourne à son auteur. C'est aussi ce qui motive la convention M9.

### Trois informations ajoutées par la reprise de la spécification

Elles viennent de sa section « Ce qui reste fragile, dit tel quel » et je les ai contrôlées dans les règles et les situations elles-mêmes. Ce sont des calculs à la main aux valeurs de départ, pas des mesures. Je dis pour chacune ce que j'ai refait.

**Pas de duel aérien sous 32 mètres de passe lobée** (règle R85, situation S35). Refait à la main : un ballon lobé avance à 15 mètres par seconde (`passe.lobee_vitesse`) ; il n'entre dans le rayon de 1,5 mètre de joueurs placés au point de chute (`duel_aerien.rayon`) qu'un dixième de seconde avant de toucher le sol ; à ce moment il est à 0,0327 × d − 0,05 mètre de haut pour une passe de d mètres ; il faut plus de 1,0 mètre (`ballon.hauteur_pied`) pour une tête, donc d au-dessus de 32,1 mètres. C'est exact. Limite de ce calcul : il vaut pour des joueurs qui attendent au point de chute, là où la règle R57 les envoie ; un joueur de chaque équipe placé avant ce point, sous la trajectoire, disputerait le ballon plus tôt et plus haut.

**« Long » ne veut pas dire « lobé »** (situation S14). Avec `relance.type` `longue`, le six mètres du gardien provisoire va vers un arrière latéral, au sol. J'ai refait la distance : 31,4 mètres, exact ; je n'ai pas refait les notes. La passe lobée n'est choisie que si la ligne au sol est fermée.

**Dans son camp, la passe en retrait ne bat jamais la temporisation** (situation S13). Je n'ai pas refait ce calcul ; il va dans le même sens que le mien sur la conduite, ci-dessus.

Ce que cela change pour la liste : aucune formule, aucune fourchette, aucune classe, aucun test hors du compte. Ce que cela annonce pour le premier lot, test par test :

| Test | Ce qui est annoncé | Pourquoi |
|---|---|---|
| `NSO-C8` | Risque de ROUGE | La consigne `longue` allonge les passes sans les lever, et une passe lobée de moins de 32 mètres ne donne pas de duel aérien : très peu de duels dans les deux scénarios, et la règle M3 ne pardonne pas une égalité, même à zéro |
| `SOU-C6a` | Incertain | Le test a son mécanisme (la première passe s'allonge), mais la seule passe « longue » calculée mesure 31,4 mètres, sous la borne de 32 mètres de M7 |
| `ETA1` | ROUGE par le bas, déjà annoncé | Ni la passe latérale, ni la passe en retrait ne battent la conduite ou la temporisation dans son camp |
| `SOU-C4b` | Incertain (raisonnement de l'Équilibreur, sans calcul) | Il compte les passes sans gain de terrain. Si ces passes sont très rares dans les deux scénarios, l'écart entre paquets tiendra à peu de passes |

Ce sont des valeurs de départ à régler une à la fois pendant les cycles (par exemple `decision.bonus_longueur`, `decision.distance_pivot`, `passe.lobee_distance_min`, `duel_aerien.rayon`) ; si aucune valeur n'y suffit, la règle retourne à son auteur. Je ne propose aucune valeur ici : rien n'a été simulé.

Deux autres lignes de la même section me sont adressées et ne touchent aucune formule : le bruit de décision ne renverse un choix que si deux notes sont à moins de 0,02 l'une de l'autre (situation S12) ; un adversaire à moins de 3 mètres du porteur ferme toutes ses lignes de passe, même derrière lui (situation S20). La seconde pèsera sur les passes dès que la défense de l'étape 2 viendra au contact du porteur : à suivre sur `ETA1` et `ETA2`.

## Ce qui manque dans la spécification

Je n'ajoute ni événement ni champ. Section mise à jour à la reprise : la spécification a répondu aux cinq manques de la première version. Deux sont réglés et retirés du tableau : le numéro 3 (l'issue `sans_suite` du `tir` est dans le tableau des événements, règle R56) et le numéro 4 (l'équipe d'un `duel` est celle du vainqueur, et celle du `defenseur` se déduit de l'`issue`). Les trois autres gardent leur numéro : la spécification y a répondu, mais la réponse attend encore quelqu'un.

| N° | Ce qui manquait | Ce que la spécification a fait | Ce qui attend encore, et qui | Tests touchés | Effet tant que cela attend |
|---|---|---|---|---|---|
| 1 | Une définition de la « ligne du milieu » | Définie par la règle R90, par la même méthode que la ligne défensive ; marquée à valider | Raphaël : point 20 de la spécification | `SOU-C4a` | Hors compte si le point 20 est refusé |
| 2 | Dans l'en-tête du journal, pour chaque équipe : les membres de la ligne défensive | Demandé : champs `ligne_defensive`, `meneur_ligne` et `ligne_du_milieu` | La Technique : demande 12, non confirmée | `SOU-C4a` ; `EXE-F1` s'en passe en mesurant le joueur le plus bas | `SOU-C4a` non calculable |
| 5 | Dans l'en-tête du journal : qui est le gardien | Demandé : champ `gardien`, le numéro du gardien de chaque équipe. « Joueur de champ » se lit là, et plus dans le fichier d'équipe | La Technique : demande 13, non confirmée | Les quatre `EXE` | Les quatre `EXE` non calculables : les mesures ne lisent que le journal |

Où en sont les deux demandes dont la première version disait que la liste dépendait :

- **Le champ `equipe` sur tout événement** (demandes 1 et 17). Il est maintenant écrit parmi les champs propres de chacun des dix-sept événements, que le plan technique laisse à la Conception : les tests par équipe ne dépendent plus de l'entrée de `equipe` dans l'enveloppe. Une réserve, qui n'est pas la mienne : la relecture technique donne cette lecture du plan comme « à faire confirmer par l'Architecte ».
- **Le contenu des lignes `trame`** (demande 3). Les tests n'en dépendent pas : la `trame` du plan technique porte déjà la position de chaque joueur, et c'est tout ce que lisent les quatre `EXE` et `SOU-C4a`. La demande 3 sert aux vérifications dans la visionneuse (état du ballon, motif).

Une demande nouvelle touche les noms, pas le compte : la demande 15, où `sorte` remplace `type`. Les formules de `NSO-C8` et `NSO-C10` emploient `sorte`.

Rien de nouveau ne manque pour calculer les 23 tests. Un point à signaler à l'auteur de la spécification et à la Technique, sans y toucher : le nom `gardien` désigne un numéro dans l'en-tête du journal et un « oui » ou « non » dans le fichier d'un joueur.

## Écartés, et pourquoi

### Indicateurs de la fiche statistiques

| Indicateur | Pourquoi il n'est pas retenu | Quand il pourra revenir |
|---|---|---|
| Buts, conversion des tirs, arrêts, buts attendus | Exclus par décision : ils dépendent d'un vrai gardien | Étape 7 |
| Écart-type des tirs d'un match à l'autre (4,7 à 5,4 par équipe) | Établi dans la fiche, mais écarté par moi : entre deux équipes égales aux réglages identiques, la dispersion ne contient pas ce qui la fait dans le réel (écarts de niveau et de résultat, fiche statistiques, section 3). Un rouge serait attendu, un vert ne prouverait rien. C'est la même réserve que pour `FRA2` (raisonnement de l'Équilibreur, sans source) | Dès qu'un lot jouera des équipes de forces inégales. Raphaël peut le réintégrer : les établis passeraient de 5 à 6 tests, toujours sur 4 indicateurs |
| Tirs par équipe et par match (11,5 à 14) | C'est `ETA3` divisé par deux | — |
| Part de tirs cadrés d'une équipe qui gagne ou domine (42 à 46 %) | Suppose un vainqueur ou une équipe plus forte | Étape 7, équipes inégales |
| Passes par minute de jeu effectif | À vérifier : un seul fournisseur, par calcul | Quand un second fournisseur aura été lu |
| Tirs par minute de jeu effectif | À vérifier : un seul fournisseur | Idem |
| Passes ou taux de passes réussies d'une équipe à l'autre ; taux de passes réussies d'un match à l'autre ; passes vers l'avant | À vérifier : une seule source, ou source non comptée | Idem, et avec des équipes inégales |
| Possession sur une saison ; équipe hégémonique | À vérifier ; exige des équipes inégales | Boucle de saison |
| Temps de jeu effectif | Établi, mais ce n'est pas une mesure du moteur : la règle R4 le fixe | Étape 6, quand les arrêts de jeu existeront |
| Passes longues (part, nombre, réussite), longueur moyenne des passes | À vérifier : un seul fournisseur à définition claire, une source contraire. La borne de 32 mètres ne sert qu'à définir `SOU-C6a` | Quand un second fournisseur aura été lu |
| Duels, total ; taux de duels gagnés | Définitions incompatibles : aucune fourchette possible | Quand une définition commune à deux fournisseurs aura été lue |
| Duels aériens (nombre, part gagnée) | À vérifier ; unité non confirmée | Idem. Comptés seulement dans `NSO-C8`, pour un sens |
| Tacles, interceptions, dégagements | À vérifier : un seul fournisseur, par joueur | Idem |
| Dribbles | À vérifier ; sources contraires sur la réussite | Idem |
| Lieu des tirs (part dans la surface, distance moyenne) | À vérifier ; sources contraires sur la distance. La distance ne sert qu'à `SOU-C9`, pour un sens | Idem |
| Centres | Définitions incompatibles. Comptés seulement dans `SOU-C5b`, pour un sens | Étapes 3 et 7 pour leur devenir |
| Séquences (passes, durée, vitesse) | À vérifier : un seul fournisseur. Les passes par séquence ne servent qu'à `SOU-C6c`, pour un sens | Idem |
| Passes contrées | À vérifier : une seule source | Idem |
| Tirs contrés, pertes de balle, récupérations | Inconnu : aucun chiffre lu | Idem |
| Écart entre équipes extrêmes pris comme borne haute d'un effet (fiche statistiques, section 4) | Raisonnement de la fiche, sans source ; toutes ses lignes sont « à vérifier ». Aucune taille d'effet n'en est tirée (M4) | Si une source isole un jour l'effet d'un réglage |
| Dimensions moyennes d'une équipe (source R16) | Phases avec et sans ballon non séparées ; à confirmer par la Recherche | Idem |

### Effets de la fiche tactique

| Effet | Pourquoi il n'est pas retenu | Quand il pourra revenir |
|---|---|---|
| C3. Bloc bas, tirs concédés de plus loin et plus encombrés | Sens sourcé en partie, sources partagées : un rouge ne dirait pas qui a tort. Mesurable pourtant dès ces étapes (`tir.position`, `tir.issue` `contre`), sur la paire `bloc-hauteur` déjà jouée | Dès que la Recherche départage ses sources, ou tout de suite si Raphaël le veut comme test de sens |
| C7. Jeu court, pertes près de son but | Effet partiel sans plan de pressing : à observer, pas à juger (fiche tactique, point 5) | Étape 4 |
| C4, troisième mesure : réussite des passes adverses vers l'intérieur du bloc | « L'intérieur du bloc » n'est défini nulle part | Avec le point 1 de « Ce qui manque » |
| C6 : durée des séquences, vitesse de progression | Même effet que `SOU-C6c`, et la vitesse demande une définition de plus | Étape 4, avec les transitions |
| C9 : part des tirs hors de la surface ; C2 : position moyenne du ballon ; C10 : défenseurs éliminés, fautes | Même effet qu'un test retenu : une mesure par effet suffit, sauf pour les cinq effets les plus solides | À la demande |
| F3, première moitié : équipe plus étalée avec le ballon que sans | Vrai par construction des photos de `base-442` : ce ne serait pas un test | Avec une vraie tactique dessinée par un joueur |
| Le coulissement du bloc | Sens seulement, aucun réglage ne le commande. Vérifié à l'œil par la situation S04 | — |
| Les quatorze effets que la fiche tactique écarte elle-même (ligne haute et profondeur, piège du hors-jeu, décrochages, présence dans la surface, valeur des centres, pressing, contre-pressing, contre-attaques, structure de sécurité, circuits et rotations, coups de pied arrêtés, gardien, fatigue et confiance) | Ils exigent ce que ces étapes n'ont pas | Étapes 3 à 7, selon son tableau « Les effets écartés » |

### Autres

| Quoi | Pourquoi | Quand |
|---|---|---|
| Les cibles du chapitre 7 hors tirs et passes (buts, avantage à domicile, part des buts sur coups de pied arrêtés, répartition par minute) | Étapes 6 et 7 | Étapes 6 et 7 |
| Le test à l'œil discuté au board (dix paires de matchs, huit sur dix) | C'est un jugement à l'œil : la fiche de mission demande des tests sans jugement à l'œil. Il reste le seul juge de « ça se voit » (M4) | À décider par Raphaël, hors de cette liste |

## Contrôles techniques, hors compte

Ce ne sont pas des tests de football. Ils ne comptent ni dans le compte de ce fichier, ni dans « N verts sur M ».

- **Rejeu à l'identique.** `./simu match --graine 42` lancé deux fois : même ligne « Empreinte ».
- **Anomalies techniques.** Sous le tableau de `./simu lot --matchs 1000` : 0 attendu. Sinon le tableau n'est pas à lire.
- **Durée de jeu effectif.** Dans tout match, le ballon en jeu dure exactement deux fois `match.jeu_effectif_par_periode` (critère 6 de la spécification). C'est vrai par construction : un contrôle du code.
- **Proposition, à confirmer avec la Qualité : un contrôle de symétrie.** Dans le scénario `base`, les deux équipes sont identiques. Si une grandeur (passes tentées, tirs, possession) est plus grande pour A que pour B dans les dix paquets, ou l'inverse, le moteur favorise une équipe : c'est un défaut du code, pas un réglage.

## À VALIDER PAR RAPHAËL

1. **Quelle lecture du compte vaut pour le garde-fou « moins de cinq tests ».** En tests ou en indicateurs distincts ; avec ou sans les fragiles ; avec ou sans les tests de sens. Les chiffres sont en tête.
2. **Les conventions M1 à M10.** En particulier : dix paquets sur dix (M3) ; aucune taille d'effet exigée (M4) ; les tests chiffrés ne comptent qu'à partir de l'étape 2 (M9) ; le test des tirs cadrés ne vaut pas un progrès à lui seul (M10).
3. **`ETA5`, les fautes.** Le garder comme test établi sous condition, alors que le moteur ne connaît que les fautes de tacle et que la comparaison est affaiblie, ou le compter à part.
4. **Les trois tests de sens sans source** (`NSO-C2`, `NSO-C8`, `NSO-C10`) : les garder dans le tableau, ou les sortir.
5. **L'écart-type des tirs** : je l'ai écarté ; il peut revenir.
6. **L'effet C3** : écarté parce que les sources sont partagées ; il peut entrer comme test de sens sans coûter un match de plus.
7. **La borne de la passe longue** : 32 mètres (M7), question déjà posée par la fiche statistiques. À savoir depuis la reprise : dans la situation S14 de la spécification, la relance « longue » calculée mesure 31,4 mètres ; elle compte comme longue avec une borne à 30 mètres, pas avec 32. Je ne recommande pas une borne pour faire passer `SOU-C6a` : la borne se choisit sur les sources.
8. **Les points de la spécification dont la liste dépend** : Q1 à Q7 ; points 8, 13 et 14 ; et, depuis la reprise, les points 20 (ligne du milieu : `SOU-C4a`), 21 (freinage : les quatre `EXE`, `SOU-C4a`) et 22 (gardien provisoire et `relance.type` : `SOU-C6a`, `SOU-C6b`, `SOU-C6c`, `NSO-C8`). Le tableau « Ce que devient le compte » dit ce que chaque réponse change.
9. **Ajouté à la reprise : ce que veut dire « entre les lignes » dans `SOU-C4a`.** Proposé : entre la hauteur moyenne des membres de la ligne défensive et la hauteur moyenne des membres de la ligne du milieu, au moment où la passe est reçue. Autre lecture : entre le défenseur le plus haut et le milieu le plus bas. C'est une définition de mesure, sans chiffre, à valider avec les conventions M1 à M10.
10. **Ajouté à la reprise : `SOU-C4a` compte-t-il comme les autres ?** Une part de son écart est acquise par construction, parce que la consigne raccourcit la bande où l'on compte (voir sa fiche). Je l'ai classé « sens appuyé par une source », comme la consigne de reprise le demande. Raphaël peut préférer le lire avec les tests d'exécution.

## Comment vérifier ce fichier

Rien n'est lançable : le moteur n'existe pas. Quatre contrôles à la lecture.

1. Ouvrir `recherche/statistiques/01-reperes-moteur-etapes-1-2.md`, section 5, tableau « Le repère proposé pour chaque indicateur ». Les sept fourchettes des tests `ETA1` à `ETA5`, `FRA1` et `FRA2` doivent s'y retrouver à l'identique, sur des lignes au statut « Établi ». Aucune ligne « À vérifier » ne doit apparaître comme seuil ici.
2. Dans le tableau récapitulatif, compter les lignes par préfixe : 5 `ETA`, 2 `FRA`, 9 `SOU`, 3 `NSO`, 4 `EXE`. On doit retrouver les 23 du compte en tête (22 avant la reprise, quand une des neuf lignes `SOU` était hors compte). Puis compter les lignes dont la colonne `source` porte « demande 12 » (une : `SOU-C4a`) et relire dans les quatre fiches `EXE` la ligne « Dépend de » : elle nomme la demande 13. Ce sont les cinq tests « sous condition d'une demande à la Technique » du compte en tête.
3. Ouvrir la spécification, tableau « Sortie : les événements du journal ». Chaque nom entre accents graves dans une formule (`passe`, `remise`, `arrivee`, `pas_fin`, `touche_par`, `tir`, `issue`, `possession`, `equipe`, `duel`, `sorte`, `declencheur`, `defenseur`, `faute`, `centre`, `controle`, `phase`, `ballon_mort`, `remise_en_jeu`, `debut_de_periode`, `sens`) doit s'y lire tel quel. Le mot `type` ne doit plus apparaître dans aucune formule de ce fichier : il est remplacé par `sorte`. Les trois noms lus dans l'en-tête du journal (`gardien`, `ligne_defensive`, `ligne_du_milieu`) se lisent dans la section « Demandes à la Technique » de la spécification, demandes 12 et 13.
4. Ajouté à la reprise. Dans la spécification, lire la règle R60 (une passe `recue`), la règle R56 (les quatre issues d'un tir), la règle R90 (la ligne du milieu) et le paragraphe « Formes communes » (l'équipe du `defenseur`) : ce que ce fichier en dit dans « Définitions communes aux formules » et dans les fiches `SOU-C4a` et `NSO-C10` doit dire la même chose.

## Ce qui a changé à la reprise

Reprise unique du 2026-12-10, après celle de la spécification. Une ligne par changement. Ce qui n'a pas changé : les sept fourchettes, les sens attendus, la classe de chaque test, les conventions M1 à M10 (sauf la séquence dans M8), la section « Écartés, et pourquoi », les chiffres en repères chiffrés de la phrase « Sous cinq, selon la lecture ». Aucune simulation n'a été lancée.

**Le compte : 22 tests avant, 23 après.** Par classe, avant puis après : établis 5 et 5 ; fragiles 2 et 2 ; sens appuyé par une source 8 et 9 ; sens sans source 3 et 3 ; exécution 4 et 4. Indicateurs ou effets distincts : 17 et 17. Cinq des 23 attendent une réponse de la Technique.

| N° | Ce qui a changé | Où, dans ce fichier | Tests touchés | D'où vient le changement |
|---|---|---|---|---|
| 1 | « Passe réussie » : la formule reste telle quelle et ne lit pas `controle`. L'écart avec le réel est écrit (contrôle manqué par le partenaire, passeur qui retouche son ballon). Rien ne change en cas de repli | « Définitions communes », fiches `ETA2` et `SOU-C6b` | `ETA2`, `SOU-C6b` | Règle R60 ; consigne de reprise, point 1 |
| 2 | « Séquence » resserrée : un `possession` d'`issue` `remise` n'ouvre plus de séquence ; le compte se fait par deux comptages d'événements | M8, fiche `SOU-C6c` | `SOU-C6c` | Règles R66 et R67 ; consigne, point 2 |
| 3 | « Joueur de champ » : se lit dans l'en-tête du journal (champ `gardien`), plus dans le fichier d'équipe | « Définitions communes » | Les quatre `EXE` | Notations de la spécification, demande 13 ; consigne, point 3 |
| 4 | « Dépend de » des quatre `EXE` : la désignation du gardien (demande 13), et plus la demande 3 | Fiches `EXE-F1`, `EXE-F2a`, `EXE-F2b`, `EXE-F3` | Les quatre `EXE` | Relecture technique, T3 et T5 ; consigne, point 4 |
| 5 | Issue `sans_suite` du `tir` : un tir `sans_suite` compte comme un tir (`ETA3`, `ETA4`, `SOU-C9`) ; il n'entre pas dans le diviseur de `FRA1`. Définition « tir jugé » ajoutée | « Définitions communes », quatre fiches | `ETA3`, `ETA4`, `FRA1`, `SOU-C9` | Règle R56 ; consigne, point 5 |
| 6 | `sorte` remplace `type` | Fiches `NSO-C8` et `NSO-C10`, troisième contrôle de « Comment vérifier ce fichier » | `NSO-C8`, `NSO-C10` | « Formes communes », demande 15 ; consigne, point 6 |
| 7 | L'équipe du `defenseur` se déduit de `equipe` et de l'`issue` : la règle de lecture est écrite | Fiche `NSO-C10` | `NSO-C10` | « Formes communes » ; consigne, point 7 |
| 8 | Le gardien provisoire applique `relance.type` : ses relances renforcent l'écart mesuré, ou le diluent si le point 22 est refusé | Quatre fiches, « Dépend de » compris | `SOU-C6a`, `SOU-C6b`, `SOU-C6c`, `NSO-C8` | Règles R71 et R73, point 22 ; consigne, point 8 |
| 9 | `SOU-C4a` : fiche complète, entrée dans le compte, classe « sens appuyé par une source », sous deux conditions (point 20, demande 12). Trois réserves écrites, dont une part d'écart acquise par construction | Fiche `SOU-C4a`, compte, tableau récapitulatif | `SOU-C4a` | Règle R90, demande 12 ; consigne, point 9 |
| 10 | Forme du champ `sens` : un objet à deux valeurs | « Définitions communes », « Repère d'une équipe » | Tous les tests qui lisent u : `SOU-C1`, `SOU-C4a`, `SOU-C4b`, `SOU-C9`, `NSO-C2`, `EXE-F1`, `EXE-F2a` | Réponse à P13 d ; consigne, point 10 |
| 11 | `equipe` est toujours l'équipe du `joueur`, et il est écrit parmi les champs propres : les tests par équipe ne dépendent plus de la demande 1 | « Définitions communes », « Ce qui manque dans la spécification » | Tous les tests par équipe | Réponses à P13 b et à T5 ; consigne, point 10 |
| 12 | `phase` est écrit à chaque changement de possession : la formule n'a plus qu'une lecture | Fiche `EXE-F3` | `EXE-F3` | Règle R18, réponse à P10 ; consigne, point 10 |
| 13 | Toute faute vient d'un tacle : confirmé, noté | Fiche `ETA5` | `ETA5` | Règle R82, réponse à P6 ; consigne, point 10 |
| 14 | L'interception dès l'étape 1 (règle R57) est maintenant un point à valider : ligne ajoutée au tableau des réponses | « Ce que devient le compte » | `ETA2`, `SOU-C6b`, `SOU-C1`, à la fin de l'étape 1 seulement | Point 8 de la spécification ; consigne, point 10 |
| 15 | Trois informations pour l'Équilibreur, contrôlées dans les règles : pas de duel aérien sous 32 mètres de passe lobée ; « long » ne veut pas dire « lobé » ; la passe en retrait ne bat jamais la temporisation. Risques annoncés pour le premier lot | Section nouvelle sous « Ce que les deux remarques… », fiches `NSO-C8` et `SOU-C6a` | `NSO-C8`, `SOU-C6a`, `ETA1`, `SOU-C4b` | Règle R85, situations S13, S14, S35 ; consigne, point 10 |
| 16 | Le compte en tête, la phrase « Avant la reprise, après la reprise », la ligne des cinq tests sous condition de la Technique | « Le compte » | `SOU-C4a`, les quatre `EXE` | Consigne, point 11 |
| 17 | Tableau des réponses de Raphaël : `SOU-C4a` ajouté à chaque ligne ; lignes nouvelles pour les points 20, 21, 22, 23 et pour la règle R57 ; lecture « selon les réponses de la Technique » ajoutée ; fin de l'étape 1 : 20 tests ; repli : 7 tests perdus au lieu de 6 | « Ce que devient le compte selon les réponses de Raphaël » | Tous | Consigne, point 11 |
| 18 | Tableau récapitulatif : la ligne `SOU-C4a` n'est plus « non décidable » ; un neuvième besoin de l'outil (lire l'en-tête et la `trame`) | « Tableau récapitulatif » | `SOU-C4a`, les quatre `EXE` | Consigne, point 11 |
| 19 | « Ce qui manque dans la spécification » : les numéros 3 et 4 retirés (réglés) ; les numéros 1, 2 et 5 gardés avec ce qui attend encore (Raphaël, la Technique) | « Ce qui manque dans la spécification » | `SOU-C4a`, les quatre `EXE` | Consigne, point 11 |
| 20 | « Comment vérifier ce fichier » : les décomptes (23), la liste des noms, un quatrième contrôle | « Comment vérifier ce fichier » | — | Consigne, points 6 et 11 |
| 21 | « À VALIDER PAR RAPHAËL » : les points 20 à 22 ajoutés au point 8 ; la borne de 32 mètres face aux 31,4 mètres de la situation S14 ; deux points nouveaux (ce que veut dire « entre les lignes » ; le poids de `SOU-C4a`) | « À VALIDER PAR RAPHAËL » | `SOU-C4a`, `SOU-C6a` | Conséquence des lignes 8, 9 et 15 |

## Retouche après le contrôle de la Qualité

Retouche du 2026-12-10, demandée par `qualite/rapports/2026-12-10-verification-tests-et-spec-etapes-1-2.md` (« À reprendre », ligne 7). Une seule fiche est touchée : `EXE-F3`, lignes « D'où il vient » et « Solidité ». Avant : « La fiche dit le sens sourcé, sur des sources minces. » Après : mesure sourcée, sens non sourcé, qui tient à la définition du réglage. Le sens que la fiche tactique source pour F3 est « plus étalée avec le ballon que sans » ; le test mesure l'autre moitié, « plus large quand la largeur demandée augmente ».

La classe du test ne change pas (exécution du réglage). Rien d'autre ne bouge : ni le compte, ni le tableau récapitulatif, ni une fourchette, ni un sens attendu, ni une formule.
