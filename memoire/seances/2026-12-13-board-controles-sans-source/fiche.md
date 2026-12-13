# Fiche du comité (2026-12-13) : contrôles ratés sans source publique

Formation : comité restreint voulu par Raphaël. chef-recherche, chef-game-director, chef-cto, chef-moneymaker, chef-bon-sens, chef-avocat-du-diable (ne vote pas). Raphaël demande une réflexion approfondie.

SUJET : Comment le moteur de match doit-il décider qu'un contrôle de balle est raté, alors qu'aucune source publique ne chiffre le contrôle raté dans le vrai football ?

POURQUOI MAINTENANT : Raphaël a vu dans les matchs « beaucoup trop de passes manquées et de contrôles ratés, et de mauvais choix ». La Recherche a cherché des repères réels (recherche/statistiques/04-passes-controles-choix.md) : rien de public sur le contrôle raté. Or le principe du studio interdit de régler un comportement pour viser un chiffre, et demande une source pour chaque correction.

OPTIONS SUR LA TABLE (les membres peuvent en proposer d'autres) :
- A. Partir de la physique et du geste : supprimer ou réduire le tirage au sort ; le contrôle rate selon des causes modélisées (vitesse et hauteur du ballon, orientation et course du receveur, pression, technique), chacune appuyée sur une source qualitative (biomécanique, coaching). Le taux global n'est pas fixé ; on vérifie seulement qu'il reste plausible face au taux de passes réussies, lui sourcé.
- B. Chercher une source payante : un fournisseur de données (Opta, StatsBomb, Wyscout…) ou des articles scientifiques payants, pour obtenir un taux de « touches ratées » et ses dépendances. Les contrôles attendent ; le reste avance. Coût à chiffrer face au budget de 200 à 300 € par mois.
- C. Valeur proposée, marquée « sans source » : on garde la formule actuelle et on fixe ses valeurs par raisonnement, signalées, à revoir quand une source existera.

FAITS ÉTABLIS :
- Formule actuelle (R59 de specs/moteur-de-match/01-etapes-1-2.md) : un tirage au sort. p = 0,95 − 0,02 × (vitesse au-dessus de 14 m/s) − 0,15 × pression − 0,25 si le ballon vient d'un adversaire − 0,10 s'il n'est pas au sol + 0,2 × (technique − 0,5). Raté : le ballon part à 2 m dans une direction au hasard. Aucune de ces valeurs n'a de source.
- Match de la graine 42 (version actuelle) : 8,6 % des réceptions de passe ratées (73 sur 848) ; 43 % des contrôles après interception ratés (227 sur 530) ; 14 % sur ballon libre (53 sur 366). Passes reçues : 64 % (837 sur 1 307).
- Vrai football (fiche 04) : 77 à 86 % de passes réussies (au sol 84 à 90 %, hautes 52 % au plus), confiance faible à moyenne. Rétention du ballon sous forte pression : 67 à 77 % (CIES, passes et dribbles mêlés). Passes contrées dans les 0,4 s : environ 3 %.
- Opta et StatsBomb comptent les « pertes au contrôle » (miscontrol), mais aucun total de championnat n'a été lu ; une page StatsBomb donne 1,43 à 2,8 pertes et dépossessions par 90 minutes pour deux milieux d'élite.
- Les guides de coaching (fiche tactique 02) décrivent le comportement : un contrôle orienté et proche sort le receveur du pressing ; un contrôle lourd déclenche le pressing. Sans fréquence.
- Accès réseau du cloud : complet. La Recherche lit le web par recherche et lecture de page ; elle ne peut pas payer ni créer de compte.

CONTRAINTES CONNUES :
- Principe de Raphaël (2026-12-12) : reproduire le vrai football, jamais viser un chiffre ; un chiffre anormal est un signal, pas une cible ; chaque correction dit le comportement réel reproduit et sa source ; sans source, la Recherche cherche avant le code.
- Budget du projet : 200 à 300 € par mois (abonnement Claude compris, 100 $ puis 200 $ à partir du 22 décembre). Raphaël ne code pas.
- Monde fictif, jeu solo payant sur PC. Le moteur produit le résultat, jamais l'inverse. Aucune vérité affichée.
- La durée de développement n'est pas un critère.
- Le moteur avance par petites tâches que Raphaël vérifie sur son Mac avec une fiche de test.

CONTEXTE DU JEU : jeu de gestion de football « Version indépendant », moteur de match à 22 agents (perception, décision, action) avec une physique du ballon et des courses déjà construite (étapes 1 et 2). On est à l'étape 2 (la défense). Restent trop de buts (31 par match), trop de passes manquées et de mauvais choix.

CE QUE LE COMITÉ DOIT RENDRE : un choix entre A, B, C (ou une combinaison, ou une autre option), avec la méthode concrète pour décider du contrôle raté, ce qu'il faut chercher et chez qui, et ce que Raphaël pourra vérifier lui-même.
