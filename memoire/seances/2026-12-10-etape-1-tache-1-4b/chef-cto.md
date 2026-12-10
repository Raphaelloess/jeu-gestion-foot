# chef-cto : relecture de la tâche 1.4b (recopiée mot pour mot par le CEO)

RELECTURE 1.4b (chef-cto). Lecture seule, rien rejoué. Lus : rapport, fiche, `TirEtGardien.cs`, `LeBallonJoue.cs` l. 240-279, `Hasard.cs`, plan l. 793-796. Non vérifié : tests, texte de R54 à R72.

**1. AVIS : oui sous réserve** (reprises 1 et 2). La Physique seule produit les effets. Tirages conformes à l'annonce : z1 puis z2 à la frappe ; égalité tirée seulement si le contre a lieu, puis U du rebond ; arrêt et prise sans tirage. À noter : un gardien qui « décide » reçoit `ARRETER` de la Physique (`AtteindreLeBut`), même famille que R87.

**2. DÉCISIONS**
- Biais : l'écart est réel, son explication non prouvée. 30,7 contre 29,7 sur 25 000 : écart-type 0,29 point, soit 3,5 écarts types. Moyennes à 2,2 et 2,4 ; ensemble, 1 chance sur 190. Mais un décalage de 0,015 déplace au plus 0,6 point. Générateur standard (xoshiro256**, SplitMix64) : ne pas y toucher ; je soupçonne `tir.py` ou l'échantillon. Contrôle avant de figer `empreintes-agents.json` (reprise 3).
- Personne ne court pendant un tir : accepté, provisoire ; Raphaël jugera à l'œil au premier match.
- Gardien et `delai_passeur` : accepté (R60).
- Rebond toujours tiré : accepté, à écrire.
- R42, R68 à la main : normal, 1.4c.
- Arrondis : la spécification se corrige.
- `MoteurAgents.cs` l. 22 : corrigé en 1.4c.
- S28 : accepté. Une frappe s'écrit quand son issue est connue, datée du pas de frappe, avec `pas_fin` ; le journal n'est donc pas trié par pas. À écrire au contrat ; l'affichage trie.

**3. REPRISES AVANT 1.4c**
1. `design-technique` (via CEO) : R57, R87, marge du hors-jeu, liste 1.4a, et les points 1.4b ci-dessus.
2. `tech-architecte` : ligne 1.4c complétée (`CommencerLaPeriode`, `phase_arretee`, sens, frappe et tir en vol visibles de la Décision : absents de la l. 795), « sans freinage » au plan.
3. `qualite-simulation` (via CEO) : S16 sur 25 000 autres graines ; moyenne des deux premiers z sur un million de graines.

**4. CONSIGNE 1.4c (`tech-moteur-ia`)**

« Tâche 1.4c du plan 0.4 (`technique/plan-technique.md`, ligne 1.4c, qui fait foi). Source : `specs/moteur-de-match/01-etapes-1-2.md`. Modules : `Match.Agents.Décision`, `donnees/par-defaut.json`, tests ; tout autre fichier s'annonce avant d'être touché (dont le commentaire périmé de `MoteurAgents.cs`, l. 22). Avant de coder, vérifie que chaque donnée d'entrée existe dans le dépôt ; sinon arrête-toi et dis-le. La Décision ne rend que des intentions et ne tire que dans le flux `decision` ; écris l'ordre de ses tirages. R42 et R68 remplacent les valeurs écrites à la main, sans changer les situations à geste forcé. Ne bougent pas : les 711 tests, les empreintes de `jeu/LISEZMOI.md` ; tout changement se dit et se chiffre. Lance chaque exemple affiché. Rapport : mesuré contre annoncé sur 200 graines, les empreintes des graines 1, 42, 43, 2026, ce qui n'a pas été essayé. »
