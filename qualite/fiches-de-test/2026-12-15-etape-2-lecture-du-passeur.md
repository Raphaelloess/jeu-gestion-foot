# Fiche de test : le passeur lit la ligne jusqu'à la rencontre, et S56 reposée (2.2f corrigée)

Depuis `jeu/`, après avoir récupéré main dans GitHub Desktop. Coche Oui ou Non ; si Non, copie ce que tu vois.

**Ce qui a changé** : le passeur jugeait la ligne de passe comme si le receveur restait immobile, alors qu'il vient au ballon ; il jugeait donc fermées des passes jouables. Il la juge maintenant jusqu'à l'endroit où le receveur toucherait le ballon, et un défenseur collé au receveur pèse sur la réception (il conteste le contrôle, il ne coupe pas la passe). La scène S56 (départ pour rien) est reposée. **Signal à regarder, pas à régler** : sur le match 42, les tirs passent de 133 à 183 et les buts de 42 à 64, avec moins de passes et deux fois moins de lobées ; la Qualité et le CTO le lisent comme un signal à mesurer avant 2.6.

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| 1 | `./simu verifier` | Dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (1333 sur 1333)`. | [x] | [ ] |
| 2 | `./simu match --graine 42` | Empreinte : `23da.9090.8cd2`. | [x] | [ ] |
| 3 | `./simu match --graine 18` | Empreinte : `bb27.28cf.bbce`. | [x] | [ ] |
| 4 | `./simu situation s56-part --graine 1` | Le carré jaune 5 part au pas 1 vers la ligne de passe, pour rien (aucune passe ne vient) : il court quelques mètres puis revient. Journal : `anticipation … fausse`. (Ici les tirages sont imposés pour qu'on voie le départ à tort.) | [x] | [ ] |
| 5 | `./simu situation s56 --graine 1` | Le rond 7 conduit au pas 2 ; le 5 ne part pas. | [x] | [ ] |
| 6 | `./simu situation s55 --graine 3` | Le 5 part, passe devant le 10 et prend le ballon au pas 11 (en graine 1 il ne part pas : c'est voulu, l'anticipation est tirée au sort). | [x] | [ ] |
| 7 | `./simu situation s12-qualite-90 --graine 1` | Un passeur de bonne qualité joue la passe vers le 10. | [x] | [ ] |
| 8 | **Ton regard** : `./simu rejouer --graine 42`, regarde des passes vers un receveur marqué | Le porteur tente-t-il plus souvent des passes vers un receveur qui a un défenseur dans le dos, et le receveur les contrôle-t-il crédiblement ? Y a-t-il trop de tirs ? Dis ce que tu vois, sans chercher un chiffre. | [x] | [ ] |
| 9 | `./simu nettoyer` | Une ligne qui commence par `sorties/ vidé`. | [x] | [ ] |

## Résultat (Raphaël, 2026-12-15, 4 h 49, Paris)

Neuf lignes sur neuf cochées Oui. Son bilan de la phase : « il y a toujours trop de tirs, l'équipe qui attaque accède au but adverse beaucoup trop facilement en chaînant les passes ; les changements apportés ont tout de même l'air d'être bons ; encore une fois, je pense qu'il faut continuer et tout recalibrer une fois qu'on aura la défense complète. » Reporté en signal pour 2.6 : tirs et accès au but trop faciles par enchaînement de passes (match 42 : 183 tirs, 64 buts). Rien n'est retouché avant la fin de l'étape 2.
