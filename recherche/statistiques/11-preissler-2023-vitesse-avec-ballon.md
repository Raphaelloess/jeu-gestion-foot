# Vitesse de course avec ballon (Preissler 2023)

- Source : Preissler et coll., 2023, Scientific Reports, DOI 10.1038/s41598-022-27255-y (PMC9807573, lue sur Europe PMC le 2026-12-29 par la Qualité).
- Valeurs lues : 22,39 km/h en 20 m lancés avec ballon, 20,37 km/h dans l'autre condition ; l'épreuve en zigzag à 13,81 km/h est citée dans le LISEZMOI du lot 53 mais **non contrôlée** par la Qualité.
- Conversion : 22,39 km/h = 6,22 m/s ; le moteur et son programme (`specs/moteur-de-match/calculs/course_en_ligne_droite_lot_53.py`) utilisent la valeur de 5,66 m/s citée par le lot 53 pour la vitesse avec ballon ; le rapport 4,80 / 5,66 est calculé dans ce programme. À rapprocher des valeurs de la source avant tout usage chiffré.
- Usage : repère de comparaison pour `conduite.part_vitesse` (0,8 dans le moteur), jamais une cible.
