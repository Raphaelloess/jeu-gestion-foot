# Vérification : lot 59 (R288 et R289), commit 4672ecd

VERDICT : ACCEPTÉ (3 réserves non bloquantes, aucune bloquante). Conclusion du lot (mixte à négatif, ne pas allumer) honnête et cohérente avec les chiffres.

## Ce que j'ai refait (Release, un seul processus à la fois, /tmp/simu-tests-* supprimés ; aucun avant, aucun après)
- Build Release sans nouvel avertissement : 5 avertissements, tous dans d'anciens tests (xUnit2029/2000), 0 dans le lot 59, 0 erreur.
- TestsDesInterdits : 217 passés (annoncé 217). Interdits + architecture : 228 passés (217 + 11).
- TestsDuLot59 sauf InterrupteurMatchs + TestsDuMoteurAgents + PhysiqueMinimale + comptages (DonneesDuMoteurAgents, Seuils) : 106 passés, 0 échoué. agents.json : 399 valeurs (396 avant).
- Empreintes via `./simu match` : 42 = 6adb.4c65.52ef, 18 = 6902.564c.223a, F graine 1 = ebe4.e6ed.25ba, G graine 1 = 0d1f.71c5.7d19 : toutes exactes. G + R288 + R289 graine 1 = 71c6.e8fc.41cc (match, puis rejouer --a 38:50 : « Identique : OUI »).
- Champ regle_lot59 : écrit seulement si non nul (NotesDuPorteurEnFichier.cs, 1 ligne) ; `details` n'est calculé en plus que si R288/R289 allumée : éteint, rien ne change, et les empreintes éteintes ci-dessus sont intactes.
- Chiffres du LISEZMOI retrouvés EXACTEMENT dans les fichiers gardés (20+) : 859 sur 4 699 (18,3 %), 32 sur 859 (3,7 %), 246 sur 859 (28,6 %), 396 sur 859 (46,1 %), 60,7 % (652 passes) contre 11,4 %, 67,1 % (277 passes, moteur), Wyscout 67,0 % contre 85,3 %, 12,2 % contre 1,1 %, 14,6 % contre 11,5 %, 6,1 % contre 2,1 %, 82,6 % contre 82,8 %, 78,2 % ; 6,2 s / 10,3 s ; tirs 18,25 → 24,56 (+6,31 [+3,29 ; +9,33]), tirs 11-18 m 8,41 → 12,53 (+4,12), buts 2,50 → 3,16 (+0,66), passes 631,50 → 574,50 (−57,00), R288 passes −27,84, R289 passes −25,19 / conduites −23,78 ; vitesse 3,74 → 3,86, 9,6 → 8,7 %, 32,1 → 29,2 %, 139,7 → 139,9 km, possession 49,8 → 50,3 % ; déclenchements 2 937 / 2 920 / 141 sur 74 789 (91,8 / 91,2 / 4,4 par équipe et match : divisions justes ; « environ 8 % » : 5 716 / 74 789 = 7,6 %, arrondi acceptable).
- Phrase « 18,2 % → 16,2 % [15,7 ; 16,8] » : 108,78 / 597,56 = 18,20 % ; 87,12 / 537,34 = 16,21 % ; intervalle = Wilson sur 17 195 passes (écart-type 0,28 point, demi-largeur 0,55) : juste. Interceptées 85,34 → 64,25 = 14,3 % → 12,0 % : juste. Écarts −2,0 et −2,3 points : justes.
- Mutations : 34 mutants, 27 tués, 7 survivants (M3, M7, M8, M20, M21, M26, M27) ; le LISEZMOI les liste tous, dit que M7, M8, M20, M21, M26, M27 sont de vrais trous (M3 : équivalent probable) et les met dans « Ce qui n'est pas fait ». Conforme.
- Les trois réglages (transition.duree, adversaires_max, fermeture_max) sont marqués « SANS SOURCE… HYPOTHÈSE » dans agents.json et dans le LISEZMOI (points L59-1 à L59-3). Les chemins cités existent ; pas de marqueur @@TESTS@@ ; « Retour d'expérience » présent (ligne 7118 du LISEZMOI, lot 59 compris).
- Règles fixes : monde fictif, aucun vrai nom ; pas de cible chiffrée de tirs/buts (dit en toutes lettres) ; interrupteurs éteints par défaut, chacun ne porte que sa règle (plan à 4 configurations).

## Non rejoué (dit honnêtement)
Le test InterrupteurMatchs (long), la suite complète, la mesure 16 graines (33 min) et la mutation : je me suis fié aux fichiers gardés, dont les chiffres sont cohérents entre eux. Le git status était propre avant et après.

## Réserves (toutes NON bloquantes)
1. jeu/LISEZMOI.md, section 3 « Pour regarder » : la commande `./simu rejouer --graine 1 --lots "$G,r288…,r289…" --a 38:50 --sans-ouvrir` ne dit « Identique au journal enregistré : OUI » que si le dernier `./simu match` a joué les mêmes lots. Juste après un match G, j'ai lu « NON » (empreinte écrite 0d1f.71c5.7d19, rejouée 71c6.e8fc.41cc). Correction : ajouter avant la commande `./simu match --graine 1 --lots "$G,r288-le-bonus-ne-fait-pas-gagner-le-pari,r289-la-contre-attaque-se-conduit"` (affiche 71c6.e8fc.41cc), et préciser que le « NON » vient d'un autre journal enregistré. Même chose pour la vérification de G seul.
2. jeu/LISEZMOI.md (section 4 « Lecture » (2) et L59-4) : « les tirs montent de 34 % » ; 6,31 / 18,25 = 34,6 %, soit 35 %. Écrire « de 35 % » (ou « d'un tiers »).
3. jeu/LISEZMOI.md (début de section 4) : l'intervalle de passes perdues [15,7 ; 16,8] est un intervalle de Wilson qui traite chaque passe comme indépendante (pas d'écart apparié par graine, plus étroit que ceux du tableau). À préciser en une phrase, sinon un lecteur le comparera à l'écart apparié des tirs.
Aussi, à signaler au développeur (hors périmètre, code non touché) : dans jeu/src/Match.Agents.Decision/NotesDuPorteur.cs, le nouveau champ `_regleDuLot59` a été inséré entre le commentaire `/// <summary>` de `Decider` et `Decider` : le commentaire d'origine de Decider se retrouve au-dessus du champ.

## Constat de fond
Lot honnête : améliore ce que Raphaël regarde (perdues −2,0 pts, interceptées −2,3 pts, porteur 3,74 → 3,86 m/s) mais fait monter les tirs (+34 %) ; « ne pas allumer » est la bonne recommandation, à valider par Raphaël (L59-1 à L59-4).

FAIT : relecture du lot 59, tout refait sauf les très longs. FICHIERS : ce rapport seul. COMMENT VÉRIFIER : relancer les commandes ci-dessus depuis jeu/. À VALIDER PAR RAPHAËL : L59-1 à L59-4 (déjà dans le LISEZMOI). CE QUI RESTE : suite complète et InterrupteurMatchs non rejoués.
