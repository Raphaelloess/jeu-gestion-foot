# Questions ouvertes

Le registre de ce qui n'est pas encore décidé ou pas encore vérifié. Quand une question est tranchée, elle quitte ce fichier pour `memoire/questions-tranchees.md`.

## À décider

| Question | Ouverte le | Comment la trancher |
|---|---|---|
| Quel objectif à 12 mois ? | 2026-12-10 | `/board` |
| Godot pour les vrais écrans du jeu : confirmé ou non ? | 2026-12-10 | Un essai de raccordement entre la simulation en .NET et Godot, après le verdict sur le moteur de match |
| Quel prix, en accès anticipé puis en version finale ? | 2026-12-10 | Mission Finances (étude de prix), puis `/board` |
| Quelles plateformes de distribution ? | 2026-12-10 | Mission Finances, puis `/board` |

## Hypothèses à vérifier

| Hypothèse | Notée le | Comment la vérifier |
|---|---|---|
| Un projet de cette taille peut être construit par Claude qui code et Raphaël qui teste, sans développeur. | 2026-12-10 | Un premier prototype jouable, vérifié par Raphaël avec une fiche de test |
| Les passionnés de gestion acceptent un jeu sans chiffres affichés. | 2026-12-10 | Mission Marketing (veille), puis tests de joueurs sur maquette |
| Un moteur de match à vingt-deux agents peut être équilibré par quelqu'un qui ne lit pas le code. | 2026-12-10 | Le prototype du moteur et une première simulation en lot |

## Points à valider par Raphaël

Les points que les agents ont rencontrés et que le doc ne tranche pas.

- **Chiffres exacts en option ?** Le chapitre 1 pose « aucune vérité affichée », et le chapitre 25 prévoit trois niveaux d'information, dont « chiffres exacts pour ceux qui les préfèrent ». Les deux sont dans le doc. À confirmer : l'option reste-t-elle, et les mots sont-ils bien le réglage par défaut ? (relevé le 2026-12-10, `qualite/rapports/2026-12-10-coherence-contexte-jeu.md`)

