# Style relevé sur les écrans de référence de Raphaël (21 déc. 2026)

Base : ref-01 (Vue d'ensemble), ref-03 (Effectif), ref-04 (Fiche joueur), lus en détail. Les ref-02, 05 à 09 n'ont pas été rouverts pour ce relevé : ils suivent la même identité d'après le LISEZMOI. Valeurs hex relevées à l'œil, donc approchées : à affiner à la pipette dans les images.

Format : images de 1672×941 (16:9). Pour passer à 1080p (1920×1080), multiplier les mesures en pixels par 1,15.

## 1. Palette (approchée)

| Rôle | Hex |
|---|---|
| Fond de page (noir chaud) | #0D0A0B, vers #1A0F12 en bas à gauche et en haut à droite |
| Panneau | #17100F à #1B1214, légèrement plus clair que le fond |
| Bordure de panneau (filet 1 px) | #3A2427 |
| Séparateur de ligne de tableau | #2A1C1F |
| Bordeaux principal (menu actif, ligne sélectionnée, onglet actif) | #6B1C28, bord plus vif #8E2433 |
| Bouton « Continuer » | #A01E2E, texte blanc |
| Texte principal | #EDE7E5 |
| Texte secondaire (rôle, date, en-têtes de colonnes) | #A89B9D |
| Vert (V, apte, point fort) | #5DAA3A |
| Jaune-ambre (N, case « Espoir », poste secondaire) | #E3B33C |
| Orange (points à améliorer, indisponibles) | #E8863A |
| Rouge (D, pastille de messages non lus, alerte) | #D6403F |

## 2. Titres (empattement)

- Titre d'écran (« Effectif », « Vue d'ensemble ») : empattement gras de type transitionnel, ~44 px dans l'image, soit ~50 px à 1080p. Blanc cassé, collé en haut à gauche de la zone de contenu.
- Titre de fiche (« 17. António Silva ») : même famille, ~38 px (≈44 px).
- Titre de panneau (« Classement », « Prochains matchs ») : même famille, semi-gras, ~20 px (≈23 px).
- Nom du club en barre haute et noms d'équipes du bloc « Prochain match » : majuscules, empattement, espacement de lettres légèrement élargi.
- Majuscules aussi pour « PROCHAIN MATCH » (sans empattement, espacé).

## 3. Texte (sans empattement)

- Menu gauche : ~17 px (≈19 px).
- Corps de tableau et listes : ~15 px (≈17 px).
- En-têtes de colonnes : ~13 px (≈15 px), couleur secondaire.
- Sous-onglets : ~17 px (≈19 px) ; actif blanc + filet bordeaux de 3 px dessous.
- Chiffres : alignés à droite, chiffres tabulaires.
- Plancher à imposer : **14 px à 1080p**. Les références descendent plus bas à certains endroits (« 8 matchs » du parcours, « (1,75 / match) », sous-titres de dates) : à remonter à 14 px minimum.

## 4. Structure de page

