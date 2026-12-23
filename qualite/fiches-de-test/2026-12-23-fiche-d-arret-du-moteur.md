# Fiche d'arrêt du moteur de match (2026-12-23)

Rédigée par le comité (Recherche, Bon sens, Production) pour Raphaël ; à valider ou retoucher par lui avant le lot 16. Méthode : `memoire/decisions/2026-12-23-methode-fin-du-moteur.md`.

**Comment l'utiliser.** Chaque ligne se coche par « je l'ai vu » sur 3 à 5 cas rejoués, ou par une commande qui répond OK ou ÉCHEC. **Jamais sur un chiffre** : la colonne « Signal » alerte (elle dit « cherche un défaut »), elle ne bloque rien (règle du 12/12). Fourchettes réelles : cinq grands championnats 2023-24, FBref/Opta, détail et liens dans `recherche/statistiques/05-reperes-fiche-d-arret.md` (sommes à contrôler à la source ; « non trouvé » = pas de repère).
**Sortie.** Au moins **12 lignes sur 14 cochées**, dont les lignes 3, 8, 11, 12, 13 et 14 obligatoires (décision de Raphaël du 23/12). On allume alors la configuration, on la gèle et on avance sur le reste du jeu. Si les signaux restent très anormaux (ex. tirs à plus de 2 fois le réel) malgré 12 cases, on revient au comité avant de geler.
**Suivi.** Après l'assemblage et après chaque lot, on revérifie toutes les lignes ; une ligne cochée qui se décoche déclenche la règle de blocage.

| N° | Observation à cocher | Comment la vérifier | Signal (ordre de grandeur réel) | Lot qui la débloque | ☐ |
|---|---|---|---|---|---|
| 1 | Gardien : il bouge vers le ballon, arrête certains tirs, en encaisse d'autres ; aucun but sur un tir facile en pleine lunette | Rejouer 5 tirs cadrés | arrêts du gardien : 66 à 70 % des tirs cadrés | acquis | ☐ |
| 2 | Un tireur gêné tire moins bien qu'un tireur libre | Revoir 5 tirs pressés et 5 libres | tirs contrés : 25 à 29 % des tirs subis | acquis (lot 14) | ☐ |
| 3 **(obligatoire)** | Défense de la surface : les défenseurs reviennent, bloquent, dégagent ; pas d'attaquant libre à 6 m | Rejouer 5 attaques dans la surface | tirs 12 à 14 par équipe (24 à 27 par match) | lot 16 | ☐ |
| 4 | Penalty rare, sur faute nette, tir varié (marqué, arrêté ou manqué) | Compter sur 20 matchs, rejouer 3 penaltys | 0,28 à 0,34 par match ; 80 % marqués, 14 % arrêtés, 6 % hors cadre | lots 16 et dispersion | ☐ |
| 5 | Corners : naissent de ballons sortis ou déviés, puis sont joués | Rejouer 3 matchs | 4,7 à 5,4 par équipe (1,35 au lot 15) ; origine non trouvée | lot « où va le ballon » | ☐ |
| 6 | Fautes sifflées sur de vrais contacts, coups francs visibles, pas toutes au même endroit | Compter sur 20 matchs | 11 à 13 par équipe (1,6 avant) ; part en surface non trouvée | lot 15 (à confirmer) | ☐ |
| 7 | Jaunes plus fréquents que rouges ; un rouge fait jouer à dix ; aucun carton sans faute | Compter sur 20 matchs, rejouer un rouge | rouges 0,08 à 0,12 par équipe (0,70 au lot 15), dont ~40 % de deuxièmes jaunes ; jaunes 1,95 à 2,40 | lot cartons | ☐ |
| 8 **(obligatoire)** | Une équipe nettement plus forte domine : plus de ballon, plus d'approches du but | 5 matchs entre équipes inégales | écart de saison ~24 pts entre trio haut et trio bas ; passes 480 à 515 par équipe (FBref) | lot valeur du ballon gardé | ☐ |
| 9 | Variété : centres, longs ballons, dribbles dans un même match | Rejouer 2 matchs, noter un exemple de chaque | centres 17 à 18,5, longs ballons 68 à 74, dribbles 16 à 19 par équipe | lots « où va le ballon » et valeur du ballon | ☐ |
| 10 | Têtes : duel aérien lisible sur centre et corner, avec un vainqueur | Rejouer 3 centres | duels aériens 24 à 31 par match, 48 à 50 % gagnés (repère fragile) | lots 16 et « où va le ballon » | ☐ |
| 11 **(obligatoire)** | Un match rejoué ressemble à un match : occasions espacées, pas de rafale ininterrompue de tirs | Revoir 15 minutes de 3 matchs | tirs 12 à 14 par équipe ; part cadrée 31 à 34 % (52 % au lot 15) | à cocher en dernier | ☐ |
| 12 **(obligatoire)** | Les tests tactiques de sens sont tous verts | Commande des 14 tests | 10 sur 14 le 20/12 | sans objet | ☐ |
| 13 **(obligatoire)** | Aucun match bloqué : 20 matchs sur 20 vont au bout | Commande de 20 matchs | sans objet | sans objet | ☐ |
| 14 **(obligatoire)** | Même graine = même match ; jeu éteint = empreintes d'avant ; tests verts | Rejeu deux fois, `./simu verifier` | sans objet | sans objet | ☐ |

À vérifier avant de figer : l'outil « choisir les cas » (spec : `specs/moteur-de-match/outil-choisir-les-cas.md`, à coder avant le lot 16) ; quels 4 tests tactiques sont rouges ; Raphaël choisit la définition des passes et de la part cadrée (Opta/FBref ou Amisco).
Risque connu (Production) : les lignes 3, 5, 9 et 10 ne se débloquent qu'avec les lots 16 et « où va le ballon » ; s'ils piétinent, le seuil de 12 n'est atteint par aucun chemin → retour au comité.
