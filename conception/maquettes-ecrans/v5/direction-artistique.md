# Direction artistique v5 : « on se déplace dans le club »

Source : `BRIEF-v5.md` (Raphaël, 15/12/2026). Repères de v4 relus : `v4/direction-visuelle.md`. Je n'ai pas rouvert les chapitres 1 et 25 du doc de conception : le brief les cite et le doc fait foi, donc tout écart relevé plus bas est à trancher avec lui. Contrastes calculés à la main (formule WCAG), à recontrôler dans un vérificateur en ligne.

## 0. Ce qui change par rapport à v4

- **Gardé de v4** : aucune vérité affichée ; avis signés ; coins presque droits (rayon 2 px) ; pas de dégradé décoratif, de verre, de lueur ; focus clavier visible partout ; grenat `#8E1B2E` comme couleur du club Valbrune (maillots, écussons, titres), et non plus comme couleur de fond de l'interface.
- **Écarté de v4** : le fond grenat sombre uniforme, l'or comme accent d'interface, Archivo, Lucide (icônes génériques en ligne : interdit par le brief), les photos réelles de portraits (voir §4 sur la tension).
- **Nouveau** : trois couches (lieu / objet de travail / système) ; l'objet de travail est CLAIR (papier) posé dans un lieu SOMBRE désaturé ; l'action est la seule couleur vive.

## 1. Trois directions

### A. « Gouache d'atelier »
- **Style** : aplats de gouache à bords légèrement irréguliers (filtre SVG `feTurbulence` + `feDisplacementMap` de 1 à 2 px sur les formes), pas de contour. Rendu par SVG inline.
- **Palette** : papier `#EFE6D2`, encre `#2A2420`, terre cuite `#B9532F`, vert herbe `#6E8B3D`, ocre `#C79A3B`, béton `#8D8B83`, grenat club `#8E1B2E`.
- **Typos** : titres Fraunces (empattement, OFL) ; données Atkinson Hyperlegible (OFL) ; annotations Caveat (OFL).
- **Matériaux** : papier à grain, peinture qui « boit », bois du bureau.
- **Messagerie** : bureau vu de face, tout en grandes taches de couleur ; lettre en aplat crème. Risque : la gouache à l'écran vire vite au « dessin d'album » et les bords tremblés fatiguent sur 6 heures de lecture ; le filtre coûte cher sur de grands décors animés.

### B. « Ligne claire de club »
- **Style** : contour d'encre uniforme (2 px), aplats sans modelé ni texture, comme une bande dessinée de ligne claire. Rendu par SVG pur, très net, très léger.
- **Palette** : encre `#1B1F24`, papier `#F1EAD8`, bleu-vert `#3F7F7A`, jaune pâle `#E6CF80`, brique `#B8452B`, gris béton `#9A9890`.
- **Typos** : titres Oswald (OFL) ; données Source Sans 3 (OFL) ; rapports Courier Prime (OFL).
- **Matériaux** : peu : le propre prime, les traces d'usage y sont difficiles (une tache de café sans contour fait « faux »).
- **Messagerie** : bureau en plan quasi technique, objets cernés. Risque : propre, donc proche du rendu « vecteur générique » que le brief interdit ; les traces d'usage jurent avec le trait régulier.

