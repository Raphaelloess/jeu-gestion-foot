# Équipe Recherche football

Dirigée par `chef-recherche`. Tout ce que ses agents ont dit, mot pour mot, séance après séance. Ce fichier est fabriqué à partir de `memoire/seances/` : on ne le modifie pas à la main.

## 2026-12-10 : que construire en premier

### Le Directeur de la recherche football (`chef-recherche`)

### Tour 1 : position, sans voir les autres

POSITION : B, précédé d'une fiche de repères réels (courte mission Recherche), sans laquelle « crédible » ne veut rien dire.

POURQUOI :
1. Le doc juge les étapes 1 et 2 sur leur crédibilité, mais `recherche/` est vide : aucun repère sourcé n'existe. Mes ordres de grandeur (20 à 28 tirs par match, 75 à 90 % de passes réussies) viennent de ma mémoire, sans source lue : « à vérifier ».
2. En A, le calcul rapide n'a rien sur quoi se calibrer : le doc (chapitre 7) le tire du moteur complet. Vingt saisons d'histoire reposeraient sur une table provisoire, et mon équipe contrôlerait un monde appelé à changer.
3. Les étapes 1 et 2 produisent déjà des mesures comparables au réel : passes, tirs, duels, possession, avantage au meilleur effectif.

RISQUE PRINCIPAL : juger un moteur incomplet sur les chiffres du football complet. Sans gardien (étape 7) ni coups de pied arrêtés (étape 6), les buts par match seront faux. Et un moteur statistiquement juste peut rester laid à regarder.

CONDITIONS : le critère d'arrêt est un nombre de cycles de réglage, pas une date. Un cycle = un lot de 1 000 matchs et un rapport lisible par Raphaël. Si, après le nombre de cycles fixé d'avance par `design-equilibrage`, les indicateurs retenus (hors buts) restent hors des fourchettes de la fiche, le plan de repli s'applique.

CE QUI ME FERAIT CHANGER D'AVIS : si moins de cinq indicateurs réels sont mesurables sur un moteur limité aux étapes 1 et 2, le prototype est injugeable et A passe devant.

CONFIANCE : moyenne

### Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- `chef-cto`, `chef-production`, `chef-moneymaker`, `chef-vision-long-terme`, `chef-game-director` : buts parmi les cibles. Sans gardien (étape 7) ni coups de pied arrêtés (étape 6), ce chiffre ne se compare à aucun repère réel.
- `chef-avocat-du-diable` : un gardien provisoire n'y change rien. Et ses huit vérités à « seuils sourcés », je ne les promets pas : le réel donne le sens d'un effet, rarement son ampleur.
- `chef-cmo`, `chef-supporter` : l'œil seul ne suffit pas, une caricature réussit leur test.

CE QUE JE CONCÈDE : `chef-bon-sens` exclut les buts : juste. L'avocat : le risque loge aux étapes 4 et 5, réussir B ne valide pas le moteur. La stagnation (`chef-cto`) vaut mieux que mon seuil fixe, et le nombre de cycles revient au board, pas à `design-equilibrage`.

POSITION FINALE : B maintenue. Critère d'arrêt modifié par l'argument de stagnation.

VOTE : B. Avant tout code, fiche dans `recherche/` (vide ; mes chiffres restent « à vérifier ») : cinq indicateurs au moins mesurables aux étapes 1 et 2 (passes réussies, tirs, possession, duels, passes longues), avec fourchette et source lue ; vérités testables, sens attendu. Moins de cinq : A. Raphaël lance 1 000 matchs (tableau indicateur, fourchette, vert ou rouge) et rejoue un match en pastilles. Arrêt : trois cycles consécutifs sans ligne verte supplémentaire, plafond huit cycles (chiffres proposés) : repli.

## 2026-12-10 : reperes moteur

### Le Directeur de la recherche football (`chef-recherche`)

### 1. Le plan de mission

Aucun agent lancé : plan seul.

#### Plan

```
TÂCHE 1 : effets tactiques décidables aux étapes 1 et 2
  POUR : recherche-tactique
  LIVRABLE : recherche/tactique/01-effets-tactiques-etapes-1-2.md
  CRITÈRE : cinq effets au moins, chacun avec réglage, mesure, sens, source lue ou « sens seulement »
  DÉPEND DE : rien
TÂCHE 2 : fiche de repères
  POUR : recherche-statistiques
  LIVRABLE : recherche/statistiques/01-reperes-moteur-etapes-1-2.md
  CRITÈRE : critères 1 à 6 de la fiche ; chaque indicateur défini et classé
  DÉPEND DE : tâche 1
```

#### Consignes

**Tâche 1, `recherche-tactique` :**

« Lis la section « La fiche » de memoire/missions/2026-12-10-reperes-moteur-etapes-1-2.md (contraintes et hors-mission s'appliquent) et ses sources. Écris recherche/tactique/01-effets-tactiques-etapes-1-2.md, format fiche-de-recherche : quels effets tactiques réels un moteur sans appels, pressing, coups de pied arrêtés ni vrai gardien peut-il montrer ? Cinq effets au moins (hauteur, compacité, largeur du bloc, jeu court ou long). Pour chacun : réglage, mesure observable, sens attendu, source lue avec lien et date, sinon « sens seulement ». Écarte nommément ceux qui exigent les étapes 3 à 7. Ni tests, ni seuils, ni fourchettes : recherche-statistiques les établit. »

**Tâche 2, `recherche-statistiques` (après la tâche 1) :**

« Lis la section « La fiche » de memoire/missions/2026-12-10-reperes-moteur-etapes-1-2.md : livrable, critères 1 à 6, contraintes et hors-mission s'appliquent mot pour mot. Lis ses sources, puis recherche/tactique/01-effets-tactiques-etapes-1-2.md : ta section 4 le résume et y renvoie. Pour chaque indicateur : définition du fournisseur, fourchette, cadre, lien, date. Sépare jeu ouvert et coups de pied arrêtés quand la source le permet ; ajoute des taux aux totaux par match. Deux sites republiant le même fournisseur valent une source ; une page non ouverte n'en est pas une. Classe chaque indicateur : établi (deux sources), à vérifier, inconnu, et compte les établis. Ne touche pas à specs/equilibrage/seuils.md. »

#### Ce qui est mal cadré ou manquant

1. **Second fichier.** La fiche prévoit un livrable unique. J'en ajoute un : les effets tactiques relèvent de `recherche-tactique`, et deux agents n'écrivent pas le même fichier.
2. **« Hors buts » ne suffit pas.** Les tirs et les passes réels incluent coups de pied arrêtés, pressing et appels, absents aux étapes 1 et 2. D'où le jeu ouvert et les taux demandés.
3. **Possession.** Sa moyenne vaut 50 % par construction ; seule sa dispersion entre équipes est un repère.
4. **Le compte des cinq.** La fiche ne dit pas si un indicateur « à vérifier » compte parmi les cinq. Mon hypothèse : non. À valider par Raphaël, car c'est ce compte qui déclenche le retour au board.
5. **Niveau de référence.** Il n'est pas précisé. Mon hypothèse : premières divisions professionnelles, avec les écarts par niveau en section 3.

### 2. La relecture des livrables

RAPPORT DE MISSION : repères du moteur, étapes 1 et 2 (relecture)

Fichiers relus : `recherche/statistiques/01-reperes-moteur-etapes-1-2.md` et `recherche/tactique/01-effets-tactiques-etapes-1-2.md`.

VERDICT DU CHEF : à reprendre, une fois. La fiche statistiques ne remplit pas le critère 2 en entier ; la fiche tactique passe, avec trois retouches. Aucun point ne fait tomber le compte des cinq.

CRITÈRE PAR CRITÈRE (fiche statistiques)
1. Rempli : l.221-245.
2. Non rempli en entier : R21 sans titre ni date (l.46) alors qu'elle appuie quatre indicateurs ; R20 sans fournisseur nommé mais comptée indépendante (l.45) ; « 15,5 à 18 passes par minute » repose sur un fournisseur et une mesure voisine (l.87-89).
3. Rempli, mince sur les pays : l.247-267.
4. Rempli : section 4 et fiche tactique (13 effets retenus, 14 écartés).
5. Rempli, aucun vrai nom : l.311-349 ; tactique l.202-212.
6. Rempli : l.351-366 ; tactique l.214-225.
Calculs de la fiche refaits : justes.

À REPRENDRE
Statistiques :
- l.325 : « en jeu ouvert » contredit l.357 (un seul fournisseur le publie).
- l.89 : « 370 à 480 par équipe » contredit « 850 à 950 par match ».
- l.301-302 : C2 mesuré par la possession, C8 par les duels « gagnés » ; la fiche tactique (l.110, l.154) mesure le jeu dans le camp défendu et les duels disputés.
- l.291, l.331 : « l'écart entre équipes est un plafond » est un raisonnement ; le dire.
- l.182 contre l.309 : si les duels sont partagés, 61,6 contre 58,6 est impossible ; l.154 : 56,5 + 44,0 = 100,5. Relire R22 ; d'ici là, retirer « 85 à 95 duels » (l.337).
- l.139-140 : la borne 32 % vient d'un calcul par joueur.
- l.46 : compléter R21, sinon s'appuyer sur R22.
Tactique :
- l.105, l.112 : « 39,6 » sert pour des mètres et pour un pourcentage ; l'autre fiche donne 39,3 m et 39,7 %.
- l.52, l.142 : S24 n'est pas une source lue ; retirer ses chiffres.
- l.208 : F1 et F2 ont une mesure sourcée, pas un sens.

LE COMPTE DES CINQ
Cinq : volume de passes, taux de passes réussies, volume de tirs, part de tirs cadrés, dispersion de la possession. Trois solides, deux sous condition : le volume de passes exige une horloge de jeu effectif ; les tirs cadrés reposent sur des échantillons anciens et sur le gardien provisoire.
Cela suffit, sans retour au board. Son garde-fou compte des tests décidables, et cinq effets à sens sourcé (C1, C4, C5, C6, C9) s'y ajoutent. L'étape 2 n'est pas aveugle : réussite des passes, tirs et possession dépendent de la défense. La limite se dit au board ; elle ne le convoque pas.

À VALIDER PAR RAPHAËL
- Un « à vérifier » ne compte pas parmi les cinq.
- Référence : premières divisions.
- Les fautes existent-elles dès l'étape 2 ?
- Qu'appelle-t-on un duel ? La possession se compte-t-elle en temps ou en passes ?
- Comment le ballon revient-il en jeu avant l'étape 6 ?
- Les consignes collectives sont-elles branchées dès les étapes 1 et 2 ?

MON AVIS DE CHEF
Travail honnête : chaque fiche dit ce qu'elle ignore.
Le réel donne des couloirs et des sens, pas des ampleurs : l'Équilibreur ne doit pas en tirer des cibles.
Après la reprise, établir les duels aériens : c'est la marge qui manque.

Hors format : les liens n'ont pas été sondés (pas d'accès web) ; à la Qualité de vérifier en priorité R20, R21 et R22.

