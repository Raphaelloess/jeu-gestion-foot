VERDICT : ACCEPTÉ (code et pages) ; fiche de test à corriger sur un point. Rapport complet : qualite/rapports/2026-12-10-verification-etape-1-taches-1-2.md. Aucun commit.

Relancé : 489/489, graine 42 = 2bc9.97be.63b1, lot 6/6, immobile, S01, S02, S03 : empreintes annoncées, identiques deux fois.

Physique (mes programmes rejouent les règles : S01 identique aux 81 positions, S02 écart max 0,003 m, S03 0,005 m) :
- S01 : vitesse max 7,0 m/s, accélération 0,4 par pas : conformes. Écart du développeur CONFIRMÉ : maximum 15,34 (cible 15,00), soit 34 cm de dépassement au pas 60, vitesse −1,2 au pas 64, arrêt au pas 69 (spécification : 60 à 62). 7 m/s au pas 18 après 6,82 m : la spécification dit 6,1, qui est la distance au pas 17. Cause : la règle de freinage telle qu'écrite (le plafond racine(2·a·d) ne suffit pas en pas de 0,1 s), pas le code, qui l'applique à la lettre.
- S02 : arrêt à 48,00 m, pas 80 : conforme.
- S03 : sommet 4,91 m, rebonds 1,23 puis 0,29 m (spécification 0,31, tombe entre deux pas), arrêt à 45,2 m : conformes.

Retouches 1.1 : les trois faites.

Pages (Playwright, hors réseau, zéro erreur de console) : S01 sans ballon, position affichée bouge (−8,18 / 7,22 / 15,34 / 15,00 = journal) ; S03 hauteur 0,93 → 4,91 → 0,00 → 1,23, bandeau présent ; page d'essai complète ; page 42 : texte et positions identiques au socle, HTML non identique à l'octet.

Tests : frottement 1,6 en copie : S02 devient 34d3.3c16.f6e4, 5 tests rougissent.

Erreurs de la fiche de test : « Défauts connus » ne cite que S03 pour « 11 joueurs » ; S01 (un seul posé, « Ballon : rond blanc » sans ballon) et S02 (aucun posé) l'ont aussi. Le bandeau est orange-jaune. Le reste est exact mot pour mot.

À VALIDER PAR RAPHAËL : garder la règle de freinage (dépassement, arrêt au pas 69) ou la changer.

Non vérifiable : Mac, GitHub Desktop, ouverture automatique du navigateur, avis sur le naturel.
