# Le moteur de match : où on en est, et la suite

Fiche mise à jour le 13 décembre 2026 à 1 h 55. Sources : le plan technique 0.4, les priorités, les décisions et le journal du dépôt.

**Légende :** ✅ faite et validée sur ton Mac · 🔄 en cours · ⏳ à venir · 🖥️ tu fais une vérification sur ton Mac
**Décidé** = tranché par toi ou par le board. **Pas encore décidé** = proposé, ou à trancher plus tard.

---

## 1. L'étape 1 : se placer, se passer le ballon, tirer ✅ terminée

Toutes les tâches sont faites, et tu as validé chacune de tes fiches sur ton Mac.

| Tâche | Ce qu'elle fait, concrètement | État | Sur ton Mac |
|---|---|---|---|
| **1.0a à 1.0c** Contrat, commandes, tactique de base | Les réglages, `./simu nettoyer` et le 4-4-2 de départ. | ✅ | 🖥️ fait |
| **1.1** État et boucle du match | 22 pastilles posées. | ✅ | 🖥️ fait |
| **1.2a, 1.2b** Physique et visionneuse | Les joueurs courent, le ballon roule ; la page montre l'horloge et la hauteur du ballon. | ✅ | 🖥️ fait |
| **Reprise** La course du joueur | Démarrage vif, arrêt net. | ✅ | 🖥️ fait |
| **1.3** Placement sans ballon | Le bloc glisse selon la tactique. | ✅ | 🖥️ fait |
| **1.4a** Le ballon joué | Passes, contrôles, interceptions, sorties, hors-jeu, remises en jeu. | ✅ | 🖥️ fait |
| **1.4b** Tir et gardien provisoire | Tirs et arrêts. | ✅ | 🖥️ fait |
| **1.4c1, 1.4c2** Le porteur décide, **le premier vrai match** | Un match entier avec le vrai moteur, même empreinte sur ton Mac et dans le cloud. | ✅ | 🖥️ fait |
| **Reprise** Le ballon naturel (tes remarques) | Le ballon freine comme sur l'herbe, sort et se fait rapporter, finit dans le filet ; engagement après le replacement ; panneau de mi-temps. | ✅ | 🖥️ fait (9 sur 9) |
| **1.5a, 1.5b** Vitesse et vrais tests en lot | Le tableau VERT / ROUGE. Lot de 100 matchs en 7 min 37 sur ton Mac. | ✅ | 🖥️ fait (5 sur 5) |
| **1.6** Cycle de correction 1 | Lot de 1 000 matchs : **14 tests verts sur 14**. | ✅ | non |

---

## 2. L'étape 2 : les duels et la défense 🔄 en cours (découpée le 11 décembre)

Les repères réels sur les duels sont établis (tacles, fautes, duels aériens). Toutes les règles de la défense sont écrites et calculées.

