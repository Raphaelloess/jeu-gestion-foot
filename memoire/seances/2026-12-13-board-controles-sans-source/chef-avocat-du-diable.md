# chef-avocat-du-diable (Tour 1, 2026-12-13)

ATTAQUE : A ne sort pas de l'absence de source, il la cache. Une source qualitative donne le sens d'un effet (« un ballon rapide se contrôle moins bien »), jamais sa taille. Pour coder A, il faut fixer combien la vitesse, la hauteur, l'orientation et la pression pèsent. Ce sont des coefficients sans source, et plus nombreux que les cinq de R59. A, c'est C avec davantage de chiffres inventés, présentés comme sourcés. Et A corrige probablement la mauvaise pièce.

POURQUOI :
1. **Le contrôle n'est pas la cause principale.** Sur la graine 42, 470 passes n'arrivent pas (1 307 − 837), mais seulement 73 réceptions sont ratées. Même avec 0 % de contrôle raté, on passerait d'environ 64 % de passes reçues à environ 70 %, encore loin de 77 à 86 %. Le vrai signal est ailleurs : 530 contrôles après interception en un match, ce qui veut dire des centaines de pertes du ballon. C'est un défaut de passe ou de défense, pas de contrôle. Ce qui ferait tomber l'objection : une ventilation des 470 passes non reçues (ballon intercepté, sorti, mal dosé, receveur ratant le contrôle) montrant que le contrôle en explique plus de 30 %. Je relève aussi que la fiche donne 848 réceptions mais 837 passes reçues. L'écart n'est pas expliqué.
2. **La vérification de A est circulaire.** « On vérifie que le taux reste plausible face au taux de passes réussies », cela revient à régler les coefficients jusqu'à ce que les passes aient l'air justes. C'est viser un chiffre, ce que le principe du 2026-12-12 interdit. Ce qui ferait tomber l'objection : un critère d'acceptation qui ne dépend d'aucun total.
3. **B est mal posé, C ne règle rien.** B oppose « payant » à « rien ». Or des données d'événements gratuites existent probablement : le jeu de données ouvert de StatsBomb (type d'événement « Miscontrol », réception « Incomplete ») et le jeu Wyscout publié en 2019 dans Scientific Data. **Je n'ai pas vérifié cette disponibilité. Ce sont des souvenirs, pas des lectures du dépôt.** Les abonnements des fournisseurs coûtent très probablement bien plus que 300 € par mois. Cela reste à chiffrer, mais je doute que B payant survive. C garde la pénalité de −0,25 sur un ballon venant d'un adversaire, qui produit les 43 % de contrôles ratés. Avec C, « provisoire » devient permanent : il n'y a ni date ni déclencheur de révision.

RISQUE PRINCIPAL : dans un an, le contrôle repose sur six causes modélisées, « sourcées » par des guides de coaching, avec une douzaine de coefficients que personne ne peut défendre. Les passes ratées restent trop nombreuses parce que la cause était dans la passe et l'interception. Raphaël ne peut rien vérifier : une fiche de test ne montre pas qu'un coefficient de hauteur est juste.

CONDITIONS :
- Diagnostic d'abord : ventiler les passes perdues par cause sur 3 graines, avant de toucher au contrôle.
- Chaque coefficient de A est marqué « sans source » dans les specs, comme en C. Pas de blanchiment.
- La Recherche (ou un agent qui peut télécharger) compte dans les données ouvertes les « Miscontrol » et les réceptions « Incomplete » par match et par équipe. Cela donne un repère d'ordre de grandeur, pas une cible.
- Pour Raphaël, un test lisible : un ballon lent au sol sans pression se contrôle presque toujours, et un ballon aérien rapide sous pression rate visiblement plus souvent. Il vérifie le sens des effets, pas un taux.
- Le contrôle raté doit déclencher le pressing (comportement sourcé D3 et D10), au lieu de faire partir le ballon à 2 m au hasard. La conséquence compte plus que le taux.

CE QUI ME FERAIT CHANGER D'AVIS : deux résultats.
- Si la ventilation montre que les contrôles ratés font plus de 30 % des passes perdues, A redevient prioritaire.
- Si les données ouvertes donnent un nombre de pertes au contrôle par équipe et par match, A peut être réglé sur un ordre de grandeur réel, et B payant devient inutile.

