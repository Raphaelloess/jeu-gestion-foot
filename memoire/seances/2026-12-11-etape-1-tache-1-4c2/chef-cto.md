# chef-cto : relecture de la tâche 1.4c2 (recopiée mot pour mot par le CEO)

RELECTURE CTO, 1.4c2. Lu : fiche, deux rapports, `MoteurAgents.cs` entier, `OuvrirLaPeriode` et `Preparer`, `MiseEnPlace.PourUnMatch`, `LotDeMatchs.cs` (l. 35 à 80), plan (l. 791 à 823). Rien lancé par moi : les chiffres sont ceux du CEO.

1. AVIS : oui sous réserve. La boucle est conforme : pas d'ouverture sans décision ni physique, `OuvrirLaPeriode` remet à zéro possession, phase et phase arrêtée, sens lu dans la photo, plafond avec erreur claire. Réserve : même empreinte `2aa2.640e.cc02` sur le Mac, et contrôle Qualité. 1.5a ne modifie aucun code : elle peut partir en parallèle.

2. DÉCISIONS
- `./simu lot` sans option : accepté jusqu'à 1.5b (`tech-outils`), une fois les seuils écrits.
- Journal de 76 Mo : non bloquant. Le lot n'écrit aucun journal (`LotDeMatchs.cs`, l. 41 et 60). 1.5a mesure ; la décision sur le format vient après.
- Lot de 1 000 matchs : tenable en principe. Le lot est déjà parallèle : 3 s × 1 000 / 8 cœurs, soit 6 à 7 minutes (estimation, non mesurée).
- `phase_arretee` au pas d'ouverture : cohérent avec R18 (ballon mort). Je recommande oui.
- `visionneuse.js` sans test : non bloquant, à confier à `qualite-automatisation`.
- `carte_de_valeur` absente : le calque n'est prouvé que sur une copie jetable. L'ajouter change l'en-tête : `design-technique` tranche. Je n'ai pas vérifié si l'empreinte couvre l'en-tête.
- 30 à 40 buts : attendu sans défense. Aucun réglage retouché, aucun seuil de score à l'étape 1.

3. REPRISES
- `tech-moteur-ia` : aucune.
- `tech-affichage-match` : garder l'essai Playwright (match 42, S41) dans le dépôt, pour la Qualité.
- `design-technique` : `carte_de_valeur` dans l'en-tête d'un match, oui ou non.

4. CONSIGNE 1.5a

« `tech-performance` : fais la tâche 1.5a de `technique/plan-technique.md` (ligne 1.5a, qui fait foi). Mesure seulement, aucun code du jeu modifié. Mesure, moteur agents, scénario base : la durée d'un match (graines 1, 42, 43, 2026) ; la part de la décision, de la physique, de l'écriture du journal et du texte de l'empreinte ; la mémoire ; un lot de 100 matchs à 1, 4 et 8 fils, extrapolé à 1 000. Dis la machine. Vérifie que le lot rend le même résultat à 1 et à 8 fils. Écris `technique/performance.md` : chiffres, lecture pour Raphaël, trois pistes classées, sans les appliquer. Lance chaque exemple affiché ; écris ce que tu n'as pas essayé. »

Pour `design-equilibrage`, avant 1.5b : écrire `specs/equilibrage/seuils.md` depuis la liste des tests validée, grandeurs de l'étape 1 seulement, avec colonnes `etape` et scénario « premier puis second ». Aucun seuil de buts ni de score ; intervalles calibrés sur 1 000 matchs, par Wilson.

Fichiers : /home/user/jeu-gestion-foot/jeu/src/Match.Agents/MoteurAgents.cs ; /home/user/jeu-gestion-foot/jeu/src/Match.Agents.Decision/DecisionDesJoueurs.cs (l. 234) ; /home/user/jeu-gestion-foot/jeu/src/Match.Agents.Etat/MiseEnPlace.cs (l. 129) ; /home/user/jeu-gestion-foot/jeu/src/Lot/LotDeMatchs.cs ; /home/user/jeu-gestion-foot/technique/plan-technique.md (l. 822, 823).
