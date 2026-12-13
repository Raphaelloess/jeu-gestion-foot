# chef-bon-sens, board du 2026-12-13 : méthode de l'étape 2

Réponses rendues par l'agent, recopiées par le CEO depuis tour-1-reponses.md et tour-2-reponses.md.

## Tour 1 : position, sans voir les autres

POSITION : A, avec une précision : « protéger l'axe devant le but » passe en premier, et c'est un principe manquant, pas un réglage. Dit comme ça, A et B sont presque la même chose.

Base de ma réponse : la fiche seule. Je n'ai ouvert ni le suivi des étapes ni les décisions citées.

POURQUOI :
1. Les 54 buts ne sont pas un chiffre à ajuster. Sur 155 tirs, aucun n'a de défenseur entre le tireur et le but. Il manque une règle, et elle est déjà en tête de la liste de A. B la formule comme « régler la cause des 54 buts », ce qui revient à viser un chiffre et contredit le principe du 12 décembre.
2. La méthode C corrige des symptômes d'un système incomplet. La passe de 1:27 vient d'une correction précédente (2.2e). Ajuster une défense qui n'a ni duel, ni faute, ni tacle, ni jeu de tête, c'est régler des valeurs qui bougeront à chaque ajout. Les huit sous-tâches en trois jours en sont le résultat.
3. La décision est réversible. Si A se passe mal, on revient à C à la tâche suivante sans rien perdre.

RISQUE PRINCIPAL : arriver en 2.6 avec cinq principes empilés et un match encore absurde, sans savoir lequel est en cause. Les 3 cycles seraient alors brûlés à chercher, pas à corriger. Second risque : Raphaël ne peut pas vérifier le duel au sol sur un match à 54 buts, sa fiche de test devient illisible.

CONDITIONS :
- Écrire en une phrase la frontière entre « défaut de logique » (corrigé tout de suite) et « ajustement chiffré » (gardé pour 2.6). Ma proposition : un défaut de logique se décrit sans chiffre de match (« personne ne se place entre le ballon et le but », « le marqueur part 0,6 s après »). Si on a besoin de « trop de buts » pour le décrire, ça attend 2.6. Sans cette phrase, C revient par la porte de derrière.
- Fermer la liste des principes maintenant : axe, duel au sol et faute, tacle et dribble, jeu de tête, mesures. Tout ajout passe par Raphaël. « Tous les grands principes » sans liste n'a pas de fin.
- Le retard de 0,6 s du marqueur est à traiter comme un défaut de logique probable de 2.2h, donc vérifié tout de suite, séparément de l'axe.
- 2.0b (seuils réels fautes, duels aériens, tacles) fini avant 2.3, sinon on code sans source.

CE QUI ME FERAIT CHANGER D'AVIS :
- Vers B : si, une fois l'axe protégé et le marqueur vérifié, le match reste impossible à regarder pour tester la suite. Alors on s'arrête jusqu'à ce que la cause soit trouvée.
- Vers C : si le CTO montre que les principes restants sont indépendants entre eux. J'en doute pour une défense.

CONFIANCE : moyenne. Forte sur le rejet de C. Moyenne sur le reste, parce que l'attribution du saut à 2.2h est une opinion du CTO (« pense que »), pas une mesure.

PROPOSITIONS LIBRES :

1. Relevé de signaux à graines fixes après chaque tâche.
   - Quoi : après chaque principe ajouté, le match 42 et un petit lot de 100 matchs sur les mêmes graines, cinq ou six chiffres notés dans un tableau (buts, tirs, distance médiane, tirs sans défenseur devant, fautes, duels). On note, on ne corrige pas.
   - Intérêt réel : en 2.6, on sait quelle tâche a fait bouger quoi. C'est ce qui rend A sûr.
   - Coût : environ 8 minutes de machine par relevé (au prorata de 1 300 matchs en 1 h 45), presque aucun token.

2. Un test automatique pour chaque défaut de logique corrigé.
   - Quoi : la passe de 1:27 et « le receveur visé n'attend pas » deviennent des tests permanents.
   - Intérêt réel : 2.2e a montré qu'une correction en casse une autre, et c'est Raphaël qui l'a vu à l'œil. Ça ne tiendra pas avec cinq principes de plus.
   - Coût : une tâche de code pour la mise en place (130 000 à 330 000 tokens), puis un petit supplément par correction.

