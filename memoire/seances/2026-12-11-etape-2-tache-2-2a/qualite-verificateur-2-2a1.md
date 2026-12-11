# qualite-verificateur : contrôle de 2.2a1 (rapport rendu, mot pour mot)

VERDICT : ACCEPTÉ AVEC RÉSERVES. Rapport : /home/user/jeu-gestion-foot/qualite/rapports/2026-12-11-etape-2-tache-2-2a1.md

1. Consigne conforme. `IDecision` n'a pas changé. Rien dans `specs/` ni `technique/`. `Preparer` n'est pas appelé quand `_decision` est fournie.
2. `designationsDEssai` vaut `null` par défaut. Seul `Moteurs.cs:25` construit le moteur, sans ce paramètre. Il est donc sans effet hors tests.
3. Mutations faites sur une copie dans /tmp/mut. Sans l'écriture, 5 tests sur 6 échouent. Sans l'effacement à l'ouverture de période, 1 échoue : celui de la seconde période.
4. `./simu verifier` donne 942 sur 942, et il reste 0 dossier `simu-tests-*`. Réserve A : le motif `simu-tests-*` est trop large. Un dossier factice que j'avais créé à ce nom a été supprimé. Un second `verifier` lancé en parallèle effacerait les copies du premier. Je l'ai déduit du code, je ne l'ai pas lancé. Il vaudrait mieux un préfixe propre au jeu, ou ne retirer que les dossiers anciens.
5. Réserve B : le ménage de `Depot.cs` repose sur `ProcessExit`. Cet événement ne se déclenche pas si le processus de test est tué ou plante. C'est l'explication probable, je ne l'ai pas vérifiée.

`git status` est vide et `./simu nettoyer` est passé. Seul mon rapport est ajouté.

---
Note du CEO : réserve A acceptée en l'état (le préfixe `simu-tests-` n'est utilisé que par ce jeu ; deux `verifier` en même temps ne se font pas). À reprendre par `tech-outils` si un jour on lance des vérifications en parallèle.
