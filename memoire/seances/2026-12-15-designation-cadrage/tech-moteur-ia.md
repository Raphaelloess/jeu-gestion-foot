# tech-moteur-ia : R115, qui sort sur le porteur (désignation par le temps d'accès au point de cadrage)

## Tour 1

FAIT : R115 est codée comme la spécification la décrit : on prend le temps d'accès au point de cadrage, là où le porteur sera, avec deux rangs, le départage et le cas (e) relu. Un interrupteur réservé aux tests (`SansAccesAuPointDeCadrage`, plus la clé `acces_au_point_de_cadrage`) redonne exactement les empreintes d'avant. S63 et ses quatre variantes sont créées, les tests de sens 16 à 24 sont écrits, et six compteurs s'affichent dans `./simu match`. Les empreintes sont relevées et reportées, et `./simu verifier` passe : 1566 tests sur 1566.

FICHIERS :

Créés :
- `jeu/src/Match.Agents.Decision/SortirSurLePorteur.cs` : temps d'accès (P(t) borné coordonnée par coordonnée comme `borner_terrain` du programme, K(t) de R76, t_J au dixième près, départ arrêté), rangs, choix, cas (e) relu, compteurs (`CompteursDeLaDesignation`).
- `jeu/donnees/situations/s63.json`, `s63-sans-regle.json`, `s63-arret.json`, `s63-arret-sans-regle.json`, `s63-miroir.json`.
- `jeu/tests/Match.Agents.Decision/TestsDeLAccesAuPointDeCadrage.cs` : cas limite 12, tests 16 à 24, cas limites 2 et 3, interrupteur sur les situations et sur les matchs, compteurs.
- `jeu/tests/references/empreintes-avant-cadrage.json` : 121 situations en graine 1 et 5 graines de match, relevées avant le code.

Modifiés :
- `jeu/src/Match.Agents.Decision/LeDefenseurDesigne.cs` : branchement de R115 dans (a), (b), (c), (d) et du cas (e) relu, dans l'ordre (a), (b), (c), (e), (d) ; R106 seulement si R115 est éteinte.
- `jeu/src/Match.Agents.Decision/DecisionDesJoueurs.cs` : compteurs relevés à chaque pas.
- `jeu/src/Match.Agents/MoteurAgents.cs` : interrupteur et compteurs exposés.
- `jeu/src/Donnees/LectureDesSituations.cs` : règle `acces_au_point_de_cadrage`.
- `jeu/src/Match.Agents/ImpositionsDeLaSituation.cs` : vitesse du joueur « déplacé par la situation » (cas limite 12, voir les doutes).
- `jeu/src/Commande/Commandes/CommandeMatch.cs` : les six lignes de R115.
- `jeu/donnees/situations/s57-sans-compensation.json` et `s62-sans-compensation.json` : ces deux variantes éteignent aussi R115.
- `jeu/tests/references/empreintes-agents.json` et `jeu/LISEZMOI.md`.
- Tests adaptés :
  - empilement de l'interrupteur, ou R115 éteinte pour les tests qui décrivent R106 : `TestsDeLaCompensation`, `TestsDuDefenseurDesigne`, `TestsDuTacleEtDuDribble`, `TestsDesDuelsAuSol`, `TestsDuTacleSansObjet`, `TestsDeLaProtectionDeLAxe`, `TestsDeLAnticipation`, `TestsDuPorteur` (paramètre `sansAcces` de `Poser`), `TestsDuControleRate`, `TestsDesJoueursAuBallon`, `TestsDuReceveurVise`, `TestsDuTempsDeReaction`, `TestsDeLaLigneLueAuTemps` ;
  - nouvelles empreintes ou listes : `TestsDuBallonJoue`, `TestsDuTirEtDuGardien`, `TestsDesNotesDuPorteur`, `TestsDeLaDefenseDesTirs`, `TestsDeLaRetoucheDeLAxe`, `TestsDesSituations`, `TestsDeNettoyer`, `TestsDeLEtatDeLEtape2`.
