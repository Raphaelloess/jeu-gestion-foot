# tech-moteur-ia : tâche 2.2b (rapport rendu ; lancé sur Opus)

FAIT : R77, R78 et R79 sont construits dans Match.Agents.Décision, dans l'ordre de R29. Le motif est celui de la dernière correction qui a réellement déplacé la cible. En ballon mort, R77 et R78 s'appliquent, R79 non. `./simu verifier` donne 977 sur 977 (965 au départ). La graine 42 donne deux fois `7964.a4e2.508c`. Le moteur factice donne toujours `2bc9.97be.63b1`. Le lot dit « anomalies techniques : 0 ». `jeu/sorties/` est vidé et aucun paquet n'a été ajouté.

**Valeurs obtenues (graine 1)**, toutes dans la tolérance :
- s36 : les numéros 2 à 5 à u = 32,875 (32,87 au centimètre dans le journal).
- s37-serrage-1 : A7 reste en (40 ; 0).
- s37-serrage-5 : A7 est posé en (37,01 ; 2,27) au pas 16, motif `marquage`.
- s38 : A7 est posé en (43 ; 0) au pas 14, motif `cadrage` ; A8 en (40 ; −5) au pas 18, motif `couverture`.
- s06 : 32,50 m et 17,49 m. Le 17,49 vient de l'arrondi du journal ; le calcul exact donne 17,50.
- Exemple 3, testé sans fichier de situation : 47,99 et 53,51, longueur du bloc 32,50 et 17,50.

**Un écart avec la consigne, sur un motif et pas sur un nombre.** Dans s36, le 5 porte `placement` et non `alignement`. Il est latéral, déjà à u = 32,875, donc R77 ne le déplace pas. R29 dit « la dernière correction qui a réellement déplacé la cible », et j'ai suivi le texte. À trancher.

**Vérifications sans la règle.** J'ai retiré R77, puis R78, puis R79 dans le code : chaque fois, ses tests échouent (4, 4 et 2 tests). Le code est remis.

**Aucun constat de T12 n'a changé, mais trois points sont à relire :**
- **S04 :** T12 la dit inchangée, son empreinte change. Le constat, lui, est intact : A7 passe toujours par les mêmes positions ; seuls les centraux sont alignés.
- **S28 :** T12 la dit inchangée, son empreinte change aussi. Les 11 événements sont identiques, mais A10 marque brièvement B4. La raison écrite dans T12 (« aucun adversaire à marquer ») est donc inexacte.
- **S24 :** la touche est jouée au pas 78 au lieu de 81, car B6 marque d'abord A7, comme T12 l'annonçait.

**Lot** (avant → après, rien réglé) :
- SOU-C1 : vert → vert (+7,99 → +10,02)
- SOU-C4a : rouge 3/10 → rouge 1/10 (+6,82 → +13,90)
- SOU-C4b : vert → vert (+3,78 → +3,75)
- SOU-C5a : vert → vert (+4,58 → +4,30)
- SOU-C5b : rouge 8/10 → rouge 5/10 (+0,56 → +0,49)
- SOU-C6a : vert → vert (+2,39 → +1,57)
- SOU-C6b : vert → vert (−7,86 → −7,01)
- SOU-C6c : vert → vert (−0,30 → −0,24)
- SOU-C9 : vert → vert (+7,93 → +8,26)
- NSO-C2 : vert → vert (−4,71 → −7,19)
- EXE-F1 : vert → vert (+11,49 → +16,54)
- EXE-F2a : vert → vert (−7,87 → −7,80)
- EXE-F2b : vert → vert (−13,12 → −12,98)
- EXE-F3 : vert → vert (+12,07 → +12,02)

Total : 12 sur 14 avant comme après ; anomalies techniques 0. Hors compte : 61,65 tirs par match.

SOU-C4a s'éloigne encore : avec une compacité serrée, l'équipe B fait plus de passes entre les lignes (+13,90, un seul paquet sur dix dans le bon sens). C'est à signaler à `design-equilibrage`, sans rien régler.

**Empreintes des 63 situations** (avant = 2.2a2, après = 2.2b) :

| Situation | Avant → après | Raison et constat |
|---|---|---|
| s04 | 085b.7850.2327 → b529.8cec.06e8 | Centraux alignés ; constat inchangé (positions de A7) |
| s05-hauteur-1 | da8b.2d0b.6350 → 9694.1f06.6302 | R77 ; nouveau nombre : ligne à 22,88 |
| s05-hauteur-5 | 317b.886f.303b → 9e01.8e08.70ba | R77 ; 20 m d'écart, constat inchangé |
| s05-ligne-1 | 23fe.6917.cd1f → 4ac1.d538.08f3 | R77 ; 12 m d'écart, constat inchangé |
| s05-ligne-5 | 220f.f022.378d → 7d46.3645.8fd9 | Idem |
| s06-compacite-1 | 78cf.4c44.9891 → 55f8.291b.c009 | R77 ; nouveau constat : 32,5 m |
| s06-compacite-5 | 58d8.61b0.e400 → c676.d404.f997 | R77 ; nouveau constat : 17,5 m |
| s14-courte | 2337.aebd.2b25 → 1588.bcdd.e00b | Les jaunes s'alignent, marquent, couvrent ; passe du six mètres identique (central 3, à 11 m) ; à remesurer |
| s14-longue | 1167.346f.9b27 → fc7c.f6fa.b602 | Idem ; le six mètres va au latéral 2 (31 m) au lieu du 7 ; à remesurer |
| s24 | 405e.3122.541f → 4004.7f72.20f7 | B6 marque A7 ; touche au pas 78 au lieu de 81 (T12 : « à relire ») |
| s26 | dcb2.aaed.72e1 → 0e95.05b3.ea77 | A10 marque ; mêmes 20 événements, constat inchangé |
| s27-engagement | 9deb.002a.ae16 → 2448.b044.a019 | A10 marque et couvre ; mêmes 13 événements, constat inchangé |
| s28 | d0e8.c2ac.2b2b → 61c2.2286.bc15 | A10 marque B4 ; mêmes 11 événements, constat inchangé |
| s36 | d88d.fc91.800a → 3dbb.9be5.cce1 | R77 ; nouveau constat : ligne à 32,875 |
| s37-serrage-1, s37-serrage-5, s38 | — → 21a4.03c9.9671, 8ec6.3353.4794, 4813.b639.2ec6 | Nouvelles |

