# chef-game-director, board du 2026-12-13 : méthode de l'étape 2

Réponses rendues par l'agent, recopiées par le CEO depuis tour-1-reponses.md et tour-2-reponses.md.

## Tour 1 : position, sans voir les autres

POSITION : A, avec « protéger l'axe devant le but » en tout premier. C'est ce que B veut obtenir, mais formulé comme un principe à reproduire et non comme « faire baisser les 54 buts ».

POURQUOI :
1. Régler une défense incomplète, c'est régler ce qui sera défait. Chaque principe ajouté (duel au sol, tacle, jeu de tête) déplacera les buts et les tirs. 2.2e l'a montré : une correction au fil de l'eau a créé la passe de 1:27, qu'il a fallu corriger en 2.2h, qui a révélé les 54 buts. La méthode C produit ses propres sous-tâches.
2. Ce que le joueur regardera, c'est une défense qui a tous ses gestes. Tant qu'aucun défenseur ne se place entre le tireur et le but (155 tirs sur 155), le match n'est pas déséquilibré, il lui manque un geste. Ajuster des chiffres dessus ne dit rien du jeu final, et aucun choix tactique (bloc, pressing, marquage) ne sera lisible avant que ces gestes existent.
3. L'œil de Raphaël est le meilleur détecteur du projet (1:27 vient de lui, pas d'un test). A le garde pour ce qu'il fait le mieux, repérer un comportement qu'aucun vrai joueur n'aurait, et renvoie les compteurs à 2.6, là où la règle des 3 cycles les attend.

RISQUE PRINCIPAL : la frontière entre « défaut de logique » et « déséquilibre » est floue. Si elle n'est pas écrite, soit on retombe dans C sous un autre nom, soit on empile cinq principes sur des absurdités qui se masquent, et on arrive en 2.6 avec un match illisible et trois cycles brûlés d'avance. Risque secondaire : Raphaël teste pendant des jours des matchs à 50 buts, et son œil ne sert plus à rien.

CONDITIONS :
- L'axe devant le but passe en premier, avec sa source. La recherche est prête selon la fiche.
- Une définition écrite du défaut de logique, corrigé en route : un spectateur le voit à l'œil, sans compteur, et dit « aucun joueur ne fait ça ». Tout le reste va dans une liste d'anomalies chiffrées, notée et non traitée, qui alimente 2.6.
- Chaque principe est livré avec une scène à regarder (« à telle minute, le défenseur doit se replacer côté but »), jamais avec un chiffre à atteindre.
- Le match 42 est relevé après chaque principe, comme signal seulement.
- Le retard de 0,6 s du marqueur est classé avant de coder : s'il s'agit d'un défenseur qui ne réagit pas à une passe visible, c'est un défaut de logique et il se corrige en route.

CE QUI ME FERAIT CHANGER D'AVIS :
- Vers B : si, une fois l'axe protégé, la majorité des tirs partent encore sans défenseur entre le tireur et le but. La cause serait alors ailleurs, et empiler dessus serait aveugle.
- Vers C : si le CTO montre que les principes restants sont indépendants et ne déplacent pas les chiffres les uns des autres.
- Hors options : si le match reste irregardable après deux principes ajoutés, je demande un arrêt pour diagnostic.

CONFIANCE : moyenne. Forte pour A contre C, moyenne entre A et B, parce que la cause des 54 buts n'est qu'une hypothèse du CTO.

PROPOSITIONS LIBRES :
1. Un test de lisibilité tactique à l'aveugle, ajouté au verdict de fin de prototype.
   - Quoi : même graine, deux réglages opposés (par exemple bloc bas contre pressing haut). Raphaël regarde sans savoir lequel est lequel et doit le dire.
   - Intérêt réel : c'est le pilier du jeu, une tactique que le moteur respecte et que le joueur voit. Aujourd'hui le verdict « 22 agents ou zones » repose sur des tests chiffrés. Un moteur peut tous les passer et rester illisible, et alors les 22 agents ne valent pas leur prix.
   - Coût : une fiche et deux matchs, sans code, si le moteur lit déjà des réglages tactiques à l'étape 2. Je ne le sais pas ; sinon, à placer à la première étape où il les lit.
