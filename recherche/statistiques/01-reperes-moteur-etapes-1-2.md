# À quels chiffres du football réel comparer un moteur limité aux étapes 1 et 2 ?

Moteur visé : placement par photos interpolées, passes et tirs (étape 1), duels et défense (étape 2). Sans appels, sans plan de pressing, sans coups de pied arrêtés, sans vrai gardien. Les buts sont hors mission.

RÉPONSE COURTE : après reprise, cinq indicateurs hors buts restent établis (deux fournisseurs de données indépendants, pages ouvertes et lues) et mesurables à ces étapes, mais chacun dans une seule de ses formes : le volume de passes en total par match (plus en taux par minute), le taux de passes réussies en moyenne de championnat (plus d'une équipe à l'autre, et avec une borne basse contestée), le volume de tirs, la part de tirs cadrés, la dispersion de la possession d'un match à l'autre (plus d'une saison à l'autre). Trois tiennent sans réserve de source : passes, passes réussies, tirs. Deux sont fragiles. La part de tirs cadrés se mesure bien sans gardien, par la seule géométrie du tir, mais sa comparaison au réel dépend des tirs contrés, dont la part est inconnue. La dispersion de la possession repose, pour son second fournisseur, sur un calcul de la fiche. Le compte est donc de cinq si ces deux-là sont admis, de quatre ou de trois sinon : sous cinq, la fiche de mission prévoit un retour au board. Un sixième, les fautes, est établi dans le réel mais sa présence aux étapes 1 et 2 n'est pas tranchée par le doc. Deux pistes citées au board ne tiennent pas en l'état : les duels (les fournisseurs ne comptent pas la même chose : de 85 à 235 par match selon la définition) et les passes longues (un seul fournisseur à définition claire). Tous les chiffres réels incluent des coups de pied arrêtés, du pressing et des appels que le moteur n'a pas encore : ce sont des couloirs de plausibilité, pas des cibles.

ÉTABLI LE : 2026-12-10

REPRISE LE : 2026-12-10, après la relecture du Directeur de la recherche et le rapport de la Qualité (`qualite/rapports/2026-12-10-verification-reperes-moteur.md`). Ce qui a changé : le compte (section 2) ; trois chiffres passés d'« établi » à « à vérifier » (passes par minute, passes réussies d'une équipe à l'autre, possession sur une saison) ; les duels aériens, qui ne sont plus dits « proches de l'établi » ; la fourchette des fautes (la borne 11 est retirée) ; la fourchette des tirs cadrés (la borne 32 % est retirée) ; les duels (« environ 90 par match » et « 85 à 95 » sont retirés) ; la source R21, complétée ; la source R20, qui ne compte plus comme fournisseur indépendant ; le tableau des effets tactiques (section 4) ; les repères de la section 5, tous en fourchettes.

Niveau de référence (hypothèse du Directeur de la recherche) : premières divisions professionnelles. Les écarts par niveau sont en section 3.

Cette fiche ne fixe aucun seuil du jeu : c'est le travail de `design-equilibrage` dans `specs/equilibrage/seuils.md` (fichier qui n'existe pas encore au 2026-12-10). Elle n'écrit pas la liste des tests : c'est la Conception.

## 1. Les faits

### Comment lire les sources

- **Règle de croisement.** Un indicateur est « établi » quand deux fournisseurs de données indépendants donnent des chiffres compatibles pour la même mesure, sur des pages ouvertes et lues. Deux sites qui republient le même fournisseur valent une seule source. Un chiffre qui n'a pas ces deux sources est « à vérifier », même s'il appartient à un indicateur établi sous une autre forme.
- **Les familles de fournisseurs rencontrées.** Opta (Stats Perform) : son site Opta Analyst, le site de la Premier League, WhoScored, FBref, et les études espagnoles qui passent par le système Mediacoach. Tout cela compte pour **un**. Fournisseurs indépendants d'Opta : les données officielles de la ligue allemande (DFL, Sportec Solutions) telles que l'étude R19 les nomme, Amisco, Gecasport, Wyscout, InStat, StatsBomb, l'UEFA.
- **Le cas du site de la ligue allemande (R20).** Ses pages ne nomment pas leur fournisseur et ne donnent aucune définition. Rien de ce qui a été lu ne prouve qu'elles sont indépendantes d'Opta. Elles ne comptent donc pour aucun croisement : tout chiffre qui ne repose que sur elles est « à vérifier ». L'étude R19, elle, nomme son fournisseur : elle compte.
- **Lecture par outil.** Chaque page a été ouverte le 2026-12-10 par un outil de consultation qui en rend le contenu, parfois depuis une copie enregistrée de la page. Les tableaux en image n'ont pas été lus. Chaque chiffre est à relire à la source avant de devenir un seuil.
- **Pages rouvertes à la reprise**, par le même outil : R1, R2, R7, R8, R9, R10, R15, R21 (et la page de son éditeur), R22, R23, et le tableau FBref de `recherche-tactique` sur son adresse miroir.
- **« Calcul de la fiche »** signale un chiffre que la source ne donne pas tel quel et que j'ai déduit par une opération simple, indiquée à côté.
- **« Raisonnement de la fiche »** signale une lecture de l'auteur qu'aucune source ne porte.

### Les sources lues

