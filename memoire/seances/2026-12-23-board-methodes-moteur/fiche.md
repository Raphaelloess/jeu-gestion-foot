# Fiche de board complet : toutes les méthodes pour finir le moteur de match (2026-12-23)

MODE BOARD : réponds seul, sans lancer d'équipe. Réponse courte (une page), format imposé en bas.

SUJET : Parmi TOUTES les méthodes possibles (listées ci-dessous, et d'autres que tu proposes), laquelle ou quelle combinaison finit le moteur de match le plus vite possible tout en donnant un résultat parfait (un vrai football reconnaissable, comportements sourcés, vérifiable par Raphaël) ?

POURQUOI MAINTENANT : Raphaël juge le rythme lent (moteur commencé le 10/12, 16 lots codés, rien d'allumé, chiffres en yo-yo). Un comité a retenu le 23/12 la méthode C resserrée (adoptée par Raphaël). Raphaël demande maintenant un board complet qui étudie absolument toutes les méthodes, avec points forts et faibles, pour choisir la plus efficace. La méthode C peut être confirmée, modifiée ou remplacée.

MÉTHODES SUR LA TABLE (à évaluer chacune ; ajoutes-en) :
1. Statu quo : lots de comportements un par un, sans critère d'arrêt.
2. C resserrée (adoptée) : assembler les lots acquis et mesurer l'ensemble ; fiche d'arrêt à cocher ; 6 lots restants du diagnostic du lot 15 ; blocage = retour au comité.
3. Réglages globaux d'abord (quelques paramètres vers les ordres de grandeur du réel), puis comportements.
4. Balayage de sensibilité : faire varier chaque réglage sur les mêmes graines pour voir ce qu'il déplace (diagnostic des couplages, aucune cible).
5. Calage automatique (optimisation bayésienne, CMA-ES, ou inférence par simulation) des seuls réglages « sans source », jugé sur plusieurs comportements sourcés ; nécessite beaucoup de matchs simulés.
6. Changer l'architecture de l'issue des actions (D) : tir, duel, contrôle tranchés par probabilités sourcées (xG, taux par situation), agents gardés pour déplacements et décisions. Variante étroite : issue du tir seulement.
7. Moteur par zones / probabilités (le plan de repli du board du 10/12), agents seulement pour l'affichage ; simulation rapide, moins de réalisme émergent.
8. Apprentissage automatique des comportements (imitation de données de suivi, ou apprentissage par renforcement des décisions des agents) : dépend de données de suivi sous licence et de calcul.
9. Reprendre un moteur de football existant en open source (ex. GameplayFootball, licence GPL à vérifier) ou une bibliothèque : compatibilité de licence avec un jeu commercial, monde fictif, règle « le moteur produit le résultat ».
10. Parallélisation du travail : plusieurs fils de lots indépendants en même temps (défense, gardien, coups de pied arrêtés, cartons) sous réserve de couplages.
11. Matériel : mesures sur le Mac de Raphaël ou une machine de calcul louée (lots de milliers de matchs en minutes), tests ciblés pendant l'itération.
12. Données payantes (par action : StatsBomb, Opta, Wyscout ; sur devis) pour sourcer les repères manquants et calibrer ; ou jeu ouvert Wyscout 2019 gratuit.
13. Forfait d'usage supérieur (200 $ refusé le 14/12), ou crédits d'API ; ou aide humaine (développeur, consultant football/données).
14. Réduire la portée du moteur de la v1 (moins de comportements, gel à un seuil « acceptable ») et avancer sur le reste du jeu (menus, monde, économie), en revenant au moteur ensuite.
15. Jugement en jeu : allumer tôt par paliers et laisser Raphaël juger à l'œil match après match, sans fiche chiffrée.
16. Contrôle allégé : un seul relecteur pour les petits lots ; spécifications plus courtes ; moins de rituels par lot.
17. Toute autre méthode, ou combinaison, que tu juges meilleure.

FAITS ÉTABLIS (sources : dépôt et mesures du 20 au 23/12 ; unités vérifiées autant que possible) :
- Bilan du 20/12 (jeu éteint, 195 matchs, équipes identiques) : 33,7 buts par match (2 équipes) contre ~2,7 ; 113 tirs par match contre 24-27 ; 1,6 faute par équipe contre 11-13 ; possession 50/50. Passes réussies et durée de jeu : dans la fourchette. 10 tests de sens sur 14 verts.
- Lot 14 (lots allumés) : 30 tirs et 12,5 buts par équipe contre 12-14 tirs et ~1,3 réels (unité à reconfirmer ; 12,5 buts pour 30 tirs avec 39 % cadrés est incohérent, donc probablement mal étiqueté). Lot 15 : penalty 28 % des fautes en surface (réel ~1 à 1,5 %), corners 1,35 (réel 4,7-5,4), rouges 0,70 par équipe (réel 0,08-0,12), tirs 29-33 par équipe, cadrés 52 % (réel 31-34 % chez FBref).
- Mesures différenciées 20 graines (équipes forte/faible) : 88 → 110 → 34 → 30 buts selon les lots, R164 remonte à 48 : le yo-yo vient d'un couplage ou d'un ajout (non tranché).
- Lot = demi-journée environ (spec, code, 2 400 tests, mesure, Qualité, CTO). 1,8 s par match, 130 matchs en 4 min 46 s sur le cloud (quelques cœurs). Limite d'usage (forfait 100 $) coupe le travail.
- Diagnostic du lot 15 : 6 lots restants (défense de la surface, où va le ballon, cartons, valeur du ballon gardé, dispersion du penalty, part cadrée). Lot 16 spécifié.
- Repères réels sourcés : `recherche/statistiques/05-reperes-fiche-d-arret.md` (FBref/Opta 2023-24 ; FBref a perdu ses données Opta avancées en janvier 2026 ; football-data.co.uk écartée, usage privé seulement). 4 repères non trouvés : fautes en surface, origine des corners, tirs avec défenseur dans le triangle, écart de possession dans un match inégal.
- Données payantes : prix publics seulement API-Football 16-36 $/mois et Sportmonks 24-249 €/mois ; StatsBomb, Wyscout, Opta, Sportradar sur devis ; aucune licence publique n'autorise nommément la calibration d'un jeu commercial (`recherche/statistiques/06-donnees-payantes-prix-et-licences.md`). StatsBomb Open Data interdit en commercial.
- Fiche d'arrêt (14 lignes, 12 sur 14 dont 3 obligatoires) : `qualite/fiches-de-test/2026-12-23-fiche-d-arret-du-moteur.md` ; l'outil « choisir les cas » est spécifié, pas encore codé.
- Audit du 20/12 : l'infrastructure du moteur est jugée saine, une refonte jugée injustifiée ; essai de réglages globaux : baisser la valeur du tir donne 70 tirs mais 20,9 buts, deux réglages du gardien font passer de 33 buts à 2.

CONTRAINTES CONNUES :
- Règle de Raphaël du 12/12 (CLAUDE.md) : reproduire le vrai football, jamais viser un chiffre ; un chiffre anormal est un signal, pas une cible ni une condition d'arrêt. Une méthode qui la contourne doit le dire ; Raphaël peut l'amender explicitement, lui seul.
- Règles fixes : le moteur produit le résultat, jamais l'inverse ; aucune vérité affichée ; monde fictif ; solo payant.
- Raphaël ne code pas : tout doit être vérifiable par lui. Budget 200-300 €/mois pour le projet ; forfait 100 $ à économiser ; la durée de développement n'est pas un critère mais Raphaël veut aller vite.
- Rien n'est allumé : l'allumage est sa décision.

CONTEXTE DU JEU : jeu de gestion de foot solo, payant, sur ordinateur, monde fictif (Version indépendant). Le moteur à 22 agents alimente toute la gestion. Équipe : Raphaël (décide, teste), Claude (CEO, 12 chefs, 72 sous-agents).

CE QUE LE BOARD DOIT RENDRE : pour chaque méthode, ses points forts et ses points faibles ; la méthode ou combinaison choisie (avec ordre d'exécution), le temps qu'elle fait gagner (ordre de grandeur, dit « estimation » si non mesuré), les conditions pour un résultat « parfait » (critère vérifiable par Raphaël), et ce qui ferait changer de méthode.

FORMAT (une page, 60 lignes au plus) :
POSITION : méthode(s) choisie(s) et ordre (une ligne)
TABLEAU : une ligne par méthode 1 à 17 : fort / faible / verdict (garder, écarter, à tester) depuis ton angle
POURQUOI : 3 arguments au plus
RISQUE PRINCIPAL
CONDITIONS
CE QUI ME FERAIT CHANGER D'AVIS
CONFIANCE : faible / moyenne / forte
(L'avocat du diable remplace POSITION par l'attaque de la méthode qui semble favorite.)
