# Vérification : les repères du football réel pour les étapes 1 et 2 du moteur

Fiche de mission : `memoire/missions/2026-12-10-reperes-moteur-etapes-1-2.md`
Livrables : `recherche/statistiques/01-reperes-moteur-etapes-1-2.md` (366 lignes) et `recherche/tactique/01-effets-tactiques-etapes-1-2.md` (225 lignes)
Vérifié le 2026-12-10 par `qualite-verificateur`.

VERDICT : NON VÉRIFIABLE

Raison : aucun des huit liens retenus n'a pu être ouvert. Le réseau de cette session refuse tous les sites des sources (erreur 403 du proxy, recopiée plus bas). Je n'ai rien contourné et rien confirmé de mémoire. Le critère des sources (critère 2) est donc NON VÉRIFIABLE, et le livrable ne peut pas être ACCEPTÉ.

Indépendamment des liens, **dix points sont à reprendre par les auteurs** (section « À reprendre »), et **un point remet en cause le compte des cinq indicateurs** (constat 1). Rouvrir le web ne suffira donc pas à faire passer le livrable tel quel.

Aucun CONTREDIT : aucune page n'ayant été lue, aucun chiffre n'a pu être contredit ni confirmé.

## Ce que j'ai réellement fait

### Fichiers ouverts et lus en entier

- `memoire/contexte-jeu.md`
- `memoire/missions/2026-12-10-reperes-moteur-etapes-1-2.md` (la fiche, 39 lignes)
- `.claude/skills/fiche-de-recherche/SKILL.md`
- `conception/version-independant/07-le-moteur-de-match.md`
- `recherche/statistiques/01-reperes-moteur-etapes-1-2.md` : présent, 366 lignes, 51 350 octets, terminé (la dernière ligne est la fin de la section 6), aucune mention « à compléter » laissée en blanc
- `recherche/tactique/01-effets-tactiques-etapes-1-2.md` : présent, 225 lignes, terminé
- Les rapports des deux auteurs et le plan de leur chef, dans `memoire/seances/2026-12-10-reperes-moteur/`, pour comparer ce qu'ils annoncent avec ce que les fiches contiennent
- Dans `memoire/decisions/2026-12-10-que-construire-en-premier.md`, les seules lignes sur les indicateurs et le gardien provisoire (recherche par mot)

Le premier livrable existe et est achevé : la condition d'arrêt de mon chef ne s'applique pas.

Une recherche du mot « gardien provisoire » dans tout le dépôt a affiché trois lignes de `technique/plan-technique.md`. Je ne les ai ni vérifiées ni utilisées : `technique/` est contrôlé par une autre instance.

### Les liens : choix fait avant tout essai

Priorité aux chiffres candidats à seuil, c'est-à-dire ceux des cinq indicateurs « établis » et de leurs deux fournisseurs indépendants.

| Réf. | Site | Ce que je devais y chercher |
|---|---|---|
| R2 (stats) | premierleague.com | 881,7 à 945,2 passes par match ; 893,5 en 2024/25 ; 78,8 % à 83,7 % de passes réussies |
| R19 (stats) | link.springer.com | 918 matchs, 840 386 passes, 915 passes et 23 tirs par match, 85,2 % |
| R20, page possession (stats) | bundesliga.com | 18 clubs, de 43 % à 59 % |
| R21 (stats) | pmc.ncbi.nlm.nih.gov | 369 ± 94 passes, 78,9 ± 5,8 %, 12,5 ± 4,9 tirs, 4,8 tirs cadrés ; et le titre, les auteurs, la date, absents de la fiche |
| R23 (stats) | pmc.ncbi.nlm.nih.gov | 14,4 / 13,6 / 11,9 tirs ; 46,2 % / 37,5 % / 37,6 % ; écart-type de possession de 7,9 à 8,4 |
| S7 (tactique, = R9) | theanalyst.com | 5,1 passes par séquence, 1,4 et 2,1 m/s, 46,2 m et 39,6 m, possession 39,6 % |
| S8 (tactique, = R4) | theanalyst.com | 19,4 % puis 10,5 % de passes longues ; 6,0 % à 16,3 % selon l'équipe |
| S1 (tactique) | fifatrainingcentre.com | 22,5 m sur 39,6 m ; 29,1 m ; 9 % à 38 % |