### recherche-statistiques

### Reprise après relecture

FAIT : fiche reprise en entier, dix sources rouvertes. Nouveau compte : trois indicateurs établis sans réserve (passes en total par match, passes réussies en moyenne, tirs) et deux fragiles (tirs cadrés, possession d'un match à l'autre). Cinq si les deux sont admis, quatre ou trois sinon.

Points du chef :
- « En jeu ouvert » : retiré (section 5).
- « 370 à 480 par équipe » : retiré ; 425 à 475 (indicateur 1).
- C2, C8 : lignes retirées ; mesures de la fiche tactique rétablies (section 4).
- « Plafond » : dit « raisonnement de la fiche » (sections 4, 5).
- R22 relue : groupes formés par classification automatique, d'où 100,5 ; unité des duels non confirmée ; « 90 par match », « 85 à 95 », « 30 à 40 aériens » retirés.
- Borne 32 % : retirée ; 35 à 41 %.
- R21 : titre, auteurs, date relevés chez l'éditeur.
- R20 : plus comptée indépendante. Passes par minute : « à vérifier », 15,7 à 16,6.

Points de la Qualité :
- « 74 à 90 % » et possession sur une saison : « à vérifier ».
- « 65 % » et « sous 77 % serait un signal » : retirés ; plancher de 77 % dit contesté.
- Fourchettes : 4,7 à 5,4 tirs ; 7,5 à 8,5 points.
- 55,7 % : corrigé (autre saison). 18,4 + 9,0 : écart présent dans la source, signalé.
- Tableau FBref : relu sur l'adresse miroir, mêmes chiffres que la fiche tactique, « à vérifier ».
- Tirs cadrés : mesurables sans gardien, par la seule géométrie du tir ; comparaison au réel fragile (part de tirs contrés inconnue).
- Non corrigé : dates de R11, R25, R36, R38, non cherchées.

FICHIERS : /home/user/jeu-gestion-foot/recherche/statistiques/01-reperes-moteur-etapes-1-2.md ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-reperes-moteur/recherche-statistiques.md

COMMENT VÉRIFIER : section 2 : tableau de 20 lignes, puis « Le compte après reprise ». Chercher « 65 % » : une seule occurrence, qui annonce son retrait.

À VALIDER PAR RAPHAËL : les tirs cadrés, et un second chiffre obtenu par mon calcul (possession, 7,6 points), comptent-ils parmi les cinq ? Sinon, retour au board.

CE QUI RESTE : relecture des liens à l'œil. Mémoire : non consultée.

### recherche-tactique

### Reprise après relecture

FAIT : reprise terminée, chaque point corrigé dans la fiche ; « 39,6 » tranché en rouvrant S7 et S1.
- Chef, « 39,6 » : pas une erreur. S7 donne 39,6 m et 39,6 % ; S1 donne 39,6 m de largeur. L'autre fiche cite un article du 7 mars 2025 (39,3 m, 39,7 %). Écrit l.92, 110, 111, 119.
- Chef, S24, et Qualité 9 (l.222) : référence et chiffres retirés (l.55, 150, 230) ; C6 repose sur S12 et S10 ; taux par équipe « à vérifier ».
- Chef, l.208 : F1 et F2 dits « mesure sourcée » (l.5, 86, 93, 216).
- Qualité 8 : l.9. Qualité 10, mesure de C2 : l.120.

FICHIERS : /home/user/jeu-gestion-foot/recherche/tactique/01-effets-tactiques-etapes-1-2.md ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-reperes-moteur/recherche-tactique.md

COMMENT VÉRIFIER : chercher « S24 » dans la fiche : trois mentions, toutes de retrait. Cliquer S7 : y lire « 39.6m » et « 39.6% ».

À VALIDER PAR RAPHAËL : rien de nouveau.

CE QUI RESTE : la fiche statistiques range encore la possession sous C2 et comptait « dix à sens sourcé » : à accorder par son auteur. S10 et l'article du 7 mars ont été rendus par l'outil depuis une copie enregistrée : au chef de dire si cela vaut lecture. Mémoire utilisateur non consultée.

## 2026-12-11 : ballon naturel

### recherche-statistiques

