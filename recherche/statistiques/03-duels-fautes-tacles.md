# À quoi ressemblent, dans une première division réelle, les duels, tacles, fautes, cartons et interceptions par match ?

RÉPONSE COURTE : par équipe et par match, sur les cinq grands championnats 2023-24 (Opta via FBref, une seule famille de fournisseur) : 15 à 17,7 tacles tentés, 9 à 10,5 tacles gagnés (environ 60 % des tentatives), 7,4 à 9,6 interceptions, 11 à 13 fautes commises, 2,0 à 2,4 jaunes, 0,08 à 0,12 rouge. Les fautes et les jaunes sont recoupés par une seconde source (Opta Analyst, Amisco, site de la ligue allemande) ; les tacles et interceptions ne le sont pas : à vérifier. Le total de duels ne peut pas être donné en un seul chiffre : de 86 à 189 par match selon la définition. Les duels aériens (24 à 31 par match, les deux équipes ensemble) sont mesurés par FBref et par le site de la ligue allemande, qui se contredisent de 20 % sur la Bundesliga.

ÉTABLI LE : 2026-12-11. Niveau de référence : première division (fixé le 2026-12-10). Ces chiffres incluent coups de pied arrêtés et pressing ; ce sont des couloirs, pas des cibles. Cette fiche ne fixe aucun seuil : c'est `design-equilibrage`. Elle complète `01-reperes-moteur-etapes-1-2.md` (même niveau de preuve ; ses sources R1 à R38 y sont décrites).

## 1. Tableau des repères (par équipe et par match)

