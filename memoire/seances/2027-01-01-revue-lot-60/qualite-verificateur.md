# Vérification : lot 60 (R290 et R291, éteints par défaut)

VERDICT : À REPRENDRE (une réserve bloquante mineure : deux chiffres sans fichier gardé ; le reste est conforme)

## Ce que j'ai refait
- Build Release : 0 erreur, 5 avertissements, tous dans des fichiers de tests d'anciens lots (xUnit2029/2000 ; aucun dans les fichiers du lot 60). Pas de nouvel avertissement.
- TestsDesInterdits : 219 passés. Architecture : 230 passés (les 219 + 11). TestsDuLot60 (sauf InterrupteurMatchs) + TestsDesDonneesDuMoteurAgents + PhysiqueMinimale + TestsDuMoteurAgents : 106 passés, 0 échec (402 réglages confirmés dans agents.json et dans les deux tests de comptage).
- Empreintes refaites : graine 42 = 6adb.4c65.52ef ; 18 = 6902.564c.223a ; K14 graine 1 = 4aca.4d75.32b2 ; K14+R290+R291 graine 1 = 85f2.4d41.9574, et `rejouer --a 13:00` affiche « Identique au journal enregistré : OUI » avec la même empreinte. Tout conforme.
- Dossiers /tmp/simu-tests-* : 39 créés par mes tests, supprimés ; 0 restant. `git status` propre (aucun fichier modifié par moi).
- Chiffres du LISEZMOI retrouvés dans les fichiers gardés : 153,6 sur 185,8 (bilan graines 1-8) ; 12,8 % → 21,0 % et 0,081 → 0,134 et 3,77 → 3,33 et 182,7 → 216,0 (comparaison 1-3) ; tirs 20,28 → 20,62 +0,34 [−1,11 ; +1,80], buts 3,03 → 2,69, 11-18 m 10,12 → 10,47 (resume.txt) ; 3,74 → 3,88, 10,1 → 6,3 %, 31,0 %, 185,8 → 92,4, 57,8 (bilan) ; 138,7 → 140,9 km, 49,7 % (journaux) ; 5 205 possessions, 70 947 pas, 1 047 attentes, 78,0 / 93,1 / 21,4 / 28,1 % (arrêts K14) ; 35 % = 34 sur 98 (tenue-du-trot) ; 18 mutants = 18 lignes, 18 « Failed » (mutations.txt) ; 16 journaux sur 16 (empreintes-journaux) ; 3 minutes : 892 pas, 3,93, 25,9 %, 33,4 %, 7 puis 2 arrêts (trois-minutes). Arithmétique : 153,6/185,8 = 82,7 % ; 3,88/3,74 = +3,7 % ; +0,14 m/s ; 20,62−20,28 = +0,34 ; 3,03−2,69 = −0,34 ; 34/98 = 34,7 % ≈ 35 %. Tout juste.
- Tests : 19 cas (9 tests + 6 + 4) = annonce du LISEZMOI. Réglages tous étiquetés « SANS SOURCE … HYPOTHÈSE » dans agents.json (L60-1 : trot et protection ; L60-2 : rayon) et dans LeLot60.cs ; L60-3 (la Décision ne voit pas les règles) écrit comme choix volontaire. Aucun marqueur @@TESTS@@. Chemins cités existent (13 fichiers lot-60*, 7 programmes). Retour d'expérience présent (6 points). La première mesure sans la marge est gardée (`lot-60-premiere-mesure-sans-la-marge.csv` et `-resume.txt`) et nommée comme périmée dans le LISEZMOI. Conclusion : « PARTIEL, modeste », recommandation d'allumage assortie de « +0,14 m/s seulement » et « à décider par le CEO » : honnête.

## Réserves
1. BLOQUANTE (mineure) : `jeu/LISEZMOI.md` ligne 7037 (retour d'expérience, 3e point) cite « 126,5 arrêts par match au lieu de 92,4, la vitesse 3,87 au lieu de 3,88 » pour la première mesure ; ni 126,5 ni 3,87 n'existent dans aucun fichier gardé (`lot-60-premiere-mesure-sans-la-marge*.csv/-resume.txt` ne contiennent que les comptes du CSV, pas les arrêts ni la vitesse du porteur ; journaux non gardés). Le même texte proclame « Chaque chiffre vient d'un fichier gardé ». Correction : soit garder la sortie de `conduite_avec_ballon_lot_60.py bilan` de la première mesure dans `qualite/balayage/2026-12-23/lot-60-premiere-mesure-sans-la-marge-bilan.txt` (si les journaux existent encore, sinon impossible), soit écrire dans le LISEZMOI « chiffres notés en séance, journaux non gardés, non vérifiables » ou retirer 126,5 et 3,87.
2. Non bloquante : `lot-60-premiere-mesure-sans-la-marge-resume.txt` ne dit pas dans son contenu qu'il est périmé (seul le nom et le LISEZMOI le disent) ; ajouter une première ligne « mesure périmée, avant la marge de calcul de R290 ».
3. Non bloquante : le texte dit « aucune hausse décelable des tirs, des buts ni des visites » mais R290 seule a tirs_d1 +0,75 * et, sur 8 graines, passes reçues −13,75 * avec les deux règles (lot-60-resume.txt) ; le LISEZMOI mentionne le premier, pas le second. Ajouter la ligne dans L60-4.
4. Non bloquante : le test d'empreintes long (InterrupteurMatchs) et les 464 cas annoncés n'ont pas été relancés (consigne) ; mes empreintes à la main recoupent son contenu.

## Signalé hors périmètre
Le journal du 3 minutes 15:54,8 (B2, graine 1) cité comme déclencheur du défaut n'est pas gardé : le LISEZMOI le dit (« journal non gardé »), donc honnête.

FAIT : lot 60 relu et refait ; empreintes et tests ciblés verts, chiffres retrouvés, une citation sans source à corriger.
FICHIERS : /home/user/jeu-gestion-foot/memoire/seances/2027-01-01-revue-lot-60/qualite-verificateur.md
COMMENT VÉRIFIER : relancer les commandes des empreintes ci-dessus ; `grep -rn "126[.,]5" qualite/balayage/2026-12-23/lot-60*` ne trouve rien.
À VALIDER PAR RAPHAËL : allumer ou non le lot (+0,14 m/s seulement), L60-1 à L60-3.
CE QUI RESTE : suite complète et test d'empreintes long non lancés (consigne).
