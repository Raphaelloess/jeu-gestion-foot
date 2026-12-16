FAIT : la spécification du lot 1 (densité défensive, fermeture des lignes) est écrite. Elle contient trois règles, R116 (ombre de couverture), R117 (partage des lignes à fermer) et R118 (une ligne déjà fermée par le sortant, le couvreur ou un partenaire n'est pas doublée). Chacune a sa source, son interrupteur, ses cas limites et six scènes S65 à S70 avec leurs variantes.
Le défaut visé : hors de la zone de danger, les milieux et les attaquants marquent au corps l'adversaire le plus proche, côté but, sans regarder leurs partenaires. Avec le lot, ils se partagent les passes vers l'avant, la plus dangereuse d'abord. La menace va à celui qui arrive le premier sur la ligne, dans sa zone. Les passes en retrait restent ouvertes, c'est voulu (D6).
Aucune valeur nouvelle sans nom : deux noms entrent dans agents.json, `ombre.rayon` (8 m) et `ombre.distance_receveur` (2 m). Les deux sont sans source. Quatre valeurs existantes sont réemployées. Dix points sans source sont numérotés pour 2.6.
Inchangés : la ligne défensive (R77, R78), le sortant (R75, R76, R115), le couvreur (R79) et la zone de danger à h = 1 (R97 à R101). Ce sont les lots suivants.
Tranché sur source : pas de règle sur la taille du bloc. La fiche 01 (F2, FIFA 2022 et UEFA) place le bloc mesuré, 26 m sur 42 m, dans la plage réelle. Le défaut est l'organisation interne, pas la taille.
Renvoi périmé corrigé : S60 à S64 existent déjà, les scènes prennent donc les numéros S65 à S70.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/02-cycle-2-6-lot-1-fermeture-des-lignes.md (créé)
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md : un renvoi daté sous R78
- /home/user/jeu-gestion-foot/specs/moteur-de-match/principes-etape-2.md : une ligne « Ajouts », proposition en attente, rien n'est ajouté au tableau

COMMENT VÉRIFIER : lire la section 6 de la spec. Pour chaque scène, elle dit ce que l'on doit voir et ce que montre la variante éteinte. Exemple, S67 : le rond 8 ferme la ligne vers le carré 11 parce que le sortant ferme déjà celle vers le carré 10 ; lot éteint, il double le sortant. Une fois le lot codé, `./simu match --graine 42` et `--graine 18` doivent rendre, lot éteint, `6adb.4c65.52ef` et `6902.564c.223a`.

À VALIDER PAR RAPHAËL (section « À VALIDER », points A à F) :
A. L'ombre est pour les milieux et les attaquants ; la ligne garde le marquage côté but. Le chapitre 7 ne définit le marquage que côté but.
B. Le lot est codé éteint par défaut et allumé dans les scènes ; Raphaël l'allume pour le match après les avoir regardées.
C. Le curseur « serrage du marquage » change de sens pour les milieux : il dit où le joueur se tient sur la ligne. Au cran 1, la passe au sol est fermée mais le ballon long est laissé.
D. Pas de resserrement du bloc dans ce lot.
E. « Premier arrivé là où il faut être » : je le lis comme permis par sa règle « pas de le plus proche ». À confirmer.
F. Les passes en retrait restent ouvertes.

CE QUI RESTE :
- Les nombres de S65 à S67 et S69 sont calculés à la main, au premier pas. `design-technique` doit écrire `calculs/fermeture_des_lignes.py` avant le code, et c'est lui qui fait foi. S68 et S70 dépendent de la décision du porteur : leurs constats sont à confirmer par ce programme.
- Questions pour la Recherche : où se tient l'ombre sur la ligne ; une mesure réelle des lignes ouvertes vers l'avant ; la défense de la passe vers où court le receveur.
- Encore choisis par « le plus proche » : R78 pour la ligne, R79, les preneurs de R101 et le rang 2 de R115. Ils sont listés pour les lots suivants, sans être touchés ici.
- Compteurs hors journal demandés à la Technique : motif `ombre`, menaces fermées et ouvertes, va-et-vient.
