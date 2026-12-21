# Maquette v7 (écrans de référence de Raphaël)

Ouvrir `maquette/index.html` en double-cliquant (aucun serveur, aucune dépendance).
Trois écrans : Vue d'ensemble (`#/accueil`), Effectif (`#/effectif`), Fiche joueur (`#/joueur/valcourt`). Les autres entrées du menu ouvrent une page « Bientôt ».
Contenu : `conception/maquettes-ecrans/v7/contenu-3-ecrans.md`. Style : `conception/maquettes-ecrans/v7/style-references.md`.

- `css/`, `js/` : cadre (barre, menu), trois pages, icônes et écussons dessinés pour le projet.
- `donnees/` : source unique (club, staff, joueurs, messages, calendrier, météo).
- `polices/` : Playfair Display et Inter (OFL, textes de licence joints), issues des paquets npm `@fontsource`.
- `ancien/` : l'ancienne maquette (papier, scotch, lieux), rangée sans suppression. `ancien/index.html` fonctionne toujours.

Vérifier : `NODE_PATH=/opt/node22/lib/node_modules node maquette/outils/verifier.js --captures`
Attendu : « TOUT PASSE » aux trois tailles, captures dans `maquette/captures/`.