3. Écrire les critères du verdict de fin de prototype avant de lancer 2.6.
   - Quoi : ce qu'on doit observer pour continuer à 22 agents, et ce qui déclenche le repli par zones, fixé par écrit avant de voir les chiffres.
   - Intérêt réel : c'est la seule décision lourde et peu réversible de l'étape. Si on l'écrit après, on la justifiera avec ce qu'on a obtenu.
   - Coût : un comité restreint (CTO, Recherche football, Qualité), pas un board complet.

Remarque de coût, hors propositions : cette question de méthode est réversible et coûte environ 1 million de tokens en board complet, soit 3 à 7 tâches de code. Un comité de trois ou quatre chefs aurait suffi.

## Tour 2 : débat et étude des propositions

CHEF BON SENS, board du 2026-12-13, tour 2

Sources lues : la fiche et le document du tour 1 en entier. Rien d'autre ouvert (ni suivi des étapes, ni code, ni mémoire). Tout ce qui suit repose sur ces deux fichiers.

#### DÉSACCORDS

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

#### CE QUE JE CONCÈDE

- À Recherche : le 0,6 s (voir désaccord 1). J'avais écrit « défaut de logique probable » sans source.
- Au CTO : ma proposition de relevé sur 100 matchs était mal chiffrée. À 1 h 45 les 100 matchs, ce n'est pas tenable à chaque tâche.
- À l'Avocat : A tel que je l'ai voté ne disait rien du point d'arrêt ni du comptage des cycles. Ce sont de vraies lacunes.
- À Recherche et Production : ma liste « fermée » du tour 1 (axe, duel, tacle, tête, mesures) était une liste de gestes. Je ne peux pas dire qu'elle est complète sans inventaire.
- À Production : la fiche 2.2g + 2.2h d'abord.

#### POSITION FINALE

A maintenue, modifiée sur trois points :
1. Le 0,6 s sort de la liste des défauts à corriger en route (argument de Recherche : cohérent avec la réaction de 0,7 s retenue).
2. Un point d'arrêt visuel après l'axe (argument de l'Avocat, renforcé par l'argument 3 du CTO).
3. Le relevé de signaux passe à un format petit tant que le lot n'est pas réparé (correction de fait du CTO).

L'écart restant entre A et B est nul en pratique : même première tâche, même point d'arrêt. Je garde l'étiquette A parce que B formule la tâche comme « régler les 54 buts », ce qui vise un chiffre.

#### VOTE

**A**, sous cette forme précise, dans l'ordre :
1. Fiche commune 2.2g + 2.2h passée par Raphaël. En parallèle, sans code moteur : recherche sur l'axe avec inventaire des principes, diagnostic sans code du match 42, vérification du chiffre du lot (100 ou 1 300 matchs).
2. Phrase de frontière validée une fois par Raphaël ; liste des principes de l'étape 2 fermée et validée par lui.
3. Tâche « protéger l'axe et le but », avec sa source. Critère « terminé » : des défenseurs visibles dans le cône sur le match 42. Une reprise au plus.
4. Le 0,6 s : non touché, sauf bug démontré par le diagnostic ou source contraire.
5. 2.0b avant 2.3, puis 2.3a-b, 2.3c, 2.4, 2.5. Un relevé de signaux après chaque principe, noté, jamais visé.
6. Avant 2.6 : critères du verdict et comptage des 3 cycles écrits ; un lot de référence qui ne compte pas dans les cycles.

Ce qui me ferait passer à B : après l'axe et une reprise, toujours pas de défenseur dans le cône.

Mise en garde de budget : sept propositions sont des outils (P2, P7, P9, P11, P12, P13, P14). À 130 000 à 330 000 tokens la tâche, tout prendre coûte 1 à 2 millions de tokens avant d'avoir codé un seul principe. Je recommande trois tâches d'outil, pas sept : P14, puis une tâche commune P12 + P2 + cône de P11 (même calcul : qui est dans le cône au moment du tir), puis P7.

#### PROPOSITIONS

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
