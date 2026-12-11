**À FAIRE D'ABORD : je n'ai pas pu lancer le programme.** Commande, depuis la racine : `python3 specs/moteur-de-match/calculs/ballon.py`. Attendu : « RÉSULTAT : aucun écart », puis le bloc « VALEURS À REPORTER ». Tous mes nombres sont des estimations à la main.

FAIT : spécification reprise, codable. R12, R52, R67 récrites ; R5, R9, R11, R50, R63, R64, R66 précisées ; R91 à R96 nouvelles.

VALEURS : `ballon.frottement` retiré ; `ballon.roulement_base` 0,4, `ballon.roulement_par_vitesse` 0,17, `ballon.air` 0,009 ; `passe.vitesse_arrivee` 12 → 9 ; `hors_terrain.marge` 6 m, `hors_terrain.profondeur_filet` 2 m ; `engagement.rayon_rond` 9,15 m. 191 valeurs.

SITUATIONS QUI CHANGENT : S02 (36 m au lieu de 48), S03, S11, S22 (interception peut-être perdue : à confirmer), S23, S24, S25, S26, S27, exemple 1. Inchangés : S16, S17, S42, exemple 2 (le vol du tir n'est pas touché). Toutes les empreintes changent.

CODE : roulement pas par pas ; frappe par recherche en trente tours ; ballon mort qui roule jusqu'à la limite ou au filet, sans toucher personne ; tireur qui sort, ramasse, porte, pose ; renvoi du gardien après un but ; coup d'envoi conditionné ; la Décision lit le lieu de la remise, plus la position du ballon. Des tests rougiront (S02, ballon mort immobile).
VISIONNEUSE : dessiner 6 m d'abords et les filets ; panneau « Mi-temps » sans glissement.

FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md`, `/home/user/jeu-gestion-foot/specs/modele-de-donnees.md`, `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/ballon.py`.

À VALIDER PAR RAPHAËL (points 30 à 35) :
- le ballon freine fort quand il va vite, doucement à la fin ; pas d'air sur les ballons en l'air pour l'instant ;
- la passe arrive à 9 m/s au lieu de 12 ;
- le ballon sorti s'arrête au plus à 6 m ; filet de 2 m ;
- le tireur va chercher le ballon (touche : 8 à 10 s au lieu de 5) ; après un but, le gardien le renvoie au centre ;
- engagement quand chacun est dans son camp, replacement au trot : 12 à 18 s après le but ;
- mi-temps : un panneau.

CE QUI RESTE : reporter les valeurs du programme ; S22 à replacer par `design-tactique` ; sauts de 1 à 3 m après arrêt du gardien, contre ou contrôle raté, hors mission.
