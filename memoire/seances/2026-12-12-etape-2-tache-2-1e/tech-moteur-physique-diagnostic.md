# tech-moteur-physique : diagnostic 2.1e, étape 0 (2026-12-12, lancé sur Opus)

Vérifié par le CEO : graine 42 `7964.a4e2.508c` ; le script donne 1 100 passes au sol, 453 prises (41,2 %), A 97, B 77.

Rapport rendu (mot pour mot) :

Diagnostic 2.1e, étape 0, graine 42 (empreinte 7964.a4e2.508c retrouvée). Je n'ai modifié aucun fichier de code ni de test.

**Constat principal.** Les courses du receveur font rater 180 passes au sol sur 1 100. La plus grosse cause est ailleurs : 291 passes sont coupées dès le pas de la frappe.

**Méthode.** Le journal ne contient pas le point d'accès. Je l'ai donc reconstruit à partir des trames avec la formule de R57 : départ arrêté, point gardé une fois trouvé, réaction de 3 pas. La reconstruction tient la route : le joueur passe bien à 0,15 m ou 0,37 m de ce point, et la trajectoire prévue du ballon s'écarte de la trame de 0,24 m au plus.

## TABLEAU (les 20 premières passes au sol que le visé ne prend pas)

Les temps se comptent depuis le pas du choix. « Vit » est la vitesse du visé quand le ballon passe à son point. « Dmin » est la distance la plus courte au ballon, calculée en continu.

| Pas | Visé | Eu par | Estimé | Ballon | Réel | Vit | Dmin | Cause |
|---|---|---|---|---|---|---|---|---|
| 17 | A11 | B7 | 2,29 | 2,30 | – | 5,5 | 3,21 | E, coupée avant son point |
| 124 | B11 | A7 | 1,40 | 1,40 | 0,80 | 3,8 | 1,71 | **A** |
| 164 | A2 | A10 | sans point | | | 4,9 | 2,6 | E, partenaire |
| 168 | A11 | A11 | sans point | | | 2,5 | 2,0 | D |
| 335 | B11 | B11 | 1,33 | 1,50 | 1,30 | 4,9 | 1,21 | D |
| 373 | A10 | B11 | – | | | 1,7 | 5,1 | E, coupée au départ |
| 394 | B10 | A10 | – | | | 4,1 | 18,3 | E, coupée au départ |
| 399 | B10 | B10 | 1,17 | 1,30 | 1,30 | 4,2 | 1,75 | D |
| 422 | B11 | A3 | 3,36 | 3,40 | 2,80 | 6,9 | 1,67 | E, coupée avant son point |
| 474 | A6 | B9 | 0,00 | 0,60 | 0,10 | 2,3 | 1,55 | **A** |
| 534 | B10 | A7 | – | | | 4,7 | 1,3 | E, coupée au départ |
| 684 | B11 | A7 | 1,50 | 1,70 | – | 4,1 | 10,5 | E, coupée avant son point |
| 718 | A11 | B4 | 1,79 | 1,80 | 1,20 | 2,9 | 2,02 | **A** |
| 895 | A10 | B8 | 1,34 | 1,50 | 1,20 | 4,2 | 9,91 | E, coupée avant son point |
| 907 | B11 | B11 | 3,29 | 3,30 | – | 5,4 | 1,03 | D |
| 1106 | A10 | B4 | 1,43 | 1,60 | 1,60 | 4,6 | 7,04 | E, coupée avant son point |
| 1145 | B10 | A8 | – | | | 4,9 | 17,4 | E, coupée au départ |
| 1185 | A10 | B5 | 3,57 | 3,60 | – | 7,0 | 0,91 | E, coupée avant son point |
| 1474 | A9 | B6 | 0,92 | 1,20 | 1,80 | 2,6 | 1,43 | **B** |
| 1511 | B10 | A9 | 0,89 | 0,90 | 0,30 | 3,1 | 1,75 | **A** |

## RÉPARTITION (tout le match 42)

- **Passes au sol réussies : 453 sur 1 100 (41,2 %).** Ce sont celles que le visé prend avec un contrôle réussi. En comptant tout partenaire, l'issue `recue` fait 567 sur 1 100 (51,5 %).
- **647 passes ratées :**

| Cause | Nombre | Détail |
|---|---|---|
| A, dépasse son point | 97 | |
| B, en retard | 77 | |
| C, traversé entre deux pas | 6 | |
| D, contrôle raté | 35 | |
| E, coupée au pas de la frappe ou au suivant | 291 | 230 par un adversaire, 61 par un partenaire non visé |
| E, coupée par un adversaire avant son point | 124 | 66 fois, le visé y était à temps |
| E, aucun point d'accès | 9 | |
| E, autre | 8 | un partenaire passe devant |

- **Plainte de Raphaël (A + B + C = 180)** : 28 % des ratées, 16 % des passes au sol.

## CE QUE ÇA DIT pour la règle 2.1e

