# Direction des rendus 3D précalculés (couche LIEU) : v5

Auteur : identité visuelle (Art et Audio). Sources relues : `BRIEF-v5.md` (paragraphe du 15/12, 18 h 42), `direction-artistique.md` (direction C, « presse sportive d'atelier »), `lieux-et-ecrans.md` (sections 0 à 3, lues ; les sections 5.5 à 5.7 de données n'étaient pas nécessaires ici). Je n'ai pas de Bash : rien n'est rendu ni mesuré. Tous les chiffres de temps de calcul sont des estimations. Les coordonnées de zones sont des PROPOSITIONS en pixels sur une image 1920×1080 ; elles sont à recaler quand les objets de travail HTML auront leurs positions finales.

Principe en une phrase : la 3D ne sert qu'à fabriquer des photographies d'un club imaginaire ; tout ce qui est lu, cliqué ou compris reste dans l'objet de travail et le système.

---

## 1. Un seul traitement pour tous les lieux

### 1.1 Ce qui reste de la direction C

La direction C ne change pas pour l'OBJET DE TRAVAIL (papier crème, encre, tampon, ruban, café, annotation, angles fixés) ni pour le SYSTÈME (barre sombre, brique d'action, Barlow Condensed / Source Sans 3 / Caveat). Ce que la 3D remplace : uniquement les décors dessinés en SVG du paragraphe « Lieu (z0) ». La règle de la couche reste : plus sombre, plus doux, plus désaturé que l'objet de travail ; jamais d'information utile.

Pour que la 3D « s'accorde » avec un papier plat bichromie, tous les rendus passent par UNE chaîne de post-traitement identique (1.3). Ce n'est pas un filtre décoratif : c'est la même opération d'imprimerie que la trame du reste de la direction. Un rendu qui sortirait du pipeline est refusé, même beau.

### 1.2 Règles communes de scène (les mêmes dans les 7 caméras)

**Monde et lumière : constantes globales**, définies une fois dans `art/rendus-3d/commun.py` et jamais redéfinies par scène.

- Les fenêtres des bâtiments donnent au sud ; le terrain d'entraînement est au sud du bureau (cohérent avec le plan 1.1 de `lieux-et-ecrans.md`). Latitude fictive moyenne, décembre : soleil toujours bas.
- Trois moments seulement :

| Moment | Soleil (hauteur / azimut) | Température du soleil | Ciel | Lumière artificielle |
|---|---|---|---|---|
| `matin` (vers 9 h) | 8° / 125° (bas, côté est), rasant, froid | 5 200 K, intensité faible | clair bleu pâle ou couvert | éteinte (sauf plafonniers de vestiaire, toujours allumés) |
| `apresmidi` (vers 14 h 30) | 15° / 205° (bas, côté sud-ouest), plus chaud, ombres courtes pour un hiver | 4 300 K | idem | éteinte |
| `soir` (vers 17 h 15, après coucher du soleil) | pas de soleil direct | ciel 7 000 K, dernier liseré orangé à l'horizon | crépuscule | lampes allumées à 2 700 K |

- Jamais de soleil « de studio » : tous les rendus d'extérieur et de fenêtre utilisent un ciel HDRI (Poly Haven) + un soleil réglé selon le tableau. Les intérieurs sont éclairés par la fenêtre modélisée + des lampes modélisées (tubes, plafonniers, lampe de bureau). Pas de lumière « magique » hors champ, sauf un remplissage d'ambiance à -3 EV, maximum.
- Exposition : le décor est volontairement sombre. Cible mesurable après post-traitement : luminance moyenne du décor entre 22 % et 40 % ; aucun point du décor, hors fenêtre et ciel, au-dessus de 70 % ; le ciel et la fenêtre plafonnent à 78 %. Raison : le papier de l'objet de travail (`#EFE6D2`, luminance environ 90 %) doit rester le point le plus clair de l'écran.
- Pas de bloom, pas de halo autour des lampes, pas de brouillard volumétrique, pas de rayons de lumière visibles (« lueurs » interdites par le brief). Une lampe allumée est une surface qui émet, avec sa lumière portée sur les objets : rien de plus.
- Échelle réelle (mètres) ; angles de tout objet avec chanfrein de 1 à 3 mm (un bord parfaitement vif est le premier signe de « 3D générique ») ; aucune surface avec rugosité uniforme (chaque matériau a une carte de variation, même légère).
- Aucun texte lisible dans la scène, sauf mots fictifs courts de notre monde (« Valbrune », numéros de maillot). Aucune marque réelle : bouteilles, ballons, chaussures, extincteurs, radiateurs, sacs sont modélisés sans logo ; tout modèle téléchargé avec un logo ou une étiquette lisible est refusé.
- Aucun humain modélisé avec visage. Les personnes, quand il en faut, sont des silhouettes de loin (mannequins sans traits, vus à plus de 25 m ou de dos). Pas de mains rendues.

**Palette matière** (alignée sur `--herbe`, `--beton`, `--bois`, `--manille`, `--ciel` de la direction) : béton peint verdâtre `#5B6660`, bois de bureau `#7A5A3A`, herbe `#5F7A3E` / bandes `#587336`, carton manille `#C9A66B`, grenat du club `#8E1B2E` réservé aux maillots, chasubles de club et écusson, jamais à un mur ou un meuble. La couleur vive d'action (`#C42E08`, `#FF6A3D`) n'existe PAS dans les rendus : elle appartient au système. Une chasuble d'entraînement est orange sourd `#B8602E` et non brique d'action, sinon elle ressemble à un bouton.

### 1.3 Chaîne de post-traitement (identique pour toutes les images)

Fichier : `art/rendus-3d/post.py` (Python + Pillow + NumPy, sans autre dépendance). Appliquée dans cet ordre au rendu Cycles débruité :

