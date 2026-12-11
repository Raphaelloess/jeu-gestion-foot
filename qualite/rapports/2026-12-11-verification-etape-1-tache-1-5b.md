# Vérification : tâche 1.5b, mesures et lot à treize scénarios (2026-12-11)

VERDICT : ACCEPTÉ

## Ce que j'ai réellement fait
- `./simu verifier` : 848 sur 848. Match 42 : `bfca.f943.0f09`. Factice 42 : `2bc9.97be.63b1`.
- Lot factice de 6 matchs, comparé à celui du code d'avant 1.5b (extrait de `HEAD~3` dans /tmp, lancé) : tableaux identiques, seule la durée (0 s contre 1 s) et la ligne « Préparation… » diffèrent.
- `./simu lot --matchs 10` deux fois : identiques, sauf la durée ET les lignes « Durée estimée » (1 min 21 s contre 1 min 23 s). Écart petit, voir plus bas.
- Recomptage par mon propre script Python sur trois journaux rejoués (graine 3 ; base, tirs-de-loin-5, bloc-hauteur-5), comparé à `matchs.csv` : passes tentées 1113 / 1049 / 1061, tirs de A 66 / 87 / 54, somme des distances de tir 86751 / 159009 / 70026 cm, trames de possession B 23570 / 22373 / 23010, somme du dernier défenseur 85966478 / 86581775 / 92630598 cm. Tout est identique au centimètre, et les empreintes aussi (ETA1, SOU-C9, EXE-F1 vérifiées). Script jeté avec /tmp.
- `paquets.csv` : SOU-C9 10 paquets sur 10, valeurs recalculées juste ; SOU-C5b recompté à la main depuis `matchs.csv` (centres de B) : 5 sur 10, égalité = « non ». Idem SOU-C4b.
- Copie jetable : voir point 5. Lot de 100 lancé en entier.
- Fiche de test suivie à la lettre, lot de 100 compris. `./simu nettoyer` fait, copie supprimée.

## Constats
1. Non-régression : conforme.
2. Déterminisme : conforme, avec la réserve ci-dessus (lignes de durée estimée).
3. Recomptage : conforme (voir plus haut).
4. SOU-C5b : l'effet est réel mais petit (0,57 contre 0,99 centre par match, 57 contre 99 centres sur 100 matchs, soit 1,7 fois). Le ROUGE vient du test trop fin à 100 matchs. Un paquet de 10 matchs ne contient que 2 à 11 centres (grande largeur) et 6 à 13 (étroit). Les deux paquets en échec sont des égalités exactes (6 contre 6, 11 contre 11). Avec une loi de Poisson aux moyennes mesurées, un paquet de 10 matchs est dans le sens 83 % du temps (égalité 6 %), donc 10 sur 10 seulement 15 % du temps ; à 100 matchs par paquet (lot de 1 000), plus de 99 %. Réserve : Poisson est une hypothèse, non mesurée. Le lot de 1 000 n'a pas été lancé.
5. Les tests savent échouer. Seuil : ETA1 850-950 changé en 1000-1200, il passe ROUGE à VERT ; sens de SOU-C9 inversé, il passe VERT à ROUGE (0 paquet sur 10) ; total 10 sur 14 devient 9 sur 14. Tactique : consigne `tirs_de_loin` de `base-442-tirs-de-loin-5` remise à 1, SOU-C9 devient ROUGE (écart 0.00, 0 sur 10), seule ligne qui bouge. Garde-fou : à 2 matchs, les tests de sens affichent NON MESURÉ (lot trop petit).
6. Fiche : étape 1 exacte. Étape 2 exacte (20 lignes, « hors compte », contrôle CORRECT, « 10 sur 14 », durée 1 min 19 s). Étape 3 exacte : SOU-C9 18.57 contre 9.50, EXE-F1 43.08 contre 32.04. Étape 4 exacte : 13 sur 14, seule SOU-C5b ROUGE (8 paquets sur 10), contrôle CORRECT, durée 8 min 37 s sur 4 cœurs. Mes valeurs à 100 sont celles du rapport du développeur, au chiffre près. Étape 5 exacte.
7. Règles fixes : monde fictif (Équipe A et B), le lot lit les résultats du moteur, rien du hors-périmètre constaté.

## À reprendre
Rien de bloquant. Observations :
- La fiche dit « environ 5 min sur ton Mac » pour 100 matchs : 8 min 37 s ici sur 4 cœurs, 5 min n'est pas démontré. Le CEO devrait le dire à Raphaël.
- « Tableaux identiques sauf la durée » n'est pas tout à fait vrai : la ligne « Durée estimée » varie aussi. À signaler dans le LISEZMOI.
- Le rapport du développeur annonçait une estimation affichée de 21 min ; j'ai vu 17 min puis 9 min 1 s (refaite). Trop haute au départ, comme dit.
- À VALIDER PAR RAPHAËL : constat à 100 matchs, ou paquets plus gros pour SOU-C5b (proposition du développeur, non appliquée).
