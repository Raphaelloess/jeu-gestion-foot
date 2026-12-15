# Maquette navigable v6 : menus façon Football Manager 24

Club fictif : US Valbrune (Armorie). Mardi 15 décembre 2026. Aucune règle de jeu dans cette maquette : elle montre des écrans, pas un moteur.
La v6 remplace l'habillage « papier » de la v5 par des menus sombres : menu vertical à gauche, barre supérieure, sous-onglets, panneaux carrés semi-transparents devant le décor 3D plein écran. Retouche du 15 déc. : fiche joueur en fenêtre opaque, mode « Fourchettes » en mots (jamais de chiffre), effectif avec terrain de tout le groupe et colonnes pied, minutes, disponibilité, recrutement avec un seul panneau « Contrat et négociation », bouton Continuer en texte + flèche pleine, décor éclairci.
Références : `conception/maquettes-ecrans/v6/` (`decisions-raphael.md`, `direction-menus.md`, `structure-menus.md`).

## Ouvrir
Double-cliquer sur `maquette/index.html` (Chromium, Chrome, Edge ou Firefox récents). Aucun serveur, aucune installation, aucun réseau.

## Que voir, en 3 minutes
1. Messages : cliquer une ligne, le message se lit à côté. « Décisions (2) » en sous-onglet. Cliquer « Valcourt est à ménager… » (première réponse), puis traiter la seconde décision : le gros bouton en haut à droite passe de « Décider (2) » à « Continuer ».
2. Bouton « Réglages et démonstration » (bas du menu) : choisir un des 4 clubs d'essai, la barre latérale, les titres de panneaux, l'onglet actif et le bouton Continuer changent de couleur. Régler la **transparence des panneaux** (curseur 70 à 95 %, 82 % par défaut) : le décor 3D se voit plus ou moins. Maintenir la touche **V** : seuls le menu, la barre et le décor restent.
3. Touche 2 : Effectif. Cliquer l'en-tête « Âge » pour trier, cliquer un joueur : sa fiche rapide s'affiche à droite. Les 6 sous-onglets changent les colonnes, pas la page. Cliquer un nom : la fiche en fenêtre (Échap ferme).
4. Touche 4 : Entraînement. Cliquer un créneau pour le modifier ; sous-onglet Groupes : cliquer un nom puis C, G, A ou S.
5. Touche 5 : Recrutement (seul écran avec un prix : la négociation). Touche 3 : Tactique, un écran « pas encore dessiné » avec ses sous-onglets déjà annoncés.
6. « Continuer » plusieurs fois jusqu'à samedi : causerie d'avant-match, puis « Aller sur la pelouse » (match 2D de démonstration, remplacements, mi-temps). Raccourci : Réglages > « Samedi 19 ».

## Clavier
| Touche | Effet |
|---|---|
| Espace | Continuer (hors champ de saisie et hors bouton) |
| 1 à 6 | Messages, Effectif, Tactique, Entraînement, Recrutement, Match (Match grisé hors veille et jour du match) |
| Alt + ← / Alt + → | Écran précédent / suivant (flèches de la barre) |
| Ctrl + K (ou Ctrl + F) | Recherche d'un joueur ; Entrée ouvre la fiche du premier résultat |
| Alt + 1 … 9 (Ctrl + Tab : sous-onglet suivant, non vérifié, le navigateur peut le garder) | Sous-onglet numéro n ; flèches ← → et Début / Fin quand un sous-onglet a le focus |
| ↑ ↓, Origine, Fin, Entrée | Ligne précédente / suivante dans un tableau ; Entrée ouvre la fiche |
| Entrée sur un en-tête | Trie (croissant, décroissant, ordre d'origine) ; Maj + Entrée : tri secondaire |
| J / K, R, A, D | Messages : suivant / précédent, répondre, archiver, dossier lié |
| C, G, A, S | Entraînement : joueur sélectionné vers groupe complet, gardiens, allégé, soins (À VALIDER PAR RAPHAËL) |
| V (maintenue) | « Voir le décor » : masque les panneaux (À VALIDER PAR RAPHAËL : la direction proposait Espace ou D, déjà pris) |
| Échap | Ferme fiche, réglages, éditeur ; sinon écran précédent |
| Tab, Maj + Tab | Focus, anneau blanc de 2 px |

## Organisation
```
index.html              scripts classiques, espace de noms global JG (marche en file://)
donnees/                TOUTES les données : club, clubs-essai (4 clubs du thème), staff, joueurs, messages, calendrier,
                        meteo, entrainement, recrutement, causerie-match, lieux (quel décor pour quel écran)
composants/             theme (couleurs du club, transparence), systeme (cadre : menu, barre, sous-onglets, Continuer),
                        navigation (menu, historique), panneau (panneaux et grille de 12 colonnes), tableau, fiche (fenêtre),
                        signature (avis signés, pastilles d'état), lieu (décor 3D), demo (réglages), clavier, etat, app
ecrans/                 un fichier par écran : messages, effectif, entrainement, recrutement, causerie, banc, carton
lieux/images/           rendus 3D précalculés (jpg)
styles/                 variables (jetons, police), cadre (cadre commun, panneaux, composants), ecrans, lieux (décor)
polices/                Inter (variable, woff2) et sa licence
outils/                 verifier.js (parcours complet), coherence.js (données), assembler.py (un seul fichier HTML)
captures/               captures 1600x900 : v6-*.png
```
Chaque écran construit ses panneaux une fois (`JG.panneau`), puis chaque sous-onglet choisit lesquels s'affichent et sur combien de colonnes (`JG.grille`). Les écrans ne calculent rien : ils lisent `donnees/` et `JG.etat`.

### Thème d'équipe
`composants/theme.js` reçoit la couleur principale P et la secondaire S d'un club (`donnees/clubs-essai.js`) et écrit les variables `--c-*` (règles A à G de `direction-menus.md`) : barre latérale, barre haute, bandeaux de panneau, accent (texte, soulignement, filets), bouton Continuer, sélection. Le texte reste clair sur fond sombre. Contrastes mesurés sur le pire cas : panneau à 70 % d'opacité sur un décor gris clair. Pour ajouter un club, ajouter une ligne à `clubs-essai.js` : tout le reste suit.

### Remplacer les données
Modifier un fichier de `donnees/` : tous les écrans suivent. Exemple : changer le contrat de Valcourt dans `donnees/joueurs.js` le change dans Effectif (sous-onglet Contrats), fiche rapide, fiche joueur. `node maquette/outils/coherence.js` le contrôle.

### Changer le décor d'un écran
`donnees/lieux.js`, section `ecranVersDecor` : une ligne par écran. Les images sont nommées `lieux/images/<lieu>__<moment>__<meteo>__<ambiance>.jpg` ; si l'image exacte manque, le jeu prend la plus proche du même lieu (liste dans `donnees/lieux-images.js`, régénérée par `outils/manifeste-images.py`). Tactique, Calendrier, Transferts, Club, Finances empruntent le décor du bureau, le Centre médical celui du vestiaire, faute de rendu propre : à faire produire.

## Vérifier
- `node maquette/outils/verifier.js` : 3 tailles (1600x900, 1366x768, 1920x1080). Attendu : « TOUT PASSE » et « Erreurs console par taille : 0, 0, 0 ». Il contrôle : parcours de tous les écrans et sous-onglets, clavier, recherche, curseur de transparence, 4 clubs d'essai (contrastes du thème puis du texte réel de 4 écrans à 70 % d'opacité), aucun texte sous 14 px, aucun angle arrondi, aucun dégradé ni flou, une seule police (Inter), aucun émoji, aucune note globale ni valeur marchande ni étoile, aucun réseau. Option `--captures` : régénère `captures/v6-*.png` (1600x900). Nécessite Playwright et Chromium.
- `node maquette/outils/coherence.js` : « 0 écart(s) ».

