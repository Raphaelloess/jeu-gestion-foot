# Organisation des écrans v4 (feuille blanche, 2026-12-15)

Auteur : Conception (design-interface). Écran de référence 1440×900, bureau, souris et clavier. Les dispositions v2/v3 en panneaux sont abandonnées. Sont gardés : le repère FM24 (menu à gauche, barre haute, « Continuer », onglets, tableaux denses, thème sombre), les couleurs du club, les 11 écrans, les données d'exemple, les règles fixes (aucune note, étoile, valeur marchande ni jauge de moral ; mots et fourchettes signés ; le seul prix est celui d'une offre en négociation).

Données d'exemple : US Valbrune, D2 ; manager Étienne Carvalle ; Marc Valiot (adjoint), Dr Inès Ferrand (médecin), Paul Dessange (recruteur), présidente Élodie Marchetaux ; joueur type Noé Valcourt. Les autres noms viennent de la liste des 16 joueurs de `v2/BRIEF.md`, que je n'ai pas rouverte : les croquis disent « joueur n° x » là où il en faut un autre.

## 1. Principe directeur : une page se lit comme une page, pas comme un tableau de bord

Chaque écran = **un point focal posé directement sur le fond** (≥ 40 % de la surface utile) + **une marge de lecture** (texte nu, filet de séparation) + **au plus un bloc encadré**. Un écran a donc 1 à 3 zones nommées, pas 5 à 12. Les zones se séparent par un filet de 1 px ou par un espace de 32 px, jamais par un cadre. Le vide est décidé : une zone « respiration » est prévue sur chaque croquis.

Le skill (requête « dark sports management game dashboard », style) propose « Data-Dense Dashboard » : KPI cards, grille de widgets. On l'écarte pour la mise en page (c'est exactement ce que Raphaël rejette), on garde seulement ses effets utiles : infobulle au survol, surlignage de la ligne survolée. Le style « Dark Mode (OLED) » (noir pur, néons) est écarté : notre fond est bordeaux très sombre ; on retient seulement « focus visible » et contraste de texte 4,5:1 (niveau « requires » du skill).

## 2. Gabarit général (1440×900)

```
+--------+---------------------------------------------------------------+
| MENU   | BARRE HAUTE  56 px   ◄ ►  Contexte (titre de l'écran)  recherche  date   [ CONTINUER ] |
| 168 px |---------------------------------------------------------------|
| (11,7 %)| ONGLETS  36 px : texte nu, l'actif souligné en or 2 px        |
|        |---------------------------------------------------------------|
|        |                                                               |
|        | ZONE UTILE 1272 × 780 px (88 % × 87 %)                         |
|        |                                                               |
+--------+---------------------------------------------------------------+
```

