# Progression, fatigue et blessures des joueurs

SOURCE : chapitres 3, 9, 10, 13 de `conception/version-independant/` ; `specs/modele-de-donnees.md` 4.1 (20 champs) ; `recherche/joueurs/01-progression-et-vieillissement.md` (repères R1 à R10, faits F1 à F15, manques S1 à S10 : cités « Rn/Fn/S1-A » pour la fiche 01) et `02-charge-forme-blessures.md` (faits en clair, manques cités « S1-B »…). Les règles de ce fichier sont numérotées P1, P2… (pas de choc avec les R du moteur).
CE QUE LE JOUEUR CHERCHE À FAIRE : faire progresser ses jeunes, garder ses vétérans utiles, régler la charge de la semaine pour éviter la blessure, et décider s'il fait rejouer un blessé trop tôt, sans jamais voir un chiffre.

Les valeurs sont des **valeurs de départ**, jamais des cibles : un chiffre anormal sert à chercher un défaut. « Sans source » = la Recherche n'a rien lu ; chaque cas renvoie à une ligne du tableau « à valider » (V1…). Le moteur de match n'est pas touché : la progression écrit les attributs, la fatigue et la forme ne servent qu'à fabriquer les attributs EFFECTIFS donnés au match (P27).

## 0. Cadre et ordre de calcul

P1. Trois pas : **jour** (séances, matchs, fatigue, tirage de blessure, compte des jours d'absence), **semaine** (dimanche soir : progression d'attributs, forme), **saison** (1er juillet : âge +1, aléa annuel, nouvelle saison). L'âge est un entier, change le 1er juillet.
P2. Ordre dans un jour : (a) charge du jour (séance ou match) ; (b) tirage de blessure pour chaque exposition (P33) ; (c) mise à jour de la fatigue (P24) ; (d) décompte des blessures (P40). Ordre dans la semaine, après le 7e jour : (e) progression (P15) ; (f) forme (P28). Ordre au 1er juillet : (g) aléa annuel (P11) ; (h) âge +1 ; (i) passage des jeunes (chapitre 13, hors cette spec).
P3. Les attributs sont stockés en **réels** de 0 à 100 ; le moteur lit l'entier arrondi (champ demandé). Tout calcul reste en réel ; bornes 0 à 100.
P4. **Interrupteurs** (fichier de réglages de progression, nouveau, un par bloc ; éteint = le bloc ne change rien) : `p_courbe_age`, `p_alea`, `p_maturite`, `p_entrainement`, `p_temps_de_jeu`, `p_fatigue`, `p_forme`, `p_blessures`, `p_recidive`, `p_retour_anticipe`, `p_operation` (éteint par défaut). Tout éteint = attributs figés, personne ne se blesse. Chaque valeur chiffrée ci-dessous est un réglage du fichier, pas une constante du code.

## 1. Loi de variation d'un attribut

**Familles** (pas de courbe par poste : R6 de la fiche 01 demande de laisser le poids des attributs physiques du rôle faire le travail).
- VIT : `vitesse`, `acceleration`, `detente`, `reflexes` (gardien).
- ENDU : `volume_de_course`.
- TECH : `passe`, `tir`, `controle`, `dribble`, `tacle`, `timing`, `jeu_au_pied`, `jeu_haut`.
- MENT : `vision`, `qualite_decision`, `sang_froid`, `anticipation`, `placement_defensif`, `placement_offensif`, `discipline`, `creativite`, `intelligence_tactique`.
- Hors loi : `taille` (fixe : aucune source de croissance après 16 ans, F13 ne couvre que 10 à 15 ans) ; `pied_faible` (P22) ; `pied` ; `gardien`.

