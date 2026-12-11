# qualite-verificateur : contrôle de 2.2a2 (rapport rendu, mot pour mot)

VERDICT : ACCEPTÉ AVEC RÉSERVES. Rapport : /home/user/jeu-gestion-foot/qualite/rapports/2026-12-11-etape-2-tache-2-2a2.md. `git status` est vide (mon rapport mis à part) et `./simu nettoyer` est lancé.

1. **Valeurs visées** : toutes conformes, lues dans les journaux de la graine 1.
   - s29 : 0,55 m au pas 17 et 1,78 m au pas 60, B4 devant le porteur.
   - s29-loin : 9,00 m au pas 30, motif « placement ».
   - s30-pressing-1 : B4 reste en (57 ; 0), motif « cadrage ».
   - s30-coupe : B4 est en (62 ; 0) au pas 14 (-0,07 m au pas 13).
2. **Mutation** : sur une copie hors dépôt, j'ai neutralisé la note « couper ». Le test `S30_Coupe` échoue, avec 11 autres. Les échecs « seuils.md introuvable » viennent de la copie, pas du code.
3. **Trois changements hors rôle** : sans effet de bord. La durée de course déplacée est le même calcul. J'ai comparé les 60 situations avant et après (worktree sur HEAD~2). Seules s14-courte, s14-longue, s22, s24, s26, s27, s27-engagement changent, plus les 4 nouvelles, comme annoncé.
4. **S26** : les 12 premiers événements sont identiques (hors-jeu, ballon mort, passe `hors_jeu`, coup franc, remise au pas 66), donc le constat écrit tient. Mais le motif de T12 (« aucun joueur libre à 8 m, inchangé ») est faux pour la suite : A10 attaque B4 après le pas 110, d'où 20 événements au lieu de 16. T12 est à corriger.
5. **Six `*-pressing-1`** : seuls le nom et `effort_pressing` à 1 les distinguent de leur base. Les empreintes de s05-* et s06-* sont inchangées.
6. **Match 42** : même empreinte au rejeu (`5b0f.ac0e.8649`), 23 buts (B 17, A 6). Au pas 16, B6 cadre le porteur A9 à 7,9 m. Sur 7 991 pas avec un défenseur désigné : aucun doublon dans une équipe, 2 demi-tours, aucun cadrage immobile. Rien d'aberrant.

Réserves :
- R1. Le commit « Fiche de suivi… » (450ed07) contient tout le code ; le commit 2.2a2 ne contient que le rapport. L'historique est trompeur, sans effet sur le code.
- R2. T12 à corriger par `design-technique` : le constat de S26 est inchangé mais la suite change.
- R3. 74 tirs pour 23 buts (31 %), et SOU-C4a passe au rouge : à signaler à `design-equilibrage`.
- R4. Le rapport de l'auteur écrit « le 10 bleu » ; c'est A10 (rond).

---
Note du CEO : R1, erreur du CEO (un `git add -A` fait pendant que le code de 2.2a2 attendait d'être commité). Leçon : commiter le code d'une tâche avant tout autre commit.
