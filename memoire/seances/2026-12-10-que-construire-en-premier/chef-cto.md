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
