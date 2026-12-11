# Seuils des tests du moteur de match

Tenu par l'Équilibreur (`design-equilibrage`). Écrit le 2026-12-11, pour la tâche 1.5b du plan technique.
Ce fichier est lu par la commande `./simu lot` et par Raphaël. C'est la seule source des seuils : la liste des tests (`specs/equilibrage/01-tests-decidables-etapes-1-2.md`) donne les formules et les raisons, ce fichier donne les nombres.

**À lire avant tout.**

- **Ce fichier ne contient que les grandeurs de l'étape 1** : les 20 tests mesurables sans duel ni tacle. Les trois tests de l'étape 2 sont nommés plus bas, sans ligne.
- **Aucun seuil de buts ni de score.** Les buts sont exclus des cibles des étapes 1 et 2 (décision de Raphaël du 2026-12-10). Sans défense, le moteur marque une soixantaine de buts par match : c'est attendu et aucun test ne le lit.
- **Les seuils viennent du football réel et de la spécification, jamais du moteur.** Aucune fourchette n'a été posée, élargie ou déplacée d'après ce que le moteur produit.
- **Les sources n'ont pas été relues à l'œil** : les fiches de recherche ont été établies par un outil de consultation. Réserve inchangée depuis la liste des tests.
- **Le lecteur actuel ne sait pas encore lire ce fichier** (dix colonnes, cases `—`) : c'est l'objet de la tâche 1.5b. Tant qu'elle n'est pas faite, `./simu lot` sur le moteur à agents s'arrête sur une erreur de forme. C'est attendu.

## Comment ce fichier s'écrit

- Seules les lignes qui commencent par une barre verticale sont lues par l'outil. **Ce fichier ne contient donc qu'un seul tableau** ; tout le reste est en listes.
- Dix colonnes, dans cet ordre : les huit du plan technique, puis `sens` et `paquets` (plan technique, « Le lot à deux scénarios », point 1).
- Les nombres s'écrivent avec un point : 2.5 et pas 2,5. Les pourcentages s'écrivent de 0 à 100 (77 veut dire 77 %).
- Une case sans objet porte un tiret long `—`, jamais du vide.
- **Test à fourchette** : `scenario` nomme un scénario ; `minimum` et `maximum` sont des nombres, bornes comprises ; `sens` et `paquets` valent `—`. VERT si la grandeur, calculée sur tout le lot, est dans la fourchette.
- **Test de sens** : `scenario` nomme deux scénarios, `premier puis second` ; `minimum` et `maximum` valent `—` ; `sens` vaut `au-dessus de 0` ou `au-dessous de 0` ; l'écart est toujours **second moins premier**, zéro exclu ; `paquets` vaut `10 sur 10` : dix paquets de graines, l'écart dans le sens attendu dans les dix. Une égalité n'est pas dans le sens attendu. Une grandeur incalculable dans un paquet donne NON MESURÉ, jamais vert.
- `etape` : l'étape du moteur à partir de laquelle le test compte dans « N verts sur M » et dans le compteur de cycles. Les six tests à fourchette portent 2 : ils sont calculés et affichés dès l'étape 1, mais ne comptent qu'à partir de l'étape 2 (décision de Raphaël du 2026-12-10, `memoire/questions-tranchees.md`). Les quatorze tests de sens portent 1.
- `grandeur` : les noms sont des propositions de l'Équilibreur. Une grandeur par équipe finit par `_A` ou `_B`. Tant que le module Mesures ne connaît pas un nom, la ligne s'affiche NON MESURÉ.

## Le tableau

