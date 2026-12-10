# tech-architecte : reprises du plan avant la tâche 1.4c (2026-12-10)

Seul `technique/plan-technique.md` est modifié (904 → 967 lignes).

**Changé dans le plan**
- l. 147 : option `sans_freinage`.
- l. 180 : phrase fausse corrigée (contacts calculés après l'opération 4).
- l. 182-197 : six faits de la Physique passent dans l'état ; elle écrit, la photo recopie.
- l. 284-291 : contrat du journal. Corrigé : les Mesures ne trient pas, elles comptent ; la Visionneuse trie.
- l. 820-861 : 1.4c coupée en deux, détail ordonné. Renvois l. 681, 799, 806, 914.

**Données manquantes**
- Dans la photo : sens et période, période finie, remise attendue, remise à jouer, frappe ou tir en vol, pas et lieu d'obtention du ballon (R31, R71).
- `donnees/scenarios/base.json` ; mise en place sans `depart` ; cible de coup d'envoi (R66), privée dans la Physique.
- Situations S11 à S15, S18 à S21, S40, S41 ; « sans bruit de décision » absent du format.
- Visionneuse : lit seulement le premier `debut_de_periode` (`tech-affichage-match`).

Réglages, attributs, curseurs, consignes : présents.

**Découpage : oui**
- 1.4c1, décision en situations. Raphaël : `./simu situation s41 --graine 1`, passe du 7 vers le 10 ; `./simu situation s24 --graine 1`, `phase_arretee`, puis passe portant `remise` : `touche`.
- 1.4c2, match complet. Raphaël, sur le Mac : `./simu match --graine 42` deux fois, même empreinte que sous Linux ; les ronds changent de côté.

**À confirmer par la Conception** : pas de la ligne `phase_arretee` ; pas des lignes du coup d'envoi (0 proposé) ; écarts à 100 pour « sans bruit ».

**Attention** : la spécification changeait pendant ce travail (R57, R87) ; relire les l. 182-197 contre son texte final.
