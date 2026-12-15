# Direction visuelle v4 : « le programme du club »

Repart de zéro pour l'allure. Garde du brief : repère FM24 (menu à gauche, barre haute, « Continuer » en haut à droite, tableaux denses, sombre), grenat `#8E1B2E` et or `#F2C14E`, Archivo, Source Serif 4 italique pour le staff, aucune vérité affichée. Les contrastes sont calculés à la main (formule WCAG), à recontrôler dans un vérificateur en ligne. Je n'ai pas d'outil pour lancer le skill : je m'appuie sur `recherches-skill.md` et je liste mes demandes en fin de rapport.

## 1. Le parti pris

L'écran est une **page imprimée sombre**, comme le programme d'un match de D2 : aplats francs, filets fins, angles presque droits, du blanc, des photos légendées. Il n'y a ni verre, ni transparence, ni ombre, ni lueur, ni dégradé de fond. La v2 teintait tout du même dégradé, avec des panneaux translucides tous pareils (signes « IA » 5 et 8 de `typographie-humaine.md`).

Trois adjectifs, et ce que chacun interdit :
- **Imprimé** : interdit transparence, ombre, lueur, coins ronds (rayon 2 px partout).
- **Parlé** : interdit l'étiquette sans auteur. Tout jugement est une phrase signée.
- **Posé** : interdit le deuxième héros et l'animation décorative. Un seul point focal par écran.

*Skill, requête « dark sports management game dashboard » (style).* Retenu de `dark-mode-oled` : texte principal ≥ 7:1, focus visible, mouvement réduit, aucun fond blanc. Écarté : noir pur `#000`, accents néon, `text-shadow` lumineux (la matière est imprimée, pas lumineuse), bleu nuit. Retenu de `data-dense-dashboard` : survol de ligne et infobulles. Écarté : données en bleu/vert/rouge et fond gris clair (couleur seule, thème clair).

## 2. Couleurs (Valbrune ; mêmes plafonds de luminance que `charte-v2.md` §1 pour les autres clubs)

Les surfaces se distinguent par leur **clarté**, pas par des bords. Le grenat vif ne couvre qu'**un seul aplat par écran** : le bandeau du héros.

| Rôle | Hex | L | Contraste du texte principal |
|---|---|---|---|
| Fond de page | `#140A0E` | 0,004 | 16,7:1 |
| Menu latéral | `#0D0608` | 0,002 | 17,5:1 |
| Surface (tableau, zone de contenu) | `#1D0F14` | 0,0065 | 15,9:1 |
| Survol de ligne | `#2B141C` | 0,011 | 14,2:1 |
| Ligne sélectionnée | `#4A1522` | 0,021 | 12,7:1 |
| Barre du haut | `#3A111A` | 0,014 | 14,2:1 |
| Bandeau du héros (grenat vif) | `#8E1B2E` | 0,067 | 8,4:1 |
| Texte principal | `#F3EDE8` | 0,854 | |
| Texte secondaire | `#B9A9AB` | 0,416 | 8,6:1 sur page, 8,2:1 sur surface |
| Filet (décoratif) | `#3A2229` | | |
| Bord de champ (fonctionnel) | `#8A7479` | 0,193 | 4,3:1 sur surface (≥ 3:1) |
| Or | `#F2C14E` | 0,575 | 11,6:1 sur page, 8,8:1 sur sélection |

**L'or ne sert que trois fois** : (1) la barre de 4 px à gauche de la sélection, (2) le filet de 2 × 28 px sous un titre de panneau, (3) le bouton « Continuer » (seule action principale de l'écran). Jamais d'or en texte courant, jamais en pastille.

Statuts, fixes, jamais dérivés du club : positif `#5FCB8A`, négatif `#FF8A80`, information `#6EB5FF` (inchangés, `charte-v2.md` §3). **Alerte changée** de `#FFB020` à `#FF9548` (L 0,432, 8,9:1 sur page) parce que l'ancienne se confondait avec l'or. Chaque statut garde son second codage par la forme et le mot.

