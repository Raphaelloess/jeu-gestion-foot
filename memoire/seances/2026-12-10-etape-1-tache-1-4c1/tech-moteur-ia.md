# tech-moteur-ia : tâche 1.4c1, reprise après coupure (2026-12-11)

FAIT : les sept points du détail 1.4c1, repris de l'état laissé (rien refait de zéro), les deux réglages validés, 19 situations, LISEZMOI. Point 1 prouvé à part, sur une copie (état et photo seuls) : 711 tests, 36 empreintes inchangés.

TESTS : `./simu verifier` → 788 sur 788 (711 au départ). Graine 42 `2bc9.97be.63b1`, lot 6 verts sur 6.

EMPREINTES CHANGÉES (26, graine 1) :
- Le gardien se place et suit le ballon (R68), rien d'autre : s04 b586.0518.d221→b647.47f3.09f9 ; s05-hauteur-1 b1e1.8e88.7b44→f4ac.ff2c.934e ; s05-hauteur-5 0eb4.2822.ecf0→04c3.dcca.db2f ; s05-ligne-1 0f98.819c.46ad→8c2c.3ddd.d4e9 ; s05-ligne-5 968b.c896.f537→5a6b.c610.d931 ; s06-compacite-1 12de.3b71.bce4→3a11.6bc0.c395 ; s06-compacite-5 9dbc.49d6.e21e→283e.b727.b0aa ; s07-largeur-1 3c11.23f8.ef76→9ea9.3a7a.8412 ; s07-largeur-5 b33d.9688.0efc→275e.efc0.e873 ; s36 ad57.f1b4.14d0→caf3.e906.4e34 ; s16 006a.8b5d.a54e→910a.1cea.f266 ; s17 88ce.1c64.4e2f→6c79.4158.8644 ; s42-arret 7700.3818.f009→5cff.8f5a.66f4 ; s42-pression 567d.3539.74c0→e93a.9d36.dc5f.
- R68 puis marge : s08 eb65.2a1a.8c63→d43d.22d7.10f4→a0b8.733a.3fb3.
- Le receveur joue la suite : s03-b c82d.7b84.56de→7861.37bd.ff70 ; s22 4565.bc48.7016→1fdf.2ef5.4c03 ; s23 4a5e.d691.c34e→78ba.6808.0b2b ; s28 32e0.768b.b944→7369.afcd.5a82 (relance du gardien).
- `phase_arretee` : s42 f7d0.8fc8.bf8f→b460.0eb1.417a ; s42-non-cadre 089c.d677.6921→a87d.adde.ad0d→c30f.8ff4.9222 (allure).
- Remise jouée, puis allure : s24 b899.15a7.4c01→0a26.68c8.086f→5598.8519.0786 ; s25 8c63.53fa.07af→14cf.5858.ba40→75b9.3799.89c5 ; s25-passe b310.44bf.f2a3→d05a.9d99.2f48→5519.5639.7cab ; s26 acfa.7a34.91eb→0b70.1d65.39a8→a627.954c.144f ; s27 5d26.b332.0cb8→efc4.419e.f9ec→43e7.b75b.1a5b.

NOUVELLES (graine 1 ; graines 42, 43, 2026 dans `jeu/LISEZMOI.md`) : s11 c22f.7004.26a6 ; s12-qualite-10 358d.0e60.df5d ; s12-qualite-90 cc33.81a1.d1cb ; s13-risque-1 7e62.2775.8536 ; s13-risque-5 4323.c826.f7c8 ; s14-courte d96e.93a7.9fee ; s14-longue 543e.1fa7.6367 ; s15-vision-10 5056.f3f5.e8f0 ; s15-vision-90 c68a.c1e1.9009 ; s18-tirs-de-loin-1 65e3.96ca.b130 ; s18-tirs-de-loin-5 11c1.5297.a747 ; s19-centre-1 8411.3c7b.4c31 ; s19-centre-5 c263.7bcb.715a ; s20 9611.0115.1b79 ; s20-adversaire 57b0.378e.1fa1 ; s21 e520.30f5.faa0 ; s21-un-adversaire 3568.5d27.24b7 ; s40 35e1.b94f.50b5 ; s41 e3df.3069.1913.

MESURÉ CONTRE ANNONCÉ (200 graines) : notes du moteur égales à celles de la spécification à 0,001 près (S11 à S15, S18 à S21, S40, S41). Premier geste : 200 sur 200 dans 17 situations. S12 qualité 10 : 61 vers A11, 0,305 [0,241 ; 0,369], annoncé 0,31. **ÉCART, s14-longue** : latéral 94 sur 200, 0,47 [0,40 ; 0,54], annoncé 1 ; sinon milieu axial (106) : il se démarque (R27) pendant le ballon mort, note −0,0141 contre −0,0158 pour le latéral ; la spécification le comptait ligne fermée (−0,08).

TIRAGES : flux `decision` seul ; seul le porteur, au pas d'une vraie décision ; par option évaluée, Ua puis Ub ; ordre : passes au sol (numéros croissants), lobées, tir, centre, conduite but, droite, gauche, dégagement, temporisation. Rien pour l'attente, la passe au plus proche, le dégagement du gardien.

RÉGLAGES : marge (écriture + 1,0) : S08, dépassement 0,30 m sept pas → jamais ; fin en 59,0 au lieu de 59,5. Allure 0,6 : S24 remise 6,4 s → 5,0 s ; S27 8,4 s → 5,0 s (`calculs/remise.py`, aucun écart).

HORS MODULE : `LecteurDeReglages.cs` (message d'erreur), `specs/moteur-de-match/calculs/remise.py`.

À VALIDER : l'écart s14-longue ; un joueur « libre » à cible imposée qui porte le ballon choisit son geste ; dans la page de S41 la liste ne dit pas « vers le 10 ».

PAS ESSAYÉ : Mac, Safari ; 16 pages sur 19 non ouvertes ; aucun match complet ; descriptions de s16/s42 et `PorteurQuiDecide` (hors module) restées périmées.
