# Fiche du board complet (2026-12-13) : méthode de l'étape 2, et propositions libres

MODE BOARD : tu réponds seul, sans lancer ton équipe.

SUJET : Pour finir l'étape 2 du moteur (la défense), faut-il d'abord ajouter tous les grands principes de défense qui manquent puis ajuster les chiffres une fois tout en place, ou continuer à corriger chaque déséquilibre dès qu'il apparaît ? Et, au-delà, qu'est-ce qui, selon toi, a un réel intérêt à être ajouté, changé ou réorienté dans le projet ?

POURQUOI MAINTENANT : Raphaël trouve que « la tâche 2.2 s'éternise » (2.2a à 2.2h, huit sous-tâches en trois jours) et propose : finir d'abord la défense avec tous ses grands principes, puis ajuster quand tout est prêt. Il veut que le board tranche, et que chaque chef propose, s'il y voit un réel intérêt, n'importe quoi d'autre (tâche, étape, changement de direction) ; chaque proposition sera étudiée par les autres au tour 2.

OPTIONS SUR LA TABLE (question 1) :
- A. Principes d'abord : ajouter dans l'ordre les grands principes qui manquent (protéger l'axe devant le but, duel au sol et faute, tacle et dribble, jeu de tête, mesures de l'étape 2), ne corriger en route que les défauts de logique (bugs, comportements absurdes comme la passe de 1:27), et garder tout ajustement chiffré (buts, tirs) pour les cycles de 2.6.
- B. Comme A, mais régler d'abord la cause des 54 buts avant d'ajouter le reste.
- C. Méthode actuelle : corriger chaque déséquilibre dès qu'il apparaît.
- (Vous pouvez en proposer d'autres.)
QUESTION 2 : tes propositions libres, s'il y en a (0 à 3), chacune avec son intérêt réel et son coût. Rien n'oblige à proposer.

FAITS ÉTABLIS :
- Plan de l'étape 2 (`memoire/suivi-des-etapes.md`) : faits et validés sur le Mac de Raphaël 2.0a à 2.2f ; fusionnés, fiche à passer : 2.2g (contrôle raté, geste) et 2.2h (receveur visé sans réaction). Restent : 2.0b (seuils réels fautes, duels aériens, tacles), 2.3a-b (duel au sol, faute, coup franc), 2.3c (tacler, dribbler), 2.4 (jeu de tête), 2.5 (mesures au lot), 2.6 (cycles de correction, où la règle des 3 cycles commence à compter). Puis verdict de fin de prototype (continuer à 22 agents ou repli par zones).
- Ce qui a été corrigé le 13 au fil de l'eau : réaction 0,3 → 0,7 s (source probable) ; le passeur lit la ligne au temps ; contrôle raté physique (taux Wyscout sur 1 826 matchs) ; le receveur visé n'attend pas. Effet de 2.2e repéré par Raphaël (passe de 1:27) : un défaut de logique introduit par une correction précédente.
- Match 42 aujourd'hui (main, `5bb6.6063.391a`) : 54 buts, 155 tirs ; **aucun des 155 tirs n'a de défenseur de champ entre le tireur et le but** ; tirs à 13,8 m en médiane. Le CTO pense que tout le saut vient de 2.2h, et voit deux causes possibles : personne ne protège l'axe devant le but, et le marqueur du receveur part 0,6 s après lui.
- Le principe « protéger l'axe et le but » n'existe pas encore dans les règles (aucune règle de placement « côté but » ni de fermeture de l'angle de tir) ; une recherche est prête à partir.
- Coûts constatés : un board complet ≈ 1 million de tokens ; une tâche de code 130 000 à 330 000 ; un lot de 1 300 matchs ≈ 1 h 45.

CONTRAINTES CONNUES : Raphaël ne code pas ; il teste chaque tâche avec une fiche courte sur son Mac. Principe de Raphaël : reproduire le vrai football avec une source, jamais viser un chiffre ; un chiffre anormal est un signal, pas une cible. Règle des 3 cycles sans progrès → plan de repli. Fusion automatique dans main après Qualité et CTO. Budget 200 à 300 €/mois ; limite d'usage du forfait Claude (Max, Ultra à partir du 22 décembre). La durée de développement n'est pas un critère.

CONTEXTE DU JEU : jeu de gestion de football solo sur ordinateur, payant, monde entièrement fictif, pour passionnés de tactique. Deux piliers : une tactique profonde que le moteur respecte, et un moteur de match à 22 agents en 2D qui produit le résultat (jamais l'inverse), près de la moitié du développement. Aucune vérité affichée (pas de note globale, pas de valeur marchande, pas de jauge). Raphaël, seul, 5 à 7 h par jour, décide ; une organisation de 12 chefs et 72 sous-agents produit. Technologie : C# .NET 10, visionneuse HTML ; Godot à confirmer plus tard.

CE QUE LE BOARD DOIT RENDRE : un choix entre A, B, C (ou une autre option), et pour chaque proposition libre retenue, oui / non / à quelles conditions.