Base : FBref, [stats diverses](https://aws.fbref.com/en/comps/Big5/2023-2024/misc/squads/2023-2024-Big-5-European-Leagues-Stats) et [actions défensives](https://aws.fbref.com/en/comps/Big5/2023-2024/defense/squads/2023-2024-Big-5-European-Leagues-Stats) (F1 et F2), 2023-24, 96 équipes, données créditées Opta. Les pages donnent les lignes par équipe (noms en image) : les sommes par championnat et les divisions par le nombre de matchs sont un calcul de la fiche, faits à partir d'une lecture par outil (somme des 20 ou 18 lignes puis division par 760 ou 612 matchs-équipes). Il faut les contrôler à la source avant d'en faire des seuils.

| Mesure | Prem. League | La Liga | Bundesliga | Serie A | Ligue 1 | Statut |
|---|---|---|---|---|---|---|
| Tacles tentés (Tkl) | 17,7 | 16,4 | 16,4 | 15,1 | 17,3 | à vérifier (une famille) |
| Tacles gagnés (TklW) | 10,4 | 10,0 | 9,8 | 9,0 | 10,5 | à vérifier |
| Part gagnée (TklW/Tkl) | 59 % | 61 % | 60 % | 60 % | 61 % | à vérifier |
| Interceptions | 8,3 | 7,7 | 8,6 | 7,4 | 9,6 | à vérifier |
| Fautes commises | 11,1 | 12,9 | 11,2 | 12,0 | 12,5 | recoupé (section 3) |
| Cartons jaunes | 2,18 | 2,40 | 2,07 | 2,15 | 1,95 | recoupé en partie |
| Cartons rouges (CrdR) | 0,08 | 0,12 | 0,09 | 0,09 | 0,12 | à vérifier |
| Duels aériens gagnés | 13,4 | 14,2 | 15,7 | 13,9 | 12,0 | voir section 2 |

Fourchette proposée (première division, par équipe et par match) : tacles tentés 15 à 18 ; tacles gagnés 9 à 10,5 ; interceptions 7 à 9,6 ; fautes 11 à 13 ; jaunes 2,0 à 2,4 ; rouges 0,08 à 0,12 (soit un rouge tous les 4 à 6 matchs, deux équipes ensemble). Pour la Chine (Amisco, 2012-2017) : 16,4 fautes et 2,0 jaunes par équipe, à l'extérieur de la fourchette pour les fautes (voir section 3).

Les tacles par équipe et par match ci-dessus se relisent par rapport aux tacles par joueur de la fiche 01 (Ligue des champions, Opta, 1,85 à 2,03 par joueur, soit environ 19 à 20 par équipe) : même famille Opta, ordre de grandeur compatible avec « tentés » (15 à 18), pas avec « gagnés ».

## 2. Duels

| Mesure | Chiffre | Source et définition | Statut |
|---|---|---|---|
| Duels aériens gagnés, par équipe | 12,0 à 15,7 (voir tableau) | FBref/Opta 2023-24, calcul de la fiche (F1) | à vérifier |
| Duels aériens, les deux équipes ensemble | 24 à 31 (Ligue 1 24,0 ; Prem. League 26,8 ; Serie A 27,8 ; La Liga 28,4 ; Bundesliga 31,3) | Calcul de la fiche : gagnés des deux équipes = total, un vainqueur par duel | à vérifier |
| Duels aériens, Bundesliga | environ 37 par match | Site de la ligue allemande, 11 443 gagnés sur 306 matchs ([page](https://www.bundesliga.com/en/bundesliga/stats/clubs/aerial-duels-won/2023-2024)), cité par la fiche 01 | **contredit FBref (31,3)**, écart de 20 % |
| Duels au total, Opta | environ 86 par match | Calcul de la fiche, mélange de deux cadres : 26,8 aériens (FBref, Prem. League 2023-24) divisés par 31 % (part des duels aériens « équitables » dans 114 063 duels, [Stats Perform](https://www.statsperform.com/insights/a-new-metric-for-evaluating-1v1-ability/), saisons 2015/16 à 2017/18, championnat non nommé) | à vérifier, fragile |
| Duels au sol, Opta | environ 43 par match (50 % des duels) | Même calcul | à vérifier, fragile |
| Duels au total, site de la ligue allemande | 189 par match | 57 810 duels gagnés sur 306 matchs, 2023-24 ([page](https://www.bundesliga.com/en/bundesliga/stats/clubs/duels-won/2023-2024)), si un vainqueur par duel | à vérifier, définition absente |
| Duels au total, Amisco (Chine) | 90 à 185 | Fiche 01 (R22) | à vérifier |
| Duels au total, Wyscout | environ 235 | Fiche 01 (R24, R25) | à vérifier |
| Part gagnée par équipe | 47,5 à 51,2 % (Opta, saison) ; 50 % par construction sur un match | Fiche 01 (R13) | à vérifier |
| Part gagnée en duels aériens, par équipe | de 47,3 % à 50,2 % dans les lignes lues ; autour de 48 à 50 % | FBref (F1), Amisco 47 à 48 % (R22) | à vérifier |

**Définitions du duel selon chaque source.**
- **Opta** : « A duel is a 50-50 contest between two players of opposing sides in the match » (R1) ; pour chaque duel gagné, il y a un duel perdu. Dans l'étude de Stats Perform, la famille « duel » contient trois parts : environ 50 % de duels au sol, 31 % de duels aériens, 19,9 % de fautes dans un un-contre-un. Les **fautes comptent donc comme des duels** dans cette définition, ce qui fait grimper le total.
- **Wyscout** : un défi entre deux joueurs pour contrôler, faire progresser ou dévier le ballon, avec quatre types ; un événement par joueur (R25).
- **Amisco** : seulement « ground duels » et « aerial duels », sans définition (R22).
- **Site de la ligue allemande** : aucune définition (R20).
- **FBref** : pour les duels, seul l'aérien (gagné/perdu) ; la page ne définit aucune colonne. Les colonnes tacle (Tkl, TklW) ne sont pas définies non plus sur cette page.

**Lecture pour le jeu.** Un duel au sens d'Opta (contest au sol ou aérien sans faute) pèse environ 70 par match, avec les fautes environ 86 (calcul de la fiche, fragile). Les 189 et 235 comptent d'autres choses (défis défensifs, récupérations, chaque joueur compté une fois). Le jeu doit dire quelle définition il retient avant de comparer. À proposer, À VALIDER PAR RAPHAËL : comparer le seul duel aérien (le plus net : 24 à 31 par match), et le duel au sol en part gagnée (proche de 50 %) plutôt qu'en nombre.

## 3. Fautes et cartons : le recoupement

- **Fautes par équipe et par match.** FBref/Opta 2023-24 : 11,1 à 12,9 (tableau). Opta (Premier League 2017-18, Weekly Post, [CIES](https://football-observatory.com/Foul-analysis-at-big-5-league-level-from-2219)) : 20,9 pour les deux équipes ensemble en Angleterre, 24,0 en Bundesliga, 26,4 en Ligue 1, 26,6 en Serie A, 27,0 en La Liga, saison non précisée (la page ne dit que « current season », le numéro de lettre date de 2018). Cela donne 10,5 à 13,5 par équipe : compatible avec FBref (2023-24). Opta Analyst, [La Liga 2022-23](https://theanalyst.com/2023/06/top-five-league-stats-goals-cards-time-wasting/) : 25,89 fautes par match (12,9 par équipe) : identique à FBref 2023-24. Site de la ligue allemande 2023-24 : 6 559 fautes sur 306 matchs, soit 10,7 par équipe, contre 11,2 pour FBref (écart de 5 %, deux fournisseurs possiblement indépendants, [page](https://www.bundesliga.com/jp/bundesliga/stats/clubs/fouls/2023-2024)). Amisco, Chine 2012-2017 : 16,4 ± 4,7 par équipe (R21, [PMC7249799](https://pmc.ncbi.nlm.nih.gov/articles/PMC7249799)). **Fourchette : 10,7 à 13 par équipe dans les grands championnats d'Europe ; la Chine est au-dessus (16,4).** Cela remplace « 13,5 à 17 » de la fiche 01 (fautes subies et championnat chinois mêlés).
- **Jaunes par équipe et par match.** FBref 2023-24 : 1,95 à 2,40 ; Opta Analyst, La Liga 2022-23 : 4,78 par match (2,4 par équipe, accord avec FBref : 4,80), Ligue 1 : 3,2 par match (1,6 par équipe, saison différente, FBref 2023-24 en donne 1,95) ; Amisco, Chine : 2,0 ± 1,3 (R21). Cartons totaux (jaunes et rouges) du site de la ligue allemande 2023-24 : 1 273 sur 306 matchs, soit 4,2 par match (page [cartons](https://www.bundesliga.com/jp/bundesliga/stats/clubs/cards/2023-2024), total non détaillé), contre FBref 3,95 (jaunes + rouges) : compatible. **Fourchette : 1,6 à 2,4 par équipe, soit 3,2 à 4,8 jaunes par match.**
- **Rouges.** FBref (CrdR, la page ne dit pas si les seconds jaunes y sont inclus) : 0,08 à 0,12 par équipe-match. Opta Analyst, Premier League : 30 rouges en 2022-23 (le plus bas depuis 1993-94), moyenne de 42 par saison depuis 2015-16 ([article](https://theanalyst.com/articles/new-premier-league-records-on-the-cards)) : 0,08 à 0,11 par équipe, cohérent avec FBref (PL 2023-24 : 58 sur la saison, 0,15 par match). La Liga 2022-23 : 137 (0,18 par match). **Ordre de grandeur : un rouge tous les 4 à 8 matchs.** Un seul fournisseur.

## 4. Ce qui varie

- D'un championnat à l'autre : les fautes passent de 11 (Angleterre, Allemagne) à 13 (Espagne) ; les tacles tentés de 15 (Italie) à 17,7 (Angleterre) ; les interceptions de 7,4 (Italie) à 9,6 (France). Ce sont des écarts de 10 à 30 %, plus forts que ceux des passes ou des tirs.
- D'une équipe à l'autre (Premier League 2023-24, lignes lues) : les fautes vont de 289 à 507 sur la saison, soit 7,6 à 13,3 par match ; les jaunes de 53 à 109 (1,4 à 2,9). Les écarts d'une équipe à l'autre sont donc de ±30 % autour de la moyenne.
- D'une saison à l'autre : les rouges de la Premier League ont varié de 30 à plus de 70 d'une saison à l'autre (Opta Analyst) ; les cartons sont sensibles aux consignes arbitrales.
- Les définitions : Opta compte un tacle « gagné » quand l'équipe garde le ballon ; la fiche 01 note que le tacle ne compte que le contact légal avec le ballon (R1).

## 5. Ce que ça implique pour le jeu

- **Tests concernés** (`NSO-C8` et `ETA5`, voir les fiches des tests dans `specs/moteur-de-match/`, non relues ici : consigne). Le moteur doit viser, par équipe et par match : un duel aérien gagné 48 à 52 % du temps ; 7 à 10 interceptions ; 15 à 18 tacles tentés (60 % gagnés) ; si les fautes sont détectées dès l'étape 2, 11 à 13.
- Un moteur sans faute ni arbitre ne peut pas comparer fautes et cartons : ce sont des repères pour plus tard.
- Aucun vrai nom n'est à garder dans le jeu : les clubs ne sont pas nommés dans le tableau.

## 6. Ce qu'on n'a pas pu établir

- Un total de duels unique : quatre définitions, de 70 à 235.
- Les tacles et interceptions par une seconde famille de fournisseur : aucune page lue ne donne de moyenne de championnat (une page StatMuse a un tableau de tacles par équipe, mais elle porte sur 2026-27 et son fournisseur n'est pas nommé : non retenue).
- La part de tacles qui finissent en faute.
- La définition exacte de Tkl, TklW, CrdR chez FBref. À noter : les lignes lues pour la Premier League et Serie A ont des duels aériens gagnés et perdus qui ne s'équilibrent pas (+46, +40), ce qui peut venir de l'outil de lecture, qui a résumé la page, ou de la source. Tout est à relire sur les pages.
- Les duels au sol sont connus seulement par une part de 50 % (une source).