## Sources et licences
| Ressource | Source | Licence |
|---|---|---|
| Inter 4.0 (`polices/InterVariable.woff2`, fichier non modifié) | github.com/rsms/inter, version 4.0 (release `Inter-4.0.zip`, dossier `web/`) ; © The Inter Project Authors | SIL OFL 1.1 : `polices/OFL-inter.txt` (copie du `LICENSE.txt` de la release). À faire vérifier par business-droits. |
| Écusson générique, pastilles d'état, flèches, curseur | tracés par code pour le projet | création du projet |
| Rendus 3D (`lieux/images/`) | produits par la Direction artistique | création du projet |

Aucune icône, aucun logo, aucune police ni couleur exacte de Football Manager. Les polices de la v5 (Barlow Condensed, Source Sans 3, Caveat) ont été supprimées.

## Limites connues
- Le match 2D est un script de démonstration (aucun moteur), marqué « simulation fictive » ; le but de la 41e est écrit d'avance.
- Niveaux d'information : seulement Mots et Fourchettes (« entre 12 et 14 » : plages numériques, À VALIDER PAR RAPHAËL).
- Tactique, Centre médical, Calendrier, Transferts, Club, Finances : cartons « pas encore dessiné » (sous-onglets prévus en grisé). Recherche : joueurs seulement (pas le staff, ni les messages, ni les clubs).
- Effectif, sous-onglet « Statistiques de saison » : seul le dernier match existe dans les données, la maquette le dit.
- Recrutement, sous-onglet Recherche : filtres pas encore disponibles ; Banc, sous-onglet Statistiques : pas encore dessiné.
- Détail des attributs seulement pour Valcourt, Chauvet (mots) et le rapport Velasco ; autres fiches : « Détail pas encore rédigé ».
- Petite fenêtre (1366x768) : le menu se rétrécit à 188 px mais garde ses libellés (pas de version à initiales) ; la grille garde 12 colonnes.
- Pas encore fait : marque « ancienne » sur une information de plus de 60 jours, glisser-déposer des groupes (touches C G A S seulement), icônes du menu, infobulle verbale des jauges (aucune jauge dans la maquette).
- L'animation du décor (pluie, silhouettes, parallaxe) de la v5 est supprimée avec les décors dessinés.

## À VALIDER PAR RAPHAËL
1. Inter comme police unique (moins géométrique que celle de FM24, plus dense et lisible).
2. Plage du curseur de transparence : 70 à 95 %, défaut 82 %.
3. Touche V pour « voir le décor » (panneaux masqués tant qu'elle est tenue).
4. « Match » grisé dans le menu hors veille et jour de match (au lieu de caché).
5. Sous-onglets sans menu déroulant (un clic de moins que FM24).
6. Couleurs de US Valbrune : grenat et crème (la v5 disait grenat et or).
