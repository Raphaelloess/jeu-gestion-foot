# Table de référence du football réel, par équipe et par match, pour auto-évaluer le moteur

RÉPONSE COURTE : une seule table (section 1), une ligne par mesure, avec fourchette, source, certitude. Sur 33 lignes, 4 sont « sans source » (passes latérales, entrées dans la surface, tirs par possession atteignant les 30 m, tirs contrés) et 6 sont contredites ou à définition variable (lignes 15, 17, 18, 22, 28, plus la borne basse de la ligne 11) ; les autres ont une fourchette lue ou calculée. Écart fort/faible : section 2.
ÉTABLI LE : 2026-12-22. Unité : **par équipe et par match**, première division, sauf mention « (2 éq.) » = les deux équipes ensemble. Les chiffres d'autres fiches sont repris (références R, P, F : voir fiches 01, 03, 04 ; fiches tactiques 08, 10, 11) et non relus ; les nouveaux (marqués NOUVEAU) viennent de pages ouvertes aujourd'hui par outil de consultation (résumé de page).
Licences : aucune donnée StatsBomb n'est utilisée (les chiffres StatsBomb déjà dans les fiches ne sont pas repris comme repères). Wyscout/Pappalardo (CC BY 4.0), Opta publié (articles, FBref), Mediacoach/Opta, Amisco, Gecasport, CIES/InStat : chiffres publiés, cités avec leur source.
Ce sont des **couloirs de plausibilité** : on regarde si le moteur sort d'un couloir, jamais on ne règle vers un point. Le réel inclut coups de pied arrêtés, pressing et appels.

Certitude : **F** deux fournisseurs indépendants ou plus ; **M** une source lue, grand échantillon ; **f** faible (un cadre étroit, calcul de la fiche, définition floue) ; **C** contredite ; **SS** sans source.

## 1. La table

