# Vérification : le plan technique et la note de choix des technologies

Fiche de mission : `memoire/missions/2026-12-10-plan-technique.md`.
Livrables contrôlés : `technique/plan-technique.md` (version 0.2, 712 lignes) et `technique/decisions/2026-12-10-choix-des-technologies.md` (208 lignes).
Contrôle fait le 2026-12-10 par `qualite-verificateur`, sur le plan de `chef-bon-sens`.

## Les deux verdicts

Le CEO a demandé deux verdicts séparés, parce que le réseau de la session refuse une partie des sites.

| Sur quoi | VERDICT | En une phrase |
|---|---|---|
| **Le contenu des deux documents** (critères 2 à 7, cohérence interne, fidélité au doc et à la décision du board) | **À REPRENDRE**, en une passe courte | Les critères 2 à 7 sont remplis, mais le plan dit que le socle se code avant les repères et la liste des tests, ce qui contredit la décision enregistrée de Raphaël, sans le lui soumettre. Huit écarts mineurs s'y ajoutent. |
| **Les sources** (critère 1) | **NON VÉRIFIABLE** | Sur les huit liens retenus, deux se sont ouverts et confirment ce que la note en dit ; six sont inaccessibles (refus du réseau de la session). Aucun CONTREDIT. |

**Verdict d'ensemble : le livrable ne peut pas être ACCEPTÉ en l'état.** Rien de ce que j'ai pu lire sur le web ne contredit la note. Ce qui manque : la reprise d'un point de fond dans le plan, et la lecture des six liens que je n'ai pas pu ouvrir.

Rien n'a été corrigé par moi dans les livrables. Rien n'a été confirmé de mémoire.

---

## Ce que j'ai réellement fait

### Fichiers lus en entier

- `memoire/contexte-jeu.md`, `memoire/missions/2026-12-10-plan-technique.md`, `memoire/questions-tranchees.md`, `memoire/priorites.md`.
- `technique/plan-technique.md` (lignes 1 à 712) et `technique/decisions/2026-12-10-choix-des-technologies.md` (lignes 1 à 208). Les deux fichiers sont complets : ils se terminent par leur dernière section, sans « à compléter ».
- `conception/version-independant/07-le-moteur-de-match.md`, `28-technologies.md`, et `27-donnees-editeur-et-communaute.md` (le plan le cite six fois).
- `memoire/decisions/2026-12-10-que-construire-en-premier.md`, lignes 526 à 619 (la synthèse), plus des recherches de mots dans le reste pour contrôler quatre citations du board.
- Les skills `plan-technique`, `moteur-de-match`, `simulation-en-lot`, `mesure-de-performance`, `non-regression`, `construction-de-version`, `code-verifiable`, `guide-d-installation` (tous cités par le plan).
- `memoire/seances/2026-12-10-plan-technique/chef-cto.md` et `tech-architecte.md`, pour comparer ce que l'auteur annonce avec ce que j'ai trouvé.

### Commandes lancées dans le dépôt

- Existence des skills et des agents cités par les deux livrables : les 10 skills cités existent dans `.claude/skills/` ; les 17 agents cités existent dans `.claude/agents/`.
- Existence des dossiers : `jeu/` et `specs/` n'existent pas (normal : aucun code, aucun seuil écrit).
- Recherche de vrais noms (clubs, joueurs, compétitions, jeux concurrents) dans les deux livrables : aucun résultat.
- Recherche du mot « but » dans le plan : une seule occurrence, ligne 141 (« le point visé dans le but »). Aucune cible de buts.
- Contrôle d'un constat du plan (ligne 641) : dans ma session aussi, la commande `dotnet` est absente, et le système est `Ubuntu 24.04.5 LTS`, `x86_64`. Le constat est exact. Que ce système figure dans la liste officielle : non vérifiable (lien 5 ci-dessous).

### Commandes du plan

Aucune commande du plan n'a été lancée : aucun code n'existe. Elles ont été jugées écrites, comme la consigne le demande.

