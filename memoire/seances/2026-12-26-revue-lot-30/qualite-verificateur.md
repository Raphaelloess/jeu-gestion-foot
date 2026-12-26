# Vérification : lot 30 (R237 passe de retrait ; R238 et R239 non codées), 2026-12-26

VERDICT : OK avec 4 réserves non bloquantes (aucune ne touche au jeu éteint). Rien corrigé. À ne pas allumer R237 tel quel (voir la remarque).

## Refait
- Graine 42 `6adb.4c65.52ef`, graine 18 `6902.564c.223a` : conformes (éteint). `git status` propre.
- Rejeu annoncé (graine 1, `--a 00:37`, plus10 + R237) : `4c42.f65c.f6a2`. Sans R237 : `709e.8a65.bbd2`, et le journal R237 porte bien « 4c42.f65c.f6a2 » en fin (ligne « Empreinte écrite à la fin du journal enregistré »). Le verdict « Identique OUI » du premier rejeu m'a échappé (sortie coupée par moi) ; le second rejeu prouve les deux empreintes. Scène : le rond 7 de A en (−6,04 ; −4,37) à 00:37 (pas 370) rend au rond 3 (« recue », point visé (−16,9 ; −12,1), 11 m derrière) avec R237 ; sans R237 il passe au rond 6, « contree » par le 9 de B : conforme au LISEZMOI. Naturel : un porteur dont le pari vers l'avant est contré rend le ballon à un partenaire libre derrière lui. Réserve de méthode : mes rejeux ont remplacé `sorties/matchs/match-1.journal*.jsonl` de l'auteur (dossier hors dépôt).
- `candidate-plus10.txt` = copie exacte de `plus9` (`cmp` identique, 32 clés, dont r235 et r236) : écrit au LISEZMOI (lot 30, « Une précision sur la référence ») et dans lot-30-mesures.md. Conforme.
- Tests : TestsDuLot30 6 sur 6 ; avec les trois classes de comptes de réglages et TestsDuMoteurAgents : 94 réussis, 0 échec. 317 lu dans `TestsDeLaPhysiqueMinimale` (Assert 317) et `ValeursDeLaSpecification = 317`. Suite complète non lancée (consigne).
- Chiffres : `comparer_lot_30.py csv lot-30.csv` et `passes lot-30-passes.csv` redonnent tous ceux du LISEZMOI et de lot-30-mesures.md (tirs 21,4/12,6 ; cadrés 7,12/3,62 ; buts 1,81/1,06 ; penaltys 0,31/0,12 ; corners 2,62/1,12 ; fautes 10,3/9,0 ; passes 463/495 ; reçues 76,6/78,6 % ; arrière 3,2/11,4 % ; avant 42,4/35,2 % ; par tiers 0,1-2,8-6,2 / 1,0-11,5-16,6 ; offensif avant 15,3/12,4 % pour 230/157 passes). Calcul direct du CSV poids_risque : passes 463,4 → 293,9 ; reçues 76,6 → 68,6 % ; tirs 21,4 → 17,1 ; buts 1,81 → 1,81 : conforme.
- Les 16 empreintes du CSV (plus10 : 709e.8a65.bbd2 pour la graine 1… ; R237 : 4c42.f65c.f6a2 pour la 1) sont celles du LISEZMOI.
- Pas de `Math.Min`/`Math.Max` dans `LeLot30.cs` ni `InterrupteursDuLot30.cs`. `@@TESTS@@` : aucun. Module touché hors ligne : le commit (28 fichiers) = Décision, État, `MoteurAgents.cs`, noms/valeurs de réglages, Balayage, tests, programmes `specs/…/calculs` ; aucune Physique ni affichage : vrai.
- `/tmp/simu-tests-*` : 56 dossiers créés par mes tests, supprimés ; il n'en reste aucun.

## Diagnostic « R238 et R239 non codées, aucun défaut mesuré »
- R239 : justifié (R57 existe déjà ; données réelles sans point d'interception ; le choix attendre/attaquer est de la Physique, signalé).
- R238 : **partiellement justifié, mal formulé.** Le tableau du LISEZMOI dit « le rapport gain/coût suit celui du réel zone par zone (0,04/0,05 ; 0,37/0,25 ; 1,13/1,10 ; 3,1/4,8) » : la 5e zone (80 à 100 %) est omise de la phrase, alors qu'elle est dans le tableau : moteur 7,59, réel 75,75 (dix fois plus). Dans le tiers offensif le moteur charge donc dix fois trop la perte (Qadv 0,0058 contre 0,0004 réel, Q 0,0438 contre 0,0303) ; c'est la zone où R237 fait tomber les passes vers l'avant. Et l'expérience `poids_risque` 1 → 2 est un levier global (toutes zones), pas un test d'un coût réduit en zone 80-100. « Aucun défaut mesuré » est donc faux pour la zone 80-100 (et 3,1/4,8 en 60-80) ; vrai ailleurs. Le « le coût d'une perte, lui, est celui du réel » dans l'en-tête de `LeLot30.cs` a le même défaut.

## Remarque jugée : tirs 21,4 → 12,6, buts 1,81 → 1,06
Cause confirmée par les chiffres : les passes vers l'avant du tiers offensif tombent de 230 à 157 (huit matchs) ; leur part passe de 15,3 à 12,4 % (réel 20,5 %). Mélange : (a) voulu, le comportement « sous pression, passe en retrait » et les tirs 12,6 entrent dans la fourchette réelle 11,5-14 (la référence, 21,4, était trop haute) ; (b) défaut de portée : R237 n'est limitée à aucun tiers, éloigne la part vers l'avant du réel dans le tiers offensif, fait passer les buts sous le réel (1,06 pour 1,3) et les corners à 1,12 pour ~5. Je le classe défaut de portée, à signaler (le LISEZMOI le signale déjà, point 3 des « À VALIDER » et « Ce que disent ces chiffres » n° 3) ; ni bloquant (éteinte) ni à ignorer : ne pas allumer sans variante sans tiers offensif, mesurée sur 16 graines.

## Réserves non bloquantes
1. LISEZMOI, lot 30, « suit celui du réel zone par zone » : citer aussi la 5e zone (7,59 contre 75,75) et retirer « aucun défaut mesuré » pour R238, ou le restreindre aux zones 0 à 60 % ; même correction dans l'en-tête du lot 30 (« la mesure ne les justifie pas ») et dans `LeLot30.cs`.
2. `candidate-plus11.txt` (= plus10 + r237) est dans le commit mais n'est cité ni au LISEZMOI ni dans lot-30-mesures.md : le citer.
3. Retour d'expérience (étape 6) du lot 30 : absent du LISEZMOI ; à signaler au CEO.
4. Écart d'écriture : « passes du balayage 463 → 294 » (poids 2) comparé à la ligne R237 « 495 » : même définition (centres compris) : sans conséquence.

FAIT : lot 30 relu : empreintes, rejeu (deux sens), tests, chiffres, diagnostic. OK, avec réserves.
FICHIERS : memoire/seances/2026-12-26-revue-lot-30/qualite-verificateur.md
COMMENT VÉRIFIER : commande « Pour le regarder » du LISEZMOI ; `python3 -I specs/moteur-de-match/calculs/comparer_lot_30.py csv qualite/balayage/2026-12-23/lot-30.csv`.
CE QUI RESTE : réserves 1 à 3 ; variante de R237 sans tiers offensif (design-equilibrage, 16 graines).
