# qualite-verificateur : contrôle de 2.1d (rapport rendu, mot pour mot)

VERDICT : ACCEPTÉ AVEC RÉSERVES (pas de rapport écrit dans qualite/rapports/ : je n'avais pas d'outil d'écriture, ce texte en tient lieu).

Ce que j'ai lancé : le match 42 (2244.d78b.932c, score A 33 – B 32, 148 tirs = 102+45+1, 65 coups d'envoi = 65 buts, « aucun écart »), s14-longue, S28 et s14-courte (empreintes du LISEZMOI retrouvées), et deux mutations sur copie hors dépôt.

1. CourseAuBallon.cs : conforme. Le choix se fait une fois, à 10⁻⁹ près, et l'égalité donne « attend ». Il est refait si la trajectoire ou le nombre de retombées change, et effacé quand R57 n'envoie plus le joueur. Qui court, le point, le moment, le motif et la formule n'ont pas changé. Un joueur encore en réaction ne choisit pas : c'est l'ancien comportement.
2. Conforme au bloc « Une seule fois », cas (a), (b) et (c). L'auteur n'est pas allé au-delà. Le cas (c) passe par l'effacement du choix quand le joueur n'est plus envoyé au ballon.
3. Mutation « toujours attend » : 12 tests échouent, dont R53_Centre, R57_CeQueCouteLeFreinage et R57_ALEgaliteIlAttend. Mutation « jamais refait au rebond » : le test du rebond échoue. Les tests protègent la variante.
4. Score 33-32 : cohérent avec le LISEZMOI. Il ne contient rien d'anormal à signaler hors défense. Réserve 1 : les buts passent de 42 à 65 depuis 2.1c. Le LISEZMOI ne l'explique pas, mais le doc de conception ne contient aucun seuil de buts attendu.
5. LISEZMOI : constats justes. s14-longue contrôle au pas 231, S28 au pas 69, mi-temps au pas 24861 (fin de période 1 au pas 24860, 41 min 26 s), empreintes et tableau chute_lobee confirmés.
Réserve 2 : « personne ne l'aurait eu » à 7 m est vrai pour la variante, mais l'ancienne règle manquait aussi 3 m. Le point est mineur.

Fin : git status vide, ./simu nettoyer fait.
