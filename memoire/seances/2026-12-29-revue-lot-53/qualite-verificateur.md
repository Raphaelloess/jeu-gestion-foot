# Vérification : lot 53 (R276, R277), commit fd988ca

VERDICT : ACCEPTÉ, avec 3 réserves non bloquantes.

## Ce que j'ai refait
- Build : `dotnet build tests/Tests.csproj -c Release --no-incremental` : 0 erreur, 5 avertissements xUnit anciens (TestsDuPressingSurLaPasse.cs:906, TestsDuLot15.cs:281, etc.), aucun dans un fichier du lot 53. `src/Commande` : 0 avertissement, 0 erreur.
- Tests, un à la fois : TestsDesInterdits + Architecture = 215 réussis (204 + 11, 157 ms) ; TestsDuMoteurAgents + DonneesDuMoteurAgents + PhysiqueMinimale = 88 (22 + 17 + 49) ; TestsDuLot53 = 10 réussis (3 min 13 s). Non lancés : empreintes longues, suite complète.
- Empreintes : tout éteint 42 = 6adb.4c65.52ef, 18 = 6902.564c.223a ; F graine 1 = ebe4.e6ed.25ba ; F+R276+R277 graine 1 = 4d56.2cbb.a9cd. Les quatre sont conformes. `git status` propre après.
- Chiffres du LISEZMOI retrouvés dans les fichiers gardés (lot-53-diagnostic-F-graine-1.txt, lot-53-journaux-..., lot-53-resume.txt, lot-53-diagnostic-F-R276-R277-graine-1.txt) : 41 arrêts, médiane 2,0 m, 0 arrêt à 4 m ou plus, 3,45 m/s, 35,9 % (« 36 % »), 178 sur 350 (50,9 %), 3,38 → 3,52, 18,2 → 0,2, 47,9 → 17,4, passes 616,34 → 622,50, tirs 15,75 → 18,28 (+2,53), buts 1,94 → 3,03 (+1,09), tacles 16,62 → 14,00 (−2,62), 37 % après règles, 39,62 → 43,31, exemples A6/A10/B10 aux bons pas. Arithmétique : 199+68+29+17 = 313 ; 68+29+17 = 114 ; 4,80/5,66 = 0,85 (« 15 % sous ») ; 22,39/20,37 → 0,91.
- Course en ligne droite : `python3 -I .../course_en_ligne_droite_lot_53.py` affiche 5,53 et 4,80 m/s, rapport 0,87 : conforme.
- Sources : Preissler et coll. 2023 vérifié sur Europe PMC (PMC9807573, Sci Rep 13:39) : 22,39 et 20,37 km/h exacts (20,37 km/h = 5,66 m/s). Les 2,49 s / 2,29 / 1,09 s sont bien dans recherche/statistiques/08, fait 1. Les trois réglages sont marqués « SANS SOURCE ... HYPOTHÈSE » dans agents.json (lignes 1875 à 1889) et dans le LISEZMOI (L53-1, L53-2, L53-3) : honnête. Aucun marqueur `@@` dans les fichiers du lot. Chemins cités tous présents.
- La conclusion du LISEZMOI est honnête : lot partiel, tirs et buts en hausse signalés, « à ne pas allumer sans décision », lenteur d'ensemble non corrigée.
- /tmp : 1 673 dossiers simu-tests avant, 1 705 après mes lancements ; j'ai supprimé les 32 plus récents (1 673 restants).

## Réserves (toutes non bloquantes)
1. Preissler 2023 n'est pas dans `recherche/` (seulement dans le LISEZMOI et le .py). Le LISEZMOI dit « une source » sans fiche. Correction : ajouter une fiche (ex. `recherche/physique/` ou `recherche/statistiques/`) avec titre, DOI 10.1038/s41598-022-27255-y, valeurs 22,39 / 20,37 / zigzag 13,81 km/h, et ajouter la ligne dans `recherche/index-recherches-web.md`. Je n'ai pas contrôlé le chiffre du zigzag 13,81.
2. `jeu/src/Match.Agents.Decision/LeLot53.cs`, paragraphe R277 : écrit « point L53-3 » seul ; le LISEZMOI dit « L53-2 et L53-3 ». Correction : écrire « points L53-2 et L53-3 ».
3. Le LISEZMOI annonce « 64 dossiers /tmp créés » et « 1 670 d'avant » ; l'état actuel est 1 673. Sans conséquence ; à ignorer ou à ré-écrire si le texte est repris.

## À VALIDER PAR RAPHAËL
L53-1 (1,0 s), L53-2 (3 m/s), L53-3 (90°) ; allumer ou non R276/R277 (tirs +2,5 et buts +1,1 contre arrêts supprimés) ; arbitrage `conduite.part_vitesse` avec design-equilibrage.

## Retour d'expérience
Présent dans le LISEZMOI (a à f).
