# Équipe Art et Audio

Dirigée par `chef-direction-artistique`. Tout ce que ses agents ont dit, mot pour mot, séance après séance. Ce fichier est fabriqué à partir de `memoire/seances/` : on ne le modifie pas à la main.

## 2026-12-10 : que construire en premier

### Le Directeur artistique (`chef-direction-artistique`)

### Tour 1 : position, sans voir les autres

POSITION : B, avec une visionneuse de diagnostic jetable : pastilles, ballon, lignes de bloc.

POURQUOI :
1. « Crédible » n'est pas défini dans le doc. Hypothèse : Raphaël en juge à l'œil. Le moteur est le seul chantier qui se vérifie par l'image ; la boucle en texte se vérifie sans rien dessiner.
2. Agents ou grille de zones ne donnent pas la même image : vingt-deux pastilles en mouvement continu, ou des séquences sur des zones. La vue du match, donc la capture de la page boutique, attend ce verdict.
3. Une version texte jouable invite à polir des tableaux dont les règles bougeront : mon angle mort.

RISQUE PRINCIPAL : la visionneuse devient par inertie l'apparence du jeu, et l'œil juge la fluidité du mouvement plutôt que la justesse du football.

CONDITIONS : visionneuse sans soin, équipes distinguées par forme et couleur, aucune mission Art avant le verdict. Critère d'arrêt, chiffres proposés : cinq cycles de correction au plus sur les étapes 1 et 2 ; puis, sur dix matchs à graine fixe, Raphaël reconnaît sans explication au moins huit comportements d'une liste de dix écrite à l'avance (le bloc coulisse vers le ballon), et les cibles statistiques du chapitre 7 sont tenues. Sinon, plan de repli.

CE QUI ME FERAIT CHANGER D'AVIS : un test à l'aveugle où Raphaël distingue moins de sept fois sur dix un moteur correct d'un moteur volontairement déréglé : l'œil ne serait pas un instrument fiable.

CONFIANCE : moyenne

### Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- `chef-operations` : rejeu « en texte ». Hauteur, largeur, compacité d'un bloc sont des formes : illisibles en texte, donc invérifiables par Raphaël.
- `chef-supporter` : « ça ressemble à du foot ou pas ». Sans appels, pressing ni gardien, c'est non par construction. Il faut une question fermée.
- `chef-cmo`, `chef-moneymaker` : publier la visionneuse. Des pastilles de diagnostic ne disent pas de quel jeu il s'agit, et la première capture diffusée fixe l'apparence.
- `chef-avocat-du-diable` : « presque rien ». Il confond conséquences et placement : hauteur de ligne, compacité, coulissement se voient dès l'étape 1.

CE QUE JE CONCÈDE :
- Avocat du diable : gardien provisoire, et arrêt par stagnation plutôt que mon plafond de cinq cycles.
- `chef-bon-sens`, `chef-recherche` : pas de cible de buts aux étapes 1 et 2.
- `chef-cmo` : ses paires à réglage unique valent mieux que ma liste de dix comportements.

POSITION FINALE : B maintenue, critère modifié par ces trois arguments.

VOTE : B. Raphaël lance deux commandes : un match rejoué en pastilles (équipes distinguées par forme et couleur, lignes de bloc affichables) ; 1 000 matchs avec tableau réussi/raté. Mesures : dix paires, même graine, un réglage changé, nommé au moins huit fois ; indicateurs hors buts dans les fourchettes de la Recherche. Arrêt : trois cycles consécutifs sans test gagné supplémentaire (chiffre proposé) déclenchent le repli. Aucune mission Art, aucune capture publiée avant le verdict.

## 2026-12-13 : board methode etape 2

### chef-direction-artistique

### Tour 1 : position, sans voir les autres

POSITION : A, avec « protéger l'axe devant le but » comme premier principe ajouté. C'est déjà le premier de la liste de A, donc en pratique A et B arrivent au même endroit.