CONFIANCE : moyenne. Les calculs sur la graine 42 sont solides. L'existence des données gratuites est à vérifier.

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md et /home/user/jeu-gestion-foot/recherche/statistiques/04-passes-controles-choix.md. Je n'ai pas lu le texte de R59 lui-même (une recherche dans /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md a seulement retourné sa mention dans une ligne de relecture). Je m'appuie sur la formule recopiée dans la fiche. Rien ne vient de la mémoire.

# chef-avocat-du-diable (Tour 2)

DÉSACCORDS

- **Consensus (chef-recherche, chef-cto, chef-moneymaker, chef-bon-sens, et moi au tour 1)** : tout le monde s'appuie sur les données ouvertes de StatsBomb et de Wyscout, et personne ne les a lues. L'unanimité repose sur un souvenir partagé, pas sur une source.
- **chef-bon-sens** : sa condition préalable est déjà remplie, puisque R58 et 2.2d sont fusionnés. Son propre critère de changement d'avis est atteint : les contrôles ratés après interception restent à 43 %, au-dessus de son seuil de 30 %. Son calcul du cas typique (p = 0,562) décrivait le défaut R58, qui est corrigé, et le taux n'a pas bougé. Le diagnostic « mauvais étage » ne tient plus pour ce taux. C'est le malus de −0,25 qui est en cause.
- **chef-moneymaker** : « A corrige les ballons perdus à la chaîne que voit l'acheteur » est faux. Le contrôle raté du receveur ne pèse que 13 % des pertes liées aux passes. A ne touche pas les 87 % restants.
- **chef-game-director** : « le hasard dans l'écart du geste », c'est le dé déplacé ailleurs. L'ampleur de cet écart est un coefficient sans source. Son critère « 30 % de ratés attribuables en revoyant l'action » dépend de l'œil de celui qui revoit.
- **chef-cto** : son étape 5 compare nos taux aux données ouvertes. Or, comme le dit chef-recherche, notre « raté » (ballon parti à 2 m) n'est pas une perte de balle. La comparaison serait fausse dès le départ.

CE QUE JE CONCÈDE

- Le CEO a fait la ventilation demandée. Pour le receveur, elle me donne raison (13 %, sous mon seuil de 30 %). Mais les 227 reprises ratées après un contre ou une interception sont bien des contrôles. Le contrôle compte donc plus que je ne le disais.
- L'écart entre 848 et 837 est expliqué.
- chef-cto : remplacer le raté au hasard par une touche qui garde la vitesse du ballon ne dépend d'aucune source chiffrée. C'est à faire d'abord.
- chef-moneymaker : rejeter B payant tient, faute de budget.
- chef-recherche : il faut aligner les définitions avant tout chiffre.

OBJECTIONS ENCORE DEBOUT

1. **(Peut tuer)** Les données ouvertes n'ont été lues par personne. *Test :* la Recherche ouvre le dépôt, confirme les événements « Miscontrol » et « Ball Receipt », la licence commerciale, et le nombre d'événements par condition.
2. **(Peut tuer)** Comparer des taux par condition (pression, hauteur), c'est viser un chiffre à une maille plus fine. *Test :* Raphaël tranche par écrit si un taux réel conditionnel compte comme un « comportement sourcé ». Sinon, on ne vérifie que le sens des effets.
3. **(Fragilise)** La pression de StatsBomb est un oui ou non noté par un analyste. Notre pression R35 est continue. Le seuil qui les relie sera un coefficient sans source. *Test :* une définition de ce seuil écrite et marquée « sans source ».
4. **(Fragilise)** Les 321 passes coupées en route ne relèvent pas du contrôle, et le comité ne les traite pas. *Test :* une tâche parallèle sur le choix et la trajectoire des passes, avec sa propre source.
5. **(Fragilise)** 27,5 % des passes lobées sont encore touchées dans les 0,4 s. Le défaut R58 n'est pas fini pour les ballons aériens. *Test :* comparer ce taux à un repère réel pour les passes hautes.
6. **(Détail)** chef-game-director veut quatre causes visibles en 2D. L'orientation du corps n'est pas visible si la vue n'affiche que des points. *Test :* vérifier que la vue 2D affiche l'orientation.

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md, /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/tour-1-assemble.md. Rien ne vient de la mémoire.
