# Équipe Technique

Dirigée par `chef-cto`. Tout ce que ses agents ont dit, mot pour mot, séance après séance. Ce fichier est fabriqué à partir de `memoire/seances/` : on ne le modifie pas à la main.

## 2026-12-10 : plan technique

### Le CTO (`chef-cto`)

### 1. Le plan de mission

Aucun agent lancé (repli du skill) : voici le plan et la consigne. Rien ne vient de la mémoire utilisateur.

#### PLAN

```
TÂCHE 1 : comparer les technologies, puis écrire le plan technique (socle, étapes 1 et 2)
  POUR : tech-architecte
  LIVRABLE : technique/decisions/2026-12-10-choix-des-technologies.md, puis technique/plan-technique.md
  CRITÈRE : les sept critères de la fiche ; rien de tranché à la place de Raphaël
  DÉPEND DE : rien
```

Une seule tâche : les deux fichiers relèvent du même sous-agent, et le second découle du premier.

#### CONSIGNE (mot pour mot)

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

#### Mal cadré ou manquant

1. **Commandes provisoires.** La fiche veut un plan précis sans technologie arrêtée, et rien n'est installé : les commandes du critère 5 seront non testées. Le guide d'installation des Opérations doit attendre la validation du choix.
2. **Qui valide le choix.** La fiche dit Raphaël ; le skill `plan-technique` et `memoire/questions-ouvertes.md` disent le board. À trancher par toi.
3. **Le socle sans moteur.** La fiche ne dit pas ce qui y « joue un match ». J'ai demandé un moteur factice, à valider.
4. **Compteur de cycles sans propriétaire.** Le plan proposera un emplacement ; il ne peut pas l'imposer à la Qualité ou à la Production.
5. **Critère 4.** Sur papier, ce sera un avis argumenté. La preuve est un test de contrat à livrer avec le socle.
6. **Critère 1.** Il dépend de l'accès web du sous-agent. S'il est bloqué, attends-toi à beaucoup de « non vérifié ».

### 2. La relecture du livrable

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

### tech-architecte

### Reprise après relecture du chef

FAIT :
Les trois points du CTO sont corrigés dans le plan (version 0.2), et la ligne manquante est ajoutée en section 12 de la note. Les deux besoins de la Recherche football sont notés sans fixer la liste des événements. Rien installé, aucun code.

FICHIERS :
- /home/user/jeu-gestion-foot/technique/plan-technique.md
- /home/user/jeu-gestion-foot/technique/decisions/2026-12-10-choix-des-technologies.md (section 12, une ligne, l. 190)
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-plan-technique/tech-architecte.md (cette section)

