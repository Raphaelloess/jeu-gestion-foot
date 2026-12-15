# Fiche de test : R114, on ne tacle pas un ballon déjà parti

Depuis `jeu/`, après avoir récupéré main dans GitHub Desktop. Coche Oui ou Non ; si Non, copie ce que tu vois. Ta remarque : « beaucoup de tacles tombent pendant une passe, très peu dans les pieds ». Un tacle lancé au pas même où le porteur passe n'est plus un duel : le ballon part, le défenseur continue sa course. Un tacle lancé un pas avant reste un vrai duel (défenseur figé, passe 0,1 s plus tard) : c'est voulu, ne le prends pas pour le défaut.

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| 1 | `./simu verifier` | Dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (1492 sur 1492)`. | [ ] | [ ] |
| 2 | `./simu match --graine 42` | Empreinte `a31f.2919.28da`, puis en bas `Tacles sans objet … : 17` et `Duels au sol au pas d'une frappe du même porteur : 0, attendu 0. CORRECT`. | [ ] | [ ] |
| 3 | `./simu match --graine 18` | Empreinte `e392.8343.3336`, 12 tacles sans objet, 0 duel au pas d'une frappe. | [ ] | [ ] |
| 4 | `./simu situation s61 --graine 1`, puis `s61-sans-tacle --graine 1` | La même empreinte `7400.fbca.7c3c` les deux fois. Dans la page de `s61`, au pas 1 : une passe du rond 7, aucune ligne `duel`, le carré jaune 4 continue de courir. | [ ] | [ ] |
| 5 | `./simu situation s61-avant --graine 1` | Au pas 1 un `duel` (défenseur éliminé), le carré 4 planté, la passe au pas 2 : le cas voulu. | [ ] | [ ] |
| 6 | `./simu situation s61-avant-faute --graine 1` | `duel`, `faute`, `ballon_mort` au pas 1, aucune passe. | [ ] | [ ] |
| 7 | `./simu situation s55 --graine 1` | Au pas 25, la passe du 10 part sans aucun duel avant. | [ ] | [ ] |
| 8 | **Ton regard** : `./simu rejouer --graine 42`, regarde les tacles | Les tacles tombent-ils plus souvent dans les pieds du porteur, moins pendant sa passe ? (Match 42 : 26 tacles au lieu de 37, 46 buts, 157 tirs.) Dis ce que tu vois. | [ ] | [ ] |
| 9 | `./simu nettoyer` | Une ligne qui commence par `sorties/ vidé`. | [ ] | [ ] |

**À savoir** : le compteur « 0 duel au pas d'une frappe » ne voit qu'une partie des cas ; c'est le code et ses tests qui couvrent tout. Deux points sans source à valider (spec, points 101 et 102) : la frontière est « le même pas » (0,1 s), le défenseur ne perd aucun temps et aucune faute « en retard » n'est tirée ; et un compteur seul, sans ligne de journal.