1. **Mise en tonalité** : transformation « Standard » de Blender, pas de look cinéma, courbe douce de contraste fixe (la même pour toutes les images).
2. **Bichromie douce** : calculer la luminance Y. Construire une rampe encre `#151D25` (Y = 0) vers papier `#EFE6D2` (Y = 1). Résultat = 60 % de la rampe + 40 % de la couleur d'origine désaturée à 45 % de saturation. On garde ainsi du bois chaud, de l'herbe sourde, mais tout glisse vers la paire encre bleu-noir / papier crème de la charte. Valeurs de départ ; à régler une fois sur 2 images pilotes puis à figer pour toutes.
3. **Trame sur les ombres seulement** : là où Y < 0,35, superposer une trame de points inclinée à 15° (angle d'imprimerie, comme la trame CSS de la direction), période de 6 px à 1920 de large (soit 8 px à 2560), amplitude 10 à 14 % de luminance. Les hautes lumières et les médiums restent sans trame, pour ne pas fabriquer un effet de gravure partout.
4. **Grain de papier journal** : bruit gaussien fixe, écart-type 0,012, graine fixe (`seed = 1923`, année de fondation du club) pour que deux rendus d'un même lieu aient le même grain et que le fondu entre deux moments ne « bouille » pas. Le grain masque aussi les traces de débruitage.
5. **Vignettage** : elliptique, assombrit les coins à 88 % de la luminance, rien au centre. Il aide à pousser les bords vers le noir de la barre système ; il ne doit jamais devenir un cercle visible.
6. **Pas de flou ajouté en post** : la profondeur de champ est faite dans Blender (voir 1.4).

La variation d'ambiance (teinte froide ou chaude, désaturation) est faite par le CSS existant (`--tint`, `--tint-a`, `--sat`, voile plat de `direction-artistique.md` 2.1) SAUF quand l'ambiance change la géométrie ou les sources de lumière : alors on rend une image distincte (matrice en section 3). Attention à ne pas désaturer deux fois : le rendu a déjà la désaturation de l'étape 2, donc dans la config le `--sat` appliqué à une image 3D part de 0,9 et non de 0,6 (à régler dans le code par l'agent de la maquette).

### 1.4 Optique commune

- Un seul capteur : 36 mm de large, ratio 16:9, **focale entre 28 et 40 mm** pour toutes les caméras (pas de grand-angle déformant). Chaque lieu donne sa valeur en section 2.
- Verticales droites : caméra horizontale avec décalage d'objectif (`shift_y`), jamais d'inclinaison forte (un mur qui fuit vers le haut crie « rendu amateur »).
- Profondeur de champ réelle : ouverture f/4, mise au point au tiers avant de la scène, jamais tilt-shift ni effet maquette. Le flou arrière est doux, bokeh circulaire.
- Caméra fixe, jamais animée, hauteur et position notées dans le script.

### 1.5 Paramètres Cycles (pas de GPU, 4 cœurs)

Cycles CPU, 64 échantillons maximum avec échantillonnage adaptatif (seuil de bruit 0,02), 6 rebonds, rebonds indirects bridés à 3 (évite les points brillants), débruiteur OpenImageDenoise (inclus dans Blender, tourne sur CPU), résolution maître **2560×1440** (réduction à 1920×1080 par Pillow : un maître plus grand débruite mieux). Estimation non mesurée : 2 à 5 minutes par image de maître avec scènes d'intérieur simples, donc environ 1 h à 1 h 30 pour les 16 images, et 4 à 5 h au total en comptant 2 à 3 passes d'essai en basse résolution (640×360, quelques secondes chacune) par lieu. Si la première image pilote dépasse 8 minutes, réduire à 1920×1080 en maître, pas aux échantillons.

---

## 2. Les lieux, un par un

Légende des zones (sur image 1920×1080, la barre système occupe les 56 premiers pixels) :
- **Réserve** : surface couverte par l'objet de travail. Le décor y est calme : luminance 15 à 45 %, pas de bord vif, pas de reflet. Test d'acceptation : écart-type de la luminance dans la zone inférieur à 0,08 après post-traitement. Le texte est de toute façon sur une feuille opaque ; la réserve évite que le décor « sorte » derrière un bord de feuille ou à travers des marges.
- **Vivante** : zone où le décor se voit et porte l'ambiance (fenêtre, bords). C'est là que vont les détails, la lumière, et les animations.

Le lieu « Fiche joueur » (écran 4) n'a pas de décor propre : il voile le lieu courant (spec). Il y a donc **6 lieux de décor**, et le vestiaire a **deux cadrages** (écran 3 casiers, écran 6 causerie) : **7 caméras**.

### 2.1 Bureau du manager (écran 1 : Messages)