POURQUOI :
1. « Aucun des 155 tirs n'a de défenseur de champ entre le tireur et le but » n'est pas un chiffre anormal. C'est une image absurde, du même ordre que la passe de 1:27. Dans la visionneuse, on voit un tireur seul face au gardien, 155 fois. Selon la règle de A, c'est un défaut de logique qu'on corrige tout de suite. Pas besoin de l'option B pour le traiter en premier.
2. Avec C, chaque correction change ce que Raphaël voit d'une version à l'autre (2.2e a créé la passe de 1:27). Il ne peut plus comparer deux matchs, parce que la référence visuelle bouge à chaque tâche. Avec A, le comportement de la défense devient stable et complet. On peut alors juger un match en le regardant : où sont les défenseurs quand le tir part, qui ferme l'angle.
3. De mon côté, ni la vue du match finale (art-match) ni ses codes visuels (marquage, pressing, faute) ne peuvent être dessinés tant que la liste des comportements défensifs n'est pas close. A donne cette liste plus tôt que C.

RISQUE PRINCIPAL : sous A, avancer plusieurs principes alors que les matchs à 54 buts restent illisibles. Si les tirs sans opposition continuent, Raphaël ne pourra pas voir à l'écran si le duel au sol ou le tacle (2.3) fonctionnent, parce qu'il n'y aura presque jamais de défenseur au contact du tireur.

CONDITIONS :
- Ce qu'on corrige en route ne se limite pas aux bugs de code : tout comportement absurde à l'image en fait partie (joueur seul devant le but, passe aberrante, marqueur immobile).
- Chaque fiche de test donne à Raphaël un moment précis du match, ce qu'il doit voir et ce qui serait faux. Il ne doit jamais avoir à lire un nombre de buts pour juger.
- Aucun travail de mon équipe sur la vue du match finale avant le verdict de fin de prototype (22 agents ou repli par zones). Le rendu dépend de ce choix. Je m'impose cette limite, puisque polir trop tôt est mon angle mort.

CE QUI ME FERAIT CHANGER D'AVIS : si, une fois l'axe protégé, le CTO montre que les 54 buts viennent surtout du retard de 0,6 s du marqueur, et que ce défaut touche aussi le duel, le tacle et le jeu de tête. Dans ce cas, B se défend, en réglant d'abord ce retard.

CONFIANCE : moyenne. Les arguments de moteur relèvent du CTO ; je juge depuis ce qui se voit à l'écran.

PROPOSITIONS LIBRES :

1. Un calque « lecture défensive » dans la visionneuse HTML, qu'on active ou coupe. Il ajoute trois choses :
   - le cône du tir (du tireur aux deux poteaux) au moment de la frappe, avec en contour épais les défenseurs qui s'y trouvent ;
   - un fil entre chaque marqueur et son joueur marqué, en trait plein s'il est à moins d'un mètre, en pointillé s'il a du retard ;
   - un repère de la réaction de chaque défenseur (le moment où il démarre).
   Les formes portent le sens, pas seulement la couleur (contour, plein ou pointillé), pour rester lisible en thème clair et sombre.
   Intérêt réel : Raphaël a trouvé lui-même la passe de 1:27 en regardant. Avec ce calque, il verrait directement les deux causes supposées des 54 buts (axe non protégé, marqueur parti 0,6 s après son joueur), puis il vérifierait chaque principe ajouté sous A sans lire le code ni un tableau. Le calque reste un outil de diagnostic, il ne fait pas partie du jeu : il n'affiche aucune note cachée.
   Coût : une tâche de code de la Technique sur la visionneuse (environ 130 000 à 200 000 tokens d'après les coûts constatés), et une légende courte définie par art-match (quelques milliers de tokens).
   Moment : maintenant, avant 2.3. Après 2.6, il arriverait trop tard pour être utile.

2. Une planche des « images fausses » de l'étape 2 : une page qui recense chaque comportement absurde repéré (passe de 1:27, tir sans opposition, receveur qui attend), avec pour chacun le match, la minute, ce qu'on voit, ce qu'on devrait voir et la source football. La planche est tenue par le CEO dans la mémoire ; mon équipe n'en écrit pas une ligne.
   Intérêt réel : c'est une liste de vérification visuelle qu'on rejoue à chaque principe ajouté. On voit ainsi tout de suite si une correction en a cassé une autre, comme 2.2e l'avait fait. Elle sert aussi aux cycles de 2.6, où compte la règle des 3 cycles.
   Coût : quasi nul, quelques lignes par anomalie dans un fichier mémoire tenu par le CEO, sans agent dédié.

### Tour 2 : débat et étude des propositions

chef-direction-artistique, tour 2

DÉSACCORDS :

1. Le retard de 0,6 s du marqueur. Je suis en désaccord avec le CTO, Opérations et Moneymaker, qui le classent d'avance comme un défaut de logique. Je suis plus proche de Recherche, avec une nuance liée à ce qu'on voit à l'écran. Le chiffre de 0,6 s ne dit pas à lui seul si c'est un défaut. Il faut regarder où se trouve le marqueur quand le receveur démarre.
   - S'il est déjà placé côté but, à bonne distance, et qu'il part 0,6 s après, l'image est juste : c'est ce que fait un vrai défenseur, et la réaction retenue le 13 est de 0,7 s.
   - S'il est planté au mauvais endroit et regarde partir la passe, l'image est absurde. Mais dans ce cas, c'est le placement qui manque (le principe de l'axe), pas le délai.

   Raccourcir le délai donnerait un défenseur qui démarre au même instant que l'attaquant, sur chaque action. À l'écran, on verrait des pantins reliés par un fil, et un passionné le remarque en une minute. Opérations dit qu'une variable « corrigée en dix minutes » serait un défaut de logique. C'est précisément le genre de rustine qui a produit la passe de 1:27. Ma position : le diagnostic du CTO sans toucher au code d'abord, et aucune modification du délai sans source.

