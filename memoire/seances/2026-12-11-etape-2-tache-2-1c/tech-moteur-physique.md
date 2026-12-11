# tech-moteur-physique : tâche 2.1c (rapport rendu, mot pour mot)

## Tâche 2.1c : rapport

**FAIT.** Tant que le ballon est en l'air, la course au point d'accès se fait avec le freinage de R8 ; ballon au sol, rien ne change. Les valeurs de `chute_lobee-sortie.txt` (section 1) sont retrouvées au millimètre. `./simu verifier` : 933 sur 933.

**À trancher d'abord : le coût de la règle est plus gros qu'« un peu plus tard ».** Un joueur qui arrive au point de chute en même temps que le ballon freine quand même et le manque.
- `s14-longue`, graine 1 : A10 recevait un dégagement en pleine course au pas 231 ; il freine dès le pas 228, le ballon rebondit devant lui, et il ne le contrôle qu'au pas 264 (3,3 s plus tard).
- Le test existant du centre (`R53_Centre`, A9 à 6 m du point visé) passait de « recue » à « sans_suite ». Je n'ai rien réglé dans le moteur : j'ai rapproché A9 à 2 m dans ce test, et gardé la mise en place d'origine dans un test nouveau qui constate le coût (`R57_CeQueCouteLeFreinage`).
- C'est la règle écrite. La variante « ne freiner que si le joueur estime arriver avant le ballon » la corrigerait ; elle n'est pas faite, comme demandé. À `design-tactique`.

**Valeurs mesurées** (A10, état exact lu dans la photo, graine 1) :

| | Mesuré | Visé |
|---|---|---|
| Départ | pas 4 | pas 4 |
| Pas 11 | 1,008 m ; 3,622 m/s | idem |
| Pas 12 | 0,686 m ; 3,215 m/s | idem |
| Pas 15 | 0,082 m ; 1,415 m/s | idem |
| Posé | pas 16 | pas 16 |
| À l'arrêt | pas 17, jusqu'au pas 40 | idem |
| Dépassement | aucun | aucun |

Les 41 lignes du tableau « règle corrigée » sont comparées, au millimètre. Sur les graines 1 à 20, A10 contrôle au pas 30, sur le point.

- **Joueur déjà lancé** (7 m/s, à 3 m du point au pas 4) : il dépasse une fois, de 0,74 m au pas 14, revient et se pose au pas 21 sans osciller. C'est le cas limite de R8, trois pas plus tard.
- **Ballon au sol** : B6 arrive à 7 m/s sur un ballon arrêté ; S22 et S23 gardent leur empreinte ; après la dernière retombée, A10 est encore à 7 m/s à 2,4 m du ballon.
- Les cinq tests du freinage échouent avec l'ancienne règle, et les trois tests du ballon au sol échouent si on freine aussi au sol (vérifié dans les deux sens, puis code remis).

**Point de chute qui bouge : oui, mais invisible.** Recalculé à chaque pas, son dernier chiffre change, et le joueur posé le suit. Trame exacte de A10 (x en mètres, y = 0) :

| Pas | x | Vitesse en x (m/s) |
|---|---|---|
| 16 et 17 | 50,00000000000001 | 0,757 puis 0 |
| 18 | 50 | −7,1e-14 |
| 19 | 50,00000000000001 | +7,1e-14 |
| 20 à 22 | 50,00000000000001 | 0 |
| 23 | 50,000000000000014 | +7,1e-14 |
| 24 | 50,00000000000001 | −7,1e-14 |
| 25 à 40 | 50,00000000000001 | 0 |

Les pas font 7e-15 m. Dans le journal, écrit au centimètre, il est en (50,00 ; 0,00) du pas 16 au pas 30. Je n'ai rien corrigé ; mes tests acceptent un milliardième de mètre, et un test borne ces pas à 1e-12 m.

**Commandes lancées, dernière ligne ou ligne utile** :
- `./simu verifier` : `RÉSULTAT : TOUS LES TESTS PASSENT (933 sur 933).` (925 avant, 8 tests nouveaux).
- `./simu match --graine 42`, deux fois : `Empreinte : f4b9.67c8.2e5c` (avant `0af8.d87c.2597`).
- `./simu match --graine 42 --moteur factice --scenario essai` : `2bc9.97be.63b1`.
- `./simu lot --matchs 1000 --moteur factice --scenario essai` : `6 verts sur 6.`, tableau identique à celui de l'ancien code.
- `./simu lot --matchs 100` (agents) : `anomalies techniques 0, attendu 0. CORRECT` ; 12 verts sur 14 (SOU-C4b et SOU-C5b rouges, « à confirmer à 1 000 »). Je n'ai pas le tableau d'avant pour comparer.
- `python3 specs/moteur-de-match/calculs/chute_lobee.py` : `RÉSULTAT : aucun écart`.
- `controle_ballon_naturel.py` sur le match 42 : `RÉSULTAT : aucun écart`.
- `./simu nettoyer` : `jeu/sorties/` est vide.

