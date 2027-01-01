# Vérification : lot 61 (R292, R293, temporisation du porteur), dernier commit db609d6

VERDICT : ACCEPTÉ (aucune réserve bloquante ; 3 réserves non bloquantes)

## Ce que j'ai réellement lancé
- Build Release sans cache : 0 erreur, 5 avertissements, tous dans de vieux fichiers de tests (TestsDeLAnticipation, TestsDeLUsure, TestsDuPressingSurLaPasse, TestsDuLot15, TestsDuLot46) ; aucun dans un fichier du lot 61 : aucun nouveau.
- TestsDesInterdits : 221 passés (annoncé 221). Architecture : 11 passés.
- Ciblés (TestsDuLot61 sauf InterrupteurMatchs, DonneesDuMoteurAgents [403 réglages], PhysiqueMinimale, TestsDuMoteurAgents, CorrectionsDuDiagnostic, TestsDuPorteur) : 284 passés, 0 échec, 2 min. Suite complète non lancée (consigne).
- Empreintes refaites avec ./simu match : éteint graine 42 = 6adb.4c65.52ef, graine 18 = 6902.564c.223a ; K14 graine 1 = 4aca.4d75.32b2 ; K15 = 85f2.4d41.9574 ; K15+R292+R293 = af65.2684.af7c ; rejouer --a 03:57 : « Identique au journal enregistré : OUI », af65.2684.af7c. Tout conforme.
- Disque : un `dotnet test` de 284 tests a laissé environ 170 dossiers /tmp/simu-tests-* ; supprimés.

## Chiffres du LISEZMOI retrouvés dans les fichiers gardés (les fichiers écrivent 11.7 avec un point)
Exacts : 2 119 temporisations sur 18 036 décisions = 11,7 % ; 18,5 % (392) ; 65,0 % (1 377) ; 30,1 % (638) ; 64,8 % / 51,4 % ; écart médian 0.0025, 64 % attente ; 1 570 attentes, médiane 0,5 s, 0,1 % d'au moins 2 s ; 368 arrêts = 92,0 par match, 323 sous 2 m (87,8 %, dit « 88 % ») ; 31,3 % sous 3 m/s, 37,9 % à 0-0,5 s ; Wyscout 388 755 gardes, 88,9 % nuls ; moteur 3,40 m/s ; duel prévu 12,6 % (horizon.txt ligne 2) et 20,7 % (ligne 6) ; journaux 3,88 → 3,94, 31,0 → 28,9, arrêts 92,4 → 84,6 (57,8 → 46,2), 13,8 → 12,0 pas, 140,9 → 140,6 km, passes 565,31 → 620,38, perdues 16,3 → 14,9 % ; CSV tirs 20,62 → 19,72 (−0,91 [−2,85 ; +1,04]), tirs_d2 10,47 → 9,56, passes 606,28 → 667,06 (+60,78) ; trois minutes 3,67 m/s, 36,6 % ; R292 : 433 décisions = 54,1 par match ; empreintes journaux 16 sur 16 égales ; mutations : 26 lignes M, 26 « Failed » (tués), 0 survivant.
Arithmétique : +0,06 m/s = +1,5 % ; 606,28 → 667,06 = +60,78 ; écarts du tableau cohérents (à 0,01 près d'arrondi : buts 2,69 − 2,09 = 0,60 écrit −0,59, écart apparié, normal).

## Constats par contrôle
1 Existence : tous les fichiers cités existent (le seul « manquant » de mon script est `../qualite/...candidate-ensemble-3.txt`, chemin relatif valide depuis jeu/). 0 marqueur @@. 403 réglages concordent (test, agents.json, LISEZMOI). Plan lot-61 dans Plans.cs.
2 Complet : R292, R293, interrupteurs éteints, 15 cas de test, mutations, retour d'expérience (LISEZMOI ligne 7030) : présents.
3 Marche : voir ci-dessus.
4 Règles fixes : aucun vrai nom ; aucune cible de tirs/buts ; aucune vérité affichée ; Physique non touchée.
5 Vérifiable par Raphaël : le bloc « Pour regarder » fonctionne tel quel (testé : OUI + af65.2684.af7c).
Conclusion du lot : « négatif à partiel, ne pas allumer R293 » est honnête et soutenue (passes +60,8 vs réel 409 ; vitesse +0,06 m/s ; « le défaut n'a pas disparu »).
« Hypothèse » : R292 et protection.rayon (L61-1) la disent en toutes lettres (LISEZMOI et agents.json « HYPOTHÈSE »).

## Réserves (toutes NON BLOQUANTES)
1. jeu/LISEZMOI.md, section « Lectures à valider », L61-2 : le mot « hypothèse » n'y figure pas (seule la phrase « aucune mesure réelle d'un appel »). Correction : ajouter « hypothèse » devant « trois valeurs du fichier ». L61-3 (aucune durée fixée) n'a pas de réglage, donc rien à qualifier.
2. Fuite disque : ~170 dossiers /tmp/simu-tests-* restent après 284 tests ciblés (nettoyés par moi). Correction (tech-outillage/tests) : que les tests suppriment leur dossier à la fin. Hors lot 61.
3. jeu/LISEZMOI.md, section lot 61 : « tirs −0,91 » et « buts −0,59 » sont des écarts appariés, donc ≠ différence des moyennes affichées (0,90 et 0,60) ; ajouter « écart apparié, arrondi » pour éviter un faux « erreur de calcul » à la relecture.

## Hors périmètre (signalé)
Le retour de Raphaël sur les actions 1 à 3 (perte de balle du 7 rouge, contrôle sur corner, finition du joueur bleu) n'est pas traité par le lot 61 : à passer à qualite-realisme / tech-moteur-ia (contrôle d'un corner tiré fort, choix de passe en contre-attaque, enchaînement parfait contrôle-dribble-tir).

CE QUI RESTE : suite complète et test d'empreintes long (InterrupteurMatchs) non lancés, par consigne ; les empreintes qu'il couvre ont été refaites à la main.