FAIT : fiche 02 écrite, ligne d'index ajoutée. Le ralentissement au sol croît avec la vitesse : a ≈ 0,4 + 0,17·v (exemple synthétique) + air 0,009·v² (Cd 0,17). Distances d'arrêt calculées : 10 m/s → ~29 m ; 15 → ~45 m ; 20 → ~59 m. Le jeu (1,5 m/s² constant) donne 33, 75 et 133 m : trop loin dès 15 m/s.
FICHIERS : /home/user/jeu-gestion-foot/recherche/statistiques/02-physique-du-ballon.md ; /home/user/jeu-gestion-foot/recherche/index-recherches-web.md
COMMENT VÉRIFIER : lire le tableau « Distance d'arrêt » de la fiche.
À VALIDER PAR RAPHAËL : rien.
CE QUI RESTE : non trouvés, aucun chiffre inventé : roulement sur herbe naturelle sèche/mouillée, vitesses par type de passe, arrivée au receveur, distance d'une passe ratée qui sort. Aucune seconde source pour le roulement ni le Cd : pas de seuil ferme.
RECHERCHES WEB : repères de physique du ballon (roulement, traînée, vitesses, distance d'arrêt) → recherche/statistiques/02-physique-du-ballon.md

## 2026-12-11 : recherche duels

### recherche-statistiques

FAIT : fiche 03 écrite et index mis à jour. Repères par équipe et par match, première division 2023-24 (FBref/Opta, cinq championnats) : tacles tentés 15 à 18, gagnés 9 à 10,5 (environ 60 %), interceptions 7,4 à 9,6, fautes 11 à 13, jaunes 2,0 à 2,4, rouges 0,08 à 0,12. Duels aériens : 24 à 31 par match, les deux équipes ensemble. Total de duels : 86 (Opta, calcul fragile) à 189 (site ligue allemande) ou 235 (Wyscout), selon la définition. Part de duels gagnés : environ 50 %.
FICHIERS : /home/user/jeu-gestion-foot/recherche/statistiques/03-duels-fautes-tacles.md (créé) ; /home/user/jeu-gestion-foot/recherche/index-recherches-web.md (une ligne ajoutée).
RECHERCHES WEB : repères duels, tacles, fautes, cartons, interceptions → recherche/statistiques/03-duels-fautes-tacles.md
À VÉRIFIER :
- Tacles, interceptions et rouges : une seule famille de fournisseur (Opta).
- Les sommes par championnat sont mes calculs, faits sur des lignes lues par outil. Les duels aériens gagnés et perdus ne s'équilibrent pas en Premier League ni en Serie A.
- Duels aériens de la Bundesliga : environ 31 par match (FBref) contre 37 (site de la ligue). Les deux chiffres sont dans la fiche.
- Total de duels : le chiffre Opta de 86 est un calcul qui mélange deux cadres. Les fautes comptent comme des duels chez Opta.
- Les définitions de Tkl, TklW et CrdR ne figurent pas sur les pages FBref.
- Je n'ai pas relu `specs/moteur-de-match/` ni la liste des tests. La section 5 ne dit donc pas ce que NSO-C8 et ETA5 mesurent, et `design-equilibrage` devra faire ce rapprochement.
À VALIDER PAR RAPHAËL : comparer le jeu au duel aérien (nombre) et au duel au sol (part gagnée), plutôt qu'à un total de duels.
Rien n'a été écrit dans `specs/`.

## 2026-12-12 : blocage et joueurs au ballon

### recherche-tactique

Livrable : `recherche/tactique/02-comportements-defensifs.md` (15 sources lues), 4 lignes à l'index.

Rapport rendu (points principaux, mot pour mot pour les repères) :
1. Défenseurs qui partent au ballon : un seul presse, le plus proche ; un second couvre ; les autres équilibrent et gardent le bloc (zone) ou suivent leur homme (individuel) ; le « cover shadow » ferme la ligne de passe sans courir au porteur. Sources : The FA (« How to defend like England », « The big six: pressing »), UEFA, Coaches' Voice. Confiance bonne pour les rôles ; aucun nombre de défenseurs qui bougent n'est publié.
2. Receveur : prépare son appel, se place hors de la vue du défenseur, rencontre le ballon plutôt que de l'attendre. Sources : The FA, FIFA (« Passing the press »). Confiance faible à moyenne ; ni moment, ni distance, ni vitesse chiffrés.
3. Porteur qui temporise : déclencheurs de pressing (passe en retrait, mauvais contrôle ou passe imprécise, porteur dos au jeu ou corps fermé, ballon près de la touche, latéral isolé). Possession individuelle moyenne 2,49 s (gardien 4,61 s), loi gamma β = 2,29, τ = 1,09 s, 95 matchs (prépublication arXiv 2308.05460). Durée maximale non publiée.
4. Passes contrées : Anzer et Bauer, « Expected passes » (Springer, 2022) : passe « bloquée » si un adversaire la touche dans les 0,4 premières secondes, 3,12 % (3,0 % dans le jeu de données, 9 372 sur 312 413) ; ~6 % parmi les passes exposées. À obtenir par la géométrie, pas par un tirage. Erreur dans la fiche 01 (S16 : « bloquées sur leur trajectoire »). Passeur sous pression : ouvrir le corps, contrôle ferme, passe courte, ne pas télégraphier (FIFA, confiance faible).
Sans source : nombre de défenseurs qui bougent ; timing de l'appel ; durée maximale de possession ; fréquence des déclencheurs ; efficacité de l'évitement ; recoupement du seuil 0,4 s.
À VALIDER PAR RAPHAËL : zone et individuel dans une même règle ou par réglage ; déclencheurs de pressing à reconnaître dès l'étape 2 (proposé : dos au jeu, mauvais contrôle, près de la touche).
Note : le repère « R19 » de 3,12 % vient de la fiche 01, section C4 (S16), pas de la règle R19 de la spec.

## 2026-12-13 : anticiper la passe

### recherche-tactique

### Tour 1

1. SIGNES : tête qui se lève et pied qui part en arrière, cités par un seul défenseur d'entretien (Feist 2024, 6 défenseurs) ; hanches établies pour la direction d'un tir de penalty, pas pour une passe ; orientation du corps = indice faible du receveur (6 038 passes, 0,299 à 0,367). Fiabilité : faible à moyenne, déclaré ou transposé ; aucune durée de lisibilité pour une passe.
2. DÉLAI ET ERREURS : seules coupes mesurées : 80 à 160 ms avant la frappe ; experts 65,5 % contre amateurs 35,0 % sur un 11 contre 11 coupé environ 120 ms avant (thèse, 2 groupes de 10) ; feintes de dribble : 43,8 % contre 22,6 %, sous le hasard à -160 et -80 ms ; à 12 ans aucun avantage à -80 ms. Fiabilité : moyenne, petits échantillons, feintes de dribble transposées aux passes.
3. FRÉQUENCE ET COÛT : aucun chiffre sur la part d'anticipations en match ni sur ce que coûte l'erreur ; seulement du raisonnement de jeu. Fiabilité : sans source.
4. NON TROUVÉ : fréquence d'anticipation, coût d'une anticipation ratée, regard, pied d'appui et « un seul partenaire libre » comme indices mesurés, durée de lisibilité d'une tête levée, feinte de passe étudiée comme telle, anticipation plus tôt que 160 ms.
5. FICHIERS : /home/user/jeu-gestion-foot/recherche/tactique/07-anticiper-la-passe.md ; trois lignes ajoutées à /home/user/jeu-gestion-foot/recherche/index-recherches-web.md.

## 2026-12-13 : board controles sans source

### chef-recherche

POSITION : A, avec des ordres de grandeur tirés de données ouvertes gratuites (non lues à ce jour). B est rejetée tant que ces données n'ont pas été exploitées. C ne sert que de valeur d'attente, marquée « sans source », le temps du calcul.

POURQUOI :
1. **Les sources qualitatives donnent le sens de chaque cause, jamais son poids.** Les manuels de coaching et la fiche tactique 02 (D3, D7, D10) le disent de façon cohérente : un ballon rapide, un ballon aérien, un receveur mal orienté ou sous pression rendent le contrôle plus difficile, et un contrôle orienté sort du pressing. Les travaux de biomécanique sur l'amorti et la réception existent, mais à ma connaissance ce sont surtout des études en laboratoire ou sur des jeunes (à vérifier). Ils confirment ces sens sans donner de coefficient transposable au match d'élite. Ma réponse à « une option A sourcée cause par cause ? » est donc : oui pour le sens, non pour l'ampleur. Présenter −0,02 par m/s comme « sourcé biomécanique » serait une fausse source.
2. **Il existe une source ouverte jamais lue qui mesure ce qui nous manque.** L'index des recherches web ne la mentionne pas. Toutes les références ci-dessous viennent de ma mémoire et restent à vérifier :
   - les données ouvertes de StatsBomb (gratuites, sur GitHub) contiennent les événements « Miscontrol » et « Ball Receipt » avec leur issue, l'indicateur « sous pression », la hauteur et la longueur de la passe, et pour certaines compétitions les positions de tous les joueurs à chaque événement (« 360 ») ;
   - le jeu de données public de Wyscout (Pappalardo et collègues, Scientific Data, 2019, environ 1 900 matchs) ;
   - les données de suivi d'exemple de Metrica et de SkillCorner, et le jeu ouvert de la DFL (Bassek et collègues), qui permettent d'estimer la vitesse du ballon à la réception.

   Avec ces données, on peut compter les contrôles ratés **selon la pression, la hauteur et la longueur de la passe**. C'est un comportement conditionnel, pas un taux global à viser : c'est exactement ce que demande le principe de Raphaël.
3. **La comparaison actuelle compare des choses différentes.** Dans le jeu, un « raté » est un ballon parti à 2 m, qui n'est pas forcément perdu. Chez les fournisseurs, un « miscontrol » est une perte de balle. Les « contrôles après interception », ratés à 43 % dans le match de la graine 42, n'ont pas d'équivalent direct : chez Opta, l'interception suppose une possession gagnée, la déviation est comptée à part. Avant tout chiffre, il faut aligner les définitions. Sinon, même une source payante ne servirait à rien.

RISQUE PRINCIPAL : un biais d'échantillon. Les données ouvertes de StatsBomb couvrent des sélections choisies (grands tournois, les matchs d'un seul joueur vedette, quelques saisons complètes, à vérifier), donc surtout de l'élite. Elles disent peu sur un championnat de bas niveau du monde généré. Deuxième risque : leur licence, qui exige au minimum de citer la source. Il faut vérifier qu'elle permet d'en tirer des repères pour un produit payant. Le chef-moneymaker et le chef-cto sont concernés.

