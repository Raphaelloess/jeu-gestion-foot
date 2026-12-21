# Équipe Qualité

Dirigée par `chef-bon-sens`. Tout ce que ses agents ont dit, mot pour mot, séance après séance. Ce fichier est fabriqué à partir de `memoire/seances/` : on ne le modifie pas à la main.

## 2026-12-10 : course et regles du placement

### qualite-verificateur

VERDICT : ACCEPTÉ, avec trois retouches de texte (rien dans le moteur).

Refait : `./simu verifier` 504 sur 504 ; graine 42 `2bc9.97be.63b1` ; lot 1000, 6 sur 6 ; `immobile`, S02, S03 inchangés ; S01 `3c74.2552.d38d`, `s01-vitesse-90` `db38.5ca2.5910`, `s01-cible-dehors` `1b13.40f1.d240`, chacune identique deux fois. `course.py` : « aucun écart ».

Écarts chiffrés (81 trames comparées, journaux contre `course.py`) : position 0,005 m au plus (l'arrondi du journal) pour S01 et vitesse 90 ; vitesse lue sur deux trames 0,084 m/s (S01) et 0,071 (vitesse 90), sous la tolérance de 0,1. Le journal n'écrit pas la vitesse. S01 posé au pas 55, vitesse 90 au pas 51, aucun dépassement.

Code : `PhysiqueDuPas.cs` suit R7 et R8 dans le même ordre (limites, vitesse voulue, changement de vitesse, position, R9). Les trois réglages sont lus par `Demander`, refusés si absurdes, avec unité et mécanisme. 174 des 186 réglages restent non lus, comme annoncé.

Tests : `part_freinage` à 1,0 change S01 (`0cff.66c9.4100`) et fait échouer 12 tests sur 504. Les deux tests manquants existent (`R8_NeDepasseJamaisLaCibleNEnRepartPas`, `R8_S01_PasParPasCommeCoursePy`). Limite : le test des repères ne couvre que 37 pas sur 80 ; vitesse 90 n'est pas comparée pas à pas.

Page : S01 « Équipe A : 1 joueur, ronds bleus. Équipe B : aucun joueur. » sans ballon, aucune erreur ; graine 42 inchangée.

Erreurs de la fiche et du texte : (1) l'avertissement de `course.py` dit encore « jamais lancé » ; (2) l'unité de `part_freinage` dit « entre 0 et 1 » pour 1,5 ; (3) la fiche ne dit pas que la page de S01 montre encore les listes 1 à 11 des deux équipes. Fiche de test : tout exact (étape 1 de GitHub Desktop non faite, ouverture de page non faite).

## 2026-12-10 : etape 1 tache 1 1

### qualite-verificateur

VERDICT : ACCEPTÉ, trois retouches mineures.

FAIT : tout relancé. verifier 439/439 ; match 42 = 2bc9.97be.63b1 ; lot 6/6 (anomalies 0) ; immobile graine 1 deux fois = c437.e914.5f26. Graines 2 et 99 : même empreinte, l'en-tête change (graine) mais pas l'empreinte. Cohérent : rien n'est tiré (limite : les trois flux ne sont pas exercés). Page (Playwright, hors réseau) : bandeau gris, 11 ronds + 11 carrés + ballon, aucune erreur, immobile après lecture. Les 22 positions du journal = photo sans ballon (2, 3), B en rotation : 0 écart. base-442.json contre la spécification, par programme (440 positions, 528 curseurs, consignes, non-lus) : 0 écart. Altérations en copie /tmp : clé retirée (23 échecs), joueur déplacé (8 échecs, empreinte d161.76d3.1c40), curseur changé (2 échecs). Match.Agents : rien de tiré puis habillé ; anomalie_technique émise, comptée par le lot. Erreurs en français, code 1, sans trace.

ÉCARTS :
- « Il manque la graine » et « graine invalide » : exemple « ./simu situation --graine 42 », sans nom de situation.
- Clé manquante dans agents.json : « Attendu : un objet entre accolades », inexact.
- LISEZMOI ligne 84 : réponse décrite (« pas de scénario, tâche 1.4c ») différente de la réelle (« Scénario inconnu : essai… aucun »).

NON VÉRIFIABLE : Mac, Safari, Windows ; rendu à l'œil. Non testés par l'auteur : geste forcé, « forcé puis figé », cible imposée.

Copie supprimée, sorties/ nettoyé. Rapport : qualite/rapports/2026-12-10-verification-etape-1-tache-1-1.md

## 2026-12-10 : etape 1 tache 1 3

### qualite-verificateur

VERDICT : ACCEPTÉ, avec réserves de forme. Rapport complet : qualite/rapports/2026-12-10-verification-etape-1-tache-1-3.md

FAIT : 542/542 ; graine 42, lot (6/6), immobile, S01, S02, S03 inchangés ; 15 situations rejouées deux fois, empreintes égales au tableau. Placement recalculé depuis base-442.json : conforme (écart max 0,005 m).

ÉCARTS CHIFFRÉS : S08 +3,68 m confirmé (74,19 par R21, spec : 65 + 0,7 × 7,875 = 70,51 au lieu de 13,125) ; l'erreur vient de l'exemple de la spécification, pas de la règle ni du code. Retard physique : dépassement de L de 0,30 m max pendant 7 pas (0,7 s), aussi pour A6 et A9 (non dit nulle part). Variantes : une valeur chacune. Décision : n'écrit aucune position (seule la mise en place du pas 0 le fait, prévue par la spec). Tests : hauteur 5→4 donne 2 rouges, allure_base 0,7→0,5 donne 4 rouges. Pages sans erreur, positions affichées = journal.

ERREURS DE LA FICHE : étapes 5 et 8, la pastille est déjà désignée : cliquer la désélectionne. « Double anneau » peu visible ; anneau bleu du 3 non mentionné. Défaut S08 : aussi les milieux 6 et 9 ; « devant / derrière la ligne » incohérent.

NON VÉRIFIABLE : Mac, Safari, jugement à l'œil ; phase relance et hystérésis (aucune situation) ; ouvertures de R27 (absentes du journal) ; autres pages non ouvertes.

FICHIERS : qualite/rapports/2026-12-10-verification-etape-1-tache-1-3.md ; ce fichier. Aucun commit.

## 2026-12-10 : etape 1 tache 1 4a

### qualite-verificateur

VERDICT : ACCEPTÉ avec réserves. Détail : `qualite/rapports/2026-12-10-verification-etape-1-tache-1-4a.md`.

Relancé : 599/599 ; graine 42 `2bc9.97be.63b1` ; lot 6/6 ; 27 situations, deux fois, toutes les empreintes conformes (S24, s25-passe, S26 identiques aux graines 1, 2, 7).

Écarts chiffrés : aucun. Passes recalculées en 0,1 s : journal à 0,004 m. S22 : départ 14,283 m/s, contact u = 61,26 (calcul continu 61,20) pour « 61,3 ». S23 : 24,454 m/s, p = 0,63. S24 : sortie pas 7, remise pas 71 = 6,4 s pour « 7 s environ » (écart expliqué, déclaré). Course de B6 conforme à R8.

Probabilités (200 graines, Wilson 95 %) : s03-b 166, 0,830 [0,772 ; 0,876], annoncé 0,83 ; S22 136, 0,680 [0,612 ; 0,741], annoncé 0,70 ; S23 122, 0,610 [0,541 ; 0,675], annoncé 0,63. S23 « 78 ratés sur 200 » : bruit (74 attendus, écart-type 6,8). Graines 1 à 20 : 3 ratés (p = 3 %), mais 21 à 200 : 42 %.

Moteur : la Physique ne reçoit que `physique` et `arbitre`, jamais `decision` ; l'issue est écrite après le tirage du contrôle.

Tests : cinq réglages changés dans /tmp ; empreintes qui bougent, 1 à 15 tests rouges.

Pages S22 et S24 : aucune erreur ; horloge de jeu effectif figée du pas 7 au pas 71.

Fiche de test : tous les « Tu dois voir » sont exacts. Lisibilité : à l'étape 6 l'horloge reste à 00:00 avant et pendant l'arrêt, donc figée plutôt qu'arrêtée ; étape 3, la ligne `passe` précède `controle` ; `s22.json` dit « vers 11,5 m » (réel 11,26).

À trancher (déclarés, confirmés) : R5 non branché (pas de seconde période) ; pas de `phase_arretee` pendant le ballon mort ; fin de situation non fermée comme une période.

Non vérifiable : Mac ; ouverture automatique du navigateur ; R60 passeur, R62 signalements ; avis de Raphaël. Copie /tmp supprimée, `./simu nettoyer` fait.

## 2026-12-10 : etape 1 tache 1 4b

### qualite-verificateur

VERDICT : ACCEPTÉ, trois réserves mineures. Rapport complet : `qualite/rapports/2026-12-10-verification-etape-1-tache-1-4b.md` (scripts dans `qualite/rapports/2026-12-10-verification-1-4b-scripts/`).

RELANCÉ : 711 sur 711 ; graine 42 `2bc9.97be.63b1` ; lot 6 sur 6 ; 36 situations deux fois, 36 empreintes conformes au tableau, 27 anciennes inchangées ; `tir.py` « aucun écart ».

VALEURS (programmes à moi) : S42, quatre `franchit` exacts ; portée 2,6262 pour écart 2,66 : but ; S27 portée 1,2765 ; contre de S17 au pas 2 (2,506 m de vol, 0,138 m de haut), rebond à 3 m du 4 sur 12 graines.

PROBABILITÉS S16 (200 graines, IC 95 %) : arrêts 77 dans [59 ; 86] ; buts 54 contre [54,8 ; 81,1], 0,8 sous la borne (2,1 écarts types, p global 0,10) ; non cadrés 69 dans [47 ; 72]. Les intervalles du développeur sont à 3 écarts types, pas 95 %. Biais confirmé sur 1 à 25 000 (z1 -0,0140, z2 +0,0145, non cadré 30,65 %) mais absent ailleurs : fluctuation, pas défaut démontré.

MOTEUR : issues produites par la physique, tirages dans `physique` seulement. S28 : `controle` avant `passe` conforme à S22 et S28 ; l'ordre d'écriture n'est écrit nulle part. À VALIDER PAR RAPHAËL.

TESTS : 3 réglages changés en copie : 10, 6 et 14 tests rouges, empreintes changées.

PAGES : s42, S17, S27 sans erreur, lignes tir et but présentes.

FICHE : étape 6 « repart vers le tireur » approximative (graines 4 et 11 s'en éloignent) ; numéro 10 de l'étape 7 exact.

NON VÉRIFIABLE : ouverture automatique du navigateur, vol vu à l'œil, Safari, Mac. Copie supprimée, `./simu nettoyer` lancé.

## 2026-12-10 : etape 1 tache 1 4c1

### qualite-verificateur

VERDICT : ACCEPTÉ, avec deux retouches de texte. Rapport complet : `qualite/rapports/2026-12-11-verification-etape-1-tache-1-4c1.md`.

TESTS : 788 sur 788 ; graine 42 `2bc9.97be.63b1` ; lot 6 sur 6. 55 situations jouées deux fois, identiques ; 54 empreintes du tableau et 57 empreintes (graines 42, 43, 2026) retrouvées, 0 écart.

NOTES RECALCULÉES (programme à moi, depuis la spécification) : S11 0,1238 / 0,1002 / 0,0948 / 0,0838 ; S13 cran 1 passe 0,0118 contre temporisation 0,0253, cran 5 passe 0,0344 : les choix du journal suivent.

PROBABILITÉS (200 graines, Wilson 95 %) : S12 qualité 10 : 61 vers A11, 0,305 [0,245 ; 0,372], annoncé 0,31. s14-longue : latéraux 94, 0,47 [0,402 ; 0,539], axiaux 106, annoncé 100 % latéral : écart confirmé. Explication vérifiée dans le journal (7 et 8 en `demarquage`, notes −0,0141 contre −0,0158). s14-courte : 90 vers le 3, 110 vers le 4.

PORTEUR : un seul point de tirage (flux `decision`, par le porteur, 2 par option) ; la Décision ne rend que des gestes et des cibles. Conforme.

TESTS QUI ÉCHOUENT : `decision.poids_risque` 2,0 : 15 rouges, `s14-courte`, `s14-longue`, `s27` changent d'empreinte ; `risque_passe` 1 à 5 dans la variante : 4 rouges, `s13-risque-1` change.

PAGES : s41, s24, s14-courte sans erreur ; `phase_arretee` visible sur s24.

FICHE : tous les « Tu dois voir » exacts (s41 vers le 10 ; s27 engagement 5,0 s ; s13-risque-1 le 7 garde ; s14-courte vers le 3 ; s08 ligne jamais dépassée, −0,70 m au plus près). Aucune erreur de fiche.

ERREURS À REPRENDRE : `jeu/LISEZMOI.md` l. 131 dit « un demi-mètre, (7,00 ; -8,00) » : réel 1 m, `(6,50 ; -8,00)`. Intervalle S12 du rapport développeur [0,241 ; 0,369] : Wilson donne [0,245 ; 0,372].

NON VÉRIFIABLE : Mac et Safari, 16 pages sur 19, jugement à l'œil, match complet.

## 2026-12-10 : etape 1 taches 1 0

### qualite-verificateur

VERDICT : ACCEPTÉ, avec trois remarques mineures.

FAIT : tout relancé. verifier 370/370 ; graines 42, 7, 43 : empreintes attendues ; lot 1000 : 6 verts sur 6, seuils c67e.842e.f72c, tableau identique au LISEZMOI. agents.json : 183 valeurs, comparées par programme à la spécification (aucun écart de nom ni de valeur) ; dix relues à la main, unités conformes. nettoyer (copie /tmp) : ne vide que sorties/, liens symboliques retirés sans toucher leurs cibles. Valeur faussée dans loi-normale.json et valeur retirée d'agents.json : tests rouges. Messages (moteur inconnu ou non construit, situation) : français, exemple, code 1, sans trace. Aucun vrai nom dans donnees/.

ÉCARTS :
- `situation immobile` propose en exemple la commande qui vient d'échouer.
- Le test des 183 valeurs affiche un message brut (« Values differ »), sans consigne.
- Le nom réservé lève une InvalidOperationException non capturée par Application.cs : « ERREUR IMPRÉVUE » avec trace si un jour la commande l'atteint.

NON VÉRIFIÉ : départ refusé et nom réservé (inatteignables en commande, non déclenchés) ; avertissement 2 Go ; Mac et Windows ; intégrité de tests/references/ (pas de git, seulement via tests verts) ; unités des 173 autres valeurs.

FICHIERS : qualite/rapports/2026-12-10-verification-etape-1-taches-1-0.md. Copie /tmp supprimée, sorties/ vidé. Aucun commit.

## 2026-12-10 : etape 1 taches 1 2

### qualite-verificateur

VERDICT : ACCEPTÉ (code et pages) ; fiche de test à corriger sur un point. Rapport complet : qualite/rapports/2026-12-10-verification-etape-1-taches-1-2.md. Aucun commit.

Relancé : 489/489, graine 42 = 2bc9.97be.63b1, lot 6/6, immobile, S01, S02, S03 : empreintes annoncées, identiques deux fois.

Physique (mes programmes rejouent les règles : S01 identique aux 81 positions, S02 écart max 0,003 m, S03 0,005 m) :
- S01 : vitesse max 7,0 m/s, accélération 0,4 par pas : conformes. Écart du développeur CONFIRMÉ : maximum 15,34 (cible 15,00), soit 34 cm de dépassement au pas 60, vitesse −1,2 au pas 64, arrêt au pas 69 (spécification : 60 à 62). 7 m/s au pas 18 après 6,82 m : la spécification dit 6,1, qui est la distance au pas 17. Cause : la règle de freinage telle qu'écrite (le plafond racine(2·a·d) ne suffit pas en pas de 0,1 s), pas le code, qui l'applique à la lettre.
- S02 : arrêt à 48,00 m, pas 80 : conforme.
- S03 : sommet 4,91 m, rebonds 1,23 puis 0,29 m (spécification 0,31, tombe entre deux pas), arrêt à 45,2 m : conformes.

Retouches 1.1 : les trois faites.

Pages (Playwright, hors réseau, zéro erreur de console) : S01 sans ballon, position affichée bouge (−8,18 / 7,22 / 15,34 / 15,00 = journal) ; S03 hauteur 0,93 → 4,91 → 0,00 → 1,23, bandeau présent ; page d'essai complète ; page 42 : texte et positions identiques au socle, HTML non identique à l'octet.

Tests : frottement 1,6 en copie : S02 devient 34d3.3c16.f6e4, 5 tests rougissent.

Erreurs de la fiche de test : « Défauts connus » ne cite que S03 pour « 11 joueurs » ; S01 (un seul posé, « Ballon : rond blanc » sans ballon) et S02 (aucun posé) l'ont aussi. Le bandeau est orange-jaune. Le reste est exact mot pour mot.

À VALIDER PAR RAPHAËL : garder la règle de freinage (dépassement, arrêt au pas 69) ou la changer.

Non vérifiable : Mac, GitHub Desktop, ouverture automatique du navigateur, avis sur le naturel.

## 2026-12-10 : plan technique 0 4

### qualite-verificateur

VERDICT : ACCEPTÉ, trois réserves mineures. Rapport complet : qualite/rapports/2026-12-10-verification-plan-technique-0-4.md.

Constaté :
- Critère 1 : tous les points de la liste « 4. Plan 0.4 » ont leur phrase (empreinte hors en-tête, sens dans `debut_de_periode`, poids/plafond/ménage, Noyau, graine 2^53 − 1, codes de sortie, 22 choix, coût du lot). Aucun manquant.
- Critère 2 : demandes 1 à 17 toutes traitées (tableau l. 831+). Contrôlées dans `jeu/` : n° 1 (`Evenement.Equipe`, `Lignes.cs` l. 128), n° 6 (flux nommés, `Hasard.cs`), n° 5 (`LectureStricte.Brut`, null permis) : conformes.
- Critères 4 et 5 : rien contre les règles fixes, aucun vrai nom, aucune vérité affichée.
- Critère 6 : trois points, court.
- Chiffres relancés : journal 51 605 922 octets, 55 540 lignes, 54 001 trames, page 7 437 664 octets, 266 sur 266, graine 42 = 2bc9.97be.63b1, lot 6 sur 6. Tous exacts. `jeu/sorties/` vidé.

Écarts :
1. « Ordre de construction », tâches 1.4a et 1.4b : « Raphaël lance » porte `<nom>`, pas la commande exacte.
2. Tâche 1.5a : aucune commande pour Raphaël (il lit un fichier), non dit clairement.
3. Tableau des demandes, n° 17 : « Sans objet », ni accepté, ni refusé, ni reporté.

Non vérifiable : estimations 1 800 octets par trame et 60 à 110 Mo ; tableau du lot comparé ligne à ligne au LISEZMOI ; valeurs des situations S01 à S42 ; le commit (pas de git ici).

## 2026-12-10 : que construire en premier

### Le Head of Common Sense (`chef-bon-sens`)

### Tour 1 : position, sans voir les autres

POSITION : B réduit : prototype du moteur d'abord (étapes 1 et 2), avec afficheur à pastilles et banc de mesure. Boucle de saison ensuite.

POURQUOI :
1. C'est la seule inconnue qui peut faire tomber le projet. Ce prototype teste les deux hypothèses non vérifiées. A n'en teste qu'une.
2. A construit sur du provisoire : selon le chapitre 7, le calcul rapide vient d'une table calibrée sur le moteur complet. Sans moteur, c'est une formule inventée, à refaire.
3. C divise l'attention du seul vérificateur. Le goulot est Raphaël, pas le code.

RISQUE PRINCIPAL : le premier piège du doc. On s'enlise, rien de jouable, et « crédible » reste une impression.

CONDITIONS :
- Raphaël lance deux commandes : un match rejoué en pastilles ; 1 000 matchs avec un tableau vert ou rouge.
- Mesures limitées à ce que les étapes 1 et 2 produisent : réussite des passes, tirs, possession, duels. Pas les buts : le gardien n'arrive qu'à l'étape 7.
- Fourchettes fixées par la Recherche football avant le premier code.
- Critère d'arrêt : la convergence, par cycles « Raphaël constate, Claude corrige ». Deux cycles de suite sans test vert supplémentaire, ou des corrections qui cassent autant qu'elles réparent : plan de repli. Plafond : huit cycles (hypothèse à valider).

CE QUI ME FERAIT CHANGER D'AVIS : Raphaël, avec une fiche de dix points, n'arrive pas à juger dix matchs en pastilles en une séance. Alors le moteur à agents n'est pas vérifiable par lui : A, avec le plan de repli.

CONFIANCE : moyenne

### Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- CTO, Production, Moneymaker, Vision, Game Director, Supporter : vous mesurez buts ou scores. Le gardien arrive à l'étape 7. Faux d'avance.
- Game Director, Vision, Avocat du diable : « vérités applicables », « une au plus », « huit sur trente ». La liste des trente n'existe pas ; le doc en cite trois.
- Moneymaker, CMO : 25 €, 200 ventes, match montrable. Inventé. Deux étapes sur sept ne se montrent pas.
- Production : trois tours au total, sans base.

CE QUE JE CONCÈDE :
- Avocat du diable : B mêle deux hypothèses, et réussir les étapes 1 et 2 ne garantit pas le pressing.
- CMO : son test par paires, le seul test à l'œil décidable.
- Recherche : sous cinq indicateurs mesurables, le prototype est injugeable.
- Mon plafond de huit cycles : sans base.

POSITION FINALE : B maintenu, modifié par l'Avocat du diable : le socle se valide seul d'abord, ce qui isole la méthode ; le critère d'arrêt reste armé à chaque étape, jusqu'à la septième.

VOTE : B.
- Avant tout code : fiche de tests chiffrés décidables aux étapes 1 et 2, sans buts. Moins de cinq tests : A.
- Raphaël lance : le socle seul ; un match en pastilles ; 1 000 matchs, tableau vert ou rouge ; dix paires à l'aveugle, réglage nommé 8 fois.
- Arrêt : trois cycles consécutifs sans battre le record de tests verts, repli. Trois et non deux : le repli est quasi irréversible.

Hors format : vérifié dans le chapitre 7 : le gardien est à l'étape 7 de l'ordre de construction ; la section Validation annonce « une trentaine » de vérités tactiques mais n'en écrit que trois. Aucun autre chapitre du doc ne les liste. Tous les seuils de mon vote (cinq tests, 8 paires sur 10, trois cycles) sont des propositions, pas des faits du doc : à valider par Raphaël.

## 2026-12-10 : socle

### chef-bon-sens

### 1. CONSIGNE pour `qualite-verificateur`

```
Vérifie le socle (jeu/, commit 8f147d8) contre les huit critères de
memoire/missions/2026-12-10-socle.md. Tu constates, tu ne corriges pas. Relance tout, ne crois
aucun rapport. Toute modification se fait dans une copie, /tmp/socle ; le dépôt ne reçoit que ton
rapport. Vide jeu/sorties/ après usage. Garde-fou qui refuse : ne contourne pas, écris « non lancé ».
C1. ./simu verifier : 256 sur 256 ; retrouve les trois tests exigés. Puis fausse une empreinte de
    tests/references/ : échec attendu, test nommé, code de sortie non nul.
C2. match --graine 42 deux fois (2bc9.97be.63b1), puis 43 (autre).
C3. rejouer --graine 42 --sans-ouvrir, deux fois : « OUI ». Ouvre la page avec Playwright, hors
    réseau : bandeau, 11 ronds, 11 carrés, ballon ; Lecture déplace, Pause fige, vitesse ; aucune
    erreur, aucun « http ». Change une position dans le journal copié, refabrique : la page suit.
C4. lot --matchs 1000 ; ballon.hauteur_max 2→3 : ESSAI-6 seule passe ROUGE ; un seuil changé
    change le verdict.
C5. Lis Match.Contrat, Match.Factice : une porte, aucune règle de la spécification. Moteur avant
    résultat : aucun score ni issue tiré d'abord puis habillé ; Mesures ne lit que le journal.
C6. Trois affichages du rapport tech-outils comparés aux tiens.
C7. PackageReference de tous les .csproj ; la version figée accepte-t-elle 10.0.405 ?
C8. Les cinq erreurs : français, quoi faire, code non nul, aucune trace brute.
Noms : aucun club, joueur, compétition réels dans jeu/.
Rapport : qualite/rapports/2026-12-10-verification-socle.md ; par critère : commande, affichage,
CONSTATÉ, ÉCART ou NON VÉRIFIABLE. Mac, Safari, Windows : non vérifiables ici.
```

### 2. CONSIGNE pour `qualite-testeur`

```
Écris qualite/fiches-de-test/2026-12-10-socle.md, pour Raphaël, sur son Mac, sans coder. Lis
d'abord le rapport du vérificateur : n'annonce que ce qu'il a constaté. Une action par étape, puis
« Tu dois voir », mot pour mot, puis « Si autre chose ».
0. Récupérer le projet : partie 4 du guide operations/guides/01-installer-le-necessaire.md.
   Terminal : partie 5, puis cd jeu.
1. ./simu verifier → RÉSULTAT : TOUS LES TESTS PASSENT (256 sur 256).
2. ./simu match --graine 42 → Empreinte : 2bc9.97be.63b1
3. ./simu rejouer --graine 42 → Identique au journal enregistré : OUI ; la page : les six points
   du LISEZMOI.
4. ./simu lot --matchs 1000 → le tableau du LISEZMOI, 6 verts sur 6.
Préviens : première fois lente, internet pour l'étape 1, « permission denied » → sh simu.
Si autre chose : ne rien réparer, copier tout l'affichage, noter l'étape, donner au CEO. Une
empreinte différente n'est pas une erreur de sa part : c'est le renseignement attendu.
Fin : une case par étape, et trois notes : macOS, numéro du kit, durée du lot.
```

### 3. Les trois risques à regarder en premier

1. **Empreintes différentes entre le Mac et Linux.** Tout le rejeu à l'identique en dépend. Seul Raphaël peut le dire.
2. **Raphaël bloqué avant la première ligne.** Kit 10.0.405 refusé, `./simu` non exécutable, ou page de 7,4 Mo jamais ouverte dans Safari. Le garde-fou du board dit alors de corriger la chaîne, pas le moteur.
3. **Des tests qui ne savent pas échouer.** 256 verts ne prouvent rien tant qu'on n'a pas vu un rouge provoqué, d'où l'essai de casse en C1 et C4.

### qualite-testeur

### Ce que j'ai réellement fait

Machine : Linux, 4 cœurs, kit .NET 10.0.115. Je n'ai modifié aucun fichier du dépôt hors `qualite/` et ce rapport.

| Étape de la fiche | Ce que j'ai lancé | Ce que j'ai vu |
|---|---|---|
| 1 | `./simu verifier`, dans le dépôt puis dans une copie neuve (sans programme préparé) | Dans la copie neuve : la ligne `Préparation…`, puis `RÉSULTAT : TOUS LES TESTS PASSENT (266 sur 266).`, 23 secondes. Dans le dépôt : 14 secondes |
| 2 | `./simu match --graine 42` | Sept lignes, `Empreinte : 2bc9.97be.63b1` |
| 3 | `./simu rejouer --graine 42 --sans-ouvrir`, deux fois | `Identique au journal enregistré : OUI`, même empreinte, page de 7,4 Mo |
| 4 à 9 | La page ouverte dans Chrome sans fenêtre, pilotée par un petit script jetable | Bandeau, 11 ronds, 11 carrés, ballon, 1537 événements ; Lecture : pas 0 à pas 30 en 3 secondes ; Pause : figé ; ×64 : 3 min 16 de match en 3 secondes ; barre au milieu : `45:00` ; clic sur la dixième ligne : `00:36`, pas 367, ligne jaune, cercle rouge (vu sur capture d'écran) ; aucune erreur |
| 10 | `./simu lot --matchs 1000` | Le tableau du LISEZMOI au caractère près, `6 verts sur 6.`, `CORRECT`, 1 min 18 s |
| 11 à 13 | Dans une copie (`/tmp/socle-testeur`), `"valeur": 2,` devient `"valeur": 3,` sous `ballon.hauteur_max`, puis le lot | Quatre lignes changent, et seulement elles (comparaison des deux affichages) : celles de la fiche et du LISEZMOI retouché |
| 14 et 15 | Valeur remise à 2 dans la copie, puis le lot | Affichage identique au premier, hors la durée ; `bbc6.3e4f.e830` |

### Ce que je n'ai pas pu suivre

- L'étape 0 (parties 4 et 5 du guide) : GitHub Desktop, le Finder, le Terminal du Mac.
- L'ouverture automatique de la page : la ligne `Ouverture dans le navigateur…` est lue dans `src/Commande/Commandes/CommandeRejouer.cs`, pas vue à l'écran.
- Safari : la page n'a été vue que dans Chrome.
- L'étape 11, `open -e donnees/factice/reglages.json`, et TextEdit : propres au Mac. J'ai choisi cette commande pour tenir « une action par étape » ; le chemin par le Finder du LISEZMOI est donné en secours.
- Le premier téléchargement de la bibliothèque de tests : elle était déjà sur la machine.

### Ce qui s'écarte de la consigne, et pourquoi

- La consigne numérote de 0 à 4. La fiche garde 0, 1 et 2 ; l'étape 3 de la consigne devient 3 (le Terminal) et 4 à 9 (la page, une action par étape) ; l'étape 4 de la consigne devient 10. Raison : le skill demande une action par étape et pas plus de dix étapes par test.
- Les notes de fin sont six au lieu de trois : s'ajoutent le navigateur (demande du CEO), `sh simu` et l'ouverture automatique.

### Signalé, hors de ma spécialité

- `jeu/sorties/` vidé à la fin (`lots`, `matchs`, `verifier`). Restent deux copies de travail hors dépôt, `/tmp/socle-testeur` et `/tmp/socle-testeur-neuf` : un garde-fou a refusé une de mes commandes de suppression (chemin non résolu), je ne l'ai pas contournée et je n'ai pas supprimé ces copies.
- Le guide, à son étape 45, ne cite pas `jeu` dans la liste attendue (il a été écrit avant le socle). La fiche l'ajoute à l'étape 0b. À voir par `ops-poste`.
- `git status` : `jeu/LISEZMOI.md` modifié et non enregistré (la retouche du CEO), plus les fichiers de la Qualité non suivis.

### qualite-verificateur

Mission : `memoire/missions/2026-12-10-socle.md`. Consigne : `chef-bon-sens.md`, section 1. Rapport rendu, recopié mot pour mot.

VERDICT : CONFORME sous Linux (kit 10.0.115, commit 02eb5b1), avec une retouche de texte. Mac : non vérifiable ici. Tout a été relancé ; rien corrigé.

CRITÈRES
- C1 CONSTATÉ : 266 sur 266, code 0 ; les trois tests exigés existent ; référence faussée : 1 échec nommé (graine 42), code 1.
- C2 CONSTATÉ : graine 42 deux fois `2bc9.97be.63b1` ; graine 43 `174b.5453.2b8d`.
- C3 CONSTATÉ : « OUI » deux fois. Pages 42 et 7 ouvertes hors réseau : bandeau, 11 ronds, 11 carrés, ballon ; Lecture déplace, Pause fige, ×64 accélère ; 0 erreur, 0 « http ». 184 positions comparées au journal : écart nul. Position modifiée : la page suit, et `rejouer` dit « NON », code 1.
- C4 CONSTATÉ : 6 verts ; `hauteur_max` à 3 : ESSAI-6 seule ROUGE ; seuil 1050 devenu 990 : ESSAI-1 ROUGE.
- C5 CONSTATÉ par lecture : une porte, aucun score, aucune règle de football ; Mesures ne reçoit que le journal.
- C6 CONSTATÉ : lot 2001 à 2020, lignes 7 et 42 de `matchs.csv`, `aide` : identiques au rapport tech-outils.
- C7 CONSTATÉ : aucun paquet dans `src/`, trois paquets de test. Kit 10.0.405 : NON VÉRIFIABLE par essai, règle lue seulement.
- C8 CONSTATÉ : cinq erreurs en français, code 1, sans trace.
- R1, R2, R3 CONSTATÉ : chaque test échoue quand je retire la reprise. Moteur saboté : 5 échecs.
- Noms réels : aucun.

ÉCARTS (aucun sur un critère)
1. `jeu/LISEZMOI.md`, manipulation, étape 4 : « trois lignes ont changé » ; j'en compte quatre (`Tests verts sur le total : 5 sur 6`).
2. Moteur inconnu sous `lot` : l'exemple dit `./simu match` (déjà signalé).
3. Dossier `sorties` inutilisable : « ERREUR IMPRÉVUE » puis trace en anglais, code 2.
4. `verifier` n'affiche pas « MOTEUR FACTICE ».
5. `jeu/sorties/` contenait un match 42 à mon arrivée.

```
FAIT : socle vérifié contre les huit critères et les trois reprises ; tests cassés exprès dans une
copie, page ouverte et comparée au journal.
FICHIERS : qualite/rapports/2026-12-10-verification-socle.md ;
memoire/seances/2026-12-10-socle/qualite-verificateur.md
COMMENT VÉRIFIER : lire le rapport ; `./simu verifier` doit finir par « (266 sur 266) ».
À VALIDER PAR RAPHAËL : rien de nouveau.
CE QUI RESTE : Mac, Safari, ouverture automatique, Windows, `simu.cmd`, premier téléchargement des
tests : non vérifiables ici. `/tmp/socle` et `jeu/sorties/` sont vidés.
```

## 2026-12-10 : verification qualite 2

### Le Head of Common Sense (`chef-bon-sens`)

### PLAN DE VÉRIFICATION

Pas d'outil Agent : je rends le plan. J'ai lu pour cadrer, je n'ai rien contrôlé.

```
TÂCHE 1 : vérifier A, maintenant
  POUR : qualite-verificateur
  LIVRABLE : qualite/rapports/2026-12-10-verification-guide-installation.md
  CRITÈRE : sept critères jugés à la ligne ; étapes et renvois contrôlés ; commandes dotnet
            essayées ; verdicts contenu, sources, ensemble
  DÉPEND DE : rien
TÂCHE 2 : vérifier B, état repris
  POUR : qualite-verificateur, seconde instance
  LIVRABLE : qualite/rapports/2026-12-10-verification-tests-et-spec-etapes-1-2.md
  CRITÈRE : points de la relecture technique suivis un à un ; exemples recalculés ; sept seuils
            comparés ; compte refait ; un verdict
  DÉPEND DE : la reprise
```

**Mes choix pour B**
- Le vérificateur, pas le gardien du doc : il faut recalculer des angles, et le gardien n'a pas Bash. Perdu : la fidélité suivie aux chapitres 3 et 6.
- Avant ta liste, les 21 points de la relecture technique : sans seconde relecture, c'est la seule preuve du critère 7.
- Les sept seuils, pas un échantillon : il n'y en a que sept.

**À savoir**
- A ne sera pas ACCEPTÉ ici : 3 pages sur 31 sont sur le seul site qui répondait ce matin. Raphaël peut lever le doute sans risque : partie 1, quatre étapes, rien à installer.
- B : si seule la spécification est reprise, la liste des tests et le modèle de données peuvent la contredire. Contrôlé.
- B : 22 tests annoncés, dont cinq jugés non calculables par la relecture technique. En repères chiffrés établis, la liste est sous cinq, et le dit. Le garde-fou du board se joue là : à porter à Raphaël, quel que soit le verdict.

### CONSIGNE A, mot pour mot, pour `qualite-verificateur` (à lancer maintenant)

```
Tu es lancé par le CEO pour le compte de chef-bon-sens (vérification Qualité n° 2, 2026-12-10).
Tu es le seul sous-agent sur ce livrable. Applique ton skill revue-de-livrable. Tu constates, tu
ne corriges rien.

TÂCHE : vérifier le guide d'installation.
LIVRABLE CONTRÔLÉ : /home/user/jeu-gestion-foot/operations/guides/01-installer-le-necessaire.md
(version 2, 47 étapes).
FICHE : /home/user/jeu-gestion-foot/memoire/missions/2026-12-10-guide-installation.md. Ses sept
critères, ses contraintes et son « hors mission » font foi mot pour mot.

LIS D'ABORD
1. memoire/contexte-jeu.md, la fiche, puis le guide en entier.
2. .claude/skills/guide-d-installation/SKILL.md : le format et les règles.
3. technique/plan-technique.md : seulement « Technologies retenues » (avec « Version figée ») et
   « Lancer et tester ».
4. technique/decisions/2026-12-10-choix-des-technologies.md : sections 4 (partie .NET) et 13.
5. memoire/seances/2026-12-10-guide-installation/chef-operations.md (exigences a à k, cinq points
   à reprendre) et ops-poste.md (ce que l'auteur dit avoir corrigé). La version 2 n'a été relue
   par personne : ne te fie pas à ces rapports, contrôle dans le guide.

CONTRÔLES, DANS CET ORDRE
1. Existence et format. Fichier complet, sans blanc. L'avertissement « essayé sur aucun Mac » en
   tête. Les rubriques du skill : À QUOI ÇA SERT, CE QU'IL TE FAUT AVANT, SI ÇA COINCE, POUR
   DÉSINSTALLER, VÉRIFIÉ LE.
2. Les sept critères de la fiche, un par un : rempli, rempli en partie, non rempli, avec la ligne.
   Pour le critère 2, dis ce qui est « non vérifié » parce que la fiche le permet, et ce qui
   manque sans être signalé. Pour le critère 7 : une ligne du tableau des coûts est « non
   vérifié » sous le titre « rien » ; juge-le.
3. Les cinq points de reprise et les exigences f, g, i, k du chef : traités ou non, avec la ligne.
4. Les 47 étapes, une par une. Pour chacune : une seule action ? un « Tu dois voir » ? une
   conduite écrite si on voit autre chose ? N'écris dans le rapport que les étapes en défaut, et
   le compte.
5. Renvois et comptes. Le guide est passé de 37 à 47 étapes : contrôle chaque « étape N » citée
   dans le texte, dans SI ÇA COINCE, dans POUR DÉSINSTALLER et dans la liste des « non vérifié » ;
   chaque numéro entre crochets ; chaque compte annoncé (47 étapes, cinq commandes, 31 pages,
   17 points). Un renvoi faux arrête Raphaël au mauvais endroit.
6. Commandes. Liste chaque cadre gris. Chacun a-t-il une phrase qui dit ce qu'il fait ? Aucun ne
   supprime ni ne demande un mot de passe ? Cherche dans tout le guide : sudo, rm, curl, brew, un
   script, un gestionnaire de paquets. Attendu : rien.
7. Essai réel, sur Linux seulement. Lance `command -v dotnet`. Si la commande est absente :
   n'installe rien, écris NON ESSAYÉ. Sinon lance `dotnet --version` ; puis la même commande avec
   la variable DOTNET_CLI_HOME pointée sur un dossier vide créé pour l'essai, hors du dépôt (pour
   imiter un tout premier lancement) ; puis `dotnet --list-sdks` et `dotnet --list-runtimes`.
   Recopie ce qui s'affiche. Compare à l'étape 13 et à « POUR DÉSINSTALLER » : la forme seulement
   (un numéro en 10.0., des lignes avant le numéro ou non, « numéro [dossier] »). Le numéro et les
   dossiers d'un Mac ne se contrôlent pas ici : écris-le. Contrôle aussi que CLAUDE.md et memoire
   existent à la racine du dépôt (étape 41). Rien d'autre : ni Mac, ni application graphique. Les
   commandes ./simu se jugent écrites : aucun code du jeu n'existe.
8. Accord avec le plan technique. Ce que le guide dit du plan est-il exact (étapes 6 et 14 : kit
   minimal et non exact, numéros différents sur les deux machines ; étape 32 : `cd
   ~/jeu-gestion-foot/jeu` ; les trois commandes « à venir, non testées ») ? Dans l'autre sens :
   relève ce que le guide rend faux ou périmé dans le plan. Tu ne touches pas au plan.
9. Lecture à blanc. Suis le guide comme quelqu'un qui ne code pas et ne lit pas l'anglais. Relève
   chaque endroit où il doit deviner, ou bien où un « non vérifié » tombe sans règle d'arrêt.
   Regarde en particulier : l'étape 9 (installateur non décrit) ; les étapes 18 et 19 (premier
   écran de GitHub Desktop) ; les étapes 31 et 32 (choix du dossier) ; l'étape 42 (« Ouvre GitHub
   Desktop » : l'application est restée dans le dossier de téléchargements, le guide dit-il
   comment la retrouver ?).
10. Règles et contraintes : installateurs officiels seulement ; le moins d'outils possible
   (GitHub Desktop est un outil en plus : est-il bien « À VALIDER PAR RAPHAËL » ?) ; rien du hors
   mission (Godot, socle, éditeur de code) écrit comme une étape ; chaque mot nouveau expliqué à
   sa première apparition (sondage sur dix mots).

SOURCES : UN ESSAI PAR SITE, PAS PAR PAGE
Commande, adresse seule : curl -sS -L --max-time 40 -o <fichier> -w 'code=%{http_code}\n'
<adresse>. Range les pages dans un dossier neuf hors du dépôt ; tu n'y cherches que du texte.
- dotnet.microsoft.com, pages [4], [5] (deux adresses) et [11] : contrôle tout. Titre « Download
  .NET 10.0 » ; partie « Build apps - SDK » ; premier bloc « SDK 10.0.405 », deuxième « SDK
  10.0.116 » ; colonnes « OS », « Installers », « Binaries » ; ligne macOS : « Arm64 (Apple
  Silicon) » et « x64 (Intel) » ; pages [5] : le titre, « click here to download manually », les
  deux noms de fichier en .pkg, la demande d'ouvrir un nouveau Terminal ; page [11] : la phrase
  sur le coût. Si le numéro du premier bloc a changé depuis ce matin, note-le : le guide le
  prévoit, ce n'est pas un CONTREDIT. Relève aussi toute mention des versions de macOS acceptées.
- support.apple.com : essaie [1]. Si elle s'ouvre : [1], [2], [12], [14], [29], puis [16], [13],
  [15], [30], [31], [3] dans cet ordre, tant que tu peux.
- learn.microsoft.com : essaie [6]. Si elle s'ouvre : [6], [10], puis [9], [8].
- github.com : essaie [7] (macOS 27, 26, 15).
- docs.github.com : essaie [22]. Si elle s'ouvre : [22], [21], [23], [18], puis [19], [24], [17].
- desktop.github.com : essaie [20].
Classe chaque page : CONFIRMÉ, CONTREDIT, PASSAGE INTROUVABLE, INACCESSIBLE, NON ESSAYÉE. Un site
refusé : toutes ses pages sont INACCESSIBLES, l'erreur recopiée une fois, aucun second essai.
Tu ne contournes rien : pas de copie en cache, pas d'autre site, rien confirmé de mémoire. Tu ne
télécharges aucun installateur. Si [6] et [7] sont inaccessibles, écris en clair que le tableau
de l'étape 3 (quel macOS peut installer) repose sur une page que la Qualité n'a pas lue.

INTERDITS
- Dans aucune commande : l'adresse du dépôt du projet écrite dans le guide, le nom de compte
  qu'elle contient, le nom du projet ou celui de Raphaël. Tu n'ouvres pas cette adresse.
- Tu n'installes rien. Tu ne modifies ni le guide, ni technique/, ni specs/.

VERDICTS, comme dans qualite/rapports/2026-12-10-verification-plan-technique.md
- CONTENU : ACCEPTÉ ou À REPRENDRE. À REPRENDRE dès qu'un critère n'est pas rempli hors de ce que
  la fiche permet, qu'un renvoi est faux, qu'une commande n'est pas annoncée, ou qu'une étape
  laisse Raphaël deviner sans règle d'arrêt.
- SOURCES : À REPRENDRE si un seul CONTREDIT ; NON VÉRIFIABLE si une page d'un fait prioritaire
  est inaccessible (fichier selon la puce [4] [5] ; macOS acceptés [6] [7] ; gestes de GitHub
  Desktop [18] [21] [22] [23] ; désinstallation [10] ; gratuité [11] [17]) ; ACCEPTÉ sinon.
- ENSEMBLE : un seul mot. À REPRENDRE si l'un des deux l'est ; sinon NON VÉRIFIABLE si les
  sources le sont ; sinon ACCEPTÉ.
- En plus, un constat et non une décision : les parties du guide que Raphaël peut suivre
  aujourd'hui sans rien risquer, et pourquoi.

RAPPORT
- qualite/rapports/2026-12-10-verification-guide-installation.md : les verdicts en tête, « Ce que
  j'ai réellement fait » (fichiers lus, commandes lancées, ce qu'elles ont affiché), les constats
  contrôle par contrôle, « À reprendre » (où, quoi, ce qui est attendu), « Comment vérifier ce
  rapport sans lire de code », « Ce que ce rapport ne couvre pas ». Dis si tu as consulté la
  mémoire utilisateur.
- Par exception à ta fiche de poste, à la demande du CEO : recopie ton rapport final dans
  memoire/seances/2026-12-10-verification-qualite-2/qualite-verificateur-guide-installation.md.
  Aucun autre fichier.
- Une autre instance vérifiera specs/ plus tard : n'y touche pas.
```

### CONSIGNE B, mot pour mot, pour `qualite-verificateur` (à lancer après la reprise par l'auteur)

```
Tu es lancé par le CEO pour le compte de chef-bon-sens (vérification Qualité n° 2). Tu es le seul
sous-agent sur ces livrables. Applique ton skill revue-de-livrable. Tu constates, tu ne corriges
rien.

TÂCHE : vérifier la liste des tests décidables et la spécification des étapes 1 et 2 du moteur,
dans leur état repris.
LIVRABLES CONTRÔLÉS, dans /home/user/jeu-gestion-foot/ :
- specs/moteur-de-match/01-etapes-1-2.md
- specs/equilibrage/01-tests-decidables-etapes-1-2.md
- specs/modele-de-donnees.md
FICHE : memoire/missions/2026-12-10-tests-et-spec-etapes-1-2.md. Ses huit critères font foi.

CONTRÔLE 0, AVANT TOUT : LA REPRISE EST-ELLE FAITE ?
Lis memoire/seances/2026-12-10-tests-et-spec-etapes-1-2/ (les quatre fichiers). Tu dois y trouver
la relecture du Game Director et la trace de reprise de l'auteur. S'il n'y a pas de trace de
reprise, ou si un fichier est absent ou coupé : arrête-toi, verdict NON VÉRIFIABLE, dis pourquoi.
Note quels fichiers la reprise a touchés. Les numéros de ligne ont bougé : cite toujours le
numéro de règle ou le titre de section, puis la ligne du jour.

LIS ENSUITE
- memoire/contexte-jeu.md ; la fiche ; les trois livrables en entier.
- conception/version-independant/07-le-moteur-de-match.md en entier. Dans les chapitres 3 et 6 :
  seulement un passage que la spécification cite et que tu veux contrôler.
- recherche/statistiques/01-reperes-moteur-etapes-1-2.md : section 1 (lignes « Fourchettes » des
  indicateurs 1 à 6), sections 2, 5 et 6.
- recherche/tactique/01-effets-tactiques-etapes-1-2.md : « Vue d'ensemble des effets retenus »,
  les effets de forme et de conséquence, « Ce qu'on n'a pas pu établir ».
- technique/plan-technique.md : « Le contrat du moteur de match », « Le journal de match », « Les
  seuils : un seul fichier ». Note la version du plan que tu lis.
- memoire/decisions/2026-12-10-que-construire-en-premier.md : la section « Garde-fous » de la
  synthèse.

CONTRÔLES, DANS CET ORDRE. Les contrôles 1 à 6 sont obligatoires. Un contrôle que tu n'as pas pu
finir s'écrit « non fait, arrêté à tel endroit », jamais « conforme ».

1. Les points de reprise (critère 7). La note « RELECTURE TECHNIQUE » en tête de la spécification
   liste P1 à P15 et T1 à T6, plus des remarques : quatre écarts de lecture pour l'Équilibreur,
   deux allures sans valeur (R66, R68), quatre nombres en dur, R57 non marquée, des moyens de
   vérification faibles. Ajoute les points demandés par le Game Director dans sa relecture. Un
   tableau, une ligne par point : traité (règle, ligne), renvoyé en clair à Raphaël ou à la
   Technique (où), ou non traité. Tu ne juges pas si la réponse est la bonne règle de jeu : tu
   juges qu'elle est écrite et qu'un développeur n'a plus à deviner. design-technique n'a pas
   relu l'état repris : écris-le.
2. Les exemples chiffrés. Refais chaque étape des trois exemples avec un outil de calcul de la
   session (python3, awk ou bc), jamais de tête ; colle tes commandes. Pars des règles et du
   tableau « Les valeurs de réglage du moteur », pas des nombres recopiés dans l'exemple. Applique
   la notation des angles telle qu'elle est écrite après reprise (P1) : avant reprise, lue à la
   lettre, l'étape 5 de l'exemple 2 donnait un but et non un arrêt. Un tableau : étape, valeur
   écrite, valeur recalculée, juste ou faux (juste : écart d'au plus une unité du dernier chiffre
   affiché). Puis S02 (arrêt à 48 mètres, P3), S18 et S19 (P12) si la reprise leur a donné de
   quoi être recalculées ; sinon dis où en est le point.
3. Les seuils et les sens (critère 2). Les sept fourchettes, toutes : ETA1 à ETA5, FRA1, FRA2,
   dans chaque fiche de test et dans le tableau récapitulatif, comparées au tableau « Le repère
   proposé pour chaque indicateur » (fiche statistiques, section 5), à la ligne « Fourchettes » de
   l'indicateur (section 1) et à son classement (section 2). Identiques, bornes et unité ? Statut
   « Établi » ? Puis tout autre chiffre de football écrit dans la liste des tests ou dans la
   spécification : retrouvé dans une fiche de recherche, ou « sans origine ». Liste chaque chiffre
   tiré d'une ligne « à vérifier » et dis à quoi il sert (définition de mesure ou seuil). Pour
   les seize tests de sens : le sens et le statut (sourcé, sens seulement) sont-ils ceux de la
   fiche tactique ? Regarde EXE-F3 de près. Les conventions M1 à M10 sont-elles toutes présentées
   comme des choix de méthode ? Refais les deux calculs de M3. Aucun test ne mesure les buts, la
   conversion ou les arrêts.
4. Le compte (critère 3). Recompte à partir des fiches de test, pas du tableau : par classe, en
   tests et en indicateurs distincts. Compare à la phrase de tête et aux deux tableaux ; refais
   l'addition de chaque ligne de « Ce que devient le compte ». Puis deux comptes que tu établis
   toi-même, sans juger : (a) les tests que la spécification reprise ne permet pas de calculer
   (voir contrôle 5), et qui seraient pourtant comptés décidables ; (b) parmi les sept tests
   chiffrés, ceux dont la fiche dit elle-même qu'un rouge est attendu ou n'apprend rien, ou
   qu'un vert ne prouve qu'un réglage, et ce qui reste une fois ceux-là mis à part. Si un compte
   est sous cinq, la tête du fichier le dit-elle ?
5. Les trois fichiers ensemble, et le contrat (critère 6). Refais la concordance pour les 23
   tests : chaque genre d'événement et chaque champ d'une formule figure-t-il, sous le même nom,
   dans le tableau « Sortie » de la spécification reprise et dans le modèle de données ? Si la
   reprise a changé un événement, un champ ou une issue (`sans_suite` du tir, `type`, `equipe`,
   gardien et ligne défensive dans l'en-tête), les deux autres fichiers suivent-ils ? Contrat :
   les cinq champs communs sur chaque événement ; chaque événement marqué « commun » ou « agents
   seulement » ; les réglages reçus et non lus listés ; la liste des gestes confirmée. Liste les
   demandes à la Technique que le plan n'a pas encore reprises, et les tests qui en dépendent.
6. Le périmètre et « le moteur produit le résultat » (critère 4). Pour chaque section du chapitre
   7 qui relève des étapes 3 à 7 (appels, occupation, liens, circuits, rotations, règles sur
   mesure, pressing, transitions, coups de pied arrêtés, vrai gardien, propagation), cherche ses
   mots dans les règles : absent, ou présent et marqué [AV] ou [Q…] avec son point dans « À
   VALIDER PAR RAPHAËL ». Relève toute règle à la frontière sans marque. Le gardien provisoire
   est-il annoncé remplacé à l'étape 7 ? Cherche dans les règles : score, statistique, seuil,
   cible, moyenne, corrige, compense ; lis chaque résultat, et R4 et R6. Attendu : aucune règle
   ne lit un score, une mesure du match ou un seuil de test.
7. Règles fixes, et critères 1, 5, 8 par comptage. Relève dans « Les sources lues » des deux
   fiches de recherche les noms de fournisseurs, de compétitions et de clubs, et cherche-les dans
   specs/ : attendu, aucun. Rien d'affiché à Raphaël qui soit un attribut ou une note. Par
   comptage : chaque fiche de test a ses champs ; les sept questions ont proposition, autre
   option, effet sur les tests ; chaque règle a son moyen de vérification. Relève tout choix que
   le doc ne tranche pas et qui n'est pas dans « À VALIDER PAR RAPHAËL ».
8. S'il te reste de quoi : suis « Comment vérifier ce fichier » de la liste des tests et la
   section 10 du modèle de données, comme Raphaël le ferait.

CE QUE TU NE FAIS PAS
- Aucun lien ouvert, aucun curl : les sources de la Recherche ont déjà été jugées NON VÉRIFIABLES
  (qualite/rapports/2026-12-10-verification-reperes-moteur.md), et la fiche statistiques a été
  reprise depuis sans nouveau contrôle. Écris-le une fois ; ce n'est pas ce qui fait ton verdict.
- Tu ne juges ni les 179 valeurs de départ, ni si les règles font du bon football, ni les
  réponses à donner à Q1 à Q7.
- Tu ne recalcules pas les 39 situations. Tu ne contrôles pas la fidélité suivie aux chapitres 3
  et 6 : écris-le dans « ne couvre pas ».
- Tu ne lances aucune simulation et tu n'écris aucun code du jeu. Tu ne modifies rien dans
  specs/, recherche/ ni technique/.

VERDICT : un seul.
- NON VÉRIFIABLE : contrôle 0.
- À REPRENDRE dès que : un point de reprise n'est ni traité ni renvoyé ; un exemple est faux ; une
  fourchette diffère de la fiche ou vient d'une ligne « à vérifier » ; le compte de tête ne colle
  pas aux fiches, ou compte décidable sans le dire un test que la spécification ne nourrit pas ;
  une règle des étapes 3 à 7 est sans marque ; une règle lit un score, une mesure ou un seuil ;
  un vrai nom ; deux des trois fichiers se contredisent sur un événement ou un champ dont un
  test a besoin.
- ACCEPTÉ sinon, avec trois phrases obligatoires : les seuils sont des propositions ; ils
  héritent du NON VÉRIFIABLE des sources ; la reprise n'a pas été relue par design-technique.

RAPPORT
- qualite/rapports/2026-12-10-verification-tests-et-spec-etapes-1-2.md : le verdict en tête, « Ce
  que j'ai réellement fait », les constats contrôle par contrôle avec leurs tableaux, « À
  reprendre » (auteur, règle, ce qui est attendu), « À VALIDER PAR RAPHAËL » (dont les comptes du
  contrôle 4), « Besoin d'une autre équipe », « Comment vérifier ce rapport sans lire de code »,
  « Ce que ce rapport ne couvre pas ». Dis si tu as consulté la mémoire utilisateur.
- Par exception à ta fiche de poste, à la demande du CEO : recopie ton rapport final dans
  memoire/seances/2026-12-10-verification-qualite-2/qualite-verificateur-tests-et-spec-etapes-1-2.md.
  Aucun autre fichier.
```

### Hors plan, pour le CEO

(Note du CEO : la liste des fichiers que le chef a lus pour cadrer n'est pas recopiée ici. C'étaient les deux fiches de mission, le guide, les trois livrables de `specs/`, la fiche statistiques, le chapitre 07, le plan technique, les traces des deux missions et le rapport de vérification du plan technique.)

**Ce que j'ai vu en lisant, à faire confirmer par le vérificateur (ce ne sont pas des constats de la Qualité) :**
- Guide, étape 42 : « Ouvre GitHub Desktop », sans dire comment retrouver l'application, restée dans le dossier de téléchargements depuis l'étape 18.
- Guide, version 2 : elle n'a été relue par personne. Le fichier de `chef-operations` s'arrête à la relecture de la version 1.
- Guide, étape 3 : le tableau des macOS acceptés suit une page de github.com, site refusé ici. C'est le fait qui décide « j'installe ou non », et la Qualité ne pourra pas le lire.
- B : les sept fourchettes de la liste des tests sont, à ma lecture, celles du tableau de la section 5 de la fiche statistiques. Le contrôle complet reste à faire.
- B : la fiche statistiques fait aujourd'hui 429 lignes ; la Qualité l'avait contrôlée à 366. Sa reprise n'a jamais été revérifiée.

**À porter à Raphaël, quel que soit le verdict de B :** quelle lecture du compte vaut pour le garde-fou « moins de cinq tests : retour au board ». La liste donne, en repères chiffrés établis hors fragiles, 5 tests sur 4 indicateurs si Q1 et Q6 sont validées, 4 sur 3 sans les fautes, 2 sans durée de jeu effectif fixe. Au board, ma propre formule était « tests chiffrés décidables » (`memoire/decisions/2026-12-10-que-construire-en-premier.md`, ligne 348) ; la synthèse dit « tests » tout court (ligne 592). Je ne tranche pas.

**Mémoire utilisateur :** non consultée. Aucun fait de ce plan n'en vient. Rien à y inscrire, sauf, si tu le juges utile : une reprise faite après la relecture d'un chef n'est relue par personne tant qu'on ne le demande pas (vu sur le guide, et à venir sur B).

### qualite-verificateur-guide-installation

VERDICTS : CONTENU : À REPRENDRE (passe courte). SOURCES : NON VÉRIFIABLE. ENSEMBLE : À REPRENDRE.

FAIT : guide version 2 contrôlé en entier sur les dix contrôles de la consigne A. Rien corrigé, rien installé, rien confirmé de mémoire ; mémoire utilisateur non consultée.
- Conforme : format, rubriques, 47 étapes ; les 47 renvois « étape N » sont justes, les comptes aussi (cinq commandes, 31 pages, 17 points) ; sept cadres gris annoncés, aucun ne supprime ; aucun sudo, rm, curl, brew, script.
- Critères : 1, 3, 6 remplis ; 2, 4, 5, 7 en partie.
- Écarts : étape 42 (« Ouvre GitHub Desktop » : l'application n'a jamais été rangée, rien ne dit où la retrouver) ; étapes 8, 9, 10, 17 (Raphaël doit deviner) ; étapes 3 et 47 sans « Tu dois voir » ; titre « CE QUE ÇA COÛTE : rien » sur une ligne « non vérifié ». Onze points dans « À reprendre ».
- Essai réel (Linux) : `dotnet --version` affiche `10.0.115`, seul, même au premier lancement imité ; les deux listes ont la forme annoncée. `CLAUDE.md` et `memoire` existent. Numéro et dossiers d'un Mac : non contrôlables ici.
- Sources : 3 pages sur 31 ouvertes ([4], [5], [11]), toutes CONFIRMÉES (10.0.405 toujours premier bloc). 28 INACCESSIBLES : cinq sites refusés (403). Aucun CONTREDIT. **Le tableau de l'étape 3 (quel macOS peut installer) repose sur une page que la Qualité n'a pas lue.**
- Constat : seule la partie 1 (étapes 1 à 4) se suit aujourd'hui sans risque : rien à installer, rien à taper.

FICHIERS :
- /home/user/jeu-gestion-foot/qualite/rapports/2026-12-10-verification-guide-installation.md
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-verification-qualite-2/qualite-verificateur-guide-installation.md

COMMENT VÉRIFIER : ouvrir le guide. Étapes 3 et 47 : pas de « Tu dois voir ». Étape 18 (« Ne déplace rien pour l'instant ») puis étape 42 : rien pour retrouver l'application. Coûts : titre « rien », dernière ligne « non vérifié ». Dans un navigateur, l'adresse de l'étape 5 montre « Download .NET 10.0 » et un premier bloc « SDK 10.0.405 ».

À VALIDER PAR RAPHAËL :
- GitHub Desktop (déjà étiqueté dans le guide).
- « Désinstaller .NET : jamais seul » : imposé par le guide, sans étiquette.
- macOS 27 accepté : le guide cite une « décision du CEO » et une « réponse de la Technique » écrites dans aucun fichier de la mémoire.

CE QUI RESTE :
- Reprise par `ops-poste`, puis relecture.
- 28 pages non lues : autoriser les cinq sites pour une session Qualité, ou les faire ouvrir par Raphaël (passages attendus dans le rapport).
- Technique : cinq phrases du plan et de la note périmées par le guide (détail au contrôle 8).
- Aucun essai sur Mac.

### qualite-verificateur-tests-et-spec-etapes-1-2

VERDICT : À REPRENDRE, de peu. Deux écarts déclenchent la règle de la consigne ; chacun se règle par une phrase.

FAIT : les trois livrables contrôlés dans leur état repris, contrôles 0 à 8 de la consigne B. Rien corrigé, aucun lien ouvert ; mémoire utilisateur non consultée.
- Reprise faite sur les trois fichiers, contrôlée dans l'historique du dépôt : aucune valeur de départ changée (179 vers 183), note non touchée par l'auteur, corps non touché par `design-technique`, qui a relu en partie (13 situations sur 42, liste des tests non relue).
- Justes, refaits à la machine : les trois exemples étape par étape, S02 (48 m), S13, S18, S19, les deux calculs de M3.
- Sept fourchettes identiques à la fiche statistiques, toutes « Établi ». Compte conforme : 23 fiches, 17 indicateurs. Concordance : 23 « oui » entre les trois fichiers. Aucun vrai nom. Aucune règle ne lit un score ni un seuil.
- Déclencheur 1 : le moyen de vérification de R6 (notes cachées, relecture du code), classé faible par la relecture technique, n'est ni traité ni renvoyé.
- Déclencheur 2 : R74 met « hors des tests » tout ce qui dépend du gardien provisoire ; six tests comptent ses passes, et le point 22 s'appuie dessus. `gardien`, deux formes : confirmé, sans contradiction entre fichiers.
- Mineurs : R71 et R73 sans `[AV]` pour le point 22 ; quatre restes nommés par `design-technique` (P2, P10, P13 f, P15) ; fin d'une situation non dite ; `EXE-F3` dit « sens sourcé » pour la moitié de F3 qu'il ne mesure pas.
- Freinage de R8 : règle nouvelle, déclarée, non jugée. En dépendent S01, S10, S32, le critère 7, les quatre `EXE`, `SOU-C4a`.

FICHIERS :
- /home/user/jeu-gestion-foot/qualite/rapports/2026-12-10-verification-tests-et-spec-etapes-1-2.md
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-verification-qualite-2/qualite-verificateur-tests-et-spec-etapes-1-2.md

COMMENT VÉRIFIER : dans la spécification, chercher « R6. » puis « Caché, toujours » ; « R74. », puis dans la liste des tests « Les relances du gardien provisoire comptent ». Comparer le tableau récapitulatif à la section 5 de la fiche statistiques. Scripts de calcul en annexe du rapport.

À VALIDER PAR RAPHAËL :
- Le garde-fou « moins de cinq tests ». 23 écrits ; 18 tant que la Technique n'a pas repris les demandes 12 et 13 ; en repères chiffrés, sept, dont trois que leur fiche dit peu parlants (`ETA5`, `FRA1`, `FRA2`) : reste quatre tests sur trois indicateurs, deux sans Q6. La tête de la liste le dit.
- Le freinage (point 21) ; les points 20, 22, 23.
- Proposition : lui porter deux choix absents des listes « à valider » (conduite, centre, dégagement dès l'étape 1 ; définition de « passe réussie »).

CE QUI RESTE :
- Sept phrases : six pour `design-tactique`, une pour `design-equilibrage`. La reprise était annoncée unique.
- Technique : le plan 0.3 ne porte aucune des demandes 1 à 17, ni le lot à deux scénarios (seize tests).
- Sources toujours NON VÉRIFIABLES : les seuils restent des propositions.
- Non couvert : 36 situations non recalculées, chapitres 3 et 6, les 183 valeurs.

## 2026-12-10 : verification qualite

### Le Head of Common Sense (`chef-bon-sens`)

### 1. Le plan de vérification

Pas d'outil Agent : je rends le plan. Je n'ai fait aucun contrôle moi-même.

#### Plan

```
TÂCHE 1 : vérifier la mission A
  POUR : qualite-verificateur
  LIVRABLE : qualite/rapports/2026-12-10-verification-plan-technique.md
  CRITÈRE : les 7 critères jugés un par un, 8 liens contrôlés, un verdict
  DÉPEND DE : rien
TÂCHE 2 : vérifier la mission B
  POUR : qualite-verificateur, seconde instance
  LIVRABLE : qualite/rapports/2026-12-10-verification-reperes-moteur.md
  CRITÈRE : les 6 critères jugés un par un, 8 liens contrôlés, un verdict
  DÉPEND DE : la fiche statistiques terminée
```

#### Consignes (chacune suivie du bloc commun)

**Tâche 1**

« Fiche : memoire/missions/2026-12-10-plan-technique.md. Livrables : technique/plan-technique.md, technique/decisions/2026-12-10-choix-des-technologies.md. Lis le skill plan-technique, les chapitres 07 et 28 du doc, la synthèse de memoire/decisions/2026-12-10-que-construire-en-premier.md. Aucun code n'existe : les commandes se jugent écrites, pas lancées. Contrôle les citations du doc. Relève toute règle du moteur ou seuil fixé. Liens : 8 de la section 4 de la note ; priorité licence, droit de vendre, version, installation Mac. Rapport : qualite/rapports/2026-12-10-verification-plan-technique.md. Une autre instance vérifie recherche/ : n'y touche pas. »

**Tâche 2**

« Fiche : memoire/missions/2026-12-10-reperes-moteur-etapes-1-2.md. Livrables : recherche/statistiques/01-reperes-moteur-etapes-1-2.md, recherche/tactique/01-effets-tactiques-etapes-1-2.md. Si le premier est absent ou inachevé, arrête-toi : NON VÉRIFIABLE. Lis le skill fiche-de-recherche et le chapitre 07 du doc. Compte les indicateurs mesurables sans buts, gardien ni coups de pied arrêtés. Pour chaque repère : fourchette, cadre, lien, date, deux sources indépendantes, ou « à vérifier ». Relève toute contradiction entre les deux fichiers et tout seuil de jeu fixé. Liens : 5 de la fiche statistiques, 3 de la fiche tactique ; priorité aux chiffres candidats à seuil. Rapport : qualite/rapports/2026-12-10-verification-reperes-moteur.md. Une autre instance vérifie technique/ : n'y touche pas. »

**Bloc commun**

« Applique revue-de-livrable. Juge chaque critère de la fiche : rempli, non rempli ou non vérifiable, avec la ligne. Ouvre chaque lien avec curl, adresse seule, sans nom du projet ni de personne. Note le code de réponse, puis cherche dans la page la citation ou le chiffre. Classe : CONFIRMÉ, CONTREDIT, PASSAGE INTROUVABLE, INACCESSIBLE. Web bloqué : ne contourne rien, ne confirme rien de mémoire, recopie la commande et l'erreur ; le critère des sources devient NON VÉRIFIABLE et le verdict ne peut pas être ACCEPTÉ. Un seul CONTREDIT : À REPRENDRE. »

#### Mal cadré

- Mon équipe n'a aucun outil web, seulement curl par Bash ; `qualite-coherence-doc` n'a pas Bash. D'où le vérificateur seul.
- La fiche B nomme un livrable ; deux fichiers sont rendus, et le critère 4 vit dans le second.
- A, critère 4 : le plan répond « oui pour la porte, non pour les positions ». Condition de retour du board : à remonter à Raphaël.
- Huit liens ne prouvent pas les autres.

### qualite-verificateur-plan-technique

FAIT : le plan technique (version 0.2) et la note de choix des technologies sont contrôlés contre la fiche, le doc et la décision du board. Deux verdicts. Contenu : À REPRENDRE, en une passe courte. Sources : NON VÉRIFIABLE. Ensemble : pas ACCEPTÉ.

Constats principaux :
- Critères 2 à 7 : remplis. Critère 1 : forme remplie, exactitude non vérifiable.
- Écart principal : le plan (lignes 642 et 646) laisse coder le socle avant les repères et la liste des tests. La décision enregistrée dit « préalables (plan technique, repères, liste des tests, guide), socle ». Ce point n'est pas soumis à Raphaël.
- Huit écarts mineurs : deux gestes sur onze attribués à tort au doc (lignes 136, 163) ; « anomalies à zéro » contre « aucune ligne fixée » (160, 424) ; graines du lot (379, 597) ; `rejouer` sans journal enregistré ; trois manques dans la note ; deux citations approximatives.
- Sources : huit liens essayés une fois. Deux CONFIRMÉ (.NET gratuit, usage commercial compris ; version 10.0.16). Six INACCESSIBLE : refus 403 du réseau pour github.com, learn.microsoft.com, godotengine.org, rust-lang.org. Deux liens en plus sur le site accessible : CONFIRMÉ (support long, fin le 14 novembre 2028). Aucun CONTREDIT. Rien n'est confirmé sur Godot ni sur Rust.
- Règles fixes : conformes. Aucun seuil de football fixé. Sept choix proches de règles du moteur, à placer sous « à confirmer par la spécification ».

FICHIERS :
- /home/user/jeu-gestion-foot/qualite/rapports/2026-12-10-verification-plan-technique.md (créé)
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-verification-qualite/qualite-verificateur-plan-technique.md (créé : ce rapport)

COMMENT VÉRIFIER : lire la deuxième ligne de /home/user/jeu-gestion-foot/memoire/questions-tranchees.md, puis la ligne 646 de /home/user/jeu-gestion-foot/technique/plan-technique.md : elles se contredisent. Les six liens à ouvrir dans un navigateur, et le passage à y trouver, sont à la fin du rapport.

À VALIDER PAR RAPHAËL :
1. Le socle peut-il se coder avant les repères et la liste des tests ? Option : garder l'ordre décidé.
2. Critère 4 : agents et repli ont la même entrée et les mêmes événements, pas les mêmes positions. En cas de repli, visionneuse réécrite et mesures de positions perdues : le garde-fou du board (ligne 593) n'est tenu qu'en partie.
3. Autoriser les quatre sites pour une session Qualité, ou ouvrir lui-même les six liens.

CE QUI RESTE : six liens non lus ; vingt et une autres adresses non essayées. Rien corrigé. Hors spécialité : « seul le moteur à réécrire » si l'on passe à Rust (note, ligne 159) ; la spécification placée après le socle dans priorites.md, contre le garde-fou ligne 591 ; fin de support de .NET 10 dans moins de deux ans. Mémoire utilisateur : non consultée.

### qualite-verificateur-reperes

FAIT : les deux fiches de repères sont contrôlées contre la fiche de mission. VERDICT : NON VÉRIFIABLE. Les huit liens retenus sont INACCESSIBLES : le réseau de la session refuse les six sites (erreur 403 du proxy). Rien contourné, rien confirmé de mémoire. Sans le web, dix points sont déjà à reprendre par les auteurs.

Constats principaux :
- Existence, format : conformes (366 et 225 lignes, achevées).
- Critère 1 : cinq indicateurs comptés, sans marge. Quatre sans réserve ; la part de tirs cadrés « dépend du gardien provisoire » selon la fiche elle-même (ligne 329). Si elle ne compte pas : quatre, donc retour au board.
- Critère 2 : sources NON VÉRIFIABLES. Non rempli sur le papier : R21 sans titre ni date (ligne 46) ; « 15,5 à 18 passes par minute » et « 74 à 90 % » sans deux sources indépendantes, non marqués « à vérifier ».
- Critères 3 à 6 : remplis.
- Seuils : aucun fixé formellement ; trois formulations en tiennent lieu (lignes 291, 325, 331), dont un « 65 % » sans source. Deux repères sont des points, pas des fourchettes (lignes 328, 330).
- Calculs : seize justes, trois chiffres incohérents (lignes 69, 154, 203).
- Contradictions entre fiches : cinq, dont le tableau FBref « lu sur une adresse miroir » (tactique) contre « lu nulle part » (statistiques).
- Aucun vrai nom dans les sections destinées au jeu.

FICHIERS :
- /home/user/jeu-gestion-foot/qualite/rapports/2026-12-10-verification-reperes-moteur.md (créé)
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-verification-qualite/qualite-verificateur-reperes.md (créé : ce rapport, sur consigne du CEO)

COMMENT VÉRIFIER : ouvrir le rapport, section « Comment vérifier ce rapport ». Sans code : lire les lignes 46, 329 et 331 de la fiche statistiques, la ligne 222 de la fiche tactique ; refaire deux calculs ; cliquer R2, R19 et R20 et y chercher 881,7, « 915 », « 85.2 », 59 % et 43 %.

À VALIDER PAR RAPHAËL :
1. Les tirs cadrés comptent-ils sans gardien ? Sinon quatre indicateurs, retour au board. Option : les garder si la fiche dit qu'ils se mesurent par la seule géométrie du tir.
2. Un indicateur « à vérifier » ne compte pas (hypothèse de chef-recherche).
3. Cinq indicateurs, aucun propre à l'étape 2 : suffisant ?
4. Autoriser les sites des sources pour une session Qualité, ou cliquer lui-même.

CE QUI RESTE : le contrôle des huit liens (réseau refusé) : aucun chiffre des fiches n'est confirmé. technique/ non touché. Signalé hors spécialité : la lecture par adresse miroir ; une page écartée par l'auteur pour consignes parasites (PMC10901331, non vérifié). Mémoire utilisateur : non consultée.

## 2026-12-11 : ballon naturel

### qualite-verificateur

VERDICT : code ACCEPTÉ ; fiche de test À REPRENDRE (3 erreurs). Aucun commit.

FAIT
- `./simu verifier` 817/817. Matchs 1, 42, 43, 2026 deux fois : empreintes identiques au JSON. Factice 42 : 2bc9.97be.63b1. 56 situations deux fois : 56/56 conformes à LISEZMOI.
- Mon programme : 12 m/s donne 35,589 m, pas 93 ; passe de 20 m : départ 15,3819, arrivée 9,00 m/s au pas 17. Journal S02 : 35,59 m, écart ≤ 0,005 m. Journal S22 : départ conforme (≤ 0,005 m) ; arrivée illisible (interception au pas 9).
- Mutations : `roulement_par_vitesse` 0,20 : 59 tests rouges ; `marge` 8 : 24 rouges ; empreintes changées. Essai Playwright : TOUT PASSE. Copie supprimée, `./simu nettoyer` fait.

JOURNAL 42
- Hors lignes : max 6,00 m. 48 buts : filet 2,00 m max. 50 engagements : 0 anomalie.
- Sauts du ballon (> 2,8 m par pas) : 62 aux contrôles ratés (max 4,37 m, voulus par R59) ; 1 à la mi-temps (19,11 m, 22 joueurs jusqu'à 101 m, couvert par le panneau) ; fin de match : hauteur 8,82 à 0 en un pas.
- Durées : touche 7,25 s ; six mètres 7,79 s ; engagement 13,16 s (11,1 à 22,6 ; 6 sur 48 dépassent les 18 s estimés par la spec).

ERREURS DE LA FICHE
1. Étape 7 : à 37:00, aucun panneau. Mi-temps à 36:57 (pas 22173) ; lancer la lecture avant.
2. Étape 6 : la remise est à 00:11 ; 00:12 est la passe.
3. Dernière ligne : « touche en 8 à 10 s » faux (7,25 s).
`00:08` en s24 exact.

NON VÉRIFIABLE
Jugement « à l'œil » (étape 8), GitHub Desktop, Mac.

Rapport : `qualite/rapports/2026-12-11-verification-ballon-naturel.md`.

## 2026-12-11 : etape 1 tache 1 4c2

### qualite-verificateur

VERDICT : ACCEPTÉ. Rapport complet : qualite/rapports/2026-12-11-verification-etape-1-tache-1-4c2.md

ÉCARTS CHIFFRÉS : aucun sur les chiffres annoncés.
- `./simu verifier` : 805 sur 805.
- Graines 1, 42, 43, 2026, deux fois chacune : empreintes identiques, égales au rapport et à empreintes-agents.json (a5f6.65e2.3a67, 2aa2.640e.cc02, ba3d.95b0.56fc, 49a2.628d.905d). Graine 42 : 43830 pas, 4953 événements.
- Factice nommé 2bc9.97be.63b1 ; rejouer 42 : 2aa2.640e.cc02 ; 55 situations : toutes les empreintes dans le LISEZMOI.
- match_complet.py : aucun écart sur les quatre graines. Mon script indépendant confirme ouverture (22 joueurs dans leur camp, adversaires à 9 m ou plus, quatre lignes dans l'ordre, rien de joué), sens inversé, fin après le second fin_de_periode, 16 800 pas de jeu effectif par période.

ANOMALIES (4 graines) : hors terrain 0, pas sautés 0, vitesse au-delà du maximum 0 (maximum observé 7,12 m/s pour 7,0 : arrondi au centimètre), double porteur 0, anomalie_technique 0. Une coïncidence graine 43, pas 9410 : deux joueurs de la même équipe à 1 cm, un seul porteur.

TESTS SAVENT ÉCHOUER : copie sous /tmp, remise.distance_adverse 9 → 3 : 12 échecs sur 805, empreinte 42 devenue 162c.fd20.9ade. Copie supprimée.

PAGE (Playwright) : 0,57 s, aucune erreur, 991 lignes « du X vers le Y », gardien bleu n° 1 de gauche (-5050) à droite (+5050) au pas 21541.

ERREURS DE LA FICHE : étape 5, la mi-temps est à 35:54, pas 36:00 (« vers » la sauve) ; étape 4, l'exemple « du 8 vers le 10 » est faux pour la première passe (8 vers 9). Le reste est exact (73:03, lignes Moteur et Match joué).

NON VÉRIFIABLE : Mac, Chrome réel, lecture animée, « du 7 vers le 10 » de l'étape 9 dans le navigateur (sorties nettoyées avant revue), calque de mi-temps (absent d'une page de match), autre terrain, équilibrage (30 à 40 buts par équipe : constat). Aucun test automatique sur visionneuse.js. Journal non trié par pas. À valider par Raphaël : phase_arretee au pas 0, attaque_placee au pas 1.

Aucun commit. Copie /tmp supprimée, ./simu nettoyer lancé.

## 2026-12-11 : etape 1 tache 1 5b

### qualite-verificateur

### Rapport rendu au CEO (recopié mot pour mot par le CEO, le texte ci-dessus en étant un résumé)

FAIT : tâche 1.5b ACCEPTÉE. 848/848, empreintes 42 inchangées (agents bfca.f943.0f09, factice 2bc9.97be.63b1), lot factice de 6 identique à celui d'avant 1.5b, deux lots de 10 identiques (sauf la durée et les lignes « Durée estimée », qui varient aussi).
- Mon script sur trois journaux (graine 3 ; base, tirs-de-loin-5, bloc-hauteur-5) redonne exactement matchs.csv : passes, tirs de A, distances de tir, trames de possession B, dernier défenseur.
- Règle des dix paquets juste : SOU-C9 10/10, SOU-C5b 5/10 (égalité = non).
- SOU-C5b : l'effet est réel mais petit, 57 contre 99 centres sur 100 matchs. Le ROUGE vient d'un test trop fin à 100 matchs (2 à 13 centres par paquet ; les deux échecs sont des égalités 6-6 et 11-11). Selon un calcul de Poisson, 10/10 arrive 15 % du temps à 100 matchs, plus de 99 % à 1 000. Poisson est une hypothèse non mesurée.
- Les tests savent échouer. Seuil ou sens changé : 10 sur 14 devient 9 sur 14. Consigne tirs_de_loin remise à 1 : SOU-C9 passe ROUGE, seule ligne qui bouge. À 2 matchs, NON MESURÉ.
- Fiche suivie, lot de 100 lancé : tout est exact (18,57/9,50 ; 43,08/32,04 ; 10 sur 14 ; 13 sur 14 ; 8 min 37 s sur 4 cœurs).

FICHIERS : /home/user/jeu-gestion-foot/qualite/rapports/2026-12-11-verification-etape-1-tache-1-5b.md ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-11-etape-1-tache-1-5b/qualite-verificateur.md (le contenu de ce fichier est un résumé court, pas ce texte mot pour mot). Copie /tmp supprimée, ./simu nettoyer fait.

COMMENT VÉRIFIER : lire le rapport ; lancer `./simu lot --matchs 10` et lire SOU-C9 et EXE-F1.

À VALIDER PAR RAPHAËL : constat à 100 matchs, ou paquets plus gros pour SOU-C5b. La fiche annonce environ 5 min sur le Mac pour 100 matchs, alors que j'ai mesuré 8 min 37 s sur 4 cœurs ; la durée sur le Mac est inconnue.

CE QUI RESTE : lot de 1 000 et Mac non lancés. Mon script de recomptage n'est pas gardé.

## 2026-12-11 : etape 2 tache 2 0a

### qualite-verificateur

VERDICT : ACCEPTÉ AVEC RÉSERVES. Rapport : /home/user/jeu-gestion-foot/qualite/rapports/2026-12-11-etape-2-tache-2-0a.md

J'ai vérifié par des lancements et des lectures.
- **Point 1.** `defense.py` s'est lancé (code 0). Il finit par « RÉSULTAT : aucun écart ». Sa sortie est identique à `defense-sortie.txt` : le diff est vide.
- **Point 4.** J'ai changé `duel_sol.base` et `faute.base` dans une copie hors dépôt (`/tmp/sonde`). La sortie change : 12 écarts, et S29 devient un tacle. Le programme lit donc bien `agents.json`. Il reste seulement des dimensions de terrain et de zones écrites en dur (voir écart 4).
- **Points 2, 3 et 6.** T1 à T13 ont chacun leur réponse sous leur règle. T1 est conforme à ce que le CTO a confirmé. T6 aussi : « TACLER porte A » est écrit comme un cran entier, cran = 3 + 2×A (ligne 735), ce qui est équivalent. La mise en place des quatre situations forcées est complète (positions, tirages imposés, ce qu'on doit voir). R68 (ligne 674) écrit la lecture de `gardien_provisoire.vitesse/acceleration` et ses effets sur S25 et S27.
- **Point 5.** Le bloc « Valeurs calculées par le programme » (lignes 1120 à 1150) recopie fidèlement la sortie.

Écarts, numérotés avec leur ligne dans `specs/moteur-de-match/01-etapes-1-2.md` :
1. **Ligne 1082 (S29, mise en place).** Elle dit « chance estimée 0,65 au plus », alors que le programme donne 0,693. Cette contradiction n'est pas signalée à cet endroit. Seule la phrase générale « font foi » du bloc la couvre.
2. **Ligne 1175 (S29).** Elle dit « 0,35 m du porteur (pas 18) », alors que le programme et le bloc (ligne 1122) disent 0,55 m, pas 17.
3. **Lignes 1156 à 1180.** Plusieurs « à reporter » restent : pas de pose de S30 (b), fourchettes de S31, S32, pas de S34, trame du pas 5 de `s33-force`, pas de `s34-force-surface`. Le bloc donne pourtant ces valeurs. Ce n'est pas contradictoire, mais c'est à nettoyer.
4. **`defense.py`, lignes 448 à 451.** Les valeurs 13,125 ; 26,25 ; 27,2 ; 13,6 sont écrites en dur (grille de zones). Le risque est faible.
5. **S29, point 7.** Le tableau (ligne 887) attend « sans tacler ». La mise en place dit aussi « pas de tacle » : la chance est de 0,693, sous le seuil de 0,70, avec 0,007 de marge. L'attente est claire, mais le constat est fragile. L'auteur propose `tacle` 40 (plus grande chance : 0,633) et renvoie la décision à `design-tactique`.

---
Note du CEO : écarts 1, 2 et 3 corrigés par le CEO dans la spécification (lignes 1082, 1175, et les « à reporter » renvoient au bloc). Écarts 4 et 5 laissés à la relecture du CTO.

## 2026-12-11 : etape 2 tache 2 1

### qualite-verificateur

VERDICT : ACCEPTÉ AVEC RÉSERVES. Rapport complet : /home/user/jeu-gestion-foot/qualite/rapports/2026-12-11-etape-2-tache-2-1.md

Ce que j'ai vu fonctionner :
- `./simu verifier` donne 912 sur 912.
- `match --graine 42` donne `bfca.f943.0f09`. Le factice `--scenario essai` donne `2bc9.97be.63b1`.
- 27 situations du `LISEZMOI.md` gardent leur empreinte, dont s08 `a0b8.733a.3fb3`.
- Les points 1 à 5 de la consigne sont faits. Aucun « Ne fais pas » n'est violé dans le code : pas de règle R75 à R86, pas de vitesse du gardien.
- `TACLER` est refusé et compté si `agressivite` est absente, hors de 1 à 5, non entière, ou si les paramètres ne sont pas un objet.
- `duel` et `faute` ont un test d'aller-retour. Leurs champs correspondent à la spécification.
- Les deux fichiers hors plan sont justifiés. Retirer le drapeau `DeplaceParLaSituation` de la Physique change l'empreinte de s08. Avec lui, rien ne change.
- Mutations faites sur une copie dans `/tmp`, supprimée ensuite :
  - agressivité non contrôlée : 3 tests échouent ;
  - drapeau de la Physique retiré : 9 tests échouent, dont s08 ;
  - `victime` faux dans `faute` : le test de la faute échoue.
- Dans le dépôt, `git status` est vide, et `./simu nettoyer` a été lancé.

Réserves :
1. Le commit HEAD contient aussi des retouches de `specs/` : `01-etapes-1-2.md`, `modele-de-donnees.md`, `calculs/`, `.gitignore`, et deux `.pyc` supprimés. Elles ne viennent pas du code de 2.1 et le rapport de l'auteur ne les cite pas. À confirmer comme travail du CEO ou du concepteur.
2. Dans la copie `/tmp`, 3 tests (Scénarios, Seuils) échouent même sans mutation, vraisemblablement à cause du chemin. Je ne l'ai pas vérifié.
3. Trois choix de l'auteur ne sont pas tranchés par la spécification : `sans_erreur` refusé sur un duel forcé, `porteur` et `defenseur` à `null` pour un duel aérien, « éliminé jusqu'au pas » inclusif. À VALIDER PAR RAPHAËL.

Rien de nouveau à mémoriser.

---
Note du CEO : réserve 1, ce sont les retouches de `design-technique` (S29, R57, modèle de données, `chute_lobee.py`), commitées avec 2.1 par le CEO ; rapport dans `memoire/seances/2026-12-11-etape-2-tache-2-0a/design-technique-retouches.md`. Réserve 2 : la copie dans `/tmp` n'avait pas les fichiers de lot à côté ; dans le dépôt, 912 sur 912.

## 2026-12-11 : etape 2 tache 2 1b

### qualite-verificateur

VERDICT : ACCEPTÉ AVEC RÉSERVES
Rapport : /home/user/jeu-gestion-foot/qualite/rapports/2026-12-11-etape-2-tache-2-1b.md

1. Code. Seul `PhysiqueDuPas.cs` change. La branche `EstGardien` prend les réglages, et la formule des joueurs de champ est intacte. J'ai lancé s02 et s20, en plus de s24, s11 et s41. Les empreintes sont identiques avant et après.
2. R51. La modification est conforme à R68 (« tous ses déplacements ») et à R51 (vitesse divisée par la vitesse maximale). La spécification ne nomme pourtant pas la part de course du gardien. Effet voulu, mais à confirmer par le CTO. Non bloquant.
3. S25 et S27, lus dans le journal de la graine 1. S25 : sortie au pas 8, remise au pas 96. S27 : but au pas 4, coup d'envoi du ballon au pas 59 (5,5 s). Cela correspond à la section 8 de `defense-sortie.txt`. Je n'ai pas relu à part l'instant exact du ramassage (3,2 s et 1,5 s).
4. Écart 11,5 s contre 11,0 s. Il existait avant 2.1b : dans `s27-engagement`, le coup d'envoi est au pas 119 avant comme après. J'ai utilisé un worktree sur HEAD~1, supprimé ensuite.
5. Mutation. Sur une copie hors dépôt, j'ai fait relire ses attributs au gardien. 54 tests échouent, dont les `R68_*` (attributs, réglages, S25, S27, R57). Le test existe et échoue vraiment.
6. LISEZMOI. Le coup d'envoi par le 7, la mi-temps au pas 23372, les 925 tests, l'empreinte `0af8.d87c.2597` et les 46161 pas sont justes (match 42 relancé). Je n'ai pas recontrôlé le score 27 à 28.

Réserves :
- Sous R68, la spécification dit encore « écart connu ».
- R57 lit encore `anticipation` pour le gardien. L'auteur l'a signalé lui-même.
- Dans la copie mutée, une partie des 54 échecs vient d'un fichier de seuils absent de l'archive. Ces échecs n'ont pas de lien avec la mutation.

`./simu nettoyer` est lancé et `git status` est vide, sauf le rapport.

## 2026-12-11 : etape 2 tache 2 1c

### qualite-verificateur

VERDICT : ACCEPTÉ AVEC RÉSERVES. Rapport : /home/user/jeu-gestion-foot/qualite/rapports/2026-12-11-etape-2-tache-2-1c.md

1. CourseAuBallon.cs : conforme. Seul le drapeau `sansFreinage` change. Le freinage ne s'applique que dans le bloc `ballon.EnLAir`, aux 3 motifs (ballon_libre, reception, interception). Le ballon au sol, les passes au sol et le ballon libre restent sans freinage. Qui court, le point, le moment, le motif et la formule du temps d'accès n'ont pas bougé.
2. R53_Centre : modification acceptable. A9 passe de 6 m à 2 m. Le test protège toujours le choix du receveur (A9 oui, A10 non), l'issue « recue », `touche_par` et le motif reception. Il ne protège plus le cas « A9 arrive depuis 6 m ». Cette perte est assumée dans un commentaire et reprise par R57_CeQueCouteLeFreinage, qui rejoue la situation d'origine à 6 m. Ce n'est pas un test réglé pour passer.
3. R57_CeQueCouteLeFreinage : il constate bien l'effet. Il vérifie « sans_suite », l'absence de contrôle, les vitesses de A9 aux pas 15, 16 et 17 et la distance de 1,50 m. J'ai copié les nouveaux tests dans un worktree de HEAD~1, puis lancé les 8 tests 2.1c : 5 échouent sur l'ancien code, dont celui-ci. Les 3 tests de non-régression passent. Le worktree est supprimé.
4. s14-longue, graine 1 : confirmé dans le journal. A10 est à 7,02 m/s au pas 227, puis 6,58 (pas 228), 5,95, 5,44 et 4,78 (pas 231). Son contrôle (reception) est au pas 264.
5. s19-centre-5 : le ballon vole environ 1 s. A11 est à 7,5 m du point et ne va qu'à 2,8 m/s à la retombée (pas 10). Il n'atteint jamais la zone de freinage, et ensuite le ballon est au sol. s21 : aucun joueur libre ne court vers le point (A4 est porteur, B10 et B11 sont figés). Ces deux raisons viennent de la lecture du journal. Je ne les ai pas démontrées par un test.
6. LISEZMOI : les corrections sont justes.
   - Score 18 à 24, 128 tirs, 42 coups d'envoi : relancés avec controle_ballon_naturel.py, « aucun écart ».
   - Empreinte f4b9.67c8.2e5c, et s14-longue c4f0.a43d.20af.
   - Mi-temps : fin de période au pas 22348, carré B7 au centre avec le ballon sur la trame 22349.

Écarts :
1. Mineur : l'explication du point 5 n'est pas documentée.
2. À VALIDER PAR RAPHAËL : la règle fait manquer un centre dont le receveur est à 6 m du point (« sans_suite »). La spécification le prévoit. L'autre lecture, ne freiner que si l'on arrive avant le ballon, est à trancher par la Conception.

Fin : `./simu nettoyer` est lancé. `git status` ne montre que mon rapport (non suivi).

## 2026-12-11 : etape 2 tache 2 1d

### qualite-verificateur

VERDICT : ACCEPTÉ AVEC RÉSERVES (pas de rapport écrit dans qualite/rapports/ : je n'avais pas d'outil d'écriture, ce texte en tient lieu).

Ce que j'ai lancé : le match 42 (2244.d78b.932c, score A 33 – B 32, 148 tirs = 102+45+1, 65 coups d'envoi = 65 buts, « aucun écart »), s14-longue, S28 et s14-courte (empreintes du LISEZMOI retrouvées), et deux mutations sur copie hors dépôt.

1. CourseAuBallon.cs : conforme. Le choix se fait une fois, à 10⁻⁹ près, et l'égalité donne « attend ». Il est refait si la trajectoire ou le nombre de retombées change, et effacé quand R57 n'envoie plus le joueur. Qui court, le point, le moment, le motif et la formule n'ont pas changé. Un joueur encore en réaction ne choisit pas : c'est l'ancien comportement.
2. Conforme au bloc « Une seule fois », cas (a), (b) et (c). L'auteur n'est pas allé au-delà. Le cas (c) passe par l'effacement du choix quand le joueur n'est plus envoyé au ballon.
3. Mutation « toujours attend » : 12 tests échouent, dont R53_Centre, R57_CeQueCouteLeFreinage et R57_ALEgaliteIlAttend. Mutation « jamais refait au rebond » : le test du rebond échoue. Les tests protègent la variante.
4. Score 33-32 : cohérent avec le LISEZMOI. Il ne contient rien d'anormal à signaler hors défense. Réserve 1 : les buts passent de 42 à 65 depuis 2.1c. Le LISEZMOI ne l'explique pas, mais le doc de conception ne contient aucun seuil de buts attendu.
5. LISEZMOI : constats justes. s14-longue contrôle au pas 231, S28 au pas 69, mi-temps au pas 24861 (fin de période 1 au pas 24860, 41 min 26 s), empreintes et tableau chute_lobee confirmés.
Réserve 2 : « personne ne l'aurait eu » à 7 m est vrai pour la variante, mais l'ancienne règle manquait aussi 3 m. Le point est mineur.

Fin : git status vide, ./simu nettoyer fait.

## 2026-12-11 : etape 2 tache 2 2a

### qualite-verificateur-2-2a1

VERDICT : ACCEPTÉ AVEC RÉSERVES. Rapport : /home/user/jeu-gestion-foot/qualite/rapports/2026-12-11-etape-2-tache-2-2a1.md

1. Consigne conforme. `IDecision` n'a pas changé. Rien dans `specs/` ni `technique/`. `Preparer` n'est pas appelé quand `_decision` est fournie.
2. `designationsDEssai` vaut `null` par défaut. Seul `Moteurs.cs:25` construit le moteur, sans ce paramètre. Il est donc sans effet hors tests.
3. Mutations faites sur une copie dans /tmp/mut. Sans l'écriture, 5 tests sur 6 échouent. Sans l'effacement à l'ouverture de période, 1 échoue : celui de la seconde période.
4. `./simu verifier` donne 942 sur 942, et il reste 0 dossier `simu-tests-*`. Réserve A : le motif `simu-tests-*` est trop large. Un dossier factice que j'avais créé à ce nom a été supprimé. Un second `verifier` lancé en parallèle effacerait les copies du premier. Je l'ai déduit du code, je ne l'ai pas lancé. Il vaudrait mieux un préfixe propre au jeu, ou ne retirer que les dossiers anciens.
5. Réserve B : le ménage de `Depot.cs` repose sur `ProcessExit`. Cet événement ne se déclenche pas si le processus de test est tué ou plante. C'est l'explication probable, je ne l'ai pas vérifiée.

`git status` est vide et `./simu nettoyer` est passé. Seul mon rapport est ajouté.

---
Note du CEO : réserve A acceptée en l'état (le préfixe `simu-tests-` n'est utilisé que par ce jeu ; deux `verifier` en même temps ne se font pas). À reprendre par `tech-outils` si un jour on lance des vérifications en parallèle.

### qualite-verificateur-2-2a2

VERDICT : ACCEPTÉ AVEC RÉSERVES. Rapport : /home/user/jeu-gestion-foot/qualite/rapports/2026-12-11-etape-2-tache-2-2a2.md. `git status` est vide (mon rapport mis à part) et `./simu nettoyer` est lancé.

1. **Valeurs visées** : toutes conformes, lues dans les journaux de la graine 1.
   - s29 : 0,55 m au pas 17 et 1,78 m au pas 60, B4 devant le porteur.
   - s29-loin : 9,00 m au pas 30, motif « placement ».
   - s30-pressing-1 : B4 reste en (57 ; 0), motif « cadrage ».
   - s30-coupe : B4 est en (62 ; 0) au pas 14 (-0,07 m au pas 13).
2. **Mutation** : sur une copie hors dépôt, j'ai neutralisé la note « couper ». Le test `S30_Coupe` échoue, avec 11 autres. Les échecs « seuils.md introuvable » viennent de la copie, pas du code.
3. **Trois changements hors rôle** : sans effet de bord. La durée de course déplacée est le même calcul. J'ai comparé les 60 situations avant et après (worktree sur HEAD~2). Seules s14-courte, s14-longue, s22, s24, s26, s27, s27-engagement changent, plus les 4 nouvelles, comme annoncé.
4. **S26** : les 12 premiers événements sont identiques (hors-jeu, ballon mort, passe `hors_jeu`, coup franc, remise au pas 66), donc le constat écrit tient. Mais le motif de T12 (« aucun joueur libre à 8 m, inchangé ») est faux pour la suite : A10 attaque B4 après le pas 110, d'où 20 événements au lieu de 16. T12 est à corriger.
5. **Six `*-pressing-1`** : seuls le nom et `effort_pressing` à 1 les distinguent de leur base. Les empreintes de s05-* et s06-* sont inchangées.
6. **Match 42** : même empreinte au rejeu (`5b0f.ac0e.8649`), 23 buts (B 17, A 6). Au pas 16, B6 cadre le porteur A9 à 7,9 m. Sur 7 991 pas avec un défenseur désigné : aucun doublon dans une équipe, 2 demi-tours, aucun cadrage immobile. Rien d'aberrant.

Réserves :
- R1. Le commit « Fiche de suivi… » (450ed07) contient tout le code ; le commit 2.2a2 ne contient que le rapport. L'historique est trompeur, sans effet sur le code.
- R2. T12 à corriger par `design-technique` : le constat de S26 est inchangé mais la suite change.
- R3. 74 tirs pour 23 buts (31 %), et SOU-C4a passe au rouge : à signaler à `design-equilibrage`.
- R4. Le rapport de l'auteur écrit « le 10 bleu » ; c'est A10 (rond).

---
Note du CEO : R1, erreur du CEO (un `git add -A` fait pendant que le code de 2.2a2 attendait d'être commité). Leçon : commiter le code d'une tâche avant tout autre commit.

## 2026-12-12 : etape 2 tache 2 2b

### qualite-verificateur

VERDICT : accepté avec réserves

ÉCARTS :
- jeu/donnees/situations/s36.json (champ description) : elle écrit « alignement pour le 3, le 4 et le 5 ». Le journal de `./simu situation s36 --graine 1` donne « placement » pour le 5. Le 2 et le 5 sont latéraux, déjà à u = 32,875, et R77 ne les déplace pas. Le rapport dit pourtant avoir récrit cette description. Elle est fausse avec le code actuel et avec le rapport. À corriger : le 5 porte « placement ».
- Aucun autre écart entre le code et le texte. Fichiers lus : LaLigneLeMarquageLaCouverture.cs et, pour l'ordre, DecisionDesJoueurs.cs:387-473.
  - R77 (LaLigne…:64-68, DecisionDesJoueurs:391-394) : u du meneur pris après R23 et R24, membres alignés, meneur inchangé. Conforme.
  - R78 (LaLigne…:81-106) : X est l'adversaire de champ, hors porteur, le plus proche de T après R77. Le plus petit numéro l'emporte à égalité. Le rayon, le point M et k sont conformes. Au cran 1 (k = 0), pas de marquage. Un membre de la ligne ne change que v. Le défenseur désigné est exclu. Conforme.
  - R79 (:120-144) : T0 est la cible du désigné après R77, sans R78. Le partenaire est le plus proche de T0 mesuré depuis sa cible après R78, à égalité le plus petit numéro. Un membre de la ligne ne change que v. Conforme.
  - R29 : R21, R23, R24, R77, R78, R79, puis R75 en dernier, puis le terrain. Le motif est celui de la dernière correction qui a déplacé la cible (DecisionDesJoueurs:444-449 et LaLigne…:143). Conforme.
  - Ballon mort : R79 est sautée (DecisionDesJoueurs:457), R77 et R78 s'appliquent. Conforme.

Nombres s36, s37, s38 (journal relu avec un script) :
- s36 : numéros 2 à 5 en x = −19,63, soit u = 32,87. Empreinte 3dbb.9be5.cce1. Motifs : 2 et 5 « placement », 3 et 4 « alignement ». Conforme au rapport et à la spécification (32,875).
- s37-serrage-1 : A7 reste en (−12,5 ; 0), soit (40 ; 0), motif « placement ». Conforme.
- s37-serrage-5 : A7 en (−15,49 ; −2,27), soit (37,01 ; 2,27), au pas 16, motif « marquage ». Conforme.
- s38 : A7 en (−9,5 ; 0), soit (43 ; 0), au pas 14, motif « cadrage ». A8 en (−12,5 ; 5), soit (40 ; −5), au pas 18, motif « couverture ». Conforme.
- La commande `./simu situation` n'affiche pas ces positions. Elles se lisent dans le journal ou la page. Les lignes « COMMENT VÉRIFIER » du rapport (par exemple « x = −19,63 ») ne sont donc pas visibles dans la sortie texte seule.

Tests recalés (git show 3a717d9, huit fichiers de tests existants) : aucun affaibli.
- Les tolérances ne bougent pas. Les InRange ne sont pas touchés. EgalAUnCentimetre garde sa précision (2800 → 2500, 3640 → 3250, 1960 → 1750, valeurs de la spécification).
- Aucune assertion n'est retirée. Les seules suppressions sont des valeurs remplacées : empreintes, pas 81 → 78, 103 → 100. Les assertions du rapport sont toutes présentes dans le diff.
- Remplacement dans TestsDeNettoyer, TestsDesSituations et TestsDuMoteurAgents (« marquage » → « elimine » : le cas « motif non accepté » reste testé).
- Dans R88_LuEtNonLu (TestsDuPlacement), `serrage_marquage` est remplacé par `agressivite_duel` comme réglage non lu. C'est obligatoire, puisque `serrage_marquage` est désormais lu. Le test garde son sens.
- `SansMarquage` (TestsDuBallonJoue) met le marquage au cran 1 dans les tests R58 et R66. Cela change le scénario, pas l'assertion. Cela masque le marquage sur ces cas. Le comportement « marquage + égalité » n'y est plus couvert, mais les nouveaux tests s'en chargent.

POINTS À VALIDER :
1. Motif du 5 dans S36 : ce n'est pas le rapport qui contredit la spécification, c'est la consigne du CTO. R29 et sa précision (« un membre aligné et rien d'autre porte alignement ») donnent « placement » au 5. L'auteur a raison. Il reste à corriger s36.json (voir ÉCARTS) et la consigne.
2. Mise en place, seule R77 joue : choix. La spécification ne parle que du ballon mort, et les adversaires ne sont pas encore posés.
3. Tireur d'une remise marquable : choix, cohérent avec « autre que le porteur ». À noter : la spécification (R78) ne tranche pas.
4. Partenaire de la couverture, y compris un joueur qui court vers le ballon : c'est la lettre de la précision de R79 (« un joueur de champ qui décide »). Choix, mais il peut laisser personne couvrir. À signaler à `design-tactique`.
5. X plus près de son but que 2 m, M devient le centre du but : choix, la spécification est muette. Cohérent avec le cadrage.

RÉSERVES :
- La description de s36.json est à corriger avant de clore la tâche.
- Le rapport dit que T12 est inexact pour S04, S28 et S24. C'est à reporter dans la spécification par `design-technique`.
- SOU-C4a est à transmettre à `design-equilibrage`.
- Je n'ai pas écrit de fichier dans qualite/rapports/, parce que la consigne demandait ce format de réponse directe.
- `./simu nettoyer` est fait.

---
Suite donnée par le CEO : description de s36.json corrigée (le 5 porte « placement »), 977 sur 977, empreinte de s36 inchangée.

## 2026-12-13 : board controles sans source

### chef-bon-sens

POSITION : ni A, ni B, ni C tout de suite. D'abord corriger le défaut de contact déjà connu (R58, joueur surpris) et remesurer. Ensuite, C maintenant, A plus tard. B seulement en version gratuite.

POURQUOI :
1. **Le 43 % est un symptôme, pas la cause.** 530 contrôles « après interception » dans un seul match, c'est énorme : il n'y a que 1 307 passes. La spec le dit déjà sous R58 : 230 passes au sol sur 1 100 sont touchées par un presseur dans les 0,2 s, même dans son dos. Le repère réel est d'environ 3 % (R19). Le cas typique est chiffré (presseur de face à 0,77 m, ballon à 14,87 m/s) : p = 0,562, donc 44 % de ratés, exactement le taux observé. On mesure le contrôle de ballons que, dans le vrai football, personne n'aurait touchés. Si on règle R59 maintenant, on corrige le mauvais étage, ce qui est contraire au principe. Les 64 % de passes reçues viennent en partie de là aussi.
2. **Le principe, lu à la lettre, n'est pas tenable. Lu correctement, il l'est.** Il demande une source pour le *comportement* reproduit, pas pour chaque coefficient. Pour le contrôle, ce comportement est sourcé (coaching, D3 et D10 : contrôle lourd = pressing). Les valeurs (0,95, −0,25…) relèvent d'un raisonnement, comme les 0,4 m de `rayon_surpris`, déjà acceptés sur ce modèle. Il faut l'écrire noir sur blanc. Sinon, chaque paramètre sans source bloquera le moteur.
3. **La question oublie une piste évidente, gratuite.** StatsBomb publie des données ouvertes gratuites (dépôt public, sans compte), avec des événements « Miscontrol » et des réceptions marquées incomplètes. C'est un souvenir de ma part, pas une lecture : l'index des recherches n'en parle pas. Si c'est confirmé, on peut compter soi-même les contrôles ratés pour 100 réceptions sur quelques compétitions. Cela ferait de B une option à 0 €. Les licences pro d'Opta ou de Wyscout se négocient sur devis. Je n'ai pas leur prix, mais ce n'est pas un produit à 200 € par mois. B payant : non.

RISQUE PRINCIPAL : après la correction de R58, le taux de ratés reste haut et on a perdu une itération. C'est un risque réversible : la tâche 2.2 est déjà décidée, rien n'est jeté. Le risque inverse est pire : on baisse les malus de R59 pour masquer le défaut de contact, puis on les remonte quand R58 sera corrigé. Deux réglages faux empilés.

CONDITIONS :
- Ordre fixé : la tâche 2.2 (joueur surpris) est codée, puis le match 42 et un lot de matchs sont rejoués avant toute retouche de R59.
- Le compteur sépare les contrôles « après contact de départ » (moins de 0,4 s) des vraies interceptions, pour que Raphaël voie lui-même d'où viennent les ratés.
- Chaque valeur de R59 est marquée « raisonnement, sans source » dans la spec, avec la source qui permettrait de la revoir.
- La Recherche vérifie les données ouvertes de StatsBomb (existence, compétitions couvertes, événements disponibles). Elle compte les contrôles ratés pour 100 réceptions et range le résultat comme repère de plausibilité, pas comme cible.
- Plus tard, A remplace le tirage par des causes modélisées. C'est le bon objectif, mais pas le premier pas.
- Ce que Raphaël vérifie : avant et après R58, la part des passes touchées au départ (cible de signal : quelques %), puis le taux de contrôles ratés après interception sur la nouvelle base.

CE QUI ME FERAIT CHANGER D'AVIS : si, une fois R58 corrigé, les passes touchées au départ tombent vers 3 à 5 % et que les contrôles ratés après interception restent au-dessus de 30 %, R59 est vraiment en cause : je passe alors à C immédiatement, puis A. Et si les données ouvertes n'existent pas ou n'ont pas ces événements, B tombe entièrement.

CONFIANCE : forte sur le diagnostic (le chiffre 0,562 de la spec colle au 43 %), moyenne sur les données ouvertes (à vérifier).

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md, /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (R58, R59, R60), /home/user/jeu-gestion-foot/recherche/statistiques/04-passes-controles-choix.md. À noter pour la mémoire : aucune mention des données ouvertes de StatsBomb dans /home/user/jeu-gestion-foot/recherche/ (vérifié par une recherche dans les fichiers, 2026-12-13).

### chef-bon-sens (Tour 2, lancé sur Opus)

DÉSACCORDS :
- **Moi-même, au tour 1.** Mon diagnostic était faux sur un point. J'attribuais les 43 % au défaut de R58 (p = 0,562). Or R58 est déjà fusionné, et les 43 % sont mesurés après la correction. Je le retire.
- **chef-game-director** veut qu'on puisse attribuer plus de 30 % des ratés à une cause visible en revoyant l'action. Raphaël ne peut pas mesurer ça à la main sur des centaines d'actions : c'est un critère invérifiable. De plus, l'orientation du corps ne se voit pas sur des points en 2D tant qu'on ne la dessine pas. Elle doit être affichée, sinon elle n'est pas « visible ».
- **chef-recherche** (au moins 1 000 « Miscontrol » par condition) et **chef-cto** (au moins 500 au total) donnent deux seuils sans aucune base. Il faut en retenir un seul, écrit comme un raisonnement.
- Aucun membre n'a vérifié ce qu'il affirme sur les données ouvertes (StatsBomb, Wyscout CC BY 4.0) ni sur les prix des fournisseurs (Wyscout, Opta). Moi non plus. Tout cela reste à vérifier.

CE QUE JE CONCÈDE :
- **chef-avocat-du-diable** a raison, et les faits du CEO le confirment : le contrôle du receveur ne pèse que 13 % des pertes (73 sur 543). Le gros du problème, ce sont les 321 passes coupées en route : c'est un problème de choix de passe et de défense, pas de contrôle. Corriger R59 ne ramènera pas les passes reçues de 64 % à 80 %. Il faut le dire à Raphaël pour qu'il n'en attende pas autant.
- **chef-recherche** a raison sur les définitions. Chez nous, un « raté » est un ballon qui part à 2 m. Chez les fournisseurs, c'est une perte de balle. Tant qu'on n'a pas aligné ces définitions, aucune comparaison ne vaut rien.
- **chef-cto** a raison sur deux points. Remplacer le raté au hasard par un ballon qui garde sa direction est un petit changement, sans dépendance, qui se corrige facilement. Et toucher au malus de −0,25 déplacera les buts.
- **chef-moneymaker** a raison de garder une exception : un paiement unique de moins de 50 €, avec usage commercial autorisé, se défend.

POSITION FINALE : modifiée, à cause du fait du CEO qui remplit ma propre condition. Les passes au sol touchées dans les 0,4 s sont tombées à 4,4 %, dans ma fourchette de 3 à 5 %. Les contrôles ratés après interception restent à 43 %, au-dessus de mon seuil de 30 %. R59 est donc vraiment en cause, en particulier le malus de −0,25. Comme je l'avais annoncé, je passe à C, puis A.

Une limite à mon propre seuil : les passes lobées touchées restent à 27,5 %. C'est un signal à part, à ne pas mélanger avec R59.

Il ne faut pas retoucher les valeurs actuelles sans source. Ce serait viser un chiffre.

VOTE : **C → (B gratuit + raté physique, en parallèle) → A.**
1. **C, tout de suite.** Chaque valeur de R59 est marquée « raisonnement, sans source » dans la spec. On ne change aucune valeur.
2. **En parallèle :**
   - la Recherche définit la mesure (perte au premier contact) et vérifie la licence et la couverture des données ouvertes ;
   - la technique écrit le script de comptage ;
   - le raté devient physique : le ballon garde une part de sa vitesse, dans sa direction.
3. **A.** On réécrit la formule cause par cause, quatre causes au plus. Pour chaque cause, le sens est sourcé par le coaching ; l'ampleur vient des données ouvertes, sinon elle est marquée « sans source ».
4. **Ce que Raphaël vérifie :** le banc d'essai de la même passe jouée 1 000 fois. Il contrôle que le taux de raté monte avec chaque cause, sans viser de total. Il lit aussi le tableau des données réelles contre le moteur, par condition.

B payant : rejeté, sauf un paiement unique de moins de 50 €.

Sujet à poser à part : la ventilation des 321 passes coupées en route. C'est là que se trouvent les pertes de balle.

Fichiers lus :
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/tour-1-assemble.md

Je ne me suis appuyé sur aucune mémoire utilisateur.

## 2026-12-13 : board methode etape 2

### chef-bon-sens

### Tour 1 : position, sans voir les autres

POSITION : A, avec une précision : « protéger l'axe devant le but » passe en premier, et c'est un principe manquant, pas un réglage. Dit comme ça, A et B sont presque la même chose.

Base de ma réponse : la fiche seule. Je n'ai ouvert ni le suivi des étapes ni les décisions citées.

POURQUOI :
1. Les 54 buts ne sont pas un chiffre à ajuster. Sur 155 tirs, aucun n'a de défenseur entre le tireur et le but. Il manque une règle, et elle est déjà en tête de la liste de A. B la formule comme « régler la cause des 54 buts », ce qui revient à viser un chiffre et contredit le principe du 12 décembre.
2. La méthode C corrige des symptômes d'un système incomplet. La passe de 1:27 vient d'une correction précédente (2.2e). Ajuster une défense qui n'a ni duel, ni faute, ni tacle, ni jeu de tête, c'est régler des valeurs qui bougeront à chaque ajout. Les huit sous-tâches en trois jours en sont le résultat.
3. La décision est réversible. Si A se passe mal, on revient à C à la tâche suivante sans rien perdre.

RISQUE PRINCIPAL : arriver en 2.6 avec cinq principes empilés et un match encore absurde, sans savoir lequel est en cause. Les 3 cycles seraient alors brûlés à chercher, pas à corriger. Second risque : Raphaël ne peut pas vérifier le duel au sol sur un match à 54 buts, sa fiche de test devient illisible.

CONDITIONS :
- Écrire en une phrase la frontière entre « défaut de logique » (corrigé tout de suite) et « ajustement chiffré » (gardé pour 2.6). Ma proposition : un défaut de logique se décrit sans chiffre de match (« personne ne se place entre le ballon et le but », « le marqueur part 0,6 s après »). Si on a besoin de « trop de buts » pour le décrire, ça attend 2.6. Sans cette phrase, C revient par la porte de derrière.
- Fermer la liste des principes maintenant : axe, duel au sol et faute, tacle et dribble, jeu de tête, mesures. Tout ajout passe par Raphaël. « Tous les grands principes » sans liste n'a pas de fin.
- Le retard de 0,6 s du marqueur est à traiter comme un défaut de logique probable de 2.2h, donc vérifié tout de suite, séparément de l'axe.
- 2.0b (seuils réels fautes, duels aériens, tacles) fini avant 2.3, sinon on code sans source.

CE QUI ME FERAIT CHANGER D'AVIS :
- Vers B : si, une fois l'axe protégé et le marqueur vérifié, le match reste impossible à regarder pour tester la suite. Alors on s'arrête jusqu'à ce que la cause soit trouvée.
- Vers C : si le CTO montre que les principes restants sont indépendants entre eux. J'en doute pour une défense.

CONFIANCE : moyenne. Forte sur le rejet de C. Moyenne sur le reste, parce que l'attribution du saut à 2.2h est une opinion du CTO (« pense que »), pas une mesure.

PROPOSITIONS LIBRES :

1. Relevé de signaux à graines fixes après chaque tâche.
   - Quoi : après chaque principe ajouté, le match 42 et un petit lot de 100 matchs sur les mêmes graines, cinq ou six chiffres notés dans un tableau (buts, tirs, distance médiane, tirs sans défenseur devant, fautes, duels). On note, on ne corrige pas.
   - Intérêt réel : en 2.6, on sait quelle tâche a fait bouger quoi. C'est ce qui rend A sûr.
   - Coût : environ 8 minutes de machine par relevé (au prorata de 1 300 matchs en 1 h 45), presque aucun token.

2. Un test automatique pour chaque défaut de logique corrigé.
   - Quoi : la passe de 1:27 et « le receveur visé n'attend pas » deviennent des tests permanents.
   - Intérêt réel : 2.2e a montré qu'une correction en casse une autre, et c'est Raphaël qui l'a vu à l'œil. Ça ne tiendra pas avec cinq principes de plus.
   - Coût : une tâche de code pour la mise en place (130 000 à 330 000 tokens), puis un petit supplément par correction.

3. Écrire les critères du verdict de fin de prototype avant de lancer 2.6.
   - Quoi : ce qu'on doit observer pour continuer à 22 agents, et ce qui déclenche le repli par zones, fixé par écrit avant de voir les chiffres.
   - Intérêt réel : c'est la seule décision lourde et peu réversible de l'étape. Si on l'écrit après, on la justifiera avec ce qu'on a obtenu.
   - Coût : un comité restreint (CTO, Recherche football, Qualité), pas un board complet.

Remarque de coût, hors propositions : cette question de méthode est réversible et coûte environ 1 million de tokens en board complet, soit 3 à 7 tâches de code. Un comité de trois ou quatre chefs aurait suffi.

### Tour 2 : débat et étude des propositions

CHEF BON SENS, board du 2026-12-13, tour 2

Sources lues : la fiche et le document du tour 1 en entier. Rien d'autre ouvert (ni suivi des étapes, ni code, ni mémoire). Tout ce qui suit repose sur ces deux fichiers.

##### DÉSACCORDS

**Désaccord 1, le retard de 0,6 s du marqueur. Je donne raison à Recherche, contre le CTO, Opérations, Moneymaker, le Game Director et contre ma propre réponse du tour 1.**
- Le board a retenu le 13 une réaction de 0,7 s. Un marqueur qui part 0,6 s après son joueur est donc dans la règle qu'on vient de poser.
- Personne n'a mesuré que ce retard est un défaut. Le CTO écrit lui-même « je pense » et « ce n'est pas prouvé ». Cinq chefs, moi compris, l'ont classé « défaut de logique » sur cette seule opinion.
- Le « corriger en route » sans source, c'est rendre le défenseur plus rapide qu'un humain pour masquer un placement absent. C'est le mécanisme de la passe de 1:27.
- Ce que je garde de ma position : le diagnostic sans modification de code proposé par le CTO se fait quand même. S'il montre que le marqueur attend autre chose que son temps de réaction (un bug), on corrige. Sinon on n'y touche pas, et on regarde après l'axe.

**Désaccord 2, le point d'arrêt après l'axe. Oui, avec l'Avocat, le CMO et Opérations, contre ceux qui enchaînent.**
- Le CTO le justifie lui-même : un tacle ou un duel ne se vérifie sur le Mac que si un défenseur est entre le porteur et le but. Enchaîner sans regarder contredit son propre argument 3.
- Ce n'est pas une étape de plus. C'est le critère « terminé » de la tâche axe : sur le match 42, Raphaël voit des défenseurs dans le cône au moment des tirs. Aucun seuil de buts.
- Garde-fou contre le risque d'Opérations (B qui redevient C) : une seule reprise autorisée. Si le comportement n'est toujours pas visible après, arrêt pour diagnostic et décision de Raphaël, pas une troisième correction.

**Désaccord 3, la fiche 2.2g + 2.2h avant tout nouveau code. Production a raison, à une nuance près.**
- Aucun code moteur nouveau avant cette fiche. 2.2h est précisément la tâche soupçonnée du saut à 54 buts. Construire dessus sans l'avoir regardée, c'est refaire 2.2e.
- La nuance : ce qui ne touche pas au moteur ne doit pas attendre. La recherche sur l'axe, le diagnostic sans code du CTO, l'inventaire des principes et la vérification de la vitesse du lot peuvent partir tout de suite.

**Désaccord 4, qui tranche la frontière. Ni le CTO seul, ni Raphaël au cas par cas.**
- Moneymaker a tort de la confier au CTO seul : le CTO est juge et partie (c'est son hypothèse qu'on classe), et la frontière applique un principe de Raphaël.
- Raphaël à chaque anomalie serait un goulot, Production l'a montré.
- Forme proposée : Raphaël valide la phrase une fois. Le CTO classe chaque cas et l'écrit dans la fiche de mission. En cas de doute, 2.6 (règle d'Opérations). Raphaël peut reclasser ce qu'il voit à l'œil.
- La phrase, en fusionnant la mienne et celle de l'Avocat : « défaut de logique = un comportement qu'aucun vrai joueur n'aurait, visible sur un seul match, descriptible sans chiffre de match ; ajustement = un écart de fréquence sur un lot ».

**Affirmations qui ne reposent sur rien**
- CTO : « tout le saut vient de 2.2h ». Non mesuré, il le dit lui-même.
- Recherche, Moneymaker, Opérations et moi : tous nos coûts de lot (« 100 matchs en 8 minutes », « quelques secondes ») partaient de 1 300 matchs en 1 h 45. Le suivi dit 100 matchs en 1 h 45. Ces coûts sont faux d'un facteur 13 environ.
- Moneymaker : « 0,1 à 0,2 vente par liste de souhaits » et « 200 à 500 listes par mois ». Règle de pouce sans source. À ne pas reprendre dans une décision.
- Vision : « défaut fréquent chez les concurrents » (moteur sourd aux consignes). Pas de source.
- CMO : « ce qu'on ne garde pas maintenant est perdu ». Exagéré si les graines sont déterministes et les versions conservées ; je ne l'ai pas vérifié.
- Game Director (P10) et lui-même le dit : on ne sait pas si le moteur lit des consignes tactiques à l'étape 2.
- Avocat : le scénario « 30 buts, trois causes enchevêtrées » est un scénario, pas un constat. Son objection reste valable comme risque.

##### CE QUE JE CONCÈDE

- À Recherche : le 0,6 s (voir désaccord 1). J'avais écrit « défaut de logique probable » sans source.
- Au CTO : ma proposition de relevé sur 100 matchs était mal chiffrée. À 1 h 45 les 100 matchs, ce n'est pas tenable à chaque tâche.
- À l'Avocat : A tel que je l'ai voté ne disait rien du point d'arrêt ni du comptage des cycles. Ce sont de vraies lacunes.
- À Recherche et Production : ma liste « fermée » du tour 1 (axe, duel, tacle, tête, mesures) était une liste de gestes. Je ne peux pas dire qu'elle est complète sans inventaire.
- À Production : la fiche 2.2g + 2.2h d'abord.

##### POSITION FINALE

A maintenue, modifiée sur trois points :
1. Le 0,6 s sort de la liste des défauts à corriger en route (argument de Recherche : cohérent avec la réaction de 0,7 s retenue).
2. Un point d'arrêt visuel après l'axe (argument de l'Avocat, renforcé par l'argument 3 du CTO).
3. Le relevé de signaux passe à un format petit tant que le lot n'est pas réparé (correction de fait du CTO).

L'écart restant entre A et B est nul en pratique : même première tâche, même point d'arrêt. Je garde l'étiquette A parce que B formule la tâche comme « régler les 54 buts », ce qui vise un chiffre.

##### VOTE

**A**, sous cette forme précise, dans l'ordre :
1. Fiche commune 2.2g + 2.2h passée par Raphaël. En parallèle, sans code moteur : recherche sur l'axe avec inventaire des principes, diagnostic sans code du match 42, vérification du chiffre du lot (100 ou 1 300 matchs).
2. Phrase de frontière validée une fois par Raphaël ; liste des principes de l'étape 2 fermée et validée par lui.
3. Tâche « protéger l'axe et le but », avec sa source. Critère « terminé » : des défenseurs visibles dans le cône sur le match 42. Une reprise au plus.
4. Le 0,6 s : non touché, sauf bug démontré par le diagnostic ou source contraire.
5. 2.0b avant 2.3, puis 2.3a-b, 2.3c, 2.4, 2.5. Un relevé de signaux après chaque principe, noté, jamais visé.
6. Avant 2.6 : critères du verdict et comptage des 3 cycles écrits ; un lot de référence qui ne compte pas dans les cycles.

Ce qui me ferait passer à B : après l'axe et une reprise, toujours pas de défenseur dans le cône.

Mise en garde de budget : sept propositions sont des outils (P2, P7, P9, P11, P12, P13, P14). À 130 000 à 330 000 tokens la tâche, tout prendre coûte 1 à 2 millions de tokens avant d'avoir codé un seul principe. Je recommande trois tâches d'outil, pas sept : P14, puis une tâche commune P12 + P2 + cône de P11 (même calcul : qui est dans le cône au moment du tir), puis P7.

##### PROPOSITIONS

- **P1 : oui si** c'est une seule page courte (8 lignes au plus), tenue par le CEO, fusionnée avec la planche de la Direction artistique. Deux listes, c'est une de trop.
- **P2 : oui** pour le match témoin fixe, coût nul, le match 42 joue déjà ce rôle. **Oui si** l'extraction automatique sort du même outil que P12, pas d'une tâche séparée.
- **P3 : oui si** c'est la même ligne que P1 (graine, minute, version), pas un troisième carnet. Coût nul.
- **P4 : oui.** Rien à vendre avant le verdict.
- **P5 : oui si** c'est une question posée à Raphaël au verdict, pas un critère qui déclenche seul le repli. « Montrable » est un jugement, pas une mesure.
- **P6 : oui si** P7 existe au moins en version minimale. Sinon une régression se voit plus tard, et on ne sait plus quelle sous-tâche l'a causée.
- **P7 : oui**, en version réduite d'abord : les défauts déjà vus (1:27, receveur qui attend, porteur bloqué de la graine 18) rejoués à chaque fusion. La banque de scènes scriptées de Vision vient après, une scène par principe.
- **P8 : oui.** Question réversible, 1 million de tokens. Comité de trois ou quatre chefs. Raphaël garde le droit de convoquer le board complet.
- **P9 : oui si** c'est le même fichier que P16 avec des colonnes en plus. Reconstituer 2.0 à 2.2 peut attendre.
- **P10 : oui si** on le place à la première étape où le moteur lit vraiment des consignes. On ne sait pas si c'est le cas à l'étape 2. Aujourd'hui : une ligne dans le plan, coût nul.
- **P11 : oui si** on le limite d'abord au cône de tir, livré avec la tâche axe : c'est ce qui permet à Raphaël de vérifier le point d'arrêt sans lire un tableau. Le fil marqueur-marqué et le repère de réaction ensuite, si le besoin se confirme.
- **P12 : oui**, corrigé : match 42 plus 10 à 20 graines fixes tant que le lot prend 1 h 45 pour 100 matchs. Les 100 matchs reviennent quand P14 est fait.
- **P13 : non pour l'instant.** Avec des graines fixes, comparer la version avant et la version après une fusion donne déjà le « avec et sans ». Un interrupteur par règle ajoute des chemins de code à tester. Oui si le CTO montre un cas que la comparaison avant/après ne couvre pas.
- **P14 : oui, en premier**, après avoir vérifié le chiffre en lisant le suivi. Si c'est 100 matchs en 1 h 45, les cycles de 2.6 sont impraticables. Critère : même empreinte sur les mêmes graines. Réserve : une partie du ralentissement peut être légitime (calculs ajoutés), le retour à 10 minutes n'est pas garanti.
- **P15 : oui.** Seule décision lourde et peu réversible de l'étape. À écrire avant de voir les chiffres, en comité restreint, validée par Raphaël.
- **P16 : oui si** on sépare deux choses : l'inventaire (comparé aux règles déjà dans le moteur, dont la couverture de 2.2b citée par le CTO) et la décision de ce qui entre dans l'étape 2, prise par Raphaël. Chaque principe retenu a une source et un critère visible. Sinon « tous les grands principes » n'a pas de fin.
- **P17 : oui si** non bloquant pour l'axe et après consultation de l'index des recherches. « 0 sur 155 » est absurde sans repère ; le repère servira en 2.6.
- **P18 : oui si** le CEO a le vrai chiffre par tâche. Une colonne d'estimations ne vaut rien.
- **P19 : non maintenant.** Rien à faire avant le verdict, donc rien à décider. À reposer après, sans les chiffres de listes de souhaits non sourcés. Les frais de boutique restent une décision de Raphaël.

## 2026-12-13 : controles rates

### qualite-verificateur

VERDICT : ACCEPTÉ pour le code et les réglages ; la spécification sous R59 est à mettre à jour (point 1).
LANCÉ PAR MOI : `./simu verifier` = « TOUS LES TESTS PASSENT (1160 sur 1160) » ; `./simu banc controle` = ratés 6, 19, 26, 18, 525, trois lignes « conforme » (comme annoncé) ; `./simu match --graine 42` = `5bb6.6063.391a`, 46008 pas, 5644 événements ; graine 18 = `a665.fcd6.6545` (attendus tenus) ; `controle_rate.py` = « RÉSULTAT : aucun écart » ; `passes_coupees.py` match 42 : sol, perdues derrière 6, vraies 110 ; `controles_du_match.py` : 155 tirs, 54 buts (27 à 27), réceptions ratées du visé 17 sur 1 379. Tout correspond aux rapports.
2.2h conforme à la spec : une seule ligne de code (`CourseAuBallon.cs`, reste de réaction du visé mis à 0 tant que sa frappe est en cours) ; les autres joueurs, partenaires compris, gardent 0,7 s ; un seul exemplaire du calcul ; un interrupteur réservé aux tests prouve la non-régression (70 situations).
Aucun test sur un total de match : j'ai relu `TestsDuReceveurVise.cs` et `TestsDuControleRate.cs` ; seuls des pas précis et des positions de situations sont vérifiés (le « 70 » compte des situations, pas des buts). Banc : inégalités de sens, aucun total.
B4 dans s47 : justifié. A10, visé, part dès la frappe et fait 3,17 m avant le contact au lieu de 1,5 ; B4 suit le point de contact pour garder 1 m. Je l'ai vérifié sur le journal de s47 : pression 0,7508, chance 0,0125, soit les valeurs voulues par la spec, donc la cause « pression » est conservée. Le banc donne toujours 18 ratés.
POINT 1 (à reprendre, `design-technique`, pas le code) : sous R59 la spec (lignes 1201, 1230, 1235) cite encore B4 en (61 ; 0) puis (59,5 ; 0), 9,76 m/s et le pas 32 ; le moteur donne (57,83 ; 0) et 10,27 m/s (sortie de `./simu banc controle`). Le développeur l'a signalé lui-même.
POINT 2 : Raphaël ne peut pas vérifier tout seul « 6 perdues derrière le receveur » : la définition (contact adverse au-delà du point visé) est à lui faire valider ; mon compteur donne 157 avant, le CEO 51.
54 buts / 155 tirs : je les retrouve exactement. Autre cause possible que celle du CEO, non prouvée (je n'ai pas relancé la défense) : passes 1 336 → 1 596, donc plus d'attaques menées jusqu'au bout. 2.2g et 2.2h ne touchent ni tir ni gardien dans ce que j'ai lu ; je ne vois pas de cause dans ces deux tâches.
Règles fixes : aucun vrai nom vu dans les fichiers lus ; le moteur produit le résultat ; aucun total visé. Fichiers du jeu non modifiés ; seul mon rapport est écrit.

## 2026-12-13 : defense de l axe

### qualite-verificateur

### Tour 1

1. VERDICT : ACCEPTÉ (réserves non bloquantes, points 4). Tout ce que le rapport de `tech-moteur-ia` annonce, je l'ai refait et je l'ai retrouvé à l'identique.
2. LANCÉ OU LU : `./simu verifier` = 1 211 sur 1 211, 0 échec. `./simu match --graine 42` = `e872.1582.08ea`, bloc « Défense des tirs » : 134 tirs sur 142 sans défenseur dans le triangle (94,4 %), 33 tirs contrés, 0 tir hors surface. `--graine 18` = `3819.d398.ac05`. Règles éteintes (`axe.distance_danger` à 0, sur une copie de `jeu/` dans /tmp, le code du dépôt n'est pas touché) : graine 42 = `5bb6.6063.391a`, graine 18 = `a665.fcd6.6545`, comme annoncé.
3. SITUATIONS (positions lues dans les journaux, graine 1, comparées à `proteger_axe-sortie.txt`) : S49 A4 en (16,33 ; 8,90) `cadrage`, posé après le pas 21 ; S50 A4 et A5 en (7,47 ; ±0,85) `fermeture_axe`, posés après le pas 20 ; `s50-sans-axe` A4 (8 ; 7) et A5 (8 ; −7), `placement`, aucun mouvement ; `s50-cran-3` A4 (12 ; 0) `cadrage`, A5 (8 ; 0) `couverture` ; S51 A4 (18,14 ; 5,27) `cadrage`, A5 (14,25 ; 4,28) `couverture`. Tout tombe sur les valeurs de la spec (le signe de v est inversé par le repère du journal, valeurs absolues identiques). Aussi lu : `proteger_axe.py` relancé = « aucun écart » ; les 9 valeurs `axe.*` de `agents.json` portent toutes « SANS SOURCE » avec leur numéro de point (47 à 51, 54, 55) ; les tests de `TestsDeLaProtectionDeLAxe.cs` (noms lus, tous verts) couvrent R97 (entrée progressive, ballon mort, équipe qui a le ballon), R98 (S49, bande d'entrée), R99, R100 (S50, ballon excentré q = 0,275, deux fermeurs du même côté, nombre de fermeurs), R101 (S50 cran 3, S51, K près du but), symétrie B, valeurs refusées, non-régression.
4. ÉCARTS (aucun bloquant) : (a) lecture « 0 coupe R98 à R101 » acceptable, c'est ce qui permet de retrouver `5bb6.6063.391a`, mais la spec ne la dit pas de façon stricte (borne comprise) ; (b) `Couvrir()` (R79) n'écarte toujours pas le joueur envoyé au ballon ni l'éliminé : choix assumé pour garder l'empreinte éteinte, à décider par `design-tactique` ; (c) S52 non créée (attend les duels au sol) : normal ; (d) la spec garde ses mentions « à créer » et « pas encore dans `agents.json` » : à retirer par son auteur ; (e) S51 avec `base-442` : A5 est dans la ligne défensive, seul le « sans la règle » diffère ((16 ; 2,5) au lieu de (13 ; 2,5)) : déjà dit par l'agent, à noter dans le fichier de la situation ; (f) pas de commit (voulu : le CEO enregistre).
5. RETOUCHES DEMANDÉES : aucune bloquante. Non bloquantes : (d) et (e) ci-dessus, par leurs auteurs. Règles fixes : aucun vrai nom rencontré, aucun chiffre réglé pour atteindre une cible (le rapport donne les chiffres comme signaux), valeurs sans source marquées. Limite de ma vérification : je n'ai pas ouvert la visionneuse dans un navigateur (pages fabriquées avec `--sans-ouvrir`) ; le comportement des pastilles est établi par les positions du journal, pas à l'œil. Mes lancements ont écrit des fichiers dans `jeu/sorties/` (se vide avec `./simu nettoyer`).
6. SIGNAUX (a) et (b) : non demandés au vérificateur, réservés au CTO. Constat chiffré seulement : 94,4 % de tirs ouverts et 33 contrés se retrouvent à l'identique sur la graine 42.

## 2026-12-13 : mesures et cone

### qualite-verificateur

### Ce que j'ai réellement fait
- Lu la consigne et les deux rapports ; `git status` ; relu le diff de `visionneuse.js` et le début de l'essai Playwright.
- `./simu verifier` : 1171 réussis, 0 en échec.
- `./simu match --graine 42` : empreinte `5bb6.6063.391a` ; bloc « Défense des tirs » : 155 tirs, 0 : 155 ; tirs ouverts 155 sur 155 (100,0 %) ; contrés 1 sur 155 (0,6 %) ; hors surface 0 sur 155.
- `./simu match --graine 18` : empreinte `a665.fcd6.6545` ; 147 tirs, 0 : 146 et 1 : 1 ; ouverts 146 sur 147 (99,3 %) ; contrés 4 (2,7 %) ; hors surface 0.
- `./simu rejouer --graine 42 --sans-ouvrir` : « Identique au journal enregistré : OUI ». Essai `essai-cone-du-tir.js` (Chromium, Playwright) sur les graines 42 et 18 : TOUT EST BON. Case décochée par défaut, calque coupé = rien tracé, triangle tracé une seconde avant le tir, rien une seconde et un pas avant, aucune erreur dans la page. Répartition lue dans la page : graine 42 {0:155}, graine 18 {0:146, 1:1}, comparée tir par tir à un recalcul fait à part depuis le journal.

### Constats
1. Existence : tous les fichiers annoncés sont là (DefenseDesTirs.cs, TestsDeLaDefenseDesTirs.cs, essai-cone-du-tir.js, sections du LISEZMOI).
2. Complétude : trois mesures dans `match` et `lot` ; aucun seuil ajouté (fichier des seuils non modifié) ; calque à cocher, coupé par défaut, triangle en pointillé, contour épais sur les défenseurs de champ, gardien exclu. Écart connu et accepté : la consigne attendait « 146 et 9 » ; le CEO a retenu 155 sur 155 (état du pas d'avant), et le test épingle cette valeur.
3. Fonctionnement : tous les chiffres des rapports sont retrouvés à l'identique.
4. Règles fixes : moteur intact. Les seuls fichiers modifiés sont Commande, Lot, Mesures, Visionneuse (JS), tests, outils, LISEZMOI et la mémoire ; rien dans `src/Match.*`. Les empreintes sont inchangées. Aucune vérité cachée : la page n'utilise que les positions et les événements `tir` déjà reçus, et la légende n'affiche que l'équipe, le numéro, l'issue et le nombre de défenseurs. Aucune note n'est affichée. Pas de vrai nom (Équipe A / B).
5. Vérifiable par Raphaël : commandes à copier et résultat attendu fournis (`./simu match --graine 42`, `./simu rejouer --graine 18`, cocher « Cône du tir »). Je n'ai pas cliqué à la main dans une vraie fenêtre ; l'essai automatique sans fenêtre l'a fait pour moi.

### À reprendre
Rien de bloquant. Points à signaler, sans lien avec le verdict :
- Le thème sombre n'existe pas dans la page (un seul thème). Le contour noir sous blanc compense ; la consigne demandait « clair comme sombre », écart sans conséquence.
- `memoire/seances/2026-12-13-defense-de-l-axe/diagnostic-ceo.md` est modifié (hors de mon périmètre, probablement par le CEO pour corriger « 146 sur 155 »).
- Le tir sans trame d'avant (1 sur 3 958 dans le lot) est exclu des parts, et l'écran le dit.
- Je n'ai pas relancé `./simu lot --matchs 2` (3 911 sur 3 957 annoncés) : non vérifié.

## 2026-12-13 : passeur ligne

### qualite-verificateur

VERDICT : ACCEPTÉ, avec une retouche de texte (ligne 5).

1. Refait : `./simu verifier` (dans `jeu/`, dotnet 10.0.116) : 1066 réussis, 0 échec. `./simu match --graine 42` : `9efc.c089.77c1` (40998 pas) ; graine 18 : `03f0.3367.a8b5` (41948 pas, 4974 événements) ; `./simu rejouer --graine 42` : « Identique au journal enregistré : OUI ». Tout correspond au rapport du code.
2. Spec : `python3 specs/moteur-de-match/calculs/passeur_ligne.py` et `defense.py` finissent par « RÉSULTAT : aucun écart ». Les 11 tests de la spec sont dans `TestsDeLaLigneLueAuTemps.cs` (plus un [0]) ; leurs valeurs viennent du programme de la spec. Le comportement visé (repère 3 de la fiche 03) et la marge sans source sont signalés comme tels, au point 45.
3. Aucun test ne vise un nombre : je n'ai trouvé aucune assertion sur les passes coupées ni sur les buts, ni dans le fichier de tests ni dans le diff. Les 251 / 93 / 25 ne sont que le signal annoncé.
4. Règles fixes : rien de hors périmètre (lobées inchangées, test [8]) ; l'ancienne lecture n'existe que pour un test de non-régression (interrupteur hors du fichier de réglages).
5. Écart s20-adversaire : ACCEPTABLE. B4, 1 m devant A7, ne ferme plus la passe en retrait vers A4 (le ballon part dans l'autre sens) : A7 remet en retrait (note 0,0050) au lieu de conduire. C'est du football. Refait à la main : p = 0,95 − 0,072 − 0,15 = 0,728, et 0,0433 × 0,728 − 0,272 × 0,0975 = 0,0050. R49 reste prouvée par la même scène sans A4 (`TestsDuPorteur.cs`, l. 631-645). Écart documenté dans la description de la situation, les tests et la spec (l. 686 et 1593). À retoucher : la ligne 1406 de la spec (tableau des situations) dit encore « il conduit de côté » ; elle contredit la ligne 1593. Le choix reste à confirmer par design-technique.
6. Non refait : le détail du code (relu par chef-cto) et V(D) / Vadv de s20 (valeurs prises dans le test).
7. Pour Raphaël : lancer `cd jeu && ./simu verifier` (attendu : 1066 sur 1066) puis `./simu rejouer --graine 42` (attendu : « Identique … OUI »). Il reste à trancher le point 45 : (a) la marge de 0,3 s, (b) les vrais attributs des adversaires.

## 2026-12-13 : verification et reperes passes

### qualite-verificateur

Branche vérifiée : `etape-2-2-ballon` (contient 2.2c). Rapport rendu, mot pour mot :

VERDICT 2.2c (usure) : ACCEPTÉ avec réserves mineures.
VERDICT 2.2d (un défenseur au ballon, joueur surpris) : ACCEPTÉ avec réserves.
Je n'ai pas écrit de fichier dans qualite/rapports/ (consigne : rapport rendu dans ce message). La copie de travail /tmp/verif-2-2 est supprimée.

CE QUE J'AI LANCÉ (sur etape-2-2-ballon)
- `./simu verifier` : 1 030 sur 1 030 passent, comme annoncé.
- Graine 42 jouée deux fois : `af5d.9893.72f2` les deux fois, 42 736 pas, 5 523 événements. Conforme.
- Graine 18 : `10ed.38e1.5e97`, 44 498 pas. J'ai recalculé la plus longue possession depuis le journal : 77 pas (A11), très loin des 300 pas du critère « porteur bloqué ». Pas de blocage.
- s43-blocage-sans-usure : `c35e.ecc8.9c83` (graines 1 et 42). Conforme.
- s43 : à la graine 1, la valeur de la branche est `bae1.202c.d842`. Ce n'est pas `672b.70eb.092a`.
  - `672b…` est la valeur de la branche usure et la référence « avant » du test de non-régression. 2.2d la change légitimement : test mis à jour dans TestsDuBallonJoue.cs, ancien chiffre conservé comme référence.
  - L'annonce est donc exacte pour la référence « avant », et non pour la branche courante.
- Test de non-régression (k = 10, filtre éteint, rayon 1,0) : il existe, `NonRegression_Situations` et `NonRegression_Matchs`, dans tests/Match.Agents/TestsDesJoueursAuBallon.cs, lignes 234 à 266.
  - Il couvre 65 situations et les graines 1, 42, 43 et 2026, contre tests/references/empreintes-avant-joueurs-au-ballon.json.
  - Je l'ai relancé seul : 5 tests passent en 55 s, donc il tourne vraiment.
  - Le filtre s'éteint par `MoteurAgents.SansFiltreAvantLeReceveur`, sans toucher au fichier de réglages, comme la spec le demande.

CODE CONTRE SPEC
- R45 et R31 (usure) : conformes.
  - LePorteurDecide.cs : `PasDePossession` = pas + 1 − pas d'obtention.
  - L'usure vaut `usure × max(0, t − délai) × 0,1`, retirée de la note de la temporisation avant le bruit.
  - Elle compte depuis l'obtention : une conduite ne remet pas le compteur à zéro.
  - Pendant `controle.delai`, la décision n'a pas lieu, donc pas d'usure.
  - S40 inchangée (test dédié).
- R57 (CourseAuBallon.cs, `LesAdversairesEnvoyes`, vers les lignes 441 à 530) : conforme.
  - Candidats : adversaires de champ qui décident, réaction écoulée, avec un point d'accès.
  - Filtre strict sur l'abscisse sur la trajectoire (`FiltrePasse`), et non sur le u du repère d'équipe.
  - Pas de filtre si le visé n'a pas de point ou est encore dans sa réaction.
  - Classement : pas absolu, puis celui qui court déjà, puis la distance, puis le numéro, comme la spec.
  - k pris dans `chasse.k_interception`, refusé hors de 1 à 10 ou non entier.
  - Les non-retenus reprennent leur cible, et leur choix de course est vidé (`OublierLesChoixDeCourse`).
- R58 (LeBallonJoue.cs, `RayonDeContact`, lignes 708 à 718) : conforme.
  - Jamais surpris : le visé (ReferenceEquals), le passeur, le gardien (branche `_gardienPortee` à part), et le tir.
  - Réaction : `reaction_max × (1 − anticipation/100) − temps écoulé`, le pas de la frappe comptant pour le premier. À 50 d'anticipation, le joueur est surpris 3 pas. À 100, jamais.
  - Rayon surpris refusé hors de 0 à `controle.rayon`.

TESTS EXISTANTS MODIFIÉS : aucun affaibli.
- J'ai comparé les lignes retirées de tests/ entre main, usure et ballon.
- Les retraits sont uniquement des comptes de réglages (192 → 194 → 196, 68 → 70 lus par la Physique), le nombre de situations (63 → 65), des listes de situations et des empreintes.
- Aucun test ni aucune assertion n'a été supprimé.
- Les empreintes qui changent à 2.2d sont s24, s26, s27, s27-engagement, s14-courte, s14-longue et s43, plus les quatre matchs de référence (empreintes-agents.json).
- Elles sont attendues, car R58 change le contact au premier pas.

ÉCARTS
1. `temporisation.delai_usure` (ReglagesDuPorteur.cs:172 avec `EnPas`, :190-194) : minimum 0 et aucun maximum, alors que la spec donne une plage de 28 à 100.
   - `temporisation.usure` (:~165) : aucun plafond à 0,05.
   - Un délai de 10 ferait changer S40 sans erreur.
   - La spec écrit « plage » sans dire « refusé ». C'est un trou de spec, pas une faute de code. Les deux options (refuser, ou laisser) sont à VALIDER PAR RAPHAËL.
2. La spec parle de « 56 situations » dans le test 1 de R57. Le test en compte 65. C'est le texte de la spec qui est périmé.

RÉSERVES
- Je n'ai pas relancé le lot (1 h 45), conformément à la consigne. Je reprends les chiffres du rapport sans les avoir vus :
  - 13 verts sur 14 après 2.2c, puis 11 sur 14 après 2.2d ;
  - SOU-C4a à +30,05 en rouge, NSO-C2 en rouge ;
  - passes touchées en 0,4 s : 42,2 % → 9,9 % (repère de la spec : 3,12 %) ;
  - tirs 103 → 111 par match.
  Le rapport reconnaît ces rouges et les renvoie à 1 000 matchs : les chiffres ne sont pas des cibles, mais deux indicateurs en rouge sont à regarder avant d'accepter 2.2d pour de bon.
- Le principe « chaque règle reproduit un comportement réel, avec sa source » : la spec dit elle-même qu'aucune source chiffrée n'appuie k = 1 (« un joueur attaque le ballon »). Et 0,4 m est « un raisonnement, pas une source ». Je n'ai pas relu recherche/tactique/02-comportements-defensifs.md pour vérifier que la fiche couvre ces deux points : à confirmer par la Recherche.
- Le rapport 2.2d signale lui-même que le compteur 2 est rattaché à la dernière passe au sol reçue, alors que la spec dit « dernière coupe ratée ». Écart de définition assumé, à valider par Raphaël.
- Non couvert par un test : la lobée qui retombe et roule (`NoterLInterception`), aveu du rapport.
- Je n'ai pas vérifié que `_frappe` est bien renouvelé après une déviation. Il est affecté en LeBallonJoue.cs:559 et remis à nul en :849.
- Hors périmètre, signalé par le rapport : le presseur collé de R76 et le tir contré de R55 (même défaut probable que R58).

COMMENT RAPHAËL PEUT VÉRIFIER : taper `./simu verifier` depuis jeu/ (attendu : « TOUS LES TESTS PASSENT (1030 sur 1030) »), puis `./simu match --graine 42` deux fois (attendu : `af5d.9893.72f2` les deux fois).

## 2026-12-13 : vitesse du lot

### qualite-verificateur

### Ce que j'ai réellement fait
- `./simu verifier` dans jeu/ : 1161 sur 1161 verts, 0 échec (1 min 12 s).
- `./simu match --graine 42` : empreinte `5bb6.6063.391a`, 2,7 s. Graine 18 : `a665.fcd6.6545`.
- `./simu lot --matchs 4` APRÈS : 22,9 s (ligne « 22 s, sur 4 cœurs »).
- Référence AVANT : HEAD extrait par `git archive` dans /tmp/avant (rien touché dans le dépôt, aucun worktree), plus `specs/` pour le fichier des seuils. `./simu lot --matchs 4` : 1 min 46 s. Graine 42 : même empreinte.
- `diff` des 4 fichiers du lot (matchs.csv, paquets.csv, tableau.txt, compteurs-course-au-ballon.txt) avant/après : aucune différence.
- Empreintes des graines 5, 9 et 12 avant/après : identiques (0fd9.2c16.8272, bd03.1af9.ed92, bb8b.910e.eeaa).
- Relu tout le `git diff` des 6 fichiers de src, le nouveau test et la section ajoutée à technique/performance.md.

### Constats
1. Existence : tous les fichiers annoncés sont là et complets.
2. Complétude : mesure commit par commit, correction, temps avant/après, empreintes, nombre de tests : tout est fourni.
3. Fonctionnement : tous les chiffres du rapport se retrouvent (1161 ; empreintes ; 1 min 46 contre 23 s ; 4,4 contre 2,7 s).
4. Aucun changement de comportement : aucun appel au tirage au hasard touché, même ordre de parcours des joueurs et des candidats. Les opérations flottantes sont gardées dans le même ordre (PasDeLaCopie recopie R8 puis R9). `sqrt(x*x) = x` et la comparaison des carrés ne servent qu'à sauter des racines inutiles. Cosinus et sinus sont précalculés avec la même expression. Les raccourcis (portée resserrée, arrêt en cours de course) ne font que renvoyer plus tôt le résultat « faux » ou « jamais », et l'équivalence est testée sur 6 000 cas.
5. Règles fixes : aucun nom réel ajouté, aucun hors-périmètre. Aucune empreinte modifiée.
6. Vérifiable par Raphaël : les commandes indiquées donnent bien ce qui est annoncé.

### À reprendre
Rien d'obligatoire. Réserves :
- Les temps ont été mesurés sur 4 cœurs Linux, pas sur le Mac de Raphaël (à refaire avec `time ./simu lot --matchs 100`, le développeur le dit).
- Je n'ai pas rejoué les 104 matchs ni le test P14 en cassant le code : j'ai vérifié 4 lots et 3 graines de plus, tous identiques.
- Le code de DeplacerLeJoueur est maintenant dupliqué dans PasDeLaCopie : toute retouche future de R8/R9 doit être reportée aux deux endroits (le test P14 protège contre l'oubli).

## 2026-12-14 : anticiper la passe

### qualite-verificateur

### Tour 1

1. VERDICT : ACCEPTÉ AVEC RÉSERVES (non bloquantes).
2. CE QUI A ÉTÉ LANCÉ OU LU : `./simu verifier` = 1301 sur 1301 ; `./simu match --graine 42` = `1d34.aae5.bcc6`, `--graine 18` = `e5fa.edcb.3175` (identiques au rapport) ; situations `s55` graines 1 (`1e61.55a5.5d46`) et 2 (`c02f.e7d5.f2fe`), `s55-sans-anticipation` 1, `s56` 103 et 21, `s55-fort` 1, `s56-fort` 103, journaux ouverts ; script `anticipations_du_match.py` sur le match 42 : 193 anticipations, juste 166, fausse 26, interrompue 1, interceptions 298, 26 buts, 97 tirs, comme annoncé ; rapport `tech-moteur-ia.md`, `agents.json`, noms des tests de `TestsDeLAnticipation.cs`.
3. ÉCARTS : aucun entre ce que l'agent annonce et ce que j'ai vu. s55 g1 : issue `juste` ; g2 : aucune anticipation ; sans-anticipation : aucune ; s56 g103 : `fausse` ; s56 g21 : `juste` ; s56-fort g103 : aucune (sens de l'attribut respecté). Les trois `lecture.*` portent « SANS SOURCE, point 64 / 66 / 67 ». Les huit tests de sens `Anticipation_1` à `_8` existent et passent.
4. Interrupteurs : les tests vérifient `b26e.c395.8c36` (42) et `1387.191d.1fbc` (18) sans anticipation, et les anciens (`e872.1582.08ea`, `3819.d398.ac05`, `5bb6.6063.391a`) ; ils passent dans les 1301. Je ne les ai pas lancés à la main hors tests.
5. Constat de forme : `s55-fort` graine 1 donne la même empreinte que `s55` graine 1 (`1e61.55a5.5d46`) ; plausible (même départ, même issue) mais à confirmer par l'auteur.
6. Écarts à la spec déclarés (points 8 et 9 du rapport : S55 ne coupe pas la passe, U_i tiré pour tout candidat, preneur qui lit, marque effacée en fin de période, `force` non lu) : je les ai lus, pas jugés ; le point 9 reste À VALIDER PAR RAPHAËL ou `tech-architecte`.
7. Non vérifié : pages HTML non ouvertes dans un navigateur (pas d'écran) ; lot de 100 matchs non lancé ; règles fixes (aucun vrai nom, aucun chiffre visé) : pas de chiffre cible vu dans le code lu, vérification non exhaustive.
8. RETOUCHES DEMANDÉES : non bloquante : mettre à jour le tableau des réglages de la spec (`lecture.*` dit encore « pas encore dans agents.json »). Non bloquante : refaire le programme `retarder_anticiper` (décision du CTO).
9. À noter pour Raphaël : « Sources » des trois `lecture.*` à faire chercher par la Recherche avant tout réglage en 2.6.
10. AVIS SUR LE RELEVÉ DU MATCH 42 (CTO) : non de mon ressort ; je confirme seulement que les chiffres (buts 48 → 26, interceptions 196 → 298) sont bien ceux que le script sort, et qu'un seul match ne conclut rien.

### Tour 2

1. VERDICT : ACCEPTÉ AVEC RÉSERVES. Tout ce qui a pu être lancé donne exactement les chiffres annoncés ; une seule demande n'a pas pu être exécutée (le lot apparié, point 4).
2. CE QUI A ÉTÉ LANCÉ OU LU (depuis `jeu/`) : `./simu verifier` = 1 310 sur 1 310 ; `match --graine 42` = `2b41.e54a.fa97` (133 tirs) ; `--graine 18` = `bdb3.d5a0.2942` ; `situation s55 --graine 1` = `d179.7880.2784` (B5 touche le ballon au pas 11, événement `anticipation … juste` au pas 1) ; `s55-derriere` = `f260.10e4.f1a7` (aucun événement anticipation, B5 ne part pas) ; `s55-sans-anticipation` = `2426.9eb0.1123` ; `s56` = `ff8c.78ba.a357` ; le script Python sur `match-42.journal.jsonl` = 48 anticipations (41 / 6 / 1), 42 buts, interceptions 177.
3. ÉCARTS : (a) Les noms `s55`, `s56`… ne sont pas des commandes : il faut `./simu situation s55 --graine 1` (la consigne et le rapport de l'agent le disent parfois sans `situation`). (b) Écarts 7 et 8 du rapport (S56 : A10 se démarque et reçoit au pas 2 ; arrondi au centimètre) confirmés par la description de `s56` elle-même, annoncés honnêtement ; rien de caché.
4. NON LANCÉ : l'interrupteur sans anticipation (`b26e.c395.8c36` / `1387.191d.1fbc`) et « 2.2f inchangée sans borne » n'ont pas de commande : je n'ai pas pu les exécuter à la main, je m'appuie sur les tests (inclus dans les 1 310 ; les deux empreintes sont dans `tests/references/empreintes-avant-anticipation.json`). Le lot apparié avec/sans anticipation : impossible, `./simu lot` n'a aucune option pour éteindre l'anticipation (seuls les tests le peuvent) ; non fait, pas une question de durée.
5. RETOUCHES DEMANDÉES : non bloquantes : (i) écrire dans `LISEZMOI.md` et les consignes la forme exacte `./simu situation <nom> --graine N` ; (ii) si le lot apparié reste voulu, une option de commande pour éteindre l'anticipation (à décider par le CTO, la Qualité n'y touche pas) ; (iii) le programme `retarder_anticiper` et la scène S56 (A10 figé ou non) restent à trancher par la conception.
6. Règles fixes : aucun vrai nom vu dans ce que j'ai ouvert ; le moteur produit les résultats ; les trois réglages `lecture.*` restent « sans source » (déjà signalé, pas un chiffre visé).
7. Pages dans un navigateur : non regardées (pas d'écran), seulement les journaux.
8. Pour Raphaël : `cd jeu`, `./simu verifier` doit finir par « 1310 sur 1310 » ; `./simu situation s55 --graine 1` doit afficher l'empreinte `d179.7880.2784`.

## 2026-12-14 : retouche de l axe

### qualite-verificateur

### Tour 1

1. VERDICT : accepté, avec deux réserves mineures non bloquantes (points 4 et 5). Je n'ai pas modifié le code. Je n'ai pas non plus créé le fichier `qualite-verificateur.md` : ma fiche m'interdit d'écrire hors de `qualite/rapports/`. Le CEO doit recopier ce rapport tel quel.
2. LANCÉ : `./simu verifier` donne « 1259 sur 1259, 0 en échec ». `./simu match --graine 42` donne `b26e.c395.8c36` et `--graine 18` donne `1387.191d.1fbc`, les deux attendues. Le bloc « Défense des tirs » du match 42 fait bien 12 lignes (lignes 9 à 20) et reprend les chiffres du rapport tech-outils (152 tirs, 124 ouverts, 35 contrés). J'ai aussi lancé `./simu situation <nom> --graine 1 --sans-ouvrir` pour `s60`, `s60-sans-prise`, `s60-passe`, `s60-passe-sans-prise`, `s50-ballon-bas` et `s51`. Les six tournent. Leurs textes décrivent ce que dit la consigne : A5 garde B10, A6 couvre, et la variante « sans prise » laisse B10 seul à 8,12 m. Dans `s60-passe-sans-prise`, B10 tire au pas 42 et marque au pas 49. Dans `s60-passe`, il n'y a pas de tir. Le programme de calcul `proteger_axe.py`, relancé, dit « aucun écart ».
3. INTERRUPTEURS : je n'ai pas pu les lancer en ligne de commande, parce que `simu` n'a pas d'option pour ça. Je les ai vérifiés par les tests, qui passent. `TestsDeLaProtectionDeLAxe.cs` impose `e872.1582.08ea` (graine 42) et `3819.d398.ac05` (graine 18) sans la retouche (lignes 875 à 885), et `5bb6.6063.391a` sans l'axe (lignes 548 et 897). Il vérifie aussi que le moteur du jeu n'éteint jamais ces règles. Ces empreintes de référence sont dans `tests/references/empreintes-avant-retouche-axe.json`. Les 17 tests de règles (R97, R99, R100, R101, S60, ballon-bas, ballon mort, symétrie, plancher de 5,5 m) existent et passent. Les valeurs sans source sont marquées : `axe.part_prise` est « SANS SOURCE, point 91 » dans `agents.json`, et le 5,5 m est la profondeur de la surface de but.
4. ÉCARTS (réserve, non bloquante) : la spécification est restée en retard sur le code, comme `tech-moteur-ia` le signale lui-même. `01-etapes-1-2.md` ligne 2847 dit encore « Pas encore dans `agents.json` » pour `axe.part_prise`, alors que la valeur y est. La ligne 2 de `calculs/proteger_axe-sortie.txt` dit « absentes de agents.json », ce qui est faux aujourd'hui. Les trois clés nouvelles des fichiers de situation (`lignes_defensives`, `regles_eteintes`, `au_pas`) ne sont pas encore dans `specs/modele-de-donnees.md`, et elles sont marquées « À VALIDER PAR RAPHAËL ». Autre écart, signalé par tech-outils : la distance restante jusqu'à la cible n'est pas écrite dans le journal. L'outil affiche à la place le chemin fait dans la dernière seconde (2,8 m). C'est dit à l'écran, donc honnête.
5. RETOUCHES DEMANDÉES : (a) non bloquante : `design-technique` corrige ligne 2847 de la spécification et la ligne 2 de `proteger_axe-sortie.txt`, et complète `specs/modele-de-donnees.md` avec les trois clés. (b) non bloquante : le CEO fait trancher à Raphaël la forme des trois clés et la question de la distance restante. L'ajouter au journal changerait toutes les empreintes. (c) à surveiller, hors de ma tâche : tech-outils note que les contres arrivent presque tous à 0,6 m de la trajectoire, ce qui rejoint le constat de `design-tactique` sur R55. Le rapport du moteur dit aussi que tirs et buts n'ont pas baissé sur les matchs 42 et 18 (48 buts les deux fois). Ce sont des signaux, pas des cibles.
6. AVIS SUR LE CONSTAT DE RAPHAËL : réservé au CTO.

## 2026-12-15 : designation cadrage

### qualite-verificateur

### Tour 1

VERDICT : ACCEPTÉ AVEC RÉSERVES. Le code suit R115 sans valeur nouvelle, les 1 566 tests passent, toutes les empreintes demandées sont retrouvées, le programme de calcul dit « aucun écart ». Trois réserves : (1) le va-et-vient de la désignation est réel et la spécification se trompe sur sa cause (voir 6) ; (2) le texte du point 106 décrit un comportement que le moteur n'a pas ; (3) deux tests ont perdu une assertion sans version « R115 éteinte » (voir 2).

### Ce que j'ai réellement fait

- Lu : R115 (cas limites 1 à 12, tests 16 à 24), S63, points 106 à 111 dans `specs/moteur-de-match/01-etapes-1-2.md` ; `design-tactique.md` et `tech-moteur-ia.md` ; `designation_cadrage-sortie.txt` ; `SortirSurLePorteur.cs` en entier ; les diffs de `LeDefenseurDesigne.cs`, `DecisionDesJoueurs.cs`, `ImpositionsDeLaSituation.cs`, `MoteurAgents.cs`, `LectureDesSituations.cs`, `CommandeMatch.cs` ; le diff de tous les tests modifiés.
- Lancé dans le dépôt : `./simu verifier` ; `python3 specs/moteur-de-match/calculs/designation_cadrage.py` ; `./simu match --graine 42 --sans-positions` et `--graine 18` ; `./simu situation <nom> --graine 1 --sans-ouvrir` pour s63 (et ses 4 variantes), s62, s62-seul, s57, s57-sans-compensation, s62-sans-compensation.
- Pour ce que la ligne de commande ne permet pas (interrupteur éteint, journaux pas à pas), j'ai copié le dépôt dans `/tmp/verif` et ajouté là un fichier de test jetable (`VerifTmp.cs`). Rien n'a été modifié dans `/home/user/jeu-gestion-foot` (hors ce rapport).

### Constats

**(1) Code conforme à R115, sans valeur nouvelle : CONFORME.**
- Mesure : k = t/0,1 s en boucle, P(t) borné coordonnée par coordonnée, K(t) = point de R76 sur P(t), durée de course « départ arrêté » (R7), sans réaction, `controle.rayon` non retiré ; d_J = distance au point de rencontre. Conforme.
- Rangs : rang 1 si d_J ≤ rayon (borne comprise), rang 2 si le porteur est dans le rayon. Choix : rang 1, sinon rang 2, sinon personne. Départage : plus petit k, puis désigné en place, puis plus courte course, puis plus petit numéro. Conforme.
- Cas (e) relu : D n'est pas de rang 1 et un autre candidat l'est ; ordre (a), (b), (c), (e), (d) ; couvreur non écarté au cas (d) quand R115 est allumée. Conforme.
- Seule constante : `DistanceDeLaMesureDuCeo = 15.0`, qui sert au compteur (c) (mesure du CEO, citée par la spec) et ne change aucun comportement. Aucune valeur de réglage nouvelle ; aucun tirage ; pas de mémoire.
- `SansTacleNiDribble` n'est pas étendu (`AccesAuPointEteint` ne lit que `SansAccesAuPointDeCadrage`).

**(2) `./simu verifier` : 1 566 sur 1 566, 0 échec. Tests modifiés relus : réserves mineures.**
- Version « R115 éteinte » qui garde l'ancienne assertion, vérifié sur le diff : la seule ligne changée est l'appel (`sansAcces: true`), les assertions sont intactes, plus des assertions ajoutées pour R115 allumée.
  - `TestsDeLaCompensation` : S62 (test 10), S62 et S57 « sans-compensation », interrupteur, et les tests sur photo (Decision avec `SansAccesAuPointDeCadrage = true`).
  - `TestsDuDefenseurDesigne` : S29-loin et S31-approche (R75 relue éteinte ; R115 allumée ajoutée : B4 au pas 6, B4 au pas 1).
  - `TestsDuTacleEtDuDribble` : S31 (tacle au pas 14, 20 graines, élimination, retour) éteinte ; R115 allumée ajoutée (tacle au pas 12).
  - `TestsDeLaProtectionDeLAxe` : s50-cran-3 (deux tests), s50-ballon-bas, `MoteurSansLAxe`, `MoteurDu13`, etc.
  - `TestsDeLAnticipation` [11] : ancienne assertion gardée éteinte, nouvelle ajoutée (B5 désigné en (90 ; −4,5)).
  - Les autres fichiers (`TestsDuControleRate`, `TestsDuReceveurVise`, `TestsDuTempsDeReaction`, `TestsDeLaLigneLueAuTemps`, `TestsDesJoueursAuBallon`, `TestsDuPorteur`, `TestsDesDuelsAuSol`, `TestsDuTacleSansObjet`) : l'interrupteur est ajouté aux anciens moteurs, aucune assertion touchée.
- Empreintes de 16 situations et du match 42/18 remplacées par les nouvelles valeurs (`TestsDuBallonJoue`, `TestsDuTirEtDuGardien`, `TestsDesNotesDuPorteur`, `TestsDeLaDefenseDesTirs`, `TestsDeLaRetoucheDeLAxe`, `empreintes-agents.json`). Normal, mais les anciennes valeurs de mesure du match 42 (134 tirs, 30 contrés, etc.) ne sont plus assertées nulle part en version éteinte : seules les empreintes d'avant le sont.
- Réserve A, assertion perdue sans équivalent : `TestsDeLEtatDeLEtape2.VitesseHorsDeplacement`. L'ancienne assertion « vitesse (−3 ; 4) dès le pas 10 » est remplacée par « (0 ; 0) au pas 10, (−3 ; 4) au pas 11 ». Il n'y a pas de version « éteinte » : le changement de `ImpositionsDeLaSituation.cs` est inconditionnel (non couvert par l'interrupteur). C'est exactement le cas limite 12 / demande (b) de la spec. J'ai vérifié qu'il ne touche aucune empreinte d'avant : seuls S62, S62-seul, S62-sans-compensation et S63 (et variantes) ont un déplacement de joueur avec « du_pas » ≥ 1 ; les 121 situations d'avant retrouvent leur empreinte (voir 3 et 5).
- Réserve B, assertion perdue : `TestsDeLaCompensation.LesCompteursDuMatch` passe de 6 à 5 assertions. La ligne « Relais de compensation (R106) » n'est plus affichée quand R115 est allumée, donc plus testée ; elle n'est atteignable par aucune commande (seulement avec l'interrupteur). C'est voulu par la spec (demande (d)), mais ce chemin n'a plus de test.

**(3) Empreintes : CONFORME, refaites par moi.**
- R115 allumée : graine 42 `b318.a678.e3f9`, graine 18 `8708.c627.e00f` (sorties de `./simu match`, copiées).
- `SansAccesAuPointDeCadrage` seul (harness) : graine 42 `5f64.729b.7f25`, graine 18 `f75c.e36f.bc40`. Avec `SansCompensation` en plus : `a31f.2919.28da` et `e392.8343.3336`. `SansTacleNiDribble` + éteinte : `23da.9090.8cd2` / `bb27.28cf.bbce` sont assertées par un test qui passe ; l'interrupteur `SansTacleNiDribble` seul garde R115 allumée (test `SansTacleNEteintPasR115`).
- `empreintes-avant-cadrage.json` : ses 4 empreintes de match (graines 1, 42, 43, 2026) sont identiques à celles de `empreintes-agents.json` au dernier commit (je les ai comparées avec `git show HEAD:`). Les 121 situations : éteinte, 0 écart ; allumée, **exactement 16** changent : s14-courte, s14-longue, s24, s27, s27-engagement, s28, s29-loin, s31, s50-ballon-bas, s50-cran-3, s55-fort, s55-sans-anticipation, s56, s56-fort, s56-part, s62. C'est la liste du développeur.
- Trois situations tirées au hasard (`shuf` : s62, s27-engagement, s55-fort). Journal éteint comparé à journal allumé, ligne par ligne, et désignations pas par pas :
  - s62 : tout est identique jusqu'à la trame du pas 2 ; à ce pas, A4 est désigné (éteinte : A6 reste désigné). Première différence = une désignation.
  - s27-engagement : identique jusqu'à la trame du pas 142 ; à ce pas, A10 est désigné (éteinte : personne). Première différence = une désignation. Remarque : le tableau du développeur écrit « mêmes événements » que s27 (pas 92) ; pour l'engagement, la première différence est au pas 142.
  - s55-fort : identique jusqu'à la trame du pas 18 ; A7 est désigné à la place de A10 (désigné au pas 17). Première différence = une désignation (cas (e) relu).

**(4) S63 et variantes, comparées au calcul : CONFORME.** Empreintes relancées : s63 `51ab.75ff.3d12`, s63-sans-regle `b884.df5f.89d9`, s63-arret `43f3.8425.9609`, s63-arret-sans-regle `43f3.8425.9609`, s63-miroir `5944.1b49.084a`, s62 `80ad.96cd.ec30`, s62-seul `b4ee.6ccf.ad2b`, s57 `8ec6.b6cf.9b8e`, s57-sans-compensation `b34b.4097.4e94`, s62-sans-compensation `ea53.1492.2e61`. Les tests 16 à 24 passent (A7 au pas 1, A3 au pas 2 puis à chaque désignation, poses au pas 40 ; symétrie). Écart de spécification, signalé par le développeur et confirmé par moi : la spec attend, pour `arret-sans-regle`, A3 désigné vers le pas 18 « à la main » ; le programme et le moteur donnent A7 seul, et la même empreinte que `arret`. Le test écrit ce que le programme dit.

**(5) Vitesse du joueur « déplacé par la situation » : CONFORME.** Nulle au premier pas du déplacement, puis déplacement/0,1 s. Aucune empreinte d'avant n'est altérée : 121 situations à leur empreinte avec l'interrupteur éteint, dont S62-seul et S62-sans-compensation, les seules d'avant avec « du_pas » ≥ 1 sur un joueur. Voir la réserve A pour l'unique test dont l'assertion change.

**(6) Compteurs et allers-retours : chiffres confirmés, ANOMALIE À EXPLIQUER (va-et-vient réel).**
- Graine 42 : cadreurs dépassés 1 967 sur 13 210 (14,9 %) allumée, 3 279 sur 12 168 (26,9 %) éteinte. Graine 18 : 14,8 % contre 28,5 %. Rang 2 : 724 / 742. Relais (e) relu : 447 / 466. Test 23 : 0, CORRECT. Allers-retours : **84 contre 26** (graine 42), 78 contre 22 (graine 18). Tout est identique au rapport du développeur.
- Nuance sur le compteur : il compte A → B(…) → A, B pouvant rester désigné plusieurs périodes. En ne gardant que les triplets stricts A@t1 → B@t2 → A@t3 consécutifs, je retrouve 36 cas sur la graine 42 ; j'en ai lu 21 en détail (porteur, vitesse du porteur, k et course de chacun).
- Causes concrètes trouvées (graine 42), de la plus fréquente à la plus rare :
  1. **Le porteur n'a pas changé de direction, contrairement à ce que dit la spec.** La spec écrit : « un aller-retour A → B → A demande que le porteur change de direction ». Faux sur au moins : pas 14341 à 14354 (B3 → B4 → B3 → B4, porteur à (5,53 ; 0,90) m/s constant, sans interruption) ; pas 15468 à 15478 (porteur à (−5,07 ; 2,38) constant) ; pas 26018 à 26028 (porteur à (5,37 ; −1,01) constant).
  2. **Le départ arrêté ignore la vitesse du candidat.** Exemple pas 14343 : B4 court à 4,4 m/s dans le sens opposé au porteur (il remonte avec sa ligne, motif `alignement`). Mesuré « à l'arrêt », il est de rang 1 (course 6,94 m ≤ 8) et il est désigné (cas (e), pas 14344). Mais il doit freiner et faire demi-tour ; en 5 pas, il s'éloigne encore de 1,3 m, sa course passe à 8,41 m > 8 : il perd le rang 1, B3 (qui avait été désigné puis rendu à `marquage`, sa vitesse tombée de −1,65 à +0,7) est repris au pas 14349. Le point 111 de la spec décrit ce choix (« départ arrêté, comme aujourd'hui ») mais ne prévoit pas ce va-et-vient. Même mécanisme pas 2046 à 2056 (A4 puis A3 puis A4).
  3. **Le seuil du rang 1 (rayon de 8 m) bascule au pas près.** Pas 21434 à 21436 : A4 course 8,45 m (pas de rang 1), A7 7,65 m (rang 1) → (e) donne A7 ; au pas suivant A7 passe à 8,22 m, A4 à 7,91 m : (e) redonne A4. Aller-retour en 2 pas, sans mouvement notable du porteur (v passe de 2,20 à 2,25 m/s). Pas 24394 à 24397 et pas 457 à 464 : même schéma (écart de 2 pas).
  4. **Deux candidats de rang 2 qui ne se rejoignent jamais** : pas 14348, B4 course 8,41 m (hors rayon, à 8,07 m du porteur) et B3 course 18,9 m (k = 36) à 5,9 m du porteur : B3 est pris « faute de mieux » alors qu'il n'atteindra le point qu'après 3,6 s. À la période suivante, la comparaison de k entre rangs 2 les alterne.
  5. Accélération du porteur (pas 2050 à 2055 : 4,0 à 5,6 m/s) : sa course au point passe de 6,2 à 9,1 m, A3 perd le rang 1.
- Sur les 21 cas lus : 15 sont à 5 pas (redésignation de période), 6 à 1 ou 2 pas (cas (e)). La protection n° 3 de la spec (« le désigné en place gagne les égalités ») ne joue qu'à k exactement égal ; elle ne protège pas contre ces cas.
- Le code fait ce que R115 écrit : ce n'est pas une faute du développeur. C'est un défaut de la règle, à trancher par `design-tactique` : tenir compte de la vitesse du candidat, ou une marge (la spec l'a refusée, « valeur inventée »). Je ne propose pas de valeur. Les 84 allers-retours sont un signal de plus de 3 fois l'état d'avant.

**(7) Programme de calcul : CONFORME.** `python3 specs/moteur-de-match/calculs/designation_cadrage.py` : dernière ligne « RÉSULTAT : aucun écart. » ; sa sortie est identique caractère pour caractère à `designation_cadrage-sortie.txt`.

**Règles fixes : CONFORME.** Aucun vrai nom ; le match produit le résultat ; aucune vérité affichée ; pas de hors-périmètre repéré.

### À reprendre / à signaler (aucune n'oblige à refuser)

1. **Va-et-vient (point 6)** : à faire arbitrer par `design-tactique` ; la phrase « un aller-retour demande que le porteur change de direction » et la protection n° 3 sont à corriger dans la spec, car les cas ci-dessus les contredisent. À VALIDER PAR RAPHAËL : tenir compte ou non de la vitesse du candidat dans le temps d'accès ; accepter ou non une marge d'hystérésis (valeur à sourcer).
2. **Spec, point 106, « Ce qu'il regarde »** : dit que `s63-arret-sans-regle` montre le 3 qui sort vers le pas 18. Faux (A7 seul, même empreinte que `arret`). Raphaël qui suivrait ce texte ne verrait pas ce qui est écrit. Le texte de test 17 et la ligne S63 de la spec le disent aussi. À corriger par `design-tactique`.
3. **Spec périmée** : « Spécification seulement : rien n'est codé », « [à créer avec la tâche de R115] », « jamais lancé : à lancer par le CEO » sont à mettre à jour.
4. **Réserves A et B du contrôle 2** : une assertion de vitesse remplacée sans version éteinte (justifiée par le cas limite 12) ; la ligne R106 de `./simu match` n'est plus testée.
5. **Compteurs « éteinte »** (26,9 %, 28,5 %, allers-retours 26 et 22) : aucun test ne les fixe ; je les ai seulement refaits (identiques au rapport).

### Comment Raphaël peut vérifier lui-même

- `cd jeu && ./simu verifier` : doit finir par « TOUS LES TESTS PASSENT (1566 sur 1566) ».
- `./simu match --graine 42` : la ligne « Empreinte » vaut `b318.a678.e3f9` ; le bloc « Défenseur qui sort sur le porteur (R115) » montre 14,9 % de cadreurs dépassés et 84 allers-retours.
- `./simu situation s63 --graine 1` : le carré 7 est désigné au pas 1, le carré 3 sort dès le pas 2. `./simu situation s63-arret-sans-regle --graine 1` : le 7 seul (et non le 3 vers le pas 18, comme l'écrit le point 106).

### qualite-verificateur-final

### Tour final

VERDICT : ACCEPTÉ (deux réserves non bloquantes, textes)

Refait moi-même dans jeu/ :
- `./simu verifier` : 1603 sur 1603, 0 échec.
- `./simu match --graine 42` : b318.a678.e3f9 ; graine 18 : 8708.c627.e00f. Avec `--avec-retouche-du-va-et-vient` : 9630.0fb4.e57f / 348f.8056.472f. La ligne « éteinte par défaut » / « allumée » s'affiche bien.
- `./simu situation s64 --graine 1` : 2744.ec03.b153 ; `s64-regle-du-15` : a288.1143.fe76 ; `s63 --graine 1` : 51ab.75ff.3d12.
- Interrupteur SansAccesAuPointDeCadrage : pas d'option en CLI (l'aide ne la promet pas) ; les empreintes d'avant R115 (5f64.729b.7f25 / f75c.e36f.bc40) sont dans tests/references/empreintes-avant-cadrage.json, relues par un test qui passe.
- Textes : chiffres du LISEZMOI (42829 pas, 5347 événements, 25,9 %, 136 allers-retours, 1419 rang 2, 667 relais ; graine 18 : 26,5 %, 136) retrouvés. Les 8 situations annoncées changent bien, s55-fort retrouve l'empreinte d'avant, s57/s62/s63 gardent la leur. `rejouer` : NON après match avec option, OUI après relance sans option, comme écrit. Les deux messages d'erreur de `regles_allumees` / `regles_eteintes` (valeur inconnue, retouche refusée dans `regles_eteintes`) et leurs « Exemple » sont français et justes ; l'exemple de graine manquante (`s64 --graine 1`) marche. `--avec-retouche…` refusée proprement avec le moteur factice (exemple valide) et sur `lot`. `--notes-du-porteur` : empreinte inchangée (b318 / 9630 avec option).

Réserves NON bloquantes (textes périmés) :
1. jeu/LISEZMOI.md ligne 96 : « Cent vingt et une sont écrites … (121 fichiers en tout le 2026-12-15) ». Il y en a 128 (test de fermeture : 126 + S64 et S64-regle-du-15). À corriger en 128, avec s64 dans l'énumération.
2. jeu/LISEZMOI.md ligne 23 (tableau, `./simu match --graine 42`) : décrit « six lignes R115 + la ligne des retours de ligne » ; l'affichage réel compte en plus 4 lignes de compteurs, la ligne « Retouche du va-et-vient » et la ligne « Détail … allers-retours.txt » (voir la section « Le va-et-vient », qui les décrit bien). Raphaël qui compte les lignes verra un écart.

À VALIDER PAR RAPHAËL : rien de nouveau.
Note : j'ai créé puis supprimé un fichier temporaire donnees/situations/zz-test.json et ses sorties (dépôt revenu à 128 situations).

## 2026-12-15 : duel et faute

### qualite-verificateur

### Tour 1

1. VERDICT : ACCEPTÉ AVEC RÉSERVES. Tout ce que le rapport annonce se retrouve à l'identique ; les réserves portent sur trois écarts à la spec, déclarés par l'auteur, qui sont des décisions de design et non des défauts de code.
2. CE QUI A ÉTÉ LANCÉ OU LU : depuis `jeu/`, `./simu verifier` : 1371 sur 1371, 0 échec. `./simu match --graine 42` : `23da.9090.8cd2` (46593 pas, 5826 événements) ; `--graine 18` : `bb27.28cf.bbce` (44837 pas, 5734 événements), inchangées. Les six situations en graine 1 : `s31-force` b482.a3b3.8b25, `s31-force-gagne` 4a53.c787.38db, `s33-force` 8feb.58f9.89fc, `s33-force-perdu` adf3.f029.4126, `s34-force` a813.eb34.2dcf, `s34-force-surface` eb1f.92d5.7f83 : les six identiques, aucune anomalie dans les six journaux. Test `Interrupteur_Situations` relancé seul : passe ; il compare avec et sans `SansDuelsAuSol` toutes les situations hors les six forcées (87 d'avant) et exige des empreintes identiques. J'ai lu le rapport, la spec (lignes 2482-2498) et les lignes de journal de chaque situation.
3. CONFRONTATION AU « CE QU'ON DOIT VOIR » : s31-force : une ligne `duel` (sol, tacle, defenseur_elimine, joueur 7, perdant 4), B4 `elimine` aux pas 1 à 10, posé en (57 ; 0) [journal 4,50] au pas 17 : conforme. s31-force-gagne : `duel` (joueur 4 B, perdant 7), `possession` (tacle), `phase` : conforme, mais `phase` est écrite au pas 2 (écart c). s33-force : `duel` dribble, aucune `faute`, `conduite` puis `ballon_mort` fin_de_periode au pas 5 : conforme sauf la trajectoire de A7 (écart d). s33-force-perdu : `duel` (4 B), `possession` : conforme. s34-force : `duel` faute, `faute` (6 B, victime 7), `ballon_mort` faute (équipe A), puis `remise_en_jeu` coup_franc au pas 51 et passe A7 vers A8 portant `remise` coup_franc : conforme (`phase` au pas 2). s34-force-surface : mêmes lignes, A7 posé en [36,00 ; 0,00] (soit (88,5 ; 0)), `remise_en_jeu` au pas 51, pas de penalty : conforme. Ordre des tirages (arbitre puis physique) : lu dans le rapport, test `R82_OrdreDesTirages` inclus dans les 1371 ; je n'ai pas relu le code lui-même.
4. ÉCARTS CONFIRMÉS PAR MOI : (c) `phase` au pas 2 après tacle gagnant ou faute : confirmé sur s31-force-gagne et s34-force. (e) s31-force : B4 a `placement` au pas 11 et `cadrage` au pas 12 (la spec dit « il cadre » au pas 11) : confirmé dans les trames. (d) s33-force : confirmé par l'arrivée (3,05 ; −0,35) du journal, soit (55,55 ; −0,35), au lieu de (60,5 ; 0) ; la spec écrit pourtant « A7 part vers (60,5 ; 0) ». (a) lecture anticipée de réglages : conforme au besoin de R81 et R84. (b) rien à marquer sans source : non contrôlé en détail (je n'ai pas relu les `duel_sol.*` de la spec).
5. RÈGLES FIXES : monde fictif, aucun vrai nom dans les fichiers ouverts ; le moteur produit le résultat (tirages imposés seulement dans les situations de test) ; aucune vérité affichée ; pas de chiffre visé : les valeurs 0,53 / 0,35 / 0,33 viennent des formules R82 et R83, pas d'une cible. Fichier hors ligne du plan : `base-442-agressivite-1.json`, déclaré, justifié par la mise en place de s31-force.
6. RETOUCHES DEMANDÉES, non bloquantes : (i) écart (d) : trancher par design-technique, soit dater le geste, soit garder A7 forcé jusqu'au pas 5, puis corriger soit la spec soit le code ; en l'état, la spec et le journal ne disent pas la même chose pour s33-force. (ii) écart (e) : corriger « pas 11 » en « pas 12 » dans la spec, ou faire avancer la Décision ; c'est le rythme de tech-moteur-ia. (iii) écart (c) : écrire dans la spec que la `phase` tombe au pas 2 (convention R18), car la spec liste `phase` au pas 1.
7. RETOUCHES BLOQUANTES : aucune.
8. NON VÉRIFIÉ : le code des formules R82, R83, R84 n'a pas été relu ligne à ligne (la consigne demande les lancements et la confrontation, que j'ai faits) ; le détail des 31 tests de `TestsDesDuelsAuSol` n'a pas été relu, seulement leur réussite. Après mon lancement, `jeu/sorties/` contient mes journaux : `./simu nettoyer` les vide.
9. POUR RAPHAËL : rien à passer maintenant, les tâches 2.3a et 2.3b sont jointes à la fiche de la tâche suivante. Pour voir lui-même : `./simu situation s34-force-surface --graine 1` dans `jeu/` ; il doit lire l'empreinte `eb1f.92d5.7f83` et voir A7 reculer au trot sur la limite de la surface avant le coup franc.
10. AVIS (CTO) : non demandé au vérificateur.

### Tour 2

1. VERDICT : ACCEPTÉ AVEC RÉSERVES. Tout ce que le rapport annonce se retrouve ; aucun écart sur les règles fixes constaté ; les écarts au point 10 restent à trancher (réserves 4 et 5).
2. LANCÉ OU LU : `./simu verifier` : 1 427 sur 1 427. `./simu match --graine 42` : `024b.b2d3.1bc1`, bloc « Défense des tirs » sur 153 tirs (135 ouverts, 32 contrés, 0 hors surface). Graine 18 : `9c7b.fe0a.be79`. Les 12 situations : les 12 empreintes retombent exactement (s34 et s34-surface en graine 3). `s31` sur les graines 1 à 20 : `ballon_gagne` 15 (3, 6 à 12, 14 à 20), `defenseur_elimine` 3 (1, 2, 13), `faute` 2 (4, 5) : identique. `retarder_anticiper.py` : « aucun écart » (3 s) ; `defense.py` : « aucun écart » (2 min 16).
3. CONFRONTÉ À LA SPEC (journaux lus) : s30-pressing-5 tacle pas 6 ; s32-agressivite-1 aucune ligne duel, agressivité-5 duel pas 30 ; s33 dribble pas 2 ; s53 40 pas en `cadrage`, aucun duel ; s53-couvert et s53-dernier tacle pas 6 ; s54 : `elimine` 10 pas puis `retour` 30 pas, A4 posé à (-4,5 ; -5), soit (48 ; 5) dans le repère de la spec ; s54-sans-retour : `couverture` 30 pas ; s34 et s34-surface : faute puis `coup_franc`, `ballon_mort`, remise au pas 80, coup franc posé à 36,00 pour la surface. Conforme.
4. INTERRUPTEUR : lu `TestsDesDuelsAuSol.cs:677-686` (graines 42 et 18 retrouvent `23da.9090.8cd2` / `bb27.28cf.bbce`), `TestsDuTacleEtDuDribble.cs:404-414` (graines 1, 42, 43, 2026, 18) et `Interrupteur_Situations` (liste figée dans `empreintes-avant-tacle.json`). Les tests passent. Je n'ai pas compté les 93 situations une à une : le test lit la liste du fichier de référence.
5. RELEVÉ MATCH 42, recompté moi-même dans le journal : tacles 37 (14+1 gagnés, 15+1 manqués, 6 fautes), dribbles 13 dont 5 réussis, tirs 153, buts 52 : identique au rapport. Écarts du point 10 : (a) s20-adversaire (passe en retrait attendue, A7 dribble) ; (b) s48 ; (c) s50-cran-3 ; (d) lectures de R102 ; (e) bord de R47 à 90 pile ; (f) R103 quasi invisible (1 joueur-pas en match). Tous honnêtement déclarés, aucun caché. Non vérifié : je n'ai pas relancé les situations s20-adversaire, s48, s50-cran-3.
6. RETOUCHES, non bloquantes : (i) `design-technique` doit trancher (a) : corriger la spec de S20-adversaire ou la situation. (ii) À VALIDER PAR RAPHAËL ou le CTO : les lectures (d) de R102. (iii) Le signal 52 buts en 76 min et R103 presque invisible restent des signaux, jamais des cibles : à confier à `design-equilibrage` / `design-tactique`, sans régler un chiffre. (iv) Le signal S31/S30 (deux comptes au bord de l'intervalle) est honnêtement noté ; à mesurer sur plus de graines en 2.6.
7. COMMENT RAPHAËL PEUT CONTRÔLER : les commandes du rapport (points 11 à 13) marchent telles quelles. Une réserve de lisibilité : le terme « Ce qu'elle montre » de `./simu situation` donne les attendus ; mais le total d'issues se lit dans le journal `.jsonl` ou la page `.html`, pas dans l'affichage du terminal, que le rapport ne dit pas. Réserve mineure.

## 2026-12-15 : evitement du duel

### qualite-simulation

### Tour 1

VERSION DU JEU : moteur à agents, version 1, scénario `base`, code et réglages du 2026-12-15 (aucun changement fait). Empreintes de contrôle retrouvées : graine 1 `b35d.7914.12d3`, graine 42 `024b.b2d3.1bc1`, conformes au LISEZMOI.
GRAINES : 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 42, 18. VOLUME : 12 matchs complets (`./simu match --graine N`), soit 18 302 passes, 4 743 possessions, 623 duels.
SCRIPT : `jeu/outils/mesure_evitement_duel.py` (lecture seule des journaux de `jeu/sorties/matchs/`). Pour rejouer : lancer les 12 `./simu match --graine N`, puis `python3 -I jeu/outils/mesure_evitement_duel.py 1 2 3 4 5 6 7 8 9 10 42 18`.

#### Ce que le journal permet, et ne permet pas
- Il écrit chaque passe, tir, conduite, duel, possession (avec la cause du changement) et, à chaque pas, la position de tous les joueurs et le geste du porteur. Les distances aux défenseurs sont donc reconstruites depuis les positions.
- Il n'écrit PAS les valeurs que le porteur donne à chaque option (passe, dribble, tir, conduite), ni les options qu'il a écartées. On ne voit donc jamais pourquoi il a choisi la passe. Le geste `PASSER` de la trame arrive quand le ballon est déjà parti : les décisions sont comptées à partir des événements.

#### 1. Possessions (12 matchs, 395 possessions par match)

| Mesure | Valeur |
|---|---|
| Passes tentées par possession | 3,8 en moyenne (médiane 4) ; réussies 3,3 (médiane 3) |
| Possessions sans passe réussie / 1 / 2 / 3 | 26,7 % / 10,6 % / 9,3 % / 9,7 % |
| Possessions à 5 passes réussies ou plus / 10 ou plus | 34,2 % / 2,9 % |
| Passes par équipe et par match | environ 760 (1 525 par match) |

Cause de la perte de possession (part des 4 743 possessions) :

| Cause | Part |
|---|---|
| Passe ratée (interceptée 38,5 ; contrée au départ 2,4 ; ballon libre 1,6 ; sortie 0,8) | 43,3 % |
| Dégagement (intercepté 9,0 ; touche 3,2 ; autres 0,8) | 13,0 % |
| Tir (but 11,5 ; sorti ou contré 10,4 ; arrêté 6,9 ; ballon libre 5,8) | 34,6 % |
| Tacle ou duel | 7,0 % |
| Faute | 1,4 % |
| Contrôle raté | 0,6 % |
| Sortie de ligne autre / fin de période | 0,1 % |

Les tirs finissent près de 35 % des possessions et on compte 45 buts par match : signal déjà connu (doc LISEZMOI), hors sujet ici.

#### 2. Passes réussies en jeu (hors coups de pied arrêtés, 14 715 passes)

| Mesure | Valeur |
|---|---|
| Défenseur adverse le plus proche du receveur à la réception : < 2 m / < 4 m / > 8 m | 10,7 % / 47,7 % / 6,3 % |
| Distance moyenne / médiane de ce défenseur | 4,4 m / 4,1 m |
| Passeur avec un défenseur à < 2 m / < 3 m à la frappe | 39,0 % / 69,6 % des passes en jeu |
| Issue de la passe selon la pression sur le passeur (reçue / interceptée / contrée) | < 2 m : 83,3 / 12,1 / 4,5 ; 2-3 m : 92,4 / 6,2 / 1,3 ; > 5 m : 84,2 / 14,9 / 0,5 |
| Adversaires à < 2 m de la ligne passeur-arrivée à la frappe (presseur collé au passeur écarté) | 0,15 en moyenne ; aucun dans 86 % des cas |
| Adversaires à < 3 m de cette ligne | 0,44 en moyenne ; aucun dans 62 % des cas ; deux ou plus dans 6 % |
| Passeur pressé (< 2 m) : coéquipiers « libres » (5 à 40 m, à plus de 4 m de tout adversaire, ligne sans adversaire à < 2 m) | 4,9 en moyenne ; 0 option dans 0,1 % des cas ; 3 options ou plus dans 94,5 % |

Limite : la ligne est mesurée à l'instant de la frappe, avec les positions du moment ; elle ne dit pas qui s'y déplace ensuite. Le journal ne donne pas la « menace » telle que le passeur la juge.

#### 3. Décisions du porteur avec un défenseur à moins de 3 m

| Décision | Total (12 matchs) | Dont défenseur < 3 m | Part des décisions prises sous pression |
|---|---|---|---|
| Passe | 16 955 | 11 794 (69,6 %) | 53,9 % |
| Attendre (temporiser) | 21 158 débuts | 7 211 (34,1 %) | 33,0 % |
| Conduite | 10 465 | 1 101 (10,5 %) | 5,0 % |
| Tir | 1 864 | 821 (44,0 %) | 3,8 % |
| Dégagement | 780 | 780 (100 %) | 3,6 % |
| Dribble (`duel` déclencheur `dribble`) | 171 | 171 (100 %) | 0,8 % |

Lecture par épisode (le porteur a un défenseur à < 3 m, jusqu'à ce que cela cesse ; 13 722 épisodes, 0,3 s en moyenne) : 81,0 % finissent par une passe, 5,7 % par un dégagement, 5,4 % par un tir, 5,4 % par une sortie de la zone en gardant le ballon, 1,7 % par un tacle subi, 0,7 % par un dribble.
Rapport dribbles / passes faites sous pression de moins de 3 m : 171 pour 11 794, soit 1,4 %.

#### 4. Duels par match (graines 1 à 10, 42, 18) et repère réel

| Mesure | Jeu | Repère réel (fiches `recherche/statistiques/01` et `03`) |
|---|---|---|
| Duels par match | 51,9 (de 47 à 62 selon la graine) | Au sol environ 43 (calcul fragile, définition Opta) ; 70 à 86 avec l'aérien ; autres définitions de 90 à 235 : aucun total unique |
| Tacles (déclencheur `tacle`) | 37,7 par match ; 52 % gagnés par le défenseur, 33 % battus, 15 % faute | Tacles tentés 15 à 18 par équipe, soit 30 à 36 par match, environ 60 % gagnés |
| Dribbles (déclencheur `dribble`) | 13,2 par match, plus 1,1 « tacle et dribble » ; 43 % réussis | Tentatives de dribble 36 à 39 par match, réussite 47 à 52 % (Opta, fiche 01) |
| Dribbles pour 100 passes | 1,0 | 3,5 à 4,5 (calcul de la fiche 04, confiance faible) |
| Passes par équipe | environ 760 | 425 à 475 |
| Interceptions (passes ou dégagements interceptés) par équipe | environ 94 (passes seules : 76) | 7,4 à 9,6 (définition Opta, peut différer de la nôtre) |

Le nombre de duels n'est donc pas bas en soi : ce sont des tacles lancés par le défenseur (73 % des duels). Ce qui manque est le duel voulu par le porteur : 13 dribbles par match contre 36 à 39 réels.

#### Ce que les chiffres suggèrent sur (a), (b), (c)
- Le porteur passe très souvent avec un défenseur collé (70 % des passes avec un défenseur à < 3 m, 39 % à < 2 m) et le dribble est choisi dans 0,8 % des décisions sous pression : le comportement décrit par Raphaël existe bien dans les journaux.
- Il y a presque toujours une sortie facile : 4,9 coéquipiers libres en moyenne quand le passeur est pressé, jamais zéro. Un receveur sur deux a plus de 4 m de marge et les lignes de passe sont sans adversaire proche dans 62 à 86 % des cas. Cela va dans le sens de (b) (marquage et fermeture des lignes trop lâches) : l'option libre est là, et ce serait vrai même avec un passeur parfaitement réaliste.
- Pour (a) (capacité à trouver le libre) : le journal ne montre aucune valeur de décision, on ne peut donc ni confirmer ni écarter. La passe sous pression de moins de 2 m réussit 83 % du temps, ce qui rend le choix de la passe rentable dans le jeu, quelle que soit sa cause.
- En sens contraire de (b) : les passes interceptées sont bien plus nombreuses que le repère réel (environ dix fois, définitions possiblement différentes) : les défenseurs coupent beaucoup de passes, mais après leur départ. Ils n'empêchent pas le passeur de jouer et ne rendent pas la passe moins attirante au moment du choix.
- Autre piste, ni (a) ni (b) : l'attente (temporiser) pèse 33 % des décisions sous pression, plus que la conduite et le dribble réunis. Le porteur attend plutôt que de dribbler.
- Verdict : compatible avec (c), un mélange. Rien ne permet de classer (a) devant (b) avec ces journaux.

#### Ce qu'on ne peut pas conclure
- Aucun repère réel trouvé dans `recherche/` pour la distance du défenseur le plus proche du receveur, ni pour le nombre d'options libres du porteur : on ne sait pas si 4,4 m et 4,9 options sont trop ou normaux. (StatsBomb non utilisé, comme demandé.)
- La part réelle de passes faites sous pression (une seule valeur, 10,5 % en Serie A, définition différente : passes réussies sous pression rapportées à toutes les passes) n'est pas comparable à notre 39 % de passes avec un défenseur à < 2 m.
- Le choix « dribble contre passe » du porteur réel n'a aucune source chiffrée dans la fiche 04.
- Les interceptions réelles et les nôtres ne sont pas forcément la même définition.
- Douze matchs d'un moteur qui produit 45 buts par match : les ordres de grandeur sont fiables, pas les décimales.
- Longueur moyenne des passes (repère 16,3 m) : pas mesurée ici.

#### Retouches candidates pour 2.6 (non codées, non chiffrées, chacune à sourcer avant d'être codée)
1. D'abord un outil de mesure, pas une règle : faire écrire dans le journal les notes que le porteur donne à passe, dribble, conduite, tir et attente à chaque décision, et les défenseurs qui menacent la ligne choisie. Sans cela, (a) et (b) restent indiscernables.
2. Côté (b) : la façon dont le défenseur proche d'un adversaire sans ballon se place et se serre (réglages `marquage.distance`, `marquage.rayon`) ; comportement réel à sourcer : distance de marquage d'un défenseur à son vis-à-vis hors ballon.
3. Côté (a) : le coût que le passeur attribue à une passe jouée sous pression (la passe sous pression de moins de 2 m est contrée 4,5 % du temps contre 0,5 % sans pression) et à la ligne jugée ; comportement réel à sourcer : choix passe ou dribble sous pression.
4. Côté porteur : la valeur de l'attente sous pression (33 % des décisions) et celle du dribble face à un défenseur isolé ; comportement réel : tentatives de dribble 36 à 39 par match, un dribble tenté face à un défenseur seul plutôt qu'une passe de sécurité. Une seule retouche à la fois, pour voir l'effet de chacune (règle de l'équipe).
5. Demande à la Recherche football : distance du défenseur le plus proche au receveur à la réception, et part de passes jouées sous pression (hors StatsBomb).

À VALIDER PAR RAPHAËL : l'ordre des retouches (point 1 d'abord, c'est-à-dire mesurer avant de changer une règle).

Autres signaux, hors de ma mission : 45 buts par match (déjà connu) ; passes par équipe 1,7 fois le repère réel.

Les 12 journaux (environ 0,9 Go) sont restés dans `jeu/sorties/matchs/` ; `./simu nettoyer` les efface, tout se refabrique.

## 2026-12-15 : joueur depasse

### qualite-verificateur

### Tour 1

VERDICT : ACCEPTÉ avec réserves (deux réserves, toutes deux sur des fichiers de calcul de la spec, aucune sur le code ni sur les empreintes).

#### Ce que j'ai réellement fait
- Lu : CompenserUnPartenaireDepasse.cs, ReglagesDeLaCompensation.cs, le `git diff` de DecisionDesJoueurs.cs, LeDefenseurDesigne.cs, MoteurAgents.cs, NomsDesReglages.cs, agents.json ; R106, R107 et leurs sections dans specs/moteur-de-match/01-etapes-1-2.md ; le `git diff` de tous les tests.
- Lancé : `./simu verifier` ; `./simu match --graine 42` et `--graine 18` ; `./simu situation <nom> --graine 1 --sans-ouvrir` pour les 114 situations d'avant (liste prise dans tests/references/empreintes-avant-compensation.json) et pour s57, s57-ligne, s57-ligne-sans-compensation, s57-sans-compensation, s62, s62-sans-compensation, s62-seul, s50-ballon-bas ; `python3 specs/moteur-de-match/calculs/compensation_tete_tir.py` ; lecture des journaux de s55-fort, s57*, s62*.
- Je n'ai pas modifié le code. J'ai seulement relancé des situations, qui réécrivent des fichiers dans jeu/sorties/ (dossier de sorties, vidable par `./simu nettoyer`).
- Je n'ai pas lu les rapports design-tactique, design-tactique-tour-2 et tech-moteur-ia (tour 1) en entier. Pour le tour 2 de la Technique, je n'ai lu que les passages sur s55-fort et sur les 4 situations. Les points 72, 103, 104, 105 ne sont lus qu'à travers R106 et R107 qui les citent.

#### Constats

**(1) Conformité du code à R106 et R107 : conforme.**
- Une seule valeur nouvelle, `compensation.marge` = 1 (mètres), dans agents.json. Son mécanisme commence par « SANS SOURCE, point 72 ». NomsDesReglages passe de 214 à 215 noms, et ReglagesDeLaCompensation ne lit que ce nom. Une valeur négative est refusée, et le test existe.
- R107 : la seule modification du code dans DecisionDesJoueurs.cs est `allure = 1.0` quand `CourtVersLaLigne` est vrai (plus un compteur). Aucune ligne n'écrit de motif, et `motif = rm` reste celui de la cible finale. `CourtVersLaLigne` ne contient aucun `motif =`. Il lit seulement le motif du joueur, pour écarter les motifs « interception » et « ballon libre » (conditions de R107).
- Journal, lu sur s57-ligne : A4 garde `alignement` sur les 41 trames. Aucune trame ne porte `retour` pour R107.
- R106 : le rang (non-dépassés d'abord), le cas (e), le couvreur écarté seulement au cas (d), et l'ordre (a), (b), (c), (e), (d) sont conformes à R106. Il n'y a aucune mémoire, et le test se refait à chaque pas sur la photo.
- Un interrupteur de test, `SansCompensation`, hors du fichier de réglages. `SansTacleNiDribble` éteint aussi R106 et R107 (choix permis par la spec).

**(2) `./simu verifier` : conforme.**
- Résultat : « TOUS LES TESTS PASSENT (1535 sur 1535) », 0 en échec.
- Aucun test supprimé ni affaibli. Le diff des tests (13 fichiers modifiés plus TestsDeLaCompensation.cs nouveau) ne contient que : des comptes mis à jour (214 à 215 valeurs, 114 à 121 situations, listes de noms) ; les empreintes changées (voir 3) ; les lignes de mesure du match 42 relevées de nouveau (P12 : 157 à 134 tirs, 43 à 30 contrés, triangle 134/23 à 126/8, et les lignes l[5] à l[11] de TestsDeLaRetoucheDeLAxe, recalculées dans ce fichier) ; des assertions ajoutées (R107 allure 1 et motif gardé, `EnRetourContre` nul) ; un paramètre optionnel `photos` ajouté à un assistant.
- Chaque ligne supprimée a sa remplaçante, et aucune assertion n'est retirée sans remplacement.
- Changements de valeur d'empreinte tous expliqués par R106 et R107 : s27-engagement, s14-courte, s14-longue et s55-fort, les empreintes de match 42 et 18, et les empreintes de référence (graines 1, 42, 43, 2026 et réglages).
- Les valeurs P12 et du « relevé du 14 » sont de nouveaux relevés, pas des cibles : c'est ce que la spec dit.

**(3) Empreintes : conforme.**
- Graine 42 : `5f64.729b.7f25` (attendu). Graine 18 : `f75c.e36f.bc40` (attendu).
- Éteintes : le test `Interrupteur_Matchs` compare à tests/references/empreintes-avant-compensation.json, et les assertions du test exigent 42 = `a31f.2919.28da` et 18 = `e392.8343.3336`. Il passe, ainsi que `Interrupteur_Situations`, qui rejoue 114 situations et leur exige leur empreinte d'avant. Ce fichier de référence est non suivi par git, mais ses valeurs de graine 42 et 43, etc., sont celles de l'ancien empreintes-agents.json (HEAD).
- `SansTacleNiDribble` : test existant TestsDesDuelsAuSol, 42 = `23da.9090.8cd2` et 18 = `bb27.28cf.bbce`, inchangé et passant.
- Je n'ai pas relancé les interrupteurs à la main : ils ne sont pas dans la ligne de commande. Je me fie aux tests, qui passent et dont j'ai lu les assertions.
- Situations changées, vérifiées sur les 114 avec la graine 1 : exactement 4, s14-courte (`814b.a22b.b6b0` à `03df.0889.d23d`), s14-longue (`f9d1.bdeb.1289` à `a751.4319.9e1e`), s27-engagement (`1431.5bda.620e` à `4ef5.dc9a.ce05`), s55-fort (`f91f.ce57.c2b0` à `20bc.4a35.c5dd`). Les 110 autres sont identiques, dont s25, s50-ballon-bas, s56-part, s61-tir et s61-jambes.
- Cause de s55-fort : confirmée par le journal. À la trame du pas 24, le carré 5 est en x = −1,69 et le ballon en x = −1,68. Dans le repère de B, le carré 5 est donc à u = 54,19 et le ballon à 54,18. Il est 1 cm plus haut, borne exclue, et sa cible est derrière lui, donc R107 joue légitimement (allure 1). La position diffère de 1 cm ensuite, sans changer les événements (rapport tech-moteur-ia-tour-2, doute 1). La règle est appliquée comme écrite. Un cas de borne à valider reste pour design-tactique, c'est déjà signalé dans le rapport technique. Je n'ai pas pu isoler l'effet de R107 sur s55-fort en l'éteignant, car l'interrupteur n'est pas accessible en ligne de commande. La conclusion s'appuie sur le journal et sur la lecture du rapport.
- Pour s14-courte, s14-longue et s27-engagement, je n'ai pas vérifié leur cause individuellement : seulement qu'elles changent et que les autres non.

**(4) S57 et S62 : conforme.**
- `./simu situation s62-seul --graine 1` : `b4ee.6ccf.ad2b` (attendu). `s50-ballon-bas` : `a9df.88fd.acbd` (attendu, inchangé). Les autres relevés : s57 `8ec6.b6cf.9b8e`, s57-ligne `23f8.1d6e.254c`, s57-ligne-sans-compensation `3910.9be0.a13e`, s57-sans-compensation `b34b.4097.4e94`, s62 `5700.1878.2d85`, s62-sans-compensation `ea53.1492.2e61`. Ils sont égaux à ceux inscrits dans les tests, qui passent.
- Rôles lus dans les motifs de la trame (le journal n'a pas de ligne « désignation ») et comparés à compensation_tete_tir-sortie.txt :
  - S62 : A6 cadre dès le pas 1 ; à la trame 4, A4 prend `cadrage` et A6 `couverture`, ce qui correspond à « pas 4 : A4 » (cas (e)) et la suite ne change plus. Sans compensation : l'échange se fait aux trames 26 et 36, ce qui correspond à « pas 26 : A4, pas 36 : A6 ». S62-seul : A6 garde `cadrage`, ce qui correspond.
  - S57 : A4 `cadrage`, A6 `couverture` dès le pas 1 et pour toute la durée, ce qui correspond à « A4 jamais A6 ». Sans compensation : A6 cadre, A4 couvre, ce qui correspond.
  - S57 ligne : le motif d'A4 est `alignement`, jamais `retour` (R107 tour 2).
- Les tests de sens 7, 9, 10, 11, 12 à 15 sont présents (TestsDeLaCompensation.cs) et passent. Ils contiennent la garde « aucune ligne duel ni faute ».

**(5) `compensation_tete_tir.py` : « RÉSULTAT : aucun écart » obtenu, avec deux réserves.**
- Sortie identique à compensation_tete_tir-sortie.txt, sauf une ligne : la ligne 19 de la sortie enregistrée dit « compensation.marge 1,0 m (valeur de départ : pas encore dans agents.json) ». Le script actuel affiche la ligne sans ce commentaire. Le fichier -sortie.txt est donc légèrement périmé.
- **Réserve 1 : le calcul est resté sur l'ancienne lecture de R107.** Le script écrit encore, aux lignes 389, 401 à 404 et 411, le motif `retour` pour A4 de S57-ligne (« A4 court (motif « retour ») des pas 1 à 24 »). Il vérifie même « motif retour au pas 1, puis alignement ». Or R107 (tour 2) et le code donnent `alignement` tout du long. Le script passe parce qu'il modélise l'ancienne règle, pas parce qu'elle est vraie. Les pas (24 avec R107, 28 sans) et les vitesses (6,00 et 4,90 m/s) ne sont pas concernés par le motif. À corriger par la Technique : le script, puis la sortie, et les lignes 70 et 321 du fichier -sortie.txt (reportées dans la spec).
- **Réserve 2 : le texte de la spec renvoie à ces lignes** (« A4 court (motif retour) »). À vérifier lors du report dans le tableau des situations, ce n'est pas du code.

**(6) Compteurs de `./simu match` : conforme à la spec.**
- Deux lignes après « Tacles sans objet » et « Duels au sol… CORRECT » :
  - graine 42 : « Relais de compensation (R106, cas (e)) : 200 ; désignations où un joueur dépassé a cédé la place : 655 » et « Retours de ligne en course (R107) : 8031 joueurs-pas (803,1 s de course cumulées) ».
  - graine 18 : 228 relais, 731 désignations où un joueur dépassé a cédé la place, 8115 joueurs-pas (811,5 s).
- Ces nombres sont des relevés, jamais des cibles. Ils ne sont pas dans le journal ni dans l'empreinte. Un relais environ tous les 212 pas (42498 pas / 200) est plausible, mais ce n'est pas à moi de le juger.
- Autres lignes de la mesure « Défense des tirs » (match 42) : 134 tirs, 126 ouverts, 8 avec un défenseur, 30 contrés (22,4 %), 0 hors surface.

#### Règles fixes
Aucune violation : aucun vrai nom (Équipe A et B), le moteur de match produit le résultat, aucune valeur ne règle un score ni un nombre de tacles, une seule valeur nouvelle sans source marquée comme telle.

#### À reprendre (avant d'enregistrer, non bloquant pour le code)
1. specs/moteur-de-match/calculs/compensation_tete_tir.py (lignes 389, 401 à 404, 411) : encore le motif `retour` pour R107. À aligner sur R107 tour 2 (motif `alignement` gardé), puis relancer et recopier la sortie.
2. specs/moteur-de-match/calculs/compensation_tete_tir-sortie.txt : ligne 19 périmée, et lignes 70 et 321 (motif « retour »). À régénérer après la correction du script.
3. À VALIDER PAR RAPHAËL, déjà signalé par la Technique : s55-fort, cas de borne de R107 (1 cm au-dessus du ballon, borne exclue). La règle est appliquée comme écrite et aucun événement ne change. Aucune action de ma part.

#### Comment Raphaël peut contrôler
- `cd jeu` puis `./simu verifier` : doit finir par « TOUS LES TESTS PASSENT (1535 sur 1535) ».
- `./simu match --graine 42` : « Empreinte : 5f64.729b.7f25 », puis en bas les deux lignes « Relais de compensation… 200 » et « Retours de ligne en course… 8031 joueurs-pas ».
- `./simu match --graine 18` : « Empreinte : f75c.e36f.bc40 ».
- `./simu situation s62-seul --graine 1` : « Empreinte : b4ee.6ccf.ad2b ». `./simu situation s62 --graine 1` : `5700.1878.2d85` ; ouvrir la page : à partir du pas 4, A4 cadre le porteur et A6 couvre.

## 2026-12-15 : notes du porteur

### Vérification : notes du porteur (`--notes-du-porteur`)

### Tour 1

VERDICT : ACCEPTÉ, avec réserves mineures qui ne bloquent pas.

FAIT : j'ai vérifié les 6 contrôles en relançant moi-même les commandes. J'ai copié le rapport dans `/home/user/jeu-gestion-foot/memoire/seances/2026-12-15-notes-du-porteur/qualite-verificateur.md` (titre `# …` puis `## Tour 1`). Ce fichier est un résumé du même contenu, pas une copie mot pour mot de ce message. Je n'ai modifié aucun code.

FICHIERS : `/home/user/jeu-gestion-foot/memoire/seances/2026-12-15-notes-du-porteur/qualite-verificateur.md`. Je n'ai rien écrit dans `qualite/rapports/`.

PREUVES, contrôle par contrôle :
1. **Logique de choix : conforme.** `Decider` fait Evaluer, puis Choisir, puis le repli R50 (`PasseAuPlusProche`) ou R71 (`Degager`), dans le même ordre qu'avant. Le geste imposé n'a toujours pas de repli. `Meilleure` est la boucle de `Choisir` extraite telle quelle, avec le même `>` strict. Dans `Evaluer`, l'ajout du détail se fait avant le bruit de R48 et ne tire rien : les deux tirages par option sont inchangés. Sans observateur, rien de plus n'est calculé.
2. **Empreintes : conformes.**
   - Graine 42 : `a31f.2919.28da`, sans l'option comme avec. Le md5 du journal est identique avant et après.
   - Graine 18 : `e392.8343.3336`, sans l'option comme avec.
   - Décisions notées : 4213 (graine 42) et 4125 (graine 18).
   - `s41` : l'option n'existe pas pour `situation`, donc je ne l'ai pas lancée. Je m'appuie sur le test qui compare s41, s20-adversaire, s14-longue et s40 avec et sans observateur. Il passe dans `verifier`, mais la preuve est indirecte.
3. **Tests : conformes.** `./simu verifier` donne 1505 sur 1505, 0 en échec, en 2 min 33. Le seul fichier de test touché est `TestsDesNotesDuPorteur.cs`, qui est nouveau. Aucun test existant n'est modifié, donc aucun n'est affaibli.
4. **Format du fichier de notes : conforme à la LISEZMOI.** Je l'ai relu avec un script Python en lecture seule.
   - Ligne 1 : l'en-tête, avec `format: notes-du-porteur` et `version_format: 1`.
   - Ensuite 4213 lignes `decision`, aux `pas` croissants. Les champs et leur ordre sont ceux décrits, avec `null` quand un champ est sans objet.
   - Dernière ligne : `fin`, avec `decisions: 4213` et l'empreinte `a31f.2919.28da`.
   - La première décision est le 7 de l'équipe A, `remise`, `choix: passe_sol`, cible 11, au pas 1.
   - Les fichiers pèsent environ 11 Mo.
5. **Sans l'option : aucun fichier ni coût mesurable.** Les dates des fichiers `.decisions.jsonl` n'ont pas bougé après `match --graine 18` sans l'option. `match --graine 43` sans l'option n'a créé que le journal. Durées : 7,8 s et 8,1 s sans l'option, 7,6 s et 8,3 s avec. L'écart est du bruit.
6. **Script de mesure : mêmes chiffres que le rapport.** `python3 -I jeu/outils/mesure_evitement_duel.py --notes-seulement 42 18` redonne tous les chiffres : 8061 décisions, 2591 sous 3 m (32,1 %), passe +0,0877 choisie à 73,2 %, dribble 16,5 % et 1,4 %, p = 0,731 contre 89,1 % reçues, 3,97 passes ouvertes par décision. Il redonne aussi « Dribble à la meilleure note mais passe choisie : 0 sur 2591 » et « Choix différent de la plus haute note : 0 ».

Règles fixes : monde fictif, le moteur produit le résultat, rien de hors périmètre, tout en français.

À VALIDER PAR RAPHAËL : rien. Les trois choix d'outillage signalés par l'auteur (fichier à part, gardien compté dans la distance, option réservée à `match`) ne touchent pas aux règles du jeu.

RÉSERVES (non bloquantes) :
- Le refus de l'option avec le moteur factice n'a pas été vu directement. Ma tentative a buté sur l'erreur « Scénario inconnu : base », qui arrive avant. Seul le test couvre ce refus, et il passe.
- Les fichiers `match-42.decisions.jsonl` et `match-18.decisions.jsonl` (environ 11 Mo chacun) restent dans `jeu/sorties/matchs/`. `./simu nettoyer` peut les effacer.
- Les chiffres ne portent que sur 2 matchs, comme l'auteur le dit lui-même. Les lectures « penche vers (b) » restent à confirmer par `qualite-simulation` et `design-equilibrage`. Je ne les valide pas.
- Hors de ma spécialité : le format `notes-du-porteur` v1 n'est pas décrit dans `specs/modele-de-donnees.md`. À signaler à `tech-architecte`.

CE QUI RESTE : rien de ma part. Je n'ai rien retenu de nouveau sur l'utilisateur à mettre en mémoire.

## 2026-12-15 : passeur et s56

### qualite-verificateur

### Tour 1

1. VERDICT : ACCEPTÉ. Tout ce que la consigne demandait de lancer a donné le résultat annoncé. Une seule mesure du relevé reste invérifiable (point 3 de « Écarts »), sans conséquence sur l'acceptation.
2. CE QUI A ÉTÉ LANCÉ OU LU : `./simu verifier` : 1333 sur 1333, TOUS LES TESTS PASSENT (2 min 12). `./simu match --graine 42` : `23da.9090.8cd2`, 183 tirs ; `--graine 18` : `bb27.28cf.bbce`, 160 tirs. Situations graine 1 : `s56-part` (`90f7.9920.af6b`) : événement `anticipation` du B5 au pas 1, issue `fausse`, pas_fin 10 ; `s56` (`97df.45b4.02fa`) : A7 conduit au pas 2, aucune anticipation ; `s55` (`8390.94a2.f204`) : pas d'anticipation ; graine 3 (`deaf.2ea2.db11`) : B5 part au pas 1, issue `juste`, cause `evidente` ; `s12-qualite-90` (`2750.5c05.36ad`) : passe de A7 vers le 10 au pas 2. `anticipations_du_match.py` sur le journal du match 42 : 32 anticipations, juste 22, fausse 10, interrompue 0 (conforme). Quatre programmes de calcul (`passeur_ligne`, `retarder_anticiper`, `compensation_tete_tir`, `defense` ; ce dernier 2 min 16) : « aucun écart » chacun (les trois premiers ont été lus par leur dernière ligne ; `passeur_ligne` affiche ses tableaux et je n'ai pas relu sa ligne finale, qui était hors de la fin de sortie).
3. ÉCARTS : (a) Interrupteurs : `LectureDuPasseurJusquaD` seul est porté par `TestsDeLaLigneLueAuTemps.cs` (l. 365-395) : 87 situations et graines 1, 42, 43, 2026, 18 ; les valeurs `2b41.e54a.fa97` (42) et `bdb3.d5a0.2942` (18) sont écrites dans le test et dans `tests/references/empreintes-avant-passeur.json` ; le test exige aussi que le moteur du jeu en ait une autre pour la 42 ; il ne règle jamais l'interrupteur (`Assert.False`). Avec `SansAnticipation` : `TestsDeLAnticipation.cs` (l. 27, 164-192) porte `LectureDuPasseurJusquaD = true` en plus, et retrouve `b26e.c395.8c36` / `1387.191d.1fbc` (fichier `empreintes-avant-anticipation.json`) : conforme à la ligne 9 du rapport. Ces tests passent dans les 1333, mais je ne les ai pas lancés isolément avec les deux interrupteurs retirés un à un. (b) Relevé du match 42 : mesures concordantes. Buts 64, tirs 183, anticipations 32 (juste 22 / fausse 10), passes tentées 1579 : refaits par moi, identiques au rapport. Les valeurs « avant » (buts 42, tirs 133, anticipations 48, juste 41, fausse 6) sont identiques au rapport du 14 (lignes 24-25). (c) Les passes tentées d'avant (1 734) ne figurent pas dans le rapport du 14 : je ne les retrouve que dans le rapport du 15 ; non vérifiées (je n'ai pas rejoué l'ancien moteur).
4. RETOUCHES DEMANDÉES : aucune bloquante. Non bloquante : le rapport du 15 donne 1 734 passes « avant » sans source relue ; ajouter cette mesure au relevé d'avant (la lecture d'avant est rejouable avec l'interrupteur) quand le lot apparié sera fait.
5. REMARQUE : les chiffres (buts 42 → 64, tirs 133 → 183) sont des signaux pour la 2.6, pas des cibles ; je n'ai constaté aucune valeur ajustée dans le code ni dans les tests. Défense des tirs en bas : 85,8 % de tirs ouverts, 0 tir hors surface, 95,1 % de tirs pris dans les 3 s après une passe reçue dans la zone de danger ; tireurs jamais isolés à plus de 8 m (0 sur 182) : rien d'incohérent dans ces lignes.
6. AUCUN COMMIT, AUCUN FICHIER DU CODE MODIFIÉ par moi. Sorties de simulation (`jeu/sorties/…`) écrites par les commandes demandées.

## 2026-12-15 : tacle et passe

### qualite-verificateur

### Tour 1

VERDICT : ACCEPTÉ

Réserves : aucune bloquante. Trois remarques en fin de rapport (aucune n'est un écart à R114).

#### Ce que j'ai réellement fait
- Lu R114 et S61 (specs/moteur-de-match/01-etapes-1-2.md, lignes 2103 à 2135 et ligne S61 du tableau, points 101 et 102), puis design-tactique.md et tech-moteur-ia.md.
- `git status` et `git diff` : relu en entier le diff de `jeu/src/Match.Agents.Physique/DuelsAuSol.cs` et de `jeu/src/Match.Agents/MoteurAgents.cs`.
- Lancé `./simu verifier`, `./simu match --graine 42`, `./simu match --graine 18`, et `./simu situation <nom> --graine 1 --sans-ouvrir` pour s55 et les 9 situations s61*. Lu les journaux dans `jeu/sorties/situations/`.
- Relu le `git diff` de tous les tests (hors liste des empreintes déjà citée plus bas).

#### Constats
1. Conformité du code à R114 : conforme. DuelsAuSol.cs : un seul ajout de logique, dans `JouerLesDuelsAuSol`, après le contrôle « à portée » (R81) : si le geste est un TACLER et que `gestes[vise]` est un PASSER, CENTRER, DEGAGER ou TIRER accepté, le geste est retiré (`DernierGeste = null`), un compteur est incrémenté, et `continue`. Aucun tirage, aucune ligne, aucun délai R84, aucune élimination, aucune anomalie. Le reste du fichier : commentaire, une fonction `EstUneFrappe`, un compteur (hors journal) : rien qui change le jeu. MoteurAgents.cs : 8 lignes ajoutées, uniquement l'exposition du compteur (2 endroits). Rien d'autre modifié dans ces deux fichiers. Le cas limite 4 (frappe acceptée mais non exécutée) est bien traité comme la spec le propose.
2. Le tacle un pas avant reste un duel : conforme. `s61-avant` : pas 1 `duel` `defenseur_elimine`, pas 2 `passe` recue, B4 « elimine » dans les trames (11 occurrences). `s61-avant-faute` : pas 1 `duel` `faute`, `faute` coup_franc, `ballon_mort`, aucune passe (l'`anomalie_technique` du pas 2 est signalée par la Technique, propre à la situation forcée).
3. Aucun tirage consommé : conforme. `s61` et `s61-sans-tacle` ont la même empreinte `7400.fbca.7c3c`.
4. Les 9 situations, graine 1, donnent ce que la spec dit :
   - s61 `7400.fbca.7c3c` : pas 1 `passe` recue, aucun duel, aucune faute, aucune anomalie, aucun « elimine » dans le journal.
   - s61-centre `49d5.8372.d3a0` : pas 1 `centre`, aucun duel.
   - s61-degagement `dda2.ec37.acc7` : pas 1 `degagement`, aucun duel.
   - s61-tir `0621.8d42.d11a` : pas 1 `tir`, aucun duel.
   - s61-sans-tacle `7400.fbca.7c3c` : identique à s61.
   - s61-conduite `7221.a76e.2462` : pas 1 `duel` `ballon_gagne` (comme avant R114).
   - s61-avant `fd35.8452.069e` et s61-avant-faute `a3b2.bfa5.a79d` : voir point 2.
   - s61-jambes `cd05.f901.139b` : pas 1 `controle` raté de B4 et `passe` contrée par B4 (contact R58 dans ses jambes), aucun duel au pas 1 (duels aux pas 3 : ballon au pied, hors R114, signalé par la Technique).
5. `./simu verifier` : « TOUS LES TESTS PASSENT (1492 sur 1492) », 0 en échec. Conforme à l'attendu.
6. Matchs : graine 42 `a31f.2919.28da`, graine 18 `e392.8343.3336` : conformes.
7. Compteurs de `./simu match` : graine 42 « Tacles sans objet (ballon parti au même pas, R114) : 17 » et « Duels au sol au pas d'une frappe du même porteur : 0, attendu 0. CORRECT » ; graine 18 : 12 et 0, CORRECT. Conforme.
8. Empreintes SansTacleNiDribble (42 `23da.9090.8cd2`, 18 `bb27.28cf.bbce`) : inchangées. Les références (`tests/references/empreintes-avant-tacle.json`, test `TestsDesDuelsAuSol` ligne 693, `TestsDuTacleSansObjet` ligne 265, `TestsDuTacleEtDuDribble`) ne sont pas modifiées (hors diff) et les tests passent.
9. Anciennes situations : une seule ligne d'empreinte change dans les tests, s55 (`790e.eb30.5f07` vers `8390.94a2.f204`). J'ai relancé s55 graine 1 : `8390.94a2.f204`. Cette valeur est celle d'avant la tâche 2.3c (elle figure dans HEAD, `empreintes-avant-tacle.json` ligne 96 et LISEZMOI). Journal de s55 : au pas 25, une `passe` du 10, aucune ligne `duel`, aucune faute : cohérent avec la raison donnée (le tacle du carré 5 au pas même de la passe est maintenant sans objet). Réserve d'honnêteté : je n'ai pas pu observer le compteur pour s55 seule ni rejouer l'ancien code ; la raison est établie par la cohérence (valeur historique exacte retrouvée, aucun duel au pas 25), pas par une trace directe.
10. Tests : aucun affaibli ni supprimé. Changements : listes et nombre de situations (105 vers 114), empreintes des matchs (json, `TestsDeLaDefenseDesTirs`, `TestsDeLaRetoucheDeLAxe` : valeurs recalculées, mêmes assertions), s55 plus 9 nouvelles lignes s61, nettoyage (`TestsDeNettoyer`, un nombre), et le test R84 : sa passe est datée du pas 2 (le défenseur éliminé au pas 1 laisse filer la passe), avec assertions renforcées (pas contrôlé) ; l'ancien cas (tacle et passe au même pas) devient un nouveau test R114 qui vérifie qu'il n'y a ni duel ni anomalie. Le changement de ce test R84 est justifié par R114 et expliqué dans son titre. 63 tests ajoutés (1429 vers 1492).
11. Règles fixes : aucun vrai nom ajouté ; le moteur produit le résultat ; aucun tirage de plus ; rien hors périmètre côté code (CommandeMatch.cs : seulement l'affichage des deux lignes de compteur).

#### À reprendre
Rien.

#### Remarques (sans effet sur le verdict)
- Les empreintes de situations autres que s55 ne sont pas relancées une à une par moi : elles sont couvertes par le test de fermeture des situations (passé dans les 1492), où seule la ligne s55 a changé.
- Le doute 1 de la Technique (la trame ne montre pas le TACLER sans objet) et le point 102 (pas de ligne de journal `tacle_sans_objet`, compteur seul) restent À VALIDER PAR RAPHAËL / le CTO ; le code suit la proposition de la spec.
- Phrase périmée du LISEZMOI sur le « pas 16 » (déjà fausse avant R114) : signalée par la Technique, non corrigée, hors périmètre.

#### Comment Raphaël peut le vérifier
Dans `jeu/` : `./simu match --graine 42` (empreinte `a31f.2919.28da`, 17 tacles sans objet, 0 duel au pas d'une frappe) ; `./simu situation s61 --graine 1` (une passe au pas 1, aucun duel) ; `./simu situation s61-avant --graine 1` (duel puis passe) ; `./simu verifier` (1492 sur 1492).

## 2026-12-16 : cycle 2 6 diagnostic

### qualite-realisme

### Les signaux (graine 42 / graine 18)
1. **Lignes de passe libres** (aucun adversaire, gardien compris, à moins de 1,5 m du segment). À chaque passe : 4,8 / 4,8 coéquipiers de champ sur 9 ont une ligne libre (52 / 53 %), dont 1,5 devant le porteur ; 0,3 d'entre eux sont à moins de 25 m du but. À chaque tir : 4,1 / 4,3 libres, dont 2,1 à moins de 25 m du but. Porteur échantillonné tous les 5 pas : 5,4 / 5,5 libres. Un porteur a donc la moitié de l'équipe disponible en permanence.
   Manque : **A2/A4, fermer les lignes par l'ombre de couverture** (le moteur marque l'homme au corps : motif `marquage` = 168 654 joueur-pas, `coupe_ligne` 1 069 seulement).
2. **Compacité sans ballon** (toutes les secondes, ballon tenu). Bloc de champ : 26,1 m de long, 42,4 m de large (identique aux deux graines). Écart défense-milieu 12,0 m, milieu-attaque 10,4 / 10,7 m. Adversaires entre la ligne défensive et la ligne d'attaque : 6,4 ; dont **3,2 sans aucun défenseur à moins de 5 m** ; 96-97 % des instants en ont au moins un.
   Manque : **A2, compacité en largeur et entre les lignes** (le bloc ne se resserre pas vers le ballon : 42 m de large ballon tenu) et A4 (les intervalles).
3. **Sortie sur le porteur** (1 297 / 1 299 nouveaux cadrages). Le sortant est celui qui atteint le point de cadrage (2 m devant le porteur, côté but défendu) le plus tôt dans **52 %** des cas ; rang moyen 1,8 ; dans **29 %** des cas il est à plus de 3 m du meilleur (jusqu'à 16 m). Sans partenaire côté but à moins de 15 m : 36 / 34 %. Autres attaquants à moins de 25 m du but laissés sans défenseur à moins de 8 m : 0 à 0,01 (porteur à moins de 35 m du but : 0,9 attaquants dangereux en moyenne, tous marqués au corps).
   Manque : **A1/A3, presseur choisi par l'accès et l'angle, avec couverture derrière** (la fiche : « pas le plus proche » au sens géométrique, mais ici ni le plus proche ni un choix lisible) ; et **A8/A10, lire toutes les menaces** : les attaquants dangereux ne restent pas libres, c'est le marquage individuel qui les tient, et c'est lui qui laisse le porteur et les lignes de passe ouverts.
4. **Zone dangereuse au tir** (111 / 115 tirs). Défenseurs de champ plus près du but que le ballon, dans les 25 m : 3,5 / 3,2 en moyenne (0 pour 2-3 % des tirs) ; mais dans le triangle ballon-poteaux : **0,10 / 0,04** (0 pour 90 / 96 % des tirs). Dans les 3 s avant le tir : 3,3 / 3,2 devant le ballon. Ils sont là, mais **à côté du couloir de tir** : à 4 devant et 0 sur la ligne (ex. graine 42, pas 140, 491).
   Manque : **A2/A20-A21, corps sur la ligne ballon-but, axe fermé** (ProtegerLAxe met des joueurs « entre le ballon et le but » par la profondeur, pas par la ligne de tir) ; les tirs contrés (21 %) viennent d'un seul cadreur, jamais d'une fermeture collective.

### Cinq exemples à rejouer (`cd jeu && ./simu rejouer --graine N`, aller au pas indiqué)
1. **Graine 18, pas 1540 (2 min 34)** : le 8 de A porte à 21 m du but. Le 7 de B (couverture) est à 2,6 m de lui, le 3 de B (marquage) à 10 m ; c'est le 4 de B, à 16 m, qui sort en cadrage (rang 4, 11 m de plus que le meilleur). Pas de couverture derrière lui ; deux attaquants dangereux autour (A10 et A11) ; tir de A10 au pas 1557.
2. **Graine 42, pas 22733 (37 min 53)** : le 10 de A porte à 32 m du but de B. Le 8 de B est à 0,7 m (motif `placement`) ; c'est le 3 de B, défenseur central à 13 m latéralement, qui cadre. Rang 6 sur 10, 13,6 m de plus que le plus proche.
3. **Graine 42, pas 14258 (23 min 46)** : le 11 de A porte à 32 m du but ; le 7 de B le marque à 1,2 m (`marquage`) pendant que le 6 de B, à 14 m de plus, sort en cadrage (rang 4).
4. **Graine 42, pas 696 (1 min 10)** : le 11 de A est à 12 m du but, le 3 de B cadre, aucune couverture à moins de 15 m derrière lui, 3 attaquants dangereux dans la zone ; tir au pas 697, cadré.
5. **Graine 42, pas 140 (0 min 14)** : le 10 de B tire à 13,6 m, le triangle ballon-poteaux est vide ; quatre défenseurs de A sont à sa hauteur ou un mètre derrière, en ligne sur x ≈ -40, aucun sur la ligne de tir. Même image au pas 491 (A11).

### Comportements collectifs manquants, du plus structurant au moins (fichiers de `jeu/src/Match.Agents.Decision/`, lus par leur en-tête, non modifiés)
1. **Fermer les lignes de passe par l'ombre de couverture** (A2, A3, A4) : aujourd'hui marquage au corps de l'adversaire proche. Code : `LaLigneLeMarquageLaCouverture.cs` (marquage), `Placement.cs`, `AnticiperUnePasse.cs` (coupe, rare).
2. **Désigner le presseur par l'accès au receveur et l'angle, avec un couvreur obligatoire derrière** (A1, A3, A9) : le sortant n'est le premier arrivé que dans la moitié des cas. Code : `LeDefenseurDesigne.cs`, `SortirSurLePorteur.cs`.
3. **Bloc court, resserré vers le ballon, lignes proches** (A2, A15) : largeur 42 m, trous de 10 à 12 m entre lignes. Code : `Placement.cs`, `TactiqueDeLEquipe.cs`.
4. **Lire toutes les menaces : se placer entre porteur et receveur, reculer en diagonale** (A8, A10, A7) plutôt que marquer chacun au corps. Code : `SortirSurLePorteur.cs`, `LaLigneLeMarquageLaCouverture.cs`.
5. **Protéger la ligne de tir et le couloir, pas seulement la profondeur** (A2, A20-A21) : défenseurs devant le ballon mais hors du triangle. Code : `ProtegerLAxe.cs`.
6. **Sortir ou attendre selon couverture, et relais coordonné quand le sortant est dépassé** (A9, A3) : 36 % de sorties sans couverture. Code : `CompenserUnPartenaireDepasse.cs`, `CouvrirLeDuel.cs`, `SortirSurLePorteur.cs`.

Réussi, à ne pas casser : les attaquants dangereux près du but sont presque toujours marqués ; la ligne s'aligne ; un défenseur est presque toujours devant le ballon près du but.

### Réserves
Point de cadrage et « couverture » sont mes définitions (2 m devant le porteur côté but ; partenaire plus profond à moins de 15 m). Distances à vitesse égale, sans temps de course. Je n'ai pas lu le code au-delà des en-têtes. `./simu nettoyer` lancé : sorties/ vidé (149 Mo) ; `rejouer` refabrique tout.

## 2026-12-16 : cycle 2 6 lot 1

### qualite-verificateur

VERDICT : ACCEPTÉ (3 réserves non bloquantes)

FAIT : lot 1 (R116, R117, R118) relu et rejoué. Aucun écart sur les règles fixes. Seul écart connu : S68 à reprendre par design-technique.

CONSTATS
1. Tout éteint : `./simu match --graine 42` = 6adb.4c65.52ef, graine 18 = 6902.564c.223a (message « éteinte par défaut »). Aucune ligne InlineData des situations anciennes modifiée ; 17 ajoutées. Seule l'empreinte des entrées « reglages » change (73fd.3784.d7cc -> 4098.5011.4780) : deux valeurs de plus dans agents.json, notée dans « a_lire ».
2. Trois propriétés bool (AvecOmbreDeCouverture, AvecRepartitionDesLignes, AvecLignesDejaFermees), fausses par défaut ; option --avec-fermeture-des-lignes ou regles_allumees. Lot allumé : graine 42 = abde.a9d4.c182 (41258 pas, 88 tirs, 59405 joueurs-pas ombre), graine 18 = fdfb.dd82.ccba, conformes au rapport technique. Tests des quatre états non relancés.
3. Aucun test affaibli : le diff des tests existants n'a que des ajouts (216 -> 218, 140 -> 157, listes). Aucun Skip ni Ignore.
4. Pas de « le plus proche » prédéfini (premier arrivé) ; ombre.rayon 8 m et ombre.distance_receveur 2 m déclarées sans source, aucune cible chiffrée.
5. R118 : DejaFermee appelle LaLigneDePasse.Prevoir puis FermetureDUnAdversaire, fermée si F >= 1.0. Pas de règle des 3 m ni couloir_ouvert dans FermerLesLignes.cs. Conforme à la décision de Raphaël.
6. Tableau LISEZMOI : 7 commandes relancées (s65 1d30.ce08.b6fa, s66 d7e4.c164.6e7f, s67 599d.f885.efe8, s69 4739.0834.eb49, s70 26b9.d889.3349, s67-doublon 2c21.da13.37dd, s65-sans-regle 941d.eca9.8d0a) : toutes égales. s70 = 60 pas, 10 événements. Pas de pose (14, 17, 21, 32) non contrôlés. 73fd.3784.d7cc n'apparaît que dans une phrase historique (ligne 885).

RÉSERVES NON BLOQUANTES
- LISEZMOI ligne 1090 : « 194 valeurs » périmé (218), déjà faux avant le lot.
- LISEZMOI ligne 1091 : liste des situations périmée (s01 à s03, placement), déjà ainsi avant le lot.
- S68 : 2 ÉCART connus, dits honnêtement dans le LISEZMOI et le rapport technique.

À VALIDER PAR RAPHAËL : lecture « f = 1 / pr » comme « f = 1 » ; critère du premier arrivé à attributs égaux ; point H (R38) non touché.

CE QUI RESTE : numéro de l'adversaire non affiché dans la visionneuse ; spec 01 sans les deux ombre.* ; 140 situations anciennes non rejouées une à une (confiance aux tests). `./simu nettoyer` lancé.

## 2026-12-16 : cycle 2 6 lot 2

### qualite-realisme-remesure

### Les chiffres (graine 42 / graine 18)
1. **Profondeur.** « Arrivée » = premier pas à 2,6 m du porteur (ou fin du cadrage). Central : au départ il est sur la ligne (-0,1 / +0,4 m devant les trois autres) ; à l'arrivée, +1,6 / +1,6 m (médiane 1,2 / 1,1) ; devant la ligne de plus de 5 m : 14 / 15 % ; plus de 10 m : 1 / 0 %. Espace dans son dos (profondeur du sortant moins celle du partenaire de champ le plus profond) : 3,5 / 3,3 m en moyenne ; plus de 10 m : 3 / 2 % ; il est lui-même le plus profond dans 23 / 26 % des cas. Les sorties qui dépassent la ligne de plus de 3 m (149 / 167, 30 à 33 % des centraux) laissent 6,8 / 6,4 m dans le dos. Latéral : +0,3 / +0,2 m devant la ligne, dos 2,5 / 2,3 m, trajet moyen 0,8 / 0,6 m.
2. **Approche.** Départ à plus de 5 m (62 / 63 centraux) : vitesse du central à 8,6-4,6 m 3,3 / 3,8 m/s, à 4,6-2,6 m 4,1 / 4,4 m/s ; il ne ralentit pas dans les derniers mètres (accélère ou égale : 82 / 79 % ; ralentit de plus de 20 % : 2 / 6 %). À 2,6 m il va à 4,2 / 4,3 m/s, soit au moins 90 % de sa vitesse maximale du trajet dans 59 / 67 % des cas (milieux : 92 / 91 %, 4,9 / 5,1 m/s). Les latéraux arrivent trop rarement pour mesurer (1 à 2 cas).
3. **Attaquant libre derrière.** Attaquant à moins de 25 m du but sans défenseur de champ à moins de 8 m : 0,8 / 0,2 % des sorties de centraux (0,2 / 0,2 % plus profond que le sortant), 0 % pour les latéraux, 0,5 / 0,0 % toutes sorties ; pareil au départ et à l'arrivée. Le marquage au corps tient les attaquants dangereux (déjà vu au diagnostic).
4. **Latéraux.** Part du temps de défense (ballon tenu) en cadrage + couverture + marquage : centraux 61,8 / 62,1 %, latéraux 14,7 / 15,2 % (en `placement` 85,1 / 84,6 %, cadrage 1,6 %). Quand un central sort, 2 s après : le latéral côté ballon bouge de +0,07 / +0,05 m en |y| (il se rapproche de l'axe de plus de 1 m dans 42 / 39 % des cas, s'en éloigne de plus de 1 m dans 36 / 38 %) ; le latéral côté opposé rentre de 2,8 / 3,1 m ; le plus grand intervalle entre les quatre passe de 14,8 à 14,0 m / 14,7 à 13,8 m. Un latéral est en cadrage, couverture ou marquage une seconde après dans 35 / 36 % des cas.
5. **Récupérer selon la zone** (porteur à tant de son but défendu, ballon tenu) : un joueur en cadrage pendant 90,5 / 90,5 % du temps à 0-26 m, 90,8 / 90,2 % à 26-52 m, 61,9 / 62,2 % à 52-79 m, **8,0 / 10,1 % au-delà de 79 m** (3/4 de terrain). Sorties par 100 s : 86 / 90, 80 / 84, 187 / 188, 31 / 31. Devant son but, l'équipe tente donc presque toujours de reprendre la balle ; la sortie la plus fréquente est à mi-terrain (52-79 m).
6. **Premier arrivé (mesure R115 : temps de course R7, attributs 50, point à 2 m côté but sur le porteur prolongé à sa vitesse).** Le sortant est premier (égalité comprise) dans 90 / 90 % des cas (centraux 94 / 95 %, latéraux 88 / 86 %, autres 87 / 87 %), rang moyen 1,21 / 1,22, en retard de plus d'une seconde dans 4 / 4 %. C'était 52 % en mètres à porteur immobile : sous cette mesure la désignation tient.

### Ce que le comportement réel de 08 et 09 demande et qui manque (une phrase par signal)
1. Un central ne va au-devant du receveur que s'il peut le gêner, et ferme d'abord la profondeur (08, sujet 4 ; 09, principe collectif 1) : ici, un tiers des centraux sortent à plus de 3 m devant leur ligne, sans test de ce qu'ils peuvent gêner (R123 pas allumée).
2. Le défenseur freine par petits pas pour réagir au premier geste (G2, 08) : le central arrive au contraire en accélérant, à 4 m/s et plus (R124 pas allumée).
3. Une sortie lointaine « ouvre l'espace » (08) : le dommage reste faible ici car le marquage au corps tient les attaquants ; l'espace laissé est surtout de 3 à 7 m, pas de l'homme seul.
4. Les latéraux se resserrent vers les centraux, le plus éloigné rentre vers l'axe (A15, G1, 08 sujet 2) : le latéral côté ballon ne bouge pas (+0,07 m) et reste 85 % du temps en simple placement ; seul le côté opposé rentre, et cela vient du placement du bloc, non de la sortie (R125 pas allumée).
5. Ne pas chercher à reprendre à tout prix (09, principe collectif 1 ; 08) : un joueur cadre 90 % du temps quand le porteur est à moins de 52 m du but, sans distinction de l'opportunité ; les déclencheurs de pressing relèvent du lot 4.
6. « Le mieux placé intervient » (09, collectif 3) : c'est tenu en temps de course ; le défaut n'est plus dans qui sort mais dans quand et à quelle vitesse.

### Cinq exemples rejouables (`cd jeu && ./simu rejouer --graine N`, aller au pas ; minute = pas / 600)
Central qui finit à plus de 6 m devant sa ligne, à l'allure de l'approche, sans attaquant libre derrière (aucun ne l'était : le dommage est l'espace, pas l'homme seul).
1. Graine 42, pas 14550 (24 min 10) : le 3 de B sort et finit 11,7 m devant les trois autres, 12,9 m devant son partenaire le plus profond ; porteur de A à 40 m du but.
2. Graine 42, pas 21346 (35 min 34) : le 4 de A parcourt 3,9 m, arrive à 4,9 m/s (sa vitesse maximale), 7,7 m devant la ligne, dos 7,7 m ; porteur à 24 m du but.
3. Graine 42, pas 36122 (60 min 12) : le 4 de A, 9,1 m devant la ligne, dos 9,4 m, porteur à 31 m du but.
4. Graine 18, pas 15125 (25 min 12) : le 3 de B arrive à 6,4 m/s (sprint, aucun freinage), 8,0 m devant la ligne, porteur à 27 m du but.
5. Graine 18, pas 33745 (56 min 14) : le 3 de B court 11,6 m, arrive à 6,9 m/s, 6,5 m devant la ligne, dos 10,7 m.

### Réserves
Le signal 1 ne retrouve pas la force de ce que Raphaël a vu : la plupart des sorties de centraux restent à 1 à 3 m devant la ligne ; ce qui sonne faux est la queue (un tiers à plus de 3 m, 14 % à plus de 5 m) et la vitesse d'arrivée. Mes définitions : arrivée à 2,6 m, ligne = les trois autres défenseurs, vitesse sur 2 pas, « libre » = aucun défenseur de champ à moins de 8 m (gardien exclu). Vitesse du porteur = différence de positions sur 3 pas. Aucune valeur de réglage proposée. `./simu nettoyer` lancé.

### À VALIDER PAR RAPHAËL
Aucun point de conception tranché ici. Question de lecture : le « trop tôt » est-il vu sur la distance devant la ligne (un tiers des sorties dépassent 3 m) ou aussi sur les sorties de 1 à 3 m ?

## 2026-12-16 : verification 2 4

### qualite-verificateur

### Ce que j'ai lancé
- `./simu match --graine 42` : 41890 pas, 5397 événements, `6adb.4c65.52ef` ; bloc « Fautes, duels et tacles » présent avec repère réel. Graine 18 : `6902.564c.223a`. Identiques à la fiche et au LISEZMOI.
- Fiche, étapes 4 à 7 : s58 `034f.1c48.8d7d`, s35 graine 13 `fa87.2be5.a4d5`, s59 `e81f.5e3f.0e7e` (pas 2, tir, repli oui), s59-sans-regle `0aba.9775.20fa` (aucun tir au pas 2), s58-sans-regle `265b.f9cf.07c5` : tout colle. Étape 9 `nettoyer` : « sorties/ vidé ». Étape 8 (regard de Raphaël) non faite : c'est son contrôle.
- `./simu verifier` non relancé (consigne).

### Constats
1. Interrupteurs : un par règle dans `MoteurAgents.cs` (SansDuelAerien R85, SansPointDeTete R108, SansTeteSansDuel R109, SansDegagementDeLaTete R110-R111, SansCouvertureDuDuel R112, SansTirDeRepli R113 ; SansJeuDeTete n'est qu'un raccourci d'écriture), tous « tests seulement », avec leur nom dans `regles_eteintes`. Il n'existe pas d'option `./simu` pour tout couper : la preuve est dans les tests. `TestsDuTirDeRepli.ToutCouper` (SansJeuDeTete + SansTirDeRepli) exige `b318.a678.e3f9` (graine 42) et `8708.c627.e00f` (graine 18) ; `TestsDuJeuDeTete` rejoue les cinq graines tout éteint contre `empreintes-avant-jeu-aerien.json` ; R112 et R113 ont chacun leur fichier « avant ». Lus, pas relancés seuls (la suite complète est verte d'après la consigne). Conforme.
2. Tests affaiblis : `git diff origin/main -- jeu/tests` : 24 tests retirés, 63 ajoutés. Les retirés sont des tests renommés avec relevés mis à jour (aucun n'a disparu : chaque nom retiré a son successeur). Les valeurs changées sont des empreintes (graine 42, 18, s14-courte, s14-longue, s16, s34, etc.) toutes datées dans les commentaires (« depuis R113 ; avant : … ») et expliquées dans le LISEZMOI (champ `repli`). Nombres de valeurs 215 à 216, situations 128 à 140, versions du moteur 1 à 2 : cohérents avec le code. `nonLus` 8 à vide : normal, les huit `duel_aerien.*` sont désormais lus. Aucun Ignore/Skip ajouté. Conforme.
3. « Le plus proche » / cibles : aucune règle nouvelle « le plus proche » (R108 = qui arrive le premier ; R112 = R79/R101 existantes ; R113 = quatre conditions, 0,05 de p0). Les occurrences « plus proche » de `JeuDeTete.cs` sont R85 et R86 (remise au partenaire le plus proche), ce que la spec R85/R86 demande. Les rapports disent « des signaux, pas des cibles ». Conforme. Points sans source déjà signalés : 15 m de dégagement, tir de repli compté même si le tir était déjà le meilleur choix, tirs de repli depuis la surface (À VALIDER PAR RAPHAËL).
4. Situations et LISEZMOI : 140 fichiers de situation, test « 140 » et message « Situation inconnue » cohérents ; ligne 35 (`6adb.4c65.52ef`) et tableaux s58/s35/s59 collent. **ÉCART** : la section « Les notes du porteur » est périmée : `jeu/LISEZMOI.md` ligne 1006 annonce `Empreinte : b318.a678.e3f9`, ligne 1008 « 4132 décisions », ligne 1009 graine 18 `8708.c627.e00f` et « 4175 décisions », ligne 1016 `{"genre":"fin","decisions":4132,"empreinte":"b318.a678.e3f9"}`. Constaté : `./simu match --graine 42 --notes-du-porteur` donne `6adb.4c65.52ef`, 3942 décisions, et la dernière ligne du fichier est `"decisions":3942,"empreinte":"6adb.4c65.52ef"`. Raphaël suivant ce texte verrait une fausse différence. BLOQUANT pour l'acceptation (texte à suivre à la lettre), sans effet sur le moteur.
5. Fiche `2026-12-16-etape-2-jeu-aerien-tir-de-loin-mesures.md` : étapes 2 à 7 et 9 refaites, toutes les empreintes juste ; l'étape 1 (1678 sur 1678) est celle de la consigne. Suivable sans coder. Conforme.

### À reprendre
- `jeu/LISEZMOI.md` lignes 1006, 1008, 1009, 1016 : remplacer par `6adb.4c65.52ef` / 3942 décisions (graine 42) et relever les valeurs de la graine 18 (`6902.564c.223a`, nombre de décisions à relever) ; vérifier que les tests qui citent ces lignes suivent.
- Je n'ai pas cherché d'autres textes périmés au-delà de ce qui est cité ci-dessus (grep de l'ancienne empreinte b318 hors historique non fait ligne par ligne).
Aucun fichier modifié hors ce rapport ; `sorties/` nettoyé.

## 2026-12-20 : verification lot 2

### qualite-verificateur

VERDICT : ACCEPTÉ (une réserve non bloquante : arbre de travail non propre, voir 6)

1. Empreintes, relancées par moi (`./simu match --graine N`) : tout éteint 42 `6adb.4c65.52ef`, 18 `6902.564c.223a` ; lot 1 seul `abde.a9d4.c182` / `fdfb.dd82.ccba` ; lots 1+2 `5f2f.eb47.40a2` / `8051.0da9.2d2b`. Toutes conformes. Anciennes situations : dans `git diff origin/main -- jeu/tests`, aucune empreinte existante de `TestsDuBallonJoue` n'est modifiée, 35 lignes s71 à s78 seulement ajoutées (192 situations, test de fermeture mis à jour).
2. Sept interrupteurs séparés (`AvecSortieCouverte` ... `AvecResserrementDeLaLigne`, MoteurAgents.cs l.334-352), tous à `false` par défaut ; `AvecSortirOuTenir` n'est que l'agrégat. Option `--avec-sortir-ou-tenir` seulement dans match ; moteur éteint par défaut (empreintes du 1).
3. Tests : aucun Skip/Ignore ; aucun test supprimé ; seules valeurs changées : listes de situations (157 à 192), 218 à 225 réglages, option de `rejouer` ; `reglages` dans `empreintes-agents.json` (hash des entrées, les 7 valeurs en plus ; les empreintes de match, elles, sont inchangées). Tous ces changements sont expliqués dans les DisplayName.
4. Pas de « le plus proche » posé d'avance (SortirOuTenir.cs l.135 : « AUCUN rôle le plus proche », choix au temps de course puis numéro). Les 7 réglages d'`agents.json` portent « SANS SOURCE » dans leur mécanisme ; le LISEZMOI dit « tous sans source ». Rien réglé pour un chiffre : les signaux sont présentés comme tels.
5. Relancé s71, s72, s73, s75, s76, s78 (graine 1) : `4f7b.9532.b710`, `3a4f.6a8b.53c7`, `acb5.ed8a.539a`, `1f3f.ec7d.f5d6`, `be47.309f.7d18`, `633c.72cc.9e2c` = tableau du LISEZMOI (section l.953). Textes : 192 situations et 225 valeurs à jour (l.1158-1159) ; l'erreur « Situation inconnue » liste bien les nouvelles et son Exemple marche ; l'erreur « Option inconnue » cite la nouvelle option. Aucune empreinte périmée trouvée dans la section.
6. Signaux défavorables : dits honnêtement dans le rapport tech (tirs 111, 88, 128 ; cadreurs 15,7, 20,3, 35,6 % ; `rejouer` sans option de lot) et dans le LISEZMOI (l.1009, 1010, 1013), avec la cause mesurée (R119 et R123) et sans réglage.
   Réserve NON BLOQUANTE : l'arbre de travail contient des modifications non commitées (CommandeRejouer.cs, CommandeAide.cs, TestsDeRejouer.cs) qui ajoutent les options de lot à `rejouer` : `./simu rejouer --graine 42 --sans-ouvrir` y donne déjà une « piste la plus courante ». Si elles sont commitées, le LISEZMOI l.1013 et l.949 (« rejouer n'a aucune option de lot ») deviennent périmés ; à corriger alors. Au commit de tête, le LISEZMOI est exact. Je n'ai pas relancé les 1796 tests (consigne) ; ils portent sur le commit de tête, pas sur cet arbre modifié.

COMMENT VÉRIFIER : depuis jeu/, `./simu match --graine 42 --avec-fermeture-des-lignes --avec-sortir-ou-tenir` doit finir sur `Empreinte : 5f2f.eb47.40a2`.

## 2026-12-21 : diagnostic fin moteur

### qualite-realisme

### Causes classées par impact

**1. Le tireur place toujours le ballon au ras de terre, dans le coin que le gardien ne peut pas atteindre.** (impact : le plus fort)
- Vu : graine 3 différenciée, 163 tirs, 163 visés à hauteur 0 ; lot : points visés mi-hauteur 0 et haut 0 sur 2987 ; 96 % visent l'un des deux coins (2877 sur 2987 aux deux points de chaque bord). Tir de 1:59 (joueur 11, 8 m) : visé (2,37 ; 0), le gardien est à y = -0,29.
- Code : `Match.Agents.Etat/ModeleDuTir.cs` (choix du point parmi 81 candidats, R133/R134) ; `Arrete` (R135) compte le centre du gardien à 1 m de haut : un ballon au sol coûte 1 m de portée. Le porteur et la Physique utilisent la même fonction : il connaît donc exactement la portée du gardien et vise juste au-delà. Au sol, la portée utile est d'environ 1,2-1,5 m (réaction 0,1 s, plongeon 3,5 m/s, vol de 0,3-0,4 s), contre un coin à 2,4-3,2 m.
- Un vrai tireur : vise un coin mais avec une erreur de visée qui monte avec la vitesse (hauteur surtout, fiche 10 §1 : « tirs rapides au sol montent souvent à plus de 50 cm »), et ne connaît pas la portée du gardien. Cadrés réels 37-42 % ; hors-surface 4 %, dans la surface 15 % (fiche 10 §3, Opta, F). Ici 82 % de cadrés.
- Preuve que le gardien n'est pas le levier : avancée du gardien 2 → 5 m : arrêts 8,9 → 8,7 % ; centre de portée 1,0 → 0,5 m : 8,8 % ; marge au poteau 0,5 → 1,0 m : cadrés 86 %, arrêts 9,1 % (6 graines chacun). Scénario base (tireurs à 50), graine 7 : 34 arrêts sur 70 cadrés (49 %) : le gardien arrête quand le tireur est imprécis.
- Correction de comportement : le tireur doit choisir sur une estimation floue de la portée du gardien, et la dispersion verticale doit exister (balle qui monte), pour que des tirs à mi-hauteur et hauts existent. Un tir plus fort doit être moins précis (R131 le dit déjà ; le résultat le contredit).

**2. Personne ne ferme un porteur libre avant qu'il soit à 6-12 m.**
- Vu (graine 3 différenciée, trames du journal) : porteur dans les 12-20 m du but : un défenseur en `cadrage` ou `engagement` dans 21 % des pas seulement (7 % à 20-28 m) ; le défenseur le plus proche est à 7,7 m (médiane). Au tir, le plus proche est à 4,9 m (médiane) ; < 2 m dans 15 % des tirs. 6:02 (pas 3627, joueur 10) : il court de 23 à 45 m en 4 s sans défenseur à moins de 8 m ; 1:59 (joueur 11) idem, adversaire le plus proche à 7,9 m puis 6,7 m. Les centraux 3 et 4 de B sont à 0,6-2 m de leur propre ligne de but, à côté du gardien, quand le porteur tire de 6 m. Défenseur le plus proche : 5,4 m/s en moyenne, comme le porteur (5,4) : il recule aussi vite que l'autre avance. Tacle tenté sur le tireur dans les 3 s : 7 sur 2538 (0,3 %). Les défenseurs ne sont pas bloqués en `engagement` (1170 pas par match sur 63000).
- Code : `ReglagesDeLaDefense`/`LeDefenseurDesigne.cs` (désigné seulement dans `defense.rayon_sortie` = 8 m) ; `DefenseCollective.cs` R151 (porteur libre : la ligne recule devant lui, `ligne.ecart_recul` 8 m, sans source) ; R152 (engage seulement en zone de danger, si couvert) ; `ProtegerLAxe.cs` (`fermeture_axe` : le plus proche de 1 tir sur 3).
- Un vrai défenseur : retarde, mais ne laisse pas un porteur libre faire 25 m ; le défenseur le plus proche ferme à l'approche de la surface, « le dernier défenseur doit engager » (fiche 05, T1), 65 % des tirs réels sont pris sous pression (fiche 08 A21, définition du fournisseur). La recherche (fiche 05 C1) dit « reculer si le porteur a du temps », sans distance : le recul est justifié, pas qu'il dure jusqu'au tir.
- Correction : reculer pour retarder doit s'arrêter quand le porteur entre dans la surface ; quelqu'un (le plus proche, ou le dernier défenseur) doit alors fermer et engager, à portée de tacle avant la frappe.
- Scénario (hors spécialité, à signaler) : `equipe-forte` 80 en tir et 75 en vitesse contre `equipe-faible` 30 et 40 ; les gardiens n'ont pas l'attribut `reflexes` (50 par défaut pour tous) : « gardien faible 80 » n'est pas lu. Le lot ne teste pas la qualité du gardien.

**3. Le gardien : trois comportements secondaires.**
- Position : toujours sur la bissectrice à 2 m (2966 tirs sur 2987 entre 1 et 2,5 m de la ligne ; écart médian à la bissectrice 0,02 m). Il n'est donc pas « déjà battu avant la frappe ». `LeGardienSePlace.cs`. Fermeture (R138) : 2,3 pas par match. Réel : fermer l'angle sur un attaquant seul (fiche 10 §2, G7 qualitatif) ; chiffres sans source.
- Réaction : `ModeleDuTir.Couverture` ne bouge qu'après la réaction mesurée depuis le passage du ballon ; la fiche 10 (Frontiers 2018, M) montre un départ environ 0,22 s AVANT le contact sur penalty. Hors penalty : sans source.
- Hauteur : arrêts bas 6,2 %, mi-hauteur 43,8 %, haut 60 % (3 sur 5) ; la fiche (G4) dit le haut le plus dur.

**4. Allers-retours x2 : ils suivent les changements de désigné.**
- Changements de désigné 343,6 → 712,9 (x2,07) ; allers-retours pour 100 changements : 9,1 → 8,9 (inchangé). Seul le nombre de changements double, surtout pour l'équipe au pressing haut (graine 7 : 243 → 582 pour A, 87 → 90 pour B ; « période » 213 → 455, cas (e) 70 → 191).
- `--avec-defense-collective` allume aussi lots 1 et 2 (R116-R125) : sans eux 31,2 ; avec eux seuls 48,3 ; avec le chantier 4 63,6. R119 : 0 → 861 désignations par match où un central est écarté faute de couverture. Détail graine 7 : deux centraux voisins (3↔4, 4↔5) se rendent la place toutes les 5-10 pas (pas 1125, 1505, 7414…), motifs `pressing`/`cadrage`.
- Réel : celui qui sort sur le porteur garde la sortie tant qu'elle reste faisable (fiche 08 : le central sort « avec l'intention de revenir », « tient sa place » sinon). Correction : le désigné en place ne perd pas sa sortie à chaque période ; on change seulement s'il est dépassé ou si un autre est nettement mieux placé. Hypothèse : R119 seul n'a pas pu être isolé (pas d'option séparée).
- Effet secondaire : passes avec défenseur désigné en vol 10,7 % → 3,8 %, receveur à moins de 2 m 14,9 % → 9,3 % : le chantier 4 affaiblit le chantier 1.

COMMENT VÉRIFIER : `cd jeu && ./simu lot --matchs 20 --differencie --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective` : sections 4 et 8 du rapport. Pour voir : `./simu rejouer --graine 7` avec les mêmes options, et regarder un tir : le ballon part rasant vers un coin, le gardien est au centre, aucun défenseur à moins de 5 m.
À VALIDER PAR RAPHAËL : la portée réelle du gardien et son avancée dans la surface n'ont aucune source (fiche 10) : à demander à la Recherche avant de corriger le point 3.
CE QUI RESTE : R119 isolé ; vitesse de recul des défenseurs (sens de la vitesse non mesuré, déduit de la distance) ; aucune relecture en visionneuse (pas de navigateur).

## 2026-12-21 : diagnostic tirs

### qualite-realisme

### LE comportement : le porteur n'a qu'une monnaie, la chance du prochain tir, donc toute arrivée près du but finit en tir
Mesure par possession (journal + notes du porteur, 10 graines) : A différencié 226 possessions par match ; 64 % atteignent moins de 25 m (53 % moins de 18 m) ; 78 % de celles-là (83 % à moins de 18 m) finissent par un tir : 0,55 tir par possession. Base : 32 % atteignent 25 m, 79 % tirent : 0,31. La part qui tire une fois arrivée ne bouge pas d'un scénario à l'autre (79-83 %) ; seul le nombre d'arrivées double. Un tir sur deux est pris à la première décision après une réception (graine 7, 7:00, joueur 10 en (37 ; -4), 15 m : passes 0,13-0,14, conduite 0,21, attente 0,20, tir 0,274, il tire).
Par décision : à 12-18 m le tir est choisi 35 % du temps (18-25 m : 4 % différencié, 16 % base ; au-delà de 25 m : 0 à 2 %), 3 à 4 décisions par possession dans la zone, donc 1 − 0,65^3,5 ≈ 80 % de tirs.

### Causes, classées par impact (comportement du moteur / vrai joueur / correction)
**1. Chaîne de tirs sans autre valeur (le plus fort).** `ValeurDuJeu.cs` `ValeurLue`/`NoteEnBut` : note = p × Q(lieu d'arrivée) − w(1 − p) Qadv, et Q = max(chance de tir, course libre, carte de fond B) : une passe ne vaut que le tir que le receveur aura ensuite, et le receveur, à sa première décision, compare la même chose et tire. Vu : passes vers l'arrière 5,9 % (réel 30-37 %, InStat, fiche stat. 04 P6, f ; définition inconnue), conduite vers le but 29 % des décisions. Vrai joueur : recycle, change d'aile, attend la supériorité (fiche 08 sujets 5 et 8, A13, A19, M) ; les modèles xT/VAEP valorisent la possession qui continue (P10, principe seul). Correction : la valeur d'un lieu doit compter ce que la possession peut y devenir (la suite de la passe), pas seulement un tir immédiat ; la valeur de la patience n'a aucune source : question à la Recherche.
**2. Le tir a trois avantages de structure sur « garder ».** (a) 81 candidats pour le tir contre 3 pour Q (`menace.points_de_tir`) : c médiane 0,208 contre 0,166 pour Q de l'attente au même point ; essai 3 → 81 : tirs 124,6 → 104,9. (b) Le tir vaut p = 1 ; garder vaut p_t (médiane 0,61, pression projetée) et conduire 0,59, alors que le moteur ne dépossède le porteur que de 2,4 % (conduite vers le but) à 8,4 % (attente) dans la seconde qui suit (passes : 19,7 %, estimé 19,3 % : juste). Essai « garder ne coûte rien » : attente choisie 63 % des décisions, tirs 130 (pas de baisse : le porteur attend puis tire). (c) Perdre le ballon coûte 0,0058 (3 % de c) ; terme de perte moyen 0,0024 contre gain moyen 0,054. Essai « perdre coûte la chance qu'on avait » : tirs 137 (le tir est la façon de ne pas perdre). Correction : même fonction et mêmes candidats pour le tir et pour Q ; p de la conduite et de l'attente lus dans le modèle du duel, comme R145 le fait déjà pour le dribble ; un tir doit coûter la possession qu'il consomme (sauf rebond, corner) : part sans source, question à la Recherche. Aucun de ces leviers seul ne descend sous ~105 tirs : le nombre suit les arrivées.
**3. Les arrivées sont trop faciles (hors décision, voir rapport du 21 déc. cause 2).** Le porteur d'A n'est dépossédé que 2,4 à 4,7 % par seconde en conduite ; la possession dure 8 s et 3 passes. Vrai joueur : retardé avant la surface (fiche 05 T1 ; 65 % des tirs sous pression, fiche 08 A21). Correction : voir défense. Question Recherche : entrées dans la surface et possessions par match (aucun repère lu).
**4. La chance c est gonflée (×2) mais ce n'est pas elle qui fait le nombre de tirs.** Conversion 19,6 % à 12-18 m pour p estimé 30,2 % ; 56 % à 6-12 m ; cadrés 65 % (réel 37-42 %, fiche 10 §3). Essai c × 0,35 dans la décision seule : différencié 124,6 → 128,4 tirs (invariance : tir et Q baissent ensemble) ; base 66,2 → 59,0 et tirs hors surface 74 → 61 % (réel 31,7 %, Opta, fiche 06 S1). Elle ne pèse que sur les tirs de loin. Correction : visée imprécise et tireur qui ignore la portée du gardien (rapport précédent, cause 1).
**Remarque hors spécialité :** graine 7 différenciée, 1:35, passes 9↔5 toutes les 0,2 s sur 1,5 m le long de la touche (7 de suite) : boucle de passes sans intérêt (gêne).
**Réussi, à ne pas casser :** passes interceptées (27 % des possessions d'A), distance des tirs (médiane 19 m en base, 16 m différencié, réel moyen 14-16 m, fiche 04), 100 % de victoires de A mais B garde 2,3 buts.

COMMENT VÉRIFIER : `cd jeu && ./simu lot --matchs 20 --differencie --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic` : sections 1 et 3 (tirs 121,5 ; « Tirs choisis hors de la surface » ; « à la première décision »). Mesures par possession : `scripts-realisme/an10.py` (SC=diff ou base sur des dossiers de matchs `--notes-du-porteur`, voir en-tête). Voir un cas : `./simu rejouer --graine 7` (même options, base) et regarder qu'un joueur reçoit à 15 m et tire aussitôt.
À VALIDER PAR RAPHAËL : que vaut la patience (garder le ballon pour lui-même) : le doc et la fiche 10 ne le disent pas ; option : valeur de possession à deux coups (xT/VAEP, principe seul), à confirmer avec la Recherche.
CE QUI RESTE : aucun essai d'une valeur de patience à deux coups (non codé) ; part de tirs enchaînés après rebond non mesurée ; scénario base lu sur 10 graines, A seul ; visionneuse non ouverte.

## 2026-12-21 : monde du jeu recherche

### qualite-verificateur

VERDICT : À REPRENDRE (un seul écart sur les règles fixes suffit : M32, noms ressemblant à de vrais noms). Le code, lui, est conforme et reproductible.

FAIT (refait par moi, pas copié du rapport)
- `./simu monde --graine 42` (deux fois), 7, 18 : 15 OK, 0 ÉCHEC chaque fois. Empreinte 42 `b9f6.edb7.807f` ; contrôle 42 `8acaf32abc09c0e7`, 7 `d20fa038581e1818`, 18 `73b512382f65f099` : identiques à l'attendu. Empreintes de fichiers 7 : `b550.02f0.1c50`, 18 : `9cf3.c10c.c88f`. Les trois JSON de 42 : sha256 identiques entre deux lancements (M1).
- `dotnet test --filter Monde` : 82 réussis, 0 échec. `git diff --stat` : 9 fichiers modifiés (LISEZMOI, Simu.slnx, Application.cs, Commande.csproj, 3 tests d'architecture/commande, Tests.csproj, contrat joueur) ; aucun `Match.*`. Suite entière de 6 min non lancée.
- Programme Python TEL QUE LIVRÉ : donne 269127570f3c558c (42), pas 8acaf... Avec la ligne M10 alignée (copie dans /tmp, dépôt intact) : 8acaf32abc09c0e7, d20fa038581e1818, 73b512382f65f099 = code. Écart 1 du développeur confirmé.
- JSON de 42 : 334 clubs, 10 460 joueurs ; 18 champs joueur = exactement ceux de la spec ; 14 attributs (15 avec `reflexes`, gardiens seulement) ; zéro attribut hors liste, zéro nom réservé ; plafonds 20 à 99 ; champs clubs conformes.
- Relu GenerateurDeMonde.cs et FluxDuMonde.cs contre M1 à M31 : M2 à M31 codées comme écrites (stade = division par effets 1,24/1,17/1,06 équivaut à 1/0,81/0,69/0,65 ; M30 « × 0,4 si l'origine est plus riche » compare R1). Aucune horloge ni Random ; validations « Cas limites » présentes (clubs 200 à 400, joueurs 8 000 à 15 000, division ≥ 4).

POINTS À REPRENDRE
1. BLOQUANT, règle fixe M32 : le générateur produit de vrais noms. Dans les graines 42/7/18 : « Nuno Mendes » (42, 7), « Nelson Oliveira » (7, 18) = vrais footballeurs. Autres combinaisons possibles de l'espace (prénom + racine + suffixe) : Diego Lopez, Tiago Mendes, Pedro Mendes. Villes/clubs réels générés : Novara (club italien), Oberhausen, Nordhausen (clubs allemands), Hradec (Hradec Králové), Villanova, Albano, Cascia, Kamenice, Velice, Lyngby (dans l'espace). Sources : mes connaissances, la recherche web n'étant pas disponible ici ; à confirmer par la Recherche. Attendu : retirer les racines/suffixes qui recomposent ces noms (Lop+ez, Mend+es/ez, Oliv+eira, Teix+eira, Zan+etti, Nov+ara, Ober/Nord+hausen, Hrad+ec, Lyng+by, Villa+nova, etc.), puis relire noms.json entièrement. Aussi à revoir : formes de clubs « Rudnik/Sloga {L} », « Real {L} », « Sporting {L} » (préfixes de vrais clubs).
2. Non bloquant : le programme Python livré ne donne pas les mêmes empreintes que le code (une ligne M10) ; critère d'acceptation de la spec non tenu tel quel. Corriger la ligne dans le .py ou le texte M10.
3. Non bloquant, textes périmés dans la spec : « Il n'a pas pu être lancé », « 14 OK » (le code en a 15, T1b), chemin `donnees/monde/genere/<graine>/` (le code écrit `sorties/monde/<graine>/`), « version_format » vs `version` dans noms.json.
4. Non bloquant, écart 6 : M1 dit graine 64 bits, le code borne à 2^53−1. Acceptable (JSON) mais à corriger dans M1. Écarts 2, 3, 4, 5 : acceptables (emplacement = À VALIDER PAR RAPHAËL ; coupures jamais atteintes ; T10 plus strict).

SIGNAUX HORS FOURCHETTE (non réglés)
- Haut/bas D1 124 (Aurelia, 60 à 98 selon la graine) et part des 2 premiers 60 à 71 % (repère 40 à 55) : conséquence directe des choix de la spec (C4 Aurelia « 2 × 8 » avec rapport D1/D2 de 9) ; le code applique le texte. Défaut de paramètre de spec, pas de code ; la spec interdit de régler sur la fourchette.
- Champions 1 sur 20 ans (Aurelia, Hessmark, Dravinia) : η = 0,30 (choix C3) face à des écarts de revenus de géants ; le repère R1 est « source faible ». Choix assumé, mais l'effet (un seul champion) est plus fermé que les 4 à 6 annoncés pour C3 : à signaler à Raphaël.
- D1 sur 10 ans 0,81 à 0,91 contre 0,68 : M16 (rappel 0,25) et η = 0,30 rendent les promus peu menaçants ; règle de la spec (SS non sourcées), pas un défaut du code.

COMMENT VÉRIFIER : `cd jeu && ./simu monde --graine 42` : `Empreinte : b9f6.edb7.807f`, `15 OK, 0 ÉCHEC`. Puis chercher « Nuno Mendes » dans `jeu/sorties/monde/42/joueurs.json`.
FICHIERS : aucun modifié (seulement ce rapport).
CE QUI RESTE : recherche web non faite (outil absent) ; suite complète non lancée.
