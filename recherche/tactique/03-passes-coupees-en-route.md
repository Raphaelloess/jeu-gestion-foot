# Comment un vrai défenseur coupe une passe en vol, et comment le passeur l'évite ?

RÉPONSE COURTE : dans le football réel, une passe coupée en vol est rare : environ 7 à 10 interceptions par équipe et par match (première division, Opta), sur 60 à 110 passes ratées. Le moteur en produit environ 160 par équipe (321 pour les deux équipes, graine 42), soit 16 à 23 fois plus. Les modèles publiés donnent la mécanique : le défenseur doit attendre environ 0,7 s avant de partir, puis il court à 8 m/s au plus et accélère à 5 m/s² au plus, pendant que la passe file à 10 à 13 m/s. Il ne couvre donc qu'un couloir étroit autour de la trajectoire. Ce qu'on ne trouve pas : l'allonge au tacle, la façon dont le passeur dose sa vitesse, et la part exacte des pertes de balle due aux passes coupées.
ÉTABLI LE : 2026-12-13

Légende : **établi** = chiffre lu à la source, cadre connu ; **probable** = déduit de sources lues ou source unique ; **non trouvé** ; **à vérifier** = piste lue de seconde main.

## Les faits

### Question 1. Le passeur

**1.1 Il lit la géométrie de la ligne de passe : probable, non chiffré.**
- Dans le modèle de passe bloquée de Bundesliga, ce qui augmente la probabilité d'être touché est la proximité de l'adversaire le plus proche dans les ±90° de la direction de la passe, la position, le temps de possession et la distance de la passe voulue (Anzer et Bauer, [« Expected passes »](https://link.springer.com/article/10.1007/s10618-021-00810-3), 2022, lu dans la fiche 02, D13). Le modèle décrit ce qui arrive, pas ce que le passeur pense.
- Un modèle de réussite des passes sur 256 433 passes de Premier League 2020/21 (StatsBomb 360) trouve que la distance du défenseur le plus proche, la distance du ballon, l'angle et les coéquipiers démarqués comptent tous ([Middlesex, « Expected Pass Turnovers »](https://repository.mdx.ac.uk/download/c3b55965d30fa29dfd8ce760745bd4a2c49e84fa45d4ef0602808f23cef33981/4165495/Expected%20Pass%20Turnovers%20%20xPT.pdf), date non lue). Seuls deux effets ont leur chiffre dans le texte lu : la vitesse du ballon (rapport de cotes log. 3,76, « prédicteur le plus fort de la perte de balle ») et le jeu de contre-attaque (-1,47). Les effets de la distance du défenseur ne sont pas donnés.
- Que le passeur « choisisse » en fonction de cette géométrie : les fiches 01 et 04 le décrivent par des modèles (xPass, VAEP), pas par une mesure du geste. **Non trouvé** : une étude qui mesure le renoncement à une passe risquée.

**1.2 Il dose la vitesse : non trouvé, et un signal contradictoire.**
- Aucune source lue ne montre qu'un passeur joue plus fort quand un défenseur est près de la ligne. L'étude xPT ci-dessus donne le contraire en apparence : plus la balle va vite, plus la perte est probable (3,76). C'est sans doute un effet de confusion (les passes rapides sont aussi les passes longues et risquées, jouées vers l'avant). La fiche ne peut pas séparer les deux. **Les sources se contredisent** avec le sens attendu, sans qu'on puisse conclure.
- Expérience en laboratoire sur 30 hommes amateurs bien entraînés (âge moyen 20,3 ans), 15 essais de choix forcé (intercepter une passe au sol ou prendre position) : la passe était envoyée à 10,76, 11,39, 12,01, 12,64 ou 13,26 m/s ; « les tentatives d'interception et la réussite étaient plus élevées pour les vitesses plus basses » ([article lu sur informahealthcare.com, doi 10.1080/1612197X.2018.1478869](https://informahealthcare.com/doi/abs/10.1080/1612197X.2018.1478869) ; titre, auteurs et année non lus). Il y a donc un intérêt réel à jouer plus fort : **probable**, une seule étude, sur amateurs. Les valeurs statistiques n'étaient pas lisibles.

**1.3 Vitesses réelles d'une passe.**
- Vitesse moyenne de la passe, du départ à la réception, 258 matchs d'Eredivisie 2018/19 (13 094 attaques) : 10,0 à 10,5 m/s pour les passes de construction (avant-avant-dernière, etc.), 15,6 à 16,4 m/s pour la dernière passe avant le tir ; moyenne d'une attaque 11,7 à 11,9 m/s, écart-type 5 m/s ; longueur moyenne 17,7 à 18,8 m ([PMC8700372](https://pmc.ncbi.nlm.nih.gov/articles/PMC8700372), article lu en 2026). **Établi** pour cette ligue. Pas de découpage en courte, moyenne, longue.
- Autres valeurs déjà lues (fiche 02 de la Recherche statistiques) : 16,2 m/s au départ (club suédois, 2021), 11,0 à 12,4 m/s du départ à la réception (club américain de deuxième division). Même fiche : les vitesses d'une passe courte et d'une transversale lobée **n'ont pas de chiffre sourcé** ; cette recherche non plus.
- Les modèles de contrôle du terrain fixent la balle à 15 m/s ([code public d'un cours de suivi de données, paramètres de Spearman 2018](https://www.github.com/Friends-of-Tracking-Data-FoTD/LaurieOnTracking/blob/master/Metrica_PitchControl.py), lu 2026) ou 18 m/s (passes réussies de la première division chinoise 2019, Wu et Swartz). Ce sont des moyennes de modèle.

### Question 2. Le défenseur qui coupe

**2.1 Temps de réaction : probable, 0,6 à 0,7 s avant de partir.**
- Les modèles de contrôle du terrain posent 0,7 s. Le code public de référence indique que cette valeur a été « grossièrement estimée comme vmax/amax » (5 / 7 ≈ 0,7), c'est-à-dire que c'est un réglage de modèle, pas une mesure ([code lu](https://www.github.com/Friends-of-Tracking-Data-FoTD/LaurieOnTracking/blob/master/Metrica_PitchControl.py) ; un article de 2025 reprend 0,7 s en le rattachant à ce même dépôt, [arXiv 2504.18250](https://arxiv.org/html/2504.18250v1)).
- Mesure indépendante : 24 joueuses de division 1 américaine (dont 7 défenseures), lumières sur un panneau, réaction simple : visuelle 380 ms, motrice 270 ms, soit environ 0,65 s au total ; réaction à choix 715 à 780 ms pour les défenseures ([Rentz et al., Frontiers in Sports and Active Living, 2021](https://www.frontiersin.org/articles/10.3389/fspor.2021.707910/pdf)). Ce n'est ni un ballon, ni des hommes, ni un match : un ordre de grandeur. Les deux chiffres concordent : 0,65 à 0,75 s.
- Un défenseur qui anticipe (il lit le geste du passeur) part plus tôt que le temps de réaction : aucune mesure trouvée.

**2.2 Vitesse et accélération : établi pour la pointe, deux sources.**
- Vitesse de pointe en match, 20 joueurs d'un club brésilien de première division, six matchs 2022, 90 observations : défenseurs centraux 8,09 m/s (29,1 km/h), latéraux 8,79, milieux axiaux 8,41, milieux de côté 8,52, attaquants 8,29 ([PMC11694206](https://pmc.ncbi.nlm.nih.gov/articles/PMC11694206/), 2025). Cette pointe est le maximum du match, pas la vitesse d'un appel ordinaire.
- Un club espagnol de deuxième division, 25 joueurs, six matchs, GPS à 18 Hz : vitesse maximale 7,96 à 8,82 m/s ; accélération maximale 4,78 à 5,35 m/s² selon le poste ([PMC9649751](https://pmc.ncbi.nlm.nih.gov/articles/PMC9649751)). Les deux sources concordent : pointe 8 à 8,8 m/s, accélération maximale environ 5 m/s².
- Les modèles de contrôle du terrain prennent pourtant 5 m/s et 7 m/s² (dont l'accélération n'est pas utilisée dans le code lu) : ils sont prudents sur la vitesse et larges sur l'accélération. Wu et Swartz utilisent 9,2 m/s et 5,0 m/s² ([article](https://www.sfu.ca/~tswartz/papers/pitch_control.pdf), année non lue). **Les sources divergent** sur la vitesse maximale (5 contre 8 à 9 m/s) : le 5 est un choix de modèle.
- Expérience en laboratoire (voir 1.2) : les joueurs qui allaient intercepter une passe à 10,8 m/s couraient en moyenne à 6,2 m/s entre la frappe et le point d'interception ; à 13,3 m/s de passe, 9,0 m/s (écart-type 0,9 à 1,5). Il s'agit de la vitesse moyenne de départ à l'arrivée, pas de la pointe.

**2.3 Rayon couvert pendant le vol : calcul de la fiche, à valider.**
Hypothèse : réaction 0,7 s, puis accélération constante de 5 m/s², plafonnée à 8 m/s, départ à l'arrêt. Distance parcourue après la réaction : 1 s de vol utile = 2,5 m ; 1,5 s = 5,6 m ; 2 s = 9,6 m ; 2,5 s = 14 m. Une passe à 12 m/s sur 20 m dure 1,7 s : un défenseur immobile n'atteint un point de la trajectoire qu'à environ 2,5 m de lui à l'instant de la frappe. Un défenseur déjà lancé à 5 à 6 m/s couvre nettement plus. Ce calcul est celui de la fiche, pas une donnée publiée.

**2.4 Allonge, jambe tendue, tacle glissé : non trouvé.** Aucune source sérieuse : les pages trouvées sont des blogs ou des pages de boutique, non retenues. On peut seulement dire qu'un joueur de 1,80 m tend le pied à environ 1 m de son centre (hypothèse de la fiche, sans source) : à marquer « sans source » si elle est employée.

**2.5 Toucher (dévier) contre intercepter (garder) : non trouvé.** Les définitions de fournisseur existent (Opta compte l'interception quand le ballon est repris ; la fiche 03 de la Recherche statistiques n'a pas trouvé de seconde famille), mais aucune mesure de la part de touches qui donnent un ballon gardé. Le moteur peut la modéliser sans chiffre sourcé.

**2.6 Anticipation et vitesse de la passe : probable.** Dans l'expérience du 1.2, plus la passe est rapide, moins les défenseurs tentent l'interception et moins ils la réussissent. Une étude de futsal citée de seconde main (distance initiale du défenseur à la balle) va dans le même sens, sans chiffre ([Lancaster, page d'actualité, 2026](https://www.lancaster.ac.uk/psychology/about-us/news/how-fatigue-shapes-world-cup-interceptions)) : **à vérifier**, source secondaire.

### Question 3. Les modèles publiés

- **Spearman (2017, 2018) : les articles eux-mêmes n'ont pas été lus.** Les liens trouvés mènent à des articles d'autres auteurs. Ce qu'on a lu, ce sont des reprises, qui s'accordent entre elles :
  - temps d'arrivée = temps de réaction + temps de course jusqu'au point, avec accélération puis vitesse plafonnée ; la probabilité d'arriver à temps est une logistique de ce temps (écart-type 0,45 s dans le code lu) ([code lu](https://www.github.com/Friends-of-Tracking-Data-FoTD/LaurieOnTracking/blob/master/Metrica_PitchControl.py) ; [Rios-Neto et al.](https://salabufmg.github.io/assets/pdf/papers/obso.pdf), 2022 environ, année non lue) ;
  - une fois sur place, un joueur contrôle le ballon à un taux λ = 4,3 par seconde dans le code lu et dans arXiv 2504.18250 (3,99 chez Rios-Neto : **les sources divergent**), soit 0,2 à 0,25 s de contrôle en moyenne ; gardien : trois fois plus (12,9) ; l'avantage du défenseur κ = 1,72 dans l'article de Spearman, ramené à 1 dans le code ;
  - ballon à vitesse moyenne constante (15 m/s), traînée ignorée chez Rios-Neto.
- **D'où viennent ces paramètres** : de Spearman, ajustés sur des données de suivi dont la fiche n'a pas lu la description (**non trouvé**) ; le 0,7 s et le 5 m/s sont des réglages, pas des mesures de joueurs.
- Wu et Swartz ([« A New Metric for Pitch Control… »](https://www.sfu.ca/~tswartz/papers/pitch_control.pdf)) : 10 matchs du championnat chinois 2019, 7 901 passes voulues, 6 826 réussies (86 %), 1 075 « interceptées » ; leur modèle prend vitesse maximale 9,2 m/s, accélération 5,0 m/s², temps de contrôle 0,5 s, balle à 18 m/s. Ils classent comme « interceptée » toute passe non réussie : les 1 075 incluent les passes sorties ou trop longues. La page ne donne pas de temps d'interception ni de distance à la ligne de passe.

### Question 4. Ordres de grandeur réels

- **Interceptions par équipe et par match : 7,4 à 9,6** selon le championnat (première division, 2023-24, fiche 03 de la Recherche statistiques, une seule famille de fournisseur) ; Opta, par joueur de champ ayant joué tout le match, 1,5 à 1,7 en Ligue des champions, soit 15 à 17 par équipe (calcul de la fiche 01, approximatif). Les deux chiffres ne concordent pas : **fourchette réelle 7 à 17**, définition différente à vérifier.
- **Passes contrées dans les 0,4 premières secondes** : environ 3,0 à 3,12 % des passes, Bundesliga, 840 386 passes (fiche 02, D13), soit 13 à 15 par équipe.
- **Passes ratées** : 77 à 86 % réussies (fiche 04), donc 14 à 23 % ratées, soit environ 60 à 110 passes sur 425 à 475 par équipe.
- **Part des pertes de balle due aux passes coupées en vol : non trouvée.** Les modèles lus (xPT, forced-turnover de la CMU sur 502 matchs de MLS 2023, 23 % de pertes forcées dans les 5 s après une pression) ne séparent pas l'interception des autres pertes ([diapositives CMU](https://www.stat.cmu.edu/cmsac/sure/2025/showcase/soccer_tracking/slides.html), 2025).
- **Calcul de la fiche** : 7 à 17 interceptions sur 60 à 110 passes ratées, soit une part de **7 à 28 %** des passes ratées ; l'écart est large à cause des définitions. Le moteur donne 87 %. Cette fourchette est un calcul, pas une donnée publiée.

## Ce qui varie

- D'un championnat à l'autre : interceptions de 7,4 (Italie) à 9,6 (France) par équipe et par match, 10 à 30 % d'écart (fiche 03).
- D'un fournisseur à l'autre : la définition de l'interception et de la passe contrée change le compte ; deux familles donnent 7 à 10 contre 15 à 17.
- D'un niveau à l'autre : pointes de vitesse et réaction proviennent de clubs de première et deuxième division et d'étudiantes ; elles baissent probablement en bas de l'échelle (non mesuré ici).
- Du poste : latéraux 8,8 m/s de pointe, défenseurs centraux 8,1 m/s ; accélération maximale plus forte chez les défenseurs centraux (5,35) que chez les milieux de côté (4,78) sur un seul club.
- De la fatigue : sans effet significatif sur les tentatives d'interception dans l'expérience du 1.2.

## Ce que ça implique pour le jeu

Le signal (321 passes coupées en route, 87 % des pertes) est anormal : le réel est probablement de 7 à 28 % des passes ratées. Le moteur n'a pas à viser ce chiffre ; il doit reproduire les comportements ci-dessous, et le chiffre en découlera. Proposition, pour la spécification du moteur de match (chapitre 7 du doc, étape 1-2) :

1. **Un défenseur ne coupe que s'il arrive à temps.** Temps d'arrivée = réaction + course (accélération plafonnée, vitesse plafonnée), comparé au temps de la balle au même point. Réaction **0,6 à 0,75 s** (probable), accélération maximale **4,8 à 5,4 m/s²**, vitesse de pointe **7,9 à 8,8 m/s** (établi), vitesse de course habituelle vers un point d'interception **6 à 9 m/s** (laboratoire, une source). Le moteur ne doit jamais dépasser 9,2 m/s (le plus haut des modèles).
2. **La réaction commence à la frappe, pas à l'intention du passeur.** Un défenseur ne peut pas être « déjà en route » vers une passe qu'il n'a pas vue partir, sauf anticipation de la ligne (démarquage, joueur marqué) : à paramétrer par un temps de réaction réduit uniquement dans ce cas, **sans source** ; à valider.
3. **Le passeur choisit une ligne qu'aucun défenseur n'atteint à temps, ou renonce.** Il compare, pour chaque ligne, les temps d'arrivée des défenseurs et le temps de la balle ; il y ajoute une marge. Source du comportement : probable (géométrie de la ligne, adversaire dans les ±90°, fiche 02). Le **seuil de marge** n'a pas de source : fiche à ouvrir si on veut un chiffre.
4. **Plus la passe est rapide, moins elle est coupée.** Le passeur peut durcir sa passe quand un défenseur est près de la ligne (**non trouvé** comme mesure ; le lien vitesse-interception est probable, laboratoire). Vitesses de passe : 10 à 13 m/s au sol pour la construction, jusqu'à 15 à 16 m/s pour une passe décisive (Eredivisie) ; maximum 20 m/s pour une longue passe (fiche 02).
5. **Un défenseur qui touche ne garde pas toujours.** Le moteur doit séparer « toucher » (dévier) et « intercepter » (garder) ; aucune proportion n'est sourcée : à marquer **À VALIDER PAR RAPHAËL** si on en fixe une.
6. **Signal de contrôle, pas cible.** Sur un match de la graine 42, on attend, par équipe : 7 à 17 interceptions, environ 13 à 15 passes touchées dans les 0,4 s, 60 à 110 passes ratées. Au-delà de 25 à 30 interceptions par équipe, chercher un défaut (rayon couvert trop grand, réaction trop courte, passeur qui ne lit pas la ligne), pas régler un taux.

**Comment Raphaël vérifie** : lire dans la sortie du match le nombre d'interceptions par équipe et le nombre de passes ratées ; la part des interceptions parmi les passes ratées doit descendre vers 7 à 28 %. Il doit aussi pouvoir voir, sur une passe coupée, le défenseur qui part après un court délai et la trajectoire de la passe.

## Ce qu'on n'a pas pu établir

- Les articles de Spearman (2017, 2018) : non lus. Les paramètres (0,7 s, 5 m/s, 7 m/s², λ, κ) viennent de reprises ; l'origine des valeurs est **non trouvée**.
- La vitesse de passe par longueur (courte, moyenne, longue) et par hauteur (sol, lob) : **non trouvée**.
- La vitesse que le passeur ajoute quand un défenseur est près de la ligne : **non trouvée**.
- Le renoncement à une passe risquée : mesure **non trouvée**.
- L'allonge, la jambe tendue, le tacle glissé : **non trouvé**.
- La part des touches qui deviennent un ballon gardé : **non trouvée**.
- La part des pertes de balle due aux passes coupées en vol : **non trouvée** (seulement un calcul de la fiche).
- L'effet de l'anticipation sur le temps de réaction : **non trouvé**.
- Titre, auteurs et année de l'étude de laboratoire du 1.2 (seul le résumé a été lu) ; la date de l'article de Wu et Swartz ; celle de Rios-Neto et de la fiche xPT : non lues.
- La page de l'université de Lancaster est une page d'actualité qui cite des études sans les détailler : tous ses éléments sont de seconde main.
