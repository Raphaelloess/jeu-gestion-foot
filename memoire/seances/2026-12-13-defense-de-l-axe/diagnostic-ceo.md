# Diagnostic du CEO sur le match 42, sans toucher au code (2026-12-13, après la décision du board)

Objection 2 de l'avocat du diable : « l'axe est la cause des 54 buts n'est pas démontré ». Lecture du journal de main (`fd826d4`, empreinte `5bb6.6063.391a`) avec `specs/moteur-de-match/calculs/tirs_du_match.py`, état du pas d'avant chaque tir.

| Ce qu'on mesure | Match 42 | Repère réel (couloir, jamais cible) |
|---|---|---|
| Tirs | 155 (A 80, B 75) | 23 à 28 par match (statistiques/01, établi) |
| Défenseurs de champ dans le triangle tireur-poteaux | 0 sur 155 tirs (correction : voir la note en bas) | non trouvé (fiche 04) |
| Défenseurs de champ plus près de leur but que le tireur | 4 ou 5 sur 137 tirs | — |
| Adversaire le plus proche à moins de 2 m | 61 tirs | — |
| Tirs pris dans la surface | 155 sur 155, tous entre 8,9 et 16,5 m (150 entre 11 et 16,5 m) | 52 à 68 % dans la surface (statistiques/01 C9) |
| Distance moyenne | 13,6 m | 13,6 à 16,1 m par équipe (fiche 04) |
| Tirs cadrés | 100 sur 155, 65 % | 35 à 41 % (statistiques/01, indicateur 4) |
| Buts sur tirs cadrés | 54 sur 100 | gardien provisoire, hors mission jusqu'ici |
| Phase | attaque placée pour 155 | — |

## Ce que ça dit

1. **Le bloc est bien derrière le ballon, mais pas sur la ligne de tir.** Dans 137 tirs, 4 ou 5 défenseurs sont plus près de leur but que le tireur, et pourtant personne n'est dans le triangle au moment où le tireur décide. C'est exactement le principe qui manque selon la fiche 04 et le CTO : se placer côté but, sur la ligne porteur-but, et fermer l'angle. L'axe explique donc l'**ouverture** des tirs.
2. **Il y a au moins deux autres causes, que l'axe ne réglera pas seul** (l'objection de l'avocat tient en partie) :
   - **Personne ne tire de loin.** Les 155 tirs partent tous de la surface, entre 9 et 16,5 m. Dans le réel, un tiers à la moitié des tirs viennent de l'extérieur. La décision de tirer semble ne s'ouvrir qu'à l'intérieur de la surface (à vérifier dans la règle du tir : c'est un défaut de logique probable, pas un chiffre).
   - **Le tir cadre trop et le gardien arrête peu** : 65 % de tirs cadrés contre 35 à 41 % dans le réel, et 54 buts sur 100 tirs cadrés. Le gardien est encore provisoire (étape 6). Les tirs contrés manquent aussi (1 sur 155), ce qui relève de l'axe.
3. **Le marqueur** : le CTO l'a lu dans le code (tour 2 du board). Le 0,6 s vient de deux règles voulues ; la cible de marquage suit le marqué sans délai. Pas de défaut de logique sur la durée. Reste l'avance du receveur visé, sans source (fiche 04 : non trouvée).

## Conséquence pour la suite (méthode A)

- L'axe passe bien en premier : il traite l'ouverture des tirs et les tirs contrés.
- À ajouter à l'inventaire des principes (P16), côté attaque : **la décision de tirer de loin** (vérifier la règle) et **la précision du tir**, que la liste actuelle ne couvre pas. Le gardien reste à l'étape prévue.
- Au point d'arrêt après l'axe, ne pas attendre que les buts baissent beaucoup : le tir et le gardien pèsent aussi.

## Correction (même jour, relevée par `tech-outils` et `tech-affichage-match`)

Le moteur écrit l'événement `tir` à la fin du vol du ballon, pas à la frappe : `tirs_du_match.py` lisait donc la trame de 1 à 7 pas trop tard. À l'état exact du pas d'avant la frappe, **155 tirs sur 155 sont ouverts** (au lieu de 146 et 9). Les conclusions ne changent pas. La mesure officielle est désormais celle de `./simu match` (bloc « Défense des tirs »).
