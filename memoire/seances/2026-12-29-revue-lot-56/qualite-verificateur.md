# Vérification : lot 56 (R282 réception, R283 reprise de course), commit 918e9f5

VERDICT : ACCEPTÉ (deux réserves non bloquantes, aucune bloquante)

## Ce que j'ai réellement lancé
- `dotnet build src/Commande/Commande.csproj -c Release --no-incremental` : 0 avertissement, 0 erreur.
- Tests ciblés (TestsDesInterdits, Architecture, TestsDesDonneesDuMoteurAgents, TestsDeLaPhysiqueMinimale, TestsDuMoteurAgents, TestsDuLot56 R2/Chaque/Cles) : 320 réussis, 0 échec. Séparément : TestsDesInterdits 211 (139 ms), TestsDArchitecture 11. Test d'empreintes long et suite complète : non lancés (consigne).
- `./simu match --graine 42` : 6adb.4c65.52ef ; `--graine 18` : 6902.564c.223a (conformes).
- `./simu rejouer --graine 1 --lots F --a 13:00` : rejoué ebe4.e6ed.25ba ; avec les clés R282 et R283 : ad30.c013.39db et « Identique au journal enregistré : OUI » (à la 2e exécution, voir réserve 1).
- Chiffres du LISEZMOI retrouvés EXACTEMENT dans `lot-56-receptions-F-graines-1-a-4.txt` (4 855 = 3 938 + 1 + 916 ; 3 256 = 67,1 % ; 0,95 ; 0,81 ; 502/3 256 = 15,4 % ; 46,2 % ; 43,6 % = 21,1 + 22,5 ; 4,63 / 2,12 m/s ; 2,88 / 2,78 / 3,49 / 3,89 ; 3,39), `lot-56-journaux-graines-1-a-8.txt` (3,38 → 3,61 → 3,73 ; 2,90 → 3,26 ; 40,5 → 34,4 → 32,1 % ; 135,8 → 138,5 → 139,6 km ; 0,92 ; 0,61/0,70/0,73 ; 16,1/10,2/9,4 % ; visites 39,62/40,38/42,62), `lot-56-resume.txt` (15,75 → 17,28 ; +1,53 [−0,85 ; +3,91] ; buts 2,69 ; tirs 11-18 m +1,41 ; passes, tacles, dribbles, fautes, « ajoute au lot 53 » ; dribbles 8 graines 11,06/9,81/10,00), `lot-56-regles-seules` (0,91 ; 3,45 ; 3,46 ; 3,60), `lot-56-trois-minutes` (minutes 3,75/4,08/3,51 et 3,45/3,57/4,06 ; A8 13:01.7 → 5,67 ; B10 169° → 1,51 ; A10 v1 = 0,00 ; B8 6,3 s 1,91 m/s 97 % ; B9 6,6 s 94 %), `lot-56-empreintes-des-journaux.txt` (31 lignes « identique », « 31 sur 31 »).
- Arithmétique refaite : +0,23 m/s = +6,8 % (« +7 % ») ; 15,75 + 1,53 = 17,28 ; 18,25 − 18,28 = −0,03 ; 1,94 + 0,56 = 2,50. Tout tombe juste.
- Réglages `reception.*` (agents.json l. 1925-1940) : les trois portent « SANS SOURCE, point L56-n ; HYPOTHÈSE ». La fiche 04 dit bien « aucun chiffre trouvé » sur le premier contrôle.
- Marqueur `@@` : 0 dans le LISEZMOI. Chemins cités (LeLot56.cs, InterrupteursDuLot56.cs, TestsDuLot56.cs, trois programmes `*_lot_56.py`, sorties `lot-56*`, `empreintes-agents.json`, `Interrupteurs.cs`) : tous existent. Comptes 387 réglages cohérents avec les tests passés. Mutants survivants M7 (équivalent) et M13 (branche gardien non couverte) signalés dans le LISEZMOI. Retour d'expérience présent. Conclusion honnête (PARTIEL, « les trois minutes ne montrent pas de gain », contre-exemple A10 gardé).
- `git status` : propre (je n'ai rien modifié). /tmp : mes 37 dossiers `simu-tests-*` supprimés ; 1 893 restent, hérités d'avant ma séance.

## Réserves (aucune bloquante)
1. NON BLOQUANTE. `jeu/LISEZMOI.md`, section 3 « Pour regarder » : `rejouer` compare le journal enregistré le plus récent. Si l'on lance d'abord la commande sans les clés (ebe4) puis avec, ou l'inverse, la première réponse est « Identique : NON » (je l'ai obtenu aux deux premiers essais). Correction : ajouter une ligne « si `Identique` affiche NON parce qu'un autre `rejouer` a précédé, relancer la même commande une seconde fois ; l'empreinte du match rejoué reste celle annoncée ».
2. NON BLOQUANTE. M13 : la garde « jamais pour un gardien » de R282 n'a aucun test qui la distingue (cause non élucidée par l'auteur). Correction (tech-moteur-physique, lot suivant) : trouver pourquoi le gardien freine à 5,40 m/s sans la garde et écrire un test où la garde seule change le résultat, ou retirer la phrase du LISEZMOI si la garde est inutile.

## À signaler (hors de ma spécialité)
Aucune source sur la vitesse à la réception (L56-4) ; la Décision ne prévoit pas la rotation de R283 ; 135,8 à 139,6 km contre 108 à 115 réels (déjà signalés dans le LISEZMOI).
