# Diagnostic de la défense collective (contrôleur de réalisme, 2026-12-16)

Moteur v2, graines 42 (`6adb.4c65.52ef`) et 18 (`6902.564c.223a`). Mesures par un script hors dépôt (`/tmp/diag/analyse.py`), sur les journaux. Ce sont des signaux, pas des cibles. Temps = pas / 10 s ; en période 2 les côtés sont échangés.

## Les signaux (graine 42 / graine 18)
1. **Lignes de passe libres** (aucun adversaire, gardien compris, à moins de 1,5 m du segment). À chaque passe : 4,8 / 4,8 coéquipiers de champ sur 9 ont une ligne libre (52 / 53 %), dont 1,5 devant le porteur ; 0,3 d'entre eux sont à moins de 25 m du but. À chaque tir : 4,1 / 4,3 libres, dont 2,1 à moins de 25 m du but. Porteur échantillonné tous les 5 pas : 5,4 / 5,5 libres. Un porteur a donc la moitié de l'équipe disponible en permanence.
   Manque : **A2/A4, fermer les lignes par l'ombre de couverture** (le moteur marque l'homme au corps : motif `marquage` = 168 654 joueur-pas, `coupe_ligne` 1 069 seulement).
2. **Compacité sans ballon** (toutes les secondes, ballon tenu). Bloc de champ : 26,1 m de long, 42,4 m de large (identique aux deux graines). Écart défense-milieu 12,0 m, milieu-attaque 10,4 / 10,7 m. Adversaires entre la ligne défensive et la ligne d'attaque : 6,4 ; dont **3,2 sans aucun défenseur à moins de 5 m** ; 96-97 % des instants en ont au moins un.
   Manque : **A2, compacité en largeur et entre les lignes** (le bloc ne se resserre pas vers le ballon : 42 m de large ballon tenu) et A4 (les intervalles).