CONDITIONS :
- La Recherche (`recherche-statistiques`) écrit la définition de la mesure : réception ratée = perte au premier contact, et les conditions retenues (pression oui ou non, passe au sol, basse ou haute, longueur). Elle vérifie aussi la licence et la couverture des données.
- Le comptage dans les fichiers JSON demande un petit script. La Recherche ne code pas : c'est à la technique de le faire, puis la Recherche relit les résultats.
- La formule de R59 est réécrite cause par cause. Chaque terme porte deux choses : son sens, sourcé par le coaching, et son ampleur, tirée des données ouvertes, ou à défaut marquée « sans source ».
- Ce que Raphaël peut vérifier lui-même : un tableau à deux colonnes, données réelles contre moteur, pour chaque condition (au sol sans pression, au sol sous pression, aérien…), produit par la fiche de test.

CE QUI ME FERAIT CHANGER D'AVIS : deux cas.
- Si l'examen montre que les données ouvertes ne permettent pas de relier une perte au contrôle à la passe reçue, ou qu'elles comptent moins d'environ 1 000 « Miscontrol » par condition, alors je passe à C durable.
- Si la licence interdit tout usage, même indirect, pour un produit commercial, alors B redevient à chiffrer, et uniquement pour un extrait ponctuel, pas pour un abonnement.

CONFIANCE : moyenne. Elle est forte sur l'existence de ces jeux de données et sur le problème de définitions. Elle est faible sur ce qu'ils contiennent exactement, car rien n'a encore été lu.

Fichiers consultés : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md, /home/user/jeu-gestion-foot/recherche/statistiques/04-passes-controles-choix.md, /home/user/jeu-gestion-foot/recherche/index-recherches-web.md.

### chef-recherche (Tour 2)

**DÉSACCORDS**

- **chef-bon-sens** : son préalable « corriger R58 d'abord » n'a plus d'objet. Les faits du CEO montrent que R58 est déjà fusionné, et que les passes au sol touchées au départ sont tombées à 4,4 %, dans la fourchette de 3 à 5 % qu'il fixait lui-même. Malgré cela, les ratés après interception restent à 43 %. Son propre critère désigne donc R59, et plus précisément le malus de −0,25. Je ne le suis pas non plus quand il veut des valeurs fixées par raisonnement alors qu'une source gratuite n'a pas encore été lue. C n'est acceptable qu'en attendant.
- **chef-avocat-du-diable** : il dit que « A, c'est C avec plus de chiffres ». C'est faux là où les données ouvertes donnent des taux par condition (pression, hauteur, longueur de passe). Reproduire un taux mesuré selon le contexte, c'est reproduire un comportement sourcé. Ce n'est pas régler un total jusqu'à ce qu'il ait l'air juste, donc la vérification n'est pas circulaire, à condition qu'aucun total ne serve de critère.
- **chef-game-director** : fixer « quatre causes au plus » avant d'avoir lu les données met la lisibilité avant le fait. L'orientation du corps ne figure pas dans les données d'événements ; les données 360 ne la donnent que partiellement, à vérifier. Son ampleur restera donc « sans source ». Ce sont les données qui diront quelles causes pèsent vraiment.

**CE QUE JE CONCÈDE**

- **chef-avocat-du-diable** : le contrôle ne cause que 13 % des pertes liées aux passes, sous son seuil de 30 %. Le gros des pertes vient des 454 passes interceptées ou contrées. Ma recherche doit donc porter d'abord là-dessus. Les mêmes données ouvertes devraient fournir les interceptions et les passes contrées par match, ainsi que l'issue des interceptions (ballon gardé ou reperdu), ce qui toucherait directement les 43 %. Tout cela est à vérifier. Je reprends aussi sa règle « aucun blanchiment » : chaque terme non mesuré reste marqué « sans source ».
- **chef-bon-sens** : il a raison de dire que le principe demande une source pour le comportement, pas pour chaque coefficient.
- **chef-cto** : le raté physique (ballon qui garde une part de sa vitesse dans sa direction) peut se coder tout de suite, sans attendre aucune source.
- **chef-game-director** : le hasard doit porter sur la précision du geste, et non sur un pile ou face.
- **chef-moneymaker** : vérifier les licences avant tout usage commercial est un préalable indispensable.

**POSITION FINALE**

Maintenue sur le fond : A, avec des ampleurs tirées des données ouvertes. Je la modifie sur l'ordre et la cible, à cause de l'argument des 13 % : l'interception et la reprise après contre passent avant la réception d'une passe.

**VOTE**

A, précédé d'un C provisoire, avec B uniquement en version gratuite. Ordre des étapes :

1. En parallèle :
   - la technique ventile les pertes de balle sur 3 graines, en séparant la reprise après une vraie interception de la reprise après une déviation ;
   - la technique code le raté physique ;
   - la Recherche lit les licences et les définitions de StatsBomb Open Data et du jeu de Pappalardo (2019).
2. C provisoire : les valeurs de R59 sont marquées « sans source » et le terme de −0,25 est signalé comme suspect. La révision est déclenchée par le retour des données de l'étape 3.
3. Un script de la technique compte les taux par condition, et la Recherche les relit. On compte d'abord les issues des interceptions et les passes contrées, puis les contrôles ratés à la réception.
4. R59 est réécrite cause par cause. Le sens de chaque cause vient du coaching. Son ampleur vient des données quand elles la mesurent, sinon elle est marquée « sans source ».
5. Raphaël lit un tableau qui met en face, pour chaque condition, les données réelles et le moteur.

B payant est rejeté. Seule exception : un extrait ponctuel à 50 € au plus, si les deux licences interdisent l'usage commercial.

Confiance : moyenne. Tout ce qui concerne le contenu et les licences des jeux de données ouverts vient de ma mémoire et n'a pas été lu.

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md, /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/tour-1-assemble.md. Mémoire utilisateur non utilisée.

## 2026-12-13 : board methode etape 2

### chef-recherche

### Tour 1 : position, sans voir les autres

POSITION : A, avec « protéger l'axe et le but » en premier. Je le justifie comme un principe de défense qui manque, pas comme le remède aux 54 buts. Dans les faits, l'ordre ressemble à B, mais pas la raison.

