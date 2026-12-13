# chef-moneymaker, board du 2026-12-13 : méthode de l'étape 2

Réponses rendues par l'agent, recopiées par le CEO depuis tour-1-reponses.md et tour-2-reponses.md.

## Tour 1 : position, sans voir les autres

POSITION : A, avec une précision. Le premier principe de la liste, « protéger l'axe devant le but », passe en tête. Le retard de 0,6 s du marqueur est traité comme un défaut de logique à corriger en route, pas comme un réglage chiffré. Dans les faits, A règle la cause des 54 buts sans en faire une cible chiffrée, donc B devient inutile.

POURQUOI :
1. La méthode C coûte cher et ne produit rien qu'on puisse vendre. Huit sous-tâches en trois jours, à 130 000 à 330 000 tokens chacune, font environ 1 à 2,5 millions de tokens. Un lot de 1 300 matchs prend 1 h 45. Une partie de ce travail corrige des effets de bord de corrections précédentes (la passe de 1:27 vient de 2.2e). Tant qu'il manque des principes, tout réglage chiffré est provisoire, donc payé deux fois. Le forfait Claude est notre vraie ressource rare : chaque token brûlé à régler un moteur incomplet n'avance pas le produit.
2. Le moteur est le produit, et ce qui vend, c'est un match qu'on peut montrer. Un client passionné de tactique achète, ou met en liste de souhaits, sur une capture ou un clip de 30 secondes où la défense a l'air d'une vraie défense. Aujourd'hui, aucun des 155 tirs n'a de défenseur entre le tireur et le but : c'est immontrable. Le chemin le plus court vers un match montrable, c'est de poser tous les comportements défensifs (axe, duel, faute, tacle, tête), puis de régler une seule fois en 2.6.
3. A garde le compteur des 3 cycles honnête. Si on règle les chiffres maintenant, on brûle l'équivalent de cycles de correction avant 2.6, sans qu'ils comptent, et on retarde le verdict de fin de prototype. Ce verdict décide de tout : 22 agents ou repli par zones, donc ce qu'on pourra vendre.

RISQUE PRINCIPAL : arriver en 2.6 avec quatre principes ajoutés d'un coup sur une base déséquilibrée. On ne saurait plus lequel cause quoi, et les 3 cycles partiraient en diagnostic au lieu de correction. Si ça arrive, on bascule sur le repli par zones plus tôt que nécessaire, et c'est le pilier vendeur qui saute.

CONDITIONS :
- Après chaque principe ajouté, on garde la mesure du lot comme signal, sans la régler : on note l'écart et on avance. Chaque passage en 2.6 doit pouvoir être rattaché à un principe précis.
- Un défaut de logique (comportement absurde, retard du marqueur, bug) se corrige immédiatement. La frontière entre défaut de logique et réglage chiffré est tranchée par le CTO, pas au cas par cas en séance.
- Pas de nouveau board complet (environ 1 million de tokens) pour une question de méthode. Celui-ci doit suffire jusqu'au verdict de fin de prototype.

CE QUI ME FERAIT CHANGER D'AVIS : que le CTO montre que, sans régler d'abord le score (54 buts), on ne peut pas juger à l'œil ni mesurer si les principes suivants (duel, tacle) se comportent bien. Par exemple, si les attaques n'arrivent presque jamais au duel parce que tout finit en tir à 13,8 m. Dans ce cas, je passe à B.

CONFIANCE : moyenne. Je ne connais pas la consommation réelle de tokens restante sur le forfait du mois. Je pars de l'hypothèse que c'est elle, et non les 200 à 300 €, qui limite la cadence.

PROPOSITIONS LIBRES :

1. Ajouter « le match est-il montrable ? » comme critère du verdict de fin de prototype.
   - Intérêt réel : c'est le premier actif marketing. Un clip de 30 secondes de la visionneuse 2D, avec une défense crédible, sert à la future page boutique, au devlog et à la première vague de listes de souhaits. Sur un jeu payant de niche, les ventes de la première semaine dépendent directement du nombre de listes de souhaits accumulées avant. Ma règle de pouce : une liste de souhaits rapporte en gros 0,1 à 0,2 vente au lancement. Ça fait des mois de travail de visibilité, il faut un support visuel tôt.
   - Coût : quasi nul. Une question de plus dans la fiche de test de Raphaël (« regarderais-tu ce match 30 secondes ? »), plus une capture exportée de la visionneuse si l'outil le permet déjà. Je ne l'ai pas vérifié.

2. Suivre les tokens par tâche dans le suivi des étapes.
   - Intérêt réel : le coût réel du projet, c'est le forfait Claude (passage à Ultra le 22 décembre), pas le code. Sans ce chiffre par tâche, on ne peut ni comparer A et C après coup, ni prévoir combien de tâches tient un mois. Ça sert aussi au verdict de fin de prototype : 22 agents ou repli par zones se juge aussi sur le coût de mise au point.
   - Coût : une colonne de plus dans memoire/suivi-des-etapes.md, remplie par le CEO à partir des chiffres qu'il relève déjà (130 000 à 330 000 par tâche). Zéro euro.

3. Préparer, sans rien dépenser, le dossier de la page boutique, à lancer seulement après le verdict de fin de prototype s'il conclut à 22 agents.
   - Intérêt réel : une page « bientôt disponible » commence à collecter des listes de souhaits dès sa mise en ligne. Chaque mois d'avance, ce sont des listes de souhaits en plus au lancement de l'accès anticipé. Pour une niche tactique, mon hypothèse grossière est de 200 à 500 par mois sans budget publicitaire, avec un devlog régulier.
   - Coût : environ 100 dollars de frais d'inscription Steam, une seule fois, à engager le moment venu, uniquement par Raphaël. Aujourd'hui, seulement une mission légère à business-plateformes plus tard (pas maintenant), et une vérification par business-droits (monde fictif, aucun vrai nom). Rien n'est engagé avant le verdict : si on replie par zones, le visuel et l'argumentaire changent.

## Tour 2 : débat et étude des propositions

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
