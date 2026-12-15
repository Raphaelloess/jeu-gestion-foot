# Maquette navigable v7 : interface de gestion sombre, fonds plats

Club fictif : US Valbrune (Armorie). Mardi 15 décembre 2026. Aucune règle de jeu dans cette maquette : elle montre des écrans, pas un moteur.
La v7 remplace les décors 3D de la v6 par des fonds plats et adopte une disposition d'application de gestion dense : barre latérale à pictogrammes, barre haute (flèches, écusson, champ de recherche qui porte le titre de l'écran, hamburger, date, gros bouton Continuer), sous-onglets soulignés, panneaux à bandeau de titre en petites capitales avec chevron, tableaux denses zébrés, cellules colorées.
Références : `conception/maquettes-ecrans/v6/` (`decisions-raphael.md`, `direction-menus.md`, `structure-menus.md`).

## Ouvrir
Double-cliquer sur `maquette/index.html` (Chromium, Chrome, Edge ou Firefox récents). Aucun serveur, aucune installation, aucun réseau.

## Que voir, en 3 minutes
1. On arrive sur **Accueil** : prochain match, nouvelles de l'équipe, rencontres, classement, forme, santé, boîte de réception, entraînement du jour.
2. Hamburger (barre haute) : choisir un des 4 clubs d'essai ; barre latérale, bandeaux, accent et bouton Continuer changent de couleur. Le fond de page reste un aplat gris neutre, comme sur les captures.
3. Touche 3 : Effectif. Cliquer l'en-tête « Âge » pour trier, cliquer un nom : fiche joueur (Échap ferme). Les attributs y sont des **mots dans des cellules colorées** (faible, limité, correct, bon, très bon, excellent), jamais un chiffre de 1 à 20.
4. Touche 4 : Tactique (terrain avec le onze, style et consignes en mots, liste des joueurs). Touche 7 : Infos du club. Touche 5 : Entraînement. Touche 6 : Recrutement (seul écran avec un prix : la négociation). Touche 2 : Boîte de réception.
5. « Continuer » plusieurs fois jusqu'à samedi : causerie d'avant-match, puis « Aller sur la pelouse » (match 2D de démonstration). Raccourci : hamburger > « Samedi 19 ».
Les autres entrées de la barre (Planificateur, Dynamique, Centre de données, Staff, Centre médical, Calendrier, Compétitions, Transferts, Vision du club, Finances, Centre de développement) sont des cartons honnêtes : « Cet écran arrive plus tard ».