- **Valeurs sans source de « protéger l'axe » (2026-12-13)** : points 47 à 57 (58 à 63 : retarder avant de tacler, retour côté but ; 64 à 70 : anticiper une passe, dont le choix de fond du point 64 : le défenseur lit les notes du porteur avec ses consignes, ou sans ; 71 à 89 : compensation, jeu de tête, tir de loin ; 90 à 95 : retouche de l'axe). Questions techniques du CTO (14 déc.) : garder la clé `regles_eteintes` des situations jusqu'à quand (deux chemins du moteur à entretenir) ; renommer `au_pas` ; ne pas écrire la distance restante jusqu'à la cible dans le journal (avis du CTO) de `specs/moteur-de-match/01-etapes-1-2.md` (distance de danger 25 m, entrée sur 3 m, décalage intérieur 0,5, resserrement 0,3, rayon de fermeture 8 m, deux fermeurs, couvreur à 4 m, recul d'un fermeur limité à 1 m, allure 0,7, coup franc près du but…). À valider en bloc avant 2.6, avec les points 44 à 46.

### Les choix de construction de la spécification des étapes 1 et 2 (2026-12-10)

Les cinq choix de jeu triés par le Game Director ont été tranchés par Raphaël le 2026-12-10 (voir `questions-tranchees.md`). Restent :

Choix de construction pris par l'équipe, notés dans la spécification (`specs/moteur-de-match/01-etapes-1-2.md`, section « À VALIDER PAR RAPHAËL », points 8 à 23) et dans la liste des tests (conventions M1 à M10) : révisables, à valider en bloc. Parmi eux : la définition d'un duel, la possession comptée en temps, dix attributs de joueur que le chapitre 3 ne nomme pas, le freinage des joueurs, la « ligne du milieu », 1 000 matchs par lot.

### Sur le plan technique (2026-12-10)

- **Le repli garde la même porte, pas les mêmes positions.** En cas de repli vers le moteur par zones, la visionneuse en pastilles serait à réécrire, les mesures de positions seraient perdues et 7 tests sur 23 tomberaient. Le garde-fou du board (« même interface ») n'est tenu qu'en partie. À accepter tel quel, ou à repasser au board.
- **Le socle en parallèle des derniers préalables ?** L'Architecte garde l'ordre décidé (préalables d'abord). Sans objet si Raphaël valide la suite.
- **Le compteur de cycles** : tenu par la Qualité dans `qualite/cycles-de-correction.md` ; « sans test vert supplémentaire » compris comme « sans battre le record de tests verts ». À confirmer.
- **GitHub Desktop** pour récupérer le projet sur le Mac (application gratuite, en anglais) : proposé par le guide, à valider.
- **Les liens que la Qualité n'a pas pu ouvrir** : les ouvrir soi-même (listes à la fin des rapports de `qualite/rapports/`), ou autoriser les sites dans les réglages de l'environnement du projet.

### Sur les repères du football réel (2026-12-10)

- Un repère « à vérifier » ne compte pas parmi les indicateurs établis (hypothèse du chef de la recherche, appliquée par la liste des tests).
- Niveau de référence : les premières divisions.
- Rien n'est établi sur les duels : à reprendre par la Recherche football avant de juger l'étape 2 (demande du chef : les duels aériens).

### Avis de Raphaël à reporter (2026-12-10)

- Largeur en possession (situation s07) : le milieu 8 pourrait être un tout petit peu plus écarté. À donner à `design-tactique` au prochain réglage de la largeur.
- Visionneuse : la barre de lecture est trop grossière pour viser un instant (un pixel ≈ 4 s sur un match) ; ajouter des repères cliquables (mi-temps, buts). Constaté le 2026-12-11 sur la fiche du ballon naturel. À `tech-affichage-match`, sans urgence.
- 2026-12-13 (Raphaël) : plus tard, ajouter les **appels de balle**, et **la passe dans la course** d'un joueur lancé (R37 vise déjà un peu devant un partenaire en mouvement, sans appel).

## Maquettes des écrans de gestion (2026-12-15)
- Nom de l'écran d'accueil : « Messages » ou « Accueil » ; clair ou sombre par défaut ; police (Inter recommandée).
- Nom du club d'exemple : « US Valbrune » à faire vérifier par business-droits (FC Marenval refusé : trop proche d'un vrai club).
- Les crans (philosophie, niveau de connaissance « suivi ») et le potentiel affiché sont-ils des jauges déguisées ? (Avocat du diable)
- Effectif : ajouter des statistiques factuelles (minutes, buts) ? Recrutement : montrer un repère de coût avant la négociation ?
- Bouton d'avance : s'arrête-t-il sur tous les messages « à traiter » ou seulement ceux à échéance ?
- Tactique : consignes au niveau intermédiaire ; couches 5-6 en lecture seule au niveau simple ; plans B et C.
- Jugements signés : il faudra un générateur de texte et un modèle de biais du staff (à spécifier avant de coder).
- (maquettes FM24) Ressemblance d'ensemble au cadre de Football Manager : à ajouter à `questions-pour-un-juriste.md` (verdict droits orange). Interdit : relever les couleurs exactes de FM24.
- (maquettes FM24) Unifier les noms d'exemple dans les fichiers de contenu (club US Valbrune, manager Étienne Carvalle, staff Valiot/Ferrand/Dessange) ; trancher les 5 curseurs de philosophie et le statut « En forme ».
- (maquettes v2) Noms de remplacement pour 4 menus du skin FM24 (Planificateur, Centre de données, Vision du club, Centre de développement) avant diffusion publique ; vérifier les noms fictifs (US Valbrune, Mont-Clair, Cap-Rouge, Saint-Aubry, Fontclair, Plaine-Haute, Lorvane, Haut-Val, Valdor).
- (maquettes v2) Montrer un jour les niveaux « Fourchettes » et « Chiffres exacts » ; l'analyse des 5 derniers matchs et les prédictions du staff demandent que le moteur journalise ces faits : à confirmer avec le CTO.
- (maquettes v2) Écrans non maquettés : Staff, Compétitions, Planificateur, Centre médical, Dynamique, Vision du club, Centre de développement, Négociation.

## Maquettes v3 « plus humaines » (2026-12-15)
- Raphaël valide-t-il le trio Barlow Condensed / Source Sans 3 / Source Serif 4 (italique pour les mots signés) ? Alternatives écrites dans `typographie-humaine.md`.
- Relecture des licences des trois polices sur les pages officielles, page « Crédits et licences » dans le jeu, question au juriste sur la conversion WOFF2 (Business, orange).
- Montant « 1,4 M€ » à l'écran Transferts : seul prix affiché, présenté comme offre du club en négociation, jamais comme valeur du joueur.
- Les 4 menus dérivés de FM (Planificateur, Centre de données, Vision du club, Centre de développement) restent à renommer avant toute diffusion.
- Photo de stade (Unsplash, daniel mironov) : possiblement un stade réel (enseignes recadrées) ; la garde-t-on en maquette ? Inscrire les photos au registre des licences avant tout usage public.
- Portraits sobres (buste numéroté sans tête, option 1 de `v2/portraits-sobres.md`) : validés par Raphaël ?

## Maquettes v4 (2026-12-15)
- Valider : grain de papier 4 %, bouton « Continuer » en or, alerte orange #FF9548, Archivo seule (deux largeurs), Fiche joueur sans entrée de menu, sélection multiple dans Effectif, projection en pointillé dans Finances (le moteur sait-il la produire ?).
- Homonymie : le joueur Léo Saint-Aubry porte le nom de l'adversaire Saint-Aubry : renommer l'un des deux.
- Droits : registre des licences à créer (polices OFL, photos Unsplash/Pexels, icônes : Lucide ou maison ?), à relire sur les pages officielles (Business, orange).

## Maquettes v5 (2026-12-15), à trancher par Raphaël
Voir `conception/maquettes-ecrans/v5/compte-rendu.md` §« Écarts » : niveau « chiffres exacts » (doc ch. 25) ou non ; portraits en silhouettes ou vraies photos ; garder le nom Valbrune ; 3D plus fouillée (heures de travail) ou 2D ; direction papier/encre au lieu du grenat/or de v4 ; licence des icônes.

- (maquettes v6) À valider par Raphaël : Inter (OFL) contre Figtree ; plage 70-95 % du curseur de transparence ; touche V « voir le décor » ; écran Match grisé hors jours de match ; seuil « information ancienne » (60 jours) ; touches C, G, A, S de l'entraînement. Écrans restants à maquetter : Tactique, Calendrier, Transferts, Club, Finances, Centre médical. Juriste : bouton « Continuer », marque Valbrune, usage interne des captures FM24.