### C. « Presse sportive d'atelier » (RECOMMANDÉE)
- **Style** : bichromie encre bleu-noir + brique sur papier crème, **trame de points** pour les valeurs (ombres, matières, ciel), aplats francs sinon, pas de contour obligatoire. C'est la façon d'un quotidien sportif imprimé sur papier journal : tout le décor est de la trame et de l'aplat, donc reproductible en CSS/SVG sans image externe.
- **Palette** : voir §2 (papier `#EFE6D2`, encre `#1F2A33`, brique d'action `#C42E08`, herbe `#5F7A3E`, béton `#8C8A82`, bois `#7A5A3A`, grenat club `#8E1B2E`).
- **Typos** : Barlow Condensed (titres, tampons), Source Sans 3 (données, mails), Caveat (annotations manuscrites, rapports signés à la main). Trois familles, toutes OFL.
- **Matériaux** : papier journal à grain, trame, encre, craie, feutre, ruban, tampon, carton manille.
- **Messagerie** : voir §1bis.

### 1bis. Exemple de rendu : Messagerie (bureau), direction C, 1920 × 1080

Trois couches empilées (`z-index` 0, 1, 2).

**Couche système (z2), barre haute de 56 px**, fond `#12171C`, texte `#E9E1CF` : à gauche sept entrées de lieux (icône tracée + mot : Bureau, Terrain, Salle vidéo, Cellule, Effectif, Match, Club) ; l'actif est souligné de 3 px `#FF6A3D` et en gras. Au centre « Mardi 15 déc. 2026 » puis « matin » avec une petite icône de météo. À droite « 4 non lus » puis le bouton « Continuer » (fond `#FF6A3D`, texte `#14181D`, seul élément vif de la barre).

**Lieu (z0), sous la barre, 1920 × 1024**, filtre `saturate(.55)` et voile plat sombre :
- Mur de béton peint `#5B6660` sur les 62 % du haut, avec une trame de points `#1F2A33` à 12 % en bas du mur (ombre portée du plafond).
- Fenêtre à droite (x 1380 à 1860, y 90 à 520), cadre `#2B3036` de 8 px. Dedans : ciel `#A9B8B5` en trame fine, tribune de béton `#7C7B74`, pelouse en bandes de tonte alternées `#5F7A3E` / `#587336`. Le drapeau de corner bouge ; trois silhouettes en aplat trottinent.
- Plateau de bureau en bois `#7A5A3A` (y 62 % à 100 %), veines tracées en traits `#6A4C30`. Posés dessus : un mug blanc cassé (x 1560, y 700) avec trois traits de vapeur qui montent, une pile de dossiers manille `#C9A66B` (x 1480, y 780) légèrement en désordre, une lampe en aplats.

**Objet de travail (z1), le courrier**, papier `#EFE6D2`, texte `#1F2A33` (11,8:1) :
- À gauche, le **registre** : feuille A4 de 650 px (x 120 à 770, y 100 à 960), tournée de -0,4° (jamais plus, un tableau reste lisible). 56 px par ligne : expéditeur en 600, objet, heure alignée à droite en chiffres tabulaires. Non lu : expéditeur en gras plus un petit carré encre plein devant. Ligne sélectionnée : bande de surligneur `#E9D58A` plus un trait vertical de 4 px à gauche. En-tête « Boîte de réception » en Barlow Condensed 600, 21 px.
- À droite, la **lettre ouverte** : feuille de 540 px (x 830 à 1370, y 90 à 990), tournée de +0,8°. Un pli horizontal à 33 % de la hauteur. En-tête : « De : Élodie Marchetaux, présidente », « Objet : Samedi, Saint-Aubry », « Mardi 15 déc., 8 h 42 ». Corps en 16,5 px / 1,5, deux paragraphes courts, ton pressant. Un ruban adhésif en haut à gauche (rotation -4°). Un tampon « CONFIDENTIEL » en brique, rotation -7°, en haut à droite. Une tache de café en bas à droite, hors du texte. Une annotation manuscrite en Caveat 22 px, rotation -2°, signée « M. Valiot », dans la marge.
- Pied de lettre : « Répondre » (fond `#C42E08`, texte `#FFF8EC`, 5,3:1), « Archiver » (contour encre 1,5 px), « Ouvrir le dossier Saint-Aubry » (souligné, icône de dossier).

Tout le texte est sur la feuille unie ; rien d'indispensable dans le lieu ; couper les animations ne retire aucune information.

### Recommandation : la direction C

1. **Elle est rendable par l'outil** : points = `radial-gradient` répété, bichromie = `mix-blend-mode: multiply`, grain = SVG `feTurbulence`. Aucun fichier image, pas de photo.
2. **Elle tient les trois couches** : papier clair net sur lieu sombre trame : l'objet de travail ressort sans ombre ni lueur.
3. **Elle ne ressemble pas à une sortie d'IA** : la trame, le papier journal et le condensé de presse sont des codes d'imprimerie datés, loin des dégradés violets et des cartes arrondies.
4. **Elle tient les traces d'usage** (tampon, café, ruban) sans conflit de style, contrairement à B.
5. **Elle résout la tension des photos** (§4) : une photo libre devient une image de presse par la trame.
6. Elle est moins coûteuse à animer que A (pas de filtre de déplacement sur un grand décor).

## 2. Système commun (direction C, prêt à coder)

### 2.1 Variables de couleur

```css
:root {
  /* papier et encre : l'objet de travail */
  --papier: #EFE6D2;       /* fond de feuille */
  --papier-2: #E3D8BF;     /* verso, bord, zone secondaire */
  --encre: #1F2A33;        /* texte principal : 11,8:1 sur papier */
  --encre-2: #4A5560;      /* texte secondaire : 6,1:1 sur papier */
  --filet: #B8AD92;        /* décoratif seulement */
  --surligneur: #E9D58A;   /* sélection : encre dessus 9,6:1 */
  /* système : la barre, identique partout */
  --sys-fond: #12171C;
  --sys-texte: #E9E1CF;    /* 13,8:1 */
  --sys-filet: #34404A;
  /* action : seule couleur vive */
  --action: #C42E08;       /* sur papier ; texte #FFF8EC dessus 5,3:1 */
  --action-vif: #FF6A3D;   /* sur système sombre ; texte #14181D dessus 6,4:1 */
  /* statuts (toujours icône + mot) */
  --ok: #2F6B3A;          /* 5,2:1 sur papier */
  --info: #2C5F8A;        /* 5,4:1 sur papier */
  --alerte: var(--action);
  /* club Valbrune (décor, maillots, titres) */
  --club: #8E1B2E;        /* 7,2:1 sur papier */
  --club-2: #E8C25A;      /* écussons seulement, jamais en interface */
  /* matières du lieu */
  --herbe: #5F7A3E; --herbe-2: #587336; --beton: #8C8A82;
  --bois: #7A5A3A; --manille: #C9A66B; --ciel: #A9B8B5;
  /* ambiance, modifiée par les attributs de <html> */
  --tint: #1F2A33; --tint-a: 0; --sat: .6; --ombre-angle: 12deg;
  --focus: #1F2A33;
}
/* Moment de la journée (data-moment) */
[data-moment="matin"] { --tint: #E8D9B0; --tint-a: .06; --sat: .65; --ombre-angle: 12deg; }
[data-moment="apres-midi"] { --tint: #F1E3B5; --tint-a: .03; --sat: .7;  --ombre-angle: 0deg; }
[data-moment="soir"]  { --tint: #D88B3F; --tint-a: .18; --sat: .6;  --ombre-angle: -14deg; }
[data-moment="nuit"]  { --tint: #1E2A38; --tint-a: .55; --sat: .45; --ombre-angle: -20deg; }
/* Résultat (data-resultat), se cumule avec le moment */
[data-resultat="victoire"] { --tint: #D9A441; --tint-a: .14; --sat: .8; }
[data-resultat="defaite"]  { --tint: #3E4A55; --tint-a: .38; --sat: .4; }
/* Météo (data-meteo) */
[data-meteo="soleil"] { --ciel: #A9B8B5; }
[data-meteo="pluie"]  { --ciel: #7F8C8E; --tint: #4F5E66; --tint-a: .30; --sat: .5; }
/* Contexte sombre : le focus s'inverse */
.systeme *:focus-visible { outline-color: #F5EFE0; }
:focus-visible { outline: 3px solid var(--focus); outline-offset: 2px; }
```

- **Application** : le lieu porte `filter: saturate(var(--sat))`, plus un `::after` rempli de `--tint` à l'opacité `--tint-a` (voile plat, pas de dégradé). L'objet de travail et la barre ne reçoivent JAMAIS la teinte : leurs contrastes ne bougent pas.
- **Jour / nuit** : en plus de la teinte, la lampe de bureau passe en aplat jaune `#E8C25A` (forme plate, sans lueur) et l'ombre portée des objets tourne via `--ombre-angle` (polygone plat translatée en `transform: skewX`).
- **Victoire / défaite** : défaite = teinte froide `#3E4A55` à 38 % et désaturation à 40 % ; victoire = teinte chaude. Le texte du lieu ne change pas.
- **Pluie / soleil** : pluie = traits de 14 px obliques en boucle (SVG) ; soleil = ombres nettes et bandes de tonte plus contrastées.
- **Couleur seule interdite** : un statut = icône + mot. Pour les daltoniens, ok/alerte/info diffèrent par la forme (carré plein, triangle, rond) et le mot.

### 2.2 Échelle typographique

Taille de base : `html { font-size: clamp(14px, 1.389vh, 24px); }` donne 15 px à 1080p, 20 px à 1440p, plancher 14 px à 768p. Tout en `rem` ; plancher absolu `max(14px, …)` sur les plus petits.

| Niveau | Police | Taille à 1080p | Usage |
|---|---|---|---|
| Héros | Barlow Condensed 700, capitales | 4 rem = 60 px / 58 | un par écran |
| Titre d'écran | Barlow Condensed 700, capitales | 2,2 rem = 33 / 36 | |
| Titre de panneau | Barlow Condensed 600 | 1,4 rem = 21 / 24 | |
| Texte de mail | Source Sans 3 400 | 1,1 rem = 16,5 / 25 | |
| Données | Source Sans 3 400 (noms 600), `tnum` | 1 rem = 15 / 22 | tableaux denses |
| Petit | Source Sans 3 500 | `max(14px, .95rem)` = 14,25 / 18 | en-têtes de colonne, légendes |
| Annotation | Caveat 500 | 1,45 rem = 21,75 / 24 | notes manuscrites, signatures |
| Tampon | Barlow Condensed 700, capitales, +6 % | 1,3 rem = 19,5 | brique, rotation |
| Barre système | Barlow Condensed 600 / Source Sans 3 | 1,1 rem = 16,5 | |

- Capitales : jamais sur plus de deux mots hors titres et tampons.
- Chiffres : `font-variant-numeric: tabular-nums` dans les colonnes ; format français `1,35 M€`, espace fine insécable `11 840`.
- Caveat n'est jamais utilisée pour de la donnée.

### 2.3 Textures et traces d'usage (faisables en CSS/SVG)

Chaque trace a `pointer-events: none`, `aria-hidden="true"` et reste HORS des lignes de texte importantes.

- **Grain papier** : SVG de bruit en data-URI, `<feTurbulence type="fractalNoise" baseFrequency=".8" numOctaves="2"/>` + `feColorMatrix` en gris, posé en `::before` avec `mix-blend-mode: multiply; opacity: .07`. Sur les feuilles seulement.
- **Trame de points (bichromie)** : `background: radial-gradient(circle, var(--encre) 0 28%, transparent 30%) 0 0 / 6px 6px;` plus `transform: rotate(15deg)` sur le pseudo-élément (angle d'imprimerie), `opacity` de 8 à 35 % selon la valeur voulue. Ce n'est pas un dégradé décoratif : c'est un motif.
- **Craie** (tableau de la salle vidéo, flèches) : traits SVG `stroke-linecap: round`, `stroke-dasharray: 90 4 30 6` pour l'irrégularité, filtre `feTurbulence` + `feDisplacementMap scale=2`, couleur `#F2EFE6` à 85 %.
- **Feutre mal effacé** : même tracé en `stroke-width: 6` à 12 % d'opacité sous le nouveau texte, légèrement décalé (+3 px, -2 px).
- **Ruban adhésif** : rectangle 84 × 26 px, fond `#E4D6A3` opaque, bords en dents de scie par `clip-path: polygon(...)`, rotation entre -6° et 6°. Opaque, sans flou ni transparence de verre.
- **Tampon** : texte en Barlow Condensed 700, `border: 3px double #A3281A`, `color: #A3281A`, rotation entre -9° et -4°, `mix-blend-mode: multiply`, `opacity: .85`, filtre SVG de rugosité (`feTurbulence` + `feComposite` en `out`, pour les « trous » d'encre).
- **Pli** : deux traits de 1 px sur toute la largeur, un `rgba(0,0,0,.14)` au-dessus d'un `rgba(255,255,255,.35)`, à 33 % de la hauteur de la feuille.
- **Tache de café** : SVG, deux anneaux irréguliers (`path` fermés à la main) `stroke: #6B4A2B; stroke-width: 3; fill: none; opacity: .30`, un remplissage `#6B4A2B` à 8 %, `mix-blend-mode: multiply`. Taille 90 à 130 px, en marge.
- **Annotation manuscrite** : Caveat, couleur encre-stylo `#1D3F6E` (8,6:1 sur papier), rotation -3° à 2°, souligné d'un trait de feutre SVG.

### 2.4 Recette de l'objet de travail

Une feuille, une planchette, un tableau, un dossier ou un écran : une **surface unie** (`--papier` ou, sur le tableau de la salle vidéo, `#2F3A34` avec texte `#F2EFE6` 10,5:1), rayon 2 px, bord de 1 px `--filet`, texte `--encre` à 11,8:1. Le seul relief autorisé est un trait de 2 px décalé (`box-shadow: 3px 4px 0 rgba(0,0,0,.28)`), net, sans flou. Pas de texte sur une photo ni sur une trame : la trame reste dans le décor et les marges. Les tableaux de données (effectif, recrutement) ont zéro rotation, en-tête collant, tri au clic ET au clavier, filets de 1 px, pas de zébrage, lignes de 34 px.

### 2.5 Recette de la barre système (identique partout)

Barre de 56 px en haut, fond `--sys-fond`, filet bas 1 px `--sys-filet`, **jamais** teintée par l'ambiance, jamais texturée. De gauche à droite : les lieux (icône + mot, actif en gras avec un trait de 3 px `--action-vif` dessous), puis la date et le moment de la journée avec la météo (icône + mot), puis le compteur « N non lus » (texte, pas de pastille ronde), puis « Continuer ». Raccourcis clavier affichés en `kbd` plat (chiffres 1 à 7 pour les lieux, Entrée ou Espace pour « Continuer »). Le bouton de démonstration de l'ambiance NE FAIT PAS partie de cette barre : petit libellé « Démo » en bas à gauche du lieu, hors couche système.

### 2.6 Icônes

Tracées à la main pour le projet (licence : création du projet, CC0 à indiquer), pas de set générique. Grille de 24 px, trait de 2 px, `stroke-linecap: round`, angles légèrement décalés à la main (±0,4 px) pour qu'aucune ne soit parfaitement symétrique. Liste de départ : enveloppe, terrain, tableau, dossier, loupe, ballon, sifflet, planchette, chasuble, plot, pluie, soleil, lune, porte, crayon, agrafe. Une icône est toujours accompagnée d'un mot. Aucun emoji, aucun caractère `✓ ✕ ▲` tapé. Exemple de départ :

```html
<svg viewBox="0 0 24 24" width="20" height="20" fill="none" stroke="currentColor"
     stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
  <path d="M3.2 6.1 L20.7 5.6 L21.1 18.2 L2.9 18.4 Z"/>   <!-- enveloppe -->
  <path d="M3.6 6.8 L12.1 13 L20.4 6.3"/>
</svg>
```

### 2.7 Règle des couleurs vives

Seuls sont vifs : `--action` / `--action-vif` (brique orangée). Elle sert : au bouton principal de l'écran (un seul), au soulignement du lieu actif, à « Continuer », au triangle d'alerte et à son mot. Tout le reste est terreux ou désaturé (encre, papier, herbe, béton, bois). Le grenat du club est sourd : titres et maillots seulement. Pas de rouge/vert pour victoire/défaite : l'ambiance varie par la teinte du lieu, et le résultat reste écrit en mots.

### 2.8 Imperfection volontaire

Angles à utiliser (jamais aléatoires au rendu : fixés par classe, pour qu'ils ne bougent pas d'un affichage à l'autre) :

| Classe | Angle | Pour |
|---|---|---|
| `.t-0` | 0° | tableaux triables, tout texte dense |
| `.t-a` | -0,4° | registre, feuille principale |
| `.t-b` | +0,8° | lettre, feuille secondaire |
| `.t-c` | -1,6° | dossier, planchette |
| `.t-d` | +2,2° | photo, post-it, carte punaisée |
| `.t-tape` | -6° à 6° | ruban adhésif |
| `.t-tampon` | -9° à -4° | tampon |
| `.t-note` | -3° à 2° | annotation manuscrite |

Règle : plus l'objet porte de texte à lire, plus son angle est proche de 0°. Éviter la rotation sur les éléments à `position: sticky`. Décalages de 2 à 6 px entre les objets d'une pile (`translate`). Sur un petit écran (1366 × 768) tous les angles sont divisés par 2.

### 2.9 Animations légères en boucle et désactivation

| Animation | Réalisation | Durée |
|---|---|---|
| Drapeau de corner | `transform: skewX()` alterné sur 3 plis SVG | 3 s |
| Pluie | traits SVG obliques en `translate` en boucle | 0,9 s |
| Silhouettes qui trottinent | `translateX` plus rebond de 3 px, 2 à 3 silhouettes | 4 à 6 s |
| Vapeur du café | 3 `path` ondulés, opacité 0 à 0,5 à 0, `translateY` | 3,5 s |
| Lumière de la journée | transition de `--tint` à chaque « Continuer » | 600 ms |
| Parallaxe | 2 à 3 plans, déplacement de 6 px max, suit la souris | 200 ms |
| Transition entre lieux | glissement horizontal dans le sens de la géographie, aucun blocage des clics | 280 ms |

Désactivation, trois niveaux :
```css
@media (prefers-reduced-motion: reduce) { * , *::before, *::after { animation: none !important; transition-duration: 0ms !important; } }
html[data-anim="off"] *, html[data-anim="off"] *::before, html[data-anim="off"] *::after { animation: none !important; transition-duration: 0ms !important; }
```
Plus un réglage « Animations du décor » (activé / désactivé) dans les options, mémorisé. Si une animation dure plus de 5 s sans pause, elle est coupée au bout d'une minute d'inactivité de l'onglet (`document.hidden`) et propose un bouton Pause dans les options. Rien d'animé ne porte de l'information.

## 3. Interdits du brief et comment la direction les évite

| Interdit | Comment C l'évite |
|---|---|
| Dégradés violet/bleu/rose | Aucun dégradé décoratif. Voiles de teinte plats. Palette terreuse, bleu-noir d'encre seulement. |
| Glassmorphisme | Aucun flou, aucune transparence d'interface. Ruban adhésif opaque. |
| Néons, lueurs | Pas de `text-shadow`, pas de `box-shadow` flou. La lampe est un aplat. |
| Ombres diffuses partout | Seule ombre : trait net décalé 3 × 4 px, sur les objets posés. |
| Grilles de cartes arrondies identiques | Objets différents par lieu (registre, planchette, tableau, dossier). Rayon 2 px. Tailles et angles variés. |
| Tableaux de bord SaaS | Pas de tuiles de KPI. Un objet réel par écran. |
| Mises en page symétriques centrées | Disposition en deux colonnes inégales, 650 / 540, décalées ; points focaux à droite ou en bas. |
| Emojis comme icônes | Icônes tracées au projet, mot associé. |
| Icônes génériques en ligne | Pas de Lucide, Feather ou Material ; tracé à la main, légèrement irrégulier. |
| Inter / Roboto seuls | Barlow Condensed, Source Sans 3, Caveat. |
| Fausses photos | Aucune photo de personne. Portraits dessinés (§4). |
| Visages réalistes inventés | Portraits en silhouettes de trame, sans traits fins. |
| Fausse 3D | Tout à plat ; la profondeur vient de la superposition et de 2 à 3 plans de parallaxe. |
| Lorem ipsum, noms génériques | Textes écrits, noms plausibles de plusieurs nationalités (aucun nom réel). |
| Chiffres ronds, stats parfaites | `11 840` spectateurs, `1,35 M€`, `37 ans`, dates précises. |
| Textes marketing | Mails écrits comme de vrais mails ; boutons en verbes simples. |
| Mélange de styles | Un seul style : bichromie en trame et aplats. Pas de gouache, pas de ligne claire, pas de photo couleur. |
| Peu de couleurs vives | Une seule couleur vive, réservée à l'action. |
| Objets bien droits | Angles fixés, ruban, tampon, café, pli, feutre, annotation. |
| Jauge colorée, note sur 20 | Aucune. Avis en phrases signées, qualités en mots ou fourchettes. |
| Moral en jauge | Remarques du capitaine, attitude à l'entraînement, rumeurs : du texte signé. |
| Texte < 14 px à 1080p | Plancher `max(14px, …)`. |

## 4. Tension à signaler : « vraies photos » (v3-v4) et « pas de fausses photos » (v5)

La décision de Raphaël du 15/12 (« vraies photos, portraits sobres ») et le brief v5 (« fausses photos interdites ») ne sont pas incompatibles si on distingue deux choses : une **vraie photo libre de droits** d'un lieu réel n'est pas une fausse photo ; une **photo de joueur** de ce monde fictif n'existe pas (aucun vrai visage possible), donc elle serait fausse. Pour tenir UNE seule direction, je propose :

1. **Portraits** : dessinés pour le jeu, en trame bichromie (silhouette, coupe de cheveux, coiffure, maillot), sans traits réalistes, commandés à un illustrateur. Pas de photo. À VALIDER PAR RAPHAËL.
2. **Décors** : pour la maquette, tout est dessiné en SVG. Plus tard, des photos libres de lieux (stade, bureau, tribune) peuvent être passées en trame (filtre SVG `feColorMatrix` en niveaux de gris + trame de points `multiply`) : elles deviennent de la presse imprimée, donc cohérentes. Jamais de photo en couleur.
3. Le texte de v4 sur les photos libres (`v2/photos-libres.md`) reste valable pour les décors, plus pour les visages.

## 5. À faire vérifier par business-droits

- **Barlow Condensed, Source Sans 3, Caveat** : confirmer la licence OFL 1.1 de chacune (fichiers `OFL.txt`), l'embarquement dans un jeu payant, et l'auto-hébergement (fichiers `.woff2` dans `maquette/`, pas de CDN Google).
- **Polices écartées mais citées** (A et B) : Fraunces, Atkinson Hyperlegible, Oswald, Courier Prime : OFL aussi, à confirmer seulement si on bascule.
- **Aucune ressemblance avec la police de Football Manager** : contrôle de ressemblance de Source Sans 3 / Barlow Condensed avec les polices de ce jeu, que je ne peux pas comparer ici.
- **Icônes tracées à la main** : confirmer qu'elles appartiennent au projet (aucune copie, même partielle, d'un set).
- **Textures SVG** (grain, trame, tampon, café) : générées par code ; confirmer qu'aucune image tierce n'y entre. Le texte « CONFIDENTIEL » n'est pas une marque.
- **Mot « Valbrune », « Saint-Aubry », noms du staff** : contrôle d'homonymie avec des clubs ou des personnes réels.
- **Portraits illustrés** : contrat de cession des droits avec l'illustrateur avant toute commande (accord de Raphaël).
- **Photos libres de lieux** (plus tard) : licence par photo (CC0 ou équivalent), traçable.

## 6. Écarts et points à valider

À VALIDER PAR RAPHAËL :
1. La direction C (presse sportive d'atelier) contre A ou B.
2. Portraits dessinés en trame à la place des vraies photos de v4 (§4).
3. L'abandon de l'or et du fond grenat de v4 comme couleurs d'interface.
4. Caveat pour les annotations (lisibilité à 21 px) ; si refusée, repli : annotation en Source Sans 3 italique.
5. L'angle de ±0,8° et ±2° sur les feuilles : acceptable pour lire pendant des heures ?
6. L'ambiance « défaite » : voile froid à 38 % (assez perceptible sans rendre l'écran pénible).

Écart de données à trancher (source unique) : le brief cite « J. Ferrand, adjoint », alors que `v4` donne Marc Valiot comme adjoint et Dr Inès Ferrand comme médecin. Je prends **Marc Valiot, adjoint** dans les exemples ; à corriger si le brief l'emporte.

CE QUI N'EST PAS FAIT : aucune vérification de contraste automatique ; aucune comparaison de formes de lettres avec les polices de FM ; l'écran Messagerie est décrit, pas codé ; les chapitres 1 et 25 du doc de conception n'ont pas été rouverts.
