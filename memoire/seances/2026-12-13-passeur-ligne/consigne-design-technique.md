# Consigne du CEO à `design-technique` : tâche 2.2f, le passeur lit la ligne au temps (2026-12-13)

Ordre choisi par Raphaël : la réaction d'abord (2.2e, fusionnée), puis le passeur. Principe : reproduire le vrai foot avec une source, jamais viser un chiffre.

**Comportement réel reproduit** : un passeur choisit une ligne qu'aucun défenseur ne peut atteindre à temps, ou renonce ; il compare, pour chaque ligne, le temps d'arrivée des défenseurs (réaction + course) au temps du ballon, avec une marge (`recherche/tactique/03-passes-coupees-en-route.md`, repère 3, « probable » ; la marge n'a pas de source).

**Défaut constaté** (`memoire/seances/2026-12-13-passes-coupees-en-route/diagnostic-ceo.md`, et mesure après 2.2e) : `LePorteurDecide` (R37/R38, passe au sol) juge la ligne par la seule distance des adversaires au segment (`passe.couloir_ouvert` 3 m, `passe.perte_ligne` 0,5). Sur le match 42 après 2.2e : 334 passes coupées en route ; au moment de la frappe, l'adversaire le plus proche de la ligne est à 2,2 m en médiane ; le futur coupeur, souvent en mode « marquage » du receveur, se rapproche de 2,3 m du point de coupe pendant sa réaction.

Ce que tu écris (spec `specs/moteur-de-match/01-etapes-1-2.md`, sous R38 ou la règle de la réussite estimée d'une passe au sol, « tâche 2.2f » ; et `jeu/donnees/reglages/agents.json` si des réglages changent) :
1. La réussite estimée d'une passe au sol tient compte, pour chaque adversaire vu, de son temps d'accès à la trajectoire prévue (même calcul que R57 et `TempsDeReaction`, `DureeDeCourse`, avec la vitesse de passe que le porteur choisira) comparé au temps du ballon, et de son temps d'accès au receveur à l'arrivée. Ce que le porteur sait réellement (il voit les positions, pas les intentions ; un marqueur qui suit le receveur compte comme proche du point d'arrivée).
2. Ce que devient l'ancien terme « fermeture de ligne » (supprimé ou remplacé), et la marge (sans source, **À VALIDER PAR RAPHAËL**, avec une plage prudente).
3. Ce qui ne change pas (passes lobées : dis-le, ou dis si elles doivent suivre la même logique dans une tâche à part).
4. Tests de sens (une passe vers un receveur collé par un marqueur est moins choisie ; un défenseur loin de la ligne ne gêne pas ; à mêmes positions, une passe plus courte ou plus rapide est jugée plus sûre), la non-régression si utile, et les empreintes qui changent. Aucun test sur un nombre d'interceptions.
Le CEO lance tes programmes Python (tu ne peux pas). **Écris ton rapport final mot pour mot dans `memoire/seances/2026-12-13-passeur-ligne/design-technique.md`**, puis rends-le au CEO : 15 lignes au plus, fichiers touchés, « sans source ».
