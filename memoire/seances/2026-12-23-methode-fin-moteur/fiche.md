# Fiche de comité : méthode pour finir le moteur de match (2026-12-23)

MODE BOARD : réponds seul, sans lancer d'équipe. Réponse courte (une page maximum), format imposé ci-dessous.

SUJET : Quelle méthode adopter pour amener le moteur de match à un état « assez réaliste pour passer à la suite du jeu », alors que la méthode actuelle (corriger les comportements un par un, par lots) avance lentement ?

POURQUOI MAINTENANT : Raphaël a demandé une réponse objective sur le rythme. Constat du CEO : on avance lentement et pas en ligne droite. Le moteur est commencé depuis le 10/12 ; 16 lots de corrections codés, tous éteints par défaut (rien n'est allumé dans le jeu). Les chiffres font le yo-yo (ex. penalty ajoutés au lot 15 : tirs et buts remontent). Le CEO a proposé une alternative (régler d'abord les grands chiffres par quelques réglages globaux) ; Raphaël veut qu'un comité l'examine.

OPTIONS SUR LA TABLE (les membres peuvent en proposer d'autres) :
- A. Statu quo : continuer lot par lot (un comportement réel + source + interrupteur + empreintes + Qualité + CTO), lots 16, 17… sans critère d'arrêt chiffré.
- B. Réglages globaux d'abord : quelques paramètres globaux (précision, cadence de tir, etc.) amenés vers les ordres de grandeur du vrai foot, puis comportements affinés ensuite.
- C. A resserré : comportements classés par poids (ordre du diagnostic du lot 15), un seul étalonnage global par lot et sourcé (comme le coefficient 4 du lot 14b), et une règle d'arrêt (critère « assez bon » défini à l'avance par Raphaël, vérifié à l'œil et par un lot).
- D. Changer l'architecture de l'issue des actions : les 22 agents gardent déplacements et décisions, mais tir, duel, contrôle, passe interceptée sont tranchés par des probabilités sourcées sur données réelles (xG, taux par situation), au lieu d'émerger de la géométrie et des temps de réaction.
- E. Geler le moteur à un seuil « acceptable » et avancer sur le reste du jeu (menus, monde, économie), en revenant au moteur plus tard.

FAITS ÉTABLIS (sources : dépôt, branche du moteur, mesures du 20 au 23/12) :
- Bilan du 20/12 (jeu éteint, 195 matchs) : 33,7 buts par match (deux équipes) contre ~2,7 ; 113 tirs contre 23-28 ; 1,6 faute par équipe contre 11-13 ; possession toujours 50/50. Passes réussies 84,7 % et durée de jeu effectif : dans la fourchette réelle. 10 tests de sens tactique sur 14 verts.
- Programme de fin du moteur (21/12) : chantiers 0 à 5 codés, 2 230 tests verts. Lot différencié 20 graines : buts 88 → 110 → 34 → 30 selon les lots allumés ; R164 faisait remonter à 48 (laissée éteinte).
- Lots 11 à 15 (22-23/12) : jeu ouvert, gardien, fermer le tireur, étalonnage de la précision du tireur (14b), coups de pied arrêtés et cartons. Lot 14 fini : 30 tirs et 12,5 buts par équipe contre ~12 tirs et 1,3 réels. Lot 15 : penalty 28 % des fautes en surface, corners 1,35 au lieu de 4,6-5,7, rouges 0,70 par équipe, tirs 29-33 par équipe (2,4 fois le réel), part cadrée remontée de 39 à 52 %.
- Diagnostic du lot 15 : 6 lots de correction identifiés à la suite (défense de la surface, où va le ballon, cartons, valeur du ballon gardé, dispersion du penalty, part cadrée). Lot 16 spécifié.
- Rythme : un lot = environ une demi-journée (spec, code, 2 400 tests, mesure). La limite d'usage (forfait 100 $) coupe aussi le travail.
- Progrès réel : gardien corrigé, précision du tir proche du réel, milieux qui montent, coups de pied arrêtés et cartons existent.

CONTRAINTES CONNUES :
- Règle de Raphaël (12/12, inscrite dans CLAUDE.md) : « Reproduire le vrai football, jamais viser un chiffre. » Chaque correction reproduit un comportement réel appuyé sur une source de la Recherche ; un chiffre anormal est un signal, jamais une cible ni une condition d'arrêt. L'option B et toute règle d'arrêt chiffrée doivent être jugées à l'aune de cette règle (ou demander à Raphaël de la modifier explicitement).
- Règles fixes : le moteur produit le résultat, jamais l'inverse ; aucune vérité affichée ; monde fictif.
- Raphaël ne code pas : tout doit être vérifiable par lui (fiches à cocher sur son Mac).
- Forfait 100 $ : économiser ; la durée de développement n'est pas un critère.
- Rien n'est allumé dans le jeu : l'allumage des lots est la décision de Raphaël.

CONTEXTE DU JEU : jeu de gestion de foot solo, payant, sur ordinateur, monde fictif (Version indépendant). Le moteur de match simule 22 agents autonomes ; il alimente tout le jeu (saisons, mercato, tactique). Équipe : Raphaël (décide, teste), Claude (CEO, 12 chefs, 72 sous-agents).

CE QUE LE COMITÉ DOIT RENDRE : un choix entre les options (ou une combinaison, ou une autre option), à quelles conditions, et le critère qui dira « le moteur est assez bon ».

FORMAT DE RÉPONSE (une page) :
POSITION : option choisie ou oui / non / oui si… (une ligne)
POURQUOI : 3 arguments au plus, depuis ton angle uniquement
RISQUE PRINCIPAL : ce qui peut mal tourner si on te suit
CONDITIONS : ce qu'il faut pour que ta position tienne
CE QUI ME FERAIT CHANGER D'AVIS : un fait ou un chiffre précis
CONFIANCE : faible / moyenne / forte
(L'avocat du diable remplace POSITION par l'attaque de l'option qui semble favorite.)