Les 47 autres sont inchangées : immobile, s01 (×3), s02, s03, s03-b, s07 (×2), s08, s09 (×2), s10 (×2), s11, s12 (×2), s13 (×2), s15 (×2), s16, s17, s18 (×2), s19 (×2), s20 (×2), s21 (×2), s22, s23, s25, s25-passe, s27, s29, s29-loin, s30-coupe, s30-pressing-1, s40, s41, s42 (×4).

Nouvelles références des matchs : graine 1 `c6e1.7148.6080`, graine 42 `7964.a4e2.508c` (15 buts, 6 à 9, 63 tirs), graine 43 `3a53.81db.9740`, graine 2026 `cb66.8139.8ff9`.

`reglages_moteur_non_lus` passe de 36 à 32 : il perd exactement `marquage.rayon`, `marquage.distance`, `marquage.part_base` et `defense.part_couverture`. Le chemin quitte `reglages_tactiques_non_lus` sous la forme `roles.defense.serrage_marquage`.

FICHIERS (dans /home/user/jeu-gestion-foot/jeu/) :
- Créés :
  - src/Match.Agents.Decision/LaLigneLeMarquageLaCouverture.cs
  - tests/Match.Agents.Decision/TestsDeLaLigneDuMarquageEtDeLaCouverture.cs
  - donnees/situations/s37-serrage-1.json, s37-serrage-5.json, s38.json
  - donnees/tactiques/base-442-serrage-7-a-1.json et base-442-serrage-7-a-5.json
- Modifiés dans Match.Agents.Décision : DecisionDesJoueurs.cs, ReglagesDeLaDefense.cs.
- Modifiés hors de Match.Agents.Décision, avec leur raison :
  - src/Match.Agents.Etat/ListeDActions.cs et ControleDesActions.cs : les trois motifs deviennent acceptés, comme demandé.
  - donnees/situations/s36.json : description récrite, comme demandé.
  - donnees/situations/s05-*.json et s06-*.json : leur description citait les anciennes hauteurs (leçon du 2026-12-11).
  - tests/references/empreintes-agents.json : les quatre nouvelles références de match.
  - LISEZMOI.md : empreintes, nombres, une section 2.2b ; le paragraphe de la mi-temps et le score cité par `controle_ballon_naturel.py`, déjà périmés depuis 2.2a2, sont remis à jour.
  - Huit fichiers de tests existants, recalés sur les nouveaux nombres. Dans les tests R58 et R66, le marquage est mis au cran 1 pour que les joueurs restent à égalité.

COMMENT VÉRIFIER :
```
Commande à copier : ./simu verifier
Ce que tu dois voir : RÉSULTAT : TOUS LES TESTS PASSENT (977 sur 977).
Commande à copier : ./simu situation s36 --graine 1
Ce que tu dois voir : Empreinte : 3dbb.9be5.cce1 ; les quatre défenseurs bleus sur une même verticale, x = -19,63.
Commande à copier : ./simu situation s37-serrage-1 --graine 1, puis s37-serrage-5
Ce que tu dois voir : au cran 1, le 7 bleu ne bouge pas ; au cran 5, il se colle au 10 jaune, « Motif : marquage », arrêté au pas 16 en (-15,49 ; -2,27).
Commande à copier : ./simu situation s38 --graine 1
Ce que tu dois voir : le 7 bleu sort (« cadrage »), le 8 glisse de (-12,50 ; 10,00) à (-12,50 ; 5,00), « Motif : couverture ».
Commande pour rejouer le match de la graine 42 : ./simu rejouer --graine 42
Minute à regarder : 00:00 à 00:01 (pas 1 à 16)
Ce qu'on doit voir : la ligne jaune « alignement », le carré 6 « marquage », puis au pas 16 le carré 2 « couverture ».
Si tu vois autre chose : copie le message et donne-le au CEO.
```

À VALIDER PAR RAPHAËL :
- **Motif du 5 dans S36 :** j'ai mis `placement`, parce que R77 ne le déplace pas (lettre de R29). La consigne attendait `alignement`.
- **Mise en place** (pas 0, coup d'envoi) : seule R77 joue. R78 lirait les adversaires alors qu'ils ne sont pas encore posés.
- **Le tireur d'une remise peut être marqué :** il ne tient pas le ballon, donc ce n'est pas « le porteur » de R78. Ensuite, le repoussage de R66 s'applique.
- **Partenaire de la couverture :** j'ai suivi la lettre (« un joueur qui décide »). Un joueur qui court vers le ballon (R57) peut donc être choisi, et alors personne ne couvre.
- **X plus près de son but que 2 m :** M est alors le centre du but (même choix que pour le cadrage).

CE QUI RESTE :
- Pas fait, comme demandé : R80 à R86, `s30-pressing-5`, S31 à S35.
- Le constat de S14 reste à recompter sur 200 graines (Qualité).
- SOU-C4a est à transmettre à `design-equilibrage`.
- Rien n'a été lancé sur le Mac.
