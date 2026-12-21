# Arbre des menus et sous-menus (v8)

Périmètre : CONTENU et STRUCTURE uniquement, aucune apparence (Raphaël fait le visuel ailleurs, d'après `v6/references-raphael-21-dec/`). Sources : doc `conception/version-independant/` (ch. 1 à 29), `v7/contenu-3-ecrans.md`, `v5/lieux-et-ecrans.md`.
Le détail de chaque écran (panneaux, données, actions, liens, moments) est dans `contenu-des-ecrans.md` et `rubriques/`.

## 0. Principes de structure (rappel des décisions déjà prises)

| Principe | Application |
|---|---|
| Menu principal à gauche, partout | Même les images ref-08 (Transferts) et ref-09 (Compétitions), qui montrent une barre en haut, passent au menu gauche (décision de Raphaël : « Menus à gauche »). Leur contenu est repris, pas leur navigation. |
| Sous-onglets sous le titre de la rubrique | Niveau 2 de l'arbre. Le niveau 3 = sous-vues ouvertes dans l'onglet (liste latérale, volet ou page dédiée avec retour). |
| Barre haute fixe | Précédent/suivant, recherche, boîte (badge), staff, aide, réglages, date/heure/météo, Continuer. |
| 2 à 3 clics maximum | Contrôle en section 5. |
| Aucune vérité affichée | Pas de note globale, étoile, potentiel, valeur marchande, jauge de moral. Jugements en mots/fourchettes, signés. Seul prix visible : une offre en négociation (voir questions 4 à 6). |
| Trois niveaux d'information | Réglage global « Mots · Fourchettes · Chiffres » (ch. 25), modifiable sur place depuis l'en-tête de tout écran qui porte une estimation. Défaut : Mots. |
| Délégation | Rubrique Staff > Délégation, rappelée par un bandeau « Confié à M. Valiot / Je décide » sur chaque écran délégable. |

## 1. L'arbre

Légende : **(ref)** = sous-onglet présent dans les images de Raphaël ; **(v7)** = déjà écrit dans `contenu-3-ecrans.md` ; **(+)** = ajouté d'après le doc, justification en section 4.

### 0. Barre haute et couche système

- 0.1 Précédent / Suivant (historique de navigation)
- 0.2 Recherche globale
  - 0.2.1 Résultats par type : joueurs, clubs, compétitions, staff, agents, messages
- 0.3 Boîte de réception (icône + badge) → 2
- 0.4 Staff (icône) → 7
- 0.5 Aide
  - 0.5.1 Aide de l'écran en cours
  - 0.5.2 Glossaire (niveaux de connaissance, termes tactiques, termes du marché)
  - 0.5.3 Conseils de l'adjoint (premières semaines)
  - 0.5.4 Raccourcis clavier
- 0.6 Réglages (en partie)
  - 0.6.1 Information et affichage (mots/fourchettes/chiffres, langue)
  - 0.6.2 Accessibilité (taille du texte, contrastes, daltonisme, animations, tout au clavier)
  - 0.6.3 Match (vitesse, mode réaliste)
  - 0.6.4 Délégation par défaut
  - 0.6.5 Sauvegardes (libres, ligne de temps unique)
  - 0.6.6 Contenus sensibles (thèmes désactivables)
  - 0.6.7 Textes (modèle de langue local, option)
- 0.7 Date, heure, météo (infobulle du prochain match ; clic → 12)
- 0.8 Continuer
  - 0.8.1 Fenêtre « Ce qui bloque » (décisions en attente)
  - 0.8.2 Arrêt sur événement (message, blessure, offre, fin de fenêtre)

### 1. Vue d'ensemble

- 1.1 Accueil (ref, v7)
- 1.2 Mon profil (v7)
  - 1.2.1 Identité de jeu · 1.2.2 Réputation · 1.2.3 Diplômes
- 1.3 Mon contrat (v7)
  - 1.3.1 Engagements pris à l'embauche · 1.3.2 Bilan de fin de saison
- 1.4 Promesses (v7)
- 1.5 Relations (v7)
- 1.6 Historique (v7)
  - 1.6.1 Carrière · 1.6.2 Offres, licenciement, chômage

### 2. Boîte de réception

- 2.1 Toutes (ref) · 2.2 Équipe (ref) · 2.3 Recrutement (ref) · 2.4 Direction (ref) · 2.5 Compétitions (ref) · 2.6 Joueurs et agents (+) · 2.7 Médias (+)
- 2.8 Dossiers : Décisions en attente · Envoyés · Archives (v5)
- 2.9 Message ouvert (type standard)
  - 2.9.1 Message à décision · 2.9.2 Message avec pièce jointe (rapport) · 2.9.3 Événement à choix (incident, zone d'ombre, offre d'agent)
- 2.10 Conférence de presse (+)

### 3. Effectif

- 3.1 Vue d'ensemble (ref, v7)
- 3.2 Équipe première (ref, v7)
  - 3.2.1 Vue Statut · 3.2.2 Vue Contrats · 3.2.3 Vue Saison · 3.2.4 Vue Rôles
- 3.3 Équipe réserve (ref, v7)
- 3.4 Prêts (ref, v7)
  - 3.4.1 Prêtés ailleurs · 3.4.2 Prêtés chez nous
- 3.5 Contrats (+)
  - 3.5.1 Échéances · 3.5.2 Grille salariale
- 3.6 Planification (+)
  - 3.6.1 Organigramme sportif · 3.6.2 Projection sur trois saisons · 3.6.3 Équilibres et quotas
- 3.7 Rapports d'effectif (ref, v7)
  - 3.7.1 Adéquation au système · 3.7.2 Rapports médical et analyste

### 4. Dynamique

- 4.1 Vue d'ensemble (ref)
- 4.2 Leaders et clans (+)
- 4.3 Entretiens (+)
  - 4.3.1 Demandes des joueurs · 4.3.2 Entretien à choix
- 4.4 Discipline (+)
  - 4.4.1 Règlement · 4.4.2 Sanctions
- 4.5 Incidents (+)
- 4.6 Plan de jeu et vestiaire (+)
- 4.7 Demandes de départ et joueurs courtisés (+)

### 5. Tactique

- 5.1 Vue d'ensemble (ref)
- 5.2 Composition (+)
  - 5.2.1 Onze de départ · 5.2.2 Banc et remplaçants
- 5.3 Philosophie (ref)
  - 5.3.1 Identité sur cinq axes · 5.3.2 Affinités de l'effectif · 5.3.3 Jeu voulu contre jeu produit
- 5.4 Structures (ref)
  - 5.4.1 Photos par zone de ballon · 5.4.2 Variantes face au pressing / au bloc bas · 5.4.3 Sécurité, occupation, surcharge
- 5.5 Rôles (ref)
  - 5.5.1 Rôle par situation · 5.5.2 Curseurs d'un rôle · 5.5.3 Connaissance et adéquation
- 5.6 Comportements (ref ; niveau Expert)
  - 5.6.1 Groupes de rotation · 5.6.2 Liens · 5.6.3 Circuits · 5.6.4 Règles sur mesure
- 5.7 Phases de jeu (ref)
  - 5.7.1 Relance · 5.7.2 Progression · 5.7.3 Dernier tiers · 5.7.4 Transition offensive · 5.7.5 Transition défensive · 5.7.6 Bloc · 5.7.7 Plan de pressing · 5.7.8 Gestion du match
- 5.8 Coups de pied arrêtés (ref)
  - 5.8.1 Attaque · 5.8.2 Défense · 5.8.3 Penalties et tireurs · 5.8.4 Rendement par combinaison
- 5.9 Plans de match (ref)
  - 5.9.1 Trois plans · 5.9.2 Règles conditionnelles · 5.9.3 Délégation à l'adjoint
- 5.10 Préparation adverse (ref)
  - 5.10.1 Rapport d'avant-match · 5.10.2 Consignes ciblées · 5.10.3 Confrontation
- 5.11 Familiarité (+)
  - 5.11.1 Par famille · 5.11.2 Budget de complexité
- 5.12 Essais et partage (+)
  - 5.12.1 Opposition interne et amicaux · 5.12.2 Importer / exporter · 5.12.3 Banc d'essai (hors carrière)

### 6. Entraînement

- 6.1 Plan hebdomadaire (ref, v5)
  - 6.1.1 Fiche d'un créneau · 6.1.2 Modèles de semaine
- 6.2 Groupes (ref, v5)
- 6.3 Développement individuel (ref, v5)
- 6.4 Travail tactique (+)
- 6.5 Charges et récupération (ref)
- 6.6 Bilan et retours du staff (+)

### 7. Staff

- 7.1 Vue d'ensemble (ref : icône Staff)
- 7.2 Délégation (+)
  - 7.2.1 Domaines confiés · 7.2.2 Couches tactiques confiées
- 7.3 Fiches du staff (+)
- 7.4 Recruter du staff (+)
- 7.5 Contrats du staff (+)

### 8. Centre médical (+)

- 8.1 Infirmerie
- 8.2 Diagnostics et décisions
  - 8.2.1 Fiche de blessure · 8.2.2 Retour anticipé · 8.2.3 Opération ou repos
- 8.3 Charge et prévention
- 8.4 Visites médicales
- 8.5 Historique médical
- 8.6 Équipe médicale

### 9. Jeunes (+)

- 9.1 Vue d'ensemble
- 9.2 Équipe de jeunes
  - 9.2.1 Effectif · 9.2.2 Championnat de jeunes · 9.2.3 Regarder un match
- 9.3 Promotion annuelle
- 9.4 Tri de l'été
- 9.5 Passage chez les pros
- 9.6 Former pour le système
- 9.7 Investissement

### 10. Recrutement

- 10.1 Centre de recrutement (ref)
- 10.2 Recherche (+, présente dans ref-07)
  - 10.2.1 Filtres · 10.2.2 Statistiques (tableau, centiles, nuage de points)
- 10.3 Liste de suivi (ref)
- 10.4 Priorités (ref)
  - 10.4.1 Fiches de poste · 10.4.2 Manques repérés
- 10.5 Réseau de recrutement (ref)
  - 10.5.1 Recruteurs · 10.5.2 Missions · 10.5.3 Capacité et trajets · 10.5.4 Bilan des recruteurs
- 10.6 Rapports (ref)
  - 10.6.1 Rapports de joueurs · 10.6.2 Désaccords · 10.6.3 Bilans de recrues
- 10.7 Mercato (ref)
- 10.8 Évaluer l'homme (+)

### 11. Transferts

- 11.1 Vue d'ensemble (+)
  - 11.1.1 Dernier jour de la fenêtre
- 11.2 Dossiers en cours (+)
  - 11.2.1 Dossier d'une opération
- 11.3 Négociation (ref-08)
  - 11.3.1 Négociation avec le club · 11.3.2 Conditions personnelles · 11.3.3 Vue d'ensemble de l'opération
- 11.4 Offres reçues (+)
- 11.5 Ventes et départs (+)
- 11.6 Prêts (+)
- 11.7 Agents (+)
- 11.8 Marché (+)
  - 11.8.1 Registre des transactions · 11.8.2 Rumeurs et presse
- 11.9 Budget et engagements (+)
- 11.10 Relations entre clubs (+)

### 12. Calendrier

- 12.1 Mois · 12.2 Matchs · 12.3 Agenda de présence (+) · 12.4 Échéances (+)

### 13. Compétitions (sélecteur de compétition en tête)

- 13.1 Vue d'ensemble (ref-09) · 13.2 Classement · 13.3 Calendrier · 13.4 Résultats · 13.5 Statistiques · 13.6 Récompenses
- 13.7 Règlement (+) · 13.8 Discipline (+) · 13.9 Archives (+) · 13.10 Sélections nationales (+)

### 14. Statistiques (centre d'analyse)

- 14.1 Synthèse de l'analyste (niveau 1)
  - 14.1.1 Après le match · 14.1.2 Bilan mensuel
- 14.2 Tableaux de bord (niveau 2)
  - 14.2.1 Match · 14.2.2 Mois · 14.2.3 Saison · 14.2.4 Joueur
- 14.3 Équipe · 14.4 Joueurs · 14.5 Adversaires · 14.6 Jeu voulu contre jeu produit · 14.7 Exécution tactique · 14.8 Marché en données
- 14.9 Atelier libre (niveau 3) · 14.10 Mesures et alertes · 14.11 Diagnostic guidé · 14.12 Journal des changements et essais

### 15. Club

- 15.1 Vue d'ensemble
- 15.2 Direction
  - 15.2.1 Le président · 15.2.2 Demandes à la direction · 15.2.3 Objectifs du conseil
- 15.3 Finances
  - 15.3.1 Tableau · 15.3.2 Recettes · 15.3.3 Dépenses · 15.3.4 Comptabilité des transferts · 15.3.5 Règle financière · 15.3.6 Financement et crise
- 15.4 Infrastructures
  - 15.4.1 Installations · 15.4.2 Stade et pelouse · 15.4.3 Travaux · 15.4.4 Ville
- 15.5 Supporters
- 15.6 Médias
  - 15.6.1 Fil d'actualité · 15.6.2 Journalistes · 15.6.3 Récits en cours
- 15.7 Histoire

### 16. Jour de match (mode plein écran, entré par Continuer)

- 16.1 Avant le match
  - 16.1.1 Composition finale · 16.1.2 Rapport d'avant-match · 16.1.3 Causerie
- 16.2 Pendant le match
  - 16.2.1 Terrain 2D · 16.2.2 Données en direct et alertes · 16.2.3 Consignes criées · 16.2.4 Remplacements · 16.2.5 Changement de plan
- 16.3 Mi-temps
  - 16.3.1 Synthèse de l'analyste · 16.3.2 Deux actions sur quatre
- 16.4 Tirs au but
- 16.5 Après le match
  - 16.5.1 Causerie d'après-match · 16.5.2 Conférence de presse (→ 2.10) · 16.5.3 Rapport de match
- 16.6 Incidents (expulsion du manager, report)
- 16.7 Revoir un match (caméra sur un joueur)

### 17. Fiches transversales (superposées, retour = Échap)

- 17.1 Fiche joueur du club (ref-04, v7) : Résumé · Rapports · Parcours · Stats · Contrat · Développement · Historique
- 17.2 Fiche joueur observé (autre club, ref-07) : Rapports · Infos · Contexte · Suivi
- 17.3 Fiche club adverse · 17.4 Fiche staff · 17.5 Fiche agent · 17.6 Fiche président · 17.7 Fiche arbitre · 17.8 Fiche journaliste · 17.9 Fiche match

### 19. Hors partie (menu principal et modes)

- 19.1 Menu principal
- 19.2 Nouvelle carrière (assistant)
  - 19.2.1 Monde · 19.2.2 Manager · 19.2.3 Point de départ · 19.2.4 Candidature et entretien d'embauche · 19.2.5 Réglages de départ · 19.2.6 Récapitulatif
- 19.3 Charger / sauvegardes · 19.4 Défis · 19.5 Banc d'essai tactique · 19.6 Laboratoire · 19.7 Observateur
- 19.8 Multijoueur local : 19.8.1 Configuration · 19.8.2 Passage de tour
- 19.9 Éditeur : 19.9.1 Clubs et joueurs · 19.9.2 Compétitions · 19.9.3 Textes et traductions
- 19.10 Atelier de partage · 19.11 Options (mêmes réglages que 0.6) · 19.12 Fin de mandat et reprise (licenciement, retraite, nouveau personnage)

(Il n'y a pas de rubrique 18 : réglages et aide sont en 0.5 et 0.6.)

## 2. Tableau récapitulatif (écrans de niveau 1 et 2)

Les sous-vues de niveau 3 sont décrites une par une dans `contenu-des-ecrans.md`.

| Id | Nom | Rubrique | Rôle | Ch. |
|---|---|---|---|---|
| 0.2 | Recherche globale | Barre haute | Retrouver un joueur, un club, une compétition, un message | 25 |
| 0.5 | Aide | Barre haute | Apprendre : adjoint, glossaire, infobulles | 25 |
| 0.6 | Réglages | Barre haute | Niveau d'information, accessibilité, match, délégation, sauvegardes | 25, 23, 18 |
| 0.8 | Continuer | Barre haute | Avancer jusqu'au prochain événement, en disant ce qui bloque | 25 |
| 1.1 | Accueil | Vue d'ensemble | Voir d'un coup d'œil le prochain match, le classement, le courrier, la situation | 25 |
| 1.2 | Mon profil | Vue d'ensemble | Se voir comme le voient les autres : identité de jeu, réputation, diplômes | 5 |
| 1.3 | Mon contrat | Vue d'ensemble | Rappeler salaire, durée, objectif, engagements d'embauche | 5, 16 |
| 1.4 | Promesses | Vue d'ensemble | Registre unique des promesses faites, à tenir ou tenues | 12, 14 |
| 1.5 | Relations | Vue d'ensemble | Voir en mots où l'on en est avec président, joueurs, agents | 4, 5 |
| 1.6 | Historique | Vue d'ensemble | Retracer la carrière du manager | 5 |
| 2.1 à 2.7 | Boîte (catégories) | Boîte de réception | Lire et traiter le courrier par catégorie | 25 |
| 2.8 | Dossiers | Boîte de réception | Décisions en attente, envoyés, archives | 25 |
| 2.9 | Message ouvert | Boîte de réception | Lire, répondre, déléguer, ouvrir le dossier lié | 25, 8 |
| 2.10 | Conférence de presse | Boîte de réception | Répondre à 2 ou 3 questions à choix | 18, 8 |
| 3.1 | Vue d'ensemble | Effectif | Savoir qui est disponible, qui joue, qui surveiller | 25 |
| 3.2 | Équipe première | Effectif | Lire l'effectif sous différents angles (statut, contrats, saison, rôles) | 3, 25 |
| 3.3 | Équipe réserve | Effectif | Suivre les joueurs hors groupe qui jouent en réserve | 9 |
| 3.4 | Prêts | Effectif | Suivre joueurs prêtés dehors et prêtés chez nous | 12 |
| 3.5 | Contrats | Effectif | Anticiper les fins de contrat, lire la grille salariale | 12, 15 |
| 3.6 | Planification | Effectif | Voir titulaire, doublure, relève par rôle et les manques | 12 |
| 3.7 | Rapports d'effectif | Effectif | Lire les avis signés sur l'effectif et son adéquation au système | 6, 29 |
| 4.1 | Vue d'ensemble | Dynamique | Lire les signes du vestiaire, sans jauge | 14 |
| 4.2 | Leaders et clans | Dynamique | Savoir qui entraîne le groupe | 14 |
| 4.3 | Entretiens | Dynamique | Parler à un joueur par sujet et par ton | 14, 11 |
| 4.4 | Discipline | Dynamique | Fixer le règlement et suivre les sanctions | 14 |
| 4.5 | Incidents | Dynamique | Répondre aux événements du vestiaire | 14 |
| 4.6 | Plan de jeu et vestiaire | Dynamique | Voir qui adhère au plan, qui le vit mal | 14, 6 |
| 4.7 | Demandes de départ et courtisés | Dynamique | Suivre les joueurs qui veulent partir ou qu'on courtise | 12, 14 |
| 5.1 | Vue d'ensemble | Tactique | Résumé du plan en cours : philosophie, onze, familiarité, forces et vigilances | 6 |
| 5.2 | Composition | Tactique | Choisir onze et banc | 6, 8 |
| 5.3 | Philosophie | Tactique | Fixer l'identité sur cinq axes | 6 |
| 5.4 | Structures | Tactique | Placer l'équipe selon la zone du ballon | 6 |
| 5.5 | Rôles | Tactique | Régler le rôle de chaque joueur par situation | 6 |
| 5.6 | Comportements | Tactique | Rotations, liens, circuits, règles sur mesure | 6 |
| 5.7 | Phases de jeu | Tactique | Consignes collectives par moment du jeu, pressing, gestion du match | 6 |
| 5.8 | Coups de pied arrêtés | Tactique | Préparer attaque, défense, penalties | 6 |
| 5.9 | Plans de match | Tactique | Gérer trois plans et leurs règles de bascule | 6, 8 |
| 5.10 | Préparation adverse | Tactique | Préparer le prochain adversaire | 11, 6 |
| 5.11 | Familiarité | Tactique | Voir en mots ce que le groupe maîtrise et la complexité tenable | 6 |
| 5.12 | Essais et partage | Tactique | Essayer un plan, importer ou exporter | 6, 27 |
| 6.1 | Plan hebdomadaire | Entraînement | Organiser la semaine de travail | 9 |
| 6.2 | Groupes | Entraînement | Répartir les joueurs (complet, gardiens, allégé, soins) | 9 |
| 6.3 | Développement individuel | Entraînement | Donner un axe de travail à un joueur | 9 |
| 6.4 | Travail tactique | Entraînement | Choisir la famille tactique à travailler | 9, 6 |
| 6.5 | Charges et récupération | Entraînement | Surveiller la fatigue cumulée en mots | 9, 10 |
| 6.6 | Bilan et retours du staff | Entraînement | Lire ce que le staff a constaté | 9, 29 |
| 7.1 | Vue d'ensemble | Staff | Voir qui compose le staff et ce qu'il fait | 4 |
| 7.2 | Délégation | Staff | Décider ce qu'on confie à l'adjoint | 25 |
| 7.3 | Fiches du staff | Staff | Connaître chaque membre en mots | 4 |
| 7.4 | Recruter du staff | Staff | Embaucher ou débaucher | 12 |
| 7.5 | Contrats du staff | Staff | Renouveler, retenir un membre convoité | 12 |
| 8.1 | Infirmerie | Centre médical | Voir blessés et joueurs à surveiller | 10 |
| 8.2 | Diagnostics et décisions | Centre médical | Lire une blessure en fourchette, décider retour ou opération | 10 |
| 8.3 | Charge et prévention | Centre médical | Lire l'effet du style de jeu sur la fatigue | 10 |
| 8.4 | Visites médicales | Centre médical | Lire la fragilité d'une recrue : signer, renégocier, renoncer | 11, 10 |
| 8.5 | Historique médical | Centre médical | Retrouver récidives et blessures passées | 10 |
| 8.6 | Équipe médicale | Centre médical | Connaître le soigneur et le niveau du centre | 10, 17 |
| 9.1 | Vue d'ensemble | Jeunes | Situer la filière | 13 |
| 9.2 | Équipe de jeunes | Jeunes | Suivre les jeunes et leurs matchs | 13 |
| 9.3 | Promotion annuelle | Jeunes | Lire l'aperçu des 16 ans à venir | 13 |
| 9.4 | Tri de l'été | Jeunes | Conserver ou libérer | 13 |
| 9.5 | Passage chez les pros | Jeunes | Premier contrat, intégration, prêt | 13 |
| 9.6 | Former pour le système | Jeunes | Orienter la formation sur la philosophie | 13 |
| 9.7 | Investissement | Jeunes | Voir les niveaux du centre et du recrutement jeunes | 13, 17 |
| 10.1 | Centre de recrutement | Recrutement | Piloter les recherches actives | 11 |
| 10.2 | Recherche | Recrutement | Trouver des joueurs par filtres et statistiques | 11 |
| 10.3 | Liste de suivi | Recrutement | Suivre les joueurs ciblés | 11 |
| 10.4 | Priorités | Recrutement | Définir les fiches de poste, voir les manques | 11, 12 |
| 10.5 | Réseau de recrutement | Recrutement | Gérer recruteurs, missions, capacité | 11 |
| 10.6 | Rapports | Recrutement | Lire les rapports signés | 11 |
| 10.7 | Mercato | Recrutement | Voir où chercher (libres, fins de contrat…) | 11 |
| 10.8 | Évaluer l'homme | Recrutement | Références, entretien, essai | 11 |
| 11.1 | Vue d'ensemble | Transferts | Voir la fenêtre, les dossiers, les échéances | 12 |
| 11.2 | Dossiers en cours | Transferts | Suivre chaque opération par étape | 12 |
| 11.3 | Négociation | Transferts | Construire une offre et un contrat | 12 |
| 11.4 | Offres reçues | Transferts | Répondre aux clubs qui veulent nos joueurs | 12 |
| 11.5 | Ventes et départs | Transferts | Vendre, résilier, faire partir | 12 |
| 11.6 | Prêts | Transferts | Gérer propositions et clauses de prêt | 12 |
| 11.7 | Agents | Transferts | Voir les agents et notre relation | 12, 4 |
| 11.8 | Marché | Transferts | Lire le marché : registre, rumeurs | 12, 18 |
| 11.9 | Budget et engagements | Transferts | Voir enveloppes et échéancier | 12, 15 |
| 11.10 | Relations entre clubs | Transferts | Partenaires, réputation de négociateur | 12 |
| 12.1 à 12.4 | Mois, Matchs, Agenda de présence, Échéances | Calendrier | Voir le temps : matchs, présence, dates limites | 5, 12, 20 |
| 13.1 à 13.10 | Vue d'ensemble, Classement, Calendrier, Résultats, Statistiques, Récompenses, Règlement, Discipline, Archives, Sélections | Compétitions | Suivre une compétition | 20, 21 |
| 14.1 | Synthèse de l'analyste | Statistiques | Lire trois constats en mots | 29 |
| 14.2 | Tableaux de bord | Statistiques | Lire une page prête par match, mois, saison, joueur | 29 |
| 14.3 | Équipe | Statistiques | Explorer les mesures par thème | 29 |
| 14.4 | Joueurs | Statistiques | Explorer les mesures individuelles | 29 |
| 14.5 | Adversaires | Statistiques | Lire un adversaire et confronter | 29 |
| 14.6 | Jeu voulu contre jeu produit | Statistiques | Vérifier si l'équipe joue comme prévu | 29, 6 |
| 14.7 | Exécution tactique | Statistiques | Mesurer l'écart aux positions voulues | 29 |
| 14.8 | Marché en données | Statistiques | Lire le marché en données | 29, 12 |
| 14.9 | Atelier libre | Statistiques | Construire sa propre analyse | 29 |
| 14.10 | Mesures et alertes | Statistiques | Créer mesures, cibles, alertes | 29 |
| 14.11 | Diagnostic guidé | Statistiques | Remonter d'un symptôme au réglage | 29 |
| 14.12 | Journal et essais | Statistiques | Comparer avant/après, essai alterné | 29 |
| 15.1 | Vue d'ensemble | Club | Identité du club | 19, 17 |
| 15.2 | Direction | Club | Relation au président, demandes, objectifs | 16 |
| 15.3 | Finances | Club | Comprendre la trésorerie et la compta | 15 |
| 15.4 | Infrastructures | Club | Voir les installations et lancer des travaux | 17 |
| 15.5 | Supporters | Club | Lire l'humeur et les attentes du public | 19 |
| 15.6 | Médias | Club | Fil d'actualité, journalistes, récits | 18 |
| 15.7 | Histoire | Club | Palmarès, records, légendes | 19, 20 |
| 16.x | Jour de match | Match | Avant, pendant, mi-temps, tirs au but, après | 8, 7, 29 |
| 17.x | Fiches | Transversal | Consulter une personne, un club, un match | 3, 4, 11 |
| 19.x | Hors partie | Menu principal | Lancer un mode, créer une partie, éditer, partager | 26, 27, 5 |

## 3. Écrans hors menu gauche, accessibles par la barre haute ou Continuer

Barre haute : 0.x. Jour de match : 16.x (par Continuer, et par une entrée « Match » qui apparaît dans le menu gauche la veille et le jour du match, sous Calendrier). Fiches : 17.x. Hors partie : 19.x.

## 4. Rubriques ajoutées ou fusionnées, avec la raison

| Décision | Raison |
|---|---|
| Ajout **Centre médical** (menu gauche) | Ch. 10 (diagnostic en fourchette, retour anticipé, opération/repos) et ch. 25 (les écrans de base) ; décisions fréquentes, qui ne tiennent pas dans un panneau de l'Effectif. |
| Ajout **Jeunes** (menu gauche) | Ch. 13 décrit un cycle annuel complet (aperçu, tri, passage chez les pros). Remplace l'onglet « Centres de formation » de ref-06 (Entraînement) et U19 de v7. |
| **Finances, Infrastructures, Supporters, Médias, Histoire, Direction** dans Club, pas en rubriques | Un seul clic de plus, et le menu garde 15 entrées. |
| **U19** (v7) remplacé par Jeunes | Ch. 13 hors périmètre : plusieurs catégories d'âge. |
| **Comparaison** (ref-04, ref-07) retirée | Déjà retirée en v7 (classement implicite). Comparaison gardée seulement dans le rapport signé (ch. 11) et l'atelier (ch. 29). |
| **Statistiques** garde le nom de ref, avec le sous-titre « Centre d'analyse » | Ch. 29. |
| **Sélections nationales** dans Compétitions | Ch. 21 : non jouables à la sortie, donc lecture seule. |
| **Carrière du manager** dans Vue d'ensemble | Ch. 5 : Mon profil, Mon contrat, Historique existent déjà en v7. |
| **Football féminin** : aucun écran propre | Ch. 22 : même moteur, choix à la création (19.2.1) et paramètres. |
| **Zones d'ombre** : aucun écran propre | Ch. 23 : événements à choix (2.9.3), thèmes désactivables (0.6.6). |
| **Agenda de présence** dans Calendrier | Ch. 5 : le manager est à un seul endroit par demi-journée. |
| Tactique : onglets **Composition, Familiarité, Essais et partage** ajoutés | Ch. 6 (enseigner la tactique, export, banc d'essai), ch. 8 (composition). |

## 5. Contrôle des « 2 à 3 clics »

| Information courante | Chemin (clics depuis n'importe quel écran) |
|---|---|
| Lire un nouveau message | 1 (icône boîte) |
| Qui est blessé | 2 (Centre médical > Infirmerie) ou 0 (Accueil, ligne Infirmerie) |
| Prochain match | 0 (Accueil) |
| Changer une séance | 2 (Entraînement > clic sur le créneau) |
| Fiche d'un joueur | 2 (Effectif > clic sur le nom) ou 1 (recherche) |
| Faire une offre | 3 (Recrutement > joueur > Faire une offre) |
| Régler une consigne tactique | 2 à 3 (Tactique > Phases de jeu > consigne) |
| Solde du club | 2 (Club > Finances) |
| Contrats à échéance | 2 (Effectif > Contrats) |
| Déléguer | 2 (Staff > Délégation) ou 0 (bouton dans le message concerné) |
| Synthèse de l'analyste | 1 à 2 (Accueil, message, ou Statistiques) |
| Classement | 0 (Accueil) ou 2 (Compétitions > Classement) |

Exception justifiée : l'atelier libre (14.9) et les éditeurs tactiques experts (5.6) demandent 3 à 4 clics, c'est assumé (ch. 25 : niveaux de complexité facultatifs).

## 6. Points que le doc ne tranche pas (À VALIDER PAR RAPHAËL)

Les numéros sont ceux cités dans les fichiers de contenu.

| N° | Question | Option recommandée |
|---|---|---|
| 1 | ref-08 et ref-09 ont une barre de navigation en haut au lieu du menu gauche | Menu gauche partout (décision déjà prise) |
| 2 | Deux rubriques ajoutées au menu gauche : Centre médical et Jeunes (15 entrées au total) | Les garder ; sinon fusionner Centre médical dans Staff et Jeunes dans Effectif |
| 3 | Afficher les salaires des joueurs du club ? (v7 les a retirés ; le doc négocie des salaires, ch. 12) | Oui, en chiffre exact pour nos propres contrats et en négociation (dépense du club, pas une valeur marchande) ; jamais pour les joueurs des autres clubs |
| 4 | « Prix demandé 12-14 M€ », « estimation interne », « salaire estimé » de ref-08 : l'adjoint donne une fourchette de prix (ch. 12 « Lire le marché ») mais la règle dit « seul prix visible = offre » | Strict : n'afficher que les offres et demandes réellement échangées ; la lecture de l'adjoint reste en mots (« raisonnable », « cher ») |
| 5 | Registre des transactions du monde et indice des prix (ch. 12, 29) | Afficher les montants des transferts conclus (ce sont des offres acceptées) ; l'indice des prix par poste en mots seulement |
| 6 | Ch. 29 cite « valeur estimée » de chaque joueur de l'effectif | Supprimer ; garder valeur comptable et coût annuel (faits comptables) |
| 7 | Ch. 8 : « notes des joueurs » après match, contraire à la règle des notes cachées | Appréciation en mots signée, jamais de chiffre |
| 8 | Réputation du manager sur trois ou quatre axes : comment l'afficher sans jauge ? | Phrases signées du président et d'un journaliste, une par axe |
| 9 | Comparaison de joueurs (onglet retiré en v7) | Pas d'onglet ; seulement dans le rapport signé et dans l'atelier |
| 10 | Équipe réserve et U19 (v7) ; le doc n'a qu'un groupe de jeunes | Réserve dans Effectif, un seul groupe de jeunes dans Jeunes |
| 11 | Mode Chiffres : montrer la familiarité tactique en chiffre ? | Oui seulement en mode Chiffres, avec « estimation de M. Valiot » |
| 12 | Niveau d'édition tactique : masquer ou verrouiller les onglets avancés ? | Masquer Comportements en Simple, laisser le reste visible mais replié |
| 13 | Entrée « Match » dans le menu la veille et le jour du match | Oui, sous Calendrier, plus le Continuer |
| 14 | Cinq tons de causerie : Calme, Exigeant, Encourageant, Sec, Détendu (v5) | Garder ces cinq |
| 15 | Les décisions en attente bloquent-elles Continuer ? | Non : Continuer avertit, le joueur peut passer outre |
| 16 | Mode réaliste (pause interdite) modifiable en cours de partie ? | Non, fixé au départ |
| 17 | En mode Observateur, les attributs sont-ils connus ou toujours signés ? | Connus, avec une mention claire « vue d'observateur » |
| 18 | Négociation de transfert délégable à un recruteur ? (le doc ne délègue que entraînement, amicaux, contrats des jeunes, presse) | Non pour les achats, oui pour les contrats des jeunes |
| 19 | Contenus sensibles (ch. 23) modifiables en cours de partie ? | Oui, désactivables à tout moment, réactivables seulement au prochain chargement |
| 20 | Son et musique : absents du doc | À décider avec l'équipe Art et Audio |
| 21 | Installations : « Niveau 3 sur 5 » est un fait, mais ressemble à une note | Afficher le niveau comme fait du jeu, sans étoiles, avec phrase signée |
| 22 | Données v7 : Valcourt joue 20 matchs alors que 16 journées sont jouées ; clauses de contrat, parcours des joueurs absents | Corriger les données, ajouter les champs |
| 23 | Format des conseils de l'adjoint (tutoriel), écran du dernier jour de fenêtre, atelier de partage, défis, passage de tour multijoueur | À spécifier avant toute maquette de ces écrans |
