# tech-dev-simulation : progression des joueurs codée (P1 à P45)

FAIT : bibliothèque `jeu/src/Progression/` (Noyau + Données seulement), 11 interrupteurs tous éteints, 152 valeurs et le catalogue de 24 blessures dans un seul fichier de réglages, tout tirage par flux nommés de la graine. Commande `./simu progression` (8 sections de constats + empreinte). 64 tests : un par règle P1 à P45, les 3 exemples, les 7 critères, écriture/relecture, commande.
FICHIERS : jeu/src/Progression/*.cs (11 fichiers) ; jeu/donnees/reglages/progression.json ; jeu/donnees/progression/essai.json ; jeu/src/Commande/Commandes/CommandeProgression.cs ; jeu/src/Commande/Application.cs, Commande.csproj ; jeu/Simu.slnx ; jeu/tests/Tests.csproj ; jeu/tests/Progression/ (4 fichiers) ; jeu/tests/Architecture/TestsDArchitecture.cs et TestsDesInterdits.cs (module ajouté) ; jeu/tests/Commande/TestsDesCommandes.cs (liste des commandes) ; jeu/LISEZMOI.md. Aucun fichier Match.*, Lot, Mesures, ni specs/monde/.
COMMENT VÉRIFIER :
Commande à copier : ./simu progression   puis   ./simu verifier
Ce que tu dois voir : huit sections, dernière ligne `Empreinte : a785.db58.90b7` (identique à chaque lancement ; graine 43 : `1282.4f36.c6f6`) ; verifier : `RÉSULTAT : TOUS LES TESTS PASSENT (2279 sur 2279).` (constaté, 6 min 35 s ; empreintes du moteur inchangées).
Si tu vois autre chose : copie le message et donne-le au CEO.
SIGNAUX (constats, rien retouché) : récidives 7,0 % < plage P38 (8 à 15 %) ; entraînement 4,9 blessures / 1 000 h (fiche : 3 à 4 ; match 33,3, dans 24 à 36) ; Fe semaine de référence 46,9 et non ≈ 50 : les formules de P26 donnent fatigue_fond ≈ 40, pas 44 (calcul à la main de la spec) ; exemple 1 : +1,4 sur l'année (le frein baisse en cours d'année), pas 1,5 ; critère 7 : sur 60 jours l'écart est faible (16,4 % contre 12,7 % même endroit), net seulement jusqu'à D (6,2 % contre 2,1 %).
NON CODABLE : P43 « repos » (k × 2 jusqu'à la récidive) : le contrat n'a aucun champ pour garder ce choix ; le repos lève une erreur claire, l'opération marche, bloc éteint.
À VALIDER PAR RAPHAËL (choix faits sans le doc) :
1. minutes_28j et minutes_52s « glissants » ne tiennent pas dans un entier : l'historique est gardé par le calendrier (la future Saison), qui les réécrit chaque jour.
2. pied_faible gardé en réel (P22 : +2/an par semaine), alors que le contrat le dit hors du stockage réel.
3. Axe « nouveau poste » écrit `zone_1` à `zone_15`.
4. Un créneau « repos » n'est ni une exposition (P32) ni un jour de travail individuel (P18) ; un absent ou un remplaçant récupère comme un jour de repos (P24).
5. f de m_retour et du malus VIT = jours écoulés / D du jour (il monte jusqu'à D), pas f figé au retour.
6. Récidive comptée = même type que le dernier retour, dans les 60 jours, ou sous-guéri.
7. L'âge avance même tout éteint (calendrier, P1) : le critère 6 compare tout sauf l'âge et les minutes.
8. Critère 7 lu « nettement » = au moins 1,5 fois plus de reblessures au même endroit avant D.
POUR LE CTO : le module Progression n'est pas dans le tableau « Modules » de technique/plan-technique.md ; ajouté au test d'architecture (dépend de Noyau, Données) et aux modules surveillés par le test des interdits : le plan est à mettre à jour.
CE QUI RESTE : brancher P27 sur l'entrée du match (aucun appel depuis le moteur, par consigne) ; la Saison réelle (calendrier, sélection) ; la génération des jeunes (chapitre 13).
