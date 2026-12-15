# Structure des menus v6 : mise en page façon FM24 des 7 écrans existants

Sources : `decisions-raphael.md`, 8 captures `references-fm24/` (structure et densité seulement), écrans `maquette/ecrans/` et données `maquette/donnees/` (aucune donnée nouvelle ici : tout ce qui est cité existe déjà dans la maquette v5). Club d'exemple : US Valbrune.

## 1. Cadre commun (1920x1080 de référence, texte >= 14 px)

```
+-----------+----------------------------------------------------------------------------+
| MENU      | [<][>] [Ecusson] [Recherche______] TITRE DE L'ECRAN        Mar. 15 déc. 2026 |
| gauche    |                  sous-titre                                 10:00  [CONTINUER >>]|
| (sections)+----------------------------------------------------------------------------+
|           | Sous-onglet 1 | Sous-onglet 2 | Sous-onglet 3 | ...                          |
| Messages  +----------------------------------------------------------------------------+
| Effectif  | +--TITRE PANNEAU >--+ +--TITRE PANNEAU >--+ +--TITRE PANNEAU >--+            |
| Tactique  | |                   | |                   | |                   |            |
| Entraîne. | +-------------------+ +-------------------+ +-------------------+            |
| ...       |  (panneaux carrés, angles droits, jointifs, titre en capitales + chevron)     |
+-----------+----------------------------------------------------------------------------+
```

