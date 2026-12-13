# chef-vision-long-terme, board du 2026-12-13 : méthode de l'étape 2

Réponses rendues par l'agent, recopiées par le CEO depuis tour-1-reponses.md et tour-2-reponses.md.

## Tour 1 : position, sans voir les autres

POSITION : A, en traitant « protéger l'axe et le but » en tout premier. Ce principe est déjà en tête de la liste A, et il règle probablement la cause des 54 buts sans passer par B.

POURQUOI :
1. **La destination, c'est un moteur qui se cumule.** Dans trois à dix ans, ce qui rendra le jeu difficile à copier, ce n'est pas un chiffre de buts juste en décembre 2026. C'est un moteur à 22 agents dont chaque comportement correspond à un vrai principe de football, avec sa source. La méthode C empile des corrections locales. Chacune peut en défaire une autre : la passe de 1:27 vient de 2.2e, et le saut à 54 buts semble venir de 2.2h. À un an, ces rustines deviennent une dette que plus personne ne sait démêler. A construit une architecture complète avant de la régler, et c'est l'ordre normal pour un système qui fera la moitié du développement.
2. **Le verdict 22 agents ou repli par zones est la porte la plus lourde du projet. Il doit être jugé sur un moteur complet.** Si on règle les chiffres avant d'avoir le duel, la faute, le tacle et le jeu de tête, on calibre un moteur qui va changer de nature, et les cycles de 2.6 compteraient sur une base instable. Avec A, la règle des 3 cycles mesure le vrai potentiel des 22 agents. Sans ça, on risque de fermer à tort la voie la plus ambitieuse, ou de la garder à tort.
3. **A est la traduction directe du principe de Raphaël** : reproduire le vrai football avec une source, jamais viser un chiffre. « 0 tir sur 155 avec un défenseur entre le tireur et le but » n'appelle pas un réglage. C'est le signal qu'un principe manque. B dit vrai sur l'urgence, mais la réponse de A est la bonne : ajouter le principe manquant, pas toucher aux chiffres.

RISQUE PRINCIPAL : un moteur où tout s'ajoute sans contrôle intermédiaire. À la fin de 2.4, quatre principes nouveaux interagiraient, et on ne saurait plus lequel casse quoi. Les cycles de 2.6 deviendraient alors une enquête, pas un réglage, et la règle des 3 cycles pourrait déclencher le repli pour une mauvaise raison.

CONDITIONS :
- À chaque principe ajouté, un contrôle de logique sur un match vu par Raphaël, comme il le fait déjà : comportements absurdes, bugs. Aucun chiffre ne sert de cible.
- Les chiffres de chaque lot sont notés (buts, tirs, distance de tir, défenseur dans l'axe). Ils servent seulement de trace, pour savoir quel principe a fait bouger quoi quand on arrivera à 2.6.
- Une exception écrite : si un principe ajouté rend le match illisible pour juger les suivants (par exemple plus de 80 buts, ou des tirs sans aucune opposition), on règle la logique tout de suite. On corrige sa cause, jamais le chiffre.

CE QUI ME FERAIT CHANGER D'AVIS : si le CTO montre que le saut à 54 buts vient surtout du marqueur qui part 0,6 s trop tard (un défaut de logique de 2.2h) et pas du principe d'axe absent. Dans ce cas, c'est un bug, qu'on corrige tout de suite dans le cadre de A, ce qui revient à B. Autre cas : si on montre que les principes restants (tacle, jeu de tête) dépendent d'un calibrage préalable de la défense de placement. Je n'en vois pas d'indice.

CONFIANCE : forte

PROPOSITIONS LIBRES :

1. **Créer une banque de scènes de référence**, des situations de football scriptées et rejouables avec une graine fixe. Exemples : centre au second poteau, attaquant seul face à deux défenseurs dans l'axe, contre-attaque à 3 contre 2. Chaque scène porte le comportement attendu et sa source.
   - Intérêt réel : c'est l'actif qui prend de la valeur chaque année. Il protège contre les régressions du type 1:27 à chaque futur principe, à chaque patch après la sortie et au passage éventuel à Godot. Raphaël peut le vérifier à l'œil, scène par scène, sans coder. Et il garde son intérêt même en cas de repli par zones, puisque les scènes décrivent du football, pas du code.
   - Coût : une tâche de code pour l'outil de scène, environ 200 000 à 300 000 tokens. Ensuite une scène par principe ajouté, à peu de frais. Hypothèse : je ne sais pas si un mécanisme de graine fixe existe déjà, à vérifier par le CTO.

2. **Tenir un « registre des principes de jeu »**, un fichier unique : principe de football, source, règle du moteur qui le traduit, tâche qui l'a introduit, scène qui le vérifie.
   - Intérêt réel : à trois ans, c'est la colonne vertébrale du moteur et de ses suites (nouvelles versions, nouvelles tactiques). Il dit tout de suite ce qui manque, comme aujourd'hui l'absence de « protéger l'axe ». C'est aussi la matière d'une future documentation, voire d'un outil de modding de comportements si la communauté devient un levier.
   - Coût : faible. Le CEO ou la Recherche le tient à jour à chaque tâche, quelques milliers de tokens par tâche. Le reconstituer pour 2.0 à 2.2 coûte une mission légère.

3. **Inscrire dans le plan d'après le verdict une mesure de « respect de la tactique »** : un même effectif avec deux consignes opposées (bloc bas contre pressing haut) doit produire des matchs mesurablement différents.
   - Intérêt réel : c'est le deuxième pilier du jeu, et c'est ce qui le distinguera dans sa niche. Le prévoir maintenant évite de construire un moteur juste en moyenne mais sourd aux consignes, défaut fréquent chez les concurrents.
   - Coût : aucun aujourd'hui. Une ligne dans la section 5 du suivi des étapes, puis une tâche de mesure plus tard.

## Tour 2 : débat et étude des propositions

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