POURQUOI :
1. Le football réel. Se placer entre son adversaire et son but, et fermer l'angle de tir, c'est le premier principe défensif qu'on enseigne. Sur 155 tirs, aucun défenseur de champ entre le tireur et le but : ce n'est pas un déséquilibre de chiffres, c'est ce principe qui manque. A le met déjà en tête de liste. B n'y ajoute qu'une chose : faire des 54 buts le critère de réussite. C'est contraire au principe de Raphaël (« un chiffre anormal est un signal, pas une cible »).
2. Le décalage de 0,6 s du marqueur n'est probablement pas un défaut. Le temps de réaction retenu le 13 est de 0,7 s (source probable). Un marqueur qui part 0,6 s après son receveur est donc dans le réel. Un vrai défenseur ne compense pas son retard par ses réflexes, mais par son placement préalable : côté but, à bonne distance. Avec C, on risque de « corriger » ce délai, c'est-à-dire de rendre le défenseur surhumain pour masquer l'absence du principe de placement. C'est le même mécanisme que la passe de 1:27 : une correction qui compense ailleurs ce qui manque ici.
3. Nos repères ne s'appliquent qu'à une défense complète. Distance des tirs (recherche/statistiques/01, C9 : 52 à 68 % des tirs pris dans la surface selon l'époque), corps devant le tir selon la hauteur du bloc (C3), part de tirs cadrés : tous supposent des défenseurs qui ferment l'angle. Tant que ce n'est pas le cas, comparer 13,8 m de médiane au réel n'apprend rien. Ajuster des chiffres avant 2.6, c'est caler sur une défense qui n'existe pas encore.

RISQUE PRINCIPAL : avec A, on empile quatre principes (axe, duel et faute, tacle et dribble, jeu de tête) sans rien mesurer entre deux. Au premier lot de 2.6, on ne saura plus quel principe produit quel effet, et un défaut de logique peut rester caché derrière des chiffres plausibles.

CONDITIONS :
- La recherche sur « protéger l'axe » part avant le code, comme le veut la règle. Aucune fiche actuelle ne couvre ce placement : recherche/tactique/02-comportements-defensifs.md traite la passe, le receveur, le pressing et la passe contrée, pas le placement côté but.
- La frontière entre « défaut de logique » et « déséquilibre chiffré » est écrite noir sur blanc. Un défaut de logique, c'est un comportement qu'aucun vrai joueur n'aurait (passe de 1:27, receveur immobile). Il se corrige tout de suite. Tout le reste attend 2.6.
- Après chaque principe, un court contrôle de comportement (voir proposition 1). Ce n'est pas un ajustement.
- Le délai de 0,6 s du marqueur n'est pas touché, sauf si une source montre qu'il sort du réel.

CE QUI ME FERAIT CHANGER D'AVIS : un défenseur se tient bien dans le cône du tir après l'ajout du principe d'axe, mais les buts restent absurdes. Il y aurait alors une cause autre que défensive (tir, gardien, physique du ballon), et il faudrait l'isoler avant d'empiler le reste, donc une forme de B. Autre cas : le lot montre que le défenseur côté but arrive trop tard en raison de son délai de réaction. Je reviendrais alors au 0,6 s, avec une source.

CONFIANCE : forte pour A contre C, moyenne sur l'ordre exact des principes après l'axe.

PROPOSITIONS LIBRES :
1. Avancer une partie de 2.5 : quatre mesures de comportement après chaque principe. Les mesures : défenseurs dans le cône entre le tireur et les poteaux au moment du tir, part des tirs pris dans la surface, distance des tirs, part de tirs contrés. Elles sont déjà définies comme sens attendu dans recherche/tactique/01 (C3, C9). On les lance sur un petit lot, par exemple 100 matchs, soit environ 8 minutes au rythme constaté de 1 300 matchs en 1 h 45. Intérêt : ça supprime le risque principal de A. On sait quel principe a fait quoi, sans viser aucun chiffre. Coût : l'outil de mesure se code une fois (environ 130 000 à 200 000 tokens), puis quelques minutes de lot par principe.
2. Combler les deux trous chiffrés que la recherche a déclarés « inconnus » : combien de défenseurs se trouvent entre le tireur et le but au moment du tir dans le réel, et quelle part des tirs est contrée (recherche/statistiques/01 l'écrit noir sur blanc : « aucune source lue »). Piste : des données publiques avec la position des joueurs au moment du tir. Existence et licence à vérifier, et à consulter d'abord dans recherche/index-recherches-web.md. Intérêt : sans ce repère, le compteur « 0 défenseur sur 155 tirs » n'a pas de point de comparaison, et la mesure de la proposition 1 non plus. Coût : une mission recherche-statistiques, environ 150 000 à 250 000 tokens, sans code.
3. Faire l'inventaire des grands principes de défense avant 2.3, en le fusionnant avec la recherche sur l'axe qui est déjà prête. Les principes : côté but, fermer l'angle, couverture du partenaire, orienter le porteur vers l'extérieur, tenir la ligne, compenser l'absent. On les met en face des règles existantes du moteur et des sous-tâches 2.3 à 2.4. Intérêt : Raphaël parle de « tous les grands principes », or la liste de A est une liste de gestes (duel, tacle, tête) plus un seul principe de placement. La couverture et le cadrage n'y figurent pas, et on ne peut pas affirmer que la défense est complète sans un inventaire. Coût : faible, si on l'ajoute à la mission de recherche-tactique déjà prévue (environ +50 000 tokens). Elle sort une seule fiche, pas une mission de plus.

Fichiers consultés : fiche.md, recherche/statistiques/01-reperes-moteur-etapes-1-2.md, recherche/tactique/01-effets-tactiques-etapes-1-2.md, recherche/tactique/02-comportements-defensifs.md.

### Tour 2 : débat et étude des propositions

chef-recherche, tour 2

DÉSACCORDS :

1. Le retard de 0,6 s du marqueur : je suis en désaccord avec le CTO, Opérations, Moneymaker, Bon Sens et Supporter, qui le classent comme défaut de logique « à corriger en route ». Je suis plus nuancé avec le Game Director.
Il faut séparer deux choses que tout le monde confond.
- La durée, de 0,6 à 0,7 s. C'est une valeur chiffrée qui a une source : recherche/tactique/03-passes-coupees-en-route.md, § 2.1 et règle 1. La réaction est « probable » entre 0,6 et 0,75 s. Elle vient des modèles de contrôle du terrain (0,7 s) et d'une mesure en laboratoire (environ 0,65 s en réaction simple, 0,715 à 0,78 s en réaction à choix chez des défenseures). Un marqueur qui part 0,6 s après le départ du ballon est donc dans le réel. Raccourcir ce délai pour fermer les tirs, c'est rendre le défenseur surhumain pour masquer un placement absent. C'est exactement le mécanisme de 2.2e et de la passe de 1:27. Bon Sens donne d'ailleurs « le marqueur part 0,6 s après » comme exemple de défaut qui « se décrit sans chiffre ». C'est un chiffre. Ce n'est pas un total de match, mais c'est un paramètre, et il relève de la source, pas de l'œil.
- Le déclencheur, c'est-à-dire ce à quoi le marqueur réagit, et quand. Ça, c'est de la logique, et là je donne raison au CTO sur la méthode : le diagnostic sans code sur le match 42. La fiche 03 (règle 2) pose que la réaction commence à la frappe, pour tous. Or, d'après le suivi, 2.2h fait partir le receveur tout de suite (« il sait que la passe est pour lui »). Il a donc une réaction nulle, alors que la fiche 03 dit que la réduction pour anticipation est « sans source, à valider ». Deux cas sont possibles :
  a. le marqueur réagit au départ du receveur et non à la frappe, ce qui fait une latence en chaîne ;
  b. le marqueur réagit bien à la frappe, mais le receveur a reçu une avance que rien ne source.
  Dans les deux cas, le défaut est réel et il vient de 2.2h. Mais dans le cas b, ce n'est pas le marqueur qu'il faut corriger. Je n'ai pas lu le code : je ne sais pas lequel des deux cas est le bon.
Ma règle : si le déclencheur est faux, c'est un défaut de logique, corrigé en route par le CTO. Si on veut changer la valeur, il faut une source, et donc la Recherche avant le code. Le Game Director l'a presque formulé (« un défenseur qui ne réagit pas à une passe visible »), et sur ce point il a raison. Supporter parle d'un « bug d'une ligne » qui ferait passer en B : ce n'est pas exclu, mais seulement si la ligne en question est le déclencheur, pas la durée.

2. Le point d'arrêt après l'axe : je rejoins l'Avocat, le CMO et Opérations, contre ceux qui veulent enchaîner. Ce point d'arrêt doit être un contrôle de comportement, sans aucun seuil. Sur le match 42, Raphaël regarde si des défenseurs se tiennent dans le cône entre le tireur et les poteaux au moment des tirs, et s'ils se placent côté but avant la passe. Ça coûte un match regardé, pas un lot. Ma propre condition du tour 1 (« ce qui me ferait changer d'avis ») le suppose déjà : si des défenseurs sont dans le cône et que les buts restent absurdes, la cause est ailleurs (tir, gardien, ballon). Empiler 2.3 dessus serait aveugle. Je refuse qu'on fixe un nombre de buts à atteindre pour passer. Le seuil de « plus de 80 buts » de Vision long terme est un chiffre-cible déguisé.

3. La fiche commune 2.2g et 2.2h avant tout nouveau code (Production) : oui, et c'est encore plus vrai à la lumière du point 1. Le comportement du receveur introduit par 2.2h fait peut-être partie de la cause. Valider 2.2h sur le Mac avant de coder l'axe, c'est valider la base. Une précision : la condition ne bloque pas la mission de recherche sur l'axe, qui ne touche pas au code et peut partir tout de suite.

4. Qui trace la frontière entre logique et chiffré : je ne suis pas d'accord avec Moneymaker (« le CTO seul »). Le critère que tout le monde retient, « aucun vrai joueur ne ferait ça », est une affirmation sur le football, pas sur la technique. Le CTO ne peut pas la trancher seul, et la Recherche non plus. Ma proposition :
- Raphaël valide une fois la définition écrite.
- Le CTO l'applique au cas par cas.
- Quand le classement dépend de « est-ce que ça existe dans le réel », la Recherche donne la référence ou dit « inconnu ».
- Dans le doute, ça part en 2.6, comme le propose Opérations.

CE QUE JE CONCÈDE :
- Le CTO et le Game Director ont raison : le retard du marqueur doit être diagnostiqué avant l'axe. Le laisser hors du diagnostic au nom de la source serait une erreur. Ma condition du tour 1 (« ne pas toucher sans source ») était trop large : elle protégeait la valeur, et elle doit laisser ouverte la question du déclencheur.
- Mon estimation de coût du tour 1 était fausse d'un facteur 10. J'avais pris « 1 300 matchs en 1 h 45 », alors que le suivi dit 100 matchs en 1 h 45. Le petit lot de ma proposition P12 coûte donc 1 h 45, pas 8 minutes. Le relevé par principe doit s'appuyer sur le match 42 et une dizaine de graines fixes, et P14 (la vitesse du lot) devient une condition pour faire P12 à 100 matchs.
- L'Avocat a raison : avec A, la dette se concentre dans la fenêtre des 3 cycles. Mes mesures n'y répondent qu'en partie. Il faut aussi P15.

POSITION FINALE : A maintenue, et modifiée sur deux points.
(1) Le marqueur passe de « ne pas toucher » à « diagnostiquer le déclencheur, ne pas toucher la durée sans source ». C'est l'argument du CTO sur le diagnostic, combiné à l'asymétrie de 2.2h que je relève dans la fiche 03.
(2) J'ajoute un point d'arrêt de comportement après l'axe, pour l'argument de l'Avocat (objection 3).

VOTE : A, sous cette forme :
1. Fiche commune 2.2g et 2.2h sur le Mac.
2. Diagnostic du CTO sans code sur le match 42 : déclencheur du marqueur et avance du receveur. En parallèle, la mission de recherche « protéger l'axe », élargie à l'inventaire des principes (P16) et à l'écart de réaction entre receveur et marqueur.
3. Principe de l'axe codé avec sa source, et un défaut de déclencheur corrigé en route s'il est avéré.
4. Point d'arrêt de comportement sur le match 42, sans seuil.
5. 2.0b avant 2.3.
6. 2.3, 2.4, chacun suivi du relevé P12.
7. P15 écrit avant 2.6.

PROPOSITIONS :
- P1 : oui si chaque ligne dit aussi ce que fait le vrai joueur. Certaines « absurdités » existent dans le réel, comme une longue passe en retrait vers le gardien sous pression. La liste doit attraper l'impossible, pas le rare.
- P2 : oui. C'est le pendant visuel de P12. Les scènes doivent montrer le principe là où il agit dans le réel : centre, attaque dans l'axe, contre.
- P3 : oui. Ça ne coûte rien, et ce n'est pas mon angle.
- P4 : oui. Aucun effet sur la recherche, et le forfait va au moteur.
- P5 : oui si le critère est « un passionné comprend pourquoi le but est arrivé », et non « le match est spectaculaire ». Le vrai football est parfois terne : le moteur doit être lisible, pas être un spectacle.
- P6 : oui si P7 et P12 sont en place. Sans eux, une régression comme celle de 1:27 reste invisible plus longtemps.
- P7 : oui. Chaque scène porte le comportement réel attendu et sa source, sinon elle fige un bug comme référence.
- P8 : oui. La Recherche doit faire partie du comité restreint dès que la question touche au réalisme ou aux sources.
- P9 : oui, fortement. C'est la traduction exacte du principe de Raphaël, « un principe, une source, une règle ». La Recherche tient la colonne « source » et sa fiabilité : établi, probable ou inconnu.
- P10 : oui, au verdict ou à la première étape où le moteur lit des consignes. Le réel donne le sens des différences (hauteur du bloc → position des tirs, recherche/tactique/01 C3). Attention : en vrai, certaines différences sont minces, et le test doit le tolérer.
- P11 : oui. Le cône de tir, c'est exactement la mesure qui manque. C'est un outil de diagnostic, hors jeu, donc compatible avec l'absence de vérité affichée.
- P12 : oui. C'est ma proposition, corrigée : match 42 et une dizaine de graines fixes tant que P14 n'est pas fait. Chaque signal est noté avec sa fourchette réelle quand elle existe (52 à 68 % des tirs dans la surface, statistiques/01 C9), sinon « inconnu ». Jamais comme cible.
- P13 : oui si le coût tient. Avertissement : l'effet d'une règle mesuré avec et sans elle, sur une défense incomplète, n'est que son effet marginal du moment. Il changera quand les autres principes entreront.
- P14 : oui, avant 2.3. Un ralentissement d'un facteur 10 empêche de mesurer à 100 matchs, et donc de faire P12 correctement.
- P15 : oui. J'ajoute que chaque test de 2.6 doit être comparé à une fourchette sourcée, fixée avant le lot, et non à un chiffre inventé. Sinon les 3 cycles jugent contre du vide.
- P16 : oui. C'est ma proposition, avec Production. Ajouter à l'inventaire la question réaction et anticipation (receveur contre marqueur).
- P17 : oui. C'est ma proposition. À consulter d'abord dans recherche/index-recherches-web.md, à élargir au délai réel entre la course d'un attaquant et la réaction de son marqueur (aujourd'hui « non trouvé » dans la fiche 03), à lancer en parallèle de l'axe. Ça ne bloque pas le code, mais il le faut avant 2.5.
- P18 : oui. Rien à objecter. Ça aidera aussi à chiffrer le coût des missions de recherche.
- P19 : oui si c'est après le verdict, et avec contrôle par business-droits. Les fiches de recherche contiennent de vrais noms, et aucun ne doit passer dans un texte de vitrine.

