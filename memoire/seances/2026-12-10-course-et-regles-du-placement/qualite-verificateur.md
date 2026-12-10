VERDICT : ACCEPTÉ, avec trois retouches de texte (rien dans le moteur).

Refait : `./simu verifier` 504 sur 504 ; graine 42 `2bc9.97be.63b1` ; lot 1000, 6 sur 6 ; `immobile`, S02, S03 inchangés ; S01 `3c74.2552.d38d`, `s01-vitesse-90` `db38.5ca2.5910`, `s01-cible-dehors` `1b13.40f1.d240`, chacune identique deux fois. `course.py` : « aucun écart ».

Écarts chiffrés (81 trames comparées, journaux contre `course.py`) : position 0,005 m au plus (l'arrondi du journal) pour S01 et vitesse 90 ; vitesse lue sur deux trames 0,084 m/s (S01) et 0,071 (vitesse 90), sous la tolérance de 0,1. Le journal n'écrit pas la vitesse. S01 posé au pas 55, vitesse 90 au pas 51, aucun dépassement.

Code : `PhysiqueDuPas.cs` suit R7 et R8 dans le même ordre (limites, vitesse voulue, changement de vitesse, position, R9). Les trois réglages sont lus par `Demander`, refusés si absurdes, avec unité et mécanisme. 174 des 186 réglages restent non lus, comme annoncé.

Tests : `part_freinage` à 1,0 change S01 (`0cff.66c9.4100`) et fait échouer 12 tests sur 504. Les deux tests manquants existent (`R8_NeDepasseJamaisLaCibleNEnRepartPas`, `R8_S01_PasParPasCommeCoursePy`). Limite : le test des repères ne couvre que 37 pas sur 80 ; vitesse 90 n'est pas comparée pas à pas.

Page : S01 « Équipe A : 1 joueur, ronds bleus. Équipe B : aucun joueur. » sans ballon, aucune erreur ; graine 42 inchangée.

Erreurs de la fiche et du texte : (1) l'avertissement de `course.py` dit encore « jamais lancé » ; (2) l'unité de `part_freinage` dit « entre 0 et 1 » pour 1,5 ; (3) la fiche ne dit pas que la page de S01 montre encore les listes 1 à 11 des deux équipes. Fiche de test : tout exact (étape 1 de GitHub Desktop non faite, ouverture de page non faite).
