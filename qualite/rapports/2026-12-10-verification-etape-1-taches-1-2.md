# Vérification : étape 1 du moteur, tâches 1.2a et 1.2b (commit 42ef5bd)

VERDICT : ACCEPTÉ pour le code et les pages ; la fiche de test est à corriger sur un point (« Défauts connus » incomplet). L'écart de S01 vient de la règle de freinage telle qu'écrite dans la spécification, pas du code : il retourne à la Conception.

## Ce que j'ai réellement fait
- Lancé : `./simu verifier` (489 sur 489, dernière ligne « RÉSULTAT : TOUS LES TESTS PASSENT (489 sur 489). »), `match --graine 42` (`2bc9.97be.63b1`), `lot --matchs 1000` (6 sur 6, anomalies 0), puis `immobile` (`c437.e914.5f26`), S01 (`f2d6.a76a.b020`), S02 (`2150.96ce.a1a0`), S03 (`e3fe.73ad.16b5`), chacune deux fois, `--graine 1 --sans-ouvrir` : toutes identiques aux valeurs annoncées. Aussi `s01-vitesse-90` (`2bf2.7e45.1bd7`) et `s01-cible-dehors` (`6be4.bdad.dfce`), qui sont celles du LISEZMOI.
- Lu les trois journaux (`sorties/situations/s0X-1.journal.jsonl`, repère centré : u = x + 20 en S01, + 30 en S02, + 52,5 en S03) et écrit trois petits programmes Python (dans /tmp, supprimés ensuite) qui rejouent les règles R7, R8 + freinage, R12, R13, R14 avec les valeurs de `agents.json`, puis comparent trame par trame.
- Pages ouvertes avec Playwright (chromium, sans option, requêtes http bloquées, rien d'installé) : S01, S02, S03, page du journal d'essai, page de la graine 42, et page de la graine 42 reconstruite à partir du commit 534fba9 (avant 1.2b) dans /tmp pour comparer au socle.
- Copie jetable /tmp/vcopie : `ballon.frottement` 1,5 changé en 1,6.
- Fiche de test suivie, étapes 1 à 8 (sauf GitHub Desktop). `./simu nettoyer` lancé en fin : « sorties/ vidé : 57.8 Mo libérés (19 fichiers) ». Copies supprimées.

## Constats

### Physique contre spécification (rejouée par mes programmes)
Mes recalculs reproduisent les journaux : S01 identique aux 81 positions (arrondi 2 décimales), S02 écart maximal 0,0025 m, S03 écart maximal 0,0045 m en position et 0,005 m en hauteur (arrondi du journal).

S01 (A7, attributs 50) :
- Vitesse maximale : 5 + 0,5 × 4 = 7 m/s. Journal : 7,0 m/s du pas 18 au pas 21 et plus. Conforme.
- Accélération : 4 × 0,1 = 0,4 m/s par pas. Journal : 0,4 ; 0,8 ; 1,2 … 6,8 ; 7,0 (pas 1 à 18). Conforme.
- Distance pour atteindre 7 m/s : la spécification dit « 7 m/s au pas 18, après 6,1 m ». Journal : 6,12 m au pas 17 (6,8 m/s) et 6,82 m au pas 18 (7,0 m/s). Le 6,1 est la distance au pas 17 ; la même règle, sommée à la main, donne 6,82 au pas 18. Écart de la spécification avec elle-même, pas du code.
- Freinage : la vitesse part de 4,4 m/s au pas 50, passe par 1,9 (pas 56), 0,3 (pas 60). Elle respecte racine(2 × 4 × distance) à chaque pas (mon recalcul de la règle avec ce plafond retombe sur les 81 positions ; sans ce plafond je trouve 20,7 m de maximum, donc le plafond est bien appliqué).
- Écart déclaré par le développeur, CONFIRMÉ : maximum 15,34 (u = 35,34) au pas 60, soit un dépassement de 0,34 m ; vitesse négative de −0,1 au pas 61 à −1,2 au pas 64 ; retour à 14,94 au pas 66-67 ; arrêt sur la cible (15,00 ; u = 35) au pas 69, immobile ensuite (pas 69 à 80). Il vient de la règle telle qu'écrite : mon programme, qui applique à la lettre « min(allure × vitesse max, distance / 0,1 s, racine(2 × accélération × distance)) » avec une vitesse qui ne change que de 0,4 m/s par pas, donne le même dépassement. Le code (`PhysiqueDuPas.cs` ligne 172) applique cette formule sans rien ajouter. Cause : le plafond racine(2·a·d) est celui d'un freinage continu ; en pas de 0,1 s avec une accélération bornée à 0,4 m/s par pas, il ne suffit pas.
- Durée annoncée : « 60 à 62 pas ». Journal : arrêt définitif au pas 69. Écart de 7 à 9 pas, même cause. Variante `vitesse` 90 : arrêt au pas 66 (« environ 4 pas plus tôt » : 3 en réalité), dépassement de 0,42 m. Variante cible hors terrain : arrêt à (40 ; 0) (u = 20 en repère centré, pas 59), conforme.
- Critère du plan 1.2a (« la position affichée s'arrête sur la cible et n'en repart pas ») : tenu, mais après un dépassement et un retour.

S02 :
- Spécification : perte de 0,15 m/s par pas, 80 pas, 48 m, arrêt en (53 ; 0) au pas 80. Journal : première avance 1,19 m (= 0,1 × (12 + 11,85) / 2), arrêt à 48,00 m en u = 53, premier pas immobile : 80. Conforme.

S03 (variante a) :
- Sommet : spécification 4,9 m en (45 ; 0). Journal : 4,91 m au pas 10 (u = 45,0). Conforme (4,905 arrondi).
- Premier impact : u = 60 au pas 20. Premier rebond : sommet 1,23 m au pas 25, retombée u = 69 au pas 30. Deuxième : sommet 0,29 m (échantillonné aux pas 32 et 33 ; le vrai sommet 0,306 tombe entre deux pas, donc la page n'affiche jamais 0,31), retombée u = 71,7 au pas 35. Il roule à 3,24 m/s et s'arrête à u = 75,2 (45,2 m du départ) au pas 56. Spécification : 1,23 puis 0,31 ; retombées 30, 39, 41,7 m ; arrêt 45,2 m. Conforme.
- Gravité 9,81, rebond 0,5, conservation 0,6, rebonds_max 2 : retrouvés par mon recalcul.

### Retouches demandées à la tâche 1.1
1. Exemple sans nom de situation : FAIT. « Il manque la graine » et « graine invalide » donnent `Exemple : ./simu situation s01 --graine 1`.
2. « Un objet entre accolades » : FAIT. Clé retirée dans la copie : « Clé manquante dans donnees/reglages/agents.json : « valeurs → ballon.gravite » / Attendu : la valeur de réglage … { "valeur": un nombre, "unite": "…", "mecanisme": "…" } ».
3. LISEZMOI ligne 84 : FAIT. L'ancienne phrase n'est plus à cette ligne ; ligne 126 : `Scénario inconnu : « essai »` et `Scénarios possibles pour le moteur agents : aucun.`, identique à la réponse réelle (sans mention de 1.4c dans la réponse).

### Pages (Playwright, hors réseau, aucune requête externe, aucune erreur ni avertissement de console sur les six pages)
- S01 : aucun ballon dessiné (un seul rond, le 7, cerclé de cyan) ; sous le terrain « Pastille désignée : Équipe A n° 7. Position affichée : (-15,00 ; 0,00) m. Motif : aucun. » ; en lecture réelle la position passe par −14,11 ; −11,79 ; −8,06 … 15,34 ; 14,94 ; 15,00. Bandeau « GARDIEN PROVISOIRE » présent.
- Trois positions affichées contre le journal : pas 18 : −8,18 / −8,18 ; pas 40 : 7,22 / 7,22 ; pas 60 : 15,34 / 15,34 ; pas 69 : 15,00 / 15,00. Identiques.
- S03 : « Ballon : … hauteur X m » varie : 0,93 (pas 1), 4,91 (pas 10), 0,00 (20), 1,23 (25), 0,29 (32), 0,00 ensuite ; en lecture réelle 3,68 ; 4,90 ; 3,59 ; 0,07 ; 1,22 ; 0,07 ; 0. Bandeau « GARDIEN PROVISOIRE » en orange-jaune (rgb 255,179,0), collé en haut sous la bande grise.
- S02 : page sans erreur.
- Page du journal d'essai (fabriquée par `verifier`, `sorties/essai-visionneuse/page-du-journal-d-essai.html`) : trois calques (Zones, Ligne défensive, Valeur du terrain, décochés au départ), lignes situation, ballon, jeu effectif, phase, « Ligne défensive … meneur », pastille « Position affichée (-10,00 ; 2,00) », événement ANOMALIE TECHNIQUE, tous visibles ; les lignes changent avec le pas (phase passe de relance à attaque placée au pas 30).
- Page de la graine 42 : bandeau « MOTEUR FACTICE : ce n'est pas encore du football », aucun calque, aucune ligne ajoutée. Comparée à la page du socle reconstruite : texte visible identique à quatre positions (pas 0, 500, 20000, 54000), positions des 22 pastilles identiques. Les fichiers HTML ne sont pas identiques à l'octet (357 lignes de différence : style, blocs cachés vides, pastilles cliquables) ; le journal, lui, est identique à l'octet.

### Les tests savent-ils échouer ?
Oui. Copie jetable, `ballon.frottement` 1,5 → 1,6 : l'empreinte de S02 passe de `2150.96ce.a1a0` à `34d3.3c16.f6e4` et `./simu verifier` rend « ÉCHEC. 5 test(s) sur 489 ne passent pas » (R12 S02, R12 dernier pas, R14 S03, R14 rebonds_max, R16). Le dépôt réel n'a pas été touché.

### Règles fixes
Monde fictif (Équipe A / Équipe B), pas de nom réel vu ; les journaux sortent du moteur ; la page ne calcule rien (elle lit le journal) ; rien du hors-périmètre repéré.

### Fiche de test, mot pour mot
Étapes 1 à 8 : chaque « Tu dois voir » est exact (empreintes, dernière ligne des tests, titre « Situation s01, graine 1 : … », rond 7 qui part vers la droite, ligne « Pastille désignée : Équipe A n° 7. Position affichée », hauteur jusqu'à 4,91 m, deux rebonds, bandeau, `sorties/ vidé :`), avec ces nuances : le bandeau est orange-jaune ; le dépassement est de 34 cm (« une trentaine » : exact).
Erreur de la fiche : « Défauts connus » ne cite que S03 (« Équipe A : 11 joueurs » alors que deux sont posés). Même défaut en S01 (11 joueurs annoncés, un seul posé, et « Ballon : rond blanc » alors qu'il n'y a pas de ballon) et en S02 (11 joueurs annoncés, aucun posé). Hors fiche : le LISEZMOI ligne 103 parle bien de l'absence de ballon en S01.

## À reprendre
1. Fiche de test, « Défauts connus » : ajouter S01 et S02 (voir ci-dessus). Fait par le CEO.
2. Conception (non bloquant pour 1.2a/1.2b) : la règle de freinage (R8, point 21) donne 34 cm de dépassement, un retour, un arrêt au pas 69 et non 60 à 62 ; S01 de la spécification doit annoncer ce que la règle donne (6,82 m au pas 18, arrêt au pas 69) ou la règle doit changer. À VALIDER PAR RAPHAËL.
3. Spécification S03 : le sommet du second rebond est annoncé 0,31 m ; aucun pas ne le montre (0,29 au mieux). Déjà dit dans le LISEZMOI ligne 104.

## Non vérifiable
Le Mac, Chrome sur Mac et GitHub Desktop (étapes « Fetch/Pull ») ; l'ouverture automatique du navigateur sans `--sans-ouvrir` ; l'avis de Raphaël sur le naturel de la course et des rebonds.
