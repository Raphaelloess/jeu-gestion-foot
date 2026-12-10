# 7. Le moteur de match

Le moteur est une simulation à vingt-deux agents en deux dimensions, conçue pour que chaque réglage du chapitre 6 produise un effet visible. Il reste le chantier le plus lourd, à qui il faut réserver près de la moitié du temps.

### Boucle de simulation

- Terrain continu de 105 mètres sur 68. Les joueurs décident dix fois par seconde, et leurs déplacements sont calculés plus finement pour l'affichage.
- Sans affichage, un match se calcule assez vite pour en jouer des milliers en une nuit de tests.
- Chaque match reçoit une graine aléatoire. Le résultat diffère à chaque fois, mais un match donné se rejoue à l'identique pour corriger un défaut.

### Détection de la phase

- Le moteur classe chaque instant : relance, attaque placée, transition, bloc défensif, phase arrêtée.
- La transition dure quelques secondes après un changement de possession.
- La phase détermine la photo et les consignes actives. C'est ce qui donne un sens aux réglages de contre-attaque et de contre-pressing.

### Ballon

- Position au sol, hauteur, gravité, rebond amorti, frottement selon la pelouse et la météo.
- Courbure légère sur les centres et les coups francs.

### Placement sans ballon

- La position visée vient de l'interpolation entre les photos voisines, selon la position exacte du ballon. Elle est corrigée par la compacité demandée et par le rayon de liberté du rôle.
- Les règles d'occupation écartent un joueur qui en double un autre dans un couloir ou sur une ligne.
- En défense s'ajoutent la couverture, l'alignement de la ligne sur un défenseur meneur, et le marquage, qui place le joueur entre son adversaire et le but.
- Vitesse maximale, accélération et inertie de rotation viennent des attributs.
- Une faible familiarité ajoute du retard et de l'imprécision à la position visée.

### Appels

- Cinq types : profondeur, décrochage, appui, dédoublement, premier ou second poteau.
- Ils sont déclenchés par des règles : porteur face au jeu, espace derrière la ligne, ballon sur l'aile.
- Leur fréquence vient du rôle. Leur justesse vient du placement et de l'anticipation du joueur.

### Liens et circuits

- Un lien est une règle entre deux joueurs, évaluée à chaque décision. Quand sa condition est remplie, par exemple l'un décroche ou monte, la position visée de l'autre est déplacée.
- Un circuit est suivi par une petite machine à états. Quand son premier maillon est joué, il devient actif pendant quelques secondes.
- Tant qu'il est actif, la passe du maillon suivant reçoit un bonus dans la note du porteur, et l'appel associé est déclenché.
- Le bonus dépend de la familiarité des circuits. Il ne force jamais une passe fermée.
- Le moteur compte l'usage de chaque circuit. Ce décompte nourrit le retour d'après-match et l'analyse des adversaires.

### Groupes de rotation et règles sur mesure

- Pour chaque groupe de rotation, le moteur réattribue les emplacements aux joueurs les mieux placés, plusieurs fois par seconde. Une inertie évite qu'ils changent d'avis sans cesse.
- Les règles sur mesure forment un tableau évalué à chaque décision. Une règle déclenchée déplace la position visée d'un joueur ou lance un déplacement, pour une durée courte.
- Le moteur reconnaît le comportement adverse, pressing haut ou bloc bas, pour choisir la variante de photo.
- Les remises en jeu adverses activent leur dispositif propre.

### Propagation des changements

- Une modification tactique en cours de match n'est pas instantanée. Chaque joueur l'adopte après un délai, selon sa distance au banc, la présence d'un leader proche et la familiarité du plan.
- Pendant ce délai, l'équipe joue avec deux versions du plan, ce qui la désorganise.

### Décision du porteur

- **Options** : passe au sol ou lobée vers chaque partenaire vu, passe dans la course d'un appel, tir, dribble, conduite, centre, dégagement, temporisation.
- **Note d'une option** : gain attendu multiplié par la probabilité de réussite, moins le risque pondéré.
- **Gain attendu** : une carte de valeur du terrain, précalculée par simulation, donne pour chaque zone la probabilité de marquer dans les secondes qui suivent.
- **Probabilité de réussite** : distance, ouverture de la ligne de passe, pression, attribut technique.
- **Poids du risque** : consignes, rôle, caractère, score.
- **Vision** : elle fixe le nombre et la portée des options réellement évaluées. Un joueur limité ne voit que les solutions proches.
- **Qualité de décision** : elle ajoute du bruit aux notes. Le sang-froid en ajoute davantage sous pression.

