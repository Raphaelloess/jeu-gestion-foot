# Direction visuelle des menus v6

Auteur : Responsable identité visuelle (équipe Art et Audio). Date : 2026-12-15.
Base : `decisions-raphael.md` (suivies à la lettre) et les 8 captures FM24, lues comme références de structure, de densité et de lisibilité. Rien n'est repris de FM : ni marque, ni icône, ni police, ni couleur exacte.
Cette direction remplace l'habillage v5 (papier, scotch, tampons), qui est abandonné.

Ce que je retiens des captures : barre latérale à gauche en deux groupes de liens, barre supérieure (flèches, recherche avec identité de l'écran, date, gros bouton à droite), sous-onglets soulignés, bandeau de tête teinté aux couleurs du club, panneaux de 3 à 4 colonnes serrées, tableaux à lignes de 21 à 25 px, fenêtre modale centrée avec voile. Défauts à ne pas reproduire : libellés tronqués (« Anticip… », « Conditi… »), texte gris trop faible, étoiles et « Value » (interdits chez nous).

---

## 1. Couleurs

### 1.1 Neutres (fixes, sombre uniquement)

| Variable | Valeur | Usage | Contraste vérifié |
|---|---|---|---|
| `--fond-page` | `#0B0E13` | repli si pas d'image 3D, fond sous les panneaux | – |
| `--panneau-rgb` | `14 17 22` | base des panneaux (`#0E1116`) | – |
| `--filet` | `rgb(255 255 255 / .10)` | séparateurs, cadres | non-texte, décoratif |
| `--filet-fort` | `rgb(255 255 255 / .22)` | bord de bouton, de champ, de jauge | ≥ 3:1 sur panneau |
| `--texte` | `#EEF1F5` | texte principal | ≈ 15:1 sur panneau |
| `--texte-2` | `#B4BCC8` | texte secondaire, libellés | ≈ 8:1 |
| `--texte-3` | `#A0A9B6` | aides, colonnes peu importantes (jamais moins) | ≈ 6:1 |
| `--encre` | `#0B0E13` | texte posé sur fond clair (boutons clairs) | – |

Il n'y a pas de gris plus faible que `--texte-3`. Calculs faits à la main sur le pire cas : panneau à 70 % d'opacité sur un décor à 135/255 (voir 3.4). Un script de contrôle reste à écrire (voir « Ce qui reste »).

### 1.2 États (fixes, jamais dérivés du club)

| État | Couleur | Forme obligatoire | Libellé |
|---|---|---|---|
| ok | `#4CC38A` | carré plein | « Apte », « Validé »… |
| alerte | `#F2B544` | triangle | « À surveiller » |
| danger | `#F2706B` | croix dans carré | « Blessé », « Suspendu » |
| info | `#5BB4E8` | losange | « Nouveau » |

Aucune information ne repose sur la couleur seule : forme + mot + couleur. Test daltonien : ok et danger doivent rester distinguables en simulation deutéranopie par la forme et le mot. Les états valent 4,5:1 minimum sur panneau (le plus faible, `#F2706B`, ≈ 6:1).

### 1.3 Thème d'équipe

Entrées : `P` (couleur principale du club), `S` (secondaire). Tout l'habillage fort en dérive ; les neutres et les états ne bougent pas. Le calcul se fait une fois au choix du club, en JavaScript, et écrit des variables CSS.

**Variables produites**

| Variable | Dérivation | Texte posé dessus |
|---|---|---|
| `--c-barre-laterale` | `color-mix(in oklab, P 26%, #0B0E13)` | `--texte`, `--texte-2` |
| `--c-barre-haute` | `color-mix(in oklab, P 20%, #0B0E13)` | `--texte` |
| `--c-bandeau` | `color-mix(in oklab, P 38%, #0B0E13)` + filet bas `A` 1 px | `--texte` seul (pas de `--texte-2`) |
| `--c-accent` (A) | P ou S, ou P éclairci (règle B) | sert de texte, souligné, filet |
| `--c-accent-2` (A2) | l'autre couleur, sinon `#C9D1DC` | filets secondaires |
| `--c-selection` | `color-mix(in oklab, A 22%, panneau)` + barre gauche 3 px `A` | `--texte` |
| `--c-surbrillance` | `color-mix(in oklab, A 12%, transparent)` | `--texte` |
| `--c-bouton` (F) | règle C | `--c-bouton-texte` |
| `--c-bouton-texte` | `#FFFFFF` ou `--encre`, celui qui a le meilleur ratio | – |

Les pourcentages de mélange sont des maxima : si le texte posé dessus tombe sous 4,5:1 (cas P blanc), le script retire 2 points et recommence jusqu'à passer. Texte toujours clair sur fond toujours sombre : le contraste de base est garanti par construction.

**Règles de contraste (WCAG AA, appliquées automatiquement)**

- **A. Texte : 4,5:1** minimum partout, y compris gras et gros. **Éléments non textuels** (filets actifs, bouton, focus, jauges) : 3:1.
- **B. Accent A.** Contraste mesuré contre le panneau sombre pire cas (`#1A1E24`). On prend P s'il passe 4,5:1, sinon S, sinon P éclairci en OKLCH par pas de 0,02 de luminosité (plafond 0,88), teinte conservée. Le jaune pâle passe tel quel ; un grenat est éclairci.
- **C. Bouton Continuer.** Fond F = P si le ratio P contre barre haute ≥ 3:1 ; sinon P éclairci (plafond +0,20 de luminosité, teinte et chroma conservées) ; sinon S ; sinon A. Le texte est le meilleur de blanc et encre : ce choix donne toujours au moins 4,58:1, quelle que soit la couleur de fond.
- **D. Couleur neutre.** Si P a une chroma OKLCH < 0,03 (noir, blanc, gris), P n'est pas utilisable comme teinte : barres en neutre `#12161C`, et S devient A et F. Si S est aussi neutre, A = `#C9D1DC`.
- **E. P et S trop proches** (écart OKLab < 0,12) : A2 = `#C9D1DC`, S est ignorée.
- **F. Focus clavier.** Toujours un anneau blanc 2 px, décalé de 2 px, jamais dérivé du club.
- **G. Aucun mélange de l'accent avec une couleur d'état** : l'accent ne sert qu'au « cadre » (navigation, titres, boutons), jamais à dire ok/alerte/danger.

**4 clubs fictifs d'essai** (les valeurs dérivées sont mes calculs à la main, ≈ ; le script devra les confirmer)

| Club | P | S | Cas testé | Résultat attendu |
|---|---|---|---|---|
| US Valbrune | `#7B1E3A` (grenat) | `#E9D8A6` (crème) | P sombre | barre latérale ≈ `#28131D`, bandeau ≈ `#361422` ; A = S crème (P échoue à 4,5:1) ; bouton = P éclairci ≈ `#B02E5A`, texte blanc (≈ 6:1) |
| FC Aubemarre | `#F4EBA6` (jaune pâle) | `#FFF6D6` (crème) | P clair, S quasi identique | barres en jaune très assombri (olive foncé) ; A = P ; S ignorée (règle E) ; bouton jaune, texte encre (≈ 15:1) |
| Stade Roc-Noir | `#111111` | `#FFFFFF` | paire noir/blanc | barres neutres `#12161C` (règle D) ; A = blanc ; bouton blanc, texte encre |
| Olympique Verdanche | `#1F7A4D` (vert) | `#F28C28` (orange) | paire normale | barres vert très sombre ; A = orange (P vert sous 4,5:1 sur panneau) ; bouton P tel quel (≈ 3,5:1 contre barre), texte blanc (≈ 5,3:1) |

Ces 4 clubs servent de jeu de test permanent : tout écran doit être capturé avec les quatre avant validation. Les noms sont inventés ; Qualité/business-droits vérifient l'absence de vrai club homonyme.

---

## 2. Typographie

### 2.1 Candidates comparées

Je n'ai pas pu identifier avec certitude la police de FM24 : je juge sur les captures (sans-serif large, chiffres alignés, grande lisibilité en petit corps).

| Police | Licence | Source | Chiffres tabulaires | Verdict |
|---|---|---|---|---|
| **Inter** (v4, variable) | SIL OFL 1.1 | https://github.com/rsms/inter · https://rsms.me/inter/ | oui (`tnum`), très complets | **retenue** : dessinée pour les écrans denses, grande x-height, 9 graisses, accents français complets |
| Figtree | SIL OFL 1.1 | https://github.com/erikdkennedy/figtree | à vérifier avant usage | plus géométrique et plus chaleureuse, mais moins éprouvée en tableaux denses ; bonne option pour les titres |
| Roboto | Apache 2.0 | https://github.com/googlefonts/roboto | oui | plus étroite et plus « système », moins proche de l'aspect large de FM ; rejetée |
| Montserrat (écartée d'office) | SIL OFL 1.1 | https://github.com/JulietaUla/Montserrat | oui | géométrique pur mais trop large : perd 12 à 15 % de densité dans les tableaux |

**Décision : Inter, seule police du jeu.** Embarquée en local (fichier `.woff2`), aucune requête réseau (jeu hors ligne). Réglages : `font-feature-settings: "tnum" 1, "cv11" 1` pour tous les chiffres de tableau (variante `tnum` sur le corps entier est acceptable) ; `font-variant-numeric: tabular-nums`. Le côté « géométrique » de FM n'est que partiellement rendu par Inter (plus neutre) : c'est le compromis honnête entre ressemblance et densité. Business-droits doit vérifier la licence OFL et conserver le fichier `OFL.txt` dans `art/identite/`.

### 2.2 Échelle (px, interligne, graisse)

Base 1920x1080, 100 %. Réglage utilisateur d'échelle 100 à 150 % ; jamais en dessous de 14 px.

| Rôle | Taille / interligne | Graisse | Notes |
|---|---|---|---|
| Corps, cellules de tableau | 14 / 20 | 400 | chiffres `tnum`, alignés à droite |
| Cellule importante (nom) | 14 / 20 | 600 | |
| En-tête de colonne, titre de panneau | 14 / 20 | 600 | majuscules, espacement +0,04 em, `--texte-2` |
| Barre latérale | 15 / 20 | 500 (actif 600) | |
| Sous-onglet | 15 / 20 | 500 (actif 600) | |
| Identité d'écran (barre haute) | 18 / 24 | 600 | sous-ligne 14 / 20 en `--texte-2` |
| Titre de bandeau | 24 / 30 | 700 | |
| Bouton Continuer | 16 / 20 | 700 | majuscules, +0,04 em |
| Score, chiffre vedette | 28 / 32 | 700 | `tnum` |

Pas d'italique décoratif. Les noms ne sont jamais tronqués : on réduit les marges de colonne, on passe à deux lignes, ou on ajoute une infobulle clavier ; la troncature « … » est réservée aux textes libres longs.

---

## 3. Panneaux et décor 3D

### 3.1 Forme
Angles droits (`border-radius: 0`), cadre `1px solid var(--filet)`, ombre portée nulle (le « coin coupé » est reporté, rien n'est prévu). Gouttière entre panneaux : 8 px. Pas de `backdrop-filter` ni de flou : jamais de verre dépoli.

### 3.2 Opacité
- Fond de panneau : `rgb(var(--panneau-rgb) / var(--op))` avec **`--op` = 0,82 par défaut** (décision B : entre 78 et 85 %).
- Zone de tableau ou de texte long à l'intérieur d'un panneau : `--op` + 0,10 (plafond 0,97), pour que les chiffres ne bougent jamais sur un fond variable.
- Fenêtre modale : max(`--op` + 0,10 ; 0,94), sur voile noir 55 %.
- Barres latérale et haute : teinte du club à 92 % fixe (non réglable), pour garder une identité stable.

### 3.3 Curseur de réglage (décision C)
Réglage « Transparence des panneaux » dans Options, et raccourci dans le menu rapide : plage **70 à 95 %**, pas de 1, défaut 82 %. Au clavier : flèches ±1, PageHaut/PageBas ±5, Début/Fin = bornes. Aperçu en direct sur l'écran visible. Bouton « Rétablir 82 % ». La valeur affichée est le réglage lui-même (c'est un réglage, pas une donnée de jeu). Une touche d'appui maintenu (proposition : `Espace` dans la barre supérieure, ou touche « Voir le décor ») fait disparaître les panneaux tant qu'elle est tenue : À VALIDER PAR RAPHAËL.

### 3.4 Lisibilité du texte devant le décor
1. Les images 3D livrées par la Direction artistique ont, sous les zones de panneaux, une luminosité pixel ≤ 135/255 (« zones calmes », contrôlé par script) : même à 70 % d'opacité, le fond composé reste sous la luminance relative 0,04, et `--texte-3` garde ≥ 4,5:1.
2. Les parties du décor non couvertes (marges, fenêtres) peuvent être claires et riches : c'est là que le décor se montre.
3. Chaque écran dense laisse au moins une zone ouverte ou un bord de décor visible ; l'accueil et la fiche de club laissent au moins un tiers de l'écran au décor (« fenêtre sur le décor » sans panneau).
4. Texte sur fond variable : jamais d'ombre portée ni de contour de lettres ; on ajuste l'opacité, pas le texte.

---

## 4. Composants

Grille : 8 px de base (4 px pour le serré). Marge de panneau 12 px.

**Barre latérale.** Largeur 224 px, fond `--c-barre-laterale`, filet droit `--filet`. Liens de 40 px de haut, texte 15 px, icône 20 px à gauche, regroupés en 3 blocs séparés par un filet (jeu au quotidien / club / suivi), comme FM. Actif : fond `--c-selection`, barre gauche 3 px A, texte 600. Survol : `--c-surbrillance`. Pastille de compteur (courrier) : rectangle, état info, chiffre `tnum`. Icônes : trait 1,5 px, monochromes, dessinées pour le jeu ou issues d'un jeu libre (proposition : Lucide, licence ISC, https://lucide.dev ; business-droits à valider). Pas d'icônes de FM, pas d'émojis.

**Barre supérieure.** Hauteur 56 px, fond `--c-barre-haute`. De gauche à droite : flèches précédent / suivant (boutons 36 px, `Alt+←` / `Alt+→`), champ de recherche (`Ctrl+K`) qui contient aussi l'identité de l'écran (titre 18 px, sous-ligne 14 px), date et heure (14 px, deux lignes), **bouton Continuer** à l'extrême droite : 48 px de haut, 168 px de large minimum, fond F, texte `--c-bouton-texte`, chevrons doubles dessinés. Aucun logo de jeu ni menu « hamburger » superflu.

**Sous-onglets.** Ligne de 40 px sous la barre haute (fond transparent sur le décor, voile `--panneau` à 0,6). Onglet : texte `--texte-2`, actif `--texte` 600 avec soulignement 2 px A. Un chevron signale un menu déroulant (1 clic de plus, jamais davantage). Au clavier : `Ctrl+Tab` / `Ctrl+Maj+Tab` ou `Alt+1…9`.

**Tableaux denses.** En-tête 32 px, fond `--panneau` à + 0,10 d'opacité, texte 14 px 600 majuscules, tri indiqué par un triangle plein et `aria-sort`. Lignes de 28 px (mode compact optionnel à 26 px, jamais en dessous). Zébrage : lignes paires `rgb(255 255 255 / .04)`. Survol `rgb(255 255 255 / .08)`. Sélection `--c-selection` avec barre gauche 3 px A. Chiffres à droite en `tnum`, texte à gauche. Cellules séparées par des marges, sans quadrillage. Pas de coloration de cellule par niveau (aucune vérité affichée) sans accord de Raphaël. Défilement : barre fine de 8 px, visible.

**Pastilles d'état.** Rectangle de 22 px de haut, angles droits, 14 px, fond état à 18 % sur le panneau, filet état 1 px, texte `--texte`. Un pictogramme de forme (carré, triangle, croix, losange) précède toujours le mot. Jamais de pastille sans mot.

**Boutons.**
- Primaire (club) : fond F, texte au meilleur contraste, 36 px de haut (48 px pour Continuer).
- Secondaire : fond transparent, filet `--filet-fort`, texte `--texte`.
- Tertiaire : texte `--c-accent`, souligné au survol.
- Survol : plus clair de 8 % ; actif : plus sombre de 8 % ; focus : anneau blanc 2 px (règle F) ; désactivé : opacité 0,45 et mot « Indisponible » en infobulle.
Angles droits. Pas d'ombre, pas de dégradé.

**Fenêtre modale.** 640 à 960 px de large, centrée, voile noir 55 % sur le reste, panneau à opacité modale (3.2). En-tête 48 px au fond `--c-bandeau` avec titre 18 px 600 et bouton « Fermer (Échap) » à droite, rectangle de 36 px avec croix dessinée et libellé accessible. Focus piégé dans la fenêtre, premier champ focalisé à l'ouverture, `Échap` ferme, `Entrée` valide le bouton primaire. Pied de fenêtre : boutons alignés à droite.

**Jauges sans valeur.** Barre de 8 px de haut, angles droits, fond `rgb(255 255 255 / .12)`, remplissage `#C9D1DC` (neutre, jamais de couleur de club ni d'état), cadre `--filet-fort`. **Aucun chiffre, aucun pourcentage, aucune graduation numérique.** Infobulle au survol et au focus : un mot qualitatif sans nombre (À VALIDER PAR RAPHAËL : l'infobulle verbale est-elle acceptée, ou la jauge reste-t-elle muette ?). Une jauge ne signifie jamais note globale, valeur marchande, moral, ni niveau/potentiel. Pas d'étoiles, pas de coeurs, pas d'histogrammes de niveau.

---

## 5. Interdits anti-IA et anti-FM

Visuel :
1. Aucun dégradé violet/bleu, ni dégradé décoratif d'arrière-plan ou de bouton. Les aplats seuls.
2. Aucun néon, aucune lueur (`glow`), aucun contour phosphorescent.
3. Aucune grille de cartes identiques arrondies, ombrées, avec icône centrée et trois lignes de texte ; les panneaux sont carrés et de tailles dictées par le contenu.
4. Aucun arrondi (`border-radius` > 0), sauf éventuellement le curseur du réglage de transparence (poignée) ; pas de formes « pilule ».
5. Aucun verre dépoli, aucun `backdrop-filter`, aucune ombre portée diffuse.
6. Aucun émoji, nulle part (interface, infobulles, journal, notifications).
7. Aucune illustration générique de « personnage souriant », de ballon 3D brillant ou d'icônes à fond dégradé.
8. Aucun effet de papier, scotch, tampon ou carnet (v5 abandonnée).
9. Pas de texte centré en bloc long ; pas de grands titres décoratifs ; pas de microanimation de rebond ou de pulsation (seulement des fondus de 120 ms, désactivables).
10. Pas de gris sur gris sous les seuils (1.1) ; pas de texte sous 14 px.

Contenu (rappel des règles fixes) :
11. Pas de note globale, de valeur marchande, de jauge de moral, d'étoiles de niveau ou de potentiel, de « Value ».
12. Rien de FM : pas ses pictogrammes (coeur, cadenas, pros/cons), pas ses ensembles de couleurs, pas son nom ni son logo ; pas de vrai club, joueur ou compétition ; pas d'écusson réel.

---

## À VALIDER PAR RAPHAËL

1. Inter comme police unique (moins « géométrique » que FM, plus dense et plus lisible) ; sinon Figtree pour les titres seulement.
2. Plage du curseur de transparence : 70 à 95 %, défaut 82 %.
3. Touche « Voir le décor » (panneaux masqués tant qu'elle est tenue).
4. Infobulle verbale sur les jauges, ou jauges totalement muettes.
5. Jeu d'icônes : Lucide (ISC) ou icônes dessinées sur mesure.
6. Les barres latérale et haute teintées restent non transparentes, même quand les panneaux le sont.

## Ce qui reste

- Script de contrôle des contrastes et de dérivation du thème (je n'ai pu calculer qu'à la main, les valeurs dérivées sont donc approchées) ; une page d'essai avec les 4 clubs pour que Raphaël voie les rendus.
- Vérification de licence des polices et icônes par business-droits.
- Décor 3D : contrainte de luminosité (3.4) à transmettre à la Direction artistique.
- La charte générale `art/charte-graphique.md` doit absorber ce document ; non touchée ici.