- Les outils de relevé temporaires sont supprimés. `SansTacleNiDribble` n'est pas étendu.

### Empreintes

Matchs (R115 allumée ; entre parenthèses, avant) :

| Graine | Après R115 | Avant |
|---|---|---|
| 1 | `a00e.4f70.de3c` | `378c.c486.2da6` |
| 42 | `b318.a678.e3f9` | `5f64.729b.7f25` |
| 43 | `243a.f965.b0f1` | `4688.cbd5.6546` |
| 2026 | `9e48.17a1.bde0` | `17e3.28a7.5430` |
| 18 | `8708.c627.e00f` | `f75c.e36f.bc40` |

- Empreinte des réglages inchangée (`05d4.662e.9b13`).
- R115 éteinte seule : les 5 graines et les 121 situations retrouvent leur empreinte d'avant, caractère pour caractère.
- Avec `SansCompensation` en plus : `a31f.2919.28da` (graine 42) et `e392.8343.3336` (graine 18).
- `SansTacleNiDribble` avec `SansAccesAuPointDeCadrage` : `23da.9090.8cd2` et `bb27.28cf.bbce`.

Situations qui changent (16 sur 121, graine 1). Chaque fois, j'ai relevé pas par pas le premier écart : c'est une désignation, et tout ce qui précède est identique.

| Situation | Après R115 | Avant | Le premier écart |
|---|---|---|---|
| s14-courte | `62b3.83a7.b10f` | `03df.0889.d23d` | pas 74, B11 `coupe_ligne` au lieu de personne |
| s14-longue | `82de.417d.53cd` | `a751.4319.9e1e` | pas 123, B4 au lieu de B8 (porteur en course) |
| s24 | `55a1.73c0.2703` | `df21.82fa.404b` | pas 102, A8 sort : le porteur vient vers lui, à 11,3 m |
| s27 | `a7c1.833b.37cd` | `de83.f29d.5e57` | pas 92, A7 sort : porteur à 19,9 m, 5,6 m/s vers lui ; ensuite un tacle gagné au pas 120 et un dribble raté au pas 182 |
| s27-engagement | `871c.1b91.7304` | `4ef5.dc9a.ce05` | mêmes événements |
| s28 | `a5b5.dbe6.a971` | `9bfe.df2d.46e9` | mêmes événements |
| s29-loin | `1de7.20da.c423` | `6491.1923.6f84` | B4 sort au pas 6 (porteur à 2 m/s, 13,8 m) ; tacle manqué au pas 27 |
| s31 | `e501.d776.9704` | `750f.b785.6859` | B4 désigné dès le pas 1 ; tacle au pas 12 au lieu de 14 |
| s50-ballon-bas | `319a.0f9a.b300` | `a9df.88fd.acbd` | pas 11, A5 sort : course au point 4 m au plus, rayon du cran 1 ; tacle manqué au pas 25 |
| s50-cran-3 | `3c5e.9c7b.4585` | `f0eb.75b9.76a2` | A4 sort au pas 6 au lieu de 11 (course de 7,47 m) ; plus de duel |
| s55-fort | `2004.698f.36c3` | `20bc.4a35.c5dd` | pas 18, A7 prend la place de A10, dépassé, par le cas (e) relu ; plus de tacle au pas 22 |
| s55-sans-anticipation | `7487.d504.07c2` | `c5b2.2c84.f124` | mêmes événements |
| s56 | `a9b7.a210.3a61` | `97df.45b4.02fa` | B5 `coupe_ligne` au pas 6 ; passe coupée au pas 27, reprise par un tacle au pas 28 |
| s56-fort | `dc55.f9e0.1eb4` | `9d9d.73a0.855c` | même suite que s56 |
| s56-part | `2408.a8cb.da0f` | `90f7.9920.af6b` | B5 sort au pas 11 ; passe coupée au pas 22 |
| s62 | `80ad.96cd.ec30` | `5700.1878.2d85` | A4 au pas 2 au lieu de 4 |

