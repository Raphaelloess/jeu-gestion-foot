# tech-moteur-ia : tâche 2.2a2 (rapport rendu, mot pour mot ; lancé sur Opus)

FAIT : R75 et R76 sont construits dans Match.Agents.Décision. Toutes les valeurs visées sont atteintes, sans aucun réglage touché. Les tests passent : 965 sur 965 (942 au départ).
La graine 42 donne deux fois `5b0f.ac0e.8649`. Le lot de 100 dit « anomalies techniques : 0 ». `jeu/sorties/` est vidé et aucun paquet n'a été ajouté. `defense.py` répond « aucun écart ».

**Valeurs obtenues (graine 1)**
- **s29** : B4 est désigné au pas 1 et cadre aux pas 1, 6, …, 56, note 0,34. Il est à 0,55 m du porteur au pas 17 (au plus près) et à 1,78 m au pas 60, toujours devant le porteur.
- **s29-loin** : B4 n'est jamais désigné et reste immobile ; le porteur est à 9,00 m au pas 30.
- **s30-pressing-1** : cadrer 0,325, presser 0,110 ; B4 reste en (57 ; 0) avec le motif `cadrage`.
- **s30-coupe** : couper 0,3875, cadrer 0,325, presser 0,148 ; B4 se pose en (62 ; 0) au pas 14.
- **S30 au cran 5** : presser 0,410, B4 presse.
- **S31** : personne n'est désigné au pas 1, B4 cadre au pas 6 ; les distances des pas 1 à 13 sont celles du tableau.
- **S05, S06, S36** : les désignations ne retiennent personne et les empreintes ne changent pas.

**Preparer** : la boucle l'appelle à chacun des pas des quatre situations (le placement joue, aucune Décision de remplacement) ; le test le prouve. Les treize valeurs `defense.*` ne sont plus déclarées non lues : la liste passe de 49 à 36, et seulement elles.

**Hors de mon rôle, à faire relire par le CTO** :
- Les motifs `cadrage`, `coupe_ligne` et `pressing` étaient encore refusés par la Physique, comme « étape 2 non construite » ; je les ai acceptés (`ListeDActions`, `ControleDesActions`).
- La photo porte maintenant le motif de chaque joueur : la règle T1 en a besoin.
- La durée de course de R57 est rangée dans Match.Agents.État ; la Physique l'appelle, pour un résultat identique.

**S26** : T12 dit « inchangé ». Le constat de la spécification (hors-jeu, coup franc du 4 vers le gardien) ne bouge pas. Mais après le retour du gardien, le 10 bleu sort sur le 4 : 20 événements au lieu de 16. Je ne me suis pas arrêté ; à trancher.

