# Le CTO (`chef-cto`)

Mission du 2026-12-10 : le plan technique. Fiche : `memoire/missions/2026-12-10-plan-technique.md`.

Ce fichier ne contient que ce que ce chef a dit, mot pour mot.

## 1. Le plan de mission

Aucun agent lancé (repli du skill) : voici le plan et la consigne. Rien ne vient de la mémoire utilisateur.

### PLAN

```
TÂCHE 1 : comparer les technologies, puis écrire le plan technique (socle, étapes 1 et 2)
  POUR : tech-architecte
  LIVRABLE : technique/decisions/2026-12-10-choix-des-technologies.md, puis technique/plan-technique.md
  CRITÈRE : les sept critères de la fiche ; rien de tranché à la place de Raphaël
  DÉPEND DE : rien
```

Une seule tâche : les deux fichiers relèvent du même sous-agent, et le second découle du premier.

### CONSIGNE (mot pour mot)

> Écris, dans cet ordre, `technique/decisions/2026-12-10-choix-des-technologies.md` puis `technique/plan-technique.md` (format de ton skill). Aucun code, aucune installation.
>
> Lis : `memoire/missions/2026-12-10-plan-technique.md` (ses sept critères et ses contraintes sont les tiens), ses sources, et les skills `moteur-de-match` et `simulation-en-lot`.
>
> Note de décision : deux ou trois options complètes (langage de simulation, outil de la visionneuse, moteur d'interface futur), comparées selon les six critères du skill. Chaque fait sur un outil : lien officiel et date de lecture, sinon « non vérifié ». Recommandation, et ce qui la ferait changer. Tu ne tranches pas.
>
> Plan : écrit pour l'option recommandée, marqué « provisoire », en signalant les sections qui changeraient autrement. Détaillé pour le socle et les étapes 1 et 2 ; monde et sauvegardes : principes seulement. Il contient :
> - l'interface unique du moteur (réglages en entrée, journal en sortie), la liste d'actions entre décision et physique, et ton verdict argumenté : tenable ou non pour agents et repli ;
> - ce qui joue un match dans le socle avant le moteur (propose un moteur factice, « À VALIDER ») ;
> - l'enveloppe du journal (format, version), pas la liste des événements, qui revient à la Conception ;
> - les trois commandes de Raphaël, marquées « non testées », et ce qu'il verra ;
> - où vivent réglages, seuils (`specs/equilibrage/seuils.md`) et compteur de cycles, et qui les tient ;
> - le coût mensuel nouveau : zéro, ou chiffré.
>
> Aucun seuil, aucune règle du moteur, rien du projet dans tes recherches web. « À VALIDER PAR RAPHAËL » en mots simples : ce qu'il installe, tape, voit.

### Mal cadré ou manquant

1. **Commandes provisoires.** La fiche veut un plan précis sans technologie arrêtée, et rien n'est installé : les commandes du critère 5 seront non testées. Le guide d'installation des Opérations doit attendre la validation du choix.
2. **Qui valide le choix.** La fiche dit Raphaël ; le skill `plan-technique` et `memoire/questions-ouvertes.md` disent le board. À trancher par toi.
3. **Le socle sans moteur.** La fiche ne dit pas ce qui y « joue un match ». J'ai demandé un moteur factice, à valider.
4. **Compteur de cycles sans propriétaire.** Le plan proposera un emplacement ; il ne peut pas l'imposer à la Qualité ou à la Production.
5. **Critère 4.** Sur papier, ce sera un avis argumenté. La preuve est un test de contrat à livrer avec le socle.
6. **Critère 1.** Il dépend de l'accès web du sous-agent. S'il est bloqué, attends-toi à beaucoup de « non vérifié ».

## 2. La relecture du livrable

RAPPORT DE MISSION : plan technique (relecture)

VERDICT DU CHEF : à reprendre, en une seule passe courte, sur trois points du plan. La note de décision est acceptée. Les sept critères sont remplis ; les défauts sont une contradiction interne et deux trous.

CRITÈRE PAR CRITÈRE
1. Rempli. Note, sections 3 à 5 et 12 : liens, dates et « non vérifié » présents. Je n'ai pas rouvert les liens (pas d'accès web ici) : à sonder par la Qualité.
2. Rempli. Note, ligne 3 et section 13 ; plan, ligne 3 et « À VALIDER PAR RAPHAËL ».
3. Rempli. Plan : « Modules », « Le journal de match », « Hasard », étapes S1 à S6.
4. Rempli. Plan, « Le verdict » (l. 165-193) : tenable pour l'entrée, les événements et l'aval, pas pour les positions continues. Je partage ce verdict.
5. Rempli, avec un trou (point C). Plan, « Lancer et tester », commandes marquées non testées.
6. Rempli. Plan, « Réglages, seuils et compteur de cycles ».
7. Rempli. Plan, « Coût » ; note, section 11 : zéro.

À REPRENDRE (`technique/plan-technique.md`)
A. Lignes 71-72 et 611 : « changer de moteur ne les touche pas », « interchangeables pour tout ce qui est en aval » et « le socle reste » contredisent le verdict (l. 176-188 : visionneuse réécrite, mesures de positions perdues). Aligner sur le verdict.
B. Ligne 465 : le rejeu identique entre systèmes est repoussé « avant toute version distribuée ». Or Claude travaille sous Linux et Raphaël sur Mac : la question se pose dès S3, et pour `jeu/tests/references/`.
   - Ajouter à S3 la comparaison d'empreinte entre les deux machines, et dire sur laquelle naissent les références.
   - Ajouter au tableau « Avant tout code » (l. 574) : vérifier que le kit .NET s'installe là où Claude travaille. Ce point n'est vérifié nulle part et manque à la section 12 de la note.
C. Lignes 457 et 484-494 : un match est identifié par sa graine, son moteur, ses réglages, ses équipes et ses tactiques, mais les commandes ne passent que la graine. Écrire la règle par défaut (quel moteur, quel scénario) et comment en changer. Ligne 476 : écrire la commande pour se placer dans `jeu/`.

À VALIDER PAR RAPHAËL
1. Technologies : je recommande l'option A, en deux temps.
   - Maintenant : le langage (C#, un seul installateur où tu cliques) et la visionneuse dans ton navigateur.
   - Plus tard : Godot, seulement après un essai de branchement, car son accord avec .NET 10 n'a pas pu être lu.
   - `memoire/questions-ouvertes.md` prévoit un board pour ce choix : un comité restreint suffit, ou ta validation directe.
2. Le « faux match » du socle (moteur factice) : je confirme.
3. Le compteur de cycles tenu par la Qualité : je confirme ; il faut aussi l'accord de la Qualité.
4. « Sans test vert supplémentaire » veut dire battre le record de tests verts : je confirme.
5. Ta version de macOS et ta puce (Apple ou Intel).

MON AVIS DE CHEF
Travail solide, honnête sur ce qui n'est pas vérifié, et rien n'est tranché à la place de Raphaël.
Le verdict sur l'interface est un avis argumenté, pas une preuve : il ne rouvre pas l'option C du board.
Le risque que je surveille est l'empreinte identique entre Linux et Mac, à éprouver dès le socle.
