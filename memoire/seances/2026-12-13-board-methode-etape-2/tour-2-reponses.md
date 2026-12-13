# Board du 2026-12-13 : méthode de l'étape 2, tour 2 réuni

Les douze réponses du tour 2, telles que chaque chef les a rendues, sous son nom. Vote : A pour les 11 votants (le CMO et les Opérations passent de B à A avec un point d'arrêt comportemental après l'axe).

## chef-game-director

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

## chef-cto

CTO, tour 2. Lu : la fiche, le document du tour 1 en entier, et le code par recherche ciblée (rien lancé, aucun match rejoué).

### Réponses aux trois points attendus

**1. Le retard de 0,6 s du marqueur : ce n'est pas un bug, la Recherche a raison. Je retire mon classement du tour 1.**
- Le 0,6 s est l'écart entre deux règles voulues et sourcées : tout joueur attend 7 pas (0,7 s) avant de partir vers le ballon (2.2e), le receveur visé part au pas suivant la frappe (2.2h). 0,7 − 0,1 = 0,6.
- Les tests de 2.2h l'affirment noir sur blanc : receveur au pas P0 + 1, adversaire au pas P0 + 7 (`jeu/tests/Match.Agents/TestsDuReceveurVise.cs`, règle dans `jeu/src/Match.Agents.Physique/CourseAuBallon.cs` ligne 267).
- Ce délai ne porte que sur « partir vers le ballon ». La cible de marquage (R78) est recalculée à chaque pas sur la position réelle du marqué, sans délai. Je l'ai lu dans le code, pas observé sur le match 42.
- Le vrai manque est donc de placement, comme le dit la Recherche. R78 ne fait qu'une part du chemin vers le point de marquage, et un membre de la ligne défensive ne bouge que latéralement (`jeu/src/Match.Agents.Decision/LaLigneLeMarquageLaCouverture.cs`).
- Nuance sur la fiche : R78 place déjà le point de marquage « du côté de son propre but ». Ce qui n'existe pas, c'est le placement face au porteur et la fermeture de l'angle de tir.
- Seule question ouverte, pour la Recherche et pas pour le code : 0,7 s est-il le bon temps pour un marqueur qui voit la passe se préparer ?

**2. Duels et tacles de 2.3 sur scènes isolées : oui, l'outil existe.**
- 70 situations dans `jeu/donnees/situations/`, avec positions et gestes imposés.
- Raphaël les voit avec `./simu situation <nom>`, qui ouvre la visionneuse ; les tests les rejouent.
- 2.2h a déjà été vérifiée ainsi (S11, S23, S47).
- Limite : une scène prouve que le geste est juste quand la situation se présente, pas qu'elle se présente en match. La fréquence en match reste liée à l'axe.

**3. Ce qui existe déjà pour P7, P12, P13.**

| Proposition | Existe | Manque |
|---|---|---|
| P7 (non-régression) | Les 70 situations, leurs empreintes de référence (`jeu/tests/references/empreintes-agents.json` et cinq fichiers « avant »), les graines 1, 42, 43, 2026 et 18 rejouées, `./simu verifier` | La règle « chaque constat de Raphaël devient une situation ». Je n'ai pas vérifié que la passe de 1:27 a la sienne. |
| P12 (relevé de signaux) | Buts, tirs, tirs cadrés, distance des tirs dans `jeu/src/Mesures/Catalogue.cs` ; `./simu lot` avec `--matchs`, `--premiere-graine`, `--seulement` | Tirs avec défenseur dans le cône, tirs contrés, écart marqueur-marqué. Le « 0 sur 155 » vient d'une analyse à la main. |
| P13 (interrupteurs) | Quatre interrupteurs « à l'ancienne » (ligne de passe, contrôle, receveur visé, filtre avant le receveur) dans `jeu/src/Match.Agents/MoteurAgents.cs` | Ils ne sont réglables que par un test, pas depuis la ligne de commande. Aucun rapport de différence. |

- P7 ne demande donc pas la tâche d'outillage que j'annonçais au tour 1 : une consigne suffit.
- P12 est une petite tâche : les mesures lisent le journal, qui contient les positions.
- P13 se réduit à exposer les interrupteurs existants et à écrire le rapport.

### DÉSACCORDS

**1. Retard de 0,6 s.** Je suis en désaccord avec Opérations, Moneymaker, Game Director, Bon Sens, et avec ma propre réponse du tour 1 : ce n'est pas un défaut de logique à corriger en route. Y toucher fabriquerait un défenseur plus rapide que la source pour masquer un placement absent. Opérations doit retirer la deuxième action de son B, il ne reste que l'axe. Les conditions « si c'est un bug d'une ligne, je passe à B » du Supporter, du CMO, de Vision et de la Direction artistique ne se déclenchent pas.

**2. Point d'arrêt après l'axe.** Désaccord partiel avec l'Avocat, le CMO et Opérations. Un contrôle oui, un portail non. L'objection 3 de l'Avocat tombe sur la vérification, puisque 2.3 se vérifie sur scènes isolées. Le contrôle est déjà dans la règle de A : un principe ajouté qui ne se voit pas à l'écran est un défaut de logique. Si, après l'axe, le match 42 n'a toujours aucun défenseur dans le cône, la tâche n'est pas finie. S'il y en a, on enchaîne quel que soit le nombre de buts.

**3. Fiche 2.2g + 2.2h avant tout nouveau code (Production).** D'accord pour le code, pas pour le reste. La recherche sur l'axe, l'inventaire des principes et la tâche de mesures peuvent partir tout de suite, elles ne touchent pas au moteur. Le risque que Production décrit est réduit, car 2.2g et 2.2h ont chacune leur interrupteur et leur empreinte « avant ». Mais l'axe se règle sur le receveur qui vient au ballon, donc son code attend la fiche.

**4. Qui tranche la frontière.** Désaccord avec Moneymaker (« le CTO seul »). Je viens de classer à tort le 0,6 s : « aucun vrai joueur ne fait ça » est un jugement de football. Raphaël valide la définition une fois. Je classe chaque cas par écrit dans la fiche de tâche, avec l'avis de la Recherche quand le défaut est un comportement et non un plantage. En cas de doute, le cas va en 2.6 (règle d'Opérations, que je reprends).

Autres désaccords :
- **Bon Sens et Recherche** : « un lot de 100 matchs en 8 minutes » est faux aujourd'hui, c'est 1 h 45. Le relevé par principe doit se faire sur le match 42 et 10 à 20 graines tant que la vitesse n'est pas ramenée.
- **Game Director (P2, extraction automatique)** : je n'ai trouvé dans la visionneuse aucun accès direct à un instant donné. Son hypothèse est à vérifier, et le coût est probablement plus haut qu'annoncé.

### CE QUE JE CONCÈDE

- À la Recherche : le 0,6 s est du réel, et la liste de A est une liste de gestes avec un seul principe de placement. Le code le confirme : le marquage et la couverture sont partiels.
- À l'Avocat : la façon de compter les 3 cycles avec plusieurs principes doit être écrite avant 2.6. Ses objections 1 et 2 tiennent, la 3 tombe.
- À Production : pas de code moteur neuf avant la fiche commune.
- À Opérations et à Vision : l'essentiel de P7 existe, mon chiffrage du tour 1 était trop haut.
- Ma phrase du tour 1 « 2.3 serait invérifiable sans axe » était trop forte : c'est vrai en match complet, faux sur scène.

### POSITION FINALE

A, maintenue, modifiée sur deux points :
1. Le 0,6 s n'est plus un défaut de logique. Je garde seulement le diagnostic sans code, sous la forme d'une mesure de l'écart marqueur-marqué à la réception. Cause : l'argument de la Recherche, confirmé par la lecture du code.
2. La vérification de 2.3 et 2.4 passe par des scènes isolées en plus du match. Cause : l'outil existe déjà.

### VOTE

A, sous cette forme :
1. Fiche 2.2g + 2.2h de Raphaël. En parallèle : recherche sur l'axe élargie à l'inventaire des principes de placement, et tâche de mesures.
2. Axe codé en premier. Contrôle de comportement sur le match 42 (des défenseurs dans le cône, oui ou non), sans seuil.
3. 2.0b, puis 2.3a-b, 2.3c, 2.4. Chaque principe est livré avec ses situations isolées et un relevé de signaux, noté et jamais visé.
4. Le 0,6 s n'est pas touché sans source.
5. Lot de référence complet avant 2.6, hors compteur des 3 cycles.

### PROPOSITIONS

- P1 : oui. Aucun code, la liste est tenue par le CEO ; chaque ligne devient ensuite une situation de P7.
- P2 : oui pour le match témoin à graine fixe, qui existe déjà (graines 42 et 18 rejouées par les tests). Oui si pour l'extraction automatique : seulement après vérification que la visionneuse sait ouvrir à un instant donné, sinon c'est une tâche de visionneuse en plus.
- P3 : oui. Coût nul ; garder l'empreinte du match avec la graine, car la même graine ne redonne plus le même match après une tâche.
- P4 : oui. Rien de technique à livrer au Marketing avant le verdict.
- P5 : oui si le critère reste un jugement de Raphaël sur un match rejoué. Pas d'export vidéo à coder maintenant : la visionneuse est une page HTML, une capture d'écran suffit.
- P6 : oui si P7 et P12 tournent à chaque fusion. Sinon une régression entre deux sous-tâches d'un même principe se voit trop tard.
- P7 : oui. L'outil existe ; il reste à écrire la règle dans chaque consigne de code et à partager le travail avec la Qualité.
- P8 : oui. Cette question relevait d'un comité CTO, Recherche, Qualité, Production.
- P9 : oui. Les numéros de règles (R57, R78…) sont déjà dans le code et les tests, le registre n'a qu'à les relier aux sources et aux situations.
- P10 : oui si placé après le verdict ou à la première étape où le moteur lit les consignes défensives complètes. Les scénarios opposés existent déjà (`bloc-hauteur-1` et `bloc-hauteur-5`, `compacite-1` et `compacite-5`), mais des tests rejouent le moteur avec « réglages tactiques non lus » : je n'ai pas vérifié ce que le match complet lit aujourd'hui.
- P11 : oui si limité d'abord au cône de tir et au motif de chaque joueur, que la page reçoit déjà. Le fil marqueur-marqué demande un champ facultatif en plus dans le journal, car le moteur n'écrit pas qui marque qui. L'empreinte des matchs doit rester identique.
- P12 : oui. Une petite tâche de mesures (tirs avec défenseur dans le cône, tirs contrés, écart marqueur-marqué), puis lecture sur le match 42 et 10 à 20 graines.
- P13 : oui si réduit à exposer les quatre interrupteurs existants et à en ajouter un par principe nouveau, hors du fichier de réglages du jeu, avec retrait prévu après 2.6. Sans ce retrait, le moteur garde deux versions de chaque règle.
- P14 : oui, avant 2.3. Dix fois plus lent, c'est une régression ; la commande `./simu banc` existe pour mesurer, et le critère est une empreinte identique avant et après. Cause probable non vérifiée : la lecture de la ligne de passe de 2.2f.
- P15 : oui. Une note du CTO et de la Recherche validée par Raphaël, à écrire avant le lot de référence pour ne pas la justifier après coup.
- P16 : oui. C'est une donnée d'entrée du plan : sans liste figée, je ne peux pas dire ce que chaque principe casse ; les quatre principes de placement de la Recherche doivent y figurer avec leur ordre.
- P17 : oui. Sans repère réel, la mesure de P12 n'a pas de point de comparaison ; aucun code, licence des données à vérifier par la Recherche.
- P18 : oui. Coût nul, et c'est la seule façon de comparer plus tard le coût de mise au point à 22 agents avec celui du repli.
- P19 : oui. Rien de technique avant le verdict ; la capture viendra de la visionneuse actuelle, pas de Godot.

## chef-bon-sens

CHEF BON SENS, board du 2026-12-13, tour 2

Sources lues : la fiche et le document du tour 1 en entier. Rien d'autre ouvert (ni suivi des étapes, ni code, ni mémoire). Tout ce qui suit repose sur ces deux fichiers.

### DÉSACCORDS