Sources lues pour ce tour : fiche.md ; tour-1-reponses.md en entier ; recherche/tactique/03-passes-coupees-en-route.md (§ 2.1 et règles 1, 2, 6, par recherche ciblée) ; memoire/suivi-des-etapes.md (lignes 49 et 114). Je n'ai lu ni le code ni le match 42. Que 2.2h donne au receveur une réaction nulle, je le déduis du libellé du suivi, et c'est à confirmer par le CTO.

## 2026-12-13 : defense de l axe

### recherche-tactique

FAIT : fiche 04 écrite (Q1 à Q5, inventaire P16 en section à part). Principes de défense près du but établis par des sources de formation (côté but, orienter vers l'extérieur, couvrir, resserrer vers l'axe) ; presque aucun chiffre réel trouvé.
FICHIERS : /home/user/jeu-gestion-foot/recherche/tactique/04-proteger-l-axe.md ; index mis à jour (/home/user/jeu-gestion-foot/recherche/index-recherches-web.md).
Q2 chiffres : part de tirs sans défenseur dans le triangle, nombre de défenseurs dedans, tirs contrés par match = NON TROUVÉS. Distance moyenne des tirs 13,6 à 16,1 m par équipe (Premier League 2024-25, Opta) : le 13,8 m du match 42 est normal ; les 155 tirs ouverts sur 155 sont le vrai signal. Un seul chiffre indirect : une équipe de division inférieure anglaise (2020/21) bloque environ un tir sur deux pris dans sa surface (faible).
Q3 : côté but, forcer vers l'extérieur, retarder avant de s'engager sont sourcés (FIFA Training Centre, fédération anglaise). « Fermer l'angle » et « zone 14 » : mots absents des pages lues ; l'ordre fermer-retarder-presser est déduit, non sourcé.
Q4 inventaire : décrits en 01-03 = couverture du partenaire, tenir/coulisser la ligne ; partiel = orienter vers l'extérieur ; MANQUENT = se placer côté but, fermer l'angle de tir, compenser un partenaire éliminé (ce sont ceux qui expliquent le match 42), plus le jeu de tête. Je n'ai pas lu le code : « déjà dans le moteur » reste une hypothèse. Colonnes de P9 non fournies : à aligner.
Q5 : anticipation du receveur et gain d'un défenseur qui lit le passeur = non trouvés (une étude montre que les experts lisent mieux les gestes, sans durée). Garder 0,7 s ; tout départ anticipé serait sans source.
6 repères moteur dans la fiche (corps dans le triangle près de la surface, point côté but sur la ligne porteur-but, couvreur derrière, compensation, priorité, contrôle sans cible), sans nom réel.
COMMENT VÉRIFIER : lire la fiche 04 (sections Q2, inventaire, repères) ; en visionneuse, sur un tir à moins de 20 m, un défenseur doit être entre le tireur et le but.
À VALIDER PAR RAPHAËL : ordre fermer l'angle, retarder, presser (déduit) ; départ anticipé du receveur ou des bons défenseurs (sans source).
CE QUI RESTE : chiffres réels du triangle de tir (données de suivi non publiques lues) ; jeu de tête ; durée d'anticipation.
RECHERCHES WEB : défense près de la surface (côté but, extérieur, couverture, axe) → recherche/tactique/04-proteger-l-axe.md ; défenseurs dans le triangle, tirs ouverts, contrés, distance des tirs → recherche/tactique/04-proteger-l-axe.md ; anticipation receveur et défenseur → recherche/tactique/04-proteger-l-axe.md

## 2026-12-13 : principes suivants

### recherche-tactique

### Tour 1

1. Jeu de tête : le plus proche presse le centreur, la surface « marque, couvre, défend le but » et vise le premier contact, le dégagement va plus haut, plus large que l'axe, plus loin du but, le latéral ferme pour le second ballon ; têtes de défenseur par match chiffrées (Tierney 2020) ; fiabilité moyenne (formation, sans mesure).
2. Tacle : retarder, engager sur touche lourde, couverture d'un partenaire ou dernier défenseur ; fiabilité moyenne (deux sources concordantes).
3. Compensation : le plus proche ferme l'espace, la ligne se reforme d'un seul tenant et recule si le porteur a du temps ; fiabilité faible à moyenne.
NON TROUVÉ : part des duels aériens gagnés par les défenseurs et part des dégagements de la tête ; critère tête ou remise au pied ; destination mesurée des dégagements ; qui prend un centre (gardien ou central) ; déclencheur « dos au but » et zones de tacle ; qui remplace un défenseur battu par une passe ou un appel.
FICHIERS : /home/user/jeu-gestion-foot/recherche/tactique/05-jeu-de-tete-tacle-compensation.md ; /home/user/jeu-gestion-foot/recherche/index-recherches-web.md (3 lignes ajoutées) ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-principes-suivants/recherche-tactique.md

