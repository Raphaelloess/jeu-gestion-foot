# Vérification des droits : maquettes v4

Date : 2026-12-15. Je ne suis pas juriste : je repère et je documente. **Aucune recherche web** n'a été faite (consigne). Ci-dessous, « relu » veut dire relu dans un fichier local ; « non vérifié » veut dire que je m'appuie sur ce qu'affirment les documents du projet ou sur ma connaissance générale, sans avoir relu la page d'origine.

Fichiers relus : `v4/direction-visuelle.md`, `v2/photos-libres.md`, les 11 maquettes `/tmp/gen6/project/*.dc.html` (recherches ciblées, pas lecture intégrale), et les deux photos (regardées).

## Verdict : ORANGE

Rien de rouge relevé. Mais aucune licence n'est confirmée sur sa page d'origine, et le registre `business/droits/registre-des-licences.md` n'existe pas (le dossier `business/` est vide). Règle de l'équipe : aucune ressource sans sa ligne au registre. Donc : **pas d'usage public en l'état.**

| Point | Verdict | Ce que j'ai relu | Ce qui reste non vérifié |
|---|---|---|---|
| 1. Polices | Orange | Les 11 maquettes chargent Archivo (axes largeur 62 à 125, graisse 400 à 800) et Source Serif 4 (italique 400/600) depuis `fonts.googleapis.com`. La direction visuelle les dit « SIL OFL ». | La licence OFL des deux familles, sur Google Fonts ou le dépôt des auteurs : non relue. Aucun fichier de police n'est embarqué : un jeu de bureau vendu devra embarquer les fichiers (ne pas dépendre d'un serveur en ligne ; jeu solo). Texte de la licence et mention de droits d'auteur à fournir avec le jeu : à confirmer. |
| 2. Icônes | Orange | Les icônes sont des tracés `<path>` écrits dans le HTML (ex. écusson, œil, calendrier). Le mot « Lucide » n'apparaît dans aucune maquette. | Le doc dit « Lucide (ISC), tracés maison » : c'est ambigu. Si les tracés sont recopiés ou dérivés de Lucide, la licence ISC (non relue) demande en général de conserver la mention de droits d'auteur. Si ils sont vraiment dessinés à la main, pas d'obligation. Il faut savoir lequel. Les maquettes n'ont pas de mention. |
| 3. Photos | Orange | Les deux fichiers existent dans `design/photos/`. `photos-libres.md` les rattache à Unsplash (daniel mironov, 1A) et Pexels (Ruslan Alekso, 2B), et note « non relu à l'œil » et « rien téléchargé » à l'époque. Aucune maquette v4 n'affiche encore une photo (pas de balise image trouvée). | Licences Unsplash et Pexels : non relues aujourd'hui. Je n'ai pas la preuve que `stade_c.jpg` et `terrain_c.jpg` sont bien les fichiers 1A et 2B (les noms ne le disent pas, ils ressemblent à des versions retouchées « c »). Regard sur les images : `stade_c` est un vrai stade (noir et blanc, mât d'éclairage, un tableau d'affichage noir à droite, petit texte illisible), donc un lieu réel reconnaissable par un connaisseur. `terrain_c` montre une pile de plots bleu et vert, un but, et une silhouette floue d'une personne derrière (non identifiable à cette taille). Aucune marque lisible repérée à l'œil, à confirmer en grand. |
| 4. Emprunts à Football Manager | Vert avec réserve | Aucun nom de produit, « Football Manager », « FM » ou club réel dans les maquettes (recherche textuelle). Menu : Messages, Actualités, Calendrier, Effectif, Tactique, Entraînement, Recrutement, Transferts, Club, Finances, mots courants. Couleurs grenat `#8E1B2E` et or `#F2C14E` : « du brief de Raphaël », non relevées sur FM (je n'ai ni vu ni mesuré FM). Polices : Archivo/Source Serif, pas celle de FM (non vérifiée de mon côté). | La direction visuelle cite FM24 comme « repère » de disposition (menu à gauche, barre haute, « Continuer » en haut à droite, tableaux denses). C'est une disposition courante, mais je ne peux pas dire qu'elle est libre de droits : question pour un juriste. Les libellés du menu de FM : je les connais de mémoire, non vérifiés, et un menu aussi générique ne devrait pas poser problème. |

## Hors de mon périmètre, mais signalé

- Noms dans les maquettes : « US Valbrune », « stade Pierre-Vallet », « La Gazette du Sud », et les noms de joueurs (Chauvet, Roquelaure, Pradier, Valcourt…). Je n'ai vérifié l'existence d'aucun (pas de web). À contrôler avant diffusion, selon la méthode du skill noms-fictifs.
- Le grain SVG (`feTurbulence`) est du code maison dans la page : pas de ressource externe.

## À confirmer avant tout usage public

1. Relire la licence OFL d'Archivo et de Source Serif 4 sur leur page d'origine ; télécharger les fichiers de police et les embarquer ; garder le texte de licence et les mentions de droits d'auteur dans le jeu.
2. Décider si les icônes viennent de Lucide ou sont dessinées à la main ; si Lucide, relire la licence ISC et ajouter la mention exigée ; sinon, corriger la phrase de la direction visuelle.
3. Relire les licences Unsplash et Pexels sur les pages d'origine, enregistrer la date et une copie de la page de licence.
4. Confirmer que `stade_c.jpg` et `terrain_c.jpg` sont bien dérivés des photos 1A et 2B (auteur, lien), et noter la retouche.
5. Raphaël regarde les deux photos en grand : logo, marque, visage, nom de stade lisible (tableau d'affichage de `stade_c`, silhouette de `terrain_c`). Dans le doute, on n'utilise pas.
6. Créer les lignes du registre (polices, icônes, deux photos) : rien n'entre sans sa ligne.
7. Questions à ajouter pour un juriste : (a) photo d'un stade réel non nommé sous licence Unsplash dans un jeu vendu ; (b) reprise de la disposition générale d'un jeu concurrent (menu à gauche, barre haute, tableaux denses) ; (c) obligations de mention des licences OFL/ISC dans un jeu distribué.
8. Contrôler l'existence des noms fictifs cités ci-dessus.

## À VALIDER PAR RAPHAËL

- Si `stade_c.jpg` ne convainc pas à l'œil, on le remplace par une autre photo (dans le doute, on n'utilise pas).

## Comment vérifier (pour Raphaël)

Lire ce fichier. Ouvrir `design/photos/stade_c.jpg` et `terrain_c.jpg` en grand et chercher tout nom, logo ou visage. Puis ouvrir `https://fonts.google.com/specimen/Archivo` et `.../Source+Serif+4` et regarder la mention de licence : on doit y lire « Open Font License ».
