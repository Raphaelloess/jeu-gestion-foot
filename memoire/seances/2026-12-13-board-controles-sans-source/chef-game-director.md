# chef-game-director (Tour 1, 2026-12-13, lancé sur Opus)

POSITION : A comme socle. Le hasard reste, mais seulement dans la précision du geste, pas comme pile ou face. Les coefficients encore sans source sont marqués comme en C. B n'est qu'une vérification après coup et ne bloque rien.

POURQUOI :
1. **Le tirage actuel ne se lit pas.** Dans le jeu, le joueur voit son milieu rater un contrôle et le ballon partir à 2 m dans une direction au hasard. Aucune cause n'apparaît à l'écran, il n'en tire rien et ne peut rien corriger. Le poids de la technique est trop faible : entre un joueur à 0,9 et un joueur à 0,5, l'écart n'est que de 8 points. Sur une saison, recruter un milieu technique ne change presque rien de visible. Ce choix devient du décor. Avec A, chaque raté a une cause qu'on voit : ballon trop rapide, reçu dos au jeu, adversaire collé, passe aérienne. Le joueur qui aime la tactique peut alors s'en servir. « Je relance court au sol, mes milieux reçoivent orientés, on ne perd plus le ballon à la relance » : voilà la conséquence lisible d'une consigne et d'un recrutement.
2. **Le raté doit raconter le football.** Les guides de coaching (fiche 02) décrivent un contrôle lourd qui part dans le sens de la course et déclenche le pressing adverse. Une direction tirée au hasard ne raconte rien. Un contrôle trop long vers l'avant, que l'adversaire vient chiper, donne au contraire une action qu'on revoit et qu'on raconte : « il a pressé sur la touche lourde ». Le hasard garde sa place, mais dans l'écart du geste (le ballon file un peu trop loin, un peu de côté), pas dans la question « réussi ou raté ». Cet écart grandit avec la difficulté et diminue avec la technique. On garde la surprise et l'imprévu, et on supprime l'arbitraire.
3. **Le ping-pong tue la lecture du match.** 43 % de contrôles ratés après une interception et 64 % de passes reçues : les possessions s'enchaînent comme au flipper, et ce chaos est exactement ce que Raphaël a vu. On ne peut lire aucune tactique dans un match où personne ne garde le ballon. Je suppose, sans l'avoir vérifié dans le code, que beaucoup de ces « interceptions » sont des déviations et non des réceptions. A oblige à les distinguer, alors qu'un tirage les met toutes dans la même formule.

RISQUE PRINCIPAL : un modèle trop clément ou trop déterministe. Si une même situation donne toujours le même résultat, le joueur trouve la consigne miracle (tout au sol, tout court), il ne rate plus rien et le match devient stérile. Autre risque : un modèle à six causes qui se croisent, aussi illisible qu'un dé.

CONDITIONS :
- Quatre causes au plus, et chacune doit se voir dans la vue 2D du match : vitesse, hauteur, orientation du corps, pression.
- Le raté prend une forme physique : touche longue dans l'axe de la course, avec une ampleur qui dépend de l'erreur, au lieu de 2 m au hasard.
- Une même passe difficile reçue par un joueur technique et par un joueur faible doit donner, sur une saison, une différence nette dans les pertes de balle.
- Des fiches de test que Raphaël regarde sur son Mac : la même passe à 10 puis à 20 m/s, reçue dos au jeu puis orienté, avec et sans adversaire au contact. Il doit voir le raté apparaître là où un entraîneur l'attendrait.
- Après le match, l'analyste peut dire « contrôle lourd sous pression », en interprétation et non en chiffre, pour respecter la règle « aucune vérité affichée ».

CE QUI ME FERAIT CHANGER D'AVIS : deux faits.
- Une source sérieuse qui montrerait que le taux de contrôle raté varie à peine avec la vitesse, la pression ou la hauteur, c'est-à-dire que c'est surtout du bruit. Le dé deviendrait alors le modèle fidèle.
- Ou bien, dans le test, si moins de 30 % des contrôles ratés sont attribuables à une cause visible quand on revoit l'action, A n'apporte rien de plus que C et je reviens à C, plus simple.

