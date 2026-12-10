# Vérification : course du joueur (commit ffb56d0 et suivant)

VERDICT : ACCEPTÉ (trois retouches de texte, aucune dans le moteur)

## Ce que j'ai réellement fait
- `./simu verifier` : 504 sur 504. `match --graine 42` : `2bc9.97be.63b1`. `lot --matchs 1000` : 6 sur 6, anomalies 0.
- `immobile` `c437.e914.5f26`, S02 `2150.96ce.a1a0`, S03 `e3fe.73ad.16b5` : inchangés. S01 `3c74.2552.d38d`, `s01-vitesse-90` `db38.5ca2.5910`, `s01-cible-dehors` `1b13.40f1.d240` : identiques aux deux lancements (`--graine 1 --sans-ouvrir`).
- `python3 specs/moteur-de-match/calculs/course.py` : « RÉSULTAT : aucun écart ».
- Comparaison des 81 trames de S01 et de `s01-vitesse-90` à `course.pas_nouveau` (programme importé) : écart de position max 0,005 m ; écart de vitesse max 0,084 m/s (S01, pas 4) et 0,071 m/s (vitesse 90, pas 20), la vitesse étant lue sur deux positions arrondies au centimètre (le journal n'écrit pas la vitesse). Pose au pas 55 et au pas 51 ; dépassement 0.
- Lu R7, R8 (spécification, lignes 258 à 280) et `PhysiqueDuPas.cs` en entier.
- Copie jetable sous /tmp : `deplacement.part_freinage` à 1,0 : S01 devient `0cff.66c9.4100`, 12 tests sur 504 échouent. Copie supprimée.
- Page S01, `s01-vitesse-90` et graine 42 ouvertes avec Playwright (`chromium.launch()`), lecture cliquée : aucune erreur de page.
- Lu la fiche de test et `jeu/LISEZMOI.md` (section s01) ; `./simu nettoyer` : « sorties/ vidé : 57.8 Mo libérés ».

## Constats
1. Existence : conforme.
2. Complet : les six points sont dans la spécification (R7, R8, point 21). Les deux tests manquants existent dans `jeu/tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs` : `R8_NeDepasseJamaisLaCibleNEnRepartPas` (S01, vitesse 90, départ lancé à 7 m/s cible à 12 m) et `R8_S01_PasParPasCommeCoursePy`.
3. Fonctionne : code conforme à R8, dans l'ordre (limites, vitesse voulue, changement de vitesse, position, R9). `part_demarrage`, `part_freinage`, `vitesse_arret_net` sont lus par `Demander` dans le constructeur, validés, avec `unite` et `mecanisme` dans `agents.json`. L'en-tête du journal liste bien 174 réglages non lus sur 186, aucun `deplacement.` ni `ballon.` lu.
4. Tests : ils savent échouer (12 rouges avec `part_freinage` à 1,0).
5. Page : S01 « Équipe A : 1 joueur, ronds bleus. Équipe B : aucun joueur. Terrain : 40,00 m sur 30,00 m… » sans mention du ballon. Graine 42 : « Équipe A : 11 joueurs, ronds bleus. Équipe B : 11 joueurs, carrés jaunes. Ballon : rond blanc. Terrain : 105,00 m sur 68,00 m… », même forme qu'avant d'après le diff de `visionneuse.js`.
6. Fiche de test et `LISEZMOI.md` : chaque « Tu dois voir » est exact (empreintes, ligne de la page, pose au pas 55 soit `00:05`, 174 sur 186, douze réglages lus). Non fait : « Fetch/Pull » de GitHub Desktop, et ouverture réelle du navigateur par `./simu situation S01 --graine 1` (j'ai utilisé `--sans-ouvrir` puis Playwright).

## À reprendre (retouches de texte, rien de bloquant)
- `specs/moteur-de-match/calculs/course.py`, docstring : « IL N'A DONC JAMAIS ÉTÉ LANCÉ ... tant qu'il n'a pas affiché aucun écart » est périmé, il a été lancé (CEO, puis moi) et affiche « aucun écart ».
- `jeu/donnees/reglages/agents.json`, `deplacement.part_freinage` : l'unité dit « en général entre 0 et 1 » alors que la valeur est 1,5.
- Limite des tests : le test de repères compare 37 pas sur 80 (ceux que le programme affiche) ; `s01-vitesse-90` n'est pas comparée pas à pas à un programme, seulement sa pose (pas 51). Le correctif est possible, pas obligatoire.
- À noter : sur la page S01, les listes des numéros 1 à 11 des deux équipes restent affichées sous les commandes, alors que la ligne annonce 1 joueur (elles viennent de l'en-tête). La fiche ne le mentionne pas : à signaler à Raphaël pour qu'il ne s'en étonne pas.
