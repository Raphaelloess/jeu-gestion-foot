# Consigne du CEO à `recherche-statistiques` (2026-12-13, après la validation de Raphaël)

Raphaël a validé le plan du comité : le contrôle raté devient un geste physique, et l'ampleur de chaque cause se règle sur des données ouvertes gratuites (compte rendu : `memoire/decisions/2026-12-13-controles-sans-source.md`). Principe de Raphaël : reproduire de vrais comportements, jamais viser un chiffre.

Ton travail (tu n'as pas d'outil pour lancer un programme : le CEO fera les comptes d'après ta définition) :

1. **StatsBomb Open Data** (github.com/statsbomb/open-data) : lis la licence (`LICENSE.pdf`, conditions d'usage) et la documentation des événements (Open Data Events Specification). Dis si un usage pour régler un jeu vendu est permis, et à quelles conditions (mention, interdiction). Relève exactement les champs utiles : type `Miscontrol`, `Ball Receipt*` et son issue `Incomplete`, `under_pressure`, sur la passe : `height` (Ground, Low, High), `length`, `body_part`, et ce qui relie une passe à sa réception.
2. **Wyscout (Pappalardo et coll., Scientific Data, 2019)** : licence (CC BY 4.0 ?), et s'il existe un équivalent du contrôle raté (balise « ball lost », « touch » ?). Une ligne par point, sans plus si c'est moins utile que StatsBomb.
3. Écris la **définition commune** « raté = perte au premier contact » : quels événements StatsBomb comptent comme un contrôle raté du receveur, lesquels n'en sont pas (passe coupée en route, duel perdu après contrôle), et le pendant exact dans notre journal de match.
4. Donne au CEO la **liste des comptes à faire** : taux de contrôle raté selon la hauteur de la passe, sa longueur (classes), la pression, et si possible la partie du corps ; quelles compétitions prendre (masculines, première division, saisons complètes si possible).

Rendu : ajoute une section « Données ouvertes : licence, champs, définition » à `recherche/statistiques/04-passes-controles-choix.md` (sans toucher au reste), avec liens et « établi / probable / non trouvé ». Rapport final au CEO : 15 lignes au plus, avec la ligne « RECHERCHES WEB : question → fichier ».
