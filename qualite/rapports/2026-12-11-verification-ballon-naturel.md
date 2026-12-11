# Vérification : mission « ballon naturel » (2026-12-11)

VERDICT : code ACCEPTÉ ; fiche de test À REPRENDRE (trois erreurs de fiche).

## Ce que j'ai réellement fait
- `./simu verifier` : « TOUS LES TESTS PASSENT (817 sur 817) ».
- `./simu match --graine N` deux fois pour N = 1, 42, 43, 2026 : 163b.81b4.efe9, bfca.f943.0f09, 88ba.4d11.0d0e, 9340.c761.6784, identiques entre elles et à `tests/references/empreintes-agents.json`. Factice : `match --graine 42 --moteur factice --scenario essai` : 2bc9.97be.63b1. (`--scenario essai` sans `--graine` est refusé : « Il manque la graine ».)
- Les 56 fichiers de `donnees/situations/` (graine du tableau), deux fois chacun, comparés au tableau de `jeu/LISEZMOI.md` : 56 conformes, 0 écart.
- Programme à moi (`/tmp/verif/calc.py`, supprimé du suivi, hors dépôt), règle R12 pas par pas : 12 m/s : 35,589 m, pas 93 ; 15 m/s : 44,74 m ; passes : 15 m 13,7028 (pas 14), 17 m 14,3672, 20 m 15,3819 (pas 17, 1,69 s), 25 m 17,1272 (pas 20) ; arrivée 9,00 m/s ; 25 m/s : 71,12 m. Tout égale les « Valeurs calculées ».
  Journal S02 : arrêt à 35,59 m, écart maximal au modèle 0,005 m (arrondi). Journal S22 : écart au modèle (départ 15,3819) ≤ 0,005 m sur les 8 pas avant l'interception du pas 9 ; la vitesse d'arrivée à 9 m/s n'est donc pas lisible dans ce journal.
- Journal du match 42 (`/tmp/verif/an.py`, 45 830 trames, 5 062 événements, 48 buts) : voir Constats.
- Mutations sur copie sous /tmp (supprimée) : `ballon.roulement_par_vitesse` 0,17 → 0,20 : 59 tests sur 817 en échec, empreintes 1/42/43/2026 devenues e3b4.0e34.ba30, 4fac.fe65.5e79, b242.c7e2.28b0, 00b5.043f.a049. `hors_terrain.marge` 6 → 8 : 24 en échec, empreintes 6ab6.b7d8.9a11, 5a49.bea2.ee2d, 0a2d.fb61.03d7, 7798.68c8.f2f1. Les tests savent échouer.
- `NODE_PATH=$(npm root -g) node outils/essais-visionneuse/essai-ballon-naturel.js` : « TOUT PASSE », 0 erreur de page.
- Fiche suivie à la lettre (GitHub Desktop omis), pages ouvertes avec Playwright. `./simu nettoyer` : « sorties/ vidé : 327.0 Mo libérés (120 fichiers) ».

## Constats
- Contrôle 1 (existence) : fichiers de la mission présents, rapports de séance présents.
- Contrôle 3 (fonctionne) : conforme sur tout ce qui précède.
- Journal 42 :
  - ballon à plus de 6 m des lignes : 0 anomalie (maximum 6,00 m) ;
  - buts : 48, profondeur maximale 2,00 m, 0 anomalie, ballon `mort` à l'arrêt, |y| ≤ 3,66 ;
  - engagements : 50 remises au centre (48 buts, 2 coups d'envoi), 0 anomalie ;
  - sauts du ballon (déplacement > 2,8 m par pas, soit 28 m/s, vitesse de tir maximale 18 + 10) : 62 aux contrôles ratés (max 4,37 m ; R59 pose le ballon à l'arrêt à `controle.rebond` du joueur : voulu par la spec, mais visible comme un saut de 3 à 4 m) ; 1 à la mi-temps (pas 22173 → 22174, 19,11 m, 22 joueurs déplacés jusqu'à 101 m : voulu, le panneau R96 le couvre) ; en fin de match la hauteur passe de 8,82 à 0 en un pas (position au sol : 1,5 m) ;
  - temps moyens entre ballon mort et remise : touche 7,25 s (30 ; 5,0 à 12,6) ; six mètres 7,79 s (48 ; 5,7 à 16,4) ; engagement après but 13,16 s (48 ; 11,1 à 22,6). La spec chiffre 11,8 s (joueur moyen) et 15,5 s (le plus lent) ; 6 engagements sur 48 dépassent 18 s, jusqu'à 22,6 s : écart à signaler au CTO.
- Fiche, étape par étape : 1, 2, 3, 4 (`00:08` : remise à 8,1 s, exact), 5, 9 : conformes. Étape 4 : l'abord en pointillé et le 6 jaune visibles.
- Doc : `LISEZMOI.md` ligne 92 dit « Trente-six situations » alors qu'il y a 56 fichiers (ancien chiffre).

## À reprendre
1. Fiche, étape 7 : « curseur vers 37:00 » ne montre aucun panneau. La mi-temps est au pas 22173 (36:57) ; le panneau n'existe qu'à ce pas et pendant la pause de 3 s de la lecture ; à 37:00 (pas 22200) il est caché. Attendu : « curseur vers 36:50, puis Lecture ».
2. Fiche, étape 6 : l'engagement (`remise_en_jeu`) est à `00:11` (pas 119) ; `00:12` est la passe qui suit. LISEZMOI dit 00:11.
3. Fiche, dernière ligne : « touche en 8 à 10 s » est faux. Mesuré : 7,25 s en moyenne sur 30 touches du match 42, 7,3 s dans S24 (8,1 s après le début de la situation, sortie à 0,8 s).
4. À regarder par le CTO : engagements jusqu'à 22,6 s ; ballon qui saute aux contrôles ratés.

## Non vérifiable
Le jugement visuel « à l'œil » (étape 8 : freinage, replacement) ; la partie GitHub Desktop ; le Mac. Étape 8 vérifiée par les données (0 anomalie d'engagement, ballon toujours dans le cadre) mais pas à l'œil.