### Tour 2

1. Dribbler : volume et réussite établis (Opta, cinq grands championnats 2012-2023 : 35 à 38 tentatives par match pour les deux équipes, réussite 47 à 52 % ; Ligue des champions 2022-23 : 40 % sur 1 736 un contre un) ; facteurs de réussite mesurés (vitesse relative, pression, distance à la touche) ; le choix de dribbler plutôt que de passer n'est décrit que par du coaching (ailier isolé, espace derrière, zones larges). Fiabilité : chiffres moyenne, déclencheurs faible.
2. Tirer de loin : Premier League 2024-25, 31,7 % des tirs hors surface (48,2 % en 2005-06), 4,2 % marquent contre 14,7 % dans la surface, environ 3,7 % depuis 2003-04 (deux sources Opta) ; cadrés environ 21 % (calcul sur cinq journées seulement) ; causes du tir lointain = hypothèses d'analystes, non mesurées. Fiabilité : chiffres bonne, causes faible.
NON TROUVÉ : part dribble contre passe selon la situation (défenseur sans couverture, espace derrière, zone) ; taux de cadrés hors surface sur une saison ; effet chiffré d'un bloc bas, d'un axe fermé, d'un espace devant ou d'un partenaire non démarqué sur le tir lointain ; StatsBomb non ouvert (consigne).
FICHIERS : /home/user/jeu-gestion-foot/recherche/tactique/06-dribbler-tirer-de-loin.md ; /home/user/jeu-gestion-foot/recherche/index-recherches-web.md (2 lignes ajoutées) ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-principes-suivants/recherche-tactique.md

## 2026-12-13 : verification et reperes passes

### recherche-statistiques

Livrable : `recherche/statistiques/04-passes-controles-choix.md`, 4 lignes à l'index. Rapport rendu, mot pour mot :

FAIT : la fiche 04 est écrite et quatre lignes sont ajoutées à l'index. La recherche a donné peu : deux des quatre questions n'ont aucun chiffre sourcé (premier contrôle et choix défensifs), et la troisième n'en a presque pas.
FICHIERS : /home/user/jeu-gestion-foot/recherche/statistiques/04-passes-controles-choix.md (nouveau) ; /home/user/jeu-gestion-foot/recherche/index-recherches-web.md (4 lignes). La fiche tactique 02 n'est pas modifiée, faute de chiffres.

REPÈRES PRINCIPAUX (contrôle de plausibilité, jamais une cible)
1. Réussite par longueur : courtes 80 à 92 %, moyennes 75 à 88 %, longues 40 à 65 %. Source : Opta via FBref 2023-24, copie miroir, deux lignes d'équipes seulement lues, bornes de distance non définies. Confiance FAIBLE. Les seuils de « longue » changent selon la source (25, 30 ou 32 m).
2. Passes au sol : 83,6 % à environ 90 % selon le club. Passes hautes : 52 % au maximum, pour le meilleur club. Source : StatsBomb, 104 clubs, saison probablement 2018-19. Confiance MOYENNE pour la fourchette entre clubs, FAIBLE pour la part au sol.
3. Sous pression : pas de taux moyen « sous pression contre sans pression » trouvé. Seul repère : la rétention du ballon sous forte pression, de 66,8 % (avant-centre) à 76,5 % (milieu défensif), et 84,2 % pour la meilleure équipe. Source : CIES n° 93, 28 championnats, 7 050 matchs, SkillCorner et Wyscout. Confiance MOYENNE. La mesure mêle passes et dribbles.
4. Longueur moyenne d'une passe : 16,3 m hors coups de pied arrêtés, centres et gardiens (StatsBomb 360, Premier League 2020/21, 256 433 passes). Avec ces passes, 19 à 21 m (InStat, déjà dans la fiche 01). Confiance MOYENNE.
5. Passes par équipe : 425 à 475, déjà établi dans la fiche 01. En Espagne, 474 tentées et environ 76 % réussies (Opta et TRACAB par Mediacoach). Même famille que les sources de la fiche 01, donc pas une seconde source.
6. Part de passes en arrière : 29,6 à 36,5 % de moyenne de championnat, 24 à 41,6 % selon l'équipe (InStat 2020/21). Le CIES ne définit pas « arrière » : le chiffre inclut peut-être les passes latérales. Confiance FAIBLE.
7. Passes contrées en 0,4 s : environ 3 % (3,0 à 3,12 %). Déjà dans la fiche 02, reconfirmé ici.
8. Tirs et dribbles pour 100 passes : 2,5 à 3,4 tirs (fiche 01) et environ 3,6 à 4,5 dribbles (calcul de la fiche, cadres mêlés). Confiance FAIBLE.

CE QUI RESTE SANS SOURCE
- Premier contrôle : aucun taux de contrôle raté, ni effet de la vitesse, de la pression ou de la hauteur.
- Réussite par zone du terrain.
- Réussite moyenne d'une passe lobée.
- Répartition passe, conduite et tir d'un porteur. Les modèles xT et VAEP ne donnent pas l'écart entre le choix réel et le choix de plus grande valeur.
- Parts « vers l'avant » et « latérales » avec une définition connue.
- Choix défensifs chiffrés.

Contradictions signalées dans la fiche :
- 90 à 95 % de réussite pour les passes au sol (StatsBomb, lecture tronquée) contre 77 à 86 % toutes passes confondues.
- Une thèse sur la Bundesliga cite environ 70 % de passes réussies, contre 85,2 % ailleurs pour le même championnat. Je ne l'ai pas retenue.
- 16,3 m contre 19 à 21 m pour la longueur moyenne, sans doute des exclusions différentes.

Toutes les pages ont été lues par un outil qui résume. Les chiffres sont à relire à la source avant de devenir des seuils. Les pages de pression de PFF, de Driblab et de StatsBomb n'ont donné que des définitions ou des valeurs de joueur.

COMMENT VÉRIFIER : ouvrir la fiche 04. Chaque repère y a sa source, sa confiance et un « repère pour le moteur ». Les quatre lignes du 2026-12-13 sont au bas de l'index.