| test | grandeur | scenario | minimum | maximum | unite | etape | source | sens | paquets |
|---|---|---|---|---|---|---|---|---|---|
| ETA1 | passes_par_match | base | 850 | 950 | passes par match | 2 | Fiche statistiques, section 5, « Volume de passes, total » : établi, pour 55 à 58 minutes de jeu effectif | — | — |
| ETA2 | taux_passes_reussies | base | 77 | 86 | % | 2 | Fiche statistiques, section 5, « Taux de passes réussies, toutes passes » : établi, borne basse contestée | — | — |
| ETA3 | tirs_par_match | base | 23 | 28 | tirs par match | 2 | Fiche statistiques, section 5, « Volume de tirs », total réel : établi, coups de pied arrêtés compris | — | — |
| ETA4 | tirs_pour_100_passes | base | 2.5 | 3.4 | tirs pour 100 passes | 2 | Fiche statistiques, section 5, « Volume de tirs » : établi par calcul de la fiche | — | — |
| FRA1 | part_tirs_cadres | base | 35 | 41 | % | 2 | Fiche statistiques, section 5, « Part de tirs cadrés » : fragile selon la liste des tests | — | — |
| FRA2 | ecart_typique_possession_A | base | 7.5 | 8.5 | points de possession | 2 | Fiche statistiques, section 5, « Possession d'un match à l'autre » : fragile, second chiffre par calcul | — | — |
| SOU-C1 | hauteur_recuperations_A | bloc-hauteur-1 puis bloc-hauteur-5 | — | — | mètres | 1 | Fiche tactique, effet C1 : sens appuyé par une source | au-dessus de 0 | 10 sur 10 |
| SOU-C4a | passes_entre_les_lignes_B | compacite-1 puis compacite-5 | — | — | passes par match | 1 | Fiche tactique, effet C4 : sens appuyé par une source, ampleur contestée | au-dessous de 0 | 10 sur 10 |
| SOU-C4b | part_passes_sans_gain_B | compacite-1 puis compacite-5 | — | — | % | 1 | Fiche tactique, effet C4 : sens appuyé par une source, ampleur contestée | au-dessus de 0 | 10 sur 10 |
| SOU-C5a | part_passes_recues_couloirs_B | bloc-large puis bloc-etroit | — | — | % | 1 | Fiche tactique, effet C5 : sens appuyé par une source | au-dessus de 0 | 10 sur 10 |
| SOU-C5b | centres_par_match_B | bloc-large puis bloc-etroit | — | — | centres par match | 1 | Fiche tactique, effet C5 : sens appuyé par une source | au-dessus de 0 | 10 sur 10 |
| SOU-C6a | part_passes_longues_A | relance-courte puis relance-longue | — | — | % | 1 | Fiche tactique, effet C6 : sens appuyé par une source ; passe longue à 32 mètres ou plus | au-dessus de 0 | 10 sur 10 |
| SOU-C6b | taux_passes_reussies_A | relance-courte puis relance-longue | — | — | % | 1 | Fiche tactique, effet C6 : sens appuyé par une source | au-dessous de 0 | 10 sur 10 |
| SOU-C6c | passes_par_sequence_A | relance-courte puis relance-longue | — | — | passes par séquence | 1 | Fiche tactique, effet C6 : sens appuyé par une source | au-dessous de 0 | 10 sur 10 |
| SOU-C9 | distance_tirs_A | tirs-de-loin-1 puis tirs-de-loin-5 | — | — | mètres | 1 | Fiche tactique, effet C9 : sens appuyé par une source | au-dessus de 0 | 10 sur 10 |
| NSO-C2 | part_passes_camp_adverse_B | bloc-hauteur-1 puis bloc-hauteur-5 | — | — | % | 1 | Fiche tactique, effet C2 : sens sans source | au-dessous de 0 | 10 sur 10 |
| EXE-F1 | hauteur_dernier_defenseur_A | bloc-hauteur-1 puis bloc-hauteur-5 | — | — | mètres | 1 | Fiche tactique, effet de forme F1 : exécution du réglage | au-dessus de 0 | 10 sur 10 |
| EXE-F2a | longueur_bloc_A | compacite-1 puis compacite-5 | — | — | mètres | 1 | Fiche tactique, effet de forme F2 : exécution du réglage | au-dessous de 0 | 10 sur 10 |
| EXE-F2b | largeur_bloc_A | bloc-large puis bloc-etroit | — | — | mètres | 1 | Fiche tactique, effet de forme F2 : exécution du réglage | au-dessous de 0 | 10 sur 10 |
| EXE-F3 | largeur_avec_ballon_A | largeur-1 puis largeur-5 | — | — | mètres | 1 | Fiche tactique, effet de forme F3 : exécution du réglage | au-dessus de 0 | 10 sur 10 |

« Fiche statistiques » : `recherche/statistiques/01-reperes-moteur-etapes-1-2.md`. « Fiche tactique » : `recherche/tactique/01-effets-tactiques-etapes-1-2.md`. La formule exacte de chaque grandeur est dans la fiche du test de même nom, dans la liste des tests ; elle n'est pas recopiée ici.

Deux écarts de nom avec le tableau récapitulatif de la liste des tests, sans changement de mesure :

- `ecart_typique_possession_A` au lieu de `ecart_typique_possession` : la formule lit la possession de l'équipe A, et la règle des noms veut que cela se voie.
- Le sens n'est plus écrit dans `minimum` ou `maximum` : il a sa colonne.

## Ce que chaque ligne résume

Pour l'outil, qui connaît trois façons de résumer un lot.