- **Menu à gauche, 168 px**, libellé à droite d'une icône de 18 px, 40 px par entrée. Trois groupes séparés par 24 px de vide, sans titres : *Quotidien* (Messages, Actualités, Calendrier) ; *Équipe* (Effectif, Tactique, Entraînement) ; *Marché et club* (Recrutement, Transferts, Infos club, Finances). La Fiche joueur n'a pas d'entrée : on l'ouvre en cliquant un nom. Fond un ton plus sombre que la zone utile, sans dégradé. Seule marque colorée : un compteur rouge sur Messages (non lus) et un trait or de 3 px sur l'entrée active. Écusson de Valbrune de 56 px en haut du menu, qui déborde de 12 px sur la barre haute.
- **Barre haute, 56 px** : à gauche flèches précédent/suivant et le titre de l'écran (Archivo condensée 24 px) avec en dessous, en 12 px gris, le contexte (« D2 · journée 12 · Valbrune − Brétigne ») ; au centre-droit une recherche (360 px) ; la date ; **bouton « Continuer » à l'extrême droite, 150×40 px, plein grenat avec filet or** : seul gros bouton de tout le jeu. Il change de libellé selon l'état (« Continuer », « Aller au match », « Lire le message ») : on sait toujours ce qui bloque l'avance.
- **Onglets, 36 px** : texte 14 px, séparés par 28 px, aucun cadre. Seul l'actif est en blanc + trait or ; les autres en gris 4,5:1 minimum. Maximum 6 onglets ; au-delà, un menu « Plus ».
- **Pas de fil d'Ariane** : la profondeur est de 2 niveaux (menu puis onglet). Le skill (requête « focus hierarchy visual weight », résultat Breadcrumbs) recommande le fil d'Ariane seulement à 3 niveaux et plus : on suit. La Fiche joueur ajoute un bouton « Retour » à gauche du titre.
- **Pas de pied de page.** Les messages d'état (« enregistré », « le staff a répondu ») s'affichent 4 s en bas de la zone utile, à droite.
- **Interactions communes** : toute ligne et tout élément cliquable change de fond et de curseur au survol (skill, requête « focus hierarchy visual weight », résultat Hover States : « Change cursor and add subtle visual change »). Anneau de focus or de 2 px visible au clavier. Raccourcis : Espace = Continuer, Échap = Retour.
- **Typographie de lecture** (rappel de la direction visuelle, valeurs exactes dans `direction-visuelle.md`) : titres Archivo condensée ; corps Archivo 14 px ; mots signés du staff en Source Serif 4 italique 16 px avec signature sur sa propre ligne en petites capitales grises. Interligne 1,5 pour tout texte courant (skill, requête « table readability sorting dense », résultat Line Height : 1,5 à 1,75). Tableaux : interligne plus serré par ligne de 30 px, normal pour un tableau.
- **Les trois niveaux d'information** : un réglage global (Mots / Fourchettes / Chiffres exacts) en haut de chaque tableau à droite, en texte (« Affichage : mots »). Les croquis ci-dessous sont dessinés en niveau « mots » ; en « fourchettes » la même colonne affiche « entre 2 et 4 » sans changer de largeur.
- **Couleur** : grenat `#8E1B2E`, or `#F2C14E` pour le point focal et l'actif seulement. Aucune information ne repose sur la couleur seule (alerte = mot + signe).
- **Photos** : portraits sobres (option 1 de `v2/portraits-sobres.md`) et photos libres de `design/photos/` ; elles occupent la place que les cadres occupaient.

Nombres : séparateur de milliers à l'espace (skill, requête « table readability sorting dense », résultat Number Formatting) ; seulement en Finances et dans une offre en négociation.

## 3. Les 11 écrans

Les % se comptent sur la zone utile (1272×780). « Nu » = posé sur le fond, sans cadre. Les mots entre guillemets sont des exemples de contenu.

### 3.1 Messages (Boîte)

À quoi sert l'écran : savoir ce qui demande ma décision aujourd'hui. C'est le fil conducteur du jeu.

```
| Liste 27 % (nue, filets)  | MESSAGE OUVERT 73 % (point focal)                    |
| 8 lignes visibles         |  portrait du signataire (180 px) déborde en haut à    |
|                           |  droite sur la barre d'onglets                        |
|                           |  OBJET 26 px | corps 16 px | boutons de réponse         |
|                           |  [bande 10 % en bas : « Cette semaine » en 3 lignes]  |
```

- Onglets : Boîte · Envoyés · Archives.
- **Point focal : le message ouvert**, 73 % de la largeur, 82 % de la hauteur. Objet en Archivo condensée 26 px ; corps 16 px, 68 caractères par ligne maximum ; signature : nom + fonction + date. Exemple : Marc Valiot, adjoint : « Noé Valcourt a mal repris : je le ménagerais samedi. Je peux préparer la composition si vous voulez. » avec deux boutons-textes « Déléguer la composition » et « Je décide moi-même ».
- Liste à gauche : une ligne = signataire (gris), objet (blanc), jour. Non lu = objet en gras + un point or de 6 px (pas de pastille). Ligne sélectionnée = fond grenat 30 %. Les messages à décision en attente portent le mot « Décision » en or à droite.
- Bande basse « Cette semaine » : trois lignes de texte (prochain match, un rendez-vous, un point du staff), 14 px, séparées par des filets.
- Respiration : la marge de 40 px à droite du corps du message.
- Contenu d'une décision (délégation) : le choix « déléguer » ou « garder » est toujours présent avec ce que fait le staff, jamais caché.

