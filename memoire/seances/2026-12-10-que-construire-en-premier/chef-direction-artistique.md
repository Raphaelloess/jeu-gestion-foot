# Le Directeur artistique (`chef-direction-artistique`)

Board du 2026-12-10. Sujet : Que construire en premier : la boucle de saison en mode texte, ou un prototype du moteur de match ?

Ce fichier ne contient que ce que ce membre a dit, mot pour mot. Le compte rendu complet est dans `memoire/decisions/2026-12-10-que-construire-en-premier.md`.

## Tour 1 : position, sans voir les autres

POSITION : B, avec une visionneuse de diagnostic jetable : pastilles, ballon, lignes de bloc.

POURQUOI :
1. « Crédible » n'est pas défini dans le doc. Hypothèse : Raphaël en juge à l'œil. Le moteur est le seul chantier qui se vérifie par l'image ; la boucle en texte se vérifie sans rien dessiner.
2. Agents ou grille de zones ne donnent pas la même image : vingt-deux pastilles en mouvement continu, ou des séquences sur des zones. La vue du match, donc la capture de la page boutique, attend ce verdict.
3. Une version texte jouable invite à polir des tableaux dont les règles bougeront : mon angle mort.

RISQUE PRINCIPAL : la visionneuse devient par inertie l'apparence du jeu, et l'œil juge la fluidité du mouvement plutôt que la justesse du football.

CONDITIONS : visionneuse sans soin, équipes distinguées par forme et couleur, aucune mission Art avant le verdict. Critère d'arrêt, chiffres proposés : cinq cycles de correction au plus sur les étapes 1 et 2 ; puis, sur dix matchs à graine fixe, Raphaël reconnaît sans explication au moins huit comportements d'une liste de dix écrite à l'avance (le bloc coulisse vers le ballon), et les cibles statistiques du chapitre 7 sont tenues. Sinon, plan de repli.

CE QUI ME FERAIT CHANGER D'AVIS : un test à l'aveugle où Raphaël distingue moins de sept fois sur dix un moteur correct d'un moteur volontairement déréglé : l'œil ne serait pas un instrument fiable.

CONFIANCE : moyenne

## Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- `chef-operations` : rejeu « en texte ». Hauteur, largeur, compacité d'un bloc sont des formes : illisibles en texte, donc invérifiables par Raphaël.
- `chef-supporter` : « ça ressemble à du foot ou pas ». Sans appels, pressing ni gardien, c'est non par construction. Il faut une question fermée.
- `chef-cmo`, `chef-moneymaker` : publier la visionneuse. Des pastilles de diagnostic ne disent pas de quel jeu il s'agit, et la première capture diffusée fixe l'apparence.
- `chef-avocat-du-diable` : « presque rien ». Il confond conséquences et placement : hauteur de ligne, compacité, coulissement se voient dès l'étape 1.

CE QUE JE CONCÈDE :
- Avocat du diable : gardien provisoire, et arrêt par stagnation plutôt que mon plafond de cinq cycles.
- `chef-bon-sens`, `chef-recherche` : pas de cible de buts aux étapes 1 et 2.
- `chef-cmo` : ses paires à réglage unique valent mieux que ma liste de dix comportements.

POSITION FINALE : B maintenue, critère modifié par ces trois arguments.

VOTE : B. Raphaël lance deux commandes : un match rejoué en pastilles (équipes distinguées par forme et couleur, lignes de bloc affichables) ; 1 000 matchs avec tableau réussi/raté. Mesures : dix paires, même graine, un réglage changé, nommé au moins huit fois ; indicateurs hors buts dans les fourchettes de la Recherche. Arrêt : trois cycles consécutifs sans test gagné supplémentaire (chiffre proposé) déclenchent le repli. Aucune mission Art, aucune capture publiée avant le verdict.