- Barre haute (~70 px, filet bas) : écusson + « FC VALMONT » / « Saison 2026/27 » ; flèches précédent/suivant ; recherche large (~550 px, bord arrondi 4 px) ; icônes messages (pastille rouge de compteur), staff/contacts, aide, réglages ; filet vertical ; date et moment de la journée ; bouton rouge « CONTINUER » avec chevrons.
- Menu gauche (~245 px, fond un peu plus sombre, filet droit) : icône + libellé. Élément actif : bande bordeaux pleine largeur. Séparateurs fins entre groupes : (Vue d'ensemble, Boîte de réception, Effectif, Dynamique, Tactique, Entraînement, Staff), (Recrutement, Transferts), (Calendrier, Compétitions, Statistiques, Club). Compteur rouge rond à droite de la Boîte de réception. Silhouette de stade en bas du menu.
- Titre d'écran sous la barre, puis sous-onglets sur une ligne, filet gris sous les onglets.
- Zone de contenu : marge ~20 px autour, espace entre panneaux ~12 px, grille de panneaux de largeurs libres (2 à 3 colonnes), le panneau principal en haut à gauche.
- Écran 04 : bandeau de fiche pleine largeur (numéro géant en filigrane, portrait détouré, 4 colonnes d'infos), puis 3 panneaux, puis 5 panneaux d'une même hauteur.

## 5. Composants

- Panneau : fond #17100F, bordure 1 px, coins arrondis 4 à 6 px, titre en empattement en haut à gauche avec filet fin sous le titre. Pas d'ombre marquée.
- Tableau : lignes ~34 px, séparateur fin, en-têtes secondaires avec flèches de tri, ligne sélectionnée = fond bordeaux #4A1822 avec bord bordeaux plus vif, ligne survolée un cran plus clair que le panneau. Drapeau rond-rectangle (~22 px) pour les nationalités, écussons 22 px pour les clubs.
- Pastilles de forme V/N/D : carrés arrondis de ~42 px (≈48 px), lettre blanche centrée en gras ; vert / ambre / rouge ci-dessus. Écran 04 : version plus petite avec symbole (+, point) à la place de la lettre. **Le sens ne doit pas reposer sur la couleur seule : garder la lettre.**
- Cases à cocher : carré arrondi 20 px ; cochée = remplie verte avec coche blanche ; vide = contour gris (objectifs du conseil, lignes de tableau).
- Boutons : « Continuer » plein rouge ; boutons secondaires = fond de panneau + bordure 1 px (Actions avec chevron, chevrons < >, liste, loupe) ; listes déroulantes de filtres idem avec chevron.
- Onglets filtres dans un panneau (Tous / Staff / Recrutement) : pastille arrondie, active remplie bordeaux, inactives contour gris.
- Boutons radio : cercle 16 px, choisi = rempli ambre avec symbole.
- Points forts / à améliorer : pastille ronde verte « + » / orange « – » avec libellé.
- Citations de staff : portrait rond 44 px, nom en gras, fonction en secondaire, date alignée à droite, texte entre guillemets français.
- Mini-terrain : traits fins gris, points colorés pour les postes (principal jaune cerclé, secondaires verts).
- Barres : aucune jauge de moral ni barre de valeur ; le seul remplissage visible est la ligne bordeaux sous l'onglet actif. Ne pas introduire de barres de niveau.

## 6. Fond

- Dégradé sombre quasi noir (#0D0A0B) avec voile bordeaux en haut à droite et en bas à gauche (vignette radiale, ~15 % d'opacité, #5A1520).
- Silhouette de stade nocturne bordeaux dans le bas du menu gauche (fondu vers le noir).
- Bloc « Prochain match » : photo de tribune assombrie, voile bordeaux à gauche, écussons en grand.

## 7. Polices libres proposées (OFL, usage commercial permis)

- **Titres : Playfair Display** (SemiBold/Bold). Même famille d'empattement transitionnel à fort contraste. Pas identique : les formes de la référence sont un peu plus larges et moins contrastées. Alternative proche : Libre Caslon Text Bold ou Lora Bold.
- **Texte : Inter** (Regular/Medium/SemiBold, chiffres tabulaires). La référence ressemble à un sans humaniste de type Segoe UI. Inter est très proche en lecture, un peu plus large. Pas identique. Alternative plus étroite : Source Sans 3.
- Les deux restent à faire vérifier par `business-droits` avant intégration (je n'ai pas vérifié les fichiers de licence).

## 8. Points à traiter au moment de reproduire (contenu, pas style)

Les références montrent des éléments contraires aux règles du jeu, à ne pas reproduire :
- vrais noms (clubs, compétitions, « Ligue 1/2 », « Amiens SC ») : remplacer par des noms fictifs ; portraits et drapeaux réels aussi (drapeaux : nations fictives).
- ref-04 : « Potentiel important » dans l'appréciation : garder uniquement des jugements en mots signés d'un membre du staff, sans « potentiel » ni note ; salaire et contrat sont des faits du jeu, donc possibles. Ref-03 : colonne « Remarques (staff) » avec « Très haut potentiel. Déjà fiable. » : reformuler en jugement signé, nuancé. L'icône ronde devant chaque nom (état/rôle) est à définir dans le contenu.
- Statistiques de saison (ref-04) : seuls les faits comptés (matchs, buts, minutes), pas de pourcentage présenté comme une note.
- Ecrans 08 et 09 : barre de navigation en haut au lieu du menu gauche. Raphaël a décidé « menus à gauche » : appliquer le menu gauche partout.