| # | Mesure | Fourchette réelle (par équipe, par match) | Source (cadre) | Cert. |
|---|---|---|---|---|
| 1 | Tirs | 11,5 à 14 (2 éq. : 23 à 28) ; écart-type 4,7 à 5,4 | Opta PL 2020-25 ; DFL 2017-20 (23 par match) ; Espagne 2011-19 : 11,9 à 13,2 ; Amisco Chine 12,5 (fiche 01 §Ind. 3) | F |
| 2 | Tirs cadrés | 4,0 à 5,5 ; part 35 à 41 % (équipe forte 42 à 46 %) | Amisco Chine 2012-17 : 4,8 sur 12,5 ; Gecasport Espagne 2008-09 ; Opta PL 2024-25 (fiche 01 §Ind. 4). Absolu : calcul de la fiche (part × tirs) | M |
| 3 | Buts | 1,2 à 1,5 (2 éq. : 2,6 à 3,0). Espagne : 2,8 par match (2,6 à 2,9 selon la saison, 2011-12 à 2018-19). Cinq grands : environ un but pour dix tirs | NOUVEAU : [Biology of Sport, PMC8919887](https://pmc.ncbi.nlm.nih.gov/articles/PMC8919887) (Opta/TRACAB, 5 518 équipes-matchs) ; Wyscout 2017-18 [PMC10075453](https://pmc.ncbi.nlm.nih.gov/articles/PMC10075453/) (fiche 10) | M |
| 4 | Conversion dans la surface / hors surface | 14,7 % / 4,2 % de buts par tir (Premier League 2024-25 jusqu'au 29 mars 2025). Part des tirs hors surface 31,7 % (8,3 par match, 2 éq., selon le texte ; unité non précisée) ; 48,2 % en 2005-06 | Opta [premierleague.com/news/4272809](https://www.premierleague.com/news/4272809) et [The Analyst](https://theanalyst.com/articles/premier-league-2024-25-shot-data), relus aujourd'hui. Autres championnats : SS | M (une famille Opta ; PL seule) |
| 5 | Tirs dans la surface / hors surface | PL 2023-24 : 9,2 / 4,5 par équipe (18,4 / 9,0 pour 2 éq.) ; part dans la surface 62 à 68 % (2020-25) | Opta (fiche 01 §Lieu des tirs, R5, R7) | M |
| 6 | Possession, moyenne de championnat | 50 % par construction ; **équipes extrêmes d'une saison : 40 à 61 %** (PL 2024-25) ; écart-type entre clubs environ 5 points (Bundesliga 2023-24, source non comptée) ; d'un match à l'autre 7,5 à 8,5 points | Opta (R9, R10) ; Gecasport (R23) ; Amisco (R22) | F (match) / M (saison) |
| 7 | Possession : durée moyenne d'une séquence | Moyenne PL 2024-25 : 10,4 s ; équipes 7,4 à 15,7 s ; Espagne : 6,4 s (2008-09) à 8,3 s (2020-21) | Opta (R2, R9) ; Mediacoach (R17) | M |
| 8 | Passes par séquence / par possession | 2,8 à 5,1 (PL 2024-25) ; Espagne 2,4 (2008-09) à 3,2 (2020-21). Pour les possessions de 3 passes et plus : environ 5,5 événements | Opta (R9, R10) ; Wyscout [JSA](https://content.iospress.com/articles/journal-of-sports-analytics/jsa200581) (fiche 11) | M |
| 9 | Possessions (séquences) par équipe | 100 à 153 (2 éq. : environ 306 avec 3 passes ou plus, Wyscout 2017-18 ; 206 en U21 anglaise). Définitions différentes | fiche 11 §2d | f |
| 10 | Passes tentées | 425 à 475 en moyenne (Angleterre, Allemagne : 2 éq. 850 à 950) ; Espagne 460 à 484 ; Chine 369. Équipes extrêmes 263 à 540 (PL réussies), 371 à 505 (cinq grands 2023-24) | Opta, DFL (R19), Wyscout (R24), Amisco (fiches 01 et 04) | F |
| 11 | Taux de réussite des passes | 77 à 86 % en moyenne de championnat ; équipes 74 à 90 % ; bas contesté (72 % chez Mediacoach 2008-09) | Opta, DFL, Amisco, InStat (fiche 01 §Ind. 2) | F (moyenne) / f (équipes) |
| 12 | Passes vers l'avant | environ 34 % des passes (124,7 sur 369) ; réussite de ces passes 63 % | Amisco Chine 2012-17 (R21). Un seul fournisseur, une seule ligue | f |
| 13 | Passes en arrière | 30 à 37 % en moyenne de championnat ; équipes 24 à 41,6 %. Définition inconnue (latérales peut-être incluses) | InStat 2020/21, CIES lettre 327 (fiches 04 et 11) | f |
| 14 | Passes latérales | **Sans source** (déduction possible : 100 − avant − arrière, soit environ 30 à 36 %, mélange de deux fournisseurs : à ne pas utiliser) | — | SS |
| 15 | Passes longues (≥ 32 m) | 10,5 % des passes (PL 2024-25), soit 47 à 52 par équipe (93 à 104 pour 2 éq.) ; équipes 6,0 à 16,3 % ; réussite 40 à 65 % | Opta (R2, R4) ; FBref (fiche 04). Autres définitions : 30 m, 25 yards | C (définition) |
| 16 | Longueur moyenne d'une passe | 16 à 21 m (16,3 hors coups de pied arrêtés ; 18,9 à 21,1 avec) | StatsBomb 360 non retenu pour la licence ; InStat 2018 (R28), seul repère licite : 18,9 à 21,1 m | f |
| 17 | Centres | PL 11,8 (23,5 pour 2 éq., 2023/24) ; Bundesliga 9,5 en jeu ouvert ; Espagne 18 à 21,5 (Opta) ; Chine 14,3 ; Espagne Gecasport 27 à 30 | R14, R20, R16, R21, R23 (fiche 01). Un à trois selon qu'on compte corners et coups francs | C |
| 18 | Dribbles tentés / réussis | 15 à 19,5 tentés (Opta cinq grands : 35,8 à 38,8 pour 2 éq. ; Espagne 15 à 16,7) ; réussis 45 à 52 % ; aucun championnat à 60 % | Opta (R12, R18). CIES donne 48 à 71 % par club : contradiction | C |
| 19 | Tacles tentés / gagnés | 15 à 17,7 / 9 à 10,5 (part 59 à 61 %) | FBref/Opta 2023-24, cinq grands (fiche 03) | f (une famille) |
| 20 | Fautes commises | 10,7 à 13 (Europe) ; Chine 16,4 | Opta, FBref, ligue allemande, Amisco (fiche 03 §3) | F |
| 21 | Cartons jaunes (rouges) | 1,6 à 2,4 (0,08 à 0,12) | FBref, Opta Analyst, Amisco (fiche 03) | M |
| 22 | Duels aériens | 12 à 15,7 disputés par équipe (gagnés et perdus s'équilibrent ; 2 éq. : 24 à 31) ; part gagnée 47 à 50 %. Bundesliga, site officiel : 18,6 (contredit) | FBref 2023-24 (fiche 03 §2) | C |
| 23 | Interceptions | 7,4 à 9,6 | FBref/Opta 2023-24 (fiche 03) | f |
| 24 | Corners | 4,6 à 5,7 (moyenne, Espagne 2011-12 à 2018-19) ; équipes fortes 6,3, faibles 4,8 | NOUVEAU : PMC8919887 ; PMC6856952 (calcul : 239 et 184 sur 38 matchs) | M |
| 25 | Hors-jeux | 2,3 à 3,2 (faibles, fortes ; moyenne de championnat non lue) | NOUVEAU : [PMC6856952](https://pmc.ncbi.nlm.nih.gov/articles/PMC6856952) (Mediacoach, calcul : 89 et 123 sur 38 matchs) | f |
| 26 | Entrées dans la surface | **Sans source** (recherche faite aujourd'hui, aucun chiffre de championnat) | — | SS |
| 27 | Part des tirs sous pression | environ 65 % (tirs à clarté faible : 42 % de tirs contrés). Définition propre au fournisseur | Stats Perform, PL, 9 328 tirs (fiche tactique 08 ; fiche 10) | f |
| 28 | Distance moyenne des tirs | 13,6 à 16,1 m selon l'équipe, 14,9 m en moyenne (PL 2023-24). **Contredit** : 17,7 à 19,2 m (blog, Driblab) | Opta (R6, R7) contre R33, R34 | C |
| 29 | Kilomètres parcourus (équipe, tout compris) | **108 à 115 km** : Espagne 108,5 à 111,7 km par équipe et par match (8 saisons, écart-type 4 à 5 km) ; PL 2025-26 : 4 332 à 4 363 km sur 38 matchs, soit 114,0 à 114,8 (calcul). Par joueur de champ, Bundesliga 2018-19 : 10,94 ± 0,88 km (3 731 observations, 267 matchs), soit environ 109 km pour dix | NOUVEAU : PMC8919887 (Opta/TRACAB) ; [The Analyst](https://theanalyst.com/articles/premier-league-running-more-stats-myths) (relu aujourd'hui) ; [PMC10588592](https://pmc.ncbi.nlm.nih.gov/articles/PMC10588592) (DFL/TRACAB) | M (deux ligues, deux fournisseurs) |
| 30 | Possessions finissant en tir | 8,8 à 9,8 % ; 27,5 à 29,5 % si elles commencent en zone d'attaque ; 2 à 3,4 % depuis la zone défensive | Chichester 2017-18 (20 matchs) ; Liverpool JM U21 (fiche 11) | f |
| 31 | Tirs par possession atteignant les 30 derniers mètres | **Sans source** | — | SS |
| 32 | Tirs contrés (part de tous les tirs) | **Sans source** | — | SS |
| 33 | Premier contrôle raté (réceptions perdues) | 0,5 à 1,2 % des passes réussies (Wyscout 2017-18, cinq championnats, borne basse et haute) ; passe haute 2 à 4,4 %, centre 6 à 8,8 % | Wyscout/Pappalardo, compte du CEO (fiche 04) | M (une source, codage humain) |

## 2. Écart naturel entre équipe forte et faible

Définition des groupes : trois premières contre trois dernières de chaque saison, Espagne 2010-11 à 2017-18, Opta/Mediacoach ([PMC6856952](https://pmc.ncbi.nlm.nih.gov/articles/PMC6856952), NOUVEAU). L'étude donne des totaux de saison ; on divise par 38 matchs (calcul de la fiche ; l'étude ne dit pas si ce sont des totaux domicile plus extérieur, la colonne « Total » est prise).

| Mesure (par match) | Trois premières | Trois dernières | Rapport / écart | Autre source |
|---|---|---|---|---|
| Passes tentées | 597 | 426 | ×1,40 | — |
| Réussite des passes | 82 % | 72 % | 10 points | Champion contre relégué, modèle ajusté : 74,8 contre 71,5 % (3,3 points ; [PMC10588845](https://pmc.ncbi.nlm.nih.gov/articles/PMC10588845)) : écart plus faible |
| Tirs | 15,6 | 11,2 | ×1,39 | Premier League 2024-25 : première équipe 492 tirs, dernière du classement des tirs 262 (rapport ×1,9, mêmes matchs joués à un près, soit environ 16,4 contre 8,7 : calcul de la fiche, nombre de matchs non lu) |
| Précision (libellé de l'étude : « shooting accuracy ») | 16 % | 8 % | ×2 | Si c'est buts sur tirs : environ 2,5 contre 0,9 but par match (calcul, **à vérifier**, libellé ambigu). Wyscout : environ 10 % toutes équipes |
| Corners | 6,3 | 4,8 | ×1,3 | — |
| Hors-jeux | 3,2 | 2,3 | ×1,4 | — |
| Centres | 20,2 | 20,2 | aucun écart (768 contre 767) | **Contredit** : modèle ajusté champion 13,0 contre relégué 9,7 (PMC10588845) |
| Fautes commises | 12,4 | 14,4 | faibles +2 | — |
| Fautes subies | 14,4 | 13,6 | proche | — |

Possession : champion contre relégué, 5,6 points d'écart (44,1 contre 38,5, **valeurs ajustées d'un modèle dont l'ordonnée n'est pas une moyenne** : seul l'écart se lit ; PMC10588845). Dans la Premier League 2024-25, l'écart entre équipes extrêmes de la saison est de 21 points (39,6 à 60,6 %, Opta). Le haut-bas des « trois et trois » en possession : **sans source lue**.
Autres écarts du même modèle (champion contre relégué) : durée de séquence 6,9 contre 6,1 s ; passes par séquence 2,7 contre 2,4 ; séquences finissant dans le dernier tiers 44,6 contre 38,8 ; séquences finissant en tir identiques (7,2 contre 7,1) ; conversion identique (12,5 %) ; dribbles 15,2 contre 16,7. Lecture : la différence de qualité passe par le volume de jeu avancé et la précision, pas par la conversion d'un tir donné dans ce modèle (une seule étude, à vérifier).
Buts : écart fort-faible chiffré en buts par match **sans source lue directe** (voir la ligne précision ci-dessus pour un ordre de grandeur calculé).
Kilomètres : aucun écart d'une équipe à l'autre : dix premières contre dix dernières de la Premier League 2025-26, 4 363 contre 4 332 km sur la saison (0,7 %, Opta Analyst). Sur le terrain, un écart ne vient donc pas de la course.

## 3. Contradictions à retenir

- Distance des tirs : 14,9 m (Opta) contre 18 à 19 m (blog, Driblab). Retenir 13,6 à 16,1 m (une source nommée, deux articles) ; le moteur ne doit pas être jugé sur cette ligne seule.
- Centres : 9,5 à 30 par équipe selon la définition. Choisir celle du moteur avant de comparer (jeu ouvert sans corners : 9,5 à 12).
- Duels aériens : 18,6 (site de la ligue allemande) contre 15,7 (FBref) pour la Bundesliga.
- Réussite des passes : borne basse 72 % (Mediacoach 2008-09) contre 77 % (autres).
- Champion contre relégué en Espagne : centres égaux dans les totaux (PMC6856952), très différents dans le modèle ajusté (PMC10588845).
- Fautes : 11 à 13 en Europe contre 16,4 en Chine.

## 4. Ce que ça implique pour le jeu

- Cette table remplace la lecture ligne à ligne des fiches 01, 03, 04, 10 et 11 pour l'auto-évaluation. Un moteur qui sort d'un couloir de la colonne 3 de la table signale un défaut à chercher dans le comportement (géométrie, choix du porteur), pas une valeur à copier.
- Lignes les plus solides pour juger : 1, 2, 6, 10, 11, 20, 29. Lignes à lire avec prudence : 15, 17, 18, 22, 28 (définitions).
- Spécification concernée : `specs/equilibrage/seuils.md` (non modifié ici ; `design-equilibrage` décide des seuils). La table n'y ajoute rien automatiquement.
- À VALIDER PAR RAPHAËL : (a) la définition du centre et du duel que le moteur compte (lignes 17 et 22) ; (b) si les kilomètres parcourus sont un contrôle utile avant l'étape sur la fatigue ; (c) quels couloirs servent à l'auto-évaluation (par exemple : tirs, réussite des passes, possession, fautes, kilomètres).

## 5. Ce qu'on n'a pas pu établir

- Entrées dans la surface, tirs contrés (part), tirs par possession atteignant les 30 m, passes latérales : aucun chiffre lu, malgré une recherche supplémentaire sur les entrées (pages Opta et Premier League ouvertes en résultats, sans chiffre de championnat).
- Écart fort-faible en buts par match et en possession sur les « trois et trois » ; écarts fort-faible hors Espagne.
- Série par championnat pour la Serie A et la Ligue 1 (hors tacles, fautes, jaunes de la fiche 03) : tirs, passes, centres, dribbles, corners.
- Les chiffres NOUVEAUX viennent de pages lues par outil de consultation (résumés) ; les tableaux sont à relire à la source avant de servir de seuil. Les chiffres PL 2024-25 du 29 mars 2025 sont partiels.

RECHERCHES WEB (2026-12-22) : kilomètres parcourus par équipe → The Analyst, PMC8919887, PMC10588592 ; écart fort-faible → PMC6856952, PMC10588845, The Analyst (tirs PL 2024-25) ; entrées dans la surface → rien trouvé. Tous les liens sont dans la table.

## Comment Raphaël vérifie
Ouvrir les liens des lignes 3, 24, 25, 29 et de la section 2 (tableaux « Total » des deux études de PMC) ; vérifier que les divisions par 38 donnent les valeurs de la table.
