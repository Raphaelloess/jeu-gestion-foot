# Composants des écrans de gestion : cap « proche de FM24, à notre sauce »

Statut : proposition de graphiste, écran 1440×900. Couleurs, police et espacements viennent de `charte-légère.md` (Inter, grille de 4 px, marge 24, gouttière 16, ligne dense 32). FM24 est décrit de mémoire : tout ce qui est marqué **(à vérifier)** doit être comparé à des captures par Raphaël. Rien n'est copié : pas de logo, d'icône, de police ni de palette de FM24, seulement des principes de mise en page (non protégeables).

**Règle commune à tous les composants.** Aucune note globale, valeur marchande, jauge, étoile, barre de progression ni dégradé pour une valeur non visible. Un niveau ou une forme se dit par un mot signé (« En hausse », « Fatigué », « Sûr de lui »), un chiffre autorisé, ou une fourchette (« 12 à 15 buts »). Une couleur n'est jamais seule : icône ▲ ▼ ! ✓ ✕ ou mot en plus.

## Ce qu'on garde de FM24 / ce qu'on change (vue d'ensemble)

| Garde | Change |
|---|---|
| Disposition : bandeau club en haut, onglets, sous-onglets, barre latérale à gauche, contenu en cartes denses | Thème clair par défaut (sombre en option) ; FM24 est surtout sombre avec accents colorés **(à vérifier)** |
| Tableaux très denses, colonnes personnalisables, tri au clic | Aucune colonne de note/potentiel/valeur ; des mots et fourchettes à la place |
| Bouton « Continuer » fixe en haut à droite | Aplat bleu Action, sans dégradé ni animation |
| Pastilles de joueurs sur un terrain, flèches de mouvement | Pastille neutre à initiales, pas de jauge de forme autour |

## 1. Tableau de joueurs dense
- **Dimensions** : pleine largeur de contenu, soit 1128 px (1440 − barre latérale 240 − marges 24+24 − espace 24 ; voir §5). En-tête 32 px, ligne 32 px (dense) ou 40 px (confortable). Texte 14/20, chiffres tabulaires. Env. 20 lignes visibles sur 900 px.
- **Colonnes** (de gauche à droite) : pastille de statut 24 px, portrait 24 px, Nom (flexible, min 160), Poste (56), Âge (48), Rôle (120), Forme en mot (112), Condition en mot (112), Contrat fin (80), Minutes jouées (72). Choix des colonnes par le joueur ; jamais de colonne « note » ni « valeur ».
- **En-têtes triables** : clic = tri croissant, 2e clic = décroissant, 3e = retour. Flèche ▲/▼ 12 px + `aria-sort` ; colonne triée en graisse 600 et soulignée.
- **États** : normal (fond page, filet bas 1 px neutre) ; zébrure très légère une ligne sur deux (option, FM24 en a une **(à vérifier)**) ; survol = fond `#EDEFF3` / `#1D232C` ; sélection = fond Sélection + barre gauche 4 px + bord Action 2 px ; focus clavier = contour 2 px Action décalé ; vide = ligne unique « Aucun joueur ne correspond à ce filtre » + lien « Effacer le filtre » ; erreur = bandeau 40 px Négatif avec ✕ et message verbal.
- **Garde** : densité, tri multiple, clic droit = menu d'actions. **Change** : pas d'attributs 1-20 colorés ; ce que le joueur voit de ses attributs est décidé par la Conception (ch. 25, à confirmer).

