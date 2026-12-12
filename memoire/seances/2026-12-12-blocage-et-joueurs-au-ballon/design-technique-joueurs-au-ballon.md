# design-technique : au plus k joueurs au ballon, passes coupées dès la frappe (2026-12-12, lancé sur Opus)

Suite donnée par le CEO : joueurs_au_ballon.py lancé, « RÉSULTAT : aucun écart » ; valeurs reportées dans la proposition, avec une remarque (les 10 adversaires ont leur point après le contact du receveur).

Rapport rendu (points principaux) :
- Proposition : specs/moteur-de-match/propositions/2026-12-12-joueurs-au-ballon.md ; calcul : calculs/joueurs_au_ballon.py.
- Sujet 1, cause : 2.1e cherche le point d'accès jusqu'à l'arrêt du ballon ; après 6 à 9 s, presque tout adversaire peut rejoindre un ballon qui s'arrête.
- Sujet 1, règle (motif `interception`, ballon au sol avec partenaire visé) : candidats classés par pas où le ballon atteint leur point, puis celui qui court déjà, puis distance, puis numéro ; remplacé seulement par un candidat strictement plus tôt ; les autres reprennent la cible de leur Décision. `chasse.k_interception` = 1 (1 à 10 ; 10 = règle d'aujourd'hui). k = 1 sans source chiffrée (principe « un joueur attaque le ballon, les autres tiennent leur place »). Compteurs lisibles dans le journal : adversaires envoyés par passe ; tirs dans les 10 s après une coupe ratée, selon le nombre envoyé.
- Sujet 2, cause : R58 cherche le contact dès le premier segment ; un presseur à moins d'1 m touche à coup sûr, même si la passe part dans son dos. R37 voit toutes les lignes fermées à 0,743 par ce presseur.
- Sujet 2, réalisme : 20,9 % de passes touchées par un adversaire en 0,2 s, contre 3,12 % en 0,4 s (repère R19) : environ 7 fois trop.
- Sujet 2, correction : (a) recommandée, `controle.rayon_surpris` = 0,4 m pendant la réaction d'un joueur surpris depuis la frappe (le visé jamais surpris ; 1,0 m = règle d'aujourd'hui) ; (b) en complément, R37 ne compte plus dans la fermeture un adversaire au niveau du ballon ou derrière (à `design-tactique`) ; (c) chance de contre tirée, en réserve.
- À VALIDER PAR RAPHAËL : un seul défenseur part sur une passe et le bloc garde sa forme ; un joueur collé au passeur ne coupe plus que la passe jouée dans ses jambes.
- Ordre proposé : compteurs sur main ; règle testée à k = 10 (empreinte identique) ; puis k = 1.
- Signalé : R55 (tir contré) peut avoir le même défaut ; R76 « presser » colle le presseur à 0,77 m (à `design-tactique`).
