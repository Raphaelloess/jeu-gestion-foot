# tech-moteur-ia : tâche 1.4c2, le premier match complet (2026-12-11)

FAIT (six points, dans l'ordre) : le moteur agents joue un match complet. R66 rendue appelable (`PhysiqueDuPas.CibleDeRemise`, `CibleDeCoupDEnvoi`, `TireurDuCoupDEnvoi`) ; `MiseEnPlace.PourUnMatch` ; boucle `JouerLeMatch` (pas d'ouverture sans décision ni physique ; plafond 216 000 pas par période) ; `DecisionDesJoueurs.OuvrirLaPeriode` ; `donnees/scenarios/base.json` ; défaut agents/base. Reprise CTO : descriptions de 14 situations (dont s16, s42) et de `PorteurQuiDecide` (plus aucun appelant) : aucune empreinte ne bouge.

TESTS : 805 sur 805 (788 + 17 ; deux remplacés : refus du match complet, « aucun scénario agents »). Mi-temps : Décision usée = Décision neuve ; sens lu dans la photo. Preuve gardée : `specs/moteur-de-match/calculs/match_complet.py`, aucun écart sur les quatre graines.

EMPREINTES (deux fois, identiques) : 1 `a5f6.65e2.3a67` ; 42 `2aa2.640e.cc02` ; 43 `ba3d.95b0.56fc` ; 2026 `49a2.628d.905d`. Factice 42 nommé : `2bc9.97be.63b1`. Situations et tableau du lot factice inchangés.

DURÉE : 3,1 s par match ; journal 76 Mo ; page 9,6 Mo. PAS (graine 42) : ouverture 0, puis 21 540 joués ; ouverture 21 541, puis 22 289 joués ; fin 43 830 ; 16 800 en jeu par période.

BOUGÉ : `./simu match` sans option joue agents. `./simu lot` sans option échoue : seuils absents (1.5b).

HORS MODULE : Commande (`PreparationDuMatch` : l'exemple garde `--moteur` ; `CommandeAide`), tests, `jeu/LISEZMOI.md`, neuf fiches de `qualite/fiches-de-test/`.

VISIONNEUSE : lire chaque `debut_de_periode` (champ `sens`, pas 0 et 21 541) ; champ `vise` des passes.

À VALIDER PAR RAPHAËL : au coup d'envoi, `phase_arretee` au pas d'ouverture, `attaque_placee` au pas suivant.

SIGNALÉ (Équilibrage, Réalisme) : 30 à 40 buts par équipe, 153 à 171 tirs par match ; rien retouché.

PAS ESSAYÉ : Mac ; page ouverte ; autres graines ; lot agents ; autre terrain que 105 × 68.

COMMENT VÉRIFIER : `./simu match --graine 42` deux fois : `Empreinte : 2aa2.640e.cc02` ; `./simu verifier` : 805 sur 805.
