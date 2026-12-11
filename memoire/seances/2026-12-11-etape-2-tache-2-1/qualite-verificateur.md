# qualite-verificateur : contrôle de 2.1 (rapport rendu, mot pour mot)

VERDICT : ACCEPTÉ AVEC RÉSERVES. Rapport complet : /home/user/jeu-gestion-foot/qualite/rapports/2026-12-11-etape-2-tache-2-1.md

Ce que j'ai vu fonctionner :
- `./simu verifier` donne 912 sur 912.
- `match --graine 42` donne `bfca.f943.0f09`. Le factice `--scenario essai` donne `2bc9.97be.63b1`.
- 27 situations du `LISEZMOI.md` gardent leur empreinte, dont s08 `a0b8.733a.3fb3`.
- Les points 1 à 5 de la consigne sont faits. Aucun « Ne fais pas » n'est violé dans le code : pas de règle R75 à R86, pas de vitesse du gardien.
- `TACLER` est refusé et compté si `agressivite` est absente, hors de 1 à 5, non entière, ou si les paramètres ne sont pas un objet.
- `duel` et `faute` ont un test d'aller-retour. Leurs champs correspondent à la spécification.
- Les deux fichiers hors plan sont justifiés. Retirer le drapeau `DeplaceParLaSituation` de la Physique change l'empreinte de s08. Avec lui, rien ne change.
- Mutations faites sur une copie dans `/tmp`, supprimée ensuite :
  - agressivité non contrôlée : 3 tests échouent ;
  - drapeau de la Physique retiré : 9 tests échouent, dont s08 ;
  - `victime` faux dans `faute` : le test de la faute échoue.
- Dans le dépôt, `git status` est vide, et `./simu nettoyer` a été lancé.

Réserves :
1. Le commit HEAD contient aussi des retouches de `specs/` : `01-etapes-1-2.md`, `modele-de-donnees.md`, `calculs/`, `.gitignore`, et deux `.pyc` supprimés. Elles ne viennent pas du code de 2.1 et le rapport de l'auteur ne les cite pas. À confirmer comme travail du CEO ou du concepteur.
2. Dans la copie `/tmp`, 3 tests (Scénarios, Seuils) échouent même sans mutation, vraisemblablement à cause du chemin. Je ne l'ai pas vérifié.
3. Trois choix de l'auteur ne sont pas tranchés par la spécification : `sans_erreur` refusé sur un duel forcé, `porteur` et `defenseur` à `null` pour un duel aérien, « éliminé jusqu'au pas » inclusif. À VALIDER PAR RAPHAËL.

Rien de nouveau à mémoriser.

---
Note du CEO : réserve 1, ce sont les retouches de `design-technique` (S29, R57, modèle de données, `chute_lobee.py`), commitées avec 2.1 par le CEO ; rapport dans `memoire/seances/2026-12-11-etape-2-tache-2-0a/design-technique-retouches.md`. Réserve 2 : la copie dans `/tmp` n'avait pas les fichiers de lot à côté ; dans le dépôt, 912 sur 912.
