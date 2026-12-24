# Combien de temps un joueur garde-t-il le ballon, et qu'est-ce que coûte d'attendre ?

RÉPONSE COURTE : un joueur de champ garde le ballon environ 2,5 s en moyenne (J1 League, 2020-21), avec une queue longue ; une possession d'équipe passe par environ 2,9 joueurs. Aucune source lue ne donne la durée par poste, le temps de décision sous pression et sans pression, ni la perte de ballon en fonction de la durée de possession individuelle. Ce qui est établi : plus le défenseur le plus rapide est proche (temps d'arrivée court), plus la probabilité de perdre une passe monte et plus la progression baisse ; le porteur regarde moins autour de lui quand l'adversaire est à moins de 1 m. Attendre n'est donc pas gratuit dans le vrai jeu, mais le coût par seconde n'est pas chiffré. Comportement à reproduire, pas cible.
ÉTABLI LE : 2026-12-24. Lectures par l'outil de lecture (extraits rendus par un modèle, pas de terminal) : chiffres à recontrôler sur la page avant tout seuil. Aucune recherche déjà enregistrée n'a été refaite (index, lignes 18 et 43-45) ; la durée de 2,49 s vient de la fiche `recherche/tactique/02-comportements-defensifs.md` et a été relue à la source.

## Les faits

