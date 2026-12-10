# qualite-verificateur : vérification du socle (2026-12-10)

Mission : `memoire/missions/2026-12-10-socle.md`. Consigne : `chef-bon-sens.md`, section 1. Rapport rendu, recopié mot pour mot.

VERDICT : CONFORME sous Linux (kit 10.0.115, commit 02eb5b1), avec une retouche de texte. Mac : non vérifiable ici. Tout a été relancé ; rien corrigé.

CRITÈRES
- C1 CONSTATÉ : 266 sur 266, code 0 ; les trois tests exigés existent ; référence faussée : 1 échec nommé (graine 42), code 1.
- C2 CONSTATÉ : graine 42 deux fois `2bc9.97be.63b1` ; graine 43 `174b.5453.2b8d`.
- C3 CONSTATÉ : « OUI » deux fois. Pages 42 et 7 ouvertes hors réseau : bandeau, 11 ronds, 11 carrés, ballon ; Lecture déplace, Pause fige, ×64 accélère ; 0 erreur, 0 « http ». 184 positions comparées au journal : écart nul. Position modifiée : la page suit, et `rejouer` dit « NON », code 1.
- C4 CONSTATÉ : 6 verts ; `hauteur_max` à 3 : ESSAI-6 seule ROUGE ; seuil 1050 devenu 990 : ESSAI-1 ROUGE.
- C5 CONSTATÉ par lecture : une porte, aucun score, aucune règle de football ; Mesures ne reçoit que le journal.
- C6 CONSTATÉ : lot 2001 à 2020, lignes 7 et 42 de `matchs.csv`, `aide` : identiques au rapport tech-outils.
- C7 CONSTATÉ : aucun paquet dans `src/`, trois paquets de test. Kit 10.0.405 : NON VÉRIFIABLE par essai, règle lue seulement.
- C8 CONSTATÉ : cinq erreurs en français, code 1, sans trace.
- R1, R2, R3 CONSTATÉ : chaque test échoue quand je retire la reprise. Moteur saboté : 5 échecs.
- Noms réels : aucun.

ÉCARTS (aucun sur un critère)
1. `jeu/LISEZMOI.md`, manipulation, étape 4 : « trois lignes ont changé » ; j'en compte quatre (`Tests verts sur le total : 5 sur 6`).
2. Moteur inconnu sous `lot` : l'exemple dit `./simu match` (déjà signalé).
3. Dossier `sorties` inutilisable : « ERREUR IMPRÉVUE » puis trace en anglais, code 2.
4. `verifier` n'affiche pas « MOTEUR FACTICE ».
5. `jeu/sorties/` contenait un match 42 à mon arrivée.

```
FAIT : socle vérifié contre les huit critères et les trois reprises ; tests cassés exprès dans une
copie, page ouverte et comparée au journal.
FICHIERS : qualite/rapports/2026-12-10-verification-socle.md ;
memoire/seances/2026-12-10-socle/qualite-verificateur.md
COMMENT VÉRIFIER : lire le rapport ; `./simu verifier` doit finir par « (266 sur 266) ».
À VALIDER PAR RAPHAËL : rien de nouveau.
CE QUI RESTE : Mac, Safari, ouverture automatique, Windows, `simu.cmd`, premier téléchargement des
tests : non vérifiables ici. `/tmp/socle` et `jeu/sorties/` sont vidés.
```
