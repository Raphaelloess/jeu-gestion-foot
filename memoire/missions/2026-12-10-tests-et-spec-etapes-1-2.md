# Mission : la liste des tests décidables et la spécification des étapes 1 et 2 du moteur

Lancée le 2026-12-10, après la validation de l'option A par Raphaël.

## La fiche

```
MISSION : écrire la liste des tests décidables du moteur de match aux étapes 1 et 2, avec leurs seuils
proposés, et la spécification de ces deux étapes.

POURQUOI : garde-fous du board du 2026-12-10. La liste des tests est écrite avant le code ; si elle
compte moins de cinq tests décidables, le prototype est injugeable et on revient au board. On ne code
pas ce qui n'est pas spécifié.

LIVRABLE :
  - specs/equilibrage/01-tests-decidables-etapes-1-2.md : la liste des tests et leurs seuils proposés.
  - specs/moteur-de-match/01-etapes-1-2.md : la spécification, au format du skill spec-jouable.

CRITÈRES D'ACCEPTATION :
  1. Chaque test dit : ce qu'on mesure dans le journal d'événements, sur combien de matchs, le repère
     ou le sens attendu, la fiche de recherche et la ligne dont il vient, et sa solidité (établi,
     fragile, sens seulement). Le résultat d'un test est vert ou rouge, sans jugement à l'œil.
  2. Aucun chiffre inventé. Un seuil vient d'une fourchette de recherche/statistiques/ ou d'un sens de
     recherche/tactique/. Ce qui est « à vérifier » dans ces fiches ne sert pas de seuil. Les buts sont
     exclus des cibles : le gardien n'arrive qu'à l'étape 7, un gardien provisoire tient la cage.
  3. La liste dit honnêtement combien de tests sont décidables, en comptant à part les fragiles. Moins
     de cinq : elle le dit en tête.
  4. La spécification couvre l'étape 1 (placement par photos interpolées, passes, tirs) et l'étape 2
     (duels, défense) du chapitre 07, le gardien provisoire, et rien des étapes 3 à 7. Le moteur
     produit le résultat, jamais l'inverse : aucune règle ne vise un score.
  5. Elle propose une réponse, dans « À VALIDER PAR RAPHAËL », aux questions que le doc ne tranche pas :
     les fautes existent-elles dès l'étape 2 ; ce qu'est un duel ; la possession en temps ou en passes ;
     comment le ballon revient en jeu avant l'étape 6 ; les consignes collectives branchées ou non à ces
     étapes ; la durée de jeu effectif d'un match ; les deux indicateurs fragiles comptent-ils.
  6. Elle respecte le contrat du plan technique : les réglages tactiques en entrée, le journal
     d'événements en sortie, les mêmes pour le moteur à agents et pour le repli par zones. Tout
     événement dont un test a besoin figure dans la spécification.
  7. Elle est relue par design-technique (skill revue-technique-de-spec) : codable sans rien inventer.
  8. Chaque règle est vérifiable par Raphaël, qui ne lit pas le code : par une commande, la visionneuse
     en pastilles ou une ligne du tableau vert ou rouge.

SOURCES : conception/version-independant/07-le-moteur-de-match.md ; le chapitre du pilier tactique
pour les réglages d'entrée ; recherche/statistiques/01-reperes-moteur-etapes-1-2.md ;
recherche/tactique/01-effets-tactiques-etapes-1-2.md ; technique/plan-technique.md (contrat du moteur,
journal d'événements, besoins de la Recherche) ; memoire/decisions/2026-12-10-que-construire-en-premier.md
(synthèse, garde-fous) ; memoire/questions-ouvertes.md (points à valider du 2026-12-10).

CONTRAINTES : monde fictif, aucun vrai nom. Aucune vérité affichée. La durée de développement n'est
pas un critère. Les seuils sont des propositions de l'Équilibreur, pas des décisions.

HORS MISSION : écrire du code ; les étapes 3 à 7 ; les écrans ; refaire la recherche (un manque se
signale, il ne se comble pas de mémoire).
```
