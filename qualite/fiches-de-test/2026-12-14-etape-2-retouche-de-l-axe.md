# Fiche de test : la retouche de l'axe (ton constat du second attaquant laissé seul)

Depuis `jeu/`, après avoir récupéré main dans GitHub Desktop. Coche Oui ou Non ; si Non, copie ce que tu vois.

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| 1 | `./simu verifier` | Dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (1259 sur 1259)`. | [ ] | [ ] |
| 2 | `./simu match --graine 42` | Empreinte : `b26e.c395.8c36`, puis le bloc « Défense des tirs » de 12 lignes : 124 tirs ouverts sur 152 (avant : 134 sur 142), et en dernière ligne « 318, dont 4 sans défenseur à moins de 8 m ». | [ ] | [ ] |
| 3 | `./simu match --graine 18` | Empreinte : `1387.191d.1fbc`, le match se termine normalement. | [ ] | [ ] |
| 4 | `./simu situation s60 --graine 1`, « Lecture » | Ton schéma : un rond bleu sort sur le porteur, le rond 5 reste collé au carré jaune 10 (clic : `Motif : marquage`), le rond 6 redescend **en courant** se placer derrière le premier. | [ ] | [ ] |
| 5 | `./simu situation s60-sans-prise --graine 1` | Le défaut d'avant : le rond 5 lâche le 10, qui reste seul. | [ ] | [ ] |
| 6 | `./simu situation s60-passe-sans-prise --graine 1`, puis `./simu situation s60-passe --graine 1` | Sans la retouche : le 10 reçoit seul, tire et marque. Avec : le 10 reçoit avec le rond 5 sur lui et rejoue en arrière, **pas de tir**. (Ces pages ont un tir, donc la case « Cône du tir » y est.) | [ ] | [ ] |
| 7 | `./simu situation s50-ballon-bas --graine 1` | Ballon près de la ligne de but : les deux ronds bleus du centre descendent plus bas qu'avant, au lieu de rester plus haut que le ballon. | [ ] | [ ] |
| 8 | **Ton regard** : `./simu rejouer --graine 42`, case « Cône du tir », regarde quelques actions de but | Le schéma « un central ferme, l'autre couvre, le second attaquant seul, passe, but » revient-il encore ? Dis aussi ce que tu vois d'autre : le CTO pense que le receveur tire souvent avant que son défenseur, resté à quelques mètres, arrive (frappe 0,9 s après la réception, défenseur à 3,8 m en moyenne). | [ ] | [ ] |
| 9 | `./simu nettoyer` | Une ligne qui commence par `sorties/ vidé`. | [ ] | [ ] |
