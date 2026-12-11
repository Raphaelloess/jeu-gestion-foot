# tech-affichage-match : tâche 1.4c2, la Visionneuse (2026-12-11)

FAIT : dans `visionneuse.js` seulement, le calque « Valeur du terrain » suit le sens de chaque `debut_de_periode` (redessiné au changement, légende à jour : « à droite » puis « à gauche » à 21 541). La liste dit « (du 8 vers le 9) » d'après `vise`.

TESTS : 805 sur 805, aucune empreinte touchée.

PAGE D'UN MATCH (graine 42, 9,6 Mo, Chromium Playwright) : ouverte et liste remplie en 0,54 s, aucune erreur. Page de S41 : sans erreur, 4 événements, « du 7 vers le 10 ».

MI-TEMPS : la page d'un match n'offre pas le calque (l'en-tête n'a pas de `carte_de_valeur`). Essayé sur une copie jetable avec carte ajoutée : droite au pas 100, gauche à 30 000, droite à 21 540, gauche à 21 541.

CAPTURES : `/mnt/project-files/captures/match-42-seconde-periode.png`, `s41-passe.png`.

PAS ESSAYÉ : Mac, Safari, autres graines, lecture animée longue. Aucun test automatique ne couvre `visionneuse.js` (essais Playwright jetables).

---

## Rapport rendu au CEO (recopié mot pour mot par le CEO, le fichier ci-dessus n'étant pas identique)

FAIT : seul `visionneuse.js` a changé. Le calque « Valeur du terrain » suit le sens de chaque `debut_de_periode`: il est redessiné au changement, et sa légende dit « droite » ou « gauche ». La liste écrit « (du 8 vers le 9) » à partir de `vise`.
TESTS : 805 sur 805. Aucune empreinte n'a bougé.
PAGE D'UN MATCH (graine 42, 9,6 Mo, Chromium via Playwright) : ouverte, avec la liste remplie, en 0,54 s. Aucune erreur. La page S41 s'ouvre sans erreur et affiche « du 7 vers le 10 ».
MI-TEMPS : la page d'un match n'offre pas ce calque, car son en-tête n'a pas de `carte_de_valeur`. Je l'ai essayé sur une copie jetable où j'ai ajouté la carte. Légende: droite au pas 100, gauche à 30 000, droite à 21 540, gauche à 21 541.
CAPTURES : /mnt/project-files/captures/match-42-seconde-periode.png et /mnt/project-files/captures/s41-passe.png.
RAPPORT : /home/user/jeu-gestion-foot/memoire/seances/2026-12-11-etape-1-tache-1-4c2/tech-affichage-match.md. Il contient 138 mots et reprend ce texte dans l'ordre FAIT, TESTS, PAGE, MI-TEMPS, CAPTURES, PAS ESSAYÉ. Ce n'est pas mot pour mot le message ci-dessus.
`./simu nettoyer` est fait.
PAS ESSAYÉ : Mac, Safari, autres graines, lecture animée longue. Aucun test automatique ne couvre `visionneuse.js`; mes essais Playwright sont jetables, dans /tmp/essai.
