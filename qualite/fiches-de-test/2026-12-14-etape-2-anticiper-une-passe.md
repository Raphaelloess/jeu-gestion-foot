# Fiche de test : 2.2i, anticiper une passe (ton principe 8)

Depuis `jeu/`, après avoir récupéré main dans GitHub Desktop. Coche Oui ou Non ; si Non, copie ce que tu vois. Dans les situations, A = ronds, B = carrés ; clique sur un joueur pour voir son motif.

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| 1 | `./simu verifier` | Dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (1301 sur 1301)`. | [ ] | [ ] |
| 2 | `./simu match --graine 42` | Empreinte : `1d34.aae5.bcc6`, le match se termine normalement. | [ ] | [ ] |
| 3 | `./simu match --graine 18` | Empreinte : `e5fa.edcb.3175`. | [ ] | [ ] |
| 4 | `./simu situation s55 --graine 1` | Passe évidente : le défenseur 5 part vers la ligne de passe **avant** que la passe parte (clic : `Motif : anticipation`). Attention, ce qu'on sait déjà : le receveur vient au ballon et le contrôle avant que le 5 arrive ; le 5 ne coupe pas, il arrive juste derrière (c'est la question posée à part). | [ ] | [ ] |
| 5 | `./simu situation s55 --graine 2`, puis `./simu situation s55-sans-anticipation --graine 1` | Graine 2 : le 5 ne part pas (il a mal lu). Sans la règle : il ne part jamais. | [ ] | [ ] |
| 6 | `./simu situation s56 --graine 103` | Départ pour rien : le 5 part, aucune passe ne vient, il court quelques mètres puis revient (motif `anticipation`, puis plus rien). | [ ] | [ ] |
| 7 | `./simu situation s56 --graine 21` | Le porteur conduit puis passe plus tard ; le 5 lit cette passe-là et la coupe. | [ ] | [ ] |
| 8 | **Ton regard** : `./simu rejouer --graine 42`, regarde quelques passes coupées | Un défenseur part-il parfois avant la passe, et est-ce crédible ? Les interceptions te paraissent-elles trop nombreuses (le match 42 passe de 196 à 298 ballons interceptés, et de 48 à 26 buts) ? Dis ce que tu vois, sans chercher un chiffre. | [ ] | [ ] |
| 9 | `./simu nettoyer` | Une ligne qui commence par `sorties/ vidé`. | [ ] | [ ] |
