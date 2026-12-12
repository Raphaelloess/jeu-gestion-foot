# chef-cto : relecture de 2.1e (2026-12-12, lancé sur Opus)

Mesure du CEO (script de comparaison du CTO, adapté aux noms du journal), match 42 :
- main : buts 15, tirs 63, passes 1 474 ; possessions gagnées par interception 561, ballon libre 229 ; pas en motif `interception` 89 375, dont 4 411 sous 1,5 m/s.
- etape-2-1e : buts 40, tirs 118, passes 1 655 ; interception 689, ballon libre 281 ; pas en motif `interception` 56 004, dont 4 737 sous 1,5 m/s.
L'hypothèse « moins d'interceptions » n'est donc PAS confirmée en nombre (689 contre 561) ; ce qui baisse nettement, c'est le temps passé à courir vers le ballon (−37 %). Le verdict « retouche » tient quand même (filet ~98 par match).

Rapport rendu (mot pour mot) :

CTO, relecture de 2.1e. Je n'ai pas pu lancer git : j'ai lu les quatre rapports, la spec (R57, Variante 2.1e, l. 654-699) et le patch `tech-moteur-physique-variante-inachevee.patch`, base du commit. Je n'ai utilisé aucune information de la mémoire.

**1. Diagnostic du (1)**

Explication probable : les défenseurs coupent moins de passes.
- Avec 0,1 s de marge, « attend » exige n_attente ≤ k − 1 sur le *premier* point où n_attaque ≤ k. Pour un joueur loin de la trajectoire, c'est presque impossible.
- 611 « attend » sur 840 signifie donc surtout des n = 0 : joueur déjà à 1 m du point, élan ignoré. C'est fréquent pour les presseurs (distance médiane de 0,77 m au diagnostic).
- Ce joueur freine et se pose. Lancé à 5 m/s, il lui faut environ 2 m pour s'arrêter : il sort du rayon, rate le ballon, et le filet le relance (73 cas).
- Avant, le même défenseur traversait le couloir à pleine vitesse.
- Second défaut : un point où la copie sans freinage tourne à 1,01 m est déclaré « jamais ». Le défenseur rapide saute alors les points proches et vise plus loin, vers son but.
- Résultat attendu : moins d'interceptions, des possessions plus longues, plus de tirs dans les deux camps.

Ce n'est pas prouvé. (Script de vérification fourni ; résultat du CEO en tête de ce fichier.)

**2. VERDICT : retouche avant d'accepter**

Le filet devait ne jamais servir, il sert 98 fois par match. La prévision « attaque le plus souvent » est fausse. Régler 192 valeurs aux cycles de 2.6 pour compenser un défaut d'estimation le figerait dans l'équilibrage.

CONSIGNE pour design-technique :
« Retouche de la variante 2.1e sous R57. Sources : `memoire/seances/2026-12-12-etape-2-tache-2-1e/tech-moteur-physique-code.md` (filet, 611 attend sur 840, match 42 de 15 à 40 buts). Trois défauts de règle. (1) n = 0 ignore l'élan : un joueur à `controle.rayon` du point mais lancé à l'opposé en sort. Redéfinis le temps lancé pour compter l'élan. Proposition à examiner : le point Q_k est atteint si la copie est à `controle.rayon` de Q_k *au pas k*, et pas seulement à un pas ≤ k. Pour l'attente : à partir de n et jusqu'à k. (2) La copie sans freinage qui tourne à 1,01 m rend « jamais » : aucun point ne doit être rejeté pour cette raison. Choisis le remède (distance au segment parcouru pendant le pas, ou autre) et dis s'il reste cohérent avec le contact de R58. (3) Corrige la prévision « attaque le plus souvent ». Ajoute à `course_sol.py` un cas n = 0 avec élan et un cas de rotation à 1,01 m, et lance-le. Corrige aussi : le test 8 (S22 « attend »), la ligne « Marge » de S22, le compte des réglages (192). Le filet reste, avec pour cible zéro déclenchement. »

CONSIGNE pour tech-moteur-physique (après la relecture de design-tactique) :
« Code la retouche de 2.1e sur la branche `etape-2-1e`, selon la spec révisée. Ajoute des compteurs hors journal : choix attend et attaque par motif (`reception`, `interception`, `ballon_libre`), déclenchements du filet. Rends, main contre branche, sur le lot de 100 matchs : buts, tirs, passes réussies, interceptions, ces compteurs, et la durée du lot. Rends aussi la sortie du script de comparaison sur le match 42. Lance chaque exemple affiché dans ton rapport. Si le filet dépasse 1 déclenchement par match ou si les buts restent au-delà de deux fois ceux de main, arrête-toi et rends les chiffres. »

**3. Le (4), la durée du lot**

À traiter plus tard, par `tech-performance`, mais avant les cycles de 2.6. Ne pas optimiser avant la retouche. Si le lot dépasse encore 15 minutes après la retouche, mission à tech-performance.

**4. Écarts de spec**

design-technique les corrige dans la même retouche. Le CEO vérifie ensuite que le compte des réglages correspond à `2cef.cd47.993b`.

À noter : le 13 sur 14 du lot ne rassure pas. SOU-C4a passe de +13,90 à −21,31 et aucun indicateur ne contrôle les buts ni les tirs. C'est à signaler à `qualite-simulation`.