### Les commandes lancées et ce qu'elles ont affiché

Adresse seule, sans nom de projet ni de personne, une seule tentative par site.

Première commande :

```
curl -sS -L -o test.html -w "code=%{http_code} taille=%{size_download} url_finale=%{url_effective}\n" --max-time 60 "https://pmc.ncbi.nlm.nih.gov/articles/PMC3761743"
```

Résultat :

```
curl: (56) CONNECT tunnel failed, response 403
code=000 taille=0 url_finale=https://pmc.ncbi.nlm.nih.gov/articles/PMC3761743
[agent-proxy] - pmc.ncbi.nlm.nih.gov:443 — connect_rejected, HTTP 403 (this session's network settings don't allow this host)
```

Même commande (seule l'adresse change) pour R2, R19, R20, S7 et S1. Résultat identique pour les cinq :

```
curl: (56) CONNECT tunnel failed, response 403
code=000 taille=0
[agent-proxy] - www.premierleague.com:443 — connect_rejected, HTTP 403 (this session's network settings don't allow this host)
[agent-proxy] - link.springer.com:443 — connect_rejected, HTTP 403 (this session's network settings don't allow this host)
[agent-proxy] - www.bundesliga.com:443 — connect_rejected, HTTP 403 (this session's network settings don't allow this host)
[agent-proxy] - theanalyst.com:443 — connect_rejected, HTTP 403 (this session's network settings don't allow this host)
[agent-proxy] - www.fifatrainingcentre.com:443 — connect_rejected, HTTP 403 (this session's network settings don't allow this host)
```

La notice du proxy (`/root/.ccr/README.md`) dit : ne pas réessayer un refus 403, ne pas le contourner, le signaler. Je n'ai donc pas relancé R21 (même site que R23, déjà refusé) ni S8 (même site que S7, déjà refusé).

| Réf. | Code de réponse | Classement |
|---|---|---|
| R23 | aucun (refus 403 du proxy avant d'atteindre le site) | INACCESSIBLE |
| R21 | non tenté : même site que R23 | INACCESSIBLE |
| R2 | aucun (refus 403 du proxy) | INACCESSIBLE |
| R19 | aucun (refus 403 du proxy) | INACCESSIBLE |
| R20 | aucun (refus 403 du proxy) | INACCESSIBLE |
| S7 | aucun (refus 403 du proxy) | INACCESSIBLE |
| S8 | non tenté : même site que S7 | INACCESSIBLE |
| S1 | aucun (refus 403 du proxy) | INACCESSIBLE |

Bilan : 0 CONFIRMÉ, 0 CONTREDIT, 0 PASSAGE INTROUVABLE, 8 INACCESSIBLE. Le refus vient du réseau de cette session, pas des sites : il ne dit rien sur la validité des liens.

### Ce que j'ai refait sans le web

- **Les « calculs de la fiche »** de la fiche statistiques, à la calculette. Tombent juste : 1 682 × 0,50 = 841 ; (9 328 − 8 909) / 9 328 = 4,5 % ; 23 / 915 = 2,5 % ; 12,5 / 369 = 3,4 % ; 4,8 / 12,5 = 38 % ; 0,30 / 0,92 et 0,38 / 1,19 = 32 à 33 % ; 404 / 34 et 455 / 34 = 11,9 et 13,4 ; 57 810 / 306 = 189 ; 11 443 / 306 = 37 ; 11 443 / 57 810 = 20 % ; 1 682 × 0,28 / 2 = 235 ; 5 711 / 306 = 19 ; 100 − 31,7 = 68,3 ; tirs par minute de jeu effectif 0,46 à 0,47 ; 840 386 / 918 = 915 ; 748 / 893,5 = 83,7 %.
- **Trois calculs ne tombent pas juste ou ne sont pas refaisables** (détail au constat 3).
- **Les comptes** : 38 références R, 26 références S, 44 liens dans la fiche statistiques, 26 dans la fiche tactique, 6 liens communs aux deux fiches. Tableau de la section 2 : 17 lignes. Fiche tactique : 13 effets retenus, 14 effets écartés, quatre lignes Réglage, Mesure, Sens, Source pour chacun des 13 effets.
- **Les étapes « comment vérifier » des deux auteurs** : suivies, sauf celles qui demandent de cliquer un lien.
- **Les vrais noms** : recherche par mot dans la section 5 de la fiche statistiques (lignes 311 à 349) et dans la section « Ce que ça implique pour le jeu » de la fiche tactique (lignes 202 à 212). Aucun nom de club, de joueur, de compétition ni de fournisseur.

## Constats

### Contrôle 1. Il existe : conforme

Les deux fichiers sont là, au bon endroit (`recherche/<domaine>/NN-sujet.md`), complets, au format du skill : question en titre, RÉPONSE COURTE, ÉTABLI LE, Les faits, Ce qui varie, Ce que ça implique pour le jeu, Ce qu'on n'a pas pu établir.

### Contrôle 2. Il est complet : critère par critère

**Critère 1 (au moins cinq indicateurs mesurables aux étapes 1 et 2, hors buts) : REMPLI À LA LETTRE, SANS MARGE, ET FRAGILE SUR UN INDICATEUR.**

La fiche en compte cinq (lignes 221 à 241). Mon compte, sans buts, sans gardien et sans coups de pied arrêtés :

| Indicateur | Mesurable sans but, gardien ni coup de pied arrêté ? | Réserve |
|---|---|---|
| Volume de passes | Oui | Les chiffres réels incluent les remises en jeu (ligne 317) |
| Taux de passes réussies | Oui | Un seul fournisseur le publie en jeu ouvert (ligne 357) |
| Volume de tirs | Oui | Le repère est « trop haut d'une quantité inconnue » sans coups de pied arrêtés (ligne 356) |
| Dispersion de la possession | Oui | À l'échelle d'un match. À l'échelle d'une saison, il faut des équipes de forces inégales |
| Part de tirs cadrés | **Incertain** | La définition réelle parle d'arrêt (ligne 134 : « tir qui a exigé un arrêt ou qui serait entré »). La fiche écrit elle-même que l'indicateur « dépend du gardien provisoire » (ligne 329). Sans gardien, un tir cadré non contré est un but. |

Résultat : **quatre indicateurs sans réserve, un cinquième qui touche au gardien selon les mots de la fiche.** Si les tirs cadrés ne comptent pas, le compte tombe à quatre, et la fiche de mission dit : « si moins de cinq indicateurs sont mesurables à ces étapes, on revient au board ». La fiche statistiques ne signale pas ce risque dans son compte (ligne 241). Je ne tranche pas : voir « À valider par Raphaël ».

Deux autres limites, que la fiche dit elle-même : le compte suppose qu'un indicateur « à vérifier » ne compte pas (ligne 241, hypothèse à valider) ; aucun des cinq ne décrit l'étape 2 (ligne 245).

Pistes du board : la fiche dit lesquelles tiennent (ligne 243). Conforme.

**Critère 2 (fourchette, cadre, lien, date, deux sources indépendantes, sinon « à vérifier ») : NON VÉRIFIABLE pour les sources ; NON REMPLI sur quatre points lisibles sans le web.**

| Indicateur | Fourchette | Cadre | Lien | Date | Deux fournisseurs indépendants (sur le papier) |
|---|---|---|---|---|---|
| 1. Volume de passes | Oui (l. 89) | Oui | Oui | R21 sans date | Oui pour le total par match (R2, R19). **Non pour le taux par minute** (voir a) |
| 2. Taux de passes réussies | Oui (l. 108) | Oui | Oui | R21 sans date | Oui pour la moyenne. **Non pour l'écart entre équipes** (voir b) |
| 3. Volume de tirs | Oui (l. 129) | Oui | Oui | R21 sans date | Oui (R19, R21, R23, plus Opta) |
| 4. Part de tirs cadrés | Oui (l. 140) | Oui | Oui | R21 sans date | Oui (R21 et R22, R23) |
| 5. Dispersion de la possession | Oui (l. 156) | Oui | Oui | Oui | Sur un match : oui (R22, R23). Sur une saison : **indépendance non démontrée** (voir c) |

Écarts lisibles dans la fiche :

- **a. Le taux de passes par minute de jeu effectif, « 15,5 à 18 » (lignes 89 et 326).** La borne basse vient d'un calcul sur un seul fournisseur (15,7 à 16,6, ligne 87). La borne haute vient d'un seul maximum, d'un autre fournisseur, pour une autre mesure (« par minute de possession », 2015 à 2017, ligne 88), dont les tableaux par championnat sont dans des images non lues (ligne 363). Or c'est la forme que la fiche recommande pour comparer (ligne 317). Ce chiffre candidat à seuil n'a pas deux sources indépendantes de la même mesure et n'est pas marqué « à vérifier ».
- **b. « 74 à 90 % d'une équipe à l'autre dans un grand championnat » (lignes 108 et 325).** Une seule source (R20, ligne 102), dont la fiche dit qu'elle n'a ni définition ni fournisseur nommé (lignes 45 et 364). Non marqué « à vérifier ».
- **c. R20 est compté comme indépendant d'Opta (ligne 18), mais le fournisseur n'est pas nommé sur ses pages (ligne 45).** Pour la possession sur une saison, R20 est la seconde source (lignes 150 et 157).
- **d. Dates manquantes.** R21 n'a ni titre, ni auteurs, ni date (ligne 46, « à relever ») alors qu'il porte des chiffres de quatre des cinq indicateurs établis (lignes 82, 98, 119, 136) et des fautes (ligne 164). Sont aussi sans date : R11 (ligne 36, qui porte le 4,5 % repris dans le repère de la ligne 327), R25, R36, R38 et la seconde page de R29. R27 et R28 ont une date déduite de l'adresse.

Et ce que personne n'a pu vérifier : la fiche dit qu'aucune page n'a été lue à l'œil, qu'un outil les a rendues, « parfois depuis une copie enregistrée », et que « chaque chiffre est à relire à la source avant de devenir un seuil » (lignes 19 et 365). Cette relecture était l'objet de mon contrôle des liens. Elle n'a pas eu lieu.

Les indicateurs non établis sont bien marqués « à vérifier » ou « inconnu » (lignes 170 à 217). Conforme.

**Critère 3 (ce qui varie) : REMPLI** (lignes 247 à 267 : niveau, époque, fournisseur, match, résultat). Chiffres non vérifiés à la source. Une affirmation sans source dans la fiche : « la possession se calcule en temps ou en passes » (ligne 263), alors que les définitions citées ligne 147 sont toutes en temps.

**Critère 4 (effets tactiques, sens, « sens seulement ») : REMPLI** (lignes 269 à 309 et fiche tactique). Treize effets, dix à sens sourcé, trois « sens seulement », quatorze écartés avec leur étape : les comptes tombent juste dans les deux fiches. L'exemple de la fiche de mission (bloc bas et qualité des tirs concédés) est traité (C3). Sources non vérifiées.

**Critère 5 (section « Ce que ça implique pour le jeu », un repère par indicateur) : REMPLI, avec deux écarts à la contrainte « un repère est une fourchette, pas un point »** (lignes 311 à 349 ; écarts au constat 4).

**Critère 6 (section « Ce qu'on n'a pas pu établir ») : REMPLI** (lignes 351 à 366). Section franche : pages non ouvertes, tableaux en image, sources incomplètes, lecture par outil.

### Contrôle 3. Il marche : les calculs

Seize calculs refaits tombent juste (liste plus haut). Trois écarts :

- **Calcul non refaisable.** « 15,7 à 16,6 passes par minute » (ligne 87) et « 2,8 à 2,9 tirs pour 100 passes en Premier League » (ligne 127) divisent des passes par saison que la fiche ne donne pas pour 2021/22, 2022/23 et 2023/24. Seule 2024/25 se refait : 893,5 / 56 min 59 s = 15,7. Les autres valeurs sont plausibles par recoupement, pas démontrées.
- **Deux chiffres d'une même source ne s'accordent pas.** Ligne 69 : 54 min 49 s serait 55,7 % du match en 2022-23, ce qui suppose un match de 98 min 25 s ; la même ligne dit qu'un match dure de 99 min 44 s à 101 min 36 s (soit 54,0 à 55,0 %).
- **Une somme qui ne fait pas 100.** Ligne 154 : 56,5 % pour une équipe et 44,0 % pour l'autre, total 100,5 %.

Petite incohérence aussi ligne 203 : 18,4 + 9,0 = 27,4 tirs par match en 2023-24, alors que la ligne 115 donne 27,2 pour la même saison.

### Contrôle 4. Les règles fixes et les contraintes de la mission

- **Monde fictif, aucun vrai nom dans le jeu : conforme.** Les vrais noms sont dans les faits et les sources, pas dans les sections destinées au jeu.
- **Hors mission, « fixer les seuils du jeu » : aucun seuil n'est formellement fixé.** La fiche le dit trois fois (lignes 11, 313, 347). Trois formulations fonctionnent pourtant comme des seuils ou des règles de test :
  - ligne 325 : « Un taux sous 77 % serait un signal » ;
  - ligne 331 : « au-delà de 65 %, seulement avec un net écart de niveau » et « Un réglage seul ne devrait pas dépasser cet écart » ;
  - ligne 291 : « Cet écart est un plafond : un seul réglage, à joueurs égaux, ne devrait pas déplacer une mesure davantage ». C'est un raisonnement de l'auteur, sans source, présenté comme une règle.
- **« Pas de chiffre de mémoire » : un chiffre sans source.** Le « 65 % » de la ligne 331 n'apparaît dans aucun fait de la fiche (les faits donnent 59, 60,6, 68,1 et 70,8 %).
- **« Un repère est une fourchette, pas un point » : deux écarts.** Ligne 328 : « environ 5 tirs » ; ligne 330 : « environ 8 points ; partage typique 56 contre 44 ». Les fourchettes existent pourtant dans les faits (4,7 à 5,4, ligne 121 ; 7,9 à 8,4, ligne 153).
- **« Dis quand les sources se contredisent » : fait, mais sans conséquence tirée.** La fiche signale qu'une étude donne 72,1 % et 76,9 % de passes réussies en première division (ligne 107), puis place quand même le plancher à 77 % (ligne 108) et en fait un signal (ligne 325).
- **« Aucune donnée personnelle dans une recherche web » : NON VÉRIFIABLE.** Les deux auteurs l'affirment dans leur rapport ; je n'ai aucune trace de leurs requêtes.
- **Fiche tactique, consigne de son chef « ni tests, ni seuils, ni fourchettes » : conforme.** Les mots « seuil » et « fourchette » n'y figurent que pour dire qu'elle n'en propose pas (lignes 9, 25, 224).

### Contradictions entre les deux fichiers

1. **Qui établit les tests et les seuils.** Fiche tactique, ligne 9 : « ni test, ni seuil, ni fourchette pour le jeu : `recherche-statistiques` les établit ». Fiche statistiques, ligne 11 : « Cette fiche ne fixe aucun seuil du jeu […]. Elle n'écrit pas la liste des tests ». La fiche de mission donne raison à la seconde : les seuils sont à l'Équilibreur, les tests à la Conception.
2. **Le taux de réussite des passes longues (tableau FBref, S24).** Fiche tactique : S24 est rangé dans « les sources lues » (ligne 52), ses chiffres sont cités (39,7 à 69,2 % contre 78,5 à 94,0 %, ligne 142), avec l'aveu qu'il a été « lu sur une adresse miroir » (ligne 222). Fiche statistiques : le site « a refusé l'accès » (ligne 177), ce taux « n'a été lu nulle part » (ligne 354) et il est classé « inconnu » (ligne 216). Or l'effet C6, que la fiche tactique range parmi ses « candidats les plus solides » (ligne 208), s'appuie en partie sur ce tableau. À l'intérieur même de la fiche statistiques, la ligne 174 cite pourtant un taux de 52 % pour des passes hautes de plus de 30 mètres.
3. **La plus faible possession de Premier League 2024-25.** 39,6 % dans la fiche tactique (lignes 112 et 142, source S7 du 15 avril 2025) ; 39,7 % dans la fiche statistiques (lignes 149 et 301, source R10 du 7 mars 2025). Les deux dates peuvent l'expliquer ; aucune fiche ne le dit.
4. **Le point de départ des séquences.** Fiche tactique, ligne 105 : 46,2 m pour l'équipe la plus haute, 39,6 m pour « une des plus basses ». Fiche statistiques, lignes 208 et 300 : de 39,3 à 46,2 m. Compatible, mais « 39,6 » figure dans la fiche tactique à la fois comme des mètres et comme un pourcentage de possession : à relire à la source (S7 et R9 sont la même page).
5. **La mesure de l'effet C2.** Fiche tactique : la part du jeu adverse dans le camp de l'équipe qui défend (lignes 64 et 110). Fiche statistiques, ligne 301 : la possession moyenne. Ce n'est pas la même mesure.

Ce qui concorde : les six sources communes ont les mêmes dates dans les deux fiches, et leurs chiffres communs sont identiques (19,4 % et 10,5 % ; 6,0 à 16,3 % ; 99,7 contre 93,4 ; 82,6 % ; 918 matchs, 840 386 passes, 3,12 % ; 5,1 passes par séquence, 1,4 et 2,1 m/s).

### Contrôle 5. Raphaël peut le vérifier

Les deux auteurs donnent une marche à suivre sans code. Je l'ai suivie :

- Fiche statistiques, étapes 1, 2, 4, 5 et 6 : ce qu'on voit est bien ce qui est annoncé (tableau de 17 lignes et phrase « Compte : cinq indicateurs… » ; 57 810 / 306 = 189 ; 23 / 915 = 2,5 % ; aucun nom en section 5 ; pages non ouvertes listées ligne 362).
- Fiche tactique, étapes 1, 2, 3 et 5 : 13 lignes, quatre rubriques par effet, 14 effets écartés avec une étape de 3 à 7, mots « seuil » et « fourchette » aux seules lignes 9, 25 et 224.
- Étape 3 de la fiche statistiques et étape 4 de la fiche tactique (cliquer trois liens chacune) : **non suivies**, web refusé.

Raphaël, lui, peut cliquer : voir « Comment vérifier ».

### Hors de ma spécialité, signalé sans y toucher

- La fiche tactique a lu le tableau FBref « sur une adresse miroir » (ligne 222), alors que la fiche statistiques rapporte que le site d'origine refuse l'accès. À faire juger par `chef-recherche` : est-ce une lecture acceptable d'une source ?
- Le rapport de `recherche-statistiques` signale une page ouverte puis écartée (PMC10901331) parce que le texte rendu contenait des consignes adressées à l'outil. Je n'ai pas pu le vérifier ; la page n'est pas citée dans la fiche.
- La fiche statistiques renvoie à `specs/equilibrage/seuils.md` : le dossier `specs/` n'existe pas encore. Normal à ce stade, mais Raphaël ne trouvera pas ce fichier.

## À reprendre

Par `recherche-statistiques`, dans `recherche/statistiques/01-reperes-moteur-etapes-1-2.md` :

1. **Ligne 46 (R21).** Titre, auteurs et date manquent. Attendu : les relever, ou retirer R21 des sources qui portent un indicateur « établi ». Même chose pour les dates de R11, R25, R29 (seconde page), R36 et R38.
2. **Lignes 89 et 326 (15,5 à 18 passes par minute de jeu effectif).** Attendu : deux fournisseurs indépendants pour cette mesure, ou la mention « à vérifier ». Donner aussi les passes par match des saisons 2021/22 à 2023/24, pour que le calcul de la ligne 87 et celui de la ligne 127 se refassent.
3. **Lignes 108 et 325 (74 à 90 % d'une équipe à l'autre).** Une seule source, sans définition ni fournisseur nommé. Attendu : une seconde source, ou « à vérifier ». Et dire sur quoi repose l'indépendance de R20 (lignes 18 et 45).
4. **Lignes 134, 241 et 329 (tirs cadrés).** Attendu : dire clairement si la part de tirs cadrés se mesure sans gardien, et ce que devient le compte des cinq si la réponse est non.
5. **Lignes 328 et 330.** Attendu : des fourchettes (elles sont dans les faits), pas des points.
6. **Lignes 291, 325 et 331.** Attendu : retirer le « 65 % » ou le sourcer ; reformuler « sous 77 % serait un signal », « ne devrait pas dépasser » et « plafond » comme des propositions pour l'Équilibreur, ou les retirer ; dire que le plancher de 77 % est contredit par la source de la ligne 107. Ligne 263 : sourcer ou retirer « en passes ».
7. **Lignes 69, 154 et 203.** Attendu : relire à la source les trois chiffres qui ne s'accordent pas (55,7 % ; 56,5 + 44,0 ; 18,4 + 9,0).

Par `recherche-tactique`, dans `recherche/tactique/01-effets-tactiques-etapes-1-2.md` :

8. **Ligne 9.** Attendu : ne plus écrire que `recherche-statistiques` établit les tests et les seuils.
9. **Lignes 52, 142 et 222 (S24).** Attendu : s'accorder avec la fiche statistiques. Soit le tableau est relu à l'adresse d'origine, soit il sort des « sources lues » et C6 dit sur quoi repose « moins de réussite » sans lui.
10. **Lignes 105, 112 et 142.** Attendu : relire « 39,6 » à la source (mètres, pourcentage, ou les deux) et s'accorder avec les lignes 149, 208 et 300 de la fiche statistiques. Accorder aussi la mesure de C2 avec la ligne 301 de la fiche statistiques.

Par celui qui pourra ouvrir le web (une session autorisée, ou Raphaël à la main) :

11. **Refaire le contrôle des huit liens** du tableau plus haut. Tant qu'il n'est pas fait, le critère 2 reste NON VÉRIFIABLE et le verdict ne peut pas devenir ACCEPTÉ.

## Comment vérifier ce rapport

Raphaël n'a rien à lancer.

1. Ouvrir `recherche/statistiques/01-reperes-moteur-etapes-1-2.md`, aller à la ligne 329 : on doit lire « Incertain : dépend du gardien provisoire et des tirs contrés ». Aller à la ligne 46 : la date de R21 est « À relever ». Aller à la ligne 331 : on doit lire « au-delà de 65 % », et ne trouver ce 65 % dans aucun fait de la section 1.
2. Ouvrir `recherche/tactique/01-effets-tactiques-etapes-1-2.md`, ligne 222 : « lu sur une adresse miroir ». Puis ligne 354 de la fiche statistiques : « n'a été lu nulle part ».
3. À la calculette : 54 min 49 s divisé par 0,557 donne environ 98 min 25 s, pas 99 min 44 s ; 56,5 + 44,0 donne 100,5.
4. Dans un navigateur, cliquer les liens R2, R19 et R20 (page possession) du tableau des sources de la fiche statistiques, et chercher dans la page : 881,7 et 945,2 ; « 915 » et « 85.2 » ; 59 % et 43 %. Si un chiffre manque ou diffère, le noter : c'est exactement ce que je n'ai pas pu faire.

## À valider par Raphaël

1. **Le compte des cinq.** La part de tirs cadrés compte-t-elle comme indicateur « mesurable sans gardien » ? Si non, il en reste quatre et la fiche de mission prévoit un retour au board. Option proposée : la garder, à condition que la fiche écrive qu'elle se mesure par la seule géométrie du tir (dans le cadre ou non), et le dire au board.
2. **Un indicateur « à vérifier » ne compte pas** : hypothèse de `chef-recherche`, déjà posée par l'auteur, toujours à valider.
3. **Cinq indicateurs dont aucun ne décrit l'étape 2** : est-ce assez pour juger « crédibles » les étapes 1 et 2 ?
4. **L'accès au web pour la Qualité.** Soit les sites des sources sont autorisés pour une session de vérification, soit Raphaël fait lui-même le contrôle de l'étape 4 ci-dessus.

## Ce qui reste

- Le contrôle des liens : non fait, réseau refusé.
- Les 39 autres liens de la fiche statistiques et les 23 autres de la fiche tactique : hors de l'échantillon demandé.
- La vérification que les sources disent bien ce que les fiches leur font dire : impossible sans le web. Aucun chiffre des deux fiches n'est confirmé par ce rapport.
