# Fiche d'arrêt du moteur de match (2026-12-23)

Rédigée par le comité (Recherche, Bon sens, Production) pour Raphaël ; à valider ou retoucher par lui avant le lot 16. Méthode : `memoire/decisions/2026-12-23-methode-fin-du-moteur.md`.

**Comment l'utiliser.** Chaque ligne se coche par « je l'ai vu » sur 3 à 5 cas rejoués, ou par une commande qui répond OK ou ÉCHEC. **Jamais sur un chiffre** : la colonne « Signal » alerte (elle dit « cherche un défaut »), elle ne bloque rien (règle du 12/12). Les fourchettes réelles sont des ordres de grandeur, à recouper par la Recherche (« à sourcer » = pas de repère établi).
**Sortie.** Au moins **12 lignes sur 14 cochées**, dont les lignes 12, 13 et 14 obligatoires. On allume alors la configuration, on la gèle et on avance sur le reste du jeu. Si les signaux restent très anormaux (ex. tirs à plus de 2 fois le réel) malgré 12 cases, on revient au comité avant de geler.
**Suivi.** Après l'assemblage et après chaque lot, on revérifie toutes les lignes ; une ligne cochée qui se décoche déclenche la règle de blocage.

| N° | Observation à cocher | Comment la vérifier | Signal (ordre de grandeur réel) | Lot qui la débloque | ☐ |
|---|---|---|---|---|---|
| 1 | Gardien : il bouge vers le ballon, arrête certains tirs, en encaisse d'autres ; aucun but sur un tir facile en pleine lunette | Rejouer 5 tirs cadrés | part cadrée à sourcer | acquis | ☐ |
| 2 | Un tireur gêné tire moins bien qu'un tireur libre | Revoir 5 tirs pressés et 5 libres | à sourcer | acquis (lot 14) | ☐ |
| 3 | Défense de la surface : les défenseurs reviennent, bloquent, dégagent ; pas d'attaquant libre à 6 m | Rejouer 5 attaques dans la surface | tirs 23-28 par équipe | lot 16 | ☐ |
| 4 | Penalty rare, sur faute nette, tir varié (marqué, arrêté ou manqué) | Compter sur 20 matchs, rejouer 3 penaltys | ~0,3 par match | lots 16 et dispersion | ☐ |
| 5 | Corners : naissent de ballons sortis ou déviés, puis sont joués | Rejouer 3 matchs | 4,6-5,7 par équipe (1,35 au lot 15) | lot « où va le ballon » | ☐ |
| 6 | Fautes sifflées sur de vrais contacts, coups francs visibles, pas toutes au même endroit | Compter sur 20 matchs | 11-13 par équipe (1,6 avant) | lot 15 (à confirmer) | ☐ |
| 7 | Jaunes plus fréquents que rouges ; un rouge fait jouer à dix ; aucun carton sans faute | Compter sur 20 matchs, rejouer un rouge | rouges 0,70 par équipe au lot 15 ; réel à sourcer | lot cartons | ☐ |
| 8 | Une équipe nettement plus forte domine : plus de ballon, plus d'approches du but | 5 matchs entre équipes inégales | écart typique 7,5-8,5 pts de possession ; passes 850-950 | lot valeur du ballon gardé | ☐ |
| 9 | Variété : centres, longs ballons, dribbles dans un même match | Rejouer 2 matchs, noter un exemple de chaque | à sourcer | lots « où va le ballon » et valeur du ballon | ☐ |
| 10 | Têtes : duel aérien lisible sur centre et corner, avec un vainqueur | Rejouer 3 centres | à sourcer | lots 16 et « où va le ballon » | ☐ |
| 11 | Un match rejoué ressemble à un match : occasions espacées, pas de rafale ininterrompue de tirs | Revoir 15 minutes de 3 matchs | tirs 23-28 ; part cadrée à sourcer (52 % au lot 15) | à cocher en dernier | ☐ |
| 12 **(obligatoire)** | Les tests tactiques de sens sont tous verts | Commande des 14 tests | 10 sur 14 le 20/12 | sans objet | ☐ |
| 13 **(obligatoire)** | Aucun match bloqué : 20 matchs sur 20 vont au bout | Commande de 20 matchs | sans objet | sans objet | ☐ |
| 14 **(obligatoire)** | Même graine = même match ; jeu éteint = empreintes d'avant ; tests verts | Rejeu deux fois, `./simu verifier` | sans objet | sans objet | ☐ |

À vérifier avant de figer : que l'outil de rejeu permet de choisir les cas (CTO) ; les fourchettes « à sourcer » (Recherche, avant le lot 16) ; quels 4 tests tactiques sont rouges.
Risque connu (Production) : les lignes 3, 5, 9 et 10 ne se débloquent qu'avec les lots 16 et « où va le ballon » ; s'ils piétinent, le seuil de 12 n'est atteint par aucun chemin → retour au comité.
