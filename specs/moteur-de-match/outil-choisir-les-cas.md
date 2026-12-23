# Outil « choisir les cas » (demande de Raphaël, 2026-12-23)

Besoin : la fiche d'arrêt demande de rejouer 3 à 5 cas précis par ligne. Aujourd'hui `./simu rejouer` ne prend que `--graine` : Raphaël ne peut pas choisir un tir cadré, un penalty, un corner, un rouge.
Constat : le journal d'événements contient déjà les lignes `tir`, `faute`, `carton`, `degagement`, `ballon_mort` (lot 15).

## À coder (équipe Technique, branche du moteur, avant le lot 16)
1. `./simu cas --types tir_cadre,penalty,corner,rouge,centre,tete,dribble,long_ballon,tir_pressé,tir_libre,attaque_surface --graines 1-20` : liste numérotée de cas (type, graine, minute, joueurs, issue) tirés des journaux, avec l'option d'en tirer N au hasard avec une graine fixe pour que le choix reste le même d'une session à l'autre.
2. `./simu rejouer --graine G --a 34:12` (ou `--cas N`) : ouvre la page du match déjà positionnée 5 s avant l'événement, avec les options des lots allumés (toutes les options `--avec-*` regroupées sous `--avec-candidate`).
3. `./simu fiche-d-arret` : produit une page qui range les cas par ligne de la fiche (1 à 11), un lien par cas, et lance les commandes des lignes 12 à 14 (tests tactiques, 20 matchs, empreintes) avec OK ou ÉCHEC.
4. Les comptes des lignes 4, 6, 7 (penaltys, fautes, cartons sur 20 matchs) s'affichent par la même commande.

Critères d'acceptation (oui ou non) : chaque type de cas listé donne au moins 5 cas sur 20 graines ou le dit ; `rejouer --cas` arrive à la bonne minute ; sans option, les empreintes d'avant sont inchangées ; un test vérifie que `rejouer` accepte la configuration candidate (leçon du 20/12).
Aucune règle du moteur n'est touchée.
