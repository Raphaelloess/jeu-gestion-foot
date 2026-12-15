# Charte légère des maquettes d'écrans de gestion

Statut : proposition pour les maquettes uniquement. La charte complète (`art/charte-graphique.md`) reste à écrire avec Raphaël.

**Signature visuelle : « un tableau de bord posé sur du papier calme : tout est aligné, rien ne clignote. »**

## 1. Palette (thème clair et thème sombre)

Contrastes : calcul fait à la main avec la formule WCAG (pas d'outil de calcul disponible dans cette session). Ils sont marqués « manuel » : à recontrôler avec un vérificateur de contraste avant de figer. Les marges sont larges, donc une petite erreur ne change pas le verdict. Seuils : texte ≥ 4,5:1, non-texte ≥ 3:1.

| Rôle | Clair | Sombre | Second codage (jamais la couleur seule) |
|---|---|---|---|
| Fond de page | `#F7F7F5` | `#14171C` | : |
| Texte principal | `#1C1F24` (15,4:1) | `#E6E8EB` (14,6:1) | : |
| Texte secondaire (neutre) | `#5A6270` (5,7:1) | `#9AA3AF` (7,0:1) | style plus léger, taille plus petite |
| Filets, bordures (neutre, non-texte) | `#7C8491` (3,5:1) | `#6B7480` (3,8:1) | trait fin continu |
| Action (boutons, liens) | `#1F5FA8` (6,0:1 sur fond ; 6,4:1 texte blanc dessus) | `#6FA8F0` (7,3:1) | libellé verbal + soulignement des liens ; bouton plein = forme rectangle arrondi |
| Alerte (à surveiller) | `#9A5B00` (5,1:1) | `#E0A030` (7,9:1) | icône triangle « ! » + mot « Attention » |
| Positif | `#1E6B3A` (6,1:1) | `#5CC184` (8,1:1) | icône flèche haut ▲ ou coche ✓ + signe « + » |
| Négatif | `#B3261E` (6,1:1) | `#F27A72` (6,7:1) | icône flèche bas ▼ ou croix ✕ + signe « − » |
| Sélection | fond `#DCE8F7` (texte dessus 13,3:1), bord Action 2 px | fond `#26364D` (texte dessus 10,0:1), bord Action 2 px | barre verticale épaisse à gauche de la ligne + bord ; le bord contraste ≥ 3:1 avec le fond de page (6,0:1 clair, 7,3:1 sombre) |

Positif (vert) et Négatif (rouge) se confondent pour un daltonien : c'est pourquoi la flèche, le signe et le mot sont obligatoires, et jamais la teinte seule.

**Règle anti-fuite (note cachée).** Aucune couleur, jauge, étoile, barre de progression ou dégradé ne traduit une valeur que le joueur ne doit pas voir (potentiel, note réelle, moral caché…). Positif/Négatif ne colorent que des faits visibles : un résultat joué, un écart de budget, une variation affichée en chiffres. Un niveau n'est jamais montré par une étoile ou une couleur ; seulement par un libellé ou un chiffre que le doc de conception autorise à montrer (à confirmer avec le chapitre 25).

## 2. Typographie

Deux familles maximum, toutes sur Google Fonts, licence SIL OFL 1.1 (vérification formelle à confier à `business-droits`).

| Candidate | Pour | Contre |
|---|---|---|
| **Inter** | Très lisible en petit, chiffres tabulaires (`font-feature-settings: "tnum"`), nombreuses graisses | Très répandue : peu de personnalité |
| IBM Plex Sans | Caractère sobre, bon `tnum`, lisible | Un peu plus large : moins dense |
| Source Sans 3 | Étroite, bonne densité, chiffres tabulaires | Plus neutre, moins nette à 12 px |

**Recommandation : Inter seule**, une famille suffit (graisses 400, 500, 600). Pas de seconde famille. À VALIDER PAR RAPHAËL.

Chiffres tabulaires obligatoires partout où des nombres s'alignent (tableaux, scores, finances).

Échelle pour 1440×900, base 16 px :

| Usage | Taille / interligne | Graisse |
|---|---|---|
| Légende, pied de tableau | 12 / 16 | 400 |
| Tableau dense, corps secondaire | 14 / 20 | 400, 500 pour l'en-tête |
| Corps de texte (base) | 16 / 24 | 400 |
| Titre de bloc | 20 / 28 | 600 |
| Titre d'écran | 24 / 32 | 600 |
| Chiffre clé (score, solde) | 32 / 40 | 600, tabulaire |

Pas de texte sous 12 px. Pas de texte entièrement en majuscules sur plus de 2 mots.

## 3. Espacement

Grille de 4 px ; pas courants : 4, 8, 12, 16, 24, 32. Marge d'écran 24 px, gouttière 16 px, 12 colonnes à 1440 px. Ligne de tableau 32 px (dense) ou 40 px (confortable). Cible cliquable ≥ 32 px de haut.

## 4. Ton visuel : sobre, dense, calme

- **Sobre.** À faire : aplats, filets fins, une seule couleur d'accent par zone. À éviter : ombres lourdes, dégradés, textures, effets brillants.
- **Dense.** À faire : beaucoup d'information alignée sur la grille, tableaux triables. À éviter : grandes cartes vides, décor qui prend la place des données.
- **Calme.** À faire : peu d'animation, états stables, alertes rares. À éviter : clignotements, pastilles rouges partout, majuscules criardes.

## 5. Identité et images

- Rien ne reprend un autre jeu, un vrai club ou une vraie marque : pas de logo, de maillot ni de style d'interface connus.
- **Écussons** : motifs géométriques génériques (cercle, bouclier simple, chevron, bandes), à 2 couleurs maximum, en vectoriel, créés pour le jeu.
- **Portraits** : silhouette géométrique neutre (cercle + épaules) avec initiales ; aucune photo, aucune ressemblance réelle.
- Icônes : jeu à choisir sous licence libre (par exemple Lucide, ISC, ou Material Symbols, Apache 2.0) ; licence à noter avant usage. À VALIDER PAR RAPHAËL.
- Une image peinte se commande à part, avec l'accord de Raphaël.

## 6. Comment vérifier

Lire ce fichier. Dans une maquette : chaque couleur utilisée figure dans le tableau du §1 et chaque état coloré a son icône ou son libellé. Contrôle conseillé : passer les paires du §1 dans un vérificateur de contraste en ligne et comparer avec les ratios notés.
