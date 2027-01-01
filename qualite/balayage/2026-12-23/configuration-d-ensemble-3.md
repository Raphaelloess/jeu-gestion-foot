# Configuration d'ensemble n°3 : au-dessus de G, lots 36 à 59 (2026-12-31 et 2027-01-01)

Auteur : `design-equilibrage`. Rien n'est réglé, aucun code touché : mesures et propositions. Scénario `base`, **16 graines (1 à 16)**, par équipe et par match, 4 cœurs, un seul `./simu` à la fois. G = F (46 lots, `candidate-ensemble-2.txt`) + R276, R277, R282, R283 (`candidate-g.txt`). Cibles réelles : celles de la consigne (comme l'ensemble n°2). Programme : `tableau-ensemble-3.py` ; sortie : `ensemble-3-tableau.txt`.

## 1. Réponse courte

**Retenue : K14 = G + R286 + R287 + R288** (corner non contrôlé, geste suivant imparfait, pas de passe gagnée par le seul bonus d'aile ; 53 lots ; `candidate-ensemble-3.txt`). **Repli : K7 = G + R286 + R287** (lot 58 entier ; 52 lots ; `candidate-ensemble-3-repli.txt`).

- **Statistique** : G est à 10 indicateurs hors cible sur 14 ; **K14 à 7** (comme F au n°2), K7 à 9, G + R288 seule à 8. Aucune des 18 configurations n'est à moins de 7. Les configurations avec R249 (K1 à K4, K10 à K13) sont à 10-12 et tirent 21 à 28.
- **Visuel** (6 défauts de Raphaël) : K14 en corrige **6/6** (G : 4/6), K7 5/6, K9 (lot 59) 5/6. Mais « corrigé » = règle allumée ; l'effet n'est vu qu'en journal (section 4), pas à l'écran.
- **Ce qui ne change pour aucune configuration** : **le porteur reste à 3,7-3,9 m/s** (G 3,74 ; K14 3,76 ; K7 3,75 ; G + R288 3,69 ; K3 3,87 ; lot 59 3,86), et **les tirs restent au-dessus du réel** (K14 20,28 [+2,03 sur G, non distinguable] pour 11,5-14). Aucune combinaison n'a fait baisser les tirs.
- **R249 (lecture de la course) est un piège** : il ferme bien la faille du lot 59 (passes non reçues 17,9 % → 9-10,7 %, trop parfait pour 15,3 % réel ; interceptées 14 % → 6,7 %) mais les tirs montent (+3,97 à +6,31 *), les centres montent à 28-32 (réel 17-18) et les buts à 3,0-3,8.

## 2. Configurations mesurées (16 graines chacune)

Jouées ici (`ens3-k1.csv` … `ens3-k14.csv`, `./simu balayage --plan lots --lots "$(cat candidate-g.txt),<ajouts>" --graines 1-16 --nom ens3-kN --coeurs 4`, 9 min chacune) : K1 à K5, K7, K8, K10 à K14. **Reprises** des CSV gardés (lot-57.csv : K6, G + R284, G + R285 ; lot-59.csv : K9, G + R288, G + R289 ; G) : reconnues par l'ensemble des lots, aucune ligne DIVERGENCE. Contrôle : K7 rejoué = `lot-58.csv` (L58) : **16 empreintes sur 16 égales**. Journaux des 4 configurations suivies (graines 1 à 4, `ensemble-3-journaux.txt`) : 16 empreintes sur 16 égales à celles du CSV.

| Lettre | Lots ajoutés à G |
|---|---|
| K1 | R249 R250 (lot 39) |
| K2 | R249 R250 R252 |
| K3 | K2 + R251 (lots 39 et 40) |
| K4 | K2 + R246 (défenseur qui rate, lot 36) |
| K5 | R274 R275 (lot 52) |
| K6 | R284 R285 (lot 57) |
| K7 | R286 R287 (lot 58) |
| K8 | R287 seule |
| K9 | R288 R289 (lot 59) |
| K10 | K2 + R288 |
| K11 | K2 + R286 R287 |
| K12 | K11 + R284 R285 |
| K13 | K12 + R274 R275 |
| **K14** | **R286 R287 R288** |

## 3. Tableau (14 indicateurs ; `(xN)` = hors cible de ce facteur ; intervalle à 95 %)

| Configuration | tirs | buts | tirs_d1 | tirs_d2 | tirs_d4 | centres | corners | erreur_passes | fautes | jaunes | penaltys | tacles | dribbles | passes | hors cible /14 | dont >= x1,5 | visuel /6 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| G  (F + lots 53 et 56) | 18.25 (x1.3) | 2.50 (x1.9) | 2.84 (x1.4) | 8.41 (x2.2) | 3.59 (x1.3) | 19.59 | 2.72 (x1.7) | 17.93 (x1.2) | 9.22 (x1.2) | 2.16 | 0.25 | 14.84 | 9.47 (x1.4) | 631.50 (x1.5) | 10 | 4 | 4 |
| K1 G + R249 R250 (lecture de la course) | 24.56 (x1.8) | 3.78 (x2.9) | 5.00 (x2.4) | 12.31 (x3.2) | 4.00 (x1.4) | 32.19 (x1.8) | 4.16 | 9.03 (x1.7) | 8.56 (x1.3) | 2.12 | 0.47 (x3.1) | 13.91 (x1.1) | 12.28 (x1.1) | 574.69 (x1.4) | 12 | 7 | 4 |
| K2 G + R249 R250 R252 | 22.47 (x1.6) | 3.09 (x2.4) | 4.12 (x2.0) | 10.41 (x2.7) | 4.66 (x1.7) | 28.56 (x1.6) | 3.75 (x1.3) | 10.43 (x1.5) | 8.38 (x1.3) | 2.09 | 0.38 | 13.94 | 11.94 (x1.1) | 598.28 (x1.5) | 11 | 6 | 5 |
| K3 G + R249 R250 R251 R252 (lots 39 et 40) | 22.22 (x1.6) | 3.03 (x2.3) | 4.25 (x2.0) | 10.31 (x2.6) | 4.31 (x1.5) | 29.28 (x1.6) | 3.81 (x1.2) | 10.72 (x1.4) | 7.91 (x1.4) | 1.91 | 0.28 | 15.22 | 11.34 (x1.2) | 593.81 (x1.5) | 11 | 6 | 5 |
| K4 K2 + R246 (défenseur qui rate) | 28.31 (x2.0) | 4.22 (x3.2) | 5.44 (x2.6) | 13.62 (x3.5) | 4.69 (x1.7) | 30.75 (x1.7) | 4.22 | 5.75 (x2.7) | 9.09 (x1.2) | 2.66 | 0.50 (x3.3) | 17.12 | 12.97 | 578.12 (x1.4) | 10 | 8 | 5 |
| K5 G + R274 R275 (lot 52) | 19.34 (x1.4) | 2.72 (x2.1) | 3.44 (x1.6) | 11.22 (x2.9) | 1.81 (x1.5) | 17.84 | 2.91 (x1.6) | 19.52 (x1.3) | 9.84 (x1.1) | 2.53 | 0.31 | 17.72 | 10.72 (x1.3) | 554.94 (x1.4) | 10 | 5 | 4 |
| K6 G + R284 R285 (lot 57) | 17.78 (x1.3) | 2.94 (x2.3) | 2.34 | 8.56 (x2.2) | 3.47 | 21.22 (x1.2) | 2.62 (x1.8) | 18.06 (x1.2) | 10.16 | 2.22 | 0.38 (x2.5) | 26.22 (x1.5) | 8.09 (x1.7) | 651.72 (x1.6) | 10 | 6 | 4 |
| K7 G + R286 R287 (lot 58) | 17.25 (x1.2) | 2.81 (x2.2) | 2.41 | 7.84 (x2.0) | 3.53 (x1.3) | 19.69 | 2.31 (x2.0) | 17.81 (x1.2) | 9.25 (x1.2) | 2.28 | 0.25 | 15.66 | 9.53 (x1.4) | 629.94 (x1.5) | 9 | 4 | 5 |
| K8 G + R287 seule | 18.41 (x1.3) | 2.56 (x2.0) | 3.00 (x1.4) | 8.53 (x2.2) | 3.66 (x1.3) | 21.19 (x1.2) | 3.12 (x1.5) | 18.03 (x1.2) | 8.88 (x1.2) | 2.25 | 0.41 | 15.09 | 9.84 (x1.4) | 630.00 (x1.5) | 11 | 4 | 4 |
| K9 G + R288 R289 (lot 59) | 24.56 (x1.8) | 3.16 (x2.4) | 3.75 (x1.8) | 12.53 (x3.2) | 3.56 (x1.3) | 17.22 | 3.31 (x1.4) | 16.04 (x1.0) | 9.84 | 2.69 | 0.38 | 18.44 | 11.25 (x1.2) | 574.50 (x1.4) | 9 | 4 | 5 |
| K10 K2 + R288 | 25.47 (x1.8) | 4.03 (x3.1) | 4.62 (x2.2) | 12.81 (x3.3) | 3.91 (x1.4) | 24.47 (x1.4) | 3.28 (x1.4) | 9.58 (x1.6) | 8.81 (x1.2) | 2.50 | 0.47 (x3.1) | 15.19 | 14.16 | 591.78 (x1.4) | 11 | 6 | 5 |
| K11 K2 + R286 R287 | 21.72 (x1.6) | 2.53 (x1.9) | 4.19 (x2.0) | 10.00 (x2.6) | 3.94 (x1.4) | 28.41 (x1.6) | 3.59 (x1.3) | 10.64 (x1.4) | 8.25 (x1.3) | 1.75 | 0.31 | 13.75 (x1.1) | 11.66 (x1.2) | 593.88 (x1.5) | 12 | 5 | 6 |
| K12 K11 + R284 R285 | 21.00 (x1.5) | 3.47 (x2.7) | 3.69 (x1.8) | 10.00 (x2.6) | 3.50 | 29.69 (x1.6) | 3.62 (x1.3) | 10.60 (x1.4) | 8.69 (x1.3) | 1.62 | 0.28 | 25.69 (x1.4) | 9.03 (x1.5) | 619.94 (x1.5) | 11 | 7 | 6 |
| K13 K12 + R274 R275 | 24.47 (x1.7) | 3.44 (x2.6) | 4.62 (x2.2) | 12.62 (x3.2) | 3.69 (x1.3) | 27.59 (x1.5) | 3.66 (x1.3) | 12.04 (x1.3) | 10.47 | 2.09 | 0.56 (x3.8) | 31.34 (x1.7) | 9.88 (x1.4) | 524.47 (x1.3) | 12 | 7 | 6 |
| K14 G + R286 R287 R288 (corner, finition, pari) | 20.28 (x1.4) | 3.03 (x2.3) | 3.25 (x1.5) | 10.12 (x2.6) | 3.41 | 19.41 | 2.69 (x1.7) | 15.19 | 9.88 | 2.53 | 0.34 | 16.97 | 10.72 (x1.3) | 611.09 (x1.5) | 7 | 4 | 6 |
| (ref) G + R284 | 17.50 (x1.2) | 2.47 (x1.9) | 2.16 | 8.84 (x2.3) | 3.53 (x1.3) | 20.91 (x1.2) | 2.81 (x1.7) | 17.93 (x1.2) | 8.09 (x1.4) | 1.78 | 0.19 | 25.62 (x1.4) | 7.38 (x1.9) | 641.69 (x1.6) | 11 | 5 | 4 |
| (ref) G + R285 | 17.16 (x1.2) | 2.00 (x1.5) | 2.91 (x1.4) | 8.44 (x2.2) | 3.31 | 20.25 (x1.1) | 2.44 (x1.9) | 18.81 (x1.2) | 10.34 | 2.25 | 0.22 | 17.44 | 10.12 (x1.4) | 644.69 (x1.6) | 9 | 4 | 4 |
| (ref) G + R288 | 20.06 (x1.4) | 2.66 (x2.0) | 3.47 (x1.7) | 9.62 (x2.5) | 2.97 | 17.91 | 3.00 (x1.6) | 15.71 | 9.72 | 2.44 | 0.44 (x2.9) | 18.78 | 11.44 (x1.2) | 603.66 (x1.5) | 8 | 5 | 5 |
| (ref) G + R289 | 20.78 (x1.5) | 3.12 (x2.4) | 3.31 (x1.6) | 9.88 (x2.5) | 3.47 | 20.28 (x1.1) | 2.62 (x1.8) | 17.81 (x1.2) | 9.00 (x1.2) | 2.47 | 0.25 | 16.16 | 9.34 (x1.5) | 606.31 (x1.5) | 10 | 4 | 5 |

« Visuel /6 » = immobilité, pressing à la perte, dégagement, dribbles (ces 4 : dans G), corner contrôlé (R286), perte d'une passe risquée en contre-attaque (R249+R252, R251, R288 ou R289). Le détail de chaque configuration (pires, meilleurs, écarts appariés à G avec *) est dans `ensemble-3-tableau.txt`.

## 4. Statistique contre visuel, sans moyenne

| | hors cible /14 | 3 pires (facteur) | 3 meilleurs | visuel /6 | vitesse du porteur (journaux) | passes perdues / interceptées (journaux) |
|---|---|---|---|---|---|---|
| G | 10 | tirs 11-18 m x2,16 ; buts x1,92 ; corners x1,73 | jaunes 2,16 ; tacles 14,84 ; centres 19,59 | 4 | 3,74 (16 matchs) | 18,2 % / 14,3 % |
| **K14** | **7** | tirs 11-18 m x2,60 ; buts x2,33 ; penaltys x2,29 (dans la cible par l'intervalle) | tacles 16,97 ; passes non reçues 15,19 % ; jaunes 2,53 | **6** | 3,76 (4 matchs) | 15,2 % / 11,4 % |
| K7 (repli) | 9 | buts x2,16 ; corners x2,03 ; tirs 11-18 m x2,01 | tacles 15,66 ; jaunes 2,28 ; centres 19,69 | 5 | 3,75 | 18,2 % / 14,1 % |
| G + R288 | 8 | penaltys x2,92 ; tirs 11-18 m x2,47 ; buts x2,04 | centres 17,91 ; jaunes 2,44 ; passes non reçues 15,71 % | 5 | 3,69 | 15,7 % / 11,3 % |
| K3 (lots 39+40) | 11 | tirs 11-18 m x2,64 ; buts x2,33 ; tirs < 11 m x2,02 | jaunes 1,91 ; tacles 15,22 ; dribbles 11,34 | 5 | 3,87 | 10,1 % / 6,7 % |
| K9 (lot 59) | 9 | tirs 11-18 m x3,21 ; penaltys x2,50 ; buts x2,43 | centres 17,22 ; tacles 18,44 ; passes non reçues 16,04 % | 5 | 3,86 (16) | 16,2 % / 12,0 % |

(Les journaux de K14, K7, G + R288 et K3 portent sur 4 graines seulement, ceux de G et K9 sur 16 : écart de 0,1 m/s non interprétable. « Perdues » = toute passe non reçue, Wilson par passe.)

Écarts appariés à G de K14 (* = intervalle sans zéro) : tirs +2,03 ; buts +0,53 ; tirs 11-18 m +1,72 * ; corners -0,03 ; passes -20,4 * ; tacles +2,12 * ; passes non reçues -2,73 points * ; dribbles +1,25.

## 5. Ce que K14 ne règle pas, et la règle qui le traiterait (rien n'est codé)

| Reste | Mesure | Règle qui le traiterait |
|---|---|---|
| **Porteur trop lent** (plainte n°1 de Raphaël) | 3,76 m/s, 31 % des pas sous 3 m/s : aucune des 18 configurations ne passe 3,9 | Physique : la première seconde après la réception et le virage (lot 56 : 2,90 → 3,26 m/s) ; les lots 53 à 56 ont épuisé la Décision |
| **Tirs** 20,3 (11,5-14) et tirs 11-18 m 10,1 | chaque règle qui fait garder le ballon (R288, R289, R249) ajoute des tirs | Décision : valeur du tir hors de la surface dans la note (pas un réglage ; lot 59 L59-4) ; à faire avant R289 |
| **Corners** 2,69 (4,7-5,4) | inchangé dans toutes | Physique : issue d'un ballon dévié ; R286 traite le contrôle, pas la cause |
| **Cas 3, défenseur parfait** : interceptées 11-14 % | R249 les ferme (6,7 %) mais tirs +4 | Décision : R249 lisant la course seulement pour la passe (pas pour le centre) |
| **Finition « trop parfaite »** | R287 (2 s moins sûr) : effet non visible au CSV (K8 : buts +0,06) | à juger à l'écran ; la Décision n'a ni volée ni tir de première |
| Passes 611 (409), dribbles 10,7 (13,7) | inchangés | Décision (relance) |

## 6. À valider par Raphaël

1. **Allumer K14 (recommandé), le repli K7, ou rester à G** : K14 corrige l'action 1 (R288) sans la hausse de tirs du lot 59 complet (+2,03 non distinguable contre +6,31). À vérifier à l'écran : le contrôle raté du corner, la perte du 7 en contre-attaque, la finition.
2. **Le porteur lent n'est corrigé par aucune combinaison de règles existantes** : accepter G/K14 en l'état, ou ouvrir une tâche Physique sur la première seconde après réception.
3. **R249 : oui ou non ?** Il rend les passes irréalistes de précision (9-10 % de non reçues pour 15,3 %) et fait tirer +4 ; écarté ici. (Le doc ne tranche pas entre défenseur parfait et défenseur réaliste.)
4. Valeurs sans source : aucune règle de K14 n'est sans source au sens des points L59-1 à L59-3 (réglages de R289, non retenue) ; les réglages propres à R286, R287 et R288 sont à relire dans les lots 58 et 59 du LISEZMOI.

## 7. Comment vérifier

1. `tr ',' '\n' < qualite/balayage/2026-12-23/candidate-ensemble-3.txt | wc -l` : 53 ; le repli : 52.
2. `python3 -I qualite/balayage/2026-12-23/tableau-ensemble-3.py qualite/balayage/2026-12-23/*.csv` : la ligne K14 finit par `| 7 | 4 | 6 |`, G par `| 10 | 4 | 4 |` ; aucune ligne DIVERGENCE.
3. Refaire K14 : `cd jeu && ./simu balayage --plan lots --lots "$(cat ../qualite/balayage/2026-12-23/candidate-ensemble-3.txt)" --graines 1-16 --nom controle-k14 --coeurs 4` (9 min) ; graine 1 : `4aca.4d75.32b2`.
4. Voir à l'écran : `cd jeu && L=$(cat ../qualite/balayage/2026-12-23/candidate-ensemble-3.txt); ./simu match --graine 1 --lots "$L"` puis `./simu rejouer --graine 1 --lots "$L"`. Attendu : corners avec moins de contrôles parfaits, moins de passes perdues en contre-attaque ; encore visible : porteur lent, trop de tirs.

## 8. Limites

16 graines (intervalles de ±2 tirs, ±0,8 but ; le compte « hors cible » varie de 2 à 3 colonnes entre configurations proches) ; journaux sur 4 graines ; pas d'écran ; R289 en combinaison avec R249 non jouée (R249 seul coûte déjà +4 tirs) ; K8 seul R287 : aucun effet chiffré ; R246 (K4) : interceptées 5,75 % de non reçues, tirs 28, écarté.
