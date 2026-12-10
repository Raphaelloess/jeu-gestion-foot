# design-technique : course du joueur et règles du placement (2026-12-10)

Mission : `memoire/missions/2026-12-10-course-et-regles-du-placement.md`. Rapport rendu au chef, recopié mot pour mot.

**ALERTE : le programme de calcul est écrit, mais jamais lancé** (aucun outil d'exécution dans ma séance). Les valeurs de S01, S10 et S32 sont calculées à la main en suivant ses lignes : provisoires tant que `python3 specs/moteur-de-match/calculs/course.py` n'a pas affiché « RÉSULTAT : aucun écart ».

FAIT : R8 récrite (accélération dégressive, freinage en pas entiers, arrêt net) ; les six points sont dans la spécification ; modèle de données à jour.

Les six points :
1. Accélération : R8, étape 3. a × (1 + 0,25 × (1 − 2 × w / m)) : 5 m/s² à l'arrêt, 3 à pleine vitesse (attributs à 50).
2. Freinage : R7 et R8 (« vitesse d'approche », boucle sans racine, pose exacte) ; point 21 tranché, point 24 ajouté.
3. Valeurs : mise en place de S01 (tableaux avant et après), S03, S10, S32, S34 ; « premier pas joué = pas 1 » : R1. Note du CEO retirée.
4. Cinq curseurs : « Données » et R88. Lus à l'étape 3 dans `relance` et `attaque_placee` ; d'ici là non lus dans les trois rôles.
5. P10 et P14 : fermés (R18, R88) ; bornes de la marge précisées en R18.
6. Motif `impose` (R87) ; jeu effectif sur `tenu` ou `libre` confirmé (R4).

S01 : 7 m/s au pas 18 après 7,30 m (avant : 6,82) ; freinage au pas 46 ; posé au pas 55, vitesse nulle au pas 56, aucun dépassement. Vitesse 90 : posé au pas 51. Départ lancé (7 m/s, cible à 12 m) : pas 22. S10 : pas 30 et 47.

Pour la Technique (demande 18) : `agents.json`, trois ajouts, aucune modification : `deplacement.part_demarrage` 0,25 (part), `deplacement.part_freinage` 1,5 (part), `deplacement.vitesse_arret_net` 1,2 (m/s). Règles changées : R7, R8 (`DeplacerLeJoueur`), motif `impose`. Précisées sans changement de calcul : R1, R4, R18, R88.

FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` ; `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/course.py` (nouveau) ; `/home/user/jeu-gestion-foot/specs/modele-de-donnees.md` ; ce rapport.

COMMENT VÉRIFIER : lancer la commande ci-dessus (chaque valeur : CONFORME ou ÉCART ; le programme fait foi). Lire les deux tableaux de S01.

À VALIDER PAR RAPHAËL :
1. Démarrage un quart plus vif, fin d'accélération un quart plus douce.
2. Freinage une fois et demie plus fort ; arrêt net sous 1,2 m/s.
3. Lancé vers une cible trop proche, le joueur la dépasse (0,74 m), puis revient.

CE QUI RESTE : lancer le programme (Qualité) ; R57, temps d'accès inexact d'un dixième de seconde, et pas du coup d'envoi (`design-tactique`) ; S32 et S34 calculées sous hypothèses ; à vérifier par la Recherche football : temps pour atteindre la vitesse maximale, rapport freinage sur accélération. Mémoire utilisateur : rien utilisé.
