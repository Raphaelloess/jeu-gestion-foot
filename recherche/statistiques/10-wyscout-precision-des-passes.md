# Précision réelle des passes (Wyscout ouvert, cinq championnats 2017-18)

Établie le 2026-12-26. Source : données ouvertes Wyscout (figshare, article 7770599), 1 493 587 passes hors centres, coups de pied arrêtés et passes de la main. Calcul : `specs/moteur-de-match/calculs/precision_des_passes_wyscout.py` (tags 1801 précise, 1802 imprécise ; intervalles de Wilson à 95 %). Licence : voir fiche 09.

| Repère | Réel |
|---|---|
| Précision totale | 84,7 % (84,66 à 84,78) |
| Passes par équipe et par match | 428,6 toutes passes, 409,0 hors centres |
| Précision d'une équipe sur un match | médiane 84,1 %, 5e centile 73,5 %, 95e centile 91,2 % |
| Longueur moyenne | 19,5 m |
| Centres | 58 634, 31,3 % précis |

| Par direction | Passes | Précision |
|---|---|---|
| Vers l'arrière (< -10 m) | 190 620 (12,8 %) | 96,0 % |
| Latérale (±10 m) | 769 547 (51,5 %) | 88,5 % |
| Vers l'avant (> 10 m) | 533 420 (35,7 %) | 75,3 % |

| Par longueur | Précision |
|---|---|
| < 15 m | 86,3 % |
| 15 à 30 m | 88,7 % |
| > 30 m | 70,8 % |

| Par tiers (départ) | Précision |
|---|---|
| Défensif | 83,0 % |
| Médian | 86,7 % |
| Offensif | 82,5 % |

| Tiers × direction | Précision |
|---|---|
| Défensif : arrière / avant / latérale | 96,7 / 74,3 / 89,4 % |
| Médian : arrière / avant / latérale | 96,8 / 76,3 / 90,9 % |
| Offensif : arrière / avant / latérale | 93,5 / 74,2 / 82,6 % |

Zone latérale de départ : aile 82,8 %, couloir intérieur 85,9 %, axe 85,9 %.

**Non trouvé** : la part de passes lobées par longueur est dans `passes_hautes_wyscout.py` (11,1 % de passes hautes, 52 % au-delà de 30 m) ; le premier contrôle et les choix défensifs ne sont pas mesurables avec ces données. Les seuils de direction (10 m) et de longueur sont des conventions du dépôt.
