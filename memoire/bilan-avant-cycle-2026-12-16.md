# Bilan chiffré du moteur avant le cycle de correction (2026-12-16)

Moteur à agents, version 2, avec 2.4 (jeu aérien R108 à R112), R113 (tir de loin) et 2.5b (mesures). Lot de 130 matchs (13 scénarios, graines 1 à 10, 4 min 46 s). Ce sont des signaux pour réfléchir, jamais des cibles. Repères réels : `recherche/statistiques/` (FBref/Opta 2023-24, cinq grands championnats). Nombres par match, les deux équipes ensemble sauf mention contraire.

## Le score d'un match
| | Moteur | Vrai foot |
|---|---|---|
| Buts par match | **31,9** | environ 2,7 |
| Tirs par match | **110** (112,8 sur les tests) | 23 à 28 |
| Tirs cadrés | 58,7 % | 35 à 41 % |
| Tirs hors surface | 22,4 % | environ 32 % |
| Tirs contrés | 13,4 % | non trouvé pour une division |
| Passes par match | **1 412** | 850 à 950 |
| Passes réussies | 84,8 % | 77 à 86 % (dans la fourchette) |
| Écart typique de possession | 0,74 point | 7,5 à 8,5 points |

Lecture : le moteur produit environ **12 fois trop de buts** et **4 fois trop de tirs**. Les passes sont trop nombreuses et trop sûres, et la possession est presque toujours à 50/50 (les deux équipes se ressemblent trop, c'est un signal, pas un réglage à faire).

## Fautes, duels, tête (2.5b)
| | Moteur | Vrai foot |
|---|---|---|
| Fautes par équipe | **1,9** | 11 à 13 |
| Tacles tentés par équipe | 13,5 | 15 à 18 |
| Tacles gagnés | 53,8 % | environ 60 % |
| Duels aériens par match | **6,9** | 24 à 31 |
| Têtes sans duel | 87,6 % | non trouvé |

Lecture : les tacles sont dans le bon ordre de grandeur. Les **fautes sont six fois trop rares** et les **duels aériens quatre fois trop rares** : presque tout se joue sans contact, ce qui va avec ton constat de trop d'espace.

## Ce que la défense produit (signaux)
- **89,4 % des tirs sont ouverts** (aucun défenseur de champ entre le tireur et les poteaux).
- 99,4 % des tirs suivent une passe reçue ; 88 % sont pris dans les 3 s après une passe reçue dans la zone de danger.
- Au moment du tir : un cadreur et un couvreur en moyenne, 0,12 défenseur qui ferme l'axe.
- 6,6 % des passes sont touchées par un adversaire dans les 0,4 s (repère réel : environ 3 %).
- Cadreurs dépassés (match 42) : 14,5 % des pas en cadrage ; 85 allers-retours de désignation.
- Tirs de repli (R113) : 5 477 sur 14 303 tirs (38 %), dont 2 853 hors de la surface.

## Les 20 tests de la liste
12 verts sur 20. Rouges : passes (ETA1), tirs (ETA3, ETA4), tirs cadrés (FRA1), écart de possession (FRA2), passes entre les lignes (SOU-C4a), centres (SOU-C5b, 0,1 par match), part de passes dans le camp adverse (NSO-C2). Les verts sont les tests de sens (la tactique change le jeu dans le bon sens : hauteur du bloc, compacité, largeur, relance, tirs de loin).

## Ce que ça dit, et ce qui recoupe ton constat
1. Les réglages tactiques agissent dans le bon sens (12 verts) : la structure est saine, le problème n'est pas là.
2. Les tirs sont trop faciles : presque tous partent sans défenseur sur la ligne de tir, après une passe dans la zone de danger. Cela rejoint ce que tu vois : trop d'espace et trop de lignes de passe ouvertes (resserrer le milieu, fermer les lignes, qui sort et qui couvre).
3. Le contact manque : peu de fautes, peu de duels aériens, trop peu de dribbles et de 1 contre 1 pour un jeu réel.
4. Les passes à 1 400 par match avec 85 % de réussite : la possession tourne sans pression réelle.

## Pistes pour le cycle de correction (2.6), à toi de trancher
Fiche de recherche : `recherche/tactique/08-comportements-defense-attaque.md` (24 sources de coachs et tacticiens).
- Choisir qui sort selon l'accès et l'angle, en tenant compte des autres menaces (ton constat du 15).
- Resserrer le milieu et fermer les lignes de passe, plutôt que seulement placer les cadreurs.
- Un trait d'audace pour le 1 contre 1 des ailiers et des porteurs.
- Un tir tenté même sous pression (R113 le fait déjà pour le tir de repli, à étendre ?).
- Plus de contact : fautes et duels aériens.