- **Menu vertical gauche** (largeur fixe ~200 px, fond = couleur principale du club) : Messages (accueil, pastille du nombre de messages non lus), Effectif, Tactique, Entraînement, Centre médical, Calendrier, Recrutement, Transferts, Club, Finances. Noms français en texte seul, aucune icône copiée de FM (pictos maison optionnels plus tard). Match n'apparaît qu'à J-1 et le jour J (règle v5), dans le même menu, en tête, couleur secondaire. Sections sans écran dessiné (Tactique, Centre médical, Calendrier, Transferts, Club, Finances) : même cadre, panneau central « Pas encore dessiné » (écran `carton`).
- **Barre supérieure** : flèches précédent/suivant (historique d'écrans), recherche (joueur, staff, club, message ; Ctrl+F), identité : titre de l'écran + sous-titre (ex. « Effectif » / « US Valbrune, 16 joueurs »), date et heure à droite, **Continuer** gros bouton couleur secondaire (voir §6 pour son état « bloqué par une décision »).
- **Sous-onglets** : rangée de texte sous la barre, l'onglet actif souligné couleur secondaire. Pas de menus déroulants à chevron (FM en met) : chaque onglet est directement cliquable, donc un clic de moins.
- **Zone de contenu** : grille de panneaux carrés. Chaque panneau a un titre en capitales + `>` (le titre est cliquable et ouvre la vue détaillée du panneau) et un petit menu `v` de panneau (filtre, tri, masquer). Panneaux sombres semi-transparents par défaut, réglage de transparence (voir §5).
- **Couleurs du club** : menu, bandeaux de panneau, onglet actif et bouton Continuer prennent principale/secondaire ; texte toujours blanc ou noir, choisi par calcul de contraste (>= 4,5:1) ; si la paire échoue, le bouton reçoit un liseré clair. Thème sombre seul.
- **Dans toute la grille** : un nom de joueur ou de staff est cliquable partout et ouvre la fiche en volet superposé (Échap ferme). Une ligne de tableau sélectionnée déclenche les actions dans le panneau d'à côté, pas dans une fenêtre.

## 2. Le contenu des panneaux : ce qui remplace les vérités de FM24

| FM24 | Ici |
|---|---|
| Capacité actuelle / potentielle en étoiles | Rien. Un panneau « Ce que dit le staff » : phrase d'observation + signature + fraîcheur (« vu 4 fois, dernière il y a 9 jours »). |
| Note globale, note de rôle (étoiles par poste) | Colonne « Avis du staff » : mot ou fourchette, signé (M.V., I.F., P.D.). |
| Value (valeur marchande) | Supprimée partout. Seul prix visible : l'offre en négociation (écran Recrutement, panneau Négociation). |
| Moral, jauge, bonheur | Rien en jauge. Tendance en mots (« tendu », « serein ») dite par l'adjoint, avec signature et date. |
| Attributs chiffrés 1 à 20 colorés | Niveau Mots : adjectifs. Niveau Fourchettes : « entre 12 et 14 ». Teinte de cellule = confiance de l'observation (pâle = peu vu), jamais le niveau. |
| Forme (20 matchs, note moyenne) | Forme en mots + historique de présences et de minutes (faits, pas de note). |
| Condition / forme physique en cœur vert | Mot signé du médecin (« à surveiller », « frais ») + durée d'indisponibilité en fourchette si blessé. |
| Pros/Cons du coach | Panneau « Forces » / « Doutes » : phrases signées (existe dans le rapport Velasco). |

Le niveau d'information (Mots / Fourchettes) se règle une fois dans Réglages et s'applique à tous les panneaux. Chaque estimation affiche les initiales du signataire ; survol ou focus clavier : nom complet, fonction, fraîcheur.

## 3. Les 7 écrans

### 3.1 Messages (menu Messages, sous-titre « Boîte de messages »)
Sous-onglets : **Tous | Décisions (n) | Staff | Joueurs et agents | Presse et club | Archivés**
```
| LISTE (1/3) ----------------- | MESSAGE LU (1/3) ---------- | CONTEXTE (1/3) -------- |
| Exp. | Objet | Date | Pastille| Corps, boutons de réponse   | Dossier lié : fiche,     |
| (40 lignes visibles)          | (Répondre, Déléguer, Archiver)| prochain match, séance  |
```
- Liste : Expéditeur (nom + fonction), Objet, Date, marqueur « décision requise ». Tri par clic d'en-tête.
- Message lu : texte signé, boutons de réponse en ligne (jamais en chaîne : une réponse = un clic, la confirmation est un second clic au plus).
- Contexte : fiche rapide du joueur cité, ou calendrier de la semaine. Rien de nouveau : liens vers écrans existants.

### 3.2 Effectif (menu Effectif, sous-titre « US Valbrune, 16 joueurs »)
Sous-onglets : **Vue d'ensemble | Poste et rôle | Condition | Contrats | Statistiques de saison | Avis du staff**
```
| EFFECTIF (2/3) ------------------------------------------ | JOUEUR CHOISI (1/3) ------- |
| N° Nom Nat. Poste Âge Contrat Forme Condition Avis Dernier | Identité, contrat, pieds   |
| match Rôle (16 lignes + absents/prêtés en bas)             | Ce que dit le staff (3 lignes)|
|                                                           | Actions : Repos, Groupe... |
| TERRAIN : où joue chacun (1/3) | MATCHS PROCHAINS (1/3) | BLESSURES ET ABSENCES (1/3)|
```
- Colonnes du tableau (celles de v5) : N°, Nom, Nat., Poste (multi), Âge, Contrat, Forme (mot), Condition (mot + signature I.F.), Avis du staff (mot + initiales), Dernier match (minutes), Rôle (titulaire, remplaçant...). Le sous-onglet change le jeu de colonnes, pas la page.
- Joueur choisi : fiche condensée à droite, plus besoin d'ouvrir la fiche pour 90 % des cas.
- Rangée du bas : demi-terrain avec le poste habituel du joueur choisi, calendrier des 3 prochains matchs, blessures avec retour estimé (fourchette, signée I.F.).

### 3.3 Entraînement (menu Entraînement)
Sous-onglets : **Semaine | Groupes | Axes de travail | Retours du staff | Charge**
```
| PLANCHETTE DE LA SEMAINE (2/3) -------------------------- | GROUPES (1/3) ------------- |
| Lun..Dim x Matin / Après-midi : thème + intensité (mots)   | Complet / Gardiens / Allégé |
| clic sur un créneau = modifier                              | / Soins / Absents : joueurs |
| AXES DE TRAVAIL (1/3) | RETOURS DU STAFF (1/3) | CHARGE ET RISQUE (1/3) -------------- |
```
- Planchette : thèmes (Physique, Technique, Plan de jeu principal, Plan de rechange, Coups de pied arrêtés, Opposition, Récupération, Repos), intensité légère/normale/forte, créneau « Match ».
- Groupes : glisser ou touche C, G, A, S sur le joueur sélectionné.
- Retours du staff : phrases signées (M.V., I.F.) après chaque modification, datées. Charge : en mots (« semaine chargée »), signée T.W., jamais de jauge.

### 3.4 Recrutement (menu Recrutement, sous-titre « Liste de suivi, 16 joueurs »)
Sous-onglets : **Liste de suivi | Rapports | Recherche | Négociations | Prêts et contrats**
```
| LISTE DE SUIVI (2/3) -------------------------------------- | RAPPORT DU RECRUTEUR (1/3) |
| Nom Nat. Poste Âge Club Connaissance Avis de Paul Dessange   | Observé n fois, appréciation,|
|                                                               | forces, doutes, comparaison |
| RECHERCHE : filtres (1/3) | CONTRAT CONNU (1/3) | NÉGOCIATION (1/3) : seul prix du jeu    |
```
- Colonnes : celles de v5. « Connaissance » = signalé, aperçu, suivi, connu ; fraîcheur en infobulle. Avis : à recruter, à revoir, pas assez vu, essai possible (signé P.D.).
- Négociation : l'offre en cours (montant, durée) est le seul chiffre d'argent ; pas de valeur à côté.

### 3.5 Causerie (menu Match, J-1 et jour J ; sous-titre « Avant-match, vestiaire »)
Sous-onglets : **Composition | Causerie | Adversaire | Consignes**
```
| ONZE (1/3 : terrain) | RAPPORT ADVERSAIRE (1/3) | CAUSERIE (1/3) : ton + cible (équipe/ligne) |
| BANC ET ABSENTS (1/3)| CAPITAINE (1/3)           | RÉACTIONS DU STAFF (1/3) : phrases signées M.V. |
```
- Tons : Calme, Exigeant, Encourageant, Sec, Détendu ; cible : l'équipe ou une ligne (Défense, Milieu, Attaque). Un clic ton, un clic cible, l'adjoint réagit dans le panneau d'à côté, pas de fenêtre.
- Rapport adversaire : texte de Y.M./P.D. avec confiance en mots (« vu deux fois, confiance moyenne »).

### 3.6 Banc (menu Match, jour J ; sous-titre « Match en cours »)
Sous-onglets : **Banc | Consignes | Remplacements | Adversaire | Statistiques**
```
| JOUEURS EN JEU (1/3) : 11 + condition en mots | MATCH (1/3) : 3D/2D et flux d'événements |
| REMPLAÇANTS (1/3) : banc, durée jouée, avis    | CONSIGNES (1/3) : modifier, Y.M. répond  |
| SUGGESTIONS DU STAFF (2/3, signées) | CHANGEMENTS FAITS (1/3) |
```
- Le moteur produit le match ; l'écran ne montre que ce que le staff voit (pas de note en direct). Le panneau Match reste le plus transparent (§5).

### 3.7 Carton « Pas encore dessiné » (Tactique, Calendrier, Transferts, Club, Finances, Centre médical)
Un seul panneau centré, nom de la section, phrase « Cet écran arrive plus tard », bouton Retour. Les sous-onglets prévus sont déjà listés en grisé pour que le menu soit définitif :
- Tactique : Vue d'ensemble | Joueurs | Coups de pied arrêtés | Capitaines | Plans de match | Instructions adverses (d'après la capture 04).
- Club : Infos | Staff | Installations | Histoire. Finances : Résumé | Revenus | Dépenses | Offre en cours.

