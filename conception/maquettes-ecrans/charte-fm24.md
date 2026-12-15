# Charte FM24 « à notre sauce » (maquettes)

Statut : proposition pour les maquettes, à la demande de Raphaël (« que ça ressemble beaucoup plus à FM24, dans l'organisation et les couleurs »). Elle remplace la palette de `charte-legere.md` pour le thème sombre ; le reste de `charte-legere.md` (typographie, espacement, ton) reste valable. Le thème clair de `charte-legere.md` est conservé, mais le thème sombre devient le thème par défaut.

**Honnêteté sur la source.** Rédigé de mémoire, sans recherche web. L'impression générale de FM24 (fond bleu nuit/ardoise, barre latérale plus sombre, panneaux un peu plus clairs, bouton « Continuer » vert en haut à droite, sélection bleue) est un souvenir fiable. Les valeurs hex exactes de FM24 ne sont **pas** connues : celles ci-dessous sont les nôtres, proches par l'esprit. Tout détail de FM24 cité ici est « à vérifier » par Raphaël en regardant le jeu.

**Contrastes.** Formule WCAG calculée à la main (aucun outil dans cette session) : à recontrôler avec un vérificateur avant de figer. Seuils : texte ≥ 4,5:1 ; non-texte ≥ 3:1.

## 1. Organisation de l'écran (inspirée de FM24)

1. **Barre du haut** (pleine largeur, `#101720`) : à gauche nom du manager et date ; au centre recherche ; **à droite le bouton « Continuer »** vert, toujours au même endroit.
2. **Barre latérale gauche** (`#101720`, 220 px) : menus principaux (Boîte de réception, Effectif, Entraînement, Tactique, Transferts, Finances, Club…). L'entrée active a une barre verticale accent de 4 px à gauche, plus le libellé en gras.
3. **Bandeau de club** sous la barre du haut : couleurs du club (§4), avec écusson, nom, ligne de contexte.
4. **Bande d'onglets** horizontale (`#19222D`) sous le bandeau : onglet actif = fond panneau + trait accent de 3 px dessous + libellé en gras.
5. **Contenu en panneaux** (`#1E2733`, coins 4 px) sur fond de page, en 2 ou 3 colonnes, titre de panneau en haut, tableaux denses dedans.

## 2. Palette sombre FM24-like

| Rôle | Hex | Contraste calculé |
|---|---|---|
| Fond de page | `#151C26` | : |
| Barre du haut, barre latérale | `#101720` | : |
| Bande d'onglets | `#19222D` | : |
| Panneau | `#1E2733` | : |
| Séparateur de lignes (décoratif) | `#2C3847` | aucun ratio exigé : il ne porte pas d'information |
| Bordure fonctionnelle (champ, case) | `#7A8899` | 4,2:1 sur panneau ; 4,7:1 sur page |
| Texte principal | `#E8ECF1` | 12,7:1 sur panneau ; 14,4:1 sur page ; 15,2:1 sur barre ; 13,5:1 sur onglets |
| Texte secondaire | `#A3AFBF` | 6,8:1 sur panneau ; 7,7:1 sur page ; 8,1:1 sur barre ; 7,2:1 sur onglets |
| Accent (liens, onglet actif, focus) | `#5AA2F2` | 5,7:1 sur panneau ; 6,4:1 sur page ; 6,8:1 sur barre |
| Sélection de ligne (fond) | `#2A4A75` | texte principal dessus 7,6:1 ; bord accent dessus 3,4:1 |
| Bouton « Continuer » (fond) | `#3FB36B` | texte `#08170E` dessus 6,9:1 ; bouton contre barre du haut 6,8:1 ; contre page 6,4:1 |

Règles issues du calcul :
- **Sélection** : le fond seul ne contraste que 1,7:1 avec le panneau, donc la sélection est toujours marquée par une barre accent de 4 px à gauche et un bord accent de 2 px (3,4:1 contre le fond sélectionné). Dans une ligne sélectionnée, **tout le texte passe en texte principal** : le texte secondaire n'y fait que 4,0:1, ce qui échoue.
- Le bouton « Continuer » porte aussi le mot et une flèche ▶ : il se distingue du vert « positif » par sa forme de bouton plein et son libellé.
- Focus clavier : anneau accent de 2 px, décalé de 2 px, sur tous les éléments actifs.

## 3. Couleurs de statut et second codage

Contrastes sur panneau `#1E2733` (sur page : un peu plus haut).

| Statut | Hex | Contraste | Second codage obligatoire |
|---|---|---|---|
| Positif | `#5CC184` | 6,8:1 | ▲ ou ✓, signe « + », mot (« hausse », « victoire ») |
| Négatif | `#F27A72` | 5,6:1 | ▼ ou ✕, signe « − », mot (« baisse », « défaite ») |
| Alerte | `#E0A030` | 6,6:1 | triangle « ! » et mot « Attention » |
| Information | `#5AA2F2` (accent) | 5,7:1 | icône « i » et libellé |

Vert et rouge se confondent pour un daltonien : l'icône, le signe et le mot sont donc toujours présents ; la teinte seule n'est jamais le message.

## 4. Bandeau de club : le club affiche ses couleurs

Chaque club a deux couleurs (principale P, secondaire S) définies par son écusson. Le bandeau (hauteur 72 px) est un dégradé linéaire horizontal de P (gauche) vers P assombrie de 35 % (droite), avec un filet bas de 4 px en S. L'écusson se pose à gauche.

Exemple fictif, « Club exemple » : P = bordeaux `#8E1B2E`, S = or `#F2C14E`. Texte blanc `#FFFFFF` sur P : 8,9:1. Filet S contre P : 5,3:1. Le dégradé s'assombrit vers la droite, donc le texte blanc ne perd pas de contraste.

Règle automatique, pour tout club : le texte du bandeau est blanc si P est sombre, `#0B0F14` si P est claire ; si le contraste calculé est < 4,5:1, le jeu assombrit (ou éclaircit) P par pas de 10 % jusqu'à passer. Le filet S doit faire ≥ 3:1 contre P, sinon il est remplacé par du blanc. Seul le bandeau (et l'écusson) prend les couleurs du club ; panneaux, tableaux et statuts restent neutres, pour que la lisibilité ne dépende jamais du club choisi.

