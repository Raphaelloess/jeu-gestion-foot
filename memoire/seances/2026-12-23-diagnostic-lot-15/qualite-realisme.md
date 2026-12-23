# Diagnostic du lot 15 allumé : causes de comportement (2026-12-23, sans code)

Contrôleur de réalisme. Copie du dépôt dans `/tmp/d15/repo` (rien modifié dans `/home/user/jeu-gestion-foot/jeu`). Lot 15 allumé (13 options), équipes égales, graines 3 à 8 (119 fautes, 391 tirs, 350 en lot 14b), notes du porteur sur 3 et 7 (111 tirs), scène `s153` (empreinte `43a3.c04f.d277` = le LISEZMOI) et `s158-partenaires`. Repères : table 05 (L1-L3, L20-L24) ; ce qui n'y est pas est dit « sans source ». Rien n'est réglé, aucun chiffre n'est une cible. Décision déjà prise (étalonner une fois) : je ne propose pas de recalibrer.

## 1. Penaltys : 28 % des fautes dans la surface du fautif (20 % sur mes 6 matchs : 24 sur 119)
- Cause : le défenseur tacle dans sa surface comme ailleurs. `TaclerEtDribbler.cs` (R80, R102, R184) ne connaît pas la surface ; seuls « couvert ou dernier » et la chance de la situation décident. 17,5 % des duels au sol ont lieu dans la surface (170 sur 969 ; 14 % en lot 14b) et la faute y est plus fréquente qu'ailleurs : 14,1 % par duel (24 sur 170) contre 13,4 % de 16,5 à 35 m et 9,9 % plus loin.
- Vu : graine 3, min 9,9 (pas 5966), A7 tacle 10 dans sa surface, penalty ; min 16,8, A3 sur 11, penalty ; min 29,2, A5 sur 10, penalty. 17 des 24 victimes en surface sont les n° 10 et 11 ; 13 des 15 fautes relues (graines 5 à 8) tombent moins de 1,5 s après la réception du ballon. 9 des 24 viennent du dribble du porteur (0,2 s après sa réception).
- Réel : un défenseur qui a le ballon face à lui dans sa surface contient, recule, bloque le tir, et ne tacle au sol qu'en dernier recours (source à demander). Penaltys réels : ~0,3 par match pour les deux équipes (mon ordre de grandeur, sans source dans `recherche/`).
- Secondaire : le penalty marqué à 54 %, 26 % hors cadre (9 sur 35) : le coefficient de dispersion ×4 du lot 14b, posé pour des tirs de jeu, s'applique à un ballon posé à 11 m (réel : 75-90 % marqués, fiche 10 §2).
- Bien : le penalty tel quel est juste (surface vidée à 9,15 m, gardien sur sa ligne, tireur = meilleur `tir`, scène `s153`).

## 2. Corners : 1,35 au lieu de 4,6-5,7 ; aucun défenseur ne sort le ballon
Sur 6 matchs : 145 sorties de but, 130 après un tir non cadré, 12 après un arrêt repoussé, 3 autres ; **0 après un défenseur**. Quatre comportements manquent :
- **Dégagement** : R53 envoie toujours le ballon vers le centre du but adverse (`LePorteurDecide.cs`, `Degager`). Sur 350 dégagements, aucun visé à plus de 25 m de l'axe ; 39 sortent, tous en touche ; aucun derrière la ligne. Réel : sous pression devant son but, le défenseur envoie en touche ou en corner (source à demander).
- **Tir contré** : le ballon est posé à l'arrêt près du contreur, vers le tireur ± l'éventail (`TirEtGardien.cs`, `Contrer`). 57 contrés, 0 derrière la ligne. Réel : un tir dévié garde sa vitesse et part en tous sens, une part notable finit en corner (source à demander).
- **Centres** : 0 centre de jeu ouvert en lot 14b, 1 par match en lot 15 (un coup franc). Pas de centre dévié ni dégagé de la tête en corner.
- **Tacle** : un tacle gagné donne le ballon au défenseur (compteur toujours 0).
- À côté : `touche` 8 par match et `six_metres` 24 par match (réel connu : bien plus de touches, moins de six mètres ; aucune ligne dans la table 05, à demander).

## 3. Rouges : 0,70 par équipe en lot (14 dont 12 deuxièmes jaunes) ; sur mes 6 matchs 9 rouges dont 8 deuxièmes jaunes
- Cause 1 : le carton suit la nature de la faute, sans tolérance : 34 cartons pour 119 fautes (29 %) ; faute par derrière 16, attaque prometteuse 12, occasion nette 6. Le dribble battu puis fauché « par derrière » est un jaune à chaque fois. Réel : jaunes 1,6-2,4 pour 10,7-13 fautes (environ 15 à 18 %), un arbitre laisse passer beaucoup de fautes ; les Lois du jeu visent la faute imprudente ou tactique, pas tout contact de dos (à faire confirmer).
- Cause 2 : le joueur averti ne change pas. Graine 7 : B4 jaune à 48,5 puis deuxième jaune à 53,9 (par derrière) ; B5 deuxième jaune à 63,7 ; B3 expulsé en graine 8 min 40. Ce sont toujours les défenseurs qui font face à 10 et 11. Réel : un joueur averti temporise, le coach le remplace.
- Cause 3 : rien de plus ne ramène un rouge : la faute dans la surface en occasion nette donne un jaune (penalty), mais sans R202 le rouge revient (1,55 par équipe, ablation du LISEZMOI).