**Désaccord 1, le retard de 0,6 s du marqueur. Je donne raison à Recherche, contre le CTO, Opérations, Moneymaker, le Game Director et contre ma propre réponse du tour 1.**
- Le board a retenu le 13 une réaction de 0,7 s. Un marqueur qui part 0,6 s après son joueur est donc dans la règle qu'on vient de poser.
- Personne n'a mesuré que ce retard est un défaut. Le CTO écrit lui-même « je pense » et « ce n'est pas prouvé ». Cinq chefs, moi compris, l'ont classé « défaut de logique » sur cette seule opinion.
- Le « corriger en route » sans source, c'est rendre le défenseur plus rapide qu'un humain pour masquer un placement absent. C'est le mécanisme de la passe de 1:27.
- Ce que je garde de ma position : le diagnostic sans modification de code proposé par le CTO se fait quand même. S'il montre que le marqueur attend autre chose que son temps de réaction (un bug), on corrige. Sinon on n'y touche pas, et on regarde après l'axe.

**Désaccord 2, le point d'arrêt après l'axe. Oui, avec l'Avocat, le CMO et Opérations, contre ceux qui enchaînent.**
- Le CTO le justifie lui-même : un tacle ou un duel ne se vérifie sur le Mac que si un défenseur est entre le porteur et le but. Enchaîner sans regarder contredit son propre argument 3.
- Ce n'est pas une étape de plus. C'est le critère « terminé » de la tâche axe : sur le match 42, Raphaël voit des défenseurs dans le cône au moment des tirs. Aucun seuil de buts.
- Garde-fou contre le risque d'Opérations (B qui redevient C) : une seule reprise autorisée. Si le comportement n'est toujours pas visible après, arrêt pour diagnostic et décision de Raphaël, pas une troisième correction.

**Désaccord 3, la fiche 2.2g + 2.2h avant tout nouveau code. Production a raison, à une nuance près.**
- Aucun code moteur nouveau avant cette fiche. 2.2h est précisément la tâche soupçonnée du saut à 54 buts. Construire dessus sans l'avoir regardée, c'est refaire 2.2e.
- La nuance : ce qui ne touche pas au moteur ne doit pas attendre. La recherche sur l'axe, le diagnostic sans code du CTO, l'inventaire des principes et la vérification de la vitesse du lot peuvent partir tout de suite.

**Désaccord 4, qui tranche la frontière. Ni le CTO seul, ni Raphaël au cas par cas.**
- Moneymaker a tort de la confier au CTO seul : le CTO est juge et partie (c'est son hypothèse qu'on classe), et la frontière applique un principe de Raphaël.
- Raphaël à chaque anomalie serait un goulot, Production l'a montré.
- Forme proposée : Raphaël valide la phrase une fois. Le CTO classe chaque cas et l'écrit dans la fiche de mission. En cas de doute, 2.6 (règle d'Opérations). Raphaël peut reclasser ce qu'il voit à l'œil.
- La phrase, en fusionnant la mienne et celle de l'Avocat : « défaut de logique = un comportement qu'aucun vrai joueur n'aurait, visible sur un seul match, descriptible sans chiffre de match ; ajustement = un écart de fréquence sur un lot ».

**Affirmations qui ne reposent sur rien**
- CTO : « tout le saut vient de 2.2h ». Non mesuré, il le dit lui-même.
- Recherche, Moneymaker, Opérations et moi : tous nos coûts de lot (« 100 matchs en 8 minutes », « quelques secondes ») partaient de 1 300 matchs en 1 h 45. Le suivi dit 100 matchs en 1 h 45. Ces coûts sont faux d'un facteur 13 environ.
- Moneymaker : « 0,1 à 0,2 vente par liste de souhaits » et « 200 à 500 listes par mois ». Règle de pouce sans source. À ne pas reprendre dans une décision.
- Vision : « défaut fréquent chez les concurrents » (moteur sourd aux consignes). Pas de source.
- CMO : « ce qu'on ne garde pas maintenant est perdu ». Exagéré si les graines sont déterministes et les versions conservées ; je ne l'ai pas vérifié.
- Game Director (P10) et lui-même le dit : on ne sait pas si le moteur lit des consignes tactiques à l'étape 2.
- Avocat : le scénario « 30 buts, trois causes enchevêtrées » est un scénario, pas un constat. Son objection reste valable comme risque.

### CE QUE JE CONCÈDE

- À Recherche : le 0,6 s (voir désaccord 1). J'avais écrit « défaut de logique probable » sans source.
- Au CTO : ma proposition de relevé sur 100 matchs était mal chiffrée. À 1 h 45 les 100 matchs, ce n'est pas tenable à chaque tâche.
- À l'Avocat : A tel que je l'ai voté ne disait rien du point d'arrêt ni du comptage des cycles. Ce sont de vraies lacunes.
- À Recherche et Production : ma liste « fermée » du tour 1 (axe, duel, tacle, tête, mesures) était une liste de gestes. Je ne peux pas dire qu'elle est complète sans inventaire.
- À Production : la fiche 2.2g + 2.2h d'abord.

### POSITION FINALE

A maintenue, modifiée sur trois points :
1. Le 0,6 s sort de la liste des défauts à corriger en route (argument de Recherche : cohérent avec la réaction de 0,7 s retenue).
2. Un point d'arrêt visuel après l'axe (argument de l'Avocat, renforcé par l'argument 3 du CTO).
3. Le relevé de signaux passe à un format petit tant que le lot n'est pas réparé (correction de fait du CTO).

L'écart restant entre A et B est nul en pratique : même première tâche, même point d'arrêt. Je garde l'étiquette A parce que B formule la tâche comme « régler les 54 buts », ce qui vise un chiffre.

### VOTE

**A**, sous cette forme précise, dans l'ordre :
1. Fiche commune 2.2g + 2.2h passée par Raphaël. En parallèle, sans code moteur : recherche sur l'axe avec inventaire des principes, diagnostic sans code du match 42, vérification du chiffre du lot (100 ou 1 300 matchs).
2. Phrase de frontière validée une fois par Raphaël ; liste des principes de l'étape 2 fermée et validée par lui.
3. Tâche « protéger l'axe et le but », avec sa source. Critère « terminé » : des défenseurs visibles dans le cône sur le match 42. Une reprise au plus.
4. Le 0,6 s : non touché, sauf bug démontré par le diagnostic ou source contraire.
5. 2.0b avant 2.3, puis 2.3a-b, 2.3c, 2.4, 2.5. Un relevé de signaux après chaque principe, noté, jamais visé.
6. Avant 2.6 : critères du verdict et comptage des 3 cycles écrits ; un lot de référence qui ne compte pas dans les cycles.

Ce qui me ferait passer à B : après l'axe et une reprise, toujours pas de défenseur dans le cône.

Mise en garde de budget : sept propositions sont des outils (P2, P7, P9, P11, P12, P13, P14). À 130 000 à 330 000 tokens la tâche, tout prendre coûte 1 à 2 millions de tokens avant d'avoir codé un seul principe. Je recommande trois tâches d'outil, pas sept : P14, puis une tâche commune P12 + P2 + cône de P11 (même calcul : qui est dans le cône au moment du tir), puis P7.

### PROPOSITIONS

- **P1 : oui si** c'est une seule page courte (8 lignes au plus), tenue par le CEO, fusionnée avec la planche de la Direction artistique. Deux listes, c'est une de trop.
- **P2 : oui** pour le match témoin fixe, coût nul, le match 42 joue déjà ce rôle. **Oui si** l'extraction automatique sort du même outil que P12, pas d'une tâche séparée.
- **P3 : oui si** c'est la même ligne que P1 (graine, minute, version), pas un troisième carnet. Coût nul.
- **P4 : oui.** Rien à vendre avant le verdict.
- **P5 : oui si** c'est une question posée à Raphaël au verdict, pas un critère qui déclenche seul le repli. « Montrable » est un jugement, pas une mesure.
- **P6 : oui si** P7 existe au moins en version minimale. Sinon une régression se voit plus tard, et on ne sait plus quelle sous-tâche l'a causée.
- **P7 : oui**, en version réduite d'abord : les défauts déjà vus (1:27, receveur qui attend, porteur bloqué de la graine 18) rejoués à chaque fusion. La banque de scènes scriptées de Vision vient après, une scène par principe.
- **P8 : oui.** Question réversible, 1 million de tokens. Comité de trois ou quatre chefs. Raphaël garde le droit de convoquer le board complet.
- **P9 : oui si** c'est le même fichier que P16 avec des colonnes en plus. Reconstituer 2.0 à 2.2 peut attendre.
- **P10 : oui si** on le place à la première étape où le moteur lit vraiment des consignes. On ne sait pas si c'est le cas à l'étape 2. Aujourd'hui : une ligne dans le plan, coût nul.
- **P11 : oui si** on le limite d'abord au cône de tir, livré avec la tâche axe : c'est ce qui permet à Raphaël de vérifier le point d'arrêt sans lire un tableau. Le fil marqueur-marqué et le repère de réaction ensuite, si le besoin se confirme.
- **P12 : oui**, corrigé : match 42 plus 10 à 20 graines fixes tant que le lot prend 1 h 45 pour 100 matchs. Les 100 matchs reviennent quand P14 est fait.
- **P13 : non pour l'instant.** Avec des graines fixes, comparer la version avant et la version après une fusion donne déjà le « avec et sans ». Un interrupteur par règle ajoute des chemins de code à tester. Oui si le CTO montre un cas que la comparaison avant/après ne couvre pas.
- **P14 : oui, en premier**, après avoir vérifié le chiffre en lisant le suivi. Si c'est 100 matchs en 1 h 45, les cycles de 2.6 sont impraticables. Critère : même empreinte sur les mêmes graines. Réserve : une partie du ralentissement peut être légitime (calculs ajoutés), le retour à 10 minutes n'est pas garanti.
- **P15 : oui.** Seule décision lourde et peu réversible de l'étape. À écrire avant de voir les chiffres, en comité restreint, validée par Raphaël.
- **P16 : oui si** on sépare deux choses : l'inventaire (comparé aux règles déjà dans le moteur, dont la couverture de 2.2b citée par le CTO) et la décision de ce qui entre dans l'étape 2, prise par Raphaël. Chaque principe retenu a une source et un critère visible. Sinon « tous les grands principes » n'a pas de fin.
- **P17 : oui si** non bloquant pour l'axe et après consultation de l'index des recherches. « 0 sur 155 » est absurde sans repère ; le repère servira en 2.6.
- **P18 : oui si** le CEO a le vrai chiffre par tâche. Une colonne d'estimations ne vaut rien.
- **P19 : non maintenant.** Rien à faire avant le verdict, donc rien à décider. À reposer après, sans les chiffres de listes de souhaits non sourcés. Les frais de boutique restent une décision de Raphaël.

## chef-production

CHEF-PRODUCTION, tour 2

Lu en entier : fiche.md et tour-1-reponses.md (471 lignes). Je n'ai rien ouvert d'autre et rien tiré de la mémoire.

Un fait change le calcul de plusieurs membres. Le lot de **100** matchs prend 1 h 45, et non 1 300 (correction du CTO). Le Bon Sens et la Recherche chiffrent leur relevé « 100 matchs, environ 8 minutes ». C'est faux : c'est 1 h 45 par relevé. Le relevé par principe (P12) dépend donc de la vitesse du lot (P14). Cela fixe l'ordre plus bas.

DÉSACCORDS

1. **Retard de 0,6 s du marqueur.**
   - Je suis en désaccord avec le **Moneymaker** et les **Opérations**. Ils le classent d'avance comme défaut de logique et le corrigent en route. Rien ne le prouve. La réaction retenue le 13 est de 0,7 s, et un départ à 0,6 s reste dans le réel.
   - Je suis aussi en désaccord avec la **Recherche** quand elle dit « on n'y touche pas » sans diagnostic. Le cas ne se règle pas par une position de principe.
   - Ma position :
     1. Le CTO fait un diagnostic sur le match 42, sans changer le code.
     2. Si le marqueur ignore une passe visible, c'est un défaut de logique. On le corrige, avec sa source.
     3. Sinon, c'est un temps de réaction réel. On n'y touche pas : le placement côté but le compense.
   - Point de dépendance : l'axe ne dépend pas du marqueur. Le diagnostic ne bloque donc pas le code de l'axe, il le précède seulement.

