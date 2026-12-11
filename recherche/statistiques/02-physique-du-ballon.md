# Quels repères réels pour simuler un ballon de taille 5 qui roule et vole ?

RÉPONSE COURTE : le ralentissement au sol n'est pas constant. Les essais de roulement donnent environ 0,4 + 0,17 × v m/s² (modèle d'exemple, surface synthétique), soit 0,8 à 1,0 m/s² vers 2,5 m/s. L'air ajoute environ 0,009 × v² m/s² (traînée Cd ≈ 0,17), soit 2 m/s² à 15 m/s. Le ralentissement constant de 1,5 m/s² du jeu est donc trop fort à basse vitesse et beaucoup trop faible à haute vitesse. Aucune mesure de roulement sur herbe naturelle de match, sèche ou mouillée, n'a été trouvée : cette partie reste à valider.
ÉTABLI LE : 2026-12-11

## Les faits

Source par source. Un seul cadre par chiffre ; rien n'est de mémoire.

**Roulement (essais de laboratoire et de terrain)**
- Gabrielsen, Institut norvégien de recherche en bâtiment, 2004, [Ball Roll](https://www.isss-sportsurfacescience.org/downloads/documents/A7ZD60AH55_Gabrielsen_Ball_Roll.pdf.pdf). Il s'agit de méthodes d'homologation de surfaces (UEFA, FIFA, EN 12234). Le ballon part d'une rampe, la distance de roulement doit être de 5 à 8 m (UEFA, limite 8,0 m) et la perte de vitesse entre deux portes de 0,4 à 0,75 m/s (FIFA), soit 6,0 à 10,6 m de roulement. Surfaces testées : six pelouses synthétiques, trois herbes naturelles, une synthétique en laboratoire ; la fiche ne donne aucun résultat par surface. Aucun résultat sec contre mouillé.
- [Ball Roll Behavior, ISSS](https://www.isss-sportsurfacescience.org/downloads/documents/ZPKPAJJUWY_Ball_Roll_BehaviorKS.pdf) (sans date lue). Une rampe de 1 m donne au ballon 3,20 m/s mesurés. Modèle : décélération = a + b × v, avec a = 0,40 et b = 0,17 dans l'exemple, à régresser pour chaque surface. La limite UEFA de 0,7 m/s entre portes correspond à environ 0,8 à 1,0 m/s² vers 2,5 m/s.
- Rouler jusqu'à l'arrêt depuis 3,2 m/s en 8 m revient à une moyenne d'environ 0,64 m/s² (calcul de la fiche). Cela reste un essai à basse vitesse.
- Une étude de Penn State sur deux pelouses synthétiques (2012) donne 6,1 à 10,5 m de roulement ([rapport](https://plantscience.psu.edu/research/centers/ssrc/documents/soccer-ball-roll-report.pdf/@@download/file/soccer-ball-roll-report.pdf)). Elle ne donne ni vitesse de départ ni herbe naturelle.
- Loughborough, [thèse McLaren 2014](https://dspace.lboro.ac.uk/2134/17265) : sur synthétique intérieur, la distance de roulement baisse quand la hauteur de fibre monte (R = −0,967). Aucune valeur sec/mouillé.

**Traînée de l'air**
- Goff, Carré et al., [étude sur la traînée d'un ballon](https://eprints.whiterose.ac.uk/id/eprint/98035/1/1-s2.0-S1877705812016414-main.pdf) (Procedia Engineering) : Cd ≈ 0,17 pour un ballon sans rotation entre 15,6 et 19,3 m/s (Re ≈ 2,2 à 2,8 × 10⁵), d'accord avec la soufflerie ; diamètre 0,218 m, masse 0,424 kg, section 0,0375 m², air 1,2 kg/m³. Vitesses de match de 4,5 à 31 m/s. La crise de traînée (le Cd chute) se situe vers 14 m/s : en dessous, le Cd est plus fort.
- Calcul de la fiche : décélération de l'air = ½ ρ Cd A v² / m ≈ 0,009 × v² avec Cd = 0,17. À 15 m/s : environ 2,0 m/s². À 30 m/s : environ 8 m/s². Le Cd à 30 m/s n'a pas été lu : à vérifier, donc 8 m/s² est un ordre de grandeur.

**Vitesses**
- Tir : coup de pied d'instep maximal de 22 joueurs d'académie d'un club anglais de première division, 26,7 ± 6,5 m/s (Sinclair et al., 2014, [manuscrit](https://uhra.herts.ac.uk/id/eprint/4937/1/Accepted_Manuscript.pdf)). Ce n'est pas un tir de match.
- Passes en match, club suédois de première division 2021, suivi optique Signality, passes filtrées (≥ 0,8 s) : vitesse initiale moyenne 16,2 m/s, « décélération » moyenne 7,93 m/s² ([arXiv 2210.16474](https://arxiv.org/pdf/2210.16474)). La fiche ne sépare pas courtes et longues, ni sol et air.
- Passes réussies, club américain de deuxième division, suivi STAT Sports à 10 Hz, 371 passes : vitesse moyenne de la passe (du départ à la réception) 11,0 à 12,4 m/s, écart-type 3,5 à 4,5 ([Frontiers 2022](https://www.frontiersin.org/journals/sports-and-active-living/articles/10.3389/fspor.2022.1019990/pdf)). Formule de vitesse non lue.

## Distance d'arrêt d'une passe au sol (calcul de la fiche)

Modèle : a(v) = 0,40 + 0,17 v + 0,009 v² (roulement de l'exemple synthétique + air, sans rotation). Intégration numérique au pas de 1 m/s, précision de l'ordre de 1 m. Comparaison avec le modèle actuel du jeu (a = 1,5 constant, distance = v²/2a).

| Vitesse de départ | Distance d'arrêt (modèle réel) | Distance d'arrêt du jeu actuel (1,5 m/s²) |
|---|---|---|
| 10 m/s | environ 29 m | 33 m |
| 15 m/s | environ 45 m | 75 m |
| 20 m/s | environ 59 m | 133 m |

Lecture : le jeu actuel est proche du réel à 10 m/s mais roule 1,6 à 2,3 fois trop loin à 15 et 20 m/s. Le coefficient b × v (ralentissement croissant avec la vitesse) n'a été lu que pour une surface synthétique : sur herbe naturelle, a et b seraient plus forts. Un roulement sur herbe plus fort raccourcit ces distances.

## Ce qui varie

- Surface : synthétique contre herbe naturelle, hauteur de l'herbe ou de la fibre (distance de roulement plus courte quand l'herbe est plus haute). Seule la tendance est lue.
- Vitesse : le ralentissement augmente avec la vitesse, via le terme en v et l'air.
- Suivi : la « décélération » de 7,93 m/s² du suivi optique mélange sans doute sol, air, passes lobées et le début de la réception. Elle contredit un roulement au sol de 1 à 3 m/s² : ne pas l'utiliser comme ralentissement de roulement.

## Ce que ça implique pour le jeu

Fourchette proposée (à valider contre le moteur) :
- Roulement au sol sec : a = 0,5 à 0,8 + 0,15 à 0,25 × v (m/s²), donc environ 0,6 à 1,0 m/s² à 1 m/s et 3 à 5 m/s² à 15 m/s avec l'air. À valider : herbe naturelle non mesurée.
- Air : 0,008 à 0,010 × v² m/s² (balle sans rotation, Cd 0,17 à 0,20).
- Distance d'arrêt visée : passe à 10 m/s environ 25 à 30 m ; à 15 m/s environ 35 à 45 m ; à 20 m/s environ 45 à 60 m (écart de calcul à discuter selon l'herbe).
- Vitesses de départ : passe réussie 10 à 13 m/s en moyenne ; passe longue ou lobée jusqu'à 20 m/s ; tir jusqu'à 25 m/s (maximum en conditions d'essai à 26,7 m/s). Les vitesses de passe courte et de transversale lobée n'ont pas de chiffre sourcé.
- Spécification concernée : `ballon.frottement` (R10 à R16) et sorties (R63 à R67), à reprendre par `design-technique`.

## Ce qu'on n'a pas pu établir

- Résistance au roulement sur herbe naturelle de match, sèche et mouillée : aucune valeur lue. Les essais lus concernent surtout le synthétique ou ne donnent pas les résultats par surface.
- Vitesses distinctes d'une passe courte (10 à 15 m), d'une passe longue au sol, d'une transversale lobée, d'un tir en match : non trouvées. Vitesse d'arrivée au receveur : non trouvée directement ; la vitesse moyenne de 11 à 12 m/s s'entend du départ à la réception.
- Distance typique d'une passe ratée qui sort : aucune étude lue.
- Cd au-dessus de 20 m/s et effet de la rotation : non lus.
- Il n'y a pas de seconde source indépendante pour le coefficient de roulement ni pour le Cd : pas de seuil ferme avant croisement.