### Les huit liens, ouverts une fois chacun avec curl

Commande, la même pour chaque lien, avec l'adresse seule (aucun nom de projet ni de personne) :

```
curl -sS -L --max-time 40 -o <fichier> -w 'code=%{http_code} ...' <adresse>
```

| N° | Fait contrôlé (priorité) | Adresse | Code | Classement |
|---|---|---|---|---|
| 1 | .NET : prix et droit de vendre | `https://dotnet.microsoft.com/en-us/platform/free` | 200 | **CONFIRMÉ** |
| 2 | .NET : licence MIT | `https://github.com/dotnet/core/blob/main/license-information.md` | 403 | **INACCESSIBLE** |
| 3 | .NET 10 : version en cours | `https://dotnet.microsoft.com/en-us/download/dotnet/10.0` | 200 | **CONFIRMÉ** (pour la version ; voir le détail) |
| 4 | .NET : installation sur Mac | `https://learn.microsoft.com/en-us/dotnet/core/install/macos` | aucun (refus) | **INACCESSIBLE** |
| 5 | .NET 10 : systèmes pris en charge, dont macOS 15 | `https://github.com/dotnet/core/blob/main/release-notes/10.0/supported-os.md` | 403 | **INACCESSIBLE** |
| 6 | Godot : licence et droit de vendre | `https://godotengine.org/license/` | aucun (refus) | **INACCESSIBLE** |
| 7 | Godot : version en cours | `https://godotengine.org/download/archive/` | aucun (refus) | **INACCESSIBLE** |
| 8 | Rust : installation sur Mac | `https://rust-lang.org/tools/install/` | aucun (refus) | **INACCESSIBLE** |

**Détail des deux liens ouverts.**

- Lien 1. La page a pour titre « .NET is free, open source, with no licensing costs ». J'y ai trouvé, mot pour mot : « There are no licensing costs, including for commercial use. » C'est la citation de la note (ligne 45).
- Lien 3. J'y ai trouvé : « 10.0.16 », « Latest release date December 8, 2026 », « SDK 10.0.405 », et pour macOS deux installateurs, « Arm64 (Apple Silicon) | x64 (Intel) ». Cela confirme la version, la date et le numéro du kit (note, ligne 43), et les deux versions de l'installateur Mac (plan, ligne 499). Le caractère « support long » et la date de fin de support ne sont **pas** sur cette page-là : la note les attribue à deux liens à la fois, et ils sont sur l'autre (voir ci-dessous).

**Détail des six refus.** Erreurs recopiées telles quelles.

- Liens 4, 6, 7, 8 :

```
curl: (56) CONNECT tunnel failed, response 403
[agent-proxy] learn.microsoft.com:443 — connect_rejected, HTTP 403 (this session's network settings don't allow this host)
[agent-proxy] godotengine.org:443 — connect_rejected, HTTP 403 (this session's network settings don't allow this host) ×2
[agent-proxy] rust-lang.org:443 — connect_rejected, HTTP 403 (this session's network settings don't allow this host)
```

- Liens 2 et 5 : code 403, avec ce message à la place de la page : « GitHub access to this repository is not enabled for this session. » Je n'ai aucun outil pour demander cet accès.

Je n'ai rien contourné : pas de second essai, pas de copie, pas d'autre site. La notice du proxy (`/root/.ccr/README.md`, lignes 19 et 54 à 56) dit de rapporter ces refus sans réessayer.

### Deux liens en plus, sur le site déjà accessible

Le lien 3 ne suffisait pas à contrôler « support long, jusqu'au 14 novembre 2028 », que le plan reprend (ligne 33). J'ai donc ouvert les deux autres liens de la section 4 qui sont sur le même site, déjà autorisé. Ils ne font pas partie des huit.

