# qualite-verificateur : contrôle de 2.0a (rapport rendu, mot pour mot)

VERDICT : ACCEPTÉ AVEC RÉSERVES. Rapport : /home/user/jeu-gestion-foot/qualite/rapports/2026-12-11-etape-2-tache-2-0a.md

J'ai vérifié par des lancements et des lectures.
- **Point 1.** `defense.py` s'est lancé (code 0). Il finit par « RÉSULTAT : aucun écart ». Sa sortie est identique à `defense-sortie.txt` : le diff est vide.
- **Point 4.** J'ai changé `duel_sol.base` et `faute.base` dans une copie hors dépôt (`/tmp/sonde`). La sortie change : 12 écarts, et S29 devient un tacle. Le programme lit donc bien `agents.json`. Il reste seulement des dimensions de terrain et de zones écrites en dur (voir écart 4).
- **Points 2, 3 et 6.** T1 à T13 ont chacun leur réponse sous leur règle. T1 est conforme à ce que le CTO a confirmé. T6 aussi : « TACLER porte A » est écrit comme un cran entier, cran = 3 + 2×A (ligne 735), ce qui est équivalent. La mise en place des quatre situations forcées est complète (positions, tirages imposés, ce qu'on doit voir). R68 (ligne 674) écrit la lecture de `gardien_provisoire.vitesse/acceleration` et ses effets sur S25 et S27.
- **Point 5.** Le bloc « Valeurs calculées par le programme » (lignes 1120 à 1150) recopie fidèlement la sortie.

Écarts, numérotés avec leur ligne dans `specs/moteur-de-match/01-etapes-1-2.md` :
1. **Ligne 1082 (S29, mise en place).** Elle dit « chance estimée 0,65 au plus », alors que le programme donne 0,693. Cette contradiction n'est pas signalée à cet endroit. Seule la phrase générale « font foi » du bloc la couvre.
2. **Ligne 1175 (S29).** Elle dit « 0,35 m du porteur (pas 18) », alors que le programme et le bloc (ligne 1122) disent 0,55 m, pas 17.
3. **Lignes 1156 à 1180.** Plusieurs « à reporter » restent : pas de pose de S30 (b), fourchettes de S31, S32, pas de S34, trame du pas 5 de `s33-force`, pas de `s34-force-surface`. Le bloc donne pourtant ces valeurs. Ce n'est pas contradictoire, mais c'est à nettoyer.
4. **`defense.py`, lignes 448 à 451.** Les valeurs 13,125 ; 26,25 ; 27,2 ; 13,6 sont écrites en dur (grille de zones). Le risque est faible.
5. **S29, point 7.** Le tableau (ligne 887) attend « sans tacler ». La mise en place dit aussi « pas de tacle » : la chance est de 0,693, sous le seuil de 0,70, avec 0,007 de marge. L'attente est claire, mais le constat est fragile. L'auteur propose `tacle` 40 (plus grande chance : 0,633) et renvoie la décision à `design-tactique`.

---
Note du CEO : écarts 1, 2 et 3 corrigés par le CEO dans la spécification (lignes 1082, 1175, et les « à reporter » renvoient au bloc). Écarts 4 et 5 laissés à la relecture du CTO.
