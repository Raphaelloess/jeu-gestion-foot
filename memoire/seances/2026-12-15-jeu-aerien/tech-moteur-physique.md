# Tâche 2.4, jeu de tête (R85, R86, R108 à R111) : tech-moteur-physique

Le travail interrompu (b140260) est **gardé** : je l'ai relu, il compile et il donne les mêmes chiffres que `compensation_tete_tir.py`, que j'ai relancé (« aucun écart »). Je n'ai rien jeté. J'ai ajouté les situations, les tests de sens, la correction de `verifier` et le LISEZMOI.

Ce que fait chaque règle (un interrupteur par règle, plus `SansJeuDeTete` qui coupe les quatre) :
- R108 point de tête (`SansPointDeTete`, `point_de_tete`) : quand le ballon est en l'air, on envoie le joueur qui atteint le plus tôt un point de la trajectoire à hauteur de tête. Ce point est gardé d'un pas à l'autre.
- R109 tête sans duel (`SansTeteSansDuel`, `tete_sans_duel`) : un joueur seul à son point fait une ligne `tete` sans ligne `duel`.
- R85 et R86 duel aérien (`SansDuelAerien`, `duel_aerien`) : les règles existaient déjà, elles sont codées pour la première fois. Celui qui gagne remet la balle au sol.
- R110 et R111 dégagement (`SansDegagementDeLaTete`, `degagement_de_la_tete`) : si la tête se fait à 25 m ou moins de son propre but, le joueur dégage ; sinon il remet. Le dégagement est lobé, il fait 15 m et part de la hauteur de la tête.

Résultats :
- `./simu verifier` → `RÉSULTAT : TOUS LES TESTS PASSENT (1635 sur 1635).`
- Règles allumées : graine 42 `8a99.2ff2.31e8` ; graine 18 `2f53.b0d6.98b5`.
- Tout coupé : graine 42 `b318.a678.e3f9` ; graine 18 `8708.c627.e00f`. Les 128 situations sont identiques à main (j'ai rejoué sur un arbre de main : 0 écart).
- Les 99 échecs du départ avaient trois causes. (1) Environ 75 tests de non-régression : j'y ai ajouté `SansJeuDeTete`, sans en affaiblir aucun. (2) Les relevés du match actuel : je les ai mis à jour et l'historique est gardé dans les intitulés. (3) Les comptes : 215 → 216 réglages, 90 → 100 réglages lus par la Physique, 8 → 0 réglages non lus, 8 situations ajoutées.
- Tests de sens 1 à 5 et 8, plus les variantes S35, le hors-jeu avant la tête et la direction R111 : 23 tests au vert. Les tests 7 et 9 existent déjà (S57).

À VALIDER PAR RAPHAËL :
- `duel_aerien.distance_degagement` vaut 15 m. Aucune source : c'est le point 78 de la spec.
- J'ai ajouté un gardien B1 en (103 ; 0) dans s35 et s35-30m. Sans lui, A10 est hors-jeu. À valider par design-tactique.
- S58 utilise la tactique `base-442-rayon-1` (convention « Effectif »). Sans elle, B9 se démarque et il n'y a pas de duel.
- `axe.distance_danger` sert à la fois à R110 et à l'axe. Le mettre à 0 coupe aussi le dégagement.
- Plusieurs points de la spec n'ont pas de source : le choix entre tête et pied, le partenaire visé qui reste envoyé, les départages.

Signalé à l'équipe design (je n'y ai pas touché) :
- La spec, ligne 3251, dit encore « Pas encore dans agents.json ».
- Dans s58-sans-regle, A4 est à 0,34 m dans le moteur contre 0,50 m dans le programme, parce que A5 marque pendant sa réaction.

CE QUI RESTE :
- R112 et le test de sens 6 : c'est le travail de tech-moteur-ia.
- Passer la version à 2 (EtapeDuMoteur) à la fin de 2.4 (plan, ligne 900).
- La tâche 2.5.