| Tâche | Ce qu'elle fait, concrètement | État | Sur ton Mac |
|---|---|---|---|
| **2.0a** Règles de défense écrites | Les 13 trous de la spécification comblés, et un programme qui recalcule chaque situation. | ✅ | non |
| **2.0b** Seuils de l'étape 2 | Fautes, duels aériens et tacles comparés au vrai foot. | ⏳ | non |
| **2.1** Préparation | Le moteur sait noter un duel et une faute, sans rien changer aux matchs. | ✅ | non |
| **2.1b** Le gardien à sa vraie vitesse | Il courait trop vite (7 m/s), il court à 5 m/s. | ✅ | non |
| **2.1c, 2.1d** Le ballon long (**ton choix**) | Le joueur attend sous un ballon lobé s'il arrive en avance ; s'il arrive pile à temps, il l'attaque en courant. | ✅ | non |
| **2.2a** Le défenseur sort sur le porteur | Il le cadre, le presse ou coupe la passe. Faite en deux morceaux (2.2a1, 2.2a2). Tirs par match : 137 → 65. | ✅ | 🖥️ ✅ fiche validée (8 sur 8) |
| **2.2b** Ligne, marquage, couverture | Les défenseurs s'alignent, marquent et se couvrent. Buts du match 42 : 23 → 15. | ✅ | 🖥️ ✅ fiche validée (9 sur 9) |
| **2.1e** La course vers une passe au sol (**ton choix**) | Le receveur ne court plus à fond sans freiner : il règle sa course pour ne pas dépasser le ballon, en comptant son élan. Faite et refaite une fois (40 buts → 29 sur le match 42). | ✅ | 🖥️ ✅ fiche validée (7 sur 7) |
| **2.2c** Le porteur bloqué | Un porteur coincé devant son but ne garde plus le ballon des minutes : après 3 s, il finit par jouer (graine 18 bloquée 19 minutes). | 🔄 codée (plus aucun match bloqué sur 1 300), confirmée par la Recherche (2,5 s de possession en moyenne), acceptée par la Qualité, fusionnée ; ✅ validée sur ton Mac le 13 (8 sur 8) | 🖥️ oui |
| **2.2d** Un défenseur au ballon (**ton choix : un seul**) | Sur une passe, seul le défenseur le plus rapide part couper, et seulement avant le receveur ; un joueur collé au passeur ne coupe plus que la passe dans ses jambes. Pour ramener les buts vers la normale. | 🔄 codée (1 030 tests) : un seul défenseur part, passes contrées de 42 % à 10 % (vrai foot : 3 %), passes réussies de 40 % à 65 % (vrai foot : 77 à 86 %) ; acceptée par la Qualité avec réserves, fusionnée ; ✅ validée sur ton Mac le 13 (8 sur 8) | 🖥️ oui |
| **2.2e** Le temps de réaction (**ton choix : la réaction d'abord**) | Un joueur ne part vers une passe qu'après l'avoir vue partir : 0,7 s pour un joueur moyen (0,3 s avant). Vrai foot : 0,65 à 0,75 s. | 🔄 codée (1 048 tests), acceptée par la Qualité et le CTO ; les passes coupées en route ne baissent pas (334 contre 321) : la cause principale est le passeur, tâche suivante ; fusionnée ; ✅ validée sur ton Mac le 13 (6 sur 6) | 🖥️ oui |
| **2.2f** Le passeur lit la ligne au temps | Le passeur évite une passe qu'un défenseur peut atteindre à temps (réaction + course), y compris le marqueur collé au receveur. | 🔄 codée (1 066 tests), acceptée par la Qualité et le CTO ; passes coupées en route 251 au lieu de 334 ; marge de 0,3 s sans source, à valider ; ✅ validée sur ton Mac le 13 (6 sur 6) | 🖥️ oui |
| **2.2g** Le contrôle raté devient un geste | Chance de rater selon hauteur, vitesse, pression, technique ; le ballon raté file devant le joueur. Vrai foot : 1 perte sur 100 à 200 au premier contact. | 🔄 codée, acceptée par la Qualité et le CTO, fusionnée ; réceptions ratées de 66 à 11 sur le match 42 ; ✅ **validée par toi le 13 (fiche 10 sur 10)** | 🖥️ oui |
| **2.2h** Le receveur visé n'attend pas (**ton constat à 1:27**) | Le receveur sait que la passe est pour lui et vient au ballon tout de suite. | 🔄 codée (1 160 tests), acceptée, fusionnée ; ballons perdus derrière le receveur de 157 à 6 ; **54 buts sur le match 42 : défaut suivant révélé** ; ✅ **validée par toi le 13** | 🖥️ oui |
| **P14** Vitesse du lot (**décidée au board du 13**) | Le lot était dix fois plus lent qu'avant l'étape 2 : chaque joueur rejouait sa course vers le ballon pour chaque point de la trajectoire. Calculé autrement, sans changer un résultat. | 🔄 codée (1 163 tests, empreintes identiques), acceptée par la Qualité et le CTO, fusionnée ; lot de 4 graines 1 min 45 → 23 s dans le cloud ; ✅ lot de 100 en **15 min 56** sur ton Mac (environ 1 h 45 avant) | 🖥️ oui |
| **À venir** Passes, contrôles et choix (**ta remarque du 13**) | Trop de passes manquées, de contrôles ratés et de mauvais choix. D'abord les repères du vrai foot, puis le diagnostic, puis les règles. | 🔄 repères réunis (passes réussies : 77 à 86 % en vrai, au sol 84 à 90 %) ; aucune source publique sur les contrôles ratés ; diagnostic à faire | 🖥️ oui |
| **P12, P11** Mesurer et voir la défense des tirs (**décidées au board**) | `./simu match` compte les défenseurs entre le tireur et les poteaux au moment de la frappe, les tirs contrés, les tirs de loin ; la visionneuse dessine ce cône à chaque tir (case à cocher). Signaux, jamais cibles. | 🔄 codées (1 171 tests, moteur inchangé), acceptées par la Qualité et le CTO, fusionnées ; match 42 : 155 tirs ouverts sur 155 ; ✅ validées par toi le 13 | 🖥️ oui |
| **Méthode A** (**ton choix au board du 13**) | Tous les grands principes de la défense d'abord, chiffres réglés en 2.6. Liste fermée des principes (fiche 04). | ✅ décidée | non |
| **Fait** Protéger l'axe et le but | Le défenseur se place côté but, sur la ligne porteur-but, et ferme l'angle de tir. Sur le match 42, 4 ou 5 défenseurs sont derrière le ballon mais aucun dans le triangle de tir (155 tirs sur 155). Point d'arrêt : tu regardes si des défenseurs entrent dans ce triangle. | 🔄 recherche faite (fiche 04) ; spécification écrite et relue (règles R97 à R101, calcul de contrôle sans écart) ; ✅ codé (R97 à R101, 1 211 tests), accepté par la Qualité et le CTO ; match 42 : tirs ouverts 134 sur 142 (155 sur 155 avant), 33 tirs contrés ; ✅ point d'arrêt passé par toi le 14 : un central ferme, l'autre couvre, le second attaquant reste seul → **retouche unique faite** (preneurs, couvreur libre, course, ligne qui descend ; 1 259 tests), acceptée par la Qualité et le CTO ; match 42 : un défenseur dans le triangle sur 28 tirs (8 avant), attaquant seul à plus de 8 m sur 4 tirs sur 152 ; ✅ **ta fiche de la retouche validée le 14 (9 sur 9)** : le schéma revient encore un peu, plus un problème pour toi | ✅ oui (point d'arrêt passé) |
| **2.2i** Anticiper une passe | Sur une passe évidente (ou, plus rarement, sur intuition), un défenseur part juste avant la frappe ; les meilleurs se trompent moins, et celui qui se trompe laisse sa place vide un moment. Principe changé par toi le 13. | 🔄 spécifié (R104, R105) ; ✅ codé (1 310 tests), accepté par la Qualité et le CTO avec réserves ; **corrigé le 14** : le défenseur visait un point de coupe calculé receveur immobile, il vise maintenant la rencontre du receveur ; match 42 : 48 départs avant la passe (41 justes), buts 42, tirs 133 ; ✅ **fiche 2.2i validée par toi le 15 (8 sur 8)** ; passeur (2.2f) corrigé de la même façon et S56 reposée (1 333 tests, graine 42 `23da.9090.8cd2`), acceptés par la Qualité et le CTO ; signal : tirs 133 → 183, buts 42 → 64 sur le match 42 ; ✅ **fiche du passeur validée par toi le 15 (9 sur 9)** ; ton bilan : toujours trop de tirs, accès au but trop facile, on recalibre en 2.6 | 🖥️ oui |
| **2.3a, 2.3b** Duel au sol, faute et coup franc | Le tacle gagne le ballon ou le défenseur est éliminé ; une faute donne un coup franc. Le défenseur battu revient côté but (R103), un défenseur dépassé laisse sortir un partenaire et la ligne revient en courant (R106, R107), spécifiés le 13. | ✅ codé (1 371 tests, empreintes du match inchangées), accepté par la Qualité et le CTO avec réserves ; retouche faite (geste forcé daté, joueur déplacé qui redevient ordinaire, motif `elimine` réservé à la Physique ; 1 378 tests) | non |
| **2.3c** Tacler et dribbler | Le défenseur choisit de tacler, le porteur de dribbler ; il retarde tant qu'il n'est pas couvert (R102, spécifié le 13). | ✅ codé (R47, R80, R102, R103 ; 1 429 tests), accepté par la Qualité et le CTO ; le match change : 37 tacles, 13 dribbles, tirs 183 → 153, buts 64 → 52 ; R102 tranchée par la Conception : seulement « presser » ; **ta fiche à passer** (10 lignes, jointe à 2.3a et 2.3b) | 🖥️ oui |
| **2.3d** On ne tacle pas un ballon déjà parti (R114) | Un tacle lancé au pas même de la passe du porteur n'est plus un duel : le ballon part, le défenseur continue sa course. Demandé par Raphaël après la fiche 2.3c. | ✅ codé et accepté par la Qualité et le CTO (1 492 tests, graine 42 `a31f.2919.28da`) ; fiche de test à passer par toi |
| **Outil : notes du porteur** | `./simu match --graine N --notes-du-porteur` écrit à part les notes de chaque option du porteur, sans changer le match. Pour savoir pourquoi on évite le duel. | ✅ codé et accepté par la Qualité et le CTO (1 505 tests, empreintes inchangées) |
| **2.3e** Joueur dépassé et ligne qui revient (R106, R107) | Quand un défenseur est dépassé par le porteur, le partenaire côté but prend le relais ; la ligne passée par le ballon revient en courant. | ✅ codé et accepté par la Qualité et le CTO (1 535 tests, graine 42 `5f64.729b.7f25`) ; fiche de test à passer par toi |
| **2.3f** Qui sort sur le porteur (R115) | Le défenseur qui cadre est choisi par l'efficacité de son placement (qui atteint d'abord le point côté but), plus par la seule proximité. Demandé par Raphaël. | ✅ codé et accepté par Qualité et CTO (1 603 tests, graine 42 `b318.a678.e3f9`), cadreurs dépassés 27 % → 15 %. La retouche du va-et-vient est codée mais éteinte (elle aggravait : 84 → 136) ; le va-et-vient reste à expliquer. Fiche de test à passer. |
| **2.4** Duel aérien | Le jeu de tête : aller au-devant du ballon, dégager près de son but, couvrir le second ballon (R108 à R112, spécifié le 13). | ✅ codé et vérifié par le CEO (1 645 tests, graine 42 `b5b8.face.35d0`) ; fiche validée 9 sur 9 le 16 (Qualité et CTO acceptés, fusionné) ; fiche `qualite/fiches-de-test/2026-12-16-etape-2-jeu-aerien-tir-de-loin-mesures.md` | 🖥️ oui |
| **R113** Tir de loin faute de mieux | Un joueur tente le tir quand il n'a pas mieux, même s'il peut être contré. | ✅ fusionné (1 667 tests, graine 42 `6adb.4c65.52ef`) ; fiche validée 9 sur 9 | 🖥️ oui |
| **2.5a, 2.5b** Vitesse et mesures de l'étape 2 | Le lot compte les fautes, les duels aériens et les tacles. | 2.5b ✅ codé et vérifié (1 678 tests, empreintes inchangées) ; 2.5a (vitesse du lot) non faite, le lot de 130 matchs tourne en 4 min 46 s | 🖥️ oui (2.5b) |
| **2.6** Cycles de correction | **Ici, les tests chiffrés comptent dans la règle des 3 cycles.** | ⏳ | 🖥️ à chaque cycle |