## 4. Tirs : 29 à 33 par équipe, 2,4 fois le réel
Par possession (`Possessions`, 6 matchs) : 179 possessions par équipe (réel 100-153) et 17 % finissent en tir (réel 8,8-9,8 %). Médiane : 14 s, 3 à 4 passes. 89 % des possessions qui finissent en tir commencent sur une récupération (interception 33 %, tacle 30 %, ballon libre 26 %), 6 sur 357 après le gardien.
- **Le défenseur ne ferme pas la ligne de tir** : 88 % des tirs sans défenseur dans le triangle tireur-poteaux (compteur lot 14 b, graine 3), le plus proche à 3,3 m ; 81 % des tirs (90 sur 111) au premier choix après la réception (`possession_pas` ≤ 10). Réel : un défenseur ou un milieu qui revient se met dans la ligne, le tir est contré ou précipité (fiche 10 §3 : jusqu'à 42 % contrés quand le passage est encombré).
- **Le milieu ne revient pas, ne suit pas le coureur** : 85 % des tirs viennent des n° 10 et 11 (302 sur 357) ; les milieux n'arrivent pas, ceux d'en face ne les suivent pas (déjà dans l'audit 3, causes 1 à 4 du §3, non corrigées).
- **Aucune valeur du ballon gardé** : un tir à p 0,04-0,07 bat une passe notée 0,03-0,05 (graine 3 pas 11779, 8066 ; graine 7 pas 12861, 32947). Réel : à vérifier (part des tirs sous 0,05 d'xG, demande Recherche).
- **Tirs trop proches et trop libres** : la moitié des tirs entre 6 et 18 m (53 sur 75, graine 3) pour une qualité estimée moyenne de 0,3 (réel moyen ~0,10 : à confirmer par la Recherche). Le gain de qualité vient de la défense absente, pas du tireur.
- **Coup franc direct jamais tiré (0 sur 192)** : la note d'une passe à un partenaire dans la surface vaut 0,4-0,65 (graine 3 pas 353 : passe 0,556, centre 0,445, tir 0,013 ; graine 7 pas 7173 : centre 0,608, tir 0,111), comme si le receveur tirait seul. Réel : part des coups francs tirés ou centrés et leur taux de but : sans source dans la table 05 (à demander). La valeur de suite ignore le mur, les défenseurs, le gardien.

## 5. La part cadrée remonte (39 % à 52 %)
- Composition : penaltys 74 % cadrés (9 % des tirs), têtes au but 43 % (10 %) ; avec des tirs de jeu à 40 % on obtiendrait 43 %, soit un tiers de la hausse.
- Reste, **non isolé** : les tirs de jeu passent de 40 % à 50 % cadrés et de 23 % à 16 % contrés (81 contrés en lot 14b, 51 en lot 15 sur les mêmes graines). Écart de 2,7 écarts-types, 6 matchs : un signal, pas une cause. Pistes (hypothèses) : dix contre onze pendant 23 min, mur et placement de R208/R209 qui déplacent des défenseurs, rebonds R204 (seulement 6 reprises sur 83 repoussés). À isoler par ablation sur 20 graines avant tout lot.

## 6. Ordre des lots de correction (par poids ; chacun avec son interrupteur, éteint par défaut)
1. **Défense de la surface et du tir** : contenir au lieu de tacler dans la surface ; fermer la ligne tireur-but et revenir. Touche penaltys, rouges, tirs, buts. Source : Recherche (questions a, b, h).
2. **Où va le ballon quand on défend** : dégagement vers la touche ou le corner, tir dévié qui garde sa vitesse, centres de jeu ouvert. Touche corners, touches, six mètres. Source : questions c, d, e, f.
3. **Cartons** : tolérance et mémoire de l'avertissement (jeu plus prudent, remplacement). Touche rouges. Source : question g.
4. **Valeur du ballon gardé et circulation 7/8** (suite de l'audit 3) : touche tirs, coup franc direct, centres de coup franc. Source : questions h, i.
5. **Dispersion du penalty** séparée du tir de jeu. Touche la part marquée. Petit poids.
6. Part cadrée : ablation d'abord (R209, R211), pas de lot.

## 7. Demandes à la Recherche
a. Penaltys par équipe et par match, part des fautes dans la surface. b. Fréquence du tacle au sol d'un défenseur dans sa surface, fautes par duel dedans et dehors. c. Origine des corners (tir dévié, centre dévié, dégagement, arrêt). d. Destination des dégagements sous pression. e. Vitesse et direction d'un tir contré, part finissant en corner. f. Touches et six mètres par match. g. Part des fautes sanctionnées, jaune tactique ou imprudent, part des rouges qui sont des deuxièmes jaunes, conduite d'un joueur averti. h. xG moyen d'un tir, part des tirs sous 0,05, tirs en première intention. i. Buts par coup franc centré et par coup franc direct selon la distance.

## Ce qui est réussi (à ne pas casser)
Mise en place du penalty (surface vidée, gardien sur sa ligne), mur à 9,15 m, exclusion sans remplaçant, ligne `carton` avec motif, arrêt au bout des bras qui repousse, 29 scènes d'avant inchangées, empreintes du LISEZMOI retrouvées.

## À VALIDER PAR RAPHAËL
Si le défenseur, une fois averti, doit jouer plus prudemment (le doc ne tranche pas) ; si la tolérance de l'arbitre est un comportement du monde (réglable par ligue) ou fixe. Aucune des deux options n'a de source dans `recherche/`.

## Comment vérifier
`cd jeu && ./simu match --graine 3` suivi des 13 options du LISEZMOI, puis lire dans `sorties/matchs/match-3.journal.jsonl` les lignes `faute`, `carton`, `degagement`, `ballon_mort` ; les scripts d'analyse sont dans `/tmp/d15/` (`fautes.py`, `ctx.py`), non gardés dans le dépôt.
