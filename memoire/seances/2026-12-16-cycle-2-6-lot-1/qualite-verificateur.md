VERDICT : ACCEPTÉ (3 réserves non bloquantes)

FAIT : lot 1 (R116, R117, R118) relu et rejoué. Aucun écart sur les règles fixes. Seul écart connu : S68 à reprendre par design-technique.

CONSTATS
1. Tout éteint : `./simu match --graine 42` = 6adb.4c65.52ef, graine 18 = 6902.564c.223a (message « éteinte par défaut »). Aucune ligne InlineData des situations anciennes modifiée ; 17 ajoutées. Seule l'empreinte des entrées « reglages » change (73fd.3784.d7cc -> 4098.5011.4780) : deux valeurs de plus dans agents.json, notée dans « a_lire ».
2. Trois propriétés bool (AvecOmbreDeCouverture, AvecRepartitionDesLignes, AvecLignesDejaFermees), fausses par défaut ; option --avec-fermeture-des-lignes ou regles_allumees. Lot allumé : graine 42 = abde.a9d4.c182 (41258 pas, 88 tirs, 59405 joueurs-pas ombre), graine 18 = fdfb.dd82.ccba, conformes au rapport technique. Tests des quatre états non relancés.
3. Aucun test affaibli : le diff des tests existants n'a que des ajouts (216 -> 218, 140 -> 157, listes). Aucun Skip ni Ignore.
4. Pas de « le plus proche » prédéfini (premier arrivé) ; ombre.rayon 8 m et ombre.distance_receveur 2 m déclarées sans source, aucune cible chiffrée.
5. R118 : DejaFermee appelle LaLigneDePasse.Prevoir puis FermetureDUnAdversaire, fermée si F >= 1.0. Pas de règle des 3 m ni couloir_ouvert dans FermerLesLignes.cs. Conforme à la décision de Raphaël.
6. Tableau LISEZMOI : 7 commandes relancées (s65 1d30.ce08.b6fa, s66 d7e4.c164.6e7f, s67 599d.f885.efe8, s69 4739.0834.eb49, s70 26b9.d889.3349, s67-doublon 2c21.da13.37dd, s65-sans-regle 941d.eca9.8d0a) : toutes égales. s70 = 60 pas, 10 événements. Pas de pose (14, 17, 21, 32) non contrôlés. 73fd.3784.d7cc n'apparaît que dans une phrase historique (ligne 885).

RÉSERVES NON BLOQUANTES
- LISEZMOI ligne 1090 : « 194 valeurs » périmé (218), déjà faux avant le lot.
- LISEZMOI ligne 1091 : liste des situations périmée (s01 à s03, placement), déjà ainsi avant le lot.
- S68 : 2 ÉCART connus, dits honnêtement dans le LISEZMOI et le rapport technique.

À VALIDER PAR RAPHAËL : lecture « f = 1 / pr » comme « f = 1 » ; critère du premier arrivé à attributs égaux ; point H (R38) non touché.

CE QUI RESTE : numéro de l'adversaire non affiché dans la visionneuse ; spec 01 sans les deux ombre.* ; 140 situations anciennes non rejouées une à une (confiance aux tests). `./simu nettoyer` lancé.
