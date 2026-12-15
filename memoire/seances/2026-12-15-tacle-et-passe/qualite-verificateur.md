# qualite-verificateur : vérification de R114 (tacle sans objet face à une frappe au même pas)

## Tour 1

VERDICT : ACCEPTÉ

Réserves : aucune bloquante. Trois remarques en fin de rapport (aucune n'est un écart à R114).

### Ce que j'ai réellement fait
- Lu R114 et S61 (specs/moteur-de-match/01-etapes-1-2.md, lignes 2103 à 2135 et ligne S61 du tableau, points 101 et 102), puis design-tactique.md et tech-moteur-ia.md.
- `git status` et `git diff` : relu en entier le diff de `jeu/src/Match.Agents.Physique/DuelsAuSol.cs` et de `jeu/src/Match.Agents/MoteurAgents.cs`.
- Lancé `./simu verifier`, `./simu match --graine 42`, `./simu match --graine 18`, et `./simu situation <nom> --graine 1 --sans-ouvrir` pour s55 et les 9 situations s61*. Lu les journaux dans `jeu/sorties/situations/`.
- Relu le `git diff` de tous les tests (hors liste des empreintes déjà citée plus bas).

### Constats
1. Conformité du code à R114 : conforme. DuelsAuSol.cs : un seul ajout de logique, dans `JouerLesDuelsAuSol`, après le contrôle « à portée » (R81) : si le geste est un TACLER et que `gestes[vise]` est un PASSER, CENTRER, DEGAGER ou TIRER accepté, le geste est retiré (`DernierGeste = null`), un compteur est incrémenté, et `continue`. Aucun tirage, aucune ligne, aucun délai R84, aucune élimination, aucune anomalie. Le reste du fichier : commentaire, une fonction `EstUneFrappe`, un compteur (hors journal) : rien qui change le jeu. MoteurAgents.cs : 8 lignes ajoutées, uniquement l'exposition du compteur (2 endroits). Rien d'autre modifié dans ces deux fichiers. Le cas limite 4 (frappe acceptée mais non exécutée) est bien traité comme la spec le propose.
2. Le tacle un pas avant reste un duel : conforme. `s61-avant` : pas 1 `duel` `defenseur_elimine`, pas 2 `passe` recue, B4 « elimine » dans les trames (11 occurrences). `s61-avant-faute` : pas 1 `duel` `faute`, `faute` coup_franc, `ballon_mort`, aucune passe (l'`anomalie_technique` du pas 2 est signalée par la Technique, propre à la situation forcée).
3. Aucun tirage consommé : conforme. `s61` et `s61-sans-tacle` ont la même empreinte `7400.fbca.7c3c`.
4. Les 9 situations, graine 1, donnent ce que la spec dit :
   - s61 `7400.fbca.7c3c` : pas 1 `passe` recue, aucun duel, aucune faute, aucune anomalie, aucun « elimine » dans le journal.
   - s61-centre `49d5.8372.d3a0` : pas 1 `centre`, aucun duel.
   - s61-degagement `dda2.ec37.acc7` : pas 1 `degagement`, aucun duel.
   - s61-tir `0621.8d42.d11a` : pas 1 `tir`, aucun duel.
   - s61-sans-tacle `7400.fbca.7c3c` : identique à s61.
   - s61-conduite `7221.a76e.2462` : pas 1 `duel` `ballon_gagne` (comme avant R114).
   - s61-avant `fd35.8452.069e` et s61-avant-faute `a3b2.bfa5.a79d` : voir point 2.
   - s61-jambes `cd05.f901.139b` : pas 1 `controle` raté de B4 et `passe` contrée par B4 (contact R58 dans ses jambes), aucun duel au pas 1 (duels aux pas 3 : ballon au pied, hors R114, signalé par la Technique).
5. `./simu verifier` : « TOUS LES TESTS PASSENT (1492 sur 1492) », 0 en échec. Conforme à l'attendu.
6. Matchs : graine 42 `a31f.2919.28da`, graine 18 `e392.8343.3336` : conformes.
7. Compteurs de `./simu match` : graine 42 « Tacles sans objet (ballon parti au même pas, R114) : 17 » et « Duels au sol au pas d'une frappe du même porteur : 0, attendu 0. CORRECT » ; graine 18 : 12 et 0, CORRECT. Conforme.
8. Empreintes SansTacleNiDribble (42 `23da.9090.8cd2`, 18 `bb27.28cf.bbce`) : inchangées. Les références (`tests/references/empreintes-avant-tacle.json`, test `TestsDesDuelsAuSol` ligne 693, `TestsDuTacleSansObjet` ligne 265, `TestsDuTacleEtDuDribble`) ne sont pas modifiées (hors diff) et les tests passent.
9. Anciennes situations : une seule ligne d'empreinte change dans les tests, s55 (`790e.eb30.5f07` vers `8390.94a2.f204`). J'ai relancé s55 graine 1 : `8390.94a2.f204`. Cette valeur est celle d'avant la tâche 2.3c (elle figure dans HEAD, `empreintes-avant-tacle.json` ligne 96 et LISEZMOI). Journal de s55 : au pas 25, une `passe` du 10, aucune ligne `duel`, aucune faute : cohérent avec la raison donnée (le tacle du carré 5 au pas même de la passe est maintenant sans objet). Réserve d'honnêteté : je n'ai pas pu observer le compteur pour s55 seule ni rejouer l'ancien code ; la raison est établie par la cohérence (valeur historique exacte retrouvée, aucun duel au pas 25), pas par une trace directe.
10. Tests : aucun affaibli ni supprimé. Changements : listes et nombre de situations (105 vers 114), empreintes des matchs (json, `TestsDeLaDefenseDesTirs`, `TestsDeLaRetoucheDeLAxe` : valeurs recalculées, mêmes assertions), s55 plus 9 nouvelles lignes s61, nettoyage (`TestsDeNettoyer`, un nombre), et le test R84 : sa passe est datée du pas 2 (le défenseur éliminé au pas 1 laisse filer la passe), avec assertions renforcées (pas contrôlé) ; l'ancien cas (tacle et passe au même pas) devient un nouveau test R114 qui vérifie qu'il n'y a ni duel ni anomalie. Le changement de ce test R84 est justifié par R114 et expliqué dans son titre. 63 tests ajoutés (1429 vers 1492).
11. Règles fixes : aucun vrai nom ajouté ; le moteur produit le résultat ; aucun tirage de plus ; rien hors périmètre côté code (CommandeMatch.cs : seulement l'affichage des deux lignes de compteur).

### À reprendre
Rien.

### Remarques (sans effet sur le verdict)
- Les empreintes de situations autres que s55 ne sont pas relancées une à une par moi : elles sont couvertes par le test de fermeture des situations (passé dans les 1492), où seule la ligne s55 a changé.
- Le doute 1 de la Technique (la trame ne montre pas le TACLER sans objet) et le point 102 (pas de ligne de journal `tacle_sans_objet`, compteur seul) restent À VALIDER PAR RAPHAËL / le CTO ; le code suit la proposition de la spec.
- Phrase périmée du LISEZMOI sur le « pas 16 » (déjà fausse avant R114) : signalée par la Technique, non corrigée, hors périmètre.

### Comment Raphaël peut le vérifier
Dans `jeu/` : `./simu match --graine 42` (empreinte `a31f.2919.28da`, 17 tacles sans objet, 0 duel au pas d'une frappe) ; `./simu situation s61 --graine 1` (une passe au pas 1, aucun duel) ; `./simu situation s61-avant --graine 1` (duel puis passe) ; `./simu verifier` (1492 sur 1492).
