# Rubrique 19 : Hors partie (menu principal et modes)

Source : ch. 5, 22, 23, 26, 27. Aucun menu gauche ici : écrans plein cadre.

### 19.1 Menu principal

Entrées : Continuer la partie · Nouvelle carrière · Charger · Défis · Banc d'essai tactique · Laboratoire · Observateur · Multijoueur local · Éditeur · Atelier de partage · Options · Quitter. Quand : au lancement.

### 19.2 Nouvelle carrière (assistant)

**But** : créer le monde, le manager, le point de départ.

| Id | Données | Actions |
|---|---|---|
| 19.2.1 Monde | graine (modifiable, partageable), nombre de pays (1 à 8), clubs (200 à 400), divisions par pays (2 à 4), **monde masculin, féminin ou les deux** (ch. 22), niveau de détail de la simulation | générer, saisir une graine |
| 19.2.2 Manager | nom, nationalité, **portrait choisi dans une galerie**, **un passé parmi trois** (fixe la réputation de départ ; chaque passé décrit en mots) | choisir |
| 19.2.3 Point de départ | choisir un club (liste filtrable : pays, division, philosophie, **sans classer par force**), **ou** débuter sans poste et postuler en bas de la pyramide, **ou** créer un club (remplace un club de dernière division : nom, couleurs, écusson) | choisir |
| 19.2.4 Candidature et entretien d'embauche | candidatures ; entretien à choix : trois ou quatre questions du président ; **les réponses deviennent des engagements** (affichés ensuite en 1.3.1) ; mention « le président embauche une philosophie » | répondre, accepter le contrat (salaire, durée, objectif de saison) |
| 19.2.5 Réglages de départ | niveau d'information, mode réaliste, contenus sensibles (ch. 23), délégations initiales, sauvegarde libre ou ligne de temps unique, aides de l'adjoint | choisir |
| 19.2.6 Récapitulatif | résumé des choix | « Commencer » |

### 19.3 Charger / sauvegardes
Liste (date, club, saison, mode), aperçu, supprimer, importer. Ligne de temps unique : une seule sauvegarde active. Liens : 0.6.5.

### 19.4 Défis
Cinq à dix situations de départ imposées : titre, description, objectif, état (réussi ou non). Actions : lancer. Contenu des défis : **à spécifier** (le doc n'en liste aucun).

### 19.5 Banc d'essai tactique
Hors carrière : choisir deux tactiques (import 5.12.2), adversaires, nombre de matchs (plusieurs centaines), lancer ; sortie : statistiques de faits (résultats, mesures 14.3). Avertissement : outil d'apprentissage du système.

### 19.6 Laboratoire
Simulation en lot du développeur ouverte au joueur : nombre de saisons (jusqu'à cent), paramètres du monde, lancer, lire les statistiques (buts, cartons, blessures, classements, montants de transferts), export tableur.

### 19.7 Observateur
Regarder le monde vivre : sélecteur de vitesse, accès à toutes les compétitions, clubs, fiches ; aucune décision. Les fiches montrent la connaissance « complète » ou signalée comme telle (**à valider** : en observateur les attributs sont-ils connus ? question 17).

### 19.8 Multijoueur local
| Id | Données | Actions |
|---|---|---|
| 19.8.1 Configuration | nombre de managers (clubs distincts), noms, ordre de tour | configurer |
| 19.8.2 Passage de tour | écran d'écran masqué « Au tour de [nom] » : empêche de voir le club précédent ; bouton « Prendre la main » | confirmer |

Contenu précis : **à spécifier** (le doc se limite à « chacun son tour »).

### 19.9 Éditeur
| Id | Données | Actions |
|---|---|---|
| 19.9.1 Clubs et joueurs | renommer clubs et joueurs, couleurs, importer des écussons, portraits assemblés à partir de calques | modifier, enregistrer |
| 19.9.2 Compétitions | formats en fichiers ouverts (promotions, relégations, barrages, coupes, supercoupe, règles) | modifier, valider |
| 19.9.3 Textes et traductions | textes externalisés, ajout d'une langue | modifier |

Avertissement : les noms réels ne sont pas fournis ; l'utilisateur est responsable des contenus importés.

### 19.10 Atelier de partage
Plateforme de distribution : bases, tactiques, textes, traductions ; parcourir, télécharger, publier. Contenu : **à spécifier** (dépend de la plateforme, ch. 27-28).

### 19.11 Options
Mêmes réglages que 0.6 plus : résolution, langue, son (**à spécifier**).

### 19.12 Fin de mandat et reprise
Licenciement (indemnité, motif en mots du président), démission, retraite. Choix : chômage et candidatures (1.6.2), changer de pyramide (masculin ↔ féminin), **poursuivre avec un nouveau personnage dans le même monde** (→ 19.2.2 sans régénérer le monde).
