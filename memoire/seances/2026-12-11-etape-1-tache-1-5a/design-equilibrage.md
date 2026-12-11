FAIT : `specs/equilibrage/seuils.md` écrit : 20 lignes, dix colonnes (`sens`, `paquets` à la fin). Aucun seuil de buts.

SEUILS
- Six fourchettes, identiques à la fiche statistiques (section 5), `etape` 2 (affichées, comptées à l'étape 2) : `ETA1` 850 à 950 passes ; `ETA2` 77 à 86 % ; `ETA3` 23 à 28 tirs ; `ETA4` 2.5 à 3.4 ; `FRA1` 35 à 41 % ; `FRA2` 7.5 à 8.5.
- Quatorze tests de sens, `etape` 1, « premier puis second », `10 sur 10` : neuf `SOU`, `NSO-C2`, quatre `EXE` (fiche tactique).

WILSON : fourchettes NON élargies (M2 validée). Marge écrite à côté : ±0.09 point (`ETA2`), ±0.04 (`ETA4`), ±0.6 (`FRA1`). Inapplicable à `ETA1`, `ETA3`, `FRA2`.

NON MESURÉ À L'ÉTAPE 1 : `ETA5`, `NSO-C8`, `NSO-C10` (sans ligne) ; les 20 lignes tant que Mesures ignore leurs noms.

CONSTATÉ : graines 1 à 3 : 949 à 1 022 passes, 48 à 56 % réussies, 159 à 174 tirs, 0 à 2 centres. `./simu lot --matchs 2` s'arrête : « 10 colonnes, il en faut 8 », attendu jusqu'à 1.5b. `sorties/` vidé, `match-42` compris.

QUESTIONS POUR `tech-outils`
1. Comment l'outil connaît-il l'étape courante ?
2. Pourcentages de 0 à 100 : multiplicateur possible ?
3. `FRA2` : écart autour de 50, pas de la moyenne.
4. Moyennes en rapport de deux totaux, noms de grandeurs : d'accord ?
5. Qui écrit les douze scénarios et quatre tactiques manquants (`base-442-large`, `-etroit`, deux « tirs de loin » purs) ?

À VALIDER PAR RAPHAËL : élargir ou non par Wilson ; borne de 32 mètres ; lignes de l'étape 2 dès maintenant.

CE QUI RESTE : la liste des tests recopie encore les fourchettes.
