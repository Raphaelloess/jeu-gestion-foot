# Fiche de test : 2.3c, le défenseur tacle, le porteur dribble, le battu revient côté but

Depuis `jeu/`, après avoir récupéré main dans GitHub Desktop. Coche Oui ou Non ; si Non, copie ce que tu vois. **Nouveau** : pour la première fois le défenseur tacle seul en match, donc le match 42 change. 2.3a (duel et faute, sur gestes forcés) est jointe à cette fiche. Les issues (`ballon_gagne`, `faute`…) ne sont pas affichées dans le terminal : ouvre la page `.html` de la situation (le terminal donne son chemin) et clique sur un joueur pour voir son motif ; le journal `.jsonl` à côté les contient aussi.

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| 1 | `./simu verifier` | Dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (1429 sur 1429)`. | [x] | [ ] |
| 2 | `./simu match --graine 42` | Empreinte : `024b.b2d3.1bc1`, bloc « Défense des tirs sur 1 match (153 tirs) ». | [x] | [ ] |
| 3 | `./simu match --graine 18` | Empreinte : `9c7b.fe0a.be79`. | [x] | [ ] |
| 4 | `./simu situation s31 --graine 1`, puis `--graine 3`, puis `--graine 4` | Le rond bleu 4 tacle le 7 au pas 14. Graine 1 : il le manque, puis il est immobile (« Motif : elimine ») avant de se replacer. Graine 3 : il gagne le ballon. Graine 4 : faute (lignes `faute` et `ballon_mort`). | [x] | [ ] |
| 5 | `./simu situation s53 --graine 1`, puis `./simu situation s53-couvert --graine 1` | Seul et non couvert, le rond 4 reste à 2 m du porteur (« Motif : cadrage ») et ne se jette pas ; avec un partenaire qui le couvre, il tacle au pas 6. | [x] | [ ] |
| 6 | `./simu situation s54 --graine 1` | Le défenseur battu court se replacer derrière le ballon (« Motif : retour »). | [x] | [ ] |
| 7 | `./simu situation s33 --graine 1` | Le porteur tente un dribble au pas 2 (ligne `duel`, déclencheur `dribble`). | [x] | [ ] |
| 8 | `./simu situation s32-agressivite-1 --graine 1`, puis `s32-agressivite-5` | Au cran 1 de l'agressivité, aucun tacle ; au cran 5, un tacle de dos au pas 30. | [ ] | [x] |
| 9 | **Ton regard** : `./simu rejouer --graine 42`, regarde les tacles et les dribbles | Les tacles sont-ils crédibles (un défenseur seul qui se jette ? des fautes sur des tacles de dos ?) ; un défenseur reste-t-il collé au porteur sans tacler ; les dribbles ont-ils du sens ? (Match 42 : 37 tacles dont 15 gagnés, 16 manqués, 6 fautes ; 13 dribbles dont 5 réussis ; tirs 153, buts 52.) Dis ce que tu vois. | [ ] | [x] |
| 10 | `./simu nettoyer` | Une ligne qui commence par `sorties/ vidé`. | [x] | [ ] |

**À savoir** : le retour du défenseur battu (« Motif : retour ») est presque invisible en match (un pas) : c'est noté pour 2.6, ce n'est pas un bug. Ton bilan « trop de tirs » reste vrai (153 tirs, 52 buts) : à recalibrer en fin d'étape.

## Résultat (Raphaël, 2026-12-15, 12 h 28, depuis le tableau de bord)

8 ligne(s) sur 10 cochée(s) Oui, 2 Non.

Remarque : « les dribbles et les tacles ne m'ont pas convaincus, j'ai l'impression que les joueurs ne vont pas assez au duel, et ce n'est pas seulement a cause de la defense, les joueurs qui attaquent se trouvent trop facilement par la passe et lache souvent la balle avant d'avoir une situation de duel, a voirsi c'est parce que leur capacité a trouver un coequipier libre est trop eleve, si c'est parce que la defense ne coupe pas assez les lignes de passes, ou un melage des deux. Aussi, j'ai l'impression qu'un joueur prefere constamment la passe au duel un contre un,pour les defenseurs, c'est logique, mais dans certaines positions, un attaquant va preferer joueur son un contre un plutot que faire la passe, soit en jugeant que c'est une meilleure solution, soit par "egoisme". En ce qui concerne ./simu situation s32-agressivite-1 --graine 1, puis s32-agressivite-5, je ne vois pas de tacles au cran 5 »