## Clavier
| Touche | Effet |
|---|---|
| Espace | Continuer (hors champ de saisie et hors bouton) |
| 1 à 8 | Accueil, Boîte de réception, Effectif, Tactique, Entraînement, Recrutement, Infos du club, Match (grisé hors veille et jour du match) |
| Alt + ← / Alt + → | Écran précédent / suivant |
| Ctrl + K (ou Ctrl + F) | Recherche d'un joueur ; Entrée ouvre la fiche du premier résultat |
| Alt + 1 … 9 | Sous-onglet numéro n ; flèches ← → et Début / Fin quand un sous-onglet a le focus |
| ↑ ↓, Origine, Fin, Entrée | Ligne précédente / suivante dans un tableau ; Entrée ouvre la fiche |
| Entrée sur un en-tête | Trie (croissant, décroissant, ordre d'origine) ; Maj + Entrée : tri secondaire |
| J / K, R, A, D | Messages : suivant / précédent, répondre, archiver, dossier lié |
| C, G, A, S | Entraînement : joueur sélectionné vers groupe complet, gardiens, allégé, soins (À VALIDER PAR RAPHAËL) |
| Échap | Ferme fiche, réglages, éditeur ; sinon écran précédent |
| Tab, Maj + Tab | Focus, anneau blanc de 2 px |

## Organisation
```
index.html              scripts classiques, espace de noms global JG (marche en file://)
donnees/                TOUTES les données : club, clubs-essai (4 clubs du thème), staff, joueurs, messages, calendrier,
                        meteo, entrainement, recrutement, causerie-match, tactique (formation et consignes en mots)
composants/             theme (couleurs du club), systeme (cadre : barre latérale, barre haute, sous-onglets, Continuer),
                        icones (pictogrammes dessinés pour le projet), navigation, panneau, tableau, fiche, signature, demo, clavier, etat, app
ecrans/                 un fichier par écran : accueil, messages, effectif, tactique, infos, entrainement, recrutement, causerie, banc, carton
styles/                 variables (palette, police), cadre (cadre commun, panneaux, tableaux, cellules), ecrans
polices/                Inter (variable, woff2) et sa licence
outils/                 verifier.js (parcours complet), coherence.js (données), assembler.py (un seul fichier HTML)
captures/               captures 1600x900 : v7-*.png
```
Aucune image dans la maquette : tout est dessiné en SVG ou en CSS.

### Thème d'équipe
`composants/theme.js` reçoit la couleur principale P et la secondaire S d'un club (`donnees/clubs-essai.js`) et écrit les variables `--c-*` : barre latérale, barre haute, bandeaux, accent (titres de panneau, soulignements), bouton Continuer, sélection.  Pour ajouter un club, ajouter une ligne à `clubs-essai.js`.

### Palette
Couleurs relevées au pixel sur les 8 captures de référence de Raphaël (`conception/maquettes-ecrans/v6/references-fm24/`), à sa demande du 2026-12-15 (« l'impression d'un FM modifié »). **Usage interne** : cette maquette n'est pas un livrable public ; aucun logo ni nom d'un autre jeu. Détail et valeurs dans l'en-tête de `styles/variables.css` : fonds gris neutres, zébrure, titres de panneau et onglet actif dorés (#CFB739), cellules vertes et bleues, rouge d'alerte. Comme sur les captures, la barre latérale, la barre haute, le bandeau et la ligne de menu choisie sont teintés de la couleur du club, et le bouton Continuer garde cette couleur vive (rouge, jaune, bleu ou vert selon le club d'essai). Deux gris de texte ont été éclaircis pour tenir le contraste AA ; le rouge du bouton rouge est relevé de #D01C2E à #D72734 pour rester à 3:1 sur la barre haute.

### Remplacer les données
Modifier un fichier de `donnees/` : tous les écrans suivent. `node maquette/outils/coherence.js` le contrôle.

## Vérifier
- `node maquette/outils/verifier.js` : 3 tailles (1600x900, 1366x768, 1920x1080). Attendu : « TOUT PASSE » et « Erreurs console par taille : 0, 0, 0 ». Il contrôle : parcours de tous les écrans et sous-onglets, clavier, recherche, 4 clubs d'essai (contrastes du thème puis du texte réel de 7 écrans), aucun texte sous 14 px, aucun angle arrondi, aucun flou, aucune image, une seule police (Inter), aucun émoji, aucune note globale ni valeur marchande ni étoile, aucun réseau. Option `--captures` : régénère `captures/v7-*.png` (1600x900). Nécessite Playwright et Chromium.
- `node maquette/outils/coherence.js` : « 0 écart(s) ».

## Limites connues
- Le match 2D est un script de démonstration (aucun moteur), marqué « simulation fictive » ; le but de la 41e est écrit d'avance.
- Niveaux d'information : seulement Mots et Fourchettes (« entre bon et très bon » : plages en mots, À VALIDER PAR RAPHAËL). La fraîcheur d'un rapport n'existe que pour les joueurs suivis par le recrutement (« rapport P.D., 4 vues »).
- Tactique : formation, mentalité et consignes sont des textes de démonstration ; seul le sous-onglet « Vue d'ensemble » est dessiné.
- Infos du club : sous-onglets Général, Actualités, Installations, Affiliés, Historique annoncés en grisé. Classement : 9 équipes seulement (les données n'en ont pas plus), sans journées jouées ni différence de buts.
- Détail des attributs seulement pour Valcourt, Chauvet (mots) et le rapport Velasco ; autres fiches : « Détail pas encore rédigé ».
- Petite fenêtre (1366x768) : la barre latérale garde ses 236 px et ses libellés ; la grille garde 12 colonnes.

## Sources et licences
| Ressource | Source | Licence |
|---|---|---|
| Inter 4.0 (`polices/InterVariable.woff2`, fichier non modifié) | github.com/rsms/inter, version 4.0 (release `Inter-4.0.zip`, dossier `web/`) ; © The Inter Project Authors | SIL OFL 1.1 : `polices/OFL-inter.txt` (copie du `LICENSE.txt` de la release). À faire vérifier par business-droits. |
| Écusson générique, pastilles d'état, flèches, pictogrammes de la barre latérale | tracés par code pour le projet | création du projet |

Aucune icône, aucun logo, aucune police ni couleur reprise d'un autre jeu : la palette (`styles/variables.css`) et les pictogrammes de la barre latérale (`composants/icones.js`) sont originaux.

## Limites connues
- Le match 2D est un script de démonstration (aucun moteur), marqué « simulation fictive » ; le but de la 41e est écrit d'avance.
- Niveaux d'information : seulement Mots et Fourchettes (« entre 12 et 14 » : plages numériques, À VALIDER PAR RAPHAËL).
- Tactique, Centre médical, Calendrier, Transferts, Club, Finances : cartons « pas encore dessiné » (sous-onglets prévus en grisé). Recherche : joueurs seulement (pas le staff, ni les messages, ni les clubs).
- Effectif, sous-onglet « Statistiques de saison » : seul le dernier match existe dans les données, la maquette le dit.
- Recrutement, sous-onglet Recherche : filtres pas encore disponibles ; Banc, sous-onglet Statistiques : pas encore dessiné.
- Détail des attributs seulement pour Valcourt, Chauvet (mots) et le rapport Velasco ; autres fiches : « Détail pas encore rédigé ».
- Petite fenêtre (1366x768) : le menu se rétrécit mais garde ses libellés (pas de version à initiales) ; la grille garde 12 colonnes.
- Pas encore fait : marque « ancienne » sur une information de plus de 60 jours, glisser-déposer des groupes (touches C G A S seulement), icônes du menu, infobulle verbale des jauges (aucune jauge dans la maquette).
- L'animation du décor (pluie, silhouettes, parallaxe) de la v5 est supprimée avec les décors dessinés.

## À VALIDER PAR RAPHAËL
1. Inter comme police unique.
2. Palette relevée sur les captures de référence de Raphaël (décision du 2026-12-15), usage interne seulement : à ne pas livrer telle quelle dans le jeu public.
3. « Match » grisé dans la barre latérale hors veille et jour de match (au lieu de caché).
4. Touches 1 à 8 (Accueil, Boîte, Effectif, Tactique, Entraînement, Recrutement, Infos du club, Match).
5. Textes de démonstration de la tactique (style « Jeu direct maîtrisé », mentalité « Positive », consignes) : à remplacer par le vocabulaire du chapitre tactique quand il sera figé.
6. Couleurs de US Valbrune : grenat et crème.
