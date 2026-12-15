# Consigne de design-technique : tour 2, refaire les calculs avec la lecture au centième (2026-12-15)

`design-tactique` a corrigé la règle au tour 2 (`design-tactique.md`, « Tour 2 » ; spec sous R38, « Correction du tour 2 » ; point 100 ; lignes S55 et S56) : le retard du défenseur se lit tous les centièmes de seconde sur le mouvement de R12 dans le pas (au lieu des seules fins de pas Q_k, qui donnaient une erreur de 0,2 s sur le test 4 de 2.2f) ; W et C restent sur les Q_k ; J n'est candidat que si C existe. Le CEO avait lancé tes trois programmes : `defense.py` et `retarder_anticiper.py` « aucun écart », `passeur_ligne.py` un écart (test 4, sortie `specs/moteur-de-match/calculs/passeur_ligne-sortie.txt`).

1. Ajoute la lecture au centième dans `passeur_ligne.py` (fermeture, test 4 : attendu f(9 m/s) = 1, f(12 m/s) ≈ 0,63) et dans `retarder_anticiper.py` (retard à la coupe, « C existe »). Garde la règle codée pour comparaison si c'est utile.
2. Reporte les valeurs que cela change : ordres de grandeur, S12, S13 (recale B4 si l'attendu tombe), S55, S56 (places au centimètre à revoir si 0,180 s bouge), `s56-part`, S43, test 4 de R104, et vérifie que `compensation_tete_tir.py` (R113, même f) et `defense.py` restent sans écart (tu ne peux pas lancer de programme : écris-les pour que le CEO les lance ; le CEO te rendra les lignes ÉCART si besoin). Vérifie le test (g) : au millième, l'écart reste sous 0,005 s.
3. Note les valeurs qui sortent des fichiers de situation arrondis au centimètre.

Format du rapport (imposé) : 10 lignes au plus, numérotées : PROGRAMMES, VALEURS CHANGÉES, ÉCARTS ATTENDUS, À FAIRE PAR LA TECHNIQUE, FICHIERS. Écris ton rapport mot pour mot dans `memoire/seances/2026-12-15-passeur-et-s56/design-technique.md` **à la suite**, sous `## Tour 2`.
