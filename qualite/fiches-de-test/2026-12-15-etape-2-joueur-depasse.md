# Fiche de test : R106 et R107, le joueur dépassé et la ligne qui revient en courant

Depuis `jeu/`, après avoir récupéré main dans GitHub Desktop. Coche Oui ou Non ; si Non, copie ce que tu vois. **Nouveau** : quand un défenseur est dépassé par le porteur, le partenaire placé côté but prend le relais (R106) ; les défenseurs de la ligne passés par le ballon reviennent en courant, avec l'étiquette de ce qu'ils vont faire (R107).

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| 1 | `./simu verifier` | Dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (1535 sur 1535)`. | [x] | [ ] |
| 2 | `./simu match --graine 42` | Empreinte `5f64.729b.7f25` ; en bas `Relais de compensation … : 200`, `655`, et `Retours de ligne en course (R107) : 8031 joueurs-pas`. | [x] | [ ] |
| 3 | `./simu match --graine 18` | Empreinte `f75c.e36f.bc40`. | [x] | [ ] |
| 4 | `./simu situation s62 --graine 1` | Empreinte `5700.1878.2d85`, 40 pas, aucune ligne `duel`. Dans la page, au pas 4 le rond 4 passe en `cadrage` et le rond 6 en `couverture`. | [x] | [ ] |
| 5 | `./simu situation s62-seul --graine 1` | Empreinte `b4ee.6ccf.ad2b`, aucune ligne `duel` ; le rond 6 reste en `cadrage`. | [x] | [ ] |
| 6 | `./simu situation s50-ballon-bas --graine 1` | Empreinte `a9df.88fd.acbd` ; les ronds 4 et 5 descendent en courant avec `Motif : fermeture_axe` dès le pas 1. | [x] | [ ] |
| 7 | `./simu situation s55-fort --graine 1` | Empreinte `20bc.4a35.c5dd` (cas sensible à un centimètre : dis-moi si tu vois autre chose). | [x] | [ ] |
| 8 | **Ton regard** : `./simu rejouer --graine 42` | Quand un attaquant passe un défenseur, un autre défenseur plus bas sort-il aussitôt sur lui ? Les défenseurs de la ligne passés par le ballon reviennent-ils vite, sans se mettre en travers ? (Match 42 : 134 tirs, 35 buts, 26 tacles.) Dis ce que tu vois. | [x] | [ ] |
| 9 | `./simu nettoyer` | Une ligne qui commence par `sorties/ vidé`. | [x] | [ ] |

**À savoir** : cinq points sans source à valider, dans la spec : 72 (un défenseur est « dépassé » au-delà de 1 m), 103 (le relais se fait dès qu'un partenaire non dépassé a le porteur à portée), 104 (le couvreur dépassé hors de la ligne revient au trot), 105 (le défenseur qui revient en courant garde l'étiquette de ce qu'il va faire). Et un signal à examiner avant 2.6 : il y a moins de tirs contrés et moins de défenseurs dans le triangle qu'avant, alors que la ligne revient plus vite.

## Résultat (Raphaël, 2026-12-15, 17 h 38, depuis le tableau de bord)

9 ligne(s) sur 9 cochée(s) Oui, 0 Non.

Remarque : « Je viens de voir quelque chose et je pense que ca reglerait quelques soucis, cadrage ne doit etre attribué qu'aux joueurs entre l'attaquant et le but, parfois, un milieu qui est deja derriere le ballon se voit attribuer cadrage et les defenseurs centraux alignement, ce qui laisse l'attaquant libre d'avancer tranquillement. Cadrage ne doit pas etre automatiquement attribué au joueur le plus proche, mais a celui qui sera le plus efficace dans cette tache de part son placement actuel. Par ailleurs, c'est comme ca que devrait etre attribué n'importe quelle action ou comportement, il ne doit pas y avoir de regle predefenies, le foot n'est pas une science exacte, les joueurs doivent s'adapter la situation et prendre les meilleures decisions en consequences »
