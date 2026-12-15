# Typographie et disposition « faites à la main » (maquettes 1440×900)

Complète `charte-v2.md` : elle remplace sa typographie (Inter partout, titres de panneau en petites capitales S avec chevron). Couleurs, contrastes, statuts, aucune note ni jauge : inchangés. Lu dans `Effectif.dc.html` : Inter partout, 12 à 14 px presque partout, titres de panneau identiques, bouton « CONTINUER » » en capitales espacées. Pas de recherche web : les points marqués « à vérifier » le sont au premier rendu.

## 1. Diagnostic : ce qui sent l'IA

1. **Une seule famille, Inter, pour tout.** Titre, tableau, bouton, note : même visage neutre, donc aucune voix.
2. **Des tailles trop proches** (12, 13, 14 px). Pas de hiérarchie : tout a la même importance, l'œil ne sait pas où entrer.
3. **Petites capitales espacées + couleur d'accent + chevron « › »** sur chaque titre de panneau. Recette de gabarit, répétée à l'identique sur tous les écrans.
4. **Pastilles partout** (contour + fond teinté + icône + mot) et symboles « ✓ ✕ ▲ » tapés en texte : ils changent de corps et de graisse selon la police de secours, et font tableau de bord générique.
5. **Tout est dans une boîte** : panneaux translucides à bord fin, coins arrondis, tous pareils. Le regard n'a pas de repos.
6. **Symétrie et grille parfaite** : colonnes égales, blocs de même poids, aucun écran n'a de « héros ».
7. **Le texte est neutre et sans auteur** (« 16 joueurs · aucun total »). Rien ne dit qui parle.
8. **Dégradés et teinte uniforme** sur tout l'écran : l'effet « skin » est appliqué partout avec la même intensité.

## 2. Le choix des polices (toutes Google Fonts, SIL OFL ; licence à faire confirmer par `business-droits`)

| Rôle | Police (nom exact) | Graisses | Pourquoi |
|---|---|---|---|
| Titres, gros nom, gros chiffre, onglets | **Barlow Condensed** | 500, 600, 700 | Condensée, droite, d'esprit signalétique de stade ; affirmée sans être agressive. Chiffres nets et étroits. |
| Lecture, tableaux, boutons | **Source Sans 3** | 400, 600, 700 + italique 400 | Humaniste : lettres plus ouvertes et plus chaleureuses qu'Inter, très lisible à 14 px. |
| Mots du staff, notes signées | **Source Serif 4** (italique) | 400 italique, 600 italique | Une plume : la seule empattée de l'interface, réservée aux voix humaines. |

Alternatives si le rendu déçoit : titres **Oswald** ou **Saira Condensed** ; lecture **Alegreya Sans** (plus calligraphique) ou **Atkinson Hyperlegible** (le plus sûr pour l'accessibilité).

**Chiffres tabulaires** : à garder partout où l'on compare en colonne (dates, âges, scores, classement, effectifs, heures). Activer `font-variant-numeric: tabular-nums`. À vérifier au premier rendu que les trois polices fournissent bien ces chiffres ; sinon, Source Sans 3 pour les colonnes. Le gros chiffre isolé reste en proportionnel.

### Échelle (px, 1440×900, interlignage en px)

| Usage | Police, graisse | Taille / interligne | Casse |
|---|---|---|---|
| Gros nom ou gros chiffre (un par écran) | Barlow Condensed 700 | 72 / 68 | Capitales pour un nom, chiffre libre |
| Titre d'écran | Barlow Condensed 600 | 34 / 38 | Capitales, espacement 0 |
| Titre de panneau | Barlow Condensed 600 | 21 / 26 | Première lettre majuscule, couleur texte principal |
| Texte courant, lignes de tableau | Source Sans 3 400 | 15 / 22 | Normale |
| Nom de joueur dans le tableau | Source Sans 3 600 | 15 / 22 | Normale |
| En-tête de colonne | Source Sans 3 600 | 13 / 16, secondaire | Normale (pas de capitales) |
| Note signée du staff | Source Serif 4 italique 400 | 16 / 24 | Normale |
| Bouton | Barlow Condensed 600 | 18 / 20 | Capitales, espacement +2 % |
| Minimum absolu | Source Sans 3 400 | 13 / 18 | Jamais en dessous |

Interlignage : 1,45 pour le texte courant, ≤ 1,1 pour les gros titres. Largeur de ligne de texte : 60 à 75 caractères. Alignement à gauche, jamais justifié.

## 3. Huit règles de détail

1. **Hiérarchie très marquée** : de 72 à 15 px, chaque niveau fait au moins 1,4 fois le précédent. Pas de taille intermédiaire.
2. **Un héros par écran** : un seul gros nom ou un seul gros chiffre (le prochain adversaire, la date du match, le nom du joueur ouvert). Tout le reste est calme. Pas de chiffre héros qui serait une note : un effectif, une date, un score réel seulement.
3. **Des filets plutôt que des boîtes** : séparer par un filet de 1 px (P 45 %) ou par du blanc. Un panneau en boîte seulement s'il contient une action. Fin des bords sur chaque bloc.
4. **Alignements francs** : tout sur une ligne de base commune à gauche ; colonnes de chiffres alignées à droite ; marges de 24 et 48 px seulement. Une asymétrie assumée : colonne principale large (environ 2/3) contre colonne étroite.
5. **Peu de pastilles** : le statut est un mot simple, en gras ou en italique, précédé d'une vraie icône vectorielle (Lucide) de 16 px, jamais d'un caractère « ✓ ✕ ▲ » tapé. Pastille pleine seulement pour l'alerte. Le second codage non coloré de `charte-v2.md` §3 reste obligatoire (forme + mot).
6. **Textes signés, en italique, ton humain** : le staff parle en phrase, signée. Exemple : « Il a perdu un pas depuis la blessure. — Marc Delorme, adjoint ». Source Serif 4 italique, nom en Source Sans 3 13 px secondaire. Jamais de note ni de jauge : des mots et des fourchettes.
7. **Titres de panneau sobres** : fin des petites capitales dorées et du chevron. Un titre en Barlow Condensed, couleur principale, filet S de 2 px et 32 px de long en dessous. L'or ne marque que : la sélection, ce filet, l'action principale.
8. **Texte de l'interface à la première personne du métier** : verbes et phrases (« Tu joues Valbrune samedi »), pas d'étiquettes froides ; casse normale partout sauf titre d'écran et bouton ; pas de « · » séparateurs en série, une virgule ou un retour à la ligne ; pas d'emoji.

Compatibilité : contrastes inchangés (texte principal, secondaire, S ; plus petit corps 13 px) ; rien ne repose sur la couleur seule ; aucune note, étoile, jauge ni valeur.

## 4. Comment vérifier

Lire ce fichier, puis refaire `Effectif.dc.html` avec ces règles et comparer à l'ancien : un gros nom unique en haut, titres en condensé sans capitales dorées, une note signée en italique serif, tableau en Source Sans 3 à chiffres alignés. Test des trois clubs de `charte-v2.md` à refaire ensuite.

**À VALIDER PAR RAPHAËL** : le trio Barlow Condensed / Source Sans 3 / Source Serif 4 (ou une alternative), et le remplacement de la règle « Inter, petites capitales S + chevron » de `charte-v2.md` §4.
