# Maquette : écrans ENTRAÎNEMENT et EFFECTIF

SOURCE : chapitres 9, 10, 25. Données d'exemple fictives, à ne pas coder telles quelles.
Règles d'affichage : aucune note globale, aucune valeur marchande, aucune jauge de moral. Chaque jugement porte la signature de celui qui l'estime.

## Trois niveaux d'information (réglage du joueur, ch. 25)
- **Mots** (par défaut) : « solide », « à surveiller ».
- **Fourchettes** : « retour dans 3 à 5 semaines ».
- **Chiffres exacts** : option pour ceux qui les préfèrent. Même au niveau le plus détaillé, un jugement reste signé.

Chaque exemple ci-dessous donne le texte du niveau « mots », puis, entre crochets, ce que montrent les deux autres niveaux.

---

## ÉCRAN 1 : EFFECTIF

### Bloc A. En-tête
Titre « Effectif », 16 joueurs de champ et gardiens. Filtres : poste, état, contrat. Bascule du niveau d'information. Aucun total, aucune moyenne d'équipe.

### Bloc B. Liste des joueurs
Colonnes : nom, poste, âge, contrat, état physique (mots, signé Dr Ferrand), évolution (mots, signée Marc Valiot).

| Joueur | Poste | Âge | Contrat | État physique (Dr Ferrand) | Évolution (M. Valiot) |
|---|---|---|---|---|---|
| Lucien Barral | Gardien | 31 | jusqu'en 2028 | En forme | Stable |
| Tom Escarpit | Gardien | 20 | jusqu'en 2027 | En forme | En progrès |
| Yanis Colombet | Défenseur central | 28 | jusqu'en 2029 | En forme | Stable |
| Étienne Maury | Défenseur central | 33 | jusqu'en 2027 | Fatigué | Début de déclin |
| Hugo Delvaux | Latéral droit | 24 | jusqu'en 2028 | En forme | Stable |
| Mathis Roquelaure | Latéral gauche | 19 | jusqu'en 2030 | En forme | Progrès net |
| Samir Tavernier | Milieu défensif | 27 | jusqu'en 2028 | Fatigué | Stable |
| Baptiste Orsini | Milieu central | 25 | jusqu'en 2029 | En forme | En progrès |
| Noé Valcourt | Milieu central | 30 | jusqu'en 2027 | À surveiller (charge) | Stable |
| Rémi Chauvet | Milieu offensif | 22 | jusqu'en 2030 | En forme | En progrès |
| Léo Saint-Aubry | Ailier droit | 26 | jusqu'en 2028 | Blessé, retour dans 3 à 5 semaines | Stable |
| Karim Belmont | Ailier gauche | 23 | jusqu'en 2029 | En forme | En progrès |
| Anselme Rivoire | Avant-centre | 29 | jusqu'en 2028 | En forme | Stable |
| Jules Pradier | Avant-centre | 18 | jusqu'en 2031 | En forme | Progrès net, manque de minutes |
| Victor Aubanel | Défenseur central | 21 | prêté jusqu'en juin | En forme | En progrès |
| Gaspard Lemoine | Milieu central | 34 | jusqu'en 2026 (fin de contrat) | Récidive possible | Déclin net |

Exemple en fourchettes pour Saint-Aubry : « entorse de cheville, retour dans 3 à 5 semaines (Dr Ferrand, diagnostic assez précis) ». En chiffres exacts : « durée annoncée 21 à 35 jours ».

### Bloc C. Fiche du joueur (panneau ouvert au clic)
- Identité : nom, âge, poste, pied, contrat (date de fin).
- Carte d'aisance par poste et zone (ch. 9 : un joueur peut apprendre un rôle).
- Santé : blessure en cours, fourchette de retour, risque de récidive en mots, signés Dr Ferrand.
- Progression : « Chauvet progresse bien depuis un mois, il joue assez (Marc Valiot) ».
- Axe de travail individuel actuel : attribut, pied faible ou nouveau poste.
- Aucun attribut exact par défaut. Aucune note globale, aucun prix.

### Bloc D. Alerte du staff (encadré)
« Le calendrier est chargé, Valcourt et Maury accumulent la fatigue. Je conseille de les faire souffler. » (Marc Valiot, en mots, jamais en chiffres.)

