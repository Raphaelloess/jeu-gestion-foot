FAIT : refonte du 2026-12-11 codée (roulement R12, frappe R52, R91 à R95, lieu de la remise R66). 817 tests sur 817. Factice inchangé (`2bc9.97be.63b1`). Douze matchs contrôlés sans blocage. `./simu nettoyer` fait. PAS FAIT : Visionneuse (interdit).

EMPREINTES (ancienne → nouvelle). Matchs : 1 a5f6.65e2.3a67 → 163b.81b4.efe9 ; 42 2aa2.640e.cc02 → bfca.f943.0f09 ; 43 ba3d.95b0.56fc → 88ba.4d11.0d0e ; 2026 49a2.628d.905d → 9340.c761.6784. Situations : 21 sur 55 changent, 34 restent (pas « toutes ») : s02 4c65→1d22, s03 54f7→21de, s11 c22f→3d3d, s12-qualite-10 358d→ab00, s12-qualite-90 cc33→d0c0, s13-risque-5 4323→57ea, s14-courte d96e→bf8d, s14-longue 543e→93f5, s15-vision-90 c68a→e6b0, s19-centre-1 8411→1859, s22 1fdf→52d0, s23 78ba→5bfd, s24 5598→4118, s25 75b9→84a7, s25-passe 5519→e12f, s26 a627→fd7e, s27 43e7→29bd, s28 7369→ffeb, s41 e3df→8356, s42 b460→4a8d, s42-non-cadre c30f→69c0.

MESURES contre « situations revues ». Conformes : S02 35,59 m pas 93 ; S03 48,36 m ; frappes 12,08 à 17,13 ; S22 136/200 [0,61 ; 0,74] ; S23 64/200 [0,26 ; 0,39] ; S24 pas 8, 14, remise 81 ; filet S27 (107,00 ; 3,32). Écarts : S25 remise à 7,0 s (annoncé 9,3), six mètres s25-passe 8,4 s (10,7), ramassage S27 1,2 s (1,7) : le gardien court à 4,2 m/s, `gardien_provisoire.vitesse` n'est pas lue (écart antérieur). Engagement 11,5 s (11,0), dans la variante `s27-engagement`.

MATCH 42 : A 28 – B 20, 130 tirs (86 cadrés, 43 non cadrés, 1 contré) ; avant 31–32, 171 tirs.

VISIONNEUSE : abords de 6 m (3,15 m montrés : le ballon disparaît), filets de 2 m, ballon mort à chaque trame, panneaux « Mi-temps » et « Fin du match ». Valeurs absentes de l'en-tête du journal.

HORS MODULE : `NomsDesReglages.cs`, `MoteurAgents.cs`, situations s02, s03, s25-passe (durées), `s27-engagement` créée, deux programmes dans `specs/moteur-de-match/calculs/`, listes des tests Données et Commande.

À VALIDER PAR RAPHAËL : arrêt du ballon au point où sa course touche la limite ; un renvoi que personne n'attend roule 17 m après le centre.

NON ESSAYÉ : Mac, pages dans un navigateur, renvoi de longueur nulle, joueur traversant le filet.

VÉRIFIER : `cd jeu && ./simu verifier` ; LISEZMOI, section « Ballon naturel ».
