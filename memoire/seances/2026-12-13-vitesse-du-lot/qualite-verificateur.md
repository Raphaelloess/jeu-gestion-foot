# Vérification : P14, vitesse du lot (tech-performance)

VERDICT : ACCEPTÉ (une réserve mineure, hors comportement)

## Ce que j'ai réellement fait
- `./simu verifier` dans jeu/ : 1161 sur 1161 verts, 0 échec (1 min 12 s).
- `./simu match --graine 42` : empreinte `5bb6.6063.391a`, 2,7 s. Graine 18 : `a665.fcd6.6545`.
- `./simu lot --matchs 4` APRÈS : 22,9 s (ligne « 22 s, sur 4 cœurs »).
- Référence AVANT : HEAD extrait par `git archive` dans /tmp/avant (rien touché dans le dépôt, aucun worktree), plus `specs/` pour le fichier des seuils. `./simu lot --matchs 4` : 1 min 46 s. Graine 42 : même empreinte.
- `diff` des 4 fichiers du lot (matchs.csv, paquets.csv, tableau.txt, compteurs-course-au-ballon.txt) avant/après : aucune différence.
- Empreintes des graines 5, 9 et 12 avant/après : identiques (0fd9.2c16.8272, bd03.1af9.ed92, bb8b.910e.eeaa).
- Relu tout le `git diff` des 6 fichiers de src, le nouveau test et la section ajoutée à technique/performance.md.

## Constats
1. Existence : tous les fichiers annoncés sont là et complets.
2. Complétude : mesure commit par commit, correction, temps avant/après, empreintes, nombre de tests : tout est fourni.
3. Fonctionnement : tous les chiffres du rapport se retrouvent (1161 ; empreintes ; 1 min 46 contre 23 s ; 4,4 contre 2,7 s).
4. Aucun changement de comportement : aucun appel au tirage au hasard touché, même ordre de parcours des joueurs et des candidats. Les opérations flottantes sont gardées dans le même ordre (PasDeLaCopie recopie R8 puis R9). `sqrt(x*x) = x` et la comparaison des carrés ne servent qu'à sauter des racines inutiles. Cosinus et sinus sont précalculés avec la même expression. Les raccourcis (portée resserrée, arrêt en cours de course) ne font que renvoyer plus tôt le résultat « faux » ou « jamais », et l'équivalence est testée sur 6 000 cas.
5. Règles fixes : aucun nom réel ajouté, aucun hors-périmètre. Aucune empreinte modifiée.
6. Vérifiable par Raphaël : les commandes indiquées donnent bien ce qui est annoncé.

## À reprendre
Rien d'obligatoire. Réserves :
- Les temps ont été mesurés sur 4 cœurs Linux, pas sur le Mac de Raphaël (à refaire avec `time ./simu lot --matchs 100`, le développeur le dit).
- Je n'ai pas rejoué les 104 matchs ni le test P14 en cassant le code : j'ai vérifié 4 lots et 3 graines de plus, tous identiques.
- Le code de DeplacerLeJoueur est maintenant dupliqué dans PasDeLaCopie : toute retouche future de R8/R9 doit être reportée aux deux endroits (le test P14 protège contre l'oubli).