1. **A est bien le défaut décrit par Raphaël.** Exemple au pas 124 : B11 estime 1,40 s pour un ballon à 1,40 s. Il court déjà vers le point à 3,5 m/s, donc il y arrive en 0,80 s. Sans freinage, il le dépasse à 5,4 m/s. Freiner à 6 m/s² lui demande v²/12 = 2,4 m. Quand le ballon passe, il est à 2,43 m du point, et A7 récupère la balle. Le chiffre qui le montre : quand le visé arrive avec 0,5 s d'avance ou plus, 74 passes sont ratées contre 43 réussies. Avec moins de 0,2 s d'avance, c'est 19 ratées contre 88 réussies.

2. **La marge seule ne suffit pas, et peut même aggraver A.** Au sol, le point d'accès est par définition le premier point où l'estimation dit « à temps ». L'avance estimée est donc presque toujours entre 0 et 0,1 s. Sur les cas A, elle vaut 0,10 s en moyenne, alors que l'avance réelle vaut 0,54 s. Avec une marge sur l'estimation en départ arrêté, B11 (avance estimée 0,00 s) attaquerait et dépasserait encore son point. Seuls 33 cas A sur 97 attendraient avec une marge de 0,1 s, et 11 sur 97 avec 0,2 s. Sans marge, la règle 2.1d recopiée fait toujours attendre vers un ballon au sol.

3. **Il faut corriger B, c'est-à-dire l'estimation.** Exemple au pas 1474 : A9 court à 4,0 m/s dans le sens opposé à son point. En départ arrêté, il estime 0,92 s pour un ballon à 1,20 s. En réalité, il doit d'abord freiner (0,67 s) puis repartir : il arrive en 1,80 s, 0,6 s après le ballon, et B6 intercepte. Sur les 77 cas B, 32 partaient à l'opposé, et la composante moyenne de leur vitesse vers le point n'est que de 0,41 m/s. Le point gardé (l. 187) ne se corrige jamais. Proposition **À VALIDER PAR RAPHAËL** :
   - un temps d'accès « lancé », qui compte la vitesse actuelle ;
   - puis la marge appliquée à ce temps ;
   - le cas échéant, un nouveau calcul du point quand le joueur se voit en retard.

4. **C est négligeable** : 6 cas. Ce n'est pas une priorité.

5. **Hors de ma spécialité, à signaler au CTO (`tech-moteur-ia`, `qualite-realisme`).**
   - 291 passes sont touchées au pas de la frappe ou au suivant. La distance médiane entre le passeur et celui qui touche le ballon est de 0,77 m : un presseur à moins de `controle.rayon` coupe tout. Cette cause pèse plus que A + B + C réunies.
   - Le choix des passes, ou une exception dans R58, est à revoir.

FAIT : J'ai classé, d'après le journal, les 647 passes au sol ratées du match 42, et détaillé les 20 premières.
FICHIERS :
- J'ai ajouté le script de preuve `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/diagnostic_passes_sol.py`, selon la leçon « une preuve par programme se garde dans le dépôt ». La consigne parlait de /tmp et d'un script temporaire : à toi de décider s'il reste ou si tu le supprimes.
- Il existe aussi une copie de travail dans /tmp/diag21e/.
- Rien n'a changé dans jeu/.

COMMENT VÉRIFIER :
- Commande pour rejouer le match de la graine 42 : `cd jeu && ./simu match --graine 42`. On doit lire `Empreinte : 7964.a4e2.508c`.
- Ensuite, depuis la racine du dépôt : `python3 specs/moteur-de-match/calculs/diagnostic_passes_sol.py jeu/sorties/matchs/match-42.journal.jsonl 20`. On doit lire `prises par le visé (contrôle réussi): 453 41.2 %`, puis la ligne des causes, avec A 97 et B 77.
- Minute à regarder : 0:12 (pas 124 à 140), avec `./simu rejouer --graine 42`.
- Ce qu'on doit voir : B11 (carré) atteint le point de la passe au pas 135, le dépasse sans freiner, et se trouve à 2,4 m quand le ballon y passe au pas 140.
- Pour le chiffrer : `python3 specs/moteur-de-match/calculs/lire_journal.py jeu/sorties/matchs/match-42.journal.jsonl 124 142 B11`. Je l'ai lancé.
- `./simu nettoyer` a été lancé à la fin : il faut rejouer le match avant ces commandes.

À VALIDER PAR RAPHAËL : le temps d'accès « lancé » ; la marge appliquée à ce temps et sa valeur ; un nouveau calcul du point d'accès quand le joueur est en retard.

CE QUI RESTE :
- Coder la règle 2.1e, après la mise à jour de la spécification.
- Mesurer ce que coûte le freinage aux passes jouées « juste à temps ». Il faut faire jouer le moteur pour ça.
- Le cas des passes coupées au départ, qui n'est pas de ma spécialité.
- Je n'ai utilisé aucune information de la mémoire.
