FAIT : la spécification du lot 2 (déclenchement de la pression) est écrite. Elle a quatre règles, une par question de Raphaël : R119 (un défenseur de la ligne ne sort que s'il est couvert), R120 (le sortant se pose sur la passe la plus dangereuse, et R115 mesure sur ce point), R121 (le couvreur est le premier arrivé derrière le sortant, dans sa ligne) et R122 (la ligne se partage les attaquants, sans doublon). Chaque règle a sa source, son interrupteur et ses cas limites. Il y a cinq scènes, S71 à S75, dont l'exemple de Raphaël (S75). La spec ne sera codée qu'après son regard sur le lot 1.
Un seul nom nouveau : `sortie.angle_max` (45°, sans source). Valeurs réemployées : `axe.distance_couverture`, `marquage.*`, `defense.distance_cadrage`. Dix points sans source sont numérotés.
Point important : R115, déjà allumée, choisit déjà « le premier arrivé au point côté but », au temps. Le signal du diagnostic (« 29 % des sortants à plus de 3 m du mieux placé ») est mesuré en mètres, porteur immobile. Une partie peut donc être voulue (porteur qui court vers le sortant). Il faut rejouer les exemples et remesurer avec la mesure de R115 avant de coder (section 8).
Hors lot, dit tel quel : la zone de danger (l'exemple 4 du diagnostic, pas 696, n'est pas visé), sortir pendant le vol du ballon, la montée de la ligne derrière le sortant, le rang 2 de R115.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/03-cycle-2-6-lot-2-declenchement-de-la-pression.md (créé)
- /home/user/jeu-gestion-foot/specs/moteur-de-match/02-cycle-2-6-lot-1-fermeture-des-lignes.md : renvoi vers le lot 2 dans « Hors périmètre »
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md : un renvoi daté avant celui du 2026-12-13, sous R79

COMMENT VÉRIFIER : lire « En bref, pour Raphaël » (un tableau, une ligne par question), puis la section 6. S75 montre le défaut : lot 1 seul, R79 fait couvrir le milieu A6, qui lâche B10 entre les lignes. Lot 2 allumé, A4 couvre dans la ligne et A6 ferme la passe vers B10. Une fois le lot codé, `./simu match --graine 42` et `--graine 18`, lot 2 éteint, doivent rendre `6adb.4c65.52ef` et `6902.564c.223a`.

À VALIDER PAR RAPHAËL (points A à H de la spec) :
A. Sans couverture, le central tient la ligne. L'autre choix est de le faire tenir à distance.
B. Le coût de cette règle : un porteur peut rester plus longtemps sans sortant (compteur b).
C. L'angle ferme la passe la plus dangereuse, au lieu d'orienter le porteur vers la touche.
D. Le couvreur est pris dans la même ligne que le sortant.
E. Sortir pendant le vol du ballon : renvoyé à un lot suivant.
F. Plus de « plus proche » dans la ligne : le premier arrivé, au temps.
G. Le lot est codé éteint par défaut.
H. L'ordre de travail : le lot 1 à l'œil, puis la remesure, puis le programme, puis le code.

CE QUI RESTE :
- Les nombres de S71 à S74 sont calculés à la main, au premier pas. S75 et les variantes qui dépendent du passeur (S72 `sans-regle` et `deux-menaces`, S75) doivent être confirmées par `calculs/declenchement_pression.py`, à écrire par `design-technique`.
- Six questions sont posées à `recherche-tactique` (section 15) : qui sort quand deux ont accès, la distance du couvreur, qui couvre un milieu, l'angle ou l'orientation, le central sans couverture, le partage dans la ligne.
- La remesure du signal 3 avec la mesure de R115, à demander à `qualite-realisme`.
- La ligne 50 de `FermerLesLignes.cs` lit le couvreur de R79 : elle est à adapter quand R121 sera codée.