2. **Point d'arrêt après l'axe.**
   - Je donne raison à l'**Avocat**, au **CMO** et aux **Opérations**. Pour moi, un jalon est atteint quand Raphaël constate un résultat. L'axe est « terminé » quand sa fiche Mac montre des défenseurs dans le cône du tir.
   - Ceux qui veulent enchaîner sans arrêt ont tort. Ils construiraient 2.3 sur un comportement non constaté, exactement comme 2.2g et 2.2h sont aujourd'hui fusionnées sans être validées.
   - Le point d'arrêt porte sur un comportement, jamais sur un nombre de buts. Une fois l'axe validé, on passe à 2.3a quel que soit le score (condition des Opérations, reprise telle quelle).

3. **Fiche commune 2.2g + 2.2h avant tout nouveau code** (ma condition) : je la maintiens. Personne ne l'a contestée sur le fond. Coder l'axe sur deux tâches non validées, c'est risquer qu'une erreur trouvée plus tard remonte toute la chaîne.
   - Je la précise : elle bloque le code qui change le comportement du moteur.
   - Elle ne bloque pas ce qui ne le change pas : recherche sur l'axe, inventaire, diagnostic sans code, outillage à empreinte identique.

4. **Qui trace la frontière entre défaut de logique et ajustement chiffré.**
   - Je suis en désaccord avec le **Moneymaker** (« le CTO tranche »). La définition est une règle du projet. Raphaël la valide une fois, en une ligne.
   - La formulation de l'**Avocat** me convient : « constatable sur un seul match = logique ; écart de fréquence sur un lot = chiffré ».
   - Le classement au cas par cas revient au CTO. Il l'écrit dans la fiche de mission, et Raphaël le voit au test.
   - En cas de doute, la correction part en 2.6 (règle des Opérations). Sinon C revient sans qu'on le dise.

CE QUE JE CONCÈDE
1. La **Recherche** a raison : le remède au retard, c'est le placement. Corriger le délai avant l'axe pourrait rendre le défenseur surhumain.
2. L'**Avocat** a raison : A seule reporte le risque sur 2.6. Sans relevé entre deux principes ni règle de comptage des cycles écrite, mon risque principal du tour 1 reste sans parade.
3. Le **Bon Sens** et la **Recherche** ont raison : ma liste du tour 1 (P16) oubliait des principes de placement (couverture, cadrage vers l'extérieur, tenir la ligne, compenser l'absent). Cela allonge le chemin critique. C'est justifié, à condition que la liste soit ensuite figée.

POSITION FINALE : maintenue (A), modifiée sur un point. J'ajoute le point d'arrêt comportemental après l'axe, à cause de l'argument 3 de l'Avocat : on ne vérifie pas un tacle sans défenseur au contact.

VOTE : **A**, sous cette forme :
1. D'abord la fiche 2.2g + 2.2h.
2. Ensuite l'axe, avec sa source.
3. L'axe s'arrête sur une fiche Mac comportementale (défenseurs dans le cône), sans seuil chiffré.
4. Puis 2.0b, 2.3a-b, 2.3c, 2.4, une fiche par principe.
5. En route, on ne corrige que les défauts de logique, selon la définition validée par Raphaël.
6. Tout le chiffré va en 2.6.

PROPOSITIONS
- **P1 : oui si** c'est le même fichier que la planche de la Direction artistique, cinq lignes au plus, intégré au gabarit de fiche. Deux listes de contrôle feraient deux suivis pour un seul usage.
- **P2 : oui** pour le match témoin (le match 42 suffit) et 2 ou 3 séquences fixées tout de suite. L'extraction automatique vient après P12, dont elle réutilise les événements.
- **P3 : oui si** cela coûte zéro agent : une ligne du CEO par fiche. Aucune dépendance.
- **P4 : oui.** Un chantier de moins ouvert pendant que Raphaël valide le moteur.
- **P5 : oui si** le critère est intégré à P15, pas posé à part.
- **P6 : oui** (c'est ma proposition). Ce qui la rend sûre : P7 et P12 voient les régressions sans Raphaël.
- **P7 : oui.** Avec A, on empile les principes, donc le risque de régression monte. Il faut un mécanisme de graine fixe : à vérifier par le CTO. La banque de scènes de la Vision long terme et P2 doivent être le même outil, pas trois.
- **P8 : oui** (c'est ma proposition). L'attention de Raphaël et le forfait vont au chemin critique.
- **P9 : oui si** le registre devient les colonnes de l'inventaire P16 (principe, source, règle, tâche, scène). Un seul tableau, sinon deux suivis divergent.
- **P10 : oui si** cela reste une ligne dans le suivi maintenant, et un test à la première étape où le moteur lit les consignes tactiques. Aucun travail avant le verdict.
- **P11 : oui si** on se limite au cône du tir et au fil marqueur-marqué, en une seule tâche, après P12 (même calcul que la mesure « défenseur dans le cône ») et avant la fiche de l'axe, qu'il rend vérifiable à l'œil.
- **P12 : oui.** C'est la parade au risque principal de A. Il dépend de P14 : à 1 h 45 les 100 matchs, un relevé par principe coûte une demi-journée. Le relevé de base sur main se fait avant le code de l'axe, pour servir de référence.
- **P13 : oui si** l'interrupteur entre dans chaque nouvelle tâche à partir de l'axe. **Non** à la reprise des règles 2.0 à 2.2 : ce serait du travail hors chemin critique.
- **P14 : oui, en priorité.** Une lenteur multipliée par 10 est une régression, donc un défaut, pas une optimisation. Elle bloque P12, 2.5 et 2.6. Critère : empreinte identique sur les mêmes graines. Elle passe avant le code de l'axe : deux tâches dans le moteur en même temps risquent le conflit.
- **P15 : oui.** Le texte est écrit et validé par Raphaël avant le lot de 2.5, donc avant de voir les chiffres. Il inclut P5 et la façon de compter les 3 cycles.
- **P16 : oui** (c'est ma proposition, avec l'ajout de la Recherche). Une seule mission de recherche-tactique, fusionnée avec la recherche sur l'axe. Raphaël valide la liste une fois. Ensuite, tout ajout demande une ligne explicite.
- **P17 : oui si** c'est fait dans la même mission de recherche que l'axe, et non bloquant : ce sera un repère de comparaison, pas une cible.
- **P18 : oui si** le CEO le remplit avec des chiffres qu'il relève déjà. Ce que cela permettra de décider : combien de tâches tient un mois, et quand un comité suffit à la place du board.
- **P19 : oui,** et cela veut dire rien avant le verdict. C'est cohérent avec P4.

ORDRE PROPOSÉ (deux flux au plus en même temps : un flux de code moteur, un flux recherche ou écrit)
1. Fiche Mac commune 2.2g + 2.2h. C'est Raphaël qui la passe, et elle bloque tout code qui change le comportement.
2. En parallèle de 1, sans demander l'attention de Raphaël :
   - la mission de recherche axe + P16 (inventaire, avec les colonnes P9) + P17 ;
   - le diagnostic sans code du marqueur (CTO).
3. Une seule validation de Raphaël, groupée : la ligne de frontière logique / chiffré et l'inventaire figé.
4. P14 (vitesse du lot, empreinte identique).
5. P12 (outil de relevé) + P7/P2 (scènes et match témoin, un seul outil) + la convention P13. Puis le relevé de base sur main.
6. P11 (calque cône et fil marqueur).
7. Axe (2.2i), avec interrupteur et relevé. Fiche Mac par principe (P6, liste P1) : c'est le point d'arrêt comportemental.
8. 2.0b (flux recherche, à faire avant 2.3).
9. 2.3a-b, puis 2.3c, puis 2.4, puis les principes de placement ajoutés par P16. Chacun a sa source, son relevé et une fiche.
10. P15 (critères du verdict, P5 compris, et comptage des 3 cycles), validé avant le lot de 2.5.
11. 2.5, 2.6, puis le verdict. Après le verdict : P10, et la levée de P4 et P19.
12. En continu, sans agent : P3, P18, P8.

Risque ajouté par cet ordre : les étapes 4 à 6 mettent trois tâches d'outillage devant l'axe.
- Signal : l'outillage s'allonge en sous-tâches, comme 2.2.
- Parade : chacun de ces outils a un seul critère, constatable par Raphaël. S'il n'est pas atteint après une reprise, l'axe démarre quand même, avec le match 42 comme seul témoin.

## chef-recherche

chef-recherche, tour 2

DÉSACCORDS :

1. Le retard de 0,6 s du marqueur : je suis en désaccord avec le CTO, Opérations, Moneymaker, Bon Sens et Supporter, qui le classent comme défaut de logique « à corriger en route ». Je suis plus nuancé avec le Game Director.
Il faut séparer deux choses que tout le monde confond.
- La durée, de 0,6 à 0,7 s. C'est une valeur chiffrée qui a une source : recherche/tactique/03-passes-coupees-en-route.md, § 2.1 et règle 1. La réaction est « probable » entre 0,6 et 0,75 s. Elle vient des modèles de contrôle du terrain (0,7 s) et d'une mesure en laboratoire (environ 0,65 s en réaction simple, 0,715 à 0,78 s en réaction à choix chez des défenseures). Un marqueur qui part 0,6 s après le départ du ballon est donc dans le réel. Raccourcir ce délai pour fermer les tirs, c'est rendre le défenseur surhumain pour masquer un placement absent. C'est exactement le mécanisme de 2.2e et de la passe de 1:27. Bon Sens donne d'ailleurs « le marqueur part 0,6 s après » comme exemple de défaut qui « se décrit sans chiffre ». C'est un chiffre. Ce n'est pas un total de match, mais c'est un paramètre, et il relève de la source, pas de l'œil.
- Le déclencheur, c'est-à-dire ce à quoi le marqueur réagit, et quand. Ça, c'est de la logique, et là je donne raison au CTO sur la méthode : le diagnostic sans code sur le match 42. La fiche 03 (règle 2) pose que la réaction commence à la frappe, pour tous. Or, d'après le suivi, 2.2h fait partir le receveur tout de suite (« il sait que la passe est pour lui »). Il a donc une réaction nulle, alors que la fiche 03 dit que la réduction pour anticipation est « sans source, à valider ». Deux cas sont possibles :
  a. le marqueur réagit au départ du receveur et non à la frappe, ce qui fait une latence en chaîne ;
  b. le marqueur réagit bien à la frappe, mais le receveur a reçu une avance que rien ne source.
  Dans les deux cas, le défaut est réel et il vient de 2.2h. Mais dans le cas b, ce n'est pas le marqueur qu'il faut corriger. Je n'ai pas lu le code : je ne sais pas lequel des deux cas est le bon.
Ma règle : si le déclencheur est faux, c'est un défaut de logique, corrigé en route par le CTO. Si on veut changer la valeur, il faut une source, et donc la Recherche avant le code. Le Game Director l'a presque formulé (« un défenseur qui ne réagit pas à une passe visible »), et sur ce point il a raison. Supporter parle d'un « bug d'une ligne » qui ferait passer en B : ce n'est pas exclu, mais seulement si la ligne en question est le déclencheur, pas la durée.

2. Le point d'arrêt après l'axe : je rejoins l'Avocat, le CMO et Opérations, contre ceux qui veulent enchaîner. Ce point d'arrêt doit être un contrôle de comportement, sans aucun seuil. Sur le match 42, Raphaël regarde si des défenseurs se tiennent dans le cône entre le tireur et les poteaux au moment des tirs, et s'ils se placent côté but avant la passe. Ça coûte un match regardé, pas un lot. Ma propre condition du tour 1 (« ce qui me ferait changer d'avis ») le suppose déjà : si des défenseurs sont dans le cône et que les buts restent absurdes, la cause est ailleurs (tir, gardien, ballon). Empiler 2.3 dessus serait aveugle. Je refuse qu'on fixe un nombre de buts à atteindre pour passer. Le seuil de « plus de 80 buts » de Vision long terme est un chiffre-cible déguisé.

3. La fiche commune 2.2g et 2.2h avant tout nouveau code (Production) : oui, et c'est encore plus vrai à la lumière du point 1. Le comportement du receveur introduit par 2.2h fait peut-être partie de la cause. Valider 2.2h sur le Mac avant de coder l'axe, c'est valider la base. Une précision : la condition ne bloque pas la mission de recherche sur l'axe, qui ne touche pas au code et peut partir tout de suite.

4. Qui trace la frontière entre logique et chiffré : je ne suis pas d'accord avec Moneymaker (« le CTO seul »). Le critère que tout le monde retient, « aucun vrai joueur ne ferait ça », est une affirmation sur le football, pas sur la technique. Le CTO ne peut pas la trancher seul, et la Recherche non plus. Ma proposition :
- Raphaël valide une fois la définition écrite.
- Le CTO l'applique au cas par cas.
- Quand le classement dépend de « est-ce que ça existe dans le réel », la Recherche donne la référence ou dit « inconnu ».
- Dans le doute, ça part en 2.6, comme le propose Opérations.

CE QUE JE CONCÈDE :
- Le CTO et le Game Director ont raison : le retard du marqueur doit être diagnostiqué avant l'axe. Le laisser hors du diagnostic au nom de la source serait une erreur. Ma condition du tour 1 (« ne pas toucher sans source ») était trop large : elle protégeait la valeur, et elle doit laisser ouverte la question du déclencheur.
- Mon estimation de coût du tour 1 était fausse d'un facteur 10. J'avais pris « 1 300 matchs en 1 h 45 », alors que le suivi dit 100 matchs en 1 h 45. Le petit lot de ma proposition P12 coûte donc 1 h 45, pas 8 minutes. Le relevé par principe doit s'appuyer sur le match 42 et une dizaine de graines fixes, et P14 (la vitesse du lot) devient une condition pour faire P12 à 100 matchs.
- L'Avocat a raison : avec A, la dette se concentre dans la fenêtre des 3 cycles. Mes mesures n'y répondent qu'en partie. Il faut aussi P15.

POSITION FINALE : A maintenue, et modifiée sur deux points.
(1) Le marqueur passe de « ne pas toucher » à « diagnostiquer le déclencheur, ne pas toucher la durée sans source ». C'est l'argument du CTO sur le diagnostic, combiné à l'asymétrie de 2.2h que je relève dans la fiche 03.
(2) J'ajoute un point d'arrêt de comportement après l'axe, pour l'argument de l'Avocat (objection 3).

VOTE : A, sous cette forme :
1. Fiche commune 2.2g et 2.2h sur le Mac.
2. Diagnostic du CTO sans code sur le match 42 : déclencheur du marqueur et avance du receveur. En parallèle, la mission de recherche « protéger l'axe », élargie à l'inventaire des principes (P16) et à l'écart de réaction entre receveur et marqueur.
3. Principe de l'axe codé avec sa source, et un défaut de déclencheur corrigé en route s'il est avéré.
4. Point d'arrêt de comportement sur le match 42, sans seuil.
5. 2.0b avant 2.3.
6. 2.3, 2.4, chacun suivi du relevé P12.
7. P15 écrit avant 2.6.

PROPOSITIONS :
- P1 : oui si chaque ligne dit aussi ce que fait le vrai joueur. Certaines « absurdités » existent dans le réel, comme une longue passe en retrait vers le gardien sous pression. La liste doit attraper l'impossible, pas le rare.
- P2 : oui. C'est le pendant visuel de P12. Les scènes doivent montrer le principe là où il agit dans le réel : centre, attaque dans l'axe, contre.
- P3 : oui. Ça ne coûte rien, et ce n'est pas mon angle.
- P4 : oui. Aucun effet sur la recherche, et le forfait va au moteur.
- P5 : oui si le critère est « un passionné comprend pourquoi le but est arrivé », et non « le match est spectaculaire ». Le vrai football est parfois terne : le moteur doit être lisible, pas être un spectacle.
- P6 : oui si P7 et P12 sont en place. Sans eux, une régression comme celle de 1:27 reste invisible plus longtemps.
- P7 : oui. Chaque scène porte le comportement réel attendu et sa source, sinon elle fige un bug comme référence.
- P8 : oui. La Recherche doit faire partie du comité restreint dès que la question touche au réalisme ou aux sources.
- P9 : oui, fortement. C'est la traduction exacte du principe de Raphaël, « un principe, une source, une règle ». La Recherche tient la colonne « source » et sa fiabilité : établi, probable ou inconnu.
- P10 : oui, au verdict ou à la première étape où le moteur lit des consignes. Le réel donne le sens des différences (hauteur du bloc → position des tirs, recherche/tactique/01 C3). Attention : en vrai, certaines différences sont minces, et le test doit le tolérer.
- P11 : oui. Le cône de tir, c'est exactement la mesure qui manque. C'est un outil de diagnostic, hors jeu, donc compatible avec l'absence de vérité affichée.
- P12 : oui. C'est ma proposition, corrigée : match 42 et une dizaine de graines fixes tant que P14 n'est pas fait. Chaque signal est noté avec sa fourchette réelle quand elle existe (52 à 68 % des tirs dans la surface, statistiques/01 C9), sinon « inconnu ». Jamais comme cible.
- P13 : oui si le coût tient. Avertissement : l'effet d'une règle mesuré avec et sans elle, sur une défense incomplète, n'est que son effet marginal du moment. Il changera quand les autres principes entreront.
- P14 : oui, avant 2.3. Un ralentissement d'un facteur 10 empêche de mesurer à 100 matchs, et donc de faire P12 correctement.
- P15 : oui. J'ajoute que chaque test de 2.6 doit être comparé à une fourchette sourcée, fixée avant le lot, et non à un chiffre inventé. Sinon les 3 cycles jugent contre du vide.
- P16 : oui. C'est ma proposition, avec Production. Ajouter à l'inventaire la question réaction et anticipation (receveur contre marqueur).
- P17 : oui. C'est ma proposition. À consulter d'abord dans recherche/index-recherches-web.md, à élargir au délai réel entre la course d'un attaquant et la réaction de son marqueur (aujourd'hui « non trouvé » dans la fiche 03), à lancer en parallèle de l'axe. Ça ne bloque pas le code, mais il le faut avant 2.5.
- P18 : oui. Rien à objecter. Ça aidera aussi à chiffrer le coût des missions de recherche.
- P19 : oui si c'est après le verdict, et avec contrôle par business-droits. Les fiches de recherche contiennent de vrais noms, et aucun ne doit passer dans un texte de vitrine.