*Skill, requête « dark burgundy gold sports palette » (color).* Rien de fiable : les deux résultats sont des thèmes clairs (fond `#FEF2F2`) et l'or y est assombri pour un fond blanc. Retenu seulement le principe : la couleur de destruction/erreur reste distincte de la couleur de marque, ce que nos statuts fixes font déjà. Les teintes viennent de Raphaël, pas du skill.

## 3. Typographie

Deux familles, toutes deux SIL OFL (confirmation par `business-droits` demandée) : **Archivo** pour tout, **Source Serif 4 italique** pour les voix humaines. Archivo est variable en largeur, ce qui donne deux voix sans changer de famille.

| Usage | Police, graisse | Taille / interligne |
|---|---|---|
| Héros (un par écran) | Archivo largeur 75 (condensé), 700, capitales | 64 / 60 |
| Titre d'écran | Archivo largeur 75, 600, capitales | 34 / 38 |
| Titre de panneau | Archivo largeur 87,5, 600, casse normale | 22 / 26 |
| Menu latéral | Archivo largeur 87,5, 600 | 17 / 20 |
| Tableau et texte courant | Archivo largeur 87,5, 400 ; noms en 600 | 15 / 22 |
| En-tête de colonne | Archivo largeur 87,5, 500, secondaire | 13 / 16 |
| Note du staff | Source Serif 4 italique 400 | 17 / 25 |
| Signature de la note | Archivo largeur 87,5, 500, secondaire | 13 / 16 |
| Bouton | Archivo largeur 75, 700, capitales, +2 % | 17 / 20 |

Minimum absolu : 13 px. Chaque niveau fait au moins 1,45 fois le suivant. Le **semi-condensé** à 15 px loge plus de colonnes dans un tableau dense, c'est la vraie raison de ce choix. Les chiffres sont tabulaires dans les colonnes (`tnum`), proportionnels pour le héros. Nombres à la française : espace insécable fine, `12 400`.

À vérifier au premier rendu : que la police chargée expose bien l'axe de largeur et les chiffres tabulaires. Sinon repli : Archivo Narrow pour le condensé.

*Skill, requête « typography condensed headings editorial serif » (typography).* Retenu du résultat « Bold Typography » : une serif italique réservée aux citations, seule voix empattée. Retenu de « Sports/Fitness » (Barlow Condensed) : condensé pour les titres, normal pour le corps. Écarté : Barlow lui-même (humeur « énergique, action », trop publicitaire pour un jeu sobre ; la brief impose Archivo), Playfair Display (luxe, trop décoratif), la pile 100 % serif et la mono des étiquettes (rendu « tech »).
*Requête « table readability sorting dense » (ux).* Retenu : séparateurs de milliers ; interligne 1,5 pour les paragraphes (la note du staff fait 25/17 = 1,47). Les lignes de tableau, à 36 px de haut pour 15 px de texte, s'écartent volontairement de la règle 1,5 : la densité prime. Le reste (tableaux sur mobile) ne s'applique pas.

## 4. Matières et composants

- **Grain** : bruit fin (SVG), 4 % d'opacité, sur le fond de page, le menu et la barre du haut seulement. Jamais sur un tableau ni sur du texte. Donne le papier sans gêner la lecture. À VALIDER.
- **Filets** : 1 px `#3A2229` entre les lignes de tableau, pas de zébrage, pas de cadre autour des blocs. Un bloc n'a un fond (surface) que s'il porte une action ou un tableau. Marges 24 et 48 px, grille de 8 px.
- **Photos** : vraies photos libres (`v2/photos-libres.md`), cadrage 3:2, coins droits, saturation à 90 %, légende et crédit en serif italique 13 px sous l'image. Portraits : option 1 de `v2/portraits-sobres.md`, cadre 4:5, 160 × 200 px, bord droit. Aucun filtre coloré.
- **Icônes** : Lucide (licence ISC), trait de 1,5 px, 18 px dans le menu, 16 px dans le texte. Jamais de caractère « ✓ ✕ ▲ » tapé. Une icône est toujours suivie d'un mot.
- **Menu latéral** (208 px) : icône + libellé ; entrée active = fond sélection `#4A1522`, barre or de 4 px, libellé en `#F3EDE8`.
- **Boutons** (rayon 2 px, hauteur 40 px) : principal = fond or, texte `#1A0C10` (11,2:1), un seul par écran ; secondaire = contour 1,5 px `#F3EDE8`, sans fond ; tertiaire = texte souligné.
- **États** : survol = fond `#2B141C` pour une ligne, or éclairci `#F7D277` pour le principal, curseur main ; appui = or `#D9A93C` ; focus clavier = anneau `#F3EDE8` de 2 px décalé de 2 px (sur toute chose cliquable) ; désactivé = texte `#7C6A6E`, ni survol ni curseur main, mot « indisponible » en infobulle ; sélectionné = barre or + gras, jamais la teinte seule (la ligne sélectionnée ne fait que 1,3:1 contre la surface).
- **Pastilles** : pleine seulement pour l'alerte (fond `#FF9548`, texte `#0D0608`, triangle « ! » + mot). Tout autre statut = icône + mot en gras ou en italique, sans cadre.
- **Mouvement** : 120 ms sur le survol, rien d'autre ; aucun effet si l'utilisateur a demandé moins de mouvement.
- **Graphiques** (Finances) : lignes distinctes par le tracé (plein, tireté, pointillé) et nommées en direct au bout de la courbe ; crème, or et gris rosé, 4 séries au plus ; remplissage à 20 % ; tableau de valeurs consultable sous le graphique.

