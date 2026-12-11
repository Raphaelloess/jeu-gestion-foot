# Fiche de test : le ballon naturel et l'engagement (2026-12-11)

**Avant de commencer** : dans GitHub Desktop, « Fetch origin » puis « Pull origin ». Ouvre le Terminal dans le dossier `jeu` du projet. `situation` et `rejouer` ouvrent une page dans Chrome ; `match` n'ouvre rien.

Ce qui a changé, suite à tes avis : le ballon freine comme sur de l'herbe (fort quand il va vite, doucement à la fin) ; un ballon qui sort continue jusqu'à 6 m au plus hors du terrain ; un but finit dans le filet ; le tireur va chercher le ballon et le porte au point de remise ; après un but, le gardien renvoie le ballon vers le centre ; l'engagement attend que chacun soit dans sa moitié ; la mi-temps et la fin s'affichent par un panneau. Toutes les empreintes du moteur à agents ont changé. **Mise à jour du 2026-12-11, 16 h : empreintes et heures corrigées, parce que le code a changé depuis (gardien à sa vraie vitesse, ballon long attaqué en courant).**

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| 1 | `./simu verifier` | Dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (936 sur 936).` | [ ] | [ ] |
| 2 | `./simu match --graine 42` | `Empreinte : 2244.d78b.932c` | [ ] | [ ] |
| 3 | `./simu situation s02 --graine 1`, puis « Lecture » | `Empreinte : 1d22.445b.1471`. Le ballon lancé à 12 m/s ralentit et s'arrête vers 36 m (avant : 48 m). | [ ] | [ ] |
| 4 | `./simu situation s24 --graine 1`, puis « Lecture » | `Empreinte : 4118.fda6.907d`. Le ballon passe la ligne de touche, roule jusqu'à la zone sombre (limite en pointillé) et s'y arrête ; le carré jaune 6 sort le chercher, le porte jusqu'à la ligne et remet en jeu vers `00:08`. Le ballon ne saute jamais. | [ ] | [ ] |
| 5 | `./simu situation s25 --graine 1`, puis « Lecture » | `Empreinte : 0e1d.1cbf.bcb6`. Le tir passe à côté, le ballon roule derrière la ligne de but ; le gardien jaune va le chercher et le pose au six mètres avant de relancer. | [ ] | [ ] |
| 6 | `./simu situation s27-engagement --graine 1`, puis « Lecture » | `Empreinte : cb16.d860.d2f9`. Le 10 bleu marque, le ballon finit dans le filet (quadrillé) ; le gardien jaune le renvoie vers le centre ; le 10 bleu revient dans sa moitié ; l'engagement n'est joué qu'ensuite, vers `00:11`. | [ ] | [ ] |
| 7 | `./simu rejouer --graine 42`, curseur vers `41:15`, puis « Lecture » | La première période se termine à `41:26` : un panneau « Mi-temps » s'affiche quelques secondes, au lieu d'un saut du ballon et des joueurs (ils sont replacés derrière le panneau). | [ ] | [ ] |
| 8 | Dans la même page, « Lecture » à « ×16 » quelques minutes de jeu | Les passes ratées s'arrêtent plus tôt ; les ballons qui sortent restent visibles et sont rapportés ; après chaque but, tout le monde se replace avant l'engagement. | [ ] | [ ] |
| 9 | `./simu nettoyer` | Une ligne qui commence par `sorties/ vidé` | [ ] | [ ] |

**Ton avis à l'œil** : le freinage du ballon, le temps des remises (touche en 7 s environ en moyenne, maintenant que le tireur va chercher le ballon ; engagement 13 s après un but), le replacement avant l'engagement.
