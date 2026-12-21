# Fiche de test : le moteur de match, regard à l'œil (programme du 21/12)

Tu n'as rien à régler. Il s'agit de regarder deux matchs et de dire si ça ressemble à du football. Dans le Terminal, dossier `jeu`, après avoir mis à jour ton dossier avec GitHub Desktop (Fetch puis Pull).

**Commande du match « meilleur réglage »** (compte 2 minutes) :
`./simu match --graine 42 --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-contacts-et-duels`
puis `./simu rejouer --graine 42` avec les mêmes options.

| N° | Ce que tu regardes | Oui / Non / Bizarre |
|---|---|---|
| 1 | Le défenseur le plus proche vient fermer le receveur quand la passe arrive (pas seulement quand il l'a déjà) | [ ] |
| 2 | Les défenseurs centraux ne sortent pas tous d'un coup, et la ligne ne laisse pas un porteur seul avancer jusqu'à la surface | [ ] |
| 3 | Le gardien se place, sort sur un ballon seul, et arrête des tirs sans être toujours battu dans le coin bas | [ ] |
| 4 | Les tirs ne sont pas pris par tous les joueurs dès la réception à 15 m | [ ] |
| 5 | On voit des passes en retrait, des changements d'aile ou de l'attente quand rien n'est ouvert | [ ] |
| 6 | Des fautes, des duels aériens, des têtes qui visent quelque chose | [ ] |
| 7 | Un joueur ne traverse pas un défenseur en conduisant | [ ] |

## Résultat

Écris ici ce que tu vois d'anormal, dans tes mots (minute du match si possible).
