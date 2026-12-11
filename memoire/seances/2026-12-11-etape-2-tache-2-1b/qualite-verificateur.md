# qualite-verificateur : contrôle de 2.1b (rapport rendu, mot pour mot)

VERDICT : ACCEPTÉ AVEC RÉSERVES
Rapport : /home/user/jeu-gestion-foot/qualite/rapports/2026-12-11-etape-2-tache-2-1b.md

1. Code. Seul `PhysiqueDuPas.cs` change. La branche `EstGardien` prend les réglages, et la formule des joueurs de champ est intacte. J'ai lancé s02 et s20, en plus de s24, s11 et s41. Les empreintes sont identiques avant et après.
2. R51. La modification est conforme à R68 (« tous ses déplacements ») et à R51 (vitesse divisée par la vitesse maximale). La spécification ne nomme pourtant pas la part de course du gardien. Effet voulu, mais à confirmer par le CTO. Non bloquant.
3. S25 et S27, lus dans le journal de la graine 1. S25 : sortie au pas 8, remise au pas 96. S27 : but au pas 4, coup d'envoi du ballon au pas 59 (5,5 s). Cela correspond à la section 8 de `defense-sortie.txt`. Je n'ai pas relu à part l'instant exact du ramassage (3,2 s et 1,5 s).
4. Écart 11,5 s contre 11,0 s. Il existait avant 2.1b : dans `s27-engagement`, le coup d'envoi est au pas 119 avant comme après. J'ai utilisé un worktree sur HEAD~1, supprimé ensuite.
5. Mutation. Sur une copie hors dépôt, j'ai fait relire ses attributs au gardien. 54 tests échouent, dont les `R68_*` (attributs, réglages, S25, S27, R57). Le test existe et échoue vraiment.
6. LISEZMOI. Le coup d'envoi par le 7, la mi-temps au pas 23372, les 925 tests, l'empreinte `0af8.d87c.2597` et les 46161 pas sont justes (match 42 relancé). Je n'ai pas recontrôlé le score 27 à 28.

Réserves :
- Sous R68, la spécification dit encore « écart connu ».
- R57 lit encore `anticipation` pour le gardien. L'auteur l'a signalé lui-même.
- Dans la copie mutée, une partie des 54 échecs vient d'un fichier de seuils absent de l'archive. Ces échecs n'ont pas de lien avec la mutation.

`./simu nettoyer` est lancé et `git status` est vide, sauf le rapport.
