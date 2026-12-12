# design-tactique : relecture de 2.1e et couverture (2026-12-12, lancé sur Opus)

AVIS 2.1e : crédible. Au football, on apprend au receveur à « venir au ballon » : il va au-devant de la passe pour raccourcir son trajet et passer devant le défenseur qui veut la couper. Le receveur qui reste planté au point visé, c'est le défaut qu'on corrige chez les débutants. Prendre le premier point où il arrive à temps, c'est exactement « aller au-devant ». Attendre seulement quand il a de l'avance (ballon lent, ballon arrêté, joueur déjà près de la trajectoire) est juste aussi. Une réserve, sans urgence : un vrai receveur ajuste ses derniers appuis, il ne traverse pas le ballon à pleine vitesse. Ici, c'est le contact à `controle.rayon` qui stoppe la course. À regarder sur la trame de la minute 0:12 du match 42 : il ne doit pas ressortir lancé loin derrière le point.

AUTRE OPTION À POSER OU NON : non, pas maintenant. Comme règle par défaut, elle est moins crédible et offrirait trop d'interceptions à l'adversaire. En revanche, « venir au ballon » contre « attendre la passe » ferait une bonne consigne individuelle ou d'équipe à l'étape 4. Elle aurait un vrai mécanisme derrière : le choix entre le premier point d'accès et le point visé. Elle reviendra avec l'éditeur tactique. Je n'ai pas touché au point 40.

COUVERTURE : écrit, je suis d'accord avec le CTO. La phrase est sous R79, dans `specs/moteur-de-match/01-etapes-1-2.md`, juste avant le bloc « Précisions du 2026-12-11 pour R77, R78 et R79 », marquée « (design-tactique, 2026-12-12, à coder dans une petite tâche avant 2.3a) ». Elle dit que le joueur que R57 envoie au ballon est exclu, en lisant son motif dans l'état du pas comme pour la désignation de R75. On prend le plus proche de T0 parmi les autres joueurs. Sans cela, la Physique remplace la cible de ce joueur, et personne ne couvre.

FAIT : avis donné sur 2.1e et le point 40 ; précision de couverture écrite sous R79.
FICHIERS : /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (une précision ajoutée sous R79)
COMMENT VÉRIFIER : chercher « design-tactique, 2026-12-12 » dans ce fichier : la phrase doit apparaître juste sous R79. Une fois codé, dans S38, un joueur parti vers le ballon ne doit jamais porter le motif `couverture`.
À VALIDER PAR RAPHAËL : rien de nouveau. « Venir au ballon » contre « attendre » pourra devenir une consigne à l'étape 4.
CE QUI RESTE : rien dans le périmètre demandé.