## 5. Où on s'écarte de FM24 (notre sauce)

- **Aucun code couleur d'attribut de 1 à 20** (le dégradé rouge-vert de FM) : aucune valeur n'est colorée, ni échelle, ni jauge. Un niveau n'est montré que par un libellé ou un chiffre autorisé par le doc (chapitre 25).
- **Aucune note, étoile ni barre** qui trahirait une valeur cachée ; positif/négatif ne colorent que des faits visibles (résultat, écart de budget).
- **Jamais de vert ou rouge seul** : second codage du §3 obligatoire.
- **Une seule police** : Inter (SIL OFL 1.1), chiffres tabulaires. Aucune police, logo, icône ou écusson de FM : écussons géométriques génériques, icônes sous licence libre à noter (Lucide, ISC).
- Moins de décor : pas d'images de fond ni de textures, juste le bandeau de club.

## 6. Comment vérifier

Lire ce fichier. Dans une maquette : (a) la barre du haut, la barre latérale à gauche, le bandeau de club, les onglets, puis des panneaux, dans cet ordre ; (b) « Continuer » vert en haut à droite ; (c) chaque couleur utilisée figure au §2 ou §3 ; (d) tout état coloré a son icône ou son mot. Contrôle conseillé : passer les paires du §2 et §3 dans un vérificateur de contraste en ligne et comparer.

**À VALIDER PAR RAPHAËL** : (1) le thème sombre par défaut ; (2) la sélection bleue ; (3) le vert du bouton « Continuer » (`#3FB36B`) ; (4) le dégradé du bandeau de club.
