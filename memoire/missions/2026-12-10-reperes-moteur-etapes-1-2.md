# Mission : les repères du football réel pour les étapes 1 et 2 du moteur

Lancée le 2026-12-10, après la décision de Raphaël du même jour (`memoire/decisions/2026-12-10-que-construire-en-premier.md`).

## La fiche

```
MISSION : établir les repères sourcés du football réel qui permettront de juger « crédibles » les étapes 1
et 2 du moteur de match (placement, passes et tirs ; duels et défense).

POURQUOI : le board du 2026-12-10 l'exige avant tout code. Le dossier recherche/ est vide, et sans repères
« crédible » ne veut rien dire. Si moins de cinq indicateurs sont mesurables à ces étapes, on revient au board.

LIVRABLE : recherche/statistiques/01-reperes-moteur-etapes-1-2.md, au format du skill fiche-de-recherche.

CRITÈRES D'ACCEPTATION :
  1. Au moins cinq indicateurs mesurables sur un moteur limité aux étapes 1 et 2, hors buts (le gardien
     n'arrive qu'à l'étape 7, les coups de pied arrêtés à l'étape 6). Pistes citées au board : passes
     réussies, tirs par match, possession, duels, passes longues. La fiche dit lesquels tiennent vraiment.
  2. Pour chacun : une fourchette, son cadre (quel niveau de compétition, quelle période, combien de
     matchs), le lien de la source ouverte et lue, la date de la source. Deux sources indépendantes pour
     tout chiffre qui servira de seuil. Sinon : « à vérifier ».
  3. Ce qui varie d'un pays, d'un niveau ou d'une époque à l'autre.
  4. Les effets tactiques décidables à ces étapes (par exemple un bloc bas et la qualité des tirs
     concédés) : le sens attendu de l'effet, sourcé quand c'est possible, et dit « sens seulement »
     quand l'ampleur n'est pas établie.
  5. Une section « Ce que ça implique pour le jeu » : le repère proposé pour chaque indicateur.
  6. Une section « Ce qu'on n'a pas pu établir ».

SOURCES : conception/version-independant/07-le-moteur-de-match.md (sections Validation et Ordre de
construction du moteur) ; memoire/decisions/2026-12-10-que-construire-en-premier.md (synthèse, garde-fous).

CONTRAINTES : les vrais noms de compétitions, de clubs et de joueurs restent dans la fiche de recherche,
comme sources ; aucun n'entre dans le jeu ni dans une spécification. Pas de chiffre de mémoire. Un repère
est une fourchette, pas un point. Aucune donnée personnelle sur Raphaël ou le projet dans une recherche web.

HORS MISSION : fixer les seuils du jeu (c'est l'Équilibreur) ; écrire la liste des tests du moteur (c'est
la Conception, dans une mission suivante) ; contrôler un monde généré.
```

## Le rapport

**État au 2026-12-10 : livré, relu, repris une fois. Sources non contrôlées par la Qualité. En attente de Raphaël sur le compte des indicateurs.**

| Étape | Qui | Résultat |
|---|---|---|
| Plan de mission | `chef-recherche` | deux tâches |
| Livrables | `recherche-tactique`, `recherche-statistiques` | `recherche/tactique/01-effets-tactiques-etapes-1-2.md` (13 effets retenus, 14 écartés) et `recherche/statistiques/01-reperes-moteur-etapes-1-2.md` (38 sources lues) |
| Relecture du chef | `chef-recherche` | à reprendre une fois : critère 2 non rempli en entier, chiffres incohérents sur les duels |
| Vérification | `qualite-verificateur`, sur le plan de `chef-bon-sens` | **non vérifiable** : les huit liens essayés sont refusés par le réseau de la session ; dix points à corriger (`qualite/rapports/2026-12-10-verification-reperes-moteur.md`) |
| Reprise | les deux auteurs | faite : chaque point du chef et de la Qualité traité, dix sources rouvertes |

**Le compte après reprise (critère 1).** Trois indicateurs établis sans réserve : le volume de passes par match, le taux de passes réussies, le volume de tirs. Deux établis mais fragiles : la part de tirs cadrés (mesurable sans gardien, par la géométrie du tir, mais la part de tirs contrés du réel est inconnue) et la dispersion de la possession d'un match à l'autre (le second fournisseur n'entre que par un calcul de la fiche). Cinq si les deux fragiles sont admis, quatre ou trois sinon. La première version annonçait cinq sans dire cette fragilité.

Retirés de l'établi par la reprise : les passes par minute de jeu effectif, le taux de passes réussies d'une équipe à l'autre, la possession d'une saison à l'autre, tout chiffre sur les duels. Aucun indicateur propre à l'étape 2 (duels, tacles, dribbles) n'est établi.

Avis du chef : cela suffit sans retour au board, parce que le garde-fou du board compte des tests décidables et que cinq effets tactiques à sens sourcé (C1, C4, C5, C6, C9) s'y ajoutent.

Ce qui n'a pas été fait : la Qualité n'a pas contrôlé la reprise (une seule reprise par mission, et les liens lui restent fermés) ; les dates de quatre sources (R11, R25, R36, R38) n'ont pas été cherchées ; deux sources ont été lues sur une copie enregistrée et non sur la page d'origine.

Traces : `memoire/seances/2026-12-10-reperes-moteur/` et `memoire/seances/2026-12-10-verification-qualite/`.
