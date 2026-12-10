# Équipe Qualité

Dirigée par `chef-bon-sens`. Tout ce que ses agents ont dit, mot pour mot, séance après séance. Ce fichier est fabriqué à partir de `memoire/seances/` : on ne le modifie pas à la main.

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
