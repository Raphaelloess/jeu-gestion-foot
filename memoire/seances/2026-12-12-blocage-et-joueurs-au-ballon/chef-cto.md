# chef-cto : relecture du blocage, des joueurs au ballon et des passes coupées (2026-12-12, lancé sur Opus)

1. Blocage : acceptée pour coder la règle. S43 reste à recaler, sans bloquer le code. La règle (usure sous R45, champ « pas où il a obtenu le ballon ») ne dépend pas des positions. S43 ne ressemble pas au pas 6 780 : B10 à 4,33 m de A4 (3,7 supposés), aligné sur A11 à 0,25 m de la ligne, pas sur A9 ; A9 à 29 m, hors de l'axe. L'écart réel e est inconnu ; si e > ~0,27, la sortie prend plus de 30 s et le critère échoue sur la graine 18. tech-moteur-ia écrit s43.json depuis la S43 de la spec (test de mécanisme), pas depuis le fichier des positions. La vraie preuve : la graine 18 rejouée.

2. Joueurs au ballon : (iii), les deux règles. (ii) est une correction de logique : par R58, le receveur touche le premier ; un point plus loin n'est jamais atteint ; s'il rate, la règle du ballon libre prend le relais. (ii) ne suffit pas seul : receveur visé sans point d'accès (passe trop forte), ou 3-4 points avant le receveur dans un milieu chargé. k garde le plafond. Critère « u du point < u du contact prévu du receveur », pas une comparaison en pas. À poser à Raphaël : k = 1 ou 2 (visible). (ii) : l'informer, pas le lui poser (dans le cas type, personne ne court ; B4, qui marque A10, le presse à la réception).

3. Passes coupées : (a) d'accord, 0,4 m (1,0 m = règle d'aujourd'hui, test de non-régression). (b) à design-tactique (règle de Décision, code par tech-moteur-ia) ; défaut : f saute de 0,743 à 0 entre 89° et 90°, forme continue demandée ; décidée au vu du compteur « passes touchées au départ ».

4. Ordre : chaîne de branches, rien en parallèle (fichiers communs : agents.json, NomsDesReglages.cs, empreintes-agents.json, Mesures/Catalogue.cs).

ÉTAPE 1 — design-technique, branche `etape-2-2-spec` créée depuis `etape-2-1e` :
« Reporte dans specs/moteur-de-match/01-etapes-1-2.md la proposition propositions/2026-12-12-joueurs-au-ballon.md, sujet 1 sous R57 et option (a) sous R58, avec ses réglages, ses tests et ses compteurs. Ajoute à R57 le filtre suivant : est candidat seulement l'adversaire dont le point d'accès a un u strictement inférieur à celui du contact prévu du partenaire visé ; si le visé n'a pas de point, pas de filtre. Recalcule la section 1 de joueurs_au_ballon.py avec ce filtre, pour k = 1 et k = 2. Laisse (b) à design-tactique. Pour S43, garde la situation telle quelle et ajoute dans calculs/defense.py une partie 10 qui calcule, sur positions-graine-18-pas-6780.txt, B10, l'écart e de A4 et le pas de sortie avec usure. Écris dans la spec le pas attendu à la graine 18 rejouée. Ne touche pas à jeu/. Le CEO lancera les deux programmes. »

ÉTAPE 2 — tech-moteur-ia, branche `etape-2-2-usure` créée depuis `etape-2-2-spec`, après le lancement des programmes par le CEO :
« Code l'usure de la temporisation (R45, précision sous R31, deux réglages, compteur "porteur bloqué" du lot). Écris s43.json et sa variante blocage-sans-usure depuis la S43 de la spec, et non depuis le fichier des positions. Vérifie que S40 ne change pas. Régénère les empreintes et liste celles qui changent. Lance ./simu match --graine 18 et rends la plus longue possession, à comparer à la partie 10 de defense.py. Lance chaque exemple affiché. Ne touche ni à R57 ni à R58. »

ÉTAPE 3 — tech-moteur-physique, branche `etape-2-2-ballon` créée depuis `etape-2-2-usure` :
« Commit 1 : les trois compteurs de la proposition (joueurs envoyés au ballon, tirs dans les 10 s après une coupe ratée, passes touchées au départ). Commit 2 : R57, avec k et le filtre "avant le receveur". Commit 3 : R58 avec controle.rayon_surpris. Avec k = 10, sans filtre et rayon_surpris = 1,0, l'empreinte doit être identique au commit 1 : écris ce test. Rends les compteurs du lot sur 1 300 matchs avant et après, ainsi que les tirs et les buts par match. Lance chaque exemple affiché. Ne touche pas à LePorteurDecide.cs. »

Puis la Qualité, sur `etape-2-2-ballon`. Rien sur main avant la fiche 2.2b de Raphaël.

À VALIDER PAR RAPHAËL ce soir : point 41 (3 s sans effet, puis 0,01 par seconde) ; un ou deux défenseurs sur une passe ; le joueur collé au passeur qui ne coupe plus que la passe dans ses jambes ; plus tard (b).
Signalé : R55 (tir contré) même défaut probable que R58 ; R76 « presser » colle le presseur au porteur (design-tactique).
