# Organisation des écrans de gestion, façon Football Manager 24, à notre sauce

Club d'exemple : US Valbrune. Staff : Marc Valiot (adjoint), Dr Inès Ferrand (médecin), Paul Dessange (recruteur). Tout est fictif.
Écrit de mémoire sur FM24, sans recherche web. Ce qui est incertain est marqué « (à vérifier) ».
Règles fixes qui restent vraies partout : aucune note globale, aucune valeur marchande, aucune jauge de moral ; chaque jugement est signé d'un nom du staff ; trois niveaux d'information (mots, fourchettes, chiffres exacts).

---

## 1. La navigation

### Principe FM24
Un cadre unique et permanent : barre supérieure, barre latérale gauche, bandeau d'en-tête du club, puis la zone de travail avec ses onglets horizontaux. On ne change jamais de « page » complète : seul le contenu de la zone centrale change. On garde ce cadre.

```
+-----------------------------------------------------------------------------+
| < >  [Recherche]   US Valbrune      Sam. 19 déc. 2026, 09:00   [Continuer >>]|
+--------------+--------------------------------------------------------------+
| Messages  (3)| BANDEAU CLUB : écusson, US Valbrune, manager, compétition,   |
| Effectif    v| prochain match (adversaire, date, lieu)                      |
|  Sélection   +--------------------------------------------------------------+
|  Dynamique   | Onglets de la rubrique :  Aperçu | Joueurs | Plan | ...      |
|  Joueurs     +----------------------------------------+---------------------+
| Tactique     |                                        | PANNEAU DROIT       |
| Entraînement |   ZONE DE TRAVAIL (tableaux, terrain)  | (à venir, alertes)  |
| Recrutement  |                                        |                     |
| Calendrier   |                                        |                     |
| Finances     |                                        |                     |
| Club         |                                        |                     |
+--------------+----------------------------------------+---------------------+
```