- **Caméra** : `bureau`. Hauteur 1,15 m (yeux d'une personne assise), tournée au sud, légèrement penchée vers le bas (-6°), focale 35 mm, décalage vertical compensé. La caméra est au bord d'un bureau en bois ; le plateau remplit le bas de l'image (y 62 à 100 %, comme dans la direction).
- **Zones** : réserve x 100 à 1400, y 80 à 1000 (registre, lettre, pied d'actions) ; vivante : fenêtre x 1380 à 1860, y 90 à 520, plateau droit x 1400 à 1860, y 560 à 1000, mur gauche x 0 à 100.
- **Objets à modéliser (avec traces d'usage)**
  1. Sous-main en cuir vert foncé, bord gauche pelé et coin écorné, rainure d'une ancienne tache d'encre (texture).
  2. Mug blanc cassé, anse ébréchée, anneau de café séché au fond, posé sur un dessous de verre en carton déjà mouillé (x 1560, y 700). Pas de vapeur dans le rendu : la vapeur est un calque animé (section 5).
  3. Pile de dossiers en carton manille, trois, de travers, un élastique usé, une languette cornée (x 1480, y 780).
  4. Lampe de bureau articulée en métal, peinture écaillée aux articulations ; abat-jour émissif à 2 700 K quand allumée.
  5. Pot à crayons fait d'une boîte de conserve, crayons mordillés, un feutre sans capuchon.
  6. Agrafeuse métal, trombones épars (3 ou 4, instances décalées en rotation), une gomme coupée en biais.
  7. Calendrier mural en papier, jours barrés au feutre, une page à moitié arrachée ; aucune date lisible.
  8. Étagère de classeurs aux étiquettes écrites à la main (sans texte lisible), dos usés, un classeur penché.
  9. Radiateur sous la fenêtre, chaussettes de sport qui sèchent dessus.
  10. Manteau sur une patère, manche tombante, boue sèche sur le bas.
  11. Ballon dégonflé sur l'étagère du haut, cuir terni, sans logo.
  12. Une petite coupe ternie (sans inscription) sur le rebord.
  13. Vitre de fenêtre avec traces d'essuyage et une lame de store cassée.
  14. Fil de lampe au sol, rallonge avec ruban adhésif.
- **Matériaux** : bois de bureau veiné (Poly Haven bois) avec rayures et cercles de verre ; cuir ; carton ; béton peint au mur (peinture qui s'écaille près de la fenêtre) ; métal peint usé ; verre de fenêtre légèrement sale ; textile pour le manteau et les chaussettes.
- **Lumières** : fenêtre (ciel HDRI + soleil global, entre par la gauche le matin, par la droite l'après-midi), lampe de bureau (2 700 K), un plafonnier éteint hors champ. Pas d'autre source.
- **Variantes** : voir matrice section 3 : `bureau` matin-couvert-défaite, matin-dégagé-neutre, après-midi-pluie-neutre, soir-couvert-neutre.

### 2.2 Bord du terrain d'entraînement (écran 2 : Entraînement)

- **Caméra** : `terrain`. Hauteur 1,6 m (debout au bord), tournée vers le sud-ouest, focale 28 mm (on veut de l'espace et un sol qui s'étire), `shift_y` pour garder les poteaux de but verticaux. L'horizon passe vers y 400, la pelouse en bandes occupe le tiers droit et le fond.
- **Zones** : réserve x 80 à 1180, y 90 à 1000 (planchette) et x 1240 à 1840, y 560 à 1000 (feuille volante) : au premier plan, c'est un sol de touche en terre battue et herbe rase, sombre et calme, avec quelques plots flous. Vivante : ciel, terrain, drapeau et bord de pelouse x 1180 à 1920, y 56 à 540 ; bande basse x 0 à 1920, y 1000 à 1080.
- **Objets (avec traces d'usage)**
  1. Plots coniques en caoutchouc : verts et orange sourd, décolorés par le soleil, un renversé, un écrasé, un déplacé. Pas deux plots à la même orientation.
  2. But d'entraînement en métal, filet noué à la main avec une réparation en ficelle, peinture blanche écaillée, traces de crampons dans la boue de la ligne de but.
  3. Drapeau de corner sur sa hampe en plastique jaune pâli : rendu SANS drapeau ondulant ; un drapeau pendant sur la hampe. Le mouvement est un calque (section 5).
  4. Tas de chasubles jetées sur un banc en bois ; une chasuble tombée dans l'herbe (le doc : « une chasuble par terre »).
  5. Filet à ballons, quelques ballons éraflés sans logo, un dégonflé.
  6. Banc de touche en tôle et plexiglas rayé, bouteilles d'eau en plastique neutre (sans étiquette), trousse de soins ouverte.
  7. Trace de craie / spray de traçage sur l'herbe : une ligne de coin refaite à la va-vite.
  8. Bandes de tonte alternées, zone usée devant le but (terre visible).
  9. Mur de béton bas et grillage derrière le but, une tribune basse au loin, flous.
  10. Un jerrican, un chariot de piquets sous une bâche bleu délavé.
  11. Flaques d'eau dans les creux du terrain quand il a plu.
  12. Silhouettes de joueurs lointaines (voir calque optionnel section 5), jamais dans l'image fixe de base, pour pouvoir les animer sans doublon.
- **Matériaux** : herbe (shader de cheveux/particules pour la couche rase, pas un plan vert uni), terre battue, béton, métal peint, plastique, tissu, grillage.
- **Lumières** : ciel HDRI + soleil global ; rien d'autre. Le matin : herbe givrée possible (variante gel traitée en 5.4). Ombres longues aux deux moments.
- **Variantes** : 3 images : matin-couvert, après-midi-dégagé, après-midi-pluie.

### 2.3 Vestiaire, côté casiers (écran 3 : Effectif)

- **Caméra** : `vestiaire-casiers`. Hauteur 1,45 m, tournée vers le mur des casiers, focale 35 mm, frontale à 10° près (pas de symétrie centrée : on place la caméra à 1,2 m à gauche de l'axe de la pièce). Le banc passe en bas de l'image.
- **Zones** : cet écran est le plus dense, l'objet occupe presque tout : réserve x 100 à 1500, y 90 à 1000 (feuille d'effectif sur un panneau en liège : le liège fait partie de la réserve, sombre et calme) + x 1560 à 1860, y 90 à 1000 (fiche rapide). Vivante : bande gauche x 0 à 100, bande haute y 56 à 90, bande basse y 1000 à 1080 (banc, sacs, sol), et fente x 1500 à 1560. Le lieu se reconnaît par ces marges : les casiers doivent déborder du panneau, le banc occuper la bande basse.
- **Objets**
  1. Casiers en tôle peinte (16 plus un vide), portes de largeurs identiques mais chacune différente par usage : autocollant arraché, bosse, charnière faussée, bande de ruban au nom effacé. Aucune rangée de portes identiques (critère anti-IA 6.1).
  2. Le casier de Saint-Aubry vide, porte entrouverte, un cintre vide : le doc : « casier vide ».
  3. Banc en bois, vernis écaillé aux endroits où l'on s'assoit.
  4. Sacs de sport sans logo, chaussures de foot sales alignées de travers, serviettes en boule.
  5. Grille d'aération avec poussière ; carrelage de sol avec joints sales, flaque près de la douche.
  6. Plafonnier à tube fluorescent (lumière constante), un tube qui grésille légèrement plus sombre (variation de puissance fixe).
  7. Panneau en liège avec punaises de couleurs différentes (zone de réserve : on rend le liège et quelques punaises hors zone papier seulement).
  8. Maillots suspendus à des cintres, numéros plausibles, sans sponsors réels.
  9. Gourdes et bouteilles neutres, rouleau de bande adhésive.
- **Matériaux** : tôle peinte, bois verni usé, carrelage, liège, tissu, caoutchouc, plastique.
- **Lumières** : deux tubes fluorescents au plafond (4 000 K, légèrement verts, donc reculer vers du neutre au post), une fenêtre haute étroite. Heure : le vestiaire est peu sensible à l'heure.
- **Variantes** : 2 images : matin (sacs et serviettes posés) et après-midi (vestiaire vidé : on retire sacs et serviettes, on garde les casiers).

### 2.4 Vestiaire, côté tableau (écran 6 : Causerie)

- **Caméra** : `vestiaire-causerie`. Même pièce, autre point de vue : hauteur 1,35 m, depuis le centre de la pièce vers le mur du tableau blanc, focale 32 mm, orientation tournée de 40° par rapport au cadrage casiers (on voit le coin tableau + banc + porte du tunnel ouverte à droite).
- **Zones** : réserve x 100 à 900, y 90 à 1000 (tableau blanc : surface unie à rendre calme et claire, mais PAS au niveau de blanc du papier ; l'objet réel est de l'HTML dessiné par-dessus) ; x 1000 à 1840, y 90 à 1000 (feuille de causerie sur chevalet). Vivante : porte du tunnel x 1840 à 1920, bande basse y 1000 à 1080 (banc, bouteilles), haut y 56 à 90.
- **Objets**
  1. Tableau blanc magnétique cadre alu, bords jaunis, ombre portée de traces de feutre mal effacé (texture bump + rugosité, sans lettres lisibles) ; aimants de couleurs différentes, de travers, hors zone papier uniquement.
  2. Banc, silhouettes assises floues en fond (mannequins sans traits, vus de dos ou à plus de 4 m, très sombres).
  3. Maillots froissés sur le banc, bouteilles d'eau, une renversée.
  4. Porte du tunnel ouverte vers le stade, contre-jour blanc (le « dégagé » du doc).
  5. Chevalet en bois avec pied bricolé, scotch.
  6. Paquet de bandes de strapping, rouleau de papier, poubelle de salle de soins pleine.
  7. Chaussures sur la grille du sol, boue sèche.
- **Matériaux** : laque blanche patinée, alu brossé, bois, tissu, carrelage, plastique.
- **Lumières** : plafonniers (4 000 K), soleil bas par la fenêtre haute (14 h 10 : après-midi dégagé), contre-jour de la porte du tunnel (plus froid).
- **Variantes** : 2 images : après-midi-dégagé-neutre (victoire ou neutre, tableau propre) ; après-midi-dégagé-défaite : même pièce mais lumière du soleil coupée par un store à moitié baissé, bouteille renversée en plus (géométrie différente, donc rendu à part) ; l'inscription « 1–2 » du doc n'est PAS peinte dans le rendu (elle serait du texte lisible sur l'objet) : elle sera un petit calque HTML d'objet de travail.

### 2.5 Cellule de recrutement (écran 5 : Recrutement)

- **Caméra** : `cellule`. Hauteur 1,3 m, tournée vers le mur de liège (gauche) et le bureau (droite), focale 35 mm, légère contre-plongée de 3°. Pièce étroite : on voit trois murs, jamais symétrique.
- **Zones** : cet écran est dense : réserve x 80 à 900, y 90 à 1000 (liste de suivi) et x 940 à 1840, y 90 à 1000 (rapport tapé). Vivante : haut y 56 à 90 (lanterneau), bande basse y 1000 à 1080 (sol, pied de bureau), marge x 0 à 80 (étagère de classeurs).
- **Objets**
  1. Mur de liège couvert de papiers, photos agrafées sans visages (feuilles décolorées, retournées, ou plans larges), cartes de joueurs retournées ; fils de laine rouge tendus entre punaises (le fil n'est pas une zone de couleur d'action : rouge sourd `#8E3A30`).
  2. Carte punaisée de l'Armorie : plane texturée dessinée procéduralement dans Blender (côte générée par bruit, fleuves, quadrillage), sans toponymes lisibles ; épingles de tailles différentes. Les épingles interactives (infobulle du spec) ne sont PAS dans le rendu : ce sont des surfaces HTML. À VALIDER si on veut cette carte interactive en couche objet.
  3. Machine à écrire mécanique sur le bureau, sans marque, rubans dépliés.
  4. Étagère de classeurs, un classeur renversé, papiers glissés.
  5. Lampe de bureau (allumée en soir), tasse à café vide, cendrier-pot de trombones.
  6. Lanterneau au plafond avec traces d'eau ; seau de peinture dans un coin (l'été d'avant, une fuite).
  7. Chaise en bois cassée dont un barreau a été remplacé par du scotch.
  8. Câbles, multiprise, radiateur d'appoint.
  9. Vidéoprojecteur ancien sur une étagère, poussière.
- **Matériaux** : liège, papier (Poly Haven papier/carton si disponible, sinon procédural), laine, bois usé, métal laqué, béton.
- **Lumières** : lanterneau (ciel HDRI), lampe de bureau à 2 700 K ; le matin la lampe est éteinte (spec : « lampe éteinte, fenêtre claire »).
- **Variantes** : 2 images : matin-couvert-neutre (lampe éteinte, clair) et soir-pluie-neutre (lampe allumée, pluie sur le lanterneau, lumière chaude contre bleu froid).

### 2.6 Banc de touche, stade (écran 7 : match)

- **Caméra** : `banc`. Hauteur 1,2 m (assis sur le banc), tournée vers le sud-est vers la pelouse de biais (le soleil bas d'après-midi vient de côté, pas de dos : sinon la lumière est plate), focale 40 mm (légèrement resserré : on regarde un point loin). Le bord de l'abri du banc coupe le coin haut-gauche de l'image.
- **Zones** : réserve centrale x 300 à 1560, y 120 à 1000 (la tablette de l'analyste, objet HTML) : on y met le dos du banc, un plan de touche flou, calme. Vivante : pelouse et gradins x 0 à 300 et x 1560 à 1920, y 56 à 600, bord haut de l'abri, banc et sol x 0 à 1920, y 1000 à 1080.
- **Objets**
  1. Abri de banc : coque transparente rayée, montants métalliques rouillés, siège plastique fendu, un coussin déplacé.
  2. Gradins béton flous avec peinture écaillée, rangées de sièges plastique à l'ancienne, un siège cassé, quelques taches claires (silhouettes de spectateurs très lointaines, voir 5.5 : au plus des taches de couleur, jamais des figures).
  3. Panneau publicitaire de bord de terrain en tôle : face neutre, aucun texte (aucun sponsor réel).
  4. Drapeau de corner immobile au loin, filet de but, poteaux.
  5. Pelouse avec bandes de tonte et marquage de touche irrégulier, boue devant la zone technique.
  6. Tasse de café posée sur le banc (spec : « tasse de café »), bouteille d'eau, couverture grise pliée.
  7. Équipements de remplaçants : sac, chasubles, vestes de survêtement posées de travers.
  8. Tunnel derrière (arc sombre en béton).
  9. Poteaux de projecteurs éteints dans le ciel.
  10. Trace de pluie sur la coque, éclaboussures de boue sur le plexi.
- **Matériaux** : plexiglas rayé, métal rouillé, béton, herbe humide, plastique, tissu.
- **Lumières** : ciel HDRI + soleil global (aucun projecteur de stade allumé, hors soir).
- **Variantes** : 3 images : après-midi-dégagé, après-midi-pluie, soir-dégagé (fin de match, soleil rasant, ciel orangé à l'horizon ; ce sont les seuls rendus du jeu qui montrent le liseré orangé).

---

## 3. Matrice minimale : 16 images

Principe : on rend une image distincte seulement quand l'état change la géométrie ou les sources de lumière. Tout le reste (teinte froide, chaude, désaturation) est du voile CSS plat posé sur l'image la plus proche. Cette règle évite 7 lieux × 3 moments × 4 météos × 3 ambiances = 252 rendus.

| N° | Fichier (extension jpg) | Écran(s) | Raison |
|---|---|---|---|
| 1 | `bureau__matin__couvert__defaite` | 1 | état de départ de la démo (mardi matin, couvert, défaite) : lumière grise, mug sans vapeur |
| 2 | `bureau__matin__degage__neutre` | 1 | état « victoire » via voile chaud, et matin dégagé |
| 3 | `bureau__apresmidi__pluie__neutre` | 1 | pluie sur la vitre, lumière plus basse |
| 4 | `bureau__soir__couvert__neutre` | 1 | lampe allumée (sources de lumière différentes) |
| 5 | `terrain__matin__couvert__neutre` | 2 | état de départ de la démo |
| 6 | `terrain__apresmidi__degage__neutre` | 2 | variation « dégagé » du spec |
| 7 | `terrain__apresmidi__pluie__neutre` | 2 | variation « pluie » du spec (herbe sombre, flaques) |
| 8 | `vestiaire-casiers__matin__couvert__neutre` | 3 | sacs et serviettes posés |
| 9 | `vestiaire-casiers__apresmidi__couvert__neutre` | 3 | vestiaire vidé (géométrie différente) |
| 10 | `vestiaire-causerie__apresmidi__degage__neutre` | 6 | jour de match, tableau propre |
| 11 | `vestiaire-causerie__apresmidi__degage__defaite` | 6 | store baissé, bouteille renversée (géométrie et lumière) |
| 12 | `cellule__matin__couvert__neutre` | 5 | lampe éteinte |
| 13 | `cellule__soir__pluie__neutre` | 5 | lampe allumée, lanterneau pluvieux |
| 14 | `banc__apresmidi__degage__neutre` | 7 | état normal |
| 15 | `banc__apresmidi__pluie__neutre` | 7 | variante pluie |
| 16 | `banc__soir__degage__neutre` | 7 | fin de match, soleil rasant |

**Total : 16 images**, dans la fourchette de 12 à 20 demandée. Justification : 6 lieux de décor ; chaque lieu a au moins 2 images pour qu'un changement d'heure ou d'ambiance se voie (aucun lieu n'est une image unique) ; 4 sont consacrées au bureau parce qu'il est le fil conducteur (le joueur y revient le plus souvent) ; le terrain a 3 images parce que la variation « pluie / dégagé sur le même écran » est exigée par le brief ; 3 pour le banc parce que la pluie et le soir y portent le sens du match ; 2 pour la cellule et chaque cadrage de vestiaire. La réserve de 4 images (jusqu'à 20) est gardée pour les rejets de l'audit (6) : un rendu refusé se refait avant d'en ajouter.

**Calques optionnels (non comptés dans les 16 ; maximum 4)** : joueurs lointains sur le terrain (2 poses), drapeau de corner (2 positions du tissu), silhouettes du banc debout ou assises. Rendus en fond transparent avec Cycles, passés dans la MÊME chaîne post.py (grain et trame inclus). Voir 5.

**Repli des états non rendus** (appliqué par le code dans cet ordre) :
1. image exacte `<lieu>__<moment>__<meteo>__<ambiance>` ;
2. même lieu, même moment, autre météo (priorité : `couvert`, puis `degage`, puis `pluie`) ;
3. même lieu, moment voisin (`matin` ↔ `apresmidi` ↔ `soir`), même météo ;
4. n'importe quelle image du lieu ;
5. image `defaut.jpg` du lieu = un aplat de la couleur du lieu en trame (jamais de page blanche).
À chaque repli on applique le voile CSS de l'ambiance demandée (`--tint`), pour que « pluie », « gel », « victoire », « défaite » restent visibles. Le **gel** n'a pas de rendu : on prend l'image `couvert` du même moment, un voile bleu froid à 25 % et un calque de buée sur la vitre (bureau) ou de souffle blanc (terrain), à VALIDER si on exige de vrais rendus de givre.

---

## 4. Noms, dossiers et fichier de configuration

### 4.1 Règle de nommage

```
maquette/lieux/<lieu>__<moment>__<meteo>__<ambiance>.jpg
maquette/lieux/<lieu>__<moment>__<meteo>__<ambiance>@1920.jpg    (version 1920×1080)
maquette/lieux/calques/<lieu>__<nom-du-calque>__<n>.png          (transparence)
```

- Séparateur : deux soulignés `__`. Les tirets à l'intérieur d'un mot (`vestiaire-casiers`). Tout en minuscules, sans accent, sans espace.
- `<lieu>` ∈ `bureau`, `terrain`, `vestiaire-casiers`, `vestiaire-causerie`, `cellule`, `banc`.
- `<moment>` ∈ `matin`, `apresmidi`, `soir`.
- `<meteo>` ∈ `degage`, `couvert`, `pluie` (le gel est traité par repli, voir 3).
- `<ambiance>` ∈ `neutre`, `victoire`, `defaite`.
- Le fichier maître est en 2560×1440 (JPEG, qualité 82, entrelacé) ; la version `@1920` est dérivée par le script. Le grain gonfle le JPEG : prévoir de 0,7 à 1,4 Mo par image maître, soit environ 20 Mo pour les 16 (estimation, à mesurer au premier rendu). Un export WebP est une option, pas une obligation.
- Chaque rendu a un fichier jumeau `.json` du même nom (graine, version de Blender, empreinte du script, date), généré par le script.

### 4.2 Où vivent les sources

- `art/rendus-3d/commun.py` : constantes globales (soleil, couleurs, caméra du capteur, paramètres Cycles).
- `art/rendus-3d/scenes/<lieu>.py` : une scène par lieu, entièrement procédurale (aucun `.blend` binaire à versionner ; le script le reconstruit).
- `art/rendus-3d/post.py` : la chaîne de 1.3.
- `art/rendus-3d/rendre.py` : lit la matrice (les 16 lignes), rend, post-traite, nomme.
- `art/rendus-3d/SOURCES.csv` : une ligne par ressource externe : `nom`, `type` (hdri / texture / modèle), `identifiant Poly Haven`, `adresse`, `licence (CC0)`, `date de téléchargement`, `fichier local`. Les fichiers téléchargés vont dans `art/rendus-3d/ressources/` (avec le nom d'origine). SANS ligne dans SOURCES.csv, une ressource est interdite.
- `maquette/lieux/` : uniquement les images produites (le jeu n'a besoin de rien d'autre).

### 4.3 Fichier de configuration

Le jeu lit `maquette/donnees/lieux.js` (même logique que les autres données : séparé de l'affichage). Le CEO ou le code peut remplacer une image en changeant seulement le fichier ou la ligne. Le contenu proposé :

```js
export const LIEUX = {
  bureau: {
    ecrans: ["messages"],
    image: (etat) => `lieux/bureau__${etat.moment}__${etat.meteo}__${etat.ambiance}.jpg`,
    // repli : voir direction-rendus-3d.md, section 3
    reserve: [[100, 80, 1400, 1000]],            // x1, y1, x2, y2 sur 1920x1080
    vivante: [[1380, 90, 1860, 520], [1400, 560, 1860, 1000]],
    animations: {
      pluie:   { zone: [1380, 90, 1860, 520], si: { meteo: "pluie" } },
      vapeur:  { point: [1560, 700], si: { ambiance: ["neutre", "victoire"], moment: ["matin", "apresmidi"] } }
    }
  },
  // terrain, vestiaire-casiers, vestiaire-causerie, cellule, banc : même forme
};

// Table écran + état -> lieu, une seule ligne par écran
export const ECRANS_VERS_LIEU = {
  messages: "bureau", entrainement: "terrain", effectif: "vestiaire-casiers",
  recrutement: "cellule", causerie: "vestiaire-causerie", match: "banc"
  // fiche-joueur : pas de lieu propre, voile sur le lieu courant
};

// Surcharges explicites (prioritaires sur la règle de nommage)
export const SURCHARGES = {
  // "bureau|matin|couvert|defaite": "lieux/bureau__matin__couvert__defaite.jpg"
};
```

Règles : la couche LIEU ne connaît pas les objets de travail (elle ne lit que `ecran` et `etat`) ; les zones `reserve` servent aux tests de recette, pas à l'affichage ; tout nom absent déclenche le repli de la section 3, jamais une erreur. Le préchargement ne charge que les lieux voisins sur le plan (au plus 3 images), pour tenir les transitions sous 400 ms.

---

## 5. Animations par-dessus une image fixe

Toutes sont désactivables (réglage « Animations du décor », `data-anim="off"`, `prefers-reduced-motion`), toutes ont un état statique lisible, aucune ne porte d'information. Elles obéissent au même traitement : pas de flou, pas de lueur, pas de dégradé doux ; des trames et des traits secs.

| Animation | Lieu | Réalisation | Remarque |
|---|---|---|---|
| Pluie sur la vitre ou dans l'air | bureau, terrain, banc, cellule | `canvas` ou SVG animé : traits obliques fins (1 à 1,5 px), 40 à 80 traits, découpés à la zone de fenêtre (`zone` de la config) ; sur le terrain, traits en 2 vitesses (parallaxe) | masque obligatoire sur le bureau et la cellule : la pluie ne doit jamais tomber sur le bureau ou le papier |
| Vapeur du mug | bureau | 3 rubans de points (trame, pas de flou) qui montent sur 3,5 s | absente si ambiance `defaite` ou moment `soir` : mug froid |
| Drapeau de corner | terrain, banc | alternance de 2 à 3 images PNG du tissu (calques rendus), 3 s | image fixe : drapeau pendant ; sans calque, rien ne bouge |
| Silhouettes qui trottinent | terrain | 2 à 3 calques PNG rendus (mannequins sans visage, vus de loin, recoloriés par la chaîne post), translation lente de gauche à droite, 4 à 6 s | à vérifier : risque de faire « autocollant » (voir 6.3) ; si le test échoue, on les supprime |
| Passage de lumière | tous | fondu enchaîné de 600 ms entre deux images (même lieu, moment suivant) à « Continuer » | possible parce que grain et graine sont les mêmes : le fondu ne scintille pas |
| Parallaxe | tous | décalage de 4 à 6 px de l'image entière selon la souris, avec zoom de 1,02 | pas de vraie parallaxe par plans : elle exigerait des rendus séparés, hors budget |
| Buée / souffle (gel) | bureau, terrain | calque de points clairs qui apparaissent et disparaissent | remplace un rendu « gel » |

À VALIDER PAR RAPHAËL : maintenir ou non les silhouettes qui trottinent (calque 3D rendu à part) puisque le brief les cite, au risque de fabriquer le mélange 3D/2D que le brief interdit si elles ressemblent à des découpages.

Pause : au bout d'une minute d'inactivité de l'onglet, toutes les boucles de plus de 5 s s'arrêtent (même règle que dans la direction).

---

## 6. Grille d'audit anti-IA propre aux rendus

À remplir pour chaque image avant son entrée dans `maquette/lieux/` ; une feuille par lieu dans `art/rendus-3d/audit/<lieu>.md`. Chaque point est vérifiable à l'œil ou avec une mesure simple.

### 6.1 Critères de REJET (un seul suffit : l'image est refaite)

1. **Surfaces parfaites** : un mur, un meuble ou un sol sans variation visible de rugosité ni trace (test : à 100 % de zoom, une zone de 300×300 px sans aucune variation de teinte ou de reflet).
2. **Objets en répétition** : 3 objets identiques ou plus alignés sans variation d'angle ni d'usage (les casiers du vestiaire doivent tous différer par au moins une trace).
3. **Bords vifs** : arêtes parfaites sans chanfrein sur les objets de premier plan.
4. **Lumière plate** : une seule source visible, pas d'ombre portée nette, ou un éclairage uniforme (test : écart de luminance entre côté éclairé et côté ombre d'un même objet inférieur à 15 %).
5. **Lueurs** : halo, bloom ou rayons autour d'une lampe ou d'une fenêtre.
6. **Composition parfaitement centrée ou symétrique** : un axe de symétrie à moins de 3 % du centre de l'image sur plus de 40 % de sa surface.
7. **Pièce propre et vide** : moins de 12 objets identifiables avec une trace d'usage (liste 2.x pour chaque lieu). Une pièce rangée n'est pas un lieu de travail.
8. **Effet maquette** : flou latéral fort, saturation haute, proportions miniatures.
9. **Texte ou logo lisible** autre que les mots fictifs autorisés ; marque reconnaissable ; visage ou main.
10. **Couleur vive d'action** (`#C42E08`, `#FF6A3D`) dans le rendu, ou grenat sur un meuble ou un mur.
11. **Réserve non calme** : écart-type de luminance supérieur à 0,08 dans une zone de réserve, ou point supérieur à 70 % de luminance dans le décor hors fenêtre.
12. **Hors pipeline** : image sans grain ni trame (post.py non appliqué), ou palette hors rampe.
13. **Ressource non tracée** : une texture, un HDRI ou un modèle absent de SOURCES.csv.
14. **Contraste avec les voisins** : une image du même lieu dont l'exposition ou la température de couleur s'écarte de la table 1.2 (comparaison côte à côte à 25 % de taille).

### 6.2 Critères de SATISFACTION (au moins 8 sur 10)

1. Au moins 3 matériaux différents lisibles à 25 % de taille.
2. Au moins 2 sources de lumière de températures différentes (fenêtre + lampe) ou de directions différentes.
3. Ombres portées nettes et cohérentes avec le soleil global.
4. Au moins une trace de la liste « usage » du lieu reconnaissable sans zoom.
5. Au moins un objet de travers, sur l'axe ou hors axe.
6. Profondeur lisible : premier plan, plan moyen, fond, sans effet maquette.
7. Le lieu est reconnu en 3 secondes sans l'objet de travail (test : cacher l'objet, demander à Raphaël « c'est quoi ? »).
8. Le papier reste le point le plus clair de l'écran une fois l'objet posé (test sur la maquette).
9. Un joueur de gestion de foot reconnaît sans difficulté bureau, terrain, vestiaire, banc.
10. Aucune différence de « style » visible entre deux lieux placés côte à côte.

### 6.3 Critères de REPLI EN 2D

Un LIEU repasse à la direction C dessinée (SVG, trame) si, après deux reprises (3 rendus au total) :
- l'un des critères 1 à 9 de 6.1 persiste ; ou
- la satisfaction reste inférieure à 6 sur 10 ; ou
- le test « scène 3D générique » échoue : 3 personnes sur 4 (Raphaël plus deux relecteurs) répondent « on dirait une scène 3D de démonstration » ; ou
- les silhouettes animées sont jugées découpées (elles sont alors supprimées, pas le lieu).

Le repli s'écrit dans le compte rendu du lieu : critère déclencheur, image jointe, décision. **Tension à signaler** : le brief dit à la fois « une seule direction, pas de mélange 3D/2D entre lieux » et « retour à la 2D pour ce lieu » en cas de rejet. Je propose que le lieu en repli soit dessiné en trame (direction C) puis passe par la même grain/vignette/bichromie de `post.py`, pour que la différence 3D/2D soit réduite au minimum visible. À VALIDER PAR RAPHAËL : accepter ce lieu 2D dans un jeu de 3D ; sinon, refaire le lieu en 3D avec des objets plus riches, quel que soit le temps.

---

## 7. Ressources Poly Haven souhaitées (catégories seulement)

Toutes CC0. Le CEO les cherche par l'API (`api.polyhaven.com`) ; noter chacune dans SOURCES.csv. Les noms ci-dessous sont des catégories, à confronter aux catégories exactes de l'API ; je ne les ai pas vérifiées.

**HDRI (ciel et fenêtre)**
- ciel couvert / nuageux (overcast), 2 variantes de luminosité ;
- ciel dégagé bas hiver, soleil bas ;
- coucher de soleil / crépuscule (sunrise-sunset) ;
- ciel de pluie (stormy) si présent ; sinon ciel couvert + pluie générée dans Blender ;
- extérieurs urbains ou terrains vagues avec bâtiments bas (urban / field) pour la fenêtre du bureau, sans panneaux ni marques lisibles.

**Textures (PBR : couleur, rugosité, normales)**
- bois : plateau de bureau veiné, bois verni usé, bois brut, contreplaqué ;
- béton : brut, peint, avec joints ; enduit / plâtre écaillé ;
- sols : carrelage de vestiaire avec joints sales, linoléum, béton lissé ;
- herbe, terre battue, boue, gravier (sol de touche), flaques ;
- métal : tôle peinte, rouille, métal brossé, métal galvanisé ;
- tissu : toile, tissu de sport, tissu de chaise ;
- carton, papier épais, kraft, liège ;
- plastique usé, caoutchouc ;
- brique peinte ou parpaing pour les murs extérieurs.

**Modèles (accessoires d'appoint, à retextrer si une marque apparaît)**
- mobilier : chaise de bureau, chaise bois, bureau, étagère, banc ;
- accessoires de bureau : lampe de bureau, mug, tasse, pot, boîte de conserve, boîte à archives, classeurs ;
- vêtements et sacs : sac de sport sans logo, chaussures de foot si disponibles, serviette ;
- objets de sport génériques : cônes, ballon (sans logo), bouteille d'eau ;
- ménage et atelier : seau, caisse en plastique, bâche, radiateur.
Les éléments propres au football (but, abri de banc, casiers, tableau, drapeau, chasuble, planchette) sont modélisés par script : ils n'existent pas, ou pas sous la forme voulue, dans une bibliothèque libre.

Règle : un modèle téléchargé n'est utilisé que si son matériau est entièrement remplacé ou vérifié (étiquette, logo, texte).

---

## 8. À faire vérifier par business-droits

1. **Poly Haven** : confirmer que chaque ressource listée dans SOURCES.csv est bien CC0 (la page de chaque ressource), que l'usage commercial dans un jeu payant, en images fixes dérivées, est couvert, et qu'aucune ressource ne contient une marque, un logo, un visage ou un lieu protégé (HDRI : panneaux, enseignes, bâtiments identifiables, personnes).
2. **Blender et sorties** : confirmer que les rendus produits par Blender (licence GPL pour le logiciel) n'héritent d'aucune obligation de licence, et que le paquet `bpy` 5.3.1 et OpenImageDenoise (licence Apache 2.0, d'après ma connaissance, à confirmer) sont utilisables pour produire des images commerciales.
3. **Pillow et NumPy** pour `post.py` : licences permissives, à confirmer.
4. **Textes dans les rendus** : confirmer que « Valbrune », les numéros de maillot et les signes fictifs ne coïncident pas avec une marque ou un club réel (contrôle d'homonymie déjà demandé dans `direction-artistique.md`).
5. **Carte de l'Armorie** et tout décor imitant un lieu réel (stade, tribune) : vérifier l'absence de ressemblance avec un stade ou un club réel.
6. **Traçabilité** : valider le format de SOURCES.csv comme preuve (date, adresse, licence), avec conservation d'une copie de la page de licence de chaque ressource.
7. **Mannequins et silhouettes** : confirmer que des silhouettes sans traits n'engagent aucun droit à l'image.

---

## 9. Écarts et points à valider

À VALIDER PAR RAPHAËL :
1. Résolution maître 2560×1440 (réduite à 1920×1080) plutôt que 1920×1080 directement : coût de calcul d'environ ×1,8.
2. La règle « on rend seulement ce qui change la géométrie ou la lumière, le reste est du voile CSS » (16 images au lieu de plus de 100).
3. Le repli 2D d'un lieu raté (6.3) : accepter un lieu 2D dans un jeu en rendus 3D, ou refuser tout repli.
4. Le gel sans rendu propre (voile et calque de buée).
5. Les silhouettes animées sur le terrain (calques 3D à part).
6. Si le jeu montre un moment « soir » : la barre système du spec ne propose que Matin et Après-midi, alors que la direction a aussi soir et nuit. Les images `soir` ne servent donc, tant que le doc n'a pas tranché, qu'à : fin de match (banc), après-midi tardif des jours courts (bureau, cellule), à décider avec le Directeur artistique.
7. La carte de la cellule : décor fixe ou épingles interactives en couche objet.

Écarts de détail relevés (pas corrigés, hors de ma tâche) : la barre système fait 56 px dans la direction et 48 px dans le spec, ce qui décale mes zones de 8 px ; la lettre du bureau est tournée de +0,8° dans la direction (§2.8), le spec dit 0,4° au plus.

CE QUI N'EST PAS FAIT : aucun rendu, aucun script (pas de Bash) ; les temps de calcul, les poids de fichiers, les valeurs de la bichromie (60/40, 45 %) et les zones sont des estimations à valider sur deux images pilotes (je recommande `bureau__matin__couvert__defaite` et `terrain__apresmidi__pluie__neutre`) avant de lancer les 14 autres ; les catégories Poly Haven ne sont pas vérifiées dans l'API ; les sections 5.5 à 5.7 de `lieux-et-ecrans.md` et les chapitres 1 et 25 du doc de conception n'ont pas été rouverts.
