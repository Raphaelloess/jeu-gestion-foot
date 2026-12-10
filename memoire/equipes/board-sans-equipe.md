# Membres du board sans équipe

`chef-vision-long-terme` et `chef-avocat-du-diable`. Tout ce que ses agents ont dit, mot pour mot, séance après séance. Ce fichier est fabriqué à partir de `memoire/seances/` : on ne le modifie pas à la main.

## 2026-12-10 : que construire en premier

### L'Avocat du diable (`chef-avocat-du-diable`)

### Tour 1 : position, sans voir les autres

ATTAQUE : l'option B. La fiche la favorise : ses faits fragilisent A (calcul rapide calibré sur le moteur complet) et promettent de « savoir tout de suite si le pilier tient ». B ne peut pas tenir cette promesse.

POURQUOI :
1. Les étapes 1 et 2 ne mesurent presque rien : appels à l'étape 3, pressing à la 4, gardien à la 7 (chapitre 7). Des trois vérités tactiques citées par le doc, une seule au plus y est testable. « Crédible » n'est défini nulle part.
2. Le risque d'équilibrage loge aux étapes 4 et 5 (pressing, circuits). Réussir B donne une fausse assurance.
3. B teste deux hypothèses non vérifiées à la fois : en cas d'échec, impossible de distinguer le moteur de la méthode « Claude code, Raphaël teste ». A isole la seconde.

RISQUE PRINCIPAL : dans un an, les pastilles passent et tirent, le pressing casse tout, rien n'est jouable, et rien ne déclenche le repli : sans durée, le « moteur sans fin » n'a plus de garde-fou.

CONDITIONS : écrire avant tout code les tests chiffrés décidables aux étapes 1 et 2, lançables par Raphaël en une commande ; un gardien provisoire ; critère d'arrêt par stagnation : N cycles de correction consécutifs sans test supplémentaire réussi (N fixé par le board) déclenchent le repli.

CE QUI ME FERAIT LÂCHER L'OBJECTION : une liste d'au moins huit des trente vérités tactiques vérifiables dès l'étape 2, avec seuils sourcés par la Recherche.

CONFIANCE : moyenne. Hypothèse prise : la fiche favorise B.

Hors format : « une seule au plus » (argument 1) est ma lecture, pas un fait du doc. Je rattache la ligne haute à l'étape 3 (appels en profondeur), le pressing à l'étape 4, et seul le bloc bas aux étapes 1 et 2. Le doc ne dit pas quelles vérités tactiques sont testables à quelle étape.

### Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- CTO, Bon Sens, Production, Recherche, Moneymaker, Supporter, Opérations, Vision : « A repose sur une table provisoire ». B aussi : la table se calibre sur le moteur complet (étape 7), pas sur deux étapes. L'argument ne départage rien.
- Game Director, CMO, Supporter : reconnaître un bloc haut ou bas huit fois sur dix. Les photos de l'étape 1 y suffisent, même avec un football faux. Le test du moteur déréglé (Directeur artistique) doit passer avant.
- Production, CMO : trois tours au total, plafond arbitraire qui condamne les agents par défaut.

CE QUE JE CONCÈDE :
- Bon Sens, Recherche : pas de buts mesurables sans gardien.
- CTO : le socle éprouve la chaîne avant le moteur.

OBJECTIONS ENCORE DEBOUT :
1. Peut tuer. Fausse assurance : le risque loge aux étapes 4 et 5. Test : critère de stagnation réappliqué à chaque étape, repli ouvert jusqu'à la 7.
2. Peut tuer. Les étapes 1 et 2 mesurent trop peu : liste promise, pas écrite. Test : huit vérités tactiques décidables à l'étape 2, seuils sourcés.
3. Fragilise. Deux hypothèses confondues. Test : la séance de dix matchs du Bon Sens, passée avant le premier cycle.
4. Fragilise. Six membres gardent les buts comme cible. Test : gardien provisoire, ou buts retirés.