*Skill, requêtes « focus hierarchy visual weight » (ux) et « line chart finance trend accessible » (chart).* Retenu : retour visuel au survol avec curseur ; fil d'Ariane seulement pour les écrans à trois niveaux (la fiche joueur : « Effectif / fiche ») ; ligne à styles de trait distincts, étiquette directe, tableau de secours, au plus 6 séries. Écarté : bleu `#0080FF` imposé, graphique en chandelles (vert/rouge, finance de marché), flux temps réel (vert fluo, mise à jour trop rapide). Le résultat « poids visuel » n'a rien apporté sur la hiérarchie : elle vient des guides v2.
*Requête « dense data tables desktop » (ux).* Un seul point utile : sélection multiple + barre d'action pour Recrutement et Effectif. À traiter par la Conception ; le reste (cartes, tableaux sur mobile) ne s'applique pas.

## 5. Ce qu'on ne fait pas

Pas de dégradé de fond, de verre, d'ombre portée, de lueur. Pas de petites capitales dorées avec chevron. Pas de note, d'étoile, de jauge, de valeur. Pas de capitales sur plus de deux mots. Pas de « · » en série. Pas d'emoji. Pas de police, d'icône ou de nom de menu de Football Manager. Pas de zébrage. Pas de deuxième aplat grenat vif sur un écran.

## Rapport

FAIT : direction visuelle v4 complète (ton, couleurs avec contrastes, typographie en valeurs exactes, matières, composants et états, citations du skill).

FICHIERS : `/home/user/jeu-gestion-foot/conception/maquettes-ecrans/v4/direction-visuelle.md`

COMMENT VÉRIFIER : lire le fichier ; dans une maquette, on doit voir un fond sans dégradé, des tableaux sans cadre ni zébrage, un seul aplat grenat vif, de l'or seulement sur la barre de sélection, un filet sous les titres et « Continuer » ; un héros condensé en capitales ; une note du staff en serif italique avec signature. Passer les couples du §2 dans un vérificateur de contraste en ligne.

À VALIDER PAR RAPHAËL : (1) le grain à 4 % ; (2) « Continuer » en or au lieu du rouge de la v2 ; (3) l'alerte `#FF9548` ; (4) Archivo en deux largeurs plutôt qu'une police de lecture à part ; (5) saturation des photos à 90 % ; (6) licences à confirmer par `business-droits`.

CE QUI RESTE : aucun calcul de contraste automatique, aucune requête skill lancée (pas de Bash) ; test des trois clubs (P claire, P bleue, P et S proches) ; le fichier est plus long que les deux pages demandées sur le tableau des couleurs.

REQUÊTES SKILL DEMANDÉES : (1) « focus ring visible keyboard » (ux) ; (2) « button hover pressed disabled » (ux) ; (3) « color blind safe status » (color) ; (4) « grain texture flat paper » (style) ; (5) « line icons stroke consistent » (icons) ; (6) « reduced motion transition » (ux) ; (7) « sticky table header row selection » (ux).