- Inchangées : `s57` (`8ec6.b6cf.9b8e`), `s62-seul` (`b4ee.6ccf.ad2b`), `s57-sans-compensation` (`b34b.4097.4e94`) et `s62-sans-compensation` (`ea53.1492.2e61`), qui éteignent maintenant R115 aussi, et toutes les autres.
- Nouvelles :

| Situation | Empreinte |
|---|---|
| s63 | `51ab.75ff.3d12` |
| s63-sans-regle | `b884.df5f.89d9` |
| s63-arret | `43f3.8425.9609` |
| s63-arret-sans-regle | `43f3.8425.9609` (identique à `s63-arret`) |
| s63-miroir | `5944.1b49.084a` |

### Tests

Résultat réel de `./simu verifier` :

```
Tests réussis  : 1566
Tests en échec : 0

RÉSULTAT : TOUS LES TESTS PASSENT (1566 sur 1566).
```

Valeurs du programme (`designation_cadrage-sortie.txt`) retrouvées par le moteur :

| Scène | Ce que le moteur donne |
|---|---|
| S63 | A7 désigné au pas 1 (rang 2) ; A3 au pas 2 (cas (e) relu), puis aux pas 7, 12… 37 ; au pas 40, A3 en (37,88 ; 0,16), « cadrage », pas posé ; A7 posé en (46,75 ; 1,5) depuis le pas 28 |
| S63 sans-regle | A3 posé en (38 ; 0) depuis le pas 36, A7 depuis le pas 37 |
| S63 arret | A7 posé en (48 ; 0) depuis le pas 24, A3 en (46,75 ; 1,5) depuis le pas 28 |
| S57 | t de A4 = 15, t de A6 = 16 ; A4 à chaque désignation |
| S62 | t de A6 = 14, t de A4 = 21, course 8,00 ; au pas 2, A4 en 9 pas, rencontre (41 ; 0), A6 en 82 pas avec une course de 50,59 m (calcul « joueurs à leur poste », comme le programme) ; A6 au pas 1, A4 au pas 2, puis A4 ; poses (44,5 ; 0) et (45,25 ; 1,5) |
| S62 seul | A6 aux pas 1, 6… 36 |

Positions de S63 vérifiées à la main, sur les photos :
- B9 est en (50 ; 0) à l'arrêt dans la photo du pas 0, puis en (49,5 ; 0) à −5 m/s dans celle du pas 1.
- A3 rencontre le porteur en (40 ; 0) en 15 pas.

### Compteurs (des signaux, pas des cibles ; rien n'a été réglé)

Graine 42 :

| | R115 allumée | R115 éteinte (mêmes compteurs) |
|---|---|---|
| Cadreurs dépassés | 1967 sur 13210 pas en cadrage, **14,9 %** (Wilson à 95 % : 14,3 à 15,5) | 3279 sur 12168, **26,9 %** (Wilson : 26,2 à 27,7) |
| … dont avec un autre non dépassé à 15 m | 1827 | 3161 |
| Désignations au rang 2 | 724 | 0 |
| Relais par le cas (e) relu | 447 | 0 |
| Allers-retours | 84 | 26 |
| Test 23 | 0, CORRECT | sans objet |

- Le CEO avait trouvé 28 % (2989 sur 10681) en lisant le journal, avec le ballon comme repère. Mes compteurs prennent le porteur, la marge `compensation.marge` et l'état photographié : 26,9 % sur le même match.
- Les intervalles de Wilson supposent des pas indépendants. Ici, les pas d'un même match se suivent et se ressemblent : l'intervalle réel est plus large.

Graine 18 :

| | R115 allumée | R115 éteinte |
|---|---|---|
| Cadreurs dépassés | 1976 sur 13324, **14,8 %** (Wilson : 14,2 à 15,4) | 3596 sur 12630, **28,5 %** (Wilson : 27,7 à 29,3) |
| … dont avec un autre non dépassé à 15 m | 1823 | non relevé |
| Désignations au rang 2 | 742 | 0 |
| Relais par le cas (e) relu | 466 | 0 |
| Allers-retours | 78 | 22 |
| Test 23 | 0 | sans objet |

