# Consigne du CEO à `design-technique` : tâche 2.2e, temps de réaction (2026-12-13)

Raphaël a choisi (carte du 2026-12-13) : corriger d'abord le temps de réaction des joueurs face à une frappe, seul, puis mesurer ; le passeur viendra ensuite dans une autre tâche.

**Comportement réel reproduit** : un joueur ne peut pas partir vers une passe avant de l'avoir vue partir ; il lui faut environ **0,65 à 0,75 s** (fiche `recherche/tactique/03-passes-coupees-en-route.md`, repère 1, « probable » : test en laboratoire à 0,65 s, modèles publiés réglés à 0,7 s).

**Défaut constaté** (`memoire/seances/2026-12-13-passes-coupees-en-route/diagnostic-ceo.md`) : R57 donne `anticipation.reaction_max` × (1 − anticipation/100), soit 0,3 s pour l'anticipation 50 de tous nos joueurs, et 0 s à 100. Avec 0,7 s, environ la moitié des 321 passes coupées en route du match 42 seraient physiquement impossibles.

Ce que tu écris, dans `specs/moteur-de-match/01-etapes-1-2.md` (sous R57, en indiquant « tâche 2.2e ») et dans `donnees/reglages/agents.json` si un réglage change ou s'ajoute (nom, valeur, unité, mécanisme, source) :
1. La nouvelle formule de la réaction : un joueur d'anticipation 50 réagit en 0,7 s environ (sourcé) ; l'écart entre anticipation 0 et 100 est « sans source » : propose une plage prudente (jamais 0 s), marquée **À VALIDER PAR RAPHAËL**.
2. Tous les endroits qui lisent cette réaction (`CourseAuBallon.cs` ligne 225, `LeDefenseurDesigne.cs` ligne 103, le joueur surpris de R58, `specs/moteur-de-match/calculs/*.py`) : dis pour chacun s'il change, sans en oublier. Le défenseur désigné qui presse le porteur n'est pas une réaction à une frappe : dis si la même valeur doit s'y appliquer, avec ta raison.
3. Les tests à écrire (sens : un joueur qui voit partir la passe ne bouge pas vers elle avant la réaction ; plus d'anticipation, réaction plus courte, jamais nulle), et les empreintes qui vont changer.
Pas de taux visé : aucun test sur le nombre d'interceptions. Le CEO lance tes calculs Python si tu en as besoin (tu ne peux pas lancer de programme). Rapport final : 15 lignes au plus, avec les fichiers touchés et ce qui est « sans source ».