| Fait contrôlé | Adresse | Code | Classement |
|---|---|---|---|
| .NET 10 et 11 : type de support, dernière version, fin de support | `https://dotnet.microsoft.com/en-us/download/dotnet` | 200 | **CONFIRMÉ** |
| Rythme et durée de support | `https://dotnet.microsoft.com/en-us/platform/support/policy` | 200 | **CONFIRMÉ** |

- Premier : « .NET 10.0, Long Term Support, 10.0.16, December 8, 2026, November 14, 2028 » ; « .NET 11.0, Standard Term Support, 11.0.1, December 8, 2026, November 14, 2028 ».
- Second : « Last updated: December 8, 2026 » ; « Major .NET versions are released annually in November » ; « LTS releases are releases in odd-numbered years » ; et mot pour mot « LTS releases get free support and patches for three years. »

Tout cela correspond aux lignes 43 et 44 de la note.

### Bilan des sources

- 4 liens ouverts sur 10 essayés, tous sur `dotnet.microsoft.com` : 4 CONFIRMÉ.
- 6 liens INACCESSIBLES, sur quatre sites : `github.com` (dépôt `dotnet/core`), `learn.microsoft.com`, `godotengine.org`, `rust-lang.org`.
- 0 CONTREDIT, 0 PASSAGE INTROUVABLE.
- La note contient 31 adresses différentes. Dix essayées ne prouvent rien sur les autres.
- **Rien n'est confirmé sur Godot ni sur Rust**, ni sur la licence MIT de .NET, ni sur la liste des macOS acceptés. Ce sont justement les faits de priorité « licence » et « droit de vendre » pour le moteur d'interface.

---

## Constats

### Contrôle 1 : les livrables existent

Conforme. Les deux fichiers sont au bon endroit, complets, sans blanc. Le plan suit le format du skill `plan-technique` : les huit sections du skill sont présentes (lignes 27, 45, 285, 339, 441, 454, 493, 630), avec cinq sections en plus (contrat, journal, réglages et seuils, coût, à valider).

### Contrôle 2 : la fiche de mission, critère par critère

| N° | Critère | Jugement | Où |
|---|---|---|---|
| 1 | Deux ou trois options comparées, recommandation, chaque fait vérifié avec lien et date, sinon « non vérifié » | **Forme : remplie**, avec deux manques mineurs (écart 7). **Exactitude des faits : NON VÉRIFIABLE** (6 liens sur 8 inaccessibles) | Note : trois options ligne 26 ; faits lignes 35 à 95 ; six critères lignes 97 à 108 ; recommandation ligne 138 ; « non vérifié » regroupés lignes 184 à 196 |
| 2 | Choix non arrêté, soumis à Raphaël en mots simples (ce qu'il installe, tape, voit) | **Rempli** | Note : ligne 3 (« PROPOSITION. Rien n'est tranché »), lignes 198 à 208. Plan : ligne 3 (« PROVISOIRE »), ligne 29, lignes 696 à 704 |
| 3 | Le socle est décrit : bibliothèque en ligne de commande, graine, rejeu à l'identique, journal, lot avec tableau vert ou rouge, pastilles jetables qui ne font que lire le journal | **Rempli** | Plan : modules lignes 49 à 72 ; journal lignes 215 à 268 ; hasard lignes 454 à 489 ; lot lignes 594 à 616 ; visionneuse lignes 34, 64, 253, 592 ; étapes S1 à S6 lignes 648 à 655 |
| 4 | Même interface pour les agents et le repli ; le plan dit si c'est tenable, et sinon pourquoi | **Rempli** : le plan répond, avec ses raisons. La réponse est « oui pour la porte, non pour tout ce qui passe par la porte » | Plan : lignes 165 à 193 |
| 5 | Les trois commandes de Raphaël sont écrites | **Rempli**, avec deux flous (écarts 4 et 5). Commandes marquées « NON TESTÉES » ligne 495 | Plan : lignes 522 à 532 ; maquettes lignes 569 à 616 |
| 6 | Où vivent les valeurs de réglage, les seuils, le compteur de cycles | **Rempli** | Plan : tableau lignes 393 à 403 ; seuils lignes 405 à 424 ; compteur lignes 426 à 437 |
| 7 | Aucun coût mensuel nouveau, ou chiffré | **Rempli sur le papier** : « zéro ». La gratuité est confirmée pour .NET (lien 1), non vérifiable pour Godot (lien 6) | Plan : lignes 684 à 692. Note : lignes 178 à 182 |

