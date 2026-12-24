# Lot 18 « valeur du centre » : un centre vaut ce que fait celui qui le reçoit (R219)

SOURCE : `qualite/balayage/2026-12-23/carte-des-causes.md` (« Décision de centrer », « Pourquoi le centre n'est jamais choisi ») ; `recherche/tactique/14-decision-de-centrer.md`, `recherche/tactique/12-tete-tir-de-premiere-gardien-coups-de-pied-arretes.md`, `recherche/statistiques/06-jeu-par-les-cotes.md` ; chapitres 6 (« Balle au pied », « Dernier tiers ») et 7 (options du porteur) du doc. Code lu : `LeCentreVersUnPartenaire.cs`, et en partie `ValeurDuJeu.cs`, `ValeurDeLaPossession.cs`, `LePorteurDecide.cs`, `Lot15.cs` (Décision et Physique), `JeuDeTete.cs`, `CourseAuBallon.cs`, `ModeleDuTir.cs`, `ModeleDuTirLot15.cs`, `Interrupteurs.cs`. Règles voisines : R86, R109 (spec 01), R140, R141, R144, R146 (spec 06), R164, R168 (spec 09), R174, R177 à R179, R185 (spec 11), R206 (spec 15), R218 (spec 17).

CE QUE LE JOUEUR CHERCHE À FAIRE : amener le ballon sur l'aile et trouver un attaquant dans la surface, qui reprend le centre au but.

Écrit le 2026-12-24 par `design-tactique`. Spécification seulement : rien n'est codé ni mesuré. **Aucun chiffre n'est visé** : un chiffre du moteur est un signal, jamais une cible. Les exemples sont calculés à la main ; le code fait foi au dernier chiffre.

## En bref, pour Raphaël

| Ce qu'on a vu | Règle | En une phrase |
|---|---|---|
| L'ailier bien placé ne centre presque jamais (1 fois sur 31) | **R219** | Le centreur juge son centre sur ce que peut faire l'attaquant qui le reçoit (tête au but, ou contrôle puis tir), et plus seulement sur la place du partenaire suivant. |

Un interrupteur, éteint par défaut. **Aucune valeur nouvelle.** Une question pour toi, en fin de document.

**À savoir avant de commencer** :

- le jeu sait déjà mettre une tête au but (R206). C'est le centreur qui ne le sait pas ;
- cette règle ne suffira pas toujours : dans l'exemple de la section 3, le centre vaut presque quatre fois plus et perd encore contre la meilleure option ;
- elle ne donne pas plus de ballons aux ailes : l'option « centre » reste rare tant que le porteur y est rarement.

## 1. Diagnostic

**Mesuré par la Qualité** (graine 1, candidate, un seul match) : centre offert 31 fois, choisi 1 fois ; note de 0,005 à 0,025, réussite p de 0,56 à 0,68, valeur q de 0,03 à 0,04 ; la meilleure option le dépasse de 0,094 en médiane. Les gagnants sont l'attente du démarquage (0,12 à 0,30) et des passes. Le seuil d'aile (20 m de l'axe) est conforme à la source : on n'y touche pas.

**Vérifié dans le code : l'hypothèse de départ est juste sur un point, fausse sur un autre.**

1. **Juste** : la valeur d'un centre réussi est celle de la place de J2, le partenaire le plus proche du receveur J1 (`ValeurDeLaRemise`). Ce que J1 peut faire du ballon n'est lu nulle part.
2. **Faux** : la place de J2 n'est pas lue « sans la composante tir ». `ValeurLue` y prend la plus grande de trois valeurs : le tir, la course, la carte de fond. Ajouter « le tir de J2 » ne changerait donc rien.
3. **Dans la candidate, J1 est le partenaire visé** par R177, pas le plus proche du point fixe Z.
4. **La Physique fait déjà la tête au but** (R206, allumée dans la candidate) : la tête part au but si sa chance dépasse celle du partenaire de la remise. R177, 3 prévoyait que le centreur lise cette tête ; R206 a été codée ensuite, et le raccord n'a pas été fait. **Le porteur ignore un effet que le moteur exécute.**
5. **Quand personne ne dispute le ballon, il n'y a en général pas de tête** : J1 contrôle du pied. La remise de la tête, que le centreur imagine, n'a alors pas lieu.

**Ce que les nombres suggèrent, à vérifier par les compteurs** :

- **J1 serait souvent seul.** Un centre de 24 m sans pression a une réussite de vol de 0,68. Une réussite totale de 0,56 à 0,68 ne laisse presque pas de place à un duel, qui la réduirait de moitié entre joueurs égaux. Le cas « pied » compterait donc plus que le cas « tête ».
- **J2 serait mal placé, ou au contact.** Le moindre lieu de la surface vaut au moins 0,036 sur la carte de fond, et 0,05 devant le but. Une valeur de 0,03 à 0,04 se lit à environ 22 à 34 m du but, ou vient d'une réception disputée (R174).

**L'échelle des notes.** La carte des causes s'étonne de notes au-dessus de 0,0625. Ce plafond est celui de la carte de fond seule ; la valeur d'un tir ou d'une course peut le dépasser. L'unité est la même partout : une probabilité de but. L'écart vient de **ce que chaque option a le droit de compter** : une passe compte le tir de son receveur et la passe suivante (R164) ; le centre ne compte ni l'un ni l'autre.

## 2. Comportements réels reproduits

Fiabilité : **F** forte, **M** moyenne, **f** faible.

| N° | Comportement réel | Source, fiabilité | Place dans R219 |
|---|---|---|---|
| C1 | Celui qui reçoit un centre finit souvent lui-même : 59,7 % des centres complétés mènent à un tir direct. | Fiche 14, fait 7 (FIFA, Coupe du monde 2022) : **M**, « centre complété » non défini | La règle entière |
| C2 | Un corner centré donne un tir au premier contact dans 20,8 % des cas. | Fiche 12, C2 (Premier League 2022-23) : **M** | Cas « tête », corners compris |
| C3 | La tête au but se prend presque toujours au centre de la surface, et cadre à peu près autant que le pied. | Fiche 12, T1, T2 : **f à M** ; T3 ne porte que sur des tirs déjà cadrés | Cas « tête » |
| C4 | Environ 73 % des buts viennent du « premier contact ». | Fiche 12, F1 (Espagne 2019-20) : **M** pour la part, **f** pour la définition, **qui n'est pas écrite** | Le sens seulement : finir vite est normal. Ce n'est ni une part de tirs, ni une chance de but |
| C5 | On centre davantage quand les attaquants sont nombreux par rapport aux défenseurs dans la surface, et quand on a de l'espace. | Fiche 14, faits 1 et 2 (un club, 30 matchs) : **f à M** | Duel, pression et corps sur la ligne de tir |
| C6 | Un centre rapporte peu : environ 2 % donnent un but dans les 6 s ; 24 à 29 % arrivent. | Fiche 06, fait 6 ; fiche 12, T4 ; fiche 14, fait 7 : **M** | Le garde-fou (section 5) |

**Repère de contrôle, jamais une cible** : dans la zone d'aile du dernier tiers, un club a centré dans 31 % des occasions (fiche 14, fait 1).

## 3. La règle

**Notations.** Celles de la spec 11. J = J1, le partenaire visé ; Z_J, le point visé ; d, la longueur du centre ; J2, le partenaire de champ le plus proche de J (R146, 3) ; A, les adversaires qui peuvent disputer le ballon en Z_J (R177, 2) ; B, la carte de fond ; Π, la défense projetée (R141) ; Q_remise, la valeur de R146, 3 telle qu'elle est aujourd'hui.

R219. **Le centre vaut ce que fait celui qui le reçoit.** Allumée (exige R141, R177 et R206), la valeur Q d'un centre réussi devient :

1. **Ballon disputé (A non vide) : J joue de la tête.** Même choix que la Physique (R206).
   - c_tête = la chance de la meilleure tête au but de J (`MeilleureTete`) sur Π(Z_J, t), t = d / `passe.lobee_vitesse`. J est posé en Z_J, ballon à sa hauteur de tête (R170 ; sinon `ballon.hauteur_tete`), erreur lue sur `timing`.
   - c_remise = la chance de tir de J2 à sa place, sur la même Π ; 0 si J2 manque ou s'il est à plus de `duel_aerien.portee_tete` de J.
   - **c_tête > c_remise : Q = V(c_tête)**, avec V(c) = c + (1 − c) × reste (R168, avec B(Z_J)). **Sinon : Q = Q_remise.**
2. **Ballon non disputé (A vide) : J contrôle du pied.** **Q = la plus grande de Q(Z_J, t′) et de Q_remise**, avec t′ = t + `controle.delai` × 0,1 s. Q(Z_J, t′) est la valeur de R141 pour J : tir après contrôle, course ou carte de fond, réception de R174 comprise. C'est la lecture d'une passe lobée, sans sa suite.
3. **La note ne change pas de forme** : note = p × Q − w × (1 − p) × Qadv(Z_J) + préférence, avec p = p_vol × p_contact (R177, 2).
4. **La pression est celle qui existe déjà** : R35 dans l'erreur du geste, corps sur la trajectoire (R55), gardien. Aucun facteur nouveau.
5. **Partout où un centre est noté** : l'option du porteur, le centre imaginé comme suite d'une passe (R177, 5), les corners et les coups francs envoyés dans la surface (R205, R209).

**Pourquoi une branche et non une somme.** La consigne proposait « p × tir de J1, plus la remise pour le reste ». Mais J n'a qu'un geste : il finit **ou** il remet. Les additionner compterait deux fois le même ballon. Il n'y a donc que trois « restes », chacun compté une fois :

| Le reste | Où il est déjà compté |
|---|---|
| Le centre n'arrive pas à J | (1 − p) × Qadv |
| J tire et ne marque pas | le reste de R168, dans V(c) |
| J ne tire pas | Q_remise, à la place du tir, jamais en plus |

p_contact et la pression ne font pas double emploi : le premier dit **qui** touche le ballon, la seconde dit si le geste est **bon**. La Physique fait de même.

- **Écart avec R177, 3**, qui prévoyait la plus grande des deux valeurs : pour la tête, R219 suit le choix de la Physique. La note peut donc aussi **baisser**, si la remise était mieux notée que la tête que J fera vraiment.
- **Pas de reprise de volée** : R185 (tir de première) n'est pas codée. J tire du pied **après son contrôle**, 0,2 s plus tard. R219 ne promet pas un geste que le moteur ne fait pas.
- **Où coder** : une fonction `ValeurDuReceveurDuCentre`, appelée à la place de `ValeurDeLaRemise` par `CentreVersUnPartenaire` et `CentresDeRemise`. La trace garde la branche (`tete`, `remise`, `pied`), c_tête et c_remise.
- **Sans source** : L18-1 à L18-5. **Éteinte** : R177, au bit près.

**Exemple à la main.** Porteur en (92 ; 26) sans pression, J1 en (96 ; 2), J2 en (94 ; −4), joueurs à 50. d = 24,33 m ; t = 1,62 s ; p_vol = 0,80 − 0,005 × 24,33 = 0,678. B(Z_J) = 0,0524 ; reste = 0,15 × 0,0524 − 0,85 × 0,005 = 0,0036 ; Qadv = 0,0051 ; w = 1. **Les chances de tir (0,12 ; 0,05 ; 0,08) et Q_remise = 0,035 sont posées pour l'exemple** : seul le code les calcule.

| Cas | p | Q avant → après | Note avant → après |
|---|---|---|---|
| J1 seul, tir après contrôle 0,12 | 0,678 | 0,035 → 0,1232 | 0,022 → **0,082** |
| **Un défenseur vient au duel** (chance 0,5), tête 0,12 contre remise 0,05 | 0,339 | 0,035 → 0,1232 | 0,009 → **0,038** |
| Même duel, tête 0,05 contre remise 0,08 | 0,339 | 0,035 → 0,035 | 0,009 → 0,009 |

Le premier cas : 0,678 × 0,1232 − 0,322 × 0,0051 = 0,082. Une meilleure option placée 0,094 au-dessus de l'ancienne note vaut 0,116 : **elle gagne encore**. Pour la battre, J1 devrait avoir environ 0,17 de chance de marquer.

**Hasard** : aucun tirage ajouté ni retiré ; le choix peut changer, donc la suite du match aussi. **Mémoire** : aucune. **Miroir** : tout est dans le repère de l'équipe. **Coût** : 27 visées de tête par candidat disputé, y compris dans les suites de R164. À mesurer ; si c'est lourd, chercher une réduction exacte, jamais une approximation silencieuse.

## 4. Données

Aucune valeur nouvelle, aucun attribut, aucun réglage tactique. Réemployées sans changement : `tete_but.vitesse` (15 m/s, **provisoire, sans source** : L15-7), `tete_but.facteur_dispersion` (1), `duel_aerien.portee_tete` (15 m), `controle.delai` (2 pas), `tir.part_reprise` (0,15), `passe.lobee_*`. Tout est caché au joueur.

| Règle | Propriété | Clé `regles_allumees` | Exige (sinon sans effet) | Agent |
|---|---|---|---|---|
| R219 | `AvecValeurDuCentre` | `valeur_du_centre` | R141, R177, R206 (`tete_au_but`) | `tech-moteur-ia` |

Un record `InterrupteursDuLot18(bool ValeurDuCentre = false)`, sur le modèle de `InterrupteursDuLot17`. Balayage : `r219-valeur-du-centre`, dans `LotsAjoutes`. La candidate contient déjà les trois règles exigées. R218 n'est pas exigée.

## 5. Compteurs et mesures avant/après

Hors journal, bloc « Lot 18 (R219) ». **\*** : compté aussi lot éteint.

- (a)\* centres offerts, choisis, réussis ; en jeu, sur corner, sur coup franc ;
- (b)\* à chaque centre offert : disputé ou non, p_vol, p_contact, distance de J1 et de J2 au but, composante de Q_remise ;
- (c)\* à chaque centre refusé : l'option gagnante, sa composante, l'écart ;
- (d) branche retenue ; c_tête, c_remise, Q avant et après ; choix que R219 a changés ;
- (e)\* **le centreur voit-il juste ?** Pour chaque centre joué : branche prévue et geste réel de J1 ; chance prévue et chance lue par la Physique au contact ; p prévu et part des centres qui arrivent ;
- (f)\* suite d'un centre : tir de J1, tir d'un autre, but, perte ;
- (g) durée d'un match.

**Mesures**, candidate puis candidate + R219, mêmes graines, 20 au moins ; l'état « avant » est à refaire sur ces graines :

| Mesure | Avant, déjà connu | Après |
|---|---|---|
| Centres offerts ; choisis (graine 1, les deux équipes) | 31 ; 1 | à mesurer |
| Centres par équipe et par match (6 graines) | 1,4 | à mesurer |
| Passes vers les ailes dans le dernier tiers (6 graines) | 40,2 | à mesurer |
| Tirs ; buts ; corners ; penaltys (6 graines) | 32,2 ; 9,2 ; 1,1 ; 3,0 | à mesurer |
| Têtes au but ; tirs de J1 après un centre | inconnu | à mesurer |

**Contrôle du comportement, par oui ou non** (c'est lui qui juge le lot) :

1. L'ailier centre-t-il plus volontiers vers un attaquant libre que vers un attaquant marqué ?
2. J1 fait-il le plus souvent ce que le centreur prévoyait (compteur e) ?
3. La chance prévue ressemble-t-elle à la chance au contact ?
4. L'ailier garde-t-il d'autres choix : passer, conduire, dribbler ?
5. Sans personne à viser, le centre reste-t-il absent ?

Un « non » au contrôle 2 ou 3 est le plus grave : le centreur croirait à un geste que le moteur ne fait pas. La règle resterait éteinte.

**À annoncer avant de coder** (effets possibles, aucun n'est un critère) :

- **Le centreur est sans doute déjà trop optimiste.** Il se donne 0,68 de réussite, alors qu'un quart environ des vrais centres arrivent (C6). R219 multiplie une valeur plus haute par cette réussite. Si (e) montre un p prévu trop haut, le défaut est dans p (J11-3), pas dans R219 ;
- tirs et buts, déjà trop nombreux, peuvent monter ;
- la valeur d'une passe vers l'ailier peut monter, par la suite de R164 ;
- le point visé des corners et des coups francs peut changer.

## 6. Validation : situations S175 à S179

Joueurs à 50, consignes au cran 3, joueurs à l'arrêt. Chaque scène a sa variante `sans-regle`. **Si une scène ne montre pas ce qu'elle annonce, on change ses positions, jamais le constat ni la règle.** Base commune : porteur (92 ; 26), J1 (96 ; 2), J2 (94 ; −4), gardien (103 ; 0), un défenseur B4.

| Scène | Mise en place | On doit voir | Sans la règle |
|---|---|---|---|
| **S175** J1 seul | B4 en (97 ; 14), à 12 m de J1 | Branche `pied` ; Q = la valeur du lieu de J1 si elle dépasse Q_remise, recalculée par le test | Q = Q_remise |
| **S176** J1 au duel | B4 en (97 ; 2), à 1 m | p_contact sous 1 ; branche `tete` ou `remise` selon c_tête et c_remise ; note plus basse qu'en S175 | Q = Q_remise |
| **S177**, **l'autre bouge** | S175, B4 court vers J1 | La branche passe de `pied` au cas disputé dès que B4 peut arriver à temps ; la note baisse à ce moment | Seul p baisse |
| **S178** remise meilleure | S176, J1 au second poteau, angle fermé ; J2 dans l'axe, libre | c_tête < c_remise : note égale à celle sans la règle ; J1 remet à J2 | Même note |
| **S179** le centre joué | S176, centre imposé, premier contact imposé à J1 | Le geste réel de J1 est celui prévu | Même geste : la règle ne touche pas la Physique |

**Tests de sens** :

1. lot éteint : empreintes d'avant au bit près (graine 42 sans option : `6adb.4c65.52ef`) ; R141, R177 ou R206 éteinte : R219 sans effet ;
2. cas « pied » : la note n'est jamais plus basse qu'éteinte ;
3. c_tête ≤ c_remise : note identique à éteinte, au bit près ;
4. un attribut `timing` plus haut, à portée et duel égaux, ne baisse jamais c_tête ;
5. v changé en −v, équipes échangées : mêmes valeurs ; même graine : même match.

## 7. Ordre de travail et critères de fin

1. Compteurs \* d'abord, lot éteint. (b) dit si J1 est seul ou au duel, et où est J2 ; (c) dit ce qui bat le centre. **Si le centre perd surtout parce que l'attente est surévaluée, R219 ne répond pas à la cause : on le rapporte avant de coder.**
2. R219, S175 à S179, tests de sens.
3. Mesures sur 20 graines ; puis avec R218, si elle est retenue.

**Fini quand** : scènes et tests passent ; le tableau de la section 5 est rempli ; les cinq contrôles ont leur oui ou leur non, même mauvais ; aucune valeur n'a été changée pour rapprocher un chiffre.

**Pour Raphaël** : regarder S175 puis S176. Même ailier, même attaquant : le centre vaut plus quand l'attaquant est seul que quand un défenseur est sur lui. Puis S179 : l'attaquant fait ce que le centreur attendait.

## 8. Ce que le joueur voit, clubs adverses, exemples, cas limites

**Ce que le joueur voit** : un ailier qui lève la tête et centre quand un attaquant est bien placé. Jamais Q ni une chance de but.

**Clubs adverses** : même règle, mêmes conditions, à partir des seules positions visibles.

**Exemples** (chiffres de la section 3)

1. *Courant.* J1 est seul devant le but : la note passe de 0,022 à 0,082. Le centre bat une passe à 0,06, pas une attente à 0,12.
2. *Limite.* J1 est au duel et mal orienté : la remise reste meilleure, rien ne change.
3. *Le joueur se trompe.* Il demande beaucoup de centres avec un avant-centre faible de la tête, toujours marqué. L'ailier centre à cause de la consigne, le défenseur gagne les duels. Aucun message ne le lui dit : il le voit dans le match.

**Cas limites**

1. Aucun partenaire dans la surface : pas d'option centre (R177).
2. Pas de J2 : c_remise = 0, la tête va au but dès que c_tête dépasse 0, même faible. C'est ce que fait la Physique.
3. Le gardien peut être au ballon avant J : p_contact = 0 (R177). La note est négative.
4. Aucune chance de tir pour J1 : V(0) est presque nul. Au duel, si c_remise est nulle aussi, Q = Q_remise.
5. Porteur et J2 : inchangé. Selon R146, J2 n'est jamais le porteur.
6. J1 hors-jeu : ce n'est pas un candidat (R177).
7. J1 a une portée de tête sous 1 m (`ballon.hauteur_pied`) : il ne joue pas de la tête (R170). Prendre c_tête = 0.

## 9. Hors périmètre

- **La réussite du centre** (p_vol, J11-3) et le choix entre centre tendu, haut ou en retrait.
- **La reprise de volée** (R185) : à spécifier dès que la Recherche a une source.
- **La suite après J1** (R164) : le centre ne compte toujours pas la passe que J1 ferait après son contrôle, alors qu'une passe la compte.
- **Attendre pour centrer** : N* (R144) ne compare que des passes, jamais un centre à venir.
- Valeur de l'attente, seuil d'aile, appels dans la surface (R179), arrivée du ballon sur l'aile (R218).

## 10. Points sans source et questions pour la Recherche

| N° | Point sans source |
|---|---|
| L18-1 | J1 reprend le ballon exactement en Z_J, à sa hauteur de tête maximale ; dans la Physique, il peut le rencontrer un peu avant, plus bas |
| L18-2 | « Disputé » se lit sur A (R177), pas sur le test exact de la Physique, qui ajoute une marge : le compteur (e) mesure l'écart |
| L18-3 | Le centreur connaît la tête et le tir de son partenaire sans se tromper |
| L18-4 | La chance d'une tête repose sur 15 m/s, valeur provisoire (L15-7) |
| L18-5 | Dans le cas « pied », J1 peut encore valoir la remise immédiate, sans le temps ni le risque de sa passe |

Questions, par ordre d'utilité :

1. **Vitesse d'une tête au but** en match (déjà demandée : L15-7).
2. **Réussite d'un centre** selon la distance et la pression du centreur (J11-3).
3. **Premier geste après un centre reçu** : tête, reprise directe ou contrôle, en quelles parts ?
4. **Définition du « premier contact »** de la fiche 12 (F1), sur l'étude d'origine.

StatsBomb Open Data reste exclu (licence) ; T1, T2 et T4 de la fiche 12 ne servent ici que d'ordre de grandeur, jamais de réglage.

## À VALIDER PAR RAPHAËL

**A. Le centreur connaît-il parfaitement les qualités de son attaquant ?** Le doc ne le dit pas.

- **Option proposée** : oui. Ils s'entraînent ensemble, et c'est déjà ainsi que le moteur juge toutes les passes. Un bon joueur de tête attire donc plus de centres, ce qui donne un effet visible à ton recrutement.
- Autre option : il se trompe un peu, surtout avec une recrue. Plus riche, mais il faudrait alors l'appliquer à toutes les passes, avec une valeur à inventer.
