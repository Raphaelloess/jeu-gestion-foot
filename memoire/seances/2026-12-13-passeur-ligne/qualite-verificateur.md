# Vérification : tâche 2.2f, la ligne de passe lue au temps (R37)

VERDICT : ACCEPTÉ, avec une retouche de texte (ligne 5).

1. Refait : `./simu verifier` (dans `jeu/`, dotnet 10.0.116) : 1066 réussis, 0 échec. `./simu match --graine 42` : `9efc.c089.77c1` (40998 pas) ; graine 18 : `03f0.3367.a8b5` (41948 pas, 4974 événements) ; `./simu rejouer --graine 42` : « Identique au journal enregistré : OUI ». Tout correspond au rapport du code.
2. Spec : `python3 specs/moteur-de-match/calculs/passeur_ligne.py` et `defense.py` finissent par « RÉSULTAT : aucun écart ». Les 11 tests de la spec sont dans `TestsDeLaLigneLueAuTemps.cs` (plus un [0]) ; leurs valeurs viennent du programme de la spec. Le comportement visé (repère 3 de la fiche 03) et la marge sans source sont signalés comme tels, au point 45.
3. Aucun test ne vise un nombre : je n'ai trouvé aucune assertion sur les passes coupées ni sur les buts, ni dans le fichier de tests ni dans le diff. Les 251 / 93 / 25 ne sont que le signal annoncé.
4. Règles fixes : rien de hors périmètre (lobées inchangées, test [8]) ; l'ancienne lecture n'existe que pour un test de non-régression (interrupteur hors du fichier de réglages).
5. Écart s20-adversaire : ACCEPTABLE. B4, 1 m devant A7, ne ferme plus la passe en retrait vers A4 (le ballon part dans l'autre sens) : A7 remet en retrait (note 0,0050) au lieu de conduire. C'est du football. Refait à la main : p = 0,95 − 0,072 − 0,15 = 0,728, et 0,0433 × 0,728 − 0,272 × 0,0975 = 0,0050. R49 reste prouvée par la même scène sans A4 (`TestsDuPorteur.cs`, l. 631-645). Écart documenté dans la description de la situation, les tests et la spec (l. 686 et 1593). À retoucher : la ligne 1406 de la spec (tableau des situations) dit encore « il conduit de côté » ; elle contredit la ligne 1593. Le choix reste à confirmer par design-technique.
6. Non refait : le détail du code (relu par chef-cto) et V(D) / Vadv de s20 (valeurs prises dans le test).
7. Pour Raphaël : lancer `cd jeu && ./simu verifier` (attendu : 1066 sur 1066) puis `./simu rejouer --graine 42` (attendu : « Identique … OUI »). Il reste à trancher le point 45 : (a) la marge de 0,3 s, (b) les vrais attributs des adversaires.