OBJECTIONS QUE JE RETIRE :
- « Rien ne déclenche le repli » : la stagnation consécutive y répond (CTO, Bon Sens, Opérations, Vision).

Hors format : « moteur complet = étape 7 » est ma lecture du chapitre 7, pas un fait du doc.

### Le Strategic Foresight (`chef-vision-long-terme`)

### Tour 1 : position, sans voir les autres

POSITION : B, sur un socle minimal (simulation en ligne de commande, graine, rejeu identique, simulation en lot), avec deux effectifs écrits à la main.

POURQUOI :
1. À 3 ans, ce qui rend le jeu difficile à copier, c'est une tactique que le moteur exécute réellement. Agents ou repli par zones : deux jeux différents, et tout l'aval en dépend (éditeur tactique, vérités tactiques, analyse). C'est la porte à trancher d'abord.
2. Le calcul rapide est une table calibrée sur le moteur complet (chapitre 7). Avec A, la boucle de saison repose sur une table provisoire, à refaire : rien ne se cumule.
3. Le banc de simulation en lot prend de la valeur chaque année : il sert tous les systèmes suivants et les résultats publiés.

RISQUE PRINCIPAL : mon angle mort. Rien de jouable longtemps, et l'hypothèse « Claude code, Raphaël teste » est éprouvée sur la pièce la plus dure.

CONDITIONS : Raphaël lance une commande qui joue 1 000 matchs et rend un rapport face aux cibles (buts, tirs, passes réussies), puis regarde un match en pastilles avec une fiche de test. Critère remplaçant la date (seuils proposés) : cibles et vérités tactiques testables aux étapes 1-2 (liste fixée avant le premier code) atteintes ; trois cycles de réglage consécutifs sans test gagné : repli. Moins de 300 € par mois.

CE QUI ME FERAIT CHANGER D'AVIS : le plan technique prouve qu'agents et repli exposent la même interface (réglages en entrée, événements en sortie), donc que la boucle de saison ne serait jamais réécrite : alors C.

CONFIANCE : moyenne

### Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- `chef-production` : un budget fixe de trois tours déclenche le repli même si le moteur progresse encore. Les agents sont l'actif difficile à copier à 3 ans : on n'y renonce que sur stagnation.
- `chef-moneymaker`, `chef-cmo` : montrer le prototype tôt fixe la promesse publique avant de savoir quel moteur on vend. Rien de public avant le verdict.
- `chef-avocat-du-diable` (point 3) : A isole la méthode, mais sur une table provisoire à refaire ; rien ne s'y cumule.

CE QUE JE CONCÈDE :
- Avocat du diable (points 1-2) : réussir les étapes 1-2 ne prouve pas le pilier ; le risque loge aux étapes 4-5.
- Bon Sens, Recherche : sans gardien, les buts ne sont pas une cible. Mon tour 1 avait tort.

POSITION FINALE : B maintenue ; critère modifié par ces deux concessions. Interface commune non prouvée : pas de C.

VOTE : B.
- Avant le code : plan technique imposant la même interface aux agents et au repli (réglages en entrée, événements en sortie) ; fourchettes sourcées ; liste des tests décidables aux étapes 1-2.
- Raphaël lance deux commandes : 1 000 matchs, tableau vert ou rouge (passes, tirs, possession, duels) ; un match rejoué par graine en pastilles. À l'aveugle, il reconnaît bloc haut ou bas 8 fois sur 10.
- Arrêt : trois cycles consécutifs sans test vert supplémentaire, repli. Règle reconduite à chaque étape, de 3 à 7.

Hors format : les seuils « 8 sur 10 » et « trois cycles » sont des propositions du board, pas des faits du doc. Le doc dit que le repli « lit les mêmes réglages tactiques » (entrée) ; il ne dit rien sur la sortie en événements, d'où ma condition sur le plan technique.