**À noter :** le quota Fable est épuisé jusqu'au 13 décembre à 11 h ; d'ici là, les agents prévus sur Fable tournent sur Opus (ta décision).

---

## 3. Le verdict de fin de prototype (décidé)

À la fin de l'étape 2, on choisit entre deux voies :

- **Le moteur à 22 joueurs continue** : on construit ses étapes 3 à 7.
- **Le plan de repli** : un moteur plus simple, par « zones » (des séquences de possession sur une grille du terrain), qui lit les mêmes réglages tactiques.

**La règle des 3 cycles (décidée par toi, sur avis unanime du board) :** si 3 cycles de correction de suite n'ajoutent aucun test vert, le plan de repli s'applique. Ça vaut à chaque étape du moteur.

**Pas encore décidé :**
- Qui tient le compteur des cycles. Proposition : la Qualité, dans `qualite/cycles-de-correction.md` ; un cycle ne compte que s'il bat le record de tests verts.
- Ce que le repli fait perdre. La page en pastilles serait à refaire, les mesures de positions perdues et 7 tests sur 23 tomberaient. À accepter tel quel, ou à repasser au board.
- Le « test à l'œil » (dix paires de matchs, reconnaître le réglage changé 8 fois sur 10) est gardé à côté du tableau, mais il ne compte pas (ta décision).

