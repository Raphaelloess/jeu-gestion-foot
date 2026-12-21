# Vérification : progression des joueurs (P1 à P45)

VERDICT : ACCEPTÉ (réserves non bloquantes ci-dessous)

Refait par moi, depuis jeu/ :
- `./simu verifier` : « TOUS LES TESTS PASSENT (2279 sur 2279) », 0 échec.
- `./simu progression` deux fois : `a785.db58.90b7` les deux fois. `--graine 43` : `1282.4f36.c6f6`. Les trois valeurs annoncées sont exactes.
- Tout éteint, 10 saisons : constat 8 de la commande « joueurs identiques : oui ».
- `git diff --stat` : 8 fichiers modifiés, aucun Match.*, Lot ni Mesures. Les 3 fichiers de tests tolérés (Architecture x2, Commande) sont là, plus LISEZMOI, Simu.slnx, Application.cs, Commande.csproj, Tests.csproj : ce sont l'enregistrement du projet et de la commande. Les tests d'empreintes du moteur de match font partie des 2279 et passent.
- Interrupteurs : les 11 de `progression.json` valent `false`.
- Tirages : aucun `new Random`, DateTime, Guid ni TickCount dans src/Progression ; les flux sont nommés et viennent de la graine (SimulationDEssai.cs).
- Valeurs en dur : relecture de Variation, Entrainement, FatigueEtForme, Blessures, Cycle, Attributs. Seuls 0, 1 et 100 apparaissent en littéral ; le reste passe par `r.…` (réglages).
- Note globale : aucune dans src/Progression. Les « moyennes » sont des constats par famille ou par âge, pas une note affichée.
- Règles P1 à P45 : chacune a au moins un test nommé « Pn : … » dans tests/Progression (45 sur 45 présents).
- LISEZMOI : 2279 tests, a785.db58.90b7, `./simu progression` et `--graine 43` à jour. Exemple d'erreur testé (`--saisons zero`) : le message et l'exemple du LISEZMOI sortent mot pour mot.

NON VÉRIFIÉ :
- Que chaque test Pn contrôle bien la règle en entier : j'ai vérifié leur existence et un échantillon de nom, pas le contenu de chacun.
- Le calcul à la main des exemples chiffrés de la spec.
- Les constats écrits (pic VIT/TECH, courbes) contre les critères de la spec : lus dans la sortie, pas recoupés ligne à ligne.
- Le Mac de Raphaël : l'empreinte n'est relevée que sous Linux (le LISEZMOI le dit).

Réserves non bloquantes :
- Les « empreintes du moteur de match » ne sont prouvées que par les tests et l'absence de diff ; je n'ai pas relancé séparément les commandes de match.

À reprendre : rien de bloquant.