3. **Sortie sur le porteur** (1 297 / 1 299 nouveaux cadrages). Le sortant est celui qui atteint le point de cadrage (2 m devant le porteur, côté but défendu) le plus tôt dans **52 %** des cas ; rang moyen 1,8 ; dans **29 %** des cas il est à plus de 3 m du meilleur (jusqu'à 16 m). Sans partenaire côté but à moins de 15 m : 36 / 34 %. Autres attaquants à moins de 25 m du but laissés sans défenseur à moins de 8 m : 0 à 0,01 (porteur à moins de 35 m du but : 0,9 attaquants dangereux en moyenne, tous marqués au corps).
   Manque : **A1/A3, presseur choisi par l'accès et l'angle, avec couverture derrière** (la fiche : « pas le plus proche » au sens géométrique, mais ici ni le plus proche ni un choix lisible) ; et **A8/A10, lire toutes les menaces** : les attaquants dangereux ne restent pas libres, c'est le marquage individuel qui les tient, et c'est lui qui laisse le porteur et les lignes de passe ouverts.
4. **Zone dangereuse au tir** (111 / 115 tirs). Défenseurs de champ plus près du but que le ballon, dans les 25 m : 3,5 / 3,2 en moyenne (0 pour 2-3 % des tirs) ; mais dans le triangle ballon-poteaux : **0,10 / 0,04** (0 pour 90 / 96 % des tirs). Dans les 3 s avant le tir : 3,3 / 3,2 devant le ballon. Ils sont là, mais **à côté du couloir de tir** : à 4 devant et 0 sur la ligne (ex. graine 42, pas 140, 491).
   Manque : **A2/A20-A21, corps sur la ligne ballon-but, axe fermé** (ProtegerLAxe met des joueurs « entre le ballon et le but » par la profondeur, pas par la ligne de tir) ; les tirs contrés (21 %) viennent d'un seul cadreur, jamais d'une fermeture collective.

## Cinq exemples à rejouer (`cd jeu && ./simu rejouer --graine N`, aller au pas indiqué)
1. **Graine 18, pas 1540 (2 min 34)** : le 8 de A porte à 21 m du but. Le 7 de B (couverture) est à 2,6 m de lui, le 3 de B (marquage) à 10 m ; c'est le 4 de B, à 16 m, qui sort en cadrage (rang 4, 11 m de plus que le meilleur). Pas de couverture derrière lui ; deux attaquants dangereux autour (A10 et A11) ; tir de A10 au pas 1557.
2. **Graine 42, pas 22733 (37 min 53)** : le 10 de A porte à 32 m du but de B. Le 8 de B est à 0,7 m (motif `placement`) ; c'est le 3 de B, défenseur central à 13 m latéralement, qui cadre. Rang 6 sur 10, 13,6 m de plus que le plus proche.
3. **Graine 42, pas 14258 (23 min 46)** : le 11 de A porte à 32 m du but ; le 7 de B le marque à 1,2 m (`marquage`) pendant que le 6 de B, à 14 m de plus, sort en cadrage (rang 4).
4. **Graine 42, pas 696 (1 min 10)** : le 11 de A est à 12 m du but, le 3 de B cadre, aucune couverture à moins de 15 m derrière lui, 3 attaquants dangereux dans la zone ; tir au pas 697, cadré.
5. **Graine 42, pas 140 (0 min 14)** : le 10 de B tire à 13,6 m, le triangle ballon-poteaux est vide ; quatre défenseurs de A sont à sa hauteur ou un mètre derrière, en ligne sur x ≈ -40, aucun sur la ligne de tir. Même image au pas 491 (A11).

## Comportements collectifs manquants, du plus structurant au moins (fichiers de `jeu/src/Match.Agents.Decision/`, lus par leur en-tête, non modifiés)
1. **Fermer les lignes de passe par l'ombre de couverture** (A2, A3, A4) : aujourd'hui marquage au corps de l'adversaire proche. Code : `LaLigneLeMarquageLaCouverture.cs` (marquage), `Placement.cs`, `AnticiperUnePasse.cs` (coupe, rare).
2. **Désigner le presseur par l'accès au receveur et l'angle, avec un couvreur obligatoire derrière** (A1, A3, A9) : le sortant n'est le premier arrivé que dans la moitié des cas. Code : `LeDefenseurDesigne.cs`, `SortirSurLePorteur.cs`.
3. **Bloc court, resserré vers le ballon, lignes proches** (A2, A15) : largeur 42 m, trous de 10 à 12 m entre lignes. Code : `Placement.cs`, `TactiqueDeLEquipe.cs`.
4. **Lire toutes les menaces : se placer entre porteur et receveur, reculer en diagonale** (A8, A10, A7) plutôt que marquer chacun au corps. Code : `SortirSurLePorteur.cs`, `LaLigneLeMarquageLaCouverture.cs`.
5. **Protéger la ligne de tir et le couloir, pas seulement la profondeur** (A2, A20-A21) : défenseurs devant le ballon mais hors du triangle. Code : `ProtegerLAxe.cs`.
6. **Sortir ou attendre selon couverture, et relais coordonné quand le sortant est dépassé** (A9, A3) : 36 % de sorties sans couverture. Code : `CompenserUnPartenaireDepasse.cs`, `CouvrirLeDuel.cs`, `SortirSurLePorteur.cs`.

Réussi, à ne pas casser : les attaquants dangereux près du but sont presque toujours marqués ; la ligne s'aligne ; un défenseur est presque toujours devant le ballon près du but.

## Réserves
Point de cadrage et « couverture » sont mes définitions (2 m devant le porteur côté but ; partenaire plus profond à moins de 15 m). Distances à vitesse égale, sans temps de course. Je n'ai pas lu le code au-delà des en-têtes. `./simu nettoyer` lancé : sorties/ vidé (149 Mo) ; `rejouer` refabrique tout.