---

## 4. Si le moteur à 22 joueurs continue : ses étapes 3 à 7 (ordre décidé dans le doc de conception)

| Étape | Ce qu'elle ajoute, concrètement | État |
|---|---|---|
| 3 | Les appels de balle et l'occupation des espaces. | ⏳ |
| 4 | Le pressing, le plan de pressing et les transitions. | ⏳ |
| 5 | Les liens entre joueurs, les circuits de passes, les rotations et les règles sur mesure. | ⏳ |
| 6 | Les coups de pied arrêtés (corners, coups francs, penalties). | ⏳ |
| 7 | Le vrai gardien, la propagation des changements et les finitions. | ⏳ |

Chaque étape suit la même méthode : une spécification, des tâches de code, tes vérifications sur ton Mac, puis le lot et ses cycles. La règle des 3 cycles s'applique à chacune.

---

## 5. Après le verdict, quelle que soit la voie (ordre décidé, contenu pas encore détaillé)

| Jalon | Ce que c'est | État |
|---|---|---|
| Essai Godot | Un tout petit essai qui branche la simulation dans un écran vide. Ensuite, tu confirmes ou non Godot pour les vrais écrans (**pas encore décidé**). | ⏳ |
| Plan technique mis à jour | Pour le monde, le calcul rapide des matchs, la saison et la sauvegarde. | ⏳ |
| Le monde généré et la saison jouable en texte | Chap. 2, 20 : génération du monde, calendrier, la boucle de saison jouable en texte. | ⏳ |
| L'éditeur tactique | Chap. 6 : philosophie de jeu et éditeur en six couches. | ⏳ |
| Le recrutement et les transferts | Chap. 11, 12 : observation, rapports, marché, contrats. | ⏳ |
| Le vestiaire | Chap. 14 : le facteur humain, sans jauge de moral. | ⏳ |
| L'entraînement, la médecine et les finances | Chap. 9, 10, 15 : progression, blessures, économie du club. | ⏳ |
| L'analyste | Chap. 29 : les mesures tirées des matchs et les synthèses. | ⏳ |
| Les médias et les supporters | Chap. 18, 19 : récits, presse, supporters. | ⏳ |
| L'accès anticipé | Préparer et publier la version jouable payante. | ⏳ |

