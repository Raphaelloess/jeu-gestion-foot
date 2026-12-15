# design-tactique : joueur dépassé, R106 et R107 avant le code (2026-12-15)

## Tour 1

**Quelles sont les « trois lectures ».** La consigne ne les nomme pas. La seule liste écrite (`memoire/priorites.md`, ligne 13 ; tour 3 de `design-technique`, ligne 3, séance du 2026-12-13) en compte trois, mais une seule porte sur R106 : (c), le couvreur à écarter. (b) porte sur R107 (variante `ligne` de S57) et (a) sur R108 (jeu de tête, tâche 2.4, hors de cette consigne). J'ai donc tranché (b) et (c), et j'ai traité comme « les trois lectures de R106 » la seule question de football que son texte laisse vraiment ouverte : **à quel moment le partenaire prend le relais du défenseur dépassé**.

**(1) Les trois lectures de R106, et laquelle reproduit le vrai football.**
- **A, texte du 13** : relais seulement au premier pas où le défenseur désigné est dépassé. Si personne n'est à portée à ce pas, il est repris et rien n'est refait avant la période (0,5 s). Il faut aussi garder une marque dans l'état.
- **B** : relais à tout pas où le désigné est dépassé et où un autre joueur, non dépassé, a le porteur à portée. Aucune mémoire.
- **C** : pas de cas (e). Le rang ne joue qu'aux désignations ordinaires : le défenseur dépassé poursuit jusqu'à la période, même si un partenaire côté but est à portée.
- **Ce que disent les sources** : elles lient le relais à l'état « battu », jamais à un instant ou à une horloge. « If a full-back is beaten, the nearest defender needs to get across and close down the space » (G1, fiche 04). Quand un coéquipier est battu, un autre défenseur sort (C2, fiche 05). « Un second défenseur change de zone pour retrouver la ligne ballon-but » (fiche 04, tableau, ligne 6).
- **Choix : B.** C'est la seule des trois où le partenaire placé côté but sort dès qu'il le peut. A le fait attendre s'il arrive à portée un pas trop tard ; C le fait attendre l'horloge. L'écart entre les trois est de 0,5 s au plus. Fiabilité faible à moyenne (sources de formation, aucune mesure). Le moment exact n'a pas de source : point 103.
- **(c) tranché** : « son couvreur » est le joueur qui porte le motif `couverture` dans l'état du pas. La Décision lit déjà ainsi `interception` et `ballon_libre` (T1), donc aucun champ n'est ajouté. Ce n'est pas le cas de R112, où le joueur ne porte encore aucun motif.
- **(b) tranché** : A4 est posté en (41 ; 5) au lieu de (42 ; 5). Sa course fait 14 m, loin de la borne des 15 m. La règle ne change pas, seule la scène change.

**Réécriture.**
- **R106** : le cas (e) est récrit selon B (ordre des cas, une seule désignation par pas, compteur de période remis à zéro, couvreur non écarté au cas (e)). Dix cas limites sont ajoutés, ainsi que les tests de sens 10 à 13.
- **R107** : précisée pour le code, sans changer son comportement. Cinq conditions, les bornes (uJ > uB exclue, uC ≤ uB comprise), uB lu au point au sol du ballon, les cas avec R103, une cible au-dessus du ballon, un ballon en vol, un couvreur ou fermeur. Test 14 ajouté.
- **Situation nouvelle S62 `compensation-en-course`** : porteur déplacé de (50 ; 0) vers (46,5 ; 0) en 5 pas, A6 en (50,5 ; 3), A4 en (40 ; 0), variantes `sans-compensation` et `seul`.
  - Attendu, calculé à la main : A6 désigné au pas 1, dépassé dès le pas 2. A4 est désigné au pas 4 (cas (e)) et le reste. Au pas 40, A4 est posé en (44,5 ; 0) et A6 en (45,25 ; 1,5).
  - Les deux autres lectures donnent A4 au pas 7 (A) ou au pas 6 (C).
  - Le calcul est non trivial : je l'ai écrit dans `calculs/compensation_tete_tir.py` (partie 1 bis, paramètre `lecture`). **Il n'a jamais été lancé : c'est au CEO de le lancer.**
- **Empreintes qui doivent rester les mêmes** :
  - R106 et R107 éteintes : graine 42 `a31f.2919.28da`, graine 18 `e392.8343.3336`, et toutes les situations existantes.
  - Avec `SansTacleNiDribble` : `23da.9090.8cd2` / `bb27.28cf.bbce`. Pour cela, soit cet interrupteur éteint aussi R106 et R107, soit le test empile les deux interrupteurs ; le choix revient à `tech-architecte`.
  - S57 ne change pas entre A et B.

**(2) Valeurs et choix sans source, à faire valider par Raphaël.**
- **103** (nouveau) : le moment du relais (B ; autres choix : A ou C).
- **104** (nouveau, signalé, rien n'est changé) : le défenseur dépassé qui vient couvrir trottine, alors que C1 dit « sprint back ». À revoir en 2.6.
- Toujours ouverts : 71 (qui sort), 72 (`compensation.marge`, 1 m), 73 (seule la ligne court), 74 (la ligne ne recule pas d'elle-même), 87 (le couvreur ne reprend pas la place).
- Aucune valeur de réglage nouvelle.

**(3) Recherche manquante.** Aucune lecture n'exige de recherche pour être codée. Deux trous restent toutefois sans source, et la fiche 05 le dit elle-même (« qui prend la place exactement : non trouvé »).
- À partir de quel retard un défenseur est-il « battu » (la marge).
- Combien de temps un second défenseur met-il à sortir. Il faudrait des mesures sur données de suivi (positions des joueurs) ; je n'en connais aucune dans `recherche/`.
- Si le CEO veut fonder le point 72 ou le point 103, c'est la question à poser à la Recherche football. Je ne cite aucune source que je n'ai pas lue.

**Signalé, hors de ma tâche** :
- La marque « désigné dépassé à sa désignation » de `specs/modele-de-donnees.md` (section 5.2) devient inutile ; elle est à retirer par `design-technique`.
- Le point (a) du tour 3 (R108, « disputé » relu à chaque pas ou non) reste à trancher avant 2.4.

FAIT : R106 récrite selon la lecture B (relais sans mémoire, appuyé sur G1, C2 et la fiche 04), R107 précisée pour le code, points (b) et (c) du tour 3 tranchés. S62 ajoutée et calculée dans le programme, tests 10 à 14, empreintes inchangées listées, points 103 et 104.
FICHIERS : /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (R106, R107, demandes à la Technique, S57 `ligne`, S62, points 103-104) ; /home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/compensation_tete_tir.py (lectures A/B/C, partie S62, A4 en (41 ; 5)) ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-15-joueur-depasse/design-tactique.md.
COMMENT VÉRIFIER : lancer `python3 specs/moteur-de-match/calculs/compensation_tete_tir.py` depuis la racine. On doit voir, dans la partie « 1 bis », « A4 est désigné au pas 4, cas (e) », « lecture A … pas 7 », « lecture C … pas 6 », puis « RÉSULTAT : aucun écart ». Les pas de la variante `ligne` sont à reporter. Un ÉCART est à me rendre, une erreur Python aussi.
À VALIDER PAR RAPHAËL : points 103 (moment du relais) et 104 (le couvreur dépassé trottine), plus 71, 72, 73, 74 et 87, toujours ouverts.
CE QUI RESTE : le programme n'a pas été lancé (je n'ai aucun outil pour exécuter). `modele-de-donnees.md` 5.2 n'est pas touché (hors consigne). Le point (a) de R108 n'est pas tranché (tâche 2.4, hors consigne).
