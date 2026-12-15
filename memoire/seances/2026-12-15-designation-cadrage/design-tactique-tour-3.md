# design-tactique : R115, S64 qui ne reproduisait pas le va-et-vient

## Tour 3

**Pourquoi 0 sur 30.** Le programme modélise bien le freinage. C'est S64 qui était mal construite : elle ne posait que la moitié du cas B4/B3.
- A4 devient bien de rang 1 « départ arrêté » au pas 6 (cas (e)), puis le perd vers les pas 10 à 13. Calcul à la main : à 6 m de côté, sa course passe d'environ 6 m (écart de 10 m en u) à plus de 8 m (écart de 5 m).
- Mais personne ne peut reprendre la sortie. A3 part de derrière le ballon : il chasse un point qui fuit à 5,5 m/s, donc il n'est jamais de rang 1. Devenu couvreur, il remonte vers le milieu des postes (55 ; 2) et (u0 + 12 ; v0), et sort vite du rayon du porteur. A4 garde la sortie ou on passe à « personne ». La suite A3, A4, A4 ne fait pas d'aller-retour.
- Dans le match de la Qualité, B3 avait encore le porteur dans son rayon au pas 14348 (rang 2, course 18,9 m) : il suivait le jeu.

**Correction, avec sa raison de football.** Le milieu dépassé se replie entre le ballon et son but : son poste visé passe à (38 ; 2) au lieu de remonter vers (55 ; 2). C'est le comportement observé de B3. Aucune règle du programme n'est changée.
- La grille de A4 est élargie de u0 = 33 à u0 = 29 (42 mises en place). Les valeurs u0 = 29 et 31 donnent l'écart de 10 à 14 m où le rang 1 « départ arrêté » apparaît puis se perd.
- S64 du tour 2 (sans repli) est rejouée en témoin.
- Une trace pas par pas est imprimée pour la mise en place retenue, ou pour (33 ; 6) si rien n'est trouvé. Le relevé ajouté à `jouer_r115` ne change aucune scène.

**Test minimal, si la scène reste muette : test de sens 31.** Deux photos, sans scène. Le porteur est constant. J remonte à 4,4 m/s. À la photo 2, J a fait exactement le premier pas de sa copie lancée.
- Règle du 15 : au moins une position perd le rang 1, alors que rien n'a changé.
- Retouche : aucune. Le trajet restant ne fait que baisser (même point M, un pas de moins).
- Le test prouve le défaut 1 et sa correction sans dépendre de S64.

**Risque que je signale (non vérifié).** Le désigné court vers K calculé sur la position du porteur à l'instant, pas vers son point de rencontre M. Sous la retouche, A4 peut donc s'écarter de sa copie, perdre le rang 1, et rendre la sortie à A3, qui la reprend au rang 2. Si le test 29 sort en ÉCART, c'est probablement cette cause (défaut 3 bis, compteur (i)) ; ce ne serait pas une erreur de la scène. Je ne choisis pas la mise en place pour l'éviter.

FAIT : diagnostic (S64 sans repreneur possible : A3 quittait le rayon) ; S64 corrigée par le repli du milieu, grille élargie à 42, témoin et trace ; test 31 ajouté.
Spec mise à jour : ligne S64 et test 31. La mise en place retenue reste à recopier après le lancement.
FICHIERS : specs/moteur-de-match/calculs/designation_cadrage.py ; specs/moteur-de-match/01-etapes-1-2.md (ligne S64, test 31) ; ce fichier.
COMMENT VÉRIFIER : lancer `python3 specs/moteur-de-match/calculs/designation_cadrage.py` depuis la racine (deux à quatre minutes). Les parties 1 à 4 restent inchangées. Dans la partie 5, on doit voir :
- « test 31 : règle du 15 … » CONFORME, et « retouche (1) … 0 » CONFORME ;
- « S64 : la règle du 15 reproduit le va-et-vient » CONFORME ;
- « S64, test de sens 29 » à 0.
Recopier « S64, mise en place retenue » dans la ligne S64 de la spec.
À VALIDER PAR RAPHAËL : le repli du milieu dépassé vers (38 ; 2) est ma lecture du cas de la Qualité, sans source de la Recherche football.
CE QUI RESTE : rien n'est lancé (je n'ai pas Bash). Si le test 29 sort en ÉCART, rendre la TRACE : la cause « K courant au lieu de M » devra être tranchée (point 114 ou nouveau point). Le texte « à la main » du test 29 est à revoir après le lancement. Pas de commit. Mémoire utilisateur : non utilisée.
