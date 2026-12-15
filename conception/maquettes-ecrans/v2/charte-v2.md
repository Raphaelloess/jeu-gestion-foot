# Charte v2 : le « skin de club » (maquettes 1440×900)

**Décision mise à jour.** Le thème n'est plus « bleu nuit neutre, seul le bandeau prend les couleurs du club » (`charte-fm24.md` §2 et §4, désormais remplacés). Toute l'interface est teintée par le club : fond, barre latérale, barre du haut, panneaux, titres, sélection, bouton « Continuer ». Restent valables dans `charte-fm24.md` : §1 (organisation de l'écran), §3 (statuts), la typographie (Inter, chiffres tabulaires, SIL OFL) et les icônes (Lucide, ISC). **À VALIDER PAR RAPHAËL** : ce remplacement.

**Méthode des contrastes.** Aucun outil de calcul dans cette session (ni Bash ni Python) : tout est calculé à la main, formule WCAG (luminance relative L ; contraste = (L1+0,05)/(L2+0,05)). À recontrôler dans un vérificateur avant de figer. Seuils : texte ≥ 4,5:1 ; non-texte ≥ 3:1. Les hex ci-dessous sont les nôtres, pas ceux des captures.

## 1. Les deux couleurs du club et la règle de dérivation

P = principale, S = secondaire. N = noir teinté `#0B0D10`. « Mélange x % » = x % de P + le reste de N (canaux sRGB). Club exemple US Valbrune : P `#8E1B2E` (L 0,067), S `#F2C14E` (L 0,575).

**Règle d'or (marche pour tout club) : tout fond a une luminance L ≤ plafond.** Si le mélange dépasse son plafond (club à P claire, jaune par exemple), on baisse le pourcentage par pas de 2 points jusqu'à passer. Les textes sont fixes, donc leur contraste est garanti par les plafonds, pas par la couleur choisie.

| Rôle | Règle | Valbrune | L calculée / plafond |
|---|---|---|---|
| Fond de page (dégradé 135°) | gauche P 22 %, droite P 6 % | `#281017` → `#130E12` | 0,009 / 0,015 |
| Barre latérale | P 30 % | `#321119` | 0,012 / 0,015 |
| Barre du haut | P 38 % | `#3D121B` | 0,015 / 0,015 |
| Panneau translucide | N à 55 % d'opacité sur le fond, bord 1 px = P 45 % (décoratif) | `#180E13` à gauche, `#0F0D11` à droite ; bord `#46131E` | 0,006 |
| Ligne zébrée (une sur deux) | panneau + 5 % de blanc | `#241A1F` | 0,012 |
| Ligne sélectionnée | P 50 %, plafond 0,03 | `#4D141F` | 0,022 / 0,03 |
| Bandeau du club (72 px) | dégradé horizontal P → P 40 %, filet bas 4 px S ; si L(P) > 0,168, P est assombrie par pas de 5 % | `#8E1B2E` → `#3F131C` | 0,067 |
| Texte principal | blanc + 4 % de P | `#FAF6F7` | 0,934 |
| Texte secondaire | blanc 66 % + P 14 % + N 20 % | `#BEAFB2` | 0,448 |
| Bordure fonctionnelle (champ, case) | texte secondaire à 70 % sur le fond | `#8C7F82` | 0,224 |
| Accent S (titres de panneau, chevron, barre de sélection, filet) | S ; si L(S) < 0,275, éclaircir vers le blanc par pas de 5 % ; si S et P se confondent (< 1,5:1), S = `#FAF6F7` | `#F2C14E` | 0,575 |
| Bouton « Continuer » | P en HSL, clarté ajustée par pas de 1 % jusqu'à L dans [0,145 ; 0,168] ; texte `#FAF6F7` | `#CE2746` | 0,150 |
| Texte sur fond S (pastille pleine) | N | `#0B0D10` | 0,004 |

## 2. Contrastes calculés (Valbrune ; la règle les garantit pour les autres clubs)

| Couple | Ratio |
|---|---|
| Texte principal sur barre du haut (cas le plus clair) | 15,1:1 |
| Texte principal sur ligne sélectionnée | 13,7:1 |
| Texte secondaire sur barre du haut / sur ligne sélectionnée / sur ligne zébrée | 7,7 / 6,9 / 8,0:1 |
| Accent S sur panneau / sur ligne sélectionnée | 11,0 / 8,7:1 |
| Texte blanc sur bandeau P (gauche) | 8,4:1 (l'ancienne charte disait 8,9 : recalculé) |
| Filet S contre P | 5,3:1 |
| Texte blanc sur bouton « Continuer » | 4,9:1 |
| Bouton « Continuer » contre barre du haut / barre latérale / fond de page | 3,1 / 3,3 / 3,4:1 |
| Bordure fonctionnelle contre panneau / barre du haut | 4,9 / 4,2:1 |
| Barre S de sélection contre ligne sélectionnée | 8,7:1 |

Piège repéré : la ligne sélectionnée ne fait que 1,3:1 contre le panneau, donc la sélection est **toujours** marquée aussi par la barre S de 4 px à gauche et le texte en gras. Le bouton « Continuer » n'a qu'une marge étroite (fenêtre de luminance ci-dessus) : ne jamais retoucher sa teinte à la main. Focus clavier : anneau `#FAF6F7` de 2 px décalé de 2 px ; survol du bouton : même anneau.

## 3. Statuts : couleurs fixes, jamais dérivées du club

Fixes pour ne pas être confondues avec un club rouge ou or. Sur tout fond L ≤ 0,022. Pastille = contour 1,5 px de la couleur + fond de la couleur à 14 % maximum + icône + mot (contraste ≥ 6:1 vérifié avec ce fond).

| Statut | Hex | Ratio | Second codage non coloré |
|---|---|---|---|
| Positif | `#5FCB8A` | 7,2:1 | ▲ + signe « + » + mot (« Pour », « Victoire ») |
| Négatif | `#FF8A80` | 6,4:1 | ▼ + signe « − » + mot (« Contre », « Défaite ») |
| Alerte | `#FFB020` | 8,0:1 | triangle « ! » + mot « Attention » |
| Information | `#6EB5FF` | 6,7:1 | cercle « i » + libellé |
| Neutre | texte secondaire | 7,7:1 | tiret « — » + mot |

Statuts de joueur, distingués par la **forme** : blessé = croix pleine « Blessé » ; suspendu = carré barré « Suspendu » ; prêté = flèche sortante « Prêté » ; contrat court = sablier « Contrat ». Résultats : lettres V / N / D dans des formes distinctes (disque, carré, losange). Un club ne peut jamais porter un statut par sa couleur P ou S.

## 4. Composants teintés

- **Titre de panneau** : petites capitales Inter 600, 12 px, espacement +6 %, couleur S, chevron « › » de la même couleur ; filet bas 1 px = P 45 %.
- **Barre latérale** (220 px) : icône Lucide + libellé secondaire ; entrée active = fond sélection + barre S 4 px + libellé principal en gras.
- **Barre du haut** : flèches, écusson, recherche (bord fonctionnel), menus, date, bouton « Continuer » à l'extrême droite (libellé + chevrons »).
- **Panneaux** : coins 4 px, remplissage translucide, aucune ombre portée.

## 5. Écusson, maillot, portrait, stade

- **Écusson générique** : 5 formes (bouclier classique, bouclier arrondi, écu à pointe, losange, cercle) × 6 partitions (uni, bande, chevron, moitié, croix, diagonale) × un emblème simple (arbre, tour, loup, vague, ballon). Couleurs P, S, blanc ; contour 2 px. Aucune étoile (elle se lirait comme une note). Fichier vectoriel unique recoloré par P/S.
- **Maillot générique** : une silhouette de T-shirt (col rond ou en V) × 5 motifs (uni, rayures verticales, bande horizontale, moitié, cerceaux). Trois tenues : domicile P avec S ; extérieur blanc cassé avec P ; troisième N avec S. Ni équipementier, ni sponsor, ni inscription réelle.
- **Portrait par calques** (cadre 4:5, 160×200 px dans la fiche joueur), du fond vers le devant : 1 fond (P 22 %) ; 2 cou et épaules ; 3 visage (6 carnations) ; 4 yeux, sourcils, bouche ; 5 pilosité ; 6 cheveux (forme × couleur) ; 7 col du maillot aux couleurs du club ; 8 cadre. L'apparence ne dépend d'aucune donnée cachée. Une image peinte est une commande à part, avec l'accord de Raphaël.
- **Image de stade** (fiche du club) : emplacement 16:9, 480×270 px, coins 4 px, voile bas dégradé N 0 → 85 % portant capacité, surface, état en texte principal (≥ 4,5:1 garanti par le voile). Par défaut : illustration vectorielle (gradins en P, pelouse à bandes). Une image peinte reste une commande à part.

## 6. Écarts avec FM et nos règles

- **Pas d'attribut coloré** : aucune valeur 1-20, ni échelle, ni dégradé de cellule. Les colonnes Technique/Mental/Physique n'affichent que des mots ou fourchettes signés du staff.
- **Pas d'étoiles** ni capacité/potentiel, valeur marchande, prix, jauge de moral. À la place : mots, fourchettes, niveau de connaissance du joueur (ch. 11).
- **Une seule couleur d'accent** (S), pas de bandeaux jaunes de transfert ; le vert, le rouge, l'or ne servent jamais seuls.
- Forme sur 20 matchs : lettres V/N/D, pas de barres colorées ni de note de match chiffrée. Jauges « Familiarité » et « Intensité » : **À VALIDER PAR RAPHAËL** (le doc ne les tranche pas ici ; sans validation, mots).
- Aucun nom, logo, police, icône, maillot ni écusson des captures ; tout en français.

## 7. Comment vérifier

Lire ce fichier. Dans une maquette v2 : (a) fond, barre latérale et barre du haut tous teintés P, du plus clair (haut) au plus sombre (page à droite) ; (b) titres de panneaux en S avec chevron ; (c) « Continuer » rouge en haut à droite ; (d) sélection = barre dorée + gras ; (e) chaque pastille a icône et mot. Contrôle : passer les couples du §2 dans un vérificateur de contraste en ligne. Test à demander plus tard : trois clubs (P claire, P bleue, P et S proches) pour confirmer les plafonds.
