# Vérification : lot 29 (R235 passe sûre, R236 choix du lob), 2026-12-26

VERDICT : OK avec 3 réserves non bloquantes (aucune ne touche au jeu éteint). Rien corrigé.

## Refait
- Graine 42 `6adb.4c65.52ef`, graine 18 `6902.564c.223a` : conformes (éteint).
- candidate-plus8 graine 3 (`rejouer`) : `d482.4442.7ddf` conforme.
- Rejeu annoncé (graine 1, `--a 00:12`, liste + les deux clés) : `4795.6328.29df`, « Identique au journal enregistré : OUI ». Conforme (aussi à la ligne du CSV).
- Tests : TestsDuLot29 14 sur 14 ; avec les trois classes de comptes de réglages : 102 réussis, 0 échec. Compte 316 lu dans `TestsDeLaPhysiqueMinimale` (Assert 316) et le test de données (316). Suite complète non lancée (consigne).
- Chiffres du LISEZMOI : `comparer_lot_29.py csv lot-29.csv` redonne tirs/cadrés/buts/penaltys/corners/passes/part reçue des 4 configurations (18,4/18,8/19,9/18,0 ; buts 1,94/2,25/2,38/1,88 ; penaltys 0,25/0,56/0,56/0,25 ; passes 414/471/420/467 ; 73,4/77,8/72,5/77,4 %) : tous conformes. `lot-29-precision-des-passes.md` : 382/440/436 passes, 72,3/77,1/76,7 %, lobées 26,8/14,6/11,8 % conformes (colonne R236 seule non recoupée ligne à ligne).
- Fiche réelle : j'ai relancé `precision_des_passes_wyscout.py /tmp/wyscout` (données présentes) : cinq championnats, 1 493 587 passes, 84,72 %, avant 75,3 %, latérale 88,5 %, arrière 96,0 %, 15-30 m 88,7 %. Parts 35,7/51,5/12,8 % recalculées. Tout conforme. Le script est versionné dans le commit.
- Pas de `Math.Min`/`Math.Max` dans `LeLot29.cs` ni dans le diff `jeu/src`.
- Module touché hors ligne : liste du LISEZMOI = les fichiers du commit (27 fichiers) ; aucune Physique ni affichage touchés. Vrai.
- `@@TESTS@@` : aucun. 311 -> 316 écrit dans les tests et le LISEZMOI.
- `git status` : propre. `/tmp/simu-tests-*` : 39 dossiers supprimés (les miens), il n'en reste aucun.

## Les deux règles regardées (graine 1, pas 121 = 00:12)
Journal rejoué : le ballon part au sol (hauteur 0,00) le long de la touche, de (12,98 ; 33,45) vers x décroissant. Notes (`match-1.decisions.jsonl`, daté 04:31, écrit par l'auteur, non régénéré par moi) : A9 pressé à 0,18, meilleure note = lob vers A8 (p 0,61, 31,8 m, note 0,057) ; il joue la passe au sol de 9,6 m vers A5 (p 0,86, partenaire à 11 m de tout adversaire).
Naturel ? Oui : un joueur de côté, peu pressé, qui a un partenaire libre à 10 m ne tente pas un lob de 32 m à 61 %. R236 n'y est pour rien (32 m dépasse les 30 m : le lob reste permis) ; c'est R235 qui a joué. Réserve de forme : le LISEZMOI écrit « rond 9 de A » et « passe au sol vers le 5 » : exact.

## Réserves non bloquantes
1. **La fiche `recherche/statistiques/10-wyscout-precision-des-passes.md` n'existe pas** (dernier fichier : 09c). Le LISEZMOI cite le script mais pas de fiche ; les chiffres du réel (84,7 %, 75,3 %, 88,5 %, 96,0 %, 88,7 %) n'ont donc pas de fiche de recherche. Le CEO doit la faire écrire.
2. **`jeu/LISEZMOI.md` ligne 3701 (lot 27) périmée** : « R233 (les corners) : non codée, voir plus haut ». R233 est la pression de construction (lot 28). Attendu : « La piste des corners (ancien R233) : reprise en R234, lot 28 ». Déjà signalée au lot 28, toujours pas corrigée.
3. **Retour d'expérience (étape 6) du lot 29 : absent du LISEZMOI** (aucune mention) : à signaler au CEO.

## Autres constats (non bloquants)
- Mesure sur 8 graines, une configuration : le LISEZMOI le dit et marque les 4 seuils SANS SOURCE en À VALIDER PAR RAPHAËL. Les écarts buts/penaltys (2,25 ; 2,38) sont présentés comme du bruit, sans chiffre visé : honnête.
- Non relancé : le diagnostic par journaux (graines 1 à 8, tables `lot-29-precision-des-passes.md`) ; scripts gardés, donc refaisables.

FAIT : lot 29 relu, empreintes, tests, chiffres, fiche réelle et scène 00:12 refaits. OK.
FICHIERS : memoire/seances/2026-12-26-revue-lot-29/qualite-verificateur.md
COMMENT VÉRIFIER : commande « Pour le regarder » du LISEZMOI (empreinte 4795.6328.29df) ; `python3 -I specs/moteur-de-match/calculs/comparer_lot_29.py csv qualite/balayage/2026-12-23/lot-29.csv`.
CE QUI RESTE : fiche 10 à écrire, ligne 3701 à corriger, retour d'expérience.
