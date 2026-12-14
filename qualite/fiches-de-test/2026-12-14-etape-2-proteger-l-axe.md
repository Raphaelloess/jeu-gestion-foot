# Fiche de test : « protéger l'axe et le but » (R97 à R101), point d'arrêt à l'œil

Depuis le dossier `jeu/`, après avoir récupéré main dans GitHub Desktop. Coche Oui ou Non ; si Non, copie ce que tu vois.

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| 1 | `./simu verifier` | Dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (1211 sur 1211)`. | [ ] | [ ] |
| 2 | `./simu match --graine 42` | Empreinte : `e872.1582.08ea`, puis le bloc « Défense des tirs » : tirs ouverts 134 sur 142, 33 tirs contrés. | [ ] | [ ] |
| 3 | `./simu match --graine 18` | Empreinte : `3819.d398.ac05`, le match se termine normalement. | [ ] | [ ] |
| 4 | `./simu situation S50 --graine 1`, coche « Cône du tir », « Lecture » | Les ronds bleus 4 et 5 rentrent vers le milieu et s'arrêtent côte à côte devant le but vers 00:02 ; en cliquant l'un d'eux : `Motif : fermeture_axe`. | [ ] | [ ] |
| 5 | `./simu situation s50-sans-axe --graine 1` | Même scène sans la règle : les ronds 4 et 5 ne bougent pas. | [ ] | [ ] |
| 6 | `./simu situation S49 --graine 1`, puis `./simu situation S51 --graine 1` | S49 : le rond bleu 4 se pose entre le porteur et le but, à 2 m de lui. S51 : le 4 sort sur le porteur, le 5 se met derrière lui ; les trois pastilles sont presque alignées vers le but. | [ ] | [ ] |
| 7 | **Le point d'arrêt** : `./simu rejouer --graine 42`, coche « Cône du tir », clique une dizaine de lignes « tir » dans la liste | Question du board, sans seuil : y a-t-il **parfois** un défenseur entre le tireur et le but ? Ce qu'on attend d'après les mesures : rarement (8 tirs sur 142). Dis-nous aussi ce que tu vois juste avant les tirs : les défenseurs du milieu viennent-ils fermer, en courant ou en trottinant ? | [ ] | [ ] |
| 8 | `./simu nettoyer` | Une ligne qui commence par `sorties/ vidé`. | [ ] | [ ] |

Ce que le CTO a déjà lu dans le code (ligne 7) : les défenseurs qui viennent fermer **trottinent** (allure 0,7, sans source), et ne ferment plus quand le ballon est plus bas que leur ligne. Deux défauts de logique probables, à corriger après ton regard (une retouche au plus, décision du board).

**Résultat (Raphaël, 2026-12-14, 1 h 32)** : lignes 1, 2, 3, 5, 6, 7, 8 « Oui ». Ligne 4 « Non : je n'ai pas cône de tir » : erreur de la fiche, la case « Cône du tir » n'apparaît que sur une page qui contient un tir, et S50 n'en a pas (porteur figé) ; le reste de la ligne n'a pas été jugé. **Ligne 7, son constat** : « Oui il y a parfois un défenseur entre le tireur et le but, par contre, le même schéma se répète souvent, un défenseur vient entre le tireur et le but, l'autre défenseur central vient en couverture, ce qui laisse seul l'autre attaquant, et ce qui mène souvent à une passe et un but. »
