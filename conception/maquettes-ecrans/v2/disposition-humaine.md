# Disposition humaine : sortir de l'effet « fait par l'IA »

Constat de Raphaël (2026-12-15) : les maquettes v2 « se voient à 1000 km comme faites par l'IA ». Il vise la police et surtout la DISPOSITION. Ce document pose le diagnostic, ce que font les interfaces dessinées à la main (d'après ses 4 captures), puis une consigne par écran. Aucune règle de jeu n'est touchée : les contenus, les signatures du staff et les interdits (pas de note, de valeur, de jauge de moral) restent ceux du BRIEF.

## 1. Diagnostic : ce qui fait « IA » chez nous

Relevé sur `Effectif.dc.html` et `Tactique.dc.html` (les 9 autres écrans sont bâtis avec le même moule, vérifié par les titres de panneaux) :

1. **Un seul moule de panneau, répété.** Chaque bloc est le même rectangle : fond `rgba(11,8,10,.55)`, bordure 1 px, coins de 4 px, titre or en 11,5 px capitales espacées avec « › », puis un contenu. Effectif en a 5, Tactique 7, Joueur 12, Finances 6. Rien ne dit quel bloc compte.
2. **Même titre doré partout.** Le titre est identique de la liste de 16 joueurs au pied de page « Alerte du staff ». L'œil lit des étiquettes, pas une hiérarchie.
3. **Colonnes régulières.** Tactique : `230px 410px 150px 1fr`, quatre colonnes bien rangées, quatre « cases ». Effectif : tableau + colonne de 360 px, deux blocs. Tout démarre en haut au même niveau, tout s'arrête au même bas.
4. **Tout est aligné pareil.** Tout est calé à gauche, hauteur de ligne identique (35 px, 27 px), marges de 10-12 px identiques, un seul rythme. Rien ne déborde ni ne se superpose.
5. **Pastilles partout.** Dans le tableau d'Effectif, la colonne « État » est une pastille verte/orange/rouge à chaque ligne (✓ En forme x11). Dans Tactique, la colonne « Rôle connu » en met une de plus par ligne. Quand tout est pastille, rien ne ressort ; le vert répété 11 fois est du bruit.
6. **Fiches sans point focal.** À droite d'Effectif, la fiche de Noé Valcourt est un portrait de 70 px (comme une icône) avec un nom de 19 px : elle pèse autant que « Aisance par poste ». Le terrain de Tactique est un schéma SVG de 400 px posé dans sa colonne, au même niveau visuel que les listes à puces.
7. **Vides mal répartis.** Panneaux de 3 lignes qui flottent dans une colonne haute (En possession, En transition, Sans possession), puis un grand blanc sous le terrain. Le vide n'est pas décidé, il reste.
8. **Décor uniforme.** Dégradé + panneau translucide + bordure bordeaux : tout a le même verre fumé. Le skin de Raphaël teinte aussi tout l'écran, mais il garde de la matière brute (photo du stade, maillots, portrait) là où nous avons des silhouettes SVG de 24 px.
9. **Police.** Inter 400/500/600 en 12-14 px partout, un seul gris, peu de contraste d'échelle. Le texte du staff, les libellés et les valeurs ont presque la même taille.

## 2. Ce que font les interfaces dessinées par des humains (captures de Raphaël)

- **Un point focal fort par écran.** Fiche joueur : le bandeau portrait + maillot en haut à gauche, le bloc Pros/Cons vert et rouge saturé. Club : le stade en photo, plus grand que tout. Actualités : le titre à la une et le blason géant. Tactique : le terrain et le grand tableau.
- **Tailles de panneaux très inégales.** Dans la fiche club : 3 maillots larges, un stade de 470 px, un classement étroit, 4 cartes de joueurs serrées. Aucune case n'est le double d'une autre : elles sont 1×, 3×, 6×.
- **Éléments qui débordent ou se superposent.** Le portrait déborde du bandeau, les maillots dépassent, le numéro « 30 » de la carte capitaine est coupé par la carte, les noms sont tronqués (« OTAME », « J. MÁRIO ») : le motif sort du cadre exprès. Le texte « CAPACITY 65,000 » se pose sur la photo du stade.
- **Densité variable.** Blocs aérés (identité, maillots) à côté de blocs très serrés (attributs en 3 colonnes, tableau à 13 colonnes). L'oeil se repose, puis lit.
- **Grosses images.** Stade, maillots, visage, blasons : la matière visuelle occupe 30 à 40 % de l'écran.
- **Tableaux serrés, peu de décor.** Pas de pastille par cellule : du texte, une teinte de fond discrète sur 1 ou 2 colonnes, des alertes seulement quand il y a un problème. Les en-têtes sont petits et gris, sans cadre autour.
- **Titres de blocs discrets**, pas tous égaux : un en-tête très petit pour les listes, un vrai titre pour ce qui compte.

## 3. Règles de disposition communes (à appliquer partout)

