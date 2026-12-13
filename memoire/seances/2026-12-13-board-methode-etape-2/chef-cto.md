# chef-cto, board du 2026-12-13 : méthode de l'étape 2

Réponses rendues par l'agent, recopiées par le CEO depuis tour-1-reponses.md et tour-2-reponses.md.

## Tour 1 : position, sans voir les autres

POSITION : A, avec « protéger l'axe et le but » en tout premier, et le retard du marqueur (0,6 s) traité comme un défaut de logique à diagnostiquer, pas comme un réglage.

POURQUOI :
1. Régler des chiffres sur un moteur incomplet, c'est du travail à refaire. Chaque principe ajouté (duel au sol, faute, tacle, jeu de tête) déplacera à nouveau les buts, les tirs et les passes. Les huit sous-tâches de 2.2 le montrent : sur le match 42, les buts ont fait 23, 15, 40, 29, puis 54.
2. Les 54 buts ne sont pas un déséquilibre, c'est un principe absent. Aucun des 155 tirs n'a de défenseur de champ entre le tireur et le but, et aucune règle « côté but » n'existe. A le met déjà en tête de liste ; B n'ajoute donc que la formulation « régler la cause des 54 buts », qui revient à viser un chiffre.
3. La suite en dépend techniquement. Un tacle, une faute ou un duel de la tête ne se produisent et ne se vérifient sur le Mac de Raphaël que si un défenseur se trouve entre le porteur et le but. Coder 2.3 et 2.4 sur une défense sans axe donnerait des fiches de test invérifiables.

RISQUE PRINCIPAL : arriver en 2.6 avec plusieurs défauts empilés qu'on ne sait plus attribuer à une tâche. La règle des 3 cycles pourrait alors déclencher le repli par zones pour une raison de méthode, et non parce que le moteur à 22 agents ne marche pas.

CONDITIONS :
- Définir par écrit la frontière avant de repartir. Défaut de logique, corrigé tout de suite : bug, comportement qu'aucun vrai joueur n'a, match bloqué, ou principe ajouté qui ne se voit pas à l'écran. Ajustement, reporté en 2.6 : toute valeur chiffrée.
- Avant de coder l'axe, faire un diagnostic sans modification de code sur le match 42, pour séparer mes deux causes possibles (axe non protégé, marqueur parti 0,6 s après le receveur). Je pense que le saut vient de 2.2h, mais ce n'est pas prouvé.
- Garder un lot à chaque tâche fusionnée, en simple relevé, sans rien corriger dessus.
- Faire un lot de référence complet juste avant 2.6, qui ne compte pas dans les 3 cycles.
- Finir 2.0b (seuils réels) avant 2.5.

CE QUI ME FERAIT CHANGER D'AVIS :
- Vers B : si le diagnostic montre que les tirs sans opposition viennent d'un bug d'une règle existante (marquage ou couverture de 2.2b cassés par 2.2h) et non du principe manquant. C'est alors un défaut de logique, à corriger avant tout ajout.
- Vers C : si, après l'ajout de l'axe, les matchs restent trop éloignés du football pour que Raphaël puisse vérifier un tacle ou un duel aérien à l'écran.

CONFIANCE : moyenne. Je m'appuie sur la fiche et sur memoire/suivi-des-etapes.md ; je n'ai pas relu le code ni rejoué le match 42 pour ce tour.

PROPOSITIONS LIBRES :

1. Un interrupteur par règle de défense, et un rapport de différence automatique après chaque fusion.
   - Ce que c'est : chaque principe peut être coupé par un réglage ; un outil rejoue le match 42 et une vingtaine de graines fixes avec et sans la règle, et sort un tableau (buts, tirs, passes coupées, tirs sans défenseur dans l'axe).
   - Intérêt : on sait quelle tâche a déplacé quoi, au lieu que je « pense » que le saut vient de 2.2h. C'est ce qui rend A sûr, et ce qui rendra les cycles de 2.6 courts.
   - Coût : une tâche pour tech-outils (130 000 à 330 000 tokens), plus un interrupteur à prévoir dans chaque tâche suivante.
   - Hypothèse : je suppose que ces interrupteurs n'existent pas encore, à vérifier dans le code.

2. Ramener la vitesse du lot maintenant, avant 2.3, au lieu de « plus tard ».
   - Intérêt : le lot tourne à chaque tâche et sera le cœur de 2.6. À 1 h 45, chaque cycle coûte une demi-journée de Raphaël.
   - Coût : une tâche pour tech-performance, avec comme critère une empreinte identique avant et après sur les mêmes graines (aucun changement de comportement).
   - À clarifier : la fiche dit 1 300 matchs en 1 h 45, le suivi dit 100 matchs en 1 h 45 (10 minutes auparavant). Si c'est 100, c'est une régression d'un facteur 10 et la tâche passe en priorité.

