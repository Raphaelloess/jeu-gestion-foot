# Réglages « sans source » : balayage ×0,5 et ×2 (2026-12-24)

Candidate privée de valeur-de-la-possession (coût), 6 graines, par équipe et par match. Écarts à la même configuration non modifiée (37,1 tirs, 17,8 cadrés, 10,2 buts, 2,8 penaltys). Trié par l'importance de l'écart ; 25 premiers sur 138. **Avec 6 graines le bruit est de l'ordre de ±1,5 but : seuls les écarts nets sont des signaux, à confirmer sur 20 graines.**

| réglage | tirs | cadrés | buts | penaltys | fautes | passes | erreurs |
|---|---|---|---|---|---|---|---|
| tir.part_vitesse_moyenne=1.6 | -37.1 | -17.8 | -10.2 | -2.8 | -7.2 | -829.4 | 6 |
| tir.part_vitesse_haute=2 | -37.1 | -17.8 | -10.2 | -2.8 | -7.2 | -829.4 | 6 |
| tir.part_vitesse_basse=1.2 | -37.1 | -17.8 | -10.2 | -2.8 | -7.2 | -829.4 | 6 |
| gardien.lecture_vive=1.52 | -37.1 | -17.8 | -10.2 | -2.8 | -7.2 | -829.4 | 6 |
| gardien.lecture_vive=0.38 | -37.1 | -17.8 | -10.2 | -2.8 | -7.2 | -829.4 | 6 |
| gardien.lecture_lente=1.32 | -37.1 | -17.8 | -10.2 | -2.8 | -7.2 | -829.4 | 6 |
| gardien.lecture_lente=0.33 | -37.1 | -17.8 | -10.2 | -2.8 | -7.2 | -829.4 | 6 |
| gardien.distance_loin=26.25 | -37.1 | -17.8 | -10.2 | -2.8 | -7.2 | -829.4 | 6 |
| controle.deviation=60 | -37.1 | -17.8 | -10.2 | -2.8 | -7.2 | -829.4 | 6 |
| gardien.avancee_max_tir=11 | +14.8 | +4.8 | +4.0 | -1.0 | -2.1 | -102.9 | 0 |
| tir.coefficient_dispersion_match=2 | +4.8 | +8.8 | +5.9 | +0.2 | +0.2 | -36.1 | 0 |
| gardien.avancee_loin=26.2 | +20.9 | +3.1 | -0.4 | -1.7 | -0.9 | -91.1 | 0 |
| tete_but.vitesse=30 | +15.1 | +0.7 | -2.2 | -0.5 | -0.2 | -50.5 | 0 |
| gardien.part_envergure=1 | -5.0 | -3.1 | -4.8 | +0.0 | -1.1 | +24.8 | 0 |
| gardien.part_extension=1.4 | -7.3 | -3.6 | -3.9 | +0.0 | +0.3 | -32.0 | 0 |
| menace.points_de_tir=2 | +14.8 | +5.3 | +0.3 | -0.6 | -0.5 | -20.1 | 0 |
| tir.coefficient_dispersion_match=8 | -0.2 | -7.2 | -4.9 | -0.5 | -0.4 | -36.2 | 0 |
| menace.points_de_tir=6 | -9.7 | -3.3 | -1.2 | -0.1 | +0.2 | -25.7 | 0 |
| gardien.part_envergure=0.25 | +1.8 | +2.2 | +3.3 | -0.3 | -0.2 | -70.8 | 0 |
| gardien.part_extension=0.35 | -8.6 | -4.1 | -0.8 | -0.5 | -1.4 | -84.9 | 0 |
| menace.max=0.125 | -4.7 | -1.7 | -1.9 | -0.2 | -0.5 | +18.2 | 0 |
| gardien.avancee_max_tir=2.75 | -1.8 | -2.0 | -2.8 | +0.2 | +0.8 | -38.4 | 0 |
| sortie.demi_largeur_axe=18.32 | -2.7 | -3.1 | -2.4 | -0.8 | -0.2 | -62.5 | 0 |
| axe.distance_couverture=8 | +3.8 | +3.2 | +2.0 | -0.1 | -0.1 | -23.8 | 0 |
| gardien.vitesse_laterale=2 | +5.4 | +2.1 | -1.4 | -1.2 | -0.9 | -115.1 | 0 |
Neuf réglages (tir.part_vitesse_*, gardien.lecture_*, gardien.distance_loin, controle.deviation) sont refusés par le moteur à la valeur essayée (erreur sur les 6 graines) : valeur hors limites, pas un signal ; à rejouer avec des valeurs permises.