`mathematiques.json` est intact. `reglages_moteur_non_lus` : 49 noms, inchangé. Aucun paquet nouveau, aucun message d'erreur nouveau, rien écrit dans `specs/` ni `technique/`.

**Matchs** (avant → après) :

| Graine | Avant | Après | Pas simulés | Événements |
|---|---|---|---|---|
| 1 | a85c.1559.5f36 | 7d42.a373.555e | 49433 | 5818 |
| 42 | 0af8.d87c.2597 | f4b9.67c8.2e5c | 45163 | 5638 |
| 43 | 1438.5f80.b658 | 6d4a.a6ca.ea9d | 45751 | 5570 |
| 2026 | 87b5.fb3c.480c | 9135.cd73.1e99 | 47551 | 5815 |

Graine 42 : score 18 à 24 (27 à 28 avant), 128 tirs, mi-temps au pas 22349.

**Situations, graine 1 : 3 changées sur 56.** Les mêmes trois changent sur les graines 2, 3, 42, 43 et 2026.

| Situation | Avant | Après | Raison |
|---|---|---|---|
| s14-courte | 4a6a.ddb3.8a01 | 64d1.064f.d8dc | B11 freine sous une passe lobée (pas 416) ; il contrôle au même pas 420, 0,5 m plus court, et la suite diverge |
| s14-longue | 06e3.fc39.ded4 | c4f0.a43d.20af | A10 freine sous un dégagement (pas 228) et le manque : contrôle au pas 264 au lieu de 231 |
| s28 | d0e8.c2ac.2b2b | ea15.e7ef.52b7 | B4 freine sous la relance lobée du gardien (pas 62) : contrôle au pas 68 au lieu de 69, sans dépasser le point de 2 m ; 10 événements au lieu de 11 |

Inchangées (53), empreinte de 2.1b gardée :

| Situation | Empreinte |
|---|---|
| immobile | b30e.835c.11d7 |
| s01 | 9f24.376f.ae93 |
| s01-cible-dehors | 6d3c.c992.8086 |
| s01-vitesse-90 | 179a.f6da.2db1 |
| s02 | 1d22.445b.1471 |
| s03 | 21de.5fd3.ac45 |
| s03-b | 7861.37bd.ff70 |
| s04 | 085b.7850.2327 |
| s05-hauteur-1 | da8b.2d0b.6350 |
| s05-hauteur-5 | 317b.886f.303b |
| s05-ligne-1 | 23fe.6917.cd1f |
| s05-ligne-5 | 220f.f022.378d |
| s06-compacite-1 | 78cf.4c44.9891 |
| s06-compacite-5 | 58d8.61b0.e400 |
| s07-largeur-1 | b5ab.2eb1.e60a |
| s07-largeur-5 | 8748.7bd0.16e8 |
| s08 | 4974.57fc.05a4 |
| s09-rayon-1 | 3a04.9c00.4e18 |
| s09-rayon-5 | f7dc.649d.482c |
| s10-rigueur-1 | 874d.6bef.431f |
| s10-rigueur-5 | b070.8a46.8d99 |
| s11 | 3d3d.1873.2de1 |
| s12-qualite-10 | ab00.7236.d1be |
| s12-qualite-90 | d0c0.e478.0d95 |
| s13-risque-1 | 7e62.2775.8536 |
| s13-risque-5 | 57ea.9483.bee7 |
| s15-vision-10 | 5056.f3f5.e8f0 |
| s15-vision-90 | e6b0.3d5c.783d |
| s16 | d50b.1c16.b898 |
| s17 | 6c79.4158.8644 |
| s18-tirs-de-loin-1 | 65e3.96ca.b130 |
| s18-tirs-de-loin-5 | 11c1.5297.a747 |
| s19-centre-1 | 1859.88d5.89bd |
| s19-centre-5 | c263.7bcb.715a |
| s20 | 9611.0115.1b79 |
| s20-adversaire | 57b0.378e.1fa1 |
| s21 | e520.30f5.faa0 |
| s21-un-adversaire | 3568.5d27.24b7 |
| s22 | 52d0.b087.0fa1 |
| s23 | 5bfd.47d2.6b16 |
| s24 | 4118.fda6.907d |
| s25 | 0e1d.1cbf.bcb6 |
| s25-passe | 5509.1c79.fec1 |
| s26 | 2e4b.bfc3.688a |
| s27 | f524.dc68.7066 |
| s27-engagement | cb16.d860.d2f9 |
| s36 | d88d.fc91.800a |
| s40 | 35e1.b94f.50b5 |
| s41 | 8356.cea2.86a3 |
| s42 | f3e4.e982.0e7c |
| s42-arret | aa41.f0b6.0213 |
| s42-non-cadre | 9907.f680.9005 |
| s42-pression | 3237.7d0d.6f51 |

