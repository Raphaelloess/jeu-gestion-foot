# Consigne du CEO à `tech-performance` : ramener la vitesse du lot (P14, 2026-12-13)

Décision du board du 13, validée par Raphaël : la lenteur du lot est une régression à traiter avant 2.3 (`memoire/decisions/2026-12-13-methode-etape-2.md`, P14). **Aucun changement de comportement** : c'est la condition absolue.

## Faits
- Fiche 1.5b (commit d7c1020) : lot de 100 en 7 min 37 sur le Mac de Raphaël. Aujourd'hui, environ 1 h 45 (suivi des étapes, ligne « Vitesse du lot »).
- Mesuré par le CEO dans le cloud sur main (`fd826d4`) : `./simu match --graine 42` = 4,4 s (46 008 pas, empreinte `5bb6.6063.391a`) ; `./simu lot --matchs 4` = 1 min 51 s sur 4 cœurs (7 min 11 s de temps processeur).
- Le CTO soupçonne, sans l'avoir vérifié, la lecture de la ligne de passe de 2.2f (`LaLigneDePasse`, `RoulementDuBallon`). D'autres pistes possibles : 2.2e (`TempsDeReaction`), 2.2g (`LeControle`), compteurs du lot (`compteurs-course-au-ballon`).

## Ce qu'il faut faire
1. **Mesurer avant d'optimiser** (skill `mesure-de-performance`) : où part le temps d'un match (par règle ou par fonction), et ce que coûtait un match avant l'étape 2 si tu peux le retrouver (`git worktree` sur un commit ancien, par exemple d7c1020). Dis ce qui a ralenti, et de combien.
2. Accélérer les points chauds sans rien changer au résultat : mêmes calculs, même ordre des tirages au hasard, mêmes nombres en virgule flottante.
3. **Critère** : `./simu verifier` entièrement vert, et **toutes les empreintes identiques** avant et après (graines 42 `5bb6.6063.391a` et 18 `a665.fcd6.6545`, les situations et leurs références). Si un gain demande de changer une empreinte, ne le fais pas : décris-le seulement.
4. Donne le temps d'un match et d'un lot de 4 graines avant et après, sur la même machine.

## Cadre
Travaille sur la branche `claude/project-thread-fb1d4u` (déjà prise ; ne pousse pas, le CEO s'en charge). Lis `CLAUDE.md` de `jeu/` s'il existe et le skill `code-verifiable`. Raphaël ne code pas : le résumé doit se lire sans le code.

## Rendu
Écris ton rapport final mot pour mot dans `memoire/seances/2026-12-13-vitesse-du-lot/tech-performance.md`, puis rends-le au CEO (20 lignes au plus) : ce qui ralentissait (mesuré), ce que tu as changé, temps avant et après, empreintes, nombre de tests.
