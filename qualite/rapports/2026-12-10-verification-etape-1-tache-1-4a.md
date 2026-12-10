# Vérification : étape 1, tâche 1.4a (le ballon joué)

VERDICT : ACCEPTÉ, avec réserves (aucun écart sur les règles fixes ni sur les valeurs annoncées ; trois manques du plan déclarés par le développeur, à trancher par le CTO ; trois erreurs mineures de texte).

## Ce que j'ai réellement fait
- `./simu verifier` : 599 sur 599. `./simu match --graine 42` : `2bc9.97be.63b1`. Lot 1000 : 6 verts sur 6.
- Les 21 anciennes situations et les six nouvelles, deux fois chacune (`--graine 1 --sans-ouvrir`) : toutes les empreintes sont celles de `jeu/LISEZMOI.md`, identiques aux deux lancements. S24, s25-passe, S26 : même empreinte aux graines 1, 2 et 7 (aucun tirage, comme annoncé).
- Journaux lus par programme (Python) : trajectoires de passe recalculées en pas de 0,1 s (R12) et comparées trame par trame ; course de B6 recalculée avec le profil de R8 ; point d'accès de S22 recalculé avec R57 ; horloge de jeu effectif recalculée depuis les états du ballon.
- S22, S23, s03-b jouées sur 200 graines (600 lancements).
- Code lu : `LeBallonJoue.cs` (Toucher, Departager, Frapper), `CourseAuBallon.cs`, `BallonMort.cs`, `MoteurAgents.cs` (flux).
- Mutations dans une copie sous /tmp (supprimée) : cinq réglages changés un par un.
- Pages S22 et S24 avec Playwright (`chromium.launch()`), lecture complète, clic sur chaque ligne d'événement.
- Fiche de test suivie, étapes 1 à 9 (sauf GitHub Desktop). `./simu nettoyer` lancé : `sorties/ vidé : 111.8 Mo libérés (1268 fichiers)`.
- Non lancé : rien de refusé par un garde-fou.

## Constats

### 1. Valeurs annoncées contre journal
| Grandeur | Annoncé | Mesuré dans le journal / mon calcul |
|---|---|---|
| S22 vitesse de départ | racine(144+60) = 14,28 | 14,283 ; trajectoire du journal à 0,004 m de la mienne sur 8 pas |
| S22 point d'accès de B6 | u = 61,3 | contact en u = 61,26 (arrivée x = 8,76 + 52,5) ; mon calcul continu donne 61,20 (ballon 0,820 s, B6 0,819 s) ; sur la grille de pas : 62,25 au pas 9. Écart de 0,04 à 0,1 m avec « vers 61,3 » : conforme |
| S22 course de B6 | profil R8 | journal = mon calcul à 0,004 m sur 9 pas (départ au pas 2, réaction 0,06 s) |
| S23 vitesse à 1 m de A10 | 24,45 | 24,454 ; contact au pas 4 |
| S23 p | 0,63 | 0,628 à 0,630 (pression 0,74) |
| S24 sortie | (50 ; 34), pas 7 | (50 ; 34), pas 7 ; trajectoire à 0,003 m |
| S24 remise | « 7 s environ » | pas 71 = 6,4 s depuis le pas 7 ; B6 à 0,946 m du ballon, vitesse moyenne 2,10 m/s (0,3 × 7). L'écart est expliqué : B6 avait déjà couru 0,5 m avant le ballon mort et la règle s'arrête à 1 m. Passe vers B7 absente (R50, tâche 1.4c) : déclarée |
| S26 | hors-jeu, coup franc (80 ; 0), B4 | hors_jeu pas 15, coup franc en x = 27,5 (u = 80), remis par B4 au pas 65 |
| s25-passe | six mètres (99,5 ; 0), B1 | six mètres en u = 99,5, remis par B1 au pas 54 ; vitesse de passe 13,2 m/s recalculée |
| s03-b | contrôle de A10 pas 20, u = 59 | pas 20, arrivée u = 59 (6,5 + 52,5) |
| Horloge S24 | arrêtée pendant le ballon mort | 7 pas comptés puis plus rien du pas 8 au pas 70 ; reprend au pas 71 (page : 00:00 figé de la trame 7 à la trame 71, 00:01 au pas 76) |

### 2. Probabilités (200 graines, intervalle de Wilson à 95 %)
| Situation | Annoncé | Réussis | Fréquence | IC 95 % | Écart |
|---|---|---|---|---|---|
| s03-b (A10) | 0,83 | 166 / 200 | 0,830 | 0,772 à 0,876 | z = 0,00 |
| S22 (B6, 1er contrôle) | 0,70 | 136 / 200 | 0,680 | 0,612 à 0,741 | z = -0,62 |
| S23 (A10, 1er contrôle) | 0,63 | 122 / 200 | 0,610 | 0,541 à 0,675 | z = -0,59 |

S23, « raté annoncé 37 %, mesuré 78/200 » : exact (78 ratés = 39 %, 74 attendus, écart-type 6,8). C'est du bruit, pas un écart réel. Sur les graines 1 à 20 : 3 ratés (spec : « environ 7 ») ; probabilité d'en avoir 3 ou moins avec 37 % : 3 % ; les graines 21 à 200 donnent 75 / 180 = 42 %. Le « 7 sur 20 » de la spécification n'est qu'un ordre de grandeur, pas une valeur à retrouver. S22 : 136 interceptées, 64 contrées sur 200.

