# Fiche de test : jeu aérien (2.4), tir de loin (R113), mesures (2.5b)

Dans `jeu/` sur ton Mac, après `git pull` de la branche `claude/project-thread-44zroz`.

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| 1 | `./simu verifier` | Dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (1678 sur 1678).` | [x] | [ ] |
| 2 | `./simu match --graine 42` | Empreinte `6adb.4c65.52ef` ; après la défense des tirs, un bloc « Fautes, duels et tacles » avec un repère réel à côté de chaque ligne. | [x] | [ ] |
| 3 | `./simu match --graine 18` | Empreinte `6902.564c.223a`. | [x] | [ ] |
| 4 | `./simu situation s58 --graine 1` | Empreinte `034f.1c48.8d7d`. Au pas 15, A4 fait une tête sans duel et dégage vers l'avant ; avant, un coéquipier couvre le point de tête. | [x] | [ ] |
| 5 | `./simu situation s35 --graine 13` | Empreinte `fa87.2be5.a4d5` ; un duel aérien, le gagnant dégage. | [x] | [ ] |
| 6 | `./simu situation s59 --graine 1` | Empreinte `e81f.5e3f.0e7e`. Au pas 2, le rond 8, à 20 m du but, tire (ligne `tir`, `repli` : `oui`). | [x] | [ ] |
| 7 | `./simu situation s59-sans-regle --graine 1` | Aucun tir au pas 2 : c'est l'ancien comportement. | [x] | [ ] |
| 8 | **Ton regard** : `./simu rejouer --graine 42` | Un ballon en l'air : le joueur envoyé est-il celui qui y arrive le premier ? Un défenseur couvre-t-il derrière celui qui saute ? Un joueur tire-t-il parfois sous pression ? Dis ce que tu vois. | [x] | [ ] |
| 9 | `./simu nettoyer` | Une ligne qui commence par `sorties/ vidé`. | [x] | [ ] |

Points sans source à valider par toi : distance de dégagement de 15 m ; « tir de repli » compté même quand le tir serait de toute façon le meilleur choix ; tirs de repli depuis l'intérieur de la surface. Voir `memoire/seances/2026-12-15-jeu-aerien/`, `2026-12-15-tir-de-loin/`, `2026-12-15-etape-2-5b/`.

## Résultat

Validée 9 sur 9 par Raphaël le 2026-12-16 (les lignes 1 et 2 avaient marché : oubli de case). Son regard (ligne 8) : les joueurs qui font une tête ne visent rien, et une tête mène souvent à une perte de balle. À traiter au cycle de correction (2.6), voir `memoire/priorites.md`.