Dans `./simu match`, la ligne R106 « Relais de compensation » n'est plus affichée quand R115 est allumée : le cas (e) relu remplace ce relais.

### Ce qui change dans un match (des signaux)

| | Graine 42, avant | Graine 42, après | Graine 18, avant | Graine 18, après |
|---|---|---|---|---|
| Buts | 35 | 39 | 50 | 38 |
| Tirs | 134 | 110 | 145 | 105 |
| Tirs contrés | 30 | 12 | 26 | 16 |
| Tirs ouverts | 126 | 108 | non relevé | 102 |
| Duels au sol | 41 | 42 | 40 | 49 |
| Tacles sans objet | 9 | 11 | 10 | 25 |
| Allers-retours de la désignation | 26 | 84 | 22 | 78 |

Autres chiffres :
- Graine 42 : tacles 26 → 26 ; dribbles seuls 15 → 16 ; passes 1500 → 1452, dont contrées 34 → 46 ; durée 71 minutes ; mi-temps au pas 21375.
- Graine 42 : une seconde avant le tir, aucun défenseur dans le triangle dans 89,1 % des tirs (90,3 % avant).
- Graine 18 : passes interceptées 160 → 206.

À lire par `design-tactique` et `design-equilibrage` :
- beaucoup moins de tirs contrés ;
- des tirs encore plus souvent ouverts ;
- des allers-retours de la désignation triplés ;
- plus de tacles sans objet sur la graine 18.

### Doutes et écarts

1. **Spécification contre programme sur S63 arret-sans-regle.** La spécification et le test 17 attendaient « A3 désigné vers le pas 18, à la main ». Le programme (« pas 1 : A7 » seulement) et le moteur disent : A3 n'est jamais désigné. Quand A3 arrive à 8 m du porteur, A7 n'est plus dépassé (u ≤ 51) : il n'y a pas de cas (e), et A3, couvreur, est écarté du choix de période. J'ai suivi le programme ; la description du fichier dit l'écart. Conséquence : `s63-arret` et `s63-arret-sans-regle` ont la même empreinte, donc l'écart du point 106 (le milieu qui passe au travers du porteur) ne se voit pas dans cette scène. À relire par `design-tactique`.
2. **Vitesse d'un joueur « déplacé par la situation » (demande (b), cas limite 12).** Le code d'avant donnait la vitesse du déplacement écrit dès le premier pas du glissement (7 m/s au pas 1 de S62). Le cas limite 12 et S63 (« pas 1 : porteur à l'arrêt ») demandent le déplacement du pas d'avant divisé par 0,1 s. Je l'ai changé : nulle au premier pas, puis la vitesse du glissement. Cela ne change aucune empreinte d'avant. Un test de la tâche 2.1 (point 5), qui attendait la vitesse dès le premier pas, est adapté et commenté.
3. **P(t) aux lignes.** J'ai suivi la lecture du programme (`borner_terrain`) : on borne coordonnée par coordonnée. Un porteur qui sort par le côté continue donc le long de la ligne. La phrase de la spécification (« s'arrête sur la ligne ») peut se lire comme un arrêt complet.
4. **Égalité de temps.** Je compare t_J sans tolérance, sur des multiples de 0,1 s. Le programme ajoute 1e-9. Aucun écart relevé.
5. **Choix de mesure non tranchés par la spécification.**
   - Un aller-retour ne compte que s'il y a un désigné des deux côtés : « personne » ne compte pas.
   - « À 15 m du ballon » se mesure depuis la position du ballon dans la photo.
   - « En cadrage » se lit sur le motif de la cible du désigné.
