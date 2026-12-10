# Mission : course du joueur et règles du placement (2026-12-10)

## La fiche

- **CE QU'IL FAUT PRODUIRE** : une retouche ciblée de `specs/moteur-de-match/01-etapes-1-2.md`, puis son application dans le code.
- **ÉQUIPE** : Conception, `design-technique` seul (retouche ciblée) ; puis Qualité (valeurs recalculées) ; puis Technique (`tech-moteur-physique`, `tech-affichage-match`).
- **CE QUE RAPHAËL A DIT** (2026-12-10, après avoir regardé S01 sur son Mac) : « La course du joueur pourrait être un tout petit peu plus soudaine à l'accélération (surtout au démarrage) et au freinage (surtout au moment de s'arrêter), actuellement on a quelque chose de très régulier qui enlève un peu le côté naturel même si il paraît déjà plutôt bien. » Sur le ballon : crédible ; il veut que le ballon repose sur des principes physiques (vitesse, frottement, gravité), ce qui est déjà le cas. Sur la carte de décision « Corriger la règle de freinage pour que le joueur s'arrête net ? » : sa remarque vaut oui.
- **LES SIX POINTS À ÉCRIRE DANS LA SPÉCIFICATION** :
  1. **Accélération** (R8) : plus forte au démarrage, décroissante quand la vitesse approche de la vitesse maximale (au lieu d'une accélération constante). « Un tout petit peu » : l'effet doit rester mesuré. Formule simple, calculable pas par pas de 0,1 s, sans fonction que le Noyau n'a pas ; les réglages nouveaux nommés, avec unité et mécanisme.
  2. **Freinage** (point 21) : récrit en pas discrets pour que le joueur s'arrête sur sa cible sans la dépasser ni en repartir, et avec un arrêt plus sec à la fin. Piste du CTO : w²/(2a) + w × 0,05 ≤ d (voir `memoire/seances/2026-12-10-etape-1-taches-1-2/chef-cto.md`).
  3. Les valeurs attendues de S01, S01 variante vitesse 90, S10 et S32 **recalculées par un petit programme en pas de 0,1 s**, jamais par la formule continue ; « sommet lu sur les trames » précisé pour S03 ; la convention « le premier pas joué est le pas 1 » reprise de la note de fin.
  4. Les cinq curseurs « équipe en possession » : dans quel rôle ils sont lus.
  5. P10 (phase de départ entre 33 et 37 m, événement `phase`) et P14 (forme de `reglages_tactiques_non_lus`), s'ils sont encore ouverts.
  6. Le nom du motif d'un joueur dont la cible est imposée par la situation (aujourd'hui `placement`) ; confirmer le jeu effectif compté sur ballon « tenu » ou « libre ».
- **SOURCES** : la spécification (R7 à R9, point 21, S01, S10, S32, S03, P10, P14, tactique `base-442`) ; `jeu/src/Match.Agents.Physique/PhysiqueDuPas.cs` (ce que le code fait aujourd'hui) ; `jeu/donnees/reglages/agents.json` ; les rapports de `memoire/seances/2026-12-10-etape-1-taches-1-2/`.
- **CONTEXTE** : jeu de gestion de football solo, monde fictif. Le moteur produit le résultat, jamais l'inverse. Le moteur avance par pas de 0,1 s (constante). Raphaël ne code pas : chaque règle se vérifie par une situation et un affichage.
- **RECHERCHE WEB** : aucune. Si un repère du football réel manque (profil d'accélération d'un sprinteur), le dire en « à vérifier par la Recherche football », sans chercher.
- **CRITÈRES** : (1) les six points ont leur texte dans la spécification, à l'endroit des règles concernées, sans réécrire le reste ; (2) chaque valeur attendue modifiée est donnée avec le programme qui la calcule, rangé dans `specs/moteur-de-match/calculs/` ; (3) la liste exacte de ce que la Technique doit changer (réglages ajoutés ou modifiés dans `agents.json`, lignes de règles) ; (4) une liste « à valider par Raphaël » de trois points au plus, en mots simples.

## Le rapport (2026-12-10)

- **Conception** (`design-technique`) : R7 et R8 récrites (accélération dégressive : 5 m/s² à l'arrêt, 3 à pleine vitesse ; freinage en pas entiers, une fois et demie plus fort ; arrêt net sous 1,2 m/s) ; les quatre précisions faites (cinq curseurs lus à l'étape 3, P10 et P14 fermés, motif `impose`, jeu effectif confirmé). Son programme `course.py` n'avait pas pu être lancé par elle : lancé par le CEO, « aucun écart ».
- **Physique** : appliquée par `tech-moteur-physique`, coupé par la limite d'usage avant son rapport ; travail constaté par le CEO (voir son fichier de séance). 504 tests ; S01 s'arrête net au pas 55, sans dépassement ; tout le reste inchangé.
- **À valider par Raphaël** (Conception) : démarrage un quart plus vif ; freinage une fois et demie plus fort ; lancé vers une cible trop proche, le joueur la dépasse de 0,74 m puis revient.
- **À vérifier par la Recherche football** : temps pour atteindre la vitesse maximale ; rapport freinage sur accélération.
- **Qualité** (`qualite/rapports/2026-12-10-verification-course-du-joueur.md`) : accepté. Tous les pas de S01 et de la variante vitesse 90 comparés au programme : 5 mm au plus en position. Un réglage changé fait rougir 12 tests. Deux textes corrigés par le CEO (avertissement périmé dans la spécification, unité de `part_freinage`). Limite : le test des repères couvre 37 pas sur 80.
- **CTO** : pas de relecture séparée pour cette reprise, par économie : la Qualité a relu le code contre R7 et R8 (même ordre). Le CTO relira avec la tâche 1.3.
- **Leçon** : ajoutée à la fiche de `design-technique` (dire en tête quand un programme n'a pas pu être lancé).
- **Retour d'expérience** : `design-technique` n'a aucun outil pour lancer un programme ; le CEO doit le lancer à chaque fois (ou la fiche de l'agent doit recevoir l'outil Bash, à proposer à `ops-recruteur`).