2. Le point d'arrêt après l'axe. Je suis avec l'Avocat du diable, le CMO et Opérations, contre Production et le Game Director qui enchaînent directement. L'arrêt ne coûte qu'une fiche de test, qu'on ferait de toute façon. Il consiste à vérifier une image, pas un chiffre : sur le match 42, aux moments des tirs, est-ce qu'au moins un défenseur se trouve dans le cône entre le tireur et les poteaux ? C'est mon argument du tour 1 : tant que le tireur est seul, le duel et le tacle de 2.3 n'apparaîtront presque jamais à l'écran, et la fiche de 2.3 serait invérifiable. Le CTO le dit lui-même dans son point 3. Il doit donc accepter l'arrêt qui en découle.

3. Faire passer la fiche commune 2.2g + 2.2h avant tout nouveau code. Production a raison, et j'ajoute un usage. Cette fiche est l'image « avant » du principe de l'axe : même graine, mêmes minutes, tireur seul. Si on la saute, Raphaël n'aura rien à comparer quand l'axe arrivera. Elle doit noter deux ou trois moments précis (graine et minute) qu'on revérifiera après l'axe.

4. Qui fixe la frontière entre défaut de logique et ajustement chiffré. Je suis en désaccord avec Moneymaker, qui veut que le CTO tranche seul. Je suis aussi en désaccord avec la règle d'Opérations, « dans le doute, en 2.6 ».
   - L'œil de Raphaël est le meilleur détecteur du projet (la passe de 1:27). La définition doit donc être validée une fois par Raphaël, comme le demande l'Avocat.
   - Je reprends la phrase de Bon Sens, en ajoutant le côté visible : « un défaut de logique se décrit par ce qu'on voit sur un seul match, avec la graine et la minute, sans aucun chiffre de lot ».
   - Ensuite, le CTO classe chaque cas dans la fiche de mission. Dans le doute, la décision revient à Raphaël, pas à 2.6 : un comportement absurde envoyé en 2.6 reste à l'écran pendant des semaines de tests.

CE QUE JE CONCÈDE :
- À Recherche : ma proposition de calque (P11) prévoyait de tracer le fil marqueur-marqué en pointillé « s'il a du retard ». Cela revient à graphiquement qualifier de faute un délai qui peut être normal. Je corrige : le calque montre le délai tel quel (marque de départ, durée), sans aucun code qui signifie « mauvais ». Il montre, il ne juge pas.
- À l'Avocat, à Opérations et à Production : la lenteur ressentie vient surtout du nombre de fiches à tester. Elle se règle par P6, pas par un changement de méthode.
- À Bon Sens, à Production et à Opérations : ce board aurait dû être un comité restreint.
- Le calque (P11), le relevé de signaux (P12) et les scènes extraites (P2) se recouvrent. On doit en faire un seul ensemble, pas trois outils séparés.

POSITION FINALE : maintenue (A), précisée sur deux points. J'ajoute un point d'arrêt visuel après l'axe, à cause de l'argument 3 de l'Avocat, que le CTO confirme dans son propre point 3. Je retire le pointillé « retard » du calque, à cause de l'argument 2 de Recherche.