| # | Fait | Cadre | Source (lue) | Fiabilité |
|---|---|---|---|---|
| 1 | Possession individuelle : moyenne 2,49 s (joueurs de champ), 4,61 s (gardiens) ; loi gamma de forme 2,29 et d'échelle 1,09 s ; aucun détail par poste | 95 matchs de première division japonaise, 2020 et 2021, tracking et événements DataStadium | [arXiv 2308.05460](https://arxiv.org/pdf/2308.05460) | moyenne (un championnat, préprint) |
| 2 | Une possession d'équipe passe par 2,91 joueurs en moyenne (environ 1,91 passe) ; c'est un nombre de joueurs, pas de touches | même étude | même lien | moyenne |
| 3 | Environ 120 touches (écart-type 49) et 60 possessions (écart-type 20) par match et par joueur, soit environ 2 touches par possession (division du studio, pas de la thèse) ; centraux 88 touches, milieux excentrés 158 ; 75 % des possessions réussies | Premier League 2013-14, 15 joueurs, 3 clubs, 45 observations | [thèse Whelan, LJMU 2022](https://researchonline.ljmu.ac.uk/id/eprint/17017/1/2022whelanphd.pdf) | faible (15 joueurs, une saison) |
| 4 | Le même texte donne 2,7 min (écart-type 1) « joueur en possession » par match, et cite 53 s par match pour Carling 2010. Les deux chiffres se contredisent (facteur 3) : définition de « possession » différente, non élucidée | idem | idem | faible : ne pas utiliser |
| 5 | Regard autour de soi (scan) dans les 10 s avant réception : 0,44 scan/s en moyenne ; le plus bas quand l'adversaire le plus proche est à 0-1 m, il monte jusqu'à environ 4 m puis se stabilise (effet petit, d = 0,37 ; 0-1 m contre 10 m et plus : moyen, d = 0,57). Possession gardée : 0,46 scan/s, perdue : 0,37 | un club de Premier League 2017-18, 27 joueurs, 21 matchs, 9 574 possessions | [Jordet et al., PMC7573254](https://pmc.ncbi.nlm.nih.gov/articles/PMC7573254) | moyenne (un club, vidéo) |
| 6 | Perte d'une passe : la probabilité monte quand le temps d'arrivée du défenseur le plus rapide (τopp) baisse, pour jeu de possession comme pour jeu direct (plus haute pour le direct, surtout à τopp bas) ; une possession qui démarre sous forte pression progresse moins, dans les trois zones (< 35 m, 35-70 m, ≥ 70 m) ; la pression change de 0,276 s (écart-type 0,400 s) entre la réception et la sortie du ballon. Aucune valeur par niveau de τopp dans le texte (figures seulement) | 306 matchs J1 League 2023 ; 237 596 passes ; 167 735 possessions | [arXiv 2606.09452](https://arxiv.org/pdf/2606.09452) | moyenne pour le sens, rien pour l'ampleur |
| 7 | Rétention sous forte pression (passes et dribbles) : milieu défensif 76,5 %, milieu offensif 72,9 %, défenseur central 70,7 %, avant-centre 66,8 % ; référence déjà lue, non relue | 28 championnats, 2023 et 2023/24 | CIES n° 93, via fiche 04 (`04-passes-controles-choix.md`) | moyenne (reprise de la fiche 04) |
| 8 | Modèle de pression : logistique de paramètres σ = 0,45 et T = 1,5 s (temps où un défenseur atteint le porteur) ; seuil de pressing actif 2 m/s. Ce sont des réglages de modèle, pas des mesures | tracking, source non nommée | [arXiv 2501.04712](https://arxiv.org/html/2501.04712v2) | faible comme fait de jeu |
| 9 | Perte du porteur pressé après récupération du ballon : environ 74 % ; le type de début de possession pèse environ 70 % de l'importance du modèle | 502 matchs MLS 2023, SkillCorner | [Forced Turnover, CMU 2025](https://www.stat.cmu.edu/cmsac/sure/2025/showcase/soccer_tracking/report.html) | faible (rapport d'étudiants, cas étroit : ballon tout juste récupéré) |
| 10 | Vitesse de la passe : plus grand prédicteur d'une perte (log du rapport de cotes 3,76) ; coéquipiers libres à gauche (−0,49) et à droite (−0,43) réduisent le plus la perte ; contre-attaque : −1,47 | 256 433 passes, Premier League 2020-21, StatsBomb | [Expected Pass Turnovers, Middlesex](https://repository.mdx.ac.uk/download/c3b55965d30fa29dfd8ce760745bd4a2c49e84fa45d4ef0602808f23cef33981/4165495/Expected%20Pass%20Turnovers%20%20xPT.pdf) | moyenne ; licence StatsBomb : lecture seule, aucune donnée à réutiliser |
| 11 | Le temps de réaction d'un choix augmente avec le nombre d'options pertinentes ; moins de regard sous forte pression ; aucun chiffre en millisecondes | revue de 52 études, joueurs d'élite | [Habekost et al., Frontiers 2024](https://www.frontiersin.org/journals/psychology/articles/10.3389/fpsyg.2024.1477262/full) | moyenne pour le sens, rien de chiffré |

## Ce qui varie
- Par poste : les touches par match vont de 88 (centraux) à 158 (milieux excentrés) sur 15 joueurs (fait 3) ; la durée par touche ou par possession par poste n'est publiée nulle part ici.
- Par style : une équipe de possession touche plus ; un jeu direct perd plus à pression égale (fait 6).
- Par championnat : toutes les durées lues viennent du Japon ; non confirmées ailleurs.
- Les sources se contredisent sur la durée « joueur en possession » (fait 4).

## Ce que ça implique pour le jeu
- Comportement réel à reproduire : le porteur garde peu de temps le ballon (environ 2 à 3 s, queue vers 5 s et plus, gardien plus long) ; la plupart des possessions comptent 1 à 3 touches. Fourchette de comparaison à la sortie du moteur, jamais durée imposée.
- Attendre coûte dans le vrai jeu : la perte de passe augmente quand l'adversaire est à portée (fait 6), le porteur surveille moins ses options à moins de 1 m (fait 5). Dans le moteur, une attente gratuite dans 99,5 % des cas (p_t = 1) n'a pas ce comportement : signal de défaut à examiner, pas un taux à atteindre. À regarder : quelle part des temporisations sans pression se prolonge, et si un défenseur qui se rapproche change le choix.
- Pour porter ce coût, les ingrédients publiés sont qualitatifs : distance et temps d'arrivée du défenseur, vitesse de la passe, coéquipiers libres. Aucune pente chiffrée n'existe : ne pas en inventer.
- Spécification concernée : `specs/equilibrage/seuils.md` (avec `design-equilibrage`). Aucun seuil à y inscrire d'après cette fiche seule.

## Ce qu'on n'a pas pu établir
- Durée de possession par poste : sans source.
- Temps de décision en millisecondes, avec ou sans pression : sans source (fait 11, aucun chiffre).
- Perte de ballon selon la durée individuelle de possession : sans source ; seul le temps d'arrivée du défenseur est lié à la perte (fait 6, sans valeurs).
- Vitesse à laquelle les défenseurs ferment l'espace, en m/s, et baisse de qualité des options avec le temps : sans source (le fait 6 donne seulement le sens).
- Part des possessions à une touche, deux touches, trois et plus : sans source (le fait 3 est une division).
- Textes tronqués : Jordet (fin non lue), Whelan (fin non lue), thèse de Jyväskylä (erreur de lecture). Pistes non exploitées : données ouvertes Wyscout, calcul avec un terminal.
- Sources vues sans chiffres utiles : [FA/J. Sports Sci. Med. sur les indicateurs d'attaque](https://pmc.ncbi.nlm.nih.gov/articles/PMC7919358) (sondage), [da Mota et al., CdM 2014](https://eprints.leedsbeckett.ac.uk/id/eprint/3164/1/WC_JSS.pdf) (pas de durée), [Aksum et al., PLOS ONE 2021](https://pmc.ncbi.nlm.nih.gov/articles/PMC8378692).

## Comment Raphaël vérifie
Ouvrir le lien du fait 1 : chercher 2,49 s et 4,61 s. Ouvrir le fait 5 : chercher « 0.44 scans/s » et la comparaison 0-1 m. Ouvrir le fait 6 : la figure 7a montre la perte qui monte quand τopp baisse.