2. Des scènes à regarder extraites automatiquement.
   - Quoi : pour chaque tâche, un outil sort des événements du match les 5 à 10 instants où le nouveau principe agit, et la fiche de test y renvoie.
   - Intérêt réel : Raphaël vérifie en 5 minutes au lieu de chercher dans 90, et son œil va là où le comportement se joue. Les fiches restent courtes malgré l'empilement des principes.
   - Coût : une tâche de code, une fois (130 000 à 330 000 tokens). Hypothèse : la visionneuse permet déjà d'aller à un instant donné ; je ne l'ai pas vérifié.

Sources lues : fiche.md en entier ; memoire/suivi-des-etapes.md et memoire/questions-tranchees.md par recherche ciblée seulement. Aucun chapitre du doc de conception ouvert.

## Tour 2 : débat et étude des propositions

GAME DIRECTOR, tour 2

Sources lues : la fiche et tour-1-reponses.md en entier (471 lignes). Rien d'autre ouvert, rien tiré de la mémoire. Je n'ai pas vérifié le doc de conception ni le code.

DÉSACCORDS

1. Retard de 0,6 s du marqueur : je quitte le camp CTO / Opérations / Moneymaker et je rejoins la Recherche.
   - Le CTO, les Opérations et le Moneymaker le classent d'avance « défaut de logique ». Ils ont tort de le classer avant le diagnostic : la réaction retenue est de 0,7 s, donc un marqueur qui part 0,6 s après son joueur est dans le réel.
   - Depuis mon angle, raccourcir ce délai est dangereux. Si le défenseur rattrape son retard par des réflexes, la distance de marquage et le placement côté but ne changent plus rien, et ces choix du joueur deviennent du décor.
   - Ma réserve envers la Recherche : un vrai défenseur lit aussi le passeur, pas seulement le départ de son joueur. Si le diagnostic montre que le marqueur ignore une passe visible, c'est un principe d'anticipation à ajouter avec une source, pas un délai à réduire.
   - Donc : diagnostic sans code sur le match 42, on ne touche pas au 0,6 s avant que l'axe soit en place.

2. Point d'arrêt après l'axe : d'accord avec l'Avocat, le CMO et les Opérations sur le contrôle, contre « enchaîner directement ».
   - Sa forme est la fiche de test de l'axe elle-même : Raphaël voit, sur des scènes désignées, des défenseurs se placer entre le tireur et le but. Aucun seuil de buts.
   - Le CTO donne lui-même la raison : un tacle ou un duel ne se vérifie à l'écran que si un défenseur est là.
   - Contre le CMO et les Opérations sur l'étiquette B : « régler la cause des 54 buts » fait du chiffre le critère de passage. Les Opérations l'admettent en écrivant « quel que soit le nombre de buts », ce qui est A avec un point d'arrêt.

3. Fiche 2.2g + 2.2h avant tout nouveau code : d'accord avec la Production, avec une limite.
   - 2.2h est la cause supposée du saut ; l'œil de Raphaël doit passer dessus avant qu'on construise par-dessus.
   - « Rien de neuf » est trop large : la recherche sur l'axe et le diagnostic sans code partent en parallèle. Seul le code attend.

4. Frontière défaut de logique / ajustement chiffré : contre le Moneymaker (le CTO seul) et contre les Opérations (« en cas de doute, en 2.6 »).
   - La phrase est validée une fois par Raphaël. Le CTO classe ensuite au quotidien et note chaque classement dans le suivi.
   - En cas de doute, la scène va dans la fiche suivante de Raphaël, pas en 2.6 : une absurdité visible enterrée jusqu'à 2.6 est le masquage que tout le monde craint.
   - La meilleure formulation est celle de l'Avocat, je l'adopte à la place de la mienne : « un comportement qu'aucun vrai joueur n'aurait, constatable sur un seul match = logique ; un écart de fréquence sur un lot = chiffré ». J'y ajoute le cas du CTO : un principe ajouté qui ne se voit pas à l'écran est un défaut de logique.

Autre désaccord, de fait : Bon Sens et la Recherche chiffrent le relevé de 100 matchs à 8 minutes. Avec la correction du CTO (100 matchs en 1 h 45), c'est faux. Le relevé doit tenir sur le match 42 et 10 à 20 graines, ou attendre P14.

CE QUE JE CONCÈDE