Sources lues pour ce tour : fiche.md ; tour-1-reponses.md en entier ; recherche/tactique/03-passes-coupees-en-route.md (§ 2.1 et règles 1, 2, 6, par recherche ciblée) ; memoire/suivi-des-etapes.md (lignes 49 et 114). Je n'ai lu ni le code ni le match 42. Que 2.2h donne au receveur une réaction nulle, je le déduis du libellé du suivi, et c'est à confirmer par le CTO.

## chef-direction-artistique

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

## chef-cmo

CMO, tour 2

DÉSACCORDS :

1. Le retard de 0,6 s du marqueur.
- Je suis en désaccord avec **Opérations** et **Moneymaker**. Ils classent d'avance ce retard comme un défaut de logique à corriger en route. La **Recherche** a raison sur le fond : la réaction retenue le 13 est de 0,7 s, donc 0,6 s est dans le réel.
- Vu de la vitrine, un défenseur aux réflexes surhumains est aussi immontrable qu'une défense absente. Le public visé, celui qui analyse la tactique, le repère en une séquence ralentie.
- Ma position est celle du **CTO** et du **Game Director** :
  - d'abord un diagnostic, sans toucher au code ;
  - si le marqueur ne réagit pas à une passe visible, c'est un défaut de logique, on le corrige ;
  - si c'est juste le temps de réaction, on n'y touche pas sans source, et c'est le placement côté but qui doit compenser.

2. Le point d'arrêt après l'axe : oui, je le maintiens, avec l'**Avocat** et **Opérations**.
- **Production**, **Vision** et les autres qui veulent enchaîner directement ont tort, et c'est le **CTO** qui le dit lui-même : un tacle ou un duel ne se vérifie que si un défenseur se trouve entre le porteur et le but.
- Sans ce contrôle, la fiche 2.3 se teste sur un terrain faux. Et, de mon côté, aucun avant/après ne se raconte.
- Le point d'arrêt est un contrôle de comportement sur le match 42 : des défenseurs sont-ils dans le cône au moment du tir ? Aucun seuil de buts.

3. La fiche commune 2.2g + 2.2h avant tout nouveau code : oui, avec **Production**.
- Elle ne coûte aucun token, seulement le temps de Raphaël.
- Construire sur deux tâches fusionnées mais non validées, c'est exactement le mécanisme qui a produit la passe de 1:27.
- Une nuance : la recherche sur l'axe, qui ne touche pas au code, peut partir en parallèle.

4. Qui tranche la frontière entre défaut de logique et ajustement chiffré.
- Je suis en désaccord avec **Moneymaker**, qui veut que le CTO la tranche seul. La définition traduit le principe de Raphaël, et c'est l'œil de Raphaël qui a trouvé la passe de 1:27 : elle doit donc être validée par lui (position de l'**Avocat**).
- Le CTO l'applique ensuite au cas par cas ; en cas de doute, la correction va en 2.6 (règle d'**Opérations**).
- Ma formule : un défaut de logique se décrit sans chiffre de match (proposition de **Bon Sens**) et un spectateur dit « aucun joueur ne fait ça » (proposition du **Game Director**).

CE QUE JE CONCÈDE :
- Le **CTO**, **Bon Sens** et la **Recherche** ont raison sur un point : l'étiquette B, « régler la cause des 54 buts », fait du chiffre la condition pour avancer. Elle contredit le principe de Raphaël et rouvre la porte à C, ce qui était déjà mon propre risque principal au tour 1.
- **Opérations** a raison : la règle des 3 cycles ne commence qu'en 2.6, sinon le repli serait jugé sur un moteur incomplet.
- La **Direction artistique** a raison : un calque de diagnostic vaut mieux que mes captures tant que le moteur n'est pas montrable.

POSITION FINALE : modifiée, de B vers A avec un point d'arrêt comportemental.
- Ce qui me fait changer, c'est l'argument du CTO, de Bon Sens et de la Recherche : B transforme un principe manquant en cible chiffrée.
- Le fond de B, à savoir vérifier que l'axe marche avant d'empiler le reste, survit grâce à la formulation de l'Avocat : un contrôle de comportement sans seuil chiffré.

VOTE : A, sous cette forme précise :
1. La fiche 2.2g + 2.2h passe sur le Mac de Raphaël ; la recherche « protéger l'axe » part en même temps.
2. Diagnostic sans code du retard de 0,6 s. Il n'est corrigé que si c'est un défaut de logique, jamais en touchant au temps de réaction sans source.
3. Le principe « protéger l'axe et le but », avec sa source.
4. Point d'arrêt : sur le match 42, des défenseurs se trouvent-ils dans le cône au moment du tir ? On passe ensuite à 2.3, quel que soit le nombre de buts.
5. Ensuite 2.3a-b, 2.3c, 2.4 et 2.5, en ne corrigeant en route que les défauts de logique. Tout ajustement chiffré attend 2.6.
6. La frontière entre logique et chiffré est écrite et validée par Raphaël avant la reprise.

