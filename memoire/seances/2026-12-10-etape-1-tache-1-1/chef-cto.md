# chef-cto : relecture de la tâche 1.1 (2026-12-10)

Mission : `memoire/missions/2026-12-10-etape-1-tache-1-1.md`. Rendu au CEO, recopié mot pour mot.

RELECTURE 1.1, chef-cto

1. AVIS : oui sous réserve. La boucle respecte la règle « le moteur produit le résultat » : la situation remplace une intention (ce que le joueur veut faire), jamais un effet. Seule la Physique décide de ce qui arrive vraiment ; elle refuse et compte une action impossible, sans la corriger. Les trois flux de hasard sont séparés et créés avant l'en-tête. La Décision tire A puis B, numéros croissants, tous sur la même photo. La boucle passe ensuite les flux `physique` puis `arbitre`. Rien n'y tire encore : l'ordre réel des tirages ne sera vérifié qu'en 1.2a.

2. DÉCISIONS
- a : accepté. `tech-architecte` corrige la ligne 1.1 et la section « Modules » du plan, avant 1.2a.
- b : accepté (fonction R88 passée par la commande) ; même correction du plan.
- c : accepté. Le champ `situation` était déjà prévu par 1.0a.
- d : accepté. 1.2a demande ses valeurs dans le constructeur de `PhysiqueDuPas` et donne le nouveau compte.
- e : accepté. `design-technique` l'écrit dans la spécification avant que 1.2a recopie les valeurs attendues.
- f : accepté tel quel. `tech-architecte` fige ces trois formes dans la section « Le journal de match » du plan.
- g : refusé en l'état. `tech-moteur-physique` écrit ces tests au début de 1.2a, avant tout code de physique.
- h : 1.2b, la page titre « Situation <nom> ».
- i : les quatre réponses sont acceptées. Pour les cinq curseurs « équipe en possession », `design-technique` tranche dans la spécification avant 1.3. Pour le demi-centimètre, `qualite-automatisation` vérifie sur `immobile` que les positions des deux équipes sont symétriques au centimètre près.

3. REPRISES AVANT 1.2
- (1) Les tests de `ImpositionsDeLaSituation` (forcé, forcé puis figé, cible imposée), avec une Décision factice passée au constructeur de `MoteurAgents`.
- (2) Le plan corrigé pour a, b et f.
- (3) La spécification : le premier pas joué est le pas 1, il décide sur l'état du pas 0.

4. CONSIGNES

1.2a (`tech-moteur-physique`) :
« Fais la tâche 1.2a selon sa ligne dans `technique/plan-technique.md` ; elle fait foi. D'abord, seuls : les tests de `ImpositionsDeLaSituation` (forcé, forcé puis figé, cible imposée) avec une Décision factice passée à `MoteurAgents`. Chaque réglage lu se demande dans le constructeur de `PhysiqueDuPas`, avant l'en-tête ; donne le nouveau compte de `reglages_moteur_non_lus`. Tire dans `physique` puis `arbitre`, jamais dans `decision`. Garde le refus « pas encore construit » pour les gestes et le ballon mort. Premier pas joué : le pas 1 ; recopie les valeurs attendues de S01 à S03 avec cette convention. Si l'empreinte d'`immobile` change, dis quelle ligne de l'en-tête la change : ses trames ne bougent pas. Tu es seul à écrire `jeu/LISEZMOI.md`. Vide `sorties/`. »

1.2b (`tech-affichage-match`) :
« Fais la tâche 1.2b selon sa ligne dans `technique/plan-technique.md` ; elle fait foi. Tu n'écris que dans `src/Visionneuse/` et ses tests. `jeu/LISEZMOI.md` appartient à 1.2a : mets ton paragraphe dans ton rapport. Ajoute ceci : quand l'en-tête porte `situation`, la page est titrée « Situation <nom> » et montre son affichage, au lieu de « Match rejoué ». Un joueur figé a `motif` à null : affiche « aucun ». Une `anomalie_technique` (issue `refusee`, champs `action` et `raison`) se lit en clair dans les événements. Commence par le journal écrit à la main et par `./simu situation immobile --graine 1` ; l'essai sur S01 attend la fin de 1.2a. La graine 42 redonne la page du socle. »

EN MÊME TEMPS : oui. 1.2a touche `Match.Agents.Physique/`, `donnees/situations/S01-S03`, les tests de `Match.Agents` et `LISEZMOI.md`. 1.2b touche `Visionneuse/` et ses tests. Aucun des deux ne touche `Tests.csproj` ni `Simu.slnx` sans le dire. Seule la vérification de 1.2b sur S01 attend 1.2a.

Fichiers relus :
- /home/user/jeu-gestion-foot/jeu/src/Match.Agents/MoteurAgents.cs
- /home/user/jeu-gestion-foot/jeu/src/Match.Agents/ImpositionsDeLaSituation.cs
- /home/user/jeu-gestion-foot/jeu/src/Match.Agents.Physique/PhysiqueDuPas.cs
- /home/user/jeu-gestion-foot/jeu/src/Match.Agents.Etat/ControleDesActions.cs
- /home/user/jeu-gestion-foot/jeu/src/Match.Agents.Etat/LecteurDeReglages.cs
- /home/user/jeu-gestion-foot/jeu/src/Commande/Commandes/CommandeSituation.cs
- /home/user/jeu-gestion-foot/jeu/src/Noyau/Geometrie.cs