Sur le critère 4, à porter à Raphaël : la réponse du plan touche deux lignes de la synthèse du board. Le garde-fou « même interface, pour que la suite ne soit pas à réécrire » (décision, ligne 593) n'est tenu qu'en partie : en cas de repli, le plan annonce la visionneuse réécrite et les mesures tirées des positions perdues (plan, lignes 188 et 674). Et la condition de retour « le plan prouve qu'agents et repli partagent exactement la même interface » (décision, ligne 610) n'est pas remplie : le plan dit lui-même que ce n'est pas une preuve (ligne 192). Le plan le signale honnêtement (lignes 190 à 193). Ce n'est pas un défaut du livrable ; c'est une information que Raphaël doit avoir.

### Contrôle 3 : cohérence interne et calculs

Refaits et justes :

- Onze gestes dans la liste (lignes 140 à 150) : huit à l'étape 1, trois à l'étape 2, comme le dit la ligne 672.
- Exemple « 5 verts, puis 4, puis 5 » (ligne 703) : avec la règle proposée, cela fait bien deux cycles sans progrès.
- Maquette du lot (lignes 601 à 606) : VERT, ROUGE, VERT donne bien « 2 verts sur 3. 1 rouge ».
- Treize modules dans le tableau (lignes 53 à 65), treize dossiers dans `src/` (lignes 297 à 310).
- Les trois reprises demandées par le CTO sont faites : A (lignes 71, 72, 674), B (lignes 481 à 489, 641, 652 ; note ligne 190), C (lignes 473, 503, 542 à 563).

Les écarts sont listés dans « À reprendre ».

### Contrôle 3 bis : les citations du doc, des skills et du board

Une trentaine de renvois contrôlés, un par un, contre le texte cité. Tous sont exacts sauf trois. Parmi les exacts :

- chapitre 7 : terrain de 105 sur 68 et dix décisions par seconde (plan, lignes 240 et 241) ; le repli « lit les mêmes réglages tactiques » (ligne 171) ; cadrer, tacler, presser, couper rangés parmi les choix du défenseur (ligne 152) ; la table calibrée sur le moteur complet (ligne 79) ; l'ordre des étapes 1, 2, 3, 4, 6 (lignes 161, 163, 657, 670) ;
- chapitre 27 : export des positions en tableur, export et import des tactiques, graine de monde échangée (lignes 179, 222, 378, 482) ;
- chapitre 28 : « fichiers ou base embarquée », sauvegarde compressée, « un moteur de jeu généraliste, utilisé pour ses outils d'interface » (plan, lignes 449 et 450 ; note, ligne 18) ;
- skills : la liste d'actions confiée au plan, les champs de tout événement, le fichier des seuils, la sauvegarde témoin, « une optimisation ne change pas le résultat d'une graine », `technique/performance.md`, « copie le message et donne-le au CEO » ;
- board : la règle des trois cycles à chaque étape (ligne 428), la correction qui casse autant qu'elle répare (ligne 435), le coût de chaque cycle noté (ligne 432), la formule du Head of Common Sense « sans battre le record de tests verts » (ligne 703 ; décision, ligne 350), le risque nommé par le Directeur artistique (note, ligne 124 ; décision, ligne 168).

Trois sont inexacts : écarts 2, 8 et 9.

### Contrôle 4 : les règles fixes

Conforme.