### 3.2 Actualités

À quoi sert l'écran : savoir ce qui se dit dans le championnat et sur mon club.

```
| UNE 52 %                              | 4 titres 30 %      | Rapports 18 %   |
| photo pleine 52 % × 60 % de haut      | vignette 96×64 +   | liste sèche,    |
| titre 36 px serif sur la photo        | titre 16 px        | 1 ligne/titre   |
| chapô 16 px                           |                    |                 |
| [bas 40 % : « Tableau de D2 » texte]  |                    |                 |
```

- Onglets : À la une · Mon club · Championnat · Rapports.
- **Point focal : la une**, photo sur 52 % de la largeur, 60 % de la hauteur, titre dessus en Source Serif 4 gras 36 px (non italique : c'est un journal, pas un mot du staff). Écusson du club concerné à 140 px qui déborde sur la colonne centrale.
- Sous la photo (nu) : le classement de D2 en 8 lignes serrées, la ligne de Valbrune en gras. C'est le seul tableau de l'écran.
- Colonne centrale : 4 titres à vignette, une ligne grise de catégorie au-dessus (« Presse · hier »), pas de pastille.
- Colonne de droite : rapports (présaison, bilan de la semaine) en liste sèche. Les rapports du staff portent la signature en italique (« Dr Ferrand : bilan médical »).
- Une actualité est du récit : jamais de valeur marchande ni de note d'un joueur d'un autre club.

### 3.3 Fiche joueur

À quoi sert l'écran : me faire une idée de ce joueur, avec ce que mon staff en sait.

```
| BANDEAU 44 % de haut (point focal)                                          |
| portrait 280 px (déborde sous le bandeau)  | Nom 36 px, âge, poste, club      |
|                                            | RÉSUMÉ DU STAFF 16 px serif      |
|--------------------------------------------+---------------------------------|
| Technique 22 %| Mental 22 % | Physique 22 % |  Positions 34 %: terrain 220 px   |
| (texte nu, mots du staff)                   |  + forme sur 20 matchs (texte)    |
```

- Onglets : Aperçu · Contrat · Développement · Rapports · Historique.
- **Point focal : le bandeau.** Portrait sobre de 280 px, dépasse de 60 px sous le bandeau ; à droite le nom en Archivo condensée 40 px, une ligne d'identité (âge, nationalité fictive, pied fort, poste), puis le **résumé du staff** en serif italique 18 px, deux lignes de pour (filet vert) et de contre (filet rouge), signé : « Marc Valiot : plutôt en jambes, mais il fléchit après l'heure de jeu. »
- Un seul mot en gras en haut du bandeau : le niveau de connaissance du joueur (un des 6 niveaux du chapitre 11), p. ex. « Connu à moitié ». En dessous un lien « Qui l'a observé ? » (liste des signataires).
- Colonnes Technique / Mental / Physique : un en-tête gris 11 px, puis une ligne par attribut : libellé et **mot** (« solide », « irrégulier »), ou fourchette (« entre 11 et 14 », sa source est la signature du recruteur ou de l'adjoint, inscrite sous la colonne), ou chiffre exact seulement si le niveau choisi et la connaissance le permettent. Aucune couleur par attribut, aucune note globale.
- Bloc encadré unique : le terrain des positions (aisance par poste en mots, chaque poste annoncé par l'adjoint).
- Respiration : colonne de 12 % vide à droite du bandeau (laisse voir le fond teinté).
- Aucune valeur marchande. Le contrat montre la durée et le salaire du joueur de mon club (chiffres exacts) ; pour un joueur d'ailleurs, la mention « inconnu » tant qu'aucune offre n'est en cours.

### 3.4 Effectif

À quoi sert l'écran : savoir qui est disponible, qui joue, qui doit être surveillé.

```
| BANDEAU D'ALERTE 1 ligne (si besoin)                                          |
| TABLEAU 76 % (point focal), lignes de 30 px, 16 joueurs sur une page          |
|                                              | FICHE RAPIDE 24 % (nue)        |
|                                              | portrait 200 px qui sort en haut|
```

- Onglets : Joueurs · Statuts · Contrats · Aisance par poste · Comparaison.
- **Point focal : le tableau**, 76 % de la largeur, toute la hauteur. Colonnes : n°, nom, poste, âge, forme (mot), condition physique (mot), **avis du staff** (une demi-ligne en italique, signée par initiales : « M.V. »), dernier match, statut. Pas de colonne de moral. Texte gris pour le cas normal ; **seules les exceptions** portent une pastille : Blessé, Fatigué, À surveiller (mot + icône).
- Tri par clic sur l'en-tête (gris, 11 px, flèche). Sélection multiple par case à cocher à gauche, avec une barre d'actions qui apparaît en bas du tableau (« Repos », « Mettre sur la liste de transfert ») : le skill (requête « dense data tables desktop », résultat Bulk Actions : « Allow multi-select and bulk edit ») va dans ce sens, on le retient.
- Bandeau d'alerte : une seule ligne, 14 px, signée : « Dr Inès Ferrand : deux joueurs à surveiller cette semaine. »
- Fiche rapide à droite : le joueur sélectionné : portrait, nom 24 px, un résumé en 2 lignes signé, 3 mots (forme, condition, aisance), bouton « Ouvrir la fiche » → Fiche joueur.
- Pas de scroll horizontal ; 16 lignes tiennent en 480 px (le skill, résultat Table Handling, propose scroll ou cartes pour le mobile : écarté, bureau seulement).
- Respiration : les 100 px sous la dernière ligne.

### 3.5 Tactique

À quoi sert l'écran : composer l'équipe et choisir comment elle joue ; savoir ce que le staff en pense.

```
| Style 18 % (texte nu) | TERRAIN 44 % (point focal)  | Banc 8 % | Choix 30 %      |
| trois paragraphes     | 560 × 700 px, joueurs en     | 5 noms   | tableau du onze  |
| En possession / En    | maillot de 52 px, nom 14 px  |          | poste · rôle ·   |
| transition / Sans     |                              |          | joueur · avis   |
| possession            |  Analyse 2 col. sous le      |          |                  |
```

- Onglets : Composition · Consignes · Coups de pied arrêtés · Analyse.
- **Point focal : le terrain**, 44 % de la largeur, 90 % de la hauteur. Joueurs en maillot (pas de silhouette de 24 px), nom dessous. Ils débordent légèrement de la touche. Le joueur sélectionné prend un anneau or.
- Gauche : les trois blocs de consignes se lisent en un seul texte (trois paragraphes séparés par un filet) avec un bouton-texte « Modifier » unique en bas. Au-dessus, une ligne de style (« Jeu direct · mentalité prudente »).
- Droite : tableau du onze (poste, rôle, joueur, avis du staff en 3 mots, **un « ? » seulement quand le rôle n'est pas maîtrisé**). Pas de colonne de moral.
- Banc : liste nue de 5 noms accrochée au bord du terrain.
- Analyse (sous le terrain, 2 colonnes de texte nu) : points positifs et points négatifs des cinq derniers matchs, signés par Marc Valiot.
- Familiarité de l'équipe avec le système : en une phrase (« Le système est connu à moitié, dit Marc Valiot »), pas de jauge.
- Une consigne ne s'affiche que si le moteur la lit (règle du projet : réglage sans effet interdit).
- Respiration : pas de panneau sous le style tactique : 40 % de la colonne gauche est laissée vide.

### 3.6 Entraînement

À quoi sert l'écran : organiser la semaine de travail sans perdre le fil du prochain match.

```
| SEMAINE 100 % × 58 % (point focal)                                           |
| Lun 12 % | Mar 12 % | Mer 12 % | Jeu 12 % | Ven 8 % (veille) | SAMEDI 26 % match | Dim 6 % |
|----------------------------------------------------------------------------|
| Axes individuels 36 %  | Délégation 28 %  | Retour du staff 36 % (citation)  |
```

- Onglets : Semaine · Individuel · Charge · Gardiens.
- **Point focal : la semaine** en 7 colonnes de largeurs inégales ; le jour du match fait 26 % avec écusson de l'adversaire et heure ; la veille est étroite ; le lendemain de match (repos) est le plus étroit. Chaque jour : 2 créneaux, nom de la séance en 14 px, aucune icône ni couleur par séance.
- Bas gauche : « Axes individuels », liste nue de 4 lignes (joueur, axe en mots, source).
- Bas centre : « Délégation » : « Marc Valiot prépare les séances ; vous validez. » avec un bouton-texte « Changer ». C'est ce que le joueur peut confier à son staff.
- Bas droite : citation de 18 px, serif italique, signée Marc Valiot ; alerte de charge signée Dr Ferrand si besoin, sinon rien.
- Les effets s'annoncent en mots (« travail surtout sur la forme physique »), jamais en points.
- Respiration : 36 px autour de la citation.

### 3.7 Recrutement

À quoi sert l'écran : repérer des joueurs à suivre et savoir ce que mon recruteur en dit.

```
| Suivi 21 % (nu, 12 lignes) | RAPPORT SIGNÉ 79 % (point focal)                  |
|                            | portrait 240 px déborde à gauche sur la liste      |
|                            | niveau de connaissance (mot en gras)               |
|                            | citation 20 px de Paul Dessange                    |
|                            | Technique | Mental | Physique : 3 colonnes de mots   |
|                            | Comparaison à l'effectif : 2 phrases               |
```

- Onglets : Suivi · Recherche · Rapports · Missions de repérage.
- **Point focal : le rapport**, 79 % de la largeur. Portrait, nom, club, puis la citation de Paul Dessange en serif italique 20 px, p. ex. « Je l'ai vu deux fois : bon dans les duels, je ne sais pas encore s'il tient 90 minutes. » Le niveau de connaissance du joueur (mot en gras unique) est en haut à droite du bandeau.
- Liste de suivi à gauche : nom, poste, âge, niveau de connaissance (texte gris) ; sélection = fond grenat 30 %.
- Les attributs : mots, ou fourchettes (« entre 10 et 14 », signées Dessange), ou chiffres exacts selon le niveau d'information.
- Une mission de repérage se lance depuis l'onglet : « Confier à Paul Dessange » (délégation) avec la durée annoncée en jours.
- Pas de prix ici : le prix n'existe qu'en négociation.

### 3.8 Transferts

À quoi sert l'écran : conclure ou refuser une offre ; savoir où j'en suis sur le marché.

```
| Offres reçues 22 % (nue) | NÉGOCIATION 52 % (point focal) | Offres faites 26 % (nue) |
|                          | écusson adverse 90 px            |                          |
|                          | portrait déborde en haut         |                          |
|                          | MONTANT 40 px                    |                          |
|                          | boutons Accepter / Contre-offre / Refuser |                |
|                          | Conseil du staff 1 ligne signée  |                          |
```

- Onglets : Négociations · Liste de transfert · Prêts · Fenêtre de transferts · Historique.
- **Point focal : la négociation**, 52 % de la largeur. C'est le seul endroit du jeu où un prix s'affiche, en chiffres exacts, 40 px, avec l'offre et la contre-offre en deux lignes. Écusson du club adverse (fictif) à 90 px. Conseil du staff sous la négociation en italique 16 px, signé (« Élodie Marchetaux : le budget ne permet pas plus de… » ; ou Marc Valiot si le conseil est sportif).
- Quand rien n'est ouvert : le centre montre une photo libre du centre d'entraînement avec une phrase (« Aucune négociation en cours. »), pas un panneau vide.
- Listes latérales : une ligne = joueur, club, statut écrit en gris (« réponse attendue », « refusée »). Pas de pastille.
- Un joueur qui vient de ma liste ne porte pas de valeur ; seul le montant de l'offre est affiché.
- Hors périmètre : la décision de la présidente sur le budget (Finances).

### 3.9 Infos club

À quoi sert l'écran : se rappeler qui est le club, son stade, ses figures.

```
| STADE 48 % (photo pleine hauteur 62 %) | Maillots 30 % (3 × 140 px, dépassent)  | Classement 22 % (nu) |
| capacité · surface · état écrits dessus|                                         | 8 lignes, Valbrune surlignée |
|----------------------------------------------------------------------------------------------|
| 4 cartes (capitaine, vice-capitaine, joueur clé, jeune à suivre) : portrait coupé + nom, 90 px de haut |
```

- Onglets : Profil · Installations · Histoire · Directions · Supporters.
- **Point focal : la photo du stade**, 48 % de la largeur. Capacité, surface, état de la pelouse écrits en blanc sur la photo, en 18 px. L'état de la pelouse est un mot (« à surveiller »), signé par le staff concerné en note de 12 px.
- Maillots (3) : domicile, extérieur, troisième, à 140 px, qui débordent sur la barre d'onglets.
- Classement D2 : 8 lignes nues.
- Cartes joueurs en bas : portrait coupé, nom, un mot (« capitaine »). Aucune étoile, aucune valeur.
- Présidente : « Élodie Marchetaux » en une ligne avec son avis du moment (signé).
- Respiration : 20 % laissés vides sous le classement.

### 3.10 Calendrier

À quoi sert l'écran : voir ce qui arrive et quand.

```
| 4 PROCHAINS MATCHS : vignettes d'écussons, la première plus grande (60 % × 14 %)|
| MOIS 72 % × 80 % (point focal)                          | Liste 28 % (nue)    |
| 7 colonnes ; la case du jour est 2× plus grande         | match par ligne     |
```

- Onglets : Mois · Liste · Compétitions.
- **Point focal : la grille du mois**, 72 % de la largeur. La case du jour fait deux cases et contient l'entraînement du jour en une ligne (« Séance tactique, 10 h »). Domicile = fond plus clair, extérieur = fond plus sombre (le mot « dom. » / « ext. » est écrit dans la case : la couleur ne porte pas seule le sens).
- Rangée haute : 4 prochains matchs avec écussons (le premier à 96 px, les autres à 56 px), jour, adversaire, domicile ou extérieur.
- Colonne droite : la liste des 10 rencontres suivantes, une ligne chacune.
- Cliquer un match mène à son avant-match (Tactique) ; cliquer un jour libre ouvre l'entraînement de ce jour.

### 3.11 Finances

À quoi sert l'écran : savoir si le club tient, avec quelle marge, et ce que dit la présidente.

```
| Trois phrases 22 % (nues) | GRAPHIQUE DE TRÉSORERIE 52 % (point focal)  | Tableaux 26 % |
| Solde 40 px               | courbe sur 12 mois, solde au dernier point  | Recettes / Dépenses |
| Budget · Masse salariale  |                                              |  2 colonnes serrées |
|                           | citation de la présidente en bas à droite   |               |
```

- Onglets : Résumé · Recettes · Dépenses · Budget · Masse salariale.
- **Point focal : la trésorerie**, courbe unique sur 12 mois, sans cadre. Skill (requête « line chart finance trend accessible », domaine chart) : ligne pour une tendance dans le temps, trait plein pour le réel et **trait pointillé pour la projection**, étiquette directe sur la courbe (jamais la teinte seule), et **tableau de données visible** en repli (onglet « Résumé » en tableau) ; si moins de 4 points (début de partie), afficher une phrase à la place de la courbe (« moins de 4 points : utiliser une carte statistique »). Écarté du résultat : les couleurs bleu et vert néon, la mise en avant du zoom.
- Colonne gauche : trois lignes de grands chiffres exacts : solde (40 px), budget de la saison, masse salariale, chacun avec une phrase en gris qui l'explique. Les finances du club du joueur sont connues (chiffres exacts) ; les finances des autres clubs ne s'affichent pas.
- Tableaux : « Recettes » et « Dépenses » par poste, lignes de 28 px, montants alignés à droite avec espace pour les milliers.
- Citation de la présidente ou du directeur financier, 18 px serif, signée : « Élodie Marchetaux : on peut se permettre un renfort, pas deux. »
- Aucune valeur de joueur. Le prix d'un joueur n'apparaît pas en Finances.

## 4. Pour vérifier (vue de Raphaël)

Floutez les yeux devant chaque croquis : on doit voir une grande forme, pas un damier. Compter : maximum un bloc encadré par écran ; les pastilles ne portent que Blessé, Fatigué, À surveiller et les alertes ; chaque estimation a un nom de staff à côté.

## 5. Ce que le skill m'a apporté, et ce qu'il ne m'apporte pas

- **Utilisé** : infobulles et surlignage au survol (style Data-Dense, requête « dark sports management game dashboard ») ; sélection multiple avec barre d'actions (requête « dense data tables desktop ») ; format des nombres et interligne 1,5 (requête « table readability sorting dense ») ; fil d'Ariane inutile à 2 niveaux, survol visible (requête « focus hierarchy visual weight ») ; ligne + pointillé + étiquette directe + tableau de repli (requête « line chart finance trend accessible »).
- **Écarté** : grille de KPI et de widgets (contraire au rendu humain) ; noir pur et néons ; tables en défilement horizontal ou cartes (mobile) ; carte et clusters (aucun rapport) ; la mise en page des polices « Bold Typography » (le choix de polices est à l'Art).
- **Rien d'apporté** : la répartition des écrans en zones et en pourcentages, le choix du point focal, les trois niveaux d'information, la délégation. Ces choix viennent du brief et du doc de conception, pas du skill.

## 6. À VALIDER PAR RAPHAËL

1. Une seule entrée de menu par écran (11 entrées regroupées en 3 blocs sans titre) : la Fiche joueur sans entrée de menu. Alternative : lui donner une entrée « Joueur » qui ouvre le dernier consulté.
2. Réglage d'affichage Mots / Fourchettes / Chiffres exacts placé au niveau de chaque tableau. Le doc ne dit pas s'il est global ou par écran : je propose global, modifiable aussi sur place.
3. Sélection multiple et actions groupées dans Effectif (« Repos », « Liste de transfert ») : le doc ne les prévoit pas. À retirer si Raphaël les juge inutiles.
4. Le journal de la une d'Actualités en police à empattements non italique (Source Serif 4 gras) : c'est un usage hors des « mots signés du staff » prévu dans le brief.
5. Les chiffres exacts de salaire d'un joueur de mon club dans la Fiche joueur : cohérent avec « finances connues », à confirmer.
6. Tableau de repli et pointillé de projection dans Finances : suppose que le moteur sait produire une projection (non spécifié ; sinon, retirer le pointillé).

## 7. Ce qui reste

- Les noms des 15 autres joueurs viennent de `v2/BRIEF.md` : à placer par le dessinateur.
- Les largeurs en px d'Archivo condensée et les valeurs de couleur de survol : dans `direction-visuelle.md` (Art).
- Aucune requête skill n'a pu être lancée (pas d'outil Bash) : voir les requêtes demandées dans le rapport.
