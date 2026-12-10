# Le Directeur de la recherche football (`chef-recherche`)

Board du 2026-12-10. Sujet : Que construire en premier : la boucle de saison en mode texte, ou un prototype du moteur de match ?

Ce fichier ne contient que ce que ce membre a dit, mot pour mot. Le compte rendu complet est dans `memoire/decisions/2026-12-10-que-construire-en-premier.md`.

## Tour 1 : position, sans voir les autres

POSITION : B, précédé d'une fiche de repères réels (courte mission Recherche), sans laquelle « crédible » ne veut rien dire.

POURQUOI :
1. Le doc juge les étapes 1 et 2 sur leur crédibilité, mais `recherche/` est vide : aucun repère sourcé n'existe. Mes ordres de grandeur (20 à 28 tirs par match, 75 à 90 % de passes réussies) viennent de ma mémoire, sans source lue : « à vérifier ».
2. En A, le calcul rapide n'a rien sur quoi se calibrer : le doc (chapitre 7) le tire du moteur complet. Vingt saisons d'histoire reposeraient sur une table provisoire, et mon équipe contrôlerait un monde appelé à changer.
3. Les étapes 1 et 2 produisent déjà des mesures comparables au réel : passes, tirs, duels, possession, avantage au meilleur effectif.

RISQUE PRINCIPAL : juger un moteur incomplet sur les chiffres du football complet. Sans gardien (étape 7) ni coups de pied arrêtés (étape 6), les buts par match seront faux. Et un moteur statistiquement juste peut rester laid à regarder.

CONDITIONS : le critère d'arrêt est un nombre de cycles de réglage, pas une date. Un cycle = un lot de 1 000 matchs et un rapport lisible par Raphaël. Si, après le nombre de cycles fixé d'avance par `design-equilibrage`, les indicateurs retenus (hors buts) restent hors des fourchettes de la fiche, le plan de repli s'applique.

CE QUI ME FERAIT CHANGER D'AVIS : si moins de cinq indicateurs réels sont mesurables sur un moteur limité aux étapes 1 et 2, le prototype est injugeable et A passe devant.

CONFIANCE : moyenne