## 2. Carte / panneau avec titre
- Largeur = multiples de colonne (12 colonnes, gouttière 16). Hauteurs libres, multiples de 8. Padding 16, bord 1 px neutre, rayon 4, fond = fond de page (pas d'ombre).
- Barre de titre 40 px : titre 20/28 graisse 600 à gauche, action secondaire (lien « Voir tout ») à droite, filet bas 1 px.
- États : normal, survol du lien, réduit (titre seul 40 px, chevron ▸), vide (phrase d'état + action), erreur (message + « Réessayer »).
- **Garde** : cartes de contenu à titre. **Change** : titre en minuscules sobres, pas de bandeau coloré saturé **(FM24 colore les titres : à vérifier)**.

## 3. Fiche joueur : portrait et bandeau
- **Bandeau** 1128×120 px en haut de la fiche : portrait 96×96 à gauche (silhouette géométrique + initiales, cf. charte §5), nom 24/32, ligne « poste · âge · nationalité fictive · club » 14/20, écusson 32 px, pastilles de statut à droite.
- Sous le bandeau : sous-onglets (Aperçu, Attributs visibles, Historique, Contrat, Santé), puis cartes de 4 à 6 colonnes.
- Blocs en mots : « Forme récente : en hausse ▲ », « Condition : légèrement fatigué ! », « Humeur affichée : mot seulement, jamais jauge ». Fourchettes pour les projections (« 6 à 9 buts cette saison »).
- États : sélectionné (bord Action), blessé (pastille + mot « Blessé · retour dans 3 à 4 semaines »), joueur adverse (bandeau identique, champs inconnus = « Inconnu », jamais masqués par un tiret trompeur).
- **Garde** : bandeau + sous-onglets. **Change** : pas de carte hexagone/radar ni couleurs d'attributs **(à vérifier : FM24 en a)** ; aucune photo.

## 4. Onglets du haut et sous-onglets
- **Onglets du haut** : barre de 48 px sous le bandeau club, texte 16/24 graisse 500, hauteur de cible 48, largeur selon texte + 2×16 de marge. Actif : graisse 600, fond Sélection léger, trait bas Action 3 px. Survol : fond `#EDEFF3`. Focus : contour 2 px. Désactivé : texte secondaire + mot « Indisponible » en infobulle.
- **Sous-onglets** : 36 px, texte 14/20, actif souligné 2 px Action, pas de fond. Max 8 par rangée ; au-delà, menu « Plus ».
- **Garde** : deux niveaux de navigation horizontale. **Change** : un seul fond actif (pas de dégradé de FM24 **(à vérifier)**).

## 5. Barre latérale
- Largeur 240 px (réductible à 56 px, icônes seules + infobulle), hauteur = reste de l'écran. Entrées de 40 px : icône 20 px (Lucide, ISC, à valider) + libellé 14/20. Groupes séparés par un filet et un petit titre 12/16.
- États : normal, survol (fond `#EDEFF3`), actif (barre gauche 4 px + fond Sélection + graisse 600), avec compteur textuel (« 3 nouveaux ») plutôt qu'une pastille rouge seule.
- **Garde** : colonne gauche fixe avec grandes rubriques (Équipe, Entraînement, Transferts, Club…) **(intitulés exacts FM24 : à vérifier)**. **Change** : compteurs verbaux, jamais de rouge criard.

## 6. Pastille de statut
- 24×24 px, rond ou carré arrondi, **forme + icône + mot** : ✓ « Apte », ! « À surveiller », ✕ « Indisponible », ▲ « Progresse », ▼ « Recule », ⏸ « Suspendu », ✉ « Contrat à discuter ».
- Contenu : icône 14 px seule dans les tableaux (le mot est en infobulle et lisible par lecteur d'écran) ; icône + mot dans les fiches (pastille de 24 px de haut, mot 12/16).
- États : normal, survol (infobulle après 300 ms), sélectionné (bord Action). Couleurs uniquement celles du §1 de la charte légère.
- **Garde** : petites icônes de statut dans les listes. **Change** : forme différente par statut, pour le daltonisme.

## 7. Bouton principal « Continuer »
- 160×40 px, haut-droit du bandeau club, fond Action `#1F5FA8` texte blanc 16/24 graisse 600, rayon 4, libellé verbal changeant selon le contexte (« Continuer », « Jouer le match », « Voir le résultat »).
- États : normal ; survol (fond un cran plus foncé `#194F8C`) ; appuyé (idem + décalage 1 px) ; focus (contour 2 px décalé de 2) ; désactivé (fond neutre, texte secondaire, avec motif écrit sous le bouton : « Compose ton équipe d'abord ») ; en attente (texte « Calcul… », sans spinner tournant).
- **Garde** : bouton unique, toujours au même endroit. **Change** : rien ne clignote ; la raison d'un blocage est écrite, pas seulement grisée.

## 8. En-tête de club
- Bandeau 1440×72 px : écusson 40 px (géométrique, 2 couleurs max), nom du club 20/28, ligne secondaire « date · compétition · prochaine échéance » 14/20, à droite recherche (240×32) puis « Continuer ».
- États : normal ; changement de jour = date en graisse 600 une seconde ; message important = lien texte « 2 messages » (pas de cloche rouge).
- **Garde** : écusson + nom + date en tête, constante sur tous les écrans. **Change** : pas de couleurs de club en fond de bandeau **(FM24 les utilise : à vérifier)** ; fond neutre, écusson seul porteur de couleur.

## 9. Terrain tactique : pastilles et flèches
- Terrain 640×800 px (portrait) ou 800×520 (paysage), fond neutre `#EDEFF3` / `#1D232C`, lignes 2 px neutre `#7C8491`. Vue de dessus.
- **Pastille de joueur** 40×40 px, cercle fond page, bord 2 px neutre, initiales 14/20 en dessous le nom court 12/16. Pas de numéro de maillot obligatoire. Pas d'anneau de forme ni de couleur d'état de forme.
- États : normal ; survol (bord 3 px) ; sélectionné (bord Action 2 px + fond Sélection) ; glissé (opacité 0,8 + ombre 2 px, seule exception) ; hors poste = pastille avec « ! » et infobulle « Joue hors de son poste » ; vide = cercle pointillé « + ».
- **Flèches de mouvement** : trait 2 px Action, pointe pleine, tirets pour une course sans ballon, plein pour un mouvement avec ballon (second codage en plus de la couleur). Max 3 flèches par joueur.
- **Garde** : placement libre à la souris, flèches d'instructions **(détails FM24 : à vérifier)**. **Change** : l'effet d'une consigne est écrit en mot (« Plus direct »), jamais en note de qualité de la formation.

## 10. Calendrier hebdomadaire
- Grille 7 colonnes × lignes (matin, après-midi, soir) ; colonne ≈ 150 px dans 1128 px ; cellule 150×88. En-tête de jour 32 px (« Lun 14 »).
- Contenu d'une cellule : étiquette 14/20 (« Entraînement collectif », « Match · Dom. », « Repos ») avec icône 16 px. Un type = une icône + un libellé ; couleur facultative.
- États : normal, jour courant (bord 2 px Action + mot « Aujourd'hui »), jour passé (texte secondaire), sélectionné (Sélection), vide (« Rien de prévu »), conflit (! « Match et entraînement le même jour »).
- **Garde** : vue semaine avec séances par moment de la journée **(vue FM24 : à vérifier)**. **Change** : pas de remplissage coloré saturé par type.

## 11. Curseurs
- Piste 4 px de haut, largeur 240 px ; poignée 24×24 px (cible 32) ; crans visibles tous les paliers ; 5 paliers maximum, **chaque cran porte un mot** (« Prudent · Équilibré · Offensif »), jamais un nombre brut seul.
- États : normal ; survol (poignée +2 px de bord) ; actif (bord Action 2 px + valeur écrite au-dessus) ; focus clavier (flèches gauche/droite changent d'un cran) ; désactivé (neutre + raison écrite).
- La partie « remplie » de la piste n'est PAS colorée (sinon elle ressemble à une jauge) : piste uniforme, seule la poignée indique la position.
- **Garde** : curseurs à paliers pour consignes d'équipe. **Change** : mots aux crans, piste non remplie.

## 12. Indicateurs de forme et d'état (sans jauge ni note)
- **Format** : icône + mot signé, 14/20, à la place de toute barre : « ▲ En hausse », « ▬ Stable », « ▼ En baisse » ; « ✓ Frais », « ! Fatigué », « ✕ Épuisé » ; pour l'humeur, un mot (« Serein », « Mécontent ») seulement quand le doc de conception autorise de l'afficher (ch. 25, à confirmer).
- **Fourchettes** pour les attentes : « 3 à 5 passes décisives » ; l'écart entre bornes reflète l'incertitude connue du staff, pas la vérité cachée.
- **Historique de forme** : cinq puces textuelles (« V V N D V », avec lettre, pas seulement la couleur) sur les derniers matchs joués : fait visible, donc autorisé.
- **Interdits** : étoiles, barres, anneaux, cercles de progression, couleurs graduées, chiffre unique « sur 100 ».

## À VALIDER PAR RAPHAËL
1. Thème clair par défaut, au risque de s'éloigner de l'allure sombre de FM24 : préfère-t-il le sombre par défaut ?
2. Les mots précis des états de forme et de condition (liste ci-dessus) : à confirmer avec le chapitre 25.
3. Quelles colonnes le tableau de joueurs montre par défaut (dépend de ce que la Conception autorise).
4. Jeu d'icônes (Lucide proposé, licence à faire vérifier par `business-droits`).

## Comment vérifier
Lire ce fichier. Pour chaque composant, contrôler : dimensions données, états listés, rien qui ressemble à une note, jauge ou étoile. Comparer ensuite les points « à vérifier » avec des captures de FM24 prises par Raphaël.