CONFIANCE : forte sur la direction (A, avec le hasard dans le geste). Moyenne sur le nombre de causes à modéliser.

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md, recherches dans /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md et /home/user/jeu-gestion-foot/recherche/statistiques/04-passes-controles-choix.md. Je n'ai rien tiré de la mémoire utilisateur.

# chef-game-director (Tour 2, lancé sur Opus)

DÉSACCORDS
- **chef-bon-sens** : sa première étape est déjà faite. R58 et 2.2d sont dans main, et le taux de 43 % est mesuré après ces corrections. Les passes touchées dans les 0,4 s sont tombées à 9,9 %, et ce qui reste vient surtout des passes lobées (27,5 %), donc de la passe, pas du contrôle. Son diagnostic « on corrige le mauvais étage » ne vaut plus pour les reprises après interception : 43 % de ratés sur un ballon qui vient d'un adversaire, c'est bien R59 et son malus de −0,25 qui les produisent.
- **chef-avocat-du-diable**, quand il dit que A n'est que C avec davantage de chiffres inventés : c'est vrai pour le poids des causes, faux pour ce que le joueur voit. Avec A, le raté devient une touche lourde dans l'axe de la course, qui déclenche le pressing (D3, D10). C'est un comportement sourcé, visible dans la vue 2D, et il ne demande aucun coefficient. C, lui, garde le ballon posé à 2 m dans une direction au hasard. La différence ne tient pas au nombre de chiffres, elle tient à ce qu'on lit à l'écran.
- **chef-cto** : je refuse d'ajouter cinq états d'un coup. Je maintiens quatre causes au plus, chacune visible à l'écran. La surface de contact se déduit de la hauteur et n'a pas besoin d'être modélisée.

CE QUE JE CONCÈDE
- À **l'avocat**, avec les faits du CEO : le contrôle raté du receveur ne pèse que 13 % des pertes liées aux passes. Le ping-pong que Raphaël a vu vient surtout des 321 passes coupées en route et des passes lobées. Mon argument 3 du tour 1 surestimait le rôle du contrôle. Je lui concède aussi sa critique du critère « plausible face aux passes réussies » : il est circulaire. Le critère d'acceptation doit porter sur le sens des effets, cause par cause, jamais sur un total.
- À **chef-recherche** : le coaching donne le sens d'un effet, pas son ampleur. Chaque coefficient porte donc la mention « sans source » tant que les données ouvertes ne l'ont pas chiffré. Je lui concède aussi qu'il faut aligner les définitions (notre raté contre la perte de balle des fournisseurs) avant toute comparaison.
- À **chef-cto** : le raté physique passe en premier, puisque c'est un petit changement qui ne dépend de rien d'autre.
- À **chef-moneymaker** : B payant est rejeté.

POSITION FINALE
Ma position est maintenue sur la direction, A avec le hasard dans le geste. Elle est modifiée sur la priorité, à cause de la ventilation du CEO (13 %) : le contrôle n'est pas le levier principal du chaos. Pour la fluidité, il faut d'abord trouver pourquoi 35 % des passes n'arrivent pas, et ce travail sort de ce sujet. Je retire aussi ma condition « moins de 30 % de ratés attribuables à une cause visible » comme seul test. Je garde la différence nette entre un joueur technique et un joueur faible : sans elle, recruter un joueur technique ne change rien.

VOTE : A + B gratuit, avec C comme valeur d'attente, dans cet ordre :
1. Raté physique : touche lourde dans l'axe, qui garde une part de la vitesse du ballon. Sur l'écran 2D, Raphaël doit voir le ballon filer devant le receveur, puis un adversaire venir le prendre.
2. En parallèle :
   - la Recherche compte les ratés dans StatsBomb Open Data et le jeu Wyscout de 2019, vérifie leurs licences et écrit la définition commune ;
   - un diagnostic séparé ventile les 454 passes interceptées ou contrées sur 3 graines.
3. R59 est réécrite en quatre causes au plus (vitesse, hauteur, orientation, pression), et le −0,25 est remplacé par un temps de préparation trop court sur un ballon dévié. Chaque valeur est sourcée par les données ouvertes, sinon marquée « sans source ». Raphaël vérifie sur un banc d'essai que le taux de raté monte avec chaque cause, et qu'un joueur technique perd nettement moins de ballons qu'un joueur faible.
4. B payant : non.

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md et /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/tour-1-assemble.md. Je n'ai rien tiré de la mémoire utilisateur.