3. Chaque constat de Raphaël devient une scène rejouée automatiquement.
   - Ce que c'est : la passe de 1:27, le porteur bloqué de la graine 18 et les suivants deviennent des situations de quelques secondes, avec un résultat attendu, rejouées à chaque fusion.
   - Intérêt : le défaut de 1:27 a été introduit par une correction précédente. Avec A, on empile cinq principes d'affilée, donc ce risque de régression augmente. La scène empêche un défaut déjà vu de revenir sans que personne le remarque.
   - Coût : une tâche d'outillage, puis une scène par constat (faible). C'est à cheval sur la Qualité (qualite-automatisation), à arbitrer avec son chef.

## Tour 2 : débat et étude des propositions

CTO, tour 2. Lu : la fiche, le document du tour 1 en entier, et le code par recherche ciblée (rien lancé, aucun match rejoué).

#### Réponses aux trois points attendus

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

#### DÉSACCORDS

**1. Retard de 0,6 s.** Je suis en désaccord avec Opérations, Moneymaker, Game Director, Bon Sens, et avec ma propre réponse du tour 1 : ce n'est pas un défaut de logique à corriger en route. Y toucher fabriquerait un défenseur plus rapide que la source pour masquer un placement absent. Opérations doit retirer la deuxième action de son B, il ne reste que l'axe. Les conditions « si c'est un bug d'une ligne, je passe à B » du Supporter, du CMO, de Vision et de la Direction artistique ne se déclenchent pas.

**2. Point d'arrêt après l'axe.** Désaccord partiel avec l'Avocat, le CMO et Opérations. Un contrôle oui, un portail non. L'objection 3 de l'Avocat tombe sur la vérification, puisque 2.3 se vérifie sur scènes isolées. Le contrôle est déjà dans la règle de A : un principe ajouté qui ne se voit pas à l'écran est un défaut de logique. Si, après l'axe, le match 42 n'a toujours aucun défenseur dans le cône, la tâche n'est pas finie. S'il y en a, on enchaîne quel que soit le nombre de buts.

**3. Fiche 2.2g + 2.2h avant tout nouveau code (Production).** D'accord pour le code, pas pour le reste. La recherche sur l'axe, l'inventaire des principes et la tâche de mesures peuvent partir tout de suite, elles ne touchent pas au moteur. Le risque que Production décrit est réduit, car 2.2g et 2.2h ont chacune leur interrupteur et leur empreinte « avant ». Mais l'axe se règle sur le receveur qui vient au ballon, donc son code attend la fiche.

**4. Qui tranche la frontière.** Désaccord avec Moneymaker (« le CTO seul »). Je viens de classer à tort le 0,6 s : « aucun vrai joueur ne fait ça » est un jugement de football. Raphaël valide la définition une fois. Je classe chaque cas par écrit dans la fiche de tâche, avec l'avis de la Recherche quand le défaut est un comportement et non un plantage. En cas de doute, le cas va en 2.6 (règle d'Opérations, que je reprends).

Autres désaccords :
- **Bon Sens et Recherche** : « un lot de 100 matchs en 8 minutes » est faux aujourd'hui, c'est 1 h 45. Le relevé par principe doit se faire sur le match 42 et 10 à 20 graines tant que la vitesse n'est pas ramenée.
- **Game Director (P2, extraction automatique)** : je n'ai trouvé dans la visionneuse aucun accès direct à un instant donné. Son hypothèse est à vérifier, et le coût est probablement plus haut qu'annoncé.

#### CE QUE JE CONCÈDE

- À la Recherche : le 0,6 s est du réel, et la liste de A est une liste de gestes avec un seul principe de placement. Le code le confirme : le marquage et la couverture sont partiels.
- À l'Avocat : la façon de compter les 3 cycles avec plusieurs principes doit être écrite avant 2.6. Ses objections 1 et 2 tiennent, la 3 tombe.
- À Production : pas de code moteur neuf avant la fiche commune.
- À Opérations et à Vision : l'essentiel de P7 existe, mon chiffrage du tour 1 était trop haut.
- Ma phrase du tour 1 « 2.3 serait invérifiable sans axe » était trop forte : c'est vrai en match complet, faux sur scène.

#### POSITION FINALE

A, maintenue, modifiée sur deux points :
1. Le 0,6 s n'est plus un défaut de logique. Je garde seulement le diagnostic sans code, sous la forme d'une mesure de l'écart marqueur-marqué à la réception. Cause : l'argument de la Recherche, confirmé par la lecture du code.
2. La vérification de 2.3 et 2.4 passe par des scènes isolées en plus du match. Cause : l'outil existe déjà.

#### VOTE

A, sous cette forme :
1. Fiche 2.2g + 2.2h de Raphaël. En parallèle : recherche sur l'axe élargie à l'inventaire des principes de placement, et tâche de mesures.
2. Axe codé en premier. Contrôle de comportement sur le match 42 (des défenseurs dans le cône, oui ou non), sans seuil.
3. 2.0b, puis 2.3a-b, 2.3c, 2.4. Chaque principe est livré avec ses situations isolées et un relevé de signaux, noté et jamais visé.
4. Le 0,6 s n'est pas touché sans source.
5. Lot de référence complet avant 2.6, hors compteur des 3 cycles.

#### PROPOSITIONS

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