À VALIDER PAR RAPHAËL : pour le premier contrôle, faut-il attendre une source (par exemple le détail des « touches ratées » d'un fournisseur) ou accepter une valeur proposée et marquée « sans source » ?

RECHERCHES WEB :
- réussite des passes par type → recherche/statistiques/04-passes-controles-choix.md
- premier contrôle → recherche/statistiques/04-passes-controles-choix.md
- choix du porteur → recherche/statistiques/04-passes-controles-choix.md
- choix défensifs → recherche/statistiques/04-passes-controles-choix.md

CE QUI RESTE : les passes sous pression, par zone et lobées, le premier contrôle et les choix défensifs demandent une source payante ou un fournisseur de données. Le CEO doit ajouter à la mémoire qu'aucune donnée publique lue ne chiffre le premier contrôle.

## 2026-12-15 : recherche comportements

### recherche-tactique

### Tour 1

FAIT : les 8 sujets traités (principe, comportement attendu du moteur, sources, fiabilité), avec 24 sources lues : FA, FIFA Training Centre, UEFA, Coaches' Voice, Spielverlagerung, Stats Perform. Index des recherches web mis à jour (2 lignes).
SUJETS TRAITÉS : 1 presseur, couvreur, équilibre (choix selon l'accès et l'angle) ; 2 compacité et lignes de passe ; 3 plusieurs menaces ; 4 sortir ou attendre ; 5 un-contre-un ; 6 tir sous pression et tirs contrés ; 7 ailier ; 8 appels de balle.
NON TROUVÉS : une règle de fédération sur qui sort quand deux défenseurs ont accès ; la priorité chiffrée entre coureur et receveur libre ; la part des tirs contrés sur un championnat entier ; la fréquence du choix dribbler ou passer. Michael Cox, Jonathan Wilson, YouTube, DFB, FFF : non lus (abonnement ou format).
LES 5 PRINCIPES LES PLUS CONTRAIRES AU MOTEUR (d'après les observations de Raphaël) :
1. Défenseur pas toujours le bon : le presseur est celui qui atteint le receveur au moment où il reçoit, en arrivant de biais pour fermer une passe, et seulement si un couvreur existe ; jamais le simple « plus proche » (Spielverlagerung, FA, FIFA).
2. Menaces multiples ignorées : seul contre deux, on recule en diagonale entre le porteur et le receveur, on priorise le ballon, on retarde ; un défenseur qui ne regarde que le ballon perd le coureur côté aveugle (FIFA, Coaches' Voice, Spielverlagerung).
3. Trop d'espace et de lignes ouvertes : un bloc court qui ferme l'axe, des défenseurs placés sur les lignes de passe (ombre de couverture) plutôt qu'à côté des attaquants, une ligne qui suit quand un joueur sort (Spielverlagerung, Coupe du monde 2022).
4. Trop peu de un-contre-un : l'attaquant isolé avec de l'espace tente le duel, et l'équipe renverse le jeu exprès pour isoler son ailier (Coaches' Voice, groupes d'étude de la FIFA, observateurs de l'UEFA).
5. Tirs attendus à 100 % sans contre : environ 65 % des tirs sont pris sous pression ; quand le passage est encombré, 42 % des tirs sont contrés (Stats Perform, première division anglaise 2018-19, 8 909 tirs).
FICHIERS : recherche/tactique/08-comportements-defense-attaque.md (créé) ; recherche/index-recherches-web.md (2 lignes).
NUMÉRO : la consigne disait 07, mais 07-anticiper-la-passe.md existe déjà ; j'ai pris 08.
COMMENT VÉRIFIER : ouvrir la fiche 08. Chaque sujet a 4 blocs (Principe, Ce que le moteur devrait faire, Sources et fiabilité) ; le tableau « Sources lues » donne les liens. La section « Comment Raphaël vérifie » liste 4 choses à regarder dans la visionneuse.
À VALIDER PAR RAPHAËL : (a) choisir le presseur selon l'accès et l'angle plutôt que la distance ; (b) un trait d'audace qui pèse sur les un-contre-un ; (c) un défenseur qui peut perdre un coureur côté aveugle selon sa lecture du jeu.
CE QUI RESTE : la part des tirs contrés par championnat, Cox, Wilson et les manuels DFB et FFF. Ce sont des sources fermées, ou des chiffres publiés seulement en image.
RECHERCHES WEB : comportements défensifs et offensifs selon coachs et analystes → recherche/tactique/08-comportements-defense-attaque.md

## 2026-12-21 : monde du jeu recherche

### recherche-cultures

FAIT : fiche sur la structure réelle des championnats, de la richesse, des cultures (étrangers, âge), des noms de clubs et des coupes continentales, avec repères pour le générateur. Plusieurs points restent « sans source » (voir fiche).
FICHIERS : /home/user/jeu-gestion-foot/recherche/monde/01-structure-championnats-et-clubs.md ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-21-monde-du-jeu-recherche/recherche-cultures.md
COMMENT VÉRIFIER : ouvrir la fiche ; on doit voir 5 tableaux sourcés (6 pays, richesse, cultures, noms, coupes) puis la section « Repères pour le générateur ». Chaque lien est cliquable.
À VALIDER PAR RAPHAËL : nombre de champions différents sur 20 saisons (3 à 7, source faible) ; choix des fourchettes de concentration de richesse (40 à 55 %) ; forme des petits pays (10 à 12 clubs).
CE QUI RESTE : places en 2e et 3e coupes par association, barrages et niveaux 3+ pour Espagne et Pays-Bas, population par pays, âge du premier match pro, styles de jeu et formation par pays, étude universitaire sur l'équilibre compétitif (page bloquée), rotation des clubs historiques : non établis. Sources majoritairement Wikipédia (secondaires) à recouper avant tout seuil. Deux contradictions signalées : Ligue 2 à 18 ou 20 clubs ; période du tableau de champions du blog de paris.
RECHERCHES WEB : structure des pyramides (Angleterre, Allemagne, France, Espagne, Pays-Bas, Islande) → recherche/monde/01-structure-championnats-et-clubs.md
RECHERCHES WEB : richesse et concentration (Deloitte 2026, UEFA ECFIL 2025, partage des droits TV anglais) → recherche/monde/01-structure-championnats-et-clubs.md
RECHERCHES WEB : joueurs étrangers et âge des effectifs (CIES 2019, 2024) → recherche/monde/01-structure-championnats-et-clubs.md
RECHERCHES WEB : conventions de noms de clubs ; places en ligue des champions et format → recherche/monde/01-structure-championnats-et-clubs.md

### recherche-cultures-noms

FAIT : contrôle PARTIEL de la règle M32 (pas de script dans cette séance). Des paires prénom+nom identiques à de vrais joueurs : « Tiago Teixeira », « Rafael Teixeira » ; « Zanetti » évoque une star. Lieux proches de vraies villes : Valetta, Hrodna, Zlatna, Novgrad, communes allemandes.
FICHIERS : /home/user/jeu-gestion-foot/recherche/monde/04-verification-des-noms.md (noms.json non modifié)
COMMENT VÉRIFIER : lire la fiche, section « À retirer » : racines « Teix », « Zan », « Hrod », « Dorn/Tann/Hohen », « Val »+« etta ».
À VALIDER PAR RAPHAËL : seuil de la règle M32 pour les noms de famille courants (Hartmann, Steinmann, Grayson) : je propose de ne retirer que les noms de stars et les paires exactes.
CE QUI RESTE : les 334 clubs un par un et les 30 paires joueurs ne sont pas faits ; les résultats web sont des titres, aucune page ouverte (liens = indices). Il faut un script qui sorte les noms distincts, puis une vérification par lots.
RECHERCHES WEB : vrais joueurs Teixeira, Zanetti, Steinmann, Hartmann, Grayson ; clubs Dornstadt, Hrodna, formes de noms de clubs → recherche/monde/04-verification-des-noms.md

### recherche-economie

FAIT : fiche sourcée sur l'échelle économique des clubs réels (écarts intra et inter divisions, salaires/classement, parts de revenus, stades, mobilité, formation) avec 7 repères pour le générateur et 7 points sans source.
FICHIERS : /home/user/jeu-gestion-foot/recherche/monde/03-richesse-des-clubs.md
COMMENT VÉRIFIER : ouvrir la fiche ; lire la section « Repères pour le générateur » (dans « Ce que ça implique pour le jeu ») ; chaque chiffre a un lien cliquable. Ex. D1 allemande 2024-25 : groupe haut/bas = 5,1x.
RECHERCHES WEB : échelle économique des clubs (écarts, revenus, salaires/classement, affluence, mobilité, formation) → recherche/monde/03-richesse-des-clubs.md
À VALIDER PAR RAPHAËL : le monde a-t-il un pays « égalitaire » (écart entre divisions 4 à 6x) et un pays « inégal » (8 à 11x) ? Le doc ne le tranche pas.
CE QUI RESTE : pas d'écart haut/bas en revenus pour Angleterre, Espagne, Italie, France ; rien sur France/Italie entre divisions ; rien sur affluence selon la ville en D1 ; inflation non traitée ; nombre de clubs par division (20, 22, 24) à vérifier ; la fiche dépasse un peu 100 lignes à cause des tableaux. Aucune donnée de la fiche ne donne de montants à reprendre : seuls les rapports servent (devises et années mélangées).

### recherche-statistiques

FAIT : fiche de population de joueurs pros écrite : effectif, âge, expatriés (CIES), taille, gauchers, académie, concentration du talent, 21 faits sourcés, repères en fourchettes, 10 points sans source.
FICHIERS : /home/user/jeu-gestion-foot/recherche/monde/02-population-de-joueurs.md ; ce rapport.
COMMENT VÉRIFIER : ouvrir la fiche ; tableau des faits avec liens, section « Repères pour le générateur » à la fin. Contrôle : effectif 25-26, âge de ligue 24,5-27,6, expatriés environ 42 %, gauchers 26-27 %.
À VALIDER PAR RAPHAËL : (1) répartition par poste d'un effectif (3 / 8-9 / 8 / 5-6 proposée, sans source) ; (2) forme de la distribution de niveau et nombre d'étoiles par millier (aucune source) : choix de conception ; (3) reproduire ou non le biais de gauchers (26 % en pro contre 12 % dans la population).
CE QUI RESTE : sans source, faute de publication trouvée : répartition des âges, taille défenseurs et attaquants pro, pied faible, polyvalence, écart de niveau entre divisions, part atteignant le plafond, corrélations entre attributs et profils de poste techniques et mentaux, internationaux. La part « éclot / stagne » n'a que le 4 % d'élite d'une étude espagnole. Les profils physiques par poste viennent de jeunes néerlandais (40 joueurs). Le preprint des gauchers n'est pas relu par des pairs. Hors périmètre : courbes d'âge, blessures.
Contradiction signalée : taille des gardiens 188,8 cm (CIES, large) contre 182,7 cm (Grèce, niveaux mêlés).
RECHERCHES WEB : population de joueurs pros (effectif, âge, expatriés, taille, gauchers, académie, Gini du talent, profils physiques par poste) → recherche/monde/02-population-de-joueurs.md
