# Consigne du CEO à `design-tactique` : spécifier « protéger l'axe et le but » (2026-12-13)

Méthode A validée par Raphaël (`memoire/decisions/2026-12-13-methode-etape-2.md`) : on ajoute les grands principes de la défense un par un, avec leur source ; « protéger l'axe et le but » vient en premier. Principe de Raphaël : reproduire un vrai comportement avec sa source, jamais viser un chiffre. **Spécification seulement, pas de code** (le code attend la fiche de Raphaël).

## À lire
- `recherche/tactique/04-proteger-l-axe.md` : les comportements sourcés (côté but, orienter vers l'extérieur, couverture, resserrer vers l'axe) et les 6 repères pour le moteur ; ce qui est « non trouvé » ou « déduit ».
- `memoire/seances/2026-12-13-defense-de-l-axe/diagnostic-ceo.md` : match 42, 155 tirs sur 155 sans défenseur de champ dans le triangle tireur-poteaux au moment de la frappe, alors que 4 ou 5 défenseurs sont plus près de leur but que le tireur.
- Ce que le CTO a lu dans le code (board du 13, tour 2) : R78 place déjà le point de marquage « du côté de son propre but », mais ne fait qu'une part du chemin ; un membre de la ligne défensive ne bouge que latéralement (`jeu/src/Match.Agents.Decision/LaLigneLeMarquageLaCouverture.cs`) ; le délai de 0,7 s ne porte que sur « partir vers le ballon ». Et `LePorteurDecide.cs` (vers la ligne 325) pénalise déjà un tir par un terme de cône (`TirPerteCone`) : dis ce que fait ce terme, et comment il interagira avec des défenseurs enfin présents dans le cône.
- La spec en cours : `specs/moteur-de-match/01-etapes-1-2.md` (R27, R75 à R78, et ce qui touche le pressing, la couverture et la ligne).

## Ce qu'il faut rendre
Une règle nouvelle (ou la retouche de règles existantes) qui fait que, quand le ballon approche de la surface :
1. le défenseur désigné sur le porteur se place côté but, sur la ligne porteur-but, et l'oriente vers l'extérieur ;
2. le bloc se resserre vers l'axe ; les défenseurs proches de l'axe de tir s'y placent (la ligne ne bouge plus seulement de côté) ;
3. un couvreur derrière celui qui sort ; compensation d'un partenaire éliminé si c'est simple à poser, sinon renvoyée à une tâche suivante, dite comme telle.
Pour chaque point : le comportement réel, sa source (fiche 04) et sa fiabilité ; toute valeur sans source marquée « sans source, à valider par Raphaël », avec un numéro de point.
Le **critère « terminé »** que Raphaël regarde au point d'arrêt, sans seuil chiffré : avec la case « Cône du tir » de la visionneuse, des défenseurs se trouvent dans le triangle au moment de nombreux tirs. Le relevé `./simu match` (bloc « Défense des tirs ») est un signal, pas une cible.
Deux ou trois situations isolées (`jeu/donnees/situations/`) à créer pour vérifier le geste, décrites (positions, ce qu'on doit voir).
Aucun vrai nom de club ou de joueur.

## Rendu
Écris la règle dans la spec (section de l'étape 2, numéro de règle suivant) et ton rapport final mot pour mot dans `memoire/seances/2026-12-13-defense-de-l-axe/design-tactique.md` ; rends-le au CEO en 15 lignes au plus (règles, valeurs sans source, critère terminé, situations).