## 4. Nombre de clics (depuis n'importe quel écran, menu et sous-onglets visibles)

| Parcours | Chemin | Clics |
|---|---|---|
| Lire un message de décision | Messages > clic ligne | 2 |
| Voir la blessure et le retour estimé de Saint-Aubry | Effectif > clic ligne (panneau de droite) | 2 |
| Mettre Valcourt en groupe allégé | Entraînement > Groupes > clic joueur > touche A (ou bouton) | 3 |
| Changer la séance de mercredi matin | Entraînement > clic créneau > thème | 3 |
| Lire le rapport sur Velasco | Recrutement > clic ligne | 2 |
| Faire une offre pour Velasco | Recrutement > clic ligne > Négociation > Offrir | 3 |
| Donner une causerie sévère à la défense | Match > ton Sec > ligne Défense | 3 |
| Faire un remplacement en match | Banc > clic suggestion > Confirmer | 3 |
| Voir ce que dit un joueur sur le contrat d'un autre | Effectif > Contrats > ligne | 3 |

Règle : aucune action n'exige plus de 3 clics, aucune confirmation n'est une chaîne de fenêtres (confirmation en ligne dans le panneau, annulable). Recherche (Ctrl+F) : fiche en 2 frappes.

## 5. Décor 3D, transparence

