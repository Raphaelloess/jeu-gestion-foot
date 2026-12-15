# Qualité : vérification finale R115 (PR 33, retouche du va-et-vient éteinte par défaut)

## Tour final

VERDICT : ACCEPTÉ (deux réserves non bloquantes, textes)

Refait moi-même dans jeu/ :
- `./simu verifier` : 1603 sur 1603, 0 échec.
- `./simu match --graine 42` : b318.a678.e3f9 ; graine 18 : 8708.c627.e00f. Avec `--avec-retouche-du-va-et-vient` : 9630.0fb4.e57f / 348f.8056.472f. La ligne « éteinte par défaut » / « allumée » s'affiche bien.
- `./simu situation s64 --graine 1` : 2744.ec03.b153 ; `s64-regle-du-15` : a288.1143.fe76 ; `s63 --graine 1` : 51ab.75ff.3d12.
- Interrupteur SansAccesAuPointDeCadrage : pas d'option en CLI (l'aide ne la promet pas) ; les empreintes d'avant R115 (5f64.729b.7f25 / f75c.e36f.bc40) sont dans tests/references/empreintes-avant-cadrage.json, relues par un test qui passe.
- Textes : chiffres du LISEZMOI (42829 pas, 5347 événements, 25,9 %, 136 allers-retours, 1419 rang 2, 667 relais ; graine 18 : 26,5 %, 136) retrouvés. Les 8 situations annoncées changent bien, s55-fort retrouve l'empreinte d'avant, s57/s62/s63 gardent la leur. `rejouer` : NON après match avec option, OUI après relance sans option, comme écrit. Les deux messages d'erreur de `regles_allumees` / `regles_eteintes` (valeur inconnue, retouche refusée dans `regles_eteintes`) et leurs « Exemple » sont français et justes ; l'exemple de graine manquante (`s64 --graine 1`) marche. `--avec-retouche…` refusée proprement avec le moteur factice (exemple valide) et sur `lot`. `--notes-du-porteur` : empreinte inchangée (b318 / 9630 avec option).

Réserves NON bloquantes (textes périmés) :
1. jeu/LISEZMOI.md ligne 96 : « Cent vingt et une sont écrites … (121 fichiers en tout le 2026-12-15) ». Il y en a 128 (test de fermeture : 126 + S64 et S64-regle-du-15). À corriger en 128, avec s64 dans l'énumération.
2. jeu/LISEZMOI.md ligne 23 (tableau, `./simu match --graine 42`) : décrit « six lignes R115 + la ligne des retours de ligne » ; l'affichage réel compte en plus 4 lignes de compteurs, la ligne « Retouche du va-et-vient » et la ligne « Détail … allers-retours.txt » (voir la section « Le va-et-vient », qui les décrit bien). Raphaël qui compte les lignes verra un écart.

À VALIDER PAR RAPHAËL : rien de nouveau.
Note : j'ai créé puis supprimé un fichier temporaire donnees/situations/zz-test.json et ses sorties (dépôt revenu à 128 situations).
