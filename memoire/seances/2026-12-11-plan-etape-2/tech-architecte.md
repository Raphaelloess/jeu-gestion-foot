FAIT : `technique/plan-technique.md`, section « L'étape 2 du moteur », écrite : douze lignes de tâches, ce que chacune lit, ce qui manque, treize trous, chemin jusqu'au verdict. Aucun code, aucun commit.

| Tâche | Qui | Contenu | Raphaël voit |
|---|---|---|---|
| 2.0a | `design-technique` | Trous, `calculs/defense.py` | « aucun écart » |
| 2.0b | `design-equilibrage` | Trois seuils | 23 lignes |
| 2.1 | physique | État, gestes acceptés | Empreinte inchangée |
| 2.2a | IA | R75, R76 | `cadrage`, `coupe_ligne` |
| 2.2b | IA | R77 à R79 | u = 32,88 |
| 2.3a | physique | R81, R83, R84 | Ligne `duel` |
| 2.3b | physique | R82, coup franc | `faute` |
| 2.3c | IA | R80, R47 | Trois issues |
| 2.4 | physique | R85, R86, version 2 | Duel aérien |
| 2.5a | performance | Durées | `performance.md` |
| 2.5b | outils | Trois mesures | « N verts sur 23 » |
| 2.6 | Qualité | Cycles | Compteur |

Existent : les 49 valeurs, attributs, curseurs, gestes, motifs, flux `arbitre`. Manquent : situations S29 à S35, S37, S38, tactiques de variante, scénarios `agressivite-1` et `-5`, trois seuils.

TROUS (`design-technique`) : T1 R75 contre R57 ; T2 cible entre deux désignations ; T3 ordre et motif de R77 à R79 ; T4 défenseur désigné pendant une remise (rayon 12 m contre 9 m) ; T5 portée et lieu du duel ; T6 agressivité, que la Physique ne lit pas ; T7 suites de R84 ; T8 duel aérien après rebond (1,23 m), issue de la passe ; T9 flux de la tête ; T10 aucune situation à geste forcé ; T11 aucun programme de calcul pour S29 à S38 ; T12 situations de l'étape 1 avec la défense ; T13 joueur déplacé puis victime.

À VALIDER PAR RAPHAËL : commencer 2.2a avant ses essais du ballon naturel et de 1.5b ; cinq essais ou un seul ; alignement, marquage, couverture, définition du duel, jugés en les voyant.

COMMENT VÉRIFIER : lire la section ; `grep -c "duel_sol\." jeu/donnees/reglages/agents.json` affiche 10.

CE QUI RESTE : version du plan gardée à 0.4 (ligne d'historique ajoutée) ; chemins exacts des curseurs laissés aux rapports.
