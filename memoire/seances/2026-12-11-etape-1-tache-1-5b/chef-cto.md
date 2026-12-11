# chef-cto : relecture de la tâche 1.5b (recopiée mot pour mot par le CEO)

RELECTURE CTO, tâche 1.5b (lecture seule, rien lancé ; lu : les deux rapports, `Verdicts.cs`, `Catalogue.cs`, `CommandeLot.cs` par recherche, `seuils.md`, plan l. 823-824).

**1. AVIS : oui sous réserve.** Règle des trois cycles bien appliquée : `Verdicts.Juger` (l. 90) sort du compte tout test dont l'étape dépasse celle du moteur ; `MoteurAgents.EtapeDuMoteur` vaut 1 ; les six lignes chiffrées sont à l'étape 2 dans `seuils.md`. `EtapeDuMoteur` dans `Match.Contrat` : conforme à ma réponse (hors journal), accepté. Factice à huit colonnes : accepté. Réserve : le critère du plan (`--matchs 1000`) n'a jamais été joué.

**2. Décisions.**
- SOU-C5b : test trop fin à 100, pas un vrai rouge établi. Dix matchs par paquet, soit six à dix centres : les égalités sont inévitables. À 1 000, environ 57 contre 99 centres par paquet : mon calcul (non vérifié par programme) donne dix sur dix presque sûr si l'écart tient.
- Règle « 10 sur 10 » et paquets : inchangés. On ne retouche pas un seuil pour verdir un test.
- Taille : 100 pour le constat courant de chaque cycle ; un test de sens ne se déclare rouge qu'à 1 000. Lot complet de 1 000 au cycle 1 et à la clôture de l'étape. `--seulement` : oui.
- Hors étape 1, à noter : 0,6 à 1 centre par match est très loin du football ; sujet d'étape 2.

**3. Reprises (`tech-outils`).**
1. Option `--seulement <test>` : ne joue que les scénarios du test nommé.
2. Estimation de départ : ne plus la tirer de la première vague (démarrage à froid).
3. À 100, un test de sens rouge affiche « à confirmer à 1 000 ».

**4. Consigne du cycle 1, mot pour mot.**

« Cycle 1 de la tâche 1.6. `qualite-simulation` : lance `cd jeu && ./simu lot --matchs 1000` (environ 87 min), sans rien modifier. Écris la ligne 1 de `qualite/cycles-de-correction.md` : verts sur 14, tests rouges, anomalies, durée ; les lignes d'étape 2 restent hors compte. Pour SOU-C5b, recopie de `paquets.csv` les dix écarts et le nombre de centres par paquet. Si 14 verts sur 14 : écris-le, aucun développeur à lancer. Si SOU-C5b reste rouge : ne corrige rien ; donne les paquets fautifs et trois graines où bloc-large centre moins que bloc-etroit, pour `tech-moteur-ia` (choix du centre par le porteur). Rapport : ce que tu n'as pas essayé. »

**À VALIDER PAR RAPHAËL** : le plan (l. 824) dit 1 000 à chaque cycle ; je propose 100 plus confirmation à 1 000.

Fichiers : `/home/user/jeu-gestion-foot/jeu/src/Lot/Verdicts.cs`, `/home/user/jeu-gestion-foot/jeu/src/Match.Agents/MoteurAgents.cs` (l. 73), `/home/user/jeu-gestion-foot/specs/equilibrage/seuils.md` (l. 39, 121), `/home/user/jeu-gestion-foot/technique/plan-technique.md` (l. 824).
