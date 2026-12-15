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

## 2. Erreurs vues : ne plus les reproduire

1. **Le chef n'a pas l'outil Agent dans le cloud** (constaté plusieurs fois). Voie normale : le chef rend son plan court, **le CEO lance les sous-agents**, le chef relit sur fichiers, la Qualité vérifie. Ne pas perdre un lancement à tester l'imbrication.
2. **Un chef qui réécrit la consigne du CEO** l'abîme : la consigne du CEO est transmise mot pour mot, le chef ajoute à la suite.
3. **Les deux agents sans terminal** : `design-technique` et `chef-cto` ne lancent rien. Le CEO lance les calculs et donne au CTO un fichier de diff (il n'a pas git).
4. **Le hook de recopie ne tourne pas toujours** (nul le 15/12 : résumés au lieu du mot pour mot). Chaque consigne demande donc à l'agent d'écrire lui-même son rapport final dans `memoire/seances/<dossier>/<agent>.md`, et le CEO contrôle en fin de tâche qu'aucun fichier ne manque. Les agents lancés en arrière-plan ne sont pas recopiés par le hook.
5. **Une fiche de board ou de mission avec un faux fait** coûte un tour entier (« 1 300 matchs en 1 h 45 » : c'est 100). Le CEO vérifie chaque chiffre de la fiche dans le suivi avant de la lancer.
6. **Un chiffre n'est jamais une cible** (règle du 12/12). Un signal anormal (52 buts pour 153 tirs) se note pour 2.6 ; il ne justifie pas un réglage. Une consigne de correction dit le comportement réel reproduit et sa source.
7. **Une fiche de test qui décrit une case ou une ligne qui n'existe pas** (« Cône du tir » sur une page sans tir, console qui n'affiche pas les événements) fait perdre du temps à Raphaël : chaque ligne est suivie sur la vraie page avant envoi.
8. **Une spec qui calcule un cas immobile** alors que le moteur le fait bouger (point de coupe, receveur immobile, 2.2i) : chiffrer au moins un cas où l'autre joueur arrive pile à temps.
9. **Textes périmés** (nombre de situations, LISEZMOI, exemples d'erreur qui ne marchent pas, commentaire d'une règle retirée) : à chaque changement de réglage, récrire les textes qui en dépendent dans la même tâche, et lancer chaque exemple affiché.
10. **Un module touché hors de sa ligne du plan** : l'annoncer avant, et signaler à l'agent concerné (ex. deux modifications de `LePorteurDecide.cs` signalées à `tech-moteur-ia`).
11. **Fréquence mesurée sur peu de graines** : intervalle à 95 % (Wilson, 1,96 écart-type) sur 200 graines avant de parler d'écart ; programme gardé dans le dépôt.
12. **Aucune donnée sans licence vérifiée** : StatsBomb Open Data est interdit en usage commercial (art. 1.2.2), on ne s'en sert pas ; Wyscout 2019 sert. Pas de recherche payante.
13. **Fable bloqué jusqu'au 20/12** : les agents `fable` se lancent avec `model: "opus"` ; ne pas remettre Fable avant cette date, puis le rétablir (demande de Raphaël).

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

Vidéo « Comprendre l'IA comme le top 1 % » (envoyée par Raphaël le 15/12, vue sans le son : plans, intertitres et écrans). Neuf niveaux : yapper, exemples, workspace, skills, vérification, orchestration, routines, masse salariale, goût. Où en est le studio, et ce qu'on en fait :

| Niveau | Idée | Dans le studio |
|---|---|---|
| 1 Yapper | donner beaucoup de contexte parlé, pas une phrase | le CEO lit un long message de Raphaël en entier et en tire une fiche courte ; la fiche de mission porte l'intention (« POURQUOI ») |
| 2 Exemples | montrer le résultat attendu | chaque skill de livrable pointe un **modèle** réel et bon (fiche de test acceptée, rapport de séance, spec chiffrée) plutôt que décrire |
| 3 Workspace | un petit fichier d'entrée, « le reste est dans /ressources » | `CLAUDE.md` court (CEO), `omitClaudeMd` pour les agents, la fiche renvoie des chemins |
| 4 Skills | une page, un geste, mesuré | 55 skills maison : on en fusionne plutôt qu'on n'en ajoute ; un skill qui ne sert pas se retire |
| 5 Vérification | l'agent dispose d'une **boucle de rétroaction** : il lance, regarde, corrige (qualité ×2 à ×3) | déjà là : tests, empreintes, interrupteurs, Qualité qui refait ; à garder avant tout nouveau principe |
| 6 Orchestration | découper en lots, un agent par lot, en parallèle | règle de mission : lots indépendants lancés **dans un seul message**, jamais deux agents sur le même fichier |
| 7 Routines | ce qui se répète se fait tout seul | fils d'équipe, suivi des étapes, tableau de bord (`./tableau`) : le CEO les enchaîne à chaque tâche finie ; à planifier si Raphaël le veut |
| 8 Masse salariale | savoir ce que coûte chaque agent et chaque skill | `ops-couts` mesure (tokens par tâche, jamais estimés) ; tableau par agent à tenir ; couper ce qui coûte sans servir |
| 9 Goût | l'humain juge, l'IA propose | Raphaël décide sur ce qu'il voit : fiche Mac courte, « à valider » en tête, jamais de verdict présenté à sa place |

Niveaux pas encore atteints : 2 (modèles dans les skills), 7 (routines planifiées), 8 (tableau des coûts mesuré par agent). Ce sont les prochains chantiers d'Opérations.

## 5. Règles de Raphaël à ne jamais perdre

Reproduire le vrai football avec source, jamais viser un chiffre · aucun rôle prédéfini, chaque joueur s'adapte · les équipes désignées par Raphaël font le travail · fusion automatique après Qualité + CTO, puis fiche Mac · suivi des étapes mis à jour sans le lui envoyer · fils d'équipe alimentés après chaque tâche · la durée de développement n'est pas un critère · forfait 100 $ : économiser.
