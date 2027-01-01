# Méthode éprouvée : ce qui marche, ce qu'on ne refait plus

Écrit le 2026-12-15 à la demande de Raphaël, à partir de tout ce qui s'est passé du 10 au 15 décembre (journaux, séances, décisions, leçons des fiches). **C'est le seul endroit** où vivent ces règles ; les fiches et les skills y renvoient. À relire par le CEO avant un board ou une mission, et à corriger (pas à empiler) quand un fait nouveau le change.

## 1. Ce qui a marché : à répéter

| Pratique | Preuve |
|---|---|
| **Principes d'abord, chiffres en 2.6** (board du 13/12, 11 voix sur 11) : un défaut de logique se corrige tout de suite, un ajustement chiffré attend 2.6 | l'axe, 2.2i, 2.3c : un principe par tâche, sa source, ses scènes isolées |
| **Chaîne fixe d'une tâche du moteur** : spec (`design-tactique`) → relecture + calcul (`design-technique`, le CEO lance le programme) → code (`tech-moteur-*`) → Qualité → CTO → fusion automatique → fiche Mac courte | 2.2e à 2.3c : acceptées sans reprise longue |
| **Un interrupteur par règle** + empreintes de graine 42 et 18 : « interrupteur coupé = empreintes d'avant » prouve qu'une règle n'a rien cassé d'autre | 2.2i, lecture du passeur, R106/R107 |
| **Diagnostic sans code avant de corriger** (journal, mesures, `--notes-du-porteur`) : il a corrigé trois mauvaises causes (le 0,6 s n'était pas un bug ; « attendre = 33 % » était faux ; la précision du tir) | 13/12, 15/12 |
| **Source avant code** : la Recherche cherche, et sinon la valeur est marquée « sans source » et numérotée (points 44, 46, 98…) | tous les points sans source sont listés pour 2.6 |
| **Calculs gardés dans le dépôt** (`specs/moteur-de-match/calculs/`), lancés par le CEO, jamais de formule continue pour un pas discret | 9 écarts attrapés sur `retarder_anticiper.py` |
| **Fiche Mac en tableau à cocher, 8 à 10 lignes**, empreintes vérifiées par le CEO | 8/8, 9/9, 9/9 |
| **Retouche ciblée** sur ce que la Qualité ou le CTO a relevé, une fois, plutôt que relire tout | 2.3a-b, 2.3c |
| **Lot réduit** : match 42 + 10 à 20 graines ; le lot de 100 matchs (≈ 1 h 45) seulement pour un jalon | P12 |
| **Interprétations tranchées sur source** par le chef du métier (ex. R102 « seulement presser ») au lieu de remonter à Raphaël | 2.3c |
| (2026-12-26) **Diagnostic par mesure sur journaux (`rejouer`, scripts de `calculs/`), puis comportement codé derrière un interrupteur éteint** : le seul chemin qui a fait baisser les tirs | 13 réglages isolés : aucun ne dépasse −20 % (`carte-des-causes.md`, calibrages 2 à 10) ; lots 19 à 22 codés (R220 + R221 : tirs 37,5 → 22,3 sur 8 graines) |
| (2026-12-26) **Banc de tirs isolé** (un tir, un gardien, rien d'autre) pour départager un composant de son contexte | lot 26 : le gardien seul arrête tout au centre ; le défaut était un corps de gardien mesuré à 1 m de haut (le ballon à ras de terre passait entre ses jambes), 12 buts sur 18 à moins de 0,5 m de son axe |
| (2026-12-26) **Regarder les compteurs à zéro** : une règle qui existe peut ne jamais servir | lot 24 : R62 (hors-jeu) branchée, 0 hors-jeu sifflé par match ; la cause était le comportement (attaquant 1 m en jeu, passeur qui lit la ligne au centimètre), pas la loi |

## 2. Erreurs vues : ne plus les reproduire

1. **Le chef n'a pas l'outil Agent dans le cloud** (constaté plusieurs fois). Voie normale : le chef rend son plan court, **le CEO lance les sous-agents**, le chef relit sur fichiers, la Qualité vérifie. Ne pas perdre un lancement à tester l'imbrication.
2. **Un chef qui réécrit la consigne du CEO** l'abîme : la consigne du CEO est transmise mot pour mot, le chef ajoute à la suite.
3. **Les deux agents sans terminal** : `design-technique` et `chef-cto` ne lancent rien. Le CEO lance les calculs et donne au CTO un fichier de diff (il n'a pas git).
4. **Le hook de recopie ne tourne pas toujours** (nul le 15/12 : résumés au lieu du mot pour mot). Chaque consigne demande donc à l'agent d'écrire lui-même son rapport final dans `memoire/seances/<dossier>/<agent>.md`, et le CEO contrôle en fin de tâche qu'aucun fichier ne manque. Les agents lancés en arrière-plan ne sont pas recopiés par le hook.
5. **Une fiche de board ou de mission avec un faux fait** coûte un tour entier (« 1 300 matchs en 1 h 45 » : c'est 100). Le CEO vérifie chaque chiffre de la fiche dans le suivi avant de la lancer.
6. **Un chiffre n'est jamais une cible** (règle du 12/12). Un signal anormal (52 buts pour 153 tirs) se note pour 2.6 ; il ne justifie pas un réglage. Une consigne de correction dit le comportement réel reproduit et sa source. **Levée le 25/12 (00 h 10) par Raphaël pour finir le moteur (« on vise le réel »), puis précisée à 23 h 57 : la méthode de travail peut évoluer si les agents la jugent plus optimale ; l'architecture et l'organisation (agents, chaîne spec → code → Qualité → retour d'expérience) ne changent jamais.** Les calibrages du 25/12 visent donc le réel ; la Qualité et le retour d'expérience restent dus après chaque lot.
7. **Une fiche de test qui décrit une case ou une ligne qui n'existe pas** (« Cône du tir » sur une page sans tir, console qui n'affiche pas les événements) fait perdre du temps à Raphaël : chaque ligne est suivie sur la vraie page avant envoi.
8. **Une spec qui calcule un cas immobile** alors que le moteur le fait bouger (point de coupe, receveur immobile, 2.2i) : chiffrer au moins un cas où l'autre joueur arrive pile à temps.
9. **Textes périmés** (nombre de situations, LISEZMOI, exemples d'erreur qui ne marchent pas, commentaire d'une règle retirée) : à chaque changement de réglage, récrire les textes qui en dépendent dans la même tâche, et lancer chaque exemple affiché.
10. **Un module touché hors de sa ligne du plan** : l'annoncer avant, et signaler à l'agent concerné (ex. deux modifications de `LePorteurDecide.cs` signalées à `tech-moteur-ia`).
11. **Fréquence mesurée sur peu de graines** : intervalle à 95 % (Wilson, 1,96 écart-type) sur 200 graines avant de parler d'écart ; programme gardé dans le dépôt.
12. **Aucune donnée sans licence vérifiée** : StatsBomb Open Data est interdit en usage commercial (art. 1.2.2), on ne s'en sert pas ; Wyscout 2019 sert. Pas de recherche payante.
13. **Fable bloqué jusqu'au 20/12** : les agents `fable` se lancent avec `model: "opus"` ; ne pas remettre Fable avant cette date, puis le rétablir (demande de Raphaël).

- (2026-12-16) **Un agent interrompu laisse du code non vérifié** : le premier geste du fil suivant est `cd jeu && ./simu verifier` (le WIP de 2.4 avait 99 tests rouges sur 1 610), puis on relance l'agent avec la liste exacte des échecs. Les tests de non-régression des tâches précédentes doivent couper les nouveaux interrupteurs ; jamais affaiblir un test.
- (2026-12-16) **Après chaque tâche, relire les empreintes écrites dans le LISEZMOI** : la Qualité a refusé 2.4 pour 4 lignes périmées (empreintes et nombres de décisions des notes du porteur). Chercher `grep` l'ancienne empreinte dans tout le LISEZMOI avant de présenter.
- (2026-12-16) **Fusion dans main : le système l'exige par une demande explicite de Raphaël dans le fil** (mot « fusionne » ou carte), même avec la règle du 13 ; un relais du coordinateur ne suffit pas. Le tableau de bord lit la validation d'une fiche dans ses cases cochées et un titre `## Résultat` : à écrire dans la fiche, sinon il la montre non validée.
- (2026-12-26) **Treize réglages isolés n'ont rien changé au nombre de tirs** (dispersion, interception, marquage, tacle, gardien, calibrages 2 à 10 du 25/12, 4 graines chacun) : des réglages non lus par la décision ne bougent rien, et un gardien « amélioré » a arrêté moins (55 % → 33 à 51 %). Avant de régler : vérifier que le réglage est lu et mesurer sur journaux.
- (2026-12-26) **Un compteur qui mélange deux choses trompe** : « 13 % des passes sur l'aile » comptait les deux tiers d'extrémité, donc le tiers défensif (42 des 53 passes) ; dans le tiers offensif seul : 3 % (11 sur 346). Les centres étaient écrits « passe » dans le journal (« passe » lobée 13,0, « centre » 0,1) : problème de comptage avant toute règle. Définir chaque compteur avant de l'utiliser.
- (2026-12-26) **Un réglage étalonné sur un état du moteur se reprend après le lot suivant** : `faute.part_retard` (0,25) a été posé quand le moteur lançait 44 tacles par match ; après R228 il en lance 16,5 (réel 15 à 18) et les fautes tombent à 8,3 : à reprendre (`design-equilibrage`). Noter l'état du moteur sur lequel un réglage a été étalonné.
- (2026-12-26) **Les comptes de réglages et les LISEZMOI se périment à chaque lot** : le marqueur `@@TESTS@@` est resté dans « Le lot 26 » du LISEZMOI, le compte des réglages a changé à chaque lot (301 → 305), et `FinDeSituation_AucuneSituationOubliee` échoue avant et après les lots 26 et 27. Le dernier geste d'un lot : `grep` le marqueur et les anciens comptes, remplacer les tests lancés par la vraie sortie.
- (2026-12-26) **La suite complète laisse des dossiers `/tmp/simu-tests-*`** (435 par `verifier` le 11/12 ; 42 908 un jour, environ 60 Go, disque plein, 384 tests tombés). Compter ces dossiers avant et après une série de passages, vider les siens ; deux `verifier` ne se lancent pas en parallèle. (Le « ~1 500 par passage » de la consigne du 26/12 n'est pas dans les sources lues : à confirmer par `tech-outils`.)
- (2026-12-26) **Un agent interrompu laisse du code non commité** (même cas que le 16/12) : avant de relancer, `git status` et empreintes graine 42 et 18 (`6adb.4c65.52ef`, `6902.564c.223a` interrupteurs éteints), puis relance avec la liste des écarts.
- (2026-12-16) Un lot de 130 matchs (`./simu lot --matchs 10`) suffit pour un bilan et ne prend que 4 min 46 s.

## 3. Économie de tokens et de temps

- **Format le plus léger qui suffit** : réponse directe < mission à 1 ou 2 sous-agents < comité de 5 à 6 chefs < board complet (≈ 24 lancements de 35 à 45 k tokens, jamais pour une question de méthode : comité Studio).
- **Les modèles et efforts de chaque fiche sont fixes** (PR 18) ; on ne les change pas au lancement.
- **Fiche de mission ou de board courte** : dix lignes de contexte, chemins plutôt que fichiers collés ; **rapport d'agent court** (≤ 40 lignes, sauf si la consigne en demande plus) : les chefs argumentent longuement pour rien (8 à 9 Ko chacun au comité).
- **Pas de relecture entière** : le chef relit seulement les fichiers cités par le rapport et les endroits changés ; la Qualité refait les commandes et rouvre seulement ce que le livrable change.
- **Une reprise au plus** par livrable, puis le CEO tranche ou remonte.
- **Tests** : relancer seulement ce qui a échoué ; la suite entière avant remise (1 500 tests). Rien de relancé si aucun fichier n'a changé.
- **Recherche web** : lire `recherche/index-recherches-web.md` d'abord ; jamais deux fois.
- **Leçons** : une leçon se fond dans la règle du métier de la fiche (section « Règles de métier ») ; on n'empile pas de journal dans les fiches.
- **Avant un lancement long** : le dire dans la liste de progression (« fil muet N minutes »).

## 4. Les neuf niveaux de la vidéo de référence, appliqués au studio

Vidéo « Comprendre l'IA comme le top 1 % » (15/12, transcrite en entier). Cinq changements (les modèles réfléchissent, tiennent des heures, agissent, se souviennent, se démultiplient) et trois niveaux d'usage : chatbot (1 pour 1), tâche déléguée suivie pas à pas, travail qui avance sans toi (1 pour 30 à 50). Neuf pratiques :

| Niveau | Ce que dit la vidéo | Dans le studio |
|---|---|---|
| 1 Yapper | pas de méga-prompt : parler longuement ; dire la tâche, les garde-fous, **à quoi ça ressemble une fois fini** (ce qui permet de savoir si c'est réussi) ; « avant de commencer, pose-moi toutes les questions qui te manquent » | la fiche de mission a une ligne CRITÈRES D'ACCEPTATION ; le CEO pose ses questions manquantes **en une fois** avant de lancer, et lit un long message de Raphaël en entier |
| 2 Exemples | les exemples battent les descriptions (une IA copie mieux qu'elle n'obéit) ; reverse engineering d'un résultat rêvé ; règles tirées des retours, **enregistrées en fin de session** | chaque skill de livrable pointe un modèle réel ; les règles vont dans « Règles de métier » et ce fichier à la fin de chaque tâche (étape 6 de `mission`) |
| 3 Workspace | un dossier par domaine, un fichier d'entrée très simple, beaucoup de ressources à piocher | `CLAUDE.md` court, `omitClaudeMd`, fiches qui renvoient des chemins |
| 4 Skills | **9 packs de skills testés sur 450 essais : 2 seulement faisaient mieux qu'un fichier bidon.** On fait d'abord la tâche sans skill, on regarde où ça plante, on écrit le skill contre ces erreurs, on le teste en cherchant à le réduire. Skill utile seulement pour une méthode sûre à 100 % | **55 skills : audit fait le 15/12** (`operations/audit-skills-2026-12-15.md`) : aucun retiré (35 sans usage ne coûtent rien tant que leur équipe ne travaille pas), règle d'entrée en service au premier usage, aucun skill nouveau sans erreur constatée sans lui |
| 5 Vérification | un moyen de juger **par oui ou non** (pas « vérifie bien ») : ×2 à ×3 de qualité ; « chaque chiffre identique à l'export, sinon corrige avant de me rendre » ; capture pour prouver | tests, empreintes graine 42 et 18, interrupteur coupé = empreintes d'avant ; chaque fiche de mission a un critère oui/non |
| 6 Orchestration | un orchestrateur découpe en sous-tâches ; **inutile de faire 150 000 agents**, il faut des scénarios agentiques | pas de nouvel agent sans besoin constaté ; le plus léger qui suffit ; lots indépendants en parallèle |
| 7 Routines | tâches planifiées (veille, emails) qui tournent sans toi, sur ton ordinateur ou dans le cloud | à proposer à Raphaël, sans rien lancer sans son accord : suivi des étapes, fils d'équipe, audit de mémoire hebdomadaire |
| 8 Masse salariale | les abonnements sont une masse salariale ; le goulot n'est plus soi mais le budget | forfait 100 $ : mesurer les tokens par agent (`ops-couts`), couper ce qui coûte sans servir |
| 9 Goût | quand tout est automatisé, seul le goût différencie | Raphaël tranche sur ce qu'il voit ; l'IA propose, ne juge pas à sa place |

Niveaux pas encore atteints : 2 (modèles dans les skills), 7 (routines), 8 (tableau des coûts par agent).

## 5. Règles de Raphaël à ne jamais perdre

Reproduire le vrai football avec source, jamais viser un chiffre (levée pour le calibrage du moteur le 25/12, voir section 2, point 6) · aucun rôle prédéfini, chaque joueur s'adapte · les équipes désignées par Raphaël font le travail · fusion automatique après Qualité + CTO, puis fiche Mac · suivi des étapes mis à jour sans le lui envoyer · fils d'équipe alimentés après chaque tâche · la durée de développement n'est pas un critère · forfait 100 $ : économiser.
- (2026-12-20) **Un outil de jugement doit voir ce qu'il juge** : `rejouer` rejouait le jeu par défaut ; Raphaël a jugé « lot 1 allumé » sur un match éteint. Quand on ajoute une option de comportement à `match`, `rejouer` l'accepte aussi et un test le vérifie.

- (2026-12-26) **Ne jamais couper une partie à un pas fixe pour trouver le sens d'attaque** : lire `debut_de_periode` dans le journal (mon filtre à 27 000 pas inversait avant et arrière entre la fin de la 1re période, aux pas 18 700 à 19 800, et 27 000 ; l'agent du lot 29 l'a corrigé). Une mesure de diagnostic se vérifie avant de commander du code. Lot 28 : un résultat négatif est un résultat (aucun écart fermé), documenté, relu OK ; ne pas le maquiller.
- (2026-12-26) **Une table se lit par sa pire cellule** (lot 30 : « suit le réel zone par zone » avec 7,59 contre 75,75 dans la dernière zone). **Un défaut réel corrigé n'est pas forcément la cause du symptôme** : mesurer l'effet sur le symptôme avant de l'annoncer (lot 31 : R238 corrige le rapport gain/coût mais pas les passes avant du tiers offensif). Une consigne qui demande d'ajouter des clés à une liste se compare à la liste (plus9 contenait déjà R235 et R236).
- (2026-12-26) **Un réglage qui ne bouge pas est peut-être au plafond** (`faute.max` coupait `faute.part_retard` à 0,6 : 0,6 et 0,75 donnaient les mêmes huit matchs, bit pour bit). **Décomposer un compteur par origine avant de choisir entre réétalonnage et règle** (fautes : 6,5 sur 8,9 étaient des tacles en retard, zéro faute de contact).
- (2026-12-26) **Quatre graines ne disent rien sur les corners** (un essai : 5 corners, le code final : 1) ; **compter les cas avant de coder** (aucun des 20 contreurs n'était à 0,5 m du tireur) ; **ne jamais lancer deux `./simu` en parallèle à froid** (une assembly perdue pendant la reconstruction) ; une lecture de vitesse sur trames se vérifie (le joueur qui prend le ballon au pas suivant la fausse).
- (2026-12-26) **La photo d'un pas montre l'état après le pas** : lire l'arrivée du ballon sur la photo du pas d'avant ; **une portée lue sur trames vise le premier retour au sol** (47 m lu au lieu de 33, à cause du rebond) ; aucune scène du dépôt n'a une tête de dégagement jouée en course : l'élan se teste en appelant le lancer directement ; **une consigne qui décrit un défaut (« le gardien repousse presque tout ») se vérifie sur la configuration visée avant de coder** (le gardien n'avait rien à corriger).
- (2026-12-26) **Une hypothèse de consigne se mesure avant d'être codée** (lot 35 : « le porteur attend trop » était faux : 1,59 s au geste, 92,8 % jouent en 2 s ; le vrai défaut était la note de l'attente, surévaluée de 20 %) ; **un compteur « par décision » n'est pas un compteur « par possession »**.
- (2026-12-26) **Un composant corrigé peut en démasquer un autre** (lot 36 : défenseur « trop parfait » : 16 % de passes coupées pour ≥ 5 % réel ; en le rendant réaliste (7,8 %), les tirs montent de 53 %, car les lots 19-35 avaient réglé les tirs avec ce défenseur). Mesurer l'effet sur les tirs avant de recommander une règle ; recalibrer ensemble.
- (2026-12-28) **La Qualité lance TestsDesInterdits et les tests d'architecture à chaque lot (150 ms)** : 4 violations (3 `HashSet<`, 1 `Math.Floor`) sont restées rouges des lots 38 à 44 faute d'avoir été lancées ; la suite complète (22 min) a aussi montré 2 échecs d'avant le lot 36 (liste des situations ; référence d'empreinte des réglages jamais ré-enregistrée depuis le lot 27, refaite le 28/12 : d030.89a4.bd9d, 359 réglages). **Lancer la suite complète au moins tous les 5 lots**, et ré-enregistrer la référence des réglages à chaque lot qui ajoute des réglages.

- 2027-01-01 (design-equilibrage, configuration d'ensemble n°3) : après une reprise de session, un script lancé avec `nohup` peut rester vivant ; avant de relancer un balayage, vérifier avec `ps aux | grep run.sh` (un `grep simu` ne le montre pas), sinon deux `./simu balayage` tournent en parallèle et corrompent le CSV.
- 2026-12-31 (lots 53 à 59) : un règle qui supprime un défaut visuel (arrêts du porteur, passe risquée) fait presque toujours monter les tirs tant que la défense ne ferme pas le porteur ; mesurer le visuel et les tirs dans la même configuration, jamais l'un sans l'autre.
