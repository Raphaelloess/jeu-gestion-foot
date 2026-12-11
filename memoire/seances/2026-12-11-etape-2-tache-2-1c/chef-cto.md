# chef-cto : relecture de 2.1b et 2.1c (recopiée mot pour mot par le CEO)

RELECTURE CTO : tâches 2.1b et 2.1c

**1. 2.1b : acceptée.** La part de course du gardien dans R51 est voulue : R68 dit « tous ses déplacements », et la laisser sur les attributs violerait R73. `design-technique` la nomme sous R51.

**2. 2.1c : acceptée en attendant la variante.** Le code suit la règle écrite, au millimètre. C'est la règle qui est fausse : son coût annoncé (« un peu plus tard ») était sous-estimé. La variante passe avant 2.2a, sinon la défense se règle sur des ballons longs manqués.

**3. Variante : je la recommande**, décidée une seule fois, quand le joueur prend son point d'accès, pour ne pas basculer d'un pas à l'autre.
Question à Raphaël : « Sur un ballon long, le joueur doit-il toujours freiner pour l'attendre au point de chute (A), ou l'attaquer en courant quand il arrive juste à temps (B, recommandé) ? »
`design-technique` l'écrit sous R57 et étend `chute_lobee.py`, `design-tactique` relit. `tech-moteur-physique` la code en tâche 2.1d.

**4. `R53_Centre` : acceptable provisoirement.** Le changement est commenté et l'ancienne mise en place est gardée dans `R57_CeQueCouteLeFreinage`. 2.1d remet A9 à 6 m et inverse le test du coût.

**5. Rangement.**
- 11,5 s contre 11,0 s : à `design-technique`, écart calcul contre moteur à expliquer avec `defense.py`, aucun code.
- `anticipation` du gardien : valeur fixe à écrire, puis tâche séparée avant 2.4.

**6. Avant 2.2a, dans l'ordre.**
1. Raphaël répond à la question.
2. `design-technique` : variante, retrait d'« écart connu » (lignes 277 et 1543), trois choix de 2.1, R51, S39 annoncée mais absente du dépôt.
3. `tech-architecte` : désignation au plan.
4. `tech-moteur-physique` : 2.1d, plus les deux commentaires périmés.
5. Qualité : contrôle de 2.1d, et comparaison des deux rouges du lot de 100 (`SOU-C4b`, `SOU-C5b`).
6. `design-technique` : relecture des constats.

Non vérifié : rien lancé ; je n'ai lu que les rapports, R57 et les deux tests. La baisse du score du match 42 n'est pas attribuée par mesure. Rien ne vient de la mémoire utilisateur.

Fichiers :
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (l. 563-572)
- `/home/user/jeu-gestion-foot/jeu/tests/Match.Agents/TestsDuBallonJoue.cs` (l. 198 et 602)