### Barre supérieure
- Flèches précédent / suivant : historique des écrans visités (comme FM24).
- Recherche : joueurs, staff, clubs. Elle ne montre que ce que le club connaît (un joueur « inconnu » ne sort pas, règle du recrutement).
- Date et heure du monde du jeu, à gauche du bouton.
- Bouton « Continuer » en haut à droite : avance jusqu'au prochain événement ; il devient « Aller au match » les jours de match. Il s'arrête devant tout message à traiter (règle de l'Accueil, point 3 de ses « À valider »). C'est l'action la plus fréquente, toujours à un clic.
- Panneau « ce qui arrive » (FM24 : le « Prochain » avec le calendrier à court terme, à vérifier) : déroulant sous la date, il liste les cinq prochains rendez-vous (match, séance importante, fin de contrat, échéance d'une cible).

### Barre latérale gauche
| Rubrique | Sous-pages (FM24 → chez nous) |
|---|---|
| **Messages** | Boîte de réception ; Actualités (à vérifier) ; Tâches en attente (messages « à traiter ») |
| **Effectif** | **Sélection** (la liste des joueurs, FM24 « Joueurs » / « Sélection », à vérifier) ; **Dynamique** → on l'appelle **Vestiaire** : l'ambiance dite en mots par l'adjoint ; **Joueurs** (tableau complet, filtres) ; **Médical** (blessures, signé Dr Ferrand) ; **Contrats** |
| **Tactique** | Plans A / B / C ; Philosophie ; les six couches ; Analyse |
| **Entraînement** | Agenda de la semaine ; Modèles de semaine ; Compte rendu ; Staff et délégation |
| **Recrutement** | Cibles ; Missions ; Bilan des recruteurs ; Fiches de poste |
| **Calendrier** | Matchs ; Entraînements ; Événements du club |
| **Finances** | Résumé ; Budget ; Contrats (lecture) |
| **Club** | Direction (la présidente) ; Staff ; Installations ; Histoire |

Rappel : les rubriques Calendrier, Finances et Club n'ont pas encore de maquette. Seules les cinq rubriques existantes sont détaillées plus bas.

### Bandeau d'en-tête du club
Écusson, nom, compétition et rang en mots (« haut de tableau »), prochain match avec adversaire et date, ligne de forme en suite de lettres V/N/D. Cliquer sur le prochain match ouvre le Calendrier. Rien de chiffré sur la valeur de l'équipe.

---

## 2. Les cinq écrans

### 2.1 Messages
**FM24** : la boîte de réception est une liste à gauche (expéditeur, objet, date, pastille d'urgence), le message ouvert à droite avec ses boutons de réponse. Catégories par dossier sur le côté (Staff, Joueurs, Compétition, Transferts, Divers, à vérifier). Les messages « à traiter » bloquent le bouton Continuer.
**Chez nous** : même disposition liste / lecture. Dossiers : Tout, À traiter, Staff, Joueurs, Recrutement, Direction. Chaque message est signé par une personne nommée (Marc Valiot, Dr Ferrand, Paul Dessange, la présidente). Pas de message anonyme ni de « système ». Lien « Changer ce que je confie à Marc Valiot » sous chaque travail délégué. Voir le détail dans `contenu-accueil-recrutement.md`.

### 2.2 Effectif
**FM24** :
- Onglets du haut : Aperçu, Sélection (le tableau), Formation / Rôles, Dynamique (cohésion, hiérarchie, groupes sociaux), Médical, Contrats, Forme (à vérifier : les noms exacts varient).
- Tableau : une ligne par joueur, colonnes personnalisables (nom, poste, âge, nationalité, contrat, forme, condition, moral, note moyenne, valeur…). Vues préenregistrées (Général, Technique, Physique, Mental…). Clic sur un joueur : fiche en volet ou page, avec onglets Aperçu, Attributs, Contrat, Historique.
- Volet droit possible : meilleure équipe, état physique.
**Chez nous** :
- Onglets : Sélection, Vestiaire, Médical, Contrats.
- Colonnes : nom, poste, âge, contrat (date de fin seulement), état physique (mots, signé Dr Ferrand), évolution (mots, signée Marc Valiot). Vues préenregistrées gardées : Général, Santé, Progression.
- On retire : note moyenne, valeur, moral, forme chiffrée, tout attribut exact par défaut.
- **Vestiaire** (remplace Dynamique) : phrases de Marc Valiot sur l'ambiance, les groupes, les leaders, sans barre ni échelle.
- Fiche joueur : volet à droite (1 clic), onglets Aperçu, Santé, Progression, Rôles. Chaque ligne signée. Le niveau d'information change le texte (« retour dans 3 à 5 semaines », puis « 21 à 35 jours ») sans enlever la signature.
- Alerte du staff en encadré en haut.
Détail du contenu : `parties/entrainement-effectif.md`.

### 2.3 Tactique
**FM24** :
- Onglets du haut : Aperçu, Phases / Consignes (en possession, en transition, sans ballon), Analyse (à vérifier).
- Au centre, le terrain avec les pastilles ; à gauche, le choix de formation et du mentalité/style ; à droite, rôles et consignes individuelles ; en dessous, la liste des remplaçants. Bandeau « familiarité » et avis de l'adjoint (à vérifier).
**Chez nous** :
- Pas de formation toute faite : le schéma vient de ce que le joueur place. On garde le terrain central et le volet droit, mais le sélecteur de formation est remplacé par la philosophie (cinq curseurs, toujours visible en haut).
- Onglets du haut = les six couches (placement, qui joue où, comportement, liens, circulation, défense). Niveau Simple / Intermédiaire / Expert en haut à droite.
- Volet droit : avertissements signés (Marc Valiot sur l'adéquation et la charge, Dr Ferrand sur le risque physique, Paul Dessange sur les infos adverses).
- Bandeau bas : budget de complexité en une phrase signée.
- Familiarité en mots, jamais en pourcentage.
Détail : `parties/tactique.md`.

### 2.4 Entraînement
**FM24** :
- Onglets du haut : Aperçu, Calendrier, Séances (programme), Individuel, Unités / groupes, Matchs et rapports (à vérifier).
- Un calendrier hebdomadaire en grille (jours × matin / après-midi / soir) avec des séances glissées dans les cases, une intensité globale, un volet « charge de travail » et des avis de l'adjoint ou du staff.
**Chez nous** :
- Onglets : Agenda, Modèles de semaine, Compte rendu, Staff et délégation. Entraînement individuel via l'écran Effectif (axe de travail).
- La grille garde la forme FM24 : jours × matin / après-midi, un thème et une intensité (légère, normale, forte) par case.
- Pas de barre de charge : le retour du staff est en phrases signées (Marc Valiot : charge et progression ; Dr Ferrand : santé).
- Interrupteur « Déléguer l'entraînement à l'adjoint » bien visible.
Détail : `parties/entrainement-effectif.md`.

### 2.5 Recrutement
**FM24** :
- Onglets : Aperçu, Rapports de recrutement (shortlist / recherche), Missions / Cibles, Centre des transferts, Rapports du recruteur, Équipes de recrutement (à vérifier).
- Liste de joueurs avec colonnes (poste, âge, club, valeur, rapport de recruteur en étoiles, connaissance en pourcentage), fiche du joueur à droite ou en page, boutons « Faire une offre », « Demander un rapport ».
**Chez nous** :
- Onglets : Cibles, Missions, Bilan des recruteurs, Fiches de poste. Liste à gauche, fiche à droite (comme FM24).
- On retire : étoiles, pourcentage de connaissance, valeur, prix. La connaissance est un mot parmi six (intime, connu, suivi, aperçu, signalé, inconnu), avec « vu par qui, quand ».
- Rapport signé Paul Dessange, avec confiance et biais connu ; second avis possible signé Marc Valiot.
- Le prix n'apparaît qu'en négociation, hors de cet écran.
Détail : `contenu-accueil-recrutement.md`.

---

## 3. Où on garde notre sauce
1. **Rien n'est vrai à l'écran** : pas de note globale, pas de valeur marchande, pas de jauge de moral, là où FM24 en met partout (étoiles, valeur, moral, forme).
2. **Tout est signé** : même au niveau « chiffres exacts », un nom de staff accompagne l'estimation, et l'incertitude reste visible.
3. **Trois niveaux d'information** au choix du joueur, applicables à toutes les rubriques.
4. **Dynamique devient Vestiaire** : l'ambiance en phrases de l'adjoint.
5. **Pas de formation toute faite** : philosophie + six couches au lieu d'un sélecteur de schéma.
6. **Connaissance en six mots** au lieu d'étoiles et de pourcentages.
7. **Délégation visible partout** : « Confier à l'adjoint » dans chaque rubrique.
8. **Le message comme fil conducteur** : les retours de travail arrivent signés dans la boîte de messages.
9. **Monde fictif** : aucun nom réel d'écran de FM24 repris tel quel s'il est protégé (à vérifier : les noms d'onglets génériques ne posent a priori pas de problème).

---

## À VALIDER PAR RAPHAËL
1. **Incohérence des exemples** : `contenu-accueil-recrutement.md` utilise FC Marenval et un manager nommé Étienne Carvalle ; `parties/tactique.md` utilise US Valbrune avec Hervé Lantignac, Dr Claire Moissan et Olivier Ternant ; `parties/entrainement-effectif.md` utilise Marc Valiot et Dr Inès Ferrand. Ce document suit la consigne (Valbrune, Valiot, Ferrand, Dessange). Les trois fichiers sont à harmoniser.
2. Calendrier, Finances et Club : rubriques présentes dans la barre mais sans maquette ni spécification. Proposition : les griser (« bientôt ») jusqu'à leurs écrans.
3. Les sous-pages Médical et Contrats de l'Effectif : proposition de les garder comme onglets, mais leur contenu dépend des spécifications de santé et de contrats.
4. Panneau « ce qui arrive » : proposition de le limiter aux cinq prochains rendez-vous.
5. Toutes les mentions « à vérifier » sur les noms et la disposition exacts de FM24.

## Comment vérifier
Lire la section 1 (le schéma et le tableau des rubriques), puis la section 2 pour chaque écran : on doit retrouver côte à côte « FM24 » et « Chez nous », et la section 3 liste ce qu'on garde de différent.
