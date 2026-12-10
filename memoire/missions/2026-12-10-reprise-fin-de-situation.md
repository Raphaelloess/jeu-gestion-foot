# Mission : reprise « fin de situation » (avant la tâche 1.4b)

- **QUI** : `tech-moteur-physique`.
- **QUOI** : reprise 1 du CTO (`memoire/seances/2026-12-10-etape-1-tache-1-4a/chef-cto.md`, section 3) : la fin d'une situation est fermée comme une fin de période, selon `specs/moteur-de-match/01-etapes-1-2.md` (vers la ligne 609). Les empreintes des 27 situations changent une fois.
- **CRITÈRES** : (1) 599 tests ou plus, tous verts ; (2) graine 42 `2bc9.97be.63b1` et lot 6 verts sur 6 inchangés (le moteur factice n'est pas touché) ; (3) pour les 27 situations, ancienne et nouvelle empreinte, et la preuve par programme que seules les lignes finales du journal s'ajoutent ou changent (trames identiques avant la fin) ; (4) `jeu/LISEZMOI.md` à jour ; (5) un test qui échoue si la fermeture disparaît.
- **Ajouts** : corrige aussi le défaut mineur noté par le CTO, `Departager` (`LeBallonJoue.cs`, vers la ligne 610) qui tire dès qu'il voit une égalité même si un autre joueur ou une sortie passe devant ensuite, seulement si cela ne change aucune issue des 27 situations ; sinon décris-le et laisse-le.
- **Rapport** : mot pour mot dans `memoire/seances/2026-12-10-reprise-fin-de-situation/tech-moteur-physique.md`.

## Rapport du CEO (2026-12-10)

Fait. 633 tests sur 633 relancés par le CEO ; graine 42 inchangée ; les nouvelles empreintes de S24, S22, S01, S36 et `immobile` retrouvées. Comparaison faite par le CEO avec l'ancienne version pour S24 et S36 : seules les deux lignes finales (`ballon_mort`, `fin_de_periode`) s'ajoutent et la dernière trame passe le ballon à `mort`, tout le reste est identique. `Departager` corrigé, aucune issue changée. Cinq fichiers de tests touchés hors module, annoncés dans le rapport comme demandé. Le compte de référence passe à 633 tests.
