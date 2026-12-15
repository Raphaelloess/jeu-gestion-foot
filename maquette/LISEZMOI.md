# Maquette navigable v5 : « On se déplace dans le club »

Club fictif : US Valbrune (Armorie). Mardi 15 décembre 2026. Aucune règle de jeu dans cette maquette : elle montre des écrans, pas un moteur.

## Ouvrir

Double-cliquer sur `maquette/index.html` (Chromium, Chrome, Edge ou Firefox récents). Aucun serveur, aucune installation, aucun réseau.

## Que voir, en 3 minutes
1. Le bureau (Messages) : « Décider (2) » en haut à droite. Cliquer un message, puis « Déléguer la composition ».
2. Cliquer « Valcourt » (souligné) dans une lettre : la fiche se pose sur le bureau. Échap pour fermer.
3. Touche 2 : l'effectif (vestiaire). Cliquer l'en-tête « Âge » pour trier. Sélectionner Valcourt, « Repos à la prochaine séance ».
4. Touche 4 : l'entraînement. Cliquer un créneau (mercredi matin) pour le modifier ; cliquer un nom de groupe puis C, G, A ou S.
5. Bouton « Ambiance ▾ » (bas gauche, démonstration, fermé par défaut) : pluie, victoire, nuit (vraiment sombre, lampadaire), animations.
6. Touche 5 : le recrutement (seul écran avec un prix). Trier par « Connaissance ».
7. « Continuer » plusieurs fois : après-midi, lendemain… jusqu'à samedi : « Aller au vestiaire » (causerie), puis « Aller sur la pelouse » (match 2D sur la tablette). Raccourci : Ambiance ▾ > « Samedi 19 ».

## Clavier
| Touche | Effet |
|---|---|
| Espace | Continuer (hors champ de saisie et hors bouton) |
| 1 à 6 | Messages, Effectif, Tactique, Entraînement, Recrutement, Match (Match seulement la veille et le jour du match) |
| P | Plan du club |
| Échap | Ferme fiche, plan, menu, éditeur ; sinon retour au lieu précédent |
| J / K | Message suivant / précédent. R répondre, A archiver, D dossier lié |
| ↑ ↓ (Origine, Fin) | Ligne précédente / suivante dans un tableau ; Entrée ouvre la fiche |
| Entrée sur un en-tête | Trie (croissant, décroissant, ordre d'origine) ; Maj + Entrée : tri secondaire |
| Flèches dans la planchette | Se déplacent de créneau en créneau |
| C, G, A, S | Entraînement, nom de joueur sélectionné : groupe complet, gardiens, allégé, soins (la spec disait « A/G/L/S » sans dire lequel était quoi : choix à valider) |
| Alt + A | Animations du décor activées / désactivées |
| Tab, Maj + Tab | Focus, anneau visible de 3 px |

Les animations (pluie, vapeur, drapeau, silhouettes, parallaxe) se coupent par « Ambiance ▾ > Animations » ou Alt + A, et sont coupées d'office si le système demande `prefers-reduced-motion`.

## Organisation
```
index.html              scripts classiques, espace de noms global JG (marche en file://)
donnees/                TOUTES les données : club, staff, joueurs (une seule source), messages, calendrier,
                        meteo, entrainement, recrutement, causerie-match, lieux (config des décors)
composants/             système (barre, plan, ambiance), nav (transitions), fiche, tableau, signature, portrait...
ecrans/                 un fichier par écran (messages, entrainement, effectif, recrutement, causerie, banc, carton)
lieux/                  un module par décor 2D : bureau, terrain, vestiaire, cellule, banc, generique
styles/                 variables, systeme, lieux, objets, ecrans
polices/                polices et licences
outils/                 verifier.js (parcours complet), coherence.js (données)
captures/               captures 1920x1080
```
Trois couches par écran : LIEU (`#lieu`, décor) / OBJET (`#objet`, papier, planchette, tablette) / SYSTÈME (barre de 48 px).

### Remplacer les données
Modifier un fichier de `donnees/` : tous les écrans suivent. Exemple : changer le contrat de Valcourt dans `donnees/joueurs.js` le change dans Effectif, fiche rapide, fiche joueur. `node maquette/outils/coherence.js` le contrôle.

### Remplacer un décor 2D par des images
`donnees/lieux.js` : `mode: "svg"` (défaut). Passer à `mode: "images"` : le jeu cherche `lieux/<lieu>__<moment>__<meteo>__<ambiance>.jpg` (ex. `lieux/bureau__matin__couvert__defaite.jpg`, règle de `conception/maquettes-ecrans/v5/direction-rendus-3d.md` §4). Image absente = repli sur le décor SVG, sans erreur. Les couches OBJET et SYSTÈME ne sont pas touchées. Pour un nouveau décor : créer `lieux/<module>.js` (fonction `fabriquer(etat)` qui renvoie 3 plans SVG), l'ajouter à `decors` et à `ecranVersDecor`.

## Vérifier
- `node maquette/outils/verifier.js` : 3 tailles (1920x1080, 1366x768, 2560x1440), toutes les interactions, erreurs console, polices < 14 px, durée des transitions. Attendu : « TOUT PASSE » et « Erreurs console par taille : 0, 0, 0 ». Contrôle aussi : contraste des textes (Effectif), au moins 12 joueurs suivis, bord de terrain visible sur 35 % de l'image, nuit réellement plus sombre que la pluie, aucun texte de développement. Option `--captures` (régénère `captures/`), `--taille=1366x768`. Nécessite Playwright et Chromium.
- `node maquette/outils/coherence.js` : « 0 écart(s) ».

## Sources et licences
| Ressource | Source | Licence |
|---|---|---|
| Barlow Condensed (500, 600, 700) | fonts.gstatic.com, serveur Google Fonts, fichiers TTF non modifiés (`polices/BarlowCondensed-*.ttf`) ; auteurs : The Barlow Project Authors (jpt) | SIL OFL 1.1 : `polices/OFL-barlow.txt` |
| Source Sans 3 (400, 500, 600, 700) | idem ; Copyright 2010-2020 Adobe, nom réservé « Source » : aucun fichier modifié, converti ni sous-ensemble | SIL OFL 1.1 : `polices/OFL-sourcesans3.txt` |
| Caveat (500, 700) | idem ; The Caveat Project Authors | SIL OFL 1.1 : `polices/OFL-caveat.txt` |
| Textes de licence | github.com/google/fonts (dossier `ofl/`) | |
| Icônes, écusson, silhouettes, décors, textures | tracés à la main pour le projet, générés par code (grain par canvas à graine fixe, trame par motif SVG) | création du projet, aucune image tierce |

Les polices sont des TTF (le serveur n'a pas servi de WOFF2 complets, seulement des sous-ensembles par plage Unicode, que la consigne interdit d'utiliser). À faire valider par business-droits (conversion WOFF2 sans sous-ensemble, voir plus bas).

## Limites connues
- Le match 2D est un script de démonstration (aucun moteur), marqué « simulation fictive » dans la tablette ; le but de la 41e est écrit d'avance.
- Plus aucun niveau « Chiffres » : seulement Mots et Fourchettes (fiche, Effectif, rapport Velasco). Les fourchettes (« entre 12 et 14 ») restent des plages numériques : À VALIDER PAR RAPHAËL.
- Tactique, Actualités, Calendrier, Transferts, Finances, Infos club, Centre médical : cartons « pas encore dessiné ».
- Détail des attributs seulement pour Valcourt, Chauvet (mots) et le rapport Velasco ; autres fiches : « Détail non rédigé dans cette maquette ».