- Chaque écran a **un point focal** qui prend au moins 35 % de la surface, et **deux ou trois blocs secondaires**. Le reste est du texte nu.
- Pas plus de **deux blocs avec cadre** par écran. Les autres sont posés sur le fond, séparés par un filet ou un simple espace.
- **Titre doré en capitales : réservé au point focal.** Les autres titres : une ligne grise de 11 px sans « › », ou pas de titre du tout.
- **Pastilles seulement pour l'exception** (blessé, fatigué, alerte). Le cas normal s'écrit en texte gris ordinaire, sans pastille ni couleur.
- Sur chaque écran, **au moins un élément déborde** de son cadre (portrait, maillot, écusson, photo) et **un vide est voulu** (une colonne laissée au fond teinté).
- Colonnes à largeurs franchement inégales (ratio d'au moins 1 : 2,5 entre le plus petit bloc et le plus grand).
- Police : garder Inter (libre), mais jouer l'échelle : un titre d'écran à 28-34 px en graisse 600, les valeurs à 16-18 px, les libellés à 11 px gris. Pour le point focal seulement, un titre en police à empattements (libre, ex. Source Serif) pour rompre la monotonie, comme « The AthleTCS » dans la capture 3. À VALIDER PAR RAPHAËL : accord pour une 2e police libre.

## 4. Consigne par écran

**Messages.** Point focal : le message ouvert, en grand, avec le portrait du signataire à moitié sorti du cadre. Changements : (a) la liste des messages tombe à 300 px de large (aujourd'hui trois blocs côte à côte) et le message ouvert prend 60 % ; (b) le dossier « Dossiers » devient une colonne de 120 px sans cadre ; (c) « Cette semaine » et « Mots du staff » fusionnent en une bande horizontale de 90 px sous le message. Supprimer : cadre et titre doré de la liste, pastille « non lu » sur chaque ligne (un point suffit pour les 3 non lus). Agrandir : l'objet du message (22 px) et la signature.

**Actualités.** Point focal : un titre « à la une » sur 55 % de la largeur, écusson en gros (200 px) qui dépasse sur la colonne voisine. Changements : (a) colonne centrale de 4 titres à vignettes, 30 % ; (b) colonne de droite de 15 % : liste sèche de rapports, un titre par ligne, sans icône ; (c) bandeau bas : un grand visuel (45 %) contre trois titres courts. Supprimer : cadres de panneaux, toute pastille de catégorie (une ligne grise suffit). Agrandir : le titre de une (34 px, empattements), les écussons.

**Joueur.** Point focal : le bandeau portrait + maillot + écusson, 40 % de la hauteur, portrait de 260 px qui dépasse du bandeau vers le bas et recouvre le début du résumé. Changements : (a) le résumé du staff (mots signés) passe à droite du bandeau et prend la largeur du bloc pros/cons de la capture, vert/rouge pleins ; (b) le terrain des positions rétrécit à 200 px de large, collé en bas à gauche ; (c) Technique / Mental / Physique deviennent trois colonnes de texte sans cadre ni titre doré, mots du staff en gris, un petit en-tête. Supprimer : les 12 cadres actuels (rester à 2), le titre doré sur chaque colonne. Agrandir : portrait, nom (32 px), le résumé du staff.

**Effectif.** Point focal : le tableau, qui prend 75 % de la largeur ; il sert de seule « fiche » à l'écran. Changements : (a) la colonne de droite de 360 px devient 240 px, limitée à la fiche du joueur sélectionné, avec un portrait de 200 px qui sort en haut du cadre ; (b) « Aisance par poste » et « Alerte du staff » quittent la colonne : l'alerte devient une seule ligne en bandeau sous la barre d'onglets, l'aisance s'affiche en ligne dans la fiche ; (c) lignes de tableau à 30 px, plus serrées. Supprimer : titre doré « Sélection › », la pastille « En forme » (texte gris ordinaire), les micro-silhouettes de 24 px (remplacées par un petit blason de poste). Garder la pastille seulement pour Blessé, Fatigué, À surveiller. Agrandir : le nom du joueur sélectionné et la ligne de l'alerte.

**Tactique.** Point focal : le terrain, étiré à 520 px de large, joueurs en maillot (grand), qui déborde sur la colonne de gauche. Changements : (a) les trois blocs « En possession / En transition / Sans possession » se fondent en une seule colonne de 190 px, trois paragraphes séparés par un filet, plus de cadres ni de « Modifier » répétés ; (b) « Philosophie » (5 curseurs à points) devient un bandeau horizontal fin au-dessus du terrain, 5 mots de choix, plus de cadre ; (c) « Sélection » à droite garde toute la hauteur, « Analyse des 5 derniers matchs » devient deux colonnes de texte directement sur le fond, sous le terrain. Supprimer : les pastilles de la colonne « Rôle connu » (un petit « ? » seulement si le rôle n'est pas maîtrisé), le cadre de « Remplaçants » (liste nue de 5 noms accrochée au bord du terrain). Agrandir : le terrain, le nom des joueurs sur le terrain.

**Entraînement.** Point focal : la semaine, en grille de 7 jours qui occupe 60 % de la hauteur, avec le jour de match marqué en gros (case plus large). Changements : (a) les 7 jours ne sont pas égaux : le jour du match fait 2× la largeur, le lendemain de match (repos) la moitié ; (b) « Retour du staff » devient une citation de 18 px signée par Marc Valiot, posée directement sur le fond à droite, sans cadre ; (c) « Axes individuels » et « Délégation » sont deux listes courtes collées en bas, sans cadre. Supprimer : le titre « Semaine 12 · un match » en doré (devient le titre d'écran), cadres des deux listes. Agrandir : la case du match, la citation.

**Recrutement.** Point focal : le rapport signé du joueur observé, grande fiche à gauche (portrait 220 px débordant, citation de Paul Dessange en 20 px). Changements : (a) la liste de suivi passe à une rangée étroite de 260 px, lignes serrées, sans pastille ; (b) Technique / Mental / Physique deviennent trois colonnes de texte au même niveau, sans cadre (comme la capture 1) ; (c) « Comparaison à l'effectif » se réduit à un paragraphe de deux phrases sous le rapport. Supprimer : les 4 cadres de rapport, les pastilles de niveau de connaissance répétées (un seul mot « connu à moitié », en gras, en haut de fiche). Agrandir : portrait, signature du recruteur, niveau de connaissance.

**Transferts.** Point focal : la négociation en cours (le seul endroit où un prix apparaît), grand bloc central de 50 % avec portrait qui déborde. Changements : (a) « Offres reçues » et « Offres faites » deviennent deux listes nues de 22 % chacune, sans cadre, de part et d'autre ; (b) « Conseil du staff » passe en ligne unique sous la négociation, 16 px, signature ; (c) quand aucune négociation n'est ouverte, le centre montre une grande photo (centre d'entraînement) avec une phrase, pas un panneau vide. Supprimer : titres dorés, cadres des listes, pastilles de statut (le statut s'écrit en gris). Agrandir : le montant dans la négociation (28 px), le nom du club adverse avec son écusson de 80 px.

**Club.** Point focal : le stade en photo, 45 % de la largeur, avec capacité / surface / état écrits dessus comme dans la capture 2. Changements : (a) les 3 maillots passent en grand à droite (3 x 140 px) et dépassent du bandeau haut ; (b) les 4 cartes joueurs marquants sont serrées en bas (un portrait coupé + nom), 90 px de haut, sur toute la largeur ; (c) classement de division étroit (220 px), sans cadre, la ligne de Valbrune surlignée seule. Supprimer : « Identité » en panneau (juste écusson + nom, sans cadre), titres dorés, étoiles-like. Agrandir : stade, maillots, écusson.

**Calendrier.** Point focal : le mois en grille, dont la case du jour a la taille de 2 cases. Changements : (a) « À venir » devient une rangée de 4 vignettes d'écussons larges au-dessus de la grille, la première (prochain match) plus grande ; (b) « Entraînement du jour » devient une ligne de texte dans la case du jour, plus de panneau ; (c) la « Liste » est une colonne étroite à droite, sans cadre. Supprimer : les 3 cadres, la pastille de type de match (couleur de fond de case suffit : domicile plus clair). Agrandir : le prochain match et la case du jour.

**Finances.** Point focal : un seul grand graphique de trésorerie sur 55 % de la largeur, sans cadre, avec le solde en 40 px. Changements : (a) « État du club », « Budget » et « Masse salariale » se réduisent à trois lignes de chiffres larges sur la gauche (ce sont des phrases, pas des panneaux) ; (b) « Recettes par poste » et « Dépenses par poste » deviennent deux colonnes de tableau serrées, sans cadre, de 18 % chacune ; (c) la citation du directeur financier (ou du staff concerné) occupe un vide voulu en bas à droite. Supprimer : 6 cadres, titres dorés. Agrandir : le graphique et le solde.

## 5. Comment Raphaël vérifie

Ouvrir un écran refait et le comparer à son ancienne version. Il doit voir : un endroit où l'œil tombe en premier, au moins un élément qui sort de son cadre, deux ou trois cadres au plus (contre 5 à 12 avant), pastilles seulement sur les cas à problème, colonnes inégales. Test des yeux plissés : en floutant l'écran, une grande forme dominante doit rester, pas un damier de cases égales.

## À VALIDER PAR RAPHAËL

- 2e police libre à empattements, réservée au point focal (Source Serif proposée).
- Le test de fusion des blocs Tactique (3 blocs de consignes en 1 colonne) : c'est un changement de lecture, pas de règle.
- Aucune règle de jeu ni donnée nouvelle n'est demandée ; les visuels « stade / centre d'entraînement » sont des images génériques fictives.