- À la Recherche : le 0,6 s (voir point 1). Ma condition du tour 1 le classait trop vite.
- À la Recherche et à la Production : ma liste de A était une liste de gestes plus un seul principe de placement. Couverture, cadrage vers l'extérieur et tenue de la ligne sont ce que les consignes tactiques feront varier ; sans eux, la défense n'est pas « complète » pour un jeu de tactique. Je n'ai pas vérifié ce que le doc de conception en dit.
- Au Supporter : son match témoin fixe coûte moins que mon extraction automatique et peut commencer tout de suite.
- À l'Avocat : A sans point d'arrêt et sans règle de comptage des cycles reporte le risque sur 2.6 sans le traiter.
- À la Vision : des scènes scriptées tiennent mieux qu'un renvoi à « la minute 1:27 du match 42 », qui se déplace dès qu'une règle change le déroulé de la graine.

POSITION FINALE : A, modifiée sur deux points.
- Le 0,6 s n'est plus un défaut à corriger en route, à cause de l'argument de la Recherche (réaction de 0,7 s, compensation par le placement).
- La fiche de l'axe devient un point d'arrêt explicite, à cause de l'argument de l'Avocat et de la dépendance décrite par le CTO.

VOTE : A, sous cette forme, dans l'ordre.
1. Fiche commune 2.2g + 2.2h par Raphaël ; en parallèle, recherche sur l'axe et diagnostic sans code du match 42.
2. Frontière écrite (formule de l'Avocat) validée par Raphaël ; inventaire des principes fermé (P16).
3. Principe « protéger l'axe et le but », avec sa source.
4. Point d'arrêt : fiche de l'axe validée à l'œil, sans seuil chiffré. Si les tirs partent encore sans défenseur dans le cône, arrêt pour diagnostic avant 2.3.
5. 0,6 s réexaminé seulement à ce moment, avec une source.
6. 2.3, 2.4, 2.5 : un principe, une fiche, une scène, un relevé de signaux noté et jamais visé.
7. Critères du verdict et comptage des 3 cycles écrits avant 2.6.

PROPOSITIONS

- P1 : oui si la liste reste courte (8 lignes au plus) et s'ajoute à la fiche par principe ; c'est l'œil de Raphaël mis en méthode.
- P2 : oui ; match témoin tout de suite, extraction automatique ensuite. Hypothèse non vérifiée : la visionneuse sait aller à un instant donné.
- P3 : oui si c'est le CEO qui écrit la ligne, pas Raphaël ; les ratés d'aujourd'hui ne se recréent pas.
- P4 : oui ; rien à montrer tant que la défense ne défend pas.
- P5 : oui si le critère est « on comprend pourquoi le but est arrivé », pas « c'est joli » ; à fusionner avec P10 dans la fiche du verdict.
- P6 : oui si l'axe garde sa fiche propre (point d'arrêt) et si chaque correction de logique faite en route est signalée dans la fiche suivante.
- P7 : oui, en priorité ; en scènes scriptées qui décrivent un comportement attendu, pas un instant d'un match entier.
- P8 : oui ; le board complet se garde pour le verdict de fin de prototype.
- P9 : oui si c'est le même fichier que P16, pas un second ; il dira aussi sur quoi chaque consigne tactique peut agir.
- P10 : oui, à la première étape où le moteur lit des consignes tactiques (je ne sais pas si c'est le cas à l'étape 2) ; jugement à l'aveugle par Raphaël et mesure de la Vision ensemble.
- P11 : oui, maintenant ; le point d'arrêt de l'axe se juge sur le cône, autant le voir. Outil de diagnostic seulement, hors jeu.
- P12 : oui si c'est noté sans jamais corriger dessus, et dimensionné sur le match 42 plus 10 à 20 graines tant que le lot prend 1 h 45.
- P13 : oui si le CTO confirme un surcoût faible par tâche ; limite à écrire : couper une règle seule ne montre pas les effets combinés.
- P14 : oui, avant 2.6 au plus tard, avec empreinte identique avant et après ; sinon chaque cycle coûte une demi-journée à Raphaël.
- P15 : oui si les critères du verdict incluent ce qui se voit (P5, P10), pas seulement des tests chiffrés ; à valider par Raphaël.
- P16 : oui ; avec couverture, cadrage, tenue de la ligne et compensation, chaque ajout validé par Raphaël et sourcé.
- P17 : oui, sans bloquer le code de l'axe ; ce repère sert à lire les signaux et 2.6, pas à fixer une cible.
- P18 : oui ; hors de mon angle, coût nul.
- P19 : oui, donc rien avant le verdict ; hors de mon angle.