**Lot** : SOU-C4a passe au rouge (3 paquets sur 10, l'écart change de signe). Je n'ai rien réglé ; c'est à signaler à `design-equilibrage`.

| Situation | Avant → après | Raison / constat |
|---|---|---|
| s14-courte | 4a6a.ddb3.8a01 → 2337.aebd.2b25 | Sorties défensives ; passe du six mètres identique ; à remesurer sur 200 graines (T12) |
| s14-longue | 06e3.fc39.ded4 → 1167.346f.9b27 | Idem ; le contrôle du 10 au pas 231 (2.1c) n'a plus lieu |
| s22 | 52d0.b087.0fa1 → 09ca.8318.ad35 | Mêmes événements ; A10 cadre B6 après l'interception (pas 21) : constat T12 |
| s24 | 4118.fda6.907d → 405e.3122.541f | Remise identique (même pas) ; ensuite A8 contre le tir de B7 (pas 160) |
| s26 | 2e4b.bfc3.688a → dcb2.aaed.72e1 | Constat inchangé ; la suite change, voir plus haut |
| s27 | f524.dc68.7066 → f4d8.d636.9d2d | Inchangé jusqu'au coup d'envoi ; A7 cadre B11, tir au pas 193 au lieu de 188 |
| s27-engagement | cb16.d860.d2f9 → 9deb.002a.ae16 | Mêmes événements ; A7 cadre après l'engagement |
| s29, s29-loin, s30-coupe, s30-pressing-1 | — → 9b11.1465.fd9d, 6491.1923.6f84, a54e.74d5.1e17, 16d1.1bdd.5819 | Nouvelles |

Les 49 autres situations sont inchangées, empreinte identique avant et après : immobile, s01 (×3), s02, s03, s03-b, s04, s05 (×4), s06 (×2), s07 (×2), s08, s09 (×2), s10 (×2), s11, s12 (×2), s13 (×2), s15 (×2), s16, s17, s18 (×2), s19 (×2), s20 (×2), s21 (×2), s23, s25, s25-passe, s28, s36, s40, s41, s42 (×4).

**Les 14 lignes du lot** (avant → après) :
- SOU-C1 : vert 10/10 → vert 10/10 (+8,56 → +7,99)
- SOU-C4a : vert 10/10 → **rouge 3/10** (−20,35 → +6,82)
- SOU-C4b : rouge 9/10 → vert 10/10 (+1,20 → +3,78)
- SOU-C5a : vert → vert (+8,58 → +4,58)
- SOU-C5b : rouge 6/10 → rouge 8/10 (+0,25 → +0,56)
- SOU-C6a : vert → vert (+3,97 → +2,39)
- SOU-C6b : vert → vert (−8,74 → −7,86)
- SOU-C6c : vert → vert (−0,36 → −0,30)
- SOU-C9 : vert → vert (+9,21 → +7,93)
- NSO-C2 : vert → vert (−6,22 → −4,71)
- EXE-F1 : vert → vert (+9,52 → +11,49)
- EXE-F2a : vert → vert (−7,43 → −7,87)
- EXE-F2b : vert → vert (−14,22 → −13,12)
- EXE-F3 : vert → vert (+13,51 → +12,07)

Total : 12 sur 14 avant, 12 sur 14 après ; anomalies techniques 0 et 0. Hors compte : 137,3 tirs par match → 64,9.

Nouvelles références des matchs : graine 1 `dee6.2278.9697`, graine 42 `5b0f.ac0e.8649` (23 buts, 6 à 17), graine 43 `4565.095d.6e70`, graine 2026 `9b3f.c249.a4dc`.

FICHIERS (dans /home/user/jeu-gestion-foot/jeu/) :
- Créés : src/Match.Agents.Decision/LeDefenseurDesigne.cs, src/Match.Agents.Decision/ReglagesDeLaDefense.cs, src/Match.Agents.Etat/DureeDeCourse.cs, tests/Match.Agents.Decision/TestsDuDefenseurDesigne.cs, donnees/situations/s29.json, s29-loin.json, s30-pressing-1.json, s30-coupe.json, donnees/tactiques/base-442-{hauteur-1,hauteur-5,ligne-1,ligne-5,compacite-1,compacite-5}-pressing-1.json.
- Modifiés : src/Match.Agents.Decision/DecisionDesJoueurs.cs ; src/Match.Agents.Etat/ (EtatDuMatch.cs, PhotoDeLInstant.cs, ListeDActions.cs, ControleDesActions.cs) ; src/Match.Agents.Physique/CourseAuBallon.cs ; src/Match.Agents/ (MoteurAgents.cs, ImpositionsDeLaSituation.cs) ; les six situations s05-* et s06-* ; tests/references/empreintes-agents.json ; huit fichiers de tests ; LISEZMOI.md.

COMMENT VÉRIFIER :
```
Commande à copier : ./simu verifier
Ce que tu dois voir : RÉSULTAT : TOUS LES TESTS PASSENT (965 sur 965).
Commande à copier : ./simu situation s29 --graine 1
Ce que tu dois voir : Empreinte : 9b11.1465.fd9d ; le carré 4, « Motif : cadrage », vient devant le rond 7 puis recule avec lui, à moins de 2 m.
Commande à copier : ./simu situation s30-coupe --graine 1
Ce que tu dois voir : Empreinte : a54e.74d5.1e17 ; le carré 4, « Motif : coupe_ligne », se pose en (9,50 ; 0,00) au pas 14.
Commande pour rejouer le match de la graine 42 : ./simu rejouer --graine 42
Minute à regarder : 00:01 (pas 16)
Ce qu'on doit voir : le carré jaune 6 sort sur le porteur bleu, « Motif : cadrage ».
Si tu vois autre chose : copie le message et donne-le au CEO.
```

À VALIDER PAR RAPHAËL :
- Le tireur qui tient le ballon avant de jouer sa remise n'est pas un porteur pour la défense (T4, lu par moi).
- Une désignation posée dans l'état est obéie par la Décision : c'est voulu par le point 6 du plan.

CE QUI RESTE :
- Pas fait, comme demandé : R77 à R86, les tacles, `s30-pressing-5`, S36 à S38.
- s29 joue `base-442` pour B : la tactique d'agressivité au cran 1 est à créer par la tâche 2.3c.
- Pour `design-technique` : la spécification écrit « presser 0,27 au plus » dans S29 ; à la désignation du pas 16, presser vaut 0,291, toujours sous 0,34 (le choix ne change pas).
- Le constat de S14 est à recompter sur 200 graines (Qualité).
- Rien n'est vérifié sur le Mac.

---
Note du CEO : vérifié : 965 sur 965 ; graine 42 deux fois `5b0f.ac0e.8649` ; factice `2bc9.97be.63b1` ; s29 `9b11.1465.fd9d`, s30-coupe `a54e.74d5.1e17`, s26 `dcb2.aaed.72e1` ; s16 et s42 inchangées ; 36 noms non lus ; `defense.py` : aucun écart ; aucune copie temporaire restante.