### Exécution

- Le résultat est la cible plus une erreur, qui dépend de la technique, de la pression, de la fatigue, du pied utilisé et de la vitesse de course.
- Un contrôle imparfait éloigne le ballon du joueur et ouvre une fenêtre au défenseur.

### Duels et défense

- Le défenseur face au porteur choisit entre cadrer, tacler, presser ou couper une ligne de passe.
- Le duel dribble contre tacle se résout par les attributs, l'angle et l'écart de vitesse. Il donne un ballon gagné, une faute ou un défenseur éliminé.
- Le duel aérien se résout par la taille, la détente et le sens du timing.

### Pressing

- Le plan de pressing désigne qui sort sur quelle cible, et avec quel comportement : presser, masquer une ligne de passe ou laisser libre.
- Quand un déclencheur est atteint, les joueurs désignés passent en état de pressing pour quelques secondes.
- Le moteur reconnaît la structure de relance adverse, à trois ou à quatre défenseurs, et applique la variante prévue.
- Le pressing coûte de l'énergie.
- S'il est contourné, le bloc est étiré et l'adversaire trouve de l'espace. Le risque n'est pas programmé, il découle des positions.
- Le contre-pressing utilise la même mécanique pendant la fenêtre de transition.

### Gardien

- Placement sur un arc devant son but, sorties sur les centres, jeu haut si la consigne le demande.
- L'arrêt dépend des réflexes, de la distance, de la vitesse et du placement du tir.
- La relance suit la consigne.

### Coups de pied arrêtés

- Chaque joueur rejoint son point de départ, puis exécute sa course au moment de la frappe.
- Un écran est un contact, résolu comme un duel, que l'arbitre peut siffler.
- Le ballon est livré vers la zone visée, avec une erreur, puis les duels se résolvent dans la surface.
- Les joueurs en couverture et ceux laissés devant décident de ce qui se passe sur le second ballon et sur le contre.

### Arbitre et aléas

- Fautes détectées par des règles de contact, jugées selon la sévérité de l'arbitre. Avantage simple, cartons, hors-jeu calculé exactement.
- Blessures liées aux contacts, aux sprints, à la fragilité et à la fatigue.
- Un réservoir de fatigue par joueur agit sur la vitesse, le pressing et l'erreur.
- Une confiance par équipe bouge avec les événements et l'affluence.
- La météo et la qualité de la pelouse modifient le ballon et le taux d'erreur.

### Un calcul rapide cohérent avec la tactique

- Pour les matchs non joués en détail, chaque équipe reçoit des notes par phase : attaque, défense, pressing, coups de pied arrêtés.
- Ces notes viennent des joueurs, de la tactique et de la familiarité, par une table calibrée sur des milliers de matchs du moteur complet.
- La table est recalculée à chaque modification du moteur.
- Une bonne tactique rapporte donc aussi dans les matchs que personne ne regarde.

### Validation

- **Cibles statistiques** : buts, tirs, réussite des passes, avantage à domicile, part des buts sur coups de pied arrêtés, répartition par minute.
- **Tests de vérités tactiques** : une trentaine d'affirmations vérifiées automatiquement. Une ligne haute concède plus de ballons en profondeur face à des attaquants rapides. Un bloc bas réduit la qualité des tirs concédés mais cède le terrain. Le pressing récupère plus de ballons face à de faibles relanceurs.
- **Chasse aux réglages dominants**, décrite au chapitre 6.

### Affichage

- Pastilles ou silhouettes, vitesse réglable, temps forts choisis selon le danger de l'action, ralenti.
- Calques d'analyse : lignes du bloc, options de passe, déclenchements de pressing.
- Statistiques tirées des événements : tirs, passes, duels, buts attendus.

### Ordre de construction du moteur

1. Placement par photos interpolées, passes et tirs.
2. Duels et défense.
3. Appels et règles d'occupation.
4. Pressing, plan de pressing et transitions.
5. Liens, circuits, groupes de rotation et règles sur mesure.
6. Coups de pied arrêtés par emplacements.
7. Gardien, propagation des changements et finitions.

Si les deux premières étapes ne sont pas crédibles à la date limite fixée, le plan de repli s'applique : un moteur par séquences de possession sur une grille de zones, qui lit les mêmes réglages tactiques.

**Hors périmètre** : la trois dimensions, la perception individuelle complète, l'assistance vidéo, le public simulé, la vue du banc.