| Réf. | Source | Date de la source | Fournisseur des données | Cadre |
|---|---|---|---|---|
| R1 | Opta Analyst, [« Opta football stats definitions »](https://theanalyst.com/articles/opta-football-stats-definitions) | 23 juillet 2024 | Opta | Définitions |
| R2 | Opta Analyst pour premierleague.com, [« Long balls, long throws: Is Premier League becoming more direct? »](https://www.premierleague.com/en/news/4426039/opta-analyst-on-long-balls-long-throws-key-tactical-trends-spotted-in-2025-26-season) | 24 septembre 2025 | Opta | Premier League, 2016/17 à 2024/25 (380 matchs par saison) et 50 premiers matchs de 2025/26 |
| R3 | premierleague.com, [« What are the biggest trends from 2025/26 so far? »](https://www.premierleague.com/en/news/4461793/what-are-the-biggest-trends-from-202526-so-far) | 13 novembre 2025 | Non nommé sur la page ; chiffres cohérents avec R2 | Premier League, 2003/04 à 2024/25 et 110 premiers matchs de 2025/26 |
| R4 | Opta Analyst, [article sur les longs ballons](https://theanalyst.com/articles/premier-league-long-balls-pressing-errors-stats) | 14 juin 2025 | Opta | Premier League, 2006-07 à 2024-25 |
| R5 | Opta Analyst, [« How does the style of football change as you journey down the English Football League? »](https://theanalyst.com/eu/2023/06/how-does-the-style-of-football-change-as-you-journey-down-the-english-football-league/) | 21 juin 2023 | Opta | Quatre divisions professionnelles anglaises, depuis 2020-21 |
| R6 | Opta Analyst, [« Premier League 2024-25 shot data »](https://theanalyst.com/articles/premier-league-2024-25-shot-data) | 31 mars 2025 | Opta | Premier League 2024-25, saison en cours |
| R7 | Opta Analyst, [« The numbers behind the Premier League goal explosion »](https://theanalyst.com/articles/numbers-behind-premier-league-goal-explosion) | 29 mars 2024 | Opta | Premier League, 2003-04 à 2023-24 (283 matchs joués en 2023-24) |
| R8 | Opta Analyst, [« Ball in play: are we seeing less football? »](https://theanalyst.com/articles/premier-league-ball-in-play-are-we-seeing-less-football-2025-26) | 13 octobre 2025 | Opta | Premier League, 2021-22 à 2024-25 et 70 premiers matchs de 2025-26 |
| R9 | Opta Analyst, [« Analysing Premier League playing styles 2024-25 »](https://theanalyst.com/articles/analysing-premier-league-playing-styles-2024-25) | 15 avril 2025 | Opta | Premier League 2024-25, saison en cours |
| R10 | Opta Analyst, [comparaison de deux styles de Premier League](https://theanalyst.com/articles/nottingham-forest-vs-man-city-premier-league-playing-styles) | 7 mars 2025 | Opta | Premier League 2024-25, saison en cours |
| R11 | Stats Perform, [« Shots, Pressure, Clarity and the Premier League »](https://www.statsperform.com/resource/shots-pressure-clarity-and-the-premier-league) | Non datée (vers 2019) | Opta | Premier League, une saison non nommée, 9 328 tirs |
| R12 | Opta Analyst, [« Definitive guide to dribblers stats »](https://theanalyst.com/articles/definitive-guide-to-dribblers-stats) | 21 novembre 2023 | Opta | Cinq grands championnats, août 2012 à juin 2023 |
| R13 | Opta Analyst pour premierleague.com, [analyse des duels d'une équipe](https://www.premierleague.com/news/4271621) | 20 mars 2025 | Opta | Premier League 2024-25 et quelques matchs isolés |
| R14 | premierleague.com, [« Season trends: Headers rise despite fewer crosses »](https://www.premierleague.com/news/4029745) | 30 mai 2024 | Non nommé sur la page | Premier League, 2003/04 et 2023/24 |
| R15 | Yi et collègues, [Frontiers in Psychology 10:2738](https://pmc.ncbi.nlm.nih.gov/articles/PMC6908525) | 6 décembre 2019 | Opta (par WhoScored) | Ligue des champions 2009/10 à 2017/18, 1 125 matchs, 9 799 observations de joueurs de champ ayant joué tout le match |
| R16 | Errekagorri et collègues, [Biology of Sport 39(2)](https://pmc.ncbi.nlm.nih.gov/articles/PMC8919887) | 21 avril 2021 | Opta pour les événements, TRACAB pour les positions | Première division espagnole, 2011-12 à 2018-19, 5 518 observations équipe-match |
| R17 | González-Rodenas et collègues, [Biology of Sport 41(2)](https://pmc.ncbi.nlm.nih.gov/articles/PMC10955746) | 10 juin 2023 (en ligne) | Opta (par Mediacoach) | Première division espagnole, 2008/09 à 2020/21, 4 940 matchs |
| R18 | González-Rodenas et collègues, [PLoS ONE 18(10)](https://pmc.ncbi.nlm.nih.gov/articles/PMC10588845) | 20 octobre 2023 | Opta (par Mediacoach) | Mêmes données que R17 |
| R19 | Anzer et Bauer, [« Expected passes »](https://link.springer.com/article/10.1007/s10618-021-00810-3), Data Mining and Knowledge Discovery 36 | 2022 | Données officielles de la ligue allemande (DFL, Sportec Solutions), positions TRACAB | Bundesliga, 2017/18 à 2019/20, 918 matchs, 840 386 passes |
| R20 | bundesliga.com, statistiques des clubs 2023-24 : [possession](https://www.bundesliga.com/en/bundesliga/stats/clubs/ball-possession/2023-2024), [passes](https://www.bundesliga.com/jp/bundesliga/stats/clubs/passes/2023-2024), [duels gagnés](https://www.bundesliga.com/en/bundesliga/stats/clubs/duels-won/2023-2024), [duels aériens gagnés](https://www.bundesliga.com/en/bundesliga/stats/clubs/aerial-duels-won/2023-2024), [centres](https://www.bundesliga.com/en/bundesliga/stats/clubs/crosses/2023-2024), [vue d'ensemble](https://www.bundesliga.com/en/bundesliga/stats/clubs/goals/2023-2024) | Saison 2023-24 | Site officiel de la ligue allemande ; le fournisseur n'est pas nommé sur la page. **Indépendance d'Opta non démontrée : source non comptée dans les croisements** | Bundesliga 2023-24, 18 clubs, 306 matchs. Aucune définition sur les pages |
| R21 | Zhou, Gómez et Lorenzo, « The evolution of physical and technical performance parameters in the Chinese Soccer Super League », Biology of Sport 37(2), p. 139-145. Texte lu sur [PMC7249799](https://pmc.ncbi.nlm.nih.gov/articles/PMC7249799) ; cette copie ne rend ni le titre, ni les auteurs, ni la date, relevés à la reprise sur [la page de l'éditeur](https://www.termedia.pl/The-evolution-of-physical-and-technical-performance-parameters-in-the-Chinese-Soccer-Super-League,78,39891,0,1.html). Le rapprochement des deux pages repose sur leur cadre identique (1 429 matchs, 2012 à 2017, système Amisco Pro) : la page de l'éditeur n'affiche pas l'identifiant PMC | 11 février 2020 (mise en ligne) | Amisco | Première division chinoise, 2012 à 2017, 1 429 matchs sur 1 440, 2 858 observations équipe-match |
| R22 | Liu et collègues, [Frontiers in Psychology 12:722200](https://pmc.ncbi.nlm.nih.gov/articles/PMC8511401) | 29 septembre 2021 | Amisco | Première division chinoise 2018, 240 matchs, 480 observations équipe-match rangées en deux groupes par classification automatique : 229 à forte possession, 251 à faible possession |
| R23 | Lago-Peñas et collègues, [Journal of Sports Science and Medicine 9(2)](https://pmc.ncbi.nlm.nih.gov/articles/PMC3761743) | 1er juin 2010 | Gecasport | Première division espagnole 2008-09, 380 matchs |
| R24 | Pappalardo et collègues, [Scientific Data 6:236](https://pmc.ncbi.nlm.nih.gov/articles/PMC6817871) | 28 octobre 2019 | Wyscout | Cinq grands championnats 2017/18, Coupe du monde 2018, Euro 2016 : 1 941 matchs, 3 251 294 événements |
| R25 | Wyscout, [glossaire, entrée « duel »](https://dataglossary.wyscout.com/duel/) | Non datée | Wyscout | Définition |
| R26 | CIES, Observatoire du football, [Rapport mensuel n° 28](https://football-observatory.com/IMG/sites/mr/mr28/en/) | Octobre 2017 | InStat | 35 championnats européens, 1er septembre 2015 au 31 août 2017, 19 544 matchs |
| R27 | CIES, [« Ball masters worldwide »](https://football-observatory.com/Ball-masters-worldwide-PSG-shows-the-way), lettre hebdomadaire n° 347 | 2021 (d'après l'adresse) | InStat | 36 championnats, saison en cours |
| R28 | CIES, [« Length of passes: the best like it short »](https://football-observatory.com/Length-of-passes-the-best-like-it-short), lettre n° 263 | 2018 (d'après l'adresse) | InStat | 35 championnats européens |
| R29 | CIES, [lettre n° 269](https://football-observatory.com/IMG/sites/b5wp/2019/wp269/en/) et [« Ball possession: Celtic heads the rankings »](https://football-observatory.com/Ball-possession-Celtic-heads-the-rankings) | 30 septembre 2019 ; seconde page non datée | InStat | 35 championnats européens |
| R30 | Carstens et collègues, [arXiv:2506.22119](https://arxiv.org/html/2506.22119v1) | 27 juin 2025 | StatsBomb | Dix championnats (cinq masculins, cinq féminins), 2020 à 2025, 13 067 matchs |
| R31 | Hudl, [« How Football Is Changing »](https://www.hudl.com/blog/how-football-is-changing) | 16 avril 2024 | StatsBomb (non nommé explicitement) | Cinq grands championnats, 2015/16 à 2023 |
| R32 | StatsBomb, [« Pass Height And Pass Footedness »](https://blogarchive.statsbomb.com/news/statsbomb-data-case-studies-passing-height-and-passing-footedness/) | 24 février 2021 | StatsBomb | Cinq grands championnats, saison non précisée |
| R33 | StatsBomb (blog), [« Creeping Forward: Improving Shot Location »](https://blogarchive.statsbomb.com/articles/soccer/creeping-forward-improving-shot-location/) | 29 mai 2017 | Non indiqué | Premier League, 2012/13 à 2016/17 |
| R34 | Driblab, [évolution de la distance des tirs](https://www.driblab.com/blog/how-are-the-shots-in-the-big-leagues-evolution-of-distance-and-xg-per-shot) | 18 mars 2019 | Non indiqué | Cinq grands championnats depuis 2014/15 |
| R35 | UEFA, [« The season in numbers »](https://www.uefa.com/uefachampionsleague/news/028d-1af49188a702-0b0a793b60e6-1000--the-season-in-numbers/) | 1er juin 2024 | UEFA | Ligue des champions 2023-24 |
| R36 | PFF, [dribbles en Premier League](https://pff.com/news/premier-league-dribbling-in-the-premier-league-attempts-completion-rate-and-who-defends-the-best) | Non datée | PFF | Premier League 2022/23. Lue, non utilisée dans cette fiche |
| R37 | CIES, [lettre n° 320](https://football-observatory.com/IMG/sites/b5wp/2020/wp320/en/) | 11 janvier 2021 | Non nommé sur la page | Cinq grands championnats 2020/21 |
| R38 | CIES, [« Long balls: Leicester 1st in England and 3rd in Europe »](https://football-observatory.com/Long-balls-Leicester-1st-in-England-and-3rd-in) | Non datée | Non nommé sur la page | 98 clubs des cinq grands championnats |

### Le dénominateur : le temps de jeu effectif

Il ne compte pas parmi les indicateurs du moteur (il dépend des arrêts de jeu et des remises en jeu, absents avant l'étape 6), mais il sert à transformer les totaux par match en taux.

- Premier League (Opta), ballon en jeu par match : 54 min 45 s en 2021-22, 54 min 49 s en 2022-23, 58 min 11 s en 2023-24, 56 min 59 s en 2024-25, 55 min 00 s sur les 70 premiers matchs de 2025-26 (R8). Un article antérieur donne 58 min 25 s pour 2023-24 sur 283 matchs (R7).
- En part du match : 55,7 % en 2022-23, la part la plus basse des dix dernières saisons complètes selon l'article, et 54,7 % sur les 70 premiers matchs de 2025-26 (R8).
- Durée totale d'un match : 101 min 36 s en 2023-24, 99 min 44 s en 2024-25, 100 min 35 s en 2025-26. L'article ne la donne pas pour 2022-23 (R8). La première version de cette fiche rapprochait à tort les 55,7 % de 2022-23 de ces durées, qui sont celles des saisons suivantes. Les 55,7 % supposent un match d'environ 98 min 25 s en 2022-23 (calcul de la fiche : 54 min 49 s divisé par 0,557). Vérification sur 2025-26 : 55 min 00 s sur 100 min 35 s font bien 54,7 %.
- 35 championnats européens (InStat), 2015 à 2017, 19 544 matchs : de 51,5 % à 59,6 % selon le championnat, 55,6 % en moyenne (R26).
- **Établi** (deux fournisseurs) : le ballon est en jeu 52 à 60 % du temps, soit environ 55 à 58 minutes.

### Indicateur 1. Le volume de passes

- **Définitions.** Opta : « The attempted delivery of the ball from one player to another player on the same team » ; « Crosses, keeper throws, and throw-ins do not count as a pass » (R1). Ligue allemande : « the attempt to switch ball control from one player to a teammate », touches exclues dans l'étude citée (R19). Amisco : « An intentionally played ball from one player to another » (R21).
- **Par match, les deux équipes ensemble.**
  - Premier League (Opta), 380 matchs par saison : 881,7 (2016/17), 906,4 (2017/18), 917,5 (2018/19), 915,2 (2019/20), 945,2 (2020/21), 907,3 (2021/22), 905,7 (2022/23), 941,0 (2023/24), 893,5 (2024/25) ; 849,1 sur les 50 premiers matchs de 2025/26 (R2).
  - Bundesliga (données officielles), 918 matchs, 2017/18 à 2019/20 : 915 par match, touches exclues (R19).
  - Cinq grands championnats 2017/18 et deux tournois (Wyscout), 1 941 matchs : 1 682 ± 101 événements par match, dont environ 50 % de passes, soit environ 840 (calcul de la fiche : 1 682 × 0,50) (R24).
- **Par équipe et par match.**
  - Première division espagnole (Opta), 2011-12 à 2018-19 : 460 à 484 selon la saison, écart-type de 111 à 128 (R16).
  - Première division chinoise (Amisco), 2012 à 2017 : 369 ± 94, de 357 à 387 selon la saison, écart-type de 90 à 101 (R21).
  - 36 championnats (InStat), 2021 : de 336 à 738 selon l'équipe (R27).
  - Cinq championnats masculins (StatsBomb), 2020 à 2025 : environ 550 passes réussies pour les équipes de tête, 450 pour le milieu de tableau, 400 pour le bas (R30).
  - Premier League 2024-25 (Opta) : de 263,5 à 540,3 passes réussies selon l'équipe (R10).
- **En taux.**
  - Premier League (Opta), calcul de la fiche, passes de R2 divisées par le temps de jeu effectif de R8 : 907,3 sur 54 min 45 s, soit 16,6 par minute en 2021/22 ; 905,7 sur 54 min 49 s, soit 16,5 en 2022/23 ; 941,0 sur 58 min 11 s, soit 16,2 en 2023/24 ; 893,5 sur 56 min 59 s, soit 15,7 en 2024/25. Un seul fournisseur.
  - Mesure voisine, autre fournisseur : sur 35 championnats (InStat), 2015 à 2017, les cinq grands championnats ont les cinq valeurs les plus hautes de passes par minute de possession, maximum 18,2 en Bundesliga (R26). Ce n'est pas la même mesure, et les valeurs par championnat sont dans des images non lues.
- **Fourchettes, premières divisions.**
  - **Établi :** 850 à 950 passes par match, touches non comptées, dans les deux championnats où deux fournisseurs indépendants se recoupent (Angleterre, Allemagne). Cela fait 425 à 475 par équipe en moyenne (calcul de la fiche : la moitié).
  - Autour de cette fourchette, un fournisseur chacun : l'Espagne est au bord haut (460 à 484 par équipe, Opta) ; la Chine est nettement dessous (369 par équipe, soit 738 par match, Amisco). La formule « 370 à 480 par équipe » de la première version est retirée : elle mêlait ces deux championnats et contredisait le total par match.
  - **À vérifier :** 15,7 à 16,6 passes par minute de jeu effectif (un seul fournisseur, par calcul). L'ancienne borne haute de 18 venait d'une autre mesure et d'un autre fournisseur : retirée.
  - **À vérifier :** de 336 à 738 par équipe d'une équipe à l'autre (InStat seul, 36 championnats mêlés).
- **Classement : établi pour le total par match** (Opta et ligue allemande par R19 ; Wyscout et Amisco en appui). **À vérifier pour le taux par minute de jeu effectif et pour l'écart entre équipes.**

### Indicateur 2. Le taux de passes réussies

- **Définitions.** Opta : « A completed pass is a pass that goes to a teammate directly without a touch from an opposition player » (R1). Amisco : « Successful passes as a proportion of the total passes » (R21, R22). Ligue allemande : pas de définition lue ; l'étude R19 suppose réussie une passe qui a un receveur ; le site officiel publie un taux « from open play », donc hors coups de pied arrêtés (R20).
- **Moyenne d'un championnat.**
  - Premier League (Opta) : 78,9 % (2016/17), 78,8 % (2017/18), 79,6 %, 80,0 %, 81,5 %, 80,7 %, 81,3 %, 82,9 % (2023/24), 83,7 % (2024/25) ; 82,6 % sur les 50 premiers matchs de 2025/26 (R2).
  - Bundesliga (données officielles), 2017/18 à 2019/20, 840 386 passes, touches exclues : 85,2 % (R19).
  - Première division chinoise (Amisco), 2012 à 2017 : 78,9 ± 5,8 %, de 77,3 à 79,8 % selon la saison (R21).
  - 35 championnats (InStat), 2015 à 2017 : maximum 82,4 % (Serie A) ; les cinq grands championnats sont dans les sept premiers ; Portugal et Ukraine sont les seuls pays du top dix de l'UEFA sous 80 % (R26).
  - Cinq grands championnats (StatsBomb) : en 2015/16, 77 % était un peu au-dessus de la moyenne ; aujourd'hui, 77 % place une équipe dans le quart le plus bas (R31).
- **D'une équipe à l'autre, sur une saison.**
  - Bundesliga 2023-24, jeu ouvert seulement : de 74,2 % à 89,8 % ; moyenne simple des 18 clubs 82,9 % (calcul de la fiche) (R20, source non comptée : fournisseur non nommé, aucune définition).
  - 36 championnats (InStat), 2021 : de 66,1 % à 92,6 %, tous championnats mêlés (R27).
  - Ligue des champions 2023-24 (UEFA) : maximum 93,6 % (R35).
- **D'un match à l'autre.** Première division chinoise 2018 (Amisco) : 81,8 ± 4,3 % pour les 229 observations équipe-match du groupe à forte possession, 75,0 ± 6,1 % pour les 251 du groupe à faible possession (R22). Ces groupes viennent d'une classification automatique sur la possession : ce ne sont pas « les deux équipes d'un même match ».
- **Passes vers l'avant** (une seule source) : 124,7 sur 369 passes, réussies à 63,4 ± 8,5 % (Amisco, R21). À vérifier.
- **Les sources se contredisent sur le bas de la fourchette.** Deux études espagnoles (Opta par Mediacoach) donnent 72,1 % en 2008/09 et 76,9 % en 2020/21 (R17), plus bas que les autres chiffres Opta de la même époque ; la définition employée n'a pas été élucidée. StatsBomb place aussi la moyenne de 2015/16 un peu sous 77 % (R31).
- **Aucun de ces taux n'est « en jeu ouvert »,** sauf celui de R20 : chaque fournisseur compte les passes selon sa définition, et aucun autre ne dit s'il inclut les six mètres et les coups francs.
- **Fourchettes, premières divisions.**
  - **Établi :** 77 à 86 % en moyenne de championnat, sur les saisons 2012 à 2025 (Opta, ligue allemande par R19, Amisco, InStat). **Borne basse contestée :** si l'étude R17 a raison, elle descend à 72 %.
  - **À vérifier :** 74 à 90 % d'une équipe à l'autre dans un grand championnat. Une seule source, non comptée (R20).
- **Classement : établi pour la moyenne de championnat, borne basse contestée. À vérifier pour l'écart entre équipes.**

### Indicateur 3. Le volume de tirs

- **Définition.** Amisco : « An attempt to score a goal, made with any (legal) part of the body, either on or off target » (R21, R22) ; même formule chez Opta par WhoScored (R15). La page de définitions d'Opta ne définit pas le tir seul (R1). Gecasport : pas de définition dans l'étude (R23).
- **Par match, les deux équipes ensemble.**
  - Premier League (Opta) : 25,0 en moyenne depuis 2020-21 (R5) ; 25,7 en 2021-22, 25,3 en 2022-23, 27,2 en 2023-24 sur 283 matchs, 27,8 en 2012-13 (R7).
  - Bundesliga (données officielles), 2017/18 à 2019/20 : 23 (R19).
  - Wyscout : environ 1,5 % de 1 682 événements, soit environ 25 (calcul de la fiche) (R24).
- **Par équipe et par match.**
  - Première division chinoise (Amisco), 2012 à 2017 : 12,5 ± 4,9, de 12,2 à 13,1 selon la saison, écart-type de 4,7 à 5,2 (R21).
  - Première division espagnole 2008-09 (Gecasport) : 14,4 ± 5,1 pour les vainqueurs, 13,6 ± 5,2 pour les nuls, 11,9 ± 4,8 pour les perdants (R23).
  - Première division espagnole (Opta), 2011-12 à 2018-19 : 11,9 à 13,2, écart-type de 4,7 à 5,4 (R16).
- **Jeu ouvert et coups de pied arrêtés.**
  - Premier League (Opta), une saison non nommée, source non datée : 9 328 tirs, dont 8 909 hors penalties et coups francs directs. Les tirs directs sur coup de pied arrêté font donc 4,5 % du total (calcul de la fiche) (R11). À vérifier.
  - Divisions anglaises (Opta), depuis 2020-21 : les « set-piece shots » font 6,5 % des tirs en Premier League et près de 8 % dans les trois divisions inférieures (R5). L'article ne dit pas si cela inclut les tirs qui suivent un corner.
  - La part des tirs qui suivent un corner, un coup franc indirect ou une touche n'a pas été trouvée à l'échelle d'un championnat. Seul repère : 21 % des tirs pour les deux équipes de Premier League 2024-25 qui en dépendent le plus (R6).
- **En taux** (calculs de la fiche).
  - Tirs pour 100 passes : 2,5 en Bundesliga (23 sur 915, R19). En Premier League (R7 sur R2) : 25,7 sur 907,3, soit 2,8 en 2021/22 ; 25,3 sur 905,7, soit 2,8 en 2022/23 ; 27,2 sur 941,0, soit 2,9 en 2023/24. En Espagne (R16) : 2,5 à 2,9, calculé sur les bornes (11,9 sur 484 et 13,2 sur 460), le détail par saison n'étant pas recopié ici. En Chine : 3,4 (12,5 sur 369, R21). Soit un tir toutes les 30 à 40 passes.
  - Tirs par minute de jeu effectif : 0,46 à 0,47 en Premier League (R7 sur R8 : 25,7 sur 54 min 45 s, 25,3 sur 54 min 49 s, 27,2 sur 58 min 11 s). Un seul fournisseur : à vérifier.
- **Fourchettes, premières divisions.**
  - **Établi :** 23 à 28 tirs par match, coups de pied arrêtés compris ; 11,5 à 14 par équipe.
  - **Établi :** écart-type de 4,7 à 5,4 tirs par équipe d'un match à l'autre (Opta, Amisco, Gecasport).
  - **Établi par calcul à l'intérieur de trois fournisseurs :** 2,5 à 3,4 tirs pour 100 passes.
- **Classement : établi** (Opta, ligue allemande par R19, Amisco, Gecasport). La part hors coups de pied arrêtés n'est établie pour aucune sorte de tir.

### Indicateur 4. La part de tirs cadrés

- **Définitions.**
  - Amisco : « An attempt to score a goal, which required intervention to stop the ball going in » (R21, R22).
  - Opta : « A deliberate attempt to score that is on target. Includes all goals being scored and shots on target saved by the goalkeeper. » Le tir contré est compté à part : « An attempt on target that is blocked by an outfield player, where other defenders or a goalkeeper are behind the 'blocker'. » Exception : « Clearances off the line by an opposition player (last-line blocks) are classified as a shot on target ». Un tir sur le poteau ou la barre est non cadré, sauf s'il entre (R1).
  - Opta par WhoScored : « an attempt to goal which required intervention to stop it going in or resulted in a goal/shot… » (R15 ; la fin de la définition est tronquée par l'outil).
  - Gecasport : « Effectiveness = Shots on goal × 100 / Total shots » ; « shots on goal » n'est pas défini dans l'étude (R23).
- **Faits.**
  - Première division chinoise (Amisco), 2012 à 2017 : 4,8 tirs cadrés sur 12,5, soit 38 % ; de 35 à 41 % selon la saison (calcul de la fiche : 4,3 sur 12,2 en 2012, 5,2 sur 12,7 en 2013) (R21). En 2018 : 37 % (5,39 sur 14,63) et 39 % (4,43 sur 11,44) selon le groupe (calcul de la fiche) (R22).
  - Première division espagnole 2008-09 (Gecasport) : 46,2 ± 15,7 % pour les vainqueurs, 37,5 ± 15,4 % pour les nuls, 37,6 ± 31,3 % pour les perdants, d'après le tableau de l'étude. Le texte de la même étude donne 35,57 % pour les perdants : **l'étude se contredit sur ce chiffre.** Le rapport des moyennes donne 46 % (6,6 sur 14,4), 37,5 % (5,1 sur 13,6) et 35 % (4,2 sur 11,9) (calcul de la fiche) (R23).
  - Premier League 2024-25 (Opta) : 42 % pour la meilleure équipe, 39,4 % pour la deuxième, 37,2 % pour la quatrième ; la moyenne du championnat est donc plus basse (R6).
  - Ligue des champions (Opta), par joueur de champ ayant joué tout le match : 0,30 à 0,38 tir cadré pour 0,92 à 1,19 tir, soit 32 à 33 % (calcul de la fiche) (R15). C'est un rapport par joueur, pas par équipe : il ne compte ni les remplaçants ni les joueurs remplacés. **Il ne sert plus de borne.**
- **Fourchette :** 35 à 41 % des tirs en moyenne de championnat (Amisco par saison ; Gecasport hors vainqueurs). Les équipes qui gagnent ou dominent montent à 42 à 46 % (Opta pour la meilleure équipe, Gecasport pour les vainqueurs). La borne basse de 32 % de la première version est retirée.
- **Se mesure-t-elle sans gardien ? Oui, par la seule géométrie du tir.** Les définitions lues classent un tir d'après l'endroit où va le ballon, pas d'après celui qui l'arrête : est cadré le tir qui entre ou qui serait entré si personne n'était intervenu. Dans un moteur, cela se lit sur la trajectoire : le tir est cadré si, une fois l'erreur d'exécution appliquée, le ballon franchit la ligne de but entre les poteaux et sous la barre, et si aucun joueur de champ ne l'a contré avant. Aucun gardien, même provisoire, n'est nécessaire pour ce classement. Ce que le gardien décide, c'est si un tir cadré devient un but : cela reste hors mission.
- **Ce qui limite la comparaison au réel** (raisonnement de la fiche, sauf mention) :
  - Les tirs contrés sortent des tirs cadrés chez Opta (R1). Leur part dans le réel est inconnue (aucune source lue), et dans le moteur elle dépend de la défense de l'étape 2. Amisco et Gecasport ne disent pas comment ils les classent.
  - Un tireur réel vise loin d'un gardien. Un moteur dont les tireurs ne tiennent compte d'aucun gardien cadrera sans doute davantage.
- **Classement : établi** (Amisco, Gecasport ; Opta en appui partiel). **Mesurable aux étapes 1 et 2 par la géométrie du tir ; comparaison au réel fragile.**

### Indicateur 5. La dispersion de la possession

La moyenne vaut 50 % par construction. Le repère est l'écart entre équipes et entre matchs (hypothèse du Directeur de la recherche).

- **Définitions : elles diffèrent.** InStat : part du temps de jeu effectif (R29). Amisco : « The duration from a player taking over the ball as a proportion of total duration when the ball was in play » (R22). Études espagnoles : part du temps de match pendant laquelle l'équipe a le ballon (R18). Gecasport : pas de définition dans l'étude (R23). La page de définitions d'Opta n'explique pas le calcul du pourcentage (R1). Le site de la ligue allemande ne donne pas de définition (R20).
- **Moyenne d'une équipe sur une saison.**
  - Premier League 2024-25 (Opta) : de 39,7 % à 60,6 % début mars 2025 (R10) ; 39,6 % pour l'équipe la plus basse à la mi-avril (R9). Les deux articles n'ont pas la même date : l'écart d'un dixième vient de là.
  - Bundesliga 2023-24 (site officiel) : de 43 % à 59 %. Quatre clubs sur dix-huit à 57 % ou plus, quatre à 45 % ou moins ; écart-type d'environ 5 points entre clubs (calcul de la fiche) (R20, source non comptée).
  - Extrêmes : 70,8 % pour l'équipe la plus dominante de 35 championnats européens, dans un championnat très déséquilibré (InStat, R29) ; 68,1 % pour la meilleure équipe de la Ligue des champions 2023-24 (UEFA, R35).
- **D'un match à l'autre.**
  - Première division espagnole 2008-09 (Gecasport) : 50,6 ± 8,4 % pour les vainqueurs, 50,0 ± 8,2 % pour les nuls, 49,2 ± 7,9 % pour les perdants (R23).
  - Première division chinoise 2018 (Amisco) : 56,5 ± 4,2 % pour les 229 observations du groupe à forte possession (de 51 à 69 %), 44,0 ± 4,4 % pour les 251 du groupe à faible possession (R22, relue à la reprise). Ces deux groupes ne sont pas les deux équipes d'un même match : leurs moyennes n'ont pas à faire 100 à elles deux, et elles font 100,5. La moyenne des 480 observations fait bien 50,0 % (calcul de la fiche : 229 × 56,53 plus 251 × 43,98, divisé par 480).
  - Écart-type des 480 observations : environ 7,6 points (calcul de la fiche : racine carrée de la variance à l'intérieur des groupes, 18,8, plus la variance entre les groupes, 39,3). L'étude ne donne pas ce chiffre elle-même.
  - Records sur un match : 78,7 % (InStat, 2019, R29) ; 18,3 % pour une équipe qui a gagné (Opta, 2023, R10).
- **Fourchettes.**
  - **Établi, avec un second chiffre obtenu par calcul :** d'un match à l'autre, écart-type de 7,5 à 8,5 points autour de 50 % (Gecasport lu : 7,9 à 8,4 ; Amisco calculé : 7,6). Le « partage typique 56 contre 44 » de la première version est retiré : il lisait à tort les deux groupes comme les deux équipes d'un match.
  - **À vérifier :** sur une saison, de 40 à 61 % entre les équipes extrêmes d'un grand championnat. Un seul fournisseur compté (Opta) ; la seconde source (R20) ne compte pas.
  - **À vérifier :** 68 à 71 % pour une équipe hégémonique. Deux chiffres, mais dans deux cadres différents.
- **Classement : établi d'un match à l'autre** (Gecasport ; Amisco par calcul). **À vérifier d'une saison à l'autre.** À l'échelle d'une saison, la mesure exige de toute façon des équipes de forces inégales.

### Indicateur 6. Les fautes

- **Définition.** Amisco : « Any infringement that is penalised as foul play by a referee » (R21) ; même formule chez Opta par WhoScored (R15).
- **Par équipe et par match.**
  - Première division espagnole (Opta), 2011-12 à 2018-19 : 13,5 à 14,7 fautes subies, écart-type de 4,0 à 4,7 (R16).
  - Première division chinoise (Amisco) : 16,4 ± 4,7 de 2012 à 2017, de 15,6 à 17,1 selon la saison (R21) ; 15,1 à 15,2 en 2018 (R22).
  - Première division espagnole 2008-09 (Gecasport) : 16,7 à 16,8 (R23).
  - Bundesliga 2023-24 (site officiel) : les cinq clubs qui en commettent le plus sont entre 404 et 455 sur la saison, soit 11,9 à 13,4 par match (calcul de la fiche : total divisé par 34) (R20, source non comptée).
- **Fourchette :** 13,5 à 17 fautes par équipe et par match, soit 27 à 34 par match (Opta, Amisco, Gecasport). **À vérifier :** un championnat nettement plus bas, autour de 11 à 13, d'après la seule source non comptée. La borne basse de 11 de la première version est retirée.
- **Classement : établi dans le réel** (Opta, Amisco, Gecasport). **Mesurabilité aux étapes 1 et 2 : à valider.** Le doc dit que le duel dribble contre tacle « donne un ballon gagné, une faute ou un défenseur éliminé » (section Duels et défense), mais range la détection des fautes dans « Arbitre et aléas », sans étape.

### Les indicateurs qui ne sont pas établis

**Les passes longues : à vérifier.**
- Opta, passe d'au moins 32 mètres, hors centres et corners : 19,4 % des passes en Premier League en 2006-07, 10,5 % en 2024-25 (R4), 11,5 % sur les 110 premiers matchs de 2025-26 (R3). Entre équipes en 2024-25 : de 6,0 % à 16,3 % (R4). En nombre : 104,4 par match en 2022/23, 101,3 en 2023/24, 93,4 en 2024/25, 99,7 sur 50 matchs en 2025/26 (R2).
- Les autres fournisseurs ne mesurent pas la même chose. Ligue allemande : plus de 30 mètres, sans part publiée (R19). StatsBomb : passe haute de plus de 30 mètres ; l'équipe la plus directe des cinq grands championnats en joue environ une sur sept, soit 14 % (R32). Opta par WhoScored : « an attempted pass of 25 yards or more » (R15). La page de définitions d'Opta ne définit pas la passe longue (R1).
- **Les sources se contredisent.** Une lettre du CIES, sans définition ni fournisseur nommé, donne de 1,1 % à 10,7 % de longs ballons selon l'équipe et 3,8 à 4,6 % en moyenne par championnat (R38) : trois fois moins qu'Opta. La définition n'est visiblement pas la même.
- Mesure voisine, une seule source : la longueur moyenne des passes va de 18,89 à 21,08 mètres selon le championnat, et de 15,85 à 23,42 mètres selon l'équipe (InStat, 35 championnats, R28).
- **Taux de réussite des passes longues : à vérifier.** Aucune moyenne de championnat n'a été lue avec une définition. Deux lectures partielles :
  - StatsBomb : la meilleure équipe ne réussit que 52 % de ses passes hautes de plus de 30 mètres (R32). C'est le maximum d'une équipe, pas une moyenne.
  - Le tableau FBref cité par `recherche-tactique` (sa référence S24). Le site a refusé l'accès à son adresse d'origine. À la reprise, je l'ai lu sur la même adresse miroir que `recherche-tactique` (le lien est dans sa fiche) : premier tableau intitulé « Squad Passing 2023-2024 Big 5 European Leagues », 96 équipes, taux de réussite de 39,7 à 69,2 % pour les passes « longues » et de 78,5 à 94,0 % pour les « courtes ». La page ne définit pas les bornes de distance ; son second tableau n'a pas de titre ; elle crédite Opta. Ces chiffres sont ceux de la fiche tactique. Ils restent à vérifier : adresse miroir, un seul fournisseur, bornes non définies. FBref republie Opta : ce tableau ne vaut pas une seconde source.

**Les duels : à vérifier, et non comparables d'un fournisseur à l'autre.**
- Définitions. Opta : « A duel is a 50-50 contest between two players of opposing sides in the match » ; « For every duel won there is a corresponding duel lost » (R1). Wyscout : « A challenge between two players to gain control of the ball, progress with the ball or change its direction », avec quatre types (offensif, défensif, ballon libre, aérien) et un événement enregistré pour chacun des deux joueurs (R25). Amisco : les seuls mots « ground duels » et « aerial duels » (R22).
- Ce que les sources comptent :
  - Amisco, première division chinoise 2018, par observation équipe-match : 31,0 à 31,3 « aerial challenges » et 58,6 à 61,6 « ground challenges », soit 90 à 93 par équipe (calcul de la fiche) (R22, relue à la reprise). La page ne dit pas si ce nombre est celui des duels disputés, ni si les deux équipes d'un match comptent les mêmes duels. Pour les duels au sol, deux indices disent que non : les deux groupes n'en comptent pas autant (58,6 ± 13,2 contre 61,6 ± 14,2), et leurs deux taux de réussite dépassent 50 % (53,3 et 52,5 %), ce qui est impossible si chaque duel a un vainqueur et un perdant. Le total par match est donc quelque part entre 90 (duels partagés) et 185 (duels comptés par équipe). La première version écrivait « environ 90 duels par match » : c'est retiré.
  - Opta : 83, 89 et 96 duels dans trois matchs isolés d'une équipe anglaise (R13). Aucune moyenne de championnat lue.
  - Ligue allemande 2023-24 : 57 810 duels gagnés par les 18 clubs, soit environ 189 par match (calcul de la fiche : somme des 18 clubs divisée par 306 matchs, en supposant un vainqueur par duel et des totaux de saison, ce que la page ne dit pas) (R20, source non comptée).
  - Wyscout : environ 28 % de 1 682 événements, soit environ 470 événements de duel, donc environ 235 duels puisque chaque duel compte deux fois (calcul de la fiche) (R24, R25).
- Conclusion : de 85 à 235 duels par match selon ce que le fournisseur appelle un duel. Aucune fourchette ne peut être proposée pour le total.
- Taux de duels gagnés par équipe : de 47,5 % à 51,2 % sur une saison (Opta, R13) ; 49,8 à 50,2 % ± 7 par match pour la mesure « challenges won » (Amisco, R22).

**Les duels aériens : à vérifier.**
- Amisco, première division chinoise 2018 : 31,0 à 31,3 ± 9 par observation équipe-match, dont 14,9 à 15,4 gagnés, soit 47 à 48 % (R22). Les deux groupes en comptent autant et les deux taux sont sous 50 % : c'est compatible avec des duels partagés par les deux équipes (31 par match), mais la page ne le dit pas. S'ils sont comptés par équipe, cela fait 62 par match.
- Ligue allemande 2023-24 : 11 443 duels aériens gagnés par les 18 clubs, soit environ 37 par match ; de 13 à 29 gagnés par match selon le club ; environ 20 % de tous les duels (calculs de la fiche, mêmes hypothèses que ci-dessus) (R20, source non comptée).
- Opta, Ligue des champions : 0,99 à 1,13 duel aérien gagné par joueur de champ et par match (R15) ; 14 et 25 duels aériens dans deux matchs isolés (R13).
- La « fourchette provisoire de 30 à 40 par match » de la première version est retirée : elle supposait des duels partagés chez Amisco et s'appuyait sur une source non comptée. Cet indicateur n'est plus dit « proche de l'établi ».

**Les tacles, interceptions et dégagements : à vérifier.** Une seule famille de sources, et par joueur : en Ligue des champions (Opta), 1,85 à 2,03 tacles, 1,51 à 1,72 interception et 1,45 à 1,69 dégagement par joueur de champ ayant joué tout le match (R15). Cela ferait environ 19 à 20 tacles et 15 à 17 interceptions par équipe (calcul de la fiche, approximatif : il ignore les remplaçants). Opta ne compte comme tacle que le contact légal avec le ballon qui l'enlève à l'adversaire (R1).

**Les dribbles : à vérifier.**
- Opta, cinq grands championnats, 2012 à 2023 : 38,8 tentatives par match en moyenne dans les saisons à moins de 860 passes par match, 35,8 dans celles à plus de 900 ; 34,3 en Bundesliga en 2022-23, soit 25,6 de moins qu'en 2013-14 ; taux de réussite moyen de 47 % (Espagne) à 52 % (Angleterre) ; aucun championnat n'atteint 60 % (R12). Espagne (Opta) : environ 15 dribbles par équipe, réussis à 45 % (valeurs de modèle, R18).
- StatsBomb confirme la baisse du nombre et de la réussite, sans chiffre (R31).
- **Les sources se contredisent** sur la réussite : une lettre du CIES, fournisseur non nommé, donne de 48,4 % à 70,6 % selon le club (R37), ce qui ne cadre pas avec une moyenne de 47 à 52 %.

**Le lieu des tirs : à vérifier.**
- Part des tirs pris dans la surface (Opta, Premier League) : 51,8 % en 2005-06, 65,3 % depuis 2020-21, 68,3 % en 2024-25 (R5, R6 ; pour 2005-06 et 2024-25, calcul de la fiche : complément de la part des tirs hors de la surface). En nombre : 18,4 tirs dans la surface et 9,0 hors de la surface par match en 2023-24, contre 15,3 et 11,3 en moyenne de 2003-04 à 2022-23 (R7). Ces deux nombres font 27,4, alors que la même page donne 27,2 tirs par match pour la même saison : l'article n'explique pas cet écart de 0,2 ; les chiffres sont recopiés tels quels (R7, relue à la reprise). Un article de blog sans fournisseur indiqué donne 55 à 59 % de 2012/13 à 2016/17 (R33).
- Distance moyenne des tirs : **les sources se contredisent.** Opta : 14,9 mètres en Premier League 2023-24 (R7), de 13,6 à 16,07 mètres selon l'équipe en 2024-25 (R6). Blog StatsBomb : 18,4 à 19,2 mètres en Premier League de 2012/13 à 2016/17 (R33). Driblab : de 18,5 à 17,7 mètres en Bundesliga (R34). L'écart de trois à quatre mètres dépasse ce que l'évolution du jeu explique ; la façon de mesurer la distance n'est donnée nulle part.

**Les centres : à vérifier, définitions incompatibles.** Par match : 42 en 2003/04 et 23,5 en 2023/24 en Premier League (R14) ; environ 19 en jeu ouvert en Bundesliga 2023-24 (calcul de la fiche : 5 711 sur 306 matchs, R20) ; 29 par match en Chine (14,3 par équipe, R21) ; 36 à 43 en Espagne selon Opta (18,0 à 21,5 par équipe, R16) ; 55 à 60 en Espagne 2008-09 selon Gecasport (27,4 à 29,8 par équipe, R23). L'écart de un à trois tient à ce qu'on compte ou non les corners et les coups francs.

**Les séquences de possession : à vérifier.** Un seul fournisseur (Opta). Premier League 2024-25 : 2,8 à 5,1 passes par séquence selon l'équipe, vitesse de progression de 1,4 à 2,1 mètres par seconde, durée de 7,4 à 15,7 secondes (R9, R10) ; point de départ de 39,3 à 46,2 mètres du but début mars 2025 (R10), de 39,5 à 46,2 mètres à la mi-avril (R9) ; durée moyenne 10,4 secondes en 2024/25 (R2). Espagne : 2,4 passes par séquence en 2008/09, 3,2 en 2020/21 ; 6,4 puis 8,3 secondes ; 2,2 puis 1,6 mètre par seconde (R17). InStat mesure autre chose, la « phase de possession » : de moins de 12 à 15 secondes selon le championnat (R26).

**Les passes contrées : à vérifier.** Une seule source : 3,12 % des passes sont touchées par un adversaire dans les 0,4 seconde qui suivent (Bundesliga, R19).

**Inconnu** (aucune source lue ne donne de chiffre exploitable) :
- la part des tirs contrés par un défenseur ;
- la part des tirs qui suivent un coup de pied arrêté indirect, à l'échelle d'un championnat ;
- le nombre de pertes de balle et de récupérations par match ;
- le nombre de duels au sol selon une définition commune à deux fournisseurs.

## 2. Le classement et le compte

| Indicateur | Classement | Mesurable aux étapes 1 et 2 | Fournisseurs indépendants |
|---|---|---|---|
| Volume de passes, total par match | Établi | Oui | Opta, ligue allemande (R19) ; Wyscout, Amisco en appui |
| Volume de passes, par minute de jeu effectif | À vérifier | Oui | Opta seul, par calcul |
| Taux de passes réussies, moyenne de championnat | Établi, borne basse contestée | Oui | Opta, ligue allemande (R19), Amisco, InStat |
| Taux de passes réussies, d'une équipe à l'autre | À vérifier | Oui | Une source non comptée |
| Volume de tirs (par match, par équipe, pour 100 passes, écart-type) | Établi | Oui | Opta, ligue allemande (R19), Amisco, Gecasport |
| Part de tirs cadrés | Établi | Oui, par la géométrie du tir, sans gardien ; comparaison au réel fragile (tirs contrés) | Amisco, Gecasport ; Opta en appui partiel |
| Dispersion de la possession, d'un match à l'autre | Établi, second chiffre par calcul | Oui | Gecasport ; Amisco par calcul |
| Dispersion de la possession, d'une saison à l'autre | À vérifier | Oui, avec des équipes de forces inégales | Opta seul |
| Fautes | Établi dans le réel | À valider (le doc ne dit pas à quelle étape) | Opta, Amisco, Gecasport |
| Temps de jeu effectif | Établi | Non : sert de dénominateur | Opta, InStat |
| Duels aériens | À vérifier | Oui | Amisco, unité non confirmée |
| Passes longues (part, nombre, réussite) | À vérifier | Oui | Opta seul à définition claire |
| Duels, total | À vérifier, définitions incompatibles | Oui | Quatre fournisseurs, quatre comptes |
| Tacles, interceptions | À vérifier | Oui | Opta seul, par joueur |
| Dribbles | À vérifier | Oui | Opta seul ; contredit sur la réussite |
| Lieu des tirs (part dans la surface, distance) | À vérifier | Oui | Opta seul ; contredit sur la distance |
| Centres | À vérifier, définitions incompatibles | En partie (étapes 3 et 7 pour leur devenir) | — |
| Séquences (passes, durée, vitesse) | À vérifier | Oui | Opta seul |
| Passes contrées | À vérifier | Oui | Ligue allemande seule |
| Tirs contrés, pertes de balle, récupérations | Inconnu | Oui | — |

**Le compte après reprise.**

- **Trois indicateurs établis sans réserve de source et mesurables aux étapes 1 et 2 :** le volume de passes en total par match, le taux de passes réussies en moyenne de championnat, le volume de tirs.
- **Deux indicateurs établis mais fragiles :**
  - la part de tirs cadrés. Deux fournisseurs indépendants ; elle se mesure sans gardien, par la géométrie du tir. Sa comparaison au réel dépend des tirs contrés, dont la part est inconnue ;
  - la dispersion de la possession d'un match à l'autre. Le second fournisseur n'entre que par un calcul de la fiche.
- **Donc : cinq si les deux fragiles sont admis ; quatre si l'un des deux est écarté ; trois si les deux le sont.** La fiche de mission dit : « si moins de cinq indicateurs sont mesurables à ces étapes, on revient au board ». La première version annonçait cinq sans dire cette fragilité.
- Un sixième (les fautes) s'y ajoute si les fautes sont détectées dès l'étape 2.
- Un indicateur « à vérifier » n'est pas compté (hypothèse du Directeur de la recherche, à valider par Raphaël).
- **Ce que la reprise a retiré de l'établi :** les passes par minute de jeu effectif ; le taux de passes réussies d'une équipe à l'autre ; la possession d'une saison à l'autre. La forme que cette fiche recommandait pour comparer les passes (le taux par minute) n'est donc pas établie : seul le total par match l'est, et il n'est comparable que si le moteur joue une durée de jeu effectif connue.

Ce que valent les pistes citées au board : passes réussies, oui ; tirs par match, oui ; possession, oui, par sa dispersion d'un match à l'autre ; duels, non en l'état ; passes longues, non en l'état.

Limite à dire au board : les indicateurs établis décrivent presque tous l'étape 1 (passes, tirs, possession). Aucun indicateur propre à l'étape 2 (duels, tacles, dribbles) n'est établi.

## 3. Ce qui varie

**Selon le niveau.**
- Divisions anglaises (Opta, depuis 2020-21) : la part de tirs pris dans la surface baisse à chaque étage, 65,3 %, 64,4 %, 63,2 % puis 62,1 % ; les tirs sur coup de pied arrêté passent de 6,5 % à près de 8 % ; il y a plus de 56 touches par match en quatrième division contre un peu plus de 30 en première ; le ballon est en jeu environ six minutes de moins par match (R5). L'article dit aussi que la part de passes longues monte et que la précision baisse en descendant, mais les chiffres ne sont que dans des graphiques non lus.
- 35 championnats européens (InStat) : les cinq grands championnats ont le meilleur taux de passes réussies et le plus de passes par minute de possession (R26). Longueur moyenne des passes : 18,89 mètres dans le championnat qui joue le plus court, 21,08 dans celui qui joue le plus long ; une deuxième division figure parmi les plus longues, à 20,58 mètres (R28).
- Entre continents : 369 passes par équipe en première division chinoise (Amisco, R21) contre 460 à 484 en première division espagnole (Opta, R16). Les deux chiffres ne viennent pas du même fournisseur.
- Selon le rang dans un même championnat : environ 550, 450 et 400 passes réussies par match pour le haut, le milieu et le bas de tableau (StatsBomb, R30) ; en Espagne, les équipes reléguées ont 3,3 points de réussite de passes de moins que le champion et démarrent leurs séquences 2,3 mètres plus bas (Opta, R18).

**Selon l'époque.**
- Passes réussies par match en Premier League : 514 en 2006/07, 780 en 2023/24, 748 en 2024/25, 713 sur les 110 premiers matchs de 2025/26 (R3). Taux de réussite : 78,9 % en 2016/17, 83,7 % en 2024/25 (R2).
- Passes longues en Premier League : 19,4 % des passes en 2006-07, 10,5 % en 2024-25, puis remontée en 2025-26 (R4, R3).
- Tirs hors de la surface en Premier League : 48,2 % des tirs en 2005-06, 31,7 % en 2024-25 (R6). Le nombre total de tirs bouge peu : 27,8 par match en 2012-13, 25,3 en 2022-23 (R7).
- Centres en Premier League : 42 par match en 2003/04, 23,5 en 2023/24 (R14).
- Dribbles en Bundesliga : 25,6 de moins par match en 2022-23 qu'en 2013-14 (R12).
- Espagne : tirs par équipe de 13,2 en 2011-12 à 12,2 en 2018-19 ; passes stables (R16).

**Selon le fournisseur.** C'est la première source d'écart, avant le pays et l'époque : la passe longue commence à 25 yards, 30 mètres ou 32 mètres ; le duel va du simple au presque triple ; le centre inclut ou non les corners ; la possession se rapporte au temps de jeu effectif ou au temps de match ; les touches et les centres sont exclus des passes chez Opta (R1), les touches dans l'étude allemande (R19), et les autres fournisseurs ne le disent pas.

**Selon le match.** D'un match à l'autre, une même population d'équipes varie beaucoup. Écart-type par équipe et par match : 4,7 à 5,4 tirs (R16, R21, R23) ; 90 à 128 passes (R16, R21) ; 5,5 à 5,9 points de réussite de passes (R21) ; 7,9 à 8,4 points de possession (R23).

**Selon le résultat et le rapport de force.** Les vainqueurs tirent plus (14,4 contre 11,9) et cadrent plus (46 % contre 35 à 38 %) (R23). Les équipes-matchs du groupe à forte possession tirent plus (14,6 contre 11,4), passent plus (430 contre 306) et réussissent mieux leurs passes (81,8 % contre 75,0 %), sans gagner plus de duels (50,2 % contre 49,8 %) (R22 ; groupes formés par classification automatique, pas les deux équipes d'un même match).

## 4. Les effets tactiques décidables aux étapes 1 et 2

Cette section résume `recherche/tactique/01-effets-tactiques-etapes-1-2.md`, écrite par `recherche-tactique`. Le détail, les sources et les limites de chaque effet sont là-bas ; ses références S1 à S26 lui sont propres. Ce résumé décrit sa fiche telle qu'elle était avant sa propre reprise, menée en même temps que celle-ci : en cas d'écart, sa fiche fait foi.

**Ce que dit cette fiche.** Treize effets sont observables à ces étapes. Dix ont un sens appuyé par au moins une source lue, trois sont « sens seulement ». L'ampleur n'est établie pour aucun. Quatorze effets connus sont écartés parce qu'ils exigent les étapes 3 à 7, dont deux des trois vérités tactiques citées par le doc (ligne haute et profondeur ; pressing et faibles relanceurs).

| N° | Réglage | Mesure retenue par la fiche tactique | Sens attendu | Statut |
|---|---|---|---|---|
| F1 | Hauteur du bloc et de la ligne | Hauteur moyenne de la ligne défensive sans ballon | Réglage plus haut, ligne défensive plus loin de son but | Mesure sourcée |
| F2 | Compacité, largeur du bloc | Longueur et largeur de l'équipe sans ballon | Plus compact, bloc plus court ; plus étroit, bloc moins large | Mesure sourcée |
| F3 | Largeur en progression | Largeur et surface de l'équipe avec ballon, comparées à sans ballon | Équipe plus étalée avec le ballon que sans | Sens sourcé |
| C1 | Hauteur du bloc | Hauteur moyenne des ballons récupérés | Bloc plus haut, ballons récupérés plus loin de son but | Sens sourcé |
| C2 | Hauteur du bloc | Part du jeu adverse dans le camp de l'équipe qui défend | Bloc bas, terrain cédé | Sens seulement |
| C3 | Hauteur du bloc | Distance des tirs concédés, défenseurs devant le tir, tirs contrés | Bloc bas, tirs concédés de plus loin et plus encombrés | Sens sourcé en partie, sources partagées |
| C4 | Compacité | Passes adverses reçues entre les lignes | Plus compact, moins de passes adverses entre les lignes | Sens sourcé, ampleur contestée |
| C5 | Largeur du bloc | Part du jeu adverse dans les couloirs, centres adverses tentés | Bloc étroit, plus de jeu adverse par les couloirs | Sens sourcé |
| C6 | Relance courte ou longue | Part de passes longues, réussite des passes, passes par séquence, durée, vitesse de progression | Jeu long : plus de passes longues, moins de réussite, séquences plus courtes et plus rapides | Sens sourcé |
| C7 | Relance courte ou longue | Lieu des pertes de balle | Jeu court, plus de pertes de balle près de son but | Sens sourcé, effet partiel avant l'étape 4 |
| C8 | Relance longue | Nombre de duels aériens disputés par match | Jeu long, plus de duels aériens | Sens seulement |
| C9 | Tirs de loin | Distance moyenne des tirs tentés | Consigne active, tirs de plus loin | Sens sourcé |
| C10 | Agressivité des tacles | Tacles tentés, défenseurs éliminés, fautes | Plus agressif, plus de tacles tentés, de défenseurs éliminés et de fautes | Sens seulement |

**Ce que les chiffres de la présente fiche y ajoutent.** Ils ne donnent pas l'ampleur d'un effet : aucun n'isole un réglage, toutes choses égales. Ils donnent l'écart entre les équipes les plus opposées d'un même championnat, qui mêle le réglage, les joueurs, le pressing et le score.

**Lecture proposée : c'est un raisonnement de la fiche, pas un fait sourcé.** Un seul réglage, à joueurs égaux, déplace sans doute moins une mesure que cet écart entre équipes extrêmes ; l'écart pourrait donc servir de borne haute. Aucune source lue ne le montre. C'est à l'Équilibreur et à la Conception de retenir cette lecture ou de l'écarter.

Toutes les lignes du tableau reposent sur un seul fournisseur : elles sont « à vérifier ».

| Effet | Mesure | Écart entre équipes extrêmes d'un même championnat | Source |
|---|---|---|---|
| C6 | Part de passes longues | 6,0 % à 16,3 % | Opta, R4 |
| C6 | Taux de passes réussies | 74,2 % à 89,8 % | Site de la ligue allemande, R20, source non comptée |
| C6 | Passes par séquence | 2,8 à 5,1 | Opta, R9, R10 |
| C6 | Vitesse de progression | 1,4 à 2,1 mètres par seconde | Opta, R9 |
| C6 | Longueur moyenne des passes | 15,85 à 23,42 mètres (35 championnats mêlés) | InStat, R28 |
| C1 | Point de départ des séquences | 39,3 à 46,2 mètres de son but début mars 2025 ; 39,5 à 46,2 à la mi-avril | Opta, R10 puis R9 |
| C9 | Distance moyenne des tirs | 13,6 à 16,07 mètres | Opta, R6 |
| C9 | Part de tirs hors de la surface | 25,7 % à 39,7 % | Opta, R6 |

Deux lignes de la première version sont retirées, parce qu'elles ne mesuraient pas ce que la fiche tactique mesure :
- **C2.** La fiche tactique mesure la part du jeu adverse dans le camp de l'équipe qui défend. La première version donnait la possession moyenne (39,7 % à 60,6 %) : ce n'est pas la même mesure. Aucun chiffre n'a été lu pour la mesure de la fiche tactique. L'écart de possession reste à l'indicateur 5.
- **C8.** La fiche tactique mesure le nombre de duels aériens disputés. La première version donnait des duels aériens gagnés (13 à 29 par match selon le club, R20, par calcul). Aucun nombre de duels aériens disputés par club n'a été lu.

Trois compléments, à confirmer par `recherche-tactique` :
- **Pour F1 et F2**, une mesure sur grand échantillon existe : en première division espagnole (positions TRACAB, 5 518 observations équipe-match), la largeur moyenne d'une équipe est de 43,0 à 43,9 mètres, sa longueur de 36,0 à 38,2 mètres, et la « profondeur de la défense » de 36,5 à 37,9 mètres selon la saison (R16). L'étude ne sépare pas les phases avec et sans ballon, et la définition exacte de la profondeur n'a pas été lue.
- **Pour C8**, le lien entre jeu long et duels aériens reste « sens seulement ». Un indice faible, sur des duels gagnés et non disputés, et tiré d'une source non comptée : le club allemand qui gagne le plus de duels aériens (29 par match) est aussi celui qui réussit le moins ses passes en jeu ouvert (74,2 %), et les deux clubs qui en gagnent le moins (13 à 14) sont ceux qui les réussissent le mieux (89,8 %) (R20). C'est une coïncidence sur une saison, pas une preuve.
- **Pour C10**, un indice faible : les équipes-matchs du groupe à faible possession comptent un peu plus de « ground challenges » (61,6 contre 58,6), avec un taux de réussite voisin (52,5 contre 53,3 %) (R22). La page ne dit pas si ce nombre est celui des duels disputés. Ce n'est pas une mesure de l'agressivité.

## 5. Ce que ça implique pour le jeu

Les repères ci-dessous sont des propositions pour `design-equilibrage`, qui fixe les seuils dans `specs/equilibrage/seuils.md`, et pour la Conception, qui écrit la liste des tests. Aucun nom réel n'y figure et aucun ne doit entrer dans une spécification. Cette section ne fixe aucun seuil et aucune règle de test.

### Trois précautions avant les chiffres

1. **Totaux et taux.** Les totaux réels par match incluent les coups de pied arrêtés et environ 55 à 58 minutes de jeu effectif. Aux étapes 1 et 2, le moteur n'a pas de coups de pied arrêtés, et le doc ne dit pas comment le ballon revient en jeu. Un total n'est comparable que si le moteur joue une durée de jeu effectif connue. Les taux (par minute de jeu effectif, pour 100 passes, en part) se comparent mieux, mais tous ne sont pas établis : le taux de passes par minute reste « à vérifier ».
2. **Les repères sont des couloirs de plausibilité, pas des cibles.** Le football réel contient du pressing (étape 4), des appels (étape 3) et des coups de pied arrêtés (étape 6). Les sens d'écart de la dernière colonne du tableau sont des raisonnements de la fiche : aucune source ne décrit un football sans pressing.
3. **Mesurer à forces égales.** Le résultat et le rapport de force déplacent ces mesures autant qu'un réglage (section 3).

### Le repère proposé pour chaque indicateur

Niveau première division, équipes de force moyenne.

| Indicateur | Repère proposé | Statut du repère | Sens d'écart attendu aux étapes 1 et 2 (raisonnement de la fiche, sans source) |
|---|---|---|---|
| Taux de passes réussies, toutes passes | 77 à 86 % en moyenne | Établi. Borne basse contestée : une étude place des moyennes entre 72 et 77 % | Vers le haut : il n'y a pas de pressing |
| Taux de passes réussies selon le style de l'équipe | 74 à 90 % | À vérifier (une seule source, non comptée) | — |
| Volume de passes, total | 850 à 950 par match, pour 55 à 58 minutes de jeu effectif | Établi | Vers le haut si la possession n'est jamais disputée ; à juger avec la possession |
| Volume de passes, taux | 15,7 à 16,6 par minute de jeu effectif | À vérifier (un seul fournisseur, par calcul) | Comme ci-dessus |
| Volume de tirs | 2,5 à 3,4 tirs pour 100 passes, soit un tir toutes les 30 à 40 passes. En total réel : 23 à 28 par match, coups de pied arrêtés compris | Établi | Vers le bas : les tirs sur coup de pied arrêté manquent. Leur part est au moins de 4,5 à 6,5 % d'après deux lectures d'un même fournisseur ; la part réelle est plus grande et n'est pas établie |
| Écart-type des tirs d'un match à l'autre | 4,7 à 5,4 tirs par équipe | Établi | Aucun sens attendu |
| Part de tirs cadrés | 35 à 41 % en moyenne ; 42 à 46 % pour une équipe qui gagne ou domine | Établi. Se mesure sans gardien, par la géométrie du tir | Incertain : dépend de la part de tirs contrés (inconnue dans le réel) et de la façon dont les tireurs visent |
| Possession d'un match à l'autre | Écart-type de 7,5 à 8,5 points autour de 50 % | Établi, second chiffre obtenu par calcul | À forces et réglages égaux, plus resserrée |
| Possession moyenne d'une équipe sur une saison | 40 à 61 % entre les deux équipes extrêmes d'un grand championnat | À vérifier (un seul fournisseur) | Cet écart mêle le style et le niveau : il ne dit pas ce qu'un réglage seul déplace |
| Fautes, si elles existent à l'étape 2 | 13,5 à 17 par équipe et par match | Établi dans le réel ; mesurabilité à valider | — |

Retiré de ce tableau à la reprise : le « 65 % » de possession, qui ne venait d'aucun fait de la fiche ; les formules « un taux sous 77 % serait un signal » et « un réglage seul ne devrait pas dépasser cet écart », qui tenaient lieu de seuils ; le « partage typique 56 contre 44 ».

### Les indicateurs à vérifier : comment s'en servir

- **Passes longues.** Retenir une définition unique avant de comparer. Proposition : passe d'au moins 32 mètres, hors centres, celle du seul fournisseur qui publie une série (10 à 12 % des passes aujourd'hui, 6 à 16 % selon l'équipe). **À VALIDER PAR RAPHAËL**, parce que deux autres fournisseurs placent la borne à 30 mètres. Tant qu'un second fournisseur n'a pas été lu, ce repère sert à juger un sens (effet C6), pas à fixer un seuil.
- **Duels.** Le moteur doit dire ce qu'il compte. Proposition : un duel est une confrontation directe entre deux joueurs pour le ballon, au sol (dribble contre tacle) ou en l'air. Aucun total réel ne peut lui être comparé pour l'instant : la formule « 85 à 95 duels par match, dont 30 à 40 aériens » de la première version est retirée, parce qu'elle supposait que les deux équipes d'un match comptent les mêmes duels, ce que la source ne dit pas. **À VALIDER PAR RAPHAËL** : la définition du duel est une décision de conception.
- **Lieu des tirs.** La part de tirs pris dans la surface (52 à 68 % selon l'époque) est plus sûre que la distance moyenne, sur laquelle les sources se contredisent. Les deux servent à l'effet C9.
- **Dribbles, tacles, interceptions, séquences, centres.** À ne pas transformer en seuils. Ils peuvent servir d'ordre de grandeur dans un rapport, avec la mention « à vérifier ».

### Ce que le journal d'événements doit permettre de calculer

C'est un besoin à transmettre à la Technique, pas une décision de cette fiche. Pour que ces repères soient comparables : la longueur de chaque passe, en mètres ; si elle est jouée en jeu ouvert ou sur une remise en jeu ; son issue (reçue, interceptée, contrée, sortie) ; le lieu de chaque tir, l'endroit où sa trajectoire franchit ou aurait franchi la ligne de but, et son issue (cadré, non cadré, contré par un joueur de champ) ; le type et le vainqueur de chaque duel ; le temps pendant lequel le ballon est en jeu ; le temps de possession de chaque équipe. Enregistrer la longueur brute des passes permet de calculer la part de passes longues avec n'importe quelle borne.

### Spécifications et seuils concernés

- `specs/equilibrage/seuils.md` (à créer) : les fourchettes des indicateurs établis, à fixer par `design-equilibrage`. Cette fiche n'y touche pas.
- La liste des tests des étapes 1 et 2 (Conception, mission suivante) : les indicateurs établis comme tests de plausibilité, et les effets de la section 4 comme tests de sens.
- Chapitre 7 du doc, section Validation : parmi ses cibles statistiques, seuls les tirs et la réussite des passes s'appliquent à ces étapes. Les buts, l'avantage à domicile, la part des buts sur coups de pied arrêtés et la répartition par minute attendent les étapes 6 et 7.

## 6. Ce qu'on n'a pas pu établir

- **Un compte de cinq sans fragilité.** Trois indicateurs tiennent sans réserve de source. Les deux autres dépendent, l'un de la part de tirs contrés, l'autre d'un calcul de la fiche (section 2).
- **Le taux de passes par minute de jeu effectif.** Un seul fournisseur, par calcul. Aucun second fournisseur ne publie la même mesure dans ce qui a été lu.
- **Le taux de passes réussies d'une équipe à l'autre dans un même championnat, et la possession d'une saison à l'autre.** Un seul fournisseur compté pour chacun.
- **Le bas de la fourchette des passes réussies.** 77 % selon quatre fournisseurs, 72 % selon une étude dont la définition n'a pas été élucidée.
- **Aucun indicateur propre à l'étape 2.** Duels, duels aériens, tacles, interceptions et dribbles sont tous « à vérifier ». Les duels ne pourront pas être établis tant qu'une définition commune n'est pas choisie : les fournisseurs comptent de 85 à 235 duels par match.
- **L'unité des duels d'Amisco (R22).** La page ne dit pas si le nombre de duels est celui des duels disputés ni si les deux équipes comptent les mêmes. Les 20 000 derniers caractères de la page n'ont pas été relus à la reprise.
- **Les passes longues.** Un seul fournisseur à définition claire ; une source le contredit avec une autre définition. Le taux de réussite des passes longues n'a été lu que comme un maximum d'équipe (R32) et dans un tableau sans bornes définies, lu sur une adresse miroir (S24 de `recherche-tactique`).
- **La part des tirs hors coups de pied arrêtés.** Seuls les tirs directs (penalties et coups francs directs) sont chiffrés, par une source non datée. La part des tirs qui suivent un corner, un coup franc indirect ou une touche manque. Le repère « tirs pour 100 passes » est donc trop haut pour un moteur sans coups de pied arrêtés, d'une quantité inconnue.
- **Le taux de passes réussies hors remises en jeu.** Une seule source le publie, et elle n'est pas comptée (R20). Les autres ne disent pas s'ils comptent les six mètres et les coups francs.
- **La distance moyenne des tirs.** Sources contradictoires : environ 15 mètres ou environ 18 mètres.
- **La part des tirs contrés, le nombre de pertes de balle et de récupérations.** Aucun chiffre exploitable lu. La part de tirs contrés manque en particulier pour comparer la part de tirs cadrés.
- **Ce qu'un moteur sans pressing ni appels devrait donner.** Aucune source ne décrit un football sans pressing. Le sens des écarts attendus (section 5) et l'idée d'une borne haute par l'écart entre équipes (section 4) sont des raisonnements, pas des faits.
- **Les niveaux inférieurs.** Les chiffres par division n'ont été lus que pour l'Angleterre, et en partie seulement : les valeurs de passes longues, de précision et de duels par division sont dans des graphiques non lus.
- **Les pages non ouvertes, non citées comme lues :** le tableau FBref à son adresse d'origine (accès refusé ; lu seulement sur une adresse miroir) ; la notice PubMed d'une étude sur l'évolution de la Premier League de 2006-07 à 2012-13 (contrôle anti-robot) ; un article de StatsBomb sur les longs ballons (redirigé vers une page commerciale) ; le rapport technique 2023-24 de la Ligue des champions (non tenté, fichier lourd).
- **Les valeurs restées dans des images :** les tableaux par championnat du rapport mensuel n° 28 du CIES (taux de passes réussies, tirs, passes par minute de possession), les tableaux de possession par club de sa lettre n° 269, les graphiques de l'article d'Opta sur les divisions anglaises.
- **Les sources incomplètes.**
  - R21 : titre, auteurs et date relevés à la reprise sur la page de l'éditeur ; le lien entre cette page et la copie lue repose sur un cadre identique, pas sur un identifiant commun.
  - R20 : aucune définition, fournisseur non nommé, totaux de saison supposés. Non comptée.
  - R3 et R14 : fournisseur non nommé.
  - Sans date : R11, R25, R36, R38 et la seconde page de R29. Date déduite de l'adresse : R27 et R28. Aucun indicateur établi ne dépend d'une de ces sources.
- **Lecture par outil.** Aucune page n'a été lue à l'œil : un outil de consultation l'a ouverte et en a rendu le contenu, parfois depuis une copie enregistrée. La Qualité n'a pu ouvrir aucun lien (réseau refusé dans sa session). Chaque chiffre est donc encore à relire à la source, à l'œil, avant de servir de seuil.
- **Ce que le doc ne tranche pas**, et dont dépend l'usage de cette fiche : si les fautes sont détectées dès l'étape 2 ; comment le ballon revient en jeu avant l'étape 6, et donc si un « match » des étapes 1 et 2 a une durée de jeu effectif comparable au réel ; ce que le moteur appelle un duel ; si la part de tirs cadrés, mesurée par la géométrie du tir, compte parmi les cinq indicateurs exigés. Ces points sont à valider par Raphaël.
