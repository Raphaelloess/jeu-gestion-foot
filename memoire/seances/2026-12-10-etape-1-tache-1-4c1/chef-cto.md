# chef-cto : relecture de la tâche 1.4c1 (recopiée mot pour mot par le CEO)

RELECTURE CTO, 1.4c1 (d2880d7). Lu : rapport, `LePorteurDecide.cs` entier, `DecisionDesJoueurs.Decider`, `MoteurAgents.cs` et `PhotoDeLInstant.cs` dans leur état actuel, test S14. Pas lu : le diff (pas d'outil git dans cette session) ; les 26 empreintes ne sont donc pas recontrôlées par moi.

1. AVIS : oui sous réserve.
- Intentions seules : oui. `Decider` rend `Intention(déplacement, geste)` ; aucun état du match écrit ; erreur, vitesse et issue restent à la Physique.
- Hasard : oui. Un seul tirage dans le module (`LePorteurDecide.cs`, l. 241), dans le flux `decision` passé par la boucle, porteur seul.
- Découpage : confirmé. 1.4c1 se vérifie règle par règle ; rien de 1.4c2 n'y a fui (refus du match complet toujours là).

2. DÉCISIONS
- s14-longue : le moteur suit les règles, c'est l'exemple de la spécification qui est faux (milieu axial compté ligne fermée). Test assoupli accepté (il prouve le sens : jamais un central, plus de 20 m). Conception : recalculer S14, ou dire que R27 ne joue pas pendant `phase_arretee`. Raphaël : « consigne relance longue : le gardien joue une fois sur deux vers le latéral, une fois sur deux vers le milieu axial démarqué, jamais vers un central. Ça te va ? »
- « Libre » à cible imposée qui choisit son geste : accepté, ne concerne que les situations ; Conception l'écrit dans le format des situations.
- S41 sans destinataire : à corriger, le plan promet « du 7 vers le 10 » ; `tech-affichage-match`, dans 1.4c2.
- Descriptions périmées : reprise.
- 26 empreintes : raisons cohérentes avec le code lu ; la Qualité recontrôle avant que 1.4c2 crée `empreintes-agents.json`.

3. REPRISES
- `tech-moteur-ia` : descriptions de s16, s42 et `PorteurQuiDecide` mises à jour ; dire si une empreinte bouge.
- `design-technique` : S14 corrigée ; règle du « libre » à cible imposée écrite.
- Qualité : contrôle de 1.4c1 (empreintes, 16 pages non ouvertes).

Risque pour 1.4c2 : la Décision garde `_phase` et `_equipeEnPossession` d'un pas à l'autre ; à l'ouverture de la seconde période ils doivent repartir. Le point 3 du détail 1.4c2 (« pas d'ouverture ») reste « à confirmer par la Conception » : à trancher par le CEO avant le lancement.

4. CONSIGNE 1.4c2

« `tech-moteur-ia` : fais la tâche 1.4c2 de `technique/plan-technique.md` (ligne 1.4c2 et détail « 1.4c2, dans cet ordre », qui font foi), dans l'ordre des six points. Ne recopie pas R66 : rends-le appelable. Prouve qu'à l'ouverture de la seconde période la Décision ne garde ni phase ni possession de la première, et lit le sens dans la photo. Ne doivent pas bouger : graine 42 du moteur factice, les 788 tests, les empreintes de situations de `jeu/LISEZMOI.md`. Donne les empreintes du match, graines 1, 42, 43, 2026, lancées deux fois. Erreurs en français ; lance chaque exemple affiché ; écris ce que tu n'as pas essayé.
`tech-affichage-match`, ensuite, sur `visionneuse.js` seulement : les calques suivent le sens de la période en cours ; la liste dit le destinataire d'une passe (« du 7 vers le 10 », champ `vise`). Ouvre la page d'un match entier et de S41. »

Fichiers : /home/user/jeu-gestion-foot/jeu/src/Match.Agents.Decision/LePorteurDecide.cs ; /home/user/jeu-gestion-foot/jeu/src/Match.Agents.Decision/DecisionDesJoueurs.cs ; /home/user/jeu-gestion-foot/jeu/tests/Match.Agents.Decision/TestsDuPorteur.cs (l. 480) ; /home/user/jeu-gestion-foot/technique/plan-technique.md (l. 821, 846 à 860).
