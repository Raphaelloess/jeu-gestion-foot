# Désignation du défenseur au ballon par l'accès au point de cadrage (R115) : design-tactique

## Tour 1

**(1) Pourquoi la règle d'aujourd'hui laisse passer le cas.** Lu dans la spec et dans `LeDefenseurDesigne.cs` :
- **Le filtre de R75 se lit sur la distance au porteur.** A3, à 13,5 m, n'est pas candidat (le rayon vaut 8 m au cran 3). Le rang de R106 ne fait que départager des candidats : seul A7 l'est, il est dépassé, il est donc repris « faute de mieux ».
- **Le cas (e) attend que le porteur soit à 8 m du central.** Il exige qu'un partenaire non dépassé ait le porteur dans son propre rayon.
- **La grandeur comparée est le temps d'accès au porteur, sur la photo immobile.** Le poursuivant, juste derrière le porteur, paraît rapide. Et la mesure ne voit pas que le porteur s'éloigne de lui et va vers le central.
- **Le central garde son rôle.** A3 couvre (R79), la ligne s'aligne (R77).

**(2) La règle proposée (R115).**
- **Le point à tenir.** K(t) est le point de cadrage de R76, calculé sur le porteur prolongé selon sa vitesse : P + V × t, arrêté aux lignes du terrain.
- **La grandeur comparée.** t_J est le plus petit multiple de 0,1 s tel que la course de J, départ arrêté (durée de R75 et R7), jusqu'à K(t) dure au plus t. On ne compte pas de réaction, et on ne retire pas `controle.rayon`.
- **Les deux rangs.** Rang 1 : la course jusqu'au point de rencontre est au plus égale au rayon de sortie du joueur. Rang 2, faute de mieux : il a le porteur dans son rayon (le test d'aujourd'hui).
- **Le choix.** Le plus petit t, d'abord dans le rang 1 ; à égalité, le désigné en place, puis la plus courte course, puis le plus petit numéro.
- **Le cas (e) relu.** Une nouvelle désignation est faite dès que le désigné n'est pas de rang 1 et qu'un autre joueur l'est. Les cas (a) à (d) et les exclusions de R75 ne changent pas.
- **Le reste.** Le rang « dépassé » et l'écartement du couvreur disparaissent quand R115 est allumée : la course vers le point côté but les rend inutiles, et les garder contredirait la règle. Couverture et alignement restent ceux de R79, R101 et R77 : aucune contradiction possible avec le cas (d).
- **Les sources.** D1 et D4 (fiche 02) : « le plus proche » presse, et le défenseur passé se retourne pour presser de nouveau (« double press »). G1 (fiche 04) : « goal-side », « the nearest defender needs to get across » ; repères 1 et 4 : le point sur la ligne porteur-but, « le plus proche de la ligne ballon-but prend sa place ».
- **Ce qu'aucune source ne dit.** Comment choisir le premier défenseur quand plusieurs peuvent sortir (fiche 05, question 3 : « non trouvé »). R115 est donc une règle de conception, et la question précise est posée à la Recherche (texte dans la spec, fin de la section R115).
- **Le va-et-vient.** Aucune marge n'est ajoutée. La règle reprend les désignations à période fixe, le cas (e) ne peut pas se déclencher à chaque pas, et le désigné en place garde la place à égalité, au pas près. Un échange aller-retour demande donc un vrai changement de direction du porteur. Ce n'est pas une preuve générale : un compteur « allers-retours » surveille ce point.

**(3) Ce qui est écrit dans la spec.**
- R115 avec ses 12 cas limites, après R114.
- Un renvoi sous R75 et un sous R106.
- La situation S63 `milieu-depasse` : milieu dépassé, central non dépassé, avec les variantes `sans-regle`, `arret`, `arret-sans-regle` et `miroir`.
- Les tests de sens 16 à 24.
- Le programme `calculs/designation_cadrage.py`, jamais lancé.

Attendu à la main :
- **S63** : A7 est désigné au pas 1 (rang 2). Au pas 2, A3 est désigné par le cas (e) relu : t = 15 pas, rencontre en (40 ; 0), course de 4,24 m. A7 ne rattrape le point qu'en 76 pas. Sans la règle, A3 ne sort que vers le pas 10.
- **S57** : inchangée (A4 15 pas, A6 16 pas).
- **S62** : A4 est désigné au pas 2 au lieu du pas 4.