- Aucun vrai nom de club, de joueur ou de compétition. Les seuls noms propres sont ceux d'outils.
- Le match produit le résultat : « une action est une tentative, jamais un résultat » (ligne 156) ; aucune statistique écrite par le moteur (ligne 256).
- La simulation ne dépend jamais de l'affichage (lignes 47 et 69).
- Rien du hors-périmètre. Aucune mission Art ; la visionneuse est « sans soin graphique » (ligne 592).
- Buts exclus des cibles : aucune cible de buts dans le plan.
- La durée n'est pas un critère : aucune option n'est écartée pour une raison de durée.

### Le relevé demandé : règles du moteur et seuils fixés

La fiche met hors mission les règles du moteur et les seuils chiffrés. Voici tout ce que j'ai relevé qui s'en approche.

**Seuils.** Aucun seuil de football n'est fixé. Le plan le dit (lignes 7, 369, 424) et je le constate. Un seul chiffre attendu est écrit : les « anomalies techniques » doivent « rester à zéro » (lignes 160 et 604). C'est un contrôle technique, pas un seuil de jeu, mais il contredit une autre phrase du plan (écart 3).

**Choix qui touchent au comportement du moteur.** Aucun n'est chiffré. Le skill `moteur-de-match` confie la liste d'actions au plan : ils sont donc dans son rôle. Mais le plan affirme « aucune règle du moteur » (ligne 7), et sa réserve « À CONFIRMER PAR LA SPÉCIFICATION » (ligne 163) ne couvre que le détail des gestes et la colonne « Étape ». Ceux-ci n'y sont pas :

