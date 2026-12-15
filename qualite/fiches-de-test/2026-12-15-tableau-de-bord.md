# Fiche de test : le tableau de bord du studio

Depuis la racine du dépôt, après avoir récupéré la branche dans GitHub Desktop. Coche Oui ou Non ; si Non, note ce que tu vois. Cette fiche s'affiche aussi dans la page « À valider » du tableau.

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| 1 | Dans le Terminal : `./tableau` | Le navigateur s'ouvre sur `127.0.0.1:8765`, la page se charge sans message d'erreur rouge. | [x] | [ ] |
| 2 | Clique « Étapes » dans le menu | L'étape 2 est à environ 76 %, avec la liste de ses tâches et leur état. | [x] | [ ] |
| 3 | Change de palette (les ronds en haut), puis redimensionne la fenêtre | La page ne saute pas et reste entièrement dans la fenêtre, widgets de droite compris. | [x] | [ ] |
| 4 | Clique « Campus », marche avec les flèches ou ZQSD, entre dans un bâtiment | Le panneau du bâtiment s'ouvre, avec « Journal de l'équipe » et « Lancer une mission ». | [x] | [ ] |
| 5 | Clique « Décisions », écris « test », clique « Noter une question ouverte » | Message « Noté dans le dépôt » ; la ligne est dans `memoire/questions-ouvertes.md` (à effacer ensuite). | [x] | [ ] |
| 6 | Dans la barre du bas, écris `Où en est-on ?` puis Entrée | Une vraie réponse de Claude arrive ; son coût et ses tokens s'affichent sous la réponse et dans le compteur. | [x] | [ ] |
| 7 | Écris `/mission Équipe Technique : test` | Une fenêtre affiche le coût estimé et demande confirmation : clique **Annuler** (rien n'est lancé). | [x] | [ ] |
| 8 | Ferme la page, rouvre `127.0.0.1:8765` | La conversation de l'étape 6 est encore là, la palette et la vue aussi. | [x] | [ ] |
| 9 | Dans le Terminal, `Ctrl+C` | Le serveur s'arrête (« Arrêté. ») ; la page affiche « Le serveur ne répond plus » au prochain rafraîchissement. | [x] | [ ] |

## Résultat (Raphaël, 2026-12-15, 7 h 26, Paris)

Neuf lignes sur neuf cochées Oui. Mesure relevée : la question « Où en est-on ? » a coûté 0,87 $ et environ 220 k tokens (surtout du contexte relu). À réduire si possible.
