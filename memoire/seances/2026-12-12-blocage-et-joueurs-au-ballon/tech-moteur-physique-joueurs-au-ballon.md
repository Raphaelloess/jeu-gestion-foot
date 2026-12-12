# tech-moteur-physique : code de 2.2d (un défenseur au ballon, joueur surpris) (2026-12-12, lancé sur Opus)

Note du CEO : un premier lancement a été coupé par un redémarrage après 1 h 12 sans rapport ; son travail (1 025 tests) a été commité (6f09d59) et un second lancement l'a terminé. Vérifié par le CEO : 1 030 sur 1 030, graine 42 `af5d.9893.72f2`. Commité sur `etape-2-2-ballon`.

Rapport rendu (points principaux) :
- Contre-épreuves : 18 sur 20 détectées ; deux trous bouchés (`R57_AuPlusK_CourtDejaDansLeMoteur`, compteur 1 au pas 6, `Compteur3_AngleDuToucheur`). Branche sans test : `NoterLInterception` pour un ballon lobé qui retombe et roule.
- Lot 1 300 matchs, avant (k = 10, sans filtre, rayon 1,0 ; identique à l'usure) → après : tirs 103,20 → 110,75 ; buts 30,83 → 35,68 ; adversaires envoyés par passe au sol 6,03 → 0,26 (max au même pas 10 → 1) ; passes touchées en 0,4 s 42,2 % → 9,9 % (sol 28,8 → 4,4 % ; lobées 70,0 → 27,5 %) ; passes 1 665 → 1 327 ; passes réussies 40,17 → 65,01 % ; 13 → 11 sur 14 (SOU-C4a +30,05 ROUGE 0/10 ; NSO-C2 −1,88 ROUGE 9/10 ; SOU-C5b ROUGE 3/10). Porteur bloqué 0. Durée ~1 h 45 (40 min avant).
- « Un seul défenseur part » : tenu. « ~3 % touchées » : 9,9 % ; plus de la moitié des touches par un adversaire à moins de 0,5 m, devant (presseur collé de R76).
- Hypothèse du CTO (plusieurs envoyés → tirs) non confirmée.
- Tirs du match 42 (`calculs/tirs_du_match.py`) : 102 tirs, tous dans la surface, 95 entre 11 et 16,5 m, 13,2 m en moyenne (réel : 52-68 % dans la surface, 14,9-19 m, 12-13 par équipe ; ici 51) ; 84 sur 102 sans défenseur entre tireur et poteaux ; ligne de quatre à ~9,5 m du but, étalée sur 36 m, trou de ~12 m entre centraux ; attaquants vers 13 m ; milieu adverse à ~22 m ; 67 tirs après une interception. Piste : personne ne ferme l'axe devant la surface ; comparer au vrai placement (ligne resserrée, milieu défensif devant la surface) : Recherche puis design-tactique.
- Matchs : graine 1 `f5fd.6036.42f9`, 42 `af5d.9893.72f2`, 43 `6970.71f8.168a`, 2026 `df2e.1435.aa94`.
- COMMENT VÉRIFIER : 00:34 (pas 345-361), seul le carré 4 en `interception`, contrôle raté au pas 361 ; 07:23 (pas 4431-4437), carré 5 collé au rond 6, la passe part à côté, reçue au pas 4437.
- À VALIDER : compteur 2 rattaché à la dernière passe au sol reçue (la spec dit « dernière coupe ratée ») ; presseur collé de R76 à traiter avant toute autre retouche ?
- CE QUI RESTE : test de la lobée qui roule ; lenteur du lot ; SOU-C4a et NSO-C2 à confirmer à 1 000 matchs (15 à 17 h).