6. **Cinq tests ont changé pour une raison liée à R115 (aucun sans raison).**
   - `R80_S50_Cran3_Tacle` : A4 sort au pas 6 et ne tacle plus. Le test d'avant tourne avec R115 éteinte, la nouvelle conduite est vérifiée à côté.
   - `Anticipation_11_Preneur` : B5, posé à la main en (90 ; −4,5), atteint le point de cadrage en 7,5 m. Il devient désigné et perd son rôle de preneur. La seconde moitié du test, qui teste R104, se joue R115 éteinte, et la désignation est vérifiée à part.
   - `S29_Loin` et `S31` (TestsDuDefenseurDesigne) : B4 sort plus tôt.
   - `R114_NonRegression` : les empreintes de s31 et s50-cran-3 sont mises à jour, sans tacle sans objet.
7. **Mon propre test 22 de S62.** Il attendait 82 pas pour A6 sur la photo du moteur ; il obtient 81, parce que A6 a déjà fait un pas. Le programme calcule « joueurs à leur poste » : le test pose donc A6 et A4 à leur poste pour retrouver 82 et 50,59 m, et vérifie aussi les 81 pas du moteur.
8. **Hors de ma spécialité.**
   - `specs/moteur-de-match/01-etapes-1-2.md` cite encore l'empreinte `a9df.88fd.acbd` de s50-ballon-bas (point 105), et sa table S62 décrit A4 au pas 4 (R106 seule).
   - Ce fichier de spécification apparaît modifié dans le dépôt. Je n'y ai pas touché : c'est le travail de `design-tactique`.

COMMENT VÉRIFIER :
```
Commande à copier : cd jeu puis ./simu verifier
Ce que tu dois voir : RÉSULTAT : TOUS LES TESTS PASSENT (1566 sur 1566).
Si tu vois autre chose : copie le message et donne-le au CEO.
```
```
Commande à copier : ./simu situation s63 --graine 1
Ce que tu dois voir : Empreinte : 51ab.75ff.3d12 et « 40 pas simulés, 3 événements. ». Dans la page, au pas 1 le rond 7
  (derrière le carré 9) est en « cadrage » ; au pas 2 (00:00) c'est le rond 3, plus bas, qui passe en « cadrage » et le 7
  en « couverture » ; à 00:04 le 3 est presque posé à 2 m devant le 9, le 7 posé en couverture. Aucune ligne « duel ».
  Puis ./simu situation s63-sans-regle --graine 1 : empreinte b884.df5f.89d9, le 3 ne sort qu'au pas 11.
Si tu vois autre chose : copie le message et donne-le au CEO.
```
```
Commande pour rejouer le match de la graine 42 : ./simu match --graine 42 (puis ./simu rejouer --graine 42 pour la page)
Minute à regarder : le tout début ; au pas 7 (00:00)
Ce qu'on doit voir : dans le Terminal, Empreinte : b318.a678.e3f9, puis le bloc « Défenseur qui sort sur le porteur (R115) »
  avec « Cadreurs dépassés … : 1967 sur 13210 pas en cadrage (14,9 %) » et la ligne du test 23 « 0, attendu 0. CORRECT ».
  Dans la page, au pas 7 le carré 10 sort (« cadrage ») et le carré 7 couvre (« couverture »).
```

À VALIDER PAR RAPHAËL :
- Le point 106 (le milieu qui passe au travers du porteur, S63 arret) et les points 107 à 111 de R115 restent ouverts, avec leurs valeurs sans source, inchangées.
- L'écart de S63 arret-sans-regle (doute 1) est à trancher par `design-tactique` : la scène attendue (« A3 vers le pas 18 ») ne se produit pas.

CE QUI RESTE :
- Pas de commit : c'est au CEO.
- La spécification n'est pas retouchée : citations d'empreintes, table de S62, test 17 « arret-sans-regle ». Ce n'est pas ma spécialité.
- La part de cadreurs dépassés (14,9 %), les allers-retours triplés et la chute des tirs contrés sont des signaux pour `design-tactique` et `design-equilibrage`. Je n'ai rien réglé.
- Aucun fait de ce rapport ne vient de la mémoire utilisateur.