- Un total divisé par le nombre de matchs : `ETA1`, `ETA3`, `SOU-C4a`, `SOU-C5b`.
- Un rapport de deux totaux : `ETA2`, `ETA4`, `FRA1`, `SOU-C1`, `SOU-C4b`, `SOU-C5a`, `SOU-C6a`, `SOU-C6b`, `SOU-C6c`, `SOU-C9`, `NSO-C2`, et les quatre `EXE`. Une moyenne (hauteur, distance, longueur, largeur) est le rapport d'une somme à un compte ; elle ne se calcule pas comme la moyenne des moyennes de chaque match.
- Un écart typique entre matchs : `FRA2`. Attention, c'est l'écart autour de 50, pas autour de la moyenne du lot (liste des tests, convention M8).
- Lues dans la `trame` (positions) : `SOU-C4a` et les quatre `EXE`. Les autres ne lisent que les événements.

## Les scénarios que ce fichier nomme

Treize : `base`, et six paires. Dans une paire, seule la tactique de l'équipe A change ; l'équipe B garde `base-442`.

- `bloc-hauteur-1` puis `bloc-hauteur-5` : consigne `bloc.hauteur`, cran 1 puis cran 5.
- `compacite-1` puis `compacite-5` : consigne `bloc.compacite`, cran 1 puis cran 5.
- `bloc-large` puis `bloc-etroit` : tactiques `base-442-large` puis `base-442-etroit` (liste des tests, convention M6 : écarts de largeur des photos sans ballon multipliés par 1,3 puis par 0,7).
- `relance-courte` puis `relance-longue` : consigne `relance.type`.
- `tirs-de-loin-1` puis `tirs-de-loin-5` : consigne `dernier_tiers.tirs_de_loin`, cran 1 puis cran 5.
- `largeur-1` puis `largeur-5` : consigne `progression.largeur`, cran 1 puis cran 5.

Un lot complet joue donc 13 000 matchs. Au 2026-12-11, seul `jeu/donnees/scenarios/base.json` existe. Huit tactiques existent déjà et ne diffèrent de `base-442` que par la ligne voulue (contrôlé à la main) : hauteur 1 et 5, compacité 1 et 5, largeur 1 et 5, relance courte et longue. Quatre manquent : `base-442-large`, `base-442-etroit`, et deux tactiques « tirs de loin » qui ne changent que cette consigne (celles qui existent changent aussi le rayon de liberté).

## Ce qui n'est pas dans ce fichier

**Les trois tests de l'étape 2.** Leurs événements n'existent pas à l'étape 1 (ni duel, ni tacle, ni faute) : ils n'ont pas de ligne, et entreront ici à l'étape 2.

- `ETA5`, fautes par équipe et par match : 13.5 à 17 dans le réel.
- `NSO-C8`, duels aériens : sens seulement.
- `NSO-C10`, tacles tentés : sens seulement.

**Ce qui n'aura jamais de ligne aux étapes 1 et 2.** Les buts, le score, la conversion des tirs, les arrêts du gardien provisoire.

**Le contrôle « anomalies techniques »** (attendu : 0) vit dans l'outil, pas ici : ce n'est pas un test de football.

## Ce qu'un lot de 1 000 matchs peut dire : l'incertitude de la mesure

La consigne du CTO demande des « intervalles calibrés sur 1 000 matchs, par Wilson ». Voici ce que j'en ai fait, et ce que je n'ai pas fait.

**Les fourchettes du tableau ne sont pas élargies.** Ce sont celles de la fiche statistiques, à l'identique, validées avec la liste des tests (convention M2 : « sans marge ajoutée »). Les élargir d'une marge serait changer un seuil validé : je ne le fais pas sans décision. Voir « À VALIDER PAR RAPHAËL ».

**L'intervalle de Wilson dit seulement de combien la mesure d'un lot peut bouger par hasard.** Il s'applique aux grandeurs qui sont une fréquence (tant de réussites sur tant d'essais). Calculé à 95 %, aux bornes du tableau, sur le plus petit volume que le football réel donnerait en 1 000 matchs (850 000 passes, 23 000 tirs) :

- `ETA2`, taux de passes réussies : plus ou moins 0.09 point (à 77 % : de 76.91 à 77.09).
- `ETA4`, tirs pour 100 passes : plus ou moins 0.04 (à 2.5 : de 2.47 à 2.53). Lu comme une fréquence « un tir pour tant de passes » : approximation.
- `FRA1`, part de tirs cadrés : plus ou moins 0.6 point (à 35 % : de 34.39 à 35.62 ; à 41 % : de 40.37 à 41.64).

Lecture : sur 1 000 matchs, le hasard pèse très peu face à la largeur des fourchettes (9 points, 0.9 et 6 points). Un ROUGE de plus d'un point n'est pas de la malchance. Seul `FRA1` peut basculer par hasard, quand la mesure tombe à moins de 0.6 point d'une borne.

**Trois limites.**

