# chef-cto : relecture de la retouche de 2.1e (2026-12-12, lancé sur Opus)

Constat du CEO avant relecture : graine 18, A4 en temporisation en (−45,1 ; 7,25) du pas 6 774 à la fin de la période, B10 en coupe_ligne à 3,7 m, partenaires de A4 en placement.

**1. VERDICT : acceptée, à fusionner dans main après la fiche 2.2b de Raphaël.**
- Mes deux conditions sont tenues. Filet : 0 sur 1 300 matchs (~98 par match à la première version). Match 42 : 29 buts, 1,93 fois les 15 de main, sous la limite de 2. Lot : tirs 1,55 fois main.
- Le défaut d'estimation visé est corrigé et prouvé par course_sol.py. Ce qui reste vient d'une autre règle (point 2).
- La graine 18 ne bloque pas la fusion : le blocage vient de la Décision, et on ne sait le reproduire qu'avec 2.1e.
- Condition : aucun chiffre du lot ne sert aux cycles de 2.6 avant la correction du blocage (les matchs bloqués faussent les moyennes et baissent les tirs).

**2. Buts et tirs : la hausse qui reste vient d'une règle, pas des réglages.**
- Cause probable : 6 300 « attaque » au sol par match sur les interceptions, 9 défenseurs sur la même passe. R57 envoie au ballon tout adversaire qui a un point d'accès, et 2.1e en accepte beaucoup plus. Si la coupe échoue, le bloc a disparu : plus de tirs des deux côtés, moins de passes réussies.
- Non prouvé : il manque deux compteurs (joueurs envoyés au ballon par passe ; tirs dans les 10 s après une coupe ratée).
- Les cycles de 2.6 ne régleront pas ça : il faut une règle « au plus k joueurs par équipe au ballon, les plus rapides », par `design-technique`.
- Indicateur buts et tirs par match à ajouter au lot par `qualite-simulation` (sollicité par le CEO).

**3. La graine 18 : un point fixe.**
- Rien ne dépend du temps : l'état ne bouge pas, chaque désignation (R75, tous les 5 pas) refait les mêmes choix.
- B10 : couper vaut 0,20 + 2 × gain, presser à 3,7 m ≈ 0,226 + 0,15 × s ; couper l'emporte. Sa cible est atteinte, il ne bouge plus.
- A4 : ligne de passe fermée ; dans son camp la passe en retrait ne bat jamais la temporisation (S13) ; R45 sans usure. R31 n'y est pour rien ; R61 poursuit la temporisation.
- Partenaires en `placement` : leurs cibles ne dépendent que du ballon, immobile.

CONSIGNE pour design-technique :
« Blocage de la graine 18 (branche `etape-2-1e`, à fusionner) : du pas 6 774 à la fin de la première période, A4 temporise en (−45,1 ; 7,25). B10, désigné, reste en `coupe_ligne` à 3,7 m, et ses partenaires restent en `placement`. Sources : R31, R45, R61, R75, R76, S13, `memoire/seances/2026-12-12-etape-2-tache-2-1e/tech-moteur-physique-retouche-code.md`. Montre par le calcul (notes de R76 pour B10, notes de R32 pour A4) que l'état est un point fixe. Écris une règle qui en sort et qui dépend du temps : par exemple une usure de la note de temporisation avec les pas consécutifs passés à temporiser, ou une prime à presser quand le porteur est immobile depuis N pas. Dis laquelle, ses valeurs de départ et ses domaines. Ajoute une situation qui reproduit le blocage et un cas dans `calculs/defense.py`, et lance-les. Lance chaque exemple affiché. Rends aussi un critère de détection pour le lot (porteur qui tient le ballon plus de 30 s). »
Puis `tech-moteur-ia` : coder la règle, rendre le nombre d'événements des graines 8, 10 et 18 sur main et sur la branche.

**4. Durée du lot : mission à `tech-performance`, dès la fusion.**
« Mesure où va le temps du lot sur main après la fusion de 2.1e (38 min 45 s, contre 10 min 12 s avant). Les estimations de course de R57 sont suspectes : 22 joueurs, copies avec et sans freinage, sur chaque point. Accélère sans rien changer aux résultats : empreinte de la graine 42 `2de9.f32a.3305`, 987 tests verts. Cible : un lot de 1 300 matchs en 15 minutes au plus. Rends le profil avant et après, et lance chaque exemple affiché. »

**5. Ordre** : (1) fiche 2.2b de Raphaël, puis fusion de 2.1e ; (2) en même temps : spec du blocage, tech-performance, indicateur buts et tirs ; (3) code du blocage, puis les deux compteurs et « au plus k joueurs au ballon » (pas en même temps que tech-performance) ; (4) « un joueur envoyé au ballon ne couvre pas », avant 2.3a ; (5) 2.3a, 2.3b, 2.3c, 2.4, 2.5a, 2.5b, puis 2.6. Aucun cycle tant que des matchs bloqués restent dans le lot.