### Actions de l'écran Effectif
1. Ouvrir une fiche.
2. Proposer un retour anticipé à un blessé : la réponse du médecin décrit le risque en mots (« risque de rechute sérieux », signé Dr Ferrand).
3. Choisir opération ou repos, pour les rares blessures graves concernées.
4. Fixer l'axe de travail individuel.
5. Proposer un prêt (jeunes manquant de minutes).
6. Ouvrir la négociation de contrat, ou la déléguer à l'adjoint pour les jeunes.
7. Changer le niveau d'information.

---

## ÉCRAN 2 : ENTRAÎNEMENT

### Bloc A. Agenda de la semaine (centre de l'écran)
Un ou deux créneaux par jour, un thème et une intensité (légère, normale, forte).

| Jour | Matin | Après-midi |
|---|---|---|
| Lundi | Récupération, légère | Repos |
| Mardi | Physique, normale | Technique, normale |
| Mercredi | Plan de jeu principal, forte | Plan de rechange, normale |
| Jeudi | Opposition interne 11 contre 11, forte | Coups de pied arrêtés, légère |
| Vendredi | Préparation spécifique de l'adversaire, normale | Repos |
| Samedi | MATCH | : |
| Dimanche | Récupération, légère | Repos |

Thèmes disponibles : physique, technique, plan de jeu principal, plan de rechange, coups de pied arrêtés, opposition, récupération, repos. Une semaine à deux matchs ne laisse presque aucun créneau de travail nouveau, l'écran le dit en mots.

### Bloc B. Choix tactique du créneau
Quand le thème est tactique, le joueur choisit la famille : structure, phases de consignes, pressing, liens, circuits, groupes de rotation, coups de pied arrêtés. Une indication dit quelle famille travailler d'après l'écart entre positions voulues et réelles (ch. 29).

### Bloc C. Retour du staff
- Charge : « La semaine est lourde. Si on garde ce rythme, les blessures musculaires vont arriver. » (Marc Valiot.)
- Santé : « Maury et Valcourt ont besoin de repos. Saint-Aubry reprend l'entraînement léger dans deux semaines environ. » (Dr Inès Ferrand.)
- Progression : « Le pressing s'installe, mais Pradier manque de minutes pour progresser. » (Marc Valiot.)
- Les effets sont calculés par la simulation, aucune séance n'est jouée sauf l'opposition interne.

### Bloc D. Staff et délégation
- Cartes : adjoint Marc Valiot, médecin Dr Inès Ferrand, recruteur Paul Dessange (affiché ici pour la liste du staff, sans action d'entraînement).
- Interrupteur « Déléguer l'entraînement à l'adjoint » : la qualité dépend du niveau de Marc Valiot.

### Bloc E. Modèles de semaine
Liste : « Semaine à un match », « Semaine à deux matchs », « Mes modèles ». Boutons enregistrer et charger.

### Actions de l'écran Entraînement
1. Choisir thème et intensité de chaque créneau.
2. Choisir la famille tactique travaillée.
3. Lancer une opposition interne (au plus une par semaine) et lire son compte rendu.
4. Assister en personne à une séance (améliore la séance).
5. Enregistrer ou charger un modèle de semaine.
6. Déléguer ou reprendre la main sur l'entraînement.
7. Fixer des axes individuels (renvoi vers l'écran Effectif).

---

## Critères de lecture de la maquette (pour Raphaël)
- Aucun nombre ne qualifie un joueur au niveau « mots » : ni note, ni prix, ni jauge d'humeur.
- Chaque phrase d'état porte un nom : Dr Ferrand pour le corps, Marc Valiot pour la charge et la progression.
- Chaque réglage visible (thème, intensité, axe, présence, délégation) agit sur la progression, la fatigue ou le risque de blessure.

## À VALIDER PAR RAPHAËL
1. Le doc ne dit pas si le salaire apparaît dans la colonne contrat. Proposition : seulement la date de fin.
2. Le doc ne dit pas comment le moral des longues absences (ch. 10) est montré sans jauge. Proposition : une phrase de l'adjoint, sans échelle.
3. La liste des trois niveaux d'intensité n'a pas de noms dans le doc. Proposition : légère, normale, forte.
4. Le contrat du joueur en fin de bail (Lemoine) est un exemple : le doc ne fixe pas son affichage détaillé.