**(4) Les empreintes.**
- **Interrupteur propre** proposé : `SansAccesAuPointDeCadrage`. `SansTacleNiDribble` n'est pas étendu : un test qui en a besoin empile les interrupteurs.
- **Inchangées, règle éteinte :**
  - l'interrupteur seul : les empreintes de match des graines 42 et 18 du code d'aujourd'hui (à recopier par le CEO), et toutes les situations ;
  - `SansCompensation` + l'interrupteur : graine 42 `a31f.2919.28da`, graine 18 `e392.8343.3336` ;
  - `SansTacleNiDribble` + ce qu'il empile aujourd'hui + l'interrupteur : `23da.9090.8cd2` et `bb27.28cf.bbce` ;
  - les variantes `s57-sans-compensation` et `s62-sans-compensation` éteignent aussi R115.
- **Changent, règle allumée :** les graines 42 et 18, S62, S63.
- **Peuvent changer, à relancer et à expliquer :** S05, S29, S30, S31, S32, S53, S54, S57, S62 `seul`.

**(5) Les points sans source, numérotés 106 à 111 dans la spec.**
- 106 : un joueur derrière un porteur arrêté peut sortir s'il arrive le premier devant (écart avec la lettre de la phrase de Raphaël).
- 107 : la prévision suppose que le porteur garde sa vitesse.
- 108 : `effort_pressing` devient « jusqu'où le joueur va au-devant » du porteur.
- 109 : la cible du désigné reste celle de R76 ; viser le point de rencontre serait une autre règle.
- 110 : l'interdiction faite au couvreur de reprendre la place est retirée (remplace le point 87).
- 111 : pas de réaction ni de vitesse de départ comptées, pas de contournement du porteur.

**Les compteurs à ajouter** (signaux, jamais cibles) :
- cadreurs dépassés par pas, avec la définition du CEO (`compensation.marge`), en nombre et en part : ils doivent baisser, aucune valeur n'est visée ;
- la même mesure avec « un non-dépassé à 15 m » ;
- les désignations au rang 2 ;
- les relais par le cas (e) relu ;
- les allers-retours ;
- le test de logique 23, qui doit valoir 0.

FAIT : R115 écrite dans la spec (choix par le temps d'accès au point de cadrage, porteur prolongé, deux rangs, cas (e) relu, va-et-vient traité), avec S63, les tests 16 à 24, les compteurs et les points 106 à 111 ; programme de contrôle écrit.
FICHIERS : /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (renvois sous R75 et R106, section R115 avant « K. », ligne S63 du tableau, points 106 à 111) ; /home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/designation_cadrage.py (nouveau) ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-15-designation-cadrage/design-tactique.md.
COMMENT VÉRIFIER : lancer `python3 specs/moteur-de-match/calculs/designation_cadrage.py` depuis la racine du dépôt. On doit lire « RÉSULTAT : aucun écart » ; les lignes À REPORTER donnent le pas du relais sans la règle (S63 `sans-regle` et `arret-sans-regle`) et les pas de pose. Dans la spec, chercher « R115. » et la ligne « S63 ».
À VALIDER PAR RAPHAËL : les points 106 à 111 (surtout le point 106, le joueur derrière un porteur arrêté, et le point 108, le nouveau sens d'`effort_pressing`).
CE QUI RESTE :
- Le programme n'a pas été lancé (je n'ai pas d'outil pour l'exécuter), et les pas « vers 10 » et « vers 18 » sont faits à la main.
- La vitesse que la photo donne à un joueur « déplacé par la situation » est à confirmer par la Technique : sans elle, S62 et S63 ne montrent rien.
- Les empreintes du code d'aujourd'hui sont à recopier par le CEO.
- La question à la Recherche football est à poser.
- Note hors spécialité : la consigne cite la fiche 06 pour la compensation, mais la fiche 06 traite du dribble et du tir de loin ; la compensation est dans les fiches 04 et 05.
