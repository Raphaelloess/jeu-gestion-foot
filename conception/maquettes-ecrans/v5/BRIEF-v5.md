# Brief v5 — « On se déplace dans le club » (Raphaël, 2026-12-15, 18 h 35)

Nouvelle demande, qui s'ajoute à v4 sans l'effacer. Source de vérité : `conception/version-independant/` (si le doc dit autre chose que ce brief, le doc fait foi : signaler l'écart). Données de départ : `memoire/seances/…`, `conception/maquettes-ecrans/v4/` (club US Valbrune, manager Étienne Carvalle, adjoint Marc Valiot, Dr Inès Ferrand, recruteur Paul Dessange, présidente Élodie Marchetaux, 16 joueurs, mardi 15 déc. 2026, match samedi 19 contre Saint-Aubry à domicile). Le club d'exemple peut être gardé ou réinventé, mais UNE seule source de données.

## Intention
On ne navigue pas dans des menus : on se déplace dans le club. Chaque onglet est un lieu réel, qui change avec l'heure, la météo, les résultats. Exemples (libres) : Messagerie = bureau au centre d'entraînement (courrier, fenêtre sur les terrains, mug, dossiers ; lumière plus froide après une défaite). Entraînement = bord du terrain (planchette à pince, joueurs en chasubles, plots, pluie s'il pleut). Tactique = salle vidéo (tableau magnétique, aimants, feutre). Recrutement = cellule (rapports tapés, photos agrafées, carte punaisée). Jour de match = couloir, vestiaire (causerie), banc ; match 2D sur la tablette de l'analyste.

## Ce que le jeu a de particulier (à montrer)
- Aucune vérité affichée : qualités en mots ou fourchettes, chaque avis SIGNÉ par un membre du staff (ex. « Gagne ses duels aériens, se perd quand le bloc remonte » — J. Ferrand, adjoint). Pas de note sur 20, pas de jauge colorée par défaut.
- Pas de jauge de moral : vestiaire lu par remarques du capitaine, attitude à l'entraînement, rumeurs.
- La boîte de messages est le fil conducteur ; bouton « Continuer » avance jusqu'au prochain événement.
- Le temps avance jour par jour (matin, après-midi), avec météo et saisons.

## Contrainte 1 : ça reste un jeu de gestion — 3 couches par écran
1. LE LIEU : décor d'ambiance, arrière-plan, plus sombre/flou/désaturé, jamais d'information indispensable.
2. L'OBJET DE TRAVAIL : le contenu porté par un objet plat et réel du lieu (feuille, planchette, tableau, dossier, écran). Tout le texte sur surface unie à fort contraste.
3. LE SYSTÈME : couche fine identique partout : navigation, date et moment de la journée, « Continuer », nombre de messages non lus. Seule partie franchement « interface ».
Tableaux de données (effectif, recrutement) denses, triables, lisibles. Tout au clavier. Texte ≥ 14 px à 1080p.

## Contrainte 2 : pas de 3D
Tout en 2D. Animations légères en boucle (vent dans le drapeau de corner, pluie, silhouettes qui trottinent, vapeur du café, lumière qui tourne dans la journée, parallaxe discrète sur 2-3 plans). Transition entre lieux < 400 ms, respecte la géographie du club (on « sort » du bureau pour aller au terrain), ne bloque jamais. Toutes les animations désactivables ; `prefers-reduced-motion` respecté.

## Contrainte 3 : rien ne doit faire « généré par IA »
Interdits : dégradés violet/bleu/rose, glassmorphisme, néons, lueurs, ombres diffuses partout ; grilles de cartes arrondies identiques, tableaux de bord SaaS, mises en page symétriques centrées ; emojis comme icônes, icônes génériques en ligne, Inter/Roboto seuls ; fausses photos, visages réalistes inventés, fausse 3D ; lorem ipsum, noms génériques, chiffres ronds, stats parfaites ; textes marketing.
À faire : UNE direction artistique 2D tenue partout, que l'outil sait vraiment rendre (gouache/aplats, bichromie en trame façon presse sportive, ou ligne claire) ; pas de mélange. Vrais matériaux et traces d'usage (grain du papier, craie, feutre mal effacé, ruban adhésif, tampon « CONFIDENTIEL », pli, café renversé, annotation manuscrite de l'adjoint). Typographie qui raconte (éditoriale/condensée presse sportive pour les titres, police de travail lisible pour les données, machine à écrire ou manuscrite pour les rapports ; 3 familles max). Palette ancrée dans le réel (herbe en fin de journée, béton de tribune, couleurs du club) ; peu de couleurs vives, réservées à ce qui demande une action. Imperfection volontaire (objets de travers). Données crédibles (noms plausibles de plusieurs nationalités, 1,35 M€ pas 1 M€, mails écrits comme de vrais mails : président pressant, agent mielleux, médecin factuel).

## Contenu : 5 à 8 écrans choisis, dont obligatoirement
Messagerie (le bureau) ; Entraînement (bord du terrain) ; un écran du jour de match (causerie, mi-temps ou match 2D depuis le banc) ; au moins un écran très dense (effectif ou recrutement) ; au moins une variation d'ambiance sur le même écran (jour/nuit, soleil/pluie ou victoire/défaite).

## Format : maquette NAVIGABLE (HTML/CSS/JS dans `maquette/`, sans framework lourd ni dépendance inutile ; ne pas toucher au reste du dépôt)
Cliquable : passer d'un lieu à l'autre par la couche système (avec transitions) ; ouvrir un message et ses actions (répondre, archiver, ouvrir le dossier lié) ; ouvrir le profil d'un joueur depuis effectif, messagerie ou entraînement ; trier effectif/recrutement ; modifier une séance ou un groupe ; basculer l'ambiance (bouton de démonstration discret hors couche système) ; « Continuer » fait avancer la journée et change le décor. Pas besoin de vraie logique, mais l'effet visuel est réel.
Cohérence : un joueur a mêmes nom/poste/âge/contrat/avis sur tous les écrans, UNE source (fichiers de données séparés de l'affichage). Composants réutilisables (système, objets communs), pas de composants géants. Aucune erreur console. Cible 1920×1080 ; tenir en 1366×768 et 2560×1440.

## Méthode (imposée)
1. 3 directions artistiques en quelques lignes (style, palette, typos, matériaux, exemple de rendu de la messagerie), UNE recommandée et poursuivie sans attendre.
2. Système commun avant les écrans. 3. Écrans un par un.
4. Audit « anti-IA » écran par écran (liste des interdits point par point ; un joueur de FM comprend-il l'écran en 3 s ?) + cohérence des données ; corriger et dire ce qui a été corrigé.
5. En fin : par écran, les vrais assets nécessaires (photos, illustrations commandées, sons d'ambiance) ; et les écarts avec le doc de conception.

## Règles fixes du projet (toujours valables)
Monde fictif (aucun vrai nom de club/joueur/compétition, aucun visage réel) ; aucune vérité affichée ; pas de marque ni de police ni d'icône de Football Manager ; polices/icônes/images à licence libre vérifiées par business-droits ; jeu solo PC payant. NB : ce brief interdit les « fausses photos » ; la décision de Raphaël du 15/12 « vraies photos, portraits sobres » (v3-v4) est donc à signaler comme tension, pas à appliquer en douce.

## Changement du 2026-12-15, 18 h 42 (Raphaël) — contrainte n°2 modifiée
Images 3D PRÉCALCULÉES autorisées pour la couche LIEU : lieux modélisés (Blender en ligne de commande + script Python, déjà installé : paquet `bpy` 5.3.1 dans /tmp/bv, CPU 4 cœurs, pas de GPU, donc Cycles basse échantillonnage + débruitage), rendus en images fixes, une version par moment de la journée / météo / ambiance au besoin. Le jeu n'affiche QUE des images : pas de 3D temps réel, pas de caméra qui bouge, pas de moteur 3D. Interdit « fausse 3D » en CSS/SVG maintenu. UNE seule direction : si rendus 3D, TOUS les lieux, même lumière, même palette, même traitement (pas de mélange 3D/2D entre lieux). Ressources (modèles, textures, éclairages) à licence commerciale, CC0 de préférence (Poly Haven), SOURCE NOTÉE pour chacune. Fichiers sources des scènes + script de rendu gardés dans le dépôt pour refaire les images. Couche LIEU remplaçable par règle de nommage ou fichier de config, sans toucher OBJET DE TRAVAIL ni SYSTÈME. Audit anti-IA sur les rendus aussi : rendu « scène 3D générique » (formes trop simples, lumière plate, aucun détail d'usage) = rejeté, retour à la 2D pour ce lieu, dit dans le compte rendu. À appliquer à partir de maintenant, sans refaire ce qui est fait.
Accès vérifiés : api.polyhaven.com et dl.polyhaven.org répondent depuis le conteneur.
