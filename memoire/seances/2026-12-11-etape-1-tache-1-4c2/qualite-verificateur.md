VERDICT : ACCEPTÉ. Rapport complet : qualite/rapports/2026-12-11-verification-etape-1-tache-1-4c2.md

ÉCARTS CHIFFRÉS : aucun sur les chiffres annoncés.
- `./simu verifier` : 805 sur 805.
- Graines 1, 42, 43, 2026, deux fois chacune : empreintes identiques, égales au rapport et à empreintes-agents.json (a5f6.65e2.3a67, 2aa2.640e.cc02, ba3d.95b0.56fc, 49a2.628d.905d). Graine 42 : 43830 pas, 4953 événements.
- Factice nommé 2bc9.97be.63b1 ; rejouer 42 : 2aa2.640e.cc02 ; 55 situations : toutes les empreintes dans le LISEZMOI.
- match_complet.py : aucun écart sur les quatre graines. Mon script indépendant confirme ouverture (22 joueurs dans leur camp, adversaires à 9 m ou plus, quatre lignes dans l'ordre, rien de joué), sens inversé, fin après le second fin_de_periode, 16 800 pas de jeu effectif par période.

ANOMALIES (4 graines) : hors terrain 0, pas sautés 0, vitesse au-delà du maximum 0 (maximum observé 7,12 m/s pour 7,0 : arrondi au centimètre), double porteur 0, anomalie_technique 0. Une coïncidence graine 43, pas 9410 : deux joueurs de la même équipe à 1 cm, un seul porteur.

TESTS SAVENT ÉCHOUER : copie sous /tmp, remise.distance_adverse 9 → 3 : 12 échecs sur 805, empreinte 42 devenue 162c.fd20.9ade. Copie supprimée.

PAGE (Playwright) : 0,57 s, aucune erreur, 991 lignes « du X vers le Y », gardien bleu n° 1 de gauche (-5050) à droite (+5050) au pas 21541.

ERREURS DE LA FICHE : étape 5, la mi-temps est à 35:54, pas 36:00 (« vers » la sauve) ; étape 4, l'exemple « du 8 vers le 10 » est faux pour la première passe (8 vers 9). Le reste est exact (73:03, lignes Moteur et Match joué).

NON VÉRIFIABLE : Mac, Chrome réel, lecture animée, « du 7 vers le 10 » de l'étape 9 dans le navigateur (sorties nettoyées avant revue), calque de mi-temps (absent d'une page de match), autre terrain, équilibrage (30 à 40 buts par équipe : constat). Aucun test automatique sur visionneuse.js. Journal non trié par pas. À valider par Raphaël : phase_arretee au pas 0, attaque_placee au pas 1.

Aucun commit. Copie /tmp supprimée, ./simu nettoyer lancé.