| **Outils de mesure** : balayage, cas, synthèse, fiche d'arrêt (24/12) | `./simu balayage`, `synthese`, `cas`, `fiche-d-arret` : mêmes graines, une configuration par ligne, résultats dans `qualite/balayage/2026-12-23/`. | ✅ codés, 157 tests ciblés verts | 🖥️ oui |
| **Lot 16** défendre sa surface (R212 à R217) | Six règles codées, éteintes par défaut ; empreinte à vide inchangée. Mesure : moins de penaltys, buts non corrigés. | 🔄 mesuré sur 6 graines | non |
| **Lot 17** la passe qui étire (R218) | Code éteint ; passes aux ailes 26 % → 30 %, centres inchangés. | 🔄 mesuré sur 6 graines | non |
| **Lots 19 à 25** (25/12) : garde serrée, réception disputée, jeu sur les ailes, centres de l'ailier, sorties de la défense, hors-jeu et fautes, dégagement de première et tacles | Codés et commités, éteints par défaut, mesurés sur 4 à 12 graines (tirs 15,6, buts 2,3, centres 17, hors-jeu 2,9, tacles 16,5) ; mesure sur 20 graines en cours. | ✅ codé | non |
| **Lot 18** valeur du centre (R219) | Spécification écrite (croyance et valeur du centre), rien codé ; compteurs de centres sur 20 graines en cours. | 🔄 spec | non |

---

## 6. Les prochaines décisions (pas encore décidées)

| Sujet | Comment on le tranche |
|---|---|
| L'objectif à 12 mois | Le prochain board |
| Le prix, en accès anticipé puis en version finale | Une étude de prix, puis un board |
| Les plateformes de vente | Une étude, puis un board |
| Godot pour les vrais écrans | Après l'essai de raccordement |

---

**En résumé :** l'étape 1 est terminée et validée sur ton Mac. À l'étape 2, 12 tâches sont faites ; 2.2b, 2.1e, 2.2c, 2.2d et 2.2e sont validées sur ton Mac. 2.2f est validée ; 2.2g et 2.2h sont fusionnées et attendent leur fiche commune. Le match 42 compte maintenant 54 buts : prochain défaut, la défense devant la surface et le marqueur qui lit la passe ; ensuite puis les contrôles ratés (les vrais joueurs ne perdent le ballon au premier contact qu'une fois sur 100 à 200).
