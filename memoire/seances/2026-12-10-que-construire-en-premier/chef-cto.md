# Le CTO (`chef-cto`)

Board du 2026-12-10. Sujet : Que construire en premier : la boucle de saison en mode texte, ou un prototype du moteur de match ?

Ce fichier ne contient que ce que ce membre a dit, mot pour mot. Le compte rendu complet est dans `memoire/decisions/2026-12-10-que-construire-en-premier.md`.

## Tour 1 : position, sans voir les autres

POSITION : B, précédé d'un socle mince : bibliothèque en ligne de commande, graine rejouable, journal d'événements, simulation en lot, affichage en pastilles.

POURQUOI :
1. Le calcul rapide de A repose sur une table calibrée sur le moteur complet (chapitre 7). Sans moteur, la boucle de saison tourne sur des résultats inventés : équilibrage à refaire.
2. Le choix agents ou repli fixe le journal d'événements, dont dépendent analyse, éditeur tactique et table. Il teste aussi l'hypothèse la plus fragile : équilibrer sans lire le code.
3. C ne gagne rien : la durée ne compte pas, le goulot est la vérification par Raphaël, que deux chantiers divisent.

RISQUE PRINCIPAL : rien de jouable pendant longtemps, et le moteur sans fin si le critère d'arrêt reste flou.

CONDITIONS :
- Plan technique et spécification des étapes 1 et 2 avant tout code ; seuils chiffrés fournis par Recherche football.
- Raphaël constate : un match rejoué à l'identique en pastilles ; un lot de 1 000 matchs comparé aux cibles (buts, tirs, passes réussies) ; une liste d'absurdités à cocher sur dix matchs.
- Critère remplaçant la date : la convergence. Un cycle = défauts relevés, correction, lot relancé. Si le nombre de critères en échec ne baisse pas pendant trois cycles consécutifs (chiffre que je propose), le repli s'applique.

CE QUI ME FERAIT CHANGER D'AVIS : Raphaël ne parvient pas à lancer et lire seul le socle : alors A d'abord, terrain plus simple pour éprouver la chaîne.

CONFIANCE : moyenne

## Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- `chef-avocat-du-diable`, argument 3 : B ne confond pas les deux hypothèses. Le socle (commande, graine, rejeu, lot) est livré avant le moteur et éprouve seul la méthode « Claude code, Raphaël teste ».
- `chef-production` : trois tours fixes arrêtent un moteur qui progresse encore. La stagnation mesure mieux.
- `chef-operations` : vingt-deux agents rejoués en texte sont illisibles. Les pastilles sont livrables : un simple lecteur du journal.
- `chef-cmo`, `chef-moneymaker` : pastilles de diagnostic, aucune image montrable aux étapes 1 et 2.

CE QUE JE CONCÈDE :
- Avocat du diable : le risque loge aux étapes 4 et 5 ; sans gardien provisoire, les tirs ne se jugent pas.
- `chef-bon-sens`, `chef-recherche` : les buts sortent des critères ; une correction qui casse autant qu'elle répare compte comme stagnation.

POSITION FINALE : B maintenu, modifié par l'avocat du diable : la règle de stagnation vaut à chaque étape du moteur (hors doc, à valider par Raphaël).

VOTE : B. Seuils proposés, à valider.
- Avant tout code : plan technique, spécification, repères Recherche, liste d'au moins 8 tests décidables aux étapes 1 et 2. Moins de 8 : retour au board.
- Socle : Raphaël lance seul trois commandes (match, rejeu en pastilles, lot de 1 000 en tableau vert ou rouge). Échec : A.
- Arrêt : 3 cycles consécutifs sans test vert supplémentaire, repli. Réussite : tous verts, et bloc haut ou bas reconnu à l'aveugle 8 fois sur 10.