VOTE : A, sous cette forme :
1. La fiche 2.2g + 2.2h passe en premier et sert d'image « avant ».
2. Diagnostic du CTO sans modifier le code, pour séparer l'axe et le délai du marqueur.
3. Le principe « protéger l'axe et le but », avec sa source.
4. Arrêt : vérification à l'œil, sur le match 42, des défenseurs dans le cône aux mêmes moments, sans seuil chiffré.
5. 2.0b, puis 2.3a-b, 2.3c, 2.4 et 2.5, avec une fiche par principe.
6. Pendant tout ce temps, on ne corrige en route que ce qui se décrit par une image d'un seul match. Le reste va en 2.6.

PROPOSITIONS :
- P1 : oui. Je la fusionne avec ma planche des images fausses : une seule liste tenue par le CEO, une ligne par défaut (graine, minute, ce qu'on voit, ce qu'on devrait voir, source). C'est la grille de lecture que Raphaël coche à chaque fiche.
- P2 : oui. Les moments à regarder doivent être choisis par le programme, pas cherchés sur 90 minutes. Le match témoin fixe en est le point de départ. L'extraction automatique peut attendre l'outil de P12.
- P3 : oui, si c'est la même ligne que P1 (graine et minute) et pas un second carnet. Les images « avant » d'un moteur qui ne sait pas défendre ne se recréent pas après coup. Aucun travail de capture ni de mise en forme avant le verdict.
- P4 : oui. Aucun visuel de communication n'est utile tant qu'on ne sait pas si la vue du match montre 22 agents ou des zones.
- P5 : oui, si le critère juge le moteur dans la visionneuse brute, sans calque ni habillage : un passionné dit pourquoi le but est arrivé. Il ne doit pas juger un rendu, qui n'existera qu'après le verdict.
- P6 : oui, si chaque fiche par principe renvoie à 3 à 5 moments précis (P2) et à la liste P1. Une fiche groupée mais sans repères reviendrait à faire chercher Raphaël dans le match.
- P7 : oui. Chaque image fausse de P1 devient une scène rejouée à chaque fusion. C'est la version automatique de la planche, et elle empêche le retour d'un défaut du type 1:27.
- P8 : oui. Cette question ne touchait pas mon angle avant les propositions libres.
- P9 : oui, avec une colonne de plus, « ce qu'on doit voir à l'écran ». Cette colonne servira plus tard de cahier des charges à art-match pour les codes visuels (marquage, faute, pressing).
- P10 : oui, au verdict, si le moteur lit déjà les consignes. C'est le test de lisibilité le plus juste pour le pilier tactique : si Raphaël ne distingue pas un bloc bas d'un pressing haut à l'aveugle, aucun habillage ne le rattrapera.
- P11 : oui, maintenue, avant 2.3 et dans la même tâche que P12. Le calque affiche ce que P12 mesure : le cône du tir avec les défenseurs qui s'y trouvent en contour épais, le fil marqueur-marqué, la marque de départ de chaque défenseur. Le sens passe par la forme et non par la seule couleur, en thème clair et sombre, et le calque se désactive. C'est un outil de diagnostic. Il ne fait pas partie du jeu et n'affiche aucune note cachée.
- P12 : oui. C'est la mesure que le calque P11 rend visible. Les relevés sont notés comme des signaux, jamais visés.
- P13 : oui, si le coût reste celui d'un réglage par principe. De mon côté, cela permet de comparer deux images sur la même graine, avec et sans la règle : c'est l'avant/après le plus lisible pour Raphaël.
- P14 : oui. Revoir une scène ou un match témoin à chaque principe suppose des lots rapides. Une régression d'un facteur 10 doit passer en priorité.
- P15 : oui. Pas d'avis visuel, mais le verdict décide ensuite de toute la vue du match. Il doit être écrit avant de voir les chiffres.
- P16 : oui, si chaque principe a un critère « terminé » qui se voit à l'écran (« au moment du tir, un défenseur ferme l'angle »). Une liste figée me donne aussi enfin l'inventaire des comportements défensifs qu'il faudra rendre lisibles.
- P17 : oui, si on consulte d'abord l'index des recherches web et si la licence des données est vérifiée. Sans repère réel, le cône de P11 montre une absence sans rien à quoi la comparer.
- P18 : oui. Le coût est nul, et cela permettra de chiffrer ce que coûte une tâche de visionneuse comme P11.
- P19 : oui. Et pas de visuel boutique par mon équipe avant le verdict. Le jour venu, chaque ressource (police, pictogramme, son) aura sa licence vérifiée avant la page.