PROPOSITIONS :
- P1 : oui. C'est exactement la grille d'un spectateur ou d'un streamer ; ce qu'elle attrape, c'est ce qui fait désinstaller. À fondre avec la planche de la Direction artistique : une seule liste, tenue par le CEO.
- P2 : oui. La même graine rejouée après chaque principe, c'est la matière de l'avant/après du journal de développement. Je préfère le match témoin fixe, sans code, à l'extraction automatique tant que P12 n'existe pas.
- P3 : oui si on la fusionne avec P2 : chaque ligne du carnet de moments donne la graine du match témoin et la minute. Coût quasi nul ; ce qui n'est pas gardé maintenant est perdu.
- P4 : oui. Pas d'équipe Marketing avant le verdict : une accroche « 22 agents » serait à jeter si on se replie par zones.
- P5 : oui. Ce sera le test du visiteur de la page boutique : comprendre en 30 secondes pourquoi le but est arrivé. Il ne vise aucun chiffre. À inscrire dans les critères de P15.
- P6 : oui si P7 existe. Sans filet automatique, une fiche par principe repousse la découverte des régressions.
- P7 : oui. La passe de 1:27 a été vue par Raphaël, pas par la Qualité. Avec cinq principes empilés, ce serait une faute de ne pas le faire. À regrouper avec la banque de scènes de Vision : un seul outil.
- P8 : oui si le board complet reste réservé au verdict de fin de prototype, et si les propositions libres de chacun sont recueillies par écrit, sans réunir tout le board. Ce board-ci coûte de 3 à 7 tâches de code.
- P9 : oui, à condition qu'il reste léger, tenu par le CEO ou la Recherche. Côté vitrine, « chaque comportement a sa source » deviendra une preuve publiable pour le journal de développement.
- P10 : oui, au verdict si le moteur lit déjà les consignes, sinon à la première étape où il les lit. Côté vitrine, « même effectif, deux consignes, deux matchs » est la meilleure séquence de bande-annonce possible pour un jeu de tactique, et c'est aussi le test du deuxième pilier.
- P11 : oui, comme outil de développement seulement, jamais affiché en jeu (aucune vérité affichée). Il permet à Raphaël de voir les deux causes possibles des 54 buts sans lire de code. J'avoue mon angle mort : il ferait aussi de belles captures, mais ce n'est pas une raison de le garder dans le jeu.
- P12 : oui. C'est ce qui rend A sûr. On note les chiffres, on ne les vise jamais. Un seul outil pour P12, P13 et la mesure de P7.
- P13 : oui si ça reste dans l'outillage de P12 (un interrupteur ajouté à chaque nouvelle tâche, peu coûteux). « Avec ou sans la règle » sur la même graine, c'est aussi l'avant/après le plus clair à montrer.
- P14 : oui, en priorité. Un lot dix fois plus lent rend 2.6 hors de prix. Critère du CTO : même empreinte avant et après sur les mêmes graines.
- P15 : oui. C'est la seule décision lourde du projet, et elle doit être écrite avant de voir les chiffres. J'y ajoute P5 et P10.
- P16 : oui. Une liste figée répond à « ça s'éternise ». La couverture, le cadrage vers l'extérieur et tenir la ligne sont en plus des comportements qui se voient à l'écran. Tout ajout passe par Raphaël.
- P17 : oui si `recherche/index-recherches-web.md` est consulté d'abord et si des données publiques sous une licence compatible existent. Sans repère réel, « 0 sur 155 » n'a pas de point de comparaison.
- P18 : oui. Coût nul, et c'est la vraie ressource rare d'ici au passage à Ultra le 22 décembre.
- P19 : oui, comme P4. Une réserve : l'hypothèse du Moneymaker (200 à 500 listes de souhaits par mois sans publicité) suppose un support visuel solide et un journal régulier. Il ne faut rien planifier dessus avant d'avoir le clip de P5.

## chef-moneymaker

MONEYMAKER, tour 2

DÉSACCORDS :

1. Retard de 0,6 s du marqueur. Je suis en désaccord avec moi-même au tour 1, et aussi avec le CTO, les Opérations et le Game Director quand ils le classent d'office comme défaut de logique. C'est la Recherche qui a l'argument décisif : la réaction retenue est de 0,7 s, donc un marqueur qui part 0,6 s après son joueur est dans le réel. Réduire ce délai, c'est acheter un défenseur surhumain pour masquer un principe absent. On paierait une tâche (130 000 à 330 000 tokens), puis une deuxième pour la défaire quand l'axe existera. Ma position : diagnostic sans code sur le match 42, comme le demande le CTO (quelques milliers de tokens). Si le défenseur ne réagit pas du tout à une passe visible (critère du Game Director), c'est un défaut de logique et on le corrige. S'il réagit en 0,6 à 0,7 s, on n'y touche pas : c'est le placement côté but qui compense.

2. Point d'arrêt après l'axe. Je donne raison à l'Avocat, au CMO et aux Opérations contre ceux qui veulent enchaîner sans contrôle. Le contrôle coûte presque rien : on regarde le match 42 et on vérifie que des défenseurs entrent dans le cône de tir. En face, coder 2.3a sur un axe qui ne marche pas, ce sont 130 000 à 330 000 tokens jetés, plus une fiche Mac invérifiable. Deux bornes, sinon on retombe dans C : le contrôle porte sur un comportement, pas sur un nombre de buts, et il est fait une seule fois. Si les défenseurs sont dans le cône, on passe à 2.3a, même à 30 buts (condition des Opérations).

3. Fiche commune 2.2g + 2.2h avant tout nouveau code (Production). D'accord pour le code : elle ne coûte aucun token, et construire sur deux tâches non validées expose à payer deux fois. Désaccord si Production en fait un blocage général : la recherche sur l'axe ne dépend pas de cette fiche et peut partir tout de suite. Sinon on paie de l'attente pour rien.

4. Qui trace la frontière entre défaut de logique et ajustement chiffré. Au tour 1, je voulais que le CTO tranche seul. Je me range à l'Avocat sur un point : la règle se valide une seule fois par Raphaël. Ensuite, c'est le CTO qui l'applique au cas par cas, sans repasser par Raphaël ni par une séance. En cas de doute, l'anomalie va en 2.6 (règle des Opérations). Pour la formulation, je prends celle de Bon Sens : un défaut de logique se décrit sans aucun chiffre de match. Une ligne, validée une fois, et on n'en reparle plus.

Erreur de fait chez Bon Sens et chez la Recherche : leur relevé de 100 matchs « en 8 minutes » est faux. D'après le suivi corrigé par le CTO, un lot de 100 matchs prend 1 h 45. Un relevé par principe coûte donc une demi-journée de machine, pas 8 minutes. C'est ce qui fait passer P14 en tête.

CE QUE JE CONCÈDE :
- La Recherche a raison sur le 0,6 s : le corriger serait payer pour un faux remède.
- L'Avocat a raison : A sans point d'arrêt reporte le risque sur 2.6, là où le compteur des 3 cycles tourne. Un repli par zones déclenché par une erreur de méthode tuerait le pilier qui fait vendre.
- L'Avocat a aussi raison sur le fond : « ça s'éternise » n'est pas un problème de durée. Le vrai coût, ce sont les tokens et l'attention de Raphaël.

POSITION FINALE : A, modifiée sur deux points. (1) Le 0,6 s n'est plus corrigé d'office : on le diagnostique sans code, à cause de l'argument de la Recherche (0,7 s, c'est le réel). (2) J'ajoute un point d'arrêt unique après l'axe, à cause de l'argument de l'Avocat (sinon le risque est concentré en 2.6).

VOTE : A, sous cette forme :
1. En parallèle : la fiche Mac 2.2g + 2.2h, la recherche sur l'axe, et le diagnostic sans code du 0,6 s.
2. Raphaël valide la règle d'une ligne sur la frontière.
3. Code de l'axe.
4. Un seul contrôle du comportement sur le match 42.
5. 2.3a, quel que soit le nombre de buts, puis 2.3c, 2.4, 2.5 et 2.6.

