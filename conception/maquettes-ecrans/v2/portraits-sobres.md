# Portraits sobres pour les maquettes (joueur et staff)

**Problème.** Les avatars de `av` (`/tmp/gen/gen4.py`) sont une silhouette plate : cercle de fond, épaules, tête ronde, cheveux en une forme, teint en aplat. C'est le motif le plus reconnaissable d'une interface générée. Une maquette n'a pas besoin de « faire un visage » : elle doit montrer **où** il va et **comment** il se comporte. Règle commune aux 3 options : **aucun visage dessiné** (ni yeux, ni bouche, ni coiffure en forme), donc aucun teint à choisir, aucune personne évoquée. Le portrait par calques de `charte-v2.md` §5 reste la cible du jeu ; ceci ne concerne que les maquettes. À VALIDER PAR RAPHAËL : le choix de l'option.

Couleurs de base (charte v2) : N `#0B0D10`, texte `#FAF6F7`, P/S du club. Cadre 4:5 (160×200 fiche), 28 px carré en liste, coins 4 px, aucune ombre portée sur le cadre.

## Option 1 (recommandée) : carte mate, buste de maillot sans tête

Cadrage de photo sportive coupé sous le menton : on voit le torse en maillot du club, la tête est hors cadre. Le maillot est un objet, pas une personne, donc rien à rater.

- Fond : dégradé vertical `#1A1417` → N, plus un halo `radial-gradient(60% 45% at 50% 30%, P à 35 % de transparence, transparent)`.
- Torse : forme de maillot (épaules larges, col), remplissage P désaturé de 25 %, flou `feGaussianBlur stdDeviation="1.2"` (net mais pas vectoriel dur). Éclairage : dégradé linéaire noir 0 → 55 % sur le bord gauche.
- Numéro : Inter 800, 44 px sur 160×200, couleur S à 85 %, centré à 58 % de la hauteur, `letter-spacing:-.02em`. Staff : pas de maillot, veste sombre (N + 8 % P) et initiales en bas à gauche.
- Grain : un filtre unique réutilisé :
  `<filter id="gr"><feTurbulence type="fractalNoise" baseFrequency=".85" numOctaves="2" seed="7" stitchTiles="stitch"/><feColorMatrix values="0 0 0 0 .5  0 0 0 0 .5  0 0 0 0 .5  0 0 0 .9 0"/></filter>`
  appliqué sur un `<rect>` plein cadre, `opacity:.14`, `mix-blend-mode:overlay`. Grain différent par joueur : `seed` = n° du joueur.
- Vignettage : `radial-gradient(ellipse at 50% 40%, transparent 45%, rgba(11,13,16,.7) 100%)`.
- Désaturation : `filter:saturate(.7) contrast(1.05)` sur l'ensemble.
- Cadre : liseré 1 px P 45 %, petit bandeau bas N à 80 % avec nom en Inter 600.
- Sous 48 px : sans filtre SVG (coût et bruit illisible). Aplat dégradé + numéro seul ; le grain vient d'une seule couche de page à `opacity:.05`.

## Option 2 : monogramme typographique

Pas de figure. Initiales en très grand, comme une pochette ou une carte de visite.

- Fond : aplat P à 22 % (comme le calque 1 de la charte), grain `.10`, vignettage plus léger.
- Initiales : Inter 800, 56 % de la hauteur du cadre, `#FAF6F7` à 90 %, coupées volontairement par le bord bas (débordement de 8 %).
- Numéro de maillot : Inter 500, 12 px, S, coin haut droit. Rôle (GAR, DEF…) en petites capitales bas gauche.
- Liste : disque ou carré 28 px avec 2 initiales en 11 px 700, sans grain.
- Faiblesse : moins « humain » ; en liste de 40 lignes, les cartes se ressemblent.

## Option 3 : silhouette sombre floutée à contre-jour

Buste sans trait, comme un portrait pris à contre-jour. Le plus proche de l'actuel, donc le plus risqué.

- Silhouette unique par catégorie (3 formes d'épaules/cou seulement), N + 6 % P, **sans cheveux séparés ni teint** ; `feGaussianBlur stdDeviation="3"` (cadre 160×200) pour effacer les arêtes vectorielles.
- Contre-jour : halo clair `rgba(250,246,247,.18)` derrière la tête, grain `.16`, vignettage fort (`.8`), `saturate(.5)`.
- Faiblesse : reste une silhouette ; si le flou est trop faible, on retombe dans l'effet « généré ».

## Ce que ça change par écran (option 1)

- **Effectif** : avatar 28 px = carré dégradé + numéro ; le numéro devient la colonne d'identité. Plus de couleur de cheveux ni de teint dans les listes.
- **Joueur** : carte 160×200 complète (grain, vignette, numéro) à côté du nom ; le numéro s'accorde à celui du tableau.
- **Recrutement** : cartes de candidats avec le maillot du club **actuel** du joueur (P/S de ce club) : on lit d'où il vient sans écusson supplémentaire.
- **Transferts** : le même buste, mais maillot neutre gris (`#3A3A40`) tant que rien n'est signé, aux couleurs du nouveau club ensuite. Aucun prix ni note ajoutés.
- **Messages** : expéditeur humain = 24 px à initiales (option 2 en petit, pas de grain) ; staff = veste sombre ; club ou instance = écusson, pas de portrait.

## À contrôler

Lancer `design/generer-maquettes-v2.py` après remplacement de `av`, ouvrir Effectif et Joueur : on doit voir du grain fin, des bords adoucis, pas de tête, un numéro lisible (≥ 4,5:1 contre le fond, à recalculer avant de figer). Aucune photo, aucun vrai visage.

**Non réalisé ici :** le code de `av` n'est pas modifié (hors consigne) ; sans outil de rendu, le grain `.14` et le flou `1.2` sont des valeurs de départ à ajuster à l'œil.
