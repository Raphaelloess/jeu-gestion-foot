# Board complet du 2026-12-13 : méthode de l'étape 2, et propositions libres des chefs

**Demandé par Raphaël** : « je veux que le board tranche cette décision, mais aussi, que chaque chef, si il y voit un réel intérêt, propose des choses supplémentaires […] chaque proposition devra être étudiée pendant le board ».

**Formation** : board complet, les douze chefs, deux tours (pas de tour 3 : vote unanime au tour 2).
**Fiche** : `memoire/seances/2026-12-13-board-methode-etape-2/fiche.md`.
**Positions du tour 1 et débat du tour 2, mot pour mot** : `memoire/seances/2026-12-13-board-methode-etape-2/tour-1-reponses.md` et `tour-2-reponses.md` (et un fichier par chef dans le même dossier).

**Erreur de la fiche, relevée par le CTO** : la fiche disait « un lot de 1 300 matchs prend 1 h 45 ». Le suivi des étapes dit **100 matchs en 1 h 45** (10 minutes avant l'étape 2). Plusieurs chefs ont chiffré leurs relevés sur le faux chiffre au tour 1 et se sont corrigés au tour 2. La faute vient de la fiche, pas d'eux : pas de leçon à leur fiche.

## 1. Décision recommandée

**Option A : ajouter d'abord tous les grands principes de la défense, et ne régler les chiffres qu'en 2.6, avec trois garde-fous : « protéger l'axe et le but » en premier, un point d'arrêt à l'œil après l'axe, et une mesure notée (jamais visée) après chaque principe.**

Pourquoi, en trois lignes :
- Corriger au fil de l'eau (C) produit ses propres sous-tâches : 2.2e a créé la passe de 1:27, 2.2h a fait monter les buts du match 42 (23, 15, 40, 29, puis 54).
- « Aucun des 155 tirs n'a de défenseur entre le tireur et le but » n'est pas un chiffre à régler, c'est un principe qui manque. B (« régler la cause des 54 buts ») fait du chiffre la condition pour avancer, ce que ton principe du 12 interdit.
- Le seul vrai apport de B, vérifier que l'axe marche avant d'empiler 2.3, est gardé sous forme de point d'arrêt de comportement, sans seuil de buts.

## 2. Le vote

| Membre | Tour 1 | Tour 2 | Argument clé | Confiance |
|---|---|---|---|---|
| Game Director | A | **A** + point d'arrêt | Régler une défense incomplète, c'est régler ce qui sera défait | moyenne |
| CTO | A | **A** | Le 0,6 s n'est pas un bug (lu dans le code) ; 2.3 se vérifie sur scènes isolées | moyenne |
| Bon Sens | A | **A** + point d'arrêt, une reprise au plus | Le 0,6 s est dans la règle posée le 13 ; trois tâches d'outil, pas sept | moyenne |
| Production | A | **A** + point d'arrêt | Un jalon est atteint quand Raphaël constate le résultat | forte sur le rejet de C |
| Recherche | A | **A** + point d'arrêt | Se placer côté but est le premier principe défensif enseigné ; ne pas toucher la durée de réaction sans source | forte sur le rejet de C |
| Direction artistique | A | **A** + point d'arrêt visuel | Les 155 tirs seuls sont une image absurde, donc un défaut de logique | moyenne |
| CMO | B | **A** + point d'arrêt | B transforme un principe manquant en cible chiffrée | moyenne |
| Moneymaker | A | **A** + point d'arrêt | Tout réglage sur un moteur incomplet est payé deux fois | moyenne |
| Supporter | A | **A** + coup d'œil après l'axe | Un défenseur télépathe est aussi faux qu'un défenseur endormi | moyenne |
| Opérations | B | **A** + point d'arrêt | La lenteur ressentie vient du rythme des fiches et des tokens, pas de la méthode | forte sur le rejet de C |
| Vision long terme | A | **A** + point d'arrêt | Le verdict 22 agents ou zones doit se juger sur un moteur complet | forte |
| Avocat du diable | attaque A | ne vote pas | Voir section 5 | moyenne |

**11 voix sur 11 pour A.** Le CMO et les Opérations sont passés de B à A au tour 2 ; huit membres ont ajouté le point d'arrêt après l'axe au tour 2.

## 3. Ce sur quoi tout le monde s'accorde

- C est écarté.
- « Protéger l'axe et le but » est le premier principe ajouté, avec sa source (la recherche est prête à partir).
- **Le retard de 0,6 s du marqueur n'est pas un défaut à corriger.** Le CTO l'a lu dans le code : c'est l'écart entre deux règles voulues (tout joueur attend 0,7 s avant de partir vers le ballon, 2.2e ; le receveur visé part tout de suite, 2.2h). La cible de marquage, elle, suit le marqué à chaque instant. Le vrai manque est le placement face au porteur et la fermeture de l'angle de tir. Raccourcir le délai rendrait le défenseur surhumain pour masquer un placement absent (le mécanisme de la passe de 1:27).
- **Pas de nouveau code moteur avant ta fiche 2.2g + 2.2h.** La recherche, l'inventaire et le diagnostic sans code peuvent partir tout de suite.
- **La frontière entre « défaut de logique » et « ajustement chiffré » s'écrit en une phrase que tu valides une fois.** Le CTO classe ensuite chaque cas par écrit, la Recherche dit si le comportement existe dans le réel.
- Le relevé de signaux après chaque principe se fait sur le match 42 et 10 à 20 graines tant que le lot reste à 1 h 45 les 100 matchs.

## 4. Les désaccords qui restent

- **Où va un cas douteux** : en 2.6 (Opérations, Bon Sens, CTO, Production, Vision, CMO, Moneymaker) ou dans ta fiche suivante (Game Director, Direction artistique, Avocat). Le Supporter propose la synthèse que je retiens : ce qui se voit à l'écran va dans ta fiche suivante, ce qui ne se voit que dans un lot va en 2.6.
- **Outillage avant l'axe** : la Production place trois tâches d'outil (vitesse du lot, mesures, calque du cône) avant le code de l'axe ; Bon Sens et le Moneymaker veulent limiter l'outillage pour ne pas recréer une série de sous-tâches. La Production pose elle-même la parade : chaque outil a un seul critère, et s'il n'est pas atteint après une reprise, l'axe démarre quand même.
- **Interrupteurs par règle (P13)** : utiles pour la Vision, le CTO, le CMO, la DA ; inutiles pour Bon Sens et le Moneymaker (comparer avant et après chaque fusion donne la même chose) ; l'Avocat ne les accepte que pour l'axe.
- **Le calque du cône (P11) maintenant** : oui pour 10 membres ; le Moneymaker le veut seulement si, après l'axe, le cône reste vide.

## 5. Objections de l'avocat du diable encore debout

1. **[Peut tuer la décision] La concentration des causes en 2.6.** Les déséquilibres de plusieurs principes arrivent ensemble là où la règle des 3 cycles compte, et le repli par zones pourrait se déclencher pour une raison de méthode. *Test qui la fait tomber* : la règle de comptage des 3 cycles écrite et validée par toi, et un premier relevé de référence enregistré dans le suivi avant 2.3a.
2. **[Peut tuer la décision] « L'axe est la cause des 54 buts » n'est pas démontré.** 54 buts sur 155 tirs, c'est 35 % de conversion ; l'absence de défenseur explique le nombre de tirs, pas forcément qu'ils rentrent (gardien, précision, ballon). *Test* : un diagnostic sans code du match 42 qui sépare tirs sans défenseur dans le cône, retard du marqueur, taux de conversion comparé au repère réel.
3. **[Fragilise] La frontière n'a pas de définition commune** (quatre formulations au tour 1). *Test* : une phrase unique, validée par toi, appliquée aux trois cas connus (1:27, 155 tirs seuls, 0,6 s) sans ambiguïté.
4. **[Fragilise] L'asymétrie receveur / marqueur.** Depuis 2.2h, le receveur visé part tout de suite et le marqueur après 0,7 s : le moteur donne à l'attaquant une anticipation qu'il refuse au défenseur, et la fiche de recherche 03 dit que cette anticipation est « sans source, à valider ». La Recherche le relève aussi. *Test* : la Recherche source l'anticipation du receveur et celle du marqueur qui lit le passeur.

L'objection 4 du tour 1 (« construire 2.3 sur une défense qui ne défend pas ») est tombée : le CTO a montré que 2.3 se vérifie sur les 70 situations isolées qui existent déjà (`./simu situation <nom>`), et le point d'arrêt après l'axe couvre le reste.

## 6. Garde-fous

- Un défaut de logique se corrige en route ; tout ajustement chiffré attend 2.6. Phrase proposée (fusion de l'Avocat et de Bon Sens) : **« Défaut de logique : un comportement qu'aucun vrai joueur n'aurait, visible en regardant un seul match (graine et minute), sans chiffre de lot. Ajustement chiffré : une valeur ou une fréquence qu'on ne voit qu'en comptant un lot. »**
- Point d'arrêt après l'axe : sur le match 42, des défenseurs se placent-ils dans le cône entre le tireur et les poteaux ? Oui ou non, aucun seuil de buts. Une reprise au plus ; sinon arrêt pour diagnostic et décision par toi.
- On ne touche pas à la durée de réaction (0,7 s) sans source.
- Chaque principe arrive avec sa source, ses scènes isolées, un relevé noté et jamais visé, et une fiche Mac par principe.
- Critères du verdict et comptage des 3 cycles écrits et validés par toi avant 2.6 ; un lot de référence avant 2.6, hors compteur.

## 7. Les 19 propositions libres, étudiées

| | Proposition | Avis du board | Recommandation |
|---|---|---|---|
| P1 | Liste des « absurdités » à regarder à chaque fiche (Supporter + DA) | oui partout, fusionnée en une page courte (8 lignes au plus) ; la Recherche : chaque ligne dit aussi ce que fait le vrai joueur | **Adopter** |
| P2 | Match témoin rejoué après chaque principe | oui partout pour le match témoin (le 42 existe déjà) ; extraction automatique des instants plus tard (la visionneuse ne sait pas encore aller à un instant) | **Adopter** le match témoin |
| P3 | Carnet de moments pour le futur journal de développement | oui partout, une ligne dans la fiche de test, écrite par le CEO, avec l'empreinte | **Adopter** |
| P4 | Pas d'équipe Marketing avant le verdict de fin de prototype | oui partout | **Adopter** |
| P5 | « Comprend-on pourquoi le but est arrivé ? » au verdict | oui, mais l'Avocat et Bon Sens : question notée, jamais critère qui déclenche seul le repli | **Adopter** comme question notée |
| P6 | Une fiche Mac par principe, pas par sous-tâche | oui si P7 tourne à chaque fusion | **Adopter** avec P7 |
| P7 | Chaque défaut vu par toi devient une scène rejouée à chaque fusion | oui partout ; le CTO : l'outil existe (70 situations, empreintes), il manque la règle | **Adopter**, en priorité |
| P8 | Comité restreint, pas board complet, pour une question de méthode | oui partout ; tu gardes le droit de demander le board complet | **Adopter** |
| P9 | Registre des principes (principe, source, règle, tâche, scène) | oui, mais dans le même fichier que P16 | **Adopter**, fusionné dans P16 |
| P10 | Test à l'aveugle : deux consignes tactiques opposées | oui, à la première étape où le moteur lit vraiment les consignes ; l'Avocat : plusieurs paires, pas une | **Noter** pour plus tard |
| P11 | Calque de diagnostic dans la visionneuse (cône du tir, fil marqueur-marqué) | 10 oui, 1 non maintenant (Moneymaker) ; d'abord le cône seul ; outil de développement, jamais dans le jeu vendu | **Adopter**, limité au cône d'abord |
| P12 | Relevé de signaux après chaque principe | oui partout, sur le match 42 et 10 à 20 graines ; mesures à ajouter : défenseurs dans le cône, tirs contrés, écart marqueur-marqué | **Adopter** |
| P13 | Un interrupteur par règle | partagé ; oui si limité aux quatre existants plus un par nouveau principe, retirés après 2.6 | **Adopter** dans sa forme limitée |
| P14 | Ramener la vitesse du lot maintenant | oui partout, en priorité : régression d'un facteur 10 ; critère : empreinte identique | **Adopter**, en premier |
| P15 | Critères du verdict et comptage des 3 cycles écrits avant 2.6 | oui partout ; c'est la parade à l'objection qui peut tuer la décision | **Adopter** |
| P16 | Liste fermée des principes de l'étape 2, avec couverture, cadrage vers l'extérieur, tenue de la ligne, compenser l'absent | oui partout ; validée par toi, tout ajout par une ligne explicite | **Adopter** |
| P17 | Recherche : défenseurs dans le cône et tirs contrés dans le réel | oui, greffée sur la recherche de l'axe, non bloquante | **Adopter** |
| P18 | Colonne « tokens par tâche » dans le suivi | oui si le chiffre est mesuré, pas estimé | **Adopter** avec le chiffre mesuré |
| P19 | Page boutique préparée après le verdict seulement | rien avant le verdict ; chiffres de listes de souhaits non sourcés | **Rien maintenant** |

## 8. Prochaines actions

1. **Cette semaine, en parallèle de ta fiche 2.2g + 2.2h** (qui reste à passer, et bloque le nouveau code) : la mission de recherche « protéger l'axe », élargie à l'inventaire des principes (P16, avec les colonnes de P9), aux repères réels du cône et des tirs contrés (P17) et à l'anticipation du receveur et du marqueur (objection 4) ; le diagnostic sans code du match 42 (objection 2).
2. **Ensuite, outillage court** : la vitesse du lot (P14), puis une tâche de mesures avec le cône dans la visionneuse (P12 et P11). P7 et P13 sont des règles à écrire, pas des tâches.
3. **Puis l'axe**, son point d'arrêt à l'œil, et 2.0b, 2.3, 2.4 un principe à la fois.

## 9. Ce qui nous ferait revenir sur cette décision

- Après l'axe et une reprise, toujours aucun défenseur dans le cône (la cause est ailleurs : passer à un diagnostic, forme de B).
- Le diagnostic du match 42 montre que les buts viennent surtout du tir, du gardien ou du ballon, pas de l'axe.
- La Recherche trouve qu'un marqueur réel réagit nettement plus vite qu'en 0,7 s quand il voit la passe se préparer.

## Décision de Raphaël

**Validée le 2026-12-13 à 13 h 29 (Paris)** : « Oui, tout comme recommandé » (A avec point d'arrêt, la phrase de frontière, les 16 propositions retenues, l'ordre de la section 8).
