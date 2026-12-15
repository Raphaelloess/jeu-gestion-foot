# Fiche de test : 2.2i, anticiper une passe (ton principe 8), version corrigée

Depuis `jeu/`, après avoir récupéré main dans GitHub Desktop. Coche Oui ou Non ; si Non, copie ce que tu vois. Dans les situations, A = ronds, B = carrés ; clique sur un joueur pour voir son motif.

**Ce qui a changé depuis la première version de cette fiche** : le défenseur qui anticipe visait un point calculé comme si le receveur restait immobile ; il visait donc parfois derrière lui. Il vise maintenant l'endroit où le receveur toucherait le ballon, et ne part que s'il peut passer devant. **La scène S56 (départ pour rien) est sautée** : A10 s'y démarque et reçoit tout de suite, donc aucune erreur d'anticipation ne s'y voit ; elle sera reposée.

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| 1 | `./simu verifier` | Dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (1310 sur 1310)`. | [x] | [ ] |
| 2 | `./simu match --graine 42` | Empreinte : `2b41.e54a.fa97`. | [x] | [ ] |
| 3 | `./simu match --graine 18` | Empreinte : `bdb3.d5a0.2942`. | [x] | [ ] |
| 4 | `./simu situation s55 --graine 1` | Passe évidente : le carré jaune 5 part vers la ligne de passe **avant** que la passe parte (clic : `Motif : anticipation`), passe **devant** le 10 et touche le ballon le premier (page : au pas 11, le 10 l'aurait contrôlé au pas 13). Empreinte `d179.7880.2784`. | [x] | [ ] |
| 5 | `./simu situation s55-derriere --graine 1` | Le 5 est placé derrière le 10 : il ne peut pas passer devant, il ne part pas, le 10 contrôle. Empreinte `f260.10e4.f1a7`. | [x] | [ ] |
| 6 | `./simu situation s55-sans-anticipation --graine 1` | Règle éteinte : le 5 ne part jamais, le 10 contrôle au pas 13. Empreinte `2426.9eb0.1123`. | [x] | [ ] |
| 7 | **Ton regard** : `./simu rejouer --graine 42`, regarde quelques passes coupées | Un défenseur part-il parfois avant la passe, et passe-t-il devant le receveur plutôt que derrière ? Est-ce crédible ? (Match 42 : 48 départs, dont 41 justes ; buts 42, tirs 133.) Dis ce que tu vois, sans chercher un chiffre. | [x] | [ ] |
| 8 | `./simu nettoyer` | Une ligne qui commence par `sorties/ vidé`. | [x] | [ ] |

## Résultat (Raphaël, 2026-12-15, 2 h 17, Paris)

Huit lignes sur huit cochées Oui. Son regard (ligne 7) : « les changements ont l'air de faire effet, même si ce n'est pas parfait, mais je pense que c'est en grande partie lié au fait que la défense n'est pas encore finie (trop d'espaces, lignes de passes pas assez coupées, pressing pas toujours bien effectué, etc.) ». À reporter à la suite de l'étape 2 (2.3 à 2.6), pas de retouche avant.