### 3. Le moteur produit le résultat
- `Appliquer` ne reçoit que les flux `physique` et `arbitre` ; le flux `decision` n'entre jamais dans `Match.Agents.Physique`.
- Les tirages sont : z1 et z2 de la frappe (aucun si `sans_erreur`), U et U' du contrôle, et l'égalité stricte (`Departager`) : tous `physique`. `arbitre` n'est pas tiré. `CourseAuBallon.cs` et `BallonMort.cs` n'ont aucun tirage.
- L'issue d'une passe (`recue`, `interceptee`, `contree`, `hors_jeu`) est écrite à `Toucher`, après le tirage du contrôle. Les joueurs signalés hors-jeu sont fixés à la frappe, l'issue tombe au contact. Rien n'est décidé avant la physique.

### 4. Les tests savent échouer (copie /tmp, un réglage à la fois)
| Réglage changé | Empreintes qui bougent | Tests rouges |
|---|---|---|
| `controle.reussite_base` 0,95 → 0,5 | s03-b, S23 (S22 inchangée à la graine 1 : elle échouait déjà) | 5 |
| `controle.perte_vitesse` 0,02 → 0,05 | aucune à la graine 1 | 1 |
| `passe.vitesse_arrivee` 12 → 10 | S22, S26, s25-passe | 9 |
| `remise.delai` 50 → 30 | S26, s25-passe (S24 inchangée : B6 met 6,4 s, le délai ne l'arrête pas) | 6 |
| `ballon.frottement` 1,5 → 2,0 | S02, S22, S23, S24, S26, s25-passe | 15 |

### 5. Pages (S22, S24)
Aucune erreur console, zone `erreur` vide. Les six lignes d'événements de chaque page sont cliquables et mènent au bon pas (S24 : remise au pas 71, `00:07`, ballon `tenu` par B6 ; S22 : contrôle raté au pas 9, réussi au pas 15). Pendant S24 la ligne « Jeu effectif » reste à `00:00` du pas 10 au pas 66 pendant que l'horloge de jeu va de `00:01` à `00:06`.

### 6. Fiche de test, étape par étape
Étapes 1 à 9 : chaque « Tu dois voir » est exact (empreintes, issues, événements, `00:07`, `sorties/ vidé :`, bouton `Lecture` présent). Réserves de lisibilité :
- Étape 6 : l'horloge « Jeu effectif » démarre à `00:00` et ne gagne que 0,7 s avant le ballon mort : elle reste à `00:00` avant, pendant et juste après. Raphaël voit une horloge figée à `00:00`, pas une horloge qui « s'arrête ». À lui dire : comparer avec l'horloge du haut qui va jusqu'à `00:07`, et attendre `00:01` après la remise.
- Étape 3 : la ligne `passe · … → contree` apparaît avant la ligne `controle · … → rate` (ordre de la spécification, R60), ce qui peut surprendre.
- La description affichée par la commande dit « vers 11,5 m du départ » ; le contact réel est à 11,26 m. LISEZMOI dit « 11 m ».

### 7. Critères de la mission
1. Contenu de la ligne 1.4a : fait et testé, sauf trois points (voir « À reprendre »). `CONDUIRE`, `TEMPORISER`, `CENTRER`, `DEGAGER` existent dans le code et ont des tests, mais aucune situation ne les montre.
2. Valeurs annoncées : conformes (tableau 1).
3. Pages : conformes.
4. Rien ne bouge : conforme (graine 42, lot, 21 empreintes).
5. Erreurs en français : `./simu situation S27` et `./simu situation` sans nom répondent par `ERREUR : …` et la liste des situations, avec un exemple. Exemples lancés : ceux de la fiche. Non tous essayés : les erreurs de situations mal écrites (testées par le développeur seulement).
6. LISEZMOI à jour. Les `<nom>` restants (lignes 160, 236, 239) décrivent des options ou un titre de page, pas des commandes à taper : acceptable, à signaler.

## À reprendre
Rien ne bloque. À trancher par le CTO / la Conception (tous déclarés par le développeur, je les ai confirmés dans le code ou la page) :
1. R5 : `CommencerLaPeriode` existe mais la boucle ne l'appelle pas ; la seconde période et `debut_de_periode` avec `sens` n'arrivent donc dans aucun journal. La ligne 1.4a du plan les nomme.
2. R18 : la page de S24 écrit `phase · Équipe B → attaque_placee` pendant le ballon mort (clic « phase » au pas 8) au lieu de `phase_arretee`.
3. Fin d'une situation fermée « comme une période » (Conventions communes) : non appliquée.
4. À corriger plus tard, hors blocage : le texte « vers 11,5 m » de `s22.json` (le calcul donne 61,2 à 61,3, soit 11,2 à 11,3 m).

## Non vérifiable
- Le Mac (tout a été lancé sous Linux) ; l'ouverture automatique du navigateur (la commande dit « Le navigateur n'a pas pu être ouvert depuis ici » : message clair, page ouverte avec Playwright).
- Les cas « pas essayés » du développeur : R60 passeur qui retouche, R62 signalements qui tombent, ballon lobé sortant vers un joueur qui court.
- Le jugement de Raphaël sur le réalisme (interception, 6 secondes de remise).

À VALIDER PAR RAPHAËL : les sept choix listés en fin de `tech-moteur-physique.md` (R57 point d'accès gardé, R58 délais inclus, R62 ordre des lignes, R1 opération 6, R66 allure, R63 touche sans dernier joueur, direction d'un contrôle raté).