1. Wilson suppose des essais indépendants. Les passes d'un même match ne le sont pas : l'incertitude réelle est plus large que ces chiffres, d'une quantité que je ne connais pas. Elle se mesurera sans hypothèse dans `paquets.csv`, par l'écart entre les dix paquets.
2. Wilson ne s'applique pas à `ETA1` et `ETA3` (des moyennes par match) ni à `FRA2` (un écart typique). Pour `ETA3`, un calcul à la main, non sourcé tel quel : la fiche donne un écart-type de 4.7 à 5.4 tirs par équipe, soit environ 7 pour les deux équipes si elles sont indépendantes, donc plus ou moins 0.4 tir sur la moyenne de 1 000 matchs. Pour `ETA1`, aucune source ne donne la dispersion des passes d'un match à l'autre. Pour `FRA2`, par la formule usuelle d'un écart typique sur 1 000 valeurs : plus ou moins 0.35 point environ, à comparer à une fourchette large d'un point. **`FRA2` est donc le test le plus sensible au hasard du lot.**
3. Pour les tests de sens, la règle « 10 sur 10 » porte déjà son calibrage : sans effet, dix paquets du bon côté n'arrivent qu'une fois sur 1 024. Par Wilson, dix paquets sur dix laissent une fréquence vraie d'au moins 72 %.

Calculs refaisables : formule de Wilson, z = 1.96, avec p et n ci-dessus.

## L'ordre de grandeur du moteur au 2026-12-11

**DÉPASSÉ depuis le ballon naturel (marqué le 2026-12-11 par `design-technique`, à la demande du CTO).** Les chiffres ci-dessous ont été comptés avant les règles R12, R52 et R91 à R95 : ils ne décrivent plus le moteur. Exemple : le match de graine 42 compte aujourd'hui 130 tirs, et non 159 à 174. Ils sont gardés pour mémoire ; à recompter par l'Équilibreur. Aucun seuil du tableau n'est touché.

Pour information seulement : aucun seuil n'en vient. Trois matchs joués par moi, moteur à agents version 1, scénario `base`, graines 1, 2 et 3 (`cd jeu && ./simu match --graine 1`), comptés dans le journal. Ce n'est pas un lot.

- Passes tentées hors touches : 1 015, 949, 1 022 par match (repère : 850 à 950).
- Taux de passes réussies : 48.5 %, 56.0 %, 53.1 % (repère : 77 à 86). Beaucoup de passes interceptées ou contrées.
- Tirs : 159, 172, 174 par match (repère : 23 à 28). Six fois trop : sans duel ni tacle, rien n'arrête le porteur.
- Part de tirs cadrés : 69 %, 58 %, 66 % (repère : 35 à 41).
- Centres : 0, 2, 2 par match. `SOU-C5b` reposera sur peu d'événements par paquet.

Ces quatre ROUGES probables sont la raison de la décision déjà prise : à l'étape 1, les tests à fourchette s'affichent mais ne comptent pas.

## À VALIDER PAR RAPHAËL

1. **Élargir ou non les fourchettes de la marge de Wilson.** Proposé : non, fourchettes de la recherche telles quelles ; la marge est écrite à côté pour lire un ROUGE de justesse. Autre option : élargir chaque borne de sa marge (au plus 0.6 point, sur `FRA1`).
2. **La borne de la passe longue : 32 mètres** (`SOU-C6a`). Déjà posée dans la liste des tests (point 7), reprise ici telle quelle.
3. **Les trois tests de l'étape 2 absents du fichier.** Proposé : sans ligne jusqu'à l'étape 2. Autre option : trois lignes dès maintenant, qui s'afficheraient NON MESURÉ.

## Comment vérifier ce fichier

1. Ouvrir `recherche/statistiques/01-reperes-moteur-etapes-1-2.md`, section 5, tableau « Le repère proposé pour chaque indicateur ». Les six fourchettes des lignes `ETA1` à `ETA4`, `FRA1` et `FRA2` doivent s'y lire à l'identique, sur des lignes « Établi ».
2. Compter les lignes du tableau : 20. Par préfixe : 4 `ETA`, 2 `FRA`, 9 `SOU`, 1 `NSO`, 4 `EXE`. Aucune ligne ne parle de buts ni de score.
3. Ouvrir la liste des tests, « Tableau récapitulatif » : chaque ligne d'étape 1 doit se retrouver ici avec les mêmes scénarios dans le même ordre, et le même sens.
4. Après la tâche 1.5b : `cd jeu && ./simu lot --matchs 1000`. On doit voir un tableau de 20 lignes, chacune VERT, ROUGE ou NON MESURÉ en toutes lettres, « 10 paquets sur 10 » sur les tests de sens verts, et l'empreinte de ce fichier en tête.