- Le décor précalculé (bureau, terrain, vestiaire, banc) occupe tout l'arrière-plan sous la barre, le menu et les panneaux.
- Panneaux sombres à ~80 % d'opacité par défaut (réglable : 100 %, 80 %, 60 %, 40 %). Texte de tableau toujours sur une zone d'au moins 80 % pour garder le contraste, même au réglage minimal (le fond des cellules reste opaque, c'est le cadre et les marges qui deviennent transparents).
- Zones laissées entièrement transparentes (rien de posé) : bande droite des écrans à 2 panneaux, marges entre panneaux (8 px), et sur Match/Banc/Causerie le panneau central (« fenêtre sur le décor »). Sur Messages, la colonne de contexte peut se replier pour dégager le décor.
- Touche **D** : bascule temporaire « voir le décor » (masque les panneaux tant qu'on la tient).

## 6. Clavier

| Touche | Effet |
|---|---|
| Espace | Continuer (hors saisie et hors bouton) ; bouton grisé si une décision bloque, message dit laquelle |
| 1 à 6 | Messages, Effectif, Tactique, Entraînement, Recrutement, Match |
| Alt+← / Alt+→ | Précédent / suivant (flèches de la barre) |
| Ctrl+F | Recherche |
| Ctrl+Tab / Ctrl+Maj+Tab | Sous-onglet suivant / précédent |
| ↑ ↓, Entrée, Origine, Fin | Ligne précédente/suivante, ouvre la fiche |
| Tab, Maj+Tab | Passe d'un panneau à l'autre (anneau de focus 3 px) ; flèches à l'intérieur |
| J / K, R, A, D | Message suivant/précédent, répondre, archiver, dossier (Messages) |
| C, G, A, S | Groupes d'entraînement (choix v5 à valider) |
| D (maintenue) | Voir le décor |
| P | Plan du club ; Échap ferme fiche, volet ou menu |

## 7. Cas limites

- **Liste vide** : le tableau garde ses en-têtes et affiche une ligne « Aucun joueur ne correspond » + bouton « Effacer le filtre » ; panneau sans contenu : une phrase qui dit pourquoi (« Aucun rapport : Paul Dessange n'a pas encore vu ce joueur »).
- **Très long nom** : coupé avec « … » dans le tableau, nom complet en infobulle et en volet ; jamais de retour à la ligne dans une cellule. Même règle pour le nom de club (barre : coupe à 40 caractères) et la signature.
- **Information périmée** : une estimation de plus de 60 jours est grisée avec « ancienne » (seuil à valider).
- **Information manquante** : « Pas encore observé », jamais un 0 ni un tiret seul.
- **Petite fenêtre (1366x768)** : le menu se réduit à ses initiales + survol, la grille passe de 3 à 2 colonnes, les colonnes « Nat. » et « Dernier match » se masquent (réglage v5).
- **Couleurs de club illisibles** : repli automatique sur gris sombre + liseré couleur principale.

## À VALIDER PAR RAPHAËL
1. Menu : « Match » dans le menu seulement les jours de match, ou toujours présent et grisé ? (proposé : grisé, pour ne pas faire sauter le menu).
2. Seuil « ancienne » pour une estimation (proposé : 60 jours).
3. Touches C, G, A, S de l'entraînement (héritées de la maquette v5).
4. Sous-onglets sans menu déroulant (différence volontaire avec FM24, un clic de moins).
5. Fourchettes numériques (« entre 12 et 14 ») au niveau Fourchettes : déjà ouvert depuis la v5.