| Ligne | Ce que le plan décide |
|---|---|
| 140 | Une passe « dans la course » est une passe dont le point visé est devant le partenaire |
| 146 | Un seul geste, `CONTROLER`, sert pour recevoir une passe et pour intercepter |
| 152 | Cadrer, presser et couper une ligne de passe sont des déplacements, pas des gestes |
| 158 | Les vingt-deux joueurs décident sur la même photo de l'instant |
| 159 | Un joueur qui ne tente rien ne fait rien |
| 253 | Les positions entre deux pas sont dessinées par la visionneuse (le doc dit que les déplacements sont « calculés plus finement pour l'affichage ») |
| 659 | Le gardien provisoire est un joueur comme les autres, avec un geste réservé |

Mon jugement : ce ne sont pas des violations, mais ils doivent tous passer sous la réserve « à confirmer par la spécification » (écart 2).

### Contrôle 5 : Raphaël peut-il vérifier ?

Conforme pour un document. J'ai suivi la partie « comment vérifier » du rapport de l'auteur : les sept critères se trouvent bien aux endroits annoncés. Les sections « À VALIDER PAR RAPHAËL » (plan, lignes 696 à 704 ; note, lignes 198 à 208) se lisent sans savoir coder.

---

## À reprendre

Tous les points concernent l'auteur, `tech-architecte`. Le premier est le seul qui justifie le verdict ; les autres se règlent dans la même passe.

### Écart 1 (principal) : le plan avance le socle avant deux préalables décidés par Raphaël

- **Où.** `technique/plan-technique.md`, ligne 642 (« Pour les étapes 1 et 2 seulement : les repères, la liste des tests, les seuils, la spécification ») et ligne 646 (« Le socle n'attend ni les repères, ni les seuils, ni la spécification du moteur »).
- **Ce qui ne va pas.** La décision enregistrée dit l'inverse pour les repères et la liste des tests : « en série : préalables (plan technique, repères, liste des tests, guide), socle, puis étapes 1 et 2 » (`memoire/questions-tranchees.md`, ligne du 2026-12-10). La synthèse du board aussi : « Avant tout code : le plan technique, une fiche de repères de la Recherche football, et la liste des tests décidables aux étapes 1 et 2 » (décision, ligne 564), et « Rien ne se code avant » (ligne 591). Le plan écrit pourtant « Ce plan ne rouvre aucune décision » (ligne 190), et ce point ne figure pas dans « À VALIDER PAR RAPHAËL ».
- **Pourquoi c'est important.** Le plan est le document que tout développeur lit avant de coder. Tel qu'il est écrit, un développeur commencerait le socle avant que la liste des tests existe. Or le board a prévu qu'une liste de moins de cinq tests renvoie au board (décision, ligne 592) : on aurait codé avant de savoir si le prototype est jugeable.
- **Ce qui est attendu.** Soit aligner les lignes 642 et 646 sur la décision. Soit garder la proposition (elle a un argument : le socle ne contient pas de football), mais l'écrire comme une proposition et l'ajouter à « À VALIDER PAR RAPHAËL ».
- **Nuance.** Pour la spécification, `memoire/priorites.md` la place déjà après le socle, alors que le garde-fou de la ligne 591 la place avant tout code. Cette différence-là n'est pas du fait du plan : elle est à trancher par le CEO.

### Écarts mineurs

2. **Plan, lignes 136 et 163.** « Elle reprend les mots du doc (chapitre 7, Décision du porteur et Duels et défense) » et « Les types de gestes viennent du doc ». Inexact pour deux gestes sur onze : `CONTROLER` et `ARRETER` ne figurent dans aucune de ces deux sections du doc. Attendu : le dire, et étendre la réserve de la ligne 163 aux sept choix du relevé ci-dessus.
3. **Plan, lignes 160 et 604 contre ligne 424.** Le plan fixe une ligne du tableau (« anomalies techniques », attendu 0) et écrit plus loin qu'il ne fixe « aucune ligne ». Attendu : dire où vit cette ligne (dans l'outil, ou dans le fichier des seuils) et accorder les deux phrases.
4. **Plan, ligne 379 contre ligne 597.** Un scénario fixe « sur quelles graines », mais la commande `lot` les numérote de 1 à 1000. L'auteur l'a vu dans son rapport de reprise et l'a laissé. Attendu : une seule règle écrite.
5. **Plan, lignes 268, 562 et 587.** La simulation en lot n'écrit pas les journaux, et `sorties/` peut être vidé (ligne 333). Le plan ne dit pas ce qu'affiche `rejouer` quand aucun journal n'est enregistré pour la graine : la maquette ne montre que « Identique au journal enregistré : OUI ». C'est pourtant le cas normal quand Raphaël veut revoir un match d'un lot. Attendu : la maquette de ce cas.
6. **Plan, ligne 69 contre ligne 203.** « Aucun moteur de match ne lit de fichier », puis le moteur factice « lit un petit fichier de réglages à lui ». Attendu : une formulation qui ne se contredit pas (c'est le module Données qui lit).
7. **Note, section 4 et section 5.** Trois manques par rapport au critère 1 :
   - les systèmes pris en charge par Node.js ne sont ni donnés ni marqués « non vérifié » (lignes 69 à 76) ; la ligne 107 ne s'appuie que sur Electron ;
   - ligne 104, l'option C est décrite comme « un seul installateur, ensuite une commande », sans dire comment TypeScript lui-même s'installe ;
   - ligne 108, « éditeur et fondation derrière (faits) » : aucune ligne de la section 4 ne parle d'une fondation.
8. **Plan, ligne 592.** « Comme le board l'a demandé » : la distinction par la forme et la couleur est une condition du Directeur artistique (décision, lignes 170 et 402), pas une ligne de la synthèse. Attendu : l'attribuer correctement.
9. **Plan, ligne 383.** « Pays, listes de noms, règles des compétitions, textes (doc, chapitre 27) ». Le doc dit « pays, listes de noms, clubs, compétitions et textes ». Attendu : la liste du doc.

### Pour lever le NON VÉRIFIABLE des sources

Ce point ne dépend pas de l'auteur. Deux façons :

- autoriser, pour une session de la Qualité, les quatre sites refusés (`github.com` pour le dépôt `dotnet/core`, `learn.microsoft.com`, `godotengine.org`, `rust-lang.org`), puis relancer ce contrôle ;
- ou que Raphaël ouvre lui-même les six liens dans son navigateur (voir ci-dessous).

---

## Signalé sans y toucher (hors de ma spécialité)

- **Note, ligne 159.** En cas de passage à Rust après l'étape 1, « seul le code du moteur est à réécrire ». Les modules Noyau, Données, Mesures, Lot et Commande seraient eux aussi en C#. Soit ils sont réécrits, soit il faut un pont entre deux langages, c'est-à-dire le genre de maillon que la note reproche à l'option B. À regarder par le CTO.
- **Plan, lignes 228 et 253.** Le plan ne dit pas si la physique est calculée plus finement que les dix pas par seconde. Le doc dit « leurs déplacements sont calculés plus finement pour l'affichage ». À confirmer par la Conception et le CTO.
- **Plan, lignes 245 et 471.** L'en-tête du journal porte l'empreinte des réglages, des équipes et des tactiques, pas celle des conditions (pelouse, météo, arbitre). Sans effet aux étapes 1 et 2, où elles sont neutres ; à prévoir ensuite pour le rejeu à l'identique.
- **Fin de support de .NET 10 : le 14 novembre 2028** (confirmé). C'est dans moins de deux ans, et la durée du projet n'est pas bornée. Un changement de version aura donc lieu en cours de route. Le plan le prévoit par une note de décision (ligne 41), mais ce fait ne figure pas dans « ce qui ferait changer la recommandation ».
- **Deux listes de macOS différentes** dans la note (lignes 47 et 48 : 27, 26, 15 d'un côté ; 26, 15, 14 de l'autre). L'auteur le signale. Je n'ai pu ouvrir aucune des deux pages. La question posée à Raphaël sur son Mac (plan, ligne 704) reste donc sans réponse sûre tant que le lien 5 n'est pas lu.

---

## Comment vérifier ce rapport, sans lire de code

1. **L'écart principal.** Ouvrir `memoire/questions-tranchees.md` et lire la deuxième ligne du tableau : « préalables (plan technique, repères, liste des tests, guide), socle ». Puis ouvrir `technique/plan-technique.md` à la ligne 646 : « Le socle n'attend ni les repères, ni les seuils, ni la spécification du moteur ». Les deux phrases ne disent pas la même chose.
2. **Les deux liens confirmés.** Ouvrir dans un navigateur `https://dotnet.microsoft.com/en-us/platform/free` et y chercher « including for commercial use ». Ouvrir `https://dotnet.microsoft.com/en-us/download/dotnet` et y lire la ligne « .NET 10.0 » : « Long Term Support », « 10.0.16 », « November 14, 2028 ».
3. **Les six liens que je n'ai pas pu ouvrir.** Les ouvrir dans un navigateur et y chercher :

| Lien | Ce qu'on doit y trouver, d'après la note et le plan |
|---|---|
| `https://godotengine.org/license/` | « permissive MIT license » et « sole copyright owner(s) » |
| `https://godotengine.org/download/archive/` | la version stable « 4.7.2 » en tête, datée du 18 août 2026 |
| `https://github.com/dotnet/core/blob/main/license-information.md` | « MIT » pour le code source |
| `https://github.com/dotnet/core/blob/main/release-notes/10.0/supported-os.md` | macOS 27, 26 et 15 ; Ubuntu 24.04 |
| `https://learn.microsoft.com/en-us/dotnet/core/install/macos` | « the typical way to install .NET » à propos de l'installateur |
| `https://rust-lang.org/tools/install/` | une ligne qui commence par `curl --proto '=https'` |

Si l'un de ces passages manque ou dit autre chose, le livrable repart chez son auteur.

## Ce que ce rapport ne couvre pas

- Les 21 autres adresses de la note : non essayées.
- Les faits que la note marque elle-même « non vérifié » (section 12) : ils le restent.
- La justesse technique des choix (langage, format du journal, règles du hasard) : c'est le rôle du CTO, qui a relu.
- Le dossier `recherche/` : non touché, une autre instance le vérifie.
- Mémoire utilisateur : non consultée. Aucun fait de ce rapport n'en vient.