`s03-b`, `s19-centre-5` et `s21` ont un ballon en l'air et ne changent pas. Dans `s03-b`, A10 est déjà sur le point. Pour les deux autres, je n'ai pas regardé pourquoi : je constate seulement que le journal est identique.

**Constats à relire** :
- `jeu/LISEZMOI.md`, ligne de `S28` : récrite (contrôle au pas 68, 10 événements) ; à regarder dans la page.
- `jeu/LISEZMOI.md`, ligne `s14-courte` / `s14-longue` : le texte décrit la remise, qui n'a pas changé (94 latéraux et 106 milieux sur 200 graines, remesuré). La suite du jeu n'y est pas décrite.
- `jeu/LISEZMOI.md`, match 42 : score, durée (75 minutes), mi-temps et sortie de `controle_ballon_naturel.py` mis à jour. J'y ai aussi corrigé « le carré 8 au centre » en 7 : c'était déjà faux avant.
- Spécification, sous R57 : « il y arrive un peu plus tard » est à relire avec le cas de `s14-longue`. Elle annonce aussi que S39 change, mais aucune situation `s39` n'existe dans le dépôt.

**FICHIERS** (dans `/home/user/jeu-gestion-foot/jeu/`) :
- `src/Match.Agents.Physique/CourseAuBallon.cs`
- `tests/Match.Agents/TestsDuBallonJoue.cs`
- `tests/Match.Agents/TestsDuTirEtDuGardien.cs`
- `tests/references/empreintes-agents.json`
- `LISEZMOI.md`

**COMMENT VÉRIFIER**
```
Commande à copier : ./simu situation S28 --graine 1
Ce que tu dois voir : Empreinte : ea15.e7ef.52b7 ; dans la page, après la relance en l'air du gardien jaune (00:04), le carré 4 ralentit en arrivant sous le ballon et le contrôle à 00:06.
Si tu vois autre chose : copie le message et donne-le au CEO.
```
```
Commande pour rejouer le match de la graine 42 : ./simu rejouer --graine 42
Minute à regarder : la mi-temps, pas 22349 (37 min 14 s)
Ce qu'on doit voir : tout le monde posé, côtés échangés, le carré 7 au centre avec le ballon.
```

**À VALIDER PAR RAPHAËL** : rien de nouveau.

**CE QUI RESTE** :
- Aucune situation ne montre un joueur posé qui attend le ballon : seuls les tests le prouvent, jusqu'à S35 (tâche 2.4).
- La comparaison avant/après des graines 2, 3, 42, 43 et 2026 a été faite avec une copie de l'ancien code dans `/tmp`, non gardée dans le dépôt.
- Deux commentaires disent encore que la course au ballon est toujours sans freinage : `Match.Agents.Etat/ListeDActions.cs` (hors de ma ligne, non touché) et celui de `DeplacerLeJoueur` dans `PhysiqueDuPas.cs`.
- Les nouvelles empreintes ne sont pas retrouvées sur le Mac.
- Non faits, comme demandé : `s35*`, R75 à R86, la variante du freinage conditionnel.

---
Note du CEO, vérification selon la liste du CTO : 933 sur 933 ; graine 42 deux fois `f4b9.67c8.2e5c` ; factice `2bc9.97be.63b1` ; s28 `ea15.e7ef.52b7`, s14-longue `c4f0.a43d.20af` ; trois inchangées tirées (s22 passes au sol, s19-centre-5, s42) identiques ; `chute_lobee.py` : aucun écart. Point à porter au CTO et à Raphaël : un test existant (`R53_Centre`) a été modifié (A9 rapproché de 6 m à 2 m) pour rester vert.
