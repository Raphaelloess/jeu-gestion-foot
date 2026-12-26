# Vérification : lot 28 (R233 pression de construction, R234 ailier jusqu'à la ligne), 2026-12-26

VERDICT : OK (aucune réserve bloquante ; 3 réserves non bloquantes, aucune ne touche au jeu éteint). Rien corrigé.

## Ce que j'ai refait
- `./simu match --graine 42` : `6adb.4c65.52ef` ; `--graine 18` : `6902.564c.223a`. Conformes (éteint).
- Référence candidate-plus8 (`L=$(tr -d '\n' < …)`), `rejouer --graine 3` : `d482.4442.7ddf`. Conforme. Les graines 1 et 7 : l'empreinte de la graine 1 (`43d8.8202.764d`) est celle de `lot-28.csv` ; la 7 non relancée.
- Tests : `TestsDuLot28` 9 sur 9 ; avec `TestsDeLaPhysiqueMinimale`, `TestsDesDonneesDuMoteurAgents`, `TestsDuMoteurAgents` : 97 réussis, 0 échec (compte 311 vrai : le test de données dit 311). Suite complète non lancée (consigne).
- Chiffres du tableau recalculés depuis `qualite/balayage/2026-12-23/lot-28.csv` (32 lignes, 4 configurations x 8 graines, /2 par équipe) : corners 1,75 / 2,19 / 1,88 / 1,44 ; centres du jeu 17,3 / 16,8 / 15,8 / 15,1 ; centres reçus 47/277 (17,0 %), 60/268, 55/253, 57/242 ; tirs 18,4 / 20,1 / 18,9 / 18,8 ; buts 1,94 / 1,88 / 1,75 / 1,88 ; penaltys 0,25 / 0,50 / 0,12 / 0,44 ; passes 414 (73,4 %) / 418 (73,2 %) / 408 (71,7 %) / 407 (72,6 %) ; réceptions sous pression 30,5 % / 31,9 % (Wilson [30,6 ; 33,2] relu juste) / 29,9 % / 32,0 %. Tous conformes au LISEZMOI.
- `git show HEAD -- jeu/src` : aucun `Math.Min`/`Math.Max` ajouté (le code utilise `Maths.Borner`). Les nombres en dur (`/ 2.0`, `/ 3.0`, 0, 1) sont structurels (moitié, tiers) ; les deux seuils (`marge_temps`, `debordement.zone`) sont dans `agents.json` avec leur « SANS SOURCE ».
- Textes périmés : un seul `@@TESTS@@` n'existe plus dans le LISEZMOI (grep : aucun). La phrase du lot 27 est bien corrigée (ligne 3638 : « le numéro R233 a été repris le 2026-12-26 par le lot 28 … R234 ») ; compte 309 → 311 écrit aux bons endroits (ligne 3785, titre du test de données).
- Module touché hors ligne : la liste « Modules touchés hors de la Décision » correspond aux 21 fichiers du commit (État, `MoteurAgents`, `NomsDesReglages`, `agents.json`, Commande/Balayage x4, tests, plus 3 fichiers Décision). Aucun fichier de Physique ni d'affichage touché : vrai. Les deux scripts `specs/…/calculs/` sont cités dans le texte.
- `git status` : propre, sauf `specs/moteur-de-match/calculs/precision_des_passes_wyscout.py` non suivi (pas du lot 28, pas à moi).
- `/tmp/simu-tests-*` : 34 dossiers récents supprimés (mes tests ; il n'en reste aucun).

## La règle R234 regardée (graine 1, 34:05, commande du LISEZMOI, `Empreinte : 4509.2aba.77ce`, identique, 2 min de calcul)
Journal relu (x = longueur, ±52,5 = ligne de but ; y = largeur, ±34 = touche) :
- 34:12,2 B6 reçoit en (38,6 ; -25,6) : 13,9 m de la ligne de but, 8,4 m de la touche, A5 à 6 m. Conforme au LISEZMOI (« 14 m »).
- Conduite de 5,6 m en 1 s (vitesse de course normale, le ballon reste au pied), puis centre lobé à 34:13,4 de (44,8 ; -24,9) : **7,7 m de la ligne** (conforme). Le joueur n'atteint PAS la ligne de fond : il reste à 9 m de la touche, il centre depuis la zone.
- Le centre vise (43,3 ; 2,25) mais arrive en (41,5 ; 17,2) : **15 m derrière sa cible**, 42 m en travers du terrain ; il traverse la surface à 0,5 – 3,6 m de haut sans que personne ne le touche, et A6 le prend côté poteau opposé (`issue: contree`).
- Jugement : la course (reçoit, avance de 6 m le long de la touche, lève la tête, centre) ressemble à du vrai football, un ailier qui centre depuis le bord de la surface, 7,7 m de la ligne. Le centre, lui, est trop long et sans attaquant à l'arrivée : ça sonne faux (à `qualite-realisme`, non bloquant). Ce n'est pas « jusqu'à la ligne de fond puis centre » comme le titre le laisse entendre : c'est « un peu plus loin qu'avant ». Le LISEZMOI le dit lui-même (centres partis à 24,2 m au lieu de 27,9 m ; 9 sur 106 à moins de 10 m).
- Non vérifié : « dans la référence il centre de loin » (non relancé).

## Le résultat négatif est-il bien présenté ?
Oui. Titre : « aucune des deux n'est un levier » ; point 1 « R233 n'est pas un levier » (intervalles qui se recouvrent) et cause marquée « non établi, hypothèse non vérifiée » ; point 2 « R234 fait ce qu'on lui demande, un peu » et dit que les corners « ne suivent pas : bruit de huit graines » ; point 4 liste les écarts qui restent (corners 1,4 à 2,2 pour 5, buts 1,9 pour 1,3…) et « aucun chiffre n'a été visé ». Aucun chiffre annoncé que le CSV ne tient pas. Le seuil de 10 m est dit « pas une mesure » et marqué À VALIDER PAR RAPHAËL.

## Réserves non bloquantes
1. `jeu/LISEZMOI.md` ligne 3701 (lot 27, « Ce qui n'est pas fait ») : « R233 (les corners) : non codée, voir plus haut » : le numéro R233 est maintenant la pression de construction. Attendu : « La piste des corners (ancien R233) : reprise en R234, lot 28 ».
2. Le diagnostic de départ (147 centres, 4 à moins de 10 m ; tableau de pression par tiers ; 106 / 24,2 m / 9 du contrôle) vient de journaux sous `jeu/sorties/` (ignorés par git) : je n'ai pu relire que `lot-28.csv`. Les scripts `pression_de_construction.py` et `comparer_lot_28.py` sont gardés, donc refaisables ; je ne l'ai pas refait (4 matchs de 2 min x plusieurs). Attendu : une phrase « chiffres refaits par le script X, journaux non gardés ».
3. Le centre de 34:13 retombe 15 m derrière sa cible (voir ci-dessus) : à confier à `qualite-realisme`.

## Autre constat hors périmètre
- Le LISEZMOI du lot 28 ne mentionne pas le retour d'expérience (étape 6) : à signaler au CEO s'il manque pour ce lot.

## À valider par Raphaël
- `debordement.zone` = 10 m (principe de la consigne, pas de source chiffrée) ; `marge_temps` = 10 pas (SANS SOURCE). Garder les deux règles éteintes, vu qu'aucune ne ferme les écarts ?

FAIT : lot 28 relu, empreintes, tests, chiffres refaits, scène R234 regardée. VERDICT OK.
FICHIERS : memoire/seances/2026-12-26-revue-lot-28/qualite-verificateur.md
COMMENT VÉRIFIER : les commandes ci-dessus ; la scène : commande « Pour le regarder » du LISEZMOI, puis lire les événements du journal 34:12 à 34:20.
CE QUI RESTE : graine 7, « référence centre de loin », journaux des diagnostics.