PROPOSITIONS :
- P1 : oui. Une page écrite une fois et 2 à 3 minutes par fiche, sans tâche de code. À fusionner avec la planche de la Direction artistique : une seule page.
- P2 : oui pour le match témoin fixe et ses 2 ou 3 séquences (graine fixée une fois, aucun code). Non pour l'extraction automatique tant qu'elle reste une tâche à part ; oui si elle entre dans la tâche d'outillage commune (voir P12).
- P3 : oui. Coût nul, et c'est la matière du devlog et des captures de la page boutique, impossible à recréer après coup.
- P4 : oui. Zéro token dépensé sur une accroche qui pourrait changer avec le verdict.
- P5 : oui (c'est ma proposition). Une question de plus dans la fiche du verdict ; ce clip de 30 s est le premier outil pour collecter des listes de souhaits.
- P6 : oui. Moins de fiches, donc moins d'attention de Raphaël consommée, sans coût en tokens. Le risque de régression est couvert par P7 et P12.
- P7 : oui si elle fusionne avec P12 et l'extraction de P2 en une seule tâche d'outillage, à environ 200 000 à 300 000 tokens au lieu de trois tâches (600 000 à 900 000). Les scènes suivantes, une par constat, coûtent peu.
- P8 : oui. Ce board coûte environ 1 million de tokens, soit 3 à 7 tâches. Un comité de 3 ou 4 chefs fait l'économie d'environ 600 000 tokens à chaque fois. On réserve le board complet au verdict.
- P9 : oui si c'est le même fichier que l'inventaire de P16 (une colonne « scène » et une colonne « tâche » en plus), tenu par le CEO pour quelques milliers de tokens par tâche. Non comme mission séparée pour reconstituer l'historique.
- P10 : oui au verdict, et seulement si le moteur lit déjà les réglages tactiques. Il prouve le pilier vendeur pour deux matchs et une fiche. Non maintenant.
- P11 : non maintenant (130 000 à 200 000 tokens). Le relevé de P12 et le contrôle du point d'arrêt répondent à la même question moins cher. Oui si, après le code de l'axe, le cône reste vide et qu'il faut le voir pour comprendre pourquoi.
- P12 : oui, dans la tâche d'outillage commune. Le relevé se fait sur le match 42 et une poignée de graines fixes, pas sur un lot de 100 tant que P14 n'est pas réglée (1 h 45 par lot). Les chiffres sont notés, jamais visés.
- P13 : non. Ajouter un interrupteur dans chaque tâche suivante coûte quelque chose à chaque fois. Comparer avant et après chaque fusion avec P12, sur les mêmes graines, donne la même attribution gratuitement.
- P14 : oui, en priorité, avant 2.3. Le lot est 10 fois plus lent qu'avant, et 2.5 et 2.6 reposent entièrement sur lui ; sans correction, chaque cycle de 2.6 coûte une demi-journée. Critère : comportement identique avant et après sur les mêmes graines.
- P15 : oui. Une note du CTO validée par Raphaël, quelques milliers de tokens, et elle protège le verdict, la décision qui fixe tout ce qu'on vendra.
- P16 : oui. Environ 50 000 tokens, et la liste devient finie, ce qui rend le reste de l'étape chiffrable. Les principes de placement (couverture, cadrage) se greffent sur la recherche de l'axe déjà prévue, pas sur une mission nouvelle.
- P17 : oui si elle est ajoutée à la recherche sur l'axe déjà prête, plafonnée à environ 50 000 à 100 000 tokens, et après lecture de `recherche/index-recherches-web.md`. Non comme mission séparée à 150 000 à 250 000 tokens maintenant : ce chiffre n'est utile qu'en 2.5 et 2.6.
- P18 : oui (c'est ma proposition). Une colonne remplie par le CEO, zéro euro. Sans elle, impossible de dire combien de tâches tient un mois de forfait, ni de comparer A et C après coup.
- P19 : oui (c'est ma proposition). Rien n'est engagé avant le verdict. Après un verdict « 22 agents », chaque mois de page en ligne ajoute 200 à 500 listes de souhaits (hypothèse grossière, niche sans publicité), soit environ 20 à 100 ventes de plus au lancement. Les frais d'inscription (environ 100 dollars) ne sont engagés que par Raphaël.

Économie de ce tour : en regroupant P2, P7 et P12 en une seule tâche, en greffant P16 et P17 sur la recherche existante, et en écartant P11 et P13 maintenant, on dépense environ 0,4 à 0,6 million de tokens au lieu d'environ 1,5 à 2 millions si chaque proposition retenue devient sa propre tâche.

## chef-supporter

chef-supporter, tour 2

DÉSACCORDS :

1. Le retard de 0,6 s du marqueur. Je ne suis pas d'accord avec Opérations ni avec Moneymaker, qui le rangent d'office parmi les défauts de logique « à corriger en route ». Si on « corrige » ce retard, on fabrique un défenseur qui démarre avant que la passe parte. Moi, devant l'écran, je repère ça aussi vite qu'un tireur seul : un défenseur télépathe, c'est aussi faux qu'un défenseur endormi. La Recherche a raison sur le fond. Un vrai défenseur ne rattrape pas son retard au réflexe, il le rattrape parce qu'il était déjà bien placé, côté but. Le seul cas où je parle de défaut de logique, c'est celui du Game Director : un marqueur qui reste planté alors que la passe est visible depuis longtemps. Ma position : on fait le diagnostic sans toucher au code que propose le CTO, on garde les 0,7 s sans source contraire, et on règle le problème par le placement de l'axe.

2. Le point d'arrêt après l'axe. Je suis avec l'Avocat, le CMO et Opérations, contre ceux qui veulent enchaîner directement. Je ne demande pas un seuil chiffré. Je demande un coup d'œil : sur le match 42, est-ce que je vois enfin des défenseurs entre le tireur et le but ? Si oui, on passe à 2.3 tout de suite, quel que soit le score. Si non, ça ne sert à rien de tester un tacle : il n'y aura jamais personne au contact pour le tenter. Ce coup d'œil coûte une fiche à Raphaël, pas une étape.

3. La fiche 2.2g + 2.2h avant tout nouveau code. Production a raison. Construire l'axe sur deux tâches que personne n'a regardées, c'est poser un étage sur des fondations qui n'ont pas été contrôlées. Je ne veux juste pas que ça bloque la recherche sur l'axe : elle ne touche pas au code, elle peut partir maintenant.

4. Qui trace la frontière entre défaut de logique et ajustement chiffré. Là, je ne suis pas d'accord avec Moneymaker, qui veut que le CTO tranche seul. La bonne définition est celle du Game Director, de Bon Sens et de l'Avocat : quelqu'un qui regarde un seul match, sans compteur, dit « aucun joueur ne fait ça ». C'est un jugement d'œil, et l'œil du projet, c'est Raphaël (la passe de 1:27, c'est lui qui l'a vue). Donc Raphaël valide la phrase une fois. Au quotidien, le CTO range chaque défaut dans une case, et Raphaël peut le changer de case quand il passe sa fiche. Sur la règle d'Opérations (« dans le doute, en 2.6 ») : d'accord pour tout ce qui ne se voit que dans un lot. Mais si ça se voit à l'écran, ça ne part pas en 2.6.

CE QUE JE CONCÈDE :
- La Recherche m'a convaincu sur les 0,6 s. Au tour 1, je disais « si c'est un bug, on corrige tout de suite ». Je retire l'idée qu'un retard réaliste puisse être un bug. Ce qui serait un bug, c'est un défenseur qui ne réagit pas du tout.
- La Recherche et Production ont raison : la liste A, c'est surtout des gestes, avec un seul principe de placement. La couverture et le cadrage vers l'extérieur manquent. Un fan les remarque tout de suite (l'arrière central qui monte au duel sans que personne ne couvre derrière lui).
- L'Avocat a raison : si 2.6 se passe mal, ça peut faire tomber les 22 agents pour une simple raison de méthode. Or c'est justement ce qui me ferait acheter le jeu. Il faut écrire avant 2.6 comment on compte les 3 cycles.
- Bon Sens et Opérations ont raison sur le coût : un board complet pour une question de méthode, c'est cher.

POSITION FINALE : modifiée sur deux points, le fond ne change pas. Je reste sur A, l'axe en premier. Ce qui change : 1) j'ajoute le coup d'œil après l'axe (objection 3 de l'Avocat : sinon on teste 2.3 dans des situations qui n'existent pas en vrai) ; 2) le retard de 0,6 s n'est plus pour moi un bug à corriger, c'est un point à diagnostiquer (argument de la Recherche sur le placement).

VOTE : A, sous cette forme :
1. D'abord la fiche 2.2g + 2.2h sur le Mac. En parallèle, la recherche sur l'axe part, sans code.
2. Ensuite le principe « protéger l'axe et le but », avec sa source, plus le diagnostic sans code sur le marqueur. On ne touche pas aux 0,7 s sans source.
3. Un coup d'œil de Raphaël sur le match 42 : est-ce que des défenseurs se placent dans le cône de tir ? Aucun seuil. Si oui, on passe à 2.3.
4. Puis 2.3a-b, 2.3c et 2.4. Un défaut visible à l'œil sur un seul match se corrige en route. Tout le reste est noté et attend 2.6.
5. La frontière tient en une phrase validée par Raphaël. Le CTO classe, Raphaël peut reclasser.

PROPOSITIONS :
P1 : oui. Je la porte. On en fait une seule page commune avec la planche de la DA, cochée à chaque fiche, en 2 ou 3 minutes. C'est la liste de ce qui fait désinstaller un vrai joueur.
P2 : oui. Le match témoin d'abord, c'est le moins cher. L'extraction automatique des instants vient ensuite si les fiches s'allongent. Raphaël doit voir ce qu'un principe a changé, sans lire un total de buts.
P3 : oui. Pour quasiment rien. Moi, un devlog avec « voilà ce que faisait notre moteur avant de savoir défendre », je le lis et je le partage. Ces images-là, on ne pourra plus les refaire après.
P4 : oui. Une page boutique sans match montrable, c'est une promesse, et je n'y crois pas.
P5 : oui. C'est mon test à moi : est-ce que j'envoie ces 30 secondes à mes potes ? Si on ne comprend pas pourquoi le but est arrivé, les 22 agents ne servent à rien pour le joueur.
P6 : oui si la liste P1 est cochée à chaque fiche et si P7 existe. Sinon, une régression du genre de la passe de 1:27 reste cachée trois tâches de plus.
P7 : oui. Un défaut déjà vu qui revient, c'est le pire. Côté joueur, c'est la mise à jour qui casse ce qui marchait. À fusionner avec la banque de scènes de Vision.
P8 : oui si Raphaël garde le droit de demander le board complet, et si les propositions libres ont un canal ailleurs. Je ne vois aucun intérêt joueur à dépenser un million de tokens là-dessus.
P9 : oui si ça reste léger (une ligne par tâche). C'est aussi la base de ce que les moddeurs voudront comprendre un jour.
P10 : oui, au verdict au plus tard. C'est la promesse du jeu : si je ne vois pas la différence entre bloc bas et pressing haut, je me sens volé.
P11 : oui si ça reste un outil de développement, jamais dans le jeu vendu. Un cône de tir affiché en jeu, on frôle la vérité affichée. Pour Raphaël, c'est son œil en mieux.
P12 : oui, noté et jamais visé. C'est ce qui permet de savoir en 2.6 quel principe a fait quoi, et donc de ne pas perdre les 22 agents bêtement.
P13 : oui si le CTO confirme que ça ne coûte pas un interrupteur ingérable par règle. Je n'ai pas d'angle joueur dessus, sauf que ça sert P12.
P14 : oui, en priorité. Si le lot est 10 fois plus lent, c'est une régression. Attendre 1 h 45 qu'une barre se remplisse, je déteste ça comme joueur, et Raphaël en paie le prix à chaque cycle.
P15 : oui. Je ne veux pas que le pilier qui me fait acheter le jeu tombe à cause d'une règle de comptage floue. On l'écrit avant de voir les chiffres.
P16 : oui. Liste fermée, ajouts validés par Raphaël. Couverture, cadrage, tenir la ligne : un fan voit tout de suite une défense qui n'en fait aucun. Sans liste, « tous les grands principes » n'a pas de fin.
P17 : oui. Sans repère réel, « 0 défenseur sur 155 tirs » ne se compare à rien. Et un tir contré, c'est un vrai moment de match que j'ai envie de voir.
P18 : oui. Je n'ai pas d'angle joueur dessus, mais c'est gratuit et ça montre où part le forfait.
P19 : oui, seulement après le verdict s'il conclut à 22 agents. Une page boutique qu'il faudrait refaire après un repli par zones, c'est la meilleure façon de décevoir les premiers qui l'ont mise en liste de souhaits.

## chef-operations

CHEF-OPÉRATIONS, tour 2

DÉSACCORDS :

1. Retard de 0,6 s du marqueur. Je donne raison à **Recherche** contre ma propre réponse du tour 1 et contre le **CTO**, **Moneymaker** et le **Game Director**, du moins sur la forme. Le temps de réaction retenu le 13 est de 0,7 s. « Partir 0,6 s après » ne suffit donc pas à faire un défaut de logique. Le classer d'office comme tel, c'est risquer de rendre le défenseur surhumain pour masquer l'axe manquant, soit le schéma de la passe de 1:27. En revanche, Recherche a tort s'il veut ne rien vérifier. Le diagnostic sans code proposé par le CTO sur le match 42 tranche la question pour presque rien. Si le marqueur ne réagit pas du tout à une passe visible, c'est un défaut de logique et on le corrige en route. Si c'est seulement le délai de réaction, on n'y touche pas sans source.

2. Point d'arrêt après l'axe. Je le maintiens, avec l'**Avocat du diable** et le **CMO**, contre ceux qui enchaînent directement (**Production**, **CTO**, **Vision long terme**). Il coûte un seul match, le 42, déjà rejoué à chaque tâche. On regarde si des défenseurs se placent entre le tireur et le but, sans aucun seuil chiffré. Sans ce contrôle, 2.3 se coderait sur des situations qui n'existent pas, et ses fiches de test seraient invérifiables, ce que le CTO dit lui-même dans son point 3. Le CTO se contredit donc en refusant l'arrêt.

3. Fiche commune 2.2g + 2.2h avant tout nouveau code. Je suis d'accord avec **Production** sur le code, mais pas sur un gel total. La recherche sur l'axe, le diagnostic du marqueur et l'inventaire des principes ne sont pas du code : ils peuvent avancer pendant que Raphaël teste. Bloquer tout le studio derrière une fiche Mac fait perdre une demi-journée pour rien.

4. Qui trace la frontière entre défaut de logique et ajustement chiffré. **Moneymaker** a tort de la confier au CTO seul. La définition s'écrit une fois, validée par Raphaël, avec la phrase de **Bon Sens** : « se décrit sans chiffre de match ». Ensuite, le CTO classe chaque cas. En cas de doute, le cas va dans la liste des anomalies renvoyées à 2.6, visible dans le suivi. Raphaël ne doit pas arbitrer chaque cas, sinon on recrée une file d'attente sur son attention.

Correction de coût adressée à **Bon Sens** et **Recherche** (et à moi-même au tour 1) : nous avons tous compté « 100 matchs en environ 8 minutes ». C'est faux. Le suivi dit 100 matchs en 1 h 45, soit environ 1 minute par match. Leur « petit lot de 100 matchs après chaque principe » coûte donc une demi-journée de machine à chaque fois, tant que P14 n'est pas faite.

CE QUE JE CONCÈDE :
- Le Game Director, le CTO, Bon Sens et Recherche ont raison : la formule « régler la cause des 54 buts » de B revient à viser un chiffre. Ce que je voulais dans B, c'est un contrôle de comportement après l'axe. On l'obtient aussi avec A plus un point d'arrêt.
- Recherche a raison sur le marqueur (voir désaccord 1).
- L'Avocat du diable a raison : « 2.2 s'éternise » ne justifie pas de changer de méthode, puisque la durée n'est pas un critère. Ce qui pèse vraiment, c'est le rythme des fiches Mac et les tokens, et ce sont P6, P14 et P18 qui y répondent.

POSITION FINALE : modifiée, de B à A avec un point d'arrêt comportemental après l'axe. Deux arguments m'ont fait bouger : celui de Recherche sur le 0,6 s, qui retire le deuxième volet de mon B, et celui de Bon Sens et du CTO, pour qui B formule une cible chiffrée.

VOTE : A, dans cette forme. (1) Fiche 2.2g + 2.2h passée par Raphaël avant tout nouveau code ; en parallèle, la recherche sur l'axe, l'inventaire des principes (P16) et le diagnostic sans code du marqueur. (2) Code du principe « axe ». (3) Point d'arrêt : sur le match 42, des défenseurs se placent-ils dans le cône de tir ? Comportement vu, aucun seuil. (4) Puis 2.3a-b, 2.3c, 2.4, 2.5, en ne corrigeant en route que les défauts de logique, selon la définition validée par Raphaël. (5) La règle des 3 cycles commence en 2.6, avec la façon de compter écrite avant (P15).

PROPOSITIONS :
- P1 : oui si on la fusionne avec la planche de la Direction artistique en une seule liste, intégrée au modèle de fiche de test. Deux fichiers pour la même chose, ce serait un fichier jamais lu. Chaque absurdité de la liste devient ensuite une scène de P7.
- P2 : oui. Le match témoin existe déjà (le 42, graine fixe, empreinte reproductible). L'extraction des instants n'est à faire que dans le même outil que P12, pas comme tâche séparée.
- P3 : oui si c'est une ligne dans la fiche de test, écrite par le CEO, sans agent ni nouveau fichier. Coût nul, et c'est irrécupérable plus tard.
- P4 : oui. Rien n'est à dépenser côté Marketing avant le verdict.
- P5 : oui. C'est une question de plus dans la fiche du verdict, coût nul.
- P6 : oui, c'est la mienne. Une fiche Mac par principe, à condition que P7 tourne à chaque fusion pour attraper les régressions entre deux fiches.
- P7 : oui, prioritaire. C'est la leçon directe de 2.2e : la Qualité a laissé passer ce que Raphaël a vu. Rejouer 3 à 5 scènes à graine fixe coûte environ 3 à 5 minutes au rythme actuel. Une tâche d'outillage, et ops-formateur ajoute l'étape au skill de la Qualité (environ 100 000 tokens). Le contrôle bloque la fusion automatique en cas d'écart. Il faut l'accord du CTO et de la Qualité sur qui le porte.
- P8 : oui. Par défaut, un comité restreint (CTO, Qualité, Recherche, Production) pour l'ordre de travail à l'intérieur d'une étape, soit environ 600 000 tokens d'économie chaque fois. Si Raphaël veut des propositions libres, un tour unique écrit sans débat suffit. Le board complet reste pour le verdict. ops-couts relève le coût réel de ce board pour comparer.
- P9 : oui s'il est fusionné dans l'inventaire de P16 (colonnes principe, source, règle, tâche, scène), dans un seul fichier. Un registre de plus, ce serait un doublon de mémoire.
- P10 : oui si on l'inscrit maintenant en une ligne du suivi, à lancer à la première étape où le moteur lit des consignes tactiques. Je ne sais pas si c'est déjà le cas à l'étape 2, hypothèse : non. Rien à dépenser aujourd'hui.
- P11 : oui, avant 2.3, en une seule tâche (130 000 à 200 000 tokens). C'est le seul outil qui permet à Raphaël de vérifier lui-même le point d'arrêt après l'axe, sans tableau. Ça vaut mieux que de lui demander de lire un relevé.
- P12 : oui si le relevé se fait sur le match 42 plus 10 à 20 graines fixes, et non sur 100 matchs tant que le lot prend 1 h 45. Il faut le fusionner avec P13 et P2 dans un seul outil de relevé. Ce qu'on note sert de signal, jamais de cible.
- P13 : oui si les interrupteurs se limitent aux règles ajoutées à partir de maintenant (axe, 2.3, 2.4), prévus dans chaque tâche, sans rétro-équiper 2.0 à 2.2. Avec P12 et des principes ajoutés un par un, l'avant/après suffit déjà presque, et le rétro-équipement coûterait sans servir.
- P14 : oui, prioritaire, avant 2.3. C'est une régression d'un facteur 10, et chaque lot coûte une demi-journée. Critère : empreinte identique avant et après sur les mêmes graines. Le mécanisme d'empreinte existe déjà (1.4c).
- P15 : oui. Une note du CTO validée par Raphaël, quelques milliers de tokens, à faire avant 2.6 et sans board.
- P16 : oui, en l'ajoutant à la mission de recherche sur l'axe déjà prévue (environ 50 000 tokens de plus) et en y absorbant P9. C'est la vraie réponse à « ça s'éternise » : Raphaël voit une liste finie.
- P17 : oui si on regarde d'abord l'index des recherches web, si on la couple à la mission sur l'axe, et si elle ne bloque rien. Sans repère, le compteur reste un signal « sans source », ce qui est acceptable.
- P18 : oui. C'est le travail d'ops-couts, une colonne dans le suivi, zéro euro. C'est la seule façon de juger après coup si A a coûté moins que C.
- P19 : oui, rien avant le verdict, et seulement s'il conclut à 22 agents.

Coût total de ce que je retiens en code : P14, puis un outil commun P7 + P12 + P13 + P2, puis P11. Soit 3 à 4 tâches, environ 0,5 à 1,2 million de tokens, l'équivalent de ce board. Je conseille de les faire avant le passage à Ultra le 22 décembre seulement si la limite d'usage le permet. Sinon, l'ordre est P14, puis P7, puis P11.

Leçon à inscrire dans les skills (ops-formateur, sur proposition au CEO) : la définition du défaut de logique entre dans le modèle de fiche de mission du moteur, et le contrôle de non-régression entre dans le skill de la Qualité. Le constat qui le justifie : 2.2e a été acceptée par la Qualité et fusionnée avec la passe de 1:27.

## chef-vision-long-terme

VISION LONG TERME, tour 2

DÉSACCORDS

1. Le retard de 0,6 s du marqueur. Je suis en désaccord avec le CTO, les Opérations et le Moneymaker, qui le classent d'avance comme défaut de logique. Je suis aussi en désaccord avec la Recherche quand elle dit qu'il ne faut pas y toucher, sans nuance.
- Le Moneymaker et les Opérations ont tort de le corriger d'office. Si on raccourcit ce retard sans source alors que la réaction retenue est de 0,7 s, on crée un défenseur surhumain. Ce serait une rustine de plus, de la même famille que celle de 2.2e. À 3 ans, un moteur fait de compensations cachées ne se règle plus et ne passe plus d'une version à l'autre.
- Le bon critère est celui du Game Director. Si le marqueur ne réagit pas à un signal visible (la passe part, le corps du passeur l'annonce), c'est un défaut de logique, et il se corrige en route. Si le marqueur réagit normalement, ce n'est pas un défaut.
- Dans le second cas, il ne faut pas toucher au délai. Le vrai remède est un principe sourcé : le placement préalable côté but, plus la lecture du passeur. C'est ce que dit la Recherche.
- Il faut donc d'abord le diagnostic sans code sur le match 42, que demande le CTO, avant de classer quoi que ce soit.

2. Le point d'arrêt après l'axe. Je change de camp et rejoins l'Avocat du diable, le CMO et les Opérations. Au tour 1, je voulais enchaîner. Le Game Director, la Production et les autres qui veulent enchaîner sans arrêt ont tort, pour deux raisons :
- Le CTO l'écrit lui-même (son point 3) : un tacle, une faute ou un duel ne se vérifient que si un défenseur se tient entre le porteur et le but.
- Ce point d'arrêt coûte un seul match regardé. Il ne pose aucun seuil chiffré : on vérifie seulement que des défenseurs entrent dans le cône. C'est aussi la première scène de la banque de scènes (P7).

3. La fiche commune 2.2g + 2.2h avant tout nouveau code. La Production a raison. Bâtir l'axe sur deux tâches fusionnées mais non validées, c'est poser une fondation sur une dalle pas réceptionnée. Deux choses peuvent toutefois partir en parallèle, puisqu'elles ne touchent pas au code : la recherche sur l'axe et le diagnostic du match 42.

4. Qui tranche la frontière entre défaut de logique et ajustement chiffré. Je suis en désaccord avec le Moneymaker, qui la confie au CTO seul.
- Cette frontière est l'application concrète du principe de Raphaël du 12 décembre. Elle servira pendant des années : dans chaque étape du moteur, dans les correctifs après la sortie, au passage éventuel à Godot. C'est donc une règle de fond, et c'est à Raphaël de la valider.
- Ensuite, le CTO l'applique au cas par cas, et tout cas douteux part en 2.6 (condition des Opérations).
- La formulation à retenir est celle de l'Avocat, complétée par celle de Bon Sens : un comportement qu'aucun vrai joueur n'aurait, visible sur un seul match, relève de la logique. Un écart de fréquence sur un lot relève du chiffré. Si on a besoin d'un chiffre de match pour décrire le défaut, il attend 2.6.

CE QUE JE CONCÈDE

- À Bon Sens : ma propre exception du tour 1 (« plus de 80 buts ») était un seuil chiffré. Elle contredit le principe de Raphaël. Je la retire et la remplace par sa phrase : un défaut de logique se décrit sans chiffre de match.
- À l'Avocat du diable : son objection 1 est la plus importante du board vue à long terme. La règle des 3 cycles peut fermer la voie des 22 agents pour une raison de méthode. C'est la porte la plus lourde du projet, et A ne la protège que si P12, P7 et P15 sont adoptées. A sans ces trois propositions ne suffit pas.
- À Bon Sens et à la Production : ce board aurait dû être un comité restreint.

POSITION FINALE

A est maintenu, avec deux modifications :
- J'ajoute un point d'arrêt comportemental après l'axe. L'argument décisif est le point 3 du CTO, repris par l'Avocat dans son objection 3 : les principes de 2.3 ne sont vérifiables que si l'axe est protégé.
- Je retire le seuil des 80 buts, à cause de l'argument de Bon Sens.

VOTE : A, sous la forme suivante.

0. Avant tout nouveau code :
- Raphaël passe la fiche 2.2g + 2.2h.
- La frontière logique / chiffré est écrite et validée par Raphaël.
- Le diagnostic sans code du match 42 est fait (le retard du marqueur relève-t-il de la logique ou non ?).
- En parallèle : la recherche sur l'axe, avec l'inventaire des principes (P16).

1. Une tâche d'outillage unique, qui regroupe P12, P7 et P13 : relevé de signaux, scènes rejouées à graine fixe, interrupteurs. P14 peut s'y joindre si c'est la même équipe.

2. Le principe de l'axe, puis le point d'arrêt : des défenseurs entrent-ils dans le cône sur le match 42 ? On ne pose aucun seuil.

3. Puis 2.0b, 2.3a-b, 2.3c, 2.4 et 2.5. Chaque principe a son relevé, sa scène et une fiche Mac par principe.

4. P15 est écrit avant 2.6.

PROPOSITIONS

- P1 : oui. À fusionner avec la planche de la Direction artistique : un seul fichier, pas deux listes. Chaque absurdité repérée devient ensuite une scène de P7.
- P2 : oui. Le match témoin est la première scène de la banque. L'extraction automatique des instants peut s'ajouter à l'outil de P12 plus tard.
- P3 : oui. Coût nul. Les images « avant » seront impossibles à recréer une fois le moteur corrigé. C'est le seul actif de communication qui se perd si on ne le garde pas maintenant.
- P4 : oui, à condition que P3 continue d'ici là.
- P5 : oui, si c'est formulé comme une question de lisibilité (« comprend-on pourquoi le but arrive ? ») et jamais comme un chiffre. À poser au verdict avec P10.
- P6 : oui si P7 existe. Sans contrôle automatique, regrouper les fiches retarde la découverte des régressions, ce qui est exactement ce qu'on veut éviter.
- P7 : oui, en priorité, avec une condition : chaque scène décrit du football avec sa source, pas du code. Elle reste alors utile en cas de repli par zones, au passage à Godot et pour les correctifs après la sortie. C'est l'actif qui se cumule le plus.
- P8 : oui. Le board complet est réservé au verdict de fin de prototype et aux décisions qui engagent le projet.
- P9 : oui, à fusionner avec P16 dans un même fichier : l'inventaire dit ce qui manque, le registre dit ce qui existe, avec sa source et sa scène. À 3 ans, c'est la colonne vertébrale du moteur et la matière d'un éventuel outil de modding.
- P10 : oui, inscrit dès maintenant dans les critères du verdict (P15). Un moteur juste en moyenne mais sourd aux consignes trahit le second pilier du jeu. On le fait passer au verdict si le moteur lit déjà les consignes à l'étape 2, sinon à la première étape qui les lit. Je ne sais pas si c'est déjà le cas.
- P11 : oui si le calque lit les mêmes données que l'outil de P12, pour ne rien coder deux fois. Il passe après P7 et P12. À plus long terme, une vue d'analyse tactique du replay pourrait devenir une fonction pour le joueur, à condition de ne montrer que des positions, jamais une valeur cachée.
- P12 : oui. C'est ce qui rend A sûre et 2.6 lisible.
- P13 : oui si les interrupteurs sont construits dans la même tâche que P12. Ils servent aussi à comparer honnêtement le moteur à 22 agents et le repli par zones au moment du verdict.
- P14 : oui, maintenant. Un jeu de gestion simule beaucoup de matchs par saison, donc la vitesse du moteur est une contrainte de structure pour des années. Une perte d'un facteur 10 non expliquée se paie à chaque cycle futur. Il faut un contrôle de vitesse permanent, avec une empreinte identique avant et après.
- P15 : oui. C'est la décision la plus lourde et la moins réversible du projet, et elle doit être écrite avant de voir les chiffres.
- P16 : oui, avec P9. La liste est figée, et tout ajout passe par une ligne explicite validée par Raphaël.
- P17 : oui si l'index des recherches web est vérifié d'abord et si la licence des données est compatible. Un repère réel de défenseurs dans le cône servira pour toutes les versions du moteur.
- P18 : oui. À 12 mois, c'est la seule donnée qui permet de prévoir ce qu'un mois de forfait construit.
- P19 : oui, après un verdict qui conclut à 22 agents. Les listes de souhaits se cumulent : chaque mois de page en ligne avant le lancement compte.

## chef-avocat-du-diable

AVOCAT DU DIABLE, tour 2 (je ne vote pas)

Le consensus qui se dessine est le suivant : A, l'axe en premier, « A et B c'est pareil », un relevé après chaque principe, une frontière écrite, des fiches groupées et de la non-régression. C'est lui que j'attaque.

DÉSACCORDS :

1. **Production, Bon Sens, Direction artistique, Supporter et Vision long terme : « A et B donnent le même ordre, l'axe est la cause des 54 buts ».** Cette équivalence repose sur une hypothèse que le CTO lui-même présente comme une opinion (« je pense »). Il est le seul à demander un diagnostic sans code avant de coder l'axe. Les autres l'ont absorbé sans le reprendre. Un détail chiffré en plus : 54 buts sur 155 tirs, c'est environ 35 % de conversion. L'absence de défenseur dans le cône explique peut-être qu'il y ait beaucoup de tirs. Elle n'explique pas forcément qu'ils rentrent aussi souvent : le gardien, la précision du tir ou la physique du ballon peuvent jouer aussi. Je n'ai pas de taux réel sourcé pour un tir non contré à 14 m, c'est donc une hypothèse. Mais tant qu'elle n'est pas écartée, « l'axe règle la cause » reste un pari. Seule la Recherche (« ce qui me ferait changer d'avis ») l'a vu.

2. **CTO, Opérations, Moneymaker et Supporter classent le retard de 0,6 s comme un défaut de logique. Recherche dit « réel, n'y touchez pas ».** Les deux camps ont tort sur le même point. Ce n'est pas le délai du marqueur qui pose question, c'est l'asymétrie. Depuis 2.2h, le receveur visé « n'attend pas ». S'il démarre sans délai alors que le marqueur subit 0,7 s, le moteur donne à l'attaquant une anticipation qu'il refuse au défenseur. Or un vrai défenseur lit lui aussi le corps du passeur. Corriger le délai sans source contredit le principe de Raphaël, et c'est ce que proposent CTO, Opérations et Moneymaker. Le déclarer réel sans regarder le receveur ne tient pas non plus, et c'est la position de Recherche. Le test : vérifier dans le code quel délai s'applique au receveur et quel délai au marqueur, sur la même passe.

3. **Bon Sens : « la décision est réversible, on revient à C sans rien perdre ».** C'est faux. Après deux ou trois principes empilés sans mesure, revenir à C ne rend pas l'attribution perdue. La réversibilité n'existe que si P12 et P7 sont en place.

4. **Bon Sens, Recherche, Moneymaker et Opérations chiffrent leurs relevés à partir de « 1 300 matchs en 1 h 45 ».** Le CTO a corrigé ce chiffre : c'est 100 matchs en 1 h 45. Le relevé à 100 matchs que Bon Sens estime à « environ 8 minutes » prend donc 1 h 45 par principe. P12, tel qu'il est proposé, est sous-estimé d'un facteur 13.

5. **Game Director, CTO, Production et Recherche : enchaîner 2.3 sans point d'arrêt après l'axe.** Le CTO fournit lui-même l'argument contraire dans son point 3 : un tacle ou un duel ne se vérifie que si un défenseur se trouve entre le porteur et le but. On ne peut pas dire à la fois « 2.3 dépend techniquement de l'axe » et « pas besoin de vérifier l'axe avant 2.3 ».

6. **Moneymaker : « la frontière est tranchée par le CTO ».** Le CTO jugerait alors ses propres livraisons. **Opérations : « si le CTO ne sait pas trancher, ça va en 2.6 ».** Ce défaut range précisément les cas ambigus, ceux du type des 54 buts, dans la seule fenêtre où le compteur des 3 cycles tourne. Il aggrave mon objection 1.

7. **Bon Sens, sur la frontière.** Sa règle dit qu'un défaut de logique « se décrit sans chiffre de match ». Son propre exemple, « le marqueur part 0,6 s après », est un chiffre. Le Game Director définit le défaut comme « vu à l'œil, sans compteur », alors que les 0,6 s ne se voient pas sans le calque P11. Le CTO ajoute « principe ajouté qui ne se voit pas à l'écran », une clause qui peut tout absorber. Cela fait quatre définitions incompatibles. Le « tout le monde la veut » masque l'absence d'accord.

8. **Vision long terme : l'exception « plus de 80 buts ».** C'est un seuil chiffré qui sert de condition d'action, donc exactement ce que le principe de Raphaël interdit. Et son autre déclencheur, « des tirs sans aucune opposition », est déjà rempli aujourd'hui.

CE QUE JE CONCÈDE :

- Mon objection de détail tombe à moitié. CTO, Production et Game Director montrent que C produit ses propres sous-tâches : 2.2e a amené la passe de 1:27, 2.2h les 54 buts, et la série 23, 15, 40, 29, 54 buts. C est écarté pour de bonnes raisons, je ne le défends plus.
- Je retire l'objection 1 du tour 1 dans sa forme « A sans mesure ». P12 et P15 sont repris par une large majorité. Elle reste en partie debout (voir plus bas).
- B, comme option distincte, a reçu une vraie réponse : « régler la cause des 54 buts » revient à viser un chiffre (Recherche, Bon Sens, CTO). Ce qui restait de B, c'est le point d'arrêt, et il n'a pas besoin de l'étiquette B.

OBJECTIONS ENCORE DEBOUT :

1. **[Peut tuer la décision] La concentration des causes en 2.6.** Elle n'est réduite que si P12 et P15 sont réellement faits avant 2.3, pas promis.
   - Ce qui la ferait tomber : la règle de comptage des 3 cycles écrite et validée par Raphaël, et un premier relevé de référence enregistré dans le suivi avant 2.3a.

2. **[Peut tuer la décision] « L'axe est la cause des 54 buts » n'est pas démontré.**
   - Ce qui la ferait tomber : le diagnostic sans code du CTO sur le match 42, qui sépare trois choses. D'abord, les tirs sans défenseur dans le cône. Ensuite, le retard du marqueur par rapport au receveur. Enfin, le taux de conversion des tirs, comparé au repère de recherche/statistiques/01 s'il existe.

3. **[Fragilise] La frontière logique / chiffré n'a pas de définition commune.**
   - Ce qui la ferait tomber : une phrase unique, validée par Raphaël, appliquée aux trois cas connus (1:27, 155 tirs sans défenseur, 0,6 s) avec un résultat sans ambiguïté pour chacun. Le cas douteux doit avoir un arbitre nommé, Raphaël, et non un défaut qui l'envoie en 2.6.

4. **[Fragilise] Pas de point d'arrêt après l'axe.**
   - Ce qui la ferait tomber : le CTO confirme que les tests de 2.3 se font sur des scènes isolées (P7) et non sur le match complet. Sinon, un contrôle de comportement sur le match 42 avant 2.3a : des défenseurs sont-ils dans le cône, oui ou non, sans seuil.

5. **[Fragilise] L'asymétrie de délai entre receveur et marqueur (voir désaccord 2).**
   - Ce qui la ferait tomber : la lecture du code montre que receveur et marqueur subissent le même délai de réaction après la passe.

6. **[Détail, mais coûteux] Le temps machine de P12 est faux d'un facteur 13.**
   - Ce qui la ferait tomber : soit P14 est fait d'abord et le lot revient à environ 10 minutes, soit le relevé se limite au match 42 et à quelques graines.

PROPOSITIONS :

- **P1 :** fait doublon avec P2, P7 et P9, qui sont aussi des listes de choses à revoir. Chaque item ajoute des minutes à chaque fiche de Raphaël, et c'est sa charge qui est le goulot. Elle résiste seulement si elle fusionne avec P7, comme liste des scènes rejouées, et non comme case à cocher à la main.
- **P2 :** l'extraction automatique (Game Director) suppose que la visionneuse sait aller à un instant donné, ce qui n'est pas vérifié. Un match témoin à graine fixe, c'est n = 1. Elle résiste dans la version du Supporter (graine fixe, quelques séquences), au coût presque nul.
- **P3 :** elle résiste. Coût quasi nul, et ce qui n'est pas gardé maintenant est perdu. Seule réserve : ne pas montrer en public le match à 54 buts avant que le moteur sache défendre.
- **P4 :** elle résiste.
- **P5 :** c'est la plus dangereuse de la liste. Elle fait entrer un critère de vitrine dans un verdict technique, sur une visionneuse HTML non polie. Un moteur à 22 agents sain mais encore laid pourrait perdre face au repli pour une raison d'image. Elle n'est acceptable qu'en question notée, explicitement exclue du choix « 22 agents ou zones ».
- **P6 :** j'en suis coauteur et je l'attaque quand même. Grouper les fiches retarde la détection des régressions de type 2.2e, au moment même où A empile des principes. Elle n'est recevable qu'avec P7 en place avant elle.
- **P7 :** elle résiste. C'est la mesure qui répond le mieux à 2.2e, et elle sert aussi à faire tomber mon objection 4. Hypothèse non vérifiée : la graine fixe et un rejeu déterministe existent. Le CTO doit le confirmer avant de la chiffrer.
- **P8 :** elle résiste, à une condition. Qui décide qu'une question est « interne à une étape » ? Ce board a été demandé par Raphaël, et c'est la partie « propositions libres » qui le justifiait. Il faut une règle écrite, et le dernier mot reste à Raphaël.
- **P9 :** doublon de P16 et du suivi des étapes, avec un fichier de plus à tenir à chaque tâche. Elle n'est utile que fusionnée dans P16 : une seule table, pas deux.
- **P10 :** n = 1 paire et une chance sur deux de deviner juste. Le test ne prouve rien sous trois ou quatre paires mélangées par quelqu'un d'autre que Raphaël (le CEO). Et le Game Director admet ne pas savoir si le moteur lit déjà des consignes à l'étape 2. Elle résiste si elle est reportée là où ces consignes existent, avec plusieurs paires.
- **P11 :** elle résiste, et c'est la seule qui permet à Raphaël de voir lui-même le retard de 0,6 s et l'asymétrie du désaccord 2. Elle a sa place avant ou avec le diagnostic du CTO, pas après.
- **P12 :** son principe résiste, son coût est faux (voir objection 6). Elle dépend de P14, ou doit se réduire au match 42 et à quelques graines.
- **P13 :** l'effet « avec ou sans » une règle, mesuré en présence de toutes les autres, ne dit rien de leurs interactions. Et un interrupteur par règle, c'est une case de configuration de plus dans chaque tâche future, ainsi qu'une tentation de régler par essais. P7 et P12 couvrent l'essentiel. Elle ne vaut que pour l'axe, une fois, pour trancher le diagnostic.
- **P14 :** elle résiste, et elle passe avant P12. Un ralentissement d'un facteur 10 peut aussi être le signal d'un défaut de logique (boucle, recalculs), pas seulement une gêne. À traiter comme un diagnostic.
- **P15 :** elle résiste. Elle répond directement à l'objection qui peut tuer la décision. Une note du CTO validée par Raphaël suffit, pas un comité.
- **P16 :** contradiction interne. Production veut figer la liste, la Recherche y ajoute quatre principes de placement (couverture, cadrage, ligne, compenser l'absent). Chaque principe ajouté avant 2.6, c'est une cause de plus mêlée aux autres, ce qui aggrave l'objection 1. Elle n'est acceptable qu'avec, pour chaque ajout, sa source et un relevé P12 avant le suivant.
- **P17 :** elle résiste. Sans repère réel, « 0 sur 155 » n'a pas de point de comparaison. Il faut d'abord consulter recherche/index-recherches-web.md. Les données publiques avec la position des joueurs au tir existent probablement, mais leur licence est à vérifier. Le repère sert de comparaison, jamais de cible.
- **P18 :** hypothèse non vérifiée : le CEO dispose-t-il vraiment des tokens par tâche, ou seulement de fourchettes ? Si c'est une estimation, la colonne donne une fausse précision. Elle résiste si le chiffre est mesuré.
- **P19 :** les chiffres « 200 à 500 listes de souhaits par mois » et « 0,1 à 0,2 vente par liste » ne sont pas sourcés. Comme rien n'est engagé avant le verdict, elle résiste à condition de ne pas citer ces chiffres comme base de décision.

Celles qui résistent le mieux : P15, P14, P7, P11, P4, P3.
Les plus fragiles ou les plus coûteuses : P5, P13, P16 (liste ouverte), P12 (coût faux), P10 (dans sa forme actuelle).