P5. **Variation de base** `base(famille, âge_courbe)` en points par an, lue dans ce tableau (par tranche d'âge, valeur du joueur de rythme moyen) :

| Âge courbe | VIT | ENDU | TECH | MENT |
|---|---|---|---|---|
| 16-17 | +3,0 | +2,5 | +3,0 | +3,0 |
| 18-19 | +2,5 | +2,0 | +2,5 | +2,5 |
| 20-21 | +1,5 | +1,0 | +1,8 | +2,0 |
| 22-23 | +0,8 | +0,5 | +1,2 | +1,5 |
| 24-25 | +0,3 | 0 | +0,7 | +1,0 |
| 26-27 | 0 | 0 | +0,4 | +0,7 |
| 28-29 | -0,6 | -0,2 | +0,2 | +0,4 |
| 30-31 | -1,2 | -0,4 | 0 | +0,2 |
| 32-33 | -2,0 | -0,7 | 0 | 0 |
| 34-35 | -2,5 | -1,0 | -0,4 | -0,3 |
| 36 et + | -3,0 | -1,5 | -1,5 | -0,8 |

Sources : VIT monte jusqu'à 24-27, plateau court, baisse nette dès 28-30, accélérée après 32 (R1 ; F1, F2, F5). ENDU baisse bien plus lentement (R2 ; F1 stable, F2 -3 % à 31-41 ans contre -19 % de sprints). TECH : la passe ne baisse pas avant 30 ans, tient jusqu'à 30-35, déclin rapide vers 35 (R3 ; F4, F5). **Les ordres de grandeur en points par an sont sans source** (S9-A : aucun taux publié), seule la FORME des courbes est sourcée (V1). TECH pour tir, contrôle, dribble, tacle, timing, jeu_au_pied, jeu_haut : la courbe de la passe, faute de mieux (S2-A, V2). MENT : hausse puis plateau jusqu'au milieu de la trentaine, **hypothèse de travail sans source** (R4, S1-A, V3).
P6. **Âge courbe** = âge + `décalage_maturité` (P9) − `décalage_gardien` (P8), arrondi à l'entier inférieur, minimum 16.
P7. **Postes** : aucune courbe par poste. Un ailier décline plus tôt parce que ses rôles pèsent sur VIT, un central plus tard parce qu'ils pèsent sur les attributs MENT/TECH (R6 ; F8). La spec ne code rien de plus.
P8. **Gardien** (champ `gardien` = oui) : `décalage_gardien` = clamp(âge - 20, 0, 4) pour TOUS ses attributs, soit des courbes décalées de 4 ans à partir de 24 ans (R5 : 3 à 5 ans ; F7, F8 ; décalage exact sans source, S3-A, V4).
P9. **Maturité** (`p_maturite`) : champ `maturite` entier -2 (tardif) à +2 (précoce), en années d'avance. `décalage_maturité` = `maturite` × clamp((24 - âge) / 6, 0, 1) : plein jusqu'à 18 ans, nul à 24 ans. L'ampleur (± 2 ans) et la formule (24 - âge) / 6 sont **sans source** (V32). Effet voulu : le précoce, généré plus fort à 16 ans, lit tôt les petites tranches de la courbe et gagne moins ensuite ; le tardif, généré plus faible, lit les grosses tranches plus longtemps et **rattrape** (R7, R9 ; F9, F11, F12). Le plafond n'est pas lié à la maturité : un tardif n'est PAS garanti d'être meilleur (F12 trop petit pour servir de seuil). Le jeu ne le dit jamais au joueur.
P10. **Plafond caché** `plafond` (0 à 100) : frein sur les gains, `frein(a) = clamp((plafond - a) / 15, 0, 1)`. Un attribut déjà au-dessus du plafond (spécialité générée) ne gagne plus mais ne perd rien de plus que la courbe. Le frein ne s'applique pas aux baisses. Largeur de 15 points : sans source (V5).
P11. **Aléa annuel** (`p_alea`), au 1er juillet : tirer z ~ N(0,1) pour le joueur et ε_a ~ N(0,1) par attribut ; `bruit_a = alea_annuel × (0,6·z + 0,8·ε_a)`, tronqué à ±2,5 `alea_annuel` ; a ← a + bruit_a (si bruit_a > 0 il est multiplié par `frein(a)`). `alea_annuel` (écart-type en points) est fourni par la génération. Dispersion entre joueurs : sans source (S5-A, V6).
P12. **Vitesse de progression** `vitesse_progression` (0,5 à 1,5, fournie) multiplie les GAINS seulement.
P13. **Formule hebdomadaire** pour chaque attribut `a` de famille `f` (avec `b = base(f, âge_courbe)`) :
- si b ≥ 0 : `Δa = b / 52 × vitesse_progression × E_a × coef_pro × m_minutes × frein(a)`
- si b < 0 : `Δa = b / 52 × (1,3 - 0,3 × E_a)` (l'entraînement adoucit un peu le déclin, 0,91 à E = 1,3 ; sans source, V7)
`E_a` : P16. `coef_pro = 0,85 + 0,30 × professionnalisme / 100` (le chapitre 9 le demande ; effet chiffré sans source, S7-A, V8). `m_minutes` : P20.
P14. **Déclin** : pas d'effet du professionnalisme ni du coach sur le déclin au-delà de P13 (S7-A). Le joueur de 33 ans garde presque son volume mais perd en vitesse (R2) : c'est le tableau P5 qui le produit, pas une règle à part.

## 2. L'entraînement de la semaine

Chapitre 9 : un ou deux créneaux par jour, thème et intensité. Maximum 14 créneaux, une opposition interne par semaine au plus. **AJOUT (V36, absent du doc)** : un jour de match n'a aucun créneau, et la veille et le lendemain d'un match n'ont qu'un créneau, léger ou récupération (P17).

P15. **Charge d'un créneau** `UA = poids_thème × poids_intensité` ; thèmes : repos 0, récupération 0,3, technique 1,0, plan principal 1,0, plan de rechange 1,0, coups de pied arrêtés 0,6, opposition 1,3, physique 1,5 ; intensités : légère 0,6, normale 1,0, forte 1,4. Sans source (S6-A, S9-B ; V9).
P16. **Taux d'entraînement** par attribut : `E_a = clamp(Σ créneaux (poids(thème→a) × poids_intensité × coef_coach(thème)) / REF_g , 0,5 ; 1,3)`, `g` = groupe de `a`. Le plancher 0,5 dit qu'une moitié de la maturation ne dépend pas de la séance (sans source, V10). Poids thème→attribut :

| Thème | VIT, ENDU | TECH | MENT |
|---|---|---|---|
| physique | 1,0 | 0 | 0 |
| technique | 0 | 1,0 | 0 |
| plan principal, plan de rechange | 0 | 0 | 0,3 |
| coups de pied arrêtés | 0 | 0,3 (`passe`, `tir`, `timing` seulement) | 0 |
| opposition | 0,3 | 0,3 | 0,5 |
| récupération, repos | 0 | 0 | 0 |

`REF_g` = somme de la même formule pour la **semaine de référence**, calculée par le code, pas saisie, **avec `coef_coach` = 1,0 partout** (référence neutre : un bon coach donne E > 1, il ne change pas REF_g). Calendrier de la semaine de référence (1 match, tout en intensité normale) : samedi match ; dimanche récupération ; lundi physique + technique ; mardi physique + technique ; mercredi opposition ; jeudi plan principal ; vendredi repos. Elle donne E = 1. `coef_coach(thème)` : 0,9 à 1,1, fourni par le staff (spec staff), 1,0 par défaut (chapitre 9 : « dépend du coach » ; valeur sans source, V11).
P17. **Semaine à deux matchs** : mécanisme réel = la règle d'ajout de la section 2 (V36). Un jour de match n'a pas de créneau ; la veille et le lendemain d'un match n'ont qu'un créneau, léger ou récupération. Avec deux matchs dans la semaine, il reste donc au plus 6 créneaux dont 4 légers (au lieu de 7 à intensité normale), la somme de P16 baisse, E recule vers le plancher, et le temps pour du NOUVEAU est quasi nul (chapitre 9 : « presque rien pour apprendre du nouveau »). Le planning proposé qui dépasse ces limites est refusé à la saisie.
P18. **Travail individuel** (un axe par joueur, chapitre 9) : si l'axe est un attribut `a`, `E_a` reçoit +0,3 avant le plafond de 1,3 porté à 1,5 pour cet attribut (effet hebdomadaire sur E). Charge : +0,2 UA par semaine, répartis en parts égales dans le `charge_jour` de chaque jour de la semaine qui a au moins un créneau (la charge hebdomadaire est un total, la fatigue P24 se calcule par jour). Sans source (V12).
P19. **Présence du manager** (case par créneau, chapitre 9) : le terme de CE créneau dans la somme de P16 est multiplié par 1,05 pour tous les présents (pas le E global). Sans source (V13). Le coût en temps du manager est hors de cette spec.
P20. **Temps de jeu** (`p_temps_de_jeu`), seulement pour les gains et pour âge ≤ 23 : `part = minutes_52s / minutes de l'équipe`. `minutes de l'équipe` = 90 × nombre de matchs officiels de l'équipe de première sur 52 semaines glissantes (un joueur présent tout le temps a `part` = 1). `minutes_52s` est pondérée à l'écriture : chaque minute jouée entre pour 1 en équipe de première ou en prêt (comptée au club d'accueil), pour 0,5 en réserve (un seul champ suffit). `m_minutes` = 0,7 à part 0, 1,0 à 0,30, 1,15 à 0,60 et plus, linéaire entre. Pour âge ≥ 24, `m_minutes` = 1. Le chapitre 9 dit « les jeunes ont besoin de minutes » ; l'effet causal est sans source (S4-A, V14) ; la pondération 0,5 de la réserve et les seuils 0,30 / 0,60 sont **sans source** (V33). Repère de contexte seulement : un formé au club reçoit environ 15 % des minutes (R10, F15).
P21. **Ce que les thèmes tactiques font** : plan principal, plan de rechange, coups de pied arrêtés et opposition n'ont d'effet sur les attributs que par P16. Leur effet sur la compréhension d'un plan, la connaissance des rôles et la carte d'aisance relève du chapitre 3 et de la spec tactique : la ligne `aisance` des champs demandés l'attend. Axe « nouveau poste » : +1 point d'aisance dans la zone cible toutes les 6 semaines jusqu'à 70, sans source (V15). **Dans la spec** : l'opposition interne comme poids de charge et d'entraînement (P15, P16, P23). **Hors spec** : son déroulement (le chapitre 9 la fait « jouer par le moteur ») et la préparation spécifique d'un adversaire (chapitre 9) ; elles ne changent aucun attribut ici et relèvent de la spec tactique / match.
P22. **Pied faible** : n'augmente que par l'axe individuel « pied faible » : +2,0 par an × `frein` (plafond = `plafond`), jusqu'à 30 ans ; sinon inchangé. Sans source (V16).
P23. **Intensité et blessure** : le taux de blessure d'une séance est multiplié par 0,7 / 1,0 / 1,4 selon l'intensité, et par 1,5 pour l'opposition (sans source, V17).

## 3. Fatigue, forme, charge cumulée

État caché, jamais affiché ; le joueur n'en reçoit que des mots (section « Ce que le joueur voit »).

P24. **Fatigue aiguë** `fatigue` (0 à 100), chaque jour : `fatigue ← clamp(fatigue × (1 - r) + 7 × charge_jour, 0, 100)`, `r = (0,25 + 0,10 si la séance du jour est une récupération ou un repos) × (0,9 + 0,2 × professionnalisme/100)`. `charge_jour` = Σ UA des séances + match + part journalière de P18. L'effet du professionnalisme sur `r` est **sans source** (fiche 02, S3 : « aucune source » ; V30).
P25. **Charge d'un match** : `charge_match = 4,0 × minutes/90 × coef_style`, `coef_style = 1 + 0,15 × pressing + 0,10 × tempo + 0,05 × rotation`, valeurs 0 à 1 lues dans la tactique (noms de la spec tactique, non renommés). Le chapitre 10 le demande ; chiffres sans source (S4-B, V18).
P26. **Fatigue de fond** `fatigue_fond` (0 à 100), chaque jour : `fatigue_fond ← clamp(fatigue_fond × (1 - 0,03 - 0,02 si repos ou récupération) + 0,9 × charge_jour, 0, 100)` : la « fatigue cumulée » du chapitre 9, lente à monter et à descendre. **Fatigue effective** `Fe = min(100, fatigue + 0,5 × fatigue_fond)`. Semaine de référence (calendrier de P16) : calcul à la main en régime permanent, `fatigue` ≈ 27 en fin de vendredi et `fatigue_fond` ≈ 44, soit Fe ≈ 50 la veille du match (repère, pas une cible : la valeur dépend du calendrier ; le test du critère 2 la relit). Sans source (S9-B : aucune étude de pronostic de charge ; V19).
P27. **Attributs effectifs du match** (seul pont vers le moteur, un pré-traitement de l'entrée du match) : `x_F = clamp((Fe - 40)/60, 0, 1)` ; VIT, ENDU : × (1 - 0,12 × x_F) ; `sang_froid`, `qualite_decision` : × (1 - 0,05 × x_F) ; puis tous les attributs des familles VIT, ENDU, TECH et MENT × (1 + forme/200) (donc ni `taille`, ni `pied`, ni `pied_faible`, ni `gardien`, ni `numero`) ; chaque résultat est borné à 0 à 100 ; puis, si retour anticipé (P41), × (1 - 0,2 × (1 - f)) pour VIT. Aucune source (V20). Le moteur ne change pas, ce sont les valeurs d'entrée qui changent.
P28. **Forme** (`p_forme`) `forme` (-10 à +10), chaque semaine : `rythme = min(1, minutes des 28 derniers jours / 360)` ; `forme ← clamp(0,8 × forme + 0,2 × 4 × (rythme - 0,5) + N(0 ; 1,0), -10, +10)`. La variation de forme d'un match à l'autre n'a aucune source (S1-B) ; l'effet maximal est de ±5 % sur tous les attributs (V21). La forme ne dépend d'AUCUN résultat de match : le moteur reste la cause.
P29. **Charge cumulée et densité** : seuls effets sourcés : si le dernier match date de 4 jours ou moins, risque de blessure musculaire × 1,3 (P34 ; ischio × 1,28 et quadriceps × 1,8 dans une étude chacune, échantillons faibles ; fiche 02, point 6). **Types muscle** = ischio-jambiers (structurel et fonctionnel), quadriceps, mollet, aine adducteurs, aine non précisée ; la contusion de cuisse n'en est pas (choix de la spec, V37).
P30. **Fatigue et blessure** : voir P34 (`m_fatigue`).
P31. **Récupération et hygiène de vie** : le professionnalisme joue sur `r` (P24) et sur la durée (P36), pas sur le risque.

## 4. Blessures

P32. **Risque par exposition**, pas par saison : base 26 blessures avec arrêt par 1 000 h de match, 3,5 par 1 000 h d'entraînement (rapport 7,4 ; fiche 02 : 24 à 36 et 3 à 4, rapport 7 à 9). Une séance dure 1,5 h (**sans source**, V29) ; un match, 1,5 h × minutes/90. Seules les blessures avec arrêt sont tirées.
P33. **Tirage** (par joueur et par exposition, `p_blessures`) : `p_total = p_base × Σ_T s_T × M_T`, puis on tire dans [0,1] ; si blessé, le type est tiré avec les poids `s_T × M_T`. `p_base` = 26 × 1,5/1000 × minutes/90 en match, `3,5 × 1,5/1000 × P23` en séance. `s_T` = part du catalogue (somme 100 %).
P34. **Multiplicateur** `M_T = fragilite × m_fatigue × m_densité_T × m_âge_T × m_récidive_T × m_retour_T`.
- `fragilite` : 0,6 à 1,6, fournie (chapitre 3).
- `m_fatigue = 1 + 0,4 × x_F` (jusqu'à × 1,4) ; sans source (V19).
- `m_densité_T` = 1,3 pour les types muscle (P29) si le dernier match date de 4 jours ou moins (P29), sinon 1.
- `m_âge_T` = `min(2,0 ; 1,10^(âge-25))` pour ischio-jambiers et mollet si âge > 25 ; 1 sinon. Aucun malus d'âge général (fiche 02, point 7 ; la source donne × 1,40 à 1,78 par an, preuve faible, retenu volontairement modeste, V22).
- `m_récidive_T` : P37. `m_retour_T` : P41.
P35. **Catalogue** : 24 lignes = les 19 lignes du tableau de la fiche 02 + 5 lignes ajoutées par la spec (Quadriceps, Mollet, Autre léger, Autre moyen, Autre grave). **Écart avec le chapitre 10 (« une trentaine de blessures »)** : 24 au lieu d'une trentaine, à valider (V23). Médiane en jours ; `s` en % ; ✱ = valeur absente de la fiche ou sans source, V23 (toutes les valeurs des 5 lignes ajoutées sont à lire comme ✱). Min et max sont des choix de conception encadrés par les médianes lues (fiche 02, point 3) ; croisé : repère 100 à 300 jours, rarement plus.

| Blessure | s | médiane | min | max | k récid. | + jours si récid. |
|---|---|---|---|---|---|---|
| Ligament croisé antérieur | 0,9 | 205 | 120 | 320 | 1,5 | +10 ✱ |
| Ménisque externe | 1,5 ✱ | 36 | 15 | 120 | 2 ✱ | +5 ✱ |
| Cartilage du genou | 1,0 ✱ | 22 | 9 | 90 | 2 ✱ | +5 ✱ |
| Ligament latéral interne du genou | 3,8 | 16 | 6 | 55 | 2 ✱ | +3 ✱ |
| Ischio-jambiers, structurel | 12,0 ✱ (fiche : 13,8 ou 11,9, à vérifier, S7-B) | 13 | 6 | 60 | 3 | +3,5 |
| Ischio-jambiers, fonctionnel | 6,0 ✱ | 6 | 2 | 20 | 3 | +3,5 |
| Quadriceps | 4,0 ✱ | 13 | 6 | 55 | 2 ✱ | +3 |
| Mollet | 4,0 ✱ | 13 | 6 | 55 | 2,5 (rapport de risque 2,83) | +3 |
| Aine, adducteurs | 8,8 | 8 | 3 | 30 | 3 | +5,7 |
| Aine, douleur non précisée | 4,0 ✱ | 5 | 2 | 25 | 3 | +5,7 |
| Cheville, ligament externe | 6,3 | 8 | 3 | 35 | 1 (pas de lien) | +3 ✱ |
| Cheville, ligament interne | 1,5 ✱ | 7 | 3 | 30 | 1 | +3 ✱ |
| Cheville, capsule ou synovite | 2,0 ✱ | 5 | 2 | 15 | 3 (synovite 38,3 %) | +3 ✱ |
| Cheville, contusion | 2,0 ✱ | 4 | 2 | 14 | 1 | 0 |
| Syndesmose isolée | 0,5 ✱ | 34 ✱ (la fiche ne donne que la moyenne 39) | 14 | 100 | 1 ✱ | +5 ✱ |
| Contusion de cuisse | 3,3 | 4 | 2 | 15 | 1 | 0 |
| Commotion | 1,2 | 5 | 3 | 30 | 1 ✱ | +3 ✱ |
| Tendon d'Achille | 2,0 ✱ | 10 ✱ | 3 | 60 | 3 (38,4 %) | +10,6 |
| Synovite du genou | 2,0 ✱ | 8 ✱ | 3 | 30 | 3 (48,0 %) | +3 ✱ |
| Tendinopathie rotulienne | 2,0 ✱ | 12 ✱ | 4 | 80 | 3 (33,3 %) | +4 ✱ |
| Bas du dos | 3,0 ✱ | 7 ✱ | 3 | 40 | 2 (18,8 %) | +3 ✱ |
| Autre léger | 16,0 ✱ | 5 ✱ | 2 | 10 | 1 | 0 |
| Autre moyen | 11,2 ✱ | 16 ✱ | 8 | 40 | 1 | +3 ✱ |
| Autre grave | 1,0 ✱ | 45 ✱ | 29 | 150 | 1 | +5 ✱ |

**Gravité** (le chapitre 10 donne une gravité à chaque blessure ; ajout de la colonne sous forme de liste). Règle : légère = médiane ≤ 7 jours ; moyenne = 8 à 28 jours ; grave = plus de 28 jours (seuil de 28 jours : fiche 02, point 2 ; seuil de 7 jours : sans source, V23).
- Graves (3,9 %) : ligament croisé antérieur, ménisque externe, syndesmose isolée, autre grave.
- Légères (39,0 %) : ischio fonctionnel, aine non précisée, cheville ligament interne, cheville capsule ou synovite, cheville contusion, contusion de cuisse, commotion, bas du dos, autre léger.
- Moyennes (57,1 %) : toutes les autres lignes.

Contrôle : somme des `s` = 100 ; graves (> 28 jours) autour de 2 à 5 % (fiche 02, point 2) : 3,9 % par construction.
P36. **Durée vraie** `D` (fixée au tirage, cachée) : `D = médiane × exp(0,8 × z) × (1,05 - 0,10 × professionnalisme/100)`, z ~ N(0,1) tronqué à ±2, puis bornée à [min ; max], arrondie au jour. Le facteur du professionnalisme est **sans source** (fiche 02, S3 ; V30). σ = 0,8 pris sur l'écart interquartile des ischios, 7 à 22 jours pour une médiane de 13 (fiche 02). Récidive : `D` + « + jours » du tableau.
P37. **Récidive** (`p_recidive`) : après un retour (guérison complète OU anticipée), le joueur entre dans une **fenêtre de 60 jours** (69 % des récidives d'ischio tombent dans les 2 mois) ; `m_récidive_T = 1 + (k_T - 1) × (1 - jours depuis le retour / 60)` pour le type qu'il vient de soigner, 1 sinon. Les 12 mois d'antécédents ne portent AUCUN autre malus (simplification, V24).
P38. **Contrôle de plausibilité** (signal, pas cible) : sur 20 saisons simulées, la part de récidives doit rester entre 8 et 15 % (fiche 02 : 10 à 13 %). Hors de cette plage, on cherche le défaut dans P34 à P37.
P39. **Diagnostic** : à l'annonce, le soigneur (niveau `n`, 0 à 100, donné par le staff) fixe une fois pour toutes `E = D × exp(ε)`, `ε ~ N(0 ; 0,45 - 0,30 × n/100)`, et annonce la fourchette `[E × (1 - w) ; E × (1 + w)]`, `w = 0,8 - 0,6 × n/100`, minimum 1 jour, arrondie à la semaine. Un meilleur soigneur donne une fourchette plus étroite et un peu moins souvent juste : calcul des formules, `D` tombe dans la fourchette environ 90 % du temps aux niveaux 0 et 50, environ 82 % au niveau 100 (à confirmer par le test du critère 5). La fiche 02 (point 4) propose ± 50 à 100 % de la médiane pour un soigneur moyen ; ici `w` est un pourcentage de `E` (pas de la médiane) et vaut 0,5 au niveau 50, la borne basse de la fiche. Sans source sur le niveau du soigneur (S5-B, V25).
P40. **Décompte** : chaque jour, `jours_restants - 1` ; le joueur rejoue quand `jours_restants = 0`. Pendant l'absence, il compte comme exposition nulle ; l'entraînement donne E = 0,5 (plancher) sur ses attributs, plus une perte de rythme par P28.
P41. **Retour anticipé** (`p_retour_anticipe`) : possible dès `f = jours écoulés / D ≥ 0,5`. Le joueur est alors « sous-guéri » jusqu'à `D`. Effets, tous sans source (S2-B, V26) : `m_retour_T = 1 + 8 × (1 - f)` pour le type blessé (× 5 à f = 0,5, × 1,8 à f = 0,9), malus VIT de P27, et une récidive tirée alors dure `D` restant + « + jours » × 1,5. Fait sourcé : une récidive est plus longue et fréquente juste après le retour.
P42. **Mots du risque de retour anticipé** (signés par le soigneur) : le soigneur ne connaît que `E` (tiré une seule fois en P39, aucun nouveau tirage) ; il calcule `f' = jours écoulés / E` et dit : f' ≥ 0,9 « risque faible » ; 0,75 à 0,9 « risque net » ; moins de 0,75 « risque élevé ». Le mot ne révèle donc pas `D` : il se trompe comme l'annonce P39. Seuils 0,9 / 0,75 **sans source** (V31).
P43. **Choix opération ou repos** (`p_operation`, éteint par défaut) : pour les blessures graves (P35) qui ont un diagnostic précis et ne sont pas le croisé : ménisque externe, syndesmose isolée. Le joueur choisit : opération = tableau tel quel ; repos = `D` × 0,7 et `k_T` × 2 (rechute plus probable). Croisé : opération seule. Cartilage du genou (22 j) et tendinopathie rotulienne (12 j), non graves, sortent de ce choix (cohérence avec le chapitre 10 : à valider, V27). Aucune source (V27).
P44. **Blessure grave et attributs** : aucun effet direct d'une longue absence sur les attributs au-delà de P40 (sans source ; l'âge et le croisé : les plus de 30 ans reviennent plus vite, les moins de 25 retrouvent mieux leur temps de jeu, PMC8873562, non chiffré, V28).
P45. **Le moral** de la longue absence (chapitre 10) est hors mission : le contrat expose `blessure.jours_restants` pour la spec du vestiaire.

## Données et champs demandés au contrat joueur (`specs/monde/00-contrat-joueur.md`)

Aucun attribut ajouté ni renommé : les attributs du modèle 4.1 et les noms réservés du chapitre 3 sont lus tels quels. Seules des variables d'état sont ajoutées (liste sous le tableau).

| Champ | Type | Plage | Rôle |
|---|---|---|---|
| attributs numériques de familles VIT, ENDU, TECH, MENT (modèle 4.1 et noms réservés du chapitre 3) ; hors `numero`, `gardien`, `taille`, `pied`, `pied_faible` | réel | 0 à 100 | P3 : stockés en réel, arrondi pour le moteur (changement par rapport au modèle 4.1 : entiers ; V40) |
| `age` | entier | 15 à 42 | P1 |
| `plafond` | réel | 40 à 100 | P10 (caché) |
| `vitesse_progression` | réel | 0,5 à 1,5 | P12 |
| `alea_annuel` | réel | 0,3 à 2,0 | P11 |
| `fragilite` | réel | 0,6 à 1,6 | P34 |
| `maturite` | entier | -2 à +2 | P9 |
| `professionnalisme` | entier | 0 à 100 | P13, P24, P36 (trait du chapitre 3) |
| `fatigue`, `fatigue_fond` | réel | 0 à 100 | P24, P26 |
| `forme` | réel | -10 à +10 | P28 |
| `minutes_52s`, `minutes_28j` | entier | 0 à 5 000 / 0 à 700 | P20, P28 |
| `axe_individuel` | texte ou vide | nom d'attribut, `pied_faible`, ou zone | P18, P22 |
| `aisance` | 15 réels | 0 à 100 | P21 (carte du chapitre 3, quinze zones) |
| `blessure` | objet ou vide | `type`, `D`, `E`, `jours_restants`, `f_retour` (0 à 1) | P36 à P42 |
| `historique_blessures` | liste | `type`, `date_retour`, `grave` (oui/non) | P37 |

**Variables ajoutées par cette spec** (le chapitre 3 ne donne qu'une « fatigue » et une « forme ») : `fatigue_fond`, `minutes_52s`, `minutes_28j`, `historique_blessures`, `axe_individuel`, `f_retour` ; `Fe` est dérivée (calculée, non stockée). `derniere_blessure_grave` (« souvenir », chapitre 3) est retirée du contrat : aucune règle de cette spec ne la lit ; elle se déduit de `historique_blessures` (`grave` = oui) si la spec du vestiaire en a besoin.

Tout est caché. Niveau du soigneur `n` et `coef_coach` viennent de la spec du staff.

## Ce que le joueur voit

- **Fatigue** : l'adjoint dit « frais », « correct », « fatigué », « à bout » selon `Fe` (< 40, 40 à 60, 60 à 80, > 80), avec une marge d'erreur (N(0 ; 5) ajouté) ; il prévient quand une semaine prévue vise un état « à bout » à 3 jours de match. Pas de barre.
- **Progression** : une fois par saison, l'entraîneur adjoint résume par famille : « progresse nettement », « progresse », « stable », « décline », d'après la moyenne des variations de l'année des attributs de la famille, en points, + N(0 ; 0,5) : « progresse nettement » à +1,5 ou plus ; « progresse » de +0,5 à +1,5 ; « stable » de -0,5 à +0,5 ; « décline » sous -0,5 (seuils sans source, V38) ; aucun nombre affiché.
- **Blessure** : le soigneur annonce un type en mots et une fourchette en semaines (P39) ; pour un retour anticipé, un des trois mots de P42. Il ne dit jamais `D`.
- **Jeunes** : jamais de maturité ni de plafond affichés (chapitre 13, fourchettes très larges).

## Ce que font les clubs adverses

Mêmes P1 à P43 pour tous les joueurs du monde. L'ordinateur applique un planning type (semaine de référence, ou 3 créneaux physiques/techniques allégés à deux matchs), lit le même diagnostic fourchette de SON soigneur, ne tente un retour anticipé que si `f'` de P42 (jours écoulés / `E` de son soigneur) vaut au moins 0,85, et ne fait jamais l'axe individuel. Il ne connaît ni `D`, ni `plafond`, ni `Fe` : il reçoit les mêmes mots.

## Trois exemples chiffrés

1. **Courant.** Ailier de 21 ans, `vitesse` 70, `plafond` 82, `vitesse_progression` 1,1, professionnalisme 60, part de minutes 0,45, semaine de référence (E = 1), maturité 0. Base VIT à 21 ans : +1,5. `coef_pro = 0,85 + 0,18 = 1,03`, `m_minutes = 1,0 + 0,15 × 0,15/0,30 = 1,075`, `frein = (82 - 70)/15 = 0,8`. Gain hebdomadaire : 1,5/52 × 1,1 × 1 × 1,03 × 1,075 × 0,8 = 0,028, soit environ +1,5 sur l'année. L'adjoint dit « progresse ».
2. **Limite.** Gardien de 33 ans : `décalage_gardien` = 4, âge courbe 29, `reflexes` (VIT) : -0,6 par an contre -2,0 pour un joueur de champ de 33 ans ; `jeu_haut` (TECH) : +0,2. S'il a un attribut au-dessus de son plafond, le gain est 0 et rien n'est retiré (P10).
3. **Le joueur se trompe.** Un joueur avec une déchirure d'ischio structurelle : `D` = 21 jours. Soigneur de niveau 50 : ε = -0,45, `E` = 13,4, `w` = 0,5, fourchette [6,7 ; 20,1] jours, annoncée « 1 à 3 semaines ». Le manager le rappelle à 14 jours (`f` réel = 0,67, mais le soigneur ne connaît que `E` : `f'` = 14 / 13,4 = 1,04, il dit « risque faible »). Risque d'ischio par match : base 3,9 % × 12 % = 0,47 % ; `M` = 1 (fragilité) × 1 (fatigue) × 3,67 (retour : 1 + 8 × 0,33) × 3 (récidive à jour 0) = 11 ; `p_total = 3,9 % × (1 + 0,12 × 10) = 8,6 %`, dont 60 % pour l'ischio, soit 5,2 % au lieu de 0,47 %. Il se blesse au 3e match et dure `D` restant + 3,5 × 1,5 jours. Il aurait dû attendre le jour 21.

## Cas limites

- Attribut à 0 ou 100 : bornes (P3). Plafond < attribut : P10.
- Âge < 16 : âge courbe minimum 16 ; âge > 36 : dernière ligne du tableau.
- Pas de minute jouée (réserve nulle) : `part` = 0, `m_minutes` = 0,7.
- Semaine sans séance : E = 0,5 (plancher) ; fatigue baisse de `r` par jour.
- Plusieurs blessures simultanées : impossible, un joueur blessé n'a pas d'exposition (P40). La blessure d'un type qui n'existe pas dans le catalogue : refusée au chargement.
- `professionnalisme` ou `fragilite` absents : valeurs 50 et 1,0, (à signaler dans l'en-tête du journal, comme les attributs par défaut du modèle 4.1).
- Joueur à 4 jours du match précédent à l'âge 34 : ischio × 1,3 × min(2 ; 1,1^9 = 2,36) = 2,0 × 1,3 = 2,6.

## Critères d'acceptation

1. Sur 1 000 joueurs de 16 ans sur 20 saisons, tout éteint sauf `p_courbe_age` : la moyenne des VIT monte jusque vers 25 ans puis baisse, et la TECH tient jusqu'à 33 ans (lire le tableau de moyennes par âge, sortie de contrôle).
2. Semaine de référence (calendrier de P16) : `Fe` la veille du match proche de 50 (repère du calcul à la main de P26, mot « correct » de l'adjoint) ; deux matchs par semaine (P17) : la moyenne de E baisse ; Raphaël lit la sortie, il ne règle rien. Un écart marqué sert à chercher un défaut, pas à retoucher une constante.
3. Un tardif (`maturite` = -2) généré à 16 ans plus faible que le précoce : l'écart moyen se réduit entre 16 et 22 ans à `plafond` égal, sans que le tardif doive toujours dépasser le précoce (chapitre 13 : « pas toujours »).
4. Sur 20 saisons : 39 % de blessures légères, 57 % moyennes, 3,9 % graves (par construction du catalogue P35) ; récidives entre 8 et 15 % (P38). Le nombre de blessures par joueur et par saison est seulement relevé (sans source, V34) : aucune cible.
5. Sur 10 000 blessures simulées avec soigneurs 0, 50, 100 : la durée vraie tombe dans la fourchette annoncée environ 90 % du temps aux niveaux 0 et 50 et environ 82 % au niveau 100 (calcul de P39) ; la largeur diminue avec le niveau.
6. Un test « tout éteint » rend des joueurs identiques avant/après 10 saisons.
7. Un retour anticipé à `f` = 0,6 se blesse nettement plus que le retour complet (sortie de contrôle).

## Hors périmètre

Recrutement et fourchettes de scouting (chapitre 11) ; moral et vestiaire (chapitre 14) ; passage des jeunes, tri, prêts et sélection d'âge relatif (chapitre 13, spec formation) ; coach et soigneur (spec staff) ; apprentissage de plan et connaissance des rôles (spec tactique) ; préparation spécifique d'un adversaire et déroulement joué de l'opposition interne (spec tactique / match) ; code ; moteur de match.

## À valider (valeurs sans source, tableau)

| N° | Valeur | Départ | Pourquoi sans source |
|---|---|---|---|
| V1 | Points par an du tableau P5 | tableau | S9-A : seule la forme est sourcée |
| V2 | TECH hors passe suit la passe | idem passe | S2-A |
| V3 | Courbe MENT | hausse puis plateau | S1-A, aucune source adulte |
| V4 | Décalage du gardien | 4 ans | S3-A (3 à 5 lus) |
| V5-V6 | Largeur du plafond ; dispersion de l'aléa | 15 pts ; 0,6/0,8 | S5-A |
| V7-V8 | Entraînement sur le déclin ; effet du professionnalisme | 0,3 ; 0,85 à 1,15 | S6-A, S7-A |
| V9-V13 | Poids thème, intensité, plancher 0,5, coach, individuel, présence | P15-P19 | S6-A |
| V14 | Effet des minutes pour âge ≤ 23 | 0,7 / 1,0 / 1,15 | S4-A |
| V15-V17 | Aisance, pied faible, coûts d'intensité | P21-P23 | rien lu |
| V18-V21 | Style, fatigue, malus d'attributs, forme | P24-P28 | S4-B, S9-B, S1-B |
| V22-V28 | Âge, catalogue ✱ (V23 : valeurs ✱, 24 lignes contre « une trentaine », seuil léger 7 j), récidive 60 jours, diagnostic, retour anticipé, opération, croisé et âge | P34-P44 | S2-B, S5-B, S6-B |
| V29 | Séance de 1,5 h (P32) | 1,5 h | aucune source |
| V30 | Professionnalisme sur `r` (P24, P31) et sur la durée (P36) | ± 10 % / 0,95 à 1,05 | fiche 02, S3 : « aucune source » |
| V31 | Seuils des mots de retour anticipé (P42) | 0,9 / 0,75 | aucune source |
| V32 | Maturité : ± 2 ans et formule (24 - âge) / 6 (P9) | idem | aucune source |
| V33 | Réserve comptée 0,5 ; seuils de part 0,30 / 0,60 ; définition des minutes de l'équipe (P20) | idem | aucune source |
| V34 | Nombre de blessures par joueur et par saison (« 2 à 3 ») | relevé seulement | fiche 02 : « sans source » |
| V35 | Calendrier de la semaine de référence et Fe ≈ 50 (P16, P26) | calcul à la main | choix de la spec |
| V36 | AJOUT : pas de créneau un jour de match, un seul créneau léger la veille et le lendemain (P17) | idem | absent du doc (« un ou deux créneaux par jour ») |
| V37 | « Types muscle » (P29) | 5 types | choix de la spec |
| V38 | Seuils des mots de progression (« nettement » ≥ +1,5, etc.) | idem | aucune source |
| V40 | Attributs stockés en réels | réels | le modèle 4.1 dit entiers |

## Choix de jeu pour Raphaël

1. **Poids de l'entraînement sur la progression.** (a) Faible : la séance change le gain annuel de -50 % à +30 % par rapport à la semaine de référence (E de 0,5 à 1,3), le reste vient de l'âge, du plafond et du talent (retenu dans cette spec). (b) Fort : un bon planning change presque tout. Recommandation : (a), car aucune source ne mesure l'effet de l'entraînement des pros (S6-A) ; le doc dit « effets calculés », pas « décisifs ».
2. **Retour anticipé.** (a) Libre, avec le risque en mots (retenu). (b) Interdit avant la fin de la fourchette. (c) Libre mais le soigneur peut refuser si « risque élevé ». Recommandation : (a), le chapitre 10 en fait « le dilemme » ; (c) si les premiers essais montrent trop de blessés répétés.
3. **Les joueurs de plus de 30 ans.** Aucune étude sur le mental adulte. (a) Le mental continue de monter jusqu'à 30 ans puis tient jusqu'à 35, ce qui rend les vétérans précieux (retenu). (b) Le mental suit la même courbe que le physique. Recommandation : (a), parce que le physique baisse et que la passe tient (R3) ; le mental adulte reste une hypothèse sans source (V3).
4. **Opération ou repos.** (a) Désactivé : tout le monde suit le catalogue. (b) Activé pour les 2 blessures graves au diagnostic précis (ménisque externe, syndesmose), gain de 30 % de durée contre une rechute plus probable. Recommandation : (b) plus tard, après un premier essai, car la source n'existe pas (V27) ; le chapitre 10 le prévoit.
5. **Ce que l'adjoint dit de la progression.** (a) Un résumé annuel par famille, bruité (retenu). (b) Un message à chaque semaine de forte variation. Recommandation : (a) : (b) pourrait faire deviner les attributs réels.

## À VALIDER PAR RAPHAËL (le doc ne tranche pas)

1. `volume_de_course` : le chapitre 3 le range parmi les attributs mentaux ; la spec le met en famille ENDU, donc physique (appuyé par R2). Option proposée : ENDU, et corriger le chapitre 3.
2. Thèmes d'entraînement : le chapitre 9 dit « une douzaine », il en liste 8 ; la spec en code 8. Option : 8, ajouter les autres plus tard.
3. Attributs stockés en réels (P3, V40), le modèle 4.1 les dit entiers ; le moteur lit l'arrondi. Option : réels, sinon une progression de 0,03 par semaine ne pourrait pas exister.
4. `fatigue_fond` (P26) : le chapitre 3 ne connaît qu'une « fatigue » ; le chapitre 9 parle de « fatigue cumulée ». Option : deux états (aiguë et de fond), Fe dérivée.
5. Catalogue de 24 blessures contre « une trentaine » (chapitre 10) ; seuil léger / moyen à 7 jours (V23).
6. Créneaux : règle d'ajout V36 (aucun un jour de match, un seul la veille et le lendemain) ; absente du doc.
7. P43 : choix opération ou repos limité aux blessures graves (ménisque, syndesmose) ; éteint par défaut.