COMMENT VÉRIFIER :
Lire dans le plan :
- A : l. 71-72 et 674. En cas de repli : Visionneuse réécrite, mesures de positions perdues ; « le socle reste » a disparu.
- B : l. 481-489 (références créées sous Linux, valables une fois retrouvées sur le Mac, un seul jeu de références), l. 652 (S3 : comparaison d'empreinte entre les deux machines), l. 641 (préalable kit .NET).
- C : l. 473 et 542-563 (fichier `jeu/donnees/par-defaut.json`, options `--moteur` et `--scenario`, affichage de ce qui est utilisé), l. 503 (`cd ~/jeu-gestion-foot/jeu`, et le glisser-déposer du dossier).
- Recherche football : l. 270-281.

À VALIDER PAR RAPHAËL :
Rien de nouveau. L'emplacement du dépôt sur son Mac reste à connaître, pour le guide.

CE QUI RESTE :
- Kit .NET sous Linux : non essayé. Constaté seulement : `dotnet` absent de ma session ; Ubuntu 24.04 x64, présent dans la liste officielle relue ce jour.
- La règle par défaut est une proposition technique, non testée.
- Vu, non touché : le plan dit qu'un scénario fixe « sur quelles graines », alors que `lot` les numérote de 1 à N. À trancher par le CTO.
- Rien d'autre n'a été modifié. Aucune information tirée de la mémoire utilisateur.

### Reprise après le contrôle de la Qualité

FAIT :
Reprise unique faite. Plan en version 0.3 (option A validée, bandeau retiré, ordre aligné sur la décision) ; note passée à « validée par Raphaël ». Aucun code, aucun site rouvert.

FICHIERS :
- /home/user/jeu-gestion-foot/technique/plan-technique.md (P)
- /home/user/jeu-gestion-foot/technique/decisions/2026-12-10-choix-des-technologies.md (N)
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-plan-technique/tech-architecte.md

COMMENT VÉRIFIER (lire aux lignes indiquées) :
- Écart 1, corrigé : P 710-726, tous les préalables avant le socle.
- Écart 2, corrigé : P 145, 172-183 (dix points sous réserve, dont les sept relevés).
- Écart 3, corrigé : P 169, 459, 680 (anomalies dans l'outil, hors compte).
- Écart 4, corrigé : P 412, 688 (la commande fixe les graines).
- Écart 5, corrigé : P 301, 650-663.
- Écart 6, corrigé : P 78, 235.
- Écart 7, corrigé : N 88, 91, 121, 124, 125.
- Écart 8, corrigé : P 665. Écart 9, corrigé : P 416.
- Critère 4 : P 208-225, 787.
- Signalés : Rust, N 178 ; physique plus fine, P 182 ; empreinte des conditions, P 277, 507 ; fin de support, P 50, N 180 ; listes de macOS, P 794, non levé.
- Sources : non corrigé, hors de ma portée. État écrit N 7.
- Faits nouveaux : validation, P 3, N 3 ; essai du kit, P 533, 720, N 57. `dotnet --version` relancé : 10.0.115.

À VALIDER PAR RAPHAËL :
P 776-795. Nouveaux : le coût du repli (point 4) ; le socle en parallèle, proposition non appliquée, mon avis étant de garder l'ordre (point 5).

CE QUI RESTE :
- Version 0.3 non recontrôlée par la Qualité.
- Constat nouveau : kit 10.0.115 dans le cloud, 10.0.405 sur la page du Mac. On fige .NET 10, pas un numéro exact (P 46-50).
- Pour le CEO : `seuils.md` avant le socle ou avant l'étape 1 (P 722) ; script de démarrage.
- Pour la Conception : les seuils à un seul endroit (P 460).
- Propositions nouvelles, à confirmer : option `--premiere-graine`, anomalies hors compte.
- Mémoire utilisateur non utilisée.

## 2026-12-10 : que construire en premier

### Le CTO (`chef-cto`)

### Tour 1 : position, sans voir les autres

POSITION : B, précédé d'un socle mince : bibliothèque en ligne de commande, graine rejouable, journal d'événements, simulation en lot, affichage en pastilles.

POURQUOI :
1. Le calcul rapide de A repose sur une table calibrée sur le moteur complet (chapitre 7). Sans moteur, la boucle de saison tourne sur des résultats inventés : équilibrage à refaire.
2. Le choix agents ou repli fixe le journal d'événements, dont dépendent analyse, éditeur tactique et table. Il teste aussi l'hypothèse la plus fragile : équilibrer sans lire le code.
3. C ne gagne rien : la durée ne compte pas, le goulot est la vérification par Raphaël, que deux chantiers divisent.

RISQUE PRINCIPAL : rien de jouable pendant longtemps, et le moteur sans fin si le critère d'arrêt reste flou.

CONDITIONS :
- Plan technique et spécification des étapes 1 et 2 avant tout code ; seuils chiffrés fournis par Recherche football.
- Raphaël constate : un match rejoué à l'identique en pastilles ; un lot de 1 000 matchs comparé aux cibles (buts, tirs, passes réussies) ; une liste d'absurdités à cocher sur dix matchs.
- Critère remplaçant la date : la convergence. Un cycle = défauts relevés, correction, lot relancé. Si le nombre de critères en échec ne baisse pas pendant trois cycles consécutifs (chiffre que je propose), le repli s'applique.

CE QUI ME FERAIT CHANGER D'AVIS : Raphaël ne parvient pas à lancer et lire seul le socle : alors A d'abord, terrain plus simple pour éprouver la chaîne.

CONFIANCE : moyenne

### Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- `chef-avocat-du-diable`, argument 3 : B ne confond pas les deux hypothèses. Le socle (commande, graine, rejeu, lot) est livré avant le moteur et éprouve seul la méthode « Claude code, Raphaël teste ».
- `chef-production` : trois tours fixes arrêtent un moteur qui progresse encore. La stagnation mesure mieux.
- `chef-operations` : vingt-deux agents rejoués en texte sont illisibles. Les pastilles sont livrables : un simple lecteur du journal.
- `chef-cmo`, `chef-moneymaker` : pastilles de diagnostic, aucune image montrable aux étapes 1 et 2.

CE QUE JE CONCÈDE :
- Avocat du diable : le risque loge aux étapes 4 et 5 ; sans gardien provisoire, les tirs ne se jugent pas.
- `chef-bon-sens`, `chef-recherche` : les buts sortent des critères ; une correction qui casse autant qu'elle répare compte comme stagnation.

POSITION FINALE : B maintenu, modifié par l'avocat du diable : la règle de stagnation vaut à chaque étape du moteur (hors doc, à valider par Raphaël).

VOTE : B. Seuils proposés, à valider.
- Avant tout code : plan technique, spécification, repères Recherche, liste d'au moins 8 tests décidables aux étapes 1 et 2. Moins de 8 : retour au board.
- Socle : Raphaël lance seul trois commandes (match, rejeu en pastilles, lot de 1 000 en tableau vert ou rouge). Échec : A.
- Arrêt : 3 cycles consécutifs sans test vert supplémentaire, repli. Réussite : tous verts, et bloc haut ou bas reconnu à l'aveugle 8 fois sur 10.
